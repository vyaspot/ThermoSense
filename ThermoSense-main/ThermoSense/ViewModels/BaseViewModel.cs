using System.Collections;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Runtime.CompilerServices;

namespace ThermoSense.ViewModels;

public abstract partial class BaseViewModel : INotifyPropertyChanged, INotifyDataErrorInfo
{
    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string? name = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

    protected bool SetProperty<T>(ref T backingField, T value, [CallerMemberName] string? propertyName = null, Action? onChanged = null)
    {
        if (EqualityComparer<T>.Default.Equals(backingField, value))
            return false;

        backingField = value;
        onChanged?.Invoke();
        OnPropertyChanged(propertyName);
        return true;
    }

    private readonly Dictionary<string, List<string>> _errors = [];

    public bool HasErrors => _errors.Count > 0;
    public event EventHandler<DataErrorsChangedEventArgs>? ErrorsChanged;

    public IEnumerable GetErrors(string? propertyName)
    {
        if (!string.IsNullOrEmpty(propertyName) && _errors.TryGetValue(propertyName, out List<string>? value))
        {
            return value;
        }

        return Enumerable.Empty<string>();
    }

    public IEnumerable GetAllErrors()
    {
        return _errors.Values.SelectMany(e => e);
    }

    protected void AddError(string propertyName, string error)
    {
        if (!_errors.TryGetValue(propertyName, out List<string>? value))
        {
            value = [];
            _errors[propertyName] = value;
        }

        if (!value.Contains(error))
        {
            value.Add(error);
            OnErrorsChanged(propertyName);
        }
    }

    protected void ClearErrors(string propertyName)
    {
        if (_errors.Remove(propertyName))
        {
            OnErrorsChanged(propertyName);
        }
    }

    public void ClearAllErrors()
    {
        var propertyNames = _errors.Keys.ToList();
        _errors.Clear();
        foreach (var propertyName in propertyNames)
        {
            OnErrorsChanged(propertyName);
        }
    }

    private void OnErrorsChanged(string propertyName) =>
        ErrorsChanged?.Invoke(this, new DataErrorsChangedEventArgs(propertyName));

    // validations
    protected void ValidateProperty(object? value, [CallerMemberName] string propertyName = "")
    {
        if (string.IsNullOrWhiteSpace(propertyName))
            return;

        ClearErrors(propertyName);

        var context = new ValidationContext(this)
        {
            MemberName = propertyName
        };

        var results = new List<ValidationResult>();
        Validator.TryValidateProperty(value, context, results);

        foreach (var result in results)
        {
            AddError(propertyName, result.ErrorMessage ?? "Invalid value.");
        }
    }

    public bool ValidateAllProperties()
    {
        ClearAllErrors();

        var context = new ValidationContext(this);
        var results = new List<ValidationResult>();

        bool isValid = Validator.TryValidateObject(
            this,
            context,
            results,
            validateAllProperties: true
        );

        foreach (var result in results)
        {
            var memberNames = result.MemberNames?.Any() == true
                ? result.MemberNames
                : [string.Empty];

            foreach (var name in memberNames)
            {
                AddError(name, result.ErrorMessage ?? "Invalid value.");
            }
        }

        return isValid;
    }
}
