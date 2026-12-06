namespace TowerDefense.Core;

public class Tower
{
    public Tower(MapCell position)
    {
        Position = position;
    }

    public MapCell Position { get; }
    public int Level { get; private set; } = 1;
    public int Damage => Level;

    internal void Upgrade()
    {
        Level++;
    }

   internal virtual void Attack(IReadOnlyList<Enemy> enemies)
    {
    FindTarget(enemies, range: 2)?.TakeHit(Damage);
    }

    internal Enemy? FindTarget(IReadOnlyList<Enemy> enemies, int range)
    {
    return enemies.FirstOrDefault(enemy =>
        Math.Abs(enemy.Position.Row - Position.Row)
        + Math.Abs(enemy.Position.Column - Position.Column) <= range);
    }
}
