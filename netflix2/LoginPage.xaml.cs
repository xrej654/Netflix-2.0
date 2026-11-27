using SQLite;
using netflix2.Data;
using netflix2.Models;

namespace netflix2
{
    public partial class LoginPage : ContentPage
    {
        private readonly Database db;
        private LoginData loginData = new();
        private UserSession userSession;
        public LoginPage(Database database, UserSession _user)
        {
            InitializeComponent();
            db = database;
            BindingContext = loginData;
            userSession = _user;

        }
        protected override async void OnAppearing()
        {
            base.OnAppearing();

            await db.Init();
        }

        private async void PasswordReset_btn(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync(nameof(PasswordResetPage));
        }

        private async void CreateAccount_btn(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync(nameof(CreateAccountPage));
        }

        private async void GoToMenuPage_btn(object sender, EventArgs e)
        {
            User logedUser = new User();

            List<User> users = await db.GetTableData<User>();

            User? userFromDB = users.FirstOrDefault(u => u.Login == loginData.Login);

            if (userFromDB != null)
            {
                if (userFromDB.Password == loginData.Password)
                {
                    userSession.UserID = userFromDB.Id;
                    await AppShell.Current.GoToAsync("//MenuPage");
                }
                else
                {
                    await DisplayAlertAsync("Blad logowania", "Haslo jest nie poprawne", "OK");
                }
            }
            else
            {
                await DisplayAlertAsync("Blad logowania", $"Nazwa uzytkownika nie istnieje: {loginData.Login}", "OK");
            }
        }
    }
}
