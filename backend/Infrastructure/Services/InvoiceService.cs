using Ecommerce.Api.Application.DTOs;
using Ecommerce.Api.Application.Interfaces;
using Ecommerce.Api.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Ecommerce.Api.Domain.Entities;

namespace Ecommerce.Api.Infrastructure.Services
{
    public class InvoiceService : IInvoiceService
    {
        private readonly EcommerceDbContext _context;

        public InvoiceService(EcommerceDbContext context)
        {
            _context = context;
        }

        public async Task<InvoiceResponse?> GenerateInvoiceAsync(int orderId)
        {
            var order = await _context.Orders
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                .Include(o => o.Invoice)
                .FirstOrDefaultAsync(o => o.Id == orderId && !o.IsDeleted);

            if (order == null)
            {
                return null;
            }

            if (order.Invoice != null)
            {
                return MapInvoice(order, order.Invoice);
            }

            var invoice = new Invoice
            {
                OrderId = order.Id,
                InvoiceNumber = $"INV-{DateTime.UtcNow:yyyyMMddHHmmss}-{order.Id}",
                IssueDate = DateTime.UtcNow,
                DueDate = DateTime.UtcNow.AddDays(7),
                SubTotal = order.SubTotal,
                Tax = order.Tax,
                ShippingCost = order.ShippingCost,
                TotalAmount = order.TotalAmount,
                BillingName = $"{order.BillingAddressLine1}",
                BillingAddressLine1 = order.BillingAddressLine1,
                BillingAddressLine2 = order.BillingAddressLine2,
                BillingCity = order.BillingCity,
                BillingState = order.BillingState,
                BillingZipCode = order.BillingZipCode,
                BillingCountry = order.BillingCountry,
                Status = "Generated"
            };

            await _context.Invoices.AddAsync(invoice);
            await _context.SaveChangesAsync();

            return MapInvoice(order, invoice);
        }

        public async Task<InvoiceResponse?> GetInvoiceByOrderIdAsync(int orderId)
        {
            var order = await _context.Orders
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                .Include(o => o.Invoice)
                .FirstOrDefaultAsync(o => o.Id == orderId && !o.IsDeleted);

            if (order == null || order.Invoice == null)
            {
                return null;
            }

            return MapInvoice(order, order.Invoice);
        }

        public string BuildInvoiceHtml(InvoiceResponse invoice)
        {
            var rows = string.Join("", invoice.Items.Select(item => $@"
                <tr>
                    <td>{item.ProductName}</td>
                    <td>{item.Quantity}</td>
                    <td>{item.UnitPrice:C}</td>
                    <td>{item.LineTotal:C}</td>
                </tr>"));

            return $@"
<!doctype html>
<html>
<head>
  <meta charset='utf-8' />
  <title>Invoice {invoice.InvoiceNumber}</title>
  <style>
    body {{ font-family: Arial, sans-serif; margin: 40px; color: #111827; }}
    .header {{ display:flex; justify-content:space-between; align-items:flex-start; margin-bottom:24px; }}
    .card {{ border:1px solid #e5e7eb; border-radius:12px; padding:20px; margin-bottom:20px; }}
    table {{ width:100%; border-collapse:collapse; }}
    th, td {{ text-align:left; border-bottom:1px solid #e5e7eb; padding:12px 8px; }}
    th {{ background:#f9fafb; }}
    .totals {{ margin-top:16px; text-align:right; }}
  </style>
</head>
<body>
  <div class='header'>
    <div>
      <h1>Invoice</h1>
      <p>{invoice.InvoiceNumber}</p>
    </div>
    <div>
      <p><strong>Issue Date:</strong> {invoice.IssueDate:yyyy-MM-dd}</p>
      <p><strong>Due Date:</strong> {invoice.DueDate:yyyy-MM-dd}</p>
    </div>
  </div>

  <div class='card'>
    <h3>Billing Details</h3>
    <p>{invoice.BillingName}</p>
    <p>{invoice.BillingAddressLine1} {invoice.BillingAddressLine2}</p>
    <p>{invoice.BillingCity}, {invoice.BillingState} {invoice.BillingZipCode}</p>
    <p>{invoice.BillingCountry}</p>
  </div>

  <table>
    <thead>
      <tr>
        <th>Product</th>
        <th>Qty</th>
        <th>Unit Price</th>
        <th>Total</th>
      </tr>
    </thead>
    <tbody>
      {rows}
    </tbody>
  </table>

  <div class='totals'>
    <p>Subtotal: {invoice.SubTotal:C}</p>
    <p>Tax: {invoice.Tax:C}</p>
    <p>Shipping: {invoice.ShippingCost:C}</p>
    <p><strong>Total: {invoice.TotalAmount:C}</strong></p>
  </div>
</body>
</html>";
        }

        private static InvoiceResponse MapInvoice(Order order, Invoice invoice)
        {
            return new InvoiceResponse
            {
                Id = invoice.Id,
                OrderId = invoice.OrderId,
                InvoiceNumber = invoice.InvoiceNumber,
                IssueDate = invoice.IssueDate,
                DueDate = invoice.DueDate,
                SubTotal = invoice.SubTotal,
                Tax = invoice.Tax,
                ShippingCost = invoice.ShippingCost,
                TotalAmount = invoice.TotalAmount,
                BillingName = invoice.BillingName,
                BillingAddressLine1 = invoice.BillingAddressLine1,
                BillingAddressLine2 = invoice.BillingAddressLine2,
                BillingCity = invoice.BillingCity,
                BillingState = invoice.BillingState,
                BillingZipCode = invoice.BillingZipCode,
                BillingCountry = invoice.BillingCountry,
                Status = invoice.Status,
                PdfUrl = invoice.PdfUrl,
                Items = order.OrderItems.Select(item => new InvoiceItemResponse
                {
                    ProductId = item.ProductId,
                    ProductName = item.Product?.Name ?? string.Empty,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice,
                    LineTotal = item.LineTotal
                }).ToList()
            };
        }
    }
}
