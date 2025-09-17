using ECommerce.API.Data;
using ECommerce.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace ECommerce.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize] 
public class PedidoController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public PedidoController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpPost("fazer-pedido")]
    public async Task<IActionResult> FazerPedido()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        var carrinhoItens = await _context.CarrinhoItens
            .Include(c => c.Produto)
            .Where(c => c.UserId == userId)
            .ToListAsync();

        if (!carrinhoItens.Any())
            return BadRequest("Carrinho está vazio.");

        var pedido = new Pedido
        {
            UserId = userId,
            HrPedido = DateTime.UtcNow,
            Status = "Pendente",
            PrecoTotal = carrinhoItens.Sum(c => c.Produto.Preco * c.Quantidade)
        };

        foreach (var item in carrinhoItens)
        {
            pedido.Itens.Add(new ItemPedido
            {
                ProdutoId = item.ProdutoId,
                Quantidade = item.Quantidade,
                Preco = item.Produto.Preco
            });
        }

        _context.Pedidos.Add(pedido);

        _context.CarrinhoItens.RemoveRange(carrinhoItens);

        await _context.SaveChangesAsync();

        return Ok(new
        {
            Message = "Pedido realizado com sucesso!",
            PedidoId = pedido.Id,
            pedido.PrecoTotal,
            pedido.Status
        });
    }

 
    [HttpGet("meus-pedidos")]
    public async Task<IActionResult> MeusPedidos()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        var pedidos = await _context.Pedidos
            .Include(o => o.Itens)
            .ThenInclude(i => i.Produto)
            .Where(o => o.UserId == userId)
            .ToListAsync();

        return Ok(pedidos);
    }
}
