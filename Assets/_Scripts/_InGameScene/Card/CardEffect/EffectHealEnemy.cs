using System.Collections.Generic;
using UnityEngine;

public class EffectHealEnemy : IEffect
{
    [SerializeField] private int _healAmount;
    private List<Enemy> _healTargets = new();

    public void OnExcute(AttackMagic magic)
    {
        _healTargets = GameManager.Instance.StageManager.EnemyList.FindAll(enemy => enemy.IsDead != true);
        if (_healTargets.Count == 0) return;
        bool bossHeal = false;
        for (int i = 0; i < _healTargets.Count; i++)
        {
            if (_healTargets[i].IsBoss)
            {
                if (!bossHeal)
                {
                    _healTargets[i].Healed(_healAmount);
                    CriAudioManager.Instance.PlaySe("SE_Heal");
                    bossHeal = true;
                }
                continue;
            }
            _healTargets[i].Healed(_healAmount);
            CriAudioManager.Instance.PlaySe("SE_Heal");
        }
    }
}
