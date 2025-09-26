namespace IndumentariaApp
{
    partial class frm1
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

        #region Código generado por el Diseñador de Windows Forms

        private void InitializeComponent()
        {
            this.groupBoxIndumentaria = new System.Windows.Forms.GroupBox();
            this.chkCamisa = new System.Windows.Forms.CheckBox();
            this.chkRemera = new System.Windows.Forms.CheckBox();
            this.chkPantalon = new System.Windows.Forms.CheckBox();
            this.chkCampera = new System.Windows.Forms.CheckBox();
            this.chkZapatillas = new System.Windows.Forms.CheckBox();
            this.labelTotal = new System.Windows.Forms.Label();
            this.txtTotal = new System.Windows.Forms.TextBox();
            this.buttonCalcular = new System.Windows.Forms.Button();

            this.groupBoxIndumentaria.SuspendLayout();
            this.SuspendLayout();

            // 
            // groupBoxIndumentaria
            // 
            this.groupBoxIndumentaria.BackColor = System.Drawing.Color.LightYellow;
            this.groupBoxIndumentaria.Controls.Add(this.chkCamisa);
            this.groupBoxIndumentaria.Controls.Add(this.chkRemera);
            this.groupBoxIndumentaria.Controls.Add(this.chkPantalon);
            this.groupBoxIndumentaria.Controls.Add(this.chkCampera);
            this.groupBoxIndumentaria.Controls.Add(this.chkZapatillas);
            this.groupBoxIndumentaria.Location = new System.Drawing.Point(12, 12);
            this.groupBoxIndumentaria.Name = "groupBoxIndumentaria";
            this.groupBoxIndumentaria.Size = new System.Drawing.Size(330, 170);
            this.groupBoxIndumentaria.TabIndex = 0;
            this.groupBoxIndumentaria.TabStop = false;
            this.groupBoxIndumentaria.Text = "Indumentaria";

            // 
            // chkCamisa
            // 
            this.chkCamisa.AutoSize = true;
            this.chkCamisa.Location = new System.Drawing.Point(20, 25);
            this.chkCamisa.Name = "chkCamisa";
            this.chkCamisa.Size = new System.Drawing.Size(131, 21);
            this.chkCamisa.TabIndex = 0;
            this.chkCamisa.Text = "Camisa  --> $30000";
            this.chkCamisa.UseVisualStyleBackColor = true;

            // 
            // chkRemera
            // 
            this.chkRemera.AutoSize = true;
            this.chkRemera.Location = new System.Drawing.Point(20, 55);
            this.chkRemera.Name = "chkRemera";
            this.chkRemera.Size = new System.Drawing.Size(131, 21);
            this.chkRemera.TabIndex = 1;
            this.chkRemera.Text = "Remera  --> $10000";
            this.chkRemera.UseVisualStyleBackColor = true;

            // 
            // chkPantalon
            // 
            this.chkPantalon.AutoSize = true;
            this.chkPantalon.Location = new System.Drawing.Point(20, 85);
            this.chkPantalon.Name = "chkPantalon";
            this.chkPantalon.Size = new System.Drawing.Size(137, 21);
            this.chkPantalon.TabIndex = 2;
            this.chkPantalon.Text = "Pantalón  --> $15000";
            this.chkPantalon.UseVisualStyleBackColor = true;

            // 
            // chkCampera
            // 
            this.chkCampera.AutoSize = true;
            this.chkCampera.Location = new System.Drawing.Point(20, 115);
            this.chkCampera.Name = "chkCampera";
            this.chkCampera.Size = new System.Drawing.Size(137, 21);
            this.chkCampera.TabIndex = 3;
            this.chkCampera.Text = "Campera  --> $50000";
            this.chkCampera.UseVisualStyleBackColor = true;

            // 
            // chkZapatillas
            // 
            this.chkZapatillas.AutoSize = true;
            this.chkZapatillas.Location = new System.Drawing.Point(20, 145);
            this.chkZapatillas.Name = "chkZapatillas";
            this.chkZapatillas.Size = new System.Drawing.Size(142, 21);
            this.chkZapatillas.TabIndex = 4;
            this.chkZapatillas.Text = "Zapatillas  --> $20000";
            this.chkZapatillas.UseVisualStyleBackColor = true;

            // 
            // labelTotal
            // 
            this.labelTotal.AutoSize = true;
            this.labelTotal.Location = new System.Drawing.Point(12, 195);
            this.labelTotal.Name = "labelTotal";
            this.labelTotal.Size = new System.Drawing.Size(40, 17);
            this.labelTotal.TabIndex = 5;
            this.labelTotal.Text = "TOTAL";

            // 
            // txtTotal
            // 
            this.txtTotal.Location = new System.Drawing.Point(60, 190);
            this.txtTotal.Name = "txtTotal";
            this.txtTotal.ReadOnly = true;
            this.txtTotal.Size = new System.Drawing.Size(100, 22);
            this.txtTotal.TabIndex = 6;

            // 
            // buttonCalcular
            // 
            this.buttonCalcular.Location = new System.Drawing.Point(180, 185);
            this.buttonCalcular.Name = "buttonCalcular";
            this.buttonCalcular.Size = new System.Drawing.Size(75, 30);
            this.buttonCalcular.TabIndex = 7;
            this.buttonCalcular.Text = "Calcular";
            this.buttonCalcular.UseVisualStyleBackColor = true;
            this.buttonCalcular.Click += new System.EventHandler(this.buttonCalcular_Click);

            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(355, 230);
            this.Controls.Add(this.groupBoxIndumentaria);
            this.Controls.Add(this.labelTotal);
            this.Controls.Add(this.txtTotal);
            this.Controls.Add(this.buttonCalcular);
            this.Name = "Form1";
            this.Text = "Indumentaria";

            this.groupBoxIndumentaria.ResumeLayout(false);
            this.groupBoxIndumentaria.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.GroupBox groupBoxIndumentaria;
        private System.Windows.Forms.CheckBox chkCamisa;
        private System.Windows.Forms.CheckBox chkRemera;
        private System.Windows.Forms.CheckBox chkPantalon;
        private System.Windows.Forms.CheckBox chkCampera;
        private System.Windows.Forms.CheckBox chkZapatillas;
        private System.Windows.Forms.Label labelTotal;
        private System.Windows.Forms.TextBox txtTotal;
        private System.Windows.Forms.Button buttonCalcular;
    }
}
