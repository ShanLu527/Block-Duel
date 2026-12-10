using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;

public class DOButtonMove : MonoBehaviour,
    IPointerEnterHandler,
    IPointerExitHandler,
    IPointerClickHandler
{
    [Header("悬停放大")]
    public float hoverScale = 1.2f;
    public float hoverDuration = 0.2f;
    public Ease hoverEase = Ease.OutBack;

    [Header("点击按下")]
    public float clickScale = 0.8f;      // 点击时缩小倍数
    public float clickDuration = 0.1f;

    [Header("恢复")]
    public float returnDuration = 0.2f;

    private Vector3 originalScale;
    private Tweener currentTween;

    void Start()
    {
        originalScale = transform.localScale;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        currentTween?.Kill();
        currentTween = transform.DOScale(originalScale * hoverScale, hoverDuration)
                                .SetEase(hoverEase);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        currentTween?.Kill();
        currentTween = transform.DOScale(originalScale, returnDuration)
                                .SetEase(Ease.OutQuad);
    }

    // 鼠标点击
    public void OnPointerClick(PointerEventData eventData)
    {
        currentTween?.Kill();
        transform.localScale = originalScale;
        currentTween = transform.DOScale(originalScale, clickDuration)
                                .From(originalScale * clickScale)
                                .SetEase(Ease.OutQuad);
    }
}
