namespace TVETLicensing.Application.DTO
{
    public sealed class UserDto
    {
        public int UserId { get; init; }
        public string FullName { get; init; } = string.Empty;
        public string Username { get; init; } = string.Empty;
        public string Email { get; init; } = string.Empty;
        public string Role { get; init; } = string.Empty;
        public bool IsActive { get; init; }
    }
}
