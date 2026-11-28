using System;
using System.ComponentModel;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;
using ModuloAdicional.My;

namespace ModuloAdicional
{
	// Token: 0x0200001E RID: 30
	[DesignerGenerated]
	public partial class frmLicencia : Form
	{
		// Token: 0x06000C38 RID: 3128 RVA: 0x000083B3 File Offset: 0x000067B3
		public frmLicencia()
		{
			this.InitializeComponent();
			Theme.Apply(this);
		}

		// Token: 0x1700052D RID: 1325
		// (get) Token: 0x06000C3B RID: 3131 RVA: 0x000083C1 File Offset: 0x000067C1
		// (set) Token: 0x06000C3C RID: 3132 RVA: 0x0011278C File Offset: 0x00110B8C
		private TextBox _txtLicencia;
		internal virtual TextBox txtLicencia
		{
			[CompilerGenerated]
			get
			{
				return this._txtLicencia;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.txtLicencia_TextChanged);
				TextBox textBox = this._txtLicencia;
				if (textBox != null)
				{
					textBox.TextChanged -= eventHandler;
				}
				this._txtLicencia = value;
				textBox = this._txtLicencia;
				if (textBox != null)
				{
					textBox.TextChanged += eventHandler;
				}
			}
		}

		// Token: 0x1700052E RID: 1326
		// (get) Token: 0x06000C3D RID: 3133 RVA: 0x000083CB File Offset: 0x000067CB
		// (set) Token: 0x06000C3E RID: 3134 RVA: 0x001127D0 File Offset: 0x00110BD0
		private Button _btnCancelar;
		internal virtual Button btnCancelar
		{
			[CompilerGenerated]
			get
			{
				return this._btnCancelar;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.btnCancelar_Click);
				Button button = this._btnCancelar;
				if (button != null)
				{
					button.Click -= eventHandler;
				}
				this._btnCancelar = value;
				button = this._btnCancelar;
				if (button != null)
				{
					button.Click += eventHandler;
				}
			}
		}

		// Token: 0x1700052F RID: 1327
		// (get) Token: 0x06000C3F RID: 3135 RVA: 0x000083D5 File Offset: 0x000067D5
		// (set) Token: 0x06000C40 RID: 3136 RVA: 0x00112814 File Offset: 0x00110C14
		private Button _btnAplicar;
		internal virtual Button btnAplicar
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
				Button button = this._btnAplicar;
				if (button != null)
				{
					button.Click -= eventHandler;
				}
				this._btnAplicar = value;
				button = this._btnAplicar;
				if (button != null)
				{
					button.Click += eventHandler;
				}
			}
		}

		// Token: 0x17000530 RID: 1328
		// (get) Token: 0x06000C41 RID: 3137 RVA: 0x000083DF File Offset: 0x000067DF
		// (set) Token: 0x06000C42 RID: 3138 RVA: 0x000083E9 File Offset: 0x000067E9
		private Panel _Panel1;
		internal virtual Panel Panel1
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000531 RID: 1329
		// (get) Token: 0x06000C43 RID: 3139 RVA: 0x000083F2 File Offset: 0x000067F2
		// (set) Token: 0x06000C44 RID: 3140 RVA: 0x00112858 File Offset: 0x00110C58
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

		// Token: 0x17000532 RID: 1330
		// (get) Token: 0x06000C45 RID: 3141 RVA: 0x000083FC File Offset: 0x000067FC
		// (set) Token: 0x06000C46 RID: 3142 RVA: 0x00008406 File Offset: 0x00006806
		private Label _Label1;
		internal virtual Label Label1
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000533 RID: 1331
		// (get) Token: 0x06000C47 RID: 3143 RVA: 0x0000840F File Offset: 0x0000680F
		// (set) Token: 0x06000C48 RID: 3144 RVA: 0x00008419 File Offset: 0x00006819
		private Label _Label2;
		internal virtual Label Label2
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000534 RID: 1332
		// (get) Token: 0x06000C49 RID: 3145 RVA: 0x00008422 File Offset: 0x00006822
		// (set) Token: 0x06000C4A RID: 3146 RVA: 0x0000842C File Offset: 0x0000682C
		private Label _Label3;
		internal virtual Label Label3
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000535 RID: 1333
		// (get) Token: 0x06000C4B RID: 3147 RVA: 0x00008435 File Offset: 0x00006835
		// (set) Token: 0x06000C4C RID: 3148 RVA: 0x0000843F File Offset: 0x0000683F
		private Label _Label4;
		internal virtual Label Label4
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000536 RID: 1334
		// (get) Token: 0x06000C4D RID: 3149 RVA: 0x00008448 File Offset: 0x00006848
		// (set) Token: 0x06000C4E RID: 3150 RVA: 0x00008452 File Offset: 0x00006852
		private Label _Label5;
		internal virtual Label Label5
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000537 RID: 1335
		// (get) Token: 0x06000C4F RID: 3151 RVA: 0x0000845B File Offset: 0x0000685B
		// (set) Token: 0x06000C50 RID: 3152 RVA: 0x00008465 File Offset: 0x00006865
		private Label _Label6;
		internal virtual Label Label6
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000538 RID: 1336
		// (get) Token: 0x06000C51 RID: 3153 RVA: 0x0000846E File Offset: 0x0000686E
		// (set) Token: 0x06000C52 RID: 3154 RVA: 0x00008478 File Offset: 0x00006878
		private Label _Label7;
		internal virtual Label Label7
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000539 RID: 1337
		// (get) Token: 0x06000C53 RID: 3155 RVA: 0x00008481 File Offset: 0x00006881
		// (set) Token: 0x06000C54 RID: 3156 RVA: 0x0000848B File Offset: 0x0000688B
		private Label _Label8;
		internal virtual Label Label8
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700053A RID: 1338
		// (get) Token: 0x06000C55 RID: 3157 RVA: 0x00008494 File Offset: 0x00006894
		// (set) Token: 0x06000C56 RID: 3158 RVA: 0x0000849E File Offset: 0x0000689E
		private Label _Label9;
		internal virtual Label Label9
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700053B RID: 1339
		// (get) Token: 0x06000C57 RID: 3159 RVA: 0x000084A7 File Offset: 0x000068A7
		// (set) Token: 0x06000C58 RID: 3160 RVA: 0x000084B1 File Offset: 0x000068B1
		private Label _Label10;
		internal virtual Label Label10
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700053C RID: 1340
		// (get) Token: 0x06000C59 RID: 3161 RVA: 0x000084BA File Offset: 0x000068BA
		// (set) Token: 0x06000C5A RID: 3162 RVA: 0x000084C4 File Offset: 0x000068C4
		private Label _Label11;
		internal virtual Label Label11
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700053D RID: 1341
		// (get) Token: 0x06000C5B RID: 3163 RVA: 0x000084CD File Offset: 0x000068CD
		// (set) Token: 0x06000C5C RID: 3164 RVA: 0x000084D7 File Offset: 0x000068D7
		private Label _Label12;
		internal virtual Label Label12
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700053E RID: 1342
		// (get) Token: 0x06000C5D RID: 3165 RVA: 0x000084E0 File Offset: 0x000068E0
		// (set) Token: 0x06000C5E RID: 3166 RVA: 0x000084EA File Offset: 0x000068EA
		private Label _Label13;
		internal virtual Label Label13
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700053F RID: 1343
		// (get) Token: 0x06000C5F RID: 3167 RVA: 0x000084F3 File Offset: 0x000068F3
		// (set) Token: 0x06000C60 RID: 3168 RVA: 0x000084FD File Offset: 0x000068FD
		private Label _Label14;
		internal virtual Label Label14
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000540 RID: 1344
		// (get) Token: 0x06000C61 RID: 3169 RVA: 0x00008506 File Offset: 0x00006906
		// (set) Token: 0x06000C62 RID: 3170 RVA: 0x00008510 File Offset: 0x00006910
		private Label _Label15;
		internal virtual Label Label15
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000541 RID: 1345
		// (get) Token: 0x06000C63 RID: 3171 RVA: 0x00008519 File Offset: 0x00006919
		// (set) Token: 0x06000C64 RID: 3172 RVA: 0x00008523 File Offset: 0x00006923
		private Label _Label16;
		internal virtual Label Label16
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000542 RID: 1346
		// (get) Token: 0x06000C65 RID: 3173 RVA: 0x0000852C File Offset: 0x0000692C
		// (set) Token: 0x06000C66 RID: 3174 RVA: 0x00008536 File Offset: 0x00006936
		private Label _Label17;
		internal virtual Label Label17
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000543 RID: 1347
		// (get) Token: 0x06000C67 RID: 3175 RVA: 0x0000853F File Offset: 0x0000693F
		// (set) Token: 0x06000C68 RID: 3176 RVA: 0x00008549 File Offset: 0x00006949
		private Label _Label18;
		internal virtual Label Label18
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000544 RID: 1348
		// (get) Token: 0x06000C69 RID: 3177 RVA: 0x00008552 File Offset: 0x00006952
		// (set) Token: 0x06000C6A RID: 3178 RVA: 0x0000855C File Offset: 0x0000695C
		private Label _Label19;
		internal virtual Label Label19
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000545 RID: 1349
		// (get) Token: 0x06000C6B RID: 3179 RVA: 0x00008565 File Offset: 0x00006965
		// (set) Token: 0x06000C6C RID: 3180 RVA: 0x0000856F File Offset: 0x0000696F
		private Label _Label20;
		internal virtual Label Label20
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000546 RID: 1350
		// (get) Token: 0x06000C6D RID: 3181 RVA: 0x00008578 File Offset: 0x00006978
		// (set) Token: 0x06000C6E RID: 3182 RVA: 0x00008582 File Offset: 0x00006982
		private Label _Label21;
		internal virtual Label Label21
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000547 RID: 1351
		// (get) Token: 0x06000C6F RID: 3183 RVA: 0x0000858B File Offset: 0x0000698B
		// (set) Token: 0x06000C70 RID: 3184 RVA: 0x00008595 File Offset: 0x00006995
		private Label _Label22;
		internal virtual Label Label22
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000548 RID: 1352
		// (get) Token: 0x06000C71 RID: 3185 RVA: 0x0000859E File Offset: 0x0000699E
		// (set) Token: 0x06000C72 RID: 3186 RVA: 0x000085A8 File Offset: 0x000069A8
		private Label _Label23;
		internal virtual Label Label23
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000549 RID: 1353
		// (get) Token: 0x06000C73 RID: 3187 RVA: 0x000085B1 File Offset: 0x000069B1
		// (set) Token: 0x06000C74 RID: 3188 RVA: 0x000085BB File Offset: 0x000069BB
		private Label _Label24;
		internal virtual Label Label24
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700054A RID: 1354
		// (get) Token: 0x06000C75 RID: 3189 RVA: 0x000085C4 File Offset: 0x000069C4
		// (set) Token: 0x06000C76 RID: 3190 RVA: 0x000085CE File Offset: 0x000069CE
		private Label _Label25;
		internal virtual Label Label25
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700054B RID: 1355
		// (get) Token: 0x06000C77 RID: 3191 RVA: 0x000085D7 File Offset: 0x000069D7
		// (set) Token: 0x06000C78 RID: 3192 RVA: 0x000085E1 File Offset: 0x000069E1
		private Panel _Panel2;
		internal virtual Panel Panel2
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700054C RID: 1356
		// (get) Token: 0x06000C79 RID: 3193 RVA: 0x000085EA File Offset: 0x000069EA
		// (set) Token: 0x06000C7A RID: 3194 RVA: 0x000085F4 File Offset: 0x000069F4
		private Label _Label26;
		internal virtual Label Label26
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x06000C7B RID: 3195 RVA: 0x000085FD File Offset: 0x000069FD
		private void btnCancelar_Click(object sender, EventArgs e)
		{
			Tools.licencia = "";
			this.txtLicencia.Text = "";
			base.Close();
		}

		// Token: 0x06000C7C RID: 3196 RVA: 0x0011289C File Offset: 0x00110C9C
		private void btnAplicar_Click(object sender, EventArgs e)
		{
			string[] lines = this.txtLicencia.Lines;
			checked
			{
				foreach (string text in lines)
				{
					Tools.licencia = text;
					bool flag = Tools.ValidaLicencia();
					if (flag)
					{
						string text2 = Tools.licenciaDec.Substring(Tools.licenciaDec.LastIndexOf(";##;") + 4, 4);
						string text3 = Tools.licenciaDec.Substring(Tools.licenciaDec.LastIndexOf(";###;") + 5, Tools.licenciaDec.LastIndexOf(";####;") - (Tools.licenciaDec.LastIndexOf(";###;") + 5));
						SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
						SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn("select * from G where a = '" + Tools.licencia + "'");
						bool hasRows = sqlDataReader.HasRows;
						if (hasRows)
						{
							sqlQuery_Conn.execQuery_conn(string.Concat(new string[]
							{
								"UPDATE G SET a = '",
								Tools.licencia,
								"' WHERE b='",
								Tools.Encriptar(text2.ToString().Trim()),
								"' and c = '",
								Tools.Encriptar(text3.ToString().Trim()),
								"'"
							}));
						}
						else
						{
							sqlQuery_Conn.execQuery_conn(string.Concat(new string[]
							{
								"INSERT INTO G VALUES ('",
								Tools.licencia,
								"','",
								Tools.Encriptar(text2.ToString().Trim()),
								"','",
								Tools.Encriptar(text3.ToString().Trim()),
								"')"
							}));
						}
						sqlDataReader.Close();
						MyProject.Forms.frmLicencias.refrescaDatos();
						base.Close();
						this.txtLicencia.Clear();
					}
				}
			}
		}

		// Token: 0x06000C7D RID: 3197 RVA: 0x000020A9 File Offset: 0x000004A9
		private void txtLicencia_TextChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x06000C7E RID: 3198 RVA: 0x00003CCD File Offset: 0x000020CD
		private void PictureBox1_Click(object sender, EventArgs e)
		{
			base.Close();
		}
	}
}

