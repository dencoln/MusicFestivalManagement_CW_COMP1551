using System.Collections.Generic;

namespace MusicFestivalManagement
{
    // define view actions for the controller, following lab7
    internal interface IFestivalForm
    {
        string FilterRole { get; }
        void SetOptions(List<string> genres, List<string> categories);
        void DisplayPeople(List<Person> people);
        void DisplayPerson(Person person);
        void ResetEditor();
        bool ConfirmDelete(Person person);
        void ShowMessage(string message);
        void ShowError(string message);
    }
}
