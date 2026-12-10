using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

/// <summary>
/// 像素素材一键导入：Point 过滤、无压缩、PPU、Sprite 模式，并按网格切片。
/// 用法：Project 窗口选中像素图 → 右键 → "Pixel Art/..."。
/// 全部使用 TextureImporter 自带的 spritesheet API，不需要额外引用 2D 包。
/// </summary>
public static class PixelArtImporter
{
    // 与方块尺寸对应：tile 是 16 就用 16，是 32 就用 32
    private const int PixelsPerUnit = 32;
    // Aseprite / AI 导出的精灵表每帧同尺寸
    private const int FrameWidth = 64;
    private const int FrameHeight = 64;

    [MenuItem("Assets/Pixel Art/1. 基础导入设置（Point/无压缩）", false, 1)]
    private static void ApplyBaseSettingsMenu()
    {
        var done = 0;
        foreach (var guid in Selection.assetGUIDs)
        {
            var path = AssetDatabase.GUIDToAssetPath(guid);
            if (!path.EndsWith(".png", System.StringComparison.OrdinalIgnoreCase)) continue;
            if (AssetImporter.GetAtPath(path) is not TextureImporter ti) continue;

            ApplyTextureSettings(ti);
            ti.spriteImportMode = SpriteImportMode.Single;
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
            done++;
        }
        Debug.Log($"[PixelArt] 基础设置已应用 {done} 张图");
    }

    [MenuItem("Assets/Pixel Art/2. 按网格切片（64x64）", false, 2)]
    private static void SliceGridMenu()
    {
        SliceGrid(FrameWidth, FrameHeight);
    }

    /// <summary>批量导入：unity -batchmode -executeMethod PixelArtImporter.BatchImport</summary>
    public static void BatchImport()
    {
        const string root = "Assets/PixelArt";
        if (!Directory.Exists(root))
        {
            Debug.LogWarning($"[PixelArt] 目录不存在: {root}");
            return;
        }

        foreach (var file in Directory.GetFiles(root, "*.png", SearchOption.AllDirectories))
        {
            var assetPath = file.Replace('\\', '/');
            if (AssetImporter.GetAtPath(assetPath) is not TextureImporter ti) continue;
            ApplyTextureSettings(ti);
            AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);
            Debug.Log($"[PixelArt] 已处理: {assetPath}");
        }
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
    }

    private static void ApplyTextureSettings(TextureImporter ti)
    {
        ti.textureType = TextureImporterType.Sprite;
        ti.spritePixelsPerUnit = PixelsPerUnit;
        ti.filterMode = FilterMode.Point;
        ti.textureCompression = TextureImporterCompression.Uncompressed;
        ti.mipmapEnabled = false;
        ti.alphaIsTransparency = true;
        ti.wrapMode = TextureWrapMode.Clamp;
        ti.maxTextureSize = 4096;
    }

    private static void SliceGrid(int frameWidth, int frameHeight)
    {
        var done = 0;
        foreach (var guid in Selection.assetGUIDs)
        {
            var path = AssetDatabase.GUIDToAssetPath(guid);
            if (!path.EndsWith(".png", System.StringComparison.OrdinalIgnoreCase)) continue;
            if (AssetImporter.GetAtPath(path) is not TextureImporter ti) continue;

            var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            if (texture == null) continue;

            ApplyTextureSettings(ti);

            var settings = new TextureImporterSettings();
            ti.ReadTextureSettings(settings);
            settings.spriteMeshType = SpriteMeshType.FullRect;
            settings.spriteAlignment = (int)SpriteAlignment.BottomCenter;
            settings.spriteExtrude = 1;
            ti.SetTextureSettings(settings);

            ti.spriteImportMode = SpriteImportMode.Multiple;
            ti.spritesheet = BuildSheet(path, frameWidth, frameHeight, texture.width, texture.height);
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);

            done++;
            Debug.Log($"[PixelArt] 切片完成: {path} -> {ti.spritesheet.Length} 帧");
        }
        Debug.Log($"[PixelArt] 共处理 {done} 张图");
    }

    private static SpriteMetaData[] BuildSheet(string path, int frameWidth, int frameHeight, int width, int height)
    {
        var name = Path.GetFileNameWithoutExtension(path);
        var cols = Mathf.Max(1, width / frameWidth);
        var rows = Mathf.Max(1, height / frameHeight);
        var metas = new List<SpriteMetaData>(cols * rows);

        // Unity 纹理坐标原点在左下角，精灵表通常从左上开始排列：行做翻转，
        // 保证第一帧是左上角那一格。
        for (var row = 0; row < rows; row++)
        {
            for (var col = 0; col < cols; col++)
            {
                metas.Add(new SpriteMetaData
                {
                    name = $"{name}_{row * cols + col:00}",
                    rect = new Rect(
                        col * frameWidth,
                        (rows - 1 - row) * frameHeight,
                        frameWidth,
                        frameHeight),
                    alignment = (int)SpriteAlignment.BottomCenter,
                    pivot = new Vector2(0.5f, 0f),
                    border = Vector4.zero
                });
            }
        }
        return metas.ToArray();
    }
}
