using System;
using System.Windows.Forms;
using InventarioProductos.Models;
using InventarioProductos.Repositories;

namespace InventarioProductos
{
    public partial class Form1 : Form
    {
        // El formulario trabaja contra la interfaz, no contra Entity Framework.
        private readonly IProductoRepositorio _repo = new ProductoRepositorio();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Ejecutar(CargarProductos);
        }

        // ---------- CREATE ----------
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            Ejecutar(() =>
            {
                var nuevo = new Productos
                {
                    Producto = txtProducto.Text.Trim(),
                    Precio = nudPrecio.Value,
                    Stock = (int)nudStock.Value
                };

                _repo.Crear(nuevo);
                MessageBox.Show("Producto agregado con Id " + nuevo.Id + ".", "Agregar",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarProductos();
                LimpiarCampos();
            });
        }

        // ---------- READ (todos) ----------
        private void btnListar_Click(object sender, EventArgs e)
        {
            Ejecutar(CargarProductos);
        }

        // ---------- READ (por Id) ----------
        private void btnBuscar_Click(object sender, EventArgs e)
        {
            int id;
            if (!LeerId(out id)) return;

            Ejecutar(() =>
            {
                var p = _repo.BuscarPorId(id);
                if (p == null)
                {
                    MessageBox.Show("No existe un producto con Id " + id + ".", "Buscar",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                MostrarEnCampos(p);
                SeleccionarFila(id);
            });
        }

        // ---------- UPDATE ----------
        private void btnActualizar_Click(object sender, EventArgs e)
        {
            int id;
            if (!LeerId(out id)) return;

            Ejecutar(() =>
            {
                bool ok = _repo.Actualizar(id, nudPrecio.Value, (int)nudStock.Value);
                if (!ok)
                {
                    MessageBox.Show("No existe un producto con Id " + id + ".", "Actualizar",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                MessageBox.Show("Precio y stock actualizados.", "Actualizar",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarProductos();
                SeleccionarFila(id);
            });
        }

        // ---------- DELETE ----------
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            int id;
            if (!LeerId(out id)) return;

            var confirmar = MessageBox.Show("¿Eliminar el producto con Id " + id + "?", "Eliminar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirmar != DialogResult.Yes) return;

            Ejecutar(() =>
            {
                if (_repo.Eliminar(id))
                {
                    MessageBox.Show("Producto eliminado.", "Eliminar",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarProductos();
                    LimpiarCampos();
                }
                else
                {
                    MessageBox.Show("No existe un producto con Id " + id + ".", "Eliminar",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            });
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        // Al hacer clic en una fila, sus datos pasan a los campos
        private void dgvProductos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var p = dgvProductos.Rows[e.RowIndex].DataBoundItem as Productos;
            if (p != null) MostrarEnCampos(p);
        }

        // ---------- Métodos auxiliares ----------

        private void CargarProductos()
        {
            dgvProductos.DataSource = _repo.ListarTodos();
            if (dgvProductos.Columns.Contains("Precio"))
                dgvProductos.Columns["Precio"].DefaultCellStyle.Format = "N2";
        }

        private void MostrarEnCampos(Productos p)
        {
            txtId.Text = p.Id.ToString();
            txtProducto.Text = p.Producto;
            nudPrecio.Value = Math.Min(p.Precio, nudPrecio.Maximum);
            nudStock.Value = Math.Min(p.Stock, nudStock.Maximum);
        }

        private void LimpiarCampos()
        {
            txtId.Clear();
            txtProducto.Clear();
            nudPrecio.Value = 0;
            nudStock.Value = 0;
            dgvProductos.ClearSelection();
            txtProducto.Focus();
        }

        private void SeleccionarFila(int id)
        {
            foreach (DataGridViewRow fila in dgvProductos.Rows)
            {
                var p = fila.DataBoundItem as Productos;
                fila.Selected = p != null && p.Id == id;
            }
        }

        private bool LeerId(out int id)
        {
            if (int.TryParse(txtId.Text.Trim(), out id) && id > 0) return true;

            MessageBox.Show("Ingrese un Id válido (número entero mayor que 0).", "Id",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtId.Focus();
            return false;
        }

        // Muestra cualquier error (validación o conexión) sin cerrar la aplicación
        private void Ejecutar(Action accion)
        {
            try
            {
                accion();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error con la base de datos:\n" + ex.GetBaseException().Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
