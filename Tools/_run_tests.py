import subprocess, os, sys

# Run a WorkBuddy-isolated dotnet test project with the missing environment
# variables restored (NuGet needs PROGRAMFILES / PROGRAMFILES(X86) etc.).
base = r'C:\Users\lenovo\Documents\Codex\2026-11-06\jie\work\dark-cuisine-0974-restart\Tests'
managed = r'F:\SteamLibrary\steamapps\common\Probably Stolen\Probably Stolen_Data\Managed'
dotnet = r'C:\Program Files\dotnet\dotnet.exe'

def run(proj):
    csproj = os.path.join(base, proj, 'tests.csproj')
    env = dict(os.environ)
    for k, v in {
        'PROGRAMFILES': r'C:\Program Files',
        'PROGRAMFILES(X86)': r'C:\Program Files (x86)',
        'PROGRAMDATA': r'C:\ProgramData',
        'ALLUSERSPROFILE': r'C:\ProgramData',
        'APPDATA': r'C:\Users\lenovo\AppData\Roaming',
        'LOCALAPPDATA': r'C:\Users\lenovo\AppData\Local',
        'OS': 'Windows_NT',
        'PUBLIC': r'C:\Users\Public',
        'ComSpec': r'C:\Windows\System32\cmd.exe',
        'SystemRoot': r'C:\Windows',
        'USERPROFILE': r'C:\Users\lenovo',
        'WINDIR': r'C:\Windows',
    }.items():
        env[k] = v
    r = subprocess.run([dotnet, 'run', '--project', csproj, '-p:GameManagedPath=' + managed],
                       env=env, capture_output=True, text=True, timeout=300)
    print('====', proj, 'RC:', r.returncode, '====')
    # Print only the final PASS line plus any FAIL/error lines.
    for line in (r.stdout + '\n' + r.stderr).splitlines():
        if 'PASS' in line or 'FAIL' in line or 'error' in line.lower() or 'Exception' in line:
            print(line)

if __name__ == '__main__':
    projects = sys.argv[1:] or ['counter-letter-tests', 'cases-0957-tests']
    for p in projects:
        run(p)
