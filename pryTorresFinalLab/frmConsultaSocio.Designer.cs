namespace pryTorresFinalLab
{
    partial class frmConsultaSocio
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
            this.lblSocio = new System.Windows.Forms.Label();
            this.lblDni = new System.Windows.Forms.Label();
            this.lblDomicilio = new System.Windows.Forms.Label();
            this.lblBarrio = new System.Windows.Forms.Label();
            this.lblActividad = new System.Windows.Forms.Label();
            this.lblDeuda = new System.Windows.Forms.Label();
            this.cbxSocio = new System.Windows.Forms.ComboBox();
            this.lblValorDni = new System.Windows.Forms.Label();
            this.lblValorDomicilio = new System.Windows.Forms.Label();
            this.lblValorBarrio = new System.Windows.Forms.Label();
            this.lblValorActividad = new System.Windows.Forms.Label();
            this.lblValorDeuda = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblSocio
            // 
            this.lblSocio.AutoSize = true;
            this.lblSocio.Location = new System.Drawing.Point(35, 34);
            this.lblSocio.Name = "lblSocio";
            this.lblSocio.Size = new System.Drawing.Size(37, 13);
            this.lblSocio.TabIndex = 0;
            this.lblSocio.Text = "Socio:";
            // 
            // lblDni
            // 
            this.lblDni.AutoSize = true;
            this.lblDni.Location = new System.Drawing.Point(35, 112);
            this.lblDni.Name = "lblDni";
            this.lblDni.Size = new System.Drawing.Size(29, 13);
            this.lblDni.TabIndex = 1;
            this.lblDni.Text = "DNI:";
            // 
            // lblDomicilio
            // 
            this.lblDomicilio.AutoSize = true;
            this.lblDomicilio.Location = new System.Drawing.Point(35, 152);
            this.lblDomicilio.Name = "lblDomicilio";
            this.lblDomicilio.Size = new System.Drawing.Size(52, 13);
            this.lblDomicilio.TabIndex = 2;
            this.lblDomicilio.Text = "Domicilio:";
            // 
            // lblBarrio
            // 
            this.lblBarrio.AutoSize = true;
            this.lblBarrio.Location = new System.Drawing.Point(35, 194);
            this.lblBarrio.Name = "lblBarrio";
            this.lblBarrio.Size = new System.Drawing.Size(37, 13);
            this.lblBarrio.TabIndex = 3;
            this.lblBarrio.Text = "Barrio:";
            // 
            // lblActividad
            // 
            this.lblActividad.AutoSize = true;
            this.lblActividad.Location = new System.Drawing.Point(35, 233);
            this.lblActividad.Name = "lblActividad";
            this.lblActividad.Size = new System.Drawing.Size(54, 13);
            this.lblActividad.TabIndex = 4;
            this.lblActividad.Text = "Actividad:";
            // 
            // lblDeuda
            // 
            this.lblDeuda.AutoSize = true;
            this.lblDeuda.Location = new System.Drawing.Point(35, 276);
            this.lblDeuda.Name = "lblDeuda";
            this.lblDeuda.Size = new System.Drawing.Size(42, 13);
            this.lblDeuda.TabIndex = 5;
            this.lblDeuda.Text = "Deuda:";
            // 
            // cbxSocio
            // 
            this.cbxSocio.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxSocio.FormattingEnabled = true;
            this.cbxSocio.Location = new System.Drawing.Point(164, 25);
            this.cbxSocio.Name = "cbxSocio";
            this.cbxSocio.Size = new System.Drawing.Size(121, 21);
            this.cbxSocio.TabIndex = 6;
            this.cbxSocio.SelectedIndexChanged += new System.EventHandler(this.cbxSocio_SelectedIndexChanged);
            // 
            // lblValorDni
            // 
            this.lblValorDni.AutoSize = true;
            this.lblValorDni.Location = new System.Drawing.Point(161, 112);
            this.lblValorDni.Name = "lblValorDni";
            this.lblValorDni.Size = new System.Drawing.Size(0, 13);
            this.lblValorDni.TabIndex = 7;
            // 
            // lblValorDomicilio
            // 
            this.lblValorDomicilio.AutoSize = true;
            this.lblValorDomicilio.Location = new System.Drawing.Point(161, 152);
            this.lblValorDomicilio.Name = "lblValorDomicilio";
            this.lblValorDomicilio.Size = new System.Drawing.Size(0, 13);
            this.lblValorDomicilio.TabIndex = 8;
            // 
            // lblValorBarrio
            // 
            this.lblValorBarrio.AutoSize = true;
            this.lblValorBarrio.Location = new System.Drawing.Point(161, 194);
            this.lblValorBarrio.Name = "lblValorBarrio";
            this.lblValorBarrio.Size = new System.Drawing.Size(0, 13);
            this.lblValorBarrio.TabIndex = 9;
            // 
            // lblValorActividad
            // 
            this.lblValorActividad.AutoSize = true;
            this.lblValorActividad.Location = new System.Drawing.Point(161, 233);
            this.lblValorActividad.Name = "lblValorActividad";
            this.lblValorActividad.Size = new System.Drawing.Size(0, 13);
            this.lblValorActividad.TabIndex = 10;
            // 
            // lblValorDeuda
            // 
            this.lblValorDeuda.AutoSize = true;
            this.lblValorDeuda.Location = new System.Drawing.Point(161, 276);
            this.lblValorDeuda.Name = "lblValorDeuda";
            this.lblValorDeuda.Size = new System.Drawing.Size(0, 13);
            this.lblValorDeuda.TabIndex = 11;
            // 
            // frmConsultaSocio
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(526, 324);
            this.Controls.Add(this.lblValorDeuda);
            this.Controls.Add(this.lblValorActividad);
            this.Controls.Add(this.lblValorBarrio);
            this.Controls.Add(this.lblValorDomicilio);
            this.Controls.Add(this.lblValorDni);
            this.Controls.Add(this.cbxSocio);
            this.Controls.Add(this.lblDeuda);
            this.Controls.Add(this.lblActividad);
            this.Controls.Add(this.lblBarrio);
            this.Controls.Add(this.lblDomicilio);
            this.Controls.Add(this.lblDni);
            this.Controls.Add(this.lblSocio);
            this.Name = "frmConsultaSocio";
            this.Text = "Consulta de un socio";
            this.Load += new System.EventHandler(this.frmConsultaSocio_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblSocio;
        private System.Windows.Forms.Label lblDni;
        private System.Windows.Forms.Label lblDomicilio;
        private System.Windows.Forms.Label lblBarrio;
        private System.Windows.Forms.Label lblActividad;
        private System.Windows.Forms.Label lblDeuda;
        private System.Windows.Forms.ComboBox cbxSocio;
        private System.Windows.Forms.Label lblValorDni;
        private System.Windows.Forms.Label lblValorDomicilio;
        private System.Windows.Forms.Label lblValorBarrio;
        private System.Windows.Forms.Label lblValorActividad;
        private System.Windows.Forms.Label lblValorDeuda;
    }
}