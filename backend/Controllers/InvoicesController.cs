using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Ecommerce.Api.Application.Interfaces;
using System.Security.Claims;

namespace Ecommerce.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class InvoicesController : ControllerBase
    {
        private readonly IInvoiceService _invoiceService;
        private readonly IOrderService _orderService;

        public InvoicesController(IInvoiceService invoiceService, IOrderService orderService)
        {
            _invoiceService = invoiceService;
            _orderService = orderService;
        }

        [Authorize]
        [HttpGet("{orderId}")]
        public async Task<IActionResult> GetInvoice(int orderId)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var order = await _orderService.GetOrderByIdAsync(orderId, userId);
            if (order == null)
            {
                return NotFound(new { message = "Order not found" });
            }

            var invoice = await _invoiceService.GetInvoiceByOrderIdAsync(orderId) ?? await _invoiceService.GenerateInvoiceAsync(orderId);
            return Ok(invoice);
        }

        [Authorize]
        [HttpGet("{orderId}/download")]
        public async Task<IActionResult> DownloadInvoice(int orderId)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var order = await _orderService.GetOrderByIdAsync(orderId, userId);
            if (order == null)
            {
                return NotFound(new { message = "Order not found" });
            }

            var invoice = await _invoiceService.GetInvoiceByOrderIdAsync(orderId) ?? await _invoiceService.GenerateInvoiceAsync(orderId);
            if (invoice == null)
            {
                return NotFound(new { message = "Invoice not found" });
            }

            var html = _invoiceService.BuildInvoiceHtml(invoice);
            return Content(html, "text/html");
        }
    }
}
