using Application.TiposRenda.Commands.CreateTipoRenda;

namespace Service.TiposRenda.DTOs;

public record TipoRendaForCreationDto(string Nome)
{
  public TipoRendaModelForCreation ToModelForCreation() => new(Nome);
}
