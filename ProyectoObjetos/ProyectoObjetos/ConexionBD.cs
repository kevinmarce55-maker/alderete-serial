using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using MySql.Data.MySqlClient;

namespace ProyectoObjetos
{
    public class ConexionBD
    {
        // 1. La cadena de conexión
        private string cadenaConexion = "Server=localhost;Database=BibliotecaJuegos;Uid=root;Pwd=;";

        // 2. Método para cargar los juegos en el ComboBox
        public List<Juego> ObtenerJuegos()
        {
            List<Juego> listaJuegos = new List<Juego>();
            string query = "SELECT IdJuego, Titulo FROM Juegos ORDER BY Titulo ASC";

            using (MySqlConnection conexion = new MySqlConnection(cadenaConexion))
            {
                using (MySqlCommand comando = new MySqlCommand(query, conexion))
                {
                    try
                    {
                        conexion.Open();
                        using (MySqlDataReader reader = comando.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Juego j = new Juego
                                {
                                    IdJuego = Convert.ToInt32(reader["IdJuego"]),
                                    Titulo = reader["Titulo"].ToString()
                                };
                                listaJuegos.Add(j);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        System.Windows.Forms.MessageBox.Show("Error al cargar juegos: " + ex.Message);
                    }
                }
            }
            return listaJuegos;
        }

        // 3. Método para filtrar los datos de MySQL dinámicamente
        public List<ResultadoFiltro> ObtenerDatosFiltrados(string nombreAmigo, string juegoSeleccionado, List<string> plataformasElegidas)
        {
            List<ResultadoFiltro> resultados = new List<ResultadoFiltro>();

            string query = @"SELECT a.Nombre AS Amigo, j.Titulo AS Juego, p.Nombre AS Plataforma 
                             FROM Biblioteca b
                             JOIN Amigos a ON b.IdAmigo = a.IdAmigo
                             JOIN Juegos j ON b.IdJuego = j.IdJuego
                             JOIN Plataformas p ON b.IdPlataforma = p.IdPlataforma
                             WHERE 1=1";

            using (MySqlConnection conexion = new MySqlConnection(cadenaConexion))
            {
                using (MySqlCommand comando = new MySqlCommand())
                {
                    if (!string.IsNullOrWhiteSpace(nombreAmigo))
                    {
                        query += " AND a.Nombre LIKE @Nombre";
                        comando.Parameters.AddWithValue("@Nombre", "%" + nombreAmigo.Trim() + "%");
                    }

                    if (!string.IsNullOrWhiteSpace(juegoSeleccionado) && juegoSeleccionado != "[Todos]")
                    {
                        query += " AND j.Titulo = @Juego";
                        comando.Parameters.AddWithValue("@Juego", juegoSeleccionado);
                    }

                    if (plataformasElegidas != null && plataformasElegidas.Count > 0)
                    {
                        query += " AND p.Nombre IN (";
                        for (int i = 0; i < plataformasElegidas.Count; i++)
                        {
                            string paramName = "@Plat" + i;
                            query += paramName;
                            if (i < plataformasElegidas.Count - 1) query += ",";

                            comando.Parameters.AddWithValue(paramName, plataformasElegidas[i]);
                        }
                        query += ")";
                    }

                    comando.CommandText = query;
                    comando.Connection = conexion;

                    try
                    {
                        conexion.Open();
                        using (MySqlDataReader reader = comando.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                ResultadoFiltro fila = new ResultadoFiltro
                                {
                                    Amigo = reader["Amigo"].ToString(),
                                    Juego = reader["Juego"].ToString(),
                                    Plataforma = reader["Plataforma"].ToString()
                                };
                                resultados.Add(fila);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        System.Windows.Forms.MessageBox.Show("Error al filtrar datos: " + ex.Message);
                    }
                }
            }

            return resultados;
        }

        // 4. Método para obtener todas las plataformas
        public List<Plataforma> ObtenerPlataformas()
        {
            List<Plataforma> lista = new List<Plataforma>();
            string query = "SELECT IdPlataforma, Nombre FROM Plataformas";

            using (MySqlConnection conexion = new MySqlConnection(cadenaConexion))
            {
                using (MySqlCommand comando = new MySqlCommand(query, conexion))
                {
                    try
                    {
                        conexion.Open();
                        using (MySqlDataReader reader = comando.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                lista.Add(new Plataforma
                                {
                                    IdPlataforma = Convert.ToInt32(reader["IdPlataforma"]),
                                    Nombre = reader["Nombre"].ToString()
                                });
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        System.Windows.Forms.MessageBox.Show("Error al cargar plataformas: " + ex.Message);
                    }
                }
            }
            return lista;
        }

        // 5. Método para insertar una nueva relación en la biblioteca
        public bool AgregarABiblioteca(int idAmigo, int idJuego, int idPlataforma)
        {
            string query = "INSERT IGNORE INTO Biblioteca (IdAmigo, IdJuego, IdPlataforma) VALUES (@IdAmigo, @IdJuego, @IdPlataforma)";

            using (MySqlConnection conexion = new MySqlConnection(cadenaConexion))
            {
                using (MySqlCommand comando = new MySqlCommand(query, conexion))
                {
                    comando.Parameters.AddWithValue("@IdAmigo", idAmigo);
                    comando.Parameters.AddWithValue("@IdJuego", idJuego);
                    comando.Parameters.AddWithValue("@IdPlataforma", idPlataforma);

                    try
                    {
                        conexion.Open();
                        int filasAfectadas = comando.ExecuteNonQuery();
                        return filasAfectadas > 0;
                    }
                    catch (Exception ex)
                    {
                        System.Windows.Forms.MessageBox.Show("Error al guardar: " + ex.Message);
                        return false;
                    }
                }
            }
        }

        // 6. Método para eliminar una relación específica
        public bool EliminarDeBiblioteca(string nombreAmigo, string tituloJuego, string nombrePlataforma)
        {
            string query = @"DELETE b FROM Biblioteca b
                     JOIN Amigos a ON b.IdAmigo = a.IdAmigo
                     JOIN Juegos j ON b.IdJuego = j.IdJuego
                     JOIN Plataformas p ON b.IdPlataforma = p.IdPlataforma
                     WHERE a.Nombre = @Amigo AND j.Titulo = @Juego AND p.Nombre = @Plataforma";

            using (MySqlConnection conexion = new MySqlConnection(cadenaConexion))
            {
                using (MySqlCommand comando = new MySqlCommand(query, conexion))
                {
                    comando.Parameters.AddWithValue("@Amigo", nombreAmigo);
                    comando.Parameters.AddWithValue("@Juego", tituloJuego);
                    comando.Parameters.AddWithValue("@Plataforma", nombrePlataforma);

                    try
                    {
                        conexion.Open();
                        int filasAfectadas = comando.ExecuteNonQuery();
                        return filasAfectadas > 0;
                    }
                    catch (Exception ex)
                    {
                        System.Windows.Forms.MessageBox.Show("Error al eliminar: " + ex.Message);
                        return false;
                    }
                }
            }
        }

        // 7. Método para obtener todos los amigos
        public List<Amigo> ObtenerAmigos()
        {
            List<Amigo> lista = new List<Amigo>();
            string query = "SELECT IdAmigo, Nombre FROM Amigos ORDER BY Nombre ASC";

            using (MySqlConnection conexion = new MySqlConnection(cadenaConexion))
            {
                using (MySqlCommand comando = new MySqlCommand(query, conexion))
                {
                    try
                    {
                        conexion.Open();
                        using (MySqlDataReader reader = comando.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                lista.Add(new Amigo
                                {
                                    IdAmigo = Convert.ToInt32(reader["IdAmigo"]),
                                    Nombre = reader["Nombre"].ToString() ?? string.Empty
                                });
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        System.Windows.Forms.MessageBox.Show("Error al cargar amigos: " + ex.Message);
                    }
                }
            }
            return lista;
        }
        // Método inteligente para dar de alta escribiendo el nombre manualmente
        public bool AgregarAmigoYBiblioteca(string nombreAmigo, int idJuego, int idPlataforma)
        {
            using (MySqlConnection conexion = new MySqlConnection(cadenaConexion))
            {
                try
                {
                    conexion.Open();
                    int idAmigo = 0;

                    // 1. Nos fijamos si el amigo ya existe para no duplicarlo en la tabla Amigos
                    string queryBuscar = "SELECT IdAmigo FROM Amigos WHERE Nombre = @Nombre LIMIT 1";
                    using (MySqlCommand cmdBuscar = new MySqlCommand(queryBuscar, conexion))
                    {
                        cmdBuscar.Parameters.AddWithValue("@Nombre", nombreAmigo);
                        object result = cmdBuscar.ExecuteScalar();
                        if (result != null)
                        {
                            idAmigo = Convert.ToInt32(result);
                        }
                    }

                    // 2. Si no existe, lo insertamos primero en la tabla Amigos
                    if (idAmigo == 0)
                    {
                        string queryInsertAmigo = "INSERT INTO Amigos (Nombre) VALUES (@Nombre); SELECT LAST_INSERT_ID();";
                        using (MySqlCommand cmdInsertAmigo = new MySqlCommand(queryInsertAmigo, conexion))
                        {
                            cmdInsertAmigo.Parameters.AddWithValue("@Nombre", nombreAmigo);
                            idAmigo = Convert.ToInt32(cmdInsertAmigo.ExecuteScalar());
                        }
                    }

                    // 3. Ahora que tenemos el ID del amigo (sea viejo o nuevo), lo unimos con el juego en la Biblioteca
                    string queryBiblioteca = "INSERT IGNORE INTO Biblioteca (IdAmigo, IdJuego, IdPlataforma) VALUES (@IdAmigo, @IdJuego, @IdPlataforma)";
                    using (MySqlCommand cmdBiblio = new MySqlCommand(queryBiblioteca, conexion))
                    {
                        cmdBiblio.Parameters.AddWithValue("@IdAmigo", idAmigo);
                        cmdBiblio.Parameters.AddWithValue("@IdJuego", idJuego);
                        cmdBiblio.Parameters.AddWithValue("@IdPlataforma", idPlataforma);

                        int filasAfectadas = cmdBiblio.ExecuteNonQuery();
                        return filasAfectadas > 0;
                    }
                }
                catch (Exception ex)
                {
                    System.Windows.Forms.MessageBox.Show("Error en la base de datos: " + ex.Message);
                    return false;
                }
            }
        }
        // Método ultra inteligente para dar de alta Amigo y Juego escribiendo manualmente
        public bool AgregarAmigoJuegoYBiblioteca(string nombreAmigo, string tituloJuego, int idPlataforma)
        {
            using (MySqlConnection conexion = new MySqlConnection(cadenaConexion))
            {
                try
                {
                    conexion.Open();
                    int idAmigo = 0;
                    int idJuego = 0;

                    // 1. Validar / Insertar AMIGO
                    string queryBuscarAmigo = "SELECT IdAmigo FROM Amigos WHERE Nombre = @NombreAmigo LIMIT 1";
                    using (MySqlCommand cmdBuscarAmigo = new MySqlCommand(queryBuscarAmigo, conexion))
                    {
                        cmdBuscarAmigo.Parameters.AddWithValue("@NombreAmigo", nombreAmigo);
                        object result = cmdBuscarAmigo.ExecuteScalar();
                        if (result != null) idAmigo = Convert.ToInt32(result);
                    }

                    if (idAmigo == 0)
                    {
                        string queryInsertAmigo = "INSERT INTO Amigos (Nombre) VALUES (@NombreAmigo); SELECT LAST_INSERT_ID();";
                        using (MySqlCommand cmdInsertAmigo = new MySqlCommand(queryInsertAmigo, conexion))
                        {
                            cmdInsertAmigo.Parameters.AddWithValue("@NombreAmigo", nombreAmigo);
                            idAmigo = Convert.ToInt32(cmdInsertAmigo.ExecuteScalar());
                        }
                    }

                    // 2. Validar / Insertar JUEGO
                    string queryBuscarJuego = "SELECT IdJuego FROM Juegos WHERE Titulo = @TituloJuego LIMIT 1";
                    using (MySqlCommand cmdBuscarJuego = new MySqlCommand(queryBuscarJuego, conexion))
                    {
                        cmdBuscarJuego.Parameters.AddWithValue("@TituloJuego", tituloJuego);
                        object result = cmdBuscarJuego.ExecuteScalar();
                        if (result != null) idJuego = Convert.ToInt32(result);
                    }

                    if (idJuego == 0)
                    {
                        string queryInsertJuego = "INSERT INTO Juegos (Titulo) VALUES (@TituloJuego); SELECT LAST_INSERT_ID();";
                        using (MySqlCommand cmdInsertJuego = new MySqlCommand(queryInsertJuego, conexion))
                        {
                            cmdInsertJuego.Parameters.AddWithValue("@TituloJuego", tituloJuego);
                            idJuego = Convert.ToInt32(cmdInsertJuego.ExecuteScalar());
                        }
                    }

                    // 3. Insertar relación final en la Biblioteca
                    string queryBiblioteca = "INSERT IGNORE INTO Biblioteca (IdAmigo, IdJuego, IdPlataforma) VALUES (@IdAmigo, @IdJuego, @IdPlataforma)";
                    using (MySqlCommand cmdBiblio = new MySqlCommand(queryBiblioteca, conexion))
                    {
                        cmdBiblio.Parameters.AddWithValue("@IdAmigo", idAmigo);
                        cmdBiblio.Parameters.AddWithValue("@IdJuego", idJuego);
                        cmdBiblio.Parameters.AddWithValue("@IdPlataforma", idPlataforma);

                        int filasAfectadas = cmdBiblio.ExecuteNonQuery();
                        return filasAfectadas > 0;
                    }
                }
                catch (Exception ex)
                {
                    System.Windows.Forms.MessageBox.Show("Error en la base de datos: " + ex.Message);
                    return false;
                }
            }
        }
        // 8. Método para eliminar un juego por completo de la base de datos
        public bool EliminarJuegoTotal(string tituloJuego)
        {
            using (MySqlConnection conexion = new MySqlConnection(cadenaConexion))
            {
                try
                {
                    conexion.Open();
                    
                    // Primero borramos las relaciones en la tabla Biblioteca para que no tire error de clave foránea
                    string queryBiblio = @"DELETE b FROM Biblioteca b 
                                           JOIN Juegos j ON b.IdJuego = j.IdJuego 
                                           WHERE j.Titulo = @Titulo";
                    using (MySqlCommand cmdBiblio = new MySqlCommand(queryBiblio, conexion))
                    {
                        cmdBiblio.Parameters.AddWithValue("@Titulo", tituloJuego);
                        cmdBiblio.ExecuteNonQuery();
                    }

                    // Ahora sí, borramos el juego definitivo de la tabla Juegos
                    string queryJuego = "DELETE FROM Juegos WHERE Titulo = @Titulo";
                    using (MySqlCommand cmdJuego = new MySqlCommand(queryJuego, conexion))
                    {
                        cmdJuego.Parameters.AddWithValue("@Titulo", tituloJuego);
                        int filas = cmdJuego.ExecuteNonQuery();
                        return filas > 0;
                    }
                }
                catch (Exception ex)
                {
                    System.Windows.Forms.MessageBox.Show("Error al eliminar el juego en MySQL: " + ex.Message);
                    return false;
                }
            }
        }
        // Método para EDITAR el nombre de un juego (La 'U' del CRUD)
        public bool ModificarJuego(string nombreViejo, string nombreNuevo)
        {
            using (MySqlConnection conexion = new MySqlConnection(cadenaConexion))
            {
                try
                {
                    conexion.Open();
                    // Buscamos el juego por su nombre viejo y le cambiamos el título
                    string query = "UPDATE Juegos SET Titulo = @NombreNuevo WHERE Titulo = @NombreViejo";

                    using (MySqlCommand cmd = new MySqlCommand(query, conexion))
                    {
                        cmd.Parameters.AddWithValue("@NombreNuevo", nombreNuevo);
                        cmd.Parameters.AddWithValue("@NombreViejo", nombreViejo);

                        int filasAfectadas = cmd.ExecuteNonQuery();
                        return filasAfectadas > 0;
                    }
                }
                catch (Exception ex)
                {
                    System.Windows.Forms.MessageBox.Show("Error al editar el juego en MySQL: " + ex.Message);
                    return false;
                }
            }
        }
    }
}