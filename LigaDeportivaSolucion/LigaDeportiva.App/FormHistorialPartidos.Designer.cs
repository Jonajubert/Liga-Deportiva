namespace LigaDeportiva.App
{
    partial class FormHistorialPartidos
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
            this.dgvHistorial = new System.Windows.Forms.DataGridView();
            this.Volver = new System.Windows.Forms.Button();
            this.txtFormaciones = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHistorial)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvHistorial
            // 
            this.dgvHistorial.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvHistorial.Location = new System.Drawing.Point(12, 110);
            this.dgvHistorial.Name = "dgvHistorial";
            this.dgvHistorial.Size = new System.Drawing.Size(764, 150);
            this.dgvHistorial.TabIndex = 0;
            this.dgvHistorial.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvHistorial_CellContentClick);
            // 
            // Volver
            // 
            this.Volver.Location = new System.Drawing.Point(656, 43);
            this.Volver.Name = "Volver";
            this.Volver.Size = new System.Drawing.Size(101, 43);
            this.Volver.TabIndex = 2;
            this.Volver.Text = "Volver";
            this.Volver.UseVisualStyleBackColor = true;
            this.Volver.Click += new System.EventHandler(this.Volver_Click_1);
            // 
            // txtFormaciones
            // 
            this.txtFormaciones.Location = new System.Drawing.Point(790, 34);
            this.txtFormaciones.Multiline = true;
            this.txtFormaciones.Name = "txtFormaciones";
            this.txtFormaciones.ReadOnly = true;
            this.txtFormaciones.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtFormaciones.Size = new System.Drawing.Size(247, 404);
            this.txtFormaciones.TabIndex = 3;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 27.75F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label1.Location = new System.Drawing.Point(295, 34);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(161, 42);
            this.label1.TabIndex = 4;
            this.label1.Text = "Historial";
            // 
            // FormHistorialPartidos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1049, 450);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtFormaciones);
            this.Controls.Add(this.Volver);
            this.Controls.Add(this.dgvHistorial);
            this.Name = "FormHistorialPartidos";
            this.Text = "FormHistorialPartidos";
            this.Load += new System.EventHandler(this.FormHistorialPartidos_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvHistorial)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvHistorial;
        private System.Windows.Forms.Button Volver;
        private System.Windows.Forms.TextBox txtFormaciones;
        private System.Windows.Forms.Label label1;
    }
}