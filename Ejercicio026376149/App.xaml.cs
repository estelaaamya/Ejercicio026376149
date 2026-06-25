using Microsoft.Extensions.DependencyInjection;

namespace Ejercicio026376149
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            MainPage = new ContentPagePresentacion();
        }

       
    }
}