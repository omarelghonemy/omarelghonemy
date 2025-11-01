using System.Windows;
using ChiefGit.Services;

namespace ChiefGit
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            
            // Initialize database
            DatabaseService.Instance.InitializeDatabase();
        }
    }
}
