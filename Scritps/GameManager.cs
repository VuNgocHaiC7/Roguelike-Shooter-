using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum GameState
{
    Starting,
    Playing,
    Paused,
    GameOver
}

public class GameManager : Singleton<GameManager>
{
    public static GameState state;

    [SerializeField] private Map _mapPrefab;
    [SerializeField] private Player _playerPrefab;
    [SerializeField] private Enemy[] _enemyPrefab;
    [SerializeField] private GameObject _enemySpawnVfx;

    [SerializeField] private float _enemySpawnTime;
    [SerializeField] private int _playerMaxLife;
    [SerializeField] private int _playerStaringLife;

    private Map _map;
    private Player _player;
    private PlayerStats _playerStats;
    private int _curLife;

    public Player Player { get => _player; private set => _player = value; }
    public int CurLife
    {
        get => _curLife;
        set {
            _curLife = value;
            _curLife = Mathf.Clamp(_curLife, 0, _playerMaxLife);
        }
    }

    protected override void Awake()
    {
        MakeSingleton(false);
    }

    private void Start()
    {
        Init();
    }

    private void Init()
    {
        state = GameState.Starting;
        _curLife = _playerStaringLife;
        SpawnMap_Player();

        GUIManager.Ins.ShowGameGUI(false);
    }

    private void SpawnMap_Player()
    {
        if (_mapPrefab == null || _playerPrefab == null)
        {
            return;
        }

        _map = Instantiate(_mapPrefab, Vector3.zero, Quaternion.identity);
        _player = Instantiate(_playerPrefab, _map.playerSpawnPoint.position, Quaternion.identity);
        _playerStats = _player.PlayerStats;
    }

    public void PlayGame()
    {
        state = GameState.Playing;
        _playerStats = _player.PlayerStats;

        ResetAllEnemies();

        SpawnEnemy();

        if (_player == null || _playerStats == null)
            return;
        GUIManager.Ins.ShowGameGUI(true);
        GUIManager.Ins.UpdateLifeInfo(_curLife);
        GUIManager.Ins.UpdateCoinsCounting(Pref.coins);
        GUIManager.Ins.UpdateHpInfo(_player.CurHp, _playerStats.hp);
        GUIManager.Ins.UpdateLevelInfo(_playerStats.level, _playerStats.xp, _playerStats.levelUpXpRequired);
    }

    private void SpawnEnemy()
    {
        var randomEnemy = GetRandomEnemy();
        if (randomEnemy == null || _map == null)
            return;
        StartCoroutine(SpawnEnemy_Corountine(randomEnemy));
    }

    private Enemy GetRandomEnemy()
    {
        if (_enemyPrefab == null || _enemyPrefab.Length <= 0)
            return null;
        int randomIdx = UnityEngine.Random.Range(0, _enemyPrefab.Length);
        return _enemyPrefab[randomIdx];
    }

    private IEnumerator SpawnEnemy_Corountine(Enemy randomEnemy)
    {
        yield return new WaitForSeconds(3f);
        while (state == GameState.Playing)
        {
            if (_map.RandomAISpawnPoint == null)
                break;

            Vector3 spawnPoint = _map.RandomAISpawnPoint.position;
            if (_enemySpawnVfx != null)
            {
                Instantiate(_enemySpawnVfx, spawnPoint, Quaternion.identity);
            }
            yield return new WaitForSeconds(0.2f);
            Instantiate(randomEnemy, spawnPoint, Quaternion.identity);
            yield return new WaitForSeconds(_enemySpawnTime);
        }
        yield return null;
    }

    public void GameoverChecking(Action OnLostLife = null, Action OnDead = null)
    {
        if (_curLife == 0)
            return;

        _curLife--;
        OnLostLife?.Invoke();

        if (_curLife <= 0)
        {
            state = GameState.GameOver;
            OnDead?.Invoke();
            Debug.Log("Game Over");
        }

    }

    public void ResetAllEnemies()
    {
        Enemy[] enemies = FindObjectsOfType<Enemy>();
        foreach (var enemy in enemies)
        {
            enemy.ResetHp(); // gọi hàm ResetHp() trong Enemy.cs
        }
    }
}
