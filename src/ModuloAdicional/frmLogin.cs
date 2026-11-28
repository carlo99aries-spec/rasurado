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
	// Token: 0x02000020 RID: 32
	[DesignerGenerated]
	public partial class frmLogin : Form
	{
		// Token: 0x06000C9F RID: 3231 RVA: 0x00008748 File Offset: 0x00006B48
		public frmLogin()
		{
			base.Load += this.LOGIN_Load;
			this.Counter = 0;
			this.InitializeComponent();
			Theme.Apply(this, true);
			this.Text = "MantenimientoV - Acceso";
			try { this.AcceptButton = this.Button1; this.ActiveControl = this.txtlogin; } catch { }
			this.AgregarBotonCerrar();
		}

		// La ventana no tiene barra de título (FormBorderStyle.None), así que
		// agregamos un botón ✕ para poder cerrar sin forzar el cierre.
		private void AgregarBotonCerrar()
		{
			try
			{
				Button x = new Button();
				x.Text = "✕";
				x.Size = new Size(30, 28);
				x.FlatStyle = FlatStyle.Flat;
				x.FlatAppearance.BorderSize = 0;
				x.FlatAppearance.MouseOverBackColor = Theme.Peligro;
				x.Font = new Font(Theme.Fuente, 11f, FontStyle.Bold);
				x.ForeColor = Theme.Muted;
				x.BackColor = Theme.Panel;
				x.Cursor = Cursors.Hand;
				x.TabStop = false;
				x.Anchor = AnchorStyles.Top | AnchorStyles.Right;
				x.Location = new Point(this.ClientSize.Width - x.Width - 6, 6);
				x.Click += delegate
				{
					try { MyProject.Forms.main.Close(); } catch { }
					try { Application.Exit(); } catch { }
				};
				this.Controls.Add(x);
				x.BringToFront();
			}
			catch { }
		}

		// Token: 0x17000557 RID: 1367
		// (get) Token: 0x06000CA2 RID: 3234 RVA: 0x00008772 File Offset: 0x00006B72
		// (set) Token: 0x06000CA3 RID: 3235 RVA: 0x00115C78 File Offset: 0x00114078
		private Button _Button1;
		internal virtual Button Button1
		{
			[CompilerGenerated]
			get
			{
				return this._Button1;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.Button1_Click);
				Button button = this._Button1;
				if (button != null)
				{
					button.Click -= eventHandler;
				}
				this._Button1 = value;
				button = this._Button1;
				if (button != null)
				{
					button.Click += eventHandler;
				}
			}
		}

		// Token: 0x17000558 RID: 1368
		// (get) Token: 0x06000CA4 RID: 3236 RVA: 0x0000877C File Offset: 0x00006B7C
		// (set) Token: 0x06000CA5 RID: 3237 RVA: 0x00008786 File Offset: 0x00006B86
		private Label _Label2;
		internal virtual Label Label2
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000559 RID: 1369
		// (get) Token: 0x06000CA6 RID: 3238 RVA: 0x0000878F File Offset: 0x00006B8F
		// (set) Token: 0x06000CA7 RID: 3239 RVA: 0x00008799 File Offset: 0x00006B99
		private Panel _Panel2;
		internal virtual Panel Panel2
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700055A RID: 1370
		// (get) Token: 0x06000CA8 RID: 3240 RVA: 0x000087A2 File Offset: 0x00006BA2
		// (set) Token: 0x06000CA9 RID: 3241 RVA: 0x000087AC File Offset: 0x00006BAC
		private Panel _Panel1;
		internal virtual Panel Panel1
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700055B RID: 1371
		// (get) Token: 0x06000CAA RID: 3242 RVA: 0x000087B5 File Offset: 0x00006BB5
		// (set) Token: 0x06000CAB RID: 3243 RVA: 0x00115CBC File Offset: 0x001140BC
		private TextBox _txtcontraseña;
		internal virtual TextBox txtcontraseña
		{
			[CompilerGenerated]
			get
			{
				return this._txtcontraseña;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.txtcontraseña_TextChanged);
				EventHandler eventHandler2 = new EventHandler(this.txtcontraseña_Click);
				EventHandler eventHandler3 = new EventHandler(this.txtcontraseña_Leave);
				KeyEventHandler keyEventHandler = new KeyEventHandler(this.txtcontraseña_KeyDown);
				TextBox textBox = this._txtcontraseña;
				if (textBox != null)
				{
					textBox.TextChanged -= eventHandler;
					textBox.Click -= eventHandler2;
					textBox.Leave -= eventHandler3;
					textBox.KeyDown -= keyEventHandler;
				}
				this._txtcontraseña = value;
				textBox = this._txtcontraseña;
				if (textBox != null)
				{
					textBox.TextChanged += eventHandler;
					textBox.Click += eventHandler2;
					textBox.Leave += eventHandler3;
					textBox.KeyDown += keyEventHandler;
				}
			}
		}

		// Token: 0x1700055C RID: 1372
		// (get) Token: 0x06000CAC RID: 3244 RVA: 0x000087BF File Offset: 0x00006BBF
		// (set) Token: 0x06000CAD RID: 3245 RVA: 0x00115D5C File Offset: 0x0011415C
		private TextBox _txtlogin;
		internal virtual TextBox txtlogin
		{
			[CompilerGenerated]
			get
			{
				return this._txtlogin;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.txtusuario_Click);
				TextBox textBox = this._txtlogin;
				if (textBox != null)
				{
					textBox.Click -= eventHandler;
				}
				this._txtlogin = value;
				textBox = this._txtlogin;
				if (textBox != null)
				{
					textBox.Click += eventHandler;
				}
			}
		}

		// Token: 0x1700055D RID: 1373
		// (get) Token: 0x06000CAE RID: 3246 RVA: 0x000087C9 File Offset: 0x00006BC9
		// (set) Token: 0x06000CAF RID: 3247 RVA: 0x000087D3 File Offset: 0x00006BD3
		private Label _Label1;
		internal virtual Label Label1
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700055E RID: 1374
		// (get) Token: 0x06000CB0 RID: 3248 RVA: 0x000087DC File Offset: 0x00006BDC
		// (set) Token: 0x06000CB1 RID: 3249 RVA: 0x000087E6 File Offset: 0x00006BE6
		private PictureBox _PictureBox1;
		internal virtual PictureBox PictureBox1
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700055F RID: 1375
		// (get) Token: 0x06000CB2 RID: 3250 RVA: 0x000087EF File Offset: 0x00006BEF
		// (set) Token: 0x06000CB3 RID: 3251 RVA: 0x000087F9 File Offset: 0x00006BF9
		private DataGridView _datalistado;
		internal virtual DataGridView datalistado
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000560 RID: 1376
		// (get) Token: 0x06000CB4 RID: 3252 RVA: 0x00008802 File Offset: 0x00006C02
		// (set) Token: 0x06000CB5 RID: 3253 RVA: 0x0000880C File Offset: 0x00006C0C
		private DataGridViewImageColumn _Eli;
		internal virtual DataGridViewImageColumn Eli
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000561 RID: 1377
		// (get) Token: 0x06000CB6 RID: 3254 RVA: 0x00008815 File Offset: 0x00006C15
		// (set) Token: 0x06000CB7 RID: 3255 RVA: 0x00115DA0 File Offset: 0x001141A0
		private Button _btnCrearUsuario;
		internal virtual Button btnCrearUsuario
		{
			[CompilerGenerated]
			get
			{
				return this._btnCrearUsuario;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.Button2_Click_1);
				Button button = this._btnCrearUsuario;
				if (button != null)
				{
					button.Click -= eventHandler;
				}
				this._btnCrearUsuario = value;
				button = this._btnCrearUsuario;
				if (button != null)
				{
					button.Click += eventHandler;
				}
			}
		}

		// Token: 0x17000562 RID: 1378
		// (get) Token: 0x06000CB8 RID: 3256 RVA: 0x0000881F File Offset: 0x00006C1F
		// (set) Token: 0x06000CB9 RID: 3257 RVA: 0x00008829 File Offset: 0x00006C29
		private Label _lblmodificaticket;
		internal virtual Label lblmodificaticket
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000563 RID: 1379
		// (get) Token: 0x06000CBA RID: 3258 RVA: 0x00008832 File Offset: 0x00006C32
		// (set) Token: 0x06000CBB RID: 3259 RVA: 0x0000883C File Offset: 0x00006C3C
		private Label _lblEliminaFolios;
		internal virtual Label lblEliminaFolios
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000564 RID: 1380
		// (get) Token: 0x06000CBC RID: 3260 RVA: 0x00008845 File Offset: 0x00006C45
		// (set) Token: 0x06000CBD RID: 3261 RVA: 0x0000884F File Offset: 0x00006C4F
		private Label _lblidperfil;
		internal virtual Label lblidperfil
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000565 RID: 1381
		// (get) Token: 0x06000CBE RID: 3262 RVA: 0x00008858 File Offset: 0x00006C58
		// (set) Token: 0x06000CBF RID: 3263 RVA: 0x00008862 File Offset: 0x00006C62
		private Label _lblEliminarproductos;
		internal virtual Label lblEliminarproductos
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000566 RID: 1382
		// (get) Token: 0x06000CC0 RID: 3264 RVA: 0x0000886B File Offset: 0x00006C6B
		// (set) Token: 0x06000CC1 RID: 3265 RVA: 0x00008875 File Offset: 0x00006C75
		private Label _lblModificaTurnos;
		internal virtual Label lblModificaTurnos
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000567 RID: 1383
		// (get) Token: 0x06000CC2 RID: 3266 RVA: 0x0000887E File Offset: 0x00006C7E
		// (set) Token: 0x06000CC3 RID: 3267 RVA: 0x00008888 File Offset: 0x00006C88
		private Label _lblReportes;
		internal virtual Label lblReportes
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000568 RID: 1384
		// (get) Token: 0x06000CC4 RID: 3268 RVA: 0x00008891 File Offset: 0x00006C91
		// (set) Token: 0x06000CC5 RID: 3269 RVA: 0x0000889B File Offset: 0x00006C9B
		private Label _lblSOS;
		internal virtual Label lblSOS
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000569 RID: 1385
		// (get) Token: 0x06000CC6 RID: 3270 RVA: 0x000088A4 File Offset: 0x00006CA4
		// (set) Token: 0x06000CC7 RID: 3271 RVA: 0x000088AE File Offset: 0x00006CAE
		private Label _lblBitacora;
		internal virtual Label lblBitacora
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700056A RID: 1386
		// (get) Token: 0x06000CC8 RID: 3272 RVA: 0x000088B7 File Offset: 0x00006CB7
		// (set) Token: 0x06000CC9 RID: 3273 RVA: 0x000088C1 File Offset: 0x00006CC1
		private Label _lblconfiguracion;
		internal virtual Label lblconfiguracion
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700056B RID: 1387
		// (get) Token: 0x06000CCA RID: 3274 RVA: 0x000088CA File Offset: 0x00006CCA
		// (set) Token: 0x06000CCB RID: 3275 RVA: 0x000088D4 File Offset: 0x00006CD4
		private Label _lblBasededatos;
		internal virtual Label lblBasededatos
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700056C RID: 1388
		// (get) Token: 0x06000CCC RID: 3276 RVA: 0x000088DD File Offset: 0x00006CDD
		// (set) Token: 0x06000CCD RID: 3277 RVA: 0x000088E7 File Offset: 0x00006CE7
		private Label _lblusuarioperfil;
		internal virtual Label lblusuarioperfil
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700056D RID: 1389
		// (get) Token: 0x06000CCE RID: 3278 RVA: 0x000088F0 File Offset: 0x00006CF0
		// (set) Token: 0x06000CCF RID: 3279 RVA: 0x000088FA File Offset: 0x00006CFA
		private Label _lblparametros;
		internal virtual Label lblparametros
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700056E RID: 1390
		// (get) Token: 0x06000CD0 RID: 3280 RVA: 0x00008903 File Offset: 0x00006D03
		// (set) Token: 0x06000CD1 RID: 3281 RVA: 0x0000890D File Offset: 0x00006D0D
		private Label _lblconexiondbo;
		internal virtual Label lblconexiondbo
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700056F RID: 1391
		// (get) Token: 0x06000CD2 RID: 3282 RVA: 0x00008916 File Offset: 0x00006D16
		// (set) Token: 0x06000CD3 RID: 3283 RVA: 0x00008920 File Offset: 0x00006D20
		private Label _lblautofactura;
		internal virtual Label lblautofactura
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000570 RID: 1392
		// (get) Token: 0x06000CD4 RID: 3284 RVA: 0x00008929 File Offset: 0x00006D29
		// (set) Token: 0x06000CD5 RID: 3285 RVA: 0x00008933 File Offset: 0x00006D33
		private Label _lblasignarproducto;
		internal virtual Label lblasignarproducto
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000571 RID: 1393
		// (get) Token: 0x06000CD6 RID: 3286 RVA: 0x0000893C File Offset: 0x00006D3C
		// (set) Token: 0x06000CD7 RID: 3287 RVA: 0x00008946 File Offset: 0x00006D46
		private Label _lblicencia;
		internal virtual Label lblicencia
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000572 RID: 1394
		// (get) Token: 0x06000CD8 RID: 3288 RVA: 0x0000894F File Offset: 0x00006D4F
		// (set) Token: 0x06000CD9 RID: 3289 RVA: 0x00008959 File Offset: 0x00006D59
		private Label _lblcontador;
		internal virtual Label lblcontador
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000573 RID: 1395
		// (get) Token: 0x06000CDA RID: 3290 RVA: 0x00008962 File Offset: 0x00006D62
		// (set) Token: 0x06000CDB RID: 3291 RVA: 0x00115DE4 File Offset: 0x001141E4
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

		// Token: 0x17000574 RID: 1396
		// (get) Token: 0x06000CDC RID: 3292 RVA: 0x0000896C File Offset: 0x00006D6C
		// (set) Token: 0x06000CDD RID: 3293 RVA: 0x00008976 File Offset: 0x00006D76
		private Label _lblEmail;
		internal virtual Label lblEmail
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000575 RID: 1397
		// (get) Token: 0x06000CDE RID: 3294 RVA: 0x0000897F File Offset: 0x00006D7F
		// (set) Token: 0x06000CDF RID: 3295 RVA: 0x00008989 File Offset: 0x00006D89
		private Label _lblSustituirProd;
		internal virtual Label lblSustituirProd
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000576 RID: 1398
		// (get) Token: 0x06000CE0 RID: 3296 RVA: 0x00008992 File Offset: 0x00006D92
		// (set) Token: 0x06000CE1 RID: 3297 RVA: 0x0000899C File Offset: 0x00006D9C
		private Label _lblEliminarReemplaza;
		internal virtual Label lblEliminarReemplaza
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000577 RID: 1399
		// (get) Token: 0x06000CE2 RID: 3298 RVA: 0x000089A5 File Offset: 0x00006DA5
		// (set) Token: 0x06000CE3 RID: 3299 RVA: 0x000089AF File Offset: 0x00006DAF
		private Label _lblImprimeTicket;
		internal virtual Label lblImprimeTicket
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000578 RID: 1400
		// (get) Token: 0x06000CE4 RID: 3300 RVA: 0x000089B8 File Offset: 0x00006DB8
		// (set) Token: 0x06000CE5 RID: 3301 RVA: 0x000089C2 File Offset: 0x00006DC2
		private Label _lblEmpresa_Tickets;
		internal virtual Label lblEmpresa_Tickets
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000579 RID: 1401
		// (get) Token: 0x06000CE6 RID: 3302 RVA: 0x000089CB File Offset: 0x00006DCB
		// (set) Token: 0x06000CE7 RID: 3303 RVA: 0x00115E28 File Offset: 0x00114228
		private PictureBox _btnVerPassword;
		internal virtual PictureBox btnVerPassword
		{
			[CompilerGenerated]
			get
			{
				return this._btnVerPassword;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.btnVerPassword_Click);
				PictureBox pictureBox = this._btnVerPassword;
				if (pictureBox != null)
				{
					pictureBox.Click -= eventHandler;
				}
				this._btnVerPassword = value;
				pictureBox = this._btnVerPassword;
				if (pictureBox != null)
				{
					pictureBox.Click += eventHandler;
				}
			}
		}

		// Token: 0x1700057A RID: 1402
		// (get) Token: 0x06000CE8 RID: 3304 RVA: 0x000089D5 File Offset: 0x00006DD5
		// (set) Token: 0x06000CE9 RID: 3305 RVA: 0x000089DF File Offset: 0x00006DDF
		private Label _Label3;
		internal virtual Label Label3
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700057B RID: 1403
		// (get) Token: 0x06000CEA RID: 3306 RVA: 0x000089E8 File Offset: 0x00006DE8
		// (set) Token: 0x06000CEB RID: 3307 RVA: 0x00115E6C File Offset: 0x0011426C
		private Timer _Timer1;
		internal virtual Timer Timer1
		{
			[CompilerGenerated]
			get
			{
				return this._Timer1;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.Timer1_Tick);
				Timer timer = this._Timer1;
				if (timer != null)
				{
					timer.Tick -= eventHandler;
				}
				this._Timer1 = value;
				timer = this._Timer1;
				if (timer != null)
				{
					timer.Tick += eventHandler;
				}
			}
		}

		// Token: 0x1700057C RID: 1404
		// (get) Token: 0x06000CEC RID: 3308 RVA: 0x000089F2 File Offset: 0x00006DF2
		// (set) Token: 0x06000CED RID: 3309 RVA: 0x000089FC File Offset: 0x00006DFC
		private Label _lblseconds;
		internal virtual Label lblseconds
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700057D RID: 1405
		// (get) Token: 0x06000CEE RID: 3310 RVA: 0x00008A05 File Offset: 0x00006E05
		// (set) Token: 0x06000CEF RID: 3311 RVA: 0x00008A0F File Offset: 0x00006E0F
		private Label _lbl5segundos;
		internal virtual Label lbl5segundos
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700057E RID: 1406
		// (get) Token: 0x06000CF0 RID: 3312 RVA: 0x00008A18 File Offset: 0x00006E18
		// (set) Token: 0x06000CF1 RID: 3313 RVA: 0x00008A22 File Offset: 0x00006E22
		private Panel _Panel3;
		internal virtual Panel Panel3
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x06000CF2 RID: 3314 RVA: 0x00115EB0 File Offset: 0x001142B0
		private void Button1_Click(object sender, EventArgs e)
		{
			SqlQuery sqlQuery = new SqlQuery();
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			int num = 0;
			this.lblidperfil.Text = Conversions.ToString(0);
			string text = string.Concat(new string[]
			{
				"SELECT c , d , f , e from D Where c ='",
				Tools.Encriptar(this.txtlogin.Text.Trim()),
				"' and d = '",
				Tools.Encriptar(this.txtcontraseña.Text.Trim()),
				"'"
			});
			SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
			bool hasRows = sqlDataReader.HasRows;
			checked
			{
				if (hasRows)
				{
					while (sqlDataReader.Read())
					{
						this.login = Conversions.ToString(sqlDataReader[0]);
						this.password = Conversions.ToString(sqlDataReader[1]);
						this.perfil = Tools.Desencriptar(sqlDataReader[2].ToString().Trim());
						this.administrador = Tools.Desencriptar(sqlDataReader[3].ToString().Trim());
						this.lblidperfil.Text = this.perfil;
						MyProject.Forms.main.lblNombreUsuario.Text = this.txtlogin.Text;
					}
					sqlDataReader.Close();
					text = "select c,d,e,f,g,h,i,j,k,l,m,n,o,p,q,r,s,t,w,x from E where a ='" + this.lblidperfil.Text + "'";
					sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
					bool flag = sqlDataReader.Read();
					if (flag)
					{
						string text2 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
						string text3 = Tools.Desencriptar(sqlDataReader[1].ToString().Trim());
						string text4 = Tools.Desencriptar(sqlDataReader[2].ToString().Trim());
						string text5 = Tools.Desencriptar(sqlDataReader[3].ToString().Trim());
						string text6 = Tools.Desencriptar(sqlDataReader[4].ToString().Trim());
						string text7 = Tools.Desencriptar(sqlDataReader[5].ToString().Trim());
						string text8 = Tools.Desencriptar(sqlDataReader[6].ToString().Trim());
						string text9 = Tools.Desencriptar(sqlDataReader[7].ToString().Trim());
						string text10 = Tools.Desencriptar(sqlDataReader[8].ToString().Trim());
						string text11 = Tools.Desencriptar(sqlDataReader[9].ToString().Trim());
						string text12 = Tools.Desencriptar(sqlDataReader[10].ToString().Trim());
						string text13 = Tools.Desencriptar(sqlDataReader[11].ToString().Trim());
						string text14 = Tools.Desencriptar(sqlDataReader[12].ToString().Trim());
						string text15 = Tools.Desencriptar(sqlDataReader[13].ToString().Trim());
						string text16 = Tools.Desencriptar(sqlDataReader[14].ToString().Trim());
						string text17 = Tools.Desencriptar(sqlDataReader[15].ToString().Trim());
						string text18 = Tools.Desencriptar(sqlDataReader[16].ToString().Trim());
						string text19 = Tools.Desencriptar(sqlDataReader[17].ToString().Trim());
						string text20 = Tools.Desencriptar(sqlDataReader[18].ToString().Trim());
						string text21 = Tools.Desencriptar(sqlDataReader[19].ToString().Trim());
						this.lblmodificaticket.Text = text2;
						this.lblEliminaFolios.Text = text3;
						this.lblEliminarproductos.Text = text4;
						this.lblModificaTurnos.Text = text5;
						this.lblReportes.Text = text6;
						this.lblSOS.Text = text7;
						this.lblBitacora.Text = text8;
						this.lblconfiguracion.Text = text9;
						this.lblBasededatos.Text = text10;
						this.lblusuarioperfil.Text = text11;
						this.lblparametros.Text = text12;
						this.lblconexiondbo.Text = text13;
						this.lblautofactura.Text = text14;
						this.lblasignarproducto.Text = text15;
						this.lblicencia.Text = text16;
						this.lblEmail.Text = text17;
						this.lblSustituirProd.Text = text18;
						this.lblEliminarReemplaza.Text = text19;
						this.lblImprimeTicket.Text = text20;
						this.lblEmpresa_Tickets.Text = text21;
						sqlDataReader.Close();
					}
					bool flag2 = (Operators.CompareString(Tools.Encriptar(this.txtlogin.Text.Trim()), this.login, false) == 0) & (Operators.CompareString(Tools.Encriptar(this.txtcontraseña.Text.Trim()), this.password, false) == 0);
					if (flag2)
					{
						bool flag3 = Operators.CompareString(this.administrador, "1", false) == 0;
						if (flag3)
						{
							sqlDataReader.Close();
							base.Dispose();
							MyProject.Forms.main.Show();
							MyProject.Forms.main.PanelMenuModulo.Visible = true;
							MyProject.Forms.main.MainMenuStrip.Visible = false;
							this.btnCrearUsuario.Visible = false;
							MyProject.Forms.main.PanelContenedorForms.Visible = true;
							MyProject.Forms.main.Panel1.Visible = true;
							base.Dispose();
							MyProject.Forms.main.Show();
							MyProject.Forms.main.PanelMenuModulo.Visible = true;
							MyProject.Forms.main.MainMenuStrip.Visible = false;
							MyProject.Forms.main.PanelContenedorForms.Visible = true;
							MyProject.Forms.main.Panel1.Visible = true;
						}
						bool flag4 = Operators.CompareString(this.administrador, "0", false) == 0;
						if (flag4)
						{
							bool flag5 = Operators.CompareString(this.lblSustituirProd.Text, "1", false) == 0;
							if (flag5)
							{
								MyProject.Forms.main.btnRemplazarProductos.Enabled = true;
							}
							else
							{
								MyProject.Forms.main.btnRemplazarProductos.Enabled = false;
							}
							bool flag6 = Operators.CompareString(this.lblEliminarReemplaza.Text, "1", false) == 0;
							if (flag6)
							{
								MyProject.Forms.main.btnEliminaYRemplaza.Enabled = true;
							}
							else
							{
								MyProject.Forms.main.btnEliminaYRemplaza.Enabled = false;
							}
							bool flag7 = Operators.CompareString(this.lblmodificaticket.Text, "1", false) == 0;
							if (flag7)
							{
								MyProject.Forms.main.BtnModificar1Ticket.Enabled = true;
							}
							else
							{
								MyProject.Forms.main.BtnModificar1Ticket.Enabled = false;
							}
							bool flag8 = Operators.CompareString(this.lblEliminaFolios.Text, "1", false) == 0;
							if (flag8)
							{
								MyProject.Forms.main.btnEliminacionMasiva.Enabled = true;
							}
							else
							{
								MyProject.Forms.main.btnEliminacionMasiva.Enabled = false;
							}
							bool flag9 = Operators.CompareString(this.lblEliminarproductos.Text, "1", false) == 0;
							if (flag9)
							{
								MyProject.Forms.main.btnEliminarProductos.Enabled = true;
							}
							else
							{
								MyProject.Forms.main.btnEliminarProductos.Enabled = false;
							}
							bool flag10 = Operators.CompareString(this.lblModificaTurnos.Text, "1", false) == 0;
							if (flag10)
							{
								MyProject.Forms.main.BtnModificarTurnos.Enabled = true;
							}
							else
							{
								MyProject.Forms.main.BtnModificarTurnos.Enabled = false;
							}
							bool flag11 = Operators.CompareString(this.lblReportes.Text, "1", false) == 0;
							if (flag11)
							{
								MyProject.Forms.main.BtnReportes.Enabled = true;
							}
							else
							{
								MyProject.Forms.main.BtnReportes.Enabled = false;
							}
							bool flag12 = Operators.CompareString(this.lblSOS.Text, "1", false) == 0;
							if (flag12)
							{
								MyProject.Forms.main.btnPanico.Enabled = true;
							}
							else
							{
								MyProject.Forms.main.btnPanico.Enabled = false;
							}
							bool flag13 = Operators.CompareString(this.lblBitacora.Text, "1", false) == 0;
							if (flag13)
							{
								MyProject.Forms.main.BtnBitacora.Enabled = true;
							}
							else
							{
								MyProject.Forms.main.BtnBitacora.Enabled = false;
							}
							bool flag14 = Operators.CompareString(this.lblconfiguracion.Text, "1", false) == 0;
							if (flag14)
							{
								MyProject.Forms.main.btnConfiguracion.Enabled = true;
							}
							else
							{
								MyProject.Forms.main.btnConfiguracion.Enabled = false;
							}
							bool flag15 = Operators.CompareString(this.lblBasededatos.Text, "1", false) == 0;
							if (flag15)
							{
								MyProject.Forms.main.BtnRespaldar.Enabled = true;
							}
							else
							{
								MyProject.Forms.main.BtnRespaldar.Enabled = false;
							}
							bool flag16 = Operators.CompareString(this.lblusuarioperfil.Text, "1", false) == 0;
							if (flag16)
							{
								MyProject.Forms.main.btnUsuariosyPerfiles.Enabled = true;
							}
							else
							{
								MyProject.Forms.main.btnUsuariosyPerfiles.Enabled = false;
							}
							bool flag17 = Operators.CompareString(this.lblparametros.Text, "1", false) == 0;
							if (flag17)
							{
								MyProject.Forms.main.Parametros.Enabled = true;
							}
							else
							{
								MyProject.Forms.main.Parametros.Enabled = false;
							}
							bool flag18 = Operators.CompareString(this.lblconexiondbo.Text, "1", false) == 0;
							if (flag18)
							{
								MyProject.Forms.main.BtnServerConfig.Enabled = true;
							}
							else
							{
								MyProject.Forms.main.BtnServerConfig.Enabled = false;
							}
							bool flag19 = Operators.CompareString(this.lblautofactura.Text, "1", false) == 0;
							if (flag19)
							{
								MyProject.Forms.main.BtnAutoFactura.Enabled = true;
							}
							else
							{
								MyProject.Forms.main.BtnAutoFactura.Enabled = false;
							}
							bool flag20 = Operators.CompareString(this.lblasignarproducto.Text, "1", false) == 0;
							if (flag20)
							{
								MyProject.Forms.main.btnTablas.Enabled = true;
							}
							else
							{
								MyProject.Forms.main.btnTablas.Enabled = false;
							}
							bool flag21 = Operators.CompareString(this.lblicencia.Text, "1", false) == 0;
							if (flag21)
							{
								MyProject.Forms.main.BtnLicencia.Enabled = true;
							}
							else
							{
								MyProject.Forms.main.BtnLicencia.Enabled = false;
							}
							bool flag22 = Operators.CompareString(this.lblEmail.Text, "1", false) == 0;
							if (flag22)
							{
								MyProject.Forms.main.btnEmail.Enabled = true;
							}
							else
							{
								MyProject.Forms.main.btnEmail.Enabled = false;
							}
							bool flag23 = Operators.CompareString(this.lblImprimeTicket.Text, "1", false) == 0;
							if (flag23)
							{
								MyProject.Forms.main.btnReImprimirTickets.Enabled = true;
							}
							else
							{
								MyProject.Forms.main.btnReImprimirTickets.Enabled = false;
							}
							bool flag24 = Operators.CompareString(this.lblEmpresa_Tickets.Text, "1", false) == 0;
							if (flag24)
							{
								MyProject.Forms.main.btnEmpresa.Enabled = true;
							}
							else
							{
								MyProject.Forms.main.btnEmpresa.Enabled = false;
							}
						}
						base.Dispose();
						MyProject.Forms.main.Show();
						MyProject.Forms.main.PanelMenuModulo.Visible = true;
						MyProject.Forms.main.MainMenuStrip.Visible = false;
						this.btnCrearUsuario.Visible = false;
						MyProject.Forms.main.PanelContenedorForms.Visible = true;
						MyProject.Forms.main.Panel1.Visible = true;
					}
				}
				else
				{
					bool flag25 = (Operators.CompareString(this.txtlogin.Text, this.login, false) != 0) & (Operators.CompareString(this.txtcontraseña.Text, this.password, false) != 0);
					if (flag25)
					{
						num++;
						MessageBox.Show("El usuario o la contraseña no son correctos.", "Acceso", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
						this.lblcontador.Text = Conversions.ToString(num);
					}
				}
				num++;
				sqlDataReader.Close();
			}
		}

		// Token: 0x06000CF3 RID: 3315 RVA: 0x00008A2B File Offset: 0x00006E2B
		private void txtusuario_Click(object sender, EventArgs e)
		{
			this.txtlogin.Text = "";
			this.txtlogin.Focus();
		}

		// Token: 0x06000CF4 RID: 3316 RVA: 0x000020A9 File Offset: 0x000004A9
		private void txtcontraseña_TextChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x06000CF5 RID: 3317 RVA: 0x00008A4B File Offset: 0x00006E4B
		private void txtcontraseña_Click(object sender, EventArgs e)
		{
			this.txtcontraseña.Text = "";
			this.txtcontraseña.Focus();
		}

		// Token: 0x06000CF6 RID: 3318 RVA: 0x00116BF4 File Offset: 0x00114FF4
		private void LOGIN_Load(object sender, EventArgs e)
		{
			ModuloAdicional.main.Trace("login load inicio");
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			MyProject.Forms.frmElegirEmpresa.Close();
			ModuloAdicional.main.Trace("login empresa cerrada");
			this.lblseconds.Text = this.Counter.ToString();
			this.Timer1.Interval = checked((int)Math.Round(TimeSpan.FromSeconds(1.0).TotalMilliseconds));
			try
			{
				string text = "SELECT * FROM D ";
				SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
				bool hasRows = sqlDataReader.HasRows;
				if (hasRows)
				{
					sqlDataReader.Close();
					this.btnCrearUsuario.Visible = false;
					this.txtlogin.Text = "Usuario";
					this.txtcontraseña.Text = "Contraseña";
				}
				else
				{
					bool flag = !sqlDataReader.HasRows;
					if (flag)
					{
						this.txtlogin.Text = "Usuario Distribuidor";
						this.txtcontraseña.Text = "Contraseña";
						this.btnCrearUsuario.Visible = true;
					}
				}
				sqlDataReader.Close();
			}
			catch (Exception ex)
			{
			}
			ModuloAdicional.main.Trace("login load fin");
		}

		// Token: 0x06000CF7 RID: 3319 RVA: 0x00116D1C File Offset: 0x0011511C
		private void Button2_Click_1(object sender, EventArgs e)
		{
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			SqlQuery sqlQuery = new SqlQuery();
			string text = "SuperAdmin";
			string text2 = "1";
			string text3 = "0";
			string text4 = "0";
			text = Tools.Encriptar(text.ToString().Trim());
			text2 = Tools.Encriptar(text2.ToString().Trim());
			text3 = Tools.Encriptar(text3.ToString().Trim());
			text4 = Tools.Encriptar(text4.ToString().Trim());
			bool flag = (Operators.CompareString(this.txtlogin.Text, "", false) != 0) & (Operators.CompareString(this.txtlogin.Text, "Nuevo Usuario", false) != 0) & (Operators.CompareString(this.txtcontraseña.Text, "", false) != 0) & (Operators.CompareString(this.txtcontraseña.Text, "Nueva Contraseña", false) != 0);
			if (flag)
			{
				try
				{
					string text5 = string.Concat(new string[]
					{
						"insert into D (b,c,d,e,f,g) values ('",
						text.ToString(),
						"','",
						Tools.Encriptar(this.txtlogin.Text.Trim()),
						"','",
						Tools.Encriptar(this.txtcontraseña.Text.Trim()),
						"','",
						text2.ToString(),
						"','",
						text3.ToString(),
						"','",
						text4.ToString(),
						"')"
					});
					sqlQuery_Conn.execQuery_conn(text5);
				}
				catch (Exception ex)
				{
				}
				try
				{
					string text5 = "update gruposiclasificacion set clasificacionventa=2 where descripcion='ALIMENTOS'\r\n                            update gruposiclasificacion set clasificacionventa=1 where descripcion='BEBIDAS'\r\n                            update gruposiclasificacion set clasificacionventa=3 where descripcion='OTROS'";
					sqlQuery.execQuery(text5);
				}
				catch (Exception ex2)
				{
				}
				Interaction.MsgBox("Usuario: Super Administrador creado correctamente, el programa se cerrar automaticamenete.! \r\n          Ejecutalo nuevamente para continuar con la configuración.", MsgBoxStyle.OkOnly, MessageBoxIcon.Asterisk);
				MyProject.Forms.main.Close();
				base.Close();
			}
			else
			{
				Interaction.MsgBox("El campo Usuario y Contraseña no pueden quedar vacios o sin modificar el texto por default!", MsgBoxStyle.OkOnly, null);
			}
		}

		// Token: 0x06000CF8 RID: 3320 RVA: 0x00008A6B File Offset: 0x00006E6B
		private void PictureBox2_Click(object sender, EventArgs e)
		{
			base.Hide();
			MyProject.Forms.frmElegirEmpresa.Show();
			MyProject.Forms.main.Close();
		}

		// Token: 0x06000CF9 RID: 3321 RVA: 0x00008A95 File Offset: 0x00006E95
		private void btnVerPassword_Click(object sender, EventArgs e)
		{
			this.Timer1.Start();
			this.txtcontraseña.UseSystemPasswordChar = false;
		}

		// Token: 0x06000CFA RID: 3322 RVA: 0x00116F44 File Offset: 0x00115344
		private void Timer1_Tick(object sender, EventArgs e)
		{
			checked
			{
				this.Counter++;
				this.lblseconds.Text = this.Counter.ToString();
				bool flag = Operators.CompareString(this.lblseconds.Text, this.lbl5segundos.Text, false) == 0;
				if (flag)
				{
					this.Timer1.Stop();
					this.txtcontraseña.UseSystemPasswordChar = true;
					this.lblseconds.Text = Conversions.ToString(0);
					this.Counter = 0;
				}
			}
		}

		// Token: 0x06000CFB RID: 3323 RVA: 0x00008AB1 File Offset: 0x00006EB1
		private void txtcontraseña_Leave(object sender, EventArgs e)
		{
			this.Button1.Focus();
		}

		// Token: 0x06000CFC RID: 3324 RVA: 0x00116FD0 File Offset: 0x001153D0
		private void txtcontraseña_KeyDown(object sender, KeyEventArgs e)
		{
			bool flag = e.KeyCode == Keys.Return;
			if (flag)
			{
				this.Button1.PerformClick();
			}
		}

		// Token: 0x040005FD RID: 1533
		private string login;

		// Token: 0x040005FE RID: 1534
		private string password;

		// Token: 0x040005FF RID: 1535
		private string perfil;

		// Token: 0x04000600 RID: 1536
		private string administrador;

		// Token: 0x04000601 RID: 1537
		public int Counter;
	}
}




