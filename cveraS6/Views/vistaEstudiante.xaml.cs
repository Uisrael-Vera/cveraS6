using cveraS6.Models;
using Newtonsoft.Json;
using System.Collections.ObjectModel;

namespace cveraS6.Views
{
    public partial class vistaEstudiante : ContentPage
    {
        private const string Url = "http://192.168.100.152/wsestudiante/post.php";
        private readonly HttpClient cliente = new HttpClient();
        private ObservableCollection<Estudiante> _estudiante;

        public vistaEstudiante()
        {
            InitializeComponent();
            //Mostrar();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await Mostrar();  // ?? refresca la lista SIEMPRE al volver a la vista
        }

        public async Task Mostrar()
        {
            try
            {
                var content = await cliente.GetStringAsync(Url);
                var mostrarEst = JsonConvert.DeserializeObject<List<Estudiante>>(content);
                _estudiante = new ObservableCollection<Estudiante>(mostrarEst);
                listaEstudiantes.ItemsSource = _estudiante;
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", ex.Message, "OK");
            }
        }


        private async void listaEstudiantes_ItemSelected(object sender, SelectedItemChangedEventArgs e)
        {
            if (e.SelectedItem is Estudiante est)
            {
                await Navigation.PushAsync(new vistaActualizarEliminar(est));

                // Prevent item from staying selected
                ((ListView)sender).SelectedItem = null;
            }
        }

        private async void btnAgregar_Clicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new vistaAgregar());
        }
    }
}
