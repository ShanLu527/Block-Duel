using UnityEngine;

public class BagMgr : MonoBehaviour
{
    private static BagMgr instance;
    public static BagMgr Instance => instance;

    [Header("背包物品列表")]
    public BagData_SO bagData_SO;
    public BagData_SO SampleList_SO;

    public BagData_SO WareHouseFrProps;
    public BagData_SO WareHouseForWeapen;
    public BagData_SO WareHouseForBlock;

    private void Awake()
    {
        // 单例检查：如果已经存在实例且不是自己，则销毁当前对象
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);
    }
}