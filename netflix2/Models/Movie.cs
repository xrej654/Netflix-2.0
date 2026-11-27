using System;
using System.Collections.Generic;
using System.Text;
using SQLite;

namespace netflix2.Models
{
    public class Movie
    {
        [PrimaryKey, AutoIncrement]
        public int ID { get; set; }

        public string Title { get; set; } = string.Empty;
        public string ImagePath { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public double Rating { get; set; } = 0.0;
        public bool IsPremiere { get; set; } = false;

        public DateTime PremiereDate { get; set; } = DateTime.Now.Date;

        [Indexed]
        public int GenreID { get; set; }
    }
}
