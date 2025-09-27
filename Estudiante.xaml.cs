using System;

namespace Trabajo;

public partial class Estudiante : ContentPage
{
	public Estudiante()
	{
		InitializeComponent();
	}
    private  void BtnFlecha3(object sender, EventArgs e)
    {
        Navigation.PopAsync();
        // Aquí puedes poner la lógica que desees ejecutar al hacer clic en el botón
    }

    private async void BtnEntar(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new Menu()); ;
        // Aquí puedes poner la lógica que desees ejecutar al hacer clic en el botón "Acceder"
    }
}