-- ============================================================
-- PixelLab 界面汉化 - 公共翻译模块
-- 由 PixelLab 官方扩展的 plugin-menu.lua 顶部 dofile 加载。
-- 只替换界面上的英文文案，不改任何生成参数。
-- ============================================================

local zh = {}

-- 英文 -> 中文 词条表（长句放前面，避免短词先被替换）
zh.t = {
  -- 主菜单入口
  ['Create image >'] = '创建图像 >',
  ['Edit image >'] = '编辑图像 >',
  ['Rotate >'] = '旋转 >',
  ['Animate >'] = '动画 >',
  ['Map >'] = '地图 >',
  ['Inpaint >'] = '修补 >',

  -- 分组标题
  ['Pro tools (Recommended)'] = 'Pro 工具（推荐）',
  ['Pro tools'] = 'Pro 工具',
  ['Recommended'] = '推荐',
  ['Other'] = '其他',
  ['Utility'] = '实用工具',
  ['Web tools'] = '网页工具',
  ['Experimental tools'] = '实验性工具',
  ['Character tools'] = '角色工具',
  ['Interface'] = '界面',
  ['Generation queue'] = '生成队列',
  ['32x32 or smaller (We recommend using Pro tool)'] =
      '32x32 或更小（推荐使用 Pro 工具）',

  -- 创建图像
  ['Create image (Pro)'] = '创建图像（Pro）',
  ['Create image from style reference (pro)'] = '按风格参考创建图像（Pro）',
  ['Create UI from layout (pro)'] = '按布局创建设界（Pro）',
  ['Create UI elements (pro)'] = '创建 UI 元素（Pro）',
  ['Create 8-directional object/character (pro)'] = '创建八方向物体/角色（Pro）',
  ['Create animated object/character (pro)'] = '创建动态物体/角色（Pro）',
  ['Image to pixel art (Pro)'] = '图像转像素画（Pro）',
  ['Image to pixel art'] = '图像转像素画',
  ['Create Image S-XL (New)'] = '创建图像 S-XL（新）',
  ['Create M-XL image'] = '创建图像 M-XL',
  ['Image to image (depth)'] = '图生图（深度图）',
  ['Create character with same style'] = '创建同风格角色',
  ['Create S-M image'] = '创建图像 S-M',
  ['Create S-M image (style)'] = '创建图像 S-M（风格）',
  ['Create S-M image (style, old)'] = '创建图像 S-M（风格·旧）',
  ['Create S-M image (old)'] = '创建图像 S-M（旧）',

  -- 编辑图像
  ['Edit image (Pro)'] = '编辑图像（Pro）',
  ['Edit image (Pixen)'] = '编辑图像（Pixen）',
  ['Edit image'] = '编辑图像',
  ['Edit animation (pro)'] = '编辑动画（Pro）',
  ['Transfer outfit to animation (pro)'] = '转移动画服装（Pro）',
  ['Transfer outfit'] = '转移服装',
  ['Multi-image edit'] = '多图编辑',
  ['Try-on image'] = '试穿图像',

  -- 旋转
  ['Rotate to 8 directions (new)'] = '旋转为八方向（新）',
  ['Rotate to 8 directions (pro)'] = '旋转为八方向（Pro）',
  ['Rotate'] = '旋转',

  -- 动画
  ['Animate with text (PixMiniMax)'] = '文本驱动动画（PixMiniMax）',
  ['Interpolate (PixMiniMax)'] = '插帧（PixMiniMax）',
  ['Animate with Text (v3)'] = '文本驱动动画（v3）',
  ['Interpolate (v3)'] = '插帧（v3）',
  ['Animate with Skeleton (v3) (Beta)'] = '骨骼驱动动画（v3·测试）',
  ['Animate with text (pro)'] = '文本驱动动画（Pro）',
  ['Animate with text'] = '文本驱动动画',
  ['Interpolate (pro)'] = '插帧（Pro）',
  ['Interpolate'] = '插帧',
  ['Animate with skeleton'] = '骨骼驱动动画',
  ['Re-pose (skeleton)'] = '重新摆姿（骨骼）',
  ['Create animations (automatic)'] = '自动生成动画',
  ['Animation to animation'] = '动画转动画',
  ['Insert / Edit Skeleton'] = '插入/编辑骨骼',

  -- 地图
  ['Create tileset (pro)'] = '创建图块集（Pro）',
  ['Create tiles (pro)'] = '创建图块（Pro）',
  ['Create tileset (high top-down)'] = '创建图块集（高俯视）',
  ['Create tileset (sidescroller)'] = '创建图块集（横版）',
  ['Create map (pixflux)'] = '创建地图（PixFlux）',
  ['Create isometric tile'] = '创建等距图块',
  ['Create texture'] = '创建纹理',
  ['Extend map (v2)'] = '扩展地图（v2）',
  ['Extend map (old)'] = '扩展地图（旧）',
  ['Extend map'] = '扩展地图',

  -- 修补
  ['Inpaint (Pro)'] = '修补（Pro）',
  ['Inpaint M-L (pixpatch v2)'] = '修补 M-L（PixPatch v2）',
  ['Inpaint'] = '修补',

  -- 其它工具
  ['Character from template'] = '模板角色（网页）',
  ['Reduce colors'] = '减少颜色',
  ['Unzoom pixel art'] = '像素画去放大',
  ['Remove background'] = '去除背景',
  ['Pixel correction'] = '像素修正',
  ['Multi-image edit'] = '多图编辑',

  -- 偏好设置
  ['PixelLab - Preferences'] = 'PixelLab - 偏好设置',
  ['Always open'] = '始终打开',
  ['Reset UI to Aseprite'] = '重置为 Aseprite 界面',
  ['Play sound on complete'] = '完成时播放提示音',
  ['Queue in background'] = '后台排队',

  -- 窗口标题
  ['PixelLab - Rotate            '] = 'PixelLab - 旋转            ',
  ['Extra tools    '] = '更多工具    ',
  ['Template Setup'] = '模板设置',

  -- 通用按钮与状态
  ['Back'] = '返回',
  ['Cancel'] = '取消',
  ['Close'] = '关闭',
  ['Set'] = '设置',
  ['Clear'] = '清除',
  ['Reset'] = '重置',
  ['Custom'] = '自定义',
  ['No'] = '否',
  ['Yes'] = '是',
  ['Loading...'] = '加载中...',
  ['Generating...'] = '生成中...',
  ['Generating... '] = '生成中... ',

  -- 常用提示
  ['Must have an active canvas'] = '请先打开一个画布',
  ['Already generating'] = '正在生成中',
  ['Current image is empty'] = '当前图像为空',
  ['Please provide a description'] = '请输入描述',
  ['Missing image'] = '缺少图像',
  ['Missing image: '] = '缺少图像：',
  ['Missing inpainting'] = '缺少修补图层',
  ['Inpainting - info'] = '修补 - 说明',
  ['Reference image'] = '参考图像',
  ['Set reference image'] = '设置参考图像',
  ['Enhance prompt'] = '增强提示词',
  ['Guidance weight:'] = '引导权重：',
  ['Init image strength:'] = '初始图像强度：',
  ['Number of frames:'] = '帧数：',
  ['Tile size:'] = '图块尺寸：',
  ['Direction:'] = '方向：',
  ['Open a canvas of size:'] = '请打开以下尺寸的画布：',
  ['Canvas Size Adjustment'] = '画布尺寸调整',
  ['Edit skeleton (ctrl+space+e)'] = '编辑骨骼 (Ctrl+Space+E)',
  ['Stop edit (ctrl+space+e)'] = '停止编辑 (Ctrl+Space+E)',
  ['Trained to create 16x16 tiles'] = '专为生成 16x16 图块训练',
  ['Choose the target tileset layout format:'] = '选择目标图块集布局格式：',
  ['Will export PNG image only'] = '将仅导出 PNG 图像',
  ['Will export both PNG image and JSON metadata file'] = '将导出 PNG 图像和 JSON 元数据',
  ['Non-square sizes (%dx%d) are experimental and may produce unexpected results.'] =
      '非正方形尺寸（%dx%d）为实验性功能，可能产生意外结果。',
  ['Sizes above 128x128 are in beta and may produce unexpected results.'] =
      '128x128 以上尺寸为测试版，可能产生意外结果。',
  ['Sizes above 256x256 are in beta and may produce unexpected results.'] =
      '256x256 以上尺寸为测试版，可能产生意外结果。',
  ['Warning! Canvas is smaller than 48x48 which may result in lower quality ouputs. You may want to use another tool.'] =
      '警告！画布小于 48x48，输出质量可能较低，建议改用其他工具。',
  ['Only RGB color mode is supported. (Top menu -> Sprite -> Color mode -> RGB color)'] =
      '仅支持 RGB 颜色模式。（菜单 → Sprite → 颜色模式 → RGB 颜色）',
  ['PixelLab only supports color mode RGB at the moment. (Top menu -> Sprite -> Color mode -> RGB color)'] =
      'PixelLab 目前仅支持 RGB 颜色模式。（菜单 → Sprite → 颜色模式 → RGB 颜色）',
  ['Canvas width and height must be larger or equal to 32'] = '画布宽高必须大于或等于 32',
  ['Canvas must be smaller or equal to 200x200 area'] = '画布面积必须小于或等于 200x200',
  ['Canvas height and width must be divisible by 2'] = '画布宽高必须能被 2 整除',
  ['Canvas height and width needs to be the same'] = '画布宽高必须相同',
  ['Canvas width and height must be equal to 64, 32 or 16, when not using selection'] =
      '未使用选区时，画布宽高必须为 64、32 或 16',
  ['Isometric only gives good results with 32x32'] = '等距图块仅在 32x32 时效果较好',
  ['Isometric and oblique projection must have view: \'high top down\''] =
      '等距与斜投影必须使用视角：\'high top down\'',
  ['Force colors require a target palette'] = '强制颜色需要目标调色板',
  ['Maximum image size is 256x256. Current: '] = '最大图像尺寸为 256x256。当前：',
}

