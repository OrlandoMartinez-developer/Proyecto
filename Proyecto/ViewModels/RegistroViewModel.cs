using System;
using System.Text.RegularExpressions;
using System.Windows.Input;
using System.Threading.Tasks;
using Xamarin.Forms;
using Proyecto.Servicios;
using Proyecto.Views;
using Proyecto.Views.Menu;

namespace Proyecto.ViewModels
{
    public class RegistroViewModel : BaseViewModel
    {
        private readonly INavigation _navegacion;
        private readonly FirebaseAuthService _authService;

        public RegistroViewModel(INavigation navegacion)
        {
            _navegacion = navegacion;
            _authService = new FirebaseAuthService();
            Titulo = "Crear Cuenta";
            InicializarComandos();
        }

        #region Propiedades

        private string _nombre;
        public string Nombre
        {
            get => _nombre;
            set
            {
                EstablecerPropiedad(ref _nombre, value);
                ((Command)ComandoRegistrar).ChangeCanExecute();
            }
        }

        private string _correo;
        public string Correo
        {
            get => _correo;
            set
            {
                EstablecerPropiedad(ref _correo, value);
                ValidarCorreo();
                ((Command)ComandoRegistrar).ChangeCanExecute();
            }
        }

        private string _contrasena;
        public string Contrasena
        {
            get => _contrasena;
            set
            {
                EstablecerPropiedad(ref _contrasena, value);
                ValidarContrasena();
                ((Command)ComandoRegistrar).ChangeCanExecute();
            }
        }

        private string _confirmarContrasena;
        public string ConfirmarContrasena
        {
            get => _confirmarContrasena;
            set
            {
                EstablecerPropiedad(ref _confirmarContrasena, value);
                ValidarConfirmarContrasena();
                ((Command)ComandoRegistrar).ChangeCanExecute();
            }
        }

        private bool _aceptaTerminos;
        public bool AceptaTerminos
        {
            get => _aceptaTerminos;
            set
            {
                EstablecerPropiedad(ref _aceptaTerminos, value);
                ((Command)ComandoRegistrar).ChangeCanExecute();
            }
        }

        private bool _mostrarAnimacion;
        public bool MostrarAnimacion
        {
            get => _mostrarAnimacion;
            set => EstablecerPropiedad(ref _mostrarAnimacion, value);
        }

