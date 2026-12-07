"""Check the pack-maker auditor independently of the runtime tests (requires Pillow)."""
import importlib.util
import json
from pathlib import Path
import shutil
import sys
import unittest
import uuid

sys.dont_write_bytecode = True
KIT = Path(__file__).resolve().parents[1]
spec = importlib.util.spec_from_file_location('audit_packs', KIT / 'Tools/audit_packs.py')
auditor = importlib.util.module_from_spec(spec)
spec.loader.exec_module(auditor)
PALETTE = Path(sys.argv.pop(1)) if len(sys.argv) > 1 else None
SAMPLE = KIT / 'Examples/SharedSample'
PIXELS = (SAMPLE / 'Female Clothing/16-0.png').read_bytes()


class AuditorChecks(unittest.TestCase):
    def setUp(self):
        # Inherit the workspace ACL. Python's private temp-directory ACL can exclude
        # restricted Windows test processes even inside a writable workspace.
        self.parent = Path.cwd().resolve()
        self.root = self.parent / ('nf017-auditor-' + uuid.uuid4().hex)
        self.root.mkdir()

    def tearDown(self):
        self.root.resolve().relative_to(self.parent)
        shutil.rmtree(self.root)

    def pack(self, name, declarations, schema=4):
        directory = self.root / name
        directory.mkdir(exist_ok=True)
        (directory / 'pack.json').write_text(json.dumps(
            dict(schemaVersion=schema, archives=declarations)), encoding='utf-8')
        return directory

    def entry(self, **overrides):
        value = {'folder': 'Female Clothing', 'source archives': [235, 236, 237, 238],
                 'auto-indexing enabled': True, 'palette-processing type': 'clothing'}
        value.update(overrides)
        return value

    def art(self, pack, folder, count=1):
        directory = pack / folder
        directory.mkdir(exist_ok=True)
        for record in range(count):
            (directory / f'{record}-0.png').write_bytes(PIXELS)

    def test_schema3_sample(self):
        shutil.copytree(KIT / 'StreamingAssets/Textures/NeatFreaks/Vanilla', self.root / 'Vanilla')
        report = auditor.audit(self.root, PALETTE)
        self.assertTrue(report['ok'], report['errors'])
        self.assertEqual((report['mapping_count'], report['inspected_assets']), (5, 5))

    def test_shared_sample_and_selection(self):
        shutil.copytree(SAMPLE, self.root / 'Shared')
        report = auditor.audit(self.root, PALETTE)
        self.assertTrue(report['ok'], report['errors'])
        self.assertEqual((report['mapping_count'], report['inspected_assets']), (20, 5))
        selected = auditor.audit(self.root, PALETTE, 237)
        self.assertEqual((selected['mapping_count'], selected['inspected_assets']), (5, 5))
        self.assertEqual(selected['icons'][0]['mappings'][0][0], 237)
        missing_folder = (self.root / 'Shared/Female Clothing').resolve()
        missing_folder.relative_to(self.root.resolve())
        shutil.rmtree(missing_folder)
        irrelevant = auditor.audit(self.root, PALETTE, 249)
        self.assertTrue(irrelevant['ok'], irrelevant['errors'])
        self.assertEqual(irrelevant['mapping_count'], 0)

    def test_complete_template(self):
        declarations = json.loads((KIT / 'Examples/SharedVanilla/pack.json').read_text())['archives']
        pack = self.pack('Template', declarations)
        for entry in declarations:
            self.art(pack, entry['folder'])
        report = auditor.audit(self.root, PALETTE)
        self.assertTrue(report['ok'], report['errors'])
        self.assertEqual((report['mapping_count'], report['inspected_assets']), (20, 8))

    def test_rejected_authoring_values(self):
        for field, invalid in (
            ('folder', '../outside'), ('folder', 'C:\\outside'), ('folder', 'CON.txt'),
            ('folder', 'trailing.'), ('folder', ' spaced '), ('folder', 'nested/child'),
            ('source archives', [235, 235]), ('source archives', [235, 245]),
            ('source archives', [233, 234]), ('source archives', [999]),
            ('source archives', []), ('source archives', [True]),
            ('source archives', ['235']), ('source archives', [235.0]),
            ('auto-indexing enabled', 'yes'), ('auto-indexing enabled', 1),
            ('palette-processing type', 'auto'), ('mode', 'indexed')):
            with self.subTest(field=field, invalid=invalid):
                self.pack('Invalid', [self.entry(**{field: invalid})])
                self.assertFalse(auditor.audit(self.root, PALETTE)['ok'])
        self.pack('Invalid', [self.entry()], schema=2)
        self.assertFalse(auditor.audit(self.root, PALETTE)['ok'])

    def test_boolean_and_processing_choices(self):
        pack = self.pack('Choice', [self.entry(**{
            'auto-indexing enabled': 'TrUe', 'palette-processing type': 'EqUiPmEnT'})])
        self.art(pack, 'Female Clothing')
        report = auditor.audit(self.root, PALETTE)
        self.assertTrue(report['ok'], report['errors'])
        self.assertEqual(report['icons'][0]['palette_processing_type'], 'equipment')

    def test_duplicate_first_definition_wins(self):
        first = self.pack('A', [{'folder': '235', 'auto-indexing enabled': False,
                               'palette-processing type': 'clothing'}], schema=3)
        self.art(first, '235')
        second = self.pack('B', [self.entry()])
        self.art(second, 'Female Clothing')
        report = auditor.audit(self.root, PALETTE)
        self.assertFalse(report['ok'])
        self.assertIn('Duplicate mapping', report['errors'][0])
        self.assertEqual(report['mapping_count'], 4)
        self.assertEqual(report['icons'][0]['pack'], 'A')
        self.assertEqual(report['icons'][1]['mappings'], [[236, 0], [237, 0], [238, 0]])

    def test_mapping_limit_and_bad_png(self):
        pack = self.pack('Limit', [self.entry()])
        self.art(pack, 'Female Clothing', 129)
        report = auditor.audit(self.root, PALETTE)
        self.assertFalse(report['ok'])
        self.assertEqual((report['mapping_count'], report['inspected_assets']), (512, 128))
        self.assertTrue(any('512 active-mapping' in error for error in report['errors']))
        (pack / 'Female Clothing/0-0.png').write_bytes(b'not a png')
        self.assertTrue(any('Bad PNG signature' in error for error in auditor.audit(self.root, PALETTE)['errors']))


if __name__ == '__main__':
    if PALETTE is None:
        raise SystemExit('Usage: python test_auditor.py PATH/TO/ART_PAL.COL')
    unittest.main(verbosity=2)
