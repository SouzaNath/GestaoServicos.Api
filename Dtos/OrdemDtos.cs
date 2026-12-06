namespace GestaoServicos.Api.Dtos;

public record CriarOrdemDto(int ClienteId, string Defeito);

public record AdicionarItemDto(string Descricao, int Quantidade, decimal ValorUnitario);