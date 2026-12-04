
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using ProyectoIntegrador.Servicios;

namespace ProyectoIntegrador.Formularios
{
    public class almacen : Form
    {
        private Circulo circuloStock;
        private Circulo circuloDias;
        private NumericUpDown nudGatos;

        private decimal stock = 0;
        private int numeroGatos = 0;
        private decimal consumoGato = 0.25m;

        public almacen()
        {
            CrearVentana();
            CargarGatos();
            CargarStock();
        }

        private void CargarGatos()
        {
            try
            {
                using (SqlConnection con = Conexion.ObtenerConexion())
                {
                    con.Open();

                    string sql = "SELECT COUNT(*) FROM GATOS";

                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        numeroGatos = Convert.ToInt32(
                            cmd.ExecuteScalar());
                    }
                }

                nudGatos.Value = numeroGatos;
                CalcularPrediccion();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al cargar gatos: " + ex.Message);
            }
        }

        private void CargarStock()
        {
            try
            {
                using (SqlConnection con = Conexion.ObtenerConexion())
                {
                    con.Open();

                    string sql =
                        "SELECT cantidad_kg FROM ALMACEN " +
                        "WHERE id_almacen = 1";

                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        object resultado = cmd.ExecuteScalar();

                        if (resultado == null ||
                            resultado == DBNull.Value)
                        {
                            MessageBox.Show(
                                "No existe el registro del almacén.");
                            return;
                        }

                        stock = Convert.ToDecimal(resultado);
                    }
                }

                CalcularPrediccion();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al cargar almacén: " + ex.Message);
            }
        }


        private void CalcularPrediccion()
        {
            decimal consumoDiario = numeroGatos * consumoGato;
            decimal diasRestantes = 0;

            if (consumoDiario > 0)
            {
                diasRestantes = stock / consumoDiario;
            }

            circuloStock.Valor =
                stock.ToString("0.##") + " Kg";

            circuloDias.Valor =
                diasRestantes.ToString("0.0") + " días";
        }


        private void AgregarCroquetas()
        {
            Form ventana = new Form();

            ventana.Text = "Administrar croquetas";
            ventana.StartPosition = FormStartPosition.CenterParent;
            ventana.ClientSize = new Size(350, 180);
            ventana.FormBorderStyle = FormBorderStyle.FixedDialog;
            ventana.MaximizeBox = false;
            ventana.MinimizeBox = false;

            Label texto = new Label();
            texto.Text = "Cantidad de croquetas (Kg):";
            texto.Location = new Point(30, 20);
            texto.Size = new Size(290, 30);
            ventana.Controls.Add(texto);

            NumericUpDown cantidad = new NumericUpDown();
            cantidad.DecimalPlaces = 2;
            cantidad.Increment = 0.25m;
            cantidad.Minimum = 0.01m;
            cantidad.Maximum = 10000;
            cantidad.Value = 1;
            cantidad.Location = new Point(30, 60);
            cantidad.Size = new Size(290, 25);
            ventana.Controls.Add(cantidad);

            Button guardar = new Button();
            guardar.Text = "Guardar";
            guardar.Location = new Point(55, 110);
            guardar.Size = new Size(110, 35);
            ventana.Controls.Add(guardar);

            Button quitar = new Button();
            quitar.Text = "Quitar";
            quitar.Location = new Point(185, 110);
            quitar.Size = new Size(110, 35);
            ventana.Controls.Add(quitar);

            guardar.Click += (sender, e) =>
            {
                try
                {
                    using (SqlConnection con = Conexion.ObtenerConexion())
                    {
                        con.Open();

                        string sql =
                            "UPDATE ALMACEN " +
                            "SET cantidad_kg = cantidad_kg + @cantidad " +
                            "WHERE id_almacen = 1";

                        using (SqlCommand cmd = new SqlCommand(sql, con))
                        {
                            SqlParameter parametro = cmd.Parameters.Add(
                                "@cantidad",
                                System.Data.SqlDbType.Decimal);

                            parametro.Precision = 12;
                            parametro.Scale = 2;
                            parametro.Value = cantidad.Value;

                            int filas = cmd.ExecuteNonQuery();

                            if (filas == 0)
                            {
                                MessageBox.Show("No se encontró el almacén.");
                                return;
                            }
                        }
                    }

                    CargarStock();
                    MessageBox.Show("Croquetas agregadas correctamente.");
                    ventana.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al guardar: " + ex.Message);
                }
            };

            quitar.Click += (sender, e) =>
            {
                try
                {
                    using (SqlConnection con = Conexion.ObtenerConexion())
                    {
                        con.Open();

                        string sql =
                            "UPDATE ALMACEN " +
                            "SET cantidad_kg = cantidad_kg - @cantidad " +
                            "WHERE id_almacen = 1 " +
                            "AND cantidad_kg >= @cantidad";

                        using (SqlCommand cmd = new SqlCommand(sql, con))
                        {
                            SqlParameter parametro = cmd.Parameters.Add(
                                "@cantidad",
                                System.Data.SqlDbType.Decimal);

                            parametro.Precision = 12;
                            parametro.Scale = 2;
                            parametro.Value = cantidad.Value;

                            int filas = cmd.ExecuteNonQuery();

                            if (filas == 0)
                            {
                                MessageBox.Show(
                                    "No hay suficientes croquetas o no existe el almacén.");
                                return;
                            }
                        }
                    }

                    CargarStock();
                    MessageBox.Show("Croquetas retiradas correctamente.");
                    ventana.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al quitar: " + ex.Message);
                }
            };

            ventana.ShowDialog(this);
        }


        private void CrearVentana()
        {
            this.Text = "Almacen";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.ClientSize = new Size(800, 450);
            this.BackColor = Color.FromArgb(7, 38, 88);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            Panel barra = new Panel();
            barra.BackColor = Color.FromArgb(5, 30, 70);
            barra.Location = new Point(0, 0);
            barra.Size = new Size(800, 50);
            this.Controls.Add(barra);

            Button btnInicio = new Button();
            btnInicio.Text = "⌂";
            btnInicio.Font = new Font("Segoe UI", 20);
            btnInicio.ForeColor = Color.White;
            btnInicio.BackColor = Color.FromArgb(5, 30, 70);
            btnInicio.FlatStyle = FlatStyle.Flat;
            btnInicio.FlatAppearance.BorderSize = 0;
            btnInicio.Location = new Point(735, 4);
            btnInicio.Size = new Size(45, 40);
            barra.Controls.Add(btnInicio);

            btnInicio.Click += (sender, e) =>
            {
                FrmMenuPrincipal menu =
                    Application.OpenForms["FrmMenuPrincipal"]
                    as FrmMenuPrincipal;

                if (menu != null)
                {
                    menu.Show();
                }
                else
                {
                    menu = new FrmMenuPrincipal();
                    menu.Show();
                }

                this.Close();
            };

            Label titulo = new Label();
            titulo.Text = "Almacen";
            titulo.ForeColor = Color.White;
            titulo.Font = new Font(
                "Segoe UI", 20, FontStyle.Bold);
            titulo.TextAlign = ContentAlignment.MiddleCenter;
            titulo.Location = new Point(250, 55);
            titulo.Size = new Size(300, 45);
            this.Controls.Add(titulo);

            Label cant = new Label();
            cant.Text = "Cantidad de\ncroquetas";
            cant.ForeColor = Color.White;
            cant.Font = new Font("Segoe UI", 13);
            cant.TextAlign = ContentAlignment.MiddleCenter;
            cant.Location = new Point(45, 120);
            cant.Size = new Size(160, 65);
            this.Controls.Add(cant);

            circuloStock = new Circulo();
            circuloStock.Location = new Point(55, 190);
            circuloStock.Size = new Size(140, 140);
            circuloStock.Valor = "0 Kg";
            this.Controls.Add(circuloStock);

            Circulo circuloCentral = new Circulo();
            circuloCentral.Location = new Point(330, 110);
            circuloCentral.Size = new Size(140, 140);
            circuloCentral.Valor = "";
            this.Controls.Add(circuloCentral);

            Button btnAgregarCroquetas = new Button();
            btnAgregarCroquetas.Text = "📝";
            btnAgregarCroquetas.Font = new Font(
                "Segoe UI Emoji", 48);
            btnAgregarCroquetas.ForeColor = Color.White;
            btnAgregarCroquetas.BackColor =
                Color.FromArgb(7, 38, 88);
            btnAgregarCroquetas.FlatStyle = FlatStyle.Flat;
            btnAgregarCroquetas.FlatAppearance.BorderSize = 0;
            btnAgregarCroquetas.Location = new Point(345, 125);
            btnAgregarCroquetas.Size = new Size(110, 110);
            btnAgregarCroquetas.Cursor = Cursors.Hand;
            this.Controls.Add(btnAgregarCroquetas);

            btnAgregarCroquetas.Click += (sender, e) =>
            {
                AgregarCroquetas();
            };

            Label agregar = new Label();
            agregar.Text = "Agregar cantidad\nde croquetas";
            agregar.Font = new Font("Segoe UI", 13);
            agregar.ForeColor = Color.White;
            agregar.TextAlign = ContentAlignment.MiddleCenter;
            agregar.Location = new Point(310, 255);
            agregar.Size = new Size(180, 55);
            this.Controls.Add(agregar);

            Label durac = new Label();
            durac.Text = "Duración\nde croquetas";
            durac.Font = new Font("Segoe UI", 13);
            durac.ForeColor = Color.White;
            durac.TextAlign = ContentAlignment.MiddleCenter;
            durac.Location = new Point(580, 120);
            durac.Size = new Size(180, 65);
            this.Controls.Add(durac);

            circuloDias = new Circulo();
            circuloDias.Location = new Point(600, 190);
            circuloDias.Size = new Size(140, 140);
            circuloDias.Valor = "0 días";
            this.Controls.Add(circuloDias);

            Label lblGatos = new Label();
            lblGatos.Text = "Número de gatos:";
            lblGatos.ForeColor = Color.White;
            lblGatos.Font = new Font("Segoe UI", 11);
            lblGatos.Location = new Point(255, 375);
            lblGatos.Size = new Size(150, 30);
            this.Controls.Add(lblGatos);

            nudGatos = new NumericUpDown();
            nudGatos.Minimum = 0;
            nudGatos.Maximum = 100000;
            nudGatos.Location = new Point(420, 375);
            nudGatos.Size = new Size(100, 25);
            this.Controls.Add(nudGatos);

            nudGatos.ValueChanged += (sender, e) =>
            {
                numeroGatos = (int)nudGatos.Value;
                CalcularPrediccion();
            };

            btnAgregarCroquetas.BringToFront();
        }

        private class Circulo : Control
        {
            private string valor = "";

            [System.ComponentModel.DesignerSerializationVisibility(
    System.ComponentModel.DesignerSerializationVisibility.Hidden)]
            public string Valor
            {
                get { return valor; }
                set
                {
                    valor = value;
                    Invalidate();
                }
            }

            public Circulo()
            {
                SetStyle(
                    ControlStyles.UserPaint |
                    ControlStyles.AllPaintingInWmPaint |
                    ControlStyles.OptimizedDoubleBuffer,
                    true);
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                base.OnPaint(e);

                e.Graphics.SmoothingMode =
                    SmoothingMode.AntiAlias;

                using (Pen lapiz = new Pen(Color.White, 2))
                {
                    e.Graphics.DrawEllipse(
                        lapiz,
                        1,
                        1,
                        Width - 3,
                        Height - 3);
                }

                using (Font fuente = new Font(
                    "Segoe UI", 22))
                {
                    using (Brush pincel =
                        new SolidBrush(Color.White))
                    {
                        StringFormat formato = new StringFormat();
                        formato.Alignment =
                            StringAlignment.Center;
                        formato.LineAlignment =
                            StringAlignment.Center;

                        e.Graphics.DrawString(
                            Valor,
                            fuente,
                            pincel,
                            ClientRectangle,
                            formato);
                    }
                }
            }
        }
    }
}
