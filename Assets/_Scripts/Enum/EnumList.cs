/// <summary>
/// 戦闘時のフェイズ
/// </summary>
public enum BattlePhase: byte
{
    Draw,
    Set,
    Action,
    Direction,
    End,
    Reward,
    BuildStage,
    Gameover
}
/// <summary>
/// 攻撃の方向指定
/// </summary>
public enum MagicVector : byte
{
    UP,
    Down,
    Right,
    Left,
}
/// <summary>
/// カードのレアリティ
/// </summary>
public enum CardRarity : byte
{
    Common,
    Rare,
    Epic,
    Legendary
}
/// <summary>
/// エネミーの攻撃種類
/// </summary>
public enum EnemyAttackType : byte
{
    Buff,
    Normal,
    BoardInterface,
}
/// <summary>
/// シーンの名前
/// </summary>
public enum SceneType : byte
{
    TitleScene,
    InGameScene,
    StageSerectScene,
    CampScene,
    CharacterSerectScene,
    InGameScene_Boss,
    ClearScene,
    InGameScene_Android,
    InGameScene_Boss_Android
}
/// <summary>
/// カードのタイプ
/// </summary>
public enum CardType : byte
{
    Nomal,
    Combo,
    Berserker,
    Variation,
    Enemy
}
/// <summary>
/// カードがどこにあるか
/// </summary>
 public enum InGameDeckType : byte
{
    Deck,
    Discard,
    Remove,
    Hand
}

public enum PlayerType
{
    Combo,
    Berserker,
    Technical
}

public enum BuffType : byte
{
    Combo,
    Berserker,
    Technical,
    Poizon,
    Strength,
    Weaken,
    Tired,
    Regeneration,
    Counter,
    CostMinus,
    CostPlus,
    CardPlus,
    Rapid,
    End
}

public enum WalletType : byte
{
    Money,
    Jem
}

public enum ParticleType : byte
{
    Money,
    PowerUp,
    Firefly,
    Combo_Magic,
    Combo_kirakira,
    DestroyFire,
    DestroyFireRed,
    SingleAttackMagic,
    DeadSmoke,
    Berserker_Magic,
    Berserker_kirakira,
    Enemy_Magic,
    Berserker_SplitAttack,
    BossDeadSmoke
}

public enum DescriptionKeyWord : byte
{
    Reijin,
    Combo,
    Berserker,
    Technical,
    Poizon,
    Strength,
    Weaken,
    Tired,
    Regeneration,
    Counter,
    CostMinus,
    CostPlus,
    CardPlus,
    Rapid,
    NormalAttack,
    SpecialAttack,
    Liberation,
    Angry,
    EnemyAttack,
    EnemySpecialAttack
}

public enum DescriptionWindowType : byte
{
    Card,
    Buff,
    KeyWord
}

public enum BossType : byte
{
    None,
    Guardian,
    Chronicle,
    Kairos
}

public enum EventResultType : byte
{
    None,
    Card,
    Buff,
    Gold,
    Heal,
    Damage,
    Kairos
}

public enum DescriptionTargetType
{
    Card,
    Buff,
    Other 
}

public enum KairosAttackType
{
    OriginalAttack,
    OriginalMagic

}