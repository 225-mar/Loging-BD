using System;
using System.Text;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using System.Security.Cryptography;

public class bd
{
    private readonly string connectionString = "server=localhost;database=login;uid=root;pwd=root;";
    private MySqlConnection cn;

    public bd()
    {
        cn = new MySqlConnection(connectionString);
    }

    private void AbrirConexion()
    {
        try
        {
            if (cn.State == ConnectionState.Closed)
            {
                cn.Open();
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Error al abrir la conexión: " + ex.Message);
        }
    }

    private void CerrarConexion()
    {
        if (cn.State == ConnectionState.Open)
        {
            cn.Close();
        }
    }

    public static string HashSHA1(string texto)
    {
        using (SHA1Managed sha1 = new SHA1Managed())
        {
            var hash = sha1.ComputeHash(Encoding.UTF8.GetBytes(texto));
            var sb = new StringBuilder(hash.Length * 2);

            foreach (byte b in hash)
            {
                sb.Append(b.ToString("x2"));
            }

            return sb.ToString();
        }
    }

    public bool ValidarLogin(string usuario, string password)
    {
        bool valido = false;
        string passHasheado = HashSHA1(password);

        try
        {
            AbrirConexion();
            string query = "SELECT COUNT(*) FROM usuarios WHERE usuario = @usuario AND contraseña = @contraseña";
            MySqlCommand cmd = new MySqlCommand(query, cn);
            cmd.Parameters.AddWithValue("@usuario", usuario);
            cmd.Parameters.AddWithValue("@contraseña", passHasheado);

            int resultado = Convert.ToInt32(cmd.ExecuteScalar());

            if (resultado > 0)
            {
                valido = true;
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Error al validar usuario: " + ex.Message);
        }
        finally
        {
            CerrarConexion();
        }
        return valido;
    }

    public bool RegistrarUsuario(string usuario, string password, string nombre, string apellido, string email, string telefono, DateTime fechaNacimiento)
    {
        bool registrado = false;
        string passHasheado = HashSHA1(password);

        try
        {
            AbrirConexion();
            string query = "INSERT INTO usuarios (usuario, contraseña, nombre, apellido, email, telefono, fecha_nacimiento) VALUES (@usuario, @contraseña, @nombre, @apellido, @email, @telefono, @fecha_nacimiento)";
            MySqlCommand cmd = new MySqlCommand(query, cn);
            cmd.Parameters.AddWithValue("@usuario", usuario);
            cmd.Parameters.AddWithValue("@contraseña", passHasheado);
            cmd.Parameters.AddWithValue("@nombre", nombre);
            cmd.Parameters.AddWithValue("@apellido", apellido);
            cmd.Parameters.AddWithValue("@email", email);
            cmd.Parameters.AddWithValue("@telefono", telefono);
            cmd.Parameters.AddWithValue("@fecha_nacimiento", fechaNacimiento);

            if (cmd.ExecuteNonQuery() > 0)
            {
                registrado = true;
            }
        }
        catch (MySqlException ex)
        {
            if (ex.Number == 1062)
            {
                MessageBox.Show("Error: El nombre de usuario ya existe.");
            }
            else
            {
                MessageBox.Show("Error al registrar: " + ex.Message);
            }
        }
        finally
        {
            CerrarConexion();
        }
        return registrado;
    }

    public DataTable ObtenerUsuarios()
    {
        DataTable dtUsuarios = new DataTable();
        try
        {
            AbrirConexion();
            string query = "SELECT UsuarioId, usuario, nombre, apellido, email, telefono, fecha_nacimiento FROM usuarios";
            MySqlDataAdapter adapter = new MySqlDataAdapter(query, cn);
            adapter.Fill(dtUsuarios);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Error al obtener usuarios: " + ex.Message);
        }
        finally
        {
            CerrarConexion();
        }
        return dtUsuarios;
    }
}