using CapaEntidad;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace CapaDatos
{
    public class ClienteRepository : IClienteRepository
    {
        private readonly SqlConnection conexion = new SqlConnection(ConfigurationManager.ConnectionStrings["conexion"].ConnectionString);
        public int InsertarCliente(Cliente cliente)
        {
            SqlCommand cmd = new SqlCommand("sp_InsertarCliente", conexion);
            cmd.CommandType = CommandType.StoredProcedure;
            conexion.Open();

            cmd.Parameters.AddWithValue("@nombre", cliente.Nombres);
            cmd.Parameters.AddWithValue("@apellidos", cliente.Apellidos);
            cmd.Parameters.AddWithValue("@cedula", cliente.Cedula);
            cmd.Parameters.AddWithValue("@id_tipo_cliente", cliente.IdTipoCliente);

            SqlParameter outputId = new SqlParameter("@nuevo_id_cliente", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };
            cmd.Parameters.Add(outputId);
            cmd.ExecuteNonQuery();
            conexion.Close();

            return (int)outputId.Value;
        }
        public void InsertarContacto(int idCliente, ContactoCliente contacto)
        {
            SqlCommand cmd = new SqlCommand("sp_InsertarContacto", conexion);
            cmd.CommandType = CommandType.StoredProcedure;
            conexion.Open();

            cmd.Parameters.AddWithValue("@id_cliente", idCliente);
            cmd.Parameters.AddWithValue("@tipo_contacto", contacto.TipoContacto);
            cmd.Parameters.AddWithValue("@valor_contacto", contacto.ValorContacto);


            cmd.ExecuteNonQuery();
            conexion.Close();
        }

        public void ModificarCliente(Cliente cliente)
        {
            SqlCommand cmd = new SqlCommand("sp_EditarCliente", conexion);
            cmd.CommandType = CommandType.StoredProcedure;
            conexion.Open();

            cmd.Parameters.AddWithValue("@Id_Cliente", cliente.IdCliente);
            cmd.Parameters.AddWithValue("@nombre", cliente.Nombres);
            cmd.Parameters.AddWithValue("@apellidos", cliente.Apellidos);
            cmd.Parameters.AddWithValue("@cedula", cliente.Cedula);
            cmd.Parameters.AddWithValue("@id_tipo_cliente", cliente.IdTipoCliente);
            cmd.Parameters.AddWithValue("@estado", cliente.Estado);
            cmd.ExecuteNonQuery();
            conexion.Close();
        }

        public void ModificarContacto(ContactoCliente contacto)
        {
            SqlCommand cmd = new SqlCommand("sp_EditarContacto", conexion);
            cmd.CommandType = CommandType.StoredProcedure;
            conexion.Open();

            cmd.Parameters.AddWithValue("@Id_Cliente", contacto.IdCliente);
            cmd.Parameters.AddWithValue("@tipo_contacto", contacto.TipoContacto);
            cmd.Parameters.AddWithValue("@valor_contacto", contacto.ValorContacto);
            cmd.ExecuteNonQuery();
            conexion.Close();
        }

        public void EliminarCliente(Cliente cliente)
        {
            SqlCommand cmd = new SqlCommand("sp_Eliminar", conexion);
            cmd.CommandType = CommandType.StoredProcedure;
            conexion.Open();

            cmd.Parameters.AddWithValue("@Id_Cliente", cliente.IdCliente);

            cmd.ExecuteNonQuery();
            conexion.Close();
        }

        public bool CedulaExiste(string cedula)
        {
            bool existe = false;

            SqlCommand cmd = new SqlCommand(
                "SELECT COUNT(*) FROM cliente WHERE cedula = @cedula",
                conexion
            );

            cmd.Parameters.AddWithValue("@cedula", cedula);

            conexion.Open();
            int cantidad = Convert.ToInt32(cmd.ExecuteScalar());
            conexion.Close();

            if (cantidad > 0)
                existe = true;

            return existe;
        }

        public List<ClienteDetalle> ListarClienteDetalle(string buscar)
        {
            SqlDataReader LeerFilas;
            SqlCommand cmd = new SqlCommand("sp_ListarClientesConContactos", conexion);
            cmd.CommandType = CommandType.StoredProcedure;

            conexion.Open();

            cmd.Parameters.AddWithValue("@buscar", buscar);

            LeerFilas = cmd.ExecuteReader();

            List<ClienteDetalle> lista = new List<ClienteDetalle>();

            while (LeerFilas.Read())
            {
                lista.Add(new ClienteDetalle
                {
                    IdCliente = LeerFilas.GetInt32(0),
                    Nombre = LeerFilas.GetString(1),
                    Apellidos = LeerFilas.GetString(2),
                    Cedula = LeerFilas.GetString(3),
                    TipoContacto = LeerFilas.GetString(4),
                    ValorContacto = LeerFilas.GetString(5),
                    IdTipoCliente = LeerFilas.GetInt32(6),
                    TipoCliente = LeerFilas.GetString(7),
                    Estado = LeerFilas.GetBoolean(8)
                });
            }

            LeerFilas.Close();
            conexion.Close();

            return lista;
        }

    }

}

