using Microsoft.AspNetCore.Http;

namespace CollabSpaceAI.Application.Interfaces.Auth
{
    public interface IEmailService
    {
        Task SendEmailAsync(string mailto, string subject, string body);

       // Task SendEmailAsync(string mailto, string subject, string body, IList<IFormFile> formFiles = null);
    }
}