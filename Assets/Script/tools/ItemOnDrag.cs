////using DG.Tweening;
////using System.Collections;
////using System.Collections.Generic;
////using Unity.VisualScripting;
////using UnityEngine;
////using UnityEngine.EventSystems;
////using UnityEngine.UI;

////public class ItemOnDrag : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
////{
////    [Header("基础控件")]
////    public GameObject cloneObj;
////    public ItemData_SO itemData;
////    public CanvasGroup nowCanvas;

////    [Header("动画参数")]
////    public float scaleDuration = 0.2f;
////    public Vector3 scaleFactor = new Vector3(1.2f, 1.2f, 1.2f);
////    public Ease scaleEase = Ease.OutBack;

////    public void OnPointerDown(PointerEventData eventData)
////    {
////        //    cloneObj = GameObject.Instantiate(this.gameObject, this.transform.parent);
////        //    CanvasGroup canvasGroup = cloneObj.AddComponent<CanvasGroup>();
////        //    canvasGroup.blocksRaycasts = false;
////        //    Button cloneBtn = cloneObj.GetComponent<Button>();
////        //    if (cloneBtn != null) cloneBtn.interactable = false;
////    }

////    public void OnBeginDrag(PointerEventData eventData)
////    {
////        PrepareController.Instance.CanvasSet(false);
////        PrepareController.Instance.prepareView.DescriptionText.text = itemData.itemDescription;
////        cloneObj = GameObject.Instantiate(this.gameObject, this.transform.parent.parent.parent.parent);
////        nowCanvas = cloneObj.GetComponent<CanvasGroup>();
////        nowCanvas.alpha = 1f;
////        nowCanvas.blocksRaycasts = false;
////        Button cloneBtn = cloneObj.GetComponent<Button>();
////        if (cloneBtn != null) cloneBtn.interactable = false;
////        DOScale(cloneObj, true);
////    }

////    public void OnDrag(PointerEventData eventData)
////    {
////        if (cloneObj != null)
////        {
////            cloneObj.transform.position = eventData.position;
////        }
////    }

////    public void OnEndDrag(PointerEventData eventData)
////    {
////        PrepareController.Instance.CanvasSet(true);
////        nowCanvas.blocksRaycasts = true;
////        GameObject BagSlotObj = eventData.pointerCurrentRaycast.gameObject;
////        string nowSlotName = BagSlotObj.name;
////        switch (nowSlotName)
////        {
////            case "Weapon":
////                if (itemData.itemType == E_ITEM_TYPE.Weapon)
////                {
////                    WorkFunc(0);
////                }
////                break;
////            case "Props1":
////                if (itemData.itemType == E_ITEM_TYPE.prop || itemData.itemType == E_ITEM_TYPE.Block)
////                {
////                    WorkFunc(1);
////                }
////                break;
////            case "Props2":
////                if (itemData.itemType == E_ITEM_TYPE.prop || itemData.itemType == E_ITEM_TYPE.Block)
////                {
////                    WorkFunc(2);
////                }
////                break;
////            case "Props3":
////                if (itemData.itemType == E_ITEM_TYPE.prop || itemData.itemType == E_ITEM_TYPE.Block)
////                {
////                    WorkFunc(3);
////                }
////                break;
////             default:
////                Destroy(cloneObj);
////                break;
////        }
////    }
////    public void WorkFunc(int index)
////    {
////        if(itemData != BagMgr.Instance.bagData_SO.GetBagItem(index).itemData && BagMgr.Instance.bagData_SO.GetBagItem(index).itemData != null)
////        {
////            Destroy(cloneObj);
////            return;
////        }
////        if (PrepareController.Instance.ChangeNowGoldNum(-itemData.NeedGoldNum))
////        {
////            BagMgr.Instance.bagData_SO.BagItemUpdate(index, itemData, itemData.OneGroupNum);
////            PrepareController.Instance.UpdateBagList(index, itemData);
////        }
////        PrepareController.Instance.UpdateGoldUI();
////        Destroy(cloneObj);
////    }

////    public void DOScale(GameObject obj, bool isOn = true)
////    {
////        if (isOn)
////        {
////            obj.transform.DOScale(scaleFactor, scaleDuration).SetEase(scaleEase);
////        }
////        else
////        {
////            obj.transform.DOScale(Vector3.one, scaleDuration).SetEase(scaleEase);
////        }
////    }
////}

