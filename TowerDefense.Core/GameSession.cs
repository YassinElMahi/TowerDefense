namespace TowerDefense.Core;

public sealed class GameSession
{
    public const int TickMilliseconds = 350;
    private const int MaxBaseHealth = 10;

    private readonly GameMap _map;
    private readonly IReadOnlyList<WaveDefinition> _waves;
    private int _waveIndex;
    private WaveDefinition _wave => _waves[_waveIndex];
    private readonly List<Enemy> _enemies = new();
    private int _remainingToSpawn;
    private int _timeUntilSpawnMs;
    private bool _baseRepairUsed;

    public GameSession(GameMap map, IReadOnlyList<WaveDefinition> waves)
    {
        if (waves.Count == 0)
        {
            throw new ArgumentException("Il faut au moins une vague.", nameof(waves));
        }

        _map = map;
        _waves = waves.ToArray();
        StartWave();
    }

    private void StartWave()
    {
        _remainingToSpawn = _wave.EnemyCount;
        _timeUntilSpawnMs = _wave.SpawnIntervalMs;
        SpawnEnemy();
    }

    private readonly Dictionary<MapCell, Tower> _towers = new();

    public bool TryPlaceTower(Tower tower)
    {
        const int cost = 20;
        MapCell position = tower.Position;

        if (HasEnded || Gold < cost || !_map.IsBuildable(position)
            || !_towers.TryAdd(position, tower))
        {
            return false;
        }

        Gold -= cost;
        return true;
    }

    public bool TryUpgradeTower(MapCell position)
    {
        const int upgradeCost = 15;

        if (HasEnded || Gold < upgradeCost
            || !_towers.TryGetValue(position, out var tower)
            || tower.Level >= 2)
        {
            return false;
        }

        tower.Upgrade();
        Gold -= upgradeCost;
        return true;
    }

    public bool TrySellTower(MapCell position)
    {
        const int refund = 10;

        if (HasEnded || !_towers.Remove(position))
        {
            return false;
        }

        Gold += refund;
        return true;
    }

    public int BaseHealth { get; private set; } = MaxBaseHealth;
    public int Gold { get; private set; } = 40;

    public TargetingStrategy Targeting { get; set; }
        = TargetingStrategies.FirstInRange;

    public int CurrentWaveNumber => _waveIndex + 1;
    public int TotalWaves => _waves.Count;

    public bool IsVictory => HasEnded && BaseHealth > 0;
    public IEnumerable<MapCell> EnemyPositions => _enemies.Select(enemy => enemy.Position);

    public bool HasEnded => BaseHealth == 0
        || (_waveIndex == _waves.Count - 1
            && _remainingToSpawn == 0
            && _enemies.Count == 0);

    public bool CanRepairBase =>
        !HasEnded && !_baseRepairUsed && BaseHealth < MaxBaseHealth;

    public bool TryRepairBase()
    {
        if (!CanRepairBase)
        {
            return false;
        }

        BaseHealth = Math.Min(MaxBaseHealth, BaseHealth + 3);
        _baseRepairUsed = true;
        return true;
    }

    public void Update()
    {
        if (HasEnded)
        {
            return;
        }

        foreach (Tower tower in _towers.Values)
        {
            tower.Targeting = Targeting;
            tower.Attack(_enemies);

            int defeatedCount = _enemies.RemoveAll(enemy => enemy.IsDead);
            Gold += defeatedCount * 10;
        }

        for (int index = _enemies.Count - 1; index >= 0; index--)
        {
            if (_enemies[index].Advance(TickMilliseconds))
            {
                BaseHealth = Math.Max(0, BaseHealth - _enemies[index].BaseDamage);
                _enemies.RemoveAt(index);

                if (BaseHealth == 0)
                {
                    return;
                }
            }
        }

        if (_remainingToSpawn > 0)
        {
            _timeUntilSpawnMs -= TickMilliseconds;

            while (_remainingToSpawn > 0 && _timeUntilSpawnMs <= 0)
            {
                SpawnEnemy();
                _timeUntilSpawnMs += _wave.SpawnIntervalMs;
            }
        }

        if (_remainingToSpawn == 0 && _enemies.Count == 0
            && _waveIndex < _waves.Count - 1)
        {
            _waveIndex++;
            StartWave();
        }
    }

    private void SpawnEnemy()
    {
        int spawnIndex = _wave.EnemyCount - _remainingToSpawn;
        EnemyProfile profile = _wave.GetEnemyProfile(spawnIndex);

        _enemies.Add(new Enemy(
            _map.Path, profile.Health, profile.MoveIntervalMs, profile.BaseDamage));
        _remainingToSpawn--;
    }
}