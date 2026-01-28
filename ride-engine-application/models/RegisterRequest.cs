namespace ride_engine_application.models
{
    public record RegisterRequest(
      string FirstName,
      string LastName,
      string Email,
      string Password,
      string ConfirmPassword,
      string? PhoneNumber
    );
}
