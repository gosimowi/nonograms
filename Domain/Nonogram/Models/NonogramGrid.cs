namespace NonogramGenerator.Domain.Nonogram.Models;

public class NonogramGrid
{
    public int Rows { get; }
    public int Columns { get; }
    public bool[,] Cells { get; }

    public NonogramGrid(int rows, int columns, bool[,] cells)
    {
        Rows = rows;
        Columns = columns;
        Cells = cells;
    }
}
