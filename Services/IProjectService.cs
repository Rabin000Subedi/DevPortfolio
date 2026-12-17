using DevPortfolio.Models;

namespace DevPortfolio.Services;

public interface IProjectService
{
    Task<List<Project>> GetAllAsync();
    Task<List<CategoryCount>> GetCategoryCountsAsync();
    Task<Project?> GetByIdAsync(int id);
    Task CreateAsync(Project project);
    Task<bool> UpdateAsync(Project project);
    Task<bool> DeleteAsync(int id);
}
