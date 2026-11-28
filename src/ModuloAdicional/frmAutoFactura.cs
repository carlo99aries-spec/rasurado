using System;
using System.ComponentModel;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using ModuloAdicional.My;

namespace ModuloAdicional
{
	// Token: 0x02000010 RID: 16
	[DesignerGenerated]
	public partial class frmAutoFactura : Form
	{
		// Token: 0x06000208 RID: 520 RVA: 0x00002EFC File Offset: 0x000012FC
		public frmAutoFactura()
		{
			base.Load += this.frmAutoFactura_Load;
			this.InitializeComponent();
			Theme.Apply(this);
		}

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x0600020B RID: 523 RVA: 0x00002F1C File Offset: 0x0000131C
		// (set) Token: 0x0600020C RID: 524 RVA: 0x00002F26 File Offset: 0x00001326
		private Panel _Panel1;
		internal virtual Panel Panel1
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x0600020D RID: 525 RVA: 0x00002F2F File Offset: 0x0000132F
		// (set) Token: 0x0600020E RID: 526 RVA: 0x00002F39 File Offset: 0x00001339
		private Label _Label1;
		internal virtual Label Label1
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x0600020F RID: 527 RVA: 0x00002F42 File Offset: 0x00001342
		// (set) Token: 0x06000210 RID: 528 RVA: 0x00023E3C File Offset: 0x0002223C
		private PictureBox _PictureBox1;
		internal virtual PictureBox PictureBox1
		{
			[CompilerGenerated]
			get
			{
				return this._PictureBox1;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.PictureBox1_Click);
				PictureBox pictureBox = this._PictureBox1;
				if (pictureBox != null)
				{
					pictureBox.Click -= eventHandler;
				}
				this._PictureBox1 = value;
				pictureBox = this._PictureBox1;
				if (pictureBox != null)
				{
					pictureBox.Click += eventHandler;
				}
			}
		}

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x06000211 RID: 529 RVA: 0x00002F4C File Offset: 0x0000134C
		// (set) Token: 0x06000212 RID: 530 RVA: 0x00002F56 File Offset: 0x00001356
		private Panel _Panel2;
		internal virtual Panel Panel2
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x06000213 RID: 531 RVA: 0x00002F5F File Offset: 0x0000135F
		// (set) Token: 0x06000214 RID: 532 RVA: 0x00023E80 File Offset: 0x00022280
		private Button _btnDescativar;
		internal virtual Button btnDescativar
		{
			[CompilerGenerated]
			get
			{
				return this._btnDescativar;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.btnDescativar_Click);
				Button button = this._btnDescativar;
				if (button != null)
				{
					button.Click -= eventHandler;
				}
				this._btnDescativar = value;
				button = this._btnDescativar;
				if (button != null)
				{
					button.Click += eventHandler;
				}
			}
		}

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x06000215 RID: 533 RVA: 0x00002F69 File Offset: 0x00001369
		// (set) Token: 0x06000216 RID: 534 RVA: 0x00023EC4 File Offset: 0x000222C4
		private Button _btnActivar;
		internal virtual Button btnActivar
		{
			[CompilerGenerated]
			get
			{
				return this._btnActivar;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.btnActivar_Click);
				Button button = this._btnActivar;
				if (button != null)
				{
					button.Click -= eventHandler;
				}
				this._btnActivar = value;
				button = this._btnActivar;
				if (button != null)
				{
					button.Click += eventHandler;
				}
			}
		}

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x06000217 RID: 535 RVA: 0x00002F73 File Offset: 0x00001373
		// (set) Token: 0x06000218 RID: 536 RVA: 0x00002F7D File Offset: 0x0000137D
		private Label _lblAutoFacturaDesactivado;
		internal virtual Label lblAutoFacturaDesactivado
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x06000219 RID: 537 RVA: 0x00002F86 File Offset: 0x00001386
		// (set) Token: 0x0600021A RID: 538 RVA: 0x00002F90 File Offset: 0x00001390
		private Label _lblAutoFacturaActivo;
		internal virtual Label lblAutoFacturaActivo
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x0600021B RID: 539 RVA: 0x00002F99 File Offset: 0x00001399
		// (set) Token: 0x0600021C RID: 540 RVA: 0x00002FA3 File Offset: 0x000013A3
		private Label _lblEstado;
		internal virtual Label lblEstado
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x0600021D RID: 541 RVA: 0x00002FAC File Offset: 0x000013AC
		// (set) Token: 0x0600021E RID: 542 RVA: 0x00002FB6 File Offset: 0x000013B6
		private Panel _Panel3;
		internal virtual Panel Panel3
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x0600021F RID: 543 RVA: 0x00002FBF File Offset: 0x000013BF
		// (set) Token: 0x06000220 RID: 544 RVA: 0x00002FC9 File Offset: 0x000013C9
		private Panel _Panel4;
		internal virtual Panel Panel4
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x06000221 RID: 545 RVA: 0x00002FD2 File Offset: 0x000013D2
		// (set) Token: 0x06000222 RID: 546 RVA: 0x00002FDC File Offset: 0x000013DC
		private Label _Label2;
		internal virtual Label Label2
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x06000223 RID: 547 RVA: 0x00002FE5 File Offset: 0x000013E5
		// (set) Token: 0x06000224 RID: 548 RVA: 0x00002FEF File Offset: 0x000013EF
		private Panel _Panel5;
		internal virtual Panel Panel5
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x06000225 RID: 549 RVA: 0x00023F08 File Offset: 0x00022308
		private void frmAutoFactura_Load(object sender, EventArgs e)
		{
			SqlQuery sqlQuery = new SqlQuery();
			string text = "Select autofactura_enabled from configuracion_ws";
			SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery.execReader(text);
			bool hasRows = sqlDataReader.HasRows;
			if (hasRows)
			{
				while (sqlDataReader.Read())
				{
					string text2 = sqlDataReader[0].ToString();
					bool flag = (Operators.CompareString(text2, " ", false) == 0) | (Operators.CompareString(text2, "False", false) == 0);
					if (flag)
					{
						this.lblAutoFacturaDesactivado.Visible = true;
						this.lblAutoFacturaActivo.Visible = false;
						this.btnActivar.Visible = true;
						this.btnDescativar.Visible = false;
					}
					bool flag2 = Operators.CompareString(text2, "True", false) == 0;
					if (flag2)
					{
						this.lblAutoFacturaActivo.Visible = true;
						this.lblAutoFacturaDesactivado.Visible = false;
						this.btnDescativar.Visible = true;
						this.btnActivar.Visible = false;
					}
				}
			}
			else
			{
				this.lblAutoFacturaDesactivado.Visible = true;
				this.lblAutoFacturaActivo.Visible = false;
				this.btnActivar.Visible = false;
				this.btnDescativar.Visible = false;
				Interaction.MsgBox("La Autofactura no esta configurada, para utilizar esta funcion es necesario activarla en el Software para Restaurantes!", MsgBoxStyle.OkOnly, null);
			}
			sqlDataReader.Close();
		}

		// Token: 0x06000226 RID: 550 RVA: 0x00002FF8 File Offset: 0x000013F8
		private void PictureBox1_Click(object sender, EventArgs e)
		{
			base.Close();
			MyProject.Forms.main.BtnAutoFactura.BackColor = SystemColors.InactiveCaption;
		}

		// Token: 0x06000227 RID: 551 RVA: 0x00024054 File Offset: 0x00022454
		private void btnActivar_Click(object sender, EventArgs e)
		{
			SqlQuery sqlQuery = new SqlQuery();
			string text = "Update configuracion_ws set autofactura_enabled=1";
			sqlQuery.execQuery(text);
			this.lblAutoFacturaActivo.Visible = true;
			this.lblAutoFacturaDesactivado.Visible = false;
			this.btnActivar.Visible = false;
			this.btnDescativar.Visible = true;
			Interaction.MsgBox("Activaste AutoFactura Opción>Ventas>Facturación se ha Desactivado", MsgBoxStyle.OkOnly, null);
		}

		// Token: 0x06000228 RID: 552 RVA: 0x000240B8 File Offset: 0x000224B8
		private void btnDescativar_Click(object sender, EventArgs e)
		{
			SqlQuery sqlQuery = new SqlQuery();
			string text = "Update configuracion_ws set autofactura_enabled=0";
			sqlQuery.execQuery(text);
			this.lblAutoFacturaActivo.Visible = false;
			this.lblAutoFacturaDesactivado.Visible = true;
			this.btnActivar.Visible = true;
			this.btnDescativar.Visible = false;
			Interaction.MsgBox("Ya puedes facturar desde el sistema POS > Ventas > Facturacion", MsgBoxStyle.OkOnly, null);
		}
	}
}


