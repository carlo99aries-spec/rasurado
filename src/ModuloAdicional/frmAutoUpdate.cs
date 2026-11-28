using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;
using ModuloAdicional.My;

namespace ModuloAdicional
{
	// Token: 0x02000011 RID: 17
	[DesignerGenerated]
	public partial class frmAutoUpdate : Form
	{
		// Token: 0x06000229 RID: 553 RVA: 0x0000301C File Offset: 0x0000141C
		public frmAutoUpdate()
		{
			base.Load += this.frmAutoUpdate_Load;
			this.InitializeComponent();
			Theme.Apply(this);
		}

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x0600022C RID: 556 RVA: 0x0000303C File Offset: 0x0000143C
		// (set) Token: 0x0600022D RID: 557 RVA: 0x00003046 File Offset: 0x00001446
		private Panel _Panel1;
		internal virtual Panel Panel1
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x0600022E RID: 558 RVA: 0x0000304F File Offset: 0x0000144F
		// (set) Token: 0x0600022F RID: 559 RVA: 0x00003059 File Offset: 0x00001459
		private GroupBox _GroupBox1;
		internal virtual GroupBox GroupBox1
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x06000230 RID: 560 RVA: 0x00003062 File Offset: 0x00001462
		// (set) Token: 0x06000231 RID: 561 RVA: 0x0000306C File Offset: 0x0000146C
		private RadioButton _rbNo;
		internal virtual RadioButton rbNo
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x06000232 RID: 562 RVA: 0x00003075 File Offset: 0x00001475
		// (set) Token: 0x06000233 RID: 563 RVA: 0x0000307F File Offset: 0x0000147F
		private RadioButton _rbYes;
		internal virtual RadioButton rbYes
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x06000234 RID: 564 RVA: 0x00003088 File Offset: 0x00001488
		// (set) Token: 0x06000235 RID: 565 RVA: 0x00003092 File Offset: 0x00001492
		private PictureBox _PictureBox8;
		internal virtual PictureBox PictureBox8
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x06000236 RID: 566 RVA: 0x0000309B File Offset: 0x0000149B
		// (set) Token: 0x06000237 RID: 567 RVA: 0x000245F8 File Offset: 0x000229F8
		private Button _btnGuardar;
		internal virtual Button btnGuardar
		{
			[CompilerGenerated]
			get
			{
				return this._btnGuardar;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.btnGuardar_Click);
				Button button = this._btnGuardar;
				if (button != null)
				{
					button.Click -= eventHandler;
				}
				this._btnGuardar = value;
				button = this._btnGuardar;
				if (button != null)
				{
					button.Click += eventHandler;
				}
			}
		}

		// Token: 0x06000238 RID: 568 RVA: 0x0002463C File Offset: 0x00022A3C
		private void frmAutoUpdate_Load(object sender, EventArgs e)
		{
			bool autoUpdate = MySettingsProperty.Settings.AutoUpdate;
			if (autoUpdate)
			{
				this.rbYes.Checked = true;
			}
			else
			{
				this.rbNo.Checked = false;
			}
		}

		// Token: 0x06000239 RID: 569 RVA: 0x00024678 File Offset: 0x00022A78
		private void btnGuardar_Click(object sender, EventArgs e)
		{
			bool @checked = this.rbYes.Checked;
			if (@checked)
			{
				MySettingsProperty.Settings.AutoUpdate = true;
			}
			else
			{
				bool checked2 = this.rbNo.Checked;
				if (checked2)
				{
					MySettingsProperty.Settings.AutoUpdate = false;
				}
			}
		}
	}
}

