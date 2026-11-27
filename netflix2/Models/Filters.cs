using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;

namespace netflix2.Models
{
    public class Filters : INotifyPropertyChanged
    {
        private double rating = 0.0;
        public double Rating {
            get => rating;
            set
            {
                rating = value;
                OnPropertyChaned(nameof(SliderRatingText));
            }
        }

        public string SliderRatingText => $"Rating: {Rating:F1}";

        public event PropertyChangedEventHandler? PropertyChanged;

        private void OnPropertyChaned([CallerMemberName] string name = null!)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
