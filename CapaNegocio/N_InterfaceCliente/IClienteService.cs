using CapaEntidad;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaNegocio.N_InterfaceCliente
{
    public interface IClienteService
    {
        void Registrar(Cliente cliente, ContactoCliente contacto);
        void Modificar(Cliente cliente, ContactoCliente contacto);
        void Eliminar(Cliente cliente);
        bool Existe(string cedula);
        List<ClienteDetalle> Listar(string buscar);
    }
}
