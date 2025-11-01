using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ChiefGit.Models;

namespace ChiefGit.Services
{
    public class ForensicEngine
    {
        private readonly UsnJournalParser _usnParser;
        private readonly PrefetchParser _prefetchParser;
        private readonly ProcessAnalyzer _processAnalyzer;
        private readonly RegistryAnalyzer _registryAnalyzer;
        private readonly BamAnalyzer _bamAnalyzer;
        private readonly EventLogAnalyzer _eventLogAnalyzer;
        private readonly SuspiciousScoreCalculator _scoreCalculator;
        
        public ForensicEngine()
        {
            _usnParser = new UsnJournalParser();
            _prefetchParser = new PrefetchParser();
            _processAnalyzer = new ProcessAnalyzer();
            _registryAnalyzer = new RegistryAnalyzer();
            _bamAnalyzer = new BamAnalyzer();
            _eventLogAnalyzer = new EventLogAnalyzer();
            _scoreCalculator = new SuspiciousScoreCalculator();
        }
        
        public async Task<ScanResult> PerformFullSystemScan(bool simulationMode = false)
        {
            var result = new ScanResult
            {
                StartTime = DateTime.Now
            };
            
            try
            {
                if (simulationMode)
                {
                    result.UsnEntries = await _usnParser.GenerateMockData();
                    result.PrefetchEntries = await _prefetchParser.GenerateMockData();
                    result.ProcessInfos = await _processAnalyzer.GenerateMockData();
                    result.RegistryEntries = await _registryAnalyzer.GenerateMockData();
                    result.BamEntries = await _bamAnalyzer.GenerateMockData();
                    result.EventLogEntries = await _eventLogAnalyzer.GenerateMockData();
                }
                else
                {
                    // Real forensic operations
                    result.UsnEntries = await _usnParser.ParseUsnJournal();
                    result.PrefetchEntries = await _prefetchParser.ParsePrefetchFiles();
                    result.ProcessInfos = await _processAnalyzer.AnalyzeProcesses();
                    result.RegistryEntries = await _registryAnalyzer.AnalyzeRegistry();
                    result.BamEntries = await _bamAnalyzer.ParseBamData();
                    result.EventLogEntries = await _eventLogAnalyzer.ParseEventLogs();
                }
                
                // Calculate suspicious scores
                _scoreCalculator.CalculateScores(result);
                
                result.EndTime = DateTime.Now;
                result.Success = true;
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.ErrorMessage = ex.Message;
                result.EndTime = DateTime.Now;
            }
            
            return result;
        }
        
        public async Task<ProcessScanResult> ScanSpecificProcess(string processPath)
        {
            return await _processAnalyzer.DeepScanProcess(processPath);
        }
    }
    
    public class ScanResult
    {
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public bool Success { get; set; }
        public string ErrorMessage { get; set; } = string.Empty;
        
        public List<UsnJournalEntry> UsnEntries { get; set; } = new();
        public List<PrefetchEntry> PrefetchEntries { get; set; } = new();
        public List<ProcessInfo> ProcessInfos { get; set; } = new();
        public List<RegistryEntry> RegistryEntries { get; set; } = new();
        public List<BamEntry> BamEntries { get; set; } = new();
        public List<EventLogEntry> EventLogEntries { get; set; } = new();
        
        public int TotalArtifacts => UsnEntries.Count + PrefetchEntries.Count + 
                                     ProcessInfos.Count + RegistryEntries.Count + 
                                     BamEntries.Count + EventLogEntries.Count;
        
        public int SuspiciousArtifacts
        {
            get
            {
                int count = 0;
                count += UsnEntries.FindAll(e => e.Status != SuspiciousLevel.Normal).Count;
                count += PrefetchEntries.FindAll(e => e.Status != SuspiciousLevel.Normal).Count;
                count += ProcessInfos.FindAll(e => e.Status != SuspiciousLevel.Normal).Count;
                count += RegistryEntries.FindAll(e => e.Status != SuspiciousLevel.Normal).Count;
                count += BamEntries.FindAll(e => e.Status != SuspiciousLevel.Normal).Count;
                count += EventLogEntries.FindAll(e => e.Status != SuspiciousLevel.Normal).Count;
                return count;
            }
        }
    }
    
    public class ProcessScanResult
    {
        public ProcessInfo ProcessInfo { get; set; } = new();
        public List<string> Findings { get; set; } = new();
        public bool HasInjections { get; set; }
        public bool HasSuspiciousMemory { get; set; }
        public int SuspiciousScore { get; set; }
    }
}