-- 按长度降序排列的关键词表，用于把未收录的英文句子做词级替换
zh.words = {
  ['Settings'] = '设置', ['Description'] = '描述', ['Prompt'] = '提示词',
  ['Seed'] = '种子', ['Style'] = '风格', ['Model'] = '模型',
  ['Image'] = '图像', ['Image size'] = '图像尺寸', ['Size'] = '尺寸',
  ['Width'] = '宽度', ['Height'] = '高度', ['Canvas'] = '画布',
  ['Direction'] = '方向', ['Frame'] = '帧', ['Frames'] = '帧',
  ['Animate'] = '动画', ['Animation'] = '动画', ['Rotate'] = '旋转',
  ['Rotation'] = '旋转', ['Tileset'] = '图块集', ['Tile'] = '图块',
  ['Map'] = '地图', ['Texture'] = '纹理', ['Character'] = '角色',
  ['Object'] = '物体', ['Generate'] = '生成', ['Edit'] = '编辑',
  ['Remove'] = '移除', ['Apply'] = '应用', ['Save'] = '保存',
  ['Load'] = '加载', ['Export'] = '导出', ['Import'] = '导入',
  ['Open'] = '打开', ['Copy'] = '复制', ['Paste'] = '粘贴',
  ['Delete'] = '删除', ['Add'] = '添加', ['Select'] = '选择',
  ['Selection'] = '选区', ['Layer'] = '图层', ['Target'] = '目标',
  ['Palette'] = '调色板', ['Color'] = '颜色', ['Colors'] = '颜色',
  ['New'] = '新建', ['Old'] = '旧', ['Pro'] = 'Pro',
  ['Beta'] = '测试', ['Experimental'] = '实验性', ['Recommended'] = '推荐',
  ['Other'] = '其他', ['Custom'] = '自定义', ['Default'] = '默认',
  ['Quality'] = '质量', ['Strength'] = '强度', ['Advanced'] = '高级',
  ['Options'] = '选项', ['Details'] = '详情', ['Info'] = '说明',
  ['Warning'] = '警告', ['Error'] = '错误', ['Failed'] = '失败',
  ['Success'] = '成功', ['Done'] = '完成', ['Ready'] = '就绪',
  ['Queue'] = '队列', ['History'] = '历史', ['Results'] = '结果',
  ['Preview'] = '预览', ['Reference'] = '参考', ['Outline'] = '描边',
  ['Shading'] = '明暗', ['Detail'] = '细节', ['View'] = '视角',
  ['Projection'] = '投影', ['Isometric'] = '等距', ['Sidescroller'] = '横版',
  ['Talking'] = '对话', ['Portrait'] = '头像', ['Font'] = '字体',
  ['VFX'] = '特效', ['Effect'] = '效果', ['Sprite'] = '精灵',
  ['Sheet'] = '表', ['Spritesheet'] = '精灵表', ['GIF'] = 'GIF',
  ['PNG'] = 'PNG', ['JSON'] = 'JSON', ['API'] = 'API',
  ['Token'] = '令牌', ['Account'] = '账户', ['Sign in'] = '登录',
}

