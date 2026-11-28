using System;
using System.Collections;
using System.ComponentModel;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using ModuloAdicional.My;

namespace ModuloAdicional
{
	// Token: 0x02000015 RID: 21
	[DesignerGenerated]
	public partial class frmEditarTicketvb : Form
	{
		// Token: 0x060003D7 RID: 983 RVA: 0x00003DCB File Offset: 0x000021CB
		public frmEditarTicketvb()
		{
			base.Load += this.frmEditarTicketvb_Load;
			this.InitializeComponent();
			Theme.Apply(this);
		}

		// Token: 0x1700018B RID: 395
		// (get) Token: 0x060003DA RID: 986 RVA: 0x00003DEB File Offset: 0x000021EB
		// (set) Token: 0x060003DB RID: 987 RVA: 0x000354AC File Offset: 0x000338AC
		private Panel _PanelInformacion;
		internal virtual Panel PanelInformacion
		{
			[CompilerGenerated]
			get
			{
				return this._PanelInformacion;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				PaintEventHandler paintEventHandler = new PaintEventHandler(this.PanelInformacion_Paint);
				Panel panel = this._PanelInformacion;
				if (panel != null)
				{
					panel.Paint -= paintEventHandler;
				}
				this._PanelInformacion = value;
				panel = this._PanelInformacion;
				if (panel != null)
				{
					panel.Paint += paintEventHandler;
				}
			}
		}

		// Token: 0x1700018C RID: 396
		// (get) Token: 0x060003DC RID: 988 RVA: 0x00003DF5 File Offset: 0x000021F5
		// (set) Token: 0x060003DD RID: 989 RVA: 0x000354F0 File Offset: 0x000338F0
		private Label _lblFolio;
		internal virtual Label lblFolio
		{
			[CompilerGenerated]
			get
			{
				return this._lblFolio;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.lblFolio_Click);
				Label label = this._lblFolio;
				if (label != null)
				{
					label.Click -= eventHandler;
				}
				this._lblFolio = value;
				label = this._lblFolio;
				if (label != null)
				{
					label.Click += eventHandler;
				}
			}
		}

		// Token: 0x1700018D RID: 397
		// (get) Token: 0x060003DE RID: 990 RVA: 0x00003DFF File Offset: 0x000021FF
		// (set) Token: 0x060003DF RID: 991 RVA: 0x00003E09 File Offset: 0x00002209
		private TextBox _txtFechadelTicket;
		internal virtual TextBox txtFechadelTicket
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700018E RID: 398
		// (get) Token: 0x060003E0 RID: 992 RVA: 0x00003E12 File Offset: 0x00002212
		// (set) Token: 0x060003E1 RID: 993 RVA: 0x00003E1C File Offset: 0x0000221C
		private Label _Label1;
		internal virtual Label Label1
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700018F RID: 399
		// (get) Token: 0x060003E2 RID: 994 RVA: 0x00003E25 File Offset: 0x00002225
		// (set) Token: 0x060003E3 RID: 995 RVA: 0x00003E2F File Offset: 0x0000222F
		private Label _lblSerie;
		internal virtual Label lblSerie
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000190 RID: 400
		// (get) Token: 0x060003E4 RID: 996 RVA: 0x00003E38 File Offset: 0x00002238
		// (set) Token: 0x060003E5 RID: 997 RVA: 0x00003E42 File Offset: 0x00002242
		private TextBox _txtSerie;
		internal virtual TextBox txtSerie
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000191 RID: 401
		// (get) Token: 0x060003E6 RID: 998 RVA: 0x00003E4B File Offset: 0x0000224B
		// (set) Token: 0x060003E7 RID: 999 RVA: 0x00003E55 File Offset: 0x00002255
		private Label _lblEmpresa;
		internal virtual Label lblEmpresa
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000192 RID: 402
		// (get) Token: 0x060003E8 RID: 1000 RVA: 0x00003E5E File Offset: 0x0000225E
		// (set) Token: 0x060003E9 RID: 1001 RVA: 0x00003E68 File Offset: 0x00002268
		private ComboBox _ComboBoxIdEmpresa;
		internal virtual ComboBox ComboBoxIdEmpresa
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000193 RID: 403
		// (get) Token: 0x060003EA RID: 1002 RVA: 0x00003E71 File Offset: 0x00002271
		// (set) Token: 0x060003EB RID: 1003 RVA: 0x00003E7B File Offset: 0x0000227B
		private Label _lblPersonas;
		internal virtual Label lblPersonas
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000194 RID: 404
		// (get) Token: 0x060003EC RID: 1004 RVA: 0x00003E84 File Offset: 0x00002284
		// (set) Token: 0x060003ED RID: 1005 RVA: 0x00003E8E File Offset: 0x0000228E
		private TextBox _txtPersonas;
		internal virtual TextBox txtPersonas
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000195 RID: 405
		// (get) Token: 0x060003EE RID: 1006 RVA: 0x00003E97 File Offset: 0x00002297
		// (set) Token: 0x060003EF RID: 1007 RVA: 0x00035534 File Offset: 0x00033934
		private Panel _PanelBot;
		internal virtual Panel PanelBot
		{
			[CompilerGenerated]
			get
			{
				return this._PanelBot;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				PaintEventHandler paintEventHandler = new PaintEventHandler(this.PanelBot_Paint);
				Panel panel = this._PanelBot;
				if (panel != null)
				{
					panel.Paint -= paintEventHandler;
				}
				this._PanelBot = value;
				panel = this._PanelBot;
				if (panel != null)
				{
					panel.Paint += paintEventHandler;
				}
			}
		}

