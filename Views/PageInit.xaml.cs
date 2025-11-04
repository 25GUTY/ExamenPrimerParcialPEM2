namespace Examen1PEM2.Views;

public partial class PageInit : ContentPage
{
    FileResult filefoto = null;

    public PageInit()
    {
        InitializeComponent();
    }

    private async Task<string> ImageBase64()
    {
        if (filefoto != null)
        {
            using (var stream = await filefoto.OpenReadAsync())
            using (MemoryStream ms = new MemoryStream())
            {
                await stream.CopyToAsync(ms);
                return Convert.ToBase64String(ms.ToArray());
            }
        }

        return null;
    }

    private async void btnGuardar_Clicked(object sender, EventArgs e)
    {

        if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
            string.IsNullOrWhiteSpace(txtPuesto.Text) ||
            string.IsNullOrWhiteSpace(txtCorreo.Text))
        {
            await DisplayAlert("Aviso", "Debe llenar todos los campos obligatorios", "OK");
            return;
        }

        var empleado = new Models.Empleados
        {
            Nombre = txtNombre.Text,
            FechaIngreso = dtpFechaIngreso.Date,
            Puesto = txtPuesto.Text,
            Correo = txtCorreo.Text,
            Foto = await ImageBase64()
        };

        var result = await App.Database.GuardarEmpleado(empleado);

        if (result > 0)
        {
            await DisplayAlert("Éxito", "Empleado ingresado con éxito", "OK");

            await Navigation.PushAsync(new Views.PageListEmpleados());
        }
        else
        {
            await DisplayAlert("Error", "No se guardó el empleado", "OK");
        }
    }

    private async void btnFoto_Clicked(object sender, EventArgs e)
    {
        try
        {
            string accion = await DisplayActionSheet(
                "Seleccionar opción",
                "Cancelar",
                null,
                "Tomar Foto",
                "Seleccionar de Galería"
            );

            if (accion == "Cancelar" || accion == null)
                return;

            if (accion == "Tomar Foto")
            {
                var status = await Permissions.CheckStatusAsync<Permissions.Camera>();
                if (status != PermissionStatus.Granted)
                    status = await Permissions.RequestAsync<Permissions.Camera>();

                if (status != PermissionStatus.Granted)
                {
                    await DisplayAlert("Permiso requerido", "Se necesita acceso a la cámara", "OK");
                    return;
                }

                filefoto = await MediaPicker.CapturePhotoAsync();
            }
            else if (accion == "Seleccionar de Galería")
            {
                filefoto = await MediaPicker.PickPhotoAsync();
            }

            if (filefoto != null)
            {
                imgFoto.Source = ImageSource.FromStream(() => filefoto.OpenReadAsync().Result);
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"No se pudo obtener la imagen\n{ex.Message}", "OK");
        }
    }



}