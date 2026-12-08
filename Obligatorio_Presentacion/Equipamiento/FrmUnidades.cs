using Obligatorio_Entidades;
using Obligatorio_Negocio;

namespace Obligatorio_Presentacion
{
    // Unidades de equipos individualizados: alta, modificación, búsqueda, valores de sus
    // características y cambio de estado (CU07 y CU09)
    public partial class FrmUnidades : Form
    {
        private IEquipamientoServicio _equipamientoServicio = new EquipamientoServicio();
        private ITipoEquipamientoServicio _tipoServicio = new TipoEquipamientoServicio();
        private IDepositoServicio _depositoServicio = new DepositoServicio();
        private Unidad _unidadEnEdicion; // null = nueva
        private List<TipoEquipamiento> _tipos = new List<TipoEquipamiento>();

        public FrmUnidades()
        {
            InitializeComponent();
            CargarCombos();
            CargarUnidades();
            LimpiarFormulario();
        }

        private void CargarCombos()
        {
            try
            {
                // Solo los tipos individualizables tienen unidades
                _tipos = _tipoServicio.ObtenerTodos().Where(t => t.Individualizable).ToList();
                List<Deposito> depositos = _depositoServicio.ObtenerTodos();

                List<Opcion> filtroTipos = new List<Opcion> { new Opcion("(Todos)", null) };
                filtroTipos.AddRange(_tipos.Select(t => new Opcion(t.Nombre, t.Id)));
                cboFiltroTipo.DataSource = filtroTipos;

                List<Opcion> filtroDepositos = new List<Opcion> { new Opcion("(Todos)", null) };
                filtroDepositos.AddRange(depositos.Select(d => new Opcion(d.Nombre, d.Id)));
                cboFiltroDeposito.DataSource = filtroDepositos;

                cboFiltroEstado.DataSource = TextoHelper.OpcionesEstadoUnidad(true);

                cboTipo.DisplayMember = "Nombre";
                cboTipo.ValueMember = "Id";
                cboTipo.DataSource = new List<TipoEquipamiento>(_tipos);

                cboDeposito.DisplayMember = "Nombre";
                cboDeposito.ValueMember = "Id";
                cboDeposito.DataSource = depositos;

                // A mano solo se puede pasar a Disponible o Fuera de servicio
                cboNuevoEstado.DataSource = new List<Opcion>
                {
                    new Opcion(TextoHelper.Estado(EstadoUnidad.Disponible), EstadoUnidad.Disponible),
                    new Opcion(TextoHelper.Estado(EstadoUnidad.FueraDeServicio), EstadoUnidad.FueraDeServicio)
                };
            }
            catch (Exception ex)
            {
                MensajeHelper.MostrarError(ex);
            }
        }

        private void CargarUnidades()
        {
            try
            {
                int? tipoId = (int?)((Opcion)cboFiltroTipo.SelectedItem)?.Valor;
                int? depositoId = (int?)((Opcion)cboFiltroDeposito.SelectedItem)?.Valor;
                EstadoUnidad? estado = (EstadoUnidad?)((Opcion)cboFiltroEstado.SelectedItem)?.Valor;

                dgvUnidades.DataSource = _equipamientoServicio.BuscarUnidades(tipoId, depositoId, estado)
                    .Select(u => new
                    {
                        u.Id,
                        Codigo = u.CodigoSerie,
                        Tipo = u.Tipo.Nombre,
                        u.Marca,
                        u.Modelo,
                        Deposito = u.Deposito.Nombre,
                        Estado = TextoHelper.Estado(u.Estado)
                    }).ToList();
                GrillaHelper.CambiarTitulo(dgvUnidades, "Codigo", "Código de serie");
                GrillaHelper.CambiarTitulo(dgvUnidades, "Deposito", "Depósito");
            }
            catch (Exception ex)
            {
                MensajeHelper.MostrarError(ex);
            }
        }

        private void LimpiarFormulario()
        {
            _unidadEnEdicion = null;
            txtCodigoSerie.Text = string.Empty;
            txtMarca.Text = string.Empty;
            txtModelo.Text = string.Empty;
            grpUnidad.Text = "Nueva unidad";
            CargarGrillaValores(null);
        }

