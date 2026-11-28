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
	// Token: 0x0200001D RID: 29
	[DesignerGenerated]
	public partial class frmImprimir_Tickets : Form
	{
		// Token: 0x06000BE8 RID: 3048 RVA: 0x0010B34C File Offset: 0x0010974C
		public frmImprimir_Tickets()
		{
			base.Load += this.frmImprimir_Tickets_Load;
			this.sess_ESC = "\u001b!";
			this.sess_EPSON_BOLD_ON = this.sess_ESC + "\u0010" + this.sess_ESC + " ";
			this.sess_EPSON_BOLD_OFF = this.sess_ESC + "\0" + this.sess_ESC + "\0";
			this.sess_STAR_BOLD_ON = this.sess_ESC + "\u000e" + this.sess_ESC + "\u000f";
			this.sess_STAR_BOLD_OFF = this.sess_ESC + "\u0004" + this.sess_ESC + "\u0005";
			this.CortePapel = "\u001dVB\0";
			this.DobleAlto = this.sess_ESC + "\u0010";
			this.DobleAlto_OFF = this.sess_ESC + "\0";
			this.DobleAncho_ON = this.sess_ESC + "!";
			this.DobleAncho_OFF = this.sess_ESC + "\0";
			this.eCentro = "\u001ba1";
			this.eCentro_OFF = this.sess_ESC + "\0";
			this.eRight = this.sess_ESC + "\u001b" + this.sess_ESC + "a2";
			this.sess_PRINT_BOLD_ON = this.sess_ESC + "\u0011";
			this.sess_PRINT_BOLD_OFF = this.sess_ESC + "\0";
			this.InitializeComponent();
			Theme.Apply(this);
		}

		// Token: 0x1700050F RID: 1295
		// (get) Token: 0x06000BEB RID: 3051 RVA: 0x000081D3 File Offset: 0x000065D3
		// (set) Token: 0x06000BEC RID: 3052 RVA: 0x000081DD File Offset: 0x000065DD
		private Panel _Panel1;
		internal virtual Panel Panel1
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000510 RID: 1296
		// (get) Token: 0x06000BED RID: 3053 RVA: 0x000081E6 File Offset: 0x000065E6
		// (set) Token: 0x06000BEE RID: 3054 RVA: 0x000081F0 File Offset: 0x000065F0
		private Label _lblTarjeta;
		internal virtual Label lblTarjeta
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000511 RID: 1297
		// (get) Token: 0x06000BEF RID: 3055 RVA: 0x000081F9 File Offset: 0x000065F9
		// (set) Token: 0x06000BF0 RID: 3056 RVA: 0x0010CD90 File Offset: 0x0010B190
		private Button _btnVistaPrevia;
		internal virtual Button btnVistaPrevia
		{
			[CompilerGenerated]
			get
			{
				return this._btnVistaPrevia;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.btnVistaPrevia_Click);
				Button button = this._btnVistaPrevia;
				if (button != null)
				{
					button.Click -= eventHandler;
				}
				this._btnVistaPrevia = value;
				button = this._btnVistaPrevia;
				if (button != null)
				{
					button.Click += eventHandler;
				}
			}
		}

		// Token: 0x17000512 RID: 1298
		// (get) Token: 0x06000BF1 RID: 3057 RVA: 0x00008203 File Offset: 0x00006603
		// (set) Token: 0x06000BF2 RID: 3058 RVA: 0x0010CDD4 File Offset: 0x0010B1D4
		private GroupBox _groupPeriodo;
		internal virtual GroupBox groupPeriodo
		{
			[CompilerGenerated]
			get
			{
				return this._groupPeriodo;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.groupPeriodo_Enter);
				GroupBox groupBox = this._groupPeriodo;
				if (groupBox != null)
				{
					groupBox.Enter -= eventHandler;
				}
				this._groupPeriodo = value;
				groupBox = this._groupPeriodo;
				if (groupBox != null)
				{
					groupBox.Enter += eventHandler;
				}
			}
		}

		// Token: 0x17000513 RID: 1299
		// (get) Token: 0x06000BF3 RID: 3059 RVA: 0x0000820D File Offset: 0x0000660D
		// (set) Token: 0x06000BF4 RID: 3060 RVA: 0x00008217 File Offset: 0x00006617
		private Label _Label4;
		internal virtual Label Label4
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000514 RID: 1300
		// (get) Token: 0x06000BF5 RID: 3061 RVA: 0x00008220 File Offset: 0x00006620
		// (set) Token: 0x06000BF6 RID: 3062 RVA: 0x0000822A File Offset: 0x0000662A
		private ComboBox _cmbxEmpresa;
		internal virtual ComboBox cmbxEmpresa
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000515 RID: 1301
		// (get) Token: 0x06000BF7 RID: 3063 RVA: 0x00008233 File Offset: 0x00006633
		// (set) Token: 0x06000BF8 RID: 3064 RVA: 0x0000823D File Offset: 0x0000663D
		private Label _Label18;
		internal virtual Label Label18
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000516 RID: 1302
		// (get) Token: 0x06000BF9 RID: 3065 RVA: 0x00008246 File Offset: 0x00006646
		// (set) Token: 0x06000BFA RID: 3066 RVA: 0x0010CE18 File Offset: 0x0010B218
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

		// Token: 0x17000517 RID: 1303
		// (get) Token: 0x06000BFB RID: 3067 RVA: 0x00008250 File Offset: 0x00006650
		// (set) Token: 0x06000BFC RID: 3068 RVA: 0x0000825A File Offset: 0x0000665A
		private Label _Label7;
		internal virtual Label Label7
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000518 RID: 1304
		// (get) Token: 0x06000BFD RID: 3069 RVA: 0x00008263 File Offset: 0x00006663
		// (set) Token: 0x06000BFE RID: 3070 RVA: 0x0000826D File Offset: 0x0000666D
		private ComboBox _cmbxSerie;
		internal virtual ComboBox cmbxSerie
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000519 RID: 1305
		// (get) Token: 0x06000BFF RID: 3071 RVA: 0x00008276 File Offset: 0x00006676
		// (set) Token: 0x06000C00 RID: 3072 RVA: 0x00008280 File Offset: 0x00006680
		private Label _Label17;
		internal virtual Label Label17
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700051A RID: 1306
		// (get) Token: 0x06000C01 RID: 3073 RVA: 0x00008289 File Offset: 0x00006689
		// (set) Token: 0x06000C02 RID: 3074 RVA: 0x0010CE5C File Offset: 0x0010B25C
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

		// Token: 0x1700051B RID: 1307
		// (get) Token: 0x06000C03 RID: 3075 RVA: 0x00008293 File Offset: 0x00006693
		// (set) Token: 0x06000C04 RID: 3076 RVA: 0x0000829D File Offset: 0x0000669D
		private DateTimePicker _dateHoraFin;
		internal virtual DateTimePicker dateHoraFin
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700051C RID: 1308
		// (get) Token: 0x06000C05 RID: 3077 RVA: 0x000082A6 File Offset: 0x000066A6
		// (set) Token: 0x06000C06 RID: 3078 RVA: 0x000082B0 File Offset: 0x000066B0
		private DateTimePicker _dateHoraIni;
		internal virtual DateTimePicker dateHoraIni
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700051D RID: 1309
		// (get) Token: 0x06000C07 RID: 3079 RVA: 0x000082B9 File Offset: 0x000066B9
		// (set) Token: 0x06000C08 RID: 3080 RVA: 0x000082C3 File Offset: 0x000066C3
		private DateTimePicker _dateFechaFin;
		internal virtual DateTimePicker dateFechaFin
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700051E RID: 1310
		// (get) Token: 0x06000C09 RID: 3081 RVA: 0x000082CC File Offset: 0x000066CC
		// (set) Token: 0x06000C0A RID: 3082 RVA: 0x000082D6 File Offset: 0x000066D6
		private Label _Label3;
		internal virtual Label Label3
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700051F RID: 1311
		// (get) Token: 0x06000C0B RID: 3083 RVA: 0x000082DF File Offset: 0x000066DF
		// (set) Token: 0x06000C0C RID: 3084 RVA: 0x000082E9 File Offset: 0x000066E9
		private DateTimePicker _dateFechaIni;
		internal virtual DateTimePicker dateFechaIni
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000520 RID: 1312
		// (get) Token: 0x06000C0D RID: 3085 RVA: 0x000082F2 File Offset: 0x000066F2
		// (set) Token: 0x06000C0E RID: 3086 RVA: 0x000082FC File Offset: 0x000066FC
		private Label _Label8;
		internal virtual Label Label8
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000521 RID: 1313
		// (get) Token: 0x06000C0F RID: 3087 RVA: 0x00008305 File Offset: 0x00006705
		// (set) Token: 0x06000C10 RID: 3088 RVA: 0x0010CEA0 File Offset: 0x0010B2A0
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

		// Token: 0x17000522 RID: 1314
		// (get) Token: 0x06000C11 RID: 3089 RVA: 0x0000830F File Offset: 0x0000670F
		// (set) Token: 0x06000C12 RID: 3090 RVA: 0x0010CEE4 File Offset: 0x0010B2E4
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
				DataGridViewCellEventHandler dataGridViewCellEventHandler = new DataGridViewCellEventHandler(this.dgvNotas_CellClick);
				DataGridViewCellEventHandler dataGridViewCellEventHandler2 = new DataGridViewCellEventHandler(this.dgvNotas_CellContentClick);
				DataGridView dataGridView = this._dgvNotas;
				if (dataGridView != null)
				{
					dataGridView.CellClick -= dataGridViewCellEventHandler;
					dataGridView.CellContentClick -= dataGridViewCellEventHandler2;
				}
				this._dgvNotas = value;
				dataGridView = this._dgvNotas;
				if (dataGridView != null)
				{
					dataGridView.CellClick += dataGridViewCellEventHandler;
					dataGridView.CellContentClick += dataGridViewCellEventHandler2;
				}
			}
		}

		// Token: 0x17000523 RID: 1315
		// (get) Token: 0x06000C13 RID: 3091 RVA: 0x00008319 File Offset: 0x00006719
		// (set) Token: 0x06000C14 RID: 3092 RVA: 0x0010CF44 File Offset: 0x0010B344
		private GroupBox _GroupBox_Imprimir;
		internal virtual GroupBox GroupBox_Imprimir
		{
			[CompilerGenerated]
			get
			{
				return this._GroupBox_Imprimir;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.GroupBox_Imprimir_Enter);
				GroupBox groupBox = this._GroupBox_Imprimir;
				if (groupBox != null)
				{
					groupBox.Enter -= eventHandler;
				}
				this._GroupBox_Imprimir = value;
				groupBox = this._GroupBox_Imprimir;
				if (groupBox != null)
				{
					groupBox.Enter += eventHandler;
				}
			}
		}

		// Token: 0x17000524 RID: 1316
		// (get) Token: 0x06000C15 RID: 3093 RVA: 0x00008323 File Offset: 0x00006723
		// (set) Token: 0x06000C16 RID: 3094 RVA: 0x0010CF88 File Offset: 0x0010B388
		private CheckBox _CheckBox1;
		internal virtual CheckBox CheckBox1
		{
			[CompilerGenerated]
			get
			{
				return this._CheckBox1;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.CheckBox1_CheckedChanged);
				CheckBox checkBox = this._CheckBox1;
				if (checkBox != null)
				{
					checkBox.CheckedChanged -= eventHandler;
				}
				this._CheckBox1 = value;
				checkBox = this._CheckBox1;
				if (checkBox != null)
				{
					checkBox.CheckedChanged += eventHandler;
				}
			}
		}

		// Token: 0x17000525 RID: 1317
		// (get) Token: 0x06000C17 RID: 3095 RVA: 0x0000832D File Offset: 0x0000672D
		// (set) Token: 0x06000C18 RID: 3096 RVA: 0x0010CFCC File Offset: 0x0010B3CC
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

		// Token: 0x17000526 RID: 1318
		// (get) Token: 0x06000C19 RID: 3097 RVA: 0x00008337 File Offset: 0x00006737
		// (set) Token: 0x06000C1A RID: 3098 RVA: 0x00008341 File Offset: 0x00006741
		private CheckBox _CheckBox2;
		internal virtual CheckBox CheckBox2
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000527 RID: 1319
		// (get) Token: 0x06000C1B RID: 3099 RVA: 0x0000834A File Offset: 0x0000674A
		// (set) Token: 0x06000C1C RID: 3100 RVA: 0x00008354 File Offset: 0x00006754
		private Label _lblimpresora;
		internal virtual Label lblimpresora
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000528 RID: 1320
		// (get) Token: 0x06000C1D RID: 3101 RVA: 0x0000835D File Offset: 0x0000675D
		// (set) Token: 0x06000C1E RID: 3102 RVA: 0x00008367 File Offset: 0x00006767
		private Label _Label1;
		internal virtual Label Label1
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000529 RID: 1321
		// (get) Token: 0x06000C1F RID: 3103 RVA: 0x00008370 File Offset: 0x00006770
		// (set) Token: 0x06000C20 RID: 3104 RVA: 0x0000837A File Offset: 0x0000677A
		private TextBox _txtTotalTickets;
		internal virtual TextBox txtTotalTickets
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700052A RID: 1322
		// (get) Token: 0x06000C21 RID: 3105 RVA: 0x00008383 File Offset: 0x00006783
		// (set) Token: 0x06000C22 RID: 3106 RVA: 0x0010D010 File Offset: 0x0010B410
		private CheckBox _CheckBox3_Todos;
		internal virtual CheckBox CheckBox3_Todos
		{
			[CompilerGenerated]
			get
			{
				return this._CheckBox3_Todos;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.CheckBox3_Todos_CheckedChanged);
				CheckBox checkBox = this._CheckBox3_Todos;
				if (checkBox != null)
				{
					checkBox.CheckedChanged -= eventHandler;
				}
				this._CheckBox3_Todos = value;
				checkBox = this._CheckBox3_Todos;
				if (checkBox != null)
				{
					checkBox.CheckedChanged += eventHandler;
				}
			}
		}

		// Token: 0x1700052B RID: 1323
		// (get) Token: 0x06000C23 RID: 3107 RVA: 0x0000838D File Offset: 0x0000678D
		// (set) Token: 0x06000C24 RID: 3108 RVA: 0x00008397 File Offset: 0x00006797
		private Label _Label70;
		internal virtual Label Label70
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700052C RID: 1324
		// (get) Token: 0x06000C25 RID: 3109 RVA: 0x000083A0 File Offset: 0x000067A0
		// (set) Token: 0x06000C26 RID: 3110 RVA: 0x000083AA File Offset: 0x000067AA
		private Label _lblTipoArchivo;
		internal virtual Label lblTipoArchivo
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x06000C27 RID: 3111 RVA: 0x0010D054 File Offset: 0x0010B454
		private void frmImprimir_Tickets_Load(object sender, EventArgs e)
		{
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			string text = "SELECT Top 1 ao FROM H";
			SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
			bool flag = sqlDataReader.Read();
			if (flag)
			{
				string text2 = Conversions.ToString(sqlDataReader[0]);
				this.lblTipoArchivo.Text = Tools.Desencriptar(text2).ToString().Trim();
			}
			sqlDataReader.Close();
			this.iniciaGridFolio();
			this.llenaCombos();
			this.dateHoraFin.Format = DateTimePickerFormat.Custom;
			this.dateHoraFin.CustomFormat = "hh:mm:ss tt";
			this.dateHoraIni.Format = DateTimePickerFormat.Custom;
			this.dateHoraIni.CustomFormat = "hh:mm:ss tt";
			this.dateFechaIni.Format = DateTimePickerFormat.Custom;
			this.dateFechaIni.CustomFormat = "dd/MM/yyyy";
			this.dateFechaFin.Format = DateTimePickerFormat.Custom;
			this.dateFechaFin.CustomFormat = "dd/MM/yyyy";
			this.dateFechaIni.Value = this.dateFechaIni.MinDate;
			this.dateFechaFin.Value = this.dateFechaFin.MinDate;
			this.btnVistaPrevia.Text = "Vista Previa";
			this.cmbAnio.Enabled = true;
			this.ComboBox1.Enabled = false;
			this.dateFechaFin.Enabled = false;
			this.dateFechaIni.Enabled = false;
			this.btnVistaPrevia.Enabled = false;
			this.GroupBox_Imprimir.Enabled = false;
			this.cmbxSerie.Enabled = false;
			this.CheckBox3_Todos.Enabled = false;
			text = "SELECT af from H";
			sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
			bool flag2 = sqlDataReader.Read();
			if (flag2)
			{
				string text3 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
				bool flag3 = Operators.CompareString(text3, "", false) == 0;
				if (flag3)
				{
					this.cmbAnio.Enabled = false;
					Interaction.MsgBox("Par utilizar esta funcion , dirigete a Configuracion > Empresa/Tickets > Edita y Activa los parametros!", MsgBoxStyle.OkOnly, null);
				}
				else
				{
					this.lblimpresora.Text = text3.ToString();
				}
			}
			sqlDataReader.Close();
		}

		// Token: 0x06000C28 RID: 3112 RVA: 0x0010D274 File Offset: 0x0010B674
		private void llenaCombos()
		{
			SqlQuery sqlQuery = new SqlQuery();
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			this.cmbxEmpresa.Items.Clear();
			this.cmbxSerie.Items.Clear();
			SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery.execReader("select distinct(idempresa) from empresas");
			while (sqlDataReader.Read())
			{
				this.cmbxEmpresa.Items.Add(sqlDataReader[0].ToString());
			}
			sqlDataReader = (SqlDataReader)sqlQuery.execReader("select distinct(serie) from folios");
			this.cmbxSerie.Items.Add("Todas");
			while (sqlDataReader.Read())
			{
				this.cmbxSerie.Items.Add(sqlDataReader[0].ToString());
			}
			sqlDataReader.Close();
			this.cmbxSerie.SelectedIndex = 0;
			this.cmbxEmpresa.SelectedIndex = 0;
			sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn("select distinct (b) from G");
			bool hasRows = sqlDataReader.HasRows;
			if (hasRows)
			{
				while (sqlDataReader.Read())
				{
					this.cmbAnio.Items.Add(Tools.Desencriptar(sqlDataReader[0].ToString().Trim()));
				}
			}
			sqlDataReader.Close();
		}

		// Token: 0x06000C29 RID: 3113 RVA: 0x00010F50 File Offset: 0x0000F350
		public void DoubleBufferedASD(DataGridView dgv, bool setting)
		{
			Type type = dgv.GetType();
			PropertyInfo property = type.GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic);
			property.SetValue(dgv, setting, null);
		}

		// Token: 0x06000C2A RID: 3114 RVA: 0x0010D3BC File Offset: 0x0010B7BC
		private void iniciaGridFolio()
		{
			DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn = new DataGridViewCheckBoxColumn();
			this.dgvNotas.Rows.Clear();
			this.dgvNotas.ColumnCount = 13;
			this.dgvNotas.Columns[0].Name = "id_nota";
			this.dgvNotas.Columns[0].Visible = false;
			this.dgvNotas.Columns[0].ReadOnly = true;
			this.dgvNotas.Columns[0].Width = 60;
			this.dgvNotas.Columns[1].Name = "Serie";
			this.dgvNotas.Columns[1].Width = 60;
			this.dgvNotas.Columns[1].ReadOnly = true;
			this.dgvNotas.Columns[2].Name = "Folio";
			this.dgvNotas.Columns[2].Width = 60;
			this.dgvNotas.Columns[3].Name = "Mesa";
			this.dgvNotas.Columns[3].Width = 100;
			this.dgvNotas.Columns[3].ReadOnly = true;
			this.dgvNotas.Columns[4].Name = "Fecha";
			this.dgvNotas.Columns[4].Width = 170;
			this.dgvNotas.Columns[5].Name = "Facturado";
			this.dgvNotas.Columns[5].Width = 80;
			this.dgvNotas.Columns[6].Name = "Cancelado";
			this.dgvNotas.Columns[6].Width = 80;
			this.dgvNotas.Columns[7].Name = "Descuento";
			this.dgvNotas.Columns[7].Width = 80;
			this.dgvNotas.Columns[7].ReadOnly = true;
			this.dgvNotas.Columns[8].Name = "Total";
			this.dgvNotas.Columns[8].ReadOnly = false;
			this.dgvNotas.Columns[8].Width = 80;
			this.dgvNotas.Columns[9].Name = "Efectivo";
			this.dgvNotas.Columns[9].ReadOnly = false;
			this.dgvNotas.Columns[9].Width = 80;
			this.dgvNotas.Columns[10].Name = "Tarjeta";
			this.dgvNotas.Columns[10].Width = 80;
			this.dgvNotas.Columns[10].ReadOnly = false;
			this.dgvNotas.Columns[11].Name = "Vales";
			this.dgvNotas.Columns[11].Width = 80;
			this.dgvNotas.Columns[11].ReadOnly = false;
			this.dgvNotas.Columns[12].Name = "Credito";
			this.dgvNotas.Columns[12].Width = 80;
			this.dgvNotas.Columns[12].ReadOnly = false;
			dataGridViewCheckBoxColumn.Width = 60;
			dataGridViewCheckBoxColumn.Name = "Imprimir";
			this.dgvNotas.Columns.Add(dataGridViewCheckBoxColumn);
			this.DoubleBufferedASD(this.dgvNotas, true);
		}

		// Token: 0x06000C2B RID: 3115 RVA: 0x0010D7D4 File Offset: 0x0010BBD4
		private void btnVistaPrevia_Click(object sender, EventArgs e)
		{
			this.txtTotalTickets.Text = Conversions.ToString(0);
			this.CheckBox3_Todos.Checked = true;
			this.btnVistaPrevia.Text = "Espere...";
			this.RefrescaDatos();
			this.btnVistaPrevia.Text = "Vista Previa";
		}

		// Token: 0x06000C2C RID: 3116 RVA: 0x0010D82C File Offset: 0x0010BC2C
		private void cmbAnio_SelectedIndexChanged(object sender, EventArgs e)
		{
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			this.ComboBox1.Items.Clear();
			string text = "Enero";
			text = Tools.Encriptar(text.ToString().Trim());
			string text2 = "Febrero";
			text2 = Tools.Encriptar(text2.ToString().Trim());
			string text3 = "Marzo";
			text3 = Tools.Encriptar(text3.ToString().Trim());
			string text4 = "Abril";
			text4 = Tools.Encriptar(text4.ToString().Trim());
			string text5 = "Mayo";
			text5 = Tools.Encriptar(text5.ToString().Trim());
			string text6 = "Junio";
			text6 = Tools.Encriptar(text6.ToString().Trim());
			string text7 = "Julio";
			text7 = Tools.Encriptar(text7.ToString().Trim());
			string text8 = "Agosto";
			text8 = Tools.Encriptar(text8.ToString().Trim());
			string text9 = "Septiembre";
			text9 = Tools.Encriptar(text9.ToString().Trim());
			string text10 = "Octubre";
			text10 = Tools.Encriptar(text10.ToString().Trim());
			string text11 = "Noviembre";
			text11 = Tools.Encriptar(text11.ToString().Trim());
			string text12 = "Diciembre";
			text12 = Tools.Encriptar(text12.ToString().Trim());
			SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(string.Concat(new string[]
			{
				"select distinct(c), CASE WHEN c = '",
				text.ToString(),
				"' THEN 1 WHEN c = '",
				text2.ToString(),
				"' THEN 2 WHEN c = '",
				text3.ToString(),
				"' THEN 3\tWHEN c = '",
				text4.ToString(),
				"' THEN 4\tWHEN c = '",
				text5.ToString(),
				"' THEN 5\tWHEN c = '",
				text6.ToString(),
				"' THEN 6\tWHEN c = '",
				text7.ToString().Trim(),
				"' THEN 7\tWHEN c = '",
				text8.ToString(),
				"' THEN 8\tWHEN c = '",
				text9.ToString(),
				"' THEN 9\tWHEN c = '",
				text10.ToString(),
				"' THEN 10\tWHEN c = '",
				text11.ToString(),
				"' THEN 11\tWHEN c = '",
				text12.ToString(),
				"' THEN 12 END AS monthNum from G where b = '",
				Tools.Encriptar(this.cmbAnio.Text.Trim()),
				"' order by monthNum"
			}));
			bool hasRows = sqlDataReader.HasRows;
			if (hasRows)
			{
				while (sqlDataReader.Read())
				{
					this.ComboBox1.Items.Add(Tools.Desencriptar(sqlDataReader[0].ToString().Trim()));
				}
				this.ComboBox1.Enabled = true;
			}
			sqlDataReader.Close();
		}

		// Token: 0x06000C2D RID: 3117 RVA: 0x0010DB08 File Offset: 0x0010BF08
		private void ComboBox1_SelectedIndexChanged(object sender, EventArgs e)
		{
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(string.Concat(new string[]
			{
				"select a,b,c from G where c='",
				Tools.Encriptar(this.ComboBox1.Text.Trim()),
				"' and b ='",
				Tools.Encriptar(this.cmbAnio.Text.Trim()),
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
						sqlDataReader.Close();
					}
					else
					{
						sqlDataReader.Close();
						this.dateFechaFin.Enabled = true;
						this.dateFechaIni.Enabled = true;
						this.btnVistaPrevia.Enabled = true;
						this.GroupBox_Imprimir.Enabled = true;
						this.cmbxSerie.Enabled = true;
						this.CheckBox3_Todos.Enabled = true;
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

		// Token: 0x06000C2E RID: 3118 RVA: 0x0010DDDC File Offset: 0x0010C1DC
		public void RefrescaDatos()
		{
			SqlQuery sqlQuery = new SqlQuery();
			DateTime dateTime = Convert.ToDateTime(this.dateFechaIni.Text);
			DateTime dateTime2 = Convert.ToDateTime(this.dateFechaFin.Text);
			string text = Conversions.ToDate(this.dateFechaIni.Text + " " + this.dateHoraIni.Text).ToString(Tools.strFormatoFechaLargo);
			string text2 = Conversions.ToDate(this.dateFechaFin.Text + " " + this.dateHoraFin.Text).ToString(Tools.strFormatoFechaLargo);
			int num = 0;
			string text3 = this.cmbxSerie.Text;
			bool flag = Operators.CompareString(this.lblTipoArchivo.Text, "ARCHIVO REAL", false) == 0;
			checked
			{
				bool flag5 = default(bool);
				if (flag)
				{
					bool flag2 = Operators.CompareString(text3, "Todas", false) == 0;
					if (flag2)
					{
						string text4 = string.Concat(new string[]
						{
							"SELECT folio,numcheque,fecha,cancelado,facturado, \r\n                    folionotadeconsumo,impresiones,descuento,total,efectivo,\r\n                    tarjeta,vales,otros,notadeconsumo,propinafoliomovtocaja,propina,seriefolio,mesa from cheques \r\n                    where idturno in (\r\n                    SELECT idturno FROM turnos \r\n                    WHERE turnos.apertura BETWEEN '",
							text,
							"' AND '",
							text2,
							"' AND \r\n                    cierre is not null and idempresa='",
							Tools.id_Empresa,
							"')\r\n                    and idempresa='",
							Tools.id_Empresa,
							"' order by numcheque asc"
						});
						SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
						this.iniciaGridFolio();
						bool hasRows = sqlDataReader.HasRows;
						if (hasRows)
						{
							while (sqlDataReader.Read())
							{
								string text5 = Conversions.ToString(sqlDataReader[0]);
								string text6 = Conversions.ToString(sqlDataReader[1]);
								string text7 = Conversions.ToString(sqlDataReader[2]);
								bool flag3 = Operators.ConditionalCompareObjectEqual(sqlDataReader[3], true, false);
								string text8;
								if (flag3)
								{
									text8 = "Si";
								}
								else
								{
									text8 = "No";
								}
								bool flag4 = Operators.ConditionalCompareObjectEqual(sqlDataReader[4], true, false);
								string text9;
								if (flag4)
								{
									text9 = "Si";
								}
								else
								{
									text9 = "No";
								}
								string text10 = Conversions.ToString(sqlDataReader[5]);
								string text11 = Conversions.ToString(sqlDataReader[6]);
								string text12 = Conversions.ToString(Conversions.ToInteger(sqlDataReader[7]));
								double num2 = Conversions.ToDouble(sqlDataReader[8]);
								double num3 = Conversions.ToDouble(sqlDataReader[9]);
								double num4 = Conversions.ToDouble(sqlDataReader[10]);
								double num5 = Conversions.ToDouble(sqlDataReader[11]);
								double num6 = Conversions.ToDouble(sqlDataReader[12]);
								string text13 = Conversions.ToString(sqlDataReader[13]);
								string text14 = Conversions.ToString(sqlDataReader[14]);
								double num7 = Conversions.ToDouble(sqlDataReader[15]);
								string text15 = Conversions.ToString(sqlDataReader[16]);
								string text16 = Conversions.ToString(sqlDataReader[17]);
								this.dgvNotas.Rows.Add(new object[]
								{
									text5, text15, text6, text16, text7, text9, text8, text12, num2, num3,
									num4, num5, num6, flag5
								});
								num++;
							}
						}
						else
						{
							bool flag6 = !sqlDataReader.HasRows;
							if (flag6)
							{
								Interaction.MsgBox("No hay registros para mostrar!", MsgBoxStyle.OkOnly, null);
							}
						}
					}
					bool flag7 = Operators.CompareString(text3, "Todas", false) != 0;
					if (flag7)
					{
						string text4 = string.Concat(new string[]
						{
							"SELECT folio,numcheque,fecha,cancelado,facturado, \r\n                    folionotadeconsumo,impresiones,descuento,total,efectivo,\r\n                    tarjeta,vales,otros,notadeconsumo,propinafoliomovtocaja,propina,seriefolio,mesa from cheques \r\n                    where idturno in (\r\n                    SELECT idturno FROM turnos \r\n                    WHERE turnos.apertura BETWEEN '",
							text,
							"' AND '",
							text2,
							"' AND \r\n                    cierre is not null and idempresa='",
							Tools.id_Empresa,
							"')\r\n                    and idempresa='",
							Tools.id_Empresa,
							"'  and seriefolio = '",
							text3,
							"'order by numcheque asc"
						});
						SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
						this.iniciaGridFolio();
						bool hasRows2 = sqlDataReader.HasRows;
						if (hasRows2)
						{
							while (sqlDataReader.Read())
							{
								string text5 = Conversions.ToString(sqlDataReader[0]);
								string text6 = Conversions.ToString(sqlDataReader[1]);
								string text7 = Conversions.ToString(sqlDataReader[2]);
								bool flag8 = Operators.ConditionalCompareObjectEqual(sqlDataReader[3], true, false);
								string text8;
								if (flag8)
								{
									text8 = "Si";
								}
								else
								{
									text8 = "No";
								}
								bool flag9 = Operators.ConditionalCompareObjectEqual(sqlDataReader[4], true, false);
								string text9;
								if (flag9)
								{
									text9 = "Si";
								}
								else
								{
									text9 = "No";
								}
								string text10 = Conversions.ToString(sqlDataReader[5]);
								string text11 = Conversions.ToString(sqlDataReader[6]);
								string text12 = Conversions.ToString(Conversions.ToInteger(sqlDataReader[7]));
								double num2 = Conversions.ToDouble(sqlDataReader[8]);
								double num3 = Conversions.ToDouble(sqlDataReader[9]);
								double num4 = Conversions.ToDouble(sqlDataReader[10]);
								double num5 = Conversions.ToDouble(sqlDataReader[11]);
								double num6 = Conversions.ToDouble(sqlDataReader[12]);
								string text13 = Conversions.ToString(sqlDataReader[13]);
								string text14 = Conversions.ToString(sqlDataReader[14]);
								double num7 = Conversions.ToDouble(sqlDataReader[15]);
								string text15 = Conversions.ToString(sqlDataReader[16]);
								string text16 = Conversions.ToString(sqlDataReader[17]);
								this.dgvNotas.Rows.Add(new object[]
								{
									text5, text15, text6, text16, text7, text9, text8, text12, num2, num3,
									num4, num5, num6, flag5
								});
								num++;
							}
						}
						else
						{
							bool flag10 = !sqlDataReader.HasRows;
							if (flag10)
							{
								Interaction.MsgBox("No hay registros para mostrar!", MsgBoxStyle.OkOnly, null);
							}
						}
					}
					int num8 = 0;
					try
					{
						foreach (object obj in ((IEnumerable)this.dgvNotas.Rows))
						{
							DataGridViewRow dataGridViewRow = (DataGridViewRow)obj;
							dataGridViewRow.Cells["Imprimir"].Value = true;
							bool flag11 = Operators.ConditionalCompareObjectEqual(dataGridViewRow.Cells["Imprimir"].Value, true, false);
							if (flag11)
							{
								dataGridViewRow.DefaultCellStyle.BackColor = Color.Red;
								dataGridViewRow.DefaultCellStyle.Font = new Font("Microsoft Sans Serif", 8f, FontStyle.Bold);
								num8++;
								this.txtTotalTickets.Text = Conversions.ToString(num8);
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
					this.dgvNotas.ClearSelection();
					this.ComboBox1.Enabled = false;
				}
				bool flag12 = Operators.CompareString(this.lblTipoArchivo.Text, "ARCHIVO FISCAL", false) == 0;
				if (flag12)
				{
					bool flag13 = Operators.CompareString(text3, "Todas", false) == 0;
					if (flag13)
					{
						string text4 = string.Concat(new string[]
						{
							"SELECT folio,numcheque,fecha,cancelado,facturado, \r\n                    folionotadeconsumo,impresiones,descuento,total,efectivo,\r\n                    tarjeta,vales,otros,notadeconsumo,propinafoliomovtocaja,propina,seriefolio,mesa from chequesf \r\n                    where idturno in (\r\n                    SELECT idturno FROM turnosf \r\n                    WHERE turnosf.apertura BETWEEN '",
							text,
							"' AND '",
							text2,
							"' AND \r\n                    cierre is not null and idempresa='",
							Tools.id_Empresa,
							"')\r\n                    and idempresa='",
							Tools.id_Empresa,
							"' order by numcheque asc"
						});
						SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
						this.iniciaGridFolio();
						bool hasRows3 = sqlDataReader.HasRows;
						if (hasRows3)
						{
							while (sqlDataReader.Read())
							{
								string text5 = Conversions.ToString(sqlDataReader[0]);
								string text6 = Conversions.ToString(sqlDataReader[1]);
								string text7 = Conversions.ToString(sqlDataReader[2]);
								bool flag14 = Operators.ConditionalCompareObjectEqual(sqlDataReader[3], true, false);
								string text8;
								if (flag14)
								{
									text8 = "Si";
								}
								else
								{
									text8 = "No";
								}
								bool flag15 = Operators.ConditionalCompareObjectEqual(sqlDataReader[4], true, false);
								string text9;
								if (flag15)
								{
									text9 = "Si";
								}
								else
								{
									text9 = "No";
								}
								string text10 = Conversions.ToString(sqlDataReader[5]);
								string text11 = Conversions.ToString(sqlDataReader[6]);
								string text12 = Conversions.ToString(Conversions.ToInteger(sqlDataReader[7]));
								double num2 = Conversions.ToDouble(sqlDataReader[8]);
								double num3 = Conversions.ToDouble(sqlDataReader[9]);
								double num4 = Conversions.ToDouble(sqlDataReader[10]);
								double num5 = Conversions.ToDouble(sqlDataReader[11]);
								double num6 = Conversions.ToDouble(sqlDataReader[12]);
								string text13 = Conversions.ToString(sqlDataReader[13]);
								string text14 = Conversions.ToString(sqlDataReader[14]);
								double num7 = Conversions.ToDouble(sqlDataReader[15]);
								string text15 = Conversions.ToString(sqlDataReader[16]);
								string text16 = Conversions.ToString(sqlDataReader[17]);
								this.dgvNotas.Rows.Add(new object[]
								{
									text5, text15, text6, text16, text7, text9, text8, text12, num2, num3,
									num4, num5, num6, flag5
								});
								num++;
							}
						}
						else
						{
							bool flag16 = !sqlDataReader.HasRows;
							if (flag16)
							{
								Interaction.MsgBox("No hay registros para mostrar!", MsgBoxStyle.OkOnly, null);
							}
						}
					}
					bool flag17 = Operators.CompareString(text3, "Todas", false) != 0;
					if (flag17)
					{
						string text4 = string.Concat(new string[]
						{
							"SELECT folio,numcheque,fecha,cancelado,facturado, \r\n                    folionotadeconsumo,impresiones,descuento,total,efectivo,\r\n                    tarjeta,vales,otros,notadeconsumo,propinafoliomovtocaja,propina,seriefolio,mesa from chequesf \r\n                    where idturno in (\r\n                    SELECT idturno FROM turnosf \r\n                    WHERE turnosf.apertura BETWEEN '",
							text,
							"' AND '",
							text2,
							"' AND \r\n                    cierre is not null and idempresa='",
							Tools.id_Empresa,
							"')\r\n                    and idempresa='",
							Tools.id_Empresa,
							"'  and seriefolio = '",
							text3,
							"'order by numcheque asc"
						});
						SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
						this.iniciaGridFolio();
						bool hasRows4 = sqlDataReader.HasRows;
						if (hasRows4)
						{
							while (sqlDataReader.Read())
							{
								string text5 = Conversions.ToString(sqlDataReader[0]);
								string text6 = Conversions.ToString(sqlDataReader[1]);
								string text7 = Conversions.ToString(sqlDataReader[2]);
								bool flag18 = Operators.ConditionalCompareObjectEqual(sqlDataReader[3], true, false);
								string text8;
								if (flag18)
								{
									text8 = "Si";
								}
								else
								{
									text8 = "No";
								}
								bool flag19 = Operators.ConditionalCompareObjectEqual(sqlDataReader[4], true, false);
								string text9;
								if (flag19)
								{
									text9 = "Si";
								}
								else
								{
									text9 = "No";
								}
								string text10 = Conversions.ToString(sqlDataReader[5]);
								string text11 = Conversions.ToString(sqlDataReader[6]);
								string text12 = Conversions.ToString(Conversions.ToInteger(sqlDataReader[7]));
								double num2 = Conversions.ToDouble(sqlDataReader[8]);
								double num3 = Conversions.ToDouble(sqlDataReader[9]);
								double num4 = Conversions.ToDouble(sqlDataReader[10]);
								double num5 = Conversions.ToDouble(sqlDataReader[11]);
								double num6 = Conversions.ToDouble(sqlDataReader[12]);
								string text13 = Conversions.ToString(sqlDataReader[13]);
								string text14 = Conversions.ToString(sqlDataReader[14]);
								double num7 = Conversions.ToDouble(sqlDataReader[15]);
								string text15 = Conversions.ToString(sqlDataReader[16]);
								string text16 = Conversions.ToString(sqlDataReader[17]);
								this.dgvNotas.Rows.Add(new object[]
								{
									text5, text15, text6, text16, text7, text9, text8, text12, num2, num3,
									num4, num5, num6, flag5
								});
								num++;
							}
						}
						else
						{
							bool flag20 = !sqlDataReader.HasRows;
							if (flag20)
							{
								Interaction.MsgBox("No hay registros para mostrar!", MsgBoxStyle.OkOnly, null);
							}
						}
					}
					int num9 = 0;
					try
					{
						foreach (object obj2 in ((IEnumerable)this.dgvNotas.Rows))
						{
							DataGridViewRow dataGridViewRow2 = (DataGridViewRow)obj2;
							dataGridViewRow2.Cells["Imprimir"].Value = true;
							bool flag21 = Operators.ConditionalCompareObjectEqual(dataGridViewRow2.Cells["Imprimir"].Value, true, false);
							if (flag21)
							{
								dataGridViewRow2.DefaultCellStyle.BackColor = Color.Red;
								dataGridViewRow2.DefaultCellStyle.Font = new Font("Microsoft Sans Serif", 8f, FontStyle.Bold);
								num9++;
								this.txtTotalTickets.Text = Conversions.ToString(num9);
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
					this.dgvNotas.ClearSelection();
					this.ComboBox1.Enabled = false;
				}
			}
		}

		// Token: 0x06000C2F RID: 3119 RVA: 0x0010EB38 File Offset: 0x0010CF38
		private void PictureBox1_Click(object sender, EventArgs e)
		{
			MyProject.Forms.main.btnEliminarProductos.BackColor = SystemColors.ActiveCaption;
			MyProject.Forms.main.btnEliminacionMasiva.BackColor = SystemColors.ActiveCaption;
			MyProject.Forms.main.BtnModificar1Ticket.BackColor = SystemColors.ActiveCaption;
			MyProject.Forms.main.BtnModificarTurnos.BackColor = SystemColors.ActiveCaption;
			MyProject.Forms.main.BtnReportes.BackColor = SystemColors.ActiveCaption;
			MyProject.Forms.main.btnPanico.BackColor = SystemColors.ActiveCaption;
			MyProject.Forms.main.BtnBitacora.BackColor = SystemColors.ActiveCaption;
			MyProject.Forms.main.btnConfiguracion.BackColor = SystemColors.ActiveCaption;
			MyProject.Forms.main.BtnRespaldar.BackColor = SystemColors.ActiveCaption;
			MyProject.Forms.main.btnReImprimirTickets.BackColor = SystemColors.ActiveCaption;
			base.Hide();
		}

		// Token: 0x06000C30 RID: 3120 RVA: 0x000020A9 File Offset: 0x000004A9
		private void CheckBox1_CheckedChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x06000C31 RID: 3121 RVA: 0x000020A9 File Offset: 0x000004A9
		private void groupPeriodo_Enter(object sender, EventArgs e)
		{
		}

		// Token: 0x06000C32 RID: 3122 RVA: 0x0010EC54 File Offset: 0x0010D054
		public void PrintingOutTicketVenta()
		{
			PrintDialog printDialog = new PrintDialog();
			SqlQuery sqlQuery = new SqlQuery();
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			try
			{
				foreach (object obj in ((IEnumerable)this.dgvNotas.Rows))
				{
					DataGridViewRow dataGridViewRow = (DataGridViewRow)obj;
					bool flag = Operators.ConditionalCompareObjectEqual(dataGridViewRow.Cells["Imprimir"].Value, true, false);
					if (flag)
					{
						string text = Conversions.ToString(dataGridViewRow.Cells["id_nota"].Value);
						string text2 = "Select a , b , c, d, e, f , g , h, i, j ,\r\n                    k , l , m , n , o , p from BB WITH (NOLOCK)";
						SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text2);
						bool flag2 = sqlDataReader.Read();
						if (flag2)
						{
							string text3 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
							string text4 = Tools.Desencriptar(sqlDataReader[1].ToString().Trim());
							string text5 = Tools.Desencriptar(sqlDataReader[2].ToString().Trim());
							string text6 = Tools.Desencriptar(sqlDataReader[3].ToString().Trim());
							string text7 = Tools.Desencriptar(sqlDataReader[4].ToString().Trim());
							string text8 = Tools.Desencriptar(sqlDataReader[5].ToString().Trim());
							string text9 = Tools.Desencriptar(sqlDataReader[6].ToString().Trim());
							string text10 = Tools.Desencriptar(sqlDataReader[7].ToString().Trim());
							string text11 = Tools.Desencriptar(sqlDataReader[8].ToString().Trim());
							string text12 = Tools.Desencriptar(sqlDataReader[9].ToString().Trim());
							string text13 = Tools.Desencriptar(sqlDataReader[10].ToString().Trim());
							string text14 = Tools.Desencriptar(sqlDataReader[11].ToString().Trim());
							string text15 = Tools.Desencriptar(sqlDataReader[12].ToString().Trim());
							string text16 = this.eCentro + this.sess_PRINT_BOLD_ON;
							bool flag3 = Operators.CompareString(text3, "", false) == 0;
							if (!flag3)
							{
								text16 = text16 + text3.ToString() + "\r\n";
							}
							text16 += this.sess_PRINT_BOLD_OFF;
							bool flag4 = Operators.CompareString(text4, "", false) == 0;
							if (!flag4)
							{
								text16 = text16 + text4.ToString() + "\r\n";
							}
							bool flag5 = Operators.CompareString(text10, "", false) == 0;
							if (!flag5)
							{
								text16 = text16 + "RFC:" + text10.ToString() + "\r\n";
							}
							bool flag6 = Operators.CompareString(text5, "", false) == 0;
							if (!flag6)
							{
								text16 = text16 + text5.ToString() + "\r\n";
							}
							bool flag7 = Operators.CompareString(text7, "", false) == 0;
							if (!flag7)
							{
								text16 = text16 + text7.ToString() + " , ";
							}
							bool flag8 = Operators.CompareString(text8, "", false) == 0;
							if (!flag8)
							{
								text16 = text16 + text8.ToString() + " , ";
							}
							bool flag9 = Operators.CompareString(text9, "", false) == 0;
							if (flag9)
							{
								text16 += "\r\n";
							}
							else
							{
								text16 = text16 + text9.ToString() + "\r\n";
							}
							bool flag10 = Operators.CompareString(text6, "", false) == 0;
							if (!flag10)
							{
								text16 = text16 + "CP: " + text6.ToString() + "\r\n";
							}
							bool flag11 = Operators.CompareString(text12, "", false) == 0;
							if (!flag11)
							{
								text16 += this.sess_PRINT_BOLD_ON;
								text16 += "LUGAR DE EXPEDICION\r\n";
								text16 += this.sess_PRINT_BOLD_OFF;
							}
							bool flag12 = Operators.CompareString(text12, "", false) == 0;
							if (!flag12)
							{
								text16 = text16 + text12.ToString() + "\r\n";
							}
							bool flag13 = Operators.CompareString(text14, "", false) == 0;
							if (!flag13)
							{
								text16 = text16 + text14.ToString() + " , ";
							}
							bool flag14 = Operators.CompareString(text13, "", false) == 0;
							if (flag14)
							{
								text16 += "\r\n";
							}
							else
							{
								text16 = text16 + text13.ToString() + "\r\n";
							}
							bool flag15 = Operators.CompareString(text15, "", false) == 0;
							if (!flag15)
							{
								text16 = text16 + "CP: " + text15.ToString() + "\r\n";
							}
							bool flag16 = Operators.CompareString(text11, "", false) == 0;
							if (!flag16)
							{
								text16 = text16 + "TELEFONO:" + text11.ToString() + "\r\n";
							}
							text16 += "\u001b@";
							text16 += "================================================\r\n";
							text2 = "select mesa , idmesero , nopersonas , orden , numcheque , fecha , cierre , seriefolio  from  Cheques WITH (NOLOCK)  where folio ='" + text + "'";
							sqlDataReader = (SqlDataReader)sqlQuery.execReader(text2);
							bool flag17 = sqlDataReader.Read();
							if (flag17)
							{
								string text17 = Conversions.ToString(sqlDataReader[0]);
								string text18 = Conversions.ToString(sqlDataReader[1]);
								string text19 = Conversions.ToString(sqlDataReader[2]);
								string text20 = Conversions.ToString(sqlDataReader[3]);
								string text21 = Conversions.ToString(sqlDataReader[4]);
								string text22 = Conversions.ToString(sqlDataReader[5]);
								string text23 = Conversions.ToString(sqlDataReader[6]);
								string text24 = Conversions.ToString(sqlDataReader[7]);
								text16 = text16 + "MESA:" + text17.ToString() + "\r\n";
								text16 = text16 + "MESERO:" + text18.ToString() + "\r\n";
								text16 = string.Concat(new string[]
								{
									text16,
									"PERSONAS:",
									text19.ToString(),
									"    ORDEN:",
									text20.ToString(),
									"\r\n"
								});
								text16 = text16 + ("FOLIO:" + text24.ToString()) + text21.ToString() + "\r\n";
								text16 = text16 + "APERTURA:" + text22.ToString() + "\r\n";
								text16 = text16 + "CIERRE  :" + text23.ToString() + "\r\n";
								text16 += "================================================\r\n";
								text16 += "CANT. DESCRIPCION                     IMPORTE\r\n";
							}
							text2 = "SELECT ag from h";
							sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text2);
							bool flag18 = sqlDataReader.Read();
							if (flag18)
							{
								int num = Conversions.ToInteger(Tools.Desencriptar(sqlDataReader[0].ToString().Trim()));
								bool flag19 = (double)num == Conversions.ToDouble("0");
								if (flag19)
								{
									text2 = "SELECT ah from H WITH (NOLOCK)";
									sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text2);
									bool flag20 = sqlDataReader.Read();
									if (flag20)
									{
										int num2 = Conversions.ToInteger(Tools.Desencriptar(sqlDataReader[0].ToString().Trim()));
										bool flag21 = (double)num2 == Conversions.ToDouble("1");
										if (flag21)
										{
											text2 = "select cantidad , SUBSTRING(b.descripcion, 1, 30), a.precio ,a.modificador  from cheqdet A WITH (NOLOCK)\r\n                                    inner join productos B WITH (NOLOCK) on b.idproducto = a.idproducto \r\n                                    inner join productosdetalle C WITH (NOLOCK) on c.idproducto = a.idproducto\r\n\t\t\t\t\t\t\t\t\tInner Join grupos D WITH (NOLOCK) on d.idgrupo = b.idgrupo\r\n                                    where foliodet='" + text + "' order by a.movimiento asc";
											sqlDataReader = (SqlDataReader)sqlQuery.execReader(text2);
											bool hasRows = sqlDataReader.HasRows;
											if (hasRows)
											{
												while (sqlDataReader.Read())
												{
													string text25 = Conversions.ToString(sqlDataReader[3]);
													int num3 = Conversions.ToInteger(sqlDataReader[0]);
													bool flag22 = (double)num3 < Conversions.ToDouble("10");
													if (flag22)
													{
														bool flag23 = Conversions.ToBoolean(text25);
														if (flag23)
														{
															string text26 = Conversions.ToString(sqlDataReader[1]);
															string text27 = text26;
															text27 = Strings.Replace(text27, "\u001e", " ", 1, -1, CompareMethod.Binary);
															text27 = text27.PadRight(29, ' ');
															double num4 = Conversions.ToDouble(sqlDataReader[2]);
															string text28 = "$" + ((double)num3 * num4).ToString("N2");
															string text29 = string.Concat(new string[]
															{
																"      >",
																num3.ToString(),
																" ",
																text27,
																text28
															});
															text16 = text16 + text29 + "\r\n";
														}
														else
														{
															string text26 = Conversions.ToString(sqlDataReader[1]);
															string text27 = text26;
															text27 = Strings.Replace(text27, "\u001e", " ", 1, -1, CompareMethod.Binary);
															text27 = text27.PadRight(32, ' ');
															double num4 = Conversions.ToDouble(sqlDataReader[2]);
															string text28 = "$" + ((double)num3 * num4).ToString("N2");
															string text29 = num3.ToString() + "     " + text27 + text28;
															text16 = text16 + text29 + "\r\n";
														}
													}
													bool flag24 = ((double)num3 > Conversions.ToDouble("9")) & ((double)num3 < Conversions.ToDouble("100"));
													if (flag24)
													{
														bool flag25 = Conversions.ToBoolean(text25);
														if (flag25)
														{
															string text26 = Conversions.ToString(sqlDataReader[1]);
															string text27 = text26;
															text27 = Strings.Replace(text27, "\u001e", " ", 1, -1, CompareMethod.Binary);
															text27 = text27.PadRight(28, ' ');
															double num4 = Conversions.ToDouble(sqlDataReader[2]);
															string text28 = "$" + ((double)num3 * num4).ToString("N2");
															string text29 = string.Concat(new string[]
															{
																"      >",
																num3.ToString(),
																" ",
																text27,
																text28
															});
															text16 = text16 + text29 + "\r\n";
														}
														else
														{
															string text26 = Conversions.ToString(sqlDataReader[1]);
															string text27 = text26;
															text27 = Strings.Replace(text27, "\u001e", " ", 1, -1, CompareMethod.Binary);
															text27 = text27.PadRight(32, ' ');
															double num4 = Conversions.ToDouble(sqlDataReader[2]);
															string text28 = "$" + Conversions.ToDouble(((double)num3 * num4).ToString()).ToString("N2");
															string text29 = num3.ToString() + "    " + text27 + text28;
															text16 = text16 + text29 + "\r\n";
														}
													}
													bool flag26 = ((double)num3 > Conversions.ToDouble("99")) & ((double)num3 < Conversions.ToDouble("1000"));
													if (flag26)
													{
														bool flag27 = Conversions.ToBoolean(text25);
														if (flag27)
														{
															string text26 = Conversions.ToString(sqlDataReader[1]);
															string text27 = text26;
															text27 = Strings.Replace(text27, "\u001e", " ", 1, -1, CompareMethod.Binary);
															text27 = text27.PadRight(27, ' ');
															double num4 = Conversions.ToDouble(sqlDataReader[2]);
															string text28 = "$" + ((double)num3 * num4).ToString("N2");
															string text29 = string.Concat(new string[]
															{
																"      >",
																num3.ToString(),
																" ",
																text27,
																text28
															});
															text16 = text16 + text29 + "\r\n";
														}
														else
														{
															string text26 = Conversions.ToString(sqlDataReader[1]);
															string text27 = text26;
															text27 = Strings.Replace(text27, "\u001e", " ", 1, -1, CompareMethod.Binary);
															text27 = text27.PadRight(32, ' ');
															double num4 = Conversions.ToDouble(sqlDataReader[2]);
															string text28 = "$" + Conversions.ToDouble(((double)num3 * num4).ToString()).ToString("N2");
															string text29 = num3.ToString() + "   " + text27 + text28;
															text16 = text16 + text29 + "\r\n";
														}
													}
												}
											}
										}
										bool flag28 = (double)num2 == Conversions.ToDouble("0");
										if (flag28)
										{
											text2 = "select cantidad , SUBSTRING(b.descripcion, 1, 30), a.precio ,a.modificador  from cheqdet A  WITH (NOLOCK)\r\n                                    inner join productos B WITH (NOLOCK) on b.idproducto = a.idproducto \r\n                                    inner join productosdetalle C WITH (NOLOCK) on c.idproducto = a.idproducto\r\n\t\t\t\t\t\t\t\t\tInner Join grupos D WITH (NOLOCK) on d.idgrupo = b.idgrupo\r\n                                    where foliodet='" + text + "' and a.modificador=0 order by a.movimiento asc";
											sqlDataReader = (SqlDataReader)sqlQuery.execReader(text2);
											bool hasRows2 = sqlDataReader.HasRows;
											if (hasRows2)
											{
												while (sqlDataReader.Read())
												{
													string text25 = Conversions.ToString(sqlDataReader[3]);
													int num3 = Conversions.ToInteger(sqlDataReader[0]);
													bool flag29 = (double)num3 < Conversions.ToDouble("10");
													if (flag29)
													{
														string text26 = Conversions.ToString(sqlDataReader[1]);
														string text27 = text26;
														text27 = Strings.Replace(text27, "\u001e", " ", 1, -1, CompareMethod.Binary);
														text27 = text27.PadRight(32, ' ');
														double num4 = Conversions.ToDouble(sqlDataReader[2]);
														string text28 = "$" + ((double)num3 * num4).ToString("N2");
														string text29 = num3.ToString() + "     " + text27 + text28;
														text16 = text16 + text29 + "\r\n";
													}
													bool flag30 = ((double)num3 > Conversions.ToDouble("9")) & ((double)num3 < Conversions.ToDouble("100"));
													if (flag30)
													{
														string text26 = Conversions.ToString(sqlDataReader[1]);
														string text27 = text26;
														text27 = Strings.Replace(text27, "\u001e", " ", 1, -1, CompareMethod.Binary);
														text27 = text27.PadRight(32, ' ');
														double num4 = Conversions.ToDouble(sqlDataReader[2]);
														string text28 = "$" + Conversions.ToDouble(((double)num3 * num4).ToString()).ToString("N2");
														string text29 = num3.ToString() + "    " + text27 + text28;
														text16 = text16 + text29 + "\r\n";
													}
													bool flag31 = ((double)num3 > Conversions.ToDouble("99")) & ((double)num3 < Conversions.ToDouble("1000"));
													if (flag31)
													{
														string text26 = Conversions.ToString(sqlDataReader[1]);
														string text27 = text26;
														text27 = Strings.Replace(text27, "\u001e", " ", 1, -1, CompareMethod.Binary);
														text27 = text27.PadRight(32, ' ');
														double num4 = Conversions.ToDouble(sqlDataReader[2]);
														string text28 = "$" + Conversions.ToDouble(((double)num3 * num4).ToString()).ToString("N2");
														string text29 = num3.ToString() + "   " + text27 + text28;
														text16 = text16 + text29 + "\r\n";
													}
												}
											}
										}
									}
								}
								bool flag32 = (double)num == Conversions.ToDouble("1");
								if (flag32)
								{
									text2 = "SELECT ah from H WITH (NOLOCK)";
									sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text2);
									bool flag33 = sqlDataReader.Read();
									if (flag33)
									{
										int num2 = Conversions.ToInteger(Tools.Desencriptar(sqlDataReader[0].ToString().Trim()));
										bool flag34 = (double)num2 == Conversions.ToDouble("1");
										if (flag34)
										{
											text2 = "select sum(cantidad) as Cantidad , b.descripcion , a.precio ,a.modificador  from cheqdet A WITH (NOLOCK)\r\n\t\t\t\t\t\t\t\t\tinner join  Productos B WITH (NOLOCK) on b.idproducto = a.idproducto \r\n\t\t\t\t\t\t\t\t\tInner join productosdetalle C WITH (NOLOCK) on c.idproducto = a.idproducto where foliodet='" + text + "' group by a.movimiento,cantidad,b.descripcion,a.precio,a.modificador order by a.movimiento asc";
											sqlDataReader = (SqlDataReader)sqlQuery.execReader(text2);
											bool hasRows3 = sqlDataReader.HasRows;
											if (hasRows3)
											{
												while (sqlDataReader.Read())
												{
													string text25 = Conversions.ToString(sqlDataReader[3]);
													int num3 = Conversions.ToInteger(sqlDataReader[0]);
													bool flag35 = (double)num3 < Conversions.ToDouble("10");
													if (flag35)
													{
														bool flag36 = Conversions.ToBoolean(text25);
														if (flag36)
														{
															string text26 = Conversions.ToString(sqlDataReader[1]);
															string text27 = text26;
															text27 = Strings.Replace(text27, "\u001e", " ", 1, -1, CompareMethod.Binary);
															text27 = text27.PadRight(29, ' ');
															double num4 = Conversions.ToDouble(sqlDataReader[2]);
															string text28 = "$" + ((double)num3 * num4).ToString("N2");
															string text29 = string.Concat(new string[]
															{
																"      >",
																num3.ToString(),
																" ",
																text27,
																text28
															});
															text16 = text16 + text29 + "\r\n";
														}
														else
														{
															string text26 = Conversions.ToString(sqlDataReader[1]);
															string text27 = text26;
															text27 = Strings.Replace(text27, "\u001e", " ", 1, -1, CompareMethod.Binary);
															text27 = text27.PadRight(32, ' ');
															double num4 = Conversions.ToDouble(sqlDataReader[2]);
															string text28 = "$" + ((double)num3 * num4).ToString("N2");
															string text29 = num3.ToString() + "     " + text27 + text28;
															text16 = text16 + text29 + "\r\n";
														}
													}
													bool flag37 = ((double)num3 > Conversions.ToDouble("9")) & ((double)num3 < Conversions.ToDouble("100"));
													if (flag37)
													{
														bool flag38 = Conversions.ToBoolean(text25);
														if (flag38)
														{
															string text26 = Conversions.ToString(sqlDataReader[1]);
															string text27 = text26;
															text27 = Strings.Replace(text27, "\u001e", " ", 1, -1, CompareMethod.Binary);
															text27 = text27.PadRight(28, ' ');
															double num4 = Conversions.ToDouble(sqlDataReader[2]);
															string text28 = "$" + ((double)num3 * num4).ToString("N2");
															string text29 = string.Concat(new string[]
															{
																"      >",
																num3.ToString(),
																" ",
																text27,
																text28
															});
															text16 = text16 + text29 + "\r\n";
														}
														else
														{
															string text26 = Conversions.ToString(sqlDataReader[1]);
															string text27 = text26;
															text27 = Strings.Replace(text27, "\u001e", " ", 1, -1, CompareMethod.Binary);
															text27 = text27.PadRight(32, ' ');
															double num4 = Conversions.ToDouble(sqlDataReader[2]);
															string text28 = "$" + Conversions.ToDouble(((double)num3 * num4).ToString()).ToString("N2");
															string text29 = num3.ToString() + "    " + text27 + text28;
															text16 = text16 + text29 + "\r\n";
														}
													}
													bool flag39 = ((double)num3 > Conversions.ToDouble("99")) & ((double)num3 < Conversions.ToDouble("1000"));
													if (flag39)
													{
														bool flag40 = Conversions.ToBoolean(text25);
														if (flag40)
														{
															string text26 = Conversions.ToString(sqlDataReader[1]);
															string text27 = text26;
															text27 = Strings.Replace(text27, "\u001e", " ", 1, -1, CompareMethod.Binary);
															text27 = text27.PadRight(27, ' ');
															double num4 = Conversions.ToDouble(sqlDataReader[2]);
															string text28 = "$" + ((double)num3 * num4).ToString("N2");
															string text29 = string.Concat(new string[]
															{
																"      >",
																num3.ToString(),
																" ",
																text27,
																text28
															});
															text16 = text16 + text29 + "\r\n";
														}
														else
														{
															string text26 = Conversions.ToString(sqlDataReader[1]);
															string text27 = text26;
															text27 = Strings.Replace(text27, "\u001e", " ", 1, -1, CompareMethod.Binary);
															text27 = text27.PadRight(32, ' ');
															double num4 = Conversions.ToDouble(sqlDataReader[2]);
															string text28 = "$" + Conversions.ToDouble(((double)num3 * num4).ToString()).ToString("N2");
															string text29 = num3.ToString() + "   " + text27 + text28;
															text16 = text16 + text29 + "\r\n";
														}
													}
												}
											}
										}
										bool flag41 = (double)num2 == Conversions.ToDouble("0");
										if (flag41)
										{
											text2 = "select sum(cantidad) as Cantidad , b.descripcion , a.precio ,a.modificador  from cheqdet A WITH (NOLOCK)\r\n\t\t\t\t\t\t\t\t\tinner join  Productos B WITH (NOLOCK) on b.idproducto = a.idproducto \r\n\t\t\t\t\t\t\t\t\tInner join productosdetalle C WITH (NOLOCK) on c.idproducto = a.idproducto where foliodet='" + text + "' and  modificador='0'  group by a.cantidad,b.descripcion,a.precio,a.modificador order by cantidad desc";
											sqlDataReader = (SqlDataReader)sqlQuery.execReader(text2);
											bool hasRows4 = sqlDataReader.HasRows;
											if (hasRows4)
											{
												while (sqlDataReader.Read())
												{
													string text25 = Conversions.ToString(sqlDataReader[3]);
													int num3 = Conversions.ToInteger(sqlDataReader[0]);
													bool flag42 = (double)num3 < Conversions.ToDouble("10");
													if (flag42)
													{
														string text26 = Conversions.ToString(sqlDataReader[1]);
														string text27 = text26;
														text27 = Strings.Replace(text27, "\u001e", " ", 1, -1, CompareMethod.Binary);
														text27 = text27.PadRight(32, ' ');
														double num4 = Conversions.ToDouble(sqlDataReader[2]);
														string text28 = "$" + ((double)num3 * num4).ToString("N2");
														string text29 = num3.ToString() + "     " + text27 + text28;
														text16 = text16 + text29 + "\r\n";
													}
													bool flag43 = ((double)num3 > Conversions.ToDouble("9")) & ((double)num3 < Conversions.ToDouble("100"));
													if (flag43)
													{
														string text26 = Conversions.ToString(sqlDataReader[1]);
														string text27 = text26;
														text27 = Strings.Replace(text27, "\u001e", " ", 1, -1, CompareMethod.Binary);
														text27 = text27.PadRight(32, ' ');
														double num4 = Conversions.ToDouble(sqlDataReader[2]);
														string text28 = "$" + Conversions.ToDouble(((double)num3 * num4).ToString()).ToString("N2");
														string text29 = num3.ToString() + "    " + text27 + text28;
														text16 = text16 + text29 + "\r\n";
													}
													bool flag44 = ((double)num3 > Conversions.ToDouble("99")) & ((double)num3 < Conversions.ToDouble("1000"));
													if (flag44)
													{
														string text26 = Conversions.ToString(sqlDataReader[1]);
														string text27 = text26;
														text27 = Strings.Replace(text27, "\u001e", " ", 1, -1, CompareMethod.Binary);
														text27 = text27.PadRight(32, ' ');
														double num4 = Conversions.ToDouble(sqlDataReader[2]);
														string text28 = "$" + Conversions.ToDouble(((double)num3 * num4).ToString()).ToString("N2");
														string text29 = num3.ToString() + "   " + text27 + text28;
														text16 = text16 + text29 + "\r\n";
													}
												}
											}
										}
									}
								}
							}
							text2 = "Select ISNULL(Total,0) from cheques WITH (NOLOCK) where folio='" + text.ToString() + "'";
							sqlDataReader = (SqlDataReader)sqlQuery.execReader(text2);
							bool flag45 = sqlDataReader.Read();
							if (flag45)
							{
								double num5 = Conversions.ToDouble(sqlDataReader[0].ToString());
								string text30 = num5.ToString("N2");
								string text31 = num5.ToString("N2");
								text16 += "                         =======================\r\n";
								text16 += this.DobleAlto;
								text16 = text16 + "                         TOTAL :    $" + num5.ToString("N2").PadRight(35, '\0') + "\r\n";
								text16 += this.DobleAlto_OFF;
								text16 += "                         =======================\r\n";
								text16 += this.DobleAlto_OFF;
								bool flag46 = Operators.CompareString(text31, "0.00", false) == 0;
								if (flag46)
								{
									text16 += "\r\n";
									text16 += this.eCentro;
									text16 += "SON:CERO PESOS CON 00/100 EN M.N.\r\n";
									text16 += "\u001b@";
									text16 += "\r\n";
								}
								bool flag47 = Operators.CompareString(text31, "0.00", false) != 0;
								if (flag47)
								{
									text16 += "\r\n";
									text16 += this.eCentro;
									text16 = text16 + "SON:" + aletras.Letras(text31.ToString()) + "\r\n";
									text16 += "\u001b@";
									text16 += "\r\n";
								}
							}
							text2 = "select ISNULL(subtotal,0), \r\n       ISNULL(totalimpuesto1,0)  from cheques  WITH (NOLOCK) where folio='" + text.ToString() + "'";
							sqlDataReader = (SqlDataReader)sqlQuery.execReader(text2);
							bool flag48 = sqlDataReader.Read();
							if (flag48)
							{
								double num6 = Conversions.ToDouble(sqlDataReader[0]);
								double num7 = Conversions.ToDouble(sqlDataReader[1]);
								text16 += this.eCentro;
								text16 = string.Concat(new string[]
								{
									text16,
									"SUBTOTAL: $",
									num6.ToString("N2"),
									"  IVA: $",
									num7.ToString("N2"),
									"\r\n"
								});
								text16 += "\u001b@";
								text16 += "\r\n";
							}
							text2 = "select autofactura_enabled from configuracion_ws WITH (NOLOCK)";
							sqlDataReader = (SqlDataReader)sqlQuery.execReader(text2);
							bool flag49 = sqlDataReader.Read();
							if (flag49)
							{
								string text32 = sqlDataReader[0].ToString();
								bool flag50 = Conversions.ToBoolean(sqlDataReader[0].ToString());
								if (flag50)
								{
									text2 = "select configuracion_vigencia , configuracion_url_personalizada   from configuracion_ws WITH (NOLOCK)";
									sqlDataReader = (SqlDataReader)sqlQuery.execReader(text2);
									bool flag51 = sqlDataReader.Read();
									if (flag51)
									{
										string text33 = sqlDataReader[0].ToString();
										string text34 = sqlDataReader[1].ToString();
										text2 = "select numcheque , codigo_unico_af from cheques WITH (NOLOCK) where folio = '" + text.ToString() + "'";
										sqlDataReader = (SqlDataReader)sqlQuery.execReader(text2);
										bool flag52 = sqlDataReader.Read();
										if (flag52)
										{
											string text35 = Conversions.ToString(sqlDataReader[0]);
											string text36 = Conversions.ToString(sqlDataReader[1]);
											text16 += "================================================\r\n";
											text16 += this.eCentro;
											text16 += "DATOS PARA GENERAR FACTURA\r\n";
											text16 += "\u001b@";
											text16 = text16 + "CODIGO:" + text36.ToString() + "\r\n";
											text16 = text16 + "FOLIO:" + text35.ToString() + "\r\n";
											text16 = text16 + "PAGINA:" + text34.ToString() + "\r\n";
											text16 = text16 + "DIAS DE VIGENCIA:" + text33.ToString() + "\r\n";
											text16 += "================================================\r\n";
											text16 += "\r\n";
										}
									}
								}
							}
							text2 = "select n , o , p  from bb WITH (NOLOCK)";
							sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text2);
							bool flag53 = sqlDataReader.Read();
							if (flag53)
							{
								string text37 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
								string text38 = Tools.Desencriptar(sqlDataReader[1].ToString().Trim());
								string text39 = Tools.Desencriptar(sqlDataReader[2].ToString().Trim());
								text16 += this.eCentro;
								bool flag54 = Operators.CompareString(text37, "", false) == 0;
								if (!flag54)
								{
									text16 = text16 + text37.ToString() + "\r\n";
								}
								bool flag55 = Operators.CompareString(text38, "", false) == 0;
								if (!flag55)
								{
									text16 = text16 + text38.ToString() + "\r\n";
								}
								text16 += "\r\n";
								text16 = text16 + text39.ToString() + "\r\n";
								text16 += "\u001b@";
							}
							text16 += "\r\n";
							text16 += "\r\n";
							text2 = "SELECT ae FROM H WITH (NOLOCK)";
							sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text2);
							bool flag56 = sqlDataReader.Read();
							if (flag56)
							{
								string text40 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
								bool flag57 = Operators.CompareString(text40, "1", false) == 0;
								if (flag57)
								{
									text2 = "select af from H WITH (NOLOCK)";
									sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text2);
									bool flag58 = sqlDataReader.Read();
									if (flag58)
									{
										string text41 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
										this.lblimpresora.Text = text41;
										try
										{
											string text42 = text41;
											printDialog.PrinterSettings.PrinterName = text42.ToString();
											try
											{
												RawPrinterHelper.SendStringToPrinter(printDialog.PrinterSettings.PrinterName, text16 + this.CortePapel);
											}
											catch (Exception ex)
											{
												Interaction.MsgBox("Error de impresion", MsgBoxStyle.OkOnly, null);
											}
										}
										catch (Exception ex2)
										{
										}
									}
								}
							}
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
			Interaction.MsgBox("Los Tickets se enviaron a la impresora = " + this.lblimpresora.Text + "!", MsgBoxStyle.OkOnly, null);
			try
			{
				foreach (object obj2 in ((IEnumerable)this.dgvNotas.Rows))
				{
					DataGridViewRow dataGridViewRow2 = (DataGridViewRow)obj2;
					dataGridViewRow2.Cells["Imprimir"].Value = false;
					bool flag59 = Operators.ConditionalCompareObjectEqual(dataGridViewRow2.Cells["Imprimir"].Value, false, false);
					if (flag59)
					{
						dataGridViewRow2.DefaultCellStyle.BackColor = Color.White;
						dataGridViewRow2.DefaultCellStyle.Font = new Font("Microsoft Sans Serif", 7.85f, FontStyle.Regular);
						this.txtTotalTickets.Text = "0";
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
		}

		// Token: 0x06000C33 RID: 3123 RVA: 0x00110A60 File Offset: 0x0010EE60
		private void Button1_Click(object sender, EventArgs e)
		{
			bool flag = this.dgvNotas.Rows.Count == 0;
			if (flag)
			{
				Interaction.MsgBox("No hay Tickets para imprimir,intenta nuevamenete!", MsgBoxStyle.OkOnly, null);
			}
			else
			{
				object obj = "SE IMPRIMIRAN LOS FOLIOS SELECCIONADOS # " + this.txtTotalTickets.Text + ", Deseas continuar?";
				object obj2 = 276;
				object obj3 = "ATENCIÓN!!!";
				object obj4 = Interaction.MsgBox(RuntimeHelpers.GetObjectValue(obj), (MsgBoxStyle)Conversions.ToInteger(obj2), RuntimeHelpers.GetObjectValue(obj3));
				bool flag2 = Operators.ConditionalCompareObjectEqual(obj4, MsgBoxResult.Yes, false);
				if (flag2)
				{
					this.PrintingOutTicketVenta();
				}
			}
		}

		// Token: 0x06000C34 RID: 3124 RVA: 0x000020A9 File Offset: 0x000004A9
		private void dgvNotas_CellClick(object sender, DataGridViewCellEventArgs e)
		{
		}

		// Token: 0x06000C35 RID: 3125 RVA: 0x00110B00 File Offset: 0x0010EF00
		private void dgvNotas_CellContentClick(object sender, DataGridViewCellEventArgs e)
		{
			int rowIndex = e.RowIndex;
			bool flag = e.RowIndex >= 0 && e.ColumnIndex == 13;
			if (flag)
			{
				bool flag2 = Operators.ConditionalCompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["Imprimir"].Value, true, false);
				if (flag2)
				{
					this.dgvNotas.Rows[rowIndex].Cells["Imprimir"].Value = false;
					this.dgvNotas.Rows[rowIndex].DefaultCellStyle.Font = new Font("Microsoft Sans Serif", 7.85f, FontStyle.Regular);
					this.dgvNotas.Rows[rowIndex].DefaultCellStyle.BackColor = Color.White;
					this.txtTotalTickets.Text = Conversions.ToString(Conversions.ToDouble(this.txtTotalTickets.Text) - 1.0);
				}
				else
				{
					this.dgvNotas.Rows[rowIndex].Cells["Imprimir"].Value = true;
					this.dgvNotas.Rows[rowIndex].DefaultCellStyle.BackColor = Color.Red;
					this.dgvNotas.Rows[rowIndex].DefaultCellStyle.Font = new Font("Microsoft Sans Serif", 8f, FontStyle.Bold);
					this.txtTotalTickets.Text = Conversions.ToString(Conversions.ToDouble(this.txtTotalTickets.Text) + 1.0);
				}
			}
			this.dgvNotas.ClearSelection();
		}

		// Token: 0x06000C36 RID: 3126 RVA: 0x00110CC8 File Offset: 0x0010F0C8
		private void CheckBox3_Todos_CheckedChanged(object sender, EventArgs e)
		{
			int num = 0;
			bool @checked = this.CheckBox3_Todos.Checked;
			checked
			{
				if (@checked)
				{
					try
					{
						foreach (object obj in ((IEnumerable)this.dgvNotas.Rows))
						{
							DataGridViewRow dataGridViewRow = (DataGridViewRow)obj;
							dataGridViewRow.Cells["Imprimir"].Value = true;
							dataGridViewRow.DefaultCellStyle.BackColor = Color.Red;
							dataGridViewRow.DefaultCellStyle.Font = new Font("Microsoft Sans Serif", 8f, FontStyle.Bold);
							num++;
							this.txtTotalTickets.Text = num.ToString();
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
				bool flag = !this.CheckBox3_Todos.Checked;
				if (flag)
				{
					try
					{
						foreach (object obj2 in ((IEnumerable)this.dgvNotas.Rows))
						{
							DataGridViewRow dataGridViewRow2 = (DataGridViewRow)obj2;
							dataGridViewRow2.Cells["Imprimir"].Value = false;
							dataGridViewRow2.DefaultCellStyle.BackColor = Color.White;
							dataGridViewRow2.DefaultCellStyle.Font = new Font("Microsoft Sans Serif", 7.85f, FontStyle.Regular);
							this.txtTotalTickets.Text = "0";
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
				}
			}
		}

		// Token: 0x06000C37 RID: 3127 RVA: 0x000020A9 File Offset: 0x000004A9
		private void GroupBox_Imprimir_Enter(object sender, EventArgs e)
		{
		}

		// Token: 0x04000598 RID: 1432
		public string sess_ESC;

		// Token: 0x04000599 RID: 1433
		public string sess_EPSON_BOLD_ON;

		// Token: 0x0400059A RID: 1434
		public string sess_EPSON_BOLD_OFF;

		// Token: 0x0400059B RID: 1435
		public string sess_STAR_BOLD_ON;

		// Token: 0x0400059C RID: 1436
		public string sess_STAR_BOLD_OFF;

		// Token: 0x0400059D RID: 1437
		public string CortePapel;

		// Token: 0x0400059E RID: 1438
		public string DobleAlto;

		// Token: 0x0400059F RID: 1439
		public string DobleAlto_OFF;

		// Token: 0x040005A0 RID: 1440
		public string DobleAncho_ON;

		// Token: 0x040005A1 RID: 1441
		public string DobleAncho_OFF;

		// Token: 0x040005A2 RID: 1442
		public string eCentro;

		// Token: 0x040005A3 RID: 1443
		public string eCentro_OFF;

		// Token: 0x040005A4 RID: 1444
		public string eRight;

		// Token: 0x040005A5 RID: 1445
		public const string eLeft = "\u001b@";

		// Token: 0x040005A6 RID: 1446
		public string sess_PRINT_BOLD_ON;

		// Token: 0x040005A7 RID: 1447
		public string sess_PRINT_BOLD_OFF;
	}
}



