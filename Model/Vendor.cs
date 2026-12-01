using MusicFestivalManagement;
using System.Collections.Generic;

namespace MusicLibraryManagement.Model
{
    // store vendor details
    internal class Vendor : Person
    {
        private string vendorName;
        private List<string> categories = new List<string>();

        // return the vendor role
        public override string Role
        {
            get { return "Vendor"; }
        }

        // check and store the stall name
        public string VendorName
        {
            get { return vendorName; }
            set { vendorName = RequireText(value, "Vendor name", 150); }
        }

        // return a copy of the categories
        public List<string> Categories
        {
            get { return new List<string>(categories); }
        }

        // constructor
        public Vendor(int personID, string name, string phoneNumber, string email,
                      string vendorName, List<string> categories)
            : base(personID, name, phoneNumber, email)
        {
            VendorName = vendorName;
            SetCategories(categories);
        }

        // check and copy the selected categories
        public void SetCategories(List<string> selectedCategories)
        {
            categories = CopySelections(selectedCategories, "category");
        }
    }
}
