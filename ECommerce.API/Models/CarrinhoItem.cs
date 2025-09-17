namespace ECommerce.API.Models;

public class CarrinhoItem
{
    public int Id { get; set; }
    public string UserId { get; set; }
    public int ProdutoId { get; set; }
    public int Quantidade { get; set; }

    public Produto Produto { get; set; }
}
