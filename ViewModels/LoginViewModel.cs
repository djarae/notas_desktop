using notas_desktop.Services;

namespace notas_desktop.ViewModels;

public class LoginViewModel : BaseViewModel
{
    private readonly ApiService _apiService;
    private readonly ThemeService _themeService;
    
    private string _email = string.Empty;
    private string _password = string.Empty;
    private string _errorMessage = string.Empty;
    private bool _isLoading;

    public string Email
    {
        get => _email;
        set => SetProperty(ref _email, value);
    }

    public string Password
    {
        get => _password;
        set => SetProperty(ref _password, value);
    }

    public string ErrorMessage
    {
        get => _errorMessage;
        set => SetProperty(ref _errorMessage, value);
    }

    public bool IsLoading
    {
        get => _isLoading;
        set => SetProperty(ref _isLoading, value);
    }

    public event Action? LoginSuccessful;

    public LoginViewModel(ApiService apiService, ThemeService themeService)
    {
        _apiService = apiService;
        _themeService = themeService;
    }

    public async Task LoginAsync()
    {
        ErrorMessage = string.Empty;
        IsLoading = true;

        try
        {
            var response = await _apiService.LoginAsync(Email, Password);
            
            if (response != null)
            {
                // Load and apply user's theme
                var tema = await _apiService.GetTemaAsync(response.TemaId);
                if (tema != null)
                {
                    _themeService.ApplyTheme(tema);
                }
                
                LoginSuccessful?.Invoke();
            }
            else
            {
                ErrorMessage = "Email o contraseña incorrectos";
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Error de conexión: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }
}
