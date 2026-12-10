using System;
using System.Collections.Generic;
using System.IO;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using TowerDefense.Core;

namespace TowerDefense.App;

public partial class MainWindow : Window
{
    private readonly Dictionary<MapCell, TextBlock> _cellLabels = new();
    private readonly HashSet<MapCell> _displayedEnemies = new();

    public MainWindow()
    {
        InitializeComponent();

        var mapPanel = this.FindControl<StackPanel>("MapPanel")!;
        var towerChoice = this.FindControl<ComboBox>("TowerChoice")!;
        var targetingChoice = this.FindControl<ComboBox>("TargetingChoice")!;
        var healthText = this.FindControl<TextBlock>("BaseHealthText")!;
        var scoreText = this.FindControl<TextBlock>("ScoreText")!;
        var repairBaseButton = this.FindControl<Button>("RepairBaseButton")!;

        string scoreDirectory = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "TowerDefense");

        var scoreStore = new ScoreStore(Path.Combine(scoreDirectory, "scores.json"));

        string FormatLeaderboard()
        {
            IReadOnlyList<int> scores = scoreStore.Load();

            return scores.Count == 0
                ? "Meilleurs scores : aucun pour l’instant"
                : $"Meilleurs scores : {string.Join(" · ", scores)}";
        }

        scoreText.Text = FormatLeaderboard();

        GameMap map = GameMap.Load(Path.Combine(AppContext.BaseDirectory, "map.json"));
        var waves = WaveDefinition.LoadAll(
            Path.Combine(AppContext.BaseDirectory, "waves.json"));

        var game = new GameSession(map, waves);

        void RefreshDisplay()
        {
            UpdateDisplay(map, game, healthText);
            repairBaseButton.IsEnabled = game.CanRepairBase;
        }

        repairBaseButton.Click += (_, _) =>
        {
            if (game.TryRepairBase())
            {
                repairBaseButton.Content = "Réparation utilisée";
                RefreshDisplay();
            }
        };

        targetingChoice.SelectionChanged += (_, _) =>
        {
            game.Targeting = targetingChoice.SelectedIndex switch
            {
                1 => TargetingStrategies.Closest,
                2 => TargetingStrategies.Weakest,
                3 => TargetingStrategies.MostAdvanced,
                _ => TargetingStrategies.FirstInRange
            };
        };

        for (int row = 0; row < map.Rows; row++)
        {
            var rowPanel = new StackPanel { Orientation = Orientation.Horizontal };

            for (int column = 0; column < map.Columns; column++)
            {
                var position = new MapCell(row, column);
                var cell = CreateCell(map, position);

                cell.PointerPressed += (_, e) =>
                {
                    var properties = e.GetCurrentPoint(cell).Properties;

                    if (properties.IsRightButtonPressed)
                    {
                        if (game.TrySellTower(position))
                        {
                            _cellLabels[position].Text = "";
                        }
                    }
                    else if (properties.IsLeftButtonPressed)
                    {
                        if (game.TryUpgradeTower(position))
                        {
                            _cellLabels[position].Text += "2";
                        }
                        else
                        {
                            (Tower tower, string label) = towerChoice.SelectedIndex switch
                            {
                                1 => (new AreaTower(position), "Z"),
                                2 => (new SlowTower(position), "R"),
                                _ => (new Tower(position), "T")
                            };

                            if (game.TryPlaceTower(tower))
                            {
                                _cellLabels[position].Text = label;
                            }
                        }
                    }

                    RefreshDisplay();
                };

                rowPanel.Children.Add(cell);
            }

            mapPanel.Children.Add(rowPanel);
        }

        RefreshDisplay();

        var timer = new DispatcherTimer
        {
            Interval = TimeSpan.FromMilliseconds(GameSession.TickMilliseconds)
        };

        timer.Tick += (_, _) =>
        {
            game.Update();
            RefreshDisplay();

            if (game.HasEnded)
            {
                timer.Stop();

                int score = game.BaseHealth * 10;
                Directory.CreateDirectory(scoreDirectory);
                scoreStore.Save(score);
                scoreText.Text = $"Score de la partie : {score}\n{FormatLeaderboard()}";
            }
        };

        Opened += (_, _) => timer.Start();
        Closed += (_, _) => timer.Stop();
    }

    private Border CreateCell(GameMap map, MapCell position)
    {
        IBrush background = map.IsBuildable(position) ? Brushes.DarkGreen : Brushes.DimGray;

        if (position == map.Spawn)
        {
            background = Brushes.RoyalBlue;
        }
        else if (position == map.Base)
        {
            background = Brushes.Firebrick;
        }

        var label = new TextBlock
        {
            Text = GetCellLabel(map, position),
            Foreground = Brushes.White,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center
        };

        _cellLabels.Add(position, label);

        return new Border
        {
            Width = 38,
            Height = 38,
            Margin = new Thickness(1),
            Background = background,
            Child = label
        };
    }

    private void UpdateDisplay(GameMap map, GameSession game, TextBlock healthText)
    {
        healthText.Text = $"PV de la base : {game.BaseHealth}    |    Or : {game.Gold}    |    Vague {game.CurrentWaveNumber}/{game.TotalWaves}";

        if (game.HasEnded)
        {
            healthText.Text += game.IsVictory ? "    |    Victoire" : "    |    Défaite";
        }

        foreach (MapCell previous in _displayedEnemies)
        {
            TextBlock label = _cellLabels[previous];
            label.Text = GetCellLabel(map, previous);
            label.Foreground = Brushes.White;
        }

        _displayedEnemies.Clear();

        foreach (MapCell position in game.EnemyPositions)
        {
            TextBlock label = _cellLabels[position];
            label.Text = "●";
            label.Foreground = Brushes.Gold;
            _displayedEnemies.Add(position);
        }
    }

    private static string GetCellLabel(GameMap map, MapCell position)
    {
        if (position == map.Spawn)
        {
            return "D";
        }

        return position == map.Base ? "B" : "";
    }
}