namespace CafeteriaApp
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.lblnombreBebida = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.txtCambia = new System.Windows.Forms.TextBox();
            this.lblVariable = new System.Windows.Forms.Label();
            this.txtTamaño = new System.Windows.Forms.TextBox();
            this.lblTamaño = new System.Windows.Forms.Label();
            this.txtPrecio = new System.Windows.Forms.TextBox();
            this.lblPrecio = new System.Windows.Forms.Label();
            this.rdbLicuados = new System.Windows.Forms.RadioButton();
            this.rdbCaliente = new System.Windows.Forms.RadioButton();
            this.rdbFria = new System.Windows.Forms.RadioButton();
            this.panel2 = new System.Windows.Forms.Panel();
            this.lblCantidad = new System.Windows.Forms.Label();
            this.lsbBebidas = new System.Windows.Forms.ListBox();
            this.label1 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtNombre
            // 
            this.txtNombre.Location = new System.Drawing.Point(21, 69);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(269, 22);
            this.txtNombre.TabIndex = 0;
            this.txtNombre.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // lblnombreBebida
            // 
            this.lblnombreBebida.AutoSize = true;
            this.lblnombreBebida.Location = new System.Drawing.Point(18, 50);
            this.lblnombreBebida.Name = "lblnombreBebida";
            this.lblnombreBebida.Size = new System.Drawing.Size(53, 16);
            this.lblnombreBebida.TabIndex = 1;
            this.lblnombreBebida.Text = "nombre";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btnGuardar);
            this.panel1.Controls.Add(this.txtCambia);
            this.panel1.Controls.Add(this.lblVariable);
            this.panel1.Controls.Add(this.txtTamaño);
            this.panel1.Controls.Add(this.lblTamaño);
            this.panel1.Controls.Add(this.txtPrecio);
            this.panel1.Controls.Add(this.lblPrecio);
            this.panel1.Controls.Add(this.rdbLicuados);
            this.panel1.Controls.Add(this.rdbCaliente);
            this.panel1.Controls.Add(this.rdbFria);
            this.panel1.Controls.Add(this.lblnombreBebida);
            this.panel1.Controls.Add(this.txtNombre);
            this.panel1.Location = new System.Drawing.Point(0, 2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(339, 448);
            this.panel1.TabIndex = 2;
            // 
            // btnGuardar
            // 
            this.btnGuardar.Location = new System.Drawing.Point(113, 328);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(75, 23);
            this.btnGuardar.TabIndex = 11;
            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.UseVisualStyleBackColor = true;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // txtCambia
            // 
            this.txtCambia.Location = new System.Drawing.Point(21, 268);
            this.txtCambia.Name = "txtCambia";
            this.txtCambia.Size = new System.Drawing.Size(213, 22);
            this.txtCambia.TabIndex = 10;
            // 
            // lblVariable
            // 
            this.lblVariable.AutoSize = true;
            this.lblVariable.Location = new System.Drawing.Point(18, 249);
            this.lblVariable.Name = "lblVariable";
            this.lblVariable.Size = new System.Drawing.Size(79, 16);
            this.lblVariable.TabIndex = 9;
            this.lblVariable.Text = "temperatura";
            // 
            // txtTamaño
            // 
            this.txtTamaño.Location = new System.Drawing.Point(21, 204);
            this.txtTamaño.Name = "txtTamaño";
            this.txtTamaño.Size = new System.Drawing.Size(178, 22);
            this.txtTamaño.TabIndex = 8;
            // 
            // lblTamaño
            // 
            this.lblTamaño.AutoSize = true;
            this.lblTamaño.Location = new System.Drawing.Point(18, 185);
            this.lblTamaño.Name = "lblTamaño";
            this.lblTamaño.Size = new System.Drawing.Size(58, 16);
            this.lblTamaño.TabIndex = 7;
            this.lblTamaño.Text = "Tamaño";
            // 
            // txtPrecio
            // 
            this.txtPrecio.Location = new System.Drawing.Point(21, 148);
            this.txtPrecio.Name = "txtPrecio";
            this.txtPrecio.Size = new System.Drawing.Size(167, 22);
            this.txtPrecio.TabIndex = 6;
            // 
            // lblPrecio
            // 
            this.lblPrecio.AutoSize = true;
            this.lblPrecio.Location = new System.Drawing.Point(18, 116);
            this.lblPrecio.Name = "lblPrecio";
            this.lblPrecio.Size = new System.Drawing.Size(46, 16);
            this.lblPrecio.TabIndex = 5;
            this.lblPrecio.Text = "Precio";
            // 
            // rdbLicuados
            // 
            this.rdbLicuados.AutoSize = true;
            this.rdbLicuados.Location = new System.Drawing.Point(240, 11);
            this.rdbLicuados.Name = "rdbLicuados";
            this.rdbLicuados.Size = new System.Drawing.Size(83, 20);
            this.rdbLicuados.TabIndex = 4;
            this.rdbLicuados.TabStop = true;
            this.rdbLicuados.Text = "Licuados";
            this.rdbLicuados.UseVisualStyleBackColor = true;
            this.rdbLicuados.CheckedChanged += new System.EventHandler(this.rdbLicuados_CheckedChanged);
            // 
            // rdbCaliente
            // 
            this.rdbCaliente.AutoSize = true;
            this.rdbCaliente.Location = new System.Drawing.Point(113, 10);
            this.rdbCaliente.Name = "rdbCaliente";
            this.rdbCaliente.Size = new System.Drawing.Size(121, 20);
            this.rdbCaliente.TabIndex = 3;
            this.rdbCaliente.TabStop = true;
            this.rdbCaliente.Text = "bebida caliente";
            this.rdbCaliente.UseVisualStyleBackColor = true;
            this.rdbCaliente.CheckedChanged += new System.EventHandler(this.rdbCaliente_CheckedChanged);
            // 
            // rdbFria
            // 
            this.rdbFria.AutoSize = true;
            this.rdbFria.Location = new System.Drawing.Point(4, 11);
            this.rdbFria.Name = "rdbFria";
            this.rdbFria.Size = new System.Drawing.Size(93, 20);
            this.rdbFria.TabIndex = 2;
            this.rdbFria.TabStop = true;
            this.rdbFria.Text = "Bebida fria";
            this.rdbFria.UseVisualStyleBackColor = true;
            this.rdbFria.CheckedChanged += new System.EventHandler(this.rdbFria_CheckedChanged);
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.lblCantidad);
            this.panel2.Controls.Add(this.lsbBebidas);
            this.panel2.Controls.Add(this.label1);
            this.panel2.Location = new System.Drawing.Point(345, 2);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(451, 436);
            this.panel2.TabIndex = 3;
            // 
            // lblCantidad
            // 
            this.lblCantidad.AutoSize = true;
            this.lblCantidad.Location = new System.Drawing.Point(104, 342);
            this.lblCantidad.Name = "lblCantidad";
            this.lblCantidad.Size = new System.Drawing.Size(145, 16);
            this.lblCantidad.TabIndex = 2;
            this.lblCantidad.Text = "0 Bebidas Registradas";
            // 
            // lsbBebidas
            // 
            this.lsbBebidas.FormattingEnabled = true;
            this.lsbBebidas.ItemHeight = 16;
            this.lsbBebidas.Location = new System.Drawing.Point(3, 34);
            this.lsbBebidas.Name = "lsbBebidas";
            this.lsbBebidas.Size = new System.Drawing.Size(445, 260);
            this.lsbBebidas.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(25, 10);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(135, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Bebidas Registradas";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.Label lblnombreBebida;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.RadioButton rdbLicuados;
        private System.Windows.Forms.RadioButton rdbCaliente;
        private System.Windows.Forms.RadioButton rdbFria;
        private System.Windows.Forms.TextBox txtTamaño;
        private System.Windows.Forms.Label lblTamaño;
        private System.Windows.Forms.TextBox txtPrecio;
        private System.Windows.Forms.Label lblPrecio;
        private System.Windows.Forms.Label lblVariable;
        private System.Windows.Forms.TextBox txtCambia;
        private System.Windows.Forms.ListBox lsbBebidas;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Label lblCantidad;
    }
}

