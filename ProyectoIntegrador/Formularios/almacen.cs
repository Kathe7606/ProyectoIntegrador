using System;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.Text;

namespace ProyectoIntegrador.Formularios
{
    public class almacen : Form
    {
        private Label lbl1Kg;
        private Label lblDias;

        public almacen()
        {
            CrearVentana();
        }

        private void CrearVentana()
        {
            //ventana
            this.Text = "Almacen";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.ClientSize = new Size(800, 450);
            this.BackColor = Color.FromArgb(7, 38, 88);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            //barra
            Panel barra = new Panel();
            barra.BackColor = Color.FromArgb(5, 30, 70);
            barra.Location = new Point(0, 0);
            barra.Size = new Size(800, 50);
            this.Controls.Add(barra);

            //login
            Button btnInicio = new Button();
            btnInicio.Text = "⌂";
            btnInicio.Font = new Font("Segoe UI", 20);
            btnInicio.ForeColor = Color.White;
            btnInicio.BackColor = Color.Transparent;
            btnInicio.FlatStyle = FlatStyle.Flat;
            btnInicio.FlatAppearance.BorderSize = 0;
            btnInicio.Location = new Point(735, 4);
            btnInicio.Size = new Size(45, 40);
            barra.Controls.Add(btnInicio);
            btnInicio.Click += (sender, e) =>
            {
                FrmMenuPrincipal menuPrincipal = new FrmMenuPrincipal();
                menuPrincipal.Show();
                this.Close();
            };

            //titu
            Label titu = new Label();
            titu.Text = "Almacen";
            titu.ForeColor = Color.White;
            titu.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            titu.TextAlign = ContentAlignment.MiddleCenter;
            titu.Location = new Point(250, 55);
            titu.Size = new Size(300, 45);
            this.Controls.Add(titu);

            //cantidad de croquetas
            Label cant = new Label();
            cant.Text = "Cantidad de\ncroquetas";
            cant.ForeColor = Color.White;
            cant.Font = new Font("Segoe UI", 13);
            cant.TextAlign = ContentAlignment.MiddleCenter;
            cant.Location = new Point(45, 120);
            cant.Size = new Size(160, 65);
            this.Controls.Add(cant);

            //circu izquierda
            Panel izquierda = CrearCirculo(55, 190, 140, 140);
            this.Controls.Add(izquierda);

            //cantidad
            lbl1Kg = new Label();
            lbl1Kg.Text = "82 Kg";
            lbl1Kg.ForeColor = Color.White;
            lbl1Kg.Font = new Font("Segoe UI", 27);
            lbl1Kg.TextAlign = ContentAlignment.MiddleCenter;
            lbl1Kg.BackColor = Color.Transparent;
            lbl1Kg.Location = new Point(55, 230);
            lbl1Kg.Size = new Size(140, 60);
            this.Controls.Add(lbl1Kg);

            //circu central
            Panel centro = CrearCirculo(330, 110, 140, 140);
            this.Controls.Add(centro);

            //icono central
            Label icono = new Label();
            icono.Text = "📝";
            icono.Font = new Font("Segoe UI Emoji", 55);
            icono.ForeColor = Color.White;
            icono.TextAlign = ContentAlignment.MiddleCenter;
            icono.BackColor = Color.Transparent;
            icono.Location = new Point(340, 115);
            icono.Size = new Size(120, 120);
            this.Controls.Add(icono);

            //forma de agregar
            Label agregar = new Label();
            agregar.Text = "Agregar cantidad\nde croquetas";
            agregar.Font = new Font("Segoe UI", 13);
            agregar.ForeColor = Color.White;
            agregar.TextAlign = ContentAlignment.MiddleCenter;
            agregar.Location = new Point(310, 255);
            agregar.Size = new Size(180, 50);
            this.Controls.Add(agregar);

            //proyecccion
            Label durac = new Label();
            durac.Text = "Duración\nde croquetas";
            durac.Font = new Font("Segoe UI", 13);
            durac.ForeColor = Color.White;
            durac.TextAlign = ContentAlignment.MiddleCenter;
            durac.Location = new Point(580, 120);
            durac.Size = new Size(180, 65);
            this.Controls.Add(durac);

            //circu derecho
            Panel derecha = CrearCirculo(600, 190, 140, 140);
            this.Controls.Add(derecha);

            //dias
            lblDias = new Label();
            lblDias.Text = "16 días";
            lblDias.ForeColor = Color.White;
            lblDias.Font = new Font("Segoe UI", 27);
            lblDias.TextAlign = ContentAlignment.MiddleCenter;
            lblDias.BackColor = Color.Transparent;
            lblDias.Location = new Point(600, 230);
            lblDias.Size = new Size(140, 60);
            this.Controls.Add(lblDias);

            //Posicion de iconos
            lbl1Kg.BringToFront();
            lblDias.BringToFront();
            icono.BringToFront();
            agregar.BringToFront();
            cant.BringToFront();
            durac.BringToFront();
            titu.BringToFront();
        }
        //circulos
        private Panel CrearCirculo(
            int x,
            int y,
            int ancho,
            int alto)
        {
            Panel panel = new Panel();

            panel.Location = new Point(x, y);
            panel.Size = new Size(ancho, alto);
            panel.BackColor = Color.Transparent;

            panel.Paint += (sender, e) =>
            {
                e.Graphics.SmoothingMode =
                    SmoothingMode.AntiAlias;

                using (Pen lapiz = new Pen(Color.White, 2))
                {
                    e.Graphics.DrawEllipse(
                        lapiz,
                        1,
                        1,
                        ancho - 3,
                        alto - 3);
                }
            };

            return panel;
        }
    }
}
