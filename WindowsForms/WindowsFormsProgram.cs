using MusicLibraryManagement;
using System;
using System.Configuration;
using System.Windows.Forms;

namespace MusicFestivalManagement
{
    internal static class WindowsFormsProgram
    {
        // start the windows form on a single ui thread
        [STAThread]
        internal static void Run()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            try
            {
                IFestivalRepository repository = new MySqlFestivalRepository(DbConfig.ConnectionString);
                FestivalManager manager = new FestivalManager(repository);
                FestivalForm form = new FestivalForm(manager);
                Application.Run(form);
            }
            catch (ConfigurationErrorsException)
            {
                ShowConfigurationError();
            }
            catch (ArgumentException)
            {
                ShowConfigurationError();
            }
        }

        private static void ShowConfigurationError()
        {
            MessageBox.Show("Database configuration is missing or invalid. Check App.config.",
                            "Music Festival Management", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
