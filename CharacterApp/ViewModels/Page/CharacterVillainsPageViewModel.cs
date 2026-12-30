using System.Collections.Generic;
using CharacterApp.Data;
using CharacterApp.Models;
using CommunityToolkit.Mvvm.ComponentModel;

namespace CharacterApp.ViewModels.Page;

public class CharacterVillainsPageViewModel : ObservableObject
{
    public List<Character> Characters { get; } = new Repository().GetVillains();
}