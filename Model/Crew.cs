using MusicFestivalManagement;
using System;

namespace MusicLibraryManagement.Model
{
    internal class Crew : Person
    {
        // field
        private decimal hourRate;

        public override string Role
        {
            get { return "Crew"; }
        }

        // properties
        public decimal HourRate
        {
            get { return hourRate; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("Hourly rate cannot be negative.");
                }
                ValidateMoney(value);
                hourRate = value;
            }
        }

        public string EmploymentType { get; private set; }

        public int WeeklyHours { get; private set; }

        // constructor
        public Crew(int personID, string name, string phoneNumber, string email,
                    decimal hourRate, string employmentType, int weeklyHours)
            : base(personID, name, phoneNumber, email)
        {
            HourRate = hourRate;
            SetEmployment(employmentType, weeklyHours);
        }

        // check employment type and weekly hours 
        public void SetEmployment(string employmentType, int weeklyHours)
        {
            if (employmentType == "FullTime")
            {
                if (weeklyHours < 25 || weeklyHours > 40)
                {
                    throw new ArgumentException("FullTime weekly hours must be 25 to 40.");
                }
            }
            else if (employmentType == "PartTime")
            {
                if (weeklyHours < 1 || weeklyHours > 24)
                {
                    throw new ArgumentException("PartTime weekly hours must be 1 to 24.");
                }
            }
            else
            {
                throw new ArgumentException("Employment type must be FullTime or PartTime.");
            }

            EmploymentType = employmentType;
            WeeklyHours = weeklyHours;
        }
    }
}
