namespace user_microservice.Dtos
{
    public class BanResponseDto
    {
        public string UserId { get; set; } = string.Empty;
        public bool IsBanned { get; set; }
    }
}
