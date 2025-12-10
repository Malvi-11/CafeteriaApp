namespace CafeteriaApp
{
    partial class Form1
{
    /// <summary>
    /// Variable del diseñador necesaria.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    /// Limpiar los recursos que se estén usando.
    /// </summary>
    /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Código generado por el Diseñador de Windows Forms

    /// <summary>
    /// Método necesario para admitir el Diseñador. No se puede modificar
    /// el contenido de este método con el editor de código.
    /// </summary>
    private void InitializeComponent()
    {
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
        this.lblProducto = new System.Windows.Forms.Label();
        this.cmbProducto = new System.Windows.Forms.ComboBox();
        this.lblCantidad = new System.Windows.Forms.Label();
        this.txtCantidad = new System.Windows.Forms.NumericUpDown();
        this.BtnAgregar = new System.Windows.Forms.Button();
        this.dgvPedidos = new System.Windows.Forms.DataGridView();
        this.LabelTotal = new System.Windows.Forms.Label();
        this.BtnFinalizar = new System.Windows.Forms.Button();
        this.BtnConectar = new System.Windows.Forms.Button();
        this.VistaPrevia = new System.Windows.Forms.PrintPreviewDialog();
        this.Impresion = new System.Drawing.Printing.PrintDocument();
        this.BtnImprimir = new System.Windows.Forms.Button();
        this.BtnBebidas = new System.Windows.Forms.Button();
        this.BtnComidas = new System.Windows.Forms.Button();
        ((System.ComponentModel.ISupportInitialize)(this.txtCantidad)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.dgvPedidos)).BeginInit();
        this.SuspendLayout();
        // 
        // lblProducto
        // 
        this.lblProducto.AutoSize = true;
        this.lblProducto.Location = new System.Drawing.Point(233, 22);
        this.lblProducto.Name = "lblProducto";
        this.lblProducto.Size = new System.Drawing.Size(50, 13);
        this.lblProducto.TabIndex = 1;
        this.lblProducto.Text = "Producto";
        // 
        // cmbProducto
        // 
        this.cmbProducto.FormattingEnabled = true;
        this.cmbProducto.Location = new System.Drawing.Point(208, 125);
        this.cmbProducto.Name = "cmbProducto";
        this.cmbProducto.Size = new System.Drawing.Size(121, 21);
        this.cmbProducto.TabIndex = 2;
        // 
        // lblCantidad
        // 
        this.lblCantidad.AutoSize = true;
        this.lblCantidad.Location = new System.Drawing.Point(189, 183);
        this.lblCantidad.Name = "lblCantidad";
        this.lblCantidad.Size = new System.Drawing.Size(49, 13);
        this.lblCantidad.TabIndex = 3;
        this.lblCantidad.Text = "Cantidad";
        // 
        // txtCantidad
        // 
        this.txtCantidad.Location = new System.Drawing.Point(264, 181);
        this.txtCantidad.Name = "txtCantidad";
        this.txtCantidad.Size = new System.Drawing.Size(120, 20);
        this.txtCantidad.TabIndex = 4;
        // 
        // BtnAgregar
        // 
        this.BtnAgregar.Location = new System.Drawing.Point(208, 232);
        this.BtnAgregar.Name = "BtnAgregar";
        this.BtnAgregar.Size = new System.Drawing.Size(176, 22);
        this.BtnAgregar.TabIndex = 5;
        this.BtnAgregar.Text = "Agregar al pedido";
        this.BtnAgregar.UseVisualStyleBackColor = true;
        this.BtnAgregar.Click += new System.EventHandler(this.BtnAgregar_Click);
        // 
        // dgvPedidos
        // 
        this.dgvPedidos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        this.dgvPedidos.Location = new System.Drawing.Point(15, 260);
        this.dgvPedidos.Name = "dgvPedidos";
        this.dgvPedidos.Size = new System.Drawing.Size(556, 150);
        this.dgvPedidos.TabIndex = 6;
        // 
        // LabelTotal
        // 
        this.LabelTotal.AutoSize = true;
        this.LabelTotal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.LabelTotal.Location = new System.Drawing.Point(307, 467);
        this.LabelTotal.Name = "LabelTotal";
        this.LabelTotal.Size = new System.Drawing.Size(51, 15);
        this.LabelTotal.TabIndex = 7;
        this.LabelTotal.Text = "Total: $0";
        // 
        // BtnFinalizar
        // 
        this.BtnFinalizar.Location = new System.Drawing.Point(426, 462);
        this.BtnFinalizar.Name = "BtnFinalizar";
        this.BtnFinalizar.Size = new System.Drawing.Size(75, 23);
        this.BtnFinalizar.TabIndex = 8;
        this.BtnFinalizar.Text = "Finalizar venta";
        this.BtnFinalizar.UseVisualStyleBackColor = true;
        this.BtnFinalizar.Click += new System.EventHandler(this.BtnFinalizar_Click);
        // 
        // BtnConectar
        // 
        this.BtnConectar.Location = new System.Drawing.Point(15, 12);
        this.BtnConectar.Name = "BtnConectar";
        this.BtnConectar.Size = new System.Drawing.Size(75, 23);
        this.BtnConectar.TabIndex = 9;
        this.BtnConectar.Text = "Conectar";
        this.BtnConectar.UseVisualStyleBackColor = true;
        this.BtnConectar.Click += new System.EventHandler(this.BtnConectar_Click);
        // 
        // VistaPrevia
        // 
        this.VistaPrevia.AutoScrollMargin = new System.Drawing.Size(0, 0);
        this.VistaPrevia.AutoScrollMinSize = new System.Drawing.Size(0, 0);
        this.VistaPrevia.ClientSize = new System.Drawing.Size(400, 300);
        this.VistaPrevia.Enabled = true;
        this.VistaPrevia.Icon = ((System.Drawing.Icon)(resources.GetObject("VistaPrevia.Icon")));
        this.VistaPrevia.Name = "VistaPrevia";
        this.VistaPrevia.Visible = false;
        // 
        // Impresion
        // 
        this.Impresion.PrintPage += new System.Drawing.Printing.PrintPageEventHandler(this.Impresion_PrintPage);
        // 
        // BtnImprimir
        // 
        this.BtnImprimir.Location = new System.Drawing.Point(544, 462);
        this.BtnImprimir.Name = "BtnImprimir";
        this.BtnImprimir.Size = new System.Drawing.Size(75, 23);
        this.BtnImprimir.TabIndex = 10;
        this.BtnImprimir.Text = "Imprimir";
        this.BtnImprimir.UseVisualStyleBackColor = true;
        this.BtnImprimir.Click += new System.EventHandler(this.BtnImprimir_Click);
        // 
        // BtnBebidas
        // 
        this.BtnBebidas.Location = new System.Drawing.Point(163, 63);
        this.BtnBebidas.Name = "BtnBebidas";
        this.BtnBebidas.Size = new System.Drawing.Size(75, 23);
        this.BtnBebidas.TabIndex = 11;
        this.BtnBebidas.Text = "Bebidas";
        this.BtnBebidas.UseVisualStyleBackColor = true;
        this.BtnBebidas.Click += new System.EventHandler(this.BtnBebidas_Click);
        // 
        // BtnComidas
        // 
        this.BtnComidas.Location = new System.Drawing.Point(283, 63);
        this.BtnComidas.Name = "BtnComidas";
        this.BtnComidas.Size = new System.Drawing.Size(75, 23);
        this.BtnComidas.TabIndex = 12;
        this.BtnComidas.Text = "Comidas";
        this.BtnComidas.UseVisualStyleBackColor = true;

         // 
        // BtnNuevoPedido
        // 
        this.BtnNuevoPedido = new System.Windows.Forms.Button();
        this.BtnNuevoPedido.Location = new System.Drawing.Point(15, 462);
        this.BtnNuevoPedido.Name = "BtnNuevoPedido";
        this.BtnNuevoPedido.Size = new System.Drawing.Size(100, 23);
        this.BtnNuevoPedido.TabIndex = 13;
        this.BtnNuevoPedido.Text = "Nuevo Pedido";
        this.BtnNuevoPedido.UseVisualStyleBackColor = true;
        this.BtnNuevoPedido.Click += new System.EventHandler(this.BtnNuevoPedido_Click);

         // 
         // Form1
       // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(631, 504);
        this.Controls.Add(this.BtnComidas);
        this.Controls.Add(this.BtnBebidas);
        this.Controls.Add(this.BtnImprimir);
        this.Controls.Add(this.BtnConectar);
        this.Controls.Add(this.BtnFinalizar);
        this.Controls.Add(this.LabelTotal);
        this.Controls.Add(this.dgvPedidos);
        this.Controls.Add(this.BtnAgregar);
        this.Controls.Add(this.txtCantidad);
        this.Controls.Add(this.lblCantidad);
        this.Controls.Add(this.cmbProducto);
        this.Controls.Add(this.lblProducto);
        this.Controls.Add(this.BtnNuevoPedido);

        this.Name = "Form1";
        this.Text = "Form1";
        this.Load += new System.EventHandler(this.Form1_Load);
        ((System.ComponentModel.ISupportInitialize)(this.txtCantidad)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.dgvPedidos)).EndInit();
        this.ResumeLayout(false);
        this.PerformLayout();

    }

    #endregion
    private System.Windows.Forms.Label lblProducto;
    private System.Windows.Forms.ComboBox cmbProducto;
    private System.Windows.Forms.Label lblCantidad;
    private System.Windows.Forms.NumericUpDown txtCantidad;
    private System.Windows.Forms.Button BtnAgregar;
    private System.Windows.Forms.DataGridView dgvPedidos;
    private System.Windows.Forms.Label LabelTotal;
    private System.Windows.Forms.Button BtnFinalizar;
    private System.Windows.Forms.Button BtnConectar;
    private System.Windows.Forms.PrintPreviewDialog VistaPrevia;
    private System.Drawing.Printing.PrintDocument Impresion;
    private System.Windows.Forms.Button BtnImprimir;
    private System.Windows.Forms.Button BtnBebidas;
    private System.Windows.Forms.Button BtnComidas;
    private System.Windows.Forms.Button BtnNuevoPedido;

    }
}


