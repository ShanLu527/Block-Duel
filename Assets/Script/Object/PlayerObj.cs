using JetBrains.Annotations;
using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using Unity.VisualScripting;
using UnityEditor.PackageManager;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;
using UnityEngine.UIElements;

public class PlayerObj : NetworkBehaviour
{
    private static PlayerObj instance;

    public static PlayerObj Instance => instance;

    protected virtual void Awake()
    {
        instance = this as PlayerObj;
    }

    [Header("常量")]
    public const float CHARGINGSPEED = 1;
    public const float WALKSPEED = 4;
    public const float RUNSPEED = 12;

    public const float JUMPFORCE_NORMAL = 8;
    public const float JUMPFORCE_GOLD = 10;

    [Header("玩家属性")]
    public int Hp;
    public int maxHp = 10;
    public int CubeNum;
    public float AttackCD;

    [Header("基本参数")]
    public Vector2 moveDic;//用于存储输入二维向量
    public float speed;
    public Fix64 speed_F;
    public float flipSpeed;
    public float jumpForce;
    public float bulletSpeed;


    [Header("基本组件")]
    public Rigidbody2D rb;//玩家刚体

    [Header("动画组件")]
    public Animator animator;
    //哈希
    int SpeedX_Hash;
    int IsRun_Hash;
    int IsGround_Hash;
    int SpeedY_Hash;
    int IsCharging_Hash;
    int IsShooting_Hash;
    int IsWound_Hash;
    int IsDead_Hash;

    [Header("攻击相关")]
    public Transform FirePos;

    [Header("技能CD")]
    public float CreateBlockCD;
    private float lastUseTime = 0;


    [Header("冰块滑行相关")]
    public bool IsOnIce;
    public float footOff_Y;
    public PhysicsMaterial2D IceMaterial;

    [Header("火焰方块灼烧相关")]
    public float resetTime = 0;//重置秒数，当玩家离开火焰慢慢递减知道为0
    public float BurnSingleTime = 1;//每多少秒火焰造成一次伤害
    public float BurnDamage = 1;
    private Coroutine burnCoroutine;

    int serverGroundType;
    bool isOnFire;

    [Header("初始踮脚方块")]
    public TileBase startTile;

