using System.Runtime.InteropServices.JavaScript;

namespace Clean.Domain.Models;

public class Session
{
    public int Id { get; set; }
    public int MemberId { get; set; }
    public int TrainerId { get; set; }
    public DateTime? StartAt { get; set; }
    public int Duration { get; set; } 
    public decimal Price { get; set; }
}