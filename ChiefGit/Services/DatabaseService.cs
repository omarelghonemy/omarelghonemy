using System;
using System.IO;
using Microsoft.Data.Sqlite;

namespace ChiefGit.Services
{
    public class DatabaseService
    {
        private static DatabaseService? _instance;
        private readonly string _connectionString;
        
        public static DatabaseService Instance => _instance ??= new DatabaseService();
        
        private DatabaseService()
        {
            var dbPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "ChiefGit",
                "forensics.db"
            );
            
            Directory.CreateDirectory(Path.GetDirectoryName(dbPath)!);
            _connectionString = $"Data Source={dbPath}";
        }
        
        public void InitializeDatabase()
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();
            
            var command = connection.CreateCommand();
            command.CommandText = @"
                CREATE TABLE IF NOT EXISTS Artifacts (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Type INTEGER NOT NULL,
                    Name TEXT NOT NULL,
                    Timestamp TEXT NOT NULL,
                    Path TEXT,
                    Details TEXT,
                    SuspiciousLevel INTEGER,
                    SuspiciousScore INTEGER,
                    Reason TEXT,
                    Hash TEXT,
                    IsPreserved INTEGER DEFAULT 0,
                    CreatedAt TEXT NOT NULL
                );
                
                CREATE TABLE IF NOT EXISTS Timeline (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Timestamp TEXT NOT NULL,
                    Type INTEGER NOT NULL,
                    EventName TEXT NOT NULL,
                    Description TEXT,
                    Source TEXT,
                    SuspiciousLevel INTEGER,
                    SuspiciousScore INTEGER,
                    RelatedArtifactId INTEGER,
                    FOREIGN KEY (RelatedArtifactId) REFERENCES Artifacts(Id)
                );
                
                CREATE TABLE IF NOT EXISTS Cases (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    CaseName TEXT NOT NULL,
                    Description TEXT,
                    CreatedAt TEXT NOT NULL,
                    UpdatedAt TEXT NOT NULL,
                    Status TEXT
                );
                
                CREATE TABLE IF NOT EXISTS Correlations (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    ArtifactId1 INTEGER NOT NULL,
                    ArtifactId2 INTEGER NOT NULL,
                    CorrelationType TEXT,
                    Confidence REAL,
                    CreatedAt TEXT NOT NULL,
                    FOREIGN KEY (ArtifactId1) REFERENCES Artifacts(Id),
                    FOREIGN KEY (ArtifactId2) REFERENCES Artifacts(Id)
                );
                
                CREATE INDEX IF NOT EXISTS idx_artifacts_type ON Artifacts(Type);
                CREATE INDEX IF NOT EXISTS idx_artifacts_timestamp ON Artifacts(Timestamp);
                CREATE INDEX IF NOT EXISTS idx_timeline_timestamp ON Timeline(Timestamp);
                CREATE INDEX IF NOT EXISTS idx_timeline_type ON Timeline(Type);
            ";
            
            command.ExecuteNonQuery();
        }
        
        public SqliteConnection GetConnection()
        {
            var connection = new SqliteConnection(_connectionString);
            connection.Open();
            return connection;
        }
    }
}