        // Muestra una fila por cada característica del tipo elegido, con el valor de la unidad si lo tiene
        private void CargarGrillaValores(Unidad unidad)
        {
            dgvValores.Rows.Clear();
            TipoEquipamiento tipo = cboTipo.SelectedItem as TipoEquipamiento;
            if (tipo == null)
                return;

            foreach (Caracteristica caracteristica in tipo.Caracteristicas)
            {
                string valor = unidad?.Valores.FirstOrDefault(v => v.Caracteristica.Id == caracteristica.Id)?.Valor;
                int fila = dgvValores.Rows.Add(caracteristica.ToString(), valor);
                dgvValores.Rows[fila].Tag = caracteristica;
            }
        }

        private void CboTipo_SelectedIndexChanged(object sender, EventArgs e)
        {
            CargarGrillaValores(_unidadEnEdicion);
        }

        private void BtnFiltrar_Click(object sender, EventArgs e)
        {
            CargarUnidades();
        }

        private void DgvUnidades_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int? id = GrillaHelper.ObtenerIdSeleccionado(dgvUnidades);
            if (e.RowIndex < 0 || id == null)
                return;

            try
            {
                _unidadEnEdicion = _equipamientoServicio.ObtenerUnidad(id.Value);
                txtCodigoSerie.Text = _unidadEnEdicion.CodigoSerie;
                txtMarca.Text = _unidadEnEdicion.Marca;
                txtModelo.Text = _unidadEnEdicion.Modelo;
                cboTipo.SelectedValue = _unidadEnEdicion.Tipo.Id;
                cboDeposito.SelectedValue = _unidadEnEdicion.Deposito.Id;
                CargarGrillaValores(_unidadEnEdicion);
                grpUnidad.Text = "Modificar unidad " + _unidadEnEdicion.CodigoSerie;
            }
            catch (Exception ex)
            {
                MensajeHelper.MostrarError(ex);
            }
        }

        private void BtnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                dgvValores.EndEdit();
                Unidad unidad = new Unidad
                {
                    CodigoSerie = txtCodigoSerie.Text.Trim(),
                    Marca = txtMarca.Text.Trim(),
                    Modelo = txtModelo.Text.Trim(),
                    Tipo = cboTipo.SelectedItem as TipoEquipamiento,
                    Deposito = cboDeposito.SelectedItem as Deposito
                };
                foreach (DataGridViewRow fila in dgvValores.Rows)
                {
                    unidad.Valores.Add(new ValorCaracteristica
                    {
                        Caracteristica = (Caracteristica)fila.Tag,
                        Valor = Convert.ToString(fila.Cells[colValor.Index].Value)
                    });
                }

                if (_unidadEnEdicion == null)
                {
                    _equipamientoServicio.RegistrarUnidad(unidad);
                }
                else
                {
                    unidad.Id = _unidadEnEdicion.Id;
                    _equipamientoServicio.ModificarUnidad(unidad);
                }

                MensajeHelper.MostrarInfo("La unidad fue guardada correctamente.");
                CargarUnidades();
                LimpiarFormulario();
            }
            catch (Exception ex)
            {
                MensajeHelper.MostrarError(ex);
            }
        }

        private void BtnCambiarEstado_Click(object sender, EventArgs e)
        {
            int? id = GrillaHelper.ObtenerIdSeleccionado(dgvUnidades);
            if (id == null)
            {
                MensajeHelper.MostrarInfo("Seleccione una unidad de la lista.");
                return;
            }

            try
            {
                EstadoUnidad nuevoEstado = (EstadoUnidad)((Opcion)cboNuevoEstado.SelectedItem).Valor;
                _equipamientoServicio.CambiarEstado(id.Value, nuevoEstado);
                MensajeHelper.MostrarInfo($"La unidad pasó a {TextoHelper.Estado(nuevoEstado)}.");
                CargarUnidades();
            }
            catch (Exception ex)
            {
                MensajeHelper.MostrarError(ex);
            }
        }
    }
}
