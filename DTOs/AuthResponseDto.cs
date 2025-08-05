namespace AuthApi.DTOs
{
    public class AuthResponseDto
    {
        public string Token { get; set; } = string.Empty;
        public bool IsError { get; set; }
        public string Message { get; set; }
    }
}
