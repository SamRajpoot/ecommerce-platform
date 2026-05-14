using Ecommerce.Api.Application.Interfaces;
using Ecommerce.Api.Domain.Entities;
using Ecommerce.Api.Infrastructure.Data;
using Ecommerce.Api.Infrastructure.Services;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace Ecommerce.Api.Tests;

public class PaymentFlowTests
{
    [Fact]
    public async Task UpdatePaymentStatusAsync_CompletedPayment_UpdatesOrderAndGeneratesInvoice()
    {
        var options = new DbContextOptionsBuilder<EcommerceDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString("N"))
            .Options;

        await using var context = new EcommerceDbContext(options);
        await context.Database.EnsureCreatedAsync();

        var order = new Order
        {
            UserId = 1,
            OrderNumber = "ORD-1001",
            SubTotal = 100m,
            Tax = 10m,
            ShippingCost = 5m,
            TotalAmount = 115m,
            Status = "Pending",
            ShippingAddressLine1 = "1 Test St",
            ShippingCity = "Austin",
            ShippingState = "TX",
            ShippingZipCode = "73301",
            ShippingCountry = "US",
            BillingAddressLine1 = "1 Test St",
            BillingCity = "Austin",
            BillingState = "TX",
            BillingZipCode = "73301",
            BillingCountry = "US"
        };

        await context.Orders.AddAsync(order);
        await context.SaveChangesAsync();

        await context.Payments.AddAsync(new Payment
        {
            OrderId = order.Id,
            TransactionId = "pi_test_success",
            PaymentMethod = "Stripe",
            Status = "Pending",
            Amount = 115m
        });
        await context.SaveChangesAsync();

        IInvoiceService invoiceService = new InvoiceService(context);
        var configuration = new ConfigurationBuilder().AddInMemoryCollection().Build();
        var paymentService = new StripePaymentService(context, configuration, invoiceService);

        var result = await paymentService.UpdatePaymentStatusAsync("pi_test_success", "succeeded");

        result.Should().BeTrue();

        var updatedOrder = await context.Orders.FirstAsync(o => o.Id == order.Id);
        updatedOrder.Status.Should().Be("Confirmed");

        var updatedPayment = await context.Payments.FirstAsync(p => p.TransactionId == "pi_test_success");
        updatedPayment.Status.Should().Be("Completed");
        updatedPayment.ProcessedAt.Should().NotBeNull();

        var invoice = await context.Invoices.FirstOrDefaultAsync(i => i.OrderId == order.Id);
        invoice.Should().NotBeNull();
        invoice!.InvoiceNumber.Should().StartWith("INV-");

        var history = await context.OrderStatusHistory.Where(h => h.OrderId == order.Id).ToListAsync();
        history.Should().ContainSingle(item => item.Status == "Confirmed");
    }
}
