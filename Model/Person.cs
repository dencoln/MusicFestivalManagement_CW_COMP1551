using System;
using System.Collections.Generic;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace MusicFestivalManagement
{
    // store common details for all roles
    internal abstract class Person
    {
        // field
        private string name;
        private string phoneNumber;
        private string email;


        // properties
        public int PersonID { get; internal set; }
        // check and store the name
        public string Name 
        { 
            get { return name; } 
            set
            {

                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Name cannot be empty");
                }

                name = RequireText(value, "Name", 150);
            }
        }
        // check and store the phone number
        public string PhoneNumber
        {
            get { return phoneNumber; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Phone number cannot be empty.");
                }

                string cleanedNumber = value.Trim();
                int firstIndex = 0;

                // check if there is a "+" at the beginning
                if (cleanedNumber[0] == '+')
                {
                    firstIndex = 1;
                }

                // check there are any digits
                if (firstIndex == cleanedNumber.Length)
                {
                    throw new ArgumentException("Phone number must contain digits.");
                }

                // check there is any character, except +
                for (int i = firstIndex; i < cleanedNumber.Length; i++)
                {
                    if (cleanedNumber[i] < '0' || cleanedNumber[i] > '9')
                    {
                        throw new ArgumentException(
                            "Use digits with an optional '+'.");
                    }
                }

                phoneNumber = RequireText(cleanedNumber, "Phone number", 30);
            }
        }
        // check the email and store it in lowercase
        public string Email
        {
            get { return email; }
            set
            {

                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Email cannot be empty");
                }


                string cleanedEmail = RequireText(value, "Email", 254).ToLowerInvariant();
                MailAddress address;
                try
                {
                    address = new MailAddress(cleanedEmail);
                }
                catch (FormatException)
                {
                    throw new ArgumentException("Enter a valid email address.");
                }
                if (address.Address != cleanedEmail || cleanedEmail.IndexOf(' ') >= 0)
                {
                    throw new ArgumentException("Enter a valid email address without a display name.");
                }
                email = cleanedEmail;
            }
        }

        // return the role of each person
        public abstract string Role { get; }


        // constructor
        public Person(int personID, string name,
                      string phonenumber, string email)
        {
            if (personID < 0)
            {
                throw new ArgumentException("PersonID cannot be negative.");
            }
            PersonID = personID;
            Name = name;
            PhoneNumber = phonenumber;
            Email = email;
        }
        // check required text and its length, then remove extra spaces
        protected static string RequireText(string value, string label, int maximumLength)
        {
            if (string.IsNullOrWhiteSpace(value) || value.Trim().Length > maximumLength)
            {
                throw new ArgumentException(label + " is required (maximum " + maximumLength + " characters).");
            }
            return value.Trim();
        }

        // check the amount is in range and has up to two decimal places
        protected static void ValidateMoney(decimal value)
        {
            if (value < 0 || value > 99999999.99m || decimal.Round(value, 2) != value)
            {
                throw new ArgumentException("Amount must be 0 to 99999999.99 with at most two decimal places.");
            }
        }

        // check selections and copy them without blanks or duplicates
        protected static System.Collections.Generic.List<string> CopySelections(
            System.Collections.Generic.List<string> values, string label)
        {
            if (values == null || values.Count == 0)
            {
                throw new ArgumentException("Select at least one " + label + ".");
            }
            System.Collections.Generic.List<string> result = new System.Collections.Generic.List<string>();
            for (int i = 0; i < values.Count; i++)
            {
                string value = RequireText(values[i], label, 50);
                for (int j = 0; j < result.Count; j++)
                {
                    if (string.Equals(value, result[j], StringComparison.OrdinalIgnoreCase))
                    {
                        throw new ArgumentException("Duplicate " + label + " selections are not allowed.");
                    }
                }
                result.Add(value);
            }
            return result;
        }
    }
}