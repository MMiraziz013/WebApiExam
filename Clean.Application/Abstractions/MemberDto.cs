namespace Clean.Application.Abstractions;

public class MemberDto
{
    public int Id { get; set; }
    public required string FullName { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public DateTime JoinedAt { get; set; }
    public bool IsActive { get; set; }
}