        private bool _registroExitoso;
        public bool RegistroExitoso
        {
            get => _registroExitoso;
            set => EstablecerPropiedad(ref _registroExitoso, value);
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

        private string _errorCorreo;
        public string ErrorCorreo
        {
            get => _errorCorreo;
            set => EstablecerPropiedad(ref _errorCorreo, value);
        }

        private bool _correoEsValido = true;
        public bool CorreoEsValido
        {
            get => _correoEsValido;
            set => EstablecerPropiedad(ref _correoEsValido, value);
        }

        private string _errorContrasena;
        public string ErrorContrasena
        {
            get => _errorContrasena;
            set => EstablecerPropiedad(ref _errorContrasena, value);
        }

        private bool _contrasenaEsValida = true;
        public bool ContrasenaEsValida
        {
            get => _contrasenaEsValida;
            set => EstablecerPropiedad(ref _contrasenaEsValida, value);
        }

        private string _errorConfirmarContrasena;
        public string ErrorConfirmarContrasena
        {
            get => _errorConfirmarContrasena;
            set => EstablecerPropiedad(ref _errorConfirmarContrasena, value);
        }

        private bool _confirmarContrasenaEsValida = true;
        public bool ConfirmarContrasenaEsValida
        {
            get => _confirmarContrasenaEsValida;
            set => EstablecerPropiedad(ref _confirmarContrasenaEsValida, value);
        }

        private int _fuerzaContrasena;
        public int FuerzaContrasena
        {
            get => _fuerzaContrasena;
            set => EstablecerPropiedad(ref _fuerzaContrasena, value);
        }

        private Color _colorFuerzaContrasena = Color.Gray;
        public Color ColorFuerzaContrasena
        {
            get => _colorFuerzaContrasena;
            set => EstablecerPropiedad(ref _colorFuerzaContrasena, value);
        }

        private string _textoFuerzaContrasena = "";
        public string TextoFuerzaContrasena
        {
            get => _textoFuerzaContrasena;
            set => EstablecerPropiedad(ref _textoFuerzaContrasena, value);
        }

        #endregion

        #region Comandos

        public ICommand ComandoRegistrar { get; private set; }
        public ICommand ComandoIniciarSesion { get; private set; }
        public ICommand ComandoVolver { get; private set; }
        public ICommand ComandoVerTerminos { get; private set; }

        #endregion

        #region Métodos

        private void InicializarComandos()
        {
            ComandoRegistrar = new Command(
                async () => await EjecutarComandoRegistrar(),
                PuedeRegistrar);

            ComandoIniciarSesion = new Command(async () => await EjecutarComandoIniciarSesion());
            ComandoVolver = new Command(async () => await EjecutarComandoVolver());
            ComandoVerTerminos = new Command(async () => await EjecutarComandoVerTerminos());
        }

        private bool PuedeRegistrar()
        {
            return !string.IsNullOrWhiteSpace(Nombre) &&
                   !string.IsNullOrWhiteSpace(Correo) &&
                   !string.IsNullOrWhiteSpace(Contrasena) &&
                   !string.IsNullOrWhiteSpace(ConfirmarContrasena) &&
                   CorreoEsValido &&
                   ContrasenaEsValida &&
                   ConfirmarContrasenaEsValida &&
                   AceptaTerminos &&
                   !Ocupado;
        }

        private void ValidarCorreo()
        {
            if (string.IsNullOrWhiteSpace(Correo))
            {
                CorreoEsValido = true;
                ErrorCorreo = string.Empty;
                return;
            }

            var regex = new Regex(@"^[\w-\.]+@([\w-]+\.)+[\w-]{2,4}$");
            CorreoEsValido = regex.IsMatch(Correo);
            ErrorCorreo = CorreoEsValido ? string.Empty : "Correo electrónico inválido";
        }

        private void ValidarContrasena()
        {
            if (string.IsNullOrWhiteSpace(Contrasena))
            {
                ContrasenaEsValida = true;
                ErrorContrasena = string.Empty;
                FuerzaContrasena = 0;
                TextoFuerzaContrasena = string.Empty;
                return;
            }

            if (Contrasena.Length < 6)
            {
                ContrasenaEsValida = false;
                ErrorContrasena = "La contraseña debe tener al menos 6 caracteres";
                FuerzaContrasena = 1;
                ColorFuerzaContrasena = Color.Red;
                TextoFuerzaContrasena = "Débil";
                return;
            }

            ContrasenaEsValida = true;
            ErrorContrasena = string.Empty;

            int fuerza = 0;

            if (Contrasena.Length >= 8) fuerza++;
            if (Regex.IsMatch(Contrasena, @"[a-z]")) fuerza++;
            if (Regex.IsMatch(Contrasena, @"[A-Z]")) fuerza++;
            if (Regex.IsMatch(Contrasena, @"[0-9]")) fuerza++;
            if (Regex.IsMatch(Contrasena, @"[!@#$%^&*(),.?""':{}|<>]")) fuerza++;

            FuerzaContrasena = fuerza;

            if (fuerza <= 2)
            {
                ColorFuerzaContrasena = Color.FromHex("#EF5350");
                TextoFuerzaContrasena = "Débil";
            }
            else if (fuerza <= 4)
            {
                ColorFuerzaContrasena = Color.FromHex("#FFA726");
                TextoFuerzaContrasena = "Media";
            }
            else
            {
                ColorFuerzaContrasena = Color.FromHex("#66BB6A");
                TextoFuerzaContrasena = "Fuerte";
            }

            ValidarConfirmarContrasena();
        }

        private void ValidarConfirmarContrasena()
        {
            if (string.IsNullOrWhiteSpace(ConfirmarContrasena))
            {
                ConfirmarContrasenaEsValida = true;
                ErrorConfirmarContrasena = string.Empty;
                return;
            }

            ConfirmarContrasenaEsValida = Contrasena == ConfirmarContrasena;
            ErrorConfirmarContrasena = ConfirmarContrasenaEsValida ? string.Empty : "Las contraseñas no coinciden";
        }

        private async Task EjecutarComandoRegistrar()
        {
            if (Ocupado)
                return;

            try
            {
                Ocupado = true;
                MostrarError = false;
                MensajeError = string.Empty;

                // Intentar registrar en Firebase
                var resultado = await _authService.RegistrarUsuario(Correo, Contrasena);

                if (resultado != null && resultado.User != null)
                {
                    // Registro exitoso - mostrar animación
                    RegistroExitoso = true;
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
                RegistroExitoso = false;
                MostrarError = true;
                MensajeError = ex.Message;
            }
            finally
            {
                Ocupado = false;
            }
        }

        private async Task EjecutarComandoIniciarSesion()
        {
            await _navegacion.PushAsync(new Login());
        }

        private async Task EjecutarComandoVolver()
        {
            await _navegacion.PopAsync();
        }

        private async Task EjecutarComandoVerTerminos()
        {
            await Application.Current.MainPage.DisplayAlert(
                "Términos y Condiciones",
                "Al crear una cuenta, aceptas nuestros Términos de Servicio y Política de Privacidad.\n\n" +
                "• Tus datos serán tratados de forma segura\n" +
                "• No compartiremos tu información con terceros\n" +
                "• Puedes eliminar tu cuenta en cualquier momento",
                "Entendido");
        }

        #endregion
    }
}