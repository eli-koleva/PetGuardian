namespace PetGuardian.Services.Models.User
{
    public class DeleteUserResultDto
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;

        public DeleteUserResultDto() { }

        public DeleteUserResultDto(bool success, string message)
        {
            Success = success;
            Message = message;
        }
    }
}
