using ECommerce.API.Data;
using ECommerce.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace ECommerce.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Cliente")]
public class CarrinhoController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public CarrinhoController(ApplicationDbContext context)
    {
        _context = context;
    }

    private string GetUserId() =>
        User.FindFirstValue(ClaimTypes.NameIdentifier);

    [HttpGet]
    public async Task<ActionResult<IEnumerable<CarrinhoItem>>> GetCarrinho()
    {
        var userId = GetUserId();
        var itens = await _context.CarrinhoItens
            .Include(c => c.Produto)
            .Where(c => c.UserId == userId)
            .ToListAsync();

        return Ok(itens);
    }

    [HttpPost("add")]
    public async Task<IActionResult> AddItem(int produtoId, int quantidade = 1)
    {
        var userId = GetUserId();

        var produto = await _context.Produtos.FindAsync(produtoId);
        if (produto == null) return NotFound("Produto não encontrado.");

        var itemExistente = await _context.CarrinhoItens
            .FirstOrDefaultAsync(c => c.UserId == userId && c.ProdutoId == produtoId);

        if (itemExistente != null)
        {
            itemExistente.Quantidade += quantidade;
        }
        else
        {
            var item = new CarrinhoItem
            {
                UserId = userId,
                ProdutoId = produtoId,
                Quantidade = quantidade
            };
            _context.CarrinhoItens.Add(item);
        }

        await _context.SaveChangesAsync();
        return Ok("Item adicionado ao carrinho.");
    }

    [HttpPost("remove")]
    public async Task<IActionResult> RemoveItem(int produtoId)
    {
        var userId = GetUserId();

        var item = await _context.CarrinhoItens
            .FirstOrDefaultAsync(c => c.UserId == userId && c.ProdutoId == produtoId);

        if (item == null) return NotFound("Item não encontrado no carrinho.");

        _context.CarrinhoItens.Remove(item);
        await _context.SaveChangesAsync();

        return Ok("Item removido do carrinho.");
    }

    [HttpDelete("clear")]
    public async Task<IActionResult> ClearCarrinho()
    {
        var userId = GetUserId();

        var itens = _context.CarrinhoItens.Where(c => c.UserId == userId);
        _context.CarrinhoItens.RemoveRange(itens);

        await _context.SaveChangesAsync();
        return Ok("Carrinho limpo.");
    }
}
