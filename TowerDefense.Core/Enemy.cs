namespace TowerDefense.Core;

public sealed class Enemy
{
    private readonly IReadOnlyList<MapCell> _path;
    private int _pathIndex;

    internal Enemy(IReadOnlyList<MapCell> path)
    {
        _path = path;
    }

    public MapCell Position => _path[_pathIndex];

    private int _health = 2;
    internal bool IsDead => _health <= 0;

    internal bool TakeHit(int damage)
    {
        _health -= damage;
        return _health <= 0;
    }

    internal bool Advance()
    {
        _pathIndex++;
        return _pathIndex == _path.Count - 1;
    }
}
