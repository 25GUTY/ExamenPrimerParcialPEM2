namespace Examen1PEM2
{
    public partial class App : Application
    {
        static Controllers.EmpleadosControlles database;

        public static Controllers.EmpleadosControlles Database
        {
            get
            {
                if (database == null)
                {
                    database = new Controllers.EmpleadosControlles();
                }

                return database;
            }

        }
        public App()
        {
            InitializeComponent();
            MainPage = new NavigationPage(new Views.PageListEmpleados());
        }

       
        
    }
}