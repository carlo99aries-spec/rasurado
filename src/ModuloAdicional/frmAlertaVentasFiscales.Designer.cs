namespace ModuloAdicional
{
	// Token: 0x0200000F RID: 15
	public partial class frmAlertaVentasFiscales : global::System.Windows.Forms.Form
	{
		// Token: 0x060001E3 RID: 483 RVA: 0x00021D68 File Offset: 0x00020168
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

		// Token: 0x060001E4 RID: 484 RVA: 0x00021DB8 File Offset: 0x000201B8
		[global::System.Diagnostics.DebuggerStepThrough]
		private void InitializeComponent()
		{
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::ModuloAdicional.frmAlertaVentasFiscales));
			this.Panel1 = new global::System.Windows.Forms.Panel();
			this.lblidformapago = new global::System.Windows.Forms.Label();
			this.PictureBox1 = new global::System.Windows.Forms.PictureBox();
			this.Label1 = new global::System.Windows.Forms.Label();
			this.Panel2 = new global::System.Windows.Forms.Panel();
			this.Label5 = new global::System.Windows.Forms.Label();
			this.Label4 = new global::System.Windows.Forms.Label();
			this.Label3 = new global::System.Windows.Forms.Label();
			this.Label2 = new global::System.Windows.Forms.Label();
			this.Panel3 = new global::System.Windows.Forms.Panel();
			this.btnCancelar = new global::System.Windows.Forms.Button();
			this.btnAplicar = new global::System.Windows.Forms.Button();
			this.dgvNotas = new global::System.Windows.Forms.DataGridView();
			this.Panel1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.PictureBox1).BeginInit();
			this.Panel2.SuspendLayout();
			this.Panel3.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.dgvNotas).BeginInit();
			base.SuspendLayout();
			this.Panel1.BackColor = global::System.Drawing.Color.Red;
			this.Panel1.Controls.Add(this.lblidformapago);
			this.Panel1.Controls.Add(this.PictureBox1);
			this.Panel1.Controls.Add(this.Label1);
			this.Panel1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.Panel1.Location = new global::System.Drawing.Point(0, 0);
			this.Panel1.Margin = new global::System.Windows.Forms.Padding(2);
			this.Panel1.Name = "Panel1";
			this.Panel1.Size = new global::System.Drawing.Size(742, 27);
			this.Panel1.TabIndex = 2;
			this.lblidformapago.AutoSize = true;
			this.lblidformapago.Location = new global::System.Drawing.Point(308, 10);
			this.lblidformapago.Margin = new global::System.Windows.Forms.Padding(2, 0, 2, 0);
			this.lblidformapago.Name = "lblidformapago";
			this.lblidformapago.Size = new global::System.Drawing.Size(76, 13);
			this.lblidformapago.TabIndex = 8;
			this.lblidformapago.Text = "lblIdformapago";
			this.lblidformapago.Visible = false;
			this.PictureBox1.Cursor = global::System.Windows.Forms.Cursors.Hand;
			this.PictureBox1.Dock = global::System.Windows.Forms.DockStyle.Right;
			this.PictureBox1.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("PictureBox1.Image");
			this.PictureBox1.Location = new global::System.Drawing.Point(714, 0);
			this.PictureBox1.Margin = new global::System.Windows.Forms.Padding(2);
			this.PictureBox1.Name = "PictureBox1";
			this.PictureBox1.Size = new global::System.Drawing.Size(28, 27);
			this.PictureBox1.SizeMode = global::System.Windows.Forms.PictureBoxSizeMode.Zoom;
			this.PictureBox1.TabIndex = 128;
			this.PictureBox1.TabStop = false;
			this.Label1.AutoSize = true;
			this.Label1.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 10f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Label1.ForeColor = global::System.Drawing.Color.White;
			this.Label1.Location = new global::System.Drawing.Point(6, 7);
			this.Label1.Margin = new global::System.Windows.Forms.Padding(2, 0, 2, 0);
			this.Label1.Name = "Label1";
			this.Label1.Size = new global::System.Drawing.Size(209, 17);
			this.Label1.TabIndex = 0;
			this.Label1.Text = "Alertas de historico fiscales";
			this.Panel2.BackColor = global::System.Drawing.Color.Orange;
			this.Panel2.Controls.Add(this.Label5);
			this.Panel2.Controls.Add(this.Label4);
			this.Panel2.Controls.Add(this.Label3);
			this.Panel2.Controls.Add(this.Label2);
			this.Panel2.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.Panel2.Location = new global::System.Drawing.Point(0, 27);
			this.Panel2.Name = "Panel2";
			this.Panel2.Size = new global::System.Drawing.Size(742, 95);
			this.Panel2.TabIndex = 3;
			this.Label5.AutoSize = true;
			this.Label5.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Label5.ForeColor = global::System.Drawing.Color.White;
			this.Label5.Location = new global::System.Drawing.Point(4, 66);
			this.Label5.Name = "Label5";
			this.Label5.Size = new global::System.Drawing.Size(673, 13);
			this.Label5.TabIndex = 3;
			this.Label5.Text = "*Nota: En el caso de  NO eliger un TURNO se sobrescribiran las ventas fiscales de esas fechas,con los datos reales.";
			this.Label4.AutoSize = true;
			this.Label4.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8.25f, global::System.Drawing.FontStyle.Bold | global::System.Drawing.FontStyle.Italic, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Label4.Location = new global::System.Drawing.Point(4, 45);
			this.Label4.Name = "Label4";
			this.Label4.Size = new global::System.Drawing.Size(442, 13);
			this.Label4.TabIndex = 2;
			this.Label4.Text = "No elige un turno - Evento: Cargar las ventas reales para volver a procesar. ";
			this.Label3.AutoSize = true;
			this.Label3.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8.25f, global::System.Drawing.FontStyle.Bold | global::System.Drawing.FontStyle.Italic, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Label3.Location = new global::System.Drawing.Point(4, 26);
			this.Label3.Name = "Label3";
			this.Label3.Size = new global::System.Drawing.Size(526, 13);
			this.Label3.TabIndex = 1;
			this.Label3.Text = "Si elige un turno  - Evento : Procesar base a las ventas del archivo fiscal ya almacenadas. ";
			this.Label2.AutoSize = true;
			this.Label2.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Label2.Location = new global::System.Drawing.Point(4, 6);
			this.Label2.Name = "Label2";
			this.Label2.Size = new global::System.Drawing.Size(571, 13);
			this.Label2.TabIndex = 0;
			this.Label2.Text = "El rango de fechas ya ha sido modificado anteriormente, Que deseas hacer con los turnos listados?";
			this.Panel3.BackColor = global::System.Drawing.Color.Orange;
			this.Panel3.Controls.Add(this.btnCancelar);
			this.Panel3.Controls.Add(this.btnAplicar);
			this.Panel3.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.Panel3.Location = new global::System.Drawing.Point(0, 490);
			this.Panel3.Name = "Panel3";
			this.Panel3.Size = new global::System.Drawing.Size(742, 57);
			this.Panel3.TabIndex = 4;
			this.btnCancelar.BackColor = global::System.Drawing.Color.Red;
			this.btnCancelar.Cursor = global::System.Windows.Forms.Cursors.Hand;
			this.btnCancelar.FlatAppearance.BorderColor = global::System.Drawing.Color.Black;
			this.btnCancelar.FlatAppearance.BorderSize = 2;
			this.btnCancelar.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 13.125f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.btnCancelar.ForeColor = global::System.Drawing.Color.White;
			this.btnCancelar.Location = new global::System.Drawing.Point(623, 4);
			this.btnCancelar.Name = "btnCancelar";
			this.btnCancelar.Size = new global::System.Drawing.Size(114, 51);
			this.btnCancelar.TabIndex = 143;
			this.btnCancelar.TabStop = false;
			this.btnCancelar.Text = "Cancelar";
			this.btnCancelar.UseVisualStyleBackColor = false;
			this.btnAplicar.BackColor = global::System.Drawing.Color.Green;
			this.btnAplicar.Cursor = global::System.Windows.Forms.Cursors.Hand;
			this.btnAplicar.FlatAppearance.BorderColor = global::System.Drawing.Color.Black;
			this.btnAplicar.FlatAppearance.BorderSize = 2;
			this.btnAplicar.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 13.125f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.btnAplicar.ForeColor = global::System.Drawing.Color.White;
			this.btnAplicar.Location = new global::System.Drawing.Point(507, 4);
			this.btnAplicar.Name = "btnAplicar";
			this.btnAplicar.Size = new global::System.Drawing.Size(114, 51);
			this.btnAplicar.TabIndex = 142;
			this.btnAplicar.TabStop = false;
			this.btnAplicar.Text = "Aplicar";
			this.btnAplicar.UseVisualStyleBackColor = false;
			this.dgvNotas.AllowUserToAddRows = false;
			this.dgvNotas.AllowUserToDeleteRows = false;
			this.dgvNotas.AllowUserToResizeColumns = false;
			this.dgvNotas.AllowUserToResizeRows = false;
			this.dgvNotas.AutoSizeColumnsMode = global::System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
			this.dgvNotas.BackgroundColor = global::System.Drawing.SystemColors.InactiveCaption;
			this.dgvNotas.BorderStyle = global::System.Windows.Forms.BorderStyle.None;
			this.dgvNotas.ColumnHeadersHeightSizeMode = global::System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dgvNotas.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.dgvNotas.GridColor = global::System.Drawing.SystemColors.AppWorkspace;
			this.dgvNotas.Location = new global::System.Drawing.Point(0, 122);
			this.dgvNotas.Margin = new global::System.Windows.Forms.Padding(2);
			this.dgvNotas.MultiSelect = false;
			this.dgvNotas.Name = "dgvNotas";
			this.dgvNotas.ReadOnly = true;
			this.dgvNotas.RowHeadersVisible = false;
			this.dgvNotas.RowHeadersWidthSizeMode = global::System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.AutoSizeToAllHeaders;
			this.dgvNotas.RowTemplate.Height = 24;
			this.dgvNotas.Size = new global::System.Drawing.Size(742, 368);
			this.dgvNotas.TabIndex = 25;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(742, 547);
			base.Controls.Add(this.dgvNotas);
			base.Controls.Add(this.Panel3);
			base.Controls.Add(this.Panel2);
			base.Controls.Add(this.Panel1);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.None;
			base.Name = "frmAlertaVentasFiscales";
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Alerta de ventas fiscales";
			this.Panel1.ResumeLayout(false);
			this.Panel1.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.PictureBox1).EndInit();
			this.Panel2.ResumeLayout(false);
			this.Panel2.PerformLayout();
			this.Panel3.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.dgvNotas).EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x040000C9 RID: 201
		private global::System.ComponentModel.IContainer components;
	}
}
