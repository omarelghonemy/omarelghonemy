using System;

namespace ChiefGit.Models
{
    public class EventLogEntry
    {
        public int EventId { get; set; }
        public string LogName { get; set; } = string.Empty;
        public string Source { get; set; } = string.Empty;
        public DateTime TimeCreated { get; set; }
        public string Level { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string Computer { get; set; } = string.Empty;
        public SuspiciousLevel Status { get; set; }
        public int SuspiciousScore { get; set; }
    }
}
