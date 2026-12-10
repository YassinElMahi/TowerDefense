namespace TowerDefense.Core;

public sealed class Enemy
{
    private readonly IReadOnlyList<MapCell> _path;
    private readonly int _moveIntervalMs;
    private int _pathIndex;
    private double _movementTimeMs;
    private bool _slowNextAdvance;
    private int _health;

    internal Enemy(
        IReadOnlyList<MapCell> path,
        int health = 2,
        int moveIntervalMs = 350,
        int baseDamage = 1)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(health);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(moveIntervalMs);

        _path = path;
        _health = health;
        _moveIntervalMs = moveIntervalMs;
        BaseDamage = baseDamage;
    }

    public MapCell Position => _path[_pathIndex];
    public int BaseDamage { get; }
    internal int Health => _health;
    internal int PathIndex => _pathIndex;
    internal bool IsDead => _health <= 0;

    internal bool TakeHit(int damage)
    {
        _health -= damage;
        return IsDead;
    }

    internal void SlowNextAdvance()
    {
        _slowNextAdvance = true;
    }

    internal bool Advance(int elapsedMs)
    {
        _movementTimeMs += _slowNextAdvance ? elapsedMs / 2.0 : elapsedMs;
        _slowNextAdvance = false;

        while (_movementTimeMs >= _moveIntervalMs
            && _pathIndex < _path.Count - 1)
        {
            _movementTimeMs -= _moveIntervalMs;
            _pathIndex++;
        }

        return _pathIndex == _path.Count - 1;
    }
}