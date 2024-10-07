namespace SmartHome.BusinessLogic.Utility;

public record PaginatedResult<T>
{
    public int TotalRecords { get; init; }
    public int PageNumber { get; init; }
    public int PageSize { get; init; }
    public List<T> Records { get; init; } = [];
    public int TotalPages { get; init; }
}
