using CommunityToolkit.Maui.Views;
using netflix2.Data;
using netflix2.Models;
using System.ComponentModel;
using System.Runtime.CompilerServices;
namespace netflix2;

public class MovieViewModel : INotifyPropertyChanged
{
    Movie m = new();
    public event PropertyChangedEventHandler? PropertyChanged;

    void OnPropertyChanged([CallerMemberName] string name = null!)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
    
    public string Title {
        get => m.Title;
        set
        {
            m.Title = value;
        } 
    }

    public string ImagePath
    {
        get => m.ImagePath;
        set
        {
            m.ImagePath = value;
        }
    }

    public string Description {
        get => m.Description;
        set
        {
            m.Description = value;
        } 
    }

    public double Rating {
        get => m.Rating;
        set
        {
            m.Rating = value;
            OnPropertyChanged();
        } 
    }

    public bool IsPremiere {
        get => m.IsPremiere;
        set
        {
            m.IsPremiere = value;
            OnPropertyChanged();
        } 
    }

    public DateTime PremiereDate
    {
        get => m.PremiereDate;
        set
        {
            m.PremiereDate = value;
            OnPropertyChanged();
        } 
    }

    public int GenreID {
        get => m.GenreID; 
        set
        {
            m.GenreID = value;
            OnPropertyChanged();
        }
    }

    public Movie Result => m;

    public DateTime TodaysDate => DateTime.Now.Date;
}

public partial class AddMoviePopup : Popup
{
    private Database db;
    bool genreSet = false;
    private MovieViewModel newMovie = new();
    public AddMoviePopup(Database database)
    {
        InitializeComponent();
        db = database;

        Opened += async (sender, e) =>
        {
            await SetPicker();
        };

        RatingSlider.Value = 0;
        SliderText.Text = "Rating: 0";

        BindingContext = newMovie;
    }

    protected async Task SetPicker()
    {
        await db.Init();

        List<Genre> gernes = await db.GetTableData<Genre>();

        gernrePicker.ItemsSource = gernes;
        gernrePicker.ItemDisplayBinding = new Binding("Name");
    }

    private void RoundValue(object sender, ValueChangedEventArgs e)
    {
        double rounded = Math.Round(e.NewValue * 2) / 2;

        if (rounded != RatingSlider.Value)
            RatingSlider.Value = rounded;

        SliderText.Text = $"Rating: {rounded}";
        newMovie.Rating = rounded;
    }

    private void SetGenreID(object sender, EventArgs e)
    {
        Genre? genre = gernrePicker.SelectedItem as Genre;

        if (genre != null)
        {
            newMovie.GenreID = genre.ID;
            genreSet = true;
        }
    }

    private async void AddMovie(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(newMovie.Title))
        {
            await Shell.Current.DisplayAlert("Błąd", "Podaj tytuł filmu", "OK");
            return;
        }

        if (string.IsNullOrWhiteSpace(newMovie.ImagePath))
        {
            await Shell.Current.DisplayAlert("Błąd", "Podaj path do zdjecia filmu", "OK");
            return;
        }

        if (string.IsNullOrWhiteSpace(newMovie.Description))
        {
            await Shell.Current.DisplayAlert("Błąd", "Podaj opis filmu", "OK");
            return;
        }

        if (!genreSet)
        {
            await Shell.Current.DisplayAlert("Błąd", "Podaj gatunek filmu", "OK");
            return;
        }

        await db.Add<Movie>(newMovie.Result);

        await CloseAsync();
    }
}