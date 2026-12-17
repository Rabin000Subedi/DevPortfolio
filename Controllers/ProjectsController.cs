using DevPortfolio.Models;
using DevPortfolio.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DevPortfolio.Controllers;

public class ProjectsController : Controller
{
    private readonly IProjectService _projects;

    public ProjectsController(IProjectService projects)
    {
        _projects = projects;
    }

    // Public: /Projects/Details/3
    public async Task<IActionResult> Details(int id)
    {
        var project = await _projects.GetByIdAsync(id);
        if (project == null)
        {
            return NotFound();
        }

        return View(project);
    }

    // ---- Admin only: every action below needs the cookie login ----

    [Authorize]
    public async Task<IActionResult> Manage()
    {
        return View(await _projects.GetAllAsync());
    }

    [Authorize]
    public async Task<IActionResult> Create()
    {
        await LoadCategoriesAsync();
        return View(new Project { DisplayOrder = 10 });
    }

    [Authorize, HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Project project)
    {
        project.Id = 0; // never trust an Id sent from the browser when creating

        if (!ModelState.IsValid)
        {
            await LoadCategoriesAsync();
            return View(project);
        }

        await _projects.CreateAsync(project);
        TempData["Message"] = "Project added.";
        return RedirectToAction(nameof(Manage));
    }

    [Authorize]
    public async Task<IActionResult> Edit(int id)
    {
        var project = await _projects.GetByIdAsync(id);
        if (project == null)
        {
            return NotFound();
        }

        await LoadCategoriesAsync();
        return View(project);
    }

    [Authorize, HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Project project)
    {
        project.Id = id; // the Id in the URL is the one that counts

        if (!ModelState.IsValid)
        {
            await LoadCategoriesAsync();
            return View(project);
        }

        var updated = await _projects.UpdateAsync(project);
        if (!updated)
        {
            return NotFound();
        }

        TempData["Message"] = "Project saved.";
        return RedirectToAction(nameof(Manage));
    }

    // GET shows a "are you sure?" page. POST does the delete.
    [Authorize]
    public async Task<IActionResult> Delete(int id)
    {
        var project = await _projects.GetByIdAsync(id);
        if (project == null)
        {
            return NotFound();
        }

        return View(project);
    }

    [Authorize, HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var deleted = await _projects.DeleteAsync(id);
        if (!deleted)
        {
            return NotFound();
        }

        TempData["Message"] = "Project deleted.";
        return RedirectToAction(nameof(Manage));
    }

    // Feeds the category suggestions in the form, so you reuse names instead of mistyping them.
    private async Task LoadCategoriesAsync()
    {
        var counts = await _projects.GetCategoryCountsAsync();
        ViewData["Categories"] = counts.Select(c => c.Name).ToList();
    }
}
