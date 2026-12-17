namespace DevPortfolio.Models;

// Everything the home page needs, bundled into one object.
public class PortfolioViewModel
{
    public List<Project> Projects { get; set; } = new();
    public List<CategoryCount> Categories { get; set; } = new();
    public string? SelectedCategory { get; set; }
}
