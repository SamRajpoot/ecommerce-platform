using Ecommerce.Api.Application.DTOs;

namespace Ecommerce.Api.Application.Interfaces
{
    public interface IInvoiceService
    {
        Task<InvoiceResponse?> GenerateInvoiceAsync(int orderId);
        Task<InvoiceResponse?> GetInvoiceByOrderIdAsync(int orderId);
        string BuildInvoiceHtml(InvoiceResponse invoice);
    }
}
