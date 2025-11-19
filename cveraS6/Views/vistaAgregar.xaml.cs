
using System.Net;

namespace cveraS6.Views;

public partial class vistaAgregar : ContentPage
{
	public vistaAgregar()
	{
		InitializeComponent();
	}

	private void btnGuardar_Clicked(object sender, EventArgs e)
	{
		try
		{
			WebClient cliente = new WebClient();
			var parametros = new System.Collections.Specialized.NameValueCollection();
			parametros.Add("Nombre", txtNombre.Text);
			parametros.Add("Apellido", txtApellido.Text);
			parametros.Add("Edad", txtEdad.Text);
			cliente.UploadValues("http://192.168.100.152/wsestudiante/post.php", "POST", parametros);
			DisplayAlert("Alerta", "Estudiante Agregado", "OK");
			Navigation.PushAsync(new vistaEstudiante());
		}

		catch (Exception ex)
		{
			Console.WriteLine("Error:" + ex);
		}
	}
}