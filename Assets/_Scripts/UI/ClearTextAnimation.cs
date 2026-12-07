using DG.Tweening;
using System;
using TMPro;
using UnityEngine;

public class ClearTextAnimation : MonoBehaviour
{
    public bool IsPlaying => _tweener != null && _tweener.IsPlaying();
    [Header("-----参照-----")]
    [SerializeField] private TextMeshProUGUI _text;

    private Tweener _tweener;

    public void NextText(EndingTextData textData)
    {
        TextAnimation(textData.Text, 10f);
    }

    private void TextAnimation(string text,float duration)
    {
        _tweener?.Kill();
        _text.text = text;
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
                if(GameManager.Instance.CurrentUIManager.TryGetComponent<UIManager_Clear>(out var manager))
                {
                    manager.ToggleActive(true);
                }
            });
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