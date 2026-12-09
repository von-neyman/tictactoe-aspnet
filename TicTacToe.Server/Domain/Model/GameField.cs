namespace TicTacToe.Server.Domain.Model;

using TicTacToe.Server.Domain.Enum;

/// <summary>Игровое поле для крестиков-ноликов.</summary>
public class GameField
{
    /// <summary>Размер игрового поля.</summary>
    public const int Size = 3;

    /// <summary>Матрица клеток игрового поля. cells[row][col] — доступ к клетке по строке и столбцу.</summary>
    private readonly CellState[][] cells;

    /// <summary>Создаёт пустое игровое поле (все клетки Empty).</summary>
    public GameField()
    {
        cells = new CellState[Size][];
        for (int i = 0; i < Size; i++)
        {
            cells[i] = new CellState[Size];
            for (int j = 0; j < Size; j++)
                cells[i][j] = CellState.Empty;
        }
    }

    /// <summary>Возвращает состояние клетки по строке и столбцу.</summary>
    /// <param name="row">Строка (0-2).</param>
    /// <param name="col">Столбец (0-2).</param>
    public CellState this[int row, int col] => cells[row][col];

    /// <summary>Возвращает новое поле с изменённой клеткой; текущее поле не изменяется.</summary>
    /// <param name="row">Строка (0-2).</param>
    /// <param name="col">Столбец (0-2).</param>
    /// <param name="state">Состояние, которое нужно установить в клетке.</param>
    /// <returns>Новое игровое поле.</returns>
    public GameField WithCell(int row, int col, CellState state)
    {
        var result = new GameField();
        for (int i = 0; i < Size; i++)
            for (int j = 0; j < Size; j++)
                result.cells[i][j] = i == row && j == col ? state : cells[i][j];
        return result;
    }

    /// <summary>Создаёт поле из готовой матрицы клеток.</summary>
    /// <param name="source">Матрица клеток размером Size×Size.</param>
    /// <returns>Новое игровое поле.</returns>
    internal static GameField FromCells(CellState[][] source)
    {
        var field = new GameField();
        for (int i = 0; i < Size; i++)
            for (int j = 0; j < Size; j++)
                field.cells[i][j] = source[i][j];
        return field;
    }
}