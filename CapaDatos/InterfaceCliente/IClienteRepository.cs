using CapaEntidad;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatos
{
    public interface IClienteRepository
    {
        int InsertarCliente(Cliente cliente);
        void InsertarContacto(int idCliente, ContactoCliente contacto);
        void ModificarCliente(Cliente cliente);
        void ModificarContacto(ContactoCliente contacto);
        void EliminarCliente(Cliente cliente);
        bool CedulaExiste(string cedula);
        List<ClienteDetalle> ListarClienteDetalle(string buscar);

    }
}
