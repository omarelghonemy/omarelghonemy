using System;

namespace ChiefGit.Models
{
    public class UsnJournalEntry
    {
        public long UsnRecordId { get; set; }
        public string FileName { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; }
        public string Reason { get; set; } = string.Empty;
        public string Directory { get; set; } = string.Empty;
        public SuspiciousLevel Status { get; set; }
        public bool IsDeleted { get; set; }
        public bool IsRenamed { get; set; }
        public bool HasInfoChange { get; set; }
        public bool HasStreamChange { get; set; }
        public string OldName { get; set; } = string.Empty;
        public int SuspiciousScore { get; set; }
    }
}
