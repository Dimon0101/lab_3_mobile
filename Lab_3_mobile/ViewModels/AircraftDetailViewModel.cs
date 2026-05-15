using Lab_3_mobile.Models;
using Lab_3_mobile.Repositories;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Lab_3_mobile.ViewModels;

public partial class AircraftDetailViewModel : ObservableObject
{
    private readonly IAircraftRepository _repository;

    // ──────────── Поля форми ────────────
    [ObservableProperty] private int _id;
    [ObservableProperty] private string _model = string.Empty;
    [ObservableProperty] private string _manufacturer = string.Empty;
    [ObservableProperty] private string _passengerCapacityText = string.Empty;
    [ObservableProperty] private string _rangeKmText = string.Empty;
    [ObservableProperty] private string _yearOfManufactureText = string.Empty;
    [ObservableProperty] private string _registrationNumber = string.Empty;
    [ObservableProperty] private AircraftStatus _selectedStatus;

    // ──────────── UI-стани ────────────
    [ObservableProperty] private bool _isViewMode;
    [ObservableProperty] private bool _isEditMode;
    [ObservableProperty] private bool _isSaving;
    [ObservableProperty] private string _errorMessage = string.Empty;
    [ObservableProperty] private bool _hasError;
    [ObservableProperty] private string _pageTitle = "Новий літак";

    public List<AircraftStatus> StatusOptions =>
        Enum.GetValues<AircraftStatus>().ToList();

    public bool IsReadOnly => IsViewMode;

    public AircraftDetailViewModel(IAircraftRepository repository)
    {
        _repository = repository;
    }

    /// <summary>Ініціалізація для перегляду або редагування існуючого запису</summary>
    public void Initialize(Aircraft aircraft, bool viewOnly = false)
    {
        Id = aircraft.Id;
        Model = aircraft.Model;
        Manufacturer = aircraft.Manufacturer;
        PassengerCapacityText = aircraft.PassengerCapacity.ToString();
        RangeKmText = aircraft.RangeKm.ToString();
        YearOfManufactureText = aircraft.YearOfManufacture.ToString();
        RegistrationNumber = aircraft.RegistrationNumber;
        SelectedStatus = aircraft.Status;

        IsViewMode = viewOnly;
        IsEditMode = !viewOnly && aircraft.Id != 0;
        PageTitle = viewOnly ? "Інформація про літак"
                  : aircraft.Id == 0 ? "Новий літак"
                  : "Редагування літака";

        OnPropertyChanged(nameof(IsReadOnly));
    }

    /// <summary>Перемкнутись із перегляду в редагування</summary>
    [RelayCommand]
    public void SwitchToEdit()
    {
        IsViewMode = false;
        IsEditMode = true;
        PageTitle = "Редагування літака";
        OnPropertyChanged(nameof(IsReadOnly));
    }

    private bool Validate(out string validationError)
    {
        if (string.IsNullOrWhiteSpace(Model))
        { validationError = "Введіть модель літака."; return false; }

        if (string.IsNullOrWhiteSpace(Manufacturer))
        { validationError = "Введіть виробника."; return false; }

        if (string.IsNullOrWhiteSpace(RegistrationNumber))
        { validationError = "Введіть реєстраційний номер."; return false; }

        if (!int.TryParse(PassengerCapacityText, out int cap) || cap < 1 || cap > 1000)
        { validationError = "Місткість: ціле число від 1 до 1000."; return false; }

        if (!int.TryParse(RangeKmText, out int range) || range < 100 || range > 20000)
        { validationError = "Дальність: від 100 до 20 000 км."; return false; }

        if (!int.TryParse(YearOfManufactureText, out int year) || year < 1900 || year > 2100)
        { validationError = "Рік виробництва: від 1900 до 2100."; return false; }

        validationError = string.Empty;
        return true;
    }

    [RelayCommand]
    public async Task<bool> SaveAsync()
    {
        HasError = false;

        if (!Validate(out var validationError))
        {
            HasError = true;
            ErrorMessage = validationError;
            return false;
        }

        try
        {
            IsSaving = true;

            // Перевірка унікальності реєстраційного номера
            bool duplicate = await _repository.ExistsRegistrationNumberAsync(
                RegistrationNumber, Id == 0 ? null : Id);

            if (duplicate)
            {
                HasError = true;
                ErrorMessage = "Літак з таким реєстраційним номером вже існує.";
                return false;
            }

            var aircraft = new Aircraft
            {
                Id = Id,
                Model = Model.Trim(),
                Manufacturer = Manufacturer.Trim(),
                PassengerCapacity = int.Parse(PassengerCapacityText),
                RangeKm = int.Parse(RangeKmText),
                YearOfManufacture = int.Parse(YearOfManufactureText),
                RegistrationNumber = RegistrationNumber.Trim().ToUpper(),
                Status = SelectedStatus
            };

            bool success = Id == 0
                ? await _repository.AddAsync(aircraft)
                : await _repository.UpdateAsync(aircraft);

            if (!success)
            {
                HasError = true;
                ErrorMessage = "Помилка в опрацюванні запиту";
                return false;
            }

            return true;
        }
        catch
        {
            HasError = true;
            ErrorMessage = "Помилка в опрацюванні запиту";
            return false;
        }
        finally
        {
            IsSaving = false;
        }
    }
}
