using Microsoft.Maui;              // normalmente ya está
using Microsoft.Maui.Controls;     // por si acaso
using Microsoft.Maui.Controls.Platform;

namespace cveraS6
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            // Envolvemos la vista principal en un NavigationPage
            var navPage = new NavigationPage(new Views.vistaEstudiante());

            return new Window(navPage);
        }
    }
}



//namespace cveraS6
//{
//    public partial class App : Application
//    {
//        public App()
//        {
//            InitializeComponent();
//        }

//        protected override Window CreateWindow(IActivationState? activationState)
//        {
//            return new Window(new Views.vistaEstudiante());
//        }
//    }
//}