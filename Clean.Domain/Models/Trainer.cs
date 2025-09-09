namespace Clean.Domain.Models;

public class Trainer
{
    public int Id { get; set; }
    public required string FullName { get; set; }
    public string? Specialization { get; set; }
    public decimal RatePerHour { get; set; }
}