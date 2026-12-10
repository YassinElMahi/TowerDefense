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

    internal TargetingStrategy Targeting { get; set; }
        = TargetingStrategies.FirstInRange;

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
        var enemiesInRange = enemies.Where(enemy =>
            !enemy.IsDead
            && TargetingStrategies.Distance(Position, enemy.Position) <= range);

        return Targeting(Position, enemiesInRange);
    }
}