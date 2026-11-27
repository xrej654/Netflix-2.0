using System;
using System.Collections.Generic;
using System.Text;
using SQLite;

namespace netflix2.Models
{
    public class User
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [Unique]
        public string Login { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;

        public string Number { get; set; } = string.Empty;

        public DateTime BirthDate { get; set; }
        public bool IsAdmin { get; set; } = false;
    }
}
