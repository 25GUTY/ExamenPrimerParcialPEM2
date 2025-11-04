namespace Examen1PEM2.Views;

public partial class PageListEmpleados : ContentPage
{
	public PageListEmpleados()
	{
		InitializeComponent();
	}
    private async void ToolbarItem_Clicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new Views.PageInit());
    }
    private void ToolbarItem_Clicked_1(object sender, EventArgs e)
    {

    }

    private void ToolbarItem_Clicked_2(object sender, EventArgs e)
    {

    }

    private void listaempleados_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {

    }
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        listaempleados.ItemsSource = await App.Database.GetListaEmpleados();
    }
}