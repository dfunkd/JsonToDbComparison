using Microsoft.Win32;
using System.Text.Json;
using System.Windows;

namespace JsonToDbComparison;

public partial class MainWindow : Window
{
    APIEmployee? employees = null;
    IService service;

    public MainWindow()
    {
        InitializeComponent();
    }

    private async void OnLoadJson(object sender, RoutedEventArgs e)
    {
        if (DataContext is ApiEmployeeViewModel vm)
        {
            OpenFileDialog f = new() { Filter = "JSON files (*.json)|*.json|All files (*.*)|*.*\"" };
            if (f.ShowDialog() == true)
            {
                string filePath = f.FileName;
                string json = System.IO.File.ReadAllText(filePath);

                employees = JsonSerializer.Deserialize<APIEmployee>(json);
                vm.DataCollection = employees != null ? [.. employees.Employees] : [];

                if (employees is not null &&  employees.Employees.Any())
                {
                    List<int> ids = [];
                    foreach (Employee employee in employees.Employees)
                        if (int.TryParse(employee.EmployeeId, out int id))
                            ids.Add(id);

                    service = new Service();
                    vm.DbDataCollection = [.. await service.GetEmployeesAsync(ids, default)];
                }
            }
        }
    }
}