using UnityEngine;

public class EventKairos : IEventEffect
{
    public EventResult OnExcute()
        => new EventResult { Type = EventResultType.Kairos};

    public void PlaySE()
    {
        CriAudioManager.Instance.PlaySe("SE_TitleClick");
    }
}
