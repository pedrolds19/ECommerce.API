namespace ECommerce.API.Models;

public class Pedido
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public DateTime HrPedido { get; set; } = DateTime.UtcNow;
    public decimal PrecoTotal { get; set; }
    public string Status { get; set; } = "Pendente";

    public List<ItemPedido> Itens { get; set; } = new();
}
