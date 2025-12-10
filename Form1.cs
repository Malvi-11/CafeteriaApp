using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using System.Drawing;
using System.Drawing.Printing;
using MySql.Data.MySqlClient;
using System.Data;


namespace CafeteriaApp
{
    public partial class Form1 : Form
    {
        // Campo de clase en Form1.cs
        private MySqlConnection conexion = new MySqlConnection(
            "server=localhost;database=cafeteriadb;uid=root;");

        // Cadena de conexión a base de datos
        private readonly string connectionString =
            "Server=localhost;Database=cafeteriadb;Uid=root;";

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dgvPedidos.Columns.Clear();
            dgvPedidos.Columns.Add("IdProducto", "ID Producto");
            dgvPedidos.Columns.Add("Producto", "Producto");
            dgvPedidos.Columns.Add("Cantidad", "Cantidad");
            dgvPedidos.Columns.Add("PrecioUnitario", "Precio Unitario");
            dgvPedidos.Columns.Add("Subtotal", "Subtotal");

            dgvPedidos.Columns["PrecioUnitario"].DefaultCellStyle.Format = "C2";
            dgvPedidos.Columns["Subtotal"].DefaultCellStyle.Format = "C2";
            LabelTotal.Text = "Total: $0.00"; // inicializamos tu etiqueta
        }

        // Evento del botón Conectar
        private void BtnConectar_Click(object sender, EventArgs e)
        { 
            try
            {
            using (var conn = new MySqlConnection(connectionString))
            {
                
                    // 1) Abrir la conexión
                    conn.Open();

                    // 2) Consulta SQL para traer productos
                    string query = "SELECT id, nombre, precio, tipo FROM productos ORDER BY nombre ASC";

                    // 3) Ejecutar consulta y llenar DataTable
                    using (var cmd = new MySqlCommand(query, conn))
                    using (var adapter = new MySqlDataAdapter(cmd))
                    {
                        DataTable tabla = new DataTable();
                        adapter.Fill(tabla);

                        
                        cmbProducto.DataSource = tabla.DefaultView;
                        cmbProducto.DisplayMember = "nombre";   // lo que se ve en la lista
                        cmbProducto.ValueMember = "id";         // el valor interno

                    }
                }

                    // 6) Confirmación al usuario
                    MessageBox.Show("✅ Productos cargados desde cafeteriadb.");
                }
                catch (Exception ex)
                {
                    // 7) Manejo de errores
                    MessageBox.Show("❌ Error al cargar productos: " + ex.Message);
                }
            }
        private void BtnNuevoPedido_Click(object sender, EventArgs e)
        {
            dgvPedidos.Rows.Clear();       // vacía la grilla
            LabelTotal.Text = "Total: $0"; // reinicia el total
            txtCantidad.Value = 1;         // reinicia la cantidad
            cmbProducto.SelectedIndex = -1;// limpia la selección del combo
        }

        private void BtnAgregar_Click(object sender, EventArgs e)
       
