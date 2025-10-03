using System;
using System.Collections.Generic;

#nullable disable

namespace MOVIE.Models
{
    public partial class Director
    {
        public Director()
        {
            DirectorMovies = new HashSet<DirectorMovie>();
        }

        public string Iddirec { get; set; }
        public string InfoDirec { get; set; }
        public string NameDirec { get; set; }
        public string PicDirec { get; set; }

        public virtual ICollection<DirectorMovie> DirectorMovies { get; set; }
    }
}
