namespace NonogramGenerator.Domain.Nonogram.Models;

public class NonogramClues
{
    public IReadOnlyList<IReadOnlyList<int>> RowClues { get; }
    public IReadOnlyList<IReadOnlyList<int>> ColumnClues { get; }

    public NonogramClues(IReadOnlyList<IReadOnlyList<int>> rowClues, IReadOnlyList<IReadOnlyList<int>> columnClues)
    {
        RowClues = rowClues;
        ColumnClues = columnClues;
    }
}
