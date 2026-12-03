using System;
using System.Globalization;
using System.Windows.Forms;

namespace FitZona
{
    public partial class FormInscripcion : Form
    {
        // Precios de los planes (valor mensual)
        private const decimal PRECIO_BASICO = 1200m;
        private const decimal PRECIO_ESTANDAR = 1800m;
        private const decimal PRECIO_PREMIUM = 2500m;

        // Precios de los servicios adicionales
        private const decimal PRECIO_ENTRENADOR = 1000m;
        private const decimal PRECIO_CASILLERO = 300m;
        private const decimal PRECIO_SPINNING = 500m;

        // Porcentajes según la forma de pago
        private const decimal DESCUENTO_EFECTIVO = 0.05m; // 5 %
        private const decimal RECARGO_TARJETA = 0.03m;    // 3 %

        // Para que los números salgan como RD$ 2,600.00
        private readonly CultureInfo formato = new CultureInfo("en-US");

        public FormInscripcion()
        {
            InitializeComponent();
        }

        // Dar formato de dinero con dos decimales
        private string Dinero(decimal valor)
        {
            return "RD$ " + valor.ToString("N2", formato);
        }

        // Se activa cada vez que se marca o desmarca un plan.
        // Cuando se elige un plan, se habilitan los servicios.
        private void rbPlan_CheckedChanged(object sender, EventArgs e)
        {
            if (rbBasico.Checked || rbEstandar.Checked || rbPremium.Checked)
            {
                grpServicios.Enabled = true;
            }
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            // 1. VALIDACIONES
            if (txtNombre.Text.Trim() == "")
            {
                MessageBox.Show("Debe escribir el nombre completo del cliente.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus();
                return;
            }

            if (txtTelefono.Text.Trim() == "")
            {
                MessageBox.Show("Debe escribir el teléfono del cliente.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTelefono.Focus();
                return;
            }

            if (!rbBasico.Checked && !rbEstandar.Checked && !rbPremium.Checked)
            {
                MessageBox.Show("Debe seleccionar un plan.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!rbEfectivo.Checked && !rbTarjeta.Checked && !rbTransferencia.Checked)
            {
                MessageBox.Show("Debe seleccionar una forma de pago.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. PROCESO: calcular el subtotal (plan + servicios)
            decimal subtotal = 0m;

            if (rbBasico.Checked)
            {
                subtotal = PRECIO_BASICO;
            }
            else if (rbEstandar.Checked)
            {
                subtotal = PRECIO_ESTANDAR;
            }
            else
            {
                subtotal = PRECIO_PREMIUM;
            }

            if (chkEntrenador.Checked)
            {
                subtotal += PRECIO_ENTRENADOR;
            }
            if (chkCasillero.Checked)
            {
                subtotal += PRECIO_CASILLERO;
            }
            if (chkSpinning.Checked)
            {
                subtotal += PRECIO_SPINNING;
            }

            // Descuento o recargo según la forma de pago
            decimal descuento = 0m;
            decimal recargo = 0m;

            if (rbEfectivo.Checked)
            {
                descuento = subtotal * DESCUENTO_EFECTIVO;
            }
            else if (rbTarjeta.Checked)
            {
                recargo = subtotal * RECARGO_TARJETA;
            }
            // Transferencia: sin cambio

            decimal total = subtotal - descuento + recargo;

            // 3. SALIDA: mostrar los resultados con dos decimales
            lblSubtotal.Text = Dinero(subtotal);
            lblDescuento.Text = Dinero(descuento);
            lblRecargo.Text = Dinero(recargo);
            lblTotal.Text = "TOTAL A PAGAR: " + Dinero(total);

            pnlResumen.Visible = true;
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            // Datos del cliente
            txtNombre.Clear();
            txtTelefono.Clear();
            nudEdad.Value = 18;

            // Plan y forma de pago
            rbBasico.Checked = false;
            rbEstandar.Checked = false;
            rbPremium.Checked = false;
            rbEfectivo.Checked = false;
            rbTarjeta.Checked = false;
            rbTransferencia.Checked = false;

            // Servicios
            chkEntrenador.Checked = false;
            chkCasillero.Checked = false;
            chkSpinning.Checked = false;

            // Estado inicial: servicios deshabilitados y resumen oculto
            grpServicios.Enabled = false;
            pnlResumen.Visible = false;

            lblSubtotal.Text = "RD$ 0.00";
            lblDescuento.Text = "RD$ 0.00";
            lblRecargo.Text = "RD$ 0.00";
            lblTotal.Text = "TOTAL A PAGAR: RD$ 0.00";

            txtNombre.Focus();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show(
                "¿Está seguro de que desea salir?",
                "Confirmar salida",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                this.Close();
            }
        }
    }
}