		// Token: 0x17000196 RID: 406
		// (get) Token: 0x060003F0 RID: 1008 RVA: 0x00003EA1 File Offset: 0x000022A1
		// (set) Token: 0x060003F1 RID: 1009 RVA: 0x00003EAB File Offset: 0x000022AB
		private Label _Label5;
		internal virtual Label Label5
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000197 RID: 407
		// (get) Token: 0x060003F2 RID: 1010 RVA: 0x00003EB4 File Offset: 0x000022B4
		// (set) Token: 0x060003F3 RID: 1011 RVA: 0x00003EBE File Offset: 0x000022BE
		private TextBox _txtTotal;
		internal virtual TextBox txtTotal
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000198 RID: 408
		// (get) Token: 0x060003F4 RID: 1012 RVA: 0x00003EC7 File Offset: 0x000022C7
		// (set) Token: 0x060003F5 RID: 1013 RVA: 0x00003ED1 File Offset: 0x000022D1
		private Label _Label4;
		internal virtual Label Label4
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000199 RID: 409
		// (get) Token: 0x060003F6 RID: 1014 RVA: 0x00003EDA File Offset: 0x000022DA
		// (set) Token: 0x060003F7 RID: 1015 RVA: 0x00003EE4 File Offset: 0x000022E4
		private TextBox _txtSubtotal;
		internal virtual TextBox txtSubtotal
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700019A RID: 410
		// (get) Token: 0x060003F8 RID: 1016 RVA: 0x00003EED File Offset: 0x000022ED
		// (set) Token: 0x060003F9 RID: 1017 RVA: 0x00003EF7 File Offset: 0x000022F7
		private Label _Label2;
		internal virtual Label Label2
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700019B RID: 411
		// (get) Token: 0x060003FA RID: 1018 RVA: 0x00003F00 File Offset: 0x00002300
		// (set) Token: 0x060003FB RID: 1019 RVA: 0x00003F0A File Offset: 0x0000230A
		private TextBox _txtDescuento;
		internal virtual TextBox txtDescuento
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700019C RID: 412
		// (get) Token: 0x060003FC RID: 1020 RVA: 0x00003F13 File Offset: 0x00002313
		// (set) Token: 0x060003FD RID: 1021 RVA: 0x00003F1D File Offset: 0x0000231D
		private Panel _PanelDGW;
		internal virtual Panel PanelDGW
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700019D RID: 413
		// (get) Token: 0x060003FE RID: 1022 RVA: 0x00003F26 File Offset: 0x00002326
		// (set) Token: 0x060003FF RID: 1023 RVA: 0x00035578 File Offset: 0x00033978
		private PictureBox _btnAplicar;
		internal virtual PictureBox btnAplicar
		{
			[CompilerGenerated]
			get
			{
				return this._btnAplicar;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.btnAplicar_Click);
				PictureBox pictureBox = this._btnAplicar;
				if (pictureBox != null)
				{
					pictureBox.Click -= eventHandler;
				}
				this._btnAplicar = value;
				pictureBox = this._btnAplicar;
				if (pictureBox != null)
				{
					pictureBox.Click += eventHandler;
				}
			}
		}

		// Token: 0x1700019E RID: 414
		// (get) Token: 0x06000400 RID: 1024 RVA: 0x00003F30 File Offset: 0x00002330
		// (set) Token: 0x06000401 RID: 1025 RVA: 0x000355BC File Offset: 0x000339BC
		private PictureBox _BtnVolver;
		internal virtual PictureBox BtnVolver
		{
			[CompilerGenerated]
			get
			{
				return this._BtnVolver;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.BtnVolver_Click);
				PictureBox pictureBox = this._BtnVolver;
				if (pictureBox != null)
				{
					pictureBox.Click -= eventHandler;
				}
				this._BtnVolver = value;
				pictureBox = this._BtnVolver;
				if (pictureBox != null)
				{
					pictureBox.Click += eventHandler;
				}
			}
		}

		// Token: 0x1700019F RID: 415
		// (get) Token: 0x06000402 RID: 1026 RVA: 0x00003F3A File Offset: 0x0000233A
		// (set) Token: 0x06000403 RID: 1027 RVA: 0x00035600 File Offset: 0x00033A00
		private PictureBox _btnEliminarProducto;
		internal virtual PictureBox btnEliminarProducto
		{
			[CompilerGenerated]
			get
			{
				return this._btnEliminarProducto;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.btnEliminarProducto_Click);
				PictureBox pictureBox = this._btnEliminarProducto;
				if (pictureBox != null)
				{
					pictureBox.Click -= eventHandler;
				}
				this._btnEliminarProducto = value;
				pictureBox = this._btnEliminarProducto;
				if (pictureBox != null)
				{
					pictureBox.Click += eventHandler;
				}
			}
		}

		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x06000404 RID: 1028 RVA: 0x00003F44 File Offset: 0x00002344
		// (set) Token: 0x06000405 RID: 1029 RVA: 0x00035644 File Offset: 0x00033A44
		private PictureBox _BtnAgregarProducto;
		internal virtual PictureBox BtnAgregarProducto
		{
			[CompilerGenerated]
			get
			{
				return this._BtnAgregarProducto;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.BtnAgregarProducto_Click);
				PictureBox pictureBox = this._BtnAgregarProducto;
				if (pictureBox != null)
				{
					pictureBox.Click -= eventHandler;
				}
				this._BtnAgregarProducto = value;
				pictureBox = this._BtnAgregarProducto;
				if (pictureBox != null)
				{
					pictureBox.Click += eventHandler;
				}
			}
		}

		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x06000406 RID: 1030 RVA: 0x00003F4E File Offset: 0x0000234E
		// (set) Token: 0x06000407 RID: 1031 RVA: 0x00035688 File Offset: 0x00033A88
		private TextBox _txtBuscarFolio;
		public virtual TextBox txtBuscarFolio
		{
			[CompilerGenerated]
			get
			{
				return this._txtBuscarFolio;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.txtBuscarFolio_TextChanged);
				EventHandler eventHandler2 = new EventHandler(this.txtBuscarFolio_Enter);
				EventHandler eventHandler3 = new EventHandler(this.txtBuscarFolio_Click);
				TextBox textBox = this._txtBuscarFolio;
				if (textBox != null)
				{
					textBox.TextChanged -= eventHandler;
					textBox.Enter -= eventHandler2;
					textBox.Click -= eventHandler3;
				}
				this._txtBuscarFolio = value;
				textBox = this._txtBuscarFolio;
				if (textBox != null)
				{
					textBox.TextChanged += eventHandler;
					textBox.Enter += eventHandler2;
					textBox.Click += eventHandler3;
				}
			}
		}

		// Token: 0x170001A2 RID: 418
		// (get) Token: 0x06000408 RID: 1032 RVA: 0x00003F58 File Offset: 0x00002358
		// (set) Token: 0x06000409 RID: 1033 RVA: 0x00035704 File Offset: 0x00033B04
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

		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x0600040A RID: 1034 RVA: 0x00003F62 File Offset: 0x00002362
		// (set) Token: 0x0600040B RID: 1035 RVA: 0x00035748 File Offset: 0x00033B48
		private DataGridView _dgvNotas;
		internal virtual DataGridView dgvNotas
		{
			[CompilerGenerated]
			get
			{
				return this._dgvNotas;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				DataGridViewCellEventHandler dataGridViewCellEventHandler = new DataGridViewCellEventHandler(this.dgvNotas_CellContentClick);
				DataGridViewCellEventHandler dataGridViewCellEventHandler2 = new DataGridViewCellEventHandler(this.dgvNotas_CellClick);
				DataGridView dataGridView = this._dgvNotas;
				if (dataGridView != null)
				{
					dataGridView.CellContentClick -= dataGridViewCellEventHandler;
					dataGridView.CellClick -= dataGridViewCellEventHandler2;
				}
				this._dgvNotas = value;
				dataGridView = this._dgvNotas;
				if (dataGridView != null)
				{
					dataGridView.CellContentClick += dataGridViewCellEventHandler;
					dataGridView.CellClick += dataGridViewCellEventHandler2;
				}
			}
		}

		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x0600040C RID: 1036 RVA: 0x00003F6C File Offset: 0x0000236C
		// (set) Token: 0x0600040D RID: 1037 RVA: 0x00003F76 File Offset: 0x00002376
		private Panel _Panel2;
		internal virtual Panel Panel2
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x0600040E RID: 1038 RVA: 0x00003F7F File Offset: 0x0000237F
		// (set) Token: 0x0600040F RID: 1039 RVA: 0x00003F89 File Offset: 0x00002389
		private Label _Label7;
		internal virtual Label Label7
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x06000410 RID: 1040 RVA: 0x00003F92 File Offset: 0x00002392
		// (set) Token: 0x06000411 RID: 1041 RVA: 0x00003F9C File Offset: 0x0000239C
		private TextBox _TxtFacturado;
		internal virtual TextBox TxtFacturado
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x06000412 RID: 1042 RVA: 0x00003FA5 File Offset: 0x000023A5
		// (set) Token: 0x06000413 RID: 1043 RVA: 0x00003FAF File Offset: 0x000023AF
		private Panel _Panel11;
		internal virtual Panel Panel11
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x06000414 RID: 1044 RVA: 0x00003FB8 File Offset: 0x000023B8
		// (set) Token: 0x06000415 RID: 1045 RVA: 0x00003FC2 File Offset: 0x000023C2
		private TextBox _txtotros;
		internal virtual TextBox txtotros
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x06000416 RID: 1046 RVA: 0x00003FCB File Offset: 0x000023CB
		// (set) Token: 0x06000417 RID: 1047 RVA: 0x00003FD5 File Offset: 0x000023D5
		private Label _lblOtros;
		internal virtual Label lblOtros
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170001AA RID: 426
		// (get) Token: 0x06000418 RID: 1048 RVA: 0x00003FDE File Offset: 0x000023DE
		// (set) Token: 0x06000419 RID: 1049 RVA: 0x00003FE8 File Offset: 0x000023E8
		private TextBox _txtvales;
		internal virtual TextBox txtvales
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170001AB RID: 427
		// (get) Token: 0x0600041A RID: 1050 RVA: 0x00003FF1 File Offset: 0x000023F1
		// (set) Token: 0x0600041B RID: 1051 RVA: 0x00003FFB File Offset: 0x000023FB
		private Label _lblVales;
		internal virtual Label lblVales
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170001AC RID: 428
		// (get) Token: 0x0600041C RID: 1052 RVA: 0x00004004 File Offset: 0x00002404
		// (set) Token: 0x0600041D RID: 1053 RVA: 0x0000400E File Offset: 0x0000240E
		private TextBox _txtTarjeta;
		internal virtual TextBox txtTarjeta
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170001AD RID: 429
		// (get) Token: 0x0600041E RID: 1054 RVA: 0x00004017 File Offset: 0x00002417
		// (set) Token: 0x0600041F RID: 1055 RVA: 0x00004021 File Offset: 0x00002421
		private Label _lbltarjeta;
		internal virtual Label lbltarjeta
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170001AE RID: 430
		// (get) Token: 0x06000420 RID: 1056 RVA: 0x0000402A File Offset: 0x0000242A
		// (set) Token: 0x06000421 RID: 1057 RVA: 0x00004034 File Offset: 0x00002434
		private TextBox _txtEfectivo;
		internal virtual TextBox txtEfectivo
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170001AF RID: 431
		// (get) Token: 0x06000422 RID: 1058 RVA: 0x0000403D File Offset: 0x0000243D
		// (set) Token: 0x06000423 RID: 1059 RVA: 0x00004047 File Offset: 0x00002447
		private Label _lblefectivo;
		internal virtual Label lblefectivo
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170001B0 RID: 432
		// (get) Token: 0x06000424 RID: 1060 RVA: 0x00004050 File Offset: 0x00002450
		// (set) Token: 0x06000425 RID: 1061 RVA: 0x0000405A File Offset: 0x0000245A
		private Label _Label8;
		internal virtual Label Label8
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170001B1 RID: 433
		// (get) Token: 0x06000426 RID: 1062 RVA: 0x00004063 File Offset: 0x00002463
		// (set) Token: 0x06000427 RID: 1063 RVA: 0x0000406D File Offset: 0x0000246D
		private TextBox _txtPropina;
		internal virtual TextBox txtPropina
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170001B2 RID: 434
		// (get) Token: 0x06000428 RID: 1064 RVA: 0x00004076 File Offset: 0x00002476
		// (set) Token: 0x06000429 RID: 1065 RVA: 0x00004080 File Offset: 0x00002480
		private Label _lblPropina;
		internal virtual Label lblPropina
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170001B3 RID: 435
		// (get) Token: 0x0600042A RID: 1066 RVA: 0x00004089 File Offset: 0x00002489
		// (set) Token: 0x0600042B RID: 1067 RVA: 0x00004093 File Offset: 0x00002493
		private Panel _PanelPropina;
		internal virtual Panel PanelPropina
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170001B4 RID: 436
		// (get) Token: 0x0600042C RID: 1068 RVA: 0x0000409C File Offset: 0x0000249C
		// (set) Token: 0x0600042D RID: 1069 RVA: 0x000040A6 File Offset: 0x000024A6
		private Panel _PanelOtros;
		internal virtual Panel PanelOtros
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170001B5 RID: 437
		// (get) Token: 0x0600042E RID: 1070 RVA: 0x000040AF File Offset: 0x000024AF
		// (set) Token: 0x0600042F RID: 1071 RVA: 0x000040B9 File Offset: 0x000024B9
		private Panel _PanelVales;
		internal virtual Panel PanelVales
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170001B6 RID: 438
		// (get) Token: 0x06000430 RID: 1072 RVA: 0x000040C2 File Offset: 0x000024C2
		// (set) Token: 0x06000431 RID: 1073 RVA: 0x000040CC File Offset: 0x000024CC
		private Panel _PanelTarjeta;
		internal virtual Panel PanelTarjeta
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170001B7 RID: 439
		// (get) Token: 0x06000432 RID: 1074 RVA: 0x000040D5 File Offset: 0x000024D5
		// (set) Token: 0x06000433 RID: 1075 RVA: 0x000040DF File Offset: 0x000024DF
		private Panel _PanelEfectivo;
		internal virtual Panel PanelEfectivo
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170001B8 RID: 440
		// (get) Token: 0x06000434 RID: 1076 RVA: 0x000040E8 File Offset: 0x000024E8
		// (set) Token: 0x06000435 RID: 1077 RVA: 0x000040F2 File Offset: 0x000024F2
		private Panel _Panel12;
		internal virtual Panel Panel12
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170001B9 RID: 441
		// (get) Token: 0x06000436 RID: 1078 RVA: 0x000040FB File Offset: 0x000024FB
		// (set) Token: 0x06000437 RID: 1079 RVA: 0x00004105 File Offset: 0x00002505
		private Panel _Panel15;
		internal virtual Panel Panel15
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170001BA RID: 442
		// (get) Token: 0x06000438 RID: 1080 RVA: 0x0000410E File Offset: 0x0000250E
		// (set) Token: 0x06000439 RID: 1081 RVA: 0x00004118 File Offset: 0x00002518
		private Panel _Panel14;
		internal virtual Panel Panel14
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170001BB RID: 443
		// (get) Token: 0x0600043A RID: 1082 RVA: 0x00004121 File Offset: 0x00002521
		// (set) Token: 0x0600043B RID: 1083 RVA: 0x0000412B File Offset: 0x0000252B
		private Panel _Panel13;
		internal virtual Panel Panel13
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170001BC RID: 444
		// (get) Token: 0x0600043C RID: 1084 RVA: 0x00004134 File Offset: 0x00002534
		// (set) Token: 0x0600043D RID: 1085 RVA: 0x0000413E File Offset: 0x0000253E
		private Label _lblidFoliodet;
		internal virtual Label lblidFoliodet
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170001BD RID: 445
		// (get) Token: 0x0600043E RID: 1086 RVA: 0x00004147 File Offset: 0x00002547
		// (set) Token: 0x0600043F RID: 1087 RVA: 0x00004151 File Offset: 0x00002551
		private Label _lblContarFilas;
		internal virtual Label lblContarFilas
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170001BE RID: 446
		// (get) Token: 0x06000440 RID: 1088 RVA: 0x0000415A File Offset: 0x0000255A
		// (set) Token: 0x06000441 RID: 1089 RVA: 0x00004164 File Offset: 0x00002564
		private Label _lblTotalAlimentos;
		internal virtual Label lblTotalAlimentos
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170001BF RID: 447
		// (get) Token: 0x06000442 RID: 1090 RVA: 0x0000416D File Offset: 0x0000256D
		// (set) Token: 0x06000443 RID: 1091 RVA: 0x00004177 File Offset: 0x00002577
		private Label _lblTotalBebidas;
		internal virtual Label lblTotalBebidas
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170001C0 RID: 448
		// (get) Token: 0x06000444 RID: 1092 RVA: 0x00004180 File Offset: 0x00002580
		// (set) Token: 0x06000445 RID: 1093 RVA: 0x0000418A File Offset: 0x0000258A
		private Label _lblTotalOtros;
		internal virtual Label lblTotalOtros
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170001C1 RID: 449
		// (get) Token: 0x06000446 RID: 1094 RVA: 0x00004193 File Offset: 0x00002593
		// (set) Token: 0x06000447 RID: 1095 RVA: 0x0000419D File Offset: 0x0000259D
		private Label _lblTotalOtrosSinDescuento;
		internal virtual Label lblTotalOtrosSinDescuento
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170001C2 RID: 450
		// (get) Token: 0x06000448 RID: 1096 RVA: 0x000041A6 File Offset: 0x000025A6
		// (set) Token: 0x06000449 RID: 1097 RVA: 0x000041B0 File Offset: 0x000025B0
		private Label _lblTotalBebidasDesc;
		internal virtual Label lblTotalBebidasDesc
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170001C3 RID: 451
		// (get) Token: 0x0600044A RID: 1098 RVA: 0x000041B9 File Offset: 0x000025B9
		// (set) Token: 0x0600044B RID: 1099 RVA: 0x000041C3 File Offset: 0x000025C3
		private Label _lblTotalAlimentosDescuento;
		internal virtual Label lblTotalAlimentosDescuento
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170001C4 RID: 452
		// (get) Token: 0x0600044C RID: 1100 RVA: 0x000041CC File Offset: 0x000025CC
		// (set) Token: 0x0600044D RID: 1101 RVA: 0x000041D6 File Offset: 0x000025D6
		private Panel _PanelBuscarProducto;
		internal virtual Panel PanelBuscarProducto
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170001C5 RID: 453
		// (get) Token: 0x0600044E RID: 1102 RVA: 0x000041DF File Offset: 0x000025DF
		// (set) Token: 0x0600044F RID: 1103 RVA: 0x000041E9 File Offset: 0x000025E9
		private Panel _Panel16;
		internal virtual Panel Panel16
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170001C6 RID: 454
		// (get) Token: 0x06000450 RID: 1104 RVA: 0x000041F2 File Offset: 0x000025F2
		// (set) Token: 0x06000451 RID: 1105 RVA: 0x000357A8 File Offset: 0x00033BA8
		private PictureBox _PictureBox2;
		internal virtual PictureBox PictureBox2
		{
			[CompilerGenerated]
			get
			{
				return this._PictureBox2;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.PictureBox2_Click);
				PictureBox pictureBox = this._PictureBox2;
				if (pictureBox != null)
				{
					pictureBox.Click -= eventHandler;
				}
				this._PictureBox2 = value;
				pictureBox = this._PictureBox2;
				if (pictureBox != null)
				{
					pictureBox.Click += eventHandler;
				}
			}
		}

		// Token: 0x170001C7 RID: 455
		// (get) Token: 0x06000452 RID: 1106 RVA: 0x000041FC File Offset: 0x000025FC
		// (set) Token: 0x06000453 RID: 1107 RVA: 0x00004206 File Offset: 0x00002606
		private Panel _Panel1;
		internal virtual Panel Panel1
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170001C8 RID: 456
		// (get) Token: 0x06000454 RID: 1108 RVA: 0x0000420F File Offset: 0x0000260F
		// (set) Token: 0x06000455 RID: 1109 RVA: 0x000357EC File Offset: 0x00033BEC
		private TextBox _txtBuscarProducto;
		internal virtual TextBox txtBuscarProducto
		{
			[CompilerGenerated]
			get
			{
				return this._txtBuscarProducto;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.txtBuscarProducto_TextChanged);
				EventHandler eventHandler2 = new EventHandler(this.txtBuscarProducto_Click);
				EventHandler eventHandler3 = new EventHandler(this.txtBuscarProducto_Enter);
				TextBox textBox = this._txtBuscarProducto;
				if (textBox != null)
				{
					textBox.TextChanged -= eventHandler;
					textBox.Click -= eventHandler2;
					textBox.Enter -= eventHandler3;
				}
				this._txtBuscarProducto = value;
				textBox = this._txtBuscarProducto;
				if (textBox != null)
				{
					textBox.TextChanged += eventHandler;
					textBox.Click += eventHandler2;
					textBox.Enter += eventHandler3;
				}
			}
		}

		// Token: 0x170001C9 RID: 457
		// (get) Token: 0x06000456 RID: 1110 RVA: 0x00004219 File Offset: 0x00002619
		// (set) Token: 0x06000457 RID: 1111 RVA: 0x00035868 File Offset: 0x00033C68
		private PictureBox _PictureBox3;
		internal virtual PictureBox PictureBox3
		{
			[CompilerGenerated]
			get
			{
				return this._PictureBox3;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.PictureBox3_Click);
				PictureBox pictureBox = this._PictureBox3;
				if (pictureBox != null)
				{
					pictureBox.Click -= eventHandler;
				}
				this._PictureBox3 = value;
				pictureBox = this._PictureBox3;
				if (pictureBox != null)
				{
					pictureBox.Click += eventHandler;
				}
			}
		}

		// Token: 0x170001CA RID: 458
		// (get) Token: 0x06000458 RID: 1112 RVA: 0x00004223 File Offset: 0x00002623
		// (set) Token: 0x06000459 RID: 1113 RVA: 0x0000422D File Offset: 0x0000262D
		private Panel _Panel17;
		internal virtual Panel Panel17
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170001CB RID: 459
		// (get) Token: 0x0600045A RID: 1114 RVA: 0x00004236 File Offset: 0x00002636
		// (set) Token: 0x0600045B RID: 1115 RVA: 0x000358AC File Offset: 0x00033CAC
		private DataGridView _dgwProductos;
		internal virtual DataGridView dgwProductos
		{
			[CompilerGenerated]
			get
			{
				return this._dgwProductos;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				DataGridViewCellEventHandler dataGridViewCellEventHandler = new DataGridViewCellEventHandler(this.dgwProductos_CellValueChanged);
				DataGridViewCellEventHandler dataGridViewCellEventHandler2 = new DataGridViewCellEventHandler(this.dgwProductos_CellClick);
				DataGridViewCellMouseEventHandler dataGridViewCellMouseEventHandler = new DataGridViewCellMouseEventHandler(this.dgwProductos_CellMouseClick);
				DataGridView dataGridView = this._dgwProductos;
				if (dataGridView != null)
				{
					dataGridView.CellValueChanged -= dataGridViewCellEventHandler;
					dataGridView.CellClick -= dataGridViewCellEventHandler2;
					dataGridView.CellMouseClick -= dataGridViewCellMouseEventHandler;
				}
				this._dgwProductos = value;
				dataGridView = this._dgwProductos;
				if (dataGridView != null)
				{
					dataGridView.CellValueChanged += dataGridViewCellEventHandler;
					dataGridView.CellClick += dataGridViewCellEventHandler2;
					dataGridView.CellMouseClick += dataGridViewCellMouseEventHandler;
				}
			}
		}

		// Token: 0x170001CC RID: 460
		// (get) Token: 0x0600045C RID: 1116 RVA: 0x00004240 File Offset: 0x00002640
		// (set) Token: 0x0600045D RID: 1117 RVA: 0x0000424A File Offset: 0x0000264A
		private CheckBox _chkRenumerar;
		internal virtual CheckBox chkRenumerar
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170001CD RID: 461
		// (get) Token: 0x0600045E RID: 1118 RVA: 0x00004253 File Offset: 0x00002653
		// (set) Token: 0x0600045F RID: 1119 RVA: 0x0000425D File Offset: 0x0000265D
		private ProgressBar _progBar;
		internal virtual ProgressBar progBar
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170001CE RID: 462
		// (get) Token: 0x06000460 RID: 1120 RVA: 0x00004266 File Offset: 0x00002666
		// (set) Token: 0x06000461 RID: 1121 RVA: 0x00004270 File Offset: 0x00002670
		private Label _lblRefolear;
		internal virtual Label lblRefolear
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170001CF RID: 463
		// (get) Token: 0x06000462 RID: 1122 RVA: 0x00004279 File Offset: 0x00002679
		// (set) Token: 0x06000463 RID: 1123 RVA: 0x00004283 File Offset: 0x00002683
		private Label _lblIdEstacion;
		internal virtual Label lblIdEstacion
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170001D0 RID: 464
		// (get) Token: 0x06000464 RID: 1124 RVA: 0x0000428C File Offset: 0x0000268C
		// (set) Token: 0x06000465 RID: 1125 RVA: 0x00004296 File Offset: 0x00002696
		private Label _lblMesero;
		internal virtual Label lblMesero
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170001D1 RID: 465
		// (get) Token: 0x06000466 RID: 1126 RVA: 0x0000429F File Offset: 0x0000269F
		// (set) Token: 0x06000467 RID: 1127 RVA: 0x000042A9 File Offset: 0x000026A9
		private Label _lblidturno_cierre;
		internal virtual Label lblidturno_cierre
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170001D2 RID: 466
		// (get) Token: 0x06000468 RID: 1128 RVA: 0x000042B2 File Offset: 0x000026B2
		// (set) Token: 0x06000469 RID: 1129 RVA: 0x000042BC File Offset: 0x000026BC
		private Label _lblFechadelProducto;
		internal virtual Label lblFechadelProducto
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170001D3 RID: 467
		// (get) Token: 0x0600046A RID: 1130 RVA: 0x000042C5 File Offset: 0x000026C5
		// (set) Token: 0x0600046B RID: 1131 RVA: 0x000042CF File Offset: 0x000026CF
		private Panel _PanelVariables;
		internal virtual Panel PanelVariables
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170001D4 RID: 468
		// (get) Token: 0x0600046C RID: 1132 RVA: 0x000042D8 File Offset: 0x000026D8
		// (set) Token: 0x0600046D RID: 1133 RVA: 0x000042E2 File Offset: 0x000026E2
		private DateTimePicker _dateHoraFin;
		internal virtual DateTimePicker dateHoraFin
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170001D5 RID: 469
		// (get) Token: 0x0600046E RID: 1134 RVA: 0x000042EB File Offset: 0x000026EB
		// (set) Token: 0x0600046F RID: 1135 RVA: 0x000042F5 File Offset: 0x000026F5
		private DateTimePicker _dateHoraIni;
		internal virtual DateTimePicker dateHoraIni
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170001D6 RID: 470
		// (get) Token: 0x06000470 RID: 1136 RVA: 0x000042FE File Offset: 0x000026FE
		// (set) Token: 0x06000471 RID: 1137 RVA: 0x00004308 File Offset: 0x00002708
		private Label _Label10;
		internal virtual Label Label10
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170001D7 RID: 471
		// (get) Token: 0x06000472 RID: 1138 RVA: 0x00004311 File Offset: 0x00002711
		// (set) Token: 0x06000473 RID: 1139 RVA: 0x0000431B File Offset: 0x0000271B
		private Label _Label11;
		internal virtual Label Label11
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170001D8 RID: 472
		// (get) Token: 0x06000474 RID: 1140 RVA: 0x00004324 File Offset: 0x00002724
		// (set) Token: 0x06000475 RID: 1141 RVA: 0x0000432E File Offset: 0x0000272E
		private GroupBox _GroupBox1;
		internal virtual GroupBox GroupBox1
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170001D9 RID: 473
		// (get) Token: 0x06000476 RID: 1142 RVA: 0x00004337 File Offset: 0x00002737
		// (set) Token: 0x06000477 RID: 1143 RVA: 0x00004341 File Offset: 0x00002741
		private DateTimePicker _dateFechaFin;
		internal virtual DateTimePicker dateFechaFin
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170001DA RID: 474
		// (get) Token: 0x06000478 RID: 1144 RVA: 0x0000434A File Offset: 0x0000274A
		// (set) Token: 0x06000479 RID: 1145 RVA: 0x00004354 File Offset: 0x00002754
		private Label _Label13;
		internal virtual Label Label13
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170001DB RID: 475
		// (get) Token: 0x0600047A RID: 1146 RVA: 0x0000435D File Offset: 0x0000275D
		// (set) Token: 0x0600047B RID: 1147 RVA: 0x00004367 File Offset: 0x00002767
		private DateTimePicker _dateFechaIni;
		internal virtual DateTimePicker dateFechaIni
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170001DC RID: 476
		// (get) Token: 0x0600047C RID: 1148 RVA: 0x00004370 File Offset: 0x00002770
		// (set) Token: 0x0600047D RID: 1149 RVA: 0x0000437A File Offset: 0x0000277A
		private Label _Label12;
		internal virtual Label Label12
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170001DD RID: 477
		// (get) Token: 0x0600047E RID: 1150 RVA: 0x00004383 File Offset: 0x00002783
		// (set) Token: 0x0600047F RID: 1151 RVA: 0x00035928 File Offset: 0x00033D28
		private ComboBox _ComboBox1;
		internal virtual ComboBox ComboBox1
		{
			[CompilerGenerated]
			get
			{
				return this._ComboBox1;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.ComboBox1_SelectedIndexChanged);
				ComboBox comboBox = this._ComboBox1;
				if (comboBox != null)
				{
					comboBox.SelectedIndexChanged -= eventHandler;
				}
				this._ComboBox1 = value;
				comboBox = this._ComboBox1;
				if (comboBox != null)
				{
					comboBox.SelectedIndexChanged += eventHandler;
				}
			}
		}

		// Token: 0x170001DE RID: 478
		// (get) Token: 0x06000480 RID: 1152 RVA: 0x0000438D File Offset: 0x0000278D
		// (set) Token: 0x06000481 RID: 1153 RVA: 0x00004397 File Offset: 0x00002797
		private Label _Label9;
		internal virtual Label Label9
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170001DF RID: 479
		// (get) Token: 0x06000482 RID: 1154 RVA: 0x000043A0 File Offset: 0x000027A0
		// (set) Token: 0x06000483 RID: 1155 RVA: 0x0003596C File Offset: 0x00033D6C
		private ComboBox _cmbAnio;
		internal virtual ComboBox cmbAnio
		{
			[CompilerGenerated]
			get
			{
				return this._cmbAnio;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.cmbAnio_SelectedIndexChanged);
				ComboBox comboBox = this._cmbAnio;
				if (comboBox != null)
				{
					comboBox.SelectedIndexChanged -= eventHandler;
				}
				this._cmbAnio = value;
				comboBox = this._cmbAnio;
				if (comboBox != null)
				{
					comboBox.SelectedIndexChanged += eventHandler;
				}
			}
		}

		// Token: 0x170001E0 RID: 480
		// (get) Token: 0x06000484 RID: 1156 RVA: 0x000043AA File Offset: 0x000027AA
		// (set) Token: 0x06000485 RID: 1157 RVA: 0x000043B4 File Offset: 0x000027B4
		private Label _Label14;
		internal virtual Label Label14
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170001E1 RID: 481
		// (get) Token: 0x06000486 RID: 1158 RVA: 0x000043BD File Offset: 0x000027BD
		// (set) Token: 0x06000487 RID: 1159 RVA: 0x000043C7 File Offset: 0x000027C7
		private Label _lblEfectivoTurno1;
		internal virtual Label lblEfectivoTurno1
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170001E2 RID: 482
		// (get) Token: 0x06000488 RID: 1160 RVA: 0x000043D0 File Offset: 0x000027D0
		// (set) Token: 0x06000489 RID: 1161 RVA: 0x000043DA File Offset: 0x000027DA
		private Label _Label19;
		internal virtual Label Label19
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x0600048A RID: 1162 RVA: 0x000359B0 File Offset: 0x00033DB0
		private void frmEditarTicketvb_Load(object sender, EventArgs e)
		{
			this.llenaCombos();
			this.ComboBoxIdEmpresa.Enabled = false;
			this.txtSerie.Enabled = false;
			this.txtBuscarFolio.Text = "Buscar Folio...";
			this.iniciaGridFolio();
			this.txtDescuento.Enabled = false;
			this.txtPropina.Enabled = false;
			this.txtSubtotal.Enabled = false;
			this.txtTotal.Enabled = false;
			this.txtFechadelTicket.Enabled = false;
			this.txtEfectivo.Enabled = false;
			this.txtTarjeta.Enabled = false;
			this.txtotros.Enabled = false;
			this.txtvales.Enabled = false;
			this.txtPersonas.Text = "0";
			this.TxtFacturado.Text = "N/A";
			this.txtFechadelTicket.Text = "N/A";
			this.txtEfectivo.Text = "$ 0.00";
			this.txtTarjeta.Text = "$ 0.00";
			this.txtvales.Text = "$ 0.00";
			this.txtotros.Text = "$ 0.00";
			this.txtDescuento.Text = "$ 0.00";
			this.txtPropina.Text = "$ 0.00";
			this.txtSubtotal.Text = "$ 0.00";
			this.txtTotal.Text = "$ 0.00";
			this.txtSerie.Text = "N/A";
			this.PanelBuscarProducto.Visible = false;
			this.btnAplicar.Visible = false;
			this.BtnAgregarProducto.Visible = false;
			this.btnEliminarProducto.Visible = false;
			this.PanelVariables.Visible = false;
			this.dateHoraFin.Text = "05:59:59 a. m.";
			this.dateHoraIni.Text = "06:00:00 a. m.";
			this.dateFechaIni.Text = Conversions.ToString(this.dateFechaIni.MinDate);
			this.dateFechaFin.Text = Conversions.ToString(this.dateFechaFin.MinDate);
			this.dateHoraFin.Enabled = false;
			this.dateHoraIni.Enabled = false;
			this.dateFechaIni.Enabled = false;
			this.dateFechaFin.Enabled = false;
			this.PictureBox1.Visible = false;
			this.txtBuscarFolio.Enabled = false;
			this.txtPersonas.Enabled = false;
			this.txtFechadelTicket.Enabled = false;
			this.TxtFacturado.Enabled = false;
			this.ComboBox1.Enabled = false;
			this.DoubleBufferedASD(this.dgvNotas, true);
		}

		// Token: 0x0600048B RID: 1163 RVA: 0x000020A9 File Offset: 0x000004A9
		private void lblFolio_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x0600048C RID: 1164 RVA: 0x00003CCD File Offset: 0x000020CD
		private void btnCancelar_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x0600048D RID: 1165 RVA: 0x00035C64 File Offset: 0x00034064
		private void iniciaGridFolio()
		{
			DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn = new DataGridViewCheckBoxColumn();
			this.dgvNotas.Rows.Clear();
			this.dgvNotas.ColumnCount = 30;
			this.dgvNotas.Columns[0].Name = "id_nota";
			this.dgvNotas.Columns[0].Visible = false;
			this.dgvNotas.Columns[1].Name = "Mov.";
			this.dgvNotas.Columns[1].Width = 60;
			this.dgvNotas.Columns[2].Name = "Cantidad";
			this.dgvNotas.Columns[2].Width = 60;
			this.dgvNotas.Columns[3].Name = "Clave";
			this.dgvNotas.Columns[3].Width = 70;
			this.dgvNotas.Columns[3].Visible = false;
			this.dgvNotas.Columns[4].Name = "Descripcion del Producto";
			this.dgvNotas.Columns[4].Width = 200;
			this.dgvNotas.Columns[5].Name = "Descuento Producto %";
			this.dgvNotas.Columns[5].Width = 70;
			this.dgvNotas.Columns[6].Name = "Precio C/Descuento S/IVA";
			this.dgvNotas.Columns[6].Width = 80;
			this.dgvNotas.Columns[7].Name = "Precio C/Descuento C/IVA";
			this.dgvNotas.Columns[7].Width = 80;
			this.dgvNotas.Columns[8].Name = "Fecha";
			this.dgvNotas.Columns[8].Visible = false;
			this.dgvNotas.Columns[8].Width = 80;
			this.dgvNotas.Columns[9].Name = "Personas";
			this.dgvNotas.Columns[9].Visible = false;
			this.dgvNotas.Columns[9].Width = 80;
			this.dgvNotas.Columns[10].Name = "Descuento";
			this.dgvNotas.Columns[10].Visible = false;
			this.dgvNotas.Columns[10].Width = 80;
			this.dgvNotas.Columns[11].Name = "Subtotal";
			this.dgvNotas.Columns[11].Visible = false;
			this.dgvNotas.Columns[11].Width = 80;
			this.dgvNotas.Columns[12].Name = "Total";
			this.dgvNotas.Columns[12].Visible = false;
			this.dgvNotas.Columns[12].Width = 80;
			this.dgvNotas.Columns[13].Name = "PROPINA";
			this.dgvNotas.Columns[13].Visible = false;
			this.dgvNotas.Columns[13].Width = 80;
			this.dgvNotas.Columns[14].Name = "TARJETA";
			this.dgvNotas.Columns[14].Visible = false;
			this.dgvNotas.Columns[14].Width = 80;
			this.dgvNotas.Columns[15].Name = "EFECTIVO";
			this.dgvNotas.Columns[15].Visible = false;
			this.dgvNotas.Columns[15].Width = 80;
			this.dgvNotas.Columns[16].Name = "VALES";
			this.dgvNotas.Columns[16].Visible = false;
			this.dgvNotas.Columns[16].Width = 80;
			this.dgvNotas.Columns[17].Name = "OTROS";
			this.dgvNotas.Columns[17].Visible = false;
			this.dgvNotas.Columns[17].Width = 80;
			this.dgvNotas.Columns[18].Name = "IMPUESTOS";
			this.dgvNotas.Columns[18].Visible = false;
			this.dgvNotas.Columns[18].Width = 80;
			this.dgvNotas.Columns[19].Name = "FACTURADO";
			this.dgvNotas.Columns[19].Visible = false;
			this.dgvNotas.Columns[19].Width = 80;
			this.dgvNotas.Columns[20].Name = "Precio de Venta";
			this.dgvNotas.Columns[20].Visible = true;
			this.dgvNotas.Columns[20].Width = 80;
			this.dgvNotas.Columns[21].Name = "ig_grupo";
			this.dgvNotas.Columns[21].Visible = false;
			this.dgvNotas.Columns[21].Width = 80;
			this.dgvNotas.Columns[22].Name = "idgrupo_clasificacion";
			this.dgvNotas.Columns[22].Visible = false;
			this.dgvNotas.Columns[22].Width = 80;
			this.dgvNotas.Columns[23].Name = "TotalAlimentos";
			this.dgvNotas.Columns[23].Visible = false;
			this.dgvNotas.Columns[23].Width = 80;
			this.dgvNotas.Columns[24].Name = "TotalBebidas";
			this.dgvNotas.Columns[24].Visible = false;
			this.dgvNotas.Columns[24].Width = 80;
			this.dgvNotas.Columns[25].Name = "TotalOtros";
			this.dgvNotas.Columns[25].Visible = false;
			this.dgvNotas.Columns[25].Width = 80;
			this.dgvNotas.Columns[26].Name = "TotalAlimentosSinDecs";
			this.dgvNotas.Columns[26].Visible = false;
			this.dgvNotas.Columns[26].Width = 80;
			this.dgvNotas.Columns[27].Name = "TotalBebidasSinDec";
			this.dgvNotas.Columns[27].Visible = false;
			this.dgvNotas.Columns[27].Width = 80;
			this.dgvNotas.Columns[28].Name = "TotalOtrosSinDec";
			this.dgvNotas.Columns[28].Visible = false;
			this.dgvNotas.Columns[28].Width = 80;
			this.dgvNotas.Columns[29].Name = "PrecioSinImpuestos";
			this.dgvNotas.Columns[29].Visible = false;
			this.dgvNotas.Columns[29].Width = 80;
			this.dgvNotas.DefaultCellStyle.Font = new Font("Microsoft Sans Serif", 7.85f, FontStyle.Regular);
			this.dgvNotas.ColumnHeadersDefaultCellStyle.Font = new Font("Microsoft Sans Serif", 7.85f, FontStyle.Regular);
			dataGridViewCheckBoxColumn.Width = 60;
			dataGridViewCheckBoxColumn.Name = "Eliminar";
			this.dgvNotas.Columns.Add(dataGridViewCheckBoxColumn);
			this.DoubleBufferedASD(this.dgvNotas, true);
		}

		// Token: 0x0600048E RID: 1166 RVA: 0x00010F50 File Offset: 0x0000F350
		public void DoubleBufferedASD(DataGridView dgv, bool setting)
		{
			Type type = dgv.GetType();
			PropertyInfo property = type.GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic);
			property.SetValue(dgv, setting, null);
		}

		// Token: 0x0600048F RID: 1167 RVA: 0x000365B0 File Offset: 0x000349B0
		private void llenaCombos()
		{
			SqlQuery sqlQuery = new SqlQuery();
			this.ComboBoxIdEmpresa.Items.Clear();
			this.txtSerie.Clear();
			SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery.execReader("Select distinct(idempresa) from empresas");
			while (sqlDataReader.Read())
			{
				this.ComboBoxIdEmpresa.Items.Add(sqlDataReader[0].ToString());
			}
			sqlDataReader = (SqlDataReader)sqlQuery.execReader("Select distinct(serie) from folios");
			this.txtSerie.Text = "Todas";
			while (sqlDataReader.Read())
			{
				this.txtSerie.Text = sqlDataReader[0].ToString();
			}
			sqlDataReader.Close();
			this.ComboBoxIdEmpresa.SelectedIndex = 0;
			sqlDataReader = (SqlDataReader)sqlQuery.execReader("Select distinct (b) from usuarioperfil");
			bool hasRows = sqlDataReader.HasRows;
			if (hasRows)
			{
				while (sqlDataReader.Read())
				{
					this.cmbAnio.Items.Add(sqlDataReader[0].ToString());
				}
			}
			sqlDataReader.Close();
		}

		// Token: 0x06000490 RID: 1168 RVA: 0x000366CC File Offset: 0x00034ACC
		private void txtBuscarFolio_TextChanged(object sender, EventArgs e)
		{
			bool flag = Operators.CompareString(this.txtBuscarFolio.Text, "", false) == 0;
			if (flag)
			{
				this.txtBuscarFolio.Text = "Buscar Folio...";
			}
		}

		// Token: 0x06000491 RID: 1169 RVA: 0x000020A9 File Offset: 0x000004A9
		private void PanelBot_Paint(object sender, PaintEventArgs e)
		{
		}

		// Token: 0x06000492 RID: 1170 RVA: 0x000020A9 File Offset: 0x000004A9
		private void PanelInformacion_Paint(object sender, PaintEventArgs e)
		{
		}

		// Token: 0x06000493 RID: 1171 RVA: 0x0003670C File Offset: 0x00034B0C
		private void BtnVolver_Click(object sender, EventArgs e)
		{
			base.Close();
			MyProject.Forms.main.btnEliminarProductos.BackColor = SystemColors.ActiveCaption;
			MyProject.Forms.main.btnEliminacionMasiva.BackColor = SystemColors.ActiveCaption;
			MyProject.Forms.main.BtnModificar1Ticket.BackColor = SystemColors.ActiveCaption;
			MyProject.Forms.main.BtnModificarTurnos.BackColor = SystemColors.ActiveCaption;
			MyProject.Forms.main.BtnReportes.BackColor = SystemColors.ActiveCaption;
			MyProject.Forms.main.btnPanico.BackColor = SystemColors.ActiveCaption;
			MyProject.Forms.main.BtnBitacora.BackColor = SystemColors.ActiveCaption;
			MyProject.Forms.main.btnConfiguracion.BackColor = SystemColors.ActiveCaption;
			MyProject.Forms.main.BtnRespaldar.BackColor = SystemColors.ActiveCaption;
		}

		// Token: 0x06000494 RID: 1172 RVA: 0x000020A9 File Offset: 0x000004A9
		private void txtBuscarFolio_Enter(object sender, EventArgs e)
		{
		}

		// Token: 0x06000495 RID: 1173 RVA: 0x0003680C File Offset: 0x00034C0C
		public void MostarReporte()
		{
			SqlQuery sqlQuery = new SqlQuery();
			string text = Conversions.ToDate(this.dateFechaIni.Text + " " + this.dateHoraIni.Text).ToString(Tools.strFormatoFechaLargo);
			string text2 = Conversions.ToDate(this.dateFechaFin.Text + " " + this.dateHoraFin.Text).ToString(Tools.strFormatoFechaLargo);
			string text3 = this.txtBuscarFolio.Text;
			string text4 = string.Concat(new string[] { "Select a.foliodet, a.movimiento , a.cantidad ,a.idproducto, e.descripcion , CONVERT(numeric(10,0),a.descuento) as descuento , convert(numeric(10,2), a.preciosinimpuestos * a.descuento / -100) + (a.preciosinimpuestos) as 'preciosinimpuestos', convert(numeric(10,2), a.precio * a.descuento / -100) + (a.precio) as 'precio' , \r\n                    c.fecha , c.nopersonas , c.descuentoimporte , c.subtotal , c.total , c.propina , c.tarjeta , c.efectivo , c.vales , c.otros ,a.impuesto1 , c.facturado , a.precio as 'Precio Catalogo',\r\n\t\t\t\t\tg.idgrupo , z.clasificacionventa , c.totalalimentos , c.totalbebidas , c.totalotros , c.totalalimentossindescuentos , c.totalbebidassindescuentos , c.totalotrossindescuentos , a.preciosinimpuestos as 'PrecioSinImpuestos' , a.idestacion  , a.idmeseroproducto , a.idturno_cierre , convert(datetime,a.hora) as hora\r\n                    from cheqdet A\r\n                    LEFT JOIN productos E on e.idproducto = a.idproducto\r\n                    LEFT JOIN CHEQUES C on c.folio= a.foliodet\r\n\t\t\t\t\tLEFT JOIN grupos G on g.idgrupo = e.idgrupo\r\n\t\t\t\t\tLEFT JOIN gruposiclasificacion Z on z.clasificacionventa = g.clasificacion\r\n                    where a.foliodet in ( select folio from cheques where numcheque='", text3, "' and fecha between '", text, "' and  '", text2, "') order by a.movimiento" });
			try
			{
				SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
				this.iniciaGridFolio();
				bool flag = !sqlDataReader.HasRows;
				if (flag)
				{
					Interaction.MsgBox("No existe el ticket en la base de datos o esta fuera del rango de tu licencia , verifica el folio que estas ingresando! ", MsgBoxStyle.Information, this.Text);
					this.txtPersonas.Text = "0";
					this.TxtFacturado.Text = "N/A";
					this.txtFechadelTicket.Text = "N/A";
					this.txtEfectivo.Text = "$ 0.00";
					this.txtTarjeta.Text = "$ 0.00";
					this.txtvales.Text = "$ 0.00";
					this.txtotros.Text = "$ 0.00";
					this.txtDescuento.Text = "$ 0.00";
					this.txtPropina.Text = "$ 0.00";
					this.txtSubtotal.Text = "$ 0.00";
					this.txtTotal.Text = "$ 0.00";
					this.txtSerie.Text = "N/A";
				}
				bool hasRows = sqlDataReader.HasRows;
				if (hasRows)
				{
				}
				while (sqlDataReader.Read())
				{
					string text5 = Conversions.ToString(sqlDataReader[0]);
					this.movimiento = Conversions.ToString(sqlDataReader[1]);
					string text6 = Conversions.ToString(sqlDataReader[2]);
					string text7 = Conversions.ToString(sqlDataReader[3]);
					string text8 = Conversions.ToString(sqlDataReader[4]);
					bool flag2 = Operators.ConditionalCompareObjectEqual(sqlDataReader[5], "0", false);
					string text9;
					if (flag2)
					{
						text9 = "0";
					}
					else
					{
						text9 = Conversions.ToString(sqlDataReader[5]);
					}
					double num = Conversions.ToDouble(sqlDataReader[6]);
					double num2 = Conversions.ToDouble(sqlDataReader[7]);
					string text10 = Conversions.ToString(sqlDataReader[8]);
					string text11 = Conversions.ToString(sqlDataReader[9]);
					double num3 = Conversions.ToDouble(sqlDataReader[10]);
					double num4 = Conversions.ToDouble(sqlDataReader[11]);
					double num5 = Conversions.ToDouble(sqlDataReader[12]);
					double num6 = Conversions.ToDouble(sqlDataReader[13]);
					double num7 = Conversions.ToDouble(sqlDataReader[14]);
					double num8 = Conversions.ToDouble(sqlDataReader[15]);
					double num9 = Conversions.ToDouble(sqlDataReader[15]);
					double num10 = Conversions.ToDouble(sqlDataReader[16]);
					double num11 = Conversions.ToDouble(sqlDataReader[17]);
					string text12 = Conversions.ToString(sqlDataReader[18]);
					bool flag3 = Operators.ConditionalCompareObjectEqual(sqlDataReader[19], 0, false);
					string text13;
					if (flag3)
					{
						text13 = "NO FACTURADO";
					}
					else
					{
						text13 = "FACTURADO";
					}
					double num12 = Conversions.ToDouble(sqlDataReader[20]);
					string text14 = Conversions.ToString(sqlDataReader[21]);
					string text15 = Conversions.ToString(sqlDataReader[22]);
					double num13 = Conversions.ToDouble(sqlDataReader[23]);
					double num14 = Conversions.ToDouble(sqlDataReader[24]);
					double num15 = Conversions.ToDouble(sqlDataReader[25]);
					double num16 = Conversions.ToDouble(sqlDataReader[26]);
					double num17 = Conversions.ToDouble(sqlDataReader[27]);
					double num18 = Conversions.ToDouble(sqlDataReader[28]);
					double num19 = Conversions.ToDouble(sqlDataReader[29]);
					string text16 = Conversions.ToString(sqlDataReader[30]);
					string text17 = Conversions.ToString(sqlDataReader[31]);
					string text18 = Conversions.ToString(sqlDataReader[32]);
					this.lblEfectivoTurno1.Text = num9.ToString("N2");
					string text19 = Conversions.ToString(sqlDataReader[33]);
					this.lblIdEstacion.Text = text16;
					this.lblMesero.Text = text17;
					this.lblidturno_cierre.Text = text18;
					this.lblFechadelProducto.Text = text19;
					this.lblFechadelProducto.Text = Conversions.ToDate(this.lblFechadelProducto.Text).ToString(Tools.strFormatoFechaLargo);
					this.lblidFoliodet.Text = text5;
					this.lblTotalAlimentos.Text = num13.ToString("N2");
					this.lblTotalBebidas.Text = num14.ToString("N2");
					this.lblTotalOtros.Text = num15.ToString("N2");
					this.lblTotalAlimentosDescuento.Text = num16.ToString("N2");
					this.lblTotalBebidasDesc.Text = num17.ToString("N2");
					this.lblTotalOtrosSinDescuento.Text = num18.ToString("N2");
					this.dgvNotas.Rows.Add(new object[]
					{
						text5,
						this.movimiento,
						text6,
						text7,
						text8,
						text9 + "% ",
						"$ " + num.ToString("N2"),
						"$ " + num2.ToString("N2"),
						text10,
						text11,
						"$ " + num3.ToString("N2"),
						"$ " + num4.ToString("N2"),
						"$ " + num5.ToString("N2"),
						"$ " + num6.ToString("N2"),
						"$ " + num7.ToString("N2"),
						"$ " + num8.ToString("N2"),
						"$ " + num10.ToString("N2"),
						"$ " + num11.ToString("N2"),
						text12,
						text13,
						"$ " + num12.ToString("N2"),
						text14,
						text15,
						"$ " + num13.ToString("N2"),
						"$ " + num14.ToString("N2"),
						"$ " + num15.ToString("N2"),
						"$ " + num16.ToString("N2"),
						"$ " + num17.ToString("N2"),
						"$ " + num18.ToString("N2"),
						"$ " + num19.ToString("N2")
					});
					this.txtFechadelTicket.Text = text10;
					this.txtPersonas.Text = text11;
					this.txtDescuento.Text = "$ " + num3.ToString("N2");
					this.txtPropina.Text = "$ " + num6.ToString("N2");
					this.txtSubtotal.Text = "$ " + num4.ToString("N2");
					this.txtTotal.Text = "$ " + num5.ToString("N2");
					this.TxtFacturado.Text = text13;
					this.txtEfectivo.Text = "$ " + num8.ToString("N2");
					this.txtTarjeta.Text = "$ " + num7.ToString("N2");
					this.txtvales.Text = "$ " + num10.ToString("N2");
					this.txtotros.Text = "$ " + num11.ToString("N2");
				}
				sqlDataReader.Close();
			}
			catch (Exception ex)
			{
			}
			try
			{
				foreach (object obj in ((IEnumerable)this.dgvNotas.Rows))
				{
					DataGridViewRow dataGridViewRow = (DataGridViewRow)obj;
					dataGridViewRow.Cells[5].Style.Font = new Font(this.dgvNotas.Font, FontStyle.Regular);
					dataGridViewRow.Cells[0].Style.Font = new Font(this.dgvNotas.Font, FontStyle.Regular);
					dataGridViewRow.Cells[1].Style.Font = new Font(this.dgvNotas.Font, FontStyle.Regular);
					dataGridViewRow.Cells[2].Style.Font = new Font(this.dgvNotas.Font, FontStyle.Regular);
					dataGridViewRow.Cells[3].Style.Font = new Font(this.dgvNotas.Font, FontStyle.Regular);
					dataGridViewRow.Cells[4].Style.Font = new Font(this.dgvNotas.Font, FontStyle.Regular);
					dataGridViewRow.Cells[6].Style.Font = new Font(this.dgvNotas.Font, FontStyle.Regular);
					dataGridViewRow.Cells[7].Style.Font = new Font(this.dgvNotas.Font, FontStyle.Regular);
					dataGridViewRow.Cells[8].Style.Font = new Font(this.dgvNotas.Font, FontStyle.Regular);
					dataGridViewRow.Cells[9].Style.Font = new Font(this.dgvNotas.Font, FontStyle.Regular);
					dataGridViewRow.Cells[10].Style.Font = new Font(this.dgvNotas.Font, FontStyle.Regular);
					dataGridViewRow.Cells[11].Style.Font = new Font(this.dgvNotas.Font, FontStyle.Regular);
					dataGridViewRow.Cells[12].Style.Font = new Font(this.dgvNotas.Font, FontStyle.Regular);
					dataGridViewRow.Cells[13].Style.Font = new Font(this.dgvNotas.Font, FontStyle.Regular);
					dataGridViewRow.Cells[18].Style.Font = new Font(this.dgvNotas.Font, FontStyle.Regular);
					dataGridViewRow.Cells[19].Style.Font = new Font(this.dgvNotas.Font, FontStyle.Regular);
					dataGridViewRow.Cells[20].Style.Font = new Font(this.dgvNotas.Font, FontStyle.Regular);
				}
			}
			finally
			{
				IEnumerator enumerator = default(IEnumerator);
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
			}
			bool flag4 = Operators.CompareString(this.TxtFacturado.Text, "FACTURADO", false) == 0;
			if (flag4)
			{
				Interaction.MsgBox("Esta ingresando un folio facturado no puedes editarlo , intenta con otro!", MsgBoxStyle.Information, this.Text);
				this.dgvNotas.Enabled = false;
				this.BtnAgregarProducto.Visible = false;
				this.btnEliminarProducto.Visible = false;
			}
			else
			{
				bool flag5 = Conversions.ToDouble(this.txtotros.Text) != 0.0;
				if (flag5)
				{
					Interaction.MsgBox("Esta ingresando un folio cobrado en OTROS no puedes editarlo ,Eliminado desde la eliminacion Masiva,  intenta con otro!", MsgBoxStyle.Information, this.Text);
					this.dgvNotas.Enabled = false;
					this.BtnAgregarProducto.Visible = false;
					this.btnEliminarProducto.Visible = false;
				}
				else
				{
					bool flag6 = (Conversions.ToDouble(this.txtTarjeta.Text) != 0.0) & (Conversions.ToDouble(this.txtEfectivo.Text) != 0.0);
					if (flag6)
					{
						Interaction.MsgBox("Esta ingresando un folio cobrado con Tarjeta y Efectivo puedes retirar productos para disminuir el efectivo!", MsgBoxStyle.Information, this.Text);
						this.dgvNotas.Enabled = true;
						this.BtnAgregarProducto.Visible = true;
						this.btnEliminarProducto.Visible = true;
					}
					else
					{
						bool flag7 = Conversions.ToDouble(this.txtTarjeta.Text) != 0.0;
						if (flag7)
						{
							Interaction.MsgBox("Esta ingresando un folio cobrado en Tarjeta no puedes editarlo , intenta con otro!", MsgBoxStyle.Information, this.Text);
							this.dgvNotas.Enabled = false;
							this.BtnAgregarProducto.Visible = false;
							this.btnEliminarProducto.Visible = false;
						}
						else
						{
							bool flag8 = Conversions.ToDouble(this.txtEfectivo.Text) != 0.0;
							if (flag8)
							{
								this.dgvNotas.Enabled = true;
								this.BtnAgregarProducto.Visible = true;
								this.btnEliminarProducto.Visible = true;
							}
						}
					}
				}
			}
			this.lblContarFilas.Text = Conversions.ToString(this.dgvNotas.RowCount);
			this.dgvNotas.DefaultCellStyle.Font = new Font("Microsoft Sans Serif", 7.85f, FontStyle.Regular);
			this.dgvNotas.ColumnHeadersDefaultCellStyle.Font = new Font("Microsoft Sans Serif", 7.85f, FontStyle.Regular);
		}

		// Token: 0x06000496 RID: 1174 RVA: 0x000043E3 File Offset: 0x000027E3
		private void txtBuscarFolio_Click(object sender, EventArgs e)
		{
			this.txtBuscarFolio.SelectAll();
		}

		// Token: 0x06000497 RID: 1175 RVA: 0x0003767C File Offset: 0x00035A7C
		private void PictureBox1_Click(object sender, EventArgs e)
		{
			this.MostarReporte();
			bool flag = Operators.CompareString(this.TxtFacturado.Text, "FACTURADO", false) == 0;
			if (flag)
			{
				this.dgvNotas.Enabled = false;
			}
			else
			{
				bool flag2 = (Conversions.ToDouble(this.txtTarjeta.Text) != 0.0) & (Conversions.ToDouble(this.txtEfectivo.Text) != 0.0);
				if (flag2)
				{
					this.dgvNotas.Enabled = true;
				}
				else
				{
					bool flag3 = Conversions.ToDouble(this.txtTarjeta.Text) != 0.0;
					if (flag3)
					{
						this.dgvNotas.Enabled = false;
					}
					else
					{
						bool flag4 = Conversions.ToDouble(this.txtEfectivo.Text) != 0.0;
						if (flag4)
						{
							this.dgvNotas.Enabled = true;
						}
						else
						{
							bool flag5 = Conversions.ToDouble(this.txtotros.Text) != 0.0;
							if (flag5)
							{
								this.dgvNotas.Enabled = true;
							}
						}
					}
				}
			}
		}

		// Token: 0x06000498 RID: 1176 RVA: 0x000020A9 File Offset: 0x000004A9
		private void Panel1_Paint(object sender, PaintEventArgs e)
		{
		}

		// Token: 0x06000499 RID: 1177 RVA: 0x000020A9 File Offset: 0x000004A9
		private void dgvNotas_CellContentClick(object sender, DataGridViewCellEventArgs e)
		{
		}

		// Token: 0x0600049A RID: 1178 RVA: 0x000377AC File Offset: 0x00035BAC
		private void dgvNotas_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			int rowIndex = e.RowIndex;
			bool flag = e.RowIndex >= 0 && e.ColumnIndex == 30;
			if (flag)
			{
				bool flag2 = Operators.ConditionalCompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["Eliminar"].Value, false, false);
				if (flag2)
				{
					this.dgvNotas.Rows[rowIndex].Cells["Eliminar"].Value = true;
					this.dgvNotas.Rows[rowIndex].DefaultCellStyle.BackColor = Color.Red;
					double num = Conversions.ToDouble(this.dgvNotas.Rows[rowIndex].Cells["Precio C/Descuento S/IVA"].Value);
					double num2 = Conversions.ToDouble(this.dgvNotas.Rows[rowIndex].Cells["Precio C/Descuento C/IVA"].Value);
					double num3 = Conversions.ToDouble(this.dgvNotas.Rows[rowIndex].Cells["PrecioSinImpuestos"].Value);
					TextBox textBox;
					(textBox = this.txtSubtotal).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) - Conversions.ToDouble(num.ToString("N2")));
					(textBox = this.txtTotal).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) - Conversions.ToDouble(num2.ToString("N2")));
					(textBox = this.txtEfectivo).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) - Conversions.ToDouble(num2.ToString("N2")));
					bool flag3 = Operators.ConditionalCompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["idgrupo_clasificacion"].Value, "2", false);
					if (flag3)
					{
						Label label;
						(label = this.lblTotalAlimentos).Text = Conversions.ToString(Conversions.ToDouble(label.Text) - Conversions.ToDouble(num.ToString("N2")));
						(label = this.lblTotalAlimentosDescuento).Text = Conversions.ToString(Conversions.ToDouble(label.Text) - Conversions.ToDouble(num3.ToString("N2")));
					}
					else
					{
						bool flag4 = Operators.ConditionalCompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["idgrupo_clasificacion"].Value, "1", false);
						if (flag4)
						{
							Label label;
							(label = this.lblTotalBebidas).Text = Conversions.ToString(Conversions.ToDouble(label.Text) - Conversions.ToDouble(num.ToString("N2")));
							(label = this.lblTotalBebidasDesc).Text = Conversions.ToString(Conversions.ToDouble(label.Text) - Conversions.ToDouble(num3.ToString("N2")));
						}
						else
						{
							bool flag5 = Operators.ConditionalCompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["idgrupo_clasificacion"].Value, "3", false);
							if (flag5)
							{
								Label label;
								(label = this.lblTotalOtros).Text = Conversions.ToString(Conversions.ToDouble(label.Text) - Conversions.ToDouble(num.ToString("N2")));
								(label = this.lblTotalOtrosSinDescuento).Text = Conversions.ToString(Conversions.ToDouble(label.Text) - Conversions.ToDouble(num3.ToString("N2")));
							}
						}
					}
				}
				else
				{
					this.dgvNotas.Rows[rowIndex].Cells["Eliminar"].Value = false;
					this.dgvNotas.Rows[rowIndex].DefaultCellStyle.BackColor = Color.White;
					TextBox textBox;
					(textBox = this.txtSubtotal).Text = Conversions.ToString(Operators.AddObject(textBox.Text, Operators.PlusObject(this.dgvNotas.Rows[rowIndex].Cells["Precio C/Descuento S/IVA"].Value)));
					(textBox = this.txtTotal).Text = Conversions.ToString(Operators.AddObject(textBox.Text, Operators.PlusObject(this.dgvNotas.Rows[rowIndex].Cells["Precio C/Descuento C/IVA"].Value)));
					(textBox = this.txtEfectivo).Text = Conversions.ToString(Operators.AddObject(textBox.Text, Operators.PlusObject(this.dgvNotas.Rows[rowIndex].Cells["Precio C/Descuento C/IVA"].Value)));
					bool flag6 = Operators.ConditionalCompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["idgrupo_clasificacion"].Value, "2", false);
					if (flag6)
					{
						Label label;
						(label = this.lblTotalAlimentos).Text = Conversions.ToString(Operators.AddObject(label.Text, Operators.PlusObject(this.dgvNotas.Rows[rowIndex].Cells["Precio C/Descuento S/IVA"].Value)));
						(label = this.lblTotalAlimentosDescuento).Text = Conversions.ToString(Operators.AddObject(label.Text, Operators.PlusObject(this.dgvNotas.Rows[rowIndex].Cells["PrecioSinImpuestos"].Value)));
					}
					else
					{
						bool flag7 = Operators.ConditionalCompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["idgrupo_clasificacion"].Value, "1", false);
						if (flag7)
						{
							Label label;
							(label = this.lblTotalBebidas).Text = Conversions.ToString(Operators.AddObject(label.Text, Operators.PlusObject(this.dgvNotas.Rows[rowIndex].Cells["Precio C/Descuento S/IVA"].Value)));
							(label = this.lblTotalBebidasDesc).Text = Conversions.ToString(Operators.AddObject(label.Text, Operators.PlusObject(this.dgvNotas.Rows[rowIndex].Cells["PrecioSinImpuestos"].Value)));
						}
						else
						{
							bool flag8 = Operators.ConditionalCompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["idgrupo_clasificacion"].Value, "3", false);
							if (flag8)
							{
								Label label;
								(label = this.lblTotalOtros).Text = Conversions.ToString(Operators.AddObject(label.Text, Operators.PlusObject(this.dgvNotas.Rows[rowIndex].Cells["Precio C/Descuento S/IVA"].Value)));
								(label = this.lblTotalOtrosSinDescuento).Text = Conversions.ToString(Operators.AddObject(label.Text, Operators.PlusObject(this.dgvNotas.Rows[rowIndex].Cells["PrecioSinImpuestos"].Value)));
							}
						}
					}
				}
				this.txtSubtotal.Text = "$ " + this.txtSubtotal.Text;
				this.txtTotal.Text = "$ " + this.txtTotal.Text;
				this.txtEfectivo.Text = "$ " + this.txtEfectivo.Text;
				this.lblContarFilas.Text = Conversions.ToString(this.dgvNotas.RowCount);
			}
			bool flag9 = Conversions.ToDouble(this.txtSubtotal.Text) < 0.0;
			if (flag9)
			{
				this.txtSubtotal.Text = "$ 0.00";
			}
			bool flag10 = Conversions.ToDouble(this.txtEfectivo.Text) < 1.0;
			if (flag10)
			{
				Interaction.MsgBox("El Efectivo no puede ser menor a $ 0.00 , Valida la informacion!", MsgBoxStyle.Information, this.Text);
			}
			this.dgvNotas.ClearSelection();
		}

		// Token: 0x0600049B RID: 1179 RVA: 0x00037FF8 File Offset: 0x000363F8
		private void btnEliminarProducto_Click(object sender, EventArgs e)
		{
			object obj = "SE ELIMINARÁN LOS PRODUCTOS SELECCIONADOS, Deseas continuar?";
			object obj2 = 276;
			object obj3 = "ATENCIÓN!!!";
			object obj4 = Interaction.MsgBox(RuntimeHelpers.GetObjectValue(obj), (MsgBoxStyle)Conversions.ToInteger(obj2), RuntimeHelpers.GetObjectValue(obj3));
			bool flag = Operators.ConditionalCompareObjectEqual(obj4, MsgBoxResult.Yes, false);
			if (flag)
			{
				SqlQuery sqlQuery = new SqlQuery();
				try
				{
					foreach (object obj5 in ((IEnumerable)this.dgvNotas.Rows))
					{
						DataGridViewRow dataGridViewRow = (DataGridViewRow)obj5;
						bool flag2 = Operators.ConditionalCompareObjectEqual(dataGridViewRow.Cells["Eliminar"].Value, true, false);
						if (flag2)
						{
							string text = Conversions.ToString(dataGridViewRow.Cells["id_nota"].Value);
							string text2 = Conversions.ToString(dataGridViewRow.Cells["Mov."].Value);
							double num = Conversions.ToDouble(this.txtSubtotal.Text);
							double num2 = Conversions.ToDouble(this.txtTotal.Text);
							double num3 = Conversions.ToDouble(this.txtTarjeta.Text);
							double num4 = Conversions.ToDouble(this.txtEfectivo.Text);
							double num5 = Conversions.ToDouble(this.txtvales.Text);
							double num6 = Conversions.ToDouble(this.txtotros.Text);
							double num7 = Conversions.ToDouble(this.lblTotalAlimentos.Text);
							double num8 = Conversions.ToDouble(this.lblTotalBebidas.Text);
							double num9 = Conversions.ToDouble(this.lblTotalOtros.Text);
							double num10 = Conversions.ToDouble(this.txtTotal.Text) - Conversions.ToDouble(this.txtSubtotal.Text);
							string text3 = this.lblTotalAlimentosDescuento.Text;
							double num11 = Conversions.ToDouble(this.lblTotalBebidasDesc.Text);
							double num12 = Conversions.ToDouble(this.lblTotalOtrosSinDescuento.Text);
							string text4 = this.lblidturno_cierre.Text;
							double num13 = Conversions.ToDouble(this.lblEfectivoTurno1.Text);
							try
							{
								string text5 = "ALTER SEQUENCE Numerar.CountBy1 RESTART";
								sqlQuery.execQuery(text5);
							}
							catch (Exception ex)
							{
							}
							SqlQuery sqlQuery2 = new SqlQuery();
							string text6 = "Select idformadepago from formasdepago where descripcion = 'Efectivo'";
							SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery.execReader(text6);
							bool hasRows = sqlDataReader.HasRows;
							if (hasRows)
							{
								sqlDataReader.Read();
								string text7 = Conversions.ToString(sqlDataReader[0]);
								try
								{
									string text5 = string.Concat(new string[] { "delete from chequespagos where idformadepago ='", text7, "' and folio in  ( ", text, ")" });
									sqlQuery.execQuery(text5);
								}
								catch (Exception ex2)
								{
								}
							}
							sqlDataReader.Close();
							try
							{
								string text5 = string.Concat(new string[]
								{
									"Update Turnos set Efectivo = Efectivo - ",
									num13.ToString(),
									"  where idturno = '",
									text4.ToString(),
									"' "
								});
								sqlQuery.execQuery(text5);
							}
							catch (Exception ex3)
							{
							}
							try
							{
								string text5 = string.Concat(new string[] { "delete from cheqdet where foliodet In ( ", text, ")  And movimiento In ( ", text2, ") " });
								sqlQuery.execQuery(text5);
							}
							catch (Exception ex4)
							{
							}
							try
							{
								string text5 = string.Concat(new string[]
								{
									"Update cheques Set total = '",
									num2.ToString(),
									"' , subtotal='",
									num.ToString(),
									"' ,  Tarjeta='",
									num3.ToString(),
									"' ,  Efectivo='",
									num4.ToString(),
									"',  Vales='",
									num5.ToString(),
									"' ,  Otros='",
									num6.ToString(),
									"'   where folio in  ( ",
									text,
									")"
								});
								sqlQuery.execQuery(text5);
							}
							catch (Exception ex5)
							{
							}
							string text8 = this.lblidturno_cierre.Text;
							try
							{
								string text5 = string.Concat(new string[]
								{
									"Update cheques set totalconpropina = '",
									num2.ToString(),
									"' , TotalConCargo='",
									num2.ToString(),
									"' ,  TotalConPropinaCargo='",
									num2.ToString(),
									"' ,  TotalSinDescuento='",
									num.ToString(),
									"',  SubtotalConDescuento='",
									num.ToString(),
									"' ,  totalalimentos='",
									num7.ToString(),
									"' ,  totalbebidas='",
									num8.ToString(),
									"' ,  totalotros='",
									num9.ToString(),
									"' ,  totalimpuesto1='",
									num10.ToString(),
									"' ,  totalimpuestod1='",
									num10.ToString(),
									"'    where folio in  ( ",
									text,
									")"
								});
								sqlQuery.execQuery(text5);
							}
							catch (Exception ex6)
							{
							}
							SqlQuery sqlQuery3 = new SqlQuery();
							string text9 = "Select idformadepago from formasdepago where descripcion = 'Efectivo'";
							SqlDataReader sqlDataReader2 = (SqlDataReader)sqlQuery.execReader(text9);
							bool hasRows2 = sqlDataReader2.HasRows;
							if (hasRows2)
							{
								while (sqlDataReader2.Read())
								{
									string text10 = Conversions.ToString(sqlDataReader2[0]);
									try
									{
										string text5 = string.Concat(new string[]
										{
											" insert into chequespagos (folio,idformadepago,importe,propina,tipodecambio,referencia,idturno_cierre,procesado,sistema_envio)\r\n                values ('",
											text.ToString(),
											"','",
											text10.ToString(),
											"','",
											num4.ToString(),
											"','0','1','','",
											text8.ToString(),
											"','1','1')"
										});
										sqlQuery.execQuery(text5);
									}
									catch (Exception ex7)
									{
									}
								}
							}
							sqlDataReader2.Close();
							try
							{
								string text5 = string.Concat(new string[]
								{
									"Update cheques set totalalimentossindescuentos = '",
									text3.ToString(),
									"' , totalbebidassindescuentos = '",
									num11.ToString(),
									"' , totalotrossindescuentos = '",
									num12.ToString(),
									"' where folio in  ( ",
									text,
									")"
								});
								sqlQuery.execQuery(text5);
							}
							catch (Exception ex8)
							{
							}
							try
							{
								string text5 = string.Concat(new string[]
								{
									"Update Turnos set Efectivo = Efectivo + ",
									num4.ToString(),
									"  where idturno = '",
									text4.ToString(),
									"' "
								});
								sqlQuery.execQuery(text5);
							}
							catch (Exception ex9)
							{
							}
						}
					}
				}
				finally
				{
					IEnumerator enumerator = default(IEnumerator);
					if (enumerator is IDisposable)
					{
						(enumerator as IDisposable).Dispose();
					}
				}
			}
			SqlQuery sqlQuery4 = new SqlQuery();
			try
			{
				foreach (object obj6 in ((IEnumerable)this.dgvNotas.Rows))
				{
					DataGridViewRow dataGridViewRow2 = (DataGridViewRow)obj6;
					bool flag3 = Operators.ConditionalCompareObjectEqual(dataGridViewRow2.Cells["Eliminar"].Value, true, false);
					if (flag3)
					{
						string text5 = "ALTER SEQUENCE Numerar.CountBy1 RESTART";
						sqlQuery4.execQuery(text5);
						string text = Conversions.ToString(dataGridViewRow2.Cells["id_nota"].Value);
						text5 = "Update cheqdet set movimiento = NEXT VALUE FOR Numerar.CountBy1 where foliodet in ( " + text + ")";
						sqlQuery4.execQuery(text5);
					}
				}
			}
			finally
			{
				IEnumerator enumerator2 = default(IEnumerator);
				if (enumerator2 is IDisposable)
				{
					(enumerator2 as IDisposable).Dispose();
				}
			}
			Interaction.MsgBox("Productos eliminados!", MsgBoxStyle.Information, this.Text);
			this.MostarReporte1();
			this.btnAplicar.Visible = true;
			this.BtnVolver.Visible = false;
			this.BtnAgregarProducto.Visible = false;
			this.btnEliminarProducto.Visible = false;
			this.PictureBox1.Visible = false;
		}

		// Token: 0x0600049C RID: 1180 RVA: 0x0003890C File Offset: 0x00036D0C
		private void btnAplicar_Click(object sender, EventArgs e)
		{
			SqlQuery sqlQuery = new SqlQuery();
			string text = this.txtPersonas.Text;
			string text2 = this.lblidFoliodet.Text;
			string text3 = this.lblContarFilas.Text;
			try
			{
				string text4 = string.Concat(new string[]
				{
					"Update cheques Set nopersonas = '",
					text.ToString(),
					"' where folio in  ( ",
					text2.ToString(),
					")"
				});
				sqlQuery.execQuery(text4);
			}
			catch (Exception ex)
			{
			}
			try
			{
				string text4 = "Update cheques set cambio=0  where folio in  ( " + text2.ToString() + ")";
				sqlQuery.execQuery(text4);
			}
			catch (Exception ex2)
			{
			}
			try
			{
				string text4 = string.Concat(new string[]
				{
					"Update cheques set totalarticulos = '",
					text3.ToString(),
					"' where folio in  ( ",
					text2.ToString(),
					")"
				});
				sqlQuery.execQuery(text4);
			}
			catch (Exception ex3)
			{
			}
			Interaction.MsgBox("Ticket guardado exitosamente! , Captura otro folio para seguir editando!", MsgBoxStyle.Information, this.Text);
			this.BtnVolver.Visible = true;
			this.btnAplicar.Visible = false;
			this.dgvNotas.Rows.Clear();
			this.txtPersonas.Text = "0";
			this.TxtFacturado.Text = "N/A";
			this.txtFechadelTicket.Text = "N/A";
			this.txtEfectivo.Text = "$ 0.00";
			this.txtTarjeta.Text = "$ 0.00";
			this.txtvales.Text = "$ 0.00";
			this.txtotros.Text = "$ 0.00";
			this.txtDescuento.Text = "$ 0.00";
			this.txtPropina.Text = "$ 0.00";
			this.txtSubtotal.Text = "$ 0.00";
			this.txtTotal.Text = "$ 0.00";
			this.txtSerie.Text = "N/A";
			this.txtBuscarFolio.Text = "BUSCAR FOLIO...";
			this.PictureBox1.Visible = true;
			this.btnEliminarProducto.Visible = false;
			this.BtnAgregarProducto.Visible = false;
			this.dgvNotas.Columns[30].Visible = true;
		}

		// Token: 0x0600049D RID: 1181 RVA: 0x00038BA0 File Offset: 0x00036FA0
		private void BtnAgregarProducto_Click(object sender, EventArgs e)
		{
			this.PanelBuscarProducto.Visible = true;
			this.btnAplicar.Visible = true;
			this.BtnVolver.Visible = false;
			this.iniciaGridProductos();
			this.txtBuscarProducto.Text = "BUSCAR PRODUCTO...";
		}

		// Token: 0x0600049E RID: 1182 RVA: 0x000043F2 File Offset: 0x000027F2
		private void PictureBox3_Click(object sender, EventArgs e)
		{
			this.PanelBuscarProducto.Visible = false;
		}

		// Token: 0x0600049F RID: 1183 RVA: 0x00038BF0 File Offset: 0x00036FF0
		private void iniciaGridProductos()
		{
			this.DoubleBufferedASD(this.dgwProductos, true);
			DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn = new DataGridViewCheckBoxColumn();
			this.dgwProductos.Rows.Clear();
			this.dgwProductos.ColumnCount = 30;
			this.dgwProductos.Columns[0].Name = "id_Producto";
			this.dgwProductos.Columns[0].Visible = false;
			this.dgwProductos.Columns[0].ReadOnly = true;
			this.dgwProductos.Columns[1].Name = "CANTIDAD";
			this.dgwProductos.Columns[1].Width = 60;
			this.dgwProductos.Columns[1].ReadOnly = false;
			this.dgwProductos.Columns[2].Name = "DESCRIPCION";
			this.dgwProductos.Columns[2].Width = 200;
			this.dgwProductos.Columns[2].ReadOnly = true;
			this.dgwProductos.Columns[3].Name = "DESCUENTO %";
			this.dgwProductos.Columns[3].Width = 70;
			this.dgwProductos.Columns[3].Visible = true;
			this.dgwProductos.Columns[3].ReadOnly = false;
			this.dgwProductos.Columns[4].Name = "PRECIO C/Descuento S/IVA";
			this.dgwProductos.Columns[4].Width = 70;
			this.dgwProductos.Columns[4].Visible = false;
			this.dgwProductos.Columns[4].ReadOnly = true;
			this.dgwProductos.Columns[5].Name = "Precio C/Descuento C/IVA";
			this.dgwProductos.Columns[5].Width = 70;
			this.dgwProductos.Columns[5].Visible = false;
			this.dgwProductos.Columns[5].ReadOnly = true;
			this.dgwProductos.Columns[6].Name = "PRECIO VENTA C/IVA";
			this.dgwProductos.Columns[6].Width = 80;
			this.dgwProductos.Columns[6].Visible = true;
			this.dgwProductos.Columns[6].ReadOnly = true;
			this.dgwProductos.Columns[7].Name = "PRECIO SIN IMPUESTOS C/DESCUENTO";
			this.dgwProductos.Columns[7].Width = 80;
			this.dgwProductos.Columns[7].Visible = true;
			this.dgwProductos.Columns[7].ReadOnly = true;
			this.dgwProductos.Columns[8].Name = "PRECIO CON IMPUESTOS C/DESCUENTO";
			this.dgwProductos.Columns[8].Visible = true;
			this.dgwProductos.Columns[8].Width = 80;
			this.dgwProductos.Columns[8].ReadOnly = true;
			this.dgwProductos.Columns[9].Name = "ID_Grupo";
			this.dgwProductos.Columns[9].Visible = false;
			this.dgwProductos.Columns[9].Width = 80;
			this.dgwProductos.Columns[10].Name = "Id_grupo_clasificacion";
			this.dgwProductos.Columns[10].Visible = false;
			this.dgwProductos.Columns[10].Width = 80;
			this.dgwProductos.Columns[11].Name = "Preciosinimpuestos";
			this.dgwProductos.Columns[11].Visible = false;
			this.dgwProductos.Columns[11].Width = 80;
			this.dgwProductos.Columns[12].Name = "Total";
			this.dgwProductos.Columns[12].Visible = false;
			this.dgwProductos.Columns[12].Width = 80;
			this.dgwProductos.Columns[13].Name = "Propina";
			this.dgwProductos.Columns[13].Visible = false;
			this.dgwProductos.Columns[13].Width = 80;
			this.dgwProductos.Columns[14].Name = "Tarjeta";
			this.dgwProductos.Columns[14].Visible = false;
			this.dgwProductos.Columns[14].Width = 80;
			this.dgwProductos.Columns[15].Name = "Efectivo";
			this.dgwProductos.Columns[15].Visible = false;
			this.dgwProductos.Columns[15].Width = 80;
			this.dgwProductos.Columns[16].Name = "Vales";
			this.dgwProductos.Columns[16].Visible = false;
			this.dgwProductos.Columns[16].Width = 80;
			this.dgwProductos.Columns[17].Name = "Otros";
			this.dgwProductos.Columns[17].Visible = false;
			this.dgwProductos.Columns[17].Width = 80;
			this.dgwProductos.Columns[18].Name = "Impuesto";
			this.dgwProductos.Columns[18].Visible = false;
			this.dgwProductos.Columns[18].Width = 80;
			this.dgwProductos.Columns[19].Name = "Facturado";
			this.dgwProductos.Columns[19].Visible = false;
			this.dgwProductos.Columns[19].Width = 80;
			this.dgwProductos.Columns[20].Name = "Precio de Venta";
			this.dgwProductos.Columns[20].Visible = false;
			this.dgwProductos.Columns[20].Width = 80;
			this.dgwProductos.Columns[21].Name = "ig_grupo";
			this.dgwProductos.Columns[21].Visible = false;
			this.dgwProductos.Columns[21].Width = 80;
			this.dgwProductos.Columns[22].Name = "idgrupo_clasificacion";
			this.dgwProductos.Columns[22].Visible = false;
			this.dgwProductos.Columns[22].Width = 80;
			this.dgwProductos.Columns[23].Name = "TotalAlimentos";
			this.dgwProductos.Columns[23].Visible = false;
			this.dgwProductos.Columns[23].Width = 80;
			this.dgwProductos.Columns[24].Name = "TotalBebidas";
			this.dgwProductos.Columns[24].Visible = false;
			this.dgwProductos.Columns[24].Width = 80;
			this.dgwProductos.Columns[25].Name = "TotalOtros";
			this.dgwProductos.Columns[25].Visible = false;
			this.dgwProductos.Columns[25].Width = 80;
			this.dgwProductos.Columns[26].Name = "TotalAlimentosSinDecs";
			this.dgwProductos.Columns[26].Visible = false;
			this.dgwProductos.Columns[26].Width = 80;
			this.dgwProductos.Columns[27].Name = "TotalBebidasSinDec";
			this.dgwProductos.Columns[27].Visible = false;
			this.dgwProductos.Columns[27].Width = 80;
			this.dgwProductos.Columns[28].Name = "TotalOtrosSinDec";
			this.dgwProductos.Columns[28].Visible = false;
			this.dgwProductos.Columns[28].Width = 80;
			this.dgwProductos.Columns[29].Name = "PrecioSinImpuestos";
			this.dgwProductos.Columns[29].Visible = false;
			this.dgwProductos.Columns[29].Width = 80;
			this.dgwProductos.DefaultCellStyle.Font = new Font("Microsoft Sans Serif", 7.85f, FontStyle.Regular);
			this.dgwProductos.ColumnHeadersDefaultCellStyle.Font = new Font("Microsoft Sans Serif", 7.85f, FontStyle.Regular);
			dataGridViewCheckBoxColumn.Width = 60;
			dataGridViewCheckBoxColumn.Name = "Agregar";
			this.dgwProductos.Columns.Add(dataGridViewCheckBoxColumn);
		}

		// Token: 0x060004A0 RID: 1184 RVA: 0x00039674 File Offset: 0x00037A74
		public void MostrarReporteProductos()
		{
			SqlQuery sqlQuery = new SqlQuery();
			string text = this.txtBuscarProducto.Text;
			string text2 = "SELECT a.idproducto ,a.Descripcion , b.preciosinimpuestos , b.precio , b.precio as 'Precio de Venta' , c.idgrupo , d.clasificacionventa , b.preciosinimpuestos  FROM productos A \r\n\t                Inner Join Productosdetalle B on b.idproducto = a.idproducto\r\n\t\t\t\t\tInner Join grupos c on c.idgrupo = a.idgrupo\r\n\t\t\t\t\tINNER JOIN gruposiclasificacion d on d.clasificacionventa = c.clasificacion\r\n        WHERE a.Descripcion Like '%" + this.txtBuscarProducto.Text + "%'";
			SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery.execReader(text2);
			this.iniciaGridProductos();
			this.DoubleBufferedASD(this.dgwProductos, true);
			bool hasRows = sqlDataReader.HasRows;
			if (hasRows)
			{
				while (sqlDataReader.Read())
				{
					string text3 = Conversions.ToString(sqlDataReader[0]);
					string text4 = Conversions.ToString(sqlDataReader[1]);
					double num = Conversions.ToDouble(sqlDataReader[2]);
					double num2 = Conversions.ToDouble(sqlDataReader[3]);
					double num3 = Conversions.ToDouble(sqlDataReader[4]);
					string text5 = Conversions.ToString(sqlDataReader[5]);
					string text6 = Conversions.ToString(sqlDataReader[6]);
					double num4 = Conversions.ToDouble(sqlDataReader[7]);
					this.dgwProductos.Rows.Add(new object[]
					{
						text3,
						"0",
						text4,
						"0",
						"$ " + num.ToString("N2"),
						"$ " + num2.ToString("N2"),
						"$ " + num3.ToString("N2"),
						"0.00",
						"0.00",
						text5,
						text6,
						num4
					});
				}
				sqlDataReader.Close();
				this.dgwProductos.DefaultCellStyle.Font = new Font("Microsoft Sans Serif", 7.85f, FontStyle.Regular);
			}
		}

		// Token: 0x060004A1 RID: 1185 RVA: 0x00039834 File Offset: 0x00037C34
		private void txtBuscarProducto_TextChanged(object sender, EventArgs e)
		{
			bool flag = Operators.CompareString(this.txtBuscarProducto.Text, "", false) == 0;
			if (flag)
			{
				this.txtBuscarProducto.Text = "Buscar Producto...";
			}
			this.MostrarReporteProductos();
		}

		// Token: 0x060004A2 RID: 1186 RVA: 0x00004402 File Offset: 0x00002802
		private void txtBuscarProducto_Click(object sender, EventArgs e)
		{
			this.txtBuscarProducto.SelectAll();
		}

		// Token: 0x060004A3 RID: 1187 RVA: 0x0003987C File Offset: 0x00037C7C
		private void dgwProductos_CellValueChanged(object sender, DataGridViewCellEventArgs e)
		{
			double num = 0.0;
			double num2 = 0.0;
			double num3 = 0.0;
			double num4 = 0.0;
			bool flag = this.dgwProductos[1, e.RowIndex].Value != null;
			if (flag)
			{
				num = Conversions.ToDouble(this.dgwProductos[1, e.RowIndex].Value);
			}
			bool flag2 = this.dgwProductos[4, e.RowIndex].Value != null;
			if (flag2)
			{
				num2 = Conversions.ToDouble(this.dgwProductos[4, e.RowIndex].Value);
			}
			bool flag3 = this.dgwProductos[3, e.RowIndex].Value != null;
			if (flag3)
			{
				num3 = Conversions.ToDouble(this.dgwProductos[3, e.RowIndex].Value);
			}
			bool flag4 = this.dgwProductos[7, e.RowIndex].Value != null;
			if (flag4)
			{
				num4 = Conversions.ToDouble(this.dgwProductos[7, e.RowIndex].Value);
			}
			double num5 = num * Conversions.ToDouble(num2.ToString("N2")) + num * Conversions.ToDouble(num2.ToString("N2")) * (-Conversions.ToDouble(num3.ToString("N2")) / 100.0);
			this.dgwProductos[7, e.RowIndex].Value = "$ " + num5.ToString("N2");
			num5 = 1.16 * Conversions.ToDouble(num4.ToString("N2"));
			this.dgwProductos[8, e.RowIndex].Value = "$ " + num5.ToString("N2");
		}

		// Token: 0x060004A4 RID: 1188 RVA: 0x00039A7C File Offset: 0x00037E7C
		private void dgwProductos_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			int rowIndex = e.RowIndex;
			bool flag = e.RowIndex >= 0 && e.ColumnIndex == 30;
			if (flag)
			{
				bool flag2 = Operators.ConditionalCompareObjectEqual(this.dgwProductos.Rows[rowIndex].Cells["Agregar"].Value, false, false);
				if (flag2)
				{
					this.dgwProductos.Rows[rowIndex].Cells["Agregar"].Value = true;
					this.dgwProductos.Rows[rowIndex].DefaultCellStyle.BackColor = Color.Red;
					double num = Conversions.ToDouble(this.dgwProductos.Rows[rowIndex].Cells["PRECIO SIN IMPUESTOS C/DESCUENTO"].Value);
					double num2 = Conversions.ToDouble(this.dgwProductos.Rows[rowIndex].Cells["PRECIO CON IMPUESTOS C/DESCUENTO"].Value);
					double num3 = Conversions.ToDouble(this.dgwProductos.Rows[rowIndex].Cells["Preciosinimpuestos"].Value);
					TextBox textBox;
					(textBox = this.txtSubtotal).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + Conversions.ToDouble(num.ToString("N2")));
					(textBox = this.txtTotal).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + Conversions.ToDouble(num2.ToString("N2")));
					(textBox = this.txtEfectivo).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + Conversions.ToDouble(num2.ToString("N2")));
					bool flag3 = Operators.ConditionalCompareObjectEqual(this.dgwProductos.Rows[rowIndex].Cells["Id_grupo_clasificacion"].Value, "2", false);
					if (flag3)
					{
						Label label;
						(label = this.lblTotalAlimentos).Text = Conversions.ToString(Conversions.ToDouble(label.Text) + Conversions.ToDouble(num.ToString("N2")));
						(label = this.lblTotalAlimentosDescuento).Text = Conversions.ToString(Conversions.ToDouble(label.Text) + Conversions.ToDouble(num3.ToString("N2")));
					}
					else
					{
						bool flag4 = Operators.ConditionalCompareObjectEqual(this.dgwProductos.Rows[rowIndex].Cells["Id_grupo_clasificacion"].Value, "1", false);
						if (flag4)
						{
							Label label;
							(label = this.lblTotalBebidas).Text = Conversions.ToString(Conversions.ToDouble(label.Text) + Conversions.ToDouble(num.ToString("N2")));
							(label = this.lblTotalBebidasDesc).Text = Conversions.ToString(Conversions.ToDouble(label.Text) + Conversions.ToDouble(num3.ToString("N2")));
						}
						else
						{
							bool flag5 = Operators.ConditionalCompareObjectEqual(this.dgwProductos.Rows[rowIndex].Cells["id_grupo_clasificacion"].Value, "3", false);
							if (flag5)
							{
								Label label;
								(label = this.lblTotalOtros).Text = Conversions.ToString(Conversions.ToDouble(label.Text) + Conversions.ToDouble(num.ToString("N2")));
								(label = this.lblTotalOtrosSinDescuento).Text = Conversions.ToString(Conversions.ToDouble(label.Text) + Conversions.ToDouble(num3.ToString("N2")));
							}
						}
					}
				}
				else
				{
					this.dgwProductos.Rows[rowIndex].Cells["Agregar"].Value = false;
					this.dgwProductos.Rows[rowIndex].DefaultCellStyle.BackColor = Color.White;
					TextBox textBox;
					(textBox = this.txtSubtotal).Text = Conversions.ToString(Operators.SubtractObject(textBox.Text, this.dgwProductos.Rows[rowIndex].Cells["PRECIO SIN IMPUESTOS C/DESCUENTO"].Value));
					(textBox = this.txtTotal).Text = Conversions.ToString(Operators.SubtractObject(textBox.Text, this.dgwProductos.Rows[rowIndex].Cells["PRECIO CON IMPUESTOS C/DESCUENTO"].Value));
					(textBox = this.txtEfectivo).Text = Conversions.ToString(Operators.SubtractObject(textBox.Text, this.dgwProductos.Rows[rowIndex].Cells["PRECIO CON IMPUESTOS C/DESCUENTO"].Value));
					this.txtSubtotal.Text = "$ " + this.txtSubtotal.Text;
					this.txtTotal.Text = "$ " + this.txtTotal.Text;
					this.txtEfectivo.Text = "$ " + this.txtEfectivo.Text;
					double num4 = Conversions.ToDouble(this.dgwProductos.Rows[rowIndex].Cells["PRECIO SIN IMPUESTOS C/DESCUENTO"].Value);
					double num5 = Conversions.ToDouble(this.dgwProductos.Rows[rowIndex].Cells["Preciosinimpuestos"].Value);
					bool flag6 = Operators.ConditionalCompareObjectEqual(this.dgwProductos.Rows[rowIndex].Cells["Id_grupo_clasificacion"].Value, "1", false);
					if (flag6)
					{
						Label label;
						(label = this.lblTotalBebidas).Text = Conversions.ToString(Conversions.ToDouble(label.Text) - Conversions.ToDouble(num4.ToString("N2")));
						(label = this.lblTotalBebidasDesc).Text = Conversions.ToString(Conversions.ToDouble(label.Text) - Conversions.ToDouble(num5.ToString("N2")));
					}
					else
					{
						bool flag7 = Operators.ConditionalCompareObjectEqual(this.dgwProductos.Rows[rowIndex].Cells["Id_grupo_clasificacion"].Value, "2", false);
						if (flag7)
						{
							Label label;
							(label = this.lblTotalAlimentos).Text = Conversions.ToString(Conversions.ToDouble(label.Text) - Conversions.ToDouble(num4.ToString("N2")));
							(label = this.lblTotalAlimentosDescuento).Text = Conversions.ToString(Conversions.ToDouble(label.Text) - Conversions.ToDouble(num5.ToString("N2")));
						}
						else
						{
							bool flag8 = Operators.ConditionalCompareObjectEqual(this.dgwProductos.Rows[rowIndex].Cells["id_grupo_clasificacion"].Value, "3", false);
							if (flag8)
							{
								Label label;
								(label = this.lblTotalOtros).Text = Conversions.ToString(Conversions.ToDouble(label.Text) - Conversions.ToDouble(num4.ToString("N2")));
								(label = this.lblTotalOtrosSinDescuento).Text = Conversions.ToString(Conversions.ToDouble(label.Text) - Conversions.ToDouble(num5.ToString("N2")));
							}
						}
					}
				}
			}
		}

		// Token: 0x060004A5 RID: 1189 RVA: 0x0003A1E8 File Offset: 0x000385E8
		private void dgwProductos_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
		{
			int rowIndex = e.RowIndex;
			bool flag = e.RowIndex >= 0 && e.ColumnIndex == 1;
			if (flag)
			{
				bool flag2 = Operators.ConditionalCompareObjectEqual(this.dgwProductos.Rows[rowIndex].Cells["Agregar"].Value, true, false);
				if (flag2)
				{
					this.dgwProductos.Rows[rowIndex].Cells["Agregar"].Value = false;
					this.dgwProductos.Rows[rowIndex].DefaultCellStyle.BackColor = Color.White;
					double num = Conversions.ToDouble(this.dgwProductos.Rows[rowIndex].Cells["PRECIO SIN IMPUESTOS C/DESCUENTO"].Value);
					double num2 = Conversions.ToDouble(this.dgwProductos.Rows[rowIndex].Cells["PRECIO CON IMPUESTOS C/DESCUENTO"].Value);
					double num3 = Conversions.ToDouble(this.dgwProductos.Rows[rowIndex].Cells["PRECIO SIN IMPUESTOS C/DESCUENTO"].Value);
					double num4 = Conversions.ToDouble(this.dgwProductos.Rows[rowIndex].Cells["PRECIO CON IMPUESTOS C/DESCUENTO"].Value);
					double num5 = Conversions.ToDouble(this.dgwProductos.Rows[rowIndex].Cells["Preciosinimpuestos"].Value);
					bool flag3 = Operators.ConditionalCompareObjectEqual(this.dgwProductos.Rows[rowIndex].Cells["Id_grupo_clasificacion"].Value, "2", false);
					if (flag3)
					{
						Label label;
						(label = this.lblTotalAlimentos).Text = Conversions.ToString(Conversions.ToDouble(label.Text) - Conversions.ToDouble(num3.ToString("N2")));
						(label = this.lblTotalAlimentosDescuento).Text = Conversions.ToString(Conversions.ToDouble(label.Text) - Conversions.ToDouble(num5.ToString("N2")));
					}
					else
					{
						bool flag4 = Operators.ConditionalCompareObjectEqual(this.dgwProductos.Rows[rowIndex].Cells["Id_grupo_clasificacion"].Value, "1", false);
						if (flag4)
						{
							Label label;
							(label = this.lblTotalBebidas).Text = Conversions.ToString(Conversions.ToDouble(label.Text) - Conversions.ToDouble(num3.ToString("N2")));
							(label = this.lblTotalBebidasDesc).Text = Conversions.ToString(Conversions.ToDouble(label.Text) - Conversions.ToDouble(num5.ToString("N2")));
						}
						else
						{
							bool flag5 = Operators.ConditionalCompareObjectEqual(this.dgwProductos.Rows[rowIndex].Cells["id_grupo_clasificacion"].Value, "3", false);
							if (flag5)
							{
								Label label;
								(label = this.lblTotalOtros).Text = Conversions.ToString(Conversions.ToDouble(label.Text) - Conversions.ToDouble(num3.ToString("N2")));
								(label = this.lblTotalOtrosSinDescuento).Text = Conversions.ToString(Conversions.ToDouble(label.Text) - Conversions.ToDouble(num5.ToString("N2")));
							}
						}
					}
					TextBox textBox;
					(textBox = this.txtSubtotal).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) - Conversions.ToDouble("$ " + num.ToString("N2")));
					(textBox = this.txtTotal).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) - Conversions.ToDouble("$ " + num2.ToString("N2")));
					(textBox = this.txtEfectivo).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) - Conversions.ToDouble("$ " + num2.ToString("N2")));
					this.txtSubtotal.Text = "$ " + this.txtSubtotal.Text;
					this.txtTotal.Text = "$ " + this.txtTotal.Text;
					this.txtEfectivo.Text = "$ " + this.txtEfectivo.Text;
				}
			}
			bool flag6 = e.RowIndex >= 0 && e.ColumnIndex == 3;
			if (flag6)
			{
				bool flag7 = Operators.ConditionalCompareObjectEqual(this.dgwProductos.Rows[rowIndex].Cells["Agregar"].Value, true, false);
				if (flag7)
				{
					this.dgwProductos.Rows[rowIndex].Cells["Agregar"].Value = false;
					this.dgwProductos.Rows[rowIndex].DefaultCellStyle.BackColor = Color.White;
					double num = Conversions.ToDouble(this.dgwProductos.Rows[rowIndex].Cells["PRECIO SIN IMPUESTOS C/DESCUENTO"].Value);
					double num2 = Conversions.ToDouble(this.dgwProductos.Rows[rowIndex].Cells["PRECIO CON IMPUESTOS C/DESCUENTO"].Value);
					double num6 = Conversions.ToDouble(this.dgwProductos.Rows[rowIndex].Cells["PRECIO SIN IMPUESTOS C/DESCUENTO"].Value);
					double num7 = Conversions.ToDouble(this.dgwProductos.Rows[rowIndex].Cells["Preciosinimpuestos"].Value);
					bool flag8 = Operators.ConditionalCompareObjectEqual(this.dgwProductos.Rows[rowIndex].Cells["Id_grupo_clasificacion"].Value, "1", false);
					if (flag8)
					{
						Label label;
						(label = this.lblTotalBebidas).Text = Conversions.ToString(Conversions.ToDouble(label.Text) - Conversions.ToDouble(num6.ToString("N2")));
						(label = this.lblTotalBebidasDesc).Text = Conversions.ToString(Conversions.ToDouble(label.Text) - Conversions.ToDouble(num7.ToString("N2")));
					}
					else
					{
						bool flag9 = Operators.ConditionalCompareObjectEqual(this.dgwProductos.Rows[rowIndex].Cells["Id_grupo_clasificacion"].Value, "2", false);
						if (flag9)
						{
							Label label;
							(label = this.lblTotalAlimentos).Text = Conversions.ToString(Conversions.ToDouble(label.Text) - Conversions.ToDouble(num6.ToString("N2")));
							(label = this.lblTotalAlimentosDescuento).Text = Conversions.ToString(Conversions.ToDouble(label.Text) - Conversions.ToDouble(num7.ToString("N2")));
						}
						else
						{
							bool flag10 = Operators.ConditionalCompareObjectEqual(this.dgwProductos.Rows[rowIndex].Cells["id_grupo_clasificacion"].Value, "3", false);
							if (flag10)
							{
								Label label;
								(label = this.lblTotalOtros).Text = Conversions.ToString(Conversions.ToDouble(label.Text) - Conversions.ToDouble(num6.ToString("N2")));
								(label = this.lblTotalOtrosSinDescuento).Text = Conversions.ToString(Conversions.ToDouble(label.Text) - Conversions.ToDouble(num7.ToString("N2")));
							}
						}
					}
					TextBox textBox;
					(textBox = this.txtSubtotal).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) - Conversions.ToDouble("$ " + num.ToString("N2")));
					(textBox = this.txtTotal).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) - Conversions.ToDouble("$ " + num2.ToString("N2")));
					(textBox = this.txtEfectivo).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) - Conversions.ToDouble("$ " + num2.ToString("N2")));
					this.txtSubtotal.Text = "$ " + this.txtSubtotal.Text;
					this.txtTotal.Text = "$ " + this.txtTotal.Text;
					this.txtEfectivo.Text = "$ " + this.txtEfectivo.Text;
				}
			}
		}

		// Token: 0x060004A6 RID: 1190 RVA: 0x0003AABC File Offset: 0x00038EBC
		private void PictureBox2_Click(object sender, EventArgs e)
		{
			object obj = "SE CARGARAN LOS PRODUCTOS SELECCIONADOS, Deseas continuar?";
			object obj2 = 276;
			object obj3 = "ATENCIÓN!!!";
			object obj4 = Interaction.MsgBox(RuntimeHelpers.GetObjectValue(obj), (MsgBoxStyle)Conversions.ToInteger(obj2), RuntimeHelpers.GetObjectValue(obj3));
			bool flag = Operators.ConditionalCompareObjectEqual(obj4, MsgBoxResult.Yes, false);
			if (flag)
			{
				SqlQuery sqlQuery = new SqlQuery();
				try
				{
					foreach (object obj5 in ((IEnumerable)this.dgwProductos.Rows))
					{
						DataGridViewRow dataGridViewRow = (DataGridViewRow)obj5;
						bool flag2 = Operators.ConditionalCompareObjectEqual(dataGridViewRow.Cells["Agregar"].Value, true, false);
						if (flag2)
						{
							string text = this.lblidFoliodet.Text;
							string text2 = Conversions.ToString(dataGridViewRow.Cells["CANTIDAD"].Value);
							string text3 = Conversions.ToString(dataGridViewRow.Cells["id_Producto"].Value);
							string text4 = Conversions.ToString(dataGridViewRow.Cells["DESCUENTO %"].Value);
							double num = Conversions.ToDouble(dataGridViewRow.Cells["Precio C/Descuento C/IVA"].Value);
							double num2 = Conversions.ToDouble(dataGridViewRow.Cells["PRECIO C/Descuento S/IVA"].Value);
							string text5 = this.lblIdEstacion.Text;
							string text6 = this.lblMesero.Text;
							double num3 = Conversions.ToDouble(dataGridViewRow.Cells["PRECIO VENTA C/IVA"].Value);
							string text7 = this.lblidturno_cierre.Text;
							string text8 = string.Concat(new string[]
							{
								"insert into cheqdet (\r\nFoliodet,\r\nmovimiento,\r\ncomanda,\r\ncantidad,\r\nidproducto,\r\ndescuento,\r\nprecio,\r\nimpuesto1,\r\nimpuesto2,\r\nimpuesto3,\r\npreciosinimpuestos,\r\ntiempo,\r\nhora,\r\nmodificador,\r\nmitad,\r\ncomentario,\r\nidestacion,\r\nusuariodescuento,\r\ncomentariodescuento,\r\nidtipodescuento,\r\nhoraproduccion,\r\nidproductocompuesto,\r\nproductocompuestoprincipal,\r\npreciocatalogo,\r\nmarcar,\r\nidmeseroproducto,\r\nprioridadproduccion,\r\nestatuspatin,\r\nidcortesia,\r\nnumerotarjeta,\r\nestadomonitor,\r\nllavemovto,\r\nhorameserofinalizado,\r\nmeserofinalizado,\r\nsistema_envio,\r\nidturno_cierre,\r\nprocesado,\r\npromovolumen,\r\niddispositivo,\r\nproductsyncidsr,\r\nsubtotalsrx,\r\ntotalsrx,\r\nidlistaprecio,\r\ntipocambio,\r\nidmovtobillar,\r\nimpuestoimporte3,\r\nestrateca_DiscountCode,\r\nestrateca_DiscountID,\r\nestrateca_DiscountAmount)\r\n\r\n\r\nValues(\r\n'",
								text.ToString(),
								"',\r\n0,\r\n'',\r\n'",
								text2.ToString(),
								"',\r\n'",
								text3.ToString(),
								"',\r\n'",
								text4.ToString(),
								"',\r\n'",
								num.ToString(),
								"',\r\n'16.0',\r\n'0.00',\r\n'0.00',\r\n'",
								num2.ToString(),
								"',\r\n'',\r\n'",
								this.lblFechadelProducto.Text,
								"',\r\n'0',\r\n'0',\r\n'',\r\n'",
								text5.ToString(),
								"',\r\n'',\r\n'',\r\n'',\r\nNULL,\r\n'',\r\n'0',\r\n'",
								num3.ToString(),
								"',\r\n        '0',\r\n'",
								text6.ToString(),
								"',\r\n        NULL,\r\n'0',\r\n        '',\r\n        '',\r\n        '0',\r\n        NULL,\r\nNULL,\r\nNULL,\r\n'1',\r\n'",
								text7.ToString(),
								"',\r\n        '1',\r\n        '0',\r\n        '-1',\r\n        '-1',\r\n        '-1.00000',\r\n        '-1.00000',\r\n        NULL,\r\nNULL,\r\n'0',\r\n        '0.00',\r\n        '',\r\n        '',\r\n        '0.00')"
							});
							sqlQuery.execQuery(text8);
						}
					}
				}
				finally
				{
					IEnumerator enumerator = default(IEnumerator);
					if (enumerator is IDisposable)
					{
						(enumerator as IDisposable).Dispose();
					}
				}
			}
			SqlQuery sqlQuery2 = new SqlQuery();
			try
			{
				foreach (object obj6 in ((IEnumerable)this.dgwProductos.Rows))
				{
					DataGridViewRow dataGridViewRow2 = (DataGridViewRow)obj6;
					bool flag3 = Operators.ConditionalCompareObjectEqual(dataGridViewRow2.Cells["Agregar"].Value, true, false);
					if (flag3)
					{
						string text = this.lblidFoliodet.Text;
						double num4 = Conversions.ToDouble(this.txtSubtotal.Text);
						double num5 = Conversions.ToDouble(this.txtTotal.Text);
						double num6 = Conversions.ToDouble(this.txtTarjeta.Text);
						double num7 = Conversions.ToDouble(this.txtEfectivo.Text);
						double num8 = Conversions.ToDouble(this.txtvales.Text);
						double num9 = Conversions.ToDouble(this.txtotros.Text);
						double num10 = Conversions.ToDouble(this.lblTotalAlimentos.Text);
						double num11 = Conversions.ToDouble(this.lblTotalBebidas.Text);
						double num12 = Conversions.ToDouble(this.lblTotalOtros.Text);
						double num13 = Conversions.ToDouble(this.txtTotal.Text) - Conversions.ToDouble(this.txtSubtotal.Text);
						string text9 = this.lblTotalAlimentosDescuento.Text;
						double num14 = Conversions.ToDouble(this.lblTotalBebidasDesc.Text);
						double num15 = Conversions.ToDouble(this.lblTotalOtrosSinDescuento.Text);
						string text10 = this.lblidturno_cierre.Text;
						double num16 = Conversions.ToDouble(this.lblEfectivoTurno1.Text);
						SqlQuery sqlQuery3 = new SqlQuery();
						string text11 = "Select idformadepago from formasdepago where descripcion = 'Efectivo'";
						SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery2.execReader(text11);
						bool hasRows = sqlDataReader.HasRows;
						if (hasRows)
						{
							while (sqlDataReader.Read())
							{
								string text12 = Conversions.ToString(sqlDataReader[0]);
								try
								{
									string text8 = string.Concat(new string[]
									{
										"delete from chequespagos where idformadepago ='",
										text12.ToString(),
										"' and folio in  ( ",
										text,
										")"
									});
									sqlQuery2.execQuery(text8);
								}
								catch (Exception ex)
								{
								}
							}
						}
						sqlDataReader.Close();
						try
						{
							string text8 = string.Concat(new string[]
							{
								"Update Turnos set Efectivo = Efectivo - ",
								num16.ToString(),
								"  where idturno = '",
								text10.ToString(),
								"' "
							});
							sqlQuery2.execQuery(text8);
						}
						catch (Exception ex2)
						{
						}
						try
						{
							string text8 = string.Concat(new string[]
							{
								"Update cheques Set total = '",
								num5.ToString(),
								"' , subtotal='",
								num4.ToString(),
								"' ,  Tarjeta='",
								num6.ToString(),
								"' ,  Efectivo='",
								num7.ToString(),
								"',  Vales='",
								num8.ToString(),
								"' ,  Otros='",
								num9.ToString(),
								"'   where folio in  ( ",
								text,
								")"
							});
							sqlQuery2.execQuery(text8);
						}
						catch (Exception ex3)
						{
						}
						try
						{
							string text8 = string.Concat(new string[]
							{
								"Update cheques set totalconpropina = '",
								num5.ToString(),
								"' , TotalConCargo='",
								num5.ToString(),
								"' ,  TotalConPropinaCargo='",
								num5.ToString(),
								"' ,  TotalSinDescuento='",
								num4.ToString(),
								"',  SubtotalConDescuento='",
								num4.ToString(),
								"' ,  totalalimentos='",
								num10.ToString(),
								"' ,  totalbebidas='",
								num11.ToString(),
								"' ,  totalotros='",
								num12.ToString(),
								"' ,  totalimpuesto1='",
								num13.ToString(),
								"' ,  totalimpuestod1='",
								num13.ToString(),
								"'    where folio in  ( ",
								text,
								")"
							});
							sqlQuery2.execQuery(text8);
						}
						catch (Exception ex4)
						{
						}
						SqlQuery sqlQuery4 = new SqlQuery();
						SqlDataReader sqlDataReader2 = (SqlDataReader)sqlQuery4.execReader(text11);
						bool hasRows2 = sqlDataReader2.HasRows;
						if (hasRows2)
						{
							while (sqlDataReader2.Read())
							{
								string text13 = Conversions.ToString(sqlDataReader2[0]);
								try
								{
									string text8 = string.Concat(new string[]
									{
										" insert into chequespagos (folio,idformadepago,importe,propina,tipodecambio,referencia,idturno_cierre,procesado,sistema_envio)\r\n                values ('",
										text.ToString(),
										"','",
										text13.ToString(),
										"','",
										num7.ToString(),
										"','0','1','','",
										text10.ToString(),
										"','1','1')"
									});
									sqlQuery2.execQuery(text8);
								}
								catch (Exception ex5)
								{
								}
							}
						}
						sqlDataReader2.Close();
						try
						{
							string text8 = string.Concat(new string[]
							{
								"Update cheques set totalalimentossindescuentos = '",
								text9.ToString(),
								"' , totalbebidassindescuentos = '",
								num14.ToString(),
								"' , totalotrossindescuentos = '",
								num15.ToString(),
								"' where folio in  ( ",
								text,
								")"
							});
							sqlQuery2.execQuery(text8);
						}
						catch (Exception ex6)
						{
						}
						try
						{
							string text8 = string.Concat(new string[]
							{
								"Update Turnos set Efectivo = Efectivo + ",
								num7.ToString(),
								"  where idturno = '",
								text10.ToString(),
								"' "
							});
							sqlQuery2.execQuery(text8);
						}
						catch (Exception ex7)
						{
						}
					}
				}
			}
			finally
			{
				IEnumerator enumerator2 = default(IEnumerator);
				if (enumerator2 is IDisposable)
				{
					(enumerator2 as IDisposable).Dispose();
				}
			}
			try
			{
				foreach (object obj7 in ((IEnumerable)this.dgwProductos.Rows))
				{
					DataGridViewRow dataGridViewRow3 = (DataGridViewRow)obj7;
					bool flag4 = Operators.ConditionalCompareObjectEqual(dataGridViewRow3.Cells["Agregar"].Value, true, false);
					if (flag4)
					{
						string text8 = "ALTER SEQUENCE Numerar.CountBy1 RESTART";
						sqlQuery2.execQuery(text8);
						string text = this.lblidFoliodet.Text;
						try
						{
							text8 = "Update cheqdet set movimiento = NEXT VALUE FOR Numerar.CountBy1 where foliodet in ( " + text + ")";
							sqlQuery2.execQuery(text8);
						}
						catch (Exception ex8)
						{
						}
						Interaction.MsgBox("Productos Cargados Exitosamente!", MsgBoxStyle.Information, this.Text);
					}
					this.PanelBuscarProducto.Visible = false;
					this.btnEliminarProducto.Visible = false;
					this.BtnAgregarProducto.Visible = false;
				}
			}
			finally
			{
				IEnumerator enumerator3 = default(IEnumerator);
				if (enumerator3 is IDisposable)
				{
					(enumerator3 as IDisposable).Dispose();
				}
			}
			this.PictureBox1.Visible = false;
			this.MostarReporteConCambios();
		}

		// Token: 0x060004A7 RID: 1191 RVA: 0x0003B584 File Offset: 0x00039984
		public void MostarReporteConCambios()
		{
			SqlQuery sqlQuery = new SqlQuery();
			string text = this.txtBuscarFolio.Text;
			string text2 = "Select a.foliodet, a.movimiento , a.cantidad ,a.idproducto, e.descripcion , CONVERT(numeric(10,0),a.descuento) as descuento , convert(numeric(10,2), a.preciosinimpuestos * a.descuento / -100) + (a.preciosinimpuestos) as 'preciosinimpuestos', convert(numeric(10,2), a.precio * a.descuento / -100) + (a.precio) as 'precio' , \r\n                    c.fecha , c.nopersonas , c.descuentoimporte , c.subtotal , c.total , c.propina , c.tarjeta , c.efectivo , c.vales , c.otros ,a.impuesto1 , c.facturado , a.precio as 'Precio Catalogo',\r\n\t\t\t\t\tg.idgrupo , z.idgruposiclasificacion , c.totalalimentos , c.totalbebidas , c.totalotros , c.totalalimentossindescuentos , c.totalbebidassindescuentos , c.totalotrossindescuentos , a.preciosinimpuestos as 'PrecioSinImpuestos' , a.idestacion  , a.idmeseroproducto , a.idturno_cierre , convert(datetime,a.hora) as hora\r\n                    from cheqdet A\r\n                    LEFT JOIN productos E on e.idproducto = a.idproducto\r\n                    LEFT JOIN CHEQUES C on c.folio= a.foliodet\r\n\t\t\t\t\tLEFT JOIN grupos G on g.idgrupo = e.idgrupo\r\n\t\t\t\t\tLEFT JOIN gruposiclasificacion Z on z.clasificacionventa = g.clasificacion\r\n                    where a.foliodet in ( select folio from cheques where numcheque='" + text + "') order by a.movimiento";
			try
			{
				SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery.execReader(text2);
				this.iniciaGridFolio();
				bool flag = !sqlDataReader.HasRows;
				if (flag)
				{
					Interaction.MsgBox("No existe el ticket en la base de datos , verifica el folio que estas ingresando! ", MsgBoxStyle.Information, this.Text);
					this.txtPersonas.Text = "0";
					this.TxtFacturado.Text = "N/A";
					this.txtFechadelTicket.Text = "N/A";
					this.txtEfectivo.Text = "$ 0.00";
					this.txtTarjeta.Text = "$ 0.00";
					this.txtvales.Text = "$ 0.00";
					this.txtotros.Text = "$ 0.00";
					this.txtDescuento.Text = "$ 0.00";
					this.txtPropina.Text = "$ 0.00";
					this.txtSubtotal.Text = "$ 0.00";
					this.txtTotal.Text = "$ 0.00";
					this.txtSerie.Text = "N/A";
				}
				bool hasRows = sqlDataReader.HasRows;
				if (hasRows)
				{
				}
				while (sqlDataReader.Read())
				{
					string text3 = Conversions.ToString(sqlDataReader[0]);
					this.movimiento = Conversions.ToString(sqlDataReader[1]);
					string text4 = Conversions.ToString(sqlDataReader[2]);
					string text5 = Conversions.ToString(sqlDataReader[3]);
					string text6 = Conversions.ToString(sqlDataReader[4]);
					bool flag2 = Operators.ConditionalCompareObjectEqual(sqlDataReader[5], "0", false);
					string text7;
					if (flag2)
					{
						text7 = "0";
					}
					else
					{
						text7 = Conversions.ToString(sqlDataReader[5]);
					}
					double num = Conversions.ToDouble(sqlDataReader[6]);
					double num2 = Conversions.ToDouble(sqlDataReader[7]);
					string text8 = Conversions.ToString(sqlDataReader[8]);
					string text9 = Conversions.ToString(sqlDataReader[9]);
					double num3 = Conversions.ToDouble(sqlDataReader[10]);
					double num4 = Conversions.ToDouble(sqlDataReader[11]);
					double num5 = Conversions.ToDouble(sqlDataReader[12]);
					double num6 = Conversions.ToDouble(sqlDataReader[13]);
					double num7 = Conversions.ToDouble(sqlDataReader[14]);
					double num8 = Conversions.ToDouble(sqlDataReader[15]);
					double num9 = Conversions.ToDouble(sqlDataReader[16]);
					double num10 = Conversions.ToDouble(sqlDataReader[17]);
					string text10 = Conversions.ToString(sqlDataReader[18]);
					bool flag3 = Operators.ConditionalCompareObjectEqual(sqlDataReader[19], 0, false);
					string text11;
					if (flag3)
					{
						text11 = "NO FACTURADO";
					}
					else
					{
						text11 = "FACTURADO";
					}
					double num11 = Conversions.ToDouble(sqlDataReader[20]);
					string text12 = Conversions.ToString(sqlDataReader[21]);
					string text13 = Conversions.ToString(sqlDataReader[22]);
					double num12 = Conversions.ToDouble(sqlDataReader[23]);
					double num13 = Conversions.ToDouble(sqlDataReader[24]);
					double num14 = Conversions.ToDouble(sqlDataReader[25]);
					double num15 = Conversions.ToDouble(sqlDataReader[26]);
					double num16 = Conversions.ToDouble(sqlDataReader[27]);
					double num17 = Conversions.ToDouble(sqlDataReader[28]);
					double num18 = Conversions.ToDouble(sqlDataReader[29]);
					string text14 = Conversions.ToString(sqlDataReader[30]);
					string text15 = Conversions.ToString(sqlDataReader[31]);
					string text16 = Conversions.ToString(sqlDataReader[32]);
					string text17 = Conversions.ToString(sqlDataReader[33]);
					this.lblIdEstacion.Text = text14;
					this.lblMesero.Text = text15;
					this.lblidturno_cierre.Text = text16;
					this.lblFechadelProducto.Text = text17;
					this.lblFechadelProducto.Text = Conversions.ToDate(this.lblFechadelProducto.Text).ToString(Tools.strFormatoFechaLargo);
					this.lblidFoliodet.Text = text3;
					this.lblTotalAlimentos.Text = num12.ToString("N2");
					this.lblTotalBebidas.Text = num13.ToString("N2");
					this.lblTotalOtros.Text = num14.ToString("N2");
					this.lblTotalAlimentosDescuento.Text = num15.ToString("N2");
					this.lblTotalBebidasDesc.Text = num16.ToString("N2");
					this.lblTotalOtrosSinDescuento.Text = num17.ToString("N2");
					this.dgvNotas.Rows.Add(new object[]
					{
						text3,
						this.movimiento,
						text4,
						text5,
						text6,
						text7 + "% ",
						"$ " + num.ToString("N2"),
						"$ " + num2.ToString("N2"),
						text8,
						text9,
						"$ " + num3.ToString("N2"),
						"$ " + num4.ToString("N2"),
						"$ " + num5.ToString("N2"),
						"$ " + num6.ToString("N2"),
						"$ " + num7.ToString("N2"),
						"$ " + num8.ToString("N2"),
						"$ " + num9.ToString("N2"),
						"$ " + num10.ToString("N2"),
						text10,
						text11,
						"$ " + num11.ToString("N2"),
						text12,
						text13,
						"$ " + num12.ToString("N2"),
						"$ " + num13.ToString("N2"),
						"$ " + num14.ToString("N2"),
						"$ " + num15.ToString("N2"),
						"$ " + num16.ToString("N2"),
						"$ " + num17.ToString("N2"),
						"$ " + num18.ToString("N2")
					});
					this.txtFechadelTicket.Text = text8;
					this.txtPersonas.Text = text9;
					this.txtDescuento.Text = "$ " + num3.ToString("N2");
					this.txtPropina.Text = "$ " + num6.ToString("N2");
					this.txtSubtotal.Text = "$ " + num4.ToString("N2");
					this.txtTotal.Text = "$ " + num5.ToString("N2");
					this.TxtFacturado.Text = text11;
					this.txtEfectivo.Text = "$ " + num8.ToString("N2");
					this.txtTarjeta.Text = "$ " + num7.ToString("N2");
					this.txtvales.Text = "$ " + num9.ToString("N2");
					this.txtotros.Text = "$ " + num10.ToString("N2");
				}
				sqlDataReader.Close();
			}
			catch (Exception ex)
			{
			}
			try
			{
				foreach (object obj in ((IEnumerable)this.dgvNotas.Rows))
				{
					DataGridViewRow dataGridViewRow = (DataGridViewRow)obj;
					dataGridViewRow.Cells[5].Style.Font = new Font(this.dgvNotas.Font, FontStyle.Regular);
					dataGridViewRow.Cells[0].Style.Font = new Font(this.dgvNotas.Font, FontStyle.Regular);
					dataGridViewRow.Cells[1].Style.Font = new Font(this.dgvNotas.Font, FontStyle.Regular);
					dataGridViewRow.Cells[2].Style.Font = new Font(this.dgvNotas.Font, FontStyle.Regular);
					dataGridViewRow.Cells[3].Style.Font = new Font(this.dgvNotas.Font, FontStyle.Regular);
					dataGridViewRow.Cells[4].Style.Font = new Font(this.dgvNotas.Font, FontStyle.Regular);
					dataGridViewRow.Cells[6].Style.Font = new Font(this.dgvNotas.Font, FontStyle.Regular);
					dataGridViewRow.Cells[7].Style.Font = new Font(this.dgvNotas.Font, FontStyle.Regular);
					dataGridViewRow.Cells[8].Style.Font = new Font(this.dgvNotas.Font, FontStyle.Regular);
					dataGridViewRow.Cells[9].Style.Font = new Font(this.dgvNotas.Font, FontStyle.Regular);
					dataGridViewRow.Cells[10].Style.Font = new Font(this.dgvNotas.Font, FontStyle.Regular);
					dataGridViewRow.Cells[11].Style.Font = new Font(this.dgvNotas.Font, FontStyle.Regular);
					dataGridViewRow.Cells[12].Style.Font = new Font(this.dgvNotas.Font, FontStyle.Regular);
					dataGridViewRow.Cells[13].Style.Font = new Font(this.dgvNotas.Font, FontStyle.Regular);
					dataGridViewRow.Cells[18].Style.Font = new Font(this.dgvNotas.Font, FontStyle.Regular);
					dataGridViewRow.Cells[19].Style.Font = new Font(this.dgvNotas.Font, FontStyle.Regular);
					dataGridViewRow.Cells[20].Style.Font = new Font(this.dgvNotas.Font, FontStyle.Regular);
				}
			}
			finally
			{
				IEnumerator enumerator = default(IEnumerator);
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
			}
			this.dgvNotas.Columns[30].Visible = false;
			this.lblContarFilas.Text = Conversions.ToString(this.dgvNotas.RowCount);
		}

		// Token: 0x060004A8 RID: 1192 RVA: 0x0003B584 File Offset: 0x00039984
		public void MostarReporte1()
		{
			SqlQuery sqlQuery = new SqlQuery();
			string text = this.txtBuscarFolio.Text;
			string text2 = "Select a.foliodet, a.movimiento , a.cantidad ,a.idproducto, e.descripcion , CONVERT(numeric(10,0),a.descuento) as descuento , convert(numeric(10,2), a.preciosinimpuestos * a.descuento / -100) + (a.preciosinimpuestos) as 'preciosinimpuestos', convert(numeric(10,2), a.precio * a.descuento / -100) + (a.precio) as 'precio' , \r\n                    c.fecha , c.nopersonas , c.descuentoimporte , c.subtotal , c.total , c.propina , c.tarjeta , c.efectivo , c.vales , c.otros ,a.impuesto1 , c.facturado , a.precio as 'Precio Catalogo',\r\n\t\t\t\t\tg.idgrupo , z.idgruposiclasificacion , c.totalalimentos , c.totalbebidas , c.totalotros , c.totalalimentossindescuentos , c.totalbebidassindescuentos , c.totalotrossindescuentos , a.preciosinimpuestos as 'PrecioSinImpuestos' , a.idestacion  , a.idmeseroproducto , a.idturno_cierre , convert(datetime,a.hora) as hora\r\n                    from cheqdet A\r\n                    LEFT JOIN productos E on e.idproducto = a.idproducto\r\n                    LEFT JOIN CHEQUES C on c.folio= a.foliodet\r\n\t\t\t\t\tLEFT JOIN grupos G on g.idgrupo = e.idgrupo\r\n\t\t\t\t\tLEFT JOIN gruposiclasificacion Z on z.clasificacionventa = g.clasificacion\r\n                    where a.foliodet in ( select folio from cheques where numcheque='" + text + "') order by a.movimiento";
			try
			{
				SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery.execReader(text2);
				this.iniciaGridFolio();
				bool flag = !sqlDataReader.HasRows;
				if (flag)
				{
					Interaction.MsgBox("No existe el ticket en la base de datos , verifica el folio que estas ingresando! ", MsgBoxStyle.Information, this.Text);
					this.txtPersonas.Text = "0";
					this.TxtFacturado.Text = "N/A";
					this.txtFechadelTicket.Text = "N/A";
					this.txtEfectivo.Text = "$ 0.00";
					this.txtTarjeta.Text = "$ 0.00";
					this.txtvales.Text = "$ 0.00";
					this.txtotros.Text = "$ 0.00";
					this.txtDescuento.Text = "$ 0.00";
					this.txtPropina.Text = "$ 0.00";
					this.txtSubtotal.Text = "$ 0.00";
					this.txtTotal.Text = "$ 0.00";
					this.txtSerie.Text = "N/A";
				}
				bool hasRows = sqlDataReader.HasRows;
				if (hasRows)
				{
				}
				while (sqlDataReader.Read())
				{
					string text3 = Conversions.ToString(sqlDataReader[0]);
					this.movimiento = Conversions.ToString(sqlDataReader[1]);
					string text4 = Conversions.ToString(sqlDataReader[2]);
					string text5 = Conversions.ToString(sqlDataReader[3]);
					string text6 = Conversions.ToString(sqlDataReader[4]);
					bool flag2 = Operators.ConditionalCompareObjectEqual(sqlDataReader[5], "0", false);
					string text7;
					if (flag2)
					{
						text7 = "0";
					}
					else
					{
						text7 = Conversions.ToString(sqlDataReader[5]);
					}
					double num = Conversions.ToDouble(sqlDataReader[6]);
					double num2 = Conversions.ToDouble(sqlDataReader[7]);
					string text8 = Conversions.ToString(sqlDataReader[8]);
					string text9 = Conversions.ToString(sqlDataReader[9]);
					double num3 = Conversions.ToDouble(sqlDataReader[10]);
					double num4 = Conversions.ToDouble(sqlDataReader[11]);
					double num5 = Conversions.ToDouble(sqlDataReader[12]);
					double num6 = Conversions.ToDouble(sqlDataReader[13]);
					double num7 = Conversions.ToDouble(sqlDataReader[14]);
					double num8 = Conversions.ToDouble(sqlDataReader[15]);
					double num9 = Conversions.ToDouble(sqlDataReader[16]);
					double num10 = Conversions.ToDouble(sqlDataReader[17]);
					string text10 = Conversions.ToString(sqlDataReader[18]);
					bool flag3 = Operators.ConditionalCompareObjectEqual(sqlDataReader[19], 0, false);
					string text11;
					if (flag3)
					{
						text11 = "NO FACTURADO";
					}
					else
					{
						text11 = "FACTURADO";
					}
					double num11 = Conversions.ToDouble(sqlDataReader[20]);
					string text12 = Conversions.ToString(sqlDataReader[21]);
					string text13 = Conversions.ToString(sqlDataReader[22]);
					double num12 = Conversions.ToDouble(sqlDataReader[23]);
					double num13 = Conversions.ToDouble(sqlDataReader[24]);
					double num14 = Conversions.ToDouble(sqlDataReader[25]);
					double num15 = Conversions.ToDouble(sqlDataReader[26]);
					double num16 = Conversions.ToDouble(sqlDataReader[27]);
					double num17 = Conversions.ToDouble(sqlDataReader[28]);
					double num18 = Conversions.ToDouble(sqlDataReader[29]);
					string text14 = Conversions.ToString(sqlDataReader[30]);
					string text15 = Conversions.ToString(sqlDataReader[31]);
					string text16 = Conversions.ToString(sqlDataReader[32]);
					string text17 = Conversions.ToString(sqlDataReader[33]);
					this.lblIdEstacion.Text = text14;
					this.lblMesero.Text = text15;
					this.lblidturno_cierre.Text = text16;
					this.lblFechadelProducto.Text = text17;
					this.lblFechadelProducto.Text = Conversions.ToDate(this.lblFechadelProducto.Text).ToString(Tools.strFormatoFechaLargo);
					this.lblidFoliodet.Text = text3;
					this.lblTotalAlimentos.Text = num12.ToString("N2");
					this.lblTotalBebidas.Text = num13.ToString("N2");
					this.lblTotalOtros.Text = num14.ToString("N2");
					this.lblTotalAlimentosDescuento.Text = num15.ToString("N2");
					this.lblTotalBebidasDesc.Text = num16.ToString("N2");
					this.lblTotalOtrosSinDescuento.Text = num17.ToString("N2");
					this.dgvNotas.Rows.Add(new object[]
					{
						text3,
						this.movimiento,
						text4,
						text5,
						text6,
						text7 + "% ",
						"$ " + num.ToString("N2"),
						"$ " + num2.ToString("N2"),
						text8,
						text9,
						"$ " + num3.ToString("N2"),
						"$ " + num4.ToString("N2"),
						"$ " + num5.ToString("N2"),
						"$ " + num6.ToString("N2"),
						"$ " + num7.ToString("N2"),
						"$ " + num8.ToString("N2"),
						"$ " + num9.ToString("N2"),
						"$ " + num10.ToString("N2"),
						text10,
						text11,
						"$ " + num11.ToString("N2"),
						text12,
						text13,
						"$ " + num12.ToString("N2"),
						"$ " + num13.ToString("N2"),
						"$ " + num14.ToString("N2"),
						"$ " + num15.ToString("N2"),
						"$ " + num16.ToString("N2"),
						"$ " + num17.ToString("N2"),
						"$ " + num18.ToString("N2")
					});
					this.txtFechadelTicket.Text = text8;
					this.txtPersonas.Text = text9;
					this.txtDescuento.Text = "$ " + num3.ToString("N2");
					this.txtPropina.Text = "$ " + num6.ToString("N2");
					this.txtSubtotal.Text = "$ " + num4.ToString("N2");
					this.txtTotal.Text = "$ " + num5.ToString("N2");
					this.TxtFacturado.Text = text11;
					this.txtEfectivo.Text = "$ " + num8.ToString("N2");
					this.txtTarjeta.Text = "$ " + num7.ToString("N2");
					this.txtvales.Text = "$ " + num9.ToString("N2");
					this.txtotros.Text = "$ " + num10.ToString("N2");
				}
				sqlDataReader.Close();
			}
			catch (Exception ex)
			{
			}
			try
			{
				foreach (object obj in ((IEnumerable)this.dgvNotas.Rows))
				{
					DataGridViewRow dataGridViewRow = (DataGridViewRow)obj;
					dataGridViewRow.Cells[5].Style.Font = new Font(this.dgvNotas.Font, FontStyle.Regular);
					dataGridViewRow.Cells[0].Style.Font = new Font(this.dgvNotas.Font, FontStyle.Regular);
					dataGridViewRow.Cells[1].Style.Font = new Font(this.dgvNotas.Font, FontStyle.Regular);
					dataGridViewRow.Cells[2].Style.Font = new Font(this.dgvNotas.Font, FontStyle.Regular);
					dataGridViewRow.Cells[3].Style.Font = new Font(this.dgvNotas.Font, FontStyle.Regular);
					dataGridViewRow.Cells[4].Style.Font = new Font(this.dgvNotas.Font, FontStyle.Regular);
					dataGridViewRow.Cells[6].Style.Font = new Font(this.dgvNotas.Font, FontStyle.Regular);
					dataGridViewRow.Cells[7].Style.Font = new Font(this.dgvNotas.Font, FontStyle.Regular);
					dataGridViewRow.Cells[8].Style.Font = new Font(this.dgvNotas.Font, FontStyle.Regular);
					dataGridViewRow.Cells[9].Style.Font = new Font(this.dgvNotas.Font, FontStyle.Regular);
					dataGridViewRow.Cells[10].Style.Font = new Font(this.dgvNotas.Font, FontStyle.Regular);
					dataGridViewRow.Cells[11].Style.Font = new Font(this.dgvNotas.Font, FontStyle.Regular);
					dataGridViewRow.Cells[12].Style.Font = new Font(this.dgvNotas.Font, FontStyle.Regular);
					dataGridViewRow.Cells[13].Style.Font = new Font(this.dgvNotas.Font, FontStyle.Regular);
					dataGridViewRow.Cells[18].Style.Font = new Font(this.dgvNotas.Font, FontStyle.Regular);
					dataGridViewRow.Cells[19].Style.Font = new Font(this.dgvNotas.Font, FontStyle.Regular);
					dataGridViewRow.Cells[20].Style.Font = new Font(this.dgvNotas.Font, FontStyle.Regular);
				}
			}
			finally
			{
				IEnumerator enumerator = default(IEnumerator);
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
			}
			this.dgvNotas.Columns[30].Visible = false;
			this.lblContarFilas.Text = Conversions.ToString(this.dgvNotas.RowCount);
		}

		// Token: 0x060004A9 RID: 1193 RVA: 0x0003C120 File Offset: 0x0003A520
		private void cmbAnio_SelectedIndexChanged(object sender, EventArgs e)
		{
			SqlQuery sqlQuery = new SqlQuery();
			this.ComboBox1.Items.Clear();
			SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery.execReader("select distinct(c), CASE WHEN c = 'Enero' THEN 1 WHEN c = 'Febrero' THEN 2 WHEN c = 'Marzo' THEN 3\tWHEN c = 'Abril' THEN 4\tWHEN c = 'Mayo' THEN 5\tWHEN c = 'Junio' THEN 6\tWHEN c = 'Julio' THEN 7\tWHEN c = 'Agosto' THEN 8\tWHEN c = 'Septiembre' THEN 9\tWHEN c = 'Octubre' THEN 10\tWHEN c = 'Noviembre' THEN 11\tWHEN c = 'Diciembre' THEN 12 END AS monthNum from usuarioperfil where b = '" + this.cmbAnio.Text + "' order by monthNum");
			bool hasRows = sqlDataReader.HasRows;
			if (hasRows)
			{
				while (sqlDataReader.Read())
				{
					this.ComboBox1.Items.Add(sqlDataReader[0].ToString());
				}
				this.ComboBox1.Enabled = true;
				this.cmbAnio.Enabled = true;
			}
			sqlDataReader.Close();
		}

		// Token: 0x060004AA RID: 1194 RVA: 0x0003C1C4 File Offset: 0x0003A5C4
		private void ComboBox1_SelectedIndexChanged(object sender, EventArgs e)
		{
			SqlQuery sqlQuery = new SqlQuery();
			SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery.execReader(string.Concat(new string[]
			{
				"select a,b,c from usuarioperfil where c='",
				this.ComboBox1.Text,
				"' and b ='",
				this.cmbAnio.Text,
				"'"
			}));
			bool hasRows = sqlDataReader.HasRows;
			checked
			{
				if (hasRows)
				{
					sqlDataReader.Read();
					Tools.licencia = Conversions.ToString(sqlDataReader[0]);
					bool flag = !Tools.ValidaLicencia();
					if (flag)
					{
						this.dateHoraFin.Enabled = false;
						this.dateHoraIni.Enabled = false;
						this.dateFechaIni.Enabled = false;
						this.dateFechaFin.Enabled = false;
						this.PictureBox1.Visible = false;
						this.txtBuscarFolio.Enabled = false;
						this.txtPersonas.Enabled = false;
						this.txtFechadelTicket.Enabled = false;
						this.TxtFacturado.Enabled = false;
						this.ComboBox1.Enabled = false;
						sqlDataReader.Close();
					}
					else
					{
						sqlDataReader.Close();
						this.dateHoraFin.Enabled = false;
						this.dateHoraIni.Enabled = false;
						this.dateFechaIni.Enabled = true;
						this.dateFechaFin.Enabled = true;
						this.PictureBox1.Visible = true;
						this.txtBuscarFolio.Enabled = true;
						this.txtPersonas.Enabled = true;
						this.txtFechadelTicket.Enabled = false;
						this.TxtFacturado.Enabled = false;
						this.ComboBox1.Enabled = true;
						this.dateFechaIni.MaxDate = new DateTime(2100, 1, 1);
						this.dateFechaFin.MaxDate = new DateTime(2100, 1, 1);
						this.dateFechaIni.MinDate = new DateTime(Conversions.ToInteger(this.cmbAnio.Text), Conversions.ToInteger(Tools.Gm(this.ComboBox1.Text)), 1);
						this.dateFechaFin.MinDate = new DateTime(Conversions.ToInteger(this.cmbAnio.Text), Conversions.ToInteger(Tools.Gm(this.ComboBox1.Text)), 1);
						bool flag2 = Operators.CompareString(Tools.Gm(this.ComboBox1.Text), "12", false) == 0;
						if (flag2)
						{
							this.dateFechaIni.MaxDate = new DateTime((int)Math.Round(unchecked(Conversions.ToDouble(this.cmbAnio.Text) + 1.0)), 1, 1);
							this.dateFechaFin.MaxDate = new DateTime((int)Math.Round(unchecked(Conversions.ToDouble(this.cmbAnio.Text) + 1.0)), 1, 1);
						}
						else
						{
							this.dateFechaIni.MaxDate = new DateTime(Conversions.ToInteger(this.cmbAnio.Text), (int)Math.Round(unchecked(Conversions.ToDouble(Tools.Gm(this.ComboBox1.Text)) + 1.0)), 1);
							this.dateFechaFin.MaxDate = new DateTime(Conversions.ToInteger(this.cmbAnio.Text), (int)Math.Round(unchecked(Conversions.ToDouble(Tools.Gm(this.ComboBox1.Text)) + 1.0)), 1);
						}
					}
				}
				else
				{
					sqlDataReader.Close();
				}
			}
		}

		// Token: 0x060004AB RID: 1195 RVA: 0x000020A9 File Offset: 0x000004A9
		private void txtBuscarProducto_Enter(object sender, EventArgs e)
		{
		}

		// Token: 0x04000219 RID: 537
		private object iFolioInicial;

		// Token: 0x0400021A RID: 538
		private object iNumChequeInicial;

		// Token: 0x0400021B RID: 539
		private string movimiento;
	}
}




