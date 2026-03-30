using EnterpriseGatewayPortal.Core.Domain.Models;
using EnterpriseGatewayPortal.Core.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Globalization;

namespace EnterpriseGatewayPortal.Core.Persistance.Repositories
{

    public class AdminLogRepository : GenericRepository<AdminLog, EnterprisegatewayportalDbContext>, IAdminLogRepository
    {
        public AdminLogRepository(ILogger logger, EnterprisegatewayportalDbContext context) : base(context, logger)
        {
        }

        public async Task<AdminLog?> AddAdminLogAsync(AdminLog adminLog)
        {
            try
            {
                var adminlog = await Context.Set<AdminLog>().AddAsync(adminLog);
                var addedAdminLogs = adminlog.Entity;
                await Context.SaveChangesAsync();
                return addedAdminLogs;
            }
            catch (Exception error)
            {
                string errorMessage = $"AddAdminLogAsync:: Database Exception: {error.Message}";
                Logger.LogError(error, errorMessage);
                return null;
            }
        }

        public async Task<IEnumerable<AdminLog>> GetLatestLogsAsync(int count)
        {
            try
            {
                return await Context.AdminLogs
                            .OrderByDescending(log => log.Timestamp)
                            .Take(count)
                            .ToListAsync();
            }
            catch (Exception error)
            {
                string errorMessage = $"GetLatestLogsAsync:: Database Exception: {error.Message}";
                Logger.LogError(error, errorMessage);
                return null;
            }

        }

        public async Task<List<AdminLog>> GetLocalAdminLogReportByTimeStampAsync(string startDate, string endDate, string userName, string moduleName, int page, int perPage)
        {
            try
            {
                var startDateTime = DateTime.Parse(startDate, CultureInfo.InvariantCulture).ToUniversalTime();
                var endDateTime = DateTime.Parse(endDate, CultureInfo.InvariantCulture).ToUniversalTime();

                return await Context
                    .AdminLogs
                    .Where(log => log.Timestamp.HasValue &&
                                  log.Timestamp >= startDateTime &&
                                  log.Timestamp <= endDateTime &&
                                  (string.IsNullOrEmpty(userName) || log.Username == userName) &&
                                  (string.IsNullOrEmpty(moduleName) || log.Modulename == moduleName))
                    // .OrderBy(log => log.Id)
                    .OrderByDescending(u => u.Timestamp)
                    .Skip((page - 1) * perPage)
                    .Take(perPage)
                    .ToListAsync();
            }
            catch (Exception error)
            {
                string errorMessage = $"GetLocalAdminLogReportByTimeStampAsync:: Database Exception: {error.Message}";
                Logger.LogError(error, errorMessage);
                return null;
            }
        }

        public async Task<int> GetTotalLogCountAsync(string startDate, string endDate, string userName, string moduleName)
        {
            try
            {
                var startDateTime = DateTime.Parse(startDate, CultureInfo.InvariantCulture).ToUniversalTime();
                var endDateTime = DateTime.Parse(endDate, CultureInfo.InvariantCulture).ToUniversalTime();

                // Build the query
                var query = Context.AdminLogs.AsQueryable();

                query = query.Where(log =>
                            log.Timestamp.HasValue &&
                            log.Timestamp >= startDateTime &&
                            log.Timestamp <= endDateTime);

                if (!string.IsNullOrEmpty(userName))
                {
                    query = query.Where(log => log.Username == userName);
                }

                if (!string.IsNullOrEmpty(moduleName))
                {
                    query = query.Where(log => log.Modulename == moduleName);
                }
                return await query.CountAsync();
            }
            catch (Exception ex)
            {
                string errorMessage = $"GetTotalLogCountAsync:: Database Exception: {ex.Message}";
                Logger.LogError(ex, errorMessage);
                return 0;
            }
        }

        public async Task<string[]> GetAllAdminLogUserNames(string request)
        {
            try
            {
                var adminLogs = await Context.AdminLogs
                    .Where(x => request != null && x.Username.Contains(request))
                    .ToListAsync(); // Fetch data into memory

                var result = adminLogs
                    .GroupBy(x => x.Username) // Group by UserName
                 .SelectMany(group =>
                 {
                     var distinctUUIDs = group.Select(r => r.Identifier).Distinct().ToList();

                     if (distinctUUIDs.Count == 1)
                     {
                         // All UUIDs are the same, take the latest record
                         return group
                                .OrderByDescending(r => r.Timestamp) // Adjust this to your date field
                             .Take(1)
                             .Select(r => $"{r.Username}({r.Identifieremail})");
                     }
                     else
                     {
                         return group
                             .Select(r => $"{r.Username}({r.Identifieremail})")
                             .Distinct();
                     }
                 })
                 .ToArray();

                return result;
            }
            catch (Exception error)
            {
                string errorMessage = $"GetAllAdminLogUserNames:: Database Exception: {error.Message}";
                Logger.LogError(error, errorMessage);
                return null;
            }

        }

    }
}
