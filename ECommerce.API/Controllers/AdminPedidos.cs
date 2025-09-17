using ECommerce.API.Data;
using ECommerce.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;

namespace ECommerce.API.Controllers;

[Route("api/admin/orders")]
[ApiController]
[Authorize(Roles = "Admin")]
public class AdminOrdersController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public AdminOrdersController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: api/admin/orders
    [HttpGet]
    public async Task<IActionResult> ObterPedidos()
    {
        var pedidos = await _context.Pedidos
            .Include(o => o.Itens)
            .ThenInclude(i => i.Produto)
            .ToListAsync();

        return Ok(pedidos);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetPedidosById(int id)
    {
        var order = await _context.Pedidos
            .Include(o => o.Itens)
            .ThenInclude(i => i.Produto)
            .FirstOrDefaultAsync(o => o.Id == id);

        if (order == null)
            return NotFound("Pedido não encontrado.");

        return Ok(order);
    }

    [HttpPut("{id}/status")]
    public async Task<IActionResult> AtualizarPedidos(int id, [FromBody] string status)
    {
        var order = await _context.Pedidos.FindAsync(id);
        if (order == null)
            return NotFound("Pedido não encontrado.");

        // valida status
        var allowedStatuses = new[] { "Pendente", "Pago", "Enviado", "Concluído" };
        if (!allowedStatuses.Contains(status))
            return BadRequest($"Status inválido. Permitidos: {string.Join(", ", allowedStatuses)}");

        order.Status = status;
        await _context.SaveChangesAsync();

        return Ok(new { order.Id, order.Status });
    }
}
