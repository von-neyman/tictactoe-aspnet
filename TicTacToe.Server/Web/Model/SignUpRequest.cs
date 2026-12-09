namespace TicTacToe.Server.Web.Model;

using System.ComponentModel.DataAnnotations;

/// <summary>Запрос на регистрацию пользователя.</summary>
public class SignUpRequest
{
    /// <summary>Логин пользователя.</summary>
    [Required(ErrorMessage = "Логин обязателен.")]
    [StringLength(50, ErrorMessage = "Логин должен содержать не более 50 символов.")]
    public string Login { get; set; } = null!;

    /// <summary>Пароль пользователя.</summary>
    [Required(ErrorMessage = "Пароль обязателен.")]
    [StringLength(50, ErrorMessage = "Пароль должен содержать не более 50 символов.")]
    public string Password { get; set; } = null!;
}