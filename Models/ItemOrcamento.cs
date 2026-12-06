namespace GestaoServicos.Api.Models;

public class ItemOrcamento
{
    public int Id { get; set; }
    public int OrdemServicoId { get; set; }
    public string Descricao { get; set; } = "";
    public int Quantidade { get; set; }
    public decimal ValorUnitario { get; set; }

    public decimal Subtotal => Quantidade * ValorUnitario;
}