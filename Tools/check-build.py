"""Detect a DLL left behind after source changes. Run --write only after compiling."""
from pathlib import Path
import argparse,hashlib,json,xml.etree.ElementTree as ET
root=Path(__file__).resolve().parents[1]
parser=argparse.ArgumentParser();parser.add_argument('--write',action='store_true');args=parser.parse_args()
sources={p.name:hashlib.sha256((p.read_text(encoding='utf-8-sig').rstrip()+'\n').encode('utf-8')).hexdigest() for p in sorted((root/'Source').glob('*.cs'))}
current={'version':ET.parse(root/'manifest.xml').getroot().findtext('ModVersion'),'dll_sha256':hashlib.sha256((root/'DarkCuisineMerchant.dll').read_bytes()).hexdigest(),'sources':sources}
record=root/'BUILD-INFO.json'
if args.write:
 record.write_text(json.dumps(current,ensure_ascii=False,indent=2)+'\n',encoding='utf-8');print('Recorded verified build:',current['version'],current['dll_sha256'])
else:
 if not record.exists() or json.loads(record.read_text(encoding='utf-8'))!=current:raise SystemExit('FAIL: source, manifest, or DLL differs from the recorded build. Recompile and verify before uploading.')
 print('PASS: source, version and DLL match recorded build',current['version'])
