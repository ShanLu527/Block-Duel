
import zipfile, re, sys, os, shutil, json

# 1) 从 zh.lua 提取字典：用正则匹配 ['...'] = '...' 行
ZH = 'Assets/PixelLab-zh/zh.lua'
src = open(ZH, encoding='utf-8').read()
# 取 zh.t = { ... } 部分（到 "-- 词级兜底" 或 "zh.words" 之前）
start = src.index('zh.t = {')
end = src.index('zh.words = {')
block = src[start:end]

# 匹配 ['key'] = 'value' 或 ['key'] = "value"
pat = re.compile(r"\['((?:[^'\\]|\\.)*)'\]\s*=\s*('(?:[^'\\]|\\.)*'|\"(?:[^\"\\]|\\.)*\")")
zh_t = {}
for m in pat.finditer(block):
    k = m.group(1)
    v = m.group(2)
    # 去掉引号
    if v.startswith("'"):
        v = v[1:-1].replace("\\'", "'")
    else:
        v = v[1:-1].replace('\\"', '"')
    zh_t[k] = v
print('dict size:', len(zh_t))

SRC = 'Assets/PixelLab-zh/PixelLab.aseprite-extension.bak'
OUT = 'Assets/PixelLab-zh/PixelLab-zh2.aseprite-extension'
TMP = 'Assets/PixelLab-zh/_b2'

def translate(s):
    if s in zh_t:
        return zh_t[s]
    r = s
    for en, cn in sorted(zh_t.items(), key=lambda x: -len(x[0])):
        if en in r and en.isascii() and len(en) > 2:
            r = r.replace(en, cn)
    return r

if os.path.exists(TMP):
    shutil.rmtree(TMP)
with zipfile.ZipFile(SRC) as z:
    z.extractall(TMP)

count = 0
for root, dirs, files in os.walk(TMP):
    for fn in files:
        if not fn.endswith('.lua'):
            continue
        p = os.path.join(root, fn)
        s = open(p, encoding='utf-8').read()
        orig_s = s

        def repl_dq(m):
            global count
            tr = translate(m.group(1))
            if tr != m.group(1):
                count += 1
            return 'text = "' + tr.replace('"', '\\"') + '"'

        def repl_sq(m):
            global count
            tr = translate(m.group(1))
            if tr != m.group(1):
                count += 1
            return "text = '" + tr.replace("'", "\\'") + "'"

        def repl_title(m):
            global count
            tr = translate(m.group(1))
            if tr != m.group(1):
                count += 1
            return 'title = "' + tr.replace('"', '\\"') + '"'

        s = re.sub(r'text\s*=\s*"((?:[^"\\]|\\.)*)"', repl_dq, s)
        s = re.sub(r"text\s*=\s*'([^']*)'", repl_sq, s)
        s = re.sub(r'title\s*=\s*"((?:[^"\\]|\\.)*)"', repl_title, s)

        if s != orig_s:
            with open(p, 'w', encoding='utf-8', newline='\n') as f:
                f.write(s)

print('replaced strings:', count)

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
        for fn in files:
            full = os.path.join(root, fn)
            z.write(full, os.path.relpath(full, TMP))
print('packed', OUT, os.path.getsize(OUT))

shutil.rmtree(TMP)
print('DONE')
