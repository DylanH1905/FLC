using BusinessObjects.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Client.Controllers
{
    [Authorize]
    [Route("payment")]
    public class PaymentController : BaseController
    {
        public PaymentController(IHttpClientFactory factory) : base(factory)
        {
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] CreatePaymentRequest request)
        {
            try
            {
                if (request == null)
                {
                    return BadRequest(new { message = "Invalid payment request." });
                }

                if (request.Amount <= 0)
                {
                    return BadRequest(new { message = "Amount must be greater than 0." });
                }

                var payload = new CreatePaymentRequest
                {
                    Amount = request.Amount,
                    Description = request.Description
                };

                var response = await PostAsync<CreatePaymentRequest, object>("api/payment/create", payload);

                return Json(response ?? new { });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
