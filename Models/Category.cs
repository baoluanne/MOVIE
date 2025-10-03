using System;
using System.Collections.Generic;

#nullable disable

namespace MOVIE.Models
{
    public partial class Category
    {
        public Category()
        {
            CategoryMovies = new HashSet<CategoryMovie>();
        }

        public string Idcategory { get; set; }
        public string NameCategory { get; set; }
        public string PicCategory { get; set; }

        public virtual ICollection<CategoryMovie> CategoryMovies { get; set; }
    }
}
