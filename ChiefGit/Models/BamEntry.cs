using System;

namespace ChiefGit.Models
{
    public class BamEntry
    {
        public string ExecutablePath { get; set; } = string.Empty;
        public DateTime LastExecuted { get; set; }
        public string UserSid { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public SuspiciousLevel Status { get; set; }
        public int SuspiciousScore { get; set; }
    }
}
