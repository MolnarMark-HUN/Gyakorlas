using System;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.Input;
using Gyakorlas.Models;

namespace Gyakorlas.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    private MainModel _mainModel;
    public string HP {  get; set; }
    public string Type { get; set; }
    public string Brand { get; set; }
    public int Year { get;set; }
    public RelayCommand AddPersonCommand { get; set; }
    public ObservableCollection<Cars> Cars { get; set; }
    public MainViewModel(MainModel model) {
        _mainModel = model;
        _mainModel.createdPerson += ModelCreatedPerson;
    Cars = new ObservableCollection<Cars>();
        for (int i = 0; i < 5; i++) {

            _mainModel.GeneratePeople();
        }
        AddPersonCommand = new RelayCommand(AddPerson);
    }
    private void ModelCreatedPerson(object senderm , PersonEventArgs args)
    {
            args.Cars.DeleteCommand = new RelayCommand(() => Cars.Remove(args.Cars));
       Cars.Add(args.Cars);
    }
    private void AddPerson()
    {
        Cars person = new Cars(HP,Type,Brand,Year);
        person.DeleteCommand = new RelayCommand(() => Cars.Remove(person));
        Cars.Add(person);
    }
}
