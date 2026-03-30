using EnterpriseGatewayPortal.Core.Domain.Services;
using EnterpriseGatewayPortal.Core.DTOs;
using EnterpriseGatewayPortal.Web.Constants;
using EnterpriseGatewayPortal.Web.Enums;
using EnterpriseGatewayPortal.Web.ExtensionMethods;
using EnterpriseGatewayPortal.Web.Utilities;
using EnterpriseGatewayPortal.Web.ViewModel.AdminLogReports;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace EnterpriseGatewayPortal.Web.Controllers
{
    [Authorize]
    public class AdminLogReportsController : BaseController
    {
        

        private readonly Core.Utilities.BackgroundService _backgroundService;
        private readonly IAdminLogService _adminLogService;
        public AdminLogReportsController(Core.Utilities.BackgroundService backgroundService,
            IAdminLogService adminLogService) : base(adminLogService)
        {
            _backgroundService = backgroundService;
            _adminLogService = adminLogService;
        }

        [HttpGet]

        public IActionResult Reports()
        {
            return View(new AdminLogReportViewModel());
        }

        [HttpGet]
        public async Task<string[]> GetAdminLogNames(string searchUser)
        {
            return await _adminLogService.GetAllAdminLogNames(searchUser);
        }

        [HttpGet]
        public JsonResult ExportAdminReports(string exportType)
        {
            
            string logMessage;

            var definition = new
            {
                UserName = "",
                ModuleName = "",
                StartDate = "",
                EndDate = "",
                PerPage = 0,
                TotalCount = 0
            };

            var json = TempData[TempDataKeys.SearchAdminReports] as string;

            if (string.IsNullOrEmpty(json))
            {
                throw new InvalidOperationException("SearchAdminReports Temp data cannot be null");
            }

            var searchDetails = JsonConvert.DeserializeAnonymousType(json, definition);
            TempData.Keep(TempDataKeys.SearchAdminReports);

            if (searchDetails.TotalCount > 1000000)
            {
                // Push the log to Admin Log Server
                logMessage = $"Failed to export admin report";
                SendAdminLog(ModuleNameConstants.AdminReports, ServiceNameConstants.AdminReports,
                    "Export Admin Reports", LogMessageType.FAILURE.GetValue(), logMessage, UUID, Email);

                return Json(new { Status = "Failed", Title = "Export Admin Report", Message = "Cannot export more than 1 million records at a time. Please select another filter" });
            }

            string fullName = base.FullName;
            string email = base.Email;
            ExportAdminReportDTO reportDTO = new ExportAdminReportDTO()
            {
                ExportType = exportType,
                Name = fullName,
                Email = email,
                StartDate = searchDetails.StartDate,
                EndDate = searchDetails.EndDate,
                UserName = searchDetails.UserName,
                ModuleName = searchDetails.ModuleName,
                TotalCount = searchDetails.TotalCount
            };
            _backgroundService.FireAndForgetAsync<DataExportService>(async (sender) =>
            {
                await sender.ExportAdminReportToFile(reportDTO);
            });

            return Json(new { Status = "Success", Title = "Export Admin Report", Message = "Your request has been processed successfully. Please check your email to download the reports" });
        }

        [HttpGet]
        public PartialViewResult ExportTypes()
        {
            return PartialView("_AdminExportTypes");
        }

        [HttpGet]
        public async Task<IActionResult> ReportsByPage(int page)
        {
            // Ensure model binding succeeded before proceeding (fix for S6967)
            if (!ModelState.IsValid)
            {
                // Preserve TempData entry if present so client can retry or inspect
                if (TempData.ContainsKey(TempDataKeys.SearchAdminReports))
                {
                    TempData.Keep(TempDataKeys.SearchAdminReports);
                }

                return NotFound(ModelState);
            }
            string logMessage;

            var definition = new
            {
                UserName = "",
                ModuleName = "",
                StartDate = "",
                EndDate = "",
                PerPage = 0,
                TotalCount = 0
            };

            var json = TempData[TempDataKeys.SearchAdminReports] as string;

            if (string.IsNullOrEmpty(json))
                throw new InvalidOperationException("SearchAdminReports Temp data cannot be null.");

            var searchDetails = JsonConvert.DeserializeAnonymousType(json, definition);
            TempData.Keep(TempDataKeys.SearchAdminReports);

            var localLogReports = await _adminLogService.GetLocalAdminLogReportsAsync(searchDetails.StartDate,
                        searchDetails.EndDate,
                        searchDetails.UserName,
                        searchDetails.ModuleName,
                        page,
                        searchDetails.PerPage);
            if (localLogReports == null)
            {
                // Push the log to Admin Log Server
                logMessage = $"Failed to get admin reports";
                SendAdminLog(ModuleNameConstants.AdminReports, ServiceNameConstants.AdminReports,
                    "Get Admin Reports", LogMessageType.FAILURE.GetValue(), logMessage, UUID, Email);

                return NotFound();
            }


            AdminLogReportViewModel viewModel = new AdminLogReportViewModel
            {
                UserName = searchDetails.UserName,
                ModuleName = Enum.TryParse<ModuleName>(searchDetails.ModuleName, out var outServiceName) ? outServiceName : (ModuleName?)null,
                StartDate = Convert.ToDateTime(searchDetails.StartDate),
                EndDate = Convert.ToDateTime(searchDetails.EndDate),
                PerPage = searchDetails.PerPage,
                Reports = localLogReports
            };

            // Push the log to Admin Log Server
            logMessage = $"Successfully received admin reports";
            SendAdminLog(ModuleNameConstants.AdminReports, ServiceNameConstants.AdminReports,
                "Get Admin Reports", LogMessageType.SUCCESS.GetValue(), logMessage, UUID, Email);
            if (TempData.ContainsKey(TempDataKeys.SearchAdminReports))
            {
                TempData.Keep(TempDataKeys.SearchAdminReports);
            }
            return View("Reports", viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ReportsByPage(AdminLogReportViewModel viewModel, int page)
        {
            // Ensure model binding succeeded before proceeding (fix for S6967)
            if (!ModelState.IsValid)
            {
                // Preserve TempData entry if present so client can retry or inspect
                if (TempData.ContainsKey(TempDataKeys.SearchAdminReports))
                {
                    TempData.Keep(TempDataKeys.SearchAdminReports);
                }

                return BadRequest(ModelState);
            }
            var start = viewModel.StartDate!.Value;
            var end = viewModel.EndDate!.Value.AddDays(1).AddSeconds(-1);

            var reports = await _adminLogService.GetLocalAdminLogReportsAsync(
                start.ToString("yyyy-MM-dd HH:mm:ss"),
                end.ToString("yyyy-MM-dd HH:mm:ss"),
                viewModel?.UserName ?? string.Empty,
                viewModel.ModuleName?.GetValue() ?? string.Empty,
                page + 1,
                viewModel.PerPage
            );
            TempData[TempDataKeys.SearchAdminReports] = JsonConvert.SerializeObject(
                new
                {
                    //UserName = viewModel.UserName,
                    UserName = viewModel?.UserName,
                    ModuleName = viewModel.ModuleName!.GetValue() ?? "ALL",
                    StartDate = viewModel.StartDate.Value.ToString("yyyy-MM-dd 00:00:00"),
                    EndDate = viewModel.EndDate.Value.ToString("yyyy-MM-dd 23:59:59"),
                    PerPage = viewModel.PerPage,
                    TotalCount = reports.TotalCount
                });

            viewModel.Reports = reports;
            return PartialView("_AdminReportsTable", reports);
        }

        private static class TempDataKeys
        {
            public const string SearchAdminReports = "SearchAdminReports";
        }

    }

    
}
