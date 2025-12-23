using ECOMMERCESYSTEMAPI.Data;
using ECOMMERCESYSTEMAPI.Models;
using ECOMMERCESYSTEMAPI.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ECOMMERCESYSTEMAPI.Repositories;

public class PaymentRepository : IPaymentRepository
{
    private readonly AppDbContext _context;

    public PaymentRepository(AppDbContext context) => _context = context;

    public async Task<List<PaymentTransaction>> GetAllAsync() =>
        await _context.Payments.Include(p => p.Order).ToListAsync();

    public async Task<PaymentTransaction?> GetByIdAsync(int id) =>
        await _context.Payments.Include(p => p.Order).FirstOrDefaultAsync(p => p.Id == id);

    public async Task AddAsync(PaymentTransaction payment)
    {
        _context.Payments.Add(payment);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(PaymentTransaction payment)
    {
        _context.Payments.Update(payment);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var payment = await _context.Payments.FindAsync(id);
        if (payment != null)
        {
            _context.Payments.Remove(payment);
            await _context.SaveChangesAsync();
        }
    }
}
