namespace Trabajo;

public partial class Menu : ContentPage
{
	public Menu()
	{
		InitializeComponent();
	}
    private async void BtnFlecha4(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
        // Aquí puedes poner la lógica que desees ejecutar al hacer clic en el botón
    }
}