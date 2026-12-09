using DG.Tweening;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ClearTextAnimation : MonoBehaviour
{
    public bool IsPlaying => _tweener != null && _tweener.IsActive() && _tweener.IsPlaying();
    [Header("-----参照-----")]
    [SerializeField] private TextMeshProUGUI _text;
    [SerializeField] private Image _toggle;
    [SerializeField] private RectTransform _toggleTr;
    [SerializeField] private Vector3 _toggleSpanPos;

    private Tweener _tweener,_toggleTweener;

    public void NextText(EndingTextData textData)
    {
        TextAnimation(textData.Text, 10f);
    }

    private void TextAnimation(string text,float duration)
    {
        _toggleTweener?.Kill();
        _tweener?.Kill();
        _toggle.gameObject.SetActive(false);
        _text.text = text;
        _text.ForceMeshUpdate();
        _text.maxVisibleCharacters = 0;
        int length = 0;
        _tweener = DOTween.To(() => length,
            x =>
            {
                length = x;
                _text.maxVisibleCharacters = length;
            },
            text.Length,
            duration)
            .SetSpeedBased()
            .SetEase(Ease.Linear)
            .OnComplete(() =>
            {
                var info = _text.textInfo;
                int index = info.characterCount - 1;
                while (index >= 0 && !info.characterInfo[index].isVisible) index--;
                if (index < 0) return;

                var c = info.characterInfo[index];
                Vector3 pos = new Vector3(c.bottomRight.x, c.baseLine, 0f) + _toggleSpanPos;
                _toggleTr.localPosition = pos;
                _toggle.gameObject.SetActive(true);
                _toggle.color = new Color(_toggle.color.r, _toggle.color.g, _toggle.color.b, 0f);
                _toggleTweener = _toggle.DOFade(1f, 0.5f).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.InQuad);
            });
    }

    public void InvisibleAnimation()
    {
        _toggleTweener?.Kill();
        _tweener?.Kill();
        _toggle.gameObject.SetActive(false);
        _text.DOFade(0f,0.2f);
    }
}
[Serializable]
public class EndingTextData
{
    public string Text => _text;
    [SerializeField,TextArea(3,4)] private string _text;
}

[Serializable]
[CreateAssetMenu(fileName = "EndingTextDataBase", menuName = "ScriptableObjects/EndingTextDataBase", order = 1)]
public class EndingTextDataBase : ScriptableObject
{
    public EndingTextData[] Texts => _texts;
    [SerializeField] private EndingTextData[] _texts;
}