namespace Trabajo;

public partial class Administrador : ContentPage
{
	public Administrador()
	{
		InitializeComponent();
	}
    private async void BtnEntar(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new Usuario()); ;
    }
    private void BtnFlecha2(object sender, EventArgs e)
    {
        // Acción al pulsar el botón de flecha (puedes navegar atrás, por ejemplo)
        Navigation.PopAsync();
    }

    bool isPassword = true;

    private void ShowHideButton_Clicked(object sender, EventArgs e)
    {
        // isPassword = !isPassword;
        //PasswordEntry.IsPassword = isPassword;
        //ShowHideButton.Source = isPassword ? "esconder.png" : "ver.png";
    }
}