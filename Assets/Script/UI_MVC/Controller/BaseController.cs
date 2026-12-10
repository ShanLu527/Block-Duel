using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class BaseController<T> : MonoBehaviour where T : BaseController<T>
{
    private static T instance;

    public static T Instance => instance;

    public static void ShowMe(string PanelPath, bool isDO = true)
    {
        if (instance == null)
        {
            GameObject res = Resources.Load<GameObject>(PanelPath);
            if(res == null)
            {
                Debug.Log("未在Resources中检索到"+ typeof(T).Name + "面板");
                return;
            }
            GameObject resObj =  GameObject.Instantiate(res);
            resObj.transform.SetParent(GameObject.Find("Canvas").transform, false);

            instance = resObj.GetComponent<T>();
        }
        instance.gameObject.SetActive(true);
        if(isDO)
        {
            RectTransform rect = instance.GetComponent<RectTransform>();
            CanvasGroup canvasGroup = instance.GetComponent<CanvasGroup>();
            if(rect == null)
            {
                rect = instance.gameObject.AddComponent<RectTransform>();
            }
            if (canvasGroup == null)
            {
                canvasGroup = instance.gameObject.AddComponent<CanvasGroup>();
            }
            Sequence seq = DOTween.Sequence();
            seq.Append(canvasGroup.DOFade(0, 0f))                    // 初始透明
                .Append(canvasGroup.DOFade(1, 0.3f))                  // 淡入
                .Join(rect.DOScale(Vector3.one, 0.5f).From(Vector3.one * 0.3f));// 同时放大
        }
    }

    public void HideMe(bool isDO = true)
    {
        if (instance != null)
        {
            if (isDO)
            {
                RectTransform rect = instance.GetComponent<RectTransform>();
                CanvasGroup canvasGroup = instance.GetComponent<CanvasGroup>();
                if (rect == null)
                {
                    rect = instance.gameObject.AddComponent<RectTransform>();
                }
                if (canvasGroup == null)
                {
                    canvasGroup = instance.gameObject.AddComponent<CanvasGroup>();
                }
                Sequence seq = DOTween.Sequence();
                    seq.Append(canvasGroup.DOFade(0, 0.4f))                  // 淡出
                       .Join(rect.DOScale(Vector3.one * 0.3f, 0.4f))         // 同时缩小
                       .OnComplete(() => gameObject.SetActive(false));       // 完成后隐藏
                    return;
            }
            else
            {
                gameObject.SetActive(false);
            }
        }
    }

    protected virtual void Awake()
    {
        //子类去获取同样挂载在一个对象上的 view脚本
    }

    protected virtual void OnDestroy()
    {

    }
}
