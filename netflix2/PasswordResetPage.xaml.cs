using netflix2.Data;
using netflix2.Models;
using SQLite;
using System.Security.Cryptography;

namespace netflix2;

public partial class PasswordResetPage : ContentPage
{
    private Database db;
	public PasswordResetPage(Database database)
	{
		InitializeComponent();
        db = database;
	}

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await db.Init();
    }

    private async void BackToLogin_btn(object sender, EventArgs e)
    {
        await AppShell.Current.GoToAsync("//LoginPage");
    }

    private async void ResetPassword_btn(object sender, EventArgs e)
    {
        List<User> users = await db.GetTableData<User>();

        User? user = users.FirstOrDefault(user => user.Login == LoginEntry.Text);

        if (user != null)
        {
            string newPassword = string.Empty;
            string possibleChars = "qwertyuioplkjhgfdsazxcvbnmQWERTYUIOPLKJHGFDSAZXCVBNM1234567890!@#$%^&*()";

            for (int i = 0; i < 12; i++)
            {
                int index = RandomNumberGenerator.GetInt32(possibleChars.Length);
                newPassword += possibleChars[index];
            }

            user.Password = newPassword;

            await db.Update<User>(user);

            await DisplayAlertAsync("Nowe haslo", $"Twoje nowe haslo to: {newPassword}", "OK");

            await AppShell.Current.GoToAsync("//LoginPage");
        }
        else
        {
            await DisplayAlertAsync("Blad", "Nie ma konta o takim emailu", "OK");
        }
    }
}