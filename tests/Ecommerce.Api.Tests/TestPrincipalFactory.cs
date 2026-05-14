using System.Security.Claims;

namespace Ecommerce.Api.Tests;

public static class TestPrincipalFactory
{
    public static ClaimsPrincipal CreateCustomerPrincipal(int userId)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, userId.ToString()),
            new(ClaimTypes.Name, "Test Customer"),
            new(ClaimTypes.Email, "customer@test.local"),
            new(ClaimTypes.Role, "Customer")
        };

        return new ClaimsPrincipal(new ClaimsIdentity(claims, TestAuthHandler.SchemeName));
    }
}
