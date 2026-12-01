using System.Collections.Generic;

namespace MusicFestivalManagement
{
    // define the database operations used by the manager
    internal interface IFestivalRepository
    {
        int Add(Person person);
        bool Update(Person person);
        bool Delete(int personID);
        Person FindByID(int personID);
        List<Person> GetAll();
        List<Person> GetByRole(string role);
        bool EmailExists(string email, int excludedPersonID);
    }
}
