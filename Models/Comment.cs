using System;
using System.Collections.Generic;

#nullable disable

namespace MOVIE.Models
{
    public partial class Comment
    {
        public string IdComment { get; set; }
        public string Username { get; set; }
        public string Idmovie { get; set; }
        public DateTime? DateComment { get; set; }
        public string Comment1 { get; set; }

        public virtual Movie IdmovieNavigation { get; set; }
        public virtual Account UsernameNavigation { get; set; }
    }
}
