using System;
using System.Windows.Input;
using System.Threading.Tasks;
using Xamarin.Forms;
using Proyecto.Views;
using Proyecto.Views.Menu;
using Proyecto.Servicios;

namespace Proyecto.ViewModels
{
    public class LoginViewModel : BaseViewModel
    {
        private readonly INavigation _navegacion;
        private readonly FirebaseAuthService _authService;

        public LoginViewModel(INavigation navegacion)
        {
            _navegacion = navegacion;
            _authService = new FirebaseAuthService();
            Titulo = "Iniciar Sesión";
            InicializarComandos();
        }

        #region Propiedades

        private string _correo;
        public string Correo
        {
            get => _correo;
            set
            {
                EstablecerPropiedad(ref _correo, value);
                ((Command)ComandoIniciarSesion).ChangeCanExecute();
            }
        }

        private string _contrasena;
        public string Contrasena
        {
            get => _contrasena;
            set
            {
                EstablecerPropiedad(ref _contrasena, value);
                ((Command)ComandoIniciarSesion).ChangeCanExecute();
            }
        }

        private bool _recordarme;
        public bool Recordarme
        {
            get => _recordarme;
            set => EstablecerPropiedad(ref _recordarme, value);
        }

        private bool _mostrarAnimacion;
        public bool MostrarAnimacion
        {
            get => _mostrarAnimacion;
            set => EstablecerPropiedad(ref _mostrarAnimacion, value);
        }

        private bool _loginExitoso;
        public bool LoginExitoso
        {
            get => _loginExitoso;
            set => EstablecerPropiedad(ref _loginExitoso, value);
        }

        private string _mensajeError;
        public string MensajeError
        {
            get => _mensajeError;
            set => EstablecerPropiedad(ref _mensajeError, value);
        }

        private bool _mostrarError;
        public bool MostrarError
        {
            get => _mostrarError;
            set => EstablecerPropiedad(ref _mostrarError, value);
        }

        #endregion

        #region Comandos

        public ICommand ComandoIniciarSesion { get; private set; }
        public ICommand ComandoOlvideContrasena { get; private set; }
        public ICommand ComandoRegistrarse { get; private set; }
        public ICommand ComandoVolver { get; private set; }

        #endregion

        #region Métodos

        private void InicializarComandos()
        {
            ComandoIniciarSesion = new Command(
                async () => await EjecutarComandoIniciarSesion(),
                PuedeIniciarSesion);

            ComandoOlvideContrasena = new Command(async () => await EjecutarComandoOlvideContrasena());
            ComandoRegistrarse = new Command(async () => await EjecutarComandoRegistrarse());
            ComandoVolver = new Command(async () => await EjecutarComandoVolver());
        }

        private bool PuedeIniciarSesion()
        {
            return !string.IsNullOrWhiteSpace(Correo) &&
                   !string.IsNullOrWhiteSpace(Contrasena) &&
                   !Ocupado;
        }

        private async Task EjecutarComandoIniciarSesion()
        {
            if (Ocupado)
                return;

            try
            {
                Ocupado = true;
                MostrarError = false;
                MensajeError = string.Empty;

                // Intentar iniciar sesión con Firebase
                var resultado = await _authService.IniciarSesion(Correo, Contrasena);

                if (resultado != null && resultado.User != null)
                {
                    // Login exitoso - mostrar animación
                    LoginExitoso = true;
                    MostrarAnimacion = true;

                    // Esperar a que termine la animación
                    await Task.Delay(2500);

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
                LoginExitoso = false;
                MostrarError = true;
                MensajeError = ex.Message;
                Contrasena = string.Empty;
            }
            finally
            {
                Ocupado = false;
            }
        }

        private async Task EjecutarComandoOlvideContrasena()
        {
            if (string.IsNullOrWhiteSpace(Correo))
            {
                await Application.Current.MainPage.DisplayAlert(
                    "Correo Requerido",
                    "Por favor ingresa tu correo electrónico para recuperar tu contraseña",
                    "Aceptar");
                return;
            }

            try
            {
                await _authService.RecuperarContrasena(Correo);

                await Application.Current.MainPage.DisplayAlert(
                    "Correo Enviado",
                    "Se ha enviado un enlace de recuperación a tu correo electrónico",
                    "Aceptar");
            }
            catch (Exception ex)
            {
                await Application.Current.MainPage.DisplayAlert(
                    "Error",
                    ex.Message,
                    "Aceptar");
            }
        }

        private async Task EjecutarComandoRegistrarse()
        {
            await _navegacion.PushAsync(new Registro());
        }

        private async Task EjecutarComandoVolver()
        {
            await _navegacion.PopAsync();
        }

        #endregion
    }
}