namespace JsonToDbComparison;

public interface IService
{
    Task<List<Employee>> GetEmployeesAsync(List<int> employeeIds, CancellationToken cancellationToken = default);
}

public class Service : IService
{
    private Repository repo;

    public Service()
    {
        repo = new Repository();
    }

    public async Task<List<Employee>> GetEmployeesAsync(List<int> employeeIds, CancellationToken cancellationToken = default)
        => await repo.GetEmployeesAsync(employeeIds, cancellationToken);
}
