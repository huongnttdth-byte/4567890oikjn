import json, pathlib, re, sys
root=pathlib.Path(__file__).resolve().parents[1]
required=['ProjectSettings/ProjectSettings.asset','ProjectSettings/ProjectVersion.txt','Assets/Editor/ProjectSetup.cs','Assets/Editor/CIBuild.cs','Assets/Scripts/Game.cs','Assets/Scripts/BootLoader.cs','Assets/Scripts/EnhancedUI.cs','Assets/Scripts/World.cs','Assets/Scripts/PlayerController.cs','Assets/Scripts/AirCombat.cs','Assets/Resources/MountainSurface.shader','Assets/Resources/CloudVeil.shader','Assets/Resources/Cascade.shader','Assets/Resources/HeroPortrait.png','Assets/Art/AppIcon.png','Assets/link.xml','Packages/manifest.json']
for name in required:
    p=root/name
    if not p.is_file() or not p.stat().st_size: sys.exit(f'Missing file: {name}; upload all project folders at repository root.')
settings=(root/required[0]).read_text(encoding='utf-8-sig')
assert re.search(r'^\s*AndroidTargetSdkVersion:\s*35\s*$',settings,re.M),'Expected Android SDK 35'
assert 'm_EditorVersion: 6000.0.23f1' in (root/required[1]).read_text(),'Wrong Unity version'
deps=json.loads((root/'Packages/manifest.json').read_text())['dependencies']
assert 'com.unity.modules.particlesystem' in deps
for bad in ('com.unity.modules.inputlegacy','com.unity.modules.textrendering'):
    assert bad not in deps, f'Invalid Unity module: {bad}'
world=(root/'Assets/Scripts/World.cs').read_text()
assert 'HalfExtent=3000, Ceiling=4000' in world
assert 'GenerateSteps()' in world
assert 'Boot.unity' in (root/'Assets/Editor/ProjectSetup.cs').read_text()
print('0.8 preflight OK: files, Unity 6000.0.23f1, SDK 35, JSON, boot, map dimensions.')
