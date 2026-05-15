using Lab_3_mobile.Models;
using Lab_3_mobile.Repositories;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace Lab_3_mobile.ViewModels;

public partial class AircraftListViewModel : ObservableObject
{
    private readonly IAircraftRepository _repository;

    [ObservableProperty]
    private ObservableCollection<Aircraft> _aircrafts = [];

    [ObservableProperty]
    private Aircraft? _selectedAircraft;

    [ObservableProperty]
    private bool _isLoading;

    [ObservableProperty]
    private string _errorMessage = string.Empty;

    [ObservableProperty]
    private bool _hasError;

    public AircraftListViewModel(IAircraftRepository repository)
    {
        _repository = repository;
    }

    [RelayCommand]
    public async Task LoadAircraftsAsync()
    {
        try
        {
            IsLoading = true;
            HasError = false;
            var list = await _repository.GetAllAsync();
            Aircrafts = new ObservableCollection<Aircraft>(list);
        }
        catch
        {
            HasError = true;
            ErrorMessage = "Помилка в опрацюванні запиту";
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    public async Task DeleteAircraftAsync(Aircraft aircraft)
    {
        try
        {
            HasError = false;
            var success = await _repository.DeleteAsync(aircraft.Id);
            if (success)
                Aircrafts.Remove(aircraft);
            else
            {
                HasError = true;
                ErrorMessage = "Помилка в опрацюванні запиту";
            }
        }
        catch
        {
            HasError = true;
            ErrorMessage = "Помилка в опрацюванні запиту";
        }
    }
}
