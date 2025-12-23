using ECOMMERCESYSTEMAPI.Models;
using ECOMMERCESYSTEMAPI.Repositories.Interfaces;
using ECOMMERCESYSTEMAPI.Services.Interfaces;

namespace ECOMMERCESYSTEMAPI.Services;

public class PaymentService : IPaymentService
{
    private readonly IPaymentRepository _paymentRepository;

    public PaymentService(IPaymentRepository paymentRepository) => _paymentRepository = paymentRepository;

    public async Task<List<PaymentTransaction>> GetAllPaymentsAsync() => await _paymentRepository.GetAllAsync();
    public async Task<PaymentTransaction?> GetPaymentByIdAsync(int id) => await _paymentRepository.GetByIdAsync(id);
    public async Task AddPaymentAsync(PaymentTransaction payment) => await _paymentRepository.AddAsync(payment);
    public async Task UpdatePaymentAsync(PaymentTransaction payment) => await _paymentRepository.UpdateAsync(payment);
    public async Task DeletePaymentAsync(int id) => await _paymentRepository.DeleteAsync(id);
}
