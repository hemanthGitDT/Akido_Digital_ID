using ClosedXML.Excel;
using EnterpriseGatewayPortal.Core.Domain.Services;
using EnterpriseGatewayPortal.Core.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using System.Data;
using System.Security.Claims;
using System.Text;

namespace EnterpriseGatewayPortal.Web.Controllers
{
    public class BaseController : Controller
    {
        

        protected BaseController(IAdminLogService adminLogService)
        {
            
        }
        [NonAction]
        protected virtual void SendAdminLog(string moduleName, string serviceName, string activityName,
        string logMessageType, string logMessage, string identifier, string identifierName, string dataTransformation = null, string userName = null)
        {
            userName = !string.IsNullOrEmpty(userName) ? userName : FullName;

            var adminLogDTO = new AdminLogDTO
            {
                ActivityName = activityName,
                ModuleName = moduleName,
                ServiceName = serviceName,
                LogMessage = logMessage,
                LogMessageType = logMessageType,
                UserName = userName,
                Identifier = identifier,
                IdentifierName = identifierName,
                DataTransformation = dataTransformation,
            };

            // Create a new DI scope so the background task gets its own DbContext
            // instead of using the request-scoped one that gets disposed after the response.
            var scopeFactory = HttpContext.RequestServices.GetRequiredService<IServiceScopeFactory>();
            _ = Task.Run(async () =>
            {
                using var scope = scopeFactory.CreateScope();
                var adminLogService = scope.ServiceProvider.GetRequiredService<IAdminLogService>();
                await adminLogService.SaveAdminLogDetails(adminLogDTO);
            });
        }


        [NonAction]
        public byte[] ExportToPDF(DataTable dataTable)
        {
            byte[] result = Array.Empty<byte>();
            return result;
        }

        [NonAction]
        public byte[] ExportToExcel(DataTable dataTable)
        {
            MemoryStream stream;
            using (XLWorkbook wb = new XLWorkbook())
            {
                var ws = wb.Worksheets.Add(dataTable);
                ws.Columns().AdjustToContents();
                using (stream = new MemoryStream())
                {
                    wb.SaveAs(stream);

                }
            }
            return stream.ToArray();
        }

        [NonAction]
        public byte[] ExportToCSV(DataTable dataTable)
        {
            StringBuilder data = new StringBuilder();

            //Taking the column names.
            for (int column = 0; column < dataTable.Columns.Count; column++)
            {
                //Making sure that end of the line, shoould not have comma delimiter.
                if (column == dataTable.Columns.Count - 1)
                    data.Append(dataTable.Columns[column].ColumnName.ToString().Replace(",", ";"));
                else
                    data.Append(dataTable.Columns[column].ColumnName.ToString().Replace(",", ";") + ',');
            }

            data.Append(Environment.NewLine);//New line after appending columns.

            for (int row = 0; row < dataTable.Rows.Count; row++)
            {
                for (int column = 0; column < dataTable.Columns.Count; column++)
                {
                    ////Making sure that end of the line, shoould not have comma delimiter.
                    if (column == dataTable.Columns.Count - 1)
                        data.Append(dataTable.Rows[row][column].ToString().Replace(",", ";"));
                    else
                        data.Append(dataTable.Rows[row][column].ToString().Replace(",", ";") + ',');
                }

                //Making sure that end of the file, should not have a new line.
                if (row != dataTable.Rows.Count - 1)
                    data.Append(Environment.NewLine);
            }

            return ASCIIEncoding.ASCII.GetBytes(data.ToString());
        }

        public string FullName
        {
            get { return User.Identity.Name; }
        }

        public string UUID
        {
            get { return HttpContext.User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier).Value; }
        }

        public string Email
        {
            get { return HttpContext.User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Email).Value; }
        }
        public string Suid
        {
            get { return HttpContext.User.Claims.FirstOrDefault(c => c.Type == "Suid").Value; }
        }

        public string OrganizationName
        {
            get { return HttpContext.User.Claims.FirstOrDefault(c => c.Type == "OrganizationName").Value; }
        }
        public string EmployeeEmail
        {
            get { return HttpContext.User.Claims.FirstOrDefault(c => c.Type == "employeEmail").Value; }
        }
        public string AccessToken
        {
            get { return HttpContext.User.Claims.FirstOrDefault(c => c.Type == "AccessToken").Value; } //Ipd_Token
        }
        public string OrganizationId
        {
            get { return HttpContext.User.Claims.FirstOrDefault(c => c.Type == "OrganizationUid").Value; }
        }
    }

}
