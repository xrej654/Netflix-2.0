namespace netflix2
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            Routing.RegisterRoute(
                nameof(CreateAccountPage),
                typeof(CreateAccountPage));

            Routing.RegisterRoute(
                nameof(PasswordResetPage),
                typeof(PasswordResetPage));

            Routing.RegisterRoute(
                nameof(AccountPage),
                typeof(AccountPage));

            Routing.RegisterRoute(
                nameof(PremirePage),
                typeof(PremirePage));

            Routing.RegisterRoute(
                nameof(DownloadPage),
                typeof(DownloadPage));
        }
    }
}
