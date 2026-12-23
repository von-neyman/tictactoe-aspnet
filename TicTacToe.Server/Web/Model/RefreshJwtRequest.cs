namespace TicTacToe.Server.Web.Model;

using System.ComponentModel.DataAnnotations;

/// <summary>Запрос на обновление токена по refresh-токену.</summary>
public class RefreshJwtRequest
{
    /// <summary>Refresh-токен, выданный при входе или при предыдущем обновлении.</summary>
    [Required(ErrorMessage = "Токен обновления не передан.")]
    public string RefreshToken { get; set; } = null!;
}