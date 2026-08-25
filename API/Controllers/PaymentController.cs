using API.Services.Auth;
using API.Services.Payment;
using AutoMapper;
using BusinessObjects;
using BusinessObjects.Common;
using BusinessObjects.Enums;
using BusinessObjects.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PayOS;
using PayOS.Models.V2.PaymentRequests;

namespace API.Controllers
{
    [ApiController]
    [Route("api/payment")]
    public class PaymentController : BaseController
    {
        private readonly IPayOSService _payOSService;

        public PaymentController(AppDbContext context, IMapper mapper, IUserService user, IPayOSService payOSService) : base(context, mapper, user)
        {
            _payOSService = payOSService;
        }


        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] CreatePaymentRequest request)
        {
            var wallet = await _context.Wallets.Where(w => w.UserId == _user.UserId).FirstAsync();

            if (wallet == null)
            {
                return NotFound();
            }

            var orderCode = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();

            var result = await _payOSService
                .CreatePaymentLink(
                    orderCode,
                    request.Amount,
                    $"TOPUP-{orderCode}"
                );

            var qrImage = _payOSService.GetQrImage(result);

            var payment = new Payment()
            {
                Amount = request.Amount,
                CheckoutUrl = result.CheckoutUrl,
                OrderCode = orderCode,
                TransactionCode = $"TOPUP-{orderCode}",
                PaymentMethod = "PayOS", // Quản lý Method sau
                Status = PaymentStatus.PENDING,
                UserId = _user.UserId,
            };


            _context.Payments.Add(payment);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                result,
                qrImage
            });
        }
    }
}
