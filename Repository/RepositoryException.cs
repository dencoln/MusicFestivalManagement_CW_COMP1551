using System;

namespace MusicFestivalManagement
{
    // carry database errors without showing connection details
    internal class RepositoryException : Exception
    {
        // constructor
        public RepositoryException(string message) : base(message)
        {
        }
    }
}
