using EnterpriseGatewayPortal.Core.Domain.Models;
using EnterpriseGatewayPortal.Core.Domain.Services;
using EnterpriseGatewayPortal.Core.Domain.Services.Communication;
using EnterpriseGatewayPortal.Core.DTOs;
using EnterpriseGatewayPortal.Web.Constants;
using EnterpriseGatewayPortal.Web.Enums;
using EnterpriseGatewayPortal.Web.Models;
using EnterpriseGatewayPortal.Web.Models.Clients;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Text;
using ClientsEditViewModel = EnterpriseGatewayPortal.Core.DTOs.ClientsEditViewModel;

namespace EnterpriseGatewayPortal.Web.Controllers
{
    [Authorize]
    public class ClientsController : BaseController
    {
        private readonly IClientService _clientService;
        private readonly ILocalClientService _localClientService;
        private readonly IConfiguration _configuration;

        public ClientsController(IAdminLogService adminLogService,
            IClientService clientService,
            ILocalClientService localClientService,
            IConfiguration configuration) : base(adminLogService)
        {
            _clientService = clientService;
            _localClientService = localClientService;
            _configuration = configuration;
        }
        public IActionResult Index()
        {
            return View();
        }

        string getCertificate(IFormFile file)
        {
            var result = new StringBuilder();
            using (var reader = new StreamReader(file.OpenReadStream()))
            {
                while (reader.Peek() >= 0)
                    result.AppendLine(reader.ReadLine());
            }

            return result.ToString().Replace("\r", "");
        }
        public async Task<IActionResult> List()
        {
            //var response=await _clientService.getList();
            var response = await _localClientService.ListClientAsync();
            if (response == null)
            {
                return NotFound();
            }
            SendAdminLog(ModuleNameConstants.Applications,
                         ServiceNameConstants.Applications,
                         "Get all Applications List",
                         LogMessageType.SUCCESS.ToString(),
                         "Get all Applications list success", UUID, Email);

            return View(response);
        }

