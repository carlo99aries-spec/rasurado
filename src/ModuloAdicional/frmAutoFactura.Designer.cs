namespace ModuloAdicional
{
	// Token: 0x02000010 RID: 16
	public partial class frmAutoFactura : global::System.Windows.Forms.Form
	{
		// Token: 0x06000209 RID: 521 RVA: 0x00023320 File Offset: 0x00021720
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

		// Token: 0x0600020A RID: 522 RVA: 0x00023370 File Offset: 0x00021770
		[global::System.Diagnostics.DebuggerStepThrough]
		private void InitializeComponent()
		{
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::ModuloAdicional.frmAutoFactura));
			this.Panel1 = new global::System.Windows.Forms.Panel();
			this.PictureBox1 = new global::System.Windows.Forms.PictureBox();
			this.lblEstado = new global::System.Windows.Forms.Label();
			this.Label1 = new global::System.Windows.Forms.Label();
			this.Panel2 = new global::System.Windows.Forms.Panel();
			this.Panel4 = new global::System.Windows.Forms.Panel();
			this.Label2 = new global::System.Windows.Forms.Label();
			this.btnActivar = new global::System.Windows.Forms.Button();
			this.btnDescativar = new global::System.Windows.Forms.Button();
			this.Panel3 = new global::System.Windows.Forms.Panel();
			this.lblAutoFacturaActivo = new global::System.Windows.Forms.Label();
			this.lblAutoFacturaDesactivado = new global::System.Windows.Forms.Label();
			this.Panel5 = new global::System.Windows.Forms.Panel();
			this.Panel1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.PictureBox1).BeginInit();
			this.Panel2.SuspendLayout();
			this.Panel4.SuspendLayout();
			this.Panel3.SuspendLayout();
			this.Panel5.SuspendLayout();
			base.SuspendLayout();
			this.Panel1.BackColor = global::System.Drawing.SystemColors.ActiveCaption;
			this.Panel1.Controls.Add(this.PictureBox1);
			this.Panel1.Controls.Add(this.lblEstado);
			this.Panel1.Controls.Add(this.Label1);
			this.Panel1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.Panel1.Location = new global::System.Drawing.Point(0, 0);
			this.Panel1.Margin = new global::System.Windows.Forms.Padding(2, 2, 2, 2);
			this.Panel1.Name = "Panel1";
			this.Panel1.Size = new global::System.Drawing.Size(439, 27);
			this.Panel1.TabIndex = 0;
			this.PictureBox1.Anchor = global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right;
			this.PictureBox1.Cursor = global::System.Windows.Forms.Cursors.Hand;
			this.PictureBox1.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("PictureBox1.Image");
			this.PictureBox1.Location = new global::System.Drawing.Point(415, 2);
			this.PictureBox1.Margin = new global::System.Windows.Forms.Padding(2, 2, 2, 2);
			this.PictureBox1.Name = "PictureBox1";
			this.PictureBox1.Size = new global::System.Drawing.Size(22, 23);
			this.PictureBox1.SizeMode = global::System.Windows.Forms.PictureBoxSizeMode.Zoom;
			this.PictureBox1.TabIndex = 128;
			this.PictureBox1.TabStop = false;
			this.lblEstado.AutoSize = true;
			this.lblEstado.Location = new global::System.Drawing.Point(436, 0);
			this.lblEstado.Margin = new global::System.Windows.Forms.Padding(2, 0, 2, 0);
			this.lblEstado.Name = "lblEstado";
			this.lblEstado.Size = new global::System.Drawing.Size(39, 13);
			this.lblEstado.TabIndex = 4;
			this.lblEstado.Text = "Label2";
			this.lblEstado.Visible = false;
			this.Label1.AutoSize = true;
			this.Label1.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Label1.Location = new global::System.Drawing.Point(6, 7);
			this.Label1.Margin = new global::System.Windows.Forms.Padding(2, 0, 2, 0);
			this.Label1.Name = "Label1";
			this.Label1.Size = new global::System.Drawing.Size(251, 17);
			this.Label1.TabIndex = 0;
			this.Label1.Text = "Activa o Desactiva - AutoFactura ";
			this.Panel2.Controls.Add(this.Panel4);
			this.Panel2.Controls.Add(this.Panel3);
			this.Panel2.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.Panel2.Location = new global::System.Drawing.Point(0, 27);
			this.Panel2.Margin = new global::System.Windows.Forms.Padding(2, 2, 2, 2);
			this.Panel2.Name = "Panel2";
			this.Panel2.Size = new global::System.Drawing.Size(439, 146);
			this.Panel2.TabIndex = 1;
			this.Panel4.BackColor = global::System.Drawing.SystemColors.InactiveCaption;
			this.Panel4.Controls.Add(this.Panel5);
			this.Panel4.Controls.Add(this.Label2);
			this.Panel4.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.Panel4.Location = new global::System.Drawing.Point(0, 30);
			this.Panel4.Margin = new global::System.Windows.Forms.Padding(2, 2, 2, 2);
			this.Panel4.Name = "Panel4";
			this.Panel4.Size = new global::System.Drawing.Size(439, 116);
			this.Panel4.TabIndex = 6;
			this.Label2.AutoSize = true;
			this.Label2.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 6.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Label2.ForeColor = global::System.Drawing.Color.Red;
			this.Label2.Location = new global::System.Drawing.Point(7, 11);
			this.Label2.Margin = new global::System.Windows.Forms.Padding(2, 0, 2, 0);
			this.Label2.Name = "Label2";
			this.Label2.Size = new global::System.Drawing.Size(409, 48);
			this.Label2.TabIndex = 4;
			this.Label2.Text = componentResourceManager.GetString("Label2.Text");
			this.btnActivar.BackColor = global::System.Drawing.Color.DarkGreen;
			this.btnActivar.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.btnActivar.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.btnActivar.ForeColor = global::System.Drawing.Color.White;
			this.btnActivar.Location = new global::System.Drawing.Point(0, 0);
			this.btnActivar.Margin = new global::System.Windows.Forms.Padding(2, 2, 2, 2);
			this.btnActivar.Name = "btnActivar";
			this.btnActivar.Size = new global::System.Drawing.Size(106, 43);
			this.btnActivar.TabIndex = 2;
			this.btnActivar.Text = "Activar";
			this.btnActivar.UseVisualStyleBackColor = false;
			this.btnDescativar.BackColor = global::System.Drawing.Color.Red;
			this.btnDescativar.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.btnDescativar.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.btnDescativar.ForeColor = global::System.Drawing.Color.White;
			this.btnDescativar.Location = new global::System.Drawing.Point(106, 0);
			this.btnDescativar.Margin = new global::System.Windows.Forms.Padding(2, 2, 2, 2);
			this.btnDescativar.Name = "btnDescativar";
			this.btnDescativar.Size = new global::System.Drawing.Size(106, 43);
			this.btnDescativar.TabIndex = 3;
			this.btnDescativar.Text = "Desactivar";
			this.btnDescativar.UseVisualStyleBackColor = false;
			this.Panel3.BackColor = global::System.Drawing.Color.Orange;
			this.Panel3.Controls.Add(this.lblAutoFacturaActivo);
			this.Panel3.Controls.Add(this.lblAutoFacturaDesactivado);
			this.Panel3.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.Panel3.Location = new global::System.Drawing.Point(0, 0);
			this.Panel3.Margin = new global::System.Windows.Forms.Padding(2, 2, 2, 2);
			this.Panel3.Name = "Panel3";
			this.Panel3.Size = new global::System.Drawing.Size(439, 30);
			this.Panel3.TabIndex = 5;
			this.lblAutoFacturaActivo.Anchor = global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom;
			this.lblAutoFacturaActivo.AutoSize = true;
			this.lblAutoFacturaActivo.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 12f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblAutoFacturaActivo.ForeColor = global::System.Drawing.Color.Green;
			this.lblAutoFacturaActivo.Location = new global::System.Drawing.Point(102, 6);
			this.lblAutoFacturaActivo.Margin = new global::System.Windows.Forms.Padding(2, 0, 2, 0);
			this.lblAutoFacturaActivo.Name = "lblAutoFacturaActivo";
			this.lblAutoFacturaActivo.Size = new global::System.Drawing.Size(246, 20);
			this.lblAutoFacturaActivo.TabIndex = 0;
			this.lblAutoFacturaActivo.Text = "AutoFactura - Estado : Activo";
			this.lblAutoFacturaDesactivado.AutoSize = true;
			this.lblAutoFacturaDesactivado.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 12f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblAutoFacturaDesactivado.ForeColor = global::System.Drawing.Color.Red;
			this.lblAutoFacturaDesactivado.Location = new global::System.Drawing.Point(87, 6);
			this.lblAutoFacturaDesactivado.Margin = new global::System.Windows.Forms.Padding(2, 0, 2, 0);
			this.lblAutoFacturaDesactivado.Name = "lblAutoFacturaDesactivado";
			this.lblAutoFacturaDesactivado.Size = new global::System.Drawing.Size(296, 20);
			this.lblAutoFacturaDesactivado.TabIndex = 1;
			this.lblAutoFacturaDesactivado.Text = "AutoFactura - Estado : Desactivado\r\n";
			this.Panel5.Controls.Add(this.btnDescativar);
			this.Panel5.Controls.Add(this.btnActivar);
			this.Panel5.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.Panel5.Location = new global::System.Drawing.Point(0, 73);
			this.Panel5.Name = "Panel5";
			this.Panel5.Size = new global::System.Drawing.Size(439, 43);
			this.Panel5.TabIndex = 5;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(439, 173);
			base.Controls.Add(this.Panel2);
			base.Controls.Add(this.Panel1);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.None;
			base.Margin = new global::System.Windows.Forms.Padding(2, 2, 2, 2);
			base.Name = "frmAutoFactura";
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Autofacturación";
			this.Panel1.ResumeLayout(false);
			this.Panel1.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.PictureBox1).EndInit();
			this.Panel2.ResumeLayout(false);
			this.Panel4.ResumeLayout(false);
			this.Panel4.PerformLayout();
			this.Panel3.ResumeLayout(false);
			this.Panel3.PerformLayout();
			this.Panel5.ResumeLayout(false);
			base.ResumeLayout(false);
		}

		// Token: 0x040000D7 RID: 215
		private global::System.ComponentModel.IContainer components;
	}
}
