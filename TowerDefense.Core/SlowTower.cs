namespace TowerDefense.Core;

public sealed class SlowTower : Tower
{
    public SlowTower(MapCell position) : base(position)
    {
    }

    internal override void Attack(IReadOnlyList<Enemy> enemies)
    {
        Enemy? target = FindTarget(enemies, range: 1);

        if (target is null)
        {
            return;
        }

        target.TakeHit(Damage);
        target.SlowNextAdvance();
    }
}