local sorted_words = {}
for k, v in pairs(zh.words) do
  sorted_words[#sorted_words + 1] = { k, v }
end
table.sort(sorted_words, function(a, b) return #a[1] > #b[1] end)

-- 把一句英文（可能带格式占位符）翻译成中文
function zh.translate(text)
  if type(text) ~= 'string' or text == '' then return text end
  local exact = zh.t[text]
  if exact then return exact end
  -- 词级兜底：保持 %d %s 等占位符和 x64 这类尺寸不动
  local result = text
  for _, pair in ipairs(sorted_words) do
    local en, cn = pair[1], pair[2]
    if result:find(en, 1, true) then
      result = result:gsub('(%A)' .. en:gsub('[%p]', '%%%0') .. '(%A)', '%1' .. cn .. '%2')
      if result:sub(1, #en) == en then result = cn .. result:sub(#en + 1) end
      if result:sub(-#en) == en then result = result:sub(1, -#en - 1) .. cn end
    end
  end
  return result
end

-- 运行时钩子：拦截 Aseprite 所有对话框，把按钮/标签/标题的英文换成中文
local installed = false
function zh.install()
  if installed then return end
  installed = true

-- 重写 install：Aseprite 1.3 中 Dialog 是函数，构造返回 dialog 实例；
-- 因此在构造后包装实例方法，而不是 patch 全局 Dialog.label 等。
local function wrap_dialog(dlg)
  if type(dlg) ~= 'table' and type(dlg) ~= 'userdata' then return dlg end
  -- 保存原始方法
  local orig = {}
  for _, m in ipairs({'label','button','check','separator','newrow'}) do
    if type(dlg[m]) == 'function' then orig[m] = dlg[m] end
  end
  -- 包装
  if orig.label then
    dlg.label = function(self, args, ...)
      if type(args) == 'table' and type(args.text) == 'string' then
        args = { text = zh.translate(args.text) }
        for k,v in pairs(args) do end
      end
      return orig.label(self, args, ...)
    end
  end
  if orig.button then
    dlg.button = function(self, args, ...)
      if type(args) == 'table' then
        if type(args.text) == 'string' then args.text = zh.translate(args.text) end
      end
      return orig.button(self, args, ...)
    end
  end
  if orig.check then
    dlg.check = function(self, args, ...)
      if type(args) == 'table' and type(args.text) == 'string' then
        args.text = zh.translate(args.text)
      end
      return orig.check(self, args, ...)
    end
  end
  if orig.separator then
    dlg.separator = function(self, args, ...)
      if type(args) == 'table' and type(args.text) == 'string' then
        args.text = zh.translate(args.text)
      end
      return orig.separator(self, args, ...)
    end
  end
  return dlg
end

local orig_Dialog = Dialog
Dialog = function(...)
  local dlg = orig_Dialog(...)
  return wrap_dialog(dlg)
end
-- 兼容 Dialog { title = ... } 语法（Aseprite 重载了 __call）
if type(orig_Dialog) == 'function' then
  -- nothing extra
end

end

zh.install()

return zh
