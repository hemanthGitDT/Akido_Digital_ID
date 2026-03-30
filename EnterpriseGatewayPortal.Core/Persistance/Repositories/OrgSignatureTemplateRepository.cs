using EnterpriseGatewayPortal.Core.Domain.Models;
using EnterpriseGatewayPortal.Core.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace EnterpriseGatewayPortal.Core.Persistance.Repositories
{
    public class OrgSignatureTemplateRepository : GenericRepository<OrgSignatureTemplate, EnterprisegatewayportalDbContext>, IOrgSignatureTemplateRepository
    {
        public OrgSignatureTemplateRepository(ILogger logger, EnterprisegatewayportalDbContext context) : base(context, logger)
        {
        }

        public async Task<bool> IsOrgSignatureTemplateExistsWithUIDAsync(string uid)
        {
            try
            {
                return await Context.OrgSignatureTemplates.AsNoTracking().AnyAsync(u => u.OrganizationUid == uid);
            }
            catch (Exception error)
            {
                string errorMessage = $"IsOrgSignatureTemplateExistsWithUIDAsync:: Database Exception: {error}";
                Logger.LogError(error, errorMessage);
                return false;
            }
        }

        public async Task<OrgSignatureTemplate> GetOrgSignatureTemplateByIdAsync(int id)
        {
            try
            {
                return await Context.Set<OrgSignatureTemplate>().FindAsync(id);
            }
            catch (Exception error)
            {
                string errorMessage = $"GetOrgSignatureTemplateByIdAsync:: Database Exception: {error}";
                Logger.LogError(error, errorMessage);
                return null;
            }
        }

        public async Task<OrgSignatureTemplate> GetOrgSignatureTemplateByUIDAsync(string uid)
        {
            try
            {
                return await Context.Set<OrgSignatureTemplate>().SingleOrDefaultAsync(u => u.OrganizationUid == uid);
            }
            catch (Exception error)
            {
                string errorMessage = $"GetOrgSignatureTemplateByUIDAsync:: Database Exception: {error}";
                Logger.LogError(error, errorMessage);
                return null;
            }
        }

        public async Task<IEnumerable<OrgSignatureTemplate>> GetAllOrgSignatureTemplateAsync()
        {
            try
            {
                return await Context.Set<OrgSignatureTemplate>().AsNoTracking().ToListAsync();
            }
            catch (Exception error)
            {
                string errorMessage = $"GetAllOrgSignatureTemplateAsync:: Database Exception: {error}";
                Logger.LogError(error, errorMessage);
                return null;
            }
        }

        public async Task<IEnumerable<OrgSignatureTemplate>> GetAllOrgSignatureTemplateByUIDAsync(string uid)
        {
            try
            {
                return await Context.Set<OrgSignatureTemplate>().AsNoTracking().Where(u => u.OrganizationUid == uid).ToListAsync();
            }
            catch (Exception error)
            {
                string errorMessage = $"GetAllOrgSignatureTemplateByUIDAsync:: Database Exception: {error}";
                Logger.LogError(error, errorMessage);
                return null;
            }
        }

        public async Task<OrgSignatureTemplate?> AddOrgSignatureTemplateAsync(OrgSignatureTemplate model)
        {
            try
            {
                var voter = await Context.Set<OrgSignatureTemplate>().AddAsync(model);
                var addedOrgSignatureTemplate = voter.Entity;
                await Context.SaveChangesAsync();
                return addedOrgSignatureTemplate;
            }
            catch (Exception error)
            {
                string errorMessage = $"AddOrgSignatureTemplateAsync:: Database Exception: {error}";
                Logger.LogError(error, errorMessage);
                return null;
            }
        }

        public OrgSignatureTemplate AddOrgSignatureTemplate(OrgSignatureTemplate model)
        {
            try
            {
                Context.Set<OrgSignatureTemplate>().Add(model);
                Context.SaveChanges();
                return model;
            }
            catch (Exception error)
            {
                string errorMessage = $"AddOrgSignatureTemplate:: Database Exception: {error}";
                Logger.LogError(error, errorMessage);
                return null;
            }
        }

        public async Task<OrgSignatureTemplate> UpdateOrgSignatureTemplate(OrgSignatureTemplate model)
        {
            try
            {
                var existingEntity = await Context.Set<OrgSignatureTemplate>().FindAsync(model.Id);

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
                string errorMessage = $"UpdateOrgSignatureTemplate:: Database Exception: {error}";
                Logger.LogError(error, errorMessage);
                return null;
            }
        }

        public bool RemoveOrgSignatureTemplate(OrgSignatureTemplate model)
        {
            try
            {
                Context.Set<OrgSignatureTemplate>().Remove(model);
                Context.SaveChanges();
                return true;
            }
            catch (Exception error)
            {
                string errorMessage = $"RemoveOrgSignatureTemplate:: Database Exception: {error}";
                Logger.LogError(error, errorMessage);
                return false;
            }
        }

        public async Task<bool> RemoveOrgSignatureTemplateById(int id)
        {
            try
            {
                var entity = await Context.Set<OrgSignatureTemplate>().FindAsync(id);

                if (entity == null)
                {
                    return false; // The entity with the given ID was not found.
                }

                Context.Set<OrgSignatureTemplate>().Remove(entity);
                await Context.SaveChangesAsync();

                return true; // Entity successfully removed.
            }
            catch (Exception error)
            {
                string errorMessage = $"RemoveOrgSignatureTemplateById:: Database Exception: {error}";
                Logger.LogError(error, errorMessage);
                return false; // An error occurred while trying to remove the entity.
            }
        }

    }
}
