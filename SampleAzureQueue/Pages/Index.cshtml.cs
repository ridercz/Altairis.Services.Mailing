using System.ComponentModel.DataAnnotations;
using System.Net.Mail;
using Altairis.Services.Mailing;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace SampleAzureQueue.Pages;

public class IndexModel(IMailerService mailerService) : PageModel {

    [BindProperty, Required, EmailAddress]
    public string Recipient { get; set; } = string.Empty;

    [BindProperty, Required]
    public string Subject { get; set; } = string.Empty;

    [BindProperty, Required]
    public string Body { get; set; } = string.Empty;

    [BindProperty]
    public IFormFile? Attachment { get; set; }

    public bool MessageSent { get; private set; }

    public async Task<IActionResult> OnPostAsync() {
        var fileName = this.Attachment is null ? string.Empty : Path.GetFileName(this.Attachment.FileName.Replace('\\', '/'));
        if (this.Attachment is not null && string.IsNullOrWhiteSpace(fileName)) this.ModelState.AddModelError(nameof(this.Attachment), "The attachment must have a filename.");
        if (!this.ModelState.IsValid) return this.Page();

        using var message = new MailMessage {
            Subject = this.Subject,
            Body = this.Body
        };
        message.To.Add(this.Recipient);

        using var attachmentStream = this.Attachment?.OpenReadStream();
        if (this.Attachment is not null && attachmentStream is not null) {
            var contentType = string.IsNullOrWhiteSpace(this.Attachment.ContentType) ? "application/octet-stream" : this.Attachment.ContentType;
            message.Attachments.Add(new Attachment(attachmentStream, fileName, contentType));
        }

        await mailerService.SendMessageAsync(message);

        this.MessageSent = true;
        return this.Page();
    }

}

