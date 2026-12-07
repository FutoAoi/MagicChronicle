using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class UIManager_Clear : UIManagerBase
{
    [Header("-----参照-----")]
    [SerializeField] private EndingTextDataBase _endingTextDataBase;
    [SerializeField] private ClearTextAnimation _clearTextAnimation;
    [SerializeField] private GameObject _toggle;

    [Header("-----設定-----")]
    [SerializeField] private float _startTime = 0.5f;

    public override void InitUI()
    {
        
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
            ToggleActive(false);
            _clearTextAnimation.NextText(textData);
            yield return new WaitUntil(() =>
                Pointer.current != null &&
                Pointer.current.press.wasPressedThisFrame &&
                !_clearTextAnimation.IsPlaying);
        }
    }

    public void ToggleActive(bool isActive)
    {
        _toggle.SetActive(isActive);
    }
}
