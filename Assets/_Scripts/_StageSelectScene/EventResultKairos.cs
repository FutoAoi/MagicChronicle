using UnityEngine;
using UnityEngine.Localization.Settings;
using UnityEngine.UI;

public class EventResultKairos : EventResultPanelBase
{
    [SerializeField] private Image _charactorFrame;
    [SerializeField] private Sprite _kairos;
    [SerializeField] private TextDisplayAnimation _text;
    public override void ResultAnimation(EventResult result)
    {
        
        _charactorFrame.sprite = _kairos;
        _text.PlayAnimation(LocalizationSettings.StringDatabase.GetLocalizedString("MagicChronicle", "EVENTRESULT_Kairos", new object[] { result.Amount }));
    }
}
