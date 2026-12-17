using DevPortfolio.Data;
using DevPortfolio.Models;
using Microsoft.EntityFrameworkCore;

namespace DevPortfolio.Services;

public class ProjectService : IProjectService
{
    private readonly AppDbContext _db;

    public ProjectService(AppDbContext db)
    {
        _db = db;
    }

    // AsNoTracking: we only read these, so EF does not need to watch them for changes.
    public async Task<List<Project>> GetAllAsync()
    {
        return await _db.Projects
            .AsNoTracking()
            .OrderBy(p => p.DisplayOrder)
            .ThenByDescending(p => p.CreatedDate)
            .ToListAsync();
    }

    // Groups projects by category and counts them, for the filter chips.
    public async Task<List<CategoryCount>> GetCategoryCountsAsync()
    {
        var counts = await _db.Projects
            .AsNoTracking()
            .GroupBy(p => p.Category)
            .Select(g => new CategoryCount(g.Key, g.Count()))
            .ToListAsync();

        return counts.OrderBy(c => c.Name).ToList();
    }

    public async Task<Project?> GetByIdAsync(int id)
    {
        return await _db.Projects
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task CreateAsync(Project project)
    {
        project.CreatedDate = DateTime.UtcNow;
        _db.Projects.Add(project);
        await _db.SaveChangesAsync();
    }

    // Load the saved row, copy over only the fields the form edits, then save.
    // Id and CreatedDate are never taken from the form.
    public async Task<bool> UpdateAsync(Project project)
    {
        var existing = await _db.Projects.FindAsync(project.Id);
        if (existing == null)
        {
            return false;
        }

        existing.Title = project.Title;
        existing.Summary = project.Summary;
        existing.Description = project.Description;
        existing.TechStack = project.TechStack;
        existing.Category = project.Category;
        existing.GitHubUrl = project.GitHubUrl;
        existing.LiveDemoUrl = project.LiveDemoUrl;
        existing.HighlightNotes = project.HighlightNotes;
        existing.DisplayOrder = project.DisplayOrder;

        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var existing = await _db.Projects.FindAsync(id);
        if (existing == null)
        {
            return false;
        }

        _db.Projects.Remove(existing);
        await _db.SaveChangesAsync();
        return true;
    }
}
