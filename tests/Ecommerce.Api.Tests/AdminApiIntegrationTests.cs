using Ecommerce.Api.Domain.Entities;
using Ecommerce.Api.Infrastructure.Data;
using FluentAssertions;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Net.Http.Json;

namespace Ecommerce.Api.Tests;

public class AdminApiIntegrationTests : IAsyncLifetime
{
    private readonly TestWebApplicationFactory _factory = new();

    public async Task InitializeAsync()
    {
        using var scope = _factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<EcommerceDbContext>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<User>>();

        await context.Database.EnsureCreatedAsync();

        var admin = new User
        {
            UserName = "admin@test.local",
            Email = "admin@test.local",
            FirstName = "Admin",
            LastName = "User",
            EmailConfirmed = true
        };

        var customer = new User
        {
            UserName = "customer@test.local",
            Email = "customer@test.local",
            FirstName = "Customer",
            LastName = "User",
            EmailConfirmed = true
        };

        await userManager.CreateAsync(admin, "Password123!");
        await userManager.CreateAsync(customer, "Password123!");

        var category = new Category
        {
            Name = "Electronics",
            Description = "Seed category"
        };

        await context.Categories.AddAsync(category);
        await context.SaveChangesAsync();

        var product = new Product
        {
            Name = "Seed Phone",
            Description = "Seed product",
            Price = 50m,
            StockQuantity = 10,
            SKU = "SKU-SEED-1",
            Brand = "SeedCo",
            CategoryId = category.Id
        };

        await context.Products.AddAsync(product);
        await context.SaveChangesAsync();

        var order = new Order
        {
            UserId = customer.Id,
            OrderNumber = "ORD-ADMIN-1",
            SubTotal = 100m,
            Tax = 10m,
            ShippingCost = 5m,
            TotalAmount = 115m,
            Status = "Pending",
            ShippingAddressLine1 = "1 Admin Rd",
            ShippingCity = "Austin",
            ShippingState = "TX",
            ShippingZipCode = "73301",
            ShippingCountry = "US",
            BillingAddressLine1 = "1 Admin Rd",
            BillingCity = "Austin",
            BillingState = "TX",
            BillingZipCode = "73301",
            BillingCountry = "US"
        };

        await context.Orders.AddAsync(order);
        await context.SaveChangesAsync();

        await context.OrderItems.AddAsync(new OrderItem
        {
            OrderId = order.Id,
            ProductId = product.Id,
            Quantity = 2,
            UnitPrice = 50m,
            LineTotal = 100m
        });
        await context.SaveChangesAsync();
    }

    public Task DisposeAsync()
    {
        _factory.Dispose();
        return Task.CompletedTask;
    }

    [Fact]
    public async Task Dashboard_ReturnsSeededMetrics()
    {
        var client = _factory.CreateClient();
        client.DefaultRequestHeaders.Add("X-Test-Role", "Admin");
        client.DefaultRequestHeaders.Add("X-Test-UserId", "1");
        client.DefaultRequestHeaders.Add("X-Test-Name", "Admin User");
        client.DefaultRequestHeaders.Add("X-Test-Email", "admin@test.local");

        var response = await client.GetAsync("/api/admin/dashboard");

        response.EnsureSuccessStatusCode();
        var payload = await response.Content.ReadFromJsonAsync<AdminDashboardDto>();
        payload.Should().NotBeNull();
        payload!.TotalUsers.Should().Be(2);
        payload.TotalOrders.Should().Be(1);
        payload.Revenue.Should().Be(115m);
    }

    [Fact]
    public async Task UpdatingOrderStatus_CreatesHistoryAndInvoice()
    {
        var client = _factory.CreateClient();
        client.DefaultRequestHeaders.Add("X-Test-Role", "Admin");
        client.DefaultRequestHeaders.Add("X-Test-UserId", "1");
        client.DefaultRequestHeaders.Add("X-Test-Name", "Admin User");
        client.DefaultRequestHeaders.Add("X-Test-Email", "admin@test.local");

        var orderId = await GetSeededOrderIdAsync();
        var response = await client.PutAsJsonAsync($"/api/admin/orders/{orderId}/status", new
        {
            status = "Delivered",
            note = "Order completed"
        });

        response.EnsureSuccessStatusCode();

        using var scope = _factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<EcommerceDbContext>();
        var order = await context.Orders.FirstAsync(o => o.Id == orderId);
        var history = await context.OrderStatusHistory.Where(h => h.OrderId == orderId).ToListAsync();
        var invoice = await context.Invoices.FirstOrDefaultAsync(i => i.OrderId == orderId);

        order.Status.Should().Be("Delivered");
        history.Should().Contain(h => h.Status == "Delivered");
        invoice.Should().NotBeNull();
    }

    private async Task<int> GetSeededOrderIdAsync()
    {
        using var scope = _factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<EcommerceDbContext>();
        return await context.Orders.Select(o => o.Id).FirstAsync();
    }

    private sealed class AdminDashboardDto
    {
        public int TotalUsers { get; set; }
        public int TotalOrders { get; set; }
        public decimal Revenue { get; set; }
    }
}