        {
            try
            {
                if (cmbProducto.SelectedIndex < 0)
                {
                    MessageBox.Show("Elegí un producto primero.");
                    return;
                }

                string nombreProducto = cmbProducto.Text;
                int cantidad = int.Parse(txtCantidad.Text);

                int idProducto;
                decimal precioUnitario;
                string tipo;

                // Caso 1: ComboBox ligado con DataSource (BtnConectar)
                if (cmbProducto.DataSource != null)
                {
                    idProducto = Convert.ToInt32(cmbProducto.SelectedValue);
                    DataRowView fila = (DataRowView)cmbProducto.SelectedItem;
                    precioUnitario = Convert.ToDecimal(fila["precio"]);
                    tipo = fila["tipo"].ToString();
                }
                // Caso 2: ComboBox lleno con Items.Add (BtnBebidas/BtnComidas)
                else if (cmbProducto.Tag is DataTable tabla)
                {
                    DataRow[] rows = tabla.Select($"nombre = '{nombreProducto.Replace("'", "''")}'");
                    if (rows.Length == 0)
                    {
                        MessageBox.Show("No se encontró el producto.");
                        return;
                    }

                    DataRow fila = rows[0];
                    idProducto = Convert.ToInt32(fila["id"]);
                    precioUnitario = Convert.ToDecimal(fila["precio"]);
                    tipo = fila["tipo"].ToString();
                }
                else
                {
                    MessageBox.Show("No hay datos cargados en el ComboBox.");
                    return;
                }

                Producto producto = (tipo == "Bebida")
                ? (Producto)new Bebida { Id = idProducto, Nombre = nombreProducto, Precio = precioUnitario }
    :           (Producto)new Comida { Id = idProducto, Nombre = nombreProducto, Precio = precioUnitario };

                // Calculamos subtotal
                decimal subtotal = producto.CalcularSubtotal(cantidad);

                // Agregamos fila a la grilla
                dgvPedidos.Rows.Add(idProducto, nombreProducto, cantidad, precioUnitario, subtotal);

                // Actualizamos el total
                ActualizarTotal();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al agregar producto: " + ex.Message);
            }
        }


        private void ActualizarTotal()
            {
                decimal total = 0;
                foreach (DataGridViewRow row in dgvPedidos.Rows)
            {
                if (row.IsNewRow) continue;
                total += Convert.ToDecimal(row.Cells["Subtotal"].Value);
            }
            LabelTotal.Text = "Total: $" + total.ToString("0.00");
        }
        private decimal ObtenerTotal()
        {
            decimal total = 0;
            foreach (DataGridViewRow row in dgvPedidos.Rows)
            {
                if (row.IsNewRow) continue;
                total += Convert.ToDecimal(row.Cells["Subtotal"].Value);
            }
            return total;
        }

        private void BtnFinalizar_Click(object sender, EventArgs e)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection("server=localhost;database=cafeteriadb;uid=root;pwd=;"))
                {
                    conn.Open();

                    // 1. Insertamos la venta
                    string insertVenta = "INSERT INTO ventas (fecha, total) VALUES (@fecha, @total)";
                    MySqlCommand cmdVenta = new MySqlCommand(insertVenta, conn);
                    cmdVenta.Parameters.AddWithValue("@fecha", DateTime.Now);
                    cmdVenta.Parameters.AddWithValue("@total", ObtenerTotal());
                    cmdVenta.ExecuteNonQuery();

                    long idVenta = cmdVenta.LastInsertedId;

                    // 2. Insertamos los detalles
                    foreach (DataGridViewRow row in dgvPedidos.Rows)
                    {
                        if (row.IsNewRow) continue;

                        int idProducto = Convert.ToInt32(row.Cells["IdProducto"].Value);
                        int cantidad = Convert.ToInt32(row.Cells["Cantidad"].Value);
                        decimal precioUnitario = Convert.ToDecimal(row.Cells["PrecioUnitario"].Value);
                        decimal subtotal = Convert.ToDecimal(row.Cells["Subtotal"].Value);

                        string insertDetalle = "INSERT INTO detalleventas (idVenta, idProducto, cantidad, precioUnitario, subtotal) " +
                                               "VALUES (@idVenta, @idProducto, @cantidad, @precioUnitario, @subtotal)";
                        MySqlCommand cmdDetalle = new MySqlCommand(insertDetalle, conn);
                        cmdDetalle.Parameters.AddWithValue("@idVenta", idVenta);
                        cmdDetalle.Parameters.AddWithValue("@idProducto", idProducto);
                        cmdDetalle.Parameters.AddWithValue("@cantidad", cantidad);
                        cmdDetalle.Parameters.AddWithValue("@precioUnitario", precioUnitario);
                        cmdDetalle.Parameters.AddWithValue("@subtotal", subtotal);
                        cmdDetalle.ExecuteNonQuery();
                    }

                    MessageBox.Show("Venta registrada correctamente.");
                    dgvPedidos.Rows.Clear();
                    LabelTotal.Text = "Total: $0.00"; // usamos tu etiqueta exacta
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al registrar la venta: " + ex.Message);
            }
        }

        private void BtnImprimir_Click(object sender, EventArgs e)
        {
            VistaPrevia.Document = Impresion;   // le decimos a la ventana qué documento mostrar
            VistaPrevia.ShowDialog();           // mostramos la ventana de vista previa

        }

        private void Impresion_PrintPage(object sender, PrintPageEventArgs e)
        {
            // Encabezado
            e.Graphics.DrawString("Detalle de Venta",
                new Font("Arial", 14, FontStyle.Bold),
                Brushes.Black, 
                new PointF(100, 100));

            float y = 140;

            // Detalle de productos
            foreach (DataGridViewRow row in dgvPedidos.Rows)
            {
                if (row.IsNewRow) continue;

                string linea = $"{row.Cells["Producto"].Value} x{row.Cells["Cantidad"].Value} - Subtotal: {row.Cells["Subtotal"].Value}";
                e.Graphics.DrawString(linea, new Font("Arial", 12), Brushes.Black, new PointF(100, y));
                y += 25;
            }

            // Total
            e.Graphics.DrawString(LabelTotal.Text,
                new Font("Arial", 12, FontStyle.Bold),
                Brushes.Black,
                new PointF(100, y + 20));
        }

        private void BtnBebidas_Click(object sender, EventArgs e)
        {
            cmbProducto.Items.Clear();

            string query = "SELECT id, nombre, precio, tipo FROM productos WHERE tipo = 'Bebida' ORDER BY nombre ASC";
            MySqlDataAdapter adapter = new MySqlDataAdapter(query, conexion);
            DataTable tabla = new DataTable();
            adapter.Fill(tabla);

            // Enlazar directamente el ComboBox al DataTable
            cmbProducto.DataSource = tabla;
            cmbProducto.DisplayMember = "nombre";   // lo que se muestra
            cmbProducto.ValueMember = "id";         // el valor interno
            cmbProducto.Tag = tabla;                // opcional, si querés guardar la tabla
        }

            

        private void BtnComidas_Click(object sender, EventArgs e)
        {
            cmbProducto.Items.Clear();

            string query = "SELECT id, nombre, precio, tipo FROM productos WHERE tipo = 'Comida' ORDER BY nombre ASC";
            MySqlDataAdapter adapter = new MySqlDataAdapter(query, conexion);
            DataTable tabla = new DataTable();
            adapter.Fill(tabla);

            cmbProducto.DataSource = tabla;
            cmbProducto.DisplayMember = "nombre";
            cmbProducto.ValueMember = "id";
            cmbProducto.Tag = tabla;
        }

            

    }
}

        
    

            
        

    




