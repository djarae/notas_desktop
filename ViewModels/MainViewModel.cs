using notas_desktop.Services;

namespace notas_desktop.ViewModels;

public class MainViewModel : BaseViewModel
{
    private readonly ApiService _apiService;
    private readonly ThemeService _themeService;
    
    private object? _currentView;
    private bool _isLoggedIn;

    public object? CurrentView
    {
        get => _currentView;
        set => SetProperty(ref _currentView, value);
    }

    public bool IsLoggedIn
    {
        get => _isLoggedIn;
        set => SetProperty(ref _isLoggedIn, value);
    }

    public LoginViewModel LoginViewModel { get; }
    public NotasViewModel NotasViewModel { get; }

    public MainViewModel()
    {
        _apiService = new ApiService();
        _themeService = new ThemeService();

        LoginViewModel = new LoginViewModel(_apiService, _themeService);
        NotasViewModel = new NotasViewModel(_apiService);

        LoginViewModel.LoginSuccessful += OnLoginSuccessful;
        
        // Start with login view
        CurrentView = LoginViewModel;
    }

    private async void OnLoginSuccessful()
    {
        IsLoggedIn = true;
        CurrentView = NotasViewModel;
        await NotasViewModel.LoadDataAsync();
    }

    public void Logout()
    {
        IsLoggedIn = false;
        CurrentView = LoginViewModel;
    }
}
