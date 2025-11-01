using System;
using System.Collections.Generic;

namespace ChiefGit.Models
{
    public class PrefetchEntry
    {
        public string FileName { get; set; } = string.Empty;
        public string ExecutablePath { get; set; } = string.Empty;
        public DateTime LastExecuted { get; set; }
        public int ExecutionCount { get; set; }
        public List<string> FilesAccessed { get; set; } = new();
        public List<string> DirectoriesAccessed { get; set; } = new();
        public SuspiciousLevel Status { get; set; }
        public int SuspiciousScore { get; set; }
        public string Hash { get; set; } = string.Empty;
    }
}
