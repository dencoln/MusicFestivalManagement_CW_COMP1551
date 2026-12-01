using MusicLibraryManagement.Model;
using MusicLibraryManagement;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace MusicFestivalManagement
{
    // read form input and show results
    internal partial class FestivalForm : Form, IFestivalForm
    {
        private List<string> genres = new List<string>();
        private List<string> categories = new List<string>();
        private FestivalFormController controller;
        private int currentPersonID;
        private bool loadingGrid;


        public FestivalForm()
        {
            InitializeComponent();
            ResetEditor();
        }

        // connect the controller and keep the designer constructor
        public FestivalForm(FestivalManager manager) : this()
        {
            controller = new FestivalFormController(this, manager);
        }

        private void FestivalForm_Shown(object sender, EventArgs e)
        {
            controller.RefreshRecords();
        }

        public string FilterRole
        {
            get { return Convert.ToString(filterComboBox.SelectedItem); }
        }

        public int LookupPersonID
        {
            get { return decimal.ToInt32(lookupIDInput.Value); }
        }

        // get the id of the person loaded in the editor
        public int CurrentPersonID
        {
            get { return currentPersonID; }
        }

        public void SetOptions(List<string> availableGenres, List<string> availableCategories)
        {
            genres = new List<string>(availableGenres);
            categories = new List<string>(availableCategories);
            UpdateRoleFields();
        }

        public FestivalInput ReadInput()
        {
            FestivalInput input = new FestivalInput();
            input.PersonID = currentPersonID;
            input.Role = Convert.ToString(roleComboBox.SelectedItem);
            input.Name = nameTextBox.Text.Trim();
            input.PhoneNumber = telephoneTextBox.Text.Trim();
            input.Email = emailTextBox.Text.Trim();
            input.Amount = amountInput.Value;
            input.EmploymentType = Convert.ToString(employmentComboBox.SelectedItem);
            input.WeeklyHours = decimal.ToInt32(hoursInput.Value);
            input.VendorName = vendorTextBox.Text.Trim();
            input.Selections = new List<string>();
            for (int i = 0; i < selectionsList.CheckedItems.Count; i++)
            {
                input.Selections.Add(Convert.ToString(selectionsList.CheckedItems[i]));
            }
            return input;
        }

        // show rows without triggering selection changes while loading
        public void DisplayPeople(List<Person> people)
        {
            loadingGrid = true;
            try
            {
                peopleGrid.Rows.Clear();
                for (int i = 0; i < people.Count; i++)
                {
                    Person person = people[i];
                    int index = peopleGrid.Rows.Add(person.PersonID, person.Role, person.Name,
                                                    person.PhoneNumber, person.Email, GetDetails(person));
                    peopleGrid.Rows[index].Tag = person;
                }
                peopleGrid.ClearSelection();
                peopleGrid.CurrentCell = null;
                if (peopleGrid.Rows.Count > 0)
                {
                    peopleGrid.FirstDisplayedScrollingRowIndex = 0;
                }
                countLabel.Text = people.Count + " record(s)";
            }
            finally
            {
                loadingGrid = false;
            }
        }

        private string GetDetails(Person person)
        {
            if (person is Performer)
            {
                Performer performer = (Performer)person;
                return "Fee: " + performer.Fee.ToString("F2", CultureInfo.InvariantCulture) +
                       " | " + string.Join(", ", performer.Genres);
            }
            else if (person is Crew)
            {
                Crew crew = (Crew)person;
                return "Rate: " + crew.HourRate.ToString("F2", CultureInfo.InvariantCulture) +
                       " | " + crew.EmploymentType + " | " + crew.WeeklyHours + " hours";
            }
            Vendor vendor = (Vendor)person;
            return vendor.VendorName + " | " + string.Join(", ", vendor.Categories);
        }

        public void DisplayPerson(Person person)
        {
            currentPersonID = person.PersonID;
            editorTitle.Text = "EDIT PERSON #" + person.PersonID;
            roleComboBox.SelectedItem = person.Role;
            roleComboBox.Enabled = false;
            UpdateRoleFields();
            nameTextBox.Text = person.Name;
            telephoneTextBox.Text = person.PhoneNumber;
            emailTextBox.Text = person.Email;
            lookupIDInput.Value = person.PersonID;
            deleteButton.Enabled = true;
            saveButton.Text = "Save changes";
            if (person is Performer)
            {
                Performer performer = (Performer)person;
                amountInput.Value = performer.Fee;
                SetCheckedValues(performer.Genres);
            }
            else if (person is Crew)
            {
                Crew crew = (Crew)person;
                amountInput.Value = crew.HourRate;
                employmentComboBox.SelectedItem = crew.EmploymentType;
                hoursInput.Value = crew.WeeklyHours;
            }
            else if (person is Vendor)
            {
                Vendor vendor = (Vendor)person;
                vendorTextBox.Text = vendor.VendorName;
                SetCheckedValues(vendor.Categories);
            }
        }

        private void SetCheckedValues(List<string> values)
        {
            for (int i = 0; i < selectionsList.Items.Count; i++)
            {
                selectionsList.SetItemChecked(i, values.Contains(Convert.ToString(selectionsList.Items[i])));
            }
        }

        public void ResetEditor()
        {
            currentPersonID = 0;
            editorTitle.Text = "NEW RECORD";
            roleComboBox.Enabled = true;
            if (roleComboBox.SelectedIndex < 0)
            {
                roleComboBox.SelectedIndex = 0;
            }
            nameTextBox.Clear();
            telephoneTextBox.Clear();
            emailTextBox.Clear();
            vendorTextBox.Clear();
            amountInput.Value = 0;
            hoursInput.Value = 0;
            employmentComboBox.SelectedIndex = 0;
            deleteButton.Enabled = false;
            saveButton.Text = "Add record";
            UpdateRoleFields();
        }

        // enable the fields needed for the selected role
        private void UpdateRoleFields()
        {
            string role = Convert.ToString(roleComboBox.SelectedItem);
            amountLabel.Text = role == "Crew" ? "Hourly rate" : "Fee";
            amountInput.Enabled = role != "Vendor";
            employmentComboBox.Enabled = role == "Crew";
            hoursInput.Enabled = role == "Crew";
            vendorTextBox.Enabled = role == "Vendor";
            selectionsList.Enabled = role != "Crew";
            selectionsLabel.Text = role == "Vendor" ? "Product categories" : "Genres";
            selectionsList.Items.Clear();
            List<string> options = genres;
            if (role == "Vendor")
            {
                options = categories;
            }
            if (role != "Crew")
            {
                for (int i = 0; i < options.Count; i++)
                {
                    selectionsList.Items.Add(options[i]);
                }
            }
        }

        public bool ConfirmDelete(Person person)
        {
            DialogResult result = MessageBox.Show(this,
                "Delete PersonID " + person.PersonID + "?\n" + person.Name + " (" + person.Role + ")",
                "Confirm deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);
            return result == DialogResult.Yes;
        }

        public void ShowMessage(string message)
        {
            statusLabel.ForeColor = Color.FromArgb(30, 91, 67);
            statusLabel.Text = message;
        }

        public void ShowError(string message)
        {
            statusLabel.ForeColor = Color.FromArgb(166, 38, 38);
            statusLabel.Text = "Error: " + message;
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            controller.RefreshRecords();
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            int personID = LookupPersonID;
            controller.LoadPerson(personID);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            FestivalInput input = ReadInput();
            controller.SavePerson(input);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int personID = CurrentPersonID;
            controller.DeletePerson(personID);
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            peopleGrid.ClearSelection();
            ResetEditor();
            ShowMessage("New record. Choose a role, complete the fields and click Add record.");
            nameTextBox.Focus();
        }

        private void RoleComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateRoleFields();
        }

        private void PeopleGrid_SelectionChanged(object sender, EventArgs e)
        {
            if (!loadingGrid && peopleGrid.SelectedRows.Count == 1)
            {
                Person person = peopleGrid.SelectedRows[0].Tag as Person;
                if (person != null)
                {
                    DisplayPerson(person);
                    ShowMessage("Editing PersonID " + person.PersonID + ". Click New to add a different person.");
                }
            }
        }
    }
}
