using System.Collections.ObjectModel;
using System.ComponentModel;

namespace JsonToDbComparison;

public class ApiEmployeeViewModel : INotifyPropertyChanged
{
    private ObservableCollection<Employee> dataCollection;
    public ObservableCollection<Employee> DataCollection
    {
        get { return dataCollection; }
        set
        {
            if (dataCollection != value)
            {
                dataCollection = value;
                OnPropertyChanged(nameof(DataCollection));
            }
        }
    }

    private ObservableCollection<Employee> dbDataCollection;
    public ObservableCollection<Employee> DbDataCollection
    {
        get { return dbDataCollection; }
        set
        {
            if (dbDataCollection != value)
            {
                dbDataCollection = value;
                OnPropertyChanged(nameof(DbDataCollection));
            }
        }
    }

    private string jsonAPIEmployee;
    public string JsonAPIEmployee
    {
        get => jsonAPIEmployee;
        set
        {
            if (string.IsNullOrEmpty(value))
            {
                jsonAPIEmployee = value;
                OnPropertyChanged(nameof(JsonAPIEmployee));
            }
        }
    }

    // Implement INotifyPropertyChanged
    public event PropertyChangedEventHandler PropertyChanged;
    protected void OnPropertyChanged(string propertyName)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
