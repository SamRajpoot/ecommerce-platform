using Ecommerce.Api.Application.DTOs;
using Ecommerce.Api.Application.Interfaces;
using Ecommerce.Api.Controllers;
using Ecommerce.Api.Domain.Entities;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;

namespace Ecommerce.Api.Tests;

public class PaymentsControllerTests
{
    [Fact]
    public async Task CreatePayment_ReturnsStripeSession_WhenOrderExists()
    {
        var paymentService = new FakePaymentService();
        var orderService = new FakeOrderService();
        var configuration = new ConfigurationBuilder().AddInMemoryCollection().Build();
        var controller = new PaymentsController(paymentService, orderService, configuration);
        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                User = TestPrincipalFactory.CreateCustomerPrincipal(42)
            }
        };

        var result = await controller.CreatePayment(99);

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        var payload = ok.Value.Should().BeOfType<StripePaymentSessionResponse>().Subject;
        payload.PaymentIntentId.Should().Be("pi_fake_123");
        payload.ClientSecret.Should().Be("secret_fake_123");
        paymentService.RequestedOrderId.Should().Be(99);
    }

    private sealed class FakePaymentService : IPaymentService
    {
        public int RequestedOrderId { get; private set; }

        public Task<StripePaymentSessionResponse?> CreatePaymentSessionAsync(int orderId, decimal amount, string currency = "usd")
        {
            RequestedOrderId = orderId;
            return Task.FromResult<StripePaymentSessionResponse?>(new StripePaymentSessionResponse
            {
                PaymentId = 7,
                OrderId = orderId,
                PaymentIntentId = "pi_fake_123",
                ClientSecret = "secret_fake_123",
                PublishableKey = "pk_test_fake",
                Amount = amount,
                Currency = currency,
                Status = "requires_payment_method"
            });
        }

        public Task<bool> UpdatePaymentStatusAsync(string transactionId, string status, string? failureReason = null)
        {
            return Task.FromResult(true);
        }
    }

    private sealed class FakeOrderService : IOrderService
    {
        public Task<Order> PlaceOrderAsync(int userId, IEnumerable<CartItem> cartItems, string currency = "usd")
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<Order>> GetOrdersByUserAsync(int userId)
        {
            throw new NotImplementedException();
        }

        public Task<Order?> GetOrderByIdAsync(int orderId, int userId)
        {
            return Task.FromResult<Order?>(new Order
            {
                Id = orderId,
                UserId = userId,
                TotalAmount = 115m,
                Status = "Pending"
            });
        }

        public Task<IEnumerable<OrderStatusHistory>> GetOrderHistoryAsync(int orderId, int userId)
        {
            throw new NotImplementedException();
        }

        public Task<Order?> UpdateOrderStatusAsync(int orderId, string status, string? note = null, int? changedByUserId = null, string? changedByName = null)
        {
            throw new NotImplementedException();
        }
    }
}
