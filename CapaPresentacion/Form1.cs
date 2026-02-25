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
    public partial class Form1 : Form
    {
        private readonly IClienteService servicio;
        public Form1()
        {
            InitializeComponent();
            servicio = new ClienteService(new ClienteRepository());
        }

        Cliente objEntidad = new Cliente();
        ContactoCliente objEntidad_C = new ContactoCliente();
        public string IdCliente;

        private void btn_insertar_Click(object sender, EventArgs e)
        {
            if (validarcampos())
            {
                if(validarcedula()){

                    try
                    {
                        objEntidad.Nombres = txt_nombre.Text.Trim();
                        objEntidad.Apellidos = txt_apellido.Text.Trim();
                        objEntidad.Cedula = txt_cedula.Text.Trim();
                        objEntidad.IdTipoCliente = cb_tipocliente.SelectedIndex + 1;

                        objEntidad_C.TipoContacto = cb_tipocontacto.Text.Trim();
                        objEntidad_C.ValorContacto = txt_contacto.Text.Trim();

                        servicio.Registrar(objEntidad, objEntidad_C);

                        MessageBox.Show("se han guardado los datos correctamente.");
                        mostrartabla("");
                        limpiarcampos();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("no se ha guardado los datos correctamente" + ex);
                    }


                }
               
            }
        }
        private void btn_modificar_Click(object sender, EventArgs e)
        {
           
        }
        private void btn_eliminar_Click(object sender, EventArgs e)
        {
            if (tablaClientes.SelectedRows.Count > 0)
            {
                if (MessageBox.Show("Estas Seguro que Deseas Eliminar estos datos", "Aviso", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
                {
                    objEntidad.IdCliente = Convert.ToInt32(tablaClientes.CurrentRow.Cells[0].Value.ToString());
                    servicio.Eliminar(objEntidad);
                    mostrartabla("");
                }
            }
        }

        public bool validarcedula()
        {
            bool ok = true;
            if (servicio.Existe(txt_cedula.Text.Trim()))
            {
                ok = false;
                MessageBox.Show("La cédula ya está registrada.",
                                "Validación",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
               
            }

            return ok;
        }
        public void acciontabla()
        {
            tablaClientes.Columns[0].Visible = false;
            tablaClientes.Columns[7].Visible = false;
            tablaClientes.ClearSelection();
        }
        public void mostrartabla(string buscar)
        {
            tablaClientes.DataSource = servicio.Listar(buscar);
        }
        private bool validarcampos()
        {
            bool Ok = true;
            if (txt_nombre.Text == "")
            {
                Ok = false;
                errorProvider1.SetError(txt_nombre, "Ingrese su nombre.");
            }
            else if (!SoloLetras(txt_nombre.Text))
            {
                Ok = false;
                errorProvider1.SetError(txt_nombre, "El nombre solo debe contener letras.");
            }
            if (txt_apellido.Text == "")
            {
                Ok = false;
                errorProvider1.SetError(txt_apellido, "Ingrese su apellido.");
            }
            else if (!SoloLetras(txt_apellido.Text))
            {
                Ok = false;
                errorProvider1.SetError(txt_apellido, "El nombre solo debe contener letras.");
            }
            if (txt_cedula.Text == "")
            {
                Ok = false;
                errorProvider1.SetError(txt_cedula, "Ingrese una cedula.");
            }
            else
            {
                if (!CedulaValida(txt_cedula.Text))
                {
                    Ok = false;
                    errorProvider1.SetError(txt_cedula, "La cédula debe tener 11 dígitos.");
                }
            }
            if (cb_tipocontacto.Text == "")
            {
                Ok = false;
                errorProvider1.SetError(cb_tipocontacto, "Ingrese un correo.");
            }
            if (cb_tipocliente.Text == "")
            {
                Ok = false;
                errorProvider1.SetError(cb_tipocliente, "Ingrese el tipo de cliente.");
            }
            if (txt_contacto.Text == "")
            {
                Ok = false;
                errorProvider1.SetError(txt_contacto, "Ingrese un correo.");
            }else if(cb_tipocontacto.Text == "Correo")
            {
                if (!CorreoValido(txt_contacto.Text))
                {
                    Ok = false;
                    errorProvider1.SetError(txt_contacto, "Ingrese un correo valido.");
                }
            }else if (cb_tipocontacto.Text == "Telefono")
            {
                if (!TelefonoValido(txt_contacto.Text))
                {
                    Ok = false;
                    errorProvider1.SetError(txt_contacto, "El numero telefonico debe tener 10 digitos.");
                }
            }else if (cb_tipocontacto.Text == "Celular")
            {
                if (!CelularValido(txt_contacto.Text))
                {
                    Ok = false;
                    errorProvider1.SetError(txt_contacto, "El numero telefonico debe tener 10 digitos.");
                }
            }
            return Ok;
        }
        static bool SoloLetras(string texto)
        {
            return texto.All(char.IsLetter);
        }
        static bool CedulaValida(string cedula)
        {
            return cedula.All(char.IsDigit) && cedula.Length == 11;
        }
        static bool TelefonoValido(string telefono)
        {
            return telefono.All(char.IsDigit) && telefono.Length == 10;
        }
        static bool CelularValido(string celular)
        {
            return celular.All(char.IsDigit) && celular.Length == 10;
        }
        static bool CorreoValido(string correo)
        {
            return correo.Contains("@") && correo.Contains(".") && correo.Length >= 5;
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
        }
        private void label1_Click(object sender, EventArgs e)
        {

        }
        private void cb_tipocliente_SelectedIndexChanged(object sender, EventArgs e)
        {
           
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            if (cb_tipocliente.SelectedIndex == 0)
            {
                objEntidad.IdTipoCliente = 1; // Estandar
            }
            else if (cb_tipocliente.SelectedIndex == 1)
            {
                objEntidad.IdTipoCliente = 2; // VIP
            }
            mostrartabla("");
            acciontabla();
        }

        private void btn_buscar_Click(object sender, EventArgs e)
        {
            mostrartabla(txt_buscar.Text);
        }
        private void btn_eliminar_Click_1(object sender, EventArgs e)
        {
            if (tablaClientes.SelectedRows.Count > 0)
            {
                if (MessageBox.Show("Estas Seguro que Deseas Eliminar estos datos", "Aviso", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
                {
                    objEntidad.IdCliente = Convert.ToInt32(tablaClientes.CurrentRow.Cells[0].Value.ToString());
                    servicio.Eliminar(objEntidad);
                    mostrartabla("");
                }
            }
        }
        private void btn_limpiar_Click(object sender, EventArgs e)
        {
            txt_nombre.Text = "";
            txt_apellido.Text = "";
            txt_cedula.Text = "";
            cb_tipocontacto.Text = "";
            txt_contacto.Text = "";
            cb_tipocliente.Text = "";
            txt_nombre.Focus();
        }
        private void btn_modificar_Click_1(object sender, EventArgs e)
        {
            if (tablaClientes.SelectedRows.Count > 0)
            {
                FormEditar vista_editar = new FormEditar();

                vista_editar.IdCliente = tablaClientes.CurrentRow.Cells[0].Value.ToString();
                vista_editar.txt_nombre.Text = tablaClientes.CurrentRow.Cells[1].Value.ToString();
                vista_editar.txt_apellido.Text = tablaClientes.CurrentRow.Cells[2].Value.ToString();
                vista_editar.txt_cedula.Text = tablaClientes.CurrentRow.Cells[3].Value.ToString();
                vista_editar.cb_tipocontacto.Text = tablaClientes.CurrentRow.Cells[4].Value.ToString();
                vista_editar.txt_contacto.Text = tablaClientes.CurrentRow.Cells[5].Value.ToString();
                vista_editar.cb_tipocliente.Text = tablaClientes.CurrentRow.Cells[6].Value.ToString();
                vista_editar.textEstado.Text = tablaClientes.CurrentRow.Cells[7].Value.ToString();
                vista_editar.ShowDialog();

                mostrartabla("");
                acciontabla();
            }
            else
            {
                MessageBox.Show("Seleccione la informacion que desea editar.");
            }
        }
    }
}
