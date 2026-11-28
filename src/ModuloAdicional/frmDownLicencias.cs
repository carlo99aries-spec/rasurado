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
using MySqlConnector;

namespace ModuloAdicional
{
	// Token: 0x02000014 RID: 20
	[DesignerGenerated]
	public partial class frmDownLicencias : Form
	{
		// Token: 0x060003BD RID: 957 RVA: 0x00003D12 File Offset: 0x00002112
		public frmDownLicencias()
		{
			base.Load += this.frmDownLicencias_Load;
			this.InitializeComponent();
			Theme.Apply(this);
		}

		// Token: 0x17000182 RID: 386
		// (get) Token: 0x060003C0 RID: 960 RVA: 0x00003D32 File Offset: 0x00002132
		// (set) Token: 0x060003C1 RID: 961 RVA: 0x00003D3C File Offset: 0x0000213C
		private Panel _Panel1;
		internal virtual Panel Panel1
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000183 RID: 387
		// (get) Token: 0x060003C2 RID: 962 RVA: 0x00003D45 File Offset: 0x00002145
		// (set) Token: 0x060003C3 RID: 963 RVA: 0x00003D4F File Offset: 0x0000214F
		private Label _Label1;
		internal virtual Label Label1
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000184 RID: 388
		// (get) Token: 0x060003C4 RID: 964 RVA: 0x00003D58 File Offset: 0x00002158
		// (set) Token: 0x060003C5 RID: 965 RVA: 0x00003D62 File Offset: 0x00002162
		private Panel _Panel2;
		internal virtual Panel Panel2
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000185 RID: 389
		// (get) Token: 0x060003C6 RID: 966 RVA: 0x00003D6B File Offset: 0x0000216B
		// (set) Token: 0x060003C7 RID: 967 RVA: 0x00003D75 File Offset: 0x00002175
		private DataGridView _dgvNotas;
		internal virtual DataGridView dgvNotas
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000186 RID: 390
		// (get) Token: 0x060003C8 RID: 968 RVA: 0x00003D7E File Offset: 0x0000217E
		// (set) Token: 0x060003C9 RID: 969 RVA: 0x00003D88 File Offset: 0x00002188
		private Panel _Panel3;
		internal virtual Panel Panel3
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000187 RID: 391
		// (get) Token: 0x060003CA RID: 970 RVA: 0x00003D91 File Offset: 0x00002191
		// (set) Token: 0x060003CB RID: 971 RVA: 0x000309AC File Offset: 0x0002EDAC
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

		// Token: 0x17000188 RID: 392
		// (get) Token: 0x060003CC RID: 972 RVA: 0x00003D9B File Offset: 0x0000219B
		// (set) Token: 0x060003CD RID: 973 RVA: 0x000309F0 File Offset: 0x0002EDF0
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

		// Token: 0x17000189 RID: 393
		// (get) Token: 0x060003CE RID: 974 RVA: 0x00003DA5 File Offset: 0x000021A5
		// (set) Token: 0x060003CF RID: 975 RVA: 0x00003DAF File Offset: 0x000021AF
		private Timer _Timer1;
		internal virtual Timer Timer1
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700018A RID: 394
		// (get) Token: 0x060003D0 RID: 976 RVA: 0x00003DB8 File Offset: 0x000021B8
		// (set) Token: 0x060003D1 RID: 977 RVA: 0x00003DC2 File Offset: 0x000021C2
		private Label _lblfechahoy;
		internal virtual Label lblfechahoy
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x060003D2 RID: 978 RVA: 0x00030A34 File Offset: 0x0002EE34
		private void frmDownLicencias_Load(object sender, EventArgs e)
		{
			DateTime now = DateTime.Now;
			this.lblfechahoy.Text = now.ToString("yyyy-MM-dd HH:mm:ss");
			this.iniciaGridLicencias();
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			string text = "Select ai from h";
			SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
			bool flag = sqlDataReader.Read();
			if (flag)
			{
				this.Codigo_Empresa = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
			}
			try
			{
				this.strMySqlConnection = "Server=179.197.87.25;Port=3306;Database=modlic_priv;User ID=modlic_app;Password=QTfioHRIRolnsrFWsiQ1pahm;SslMode=None;";
				this.MySqlConRemoto = new MySqlConnection(this.strMySqlConnection);
				this.MySqlCmdRemoto = this.MySqlConRemoto.CreateCommand();
				this.MySqlConRemoto.Open();
				this.MySqlCmdRemoto.CommandText = "select * from Licencias";
				this.MySqlDRremoto = this.MySqlCmdRemoto.ExecuteReader();
				this.MySqlDRremoto.Read();
				this.MySqlDRremoto.Close();
				this.MySqlCmdRemoto.CommandText = "select idEmpresa , a, b, c, Status  from Licencias where idEmpresa='" + this.Codigo_Empresa + "'";
				this.MySqlDRremoto = this.MySqlCmdRemoto.ExecuteReader();
				bool hasRows = this.MySqlDRremoto.HasRows;
				if (hasRows)
				{
					while (this.MySqlDRremoto.Read())
					{
						string text2 = this.MySqlDRremoto[0].ToString();
						string text3 = this.MySqlDRremoto[1].ToString();
						string text4 = this.MySqlDRremoto[2].ToString();
						string text5 = this.MySqlDRremoto[3].ToString();
						string text6 = this.MySqlDRremoto[4].ToString();
						bool flag2 = Operators.CompareString(text6, "3", false) == 0;
						if (flag2)
						{
							text6 = "PENDIENTE";
						}
						bool flag3 = Operators.CompareString(text6, "0", false) == 0;
						if (flag3)
						{
							text6 = "CANCELADO";
						}
						this.dgvNotas.Rows.Add(new object[] { text2, text4, text5, text6, text3 });
					}
				}
				this.MySqlDRremoto.Close();
				this.dgvNotas.ClearSelection();
				this.Button1.PerformClick();
			}
			catch (Exception ex)
			{
				Interaction.MsgBox("No existe conexion con el Servidor Web , revisa tu conexion a internet!", MsgBoxStyle.OkOnly, null);
			}
		}

