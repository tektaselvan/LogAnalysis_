namespace LogAnalysis.API.Models.Responses;
public record PaginatedResponse<T>(IEnumerable<T> Items, int Total, int Page, int PageSize)
{
    public int TotalPages => (int)Math.Ceiling((double)Total / PageSize);
}
