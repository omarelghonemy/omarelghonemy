using System;

namespace ChiefGit.Models
{
    public class RegistryEntry
    {
        public string KeyPath { get; set; } = string.Empty;
        public string ValueName { get; set; } = string.Empty;
        public string ValueData { get; set; } = string.Empty;
        public string ValueType { get; set; } = string.Empty;
        public DateTime LastModified { get; set; }
        public string Category { get; set; } = string.Empty; // Autorun, Persistence, IFEO, etc.
        public SuspiciousLevel Status { get; set; }
        public int SuspiciousScore { get; set; }
        public string Description { get; set; } = string.Empty;
    }
}
