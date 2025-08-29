using System;
using System.Collections.Generic;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Input;
using Minesweeper;

namespace Minesweeper.Views
{
    public partial class MainWindow : Window
    {
        private Board gameBoard;
        private Button[,] buttons = new Button[10, 10];
        private bool firstClick = true;

        public MainWindow()
        {
            InitializeComponent();

            gameBoard = new Board(10, 10); // создаём пустое поле
            InitBoardUI();
        }

        private void InitBoardUI()
        {
            for (int y = 0; y < 10; y++)
            {
                for (int x = 0; x < 10; x++)
                {
                    var btn = new Button
                    {
                        Width = 45,
                        Height = 45,
                        Content = "",
                        Tag = (x, y),
                        FontSize = 24
                    };

                    btn.Click += Cell_LeftClick;
                    btn.PointerReleased += Cell_RightClick;

                    buttons[x, y] = btn;
                    BoardGrid.Children.Add(btn);
                }
            }
        }

        private void Cell_LeftClick(object? sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is (int x, int y))
            {
                var cell = gameBoard.Cells[x, y];

                if (cell.IsOpened || cell.IsFlagged) return;

                // Генерация мин после первого клика
                if (firstClick)
                {
                    gameBoard.PlaceMines(12, x, y); // 10 мин, исключая эту клетку
                    firstClick = false;
                }

                if (cell.IsMine)
                {
                    btn.Content = "💣";
                    GameOver();
                    return;
                }

                OpenCellsBFS(x, y);
                CheckWin();
            }
        }

        private void Cell_RightClick(object? sender, PointerReleasedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is (int x, int y))
            {
                var point = e.GetCurrentPoint(btn);

                if (point.Properties.PointerUpdateKind == Avalonia.Input.PointerUpdateKind.RightButtonReleased)
                {
                    var cell = gameBoard.Cells[x, y];
                    if (cell.IsOpened) return;

                    cell.IsFlagged = !cell.IsFlagged;
                    btn.Content = cell.IsFlagged ? "🚩" : "";
                }
            }
        }
        

        private void OpenCellsBFS(int startX, int startY)
        {
            var queue = new Queue<(int x, int y)>();
            queue.Enqueue((startX, startY));

            while (queue.Count > 0)
            {
                var (x, y) = queue.Dequeue();
                var cell = gameBoard.Cells[x, y];
                var btn = buttons[x, y];

                if (cell.IsOpened || cell.IsFlagged) continue;

                cell.IsOpened = true;

                // Показываем мину или число
                btn.Content = cell.IsMine ? "💣" : (cell.MinesNear > 0 ? cell.MinesNear.ToString() : "");

                // Если клетка пустая (0 мин рядом), добавляем соседей
                if (cell.MinesNear == 0 && !cell.IsMine)
                {
                    for (int dx = -1; dx <= 1; dx++)
                        for (int dy = -1; dy <= 1; dy++)
                        {
                            int nx = x + dx;
                            int ny = y + dy;
                            if (nx >= 0 && nx < gameBoard.Width && ny >= 0 && ny < gameBoard.Height)
                            {
                                queue.Enqueue((nx, ny));
                                btn.Content = "";
                                btn.Background = Avalonia.Media.Brushes.LightBlue;
                            }
                        }
                }
            }
        }
        
        private void CheckWin()
        {
            for (int x = 0; x < gameBoard.Width; x++)
            for (int y = 0; y < gameBoard.Height; y++)
            {
                var cell = gameBoard.Cells[x, y];
                if (!cell.IsMine && !cell.IsOpened)
                    return; // ещё есть закрытые безопасные клетки
            }

            // Если дошли сюда — все безопасные клетки открыты → победа
            Win();
        }

        private void Win()
        {
            // Можно заблокировать кнопки
            for (int x = 0; x < gameBoard.Width; x++)
            for (int y = 0; y < gameBoard.Height; y++)
                buttons[x, y].IsEnabled = false;

            // Окно победы
            var msgBox = new Window
            {
                Width = 200,
                Height = 100,
                Content = new TextBlock
                {
                    Text = "You Win! 🎉",
                    HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center,
                    VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center
                }
            };
            msgBox.Show();
        }

        
        private void GameOver()
        {
            // открываем все мины
            for (int x = 0; x < gameBoard.Width; x++)
            for (int y = 0; y < gameBoard.Height; y++)
            {
                var c = gameBoard.Cells[x, y];
                if (c.IsMine)
                    buttons[x, y].Content = "💣";
            }

            // можно заблокировать дальнейшие клики
            for (int x = 0; x < gameBoard.Width; x++)
            for (int y = 0; y < gameBoard.Height; y++)
                buttons[x, y].IsEnabled = false;

            // вывод сообщения
            var msgBox = new Window
            {
                Width = 200,
                Height = 100,
                Content = new TextBlock
                {
                    Text = "Game Over 💥",
                    HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center,
                    VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center
                }
            };
            msgBox.Show();
        }
        
    }
}
