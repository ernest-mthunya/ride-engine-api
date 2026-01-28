using ride_engine_application.enums;
using ride_engine_application.interfaces;

namespace ride_engine_api
{
    public static class EndpointExtensions
    {
        public static WebApplication AddRideEngineEndpoints(this WebApplication app)
        {
            app.MapPost("/auth/register", async (
            ride_engine_application.models.RegisterRequest request,
            IAuthService auth,
            CancellationToken ct) =>
            {
                var result = await auth.RegisterAsync(request, ct);

                return result.Status switch
                {
                    RegisterStatus.Success => Results.Created("/auth/login", result),
                    RegisterStatus.EmailAlreadyExists => Results.Conflict(result),
                    _ => Results.BadRequest(result)
                };
            })
           .WithName("Register")
           .WithTags("Auth");

            app.MapPost("/auth/login", async (
                ride_engine_application.models.LoginRequest request,
                IAuthService auth,
                CancellationToken ct) =>
            {
                var result = await auth.LoginAsync(request, ct);

                return result.Success
                    ? Results.Ok(result)
                    : Results.BadRequest(result);
            })
            .WithName("Login")
            .WithTags("Auth");

            return app;
        }
    }
}
