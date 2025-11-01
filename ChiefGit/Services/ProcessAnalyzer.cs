using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Management;
using System.Threading.Tasks;
using ChiefGit.Models;

namespace ChiefGit.Services
{
    public class ProcessAnalyzer
    {
        public async Task<List<ProcessInfo>> AnalyzeProcesses()
        {
            return await Task.Run(() =>
            {
                var processInfos = new List<ProcessInfo>();
                var processes = Process.GetProcesses();
                
                foreach (var process in processes)
                {
                    try
                    {
                        var info = new ProcessInfo
                        {
                            ProcessId = process.Id,
                            ProcessName = process.ProcessName,
                            ExecutablePath = GetProcessPath(process),
                            StartTime = process.StartTime,
                            CommandLine = GetCommandLine(process.Id)
                        };
                        
                        // Analyze modules
                        info.LoadedModules = AnalyzeProcessModules(process);
                        info.HasInjectedModules = info.LoadedModules.Any(m => m.IsInjected);
                        
                        processInfos.Add(info);
                    }
                    catch
                    {
                        // Skip processes we can't access
                    }
                }
                
                return processInfos;
            });
        }
        
        public async Task<ProcessScanResult> DeepScanProcess(string processPath)
        {
            return await Task.Run(() =>
            {
                var result = new ProcessScanResult();
                var processes = Process.GetProcessesByName(System.IO.Path.GetFileNameWithoutExtension(processPath));
                
                if (processes.Length == 0)
                {
                    result.Findings.Add("Process not currently running");
                    return result;
                }
                
                var process = processes[0];
                result.ProcessInfo = new ProcessInfo
                {
                    ProcessId = process.Id,
                    ProcessName = process.ProcessName,
                    ExecutablePath = processPath,
                    StartTime = process.StartTime
                };
                
                // Check for injected modules
                result.ProcessInfo.LoadedModules = AnalyzeProcessModules(process);
                result.HasInjections = result.ProcessInfo.LoadedModules.Any(m => m.IsInjected);
                
                if (result.HasInjections)
                {
                    result.Findings.Add("⚠️ Injected modules detected");
                    result.SuspiciousScore += 40;
                }
                
                // Check for suspicious memory regions
                result.HasSuspiciousMemory = CheckSuspiciousMemory(process);
                if (result.HasSuspiciousMemory)
                {
                    result.Findings.Add("⚠️ Suspicious memory regions detected (RWX pages)");
                    result.SuspiciousScore += 30;
                }
                
                return result;
            });
        }
        
        public async Task<List<ProcessInfo>> GenerateMockData()
        {
            return await Task.Run(() =>
            {
                var random = new Random();
                var processInfos = new List<ProcessInfo>();
                
                var processNames = new[]
                {
                    ("FiveM.exe", @"C:\Program Files\FiveM\FiveM.exe", true),
                    ("chrome.exe", @"C:\Program Files\Google\Chrome\chrome.exe", false),
                    ("explorer.exe", @"C:\Windows\explorer.exe", false),
                    ("svchost.exe", @"C:\Windows\System32\svchost.exe", false),
                    ("suspicious.exe", @"C:\Temp\suspicious.exe", true),
                    ("powershell.exe", @"C:\Windows\System32\WindowsPowerShell\v1.0\powershell.exe", false),
                    ("cmd.exe", @"C:\Windows\System32\cmd.exe", false)
                };
                
                int pid = 1000;
                foreach (var (name, path, isSuspicious) in processNames)
                {
                    var info = new ProcessInfo
                    {
                        ProcessId = pid++,
                        ProcessName = name,
                        ExecutablePath = path,
                        StartTime = DateTime.Now.AddHours(-random.Next(1, 48)),
                        CommandLine = $"{path} {(isSuspicious ? "--inject --hide" : "")}",
                        ParentProcessName = "explorer.exe",
                        ParentProcessId = 500
                    };
                    
                    // Generate mock modules
                    info.LoadedModules = GenerateMockModules(random, isSuspicious);
                    info.HasInjectedModules = info.LoadedModules.Any(m => m.IsInjected);
                    info.HasSuspiciousMemory = isSuspicious && random.Next(100) < 60;
                    
                    // Calculate suspicious score
                    int score = 0;
                    if (isSuspicious) score += 40;
                    if (info.HasInjectedModules) score += 30;
                    if (info.HasSuspiciousMemory) score += 20;
                    if (path.Contains("Temp")) score += 25;
                    
                    info.SuspiciousScore = Math.Min(score, 100);
                    info.Status = info.SuspiciousScore switch
                    {
                        >= 70 => SuspiciousLevel.HighlySuspicious,
                        >= 40 => SuspiciousLevel.Suspicious,
                        _ => SuspiciousLevel.Normal
                    };
                    
                    processInfos.Add(info);
                }
                
                return processInfos;
            });
        }
        
        private List<ModuleInfo> AnalyzeProcessModules(Process process)
        {
            var modules = new List<ModuleInfo>();
            
            try
            {
                foreach (ProcessModule module in process.Modules)
                {
                    var moduleInfo = new ModuleInfo
                    {
                        ModuleName = module.ModuleName,
                        ModulePath = module.FileName,
                        BaseAddress = module.BaseAddress,
                        Size = module.ModuleMemorySize
                    };
                    
                    modules.Add(moduleInfo);
                }
            }
            catch
            {
                // Access denied or process exited
            }
            
            return modules;
        }
        
        private List<ModuleInfo> GenerateMockModules(Random random, bool includeSuspicious)
        {
            var modules = new List<ModuleInfo>
            {
                new ModuleInfo { ModuleName = "kernel32.dll", ModulePath = @"C:\Windows\System32\kernel32.dll", IsSigned = true },
                new ModuleInfo { ModuleName = "ntdll.dll", ModulePath = @"C:\Windows\System32\ntdll.dll", IsSigned = true },
                new ModuleInfo { ModuleName = "user32.dll", ModulePath = @"C:\Windows\System32\user32.dll", IsSigned = true }
            };
            
            if (includeSuspicious && random.Next(100) < 70)
            {
                modules.Add(new ModuleInfo
                {
                    ModuleName = "injected.dll",
                    ModulePath = @"C:\Temp\injected.dll",
                    IsSigned = false,
                    IsInjected = true
                });
            }
            
            return modules;
        }
        
        private bool CheckSuspiciousMemory(Process process)
        {
            // Simplified check - real implementation would use VirtualQueryEx
            return false;
        }
        
        private string GetProcessPath(Process process)
        {
            try
            {
                return process.MainModule?.FileName ?? string.Empty;
            }
            catch
            {
                return string.Empty;
            }
        }
        
        private string GetCommandLine(int processId)
        {
            try
            {
                using var searcher = new ManagementObjectSearcher(
                    $"SELECT CommandLine FROM Win32_Process WHERE ProcessId = {processId}");
                using var objects = searcher.Get();
                
                foreach (var obj in objects)
                {
                    return obj["CommandLine"]?.ToString() ?? string.Empty;
                }
            }
            catch
            {
                // Access denied or WMI not available
            }
            
            return string.Empty;
        }
    }
}
