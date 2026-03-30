using EnterpriseGatewayPortal.Core.Domain.Models;
using EnterpriseGatewayPortal.Core.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;


namespace EnterpriseGatewayPortal.Core.Persistance.Repositories
{
    public class BeneficiariesRepository : GenericRepository<Beneficiary, EnterprisegatewayportalDbContext>, IBeneficiariesRepository
    {
        public BeneficiariesRepository(ILogger logger, EnterprisegatewayportalDbContext context) : base(context, logger)
        {
        }

        public async Task<IEnumerable<Beneficiary>> GetAllBeneficiariesAsync()
        {
            try
            {
                return await Context.Set<Beneficiary>().AsNoTracking().ToListAsync();
            }
            catch (Exception error)
            {
                string errorMessage = $"GetAllBeneficiariesAsync:: Database Exception: {error}";
                Logger.LogError(error, errorMessage);
                return null;
            }
        }
        public async Task<IEnumerable<Beneficiary>> GetAllBeneficiariesBySponsorDigitalIdAsync(string org_id)
        {
            try
            {
                return await Context.Beneficiaries
                    .Where(u => u.SponsorDigitalId == org_id && u.Status == "ACTIVE")
                    .OrderByDescending(u => u.CreatedOn)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                string errorMessage = $"GetAllBeneficiariesBySponsorDigitalIdAsync:: Database Exception: {ex}";
                Logger.LogError(ex, errorMessage);
                return null; // Re-throw the exception to propagate it up the call stack
            }
        }

        public async Task<bool> IsBeneficiaryEmailExistsAsync(string email)
        {
            try
            {
                return await Context.Beneficiaries.AsNoTracking().AnyAsync(u => u.BeneficiaryUgpassEmail == email);
            }
            catch (Exception error)
            {
                string errorMessage = $"IsBeneficiaryEmailExistsAsync:: Database Exception: {error}";
                Logger.LogError(error, errorMessage);
                return false;
            }
        }
        public async Task<Beneficiary?> AddBeneficiariaryUserAsync(Beneficiary model)
        {
            try
            {
                var voter = await Context.Set<Beneficiary>().AddAsync(model);
                var addedBeneficiaryUser = voter.Entity;
                await Context.SaveChangesAsync();
                return addedBeneficiaryUser;
            }
            catch (Exception error)
            {
                string errorMessage = $"AddBeneficiariaryUserAsync:: Database Exception: {error}";
                Logger.LogError(error, errorMessage);
                return null;
            }
        }

        public async Task<List<Beneficiary>> AddMultipleBeneficiaryUsersListAsync(List<Beneficiary> models)
        {
            try
            {
                await Context.Set<Beneficiary>().AddRangeAsync(models);
                await Context.SaveChangesAsync();
                return models;
            }
            catch (Exception error)
            {
                string errorMessage = $"AddMultipleBeneficiaryUsersListAsync:: Database Exception: {error}";
                Logger.LogError(error, errorMessage);
                return null;
            }
        }

        public async Task<Beneficiary> GetBeneficiariesByIdAsync(int id)
        {
            try
            {
                return await Context.Set<Beneficiary>()
                            .Include(b => b.BeneficiaryValidities).AsNoTracking()
                            .FirstOrDefaultAsync(b => b.Id == id);
            }
            catch (Exception error)
            {
                string errorMessage = $"GetBeneficiariesByIdAsync:: Database Exception: {error}";
                Logger.LogError(error, errorMessage);
                return null;
            }
        }
        public async Task<Beneficiary> UpdateBeneficiaries(Beneficiary model) //on-going code
        {
            try
            {
                var existingEntity = await Context.Beneficiaries
                    .Include(b => b.BeneficiaryValidities)
                    .FirstOrDefaultAsync(b => b.Id == model.Id);


                if (existingEntity != null)
                {
                    // Update the Beneficiary's main properties
                    Context.Entry(existingEntity).Property(e => e.SponsorDigitalId).CurrentValue = model.SponsorDigitalId;
                    Context.Entry(existingEntity).Property(e => e.SponsorName).CurrentValue = model.SponsorName;
                    Context.Entry(existingEntity).Property(e => e.SponsorType).CurrentValue = model.SponsorType;
                    Context.Entry(existingEntity).Property(e => e.SponsorExternalId).CurrentValue = model.SponsorExternalId;
                    Context.Entry(existingEntity).Property(e => e.BeneficiaryDigitalId).CurrentValue = model.BeneficiaryDigitalId;
                    Context.Entry(existingEntity).Property(e => e.BeneficiaryName).CurrentValue = model.BeneficiaryName;
                    Context.Entry(existingEntity).Property(e => e.BeneficiaryType).CurrentValue = model.BeneficiaryType;
                    Context.Entry(existingEntity).Property(e => e.SponsorPaymentPriorityLevel).CurrentValue = model.SponsorPaymentPriorityLevel;
                    Context.Entry(existingEntity).Property(e => e.BeneficiaryNin).CurrentValue = model.BeneficiaryNin;
                    Context.Entry(existingEntity).Property(e => e.BeneficiaryPassport).CurrentValue = model.BeneficiaryPassport;
                    Context.Entry(existingEntity).Property(e => e.BeneficiaryMobileNumber).CurrentValue = model.BeneficiaryMobileNumber;
                    Context.Entry(existingEntity).Property(e => e.BeneficiaryOfficeEmail).CurrentValue = model.BeneficiaryOfficeEmail;
                    Context.Entry(existingEntity).Property(e => e.BeneficiaryUgpassEmail).CurrentValue = model.BeneficiaryUgpassEmail;
                    Context.Entry(existingEntity).Property(e => e.BeneficiaryConsentAcquired).CurrentValue = model.BeneficiaryConsentAcquired;
                    Context.Entry(existingEntity).Property(e => e.SignaturePhoto).CurrentValue = model.SignaturePhoto;
                    Context.Entry(existingEntity).Property(e => e.Designation).CurrentValue = model.Designation;
                    Context.Entry(existingEntity).Property(e => e.Status).CurrentValue = model.Status;
                    Context.Entry(existingEntity).Property(e => e.CreatedOn).CurrentValue = model.CreatedOn;
                    Context.Entry(existingEntity).Property(e => e.UpdatedOn).CurrentValue = model.UpdatedOn;

                    // Save changes to the context
                    await Context.SaveChangesAsync();

                    // Return the updated entity
                    return existingEntity;
                }

                return null;
            }
            catch (Exception error)
            {
                string errorMessage = $"UpdateBeneficiaries:: Database Exception: {error}";
                Logger.LogError(error, errorMessage);
                return null;
            }
        }

    }
}
