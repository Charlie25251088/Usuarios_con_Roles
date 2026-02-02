using Microsoft.AspNetCore.Identity;


namespace Usuarios_con_Roles.Models.Usuarios_Roles
{
    public class Usuarios: IdentityUser
    {
        public string cedula { get; set; }
        public string nombre { get; set; }
        public string apellido { get; set; }

        
    }
}
