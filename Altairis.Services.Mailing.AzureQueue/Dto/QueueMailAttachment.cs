namespace Altairis.Services.Mailing.AzureQueue.Dto;

internal class QueueMailAttachment {

    public string? FileName { get; set; }

    public required string ContentType { get; set; }

    public required string EncodedContent { get; set; }

}
