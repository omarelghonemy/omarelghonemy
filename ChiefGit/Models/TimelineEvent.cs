using System;

namespace ChiefGit.Models
{
    public class TimelineEvent
    {
        public int Id { get; set; }
        public DateTime Timestamp { get; set; }
        public ArtifactType Type { get; set; }
        public string EventName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Source { get; set; } = string.Empty;
        public SuspiciousLevel SuspiciousLevel { get; set; }
        public int SuspiciousScore { get; set; }
        public int? RelatedArtifactId { get; set; }
        
        public string TypeIcon => Type switch
        {
            ArtifactType.UsnJournal => "📁",
            ArtifactType.Prefetch => "⚡",
            ArtifactType.Process => "⚙️",
            ArtifactType.Registry => "📋",
            ArtifactType.BAM => "🔄",
            ArtifactType.EventLog => "📝",
            ArtifactType.BrowserHistory => "🌐",
            ArtifactType.Network => "🔌",
            _ => "📄"
        };
    }
}
