using Application.Produtos.Commands.CreateProduto;

namespace Service.Produtos.DTOs;

public record ProdutoForCreationDto(string Nome)
{
  public ProdutoModelForCreation ToModelForCreation() => new(Nome);
}
