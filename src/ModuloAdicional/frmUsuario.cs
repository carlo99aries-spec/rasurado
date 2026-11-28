using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace ModuloAdicional
{
	// Token: 0x0200003F RID: 63
	[DesignerGenerated]
	public partial class frmUsuario : Form
	{
		// Token: 0x06001502 RID: 5378 RVA: 0x0000CDA5 File Offset: 0x0000B1A5
		public frmUsuario()
		{
			base.Load += this.AlumnosForm_Load;
			this.InitializeComponent();
			Theme.Apply(this);
		}

		// Token: 0x1700089F RID: 2207
		// (get) Token: 0x06001505 RID: 5381 RVA: 0x0000CDC5 File Offset: 0x0000B1C5
		// (set) Token: 0x06001506 RID: 5382 RVA: 0x00189E48 File Offset: 0x00188248
		private ToolStripMenuItem _RestaurarToolStripMenuItem;
		internal virtual ToolStripMenuItem RestaurarToolStripMenuItem
		{
			[CompilerGenerated]
			get
			{
				return this._RestaurarToolStripMenuItem;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.RestaurarToolStripMenuItem_Click);
				ToolStripMenuItem toolStripMenuItem = this._RestaurarToolStripMenuItem;
				if (toolStripMenuItem != null)
				{
					toolStripMenuItem.Click -= eventHandler;
				}
				this._RestaurarToolStripMenuItem = value;
				toolStripMenuItem = this._RestaurarToolStripMenuItem;
				if (toolStripMenuItem != null)
				{
					toolStripMenuItem.Click += eventHandler;
				}
			}
		}

		// Token: 0x170008A0 RID: 2208
		// (get) Token: 0x06001507 RID: 5383 RVA: 0x0000CDCF File Offset: 0x0000B1CF
		// (set) Token: 0x06001508 RID: 5384 RVA: 0x0000CDD9 File Offset: 0x0000B1D9
		private DataGridViewImageColumn _Eli;
		internal virtual DataGridViewImageColumn Eli
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170008A1 RID: 2209
		// (get) Token: 0x06001509 RID: 5385 RVA: 0x0000CDE2 File Offset: 0x0000B1E2
		// (set) Token: 0x0600150A RID: 5386 RVA: 0x0000CDEC File Offset: 0x0000B1EC
		private TextBox _TxtTelefono;
		internal virtual TextBox TxtTelefono
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170008A2 RID: 2210
		// (get) Token: 0x0600150B RID: 5387 RVA: 0x0000CDF5 File Offset: 0x0000B1F5
		// (set) Token: 0x0600150C RID: 5388 RVA: 0x0000CDFF File Offset: 0x0000B1FF
		private Label _Label7;
		internal virtual Label Label7
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170008A3 RID: 2211
		// (get) Token: 0x0600150D RID: 5389 RVA: 0x0000CE08 File Offset: 0x0000B208
		// (set) Token: 0x0600150E RID: 5390 RVA: 0x0000CE12 File Offset: 0x0000B212
		private Label _Label5;
		internal virtual Label Label5
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170008A4 RID: 2212
		// (get) Token: 0x0600150F RID: 5391 RVA: 0x0000CE1B File Offset: 0x0000B21B
		// (set) Token: 0x06001510 RID: 5392 RVA: 0x0000CE25 File Offset: 0x0000B225
		private TextBox _txtNombres;
		internal virtual TextBox txtNombres
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170008A5 RID: 2213
		// (get) Token: 0x06001511 RID: 5393 RVA: 0x0000CE2E File Offset: 0x0000B22E
		// (set) Token: 0x06001512 RID: 5394 RVA: 0x0000CE38 File Offset: 0x0000B238
		private TextBox _txtapellido_materno;
		internal virtual TextBox txtapellido_materno
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170008A6 RID: 2214
		// (get) Token: 0x06001513 RID: 5395 RVA: 0x0000CE41 File Offset: 0x0000B241
		// (set) Token: 0x06001514 RID: 5396 RVA: 0x0000CE4B File Offset: 0x0000B24B
		private TextBox _txtapellido_paterno;
		internal virtual TextBox txtapellido_paterno
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170008A7 RID: 2215
		// (get) Token: 0x06001515 RID: 5397 RVA: 0x0000CE54 File Offset: 0x0000B254
		// (set) Token: 0x06001516 RID: 5398 RVA: 0x0000CE5E File Offset: 0x0000B25E
		private Label _Label4;
		internal virtual Label Label4
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170008A8 RID: 2216
		// (get) Token: 0x06001517 RID: 5399 RVA: 0x0000CE67 File Offset: 0x0000B267
		// (set) Token: 0x06001518 RID: 5400 RVA: 0x0000CE71 File Offset: 0x0000B271
		private Label _Label3;
		internal virtual Label Label3
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170008A9 RID: 2217
		// (get) Token: 0x06001519 RID: 5401 RVA: 0x0000CE7A File Offset: 0x0000B27A
		// (set) Token: 0x0600151A RID: 5402 RVA: 0x0000CE84 File Offset: 0x0000B284
		private Label _Label6;
		internal virtual Label Label6
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170008AA RID: 2218
		// (get) Token: 0x0600151B RID: 5403 RVA: 0x0000CE8D File Offset: 0x0000B28D
		// (set) Token: 0x0600151C RID: 5404 RVA: 0x00189E8C File Offset: 0x0018828C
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

		// Token: 0x170008AB RID: 2219
		// (get) Token: 0x0600151D RID: 5405 RVA: 0x0000CE97 File Offset: 0x0000B297
		// (set) Token: 0x0600151E RID: 5406 RVA: 0x00189ED0 File Offset: 0x001882D0
		private ToolStripMenuItem _GuardarCambios;
		internal virtual ToolStripMenuItem GuardarCambios
		{
			[CompilerGenerated]
			get
			{
				return this._GuardarCambios;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.GuardarCambios_Click);
				ToolStripMenuItem toolStripMenuItem = this._GuardarCambios;
				if (toolStripMenuItem != null)
				{
					toolStripMenuItem.Click -= eventHandler;
				}
				this._GuardarCambios = value;
				toolStripMenuItem = this._GuardarCambios;
				if (toolStripMenuItem != null)
				{
					toolStripMenuItem.Click += eventHandler;
				}
			}
		}

		// Token: 0x170008AC RID: 2220
		// (get) Token: 0x0600151F RID: 5407 RVA: 0x0000CEA1 File Offset: 0x0000B2A1
		// (set) Token: 0x06001520 RID: 5408 RVA: 0x00189F14 File Offset: 0x00188314
		private ToolStripMenuItem _Guardar;
		internal virtual ToolStripMenuItem Guardar
		{
			[CompilerGenerated]
			get
			{
				return this._Guardar;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.Guardar_Click);
				ToolStripMenuItem toolStripMenuItem = this._Guardar;
				if (toolStripMenuItem != null)
				{
					toolStripMenuItem.Click -= eventHandler;
				}
				this._Guardar = value;
				toolStripMenuItem = this._Guardar;
				if (toolStripMenuItem != null)
				{
					toolStripMenuItem.Click += eventHandler;
				}
			}
		}

		// Token: 0x170008AD RID: 2221
		// (get) Token: 0x06001521 RID: 5409 RVA: 0x0000CEAB File Offset: 0x0000B2AB
		// (set) Token: 0x06001522 RID: 5410 RVA: 0x00189F58 File Offset: 0x00188358
		private ContextMenuStrip _RestaurarAlumno;
		internal virtual ContextMenuStrip RestaurarAlumno
		{
			[CompilerGenerated]
			get
			{
				return this._RestaurarAlumno;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				CancelEventHandler cancelEventHandler = new CancelEventHandler(this.RestaurarAlumno_Opening);
				ContextMenuStrip contextMenuStrip = this._RestaurarAlumno;
				if (contextMenuStrip != null)
				{
					contextMenuStrip.Opening -= cancelEventHandler;
				}
				this._RestaurarAlumno = value;
				contextMenuStrip = this._RestaurarAlumno;
				if (contextMenuStrip != null)
				{
					contextMenuStrip.Opening += cancelEventHandler;
				}
			}
		}

		// Token: 0x170008AE RID: 2222
		// (get) Token: 0x06001523 RID: 5411 RVA: 0x0000CEB5 File Offset: 0x0000B2B5
		// (set) Token: 0x06001524 RID: 5412 RVA: 0x00189F9C File Offset: 0x0018839C
		private Button _Button3;
		internal virtual Button Button3
		{
			[CompilerGenerated]
			get
			{
				return this._Button3;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.Button3_Click);
				Button button = this._Button3;
				if (button != null)
				{
					button.Click -= eventHandler;
				}
				this._Button3 = value;
				button = this._Button3;
				if (button != null)
				{
					button.Click += eventHandler;
				}
			}
		}

		// Token: 0x170008AF RID: 2223
		// (get) Token: 0x06001525 RID: 5413 RVA: 0x0000CEBF File Offset: 0x0000B2BF
		// (set) Token: 0x06001526 RID: 5414 RVA: 0x0000CEC9 File Offset: 0x0000B2C9
		private MenuStrip _MenuStrip3;
		internal virtual MenuStrip MenuStrip3
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170008B0 RID: 2224
		// (get) Token: 0x06001527 RID: 5415 RVA: 0x0000CED2 File Offset: 0x0000B2D2
		// (set) Token: 0x06001528 RID: 5416 RVA: 0x0000CEDC File Offset: 0x0000B2DC
		private TextBox _txtDepartamento;
		internal virtual TextBox txtDepartamento
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170008B1 RID: 2225
		// (get) Token: 0x06001529 RID: 5417 RVA: 0x0000CEE5 File Offset: 0x0000B2E5
		// (set) Token: 0x0600152A RID: 5418 RVA: 0x0000CEEF File Offset: 0x0000B2EF
		private Label _Label1;
		internal virtual Label Label1
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170008B2 RID: 2226
		// (get) Token: 0x0600152B RID: 5419 RVA: 0x0000CEF8 File Offset: 0x0000B2F8
		// (set) Token: 0x0600152C RID: 5420 RVA: 0x00189FE0 File Offset: 0x001883E0
		private Panel _Panel_Alumno;
		internal virtual Panel Panel_Alumno
		{
			[CompilerGenerated]
			get
			{
				return this._Panel_Alumno;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				PaintEventHandler paintEventHandler = new PaintEventHandler(this.Panel_alta_usuario_Paint);
				Panel panel = this._Panel_Alumno;
				if (panel != null)
				{
					panel.Paint -= paintEventHandler;
				}
				this._Panel_Alumno = value;
				panel = this._Panel_Alumno;
				if (panel != null)
				{
					panel.Paint += paintEventHandler;
				}
			}
		}

		// Token: 0x170008B3 RID: 2227
		// (get) Token: 0x0600152D RID: 5421 RVA: 0x0000CF02 File Offset: 0x0000B302
		// (set) Token: 0x0600152E RID: 5422 RVA: 0x0000CF0C File Offset: 0x0000B30C
		private Panel _Panel3;
		internal virtual Panel Panel3
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170008B4 RID: 2228
		// (get) Token: 0x0600152F RID: 5423 RVA: 0x0000CF15 File Offset: 0x0000B315
		// (set) Token: 0x06001530 RID: 5424 RVA: 0x0000CF1F File Offset: 0x0000B31F
		private ToolStripMenuItem _ToolStripMenuItem1;
		internal virtual ToolStripMenuItem ToolStripMenuItem1
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170008B5 RID: 2229
		// (get) Token: 0x06001531 RID: 5425 RVA: 0x0000CF28 File Offset: 0x0000B328
		// (set) Token: 0x06001532 RID: 5426 RVA: 0x0018A024 File Offset: 0x00188424
		private TextBox _TxtBuscaralumnos;
		internal virtual TextBox TxtBuscaralumnos
		{
			[CompilerGenerated]
			get
			{
				return this._TxtBuscaralumnos;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.TxtBuscaralumnos_TextChanged);
				EventHandler eventHandler2 = new EventHandler(this.TxtBuscaralumnos_Click);
				TextBox textBox = this._TxtBuscaralumnos;
				if (textBox != null)
				{
					textBox.TextChanged -= eventHandler;
					textBox.Click -= eventHandler2;
				}
				this._TxtBuscaralumnos = value;
				textBox = this._TxtBuscaralumnos;
				if (textBox != null)
				{
					textBox.TextChanged += eventHandler;
					textBox.Click += eventHandler2;
				}
			}
		}

		// Token: 0x170008B6 RID: 2230
		// (get) Token: 0x06001533 RID: 5427 RVA: 0x0000CF32 File Offset: 0x0000B332
		// (set) Token: 0x06001534 RID: 5428 RVA: 0x0018A084 File Offset: 0x00188484
		private MenuStrip _MenuStrip1;
		internal virtual MenuStrip MenuStrip1
		{
			[CompilerGenerated]
			get
			{
				return this._MenuStrip1;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				ToolStripItemClickedEventHandler toolStripItemClickedEventHandler = new ToolStripItemClickedEventHandler(this.MenuStrip1_ItemClicked);
				MenuStrip menuStrip = this._MenuStrip1;
				if (menuStrip != null)
				{
					menuStrip.ItemClicked -= toolStripItemClickedEventHandler;
				}
				this._MenuStrip1 = value;
				menuStrip = this._MenuStrip1;
				if (menuStrip != null)
				{
					menuStrip.ItemClicked += toolStripItemClickedEventHandler;
				}
			}
		}

		// Token: 0x170008B7 RID: 2231
		// (get) Token: 0x06001535 RID: 5429 RVA: 0x0000CF3C File Offset: 0x0000B33C
		// (set) Token: 0x06001536 RID: 5430 RVA: 0x0000CF46 File Offset: 0x0000B346
		private Label _Label2;
		internal virtual Label Label2
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170008B8 RID: 2232
		// (get) Token: 0x06001537 RID: 5431 RVA: 0x0000CF4F File Offset: 0x0000B34F
		// (set) Token: 0x06001538 RID: 5432 RVA: 0x0000CF59 File Offset: 0x0000B359
		private Panel _Panel2;
		internal virtual Panel Panel2
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170008B9 RID: 2233
		// (get) Token: 0x06001539 RID: 5433 RVA: 0x0000CF62 File Offset: 0x0000B362
		// (set) Token: 0x0600153A RID: 5434 RVA: 0x0018A0C8 File Offset: 0x001884C8
		private ToolStripMenuItem _ActualizaUsuarios;
		internal virtual ToolStripMenuItem ActualizaUsuarios
		{
			[CompilerGenerated]
			get
			{
				return this._ActualizaUsuarios;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.ActualizaUsuarios_Click);
				ToolStripMenuItem toolStripMenuItem = this._ActualizaUsuarios;
				if (toolStripMenuItem != null)
				{
					toolStripMenuItem.Click -= eventHandler;
				}
				this._ActualizaUsuarios = value;
				toolStripMenuItem = this._ActualizaUsuarios;
				if (toolStripMenuItem != null)
				{
					toolStripMenuItem.Click += eventHandler;
				}
			}
		}

		// Token: 0x170008BA RID: 2234
		// (get) Token: 0x0600153B RID: 5435 RVA: 0x0000CF6C File Offset: 0x0000B36C
		// (set) Token: 0x0600153C RID: 5436 RVA: 0x0000CF76 File Offset: 0x0000B376
		private MenuStrip _MenuStrip4;
		internal virtual MenuStrip MenuStrip4
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170008BB RID: 2235
		// (get) Token: 0x0600153D RID: 5437 RVA: 0x0000CF7F File Offset: 0x0000B37F
		// (set) Token: 0x0600153E RID: 5438 RVA: 0x0018A10C File Offset: 0x0018850C
		private ToolStripMenuItem _AgregarToolStripMenuItem1;
		internal virtual ToolStripMenuItem AgregarToolStripMenuItem1
		{
			[CompilerGenerated]
			get
			{
				return this._AgregarToolStripMenuItem1;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.AgregarToolStripMenuItem1_Click);
				ToolStripMenuItem toolStripMenuItem = this._AgregarToolStripMenuItem1;
				if (toolStripMenuItem != null)
				{
					toolStripMenuItem.Click -= eventHandler;
				}
				this._AgregarToolStripMenuItem1 = value;
				toolStripMenuItem = this._AgregarToolStripMenuItem1;
				if (toolStripMenuItem != null)
				{
					toolStripMenuItem.Click += eventHandler;
				}
			}
		}

		// Token: 0x170008BC RID: 2236
		// (get) Token: 0x0600153F RID: 5439 RVA: 0x0000CF89 File Offset: 0x0000B389
		// (set) Token: 0x06001540 RID: 5440 RVA: 0x0000CF93 File Offset: 0x0000B393
		private MenuStrip _MenuStrip2;
		internal virtual MenuStrip MenuStrip2
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170008BD RID: 2237
		// (get) Token: 0x06001541 RID: 5441 RVA: 0x0000CF9C File Offset: 0x0000B39C
		// (set) Token: 0x06001542 RID: 5442 RVA: 0x0000CFA6 File Offset: 0x0000B3A6
		private Panel _Panel1;
		internal virtual Panel Panel1
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170008BE RID: 2238
		// (get) Token: 0x06001543 RID: 5443 RVA: 0x0000CFAF File Offset: 0x0000B3AF
		// (set) Token: 0x06001544 RID: 5444 RVA: 0x0018A150 File Offset: 0x00188550
		private DataGridView _datalistado;
		internal virtual DataGridView datalistado
		{
			[CompilerGenerated]
			get
			{
				return this._datalistado;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				DataGridViewCellEventHandler dataGridViewCellEventHandler = new DataGridViewCellEventHandler(this.datalistado_CellContentClick);
				DataGridViewCellEventHandler dataGridViewCellEventHandler2 = new DataGridViewCellEventHandler(this.datalistado_CellClick);
				DataGridViewCellEventHandler dataGridViewCellEventHandler3 = new DataGridViewCellEventHandler(this.datalistado_CellDoubleClick);
				DataGridView dataGridView = this._datalistado;
				if (dataGridView != null)
				{
					dataGridView.CellContentClick -= dataGridViewCellEventHandler;
					dataGridView.CellClick -= dataGridViewCellEventHandler2;
					dataGridView.CellDoubleClick -= dataGridViewCellEventHandler3;
				}
				this._datalistado = value;
				dataGridView = this._datalistado;
				if (dataGridView != null)
				{
					dataGridView.CellContentClick += dataGridViewCellEventHandler;
					dataGridView.CellClick += dataGridViewCellEventHandler2;
					dataGridView.CellDoubleClick += dataGridViewCellEventHandler3;
				}
			}
		}

		// Token: 0x06001545 RID: 5445 RVA: 0x0000CFB9 File Offset: 0x0000B3B9
		private void AlumnosForm_Load(object sender, EventArgs e)
		{
			this.MOSTRAR();
			this.Panel_Alumno.Visible = false;
			this.TxtBuscaralumnos.Text = "Buscar Alumno...";
		}

		// Token: 0x06001546 RID: 5446 RVA: 0x000020A9 File Offset: 0x000004A9
		private void MenuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
		{
		}

		// Token: 0x06001547 RID: 5447 RVA: 0x000020A9 File Offset: 0x000004A9
		private void Panel_alta_usuario_Paint(object sender, PaintEventArgs e)
		{
		}

		// Token: 0x06001548 RID: 5448 RVA: 0x0018A1CC File Offset: 0x001885CC
		public void MOSTRAR()
		{
			DataTable dataTable = new DataTable();
			try
			{
				Tools.abrir();
				SqlDataAdapter sqlDataAdapter = new SqlDataAdapter("Mostrar_Alumnos", Tools.conexion);
				sqlDataAdapter.Fill(dataTable);
				this.datalistado.DataSource = dataTable;
				Tools.cerrar();
				DataGridView datalistado = this.datalistado;
				Tools.Multilinea(ref datalistado);
				this.datalistado = datalistado;
				this.datalistado.Columns[1].Visible = false;
				try
				{
					foreach (object obj in ((IEnumerable)this.datalistado.Rows))
					{
						DataGridViewRow dataGridViewRow = (DataGridViewRow)obj;
						bool flag = Operators.ConditionalCompareObjectEqual(dataGridViewRow.Cells["Status"].Value, "ELIMINADO", false);
						if (flag)
						{
							dataGridViewRow.DefaultCellStyle.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
							dataGridViewRow.DefaultCellStyle.ForeColor = Color.Red;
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
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x06001549 RID: 5449 RVA: 0x0018A31C File Offset: 0x0018871C
		private void Guardar_Click(object sender, EventArgs e)
		{
			DateTime now = DateAndTime.Now;
			try
			{
				SqlCommand sqlCommand = new SqlCommand();
				Tools.abrir();
				sqlCommand = new SqlCommand("Insertar_Alumnos", Tools.conexion);
				sqlCommand.CommandType = CommandType.StoredProcedure;
				sqlCommand.Parameters.AddWithValue("@Apellido_paterno", this.txtapellido_paterno.Text);
				sqlCommand.Parameters.AddWithValue("@Apellido_Materno", this.txtapellido_materno.Text);
				sqlCommand.Parameters.AddWithValue("@Nombres", this.txtNombres.Text);
				sqlCommand.Parameters.AddWithValue("@Telefono", this.TxtTelefono.Text);
				sqlCommand.Parameters.AddWithValue("@Departamento", this.txtDepartamento.Text);
				sqlCommand.Parameters.AddWithValue("@Fecha_de_Alta", now);
				sqlCommand.Parameters.AddWithValue("@Status", "ACTIVO");
				sqlCommand.ExecuteNonQuery();
				Tools.cerrar();
				this.MOSTRAR();
				this.Panel_Alumno.Visible = false;
			}
			catch (Exception ex)
			{
				Interaction.MsgBox(ex.Message, MsgBoxStyle.OkOnly, null);
			}
		}

		// Token: 0x0600154A RID: 5450 RVA: 0x000020A9 File Offset: 0x000004A9
		private void datalistado_CellContentClick(object sender, DataGridViewCellEventArgs e)
		{
		}

		// Token: 0x0600154B RID: 5451 RVA: 0x0018A46C File Offset: 0x0018886C
		private void AgregarToolStripMenuItem1_Click(object sender, EventArgs e)
		{
			this.Panel_Alumno.Visible = true;
			this.txtapellido_materno.Clear();
			this.txtapellido_paterno.Clear();
			this.txtNombres.Clear();
			this.TxtTelefono.Clear();
			this.txtDepartamento.Clear();
			this.Guardar.Visible = true;
			this.GuardarCambios.Visible = false;
		}

		// Token: 0x0600154C RID: 5452 RVA: 0x0000CFE1 File Offset: 0x0000B3E1
		private void Button3_Click(object sender, EventArgs e)
		{
			this.Panel_Alumno.Visible = false;
		}

		// Token: 0x0600154D RID: 5453 RVA: 0x0018A4E0 File Offset: 0x001888E0
		private void datalistado_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			bool flag = e.ColumnIndex == this.datalistado.Columns["eli"].Index;
			if (flag)
			{
				DialogResult dialogResult = MessageBox.Show("¿Eliminar este usuario?", "Eliminar usuario", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
				bool flag2 = dialogResult == DialogResult.OK;
				if (flag2)
				{
					try
					{
						try
						{
							foreach (object obj in this.datalistado.SelectedRows)
							{
								DataGridViewRow dataGridViewRow = (DataGridViewRow)obj;
								int num = Convert.ToInt32(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells["idAlumno"].Value));
								try
								{
									Tools.abrir();
									SqlCommand sqlCommand = new SqlCommand("Modificar_Alumno", Tools.conexion);
									sqlCommand.CommandType = CommandType.StoredProcedure;
									sqlCommand.Parameters.AddWithValue("@idAlumno", num);
									sqlCommand.ExecuteNonQuery();
									Tools.cerrar();
								}
								catch (Exception ex)
								{
									MessageBox.Show(ex.Message);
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
						this.MOSTRAR();
					}
					catch (Exception ex2)
					{
					}
				}
			}
		}

		// Token: 0x0600154E RID: 5454 RVA: 0x000020A9 File Offset: 0x000004A9
		private void GuardarCambios_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x0600154F RID: 5455 RVA: 0x0018A654 File Offset: 0x00188A54
		private void datalistado_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
		{
			try
			{
				this.id_alumno = Conversions.ToString(this.datalistado.SelectedCells[1].Value);
				this.txtapellido_paterno.Text = Conversions.ToString(this.datalistado.SelectedCells[2].Value);
				this.txtapellido_materno.Text = Conversions.ToString(this.datalistado.SelectedCells[3].Value);
				this.txtNombres.Text = Conversions.ToString(this.datalistado.SelectedCells[4].Value);
				this.TxtTelefono.Text = Conversions.ToString(this.datalistado.SelectedCells[5].Value);
				this.txtDepartamento.Text = Conversions.ToString(this.datalistado.SelectedCells[6].Value);
				this.Status = Conversions.ToString(this.datalistado.SelectedCells[8].Value);
				bool flag = Operators.CompareString(this.Status, "ELIMINADO", false) == 0;
				if (flag)
				{
					this.Restaurar_Alumno();
				}
				else
				{
					this.Panel_Alumno.Visible = true;
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06001550 RID: 5456 RVA: 0x0018A7C8 File Offset: 0x00188BC8
		public void Restaurar_Alumno()
		{
			DialogResult dialogResult = MessageBox.Show("Este usuario está eliminado. ¿Deseas volver a habilitarlo?", "Restaurar usuario", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
			bool flag = dialogResult == DialogResult.OK;
			if (flag)
			{
				try
				{
					try
					{
						foreach (object obj in this.datalistado.SelectedRows)
						{
							DataGridViewRow dataGridViewRow = (DataGridViewRow)obj;
							int num = Convert.ToInt32(RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells["idAlumno"].Value));
							try
							{
								Tools.abrir();
								SqlCommand sqlCommand = new SqlCommand("Restaurar_Alumno", Tools.conexion);
								sqlCommand.CommandType = CommandType.StoredProcedure;
								sqlCommand.Parameters.AddWithValue("@idAlumno", num);
								sqlCommand.ExecuteNonQuery();
								Tools.cerrar();
							}
							catch (Exception ex)
							{
								MessageBox.Show(ex.Message);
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
					this.MOSTRAR();
				}
				catch (Exception ex2)
				{
					MessageBox.Show(ex2.Message);
				}
			}
		}

		// Token: 0x06001551 RID: 5457 RVA: 0x0018A918 File Offset: 0x00188D18
		private void RestaurarToolStripMenuItem_Click(object sender, EventArgs e)
		{
			try
			{
				this.id_alumno = Conversions.ToString(this.datalistado.SelectedCells[1].Value);
				this.txtapellido_paterno.Text = Conversions.ToString(this.datalistado.SelectedCells[2].Value);
				this.txtapellido_materno.Text = Conversions.ToString(this.datalistado.SelectedCells[3].Value);
				this.txtNombres.Text = Conversions.ToString(this.datalistado.SelectedCells[4].Value);
				this.TxtTelefono.Text = Conversions.ToString(this.datalistado.SelectedCells[5].Value);
				this.txtDepartamento.Text = Conversions.ToString(this.datalistado.SelectedCells[6].Value);
				this.Status = Conversions.ToString(this.datalistado.SelectedCells[8].Value);
				bool flag = Operators.CompareString(this.Status, "ELIMINADO", false) == 0;
				if (flag)
				{
					this.Restaurar_Alumno();
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06001552 RID: 5458 RVA: 0x0018AA7C File Offset: 0x00188E7C
		public void buscar()
		{
			DataTable dataTable = new DataTable();
			try
			{
				Tools.abrir();
				SqlDataAdapter sqlDataAdapter = new SqlDataAdapter("Buscar_Alumnos", Tools.conexion);
				sqlDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
				sqlDataAdapter.SelectCommand.Parameters.AddWithValue("@letra", this.TxtBuscaralumnos.Text);
				sqlDataAdapter.Fill(dataTable);
				this.datalistado.DataSource = dataTable;
				Tools.cerrar();
				DataGridView datalistado = this.datalistado;
				Tools.Multilinea(ref datalistado);
				this.datalistado = datalistado;
				this.datalistado.Columns[1].Visible = false;
				try
				{
					foreach (object obj in ((IEnumerable)this.datalistado.Rows))
					{
						DataGridViewRow dataGridViewRow = (DataGridViewRow)obj;
						bool flag = Operators.ConditionalCompareObjectEqual(dataGridViewRow.Cells["status"].Value, "ELIMINADO", false);
						if (flag)
						{
							dataGridViewRow.DefaultCellStyle.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
							dataGridViewRow.DefaultCellStyle.ForeColor = Color.Red;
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
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06001553 RID: 5459 RVA: 0x0018AC04 File Offset: 0x00189004
		private void TxtBuscaralumnos_TextChanged(object sender, EventArgs e)
		{
			bool flag = (Operators.CompareString(this.TxtBuscaralumnos.Text, "", false) != 0) & (Operators.CompareString(this.TxtBuscaralumnos.Text, "Buscar Alumno...", false) != 0);
			if (flag)
			{
				this.buscar();
			}
		}

		// Token: 0x06001554 RID: 5460 RVA: 0x0000CFF1 File Offset: 0x0000B3F1
		private void ActualizaUsuarios_Click(object sender, EventArgs e)
		{
			this.MOSTRAR();
		}

		// Token: 0x06001555 RID: 5461 RVA: 0x0000CFFB File Offset: 0x0000B3FB
		private void TxtBuscaralumnos_Click(object sender, EventArgs e)
		{
			this.TxtBuscaralumnos.SelectAll();
		}

		// Token: 0x06001556 RID: 5462 RVA: 0x000020A9 File Offset: 0x000004A9
		private void Button2_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06001557 RID: 5463 RVA: 0x000020A9 File Offset: 0x000004A9
		private void RestaurarAlumno_Opening(object sender, CancelEventArgs e)
		{
		}

		// Token: 0x06001558 RID: 5464 RVA: 0x000020A9 File Offset: 0x000004A9
		private void RestaurarAlumno_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x040009A3 RID: 2467
		private string id_alumno;

		// Token: 0x040009A4 RID: 2468
		private string Status;
	}
}



