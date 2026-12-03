namespace FitZona
{
    partial class FormInscripcion
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el diseñador

        private void InitializeComponent()
        {
            this.pnlEncabezado = new System.Windows.Forms.Panel();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.grpCliente = new System.Windows.Forms.GroupBox();
            this.lblNombre = new System.Windows.Forms.Label();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.lblTelefono = new System.Windows.Forms.Label();
            this.txtTelefono = new System.Windows.Forms.TextBox();
            this.lblEdad = new System.Windows.Forms.Label();
            this.nudEdad = new System.Windows.Forms.NumericUpDown();
            this.grpPlan = new System.Windows.Forms.GroupBox();
            this.rbBasico = new System.Windows.Forms.RadioButton();
            this.rbEstandar = new System.Windows.Forms.RadioButton();
            this.rbPremium = new System.Windows.Forms.RadioButton();
            this.grpServicios = new System.Windows.Forms.GroupBox();
            this.chkEntrenador = new System.Windows.Forms.CheckBox();
            this.chkCasillero = new System.Windows.Forms.CheckBox();
            this.chkSpinning = new System.Windows.Forms.CheckBox();
            this.grpPago = new System.Windows.Forms.GroupBox();
            this.rbEfectivo = new System.Windows.Forms.RadioButton();
            this.rbTarjeta = new System.Windows.Forms.RadioButton();
            this.rbTransferencia = new System.Windows.Forms.RadioButton();
            this.pnlResumen = new System.Windows.Forms.Panel();
            this.lblSubtotalTexto = new System.Windows.Forms.Label();
            this.lblSubtotal = new System.Windows.Forms.Label();
            this.lblDescuentoTexto = new System.Windows.Forms.Label();
            this.lblDescuento = new System.Windows.Forms.Label();
            this.lblRecargoTexto = new System.Windows.Forms.Label();
            this.lblRecargo = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();
            this.pnlBotones = new System.Windows.Forms.Panel();
            this.btnCalcular = new System.Windows.Forms.Button();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.btnSalir = new System.Windows.Forms.Button();
            this.pnlEncabezado.SuspendLayout();
            this.grpCliente.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudEdad)).BeginInit();
            this.grpPlan.SuspendLayout();
            this.grpServicios.SuspendLayout();
            this.grpPago.SuspendLayout();
            this.pnlResumen.SuspendLayout();
            this.pnlBotones.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlEncabezado
            //
            this.pnlEncabezado.BackColor = System.Drawing.Color.FromArgb(18, 58, 105);
            this.pnlEncabezado.Controls.Add(this.lblTitulo);
            this.pnlEncabezado.Controls.Add(this.lblSubtitulo);
            this.pnlEncabezado.Location = new System.Drawing.Point(10, 10);
            this.pnlEncabezado.Name = "pnlEncabezado";
            this.pnlEncabezado.Size = new System.Drawing.Size(660, 70);
            this.pnlEncabezado.TabIndex = 0;
            //
            // lblTitulo
            //
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(0, 8);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(660, 34);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "GIMNASIO FITZONA";
            this.lblTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblSubtitulo
            //
            this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSubtitulo.ForeColor = System.Drawing.Color.White;
            this.lblSubtitulo.Location = new System.Drawing.Point(0, 40);
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.Size = new System.Drawing.Size(660, 22);
            this.lblSubtitulo.TabIndex = 1;
            this.lblSubtitulo.Text = "Formulario de inscripción mensual";
            this.lblSubtitulo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // grpCliente
            //
            this.grpCliente.Controls.Add(this.lblNombre);
            this.grpCliente.Controls.Add(this.txtNombre);
            this.grpCliente.Controls.Add(this.lblTelefono);
            this.grpCliente.Controls.Add(this.txtTelefono);
            this.grpCliente.Controls.Add(this.lblEdad);
            this.grpCliente.Controls.Add(this.nudEdad);
            this.grpCliente.Location = new System.Drawing.Point(10, 90);
            this.grpCliente.Name = "grpCliente";
            this.grpCliente.Size = new System.Drawing.Size(660, 110);
            this.grpCliente.TabIndex = 1;
            this.grpCliente.TabStop = false;
            this.grpCliente.Text = "Datos del cliente";
            //
            // lblNombre
            //
            this.lblNombre.AutoSize = true;
            this.lblNombre.Location = new System.Drawing.Point(15, 33);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Size = new System.Drawing.Size(100, 15);
            this.lblNombre.TabIndex = 0;
            this.lblNombre.Text = "Nombre completo:";
            //
            // txtNombre
            //
            this.txtNombre.Location = new System.Drawing.Point(130, 30);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(510, 23);
            this.txtNombre.TabIndex = 1;
            //
            // lblTelefono
            //
            this.lblTelefono.AutoSize = true;
            this.lblTelefono.Location = new System.Drawing.Point(15, 73);
            this.lblTelefono.Name = "lblTelefono";
            this.lblTelefono.Size = new System.Drawing.Size(58, 15);
            this.lblTelefono.TabIndex = 2;
            this.lblTelefono.Text = "Teléfono:";
            //
            // txtTelefono
            //
            this.txtTelefono.Location = new System.Drawing.Point(130, 70);
            this.txtTelefono.MaxLength = 15;
            this.txtTelefono.Name = "txtTelefono";
            this.txtTelefono.Size = new System.Drawing.Size(180, 23);
            this.txtTelefono.TabIndex = 3;
            //
            // lblEdad
            //
            this.lblEdad.AutoSize = true;
            this.lblEdad.Location = new System.Drawing.Point(430, 73);
            this.lblEdad.Name = "lblEdad";
            this.lblEdad.Size = new System.Drawing.Size(36, 15);
            this.lblEdad.TabIndex = 4;
            this.lblEdad.Text = "Edad:";
            //
            // nudEdad
            //
            this.nudEdad.Location = new System.Drawing.Point(480, 70);
            this.nudEdad.Maximum = new decimal(new int[] { 80, 0, 0, 0 });
            this.nudEdad.Minimum = new decimal(new int[] { 14, 0, 0, 0 });
            this.nudEdad.Name = "nudEdad";
            this.nudEdad.Size = new System.Drawing.Size(80, 23);
            this.nudEdad.TabIndex = 5;
            this.nudEdad.Value = new decimal(new int[] { 18, 0, 0, 0 });
            //
            // grpPlan
            //
            this.grpPlan.Controls.Add(this.rbBasico);
            this.grpPlan.Controls.Add(this.rbEstandar);
            this.grpPlan.Controls.Add(this.rbPremium);
            this.grpPlan.Location = new System.Drawing.Point(10, 210);
            this.grpPlan.Name = "grpPlan";
            this.grpPlan.Size = new System.Drawing.Size(205, 130);
            this.grpPlan.TabIndex = 2;
            this.grpPlan.TabStop = false;
            this.grpPlan.Text = "Plan";
            //
            // rbBasico
            //
            this.rbBasico.AutoSize = true;
            this.rbBasico.Location = new System.Drawing.Point(15, 30);
            this.rbBasico.Name = "rbBasico";
            this.rbBasico.Size = new System.Drawing.Size(60, 19);
            this.rbBasico.TabIndex = 0;
            this.rbBasico.Text = "Básico";
            this.rbBasico.CheckedChanged += new System.EventHandler(this.rbPlan_CheckedChanged);
            //
            // rbEstandar
            //
            this.rbEstandar.AutoSize = true;
            this.rbEstandar.Location = new System.Drawing.Point(15, 60);
            this.rbEstandar.Name = "rbEstandar";
            this.rbEstandar.Size = new System.Drawing.Size(70, 19);
            this.rbEstandar.TabIndex = 1;
            this.rbEstandar.Text = "Estándar";
            this.rbEstandar.CheckedChanged += new System.EventHandler(this.rbPlan_CheckedChanged);
            //
            // rbPremium
            //
            this.rbPremium.AutoSize = true;
            this.rbPremium.Location = new System.Drawing.Point(15, 90);
            this.rbPremium.Name = "rbPremium";
            this.rbPremium.Size = new System.Drawing.Size(67, 19);
            this.rbPremium.TabIndex = 2;
            this.rbPremium.Text = "Premium";
            this.rbPremium.CheckedChanged += new System.EventHandler(this.rbPlan_CheckedChanged);
            //
            // grpServicios
            //
            this.grpServicios.Controls.Add(this.chkEntrenador);
            this.grpServicios.Controls.Add(this.chkCasillero);
            this.grpServicios.Controls.Add(this.chkSpinning);
            this.grpServicios.Enabled = false;
            this.grpServicios.Location = new System.Drawing.Point(225, 210);
            this.grpServicios.Name = "grpServicios";
            this.grpServicios.Size = new System.Drawing.Size(215, 130);
            this.grpServicios.TabIndex = 3;
            this.grpServicios.TabStop = false;
            this.grpServicios.Text = "Servicios";
            //
            // chkEntrenador
            //
            this.chkEntrenador.AutoSize = true;
            this.chkEntrenador.Location = new System.Drawing.Point(15, 30);
            this.chkEntrenador.Name = "chkEntrenador";
            this.chkEntrenador.Size = new System.Drawing.Size(122, 19);
            this.chkEntrenador.TabIndex = 0;
            this.chkEntrenador.Text = "Entrenador personal";
            //
            // chkCasillero
            //
            this.chkCasillero.AutoSize = true;
            this.chkCasillero.Location = new System.Drawing.Point(15, 60);
            this.chkCasillero.Name = "chkCasillero";
            this.chkCasillero.Size = new System.Drawing.Size(72, 19);
            this.chkCasillero.TabIndex = 1;
            this.chkCasillero.Text = "Casillero";
            //
            // chkSpinning
            //
            this.chkSpinning.AutoSize = true;
            this.chkSpinning.Location = new System.Drawing.Point(15, 90);
            this.chkSpinning.Name = "chkSpinning";
            this.chkSpinning.Size = new System.Drawing.Size(123, 19);
            this.chkSpinning.TabIndex = 2;
            this.chkSpinning.Text = "Clases de spinning";
            //
            // grpPago
            //
            this.grpPago.Controls.Add(this.rbEfectivo);
            this.grpPago.Controls.Add(this.rbTarjeta);
            this.grpPago.Controls.Add(this.rbTransferencia);
            this.grpPago.Location = new System.Drawing.Point(450, 210);
            this.grpPago.Name = "grpPago";
            this.grpPago.Size = new System.Drawing.Size(220, 130);
            this.grpPago.TabIndex = 4;
            this.grpPago.TabStop = false;
            this.grpPago.Text = "Forma de pago";
            //
            // rbEfectivo
            //
            this.rbEfectivo.AutoSize = true;
            this.rbEfectivo.Location = new System.Drawing.Point(15, 30);
            this.rbEfectivo.Name = "rbEfectivo";
            this.rbEfectivo.Size = new System.Drawing.Size(65, 19);
            this.rbEfectivo.TabIndex = 0;
            this.rbEfectivo.Text = "Efectivo";
            //
            // rbTarjeta
            //
            this.rbTarjeta.AutoSize = true;
            this.rbTarjeta.Location = new System.Drawing.Point(15, 60);
            this.rbTarjeta.Name = "rbTarjeta";
            this.rbTarjeta.Size = new System.Drawing.Size(60, 19);
            this.rbTarjeta.TabIndex = 1;
            this.rbTarjeta.Text = "Tarjeta";
            //
            // rbTransferencia
            //
            this.rbTransferencia.AutoSize = true;
            this.rbTransferencia.Location = new System.Drawing.Point(15, 90);
            this.rbTransferencia.Name = "rbTransferencia";
            this.rbTransferencia.Size = new System.Drawing.Size(97, 19);
            this.rbTransferencia.TabIndex = 2;
            this.rbTransferencia.Text = "Transferencia";
            //
            // pnlResumen
            //
            this.pnlResumen.BackColor = System.Drawing.Color.FromArgb(224, 238, 245);
            this.pnlResumen.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlResumen.Controls.Add(this.lblSubtotalTexto);
            this.pnlResumen.Controls.Add(this.lblSubtotal);
            this.pnlResumen.Controls.Add(this.lblDescuentoTexto);
            this.pnlResumen.Controls.Add(this.lblDescuento);
            this.pnlResumen.Controls.Add(this.lblRecargoTexto);
            this.pnlResumen.Controls.Add(this.lblRecargo);
            this.pnlResumen.Controls.Add(this.lblTotal);
            this.pnlResumen.Location = new System.Drawing.Point(10, 350);
            this.pnlResumen.Name = "pnlResumen";
            this.pnlResumen.Size = new System.Drawing.Size(660, 125);
            this.pnlResumen.TabIndex = 5;
            this.pnlResumen.Visible = false;
            //
            // lblSubtotalTexto
            //
            this.lblSubtotalTexto.AutoSize = true;
            this.lblSubtotalTexto.Location = new System.Drawing.Point(20, 15);
            this.lblSubtotalTexto.Name = "lblSubtotalTexto";
            this.lblSubtotalTexto.Size = new System.Drawing.Size(55, 15);
            this.lblSubtotalTexto.TabIndex = 0;
            this.lblSubtotalTexto.Text = "Subtotal:";
            //
            // lblSubtotal
            //
            this.lblSubtotal.AutoSize = true;
            this.lblSubtotal.Location = new System.Drawing.Point(140, 15);
            this.lblSubtotal.Name = "lblSubtotal";
            this.lblSubtotal.Size = new System.Drawing.Size(70, 15);
            this.lblSubtotal.TabIndex = 1;
            this.lblSubtotal.Text = "RD$ 0.00";
            //
            // lblDescuentoTexto
            //
            this.lblDescuentoTexto.AutoSize = true;
            this.lblDescuentoTexto.Location = new System.Drawing.Point(20, 40);
            this.lblDescuentoTexto.Name = "lblDescuentoTexto";
            this.lblDescuentoTexto.Size = new System.Drawing.Size(65, 15);
            this.lblDescuentoTexto.TabIndex = 2;
            this.lblDescuentoTexto.Text = "Descuento:";
            //
            // lblDescuento
            //
            this.lblDescuento.AutoSize = true;
            this.lblDescuento.Location = new System.Drawing.Point(140, 40);
            this.lblDescuento.Name = "lblDescuento";
            this.lblDescuento.Size = new System.Drawing.Size(70, 15);
            this.lblDescuento.TabIndex = 3;
            this.lblDescuento.Text = "RD$ 0.00";
            //
            // lblRecargoTexto
            //
            this.lblRecargoTexto.AutoSize = true;
            this.lblRecargoTexto.Location = new System.Drawing.Point(20, 65);
            this.lblRecargoTexto.Name = "lblRecargoTexto";
            this.lblRecargoTexto.Size = new System.Drawing.Size(56, 15);
            this.lblRecargoTexto.TabIndex = 4;
            this.lblRecargoTexto.Text = "Recargo:";
            //
            // lblRecargo
            //
            this.lblRecargo.AutoSize = true;
            this.lblRecargo.Location = new System.Drawing.Point(140, 65);
            this.lblRecargo.Name = "lblRecargo";
            this.lblRecargo.Size = new System.Drawing.Size(70, 15);
            this.lblRecargo.TabIndex = 5;
            this.lblRecargo.Text = "RD$ 0.00";
            //
            // lblTotal
            //
            this.lblTotal.AutoSize = true;
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTotal.ForeColor = System.Drawing.Color.FromArgb(18, 58, 105);
            this.lblTotal.Location = new System.Drawing.Point(18, 88);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(260, 25);
            this.lblTotal.TabIndex = 6;
            this.lblTotal.Text = "TOTAL A PAGAR: RD$ 0.00";
            //
            // pnlBotones
            //
            this.pnlBotones.BackColor = System.Drawing.Color.FromArgb(220, 226, 234);
            this.pnlBotones.Controls.Add(this.btnCalcular);
            this.pnlBotones.Controls.Add(this.btnLimpiar);
            this.pnlBotones.Controls.Add(this.btnSalir);
            this.pnlBotones.Location = new System.Drawing.Point(10, 485);
            this.pnlBotones.Name = "pnlBotones";
            this.pnlBotones.Size = new System.Drawing.Size(660, 60);
            this.pnlBotones.TabIndex = 6;
            //
            // btnCalcular
            //
            this.btnCalcular.Location = new System.Drawing.Point(90, 15);
            this.btnCalcular.Name = "btnCalcular";
            this.btnCalcular.Size = new System.Drawing.Size(130, 30);
            this.btnCalcular.TabIndex = 0;
            this.btnCalcular.Text = "Calcular";
            this.btnCalcular.UseVisualStyleBackColor = true;
            this.btnCalcular.Click += new System.EventHandler(this.btnCalcular_Click);
            //
            // btnLimpiar
            //
            this.btnLimpiar.Location = new System.Drawing.Point(265, 15);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(130, 30);
            this.btnLimpiar.TabIndex = 1;
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.UseVisualStyleBackColor = true;
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
            //
            // btnSalir
            //
            this.btnSalir.Location = new System.Drawing.Point(440, 15);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(130, 30);
            this.btnSalir.TabIndex = 2;
            this.btnSalir.Text = "Salir";
            this.btnSalir.UseVisualStyleBackColor = true;
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            //
            // FormInscripcion
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(680, 556);
            this.Controls.Add(this.pnlEncabezado);
            this.Controls.Add(this.grpCliente);
            this.Controls.Add(this.grpPlan);
            this.Controls.Add(this.grpServicios);
            this.Controls.Add(this.grpPago);
            this.Controls.Add(this.pnlResumen);
            this.Controls.Add(this.pnlBotones);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormInscripcion";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FitZona - Inscripción";
            this.pnlEncabezado.ResumeLayout(false);
            this.grpCliente.ResumeLayout(false);
            this.grpCliente.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudEdad)).EndInit();
            this.grpPlan.ResumeLayout(false);
            this.grpPlan.PerformLayout();
            this.grpServicios.ResumeLayout(false);
            this.grpServicios.PerformLayout();
            this.grpPago.ResumeLayout(false);
            this.grpPago.PerformLayout();
            this.pnlResumen.ResumeLayout(false);
            this.pnlResumen.PerformLayout();
            this.pnlBotones.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlEncabezado;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.GroupBox grpCliente;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.Label lblTelefono;
        private System.Windows.Forms.TextBox txtTelefono;
        private System.Windows.Forms.Label lblEdad;
        private System.Windows.Forms.NumericUpDown nudEdad;
        private System.Windows.Forms.GroupBox grpPlan;
        private System.Windows.Forms.RadioButton rbBasico;
        private System.Windows.Forms.RadioButton rbEstandar;
        private System.Windows.Forms.RadioButton rbPremium;
        private System.Windows.Forms.GroupBox grpServicios;
        private System.Windows.Forms.CheckBox chkEntrenador;
        private System.Windows.Forms.CheckBox chkCasillero;
        private System.Windows.Forms.CheckBox chkSpinning;
        private System.Windows.Forms.GroupBox grpPago;
        private System.Windows.Forms.RadioButton rbEfectivo;
        private System.Windows.Forms.RadioButton rbTarjeta;
        private System.Windows.Forms.RadioButton rbTransferencia;
        private System.Windows.Forms.Panel pnlResumen;
        private System.Windows.Forms.Label lblSubtotalTexto;
        private System.Windows.Forms.Label lblSubtotal;
        private System.Windows.Forms.Label lblDescuentoTexto;
        private System.Windows.Forms.Label lblDescuento;
        private System.Windows.Forms.Label lblRecargoTexto;
        private System.Windows.Forms.Label lblRecargo;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Panel pnlBotones;
        private System.Windows.Forms.Button btnCalcular;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.Button btnSalir;
    }
}
