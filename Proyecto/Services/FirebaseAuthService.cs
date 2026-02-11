using System;
using System.Threading.Tasks;
using Firebase.Auth;
using Firebase.Auth.Providers;

namespace Proyecto.Servicios
{
    public class FirebaseAuthService
    {
      
        private const string WebApiKey = "AIzaSyDCSK4R6oKkV9OjnVR-YwodasDSUaFiekM";
        private readonly FirebaseAuthClient _authClient;

        public FirebaseAuthService()
        {
            var config = new FirebaseAuthConfig
            {
                ApiKey = WebApiKey,
                AuthDomain = "economic-flow-default-rtdb.firebaseio.com",
                Providers = new FirebaseAuthProvider[]
                {
                    new EmailProvider()
                }
            };

            _authClient = new FirebaseAuthClient(config);
        }

        // Registrar nuevo usuario
        public async Task<UserCredential> RegistrarUsuario(string email, string password)
        {
            try
            {
                var credential = await _authClient.CreateUserWithEmailAndPasswordAsync(email, password);
                return credential;
            }
            catch (FirebaseAuthException ex)
            {
                throw new Exception(ObtenerMensajeError(ex));
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al registrar: {ex.Message}");
            }
        }

        // Iniciar sesión
        public async Task<UserCredential> IniciarSesion(string email, string password)
        {
            try
            {
                var credential = await _authClient.SignInWithEmailAndPasswordAsync(email, password);
                return credential;
            }
            catch (FirebaseAuthException ex)
            {
                throw new Exception(ObtenerMensajeError(ex));
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al iniciar sesión: {ex.Message}");
            }
        }

        // Recuperar contraseña
        public async Task RecuperarContrasena(string email)
        {
            try
            {
                await _authClient.ResetEmailPasswordAsync(email);
            }
            catch (FirebaseAuthException ex)
            {
                throw new Exception(ObtenerMensajeError(ex));
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al recuperar contraseña: {ex.Message}");
            }
        }

        // Cerrar sesión
        public void CerrarSesion()
        {
            _authClient.SignOut();
        }

        // Obtener usuario actual
        public User ObtenerUsuarioActual()
        {
            return _authClient.User;
        }

        // Verificar si hay usuario autenticado
        public bool EstaAutenticado()
        {
            return _authClient.User != null;
        }

        // Obtener mensajes de error personalizados
        private string ObtenerMensajeError(FirebaseAuthException ex)
        {
            // FirebaseAuthentication 4.1.0 usa mensajes de error diferentes
            var mensajeError = ex.Message.ToLower();

            if (mensajeError.Contains("email_exists") || mensajeError.Contains("email-already-in-use"))
                return "Este correo ya está registrado";

            if (mensajeError.Contains("invalid_email") || mensajeError.Contains("invalid-email"))
                return "Correo electrónico inválido";

            if (mensajeError.Contains("weak_password") || mensajeError.Contains("weak-password"))
                return "La contraseña es muy débil. Debe tener al menos 6 caracteres";

            if (mensajeError.Contains("wrong_password") || mensajeError.Contains("wrong-password"))
                return "Contraseña incorrecta";

            if (mensajeError.Contains("user_not_found") || mensajeError.Contains("user-not-found"))
                return "Usuario no encontrado";

            if (mensajeError.Contains("too_many_attempts") || mensajeError.Contains("too-many-requests"))
                return "Demasiados intentos. Intenta más tarde";

            if (mensajeError.Contains("user_disabled") || mensajeError.Contains("user-disabled"))
                return "Esta cuenta ha sido deshabilitada";

            if (mensajeError.Contains("invalid_credential") || mensajeError.Contains("invalid-credential"))
                return "Credenciales inválidas";

            return $"Error de autenticación: {ex.Message}";
        }
    }
}