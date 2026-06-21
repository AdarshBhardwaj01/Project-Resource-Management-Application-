namespace PRM.Models.DTOs.Users;

public class CreateUserResponse
{
    public int UserId { get; set; }

    public string Message { get; set; } = string.Empty;

    public bool ResourceProfileCreated { get; set; }
}