		// Token: 0x060003D3 RID: 979 RVA: 0x00030CAC File Offset: 0x0002F0AC
		private void iniciaGridLicencias()
		{
			this.dgvNotas.Rows.Clear();
			this.dgvNotas.ColumnCount = 5;
			this.dgvNotas.Columns[0].Name = "Empresa";
			this.dgvNotas.Columns[0].Visible = true;
			this.dgvNotas.Columns[0].Width = 80;
			this.dgvNotas.Columns[1].Name = "Año";
			this.dgvNotas.Columns[1].Width = 70;
			this.dgvNotas.Columns[2].Name = "Mes";
			this.dgvNotas.Columns[2].Width = 70;
			this.dgvNotas.Columns[3].Name = "Estado";
			this.dgvNotas.Columns[3].Width = 80;
			this.dgvNotas.Columns[4].Name = "Licencia";
			this.dgvNotas.Columns[4].Width = 306;
			this.DoubleBufferedASD(this.dgvNotas, true);
		}

		// Token: 0x060003D4 RID: 980 RVA: 0x00010F50 File Offset: 0x0000F350
		public void DoubleBufferedASD(DataGridView dgv, bool setting)
		{
			Type type = dgv.GetType();
			PropertyInfo property = type.GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic);
			property.SetValue(dgv, setting, null);
		}

