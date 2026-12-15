using Application.TiposRenda.Commands.UpdateTipoRenda;

namespace Service.TiposRenda.DTOs;

public record TipoRendaForUpdateDto(string Nome)
{
  public TipoRendaModelForUpdate ToModelForUpdate() => new() { Nome = Nome };
}
