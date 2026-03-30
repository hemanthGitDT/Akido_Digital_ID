using EnterpriseGatewayPortal.Core.Domain.Services;
using EnterpriseGatewayPortal.Core.Domain.Services.Communication;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using System.Net;
using System.Text;

namespace EnterpriseGatewayPortal.Core.Services
{
    public class EmailSender : IEmailSender
    {
        private readonly ILogger<EmailSender> _logger;
        private readonly HttpClient _client;
        public EmailSender(
            ILogger<EmailSender> logger,
            HttpClient httpClient,
            IConfiguration configuration)
        {
            _logger = logger;
            httpClient.BaseAddress = new Uri(configuration["APIServiceLocations:NotificationServiceBaseAddress"]!);
            httpClient.DefaultRequestHeaders.Add("Accept", "application/json");
            _client = httpClient;
        }
        public async Task<int> SendEmail(Message message)
        {
            string errorMessage;
            try
            {
                List<string> emails = message.To.Select(m => m.Address).ToList();
                EmailDto emailDto = new EmailDto
                {
                    To = emails,
                    Subject = message.Subject,
                    Content = message.Content
                };
                string json = JsonConvert.SerializeObject(emailDto,
                    new JsonSerializerSettings { ContractResolver = new CamelCasePropertyNamesContractResolver() });
                StringContent content = new StringContent(json, Encoding.UTF8, "application/json");

                HttpResponseMessage response = await _client.PostAsync("api/email/send-email", content);
                if (response.StatusCode == HttpStatusCode.OK)
                {
                    APIResponse apiResponse = JsonConvert.DeserializeObject<APIResponse>(await response.Content.ReadAsStringAsync());
                    if (apiResponse.Success)
                    {
                        return 0;
                    }
                    else
                    {
                        _logger.LogError(apiResponse.Message);
                        return -1;
                    }
                }
                else
                {
                    errorMessage = $"The request with URI={response.RequestMessage.RequestUri} failed with status code={response.StatusCode}";
                    _logger.LogError(errorMessage);
                    return -1;
                }
            }
            catch (Exception ex)
            {
                errorMessage = $"Unexpected error: {ex}";
                _logger.LogError(ex, errorMessage);
                return -1;
            }
        }
    }
}
