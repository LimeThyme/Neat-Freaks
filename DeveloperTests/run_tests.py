"""Compile and run the real DFU/Unity assembly checks without PowerShell pipelines.

Requires Python 3 and the same local reference files as Run-Tests.ps1. Results are
written outside the source kit so compiled test binaries cannot enter a mod build.
"""
import argparse
import os
from pathlib import Path
import subprocess


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    for name in ('unity-editor', 'game-managed', 'harmony', 'palette', 'results'):
        parser.add_argument('--' + name, type=Path, required=True)
    for name in ('art-pack', 'auto-pack', 'item-templates'):
        parser.add_argument('--' + name, default='')
    parser.add_argument('--compile-only', action='store_true')
    args = parser.parse_args()
    kit = Path(__file__).resolve().parents[1]
    results = args.results.resolve()
    if results == kit or kit in results.parents:
        parser.error('--results must be outside the source kit')
    results.mkdir(parents=True, exist_ok=True)
    mono_root = args.unity_editor / 'Data/MonoBleedingEdge'
    mono = mono_root / 'bin/mono.exe'
    compiler = mono_root / 'lib/mono/4.5/csc.exe'
    refs = [args.game_managed / name for name in (
        'Assembly-CSharp.dll', 'Assembly-CSharp-firstpass.dll',
        'FullSerializer - Unity.dll', 'UnityEngine.CoreModule.dll')]
    refs.append(args.harmony)
    for path in [mono, compiler, args.palette, *refs]:
        if not path.is_file():
            parser.error('Missing input: ' + str(path))
    source = kit / 'Unity/Assets/Untracked/ModBuilder/Neat Freaks - 0.1.7/Source'
    dll = results / 'NeatFreaks.dll'
    exe = results / 'Checks.exe'
    references = ['/reference:' + str(path) for path in refs]
    # Game assemblies belong to the test process. Exposing them to the compiler
    # can hide its own framework assemblies and fail before compilation starts.
    compile_env = os.environ.copy()
    compile_env.pop('MONO_PATH', None)
    test_env = compile_env.copy()
    test_env['MONO_PATH'] = os.pathsep.join(map(str, (
        args.game_managed.resolve(), args.harmony.resolve().parent, results)))

    def run(name, command, env, success):
        output = results / name
        with output.open('w', encoding='utf-8') as stream:
            completed = subprocess.run(list(map(str, command)), env=env,
                                       stdout=stream, stderr=subprocess.STDOUT)
        print(output.read_text(encoding='utf-8-sig'), end='', flush=True)
        if completed.returncode:
            raise SystemExit(completed.returncode)
        if success:
            with output.open('a', encoding='utf-8') as stream:
                stream.write(success + '\n')
            print(success, flush=True)

    run('compile.txt', [mono, compiler, '/nologo', '/target:library', '/warnaserror+',
        '/out:' + str(dll), *references, *sorted(source.glob('*.cs'))], compile_env,
        'PASS: production compiled against DFU, Unity, FullSerializer and Harmony; warnings are errors.')
    if args.compile_only:
        return
    run('compile-tests.txt', [mono, compiler, '/nologo', '/target:exe', '/warnaserror+',
        '/out:' + str(exe), *references, '/reference:' + str(dll),
        kit / 'DeveloperTests/Checks.cs.txt', kit / 'DeveloperTests/SharedChecks.cs.txt'],
        compile_env, 'PASS: developer checks compiled; warnings are errors.')
    run('tests.txt', [mono, exe, kit / 'StreamingAssets/Textures/NeatFreaks',
        args.palette, results / 'Fixtures', source.parent,
        args.art_pack, args.auto_pack, args.item_templates], test_env, '')


if __name__ == '__main__':
    main()
