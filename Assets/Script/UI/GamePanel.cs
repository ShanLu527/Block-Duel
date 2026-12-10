using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class GamePanel : NetworkBehaviour
{
    private static GamePanel instance;

    public static GamePanel Instance => instance;

    private void Awake()
    {
        instance = this as GamePanel;
    }

    [Header("物品选择")]
    public InputAction scrollAction;
    public int nowIndex = 1;
    public List<GameObject> Grids = new List<GameObject>(4);

    [Header("血条组件")]
    public Image Hp_Red;
    public Image Hp_Green;

    [Header("耐力条组件")]
    public bool isRun;
    public Image Stamina_Yellow;
    public Image Stamina_Gold;
    public float STAAddSpeed;
    public float STADecreaseSpeed;

    private void OnEnable()
    {
        // 启用输入并监听事件
        scrollAction.Enable();
        scrollAction.performed += OnScrollPerformed;
    }

    public void Start()
    {
        GridsIconUpdate();
        GridsNumUpdate();
    }

    private void GridsIconUpdate()
    {
        for(int i = 0; i < Grids.Count; i++)
        {
            Transform child = Grids[i].transform.GetChild(1);
            Image image = child.GetComponent<Image>();
            if(BagMgr.Instance.bagData_SO.bagList[i].itemData != null)
            {
                image.sprite = BagMgr.Instance.bagData_SO.bagList[i].itemData.itemIcon;
            }
        }
    }

    public void GridsNumUpdate()
    {
        for(int i = 1; i < Grids.Count; i++)
        {
            Transform itemNum = Grids[i].transform.GetChild(3);
            Text text = itemNum.GetComponent<Text>();
            text.text = BagMgr.Instance.bagData_SO.bagList[i].itemAmount.ToString();
        }
    }

    private void OnScrollPerformed(InputAction.CallbackContext context)
    {
        float scrollValue = context.ReadValue<Vector2>().y;
        if (scrollValue > 0)//索引减
        {
            // 向上滚动
            nowIndex--;
            // 在这里添加向上滚动的逻辑
            if (nowIndex < 1)
            {
                nowIndex = 3;
            }
        }
        else if (scrollValue < 0)//索引加
        {
            // 向下滚动
            nowIndex++;
            // 在这里添加向下滚动的逻辑
            if (nowIndex > 3)
            {
                nowIndex = 1;
            }
        }
        GridSelectUpdate(nowIndex);
    }

    public void GridSelectUpdate(int nowindex)
    {
        for(int i = 1; i <= 3; i++)
        {
            Transform child = Grids[i].transform.GetChild(0);
            if (i == nowindex)
            {
                child.gameObject.SetActive(true);
            }
            else
            {
                child.gameObject.SetActive(false);
            }
        }
    }

    public void IsStaminaGoldChenge()
    {
        if(Stamina_Gold.gameObject.activeSelf)
        {
            Stamina_Gold.gameObject.SetActive(false);
        }
        else
        {
            Stamina_Gold.gameObject.SetActive(true);
        }
    }

    private void OnDisable()
    {
        scrollAction.performed -= OnScrollPerformed;
        scrollAction.Disable();
    }

    // Update is called once per frame
    void Update()
    {
        #region 血条相关
        if (Hp_Red.fillAmount > Hp_Green.fillAmount)
        {
            Hp_Red.fillAmount -= Time.deltaTime / 0.5f;
        }
        else if (Hp_Red.fillAmount < Hp_Green.fillAmount - 0.5f)
        {
            Hp_Red.fillAmount += Time.deltaTime / 0.5f;
        }
        #endregion

        #region 耐力条相关
        if(isRun)
        {
            if(Stamina_Yellow.fillAmount > 0)
            {
                Stamina_Yellow.fillAmount -= Time.deltaTime * STADecreaseSpeed;
            }
        }
        else
        {
            if (Stamina_Yellow.fillAmount <= 1)
            {
                Stamina_Yellow.fillAmount += Time.deltaTime * STAAddSpeed;
            }
        }
        #endregion
    }

    public void Update_Hp(float nowHp, float maxHp)
    {
        Hp_Green.fillAmount = nowHp / maxHp;
    }
}
