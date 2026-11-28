namespace ModuloAdicional
{
	// Token: 0x0200000A RID: 10
	public partial class Form1 : global::System.Windows.Forms.Form
	{
		// Token: 0x0600005D RID: 93 RVA: 0x0000F1AC File Offset: 0x0000D5AC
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

		// Token: 0x0600005E RID: 94 RVA: 0x0000F1FC File Offset: 0x0000D5FC
		[global::System.Diagnostics.DebuggerStepThrough]
		private void InitializeComponent()
		{
			base.SuspendLayout();
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(12f, 25f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(1174, 711);
			base.Name = "Form1";
			this.Text = "MantenimientoV";
			base.ResumeLayout(false);
		}

		// Token: 0x04000027 RID: 39
		private global::System.ComponentModel.IContainer components;
	}
}
