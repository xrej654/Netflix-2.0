using netflix2.Data;
using netflix2.Models;
using SQLite;
using System.Text.RegularExpressions;

namespace netflix2;

public partial class AccountPage : ContentPage
{
    private Database db;
    private readonly UserSession userSession;
    private User user = new();
	public AccountPage(Database database, UserSession _user)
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
        user = users.First(u => u.Id == userSession.UserID);
        BindingContext = user;
    }

    private async void BackToMenuPage_btn(object sender, EventArgs e)
    {
        await AppShell.Current.GoToAsync("//MenuPage");
    }

    private async void ChangeAcoountData_btn(object sender, EventArgs e)
    {
        if (user.Password != null && user.Password.Length >= 12)
        {
            if (Regex.IsMatch(user.Number, @"\d{3} \d{3} \d{3}"))
            {
                List<User> users = await db.GetTableData<User>();
                List<string> logins = users.Where(u => u.Login != u.Login).Select(u => user.Login).ToList();

                if (!logins.Contains(user.Login))
                {
                    await db.Update<User>(user);
                    await AppShell.Current.GoToAsync("//MenuPage");
                }
                else
                {
                    await DisplayAlertAsync("Blad przy zmianie danych", "Login jest nie dostepny", "OK");
                }
            }
            else
            {
                await DisplayAlertAsync("Blad przy zmianie danycha", "Numer telefonu jest zle podany. Poprawna skladnia to: XXX XXX XXX", "OK");
            }
        }
        else
        {
            await DisplayAlertAsync("Blad przy zmianie danych", "Haslo jest za krotkie", "OK");
        }
    }
}