namespace ModuloAdicional
{
	// Token: 0x0200000E RID: 14
	public partial class FrmAlertaDePanico : global::System.Windows.Forms.Form
	{
		// Token: 0x060001C6 RID: 454 RVA: 0x00021200 File Offset: 0x0001F600
		[global::System.Diagnostics.DebuggerNonUserCode]
		protected override void Dispose(bool disposing)
		{
			try
			{
				bool flag = disposing && this.components != null;
				if (flag)
				{
					this.components.Dispose();
				}
			}
			finally
			{
				base.Dispose(disposing);
			}
		}

		// Token: 0x060001C7 RID: 455 RVA: 0x00021250 File Offset: 0x0001F650
		[global::System.Diagnostics.DebuggerStepThrough]
		private void InitializeComponent()
		{
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::ModuloAdicional.FrmAlertaDePanico));
			this.Panel1 = new global::System.Windows.Forms.Panel();
			this.PictureBox1 = new global::System.Windows.Forms.PictureBox();
			this.Label1 = new global::System.Windows.Forms.Label();
			this.Label2 = new global::System.Windows.Forms.Label();
			this.Label3 = new global::System.Windows.Forms.Label();
			this.Label4 = new global::System.Windows.Forms.Label();
			this.Label5 = new global::System.Windows.Forms.Label();
			this.BtnParametros = new global::System.Windows.Forms.Button();
			this.btnVenta = new global::System.Windows.Forms.Button();
			this.Button1 = new global::System.Windows.Forms.Button();
			this.Panel1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.PictureBox1).BeginInit();
			base.SuspendLayout();
			this.Panel1.BackColor = global::System.Drawing.SystemColors.ActiveCaption;
			this.Panel1.Controls.Add(this.PictureBox1);
			this.Panel1.Controls.Add(this.Label1);
			this.Panel1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.Panel1.Location = new global::System.Drawing.Point(0, 0);
			this.Panel1.Name = "Panel1";
			this.Panel1.Size = new global::System.Drawing.Size(1040, 64);
			this.Panel1.TabIndex = 0;
			this.PictureBox1.Anchor = global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right;
			this.PictureBox1.Cursor = global::System.Windows.Forms.Cursors.Hand;
			this.PictureBox1.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("PictureBox1.Image");
			this.PictureBox1.Location = new global::System.Drawing.Point(983, 9);
			this.PictureBox1.Name = "PictureBox1";
			this.PictureBox1.Size = new global::System.Drawing.Size(45, 45);
			this.PictureBox1.SizeMode = global::System.Windows.Forms.PictureBoxSizeMode.Zoom;
			this.PictureBox1.TabIndex = 129;
			this.PictureBox1.TabStop = false;
			this.Label1.AutoSize = true;
			this.Label1.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 12f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Label1.Location = new global::System.Drawing.Point(12, 9);
			this.Label1.Name = "Label1";
			this.Label1.Size = new global::System.Drawing.Size(397, 37);
			this.Label1.TabIndex = 0;
			this.Label1.Text = "Opciones de Emergencia";
			this.Label2.AutoSize = true;
			this.Label2.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Label2.Location = new global::System.Drawing.Point(12, 76);
			this.Label2.Name = "Label2";
			this.Label2.Size = new global::System.Drawing.Size(501, 29);
			this.Label2.TabIndex = 1;
			this.Label2.Text = "Eliminar parametros del Gestor POS";
			this.Label3.AutoSize = true;
			this.Label3.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Label3.Location = new global::System.Drawing.Point(12, 185);
			this.Label3.Name = "Label3";
			this.Label3.Size = new global::System.Drawing.Size(844, 29);
			this.Label3.TabIndex = 2;
			this.Label3.Text = "Eliminar toda la venta del Software para Restaurante - Turnos Cerrados\r\n";
			this.Label4.AutoSize = true;
			this.Label4.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Label4.Location = new global::System.Drawing.Point(14, 276);
			this.Label4.Name = "Label4";
			this.Label4.Size = new global::System.Drawing.Size(0, 29);
			this.Label4.TabIndex = 3;
			this.Label5.Anchor = global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right;
			this.Label5.AutoSize = true;
			this.Label5.Location = new global::System.Drawing.Point(741, 76);
			this.Label5.Name = "Label5";
			this.Label5.Size = new global::System.Drawing.Size(287, 25);
			this.Label5.TabIndex = 4;
			this.Label5.Text = "*Este proceso es irreversible";
			this.BtnParametros.Cursor = global::System.Windows.Forms.Cursors.Hand;
			this.BtnParametros.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.BtnParametros.Location = new global::System.Drawing.Point(19, 110);
			this.BtnParametros.Name = "BtnParametros";
			this.BtnParametros.Size = new global::System.Drawing.Size(210, 53);
			this.BtnParametros.TabIndex = 5;
			this.BtnParametros.Text = "Aplicar";
			this.BtnParametros.UseVisualStyleBackColor = true;
			this.btnVenta.Cursor = global::System.Windows.Forms.Cursors.Hand;
			this.btnVenta.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.btnVenta.Location = new global::System.Drawing.Point(17, 222);
			this.btnVenta.Name = "btnVenta";
			this.btnVenta.Size = new global::System.Drawing.Size(210, 53);
			this.btnVenta.TabIndex = 6;
			this.btnVenta.Text = "Aplicar";
			this.btnVenta.UseVisualStyleBackColor = true;
			this.Button1.Cursor = global::System.Windows.Forms.Cursors.Hand;
			this.Button1.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Button1.Location = new global::System.Drawing.Point(869, 130);
			this.Button1.Name = "Button1";
			this.Button1.Size = new global::System.Drawing.Size(44, 53);
			this.Button1.TabIndex = 8;
			this.Button1.Text = "Aplicar";
			this.Button1.UseVisualStyleBackColor = true;
			this.Button1.Visible = false;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(12f, 25f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(1040, 293);
			base.Controls.Add(this.Button1);
			base.Controls.Add(this.btnVenta);
			base.Controls.Add(this.BtnParametros);
			base.Controls.Add(this.Label5);
			base.Controls.Add(this.Label4);
			base.Controls.Add(this.Label3);
			base.Controls.Add(this.Label2);
			base.Controls.Add(this.Panel1);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.None;
			base.Name = "FrmAlertaDePanico";
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Alerta de pánico";
			this.Panel1.ResumeLayout(false);
			this.Panel1.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.PictureBox1).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x040000BE RID: 190
		private global::System.ComponentModel.IContainer components;
	}
}


