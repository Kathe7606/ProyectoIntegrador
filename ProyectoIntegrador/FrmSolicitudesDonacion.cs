using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using ProyectoIntegrador.Servicios;

namespace ProyectoIntegrador
{
    public partial class FrmSolicitudes : Form
    {
        public FrmSolicitudes()
        {
            InitializeComponent();

            btnAprobarSolicitud.Click += (sender, e) =>
    CambiarEstadoSolicitud("Aprobada");

            btnRechazarSolicitud.Click += (sender, e) =>
                CambiarEstadoSolicitud("Rechazada");

            txtBuscarSolicitud.KeyDown += (sender, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                }
            };

            txtBuscarSolicitud.TextChanged += (sender, e) =>
    FiltrarSolicitudes();

            cmbFiltroEstado.SelectedIndexChanged += (sender, e) =>
                FiltrarSolicitudes();

            btnActualizarHistorial.Click += (sender, e) =>
    CargarSolicitudes();

            btnHistorial.Click += (sender, e) => MostrarHistorial();

            btnVolverHistorial.Click += (sender, e) =>
                MostrarNuevaSolicitud(false);

            btnGuardarSolicitud.Click += (sender, e) => GuardarSolicitud();

            cmbTipoSolicitud.Items.Clear();

            cmbTipoSolicitud.Items.Add("Adopción");
            cmbTipoSolicitud.Items.Add("Donación");
            cmbTipoSolicitud.Items.Add("Voluntariado");

            cmbTipoSolicitud.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTipoSolicitud.SelectedIndex = -1;

            btnLimpiarSolicitud.Click += (sender, e) =>
            {
                LimpiarSolicitud();
            };

            CentrarMenu();

            this.Resize += (sender, e) => CentrarMenu();

            btnSolicitudesNuevas.Click += (sender, e) =>
                MostrarNuevaSolicitud(true);

            btnVolverMenu.Click += (sender, e) =>
                MostrarNuevaSolicitud(false);

            MostrarNuevaSolicitud(false);
        }


        private void btnSolicitudesNuevas_Click(object sender, EventArgs e)
        {

        }

        private void btnHistorial_Click(object sender, EventArgs e)
        {

        }

        private void btnAprobarSolicitud_Click(object sender, EventArgs e)
        {

        }

        private void cmbFiltroEstado_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        private void CentrarMenu()
        {
            int anchoTarjeta = 220;
            int altoTarjeta = 230;
            int separacion = 30;
            int margen = 30;
            int margenSuperior = 110;

            pnlTarjetaInicio.Location = new Point(20, 20);

            bool dosColumnas =
                ClientSize.Width >= (anchoTarjeta * 2) +
                separacion + (margen * 2);

            int anchoTotal = dosColumnas
                ? (anchoTarjeta * 2) + separacion
                : anchoTarjeta;

            int altoTotal = dosColumnas
                ? (altoTarjeta * 2) + separacion
                : (altoTarjeta * 4) + (separacion * 3);

            int x = Math.Max(
                margen,
                (ClientSize.Width - anchoTotal) / 2
            );

            int y = Math.Max(
                margenSuperior,
                margenSuperior +
                (ClientSize.Height - margenSuperior - altoTotal) / 2
            );

            if (dosColumnas)
            {
                pnlContenido.Location = new Point(x, y);

                pnelSuperior.Location =
                    new Point(x + anchoTarjeta + separacion, y);

                pnelMenu.Location =
                    new Point(x, y + altoTarjeta + separacion);

                pnlTarjetaDonantes.Location =
                    new Point(
                        x + anchoTarjeta + separacion,
                        y + altoTarjeta + separacion
                    );
            }
            else
            {
                pnlContenido.Location = new Point(x, y);

                pnelSuperior.Location =
                    new Point(x, y + altoTarjeta + separacion);

                pnelMenu.Location =
                    new Point(x, y + (altoTarjeta + separacion) * 2);

                pnlTarjetaDonantes.Location =
                    new Point(x, y + (altoTarjeta + separacion) * 3);
            }
        }

        private void MostrarNuevaSolicitud(bool mostrar)
        {
            pnlContenido.Visible = !mostrar;
            pnelSuperior.Visible = !mostrar;
            pnelMenu.Visible = !mostrar;
            pnlTarjetaDonantes.Visible = !mostrar;
            pnlTarjetaInicio.Visible = !mostrar;

            pnlNuevaSolicitud.Visible = mostrar;
            pnlHistorialSolicitudes.Visible = false;

            if (mostrar)
            {
                pnlNuevaSolicitud.BringToFront();
            }
        }