        [HttpGet]
        public IActionResult New()
        {

            var scope = _configuration.GetSection("DTIDP_Config:Scopes").Get<List<string>>();
            var grant = _configuration.GetSection("DTIDP_Config:Grants").Get<List<string>>();
            var clientViewModel = new ClientsNewViewModel
            {
                GrantTypesList = grant,
                ScopesList = scope,
                Scopes = "",
                GrantTypes = ""
            };

            return View(clientViewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(ClientsNewViewModel viewModel)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var orgUID = GetOrganizationUid();

            if (!IsCertificateValid(viewModel.Cert))
                return ReturnNewViewWithCertError(viewModel);

            var model = MapToSaveClientDto(viewModel, orgUID);

            var response = await _clientService.SaveClient(model);

            if (response == null || !response.Success)
                return HandleFailure(response!);

            var client = ConvertToClient(response.Resource);

            var result = await _localClientService.CreateClientAsync(client);

            if (result == null || !result.Success)
                return HandleLocalCreationFailure(response);

            return HandleSuccess(viewModel, response);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(string id)
        {

            var scope = _configuration.GetSection("DTIDP_Config:Scopes").Get<List<string>>();
            var grant = _configuration.GetSection("DTIDP_Config:Grants").Get<List<string>>();
            //var clientInDb = await _clientService.GetClientAsync(id);
            var clientInDb = await _localClientService.GetClientByClientIdAsync(id);
            if (clientInDb == null)
            {
                return NotFound();
            }

            var clientsEditViewModel = new ClientsEditViewModel
            {
                Id = clientInDb.Id,
                ClientId = clientInDb.ClientId,
                ClientSecret = clientInDb.ClientSecret,
                ApplicationType = clientInDb.ApplicationType,
                ApplicationName = clientInDb.ApplicationName,
                ApplicationUri = clientInDb.ApplicationUrl,
                RedirectUri = clientInDb.RedirectUri,
                LogoutUri = clientInDb.LogoutUri,
                GrantTypes = clientInDb.GrantTypes,
                Scopes = clientInDb.Scopes,
                //WithPkce = (bool)clientInDb.WithPkce,
                GrantTypesList = grant,
                ScopesList = scope,
                State = clientInDb.Status,
                OrganizationId = clientInDb.OrganizationUid,
                IsFileUploaded = (clientInDb.PublicKeyCert != null),
            };


            SendAdminLog(ModuleNameConstants.Applications, ServiceNameConstants.Applications, "View Applications details", LogMessageType.SUCCESS.ToString(), "Get Applications details of " + clientInDb.ApplicationName + " successfully ", UUID, Email);

            return View(clientsEditViewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(ClientsEditViewModel viewModel)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            viewModel.ApplicationName = viewModel.ApplicationName?.Trim();

            var orgUID = GetOrganizationUid();

            if (!IsCertificateValid(viewModel.Cert!))
                return ReturnEditViewWithCertError(viewModel);

            try
            {
                var model = MapToUpdateClientDto(viewModel, orgUID);

                var response = await _clientService.UpdateClientAsync(model);

                if (response == null || !response.Success)
                    return HandleUpdateFailure(viewModel, response!);

                var client = ConvertToClient(response.Resource);

                var result = await _localClientService.UpdateClientAsync(client, null);

                if (result == null || !result.Success)
                    return HandleLocalUpdateFailure(response);

                return HandleUpdateSuccess(response);
            }
            catch (Exception)
            {

                return RedirectToAction("List");
            }
        }
        public async Task<IActionResult> Delete(string clientId)
        {
            var response = await _clientService.DeleteClientByClientId(clientId);
            if (response == null || !response.Success)
            {
                AlertViewModel alert = new AlertViewModel { Message = (response == null ? "Internal error please contact to admin" : response.Message) };
                TempData["Alert"] = JsonConvert.SerializeObject(alert);
                SendAdminLog(ModuleNameConstants.Applications, ServiceNameConstants.Applications, "Delete Application", LogMessageType.FAILURE.ToString(), "Failed to Delete Application", UUID, Email);
                return RedirectToAction("List");
            }
            var result1 = await _localClientService.DeleteClientByClientId(clientId);
            if (result1 == null || !result1.Success)
            {
                AlertViewModel alert = new AlertViewModel { Message = (response == null ? "Internal error please contact to admin" : response.Message) };
                TempData["Alert"] = JsonConvert.SerializeObject(alert);
                SendAdminLog(ModuleNameConstants.Applications, ServiceNameConstants.Applications, "Delete Application", LogMessageType.FAILURE.ToString(), "Failed to Delete Application", UUID, Email);
                return RedirectToAction("List");
            }
            AlertViewModel alert1 = new AlertViewModel { IsSuccess = true, Message = response.Message };
            TempData["Alert"] = JsonConvert.SerializeObject(alert1);
            SendAdminLog(ModuleNameConstants.Applications, ServiceNameConstants.Applications, "Delete Application", LogMessageType.SUCCESS.ToString(), "Delete Application with Id " + clientId + " Successfully", UUID, Email);
            return RedirectToAction("List");
        }

        private string GetOrganizationUid()
        {
            return HttpContext.User.Claims
                .FirstOrDefault(c => c.Type == "OrganizationUid")?.Value;
        }

        private bool IsCertificateValid(IFormFile Cert)
        {
            if (Cert == null)
                return true;

            return Cert.ContentType == "application/x-x509-ca-cert";
        }

        private IActionResult ReturnNewViewWithCertError(ClientsNewViewModel viewModel)
        {
            viewModel.GrantTypesList = _configuration.GetSection("DTIDP_Config:Grants").Get<List<string>>();
            viewModel.ScopesList = _configuration.GetSection("DTIDP_Config:Scopes").Get<List<string>>();

            viewModel.Scopes ??= "";
            viewModel.GrantTypes ??= "";

            ModelState.AddModelError("Cert", "invalid signing certificate");

            return View("New", viewModel);
        }
        private IActionResult ReturnEditViewWithCertError(ClientsEditViewModel viewModel)
        {
            viewModel.GrantTypesList = _configuration.GetSection("DTIDP_Config:Grants").Get<List<string>>();
            viewModel.ScopesList = _configuration.GetSection("DTIDP_Config:Scopes").Get<List<string>>();

            viewModel.Scopes ??= "";
            viewModel.GrantTypes ??= "";

            ModelState.AddModelError("Cert", "invalid signing certificate");

            return View("Edit", viewModel);
        }

        private SaveClientDTO MapToSaveClientDto(ClientsNewViewModel viewModel, string orgUID)
        {
            var publicKeyCert = viewModel.Cert != null ? getCertificate(viewModel.Cert) : "";

            return new SaveClientDTO
            {
                ApplicationName = viewModel.ApplicationName,
                ApplicationType = viewModel.ApplicationType,
                ApplicationUri = viewModel.ApplicationUri,
                GrantTypes = viewModel.GrantTypes,
                ScopesList = viewModel.ScopesList,
                GrantTypesList = viewModel.GrantTypesList,
                Scopes = viewModel.Scopes,
                RedirectUri = viewModel.RedirectUri,
                LogoutUri = viewModel.LogoutUri,
                OrganizationId = orgUID,
                Base64Cert = Convert.ToBase64String(Encoding.UTF8.GetBytes(publicKeyCert)),
                AuthSchemaId = "0"
            };
        }
        private UpdateClientDTO MapToUpdateClientDto(ClientsEditViewModel viewModel, string orgUID)
        {
            var dto = new UpdateClientDTO
            {
                ApplicationName = viewModel.ApplicationName,
                ApplicationType = viewModel.ApplicationType,
                Id = viewModel.Id,
                ApplicationUri = viewModel.ApplicationUri,
                GrantTypes = viewModel.GrantTypes,
                ScopesList = viewModel.ScopesList,
                GrantTypesList = viewModel.GrantTypesList,
                Scopes = viewModel.Scopes,
                RedirectUri = viewModel.RedirectUri,
                LogoutUri = viewModel.LogoutUri,
                ClientId = viewModel.ClientId,
                ClientSecret = viewModel.ClientSecret,
                OrganizationId = orgUID,
                AuthSchemaId = "0"
            };

            var publicKeyCert = viewModel.Cert != null ? getCertificate(viewModel.Cert) : "";

            if (!string.IsNullOrEmpty(publicKeyCert))
                dto.Base64Cert = Convert.ToBase64String(Encoding.UTF8.GetBytes(publicKeyCert));

            return dto;
        }

        private Client ConvertToClient(object resource)
        {
            JObject jsonObject = JObject.FromObject(resource);
            return jsonObject.ToObject<Client>();
        }

        private IActionResult HandleFailure(ServiceResult response)
        {
            SetAlert(false, response?.Message ?? "Internal error please contact admin");
            return RedirectToAction("New");
        }
        private IActionResult HandleUpdateFailure(ClientsEditViewModel viewModel, ServiceResult response)
        {
            SetAlert(false, response?.Message ?? "Internal error please contact admin");

            return RedirectToAction("Edit", new { id = viewModel.ClientId });
        }

        private IActionResult HandleLocalCreationFailure(ServiceResult response)
        {
            SendAdminLog(
                ModuleNameConstants.Applications,
                ServiceNameConstants.Applications,
                "Create new Application",
                LogMessageType.FAILURE.ToString(),
                "Fail to create Application",
                UUID,
                Email);

            SetAlert(false, response?.Message ?? "Internal error please contact admin");

            return RedirectToAction("New");
        }
        private IActionResult HandleLocalUpdateFailure(ServiceResult response)
        {
            SendAdminLog(
                ModuleNameConstants.Applications,
                ServiceNameConstants.Applications,
                "Update Application",
                LogMessageType.FAILURE.ToString(),
                "Save Application Success",
                UUID,
                Email);

            SetAlert(false, response?.Message ?? "Internal error please contact admin");

            return RedirectToAction("New");
        }

        private IActionResult HandleSuccess(ClientsNewViewModel viewModel, ServiceResult response)
        {
            SendAdminLog(
                ModuleNameConstants.Applications,
                ServiceNameConstants.Applications,
                "Create new Applications",
                LogMessageType.SUCCESS.ToString(),
                $"Created New Application with application name {viewModel.ApplicationName} Successfully",
                UUID,
                Email);

            SetAlert(true, response.Message);

            return RedirectToAction("List");
        }
        private IActionResult HandleUpdateSuccess(ServiceResult response)
        {
            SendAdminLog(
                ModuleNameConstants.Applications,
                ServiceNameConstants.Applications,
                "Update Application",
                LogMessageType.SUCCESS.ToString(),
                "Update Application Success",
                UUID,
                Email);

            SetAlert(true, response.Message);

            return RedirectToAction("List");
        }

        private void SetAlert(bool isSuccess, string message)
        {
            var alert = new AlertViewModel
            {
                IsSuccess = isSuccess,
                Message = message
            };

            TempData["Alert"] = JsonConvert.SerializeObject(alert);
        }

    }
}
