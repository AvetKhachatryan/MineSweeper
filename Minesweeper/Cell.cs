namespace Minesweeper;

public class Cell
{
    public bool IsMine { get; set; }
    public bool IsFlagged { get; set; }
    public bool IsOpened { get; set; }
    public int MinesNear { get; set; }
}