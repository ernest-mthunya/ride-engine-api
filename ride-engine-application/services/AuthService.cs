using ride_engine_application.interfaces;
using ride_engine_application.models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ride_engine_application.services
{
    internal class AuthService : IAuthService
    {
        public Task<LoginResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

        public Task<RegisterResponse> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }
    }
}
