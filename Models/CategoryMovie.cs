using System;
using System.Collections.Generic;

#nullable disable

namespace MOVIE.Models
{
    public partial class CategoryMovie
    {
        public string Idcategory { get; set; }
        public string Idmovie { get; set; }

        public virtual Category IdcategoryNavigation { get; set; }
        public virtual Movie IdmovieNavigation { get; set; }
    }
}
