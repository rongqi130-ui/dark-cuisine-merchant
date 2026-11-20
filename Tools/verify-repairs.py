"""Compile production and run the case/gift regressions using local game dependencies."""
from pathlib import Path
import argparse
import os
import shutil
import subprocess

parser = argparse.ArgumentParser()
parser.add_argument('--managed', default=r'F:\SteamLibrary\steamapps\common\Probably Stolen\Probably Stolen_Data\Managed')
parser.add_argument('--compiler', default=r'C:\Program Files\dotnet\sdk\10.0.402\Roslyn\bincore\csc.dll')
args = parser.parse_args()
root = Path(__file__).resolve().parents[1]
managed = Path(args.managed)
logs = root / 'Validation' / '0972-repairs'
logs.mkdir(parents=True, exist_ok=True)

def run(name, command):
    result = subprocess.run([str(x) for x in command], stdout=subprocess.PIPE, stderr=subprocess.STDOUT, encoding='utf-8', errors='replace')
    (logs / (name + '.txt')).write_text(result.stdout, encoding='utf-8')
    print(name, 'PASS' if result.returncode == 0 else 'FAIL', result.stdout.strip().splitlines()[-1:] or '')
    if result.returncode:
        raise SystemExit('See ' + str(logs / (name + '.txt')))

compiler = ['dotnet', args.compiler, '/noconfig', '/nologo', '/nostdlib+']
run('build', compiler + ['/target:library', '/out:' + str(root / 'DarkCuisineMerchant.dll')] + ['/reference:' + str(p) for p in managed.glob('*.dll')] + list((root / 'Source').glob('*.cs')))
run('cases', ['dotnet', 'run', '--project', root / 'Tests/cases-0957-tests/tests.csproj', '-p:GameManagedPath=' + str(managed)])

# Refresh the tested method directly from production; inventory scene boundaries remain simulated.
production = (root / 'Source/DarkCuisineKitchenProduction.cs').read_text(encoding='utf-8-sig')
start = production.index(' public static bool TryGiftHappy(')
end = production.index(' public static int MaterialCount', start)
tests = root / 'Tests/scoped-transaction-tests'
(tests / 'GiftUnderTest.cs').write_text('using System;using System.Collections.Generic;using UnityEngine;\n// Generated verbatim from production by Tools/verify-repairs.py.\npublic static partial class DarkCuisineKitchen {\n' + production[start:end] + '}\n', encoding='utf-8')
framework = Path(os.environ['WINDIR']) / 'Microsoft.NET/Framework64/v4.0.30319'
exe = logs / 'GiftTransactionTests.exe'
run('gift-build', compiler + ['/target:exe', '/out:' + str(exe)] + ['/reference:' + str(framework / x) for x in ['mscorlib.dll', 'System.dll', 'System.Core.dll']] + ['/reference:' + str(managed / '0Harmony.dll'), root / 'Source/DarkCuisineTransaction.cs', root / 'Source/DarkCuisineBetrayalProps.cs'] + list(tests.glob('*.cs')))
shutil.copy2(managed / '0Harmony.dll', logs / '0Harmony.dll')
run('gift-transactions', [exe])
