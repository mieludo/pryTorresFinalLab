namespace pryTorresFinalLab
{
    partial class frmMenu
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
            this.mnuMenu = new System.Windows.Forms.MenuStrip();
            this.mnuSistema = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSalir = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSocios = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuAgregarSocio = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuBuscarSocio = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuConsultaSocio = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuListadoSocios = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuListadoDeudores = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuListadoActividad = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuListadoBarrio = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuMenu.SuspendLayout();
            this.SuspendLayout();
            // 
            // mnuMenu
            // 
            this.mnuMenu.BackColor = System.Drawing.Color.Khaki;
            this.mnuMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuSistema,
            this.mnuSocios});
            this.mnuMenu.Location = new System.Drawing.Point(0, 0);
            this.mnuMenu.Name = "mnuMenu";
            this.mnuMenu.Size = new System.Drawing.Size(694, 24);
            this.mnuMenu.TabIndex = 0;
            this.mnuMenu.Text = "menuStrip1";
            // 
            // mnuSistema
            // 
            this.mnuSistema.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuSalir});
            this.mnuSistema.Name = "mnuSistema";
            this.mnuSistema.Size = new System.Drawing.Size(60, 20);
            this.mnuSistema.Text = "Sistema";
            // 
            // mnuSalir
            // 
            this.mnuSalir.Name = "mnuSalir";
            this.mnuSalir.Size = new System.Drawing.Size(96, 22);
            this.mnuSalir.Text = "Salir";
            this.mnuSalir.Click += new System.EventHandler(this.mnuSalir_Click);
            // 
            // mnuSocios
            // 
            this.mnuSocios.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuAgregarSocio,
            this.mnuBuscarSocio,
            this.mnuConsultaSocio,
            this.mnuListadoSocios,
            this.mnuListadoDeudores,
            this.mnuListadoActividad,
            this.mnuListadoBarrio});
            this.mnuSocios.Name = "mnuSocios";
            this.mnuSocios.Size = new System.Drawing.Size(53, 20);
            this.mnuSocios.Text = "Socios";
            // 
            // mnuAgregarSocio
            // 
            this.mnuAgregarSocio.Name = "mnuAgregarSocio";
            this.mnuAgregarSocio.Size = new System.Drawing.Size(254, 22);
            this.mnuAgregarSocio.Text = "Agregar nuevos socios";
            this.mnuAgregarSocio.Click += new System.EventHandler(this.mnuAgregarSocio_Click);
            // 
            // mnuBuscarSocio
            // 
            this.mnuBuscarSocio.Name = "mnuBuscarSocio";
            this.mnuBuscarSocio.Size = new System.Drawing.Size(254, 22);
            this.mnuBuscarSocio.Text = "Buscar socio";
            this.mnuBuscarSocio.Click += new System.EventHandler(this.mnuBuscarSocio_Click);
            // 
            // mnuConsultaSocio
            // 
            this.mnuConsultaSocio.Name = "mnuConsultaSocio";
            this.mnuConsultaSocio.Size = new System.Drawing.Size(254, 22);
            this.mnuConsultaSocio.Text = "Consulta de un socio";
            this.mnuConsultaSocio.Click += new System.EventHandler(this.mnuConsultaSocio_Click);
            // 
            // mnuListadoSocios
            // 
            this.mnuListadoSocios.Name = "mnuListadoSocios";
            this.mnuListadoSocios.Size = new System.Drawing.Size(254, 22);
            this.mnuListadoSocios.Text = "Listado de todos los socios";
            this.mnuListadoSocios.Click += new System.EventHandler(this.mnuListadoSocios_Click);
            // 
            // mnuListadoDeudores
            // 
            this.mnuListadoDeudores.Name = "mnuListadoDeudores";
            this.mnuListadoDeudores.Size = new System.Drawing.Size(254, 22);
            this.mnuListadoDeudores.Text = "Listado de socios deudores";
            this.mnuListadoDeudores.Click += new System.EventHandler(this.mnuListadoDeudores_Click);
            // 
            // mnuListadoActividad
            // 
            this.mnuListadoActividad.Name = "mnuListadoActividad";
            this.mnuListadoActividad.Size = new System.Drawing.Size(254, 22);
            this.mnuListadoActividad.Text = "Listado de socios de una actividad";
            this.mnuListadoActividad.Click += new System.EventHandler(this.mnuListadoActividad_Click);
            // 
            // mnuListadoBarrio
            // 
            this.mnuListadoBarrio.Name = "mnuListadoBarrio";
            this.mnuListadoBarrio.Size = new System.Drawing.Size(254, 22);
            this.mnuListadoBarrio.Text = "Listado de socios de un barrio";
            this.mnuListadoBarrio.Click += new System.EventHandler(this.mnuListadoBarrio_Click);
            // 
            // frmMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(694, 450);
            this.Controls.Add(this.mnuMenu);
            this.MainMenuStrip = this.mnuMenu;
            this.Name = "frmMenu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Menu";
            this.mnuMenu.ResumeLayout(false);
            this.mnuMenu.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip mnuMenu;
        private System.Windows.Forms.ToolStripMenuItem mnuSistema;
        private System.Windows.Forms.ToolStripMenuItem mnuSalir;
        private System.Windows.Forms.ToolStripMenuItem mnuSocios;
        private System.Windows.Forms.ToolStripMenuItem mnuAgregarSocio;
        private System.Windows.Forms.ToolStripMenuItem mnuBuscarSocio;
        private System.Windows.Forms.ToolStripMenuItem mnuConsultaSocio;
        private System.Windows.Forms.ToolStripMenuItem mnuListadoSocios;
        private System.Windows.Forms.ToolStripMenuItem mnuListadoDeudores;
        private System.Windows.Forms.ToolStripMenuItem mnuListadoActividad;
        private System.Windows.Forms.ToolStripMenuItem mnuListadoBarrio;
    }
}

