using System.Collections.ObjectModel;
using System.Linq;
using CharacterApp.Data;

using CharacterApp.Models;
using CharacterApp.ViewModels.Page;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace CharacterApp.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    private readonly CharacterHeroesPageViewModel _heroes = new();
    private readonly CharacterVillainsPageViewModel _Villains = new();
   [ObservableProperty] private object _currentPage;
    
    public MainViewModel()
    {
       
        _currentPage = _heroes;
        
    }
    
    [RelayCommand] private void ShowHeroes() => CurrentPage = _heroes ;
    [RelayCommand] private void ShowVillains() => CurrentPage = _Villains;

}