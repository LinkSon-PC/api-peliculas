using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;

namespace PeliculasAPI.Servicios
{
    public class ServicioUsuario : IServicioUsuario
    {
        private readonly IHttpContextAccessor httpContextAccessor;
        private readonly UserManager<IdentityUser> userManager;

        public ServicioUsuario(IHttpContextAccessor httpContextAccessor, UserManager<IdentityUser> userManager)
        {
            this.httpContextAccessor = httpContextAccessor;
            this.userManager = userManager;
        }

        public async Task<string> ObtenerUusrioId()
        {
            var email = httpContextAccessor.HttpContext!.User.Claims.FirstOrDefault(x => x.Type == "email").Value;
            var usuario = await userManager.FindByEmailAsync(email);
            return usuario!.Id;
        }
    }
}
