namespace ride_engine_domain
{
    public record UserEntity(
      string FirstName,
      string LastName,
      string Email,
      string Password,
      string ConfirmPassword,
      string? PhoneNumber,
      DateTime CreatedOn
    );
}
