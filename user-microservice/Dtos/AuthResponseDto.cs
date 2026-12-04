namespace user_microservice.Dtos
{
    public class AuthResponseDto
    {
        public string Id { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Token { get; set; }
        public List<string> Roles { get; set; } = new();
    }
}
