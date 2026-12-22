using DG.Tweening;
using Spine;
using Spine.Unity;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Enemy : CharacterBase
{
    public bool IsAttackTurn => _isAttackTurn;
    public bool IsSpecialAttack => _isSpecialAttack;
    public int EnemyID => _enemyID;
    public EnemyData Data => _enemy;
    public bool IsBoss => _isBoss;
    public bool IsPhantom => _isPhantom;
    public int CurrentSAT => _currentSAT;
    public SkeletonAnimation SkeletonAnimation => _skeletonAnimation;

    [Header("エネミー詳細")]
    [SerializeField, Tooltip("エネミーの画像")] private Image _enemyImage;
    [SerializeField] private Image _attackImage;
    [SerializeField, Tooltip("攻撃ターンの表示")] private TextMeshProUGUI _attackTurnTMP;
    [SerializeField] private Image _specialImage;
    [SerializeField, Tooltip("特殊攻撃ターンの表示")] private TextMeshProUGUI _specialTMP;
    [SerializeField, Tooltip("お金演出プレハブ")] private GameObject _moneyParticle;

    [SerializeField, Tooltip("エネミーの攻撃までのターン数")] private int _enemyAT;
    private int _enemyID;
    private EnemyData _enemy;
    private bool _isAttackTurn = false;
    private bool _isSpecialAttack = false;
    private bool _isBoss = false;
    private bool _isPhantom = false;
    private int _currentSAT;
    private int _heightPos;
    private SkeletonAnimation _skeletonAnimation;
    private GameObject _spineEnemy;

    /// <summary>
    /// エネミーにステータスをセット
    /// </summary>
    /// <param name="enemyID"></param>
    public void SetEnemyStatus(int enemyID,int pos = 0)
    {
        _enemyID = enemyID;
        _enemy = GameManager.Instance.EnemyDataBase.GetEnemyData(enemyID);

        SetStatus(_enemy.EnemyHP, _enemy.EnemyHP);
        _heightPos = pos;
        _attackPower = _enemy.EnemyAP;
        _enemyAT = _enemy.EnemyAT;
        _isBoss = _enemy.IsBoss;
        if (_enemy.IsSpecialAttack)
        {
            _currentSAT = _enemy.EnemySAT;
            _specialTMP.text = _currentSAT.ToString();
        }
        else
        {
            _specialTMP.text = null;
        }

        if (_isBoss)
        {
            //HPバーの初期化したい
            //既存プレハブのHPバーの削除したい

            //参照HPバーを画面上の方に切り替え
            if(GameManager.Instance.CurrentUIManager.TryGetComponent<UIManager_Boss>(out var manager))
            {
                _hpBarContller = manager.BossHP;
            }
        }

        foreach (var buff in _enemy.DefaultBuffs)
        {
            AddBuff(buff.BuffType, buff.Amount, false);
        }

        _enemyImage.sprite = _enemy.Sprite;
        _attackTurnTMP.text = _enemyAT.ToString();
        if (enemyID == 0)
        {
            _enemyImage.color = new Color(1f,1f,1f,0f);
            _attackTurnTMP.text = null;
            _specialTMP.text = null;
            IsDead = true;
        }
        else
        {
            
            if (_enemy.SpineEnemy != null)
            {
                _spineEnemy = Instantiate(_enemy.SpineEnemy, this.transform);
                _skeletonAnimation = _spineEnemy.GetComponent<SkeletonAnimation>();
            }

            HpBarContller.ShowUI(CurrentHP, MaxHP);
        }
        _attackImage.gameObject.SetActive(!(enemyID == 0));
        _specialImage.gameObject.SetActive(!(enemyID == 0));
    }

    public void SetPhantom()
    {
        _isPhantom = true;
    }

    public void InvisibleAttackTurn()
    {
        _attackTurnTMP.text = null;
        _specialTMP.text = null;
        _enemyImage.color = new Color(1f, 1f, 1f, 0f);
        _attackImage.gameObject.SetActive(false);
        _specialImage.gameObject.SetActive(false);
    }
    /// <summary>
    /// エネミーに攻撃
    /// </summary>
    /// <param name="damage"></param>
    public override void Damaged(int damage)
    {
        if (IsDead) return;
        base.Damaged(damage);

        if (_skeletonAnimation != null && !(IsDead && IsBoss))
        {
            _skeletonAnimation.AnimationState.SetAnimation(0, "damage_motion", false);
            _skeletonAnimation.AnimationState.AddAnimation(0, "idle_motion", true, 0);
        }
        CriAudioManager.Instance.PlaySe("SE_MagicHitEnemy");
    }

    public void DamageFromMagicAttacks(int damage,Vector2Int attackPos,AttackMagic magicPrefab = null,float duration = 0.6f,float height = 2.8f)
    {
        RectTransform startRt = _gameManager.StageManager
            .SlotList[attackPos.x][attackPos.y].GetComponent<RectTransform>();
        RectTransform finishRt = GetComponent<RectTransform>();
        AttackMagic attack = MagicObjectPool.Instance.GetAttackMagic(magicPrefab);
        RectTransform magic = attack.GetComponent<RectTransform>();

        Vector3 startPos = startRt.position;
        Vector3 endPos = finishRt.position;
        int width = _gameManager.StageManager.Stage.Width;
        RectTransform farthestRt = _gameManager.StageManager.SlotList[attackPos.x][0].GetComponent<RectTransform>();
        float referenceDistance = Vector3.Distance(farthestRt.position, endPos);
        float distance = Vector3.Distance(startPos, endPos);
        height = height * Mathf.Clamp01(distance / referenceDistance);
        _gameManager.AttackManager.AttackMagicIndex++;
        magic.position = startPos;
        attack.AddAttackEffect();
        attack.gameObject.SetActive(true);
        attack.BeginAttack();
        float direction = (endPos.y >= startPos.y) ? 1f : -1f;
        float t = 0;
        DOTween.To(() => t, x => t = x, 1f, duration)
            .SetEase(Ease.InOutQuad)
            .OnUpdate(() =>
            {
                Vector3 linear = Vector3.Lerp(startPos, endPos, t);
                float arcOffset = 4f * height * t * (1f - t) * direction;
                magic.position = linear + new Vector3(0f, arcOffset, 0f);
            })
            .OnComplete(() =>
            {
                Damaged(damage);
                attack.DestroyMagic(_gameManager.AttackManager.IsPlayerTurn);
            });
    }

    /// <summary>
    /// 攻撃ターンを縮める
    /// </summary>
    /// <param name="reductionTurn"></param>
    public void ContractionAttackTurn(int reductionTurn)
    {
        if (IsDead)return;
        _enemyAT -= reductionTurn;
        _attackTurnTMP.text = _enemyAT.ToString();
        if (_enemy.IsSpecialAttack)
        {
            _currentSAT -= reductionTurn;
            _specialTMP.text = _currentSAT.ToString();
            
            if(_currentSAT <= 0)
            {
                _isSpecialAttack = true;
                _currentSAT = _enemy.EnemySAT;
            }
        }
        if(_enemyAT <= 0)
        {
            _isAttackTurn = true;
            _enemyAT = _enemy.EnemyAT;
        }
    }

    /// <summary>
    /// バフ付与
    /// </summary>
    /// <returns></returns>
    public IEnumerator BuffCast()
    {
        if (_enemy.CanBuff && !IsDead)
        {
            foreach (var buff in _enemy.Buffs)
            {
                AddBuff(buff);
                yield return null;
            }
        }
        _gameManager.AttackManager.FinishEnemySpecialAttack(true);
    }
    /// <summary>
    /// 盤面干渉攻撃
    /// </summary>
    /// <returns></returns>
    public IEnumerator SetMagicCircle()
    {
        if (_enemy.CanBoardInterference && !IsDead)
        {
            TrackEntry track = new();
            if (_skeletonAnimation != null)
            {
                if (IsBoss)
                {
                    track = _skeletonAnimation.AnimationState.SetAnimation(0, "special_motion", false);
                }
                else
                {
                    track = _skeletonAnimation.AnimationState.SetAnimation(0, "magic_motion", false);
                }
                _skeletonAnimation.AnimationState.AddAnimation(0, "idle_motion", true, 0);
                yield return new WaitForSeconds(track.Animation.Duration);
            }

            StageData stageData = _gameManager.StageManager.Stage;

            //空のSlotのリスト作成
            List<TileSlot> emptyTiles = new();
            for (int i = 0; i < stageData.Height; i++)
            {
                for (int j = 0; j < stageData.Width; j++)
                {
                    if (_gameManager.StageManager.SlotList[i][j].
                        TryGetComponent<TileSlot>(out var tile))
                    {
                        if (!tile.IsOccupied)
                            emptyTiles.Add(tile);
                    }
                }
            }

            //空Slotリストの中から抽選
            int cardID = _enemy.CardEffectID[Random.Range(0, _enemy.CardEffectID.Length)];
            if (emptyTiles.Count == 0)
            {
                Debug.LogWarning("空きマスが足りませんでした");
            }
            else
            {
                int index = Random.Range(0, emptyTiles.Count);
                emptyTiles[index].PlaceCard(cardID, true);
                emptyTiles.RemoveAt(index);
                CriAudioManager.Instance.PlaySe("SE_MagicCirclePut");
            }

            yield return null;
        }
        
        _gameManager.AttackManager.FinishEnemySpecialAttack(false);
    }

    /// <summary>
    /// 特殊攻撃魔法のモーションを再生し、待ち時間を返す
    /// </summary>
    public float PlaySpecialAttackMotion()
    {
        if (_skeletonAnimation == null) return 0f;
        TrackEntry track = _skeletonAnimation.AnimationState.SetAnimation(0, "special_motion", false);//後で差し替え
        _skeletonAnimation.AnimationState.AddAnimation(0, "idle_motion", true, 0);
        return track.Animation.Duration;
    }

    /// <summary>
    /// 攻撃終了
    /// </summary>
    public void FinishAttack()
    {
        _isAttackTurn = false;
        if (_isSpecialAttack)
            _specialTMP.text = _enemy.EnemySAT.ToString();
        _isSpecialAttack = false;
        if(IsDead)return ;
        _attackTurnTMP.text = _enemyAT.ToString();
    }

    public override void Dead()
    {
        HpBarContller.HideUI();
        _attackImage.gameObject.SetActive(false);
        _specialImage.gameObject.SetActive(false);
        _attackTurnTMP.text = null;
        _specialTMP.text = null;

        //バフ、判定削除
        RemoveAllBuff();
        StageManager stageManager = _gameManager.StageManager;
        if(stageManager.SlotList[_heightPos][stageManager.Stage.Width - 1].TryGetComponent<TileSlot>(out var tile))
        {
            tile.DisplayMark(false);
            if (_isBoss)
            {
                if (stageManager.SlotList[_heightPos - 1][stageManager.Stage.Width - 1].TryGetComponent<TileSlot>(out var phantom1))
                    phantom1.DisplayMark(false);

                if (stageManager.SlotList[_heightPos + 1][stageManager.Stage.Width - 1].TryGetComponent<TileSlot>(out var phantom2))
                    phantom2.DisplayMark(false);
            }
        }

        StartCoroutine(DeadAnimation());
    }

    private IEnumerator DeadAnimation()
    {
        if (_skeletonAnimation != null)
        {
            if (IsBoss)
            {
                var track = _skeletonAnimation.AnimationState.SetAnimation(0, "death_motion", false);
                yield return new WaitForSeconds(track.Animation.Duration);
            }
            yield return DOTween.To(
               () => _skeletonAnimation.Skeleton.GetColor().a,
               a =>
               {
                   var c = _skeletonAnimation.Skeleton.GetColor();
                   _skeletonAnimation.Skeleton.SetColor(c.r, c.g, c.b, a);
               },
               0f,
               0.4f
            ).WaitForCompletion();

            _spineEnemy.SetActive(false);
        }

        if (_gameManager.CurrentUIManager.TryGetComponent<UIManagerBase>(out var manager))
        {
            _gameManager.EffectManager.ApplyEffect(ParticleType.Money, manager.ParticleParent, Rect);

            if(IsBoss)
                _gameManager.EffectManager.ApplyEffect(ParticleType.BossDeadSmoke, manager.ParticleParent, Rect);
            else
                _gameManager.EffectManager.ApplyEffect(ParticleType.DeadSmoke, manager.ParticleParent, Rect);
        }

        WalletManager.Instance.ChangePlayerMoney(_enemy.RandomReword());
        CriAudioManager.Instance.PlaySe("SE_MoneyDrop");
    }

    public void Replace(int id)
    {
        IsDead = false;
        SetEnemyStatus(id, _heightPos);
        if (_gameManager.StageManager.SlotList[_heightPos][_gameManager.StageManager.Stage.Width - 1].TryGetComponent<TileSlot>(out var tile))
        {
            tile.DisplayMark();
        }
    }
}
