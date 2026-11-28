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
            lblTitulo = new Label();
            lblDescripcion = new Label();
            panelSolicitud = new Panel();
            labelInstrucciones = new Label();
            richtxtSolicitud = new RichTextBox();
            buttonVolverInicio1 = new Button();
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
            // panelSolicitud
            // 
            panelSolicitud.Controls.Add(richtxtSolicitud);
            panelSolicitud.Controls.Add(labelInstrucciones);
            panelSolicitud.Location = new Point(20, 130);
            panelSolicitud.Name = "panelSolicitud";
            panelSolicitud.Size = new Size(695, 400);
            panelSolicitud.TabIndex = 1;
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
            // richtxtSolicitud
            // 
            richtxtSolicitud.Font = new Font("Arial Narrow", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            richtxtSolicitud.Location = new Point(20, 90);
            richtxtSolicitud.Name = "richtxtSolicitud";
            richtxtSolicitud.Size = new Size(650, 270);
            richtxtSolicitud.TabIndex = 1;
            richtxtSolicitud.Text = "";
            // 
            // buttonVolverInicio1
            // 
            buttonVolverInicio1.BackColor = Color.DarkSlateBlue;
            buttonVolverInicio1.FlatStyle = FlatStyle.Flat;
            buttonVolverInicio1.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            buttonVolverInicio1.ForeColor = Color.White;
            buttonVolverInicio1.Location = new Point(20, 555);
            buttonVolverInicio1.Name = "buttonVolverInicio1";
            buttonVolverInicio1.Size = new Size(170, 40);
            buttonVolverInicio1.TabIndex = 3;
            buttonVolverInicio1.Text = "← Volver al inicio";
            buttonVolverInicio1.UseVisualStyleBackColor = false;
            buttonVolverInicio1.Click += buttonVolverInicio1_Click;
            // 
            // FormSolicitudAdopcion
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.MidnightBlue;
            ClientSize = new Size(734, 661);
            Controls.Add(buttonVolverInicio1);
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
        private RichTextBox richtxtSolicitud;
        private Button buttonVolverInicio1;
    }
}