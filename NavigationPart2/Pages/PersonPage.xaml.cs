namespace NavigationPart2.Pages;

public partial class PersonPage : ContentPage
{
    public PersonPage(Person person)
    {
        InitializeComponent();
        BindingContext = person; // ← Tout est lié automatiquement
    }

    private async void Save_Clicked(object sender, EventArgs e)
        => await Navigation.PopAsync(); // Rien d’autre à faire !
}