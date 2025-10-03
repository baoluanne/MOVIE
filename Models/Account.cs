using System;
using System.Collections.Generic;

#nullable disable

namespace MOVIE.Models
{
    public partial class Account
    {
        public Account()
        {
            Comments = new HashSet<Comment>();
        }

        public string Username { get; set; }
        public string Password { get; set; }
        public string AccountName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public string Role { get; set; }
        public string Avartar { get; set; }

        public virtual ICollection<Comment> Comments { get; set; }
    }
}
