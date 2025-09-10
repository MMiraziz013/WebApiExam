namespace Clean.Application.Abstractions;

public class PaginatedListDto<T>
{
    public List<T> Items { get; set; } = new List<T>();
    
    public int TotalRecords { get; set; }

    // public string Records { get; set; }
    
    public string Pages { get; set; }
}