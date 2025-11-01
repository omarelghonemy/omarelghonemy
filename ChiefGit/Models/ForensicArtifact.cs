using System;

namespace ChiefGit.Models
{
    public class ForensicArtifact
    {
        public int Id { get; set; }
        public ArtifactType Type { get; set; }
        public string Name { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; }
        public string Path { get; set; } = string.Empty;
        public string Details { get; set; } = string.Empty;
        public SuspiciousLevel SuspiciousLevel { get; set; }
        public int SuspiciousScore { get; set; }
        public string Reason { get; set; } = string.Empty;
        public string Hash { get; set; } = string.Empty;
        public bool IsPreserved { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        
        public string StatusColor => SuspiciousLevel switch
        {
            SuspiciousLevel.Normal => "#4CAF50",
            SuspiciousLevel.Suspicious => "#FF9800",
            SuspiciousLevel.HighlySuspicious => "#F44336",
            _ => "#4CAF50"
        };
        
        public string StatusText => SuspiciousLevel switch
        {
            SuspiciousLevel.Normal => "Normal",
            SuspiciousLevel.Suspicious => "Suspicious",
            SuspiciousLevel.HighlySuspicious => "Highly Suspicious",
            _ => "Unknown"
        };
    }
}
