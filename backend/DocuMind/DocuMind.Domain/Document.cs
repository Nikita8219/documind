using System;
using System.Collections.Generic;
using System.Text;

namespace DocuMind.Domain;

public class Document
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string FileName { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public string Status { get; set; } = "Pending"; // Pending, Processing, Ready, Failed
    public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
    public List<DocumentChunk> Chunks { get; set; } = new();
}
