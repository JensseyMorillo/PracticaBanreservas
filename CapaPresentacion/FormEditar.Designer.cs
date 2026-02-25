
namespace CapaPresentacion
{
    partial class FormEditar
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.cb_tipocliente = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txt_contacto = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.cb_tipocontacto = new System.Windows.Forms.ComboBox();
            this.txt_cedula = new System.Windows.Forms.TextBox();
            this.lblnombre = new System.Windows.Forms.Label();
            this.txt_apellido = new System.Windows.Forms.TextBox();
            this.lblapellido = new System.Windows.Forms.Label();
            this.txt_nombre = new System.Windows.Forms.TextBox();
            this.lbltelefono = new System.Windows.Forms.Label();
            this.lblcedula = new System.Windows.Forms.Label();
            this.textEstado = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.btn_modificar = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // cb_tipocliente
            // 
            this.cb_tipocliente.FormattingEnabled = true;
            this.cb_tipocliente.Items.AddRange(new object[] {
            "estandar",
            "vip"});
            this.cb_tipocliente.Location = new System.Drawing.Point(315, 262);
            this.cb_tipocliente.Name = "cb_tipocliente";
            this.cb_tipocliente.Size = new System.Drawing.Size(100, 21);
            this.cb_tipocliente.TabIndex = 50;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(176, 260);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(119, 22);
            this.label1.TabIndex = 49;
            this.label1.Text = "Tipo Cliente";
            // 
            // txt_contacto
            // 
            this.txt_contacto.Location = new System.Drawing.Point(315, 220);
            this.txt_contacto.Name = "txt_contacto";
            this.txt_contacto.Size = new System.Drawing.Size(100, 20);
            this.txt_contacto.TabIndex = 48;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(176, 218);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(90, 22);
            this.label2.TabIndex = 47;
            this.label2.Text = "Contacto";
            // 
            // cb_tipocontacto
            // 
            this.cb_tipocontacto.FormattingEnabled = true;
            this.cb_tipocontacto.Items.AddRange(new object[] {
            "Telefono",
            "Celular",
            "Correo"});
            this.cb_tipocontacto.Location = new System.Drawing.Point(318, 172);
            this.cb_tipocontacto.Name = "cb_tipocontacto";
            this.cb_tipocontacto.Size = new System.Drawing.Size(97, 21);
            this.cb_tipocontacto.TabIndex = 46;
            // 
            // txt_cedula
            // 
            this.txt_cedula.Location = new System.Drawing.Point(315, 126);
            this.txt_cedula.Name = "txt_cedula";
            this.txt_cedula.Size = new System.Drawing.Size(100, 20);
            this.txt_cedula.TabIndex = 45;
            // 
            // lblnombre
            // 
            this.lblnombre.AutoSize = true;
            this.lblnombre.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblnombre.Location = new System.Drawing.Point(176, 34);
            this.lblnombre.Name = "lblnombre";
            this.lblnombre.Size = new System.Drawing.Size(79, 22);
            this.lblnombre.TabIndex = 39;
            this.lblnombre.Text = "Nombre";
            // 
            // txt_apellido
            // 
            this.txt_apellido.Location = new System.Drawing.Point(315, 82);
            this.txt_apellido.Name = "txt_apellido";
            this.txt_apellido.Size = new System.Drawing.Size(100, 20);
            this.txt_apellido.TabIndex = 44;
            // 
            // lblapellido
            // 
            this.lblapellido.AutoSize = true;
            this.lblapellido.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblapellido.Location = new System.Drawing.Point(176, 80);
            this.lblapellido.Name = "lblapellido";
            this.lblapellido.Size = new System.Drawing.Size(82, 22);
            this.lblapellido.TabIndex = 41;
            this.lblapellido.Text = "Apellido";
            // 
            // txt_nombre
            // 
            this.txt_nombre.Location = new System.Drawing.Point(315, 36);
            this.txt_nombre.Name = "txt_nombre";
            this.txt_nombre.Size = new System.Drawing.Size(100, 20);
            this.txt_nombre.TabIndex = 40;
            // 
            // lbltelefono
            // 
            this.lbltelefono.AutoSize = true;
            this.lbltelefono.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbltelefono.Location = new System.Drawing.Point(176, 170);
            this.lbltelefono.Name = "lbltelefono";
            this.lbltelefono.Size = new System.Drawing.Size(136, 22);
            this.lbltelefono.TabIndex = 43;
            this.lbltelefono.Text = "Tipo Contacto";
            // 
            // lblcedula
            // 
            this.lblcedula.AutoSize = true;
            this.lblcedula.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblcedula.Location = new System.Drawing.Point(176, 126);
            this.lblcedula.Name = "lblcedula";
            this.lblcedula.Size = new System.Drawing.Size(73, 22);
            this.lblcedula.TabIndex = 42;
            this.lblcedula.Text = "Cedula";
            // 
            // textEstado
            // 
            this.textEstado.Location = new System.Drawing.Point(315, 308);
            this.textEstado.Name = "textEstado";
            this.textEstado.Size = new System.Drawing.Size(100, 20);
            this.textEstado.TabIndex = 52;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(125, 306);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(170, 22);
            this.label3.TabIndex = 51;
            this.label3.Text = "Estado del cliente";
            // 
            // btn_modificar
            // 
            this.btn_modificar.Location = new System.Drawing.Point(256, 354);
            this.btn_modificar.Name = "btn_modificar";
            this.btn_modificar.Size = new System.Drawing.Size(106, 53);
            this.btn_modificar.TabIndex = 53;
            this.btn_modificar.Text = "Modificar";
            this.btn_modificar.UseVisualStyleBackColor = true;
            this.btn_modificar.Click += new System.EventHandler(this.btn_modificar_Click);
            // 
            // FormEditar
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(560, 450);
            this.Controls.Add(this.btn_modificar);
            this.Controls.Add(this.textEstado);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.cb_tipocliente);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txt_contacto);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.cb_tipocontacto);
            this.Controls.Add(this.txt_cedula);
            this.Controls.Add(this.lblnombre);
            this.Controls.Add(this.txt_apellido);
            this.Controls.Add(this.lblapellido);
            this.Controls.Add(this.txt_nombre);
            this.Controls.Add(this.lbltelefono);
            this.Controls.Add(this.lblcedula);
            this.Name = "FormEditar";
            this.Text = "FormEditar";
            this.Load += new System.EventHandler(this.FormEditar_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblnombre;
        private System.Windows.Forms.Label lblapellido;
        private System.Windows.Forms.Label lbltelefono;
        private System.Windows.Forms.Label lblcedula;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btn_modificar;
        public System.Windows.Forms.ComboBox cb_tipocliente;
        public System.Windows.Forms.TextBox txt_contacto;
        public System.Windows.Forms.ComboBox cb_tipocontacto;
        public System.Windows.Forms.TextBox txt_cedula;
        public System.Windows.Forms.TextBox txt_apellido;
        public System.Windows.Forms.TextBox txt_nombre;
        public System.Windows.Forms.TextBox textEstado;
    }
}