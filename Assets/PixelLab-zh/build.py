
import os, shutil, json, zipfile

HERE = 'Assets/PixelLab-zh'
SRC = os.path.join(HERE, 'PixelLab.aseprite-extension.bak')
ZH = os.path.join(HERE, 'zh.lua')
OUT = os.path.join(HERE, 'PixelLab-zh.aseprite-extension')
TMP = os.path.join(HERE, '_build')

if os.path.exists(TMP):
    shutil.rmtree(TMP)
with zipfile.ZipFile(SRC) as z:
    z.extractall(TMP)

menu = os.path.join(TMP, 'PixelLab', 'plugin-menu.lua')
with open(menu, 'r', encoding='utf-8') as f:
    content = f.read()
content = content.replace('\ufeff', '')
if '[PixelLab 汉化]' not in content:
    content = ('-- [PixelLab 汉化] 注入翻译模块（只替换界面文案，不改生成参数）\n'
               'dofile("./zh.lua")\n') + content
with open(menu, 'w', encoding='utf-8', newline='\n') as f:
    f.write(content)

shutil.copy2(ZH, os.path.join(TMP, 'PixelLab', 'zh.lua'))

pkg_path = os.path.join(TMP, 'PixelLab', 'package.json')
with open(pkg_path, 'r', encoding='utf-8-sig') as f:
    pkg = json.load(f)
pkg['displayName'] = 'PixelLab 汉化版'
pkg['description'] = (pkg.get('description') or '') + '（界面汉化）'
with open(pkg_path, 'w', encoding='utf-8') as f:
    json.dump(pkg, f, ensure_ascii=False, indent=2)

if os.path.exists(OUT):
    os.remove(OUT)
with zipfile.ZipFile(OUT, 'w', zipfile.ZIP_DEFLATED) as z:
    for root, dirs, files in os.walk(TMP):
        for name in files:
            full = os.path.join(root, name)
            z.write(full, os.path.relpath(full, TMP))

# 校验
with zipfile.ZipFile(OUT) as z:
    src = z.read('PixelLab/zh.lua').decode('utf-8')
    print('size', os.path.getsize(OUT))
    print('has safe bail:', "if text:find('[\\128-\\255]') then return text end" in src)
    m = z.read('PixelLab/plugin-menu.lua').decode('utf-8')
    print('inject:', 'dofile("./zh.lua")' in m)
shutil.rmtree(TMP)
print('done')
