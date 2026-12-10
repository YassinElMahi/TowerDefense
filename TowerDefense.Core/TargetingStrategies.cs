namespace TowerDefense.Core;

public delegate Enemy? TargetingStrategy(
    MapCell towerPosition, IEnumerable<Enemy> enemiesInRange);

public static class TargetingStrategies
{
    public static Enemy? FirstInRange(
        MapCell towerPosition, IEnumerable<Enemy> enemiesInRange)
        => enemiesInRange.FirstOrDefault();

    public static Enemy? Closest(
        MapCell towerPosition, IEnumerable<Enemy> enemiesInRange)
        => enemiesInRange.MinBy(enemy => Distance(towerPosition, enemy.Position));

    public static Enemy? Weakest(
        MapCell towerPosition, IEnumerable<Enemy> enemiesInRange)
        => enemiesInRange.MinBy(enemy => enemy.Health);

    public static Enemy? MostAdvanced(
        MapCell towerPosition, IEnumerable<Enemy> enemiesInRange)
        => enemiesInRange.MaxBy(enemy => enemy.PathIndex);

    internal static int Distance(MapCell from, MapCell to)
        => Math.Abs(from.Row - to.Row) + Math.Abs(from.Column - to.Column);
}