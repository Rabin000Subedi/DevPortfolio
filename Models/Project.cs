using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DevPortfolio.Models;

public class Project
{
    public int Id { get; set; }

    [Required, StringLength(120)]
    public string Title { get; set; } = "";

    [Required, StringLength(300)]
    public string Summary { get; set; } = "";

    // What the project does and how it is built. Separate paragraphs with a blank line.
    [Required]
    public string Description { get; set; } = "";

    // Comma-separated, for example: "C#, ASP.NET Core MVC, EF Core, MySQL"
    [Required, StringLength(300)]
    [Display(Name = "Tech stack")]
    public string TechStack { get; set; } = "";

    [Required, StringLength(60)]
    public string Category { get; set; } = "";

    [Url, StringLength(300)]
    [Display(Name = "GitHub URL")]
    public string? GitHubUrl { get; set; }

    [Url, StringLength(300)]
    [Display(Name = "Live demo URL")]
    public string? LiveDemoUrl { get; set; }

    // Key technical takeaways, one per line.
    [Display(Name = "Key takeaways")]
    public string? HighlightNotes { get; set; }

    // Lower numbers appear first on the home page.
    [Display(Name = "Display order")]
    public int DisplayOrder { get; set; }

    [Display(Name = "Created date")]
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

    // Helper for views: "C#, EF Core" becomes ["C#", "EF Core"]. Not stored in the database.
    [NotMapped]
    public string[] TechStackList =>
        TechStack.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
}
