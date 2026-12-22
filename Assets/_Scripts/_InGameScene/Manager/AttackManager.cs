using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AttackManager : MonoBehaviour
{
    [Header("コンポーネント設定")]
    [SerializeField] private StageManager _stageManager;
    [SerializeField] private UIManagerBase _uiManager;
    [SerializeField] private RectTransform _playerPos;
    [SerializeField] private AttackPointManager _attackPointManager;
    [SerializeField] private AttackMagic _enemyMagic;

    [Header("数値設定")]
    [SerializeField, Tooltip("タイル間の移動時間")] private float _interval = 2.0f;
    [SerializeField, Tooltip("敵の攻撃時カットインアニメーション時間")] private float _duration = 3f;
    [SerializeField, Tooltip("連続攻撃の間隔")] private float _rapidInterval = 1.0f;

    public int AttackStartPos;
    public float AttackDeltaTime => _attackDeltaTime;
    private bool _isPlayerTurn = true;
    public bool IsPlayerTurn => _isPlayerTurn;
    public float Interval => _interval;
    public bool IsAttack
    {
        get => _isAttack;
        set
        {
            if (_isAttack == value) return;

            _isAttack = value;
            _attackDeltaTime = 0f;
        }
    }

    public int AttackMagicIndex {  get; set; }

    private GameManager _gameManager;
    private MagicObjectPool _magicPool;
    private AttackMagic _magic;
    private IBattleUI _battleUI;
    private int _height, _width;
    private float _attackDeltaTime = 0f;
    private bool _isFinishEnemyAttack = false,_isVictory = false;
    private bool _isFinishEnemyBuff = false, _isFinishSpecialAttack = false,_isAttack = false;
    private Vector2Int _enemyPos;
    private RectTransform _enemyRectTr;
    private AttackMagic _crrentAttackMagic;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _gameManager = GameManager.Instance;
        _gameManager.AttackManager = this;
        _magicPool = MagicObjectPool.Instance;
        _height = _gameManager.StageDataBase.GetStageData(_gameManager.StageID).Height;
        _width = _gameManager.StageDataBase.GetStageData(_gameManager.StageID).Width;
        _crrentAttackMagic = GameManager.Instance.PlayerDataBase.GetPlayerData(GameManager.Instance.PlayerType).AttackMagic;
        AttackStartPos = _height / 2;
        if(_uiManager.TryGetComponent<IBattleUI>(out var manager))
        {
            _battleUI = manager;
        }
    }

    private void Update()
    {
        if (IsAttack)
        {
            _attackDeltaTime += Time.deltaTime * 0.05f;
        }
    }
    /// <summary>
    /// 攻撃指示
    /// </summary>
    /// <param name="isPlayer"></param>
    public IEnumerator AttackTurn(bool isPlayer,AttackMagic magicOverride = null,bool isSingleShot = false)
    {
        IsAttack = true;
        AttackMagicIndex = 0;
        if (isPlayer) 
        {
            AttackMagicIndex = 1 + _gameManager.Player.GetBuffCount(BuffType.Rapid);
            int time = AttackMagicIndex;
            for (int i = 0; i < time; i++)
            {
                _magic = _magicPool.GetAttackMagic(_crrentAttackMagic);
                StartCoroutine(_magic.Attack(new Vector2Int(AttackStartPos, 0),
                    MagicVector.Right, _playerPos));

                yield return new WaitForSeconds(_rapidInterval);
            }
        }
        else
        {
            AttackMagicIndex = isSingleShot ? 1 : 1 + _stageManager.EnemyList[_enemyPos.x].GetBuffCount(BuffType.Rapid);
            int time = AttackMagicIndex;
            for (int i = 0; i < time; i++)
            {
                _magic = _magicPool.GetAttackMagic(magicOverride != null ? magicOverride : _enemyMagic);
                StartCoroutine(_magic.Attack(_enemyPos,
                    MagicVector.Left, _enemyRectTr));

                yield return new WaitForSeconds(_rapidInterval);
            }
        }
    }
    /// <summary>
    /// 攻撃終了時にフラグ出す
    /// </summary>
    /// <param name="isPlayer"></param>
    public void AttackFinish(bool isPlayer)
    {
        AttackMagicIndex--;
        if (AttackMagicIndex > 0) return;
        if (!CheckAttackFinish()) return;

        if (isPlayer)
        {
            if (_gameManager.Player.IsDead) return;
            _gameManager.IsEnemyAction = true;
        }
        else
        {
            _isFinishEnemyAttack = true;
        }
        IsAttack = false;
    }
    /// <summary>
    /// 特殊攻撃終了フラグ
    /// </summary>
    /// <param name="isBuff">バフ付与かどうか</param>
    public void FinishEnemySpecialAttack(bool isBuff)
    {
        if (isBuff)
        {
            _isFinishEnemyBuff = true;
        }
        else
        {
            _isFinishSpecialAttack = true;
        }
    }

    private bool CheckAttackFinish()
    {
        foreach(AttackMagic magic in _magicPool.ActiveMagics)
        {
            if (magic.IsAttack)
            {
                return false;
            }
        }

        return true;
    }
    /// <summary>
    /// 敵の攻撃ターン
    /// </summary>
    /// <returns></returns>
    public IEnumerator EnemyTurn()
    {
        if (CheckEnemy())
        {
            yield return new WaitForSeconds(_stageManager.Stage.IsBossStage? 5f:1.2f);
            _gameManager.CurrentPhase = BattlePhase.Reward;
            _isVictory = true;
        }

        if (!_isVictory)
        {
            _battleUI.CutInAnimation(_duration);
            yield return new WaitUntil(() => _uiManager._isFinishCutIn);
            _uiManager._isFinishCutIn = false;
            int count = 0;

            //攻撃ターンカウント
            foreach (Enemy enemy in _stageManager.EnemyList)
            {
                if (enemy.IsBoss && _stageManager.BossPos != count)
                {
                    count++;
                    continue;
                }
                enemy.ContractionAttackTurn(1);
                count++;
            }
            count = 0;

            //通常攻撃
            foreach (Enemy enemy in _stageManager.EnemyList)
            {
                if (enemy.IsAttackTurn && !enemy.IsDead)
                {
                    CriAudioManager.Instance.PlaySe("SE_MagicShot");

                    if(enemy.SkeletonAnimation != null)
                    {
                        enemy.SkeletonAnimation.AnimationState.SetAnimation(0, "attack_motion", false);
                        enemy.SkeletonAnimation.AnimationState.AddAnimation(0, "idle_motion", true, 0);
                    }

                    _enemyPos = new Vector2Int(count, _width - 1);
                    _enemyRectTr = enemy.GetComponent<RectTransform>();
                    StartCoroutine(AttackTurn(false));
                    yield return new WaitUntil(() => _isFinishEnemyAttack);
                    _isFinishEnemyAttack = false;

                    if (_gameManager.Player.IsDead) yield break;

                    bool isLastBossSlot = !enemy.IsBoss || count == _stageManager.BossPos + 1;
                    if (!enemy.IsSpecialAttack && isLastBossSlot)
                        enemy.FinishAttack();
                }
                count++;
            }
            count = 0;

            //バフ
            foreach (Enemy enemy in _stageManager.EnemyList)
            {
                if (enemy.IsBoss && _stageManager.BossPos != count)
                {
                    count++;
                    continue;
                }
                if (enemy.IsSpecialAttack)
                {
                    StartCoroutine(enemy.BuffCast());

                    yield return new WaitUntil(() => _isFinishEnemyBuff);
                    _isFinishEnemyBuff = false;
                }
                count++;
            }
            count = 0;

            if(IsKairosStage(out var kairosAttackType))
            {
                Enemy boss = _stageManager.EnemyList[_stageManager.BossPos.GetValueOrDefault()];
                if(boss.IsSpecialAttack)
                    switch (kairosAttackType)
                    {
                        case KairosAttackType.OriginalAttack:

                            yield return new WaitForSeconds(boss.PlaySpecialAttackMotion());

                            CriAudioManager.Instance.PlaySe("SE_MagicShot");
                            _enemyPos = new Vector2Int(count, _width - 1);
                            _enemyRectTr = boss.GetComponent<RectTransform>();
                            StartCoroutine(AttackTurn(false, boss.Data.SpecialAttackMagic, true));
                            yield return new WaitUntil(() => _isFinishEnemyAttack);
                            _isFinishEnemyAttack = false;
                            break;
                        case KairosAttackType.OriginalMagic:

                            StartCoroutine(boss.SetMagicCircle());

                            yield return new WaitUntil(() => _isFinishSpecialAttack);
                            _isFinishSpecialAttack = false;
                            boss.FinishAttack();
                            break;
                    }

                if (_gameManager.Player.IsDead) yield break;
            }
            else
            {
                //特殊攻撃魔法
                foreach (Enemy enemy in _stageManager.EnemyList)
                {
                    if (enemy.IsBoss && _stageManager.BossPos != count)   // ボスは1回だけ
                    {
                        count++;
                        continue;
                    }
                    if (enemy.IsSpecialAttack && enemy.Data.IsSpecialAttackMagic && !enemy.IsDead)
                    {
                        yield return new WaitForSeconds(enemy.PlaySpecialAttackMotion());

                        CriAudioManager.Instance.PlaySe("SE_MagicShot");
                        _enemyPos = new Vector2Int(count, _width - 1);
                        _enemyRectTr = enemy.GetComponent<RectTransform>();
                        StartCoroutine(AttackTurn(false, enemy.Data.SpecialAttackMagic, true));
                        yield return new WaitUntil(() => _isFinishEnemyAttack);
                        _isFinishEnemyAttack = false;

                        if (_gameManager.Player.IsDead) yield break;
                    }
                    count++;
                }
                count = 0;

                //仲間呼ぶ
                if (_stageManager.Stage.IsBossStage)
                {
                    Enemy boss = _stageManager.EnemyList[_stageManager.BossPos.GetValueOrDefault()];
                    Debug.Log("ボスの特殊攻撃フラグ: " + boss.IsSpecialAttack);
                    if (boss.Data.IsCallFriend && boss.IsSpecialAttack)
                    {
                        List<Enemy> deadEnemies = new List<Enemy>();
                        foreach (Enemy enemy in _stageManager.EnemyList)
                        {
                            if (enemy.IsDead)
                            {
                                deadEnemies.Add(enemy);
                            }
                        }

                        Debug.Log("呼び出し可能な敵の数: " + deadEnemies.Count);
                        if (deadEnemies.Count <= boss.Data.CallFriendCount && deadEnemies.Count > 0)
                        {
                            deadEnemies[UnityEngine.Random.Range(0, deadEnemies.Count)]
                                .Replace(boss.Data.CallFriendIDs[UnityEngine.Random.Range(0, boss.Data.CallFriendIDs.Length)]);
                            yield return new WaitForSeconds(boss.PlaySpecialAttackMotion());
                        }
                    }
                }

                //盤面干渉
                foreach (Enemy enemy in _stageManager.EnemyList)
                {
                    if (enemy.IsSpecialAttack)
                    {
                        if (enemy.IsBoss && _stageManager.BossPos != count)
                        {
                            count++;
                            continue;
                        }
                        StartCoroutine(enemy.SetMagicCircle());

                        yield return new WaitUntil(() => _isFinishSpecialAttack);
                        _isFinishSpecialAttack = false;
                        enemy.FinishAttack();
                    }
                    count++;
                }
            }


            if (CheckEnemy())
            {
                yield return new WaitForSeconds(1.2f);
                _gameManager.CurrentPhase = BattlePhase.Reward;
                _isVictory = true;
            }
            else
            {
                _gameManager.Reset = true;
            }

            _attackPointManager.DisplayAttackButton();
        }
        
    }
    private bool CheckEnemy()
    {
        foreach (Enemy enemy in _stageManager.EnemyList)
        {
            if (!enemy.IsDead) return false;
        }
        return true;
    }
    public void SwichTurn(bool isPlayer)
    {
        _isPlayerTurn = isPlayer;
    }

    private bool IsKairosStage(out KairosAttackType kairosAttackType)
    {
        kairosAttackType = (KairosAttackType)UnityEngine.Random.Range(0, 
            System.Enum.GetValues(typeof(KairosAttackType)).Length);
        return _stageManager.Stage.IsBossStage &&
            _stageManager.EnemyList[(int)_stageManager.BossPos].Data.BossType == BossType.Kairos;
    }
}