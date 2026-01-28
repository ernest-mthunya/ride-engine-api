using ride_engine_application.models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ride_engine_application.interfaces
{
    public interface IAuthService
    {
        Task<RegisterResponse> RegisterAsync(RegisterRequest request,CancellationToken cancellationToken);

        Task<LoginResponse> LoginAsync(LoginRequest request,CancellationToken cancellationToken);
    }
}
