namespace ArtFest.Domain.Models;

public class Student
{
    public int StudentId { get; set; }
    public string Name { get; set; }
    public string Gender { get; set; }
    public string Email { get; set; }
    public string PasswordHash { get; set; }
    
}
