using System.Collections.ObjectModel;
// Если PasswordService в папке Services, используй этот using:
using MauiApp1.Services;

namespace MauiApp1;

public partial class MainPage : ContentPage
{
    private readonly ObservableCollection<string> _history = new();

    public MainPage()
    {
        InitializeComponent();
        HistoryList.ItemsSource = _history;
    }

    private void OnLengthChanged(object sender, ValueChangedEventArgs e)
    {
        if (LengthLabel == null) return;
        int len = (int)Math.Round(e.NewValue);
        LengthLabel.Text = len.ToString();
    }

    private void OnGenerateClicked(object sender, EventArgs e)
    {
        if (!UpperCheck.IsChecked && !LowerCheck.IsChecked &&
            !DigitCheck.IsChecked && !SymbolCheck.IsChecked)
        {
            DisplayAlert("Ошибка", "Пожалуйста, выберите хотя бы один тип символов.", "ОК");
            return;
        }

        var options = new PasswordOptions
        {
            Length = (int)LengthSlider.Value,
            IncludeUppercase = UpperCheck.IsChecked,
            IncludeLowercase = LowerCheck.IsChecked,
            IncludeDigits = DigitCheck.IsChecked,
            IncludeSymbols = SymbolCheck.IsChecked,
            ExcludeAmbiguous = AmbiguousCheck.IsChecked
        };

        var password = PasswordService.Generate(options);

        if (string.IsNullOrEmpty(password))
        {
            DisplayAlert("Ошибка", "Не удалось сгенерировать пароль с текущими настройками.", "ОК");
            return;
        }

        PasswordLabel.Text = password;

        _history.Insert(0, password);
        if (_history.Count > 5) _history.RemoveAt(5);

        HistorySection.IsVisible = true;
    }

    private async void OnCopyClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(PasswordLabel.Text) || PasswordLabel.Text == "Сгенерируйте пароль")
        {
            await DisplayAlert("Ошибка", "Сгенерируйте пароль", "ОК");
            return;
        }

        await Clipboard.SetTextAsync(PasswordLabel.Text);

        await DisplayAlert("Успешно", "Пароль скопирован в буфер", "ОК");
    }
}