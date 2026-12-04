namespace ProyectoIntegrador.Formularios
{
    partial class FormSolicitudAdopcion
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
            pnlEncabezado = new Panel();
            lblDescripcion = new Label();
            lblTitulo = new Label();
            panelSolicitud = new Panel();
            txtSolicitud = new RichTextBox();
            labelInstrucciones = new Label();
            btnEnviar = new Button();
            pnlEncabezado.SuspendLayout();
            panelSolicitud.SuspendLayout();
            SuspendLayout();
            // 
            // pnlEncabezado
            // 
            pnlEncabezado.Controls.Add(lblDescripcion);
            pnlEncabezado.Controls.Add(lblTitulo);
            pnlEncabezado.Dock = DockStyle.Top;
            pnlEncabezado.Location = new Point(0, 0);
            pnlEncabezado.Name = "pnlEncabezado";
            pnlEncabezado.Size = new Size(734, 110);
            pnlEncabezado.TabIndex = 0;
            // 
            // lblDescripcion
            // 
            lblDescripcion.AutoSize = true;
            lblDescripcion.ForeColor = Color.White;
            lblDescripcion.Location = new Point(32, 65);
            lblDescripcion.Name = "lblDescripcion";
            lblDescripcion.Size = new Size(297, 15);
            lblDescripcion.TabIndex = 1;
            lblDescripcion.Text = "Completa tus datos para iniciar el proceso de adopción";
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Arial Rounded MT Bold", 21.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(30, 20);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(324, 33);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Solicitud de Adopción";
            lblTitulo.Click += lblTitulo_Click;
            // 
            // panelSolicitud
            // 
            panelSolicitud.Controls.Add(txtSolicitud);
            panelSolicitud.Controls.Add(labelInstrucciones);
            panelSolicitud.Location = new Point(20, 130);
            panelSolicitud.Name = "panelSolicitud";
            panelSolicitud.Size = new Size(695, 400);
            panelSolicitud.TabIndex = 1;
            // 
            // txtSolicitud
            // 
            txtSolicitud.Font = new Font("Arial Narrow", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSolicitud.Location = new Point(20, 90);
            txtSolicitud.Name = "txtSolicitud";
            txtSolicitud.Size = new Size(650, 270);
            txtSolicitud.TabIndex = 1;
            txtSolicitud.Text = "";
            // 
            // labelInstrucciones
            // 
            labelInstrucciones.AutoSize = true;
            labelInstrucciones.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelInstrucciones.ForeColor = Color.White;
            labelInstrucciones.Location = new Point(20, 20);
            labelInstrucciones.Name = "labelInstrucciones";
            labelInstrucciones.Size = new Size(650, 36);
            labelInstrucciones.TabIndex = 0;
            labelInstrucciones.Text = "Escribe brevemente tu solicitud de adopción. Incluye tu nombre completo, edad, \r\ncelular, dirección y por qué deseas adoptar.";
            // 
            // btnEnviar
            // 
            btnEnviar.BackColor = Color.MidnightBlue;
            btnEnviar.FlatStyle = FlatStyle.Flat;
            btnEnviar.Font = new Font("Arial Black", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEnviar.ForeColor = SystemColors.ButtonFace;
            btnEnviar.Location = new Point(20, 555);
            btnEnviar.Name = "btnEnviar";
            btnEnviar.Size = new Size(180, 45);
            btnEnviar.TabIndex = 2;
            btnEnviar.Text = "Enviar solicitud";
            btnEnviar.UseVisualStyleBackColor = false;
            btnEnviar.Click += btnEnviar_Click;
            // 
            // FormSolicitudAdopcion
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.MidnightBlue;
            ClientSize = new Size(734, 661);
            Controls.Add(btnEnviar);
            Controls.Add(panelSolicitud);
            Controls.Add(pnlEncabezado);
            MaximizeBox = false;
            Name = "FormSolicitudAdopcion";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FormSolicitudAdopcion";
            Load += FormSolicitudAdopcion_Load;
            pnlEncabezado.ResumeLayout(false);
            pnlEncabezado.PerformLayout();
            panelSolicitud.ResumeLayout(false);
            panelSolicitud.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlEncabezado;
        private Label lblDescripcion;
        private Label lblTitulo;
        private Panel panelSolicitud;
        private Label labelInstrucciones;
        private RichTextBox txtSolicitud;
        private Button buttonVolverInicio1;
        private Button btnEnviar;
    }
}