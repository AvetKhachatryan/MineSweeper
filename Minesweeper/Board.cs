using System;
namespace Minesweeper;

class Board
{
    public int Width { get; }
    public int Height { get; }
    public Cell[,] Cells { get; }

    public Board(int width = 10, int height = 10)
    {
        Width = width;
        Height = height;
        Cells = new Cell[width, height];

        for (int x = 0; x < width; x++)
        for (int y = 0; y < height; y++)
            Cells[x, y] = new Cell();
    }


    public void PlaceMines(int mineCount, int safeX, int safeY)
    {
        var rnd = new Random();
        int placed = 0;

        while (placed < mineCount)
        {
            int x = rnd.Next(Width);
            int y = rnd.Next(Height);

            // никогда не ставим мину на первую выбранную клетку
            if (!Cells[x, y].IsMine && (x != safeX || y != safeY))
            {
                Cells[x, y].IsMine = true;
                placed++;
            }
        }

        CalculateMinesNear();
    }


    private void CalculateMinesNear()
    {
        for (int x = 0; x < Width; x++)
        {
            for (int y = 0; y < Height; y++)
            {
                if (Cells[x, y].IsMine) continue;

                int count = 0;

                for (int dx = -1; dx <= 1; dx++)
                {
                    for (int dy = -1; dy <= 1; dy++)
                    {
                        int nx = x + dx;
                        int ny = y + dy;

                        if (nx >= 0 && nx < Width && ny >= 0 && ny < Height)
                            if (Cells[nx, ny].IsMine)
                                count++;
                    }
                }

                Cells[x, y].MinesNear = count; // твоя переменная
            }
        }
    }
}
