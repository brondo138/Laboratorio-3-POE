namespace Laboratorio3Inventario.Forms
{
    partial class frmRegistrarProductoCmd
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnGuardarCambios = new System.Windows.Forms.Button();
            this.txtNombreCmd = new System.Windows.Forms.TextBox();
            this.lblNombreCmd = new System.Windows.Forms.Label();
            this.txtStockMinimoCmd = new System.Windows.Forms.TextBox();
            this.lblCodigoCmd = new System.Windows.Forms.Label();
            this.txtCantidadCmd = new System.Windows.Forms.TextBox();
            this.lblCategoriaCmd = new System.Windows.Forms.Label();
            this.txtPrecioUnitarioCmd = new System.Windows.Forms.TextBox();
            this.lblPrecioUnitarioCmd = new System.Windows.Forms.Label();
            this.txtCategoriaCmd = new System.Windows.Forms.TextBox();
            this.lblCantidadCmd = new System.Windows.Forms.Label();
            this.txtCodigoCmd = new System.Windows.Forms.TextBox();
            this.lblStockMinimoCmd = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnGuardarCambios
            // 
            this.btnGuardarCambios.Location = new System.Drawing.Point(155, 575);
            this.btnGuardarCambios.Name = "btnGuardarCambios";
            this.btnGuardarCambios.Size = new System.Drawing.Size(195, 61);
            this.btnGuardarCambios.TabIndex = 25;
            this.btnGuardarCambios.Text = "Guardar";
            this.btnGuardarCambios.UseVisualStyleBackColor = true;
            this.btnGuardarCambios.Click += new System.EventHandler(this.btnGuardarCambios_Click);
            // 
            // txtNombreCmd
            // 
            this.txtNombreCmd.Location = new System.Drawing.Point(270, 47);
            this.txtNombreCmd.Name = "txtNombreCmd";
            this.txtNombreCmd.Size = new System.Drawing.Size(200, 31);
            this.txtNombreCmd.TabIndex = 19;
            // 
            // lblNombreCmd
            // 
            this.lblNombreCmd.AutoSize = true;
            this.lblNombreCmd.Location = new System.Drawing.Point(66, 50);
            this.lblNombreCmd.Name = "lblNombreCmd";
            this.lblNombreCmd.Size = new System.Drawing.Size(93, 25);
            this.lblNombreCmd.TabIndex = 13;
            this.lblNombreCmd.Text = "Nombre:";
            // 
            // txtStockMinimoCmd
            // 
            this.txtStockMinimoCmd.Location = new System.Drawing.Point(270, 464);
            this.txtStockMinimoCmd.Name = "txtStockMinimoCmd";
            this.txtStockMinimoCmd.Size = new System.Drawing.Size(200, 31);
            this.txtStockMinimoCmd.TabIndex = 24;
            this.txtStockMinimoCmd.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.SoloEnteros_KeyPress);
            // 
            // lblCodigoCmd
            // 
            this.lblCodigoCmd.AutoSize = true;
            this.lblCodigoCmd.Location = new System.Drawing.Point(66, 131);
            this.lblCodigoCmd.Name = "lblCodigoCmd";
            this.lblCodigoCmd.Size = new System.Drawing.Size(86, 25);
            this.lblCodigoCmd.TabIndex = 14;
            this.lblCodigoCmd.Text = "Codigo:";
            // 
            // txtCantidadCmd
            // 
            this.txtCantidadCmd.Location = new System.Drawing.Point(270, 372);
            this.txtCantidadCmd.Name = "txtCantidadCmd";
            this.txtCantidadCmd.Size = new System.Drawing.Size(200, 31);
            this.txtCantidadCmd.TabIndex = 23;
            this.txtCantidadCmd.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.SoloEnteros_KeyPress);
            // 
            // lblCategoriaCmd
            // 
            this.lblCategoriaCmd.AutoSize = true;
            this.lblCategoriaCmd.Location = new System.Drawing.Point(66, 222);
            this.lblCategoriaCmd.Name = "lblCategoriaCmd";
            this.lblCategoriaCmd.Size = new System.Drawing.Size(111, 25);
            this.lblCategoriaCmd.TabIndex = 15;
            this.lblCategoriaCmd.Text = "Categoria:";
            // 
            // txtPrecioUnitarioCmd
            // 
            this.txtPrecioUnitarioCmd.Location = new System.Drawing.Point(270, 294);
            this.txtPrecioUnitarioCmd.Name = "txtPrecioUnitarioCmd";
            this.txtPrecioUnitarioCmd.Size = new System.Drawing.Size(200, 31);
            this.txtPrecioUnitarioCmd.TabIndex = 22;
            this.txtPrecioUnitarioCmd.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.SoloDecimal_KeyPress);
            // 
            // lblPrecioUnitarioCmd
            // 
            this.lblPrecioUnitarioCmd.AutoSize = true;
            this.lblPrecioUnitarioCmd.Location = new System.Drawing.Point(66, 300);
            this.lblPrecioUnitarioCmd.Name = "lblPrecioUnitarioCmd";
            this.lblPrecioUnitarioCmd.Size = new System.Drawing.Size(153, 25);
            this.lblPrecioUnitarioCmd.TabIndex = 16;
            this.lblPrecioUnitarioCmd.Text = "Precio Unitario";
            // 
            // txtCategoriaCmd
            // 
            this.txtCategoriaCmd.Location = new System.Drawing.Point(270, 216);
            this.txtCategoriaCmd.Name = "txtCategoriaCmd";
            this.txtCategoriaCmd.Size = new System.Drawing.Size(200, 31);
            this.txtCategoriaCmd.TabIndex = 21;
            // 
            // lblCantidadCmd
            // 
            this.lblCantidadCmd.AutoSize = true;
            this.lblCantidadCmd.Location = new System.Drawing.Point(66, 375);
            this.lblCantidadCmd.Name = "lblCantidadCmd";
            this.lblCantidadCmd.Size = new System.Drawing.Size(98, 25);
            this.lblCantidadCmd.TabIndex = 17;
            this.lblCantidadCmd.Text = "Cantidad";
            // 
            // txtCodigoCmd
            // 
            this.txtCodigoCmd.Location = new System.Drawing.Point(270, 125);
            this.txtCodigoCmd.Name = "txtCodigoCmd";
            this.txtCodigoCmd.Size = new System.Drawing.Size(200, 31);
            this.txtCodigoCmd.TabIndex = 20;
            // 
            // lblStockMinimoCmd
            // 
            this.lblStockMinimoCmd.AutoSize = true;
            this.lblStockMinimoCmd.Location = new System.Drawing.Point(66, 464);
            this.lblStockMinimoCmd.Name = "lblStockMinimoCmd";
            this.lblStockMinimoCmd.Size = new System.Drawing.Size(147, 25);
            this.lblStockMinimoCmd.TabIndex = 18;
            this.lblStockMinimoCmd.Text = "Stock Minimo:";
            // 
            // frmRegistrarProductoCmd
            // 
            this.AcceptButton = this.btnGuardarCambios;
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(545, 672);
            this.Controls.Add(this.btnGuardarCambios);
            this.Controls.Add(this.txtNombreCmd);
            this.Controls.Add(this.lblNombreCmd);
            this.Controls.Add(this.txtStockMinimoCmd);
            this.Controls.Add(this.lblCodigoCmd);
            this.Controls.Add(this.txtCantidadCmd);
            this.Controls.Add(this.lblCategoriaCmd);
            this.Controls.Add(this.txtPrecioUnitarioCmd);
            this.Controls.Add(this.lblPrecioUnitarioCmd);
            this.Controls.Add(this.txtCategoriaCmd);
            this.Controls.Add(this.lblCantidadCmd);
            this.Controls.Add(this.txtCodigoCmd);
            this.Controls.Add(this.lblStockMinimoCmd);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmRegistrarProductoCmd";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Editar Producto";
            this.Load += new System.EventHandler(this.frmRegistrarProductoCmd_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnGuardarCambios;
        private System.Windows.Forms.TextBox txtNombreCmd;
        private System.Windows.Forms.Label lblNombreCmd;
        private System.Windows.Forms.TextBox txtStockMinimoCmd;
        private System.Windows.Forms.Label lblCodigoCmd;
        private System.Windows.Forms.TextBox txtCantidadCmd;
        private System.Windows.Forms.Label lblCategoriaCmd;
        private System.Windows.Forms.TextBox txtPrecioUnitarioCmd;
        private System.Windows.Forms.Label lblPrecioUnitarioCmd;
        private System.Windows.Forms.TextBox txtCategoriaCmd;
        private System.Windows.Forms.Label lblCantidadCmd;
        private System.Windows.Forms.TextBox txtCodigoCmd;
        private System.Windows.Forms.Label lblStockMinimoCmd;
    }
}