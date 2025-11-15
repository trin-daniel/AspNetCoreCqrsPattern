namespace AspNetCoreCqrsPattern.Application.DTOs.Output;

public class PagedResultDTO<T>
{
    public List<T> Items { get; set; } = [];
    public PaginationMetadata Pagination { get; set; } = new();
}