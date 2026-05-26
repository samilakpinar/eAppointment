using eAppointmentServer.Application.Services;
using eAppointmentServer.Domain.Entities;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace eAppointmentServer.Infrastructure.Services
{
    internal sealed class JwtProvider : IJwtProvider //internal -> başka bir katman bu classı kullanmayacak
    {
        public string CreateToken(AppUser user)
        {
            List<Claim> claims = new()
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.FullName),
                new Claim(ClaimTypes.Email, user.Email ?? string.Empty), //?? -> eğer email de bir değer yoksa "" boş gönder diyebiliriz.
                new Claim("UserName", user.UserName ?? string.Empty),
            };




            JwtSecurityToken securityToken = new(
                issuer: "Samil Akpinar", //Uygulamanın kim tarafından oluşturuldu.
                audience: "eAppointment", //Uygulamanın kimin kullanacağını verir
                claims: null,
                notBefore: null,
                expires: null,
                signingCredentials: null
                );

            JwtSecurityTokenHandler securityTokenHandler = new();

            string token = securityTokenHandler.WriteToken(securityToken);

            return token;
        }
    }
}
