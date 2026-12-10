
import zipfile, re, sys, os, shutil

SRC = 'Assets/PixelLab-zh/PixelLab.aseprite-extension.bak'
ZH = 'Assets/PixelLab-zh/zh.lua'
OUT = 'Assets/PixelLab-zh/PixelLab-zh2.aseprite-extension'
TMP = 'Assets/PixelLab-zh/_b2'

# 1) 读取翻译字典
ns = {}
exec(open(ZH, encoding='utf-8').read().split('local installed')[0], ns)
zh_t = ns['zh']['t'] if 'zh' in ns else None
# zh.t 在文件里是 zh.t = {...}，exec 后 zh 变量存在
if zh_t is None:
    # 直接 exec 整个文件（会调用 install，但 Dialog 不存在 -> 失败）；改用只 exec 字典部分
    src = open(ZH, encoding='utf-8').read()
    # 截取到 "-- 运行时钩子" 之前
    cut = src.split('-- 运行时钩子')[0]
    ns2 = {}
    exec(cut, ns2)
    zh_t = ns2['zh']['t']
print('dict size:', len(zh_t))

# 2) 解包
if os.path.exists(TMP):
    shutil.rmtree(TMP)
with zipfile.ZipFile(SRC) as z:
    z.extractall(TMP)

# 3) 翻译函数：把一个英文字符串按字典翻译
def translate(s):
    if s in zh_t:
        return zh_t[s]
    # 词级兜底
    r = s
    for en, cn in sorted(zh_t.items(), key=lambda x: -len(x[0])):
        if en in r and en.isascii():
            r = r.replace(en, cn)
    return r

# 4) 在所有 lua 文件里，把 text = "..." 和 text = '...' 和 title = "..." 替换
count = 0
for root, dirs, files in os.walk(TMP):
    for fn in files:
        if not fn.endswith('.lua'):
            continue
        p = os.path.join(root, fn)
        s = open(p, encoding='utf-8').read()

        def repl_dq(m):
            global count
            orig = m.group(1)
            tr = translate(orig)
            if tr != orig:
                count += 1
            return 'text = "' + tr.replace('"', '\\"') + '"'

        def repl_sq(m):
            global count
            orig = m.group(1)
            tr = translate(orig)
            if tr != orig:
                count += 1
            return "text = '" + tr.replace("'", "\\'") + "'"

        s2 = re.sub(r'text\s*=\s*"((?:[^"\\]|\\.)*)"', repl_dq, s)
        s2 = re.sub(r"text\s*=\s*'([^']*)'", repl_sq, s2)

        # title = "..." 替换
        def repl_title(m):
            global count
            orig = m.group(1)
            tr = translate(orig)
            if tr != orig: count += 1
            return 'title = "' + tr.replace('"', '\\"') + '"'
        s2 = re.sub(r'title\s*=\s*"((?:[^"\\]|\\.)*)"', repl_title, s2)

        if s2 != s:
            with open(p, 'w', encoding='utf-8', newline='\n') as f:
                f.write(s2)

print('replaced strings:', count)

# 5) 修改 package.json
pkg_path = os.path.join(TMP, 'PixelLab', 'package.json')
with open(pkg_path, 'r', encoding='utf-8-sig') as f:
    pkg = json.load(f)
pkg['displayName'] = 'PixelLab 汉化版'
pkg['description'] = (pkg.get('description') or '') + '（界面汉化）'
with open(pkg_path, 'w', encoding='utf-8') as f:
    json.dump(pkg, f, ensure_ascii=False, indent=2)

# 6) 打包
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
