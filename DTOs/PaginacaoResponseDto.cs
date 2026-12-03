namespace HelpDesk.API.DTOs;


public class PaginacaoResponseDto<T>
{

public int PaginaAtual { get; set; }
public int TotalPaginas { get; set; }
public int TotalRegistros { get; set; }
public List<T> Registros { get; set; } = new ();


}