using DevPortfolio.Models;
using DevPortfolio.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DevPortfolio.Controllers;

public class ContactController : Controller
{
    private readonly IContactService _contact;

    public ContactController(IContactService contact)
    {
        _contact = contact;
    }

    public IActionResult Index() => View(new ContactMessage());

    // [Bind] lists the only fields we accept from the form.
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Index([Bind("Name,Email,Message")] ContactMessage message)
    {
        if (!ModelState.IsValid)
        {
            return View(message);
        }

        await _contact.SaveAsync(message);
        TempData["Message"] = "Thanks, your message was sent. I'll reply by email.";
        return RedirectToAction(nameof(Index)); // redirect so a refresh does not resend the form
    }

    [Authorize]
    public async Task<IActionResult> Messages()
    {
        return View(await _contact.GetAllAsync());
    }
}
