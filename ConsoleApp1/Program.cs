using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PruebaConexioDB
{
    internal class Program
    {
        const string CONEXION = @"Server=LAPTOP-8J9EFGU3;Database=PruebaConexionDB;User Id=Admin;Password=mario;Connection Timeout=30;Application Name=Prueba";
        static void Main(string[] args)
        {

            //Leer();
            //Guardar("656", "prepa1");
            //LeerStoreProcedure("prepa1");
            //InsertarStoreProcedure("78678", "prepa 65");
            //ActualizarStoreProcedurePorId(2, "1234", "Hola2");
            //CampoValorUnico();
            //LeerDataTable();
            NombreMasCortoEscuela("Hola");
            Console.ReadLine();
        }



        public static void Leer()
        {
            // 2. Provide the SQL query string with a parameter placeholder (to prevent SQL injection)
            const string queryString = "SELECT Id,Valor,NombreCortoEscuela FROM Escuela;";

            // Use 'using' blocks to ensure resources (connection and command) are closed and disposed
            using (SqlConnection connection = new SqlConnection(CONEXION))
            {
                // 4. Create the SqlCommand object
                SqlCommand command = new SqlCommand(queryString, connection);

                try
                {
                    // 6. Open the database connection
                    connection.Open();

                    // 7. Execute the command and obtain a SqlDataReader
                    SqlDataReader reader = command.ExecuteReader();

                    // 8. Process the results row by row
                    while (reader.Read())
                    {
                        Console.WriteLine($"\t{reader[0]}\t{reader[1]}\t{reader[2]}");
                        // You can also access data by column name:
                    }

                    // 9. Close the reader
                    reader.Close();
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
        }

        public static void Guardar(string valor, string nombreCortoEscuela)
        {
            // 2. Define the SQL INSERT query using parameters
            string insertQuery = @"INSERT INTO Escuela (Valor, NombreCortoEscuela) 
                               VALUES (@Valor, @NombreCortoEscuela)";

            // Use 'using' statements to ensure connections and commands are properly closed and disposed
            try
            {
                using (SqlConnection connection = new SqlConnection(CONEXION))
                {
                    using (SqlCommand command = new SqlCommand(insertQuery, connection))
                    {
                        // 3. Add parameters to the command
                        command.Parameters.AddWithValue("@Valor", valor);
                        command.Parameters.AddWithValue("@NombreCortoEscuela", nombreCortoEscuela);

                        // 4. Open the connection
                        connection.Open();

                        // 5. Execute the non-query command (INSERT, UPDATE, DELETE)
                        int rowsAffected = command.ExecuteNonQuery();

                        Console.WriteLine($"Rows affected: {rowsAffected}");
                    }
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
            }
        }


        public static void LeerStoreProcedure(string datosEscuela)
        {
            // Use 'using' blocks to ensure resources (connection and command) are closed and disposed
            using (SqlConnection connection = new SqlConnection(CONEXION))
            {

                using (SqlCommand command = new SqlCommand("SpSelectEscuelaBuscarPorEscuela", connection))
                {
                    // 4. Create the SqlCommand object
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@DatosEscuela", datosEscuela);

                    try
                    {
                        // 6. Open the database connection
                        connection.Open();

                        // 7. Execute the command and obtain a SqlDataReader
                        SqlDataReader reader = command.ExecuteReader();

                        // 8. Process the results row by row
                        while (reader.Read())
                        {
                            Console.WriteLine($"\t{reader[0]}\t{reader[1]}\t{reader[2]}");
                            // You can also access data by column name:
                        }

                        // 9. Close the reader
                        reader.Close();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message);
                    }
                }
            }
        }

        public static void InsertarStoreProcedure(string valor, string nombreCortoEscuela)
        {
            // Use 'using' blocks to ensure resources (connection and command) are closed and disposed
            using (SqlConnection connection = new SqlConnection(CONEXION))
            {

                using (SqlCommand command = new SqlCommand("SpInsertarDatosEscuela", connection))
                {
                    // 4. Create the SqlCommand object
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@Valor", valor);
                    command.Parameters.AddWithValue("@NombreCortoEscuela", nombreCortoEscuela);

                    SqlParameter outputParameter = new SqlParameter();
                    outputParameter.ParameterName = "@InsertedId";
                    outputParameter.SqlDbType = SqlDbType.Int;
                    outputParameter.Direction = ParameterDirection.Output; // Key step
                    command.Parameters.Add(outputParameter);
                    try
                    {
                        // 6. Open the database connection
                        connection.Open();
                        int registrosAfectados = command.ExecuteNonQuery();

                        int escuelaId = (int)outputParameter.Value;
                        Console.WriteLine($"New  ID: {escuelaId}");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message);
                    }
                }
            }
        }

        public static void ActualizarStoreProcedurePorId(int id, string valor, string nombreCortoEscuela)
        {
            // Use 'using' blocks to ensure resources (connection and command) are closed and disposed
            using (SqlConnection connection = new SqlConnection(CONEXION))
            {

                using (SqlCommand command = new SqlCommand("SpActualizarDatosEscuelaPorId", connection))
                {
                    // 4. Create the SqlCommand object
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@EscuelaId", id);
                    command.Parameters.AddWithValue("@Valor", valor);
                    command.Parameters.AddWithValue("@NombreCortoEscuela", nombreCortoEscuela);

                    try
                    {
                        // 6. Open the database connection
                        connection.Open();
                        int registrosAfectados = command.ExecuteNonQuery();
                        Console.WriteLine($"Rows affected: {registrosAfectados}");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message);
                    }
                }
            }
        }

        public static void CampoValorUnico()
        {
            // Use 'using' blocks to ensure resources (connection and command) are closed and disposed
            using (SqlConnection connection = new SqlConnection(CONEXION))
            {

                using (SqlCommand command = new SqlCommand("SpValorUnicoId", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    // 4. Create the SqlCommand object
                    try
                    {
                        // 6. Open the database connection
                        connection.Open();
                        int maxId = (int)command.ExecuteScalar();
                        Console.WriteLine($"Max id: {maxId}");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message);
                    }
                }
            }
        }

        public static void LeerDataTable()
        {
            // Use 'using' blocks to ensure resources (connection and command) are closed and disposed
            using (SqlConnection connection = new SqlConnection(CONEXION))
            {
                try
                {
                    SqlDataAdapter adapter = new SqlDataAdapter("SpLeerEscuela", connection);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    // Data is now in the DataTable object, no open connection needed
                    foreach (DataRow row in dataTable.Rows)
                    {
                        Console.WriteLine($"{row["Id"]}: {row["Valor"]} {row["NombreCortoEscuela"]}");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
        }

        /*public static void NombreMasCortoEscuela(string NombreEscuela)
        {
            StringBuilder printMessages = new StringBuilder();
            // Use 'using' blocks to ensure resources (connection and command) are closed and disposed
            using (SqlConnection connection = new SqlConnection(CONEXION))
            {
                using (SqlCommand command = new SqlCommand("SpNombreMasCortoEscuela", connection))
                {
                    connection.InfoMessage += (sender, e) =>
                    {
                        printMessages.AppendLine(e.Message);
                    };
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@NombreEscuela", NombreEscuela);

                    // 4. Create the SqlCommand object
                    try
                    {
                        connection.Open();
                        int registrosAfectados = command.ExecuteNonQuery();
                        Console.WriteLine($"Rows affected: {registrosAfectados}");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message);
                    }
                    finally
                    {
                        // Display the captured print messages
                        Console.WriteLine("\n--- Stored Procedure Print Messages ---");
                        Console.WriteLine(printMessages.ToString());
                    }
                }
            }
        }
        */

        public static void NombreMasCortoEscuela(string NombreEscuela)
        {
            // Use 'using' blocks to ensure resources (connection and command) are closed and disposed
            using (SqlConnection connection = new SqlConnection(CONEXION))
            {
                using (SqlCommand command = new SqlCommand("SpNombreMasCortoEscuela", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@NombreEscuela", NombreEscuela);

                    // 4. Create the SqlCommand object
                    try
                    {

                        connection.Open();
                        object resultado = command.ExecuteScalar();
                        if (resultado != null)
                        {
                            /*int existe = Convert.ToInt32(resultado);
                            Si le pasas un string a eso hace fallar a la app*/

                            int existe;
                            int.TryParse(resultado.ToString(), out existe);

                            // 4. Imprimir el resultado
                            if (existe == 1)
                                Console.WriteLine("Existe");
                            else
                                Console.WriteLine("No existe");
                        }                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message);
                    }
                }
            }
        }
        

    }
}