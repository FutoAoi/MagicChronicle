using DG.Tweening;
using UnityEngine;

public class StaffrollAnimation : MonoBehaviour
{
    public bool IsPlaying => _tween != null && _tween.IsActive() && _tween.IsPlaying();
    [SerializeField] private RectTransform _staffrollTr;
    [SerializeField] private Vector3 _startPos;
    [SerializeField] private Vector3 _endPos;
    [SerializeField] private float _scrollSpeed = 100f;

    private Tween _tween;
    public void StartScroll()
    {
        _staffrollTr.localPosition = _startPos;
        _tween = _staffrollTr.DOAnchorPosY(_endPos.y,_scrollSpeed)
            .SetSpeedBased()
            .SetEase(Ease.Linear)
            .OnComplete(() =>
            {
                
            });
    }
}
