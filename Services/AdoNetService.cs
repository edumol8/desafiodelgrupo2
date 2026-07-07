using System;
using Microsoft.Data.SqlClient;
using DesafioFinal.Utils;

namespace DesafioFinal.Services
{
    public class AdoNetService
    {
        public void RegistrarUsuario(string nombre, string email)
        {
            // 1. Instancia una SqlConnection usando DatabaseHelper.ConnectionString.
            using (var connection = new SqlConnection(DatabaseHelper.ConnectionString))
            {
                // 2. Escribe la consulta SQL: "INSERT INTO Usuarios (Nombre, Email) VALUES (@Nombre, @Email)".
                string query = "INSERT INTO Usuarios (Nombre, Email) VALUES (@Nombre, @Email)";
                
                // 3. Crea un SqlCommand y añade los parámetros (@Nombre, @Email) usando AddWithValue.
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Nombre", nombre);
                    command.Parameters.AddWithValue("@Email", email);
                    
                    // 4. Abre la conexión, ejecuta el comando con ExecuteNonQuery() y muestra un mensaje de éxito.
                    connection.Open();
                    int filasAfectadas = command.ExecuteNonQuery();
                    Console.WriteLine($"Usuario '{nombre}' registrado correctamente. Filas afectadas: {filasAfectadas}");
                }
            }
        }

        public void ListarUsuarios()
        {
            // 1. Instancia una SqlConnection.
            using (var connection = new SqlConnection(DatabaseHelper.ConnectionString))
            {
                // 2. Escribe la consulta: "SELECT Id, Nombre, Email FROM Usuarios".
                string query = "SELECT Id, Nombre, Email FROM Usuarios";
                
                // 3. Crea el SqlCommand y abre la conexión.
                using (var command = new SqlCommand(query, connection))
                {
                    connection.Open();
                    
                    // 4. Usa ExecuteReader() y recorre los resultados con un bucle while (reader.Read()).
                    using (var reader = command.ExecuteReader())
                    {
                        // 5. Imprime en consola cada fila obtenida.
                        while (reader.Read())
                        {
                            int id = reader.GetInt32(0);
                            string nombre = reader.GetString(1);
                            string email = reader.GetString(2);
                            Console.WriteLine($"ID: {id}, Nombre: {nombre}, Email: {email}");
                        }
                    }
                }
            }
        }

        public void ActualizarEmailUsuario(int id, string nuevoEmail)
        {
            // 1. Instancia SqlConnection y SqlCommand con un "UPDATE Usuarios SET Email...".
            using (var connection = new SqlConnection(DatabaseHelper.ConnectionString))
            {
                string query = "UPDATE Usuarios SET Email = @Email WHERE Id = @Id";
                
                using (var command = new SqlCommand(query, connection))
                {
                    // 2. Añade los parámetros, abre conexión y usa ExecuteNonQuery().
                    command.Parameters.AddWithValue("@Email", nuevoEmail);
                    command.Parameters.AddWithValue("@Id", id);
                    
                    connection.Open();
                    int filasAfectadas = command.ExecuteNonQuery();
                    
                    if (filasAfectadas > 0)
                        Console.WriteLine($"Email actualizado para el usuario con ID {id}.");
                    else
                        Console.WriteLine($"No se encontró un usuario con ID {id}.");
                }
            }
        }

        public void EliminarUsuario(int id)
        {
            // 1. Instancia SqlConnection y SqlCommand con un "DELETE FROM Usuarios...".
            using (var connection = new SqlConnection(DatabaseHelper.ConnectionString))
            {
                string query = "DELETE FROM Usuarios WHERE Id = @Id";
                
                using (var command = new SqlCommand(query, connection))
                {
                    // 2. Añade el parámetro del Id, abre conexión y ejecuta.
                    command.Parameters.AddWithValue("@Id", id);
                    
                    connection.Open();
                    int filasAfectadas = command.ExecuteNonQuery();
                    
                    if (filasAfectadas > 0)
                        Console.WriteLine($"Usuario con ID {id} eliminado correctamente.");
                    else
                        Console.WriteLine($"No se encontró un usuario con ID {id}.");
                }
            }
        }
    }
}