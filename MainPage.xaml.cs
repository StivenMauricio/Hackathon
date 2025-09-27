namespace Trabajo
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }
        private async void BtnEmpezar(object sender, EventArgs e)
        {
            BarraCarga.Progress = 0;
            await BarraCarga.ProgressTo(1, 2000, Easing.Linear); // 2 segundos de animación
            {
                await Navigation.PushAsync(new Usuario());
            }
        }
        private void OnCounterClicked(object? sender, EventArgs e)
        {

        }
    }
}
