namespace DevPortfolio.Models;

// Login for the admin pages. Set the real password with user-secrets (see README).
public class AdminSettings
{
    public string Username { get; set; } = "admin";
    public string Password { get; set; } = "";
}
