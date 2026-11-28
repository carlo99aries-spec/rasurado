namespace ModuloAdicional
{
	// Token: 0x0200002A RID: 42
	public partial class gIco : global::System.Windows.Forms.Form
	{
		// Token: 0x0600138C RID: 5004 RVA: 0x0017E580 File Offset: 0x0017C980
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

		// Token: 0x0600138D RID: 5005 RVA: 0x0017E5D0 File Offset: 0x0017C9D0
		[global::System.Diagnostics.DebuggerStepThrough]
		private void InitializeComponent()
		{
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::ModuloAdicional.gIco));
			base.SuspendLayout();
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(800, 450);
			base.Icon = (global::System.Drawing.Icon)componentResourceManager.GetObject("$this.Icon");
			base.Name = "gIco";
			this.Text = "gIco";
			base.ResumeLayout(false);
		}

		// Token: 0x040008C0 RID: 2240
		private global::System.ComponentModel.IContainer components;
	}
}
