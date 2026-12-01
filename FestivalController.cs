using MusicLibraryManagement;
using System;
using System.Collections.Generic;

namespace MusicFestivalManagement
{
    // connect menu actions to the manager
    internal class FestivalController
    {
        private FestivalUI ui;
        private FestivalManager manager;

        // constructor
        public FestivalController(FestivalUI ui, FestivalManager manager)
        {
            this.ui = ui;
            this.manager = manager;
        }

        // repeat the menu and handle errors
        public void Run()
        {
            bool running = true;
            while (running)
            {
                try
                {
                    string choice = ui.ShowMainMenu();
                    if (choice == "1")
                    {
                        AddPerson("Performer");
                    }
                    else if (choice == "2")
                    {
                        AddPerson("Crew");
                    }
                    else if (choice == "3")
                    {
                        AddPerson("Vendor");
                    }
                    else if (choice == "4")
                    {
                        ui.DisplayPeople(manager.GetAllPeople());
                    }
                    else if (choice == "5")
                    {
                        string role = ui.ReadRole();
                        ui.DisplayPeople(manager.GetPeopleByRole(role));
                    }
                    else if (choice == "6")
                    {
                        EditPerson();
                    }
                    else if (choice == "7")
                    {
                        DeletePerson();
                    }
                    else if (choice == "0")
                    {
                        ui.ShowMessage("Goodbye!");
                        running = false;
                    }
                    else
                    {
                        ui.ShowError("Invalid choice. Please try again.");
                    }
                }
                catch (OperationCanceledException)
                {
                    ui.ShowMessage("Input ended. Goodbye!");
                    running = false;
                }
                catch (ArgumentException ex)
                {
                    ui.ShowError(ex.Message + " Return to the menu to retry.");
                }
                catch (RepositoryException ex)
                {
                    ui.ShowError(ex.Message);
                }
            }
        }

        // get the options for the selected role
        private List<string> GetOptions(string role)
        {
            if (role == "Performer")
            {
                return manager.GetGenres();
            }
            if (role == "Vendor")
            {
                return manager.GetCategories();
            }
            return new List<string>();
        }

        // read and save a new person
        private void AddPerson(string role)
        {
            FestivalInput input = ui.ReadPerson(role, null, GetOptions(role));

            ui.ShowMessage(manager.SavePerson(input));
        }

        // load and edit a person
        private void EditPerson()
        {
            int personID = ui.ReadPersonID();
            Person existing = manager.GetPersonByID(personID);
            ui.DisplayPerson(existing);
            FestivalInput input = ui.ReadPerson(existing.Role, existing, GetOptions(existing.Role));
            ui.ShowMessage(manager.SavePerson(input));
        }

        // show the person and ask before deleting
        private void DeletePerson()
        {
            int personID = ui.ReadPersonID();
            Person existing = manager.GetPersonByID(personID);
            ui.DisplayPerson(existing);
            bool confirmed = ui.ConfirmDelete();
            ui.ShowMessage(manager.DeletePerson(personID, confirmed));
        }
    }
}
