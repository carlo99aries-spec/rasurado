using System;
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
	// Token: 0x0200001F RID: 31
	[DesignerGenerated]
	public partial class frmLicencias : Form
	{
		// Token: 0x06000C7F RID: 3199 RVA: 0x00008622 File Offset: 0x00006A22
		public frmLicencias()
		{
			base.Load += this.frmLicencias_Load;
			this.InitializeComponent();
			Theme.Apply(this);
		}

		// Token: 0x1700054D RID: 1357
		// (get) Token: 0x06000C82 RID: 3202 RVA: 0x00008642 File Offset: 0x00006A42
		// (set) Token: 0x06000C83 RID: 3203 RVA: 0x00113370 File Offset: 0x00111770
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

		// Token: 0x1700054E RID: 1358
		// (get) Token: 0x06000C84 RID: 3204 RVA: 0x0000864C File Offset: 0x00006A4C
		// (set) Token: 0x06000C85 RID: 3205 RVA: 0x00008656 File Offset: 0x00006A56
		private Label _Label1;
		internal virtual Label Label1
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700054F RID: 1359
		// (get) Token: 0x06000C86 RID: 3206 RVA: 0x0000865F File Offset: 0x00006A5F
		// (set) Token: 0x06000C87 RID: 3207 RVA: 0x00008669 File Offset: 0x00006A69
		private DataGridView _dgvLicencias;
		internal virtual DataGridView dgvLicencias
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000550 RID: 1360
		// (get) Token: 0x06000C88 RID: 3208 RVA: 0x00008672 File Offset: 0x00006A72
		// (set) Token: 0x06000C89 RID: 3209 RVA: 0x001133B4 File Offset: 0x001117B4
		private Button _btnAgregar;
		internal virtual Button btnAgregar
		{
			[CompilerGenerated]
			get
			{
				return this._btnAgregar;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.btnAgregar_Click);
				Button button = this._btnAgregar;
				if (button != null)
				{
					button.Click -= eventHandler;
				}
				this._btnAgregar = value;
				button = this._btnAgregar;
				if (button != null)
				{
					button.Click += eventHandler;
				}
			}
		}

		// Token: 0x17000551 RID: 1361
		// (get) Token: 0x06000C8A RID: 3210 RVA: 0x0000867C File Offset: 0x00006A7C
		// (set) Token: 0x06000C8B RID: 3211 RVA: 0x00008686 File Offset: 0x00006A86
		private Panel _Panel1;
		internal virtual Panel Panel1
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000552 RID: 1362
		// (get) Token: 0x06000C8C RID: 3212 RVA: 0x0000868F File Offset: 0x00006A8F
		// (set) Token: 0x06000C8D RID: 3213 RVA: 0x00008699 File Offset: 0x00006A99
		private Panel _Panel2;
		internal virtual Panel Panel2
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000553 RID: 1363
		// (get) Token: 0x06000C8E RID: 3214 RVA: 0x000086A2 File Offset: 0x00006AA2
		// (set) Token: 0x06000C8F RID: 3215 RVA: 0x001133F8 File Offset: 0x001117F8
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

		// Token: 0x17000554 RID: 1364
		// (get) Token: 0x06000C90 RID: 3216 RVA: 0x000086AC File Offset: 0x00006AAC
		// (set) Token: 0x06000C91 RID: 3217 RVA: 0x0011343C File Offset: 0x0011183C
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

		// Token: 0x17000555 RID: 1365
		// (get) Token: 0x06000C92 RID: 3218 RVA: 0x000086B6 File Offset: 0x00006AB6
		// (set) Token: 0x06000C93 RID: 3219 RVA: 0x000086C0 File Offset: 0x00006AC0
		private Panel _Panel3;
		internal virtual Panel Panel3
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000556 RID: 1366
		// (get) Token: 0x06000C94 RID: 3220 RVA: 0x000086C9 File Offset: 0x00006AC9
		// (set) Token: 0x06000C95 RID: 3221 RVA: 0x000086D3 File Offset: 0x00006AD3
		private Label _Label2;
		internal virtual Label Label2
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x06000C96 RID: 3222 RVA: 0x000086DC File Offset: 0x00006ADC
		private void frmLicencias_Load(object sender, EventArgs e)
		{
			this.llenaCombos();
			this.iniciaGrid();
			this.refrescaDatos();
		}

		// Token: 0x06000C97 RID: 3223 RVA: 0x00113480 File Offset: 0x00111880
		private void iniciaGrid()
		{
			DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn = new DataGridViewCheckBoxColumn();
			this.dgvLicencias.Rows.Clear();
			this.dgvLicencias.ColumnCount = 2;
			this.dgvLicencias.Columns[0].Name = "Mes";
			this.dgvLicencias.Columns[0].Width = 70;
			this.dgvLicencias.Columns[1].Name = "Licencia";
			this.dgvLicencias.Columns[1].Width = 800;
			this.DoubleBufferedASD(this.dgvLicencias, true);
		}

		// Token: 0x06000C98 RID: 3224 RVA: 0x00010F50 File Offset: 0x0000F350
		public void DoubleBufferedASD(DataGridView dgv, bool setting)
		{
			Type type = dgv.GetType();
			PropertyInfo property = type.GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic);
			property.SetValue(dgv, setting, null);
		}

		// Token: 0x06000C99 RID: 3225 RVA: 0x00113530 File Offset: 0x00111930
		private void llenaCombos()
		{
			this.cmbAnio.Items.Clear();
			this.cmbAnio.Items.Add("2017");
			this.cmbAnio.Items.Add("2020");
			this.cmbAnio.Items.Add("2021");
			this.cmbAnio.Items.Add("2022");
			this.cmbAnio.Items.Add("2023");
			this.cmbAnio.Items.Add("2024");
			this.cmbAnio.Items.Add("2025");
			this.cmbAnio.Items.Add("2026");
			this.cmbAnio.Items.Add("2027");
			this.cmbAnio.Text = Conversions.ToString(DateAndTime.Today.Date.Year);
		}

		// Token: 0x06000C9A RID: 3226 RVA: 0x000086F4 File Offset: 0x00006AF4
		private void btnAgregar_Click(object sender, EventArgs e)
		{
			MyProject.Forms.frmLicencia.ShowDialog();
		}

		// Token: 0x06000C9B RID: 3227 RVA: 0x0011363C File Offset: 0x00111A3C
		public void refrescaDatos()
		{
			this.iniciaGrid();
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn("select * from G where b = '" + Tools.Encriptar(this.cmbAnio.Text.Trim()) + "'");
			this.dgvLicencias.Rows.Add(new object[] { "Enero" });
			this.dgvLicencias.Rows.Add(new object[] { "Febrero" });
			this.dgvLicencias.Rows.Add(new object[] { "Marzo" });
			this.dgvLicencias.Rows.Add(new object[] { "Abril" });
			this.dgvLicencias.Rows.Add(new object[] { "Mayo" });
			this.dgvLicencias.Rows.Add(new object[] { "Junio" });
			this.dgvLicencias.Rows.Add(new object[] { "Julio" });
			this.dgvLicencias.Rows.Add(new object[] { "Agosto" });
			this.dgvLicencias.Rows.Add(new object[] { "Septiembre" });
			this.dgvLicencias.Rows.Add(new object[] { "Octubre" });
			this.dgvLicencias.Rows.Add(new object[] { "Noviembre" });
			this.dgvLicencias.Rows.Add(new object[] { "Diciembre" });
			bool hasRows = sqlDataReader.HasRows;
			if (hasRows)
			{
				while (sqlDataReader.Read())
				{
					try
					{
						Tools.licenciaDec = Tools.Decrypt(Conversions.ToString(sqlDataReader[0]), Tools.strCte + Tools.strServ + Tools.strId);
					}
					catch (Exception ex)
					{
					}
					string text = Conversions.ToString(sqlDataReader[2]);
					string text2 = Conversions.ToString(sqlDataReader[1]);
					bool flag = Operators.CompareString(Tools.Desencriptar(sqlDataReader[2].ToString().Trim()), "Enero", false) == 0;
					if (flag)
					{
						this.dgvLicencias.Rows[0].Cells[1].Value = RuntimeHelpers.GetObjectValue(sqlDataReader[0]);
					}
					bool flag2 = Operators.CompareString(Tools.Desencriptar(sqlDataReader[2].ToString().Trim()), "Febrero", false) == 0;
					if (flag2)
					{
						this.dgvLicencias.Rows[1].Cells[1].Value = RuntimeHelpers.GetObjectValue(sqlDataReader[0]);
					}
					bool flag3 = Operators.CompareString(Tools.Desencriptar(sqlDataReader[2].ToString().Trim()), "Marzo", false) == 0;
					if (flag3)
					{
						this.dgvLicencias.Rows[2].Cells[1].Value = RuntimeHelpers.GetObjectValue(sqlDataReader[0]);
					}
					bool flag4 = Operators.CompareString(Tools.Desencriptar(sqlDataReader[2].ToString().Trim()), "Abril", false) == 0;
					if (flag4)
					{
						this.dgvLicencias.Rows[3].Cells[1].Value = RuntimeHelpers.GetObjectValue(sqlDataReader[0]);
					}
					bool flag5 = Operators.CompareString(Tools.Desencriptar(sqlDataReader[2].ToString().Trim()), "Mayo", false) == 0;
					if (flag5)
					{
						this.dgvLicencias.Rows[4].Cells[1].Value = RuntimeHelpers.GetObjectValue(sqlDataReader[0]);
					}
					bool flag6 = Operators.CompareString(Tools.Desencriptar(sqlDataReader[2].ToString().Trim()), "Junio", false) == 0;
					if (flag6)
					{
						this.dgvLicencias.Rows[5].Cells[1].Value = RuntimeHelpers.GetObjectValue(sqlDataReader[0]);
					}
					bool flag7 = Operators.CompareString(Tools.Desencriptar(sqlDataReader[2].ToString().Trim()), "Julio", false) == 0;
					if (flag7)
					{
						this.dgvLicencias.Rows[6].Cells[1].Value = RuntimeHelpers.GetObjectValue(sqlDataReader[0]);
					}
					bool flag8 = Operators.CompareString(Tools.Desencriptar(sqlDataReader[2].ToString().Trim()), "Agosto", false) == 0;
					if (flag8)
					{
						this.dgvLicencias.Rows[7].Cells[1].Value = RuntimeHelpers.GetObjectValue(sqlDataReader[0]);
					}
					bool flag9 = Operators.CompareString(Tools.Desencriptar(sqlDataReader[2].ToString().Trim()), "Septiembre", false) == 0;
					if (flag9)
					{
						this.dgvLicencias.Rows[8].Cells[1].Value = RuntimeHelpers.GetObjectValue(sqlDataReader[0]);
					}
					bool flag10 = Operators.CompareString(Tools.Desencriptar(sqlDataReader[2].ToString().Trim()), "Octubre", false) == 0;
					if (flag10)
					{
						this.dgvLicencias.Rows[9].Cells[1].Value = RuntimeHelpers.GetObjectValue(sqlDataReader[0]);
					}
					bool flag11 = Operators.CompareString(Tools.Desencriptar(sqlDataReader[2].ToString().Trim()), "Noviembre", false) == 0;
					if (flag11)
					{
						this.dgvLicencias.Rows[10].Cells[1].Value = RuntimeHelpers.GetObjectValue(sqlDataReader[0]);
					}
					bool flag12 = Operators.CompareString(Tools.Desencriptar(sqlDataReader[2].ToString().Trim()), "Diciembre", false) == 0;
					if (flag12)
					{
						this.dgvLicencias.Rows[11].Cells[1].Value = RuntimeHelpers.GetObjectValue(sqlDataReader[0]);
					}
				}
			}
			sqlDataReader.Close();
			this.dgvLicencias.ClearSelection();
		}

		// Token: 0x06000C9C RID: 3228 RVA: 0x00008707 File Offset: 0x00006B07
		private void cmbAnio_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.refrescaDatos();
		}

		// Token: 0x06000C9D RID: 3229 RVA: 0x00008711 File Offset: 0x00006B11
		private void PictureBox1_Click(object sender, EventArgs e)
		{
			base.Close();
			MyProject.Forms.main.BtnLicencia.BackColor = SystemColors.InactiveCaption;
		}

		// Token: 0x06000C9E RID: 3230 RVA: 0x00008735 File Offset: 0x00006B35
		private void Button1_Click(object sender, EventArgs e)
		{
			MyProject.Forms.frmDownLicencias.Show();
		}
	}
}

