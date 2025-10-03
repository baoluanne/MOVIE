using System;
using System.Collections.Generic;

#nullable disable

namespace MOVIE.Models
{
    public partial class CountryMovie
    {
        public string Idcountry { get; set; }
        public string Idmovie { get; set; }

        public virtual Country IdcountryNavigation { get; set; }
        public virtual Movie IdmovieNavigation { get; set; }
    }
}
