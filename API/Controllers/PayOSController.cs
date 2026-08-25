using API.Configurations;
using API.Helpers;
using API.Queues;
using API.Services.Auth;
using AutoMapper;
using BusinessObjects;
using BusinessObjects.Common;
using BusinessObjects.Enums;
using BusinessObjects.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using NuGet.Configuration;
using PayOS.Models.Webhooks;
using System.Text.Json;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace API.Controllers
{
    [Route("api/payos")]
    [ApiController]
    public class PayOSController : BaseController
    {

        private readonly PayOSSettings _settings;
        private readonly ILogger<PayOSController> _logger;
        private readonly IPaymentWebhookQueue _queue;

        public PayOSController(AppDbContext context, IMapper mapper, IUserService user, IOptions<PayOSSettings> settings, ILogger<PayOSController> logger, IPaymentWebhookQueue queue) : base(context, mapper, user)
        {
            _settings = settings.Value;
            _logger = logger;
            _queue = queue;
        }

        [HttpPost("webhook")]
        public async Task<IActionResult> Webhook([FromBody] JsonElement body)
        {
            try
            {
                _logger.LogInformation(
                    "PayOS webhook received: {body}",
                    body.GetRawText()
                );

                if (!body.TryGetProperty(
                        "data",
                        out var dataElement) ||
                    !body.TryGetProperty(
                        "signature",
                        out var signatureElement))
                {
                    return BadRequest("Invalid payload");
                }

                var signature =
                    signatureElement.GetString() ?? "";

                var isValid = PayOSSignatureHelper.Verify(dataElement, signature, _settings.ChecksumKey);

                if (!isValid)
                {
                    _logger.LogWarning("Invalid PayOS signature");

                    return Unauthorized();
                }

                var webhookData =
                    JsonSerializer.Deserialize<PayOSWebhookData>(
                        dataElement.GetRawText(),
                        new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        }
                    );

                if (webhookData == null)
                {
                    return BadRequest(
                        "Cannot parse payment data"
                    );
                }

                await _queue.EnqueueAsync(webhookData);

                _logger.LogInformation(
                    "PayOS webhook queued. OrderCode: {OrderCode}",
                    webhookData.orderCode
                );

                return Ok(new
                {
                    success = true
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error receiving PayOS webhook"
                );

                return StatusCode(500);
            }
        }

        [HttpGet("webhook")]
        public string Ping()
        {
            return "Oke";
        }
    }
}
