using EnterpriseGatewayPortal.Core.Domain.Models;
using EnterpriseGatewayPortal.Core.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace EnterpriseGatewayPortal.Core.Persistance.Repositories
{
    public class UserRepository : GenericRepository<User, EnterprisegatewayportalDbContext>, IUserRepository
    {
        public UserRepository(ILogger logger, EnterprisegatewayportalDbContext context) : base(context, logger) { }

        public async Task<User> GetUserByIdAsync(int id)
        {
            try
            {
                return await GetByIdAsync(id);
            }
            catch (Exception error)
            {
                string errorMessage = $"GetUserByIdAsync:: Database Exception: {error}";
                Logger.LogError(error, errorMessage);
                return null;
            }
        }

        public async Task<User> GetUserbyUuidAsync(string uuid)
        {
            try
            {
                return await Context.Users.AsNoTracking().SingleOrDefaultAsync(uu => uu.Uuid == uuid);
            }
            catch (Exception error)
            {
                string errorMessage = $"GetUserbyUuidAsync:: Database Exception: {error}";
                Logger.LogError(error, errorMessage);
                return null;
            }
        }

        public User GetUserById(int id)
        {
            try
            {
                return GetById(id);
            }
            catch (Exception error)
            {
                string errorMessage = $"GetUserById:: Database Exception: {error}";
                Logger.LogError(error, errorMessage);
                return null;
            }
        }

        public async Task<IEnumerable<User>> GetAllUserAsync()
        {
            try
            {
                return await GetAllAsync();
            }
            catch (Exception error)
            {
                string errorMessage = $"GetAllUserAsync:: Database Exception: {error}";
                Logger.LogError(error, errorMessage);
                return null;
            }
        }

        public async Task AddUserAsync(User model)
        {
            try
            {
                await AddAsync(model);
            }
            catch (Exception error)
            {
                string errorMessage = $"AddUserAsync:: Database Exception: {error}";
                Logger.LogError(error, errorMessage);
            }
        }

        public void AddUser(User model)
        {
            try
            {
                Add(model);
            }
            catch (Exception error)
            {
                string errorMessage = $"AddUser:: Database Exception: {error}";
                Logger.LogError(error, errorMessage);
            }
        }

        public void UpdateUser(User model)
        {
            try
            {
                Update(model);
            }
            catch (Exception error)
            {
                string errorMessage = $"UpdateUser:: Database Exception: {error}";
                Logger.LogError(error, errorMessage);
            }
        }

        public void ReloadUser(User model)
        {
            try
            {
                Reload(model);
            }
            catch (Exception error)
            {
                string errorMessage = $"ReloadUser:: Database Exception: {error}";
                Logger.LogError(error, errorMessage);
            }
        }
        public void RemoveUser(User model)
        {
            try
            {
                Remove(model);
            }
            catch (Exception error)
            {
                string errorMessage = $"RemoveUser:: Database Exception: {error}";
                Logger.LogError(error, errorMessage);
            }
        }
        public async Task<User> IsUserExist(string Email)
        {
            try
            {
                return await Context.Users.AsNoTracking().SingleOrDefaultAsync(uu => uu.Email == Email && uu.Status != "DELETED");
            }
            catch (Exception error)
            {
                string errorMessage = $"IsUserExist:: Database Exception: {error}";
                Logger.LogError(error, errorMessage);
                return null;
            }
        }
        public async Task<User> GetUserbyPhoneno(string Phoneno)
        {
            try
            {
                return await Context.Users.AsNoTracking().SingleOrDefaultAsync(uu => uu.MobileNumber == Phoneno);
            }
            catch (Exception error)
            {
                string errorMessage = $"GetUserbyPhoneno:: Database Exception: {error}";
                Logger.LogError(error, errorMessage);
                return null;
            }
        }
        public async Task<bool> IsUserExistsbyEmailAsync(string Email)
        {
            try
            {
                return await Context.Users
                    .AsNoTracking().AnyAsync(u => u.Email == Email);
            }
            catch (Exception error)
            {
                string errorMessage = $"IsUserExistsbyEmailAsync:: Database Exception: {error}";
                Logger.LogError(error, errorMessage);
                return false;
            }
        }

        public async Task<bool> IsUserExistsbyPhonenoAsync(string MobileNumber)
        {
            try
            {
                return await Context.Users
                    .AsNoTracking().AnyAsync(u => u.MobileNumber == MobileNumber);
            }
            catch (Exception error)
            {
                string errorMessage = $"IsUserExistsbyPhonenoAsync:: Database Exception: {error}";
                Logger.LogError(error, errorMessage);
                return false;
            }
        }
        public async Task<List<User>> GetAllUsersWithRolesAsync()
        {
            try
            {
                var list = await Context.Users.AsNoTracking()
                    .Where(x => x.Status != "DELETED")
                    .Include(u => u.Role).ToListAsync();

                return list;
            }
            catch (Exception error)
            {
                string errorMessage = $"GetAllUsersWithRolesAsync:: Database Exception: {error}";
                Logger.LogError(error, errorMessage);
                return null;
            }
        }
    }
}
