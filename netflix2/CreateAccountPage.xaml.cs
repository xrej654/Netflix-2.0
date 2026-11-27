namespace netflix2;
using netflix2.Data;
using netflix2.Models;
using SQLite;
using System.Text.RegularExpressions;

public partial class CreateAccountPage : ContentPage
{
    private readonly Database db;
    private UserSession userSession;
    private User user = new();
	public CreateAccountPage(Database database, UserSession _user)
	{
		InitializeComponent();
        userSession = _user;
        db = database;
        BindingContext = user;
	}

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await db.Init();
    }

    private async void CreateAccount_btn(object sender, EventArgs e)
    {
        if (user.Password != null && user.Password.Length >= 12)
        {
            if (!Regex.IsMatch(user.Number, @"^\d{2} \d{3} \d{3} \d{3}&"))
            {
                List<User> users = await db.GetTableData<User>();
                List<string> logins = users.Select(u => u.Login).ToList();

                if (!logins.Contains(user.Login))
                {
                    await db.Add<User>(user);
                    userSession.UserID = user.Id;

                    await AppShell.Current.GoToAsync("//MenuPage");
                }
                else
                {
                    await DisplayAlertAsync("Blad przy tworzeniu konta", "Juz istnieje taki uzytkownik", "OK");
                }
            }
            else
            {
                await DisplayAlertAsync("Blad przy tworzeniu konta", "Numer telefonu jest zle podany. Poprawna skladnia to: XXX XXX XXX", "OK");
            }
        }
        else
        {
            await DisplayAlertAsync("Blad przy tworzeniu konta", "Haslo jest za krotkie", "OK");
        }
    }

    private async void BackToLoginPage_btn(object sender, EventArgs e)
    {
        await AppShell.Current.GoToAsync("//LoginPage");
    }
}