    private System.Collections.IEnumerator ResetShootingAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        isShooting = false;
    }

    private void Update()
    {
        if(isDead) return;
        IsWeakCheck();
        BurnCheck();
        Flip();//翻转
        if(!isShooted)
        {
            if (isShooting)
            {
                DoShoot();
                isShooted = true;
            }
        }
        AnimatorUpdate();//设置动画机
    }

    public bool isRun
    {
        get => IsRun;
        set
        {
            // 只有值真正改变时才触发
            if (IsRun == value) return;
            IsRun = value;  // 进入你的函数
            GamePanel.Instance.isRun = value;
        }
    }

    public void IsWeakCheck()
    {
        if (IsInGlodTime)
        {
            isWeak = false;
            return;
        }
        if (isRun && GamePanel.Instance.Stamina_Yellow.fillAmount <= 0f)
        {
            // 强制停止奔跑
            isWeak = true;
        }
        else
        {
            isWeak = false;
        }
    }
    #region CORELOGIC
    #region 玩家字段
    [Header("帧同步相关属性")]
    public int PlayerId;
    public FixVector2 Position = FixVector2.Zero;
    public FixVector2 PrevPosition = FixVector2.Zero;
    public FixVector2 moveDir = FixVector2.Zero; // 玩家输入的移动方向，使用 Fix64 类型
    public Vector2 moveDir_V;
    public Vector2 Velocity_V;
    public FixVector2 Velocity = FixVector2.Zero; // 玩家当前速度，使用 Fix64 类型

    [Header("玩家状态")]
    public bool isGround;
    private bool IsRun;
    public bool isCharging;
    public bool isIdle;
    public bool isShooting;
    public bool isWeak;
    public bool isDead;

    public bool isShooted;

    public const int NORMAL_ACCEL = 30;
    public const int RUN_ACCEL = 40;
    public const int ICE_ACCEL = 1;
    public const int WEAK_ACCEL = 10;

    public const int NORMALMAXSPEED = 5;
    public const int RUNMAXSPEED = 10;
    public const int WEAKMAXSPEED = 2;

    // 冰面参数（保留）
    public Fix64 iceAcceleration = (Fix64)1;
    public Fix64 iceSpeed = (Fix64)12;
    public Fix64 Friction = (Fix64)0.98f;

    // ★ 新增：普通地面参数 ★
    [Header("普通地面参数")]
    public Fix64 normalMaxSpeed;     // 普通地面最大速度
    public Fix64 normalAccel;        // 普通地面加速度


    public const int NORAML_JUMP_SPEED = 15;
    public const int GOLD_JUMP_SPEED = 20;
    public const int WEAK_JUMP_SPEED = 6;
    public Fix64 normalJumpSpeed;     // 普通地面跳跃速度
    public Fix64 JumpAccel = (Fix64)13;          // 跳跃加速度

    public int nowGroundNum = 0;

    // ★ 新增：重力参数 ★
    [Header("重力参数")]
    public Fix64 gravity = (Fix64)(-20);           // 重力加速度（向下）
    public Fix64 maxFallSpeed = (Fix64)(-30);

    [Header("物理检测")]
    public float groundRadius;
    public Vector2 groundRadiusOff;
    public LayerMask layerMask;
    public FixVector2 ColliderSize;
    public Vector2 ColliderSize_V;

    [Header("耐力药水相关")]
    public bool IsInGlodTime;
    public float StaminaGoldTime = 5f;//耐力金持续时间
    private Coroutine staminaCoroutine;

    [Header("其他")]
    public GameObject fireObj;
    public string BulletPath;
    public AttackRay attackRay;
    #endregion

    #region 初始化
    public void Start()
    {
        jumpForce = JUMPFORCE_NORMAL;

        SpeedY_Hash = Animator.StringToHash("SpeedY");
        SpeedX_Hash = Animator.StringToHash("SpeedX");
        IsRun_Hash = Animator.StringToHash("IsRun");
        IsGround_Hash = Animator.StringToHash("IsGround");
        IsCharging_Hash = Animator.StringToHash("IsCharging");
        IsShooting_Hash = Animator.StringToHash("IsShooting");
        IsWound_Hash = Animator.StringToHash("IsWound");
        IsDead_Hash = Animator.StringToHash("IsDead");
    }

    public void Init(int id)
    {
        PlayerId = id;
        Hp = maxHp;
        // 初始化玩家状态
        isGround = false;
        IsRun = false;
        isCharging = false;
        isIdle = false;
        isShooting = false;
        isWeak = false;
        isDead = false;
        isShooted = false;
        // 初始化位置和速度
        Position = FixVector2.Zero;
        PrevPosition = FixVector2.Zero;
        Velocity = FixVector2.Zero;
        ColliderSize = new FixVector2((Fix64)ColliderSize_V.x, ColliderSize.y);
        normalJumpSpeed = (Fix64)NORAML_JUMP_SPEED;
        normalMaxSpeed = (Fix64)NORMALMAXSPEED;
        normalAccel = (Fix64)NORMAL_ACCEL;
        BulletPath = "Item/Bullet";
        attackRay = this.gameObject.GetComponent<AttackRay>();
    }
    #endregion

    #region 核心逻辑——移动，物理检测，地面检测
    // ====== 新增最小状态：跳跃缓冲与短时间着地缓冲（coyote time） ======
    public void Move(FixVector2 inputMoveDir, Fix64 deltaTime)
    {
        if(PlayerId == 1)
        {
            Debug.Log(5);
        }

        if (isDead)
        {
            Velocity.y += gravity/2 * deltaTime; // gravity < 0
            if (Velocity.y < maxFallSpeed) Velocity.y = maxFallSpeed;
            Position.y = Velocity.y;
            return;
        }
        if(!IsInGlodTime)
        {
            if (!isCharging)
            {
                if (isRun && !isWeak)//奔跑，并且不弱
                {
                    normalAccel = (Fix64)RUN_ACCEL;
                    normalMaxSpeed = (Fix64)RUNMAXSPEED;
                }
                else if (isWeak)//奔跑，但虚弱， 不奔跑但虚弱
                {
                    normalAccel = (Fix64)WEAK_ACCEL;
                    normalMaxSpeed = (Fix64)WEAKMAXSPEED;
                }
                else if (!isRun && !isWeak)//不奔跑，不虚弱
                {
                    normalAccel = (Fix64)NORMAL_ACCEL;
                    normalMaxSpeed = (Fix64)NORMALMAXSPEED;
                }
            }
        }
        // 简洁轴分离 AABB 碰撞移动
        moveDir_V = inputMoveDir.ToVector2();

        // 水平速度：线性靠近目标速度
        Fix64 targetX = inputMoveDir.x * normalMaxSpeed;
        Fix64 maxDeltaV = normalAccel * deltaTime;
        Fix64 diff = targetX - Velocity.x;
        if (Fix64.Abs(diff) <= maxDeltaV)
            Velocity.x = targetX;
        else
            Velocity.x += (Fix64)Fix64.Sign(diff) * maxDeltaV;

        // 跳跃（上升沿触发，若卡住也允许按跳尝试跳出）
        bool tryJump = inputMoveDir.y > Fix64.Zero;
        if (tryJump && isGround)
        {
            if (!IsInGlodTime)
            {
                if (isWeak) normalJumpSpeed = (Fix64)WEAK_JUMP_SPEED;
                else normalJumpSpeed = (Fix64)NORAML_JUMP_SPEED;
            }
            Velocity.y = normalJumpSpeed;
            isGround = false;
        }

        // 重力与最大下落速度
        if (!isGround)
        {
            Velocity.y += gravity * deltaTime; // gravity < 0
            if (Velocity.y < maxFallSpeed) Velocity.y = maxFallSpeed;
        }
        else if (Velocity.y < Fix64.Zero)
        {
            Velocity.y = Fix64.Zero;
        }

        // 先水平尝试
        Fix64 halfY = ColliderSize.y / (Fix64)2;
        FixVector2 tryX = new FixVector2(Position.x + Velocity.x * deltaTime, Position.y);
        if (!CheckAABB(tryX, ColliderSize))
        {
            Position.x = tryX.x;
        }
        else
        {
            Velocity.x = Fix64.Zero;
        }

        // 水平后检测脚下：若无地立即开始下落（走出悬空）
        Fix64 eps = (Fix64)0.001f;
        int footTileX = FloorToInt(Position.x);
        int footTileY = FloorToInt(Position.y - halfY - eps);
        bool hasGroundUnder = GridMgr.Instance.IsSolid(footTileX, footTileY);

        //中途插入脚下方块检测
        TileBase tileBase = GridMgr.Instance.GetGrid(footTileX, footTileY);
        if(tileBase !=  null)
        {
            if(tileBase == BagMgr.Instance.SampleList_SO.GetBagItem(1).itemData.tileSource)
            {
                nowGroundNum = 1;
            }
            else if(tileBase == BagMgr.Instance.SampleList_SO.GetBagItem(2).itemData.tileSource)
            {
                nowGroundNum = 2;
            }
            else
            {
                nowGroundNum = 0;
            }
        }
        if (nowGroundNum == 0)
        {
            normalAccel = (Fix64)NORMAL_ACCEL;
        }
        else if (nowGroundNum == 1)
        {
            normalAccel = (Fix64)ICE_ACCEL;
        }
        else if(nowGroundNum == 2)
        {
            resetTime = 5;
        }

        if (!hasGroundUnder)
        {
            isGround = false;
            Velocity.y += gravity * deltaTime;
            if (Velocity.y < maxFallSpeed) Velocity.y = maxFallSpeed;
        }
        else
        {
            if (Velocity.y < Fix64.Zero) Velocity.y = Fix64.Zero;
        }

        // 竖向尝试
        FixVector2 tryY = new FixVector2(Position.x, Position.y + Velocity.y * deltaTime);
        if (!CheckAABB(tryY, ColliderSize))
        {
            Position.y = tryY.y;
        }
        else
        {
            if (Velocity.y < Fix64.Zero)
            {
                Fix64 bottom = Position.y + Velocity.y * deltaTime - halfY;
                int tileY = FloorToInt(bottom);
                Position.y = (Fix64)(tileY + 1) + halfY;
                isGround = true;
            }
            else
            {
                Fix64 top = Position.y + Velocity.y * deltaTime + halfY;
                int tileY = FloorToInt(top);
                Position.y = (Fix64)tileY - halfY;
                isGround = false;
            }
            Velocity.y = Fix64.Zero;
        }

        // 最后脚下微调
        int footTileX2 = FloorToInt(Position.x);
        int footTileY2 = FloorToInt(Position.y - halfY - (Fix64)0.01f);
        if (GridMgr.Instance.IsSolid(footTileX2, footTileY2))
        {
            Fix64 floorY = (Fix64)(footTileY2 + 1) + halfY;
            if (Position.y < floorY) Position.y = floorY;
            isGround = true;
            Velocity.y = Fix64.Zero;
        }
        else
        {
            isGround = false;
        }

        // 如果发生重叠（卡住），尝试自动修正；若玩家按跳，优先允许跳出
        if (CheckAABB(Position, ColliderSize))
        {
            // 若玩家试图跳（按键），直接给予跳跃速度以便跳出
            if (tryJump)
            {
                Velocity.y = normalJumpSpeed;
                isGround = false;
            }

            // 仍然卡住则尝试逐步抬出或左右微移，最后作为保底让玩家跳跃
            ResolveStuck();
        }

        // 更新渲染/调试字段并保存输入
        Velocity_V = Velocity.ToVector2();
        this.moveDir = inputMoveDir;
    }

    // 尝试将玩家从方块中“抬出”。返回 true 表示已修正。
    // 策略（由简到繁）：
    // 1. 尝试按整格向上抬出（最多 maxTiles）
    // 2. 尝试按小步（stepHeight）向上抬出
    // 3. 尝试左右按整格移动
    // 4. 最后保底：赋予竖直跳跃速度（normalJumpSpeed）
    private bool ResolveStuck()
    {
        if (!CheckAABB(Position, ColliderSize)) return false;

        int maxTiles = 3;
        // 1) 整格上移尝试
        for (int t = 1; t <= maxTiles; t++)
        {
            FixVector2 pos = new FixVector2(Position.x, Position.y + (Fix64)t);
            if (!CheckAABB(pos, ColliderSize))
            {
                Position = pos;
                Velocity.y = Fix64.Zero;
                isGround = false;
                return true;
            }
        }

        // 2) 小步上移尝试（0.25 单位）
        Fix64 step = (Fix64)0.25f;
        int steps = maxTiles * 4;
        for (int i = 1; i <= steps; i++)
        {
            FixVector2 pos = new FixVector2(Position.x, Position.y + step * (Fix64)i);
            if (!CheckAABB(pos, ColliderSize))
            {
                Position = pos;
                Velocity.y = Fix64.Zero;
                isGround = false;
                return true;
            }
        }

        // 3) 左右整格微移尝试
        for (int dir = -1; dir <= 1; dir += 2)
        {
            for (int t = 1; t <= maxTiles; t++)
            {
                FixVector2 pos = new FixVector2(Position.x + (Fix64)dir * (Fix64)t, Position.y);
                if (!CheckAABB(pos, ColliderSize))
                {
                    Position = pos;
                    Velocity.x = Fix64.Zero;
                    return true;
                }
            }
        }

        // 4) 保底：直接给予跳跃速度，允许跳出
        Velocity.y = normalJumpSpeed;
        isGround = false;
        return false;
    }

    // 最简单的 AABB 碰撞检测：把 AABB 映射到 tile 网格，任一 tile 为实心即碰撞
    private bool CheckAABB(FixVector2 pos, FixVector2 size)
    {
        Fix64 halfX = size.x / (Fix64)2;
        Fix64 halfY = size.y / (Fix64)2;

        int minX = FloorToInt(pos.x - halfX);
        int maxX = FloorToInt(pos.x + halfX);
        int minY = FloorToInt(pos.y - halfY);
        int maxY = FloorToInt(pos.y + halfY);

        for (int x = minX; x <= maxX; x++)
        {
            for (int y = minY; y <= maxY; y++)
            {
                if (GridMgr.Instance.IsSolid(x, y)) return true;
            }
        }
        return false;
    }

    // Fix64 -> int 向下取整（基于 raw 值），与定点实现兼容
    private int FloorToInt(Fix64 v)
    {
        long raw = v.RawValue;
        long one = 1L << Fix64.FRACTIONAL_PLACES;
        if (raw >= 0) return (int)(raw / one);
        // 负数向下取整
        return (int)(-(((-raw) + one - 1) / one));
    }
    #endregion

    #region 玩家方法
    public void BurnCheck()
    {
        if (nowGroundNum == 2 && burnCoroutine == null)
        {
            burnCoroutine = StartCoroutine(Burn());
        }
    }

    private IEnumerator Burn()
    {
        WaitForSeconds wait = new WaitForSeconds(BurnSingleTime);//声明每秒等待变量
        while (resetTime > 0)//当重置时间不为零
        {
            if (resetTime > 0)//进入燃烧
            {
                Wound(BurnDamage);//造成伤害
            }

            yield return wait;//等待秒数

            resetTime -= BurnSingleTime;//减去等待秒数
            if (resetTime <= 0) resetTime = 0;//检查重置时间
        }
        burnCoroutine = null;
    }

    public void Wound(float AttackValue)
    {
        if (Hp - AttackValue > 0)
        {
            Hp -= (int)AttackValue;
            GamePanel.Instance.Update_Hp(Hp, maxHp);
            animator.SetTrigger(IsWound_Hash);
        }
        else
        {
            Hp = 0;
            Dead();
        }
    }

    public void Dead()
    {
        if(fireObj != null)
        {
            Destroy(fireObj);
        }
        InputMgr.Instance.OnDisable();
        // 设置动画参数（所有客户端都要看到这个角色死亡）
        animator.SetBool(IsDead_Hash, true);
        isDead = true;
    }
    #endregion

    #region 角色翻转
    private float targetScaleX = 1f;  // 目标方向
    public void Flip()
    {
        if (isCharging)
        {
            if (Camera.main.ScreenToWorldPoint(Input.mousePosition).x - this.transform.position.x > 0) targetScaleX = 1;
            else if (Camera.main.ScreenToWorldPoint(Input.mousePosition).x - this.transform.position.x < 0) targetScaleX = -1;
        }
        else
        {
            // 检测输入，设置目标方向
            if (moveDir_V.x > 0) targetScaleX = 1;
            else if (moveDir_V.x < 0) targetScaleX = -1;
        }

        // 当前朝向
        float currentX = transform.localScale.x;

        // 如果还没到达目标，平滑插值
        if (Mathf.Abs(currentX - targetScaleX) > 0.01f)
        {
            float newX = Mathf.Lerp(currentX, targetScaleX, flipSpeed * Time.deltaTime);
            transform.localScale = new Vector3(newX, 1, 1);
        }
        else
        {
            // 接近目标时直接设置，避免抖动
            transform.localScale = new Vector3(targetScaleX, 1, 1);
        }
    }
    #endregion

    #region 状态机控制相关
    private void AnimatorUpdate()
    {
        animator.SetFloat(SpeedX_Hash, Mathf.Abs(moveDir_V.x));
        animator.SetFloat(SpeedY_Hash, moveDir_V.y);
        animator.SetBool(IsRun_Hash, isRun);
        animator.SetBool(IsGround_Hash, isGround);
        animator.SetBool(IsCharging_Hash, isCharging);
        animator.SetBool(IsShooting_Hash, isShooting);
        animator.SetBool(IsDead_Hash, isDead);
    }
    #endregion

    #region 帧同步方法
    public void RecordLastPos()
    {
        PrevPosition = Position;
    }

    public void updateRenderPosition(float interpolation)
    {
        Vector3 renderPos = Vector3.Lerp(
            PrevPosition.ToVector2(),
            Position.ToVector2(),
            interpolation
        );
        transform.position = renderPos;
    }
    #endregion

    #region 瓦片操作
    /// <summary>
    /// 创造瓦片
    /// </summary>
    /// <param name="context"></param>
    public void DoGrid()
    {
        if (BagMgr.Instance.bagData_SO.GetBagItem(GamePanel.Instance.nowIndex).itemData == null) return;
        Vector2 mousePos2D = Mouse.current.position.ReadValue();
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(new Vector3(mousePos2D.x, mousePos2D.y, 0));
        mousePos.z = 0;
        Vector2 rayDic = Vector2.zero;

        Vector3Int sellPos = GridMgr.Instance.grid.WorldToCell(mousePos);//一系列计算得到网格坐标
        if (Physics2D.Raycast(mousePos, rayDic, 100f, 1 << LayerMask.NameToLayer("Player")))//射线检测
        {
            Debug.DrawRay(mousePos, Vector2.down * 100f, Color.red, 10f);  
        }
        else
        {
            if (BagMgr.Instance.bagData_SO.GetBagItem(GamePanel.Instance.nowIndex).itemAmount == 0) return;//背包物品已用光
            if (BagMgr.Instance.bagData_SO.GetBagItem(GamePanel.Instance.nowIndex).itemData.itemType == E_ITEM_TYPE.Block)//当前物品是方块
            {
                ResetCreateTile(sellPos, BagMgr.Instance.bagData_SO.GetBagItem(GamePanel.Instance.nowIndex).itemData.itemID);
            }

            if (BagMgr.Instance.bagData_SO.GetBagItem(GamePanel.Instance.nowIndex).itemData.itemType == E_ITEM_TYPE.prop)//如果是药水
            {
                BagMgr.Instance.bagData_SO.BagItemNumUpdate(-1);
                ResetUsedProp(BagMgr.Instance.bagData_SO.GetBagItem(GamePanel.Instance.nowIndex).itemData.itemID);
            }
        }
    }

    private void ResetUsedProp(int ItemID, RpcParams rpcParams = default)
    {
        PlayerObj player = PlayerMgr.Instance.GetPlayer(NetRoleMgr.Instance.LocalPlayerId);
        if (player == null) return;

        // 在目标玩家上执行道具效果
        switch (ItemID)
        {
            case 4: // 回血
                if (player.Hp < 10)
                {
                    int newHp = player.Hp + UnityEngine.Random.Range(1, 5);
                    player.Hp = Mathf.Min(newHp, 10);
                    GamePanel.Instance.Update_Hp(Hp, maxHp);
                }
                break;
            case 5: // 耐力药水
                if (player.IsInGlodTime)
                {
                    player.Wound(1);
                    return;
                }
                if (player.staminaCoroutine == null)
                {
                    player.staminaCoroutine = player.StartCoroutine(GoldTime());
                }
                break;
            default:
                Debug.Log($"!!未找到道具使用方法，请检查道具ID {ItemID}");
                break;
        }
    }

    private IEnumerator GoldTime()
    {
        WaitForSeconds wait = new WaitForSeconds(StaminaGoldTime);
        IsInGlodTime = true;
        normalAccel = (Fix64)RUN_ACCEL;
        normalMaxSpeed = (Fix64)RUNMAXSPEED;
        normalJumpSpeed = (Fix64)GOLD_JUMP_SPEED;
        GamePanel.Instance.IsStaminaGoldChenge();
        yield return wait;
        IsInGlodTime = false;
        normalAccel = (Fix64)NORMAL_ACCEL;
        normalMaxSpeed = (Fix64)NORMALMAXSPEED;
        normalJumpSpeed = (Fix64)NORAML_JUMP_SPEED;
        GamePanel.Instance.IsStaminaGoldChenge();
        staminaCoroutine = null;
    }

    private void ResetCreateTile(Vector3Int sellPos, int ItemID)
    {
        ItemData_SO data = BagMgr.Instance.SampleList_SO.GetBagItem(ItemID).itemData;
        CreateBlockCD = data.CreateCD;
        if (Time.time - lastUseTime <= CreateBlockCD)
        {
            return;
        }
        TileBase tile = data.tileSource;
        Debug.Log(tile);
        if (GridMgr.Instance.map.GetTile(sellPos) == null)
        {
            GridMgr.Instance.CreateGrid(sellPos, tile, ItemID);
        }
        else if (GridMgr.Instance.map.GetTile(sellPos) == tile)
        {
            GridMgr.Instance.DestroyGrid(sellPos);
        }
        lastUseTime = Time.time;
    }
    #endregion

    #region 攻击操作
    //public void GetShootInput(InputAction.CallbackContext context)
    //{
    //    Shoot();
    //    isCharging = false;
    //    isShooting = true;
    //    speed = WALKSPEED;

    //    // 启动协程，0.2秒后将 isShooting 设为 false
    //    Coroutine c1 = StartCoroutine(ResetShootingAfterDelay(0.2f));
    //}

    public void Shoot(bool isOn)
    {
        isShooting = isOn;
    }

    public void DoShoot()
    {
        isShooted = true;
        //// 优先从池中取子弹，若无则从资源加载实例化
        //GameObject bulletGO = PoolMgr.Instance.GetObjInPool("Items/Bullet", FirePos.position, Quaternion.identity);
        //if (bulletGO == null)
        //{
        //    GameObject prefab = Resources.Load<GameObject>(BulletPath);
        //    if (prefab == null)
        //    {
        //        Debug.LogError($"Shoot: 无法加载子弹资源，路径={BulletPath}");
        //        return;
        //    }
        //    bulletGO = GameObject.Instantiate(prefab, FirePos.position, Quaternion.identity);
        //}

        //// 获取脚本与刚体
        //BulletObj bulletScript = bulletGO.GetComponent<BulletObj>();
        //Rigidbody2D rb = bulletGO.GetComponent<Rigidbody2D>();

        //// 计算从玩家到鼠标的方向（与 DoGrid 一致的屏转世界方式）
        //Vector2 mouseScreen = Mouse.current.position.ReadValue();
        //Vector3 mouseWorld = Camera.main.ScreenToWorldPoint(new Vector3(mouseScreen.x, mouseScreen.y, 0));
        //mouseWorld.z = 0f;
        //Vector2 dir = (mouseWorld - transform.position);
        //if (dir.sqrMagnitude <= Mathf.Epsilon) dir = Vector2.right; // 保护
        //dir.Normalize();

        //// 使用子弹自身配置速度（没有则回退到玩家的 bulletSpeed）
        //float speed = (bulletScript != null && bulletScript.bulletSpeed > 0f) ? bulletScript.bulletSpeed : this.bulletSpeed;

        //if (rb != null)
        //{
        //    rb.velocity = dir * speed;
        //}

        //if (bulletScript != null)
        //{
        //    // 记录射手 id（尽量用 PlayerId 作标识）
        //    bulletScript.shooterId = (ulong)PlayerId;
        //}
        //isShooted = true;


        // 1. 从池中获取子弹（已自动激活，并在服务器上执行了 Spawn）
        GameObject newBullet = PoolMgr.Instance.GetObjInPool("Items/Bullet", FirePos.position, Quaternion.FromToRotation(Vector2.right, attackRay.dic));

        //// 2. 设置位置和旋转（不再 Instantiate）
        //newBullet.transform.position = FirePos.position;
        //newBullet.transform.rotation = Quaternion.FromToRotation(Vector2.right, AttackRay.dic);

        // 3. 设置射击者 ID
        BulletObj bulletScript = newBullet.GetComponent<BulletObj>();
        bulletScript.shooterId = (ulong)PlayerId;

        // 4. 设置速度（如果需要网络同步，请考虑使用 NetworkRigidbody2D）
        Rigidbody2D rb = newBullet.GetComponent<Rigidbody2D>();
        rb.velocity = attackRay.dic * bulletSpeed;
    }

    public void Charging(bool isOn)
    {
        isCharging = isOn;
        isShooted = false;

        if (isOn)
        {
            // 开始充能：减速
            normalMaxSpeed = (Fix64)WEAKMAXSPEED;
            normalAccel = (Fix64)WEAK_ACCEL;
            // 取消射击请求以保持互斥
            isShooting = false;
        }
        else
        {
            // 结束充能：恢复默认移动参数（Move 方法会在下一帧根据 isRun/isWeak/IsInGlodTime 进一步调整）
            if(IsInGlodTime)
            {
                normalMaxSpeed = (Fix64)RUNMAXSPEED;
                normalAccel = (Fix64)RUN_ACCEL;
            }
            else
            {
                normalMaxSpeed = (Fix64)NORMALMAXSPEED;
                normalAccel = (Fix64)NORMAL_ACCEL;
            }
        }
    }
    #endregion

    #region 奔跑操作
    public void DoRun(bool isRunbool)
    {
        isRun = isRunbool;
    }
    #endregion

    #region 其他
    
    #endregion
    #endregion

}