		// Token: 0x060003D5 RID: 981 RVA: 0x00030E0C File Offset: 0x0002F20C
		private void Button1_Click(object sender, EventArgs e)
		{
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			try
			{
				this.strMySqlConnection = "Server=179.197.87.25;Port=3306;Database=modlic_priv;User ID=modlic_app;Password=QTfioHRIRolnsrFWsiQ1pahm;SslMode=None;";
				this.MySqlConRemoto = new MySqlConnection(this.strMySqlConnection);
				this.MySqlCmdRemoto = this.MySqlConRemoto.CreateCommand();
				this.MySqlConRemoto.Open();
			}
			catch (Exception ex)
			{
				Interaction.MsgBox("No existe conexion con el Servidor Web , revisa tu conexion a internet!", MsgBoxStyle.OkOnly, null);
			}
			try
			{
				foreach (object obj in ((IEnumerable)this.dgvNotas.Rows))
				{
					DataGridViewRow dataGridViewRow = (DataGridViewRow)obj;
					bool flag = Operators.ConditionalCompareObjectEqual(dataGridViewRow.Cells["Estado"].Value, "PENDIENTE", false);
					if (flag)
					{
						string text = Conversions.ToString(dataGridViewRow.Cells["Licencia"].Value);
						string text2 = Conversions.ToString(dataGridViewRow.Cells["Año"].Value);
						string text3 = Conversions.ToString(dataGridViewRow.Cells["Mes"].Value);
						string text4 = "select * from G where a = '" + text.ToString() + "'";
						SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text4);
						bool hasRows = sqlDataReader.HasRows;
						if (hasRows)
						{
							text4 = string.Concat(new string[]
							{
								"UPDATE G SET a = '",
								text.ToString(),
								"' WHERE b='",
								text2.ToString(),
								"' and c = '",
								text3.ToString(),
								"'"
							});
							sqlQuery_Conn.execQuery_conn(text4);
							try
							{
								this.MySqlCmdRemoto.CommandText = string.Concat(new string[]
								{
									"UPDATE Licencias Set Status=1 , Fecha_Descarga='",
									this.lblfechahoy.Text,
									"' WHERE  idEmpresa ='",
									this.Codigo_Empresa.ToString(),
									"' AND a='",
									text.ToString(),
									"' AND b='",
									text2.ToString(),
									"' and c = '",
									text3.ToString(),
									"' "
								});
								this.MySqlCmdRemoto.ExecuteNonQuery();
							}
							catch (Exception ex2)
							{
								Interaction.MsgBox("No existe conexion con el Servidor Web , revisa tu conexion a internet!", MsgBoxStyle.OkOnly, null);
							}
						}
						else
						{
							text4 = string.Concat(new string[]
							{
								"INSERT INTO G (a,b,c) values ('",
								text.ToString(),
								"' , '",
								text2.ToString(),
								"' , '",
								text3.ToString(),
								"')"
							});
							sqlQuery_Conn.execQuery_conn(text4);
							try
							{
								this.MySqlCmdRemoto.CommandText = string.Concat(new string[]
								{
									"UPDATE Licencias Set Status=1 , Fecha_Descarga='",
									this.lblfechahoy.Text,
									"' WHERE  idEmpresa ='",
									this.Codigo_Empresa.ToString(),
									"' AND a='",
									text.ToString(),
									"' AND b='",
									text2.ToString(),
									"' and c = '",
									text3.ToString(),
									"' "
								});
								this.MySqlCmdRemoto.ExecuteNonQuery();
							}
							catch (Exception ex3)
							{
								Interaction.MsgBox("No existe conexion con el Servidor Web , revisa tu conexion a internet!", MsgBoxStyle.OkOnly, null);
							}
						}
						sqlDataReader.Close();
					}
					bool flag2 = Operators.ConditionalCompareObjectEqual(dataGridViewRow.Cells["Estado"].Value, "CANCELADO", false);
					if (flag2)
					{
						string text = Conversions.ToString(dataGridViewRow.Cells["Licencia"].Value);
						string text2 = Conversions.ToString(dataGridViewRow.Cells["Año"].Value);
						string text3 = Conversions.ToString(dataGridViewRow.Cells["Mes"].Value);
						string text4 = string.Concat(new string[]
						{
							"DELETE FROM G where a = '",
							text.ToString(),
							"' and b='",
							text2.ToString(),
							"' and c='",
							text3.ToString(),
							"'"
						});
						sqlQuery_Conn.execQuery_conn(text4);
						try
						{
							this.MySqlCmdRemoto.CommandText = string.Concat(new string[]
							{
								"UPDATE Licencias Set Status=4 , Fecha_Cancela='",
								this.lblfechahoy.Text,
								"' WHERE  idEmpresa ='",
								this.Codigo_Empresa.ToString(),
								"' AND a='",
								text.ToString(),
								"' AND b='",
								text2.ToString(),
								"' and c = '",
								text3.ToString(),
								"' "
							});
							this.MySqlCmdRemoto.ExecuteNonQuery();
						}
						catch (Exception ex4)
						{
							Interaction.MsgBox("No existe conexion con el Servidor Web , revisa tu conexion a internet!", MsgBoxStyle.OkOnly, null);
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
			Interaction.MsgBox("Licencias descargadas correctamente!", MsgBoxStyle.OkOnly, null);
			base.Close();
		}

		// Token: 0x060003D6 RID: 982 RVA: 0x00003CCD File Offset: 0x000020CD
		private void PictureBox1_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x040001B4 RID: 436
		private string Codigo_Empresa;

		// Token: 0x040001B5 RID: 437
		private int iNumEmp;

		// Token: 0x040001B6 RID: 438
		private string strVersionDB;

		// Token: 0x040001B7 RID: 439
		private string strMySqlConnection;

		// Token: 0x040001B8 RID: 440
		private string strSqlConnection;

		// Token: 0x040001B9 RID: 441
		private string strServerName;

		// Token: 0x040001BA RID: 442
		private MySqlConnection MySqlConRemoto;

		// Token: 0x040001BB RID: 443
		private MySqlCommand MySqlCmdRemoto;

		// Token: 0x040001BC RID: 444
		private MySqlDataReader MySqlDRremoto;

		// Token: 0x040001BD RID: 445
		private SqlConnection SqlConLocal;

		// Token: 0x040001BE RID: 446
		private SqlCommand SqlCmdLocal;

		// Token: 0x040001BF RID: 447
		private SqlDataReader SqlDRlocal;
	}
}






