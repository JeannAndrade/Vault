using Application.Corretoras.Commands.UpdateCorretora;

namespace Service.Corretoras.DTOs;

public record CorretoraForUpdateDto(string Nome)
{
    public CorretoraModelForUpdate ToModelForUpdate() => new() { Nome = Nome };
}
