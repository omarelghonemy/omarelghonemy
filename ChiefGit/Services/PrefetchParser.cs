using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using ChiefGit.Models;

namespace ChiefGit.Services
{
    public class PrefetchParser
    {
        private const string PrefetchPath = @"C:\Windows\Prefetch";
        
        public async Task<List<PrefetchEntry>> ParsePrefetchFiles()
        {
            return await Task.Run(() =>
            {
                var entries = new List<PrefetchEntry>();
                
                if (!Directory.Exists(PrefetchPath))
                {
                    return entries;
                }
                
                try
                {
                    var prefetchFiles = Directory.GetFiles(PrefetchPath, "*.pf");
                    
                    foreach (var file in prefetchFiles)
                    {
                        try
                        {
                            var fileInfo = new FileInfo(file);
                            var entry = new PrefetchEntry
                            {
                                FileName = fileInfo.Name,
                                ExecutablePath = ExtractExecutablePath(fileInfo.Name),
                                LastExecuted = fileInfo.LastWriteTime,
                                ExecutionCount = 1 // Simplified - actual parsing would read from file
                            };
                            
                            entries.Add(entry);
                        }
                        catch
                        {
                            // Skip files that can't be parsed
                        }
                    }
                }
                catch (UnauthorizedAccessException)
                {
                    throw new UnauthorizedAccessException("Administrator privileges required for Prefetch access");
                }
                
                return entries;
            });
        }
        
        public async Task<List<PrefetchEntry>> GenerateMockData()
        {
            return await Task.Run(() =>
            {
                var random = new Random();
                var entries = new List<PrefetchEntry>();
                
                var executables = new[]
                {
                    @"C:\Program Files\FiveM\FiveM.exe",
                    @"C:\Windows\System32\cmd.exe",
                    @"C:\Windows\System32\powershell.exe",
                    @"C:\Program Files\Google\Chrome\chrome.exe",
                    @"C:\Windows\explorer.exe",
                    @"C:\Temp\suspicious.exe",
                    @"C:\Users\Admin\Downloads\malware.exe",
                    @"C:\Windows\System32\svchost.exe"
                };
                
                for (int i = 0; i < 30; i++)
                {
                    var exePath = executables[random.Next(executables.Length)];
                    var fileName = Path.GetFileName(exePath);
                    
                    var entry = new PrefetchEntry
                    {
                        FileName = $"{fileName.ToUpper()}-{Guid.NewGuid().ToString().Substring(0, 8).ToUpper()}.pf",
                        ExecutablePath = exePath,
                        LastExecuted = DateTime.Now.AddDays(-random.Next(30)).AddHours(-random.Next(24)),
                        ExecutionCount = random.Next(1, 100),
                        FilesAccessed = GenerateAccessedFiles(random),
                        DirectoriesAccessed = GenerateAccessedDirectories(random)
                    };
                    
                    // Calculate suspicious score
                    int score = 0;
                    if (exePath.Contains("FiveM")) score += 25;
                    if (exePath.Contains("Temp") || exePath.Contains("Downloads")) score += 30;
                    if (exePath.Contains("malware") || exePath.Contains("suspicious")) score += 50;
                    if (entry.ExecutionCount == 1) score += 15;
                    
                    entry.SuspiciousScore = Math.Min(score, 100);
                    entry.Status = entry.SuspiciousScore switch
                    {
                        >= 70 => SuspiciousLevel.HighlySuspicious,
                        >= 40 => SuspiciousLevel.Suspicious,
                        _ => SuspiciousLevel.Normal
                    };
                    
                    entries.Add(entry);
                }
                
                return entries.OrderByDescending(e => e.LastExecuted).ToList();
            });
        }
        
        private string ExtractExecutablePath(string prefetchFileName)
        {
            // Remove .pf extension and hash
            var name = prefetchFileName.Replace(".pf", "");
            var parts = name.Split('-');
            return parts.Length > 0 ? parts[0] : name;
        }
        
        private List<string> GenerateAccessedFiles(Random random)
        {
            var files = new List<string>();
            int count = random.Next(5, 15);
            
            for (int i = 0; i < count; i++)
            {
                files.Add($@"C:\Windows\System32\file{i}.dll");
            }
            
            return files;
        }
        
        private List<string> GenerateAccessedDirectories(Random random)
        {
            return new List<string>
            {
                @"C:\Windows\System32",
                @"C:\Program Files",
                @"C:\Users\Admin\AppData\Local"
            };
        }
    }
}
