using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MusicFestivalManagement
{
    // store performer details
    internal class Performer : Person
    {
        // field
        private decimal fee;
        private List<string> genres = new List<string>();

        // properties


        public override string Role
        {
            get { return "Performer"; }
        }

        public decimal Fee
        {
            get { return fee; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("Fee cannot be negative.");
                }

                ValidateMoney(value);
                fee = value;
            }
        }

        public List<string> Genres
        {
            get { return new List<string>(genres); }
        }

        // helper check and copy the selected genres
        public void SetGenres(List<string> selectedGenres)
        {
            if (selectedGenres == null || selectedGenres.Count == 0)
            {
                throw new ArgumentException("Select at least one genre.");
            }

            genres = CopySelections(selectedGenres, "genre");
        }

        // constructor
        public Performer(int personID, string name,
                         string phoneNumber, string email, decimal fee, List<string> genres)
            : base(personID, name, phoneNumber, email)
        {
            Fee = fee;
            SetGenres(genres);
        }


        
    }
}