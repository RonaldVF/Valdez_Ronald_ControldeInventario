using System.Globalization;

namespace Inventario
{
    public partial class Form1 : Form
    {
        private string codigo = string.Empty;
        private string producto = string.Empty;
        private decimal costo = 0m;
        private int existencia = 0;
        private int minimo = 0;
        private bool registrado = false;

        public Form1()
        {
            InitializeComponent();
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();
            bool valido = true;

            string cod = txtCodigo.Text.Trim();
            if (cod.Length != 3 || !cod.All(char.IsDigit))
            {
                errorProvider1.SetError(txtCodigo, "Debe tener 3 digitos.");
                valido = false;
            }

            string prod = txtProducto.Text.Trim();
            if (string.IsNullOrWhiteSpace(prod))
            {
                errorProvider1.SetError(txtProducto, "No puede estar vacio.");
                valido = false;
            }

            if (!TryParseDecimalMayorQueCero(txtCosto.Text.Trim(), out decimal cst))
            {
                errorProvider1.SetError(txtCosto, "Debe ser un decimal mayor que 0.");
                valido = false;
            }

            if (!int.TryParse(txtExistencia.Text.Trim(), out int ext) || ext < 0)
            {
                errorProvider1.SetError(txtExistencia, "Debe ser un entero de 0 en adelante.");
                valido = false;
            }

            if (!int.TryParse(txtMinimo.Text.Trim(), out int min) || min <= 0)
            {
                errorProvider1.SetError(txtMinimo, "Debe ser un entero mayor que 0.");
                valido = false;
            }

            if (!valido)
            {
                MessageBox.Show(
                    "Hay campos invalidos.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                return;
            }

            codigo = cod;
            producto = prod;
            costo = cst;
            existencia = ext;
            minimo = min;
            registrado = true;

            BloquearCampos(true);
            ActualizarResumen();

            MessageBox.Show(
                "Producto registrado.",
                "Informacion",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void btnAplicar_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();

            if (!registrado)
            {
                MessageBox.Show(
                    "No hay producto registrado.",
                    "Advertencia",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            if (!int.TryParse(txtMovimiento.Text.Trim(), out int mov) || mov <= 0)
            {
                errorProvider1.SetError(txtMovimiento, "Debe ser un entero mayor que 0.");
                MessageBox.Show(
                    "Hay campos invalidos.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                return;
            }

            bool esSalida = rbtSalida.Checked;

            if (esSalida && mov > existencia)
            {
                errorProvider1.SetError(txtMovimiento, "La salida supera la existencia.");
                MessageBox.Show(
                    "Hay campos invalidos.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                return;
            }

            if (esSalida)
            {
                DialogResult res = MessageBox.Show(
                    "¿Confirmar salida del producto?",
                    "Confirmar",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (res != DialogResult.Yes)
                {
                    return;
                }

                existencia -= mov;
            }
            else
            {
                existencia += mov;
            }

            txtExistencia.Text = existencia.ToString();
            txtMovimiento.Clear();
            ActualizarResumen();

            MessageBox.Show(
                "Movimiento aplicado.",
                "Informacion",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            if (existencia <= minimo)
            {
                MessageBox.Show(
                    "Producto por reponer.",
                    "Advertencia",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();

            codigo = string.Empty;
            producto = string.Empty;
            costo = 0m;
            existencia = 0;
            minimo = 0;
            registrado = false;

            txtCodigo.Clear();
            txtProducto.Clear();
            txtCosto.Clear();
            txtExistencia.Clear();
            txtMinimo.Clear();
            txtMovimiento.Clear();
            rbtEntrada.Checked = true;

            lblValor.Text = "Valor del inventario: 0.00";
            lblReposicion.Text = "Existencia actual: -"; 

            BloquearCampos(false);
            txtCodigo.Focus();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            DialogResult res = MessageBox.Show(
                "¿Desea salir?",
                "Salir",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (res == DialogResult.Yes)
            {
                Close();
            }
        }

        private void BloquearCampos(bool bloquear)
        {
            txtCodigo.ReadOnly = bloquear;
            txtProducto.ReadOnly = bloquear;
            txtCosto.ReadOnly = bloquear;
            txtExistencia.ReadOnly = bloquear;
            txtMinimo.ReadOnly = bloquear;
            btnRegistrar.Enabled = !bloquear;
        }

        private void ActualizarResumen()
        {
            decimal valor = existencia * costo;
            lblValor.Text = $"Valor del inventario: {valor:0.00}";
            lblReposicion.Text = existencia <= minimo
                ? $"Existencia actual: {existencia} (Reponer)"
                : $"Existencia actual: {existencia}";
        }

        private static bool TryParseDecimalMayorQueCero(string texto, out decimal valor)
        {
            if (decimal.TryParse(texto, NumberStyles.Number, CultureInfo.CurrentCulture, out valor) && valor > 0m)
            {
                return true;
            }

            if (decimal.TryParse(texto, NumberStyles.Number, CultureInfo.InvariantCulture, out valor) && valor > 0m)
            {
                return true;
            }

            valor = 0m;
            return false;
        }
    }
}