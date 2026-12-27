import json, pathlib, re, sys
root=pathlib.Path(__file__).resolve().parents[1]
required=['ProjectSettings/ProjectSettings.asset','ProjectSettings/ProjectVersion.txt','Assets/Editor/ProjectSetup.cs','Assets/Editor/CIBuild.cs','Assets/Scripts/Game.cs','Assets/Scripts/World.cs','Assets/Scripts/PlayerController.cs','Assets/Scripts/AirCombat.cs','Assets/Resources/MountainSurface.shader','Assets/Resources/CloudVeil.shader','Assets/Resources/Cascade.shader','Packages/manifest.json']
for name in required:
    p=root/name
    if not p.is_file() or p.stat().st_size==0: sys.exit(f'Missing file: {name}; upload all project folders at repository root.')
settings=(root/required[0]).read_text(encoding='utf-8-sig')
assert re.search(r'^\s*AndroidTargetSdkVersion:\s*35\s*$',settings,re.M),'Expected Android SDK 35'
assert 'm_EditorVersion: 6000.0.23f1' in (root/required[1]).read_text(),'Wrong Unity version'
deps=json.loads((root/'Packages/manifest.json').read_text())['dependencies']
assert 'com.unity.modules.particlesystem' in deps
print('Unity project preflight OK (files, Unity version, Android API, JSON).')
