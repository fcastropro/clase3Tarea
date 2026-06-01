using ClientesCrudWeb.Models;
using MySqlConnector;
using System.Data;
using System.Net;

namespace ClientesCrudWeb.Data;

public class ClienteRepository
{
    private readonly string _connectionString;

    public ClienteRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection") ?? string.Empty;
    }

    public async Task<List<Cliente>> ObtenerTodosAsync(string? busqueda)
    {
        var clientes = new List<Cliente>();
        await using var connection = new MySqlConnection(_connectionString);
        await connection.OpenAsync();
        await using var command = new MySqlCommand("sp_clientes_consultar", connection);
        command.CommandType = CommandType.StoredProcedure;
        command.Parameters.AddWithValue("p_busqueda", Sanitizar(busqueda));
        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            clientes.Add(MapearCliente(reader));
        }
        return clientes;
    }

    public async Task<Cliente?> ObtenerPorIdAsync(int id)
    {
        await using var connection = new MySqlConnection(_connectionString);
        await connection.OpenAsync();
        await using var command = new MySqlCommand("sp_clientes_obtener_por_id", connection);
        command.CommandType = CommandType.StoredProcedure;
        command.Parameters.AddWithValue("p_id", id);
        await using var reader = await command.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            return MapearCliente(reader);
        }
        return null;
    }

    public async Task CrearAsync(Cliente cliente)
    {
        Normalizar(cliente);
        await using var connection = new MySqlConnection(_connectionString);
        await connection.OpenAsync();
        await using var command = new MySqlCommand("sp_clientes_crear", connection);
        command.CommandType = CommandType.StoredProcedure;
        AgregarParametros(command, cliente, false);
        await command.ExecuteNonQueryAsync();
    }

    public async Task ActualizarAsync(Cliente cliente)
    {
        Normalizar(cliente);
        await using var connection = new MySqlConnection(_connectionString);
        await connection.OpenAsync();
        await using var command = new MySqlCommand("sp_clientes_actualizar", connection);
        command.CommandType = CommandType.StoredProcedure;
        command.Parameters.AddWithValue("p_id", cliente.Id);
        AgregarParametros(command, cliente, true);
        await command.ExecuteNonQueryAsync();
    }

    public async Task EliminarAsync(int id)
    {
        await using var connection = new MySqlConnection(_connectionString);
        await connection.OpenAsync();
        await using var command = new MySqlCommand("sp_clientes_eliminar", connection);
        command.CommandType = CommandType.StoredProcedure;
        command.Parameters.AddWithValue("p_id", id);
        await command.ExecuteNonQueryAsync();
    }

    private static void AgregarParametros(MySqlCommand command, Cliente cliente, bool actualizar)
    {
        command.Parameters.AddWithValue("p_cedula", cliente.Cedula);
        command.Parameters.AddWithValue("p_nombres", cliente.Nombres);
        command.Parameters.AddWithValue("p_apellidos", cliente.Apellidos);
        command.Parameters.AddWithValue("p_email", cliente.Email);
        command.Parameters.AddWithValue("p_telefono", cliente.Telefono);
        command.Parameters.AddWithValue("p_direccion", cliente.Direccion);
        command.Parameters.AddWithValue("p_ciudad", cliente.Ciudad);
        command.Parameters.AddWithValue("p_provincia", cliente.Provincia);
        command.Parameters.AddWithValue("p_fecha_nacimiento", cliente.FechaNacimiento);
        command.Parameters.AddWithValue("p_genero", cliente.Genero);
        command.Parameters.AddWithValue("p_estado", cliente.Estado);
    }

    private static Cliente MapearCliente(MySqlDataReader reader)
    {
        return new Cliente
        {
            Id = reader.GetInt32("id"),
            Cedula = reader.GetString("cedula"),
            Nombres = reader.GetString("nombres"),
            Apellidos = reader.GetString("apellidos"),
            Email = reader.GetString("email"),
            Telefono = reader.GetString("telefono"),
            Direccion = reader.GetString("direccion"),
            Ciudad = reader.GetString("ciudad"),
            Provincia = reader.GetString("provincia"),
            FechaNacimiento = reader.GetDateTime("fecha_nacimiento"),
            Genero = reader.GetString("genero"),
            Estado = reader.GetBoolean("estado"),
            FechaRegistro = reader.GetDateTime("fecha_registro")
        };
    }

    private static void Normalizar(Cliente cliente)
    {
        cliente.Cedula = Sanitizar(cliente.Cedula);
        cliente.Nombres = Sanitizar(cliente.Nombres);
        cliente.Apellidos = Sanitizar(cliente.Apellidos);
        cliente.Email = Sanitizar(cliente.Email).ToLowerInvariant();
        cliente.Telefono = Sanitizar(cliente.Telefono);
        cliente.Direccion = Sanitizar(cliente.Direccion);
        cliente.Ciudad = Sanitizar(cliente.Ciudad);
        cliente.Provincia = Sanitizar(cliente.Provincia);
        cliente.Genero = Sanitizar(cliente.Genero);
    }

    private static string Sanitizar(string? valor)
    {
        return WebUtility.HtmlEncode((valor ?? string.Empty).Trim());
    }
}
