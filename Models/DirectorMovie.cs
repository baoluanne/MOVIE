using System;
using System.Collections.Generic;

#nullable disable

namespace MOVIE.Models
{
    public partial class DirectorMovie
    {
        public string Iddirec { get; set; }
        public string Idmovie { get; set; }

        public virtual Director IddirecNavigation { get; set; }
        public virtual Movie IdmovieNavigation { get; set; }
    }
}
