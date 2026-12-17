using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Room : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private RoomType _roomType;
    [SerializeField] private int _stageID;
    [SerializeField] private Room[] _nextroom;
    [SerializeField] private Image _roomImage;
    [SerializeField, Min(1f)] private float _bossIconScale = 1.8f;

    [Header("-----選択可能演出-----")]
    [SerializeField] private float _pulseScale = 1.15f;
    [SerializeField] private float _pulseDuration = 0.6f;

    private const float HoverScale = 1.3f;
    private const float HoverDuration = 0.15f;

    private MapManager _mapManager;
    private int _floorIndex;
    private int _roomIndex;
    private Vector3 _defaultScale;
    private Vector3? _initialScale;
    private Tween _scaleTween;
    private bool _isHovered;
    private bool _isSelectable;

    private bool IsBossRoom => _roomType == RoomType.Boss || _roomType == RoomType.Cronicle
        || _roomType == RoomType.Kairos || _roomType == RoomType.Kama;

    public Room[] NextRooms => _nextroom;

    /// <summary>
    /// ルーム情報セット
    /// </summary>
    public void SetRoomData(GenerateRoomData roomData, MapManager mapManager)
    {
        _roomType = roomData.RoomType;
        _stageID = roomData.StageID;
        _floorIndex = roomData.FloorIndex;
        _roomIndex = roomData.RoomIndex;
        _mapManager = mapManager;
        _roomImage.sprite = _mapManager.RoomIconData.GetSprite(_roomType);
        _initialScale ??= transform.localScale;
        _defaultScale = _initialScale.Value * (IsBossRoom ? _bossIconScale : 1f);
        transform.localScale = _defaultScale;
    }

    public void SetNextRoom(Room[] nextRoom)
    {
        _nextroom = nextRoom;
    }

    /// <summary>
    /// 選択可能かどうかを設定し、見た目(拡大縮小アニメーション)にも反映する
    /// </summary>
    public void SetSelectable(bool selectable)
    {
        if (_isSelectable == selectable)
            return;

        _isSelectable = selectable;
        if (isActiveAndEnabled && !_isHovered)
            UpdateScale();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        _isHovered = true;
        UpdateScale();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        _isHovered = false;
        UpdateScale();
    }

    private void UpdateScale()
    {
        _scaleTween?.Kill();
        float scale = _isHovered ? HoverScale : 1f;
        _scaleTween = transform.DOScale(_defaultScale * scale, HoverDuration)
            .SetEase(Ease.OutQuad);

        if (!_isHovered && _isSelectable)
            _scaleTween.OnComplete(StartPulse);
    }

    private void StartPulse()
    {
        _scaleTween = transform.DOScale(_defaultScale * _pulseScale, _pulseDuration)
            .SetEase(Ease.InOutSine)
            .SetLoops(-1, LoopType.Yoyo);
    }

    private void OnEnable()
    {
        if (_isSelectable)
            StartPulse();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        CriAudioManager.Instance.PlaySe("SE_ButtonClick");
        if (!_isSelectable)
        {
            Debug.Log("今は選択できない部屋");
            return;
        }

        if (_roomType == RoomType.Event)
        {
            FadeManager.Instance.FadePanel(false, () =>
            {
                _mapManager.OpenEventPanel(_roomIndex, _stageID);
                FadeManager.Instance.FadePanel(true, () =>
                {
                    _mapManager.EventTextAnimation();
                });
            });
        }
        else if (_roomType == RoomType.Shop)
        {
            FadeManager.Instance.FadePanel(false, () =>
            {
                _mapManager.OpenShopPanel(_roomIndex);
                FadeManager.Instance.FadePanel(true, () => _mapManager.ShopGreeding());
            });
        }
        else if (IsBossRoom)
        {
            GameManager.Instance.StageID = _stageID;
            _mapManager.MoveTo(_roomIndex, true);
        }
        else if (_roomType == RoomType.Rest)
        {
            FadeManager.Instance.FadePanel(false, () =>
            {
                _mapManager.OpenEnhancePanel(_roomIndex);
                FadeManager.Instance.FadePanel(true,() =>
                {
                    _mapManager.EnhanceTextAnimation();
                });
            });
        }
        else
        {
            GameManager.Instance.StageID = _stageID;
            _mapManager.MoveTo(_roomIndex);
        }
    }

    private void OnDisable()
    {
        _scaleTween?.Kill();
        _scaleTween = null;
        _isHovered = false;
        transform.localScale = _defaultScale;
    }
}