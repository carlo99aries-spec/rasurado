using System;
using System.Collections;
using System.ComponentModel;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.Office.Interop.Excel;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using ModuloAdicional.My;

namespace ModuloAdicional
{
	// Token: 0x02000025 RID: 37
	[DesignerGenerated]
	public partial class frmReportes : Form
	{
		// Token: 0x06001168 RID: 4456 RVA: 0x0000AE55 File Offset: 0x00009255
		public frmReportes()
		{
			base.Load += this.frmReportes_Load;
			this.InitializeComponent();
			Theme.Apply(this);
		}

		// Token: 0x1700074D RID: 1869
		// (get) Token: 0x0600116B RID: 4459 RVA: 0x0000AE75 File Offset: 0x00009275
		// (set) Token: 0x0600116C RID: 4460 RVA: 0x0000AE7F File Offset: 0x0000927F
		private Panel _Panel1;
		internal virtual Panel Panel1
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700074E RID: 1870
		// (get) Token: 0x0600116D RID: 4461 RVA: 0x0000AE88 File Offset: 0x00009288
		// (set) Token: 0x0600116E RID: 4462 RVA: 0x0016C5A4 File Offset: 0x0016A9A4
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

		// Token: 0x1700074F RID: 1871
		// (get) Token: 0x0600116F RID: 4463 RVA: 0x0000AE92 File Offset: 0x00009292
		// (set) Token: 0x06001170 RID: 4464 RVA: 0x0016C5E8 File Offset: 0x0016A9E8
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

		// Token: 0x17000750 RID: 1872
		// (get) Token: 0x06001171 RID: 4465 RVA: 0x0000AE9C File Offset: 0x0000929C
		// (set) Token: 0x06001172 RID: 4466 RVA: 0x0000AEA6 File Offset: 0x000092A6
		private Label _Label27;
		internal virtual Label Label27
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000751 RID: 1873
		// (get) Token: 0x06001173 RID: 4467 RVA: 0x0000AEAF File Offset: 0x000092AF
		// (set) Token: 0x06001174 RID: 4468 RVA: 0x0016C62C File Offset: 0x0016AA2C
		private PictureBox _BtnHorario;
		internal virtual PictureBox BtnHorario
		{
			[CompilerGenerated]
			get
			{
				return this._BtnHorario;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.BtnHorario_Click);
				PictureBox pictureBox = this._BtnHorario;
				if (pictureBox != null)
				{
					pictureBox.Click -= eventHandler;
				}
				this._BtnHorario = value;
				pictureBox = this._BtnHorario;
				if (pictureBox != null)
				{
					pictureBox.Click += eventHandler;
				}
			}
		}

		// Token: 0x17000752 RID: 1874
		// (get) Token: 0x06001175 RID: 4469 RVA: 0x0000AEB9 File Offset: 0x000092B9
		// (set) Token: 0x06001176 RID: 4470 RVA: 0x0000AEC3 File Offset: 0x000092C3
		private Label _Label18;
		internal virtual Label Label18
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000753 RID: 1875
		// (get) Token: 0x06001177 RID: 4471 RVA: 0x0000AECC File Offset: 0x000092CC
		// (set) Token: 0x06001178 RID: 4472 RVA: 0x0016C670 File Offset: 0x0016AA70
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

		// Token: 0x17000754 RID: 1876
		// (get) Token: 0x06001179 RID: 4473 RVA: 0x0000AED6 File Offset: 0x000092D6
		// (set) Token: 0x0600117A RID: 4474 RVA: 0x0000AEE0 File Offset: 0x000092E0
		private Label _Label17;
		internal virtual Label Label17
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000755 RID: 1877
		// (get) Token: 0x0600117B RID: 4475 RVA: 0x0000AEE9 File Offset: 0x000092E9
		// (set) Token: 0x0600117C RID: 4476 RVA: 0x0016C6B4 File Offset: 0x0016AAB4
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

