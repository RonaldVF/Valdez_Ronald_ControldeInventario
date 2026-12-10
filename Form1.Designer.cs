namespace Inventario
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private GroupBox grpFormulario;
        private TextBox txtCodigo;
        private TextBox txtProducto;
        private TextBox txtCosto;
        private TextBox txtExistencia;
        private TextBox txtMinimo;
        private TextBox txtMovimiento;
        private RadioButton rbtEntrada;
        private RadioButton rbtSalida;
        private Label lblValor;
        private Label lblReposicion;
        private Button btnRegistrar;
        private Button btnAplicar;
        private Button btnNuevo;
        private Button btnSalir;
        private ErrorProvider errorProvider1;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            errorProvider1 = new ErrorProvider(components);
            grpFormulario = new GroupBox();
            lblCodigo = new Label();
            txtCodigo = new TextBox();
            lblProducto = new Label();
            txtProducto = new TextBox();
            lblCosto = new Label();
            txtCosto = new TextBox();
            lblExistencia = new Label();
            txtExistencia = new TextBox();
            lblMinimo = new Label();
            txtMinimo = new TextBox();
            rbtEntrada = new RadioButton();
            rbtSalida = new RadioButton();
            lblMovimiento = new Label();
            txtMovimiento = new TextBox();
            lblValor = new Label();
            lblReposicion = new Label();
            btnRegistrar = new Button();
            btnAplicar = new Button();
            btnNuevo = new Button();
            btnSalir = new Button();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            grpFormulario.SuspendLayout();
            SuspendLayout();
            // 
            // errorProvider1
            // 
            errorProvider1.BlinkStyle = ErrorBlinkStyle.NeverBlink;
            errorProvider1.ContainerControl = this;
            // 
            // grpFormulario
            // 
            grpFormulario.Controls.Add(lblCodigo);
            grpFormulario.Controls.Add(txtCodigo);
            grpFormulario.Controls.Add(lblProducto);
            grpFormulario.Controls.Add(txtProducto);
            grpFormulario.Controls.Add(lblCosto);
            grpFormulario.Controls.Add(txtCosto);
            grpFormulario.Controls.Add(lblExistencia);
            grpFormulario.Controls.Add(txtExistencia);
            grpFormulario.Controls.Add(lblMinimo);
            grpFormulario.Controls.Add(txtMinimo);
            grpFormulario.Controls.Add(rbtEntrada);
            grpFormulario.Controls.Add(rbtSalida);
            grpFormulario.Controls.Add(lblMovimiento);
            grpFormulario.Controls.Add(txtMovimiento);
            grpFormulario.Controls.Add(lblValor);
            grpFormulario.Controls.Add(lblReposicion);
            grpFormulario.Controls.Add(btnRegistrar);
            grpFormulario.Controls.Add(btnAplicar);
            grpFormulario.Controls.Add(btnNuevo);
            grpFormulario.Controls.Add(btnSalir);
            grpFormulario.Location = new Point(18, 19);
            grpFormulario.Margin = new Padding(3, 4, 3, 4);
            grpFormulario.Name = "grpFormulario";
            grpFormulario.Padding = new Padding(3, 4, 3, 4);
            grpFormulario.Size = new Size(640, 353);
            grpFormulario.TabIndex = 0;
            grpFormulario.TabStop = false;
            grpFormulario.Text = "Control de inventario (frmInventario)";
            // 
            // lblCodigo
            // 
            lblCodigo.Location = new Point(18, 40);
            lblCodigo.Name = "lblCodigo";
            lblCodigo.Size = new Size(63, 27);
            lblCodigo.TabIndex = 0;
            lblCodigo.Text = "Código:";
            // 
            // txtCodigo
            // 
            txtCodigo.Location = new Point(87, 36);
            txtCodigo.Margin = new Padding(3, 4, 3, 4);
            txtCodigo.MaxLength = 3;
            txtCodigo.Name = "txtCodigo";
            txtCodigo.Size = new Size(91, 27);
            txtCodigo.TabIndex = 1;
            // 
            // lblProducto
            // 
            lblProducto.Location = new Point(211, 40);
            lblProducto.Name = "lblProducto";
            lblProducto.Size = new Size(69, 27);
            lblProducto.TabIndex = 2;
            lblProducto.Text = "Producto:";
            // 
            // txtProducto
            // 
            txtProducto.Location = new Point(286, 36);
            txtProducto.Margin = new Padding(3, 4, 3, 4);
            txtProducto.Name = "txtProducto";
            txtProducto.Size = new Size(308, 27);
            txtProducto.TabIndex = 3;
            // 
            // lblCosto
            // 
            lblCosto.Location = new Point(18, 87);
            lblCosto.Name = "lblCosto";
            lblCosto.Size = new Size(63, 27);
            lblCosto.TabIndex = 4;
            lblCosto.Text = "Costo:";
            // 
            // txtCosto
            // 
            txtCosto.Location = new Point(87, 83);
            txtCosto.Margin = new Padding(3, 4, 3, 4);
            txtCosto.Name = "txtCosto";
            txtCosto.Size = new Size(91, 27);
            txtCosto.TabIndex = 5;
            // 
            // lblExistencia
            // 
            lblExistencia.Location = new Point(211, 87);
            lblExistencia.Name = "lblExistencia";
            lblExistencia.Size = new Size(74, 27);
            lblExistencia.TabIndex = 6;
            lblExistencia.Text = "Existencia:";
            // 
            // txtExistencia
            // 
            txtExistencia.Location = new Point(291, 83);
            txtExistencia.Margin = new Padding(3, 4, 3, 4);
            txtExistencia.Name = "txtExistencia";
            txtExistencia.Size = new Size(91, 27);
            txtExistencia.TabIndex = 7;
            // 
            // lblMinimo
            // 
            lblMinimo.Location = new Point(417, 87);
            lblMinimo.Name = "lblMinimo";
            lblMinimo.Size = new Size(63, 27);
            lblMinimo.TabIndex = 8;
            lblMinimo.Text = "Mínimo:";
            // 
            // txtMinimo
            // 
            txtMinimo.Location = new Point(480, 83);
            txtMinimo.Margin = new Padding(3, 4, 3, 4);
            txtMinimo.Name = "txtMinimo";
            txtMinimo.Size = new Size(91, 27);
            txtMinimo.TabIndex = 9;
            // 
            // rbtEntrada
            // 
            rbtEntrada.Checked = true;
            rbtEntrada.Location = new Point(273, 137);
            rbtEntrada.Margin = new Padding(3, 4, 3, 4);
            rbtEntrada.Name = "rbtEntrada";
            rbtEntrada.Size = new Size(86, 29);
            rbtEntrada.TabIndex = 10;
            rbtEntrada.TabStop = true;
            rbtEntrada.Text = "Entrada";
            // 
            // rbtSalida
            // 
            rbtSalida.Location = new Point(365, 137);
            rbtSalida.Margin = new Padding(3, 4, 3, 4);
            rbtSalida.Name = "rbtSalida";
            rbtSalida.Size = new Size(78, 29);
            rbtSalida.TabIndex = 11;
            rbtSalida.Text = "Salida";
            // 
            // lblMovimiento
            // 
            lblMovimiento.Location = new Point(18, 137);
            lblMovimiento.Name = "lblMovimiento";
            lblMovimiento.Size = new Size(97, 27);
            lblMovimiento.TabIndex = 12;
            lblMovimiento.Text = "Movimiento:";
            // 
            // txtMovimiento
            // 
            txtMovimiento.Location = new Point(110, 137);
            txtMovimiento.Margin = new Padding(3, 4, 3, 4);
            txtMovimiento.Name = "txtMovimiento";
            txtMovimiento.Size = new Size(97, 27);
            txtMovimiento.TabIndex = 13;
            // 
            // lblValor
            // 
            lblValor.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblValor.Location = new Point(18, 189);
            lblValor.Name = "lblValor";
            lblValor.Size = new Size(251, 27);
            lblValor.TabIndex = 14;
            lblValor.Text = "Valor del inventario: 0.00";
            // 
            // lblReposicion
            // 
            lblReposicion.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblReposicion.Location = new Point(286, 189);
            lblReposicion.Name = "lblReposicion";
            lblReposicion.Size = new Size(309, 27);
            lblReposicion.TabIndex = 15;
            lblReposicion.Text = "Existencia actual: -";
            // 
            // btnRegistrar
            // 
            btnRegistrar.Location = new Point(18, 260);
            btnRegistrar.Margin = new Padding(3, 4, 3, 4);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(109, 37);
            btnRegistrar.TabIndex = 16;
            btnRegistrar.Text = "Registrar";
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // btnAplicar
            // 
            btnAplicar.Location = new Point(137, 260);
            btnAplicar.Margin = new Padding(3, 4, 3, 4);
            btnAplicar.Name = "btnAplicar";
            btnAplicar.Size = new Size(109, 37);
            btnAplicar.TabIndex = 17;
            btnAplicar.Text = "Aplicar";
            btnAplicar.Click += btnAplicar_Click;
            // 
            // btnNuevo
            // 
            btnNuevo.Location = new Point(256, 260);
            btnNuevo.Margin = new Padding(3, 4, 3, 4);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(126, 37);
            btnNuevo.TabIndex = 18;
            btnNuevo.Text = "Nuevo producto";
            btnNuevo.Click += btnNuevo_Click;
            // 
            // btnSalir
            // 
            btnSalir.Location = new Point(486, 260);
            btnSalir.Margin = new Padding(3, 4, 3, 4);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(109, 37);
            btnSalir.TabIndex = 19;
            btnSalir.Text = "Salir";
            btnSalir.Click += btnSalir_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(680, 393);
            Controls.Add(grpFormulario);
            Margin = new Padding(3, 4, 3, 4);
            Name = "Form1";
            Text = "Control de Inventario";
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            grpFormulario.ResumeLayout(false);
            grpFormulario.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label lblCodigo;
        private Label lblProducto;
        private Label lblCosto;
        private Label lblExistencia;
        private Label lblMinimo;
        private Label lblMovimiento;
    }
}