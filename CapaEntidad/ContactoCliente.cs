using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidad
{
    public class ContactoCliente
    {
        public int IdContacto { get; set; }
        public int IdCliente { get; set; }
        public string TipoContacto { get; set; }
        public string ValorContacto { get; set; }
    }
}
