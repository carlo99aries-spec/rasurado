namespace ModuloAdicional
{
	// Token: 0x0200003A RID: 58
	public partial class rIco : global::System.Windows.Forms.Form
	{
		// Token: 0x060014E7 RID: 5351 RVA: 0x00187490 File Offset: 0x00185890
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

		// Token: 0x060014E8 RID: 5352 RVA: 0x001874E0 File Offset: 0x001858E0
		[global::System.Diagnostics.DebuggerStepThrough]
		private void InitializeComponent()
		{
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::ModuloAdicional.rIco));
			base.SuspendLayout();
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(800, 450);
			base.Icon = (global::System.Drawing.Icon)componentResourceManager.GetObject("$this.Icon");
			base.Name = "rIco";
			this.Text = "rIco";
			base.ResumeLayout(false);
		}

		// Token: 0x0400094D RID: 2381
		private global::System.ComponentModel.IContainer components;
	}
}
