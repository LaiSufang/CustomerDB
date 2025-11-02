namespace CustomerDB
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            MainPage = new HomePage(new LocalDBService());
        }
    }
}
