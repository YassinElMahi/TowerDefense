namespace TowerDefense.Core;

public sealed class AreaTower : Tower
{
    public AreaTower(MapCell position) : base(position)
    {
    }

    internal override void Attack(IReadOnlyList<Enemy> enemies)
    {
        foreach (Enemy enemy in enemies)
        {
            int distance = Math.Abs(enemy.Position.Row - Position.Row)
                + Math.Abs(enemy.Position.Column - Position.Column);

            if (distance <= 2)
            {
                enemy.TakeHit(Damage);
            }
        }
    }
}