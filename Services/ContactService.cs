using DevPortfolio.Data;
using DevPortfolio.Models;
using Microsoft.EntityFrameworkCore;

namespace DevPortfolio.Services;

public class ContactService : IContactService
{
    private readonly AppDbContext _db;

    public ContactService(AppDbContext db)
    {
        _db = db;
    }

    public async Task SaveAsync(ContactMessage message)
    {
        message.SentDate = DateTime.UtcNow;
        _db.ContactMessages.Add(message);
        await _db.SaveChangesAsync();
    }

    public async Task<List<ContactMessage>> GetAllAsync()
    {
        return await _db.ContactMessages
            .AsNoTracking()
            .OrderByDescending(m => m.SentDate)
            .ToListAsync();
    }
}
