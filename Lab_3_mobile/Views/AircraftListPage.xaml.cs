using Lab_3_mobile.Models;
using Lab_3_mobile.ViewModels;

namespace Lab_3_mobile.Views;

public partial class AircraftListPage : ContentPage
{
    private readonly AircraftListViewModel _viewModel;

    public AircraftListPage(AircraftListViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = _viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadAircraftsAsync();
    }

    // ──────────── Навігація: Додати ────────────
    private async void OnAddClicked(object sender, EventArgs e)
    {
        var detailPage = App.GetService<AircraftDetailPage>();
        detailPage.InitializeForCreate();
        await Navigation.PushAsync(detailPage);
    }

    // ──────────── Навігація: Переглянути ────────────
    private async void OnViewClicked(object sender, EventArgs e)
    {
        if (sender is Button btn && btn.CommandParameter is Aircraft aircraft)
            await NavigateToDetail(aircraft, viewOnly: true);
    }

    // ──────────── Навігація: Редагувати ────────────
    private async void OnEditClicked(object sender, EventArgs e)
    {
        if (sender is Button btn && btn.CommandParameter is Aircraft aircraft)
            await NavigateToDetail(aircraft, viewOnly: false);
    }

    private async void OnSwipeEditInvoked(object sender, EventArgs e)
    {
        if (sender is SwipeItem swipe && swipe.CommandParameter is Aircraft aircraft)
            await NavigateToDetail(aircraft, viewOnly: false);
    }

    private async void OnSwipeDeleteInvoked(object sender, EventArgs e)
    {
        if (sender is SwipeItem swipe && swipe.CommandParameter is Aircraft aircraft)
            await ConfirmAndDelete(aircraft);
    }

    private async Task NavigateToDetail(Aircraft aircraft, bool viewOnly)
    {
        var detailPage = App.GetService<AircraftDetailPage>();
        detailPage.InitializeForEdit(aircraft, viewOnly);
        await Navigation.PushAsync(detailPage);
    }

    // ──────────── Видалити ────────────
    private async void OnDeleteClicked(object sender, EventArgs e)
    {
        if (sender is Button btn && btn.CommandParameter is Aircraft aircraft)
            await ConfirmAndDelete(aircraft);
    }

    private async Task ConfirmAndDelete(Aircraft aircraft)
    {
        bool confirmed = await DisplayAlert(
            "Видалення",
            $"Видалити літак «{aircraft.Model}» ({aircraft.RegistrationNumber})?",
            "Так, видалити",
            "Скасувати");

        if (confirmed)
            await _viewModel.DeleteAircraftAsync(aircraft);
    }
}