		// Token: 0x17000756 RID: 1878
		// (get) Token: 0x0600117D RID: 4477 RVA: 0x0000AEF3 File Offset: 0x000092F3
		// (set) Token: 0x0600117E RID: 4478 RVA: 0x0000AEFD File Offset: 0x000092FD
		private DateTimePicker _dateHoraFin;
		internal virtual DateTimePicker dateHoraFin
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000757 RID: 1879
		// (get) Token: 0x0600117F RID: 4479 RVA: 0x0000AF06 File Offset: 0x00009306
		// (set) Token: 0x06001180 RID: 4480 RVA: 0x0000AF10 File Offset: 0x00009310
		private DateTimePicker _dateHoraIni;
		internal virtual DateTimePicker dateHoraIni
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000758 RID: 1880
		// (get) Token: 0x06001181 RID: 4481 RVA: 0x0000AF19 File Offset: 0x00009319
		// (set) Token: 0x06001182 RID: 4482 RVA: 0x0000AF23 File Offset: 0x00009323
		private DateTimePicker _dateFechaFin;
		internal virtual DateTimePicker dateFechaFin
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000759 RID: 1881
		// (get) Token: 0x06001183 RID: 4483 RVA: 0x0000AF2C File Offset: 0x0000932C
		// (set) Token: 0x06001184 RID: 4484 RVA: 0x0000AF36 File Offset: 0x00009336
		private Label _Label3;
		internal virtual Label Label3
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700075A RID: 1882
		// (get) Token: 0x06001185 RID: 4485 RVA: 0x0000AF3F File Offset: 0x0000933F
		// (set) Token: 0x06001186 RID: 4486 RVA: 0x0000AF49 File Offset: 0x00009349
		private DateTimePicker _dateFechaIni;
		internal virtual DateTimePicker dateFechaIni
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700075B RID: 1883
		// (get) Token: 0x06001187 RID: 4487 RVA: 0x0000AF52 File Offset: 0x00009352
		// (set) Token: 0x06001188 RID: 4488 RVA: 0x0000AF5C File Offset: 0x0000935C
		private Label _Label8;
		internal virtual Label Label8
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700075C RID: 1884
		// (get) Token: 0x06001189 RID: 4489 RVA: 0x0000AF65 File Offset: 0x00009365
		// (set) Token: 0x0600118A RID: 4490 RVA: 0x0000AF6F File Offset: 0x0000936F
		private GroupBox _GroupBox1;
		internal virtual GroupBox GroupBox1
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700075D RID: 1885
		// (get) Token: 0x0600118B RID: 4491 RVA: 0x0000AF78 File Offset: 0x00009378
		// (set) Token: 0x0600118C RID: 4492 RVA: 0x0016C6F8 File Offset: 0x0016AAF8
		private CheckBox _CheckBoxProductosVendidos;
		internal virtual CheckBox CheckBoxProductosVendidos
		{
			[CompilerGenerated]
			get
			{
				return this._CheckBoxProductosVendidos;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.CheckBoxProductosVendidos_CheckedChanged);
				CheckBox checkBox = this._CheckBoxProductosVendidos;
				if (checkBox != null)
				{
					checkBox.CheckedChanged -= eventHandler;
				}
				this._CheckBoxProductosVendidos = value;
				checkBox = this._CheckBoxProductosVendidos;
				if (checkBox != null)
				{
					checkBox.CheckedChanged += eventHandler;
				}
			}
		}

		// Token: 0x1700075E RID: 1886
		// (get) Token: 0x0600118D RID: 4493 RVA: 0x0000AF82 File Offset: 0x00009382
		// (set) Token: 0x0600118E RID: 4494 RVA: 0x0016C73C File Offset: 0x0016AB3C
		private CheckBox _CheckBoxVentasDia;
		internal virtual CheckBox CheckBoxVentasDia
		{
			[CompilerGenerated]
			get
			{
				return this._CheckBoxVentasDia;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.CheckBoxVentasDia_CheckedChanged);
				CheckBox checkBox = this._CheckBoxVentasDia;
				if (checkBox != null)
				{
					checkBox.CheckedChanged -= eventHandler;
				}
				this._CheckBoxVentasDia = value;
				checkBox = this._CheckBoxVentasDia;
				if (checkBox != null)
				{
					checkBox.CheckedChanged += eventHandler;
				}
			}
		}

		// Token: 0x1700075F RID: 1887
		// (get) Token: 0x0600118F RID: 4495 RVA: 0x0000AF8C File Offset: 0x0000938C
		// (set) Token: 0x06001190 RID: 4496 RVA: 0x0016C780 File Offset: 0x0016AB80
		private Panel _Panel2;
		internal virtual Panel Panel2
		{
			[CompilerGenerated]
			get
			{
				return this._Panel2;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				PaintEventHandler paintEventHandler = new PaintEventHandler(this.Panel2_Paint);
				Panel panel = this._Panel2;
				if (panel != null)
				{
					panel.Paint -= paintEventHandler;
				}
				this._Panel2 = value;
				panel = this._Panel2;
				if (panel != null)
				{
					panel.Paint += paintEventHandler;
				}
			}
		}

		// Token: 0x17000760 RID: 1888
		// (get) Token: 0x06001191 RID: 4497 RVA: 0x0000AF96 File Offset: 0x00009396
		// (set) Token: 0x06001192 RID: 4498 RVA: 0x0000AFA0 File Offset: 0x000093A0
		private Panel _Panel3;
		internal virtual Panel Panel3
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000761 RID: 1889
		// (get) Token: 0x06001193 RID: 4499 RVA: 0x0000AFA9 File Offset: 0x000093A9
		// (set) Token: 0x06001194 RID: 4500 RVA: 0x0000AFB3 File Offset: 0x000093B3
		private DataGridView _dgvnotas;
		internal virtual DataGridView dgvnotas
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000762 RID: 1890
		// (get) Token: 0x06001195 RID: 4501 RVA: 0x0000AFBC File Offset: 0x000093BC
		// (set) Token: 0x06001196 RID: 4502 RVA: 0x0016C7C4 File Offset: 0x0016ABC4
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

		// Token: 0x17000763 RID: 1891
		// (get) Token: 0x06001197 RID: 4503 RVA: 0x0000AFC6 File Offset: 0x000093C6
		// (set) Token: 0x06001198 RID: 4504 RVA: 0x0000AFD0 File Offset: 0x000093D0
		private Label _lbltotalalimentos;
		internal virtual Label lbltotalalimentos
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000764 RID: 1892
		// (get) Token: 0x06001199 RID: 4505 RVA: 0x0000AFD9 File Offset: 0x000093D9
		// (set) Token: 0x0600119A RID: 4506 RVA: 0x0000AFE3 File Offset: 0x000093E3
		private TextBox _txttotalalimentos;
		internal virtual TextBox txttotalalimentos
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000765 RID: 1893
		// (get) Token: 0x0600119B RID: 4507 RVA: 0x0000AFEC File Offset: 0x000093EC
		// (set) Token: 0x0600119C RID: 4508 RVA: 0x0000AFF6 File Offset: 0x000093F6
		private Label _lblTotalOtros;
		internal virtual Label lblTotalOtros
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000766 RID: 1894
		// (get) Token: 0x0600119D RID: 4509 RVA: 0x0000AFFF File Offset: 0x000093FF
		// (set) Token: 0x0600119E RID: 4510 RVA: 0x0000B009 File Offset: 0x00009409
		private TextBox _txtTotalOtros;
		internal virtual TextBox txtTotalOtros
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000767 RID: 1895
		// (get) Token: 0x0600119F RID: 4511 RVA: 0x0000B012 File Offset: 0x00009412
		// (set) Token: 0x060011A0 RID: 4512 RVA: 0x0000B01C File Offset: 0x0000941C
		private Label _lbltotalcortesias;
		internal virtual Label lbltotalcortesias
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000768 RID: 1896
		// (get) Token: 0x060011A1 RID: 4513 RVA: 0x0000B025 File Offset: 0x00009425
		// (set) Token: 0x060011A2 RID: 4514 RVA: 0x0000B02F File Offset: 0x0000942F
		private TextBox _txtTotalCortesias;
		internal virtual TextBox txtTotalCortesias
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000769 RID: 1897
		// (get) Token: 0x060011A3 RID: 4515 RVA: 0x0000B038 File Offset: 0x00009438
		// (set) Token: 0x060011A4 RID: 4516 RVA: 0x0000B042 File Offset: 0x00009442
		private Label _lbltotaldescuentos;
		internal virtual Label lbltotaldescuentos
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700076A RID: 1898
		// (get) Token: 0x060011A5 RID: 4517 RVA: 0x0000B04B File Offset: 0x0000944B
		// (set) Token: 0x060011A6 RID: 4518 RVA: 0x0000B055 File Offset: 0x00009455
		private TextBox _txttotaldescuentos;
		internal virtual TextBox txttotaldescuentos
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700076B RID: 1899
		// (get) Token: 0x060011A7 RID: 4519 RVA: 0x0000B05E File Offset: 0x0000945E
		// (set) Token: 0x060011A8 RID: 4520 RVA: 0x0000B068 File Offset: 0x00009468
		private GroupBox _GroupBox2;
		internal virtual GroupBox GroupBox2
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700076C RID: 1900
		// (get) Token: 0x060011A9 RID: 4521 RVA: 0x0000B071 File Offset: 0x00009471
		// (set) Token: 0x060011AA RID: 4522 RVA: 0x0000B07B File Offset: 0x0000947B
		private Label _lbltotalbebidas;
		internal virtual Label lbltotalbebidas
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700076D RID: 1901
		// (get) Token: 0x060011AB RID: 4523 RVA: 0x0000B084 File Offset: 0x00009484
		// (set) Token: 0x060011AC RID: 4524 RVA: 0x0000B08E File Offset: 0x0000948E
		private TextBox _Txttotalbebidas;
		internal virtual TextBox Txttotalbebidas
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700076E RID: 1902
		// (get) Token: 0x060011AD RID: 4525 RVA: 0x0000B097 File Offset: 0x00009497
		// (set) Token: 0x060011AE RID: 4526 RVA: 0x0000B0A1 File Offset: 0x000094A1
		private Label _Label1;
		internal virtual Label Label1
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700076F RID: 1903
		// (get) Token: 0x060011AF RID: 4527 RVA: 0x0000B0AA File Offset: 0x000094AA
		// (set) Token: 0x060011B0 RID: 4528 RVA: 0x0000B0B4 File Offset: 0x000094B4
		private TextBox _TxtTotalventabruta;
		internal virtual TextBox TxtTotalventabruta
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000770 RID: 1904
		// (get) Token: 0x060011B1 RID: 4529 RVA: 0x0000B0BD File Offset: 0x000094BD
		// (set) Token: 0x060011B2 RID: 4530 RVA: 0x0000B0C7 File Offset: 0x000094C7
		private Label _lblTotalIMpuestos;
		internal virtual Label lblTotalIMpuestos
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000771 RID: 1905
		// (get) Token: 0x060011B3 RID: 4531 RVA: 0x0000B0D0 File Offset: 0x000094D0
		// (set) Token: 0x060011B4 RID: 4532 RVA: 0x0000B0DA File Offset: 0x000094DA
		private TextBox _txtTotalImpuestos;
		internal virtual TextBox txtTotalImpuestos
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000772 RID: 1906
		// (get) Token: 0x060011B5 RID: 4533 RVA: 0x0000B0E3 File Offset: 0x000094E3
		// (set) Token: 0x060011B6 RID: 4534 RVA: 0x0000B0ED File Offset: 0x000094ED
		private Label _lbltotalconimpuesto;
		internal virtual Label lbltotalconimpuesto
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000773 RID: 1907
		// (get) Token: 0x060011B7 RID: 4535 RVA: 0x0000B0F6 File Offset: 0x000094F6
		// (set) Token: 0x060011B8 RID: 4536 RVA: 0x0000B100 File Offset: 0x00009500
		private TextBox _txttotalconimpuesto;
		internal virtual TextBox txttotalconimpuesto
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000774 RID: 1908
		// (get) Token: 0x060011B9 RID: 4537 RVA: 0x0000B109 File Offset: 0x00009509
		// (set) Token: 0x060011BA RID: 4538 RVA: 0x0000B113 File Offset: 0x00009513
		private Label _lblpropinas;
		internal virtual Label lblpropinas
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000775 RID: 1909
		// (get) Token: 0x060011BB RID: 4539 RVA: 0x0000B11C File Offset: 0x0000951C
		// (set) Token: 0x060011BC RID: 4540 RVA: 0x0000B126 File Offset: 0x00009526
		private TextBox _txtTotalPRopinas;
		internal virtual TextBox txtTotalPRopinas
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000776 RID: 1910
		// (get) Token: 0x060011BD RID: 4541 RVA: 0x0000B12F File Offset: 0x0000952F
		// (set) Token: 0x060011BE RID: 4542 RVA: 0x0000B139 File Offset: 0x00009539
		private Label _lblpersonas;
		internal virtual Label lblpersonas
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000777 RID: 1911
		// (get) Token: 0x060011BF RID: 4543 RVA: 0x0000B142 File Offset: 0x00009542
		// (set) Token: 0x060011C0 RID: 4544 RVA: 0x0000B14C File Offset: 0x0000954C
		private TextBox _txtPersonas;
		internal virtual TextBox txtPersonas
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000778 RID: 1912
		// (get) Token: 0x060011C1 RID: 4545 RVA: 0x0000B155 File Offset: 0x00009555
		// (set) Token: 0x060011C2 RID: 4546 RVA: 0x0000B15F File Offset: 0x0000955F
		private Label _lblTotalcuentas;
		internal virtual Label lblTotalcuentas
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000779 RID: 1913
		// (get) Token: 0x060011C3 RID: 4547 RVA: 0x0000B168 File Offset: 0x00009568
		// (set) Token: 0x060011C4 RID: 4548 RVA: 0x0000B172 File Offset: 0x00009572
		private TextBox _txtTotalcuentas;
		internal virtual TextBox txtTotalcuentas
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700077A RID: 1914
		// (get) Token: 0x060011C5 RID: 4549 RVA: 0x0000B17B File Offset: 0x0000957B
		// (set) Token: 0x060011C6 RID: 4550 RVA: 0x0000B185 File Offset: 0x00009585
		private GroupBox _GroupBox3;
		internal virtual GroupBox GroupBox3
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700077B RID: 1915
		// (get) Token: 0x060011C7 RID: 4551 RVA: 0x0000B18E File Offset: 0x0000958E
		// (set) Token: 0x060011C8 RID: 4552 RVA: 0x0000B198 File Offset: 0x00009598
		private Label _Label2;
		internal virtual Label Label2
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700077C RID: 1916
		// (get) Token: 0x060011C9 RID: 4553 RVA: 0x0000B1A1 File Offset: 0x000095A1
		// (set) Token: 0x060011CA RID: 4554 RVA: 0x0000B1AB File Offset: 0x000095AB
		private TextBox _txtTotalVentaProductos;
		internal virtual TextBox txtTotalVentaProductos
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700077D RID: 1917
		// (get) Token: 0x060011CB RID: 4555 RVA: 0x0000B1B4 File Offset: 0x000095B4
		// (set) Token: 0x060011CC RID: 4556 RVA: 0x0000B1BE File Offset: 0x000095BE
		private Label _txtTotalCantidadProductos;
		internal virtual Label txtTotalCantidadProductos
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700077E RID: 1918
		// (get) Token: 0x060011CD RID: 4557 RVA: 0x0000B1C7 File Offset: 0x000095C7
		// (set) Token: 0x060011CE RID: 4558 RVA: 0x0000B1D1 File Offset: 0x000095D1
		private TextBox _lblTotalCantidad;
		internal virtual TextBox lblTotalCantidad
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700077F RID: 1919
		// (get) Token: 0x060011CF RID: 4559 RVA: 0x0000B1DA File Offset: 0x000095DA
		// (set) Token: 0x060011D0 RID: 4560 RVA: 0x0016C808 File Offset: 0x0016AC08
		private PictureBox _btnExportar;
		internal virtual PictureBox btnExportar
		{
			[CompilerGenerated]
			get
			{
				return this._btnExportar;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.btnExportar_Click);
				PictureBox pictureBox = this._btnExportar;
				if (pictureBox != null)
				{
					pictureBox.Click -= eventHandler;
				}
				this._btnExportar = value;
				pictureBox = this._btnExportar;
				if (pictureBox != null)
				{
					pictureBox.Click += eventHandler;
				}
			}
		}

		// Token: 0x17000780 RID: 1920
		// (get) Token: 0x060011D1 RID: 4561 RVA: 0x0000B1E4 File Offset: 0x000095E4
		// (set) Token: 0x060011D2 RID: 4562 RVA: 0x0000B1EE File Offset: 0x000095EE
		private Label _lblexportar;
		internal virtual Label lblexportar
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000781 RID: 1921
		// (get) Token: 0x060011D3 RID: 4563 RVA: 0x0000B1F7 File Offset: 0x000095F7
		// (set) Token: 0x060011D4 RID: 4564 RVA: 0x0000B201 File Offset: 0x00009601
		private ProgressBar _progBar;
		internal virtual ProgressBar progBar
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000782 RID: 1922
		// (get) Token: 0x060011D5 RID: 4565 RVA: 0x0000B20A File Offset: 0x0000960A
		// (set) Token: 0x060011D6 RID: 4566 RVA: 0x0000B214 File Offset: 0x00009614
		private Label _lblcounter;
		internal virtual Label lblcounter
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000783 RID: 1923
		// (get) Token: 0x060011D7 RID: 4567 RVA: 0x0000B21D File Offset: 0x0000961D
		// (set) Token: 0x060011D8 RID: 4568 RVA: 0x0000B227 File Offset: 0x00009627
		private Label _lblpromoo0;
		internal virtual Label lblpromoo0
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000784 RID: 1924
		// (get) Token: 0x060011D9 RID: 4569 RVA: 0x0000B230 File Offset: 0x00009630
		// (set) Token: 0x060011DA RID: 4570 RVA: 0x0000B23A File Offset: 0x0000963A
		private PictureBox _Pictureboxindicador1;
		internal virtual PictureBox Pictureboxindicador1
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000785 RID: 1925
		// (get) Token: 0x060011DB RID: 4571 RVA: 0x0000B243 File Offset: 0x00009643
		// (set) Token: 0x060011DC RID: 4572 RVA: 0x0000B24D File Offset: 0x0000964D
		private DataGridView _DgvDesencriptar;
		internal virtual DataGridView DgvDesencriptar
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x060011DD RID: 4573 RVA: 0x0016C84C File Offset: 0x0016AC4C
		private void PictureBox1_Click(object sender, EventArgs e)
		{
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			MyProject.Forms.main.btnEliminarProductos.BackColor = SystemColors.ActiveCaption;
			MyProject.Forms.main.btnEliminacionMasiva.BackColor = SystemColors.ActiveCaption;
			MyProject.Forms.main.BtnModificar1Ticket.BackColor = SystemColors.ActiveCaption;
			MyProject.Forms.main.BtnModificarTurnos.BackColor = SystemColors.ActiveCaption;
			MyProject.Forms.main.BtnReportes.BackColor = SystemColors.ActiveCaption;
			MyProject.Forms.main.btnPanico.BackColor = SystemColors.ActiveCaption;
			MyProject.Forms.main.BtnBitacora.BackColor = SystemColors.ActiveCaption;
			MyProject.Forms.main.btnConfiguracion.BackColor = SystemColors.ActiveCaption;
			MyProject.Forms.main.BtnRespaldar.BackColor = SystemColors.ActiveCaption;
			string text = "Delete from Aa";
			sqlQuery_Conn.execQuery_conn(text);
			base.Hide();
		}

		// Token: 0x060011DE RID: 4574 RVA: 0x0016C960 File Offset: 0x0016AD60
		private void llenaCombos()
		{
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			this.cmbAnio.Items.Clear();
			SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn("select distinct (b) from G");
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

		// Token: 0x060011DF RID: 4575 RVA: 0x0016C9E0 File Offset: 0x0016ADE0
		private void frmReportes_Load(object sender, EventArgs e)
		{
			this.llenaCombos();
			this.GroupBox2.Visible = false;
			this.GroupBox3.Visible = false;
			this.Pictureboxindicador1.Visible = false;
			this.lblpromoo0.Visible = false;
			this.DoubleBufferedASD(this.dgvnotas, true);
			this.habilitaControles(false);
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
			this.dgvnotas.Enabled = true;
		}

		// Token: 0x060011E0 RID: 4576 RVA: 0x0016CB10 File Offset: 0x0016AF10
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
						this.habilitaControles(true);
						sqlDataReader.Close();
					}
					else
					{
						sqlDataReader.Close();
						this.habilitaControles(true);
						this.dateFechaIni.MaxDate = new DateTime(2100, 1, 1);
						this.dateFechaFin.MaxDate = new DateTime(2100, 1, 1);
						this.dateFechaIni.MinDate = new DateTime(Conversions.ToInteger(this.cmbAnio.Text), Conversions.ToInteger(Tools.Gm(this.ComboBox1.Text)), 1);
						this.dateFechaFin.MinDate = new DateTime(Conversions.ToInteger(this.cmbAnio.Text), Conversions.ToInteger(Tools.Gm(this.ComboBox1.Text)), 1);
						bool flag2 = Operators.CompareString(Tools.Gm(this.ComboBox1.Text), "12", false) == 0;
						if (flag2)
						{
							this.dateFechaIni.MaxDate = new DateTime((int)Math.Round(unchecked(Conversions.ToDouble(this.cmbAnio.Text) + 1.0)), 1, 1);
							this.dateFechaFin.MaxDate = new DateTime((int)Math.Round(unchecked(Conversions.ToDouble(this.cmbAnio.Text) + 1.0)), 1, 6);
						}
						else
						{
							this.dateFechaIni.MaxDate = new DateTime(Conversions.ToInteger(this.cmbAnio.Text), (int)Math.Round(unchecked(Conversions.ToDouble(Tools.Gm(this.ComboBox1.Text)) + 1.0)), 1);
							this.dateFechaFin.MaxDate = new DateTime(Conversions.ToInteger(this.cmbAnio.Text), (int)Math.Round(unchecked(Conversions.ToDouble(Tools.Gm(this.ComboBox1.Text)) + 1.0)), 6);
						}
					}
				}
				else
				{
					this.habilitaControles(false);
					sqlDataReader.Close();
				}
			}
		}

		// Token: 0x060011E1 RID: 4577 RVA: 0x0016CDAC File Offset: 0x0016B1AC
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

		// Token: 0x060011E2 RID: 4578 RVA: 0x0016D088 File Offset: 0x0016B488
		private void habilitaControles(bool boolDeasbilita)
		{
			if (boolDeasbilita)
			{
				this.btnVistaPrevia.Text = "Vista Previa";
				this.GroupBox1.Enabled = true;
				this.groupPeriodo.Enabled = true;
				this.dateHoraFin.Enabled = false;
				this.dateHoraIni.Enabled = false;
				this.dateFechaIni.Enabled = true;
				this.dateFechaFin.Enabled = true;
				this.btnVistaPrevia.Enabled = true;
				this.BtnHorario.Visible = true;
				this.Label27.Visible = true;
				this.BtnHorario.Enabled = true;
				this.btnExportar.Visible = true;
				this.lblexportar.Visible = true;
			}
			else
			{
				this.btnVistaPrevia.Text = "Espere...";
				this.GroupBox1.Enabled = false;
				this.ComboBox1.Enabled = false;
				this.dateFechaFin.Enabled = false;
				this.dateFechaIni.Enabled = false;
				this.dateHoraFin.Enabled = false;
				this.dateHoraIni.Enabled = false;
				this.btnVistaPrevia.Enabled = false;
				this.BtnHorario.Visible = false;
				this.Label27.Visible = false;
				this.BtnHorario.Enabled = false;
				this.btnExportar.Visible = false;
				this.lblexportar.Visible = false;
			}
		}

		// Token: 0x060011E3 RID: 4579 RVA: 0x0016D200 File Offset: 0x0016B600
		private void btnVistaPrevia_Click(object sender, EventArgs e)
		{
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			string text = Conversions.ToString(0);
			string text2 = Conversions.ToString(0);
			string text3 = Conversions.ToDate(this.dateFechaIni.Text + " " + this.dateHoraIni.Text).ToString(Tools.strFormatoFechaLargo);
			string text4 = Conversions.ToDate(this.dateFechaFin.Text + " " + this.dateHoraFin.Text).ToString(Tools.strFormatoFechaLargo);
			string text5 = Conversions.ToString(DateAndTime.DateDiff(DateInterval.Day, Conversions.ToDate(this.dateFechaIni.Text), Conversions.ToDate(this.dateFechaFin.Text), FirstDayOfWeek.Sunday, FirstWeekOfYear.Jan1));
			bool @checked = this.CheckBoxVentasDia.Checked;
			if (@checked)
			{
				this.iniciaGridFolio();
				this.GroupBox2.Visible = true;
				this.GroupBox3.Visible = false;
				this.Pictureboxindicador1.Visible = false;
				this.lblpromoo0.Visible = false;
				string text6 = string.Concat(new string[] { "Select m,a,b,c,d,e,f,g,h,i,j,k,l from K where m between '", text3, "' and '", text4, "' order by m asc " });
				SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text6);
				bool hasRows = sqlDataReader.HasRows;
				if (hasRows)
				{
					while (sqlDataReader.Read())
					{
						DateTime dateTime = Conversions.ToDate(sqlDataReader[0]);
						double num = Conversions.ToDouble(Tools.Desencriptar(sqlDataReader[1].ToString().Trim()));
						double num2 = Conversions.ToDouble(Tools.Desencriptar(sqlDataReader[2].ToString().Trim()));
						double num3 = Conversions.ToDouble(Tools.Desencriptar(sqlDataReader[3].ToString().Trim()));
						double num4 = Conversions.ToDouble(Tools.Desencriptar(sqlDataReader[4].ToString().Trim()));
						double num5 = Conversions.ToDouble(Tools.Desencriptar(sqlDataReader[5].ToString().Trim()));
						double num6 = Conversions.ToDouble(Tools.Desencriptar(sqlDataReader[6].ToString().Trim()));
						double num7 = Conversions.ToDouble(Tools.Desencriptar(sqlDataReader[7].ToString().Trim()));
						double num8 = Conversions.ToDouble(Tools.Desencriptar(sqlDataReader[8].ToString().Trim()));
						double num9 = Conversions.ToDouble(Tools.Desencriptar(sqlDataReader[9].ToString().Trim()));
						double num10 = Conversions.ToDouble(Tools.Desencriptar(sqlDataReader[10].ToString().Trim()));
						text = Tools.Desencriptar(sqlDataReader[11].ToString().Trim());
						text2 = Tools.Desencriptar(sqlDataReader[12].ToString().Trim());
						this.dgvnotas.Rows.Add(new object[]
						{
							dateTime,
							"$ " + num.ToString("N2"),
							"$ " + num2.ToString("N2"),
							"$ " + num3.ToString("N2"),
							"$ " + num4.ToString("N2"),
							"$ " + num5.ToString("N2"),
							"$ " + num6.ToString("N2"),
							"$ " + num7.ToString("N2"),
							"$ " + num8.ToString("N2"),
							"$ " + num9.ToString("N2"),
							"$ " + num10.ToString("N2"),
							text,
							text2
						});
					}
					sqlDataReader.Close();
					double num11 = 0.0;
					double num12 = 0.0;
					double num13 = 0.0;
					double num14 = 0.0;
					double num15 = 0.0;
					double num16 = 0.0;
					double num17 = 0.0;
					double num18 = 0.0;
					double num19 = 0.0;
					string text7 = Conversions.ToString(0);
					string text8 = Conversions.ToString(0);
					try
					{
						foreach (object obj in ((IEnumerable)this.dgvnotas.Rows))
						{
							DataGridViewRow dataGridViewRow = (DataGridViewRow)obj;
							num11 += Conversions.ToDouble(dataGridViewRow.Cells["Alimentos"].Value);
							num12 += Conversions.ToDouble(dataGridViewRow.Cells["Bebidas"].Value);
							num13 += Conversions.ToDouble(dataGridViewRow.Cells["Otros"].Value);
							num14 += Conversions.ToDouble(dataGridViewRow.Cells["Cortesias"].Value);
							num15 += Conversions.ToDouble(dataGridViewRow.Cells["Descuentos"].Value);
							num16 += Conversions.ToDouble(dataGridViewRow.Cells["Venta bruta"].Value);
							num17 += Conversions.ToDouble(dataGridViewRow.Cells["Impuestos"].Value);
							num18 += Conversions.ToDouble(dataGridViewRow.Cells["Total C/Impuestos"].Value);
							num19 += Conversions.ToDouble(dataGridViewRow.Cells["Propina"].Value);
							text7 = Conversions.ToString(Conversions.ToDouble(text7) + Conversions.ToDouble(dataGridViewRow.Cells["Personas"].Value));
							text8 = Conversions.ToString(Conversions.ToDouble(text8) + Conversions.ToDouble(dataGridViewRow.Cells["Cuentas"].Value));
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
					this.txttotalalimentos.Text = "$ " + num11.ToString("N2");
					this.Txttotalbebidas.Text = "$ " + num12.ToString("N2");
					this.txtTotalOtros.Text = "$ " + num13.ToString("N2");
					this.txtTotalCortesias.Text = "$ " + num14.ToString("N2");
					this.txttotaldescuentos.Text = "$ " + num15.ToString("N2");
					this.TxtTotalventabruta.Text = "$ " + num16.ToString("N2");
					this.txtTotalImpuestos.Text = "$ " + num17.ToString("N2");
					this.txttotalconimpuesto.Text = "$ " + num18.ToString("N2");
					this.txtTotalPRopinas.Text = "$ " + num19.ToString("N2");
					this.txtPersonas.Text = "# " + text7.ToString();
					this.txtTotalcuentas.Text = "# " + text8.ToString();
				}
				else
				{
					bool flag = !sqlDataReader.HasRows;
					if (flag)
					{
						Interaction.MsgBox("No hay registros para mostrar. Intenta con otro período.", MsgBoxStyle.OkOnly, null);
					}
				}
			}
			int num20 = 0;
			int num21 = 0;
			bool checked2 = this.CheckBoxProductosVendidos.Checked;
			if (checked2)
			{
				this.iniciaGriProductosVendidos();
				this.GroupBox2.Visible = false;
				this.GroupBox3.Visible = true;
				this.Pictureboxindicador1.Visible = true;
				this.lblpromoo0.Visible = true;
				this.progBar.Visible = true;
				string text6 = string.Concat(new string[] { "select count(*) from J  WHERE \r\n                       e between '", text3, "' and '", text4, "'" });
				SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text6);
				bool flag2 = sqlDataReader.Read();
				if (flag2)
				{
					num20 = Conversions.ToInteger(sqlDataReader[0]);
				}
				this.progBar.Value = 0;
				this.progBar.Maximum = checked(num20 + 1);
				text6 = string.Concat(new string[] { "select a  , b , c, d , e \r\n                        from J  WHERE \r\n                       e between '", text3, "' and '", text4, "'" });
				sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text6);
				bool hasRows2 = sqlDataReader.HasRows;
				if (hasRows2)
				{
					this.iniciaGriProductosVendidos_Desencriptar();
					string text13;
					double num27;
					checked
					{
						while (sqlDataReader.Read())
						{
							string text9 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
							string text10 = Tools.Desencriptar(sqlDataReader[1].ToString().Trim());
							double num22 = Conversions.ToDouble(Tools.Desencriptar(sqlDataReader[2].ToString().Trim()));
							double num23 = Conversions.ToDouble(Tools.Desencriptar(sqlDataReader[3].ToString().Trim()));
							DateTime dateTime2 = Conversions.ToDate(sqlDataReader[4]);
							try
							{
								text6 = string.Concat(new string[]
								{
									"INSERT INTO Aa (a,b,c,d,e) Values ('",
									text9.ToString(),
									"', '",
									text10.ToString(),
									"', '",
									num22.ToString(),
									"', '",
									num23.ToString(),
									"', '",
									dateTime2.ToString(Tools.strFormatoFechaLargo1),
									"') "
								});
								sqlQuery_Conn.execQuery_conn(text6);
							}
							catch (Exception ex)
							{
							}
							num21++;
							this.progBar.Value = num21 + 1;
						}
						sqlDataReader.Close();
						this.progBar.Visible = false;
						this.progBar.Value = 0;
						text6 = string.Concat(new string[]
						{
							"select a.a  ,b.descripcion as 'Descripcion', a.c as 'Precio de Venta', sum(d) as 'Cantidad Vendida' , sum(c*d) as 'Total Vendido' \r\n                        from Aa a \r\n                        Inner Join ",
							Tools.ConnBasePOS,
							".dbo.productos b on b.idproducto = a.a where a.e between '",
							text3,
							"' and '",
							text4,
							"'\r\n                        group by a.a,b.descripcion,a.c order by 'Cantidad Vendida' desc"
						});
						sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text6);
						bool hasRows3 = sqlDataReader.HasRows;
						if (hasRows3)
						{
							this.iniciaGriProductosVendidos();
							while (sqlDataReader.Read())
							{
								string text11 = Conversions.ToString(sqlDataReader[0]);
								string text12 = Conversions.ToString(sqlDataReader[1]);
								double num24 = Conversions.ToDouble(sqlDataReader[2]);
								int num25 = Conversions.ToInteger(sqlDataReader[3]);
								double num26 = Conversions.ToDouble(sqlDataReader[4]);
								this.dgvnotas.Rows.Add(new object[]
								{
									text11,
									text12,
									"$ " + num24.ToString("N2"),
									num25,
									"$ " + num26.ToString("N2")
								});
							}
						}
						text6 = "Delete from Aa";
						sqlQuery_Conn.execQuery_conn(text6);
						text13 = Conversions.ToString(0);
						num27 = 0.0;
					}
					try
					{
						foreach (object obj2 in ((IEnumerable)this.dgvnotas.Rows))
						{
							DataGridViewRow dataGridViewRow2 = (DataGridViewRow)obj2;
							text13 = Conversions.ToString(Conversions.ToDouble(text13) + Conversions.ToDouble(dataGridViewRow2.Cells["Cantidad Vendida"].Value));
							num27 += Conversions.ToDouble(dataGridViewRow2.Cells["Total Vendido"].Value);
							bool flag3 = Operators.ConditionalCompareObjectEqual(dataGridViewRow2.Cells["Precio de Venta"].Value, 0, false);
							if (flag3)
							{
								dataGridViewRow2.DefaultCellStyle.BackColor = Color.LightBlue;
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
					this.lblTotalCantidad.Text = "# " + text13.ToString();
					this.txtTotalVentaProductos.Text = "$ " + num27.ToString("N2");
				}
				else
				{
					bool flag4 = !sqlDataReader.HasRows;
					if (flag4)
					{
						this.dgvnotas.Rows.Clear();
						this.progBar.Visible = false;
						this.progBar.Value = 0;
						Interaction.MsgBox("No hay registros para mostrar. Intenta con otro período.", MsgBoxStyle.OkOnly, null);
					}
				}
			}
			this.DgvDesencriptar.Rows.Clear();
			this.dgvnotas.ClearSelection();
			this.ComboBox1.Enabled = false;
		}

		// Token: 0x060011E4 RID: 4580 RVA: 0x00010F50 File Offset: 0x0000F350
		public void DoubleBufferedASD(DataGridView dgv, bool setting)
		{
			Type type = dgv.GetType();
			PropertyInfo property = type.GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic);
			property.SetValue(dgv, setting, null);
		}

		// Token: 0x060011E5 RID: 4581 RVA: 0x0016DFE4 File Offset: 0x0016C3E4
		private void iniciaGridFolio()
		{
			this.dgvnotas.Rows.Clear();
			this.dgvnotas.ColumnCount = 15;
			this.dgvnotas.Columns[0].Name = "Fecha";
			this.dgvnotas.Columns[0].Width = 140;
			this.dgvnotas.Columns[0].Visible = true;
			this.dgvnotas.Columns[0].ReadOnly = true;
			this.dgvnotas.Columns[1].Name = "Alimentos";
			this.dgvnotas.Columns[1].Width = 100;
			this.dgvnotas.Columns[1].ReadOnly = true;
			this.dgvnotas.Columns[2].Name = "Bebidas";
			this.dgvnotas.Columns[2].Width = 100;
			this.dgvnotas.Columns[2].ReadOnly = true;
			this.dgvnotas.Columns[3].Name = "Otros";
			this.dgvnotas.Columns[3].Width = 100;
			this.dgvnotas.Columns[3].ReadOnly = true;
			this.dgvnotas.Columns[4].Name = "Cortesias";
			this.dgvnotas.Columns[4].Width = 100;
			this.dgvnotas.Columns[4].ReadOnly = true;
			this.dgvnotas.Columns[5].Name = "Descuentos";
			this.dgvnotas.Columns[5].Width = 100;
			this.dgvnotas.Columns[5].ReadOnly = true;
			this.dgvnotas.Columns[6].Name = "Venta bruta";
			this.dgvnotas.Columns[6].Width = 100;
			this.dgvnotas.Columns[6].ReadOnly = true;
			this.dgvnotas.Columns[7].Name = "Impuestos";
			this.dgvnotas.Columns[7].Width = 100;
			this.dgvnotas.Columns[7].ReadOnly = true;
			this.dgvnotas.Columns[8].Name = "Total C/Impuestos";
			this.dgvnotas.Columns[8].Width = 100;
			this.dgvnotas.Columns[8].ReadOnly = true;
			this.dgvnotas.Columns[9].Name = "Propina";
			this.dgvnotas.Columns[9].Width = 100;
			this.dgvnotas.Columns[9].ReadOnly = true;
			this.dgvnotas.Columns[10].Name = "Total C/Propina";
			this.dgvnotas.Columns[10].Width = 100;
			this.dgvnotas.Columns[10].ReadOnly = true;
			this.dgvnotas.Columns[11].Name = "Personas";
			this.dgvnotas.Columns[11].Width = 80;
			this.dgvnotas.Columns[11].ReadOnly = true;
			this.dgvnotas.Columns[12].Name = "Cuentas";
			this.dgvnotas.Columns[12].Width = 100;
			this.dgvnotas.Columns[12].ReadOnly = true;
			this.dgvnotas.Columns[13].Name = "Promedio por persona";
			this.dgvnotas.Columns[13].Width = 100;
			this.dgvnotas.Columns[13].ReadOnly = true;
			this.dgvnotas.Columns[13].Visible = false;
			this.dgvnotas.Columns[14].Name = "Promedio por cuenta";
			this.dgvnotas.Columns[14].Width = 100;
			this.dgvnotas.Columns[14].ReadOnly = true;
			this.dgvnotas.Columns[14].Visible = false;
			this.DoubleBufferedASD(this.dgvnotas, true);
		}

		// Token: 0x060011E6 RID: 4582 RVA: 0x0016E504 File Offset: 0x0016C904
		private void iniciaGriProductosVendidos()
		{
			this.dgvnotas.Rows.Clear();
			this.dgvnotas.ColumnCount = 5;
			this.dgvnotas.Columns[0].Name = "idProducto";
			this.dgvnotas.Columns[0].Width = 40;
			this.dgvnotas.Columns[0].Visible = false;
			this.dgvnotas.Columns[0].ReadOnly = true;
			this.dgvnotas.Columns[1].Name = "Descripcion";
			this.dgvnotas.Columns[1].Width = 300;
			this.dgvnotas.Columns[1].ReadOnly = true;
			this.dgvnotas.Columns[2].Name = "Precio de Venta";
			this.dgvnotas.Columns[2].Width = 100;
			this.dgvnotas.Columns[2].ReadOnly = true;
			this.dgvnotas.Columns[3].Name = "Cantidad Vendida";
			this.dgvnotas.Columns[3].Width = 100;
			this.dgvnotas.Columns[3].ReadOnly = true;
			this.dgvnotas.Columns[4].Name = "Total Vendido";
			this.dgvnotas.Columns[4].Width = 100;
			this.dgvnotas.Columns[4].ReadOnly = true;
			bool @checked = this.CheckBoxVentasDia.Checked;
			if (@checked)
			{
				this.CheckBoxProductosVendidos.Checked = false;
			}
		}

		// Token: 0x060011E7 RID: 4583 RVA: 0x0016E6EC File Offset: 0x0016CAEC
		private void iniciaGriProductosVendidos_Desencriptar()
		{
			this.DgvDesencriptar.Rows.Clear();
			this.DgvDesencriptar.ColumnCount = 5;
			this.DgvDesencriptar.Columns[0].Name = "idProducto";
			this.DgvDesencriptar.Columns[0].Width = 40;
			this.DgvDesencriptar.Columns[0].Visible = false;
			this.DgvDesencriptar.Columns[0].ReadOnly = true;
			this.DgvDesencriptar.Columns[1].Name = "Descripcion";
			this.DgvDesencriptar.Columns[1].Width = 300;
			this.DgvDesencriptar.Columns[1].ReadOnly = true;
			this.DgvDesencriptar.Columns[2].Name = "Precio de Venta";
			this.DgvDesencriptar.Columns[2].Width = 100;
			this.DgvDesencriptar.Columns[2].ReadOnly = true;
			this.DgvDesencriptar.Columns[3].Name = "Cantidad Vendida";
			this.DgvDesencriptar.Columns[3].Width = 100;
			this.DgvDesencriptar.Columns[3].ReadOnly = true;
			this.DgvDesencriptar.Columns[4].Name = "Fecha";
			this.DgvDesencriptar.Columns[4].Width = 100;
			this.DgvDesencriptar.Columns[4].ReadOnly = true;
			this.DoubleBufferedASD(this.DgvDesencriptar, true);
		}

		// Token: 0x060011E8 RID: 4584 RVA: 0x0016E8C4 File Offset: 0x0016CCC4
		private void CheckBoxVentasDia_CheckedChanged(object sender, EventArgs e)
		{
			bool @checked = this.CheckBoxVentasDia.Checked;
			if (@checked)
			{
				this.CheckBoxProductosVendidos.Checked = false;
			}
		}

		// Token: 0x060011E9 RID: 4585 RVA: 0x0016E8F0 File Offset: 0x0016CCF0
		private void CheckBoxProductosVendidos_CheckedChanged(object sender, EventArgs e)
		{
			bool @checked = this.CheckBoxProductosVendidos.Checked;
			if (@checked)
			{
				this.CheckBoxVentasDia.Checked = false;
			}
		}

		// Token: 0x060011EA RID: 4586 RVA: 0x0000B256 File Offset: 0x00009656
		private void BtnHorario_Click(object sender, EventArgs e)
		{
			Interaction.MsgBox("Verifica la configuracion del horario turnos , estas modificando el horario predeterminado , dirigete al sistema POS en la pestaña Configuracion General>>Horarios de turno.", MsgBoxStyle.OkOnly, null);
			this.BtnHorario.Enabled = false;
			this.dateHoraIni.Enabled = true;
			this.dateHoraFin.Enabled = true;
		}

		// Token: 0x060011EB RID: 4587 RVA: 0x000020A9 File Offset: 0x000004A9
		private void groupPeriodo_Enter(object sender, EventArgs e)
		{
		}

		// Token: 0x060011EC RID: 4588 RVA: 0x0016E91C File Offset: 0x0016CD1C
		private void btnExportar_Click(object sender, EventArgs e)
		{
			int num = 0;
			int num2 = 0;
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			string text = Conversions.ToDate(this.dateFechaIni.Text + " " + this.dateHoraIni.Text).ToString(Tools.strFormatoFechaLargo);
			string text2 = Conversions.ToDate(this.dateFechaFin.Text + " " + this.dateHoraFin.Text).ToString(Tools.strFormatoFechaLargo);
			object value = Missing.Value;
			bool flag = this.dgvnotas.RowCount == 0;
			checked
			{
				if (flag)
				{
					Interaction.MsgBox("No hay registros para exportar. Intenta con otro período.", MsgBoxStyle.OkOnly, null);
				}
				else
				{
					bool @checked = this.CheckBoxVentasDia.Checked;
					if (@checked)
					{
						using (SaveFileDialog saveFileDialog = new SaveFileDialog
						{
							Filter = "Libro de Excel|*.xlsx",
							FileName = "Reporte Ventas-" + this.ComboBox1.Text
						})
						{
							bool flag2 = saveFileDialog.ShowDialog() == DialogResult.OK;
							if (flag2)
							{
								this.progBar.Visible = true;
								Microsoft.Office.Interop.Excel.Application application = (Microsoft.Office.Interop.Excel.Application)Activator.CreateInstance(Marshal.GetTypeFromCLSID(new Guid("00024500-0000-0000-C000-000000000046")));
								Workbook workbook = application.Workbooks.Add(RuntimeHelpers.GetObjectValue(value));
								Worksheet worksheet = (Worksheet)workbook.Sheets["hoja1"];
								string text3 = string.Concat(new string[] { "Select count(*) from K where m between '", text, "' and '", text2, "'" });
								SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text3);
								bool hasRows = sqlDataReader.HasRows;
								if (hasRows)
								{
									sqlDataReader.Read();
									num = Conversions.ToInteger(sqlDataReader[0]);
								}
								sqlDataReader.Close();
								this.progBar.Value = 0;
								this.progBar.Maximum = num + 1;
								int num3 = this.dgvnotas.Columns.Count - 1;
								for (int i = 1; i <= num3; i++)
								{
									worksheet.Cells[1, i + 0] = this.dgvnotas.Columns[i - 1].Name;
								}
								int num4 = this.dgvnotas.Rows.Count - 1;
								for (int j = 0; j <= num4; j++)
								{
									int num5 = this.dgvnotas.ColumnCount - 1;
									for (int k = 0; k <= num5; k++)
									{
										worksheet.Cells[j + 2, k + 1] = RuntimeHelpers.GetObjectValue(this.dgvnotas[k, j].Value);
									}
									num2++;
									this.progBar.Value = num2 + 1;
								}
								try
								{
									worksheet.SaveAs(saveFileDialog.FileName, RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value));
									workbook.Close(RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value));
									application.Quit();
									this.releaseobject(application);
									this.releaseobject(workbook);
									this.releaseobject(worksheet);
									Interaction.MsgBox("Archivo creado correctamente!", MsgBoxStyle.OkOnly, null);
									this.progBar.Visible = true;
									this.progBar.Value = 0;
								}
								catch (Exception ex)
								{
									this.progBar.Value = 0;
									Interaction.MsgBox("El libro de excel no se pudo crear, *MOTIVO : el libro de excel se encuentra abierto* , cierralo e intenta nuevamente o asigna otro nombre al libro de excel para guardarlo!", MsgBoxStyle.OkOnly, null);
								}
							}
						}
					}
					bool checked2 = this.CheckBoxProductosVendidos.Checked;
					if (checked2)
					{
						this.lblcounter.Text = Conversions.ToString(this.dgvnotas.RowCount);
						num = Conversions.ToInteger(this.lblcounter.Text);
						using (SaveFileDialog saveFileDialog2 = new SaveFileDialog
						{
							Filter = "Libro de Excel|*.xlsx",
							FileName = "Reporte Popularidad de Productos-" + this.ComboBox1.Text
						})
						{
							bool flag3 = saveFileDialog2.ShowDialog() == DialogResult.OK;
							if (flag3)
							{
								this.progBar.Visible = true;
								Microsoft.Office.Interop.Excel.Application application = (Microsoft.Office.Interop.Excel.Application)Activator.CreateInstance(Marshal.GetTypeFromCLSID(new Guid("00024500-0000-0000-C000-000000000046")));
								Workbook workbook = application.Workbooks.Add(RuntimeHelpers.GetObjectValue(value));
								Worksheet worksheet = (Worksheet)workbook.Sheets["hoja1"];
								this.progBar.Value = 0;
								this.progBar.Maximum = num + 1;
								int num6 = this.dgvnotas.Columns.Count - 1;
								for (int l = 1; l <= num6; l++)
								{
									worksheet.Cells[1, l + 0] = this.dgvnotas.Columns[l - 1].Name;
								}
								int num7 = this.dgvnotas.Rows.Count - 1;
								for (int j = 0; j <= num7; j++)
								{
									int num8 = this.dgvnotas.ColumnCount - 1;
									for (int k = 0; k <= num8; k++)
									{
										worksheet.Cells[j + 2, k + 1] = RuntimeHelpers.GetObjectValue(this.dgvnotas[k, j].Value);
									}
									num2++;
									this.progBar.Value = num2 + 1;
								}
								try
								{
									worksheet.SaveAs(saveFileDialog2.FileName, RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value));
									workbook.Close(RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value), RuntimeHelpers.GetObjectValue(Missing.Value));
									application.Quit();
									this.releaseobject(application);
									this.releaseobject(workbook);
									this.releaseobject(worksheet);
									Interaction.MsgBox("Archivo creado correctamente!", MsgBoxStyle.OkOnly, null);
									this.progBar.Visible = true;
									this.progBar.Value = 0;
								}
								catch (Exception ex2)
								{
									this.progBar.Value = 0;
									Interaction.MsgBox("El libro de excel no se pudo crear, *MOTIVO : el libro de excel se encuentra abierto* , cierralo e intenta nuevamente o asigna otro nombre al libro de excel para guardarlo!", MsgBoxStyle.OkOnly, null);
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x060011ED RID: 4589 RVA: 0x0016F070 File Offset: 0x0016D470
		private void releaseobject(object obj)
		{
			try
			{
				Marshal.ReleaseComObject(RuntimeHelpers.GetObjectValue(obj));
				obj = null;
			}
			catch (Exception ex)
			{
				obj = null;
			}
			finally
			{
				GC.Collect();
			}
		}

		// Token: 0x060011EE RID: 4590 RVA: 0x000020A9 File Offset: 0x000004A9
		private void Panel2_Paint(object sender, PaintEventArgs e)
		{
		}
	}
}




