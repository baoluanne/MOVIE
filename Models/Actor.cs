using System;
using System.Collections.Generic;

#nullable disable

namespace MOVIE.Models
{
    public partial class Actor
    {
        public Actor()
        {
            ActorMovies = new HashSet<ActorMovie>();
        }

        public string Idactor { get; set; }
        public string InfoActor { get; set; }
        public string NameActor { get; set; }
        public string PicActor { get; set; }

        public virtual ICollection<ActorMovie> ActorMovies { get; set; }
    }
}
