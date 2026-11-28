using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Microsoft.VisualBasic.FileIO;
using ModuloAdicional.My;

namespace ModuloAdicional
{
	// Token: 0x02000017 RID: 23
	[DesignerGenerated]
	public partial class frmElegirEmpresa : Form
	{
		// Token: 0x060004F5 RID: 1269 RVA: 0x00004604 File Offset: 0x00002A04
		public frmElegirEmpresa()
		{
			base.Load += this.frmElegirEmpresa_Load;
			this.NumeroDeFilaSeleccionadaParaEliminar = 0;
			this.InitializeComponent();
			Theme.Apply(this, true);
			this.Text = "MantenimientoV";
			// --- Rediseño moderno (modo oscuro) ---
			try
			{
				this.StartPosition = FormStartPosition.CenterScreen;
				this.ClientSize = new System.Drawing.Size(760, 470);
				this.Panel1.Height = 78;
				this.Label1.AutoSize = true;
				this.Label1.Text = "Seleccionar empresa";
				this.Label1.Font = new System.Drawing.Font(Theme.Fuente, 17f, System.Drawing.FontStyle.Bold);
				this.Label1.ForeColor = Theme.Texto;
				this.Label1.Location = new System.Drawing.Point(24, 16);
				System.Windows.Forms.Label sub = new System.Windows.Forms.Label();
				sub.Text = "Elige una configuración para continuar";
				sub.AutoSize = true;
				sub.ForeColor = Theme.Muted;
				sub.BackColor = System.Drawing.Color.Transparent;
				sub.Font = new System.Drawing.Font(Theme.Fuente, 9.75f);
				sub.Location = new System.Drawing.Point(26, 47);
				this.Panel1.Controls.Add(sub); sub.BringToFront();
				System.Windows.Forms.Label vacio = new System.Windows.Forms.Label();
				vacio.Text = "No hay empresas configuradas.\r\nUsa \u201CNueva empresa\u201D para agregar una.";
				vacio.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
				vacio.ForeColor = Theme.Muted;
				vacio.BackColor = System.Drawing.Color.Transparent;
				vacio.Font = new System.Drawing.Font(Theme.Fuente, 11.25f);
				vacio.Dock = System.Windows.Forms.DockStyle.Fill;
				this.Panel3.Controls.Add(vacio); vacio.BringToFront();
				this.Button4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
				this.Button4.FlatAppearance.BorderSize = 0;
				this.Button4.BackColor = Theme.Peligro;
				this.Button4.ForeColor = System.Drawing.Color.White;
				this.Button4.FlatAppearance.MouseOverBackColor = Theme.PeligroHover;
				System.Action refrescar = delegate { try { vacio.Visible = (this.dgvnotas.Rows.Count == 0); } catch { } };
				this.dgvnotas.RowsAdded += delegate { refrescar(); };
				this.dgvnotas.RowsRemoved += delegate { refrescar(); };
				this.Shown += delegate { refrescar(); };
				refrescar();
			}
			catch { }
		}

		// Token: 0x170001FE RID: 510
		// (get) Token: 0x060004F8 RID: 1272 RVA: 0x0000462E File Offset: 0x00002A2E
		// (set) Token: 0x060004F9 RID: 1273 RVA: 0x00004638 File Offset: 0x00002A38
		private Panel _Panel1;
		internal virtual Panel Panel1
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170001FF RID: 511
		// (get) Token: 0x060004FA RID: 1274 RVA: 0x00004641 File Offset: 0x00002A41
		// (set) Token: 0x060004FB RID: 1275 RVA: 0x0000464B File Offset: 0x00002A4B
		private Label _Label1;
		internal virtual Label Label1
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000200 RID: 512
		// (get) Token: 0x060004FC RID: 1276 RVA: 0x00004654 File Offset: 0x00002A54
		// (set) Token: 0x060004FD RID: 1277 RVA: 0x0000465E File Offset: 0x00002A5E
		private Panel _Panel2;
		internal virtual Panel Panel2
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000201 RID: 513
		// (get) Token: 0x060004FE RID: 1278 RVA: 0x00004667 File Offset: 0x00002A67
		// (set) Token: 0x060004FF RID: 1279 RVA: 0x00040628 File Offset: 0x0003EA28
		private Button _btnEliminarEmpresa;
		internal virtual Button btnEliminarEmpresa
		{
			[CompilerGenerated]
			get
			{
				return this._btnEliminarEmpresa;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.btnEliminarEmpresa_Click);
				Button button = this._btnEliminarEmpresa;
				if (button != null)
				{
					button.Click -= eventHandler;
				}
				this._btnEliminarEmpresa = value;
				button = this._btnEliminarEmpresa;
				if (button != null)
				{
					button.Click += eventHandler;
				}
			}
		}

