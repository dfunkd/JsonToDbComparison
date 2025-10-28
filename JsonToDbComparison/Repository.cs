using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Linq;

namespace JsonToDbComparison;

public interface IRepository
{
    Task<List<Employee>> GetEmployeesAsync(List<int> employeeIds, CancellationToken cancellationToken = default);
}

public class Repository : IRepository
{
    private readonly string? connectionString = string.Empty;

    public Repository()
    {
        //connectionString = ConfigurationManager.ConnectionStrings["TMW"].ConnectionString;
        connectionString = $@"Data Source=TMWPRODDB01\TMW;Initial Catalog=TMW;Integrated Security=SSPI;" +
               $@"Connection Lifetime=15;Min Pool Size=1;Max Pool Size=200;Connection Timeout=180;TrustServerCertificate=true;";
        if (connectionString is null)
            throw new Exception("Connection String was empty");
    }

    public async Task<List<Employee>> GetEmployeesAsync(List<int> employeeIds, CancellationToken cancellationToken = default)
    {
        List<Employee> ret = [];

        const string sSql = $@"
SELECT e.HREmployeeId AS EmployeeId, e.FirstName, e.LastName, e.EmailAddress AS WorkEmail, e.EmailAddress AS Email, e.DriverUserName,
	e.PhoneNumber AS PrimaryPhone, e.WorkPhoneNumber AS WorkPrimaryPhone, e.WorkCellPhoneNumber AS WorkSecondaryPhone, e.[Status], e.DepartmentId,
	e.RoleXRefId, e.DriverRoleXRefId, e.OfficeRoleXRefId, e.HireDate, e.ManagerId, m.mpp_type2 AS EmploymentStatus, m.mpp_address1 AS Address1,
	m.mpp_address2 AS Address2, m.mpp_city, m.mpp_state AS [State], m.mpp_zip AS Zip, Stage = 3
FROM Ruan.Employee AS e WITH (NOLOCK)
	LEFT OUTER JOIN ruan.RoleXref AS x WITH (NOLOCK) ON e.RoleXRefId = x.Id
	LEFT OUTER JOIN manpowerprofile AS m WITH (NOLOCK) ON m.mpp_otherid = CONVERT(VARCHAR(20), e.HREmployeeId)
";

        using IDbConnection conn = new SqlConnection(connectionString);
        if (conn.State != ConnectionState.Open)
            conn.Open();

        //var whereClause = string.Join(",", employeeIds);
        //var parms = new {  employeeIds = whereClause };

        CommandDefinition sCmd = new(sSql, null, null, 150, cancellationToken: cancellationToken);
        IEnumerable<Employee> res = await conn.QueryAsync<Employee>(sCmd);

        if (res.Any())
            foreach (Employee emp in res)
                if (int.TryParse(emp.EmployeeId, out int id) && employeeIds.Contains(id))
                    ret.Add(emp);
            //ret.AddRange(res.Where(w => int.TryParse(w.EmployeeId, out int id) && employeeIds.Contains(id)));

        return ret;
    }
}
