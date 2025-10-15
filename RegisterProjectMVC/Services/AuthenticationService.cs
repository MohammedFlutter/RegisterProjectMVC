using auth_test.Core.Options;
using auth_test.Data.Models;
using auth_test.Dtos;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;


namespace auth_test.Data.Services
{
    public class AuthenticationService
        (JwtOption jwtOption, AppDBContext context,  UserManager<IdentityUser> userManager, ILogger<AuthenticationService> logger) : IAuthenticationService
    {
        private readonly JwtOption jwtOption = jwtOption;
        private readonly AppDBContext context = context;
        private readonly UserManager<IdentityUser> userManager = userManager;
        private readonly ILogger<AuthenticationService> logger = logger;



        public async Task<ServiceResult<AuthenticationResult>> Register(RegisterRequest request)
        {
            //await userManager.FindByEmailAsync(request.Email);
            if (await userManager.FindByEmailAsync(request.Email) != null)
            {
                logger.LogInformation("Email is Existing !");
                return new ServiceResult<AuthenticationResult> { ErrorMessage = "Email is Existing !" };
            }


            var user = new IdentityUser
            {
                Email = request.Email,
                NormalizedUserName = $"{request.FirstName} {request.LastName}",
                UserName = request.Email,

            };
            var isCreated = await userManager.CreateAsync(user, request.Password);
            if (!isCreated.Succeeded)
            {
                isCreated.Errors.ToList().ForEach(e => logger.LogError($"{e.Code}   {e.Description}"));
                return new ServiceResult<AuthenticationResult>
                {

                    ErrorMessage = "Email is existing"
                };
            }
  

           
            return new ServiceResult<AuthenticationResult>
            {
                IsSuccess = true,
                Data = new AuthenticationResult
                {
                    AccessToken = await GenerateAccessToken(user),
                    RefreshToken = await GenerateRefreshToken(user!.Id),
                    Email = user.Email,
                    UserId = user.Id,
                }
            };
        }

        private async Task<string> GenerateRefreshToken(string id)
        {

            var randomBytes = new byte[32];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomBytes);
            var token = Convert.ToBase64String(randomBytes);
            await context.RefreshTokens.AddAsync(new RefreshToken
            {
                Token = token,
                UserId = id,
                CreatedAt = DateTime.UtcNow,
                ExpiredDate = DateTime.UtcNow.AddDays(7),
            });
            await context.SaveChangesAsync();

            return token;

        }

        private async Task<string> GenerateAccessToken(IdentityUser user)
        {
            List<Claim> claims = [
                        new ("userId" ,user.Id),
                        new (JwtRegisteredClaimNames.Email ,user.Email),
                        new (JwtRegisteredClaimNames.Name, user.NormalizedUserName),
                        new (JwtRegisteredClaimNames.Iat, DateTime.UtcNow.ToString()),
            ];

            var roles = await userManager.GetRolesAsync(user);
            claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOption.SigningKey));
            var tokenHandler = new JwtSecurityTokenHandler();
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Issuer = jwtOption.Issuer,
                Audience = jwtOption.Audience,
                Expires = DateTime.UtcNow.AddMinutes(jwtOption.LifeTime),
                SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256),
                Subject = new ClaimsIdentity(claims)


            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);

        }

        public async Task<ServiceResult<AuthenticationResult>> Login(LoginRequest request)
        {

            var user = await userManager.FindByEmailAsync(request.Email);
            if (user == null)
                return new ServiceResult<AuthenticationResult> { ErrorMessage = "Email or Password is incorrect !" };

            var success = await userManager.CheckPasswordAsync(user, request.Password);
            if (!success)
                return new ServiceResult<AuthenticationResult> { ErrorMessage = "Email or Password is incorrect !" };

            await RevokeUserToken(user.Id);
            return new ServiceResult<AuthenticationResult>
            {
                IsSuccess = true,
                Data = new AuthenticationResult
                {
                    AccessToken = await GenerateAccessToken(user),
                    RefreshToken = await GenerateRefreshToken(user!.Id),
                    Email = user.Email,
                    UserId = user.Id,
                }
            };

        }

        private async Task RevokeUserToken(String UserId)
        {
            var tokens = await context.RefreshTokens.Where(rt => rt.UserId == UserId && DateTime.UtcNow < rt.ExpiredDate && !rt.IsRevoke).ToListAsync();
            tokens.ForEach(t => t.IsRevoke = true);
            await context.SaveChangesAsync();
        }

        public async Task<ServiceResult<AuthenticationResult>> GetToken(string token)
        {
            var refreshToken = await context.RefreshTokens.FirstOrDefaultAsync((t) => t.Token == token);
            if (refreshToken == null || !(DateTime.UtcNow < refreshToken.ExpiredDate && !refreshToken.IsRevoke))
                return new ServiceResult<AuthenticationResult> { ErrorMessage = "Invalid Token" };

            var user = await userManager.FindByIdAsync(refreshToken.UserId);
            if (user == null)
                return new ServiceResult<AuthenticationResult> { ErrorMessage = "Invalid Token" };
            await RevokeUserToken(user.Id);
            return new ServiceResult<AuthenticationResult>
            {
                IsSuccess = true,
                Data = new AuthenticationResult
                {
                    AccessToken = await GenerateAccessToken(user),
                    RefreshToken = await GenerateRefreshToken(user!.Id),
                    Email = user.Email,
                    UserId = user.Id,
                }
            };
        }
    }
}
