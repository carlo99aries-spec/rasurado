using System;
using System.ComponentModel;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Printing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using ModuloAdicional.My;

namespace ModuloAdicional
{
	// Token: 0x02000013 RID: 19
	[DesignerGenerated]
	public partial class frmDatosEmpresa : Form
	{
		// Token: 0x06000321 RID: 801 RVA: 0x0002BCAC File Offset: 0x0002A0AC
		public frmDatosEmpresa()
		{
			base.Load += this.frmDatosEmpresa_Load;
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

		// Token: 0x17000144 RID: 324
		// (get) Token: 0x06000324 RID: 804 RVA: 0x00003902 File Offset: 0x00001D02
		// (set) Token: 0x06000325 RID: 805 RVA: 0x0000390C File Offset: 0x00001D0C
		private Panel _Panel1;
		internal virtual Panel Panel1
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000145 RID: 325
		// (get) Token: 0x06000326 RID: 806 RVA: 0x00003915 File Offset: 0x00001D15
		// (set) Token: 0x06000327 RID: 807 RVA: 0x0002E4DC File Offset: 0x0002C8DC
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

		// Token: 0x17000146 RID: 326
		// (get) Token: 0x06000328 RID: 808 RVA: 0x0000391F File Offset: 0x00001D1F
		// (set) Token: 0x06000329 RID: 809 RVA: 0x00003929 File Offset: 0x00001D29
		private Label _Label1;
		internal virtual Label Label1
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000147 RID: 327
		// (get) Token: 0x0600032A RID: 810 RVA: 0x00003932 File Offset: 0x00001D32
		// (set) Token: 0x0600032B RID: 811 RVA: 0x0000393C File Offset: 0x00001D3C
		private Panel _Panel2;
		internal virtual Panel Panel2
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000148 RID: 328
		// (get) Token: 0x0600032C RID: 812 RVA: 0x00003945 File Offset: 0x00001D45
		// (set) Token: 0x0600032D RID: 813 RVA: 0x0002E520 File Offset: 0x0002C920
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

		// Token: 0x17000149 RID: 329
		// (get) Token: 0x0600032E RID: 814 RVA: 0x0000394F File Offset: 0x00001D4F
		// (set) Token: 0x0600032F RID: 815 RVA: 0x00003959 File Offset: 0x00001D59
		private Panel _Panel3;
		internal virtual Panel Panel3
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700014A RID: 330
		// (get) Token: 0x06000330 RID: 816 RVA: 0x00003962 File Offset: 0x00001D62
		// (set) Token: 0x06000331 RID: 817 RVA: 0x0002E564 File Offset: 0x0002C964
		private CheckBox _CheckBoxLeyenda2;
		internal virtual CheckBox CheckBoxLeyenda2
		{
			[CompilerGenerated]
			get
			{
				return this._CheckBoxLeyenda2;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.CheckBoxLeyenda2_CheckedChanged);
				CheckBox checkBox = this._CheckBoxLeyenda2;
				if (checkBox != null)
				{
					checkBox.CheckedChanged -= eventHandler;
				}
				this._CheckBoxLeyenda2 = value;
				checkBox = this._CheckBoxLeyenda2;
				if (checkBox != null)
				{
					checkBox.CheckedChanged += eventHandler;
				}
			}
		}

		// Token: 0x1700014B RID: 331
		// (get) Token: 0x06000332 RID: 818 RVA: 0x0000396C File Offset: 0x00001D6C
		// (set) Token: 0x06000333 RID: 819 RVA: 0x0002E5A8 File Offset: 0x0002C9A8
		private CheckBox _CheckBoxLeyenda1;
		internal virtual CheckBox CheckBoxLeyenda1
		{
			[CompilerGenerated]
			get
			{
				return this._CheckBoxLeyenda1;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.CheckBoxLeyenda1_CheckedChanged);
				CheckBox checkBox = this._CheckBoxLeyenda1;
				if (checkBox != null)
				{
					checkBox.CheckedChanged -= eventHandler;
				}
				this._CheckBoxLeyenda1 = value;
				checkBox = this._CheckBoxLeyenda1;
				if (checkBox != null)
				{
					checkBox.CheckedChanged += eventHandler;
				}
			}
		}

