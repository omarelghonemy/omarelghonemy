using System;
using System.Collections.Generic;

namespace ChiefGit.Models
{
    public class ProcessInfo
    {
        public int ProcessId { get; set; }
        public string ProcessName { get; set; } = string.Empty;
        public string ExecutablePath { get; set; } = string.Empty;
        public string CommandLine { get; set; } = string.Empty;
        public DateTime StartTime { get; set; }
        public List<ModuleInfo> LoadedModules { get; set; } = new();
        public bool HasInjectedModules { get; set; }
        public bool HasSuspiciousMemory { get; set; }
        public SuspiciousLevel Status { get; set; }
        public int SuspiciousScore { get; set; }
        public string ParentProcessName { get; set; } = string.Empty;
        public int ParentProcessId { get; set; }
    }
    
    public class ModuleInfo
    {
        public string ModuleName { get; set; } = string.Empty;
        public string ModulePath { get; set; } = string.Empty;
        public IntPtr BaseAddress { get; set; }
        public int Size { get; set; }
        public bool IsSigned { get; set; }
        public bool IsInjected { get; set; }
        public string Hash { get; set; } = string.Empty;
    }
}
