using cveraS6.Models;
using System.Net.Http;

namespace cveraS6.Views
{
    public partial class vistaActualizarEliminar : ContentPage
    {
        private const string Url = "http://192.168.100.152/wsestudiante/post.php";
        private readonly HttpClient cliente = new HttpClient();
        private readonly Estudiante _estudiante;

        public vistaActualizarEliminar(Estudiante estudiante)
        {
            InitializeComponent();

            _estudiante = estudiante;

            // Cargar datos en los Entry
            txtCodigo.Text = estudiante.Codigo.ToString();
            txtNombre.Text = estudiante.Nombre;
            txtApellido.Text = estudiante.Apellido;
            txtEdad.Text = estudiante.Edad.ToString();
        }

        private async void btnActualizar_Clicked(object sender, EventArgs e)
        {
            try
            {
                // El PHP espera los datos por QUERY STRING en el PUT
                var uri = $"{Url}?codigo={txtCodigo.Text}" +
                          $"&Nombre={Uri.EscapeDataString(txtNombre.Text)}" +
                          $"&Apellido={Uri.EscapeDataString(txtApellido.Text)}" +
                          $"&Edad={Uri.EscapeDataString(txtEdad.Text)}";

                var response = await cliente.PutAsync(uri, null);

                if (response.IsSuccessStatusCode)
                {
                    await DisplayAlert("OK", "Estudiante actualizado", "Cerrar");
                    await Navigation.PopAsync();  // vuelves a la lista
                }
                else
                {
                    await DisplayAlert("Error", "No se pudo actualizar", "Cerrar");
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", ex.Message, "Cerrar");
            }
        }

        private async void btnEliminar_Clicked(object sender, EventArgs e)
        {
            bool confirmar = await DisplayAlert(
                "Confirmar",
                "¿Deseas eliminar este estudiante?",
                "Sí",
                "No");

            if (!confirmar) return;

            try
            {
                var uri = $"{Url}?codigo={txtCodigo.Text}";
                var response = await cliente.DeleteAsync(uri);

                if (response.IsSuccessStatusCode)
                {
                    await DisplayAlert("OK", "Estudiante eliminado", "Cerrar");
                    await Navigation.PopAsync();  // vuelves a la lista
                }
                else
                {
                    await DisplayAlert("Error", "No se pudo eliminar", "Cerrar");
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", ex.Message, "Cerrar");
            }
        }
    }
}
