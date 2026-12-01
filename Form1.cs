using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace InventarioProductos
{
    public partial class Form1 : Form
    {

        private readonly ProductoServicio servicio = new ProductoServicio();

        public Form1()
        {
            InitializeComponent();
            dgvProductos.ReadOnly = true;
            dgvProductos.AllowUserToAddRows = false;
            dgvProductos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            btnAgregar.Click -= btnAgregar_Click;
            btnAgregar.Click += btnAgregar_Click;

            btnListar.Click -= btnListar_Click;
            btnListar.Click += btnListar_Click;

            btnBuscar.Click -= btnBuscar_Click;
            btnBuscar.Click += btnBuscar_Click;

            btnModificar.Click -= btnModificar_Click;
            btnModificar.Click += btnModificar_Click;

            btnEliminar.Click -= btnEliminar_Click;
            btnEliminar.Click += btnEliminar_Click;
        }

        private void Limpiar()
        {
            txtId.Clear();
            txtProducto.Clear();
            txtPrecio.Clear();
            txtStock.Clear();
        }

        private void MostrarLista()
        {
            dgvProductos.DataSource = null;
            dgvProductos.DataSource = servicio.ListarTodos();
        }

        // CREATE
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtProducto.Text) ||
                !decimal.TryParse(txtPrecio.Text, out decimal precio) ||
                !int.TryParse(txtStock.Text, out int stock))
            {
                MessageBox.Show("Escribe un producto, un precio y un stock válidos.");
                return;
            }

            servicio.Crear(new Productos { Producto = txtProducto.Text, Precio = precio, Stock = stock });
            MessageBox.Show("Producto agregado.");
            Limpiar();
            MostrarLista();
        }

        // READ: listar todos
        private void btnListar_Click(object sender, EventArgs e)
        {
            MostrarLista();
        }

        // READ: buscar por Id
        private void btnBuscar_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id))
            {
                MessageBox.Show("Escribe un Id válido.");
                return;
            }

            var p = servicio.BuscarPorId(id);
            if (p == null)
            {
                MessageBox.Show("No existe un producto con ese Id.");
                return;
            }

            txtProducto.Text = p.Producto;
            txtPrecio.Text = p.Precio.ToString();
            txtStock.Text = p.Stock.ToString();
            dgvProductos.DataSource = null;
            dgvProductos.DataSource = new List<Productos> { p };
        }

        // UPDATE
        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id) ||
                !decimal.TryParse(txtPrecio.Text, out decimal precio) ||
                !int.TryParse(txtStock.Text, out int stock))
            {
                MessageBox.Show("Escribe un Id, un precio y un stock válidos.");
                return;
            }

            if (servicio.Actualizar(id, precio, stock))
            {
                MessageBox.Show("Producto actualizado.");
                MostrarLista();
            }
            else
            {
                MessageBox.Show("No existe un producto con ese Id.");
            }
        }

        // DELETE
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id))
            {
                MessageBox.Show("Escribe un Id válido.");
                return;
            }

            if (servicio.Eliminar(id))
            {
                MessageBox.Show("Producto eliminado.");
                Limpiar();
                MostrarLista();
            }
            else
            {
                MessageBox.Show("No existe un producto con ese Id.");
     
            }
        }



        
    }
}