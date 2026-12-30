
using GestionUsuariosSQLite.Models;
using GestionUsuariosSQLite.Services;

namespace GestionUsuariosSQLite;

public partial class MainPage : ContentPage
{
    private readonly DatabaseService _database;

    private Usuario? usuarioSeleccionado;

    public MainPage(DatabaseService database)
    {
        InitializeComponent();

        _database = database;
    }

    // Inicializar la base de datos
    protected override async void OnAppearing()
    {
        base.OnAppearing();

        try
        {
            await _database.InicializarAsync();
            await CargarUsuariosAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync(
                "Error",
                $"No se pudo inicializar la base de datos: {ex}",
                "Aceptar");
        }
    }

    // READ: Consultar usuarios
    private async Task CargarUsuariosAsync()
    {
        var usuarios = await _database.ObtenerTodosAsync();

        UsuariosCollection.ItemsSource = usuarios;
    }

    // CREATE: Registrar usuario
    private async void OnRegistrarClicked(
        object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(NombreEntry.Text) ||
            string.IsNullOrWhiteSpace(ApellidoEntry.Text))
        {
            await DisplayAlertAsync(
                "Campos incompletos",
                "Debe ingresar el nombre y el apellido.",
                "Aceptar");

            return;
        }

        try
        {
            Usuario nuevoUsuario = new Usuario
            {
                Nombre = NombreEntry.Text.Trim(),
                Apellido = ApellidoEntry.Text.Trim()
            };

            await _database.AgregarAsync(nuevoUsuario);

            await CargarUsuariosAsync();

            LimpiarFormulario();

            await DisplayAlertAsync(
                "Registro exitoso",
                "El usuario fue registrado correctamente.",
                "Aceptar");
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", ex.Message, "Aceptar");
        }
    }

    // READ: Seleccionar usuario
    private void OnUsuarioSeleccionado(
        object? sender, SelectionChangedEventArgs e)
    {
        usuarioSeleccionado = e.CurrentSelection.FirstOrDefault()
            as Usuario;

        if (usuarioSeleccionado != null)
        {
            NombreEntry.Text = usuarioSeleccionado.Nombre;
            ApellidoEntry.Text = usuarioSeleccionado.Apellido;
        }
    }

    // UPDATE: Actualizar usuario
    private async void OnActualizarClicked(
        object? sender, EventArgs e)
    {
        if (usuarioSeleccionado == null)
        {
            await DisplayAlertAsync(
                "Atención",
                "Seleccione un usuario de la lista.",
                "Aceptar");

            return;
        }

        if (string.IsNullOrWhiteSpace(NombreEntry.Text) ||
            string.IsNullOrWhiteSpace(ApellidoEntry.Text))
        {
            await DisplayAlertAsync(
                "Campos incompletos",
                "Debe ingresar el nombre y el apellido.",
                "Aceptar");

            return;
        }

        try
        {
            usuarioSeleccionado.Nombre = NombreEntry.Text.Trim();
            usuarioSeleccionado.Apellido = ApellidoEntry.Text.Trim();

            await _database.ActualizarAsync(usuarioSeleccionado);

            await CargarUsuariosAsync();

            LimpiarFormulario();

            await DisplayAlertAsync(
                "Actualización exitosa",
                "El usuario fue actualizado correctamente.",
                "Aceptar");
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", ex.Message, "Aceptar");
        }
    }

    // DELETE: Eliminar usuario
    private async void OnEliminarClicked(
        object? sender, EventArgs e)
    {
        if (usuarioSeleccionado == null)
        {
            await DisplayAlertAsync(
                "Atención",
                "Seleccione un usuario de la lista.",
                "Aceptar");

            return;
        }

        bool confirmar = await DisplayAlertAsync(
            "Confirmar eliminación",
            $"¿Desea eliminar a {usuarioSeleccionado.Nombre} {usuarioSeleccionado.Apellido}?",
            "Sí, eliminar",
            "Cancelar");

        if (!confirmar)
            return;

        try
        {
            await _database.EliminarAsync(usuarioSeleccionado);

            await CargarUsuariosAsync();

            LimpiarFormulario();

            await DisplayAlertAsync(
                "Eliminación exitosa",
                "El usuario fue eliminado correctamente.",
                "Aceptar");
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", ex.Message, "Aceptar");
        }
    }

    // Recargar listado
    private async void OnRecargarClicked(
        object? sender, EventArgs e)
    {
        try
        {
            await CargarUsuariosAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", ex.Message, "Aceptar");
        }
    }

    // Limpiar formulario
    private void OnLimpiarClicked(
        object? sender, EventArgs e)
    {
        LimpiarFormulario();
    }

    private void LimpiarFormulario()
    {
        NombreEntry.Text = string.Empty;
        ApellidoEntry.Text = string.Empty;

        usuarioSeleccionado = null;

        UsuariosCollection.SelectedItem = null;
    }
}
