using NetIdentity.Models;

namespace NetIdentity.Services
{
    /// <summary>
    /// Interfaz para servicio de validación de permisos de usuario
    /// Principio SOLID: Segregación de interfaz
    /// </summary>
    public interface IUserAuthorizationService
    {
        /// <summary>
        /// Verifica si el usuario actual es administrador
        /// </summary>
        Task<bool> IsAdminAsync(ApplicationUser user);

        /// <summary>
        /// Verifica si el usuario es menor de edad
        /// </summary>
        int GetUserAge(ApplicationUser user);

        /// <summary>
        /// Verifica el género del usuario
        /// </summary>
        bool IsUserGenero(ApplicationUser user, string genero);

        /// <summary>
        /// Obtiene todos los permisos del usuario
        /// </summary>
        Task<List<string>> GetUserPermissionsAsync(ApplicationUser user);
    }
}
