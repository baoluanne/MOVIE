using System;
using System.Collections.Generic;

#nullable disable

namespace MOVIE.Models
{
    public partial class ActorMovie
    {
        public string Idactor { get; set; }
        public string Idmovie { get; set; }

        public virtual Actor IdactorNavigation { get; set; }
        public virtual Movie IdmovieNavigation { get; set; }
    }
}
