using CapaDatos;
using CapaEntidad;
using CapaNegocio.N_InterfaceCliente;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaNegocio.N_ServiciosCliente
{
    public class ClienteService : IClienteService
    {
        private readonly IClienteRepository repo;
        public ClienteService(IClienteRepository repository)
        {
            repo = repository;
        }
        public void Registrar(Cliente cliente, ContactoCliente contacto)
        {

            int id = repo.InsertarCliente(cliente);
            repo.InsertarContacto(id, contacto);
        }
        public void Modificar(Cliente cliente, ContactoCliente contacto)
        {
            repo.ModificarCliente(cliente);
            repo.ModificarContacto(contacto);
        }
        public void Eliminar(Cliente idCliente)
        {
            repo.EliminarCliente(idCliente);
        }

        public bool Existe(string cedula) 
        {
            return repo.CedulaExiste(cedula);
        }

        public List<ClienteDetalle> Listar(string buscar)
        {
            return repo.ListarClienteDetalle(buscar);
        }
    }
}
