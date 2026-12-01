namespace MusicFestivalManagement
{
    // carry input from the view to the manager for checking
    internal class FestivalInput
    {
        // properties
        public int PersonID { get; set; }

        public string Role { get; set; }

        public string Name { get; set; }

        public string PhoneNumber { get; set; }

        public string Email { get; set; }

        public decimal Amount { get; set; }

        public string EmploymentType { get; set; }

        public int WeeklyHours { get; set; }

        public string VendorName { get; set; }
        public System.Collections.Generic.List<string> Selections { get; set; }
    }
}