using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ItemOnDrag : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [Header("基础控件")]
    public ItemData_SO itemData;          // 当前物品数据
    private GameObject cloneObj;          // 拖拽时的克隆体
    private CanvasGroup cloneCanvasGroup; // 克隆体的CanvasGroup

    [Header("动画参数")]
    public float scaleDuration = 0.2f;
    public Vector3 scaleFactor = new Vector3(1.2f, 1.2f, 1.2f);
    public Ease scaleEase = Ease.OutBack;


    public void OnBeginDrag(PointerEventData eventData)
    {
        PrepareController.Instance.CanvasSet(false);
        PrepareController.Instance.prepareView.DescriptionText.text = itemData.itemDescription;

        Canvas rootCanvas = GetComponentInParent<Canvas>();
        cloneObj = Instantiate(gameObject, rootCanvas.transform, false);

        CanvasGroup[] allCGs = cloneObj.GetComponentsInChildren<CanvasGroup>(true);
        foreach (var cg in allCGs)
        {
            cg.alpha = 1f;
            cg.blocksRaycasts = false;   // 拖拽时不阻挡射线
        }

        cloneCanvasGroup = cloneObj.GetComponent<CanvasGroup>();
        if (cloneCanvasGroup == null)
            cloneCanvasGroup = cloneObj.AddComponent<CanvasGroup>();
        cloneCanvasGroup.alpha = 1f;
        cloneCanvasGroup.blocksRaycasts = false;

        Image[] images = cloneObj.GetComponentsInChildren<Image>(true);
        foreach (var img in images)
        {
            img.color = Color.white;
        }

        Text[] texts = cloneObj.GetComponentsInChildren<Text>(true);
        foreach (var txt in texts)
        {
            txt.color = Color.white;
        }

        Button btn = cloneObj.GetComponent<Button>();
        if (btn != null) btn.interactable = false;

        DOScale(cloneObj, true);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (cloneObj != null)
        {
            cloneObj.transform.position = eventData.position;
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        PrepareController.Instance.CanvasSet(true);
        if (cloneCanvasGroup != null)
        {
            cloneCanvasGroup.blocksRaycasts = true;
        }

        GameObject slotObj = eventData.pointerCurrentRaycast.gameObject;
        bool isPlaced = false;

        if (slotObj != null)
        {
            string slotName = slotObj.name;
            switch (slotName)
            {
                case "Weapon":
                    if (itemData.itemType == E_ITEM_TYPE.Weapon)
                    {
                        WorkFunc(0);
                        isPlaced = true;
                    }
                    break;
                case "Props1":
                    if (itemData.itemType == E_ITEM_TYPE.prop || itemData.itemType == E_ITEM_TYPE.Block)
                    {
                        WorkFunc(1);
                        isPlaced = true;
                    }
                    break;
                case "Props2":
                    if (itemData.itemType == E_ITEM_TYPE.prop || itemData.itemType == E_ITEM_TYPE.Block)
                    {
                        WorkFunc(2);
                        isPlaced = true;
                    }
                    break;
                case "Props3":
                    if (itemData.itemType == E_ITEM_TYPE.prop || itemData.itemType == E_ITEM_TYPE.Block)
                    {
                        WorkFunc(3);
                        isPlaced = true;
                    }
                    break;
                default:
                    break;
            }
        }

        if (!isPlaced && cloneObj != null)
        {
            Destroy(cloneObj);
        }
    }

    public void WorkFunc(int index)
    {
        if (itemData != BagMgr.Instance.bagData_SO.GetBagItem(index).itemData &&
            BagMgr.Instance.bagData_SO.GetBagItem(index).itemData != null)
        {
            if (cloneObj != null) Destroy(cloneObj);
            return;
        }

        if (PrepareController.Instance.ChangeNowGoldNum(-itemData.NeedGoldNum))
        {
            BagMgr.Instance.bagData_SO.BagItemUpdate(index, itemData, itemData.OneGroupNum);
            PrepareController.Instance.UpdateBagList(index, itemData);
        }

        PrepareController.Instance.UpdateGoldUI();

        if (cloneObj != null) Destroy(cloneObj);
    }

    private void DOScale(GameObject obj, bool isEnlarge)
    {
        if (isEnlarge)
        {
            obj.transform.DOScale(scaleFactor, scaleDuration).SetEase(scaleEase);
        }
        else
        {
            obj.transform.DOScale(Vector3.one, scaleDuration).SetEase(scaleEase);
        }
    }
}