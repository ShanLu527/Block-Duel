using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class MapGenerator : MonoBehaviour
{
    [Header("基本参数")]
    public int width = 120;
    public int height = 80;

    [Header("确定性随机参数")]
    public int seed = 0;                 // 种子，所有客户端必须相同
    [Range(0f, 1f)]
    public float fillPercent = 0.45f;    // 初始土地比例（0~1）

    public int minIslandSize = 5;
    public TileBase baseTile;

    public int Xoffset = 0;
    public int Yoffset = 0;

    // 最小改动新增项：噪声格子大小和可选平滑轮次
    [Header("噪声配置")]
    [Tooltip("噪声格子大小（整数），越大生成的斑块越大。必须 >= 1")]
    public int noiseScale = 8;

    [Tooltip("细胞自动机平滑轮数（可为0以跳过）")]
    public int smoothIterations = 4;

    private SRandom m_rand;

    void Start()
    {
        GenerateWorld();
    }

    public void GenerateWorld()
    {
        GridMgr.Instance.ClearMap();
        // 保留原有 SRandom 初始化（兼容其他使用）
        m_rand = new SRandom((uint)seed);

        // 采用基于 Fix64 的 value noise 生成初始地图（确定性、定点）
        if (noiseScale < 1) noiseScale = 1;
        int[,] map = new int[width, height];
        Fix64 threshold = (Fix64)fillPercent;

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Fix64 noise = ValueNoise2D_Fix(x, y, noiseScale, seed); // 返回 [0,1] 的 Fix64 噪声
                map[x, y] = noise > threshold ? 1 : 0;
            }
        }

        // 可细胞自动机，把碎片合并为更连贯的地形
        if (smoothIterations > 0)
            SmoothMap(map, smoothIterations);

        SeparateIslands(map);
    }

    // 使用你已有的 Fix64 进行插值与计算，返回范围 [0,1]
    private Fix64 ValueNoise2D_Fix(int px, int py, int scale, int seed)
    {
        //x0, y0 分别代表当前参数位于网格中的坐标
        int x0 = Mathf.FloorToInt((float)px / scale);
        int y0 = Mathf.FloorToInt((float)py / scale);

        //fx, fy 分别表示位于网格中格子中的坐标
        int fx = px - x0 * scale;
        int fy = py - y0 * scale;

        // frac as Fix64 in [0,1)
        //fracX, fracY分别表示当前点在横向和纵向的进度分别是多少
        Fix64 fracX = (Fix64)fx / (Fix64)scale;
        Fix64 fracY = (Fix64)fy / (Fix64)scale;

        //获取格子四个顶点的随机值---高度
        // lattice hashes -> 0..65535
        int h00 = Hash16(x0, y0, seed);
        int h10 = Hash16(x0 + 1, y0, seed);
        int h01 = Hash16(x0, y0 + 1, seed);
        int h11 = Hash16(x0 + 1, y0 + 1, seed);

        //压缩高度随机值
        // 把 0..65535 映射到 Fix64 [0,1]
        long oneRaw = Fix64.One.RawValue;
        Fix64 v00 = Fix64.FromRaw((long)h00 * oneRaw / 65535L);
        Fix64 v10 = Fix64.FromRaw((long)h10 * oneRaw / 65535L);
        Fix64 v01 = Fix64.FromRaw((long)h01 * oneRaw / 65535L);
        Fix64 v11 = Fix64.FromRaw((long)h11 * oneRaw / 65535L);

        //拟合成一直S曲线
        // fade 曲线（quintic）和双线性插值（都用 Fix64）
        Fix64 sx = Fade(fracX);
        Fix64 sy = Fade(fracY);

        //对底边两角进行插值运算
        Fix64 ix0 = Lerp(v00, v10, sx);
        //对定边两脚进行插值运算
        Fix64 ix1 = Lerp(v01, v11, sx);
        //对上下两边进行插值运算，得到最终拟合值，受四个角，与自己的位置的权重影响的高度值
        Fix64 value = Lerp(ix0, ix1, sy);

        return value; // Fix64 in [0,1]
    }

    // quintic fade: 6t^5 - 15t^4 + 10t^3（全部用 Fix64）
    private Fix64 Fade(Fix64 t)
    {
        Fix64 t2 = t * t;
        Fix64 t3 = t2 * t;
        Fix64 t4 = t3 * t;
        Fix64 t5 = t4 * t;
        return (Fix64)6 * t5 - (Fix64)15 * t4 + (Fix64)10 * t3;
    }

    // Fix64 线性插值
    private Fix64 Lerp(Fix64 a, Fix64 b, Fix64 t)
    {
        return a + (b - a) * t;
    }

    // 简单确定性哈希，输出 0..65535（与 seed 相关）
    private int Hash16(int ix, int iy, int seed)
    {
        unchecked
        {
            uint x = (uint)ix;
            uint y = (uint)iy;
            uint s = (uint)seed;

            uint h = x * 374761393u + y * 668265263u + s * 2166136261u;
            h ^= h >> 13;
            h *= 1274126177u;
            return (int)(h & 0xFFFFu);
        }
    }

    // 平滑地图，就是计算周围八个点是否为墙壁的数量，如果大于某值，就改变自身也为墙或空气，增加了地图的完整度
    private void SmoothMap(int[,] map, int iterations)
    {
        int w = map.GetLength(0);
        int h = map.GetLength(1);
        int[,] current = map;
        int[,] next = new int[w, h];

        for (int it = 0; it < iterations; it++)
        {
            for (int x = 0; x < w; x++)
            {
                for (int y = 0; y < h; y++)
                {
                    int neighbors = GetSurroundingWallCount(current, x, y);
                    next[x, y] = (neighbors >= 5) ? 1 : 0;
                }
            }
            // swap references
            var tmp = current;
            current = next;
            next = tmp;
        }

        // 把 current（最终结果）写回原 map 引用
        for (int x = 0; x < w; x++)
            for (int y = 0; y < h; y++)
                map[x, y] = current[x, y];
    }

    private int GetSurroundingWallCount(int[,] map, int gridX, int gridY)
    {
        int count = 0;
        int w = map.GetLength(0);
        int h = map.GetLength(1);
        for (int nx = gridX - 1; nx <= gridX + 1; nx++)
        {
            for (int ny = gridY - 1; ny <= gridY + 1; ny++)
            {
                if (nx == gridX && ny == gridY) continue;
                if (nx < 0 || nx >= w || ny < 0 || ny >= h)
                {
                    // 边界当作陆地可以使地块更紧凑；按需改为 0
                    count++;
                }
                else
                {
                    if (map[nx, ny] == 1) count++;
                }
            }
        }
        return count;
    }

    // ---------------- 原有岛屿分离/绘制代码 ----------------

    private void SeparateIslands(int[,] map)
    {
        int[,] isLandIds = new int[width, height];
        for (int x = 0; x < width; x++)
            for (int y = 0; y < height; y++)
                isLandIds[x, y] = -1;
        int currentId = 0;

        List<List<Vector2Int>> islands = new List<List<Vector2Int>>();

        // 遍历地图每一个格子
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                if (map[x, y] == 1 && isLandIds[x, y] == -1)
                {
                    List<Vector2Int> currentIslandTiles = new List<Vector2Int>();
                    FloodFill(map, isLandIds, x, y, currentId, currentIslandTiles);

                    islands.Add(currentIslandTiles);
                    currentId++;
                }
            }
        }

        DrawMap(islands);
    }

    private void DrawMap(List<List<Vector2Int>> islands)
    {
        foreach (List<Vector2Int> island in islands)
        {
            if (island.Count < minIslandSize) return;

            foreach (Vector2Int grid in island)
            {
                Vector3Int tilePos = new Vector3Int(grid.x + Xoffset, grid.y + Yoffset, 0);
                GridMgr.Instance.SetMapTile(tilePos, baseTile);
            }
        }
    }

    private void FloodFill(int[,] map, int[,] islandIds, int x, int y, int currentId, List<Vector2Int> currentIslandTiles)
    {
        if (x < 0 || x >= width || y < 0 || y >= height) return;//当前格子超出边界，返回
        if (map[x, y] == 0 || islandIds[x, y] != -1) return;//当前格子是空域，或者已被标记过岛屿，返回

        islandIds[x, y] = currentId;
        currentIslandTiles.Add(new Vector2Int(x, y));

        FloodFill(map, islandIds, x + 1, y, currentId, currentIslandTiles);
        FloodFill(map, islandIds, x - 1, y, currentId, currentIslandTiles);
        FloodFill(map, islandIds, x, y + 1, currentId, currentIslandTiles);
        FloodFill(map, islandIds, x, y - 1, currentId, currentIslandTiles);
    }
}