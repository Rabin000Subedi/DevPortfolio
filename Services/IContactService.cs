using DevPortfolio.Models;

namespace DevPortfolio.Services;

public interface IContactService
{
    Task SaveAsync(ContactMessage message);
    Task<List<ContactMessage>> GetAllAsync();
}
