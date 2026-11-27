using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace netflix2.Models
{
    public class Genre
    {
        [PrimaryKey, AutoIncrement]
        public int ID { get; set; }

        public string Name { get; set; } = string.Empty;
    }
}
