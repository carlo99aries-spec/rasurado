using System;
using System.ComponentModel;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using ModuloAdicional.My;

namespace ModuloAdicional
{
	// Token: 0x0200000D RID: 13
	[DesignerGenerated]
	public partial class FormRespaldoSQL : Form
	{
		// Token: 0x06000168 RID: 360 RVA: 0x00002A9A File Offset: 0x00000E9A
		public FormRespaldoSQL()
		{
			base.Load += this.FormRespaldoSQL_Load;
			this.InitializeComponent();
			Theme.Apply(this);
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x0600016B RID: 363 RVA: 0x00002ABA File Offset: 0x00000EBA
		// (set) Token: 0x0600016C RID: 364 RVA: 0x0001FFD8 File Offset: 0x0001E3D8
		private SaveFileDialog _SaveFileDialog1;
		internal virtual SaveFileDialog SaveFileDialog1
		{
			[CompilerGenerated]
			get
			{
				return this._SaveFileDialog1;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				CancelEventHandler cancelEventHandler = new CancelEventHandler(this.SaveFileDialog1_FileOk);
				SaveFileDialog saveFileDialog = this._SaveFileDialog1;
				if (saveFileDialog != null)
				{
					saveFileDialog.FileOk -= cancelEventHandler;
				}
				this._SaveFileDialog1 = value;
				saveFileDialog = this._SaveFileDialog1;
				if (saveFileDialog != null)
				{
					saveFileDialog.FileOk += cancelEventHandler;
				}
			}
		}

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x0600016D RID: 365 RVA: 0x00002AC4 File Offset: 0x00000EC4
		// (set) Token: 0x0600016E RID: 366 RVA: 0x00002ACE File Offset: 0x00000ECE
		private OpenFileDialog _OpenFileDialog1;
		internal virtual OpenFileDialog OpenFileDialog1
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x0600016F RID: 367 RVA: 0x00002AD7 File Offset: 0x00000ED7
		// (set) Token: 0x06000170 RID: 368 RVA: 0x0002001C File Offset: 0x0001E41C
		private Button _btnBackup;
		internal virtual Button btnBackup
		{
			[CompilerGenerated]
			get
			{
				return this._btnBackup;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.btnBackup_Click);
				Button button = this._btnBackup;
				if (button != null)
				{
					button.Click -= eventHandler;
				}
				this._btnBackup = value;
				button = this._btnBackup;
				if (button != null)
				{
					button.Click += eventHandler;
				}
			}
		}

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x06000171 RID: 369 RVA: 0x00002AE1 File Offset: 0x00000EE1
		// (set) Token: 0x06000172 RID: 370 RVA: 0x00020060 File Offset: 0x0001E460
		private Button _btnConectar;
		internal virtual Button btnConectar
		{
			[CompilerGenerated]
			get
			{
				return this._btnConectar;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.btnConectar_Click);
				Button button = this._btnConectar;
				if (button != null)
				{
					button.Click -= eventHandler;
				}
				this._btnConectar = value;
				button = this._btnConectar;
				if (button != null)
				{
					button.Click += eventHandler;
				}
			}
		}

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x06000173 RID: 371 RVA: 0x00002AEB File Offset: 0x00000EEB
		// (set) Token: 0x06000174 RID: 372 RVA: 0x000200A4 File Offset: 0x0001E4A4
		private Label _Label5;
		internal virtual Label Label5
		{
			[CompilerGenerated]
			get
			{
				return this._Label5;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.Label5_Click);
				Label label = this._Label5;
				if (label != null)
				{
					label.Click -= eventHandler;
				}
				this._Label5 = value;
				label = this._Label5;
				if (label != null)
				{
					label.Click += eventHandler;
				}
			}
		}

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x06000175 RID: 373 RVA: 0x00002AF5 File Offset: 0x00000EF5
		// (set) Token: 0x06000176 RID: 374 RVA: 0x000200E8 File Offset: 0x0001E4E8
		private ComboBox _cboBaseDatos;
		internal virtual ComboBox cboBaseDatos
		{
			[CompilerGenerated]
			get
			{
				return this._cboBaseDatos;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.cboBaseDatos_SelectedIndexChanged);
				EventHandler eventHandler2 = new EventHandler(this.cboBaseDatos_SelectedValueChanged);
				EventHandler eventHandler3 = new EventHandler(this.cboBaseDatos_SelectionChangeCommitted);
				ComboBox comboBox = this._cboBaseDatos;
				if (comboBox != null)
				{
					comboBox.SelectedIndexChanged -= eventHandler;
					comboBox.SelectedValueChanged -= eventHandler2;
					comboBox.SelectionChangeCommitted -= eventHandler3;
				}
				this._cboBaseDatos = value;
				comboBox = this._cboBaseDatos;
				if (comboBox != null)
				{
					comboBox.SelectedIndexChanged += eventHandler;
					comboBox.SelectedValueChanged += eventHandler2;
					comboBox.SelectionChangeCommitted += eventHandler3;
				}
			}
		}

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x06000177 RID: 375 RVA: 0x00002AFF File Offset: 0x00000EFF
		// (set) Token: 0x06000178 RID: 376 RVA: 0x00002B09 File Offset: 0x00000F09
		private Label _Label2;
		internal virtual Label Label2
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x06000179 RID: 377 RVA: 0x00002B12 File Offset: 0x00000F12
		// (set) Token: 0x0600017A RID: 378 RVA: 0x00002B1C File Offset: 0x00000F1C
		private Panel _Panel1;
		internal virtual Panel Panel1
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x0600017B RID: 379 RVA: 0x00002B25 File Offset: 0x00000F25
		// (set) Token: 0x0600017C RID: 380 RVA: 0x00020164 File Offset: 0x0001E564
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

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x0600017D RID: 381 RVA: 0x00002B2F File Offset: 0x00000F2F
		// (set) Token: 0x0600017E RID: 382 RVA: 0x00002B39 File Offset: 0x00000F39
		private PictureBox _PictureBox2;
		internal virtual PictureBox PictureBox2
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x0600017F RID: 383 RVA: 0x00002B42 File Offset: 0x00000F42
		// (set) Token: 0x06000180 RID: 384 RVA: 0x00002B4C File Offset: 0x00000F4C
		private Label _Label1;
		internal virtual Label Label1
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x06000181 RID: 385 RVA: 0x00002B55 File Offset: 0x00000F55
		// (set) Token: 0x06000182 RID: 386 RVA: 0x00002B5F File Offset: 0x00000F5F
		private Label _Label3;
		internal virtual Label Label3
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x06000183 RID: 387 RVA: 0x00002B68 File Offset: 0x00000F68
		// (set) Token: 0x06000184 RID: 388 RVA: 0x000201A8 File Offset: 0x0001E5A8
		private ComboBox _CboEstaciones;
		internal virtual ComboBox CboEstaciones
		{
			[CompilerGenerated]
			get
			{
				return this._CboEstaciones;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.ComboBox1_SelectedIndexChanged);
				EventHandler eventHandler2 = new EventHandler(this.CboEstaciones_SelectionChangeCommitted);
				ComboBox comboBox = this._CboEstaciones;
				if (comboBox != null)
				{
					comboBox.SelectedIndexChanged -= eventHandler;
					comboBox.SelectionChangeCommitted -= eventHandler2;
				}
				this._CboEstaciones = value;
				comboBox = this._CboEstaciones;
				if (comboBox != null)
				{
					comboBox.SelectedIndexChanged += eventHandler;
					comboBox.SelectionChangeCommitted += eventHandler2;
				}
			}
		}

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x06000185 RID: 389 RVA: 0x00002B72 File Offset: 0x00000F72
		// (set) Token: 0x06000186 RID: 390 RVA: 0x00020208 File Offset: 0x0001E608
		private Button _btnBuscar;
		internal virtual Button btnBuscar
		{
			[CompilerGenerated]
			get
			{
				return this._btnBuscar;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.Button1_Click);
				Button button = this._btnBuscar;
				if (button != null)
				{
					button.Click -= eventHandler;
				}
				this._btnBuscar = value;
				button = this._btnBuscar;
				if (button != null)
				{
					button.Click += eventHandler;
				}
			}
		}

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x06000187 RID: 391 RVA: 0x00002B7C File Offset: 0x00000F7C
		// (set) Token: 0x06000188 RID: 392 RVA: 0x0002024C File Offset: 0x0001E64C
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

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x06000189 RID: 393 RVA: 0x00002B86 File Offset: 0x00000F86
		// (set) Token: 0x0600018A RID: 394 RVA: 0x00020290 File Offset: 0x0001E690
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

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x0600018B RID: 395 RVA: 0x00002B90 File Offset: 0x00000F90
		// (set) Token: 0x0600018C RID: 396 RVA: 0x00002B9A File Offset: 0x00000F9A
		private Panel _PanelInformacion;
		internal virtual Panel PanelInformacion
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x0600018D RID: 397 RVA: 0x00002BA3 File Offset: 0x00000FA3
		// (set) Token: 0x0600018E RID: 398 RVA: 0x00002BAD File Offset: 0x00000FAD
		private Label _Label7;
		internal virtual Label Label7
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x0600018F RID: 399 RVA: 0x00002BB6 File Offset: 0x00000FB6
		// (set) Token: 0x06000190 RID: 400 RVA: 0x00002BC0 File Offset: 0x00000FC0
		private Label _Label6;
		internal virtual Label Label6
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x06000191 RID: 401 RVA: 0x00002BC9 File Offset: 0x00000FC9
		// (set) Token: 0x06000192 RID: 402 RVA: 0x00002BD3 File Offset: 0x00000FD3
		private Label _Label4;
		internal virtual Label Label4
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x06000193 RID: 403 RVA: 0x00002BDC File Offset: 0x00000FDC
		// (set) Token: 0x06000194 RID: 404 RVA: 0x000202D4 File Offset: 0x0001E6D4
		private PictureBox _PictureBox4;
		internal virtual PictureBox PictureBox4
		{
			[CompilerGenerated]
			get
			{
				return this._PictureBox4;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.PictureBox4_Click);
				PictureBox pictureBox = this._PictureBox4;
				if (pictureBox != null)
				{
					pictureBox.Click -= eventHandler;
				}
				this._PictureBox4 = value;
				pictureBox = this._PictureBox4;
				if (pictureBox != null)
				{
					pictureBox.Click += eventHandler;
				}
			}
		}

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x06000195 RID: 405 RVA: 0x00002BE6 File Offset: 0x00000FE6
		// (set) Token: 0x06000196 RID: 406 RVA: 0x00002BF0 File Offset: 0x00000FF0
		private CheckBox _CheckBoxEstacion;
		internal virtual CheckBox CheckBoxEstacion
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x06000197 RID: 407 RVA: 0x00002BF9 File Offset: 0x00000FF9
		// (set) Token: 0x06000198 RID: 408 RVA: 0x00002C03 File Offset: 0x00001003
		private Label _Label8;
		internal virtual Label Label8
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x06000199 RID: 409 RVA: 0x00002C0C File Offset: 0x0000100C
		// (set) Token: 0x0600019A RID: 410 RVA: 0x00020318 File Offset: 0x0001E718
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
				EventHandler eventHandler2 = new EventHandler(this.CheckBox1_Click);
				CheckBox checkBox = this._CheckBox1;
				if (checkBox != null)
				{
					checkBox.CheckedChanged -= eventHandler;
					checkBox.Click -= eventHandler2;
				}
				this._CheckBox1 = value;
				checkBox = this._CheckBox1;
				if (checkBox != null)
				{
					checkBox.CheckedChanged += eventHandler;
					checkBox.Click += eventHandler2;
				}
			}
		}

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x0600019B RID: 411 RVA: 0x00002C16 File Offset: 0x00001016
		// (set) Token: 0x0600019C RID: 412 RVA: 0x00020378 File Offset: 0x0001E778
		private CheckBox _CheckBox2;
		internal virtual CheckBox CheckBox2
		{
			[CompilerGenerated]
			get
			{
				return this._CheckBox2;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.CheckBox2_CheckedChanged);
				EventHandler eventHandler2 = new EventHandler(this.CheckBox2_Click);
				CheckBox checkBox = this._CheckBox2;
				if (checkBox != null)
				{
					checkBox.CheckedChanged -= eventHandler;
					checkBox.Click -= eventHandler2;
				}
				this._CheckBox2 = value;
				checkBox = this._CheckBox2;
				if (checkBox != null)
				{
					checkBox.CheckedChanged += eventHandler;
					checkBox.Click += eventHandler2;
				}
			}
		}

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x0600019D RID: 413 RVA: 0x00002C20 File Offset: 0x00001020
		// (set) Token: 0x0600019E RID: 414 RVA: 0x000203D8 File Offset: 0x0001E7D8
		private Button _btnRecuperar;
		internal virtual Button btnRecuperar
		{
			[CompilerGenerated]
			get
			{
				return this._btnRecuperar;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.btnRecuperar_Click);
				Button button = this._btnRecuperar;
				if (button != null)
				{
					button.Click -= eventHandler;
				}
				this._btnRecuperar = value;
				button = this._btnRecuperar;
				if (button != null)
				{
					button.Click += eventHandler;
				}
			}
		}

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x0600019F RID: 415 RVA: 0x00002C2A File Offset: 0x0000102A
		// (set) Token: 0x060001A0 RID: 416 RVA: 0x00002C34 File Offset: 0x00001034
		private GroupBox _GroupBox1;
		internal virtual GroupBox GroupBox1
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x060001A1 RID: 417 RVA: 0x00002C3D File Offset: 0x0000103D
		// (set) Token: 0x060001A2 RID: 418 RVA: 0x00002C47 File Offset: 0x00001047
		private Label _lblBuscarruta;
		internal virtual Label lblBuscarruta
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x060001A3 RID: 419 RVA: 0x00002C50 File Offset: 0x00001050
		// (set) Token: 0x060001A4 RID: 420 RVA: 0x00002C5A File Offset: 0x0000105A
		private Label _lblnombredbo;
		internal virtual Label lblnombredbo
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x060001A5 RID: 421 RVA: 0x00002C63 File Offset: 0x00001063
		// (set) Token: 0x060001A6 RID: 422 RVA: 0x00002C6D File Offset: 0x0000106D
		private TextBox _txtRutadboRestaurat;
		internal virtual TextBox txtRutadboRestaurat
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x060001A7 RID: 423 RVA: 0x00002C76 File Offset: 0x00001076
		// (set) Token: 0x060001A8 RID: 424 RVA: 0x00002C80 File Offset: 0x00001080
		private TextBox _txtDboRestaurar;
		internal virtual TextBox txtDboRestaurar
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x060001A9 RID: 425 RVA: 0x00002C89 File Offset: 0x00001089
		// (set) Token: 0x060001AA RID: 426 RVA: 0x00002C93 File Offset: 0x00001093
		private SaveFileDialog _SaveFileDialog2;
		internal virtual SaveFileDialog SaveFileDialog2
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x060001AB RID: 427 RVA: 0x00002C9C File Offset: 0x0000109C
		// (set) Token: 0x060001AC RID: 428 RVA: 0x00002CA6 File Offset: 0x000010A6
		private OpenFileDialog _OpenFileDialog2;
		internal virtual OpenFileDialog OpenFileDialog2
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x060001AD RID: 429 RVA: 0x00002CAF File Offset: 0x000010AF
		// (set) Token: 0x060001AE RID: 430 RVA: 0x0002041C File Offset: 0x0001E81C
		private PictureBox _btnBuscarRuta;
		internal virtual PictureBox btnBuscarRuta
		{
			[CompilerGenerated]
			get
			{
				return this._btnBuscarRuta;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.PictureBox5_Click);
				PictureBox pictureBox = this._btnBuscarRuta;
				if (pictureBox != null)
				{
					pictureBox.Click -= eventHandler;
				}
				this._btnBuscarRuta = value;
				pictureBox = this._btnBuscarRuta;
				if (pictureBox != null)
				{
					pictureBox.Click += eventHandler;
				}
			}
		}

		// Token: 0x060001AF RID: 431 RVA: 0x00020460 File Offset: 0x0001E860
		private void btnConectar_Click(object sender, EventArgs e)
		{
			this.cboBaseDatos.Items.Clear();
			this.btnConectar.Enabled = false;
			SqlQuery sqlQuery = new SqlQuery();
			SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery.execReader("SELECT name from sys.databases");
			while (sqlDataReader.Read())
			{
				this.cboBaseDatos.Items.Add(sqlDataReader[0].ToString());
			}
			sqlDataReader.Close();
			this.cboBaseDatos.SelectedIndex = 0;
			this.cboBaseDatos.Enabled = true;
		}

		// Token: 0x060001B0 RID: 432 RVA: 0x000204F0 File Offset: 0x0001E8F0
		private void btnBackup_Click(object sender, EventArgs e)
		{
			this.btnBackup.Enabled = false;
			SqlQuery sqlQuery = new SqlQuery();
			bool flag = !this.CheckBoxEstacion.Checked;
			if (flag)
			{
				bool flag2 = !Directory.Exists("C:\\\\RespaldoPOS");
				if (flag2)
				{
					Directory.CreateDirectory("C:\\\\RespaldoPOS");
				}
				string text = string.Concat(new string[]
				{
					DateTime.Today.Day.ToString(),
					"-",
					DateTime.Today.Month.ToString(),
					"-",
					DateTime.Today.Year.ToString(),
					"-",
					DateTime.Now.Hour.ToString(),
					"-",
					DateTime.Now.Minute.ToString(),
					"-",
					DateTime.Now.Second.ToString(),
					"-CopiaPOS.bak"
				});
				string text2 = string.Concat(new string[]
				{
					"BACKUP DATABASE [",
					this.cboBaseDatos.Text,
					"] TO  DISK = 'C:\\\\RespaldoPOS\\",
					text,
					"' WITH NOFORMAT, NOINIT,  NAME = N'POSFull Database Backup', SKIP, NOREWIND, NOUNLOAD,  STATS = 10"
				});
				SqlConnection sqlConnection = new SqlConnection(string.Concat(new string[]
				{
					"Server = ",
					this.CboEstaciones.Text,
					"\\",
					MyProject.Forms.main.lblInstancia.Text,
					";User Id=",
					MyProject.Forms.main.lblUsuariosql.Text,
					";Password=",
					MyProject.Forms.main.lblpasswordsql.Text,
					";Connect Timeout=10;"
				}));
				SqlCommand sqlCommand = new SqlCommand(text2, sqlConnection);
				try
				{
					sqlConnection.Open();
					sqlCommand.ExecuteNonQuery();
				}
				catch (Exception ex)
				{
					Interaction.MsgBox("No existe conexión con el servidor", MsgBoxStyle.OkOnly, null);
				}
				Interaction.MsgBox(("La Copia de Seguridad se hizo correctamente!\r\nBase de datos respaldada : " + this.cboBaseDatos.Text) ?? "", MsgBoxStyle.OkOnly, null);
				sqlConnection.Close();
				this.CboEstaciones.Enabled = false;
				this.btnBuscar.Enabled = false;
				this.btnConectar.Enabled = false;
				this.cboBaseDatos.Enabled = false;
				this.btnBackup.Visible = false;
				this.CheckBox1.Checked = false;
				this.CboEstaciones.Items.Clear();
				this.cboBaseDatos.Items.Clear();
			}
			bool @checked = this.CheckBoxEstacion.Checked;
			if (@checked)
			{
				string text3 = string.Concat(new string[]
				{
					DateTime.Today.Day.ToString(),
					"-",
					DateTime.Today.Month.ToString(),
					"-",
					DateTime.Today.Year.ToString(),
					"-",
					DateTime.Now.Hour.ToString(),
					"-",
					DateTime.Now.Minute.ToString(),
					"-",
					DateTime.Now.Second.ToString(),
					"-CopiaPOS.bak"
				});
				string text2 = string.Concat(new string[]
				{
					"BACKUP DATABASE [",
					this.cboBaseDatos.Text,
					"] TO  DISK = '\\\\",
					this.CboEstaciones.Text,
					"\\RespaldoPOS\\",
					text3,
					"' WITH NOFORMAT, NOINIT,  NAME = N'POSFull Database Backup', SKIP, NOREWIND, NOUNLOAD,  STATS = 10"
				});
				SqlConnection sqlConnection2 = new SqlConnection(string.Concat(new string[]
				{
					"Server = ",
					this.CboEstaciones.Text,
					"\\",
					MyProject.Forms.main.lblInstancia.Text,
					";User Id=",
					MyProject.Forms.main.lblUsuariosql.Text,
					" ;Password=",
					MyProject.Forms.main.lblpasswordsql.Text,
					";Connect Timeout=10;"
				}));
				SqlCommand sqlCommand2 = new SqlCommand(text2, sqlConnection2);
				try
				{
					sqlConnection2.Open();
					sqlCommand2.ExecuteNonQuery();
				}
				catch (Exception ex2)
				{
					Interaction.MsgBox("No existe conexión con el servidor", MsgBoxStyle.OkOnly, null);
				}
				Interaction.MsgBox(("La Copia de Seguridad se hizo correctamente!\r\nBase de datos respaldada : " + this.cboBaseDatos.Text) ?? "", MsgBoxStyle.OkOnly, null);
				sqlConnection2.Close();
				base.Close();
				MyProject.Forms.main.PanelContenedorForms.Visible = true;
				MyProject.Forms.main.btnEliminarProductos.BackColor = SystemColors.ActiveCaption;
				MyProject.Forms.main.btnEliminacionMasiva.BackColor = SystemColors.ActiveCaption;
				MyProject.Forms.main.BtnModificar1Ticket.BackColor = SystemColors.ActiveCaption;
				MyProject.Forms.main.BtnModificarTurnos.BackColor = SystemColors.ActiveCaption;
				MyProject.Forms.main.BtnReportes.BackColor = SystemColors.ActiveCaption;
				MyProject.Forms.main.btnPanico.BackColor = SystemColors.ActiveCaption;
				MyProject.Forms.main.BtnBitacora.BackColor = SystemColors.ActiveCaption;
				MyProject.Forms.main.btnConfiguracion.BackColor = SystemColors.ActiveCaption;
				MyProject.Forms.main.BtnRespaldar.BackColor = SystemColors.ActiveCaption;
				MyProject.Forms.main.PanelContenedorForms.Visible = true;
			}
		}

		// Token: 0x060001B1 RID: 433 RVA: 0x000020A9 File Offset: 0x000004A9
		private void btnRestaurar_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x060001B2 RID: 434 RVA: 0x000020A9 File Offset: 0x000004A9
		private void SaveFileDialog1_FileOk(object sender, CancelEventArgs e)
		{
		}

		// Token: 0x060001B3 RID: 435 RVA: 0x00020B34 File Offset: 0x0001EF34
		private void PictureBox1_Click(object sender, EventArgs e)
		{
			base.Close();
			MyProject.Forms.main.PanelContenedorForms.Visible = true;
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

		// Token: 0x060001B4 RID: 436 RVA: 0x000020A9 File Offset: 0x000004A9
		private void Label5_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x060001B5 RID: 437 RVA: 0x00002CB9 File Offset: 0x000010B9
		private void cboBaseDatos_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.btnBackup.Enabled = true;
		}

		// Token: 0x060001B6 RID: 438 RVA: 0x000020A9 File Offset: 0x000004A9
		private void cboBaseDatos_SelectedValueChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x060001B7 RID: 439 RVA: 0x00002CC9 File Offset: 0x000010C9
		private void cboBaseDatos_SelectionChangeCommitted(object sender, EventArgs e)
		{
			this.cboBaseDatos.Enabled = false;
			this.txtDboRestaurar.Text = this.cboBaseDatos.Text;
		}

		// Token: 0x060001B8 RID: 440 RVA: 0x00002CF0 File Offset: 0x000010F0
		private void ComboBox1_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.btnConectar.Enabled = true;
		}

		// Token: 0x060001B9 RID: 441 RVA: 0x00020C4C File Offset: 0x0001F04C
		private void Button1_Click(object sender, EventArgs e)
		{
			this.CboEstaciones.Items.Clear();
			this.btnBuscar.Enabled = false;
			SqlQuery sqlQuery = new SqlQuery();
			SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery.execReader("SELECT idestacion from estaciones");
			while (sqlDataReader.Read())
			{
				this.CboEstaciones.Items.Add(sqlDataReader[0].ToString());
			}
			sqlDataReader.Close();
			this.CboEstaciones.SelectedIndex = 0;
			this.CboEstaciones.Enabled = true;
		}

		// Token: 0x060001BA RID: 442 RVA: 0x00002D00 File Offset: 0x00001100
		private void CboEstaciones_SelectionChangeCommitted(object sender, EventArgs e)
		{
			this.CboEstaciones.Enabled = false;
		}

		// Token: 0x060001BB RID: 443 RVA: 0x000020A9 File Offset: 0x000004A9
		private void Timer1_Tick(object sender, EventArgs e)
		{
		}

		// Token: 0x060001BC RID: 444 RVA: 0x00002D10 File Offset: 0x00001110
		private void PictureBox3_Click(object sender, EventArgs e)
		{
			this.PanelInformacion.Visible = true;
		}

		// Token: 0x060001BD RID: 445 RVA: 0x00020CDC File Offset: 0x0001F0DC
		private void FormRespaldoSQL_Load(object sender, EventArgs e)
		{
			this.PanelInformacion.Visible = false;
			this.btnBackup.Visible = false;
			this.btnRecuperar.Visible = false;
			this.btnBuscarRuta.Visible = false;
			this.txtDboRestaurar.Visible = false;
			this.txtRutadboRestaurat.Visible = false;
			this.lblBuscarruta.Visible = false;
			this.lblnombredbo.Visible = false;
			this.CboEstaciones.Enabled = false;
			this.btnBuscar.Enabled = false;
			this.btnConectar.Enabled = false;
			this.cboBaseDatos.Enabled = false;
			this.btnBackup.Enabled = false;
		}

		// Token: 0x060001BE RID: 446 RVA: 0x00002D20 File Offset: 0x00001120
		private void PictureBox4_Click(object sender, EventArgs e)
		{
			this.PanelInformacion.Visible = false;
		}

		// Token: 0x060001BF RID: 447 RVA: 0x00020D94 File Offset: 0x0001F194
		private void CheckBox1_CheckedChanged(object sender, EventArgs e)
		{
			bool @checked = this.CheckBox1.Checked;
			if (@checked)
			{
				this.btnBackup.Visible = true;
			}
			else
			{
				bool flag = !this.CheckBox1.Checked;
				if (flag)
				{
					this.btnBackup.Visible = false;
				}
			}
		}

		// Token: 0x060001C0 RID: 448 RVA: 0x00020DE4 File Offset: 0x0001F1E4
		private void CheckBox2_CheckedChanged(object sender, EventArgs e)
		{
			bool @checked = this.CheckBox2.Checked;
			if (@checked)
			{
				this.btnRecuperar.Visible = true;
				this.btnBuscarRuta.Visible = true;
				this.txtDboRestaurar.Visible = true;
				this.txtRutadboRestaurat.Visible = true;
				this.lblBuscarruta.Visible = true;
				this.lblnombredbo.Visible = true;
				this.btnBuscar.Enabled = true;
			}
			else
			{
				bool flag = !this.CheckBox2.Checked;
				if (flag)
				{
					this.btnRecuperar.Visible = false;
					this.btnBuscarRuta.Visible = false;
					this.txtDboRestaurar.Visible = false;
					this.txtRutadboRestaurat.Visible = false;
					this.lblBuscarruta.Visible = false;
					this.lblnombredbo.Visible = false;
					this.btnBuscar.Enabled = false;
				}
			}
		}

		// Token: 0x060001C1 RID: 449 RVA: 0x00020ED0 File Offset: 0x0001F2D0
		private void CheckBox1_Click(object sender, EventArgs e)
		{
			this.CheckBox2.Checked = false;
			bool @checked = this.CheckBox1.Checked;
			if (@checked)
			{
				this.btnBuscar.Enabled = true;
			}
		}

		// Token: 0x060001C2 RID: 450 RVA: 0x00002D30 File Offset: 0x00001130
		private void CheckBox2_Click(object sender, EventArgs e)
		{
			this.CheckBox1.Checked = false;
		}

		// Token: 0x060001C3 RID: 451 RVA: 0x00020F0C File Offset: 0x0001F30C
		private void btnRecuperar_Click(object sender, EventArgs e)
		{
			if (Interaction.MsgBox("Se restaurará la base de datos \"" + this.cboBaseDatos.Text + "\" y se SOBRESCRIBIRÁ su contenido actual con el respaldo seleccionado. Esta acción no se puede deshacer. ¿Deseas continuar?", MsgBoxStyle.YesNo | MsgBoxStyle.Critical | MsgBoxStyle.DefaultButton2, "Restaurar base de datos") != MsgBoxResult.Yes) { return; }
			SqlConnection sqlConnection = new SqlConnection(string.Concat(new string[]
			{
				"Server = ",
				this.CboEstaciones.Text,
				"\\",
				MyProject.Forms.main.lblInstancia.Text,
				";User Id=",
				MyProject.Forms.main.lblUsuariosql.Text,
				";Password=",
				MyProject.Forms.main.lblpasswordsql.Text,
				";Connect Timeout=10;"
			}));
			try
			{
				sqlConnection.Open();
				string text = string.Concat(new string[]
				{
					"ALTER DATABASE [",
					this.cboBaseDatos.Text,
					"] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;USE Master;RESTORE DATABASE [",
					this.cboBaseDatos.Text,
					"] FROM DISK = '",
					this.txtRutadboRestaurat.Text,
					"' WITH REPLACE;"
				});
				SqlCommand sqlCommand = new SqlCommand(text, sqlConnection);
				sqlCommand.ExecuteNonQuery();
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
			finally
			{
				sqlConnection.Close();
				sqlConnection.Dispose();
			}
			Interaction.MsgBox(("Base de datos restaurada correctamente,\r\nNombre de base de datos : " + this.txtDboRestaurar.Text) ?? "", MsgBoxStyle.OkOnly, null);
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
			MyProject.Forms.main.PanelContenedorForms.Visible = true;
		}

		// Token: 0x060001C4 RID: 452 RVA: 0x00021190 File Offset: 0x0001F590
		private void PictureBox5_Click(object sender, EventArgs e)
		{
			using (OpenFileDialog openFileDialog = new OpenFileDialog
			{
				Filter = "Respaldo SQL|*.bak",
				FileName = ""
			})
			{
				bool flag = openFileDialog.ShowDialog() == DialogResult.OK;
				if (flag)
				{
					this.txtRutadboRestaurat.Text = openFileDialog.FileName;
				}
			}
		}
	}
}



