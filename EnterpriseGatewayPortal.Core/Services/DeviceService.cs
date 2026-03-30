using EnterpriseGatewayPortal.Core.Domain.Services;
using EnterpriseGatewayPortal.Core.Domain.Services.Communication;
using EnterpriseGatewayPortal.Core.DTOs;
using EnterpriseGatewayPortal.Core.Utilities;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Net;

namespace EnterpriseGatewayPortal.Core.Services
{
    public class DeviceService : IDeviceService
    {
        public readonly ILogger<DeviceService> _logger;
        private readonly HttpClient _client;
        private readonly IWebHostEnvironment _webHostEnvironment;
        public DeviceService(ILogger<DeviceService> logger, IConfiguration configuration,
            HttpClient httpClient,
            IWebHostEnvironment webHostEnvironment)
        {
            _logger = logger;
            _client = httpClient;
            httpClient.BaseAddress = new Uri(configuration["APIServiceLocations:DeviceServiceBaseAddress"]!);
            _webHostEnvironment = webHostEnvironment;
        }
        public async Task<ServiceResult> CheckStatus(string deviceId, string clientId)
        {
            try
            {
                string url = $"organization/api/get/deviceid/{clientId}";
                var response = await _client.GetAsync(url);

                if (response.StatusCode != HttpStatusCode.OK)
                    return null;

                var json = await response.Content.ReadAsStringAsync();
                APIResponse apiResponse = JsonConvert.DeserializeObject<APIResponse>(json);

                if (!apiResponse.Success)
                {
                    _logger.LogError(apiResponse.Message);
                    return null;
                }

                var deviceIdList = JsonConvert.DeserializeObject<List<string>>
                    (JArray.FromObject(apiResponse.Result).ToString())!;

                if (deviceIdList.Count == 0 || deviceIdList.Contains(deviceId))
                    return new ServiceResult(true, "success");

                return new ServiceResult("Device not Registered");
            }
            catch (Exception ex)
            {
                return new ServiceResult(ex.Message);
            }
        }
        public async Task<ServiceResult> CheckLicence(string clientId, string type)
        {
            try
            {
                string url = $"SignatureWebService/api/digital/signature/get/active/license/status?clientId={clientId}&type={type}";
                var response = _client.GetAsync(url).Result;
                if (response.StatusCode == HttpStatusCode.OK)
                {
                    APIResponse apiResponse = JsonConvert.DeserializeObject<APIResponse>(await response.Content.ReadAsStringAsync());
                    if (apiResponse.Success)
                    {
                        return new ServiceResult(true, "success");
                    }
                    else
                    {
                        _logger.LogError(apiResponse.Message);
                        return new ServiceResult(apiResponse.Message);
                    }
                }
                else
                {
                    return new ServiceResult("Internal Error");
                }
            }
            catch (Exception ex)
            {
                return new ServiceResult(ex.Message);
            }
        }
        public async Task<ServiceResult> ActiveLicence(string clientId, string type)
        {
            try
            {
                string url = $"SignatureWebService/api/digital/signature/get/activate/license?clientId={clientId}&type={type}";
                var response = _client.PostAsync(url, null).Result;
                if (response.StatusCode == HttpStatusCode.OK)
                {
                    APIResponse apiResponse = JsonConvert.DeserializeObject<APIResponse>(await response.Content.ReadAsStringAsync());
                    if (apiResponse.Success)
                    {
                        return new ServiceResult(true, "success");
                    }
                    else
                    {
                        _logger.LogError(apiResponse.Message);
                        return new ServiceResult("Licence is not Active");
                    }
                }
                else
                {
                    return new ServiceResult("Internal Error");
                }
            }
            catch (Exception ex)
            {
                return new ServiceResult(ex.Message);
            }
        }

        public Task<ServiceResult> ReadLicence()
        {
            try
            {
                string fileName = "license.txt";
                string webRootPath = _webHostEnvironment.WebRootPath;
                string licenseFolderPath = Path.Combine(webRootPath, "License");
                string filePath = Path.Combine(licenseFolderPath, fileName);
                string encryptedText = "";
                string infoMessage = $"Read License File From Path:{fileName}";
                _logger.LogInformation(infoMessage);
                if (File.Exists(filePath))
                {
                    encryptedText = File.ReadAllText(filePath);
                }
                else
                {
                    _logger.LogError("File Not Found");
                    return Task.FromResult(new ServiceResult("File Not Found"));
                }
                infoMessage = $"Encrypted Text: {encryptedText}";
                _logger.LogInformation(infoMessage);
                var decryptedText = PKIMethods.PKIDecryptSecureWireData(encryptedText);
                var licenseDTO = JsonConvert.DeserializeObject<LicenceDTO>(decryptedText);
                if (licenseDTO == null)
                {
                    _logger.LogError("Failed to deserialize licence details");
                    return Task.FromResult(new ServiceResult("Failed to get Licence Details"));
                }
                return Task.FromResult(new ServiceResult(true, "Successfully Fetched", licenseDTO));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
                return Task.FromResult(new ServiceResult("Failed to get Licence Details"));
            }
        }

    }
}