        private void MostrarHistorial()
        {
            pnlContenido.Visible = false;
            pnelSuperior.Visible = false;
            pnelMenu.Visible = false;
            pnlTarjetaDonantes.Visible = false;
            pnlTarjetaInicio.Visible = false;
            pnlNuevaSolicitud.Visible = false;

            pnlHistorialSolicitudes.Visible = true;
            pnlHistorialSolicitudes.BringToFront();

            CargarSolicitudes();
        }

        private void btnInicio_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnGestionDonaciones_Click(object sender, EventArgs e)
        {
            pnlNuevaSolicitud.Visible = false;
            pnlHistorialSolicitudes.Visible = false;

            pnlGestionDonaciones.Visible = true;
            pnlGestionDonaciones.BringToFront();

            CargarDonantes();
            CargarDonaciones();
        }

        private void btnVolverDonaciones_Click(object sender, EventArgs e)
        {
            pnlGestionDonaciones.Visible = false;
            pnlNuevaSolicitud.Visible = false;
            pnlHistorialSolicitudes.Visible = false;
        }

        private void btnListaDonantes_Click(object sender, EventArgs e)
        {
            pnlNuevaSolicitud.Visible = false;
            pnlHistorialSolicitudes.Visible = false;
            pnlGestionDonaciones.Visible = false;

            pnlListaDonantes.Visible = true;
            pnlListaDonantes.BringToFront();

            CargarListaDonantes();
        }

        private void btnVolverDonantes_Click(object sender, EventArgs e)
        {
            pnlListaDonantes.Visible = false;
        }

        private void picSolicitudesNuevas_Click(object sender, EventArgs e)
        {
            MostrarNuevaSolicitud(true);
        }

        private void GuardarSolicitud()
        {
            if (cmbTipoSolicitud.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione un tipo de solicitud.");
                cmbTipoSolicitud.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtNombreSolicitante.Text))
            {
                MessageBox.Show("Ingrese el nombre del solicitante.");
                txtNombreSolicitante.Focus();
                return;
            }

            if (txtNombreSolicitante.Text.Trim().Length > 100 ||
                txtTelefonoSolicitante.Text.Trim().Length > 20 ||
                txtCorreoSolicitante.Text.Trim().Length > 100 ||
                txtDescripcionSolicitud.Text.Trim().Length > 250)
            {
                MessageBox.Show("Uno de los campos supera la longitud permitida.");
                return;
            }

