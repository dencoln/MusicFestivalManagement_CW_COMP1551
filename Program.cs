using MusicLibraryManagement;
using System;
using System.Configuration;

namespace MusicFestivalManagement
{
    // start the application
    internal class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            if (args.Length == 0 || args[0] != "--console")
            {
                WindowsFormsProgram.Run();
                return;
            }
            ConsoleWindow.Open();
            FestivalUI ui = new FestivalUI();
            try
            {
                // connect the repository, manager and controller as in lab7
                IFestivalRepository repository = new MySqlFestivalRepository(DbConfig.ConnectionString);
                FestivalManager manager = new FestivalManager(repository);
                FestivalController controller = new FestivalController(ui, manager);
                controller.Run();
            }
            catch (ConfigurationErrorsException)
            {
                ui.ShowError("Database configuration is missing or invalid. Check App.config.");
            }
            catch (ArgumentException)
            {
                // show a safe error without the connection details
                ui.ShowError("Database configuration is invalid. Check App.config.");
            }
        }
    }
}