		// Token: 0x17000202 RID: 514
		// (get) Token: 0x06000500 RID: 1280 RVA: 0x00004671 File Offset: 0x00002A71
		// (set) Token: 0x06000501 RID: 1281 RVA: 0x0004066C File Offset: 0x0003EA6C
		private Button _Button2;
		internal virtual Button Button2
		{
			[CompilerGenerated]
			get
			{
				return this._Button2;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.Button2_Click);
				Button button = this._Button2;
				if (button != null)
				{
					button.Click -= eventHandler;
				}
				this._Button2 = value;
				button = this._Button2;
				if (button != null)
				{
					button.Click += eventHandler;
				}
			}
		}

		// Token: 0x17000203 RID: 515
		// (get) Token: 0x06000502 RID: 1282 RVA: 0x0000467B File Offset: 0x00002A7B
		// (set) Token: 0x06000503 RID: 1283 RVA: 0x000406B0 File Offset: 0x0003EAB0
		private Button _btnNuevaEmpresa;
		internal virtual Button btnNuevaEmpresa
		{
			[CompilerGenerated]
			get
			{
				return this._btnNuevaEmpresa;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.Button1_Click);
				Button button = this._btnNuevaEmpresa;
				if (button != null)
				{
					button.Click -= eventHandler;
				}
				this._btnNuevaEmpresa = value;
				button = this._btnNuevaEmpresa;
				if (button != null)
				{
					button.Click += eventHandler;
				}
			}
		}

		// Token: 0x17000204 RID: 516
		// (get) Token: 0x06000504 RID: 1284 RVA: 0x00004685 File Offset: 0x00002A85
		// (set) Token: 0x06000505 RID: 1285 RVA: 0x0000468F File Offset: 0x00002A8F
		private Panel _Panel3;
		internal virtual Panel Panel3
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000205 RID: 517
		// (get) Token: 0x06000506 RID: 1286 RVA: 0x00004698 File Offset: 0x00002A98
		// (set) Token: 0x06000507 RID: 1287 RVA: 0x000406F4 File Offset: 0x0003EAF4
		private DataGridView _dgvnotas;
		internal virtual DataGridView dgvnotas
		{
			[CompilerGenerated]
			get
			{
				return this._dgvnotas;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				DataGridViewCellEventHandler dataGridViewCellEventHandler = new DataGridViewCellEventHandler(this.dgvnotas_CellContentClick);
				DataGridViewCellEventHandler dataGridViewCellEventHandler2 = new DataGridViewCellEventHandler(this.dgvnotas_CellClick);
				DataGridView dataGridView = this._dgvnotas;
				if (dataGridView != null)
				{
					dataGridView.CellContentClick -= dataGridViewCellEventHandler;
					dataGridView.CellClick -= dataGridViewCellEventHandler2;
				}
				this._dgvnotas = value;
				dataGridView = this._dgvnotas;
				if (dataGridView != null)
				{
					dataGridView.CellContentClick += dataGridViewCellEventHandler;
					dataGridView.CellClick += dataGridViewCellEventHandler2;
				}
			}
		}

		// Token: 0x17000206 RID: 518
		// (get) Token: 0x06000508 RID: 1288 RVA: 0x000046A2 File Offset: 0x00002AA2
		// (set) Token: 0x06000509 RID: 1289 RVA: 0x000046AC File Offset: 0x00002AAC
		private Label _lblcadenamodulo;
		internal virtual Label lblcadenamodulo
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000207 RID: 519
		// (get) Token: 0x0600050A RID: 1290 RVA: 0x000046B5 File Offset: 0x00002AB5
		// (set) Token: 0x0600050B RID: 1291 RVA: 0x000046BF File Offset: 0x00002ABF
		private Label _lblempresa1;
		internal virtual Label lblempresa1
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000208 RID: 520
		// (get) Token: 0x0600050C RID: 1292 RVA: 0x000046C8 File Offset: 0x00002AC8
		// (set) Token: 0x0600050D RID: 1293 RVA: 0x000046D2 File Offset: 0x00002AD2
		private ListBox _ListBox1;
		internal virtual ListBox ListBox1
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000209 RID: 521
		// (get) Token: 0x0600050E RID: 1294 RVA: 0x000046DB File Offset: 0x00002ADB
		// (set) Token: 0x0600050F RID: 1295 RVA: 0x000046E5 File Offset: 0x00002AE5
		private Label _lbltotal;
		internal virtual Label lbltotal
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700020A RID: 522
		// (get) Token: 0x06000510 RID: 1296 RVA: 0x000046EE File Offset: 0x00002AEE
		// (set) Token: 0x06000511 RID: 1297 RVA: 0x000046F8 File Offset: 0x00002AF8
		private Label _lblnombrearchivo;
		internal virtual Label lblnombrearchivo
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700020B RID: 523
		// (get) Token: 0x06000512 RID: 1298 RVA: 0x00004701 File Offset: 0x00002B01
		// (set) Token: 0x06000513 RID: 1299 RVA: 0x00040754 File Offset: 0x0003EB54
		private Button _Button4;
		internal virtual Button Button4
		{
			[CompilerGenerated]
			get
			{
				return this._Button4;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.Button4_Click);
				Button button = this._Button4;
				if (button != null)
				{
					button.Click -= eventHandler;
				}
				this._Button4 = value;
				button = this._Button4;
				if (button != null)
				{
					button.Click += eventHandler;
				}
			}
		}

		// Token: 0x1700020C RID: 524
		// (get) Token: 0x06000514 RID: 1300 RVA: 0x0000470B File Offset: 0x00002B0B
		// (set) Token: 0x06000515 RID: 1301 RVA: 0x00004715 File Offset: 0x00002B15
		private Label _lblfilaseleccionada;
		internal virtual Label lblfilaseleccionada
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700020D RID: 525
		// (get) Token: 0x06000516 RID: 1302 RVA: 0x0000471E File Offset: 0x00002B1E
		// (set) Token: 0x06000517 RID: 1303 RVA: 0x00004728 File Offset: 0x00002B28
		private PictureBox _PictureBox1;
		internal virtual PictureBox PictureBox1
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x06000518 RID: 1304 RVA: 0x00040798 File Offset: 0x0003EB98
		private void frmElegirEmpresa_Load(object sender, EventArgs e)
		{
			this.ListBox1.Items.Clear();
			this.iniciaGridFolio();
			string startupPath = Application.StartupPath;
			this.lbltotal.Text = startupPath;
			try
			{
				ReadOnlyCollection<string> files = MyProject.Computer.FileSystem.GetFiles(startupPath, Microsoft.VisualBasic.FileIO.SearchOption.SearchAllSubDirectories, new string[] { "d_*.txt" });
				this.lbltotal.Text = "Total Archivos de Texto: " + Conversions.ToString(files.Count);
				try
				{
					foreach (string text in MyProject.Computer.FileSystem.GetFiles(startupPath, Microsoft.VisualBasic.FileIO.SearchOption.SearchAllSubDirectories, new string[] { "d_*.txt" }))
					{
						this.ListBox1.Items.Add(text);
					}
				}
				finally
				{
					IEnumerator<string> enumerator = default(IEnumerator<string>);
					if (enumerator != null)
					{
						enumerator.Dispose();
					}
				}
			}
			catch (Exception ex)
			{
				Interaction.MsgBox("No se realizó la operación por: " + ex.Message, MsgBoxStyle.OkOnly, null);
			}
			int num = 1;
			checked
			{
				try
				{
					foreach (object obj in this.ListBox1.Items)
					{
						string text2 = Conversions.ToString(obj);
						bool flag = MyProject.Computer.FileSystem.FileExists(text2);
						if (flag)
						{
							StreamReader streamReader = MyProject.Computer.FileSystem.OpenTextFileReader(text2);
							this.stringReader = streamReader.ReadLine();
							bool flag2 = Microsoft.VisualBasic.FileSystem.FileLen(text2) > 0L;
							if (flag2)
							{
								this.lblcadenamodulo.Text = MyProject.Computer.FileSystem.ReadAllText(text2);
								this.lblcadenamodulo.Text = Tools.Desencriptar(this.stringReader.ToString().Trim());
								string fileName = Path.GetFileName(text2);
								this.RutaFileConn = this.lblcadenamodulo.Text;
								int idxSep = this.RutaFileConn.IndexOf(";#####;");
this.lblempresa1.Text = (idxSep > 0) ? this.RutaFileConn.Substring(0, idxSep) : "(empresa sin configurar)";
if (idxSep <= 0) { Interaction.MsgBox("La configuracion de esta empresa no es valida o le falta la licencia. Archivo: " + fileName, MsgBoxStyle.Exclamation, "Configuracion"); }
								this.dgvnotas.Rows.Add(new object[]
								{
									num,
									this.lblempresa1.Text,
									text2.ToString(),
									fileName.ToString()
								});
								num++;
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
				this.ListBox1.ClearSelected();
				this.dgvnotas.ClearSelection();
			}
		}

		// Token: 0x06000519 RID: 1305 RVA: 0x00040A70 File Offset: 0x0003EE70
		private void iniciaGridFolio()
		{
			this.dgvnotas.Rows.Clear();
			this.dgvnotas.ColumnCount = 4;
			this.dgvnotas.Columns[0].Name = "#";
			this.dgvnotas.Columns[0].Width = 30;
			this.dgvnotas.Columns[0].Visible = true;
			this.dgvnotas.Columns[0].ReadOnly = true;
			this.dgvnotas.Columns[1].Name = "Empresa";
			this.dgvnotas.Columns[1].Width = 174;
			this.dgvnotas.Columns[2].Name = "Ruta";
			this.dgvnotas.Columns[2].Width = 70;
			this.dgvnotas.Columns[2].Visible = false;
			this.dgvnotas.Columns[3].Name = "Archivo";
			this.dgvnotas.Columns[3].Width = 90;
			this.DoubleBufferedASD(this.dgvnotas, true);
		}

		// Token: 0x0600051A RID: 1306 RVA: 0x00010F50 File Offset: 0x0000F350
		public void DoubleBufferedASD(DataGridView dgv, bool setting)
		{
			Type type = dgv.GetType();
			PropertyInfo property = type.GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic);
			property.SetValue(dgv, setting, null);
		}

		// Token: 0x0600051B RID: 1307 RVA: 0x00040BCC File Offset: 0x0003EFCC
		private void Button2_Click(object sender, EventArgs e)
		{
			bool flag = this.dgvnotas.SelectedRows.Count > 0;
			if (flag)
			{
				int index = this.dgvnotas.CurrentRow.Index;
				Tools.ArchivoEjecutar = Conversions.ToString(this.dgvnotas.Rows[index].Cells["Archivo"].Value);
				MyProject.Forms.main.Show();
				bool flag2 = Tools.Ventanita == 0;
				if (flag2)
				{
					base.Close();
				}
				bool flag3 = Tools.Ventanita == 1;
				if (flag3)
				{
					MyProject.Forms.main.Close();
				}
			}
			else
			{
				MessageBox.Show("Selecciona una empresa para ingresar.");
			}
		}

		// Token: 0x0600051C RID: 1308 RVA: 0x00004731 File Offset: 0x00002B31
		private void Button4_Click(object sender, EventArgs e)
		{
			MyProject.Forms.main.Close();
			Application.Exit();
			base.Close();
		}

		// Token: 0x0600051D RID: 1309 RVA: 0x00004751 File Offset: 0x00002B51
		private void Button1_Click(object sender, EventArgs e)
		{
			MyProject.Forms.frmServConfig.ShowDialog();
			this.refrescarDatos();
		}

		// Token: 0x0600051E RID: 1310 RVA: 0x00040798 File Offset: 0x0003EB98
		public void refrescarDatos()
		{
			this.ListBox1.Items.Clear();
			this.iniciaGridFolio();
			string startupPath = Application.StartupPath;
			this.lbltotal.Text = startupPath;
			try
			{
				ReadOnlyCollection<string> files = MyProject.Computer.FileSystem.GetFiles(startupPath, Microsoft.VisualBasic.FileIO.SearchOption.SearchAllSubDirectories, new string[] { "d_*.txt" });
				this.lbltotal.Text = "Total Archivos de Texto: " + Conversions.ToString(files.Count);
				try
				{
					foreach (string text in MyProject.Computer.FileSystem.GetFiles(startupPath, Microsoft.VisualBasic.FileIO.SearchOption.SearchAllSubDirectories, new string[] { "d_*.txt" }))
					{
						this.ListBox1.Items.Add(text);
					}
				}
				finally
				{
					IEnumerator<string> enumerator = default(IEnumerator<string>);
					if (enumerator != null)
					{
						enumerator.Dispose();
					}
				}
			}
			catch (Exception ex)
			{
				Interaction.MsgBox("No se realizó la operación por: " + ex.Message, MsgBoxStyle.OkOnly, null);
			}
			int num = 1;
			checked
			{
				try
				{
					foreach (object obj in this.ListBox1.Items)
					{
						string text2 = Conversions.ToString(obj);
						bool flag = MyProject.Computer.FileSystem.FileExists(text2);
						if (flag)
						{
							StreamReader streamReader = MyProject.Computer.FileSystem.OpenTextFileReader(text2);
							this.stringReader = streamReader.ReadLine();
							bool flag2 = Microsoft.VisualBasic.FileSystem.FileLen(text2) > 0L;
							if (flag2)
							{
								this.lblcadenamodulo.Text = MyProject.Computer.FileSystem.ReadAllText(text2);
								this.lblcadenamodulo.Text = Tools.Desencriptar(this.stringReader.ToString().Trim());
								string fileName = Path.GetFileName(text2);
								this.RutaFileConn = this.lblcadenamodulo.Text;
								int idxSep = this.RutaFileConn.IndexOf(";#####;");
this.lblempresa1.Text = (idxSep > 0) ? this.RutaFileConn.Substring(0, idxSep) : "(empresa sin configurar)";
if (idxSep <= 0) { Interaction.MsgBox("La configuracion de esta empresa no es valida o le falta la licencia. Archivo: " + fileName, MsgBoxStyle.Exclamation, "Configuracion"); }
								this.dgvnotas.Rows.Add(new object[]
								{
									num,
									this.lblempresa1.Text,
									text2.ToString(),
									fileName.ToString()
								});
								num++;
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
				this.ListBox1.ClearSelected();
				this.dgvnotas.ClearSelection();
			}
		}

		// Token: 0x0600051F RID: 1311 RVA: 0x00040C88 File Offset: 0x0003F088
		private void btnEliminarEmpresa_Click(object sender, EventArgs e)
		{
			bool flag = this.dgvnotas.SelectedRows.Count > 0;
			if (flag)
			{
				int index = this.dgvnotas.CurrentRow.Index;
				string text = Conversions.ToString(this.dgvnotas.Rows[this.NumeroDeFilaSeleccionadaParaEliminar].Cells["Archivo"].Value);
				Interaction.MsgBox(text, MsgBoxStyle.OkOnly, null);
				try
				{
					MyProject.Computer.FileSystem.DeleteFile(text, UIOption.OnlyErrorDialogs, RecycleOption.SendToRecycleBin);
					this.dgvnotas.Rows.Remove(this.dgvnotas.Rows[this.NumeroDeFilaSeleccionadaParaEliminar]);
					this.dgvnotas.ClearSelection();
				}
				catch (Exception ex)
				{
					Interaction.MsgBox("No se realizó la operación por: ,el archivo esta en uso , intenta nuevamente!", MsgBoxStyle.OkOnly, null);
					this.dgvnotas.ClearSelection();
				}
			}
			else
			{
				MessageBox.Show("Selecciona una empresa para eliminar.");
			}
		}

		// Token: 0x06000520 RID: 1312 RVA: 0x000020A9 File Offset: 0x000004A9
		private void dgvnotas_CellContentClick(object sender, DataGridViewCellEventArgs e)
		{
		}

		// Token: 0x06000521 RID: 1313 RVA: 0x00040D90 File Offset: 0x0003F190
		private void dgvnotas_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			bool flag = this.dgvnotas.SelectedRows.Count > 0;
			if (flag)
			{
				this.NumeroDeFilaSeleccionadaParaEliminar = this.dgvnotas.CurrentRow.Index;
				this.lblfilaseleccionada.Text = Conversions.ToString(this.NumeroDeFilaSeleccionadaParaEliminar);
			}
		}

		// Token: 0x04000249 RID: 585
		private string stringReader;

		// Token: 0x0400024A RID: 586
		private string RutaFileConn;

		// Token: 0x0400024B RID: 587
		private int NumeroDeFilaSeleccionadaParaEliminar;
	}
}






