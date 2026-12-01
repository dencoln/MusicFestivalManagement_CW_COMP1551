using MusicLibraryManagement.Model;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace MusicFestivalManagement
{
    // read input and show results in the console
    internal class FestivalUI
    {
        // show the menu and read the choice
        public string ShowMainMenu()
        {
            Console.WriteLine("\n=== MUSIC FESTIVAL MANAGEMENT ===");
            Console.WriteLine("1. Add Performer");
            Console.WriteLine("2. Add Crew");
            Console.WriteLine("3. Add Vendor");
            Console.WriteLine("4. View All Records");
            Console.WriteLine("5. View Records by Role");
            Console.WriteLine("6. Edit Record");
            Console.WriteLine("7. Delete Record");
            Console.WriteLine("0. Exit");
            return GetInput("Enter your choice (0-7): ");
        }

        // show a message
        public void ShowMessage(string message)
        {
            Console.WriteLine(message);
        }

        // show an error message
        public void ShowError(string message)
        {
            Console.WriteLine("Error: " + message);
        }

        // read and trim input, stop if input ends
        public string GetInput(string prompt)
        {
            Console.Write(prompt);
            string input = Console.ReadLine();
            if (input == null)
            {
                throw new OperationCanceledException("Input ended.");
            }
            return input.Trim();
        }

        // read a positive person id
        public int ReadPersonID()
        {
            return ReadInteger("PersonID", 0);
        }

        // read the selected role
        public string ReadRole()
        {
            while (true)
            {
                string input = GetInput("Role (1 = Performer, 2 = Crew, 3 = Vendor): ");
                if (input == "1")
                {
                    return "Performer";
                }
                else if (input == "2")
                {
                    return "Crew";
                }
                else if (input == "3")
                {
                    return "Vendor";
                }
                ShowError("Choose 1, 2 or 3.");
            }
        }

        // read person details and keep existing values when editing
        public FestivalInput ReadPerson(string role, Person existing, List<string> options)
        {
            FestivalInput input = new FestivalInput();
            input.Role = role;
            if (existing != null)
            {
                input.PersonID = existing.PersonID;
                ShowMessage("Press Enter to keep an existing value. Role is preserved.");
            }
            input.Name = ReadText("Contact name", existing == null ? null : existing.Name);
            input.PhoneNumber = ReadText("Telephone", existing == null ? null : existing.PhoneNumber);
            input.Email = ReadText("Email", existing == null ? null : existing.Email);

            if (role == "Performer")
            {
                Performer performer = existing as Performer;
                input.Amount = ReadMoney("Fee", performer == null ? (decimal?)null : performer.Fee);
                input.Selections = ReadSelections(options, performer == null ? null : performer.Genres);
            }
            else if (role == "Crew")
            {
                Crew crew = existing as Crew;
                input.Amount = ReadMoney("Hourly rate", crew == null ? (decimal?)null : crew.HourRate);
                input.EmploymentType = ReadEmployment(crew == null ? null : crew.EmploymentType);
                input.WeeklyHours = ReadInteger("Weekly hours (FullTime 25-40, PartTime 1-24)",
                                               crew == null ? 0 : crew.WeeklyHours);
            }
            else if (role == "Vendor")
            {
                Vendor vendor = existing as Vendor;
                input.VendorName = ReadText("Vendor/stall name", vendor == null ? null : vendor.VendorName);
                input.Selections = ReadSelections(options, vendor == null ? null : vendor.Categories);
            }
            return input;
        }

        // read required text or keep the existing value
        private string ReadText(string label, string existing)
        {
            while (true)
            {
                string input = GetInput(MakePrompt(label, existing));
                if (input.Length == 0 && existing != null)
                {
                    return existing;
                }
                if (input.Length > 0)
                {
                    return input;
                }
                ShowError(label + " cannot be empty. Please try again.");
            }
        }

        // show the field name and existing value
        private string MakePrompt(string label, string existing)
        {
            if (existing != null)
            {
                return label + " [" + existing + "]: ";
            }
            return label + ": ";
        }

        // read a valid amount with up to two decimal places
        private decimal ReadMoney(string label, decimal? existing)
        {
            while (true)
            {
                string current = null;
                if (existing.HasValue)
                {
                    current = existing.Value.ToString(CultureInfo.InvariantCulture);
                }
                string input = GetInput(MakePrompt(label + " (decimal point: .)", current));
                if (input.Length == 0 && existing.HasValue)
                {
                    return existing.Value;
                }
                decimal amount;
                if (decimal.TryParse(input, NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign,
                                     CultureInfo.InvariantCulture, out amount) && amount >= 0 &&
                    amount <= 99999999.99m && decimal.Round(amount, 2) == amount)
                {
                    return amount;
                }
                ShowError("Enter 0 to 99999999.99 with at most two decimal places, for example 150.50.");
            }
        }

        // read a positive whole number
        private int ReadInteger(string label, int existing)
        {
            while (true)
            {
                string current = null;
                if (existing > 0)
                {
                    current = existing.ToString(CultureInfo.InvariantCulture);
                }
                string input = GetInput(MakePrompt(label, current));
                if (input.Length == 0 && existing > 0)
                {
                    return existing;
                }
                int number;
                if (int.TryParse(input, out number) && number > 0)
                {
                    return number;
                }
                ShowError("Enter a positive whole number.");
            }
        }

        // read the employment type
        private string ReadEmployment(string existing)
        {
            while (true)
            {
                string input = GetInput(MakePrompt("Employment (1 = FullTime, 2 = PartTime)", existing));
                if (input.Length == 0 && existing != null)
                {
                    return existing;
                }
                if (input == "1")
                {
                    return "FullTime";
                }
                if (input == "2")
                {
                    return "PartTime";
                }
                ShowError("Choose 1 or 2.");
            }
        }

        // read selected option numbers without duplicates
        private List<string> ReadSelections(List<string> options, List<string> existing)
        {
            for (int i = 0; i < options.Count; i++)
            {
                ShowMessage((i + 1) + ". " + options[i]);
            }
            string current = null;
            if (existing != null)
            {
                current = string.Join(", ", existing);
            }
            while (true)
            {
                string input = GetInput(MakePrompt("Select one or more numbers, separated by commas", current));
                if (input.Length == 0 && existing != null)
                {
                    return new List<string>(existing);
                }
                string[] parts = input.Split(',');
                List<string> selected = new List<string>();
                bool valid = true;
                for (int i = 0; i < parts.Length; i++)
                {
                    int number;
                    if (!int.TryParse(parts[i].Trim(), out number) || number < 1 || number > options.Count)
                    {
                        valid = false;
                        break;
                    }
                    string value = options[number - 1];
                    if (selected.Contains(value))
                    {
                        valid = false;
                        break;
                    }
                    selected.Add(value);
                }
                if (valid && selected.Count > 0)
                {
                    return selected;
                }
                ShowError("Choose valid numbers without duplicates, for example 1,2,3.");
            }
        }

        // ask for confirmation before deleting
        public bool ConfirmDelete()
        {

            return string.Equals(GetInput("Delete this record? Type Y to confirm: "), "Y",
                                 StringComparison.OrdinalIgnoreCase);
        }

        // show all people or an empty result
        public void DisplayPeople(List<Person> people)
        {
            if (people.Count == 0)
            {
                ShowMessage("No records found.");
                return;
            }
            ShowMessage("Total records: " + people.Count);
            for (int i = 0; i < people.Count; i++)
            {
                DisplayPerson(people[i]);
            }
        }

        // show contact details and details for each role
        public void DisplayPerson(Person person)
        {

            ShowMessage("\nPersonID: " + person.PersonID + " | Role: " + person.Role);
            ShowMessage("Name: " + person.Name + " | Telephone: " + person.PhoneNumber + " | Email: " + person.Email);
            if (person is Performer)
            {
                Performer performer = (Performer)person;
                ShowMessage("Fee: " + performer.Fee.ToString("F2", CultureInfo.InvariantCulture) +
                            " | Genres: " + string.Join(", ", performer.Genres));
            }
            else if (person is Crew)
            {
                Crew crew = (Crew)person;
                ShowMessage("Hourly rate: " + crew.HourRate.ToString("F2", CultureInfo.InvariantCulture) +
                            " | Employment: " + crew.EmploymentType + " | Weekly hours: " + crew.WeeklyHours);
            }
            else if (person is Vendor)
            {
                Vendor vendor = (Vendor)person;
                ShowMessage("Vendor name: " + vendor.VendorName + " | Categories: " + string.Join(", ", vendor.Categories));
            }
        }
    }
}
