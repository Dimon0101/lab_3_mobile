using Lab_3_mobile.Models;
using Lab_3_mobile.ViewModels;

namespace Lab_3_mobile.Views;

public partial class AircraftDetailPage : ContentPage
{
    private readonly AircraftDetailViewModel _viewModel;

    public AircraftDetailPage(AircraftDetailViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = _viewModel;
    }

    /// <summary>Відкрити сторінку для створення нового запису</summary>
    public void InitializeForCreate()
    {
        _viewModel.Initialize(new Aircraft(), viewOnly: false);
    }

    /// <summary>Відкрити сторінку для перегляду або редагування</summary>
    public void InitializeForEdit(Aircraft aircraft, bool viewOnly)
    {
        _viewModel.Initialize(aircraft, viewOnly);
    }

    private void OnSwitchToEditClicked(object sender, EventArgs e)
    {
        _viewModel.SwitchToEdit();
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        bool success = await _viewModel.SaveAsync();
        if (success)
        {
            await DisplayAlert(
                "Успішно",
                _viewModel.Id == 0 ? "Літак успішно додано!" : "Зміни збережено!",
                "OK");
            await Navigation.PopAsync();
        }
    }

    private async void OnCancelClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}
