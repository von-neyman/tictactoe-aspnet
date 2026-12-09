namespace TicTacToe.Server.Web.Model;

using System.ComponentModel.DataAnnotations;
using TicTacToe.Server.Domain.Enum;
using TicTacToe.Server.Domain.Model;

/// <summary>Модель игрового поля для взаимодействия с клиентом.</summary>
public class GameFieldDto : IValidatableObject
{
    /// <summary>Матрица клеток игрового поля.</summary>
    [Required(ErrorMessage = "Игровое поле не передано.")]
    public CellState[][] Cells { get; set; } = null!;

    /// <summary>Проверяет, что поле передано, имеет размер 3×3 и содержит только допустимые значения клеток.</summary>
    /// <param name="validationContext">Контекст валидации.</param>
    /// <returns>Список ошибок валидации.</returns>
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Cells == null)
        {
            yield return new ValidationResult("Игровое поле не передано.", new[] { nameof(Cells) });
            yield break;
        }

        if (Cells.Length != GameField.Size)
        {
            yield return new ValidationResult($"Игровое поле должно содержать {GameField.Size} строки.", new[] { nameof(Cells) });
            yield break;
        }

        for (int row = 0; row < Cells.Length; row++)
        {
            var line = Cells[row];

            if (line == null || line.Length != GameField.Size)
            {
                yield return new ValidationResult($"Строка {row + 1} должна содержать {GameField.Size} клетки.", new[] { nameof(Cells) });
                yield break;
            }

            for (int col = 0; col < line.Length; col++)
            {
                if (!Enum.IsDefined(typeof(CellState), line[col]))
                {
                    yield return new ValidationResult($"Недопустимое значение клетки ({row + 1};{col + 1}).", new[] { nameof(Cells) });
                    yield break;
                }
            }
        }
    }
}