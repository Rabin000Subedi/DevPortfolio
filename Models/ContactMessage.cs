using System.ComponentModel.DataAnnotations;

namespace DevPortfolio.Models;

public class ContactMessage
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Name { get; set; } = "";

    [Required, EmailAddress, StringLength(200)]
    public string Email { get; set; } = "";

    [Required, StringLength(2000)]
    public string Message { get; set; } = "";

    public DateTime SentDate { get; set; } = DateTime.UtcNow;
}
