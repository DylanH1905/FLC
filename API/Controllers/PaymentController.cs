using API.Services.Auth;
using API.Services.Payment;
using AutoMapper;
using BusinessObjects;
using BusinessObjects.Common;
using BusinessObjects.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PayOS;
using PayOS.Models.V2.PaymentRequests;
using System.Data.Entity;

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


            var transaction = new Transaction()
            {
                Amount = request.Amount,
                Type = TransactionType.TOPUP,
                TransactionCode = $"TOPUP-{orderCode}",
                WalletId = wallet.Id,
            };

            var result = await _payOSService
                .CreatePaymentLink(
                    orderCode,
                    request.Amount,
                    request.Description
                );

            var qrImage = _payOSService.GetQrImage(result);

            return Ok(new
            {
                result,
                qrImage
            });
        }
    }
}
