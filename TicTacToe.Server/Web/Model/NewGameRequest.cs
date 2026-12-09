namespace TicTacToe.Server.Web.Model;

using System.ComponentModel.DataAnnotations;
using TicTacToe.Server.Domain.Enum;

/// <summary>Запрос на создание новой игры.</summary>
public class NewGameRequest : IValidatableObject
{
    /// <summary>Символ, выбранный игроком (X или O).</summary>
    [EnumDataType(typeof(CellState), ErrorMessage = "Символ должен быть X или O.")]
    public CellState PlayerSymbol { get; set; }

    /// <summary>Сложность игры (null — игра с человеком, иначе — с компьютером).</summary>
    [Range(0, 9, ErrorMessage = "Сложность должна быть от 0 до 9.")]
    public int? Difficulty { get; set; }

    /// <summary>Проверяет, что выбран именно X или O (Empty недопустим).</summary>
    /// <param name="validationContext">Контекст валидации.</param>
    /// <returns>Список ошибок валидации.</returns>
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (PlayerSymbol != CellState.X && PlayerSymbol != CellState.O)
            yield return new ValidationResult("Символ должен быть X или O.", new[] { nameof(PlayerSymbol) });
    }
}