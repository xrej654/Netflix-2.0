using System;
using System.Collections.Generic;
using System.Text;
using SQLite;

namespace netflix2.Models
{
    internal class Downloads
    {
        [PrimaryKey, AutoIncrement]
        public int ID { get; set; }

        [Indexed]
        public int UserID { get; set; }

        [Indexed]
        public int MovieID { get; set; }
    }
}
