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

    private readonly HashSet<MapCell> _towerPositions = new();

    public bool TryPlaceTower(MapCell position)
    {
    if (HasEnded || Gold < 20 || !_map.IsBuildable(position)
        || !_towerPositions.Add(position))
        {
         return false;
        }

    Gold -= 20;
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

        foreach (MapCell tower in _towerPositions)
        {
        Enemy? target = _enemies.FirstOrDefault(enemy =>
            Math.Abs(enemy.Position.Row - tower.Row)
            + Math.Abs(enemy.Position.Column - tower.Column) <= 2);

        if (target is not null && target.TakeHit())
            {
            _enemies.Remove(target);
            Gold += 10;
            }
        }

        for (int index = _enemies.Count - 1; index >= 0; index--)
        {
            if (_enemies[index].Advance())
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
        _enemies.Add(new Enemy(_map.Path));
        _remainingToSpawn--;
    }
}