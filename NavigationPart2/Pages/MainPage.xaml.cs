using System.Collections.ObjectModel;

namespace NavigationPart2.Pages;

public partial class MainPage : ContentPage
{
    // Cette collection est magique : tout ajout/modif se voit instantanément dans la ListView
    public ObservableCollection<Person> People { get; } = new();

    public MainPage()
    {
        InitializeComponent();

        // Données de départ
        People.Add(new Person { Name = "Tom", Age = 38 });
        People.Add(new Person { Name = "Bob", Age = 42 });
        People.Add(new Person { Name = "Sam", Age = 25 });

        listView.ItemsSource = People; // ← Liaison directe
    }

    private async void Add_Clicked(object sender, EventArgs e)
    {
        var newPerson = new Person();
        await Navigation.PushAsync(new PersonPage(newPerson));
        // Dès le retour, si l’utilisateur a modifié newPerson → ObservableCollection le détecte tout seul
        // Et si c’est une toute nouvelle personne → on l’ajoute ici :
        if (!People.Contains(newPerson))
            People.Add(newPerson);
    }

    private async void Item_Selected(object sender, SelectedItemChangedEventArgs e)
    {
        if (e.SelectedItem is Person person)
        {
            listView.SelectedItem = null;
            await Navigation.PushAsync(new PersonPage(person));
            // Quand on revient, les modifications sont déjà visibles grâce à INotifyPropertyChanged
        }
    }
}