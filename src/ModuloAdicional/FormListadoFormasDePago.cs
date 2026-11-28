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

namespace ModuloAdicional
{
	// Token: 0x0200000B RID: 11
	[DesignerGenerated]
	public partial class FormListadoFormasDePago : Form
	{
		// Token: 0x06000062 RID: 98 RVA: 0x000022EA File Offset: 0x000006EA
		public FormListadoFormasDePago()
		{
			base.Load += this.FormListadoFormasDePago_Load;
			this.InitializeComponent();
			Theme.Apply(this);
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000065 RID: 101 RVA: 0x0000230A File Offset: 0x0000070A
		// (set) Token: 0x06000066 RID: 102 RVA: 0x00002314 File Offset: 0x00000714
		private Panel _Panel9;
		internal virtual Panel Panel9
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x06000067 RID: 103 RVA: 0x0000231D File Offset: 0x0000071D
		// (set) Token: 0x06000068 RID: 104 RVA: 0x00002327 File Offset: 0x00000727
		private Label _Label11;
		internal virtual Label Label11
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000069 RID: 105 RVA: 0x00002330 File Offset: 0x00000730
		// (set) Token: 0x0600006A RID: 106 RVA: 0x00010B70 File Offset: 0x0000EF70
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

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x0600006B RID: 107 RVA: 0x0000233A File Offset: 0x0000073A
		// (set) Token: 0x0600006C RID: 108 RVA: 0x00010BB4 File Offset: 0x0000EFB4
		private DataGridView _DgvFormasPago;
		internal virtual DataGridView DgvFormasPago
		{
			[CompilerGenerated]
			get
			{
				return this._DgvFormasPago;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				DataGridViewCellEventHandler dataGridViewCellEventHandler = new DataGridViewCellEventHandler(this.DgvFormasPago_CellContentClick);
				DataGridViewCellEventHandler dataGridViewCellEventHandler2 = new DataGridViewCellEventHandler(this.DgvFormasPago_CellValueChanged);
				DataGridViewCellEventHandler dataGridViewCellEventHandler3 = new DataGridViewCellEventHandler(this.DgvFormasPago_CellLeave);
				CancelEventHandler cancelEventHandler = new CancelEventHandler(this.DgvFormasPago_Validating);
				DataGridViewCellValidatingEventHandler dataGridViewCellValidatingEventHandler = new DataGridViewCellValidatingEventHandler(this.DgvFormasPago_CellValidating);
				DataGridViewCellEventHandler dataGridViewCellEventHandler4 = new DataGridViewCellEventHandler(this.DgvFormasPago_CellEndEdit);
				DataGridView dataGridView = this._DgvFormasPago;
				if (dataGridView != null)
				{
					dataGridView.CellContentClick -= dataGridViewCellEventHandler;
					dataGridView.CellValueChanged -= dataGridViewCellEventHandler2;
					dataGridView.CellLeave -= dataGridViewCellEventHandler3;
					dataGridView.Validating -= cancelEventHandler;
					dataGridView.CellValidating -= dataGridViewCellValidatingEventHandler;
					dataGridView.CellEndEdit -= dataGridViewCellEventHandler4;
				}
				this._DgvFormasPago = value;
				dataGridView = this._DgvFormasPago;
				if (dataGridView != null)
				{
					dataGridView.CellContentClick += dataGridViewCellEventHandler;
					dataGridView.CellValueChanged += dataGridViewCellEventHandler2;
					dataGridView.CellLeave += dataGridViewCellEventHandler3;
					dataGridView.Validating += cancelEventHandler;
					dataGridView.CellValidating += dataGridViewCellValidatingEventHandler;
					dataGridView.CellEndEdit += dataGridViewCellEventHandler4;
				}
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x0600006D RID: 109 RVA: 0x00002344 File Offset: 0x00000744
		// (set) Token: 0x0600006E RID: 110 RVA: 0x0000234E File Offset: 0x0000074E
		private Panel _Panel1;
		internal virtual Panel Panel1
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x0600006F RID: 111 RVA: 0x00002357 File Offset: 0x00000757
		// (set) Token: 0x06000070 RID: 112 RVA: 0x00002361 File Offset: 0x00000761
		private TextBox _txtCambio;
		internal virtual TextBox txtCambio
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x06000071 RID: 113 RVA: 0x0000236A File Offset: 0x0000076A
		// (set) Token: 0x06000072 RID: 114 RVA: 0x00002374 File Offset: 0x00000774
		private TextBox _txtTotal;
		internal virtual TextBox txtTotal
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x06000073 RID: 115 RVA: 0x0000237D File Offset: 0x0000077D
		// (set) Token: 0x06000074 RID: 116 RVA: 0x00002387 File Offset: 0x00000787
		private Label _Label3;
		internal virtual Label Label3
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x06000075 RID: 117 RVA: 0x00002390 File Offset: 0x00000790
		// (set) Token: 0x06000076 RID: 118 RVA: 0x0000239A File Offset: 0x0000079A
		private Label _Label4;
		internal virtual Label Label4
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x06000077 RID: 119 RVA: 0x000023A3 File Offset: 0x000007A3
		// (set) Token: 0x06000078 RID: 120 RVA: 0x000023AD File Offset: 0x000007AD
		private TextBox _txtPropia;
		internal virtual TextBox txtPropia
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x06000079 RID: 121 RVA: 0x000023B6 File Offset: 0x000007B6
		// (set) Token: 0x0600007A RID: 122 RVA: 0x000023C0 File Offset: 0x000007C0
		private TextBox _txtConsumo;
		internal virtual TextBox txtConsumo
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x0600007B RID: 123 RVA: 0x000023C9 File Offset: 0x000007C9
		// (set) Token: 0x0600007C RID: 124 RVA: 0x000023D3 File Offset: 0x000007D3
		private Label _Label2;
		internal virtual Label Label2
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x0600007D RID: 125 RVA: 0x000023DC File Offset: 0x000007DC
		// (set) Token: 0x0600007E RID: 126 RVA: 0x000023E6 File Offset: 0x000007E6
		private Label _Label1;
		internal virtual Label Label1
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x0600007F RID: 127 RVA: 0x000023EF File Offset: 0x000007EF
		// (set) Token: 0x06000080 RID: 128 RVA: 0x000023F9 File Offset: 0x000007F9
		private Panel _Panel2;
		internal virtual Panel Panel2
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x06000081 RID: 129 RVA: 0x00002402 File Offset: 0x00000802
		// (set) Token: 0x06000082 RID: 130 RVA: 0x0000240C File Offset: 0x0000080C
		private TextBox _txtSaldoFinal;
		internal virtual TextBox txtSaldoFinal
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x06000083 RID: 131 RVA: 0x00002415 File Offset: 0x00000815
		// (set) Token: 0x06000084 RID: 132 RVA: 0x0000241F File Offset: 0x0000081F
		private TextBox _txtSaldoPendiente;
		internal virtual TextBox txtSaldoPendiente
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x06000085 RID: 133 RVA: 0x00002428 File Offset: 0x00000828
		// (set) Token: 0x06000086 RID: 134 RVA: 0x00002432 File Offset: 0x00000832
		private Label _Label5;
		internal virtual Label Label5
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x06000087 RID: 135 RVA: 0x0000243B File Offset: 0x0000083B
		// (set) Token: 0x06000088 RID: 136 RVA: 0x00010C94 File Offset: 0x0000F094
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

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x06000089 RID: 137 RVA: 0x00002445 File Offset: 0x00000845
		// (set) Token: 0x0600008A RID: 138 RVA: 0x00010CD8 File Offset: 0x0000F0D8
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

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x0600008B RID: 139 RVA: 0x0000244F File Offset: 0x0000084F
		// (set) Token: 0x0600008C RID: 140 RVA: 0x00002459 File Offset: 0x00000859
		private Label _Label6;
		internal virtual Label Label6
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x0600008D RID: 141 RVA: 0x00002462 File Offset: 0x00000862
		// (set) Token: 0x0600008E RID: 142 RVA: 0x0000246C File Offset: 0x0000086C
		private Label _lblFoliodelticket;
		internal virtual Label lblFoliodelticket
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x0600008F RID: 143 RVA: 0x00002475 File Offset: 0x00000875
		// (set) Token: 0x06000090 RID: 144 RVA: 0x0000247F File Offset: 0x0000087F
		private Label _lblnumcheque;
		internal virtual Label lblnumcheque
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x06000091 RID: 145 RVA: 0x00002488 File Offset: 0x00000888
		// (set) Token: 0x06000092 RID: 146 RVA: 0x00002492 File Offset: 0x00000892
		private Label _lblserie;
		internal virtual Label lblserie
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x06000093 RID: 147 RVA: 0x0000249B File Offset: 0x0000089B
		// (set) Token: 0x06000094 RID: 148 RVA: 0x000024A5 File Offset: 0x000008A5
		private Label _lblTipoarchivo;
		internal virtual Label lblTipoarchivo
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x06000095 RID: 149 RVA: 0x00010D1C File Offset: 0x0000F11C
		private void iniciaGridFiormasPago()
		{
			this.DgvFormasPago.Rows.Clear();
			this.DgvFormasPago.ColumnCount = 7;
			this.DgvFormasPago.Columns[0].Name = "Clave";
			this.DgvFormasPago.Columns[0].Width = 65;
			this.DgvFormasPago.Columns[0].ReadOnly = true;
			this.DgvFormasPago.Columns[1].Name = "Descripcion";
			this.DgvFormasPago.Columns[1].Width = 300;
			this.DgvFormasPago.Columns[1].ReadOnly = true;
			this.DgvFormasPago.Columns[2].Name = "Importe";
			this.DgvFormasPago.Columns[2].Width = 130;
			this.DgvFormasPago.Columns[3].Name = "Propina";
			this.DgvFormasPago.Columns[3].Width = 130;
			this.DgvFormasPago.Columns[4].Name = "Importe Total";
			this.DgvFormasPago.Columns[4].Width = 130;
			this.DgvFormasPago.Columns[4].ReadOnly = true;
			this.DgvFormasPago.Columns[5].Name = "Tipo";
			this.DgvFormasPago.Columns[5].Width = 100;
			this.DgvFormasPago.Columns[5].Visible = false;
			this.DgvFormasPago.Columns[6].Name = "Tipo de Cambio";
			this.DgvFormasPago.Columns[6].Width = 100;
			this.DgvFormasPago.Columns[6].Visible = false;
			this.DoubleBufferedASD(this.DgvFormasPago, true);
		}

		// Token: 0x06000096 RID: 150 RVA: 0x00010F50 File Offset: 0x0000F350
		public void DoubleBufferedASD(DataGridView dgv, bool setting)
		{
			Type type = dgv.GetType();
			PropertyInfo property = type.GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic);
			property.SetValue(dgv, setting, null);
		}

		// Token: 0x06000097 RID: 151 RVA: 0x00010F84 File Offset: 0x0000F384
		public void MostrarFormasDePago()
		{
			SqlQuery sqlQuery = new SqlQuery();
			string text = "select idformadepago ,descripcion , tipo , tipodecambio from formasdepago where visible = '1'";
			SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery.execReader(text);
			bool hasRows = sqlDataReader.HasRows;
			if (hasRows)
			{
				this.iniciaGridFiormasPago();
				while (sqlDataReader.Read())
				{
					string text2 = Conversions.ToString(sqlDataReader[0]);
					string text3 = Conversions.ToString(sqlDataReader[1]);
					int num = Conversions.ToInteger(sqlDataReader[2]);
					double num2 = Conversions.ToDouble(sqlDataReader[3]);
					this.DgvFormasPago.Rows.Add(new object[]
					{
						text2,
						text3,
						"0.00",
						"0.00",
						"0.00",
						num,
						num2.ToString("N2")
					});
				}
			}
			sqlDataReader.Close();
			this.DgvFormasPago.DefaultCellStyle.Font = new Font("Microsoft Sans Serif", 10f, FontStyle.Bold);
		}

		// Token: 0x06000098 RID: 152 RVA: 0x00011088 File Offset: 0x0000F488
		private void FormListadoFormasDePago_Load(object sender, EventArgs e)
		{
			this.txtConsumo.Text = Tools.Consumo.ToString("N2");
			this.txtTotal.Text = Tools.Consumo.ToString("N2");
			this.txtCambio.Text = "0.00";
			this.txtPropia.Text = "0.00";
			this.txtSaldoFinal.Text = "0.00";
			this.txtSaldoPendiente.Text = Tools.Consumo.ToString("N2");
			this.MostrarFormasDePago();
			this.lblFoliodelticket.Text = Tools.FolioRedBull;
			this.lblTipoarchivo.Text = Tools.ToolsTopipoDelArchivo;
		}

		// Token: 0x06000099 RID: 153 RVA: 0x000024AE File Offset: 0x000008AE
		private void Button1_Click(object sender, EventArgs e)
		{
			Tools.ActualizaFormaPagoCuentas = 0;
			base.Close();
		}

		// Token: 0x0600009A RID: 154 RVA: 0x000020A9 File Offset: 0x000004A9
		private void DgvFormasPago_CellContentClick(object sender, DataGridViewCellEventArgs e)
		{
		}

		// Token: 0x0600009B RID: 155 RVA: 0x00011144 File Offset: 0x0000F544
		private void DgvFormasPago_CellValueChanged(object sender, DataGridViewCellEventArgs e)
		{
			double num = 0.0;
			double num2 = 0.0;
			try
			{
				bool flag = this.DgvFormasPago[2, e.RowIndex].Value != null;
				if (flag)
				{
					num = Conversions.ToDouble(this.DgvFormasPago[2, e.RowIndex].Value);
				}
			}
			catch (Exception ex)
			{
				Interaction.MsgBox("El valor IMPORTE tiene que ser numerico!", MsgBoxStyle.OkOnly, null);
				return;
			}
			try
			{
				bool flag2 = this.DgvFormasPago[3, e.RowIndex].Value != null;
				if (flag2)
				{
					num2 = Conversions.ToDouble(this.DgvFormasPago[3, e.RowIndex].Value);
				}
			}
			catch (Exception ex2)
			{
				Interaction.MsgBox("El valor PROPINA tiene que ser numerico!!", MsgBoxStyle.OkOnly, null);
				return;
			}
			double num3 = num + num2;
			double num4 = Conversions.ToDouble(Math.Round(num3).ToString("N2"));
			this.DgvFormasPago[4, e.RowIndex].Value = num4.ToString("N2");
			try
			{
				foreach (object obj in ((IEnumerable)this.DgvFormasPago.Rows))
				{
					DataGridViewRow dataGridViewRow = (DataGridViewRow)obj;
					double num5 = default(double);
					num5 = Conversions.ToDouble(Operators.AddObject(num5, dataGridViewRow.Cells["Propina"].Value));
					double num6 = default(double);
					num6 = Conversions.ToDouble(Operators.AddObject(num6, dataGridViewRow.Cells["Importe"].Value));
					this.txtPropia.Text = num5.ToString("N2");
					this.txtSaldoFinal.Text = num6.ToString("N2");
					double num7 = Conversions.ToDouble(this.txtConsumo.Text);
					double num8 = Conversions.ToDouble((num7 - num6).ToString("N2"));
					this.txtSaldoPendiente.Text = num8.ToString("N2");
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

		// Token: 0x0600009C RID: 156 RVA: 0x000113F8 File Offset: 0x0000F7F8
		private void DgvFormasPago_CellLeave(object sender, DataGridViewCellEventArgs e)
		{
			try
			{
				bool flag = this.DgvFormasPago[2, e.RowIndex].Value != null;
				if (flag)
				{
					double num = Conversions.ToDouble(this.DgvFormasPago[2, e.RowIndex].Value);
					this.DgvFormasPago[2, e.RowIndex].Value = num.ToString("N2");
				}
				else
				{
					this.DgvFormasPago[2, e.RowIndex].Value = "0.00";
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x0600009D RID: 157 RVA: 0x000114AC File Offset: 0x0000F8AC
		private void btnAplicar_Click(object sender, EventArgs e)
		{
			SqlQuery sqlQuery = new SqlQuery();
			string text = this.lblFoliodelticket.Text;
			string text2 = Conversions.ToString(0);
			string text3 = Conversions.ToString(0);
			double num = Conversions.ToDouble(this.txtPropia.Text);
			double num2 = Conversions.ToDouble(this.txtSaldoPendiente.Text);
			double num3 = Conversions.ToDouble(this.txtSaldoFinal.Text);
			double num4 = Conversions.ToDouble(this.txtTotal.Text);
			try
			{
				double sumImp = 0.0;
				double sumPro = 0.0;
				foreach (DataGridViewRow fila in this.DgvFormasPago.Rows)
				{
					if (fila.IsNewRow) { continue; }
					object vImp = fila.Cells["Importe"].Value;
					object vPro = fila.Cells["Propina"].Value;
					if (vImp != null && vImp != DBNull.Value) { try { sumImp += Conversions.ToDouble(vImp); } catch { } }
					if (vPro != null && vPro != DBNull.Value) { try { sumPro += Conversions.ToDouble(vPro); } catch { } }
				}
				num3 = Math.Round(sumImp, 2);
				num2 = Math.Round(num4 - num3, 2);
				this.txtPropia.Text = sumPro.ToString("N2");
				this.txtSaldoFinal.Text = num3.ToString("N2");
				this.txtSaldoPendiente.Text = num2.ToString("N2");
			}
			catch { }
			Tools.ActualizaFormaPagoCuentas = 0;
			bool flag = Operators.CompareString(Tools.ToolsTopipoDelArchivo, "ARCHIVO REAL", false) == 0;
			double num7 = default(double);
			if (flag)
			{
				bool flag2 = (num3 <= 0.0) & (num4 != 0.0);
				if (flag2)
				{
					Interaction.MsgBox("Captura los IMPORTES de la Cuenta en el listado de Formas de Pago!", MsgBoxStyle.OkOnly, null);
				}
				else
				{
					bool flag3 = num2 < 0.0;
					if (flag3)
					{
						Interaction.MsgBox("El SALDO debe ser igual a 0!", MsgBoxStyle.OkOnly, null);
					}
					else
					{
						bool flag4 = Math.Abs(num4 - num3) > 0.009;
						if (flag4)
						{
							Interaction.MsgBox("La suma de los  IMPORTES de las formas de Pago debe ser igual al TOTAL de la cuenta!", MsgBoxStyle.OkOnly, null);
						}
						else
						{
							bool flag5 = Math.Abs(num4 - num3) <= 0.009;
							if (flag5)
							{
								string text4 = "DELETE FROM ChequesPagos where folio = '" + text + "'";
								sqlQuery.execQuery(text4);
								text4 = "DELETE FROM Cheqdet where foliodet = '" + text + "'";
								sqlQuery.execQuery(text4);
								text4 = string.Concat(new string[]
								{
									"UPDATE CHEQUES SET Descuento ='",
									Tools.DescuentoMia_Renta.ToString("N2"),
									"' where folio = '",
									text,
									"'"
								});
								sqlQuery.execQuery(text4);
								text4 = "SELECT propinafoliomovtocaja FROM cheques WHERE folio='" + text + "'";
								SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
								bool flag6 = sqlDataReader.Read();
								if (flag6)
								{
									string text5 = Conversions.ToString(sqlDataReader[0]);
									bool flag7 = Conversions.ToDouble(text5) != 0.0;
									if (flag7)
									{
										text4 = string.Concat(new string[]
										{
											"Update movtoscaja Set importe = importe - (Select propina from cheques where numcheque ='",
											Tools.NumchequeDelticketLG.ToString(),
											"' and  seriefolio = '",
											Tools.SerieDelTicketLG,
											"') where folio=  '",
											text5,
											"'"
										});
										sqlQuery.execQuery(text4);
										text4 = string.Concat(new string[]
										{
											"update cheques set propina=0 , propinafoliomovtocaja =0 where numcheque='",
											Tools.NumchequeDelticketLG.ToString(),
											"' and  seriefolio = '",
											Tools.SerieDelTicketLG,
											"'"
										});
										sqlQuery.execQuery(text4);
									}
								}
								sqlDataReader.Close();
								text4 = "Update cheques set efectivo='0.00' , tarjeta='0.00' , vales = '0.00' , otros='0.00'  where folio= '" + text + "'";
								sqlQuery.execQuery(text4);
								try
								{
									foreach (object obj in ((IEnumerable)this.DgvFormasPago.Rows))
									{
										DataGridViewRow dataGridViewRow = (DataGridViewRow)obj;
										bool flag8 = Operators.ConditionalCompareObjectNotEqual(dataGridViewRow.Cells["Importe"].Value, 0.0, false);
										if (flag8)
										{
											string text6 = Conversions.ToString(dataGridViewRow.Cells["Clave"].Value);
											double num5 = Conversions.ToDouble(dataGridViewRow.Cells["Importe"].Value);
											double num6 = Conversions.ToDouble(dataGridViewRow.Cells["Propina"].Value);
											text4 = "SELECT TipodeCambio from formasdepago WHERE idformadepago='" + text6 + "'";
											sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
											bool flag9 = sqlDataReader.Read();
											if (flag9)
											{
												num7 = Conversions.ToDouble(sqlDataReader[0]);
											}
											sqlDataReader.Close();
											text4 = "SELECT idturno from cheques WHERE folio='" + text + "'";
											sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
											bool flag10 = sqlDataReader.Read();
											if (flag10)
											{
												text3 = Conversions.ToString(sqlDataReader[0]);
											}
											sqlDataReader.Close();
											text4 = string.Concat(new string[]
											{
												"INSERT INTO ChequesPagos (folio,idformadepago,importe,propina,tipodecambio,idturno_cierre,procesado,sistema_envio)\r\n                            VALUES\r\n                            ('",
												text.ToString(),
												"','",
												text6.ToString(),
												"','",
												num5.ToString("N2"),
												"','",
												num6.ToString("N2"),
												"','",
												num7.ToString("N2"),
												"','",
												text3,
												"','1','1')"
											});
											sqlQuery.execQuery(text4);
											text4 = string.Concat(new string[]
											{
												"Update cheques set Propina= propina + '",
												num6.ToString("N2"),
												"' WHERE folio= '",
												text,
												"'"
											});
											sqlQuery.execQuery(text4);
											text4 = "SELECT tipo FROM FormasdePago Where idformadepago='" + text6 + "'";
											sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
											bool flag11 = sqlDataReader.Read();
											if (flag11)
											{
												int num8 = Conversions.ToInteger(sqlDataReader[0]);
												bool flag12 = num8 == 1;
												if (flag12)
												{
													text4 = string.Concat(new string[]
													{
														"Update cheques set efectivo='",
														num5.ToString("N2"),
														"' WHERE folio= '",
														text,
														"'"
													});
													sqlQuery.execQuery(text4);
												}
												bool flag13 = num8 == 2;
												if (flag13)
												{
													text4 = string.Concat(new string[]
													{
														"Update cheques set tarjeta='",
														num5.ToString("N2"),
														"' WHERE folio= '",
														text,
														"'"
													});
													sqlQuery.execQuery(text4);
												}
												bool flag14 = num8 == 3;
												if (flag14)
												{
													text4 = string.Concat(new string[]
													{
														"Update cheques set vales='",
														num5.ToString("N2"),
														"' WHERE folio= '",
														text,
														"'"
													});
													sqlQuery.execQuery(text4);
												}
												bool flag15 = num8 == 4;
												if (flag15)
												{
													text4 = string.Concat(new string[]
													{
														"Update cheques set Otros='",
														num5.ToString("N2"),
														"' WHERE folio= '",
														text,
														"'"
													});
													sqlQuery.execQuery(text4);
												}
											}
											sqlDataReader.Close();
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
								Tools.ActualizaFormaPagoCuentas = 1;
								base.Close();
							}
							else
							{
								bool flag16 = (num3 <= 0.0) & (num4 == 0.0);
								if (flag16)
								{
									string text4 = "DELETE FROM ChequesPagos where folio = '" + text + "'";
									sqlQuery.execQuery(text4);
									text4 = "DELETE FROM Cheqdet where foliodet = '" + text + "'";
									sqlQuery.execQuery(text4);
									text4 = string.Concat(new string[]
									{
										"UPDATE CHEQUES SET Descuento ='",
										Tools.DescuentoMia_Renta.ToString("N2"),
										"' where folio = '",
										text,
										"'"
									});
									sqlQuery.execQuery(text4);
									text4 = "SELECT propinafoliomovtocaja FROM cheques WHERE folio='" + text + "'";
									SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
									bool flag17 = sqlDataReader.Read();
									if (flag17)
									{
										string text5 = Conversions.ToString(sqlDataReader[0]);
										bool flag18 = Conversions.ToDouble(text5) != 0.0;
										if (flag18)
										{
											text4 = string.Concat(new string[]
											{
												"Update movtoscaja Set importe = importe - (Select propina from cheques where numcheque ='",
												Tools.NumchequeDelticketLG.ToString(),
												"' and  seriefolio = '",
												Tools.SerieDelTicketLG,
												"') where folio=  '",
												text5,
												"'"
											});
											sqlQuery.execQuery(text4);
											text4 = string.Concat(new string[]
											{
												"update cheques set propina=0 , propinafoliomovtocaja =0 where numcheque='",
												Tools.NumchequeDelticketLG.ToString(),
												"' and  seriefolio = '",
												Tools.SerieDelTicketLG,
												"'"
											});
											sqlQuery.execQuery(text4);
										}
									}
									sqlDataReader.Close();
									text4 = "Update cheques set efectivo='0.00' , tarjeta='0.00' , vales = '0.00' , otros='0.00'  where folio= '" + text + "'";
									sqlQuery.execQuery(text4);
									try
									{
										foreach (object obj2 in ((IEnumerable)this.DgvFormasPago.Rows))
										{
											DataGridViewRow dataGridViewRow2 = (DataGridViewRow)obj2;
											bool flag19 = Operators.ConditionalCompareObjectNotEqual(dataGridViewRow2.Cells["Importe"].Value, 0.0, false);
											if (flag19)
											{
												string text6 = Conversions.ToString(dataGridViewRow2.Cells["Clave"].Value);
												double num5 = Conversions.ToDouble(dataGridViewRow2.Cells["Importe"].Value);
												double num6 = Conversions.ToDouble(dataGridViewRow2.Cells["Propina"].Value);
												text4 = "SELECT TipodeCambio from formasdepago WHERE idformadepago='" + text6 + "'";
												sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
												bool flag20 = sqlDataReader.Read();
												if (flag20)
												{
													num7 = Conversions.ToDouble(sqlDataReader[0]);
												}
												sqlDataReader.Close();
												text4 = "SELECT idturno from cheques WHERE folio='" + text + "'";
												sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
												bool flag21 = sqlDataReader.Read();
												if (flag21)
												{
													text3 = Conversions.ToString(sqlDataReader[0]);
												}
												sqlDataReader.Close();
												text4 = string.Concat(new string[]
												{
													"INSERT INTO ChequesPagos (folio,idformadepago,importe,propina,tipodecambio,idturno_cierre,procesado,sistema_envio)\r\n                            VALUES\r\n                            ('",
													text.ToString(),
													"','",
													text6.ToString(),
													"','",
													num5.ToString("N2"),
													"','",
													num6.ToString("N2"),
													"','",
													num7.ToString("N2"),
													"','",
													text3,
													"','1','1')"
												});
												sqlQuery.execQuery(text4);
												text4 = string.Concat(new string[]
												{
													"Update cheques set Propina= propina + '",
													num6.ToString("N2"),
													"' WHERE folio= '",
													text,
													"'"
												});
												sqlQuery.execQuery(text4);
												text4 = "SELECT tipo FROM FormasdePago Where idformadepago='" + text6 + "'";
												sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
												bool flag22 = sqlDataReader.Read();
												if (flag22)
												{
													int num8 = Conversions.ToInteger(sqlDataReader[0]);
													bool flag23 = num8 == 1;
													if (flag23)
													{
														text4 = string.Concat(new string[]
														{
															"Update cheques set efectivo='",
															num5.ToString("N2"),
															"' WHERE folio= '",
															text,
															"'"
														});
														sqlQuery.execQuery(text4);
													}
													bool flag24 = num8 == 2;
													if (flag24)
													{
														text4 = string.Concat(new string[]
														{
															"Update cheques set tarjeta='",
															num5.ToString("N2"),
															"' WHERE folio= '",
															text,
															"'"
														});
														sqlQuery.execQuery(text4);
													}
													bool flag25 = num8 == 3;
													if (flag25)
													{
														text4 = string.Concat(new string[]
														{
															"Update cheques set vales='",
															num5.ToString("N2"),
															"' WHERE folio= '",
															text,
															"'"
														});
														sqlQuery.execQuery(text4);
													}
													bool flag26 = num8 == 4;
													if (flag26)
													{
														text4 = string.Concat(new string[]
														{
															"Update cheques set Otros='",
															num5.ToString("N2"),
															"' WHERE folio= '",
															text,
															"'"
														});
														sqlQuery.execQuery(text4);
													}
												}
												sqlDataReader.Close();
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
									Tools.ActualizaFormaPagoCuentas = 1;
									base.Close();
								}
							}
						}
					}
				}
			}
			bool flag27 = Operators.CompareString(Tools.ToolsTopipoDelArchivo, "ARCHIVO FISCAL", false) == 0;
			if (flag27)
			{
				bool flag28 = (num3 <= 0.0) & (num4 != 0.0);
				if (flag28)
				{
					Interaction.MsgBox("Captura los IMPORTES de la Cuenta en el listado de Formas de Pago!", MsgBoxStyle.OkOnly, null);
				}
				else
				{
					bool flag29 = num2 < 0.0;
					if (flag29)
					{
						Interaction.MsgBox("El SALDO debe ser igual a 0!", MsgBoxStyle.OkOnly, null);
					}
					else
					{
						bool flag30 = Math.Abs(num4 - num3) > 0.009;
						if (flag30)
						{
							Interaction.MsgBox("La suma de los  IMPORTES de las formas de Pago debe ser igual al TOTAL de la cuenta!", MsgBoxStyle.OkOnly, null);
						}
						else
						{
							bool flag31 = Math.Abs(num4 - num3) <= 0.009;
							if (flag31)
							{
								string text4 = "DELETE FROM ChequesPagosf where folio = '" + text + "'";
								sqlQuery.execQuery(text4);
								text4 = "DELETE FROM Cheqdetf where foliodet = '" + text + "'";
								sqlQuery.execQuery(text4);
								text4 = string.Concat(new string[]
								{
									"UPDATE CHEQUESf SET Descuento ='",
									Tools.DescuentoMia_Renta.ToString("N2"),
									"' where folio = '",
									text,
									"'"
								});
								sqlQuery.execQuery(text4);
								text4 = "SELECT propinafoliomovtocaja FROM chequesf WHERE folio='" + text + "'";
								SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
								bool flag32 = sqlDataReader.Read();
								if (flag32)
								{
									string text5 = Conversions.ToString(sqlDataReader[0]);
									bool flag33 = Conversions.ToDouble(text5) != 0.0;
									if (flag33)
									{
										text4 = string.Concat(new string[]
										{
											"update chequesf set propina=0 , propinafoliomovtocaja =0 where numcheque='",
											Tools.NumchequeDelticketLG.ToString(),
											"' and  seriefolio = '",
											Tools.SerieDelTicketLG,
											"'"
										});
										sqlQuery.execQuery(text4);
									}
								}
								sqlDataReader.Close();
								text4 = "Update chequesf set efectivo='0.00' , tarjeta='0.00' , vales = '0.00' , otros='0.00'  where folio= '" + text + "'";
								sqlQuery.execQuery(text4);
								try
								{
									foreach (object obj3 in ((IEnumerable)this.DgvFormasPago.Rows))
									{
										DataGridViewRow dataGridViewRow3 = (DataGridViewRow)obj3;
										bool flag34 = Operators.ConditionalCompareObjectNotEqual(dataGridViewRow3.Cells["Importe"].Value, 0.0, false);
										if (flag34)
										{
											string text6 = Conversions.ToString(dataGridViewRow3.Cells["Clave"].Value);
											double num5 = Conversions.ToDouble(dataGridViewRow3.Cells["Importe"].Value);
											double num6 = Conversions.ToDouble(dataGridViewRow3.Cells["Propina"].Value);
											text4 = "SELECT TipodeCambio from formasdepago WHERE idformadepago='" + text6 + "'";
											sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
											bool flag35 = sqlDataReader.Read();
											if (flag35)
											{
												num7 = Conversions.ToDouble(sqlDataReader[0]);
											}
											sqlDataReader.Close();
											text4 = "SELECT idturno from chequesf WHERE folio='" + text + "'";
											sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
											bool flag36 = sqlDataReader.Read();
											if (flag36)
											{
												text3 = Conversions.ToString(sqlDataReader[0]);
											}
											sqlDataReader.Close();
											text4 = string.Concat(new string[]
											{
												"INSERT INTO ChequesPagosf (folio,idformadepago,importe,propina,tipodecambio,idturno_cierre,procesado,sistema_envio)\r\n                            VALUES\r\n                            ('",
												text.ToString(),
												"','",
												text6.ToString(),
												"','",
												num5.ToString("N2"),
												"','",
												num6.ToString("N2"),
												"','",
												num7.ToString("N2"),
												"','",
												text3,
												"','1','1')"
											});
											sqlQuery.execQuery(text4);
											text4 = string.Concat(new string[]
											{
												"Update chequesf set Propina= propina + '",
												num6.ToString("N2"),
												"' WHERE folio= '",
												text,
												"'"
											});
											sqlQuery.execQuery(text4);
											text4 = "SELECT tipo FROM FormasdePago Where idformadepago='" + text6 + "'";
											sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
											bool flag37 = sqlDataReader.Read();
											if (flag37)
											{
												int num8 = Conversions.ToInteger(sqlDataReader[0]);
												bool flag38 = num8 == 1;
												if (flag38)
												{
													text4 = string.Concat(new string[]
													{
														"Update chequesf set efectivo='",
														num5.ToString("N2"),
														"' WHERE folio= '",
														text,
														"'"
													});
													sqlQuery.execQuery(text4);
												}
												bool flag39 = num8 == 2;
												if (flag39)
												{
													text4 = string.Concat(new string[]
													{
														"Update chequesf set tarjeta='",
														num5.ToString("N2"),
														"' WHERE folio= '",
														text,
														"'"
													});
													sqlQuery.execQuery(text4);
												}
												bool flag40 = num8 == 3;
												if (flag40)
												{
													text4 = string.Concat(new string[]
													{
														"Update chequesf set vales='",
														num5.ToString("N2"),
														"' WHERE folio= '",
														text,
														"'"
													});
													sqlQuery.execQuery(text4);
												}
												bool flag41 = num8 == 4;
												if (flag41)
												{
													text4 = string.Concat(new string[]
													{
														"Update chequesf set Otros='",
														num5.ToString("N2"),
														"' WHERE folio= '",
														text,
														"'"
													});
													sqlQuery.execQuery(text4);
												}
											}
											sqlDataReader.Close();
										}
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
								Tools.ActualizaFormaPagoCuentas = 1;
								base.Close();
							}
							else
							{
								bool flag42 = (num3 <= 0.0) & (num4 == 0.0);
								if (flag42)
								{
									string text4 = "DELETE FROM ChequesPagosf where folio = '" + text + "'";
									sqlQuery.execQuery(text4);
									text4 = "DELETE FROM Cheqdetf where foliodet = '" + text + "'";
									sqlQuery.execQuery(text4);
									text4 = string.Concat(new string[]
									{
										"UPDATE CHEQUESf SET Descuento ='",
										Tools.DescuentoMia_Renta.ToString("N2"),
										"' where folio = '",
										text,
										"'"
									});
									sqlQuery.execQuery(text4);
									text4 = "SELECT propinafoliomovtocaja FROM chequesf WHERE folio='" + text + "'";
									SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
									bool flag43 = sqlDataReader.Read();
									if (flag43)
									{
										string text5 = Conversions.ToString(sqlDataReader[0]);
										bool flag44 = Conversions.ToDouble(text5) != 0.0;
										if (flag44)
										{
											text4 = string.Concat(new string[]
											{
												"update chequesf set propina=0 , propinafoliomovtocaja =0 where numcheque='",
												Tools.NumchequeDelticketLG.ToString(),
												"' and  seriefolio = '",
												Tools.SerieDelTicketLG,
												"'"
											});
											sqlQuery.execQuery(text4);
										}
									}
									sqlDataReader.Close();
									text4 = "Update chequesf set efectivo='0.00' , tarjeta='0.00' , vales = '0.00' , otros='0.00'  where folio= '" + text + "'";
									sqlQuery.execQuery(text4);
									try
									{
										foreach (object obj4 in ((IEnumerable)this.DgvFormasPago.Rows))
										{
											DataGridViewRow dataGridViewRow4 = (DataGridViewRow)obj4;
											bool flag45 = Operators.ConditionalCompareObjectNotEqual(dataGridViewRow4.Cells["Importe"].Value, 0.0, false);
											if (flag45)
											{
												string text6 = Conversions.ToString(dataGridViewRow4.Cells["Clave"].Value);
												double num5 = Conversions.ToDouble(dataGridViewRow4.Cells["Importe"].Value);
												double num6 = Conversions.ToDouble(dataGridViewRow4.Cells["Propina"].Value);
												text4 = "SELECT TipodeCambio from formasdepago WHERE idformadepago='" + text6 + "'";
												sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
												bool flag46 = sqlDataReader.Read();
												if (flag46)
												{
													num7 = Conversions.ToDouble(sqlDataReader[0]);
												}
												sqlDataReader.Close();
												text4 = "SELECT idturno from chequesf WHERE folio='" + text + "'";
												sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
												bool flag47 = sqlDataReader.Read();
												if (flag47)
												{
													text3 = Conversions.ToString(sqlDataReader[0]);
												}
												sqlDataReader.Close();
												text4 = string.Concat(new string[]
												{
													"INSERT INTO ChequesPagosf (folio,idformadepago,importe,propina,tipodecambio,idturno_cierre,procesado,sistema_envio)\r\n                            VALUES\r\n                            ('",
													text.ToString(),
													"','",
													text6.ToString(),
													"','",
													num5.ToString("N2"),
													"','",
													num6.ToString("N2"),
													"','",
													num7.ToString("N2"),
													"','",
													text3,
													"','1','1')"
												});
												sqlQuery.execQuery(text4);
												text4 = string.Concat(new string[]
												{
													"Update chequesf set Propina= propina + '",
													num6.ToString("N2"),
													"' WHERE folio= '",
													text,
													"'"
												});
												sqlQuery.execQuery(text4);
												text4 = "SELECT tipo FROM FormasdePago Where idformadepago='" + text6 + "'";
												sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
												bool flag48 = sqlDataReader.Read();
												if (flag48)
												{
													int num8 = Conversions.ToInteger(sqlDataReader[0]);
													bool flag49 = num8 == 1;
													if (flag49)
													{
														text4 = string.Concat(new string[]
														{
															"Update chequesf set efectivo='",
															num5.ToString("N2"),
															"' WHERE folio= '",
															text,
															"'"
														});
														sqlQuery.execQuery(text4);
													}
													bool flag50 = num8 == 2;
													if (flag50)
													{
														text4 = string.Concat(new string[]
														{
															"Update chequesf set tarjeta='",
															num5.ToString("N2"),
															"' WHERE folio= '",
															text,
															"'"
														});
														sqlQuery.execQuery(text4);
													}
													bool flag51 = num8 == 3;
													if (flag51)
													{
														text4 = string.Concat(new string[]
														{
															"Update chequesf set vales='",
															num5.ToString("N2"),
															"' WHERE folio= '",
															text,
															"'"
														});
														sqlQuery.execQuery(text4);
													}
													bool flag52 = num8 == 4;
													if (flag52)
													{
														text4 = string.Concat(new string[]
														{
															"Update chequesf set Otros='",
															num5.ToString("N2"),
															"' WHERE folio= '",
															text,
															"'"
														});
														sqlQuery.execQuery(text4);
													}
												}
												sqlDataReader.Close();
											}
										}
									}
									finally
									{
										IEnumerator enumerator4 = default(IEnumerator);
										if (enumerator4 is IDisposable)
										{
											(enumerator4 as IDisposable).Dispose();
										}
									}
									Tools.ActualizaFormaPagoCuentas = 1;
									base.Close();
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x0600009E RID: 158 RVA: 0x000024AE File Offset: 0x000008AE
		private void PictureBox3_Click(object sender, EventArgs e)
		{
			Tools.ActualizaFormaPagoCuentas = 0;
			base.Close();
		}

		// Token: 0x0600009F RID: 159 RVA: 0x000020A9 File Offset: 0x000004A9
		private void DgvFormasPago_Validating(object sender, CancelEventArgs e)
		{
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x00012B74 File Offset: 0x00010F74
		private void DgvFormasPago_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
		{
			bool flag = Operators.CompareString(this.DgvFormasPago.Columns[e.ColumnIndex].Name, "Importe", false) == 0;
			if (flag)
			{
				bool flag2 = string.IsNullOrEmpty(e.FormattedValue.ToString());
				if (flag2)
				{
					Interaction.MsgBox("El importe no puede quedar vacio!", MsgBoxStyle.OkOnly, null);
					e.Cancel = true;
					return;
				}
				e.Cancel = false;
			}
			bool flag3 = Operators.CompareString(this.DgvFormasPago.Columns[e.ColumnIndex].Name, "Propina", false) == 0;
			if (flag3)
			{
				bool flag4 = string.IsNullOrEmpty(e.FormattedValue.ToString());
				if (flag4)
				{
					Interaction.MsgBox("La Propina no puede quedar vacia!", MsgBoxStyle.OkOnly, null);
					e.Cancel = true;
					return;
				}
				e.Cancel = false;
			}
			bool flag5 = e.ColumnIndex == 2;
			if (flag5)
			{
				bool flag6 = !Versioned.IsNumeric(e.FormattedValue.ToString());
				if (flag6)
				{
					MessageBox.Show("El importe debe ser un número.");
					this.DgvFormasPago.Rows[e.RowIndex].Cells[e.ColumnIndex].Value = 1;
					e.Cancel = true;
					return;
				}
				e.Cancel = false;
			}
			bool flag7 = e.ColumnIndex == 2;
			if (flag7)
			{
				bool flag8 = Operators.ConditionalCompareObjectLess(e.FormattedValue, 0, false);
				if (flag8)
				{
					Interaction.MsgBox("Valor invalido columna : Importe - Ingresa un valor igual o  mayor a 0!", MsgBoxStyle.OkOnly, null);
					e.Cancel = true;
					return;
				}
			}
			bool flag9 = e.ColumnIndex == 3;
			if (flag9)
			{
				bool flag10 = !Versioned.IsNumeric(e.FormattedValue.ToString());
				if (flag10)
				{
					MessageBox.Show("La propina debe ser un número.");
					this.DgvFormasPago.Rows[e.RowIndex].Cells[e.ColumnIndex].Value = 1;
					e.Cancel = true;
					return;
				}
				e.Cancel = false;
			}
			bool flag11 = e.ColumnIndex == 3;
			if (flag11)
			{
				bool flag12 = Operators.ConditionalCompareObjectLess(e.FormattedValue, 0, false);
				if (flag12)
				{
					Interaction.MsgBox("Valor invalido columna : Propina - Ingresa un valor igual o  mayor a 0!", MsgBoxStyle.OkOnly, null);
					e.Cancel = true;
				}
			}
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x00012DD0 File Offset: 0x000111D0
		private void DgvFormasPago_CellEndEdit(object sender, DataGridViewCellEventArgs e)
		{
			double num = 0.0;
			double num2 = 0.0;
			try
			{
				bool flag = this.DgvFormasPago[2, e.RowIndex].Value != null;
				if (flag)
				{
					num = Conversions.ToDouble(this.DgvFormasPago[2, e.RowIndex].Value);
				}
			}
			catch (Exception ex)
			{
				return;
			}
			try
			{
				bool flag2 = this.DgvFormasPago[3, e.RowIndex].Value != null;
				if (flag2)
				{
					num2 = Conversions.ToDouble(this.DgvFormasPago[3, e.RowIndex].Value);
				}
			}
			catch (Exception ex2)
			{
				return;
			}
			double num3 = num + num2;
			double num4 = Conversions.ToDouble(Math.Round(num3).ToString("N2"));
			this.DgvFormasPago[4, e.RowIndex].Value = num4.ToString("N2");
			try
			{
				foreach (object obj in ((IEnumerable)this.DgvFormasPago.Rows))
				{
					DataGridViewRow dataGridViewRow = (DataGridViewRow)obj;
					double num5 = default(double);
					num5 = Conversions.ToDouble(Operators.AddObject(num5, dataGridViewRow.Cells["Propina"].Value));
					double num6 = default(double);
					num6 = Conversions.ToDouble(Operators.AddObject(num6, dataGridViewRow.Cells["Importe"].Value));
					this.txtPropia.Text = num5.ToString("N2");
					this.txtSaldoFinal.Text = num6.ToString("N2");
					double num7 = Conversions.ToDouble(this.txtConsumo.Text);
					double num8 = Conversions.ToDouble((num7 - num6).ToString("N2"));
					this.txtSaldoPendiente.Text = num8.ToString("N2");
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
	}
}






