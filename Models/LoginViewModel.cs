using System.ComponentModel.DataAnnotations;

namespace DevPortfolio.Models;

public class LoginViewModel
{
    [Required]
    public string Username { get; set; } = "";

    [Required, DataType(DataType.Password)]
    public string Password { get; set; } = "";
}
