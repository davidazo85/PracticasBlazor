namespace Blazor.Models.DTO;


public class DatatablePaginatedDTO<T>
{
    public int Skip { get; set; }
    public int Take { get; set; }
    public string FiltroTexto { get; set; } = string.Empty;
    public int RecordsTotal { get; set; }
    public int RecordsFiltered { get; set; }
    public List<T> Data { get; set; } = new List<T>();
}