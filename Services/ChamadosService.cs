using HelpDesk.API.Models;
using HelpDesk.API.Data;
using HelpDesk.API.DTOs;
using Microsoft.EntityFrameworkCore;

namespace HelpDesk.API.Services;


public class ChamadosService
{
    // o Readonly é usado para garantir que a variável _context não seja modificada após a sua inicialização no construtor da classe. Isso ajuda a manter a integridade do serviço e evita alterações acidentais no contexto do banco de dados durante a execução do serviço.
    private readonly HelpDeskDbContext _context;
    public ChamadosService(HelpDeskDbContext context)
    {
        _context = context;
    }


    #region Service Methods


// essa função é responsável por buscar os chamados de forma paginada, 
// ou seja, ela retorna apenas uma parte dos registros de chamados 
// com base na página solicitada e no tamanho da página.
//  Ela utiliza o Entity Framework para consultar o banco de dados e 
// retorna um objeto PaginacaoResponseDto<Chamado> 
// contendo informações sobre a paginação e os registros de
//  chamados correspondentes à página solicitada.
    public async Task<PaginacaoResponseDto<Chamado>> GetPaginadoAsync(
        int pagina,
     int tamanhoPagina,
     string? status,
     string? prioridade
     )
    {
        //
        var query = _context.Chamados.AsQueryable();// Cria uma consulta para buscar os chamados no banco de dados
                                                    // CountAsync conta quantos registro existe no banco (chamados)
        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(c => c.Status == status);
        }
       
       if (!string.IsNullOrWhiteSpace(prioridade))
        {
            query = query.Where(c => c.Prioridade == prioridade);
        }
       
       
       
        var totalRegistros = await query.CountAsync();

        var chamados = await query
           .OrderBy(c => c.Id)// Ordena os registros pelo Id (ou qualquer outro critério desejado)
           .Skip((pagina - 1) * tamanhoPagina)//pula os registros das páginas anteriores (2 - 1) * 10 = 10 registros pulados)
           .Take(tamanhoPagina)// Define quantos registros serão retornados na página atual (10 registros)
           .ToListAsync();

        var totalPaginas = (int)Math.Ceiling(
            (double)totalRegistros / tamanhoPagina

            );// Calcula o total de páginas com base no total de registros e no tamanho da página

            return new PaginacaoResponseDto<Chamado>
            {
                PaginaAtual = pagina,
                TotalPaginas = totalPaginas,
                TotalRegistros = totalRegistros,
                Registros = chamados
            };
    }

    public async Task<List<Chamado>> GetAllAsync()
    {

        return await _context.Chamados.ToListAsync();

    }

    public async Task<Chamado?> GetByIdAsync(int id)
    {

        return await _context.Chamados.FirstOrDefaultAsync(c => c.Id == id);
    }


    public async Task<Chamado> CreateAsync(Chamado chamado)
    {
        _context.Chamados.Add(chamado);
        await _context.SaveChangesAsync();

        return (chamado);
    }
    public async Task<Chamado?> UpdateAsync(int id, Chamado chamado)
    {
        var chamadoExistente = await _context.Chamados.FirstOrDefaultAsync(c => c.Id == id);

        if (chamadoExistente == null)
        {

            return null;
        }

        // Atualiza os campos do chamado existente com os valores do chamado fornecido
        chamadoExistente.Titulo = chamado.Titulo;
        chamadoExistente.Descricao = chamado.Descricao;
        chamadoExistente.Status = chamado.Status;

        await _context.SaveChangesAsync();

        return chamadoExistente;

    }
    public async Task<bool> DeleteAsync(int id)
    {
        var chamado = await _context.Chamados.FirstOrDefaultAsync(c => c.Id == id);

        if (chamado == null)
        {
            return false;


        }
        _context.Chamados.Remove(chamado);
        await _context.SaveChangesAsync();
        return true;

    #endregion


    }
}