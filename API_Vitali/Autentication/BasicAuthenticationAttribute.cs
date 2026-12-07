using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Security.Claims;
using System.Text;

namespace API_Vitali.Autenticacion
{
    public class BasicAuthenticationAttribute : Attribute, IAuthorizationFilter
    {
        public void OnAuthorization(AuthorizationFilterContext context)
        {
            var authHeader = context.HttpContext.Request
                .Headers["Authorization"].FirstOrDefault();

            if (!string.IsNullOrEmpty(authHeader) &&
                authHeader.StartsWith("Basic ", StringComparison.OrdinalIgnoreCase))
            {
                try
                {
                    var token = authHeader.Substring(6).Trim();

                    var credenciales = Encoding.UTF8.GetString(
                        Convert.FromBase64String(token)
                    );

                    var partes = credenciales.Split(':', 2);

                    if (partes.Length == 2)
                    {
                        var usuario = partes[0];
                        var contraseña = partes[1];

                        var configuracion = context.HttpContext
                            .RequestServices
                            .GetRequiredService<IConfiguration>();

                        var usuarioValido =
                            configuracion["BasicAuth:Usuario"];

                        var contraseñaValida =
                            configuracion["BasicAuth:Contrasena"];

                        if (!string.IsNullOrEmpty(usuarioValido) &&
                            !string.IsNullOrEmpty(contraseñaValida) &&
                            usuario == usuarioValido &&
                            contraseña == contraseñaValida)
                        {
                            var claims = new[]
                            {
                                new Claim(ClaimTypes.Name, usuario)
                            };

                            var identity = new ClaimsIdentity(
                                claims, "Basic"
                            );

                            context.HttpContext.User =
                                new ClaimsPrincipal(identity);

                            return;
                        }
                    }
                }
                catch (FormatException)
                {
                    // Credenciales Base64 inválidas
                }
            }

            context.HttpContext.Response.Headers.WWWAuthenticate =
                "Basic realm=\"Vitali\"";

            context.Result = new JsonResult(new
            {
                codigo = 401,
                mensaje = "Acceso no autorizado. Verifique sus credenciales."
            })
            {
                StatusCode = StatusCodes.Status401Unauthorized
            };
        }
    }
}