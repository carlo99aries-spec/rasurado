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
	// Token: 0x02000016 RID: 22
	[DesignerGenerated]
	public partial class frmEditarTurnos : Form
	{
		// Token: 0x060004AC RID: 1196 RVA: 0x00004411 File Offset: 0x00002811
		public frmEditarTurnos()
		{
			base.Load += this.frmEditarTurnos_Load;
			this.InitializeComponent();
			Theme.Apply(this);
		}

		// Token: 0x170001E3 RID: 483
		// (get) Token: 0x060004AF RID: 1199 RVA: 0x00004431 File Offset: 0x00002831
		// (set) Token: 0x060004B0 RID: 1200 RVA: 0x0003DADC File Offset: 0x0003BEDC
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

		// Token: 0x170001E4 RID: 484
		// (get) Token: 0x060004B1 RID: 1201 RVA: 0x0000443B File Offset: 0x0000283B
		// (set) Token: 0x060004B2 RID: 1202 RVA: 0x0003DB20 File Offset: 0x0003BF20
		private Panel _Panel1;
		internal virtual Panel Panel1
		{
			[CompilerGenerated]
			get
			{
				return this._Panel1;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				PaintEventHandler paintEventHandler = new PaintEventHandler(this.Panel1_Paint);
				Panel panel = this._Panel1;
				if (panel != null)
				{
					panel.Paint -= paintEventHandler;
				}
				this._Panel1 = value;
				panel = this._Panel1;
				if (panel != null)
				{
					panel.Paint += paintEventHandler;
				}
			}
		}

		// Token: 0x170001E5 RID: 485
		// (get) Token: 0x060004B3 RID: 1203 RVA: 0x00004445 File Offset: 0x00002845
		// (set) Token: 0x060004B4 RID: 1204 RVA: 0x0003DB64 File Offset: 0x0003BF64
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

		// Token: 0x170001E6 RID: 486
		// (get) Token: 0x060004B5 RID: 1205 RVA: 0x0000444F File Offset: 0x0000284F
		// (set) Token: 0x060004B6 RID: 1206 RVA: 0x00004459 File Offset: 0x00002859
		private Label _Label18;
		internal virtual Label Label18
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170001E7 RID: 487
		// (get) Token: 0x060004B7 RID: 1207 RVA: 0x00004462 File Offset: 0x00002862
		// (set) Token: 0x060004B8 RID: 1208 RVA: 0x0003DBA8 File Offset: 0x0003BFA8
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

		// Token: 0x170001E8 RID: 488
		// (get) Token: 0x060004B9 RID: 1209 RVA: 0x0000446C File Offset: 0x0000286C
		// (set) Token: 0x060004BA RID: 1210 RVA: 0x00004476 File Offset: 0x00002876
		private Label _Label17;
		internal virtual Label Label17
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170001E9 RID: 489
		// (get) Token: 0x060004BB RID: 1211 RVA: 0x0000447F File Offset: 0x0000287F
		// (set) Token: 0x060004BC RID: 1212 RVA: 0x0003DBEC File Offset: 0x0003BFEC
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

		// Token: 0x170001EA RID: 490
		// (get) Token: 0x060004BD RID: 1213 RVA: 0x00004489 File Offset: 0x00002889
		// (set) Token: 0x060004BE RID: 1214 RVA: 0x00004493 File Offset: 0x00002893
		private DateTimePicker _dateHoraFin;
		internal virtual DateTimePicker dateHoraFin
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170001EB RID: 491
		// (get) Token: 0x060004BF RID: 1215 RVA: 0x0000449C File Offset: 0x0000289C
		// (set) Token: 0x060004C0 RID: 1216 RVA: 0x000044A6 File Offset: 0x000028A6
		private DateTimePicker _dateHoraIni;
		internal virtual DateTimePicker dateHoraIni
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170001EC RID: 492
		// (get) Token: 0x060004C1 RID: 1217 RVA: 0x000044AF File Offset: 0x000028AF
		// (set) Token: 0x060004C2 RID: 1218 RVA: 0x000044B9 File Offset: 0x000028B9
		private ComboBox _cmbxSerie;
		internal virtual ComboBox cmbxSerie
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170001ED RID: 493
		// (get) Token: 0x060004C3 RID: 1219 RVA: 0x000044C2 File Offset: 0x000028C2
		// (set) Token: 0x060004C4 RID: 1220 RVA: 0x000044CC File Offset: 0x000028CC
		private Label _Label7;
		internal virtual Label Label7
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170001EE RID: 494
		// (get) Token: 0x060004C5 RID: 1221 RVA: 0x000044D5 File Offset: 0x000028D5
		// (set) Token: 0x060004C6 RID: 1222 RVA: 0x000044DF File Offset: 0x000028DF
		private DateTimePicker _dateFechaFin;
		internal virtual DateTimePicker dateFechaFin
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170001EF RID: 495
		// (get) Token: 0x060004C7 RID: 1223 RVA: 0x000044E8 File Offset: 0x000028E8
		// (set) Token: 0x060004C8 RID: 1224 RVA: 0x000044F2 File Offset: 0x000028F2
		private Label _Label3;
		internal virtual Label Label3
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170001F0 RID: 496
		// (get) Token: 0x060004C9 RID: 1225 RVA: 0x000044FB File Offset: 0x000028FB
		// (set) Token: 0x060004CA RID: 1226 RVA: 0x00004505 File Offset: 0x00002905
		private DateTimePicker _dateFechaIni;
		internal virtual DateTimePicker dateFechaIni
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170001F1 RID: 497
		// (get) Token: 0x060004CB RID: 1227 RVA: 0x0000450E File Offset: 0x0000290E
		// (set) Token: 0x060004CC RID: 1228 RVA: 0x00004518 File Offset: 0x00002918
		private Label _Label8;
		internal virtual Label Label8
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170001F2 RID: 498
		// (get) Token: 0x060004CD RID: 1229 RVA: 0x00004521 File Offset: 0x00002921
		// (set) Token: 0x060004CE RID: 1230 RVA: 0x0000452B File Offset: 0x0000292B
		private Label _Label19;
		internal virtual Label Label19
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170001F3 RID: 499
		// (get) Token: 0x060004CF RID: 1231 RVA: 0x00004534 File Offset: 0x00002934
		// (set) Token: 0x060004D0 RID: 1232 RVA: 0x0003DC30 File Offset: 0x0003C030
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

		// Token: 0x170001F4 RID: 500
		// (get) Token: 0x060004D1 RID: 1233 RVA: 0x0000453E File Offset: 0x0000293E
		// (set) Token: 0x060004D2 RID: 1234 RVA: 0x0003DC74 File Offset: 0x0003C074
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

		// Token: 0x170001F5 RID: 501
		// (get) Token: 0x060004D3 RID: 1235 RVA: 0x00004548 File Offset: 0x00002948
		// (set) Token: 0x060004D4 RID: 1236 RVA: 0x00004552 File Offset: 0x00002952
		private ComboBox _cmbxEmpresa;
		internal virtual ComboBox cmbxEmpresa
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170001F6 RID: 502
		// (get) Token: 0x060004D5 RID: 1237 RVA: 0x0000455B File Offset: 0x0000295B
		// (set) Token: 0x060004D6 RID: 1238 RVA: 0x00004565 File Offset: 0x00002965
		private Label _Label4;
		internal virtual Label Label4
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170001F7 RID: 503
		// (get) Token: 0x060004D7 RID: 1239 RVA: 0x0000456E File Offset: 0x0000296E
		// (set) Token: 0x060004D8 RID: 1240 RVA: 0x0003DCD4 File Offset: 0x0003C0D4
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

		// Token: 0x170001F8 RID: 504
		// (get) Token: 0x060004D9 RID: 1241 RVA: 0x00004578 File Offset: 0x00002978
		// (set) Token: 0x060004DA RID: 1242 RVA: 0x00004582 File Offset: 0x00002982
		private Label _lblTarjeta;
		internal virtual Label lblTarjeta
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170001F9 RID: 505
		// (get) Token: 0x060004DB RID: 1243 RVA: 0x0000458B File Offset: 0x0000298B
		// (set) Token: 0x060004DC RID: 1244 RVA: 0x00004595 File Offset: 0x00002995
		private GroupBox _GroupBoxReprocesar;
		internal virtual GroupBox GroupBoxReprocesar
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170001FA RID: 506
		// (get) Token: 0x060004DD RID: 1245 RVA: 0x0000459E File Offset: 0x0000299E
		// (set) Token: 0x060004DE RID: 1246 RVA: 0x0003DD18 File Offset: 0x0003C118
		private CheckBox _CheckBoxSinPropina;
		internal virtual CheckBox CheckBoxSinPropina
		{
			[CompilerGenerated]
			get
			{
				return this._CheckBoxSinPropina;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.CheckBoxSinPropina_CheckedChanged);
				CheckBox checkBox = this._CheckBoxSinPropina;
				if (checkBox != null)
				{
					checkBox.CheckedChanged -= eventHandler;
				}
				this._CheckBoxSinPropina = value;
				checkBox = this._CheckBoxSinPropina;
				if (checkBox != null)
				{
					checkBox.CheckedChanged += eventHandler;
				}
			}
		}

		// Token: 0x170001FB RID: 507
		// (get) Token: 0x060004DF RID: 1247 RVA: 0x000045A8 File Offset: 0x000029A8
		// (set) Token: 0x060004E0 RID: 1248 RVA: 0x0003DD5C File Offset: 0x0003C15C
		private CheckBox _CheckBoxPropina;
		internal virtual CheckBox CheckBoxPropina
		{
			[CompilerGenerated]
			get
			{
				return this._CheckBoxPropina;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.CheckBoxPropina_CheckedChanged);
				CheckBox checkBox = this._CheckBoxPropina;
				if (checkBox != null)
				{
					checkBox.CheckedChanged -= eventHandler;
				}
				this._CheckBoxPropina = value;
				checkBox = this._CheckBoxPropina;
				if (checkBox != null)
				{
					checkBox.CheckedChanged += eventHandler;
				}
			}
		}

		// Token: 0x170001FC RID: 508
		// (get) Token: 0x060004E1 RID: 1249 RVA: 0x000045B2 File Offset: 0x000029B2
		// (set) Token: 0x060004E2 RID: 1250 RVA: 0x000045BC File Offset: 0x000029BC
		private Label _Label64;
		internal virtual Label Label64
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170001FD RID: 509
		// (get) Token: 0x060004E3 RID: 1251 RVA: 0x000045C5 File Offset: 0x000029C5
		// (set) Token: 0x060004E4 RID: 1252 RVA: 0x000045CF File Offset: 0x000029CF
		private Label _lblTipoArchivo;
		internal virtual Label lblTipoArchivo
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x060004E5 RID: 1253 RVA: 0x0003DDA0 File Offset: 0x0003C1A0
		private void frmEditarTurnos_Load(object sender, EventArgs e)
		{
			SqlQuery sqlQuery = new SqlQuery();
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
			this.GroupBoxReprocesar.Enabled = false;
		}

		// Token: 0x060004E6 RID: 1254 RVA: 0x0002A938 File Offset: 0x00028D38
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
			base.Close();
		}

		// Token: 0x060004E7 RID: 1255 RVA: 0x0003DF28 File Offset: 0x0003C328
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

		// Token: 0x060004E8 RID: 1256 RVA: 0x0003E070 File Offset: 0x0003C470
		private void iniciaGridFolio()
		{
			DataGridViewButtonColumn dataGridViewButtonColumn = new DataGridViewButtonColumn();
			this.dgvNotas.Rows.Clear();
			this.dgvNotas.ColumnCount = 8;
			this.dgvNotas.Columns[0].Name = "# Turno";
			this.dgvNotas.Columns[0].Visible = true;
			this.dgvNotas.Columns[0].ReadOnly = true;
			this.dgvNotas.Columns[0].Width = 50;
			this.dgvNotas.Columns[1].Name = "Apertura";
			this.dgvNotas.Columns[1].Width = 120;
			this.dgvNotas.Columns[1].ReadOnly = true;
			this.dgvNotas.Columns[2].Name = "Cierre";
			this.dgvNotas.Columns[2].Width = 120;
			this.dgvNotas.Columns[2].ReadOnly = true;
			this.dgvNotas.Columns[3].Name = "Cajero";
			this.dgvNotas.Columns[3].Width = 120;
			this.dgvNotas.Columns[3].ReadOnly = true;
			this.dgvNotas.Columns[4].Name = "Efectivo";
			this.dgvNotas.Columns[4].ReadOnly = false;
			this.dgvNotas.Columns[4].Width = 80;
			this.dgvNotas.Columns[5].Name = "Tarjeta";
			this.dgvNotas.Columns[5].Width = 80;
			this.dgvNotas.Columns[5].ReadOnly = false;
			this.dgvNotas.Columns[6].Name = "Vales";
			this.dgvNotas.Columns[6].Width = 80;
			this.dgvNotas.Columns[6].ReadOnly = false;
			this.dgvNotas.Columns[7].Name = "Credito";
			this.dgvNotas.Columns[7].Width = 80;
			this.dgvNotas.Columns[7].ReadOnly = false;
			dataGridViewButtonColumn.Width = 60;
			dataGridViewButtonColumn.Name = "Modificar";
			this.dgvNotas.Columns.Add(dataGridViewButtonColumn);
			this.DoubleBufferedASD(this.dgvNotas, true);
		}

		// Token: 0x060004E9 RID: 1257 RVA: 0x00010F50 File Offset: 0x0000F350
		public void DoubleBufferedASD(DataGridView dgv, bool setting)
		{
			Type type = dgv.GetType();
			PropertyInfo property = type.GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic);
			property.SetValue(dgv, setting, null);
		}

		// Token: 0x060004EA RID: 1258 RVA: 0x0003E358 File Offset: 0x0003C758
		public void refrescaDatos()
		{
			frmWaitMsg frmWaitMsg = new frmWaitMsg();
			SqlQuery sqlQuery = new SqlQuery();
			this.dateHoraFin.Format = DateTimePickerFormat.Custom;
			this.dateHoraFin.CustomFormat = "hh:mm:ss tt";
			this.dateHoraIni.Format = DateTimePickerFormat.Custom;
			this.dateHoraIni.CustomFormat = "hh:mm:ss tt";
			this.dateFechaIni.Format = DateTimePickerFormat.Custom;
			this.dateFechaIni.CustomFormat = "dd/MM/yyyy";
			this.dateFechaFin.Format = DateTimePickerFormat.Custom;
			this.dateFechaFin.CustomFormat = "dd/MM/yyyy";
			DateTime dateTime = Convert.ToDateTime(this.dateFechaIni.Text);
			DateTime dateTime2 = Convert.ToDateTime(this.dateFechaFin.Text);
			string text = Conversions.ToDate(this.dateFechaIni.Text + " " + this.dateHoraIni.Text).ToString(Tools.strFormatoFechaLargo);
			string text2 = Conversions.ToDate(this.dateFechaFin.Text + " " + this.dateHoraFin.Text).ToString(Tools.strFormatoFechaLargo);
			bool flag = Operators.CompareString(this.lblTipoArchivo.Text, "ARCHIVO REAL", false) == 0;
			if (flag)
			{
				string text3 = string.Concat(new string[] { "select idturno , apertura , cierre , cajero , efectivo , tarjeta , vales , credito from turnos where apertura\r\n                    BETWEEN '", text, "' AND '", text2, "' AND  cierre is not null  " });
				SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery.execReader(text3);
				this.iniciaGridFolio();
				bool hasRows = sqlDataReader.HasRows;
				if (hasRows)
				{
					while (sqlDataReader.Read())
					{
						string text4 = Conversions.ToString(sqlDataReader[0]);
						string text5 = Conversions.ToString(sqlDataReader[1]);
						string text6 = Conversions.ToString(sqlDataReader[2]);
						string text7 = Conversions.ToString(sqlDataReader[3]);
						bool flag2 = Operators.ConditionalCompareObjectEqual(sqlDataReader[4], 0, false);
						double num;
						if (flag2)
						{
							num = 0.0;
						}
						else
						{
							num = Conversions.ToDouble(sqlDataReader[4]);
						}
						bool flag3 = Operators.ConditionalCompareObjectEqual(sqlDataReader[5], 0, false);
						double num2;
						if (flag3)
						{
							num2 = 0.0;
						}
						else
						{
							num2 = Conversions.ToDouble(sqlDataReader[5]);
						}
						bool flag4 = Operators.ConditionalCompareObjectEqual(sqlDataReader[6], 0, false);
						double num3;
						if (flag4)
						{
							num3 = 0.0;
						}
						else
						{
							num3 = Conversions.ToDouble(sqlDataReader[6]);
						}
						bool flag5 = Operators.ConditionalCompareObjectEqual(sqlDataReader[7], 0, false);
						double num4;
						if (flag5)
						{
							num4 = 0.0;
						}
						else
						{
							num4 = Conversions.ToDouble(sqlDataReader[7]);
						}
						this.dgvNotas.Rows.Add(new object[]
						{
							text4,
							text5,
							text6,
							text7,
							num.ToString("N2"),
							num2.ToString("N2"),
							num3.ToString("N2"),
							num4.ToString("N2")
						});
					}
				}
				sqlDataReader.Close();
				this.ComboBox1.Enabled = false;
			}
			bool flag6 = Operators.CompareString(this.lblTipoArchivo.Text, "ARCHIVO FISCAL", false) == 0;
			if (flag6)
			{
				string text3 = string.Concat(new string[] { "select idturno , apertura , cierre , cajero , efectivo , tarjeta , vales , credito from turnosf where apertura\r\n                    BETWEEN '", text, "' AND '", text2, "' AND  cierre is not null  " });
				SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery.execReader(text3);
				this.iniciaGridFolio();
				bool hasRows2 = sqlDataReader.HasRows;
				if (hasRows2)
				{
					while (sqlDataReader.Read())
					{
						string text4 = Conversions.ToString(sqlDataReader[0]);
						string text5 = Conversions.ToString(sqlDataReader[1]);
						string text6 = Conversions.ToString(sqlDataReader[2]);
						string text7 = Conversions.ToString(sqlDataReader[3]);
						bool flag7 = Operators.ConditionalCompareObjectEqual(sqlDataReader[4], 0, false);
						double num;
						if (flag7)
						{
							num = 0.0;
						}
						else
						{
							num = Conversions.ToDouble(sqlDataReader[4]);
						}
						bool flag8 = Operators.ConditionalCompareObjectEqual(sqlDataReader[5], 0, false);
						double num2;
						if (flag8)
						{
							num2 = 0.0;
						}
						else
						{
							num2 = Conversions.ToDouble(sqlDataReader[5]);
						}
						bool flag9 = Operators.ConditionalCompareObjectEqual(sqlDataReader[6], 0, false);
						double num3;
						if (flag9)
						{
							num3 = 0.0;
						}
						else
						{
							num3 = Conversions.ToDouble(sqlDataReader[6]);
						}
						bool flag10 = Operators.ConditionalCompareObjectEqual(sqlDataReader[7], 0, false);
						double num4;
						if (flag10)
						{
							num4 = 0.0;
						}
						else
						{
							num4 = Conversions.ToDouble(sqlDataReader[7]);
						}
						this.dgvNotas.Rows.Add(new object[]
						{
							text4,
							text5,
							text6,
							text7,
							num.ToString("N2"),
							num2.ToString("N2"),
							num3.ToString("N2"),
							num4.ToString("N2")
						});
					}
				}
				sqlDataReader.Close();
				this.ComboBox1.Enabled = false;
			}
		}

		// Token: 0x060004EB RID: 1259 RVA: 0x000045D8 File Offset: 0x000029D8
		private void btnVistaPrevia_Click(object sender, EventArgs e)
		{
			this.btnVistaPrevia.Text = "Espere...";
			this.refrescaDatos();
			this.btnVistaPrevia.Text = "Vista Previa";
		}

		// Token: 0x060004EC RID: 1260 RVA: 0x0003E8A0 File Offset: 0x0003CCA0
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

		// Token: 0x060004ED RID: 1261 RVA: 0x0003EB7C File Offset: 0x0003CF7C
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
						this.GroupBoxReprocesar.Enabled = true;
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

		// Token: 0x060004EE RID: 1262 RVA: 0x000020A9 File Offset: 0x000004A9
		private void dgvNotas_CellContentClick(object sender, DataGridViewCellEventArgs e)
		{
		}

		// Token: 0x060004EF RID: 1263 RVA: 0x0003EE34 File Offset: 0x0003D234
		private void dgvNotas_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			DateTime fIni = this.dateFechaIni.Value.Date;
			DateTime fFin = this.dateFechaFin.Value.Date;
			if (fFin < fIni)
			{
				Interaction.MsgBox("La fecha final es menor que la fecha inicial.", MsgBoxStyle.Exclamation, "Licencia");
				return;
			}
			for (DateTime fm = new DateTime(fIni.Year, fIni.Month, 1); fm <= new DateTime(fFin.Year, fFin.Month, 1); fm = fm.AddMonths(1))
			{
				if (!LicenciaOnline.MesActivo(fm.Year, fm.Month))
				{
					Interaction.MsgBox("No hay licencia activa en el panel para " + LicenciaOnline.MesNombre(fm.Month) + " " + fm.Year + "." + Environment.NewLine + "No se puede ejecutar la operacion.", MsgBoxStyle.Critical, "Licencia");
					return;
				}
			}
			int rowIndex = e.RowIndex;
			bool flag = e.RowIndex >= 0 && e.ColumnIndex == 8;
			if (flag)
			{
				bool flag2 = Operators.ConditionalCompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["Modificar"].Value, false, false);
				if (flag2)
				{
					this.dgvNotas.Rows[rowIndex].Cells["Modificar"].Value = "";
					this.dgvNotas.Rows[rowIndex].DefaultCellStyle.BackColor = Color.Red;
					object obj = "SE MODIFICARA EL TURNO SELECCIONADO, Deseas continuar?";
					object obj2 = 276;
					object obj3 = "ATENCIÓN!!!";
					object obj4 = Interaction.MsgBox(RuntimeHelpers.GetObjectValue(obj), (MsgBoxStyle)Conversions.ToInteger(obj2), RuntimeHelpers.GetObjectValue(obj3));
					bool flag3 = Operators.ConditionalCompareObjectEqual(obj4, MsgBoxResult.Yes, false);
					if (flag3)
					{
						string text = Conversions.ToString(this.dgvNotas.Rows[rowIndex].Cells["# Turno"].Value);
						double num = Conversions.ToDouble(this.dgvNotas.Rows[rowIndex].Cells["Efectivo"].Value);
						double num2 = Conversions.ToDouble(this.dgvNotas.Rows[rowIndex].Cells["Tarjeta"].Value);
						double num3 = Conversions.ToDouble(this.dgvNotas.Rows[rowIndex].Cells["Vales"].Value);
						double num4 = Conversions.ToDouble(this.dgvNotas.Rows[rowIndex].Cells["Credito"].Value);
						SqlQuery sqlQuery = new SqlQuery();
						string text2 = string.Concat(new string[]
						{
							"Update turnos set efectivo = '",
							num.ToString(),
							"' ,Tarjeta = '",
							num2.ToString(),
							"' , Vales = '",
							num3.ToString(),
							"' , credito = '",
							num4.ToString(),
							"' where idturno = ",
							text,
							"  "
						});
						sqlQuery.execQuery(text2);
						this.refrescaDatos();
						this.dgvNotas.ClearSelection();
						Interaction.MsgBox("Turno editado correctamente!", MsgBoxStyle.OkOnly, null);
						this.dgvNotas.ClearSelection();
					}
					else
					{
						this.dgvNotas.Rows[rowIndex].DefaultCellStyle.BackColor = Color.White;
						this.dgvNotas.ClearSelection();
					}
				}
			}
		}

		// Token: 0x060004F0 RID: 1264 RVA: 0x000020A9 File Offset: 0x000004A9
		private void Panel1_Paint(object sender, PaintEventArgs e)
		{
		}

		// Token: 0x060004F1 RID: 1265 RVA: 0x000020A9 File Offset: 0x000004A9
		private void groupPeriodo_Enter(object sender, EventArgs e)
		{
		}

		// Token: 0x060004F2 RID: 1266 RVA: 0x0003F100 File Offset: 0x0003D500
		private void Button1_Click(object sender, EventArgs e)
		{
			DateTime fIni = this.dateFechaIni.Value.Date;
			DateTime fFin = this.dateFechaFin.Value.Date;
			if (fFin < fIni)
			{
				Interaction.MsgBox("La fecha final es menor que la fecha inicial.", MsgBoxStyle.Exclamation, "Licencia");
				return;
			}
			for (DateTime fm = new DateTime(fIni.Year, fIni.Month, 1); fm <= new DateTime(fFin.Year, fFin.Month, 1); fm = fm.AddMonths(1))
			{
				if (!LicenciaOnline.MesActivo(fm.Year, fm.Month))
				{
					Interaction.MsgBox("No hay licencia activa en el panel para " + LicenciaOnline.MesNombre(fm.Month) + " " + fm.Year + "." + Environment.NewLine + "No se puede ejecutar la operacion.", MsgBoxStyle.Critical, "Licencia");
					return;
				}
			}
			SqlQuery sqlQuery = new SqlQuery();
			string text = this.cmbxEmpresa.Text;
			bool flag = Operators.CompareString(this.lblTipoArchivo.Text, "ARCHIVO REAL", false) == 0;
			if (flag)
			{
				try
				{
					foreach (object obj in ((IEnumerable)this.dgvNotas.Rows))
					{
						DataGridViewRow dataGridViewRow = (DataGridViewRow)obj;
						string text2 = Conversions.ToString(dataGridViewRow.Cells["# Turno"].Value);
						bool @checked = this.CheckBoxPropina.Checked;
						if (@checked)
						{
							string text3 = "Select ISNULL(sum(importe),0) from movtoscaja Where idturno = '" + text2 + "' And  pagodepropina = 1";
							SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery.execReader(text3);
							sqlDataReader.Read();
							double num = Conversions.ToDouble(sqlDataReader[0]);
							sqlDataReader.Close();
							text3 = string.Concat(new string[] { "Select \r\n                            ISNULL(sum(efectivo),0),\r\n                            ISNULL(sum(tarjeta),0),\r\n                            ISNULL(sum(vales),0),\r\n                            ISNULL(sum(otros),0)\r\n                            from cheques WHERE idempresa='", text, "' and  idturno = '", text2, "'" });
							sqlDataReader = (SqlDataReader)sqlQuery.execReader(text3);
							while (sqlDataReader.Read())
							{
								double num2 = Conversions.ToDouble(Operators.SubtractObject(sqlDataReader[0], num));
								double num3 = Conversions.ToDouble(sqlDataReader[1]);
								double num4 = Conversions.ToDouble(sqlDataReader[2]);
								double num5 = Conversions.ToDouble(sqlDataReader[3]);
								double num6 = num2;
								this.lblTarjeta.Text = Conversions.ToString(num3);
								text3 = string.Concat(new string[]
								{
									"Update turnos Set efectivo='",
									num6.ToString(),
									"',tarjeta='",
									num3.ToString(),
									"',vales='",
									num4.ToString(),
									"', credito='",
									num5.ToString(),
									"' Where idturno = '",
									text2,
									"'"
								});
								sqlQuery.execQuery(text3);
							}
						}
						bool checked2 = this.CheckBoxSinPropina.Checked;
						if (checked2)
						{
							string text3 = string.Concat(new string[] { "Select \r\n                            ISNULL(sum(efectivo),0),\r\n                            ISNULL(sum(tarjeta),0),\r\n                            ISNULL(sum(vales),0),\r\n                            ISNULL(sum(otros),0)\r\n                            from cheques WHERE idempresa='", text, "' and  idturno = '", text2, "'" });
							SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery.execReader(text3);
							while (sqlDataReader.Read())
							{
								double num2 = Conversions.ToDouble(sqlDataReader[0]);
								double num3 = Conversions.ToDouble(sqlDataReader[1]);
								double num4 = Conversions.ToDouble(sqlDataReader[2]);
								double num5 = Conversions.ToDouble(sqlDataReader[3]);
								double num6 = num2;
								this.lblTarjeta.Text = Conversions.ToString(num3);
								text3 = string.Concat(new string[]
								{
									"Update turnos Set efectivo='",
									num6.ToString(),
									"',tarjeta='",
									num3.ToString(),
									"',vales='",
									num4.ToString(),
									"', credito='",
									num5.ToString(),
									"' Where idturno = '",
									text2,
									"'"
								});
								sqlQuery.execQuery(text3);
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
				this.refrescaDatos();
			}
			bool flag2 = Operators.CompareString(this.lblTipoArchivo.Text, "ARCHIVO FISCAL", false) == 0;
			if (flag2)
			{
				try
				{
					foreach (object obj2 in ((IEnumerable)this.dgvNotas.Rows))
					{
						DataGridViewRow dataGridViewRow2 = (DataGridViewRow)obj2;
						string text2 = Conversions.ToString(dataGridViewRow2.Cells["# Turno"].Value);
						bool checked3 = this.CheckBoxPropina.Checked;
						if (checked3)
						{
							string text3 = "Select ISNULL(sum(propina),0) from Chequesf Where idturno = '" + text2 + "' And  propinafoliomovtocaja <> '0'";
							SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery.execReader(text3);
							sqlDataReader.Read();
							double num = Conversions.ToDouble(sqlDataReader[0]);
							sqlDataReader.Close();
							text3 = string.Concat(new string[] { "Select \r\n                            ISNULL(sum(efectivo),0),\r\n                            ISNULL(sum(tarjeta),0),\r\n                            ISNULL(sum(vales),0),\r\n                            ISNULL(sum(otros),0)\r\n                            from chequesf WHERE idempresa='", text, "' and  idturno = '", text2, "'" });
							sqlDataReader = (SqlDataReader)sqlQuery.execReader(text3);
							while (sqlDataReader.Read())
							{
								double num2 = Conversions.ToDouble(Operators.SubtractObject(sqlDataReader[0], num));
								double num3 = Conversions.ToDouble(sqlDataReader[1]);
								double num4 = Conversions.ToDouble(sqlDataReader[2]);
								double num5 = Conversions.ToDouble(sqlDataReader[3]);
								double num6 = num2;
								this.lblTarjeta.Text = Conversions.ToString(num3);
								text3 = string.Concat(new string[]
								{
									"Update turnosf Set efectivo='",
									num6.ToString(),
									"',tarjeta='",
									num3.ToString(),
									"',vales='",
									num4.ToString(),
									"', credito='",
									num5.ToString(),
									"' Where idturno = '",
									text2,
									"'"
								});
								sqlQuery.execQuery(text3);
							}
						}
						bool checked4 = this.CheckBoxSinPropina.Checked;
						if (checked4)
						{
							string text3 = string.Concat(new string[] { "Select \r\n                            ISNULL(sum(efectivo),0),\r\n                            ISNULL(sum(tarjeta),0),\r\n                            ISNULL(sum(vales),0),\r\n                            ISNULL(sum(otros),0)\r\n                            from chequesf WHERE idempresa='", text, "' and  idturno = '", text2, "'" });
							SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery.execReader(text3);
							while (sqlDataReader.Read())
							{
								double num2 = Conversions.ToDouble(sqlDataReader[0]);
								double num3 = Conversions.ToDouble(sqlDataReader[1]);
								double num4 = Conversions.ToDouble(sqlDataReader[2]);
								double num5 = Conversions.ToDouble(sqlDataReader[3]);
								double num6 = num2;
								this.lblTarjeta.Text = Conversions.ToString(num3);
								text3 = string.Concat(new string[]
								{
									"Update turnosf Set efectivo='",
									num6.ToString(),
									"',tarjeta='",
									num3.ToString(),
									"',vales='",
									num4.ToString(),
									"', credito='",
									num5.ToString(),
									"' Where idturno = '",
									text2,
									"'"
								});
								sqlQuery.execQuery(text3);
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
				this.refrescaDatos();
			}
		}

		// Token: 0x060004F3 RID: 1267 RVA: 0x0003F7B0 File Offset: 0x0003DBB0
		private void CheckBoxPropina_CheckedChanged(object sender, EventArgs e)
		{
			bool @checked = this.CheckBoxPropina.Checked;
			if (@checked)
			{
				this.CheckBoxSinPropina.Checked = false;
			}
		}

		// Token: 0x060004F4 RID: 1268 RVA: 0x0003F7DC File Offset: 0x0003DBDC
		private void CheckBoxSinPropina_CheckedChanged(object sender, EventArgs e)
		{
			bool @checked = this.CheckBoxSinPropina.Checked;
			if (@checked)
			{
				this.CheckBoxPropina.Checked = false;
			}
		}
	}
}



