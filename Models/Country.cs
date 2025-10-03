using System;
using System.Collections.Generic;

#nullable disable

namespace MOVIE.Models
{
    public partial class Country
    {
        public Country()
        {
            CountryMovies = new HashSet<CountryMovie>();
        }

        public string Idcountry { get; set; }
        public string NameCountry { get; set; }

        public virtual ICollection<CountryMovie> CountryMovies { get; set; }
    }
}