		// Token: 0x1700014C RID: 332
		// (get) Token: 0x06000334 RID: 820 RVA: 0x00003976 File Offset: 0x00001D76
		// (set) Token: 0x06000335 RID: 821 RVA: 0x0002E5EC File Offset: 0x0002C9EC
		private CheckBox _CheckBoxEstadoSuc;
		internal virtual CheckBox CheckBoxEstadoSuc
		{
			[CompilerGenerated]
			get
			{
				return this._CheckBoxEstadoSuc;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.CheckBoxEstadoSuc_CheckedChanged);
				CheckBox checkBox = this._CheckBoxEstadoSuc;
				if (checkBox != null)
				{
					checkBox.CheckedChanged -= eventHandler;
				}
				this._CheckBoxEstadoSuc = value;
				checkBox = this._CheckBoxEstadoSuc;
				if (checkBox != null)
				{
					checkBox.CheckedChanged += eventHandler;
				}
			}
		}

		// Token: 0x1700014D RID: 333
		// (get) Token: 0x06000336 RID: 822 RVA: 0x00003980 File Offset: 0x00001D80
		// (set) Token: 0x06000337 RID: 823 RVA: 0x0002E630 File Offset: 0x0002CA30
		private CheckBox _CheckBoxCiudadSuc;
		internal virtual CheckBox CheckBoxCiudadSuc
		{
			[CompilerGenerated]
			get
			{
				return this._CheckBoxCiudadSuc;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.CheckBoxCiudadSuc_CheckedChanged);
				CheckBox checkBox = this._CheckBoxCiudadSuc;
				if (checkBox != null)
				{
					checkBox.CheckedChanged -= eventHandler;
				}
				this._CheckBoxCiudadSuc = value;
				checkBox = this._CheckBoxCiudadSuc;
				if (checkBox != null)
				{
					checkBox.CheckedChanged += eventHandler;
				}
			}
		}

		// Token: 0x1700014E RID: 334
		// (get) Token: 0x06000338 RID: 824 RVA: 0x0000398A File Offset: 0x00001D8A
		// (set) Token: 0x06000339 RID: 825 RVA: 0x0002E674 File Offset: 0x0002CA74
		private CheckBox _CheckBoxCodigoPostalSuc;
		internal virtual CheckBox CheckBoxCodigoPostalSuc
		{
			[CompilerGenerated]
			get
			{
				return this._CheckBoxCodigoPostalSuc;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.CheckBoxCodigoPostalSuc_CheckedChanged);
				CheckBox checkBox = this._CheckBoxCodigoPostalSuc;
				if (checkBox != null)
				{
					checkBox.CheckedChanged -= eventHandler;
				}
				this._CheckBoxCodigoPostalSuc = value;
				checkBox = this._CheckBoxCodigoPostalSuc;
				if (checkBox != null)
				{
					checkBox.CheckedChanged += eventHandler;
				}
			}
		}

		// Token: 0x1700014F RID: 335
		// (get) Token: 0x0600033A RID: 826 RVA: 0x00003994 File Offset: 0x00001D94
		// (set) Token: 0x0600033B RID: 827 RVA: 0x0002E6B8 File Offset: 0x0002CAB8
		private CheckBox _CheckBoxDirSucursal;
		internal virtual CheckBox CheckBoxDirSucursal
		{
			[CompilerGenerated]
			get
			{
				return this._CheckBoxDirSucursal;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.CheckBoxDirSucursal_CheckedChanged);
				CheckBox checkBox = this._CheckBoxDirSucursal;
				if (checkBox != null)
				{
					checkBox.CheckedChanged -= eventHandler;
				}
				this._CheckBoxDirSucursal = value;
				checkBox = this._CheckBoxDirSucursal;
				if (checkBox != null)
				{
					checkBox.CheckedChanged += eventHandler;
				}
			}
		}

		// Token: 0x17000150 RID: 336
		// (get) Token: 0x0600033C RID: 828 RVA: 0x0000399E File Offset: 0x00001D9E
		// (set) Token: 0x0600033D RID: 829 RVA: 0x0002E6FC File Offset: 0x0002CAFC
		private CheckBox _CheckBoxTelefono;
		internal virtual CheckBox CheckBoxTelefono
		{
			[CompilerGenerated]
			get
			{
				return this._CheckBoxTelefono;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.CheckBoxTelefono_CheckedChanged);
				CheckBox checkBox = this._CheckBoxTelefono;
				if (checkBox != null)
				{
					checkBox.CheckedChanged -= eventHandler;
				}
				this._CheckBoxTelefono = value;
				checkBox = this._CheckBoxTelefono;
				if (checkBox != null)
				{
					checkBox.CheckedChanged += eventHandler;
				}
			}
		}

		// Token: 0x17000151 RID: 337
		// (get) Token: 0x0600033E RID: 830 RVA: 0x000039A8 File Offset: 0x00001DA8
		// (set) Token: 0x0600033F RID: 831 RVA: 0x0002E740 File Offset: 0x0002CB40
		private CheckBox _CheckBoxRFC;
		internal virtual CheckBox CheckBoxRFC
		{
			[CompilerGenerated]
			get
			{
				return this._CheckBoxRFC;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.CheckBoxRFC_CheckedChanged);
				CheckBox checkBox = this._CheckBoxRFC;
				if (checkBox != null)
				{
					checkBox.CheckedChanged -= eventHandler;
				}
				this._CheckBoxRFC = value;
				checkBox = this._CheckBoxRFC;
				if (checkBox != null)
				{
					checkBox.CheckedChanged += eventHandler;
				}
			}
		}

		// Token: 0x17000152 RID: 338
		// (get) Token: 0x06000340 RID: 832 RVA: 0x000039B2 File Offset: 0x00001DB2
		// (set) Token: 0x06000341 RID: 833 RVA: 0x0002E784 File Offset: 0x0002CB84
		private CheckBox _CheckBoxEstado;
		internal virtual CheckBox CheckBoxEstado
		{
			[CompilerGenerated]
			get
			{
				return this._CheckBoxEstado;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.CheckBoxEstado_CheckedChanged);
				CheckBox checkBox = this._CheckBoxEstado;
				if (checkBox != null)
				{
					checkBox.CheckedChanged -= eventHandler;
				}
				this._CheckBoxEstado = value;
				checkBox = this._CheckBoxEstado;
				if (checkBox != null)
				{
					checkBox.CheckedChanged += eventHandler;
				}
			}
		}

		// Token: 0x17000153 RID: 339
		// (get) Token: 0x06000342 RID: 834 RVA: 0x000039BC File Offset: 0x00001DBC
		// (set) Token: 0x06000343 RID: 835 RVA: 0x0002E7C8 File Offset: 0x0002CBC8
		private CheckBox _CheckBoxPais;
		internal virtual CheckBox CheckBoxPais
		{
			[CompilerGenerated]
			get
			{
				return this._CheckBoxPais;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.CheckBoxPais_CheckedChanged);
				CheckBox checkBox = this._CheckBoxPais;
				if (checkBox != null)
				{
					checkBox.CheckedChanged -= eventHandler;
				}
				this._CheckBoxPais = value;
				checkBox = this._CheckBoxPais;
				if (checkBox != null)
				{
					checkBox.CheckedChanged += eventHandler;
				}
			}
		}

		// Token: 0x17000154 RID: 340
		// (get) Token: 0x06000344 RID: 836 RVA: 0x000039C6 File Offset: 0x00001DC6
		// (set) Token: 0x06000345 RID: 837 RVA: 0x0002E80C File Offset: 0x0002CC0C
		private CheckBox _CheckBoxCP;
		internal virtual CheckBox CheckBoxCP
		{
			[CompilerGenerated]
			get
			{
				return this._CheckBoxCP;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.CheckBoxCP_CheckedChanged);
				CheckBox checkBox = this._CheckBoxCP;
				if (checkBox != null)
				{
					checkBox.CheckedChanged -= eventHandler;
				}
				this._CheckBoxCP = value;
				checkBox = this._CheckBoxCP;
				if (checkBox != null)
				{
					checkBox.CheckedChanged += eventHandler;
				}
			}
		}

		// Token: 0x17000155 RID: 341
		// (get) Token: 0x06000346 RID: 838 RVA: 0x000039D0 File Offset: 0x00001DD0
		// (set) Token: 0x06000347 RID: 839 RVA: 0x0002E850 File Offset: 0x0002CC50
		private CheckBox _CheckBoxCiudad;
		internal virtual CheckBox CheckBoxCiudad
		{
			[CompilerGenerated]
			get
			{
				return this._CheckBoxCiudad;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.CheckBoxCiudad_CheckedChanged);
				CheckBox checkBox = this._CheckBoxCiudad;
				if (checkBox != null)
				{
					checkBox.CheckedChanged -= eventHandler;
				}
				this._CheckBoxCiudad = value;
				checkBox = this._CheckBoxCiudad;
				if (checkBox != null)
				{
					checkBox.CheckedChanged += eventHandler;
				}
			}
		}

		// Token: 0x17000156 RID: 342
		// (get) Token: 0x06000348 RID: 840 RVA: 0x000039DA File Offset: 0x00001DDA
		// (set) Token: 0x06000349 RID: 841 RVA: 0x0002E894 File Offset: 0x0002CC94
		private CheckBox _CheckBoxDirFiscal;
		internal virtual CheckBox CheckBoxDirFiscal
		{
			[CompilerGenerated]
			get
			{
				return this._CheckBoxDirFiscal;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.CheckBoxDirFiscal_CheckedChanged);
				CheckBox checkBox = this._CheckBoxDirFiscal;
				if (checkBox != null)
				{
					checkBox.CheckedChanged -= eventHandler;
				}
				this._CheckBoxDirFiscal = value;
				checkBox = this._CheckBoxDirFiscal;
				if (checkBox != null)
				{
					checkBox.CheckedChanged += eventHandler;
				}
			}
		}

		// Token: 0x17000157 RID: 343
		// (get) Token: 0x0600034A RID: 842 RVA: 0x000039E4 File Offset: 0x00001DE4
		// (set) Token: 0x0600034B RID: 843 RVA: 0x0002E8D8 File Offset: 0x0002CCD8
		private CheckBox _CheckBoxRazonSocial;
		internal virtual CheckBox CheckBoxRazonSocial
		{
			[CompilerGenerated]
			get
			{
				return this._CheckBoxRazonSocial;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.CheckBoxRazonSocial_CheckedChanged);
				CheckBox checkBox = this._CheckBoxRazonSocial;
				if (checkBox != null)
				{
					checkBox.CheckedChanged -= eventHandler;
				}
				this._CheckBoxRazonSocial = value;
				checkBox = this._CheckBoxRazonSocial;
				if (checkBox != null)
				{
					checkBox.CheckedChanged += eventHandler;
				}
			}
		}

		// Token: 0x17000158 RID: 344
		// (get) Token: 0x0600034C RID: 844 RVA: 0x000039EE File Offset: 0x00001DEE
		// (set) Token: 0x0600034D RID: 845 RVA: 0x0002E91C File Offset: 0x0002CD1C
		private CheckBox _CheckBoxNombreComercial;
		internal virtual CheckBox CheckBoxNombreComercial
		{
			[CompilerGenerated]
			get
			{
				return this._CheckBoxNombreComercial;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.CheckBoxNombreComercial_CheckedChanged);
				CheckBox checkBox = this._CheckBoxNombreComercial;
				if (checkBox != null)
				{
					checkBox.CheckedChanged -= eventHandler;
				}
				this._CheckBoxNombreComercial = value;
				checkBox = this._CheckBoxNombreComercial;
				if (checkBox != null)
				{
					checkBox.CheckedChanged += eventHandler;
				}
			}
		}

		// Token: 0x17000159 RID: 345
		// (get) Token: 0x0600034E RID: 846 RVA: 0x000039F8 File Offset: 0x00001DF8
		// (set) Token: 0x0600034F RID: 847 RVA: 0x00003A02 File Offset: 0x00001E02
		private GroupBox _GroupBox1;
		internal virtual GroupBox GroupBox1
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700015A RID: 346
		// (get) Token: 0x06000350 RID: 848 RVA: 0x00003A0B File Offset: 0x00001E0B
		// (set) Token: 0x06000351 RID: 849 RVA: 0x0002E960 File Offset: 0x0002CD60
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

		// Token: 0x1700015B RID: 347
		// (get) Token: 0x06000352 RID: 850 RVA: 0x00003A15 File Offset: 0x00001E15
		// (set) Token: 0x06000353 RID: 851 RVA: 0x00003A1F File Offset: 0x00001E1F
		private Label _Label18;
		internal virtual Label Label18
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700015C RID: 348
		// (get) Token: 0x06000354 RID: 852 RVA: 0x00003A28 File Offset: 0x00001E28
		// (set) Token: 0x06000355 RID: 853 RVA: 0x0002E9A4 File Offset: 0x0002CDA4
		private CheckBox _CheckBoxImpresionTicket;
		internal virtual CheckBox CheckBoxImpresionTicket
		{
			[CompilerGenerated]
			get
			{
				return this._CheckBoxImpresionTicket;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.CheckBoxImpresionTicket_CheckedChanged);
				CheckBox checkBox = this._CheckBoxImpresionTicket;
				if (checkBox != null)
				{
					checkBox.CheckedChanged -= eventHandler;
				}
				this._CheckBoxImpresionTicket = value;
				checkBox = this._CheckBoxImpresionTicket;
				if (checkBox != null)
				{
					checkBox.CheckedChanged += eventHandler;
				}
			}
		}

		// Token: 0x1700015D RID: 349
		// (get) Token: 0x06000356 RID: 854 RVA: 0x00003A32 File Offset: 0x00001E32
		// (set) Token: 0x06000357 RID: 855 RVA: 0x00003A3C File Offset: 0x00001E3C
		private TextBox _txtLeyenda3;
		internal virtual TextBox txtLeyenda3
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700015E RID: 350
		// (get) Token: 0x06000358 RID: 856 RVA: 0x00003A45 File Offset: 0x00001E45
		// (set) Token: 0x06000359 RID: 857 RVA: 0x00003A4F File Offset: 0x00001E4F
		private Label _Label17;
		internal virtual Label Label17
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700015F RID: 351
		// (get) Token: 0x0600035A RID: 858 RVA: 0x00003A58 File Offset: 0x00001E58
		// (set) Token: 0x0600035B RID: 859 RVA: 0x00003A62 File Offset: 0x00001E62
		private TextBox _txtLeyenda2;
		internal virtual TextBox txtLeyenda2
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000160 RID: 352
		// (get) Token: 0x0600035C RID: 860 RVA: 0x00003A6B File Offset: 0x00001E6B
		// (set) Token: 0x0600035D RID: 861 RVA: 0x00003A75 File Offset: 0x00001E75
		private Label _Label16;
		internal virtual Label Label16
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000161 RID: 353
		// (get) Token: 0x0600035E RID: 862 RVA: 0x00003A7E File Offset: 0x00001E7E
		// (set) Token: 0x0600035F RID: 863 RVA: 0x00003A88 File Offset: 0x00001E88
		private TextBox _txtLeyenda1;
		internal virtual TextBox txtLeyenda1
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000162 RID: 354
		// (get) Token: 0x06000360 RID: 864 RVA: 0x00003A91 File Offset: 0x00001E91
		// (set) Token: 0x06000361 RID: 865 RVA: 0x00003A9B File Offset: 0x00001E9B
		private Label _Label15;
		internal virtual Label Label15
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000163 RID: 355
		// (get) Token: 0x06000362 RID: 866 RVA: 0x00003AA4 File Offset: 0x00001EA4
		// (set) Token: 0x06000363 RID: 867 RVA: 0x00003AAE File Offset: 0x00001EAE
		private TextBox _txtSucEstado;
		internal virtual TextBox txtSucEstado
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000164 RID: 356
		// (get) Token: 0x06000364 RID: 868 RVA: 0x00003AB7 File Offset: 0x00001EB7
		// (set) Token: 0x06000365 RID: 869 RVA: 0x00003AC1 File Offset: 0x00001EC1
		private TextBox _txtSucCodigoPostal;
		internal virtual TextBox txtSucCodigoPostal
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000165 RID: 357
		// (get) Token: 0x06000366 RID: 870 RVA: 0x00003ACA File Offset: 0x00001ECA
		// (set) Token: 0x06000367 RID: 871 RVA: 0x00003AD4 File Offset: 0x00001ED4
		private TextBox _txtSucCiudaad;
		internal virtual TextBox txtSucCiudaad
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000166 RID: 358
		// (get) Token: 0x06000368 RID: 872 RVA: 0x00003ADD File Offset: 0x00001EDD
		// (set) Token: 0x06000369 RID: 873 RVA: 0x00003AE7 File Offset: 0x00001EE7
		private TextBox _txtDirSucursal;
		internal virtual TextBox txtDirSucursal
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000167 RID: 359
		// (get) Token: 0x0600036A RID: 874 RVA: 0x00003AF0 File Offset: 0x00001EF0
		// (set) Token: 0x0600036B RID: 875 RVA: 0x00003AFA File Offset: 0x00001EFA
		private TextBox _TxtTelefono;
		internal virtual TextBox TxtTelefono
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000168 RID: 360
		// (get) Token: 0x0600036C RID: 876 RVA: 0x00003B03 File Offset: 0x00001F03
		// (set) Token: 0x0600036D RID: 877 RVA: 0x00003B0D File Offset: 0x00001F0D
		private TextBox _txtRFC;
		internal virtual TextBox txtRFC
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000169 RID: 361
		// (get) Token: 0x0600036E RID: 878 RVA: 0x00003B16 File Offset: 0x00001F16
		// (set) Token: 0x0600036F RID: 879 RVA: 0x00003B20 File Offset: 0x00001F20
		private TextBox _txtPais;
		internal virtual TextBox txtPais
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700016A RID: 362
		// (get) Token: 0x06000370 RID: 880 RVA: 0x00003B29 File Offset: 0x00001F29
		// (set) Token: 0x06000371 RID: 881 RVA: 0x00003B33 File Offset: 0x00001F33
		private TextBox _txtEstado;
		internal virtual TextBox txtEstado
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700016B RID: 363
		// (get) Token: 0x06000372 RID: 882 RVA: 0x00003B3C File Offset: 0x00001F3C
		// (set) Token: 0x06000373 RID: 883 RVA: 0x00003B46 File Offset: 0x00001F46
		private TextBox _txtCiudad;
		internal virtual TextBox txtCiudad
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700016C RID: 364
		// (get) Token: 0x06000374 RID: 884 RVA: 0x00003B4F File Offset: 0x00001F4F
		// (set) Token: 0x06000375 RID: 885 RVA: 0x00003B59 File Offset: 0x00001F59
		private TextBox _txtCodigoPostal;
		internal virtual TextBox txtCodigoPostal
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700016D RID: 365
		// (get) Token: 0x06000376 RID: 886 RVA: 0x00003B62 File Offset: 0x00001F62
		// (set) Token: 0x06000377 RID: 887 RVA: 0x00003B6C File Offset: 0x00001F6C
		private TextBox _txtDireccionFiscal;
		internal virtual TextBox txtDireccionFiscal
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700016E RID: 366
		// (get) Token: 0x06000378 RID: 888 RVA: 0x00003B75 File Offset: 0x00001F75
		// (set) Token: 0x06000379 RID: 889 RVA: 0x00003B7F File Offset: 0x00001F7F
		private TextBox _txtRazonSocial;
		internal virtual TextBox txtRazonSocial
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700016F RID: 367
		// (get) Token: 0x0600037A RID: 890 RVA: 0x00003B88 File Offset: 0x00001F88
		// (set) Token: 0x0600037B RID: 891 RVA: 0x00003B92 File Offset: 0x00001F92
		private TextBox _txtNombreComercial;
		internal virtual TextBox txtNombreComercial
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000170 RID: 368
		// (get) Token: 0x0600037C RID: 892 RVA: 0x00003B9B File Offset: 0x00001F9B
		// (set) Token: 0x0600037D RID: 893 RVA: 0x00003BA5 File Offset: 0x00001FA5
		private Label _Label14;
		internal virtual Label Label14
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000171 RID: 369
		// (get) Token: 0x0600037E RID: 894 RVA: 0x00003BAE File Offset: 0x00001FAE
		// (set) Token: 0x0600037F RID: 895 RVA: 0x00003BB8 File Offset: 0x00001FB8
		private Label _Label13;
		internal virtual Label Label13
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000172 RID: 370
		// (get) Token: 0x06000380 RID: 896 RVA: 0x00003BC1 File Offset: 0x00001FC1
		// (set) Token: 0x06000381 RID: 897 RVA: 0x00003BCB File Offset: 0x00001FCB
		private Label _Label12;
		internal virtual Label Label12
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000173 RID: 371
		// (get) Token: 0x06000382 RID: 898 RVA: 0x00003BD4 File Offset: 0x00001FD4
		// (set) Token: 0x06000383 RID: 899 RVA: 0x00003BDE File Offset: 0x00001FDE
		private Label _Label11;
		internal virtual Label Label11
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000174 RID: 372
		// (get) Token: 0x06000384 RID: 900 RVA: 0x00003BE7 File Offset: 0x00001FE7
		// (set) Token: 0x06000385 RID: 901 RVA: 0x00003BF1 File Offset: 0x00001FF1
		private Label _Label10;
		internal virtual Label Label10
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000175 RID: 373
		// (get) Token: 0x06000386 RID: 902 RVA: 0x00003BFA File Offset: 0x00001FFA
		// (set) Token: 0x06000387 RID: 903 RVA: 0x00003C04 File Offset: 0x00002004
		private Label _Label9;
		internal virtual Label Label9
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000176 RID: 374
		// (get) Token: 0x06000388 RID: 904 RVA: 0x00003C0D File Offset: 0x0000200D
		// (set) Token: 0x06000389 RID: 905 RVA: 0x00003C17 File Offset: 0x00002017
		private Label _Label8;
		internal virtual Label Label8
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000177 RID: 375
		// (get) Token: 0x0600038A RID: 906 RVA: 0x00003C20 File Offset: 0x00002020
		// (set) Token: 0x0600038B RID: 907 RVA: 0x00003C2A File Offset: 0x0000202A
		private Label _Label7;
		internal virtual Label Label7
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000178 RID: 376
		// (get) Token: 0x0600038C RID: 908 RVA: 0x00003C33 File Offset: 0x00002033
		// (set) Token: 0x0600038D RID: 909 RVA: 0x00003C3D File Offset: 0x0000203D
		private Label _Label6;
		internal virtual Label Label6
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000179 RID: 377
		// (get) Token: 0x0600038E RID: 910 RVA: 0x00003C46 File Offset: 0x00002046
		// (set) Token: 0x0600038F RID: 911 RVA: 0x00003C50 File Offset: 0x00002050
		private Label _Label5;
		internal virtual Label Label5
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700017A RID: 378
		// (get) Token: 0x06000390 RID: 912 RVA: 0x00003C59 File Offset: 0x00002059
		// (set) Token: 0x06000391 RID: 913 RVA: 0x00003C63 File Offset: 0x00002063
		private Label _Label4;
		internal virtual Label Label4
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700017B RID: 379
		// (get) Token: 0x06000392 RID: 914 RVA: 0x00003C6C File Offset: 0x0000206C
		// (set) Token: 0x06000393 RID: 915 RVA: 0x00003C76 File Offset: 0x00002076
		private Label _Label3;
		internal virtual Label Label3
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700017C RID: 380
		// (get) Token: 0x06000394 RID: 916 RVA: 0x00003C7F File Offset: 0x0000207F
		// (set) Token: 0x06000395 RID: 917 RVA: 0x00003C89 File Offset: 0x00002089
		private Label _Label2;
		internal virtual Label Label2
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700017D RID: 381
		// (get) Token: 0x06000396 RID: 918 RVA: 0x00003C92 File Offset: 0x00002092
		// (set) Token: 0x06000397 RID: 919 RVA: 0x0002E9E8 File Offset: 0x0002CDE8
		private CheckBox _CheckBoxLeyenda3;
		internal virtual CheckBox CheckBoxLeyenda3
		{
			[CompilerGenerated]
			get
			{
				return this._CheckBoxLeyenda3;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.CheckBoxLeyenda3_CheckedChanged);
				CheckBox checkBox = this._CheckBoxLeyenda3;
				if (checkBox != null)
				{
					checkBox.CheckedChanged -= eventHandler;
				}
				this._CheckBoxLeyenda3 = value;
				checkBox = this._CheckBoxLeyenda3;
				if (checkBox != null)
				{
					checkBox.CheckedChanged += eventHandler;
				}
			}
		}

		// Token: 0x1700017E RID: 382
		// (get) Token: 0x06000398 RID: 920 RVA: 0x00003C9C File Offset: 0x0000209C
		// (set) Token: 0x06000399 RID: 921 RVA: 0x00003CA6 File Offset: 0x000020A6
		private Label _Label19;
		internal virtual Label Label19
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700017F RID: 383
		// (get) Token: 0x0600039A RID: 922 RVA: 0x00003CAF File Offset: 0x000020AF
		// (set) Token: 0x0600039B RID: 923 RVA: 0x0002EA2C File Offset: 0x0002CE2C
		private CheckBox _CheckBox_ImprimeCompuestos;
		internal virtual CheckBox CheckBox_ImprimeCompuestos
		{
			[CompilerGenerated]
			get
			{
				return this._CheckBox_ImprimeCompuestos;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.CheckBox_ImprimeCompuestos_CheckedChanged);
				CheckBox checkBox = this._CheckBox_ImprimeCompuestos;
				if (checkBox != null)
				{
					checkBox.CheckedChanged -= eventHandler;
				}
				this._CheckBox_ImprimeCompuestos = value;
				checkBox = this._CheckBox_ImprimeCompuestos;
				if (checkBox != null)
				{
					checkBox.CheckedChanged += eventHandler;
				}
			}
		}

		// Token: 0x17000180 RID: 384
		// (get) Token: 0x0600039C RID: 924 RVA: 0x00003CB9 File Offset: 0x000020B9
		// (set) Token: 0x0600039D RID: 925 RVA: 0x0002EA70 File Offset: 0x0002CE70
		private CheckBox _CheckBox_AgrupaTickets;
		internal virtual CheckBox CheckBox_AgrupaTickets
		{
			[CompilerGenerated]
			get
			{
				return this._CheckBox_AgrupaTickets;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.CheckBox_AgrupaTickets_CheckedChanged);
				CheckBox checkBox = this._CheckBox_AgrupaTickets;
				if (checkBox != null)
				{
					checkBox.CheckedChanged -= eventHandler;
				}
				this._CheckBox_AgrupaTickets = value;
				checkBox = this._CheckBox_AgrupaTickets;
				if (checkBox != null)
				{
					checkBox.CheckedChanged += eventHandler;
				}
			}
		}

		// Token: 0x17000181 RID: 385
		// (get) Token: 0x0600039E RID: 926 RVA: 0x00003CC3 File Offset: 0x000020C3
		// (set) Token: 0x0600039F RID: 927 RVA: 0x0002EAB4 File Offset: 0x0002CEB4
		private Button _btnPruebaPrint;
		internal virtual Button btnPruebaPrint
		{
			[CompilerGenerated]
			get
			{
				return this._btnPruebaPrint;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.btnPruebaPrint_Click);
				Button button = this._btnPruebaPrint;
				if (button != null)
				{
					button.Click -= eventHandler;
				}
				this._btnPruebaPrint = value;
				button = this._btnPruebaPrint;
				if (button != null)
				{
					button.Click += eventHandler;
				}
			}
		}

		// Token: 0x060003A0 RID: 928 RVA: 0x00003CCD File Offset: 0x000020CD
		private void PictureBox3_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x060003A1 RID: 929 RVA: 0x0002EAF8 File Offset: 0x0002CEF8
		private void Button1_Click(object sender, EventArgs e)
		{
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			string text = string.Concat(new string[]
			{
				"UPDATE Bb set a = '",
				Tools.Encriptar(this.txtNombreComercial.Text.Trim()),
				"' , b= '",
				Tools.Encriptar(this.txtRazonSocial.Text.Trim()),
				"' , c='",
				Tools.Encriptar(this.txtDireccionFiscal.Text.Trim()),
				"' , d='",
				Tools.Encriptar(this.txtCodigoPostal.Text.Trim()),
				"' , e = '",
				Tools.Encriptar(this.txtCiudad.Text.Trim()),
				"' ,\r\n                    f='",
				Tools.Encriptar(this.txtEstado.Text.Trim()),
				"' , g ='",
				Tools.Encriptar(this.txtPais.Text.Trim()),
				"' , h='",
				Tools.Encriptar(this.txtRFC.Text.Trim()),
				"' , i='",
				Tools.Encriptar(this.TxtTelefono.Text.Trim()),
				"' , j='",
				Tools.Encriptar(this.txtDirSucursal.Text.Trim()),
				"' , k='",
				Tools.Encriptar(this.txtSucCiudaad.Text.Trim()),
				"' , l='",
				Tools.Encriptar(this.txtSucEstado.Text.Trim()),
				"' ,  m='",
				Tools.Encriptar(this.txtSucCodigoPostal.Text.Trim()),
				"' , n='",
				Tools.Encriptar(this.txtLeyenda1.Text.Trim()),
				"' , o='",
				Tools.Encriptar(this.txtLeyenda2.Text.Trim()),
				"' , p='",
				Tools.Encriptar(this.txtLeyenda3.Text.Trim()),
				"'"
			});
			sqlQuery_Conn.execQuery_conn(text);
			text = "Update H set af='" + Tools.Encriptar(this.ComboBox1.Text.Trim()) + "'";
			sqlQuery_Conn.execQuery_conn(text);
			base.Close();
			MyProject.Forms.main.btnEmpresa.BackColor = SystemColors.InactiveCaption;
		}

		// Token: 0x060003A2 RID: 930 RVA: 0x0002ED90 File Offset: 0x0002D190
		public void MostrarDatosAlmacenados()
		{
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			string text = "Select ISNULL(a,'') , ISNULL(b,'') , ISNULL(c,''), ISNULL(d,''), ISNULL(e,''), ISNULL(f,'') , ISNULL(g,'') , ISNULL(h,''), ISNULL(i,''), ISNULL(j,'') , ISNULL(k,'') ,  ISNULL(m,'') ,ISNULL(n,'') , ISNULL(o,'') , ISNULL(p,'') , ISNULL(l,'') from Bb";
			SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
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
				this.txtNombreComercial.Text = text2.ToString();
				this.txtRazonSocial.Text = text3.ToString();
				this.txtDireccionFiscal.Text = text4.ToString();
				this.txtCodigoPostal.Text = text5.ToString();
				this.txtCiudad.Text = text6.ToString();
				this.txtEstado.Text = text7.ToString();
				this.txtPais.Text = text8.ToString();
				this.txtRFC.Text = text9.ToString();
				this.TxtTelefono.Text = text10.ToString();
				this.txtDirSucursal.Text = text11.ToString();
				this.txtSucCiudaad.Text = text12.ToString();
				this.txtSucCodigoPostal.Text = text13.ToString();
				this.txtLeyenda1.Text = text14.ToString();
				this.txtLeyenda2.Text = text15.ToString();
				this.txtLeyenda3.Text = text16.ToString();
				this.txtSucEstado.Text = text17.ToString();
			}
			sqlDataReader.Close();
			bool flag2 = Operators.CompareString(this.txtNombreComercial.Text, "", false) == 0;
			if (flag2)
			{
				this.CheckBoxNombreComercial.Checked = false;
				this.txtNombreComercial.Enabled = false;
			}
			else
			{
				this.CheckBoxNombreComercial.Checked = true;
				this.txtNombreComercial.Enabled = true;
			}
			bool flag3 = Operators.CompareString(this.txtRazonSocial.Text, "", false) == 0;
			if (flag3)
			{
				this.CheckBoxRazonSocial.Checked = false;
				this.txtRazonSocial.Enabled = false;
			}
			else
			{
				this.CheckBoxRazonSocial.Checked = true;
				this.txtRazonSocial.Enabled = true;
			}
			bool flag4 = Operators.CompareString(this.txtDireccionFiscal.Text, "", false) == 0;
			if (flag4)
			{
				this.CheckBoxDirFiscal.Checked = false;
				this.txtDireccionFiscal.Enabled = false;
			}
			else
			{
				this.CheckBoxDirFiscal.Checked = true;
				this.txtDireccionFiscal.Enabled = true;
			}
			bool flag5 = Operators.CompareString(this.txtCodigoPostal.Text, "", false) == 0;
			if (flag5)
			{
				this.CheckBoxCP.Checked = false;
				this.txtCodigoPostal.Enabled = false;
			}
			else
			{
				this.CheckBoxCP.Checked = true;
				this.txtCodigoPostal.Enabled = true;
			}
			bool flag6 = Operators.CompareString(this.txtCiudad.Text, "", false) == 0;
			if (flag6)
			{
				this.CheckBoxCiudad.Checked = false;
				this.txtCiudad.Enabled = false;
			}
			else
			{
				this.CheckBoxCiudad.Checked = true;
				this.txtCiudad.Enabled = true;
			}
			bool flag7 = Operators.CompareString(this.txtEstado.Text, "", false) == 0;
			if (flag7)
			{
				this.CheckBoxEstado.Checked = false;
				this.txtEstado.Enabled = false;
			}
			else
			{
				this.CheckBoxEstado.Checked = true;
				this.txtEstado.Enabled = true;
			}
			bool flag8 = Operators.CompareString(this.txtPais.Text, "", false) == 0;
			if (flag8)
			{
				this.CheckBoxPais.Checked = false;
				this.txtPais.Enabled = false;
			}
			else
			{
				this.CheckBoxPais.Checked = true;
				this.txtPais.Enabled = true;
			}
			bool flag9 = Operators.CompareString(this.txtRFC.Text, "", false) == 0;
			if (flag9)
			{
				this.CheckBoxRFC.Checked = false;
				this.txtRFC.Enabled = false;
			}
			else
			{
				this.CheckBoxRFC.Checked = true;
				this.txtRFC.Enabled = true;
			}
			bool flag10 = Operators.CompareString(this.TxtTelefono.Text, "", false) == 0;
			if (flag10)
			{
				this.CheckBoxTelefono.Checked = false;
				this.TxtTelefono.Enabled = false;
			}
			else
			{
				this.CheckBoxTelefono.Checked = true;
				this.TxtTelefono.Enabled = true;
			}
			bool flag11 = Operators.CompareString(this.txtDirSucursal.Text, "", false) == 0;
			if (flag11)
			{
				this.CheckBoxDirSucursal.Checked = false;
				this.txtDirSucursal.Enabled = false;
			}
			else
			{
				this.CheckBoxDirSucursal.Checked = true;
				this.txtDirSucursal.Enabled = true;
			}
			bool flag12 = Operators.CompareString(this.txtSucCiudaad.Text, "", false) == 0;
			if (flag12)
			{
				this.CheckBoxCiudadSuc.Checked = false;
				this.txtSucCiudaad.Enabled = false;
			}
			else
			{
				this.CheckBoxCiudadSuc.Checked = true;
				this.txtSucCiudaad.Enabled = true;
			}
			bool flag13 = Operators.CompareString(this.txtSucCodigoPostal.Text, "", false) == 0;
			if (flag13)
			{
				this.CheckBoxCodigoPostalSuc.Checked = false;
				this.txtSucCodigoPostal.Enabled = false;
			}
			else
			{
				this.CheckBoxCodigoPostalSuc.Checked = true;
				this.txtSucCodigoPostal.Enabled = true;
			}
			bool flag14 = Operators.CompareString(this.txtLeyenda1.Text, "", false) == 0;
			if (flag14)
			{
				this.CheckBoxLeyenda1.Checked = false;
				this.txtLeyenda1.Enabled = false;
			}
			else
			{
				this.CheckBoxLeyenda1.Checked = true;
				this.txtLeyenda1.Enabled = true;
			}
			bool flag15 = Operators.CompareString(this.txtLeyenda2.Text, "", false) == 0;
			if (flag15)
			{
				this.CheckBoxLeyenda2.Checked = false;
				this.txtLeyenda2.Enabled = false;
			}
			else
			{
				this.CheckBoxLeyenda2.Checked = true;
				this.txtLeyenda2.Enabled = true;
			}
			bool flag16 = Operators.CompareString(this.txtLeyenda3.Text, "", false) == 0;
			if (flag16)
			{
				this.CheckBoxLeyenda3.Checked = false;
				this.txtLeyenda3.Enabled = false;
			}
			else
			{
				this.CheckBoxLeyenda3.Checked = true;
				this.txtLeyenda3.Enabled = true;
			}
			bool flag17 = Operators.CompareString(this.txtSucEstado.Text, "", false) == 0;
			if (flag17)
			{
				this.CheckBoxEstadoSuc.Checked = false;
				this.txtSucEstado.Enabled = false;
			}
			else
			{
				this.CheckBoxEstadoSuc.Checked = true;
				this.txtSucEstado.Enabled = true;
			}
		}

		// Token: 0x060003A3 RID: 931 RVA: 0x0002F604 File Offset: 0x0002DA04
		private void frmDatosEmpresa_Load(object sender, EventArgs e)
		{
			this.MostrarDatosAlmacenados();
			this.LlenarComboboxImpresorasTicket();
			this.btnPruebaPrint.Enabled = false;
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			string text = "SELECT ae from H";
			SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
			bool flag = sqlDataReader.Read();
			if (flag)
			{
				int num = Conversions.ToInteger(Tools.Desencriptar(sqlDataReader[0].ToString().Trim()));
				bool flag2 = (double)num == Conversions.ToDouble("0");
				if (flag2)
				{
					this.CheckBoxImpresionTicket.Checked = false;
				}
				bool flag3 = (double)num == Conversions.ToDouble("1");
				if (flag3)
				{
					this.CheckBoxImpresionTicket.Checked = true;
				}
			}
			text = "SELECT af from H";
			sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
			bool hasRows = sqlDataReader.HasRows;
			if (hasRows)
			{
				while (sqlDataReader.Read())
				{
					string text2 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
					bool flag4 = Operators.CompareString(text2, "", false) == 0;
					if (!flag4)
					{
						this.ComboBox1.Text = text2.ToString();
						this.btnPruebaPrint.Enabled = true;
					}
				}
			}
			text = "SELECT ag from H";
			sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
			bool hasRows2 = sqlDataReader.HasRows;
			if (hasRows2)
			{
				while (sqlDataReader.Read())
				{
					string text3 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
					bool flag5 = Operators.CompareString(text3, "1", false) == 0;
					if (flag5)
					{
						this.CheckBox_AgrupaTickets.Checked = true;
					}
					else
					{
						this.CheckBox_AgrupaTickets.Checked = false;
					}
				}
			}
			text = "SELECT ah from H";
			sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
			bool hasRows3 = sqlDataReader.HasRows;
			if (hasRows3)
			{
				while (sqlDataReader.Read())
				{
					string text4 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
					bool flag6 = Operators.CompareString(text4, "1", false) == 0;
					if (flag6)
					{
						this.CheckBox_ImprimeCompuestos.Checked = true;
					}
					else
					{
						this.CheckBox_ImprimeCompuestos.Checked = false;
					}
				}
			}
		}

		// Token: 0x060003A4 RID: 932 RVA: 0x00003CD7 File Offset: 0x000020D7
		public void LlenarComboboxImpresorasTicket()
		{
			this.ComboBox1.Items.Clear();
			this.obtener_impresoras(this.ComboBox1);
		}

		// Token: 0x060003A5 RID: 933 RVA: 0x0002F848 File Offset: 0x0002DC48
		private void CheckBoxImpresionTicket_CheckedChanged(object sender, EventArgs e)
		{
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			string text = "0";
			string text2 = "1";
			bool @checked = this.CheckBoxImpresionTicket.Checked;
			if (@checked)
			{
				string text3 = "UPDATE H set ae='" + Tools.Encriptar(text2.ToString().Trim()) + "'";
				sqlQuery_Conn.execQuery_conn(text3);
			}
			else
			{
				string text3 = "UPDATE H set ae='" + Tools.Encriptar(text.ToString().Trim()) + "'";
				sqlQuery_Conn.execQuery_conn(text3);
			}
		}

		// Token: 0x060003A6 RID: 934 RVA: 0x0002F8D0 File Offset: 0x0002DCD0
		public void MostrarStatusTicket()
		{
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			string text = "SELECT TIcketVenta from Parametro";
			SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
			bool flag = sqlDataReader.Read();
			if (flag)
			{
				int num = Conversions.ToInteger(Tools.Desencriptar(sqlDataReader[0].ToString().Trim()));
				bool flag2 = (double)num == Conversions.ToDouble("0");
				if (flag2)
				{
					this.CheckBoxImpresionTicket.Checked = false;
				}
				bool flag3 = (double)num == Conversions.ToDouble("1");
				if (flag3)
				{
					this.CheckBoxImpresionTicket.Checked = true;
				}
			}
			sqlDataReader.Close();
		}

		// Token: 0x060003A7 RID: 935 RVA: 0x0002F970 File Offset: 0x0002DD70
		private void CheckBoxNombreComercial_CheckedChanged(object sender, EventArgs e)
		{
			bool flag = !this.CheckBoxNombreComercial.Checked;
			if (flag)
			{
				this.txtNombreComercial.Enabled = false;
				this.txtNombreComercial.Clear();
			}
			bool @checked = this.CheckBoxNombreComercial.Checked;
			if (@checked)
			{
				this.txtNombreComercial.Enabled = true;
			}
		}

		// Token: 0x060003A8 RID: 936 RVA: 0x0002F9CC File Offset: 0x0002DDCC
		private void CheckBoxRazonSocial_CheckedChanged(object sender, EventArgs e)
		{
			bool flag = !this.CheckBoxRazonSocial.Checked;
			if (flag)
			{
				this.txtRazonSocial.Enabled = false;
				this.txtRazonSocial.Clear();
			}
			bool @checked = this.CheckBoxRazonSocial.Checked;
			if (@checked)
			{
				this.txtRazonSocial.Enabled = true;
			}
		}

		// Token: 0x060003A9 RID: 937 RVA: 0x0002FA28 File Offset: 0x0002DE28
		private void CheckBoxDirFiscal_CheckedChanged(object sender, EventArgs e)
		{
			bool flag = !this.CheckBoxDirFiscal.Checked;
			if (flag)
			{
				this.txtDireccionFiscal.Enabled = false;
				this.txtDireccionFiscal.Clear();
			}
			bool @checked = this.CheckBoxDirFiscal.Checked;
			if (@checked)
			{
				this.txtDireccionFiscal.Enabled = true;
			}
		}

		// Token: 0x060003AA RID: 938 RVA: 0x0002FA84 File Offset: 0x0002DE84
		private void CheckBoxCP_CheckedChanged(object sender, EventArgs e)
		{
			bool flag = !this.CheckBoxCP.Checked;
			if (flag)
			{
				this.txtCodigoPostal.Enabled = false;
				this.txtCodigoPostal.Clear();
			}
			bool @checked = this.CheckBoxCP.Checked;
			if (@checked)
			{
				this.txtCodigoPostal.Enabled = true;
			}
		}

		// Token: 0x060003AB RID: 939 RVA: 0x0002FAE0 File Offset: 0x0002DEE0
		private void CheckBoxEstado_CheckedChanged(object sender, EventArgs e)
		{
			bool flag = !this.CheckBoxEstado.Checked;
			if (flag)
			{
				this.txtEstado.Enabled = false;
				this.txtEstado.Clear();
			}
			bool @checked = this.CheckBoxEstado.Checked;
			if (@checked)
			{
				this.txtEstado.Enabled = true;
			}
		}

		// Token: 0x060003AC RID: 940 RVA: 0x0002FB3C File Offset: 0x0002DF3C
		private void CheckBoxRFC_CheckedChanged(object sender, EventArgs e)
		{
			bool flag = !this.CheckBoxRFC.Checked;
			if (flag)
			{
				this.txtRFC.Enabled = false;
				this.txtRFC.Clear();
			}
			bool @checked = this.CheckBoxRFC.Checked;
			if (@checked)
			{
				this.txtRFC.Enabled = true;
			}
		}

		// Token: 0x060003AD RID: 941 RVA: 0x0002FB98 File Offset: 0x0002DF98
		private void CheckBoxCiudad_CheckedChanged(object sender, EventArgs e)
		{
			bool flag = !this.CheckBoxCiudad.Checked;
			if (flag)
			{
				this.txtCiudad.Enabled = false;
				this.txtCiudad.Clear();
			}
			bool @checked = this.CheckBoxCiudad.Checked;
			if (@checked)
			{
				this.txtCiudad.Enabled = true;
			}
		}

		// Token: 0x060003AE RID: 942 RVA: 0x0002FBF4 File Offset: 0x0002DFF4
		private void CheckBoxPais_CheckedChanged(object sender, EventArgs e)
		{
			bool flag = !this.CheckBoxPais.Checked;
			if (flag)
			{
				this.txtPais.Enabled = false;
				this.txtPais.Clear();
			}
			bool @checked = this.CheckBoxPais.Checked;
			if (@checked)
			{
				this.txtPais.Enabled = true;
			}
		}

		// Token: 0x060003AF RID: 943 RVA: 0x0002FC50 File Offset: 0x0002E050
		private void CheckBoxTelefono_CheckedChanged(object sender, EventArgs e)
		{
			bool flag = !this.CheckBoxTelefono.Checked;
			if (flag)
			{
				this.TxtTelefono.Enabled = false;
				this.TxtTelefono.Clear();
			}
			bool @checked = this.CheckBoxTelefono.Checked;
			if (@checked)
			{
				this.TxtTelefono.Enabled = true;
			}
		}

		// Token: 0x060003B0 RID: 944 RVA: 0x0002FCAC File Offset: 0x0002E0AC
		private void CheckBoxDirSucursal_CheckedChanged(object sender, EventArgs e)
		{
			bool flag = !this.CheckBoxDirSucursal.Checked;
			if (flag)
			{
				this.txtDirSucursal.Enabled = false;
				this.txtDirSucursal.Clear();
			}
			bool @checked = this.CheckBoxDirSucursal.Checked;
			if (@checked)
			{
				this.txtDirSucursal.Enabled = true;
			}
		}

		// Token: 0x060003B1 RID: 945 RVA: 0x0002FD08 File Offset: 0x0002E108
		private void CheckBoxCiudadSuc_CheckedChanged(object sender, EventArgs e)
		{
			bool flag = !this.CheckBoxCiudadSuc.Checked;
			if (flag)
			{
				this.txtSucCiudaad.Enabled = false;
				this.txtSucCiudaad.Clear();
			}
			bool @checked = this.CheckBoxCiudadSuc.Checked;
			if (@checked)
			{
				this.txtSucCiudaad.Enabled = true;
			}
		}

		// Token: 0x060003B2 RID: 946 RVA: 0x0002FD64 File Offset: 0x0002E164
		private void CheckBoxEstadoSuc_CheckedChanged(object sender, EventArgs e)
		{
			bool flag = !this.CheckBoxEstadoSuc.Checked;
			if (flag)
			{
				this.txtSucEstado.Enabled = false;
				this.txtSucEstado.Clear();
			}
			bool @checked = this.CheckBoxEstadoSuc.Checked;
			if (@checked)
			{
				this.txtSucEstado.Enabled = true;
			}
		}

		// Token: 0x060003B3 RID: 947 RVA: 0x0002FDC0 File Offset: 0x0002E1C0
		private void CheckBoxCodigoPostalSuc_CheckedChanged(object sender, EventArgs e)
		{
			bool flag = !this.CheckBoxCodigoPostalSuc.Checked;
			if (flag)
			{
				this.txtSucCodigoPostal.Enabled = false;
				this.txtSucCodigoPostal.Clear();
			}
			bool @checked = this.CheckBoxCodigoPostalSuc.Checked;
			if (@checked)
			{
				this.txtSucCodigoPostal.Enabled = true;
			}
		}

		// Token: 0x060003B4 RID: 948 RVA: 0x0002FE1C File Offset: 0x0002E21C
		private void CheckBoxLeyenda1_CheckedChanged(object sender, EventArgs e)
		{
			bool flag = !this.CheckBoxLeyenda1.Checked;
			if (flag)
			{
				this.txtLeyenda1.Enabled = false;
				this.txtLeyenda1.Clear();
			}
			bool @checked = this.CheckBoxLeyenda1.Checked;
			if (@checked)
			{
				this.txtLeyenda1.Enabled = true;
			}
		}

		// Token: 0x060003B5 RID: 949 RVA: 0x0002FE78 File Offset: 0x0002E278
		private void CheckBoxLeyenda2_CheckedChanged(object sender, EventArgs e)
		{
			bool flag = !this.CheckBoxLeyenda2.Checked;
			if (flag)
			{
				this.txtLeyenda2.Enabled = false;
				this.txtLeyenda2.Clear();
			}
			bool @checked = this.CheckBoxLeyenda2.Checked;
			if (@checked)
			{
				this.txtLeyenda2.Enabled = true;
			}
		}

		// Token: 0x060003B6 RID: 950 RVA: 0x0002FED4 File Offset: 0x0002E2D4
		private void CheckBoxLeyenda3_CheckedChanged(object sender, EventArgs e)
		{
			bool flag = !this.CheckBoxLeyenda3.Checked;
			if (flag)
			{
				this.txtLeyenda3.Enabled = false;
				this.txtLeyenda3.Clear();
			}
			bool @checked = this.CheckBoxLeyenda3.Checked;
			if (@checked)
			{
				this.txtLeyenda3.Enabled = true;
			}
		}

		// Token: 0x060003B7 RID: 951 RVA: 0x0002FF30 File Offset: 0x0002E330
		public void obtener_impresoras(object sender)
		{
			PrintDocument printDocument = new PrintDocument();
			string printerName = printDocument.PrinterSettings.PrinterName;
			checked
			{
				int num = PrinterSettings.InstalledPrinters.Count - 1;
				for (int i = 0; i <= num; i++)
				{
					NewLateBinding.LateCall(NewLateBinding.LateGet(sender, null, "Items", new object[0], null, null, null), null, "Add", new object[] { PrinterSettings.InstalledPrinters[i].ToString() }, null, null, null, true);
				}
				object objectValue = default(object);
				object obj = default(object);
				bool flag = ObjectFlowControl.ForLoopControl.ForLoopInitObj(objectValue, 0, Operators.SubtractObject(NewLateBinding.LateGet(NewLateBinding.LateGet(sender, null, "Items", new object[0], null, null, null), null, "Count", new object[0], null, null, null), 1), 1, ref obj, ref objectValue);
				if (flag)
				{
					do
					{
						object[] array;
						bool[] array2;
						object obj2 = NewLateBinding.LateGet(NewLateBinding.LateGet(sender, null, "Items", new object[0], null, null, null), null, "Item", array = new object[] { objectValue }, null, null, array2 = new bool[] { true });
						if (array2[0])
						{
							objectValue = RuntimeHelpers.GetObjectValue(array[0]);
						}
						bool flag2 = Operators.CompareString(obj2.ToString(), printerName, false) == 0;
						if (flag2)
						{
							NewLateBinding.LateSet(sender, null, "SelectedIndex", new object[] { objectValue }, null, null);
						}
					}
					while (ObjectFlowControl.ForLoopControl.ForNextCheckObj(objectValue, obj, ref objectValue));
				}
			}
		}

		// Token: 0x060003B8 RID: 952 RVA: 0x00003CF8 File Offset: 0x000020F8
		private void ComboBox1_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.btnPruebaPrint.Enabled = true;
		}

		// Token: 0x060003B9 RID: 953 RVA: 0x00030094 File Offset: 0x0002E494
		private void CheckBox_AgrupaTickets_CheckedChanged(object sender, EventArgs e)
		{
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			string text = "0";
			string text2 = "1";
			bool @checked = this.CheckBox_AgrupaTickets.Checked;
			if (@checked)
			{
				string text3 = "Update H set ag='" + Tools.Encriptar(text2.ToString().Trim()) + "'";
				sqlQuery_Conn.execQuery_conn(text3);
			}
			bool flag = !this.CheckBox_AgrupaTickets.Checked;
			if (flag)
			{
				string text3 = "Update H set ag='" + Tools.Encriptar(text.ToString().Trim()) + "'";
				sqlQuery_Conn.execQuery_conn(text3);
			}
		}

		// Token: 0x060003BA RID: 954 RVA: 0x00030130 File Offset: 0x0002E530
		private void CheckBox_ImprimeCompuestos_CheckedChanged(object sender, EventArgs e)
		{
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			string text = "0";
			string text2 = "1";
			bool @checked = this.CheckBox_ImprimeCompuestos.Checked;
			if (@checked)
			{
				string text3 = "Update H set ah='" + Tools.Encriptar(text2.ToString().Trim()) + "'";
				sqlQuery_Conn.execQuery_conn(text3);
			}
			bool flag = !this.CheckBox_ImprimeCompuestos.Checked;
			if (flag)
			{
				string text3 = "Update H set ah='" + Tools.Encriptar(text.ToString().Trim()) + "'";
				sqlQuery_Conn.execQuery_conn(text3);
			}
		}

		// Token: 0x060003BB RID: 955 RVA: 0x00003D08 File Offset: 0x00002108
		private void btnPruebaPrint_Click(object sender, EventArgs e)
		{
			this.PrintingOutTicketVenta();
		}

		// Token: 0x060003BC RID: 956 RVA: 0x000301CC File Offset: 0x0002E5CC
		public void PrintingOutTicketVenta()
		{
			PrintDialog printDialog = new PrintDialog();
			string text = ":\r\n";
			text += "PRUEBA DE IMPRESION\r\n";
			text = text + "IMPRESORA:" + this.ComboBox1.Text + "\r\n";
			text += "PRUEBA FINALIZADA EXITOSAMENTE\r\n";
			string text2 = this.ComboBox1.Text;
			printDialog.PrinterSettings.PrinterName = text2.ToString();
			try
			{
				RawPrinterHelper.SendStringToPrinter(printDialog.PrinterSettings.PrinterName, text + this.CortePapel);
			}
			catch (Exception ex)
			{
				Interaction.MsgBox("Error de impresión", MsgBoxStyle.OkOnly, null);
			}
		}

		// Token: 0x0400019A RID: 410
		public string sess_ESC;

		// Token: 0x0400019B RID: 411
		public string sess_EPSON_BOLD_ON;

		// Token: 0x0400019C RID: 412
		public string sess_EPSON_BOLD_OFF;

		// Token: 0x0400019D RID: 413
		public string sess_STAR_BOLD_ON;

		// Token: 0x0400019E RID: 414
		public string sess_STAR_BOLD_OFF;

		// Token: 0x0400019F RID: 415
		public string CortePapel;

		// Token: 0x040001A0 RID: 416
		public string DobleAlto;

		// Token: 0x040001A1 RID: 417
		public string DobleAlto_OFF;

		// Token: 0x040001A2 RID: 418
		public string DobleAncho_ON;

		// Token: 0x040001A3 RID: 419
		public string DobleAncho_OFF;

		// Token: 0x040001A4 RID: 420
		public string eCentro;

		// Token: 0x040001A5 RID: 421
		public string eCentro_OFF;

		// Token: 0x040001A6 RID: 422
		public string eRight;

		// Token: 0x040001A7 RID: 423
		public const string eLeft = "\u001b@";

		// Token: 0x040001A8 RID: 424
		public string sess_PRINT_BOLD_ON;

		// Token: 0x040001A9 RID: 425
		public string sess_PRINT_BOLD_OFF;
	}
}




