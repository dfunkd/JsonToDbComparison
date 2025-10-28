using System.Xml.Serialization;

namespace JsonToDbComparison;
public class APIEmployee
{
    public string DomainName { get; set; }

    public List<Employee> Employees { get; set; }
}

public class Employee
{
    public string Id { get; set; }
    public string EmployeeId { get; set; }
    public string FirstName { get; set; }
    public string MiddleName { get; set; }
    public string LastName { get; set; }
    public string Address1 { get; set; }
    public string Address2 { get; set; }
    public string City { get; set; }
    public string State { get; set; }
    public string Zip { get; set; }
    public string PrimaryPhone { get; set; }
    public string WorkPrimaryPhone { get; set; }
    public string WorkSecondaryPhone { get; set; }
    public int Stage { get; set; }
    public string DepartmentId { get; set; }
    public string ManagerId { get; set; }
    public string EmployeeType { get; set; }
    public string EmployeeTypeDescription { get; set; }
    public string HireDate { get; set; }  // Can use DateTime if format is always valid
    public string FileNumber { get; set; }
    public string EffectiveDate { get; set; }
    public string TerminateDate { get; set; }
    public string SeniorityDate { get; set; }
    public string PayGroup { get; set; }
    public string Dispatch { get; set; }
    public string Status { get; set; }
    public DateTime ModifiedDate { get; set; }
    public DateTime CreatedDate { get; set; }
}
