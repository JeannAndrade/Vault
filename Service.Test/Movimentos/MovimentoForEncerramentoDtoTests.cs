using Domain.Movimentos;
using Service.Movimentos.DTOs;

namespace Service.Test.Movimentos;

public class MovimentoForEncerramentoDtoTests
{
    [Fact]
    public void ToModelForEncerramento_MapeiaMotivoEData()
    {
        var dto = new MovimentoForEncerramentoDto
        {
            Motivo = MotivoEncerramento.Pendente,
            Data = new DateTime(2026, 10, 20)
        };

        var command = dto.ToModelForEncerramento();

        Assert.Equal(MotivoEncerramento.Pendente, command.Motivo);
        Assert.Equal(new DateTime(2026, 10, 20), command.Data);
    }

    [Fact]
    public void ToModelForEncerramento_PreservaCamposNulos()
    {
        var command = new MovimentoForEncerramentoDto().ToModelForEncerramento();

        Assert.Null(command.Motivo);
        Assert.Null(command.Data);
    }
}
