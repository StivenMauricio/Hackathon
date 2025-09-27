namespace Trabajo;

public partial class Usuario : ContentPage
{
	public Usuario()
	{
		InitializeComponent();
	}
    private async void BtnAdmin(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new Administrador()); ;
    }
    private async void BtnRegistrarse(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new Estudiante()); ;
    }

    private void BtnFlecha(object sender, EventArgs e)
    {
        // Acción al pulsar el botón de flecha (puedes navegar atrás, por ejemplo)
        Navigation.PopAsync();
    }

    private void Button_Clicked_1(object sender, EventArgs e)
    {

    }
}