            try
            {
                using (SqlConnection conexion = Conexion.ObtenerConexion())
                {
                    string consulta = @"
                INSERT INTO SOLICITUD
                (
                    tipo_solicitud,
                    fecha_solicitud,
                    nombre_solicitante,
                    telefono,
                    correo,
                    descripcion
                )
                VALUES
                (
                    @tipo,
                    @fecha,
                    @nombre,
                    @telefono,
                    @correo,
                    @descripcion
                );";

                    using (SqlCommand comando = new SqlCommand(consulta, conexion))
                    {
                        comando.Parameters.Add("@tipo", SqlDbType.VarChar, 50)
                            .Value = cmbTipoSolicitud.Text;

                        comando.Parameters.Add("@fecha", SqlDbType.DateTime)
                            .Value = dtpFechaSolicitud.Value;

                        comando.Parameters.Add("@nombre", SqlDbType.VarChar, 100)
                            .Value = txtNombreSolicitante.Text.Trim();

                        comando.Parameters.Add("@telefono", SqlDbType.VarChar, 20)
                            .Value = string.IsNullOrWhiteSpace(txtTelefonoSolicitante.Text)
                                ? DBNull.Value
                                : txtTelefonoSolicitante.Text.Trim();

                        comando.Parameters.Add("@correo", SqlDbType.VarChar, 100)
                            .Value = string.IsNullOrWhiteSpace(txtCorreoSolicitante.Text)
                                ? DBNull.Value
                                : txtCorreoSolicitante.Text.Trim();

                        comando.Parameters.Add("@descripcion", SqlDbType.VarChar, 250)
                            .Value = string.IsNullOrWhiteSpace(txtDescripcionSolicitud.Text)
                                ? DBNull.Value
                                : txtDescripcionSolicitud.Text.Trim();

                        conexion.Open();
                        int filas = comando.ExecuteNonQuery();

                        if (filas > 0)
                        {
                            MessageBox.Show(
                                "Solicitud registrada correctamente.",
                                "Mishin Cine Café",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information
                            );

                            LimpiarSolicitud();
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show(
                    "Error al guardar la solicitud:\n" + ex.Message,
                    "Error de SQL Server",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void LimpiarSolicitud()
        {
            txtNombreSolicitante.Clear();
            txtTelefonoSolicitante.Clear();
            txtCorreoSolicitante.Clear();
            txtDescripcionSolicitud.Clear();

            cmbTipoSolicitud.SelectedIndex = -1;
            dtpFechaSolicitud.Value = DateTime.Now;

            txtNombreSolicitante.Focus();
        }

        private void CargarSolicitudes()
        {
            try
            {
                using (SqlConnection conexion = Conexion.ObtenerConexion())
                {
                    string consulta = @"
                SELECT
                    id_solicitud,
                    nombre_solicitante,
                    tipo_solicitud,
                    fecha_solicitud,
                    estado
                FROM SOLICITUD
                ORDER BY id_solicitud DESC";

                    using (SqlDataAdapter adaptador = new SqlDataAdapter(
                        consulta, conexion))
                    {
                        DataTable tabla = new DataTable();
                        adaptador.Fill(tabla);

                        dgvHistorialSolicitudes.AutoGenerateColumns = true;
                        dgvHistorialSolicitudes.DataSource = null;
                        dgvHistorialSolicitudes.Columns.Clear();
                        dgvHistorialSolicitudes.DataSource = tabla;
                        ConfigurarTablaSolicitudes();
                        FiltrarSolicitudes();
                        dgvHistorialSolicitudes.Refresh();
                        dgvHistorialSolicitudes.Invalidate();
                        dgvHistorialSolicitudes.ClearSelection();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al cargar solicitudes:\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void ConfigurarTablaSolicitudes()
        {
            dgvHistorialSolicitudes.Columns["id_solicitud"].HeaderText = "ID";
            dgvHistorialSolicitudes.Columns["nombre_solicitante"].HeaderText = "Solicitante";
            dgvHistorialSolicitudes.Columns["tipo_solicitud"].HeaderText = "Tipo";
            dgvHistorialSolicitudes.Columns["fecha_solicitud"].HeaderText = "Fecha";
            dgvHistorialSolicitudes.Columns["estado"].HeaderText = "Estado";

            dgvHistorialSolicitudes.Columns["fecha_solicitud"]
                .DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";

            dgvHistorialSolicitudes.ClearSelection();

            dgvHistorialSolicitudes.BackgroundColor = Color.White;
            dgvHistorialSolicitudes.EnableHeadersVisualStyles = false;

            dgvHistorialSolicitudes.DefaultCellStyle.BackColor = Color.White;
            dgvHistorialSolicitudes.DefaultCellStyle.ForeColor = Color.Black;

            dgvHistorialSolicitudes.DefaultCellStyle.SelectionBackColor =
                Color.RoyalBlue;

            dgvHistorialSolicitudes.DefaultCellStyle.SelectionForeColor =
                Color.White;

            dgvHistorialSolicitudes.RowsDefaultCellStyle.BackColor =
                Color.White;

            dgvHistorialSolicitudes.RowsDefaultCellStyle.ForeColor =
                Color.Black;

            dgvHistorialSolicitudes.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(235, 240, 250);

            dgvHistorialSolicitudes.AlternatingRowsDefaultCellStyle.ForeColor =
                Color.Black;

            dgvHistorialSolicitudes.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(30, 45, 90);

            dgvHistorialSolicitudes.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

        }

        private void FiltrarSolicitudes()
        {
            if (dgvHistorialSolicitudes.DataSource is not DataTable tabla)
                return;

            string nombre = txtBuscarSolicitud.Text.Trim();
            string estado = cmbFiltroEstado.SelectedItem?.ToString() ?? "Todos";

            string nombreSeguro = nombre
                .Replace("'", "''")
                .Replace("[", "[[]")
                .Replace("%", "[%]")
                .Replace("*", "[*]");

            string filtro = $"nombre_solicitante LIKE '%{nombreSeguro}%'";

            if (estado != "Todos")
            {
                string estadoSeguro = estado.Replace("'", "''");
                filtro += $" AND estado = '{estadoSeguro}'";
            }

            tabla.DefaultView.RowFilter = filtro;

            dgvHistorialSolicitudes.ClearSelection();
        }

        private void CambiarEstadoSolicitud(string nuevoEstado)
        {
            if (dgvHistorialSolicitudes.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione una solicitud.");
                return;
            }

            DataGridViewRow fila = dgvHistorialSolicitudes.SelectedRows[0];

            int idSolicitud = Convert.ToInt32(
                fila.Cells["id_solicitud"].Value
            );

            string estadoActual = Convert.ToString(
                fila.Cells["estado"].Value
            ) ?? "";

            if (estadoActual != "Pendiente")
            {
                MessageBox.Show(
                    "Solo se pueden aprobar o rechazar solicitudes pendientes."
                );
                return;
            }

            string observacion = txtObservacionAdmin.Text.Trim();

            if (observacion.Length > 250)
            {
                MessageBox.Show(
                    "La observación no puede superar los 250 caracteres."
                );
                return;
            }

            DialogResult respuesta = MessageBox.Show(
                $"¿Desea marcar la solicitud #{idSolicitud} como {nuevoEstado}?",
                "Confirmar decisión",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (respuesta != DialogResult.Yes)
                return;

            try
            {
                using (SqlConnection conexion = Conexion.ObtenerConexion())
                {
                    string consulta = @"
                UPDATE SOLICITUD
                SET estado = @estado,
                    observacion_admin = @observacion,
                    fecha_respuesta = GETDATE()
                WHERE id_solicitud = @id
                  AND estado = 'Pendiente';";

                    using (SqlCommand comando = new SqlCommand(consulta, conexion))
                    {
                        comando.Parameters.Add("@estado", SqlDbType.VarChar, 20)
                            .Value = nuevoEstado;

                        comando.Parameters.Add("@observacion", SqlDbType.VarChar, 250)
                            .Value = string.IsNullOrWhiteSpace(observacion)
                                ? DBNull.Value
                                : observacion;

                        comando.Parameters.Add("@id", SqlDbType.Int)
                            .Value = idSolicitud;

                        conexion.Open();

                        int filasAfectadas = comando.ExecuteNonQuery();

                        if (filasAfectadas == 0)
                        {
                            MessageBox.Show(
                                "La solicitud ya fue procesada o no existe."
                            );
                            CargarSolicitudes();
                            return;
                        }
                    }
                }

                MessageBox.Show(
                    $"Solicitud {nuevoEstado.ToLower()} correctamente.",
                    "Mishin Cine Café",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                txtObservacionAdmin.Clear();
                CargarSolicitudes();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al actualizar la solicitud:\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void CargarDonantes()
        {
            try
            {
                using (SqlConnection conexion = Conexion.ObtenerConexion())
                {
                    conexion.Open();

                    string consulta = "SELECT id_donador, nombre FROM DONADOR ORDER BY nombre";

                    using (SqlDataAdapter adaptador = new SqlDataAdapter(consulta, conexion))
                    {
                        DataTable tabla = new DataTable();
                        adaptador.Fill(tabla);

                        cmbDonante.DataSource = tabla;
                        cmbDonante.DisplayMember = "nombre";
                        cmbDonante.ValueMember = "id_donador";
                        cmbDonante.SelectedIndex = -1;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al cargar los donantes: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnGuardarDonacion_Click(object sender, EventArgs e)
        {
            if (cmbDonante.SelectedIndex == -1 ||
                cmbDonante.SelectedValue == null ||
                cmbDonante.SelectedValue is DataRowView)
            {
                MessageBox.Show("Selecciona un donante.");
                return;
            }

            if (cmbTipoDonacion.SelectedIndex == -1)
            {
                MessageBox.Show("Selecciona el tipo de donación.");
                return;
            }

            string tipo = cmbTipoDonacion.Text.Trim();
            string descripcion = txtDescripcionDonacion.Text.Trim();
            decimal monto = nudMontoDonacion.Value;

            if (tipo != "Monetaria" && tipo != "Material")
            {
                MessageBox.Show("Selecciona un tipo de donación válido.");
                return;
            }

            if (tipo == "Monetaria" && monto <= 0)
            {
                MessageBox.Show("Ingresa un monto mayor a cero.");
                return;
            }

            if (tipo == "Material" && string.IsNullOrWhiteSpace(descripcion))
            {
                MessageBox.Show("Describe los materiales donados.");
                return;
            }

            if (descripcion.Length > 200)
            {
                MessageBox.Show("La descripción no puede superar los 200 caracteres.");
                return;
            }

            try
            {
                int idDonador = Convert.ToInt32(cmbDonante.SelectedValue);

                using (SqlConnection conexion = Conexion.ObtenerConexion())
                {
                    conexion.Open();

                    string consulta = @"
                INSERT INTO DONACION
                (fecha_hora, tipo_donacion, monto, descripcion, id_donador)
                VALUES
                (@fecha, @tipo, @monto, @descripcion, @idDonador)";

                    using (SqlCommand comando = new SqlCommand(consulta, conexion))
                    {
                        comando.Parameters.Add("@fecha", SqlDbType.DateTime).Value =
                            dtpFechaDonacion.Value;

                        comando.Parameters.Add("@tipo", SqlDbType.VarChar, 50).Value =
                            tipo;

                        SqlParameter parametroMonto =
                            comando.Parameters.Add("@monto", SqlDbType.Decimal);

                        parametroMonto.Precision = 10;
                        parametroMonto.Scale = 2;
                        parametroMonto.Value =
                            tipo == "Monetaria" ? monto : DBNull.Value;

                        comando.Parameters.Add("@descripcion", SqlDbType.VarChar, 200).Value =
                            string.IsNullOrWhiteSpace(descripcion)
                            ? DBNull.Value
                            : descripcion;

                        comando.Parameters.Add("@idDonador", SqlDbType.Int).Value =
                            idDonador;

                        comando.ExecuteNonQuery();
                    }
                }

                MessageBox.Show(
                    "Donación registrada correctamente.",
                    "Registro exitoso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                cmbDonante.SelectedIndex = -1;
                cmbTipoDonacion.SelectedIndex = -1;
                nudMontoDonacion.Value = 0;
                dtpFechaDonacion.Value = DateTime.Now;
                txtDescripcionDonacion.Clear();

                CargarDonaciones();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al guardar la donación: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnLimpiarDonacion_Click(object sender, EventArgs e)
        {
            cmbDonante.SelectedIndex = -1;
            cmbTipoDonacion.SelectedIndex = -1;
            nudMontoDonacion.Value = 0;
            dtpFechaDonacion.Value = DateTime.Now;
            txtDescripcionDonacion.Clear();
        }

        private void CargarDonaciones()
        {
            try
            {
                using (SqlConnection conexion = Conexion.ObtenerConexion())
                {
                    conexion.Open();

                    string consulta = @"
                SELECT
                    d.id_donacion AS ID,
                    don.nombre AS Donante,
                    d.tipo_donacion AS Tipo,
                    d.monto AS Monto,
                    d.fecha_hora AS Fecha,
                    d.descripcion AS Descripcion
                FROM DONACION d
                INNER JOIN DONADOR don
                    ON d.id_donador = don.id_donador
                ORDER BY d.fecha_hora DESC, d.id_donacion DESC";

                    using (SqlDataAdapter adaptador = new SqlDataAdapter(consulta, conexion))
                    {
                        DataTable tabla = new DataTable();
                        adaptador.Fill(tabla);

                        dgvDonaciones.DataSource = tabla;
                    }

                    dgvDonaciones.ReadOnly = true;
                    dgvDonaciones.AllowUserToAddRows = false;
                    dgvDonaciones.AllowUserToDeleteRows = false;
                    dgvDonaciones.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                    dgvDonaciones.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                    dgvDonaciones.DefaultCellStyle.BackColor = Color.White;
                    dgvDonaciones.DefaultCellStyle.ForeColor = Color.Black;
                    dgvDonaciones.DefaultCellStyle.SelectionBackColor = Color.RoyalBlue;
                    dgvDonaciones.DefaultCellStyle.SelectionForeColor = Color.White;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al cargar las donaciones: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnActualizarDonaciones_Click(object sender, EventArgs e)
        {
            CargarDonaciones();
        }

        private void nudMontoDonacion_Enter(object sender, EventArgs e)
        {
            nudMontoDonacion.Select(0, nudMontoDonacion.Text.Length);
        }

        private void btnGuardarDonante_Click(object sender, EventArgs e)
        {
            string nombre = txtNombreDonante.Text.Trim();
            string telefono = txtTelefonoDonante.Text.Trim();
            string correo = txtCorreoDonante.Text.Trim();

            if (string.IsNullOrWhiteSpace(nombre))
            {
                MessageBox.Show("Ingresa el nombre del donante.");
                txtNombreDonante.Focus();
                return;
            }

            if (nombre.Length > 100 || telefono.Length > 20 || correo.Length > 100)
            {
                MessageBox.Show("Uno de los campos supera la longitud permitida.");
                return;
            }

            if (!string.IsNullOrWhiteSpace(correo) &&
                !System.Net.Mail.MailAddress.TryCreate(correo, out _))
            {
                MessageBox.Show("Ingresa un correo electrónico válido.");
                return;
            }

            try
            {
                using (SqlConnection conexion = Conexion.ObtenerConexion())
                {
                    conexion.Open();

                    string consulta = @"
                INSERT INTO DONADOR (nombre, telefono, email)
                VALUES (@nombre, @telefono, @correo)";

                    using (SqlCommand comando = new SqlCommand(consulta, conexion))
                    {
                        comando.Parameters.Add("@nombre", SqlDbType.VarChar, 100).Value = nombre;
                        comando.Parameters.Add("@telefono", SqlDbType.VarChar, 20).Value =
                            string.IsNullOrWhiteSpace(telefono) ? DBNull.Value : telefono;
                        comando.Parameters.Add("@correo", SqlDbType.VarChar, 100).Value =
                            string.IsNullOrWhiteSpace(correo) ? DBNull.Value : correo;

                        comando.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Donante registrado correctamente.");

                txtNombreDonante.Clear();
                txtTelefonoDonante.Clear();
                txtCorreoDonante.Clear();

                CargarListaDonantes();
                CargarDonantes();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar el donante: " + ex.Message);
            }
        }

        private void btnLimpiarDonante_Click(object sender, EventArgs e)
        {
            txtNombreDonante.Clear();
            txtTelefonoDonante.Clear();
            txtCorreoDonante.Clear();
            txtNombreDonante.Focus();
        }

        private void CargarListaDonantes()
        {
            try
            {
                using (SqlConnection conexion = Conexion.ObtenerConexion())
                {
                    conexion.Open();

                    string consulta = @"
                SELECT
                    id_donador AS ID,
                    nombre AS Nombre,
                    telefono AS Telefono,
                    email AS Correo
                FROM DONADOR
                ORDER BY id_donador DESC";

                    using (SqlDataAdapter adaptador =
                        new SqlDataAdapter(consulta, conexion))
                    {
                        DataTable tabla = new DataTable();
                        adaptador.Fill(tabla);

                        dgvDonantes.DataSource = tabla;
                    }

                    dgvDonantes.ReadOnly = true;
                    dgvDonantes.AllowUserToAddRows = false;
                    dgvDonantes.AllowUserToDeleteRows = false;
                    dgvDonantes.SelectionMode =
                        DataGridViewSelectionMode.FullRowSelect;
                    dgvDonantes.AutoSizeColumnsMode =
                        DataGridViewAutoSizeColumnsMode.Fill;

                    dgvDonantes.DefaultCellStyle.BackColor = Color.White;
                    dgvDonantes.DefaultCellStyle.ForeColor = Color.Black;
                    dgvDonantes.DefaultCellStyle.SelectionBackColor = Color.RoyalBlue;
                    dgvDonantes.DefaultCellStyle.SelectionForeColor = Color.White;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al cargar los donantes: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnActualizarDonantes_Click(object sender, EventArgs e)
        {
            CargarListaDonantes();

        }

        private void ProbarConexion()
        {
            try
            {
                using (var conexion = Conexion.ObtenerConexion())
                {
                    conexion.Open();

                    MessageBox.Show(
                        "Conexión exitosa con SQL Server.",
                        "Mishin Cine Café",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudo conectar a SQL Server:\n" + ex.Message,
                    "Error de conexión",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void picHistorial_Click(object sender, EventArgs e)
        {

        }

        private void dtpFechaSolicitud_ValueChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void lblObservacionAdministrador_Click(object sender, EventArgs e)
        {

        }

        private void lblSolicitante_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
