using Microsoft.AspNetCore.Mvc;
using ServiceManagementAPI.Services;
using System.ComponentModel.DataAnnotations;

namespace ServiceManagementAPI.Controllers
{
    [ApiController]
    [Route("api/test-email")]
    public class EmailTestController:ControllerBase
    {

      
            private readonly EmailService _emailService;
            private readonly IHostEnvironment _environment;

            public EmailTestController(
                EmailService emailService,
                IHostEnvironment environment)
            {
                _emailService = emailService;
                _environment = environment;
            }

            [HttpPost]
            public async Task<IActionResult> SendTestEmail(
                [FromBody] TestEmailRequest request)
            {
                // This endpoint must not be available in production.
                if (!_environment.IsDevelopment())
                {
                    return NotFound();
                }

                await _emailService.SendEmailAsync(
                    request.Email,
                    "Service Management - Email Test",
                    "Email configuration is working successfully.");

                return Ok(new
                {
                    message = "Test email sent successfully."
                });
            }
        }

        public class TestEmailRequest
        {
            [Required]
            [EmailAddress]
            public string Email { get; set; } = string.Empty;
        }
    }

