namespace TowerDefense.Core;

public sealed class GameSession
{
    public const int TickMilliseconds = 350;

    private readonly GameMap _map;
    private readonly WaveDefinition _wave;
    private readonly List<Enemy> _enemies = new();
    private int _remainingToSpawn;
    private int _timeUntilSpawnMs;

    public GameSession(GameMap map, WaveDefinition wave)
    {
        _map = map;
        _wave = wave;
        _remainingToSpawn = wave.EnemyCount;
        _timeUntilSpawnMs = wave.SpawnIntervalMs;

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

    public int BaseHealth { get; private set; } = 10;
    public int Gold { get; private set; } = 40;
    public IEnumerable<MapCell> EnemyPositions => _enemies.Select(enemy => enemy.Position);
    public bool HasEnded => BaseHealth == 0
        || (_remainingToSpawn == 0 && _enemies.Count == 0);

    public void Update()
    {
        if (HasEnded)
        {
            return;
        }

        foreach (Tower tower in _towers.Values)
        {
        tower.Attack(_enemies);

        int defeatedCount = _enemies.RemoveAll(enemy => enemy.IsDead);
        Gold += defeatedCount * 10;
        }

        for (int index = _enemies.Count - 1; index >= 0; index--)
        {
            if (_enemies[index].Advance(TickMilliseconds))
            {
                _enemies.RemoveAt(index);
                BaseHealth--;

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
    }

    private void SpawnEnemy()
    {
       int spawnIndex = _wave.EnemyCount - _remainingToSpawn;

       Enemy enemy = (spawnIndex % 3) switch
       {
           0 => new Enemy(_map.Path),
           1 => new Enemy(_map.Path, health: 1, moveIntervalMs: 175),
           _ => new Enemy(_map.Path, health: 4, moveIntervalMs: 700)
       };

    _enemies.Add(enemy);
    _remainingToSpawn--;
    }
}