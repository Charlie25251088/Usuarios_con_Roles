using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Usuarios_con_Roles.Models.Usuarios_Roles;

namespace Usuarios_con_Roles.Data
{
    public class ApplicationDbContext : IdentityDbContext<Usuarios,IdentityRole, string>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
    }
}
