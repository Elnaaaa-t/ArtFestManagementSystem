namespace ArtFest.Domain.Models;

public class Admin
{
    public int AdminId { get; set; }
    public string Email { get; set; }
    public string PasswordHash { get; set; }
}
