using EnterpriseGatewayPortal.Core.Constants;
using EnterpriseGatewayPortal.Core.Domain.Models;
using EnterpriseGatewayPortal.Core.Domain.Repositories;
using EnterpriseGatewayPortal.Core.Domain.Services;
using EnterpriseGatewayPortal.Core.Domain.Services.Communication;
using EnterpriseGatewayPortal.Core.DTOs;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System.Text;

namespace EnterpriseGatewayPortal.Core.Services
{
    public class LocalClientService : ILocalClientService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<LocalClientService> _logger;
        private readonly IMCValidationService _mcValidationService;
        private readonly string contactAdminMessage = " Please contact the admin.";
        private readonly string clientExistsMessage = "Client already exists with given";
        private readonly string clientNotFoundMessage = "Client not found";
        private readonly string clientAlreadyDeletedMessage = "Client is already deleted";
        private readonly string clientDeletingErrorMessage = "An error occurred while deleting the client.";

        private readonly string statusDeleted = "DELETED";

        public LocalClientService(ILogger<LocalClientService> logger,
            IUnitOfWork unitOfWork,
            IMCValidationService mcValidationService
            )
        {
            _logger = logger;
            _unitOfWork = unitOfWork;
            _mcValidationService = mcValidationService;
        }

        public async Task<ClientResponse> CreateClientAsync(Client client,
            bool makerCheckerFlag = false)
        {
            string message = string.Empty;
            _logger.LogInformation("--->CreateClientAsync");
            var isEnabled = false;
            int actvityId = 0;

            var isExists = await _unitOfWork.Client.IsClientExistsWithNameAsync(
                client);
            if (isExists)
            {
                _logger.LogError("Client already exists with given client id");
                return new ClientResponse(clientExistsMessage + " Client Id");
            }

            isExists = await _unitOfWork.Client.IsClientExistsWithAppNameAsync(
                client);
            if (isExists)
            {
                message = clientExistsMessage + " application name";
                _logger.LogError(message);
                return new ClientResponse(message);
            }

            isExists = await _unitOfWork.Client.IsClientExistsWithRedirecturlAsync(
                client);
            if (isExists)
            {
                message = clientExistsMessage + " redirect url";
                _logger.LogError(message);
                return new ClientResponse(message);
            }

            isExists = await _unitOfWork.Client.IsClientExistsWithAppUrlAsync(
                client);
            if (isExists)
            {
                message = clientExistsMessage + " application url";
                _logger.LogError(message);
                return new ClientResponse(message);
            }

            // Check isMCEnabled
            if (client.Type == "SAML2")
            {
                isEnabled = await _mcValidationService.IsMCEnabled(
                ActivityIdConstants.ClientSaml2ActivityId);
                actvityId = ActivityIdConstants.ClientSaml2ActivityId;
            }
            if (client.Type == "OAUTH2")
            {
                isEnabled = await _mcValidationService.IsMCEnabled(
                ActivityIdConstants.ClientActivityId);
                actvityId = ActivityIdConstants.ClientActivityId;
            }

            if (!makerCheckerFlag && isEnabled)
            {
                // Validation in makerchecker table
                var response = await _mcValidationService.IsCheckerApprovalRequired
                    (actvityId,
                    "CREATE", client.CreatedBy,
                    JsonConvert.SerializeObject(client));
                if (!response.Success)
                {
                    _logger.LogError("CheckApprovalRequired Failed");
                    return new ClientResponse(response.Message);
                }
                if (response.Result)
                {
                    return new ClientResponse(client, "Your request sent for approval");
                }
            }

            try
            {
                client.CreatedDate = DateTime.Now;
                client.ModifiedDate = DateTime.Now;
                client.Status = "ACTIVE";
                client.Hash = "na";
                if (client.GrantTypes.Contains("authorization_code_with_pkce"))
                {
                    client.WithPkce = true;
                }
                else
                {
                    client.WithPkce = false;
                }

                await _unitOfWork.Client.AddAsync(client);
                await _unitOfWork.SaveAsync();

                _logger.LogInformation("<---CreateClientAsync");

                return new ClientResponse(client, "Client created successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "client AddAsync failed");
                _logger.LogInformation("<---CreateClientAsync");
                return new ClientResponse("An error occurred while creating the client." + contactAdminMessage);
            }
        }

        // ~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
        public async Task<Client> GetClientAsync(int id)
        {
            _logger.LogInformation("--->GetClientAsync");
            var clientInDb = await _unitOfWork.Client.GetByIdAsync(id);
            if (null == clientInDb)
            {
                return null;
            }

            if (null != clientInDb.PublicKeyCert)
            {
                try
                {
                    clientInDb.PublicKeyCert = Encoding.UTF8.GetString(Convert.FromBase64String(
                        clientInDb.PublicKeyCert));
                }
                catch (Exception error)
                {
                    string errorMessage = $"GetClientAsync Failed:{error.Message}";
                    _logger.LogError(error, errorMessage);
                }
            }



            return clientInDb;
        }
        // ~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
        public async Task<Client> GetClientByAppNameAsync(string appName)
        {
            _logger.LogInformation("--->GetClientByAppNameAsync");
            var clientInDb = await _unitOfWork.Client.GetClientByAppNameAsync(appName);
            if (null == clientInDb)
            {
                return null;
            }



            return clientInDb;
        }
        // ~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
        public async Task<Client> GetClientByClientIdAsync(string clientId)
        {
            _logger.LogDebug("--->GetClientByClientIdAsync");
            var clientInDb = await _unitOfWork.Client.GetClientByClientIdAsync(clientId);
            if (null == clientInDb)
            {
                return null;
            }


            return clientInDb;
        }
        // ~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

        public async Task<ClientResponse> UpdateClientMCOffAsync(Client client,
            ClientsSaml2 clientsSaml2)
        {

            var isExists = await _unitOfWork.Client.IsClientExistsAsync(client.ClientId);
            if (!isExists)
            {
                _logger.LogError(clientNotFoundMessage);
                return new ClientResponse(clientNotFoundMessage);
            }
            _unitOfWork.Client.Reload(client);
            var clientInDb = await _unitOfWork.Client.GetByIdAsync(client.Id);
            if (null == clientInDb)
            {
                _logger.LogError(clientNotFoundMessage);
                return new ClientResponse(clientNotFoundMessage);
            }

            _unitOfWork.Client.Reload(clientInDb);


            if (clientInDb.RedirectUri != client.RedirectUri)
            {
                isExists = await _unitOfWork.Client.IsClientExistsWithRedirecturlAsync(
                    client);
                if (isExists)
                {
                    _logger.LogError("Another client with redirect_url found");
                    return new ClientResponse("Another client with redirect_url found");
                }
            }

            if (clientInDb.ApplicationName != client.ApplicationName)
            {
                isExists = await _unitOfWork.Client.IsClientExistsWithAppNameAsync(
                    client);
                if (isExists)
                {
                    _logger.LogError("Another client with application name found");
                    return new ClientResponse("Another client with application name found");
                }
            }

            if (clientInDb.ApplicationUrl != client.ApplicationUrl)
            {
                isExists = await _unitOfWork.Client.IsClientExistsWithAppUrlAsync(
                    client);
                if (isExists)
                {
                    _logger.LogError("Another client with application url");
                    return new ClientResponse("Another client with application url");
                }
            }

            if (clientInDb.Status == statusDeleted)
            {
                _logger.LogError(clientAlreadyDeletedMessage);
                return new ClientResponse(clientAlreadyDeletedMessage);
            }
            try
            {

                clientInDb.Scopes = client.Scopes;
                clientInDb.RedirectUri = client.RedirectUri;
                clientInDb.ClientSecret = client.ClientSecret;
                clientInDb.ClientId = client.ClientId;
                clientInDb.ResponseTypes = client.ResponseTypes;
                clientInDb.LogoutUri = client.LogoutUri;
                clientInDb.ModifiedDate = DateTime.Now;
                clientInDb.EncryptionCert = client.EncryptionCert;
                if (null != clientInDb.PublicKeyCert)
                    clientInDb.PublicKeyCert = Convert.ToBase64String(
                        Encoding.UTF8.GetBytes(client.PublicKeyCert ?? ""));
                clientInDb.GrantTypes = client.GrantTypes;
                clientInDb.ApplicationName = client.ApplicationName;
                clientInDb.ApplicationType = client.ApplicationType;
                clientInDb.ApplicationUrl = client.ApplicationUrl;
                clientInDb.OrganizationUid = client.OrganizationUid;

                _unitOfWork.Client.Update(clientInDb);
                await _unitOfWork.SaveAsync();

                _logger.LogInformation("<---UpdateClient");
                return new ClientResponse(client, "Client updated successfully");
            }
            catch (Exception error)
            {
                string errorMessage = $"Client Update failed : {error.Message}";
                _logger.LogError(error, errorMessage);
                return new ClientResponse("An error occurred while updating the client." +
                    contactAdminMessage);
            }

        }


        public async Task<ClientResponse> UpdateClientAsync(
            Client client,
            ClientsSaml2 clientsSaml2,
            bool makerCheckerFlag = false)
        {
            _logger.LogInformation("--->UpdateClientAsync");

            var exists = await ValidateClientExists(client);
            if (exists != null)
                return exists;

            var duplicateValidation = await ValidateDuplicateClientFields(client);
            if (duplicateValidation != null)
                return duplicateValidation;

            var makerCheckerResponse = await HandleMakerChecker(client, clientsSaml2, makerCheckerFlag);
            if (makerCheckerResponse != null)
                return makerCheckerResponse;

            return await UpdateClientInDb(client);
        }

        private async Task<ClientResponse?> ValidateClientExists(Client client)
        {
            var isExists = await _unitOfWork.Client.IsClientExistsAsync(client.ClientId);

            if (!isExists)
            {
                _logger.LogError(clientNotFoundMessage);
                return new ClientResponse(clientNotFoundMessage);
            }

            var clientInDb = await _unitOfWork.Client.GetByIdAsync(client.Id);

            if (clientInDb == null)
            {
                _logger.LogError(clientNotFoundMessage);
                return new ClientResponse(clientNotFoundMessage);
            }

            if (clientInDb.Status == "DELETED")
            {
                _logger.LogError("Client is already deleted");
                return new ClientResponse("Client is already deleted");
            }

            return null;
        }

        private async Task<ClientResponse?> ValidateDuplicateClientFields(Client client)
        {
            var allClients = await _unitOfWork.Client.GetAllAsync();

            var otherClients = allClients.Where(x => x.ClientId != client.ClientId);

            if (otherClients.Any(x => x.RedirectUri == client.RedirectUri))
            {
                _logger.LogError("Client already exists with given redirect uri");
                return new ClientResponse("Client already exists with given redirect uri");
            }

            if (otherClients.Any(x => x.ApplicationName == client.ApplicationName))
            {
                _logger.LogError("Client already exists with given application name");
                return new ClientResponse("Client already exists with given application name");
            }

            if (otherClients.Any(x => x.ApplicationUrl == client.ApplicationUrl))
            {
                _logger.LogError("Client already exists with given application url");
                return new ClientResponse("Client already exists with given application url");
            }

            return null;
        }

        private async Task<ClientResponse?> HandleMakerChecker(Client client, ClientsSaml2 clientsSaml2, bool makerCheckerFlag)
        {
            int activityId = 0;
            bool isEnabled = false;

            if (client.Type == "SAML2")
            {
                activityId = ActivityIdConstants.ClientSaml2ActivityId;
                isEnabled = await _mcValidationService.IsMCEnabled(activityId);
            }
            else if (client.Type == "OAUTH2")
            {
                activityId = ActivityIdConstants.ClientActivityId;
                isEnabled = await _mcValidationService.IsMCEnabled(activityId);
            }

            if (makerCheckerFlag || !isEnabled)
                return null;

            var clientRequest = new ClientRequest
            {
                client = client,
                ClientSaml2 = clientsSaml2
            };

            _unitOfWork.DisableDetectChanges();

            var response = await _mcValidationService.IsCheckerApprovalRequired(
                activityId,
                "UPDATE",
                client.UpdatedBy,
                JsonConvert.SerializeObject(clientRequest));

            if (!response.Success)
            {
                _logger.LogError("CheckApprovalRequired Failed");
                return new ClientResponse(response.Message);
            }

            if (response.Result)
                return new ClientResponse(client, "Your request sent for approval");

            return null;
        }

        private async Task<ClientResponse> UpdateClientInDb(Client client)
        {
            try
            {
                var clientInDb = await _unitOfWork.Client.GetClientByClientIdAsync(client.ClientId);

                if (clientInDb == null)
                {
                    _logger.LogError(clientNotFoundMessage);
                    return new ClientResponse(clientNotFoundMessage);
                }

                clientInDb.Scopes = client.Scopes;
                clientInDb.RedirectUri = client.RedirectUri;
                clientInDb.ClientSecret = client.ClientSecret;
                clientInDb.ClientId = client.ClientId;
                clientInDb.ResponseTypes = client.ResponseTypes;
                clientInDb.LogoutUri = client.LogoutUri;
                clientInDb.ModifiedDate = DateTime.Now;
                clientInDb.EncryptionCert = client.EncryptionCert;
                clientInDb.GrantTypes = client.GrantTypes;
                clientInDb.ApplicationName = client.ApplicationName;
                clientInDb.ApplicationType = client.ApplicationType;
                clientInDb.ApplicationUrl = client.ApplicationUrl;
                clientInDb.OrganizationUid = client.OrganizationUid;

                _unitOfWork.Client.Update(clientInDb);
                await _unitOfWork.SaveAsync();

                _logger.LogInformation("<---UpdateClient");

                return new ClientResponse(client, "Application updated successfully");
            }
            catch (Exception error)
            {
                string errorMessage = $"Client Update failed : {error.Message}";
                _logger.LogError(error, errorMessage);
                return new ClientResponse(
                    "An error occurred while updating the client. Please contact the admin.");
            }
        }

        // ~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

        public async Task<ClientResponse> DeleteClientAsync(int id, string updatedBy,
            bool makerCheckerFlag = false)
        {
            var clientInDb = await _unitOfWork.Client.GetByIdAsync(id);
            if (null == clientInDb)
            {
                return new ClientResponse(clientNotFoundMessage);
            }

            // Check isMCEnabled
            var isEnabled = await _mcValidationService.IsMCEnabled(
                ActivityIdConstants.ClientActivityId);

            if (!makerCheckerFlag && isEnabled)
            {
                // Validation in makerchecker table
                var response = await _mcValidationService.IsCheckerApprovalRequired(
                    ActivityIdConstants.ClientActivityId,
                    "DELETE",
                    updatedBy,
                    JsonConvert.SerializeObject(new { Id = id, UpdatedBy = updatedBy }));
                if (!response.Success)
                {
                    _logger.LogError("CheckApprovalRequired Failed");
                    return new ClientResponse(response.Message);
                }
                if (response.Result)
                {
                    return new ClientResponse(clientInDb, "Your request sent for approval");
                }
            }
            try
            {

                clientInDb.ModifiedDate = DateTime.Now;
                clientInDb.UpdatedBy = updatedBy;
                clientInDb.Status = statusDeleted;

                _unitOfWork.Client.Update(clientInDb);
                await _unitOfWork.SaveAsync();

                return new ClientResponse(clientInDb, "Client deleted successfully");
            }
            catch
            {
                return new ClientResponse(clientDeletingErrorMessage +
                    contactAdminMessage);
            }

        }
        // ~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
        public async Task<ClientResponse> DeActivateClientAsync(int id)
        {
            var clientInDb = await _unitOfWork.Client.GetByIdAsync(id);
            if (null == clientInDb)
            {
                return new ClientResponse(clientNotFoundMessage);
            }

            clientInDb.Status = "DEACTIVATED";

            try
            {
                _unitOfWork.Client.Update(clientInDb);
                await _unitOfWork.SaveAsync();

                return new ClientResponse(clientInDb);
            }
            catch
            {
                return new ClientResponse(clientDeletingErrorMessage +
                    contactAdminMessage);
            }

        }

        public async Task<ClientResponse> ActivateClientAsync(int id)
        {
            var clientInDb = await _unitOfWork.Client.GetByIdAsync(id);
            if (null == clientInDb)
            {
                return new ClientResponse(clientNotFoundMessage);
            }

            clientInDb.Status = "ACTIVE";

            try
            {
                _unitOfWork.Client.Update(clientInDb);
                await _unitOfWork.SaveAsync();

                return new ClientResponse(clientInDb);
            }
            catch
            {
                return new ClientResponse(clientDeletingErrorMessage +
                    contactAdminMessage);
            }

        }
        public async Task<IEnumerable<Client>> ListClientAsync()
        {
            return await _unitOfWork.Client.ListAllClient();
        }

        public async Task<IEnumerable<Client>> ListClientByOrganizationIdAsync(string orgID)
        {
            return await _unitOfWork.Client.ListClientByOrganizationIdAsync(orgID);
        }


        public async Task<IEnumerable<Client>> ListClientByOrgUidAsync(string OrgUid)
        {
            return await _unitOfWork.Client.ListClientByOrgUidAsync(OrgUid);
        }

        public async Task<IEnumerable<Client>> ListOAuth2ClientAsync()
        {
            return await _unitOfWork.Client.ListOAuth2ClientAsync();
        }
        // ~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

        public async Task<ClientResponse> UpdateClientState(int id,
            bool isApproved,
            string reason = null)
        {
            var clientInDB = await _unitOfWork.Client.GetByIdAsync(id);
            if (clientInDB == null)
            {
                return new ClientResponse("Role not found");
            }

            if (isApproved)
            {
                clientInDB.Status = "ACTIVE";
            }
            else
            {
                clientInDB.Status = "BLOCKED";
            }
            try
            {
                _unitOfWork.Client.Update(clientInDB);
                await _unitOfWork.SaveAsync();

                return new ClientResponse(clientInDB);
            }
            catch (Exception)
            {
                // Do some logging stuff
                return new ClientResponse($"An error occurred while changing Status" +
                    $" of the client. Please contact the admin.");
            }
        }

        public async Task<string[]> GetAllClientAppNames(string request)
        {
            return await _unitOfWork.Client.GetAllClientAppNames(request);
        }

        public async Task<ClientsCount> GetAllClientsCount()
        {
            var activeClientsCount = await _unitOfWork.Client.GetActiveClientsCount();
            var inactiveClientsCount = await _unitOfWork.Client.GetInActiveClientsCount();

            ClientsCount clientsCount = new ClientsCount();
            clientsCount.Active = activeClientsCount;
            clientsCount.InActive = inactiveClientsCount;
            return clientsCount;
        }

        public async Task<Dictionary<string, string>> EnumClientIds()
        {
            var response = new Dictionary<string, string>();
            var clientInDb = await _unitOfWork.Client.ListOAuth2ClientAsync();
            if (null == clientInDb)
            {
                return null;
            }

            foreach (var item in clientInDb)
            {
                response.Add(item.ClientId, item.ApplicationName!);
            }

            return response;
        }
        public async Task<ClientResponse> DeleteClientByClientId(string clientId)
        {
            var clientInDb = await _unitOfWork.Client.GetClientByClientIdAsync(clientId);
            if (null == clientInDb)
            {
                return new ClientResponse(clientNotFoundMessage);
            }

            try
            {

                clientInDb.ModifiedDate = DateTime.Now;
                clientInDb.Status = statusDeleted;

                _unitOfWork.Client.Update(clientInDb);
                await _unitOfWork.SaveAsync();

                return new ClientResponse(clientInDb, "Client deleted successfully");
            }
            catch
            {
                return new ClientResponse(clientDeletingErrorMessage +
                    contactAdminMessage);
            }

        }
    }
}
