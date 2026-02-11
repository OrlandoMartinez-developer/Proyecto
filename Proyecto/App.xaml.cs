using System;
using Proyecto.Services;
using Proyecto.Views;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace Proyecto
{
    public partial class App : Application
    {

        public App()
        {
            InitializeComponent();


            MainPage = new NavigationPage(new Inicio())
            {
                BarBackgroundColor = (Color)Resources["AzulPrimario"],
                BarTextColor = Color.White
            };
        }

     }
}
