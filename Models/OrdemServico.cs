namespace GestaoServicos.Api.Models;

public class OrdemServico
{
    private List<ItemOrcamento> itens = new();

    public int Id { get; set; }
    public int ClienteId { get; set; }
    public Cliente? Cliente { get; set; }
    public string Defeito { get; set; } = "";
    public string Status { get; set; } = "Aberta";
    public DateTime DataAbertura { get; set; } = DateTime.UtcNow;
    public List<ItemOrcamento> Itens { get => itens; set => itens = value; }
    public decimal Total => Itens.Sum(i => i.Subtotal);
}