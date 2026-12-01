using System;
using System.Configuration;

namespace MusicFestivalManagement
{
    // load the database connection settings
    internal static class DbConfig
    {
        // use the environment setting or app.config
        public static string ConnectionString
        {
            get
            {
                string connectionString = Environment.GetEnvironmentVariable("FESTIVAL_CONNECTION_STRING");
                if (!string.IsNullOrWhiteSpace(connectionString))
                {
                    return connectionString;
                }

                ConnectionStringSettings settings = ConfigurationManager.ConnectionStrings["FestivalDatabase"];
                if (settings == null || string.IsNullOrWhiteSpace(settings.ConnectionString))
                {
                    throw new ConfigurationErrorsException("Configure FestivalDatabase in App.config.");
                }
                return settings.ConnectionString;
            }
        }
    }
}
