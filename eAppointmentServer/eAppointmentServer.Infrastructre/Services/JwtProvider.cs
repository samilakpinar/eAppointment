using eAppointmentServer.Application.Services;
using eAppointmentServer.Domain.Entities;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace eAppointmentServer.Infrastructure.Services
{
    internal sealed class JwtProvider(
        IConfiguration configuration) : IJwtProvider //internal -> başka bir katman bu classı kullanmayacak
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

            DateTime expires = DateTime.Now.AddDays(1);

            SymmetricSecurityKey securityKey = new(Encoding.UTF8.GetBytes(configuration.GetSection("Jwt:SecretKey").Value ?? ""));

            SigningCredentials signingCredentials = new(securityKey, SecurityAlgorithms.HmacSha512);

            JwtSecurityToken securityToken = new(
                issuer: configuration.GetSection("Jwt:Issuer").Value, //Uygulamanın kim tarafından oluşturuldu.
                audience: configuration.GetSection("Jwt:Audience").Value, //Uygulamanın kimin kullanacağını verir
                claims: claims,
                notBefore: DateTime.Now, //Tokenı ne zamandan sonra kullanmaya başlasın değeri verilebiliyor.
                expires: expires,  //tokenın ne zaman sonlanacağını söylemektedir.
                signingCredentials: signingCredentials //şifrelenecek anahtarını, şifreleme türünü vs istemektedir.
                );

            JwtSecurityTokenHandler securityTokenHandler = new();

            string token = securityTokenHandler.WriteToken(securityToken);

            return token;
        }
    }
}
