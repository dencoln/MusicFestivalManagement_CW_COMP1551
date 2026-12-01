using MusicLibraryManagement;
using System;
using System.Collections.Generic;

namespace MusicFestivalManagement
{
    internal class FestivalFormController
    {
        private IFestivalForm view;
        private FestivalManager manager;

        // connect the view and manager as in lab7
        public FestivalFormController(IFestivalForm view, FestivalManager manager)
        {
            this.view = view;
            this.manager = manager;
            view.SetOptions(manager.GetGenres(), manager.GetCategories());
        }

        public void RefreshRecords()
        {
            RefreshRecords(true);
        }

        // refresh records and report loading errors separately
        private void RefreshRecords(bool showCount)
        {
            try
            {
                List<Person> people;
                if (view.FilterRole == "All")
                {
                    people = manager.GetAllPeople();
                }
                else
                {
                    people = manager.GetPeopleByRole(view.FilterRole);
                }
                view.DisplayPeople(people);
                if (showCount)
                {
                    view.ShowMessage("Loaded " + people.Count + " record(s).");
                }
            }
            catch (RepositoryException ex)
            {
                view.DisplayPeople(new List<Person>());
                view.ShowError("Could not refresh records. " + ex.Message);
            }
            catch (ArgumentException ex)
            {
                view.ShowError(ex.Message);
            }
        }

        public void LoadPerson(int personID)
        {
            try
            {
                Person person = manager.GetPersonByID(personID);
                view.DisplayPerson(person);
                view.ShowMessage("Editing PersonID " + person.PersonID + ". Role is preserved.");
            }
            catch (ArgumentException ex)
            {
                view.ShowError(ex.Message);
            }
            catch (RepositoryException ex)
            {
                view.ShowError(ex.Message);
            }
        }

        public void SavePerson(FestivalInput input)
        {
            try
            {
                string result = manager.SavePerson(input);
                view.ResetEditor();
                view.ShowMessage(result);
                RefreshRecords(false);
            }
            catch (ArgumentException ex)
            {
                view.ShowError(ex.Message);
            }
            catch (RepositoryException ex)
            {
                view.ShowError(ex.Message);
            }
        }

        public void DeletePerson(int personID)
        {
            try
            {
                // reload the person before asking for delete confirmation
                Person person = manager.GetPersonByID(personID);
                bool confirmed = view.ConfirmDelete(person);
                string result = manager.DeletePerson(person.PersonID, confirmed);
                if (confirmed)
                {
                    view.ResetEditor();
                }
                view.ShowMessage(result);
                RefreshRecords(false);
            }
            catch (ArgumentException ex)
            {
                view.ShowError(ex.Message);
            }
            catch (RepositoryException ex)
            {
                view.ShowError(ex.Message);
            }
        }
    }
}
