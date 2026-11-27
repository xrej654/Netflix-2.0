using CommunityToolkit.Maui.Extensions;
using CommunityToolkit.Maui.Views;
using netflix2.Data;
using netflix2.Models;
using SQLite;

namespace netflix2;

public partial class MenuPage : ContentPage
{
    private readonly Database db;
    private readonly UserSession userSession;
    Filters filters = new();
    private User user;

    public MenuPage(Database database, UserSession _user)
	{
		InitializeComponent();

        db = database;
        userSession = _user;
	}

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await db.Init();

        List<User> users = await db.GetTableData<User>();

        user = users.FirstOrDefault(user =>
            user.Id == userSession.UserID) ?? new User();

        BindingContext = user;

        List<Genre> genres = await db.GetTableData<Genre>();

        genreStackLayout.Children.Clear();

        foreach (Genre genre in genres)
        {
            Button btn = new() { Text = genre.Name + " films", TextColor = Colors.White, BackgroundColor = Colors.Transparent};

            btn.Clicked += async (sender, e) =>
            {
                await GetFilms(genre.Name);
            };

            genreStackLayout.Children.Add(btn);
        }

        foreach (Genre genre in genres)
        {
            Button btn = new() { Text = genre.Name + " films", TextColor = Colors.White, BackgroundColor = Colors.Transparent};

            btn.Clicked += async (sender, e) =>
            {
                await GetFilms(genre.Name);
            };

            genreStackLayout.Children.Add(btn);
        }

