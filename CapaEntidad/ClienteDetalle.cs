using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidad
{
    public class ClienteDetalle
    {
        public int IdCliente { get; set; }
        public string Nombre { get; set; }
        public string Apellidos { get; set; }
        public string Cedula { get; set; }
        public string TipoContacto { get; set; }
        public string ValorContacto { get; set; }
        public string TipoCliente { get; set; }
        public int IdTipoCliente { get; set; }
        public bool Estado { get; set; }
    }
}
