using System;
using System.Collections.Generic;
using Proyecto.ViewModels;
using Proyecto.Views;
using Proyecto.Views.Menu;
using Xamarin.Forms;

namespace Proyecto
{
    public partial class AppShell : Xamarin.Forms.Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute(nameof(Login), typeof(Login));
            Routing.RegisterRoute(nameof(Registro), typeof(Registro));
            Routing.RegisterRoute(nameof(Principal), typeof(Principal));
        }


    }
}
