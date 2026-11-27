using System;
using System.Collections.Generic;
using System.Text;

namespace DocuMind.Domain
{
    public class DocumentChunk
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid DocumentId { get; set; }
        public Document? Document { get; set; }
        public int ChunkIndex { get; set; }
        public int PageNumber { get; set; }
        public string Content { get; set; } = string.Empty;
    }
}
