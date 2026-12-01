using MusicFestivalManagement;
using MusicLibraryManagement.Model;
using System;
using System.Collections.Generic;

namespace MusicLibraryManagement
{
    // check business rules before using the repository
    internal class FestivalManager
    {
        private IFestivalRepository repository;
        private readonly string[] genres = { "Pop", "Rock", "Jazz", "EDM", "Hip Hop", "Classical" };
        private readonly string[] categories = { "Food", "Drinks", "Clothing", "Accessories", "Souvenirs", "Music" };

        // constructor
        public FestivalManager(IFestivalRepository repository)
        {
            if (repository == null)
            {
                throw new ArgumentException("Repository is required.");
            }
            this.repository = repository;
        }

        // get a copy of the genre options
        public List<string> GetGenres()
        {
            return new List<string>(genres);
        }

        // get a copy of the category options
        public List<string> GetCategories()
        {
            return new List<string>(categories);
        }

        // check the input and save the person
        public string SavePerson(FestivalInput input)
        {
            if (input == null)
            {
                throw new ArgumentException("Record input is required.");
            }
            ValidateRole(input.Role);
            Person person;
            if (input.Role == "Performer")
            {
                List<string> selected = ValidateSelections(input.Selections, GetGenres());
                person = new Performer(input.PersonID, input.Name, input.PhoneNumber,
                                       input.Email, input.Amount, selected);
            }
            else if (input.Role == "Crew")
            {
                ValidateEmployment(input.EmploymentType, input.WeeklyHours);
                person = new Crew(input.PersonID, input.Name, input.PhoneNumber, input.Email,
                                  input.Amount, input.EmploymentType, input.WeeklyHours);
            }
            else
            {
                List<string> selected = ValidateSelections(input.Selections, GetCategories());
                person = new Vendor(input.PersonID, input.Name, input.PhoneNumber,
                                    input.Email, input.VendorName, selected);
            }

            // check for duplicate emails, excluding the person being edited
            if (repository.EmailExists(person.Email, person.PersonID))
            {
                throw new ArgumentException("Email already exists. Use a different email.");
            }
            if (person.PersonID == 0)
            {
                int personID = repository.Add(person);
                return "Saved successfully. PersonID: " + personID;
            }

            Person existing = GetPersonByID(person.PersonID);
            if (existing.Role != person.Role)
            {
                throw new ArgumentException("Editing cannot change the person's role.");
            }
            if (!repository.Update(person))
            {
                throw new ArgumentException("PersonID was not found. No changes were saved.");
            }
            return "Updated successfully. PersonID: " + person.PersonID;
        }

        // get all people
        public List<Person> GetAllPeople()
        {
            return repository.GetAll();
        }

        // check the role and get matching people
        public List<Person> GetPeopleByRole(string role)
        {
            ValidateRole(role);
            return repository.GetByRole(role);
        }

        // find a person or show a clear error
        public Person GetPersonByID(int personID)
        {
            if (personID <= 0)
            {
                throw new ArgumentException("PersonID must be a positive integer.");
            }
            Person person = repository.FindByID(personID);
            if (person == null)
            {
                throw new ArgumentException("PersonID was not found.");
            }
            return person;
        }

        // delete the person only after confirmation
        public string DeletePerson(int personID, bool confirmed)
        {
            if (!confirmed)
            {
                return "Deletion cancelled. No records were changed.";
            }
            GetPersonByID(personID);
            if (!repository.Delete(personID))
            {
                throw new ArgumentException("PersonID was not found. No records were deleted.");
            }
            return "Deleted successfully. PersonID: " + personID;
        }

        // check the role is valid
        private void ValidateRole(string role)
        {
            if (role != "Performer" && role != "Crew" && role != "Vendor")
            {
                throw new ArgumentException("Choose Performer, Crew or Vendor.");
            }
        }

        // check weekly hours match the employment type
        private void ValidateEmployment(string employmentType, int weeklyHours)
        {
            if (employmentType == "FullTime" && weeklyHours >= 25 && weeklyHours <= 40)
            {
                return;
            }
            if (employmentType == "PartTime" && weeklyHours >= 1 && weeklyHours <= 24)
            {
                return;
            }
            throw new ArgumentException("Use FullTime with 25-40 hours or PartTime with 1-24 hours.");
        }

        // check selected options and reject duplicates
        private List<string> ValidateSelections(List<string> selected, List<string> available)
        {
            if (selected == null || selected.Count == 0)
            {
                throw new ArgumentException("Select at least one option.");
            }
            List<string> result = new List<string>();
            for (int i = 0; i < selected.Count; i++)
            {
                string match = null;
                for (int j = 0; j < available.Count; j++)
                {
                    if (selected[i] != null && string.Equals(selected[i].Trim(), available[j],
                                                            StringComparison.OrdinalIgnoreCase))
                    {
                        match = available[j];
                        break;
                    }
                }
                if (match == null || result.Contains(match))
                {
                    throw new ArgumentException("Select valid options without duplicates.");
                }
                result.Add(match);
            }
            return result;
        }
    }
}