        await GetFilms();
    }

    private async void ShowPopupAddMovie(object sender, EventArgs e)
    {
        await this.ShowPopupAsync(new AddMoviePopup(db));

        await GetFilms();
    }

    private void showFilms(List<Movie> movies)
    {
#if WINDOWS
        for (int i = 0; i < (movies.Count + 2) / 3; i++)
#else
        for (int i = 0; i < (movies.Count + 1) / 2; i++)
#endif
        {
            List<Movie> actualRenderingMovies;
            Grid grid;
#if WINDOWS
            actualRenderingMovies = movies.Skip(3 * i).Take(3).ToList();
            grid = new()
            {
                ColumnDefinitions =
                    {
                        new ColumnDefinition(GridLength.Star),
                        new ColumnDefinition(GridLength.Star),
                        new ColumnDefinition(GridLength.Star)
                    },
                ColumnSpacing = 10,
                Padding = 10
            };
#else
            actualRenderingMovies = movies.Skip(2 * i).Take(2).ToList();
            grid = new()
            {
                ColumnDefinitions =
                    {
                        new ColumnDefinition(GridLength.Star),
                        new ColumnDefinition(GridLength.Star),
                    },
                ColumnSpacing = 10,
                Padding = 10
            };
#endif
            for (int j = 0; j < actualRenderingMovies.Count; j++)
            {
                Movie m = actualRenderingMovies[j];

                VerticalStackLayout verticalStackLayout = new()
                {
                    Padding = 5,
                    Spacing = 5
                };

                Grid imgGrid = new()
                {
                    RowDefinitions =
                    {
                        new RowDefinition(GridLength.Star)
                    },
                    ColumnDefinitions =
                    {
                        new ColumnDefinition(GridLength.Star)
                    },
                    RowSpacing = 5
                };

                //event odpowiedzialnyza dynamizcne zmienianie wielkosci imgGrid
                grid.SizeChanged += (sender, e) =>
                {
                    double width = (grid.Width + grid.Padding.HorizontalThickness - grid.ColumnSpacing * (grid.ColumnDefinitions.Count - 1)) / grid.ColumnDefinitions.Count;

                    double imgHeight = width * 2 / 3; 

                    foreach (var child in grid.Children)
                    {
                        if (child is VerticalStackLayout layout &&
                            layout.Children.FirstOrDefault() is Grid imageGrid) 
                        {
                            imageGrid.HeightRequest = imgHeight;
                        }

                    }
                };

                Image img = new()
                {
                    Source = ImageSource.FromFile(
                        $"Resources/Images/{m.ImagePath}"),
                    Aspect = Aspect.AspectFill
                };

                imgGrid.Add(img, 0, 0);
                verticalStackLayout.Children.Add(imgGrid);

                Grid titleGrid = new()
                {
                    ColumnDefinitions =
                        {
                            new ColumnDefinition(GridLength.Star),
                            new ColumnDefinition(GridLength.Auto)
                        }
                };

                Label lbl = new()
                {
                    Text = m.Title,
                    TextColor = Colors.White,
                    LineBreakMode = LineBreakMode.TailTruncation
                };

                Label lbl2 = new()
                {
                    Text = $"{m.Rating}/5",
                    TextColor = Colors.White
                };

                titleGrid.Add(lbl, 0, 0);
                titleGrid.Add(lbl2, 1, 0);

                verticalStackLayout.Children.Add(titleGrid);

                ScrollView scrollView = new()
                {
                    HeightRequest = 70,
                    Orientation = ScrollOrientation.Vertical,
                    Content = new Label()
                    {
                        Text = m.Description,
                        TextColor = Colors.White
                    }
                };

                verticalStackLayout.Children.Add(scrollView);

                Grid btnGrid = new()
                {
                    ColumnDefinitions =
                    {
                        new ColumnDefinition(GridLength.Star),
                        new ColumnDefinition(GridLength.Star)
                    },
                    ColumnSpacing = 5
                };
         
                Button btn = new()
                {
                    Text = "Obejrzyj",
                    TextColor = Colors.White,
                    BackgroundColor = Colors.Red,
                    BorderColor = Colors.Black,
                    BorderWidth = 1,
                    FontAttributes = FontAttributes.Bold
                };

                Button btn2 = new()
                {
                    Text = "Pobierz",
                    TextColor = Colors.White,
                    BackgroundColor = Colors.Black,
                    BorderColor = Colors.White,
                    BorderWidth = 1,
                    FontAttributes = FontAttributes.Bold
                };

                btn.Clicked += async (sender, e) =>
                {
                    await DisplayAlertAsync("Informacja", $"Wlaczenie filmu: {m.Title}", "OK");
                };

                btn2.Clicked += async (sender, e) =>
                {
                    Downloads newDownload = new()
                    {
                        UserID = userSession.UserID ?? throw(new Exception("Blad z userSession")),
                        MovieID = m.ID
                    };

                    List<Downloads> downloads = await db.GetTableData<Downloads>();
                    bool canbeAdded = downloads.Any(d => d.UserID == userSession.UserID && d.MovieID == m.ID);

                    if (!canbeAdded)
                    {
                        await db.Add<Downloads>(newDownload);
                        await DisplayAlertAsync("Informacja", $"Dodano film do pobranych: {m.Title}", "OK");
                    }
                    else
                    {
                        await DisplayAlertAsync("Informacja", $"Film: {m.Title} juz jest pobrany", "OK");
                    }
                };
#if WINDOWS
                btnGrid.Add(btn, 0, 0);
                btnGrid.Add(btn2, 1, 0);

                verticalStackLayout.Children.Add(btnGrid);

#else
                verticalStackLayout.Children.Add(btn);
                verticalStackLayout.Children.Add(btn2);
#endif

                grid.Add(verticalStackLayout, j, 0);
            }

            filmStackLayout.Children.Add(grid);
        }
    }

    private async Task GetFilms()
    {
        List<Movie> movies = await db.GetTableData<Movie>();

        List<Movie> correctMovies = [];

        double rating = filters.Rating;

        foreach (Movie movie in movies)
        {
            if (movie.IsPremiere)
                continue;

            if (movie.Rating >= rating)
            {
                correctMovies.Add(movie);
            }
        }

        filmStackLayout.Children.Clear();
        
        showFilms(correctMovies);
    }
    private async Task GetFilms(string genre)
    {
        List<Movie> movies = await db.GetTableData<Movie>();
        List<Genre> genresTable = await db.GetTableData<Genre>();

        List<Movie> correctMovies = [];

        foreach (Movie movie in movies)
        {
            if (movie.IsPremiere)
                continue;

            Genre? movieGenre = genresTable.FirstOrDefault(g => g.ID == movie.GenreID);

            if (movieGenre != null && movieGenre.Name == genre && movie.Rating >= filters.Rating)
                correctMovies.Add(movie);
        }

        filmStackLayout.Children.Clear(); 
        
        showFilms(correctMovies);
    }

    private void ShowMenuNavigation_btn(object sender, EventArgs e)
    {
		navigationMenu.IsVisible = true;
		navigationMenuClosingBtn.IsVisible = true;
    }

    private void HideNavigationMenu_btn(object sender, EventArgs e)
    {
        navigationMenu.IsVisible = false;
        navigationMenuClosingBtn.IsVisible = false;
    }

    private async void FiltrFilms_btn(object sender, EventArgs e)
    {
        FilterPopup popup = new();
        await this.ShowPopupAsync(popup);

        filters = popup.filters;

        await GetFilms();
    }

    private async void Logout_btn(object sender, EventArgs e)
    {
        navigationMenu.IsVisible = false;
        navigationMenuClosingBtn.IsVisible = false;
        userSession.UserID = null;
        await AppShell.Current.GoToAsync("//LoginPage");
    }

    private async void PremirePage_btn(object sender, EventArgs e)
    {
        navigationMenu.IsVisible = false;
        navigationMenuClosingBtn.IsVisible = false;
        await AppShell.Current.GoToAsync(nameof(PremirePage));
    }

    private async void AccountPage_btn(object sender, EventArgs e)
    {
        navigationMenu.IsVisible = false;
        navigationMenuClosingBtn.IsVisible = false;
        await AppShell.Current.GoToAsync(nameof(AccountPage));
    }

    private async void DownloadPage_btn(object sender, EventArgs e)
    {
        navigationMenu.IsVisible = false;
        navigationMenuClosingBtn.IsVisible = false;
        await AppShell.Current.GoToAsync(nameof(DownloadPage));
    }
}