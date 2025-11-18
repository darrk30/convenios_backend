public class DashboardConveniosResponse
{
    public List<int> ListaAnios { get; set; } = new();
    public int TotalConvenios { get; set; }
    public int TotalVigentes { get; set; }
    public int TotalProyectos { get; set; }
    public List<ConveniosPorAnioDto> ConveniosPorAnio { get; set; } = new();
}

public class ConveniosPorAnioDto
{
    public int Anio { get; set; }
    public int Cantidad { get; set; }
}