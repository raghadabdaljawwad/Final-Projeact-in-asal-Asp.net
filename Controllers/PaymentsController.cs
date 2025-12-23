using ECOMMERCESYSTEMAPI.Models;
using ECOMMERCESYSTEMAPI.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ECOMMERCESYSTEMAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PaymentsController : ControllerBase
{
    private readonly IPaymentService _paymentService;

    public PaymentsController(IPaymentService paymentService) => _paymentService = paymentService;

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _paymentService.GetAllPaymentsAsync());

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var payment = await _paymentService.GetPaymentByIdAsync(id);
        if (payment == null) return NotFound();
        return Ok(payment);
    }

    [HttpPost]
    public async Task<IActionResult> Create(PaymentTransaction payment)
    {
        await _paymentService.AddPaymentAsync(payment);
        return CreatedAtAction(nameof(GetById), new { id = payment.Id }, payment);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, PaymentTransaction payment)
    {
        if (id != payment.Id) return BadRequest();
        await _paymentService.UpdatePaymentAsync(payment);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _paymentService.DeletePaymentAsync(id);
        return NoContent();
    }
}
