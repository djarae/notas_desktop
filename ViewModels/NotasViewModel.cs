using System.Collections.ObjectModel;
using notas_desktop.Models;
using notas_desktop.Services;

namespace notas_desktop.ViewModels;

public class NotasViewModel : BaseViewModel
{
    private readonly ApiService _apiService;
    
    private Nota? _selectedNota;
    private string _newNotaContent = string.Empty;
    private bool _isLoading;

    public ObservableCollection<Nota> Notas { get; } = new();
    public ObservableCollection<Categoria> Categorias { get; } = new();

    public Nota? SelectedNota
    {
        get => _selectedNota;
        set => SetProperty(ref _selectedNota, value);
    }

    public string NewNotaContent
    {
        get => _newNotaContent;
        set => SetProperty(ref _newNotaContent, value);
    }

    public bool IsLoading
    {
        get => _isLoading;
        set => SetProperty(ref _isLoading, value);
    }

    public NotasViewModel(ApiService apiService)
    {
        _apiService = apiService;
    }

    public async Task LoadDataAsync()
    {
        IsLoading = true;
        try
        {
            var notas = await _apiService.GetNotasAsync();
            Notas.Clear();
            foreach (var nota in notas)
            {
                Notas.Add(nota);
            }

            var categorias = await _apiService.GetCategoriasAsync();
            Categorias.Clear();
            foreach (var categoria in categorias)
            {
                Categorias.Add(categoria);
            }
        }
        finally
        {
            IsLoading = false;
        }
    }

    public async Task CreateNotaAsync()
    {
        if (string.IsNullOrWhiteSpace(NewNotaContent))
            return;

        var nota = await _apiService.CreateNotaAsync(NewNotaContent);
        if (nota != null)
        {
            Notas.Insert(0, nota);
            NewNotaContent = string.Empty;
        }
    }

    public async Task DeleteNotaAsync(Nota nota)
    {
        var success = await _apiService.DeleteNotaAsync(nota.Id);
        if (success)
        {
            Notas.Remove(nota);
        }
    }
}
