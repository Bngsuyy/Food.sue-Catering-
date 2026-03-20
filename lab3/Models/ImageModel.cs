namespace lab3.Models;

public class ImageModel
{
    public int    Id          { get; set; }
    public string FileName    { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public long   FileSize    { get; set; }
    public byte[] Data        { get; set; } = Array.Empty<byte>();
    public string? UploadedByUserId { get; set; }
    public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
}
