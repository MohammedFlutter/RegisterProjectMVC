using auth_test.Data.Models;
using auth_test.Dtos;


namespace auth_test.Data.Services
{
    public interface IAuthenticationService
    {
        public Task<ServiceResult<AuthenticationResult>> Register(RegisterRequest register);  
        public Task<ServiceResult<AuthenticationResult> >Login(LoginRequest request);  
        public Task<ServiceResult<AuthenticationResult>> GetToken(string AccessToken);  
    }
}
