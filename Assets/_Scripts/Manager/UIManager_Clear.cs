using DG.Tweening;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class UIManager_Clear : UIManagerBase
{
    [Header("-----参照-----")]
    [SerializeField] private EndingTextDataBase _endingTextDataBase;
    [SerializeField] private ClearTextAnimation _clearTextAnimation;
    [SerializeField] private StaffrollAnimation _staffrollAnimation;
    [SerializeField] private TextMeshProUGUI _tyText;

    [Header("-----設定-----")]
    [SerializeField] private float _startTime = 0.5f;

    public override void InitUI()
    {
        _tyText.color = new Color(_tyText.color.r, _tyText.color.g, _tyText.color.b, 0f);
    }

    public override void UpdateCostUI()
    {
        
    }

    protected override void Start()
    {
        base.Start();
        StartCoroutine(StartClearTextAnimation());
    }

    private IEnumerator StartClearTextAnimation()
    {
        yield return new WaitForSeconds(_startTime);
        foreach (var textData in _endingTextDataBase.Texts)
        {
            _clearTextAnimation.NextText(textData);
            yield return new WaitUntil(() =>
                Pointer.current != null &&
                Pointer.current.press.wasPressedThisFrame &&
                !_clearTextAnimation.IsPlaying);
        }
        _clearTextAnimation.InvisibleAnimation();
        _staffrollAnimation.gameObject.SetActive(true);
        _staffrollAnimation.StartScroll();
        yield return new WaitUntil(() => !_staffrollAnimation.IsPlaying);

        _tyText.DOFade(1f, 0.5f).SetEase(Ease.Linear);
        yield return new WaitUntil(() =>
                Pointer.current != null &&
                Pointer.current.press.wasPressedThisFrame);

        GameManager.Instance.SceneChange(SceneType.TitleScene);
    }
}
