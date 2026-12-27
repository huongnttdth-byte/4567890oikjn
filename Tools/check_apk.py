import zipfile, pathlib, hashlib, sys
p=pathlib.Path('Builds/Android/CuuThien.apk')
if not p.is_file(): sys.exit('APK missing: '+str(p))
with zipfile.ZipFile(p) as z:
    assert z.testzip() is None,'APK damaged'
    for name in ('AndroidManifest.xml','lib/arm64-v8a/libunity.so','lib/arm64-v8a/libil2cpp.so'):
        assert name in z.namelist(), f'Missing {name}'
with p.open('rb') as f: print('APK SHA256:',hashlib.file_digest(f,'sha256').hexdigest())
print('APK size:',p.stat().st_size,'bytes; archive and ARM64 libraries verified.')
