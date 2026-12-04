using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ProyectoIntegrador.Formularios
{
    public partial class FormSolicitudAdopcion : Form
    {
        public FormSolicitudAdopcion()
        {
            InitializeComponent();
        }

        private void FormSolicitudAdopcion_Load(object sender, EventArgs e)
        {

        }

        private void buttonVolverInicio1_Click(object sender, EventArgs e)
        {

        }

        private void lblTitulo_Click(object sender, EventArgs e)
        {

        }

        private void btnEnviar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSolicitud.Text))
            {
                MessageBox.Show(
                    "Por favor, escribe tu solicitud antes de enviarla.",
                    "Solicitud vacía",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            MessageBox.Show(
                "¡Tu solicitud de adopción ha sido enviada con éxito!",
                "Solicitud enviada",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            txtSolicitud.Clear();
            this.Close();
        }
    }
    }

