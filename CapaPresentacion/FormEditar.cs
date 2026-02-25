using CapaDatos;
using CapaEntidad;
using CapaNegocio;
using CapaNegocio.N_InterfaceCliente;
using CapaNegocio.N_ServiciosCliente;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CapaPresentacion
{
    public partial class FormEditar : Form
    {
        private readonly IClienteService servicio;
        public FormEditar()
        {
            InitializeComponent();
            servicio = new ClienteService(new ClienteRepository());

        }
        Cliente objEntidad = new Cliente();
        ContactoCliente objEntidad_C = new ContactoCliente();
        public string IdCliente;

        private void btn_modificar_Click(object sender, EventArgs e)
        {
            try
            {
                objEntidad.IdCliente = Convert.ToInt32(IdCliente);
                objEntidad.Nombres = txt_nombre.Text.Trim();
                objEntidad.Apellidos = txt_apellido.Text.Trim();
                objEntidad.Cedula = txt_cedula.Text.Trim();
                objEntidad.IdTipoCliente = cb_tipocliente.SelectedIndex + 1;

              

                objEntidad_C.IdCliente = Convert.ToInt32(IdCliente);
                objEntidad_C.TipoContacto = cb_tipocontacto.Text.Trim();
                objEntidad_C.ValorContacto = txt_contacto.Text.Trim();
                servicio.Modificar(objEntidad, objEntidad_C);

                MessageBox.Show("se han editado los datos correctamente.");
                limpiarcampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("no se ha editado los datos correctamente" + ex);
            }
        }
        public void limpiarcampos()
        {
            txt_nombre.Text = "";
            txt_apellido.Text = "";
            txt_cedula.Text = "";
            cb_tipocontacto.Text = "";
            txt_contacto.Text = "";
            cb_tipocliente.Text = "";
            txt_nombre.Focus();
            this.Close();
        }
        private void FormEditar_Load(object sender, EventArgs e)
        {

        }
    }
}
