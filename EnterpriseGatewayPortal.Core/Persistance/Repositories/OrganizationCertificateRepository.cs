using EnterpriseGatewayPortal.Core.Domain.Models;
using EnterpriseGatewayPortal.Core.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace EnterpriseGatewayPortal.Core.Persistance.Repositories
{
    public class OrganizationCertificateRepository : GenericRepository<OrganizationCertificate, EnterprisegatewayportalDbContext>, IOrganizationCertificateRepository
    {
        public OrganizationCertificateRepository(ILogger logger, EnterprisegatewayportalDbContext context) : base(context, logger)
        {
        }

        public async Task<bool> IsOrganizationCertificateExistsWithUIDAsync(string uid)
        {
            try
            {
                return await Context.OrganizationCertificates.AsNoTracking().AnyAsync(u => u.OrganizationUid == uid);
            }
            catch (Exception error)
            {
                string errorMessage = $"IsOrganizationCertificateExistsWithUIDAsync:: Database Exception: {error}";
                Logger.LogError(error, errorMessage);
                return false;
            }
        }

        public async Task<OrganizationCertificate> GetOrganizationCertificateByIdAsync(int id)
        {
            try
            {
                return await Context.Set<OrganizationCertificate>().FindAsync(id);
            }
            catch (Exception error)
            {
                string errorMessage = $"GetOrganizationCertificateByIdAsync:: Database Exception: {error}";
                Logger.LogError(error, errorMessage);
                return null;
            }
        }

        public async Task<OrganizationCertificate> GetOrganizationCertificateByUIDAsync(string uid)
        {
            try
            {
                return await Context.Set<OrganizationCertificate>().SingleOrDefaultAsync(u => u.OrganizationUid == uid);
            }
            catch (Exception error)
            {
                string errorMessage = $"GetOrganizationCertificateByUIDAsync:: Database Exception: {error}";
                Logger.LogError(error, errorMessage);
                return null;
            }
        }

        public async Task<IEnumerable<OrganizationCertificate>> GetAllOrganizationCertificateAsync()
        {
            try
            {
                return await Context.Set<OrganizationCertificate>().AsNoTracking().ToListAsync();
            }
            catch (Exception error)
            {
                string errorMessage = $"GetAllOrganizationCertificateAsync:: Database Exception: {error}";
                Logger.LogError(error, errorMessage);
                return null;
            }
        }

        public async Task<OrganizationCertificate?> AddOrganizationCertificateAsync(OrganizationCertificate model)
        {
            try
            {
                var voter = await Context.Set<OrganizationCertificate>().AddAsync(model);
                var addedOrganizationCertificate = voter.Entity;
                await Context.SaveChangesAsync();
                return addedOrganizationCertificate;
            }
            catch (Exception error)
            {
                string errorMessage = $"AddOrganizationCertificateAsync:: Database Exception: {error}";
                Logger.LogError(error, errorMessage);
                return null;
            }
        }
        public async Task<OrganizationCertificate> GetOrganizationActiveCertificateByUIDAsync()
        {
            try
            {
                return await Context.Set<OrganizationCertificate>().SingleOrDefaultAsync(u => u.CertificateStatus == "ACTIVE");
            }
            catch (Exception error)
            {
                string errorMessage = $"GetOrganizationActiveCertificateByUIDAsync:: Database Exception: {error}";
                Logger.LogError(error, errorMessage);
                return null;
            }
        }
        public OrganizationCertificate AddOrganizationCertificate(OrganizationCertificate model)
        {
            try
            {
                Context.Set<OrganizationCertificate>().Add(model);
                Context.SaveChanges();
                return model;
            }
            catch (Exception error)
            {
                string errorMessage = $"AddOrganizationCertificate:: Database Exception: {error}";
                Logger.LogError(error, errorMessage);
                return null;
            }
        }

        public async Task<OrganizationCertificate> UpdateOrganizationCertificate(OrganizationCertificate model)
        {
            try
            {
                var existingEntity = await Context.Set<OrganizationCertificate>().FindAsync(model.CertificateSerialNumber);

                if (existingEntity == null)
                {
                    // The entity doesn't exist in the database; handle this case as needed
                    Logger.LogError("UpdateCommittee:: Entity not found in the database.");
                    return null; // Or you can throw an exception or take other appropriate action.
                }

                // The entity exists; update it
                Context.Entry(existingEntity).CurrentValues.SetValues(model);
                await Context.SaveChangesAsync();
                return model;
            }
            catch (Exception error)
            {
                string errorMessage = $"UpdateOrganizationCertificate:: Database Exception: {error}";
                Logger.LogError(error, errorMessage);
                return null;
            }
        }

        public bool RemoveOrganizationCertificate(OrganizationCertificate model)
        {
            try
            {
                Context.Set<OrganizationCertificate>().Remove(model);
                Context.SaveChanges();
                return true;
            }
            catch (Exception error)
            {
                string errorMessage = $"RemoveOrganizationCertificate:: Database Exception: {error}";
                Logger.LogError(error, errorMessage);
                return false;
            }
        }

        public async Task<bool> RemoveOrganizationCertificateById(int id)
        {
            try
            {
                var entity = await Context.Set<OrganizationCertificate>().FindAsync(id);

                if (entity == null)
                {
                    return false; // The entity with the given ID was not found.
                }

                Context.Set<OrganizationCertificate>().Remove(entity);
                await Context.SaveChangesAsync();

                return true; // Entity successfully removed.
            }
            catch (Exception error)
            {
                string errorMessage = $"RemoveOrganizationCertificateById:: Database Exception: {error}";
                Logger.LogError(error, errorMessage);
                return false; // An error occurred while trying to remove the entity.
            }
        }

    }
}
