using EnterpriseGatewayPortal.Core.Constants;
using EnterpriseGatewayPortal.Core.Domain.Models;
using EnterpriseGatewayPortal.Core.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace EnterpriseGatewayPortal.Core.Persistance.Repositories
{
    public class ClientRepository : GenericRepository<Client, EnterprisegatewayportalDbContext>,
            IClientRepository
    {
        private readonly string statusDeleted = "DELETED";
        public ClientRepository(ILogger logger, EnterprisegatewayportalDbContext context) : base(context, logger)
        {
        }
        public async Task<bool> IsClientExistsAsync(string clientName)
        {
            try
            {
                return await Context.Clients.AsNoTracking().AnyAsync(u => u.ClientId == clientName);
            }
            catch (Exception error)
            {
                string errorMessage = $"IsClientExistsAsync::Database exception: {error}";
                Logger.LogError(error, errorMessage);
                return false;
            }
        }

        public async Task<bool> IsClientExistsWithNameAsync(Client client)
        {
            try
            {
                return await Context.Clients.AsNoTracking().AnyAsync(u => u.ClientId == client.ClientId);
            }
            catch (Exception error)
            {
                string errorMessage = $"IsClientExistsWithNameAsync::Database exception: {error}";
                Logger.LogError(error, errorMessage);
                return false;
            }
        }

        public async Task<bool> IsClientExistsWithRedirecturlAsync(Client client)
        {
            try
            {
                return await Context.Clients.AsNoTracking().AnyAsync(u => u.RedirectUri == client.RedirectUri);
            }
            catch (Exception error)
            {
                string errorMessage = $"IsClientExistsWithRedirecturlAsync::Database exception: {error}";
                Logger.LogError(error, errorMessage);
                return false;
            }
        }

        public async Task<bool> IsClientExistsWithAppUrlAsync(Client client)
        {
            try
            {
                return await Context.Clients.AsNoTracking().AnyAsync(u => u.ApplicationUrl == client.ApplicationUrl);
            }
            catch (Exception error)
            {
                string errorMessage = $"IsClientExistsWithAppUrlAsync::Database exception: {error}";
                Logger.LogError(error, errorMessage);
                return false;
            }
        }
        public async Task<bool> IsClientExistsWithAppNameAsync(Client client)
        {
            try
            {
                return await Context.Clients.AsNoTracking().AnyAsync(u => u.ApplicationName == client.ApplicationName);
            }
            catch (Exception error)
            {
                string errorMessage = $"IsClientExistsWithAppNameAsync::Database exception: {error}";
                Logger.LogError(error, errorMessage);
                return false;
            }
        }

        public async Task<Client> GetClientByClientIdAsync(string clientId)
        {
            try
            {
                return await Context.Clients.SingleOrDefaultAsync(u => u.ClientId == clientId);
            }
            catch (Exception error)
            {
                string errorMessage = $"GetClientByClientIdAsync::Database exception: {error}";
                Logger.LogError(error, errorMessage);
                return null;
            }
        }

        public async Task<Client> GetClientByAppNameAsync(string appName)
        {
            try
            {
                return await Context.Clients.AsNoTracking().SingleOrDefaultAsync(u => u.ApplicationName == appName);
            }
            catch (Exception error)
            {
                string errorMessage = $"GetClientByAppNameAsync::Database exception: {error}";
                Logger.LogError(error, errorMessage);
                return null;
            }
        }


        public async Task<IEnumerable<Client>> ListClientByOrganizationIdAsync(string orgID)
        {
            try
            {
                return await Context.Clients.AsNoTracking().Where(u => u.OrganizationUid == orgID).ToListAsync();
            }
            catch (Exception error)
            {
                string errorMessage = $"ListClientByOrganizationIdAsync::Database exception: {error}";
                Logger.LogError(error, errorMessage);
                return null;
            }
        }

        public async Task<IEnumerable<Client>> ListOAuth2ClientAsync()
        {
            try
            {
                return await Context.Clients.AsNoTracking().Where(u => u.Type == "OAUTH2" && u.Status != statusDeleted).ToListAsync();
            }
            catch (Exception error)
            {
                string errorMessage = $"ListOAuth2ClientAsync::Database exception: {error}";
                Logger.LogError(error, errorMessage);
                return null;
            }
        }

        public async Task<IEnumerable<Client>> ListAllClient()
        {
            try
            {
                return await Context.Clients.AsNoTracking().Where(u => u.Status != statusDeleted).ToListAsync();
            }
            catch (Exception error)
            {
                string errorMessage = $"ListAllClient::Database exception: {error}";
                Logger.LogError(error, errorMessage);
                return null;
            }
        }

        public async Task<string[]> GetAllowedOrigins()
        {
            try
            {
                return await Context.Clients
                    .Where(x => x.Status != statusDeleted && x.ApplicationUrl != null)
                    .Select(x => x.ApplicationUrl ?? "").AsNoTracking().ToArrayAsync();
            }
            catch (Exception error)
            {
                string errorMessage = $"GetAllowedOrigins::Database exception: {error}";
                Logger.LogError(error, errorMessage);
                return null;
            }
        }

        public async Task<string[]> GetAllClientAppNames(string request)
        {
            try
            {
                return await Context.Clients
                    .Where(x => x.Status != statusDeleted && x.ApplicationName.Contains(request) && x.ClientId != DTInternalConstants.DTPortalClientId)
                    .Select(x => x.ApplicationName ?? "")
                    .ToArrayAsync();
            }
            catch (Exception error)
            {
                string errorMessage = $"GetAllClientAppNames::Database exception: {error}";
                Logger.LogError(error, errorMessage);
                return null;
            }
        }

        public async Task<int> GetActiveClientsCount()
        {
            try
            {
                return await Context.Clients
                    .Where(x => x.Status == "ACTIVE")
                    .AsNoTracking()
                    .CountAsync();
            }
            catch (Exception error)
            {
                string errorMessage = $"GetActiveClientsCount::Database exception: {error}";
                Logger.LogError(error, errorMessage);
                return default;
            }
        }

        public async Task<int> GetInActiveClientsCount()
        {
            try
            {
                return await Context.Clients
                    .Where(x => x.Status == "DEACTIVATED")
                    .AsNoTracking()
                    .CountAsync();
            }
            catch (Exception error)
            {
                string errorMessage = $"GetInActiveClientsCount::Database exception: {error}";
                Logger.LogError(error, errorMessage);
                return default;
            }
        }

        public async Task<IEnumerable<Client>> ListClientByOrgUidAsync(
            string OrgUid)
        {
            try
            {
                return await Context.Clients.AsNoTracking().Where(
                    u => u.OrganizationUid == OrgUid &&
                    u.Status != statusDeleted).ToListAsync();
            }
            catch (Exception error)
            {
                string errorMessage = $"ListClientByOrgUidAsync::Database exception: {error}";
                Logger.LogError(error, errorMessage);
                return null;
            }
        }

    }
}
