namespace HelpDesk.Tests;
using HelpDesk.API.Services;
using HelpDesk.API.Data;
using Microsoft.EntityFrameworkCore;
using HelpDesk.API.Models;
using System.ComponentModel.DataAnnotations;

public class ChamadoTests
{
    [Fact] //Indica que este método é um teste unitário.
    public void CriarChamado_DeveRetornarChamadoCorretamente()
    {

        // Arrange // prepara os dados necesssarios
        var chamado = new Chamado
        {
            Titulo = "Problema no sistema",
            Descricao = "O sistema está apresentando erros ao processar solicitações.",
            Status = "Aberto",
            Prioridade = "Alta"



        };

        //Act // executa a ação que será testada

        var validationContext = new ValidationContext(chamado);
        var results = new List<ValidationResult>();

        var valido = Validator.TryValidateObject(
            chamado,
            validationContext,
             results,
             true);


        //Assert //verifica se o resultado da ação é o esperado


        Assert.True(valido, "O objeto Chamado não é válido.");
        Assert.Empty(results); // Verifica se não há erros de validação
    }

    [Fact]
    public void CriarChamado_SemTitulo_DeveSerInvalido()
    {
        // Arrange
        var chamado = new Chamado
        {
            Titulo = "",
            Descricao = "O computador não está inicializando.",
            Status = "Aberto",
            Prioridade = "Alta"
        };

        // Act
        var contexto = new ValidationContext(chamado);
        var resultados = new List<ValidationResult>();

        var valido = Validator.TryValidateObject(
            chamado,
            contexto,
            resultados,
            true
        );

        // Assert
        Assert.False(valido);
        Assert.NotEmpty(resultados);
    }
    [Fact]
public void CriarChamado_TituloMuitoGrande_DeveSerInvalido()
{
    // Arrange
    var chamado = new Chamado
    {
        Titulo = new string('A', 101),
        Descricao = "Descrição válida.",
        Status = "Aberto",
        Prioridade = "Alta"
    };

    // Act
    var contexto = new ValidationContext(chamado);
    var resultados = new List<ValidationResult>();

    var valido = Validator.TryValidateObject(
        chamado,
        contexto,
        resultados,
        true
    );

    // Assert
    Assert.False(valido);
    Assert.NotEmpty(resultados);
}

[Fact]
public void CriarChamado_StatusInvalido_DeveSerInvalido()
{
    // Arrange
    var chamado = new Chamado
    {
        Titulo = "Computador não liga",
        Descricao = "Descrição válida.",
        Status = "Pendente",
        Prioridade = "Alta"
    };

    // Act
    var contexto = new ValidationContext(chamado);
    var resultados = new List<ValidationResult>();

    var valido = Validator.TryValidateObject(
        chamado,
        contexto,
        resultados,
        true
    );

    // Assert
    Assert.False(valido);
    Assert.NotEmpty(resultados);
}


[Fact]
public void CriarChamado_PrioridadeInvalida_DeveSerInvalido()
{
    // Arrange
    var chamado = new Chamado
    {
        Titulo = "Computador não liga",
        Descricao = "Descrição válida.",
        Status = "Aberto",
        Prioridade = "Urgente"
    };

    // Act
    var contexto = new ValidationContext(chamado);
    var resultados = new List<ValidationResult>();

    var valido = Validator.TryValidateObject(
        chamado,
        contexto,
        resultados,
        true
    );

    // Assert
    Assert.False(valido);
    Assert.NotEmpty(resultados);
}


private HelpDeskDbContext CriarContexto()
{
    var opcoes = new DbContextOptionsBuilder<HelpDeskDbContext>()
        .UseInMemoryDatabase(Guid.NewGuid().ToString())
        .Options;

    return new HelpDeskDbContext(opcoes);
}

[Fact]
public async Task CreateAsync_DeveCriarChamado()
{
    // Arrange
    using var contexto = CriarContexto();

    var service = new ChamadosService(contexto);

    var chamado = new Chamado
    {
        Titulo = "Computador não liga",
        Descricao = "O computador não está inicializando.",
        Status = "Aberto",
        Prioridade = "Alta"
    };

    // Act
    var resultado = await service.CreateAsync(chamado);

    // Assert
    Assert.NotNull(resultado);
    Assert.Equal("Computador não liga", resultado.Titulo);
    Assert.Equal(1, resultado.Id);
}

[Fact]
public async Task GetByIdAsync_DeveRetornarChamado()
{
    // Arrange
    using var contexto = CriarContexto();

    var service = new ChamadosService(contexto);

    var chamado = new Chamado
    {
        Titulo = "Internet sem conexão",
        Descricao = "A internet parou de funcionar.",
        Status = "Aberto",
        Prioridade = "Alta"
    };

    await service.CreateAsync(chamado);

    // Act
    var resultado = await service.GetByIdAsync(chamado.Id);

    // Assert
    Assert.NotNull(resultado);
    Assert.Equal(chamado.Id, resultado.Id);
    Assert.Equal("Internet sem conexão", resultado.Titulo);
}


}
