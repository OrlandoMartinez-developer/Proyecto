using System;
using System.Collections.Generic;
using System.Windows.Input;
using Xamarin.Forms;
using Proyecto.Views;
using Proyecto.Views.Menu;

namespace Proyecto.ViewModels
{
    public class InicioViewModel : BaseViewModel
    {
        private readonly INavigation _navegacion;

        public InicioViewModel(INavigation navegacion)
        {
            _navegacion = navegacion;
            Titulo = "FlowTask";

            InicializarCaracteristicas();
            InicializarComandos();
        }

        #region Propiedades

        private string _nombreApp = "FlowTask";
        public string NombreApp
        {
            get => _nombreApp;
            set => EstablecerPropiedad(ref _nombreApp, value);
        }

        private string _textoBienvenida = "Bienvenido a";
        public string TextoBienvenida
        {
            get => _textoBienvenida;
            set => EstablecerPropiedad(ref _textoBienvenida, value);
        }

        private string _subtitulo = "Organiza tu día, maximiza tu tiempo";
        public string Subtitulo
        {
            get => _subtitulo;
            set => EstablecerPropiedad(ref _subtitulo, value);
        }

        private string _textoBotonIngresar = "Ingresar";
        public string TextoBotonIngresar
        {
            get => _textoBotonIngresar;
            set => EstablecerPropiedad(ref _textoBotonIngresar, value);
        }

        private string _textoBotonRegistrar = "Registrarse";
        public string TextoBotonRegistrar
        {
            get => _textoBotonRegistrar;
            set => EstablecerPropiedad(ref _textoBotonRegistrar, value);
        }

        private string _textoInvitado = "¿Solo quieres explorar?";
        public string TextoInvitado
        {
            get => _textoInvitado;
            set => EstablecerPropiedad(ref _textoInvitado, value);
        }

        private string _textoEnlaceInvitado = "Continuar como invitado";
        public string TextoEnlaceInvitado
        {
            get => _textoEnlaceInvitado;
            set => EstablecerPropiedad(ref _textoEnlaceInvitado, value);
        }

        private List<Caracteristica> _caracteristicas;
        public List<Caracteristica> Caracteristicas
        {
            get => _caracteristicas;
            set => EstablecerPropiedad(ref _caracteristicas, value);
        }

        #endregion

        #region Comandos

        public ICommand ComandoIngresar { get; private set; }
        public ICommand ComandoRegistrar { get; private set; }
        public ICommand ComandoInvitado { get; private set; }

        #endregion

        #region Métodos

        private void InicializarCaracteristicas()
        {
            Caracteristicas = new List<Caracteristica>
            {
                new Caracteristica
                {
                    Icono = "📋",
                    Titulo = "Gestión de Tareas",
                    Descripcion = "Organiza tus pendientes fácilmente"
                },
                new Caracteristica
                {
                    Icono = "🎯",
                    Titulo = "Metas y Objetivos",
                    Descripcion = "Define y alcanza tus metas"
                },
                new Caracteristica
                {
                    Icono = "📊",
                    Titulo = "Estadísticas",
                    Descripcion = "Visualiza tu productividad"
                }
            };
        }

        private void InicializarComandos()
        {
            ComandoIngresar = new Command(async () => await EjecutarComandoIngresar());
            ComandoRegistrar = new Command(async () => await EjecutarComandoRegistrar());
            ComandoInvitado = new Command(async () => await EjecutarComandoInvitado());
        }

        private async System.Threading.Tasks.Task EjecutarComandoIngresar()
        {
            if (Ocupado)
                return;

            try
            {
                Ocupado = true;
                // Navegar a Login
                await _navegacion.PushAsync(new Login());
            }
            catch (Exception ex)
            {
                await Application.Current.MainPage.DisplayAlert("Error", ex.Message, "Aceptar");
            }
            finally
            {
                Ocupado = false;
            }
        }

        private async System.Threading.Tasks.Task EjecutarComandoRegistrar()
        {
            if (Ocupado)
                return;

            try
            {
                Ocupado = true;
                // Navegar a Registro
                await _navegacion.PushAsync(new Registro());
            }
            catch (Exception ex)
            {
                await Application.Current.MainPage.DisplayAlert("Error", ex.Message, "Aceptar");
            }
            finally
            {
                Ocupado = false;
            }
        }

        private async System.Threading.Tasks.Task EjecutarComandoInvitado()
        {
            if (Ocupado)
                return;

            try
            {
                Ocupado = true;

                var respuesta = await Application.Current.MainPage.DisplayAlert(
                    "Modo Invitado",
                    "Podrás usar la app pero tus datos no se guardarán. ¿Deseas continuar?",
                    "Sí, continuar",
                    "Cancelar");

                if (respuesta)
                {
                    // Navegar a la página principal
                    Application.Current.MainPage = new NavigationPage(new Principal())
                    {
                        BarBackgroundColor = (Color)Application.Current.Resources["AzulPrimario"],
                        BarTextColor = Color.White
                    };
                }
            }
            catch (Exception ex)
            {
                await Application.Current.MainPage.DisplayAlert("Error", ex.Message, "Aceptar");
            }
            finally
            {
                Ocupado = false;
            }
        }

        #endregion
    }

    public class Caracteristica
    {
        public string Icono { get; set; }
        public string Titulo { get; set; }
        public string Descripcion { get; set; }
    }
}