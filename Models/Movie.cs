using System;
using System.Collections.Generic;

#nullable disable

namespace MOVIE.Models
{
    public partial class Movie
    {
        public Movie()
        {
            ActorMovies = new HashSet<ActorMovie>();
            CategoryMovies = new HashSet<CategoryMovie>();
            Comments = new HashSet<Comment>();
            CountryMovies = new HashSet<CountryMovie>();
            DirectorMovies = new HashSet<DirectorMovie>();
        }

        public string Idmovie { get; set; }
        public string NameMovie { get; set; }
        public string PicMovie { get; set; }
        public int? Watch { get; set; }
        public double? Evalute { get; set; }
        public string InfoMovie { get; set; }
        public string Api { get; set; }
        public DateTime? DateUpload { get; set; }

        public virtual ICollection<ActorMovie> ActorMovies { get; set; }
        public virtual ICollection<CategoryMovie> CategoryMovies { get; set; }
        public virtual ICollection<Comment> Comments { get; set; }
        public virtual ICollection<CountryMovie> CountryMovies { get; set; }
        public virtual ICollection<DirectorMovie> DirectorMovies { get; set; }
    }
}
