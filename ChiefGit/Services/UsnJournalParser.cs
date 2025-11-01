using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using ChiefGit.Models;

namespace ChiefGit.Services
{
    public class UsnJournalParser
    {
        public async Task<List<UsnJournalEntry>> ParseUsnJournal(string driveLetter = "C")
        {
            return await Task.Run(() =>
            {
                var entries = new List<UsnJournalEntry>();
                
                if (!WinApiService.IsAdministrator())
                {
                    throw new UnauthorizedAccessException("Administrator privileges required for USN Journal access");
                }
                
                try
                {
                    string volumePath = $"\\\\.\\{driveLetter}:";
                    IntPtr hVolume = WinApiService.CreateFile(
                        volumePath,
                        WinApiService.GENERIC_READ,
                        WinApiService.FILE_SHARE_READ | WinApiService.FILE_SHARE_WRITE,
                        IntPtr.Zero,
                        WinApiService.OPEN_EXISTING,
                        0,
                        IntPtr.Zero);
                    
                    if (hVolume.ToInt64() == -1)
                    {
                        throw new IOException("Failed to open volume");
                    }
                    
                    try
                    {
                        // Query USN Journal
                        IntPtr pData = System.Runtime.InteropServices.Marshal.AllocHGlobal(
                            System.Runtime.InteropServices.Marshal.SizeOf(typeof(WinApiService.USN_JOURNAL_DATA)));
                        
                        bool success = WinApiService.DeviceIoControl(
                            hVolume,
                            WinApiService.FSCTL_QUERY_USN_JOURNAL,
                            IntPtr.Zero,
                            0,
                            pData,
                            System.Runtime.InteropServices.Marshal.SizeOf(typeof(WinApiService.USN_JOURNAL_DATA)),
                            out int bytesReturned,
                            IntPtr.Zero);
                        
                        if (success)
                        {
                            // Parse USN records (simplified - full implementation would enumerate all records)
                            // This is a placeholder for the actual parsing logic
                        }
                        
                        System.Runtime.InteropServices.Marshal.FreeHGlobal(pData);
                    }
                    finally
                    {
                        WinApiService.CloseHandle(hVolume);
                    }
                }
                catch (Exception ex)
                {
                    // Log error and return empty list or throw
                    Console.WriteLine($"USN Journal parsing error: {ex.Message}");
                }
                
                return entries;
            });
        }
        
        public async Task<List<UsnJournalEntry>> GenerateMockData()
        {
            return await Task.Run(() =>
            {
                var random = new Random();
                var entries = new List<UsnJournalEntry>();
                
                var fileNames = new[] { "FiveM.exe", "document.docx", "config.ini", "suspicious.dll", 
                                       "malware.exe", "system32.dll", "user_data.db", "credentials.txt" };
                var directories = new[] { @"C:\Program Files\FiveM", @"C:\Users\Admin\Documents", 
                                         @"C:\Windows\System32", @"C:\Temp", @"C:\Users\Admin\AppData\Local" };
                var reasons = new[] { "File Created", "File Deleted", "File Renamed", "Data Extended", 
                                     "Info Changed", "Stream Change" };
                
                for (int i = 0; i < 50; i++)
                {
                    var fileName = fileNames[random.Next(fileNames.Length)];
                    var isDeleted = reasons[random.Next(reasons.Length)] == "File Deleted";
                    var isRenamed = reasons[random.Next(reasons.Length)] == "File Renamed";
                    
                    var entry = new UsnJournalEntry
                    {
                        UsnRecordId = 1000000 + i,
                        FileName = fileName,
                        Timestamp = DateTime.Now.AddDays(-random.Next(30)).AddHours(-random.Next(24)),
                        Reason = reasons[random.Next(reasons.Length)],
                        Directory = directories[random.Next(directories.Length)],
                        IsDeleted = isDeleted,
                        IsRenamed = isRenamed,
                        HasInfoChange = random.Next(100) < 20,
                        HasStreamChange = random.Next(100) < 10,
                        OldName = isRenamed ? $"old_{fileName}" : string.Empty
                    };
                    
                    // Calculate suspicious score
                    int score = 0;
                    if (fileName.Contains("FiveM") || fileName.Contains("malware")) score += 30;
                    if (isDeleted) score += 20;
                    if (entry.HasStreamChange) score += 25;
                    if (entry.Directory.Contains("System32") && isDeleted) score += 40;
                    
                    entry.SuspiciousScore = Math.Min(score, 100);
                    entry.Status = entry.SuspiciousScore switch
                    {
                        >= 70 => SuspiciousLevel.HighlySuspicious,
                        >= 40 => SuspiciousLevel.Suspicious,
                        _ => SuspiciousLevel.Normal
                    };
                    
                    entries.Add(entry);
                }
                
                return entries;
            });
        }
    }
}
