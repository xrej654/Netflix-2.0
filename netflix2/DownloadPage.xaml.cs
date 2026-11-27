using netflix2.Data;
using SQLite;
using netflix2.Models;

namespace netflix2;

public partial class DownloadPage : ContentPage
{
	private readonly Database db;
    private readonly UserSession userSession;
    public DownloadPage(Database database, UserSession _user)
	{
		InitializeComponent();
		db = database;
        userSession = _user;
	}

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await db.Init();
		await GetDownloads();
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

                btn.Clicked += async (sender, e) =>
                {
                    await DisplayAlertAsync("Informacja", $"Wlaczenie filmu: {m.Title}", "OK");
                };

#if WINDOWS
                btnGrid.Add(btn, 0, 0);

                verticalStackLayout.Children.Add(btnGrid);

#else
                verticalStackLayout.Children.Add(btn);
#endif

                grid.Add(verticalStackLayout, j, 0);
            }

            downloadStackLayout.Children.Add(grid);
        }
    }

    private async Task GetDownloads()
	{
        downloadStackLayout.Clear();

        List<Downloads> downloads = await db.GetTableData<Downloads>();
        List<Movie> movies = await db.GetTableData<Movie>();

        List<int> movieIds = downloads.Where(d => d.UserID == userSession.UserID).Select(d => d.MovieID).ToList();
        List<Movie> correctMovies = movies.Where(m => movieIds.Contains(m.ID)).ToList();
        showFilms(correctMovies);
	}

    private async void BackToMenuPage_btn(object sender, EventArgs e)
    {
        await AppShell.Current.GoToAsync("//MenuPage");
    }
}