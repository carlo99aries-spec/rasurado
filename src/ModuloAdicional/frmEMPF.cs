using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Net;
using System.Net.Mail;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using ModuloAdicional.My;

namespace ModuloAdicional
{
	// Token: 0x0200001C RID: 28
	[DesignerGenerated]
	public partial class frmEMPF : Form
	{
		internal CheckBox chkNotaExclusiva = new CheckBox();
		// Token: 0x060009E7 RID: 2535 RVA: 0x0000707E File Offset: 0x0000547E
		public frmEMPF()
		{
			base.Load += this.frmEMPF_Load;
			this.table = new DataTable();
			this.view = new DataView(this.table);
			this.InitializeComponent();
			Theme.Apply(this);
		}

		// Token: 0x1700042A RID: 1066
		// (get) Token: 0x060009EA RID: 2538 RVA: 0x000070BD File Offset: 0x000054BD
		// (set) Token: 0x060009EB RID: 2539 RVA: 0x000070C7 File Offset: 0x000054C7
		private GroupBox _groupParametros;
		internal virtual GroupBox groupParametros
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700042B RID: 1067
		// (get) Token: 0x060009EC RID: 2540 RVA: 0x000070D0 File Offset: 0x000054D0
		// (set) Token: 0x060009ED RID: 2541 RVA: 0x000F8CC8 File Offset: 0x000F70C8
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

		// Token: 0x1700042C RID: 1068
		// (get) Token: 0x060009EE RID: 2542 RVA: 0x000070DA File Offset: 0x000054DA
		// (set) Token: 0x060009EF RID: 2543 RVA: 0x000F8D0C File Offset: 0x000F710C
		private DateTimePicker _dateFechaFin;
		internal virtual DateTimePicker dateFechaFin
		{
			[CompilerGenerated]
			get
			{
				return this._dateFechaFin;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.dateFecha_ValueChanged);
				DateTimePicker dateTimePicker = this._dateFechaFin;
				if (dateTimePicker != null)
				{
					dateTimePicker.ValueChanged -= eventHandler;
				}
				this._dateFechaFin = value;
				dateTimePicker = this._dateFechaFin;
				if (dateTimePicker != null)
				{
					dateTimePicker.ValueChanged += eventHandler;
				}
			}
		}

		// Token: 0x1700042D RID: 1069
		// (get) Token: 0x060009F0 RID: 2544 RVA: 0x000070E4 File Offset: 0x000054E4
		// (set) Token: 0x060009F1 RID: 2545 RVA: 0x000070EE File Offset: 0x000054EE
		private Label _Label3;
		internal virtual Label Label3
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700042E RID: 1070
		// (get) Token: 0x060009F2 RID: 2546 RVA: 0x000070F7 File Offset: 0x000054F7
		// (set) Token: 0x060009F3 RID: 2547 RVA: 0x000F8D50 File Offset: 0x000F7150
		private DateTimePicker _dateFechaIni;
		internal virtual DateTimePicker dateFechaIni
		{
			[CompilerGenerated]
			get
			{
				return this._dateFechaIni;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.dateFecha_ValueChanged);
				DateTimePicker dateTimePicker = this._dateFechaIni;
				if (dateTimePicker != null)
				{
					dateTimePicker.ValueChanged -= eventHandler;
				}
				this._dateFechaIni = value;
				dateTimePicker = this._dateFechaIni;
				if (dateTimePicker != null)
				{
					dateTimePicker.ValueChanged += eventHandler;
				}
			}
		}

		// Token: 0x1700042F RID: 1071
		// (get) Token: 0x060009F4 RID: 2548 RVA: 0x00007101 File Offset: 0x00005501
		// (set) Token: 0x060009F5 RID: 2549 RVA: 0x0000710B File Offset: 0x0000550B
		private Label _Label8;
		internal virtual Label Label8
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000430 RID: 1072
		// (get) Token: 0x060009F6 RID: 2550 RVA: 0x00007114 File Offset: 0x00005514
		// (set) Token: 0x060009F7 RID: 2551 RVA: 0x0000711E File Offset: 0x0000551E
		private ComboBox _cmbxEmpresa;
		internal virtual ComboBox cmbxEmpresa
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000431 RID: 1073
		// (get) Token: 0x060009F8 RID: 2552 RVA: 0x00007127 File Offset: 0x00005527
		// (set) Token: 0x060009F9 RID: 2553 RVA: 0x00007131 File Offset: 0x00005531
		private Label _Label4;
		internal virtual Label Label4
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000432 RID: 1074
		// (get) Token: 0x060009FA RID: 2554 RVA: 0x0000713A File Offset: 0x0000553A
		// (set) Token: 0x060009FB RID: 2555 RVA: 0x00007144 File Offset: 0x00005544
		private Label _Label2;
		internal virtual Label Label2
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000433 RID: 1075
		// (get) Token: 0x060009FC RID: 2556 RVA: 0x0000714D File Offset: 0x0000554D
		// (set) Token: 0x060009FD RID: 2557 RVA: 0x000F8D94 File Offset: 0x000F7194
		private TextBox _txtDescto;
		internal virtual TextBox txtDescto
		{
			[CompilerGenerated]
			get
			{
				return this._txtDescto;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.txtDescto_TextChanged);
				EventHandler eventHandler2 = new EventHandler(this.txtDescto_Click);
				TextBox textBox = this._txtDescto;
				if (textBox != null)
				{
					textBox.TextChanged -= eventHandler;
					textBox.Click -= eventHandler2;
				}
				this._txtDescto = value;
				textBox = this._txtDescto;
				if (textBox != null)
				{
					textBox.TextChanged += eventHandler;
					textBox.Click += eventHandler2;
				}
			}
		}

		// Token: 0x17000434 RID: 1076
		// (get) Token: 0x060009FE RID: 2558 RVA: 0x00007157 File Offset: 0x00005557
		// (set) Token: 0x060009FF RID: 2559 RVA: 0x00007161 File Offset: 0x00005561
		private Label _Label1;
		internal virtual Label Label1
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000435 RID: 1077
		// (get) Token: 0x06000A00 RID: 2560 RVA: 0x0000716A File Offset: 0x0000556A
		// (set) Token: 0x06000A01 RID: 2561 RVA: 0x000F8DF4 File Offset: 0x000F71F4
		private TextBox _txtMinimo;
		internal virtual TextBox txtMinimo
		{
			[CompilerGenerated]
			get
			{
				return this._txtMinimo;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.txtMinimo_TextChanged);
				EventHandler eventHandler2 = new EventHandler(this.txtMinimo_Click);
				TextBox textBox = this._txtMinimo;
				if (textBox != null)
				{
					textBox.TextChanged -= eventHandler;
					textBox.Click -= eventHandler2;
				}
				this._txtMinimo = value;
				textBox = this._txtMinimo;
				if (textBox != null)
				{
					textBox.TextChanged += eventHandler;
					textBox.Click += eventHandler2;
				}
			}
		}

		// Token: 0x17000436 RID: 1078
		// (get) Token: 0x06000A02 RID: 2562 RVA: 0x00007174 File Offset: 0x00005574
		// (set) Token: 0x06000A03 RID: 2563 RVA: 0x0000717E File Offset: 0x0000557E
		private Label _Label6;
		internal virtual Label Label6
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000437 RID: 1079
		// (get) Token: 0x06000A04 RID: 2564 RVA: 0x00007187 File Offset: 0x00005587
		// (set) Token: 0x06000A05 RID: 2565 RVA: 0x000F8E54 File Offset: 0x000F7254
		private ComboBox _cmbxTipo;
		internal virtual ComboBox cmbxTipo
		{
			[CompilerGenerated]
			get
			{
				return this._cmbxTipo;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.cmbxTipo_SelectedIndexChanged);
				ComboBox comboBox = this._cmbxTipo;
				if (comboBox != null)
				{
					comboBox.SelectedIndexChanged -= eventHandler;
				}
				this._cmbxTipo = value;
				comboBox = this._cmbxTipo;
				if (comboBox != null)
				{
					comboBox.SelectedIndexChanged += eventHandler;
				}
			}
		}

		// Token: 0x17000438 RID: 1080
		// (get) Token: 0x06000A06 RID: 2566 RVA: 0x00007191 File Offset: 0x00005591
		// (set) Token: 0x06000A07 RID: 2567 RVA: 0x0000719B File Offset: 0x0000559B
		private Label _Label5;
		internal virtual Label Label5
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000439 RID: 1081
		// (get) Token: 0x06000A08 RID: 2568 RVA: 0x000071A4 File Offset: 0x000055A4
		// (set) Token: 0x06000A09 RID: 2569 RVA: 0x000071AE File Offset: 0x000055AE
		private CheckBox _chkReimpresas;
		internal virtual CheckBox chkReimpresas
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700043A RID: 1082
		// (get) Token: 0x06000A0A RID: 2570 RVA: 0x000071B7 File Offset: 0x000055B7
		// (set) Token: 0x06000A0B RID: 2571 RVA: 0x000071C1 File Offset: 0x000055C1
		private CheckBox _chkFacturada;
		internal virtual CheckBox chkFacturada
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700043B RID: 1083
		// (get) Token: 0x06000A0C RID: 2572 RVA: 0x000071CA File Offset: 0x000055CA
		// (set) Token: 0x06000A0D RID: 2573 RVA: 0x000071D4 File Offset: 0x000055D4
		private CheckBox _chkReemplazar;
		internal virtual CheckBox chkReemplazar
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700043C RID: 1084
		// (get) Token: 0x06000A0E RID: 2574 RVA: 0x000071DD File Offset: 0x000055DD
		// (set) Token: 0x06000A0F RID: 2575 RVA: 0x000071E7 File Offset: 0x000055E7
		private CheckBox _chkEfectivo;
		internal virtual CheckBox chkEfectivo
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700043D RID: 1085
		// (get) Token: 0x06000A10 RID: 2576 RVA: 0x000071F0 File Offset: 0x000055F0
		// (set) Token: 0x06000A11 RID: 2577 RVA: 0x000071FA File Offset: 0x000055FA
		private CheckBox _chkNotaConsumo;
		internal virtual CheckBox chkNotaConsumo
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700043E RID: 1086
		// (get) Token: 0x06000A12 RID: 2578 RVA: 0x00007203 File Offset: 0x00005603
		// (set) Token: 0x06000A13 RID: 2579 RVA: 0x0000720D File Offset: 0x0000560D
		private CheckBox _chkOtros;
		internal virtual CheckBox chkOtros
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700043F RID: 1087
		// (get) Token: 0x06000A14 RID: 2580 RVA: 0x00007216 File Offset: 0x00005616
		// (set) Token: 0x06000A15 RID: 2581 RVA: 0x00007220 File Offset: 0x00005620
		private CheckBox _chkVales;
		internal virtual CheckBox chkVales
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000440 RID: 1088
		// (get) Token: 0x06000A16 RID: 2582 RVA: 0x00007229 File Offset: 0x00005629
		// (set) Token: 0x06000A17 RID: 2583 RVA: 0x00007233 File Offset: 0x00005633
		private CheckBox _chkTarjCred;
		internal virtual CheckBox chkTarjCred
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000441 RID: 1089
		// (get) Token: 0x06000A18 RID: 2584 RVA: 0x0000723C File Offset: 0x0000563C
		// (set) Token: 0x06000A19 RID: 2585 RVA: 0x00007246 File Offset: 0x00005646
		private GroupBox _GroupBox3;
		internal virtual GroupBox GroupBox3
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000442 RID: 1090
		// (get) Token: 0x06000A1A RID: 2586 RVA: 0x0000724F File Offset: 0x0000564F
		// (set) Token: 0x06000A1B RID: 2587 RVA: 0x000F8E98 File Offset: 0x000F7298
		private ComboBox _cmbxSerie;
		internal virtual ComboBox cmbxSerie
		{
			[CompilerGenerated]
			get
			{
				return this._cmbxSerie;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.cmbxSerie_SelectedIndexChanged);
				ComboBox comboBox = this._cmbxSerie;
				if (comboBox != null)
				{
					comboBox.SelectedIndexChanged -= eventHandler;
				}
				this._cmbxSerie = value;
				comboBox = this._cmbxSerie;
				if (comboBox != null)
				{
					comboBox.SelectedIndexChanged += eventHandler;
				}
			}
		}

		// Token: 0x17000443 RID: 1091
		// (get) Token: 0x06000A1C RID: 2588 RVA: 0x00007259 File Offset: 0x00005659
		// (set) Token: 0x06000A1D RID: 2589 RVA: 0x00007263 File Offset: 0x00005663
		private Label _Label7;
		internal virtual Label Label7
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000444 RID: 1092
		// (get) Token: 0x06000A1E RID: 2590 RVA: 0x0000726C File Offset: 0x0000566C
		// (set) Token: 0x06000A1F RID: 2591 RVA: 0x000F8EDC File Offset: 0x000F72DC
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

		// Token: 0x17000445 RID: 1093
		// (get) Token: 0x06000A20 RID: 2592 RVA: 0x00007276 File Offset: 0x00005676
		// (set) Token: 0x06000A21 RID: 2593 RVA: 0x00007280 File Offset: 0x00005680
		private DateTimePicker _dateHoraFin;
		internal virtual DateTimePicker dateHoraFin
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000446 RID: 1094
		// (get) Token: 0x06000A22 RID: 2594 RVA: 0x00007289 File Offset: 0x00005689
		// (set) Token: 0x06000A23 RID: 2595 RVA: 0x00007293 File Offset: 0x00005693
		private DateTimePicker _dateHoraIni;
		internal virtual DateTimePicker dateHoraIni
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000447 RID: 1095
		// (get) Token: 0x06000A24 RID: 2596 RVA: 0x0000729C File Offset: 0x0000569C
		// (set) Token: 0x06000A25 RID: 2597 RVA: 0x000072A6 File Offset: 0x000056A6
		private CheckBox _chkCtasCortesia;
		internal virtual CheckBox chkCtasCortesia
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000448 RID: 1096
		// (get) Token: 0x06000A26 RID: 2598 RVA: 0x000072AF File Offset: 0x000056AF
		// (set) Token: 0x06000A27 RID: 2599 RVA: 0x000072B9 File Offset: 0x000056B9
		private CheckBox _chkRenumerar;
		internal virtual CheckBox chkRenumerar
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000449 RID: 1097
		// (get) Token: 0x06000A28 RID: 2600 RVA: 0x000072C2 File Offset: 0x000056C2
		// (set) Token: 0x06000A29 RID: 2601 RVA: 0x000072CC File Offset: 0x000056CC
		private TextBox _txtObjetivo;
		internal virtual TextBox txtObjetivo
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700044A RID: 1098
		// (get) Token: 0x06000A2A RID: 2602 RVA: 0x000072D5 File Offset: 0x000056D5
		// (set) Token: 0x06000A2B RID: 2603 RVA: 0x000072DF File Offset: 0x000056DF
		private ProgressBar _progBar;
		internal virtual ProgressBar progBar
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700044B RID: 1099
		// (get) Token: 0x06000A2C RID: 2604 RVA: 0x000072E8 File Offset: 0x000056E8
		// (set) Token: 0x06000A2D RID: 2605 RVA: 0x000072F2 File Offset: 0x000056F2
		private Panel _Panel1;
		internal virtual Panel Panel1
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700044C RID: 1100
		// (get) Token: 0x06000A2E RID: 2606 RVA: 0x000072FB File Offset: 0x000056FB
		// (set) Token: 0x06000A2F RID: 2607 RVA: 0x00007305 File Offset: 0x00005705
		private Label _Label18;
		internal virtual Label Label18
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700044D RID: 1101
		// (get) Token: 0x06000A30 RID: 2608 RVA: 0x0000730E File Offset: 0x0000570E
		// (set) Token: 0x06000A31 RID: 2609 RVA: 0x000F8F20 File Offset: 0x000F7320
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

		// Token: 0x1700044E RID: 1102
		// (get) Token: 0x06000A32 RID: 2610 RVA: 0x00007318 File Offset: 0x00005718
		// (set) Token: 0x06000A33 RID: 2611 RVA: 0x00007322 File Offset: 0x00005722
		private Label _Label17;
		internal virtual Label Label17
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700044F RID: 1103
		// (get) Token: 0x06000A34 RID: 2612 RVA: 0x0000732B File Offset: 0x0000572B
		// (set) Token: 0x06000A35 RID: 2613 RVA: 0x000F8F64 File Offset: 0x000F7364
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

		// Token: 0x17000450 RID: 1104
		// (get) Token: 0x06000A36 RID: 2614 RVA: 0x00007335 File Offset: 0x00005735
		// (set) Token: 0x06000A37 RID: 2615 RVA: 0x0000733F File Offset: 0x0000573F
		private CheckBox _chkEliminaRet;
		internal virtual CheckBox chkEliminaRet
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000451 RID: 1105
		// (get) Token: 0x06000A38 RID: 2616 RVA: 0x00007348 File Offset: 0x00005748
		// (set) Token: 0x06000A39 RID: 2617 RVA: 0x00007352 File Offset: 0x00005752
		private CheckBox _chkEliminaProp;
		internal virtual CheckBox chkEliminaProp
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000452 RID: 1106
		// (get) Token: 0x06000A3A RID: 2618 RVA: 0x0000735B File Offset: 0x0000575B
		// (set) Token: 0x06000A3B RID: 2619 RVA: 0x000F8FA8 File Offset: 0x000F73A8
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

		// Token: 0x17000453 RID: 1107
		// (get) Token: 0x06000A3C RID: 2620 RVA: 0x00007365 File Offset: 0x00005765
		// (set) Token: 0x06000A3D RID: 2621 RVA: 0x0000736F File Offset: 0x0000576F
		private Label _Label19;
		internal virtual Label Label19
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000454 RID: 1108
		// (get) Token: 0x06000A3E RID: 2622 RVA: 0x00007378 File Offset: 0x00005778
		// (set) Token: 0x06000A3F RID: 2623 RVA: 0x00007382 File Offset: 0x00005782
		private Label _lblfechahoy;
		internal virtual Label lblfechahoy
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000455 RID: 1109
		// (get) Token: 0x06000A40 RID: 2624 RVA: 0x0000738B File Offset: 0x0000578B
		// (set) Token: 0x06000A41 RID: 2625 RVA: 0x00007395 File Offset: 0x00005795
		private Label _lblFechaFin;
		internal virtual Label lblFechaFin
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000456 RID: 1110
		// (get) Token: 0x06000A42 RID: 2626 RVA: 0x0000739E File Offset: 0x0000579E
		// (set) Token: 0x06000A43 RID: 2627 RVA: 0x000073A8 File Offset: 0x000057A8
		private Label _lblFechaInicio;
		internal virtual Label lblFechaInicio
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000457 RID: 1111
		// (get) Token: 0x06000A44 RID: 2628 RVA: 0x000073B1 File Offset: 0x000057B1
		// (set) Token: 0x06000A45 RID: 2629 RVA: 0x000073BB File Offset: 0x000057BB
		private Panel _Panel3;
		internal virtual Panel Panel3
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000458 RID: 1112
		// (get) Token: 0x06000A46 RID: 2630 RVA: 0x000073C4 File Offset: 0x000057C4
		// (set) Token: 0x06000A47 RID: 2631 RVA: 0x000F8FEC File Offset: 0x000F73EC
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
				MouseEventHandler mouseEventHandler = new MouseEventHandler(this.dgvNotas_MouseUp);
				DataGridViewCellEventHandler dataGridViewCellEventHandler2 = new DataGridViewCellEventHandler(this.dgvNotas_CellContentClick);
				DataGridViewCellEventHandler dataGridViewCellEventHandler3 = new DataGridViewCellEventHandler(this.dgvNotas_CellContextMenuStripChanged);
				DataGridView dataGridView = this._dgvNotas;
				if (dataGridView != null)
				{
					dataGridView.CellClick -= dataGridViewCellEventHandler;
					dataGridView.MouseUp -= mouseEventHandler;
					dataGridView.CellContentClick -= dataGridViewCellEventHandler2;
					dataGridView.CellContextMenuStripChanged -= dataGridViewCellEventHandler3;
				}
				this._dgvNotas = value;
				dataGridView = this._dgvNotas;
				if (dataGridView != null)
				{
					dataGridView.CellClick += dataGridViewCellEventHandler;
					dataGridView.MouseUp += mouseEventHandler;
					dataGridView.CellContentClick += dataGridViewCellEventHandler2;
					dataGridView.CellContextMenuStripChanged += dataGridViewCellEventHandler3;
				}
			}
		}

		// Token: 0x17000459 RID: 1113
		// (get) Token: 0x06000A48 RID: 2632 RVA: 0x000073CE File Offset: 0x000057CE
		// (set) Token: 0x06000A49 RID: 2633 RVA: 0x000073D8 File Offset: 0x000057D8
		private Label _Label21;
		internal virtual Label Label21
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700045A RID: 1114
		// (get) Token: 0x06000A4A RID: 2634 RVA: 0x000073E1 File Offset: 0x000057E1
		// (set) Token: 0x06000A4B RID: 2635 RVA: 0x000073EB File Offset: 0x000057EB
		private TextBox _txtretirostotal;
		internal virtual TextBox txtretirostotal
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700045B RID: 1115
		// (get) Token: 0x06000A4C RID: 2636 RVA: 0x000073F4 File Offset: 0x000057F4
		// (set) Token: 0x06000A4D RID: 2637 RVA: 0x000073FE File Offset: 0x000057FE
		private Label _Label20;
		internal virtual Label Label20
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700045C RID: 1116
		// (get) Token: 0x06000A4E RID: 2638 RVA: 0x00007407 File Offset: 0x00005807
		// (set) Token: 0x06000A4F RID: 2639 RVA: 0x00007411 File Offset: 0x00005811
		private TextBox _txtTotalPropinas;
		internal virtual TextBox txtTotalPropinas
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700045D RID: 1117
		// (get) Token: 0x06000A50 RID: 2640 RVA: 0x0000741A File Offset: 0x0000581A
		// (set) Token: 0x06000A51 RID: 2641 RVA: 0x00007424 File Offset: 0x00005824
		private TextBox _txtCuentasModificar;
		internal virtual TextBox txtCuentasModificar
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700045E RID: 1118
		// (get) Token: 0x06000A52 RID: 2642 RVA: 0x0000742D File Offset: 0x0000582D
		// (set) Token: 0x06000A53 RID: 2643 RVA: 0x00007437 File Offset: 0x00005837
		private Label _Label12;
		internal virtual Label Label12
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700045F RID: 1119
		// (get) Token: 0x06000A54 RID: 2644 RVA: 0x00007440 File Offset: 0x00005840
		// (set) Token: 0x06000A55 RID: 2645 RVA: 0x000F908C File Offset: 0x000F748C
		private Button _btnCancelar;
		internal virtual Button btnCancelar
		{
			[CompilerGenerated]
			get
			{
				return this._btnCancelar;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.btnCancelar_Click);
				Button button = this._btnCancelar;
				if (button != null)
				{
					button.Click -= eventHandler;
				}
				this._btnCancelar = value;
				button = this._btnCancelar;
				if (button != null)
				{
					button.Click += eventHandler;
				}
			}
		}

		// Token: 0x17000460 RID: 1120
		// (get) Token: 0x06000A56 RID: 2646 RVA: 0x0000744A File Offset: 0x0000584A
		// (set) Token: 0x06000A57 RID: 2647 RVA: 0x00007454 File Offset: 0x00005854
		private TextBox _txtCuentasTotal;
		internal virtual TextBox txtCuentasTotal
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000461 RID: 1121
		// (get) Token: 0x06000A58 RID: 2648 RVA: 0x0000745D File Offset: 0x0000585D
		// (set) Token: 0x06000A59 RID: 2649 RVA: 0x000F90D0 File Offset: 0x000F74D0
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

		// Token: 0x17000462 RID: 1122
		// (get) Token: 0x06000A5A RID: 2650 RVA: 0x00007467 File Offset: 0x00005867
		// (set) Token: 0x06000A5B RID: 2651 RVA: 0x00007471 File Offset: 0x00005871
		private Label _Label11;
		internal virtual Label Label11
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000463 RID: 1123
		// (get) Token: 0x06000A5C RID: 2652 RVA: 0x0000747A File Offset: 0x0000587A
		// (set) Token: 0x06000A5D RID: 2653 RVA: 0x00007484 File Offset: 0x00005884
		private TextBox _txtDifPorcen;
		internal virtual TextBox txtDifPorcen
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000464 RID: 1124
		// (get) Token: 0x06000A5E RID: 2654 RVA: 0x0000748D File Offset: 0x0000588D
		// (set) Token: 0x06000A5F RID: 2655 RVA: 0x00007497 File Offset: 0x00005897
		private Label _Label9;
		internal virtual Label Label9
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000465 RID: 1125
		// (get) Token: 0x06000A60 RID: 2656 RVA: 0x000074A0 File Offset: 0x000058A0
		// (set) Token: 0x06000A61 RID: 2657 RVA: 0x000074AA File Offset: 0x000058AA
		private TextBox _txtEfectivoAnt;
		internal virtual TextBox txtEfectivoAnt
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000466 RID: 1126
		// (get) Token: 0x06000A62 RID: 2658 RVA: 0x000074B3 File Offset: 0x000058B3
		// (set) Token: 0x06000A63 RID: 2659 RVA: 0x000074BD File Offset: 0x000058BD
		private TextBox _txtEfectivoCaja;
		internal virtual TextBox txtEfectivoCaja
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000467 RID: 1127
		// (get) Token: 0x06000A64 RID: 2660 RVA: 0x000074C6 File Offset: 0x000058C6
		// (set) Token: 0x06000A65 RID: 2661 RVA: 0x000074D0 File Offset: 0x000058D0
		private Label _Label13;
		internal virtual Label Label13
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000468 RID: 1128
		// (get) Token: 0x06000A66 RID: 2662 RVA: 0x000074D9 File Offset: 0x000058D9
		// (set) Token: 0x06000A67 RID: 2663 RVA: 0x000074E3 File Offset: 0x000058E3
		private Label _Label10;
		internal virtual Label Label10
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000469 RID: 1129
		// (get) Token: 0x06000A68 RID: 2664 RVA: 0x000074EC File Offset: 0x000058EC
		// (set) Token: 0x06000A69 RID: 2665 RVA: 0x000074F6 File Offset: 0x000058F6
		private TextBox _txtDifImporte;
		internal virtual TextBox txtDifImporte
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700046A RID: 1130
		// (get) Token: 0x06000A6A RID: 2666 RVA: 0x000074FF File Offset: 0x000058FF
		// (set) Token: 0x06000A6B RID: 2667 RVA: 0x00007509 File Offset: 0x00005909
		private TextBox _txtEfectivoFiscal;
		internal virtual TextBox txtEfectivoFiscal
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700046B RID: 1131
		// (get) Token: 0x06000A6C RID: 2668 RVA: 0x00007512 File Offset: 0x00005912
		// (set) Token: 0x06000A6D RID: 2669 RVA: 0x0000751C File Offset: 0x0000591C
		private Label _Label14;
		internal virtual Label Label14
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700046C RID: 1132
		// (get) Token: 0x06000A6E RID: 2670 RVA: 0x00007525 File Offset: 0x00005925
		// (set) Token: 0x06000A6F RID: 2671 RVA: 0x0000752F File Offset: 0x0000592F
		private Label _Label16;
		internal virtual Label Label16
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700046D RID: 1133
		// (get) Token: 0x06000A70 RID: 2672 RVA: 0x00007538 File Offset: 0x00005938
		// (set) Token: 0x06000A71 RID: 2673 RVA: 0x00007542 File Offset: 0x00005942
		private TextBox _txtImpNuevo;
		internal virtual TextBox txtImpNuevo
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700046E RID: 1134
		// (get) Token: 0x06000A72 RID: 2674 RVA: 0x0000754B File Offset: 0x0000594B
		// (set) Token: 0x06000A73 RID: 2675 RVA: 0x00007555 File Offset: 0x00005955
		private TextBox _txtImpAnterior;
		internal virtual TextBox txtImpAnterior
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700046F RID: 1135
		// (get) Token: 0x06000A74 RID: 2676 RVA: 0x0000755E File Offset: 0x0000595E
		// (set) Token: 0x06000A75 RID: 2677 RVA: 0x00007568 File Offset: 0x00005968
		private Label _Label15;
		internal virtual Label Label15
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000470 RID: 1136
		// (get) Token: 0x06000A76 RID: 2678 RVA: 0x00007571 File Offset: 0x00005971
		// (set) Token: 0x06000A77 RID: 2679 RVA: 0x0000757B File Offset: 0x0000597B
		private Label _Label22;
		internal virtual Label Label22
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000471 RID: 1137
		// (get) Token: 0x06000A78 RID: 2680 RVA: 0x00007584 File Offset: 0x00005984
		// (set) Token: 0x06000A79 RID: 2681 RVA: 0x0000758E File Offset: 0x0000598E
		private TextBox _txtDepositos;
		internal virtual TextBox txtDepositos
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000472 RID: 1138
		// (get) Token: 0x06000A7A RID: 2682 RVA: 0x00007597 File Offset: 0x00005997
		// (set) Token: 0x06000A7B RID: 2683 RVA: 0x000075A1 File Offset: 0x000059A1
		private Label _Label24;
		internal virtual Label Label24
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000473 RID: 1139
		// (get) Token: 0x06000A7C RID: 2684 RVA: 0x000075AA File Offset: 0x000059AA
		// (set) Token: 0x06000A7D RID: 2685 RVA: 0x000F9114 File Offset: 0x000F7514
		private TextBox _txtVentaFacturada;
		internal virtual TextBox txtVentaFacturada
		{
			[CompilerGenerated]
			get
			{
				return this._txtVentaFacturada;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.txtVentaFacturada_TextChanged);
				TextBox textBox = this._txtVentaFacturada;
				if (textBox != null)
				{
					textBox.TextChanged -= eventHandler;
				}
				this._txtVentaFacturada = value;
				textBox = this._txtVentaFacturada;
				if (textBox != null)
				{
					textBox.TextChanged += eventHandler;
				}
			}
		}

		// Token: 0x17000474 RID: 1140
		// (get) Token: 0x06000A7E RID: 2686 RVA: 0x000075B4 File Offset: 0x000059B4
		// (set) Token: 0x06000A7F RID: 2687 RVA: 0x000075BE File Offset: 0x000059BE
		private Label _lblventasinfacturar;
		internal virtual Label lblventasinfacturar
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000475 RID: 1141
		// (get) Token: 0x06000A80 RID: 2688 RVA: 0x000075C7 File Offset: 0x000059C7
		// (set) Token: 0x06000A81 RID: 2689 RVA: 0x000F9158 File Offset: 0x000F7558
		private TextBox _txtventasinfacturar;
		internal virtual TextBox txtventasinfacturar
		{
			[CompilerGenerated]
			get
			{
				return this._txtventasinfacturar;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.txtventasinfacturar_TextChanged);
				TextBox textBox = this._txtventasinfacturar;
				if (textBox != null)
				{
					textBox.TextChanged -= eventHandler;
				}
				this._txtventasinfacturar = value;
				textBox = this._txtventasinfacturar;
				if (textBox != null)
				{
					textBox.TextChanged += eventHandler;
				}
			}
		}

		// Token: 0x17000476 RID: 1142
		// (get) Token: 0x06000A82 RID: 2690 RVA: 0x000075D1 File Offset: 0x000059D1
		// (set) Token: 0x06000A83 RID: 2691 RVA: 0x000075DB File Offset: 0x000059DB
		private Label _Label26;
		internal virtual Label Label26
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000477 RID: 1143
		// (get) Token: 0x06000A84 RID: 2692 RVA: 0x000075E4 File Offset: 0x000059E4
		// (set) Token: 0x06000A85 RID: 2693 RVA: 0x000075EE File Offset: 0x000059EE
		private TextBox _txtFacturaPUB;
		internal virtual TextBox txtFacturaPUB
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000478 RID: 1144
		// (get) Token: 0x06000A86 RID: 2694 RVA: 0x000075F7 File Offset: 0x000059F7
		// (set) Token: 0x06000A87 RID: 2695 RVA: 0x00007601 File Offset: 0x00005A01
		private Label _Label27;
		internal virtual Label Label27
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000479 RID: 1145
		// (get) Token: 0x06000A88 RID: 2696 RVA: 0x0000760A File Offset: 0x00005A0A
		// (set) Token: 0x06000A89 RID: 2697 RVA: 0x000F919C File Offset: 0x000F759C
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

		// Token: 0x1700047A RID: 1146
		// (get) Token: 0x06000A8A RID: 2698 RVA: 0x00007614 File Offset: 0x00005A14
		// (set) Token: 0x06000A8B RID: 2699 RVA: 0x0000761E File Offset: 0x00005A1E
		private Label _lblventaenVales;
		internal virtual Label lblventaenVales
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700047B RID: 1147
		// (get) Token: 0x06000A8C RID: 2700 RVA: 0x00007627 File Offset: 0x00005A27
		// (set) Token: 0x06000A8D RID: 2701 RVA: 0x00007631 File Offset: 0x00005A31
		private TextBox _txtVales;
		internal virtual TextBox txtVales
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700047C RID: 1148
		// (get) Token: 0x06000A8E RID: 2702 RVA: 0x0000763A File Offset: 0x00005A3A
		// (set) Token: 0x06000A8F RID: 2703 RVA: 0x00007644 File Offset: 0x00005A44
		private Label _lblventaenotros;
		internal virtual Label lblventaenotros
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700047D RID: 1149
		// (get) Token: 0x06000A90 RID: 2704 RVA: 0x0000764D File Offset: 0x00005A4D
		// (set) Token: 0x06000A91 RID: 2705 RVA: 0x00007657 File Offset: 0x00005A57
		private TextBox _txtVentasOtros;
		internal virtual TextBox txtVentasOtros
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700047E RID: 1150
		// (get) Token: 0x06000A92 RID: 2706 RVA: 0x00007660 File Offset: 0x00005A60
		// (set) Token: 0x06000A93 RID: 2707 RVA: 0x0000766A File Offset: 0x00005A6A
		private Label _lblVentaentarjeta;
		internal virtual Label lblVentaentarjeta
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700047F RID: 1151
		// (get) Token: 0x06000A94 RID: 2708 RVA: 0x00007673 File Offset: 0x00005A73
		// (set) Token: 0x06000A95 RID: 2709 RVA: 0x0000767D File Offset: 0x00005A7D
		private TextBox _txtVentaTarjeta;
		internal virtual TextBox txtVentaTarjeta
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000480 RID: 1152
		// (get) Token: 0x06000A96 RID: 2710 RVA: 0x00007686 File Offset: 0x00005A86
		// (set) Token: 0x06000A97 RID: 2711 RVA: 0x00007690 File Offset: 0x00005A90
		private Label _lbldifvales;
		internal virtual Label lbldifvales
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000481 RID: 1153
		// (get) Token: 0x06000A98 RID: 2712 RVA: 0x00007699 File Offset: 0x00005A99
		// (set) Token: 0x06000A99 RID: 2713 RVA: 0x000076A3 File Offset: 0x00005AA3
		private TextBox _txtdifvales;
		internal virtual TextBox txtdifvales
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000482 RID: 1154
		// (get) Token: 0x06000A9A RID: 2714 RVA: 0x000076AC File Offset: 0x00005AAC
		// (set) Token: 0x06000A9B RID: 2715 RVA: 0x000076B6 File Offset: 0x00005AB6
		private Label _lbldifotros;
		internal virtual Label lbldifotros
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000483 RID: 1155
		// (get) Token: 0x06000A9C RID: 2716 RVA: 0x000076BF File Offset: 0x00005ABF
		// (set) Token: 0x06000A9D RID: 2717 RVA: 0x000076C9 File Offset: 0x00005AC9
		private TextBox _txtdifotros;
		internal virtual TextBox txtdifotros
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000484 RID: 1156
		// (get) Token: 0x06000A9E RID: 2718 RVA: 0x000076D2 File Offset: 0x00005AD2
		// (set) Token: 0x06000A9F RID: 2719 RVA: 0x000076DC File Offset: 0x00005ADC
		private Label _lbldifTarjeta;
		internal virtual Label lbldifTarjeta
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000485 RID: 1157
		// (get) Token: 0x06000AA0 RID: 2720 RVA: 0x000076E5 File Offset: 0x00005AE5
		// (set) Token: 0x06000AA1 RID: 2721 RVA: 0x000076EF File Offset: 0x00005AEF
		private TextBox _txtDifTarjeta;
		internal virtual TextBox txtDifTarjeta
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000486 RID: 1158
		// (get) Token: 0x06000AA2 RID: 2722 RVA: 0x000076F8 File Offset: 0x00005AF8
		// (set) Token: 0x06000AA3 RID: 2723 RVA: 0x00007702 File Offset: 0x00005B02
		private Label _Label25;
		internal virtual Label Label25
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000487 RID: 1159
		// (get) Token: 0x06000AA4 RID: 2724 RVA: 0x0000770B File Offset: 0x00005B0B
		// (set) Token: 0x06000AA5 RID: 2725 RVA: 0x00007715 File Offset: 0x00005B15
		private TextBox _txtPropinasNuevo;
		internal virtual TextBox txtPropinasNuevo
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000488 RID: 1160
		// (get) Token: 0x06000AA6 RID: 2726 RVA: 0x0000771E File Offset: 0x00005B1E
		// (set) Token: 0x06000AA7 RID: 2727 RVA: 0x00007728 File Offset: 0x00005B28
		private Panel _Panelvercortes;
		internal virtual Panel Panelvercortes
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000489 RID: 1161
		// (get) Token: 0x06000AA8 RID: 2728 RVA: 0x00007731 File Offset: 0x00005B31
		// (set) Token: 0x06000AA9 RID: 2729 RVA: 0x0000773B File Offset: 0x00005B3B
		private Label _Label38;
		internal virtual Label Label38
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700048A RID: 1162
		// (get) Token: 0x06000AAA RID: 2730 RVA: 0x00007744 File Offset: 0x00005B44
		// (set) Token: 0x06000AAB RID: 2731 RVA: 0x0000774E File Offset: 0x00005B4E
		private Label _Label37;
		internal virtual Label Label37
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700048B RID: 1163
		// (get) Token: 0x06000AAC RID: 2732 RVA: 0x00007757 File Offset: 0x00005B57
		// (set) Token: 0x06000AAD RID: 2733 RVA: 0x00007761 File Offset: 0x00005B61
		private Label _Label36;
		internal virtual Label Label36
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700048C RID: 1164
		// (get) Token: 0x06000AAE RID: 2734 RVA: 0x0000776A File Offset: 0x00005B6A
		// (set) Token: 0x06000AAF RID: 2735 RVA: 0x00007774 File Offset: 0x00005B74
		private Label _Label35;
		internal virtual Label Label35
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700048D RID: 1165
		// (get) Token: 0x06000AB0 RID: 2736 RVA: 0x0000777D File Offset: 0x00005B7D
		// (set) Token: 0x06000AB1 RID: 2737 RVA: 0x00007787 File Offset: 0x00005B87
		private Label _Label34;
		internal virtual Label Label34
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700048E RID: 1166
		// (get) Token: 0x06000AB2 RID: 2738 RVA: 0x00007790 File Offset: 0x00005B90
		// (set) Token: 0x06000AB3 RID: 2739 RVA: 0x0000779A File Offset: 0x00005B9A
		private Label _Label33;
		internal virtual Label Label33
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700048F RID: 1167
		// (get) Token: 0x06000AB4 RID: 2740 RVA: 0x000077A3 File Offset: 0x00005BA3
		// (set) Token: 0x06000AB5 RID: 2741 RVA: 0x000077AD File Offset: 0x00005BAD
		private Label _Label32;
		internal virtual Label Label32
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000490 RID: 1168
		// (get) Token: 0x06000AB6 RID: 2742 RVA: 0x000077B6 File Offset: 0x00005BB6
		// (set) Token: 0x06000AB7 RID: 2743 RVA: 0x000077C0 File Offset: 0x00005BC0
		private Label _Label31;
		internal virtual Label Label31
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000491 RID: 1169
		// (get) Token: 0x06000AB8 RID: 2744 RVA: 0x000077C9 File Offset: 0x00005BC9
		// (set) Token: 0x06000AB9 RID: 2745 RVA: 0x000077D3 File Offset: 0x00005BD3
		private Label _Label30;
		internal virtual Label Label30
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000492 RID: 1170
		// (get) Token: 0x06000ABA RID: 2746 RVA: 0x000077DC File Offset: 0x00005BDC
		// (set) Token: 0x06000ABB RID: 2747 RVA: 0x000077E6 File Offset: 0x00005BE6
		private Label _Label29;
		internal virtual Label Label29
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000493 RID: 1171
		// (get) Token: 0x06000ABC RID: 2748 RVA: 0x000077EF File Offset: 0x00005BEF
		// (set) Token: 0x06000ABD RID: 2749 RVA: 0x000077F9 File Offset: 0x00005BF9
		private Label _Label28;
		internal virtual Label Label28
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000494 RID: 1172
		// (get) Token: 0x06000ABE RID: 2750 RVA: 0x00007802 File Offset: 0x00005C02
		// (set) Token: 0x06000ABF RID: 2751 RVA: 0x0000780C File Offset: 0x00005C0C
		private Label _lblcortetarjetaanterior;
		internal virtual Label lblcortetarjetaanterior
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000495 RID: 1173
		// (get) Token: 0x06000AC0 RID: 2752 RVA: 0x00007815 File Offset: 0x00005C15
		// (set) Token: 0x06000AC1 RID: 2753 RVA: 0x0000781F File Offset: 0x00005C1F
		private Label _lblcorteefectivoanterior;
		internal virtual Label lblcorteefectivoanterior
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000496 RID: 1174
		// (get) Token: 0x06000AC2 RID: 2754 RVA: 0x00007828 File Offset: 0x00005C28
		// (set) Token: 0x06000AC3 RID: 2755 RVA: 0x00007832 File Offset: 0x00005C32
		private Label _lblcorteanteriorotros;
		internal virtual Label lblcorteanteriorotros
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000497 RID: 1175
		// (get) Token: 0x06000AC4 RID: 2756 RVA: 0x0000783B File Offset: 0x00005C3B
		// (set) Token: 0x06000AC5 RID: 2757 RVA: 0x00007845 File Offset: 0x00005C45
		private Label _lblcorteanteriorvales;
		internal virtual Label lblcorteanteriorvales
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000498 RID: 1176
		// (get) Token: 0x06000AC6 RID: 2758 RVA: 0x0000784E File Offset: 0x00005C4E
		// (set) Token: 0x06000AC7 RID: 2759 RVA: 0x00007858 File Offset: 0x00005C58
		private Label _lblcorteanteriordepositosenefectivo;
		internal virtual Label lblcorteanteriordepositosenefectivo
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000499 RID: 1177
		// (get) Token: 0x06000AC8 RID: 2760 RVA: 0x00007861 File Offset: 0x00005C61
		// (set) Token: 0x06000AC9 RID: 2761 RVA: 0x0000786B File Offset: 0x00005C6B
		private Label _lblcorteanteriorretirosefectivo;
		internal virtual Label lblcorteanteriorretirosefectivo
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700049A RID: 1178
		// (get) Token: 0x06000ACA RID: 2762 RVA: 0x00007874 File Offset: 0x00005C74
		// (set) Token: 0x06000ACB RID: 2763 RVA: 0x0000787E File Offset: 0x00005C7E
		private Label _lblcorteanteriorpropinas;
		internal virtual Label lblcorteanteriorpropinas
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700049B RID: 1179
		// (get) Token: 0x06000ACC RID: 2764 RVA: 0x00007887 File Offset: 0x00005C87
		// (set) Token: 0x06000ACD RID: 2765 RVA: 0x00007891 File Offset: 0x00005C91
		private Label _lblcorteanteriorsaldo;
		internal virtual Label lblcorteanteriorsaldo
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700049C RID: 1180
		// (get) Token: 0x06000ACE RID: 2766 RVA: 0x0000789A File Offset: 0x00005C9A
		// (set) Token: 0x06000ACF RID: 2767 RVA: 0x000078A4 File Offset: 0x00005CA4
		private Label _lblcorteanteriorefectivofinal;
		internal virtual Label lblcorteanteriorefectivofinal
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700049D RID: 1181
		// (get) Token: 0x06000AD0 RID: 2768 RVA: 0x000078AD File Offset: 0x00005CAD
		// (set) Token: 0x06000AD1 RID: 2769 RVA: 0x000078B7 File Offset: 0x00005CB7
		private Label _Label41;
		internal virtual Label Label41
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700049E RID: 1182
		// (get) Token: 0x06000AD2 RID: 2770 RVA: 0x000078C0 File Offset: 0x00005CC0
		// (set) Token: 0x06000AD3 RID: 2771 RVA: 0x000078CA File Offset: 0x00005CCA
		private Label _Label42;
		internal virtual Label Label42
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700049F RID: 1183
		// (get) Token: 0x06000AD4 RID: 2772 RVA: 0x000078D3 File Offset: 0x00005CD3
		// (set) Token: 0x06000AD5 RID: 2773 RVA: 0x000078DD File Offset: 0x00005CDD
		private Label _Label43;
		internal virtual Label Label43
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170004A0 RID: 1184
		// (get) Token: 0x06000AD6 RID: 2774 RVA: 0x000078E6 File Offset: 0x00005CE6
		// (set) Token: 0x06000AD7 RID: 2775 RVA: 0x000078F0 File Offset: 0x00005CF0
		private Label _Label44;
		internal virtual Label Label44
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170004A1 RID: 1185
		// (get) Token: 0x06000AD8 RID: 2776 RVA: 0x000078F9 File Offset: 0x00005CF9
		// (set) Token: 0x06000AD9 RID: 2777 RVA: 0x00007903 File Offset: 0x00005D03
		private Label _Label45;
		internal virtual Label Label45
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170004A2 RID: 1186
		// (get) Token: 0x06000ADA RID: 2778 RVA: 0x0000790C File Offset: 0x00005D0C
		// (set) Token: 0x06000ADB RID: 2779 RVA: 0x00007916 File Offset: 0x00005D16
		private Label _Label46;
		internal virtual Label Label46
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170004A3 RID: 1187
		// (get) Token: 0x06000ADC RID: 2780 RVA: 0x0000791F File Offset: 0x00005D1F
		// (set) Token: 0x06000ADD RID: 2781 RVA: 0x00007929 File Offset: 0x00005D29
		private Label _Label47;
		internal virtual Label Label47
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170004A4 RID: 1188
		// (get) Token: 0x06000ADE RID: 2782 RVA: 0x00007932 File Offset: 0x00005D32
		// (set) Token: 0x06000ADF RID: 2783 RVA: 0x0000793C File Offset: 0x00005D3C
		private Label _Label48;
		internal virtual Label Label48
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170004A5 RID: 1189
		// (get) Token: 0x06000AE0 RID: 2784 RVA: 0x00007945 File Offset: 0x00005D45
		// (set) Token: 0x06000AE1 RID: 2785 RVA: 0x0000794F File Offset: 0x00005D4F
		private Label _Label49;
		internal virtual Label Label49
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170004A6 RID: 1190
		// (get) Token: 0x06000AE2 RID: 2786 RVA: 0x00007958 File Offset: 0x00005D58
		// (set) Token: 0x06000AE3 RID: 2787 RVA: 0x00007962 File Offset: 0x00005D62
		private Label _Label39;
		internal virtual Label Label39
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170004A7 RID: 1191
		// (get) Token: 0x06000AE4 RID: 2788 RVA: 0x0000796B File Offset: 0x00005D6B
		// (set) Token: 0x06000AE5 RID: 2789 RVA: 0x00007975 File Offset: 0x00005D75
		private Label _lblcortefondoinicialanterior;
		internal virtual Label lblcortefondoinicialanterior
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170004A8 RID: 1192
		// (get) Token: 0x06000AE6 RID: 2790 RVA: 0x0000797E File Offset: 0x00005D7E
		// (set) Token: 0x06000AE7 RID: 2791 RVA: 0x00007988 File Offset: 0x00005D88
		private Label _lblfondoinicialnuevo;
		internal virtual Label lblfondoinicialnuevo
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170004A9 RID: 1193
		// (get) Token: 0x06000AE8 RID: 2792 RVA: 0x00007991 File Offset: 0x00005D91
		// (set) Token: 0x06000AE9 RID: 2793 RVA: 0x0000799B File Offset: 0x00005D9B
		private Label _lblcorteefectivonuevo;
		internal virtual Label lblcorteefectivonuevo
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170004AA RID: 1194
		// (get) Token: 0x06000AEA RID: 2794 RVA: 0x000079A4 File Offset: 0x00005DA4
		// (set) Token: 0x06000AEB RID: 2795 RVA: 0x000F91E0 File Offset: 0x000F75E0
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

		// Token: 0x170004AB RID: 1195
		// (get) Token: 0x06000AEC RID: 2796 RVA: 0x000079AE File Offset: 0x00005DAE
		// (set) Token: 0x06000AED RID: 2797 RVA: 0x000079B8 File Offset: 0x00005DB8
		private Label _lblcortetarjetanuevo;
		internal virtual Label lblcortetarjetanuevo
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170004AC RID: 1196
		// (get) Token: 0x06000AEE RID: 2798 RVA: 0x000079C1 File Offset: 0x00005DC1
		// (set) Token: 0x06000AEF RID: 2799 RVA: 0x000079CB File Offset: 0x00005DCB
		private Label _lblcortenuevovales;
		internal virtual Label lblcortenuevovales
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170004AD RID: 1197
		// (get) Token: 0x06000AF0 RID: 2800 RVA: 0x000079D4 File Offset: 0x00005DD4
		// (set) Token: 0x06000AF1 RID: 2801 RVA: 0x000079DE File Offset: 0x00005DDE
		private Label _lblcortenuevotros;
		internal virtual Label lblcortenuevotros
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170004AE RID: 1198
		// (get) Token: 0x06000AF2 RID: 2802 RVA: 0x000079E7 File Offset: 0x00005DE7
		// (set) Token: 0x06000AF3 RID: 2803 RVA: 0x000079F1 File Offset: 0x00005DF1
		private Label _lblcortenuevodepositos;
		internal virtual Label lblcortenuevodepositos
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170004AF RID: 1199
		// (get) Token: 0x06000AF4 RID: 2804 RVA: 0x000079FA File Offset: 0x00005DFA
		// (set) Token: 0x06000AF5 RID: 2805 RVA: 0x00007A04 File Offset: 0x00005E04
		private Label _lblcortenuevoretiros;
		internal virtual Label lblcortenuevoretiros
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170004B0 RID: 1200
		// (get) Token: 0x06000AF6 RID: 2806 RVA: 0x00007A0D File Offset: 0x00005E0D
		// (set) Token: 0x06000AF7 RID: 2807 RVA: 0x00007A17 File Offset: 0x00005E17
		private Label _lblpropinascortenuevo;
		internal virtual Label lblpropinascortenuevo
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170004B1 RID: 1201
		// (get) Token: 0x06000AF8 RID: 2808 RVA: 0x00007A20 File Offset: 0x00005E20
		// (set) Token: 0x06000AF9 RID: 2809 RVA: 0x00007A2A File Offset: 0x00005E2A
		private Label _lblsaldofinarlcortenuevo;
		internal virtual Label lblsaldofinarlcortenuevo
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170004B2 RID: 1202
		// (get) Token: 0x06000AFA RID: 2810 RVA: 0x00007A33 File Offset: 0x00005E33
		// (set) Token: 0x06000AFB RID: 2811 RVA: 0x00007A3D File Offset: 0x00005E3D
		private Label _lblEfectivonuevocorte;
		internal virtual Label lblEfectivonuevocorte
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170004B3 RID: 1203
		// (get) Token: 0x06000AFC RID: 2812 RVA: 0x00007A46 File Offset: 0x00005E46
		// (set) Token: 0x06000AFD RID: 2813 RVA: 0x00007A50 File Offset: 0x00005E50
		private Label _Label51;
		internal virtual Label Label51
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170004B4 RID: 1204
		// (get) Token: 0x06000AFE RID: 2814 RVA: 0x00007A59 File Offset: 0x00005E59
		// (set) Token: 0x06000AFF RID: 2815 RVA: 0x00007A63 File Offset: 0x00005E63
		private Label _Label52;
		internal virtual Label Label52
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170004B5 RID: 1205
		// (get) Token: 0x06000B00 RID: 2816 RVA: 0x00007A6C File Offset: 0x00005E6C
		// (set) Token: 0x06000B01 RID: 2817 RVA: 0x00007A76 File Offset: 0x00005E76
		private CheckBox _CheckBoxfondocaja;
		internal virtual CheckBox CheckBoxfondocaja
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170004B6 RID: 1206
		// (get) Token: 0x06000B02 RID: 2818 RVA: 0x00007A7F File Offset: 0x00005E7F
		// (set) Token: 0x06000B03 RID: 2819 RVA: 0x00007A89 File Offset: 0x00005E89
		private Label _Label50;
		internal virtual Label Label50
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170004B7 RID: 1207
		// (get) Token: 0x06000B04 RID: 2820 RVA: 0x00007A92 File Offset: 0x00005E92
		// (set) Token: 0x06000B05 RID: 2821 RVA: 0x00007A9C File Offset: 0x00005E9C
		private Panel _Panel2;
		internal virtual Panel Panel2
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170004B8 RID: 1208
		// (get) Token: 0x06000B06 RID: 2822 RVA: 0x00007AA5 File Offset: 0x00005EA5
		// (set) Token: 0x06000B07 RID: 2823 RVA: 0x00007AAF File Offset: 0x00005EAF
		private Label _Label54;
		internal virtual Label Label54
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170004B9 RID: 1209
		// (get) Token: 0x06000B08 RID: 2824 RVA: 0x00007AB8 File Offset: 0x00005EB8
		// (set) Token: 0x06000B09 RID: 2825 RVA: 0x00007AC2 File Offset: 0x00005EC2
		private Panel _Panel11;
		internal virtual Panel Panel11
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170004BA RID: 1210
		// (get) Token: 0x06000B0A RID: 2826 RVA: 0x00007ACB File Offset: 0x00005ECB
		// (set) Token: 0x06000B0B RID: 2827 RVA: 0x00007AD5 File Offset: 0x00005ED5
		private DataGridView _DataGridFoliosRenumerar;
		internal virtual DataGridView DataGridFoliosRenumerar
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170004BB RID: 1211
		// (get) Token: 0x06000B0C RID: 2828 RVA: 0x00007ADE File Offset: 0x00005EDE
		// (set) Token: 0x06000B0D RID: 2829 RVA: 0x00007AE8 File Offset: 0x00005EE8
		private Label _lblpuerto;
		internal virtual Label lblpuerto
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170004BC RID: 1212
		// (get) Token: 0x06000B0E RID: 2830 RVA: 0x00007AF1 File Offset: 0x00005EF1
		// (set) Token: 0x06000B0F RID: 2831 RVA: 0x00007AFB File Offset: 0x00005EFB
		private Label _lblfechayhora;
		internal virtual Label lblfechayhora
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170004BD RID: 1213
		// (get) Token: 0x06000B10 RID: 2832 RVA: 0x00007B04 File Offset: 0x00005F04
		// (set) Token: 0x06000B11 RID: 2833 RVA: 0x00007B0E File Offset: 0x00005F0E
		private Label _lblemail;
		internal virtual Label lblemail
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170004BE RID: 1214
		// (get) Token: 0x06000B12 RID: 2834 RVA: 0x00007B17 File Offset: 0x00005F17
		// (set) Token: 0x06000B13 RID: 2835 RVA: 0x00007B21 File Offset: 0x00005F21
		private Panel _Panel4;
		internal virtual Panel Panel4
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170004BF RID: 1215
		// (get) Token: 0x06000B14 RID: 2836 RVA: 0x00007B2A File Offset: 0x00005F2A
		// (set) Token: 0x06000B15 RID: 2837 RVA: 0x000F9224 File Offset: 0x000F7624
		private PictureBox _PictureBox6;
		internal virtual PictureBox PictureBox6
		{
			[CompilerGenerated]
			get
			{
				return this._PictureBox6;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.PictureBox6_Click);
				PictureBox pictureBox = this._PictureBox6;
				if (pictureBox != null)
				{
					pictureBox.Click -= eventHandler;
				}
				this._PictureBox6 = value;
				pictureBox = this._PictureBox6;
				if (pictureBox != null)
				{
					pictureBox.Click += eventHandler;
				}
			}
		}

		// Token: 0x170004C0 RID: 1216
		// (get) Token: 0x06000B16 RID: 2838 RVA: 0x00007B34 File Offset: 0x00005F34
		// (set) Token: 0x06000B17 RID: 2839 RVA: 0x000F9268 File Offset: 0x000F7668
		private PictureBox _PictureBox5;
		internal virtual PictureBox PictureBox5
		{
			[CompilerGenerated]
			get
			{
				return this._PictureBox5;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.PictureBox5_Click);
				PictureBox pictureBox = this._PictureBox5;
				if (pictureBox != null)
				{
					pictureBox.Click -= eventHandler;
				}
				this._PictureBox5 = value;
				pictureBox = this._PictureBox5;
				if (pictureBox != null)
				{
					pictureBox.Click += eventHandler;
				}
			}
		}

		// Token: 0x170004C1 RID: 1217
		// (get) Token: 0x06000B18 RID: 2840 RVA: 0x00007B3E File Offset: 0x00005F3E
		// (set) Token: 0x06000B19 RID: 2841 RVA: 0x00007B48 File Offset: 0x00005F48
		private Label _lblOrdenDeCuentas;
		internal virtual Label lblOrdenDeCuentas
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170004C2 RID: 1218
		// (get) Token: 0x06000B1A RID: 2842 RVA: 0x00007B51 File Offset: 0x00005F51
		// (set) Token: 0x06000B1B RID: 2843 RVA: 0x000F92AC File Offset: 0x000F76AC
		private Label _lblFolioIni;
		internal virtual Label lblFolioIni
		{
			[CompilerGenerated]
			get
			{
				return this._lblFolioIni;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.lblFolioIni_Click);
				Label label = this._lblFolioIni;
				if (label != null)
				{
					label.Click -= eventHandler;
				}
				this._lblFolioIni = value;
				label = this._lblFolioIni;
				if (label != null)
				{
					label.Click += eventHandler;
				}
			}
		}

		// Token: 0x170004C3 RID: 1219
		// (get) Token: 0x06000B1C RID: 2844 RVA: 0x00007B5B File Offset: 0x00005F5B
		// (set) Token: 0x06000B1D RID: 2845 RVA: 0x00007B65 File Offset: 0x00005F65
		private Label _Label55;
		internal virtual Label Label55
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170004C4 RID: 1220
		// (get) Token: 0x06000B1E RID: 2846 RVA: 0x00007B6E File Offset: 0x00005F6E
		// (set) Token: 0x06000B1F RID: 2847 RVA: 0x00007B78 File Offset: 0x00005F78
		private CheckBox _CheckBoxCuentasCanceladas;
		internal virtual CheckBox CheckBoxCuentasCanceladas
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170004C5 RID: 1221
		// (get) Token: 0x06000B20 RID: 2848 RVA: 0x00007B81 File Offset: 0x00005F81
		// (set) Token: 0x06000B21 RID: 2849 RVA: 0x00007B8B File Offset: 0x00005F8B
		private Panel _Panel5;
		internal virtual Panel Panel5
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170004C6 RID: 1222
		// (get) Token: 0x06000B22 RID: 2850 RVA: 0x00007B94 File Offset: 0x00005F94
		// (set) Token: 0x06000B23 RID: 2851 RVA: 0x00007B9E File Offset: 0x00005F9E
		private Label _lblfecha_btm;
		internal virtual Label lblfecha_btm
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170004C7 RID: 1223
		// (get) Token: 0x06000B24 RID: 2852 RVA: 0x00007BA7 File Offset: 0x00005FA7
		// (set) Token: 0x06000B25 RID: 2853 RVA: 0x00007BB1 File Offset: 0x00005FB1
		private Label _lbltipobarrido;
		internal virtual Label lbltipobarrido
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170004C8 RID: 1224
		// (get) Token: 0x06000B26 RID: 2854 RVA: 0x00007BBA File Offset: 0x00005FBA
		// (set) Token: 0x06000B27 RID: 2855 RVA: 0x00007BC4 File Offset: 0x00005FC4
		private Label _lblAfectadboreal;
		internal virtual Label lblAfectadboreal
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170004C9 RID: 1225
		// (get) Token: 0x06000B28 RID: 2856 RVA: 0x00007BCD File Offset: 0x00005FCD
		// (set) Token: 0x06000B29 RID: 2857 RVA: 0x000F92F0 File Offset: 0x000F76F0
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
				EventHandler eventHandler = new EventHandler(this.Button1_Click_1);
				EventHandler eventHandler2 = new EventHandler(this.Button1_DoubleClick);
				Button button = this._Button1;
				if (button != null)
				{
					button.Click -= eventHandler;
					button.DoubleClick -= eventHandler2;
				}
				this._Button1 = value;
				button = this._Button1;
				if (button != null)
				{
					button.Click += eventHandler;
					button.DoubleClick += eventHandler2;
				}
			}
		}

		// Token: 0x170004CA RID: 1226
		// (get) Token: 0x06000B2A RID: 2858 RVA: 0x00007BD7 File Offset: 0x00005FD7
		// (set) Token: 0x06000B2B RID: 2859 RVA: 0x000F9350 File Offset: 0x000F7750
		private Button _btnCorteZ;
		internal virtual Button btnCorteZ
		{
			[CompilerGenerated]
			get
			{
				return this._btnCorteZ;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.btnCorteZ_Click);
				Button button = this._btnCorteZ;
				if (button != null)
				{
					button.Click -= eventHandler;
				}
				this._btnCorteZ = value;
				button = this._btnCorteZ;
				if (button != null)
				{
					button.Click += eventHandler;
				}
			}
		}

		// Token: 0x170004CB RID: 1227
		// (get) Token: 0x06000B2C RID: 2860 RVA: 0x00007BE1 File Offset: 0x00005FE1
		// (set) Token: 0x06000B2D RID: 2861 RVA: 0x00007BEB File Offset: 0x00005FEB
		private Label _Label23;
		internal virtual Label Label23
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170004CC RID: 1228
		// (get) Token: 0x06000B2E RID: 2862 RVA: 0x00007BF4 File Offset: 0x00005FF4
		// (set) Token: 0x06000B2F RID: 2863 RVA: 0x00007BFE File Offset: 0x00005FFE
		private Label _Label40;
		internal virtual Label Label40
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170004CD RID: 1229
		// (get) Token: 0x06000B30 RID: 2864 RVA: 0x00007C07 File Offset: 0x00006007
		// (set) Token: 0x06000B31 RID: 2865 RVA: 0x00007C11 File Offset: 0x00006011
		private Label _lblfacturapubnew;
		internal virtual Label lblfacturapubnew
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170004CE RID: 1230
		// (get) Token: 0x06000B32 RID: 2866 RVA: 0x00007C1A File Offset: 0x0000601A
		// (set) Token: 0x06000B33 RID: 2867 RVA: 0x00007C24 File Offset: 0x00006024
		private Label _lblventasinfacturarnew;
		internal virtual Label lblventasinfacturarnew
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170004CF RID: 1231
		// (get) Token: 0x06000B34 RID: 2868 RVA: 0x00007C2D File Offset: 0x0000602D
		// (set) Token: 0x06000B35 RID: 2869 RVA: 0x00007C37 File Offset: 0x00006037
		private Label _lblventafacturanew;
		internal virtual Label lblventafacturanew
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170004D0 RID: 1232
		// (get) Token: 0x06000B36 RID: 2870 RVA: 0x00007C40 File Offset: 0x00006040
		// (set) Token: 0x06000B37 RID: 2871 RVA: 0x00007C4A File Offset: 0x0000604A
		private Label _lblfacturapub;
		internal virtual Label lblfacturapub
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170004D1 RID: 1233
		// (get) Token: 0x06000B38 RID: 2872 RVA: 0x00007C53 File Offset: 0x00006053
		// (set) Token: 0x06000B39 RID: 2873 RVA: 0x00007C5D File Offset: 0x0000605D
		private Label _lblventasinfacturarcorte;
		internal virtual Label lblventasinfacturarcorte
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170004D2 RID: 1234
		// (get) Token: 0x06000B3A RID: 2874 RVA: 0x00007C66 File Offset: 0x00006066
		// (set) Token: 0x06000B3B RID: 2875 RVA: 0x00007C70 File Offset: 0x00006070
		private Label _lblventaFacturada;
		internal virtual Label lblventaFacturada
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170004D3 RID: 1235
		// (get) Token: 0x06000B3C RID: 2876 RVA: 0x00007C79 File Offset: 0x00006079
		// (set) Token: 0x06000B3D RID: 2877 RVA: 0x00007C83 File Offset: 0x00006083
		private Label _Label60;
		internal virtual Label Label60
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170004D4 RID: 1236
		// (get) Token: 0x06000B3E RID: 2878 RVA: 0x00007C8C File Offset: 0x0000608C
		// (set) Token: 0x06000B3F RID: 2879 RVA: 0x00007C96 File Offset: 0x00006096
		private Label _Label61;
		internal virtual Label Label61
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170004D5 RID: 1237
		// (get) Token: 0x06000B40 RID: 2880 RVA: 0x00007C9F File Offset: 0x0000609F
		// (set) Token: 0x06000B41 RID: 2881 RVA: 0x00007CA9 File Offset: 0x000060A9
		private Label _Label62;
		internal virtual Label Label62
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170004D6 RID: 1238
		// (get) Token: 0x06000B42 RID: 2882 RVA: 0x00007CB2 File Offset: 0x000060B2
		// (set) Token: 0x06000B43 RID: 2883 RVA: 0x00007CBC File Offset: 0x000060BC
		private Label _Label59;
		internal virtual Label Label59
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170004D7 RID: 1239
		// (get) Token: 0x06000B44 RID: 2884 RVA: 0x00007CC5 File Offset: 0x000060C5
		// (set) Token: 0x06000B45 RID: 2885 RVA: 0x00007CCF File Offset: 0x000060CF
		private Label _Label58;
		internal virtual Label Label58
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170004D8 RID: 1240
		// (get) Token: 0x06000B46 RID: 2886 RVA: 0x00007CD8 File Offset: 0x000060D8
		// (set) Token: 0x06000B47 RID: 2887 RVA: 0x00007CE2 File Offset: 0x000060E2
		private Label _Label57;
		internal virtual Label Label57
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170004D9 RID: 1241
		// (get) Token: 0x06000B48 RID: 2888 RVA: 0x00007CEB File Offset: 0x000060EB
		// (set) Token: 0x06000B49 RID: 2889 RVA: 0x00007CF5 File Offset: 0x000060F5
		private Label _Label53;
		internal virtual Label Label53
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170004DA RID: 1242
		// (get) Token: 0x06000B4A RID: 2890 RVA: 0x00007CFE File Offset: 0x000060FE
		// (set) Token: 0x06000B4B RID: 2891 RVA: 0x00007D08 File Offset: 0x00006108
		private Label _Label56;
		internal virtual Label Label56
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170004DB RID: 1243
		// (get) Token: 0x06000B4C RID: 2892 RVA: 0x00007D11 File Offset: 0x00006111
		// (set) Token: 0x06000B4D RID: 2893 RVA: 0x00007D1B File Offset: 0x0000611B
		private Label _lblCOdigoUnicoCorte;
		internal virtual Label lblCOdigoUnicoCorte
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170004DC RID: 1244
		// (get) Token: 0x06000B4E RID: 2894 RVA: 0x00007D24 File Offset: 0x00006124
		// (set) Token: 0x06000B4F RID: 2895 RVA: 0x000F9394 File Offset: 0x000F7794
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

		// Token: 0x170004DD RID: 1245
		// (get) Token: 0x06000B50 RID: 2896 RVA: 0x00007D2E File Offset: 0x0000612E
		// (set) Token: 0x06000B51 RID: 2897 RVA: 0x00007D38 File Offset: 0x00006138
		private DataGridView _DataGridView1;
		internal virtual DataGridView DataGridView1
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170004DE RID: 1246
		// (get) Token: 0x06000B52 RID: 2898 RVA: 0x00007D41 File Offset: 0x00006141
		// (set) Token: 0x06000B53 RID: 2899 RVA: 0x00007D4B File Offset: 0x0000614B
		private Panel _Panel6;
		internal virtual Panel Panel6
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170004DF RID: 1247
		// (get) Token: 0x06000B54 RID: 2900 RVA: 0x00007D54 File Offset: 0x00006154
		// (set) Token: 0x06000B55 RID: 2901 RVA: 0x00007D5E File Offset: 0x0000615E
		private Panel _Panel7;
		internal virtual Panel Panel7
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170004E0 RID: 1248
		// (get) Token: 0x06000B56 RID: 2902 RVA: 0x00007D67 File Offset: 0x00006167
		// (set) Token: 0x06000B57 RID: 2903 RVA: 0x00007D71 File Offset: 0x00006171
		private Label _Label63;
		internal virtual Label Label63
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170004E1 RID: 1249
		// (get) Token: 0x06000B58 RID: 2904 RVA: 0x00007D7A File Offset: 0x0000617A
		// (set) Token: 0x06000B59 RID: 2905 RVA: 0x00007D84 File Offset: 0x00006184
		private Label _Label78;
		internal virtual Label Label78
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170004E2 RID: 1250
		// (get) Token: 0x06000B5A RID: 2906 RVA: 0x00007D8D File Offset: 0x0000618D
		// (set) Token: 0x06000B5B RID: 2907 RVA: 0x00007D97 File Offset: 0x00006197
		private Label _Label77;
		internal virtual Label Label77
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170004E3 RID: 1251
		// (get) Token: 0x06000B5C RID: 2908 RVA: 0x00007DA0 File Offset: 0x000061A0
		// (set) Token: 0x06000B5D RID: 2909 RVA: 0x00007DAA File Offset: 0x000061AA
		private Label _lblFondoInicialDiferencia;
		internal virtual Label lblFondoInicialDiferencia
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170004E4 RID: 1252
		// (get) Token: 0x06000B5E RID: 2910 RVA: 0x00007DB3 File Offset: 0x000061B3
		// (set) Token: 0x06000B5F RID: 2911 RVA: 0x00007DBD File Offset: 0x000061BD
		private Label _lblFondoPorcentaje;
		internal virtual Label lblFondoPorcentaje
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170004E5 RID: 1253
		// (get) Token: 0x06000B60 RID: 2912 RVA: 0x00007DC6 File Offset: 0x000061C6
		// (set) Token: 0x06000B61 RID: 2913 RVA: 0x00007DD0 File Offset: 0x000061D0
		private PictureBox _PictureBox2;
		internal virtual PictureBox PictureBox2
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170004E6 RID: 1254
		// (get) Token: 0x06000B62 RID: 2914 RVA: 0x00007DD9 File Offset: 0x000061D9
		// (set) Token: 0x06000B63 RID: 2915 RVA: 0x00007DE3 File Offset: 0x000061E3
		private Label _lblPorcentajeEfectivo;
		internal virtual Label lblPorcentajeEfectivo
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170004E7 RID: 1255
		// (get) Token: 0x06000B64 RID: 2916 RVA: 0x00007DEC File Offset: 0x000061EC
		// (set) Token: 0x06000B65 RID: 2917 RVA: 0x00007DF6 File Offset: 0x000061F6
		private Label _lblDiferenciaEfectivo;
		internal virtual Label lblDiferenciaEfectivo
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170004E8 RID: 1256
		// (get) Token: 0x06000B66 RID: 2918 RVA: 0x00007DFF File Offset: 0x000061FF
		// (set) Token: 0x06000B67 RID: 2919 RVA: 0x00007E09 File Offset: 0x00006209
		private PictureBox _PictureBox4;
		internal virtual PictureBox PictureBox4
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170004E9 RID: 1257
		// (get) Token: 0x06000B68 RID: 2920 RVA: 0x00007E12 File Offset: 0x00006212
		// (set) Token: 0x06000B69 RID: 2921 RVA: 0x00007E1C File Offset: 0x0000621C
		private Label _lblPorcentajeTarjeta;
		internal virtual Label lblPorcentajeTarjeta
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170004EA RID: 1258
		// (get) Token: 0x06000B6A RID: 2922 RVA: 0x00007E25 File Offset: 0x00006225
		// (set) Token: 0x06000B6B RID: 2923 RVA: 0x00007E2F File Offset: 0x0000622F
		private Label _lblDiferenciaTarjeta;
		internal virtual Label lblDiferenciaTarjeta
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170004EB RID: 1259
		// (get) Token: 0x06000B6C RID: 2924 RVA: 0x00007E38 File Offset: 0x00006238
		// (set) Token: 0x06000B6D RID: 2925 RVA: 0x00007E42 File Offset: 0x00006242
		private PictureBox _PictureBox7;
		internal virtual PictureBox PictureBox7
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170004EC RID: 1260
		// (get) Token: 0x06000B6E RID: 2926 RVA: 0x00007E4B File Offset: 0x0000624B
		// (set) Token: 0x06000B6F RID: 2927 RVA: 0x00007E55 File Offset: 0x00006255
		private Label _lblPorcentajeVales;
		internal virtual Label lblPorcentajeVales
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170004ED RID: 1261
		// (get) Token: 0x06000B70 RID: 2928 RVA: 0x00007E5E File Offset: 0x0000625E
		// (set) Token: 0x06000B71 RID: 2929 RVA: 0x00007E68 File Offset: 0x00006268
		private Label _lblDiferenciaVales;
		internal virtual Label lblDiferenciaVales
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170004EE RID: 1262
		// (get) Token: 0x06000B72 RID: 2930 RVA: 0x00007E71 File Offset: 0x00006271
		// (set) Token: 0x06000B73 RID: 2931 RVA: 0x00007E7B File Offset: 0x0000627B
		private PictureBox _PictureBox8;
		internal virtual PictureBox PictureBox8
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170004EF RID: 1263
		// (get) Token: 0x06000B74 RID: 2932 RVA: 0x00007E84 File Offset: 0x00006284
		// (set) Token: 0x06000B75 RID: 2933 RVA: 0x00007E8E File Offset: 0x0000628E
		private Label _lblPorcentajeOtros;
		internal virtual Label lblPorcentajeOtros
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170004F0 RID: 1264
		// (get) Token: 0x06000B76 RID: 2934 RVA: 0x00007E97 File Offset: 0x00006297
		// (set) Token: 0x06000B77 RID: 2935 RVA: 0x00007EA1 File Offset: 0x000062A1
		private Label _lblDiferenciaOtros;
		internal virtual Label lblDiferenciaOtros
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170004F1 RID: 1265
		// (get) Token: 0x06000B78 RID: 2936 RVA: 0x00007EAA File Offset: 0x000062AA
		// (set) Token: 0x06000B79 RID: 2937 RVA: 0x00007EB4 File Offset: 0x000062B4
		private PictureBox _PictureBox9;
		internal virtual PictureBox PictureBox9
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170004F2 RID: 1266
		// (get) Token: 0x06000B7A RID: 2938 RVA: 0x00007EBD File Offset: 0x000062BD
		// (set) Token: 0x06000B7B RID: 2939 RVA: 0x00007EC7 File Offset: 0x000062C7
		private Label _lblPorcentajeDepositos;
		internal virtual Label lblPorcentajeDepositos
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170004F3 RID: 1267
		// (get) Token: 0x06000B7C RID: 2940 RVA: 0x00007ED0 File Offset: 0x000062D0
		// (set) Token: 0x06000B7D RID: 2941 RVA: 0x00007EDA File Offset: 0x000062DA
		private Label _lblDiferenciaDepositos;
		internal virtual Label lblDiferenciaDepositos
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170004F4 RID: 1268
		// (get) Token: 0x06000B7E RID: 2942 RVA: 0x00007EE3 File Offset: 0x000062E3
		// (set) Token: 0x06000B7F RID: 2943 RVA: 0x00007EED File Offset: 0x000062ED
		private PictureBox _PictureBox10;
		internal virtual PictureBox PictureBox10
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170004F5 RID: 1269
		// (get) Token: 0x06000B80 RID: 2944 RVA: 0x00007EF6 File Offset: 0x000062F6
		// (set) Token: 0x06000B81 RID: 2945 RVA: 0x00007F00 File Offset: 0x00006300
		private Label _lblPorcentajeRetiros;
		internal virtual Label lblPorcentajeRetiros
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170004F6 RID: 1270
		// (get) Token: 0x06000B82 RID: 2946 RVA: 0x00007F09 File Offset: 0x00006309
		// (set) Token: 0x06000B83 RID: 2947 RVA: 0x00007F13 File Offset: 0x00006313
		private Label _lblDiferenciaRetiros;
		internal virtual Label lblDiferenciaRetiros
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170004F7 RID: 1271
		// (get) Token: 0x06000B84 RID: 2948 RVA: 0x00007F1C File Offset: 0x0000631C
		// (set) Token: 0x06000B85 RID: 2949 RVA: 0x00007F26 File Offset: 0x00006326
		private PictureBox _PictureBox11;
		internal virtual PictureBox PictureBox11
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170004F8 RID: 1272
		// (get) Token: 0x06000B86 RID: 2950 RVA: 0x00007F2F File Offset: 0x0000632F
		// (set) Token: 0x06000B87 RID: 2951 RVA: 0x00007F39 File Offset: 0x00006339
		private Label _lblPorcentajePropinas;
		internal virtual Label lblPorcentajePropinas
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170004F9 RID: 1273
		// (get) Token: 0x06000B88 RID: 2952 RVA: 0x00007F42 File Offset: 0x00006342
		// (set) Token: 0x06000B89 RID: 2953 RVA: 0x00007F4C File Offset: 0x0000634C
		private Label _lblDiferenciaPropinas;
		internal virtual Label lblDiferenciaPropinas
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170004FA RID: 1274
		// (get) Token: 0x06000B8A RID: 2954 RVA: 0x00007F55 File Offset: 0x00006355
		// (set) Token: 0x06000B8B RID: 2955 RVA: 0x00007F5F File Offset: 0x0000635F
		private PictureBox _PictureBox12;
		internal virtual PictureBox PictureBox12
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170004FB RID: 1275
		// (get) Token: 0x06000B8C RID: 2956 RVA: 0x00007F68 File Offset: 0x00006368
		// (set) Token: 0x06000B8D RID: 2957 RVA: 0x00007F72 File Offset: 0x00006372
		private Label _lblPorcentajeSaldoFInal;
		internal virtual Label lblPorcentajeSaldoFInal
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170004FC RID: 1276
		// (get) Token: 0x06000B8E RID: 2958 RVA: 0x00007F7B File Offset: 0x0000637B
		// (set) Token: 0x06000B8F RID: 2959 RVA: 0x00007F85 File Offset: 0x00006385
		private Label _lblDiferenciaSaldoFInal;
		internal virtual Label lblDiferenciaSaldoFInal
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170004FD RID: 1277
		// (get) Token: 0x06000B90 RID: 2960 RVA: 0x00007F8E File Offset: 0x0000638E
		// (set) Token: 0x06000B91 RID: 2961 RVA: 0x00007F98 File Offset: 0x00006398
		private PictureBox _PictureBox13;
		internal virtual PictureBox PictureBox13
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170004FE RID: 1278
		// (get) Token: 0x06000B92 RID: 2962 RVA: 0x00007FA1 File Offset: 0x000063A1
		// (set) Token: 0x06000B93 RID: 2963 RVA: 0x00007FAB File Offset: 0x000063AB
		private Label _lblPorcentajeEFEDeposito;
		internal virtual Label lblPorcentajeEFEDeposito
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170004FF RID: 1279
		// (get) Token: 0x06000B94 RID: 2964 RVA: 0x00007FB4 File Offset: 0x000063B4
		// (set) Token: 0x06000B95 RID: 2965 RVA: 0x00007FBE File Offset: 0x000063BE
		private Label _lblDiferenciaEFEDeposito;
		internal virtual Label lblDiferenciaEFEDeposito
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000500 RID: 1280
		// (get) Token: 0x06000B96 RID: 2966 RVA: 0x00007FC7 File Offset: 0x000063C7
		// (set) Token: 0x06000B97 RID: 2967 RVA: 0x00007FD1 File Offset: 0x000063D1
		private PictureBox _PictureBox14;
		internal virtual PictureBox PictureBox14
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000501 RID: 1281
		// (get) Token: 0x06000B98 RID: 2968 RVA: 0x00007FDA File Offset: 0x000063DA
		// (set) Token: 0x06000B99 RID: 2969 RVA: 0x00007FE4 File Offset: 0x000063E4
		private Label _lblPorcentajeVentaFacturada;
		internal virtual Label lblPorcentajeVentaFacturada
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000502 RID: 1282
		// (get) Token: 0x06000B9A RID: 2970 RVA: 0x00007FED File Offset: 0x000063ED
		// (set) Token: 0x06000B9B RID: 2971 RVA: 0x00007FF7 File Offset: 0x000063F7
		private Label _lblDiferenciaVentaFacturada;
		internal virtual Label lblDiferenciaVentaFacturada
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000503 RID: 1283
		// (get) Token: 0x06000B9C RID: 2972 RVA: 0x00008000 File Offset: 0x00006400
		// (set) Token: 0x06000B9D RID: 2973 RVA: 0x0000800A File Offset: 0x0000640A
		private PictureBox _PictureBox15;
		internal virtual PictureBox PictureBox15
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000504 RID: 1284
		// (get) Token: 0x06000B9E RID: 2974 RVA: 0x00008013 File Offset: 0x00006413
		// (set) Token: 0x06000B9F RID: 2975 RVA: 0x0000801D File Offset: 0x0000641D
		private Label _lblPorcentajeSinFacturada;
		internal virtual Label lblPorcentajeSinFacturada
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000505 RID: 1285
		// (get) Token: 0x06000BA0 RID: 2976 RVA: 0x00008026 File Offset: 0x00006426
		// (set) Token: 0x06000BA1 RID: 2977 RVA: 0x00008030 File Offset: 0x00006430
		private Label _lblDiferenciaSinFacturada;
		internal virtual Label lblDiferenciaSinFacturada
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000506 RID: 1286
		// (get) Token: 0x06000BA2 RID: 2978 RVA: 0x00008039 File Offset: 0x00006439
		// (set) Token: 0x06000BA3 RID: 2979 RVA: 0x00008043 File Offset: 0x00006443
		private PictureBox _PictureBox16;
		internal virtual PictureBox PictureBox16
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000507 RID: 1287
		// (get) Token: 0x06000BA4 RID: 2980 RVA: 0x0000804C File Offset: 0x0000644C
		// (set) Token: 0x06000BA5 RID: 2981 RVA: 0x00008056 File Offset: 0x00006456
		private Label _lblPorcentajePublico;
		internal virtual Label lblPorcentajePublico
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000508 RID: 1288
		// (get) Token: 0x06000BA6 RID: 2982 RVA: 0x0000805F File Offset: 0x0000645F
		// (set) Token: 0x06000BA7 RID: 2983 RVA: 0x00008069 File Offset: 0x00006469
		private Label _lblDiferenciaPublico;
		internal virtual Label lblDiferenciaPublico
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000509 RID: 1289
		// (get) Token: 0x06000BA8 RID: 2984 RVA: 0x00008072 File Offset: 0x00006472
		// (set) Token: 0x06000BA9 RID: 2985 RVA: 0x0000807C File Offset: 0x0000647C
		private PictureBox _PictureBox17;
		internal virtual PictureBox PictureBox17
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700050A RID: 1290
		// (get) Token: 0x06000BAA RID: 2986 RVA: 0x00008085 File Offset: 0x00006485
		// (set) Token: 0x06000BAB RID: 2987 RVA: 0x0000808F File Offset: 0x0000648F
		private Panel _Panel9;
		internal virtual Panel Panel9
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700050B RID: 1291
		// (get) Token: 0x06000BAC RID: 2988 RVA: 0x00008098 File Offset: 0x00006498
		// (set) Token: 0x06000BAD RID: 2989 RVA: 0x000080A2 File Offset: 0x000064A2
		private Panel _Panel8;
		internal virtual Panel Panel8
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700050C RID: 1292
		// (get) Token: 0x06000BAE RID: 2990 RVA: 0x000080AB File Offset: 0x000064AB
		// (set) Token: 0x06000BAF RID: 2991 RVA: 0x000080B5 File Offset: 0x000064B5
		private Panel _Panel10;
		internal virtual Panel Panel10
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700050D RID: 1293
		// (get) Token: 0x06000BB0 RID: 2992 RVA: 0x000080BE File Offset: 0x000064BE
		// (set) Token: 0x06000BB1 RID: 2993 RVA: 0x000080C8 File Offset: 0x000064C8
		private Label _lblTipoArchivo;
		internal virtual Label lblTipoArchivo
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700050E RID: 1294
		// (get) Token: 0x06000BB2 RID: 2994 RVA: 0x000080D1 File Offset: 0x000064D1
		// (set) Token: 0x06000BB3 RID: 2995 RVA: 0x000080DB File Offset: 0x000064DB
		private Label _Label64;
		internal virtual Label Label64
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x06000BB4 RID: 2996 RVA: 0x000020A9 File Offset: 0x000004A9
		private void dateFecha_ValueChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x06000BB5 RID: 2997 RVA: 0x000F93D8 File Offset: 0x000F77D8
		private void iniciaGridFolio()
		{
			DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn = new DataGridViewCheckBoxColumn();
			this.dgvNotas.Rows.Clear();
			this.dgvNotas.ColumnCount = 18;
			this.dgvNotas.Columns[0].Name = "id_nota";
			this.dgvNotas.Columns[0].Visible = false;
			this.dgvNotas.Columns[1].Name = "Serie";
			this.dgvNotas.Columns[1].Width = 50;
			this.dgvNotas.Columns[2].Name = "Folio Cuenta";
			this.dgvNotas.Columns[2].Width = 70;
			this.dgvNotas.Columns[3].Name = "Folio Nota Consumo";
			this.dgvNotas.Columns[3].Width = 70;
			this.dgvNotas.Columns[4].Name = "Mesa";
			this.dgvNotas.Columns[4].Width = 70;
			this.dgvNotas.Columns[5].Name = "Fecha";
			this.dgvNotas.Columns[5].Width = 170;
			this.dgvNotas.Columns[6].Name = "Cancel.";
			this.dgvNotas.Columns[6].Width = 50;
			this.dgvNotas.Columns[7].Name = "Facturado";
			this.dgvNotas.Columns[7].Width = 70;
			this.dgvNotas.Columns[8].Name = "Descto %";
			this.dgvNotas.Columns[8].Width = 60;
			this.dgvNotas.Columns[9].Name = "Total Original";
			this.dgvNotas.Columns[9].Width = 80;
			this.dgvNotas.Columns[10].Name = "Prod. Eliminados";
			this.dgvNotas.Columns[10].Width = 80;
			this.dgvNotas.Columns[10].Visible = false;
			this.dgvNotas.Columns[11].Name = "Total con Descuento";
			this.dgvNotas.Columns[11].Width = 80;
			this.dgvNotas.Columns[11].Visible = false;
			this.dgvNotas.Columns[12].Name = "Efectivo";
			this.dgvNotas.Columns[12].Width = 80;
			this.dgvNotas.Columns[13].Name = "Tarjeta";
			this.dgvNotas.Columns[13].Width = 80;
			this.dgvNotas.Columns[14].Name = "Vales";
			this.dgvNotas.Columns[14].Width = 80;
			this.dgvNotas.Columns[15].Name = "Otros";
			this.dgvNotas.Columns[15].Width = 80;
			this.dgvNotas.Columns[16].Name = "Folio Propina";
			this.dgvNotas.Columns[16].Width = 80;
			this.dgvNotas.Columns[16].Visible = false;
			this.dgvNotas.Columns[17].Name = "Propina";
			this.dgvNotas.Columns[17].Width = 80;
			this.dgvNotas.Columns[17].Visible = true;
			dataGridViewCheckBoxColumn.Width = 60;
			dataGridViewCheckBoxColumn.Name = "Eliminar";
			this.dgvNotas.Columns.Add(dataGridViewCheckBoxColumn);
		}

		// Token: 0x06000BB6 RID: 2998 RVA: 0x000F9864 File Offset: 0x000F7C64
		public void ObtenerFolioSerie()
		{
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			try
			{
				string text = "SELECT f from H";
				SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
				bool hasRows = sqlDataReader.HasRows;
				if (hasRows)
				{
					while (sqlDataReader.Read())
					{
						string text2 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
						this.lblFolioIni.Text = text2.ToString();
					}
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000BB7 RID: 2999 RVA: 0x000F98F8 File Offset: 0x000F7CF8
		public void ActulizarORden()
		{
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			string text = "Select ac from H";
			SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
			bool flag = sqlDataReader.Read();
			if (flag)
			{
				string text2 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
				bool flag2 = Operators.CompareString(text2, "0", false) == 0;
				if (flag2)
				{
					this.lblOrdenDeCuentas.Text = "Orden de Cuentas Continuo";
				}
				bool flag3 = Operators.CompareString(text2, "1", false) == 0;
				if (flag3)
				{
					this.lblOrdenDeCuentas.Text = "Orden de Cuentas Aleatorio";
				}
			}
		}

		// Token: 0x06000BB8 RID: 3000 RVA: 0x000F9994 File Offset: 0x000F7D94
		private void frmEMPF_Load(object sender, EventArgs e)
		{
			this.chkNotaExclusiva.AutoSize = true;
			this.chkNotaExclusiva.MaximumSize = new System.Drawing.Size(110, 0);
			this.chkNotaExclusiva.Location = new System.Drawing.Point(247, 52);
			this.chkNotaExclusiva.Name = "chkNotaExclusiva";
			this.chkNotaExclusiva.Text = "Solo Nota Consumo" + Environment.NewLine + "(exclusivo)";
			this.chkNotaExclusiva.UseVisualStyleBackColor = true;
			this.GroupBox3.Controls.Add(this.chkNotaExclusiva);
			this.chkNotaExclusiva.BringToFront();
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
			this.DoubleBufferedASD(this.dgvNotas, true);
			this.Panelvercortes.Visible = false;
			this.btnCorteZ.Enabled = false;
			this.habilitaControles(false);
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
			this.dgvNotas.Enabled = false;
			this.txtVales.Visible = false;
			this.txtVentasOtros.Visible = false;
			this.txtVentaTarjeta.Visible = false;
			this.lblventaenotros.Visible = false;
			this.lblVentaentarjeta.Visible = false;
			this.lblventaenVales.Visible = false;
			this.txtdifotros.Visible = false;
			this.txtDifTarjeta.Visible = false;
			this.txtdifvales.Visible = false;
			this.lbldifotros.Visible = false;
			this.lbldifTarjeta.Visible = false;
			this.lbldifvales.Visible = false;
			this.ActulizarORden();
			this.table.Columns.Add("id_nota");
			this.table.Columns.Add("Serie");
			this.table.Columns.Add("FolioCuenta", typeof(int));
			this.table.Columns.Add("Folio Nota Consumo");
			this.table.Columns.Add("Mesa");
			this.table.Columns.Add("Fecha");
			this.table.Columns.Add("Cancel.");
			this.table.Columns.Add("Facturado");
			this.table.Columns.Add("Descto %");
			this.table.Columns.Add("Total Original");
			this.table.Columns.Add("Prod. Eliminados");
			this.table.Columns.Add("Total con Descuento");
			this.table.Columns.Add("Efectivo");
			this.table.Columns.Add("Tarjeta");
			this.table.Columns.Add("Vales");
			this.table.Columns.Add("Otros");
			this.table.Columns.Add("Folio Propina");
			this.table.Columns.Add("Propina");
			this.table.Columns.Add("Eliminar");
			this.Button2.Enabled = false;
		}

		// Token: 0x06000BB9 RID: 3001 RVA: 0x000F9D70 File Offset: 0x000F8170
		private void llenaCombos()
		{
			SqlQuery sqlQuery = new SqlQuery();
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			this.cmbxEmpresa.Items.Clear();
			this.cmbxSerie.Items.Clear();
			this.cmbxTipo.Items.Clear();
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
			this.cmbxTipo.Items.Add("Eliminar Folios");
			sqlDataReader.Close();
			this.cmbxTipo.SelectedIndex = 0;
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

		// Token: 0x06000BBA RID: 3002 RVA: 0x000020A9 File Offset: 0x000004A9
		private void cmbxTipo_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x06000BBB RID: 3003 RVA: 0x000020A9 File Offset: 0x000004A9
		private void cmbxSerie_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x06000BBC RID: 3004 RVA: 0x000F9EEC File Offset: 0x000F82EC
		private void btnVistaPrevia_Click(object sender, EventArgs e)
		{
			bool flag = Operators.ConditionalCompareObjectEqual(this.validar(), false, false);
			if (!flag)
			{
				SqlQuery sqlQuery = new SqlQuery();
				SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
				string text = Conversions.ToDate(this.dateFechaIni.Text + " " + this.dateHoraIni.Text).ToString(Tools.strFormatoFechaLargo);
				string text2 = Conversions.ToDate(this.dateFechaFin.Text + " " + this.dateHoraFin.Text).ToString(Tools.strFormatoFechaLargo);
				bool flag2 = Operators.CompareString(this.lblTipoArchivo.Text, "ARCHIVO REAL", false) == 0;
				if (flag2)
				{
					string text3 = string.Concat(new string[] { "select * from I where b >= '", text, "' and c <='", text2, "'" });
					SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text3);
					bool flag3 = !sqlDataReader.HasRows;
					if (flag3)
					{
						this.habilitaControles(false);
						this.refrescaDatos();
						this.habilitaControles(true);
						this.dgvNotas.Enabled = true;
						this.progBar.Value = 0;
						this.Button1.PerformClick();
						this.SacandoDiferencias();
						bool flag4 = (Conversions.ToDouble(this.txtMinimo.Text) == 0.0) & (Conversions.ToDouble(this.txtDescto.Text) == 0.0);
						if (flag4)
						{
							this.dgvNotas.Columns[18].Visible = false;
						}
						else
						{
							bool flag5 = (Conversions.ToDouble(this.txtMinimo.Text) != 0.0) & (Conversions.ToDouble(this.txtDescto.Text) == 0.0);
							if (flag5)
							{
								this.dgvNotas.Columns[18].Visible = true;
							}
							else
							{
								bool flag6 = (Conversions.ToDouble(this.txtMinimo.Text) == 0.0) & (Conversions.ToDouble(this.txtDescto.Text) != 0.0);
								if (flag6)
								{
									this.dgvNotas.Columns[18].Visible = true;
								}
							}
						}
						bool flag7 = (this.dgvNotas.Rows.Count > 1) & (Operators.CompareString(this.txtCuentasModificar.Text, "0", false) != 0);
						if (flag7)
						{
							this.btnAplicar.Enabled = true;
						}
						else
						{
							this.btnAplicar.Enabled = false;
						}
						bool flag8 = Operators.CompareString(this.lblOrdenDeCuentas.Text, "Orden de Cuentas Aleatorio", false) == 0;
						if (flag8)
						{
							this.Button2.PerformClick();
						}
						bool flag9 = Operators.CompareString(this.lblOrdenDeCuentas.Text, "Orden de Cuentas Continuo", false) == 0;
						if (flag9)
						{
							this.Button2.PerformClick();
						}
					}
					else
					{
						bool hasRows = sqlDataReader.HasRows;
						if (hasRows)
						{
							object obj = "El rango de fechas ya ha sido modificado anteriormente, Deseas continuar?        \r\n*Nota se sobrescribiran los datos fiscales de esas fechas,con los nuevos datos.\r\n                  ";
							object obj2 = 276;
							object obj3 = "ATENCIÓN!!!";
							object obj4 = Interaction.MsgBox(RuntimeHelpers.GetObjectValue(obj), (MsgBoxStyle)Conversions.ToInteger(obj2), RuntimeHelpers.GetObjectValue(obj3));
							bool flag10 = Operators.ConditionalCompareObjectEqual(obj4, MsgBoxResult.Yes, false);
							if (flag10)
							{
								this.habilitaControles(false);
								this.refrescaDatos();
								this.habilitaControles(true);
								this.dgvNotas.Enabled = true;
								this.progBar.Value = 0;
								this.Button1.PerformClick();
								this.SacandoDiferencias();
								bool flag11 = (Conversions.ToDouble(this.txtMinimo.Text) == 0.0) & (Conversions.ToDouble(this.txtDescto.Text) == 0.0);
								if (flag11)
								{
									this.dgvNotas.Columns[18].Visible = false;
								}
								else
								{
									bool flag12 = (Conversions.ToDouble(this.txtMinimo.Text) != 0.0) & (Conversions.ToDouble(this.txtDescto.Text) == 0.0);
									if (flag12)
									{
										this.dgvNotas.Columns[18].Visible = true;
									}
									else
									{
										bool flag13 = (Conversions.ToDouble(this.txtMinimo.Text) == 0.0) & (Conversions.ToDouble(this.txtDescto.Text) != 0.0);
										if (flag13)
										{
											this.dgvNotas.Columns[18].Visible = true;
										}
									}
								}
								bool flag14 = (this.dgvNotas.Rows.Count > 1) & (Operators.CompareString(this.txtCuentasModificar.Text, "0", false) != 0);
								if (flag14)
								{
									this.btnAplicar.Enabled = true;
								}
								else
								{
									this.btnAplicar.Enabled = false;
								}
								bool flag15 = Operators.CompareString(this.lblOrdenDeCuentas.Text, "Orden de Cuentas Aleatorio", false) == 0;
								if (flag15)
								{
									this.Button2.PerformClick();
								}
								bool flag16 = Operators.CompareString(this.lblOrdenDeCuentas.Text, "Orden de Cuentas Continuo", false) == 0;
								if (flag16)
								{
									this.Button2.PerformClick();
								}
							}
							else
							{
								bool flag17 = Operators.ConditionalCompareObjectEqual(obj4, MsgBoxResult.No, false);
								if (flag17)
								{
								}
							}
						}
					}
					sqlDataReader.Close();
					this.ObtenerFolioSerie();
				}
				bool flag18 = Operators.CompareString(this.lblTipoArchivo.Text, "ARCHIVO FISCAL", false) == 0;
				if (flag18)
				{
					string text3 = string.Concat(new string[] { "SELECT * FROM Turnosf WHERE apertura >= '", text, "' and cierre <='", text2, "' and procesadoweb='1' " });
					SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery.execReader(text3);
					bool flag19 = !sqlDataReader.HasRows;
					if (flag19)
					{
						this.RecargarVentasFiscales();
						this.habilitaControles(false);
						this.refrescaDatos();
						this.habilitaControles(true);
						this.dgvNotas.Enabled = true;
						this.progBar.Value = 0;
						this.Button1.PerformClick();
						this.SacandoDiferencias();
						bool flag20 = (Conversions.ToDouble(this.txtMinimo.Text) == 0.0) & (Conversions.ToDouble(this.txtDescto.Text) == 0.0);
						if (flag20)
						{
							this.dgvNotas.Columns[18].Visible = false;
						}
						else
						{
							bool flag21 = (Conversions.ToDouble(this.txtMinimo.Text) != 0.0) & (Conversions.ToDouble(this.txtDescto.Text) == 0.0);
							if (flag21)
							{
								this.dgvNotas.Columns[18].Visible = true;
							}
							else
							{
								bool flag22 = (Conversions.ToDouble(this.txtMinimo.Text) == 0.0) & (Conversions.ToDouble(this.txtDescto.Text) != 0.0);
								if (flag22)
								{
									this.dgvNotas.Columns[18].Visible = true;
								}
							}
						}
						bool flag23 = (this.dgvNotas.Rows.Count > 1) & (Operators.CompareString(this.txtCuentasModificar.Text, "0", false) != 0);
						if (flag23)
						{
							this.btnAplicar.Enabled = true;
						}
						else
						{
							this.btnAplicar.Enabled = false;
						}
						bool flag24 = Operators.CompareString(this.lblOrdenDeCuentas.Text, "Orden de Cuentas Aleatorio", false) == 0;
						if (flag24)
						{
							this.Button2.PerformClick();
						}
						bool flag25 = Operators.CompareString(this.lblOrdenDeCuentas.Text, "Orden de Cuentas Continuo", false) == 0;
						if (flag25)
						{
							this.Button2.PerformClick();
						}
					}
					else
					{
						bool hasRows2 = sqlDataReader.HasRows;
						if (hasRows2)
						{
							Tools.ToolsStrFechaIni = text;
							Tools.ToolsStrFechaFin = text2;
							MyProject.Forms.frmAlertaVentasFiscales.ShowDialog();
							bool flag26 = Tools.AceptaCierraVentasFiscales == 1;
							if (flag26)
							{
								this.habilitaControles(false);
								this.refrescaDatos();
								this.habilitaControles(true);
								this.dgvNotas.Enabled = true;
								this.progBar.Value = 0;
								this.Button1.PerformClick();
								this.SacandoDiferencias();
								bool flag27 = (Conversions.ToDouble(this.txtMinimo.Text) == 0.0) & (Conversions.ToDouble(this.txtDescto.Text) == 0.0);
								if (flag27)
								{
									this.dgvNotas.Columns[18].Visible = false;
								}
								else
								{
									bool flag28 = (Conversions.ToDouble(this.txtMinimo.Text) != 0.0) & (Conversions.ToDouble(this.txtDescto.Text) == 0.0);
									if (flag28)
									{
										this.dgvNotas.Columns[18].Visible = true;
									}
									else
									{
										bool flag29 = (Conversions.ToDouble(this.txtMinimo.Text) == 0.0) & (Conversions.ToDouble(this.txtDescto.Text) != 0.0);
										if (flag29)
										{
											this.dgvNotas.Columns[18].Visible = true;
										}
									}
								}
								bool flag30 = (this.dgvNotas.Rows.Count > 1) & (Operators.CompareString(this.txtCuentasModificar.Text, "0", false) != 0);
								if (flag30)
								{
									this.btnAplicar.Enabled = true;
								}
								else
								{
									this.btnAplicar.Enabled = false;
								}
								bool flag31 = Operators.CompareString(this.lblOrdenDeCuentas.Text, "Orden de Cuentas Aleatorio", false) == 0;
								if (flag31)
								{
									this.Button2.PerformClick();
								}
								bool flag32 = Operators.CompareString(this.lblOrdenDeCuentas.Text, "Orden de Cuentas Continuo", false) == 0;
								if (flag32)
								{
									this.Button2.PerformClick();
								}
								Tools.AceptaCierraVentasFiscales = 0;
								this.ObtenerFolioSerie();
							}
							else
							{
								sqlDataReader.Close();
								bool flag33 = Tools.AceptaCierraVentasFiscales == 0;
								if (flag33)
								{
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x06000BBD RID: 3005 RVA: 0x00010F50 File Offset: 0x0000F350
		public void DoubleBufferedASD(DataGridView dgv, bool setting)
		{
			Type type = dgv.GetType();
			PropertyInfo property = type.GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic);
			property.SetValue(dgv, setting, null);
		}

		// Token: 0x06000BBE RID: 3006 RVA: 0x000FA984 File Offset: 0x000F8D84
		private void iniciaGriSeriesFolios()
		{
			DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn = new DataGridViewCheckBoxColumn();
			this.DataGridFoliosRenumerar.Rows.Clear();
			this.DataGridFoliosRenumerar.ColumnCount = 2;
			this.DataGridFoliosRenumerar.Columns[0].Name = "Serie";
			this.DataGridFoliosRenumerar.Columns[0].Visible = true;
			this.DataGridFoliosRenumerar.Columns[0].Width = 100;
			this.DataGridFoliosRenumerar.Columns[1].Name = "Folio";
			this.DataGridFoliosRenumerar.Columns[1].Width = 100;
		}

		// Token: 0x06000BBF RID: 3007 RVA: 0x000FAA38 File Offset: 0x000F8E38
		public void refrescaDatos()
		{
			frmWaitMsg frmWaitMsg = new frmWaitMsg();
			SqlQuery sqlQuery = new SqlQuery();
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			this.iFolioInicial = 0 == 0;
			this.iNumChequeInicial = 0 == 0;
			DateTime dateTime = Convert.ToDateTime(this.dateFechaIni.Text);
			DateTime dateTime2 = Convert.ToDateTime(this.dateFechaFin.Text);
			string text = Conversions.ToDate(this.dateFechaIni.Text + " " + this.dateHoraIni.Text).ToString(Tools.strFormatoFechaLargo);
			string text2 = Conversions.ToDate(this.dateFechaFin.Text + " " + this.dateHoraFin.Text).ToString(Tools.strFormatoFechaLargo);
			this.lblFechaInicio.Text = text.ToString();
			this.lblFechaFin.Text = text2.ToString();
			DateTime now = DateAndTime.Now;
			this.lblfechahoy.Text = now.ToString("yyyy-dd-MM hh:mm:ss");
			int num = 0;
			int num2 = 0;
			bool flag = true;
			bool flag2 = Operators.CompareString(this.lblTipoArchivo.Text, "ARCHIVO REAL", false) == 0;
			bool flag10 = default(bool);
			double num10 = default(double);
			double num11 = default(double);
			double num12 = default(double);
			double num13 = default(double);
			double num15 = default(double);
			double num16 = default(double);
			double num17 = default(double);
			double num18 = default(double);
			double num19 = default(double);
			double num20 = default(double);
			double num22 = default(double);
			double num27 = default(double);
			double num28 = default(double);
			if (flag2)
			{
				string text3 = this.cmbxSerie.Text;
				string text4 = "SELECT ac FROM H";
				SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text4);
				bool flag3 = sqlDataReader.Read();
				if (flag3)
				{
					string text5 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
					bool flag4 = Operators.CompareString(text5, "0", false) == 0;
					if (flag4)
					{
						bool flag5 = Operators.CompareString(text3, "Todas", false) == 0;
						if (flag5)
						{
							text4 = string.Concat(new string[]
							{
								"SELECT folio,numcheque,fecha,cancelado,facturado, \r\n                    folionotadeconsumo,impresiones,descuento,total,efectivo,\r\n                    tarjeta,vales,otros,notadeconsumo,propinafoliomovtocaja,propina,seriefolio,mesa from cheques \r\n                    where idturno in (\r\n                    SELECT idturno FROM turnos \r\n                    WHERE turnos.apertura BETWEEN '",
								text,
								"' AND '",
								text2,
								"' AND \r\n                    cierre is not null and idempresa='",
								Tools.id_Empresa,
								"')\r\n                    and idempresa='",
								Tools.id_Empresa,
								"' order by seriefolio,numcheque asc"
							});
							sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
							this.iniciaGridFolio();
							bool hasRows = sqlDataReader.HasRows;
							if (hasRows)
							{
								checked
								{
									while (sqlDataReader.Read())
									{
										bool flag6 = Operators.ConditionalCompareObjectLessEqual(this.iFolioInicial, 0, false);
										if (flag6)
										{
											this.iFolioInicial = RuntimeHelpers.GetObjectValue(sqlDataReader[0]);
											this.iNumChequeInicial = RuntimeHelpers.GetObjectValue(sqlDataReader[1]);
										}
										string text6 = Conversions.ToString(sqlDataReader[0]);
										int num3 = Conversions.ToInteger(sqlDataReader[1]);
										string text7 = Conversions.ToString(sqlDataReader[2]);
										bool flag7 = Operators.ConditionalCompareObjectEqual(sqlDataReader[3], true, false);
										string text8;
										if (flag7)
										{
											text8 = "Si";
										}
										else
										{
											text8 = "No";
										}
										bool flag8 = Operators.ConditionalCompareObjectEqual(sqlDataReader[4], true, false);
										string text9;
										if (flag8)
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
										double num4 = Conversions.ToDouble(sqlDataReader[8]);
										double num5 = Conversions.ToDouble(sqlDataReader[9]);
										double num6 = Conversions.ToDouble(sqlDataReader[10]);
										double num7 = Conversions.ToDouble(sqlDataReader[11]);
										double num8 = Conversions.ToDouble(sqlDataReader[12]);
										string text13 = Conversions.ToString(sqlDataReader[13]);
										string text14 = Conversions.ToString(sqlDataReader[14]);
										double num9 = Conversions.ToDouble(sqlDataReader[15]);
										string text15 = Conversions.ToString(sqlDataReader[16]);
										string text16 = Conversions.ToString(sqlDataReader[17]);
										bool flag9 = this.chkTarjCred.Checked & (num6 > 0.0);
										if (flag9)
										{
											flag10 = true;
										}
										bool flag11 = this.chkVales.Checked & (num7 > 0.0);
										if (flag11)
										{
											flag10 = true;
										}
										bool flag12 = this.chkFacturada.Checked & (Operators.CompareString(text9, "Si", false) == 0);
										if (flag12)
										{
											flag10 = true;
										}
										bool flag13 = this.chkOtros.Checked & (num8 > 0.0);
										if (flag13)
										{
											flag10 = true;
										}
										bool flag14 = this.chkEfectivo.Checked & (num5 > 0.0);
										if (flag14)
										{
											flag10 = true;
										}
										bool flag15 = this.chkCtasCortesia.Checked & (Operators.CompareString(text12, "100", false) == 0);
										if (flag15)
										{
											flag10 = true;
										}
										bool flag16 = this.chkNotaConsumo.Checked & (Operators.CompareString(text10, "0", false) != 0);
										if (flag16)
										{
											flag10 = true;
										}
										bool flag17 = !this.chkTarjCred.Checked & (num6 > 0.0);
										if (flag17)
										{
											flag10 = false;
										}
										bool flag18 = !this.chkVales.Checked & (num7 > 0.0);
										if (flag18)
										{
											flag10 = false;
										}
										bool flag19 = !this.chkFacturada.Checked & (Operators.CompareString(text9, "Si", false) == 0);
										if (flag19)
										{
											flag10 = false;
										}
										bool flag20 = !this.chkOtros.Checked & (num8 > 0.0);
										if (flag20)
										{
											flag10 = false;
										}
										bool flag21 = !this.chkEfectivo.Checked & (num5 > 0.0);
										if (flag21)
										{
											flag10 = false;
										}
										bool flag22 = !this.chkCtasCortesia.Checked & (Operators.CompareString(text12, "100", false) == 0);
										if (flag22)
										{
											flag10 = false;
										}
										bool flag23 = !this.chkNotaConsumo.Checked & (Operators.CompareString(text10, "0", false) != 0);
										if (flag23)
										{
											flag10 = false;
										}
										bool flag24 = this.chkReimpresas.Checked & (Conversions.ToDouble(text11) > 1.0);
										if (flag24)
										{
											flag10 = false;
										}
										bool flag25 = (this.CheckBoxCuentasCanceladas.Checked & (Operators.CompareString(text8, "Si", false) == 0)) | (num4 == 0.0);
										if (flag25)
										{
											flag10 = true;
										}
										bool flag26 = (!this.CheckBoxCuentasCanceladas.Checked & (Operators.CompareString(text8, "Si", false) == 0)) | (num4 == 0.0);
										if (flag26)
										{
											flag10 = false;
										}
										bool flag27 = Operators.CompareString(this.txtMinimo.Text, "", false) != 0;
										if (flag27)
										{
										}
				if (!this.chkNotaExclusiva.Checked || Operators.CompareString(text10, "0", false) != 0)
				{
					if (this.chkNotaExclusiva.Checked) { flag10 = true; }
										this.dgvNotas.Rows.Add(new object[]
										{
											text6, text15, num3, text10, text16, text7, text8, text9, text12, num4,
											"X", "X", num5, num6, num7, num8, text14, num9, flag10
										});
				}
										num++;
									}
									text4 = string.Concat(new string[]
									{
										"select Case when sum(total) Is NULL then 0 else sum(total) end from cheques \r\n                                        where idturno in (\r\n                                        SELECT idturno FROM turnos \r\n                                        WHERE turnos.apertura BETWEEN '",
										text,
										"' AND '",
										text2,
										"' AND \r\n                                        cierre is not null and idempresa='",
										Tools.id_Empresa,
										"')\r\n                                        and idempresa='",
										Tools.id_Empresa,
										"' and cancelado='0'"
									});
									sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
									bool flag28 = sqlDataReader.Read();
									if (flag28)
									{
										num10 = Conversions.ToDouble(sqlDataReader[0]);
									}
								}
								num11 += num10;
								text4 = string.Concat(new string[]
								{
									"select Case when sum(efectivo) Is NULL then 0 else sum(efectivo) end from cheques \r\n                                        where idturno in (\r\n                                        SELECT idturno FROM turnos \r\n                                        WHERE turnos.apertura BETWEEN '",
									text,
									"' AND '",
									text2,
									"' AND \r\n                                        cierre is not null and idempresa='",
									Tools.id_Empresa,
									"')\r\n                                        and idempresa='",
									Tools.id_Empresa,
									"' and cancelado='0'"
								});
								sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
								bool flag29 = sqlDataReader.Read();
								if (flag29)
								{
									num12 = Conversions.ToDouble(sqlDataReader[0]);
								}
								num13 += num12;
							}
							sqlDataReader.Close();
							this.iniciaGriSeriesFolios();
							text4 = "select distinct serie from folios order by serie asc";
							sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
							bool hasRows2 = sqlDataReader.HasRows;
							if (hasRows2)
							{
								while (sqlDataReader.Read())
								{
									string text17 = Conversions.ToString(sqlDataReader[0]);
									this.DataGridFoliosRenumerar.Rows.Add(new object[] { text17 });
								}
								sqlDataReader.Close();
							}
							try
							{
								foreach (object obj in ((IEnumerable)this.DataGridFoliosRenumerar.Rows))
								{
									DataGridViewRow dataGridViewRow = (DataGridViewRow)obj;
									string text18 = Conversions.ToString(dataGridViewRow.Cells["Serie"].Value);
									text4 = string.Concat(new string[]
									{
										"SELECT Top 1 Numcheque from cheques \r\n                    where idturno in (\r\n                    SELECT idturno FROM turnos \r\n                    WHERE turnos.apertura BETWEEN '",
										text,
										"' AND '",
										text2,
										"' AND \r\n                    cierre is not null and idempresa='",
										Tools.id_Empresa,
										"')\r\n                    and idempresa='",
										Tools.id_Empresa,
										"' and seriefolio = '",
										text18,
										"' and fecha >= '",
										text,
										"' and Numcheque > 0  order by numcheque asc"
									});
									sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
									bool hasRows3 = sqlDataReader.HasRows;
									if (hasRows3)
									{
										while (sqlDataReader.Read())
										{
											string text19 = Conversions.ToString(sqlDataReader[0]);
											dataGridViewRow.Cells["Folio"].Value = text19;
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
						}
						bool flag30 = Operators.CompareString(text3, "Todas", false) != 0;
						if (flag30)
						{
							text4 = string.Concat(new string[]
							{
								"SELECT folio,numcheque,fecha,cancelado,facturado, \r\n                    folionotadeconsumo,impresiones,descuento,total,efectivo,\r\n                    tarjeta,vales,otros,notadeconsumo,propinafoliomovtocaja,propina,seriefolio,mesa from cheques \r\n                    where idturno in (\r\n                    SELECT idturno FROM turnos \r\n                    WHERE turnos.apertura BETWEEN '",
								text,
								"' AND '",
								text2,
								"' AND \r\n                    cierre is not null and idempresa='",
								Tools.id_Empresa,
								"')\r\n                    and idempresa='",
								Tools.id_Empresa,
								"' and seriefolio = '",
								text3,
								"'  order by seriefolio,numcheque asc"
							});
							sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
							this.iniciaGridFolio();
							bool hasRows4 = sqlDataReader.HasRows;
							if (hasRows4)
							{
								checked
								{
									while (sqlDataReader.Read())
									{
										bool flag31 = Operators.ConditionalCompareObjectLessEqual(this.iFolioInicial, 0, false);
										if (flag31)
										{
											this.iFolioInicial = RuntimeHelpers.GetObjectValue(sqlDataReader[0]);
											this.iNumChequeInicial = RuntimeHelpers.GetObjectValue(sqlDataReader[1]);
										}
										string text6 = Conversions.ToString(sqlDataReader[0]);
										int num3 = Conversions.ToInteger(sqlDataReader[1]);
										string text7 = Conversions.ToString(sqlDataReader[2]);
										bool flag32 = Operators.ConditionalCompareObjectEqual(sqlDataReader[3], true, false);
										string text8;
										if (flag32)
										{
											text8 = "Si";
										}
										else
										{
											text8 = "No";
										}
										bool flag33 = Operators.ConditionalCompareObjectEqual(sqlDataReader[4], true, false);
										string text9;
										if (flag33)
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
										double num4 = Conversions.ToDouble(sqlDataReader[8]);
										double num5 = Conversions.ToDouble(sqlDataReader[9]);
										double num6 = Conversions.ToDouble(sqlDataReader[10]);
										double num7 = Conversions.ToDouble(sqlDataReader[11]);
										double num8 = Conversions.ToDouble(sqlDataReader[12]);
										string text13 = Conversions.ToString(sqlDataReader[13]);
										string text14 = Conversions.ToString(sqlDataReader[14]);
										double num9 = Conversions.ToDouble(sqlDataReader[15]);
										string text15 = Conversions.ToString(sqlDataReader[16]);
										string text16 = Conversions.ToString(sqlDataReader[17]);
										bool flag34 = this.chkTarjCred.Checked & (num6 > 0.0);
										if (flag34)
										{
											flag10 = true;
										}
										bool flag35 = this.chkVales.Checked & (num7 > 0.0);
										if (flag35)
										{
											flag10 = true;
										}
										bool flag36 = this.chkFacturada.Checked & (Operators.CompareString(text9, "Si", false) == 0);
										if (flag36)
										{
											flag10 = true;
										}
										bool flag37 = this.chkOtros.Checked & (num8 > 0.0);
										if (flag37)
										{
											flag10 = true;
										}
										bool flag38 = this.chkEfectivo.Checked & (num5 > 0.0);
										if (flag38)
										{
											flag10 = true;
										}
										bool flag39 = this.chkCtasCortesia.Checked & (Operators.CompareString(text12, "100", false) == 0);
										if (flag39)
										{
											flag10 = true;
										}
										bool flag40 = this.chkNotaConsumo.Checked & (Operators.CompareString(text10, "0", false) != 0);
										if (flag40)
										{
											flag10 = true;
										}
										bool flag41 = !this.chkTarjCred.Checked & (num6 > 0.0);
										if (flag41)
										{
											flag10 = false;
										}
										bool flag42 = !this.chkVales.Checked & (num7 > 0.0);
										if (flag42)
										{
											flag10 = false;
										}
										bool flag43 = !this.chkFacturada.Checked & (Operators.CompareString(text9, "Si", false) == 0);
										if (flag43)
										{
											flag10 = false;
										}
										bool flag44 = !this.chkOtros.Checked & (num8 > 0.0);
										if (flag44)
										{
											flag10 = false;
										}
										bool flag45 = !this.chkEfectivo.Checked & (num5 > 0.0);
										if (flag45)
										{
											flag10 = false;
										}
										bool flag46 = !this.chkCtasCortesia.Checked & (Operators.CompareString(text12, "100", false) == 0);
										if (flag46)
										{
											flag10 = false;
										}
										bool flag47 = !this.chkNotaConsumo.Checked & (Operators.CompareString(text10, "0", false) != 0);
										if (flag47)
										{
											flag10 = false;
										}
										bool flag48 = this.chkReimpresas.Checked & (Conversions.ToDouble(text11) > 1.0);
										if (flag48)
										{
											flag10 = false;
										}
										bool flag49 = (this.CheckBoxCuentasCanceladas.Checked & (Operators.CompareString(text8, "Si", false) == 0)) | (num4 == 0.0);
										if (flag49)
										{
											flag10 = true;
										}
										bool flag50 = (!this.CheckBoxCuentasCanceladas.Checked & (Operators.CompareString(text8, "Si", false) == 0)) | (num4 == 0.0);
										if (flag50)
										{
											flag10 = false;
										}
										bool flag51 = Operators.CompareString(this.txtMinimo.Text, "", false) != 0;
										if (flag51)
										{
										}
				if (!this.chkNotaExclusiva.Checked || Operators.CompareString(text10, "0", false) != 0)
				{
					if (this.chkNotaExclusiva.Checked) { flag10 = true; }
										this.dgvNotas.Rows.Add(new object[]
										{
											text6, text15, num3, text10, text16, text7, text8, text9, text12, num4,
											"X", "X", num5, num6, num7, num8, text14, num9, flag10
										});
				}
										num++;
									}
									text4 = string.Concat(new string[]
									{
										"select Case when sum(total) Is NULL then 0 else sum(total) end from cheques \r\n                                        where idturno in (\r\n                                        SELECT idturno FROM turnos \r\n                                        WHERE turnos.apertura BETWEEN '",
										text,
										"' AND '",
										text2,
										"' AND \r\n                                        cierre is not null and idempresa='",
										Tools.id_Empresa,
										"')\r\n                                        and idempresa='",
										Tools.id_Empresa,
										"' and cancelado='0' and seriefolio = '",
										text3,
										"'"
									});
									sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
									bool flag52 = sqlDataReader.Read();
									if (flag52)
									{
										num10 = Conversions.ToDouble(sqlDataReader[0]);
									}
								}
								num11 += num10;
								text4 = string.Concat(new string[]
								{
									"select Case when sum(efectivo) Is NULL then 0 else sum(efectivo) end from cheques \r\n                                        where idturno in (\r\n                                        SELECT idturno FROM turnos \r\n                                        WHERE turnos.apertura BETWEEN '",
									text,
									"' AND '",
									text2,
									"' AND \r\n                                        cierre is not null and idempresa='",
									Tools.id_Empresa,
									"')\r\n                                        and idempresa='",
									Tools.id_Empresa,
									"' and cancelado='0' and seriefolio = '",
									text3,
									"'"
								});
								sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
								bool flag53 = sqlDataReader.Read();
								if (flag53)
								{
									num12 = Conversions.ToDouble(sqlDataReader[0]);
								}
								num13 += num12;
							}
							sqlDataReader.Close();
						}
					}
					bool flag54 = Operators.CompareString(text5, "1", false) == 0;
					if (flag54)
					{
						bool flag55 = Operators.CompareString(text3, "Todas", false) == 0;
						if (flag55)
						{
							text4 = string.Concat(new string[]
							{
								"SELECT folio,numcheque,fecha,cancelado,facturado, \r\n                    folionotadeconsumo,impresiones,descuento,total,efectivo,\r\n                    tarjeta,vales,otros,notadeconsumo,propinafoliomovtocaja,propina,seriefolio,mesa from cheques \r\n                    where idturno in (\r\n                    SELECT idturno FROM turnos \r\n                    WHERE turnos.apertura BETWEEN '",
								text,
								"' AND '",
								text2,
								"' AND \r\n                    cierre is not null and idempresa='",
								Tools.id_Empresa,
								"')\r\n                    and idempresa='",
								Tools.id_Empresa,
								"' order by newid()"
							});
							sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
							this.iniciaGridFolio();
							bool hasRows5 = sqlDataReader.HasRows;
							if (hasRows5)
							{
								checked
								{
									while (sqlDataReader.Read())
									{
										bool flag56 = Operators.ConditionalCompareObjectLessEqual(this.iFolioInicial, 0, false);
										if (flag56)
										{
											this.iFolioInicial = RuntimeHelpers.GetObjectValue(sqlDataReader[0]);
											this.iNumChequeInicial = RuntimeHelpers.GetObjectValue(sqlDataReader[1]);
										}
										string text6 = Conversions.ToString(sqlDataReader[0]);
										int num3 = Conversions.ToInteger(sqlDataReader[1]);
										string text7 = Conversions.ToString(sqlDataReader[2]);
										bool flag57 = Operators.ConditionalCompareObjectEqual(sqlDataReader[3], true, false);
										string text8;
										if (flag57)
										{
											text8 = "Si";
										}
										else
										{
											text8 = "No";
										}
										bool flag58 = Operators.ConditionalCompareObjectEqual(sqlDataReader[4], true, false);
										string text9;
										if (flag58)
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
										double num4 = Conversions.ToDouble(sqlDataReader[8]);
										double num5 = Conversions.ToDouble(sqlDataReader[9]);
										double num6 = Conversions.ToDouble(sqlDataReader[10]);
										double num7 = Conversions.ToDouble(sqlDataReader[11]);
										double num8 = Conversions.ToDouble(sqlDataReader[12]);
										string text13 = Conversions.ToString(sqlDataReader[13]);
										string text14 = Conversions.ToString(sqlDataReader[14]);
										double num9 = Conversions.ToDouble(sqlDataReader[15]);
										string text15 = Conversions.ToString(sqlDataReader[16]);
										string text16 = Conversions.ToString(sqlDataReader[17]);
										bool flag59 = this.chkTarjCred.Checked & (num6 > 0.0);
										if (flag59)
										{
											flag10 = true;
										}
										bool flag60 = this.chkVales.Checked & (num7 > 0.0);
										if (flag60)
										{
											flag10 = true;
										}
										bool flag61 = this.chkFacturada.Checked & (Operators.CompareString(text9, "Si", false) == 0);
										if (flag61)
										{
											flag10 = true;
										}
										bool flag62 = this.chkOtros.Checked & (num8 > 0.0);
										if (flag62)
										{
											flag10 = true;
										}
										bool flag63 = this.chkEfectivo.Checked & (num5 > 0.0);
										if (flag63)
										{
											flag10 = true;
										}
										bool flag64 = this.chkCtasCortesia.Checked & (Operators.CompareString(text12, "100", false) == 0);
										if (flag64)
										{
											flag10 = true;
										}
										bool flag65 = this.chkNotaConsumo.Checked & (Operators.CompareString(text10, "0", false) != 0);
										if (flag65)
										{
											flag10 = true;
										}
										bool flag66 = (this.CheckBoxCuentasCanceladas.Checked & (Operators.CompareString(text8, "Si", false) == 0)) | (num4 == 0.0);
										if (flag66)
										{
											flag10 = true;
										}
										bool flag67 = !this.chkTarjCred.Checked & (num6 > 0.0);
										if (flag67)
										{
											flag10 = false;
										}
										bool flag68 = !this.chkVales.Checked & (num7 > 0.0);
										if (flag68)
										{
											flag10 = false;
										}
										bool flag69 = !this.chkFacturada.Checked & (Operators.CompareString(text9, "Si", false) == 0);
										if (flag69)
										{
											flag10 = false;
										}
										bool flag70 = !this.chkOtros.Checked & (num8 > 0.0);
										if (flag70)
										{
											flag10 = false;
										}
										bool flag71 = !this.chkEfectivo.Checked & (num5 > 0.0);
										if (flag71)
										{
											flag10 = false;
										}
										bool flag72 = !this.chkCtasCortesia.Checked & (Operators.CompareString(text12, "100", false) == 0);
										if (flag72)
										{
											flag10 = false;
										}
										bool flag73 = !this.chkNotaConsumo.Checked & (Operators.CompareString(text10, "0", false) != 0);
										if (flag73)
										{
											flag10 = false;
										}
										bool flag74 = this.chkReimpresas.Checked & (Conversions.ToDouble(text11) > 1.0);
										if (flag74)
										{
											flag10 = false;
										}
										bool flag75 = (!this.CheckBoxCuentasCanceladas.Checked & (Operators.CompareString(text8, "Si", false) == 0)) | (num4 == 0.0);
										if (flag75)
										{
											flag10 = false;
										}
										bool flag76 = Operators.CompareString(this.txtMinimo.Text, "", false) != 0;
										if (flag76)
										{
										}
				if (!this.chkNotaExclusiva.Checked || Operators.CompareString(text10, "0", false) != 0)
				{
					if (this.chkNotaExclusiva.Checked) { flag10 = true; }
										this.dgvNotas.Rows.Add(new object[]
										{
											text6, text15, num3, text10, text16, text7, text8, text9, text12, num4,
											"X", "X", num5, num6, num7, num8, text14, num9, flag10
										});
				}
										num++;
									}
									text4 = string.Concat(new string[]
									{
										"select Case when sum(total) Is NULL then 0 else sum(total) end from cheques \r\n                                        where idturno in (\r\n                                        SELECT idturno FROM turnos \r\n                                        WHERE turnos.apertura BETWEEN '",
										text,
										"' AND '",
										text2,
										"' AND \r\n                                        cierre is not null and idempresa='",
										Tools.id_Empresa,
										"')\r\n                                        and idempresa='",
										Tools.id_Empresa,
										"' and cancelado='0'"
									});
									sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
									bool flag77 = sqlDataReader.Read();
									if (flag77)
									{
										num10 = Conversions.ToDouble(sqlDataReader[0]);
									}
								}
								num11 += num10;
								text4 = string.Concat(new string[]
								{
									"select Case when sum(efectivo) Is NULL then 0 else sum(efectivo) end from cheques \r\n                                        where idturno in (\r\n                                        SELECT idturno FROM turnos \r\n                                        WHERE turnos.apertura BETWEEN '",
									text,
									"' AND '",
									text2,
									"' AND \r\n                                        cierre is not null and idempresa='",
									Tools.id_Empresa,
									"')\r\n                                        and idempresa='",
									Tools.id_Empresa,
									"' and cancelado='0'"
								});
								sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
								bool flag78 = sqlDataReader.Read();
								if (flag78)
								{
									num12 = Conversions.ToDouble(sqlDataReader[0]);
								}
								num13 += num12;
							}
							sqlDataReader.Close();
							this.iniciaGriSeriesFolios();
							text4 = "select distinct serie from folios order by serie asc";
							sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
							bool hasRows6 = sqlDataReader.HasRows;
							if (hasRows6)
							{
								while (sqlDataReader.Read())
								{
									string text20 = Conversions.ToString(sqlDataReader[0]);
									this.DataGridFoliosRenumerar.Rows.Add(new object[] { text20 });
								}
								sqlDataReader.Close();
							}
							try
							{
								foreach (object obj2 in ((IEnumerable)this.DataGridFoliosRenumerar.Rows))
								{
									DataGridViewRow dataGridViewRow2 = (DataGridViewRow)obj2;
									string text21 = Conversions.ToString(dataGridViewRow2.Cells["Serie"].Value);
									text4 = string.Concat(new string[]
									{
										"SELECT Top 1 Numcheque from cheques \r\n                    where idturno in (\r\n                    SELECT idturno FROM turnos \r\n                    WHERE turnos.apertura BETWEEN '",
										text,
										"' AND '",
										text2,
										"' AND \r\n                    cierre is not null and idempresa='",
										Tools.id_Empresa,
										"')\r\n                    and idempresa='",
										Tools.id_Empresa,
										"' and seriefolio = '",
										text21,
										"' and fecha >= '",
										text,
										"' AND NUMCHEQUE > 0  order by seriefolio,numcheque asc"
									});
									sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
									bool hasRows7 = sqlDataReader.HasRows;
									if (hasRows7)
									{
										while (sqlDataReader.Read())
										{
											string text22 = Conversions.ToString(sqlDataReader[0]);
											dataGridViewRow2.Cells["Folio"].Value = text22;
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
						}
						bool flag79 = Operators.CompareString(text3, "Todas", false) != 0;
						if (flag79)
						{
							text4 = string.Concat(new string[]
							{
								"SELECT folio,numcheque,fecha,cancelado,facturado, \r\n                    folionotadeconsumo,impresiones,descuento,total,efectivo,\r\n                    tarjeta,vales,otros,notadeconsumo,propinafoliomovtocaja,propina,seriefolio,mesa from cheques \r\n                    where idturno in (\r\n                    SELECT idturno FROM turnos \r\n                    WHERE turnos.apertura BETWEEN '",
								text,
								"' AND '",
								text2,
								"' AND \r\n                    cierre is not null and idempresa='",
								Tools.id_Empresa,
								"')\r\n                    and idempresa='",
								Tools.id_Empresa,
								"' and seriefolio = '",
								text3,
								"'  order by newid()"
							});
							sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
							this.iniciaGridFolio();
							bool hasRows8 = sqlDataReader.HasRows;
							if (hasRows8)
							{
								checked
								{
									while (sqlDataReader.Read())
									{
										bool flag80 = Operators.ConditionalCompareObjectLessEqual(this.iFolioInicial, 0, false);
										if (flag80)
										{
											this.iFolioInicial = RuntimeHelpers.GetObjectValue(sqlDataReader[0]);
											this.iNumChequeInicial = RuntimeHelpers.GetObjectValue(sqlDataReader[1]);
										}
										string text6 = Conversions.ToString(sqlDataReader[0]);
										int num3 = Conversions.ToInteger(sqlDataReader[1]);
										string text7 = Conversions.ToString(sqlDataReader[2]);
										bool flag81 = Operators.ConditionalCompareObjectEqual(sqlDataReader[3], true, false);
										string text8;
										if (flag81)
										{
											text8 = "Si";
										}
										else
										{
											text8 = "No";
										}
										bool flag82 = Operators.ConditionalCompareObjectEqual(sqlDataReader[4], true, false);
										string text9;
										if (flag82)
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
										double num4 = Conversions.ToDouble(sqlDataReader[8]);
										double num5 = Conversions.ToDouble(sqlDataReader[9]);
										double num6 = Conversions.ToDouble(sqlDataReader[10]);
										double num7 = Conversions.ToDouble(sqlDataReader[11]);
										double num8 = Conversions.ToDouble(sqlDataReader[12]);
										string text13 = Conversions.ToString(sqlDataReader[13]);
										string text14 = Conversions.ToString(sqlDataReader[14]);
										double num9 = Conversions.ToDouble(sqlDataReader[15]);
										string text15 = Conversions.ToString(sqlDataReader[16]);
										string text16 = Conversions.ToString(sqlDataReader[17]);
										bool flag83 = this.chkTarjCred.Checked & (num6 > 0.0);
										if (flag83)
										{
											flag10 = true;
										}
										bool flag84 = this.chkVales.Checked & (num7 > 0.0);
										if (flag84)
										{
											flag10 = true;
										}
										bool flag85 = this.chkFacturada.Checked & (Operators.CompareString(text9, "Si", false) == 0);
										if (flag85)
										{
											flag10 = true;
										}
										bool flag86 = this.chkOtros.Checked & (num8 > 0.0);
										if (flag86)
										{
											flag10 = true;
										}
										bool flag87 = this.chkEfectivo.Checked & (num5 > 0.0);
										if (flag87)
										{
											flag10 = true;
										}
										bool flag88 = this.chkCtasCortesia.Checked & (Operators.CompareString(text12, "100", false) == 0);
										if (flag88)
										{
											flag10 = true;
										}
										bool flag89 = this.chkNotaConsumo.Checked & (Operators.CompareString(text10, "0", false) != 0);
										if (flag89)
										{
											flag10 = true;
										}
										bool flag90 = !this.chkTarjCred.Checked & (num6 > 0.0);
										if (flag90)
										{
											flag10 = false;
										}
										bool flag91 = !this.chkVales.Checked & (num7 > 0.0);
										if (flag91)
										{
											flag10 = false;
										}
										bool flag92 = !this.chkFacturada.Checked & (Operators.CompareString(text9, "Si", false) == 0);
										if (flag92)
										{
											flag10 = false;
										}
										bool flag93 = !this.chkOtros.Checked & (num8 > 0.0);
										if (flag93)
										{
											flag10 = false;
										}
										bool flag94 = !this.chkEfectivo.Checked & (num5 > 0.0);
										if (flag94)
										{
											flag10 = false;
										}
										bool flag95 = !this.chkCtasCortesia.Checked & (Operators.CompareString(text12, "100", false) == 0);
										if (flag95)
										{
											flag10 = false;
										}
										bool flag96 = !this.chkNotaConsumo.Checked & (Operators.CompareString(text10, "0", false) != 0);
										if (flag96)
										{
											flag10 = false;
										}
										bool flag97 = this.chkReimpresas.Checked & (Conversions.ToDouble(text11) > 1.0);
										if (flag97)
										{
											flag10 = false;
										}
										bool flag98 = (this.CheckBoxCuentasCanceladas.Checked & (Operators.CompareString(text8, "Si", false) == 0)) | (num4 == 0.0);
										if (flag98)
										{
											flag10 = true;
										}
										bool flag99 = (!this.CheckBoxCuentasCanceladas.Checked & (Operators.CompareString(text8, "Si", false) == 0)) | (num4 == 0.0);
										if (flag99)
										{
											flag10 = false;
										}
										bool flag100 = Operators.CompareString(this.txtMinimo.Text, "", false) != 0;
										if (flag100)
										{
										}
				if (!this.chkNotaExclusiva.Checked || Operators.CompareString(text10, "0", false) != 0)
				{
					if (this.chkNotaExclusiva.Checked) { flag10 = true; }
										this.dgvNotas.Rows.Add(new object[]
										{
											text6, text15, num3, text10, text16, text7, text8, text9, text12, num4,
											"X", "X", num5, num6, num7, num8, text14, num9, flag10
										});
				}
										num++;
									}
									text4 = string.Concat(new string[]
									{
										"select Case when sum(total) Is NULL then 0 else sum(total) end from cheques \r\n                                        where idturno in (\r\n                                        SELECT idturno FROM turnos \r\n                                        WHERE turnos.apertura BETWEEN '",
										text,
										"' AND '",
										text2,
										"' AND \r\n                                        cierre is not null and idempresa='",
										Tools.id_Empresa,
										"')\r\n                                        and idempresa='",
										Tools.id_Empresa,
										"' and cancelado='0' and seriefolio = '",
										text3,
										"'"
									});
									sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
									bool flag101 = sqlDataReader.Read();
									if (flag101)
									{
										num10 = Conversions.ToDouble(sqlDataReader[0]);
									}
								}
								num11 += num10;
								text4 = string.Concat(new string[]
								{
									"select Case when sum(efectivo) Is NULL then 0 else sum(efectivo) end from cheques \r\n                                        where idturno in (\r\n                                        SELECT idturno FROM turnos \r\n                                        WHERE turnos.apertura BETWEEN '",
									text,
									"' AND '",
									text2,
									"' AND \r\n                                        cierre is not null and idempresa='",
									Tools.id_Empresa,
									"')\r\n                                        and idempresa='",
									Tools.id_Empresa,
									"' and cancelado='0' and seriefolio = '",
									text3,
									"'"
								});
								sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
								bool flag102 = sqlDataReader.Read();
								if (flag102)
								{
									num12 = Conversions.ToDouble(sqlDataReader[0]);
								}
								num13 += num12;
							}
							sqlDataReader.Close();
						}
					}
				}
				SqlQuery sqlQuery2 = new SqlQuery();
				bool flag103 = Operators.CompareString(text3, "Todas", false) == 0;
				if (flag103)
				{
					string text23 = string.Concat(new string[]
					{
						"SELECT Top 1 Numcheque from cheques \r\n                    where idturno in (\r\n                    SELECT idturno FROM turnos \r\n                    WHERE turnos.apertura BETWEEN '",
						text,
						"' AND '",
						text2,
						"' AND \r\n                    cierre is not null and idempresa='",
						Tools.id_Empresa,
						"')\r\n                    and idempresa='",
						Tools.id_Empresa,
						"' and fecha >= '",
						text,
						"' AND Numcheque > 0 order by numcheque asc"
					});
					SqlDataReader sqlDataReader2 = (SqlDataReader)sqlQuery2.execReader(text23);
					bool hasRows9 = sqlDataReader2.HasRows;
					if (hasRows9)
					{
						while (sqlDataReader2.Read())
						{
							string text24 = Conversions.ToString(sqlDataReader2[0]);
							string text25 = text3;
							SqlQuery sqlQuery3 = new SqlQuery();
							string text26 = string.Concat(new string[]
							{
								"Update H set f = '",
								Tools.Encriptar(text24.ToString().Trim()),
								"' , al='",
								Tools.Encriptar(text25.ToString().Trim()),
								"'"
							});
							sqlQuery_Conn.execQuery_conn(text26);
						}
					}
					sqlDataReader2.Close();
				}
				bool flag104 = Operators.CompareString(text3, "Todas", false) != 0;
				if (flag104)
				{
					string text23 = string.Concat(new string[]
					{
						"SELECT Top 1 Numcheque from cheques \r\n                    where idturno in (\r\n                    SELECT idturno FROM turnos \r\n                    WHERE turnos.apertura BETWEEN '",
						text,
						"' AND '",
						text2,
						"' AND \r\n                    cierre is not null and idempresa='",
						Tools.id_Empresa,
						"')\r\n                    and idempresa='",
						Tools.id_Empresa,
						"' and seriefolio = '",
						text3,
						"' and fecha >= '",
						text,
						"' and Numcheque > 0   order by seriefolio,numcheque asc"
					});
					SqlDataReader sqlDataReader2 = (SqlDataReader)sqlQuery2.execReader(text23);
					bool hasRows10 = sqlDataReader2.HasRows;
					if (hasRows10)
					{
						while (sqlDataReader2.Read())
						{
							string text24 = Conversions.ToString(sqlDataReader2[0]);
							string text25 = text3;
							string text27 = string.Concat(new string[]
							{
								"Update H set f = '",
								Tools.Encriptar(text24.ToString().Trim()),
								"' , al='",
								Tools.Encriptar(text25.ToString().Trim()),
								"'"
							});
							sqlQuery_Conn.execQuery_conn(text27);
						}
					}
					sqlDataReader2.Close();
				}
				double num14 = Conversions.ToDouble(this.txtMinimo.Text);
				bool flag105 = Conversions.ToDouble(this.txtMinimo.Text) != 0.0;
				double num21 = default(double);
				if (flag105)
				{
					num15 = num11 - (num11 - num14);
					try
					{
						foreach (object obj3 in ((IEnumerable)this.dgvNotas.Rows))
						{
							DataGridViewRow dataGridViewRow3 = (DataGridViewRow)obj3;
							bool flag106 = num15 > num11 - num16 && flag;
							if (flag106)
							{
								flag = false;
							}
							bool flag107 = Conversions.ToBoolean(Operators.AndObject(Operators.CompareObjectEqual(dataGridViewRow3.Cells["Eliminar"].Value, true, false), flag));
							if (flag107)
							{
								dataGridViewRow3.DefaultCellStyle.BackColor = Color.Red;
								dataGridViewRow3.DefaultCellStyle.Font = new Font("Microsoft Sans Serif", 8f, FontStyle.Bold);
								num16 += Conversions.ToDouble(dataGridViewRow3.Cells["Total Original"].Value);
								num17 += Conversions.ToDouble(dataGridViewRow3.Cells["Efectivo"].Value);
								num18 += Conversions.ToDouble(dataGridViewRow3.Cells["Tarjeta"].Value);
								num19 += Conversions.ToDouble(dataGridViewRow3.Cells["Otros"].Value);
								num20 += Conversions.ToDouble(dataGridViewRow3.Cells["Vales"].Value);
								num21 += Conversions.ToDouble(dataGridViewRow3.Cells["Propina"].Value);
								bool flag108 = Conversions.ToBoolean(Operators.AndObject(Operators.CompareObjectEqual(dataGridViewRow3.Cells["Facturado"].Value, "Si", false), Operators.CompareObjectEqual(dataGridViewRow3.Cells["Cancel."].Value, "No", false)));
								if (flag108)
								{
									num22 += Conversions.ToDouble(dataGridViewRow3.Cells["Total Original"].Value);
								}
								bool flag109 = Operators.ConditionalCompareObjectEqual(dataGridViewRow3.Cells["Cancel."].Value, "Si", false);
								if (flag109)
								{
									num16 -= Conversions.ToDouble(dataGridViewRow3.Cells["Total Original"].Value);
									num17 -= Conversions.ToDouble(dataGridViewRow3.Cells["Efectivo"].Value);
									num18 -= Conversions.ToDouble(dataGridViewRow3.Cells["Tarjeta"].Value);
									num19 -= Conversions.ToDouble(dataGridViewRow3.Cells["Otros"].Value);
									num20 -= Conversions.ToDouble(dataGridViewRow3.Cells["Vales"].Value);
									num21 -= Conversions.ToDouble(dataGridViewRow3.Cells["Propina"].Value);
								}
								checked
								{
									num2++;
								}
							}
							else
							{
								dataGridViewRow3.DefaultCellStyle.BackColor = Color.White;
								dataGridViewRow3.Cells["Eliminar"].Value = false;
							}
							bool @checked = this.CheckBoxCuentasCanceladas.Checked;
							checked
							{
								if (@checked)
								{
									bool flag110 = Operators.ConditionalCompareObjectEqual(dataGridViewRow3.Cells["Cancel."].Value, "Si", false);
									if (flag110)
									{
										dataGridViewRow3.Cells["Eliminar"].Value = true;
										dataGridViewRow3.DefaultCellStyle.BackColor = Color.Red;
										dataGridViewRow3.DefaultCellStyle.Font = new Font("Microsoft Sans Serif", 8f, FontStyle.Bold);
										num2++;
									}
								}
								bool checked2 = this.chkCtasCortesia.Checked;
								if (checked2)
								{
									bool flag111 = Operators.ConditionalCompareObjectEqual(dataGridViewRow3.Cells["Total Original"].Value, 0, false);
									if (flag111)
									{
										dataGridViewRow3.Cells["Eliminar"].Value = true;
										dataGridViewRow3.DefaultCellStyle.BackColor = Color.Red;
										dataGridViewRow3.DefaultCellStyle.Font = new Font("Microsoft Sans Serif", 8f, FontStyle.Bold);
										num2++;
									}
								}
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
				}
				bool flag112 = Conversions.ToDouble(this.txtDescto.Text) > 0.0;
				if (flag112)
				{
					num15 = num11 - num11 * (Conversions.ToDouble(this.txtDescto.Text) / 100.0);
					try
					{
						foreach (object obj4 in ((IEnumerable)this.dgvNotas.Rows))
						{
							DataGridViewRow dataGridViewRow4 = (DataGridViewRow)obj4;
							bool flag113 = num15 > num11 - num16 && flag;
							if (flag113)
							{
								flag = false;
							}
							bool flag114 = Conversions.ToBoolean(Operators.AndObject(Operators.CompareObjectEqual(dataGridViewRow4.Cells["Eliminar"].Value, true, false), flag));
							if (flag114)
							{
								dataGridViewRow4.DefaultCellStyle.BackColor = Color.Red;
								dataGridViewRow4.DefaultCellStyle.Font = new Font("Microsoft Sans Serif", 8f, FontStyle.Bold);
								num16 += Conversions.ToDouble(dataGridViewRow4.Cells["Total Original"].Value);
								num17 += Conversions.ToDouble(dataGridViewRow4.Cells["Efectivo"].Value);
								num18 += Conversions.ToDouble(dataGridViewRow4.Cells["Tarjeta"].Value);
								num19 += Conversions.ToDouble(dataGridViewRow4.Cells["Otros"].Value);
								num20 += Conversions.ToDouble(dataGridViewRow4.Cells["Vales"].Value);
								num21 += Conversions.ToDouble(dataGridViewRow4.Cells["Propina"].Value);
								bool flag115 = Conversions.ToBoolean(Operators.AndObject(Operators.CompareObjectEqual(dataGridViewRow4.Cells["Facturado"].Value, "Si", false), Operators.CompareObjectEqual(dataGridViewRow4.Cells["Cancel."].Value, "No", false)));
								if (flag115)
								{
									num22 += Conversions.ToDouble(dataGridViewRow4.Cells["Total Original"].Value);
								}
								bool flag116 = Operators.ConditionalCompareObjectEqual(dataGridViewRow4.Cells["Cancel."].Value, "Si", false);
								if (flag116)
								{
									num16 -= Conversions.ToDouble(dataGridViewRow4.Cells["Total Original"].Value);
									num17 -= Conversions.ToDouble(dataGridViewRow4.Cells["Efectivo"].Value);
									num18 -= Conversions.ToDouble(dataGridViewRow4.Cells["Tarjeta"].Value);
									num19 -= Conversions.ToDouble(dataGridViewRow4.Cells["Otros"].Value);
									num20 -= Conversions.ToDouble(dataGridViewRow4.Cells["Vales"].Value);
									num21 -= Conversions.ToDouble(dataGridViewRow4.Cells["Propina"].Value);
								}
								checked
								{
									num2++;
								}
							}
							else
							{
								dataGridViewRow4.DefaultCellStyle.BackColor = Color.White;
								dataGridViewRow4.Cells["Eliminar"].Value = false;
							}
							bool checked3 = this.CheckBoxCuentasCanceladas.Checked;
							checked
							{
								if (checked3)
								{
									bool flag117 = Operators.ConditionalCompareObjectEqual(dataGridViewRow4.Cells["Cancel."].Value, "Si", false);
									if (flag117)
									{
										dataGridViewRow4.Cells["Eliminar"].Value = true;
										dataGridViewRow4.DefaultCellStyle.BackColor = Color.Red;
										dataGridViewRow4.DefaultCellStyle.Font = new Font("Microsoft Sans Serif", 8f, FontStyle.Bold);
										num2++;
									}
								}
								bool checked4 = this.chkCtasCortesia.Checked;
								if (checked4)
								{
									bool flag118 = Operators.ConditionalCompareObjectEqual(dataGridViewRow4.Cells["Total Original"].Value, 0, false);
									if (flag118)
									{
										dataGridViewRow4.Cells["Eliminar"].Value = true;
										dataGridViewRow4.DefaultCellStyle.BackColor = Color.Red;
										dataGridViewRow4.DefaultCellStyle.Font = new Font("Microsoft Sans Serif", 8f, FontStyle.Bold);
										num2++;
									}
								}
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
				}
				bool checked5 = this.chkEliminaProp.Checked;
				if (checked5)
				{
					text4 = string.Concat(new string[]
					{
						" select case when sum(importe) IS NULL then 0 else sum(importe) end from movtoscaja  where tipo = 1 and pagodepropina=1 and idturno in (\r\n                    SELECT idturno FROM turnos \r\n                    WHERE turnos.apertura BETWEEN '",
						text,
						"' AND '",
						text2,
						"' AND \r\n                    cierre is not null and idempresa='",
						Tools.id_Empresa,
						"')\r\n                    and idempresa='",
						Tools.id_Empresa,
						"'"
					});
					sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
					sqlDataReader.Read();
					bool hasRows11 = sqlDataReader.HasRows;
					if (hasRows11)
					{
						double num23 = Conversions.ToDouble(sqlDataReader[0]);
					}
					sqlDataReader.Close();
				}
				bool checked6 = this.chkEliminaRet.Checked;
				if (checked6)
				{
					text4 = string.Concat(new string[]
					{
						"select case when sum(importe) IS NULL then 0 else sum(importe) end from movtoscaja  where  pagodepropina=0 and idturno in (\r\n                    SELECT idturno FROM turnos \r\n                    WHERE turnos.apertura BETWEEN '",
						text,
						"' AND '",
						text2,
						"' AND \r\n                    cierre is not null and idempresa='",
						Tools.id_Empresa,
						"')\r\n                    and idempresa='",
						Tools.id_Empresa,
						"' and tipo = 1 "
					});
					sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
					sqlDataReader.Read();
					bool hasRows12 = sqlDataReader.HasRows;
					if (hasRows12)
					{
						double num24 = Conversions.ToDouble(sqlDataReader[0]);
					}
					sqlDataReader.Close();
				}
				text4 = string.Concat(new string[]
				{
					"select case when sum(importe) IS NULL then 0 else sum(importe) end from movtoscaja  where  pagodepropina=0 and idturno in (\r\n                    SELECT idturno FROM turnos \r\n                    WHERE turnos.apertura BETWEEN '",
					text,
					"' AND '",
					text2,
					"' AND \r\n                    cierre is not null and idempresa='",
					Tools.id_Empresa,
					"')\r\n                    and idempresa='",
					Tools.id_Empresa,
					"' and tipo = 2 "
				});
				sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
				sqlDataReader.Read();
				bool hasRows13 = sqlDataReader.HasRows;
				if (hasRows13)
				{
					double num25 = Conversions.ToDouble(sqlDataReader[0]);
				}
				sqlDataReader.Close();
				bool flag119 = Operators.CompareString(text3, "Todas", false) == 0;
				double num26 = default(double);
				if (flag119)
				{
					text4 = string.Concat(new string[]
					{
						"select case when sum(propina) is null Then 0 else sum(propina ) end from cheques where idturno in (\r\n                    SELECT idturno FROM turnos \r\n                    WHERE turnos.apertura BETWEEN   '",
						text,
						"' and  '",
						text2,
						"' AND \r\n                    cierre is not null and idempresa='",
						Tools.id_Empresa,
						"' )\r\n                    and idempresa='",
						Tools.id_Empresa,
						"'  and cancelado='0'"
					});
					sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
					sqlDataReader.Read();
					bool hasRows14 = sqlDataReader.HasRows;
					if (hasRows14)
					{
						num26 = Conversions.ToDouble(sqlDataReader[0]);
					}
					sqlDataReader.Close();
				}
				bool flag120 = Operators.CompareString(text3, "Todas", false) != 0;
				if (flag120)
				{
					text4 = string.Concat(new string[]
					{
						"select case when sum(propina) is null Then 0 else sum(propina ) end from cheques where idturno in (\r\n                    SELECT idturno FROM turnos \r\n                    WHERE turnos.apertura BETWEEN   '",
						text,
						"' and  '",
						text2,
						"' AND \r\n                    cierre is not null and idempresa='",
						Tools.id_Empresa,
						"' )\r\n                    and idempresa='",
						Tools.id_Empresa,
						"'  and cancelado='0' and seriefolio='",
						text3,
						"'"
					});
					sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
					sqlDataReader.Read();
					bool hasRows15 = sqlDataReader.HasRows;
					if (hasRows15)
					{
						num26 = Conversions.ToDouble(sqlDataReader[0]);
					}
					sqlDataReader.Close();
				}
				text4 = string.Concat(new string[]
				{
					"Select Case When sum(importe) Is NULL Then 0 Else sum(importe) End from movtoscaja  where  pagodepropina=0 And idturno In (\r\n                    SELECT idturno FROM turnos \r\n                    WHERE turnos.apertura BETWEEN '",
					text,
					"' AND '",
					text2,
					"' AND \r\n                    cierre is not null and idempresa='",
					Tools.id_Empresa,
					"')\r\n                    and idempresa='",
					Tools.id_Empresa,
					"' and tipo = 1 "
				});
				sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
				sqlDataReader.Read();
				bool hasRows16 = sqlDataReader.HasRows;
				if (hasRows16)
				{
					num27 = Conversions.ToDouble(sqlDataReader[0]);
				}
				sqlDataReader.Close();
				text4 = string.Concat(new string[]
				{
					"select case when sum(importe) IS NULL then 0 else sum(importe) end from movtoscaja  where  pagodepropina=0 and idturno in (\r\n                    SELECT idturno FROM turnos \r\n                    WHERE turnos.apertura BETWEEN '",
					text,
					"' AND '",
					text2,
					"' AND \r\n                    cierre is not null and idempresa='",
					Tools.id_Empresa,
					"')\r\n                    and idempresa='",
					Tools.id_Empresa,
					"' and tipo = 2 "
				});
				sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
				sqlDataReader.Read();
				bool hasRows17 = sqlDataReader.HasRows;
				if (hasRows17)
				{
					num28 = Conversions.ToDouble(sqlDataReader[0]);
				}
				sqlDataReader.Close();
				bool flag121 = Operators.CompareString(text3, "Todas", false) == 0;
				double num29 = default(double);
				double num30 = default(double);
				if (flag121)
				{
					text4 = string.Concat(new string[]
					{
						"select case when sum(total) is null Then 0 else sum(total ) end from cheques where idturno in (\r\n                    SELECT idturno FROM turnos \r\n                    WHERE turnos.apertura BETWEEN '",
						text,
						"' AND '",
						text2,
						"' AND \r\n                    cierre is not null and idempresa='",
						Tools.id_Empresa,
						"')\r\n                    and idempresa='",
						Tools.id_Empresa,
						"' and facturado = 1 and cancelado='0'"
					});
					sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
					sqlDataReader.Read();
					bool hasRows18 = sqlDataReader.HasRows;
					if (hasRows18)
					{
						num29 = Conversions.ToDouble(sqlDataReader[0]);
						num30 = Conversions.ToDouble(sqlDataReader[0]);
						this.lblventaFacturada.Text = "$ " + num30.ToString("N2");
					}
					sqlDataReader.Close();
				}
				bool flag122 = Operators.CompareString(text3, "Todas", false) != 0;
				if (flag122)
				{
					text4 = string.Concat(new string[]
					{
						"select case when sum(total) is null Then 0 else sum(total ) end from cheques where idturno in (\r\n                    SELECT idturno FROM turnos \r\n                    WHERE turnos.apertura BETWEEN '",
						text,
						"' AND '",
						text2,
						"' AND \r\n                    cierre is not null and idempresa='",
						Tools.id_Empresa,
						"')\r\n                    and idempresa='",
						Tools.id_Empresa,
						"' and facturado = 1 and seriefolio = '",
						text3,
						"' and cancelado='0'"
					});
					sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
					sqlDataReader.Read();
					bool hasRows19 = sqlDataReader.HasRows;
					if (hasRows19)
					{
						num29 = Conversions.ToDouble(sqlDataReader[0]);
						num30 = Conversions.ToDouble(sqlDataReader[0]);
						this.lblventaFacturada.Text = "$ " + num30.ToString("N2");
					}
					sqlDataReader.Close();
				}
				bool flag123 = Operators.CompareString(text3, "Todas", false) == 0;
				double num31 = default(double);
				if (flag123)
				{
					text4 = string.Concat(new string[]
					{
						"select case when sum(tarjeta) is null Then 0 else sum(tarjeta ) end from cheques where idturno in (\r\n                    SELECT idturno FROM turnos \r\n                    WHERE turnos.apertura BETWEEN '",
						text,
						"' AND '",
						text2,
						"' AND \r\n                    cierre is not null and idempresa='",
						Tools.id_Empresa,
						"')\r\n                    and idempresa='",
						Tools.id_Empresa,
						"' and cancelado='0'"
					});
					sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
					sqlDataReader.Read();
					bool hasRows20 = sqlDataReader.HasRows;
					if (hasRows20)
					{
						num31 = Conversions.ToDouble(sqlDataReader[0]);
					}
					sqlDataReader.Close();
				}
				bool flag124 = Operators.CompareString(text3, "Todas", false) != 0;
				if (flag124)
				{
					text4 = string.Concat(new string[]
					{
						"select case when sum(tarjeta) is null Then 0 else sum(tarjeta ) end from cheques where idturno in (\r\n                    SELECT idturno FROM turnos \r\n                    WHERE turnos.apertura BETWEEN '",
						text,
						"' AND '",
						text2,
						"' AND \r\n                    cierre is not null and idempresa='",
						Tools.id_Empresa,
						"')\r\n                    and idempresa='",
						Tools.id_Empresa,
						"' and seriefolio = '",
						text3,
						"' and cancelado='0'"
					});
					sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
					sqlDataReader.Read();
					bool hasRows21 = sqlDataReader.HasRows;
					if (hasRows21)
					{
						num31 = Conversions.ToDouble(sqlDataReader[0]);
					}
					sqlDataReader.Close();
				}
				bool flag125 = Operators.CompareString(text3, "Todas", false) == 0;
				double num32 = default(double);
				if (flag125)
				{
					text4 = string.Concat(new string[]
					{
						"select case when sum(otros) is null Then 0 else sum(otros) end from cheques where idturno in (\r\n                    SELECT idturno FROM turnos \r\n                    WHERE turnos.apertura BETWEEN '",
						text,
						"' AND '",
						text2,
						"' AND \r\n                    cierre is not null and idempresa='",
						Tools.id_Empresa,
						"')\r\n                    and idempresa='",
						Tools.id_Empresa,
						"' and cancelado='0'"
					});
					sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
					sqlDataReader.Read();
					bool hasRows22 = sqlDataReader.HasRows;
					if (hasRows22)
					{
						num32 = Conversions.ToDouble(sqlDataReader[0]);
					}
					sqlDataReader.Close();
				}
				bool flag126 = Operators.CompareString(text3, "Todas", false) != 0;
				if (flag126)
				{
					text4 = string.Concat(new string[]
					{
						"select case when sum(otros) is null Then 0 else sum(otros) end from cheques where idturno in (\r\n                    SELECT idturno FROM turnos \r\n                    WHERE turnos.apertura BETWEEN '",
						text,
						"' AND '",
						text2,
						"' AND \r\n                    cierre is not null and idempresa='",
						Tools.id_Empresa,
						"')\r\n                    and idempresa='",
						Tools.id_Empresa,
						"' and seriefolio = '",
						text3,
						"' and cancelado='0'"
					});
					sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
					sqlDataReader.Read();
					bool hasRows23 = sqlDataReader.HasRows;
					if (hasRows23)
					{
						num32 = Conversions.ToDouble(sqlDataReader[0]);
					}
					sqlDataReader.Close();
				}
				bool flag127 = Operators.CompareString(text3, "Todas", false) == 0;
				double num33 = default(double);
				if (flag127)
				{
					text4 = string.Concat(new string[]
					{
						"select case when sum(vales) is null Then 0 else sum(vales) end from cheques where idturno in (\r\n                    SELECT idturno FROM turnos \r\n                    WHERE turnos.apertura BETWEEN '",
						text,
						"' AND '",
						text2,
						"' AND \r\n                    cierre is not null and idempresa='",
						Tools.id_Empresa,
						"')\r\n                    and idempresa='",
						Tools.id_Empresa,
						"' and cancelado='0'"
					});
					sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
					sqlDataReader.Read();
					bool hasRows24 = sqlDataReader.HasRows;
					if (hasRows24)
					{
						num33 = Conversions.ToDouble(sqlDataReader[0]);
					}
					sqlDataReader.Close();
				}
				bool flag128 = Operators.CompareString(text3, "Todas", false) != 0;
				if (flag128)
				{
					text4 = string.Concat(new string[]
					{
						"select case when sum(vales) is null Then 0 else sum(vales) end from cheques where idturno in (\r\n                    SELECT idturno FROM turnos \r\n                    WHERE turnos.apertura BETWEEN '",
						text,
						"' AND '",
						text2,
						"' AND \r\n                    cierre is not null and idempresa='",
						Tools.id_Empresa,
						"')\r\n                    and idempresa='",
						Tools.id_Empresa,
						"' and seriefolio = '",
						text3,
						"' and cancelado='0'"
					});
					sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
					sqlDataReader.Read();
					bool hasRows25 = sqlDataReader.HasRows;
					if (hasRows25)
					{
						num33 = Conversions.ToDouble(sqlDataReader[0]);
					}
					sqlDataReader.Close();
				}
				text4 = string.Concat(new string[]
				{
					"select case when sum(fondo) IS NULL then 0 else sum(fondo) end from turnos  where  idturno in (\r\n                    SELECT idturno FROM turnos \r\n                    WHERE turnos.apertura BETWEEN '",
					text,
					"' AND '",
					text2,
					"' AND \r\n                    cierre is not null and idempresa='",
					Tools.id_Empresa,
					"')\r\n                    and idempresa='",
					Tools.id_Empresa,
					"'"
				});
				sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
				sqlDataReader.Read();
				bool hasRows26 = sqlDataReader.HasRows;
				double num34 = default(double);
				if (hasRows26)
				{
					num34 = Conversions.ToDouble(sqlDataReader[0]);
				}
				sqlDataReader.Close();
				bool flag129 = !this.chkEliminaRet.Checked;
				if (flag129)
				{
					this.lblcortenuevodepositos.Text = "$ " + num28.ToString("N2");
					this.lblcortenuevoretiros.Text = "$ " + num27.ToString("N2");
				}
				else
				{
					this.lblcortenuevodepositos.Text = "$ 0.00";
					this.lblcortenuevoretiros.Text = "$ 0.00";
				}
				bool flag130 = !this.chkEliminaProp.Checked;
				if (flag130)
				{
					this.lblpropinascortenuevo.Text = "$ " + (num26 - num21).ToString("N2");
				}
				else
				{
					this.lblpropinascortenuevo.Text = "$ 0.00";
				}
				this.lblcortetarjetaanterior.Text = "$ " + num31.ToString("N2");
				this.lblcorteefectivoanterior.Text = "$ " + num13.ToString("N2");
				this.lblcorteanteriorvales.Text = "$ " + num33.ToString("N2");
				this.lblcorteanteriorotros.Text = "$ " + num32.ToString("N2");
				this.lblcorteanteriordepositosenefectivo.Text = "$ " + num28.ToString("N2");
				this.lblcorteanteriorretirosefectivo.Text = "$ " + num27.ToString("N2");
				this.lblcorteanteriorpropinas.Text = "$ " + num26.ToString("N2");
				this.lblcorteanteriorsaldo.Text = "$ " + (num13 + num31 + num32 + num33 + num28 - num27 - num26 + num34).ToString("N2");
				this.lblcorteanteriorefectivofinal.Text = "$ " + (num13 + num28 - num27 - num26 + num34).ToString("N2");
				this.lblcortefondoinicialanterior.Text = "$ " + num34.ToString("N2");
				bool checked7 = this.CheckBoxfondocaja.Checked;
				if (checked7)
				{
					this.lblfondoinicialnuevo.Text = "$ 0.00";
				}
				else
				{
					this.lblfondoinicialnuevo.Text = "$ " + num34.ToString("N2");
				}
				this.txtVales.Text = "$ " + num33.ToString("N2");
				this.txtdifvales.Text = "$ " + (num33 - num20).ToString("N2");
				double num35 = Conversions.ToDouble(this.txtdifvales.Text);
				this.lblcortenuevovales.Text = "$ " + num35.ToString("N2");
				this.txtVentasOtros.Text = "$ " + num32.ToString("N2");
				this.txtdifotros.Text = "$ " + (num32 - num19).ToString("N2");
				double num36 = Conversions.ToDouble(this.txtdifotros.Text);
				this.lblcortenuevotros.Text = "$ " + num36.ToString("N2");
				this.txtVentaTarjeta.Text = "$ " + num31.ToString("N2");
				this.txtDifTarjeta.Text = "$ " + (num31 - num18).ToString("N2");
				double num37 = Conversions.ToDouble(this.txtDifTarjeta.Text);
				this.lblcortetarjetanuevo.Text = "$ " + num37.ToString("N2");
				this.txtVentaFacturada.Text = "$ " + (num29 - num22).ToString("N2");
				this.txtventasinfacturar.Text = "$ " + (num16 - num29).ToString("N2");
				this.txtFacturaPUB.Text = "$ " + (num16 - num29).ToString("N2");
				this.txtDepositos.Text = "$ " + num28.ToString("N2");
				this.txtretirostotal.Text = "$ " + num27.ToString("N2");
				this.txtTotalPropinas.Text = "$ " + num26.ToString("N2");
				this.txtPropinasNuevo.Text = "$ " + (num26 - num21).ToString("N2");
				this.txtCuentasModificar.Text = num2.ToString();
				this.txtCuentasTotal.Text = num.ToString();
				this.txtImpAnterior.Text = "$ " + num11.ToString("N2");
				this.txtImpNuevo.Text = "$ " + (num11 - num16).ToString("N2");
				double num38 = num11 - num30;
				this.lblventasinfacturarcorte.Text = "$ " + num38.ToString("N2");
				this.lblfacturapub.Text = "$ " + num38.ToString("N2");
				double num39 = Conversions.ToDouble(this.txtImpNuevo.Text);
				this.txtVentaFacturada.Text = "$ " + (num29 - num22).ToString("N2");
				double num40 = Conversions.ToDouble(this.txtVentaFacturada.Text);
				this.txtFacturaPUB.Text = "$ " + (num39 - num40).ToString("N2");
				this.txtventasinfacturar.Text = "$ " + (num39 - num40).ToString("N2");
				this.txtEfectivoAnt.Text = "$ " + num13.ToString("N2");
				this.txtEfectivoFiscal.Text = "$ " + (num13 - num17).ToString("N2");
				double num41 = Conversions.ToDouble(this.txtEfectivoFiscal.Text);
				this.lblcorteefectivonuevo.Text = "$ " + num41.ToString("N2");
				this.txtDifImporte.Text = "$ " + num16.ToString("N2");
				this.txtDifPorcen.Text = "% " + (100.0 / Conversions.ToDouble(this.txtImpAnterior.Text) * Conversions.ToDouble(this.txtDifImporte.Text)).ToString("N2");
				this.txtObjetivo.Text = "$ " + num15.ToString("N2");
				double num42 = Conversions.ToDouble(this.lblpropinascortenuevo.Text);
				double num43 = Conversions.ToDouble(this.lblcortenuevoretiros.Text);
				double num44 = Conversions.ToDouble(this.lblcortenuevodepositos.Text);
				double num45 = Conversions.ToDouble(this.lblfondoinicialnuevo.Text);
				this.txtEfectivoCaja.Text = "$ " + (num41 - num42 - num43 + num44 + num45).ToString("N2");
				this.lblsaldofinarlcortenuevo.Text = "$ " + (num41 + num37 + num36 + num35 - num42 - num43 + num44 + num45).ToString("N2");
				this.lblEfectivonuevocorte.Text = "$ " + (num41 - num42 - num43 + num44 + num45).ToString("N2");
				this.DifPorcentajeSin = (100.0 / Conversions.ToDouble(this.txtImpAnterior.Text) * Conversions.ToDouble(this.txtDifImporte.Text)).ToString("N2");
				this.lblventafacturanew.Text = this.txtVentaFacturada.Text;
				this.lblventasinfacturarnew.Text = this.txtventasinfacturar.Text;
				this.lblfacturapubnew.Text = this.txtFacturaPUB.Text;
				bool flag131 = (Conversions.ToDouble(this.txtMinimo.Text) == 0.0) & (Conversions.ToDouble(this.txtDescto.Text) == 0.0);
				if (flag131)
				{
					this.dgvNotas.Columns[18].Visible = false;
				}
				else
				{
					bool flag132 = (Conversions.ToDouble(this.txtMinimo.Text) != 0.0) & (Conversions.ToDouble(this.txtDescto.Text) == 0.0);
					if (flag132)
					{
						this.dgvNotas.Columns[18].Visible = true;
					}
					else
					{
						bool flag133 = (Conversions.ToDouble(this.txtMinimo.Text) == 0.0) & (Conversions.ToDouble(this.txtDescto.Text) != 0.0);
						if (flag133)
						{
							this.dgvNotas.Columns[18].Visible = true;
						}
					}
				}
				try
				{
					foreach (object obj5 in ((IEnumerable)this.dgvNotas.Rows))
					{
						DataGridViewRow dataGridViewRow5 = (DataGridViewRow)obj5;
						bool flag134 = Operators.ConditionalCompareObjectEqual(dataGridViewRow5.Cells["Total Original"].Value, "0", false);
						if (flag134)
						{
							dataGridViewRow5.DefaultCellStyle.BackColor = Color.LightBlue;
						}
					}
				}
				finally
				{
					IEnumerator enumerator5 = default(IEnumerator);
					if (enumerator5 is IDisposable)
					{
						(enumerator5 as IDisposable).Dispose();
					}
				}
				bool flag135 = Conversions.ToDouble(this.txtCuentasModificar.Text) != 0.0;
				if (flag135)
				{
					this.btnAplicar.Enabled = true;
				}
				else
				{
					this.btnAplicar.Enabled = false;
				}
				bool flag136 = Operators.CompareString(this.txtCuentasTotal.Text, "0", false) == 0;
				if (flag136)
				{
					Interaction.MsgBox("No hay cuentas para modificar en le periodo seleccionado, intenta nuevamente con otro periodo o contacta a tu administrador del sistema!", MsgBoxStyle.OkOnly, null);
				}
				this.btnCorteZ.Enabled = true;
				this.dgvNotas.ClearSelection();
			}
			bool flag137 = Operators.CompareString(this.lblTipoArchivo.Text, "ARCHIVO FISCAL", false) == 0;
			if (flag137)
			{
				string text28 = this.cmbxSerie.Text;
				string text4 = "SELECT ac FROM H";
				SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text4);
				bool flag138 = sqlDataReader.Read();
				if (flag138)
				{
					string text5 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
					bool flag139 = Operators.CompareString(text5, "0", false) == 0;
					if (flag139)
					{
						bool flag140 = Operators.CompareString(text28, "Todas", false) == 0;
						if (flag140)
						{
							text4 = string.Concat(new string[]
							{
								"SELECT folio,numcheque,fecha,cancelado,facturado, \r\n                    folionotadeconsumo,impresiones,descuento,total,efectivo,\r\n                    tarjeta,vales,otros,notadeconsumo,propinafoliomovtocaja,propina,seriefolio,mesa from chequesf \r\n                    where idturno in (\r\n                    SELECT idturno FROM turnosf \r\n                    WHERE turnosf.apertura BETWEEN '",
								text,
								"' AND '",
								text2,
								"' AND \r\n                    cierre is not null and idempresa='",
								Tools.id_Empresa,
								"')\r\n                    and idempresa='",
								Tools.id_Empresa,
								"' order by seriefolio,numcheque asc"
							});
							sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
							this.iniciaGridFolio();
							bool hasRows27 = sqlDataReader.HasRows;
							if (hasRows27)
							{
								checked
								{
									while (sqlDataReader.Read())
									{
										bool flag141 = Operators.ConditionalCompareObjectLessEqual(this.iFolioInicial, 0, false);
										if (flag141)
										{
											this.iFolioInicial = RuntimeHelpers.GetObjectValue(sqlDataReader[0]);
											this.iNumChequeInicial = RuntimeHelpers.GetObjectValue(sqlDataReader[1]);
										}
										string text6 = Conversions.ToString(sqlDataReader[0]);
										int num3 = Conversions.ToInteger(sqlDataReader[1]);
										string text7 = Conversions.ToString(sqlDataReader[2]);
										bool flag142 = Operators.ConditionalCompareObjectEqual(sqlDataReader[3], true, false);
										string text8;
										if (flag142)
										{
											text8 = "Si";
										}
										else
										{
											text8 = "No";
										}
										bool flag143 = Operators.ConditionalCompareObjectEqual(sqlDataReader[4], true, false);
										string text9;
										if (flag143)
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
										double num4 = Conversions.ToDouble(sqlDataReader[8]);
										double num5 = Conversions.ToDouble(sqlDataReader[9]);
										double num6 = Conversions.ToDouble(sqlDataReader[10]);
										double num7 = Conversions.ToDouble(sqlDataReader[11]);
										double num8 = Conversions.ToDouble(sqlDataReader[12]);
										string text13 = Conversions.ToString(sqlDataReader[13]);
										string text14 = Conversions.ToString(sqlDataReader[14]);
										double num9 = Conversions.ToDouble(sqlDataReader[15]);
										string text15 = Conversions.ToString(sqlDataReader[16]);
										string text16 = Conversions.ToString(sqlDataReader[17]);
										bool flag144 = this.chkTarjCred.Checked & (num6 > 0.0);
										if (flag144)
										{
											flag10 = true;
										}
										bool flag145 = this.chkVales.Checked & (num7 > 0.0);
										if (flag145)
										{
											flag10 = true;
										}
										bool flag146 = this.chkFacturada.Checked & (Operators.CompareString(text9, "Si", false) == 0);
										if (flag146)
										{
											flag10 = true;
										}
										bool flag147 = this.chkOtros.Checked & (num8 > 0.0);
										if (flag147)
										{
											flag10 = true;
										}
										bool flag148 = this.chkEfectivo.Checked & (num5 > 0.0);
										if (flag148)
										{
											flag10 = true;
										}
										bool flag149 = this.chkCtasCortesia.Checked & (Operators.CompareString(text12, "100", false) == 0);
										if (flag149)
										{
											flag10 = true;
										}
										bool flag150 = this.chkNotaConsumo.Checked & (Operators.CompareString(text10, "0", false) != 0);
										if (flag150)
										{
											flag10 = true;
										}
										bool flag151 = !this.chkTarjCred.Checked & (num6 > 0.0);
										if (flag151)
										{
											flag10 = false;
										}
										bool flag152 = !this.chkVales.Checked & (num7 > 0.0);
										if (flag152)
										{
											flag10 = false;
										}
										bool flag153 = !this.chkFacturada.Checked & (Operators.CompareString(text9, "Si", false) == 0);
										if (flag153)
										{
											flag10 = false;
										}
										bool flag154 = !this.chkOtros.Checked & (num8 > 0.0);
										if (flag154)
										{
											flag10 = false;
										}
										bool flag155 = !this.chkEfectivo.Checked & (num5 > 0.0);
										if (flag155)
										{
											flag10 = false;
										}
										bool flag156 = !this.chkCtasCortesia.Checked & (Operators.CompareString(text12, "100", false) == 0);
										if (flag156)
										{
											flag10 = false;
										}
										bool flag157 = !this.chkNotaConsumo.Checked & (Operators.CompareString(text10, "0", false) != 0);
										if (flag157)
										{
											flag10 = false;
										}
										bool flag158 = this.chkReimpresas.Checked & (Conversions.ToDouble(text11) > 1.0);
										if (flag158)
										{
											flag10 = false;
										}
										bool flag159 = (this.CheckBoxCuentasCanceladas.Checked & (Operators.CompareString(text8, "Si", false) == 0)) | (num4 == 0.0);
										if (flag159)
										{
											flag10 = true;
										}
										bool flag160 = (!this.CheckBoxCuentasCanceladas.Checked & (Operators.CompareString(text8, "Si", false) == 0)) | (num4 == 0.0);
										if (flag160)
										{
											flag10 = false;
										}
										bool flag161 = Operators.CompareString(this.txtMinimo.Text, "", false) != 0;
										if (flag161)
										{
										}
				if (!this.chkNotaExclusiva.Checked || Operators.CompareString(text10, "0", false) != 0)
				{
					if (this.chkNotaExclusiva.Checked) { flag10 = true; }
										this.dgvNotas.Rows.Add(new object[]
										{
											text6, text15, num3, text10, text16, text7, text8, text9, text12, num4,
											"X", "X", num5, num6, num7, num8, text14, num9, flag10
										});
				}
										num++;
									}
									text4 = string.Concat(new string[]
									{
										"select Case when sum(total) Is NULL then 0 else sum(total) end from chequesf \r\n                                        where idturno in (\r\n                                        SELECT idturno FROM turnosf \r\n                                        WHERE turnosf.apertura BETWEEN '",
										text,
										"' AND '",
										text2,
										"' AND \r\n                                        cierre is not null and idempresa='",
										Tools.id_Empresa,
										"')\r\n                                        and idempresa='",
										Tools.id_Empresa,
										"' and cancelado='0'"
									});
									sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
									bool flag162 = sqlDataReader.Read();
									if (flag162)
									{
										num10 = Conversions.ToDouble(sqlDataReader[0]);
									}
								}
								num11 += num10;
								text4 = string.Concat(new string[]
								{
									"select Case when sum(efectivo) Is NULL then 0 else sum(efectivo) end from chequesf \r\n                                        where idturno in (\r\n                                        SELECT idturno FROM turnosf \r\n                                        WHERE turnosf.apertura BETWEEN '",
									text,
									"' AND '",
									text2,
									"' AND \r\n                                        cierre is not null and idempresa='",
									Tools.id_Empresa,
									"')\r\n                                        and idempresa='",
									Tools.id_Empresa,
									"' and cancelado='0'"
								});
								sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
								bool flag163 = sqlDataReader.Read();
								if (flag163)
								{
									num12 = Conversions.ToDouble(sqlDataReader[0]);
								}
								num13 += num12;
							}
							sqlDataReader.Close();
							this.iniciaGriSeriesFolios();
							text4 = "select distinct serie from folios order by serie asc";
							sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
							bool hasRows28 = sqlDataReader.HasRows;
							if (hasRows28)
							{
								while (sqlDataReader.Read())
								{
									string text29 = Conversions.ToString(sqlDataReader[0]);
									this.DataGridFoliosRenumerar.Rows.Add(new object[] { text29 });
								}
								sqlDataReader.Close();
							}
							try
							{
								foreach (object obj6 in ((IEnumerable)this.DataGridFoliosRenumerar.Rows))
								{
									DataGridViewRow dataGridViewRow6 = (DataGridViewRow)obj6;
									string text30 = Conversions.ToString(dataGridViewRow6.Cells["Serie"].Value);
									text4 = string.Concat(new string[]
									{
										"SELECT Top 1 Numcheque from chequesf \r\n                        where idturno in (\r\n                        SELECT idturno FROM turnosf \r\n                        WHERE turnosf.apertura < '",
										text,
										"' AND turnosf.procesadoweb='1' AND \r\n                        cierre is not null and idempresa='",
										Tools.id_Empresa,
										"')\r\n                        and idempresa='",
										Tools.id_Empresa,
										"' and seriefolio = '",
										text30,
										"' and Numcheque > 0  order by numcheque DESC"
									});
									sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
									bool hasRows29 = sqlDataReader.HasRows;
									if (hasRows29)
									{
										while (sqlDataReader.Read())
										{
											double num46 = Conversions.ToDouble(sqlDataReader[0]);
											num46 += 1.0;
											dataGridViewRow6.Cells["Folio"].Value = num46;
										}
									}
								}
							}
							finally
							{
								IEnumerator enumerator6 = default(IEnumerator);
								if (enumerator6 is IDisposable)
								{
									(enumerator6 as IDisposable).Dispose();
								}
							}
						}
						bool flag164 = Operators.CompareString(text28, "Todas", false) != 0;
						if (flag164)
						{
							text4 = string.Concat(new string[]
							{
								"SELECT folio,numcheque,fecha,cancelado,facturado, \r\n                    folionotadeconsumo,impresiones,descuento,total,efectivo,\r\n                    tarjeta,vales,otros,notadeconsumo,propinafoliomovtocaja,propina,seriefolio,mesa from chequesf \r\n                    where idturno in (\r\n                    SELECT idturno FROM turnosf \r\n                    WHERE turnosf.apertura BETWEEN '",
								text,
								"' AND '",
								text2,
								"' AND \r\n                    cierre is not null and idempresa='",
								Tools.id_Empresa,
								"')\r\n                    and idempresa='",
								Tools.id_Empresa,
								"' and seriefolio = '",
								text28,
								"'  order by seriefolio,numcheque asc"
							});
							sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
							this.iniciaGridFolio();
							bool hasRows30 = sqlDataReader.HasRows;
							if (hasRows30)
							{
								checked
								{
									while (sqlDataReader.Read())
									{
										bool flag165 = Operators.ConditionalCompareObjectLessEqual(this.iFolioInicial, 0, false);
										if (flag165)
										{
											this.iFolioInicial = RuntimeHelpers.GetObjectValue(sqlDataReader[0]);
											this.iNumChequeInicial = RuntimeHelpers.GetObjectValue(sqlDataReader[1]);
										}
										string text6 = Conversions.ToString(sqlDataReader[0]);
										int num3 = Conversions.ToInteger(sqlDataReader[1]);
										string text7 = Conversions.ToString(sqlDataReader[2]);
										bool flag166 = Operators.ConditionalCompareObjectEqual(sqlDataReader[3], true, false);
										string text8;
										if (flag166)
										{
											text8 = "Si";
										}
										else
										{
											text8 = "No";
										}
										bool flag167 = Operators.ConditionalCompareObjectEqual(sqlDataReader[4], true, false);
										string text9;
										if (flag167)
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
										double num4 = Conversions.ToDouble(sqlDataReader[8]);
										double num5 = Conversions.ToDouble(sqlDataReader[9]);
										double num6 = Conversions.ToDouble(sqlDataReader[10]);
										double num7 = Conversions.ToDouble(sqlDataReader[11]);
										double num8 = Conversions.ToDouble(sqlDataReader[12]);
										string text13 = Conversions.ToString(sqlDataReader[13]);
										string text14 = Conversions.ToString(sqlDataReader[14]);
										double num9 = Conversions.ToDouble(sqlDataReader[15]);
										string text15 = Conversions.ToString(sqlDataReader[16]);
										string text16 = Conversions.ToString(sqlDataReader[17]);
										bool flag168 = this.chkTarjCred.Checked & (num6 > 0.0);
										if (flag168)
										{
											flag10 = true;
										}
										bool flag169 = this.chkVales.Checked & (num7 > 0.0);
										if (flag169)
										{
											flag10 = true;
										}
										bool flag170 = this.chkFacturada.Checked & (Operators.CompareString(text9, "Si", false) == 0);
										if (flag170)
										{
											flag10 = true;
										}
										bool flag171 = this.chkOtros.Checked & (num8 > 0.0);
										if (flag171)
										{
											flag10 = true;
										}
										bool flag172 = this.chkEfectivo.Checked & (num5 > 0.0);
										if (flag172)
										{
											flag10 = true;
										}
										bool flag173 = this.chkCtasCortesia.Checked & (Operators.CompareString(text12, "100", false) == 0);
										if (flag173)
										{
											flag10 = true;
										}
										bool flag174 = this.chkNotaConsumo.Checked & (Operators.CompareString(text10, "0", false) != 0);
										if (flag174)
										{
											flag10 = true;
										}
										bool flag175 = !this.chkTarjCred.Checked & (num6 > 0.0);
										if (flag175)
										{
											flag10 = false;
										}
										bool flag176 = !this.chkVales.Checked & (num7 > 0.0);
										if (flag176)
										{
											flag10 = false;
										}
										bool flag177 = !this.chkFacturada.Checked & (Operators.CompareString(text9, "Si", false) == 0);
										if (flag177)
										{
											flag10 = false;
										}
										bool flag178 = !this.chkOtros.Checked & (num8 > 0.0);
										if (flag178)
										{
											flag10 = false;
										}
										bool flag179 = !this.chkEfectivo.Checked & (num5 > 0.0);
										if (flag179)
										{
											flag10 = false;
										}
										bool flag180 = !this.chkCtasCortesia.Checked & (Operators.CompareString(text12, "100", false) == 0);
										if (flag180)
										{
											flag10 = false;
										}
										bool flag181 = !this.chkNotaConsumo.Checked & (Operators.CompareString(text10, "0", false) != 0);
										if (flag181)
										{
											flag10 = false;
										}
										bool flag182 = this.chkReimpresas.Checked & (Conversions.ToDouble(text11) > 1.0);
										if (flag182)
										{
											flag10 = false;
										}
										bool flag183 = (this.CheckBoxCuentasCanceladas.Checked & (Operators.CompareString(text8, "Si", false) == 0)) | (num4 == 0.0);
										if (flag183)
										{
											flag10 = true;
										}
										bool flag184 = (!this.CheckBoxCuentasCanceladas.Checked & (Operators.CompareString(text8, "Si", false) == 0)) | (num4 == 0.0);
										if (flag184)
										{
											flag10 = false;
										}
										bool flag185 = Operators.CompareString(this.txtMinimo.Text, "", false) != 0;
										if (flag185)
										{
										}
				if (!this.chkNotaExclusiva.Checked || Operators.CompareString(text10, "0", false) != 0)
				{
					if (this.chkNotaExclusiva.Checked) { flag10 = true; }
										this.dgvNotas.Rows.Add(new object[]
										{
											text6, text15, num3, text10, text16, text7, text8, text9, text12, num4,
											"X", "X", num5, num6, num7, num8, text14, num9, flag10
										});
				}
										num++;
									}
									text4 = string.Concat(new string[]
									{
										"select Case when sum(total) Is NULL then 0 else sum(total) end from chequesf \r\n                                        where idturno in (\r\n                                        SELECT idturno FROM turnosf \r\n                                        WHERE turnosf.apertura BETWEEN '",
										text,
										"' AND '",
										text2,
										"' AND \r\n                                        cierre is not null and idempresa='",
										Tools.id_Empresa,
										"')\r\n                                        and idempresa='",
										Tools.id_Empresa,
										"' and cancelado='0' and seriefolio = '",
										text28,
										"'"
									});
									sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
									bool flag186 = sqlDataReader.Read();
									if (flag186)
									{
										num10 = Conversions.ToDouble(sqlDataReader[0]);
									}
								}
								num11 += num10;
								text4 = string.Concat(new string[]
								{
									"select Case when sum(efectivo) Is NULL then 0 else sum(efectivo) end from chequesf \r\n                                        where idturno in (\r\n                                        SELECT idturno FROM turnosf \r\n                                        WHERE turnosf.apertura BETWEEN '",
									text,
									"' AND '",
									text2,
									"' AND \r\n                                        cierre is not null and idempresa='",
									Tools.id_Empresa,
									"')\r\n                                        and idempresa='",
									Tools.id_Empresa,
									"' and cancelado='0' and seriefolio = '",
									text28,
									"'"
								});
								sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
								bool flag187 = sqlDataReader.Read();
								if (flag187)
								{
									num12 = Conversions.ToDouble(sqlDataReader[0]);
								}
								num13 += num12;
							}
							sqlDataReader.Close();
						}
					}
					bool flag188 = Operators.CompareString(text5, "1", false) == 0;
					if (flag188)
					{
						bool flag189 = Operators.CompareString(text28, "Todas", false) == 0;
						if (flag189)
						{
							text4 = string.Concat(new string[]
							{
								"SELECT folio,numcheque,fecha,cancelado,facturado, \r\n                    folionotadeconsumo,impresiones,descuento,total,efectivo,\r\n                    tarjeta,vales,otros,notadeconsumo,propinafoliomovtocaja,propina,seriefolio,mesa from chequesf \r\n                    where idturno in (\r\n                    SELECT idturno FROM turnosf \r\n                    WHERE turnosf.apertura BETWEEN '",
								text,
								"' AND '",
								text2,
								"' AND \r\n                    cierre is not null and idempresa='",
								Tools.id_Empresa,
								"')\r\n                    and idempresa='",
								Tools.id_Empresa,
								"' order by newid()"
							});
							sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
							this.iniciaGridFolio();
							bool hasRows31 = sqlDataReader.HasRows;
							if (hasRows31)
							{
								checked
								{
									while (sqlDataReader.Read())
									{
										bool flag190 = Operators.ConditionalCompareObjectLessEqual(this.iFolioInicial, 0, false);
										if (flag190)
										{
											this.iFolioInicial = RuntimeHelpers.GetObjectValue(sqlDataReader[0]);
											this.iNumChequeInicial = RuntimeHelpers.GetObjectValue(sqlDataReader[1]);
										}
										string text6 = Conversions.ToString(sqlDataReader[0]);
										int num3 = Conversions.ToInteger(sqlDataReader[1]);
										string text7 = Conversions.ToString(sqlDataReader[2]);
										bool flag191 = Operators.ConditionalCompareObjectEqual(sqlDataReader[3], true, false);
										string text8;
										if (flag191)
										{
											text8 = "Si";
										}
										else
										{
											text8 = "No";
										}
										bool flag192 = Operators.ConditionalCompareObjectEqual(sqlDataReader[4], true, false);
										string text9;
										if (flag192)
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
										double num4 = Conversions.ToDouble(sqlDataReader[8]);
										double num5 = Conversions.ToDouble(sqlDataReader[9]);
										double num6 = Conversions.ToDouble(sqlDataReader[10]);
										double num7 = Conversions.ToDouble(sqlDataReader[11]);
										double num8 = Conversions.ToDouble(sqlDataReader[12]);
										string text13 = Conversions.ToString(sqlDataReader[13]);
										string text14 = Conversions.ToString(sqlDataReader[14]);
										double num9 = Conversions.ToDouble(sqlDataReader[15]);
										string text15 = Conversions.ToString(sqlDataReader[16]);
										string text16 = Conversions.ToString(sqlDataReader[17]);
										bool flag193 = this.chkTarjCred.Checked & (num6 > 0.0);
										if (flag193)
										{
											flag10 = true;
										}
										bool flag194 = this.chkVales.Checked & (num7 > 0.0);
										if (flag194)
										{
											flag10 = true;
										}
										bool flag195 = this.chkFacturada.Checked & (Operators.CompareString(text9, "Si", false) == 0);
										if (flag195)
										{
											flag10 = true;
										}
										bool flag196 = this.chkOtros.Checked & (num8 > 0.0);
										if (flag196)
										{
											flag10 = true;
										}
										bool flag197 = this.chkEfectivo.Checked & (num5 > 0.0);
										if (flag197)
										{
											flag10 = true;
										}
										bool flag198 = this.chkCtasCortesia.Checked & (Operators.CompareString(text12, "100", false) == 0);
										if (flag198)
										{
											flag10 = true;
										}
										bool flag199 = this.chkNotaConsumo.Checked & (Operators.CompareString(text10, "0", false) != 0);
										if (flag199)
										{
											flag10 = true;
										}
										bool flag200 = (this.CheckBoxCuentasCanceladas.Checked & (Operators.CompareString(text8, "Si", false) == 0)) | (num4 == 0.0);
										if (flag200)
										{
											flag10 = true;
										}
										bool flag201 = !this.chkTarjCred.Checked & (num6 > 0.0);
										if (flag201)
										{
											flag10 = false;
										}
										bool flag202 = !this.chkVales.Checked & (num7 > 0.0);
										if (flag202)
										{
											flag10 = false;
										}
										bool flag203 = !this.chkFacturada.Checked & (Operators.CompareString(text9, "Si", false) == 0);
										if (flag203)
										{
											flag10 = false;
										}
										bool flag204 = !this.chkOtros.Checked & (num8 > 0.0);
										if (flag204)
										{
											flag10 = false;
										}
										bool flag205 = !this.chkEfectivo.Checked & (num5 > 0.0);
										if (flag205)
										{
											flag10 = false;
										}
										bool flag206 = !this.chkCtasCortesia.Checked & (Operators.CompareString(text12, "100", false) == 0);
										if (flag206)
										{
											flag10 = false;
										}
										bool flag207 = !this.chkNotaConsumo.Checked & (Operators.CompareString(text10, "0", false) != 0);
										if (flag207)
										{
											flag10 = false;
										}
										bool flag208 = this.chkReimpresas.Checked & (Conversions.ToDouble(text11) > 1.0);
										if (flag208)
										{
											flag10 = false;
										}
										bool flag209 = (!this.CheckBoxCuentasCanceladas.Checked & (Operators.CompareString(text8, "Si", false) == 0)) | (num4 == 0.0);
										if (flag209)
										{
											flag10 = false;
										}
										bool flag210 = Operators.CompareString(this.txtMinimo.Text, "", false) != 0;
										if (flag210)
										{
										}
				if (!this.chkNotaExclusiva.Checked || Operators.CompareString(text10, "0", false) != 0)
				{
					if (this.chkNotaExclusiva.Checked) { flag10 = true; }
										this.dgvNotas.Rows.Add(new object[]
										{
											text6, text15, num3, text10, text16, text7, text8, text9, text12, num4,
											"X", "X", num5, num6, num7, num8, text14, num9, flag10
										});
				}
										num++;
									}
									text4 = string.Concat(new string[]
									{
										"select Case when sum(total) Is NULL then 0 else sum(total) end from chequesf \r\n                                        where idturno in (\r\n                                        SELECT idturno FROM turnosf\r\n                                        WHERE turnosf.apertura BETWEEN '",
										text,
										"' AND '",
										text2,
										"' AND \r\n                                        cierre is not null and idempresa='",
										Tools.id_Empresa,
										"')\r\n                                        and idempresa='",
										Tools.id_Empresa,
										"' and cancelado='0'"
									});
									sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
									bool flag211 = sqlDataReader.Read();
									if (flag211)
									{
										num10 = Conversions.ToDouble(sqlDataReader[0]);
									}
								}
								num11 += num10;
								text4 = string.Concat(new string[]
								{
									"select Case when sum(efectivo) Is NULL then 0 else sum(efectivo) end from chequesf \r\n                                        where idturno in (\r\n                                        SELECT idturno FROM turnosf \r\n                                        WHERE turnosf.apertura BETWEEN '",
									text,
									"' AND '",
									text2,
									"' AND \r\n                                        cierre is not null and idempresa='",
									Tools.id_Empresa,
									"')\r\n                                        and idempresa='",
									Tools.id_Empresa,
									"' and cancelado='0'"
								});
								sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
								bool flag212 = sqlDataReader.Read();
								if (flag212)
								{
									num12 = Conversions.ToDouble(sqlDataReader[0]);
								}
								num13 += num12;
							}
							sqlDataReader.Close();
							this.iniciaGriSeriesFolios();
							text4 = "select distinct serie from folios order by serie asc";
							sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
							bool hasRows32 = sqlDataReader.HasRows;
							if (hasRows32)
							{
								while (sqlDataReader.Read())
								{
									string text31 = Conversions.ToString(sqlDataReader[0]);
									this.DataGridFoliosRenumerar.Rows.Add(new object[] { text31 });
								}
								sqlDataReader.Close();
							}
							try
							{
								foreach (object obj7 in ((IEnumerable)this.DataGridFoliosRenumerar.Rows))
								{
									DataGridViewRow dataGridViewRow7 = (DataGridViewRow)obj7;
									string text32 = Conversions.ToString(dataGridViewRow7.Cells["Serie"].Value);
									text4 = string.Concat(new string[]
									{
										"SELECT Top 1 Numcheque from chequesf \r\n                    where idturno in (\r\n                    SELECT idturno FROM turnosf \r\n                    WHERE turnosf.apertura < '",
										text,
										"'  AND turnosf.procesadoweb = '1' AND  \r\n                    cierre is not null and idempresa='",
										Tools.id_Empresa,
										"')\r\n                    and idempresa='",
										Tools.id_Empresa,
										"' and seriefolio = '",
										text32,
										"' AND NUMCHEQUE > 0  order by seriefolio,numcheque desc"
									});
									sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
									bool hasRows33 = sqlDataReader.HasRows;
									if (hasRows33)
									{
										while (sqlDataReader.Read())
										{
											double num47 = Conversions.ToDouble(sqlDataReader[0]);
											num47 += 1.0;
											dataGridViewRow7.Cells["Folio"].Value = num47;
										}
									}
								}
							}
							finally
							{
								IEnumerator enumerator7 = default(IEnumerator);
								if (enumerator7 is IDisposable)
								{
									(enumerator7 as IDisposable).Dispose();
								}
							}
						}
						bool flag213 = Operators.CompareString(text28, "Todas", false) != 0;
						if (flag213)
						{
							text4 = string.Concat(new string[]
							{
								"SELECT folio,numcheque,fecha,cancelado,facturado, \r\n                    folionotadeconsumo,impresiones,descuento,total,efectivo,\r\n                    tarjeta,vales,otros,notadeconsumo,propinafoliomovtocaja,propina,seriefolio,mesa from chequesf \r\n                    where idturno in (\r\n                    SELECT idturno FROM turnosf \r\n                    WHERE turnosf.apertura BETWEEN '",
								text,
								"' AND '",
								text2,
								"' AND \r\n                    cierre is not null and idempresa='",
								Tools.id_Empresa,
								"')\r\n                    and idempresa='",
								Tools.id_Empresa,
								"' and seriefolio = '",
								text28,
								"'  order by newid()"
							});
							sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
							this.iniciaGridFolio();
							bool hasRows34 = sqlDataReader.HasRows;
							if (hasRows34)
							{
								checked
								{
									while (sqlDataReader.Read())
									{
										bool flag214 = Operators.ConditionalCompareObjectLessEqual(this.iFolioInicial, 0, false);
										if (flag214)
										{
											this.iFolioInicial = RuntimeHelpers.GetObjectValue(sqlDataReader[0]);
											this.iNumChequeInicial = RuntimeHelpers.GetObjectValue(sqlDataReader[1]);
										}
										string text6 = Conversions.ToString(sqlDataReader[0]);
										int num3 = Conversions.ToInteger(sqlDataReader[1]);
										string text7 = Conversions.ToString(sqlDataReader[2]);
										bool flag215 = Operators.ConditionalCompareObjectEqual(sqlDataReader[3], true, false);
										string text8;
										if (flag215)
										{
											text8 = "Si";
										}
										else
										{
											text8 = "No";
										}
										bool flag216 = Operators.ConditionalCompareObjectEqual(sqlDataReader[4], true, false);
										string text9;
										if (flag216)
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
										double num4 = Conversions.ToDouble(sqlDataReader[8]);
										double num5 = Conversions.ToDouble(sqlDataReader[9]);
										double num6 = Conversions.ToDouble(sqlDataReader[10]);
										double num7 = Conversions.ToDouble(sqlDataReader[11]);
										double num8 = Conversions.ToDouble(sqlDataReader[12]);
										string text13 = Conversions.ToString(sqlDataReader[13]);
										string text14 = Conversions.ToString(sqlDataReader[14]);
										double num9 = Conversions.ToDouble(sqlDataReader[15]);
										string text15 = Conversions.ToString(sqlDataReader[16]);
										string text16 = Conversions.ToString(sqlDataReader[17]);
										bool flag217 = this.chkTarjCred.Checked & (num6 > 0.0);
										if (flag217)
										{
											flag10 = true;
										}
										bool flag218 = this.chkVales.Checked & (num7 > 0.0);
										if (flag218)
										{
											flag10 = true;
										}
										bool flag219 = this.chkFacturada.Checked & (Operators.CompareString(text9, "Si", false) == 0);
										if (flag219)
										{
											flag10 = true;
										}
										bool flag220 = this.chkOtros.Checked & (num8 > 0.0);
										if (flag220)
										{
											flag10 = true;
										}
										bool flag221 = this.chkEfectivo.Checked & (num5 > 0.0);
										if (flag221)
										{
											flag10 = true;
										}
										bool flag222 = this.chkCtasCortesia.Checked & (Operators.CompareString(text12, "100", false) == 0);
										if (flag222)
										{
											flag10 = true;
										}
										bool flag223 = this.chkNotaConsumo.Checked & (Operators.CompareString(text10, "0", false) != 0);
										if (flag223)
										{
											flag10 = true;
										}
										bool flag224 = !this.chkTarjCred.Checked & (num6 > 0.0);
										if (flag224)
										{
											flag10 = false;
										}
										bool flag225 = !this.chkVales.Checked & (num7 > 0.0);
										if (flag225)
										{
											flag10 = false;
										}
										bool flag226 = !this.chkFacturada.Checked & (Operators.CompareString(text9, "Si", false) == 0);
										if (flag226)
										{
											flag10 = false;
										}
										bool flag227 = !this.chkOtros.Checked & (num8 > 0.0);
										if (flag227)
										{
											flag10 = false;
										}
										bool flag228 = !this.chkEfectivo.Checked & (num5 > 0.0);
										if (flag228)
										{
											flag10 = false;
										}
										bool flag229 = !this.chkCtasCortesia.Checked & (Operators.CompareString(text12, "100", false) == 0);
										if (flag229)
										{
											flag10 = false;
										}
										bool flag230 = !this.chkNotaConsumo.Checked & (Operators.CompareString(text10, "0", false) != 0);
										if (flag230)
										{
											flag10 = false;
										}
										bool flag231 = this.chkReimpresas.Checked & (Conversions.ToDouble(text11) > 1.0);
										if (flag231)
										{
											flag10 = false;
										}
										bool flag232 = (this.CheckBoxCuentasCanceladas.Checked & (Operators.CompareString(text8, "Si", false) == 0)) | (num4 == 0.0);
										if (flag232)
										{
											flag10 = true;
										}
										bool flag233 = (!this.CheckBoxCuentasCanceladas.Checked & (Operators.CompareString(text8, "Si", false) == 0)) | (num4 == 0.0);
										if (flag233)
										{
											flag10 = false;
										}
										bool flag234 = Operators.CompareString(this.txtMinimo.Text, "", false) != 0;
										if (flag234)
										{
										}
				if (!this.chkNotaExclusiva.Checked || Operators.CompareString(text10, "0", false) != 0)
				{
					if (this.chkNotaExclusiva.Checked) { flag10 = true; }
										this.dgvNotas.Rows.Add(new object[]
										{
											text6, text15, num3, text10, text16, text7, text8, text9, text12, num4,
											"X", "X", num5, num6, num7, num8, text14, num9, flag10
										});
				}
										num++;
									}
									text4 = string.Concat(new string[]
									{
										"select Case when sum(total) Is NULL then 0 else sum(total) end from chequesf \r\n                                        where idturno in (\r\n                                        SELECT idturno FROM turnosf \r\n                                        WHERE turnosf.apertura BETWEEN '",
										text,
										"' AND '",
										text2,
										"' AND \r\n                                        cierre is not null and idempresa='",
										Tools.id_Empresa,
										"')\r\n                                        and idempresa='",
										Tools.id_Empresa,
										"' and cancelado='0' and seriefolio = '",
										text28,
										"'"
									});
									sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
									bool flag235 = sqlDataReader.Read();
									if (flag235)
									{
										num10 = Conversions.ToDouble(sqlDataReader[0]);
									}
								}
								num11 += num10;
								text4 = string.Concat(new string[]
								{
									"select Case when sum(efectivo) Is NULL then 0 else sum(efectivo) end from chequesf \r\n                                        where idturno in (\r\n                                        SELECT idturno FROM turnosf \r\n                                        WHERE turnosf.apertura BETWEEN '",
									text,
									"' AND '",
									text2,
									"' AND \r\n                                        cierre is not null and idempresa='",
									Tools.id_Empresa,
									"')\r\n                                        and idempresa='",
									Tools.id_Empresa,
									"' and cancelado='0' and seriefolio = '",
									text28,
									"'"
								});
								sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
								bool flag236 = sqlDataReader.Read();
								if (flag236)
								{
									num12 = Conversions.ToDouble(sqlDataReader[0]);
								}
								num13 += num12;
							}
							sqlDataReader.Close();
						}
					}
				}
				SqlQuery sqlQuery4 = new SqlQuery();
				bool flag237 = Operators.CompareString(text28, "Todas", false) == 0;
				if (flag237)
				{
					string text33 = string.Concat(new string[]
					{
						"Select Top 1 Numcheque from chequesf \r\n                    where idturno in (\r\n                    Select  idturno FROM turnosf \r\n                    WHERE turnosf.apertura < '",
						text,
						"'  AND turnosf.procesadoweb = '1' AND  \r\n                    cierre Is Not null And idempresa ='",
						Tools.id_Empresa,
						"')\r\n                    And idempresa ='",
						Tools.id_Empresa,
						"'  AND Numcheque > 0 order by numcheque asc"
					});
					SqlDataReader sqlDataReader3 = (SqlDataReader)sqlQuery4.execReader(text33);
					bool hasRows35 = sqlDataReader3.HasRows;
					if (hasRows35)
					{
						while (sqlDataReader3.Read())
						{
							double num48 = Conversions.ToDouble(sqlDataReader3[0]);
							num48 += 1.0;
							string text34 = text28;
							SqlQuery sqlQuery5 = new SqlQuery();
							string text35 = string.Concat(new string[]
							{
								"Update H set f = '",
								Tools.Encriptar(num48.ToString().Trim()),
								"' , al='",
								Tools.Encriptar(text34.ToString().Trim()),
								"'"
							});
							sqlQuery_Conn.execQuery_conn(text35);
						}
					}
					sqlDataReader3.Close();
				}
				bool flag238 = Operators.CompareString(text28, "Todas", false) != 0;
				if (flag238)
				{
					string text33 = string.Concat(new string[]
					{
						"Select Top 1 Numcheque from chequesf \r\n                    where idturno in (\r\n                    Select  idturno FROM turnosf \r\n                    WHERE turnosf.apertura < '",
						text,
						"'  AND turnosf.procesadoweb = '1' AND  \r\n                    cierre is not null and idempresa='",
						Tools.id_Empresa,
						"')\r\n                    and idempresa='",
						Tools.id_Empresa,
						"' and seriefolio = '",
						text28,
						"'  and Numcheque > 0   order by seriefolio,numcheque asc"
					});
					SqlDataReader sqlDataReader3 = (SqlDataReader)sqlQuery4.execReader(text33);
					bool hasRows36 = sqlDataReader3.HasRows;
					if (hasRows36)
					{
						while (sqlDataReader3.Read())
						{
							double num48 = Conversions.ToDouble(sqlDataReader3[0]);
							num48 += 1.0;
							string text34 = text28;
							string text36 = string.Concat(new string[]
							{
								"Update H set f = '",
								Tools.Encriptar(num48.ToString().Trim()),
								"' , al='",
								Tools.Encriptar(text34.ToString().Trim()),
								"'"
							});
							sqlQuery_Conn.execQuery_conn(text36);
						}
					}
					sqlDataReader3.Close();
				}
				double num49 = Conversions.ToDouble(this.txtMinimo.Text);
				bool flag239 = Conversions.ToDouble(this.txtMinimo.Text) != 0.0;
				double num50 = default(double);
				if (flag239)
				{
					num15 = num11 - (num11 - num49);
					try
					{
						foreach (object obj8 in ((IEnumerable)this.dgvNotas.Rows))
						{
							DataGridViewRow dataGridViewRow8 = (DataGridViewRow)obj8;
							bool flag240 = num15 > num11 - num16 && flag;
							if (flag240)
							{
								flag = false;
							}
							bool flag241 = Conversions.ToBoolean(Operators.AndObject(Operators.CompareObjectEqual(dataGridViewRow8.Cells["Eliminar"].Value, true, false), flag));
							if (flag241)
							{
								dataGridViewRow8.DefaultCellStyle.BackColor = Color.Red;
								dataGridViewRow8.DefaultCellStyle.Font = new Font("Microsoft Sans Serif", 8f, FontStyle.Bold);
								num16 += Conversions.ToDouble(dataGridViewRow8.Cells["Total Original"].Value);
								num17 += Conversions.ToDouble(dataGridViewRow8.Cells["Efectivo"].Value);
								num18 += Conversions.ToDouble(dataGridViewRow8.Cells["Tarjeta"].Value);
								num19 += Conversions.ToDouble(dataGridViewRow8.Cells["Otros"].Value);
								num20 += Conversions.ToDouble(dataGridViewRow8.Cells["Vales"].Value);
								num50 += Conversions.ToDouble(dataGridViewRow8.Cells["Propina"].Value);
								bool flag242 = Conversions.ToBoolean(Operators.AndObject(Operators.CompareObjectEqual(dataGridViewRow8.Cells["Facturado"].Value, "Si", false), Operators.CompareObjectEqual(dataGridViewRow8.Cells["Cancel."].Value, "No", false)));
								if (flag242)
								{
									num22 += Conversions.ToDouble(dataGridViewRow8.Cells["Total Original"].Value);
								}
								bool flag243 = Operators.ConditionalCompareObjectEqual(dataGridViewRow8.Cells["Cancel."].Value, "Si", false);
								if (flag243)
								{
									num16 -= Conversions.ToDouble(dataGridViewRow8.Cells["Total Original"].Value);
									num17 -= Conversions.ToDouble(dataGridViewRow8.Cells["Efectivo"].Value);
									num18 -= Conversions.ToDouble(dataGridViewRow8.Cells["Tarjeta"].Value);
									num19 -= Conversions.ToDouble(dataGridViewRow8.Cells["Otros"].Value);
									num20 -= Conversions.ToDouble(dataGridViewRow8.Cells["Vales"].Value);
									num50 -= Conversions.ToDouble(dataGridViewRow8.Cells["Propina"].Value);
								}
								checked
								{
									num2++;
								}
							}
							else
							{
								dataGridViewRow8.DefaultCellStyle.BackColor = Color.White;
								dataGridViewRow8.Cells["Eliminar"].Value = false;
							}
							bool checked8 = this.CheckBoxCuentasCanceladas.Checked;
							checked
							{
								if (checked8)
								{
									bool flag244 = Operators.ConditionalCompareObjectEqual(dataGridViewRow8.Cells["Cancel."].Value, "Si", false);
									if (flag244)
									{
										dataGridViewRow8.Cells["Eliminar"].Value = true;
										dataGridViewRow8.DefaultCellStyle.BackColor = Color.Red;
										dataGridViewRow8.DefaultCellStyle.Font = new Font("Microsoft Sans Serif", 8f, FontStyle.Bold);
										num2++;
									}
								}
								bool checked9 = this.chkCtasCortesia.Checked;
								if (checked9)
								{
									bool flag245 = Operators.ConditionalCompareObjectEqual(dataGridViewRow8.Cells["Total Original"].Value, 0, false);
									if (flag245)
									{
										dataGridViewRow8.Cells["Eliminar"].Value = true;
										dataGridViewRow8.DefaultCellStyle.BackColor = Color.Red;
										dataGridViewRow8.DefaultCellStyle.Font = new Font("Microsoft Sans Serif", 8f, FontStyle.Bold);
										num2++;
									}
								}
							}
						}
					}
					finally
					{
						IEnumerator enumerator8 = default(IEnumerator);
						if (enumerator8 is IDisposable)
						{
							(enumerator8 as IDisposable).Dispose();
						}
					}
				}
				bool flag246 = Conversions.ToDouble(this.txtDescto.Text) > 0.0;
				if (flag246)
				{
					num15 = num11 - num11 * (Conversions.ToDouble(this.txtDescto.Text) / 100.0);
					try
					{
						foreach (object obj9 in ((IEnumerable)this.dgvNotas.Rows))
						{
							DataGridViewRow dataGridViewRow9 = (DataGridViewRow)obj9;
							bool flag247 = num15 > num11 - num16 && flag;
							if (flag247)
							{
								flag = false;
							}
							bool flag248 = Conversions.ToBoolean(Operators.AndObject(Operators.CompareObjectEqual(dataGridViewRow9.Cells["Eliminar"].Value, true, false), flag));
							if (flag248)
							{
								dataGridViewRow9.DefaultCellStyle.BackColor = Color.Red;
								dataGridViewRow9.DefaultCellStyle.Font = new Font("Microsoft Sans Serif", 8f, FontStyle.Bold);
								num16 += Conversions.ToDouble(dataGridViewRow9.Cells["Total Original"].Value);
								num17 += Conversions.ToDouble(dataGridViewRow9.Cells["Efectivo"].Value);
								num18 += Conversions.ToDouble(dataGridViewRow9.Cells["Tarjeta"].Value);
								num19 += Conversions.ToDouble(dataGridViewRow9.Cells["Otros"].Value);
								num20 += Conversions.ToDouble(dataGridViewRow9.Cells["Vales"].Value);
								num50 += Conversions.ToDouble(dataGridViewRow9.Cells["Propina"].Value);
								bool flag249 = Conversions.ToBoolean(Operators.AndObject(Operators.CompareObjectEqual(dataGridViewRow9.Cells["Facturado"].Value, "Si", false), Operators.CompareObjectEqual(dataGridViewRow9.Cells["Cancel."].Value, "No", false)));
								if (flag249)
								{
									num22 += Conversions.ToDouble(dataGridViewRow9.Cells["Total Original"].Value);
								}
								bool flag250 = Operators.ConditionalCompareObjectEqual(dataGridViewRow9.Cells["Cancel."].Value, "Si", false);
								if (flag250)
								{
									num16 -= Conversions.ToDouble(dataGridViewRow9.Cells["Total Original"].Value);
									num17 -= Conversions.ToDouble(dataGridViewRow9.Cells["Efectivo"].Value);
									num18 -= Conversions.ToDouble(dataGridViewRow9.Cells["Tarjeta"].Value);
									num19 -= Conversions.ToDouble(dataGridViewRow9.Cells["Otros"].Value);
									num20 -= Conversions.ToDouble(dataGridViewRow9.Cells["Vales"].Value);
									num50 -= Conversions.ToDouble(dataGridViewRow9.Cells["Propina"].Value);
								}
								checked
								{
									num2++;
								}
							}
							else
							{
								dataGridViewRow9.DefaultCellStyle.BackColor = Color.White;
								dataGridViewRow9.Cells["Eliminar"].Value = false;
							}
							bool checked10 = this.CheckBoxCuentasCanceladas.Checked;
							checked
							{
								if (checked10)
								{
									bool flag251 = Operators.ConditionalCompareObjectEqual(dataGridViewRow9.Cells["Cancel."].Value, "Si", false);
									if (flag251)
									{
										dataGridViewRow9.Cells["Eliminar"].Value = true;
										dataGridViewRow9.DefaultCellStyle.BackColor = Color.Red;
										dataGridViewRow9.DefaultCellStyle.Font = new Font("Microsoft Sans Serif", 8f, FontStyle.Bold);
										num2++;
									}
								}
								bool checked11 = this.chkCtasCortesia.Checked;
								if (checked11)
								{
									bool flag252 = Operators.ConditionalCompareObjectEqual(dataGridViewRow9.Cells["Total Original"].Value, 0, false);
									if (flag252)
									{
										dataGridViewRow9.Cells["Eliminar"].Value = true;
										dataGridViewRow9.DefaultCellStyle.BackColor = Color.Red;
										dataGridViewRow9.DefaultCellStyle.Font = new Font("Microsoft Sans Serif", 8f, FontStyle.Bold);
										num2++;
									}
								}
							}
						}
					}
					finally
					{
						IEnumerator enumerator9 = default(IEnumerator);
						if (enumerator9 is IDisposable)
						{
							(enumerator9 as IDisposable).Dispose();
						}
					}
				}
				bool checked12 = this.chkEliminaProp.Checked;
				if (checked12)
				{
				}
				bool checked13 = this.chkEliminaRet.Checked;
				if (checked13)
				{
					bool flag253 = Operators.CompareString(text28, "Todas", false) == 0;
					double num51 = default(double);
					if (flag253)
					{
						num51 = 0.0;
						num27 = 0.0;
						text4 = string.Concat(new string[]
						{
							"select case when sum(propina) is null Then 0 else sum(propina ) end from chequesf where idturno in (\r\n                            SELECT idturno FROM turnosf \r\n                            WHERE turnosf.apertura BETWEEN   '",
							text,
							"' and  '",
							text2,
							"' AND \r\n                            cierre is not null and idempresa='",
							Tools.id_Empresa,
							"' )\r\n                            and idempresa='",
							Tools.id_Empresa,
							"'  and cancelado='0'"
						});
						sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
						sqlDataReader.Read();
						bool hasRows37 = sqlDataReader.HasRows;
						if (hasRows37)
						{
							num51 = Conversions.ToDouble(sqlDataReader[0]);
						}
						sqlDataReader.Close();
					}
					bool flag254 = Operators.CompareString(text28, "Todas", false) != 0;
					if (flag254)
					{
						text4 = string.Concat(new string[]
						{
							"select case when sum(propina) is null Then 0 else sum(propina ) end from chequesf where idturno in (\r\n                            SELECT idturno FROM turnosf \r\n                            WHERE turnosf.apertura BETWEEN   '",
							text,
							"' and  '",
							text2,
							"' AND \r\n                            cierre is not null and idempresa='",
							Tools.id_Empresa,
							"' )\r\n                            and idempresa='",
							Tools.id_Empresa,
							"'  and cancelado='0' and seriefolio='",
							text28,
							"'"
						});
						sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
						sqlDataReader.Read();
						bool hasRows38 = sqlDataReader.HasRows;
						if (hasRows38)
						{
							num51 = Conversions.ToDouble(sqlDataReader[0]);
						}
						sqlDataReader.Close();
					}
					bool flag255 = Operators.CompareString(text28, "Todas", false) == 0;
					double num52 = default(double);
					double num53 = default(double);
					if (flag255)
					{
						text4 = string.Concat(new string[]
						{
							"select case when sum(total) is null Then 0 else sum(total ) end from chequesf where idturno in (\r\n                    SELECT idturno FROM turnosf \r\n                    WHERE turnosf.apertura BETWEEN '",
							text,
							"' AND '",
							text2,
							"' AND \r\n                    cierre is not null and idempresa='",
							Tools.id_Empresa,
							"')\r\n                    and idempresa='",
							Tools.id_Empresa,
							"' and facturado = 1 and cancelado='0'"
						});
						sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
						sqlDataReader.Read();
						bool hasRows39 = sqlDataReader.HasRows;
						if (hasRows39)
						{
							num52 = Conversions.ToDouble(sqlDataReader[0]);
							num53 = Conversions.ToDouble(sqlDataReader[0]);
							this.lblventaFacturada.Text = "$ " + num53.ToString("N2");
						}
						sqlDataReader.Close();
					}
					bool flag256 = Operators.CompareString(text28, "Todas", false) != 0;
					if (flag256)
					{
						text4 = string.Concat(new string[]
						{
							"select case when sum(total) is null Then 0 else sum(total ) end from chequesf where idturno in (\r\n                    SELECT idturno FROM turnosf \r\n                    WHERE turnosf.apertura BETWEEN '",
							text,
							"' AND '",
							text2,
							"' AND \r\n                    cierre is not null and idempresa='",
							Tools.id_Empresa,
							"')\r\n                    and idempresa='",
							Tools.id_Empresa,
							"' and facturado = 1 and seriefolio = '",
							text28,
							"' and cancelado='0'"
						});
						sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
						sqlDataReader.Read();
						bool hasRows40 = sqlDataReader.HasRows;
						if (hasRows40)
						{
							num52 = Conversions.ToDouble(sqlDataReader[0]);
							num53 = Conversions.ToDouble(sqlDataReader[0]);
							this.lblventaFacturada.Text = "$ " + num53.ToString("N2");
						}
						sqlDataReader.Close();
					}
					bool flag257 = Operators.CompareString(text28, "Todas", false) == 0;
					double num54 = default(double);
					if (flag257)
					{
						text4 = string.Concat(new string[]
						{
							"select case when sum(tarjeta) is null Then 0 else sum(tarjeta ) end from chequesf where idturno in (\r\n                    SELECT idturno FROM turnosf \r\n                    WHERE turnosf.apertura BETWEEN '",
							text,
							"' AND '",
							text2,
							"' AND \r\n                    cierre is not null and idempresa='",
							Tools.id_Empresa,
							"')\r\n                    and idempresa='",
							Tools.id_Empresa,
							"' and cancelado='0'"
						});
						sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
						sqlDataReader.Read();
						bool hasRows41 = sqlDataReader.HasRows;
						if (hasRows41)
						{
							num54 = Conversions.ToDouble(sqlDataReader[0]);
						}
						sqlDataReader.Close();
					}
					bool flag258 = Operators.CompareString(text28, "Todas", false) != 0;
					if (flag258)
					{
						text4 = string.Concat(new string[]
						{
							"select case when sum(tarjeta) is null Then 0 else sum(tarjeta ) end from chequesf where idturno in (\r\n                    SELECT idturno FROM turnosf \r\n                    WHERE turnosf.apertura BETWEEN '",
							text,
							"' AND '",
							text2,
							"' AND \r\n                    cierre is not null and idempresa='",
							Tools.id_Empresa,
							"')\r\n                    and idempresa='",
							Tools.id_Empresa,
							"' and seriefolio = '",
							text28,
							"' and cancelado='0'"
						});
						sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
						sqlDataReader.Read();
						bool hasRows42 = sqlDataReader.HasRows;
						if (hasRows42)
						{
							num54 = Conversions.ToDouble(sqlDataReader[0]);
						}
						sqlDataReader.Close();
					}
					bool flag259 = Operators.CompareString(text28, "Todas", false) == 0;
					double num55 = default(double);
					if (flag259)
					{
						text4 = string.Concat(new string[]
						{
							"select case when sum(otros) is null Then 0 else sum(otros) end from chequesf where idturno in (\r\n                    SELECT idturno FROM turnosf \r\n                    WHERE turnosf.apertura BETWEEN '",
							text,
							"' AND '",
							text2,
							"' AND \r\n                    cierre is not null and idempresa='",
							Tools.id_Empresa,
							"')\r\n                    and idempresa='",
							Tools.id_Empresa,
							"' and cancelado='0'"
						});
						sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
						sqlDataReader.Read();
						bool hasRows43 = sqlDataReader.HasRows;
						if (hasRows43)
						{
							num55 = Conversions.ToDouble(sqlDataReader[0]);
						}
						sqlDataReader.Close();
					}
					bool flag260 = Operators.CompareString(text28, "Todas", false) != 0;
					if (flag260)
					{
						text4 = string.Concat(new string[]
						{
							"select case when sum(otros) is null Then 0 else sum(otros) end from chequesf where idturno in (\r\n                    SELECT idturno FROM turnosf \r\n                    WHERE turnosf.apertura BETWEEN '",
							text,
							"' AND '",
							text2,
							"' AND \r\n                    cierre is not null and idempresa='",
							Tools.id_Empresa,
							"')\r\n                    and idempresa='",
							Tools.id_Empresa,
							"' and seriefolio = '",
							text28,
							"' and cancelado='0'"
						});
						sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
						sqlDataReader.Read();
						bool hasRows44 = sqlDataReader.HasRows;
						if (hasRows44)
						{
							num55 = Conversions.ToDouble(sqlDataReader[0]);
						}
						sqlDataReader.Close();
					}
					bool flag261 = Operators.CompareString(text28, "Todas", false) == 0;
					double num56 = default(double);
					if (flag261)
					{
						text4 = string.Concat(new string[]
						{
							"select case when sum(vales) is null Then 0 else sum(vales) end from chequesf where idturno in (\r\n                    SELECT idturno FROM turnosf \r\n                    WHERE turnosf.apertura BETWEEN '",
							text,
							"' AND '",
							text2,
							"' AND \r\n                    cierre is not null and idempresa='",
							Tools.id_Empresa,
							"')\r\n                    and idempresa='",
							Tools.id_Empresa,
							"' and cancelado='0'"
						});
						sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
						sqlDataReader.Read();
						bool hasRows45 = sqlDataReader.HasRows;
						if (hasRows45)
						{
							num56 = Conversions.ToDouble(sqlDataReader[0]);
						}
						sqlDataReader.Close();
					}
					bool flag262 = Operators.CompareString(text28, "Todas", false) != 0;
					if (flag262)
					{
						text4 = string.Concat(new string[]
						{
							"select case when sum(vales) is null Then 0 else sum(vales) end from chequesf where idturno in (\r\n                    SELECT idturno FROM turnosf \r\n                    WHERE turnosf.apertura BETWEEN '",
							text,
							"' AND '",
							text2,
							"' AND \r\n                    cierre is not null and idempresa='",
							Tools.id_Empresa,
							"')\r\n                    and idempresa='",
							Tools.id_Empresa,
							"' and seriefolio = '",
							text28,
							"' and cancelado='0'"
						});
						sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
						sqlDataReader.Read();
						bool hasRows46 = sqlDataReader.HasRows;
						if (hasRows46)
						{
							num56 = Conversions.ToDouble(sqlDataReader[0]);
						}
						sqlDataReader.Close();
					}
					text4 = string.Concat(new string[]
					{
						"select case when sum(fondo) IS NULL then 0 else sum(fondo) end from turnosf  where  idturno in (\r\n                    SELECT idturno FROM turnosf \r\n                    WHERE turnosf.apertura BETWEEN '",
						text,
						"' AND '",
						text2,
						"' AND \r\n                    cierre is not null and idempresa='",
						Tools.id_Empresa,
						"')\r\n                    and idempresa='",
						Tools.id_Empresa,
						"'"
					});
					sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
					sqlDataReader.Read();
					bool hasRows47 = sqlDataReader.HasRows;
					double num57 = default(double);
					if (hasRows47)
					{
						num57 = Conversions.ToDouble(sqlDataReader[0]);
					}
					sqlDataReader.Close();
					bool flag263 = !this.chkEliminaRet.Checked;
					if (flag263)
					{
						this.lblcortenuevodepositos.Text = "$ " + num28.ToString("N2");
						this.lblcortenuevoretiros.Text = "$ " + num27.ToString("N2");
					}
					else
					{
						this.lblcortenuevodepositos.Text = "$ 0.00";
						this.lblcortenuevoretiros.Text = "$ 0.00";
					}
					bool flag264 = !this.chkEliminaProp.Checked;
					if (flag264)
					{
						this.lblpropinascortenuevo.Text = "$ " + (num51 - num50).ToString("N2");
					}
					else
					{
						this.lblpropinascortenuevo.Text = "$ 0.00";
					}
					this.lblcortetarjetaanterior.Text = "$ " + num54.ToString("N2");
					this.lblcorteefectivoanterior.Text = "$ " + num13.ToString("N2");
					this.lblcorteanteriorvales.Text = "$ " + num56.ToString("N2");
					this.lblcorteanteriorotros.Text = "$ " + num55.ToString("N2");
					this.lblcorteanteriordepositosenefectivo.Text = "$ " + num28.ToString("N2");
					this.lblcorteanteriorretirosefectivo.Text = "$ " + num27.ToString("N2");
					this.lblcorteanteriorpropinas.Text = "$ " + num51.ToString("N2");
					this.lblcorteanteriorsaldo.Text = "$ " + (num13 + num54 + num55 + num56 + num28 - num27 - num51 + num57).ToString("N2");
					this.lblcorteanteriorefectivofinal.Text = "$ " + (num13 + num28 - num27 - num51 + num57).ToString("N2");
					this.lblcortefondoinicialanterior.Text = "$ " + num57.ToString("N2");
					bool checked14 = this.CheckBoxfondocaja.Checked;
					if (checked14)
					{
						this.lblfondoinicialnuevo.Text = "$ 0.00";
					}
					else
					{
						this.lblfondoinicialnuevo.Text = "$ " + num57.ToString("N2");
					}
					this.txtVales.Text = "$ " + num56.ToString("N2");
					this.txtdifvales.Text = "$ " + (num56 - num20).ToString("N2");
					double num35 = Conversions.ToDouble(this.txtdifvales.Text);
					this.lblcortenuevovales.Text = "$ " + num35.ToString("N2");
					this.txtVentasOtros.Text = "$ " + num55.ToString("N2");
					this.txtdifotros.Text = "$ " + (num55 - num19).ToString("N2");
					double num36 = Conversions.ToDouble(this.txtdifotros.Text);
					this.lblcortenuevotros.Text = "$ " + num36.ToString("N2");
					this.txtVentaTarjeta.Text = "$ " + num54.ToString("N2");
					this.txtDifTarjeta.Text = "$ " + (num54 - num18).ToString("N2");
					double num37 = Conversions.ToDouble(this.txtDifTarjeta.Text);
					this.lblcortetarjetanuevo.Text = "$ " + num37.ToString("N2");
					this.txtVentaFacturada.Text = "$ " + (num52 - num22).ToString("N2");
					this.txtventasinfacturar.Text = "$ " + (num16 - num52).ToString("N2");
					this.txtFacturaPUB.Text = "$ " + (num16 - num52).ToString("N2");
					this.txtDepositos.Text = "$ " + num28.ToString("N2");
					this.txtretirostotal.Text = "$ " + num27.ToString("N2");
					this.txtTotalPropinas.Text = "$ " + num51.ToString("N2");
					this.txtPropinasNuevo.Text = "$ " + (num51 - num50).ToString("N2");
					this.txtCuentasModificar.Text = num2.ToString();
					this.txtCuentasTotal.Text = num.ToString();
					this.txtImpAnterior.Text = "$ " + num11.ToString("N2");
					this.txtImpNuevo.Text = "$ " + (num11 - num16).ToString("N2");
					double num58 = num11 - num53;
					this.lblventasinfacturarcorte.Text = "$ " + num58.ToString("N2");
					this.lblfacturapub.Text = "$ " + num58.ToString("N2");
					double num59 = Conversions.ToDouble(this.txtImpNuevo.Text);
					this.txtVentaFacturada.Text = "$ " + (num52 - num22).ToString("N2");
					double num60 = Conversions.ToDouble(this.txtVentaFacturada.Text);
					this.txtFacturaPUB.Text = "$ " + (num59 - num60).ToString("N2");
					this.txtventasinfacturar.Text = "$ " + (num59 - num60).ToString("N2");
					this.txtEfectivoAnt.Text = "$ " + num13.ToString("N2");
					this.txtEfectivoFiscal.Text = "$ " + (num13 - num17).ToString("N2");
					double num41 = Conversions.ToDouble(this.txtEfectivoFiscal.Text);
					this.lblcorteefectivonuevo.Text = "$ " + num41.ToString("N2");
					this.txtDifImporte.Text = "$ " + num16.ToString("N2");
					this.txtDifPorcen.Text = "% " + (100.0 / Conversions.ToDouble(this.txtImpAnterior.Text) * Conversions.ToDouble(this.txtDifImporte.Text)).ToString("N2");
					this.txtObjetivo.Text = "$ " + num15.ToString("N2");
					double num42 = Conversions.ToDouble(this.lblpropinascortenuevo.Text);
					double num43 = Conversions.ToDouble(this.lblcortenuevoretiros.Text);
					double num44 = Conversions.ToDouble(this.lblcortenuevodepositos.Text);
					double num45 = Conversions.ToDouble(this.lblfondoinicialnuevo.Text);
					this.txtEfectivoCaja.Text = "$ " + (num41 - num42 - num43 + num44 + num45).ToString("N2");
					this.lblsaldofinarlcortenuevo.Text = "$ " + (num41 + num37 + num36 + num35 - num42 - num43 + num44 + num45).ToString("N2");
					this.lblEfectivonuevocorte.Text = "$ " + (num41 - num42 - num43 + num44 + num45).ToString("N2");
					this.DifPorcentajeSin = (100.0 / Conversions.ToDouble(this.txtImpAnterior.Text) * Conversions.ToDouble(this.txtDifImporte.Text)).ToString("N2");
					this.lblventafacturanew.Text = this.txtVentaFacturada.Text;
					this.lblventasinfacturarnew.Text = this.txtventasinfacturar.Text;
					this.lblfacturapubnew.Text = this.txtFacturaPUB.Text;
					bool flag265 = (Conversions.ToDouble(this.txtMinimo.Text) == 0.0) & (Conversions.ToDouble(this.txtDescto.Text) == 0.0);
					if (flag265)
					{
						this.dgvNotas.Columns[18].Visible = false;
					}
					else
					{
						bool flag266 = (Conversions.ToDouble(this.txtMinimo.Text) != 0.0) & (Conversions.ToDouble(this.txtDescto.Text) == 0.0);
						if (flag266)
						{
							this.dgvNotas.Columns[18].Visible = true;
						}
						else
						{
							bool flag267 = (Conversions.ToDouble(this.txtMinimo.Text) == 0.0) & (Conversions.ToDouble(this.txtDescto.Text) != 0.0);
							if (flag267)
							{
								this.dgvNotas.Columns[18].Visible = true;
							}
						}
					}
					try
					{
						foreach (object obj10 in ((IEnumerable)this.dgvNotas.Rows))
						{
							DataGridViewRow dataGridViewRow10 = (DataGridViewRow)obj10;
							bool flag268 = Operators.ConditionalCompareObjectEqual(dataGridViewRow10.Cells["Total Original"].Value, "0", false);
							if (flag268)
							{
								dataGridViewRow10.DefaultCellStyle.BackColor = Color.LightBlue;
							}
						}
					}
					finally
					{
						IEnumerator enumerator10 = default(IEnumerator);
						if (enumerator10 is IDisposable)
						{
							(enumerator10 as IDisposable).Dispose();
						}
					}
					bool flag269 = Conversions.ToDouble(this.txtCuentasModificar.Text) != 0.0;
					if (flag269)
					{
						this.btnAplicar.Enabled = true;
					}
					else
					{
						this.btnAplicar.Enabled = false;
					}
					bool flag270 = Operators.CompareString(this.txtCuentasTotal.Text, "0", false) == 0;
					if (flag270)
					{
						Interaction.MsgBox("No hay cuentas para modificar en le periodo seleccionado, intenta nuevamente con otro periodo o contacta a tu administrador del sistema!", MsgBoxStyle.OkOnly, null);
					}
					this.btnCorteZ.Enabled = true;
					this.dgvNotas.ClearSelection();
				}
			}
		}

		// Token: 0x06000BC0 RID: 3008 RVA: 0x000020A9 File Offset: 0x000004A9
		private void Button3_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06000BC1 RID: 3009 RVA: 0x001033A0 File Offset: 0x001017A0
		private void dgvNotas_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			int rowIndex = e.RowIndex;
			bool flag = e.RowIndex >= 0 && e.ColumnIndex == 18;
			if (flag)
			{
				bool flag2 = Operators.ConditionalCompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["Eliminar"].Value, false, false);
				if (flag2)
				{
					this.dgvNotas.Rows[rowIndex].Cells["Eliminar"].Value = true;
					this.dgvNotas.Rows[rowIndex].DefaultCellStyle.BackColor = Color.Red;
					this.dgvNotas.Rows[rowIndex].DefaultCellStyle.Font = new Font("Microsoft Sans Serif", 8f, FontStyle.Bold);
					TextBox textBox;
					(textBox = this.txtCuentasModificar).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + 1.0);
					(textBox = this.txtImpNuevo).Text = Conversions.ToString(Operators.SubtractObject(textBox.Text, this.dgvNotas.Rows[rowIndex].Cells["Total Original"].Value));
					(textBox = this.txtEfectivoFiscal).Text = Conversions.ToString(Operators.SubtractObject(textBox.Text, this.dgvNotas.Rows[rowIndex].Cells["Efectivo"].Value));
					(textBox = this.txtDifImporte).Text = Conversions.ToString(Operators.AddObject(textBox.Text, this.dgvNotas.Rows[rowIndex].Cells["Total Original"].Value));
					(textBox = this.txtEfectivoCaja).Text = Conversions.ToString(Operators.SubtractObject(textBox.Text, this.dgvNotas.Rows[rowIndex].Cells["Efectivo"].Value));
					(textBox = this.txtDifTarjeta).Text = Conversions.ToString(Operators.SubtractObject(textBox.Text, this.dgvNotas.Rows[rowIndex].Cells["Tarjeta"].Value));
					(textBox = this.txtdifotros).Text = Conversions.ToString(Operators.SubtractObject(textBox.Text, this.dgvNotas.Rows[rowIndex].Cells["Otros"].Value));
					(textBox = this.txtdifvales).Text = Conversions.ToString(Operators.SubtractObject(textBox.Text, this.dgvNotas.Rows[rowIndex].Cells["Vales"].Value));
					(textBox = this.txtPropinasNuevo).Text = Conversions.ToString(Operators.SubtractObject(textBox.Text, this.dgvNotas.Rows[rowIndex].Cells["Propina"].Value));
					Label label;
					(label = this.lblcorteefectivonuevo).Text = Conversions.ToString(Operators.SubtractObject(label.Text, this.dgvNotas.Rows[rowIndex].Cells["Efectivo"].Value));
					(label = this.lblcortetarjetanuevo).Text = Conversions.ToString(Operators.SubtractObject(label.Text, this.dgvNotas.Rows[rowIndex].Cells["Tarjeta"].Value));
					(label = this.lblcortenuevovales).Text = Conversions.ToString(Operators.SubtractObject(label.Text, this.dgvNotas.Rows[rowIndex].Cells["Vales"].Value));
					(label = this.lblcortenuevotros).Text = Conversions.ToString(Operators.SubtractObject(label.Text, this.dgvNotas.Rows[rowIndex].Cells["Otros"].Value));
					bool flag3 = !this.chkEliminaProp.Checked;
					if (flag3)
					{
						(label = this.lblpropinascortenuevo).Text = Conversions.ToString(Operators.SubtractObject(label.Text, this.dgvNotas.Rows[rowIndex].Cells["Propina"].Value));
					}
					else
					{
						this.lblpropinascortenuevo.Text = "$ 0.00";
					}
					bool flag4 = Conversions.ToBoolean(Operators.AndObject(Operators.CompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["Facturado"].Value, "Si", false), Operators.CompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["Cancel."].Value, "No", false)));
					if (flag4)
					{
						(textBox = this.txtVentaFacturada).Text = Conversions.ToString(Operators.SubtractObject(textBox.Text, this.dgvNotas.Rows[rowIndex].Cells["Total Original"].Value));
					}
					bool flag5 = Operators.ConditionalCompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["Cancel."].Value, "Si", false);
					if (flag5)
					{
						(textBox = this.txtImpNuevo).Text = Conversions.ToString(Operators.AddObject(textBox.Text, this.dgvNotas.Rows[rowIndex].Cells["Total Original"].Value));
						(textBox = this.txtEfectivoFiscal).Text = Conversions.ToString(Operators.AddObject(textBox.Text, this.dgvNotas.Rows[rowIndex].Cells["Efectivo"].Value));
						(textBox = this.txtDifImporte).Text = Conversions.ToString(Operators.SubtractObject(textBox.Text, this.dgvNotas.Rows[rowIndex].Cells["Total Original"].Value));
						(textBox = this.txtEfectivoCaja).Text = Conversions.ToString(Operators.AddObject(textBox.Text, this.dgvNotas.Rows[rowIndex].Cells["Efectivo"].Value));
						(textBox = this.txtDifTarjeta).Text = Conversions.ToString(Operators.AddObject(textBox.Text, this.dgvNotas.Rows[rowIndex].Cells["Tarjeta"].Value));
						(textBox = this.txtdifotros).Text = Conversions.ToString(Operators.AddObject(textBox.Text, this.dgvNotas.Rows[rowIndex].Cells["Otros"].Value));
						(textBox = this.txtdifvales).Text = Conversions.ToString(Operators.AddObject(textBox.Text, this.dgvNotas.Rows[rowIndex].Cells["Vales"].Value));
						(textBox = this.txtPropinasNuevo).Text = Conversions.ToString(Operators.AddObject(textBox.Text, this.dgvNotas.Rows[rowIndex].Cells["Propina"].Value));
						(label = this.lblcorteefectivonuevo).Text = Conversions.ToString(Operators.AddObject(label.Text, this.dgvNotas.Rows[rowIndex].Cells["Efectivo"].Value));
						(label = this.lblcortetarjetanuevo).Text = Conversions.ToString(Operators.AddObject(label.Text, this.dgvNotas.Rows[rowIndex].Cells["Tarjeta"].Value));
						(label = this.lblcortenuevovales).Text = Conversions.ToString(Operators.AddObject(label.Text, this.dgvNotas.Rows[rowIndex].Cells["Vales"].Value));
						(label = this.lblcortenuevotros).Text = Conversions.ToString(Operators.AddObject(label.Text, this.dgvNotas.Rows[rowIndex].Cells["Otros"].Value));
					}
				}
				else
				{
					this.dgvNotas.Rows[rowIndex].Cells["Eliminar"].Value = false;
					this.dgvNotas.Rows[rowIndex].DefaultCellStyle.BackColor = Color.White;
					this.dgvNotas.Rows[rowIndex].DefaultCellStyle.Font = new Font("Microsoft Sans Serif", 7.875f, FontStyle.Regular);
					TextBox textBox;
					(textBox = this.txtCuentasModificar).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) - 1.0);
					(textBox = this.txtImpNuevo).Text = Conversions.ToString(Operators.AddObject(textBox.Text, this.dgvNotas.Rows[rowIndex].Cells["Total Original"].Value));
					(textBox = this.txtEfectivoFiscal).Text = Conversions.ToString(Operators.AddObject(textBox.Text, this.dgvNotas.Rows[rowIndex].Cells["Efectivo"].Value));
					(textBox = this.txtDifImporte).Text = Conversions.ToString(Operators.SubtractObject(textBox.Text, this.dgvNotas.Rows[rowIndex].Cells["Total Original"].Value));
					(textBox = this.txtEfectivoCaja).Text = Conversions.ToString(Operators.AddObject(textBox.Text, this.dgvNotas.Rows[rowIndex].Cells["Efectivo"].Value));
					(textBox = this.txtDifTarjeta).Text = Conversions.ToString(Operators.AddObject(textBox.Text, this.dgvNotas.Rows[rowIndex].Cells["Tarjeta"].Value));
					(textBox = this.txtdifotros).Text = Conversions.ToString(Operators.AddObject(textBox.Text, this.dgvNotas.Rows[rowIndex].Cells["Otros"].Value));
					(textBox = this.txtdifvales).Text = Conversions.ToString(Operators.AddObject(textBox.Text, this.dgvNotas.Rows[rowIndex].Cells["Vales"].Value));
					(textBox = this.txtPropinasNuevo).Text = Conversions.ToString(Operators.AddObject(textBox.Text, this.dgvNotas.Rows[rowIndex].Cells["Propina"].Value));
					Label label;
					(label = this.lblcorteefectivonuevo).Text = Conversions.ToString(Operators.AddObject(label.Text, this.dgvNotas.Rows[rowIndex].Cells["Efectivo"].Value));
					(label = this.lblcortetarjetanuevo).Text = Conversions.ToString(Operators.AddObject(label.Text, this.dgvNotas.Rows[rowIndex].Cells["Tarjeta"].Value));
					(label = this.lblcortenuevovales).Text = Conversions.ToString(Operators.AddObject(label.Text, this.dgvNotas.Rows[rowIndex].Cells["Vales"].Value));
					(label = this.lblcortenuevotros).Text = Conversions.ToString(Operators.AddObject(label.Text, this.dgvNotas.Rows[rowIndex].Cells["Otros"].Value));
					bool flag6 = !this.chkEliminaProp.Checked;
					if (flag6)
					{
						(label = this.lblpropinascortenuevo).Text = Conversions.ToString(Operators.AddObject(label.Text, this.dgvNotas.Rows[rowIndex].Cells["Propina"].Value));
					}
					else
					{
						this.lblpropinascortenuevo.Text = "$ 0.00";
					}
					bool flag7 = Conversions.ToBoolean(Operators.AndObject(Operators.CompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["Facturado"].Value, "Si", false), Operators.CompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["Cancel."].Value, "No", false)));
					if (flag7)
					{
						(textBox = this.txtVentaFacturada).Text = Conversions.ToString(Operators.AddObject(textBox.Text, this.dgvNotas.Rows[rowIndex].Cells["Total Original"].Value));
					}
					bool flag8 = Operators.ConditionalCompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["Cancel."].Value, "Si", false);
					if (flag8)
					{
						(textBox = this.txtImpNuevo).Text = Conversions.ToString(Operators.SubtractObject(textBox.Text, this.dgvNotas.Rows[rowIndex].Cells["Total Original"].Value));
						(textBox = this.txtEfectivoFiscal).Text = Conversions.ToString(Operators.SubtractObject(textBox.Text, this.dgvNotas.Rows[rowIndex].Cells["Efectivo"].Value));
						(textBox = this.txtDifImporte).Text = Conversions.ToString(Operators.AddObject(textBox.Text, this.dgvNotas.Rows[rowIndex].Cells["Total Original"].Value));
						(textBox = this.txtEfectivoCaja).Text = Conversions.ToString(Operators.SubtractObject(textBox.Text, this.dgvNotas.Rows[rowIndex].Cells["Efectivo"].Value));
						(textBox = this.txtDifTarjeta).Text = Conversions.ToString(Operators.SubtractObject(textBox.Text, this.dgvNotas.Rows[rowIndex].Cells["Tarjeta"].Value));
						(textBox = this.txtdifotros).Text = Conversions.ToString(Operators.SubtractObject(textBox.Text, this.dgvNotas.Rows[rowIndex].Cells["Otros"].Value));
						(textBox = this.txtdifvales).Text = Conversions.ToString(Operators.SubtractObject(textBox.Text, this.dgvNotas.Rows[rowIndex].Cells["Vales"].Value));
						(textBox = this.txtPropinasNuevo).Text = Conversions.ToString(Operators.SubtractObject(textBox.Text, this.dgvNotas.Rows[rowIndex].Cells["Propina"].Value));
						(label = this.lblcorteefectivonuevo).Text = Conversions.ToString(Operators.SubtractObject(label.Text, this.dgvNotas.Rows[rowIndex].Cells["Efectivo"].Value));
						(label = this.lblcortetarjetanuevo).Text = Conversions.ToString(Operators.SubtractObject(label.Text, this.dgvNotas.Rows[rowIndex].Cells["Tarjeta"].Value));
						(label = this.lblcortenuevovales).Text = Conversions.ToString(Operators.SubtractObject(label.Text, this.dgvNotas.Rows[rowIndex].Cells["Vales"].Value));
						(label = this.lblcortenuevotros).Text = Conversions.ToString(Operators.SubtractObject(label.Text, this.dgvNotas.Rows[rowIndex].Cells["Otros"].Value));
					}
				}
				double num = Conversions.ToDouble(this.lblpropinascortenuevo.Text);
				this.lblpropinascortenuevo.Text = "$ " + num.ToString("N2");
				double num2 = Conversions.ToDouble(this.txtPropinasNuevo.Text);
				this.txtPropinasNuevo.Text = "$ " + num2.ToString("N2");
				double num3 = Conversions.ToDouble(this.lblcorteefectivonuevo.Text);
				this.lblcorteefectivonuevo.Text = "$ " + num3.ToString("N2");
				double num4 = Conversions.ToDouble(this.lblcortetarjetanuevo.Text);
				this.lblcortetarjetanuevo.Text = "$ " + num4.ToString("N2");
				double num5 = Conversions.ToDouble(this.lblcortenuevotros.Text);
				this.lblcortenuevotros.Text = "$ " + num5.ToString("N2");
				double num6 = Conversions.ToDouble(this.lblcortenuevovales.Text);
				this.lblcortenuevovales.Text = "$ " + num6.ToString("N2");
				double num7 = Conversions.ToDouble(this.txtDifTarjeta.Text);
				double num8 = Conversions.ToDouble(this.txtdifotros.Text);
				double num9 = Conversions.ToDouble(this.txtdifvales.Text);
				this.txtDifTarjeta.Text = "$ " + num7.ToString("N2");
				this.txtdifvales.Text = "$ " + num9.ToString("N2");
				this.txtdifotros.Text = "$ " + num8.ToString("N2");
				double num10 = Conversions.ToDouble(this.txtVentaFacturada.Text);
				this.txtVentaFacturada.Text = "$ " + num10.ToString("N2");
				double num11 = Conversions.ToDouble(this.txtVentaTarjeta.Text);
				double num12 = Conversions.ToDouble(this.txtVales.Text);
				double num13 = Conversions.ToDouble(this.txtVentasOtros.Text);
				this.txtVales.Text = "$ " + num12.ToString("N2");
				this.txtVentasOtros.Text = "$ " + num13.ToString("N2");
				this.txtVentaTarjeta.Text = "$ " + num11.ToString("N2");
				double num14 = Conversions.ToDouble(this.txtFacturaPUB.Text);
				double num15 = Conversions.ToDouble(this.txtEfectivoFiscal.Text);
				double num16 = Conversions.ToDouble(this.txtImpNuevo.Text);
				double num17 = Conversions.ToDouble(this.txtDifImporte.Text);
				this.txtFacturaPUB.Text = "$ " + num14.ToString("N2");
				this.txtImpNuevo.Text = "$ " + num16.ToString("N2");
				this.txtEfectivoFiscal.Text = "$ " + num15.ToString("N2");
				this.txtDifImporte.Text = "$ " + num17.ToString("N2");
				this.txtDifPorcen.Text = "% " + (100.0 / Conversions.ToDouble(this.txtImpAnterior.Text) * Conversions.ToDouble(this.txtDifImporte.Text)).ToString("N2");
				double num18 = Conversions.ToDouble(this.lblcortenuevodepositos.Text);
				double num19 = Conversions.ToDouble(this.lblcortenuevoretiros.Text);
				double num20 = num3 + num4 + num5 + num6 - num2 + num18 - num19;
				double num21 = num3 - num2 - num19 + num18;
				this.lblsaldofinarlcortenuevo.Text = "$ " + num20.ToString("N2");
				this.lblEfectivonuevocorte.Text = "$ " + num21.ToString("N2");
				this.txtEfectivoCaja.Text = "$ " + num21.ToString("N2");
				double num22 = Conversions.ToDouble(this.txtImpNuevo.Text);
				double num23 = Conversions.ToDouble(this.txtVentaFacturada.Text);
				double num24 = Conversion.Val(num22) - Conversion.Val(num23);
				this.txtventasinfacturar.Text = "$ " + num24.ToString("N2");
				this.txtFacturaPUB.Text = "$ " + num24.ToString("N2");
				this.lblventafacturanew.Text = this.txtVentaFacturada.Text;
				this.lblventasinfacturarnew.Text = this.txtventasinfacturar.Text;
				this.lblfacturapubnew.Text = this.txtFacturaPUB.Text;
			}
			bool flag9 = Conversions.ToDouble(this.txtCuentasModificar.Text) != 0.0;
			if (flag9)
			{
				this.btnAplicar.Enabled = true;
			}
			else
			{
				this.btnAplicar.Enabled = false;
			}
			this.SacandoDiferencias();
			this.dgvNotas.ClearSelection();
		}

		// Token: 0x06000BC2 RID: 3010 RVA: 0x00104AE0 File Offset: 0x00102EE0
		private object validar()
		{
			Regex regex = new Regex("^(\\$)?([1-9]{1}[0-9]{0, 2})(\\,\\ d{3}) * (\\ .\\ d{2})?$|^(\\$)?([1-9]{1}[0-9]{0,2})(\\d{3})*(\\.\\d{2})?$|^(0)?(\\.\\d{2})?$|^(\\$0)?(\\.\\d{2})?$|^(\\$\\.)(\\d{2})?$");
			Regex regex2 = new Regex("^([0-9]+(\\.?[0-9]?[0-9]?)?)");
			bool flag = !regex.IsMatch(this.txtMinimo.Text);
			object obj;
			if (flag)
			{
				Interaction.MsgBox("Revise el $ Minimo tiene que ser un valor numerico", MsgBoxStyle.Information, this.Text);
				this.txtMinimo.Focus();
				obj = false;
			}
			else
			{
				bool flag2 = !regex.IsMatch(this.txtDescto.Text);
				if (flag2)
				{
					Interaction.MsgBox("Revise el  % Descuento, debe ser un valor numerico menor a 100 con hasta dos decimales", MsgBoxStyle.Information, this.Text);
					this.txtDescto.Focus();
					obj = false;
				}
				else
				{
					bool flag3 = Conversions.ToDouble(this.txtDescto.Text) > 100.0;
					if (flag3)
					{
						Interaction.MsgBox("Revise el % Descuento, debe ser un valor menor a 100", MsgBoxStyle.Information, this.Text);
						this.txtDescto.Focus();
						obj = false;
					}
					else
					{
						obj = true;
					}
				}
			}
			return obj;
		}

		// Token: 0x06000BC3 RID: 3011 RVA: 0x00104BE0 File Offset: 0x00102FE0
		public void EnvioMail()
		{
			MailMessage mailMessage = new MailMessage();
			SmtpClient smtpClient = new SmtpClient();
			SqlQuery sqlQuery = new SqlQuery();
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			this.dateHoraFin.Format = DateTimePickerFormat.Custom;
			this.dateHoraFin.CustomFormat = "hh:mm:ss tt";
			this.dateHoraIni.Format = DateTimePickerFormat.Custom;
			this.dateHoraIni.CustomFormat = "hh:mm:ss tt";
			this.dateFechaIni.Format = DateTimePickerFormat.Custom;
			this.dateFechaIni.CustomFormat = "dd/MM/yyyy";
			this.dateFechaFin.Format = DateTimePickerFormat.Custom;
			this.dateFechaFin.CustomFormat = "dd/MM/yyyy";
			DateTime dateTime = Conversions.ToDate(Conversions.ToDate(this.dateFechaIni.Text + " " + this.dateHoraIni.Text).ToString());
			DateTime dateTime2 = Conversions.ToDate(Conversions.ToDate(this.dateFechaFin.Text + " " + this.dateHoraFin.Text).ToString());
			string text = "SELECT u ,v,w,y,z  from H";
			SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
			bool hasRows = sqlDataReader.HasRows;
			if (hasRows)
			{
				while (sqlDataReader.Read())
				{
					string text2 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
					string text3 = Tools.Desencriptar(sqlDataReader[1].ToString().Trim());
					string text4 = Tools.Desencriptar(sqlDataReader[2].ToString().Trim());
					string text5 = Conversions.ToString(sqlDataReader[3]);
					string text6 = Tools.Desencriptar(sqlDataReader[4].ToString().Trim());
					mailMessage.From = new MailAddress(text4.ToString(), "Modulo de Proyeccion", Encoding.UTF8);
					mailMessage.To.Add(text6.ToString());
					mailMessage.SubjectEncoding = Encoding.UTF8;
					mailMessage.Subject = "Evento Realizado";
					mailMessage.Body = string.Concat(new string[]
					{
						" <!DOCTYPE html><html xmlns='http://www.w3.org/1999/xhtml'><head>    <title>Alerta de Proceso Realizado</title></head><body style='margin-left: 10px ;font-family: sans-serif;'>\r\n    <div style='border-width: 5px;border-image: initial;background-color: #BFCDDB ; margin-bottom: 5px; border: 1px solid;\r\n                border-color: black;display: grid;grid-template-columns:90% 10%'>\r\n            <div style='justify-content: flex-end;'><h3 style='font-weight: 700;margin-left:3px; margin-top:5px ;'>EVENTO REGISTRADO</h3></div> \r\n            <div style='justify-content: flex-start;'></div>  \r\n    </div>\r\n\r\n               \r\n    <div style='font-size 10px'>\r\n        Fecha y hora: ",
						this.lblfechayhora.Text,
						" <br>\r\n        Proceso : ",
						this.cmbxTipo.Text,
						"<br>\r\n        Usuario : ",
						MyProject.Forms.main.lblNombreUsuario.Text,
						"<br>\r\n    </div>\r\n    <div  style='border-width: 5px;border-image: initial;background-color: #BFCDDB ; margin-bottom: 5px; border: 1px solid;\r\n                border-color: black;'>\r\n        <h5 style='font-weight: 700;margin: 5px 0 5px 0;'>VENTAS</h5>\r\n    </div>\r\n        <div style='font-size 10px;'>\r\n            Periodo Inicial : ",
						dateTime.ToString(),
						" <br>\r\n            Periodo Final : ",
						dateTime2.ToString(),
						"<br>\r\n            Cuentas Total: ",
						this.txtCuentasTotal.Text,
						"<br>\r\n            Cuentas Modificadas : ",
						this.txtCuentasModificar.Text,
						"<br>          \r\n            Venta Anterior : ",
						this.txtImpAnterior.Text,
						"<br>\r\n            Venta Nueva : ",
						this.txtImpNuevo.Text,
						"<br>\r\n            Diferencia : ",
						this.txtDifImporte.Text,
						"<br>  \r\n            Dif.: ",
						this.txtDifPorcen.Text,
						"<br>\r\n        </div>\r\n    <div  style='border-width: 5px;border-image: initial;background-color: #BFCDDB ; margin-bottom: 5px; border: 1px solid;\r\n                border-color: black'>\r\n        <h5 style='font-weight: 700;margin: 5px 0 5px 0'>FORMAS DE PAGO</h5>\r\n    </div>\r\n        <div style='font-size 10px;' >   \r\n            Efectivo Anterior : ",
						this.txtEfectivoAnt.Text,
						"<br>\r\n            Efectivo Nuevo : ",
						this.txtEfectivoFiscal.Text,
						"<br>\r\n            Efectivo en Caja : ",
						this.txtEfectivoCaja.Text,
						"<br>\r\n            Tarjeta Anterior : ",
						this.txtVentaTarjeta.Text,
						"<br>\r\n            Tarjeta Nuevo : ",
						this.txtDifTarjeta.Text,
						"<br>\r\n            Vales Anterior : ",
						this.txtVales.Text,
						"<br>\r\n              Vales Nuevo : ",
						this.txtdifvales.Text,
						"<br>\r\n            Otros Anterior : ",
						this.txtVentasOtros.Text,
						"<br>\r\n            Otros Nuevo : ",
						this.txtdifotros.Text,
						"<br>\r\n        </div>\r\n</body>\r\n<footer>\r\n    <div  style='display: flex; justify-content: center; align-items:center; margin-top: 40px;flex-direction: column;font-size: 10px;'>\r\n        <div> Alerta Generada por Módulo Adicional 2020 ® - Gestor POS</div>\r\n        <div>Favor de no responder a este correo</div>\r\n    </div>\r\n      \r\n</footer>\r\n</html>"
					});
					mailMessage.BodyEncoding = Encoding.UTF8;
					mailMessage.IsBodyHtml = true;
					mailMessage.Priority = MailPriority.High;
					smtpClient.Credentials = new NetworkCredential(text4.ToString(), Tools.Desencriptar(text5.ToString()));
					smtpClient.Port = Conversions.ToInteger(text3.ToString());
					smtpClient.Host = text2.ToString();
					smtpClient.EnableSsl = true;
					try
					{
						smtpClient.Send(mailMessage);
					}
					catch (Exception ex)
					{
						Interaction.MsgBox("No pudimos conectarnos con el servidor emisor,revisa la configuracion.\r\nel proceso continuara!", MsgBoxStyle.OkOnly, null);
					}
				}
			}
		}

		// Token: 0x06000BC4 RID: 3012 RVA: 0x00105074 File Offset: 0x00103474
		private void habilitaControles(bool boolDeasbilita)
		{
			if (boolDeasbilita)
			{
				this.btnVistaPrevia.Text = "Vista Previa";
				this.groupParametros.Enabled = true;
				this.groupPeriodo.Enabled = true;
				this.btnAplicar.Enabled = false;
				this.btnCancelar.Enabled = true;
				this.dateHoraFin.Enabled = false;
				this.dateHoraIni.Enabled = false;
				this.dateFechaIni.Enabled = true;
				this.dateFechaFin.Enabled = true;
				this.cmbxSerie.Enabled = true;
				this.btnVistaPrevia.Enabled = true;
				this.BtnHorario.Visible = true;
				this.Label27.Visible = true;
				this.BtnHorario.Enabled = true;
				this.Button1.Enabled = true;
			}
			else
			{
				this.btnVistaPrevia.Text = "Espere...";
				this.groupParametros.Enabled = false;
				this.ComboBox1.Enabled = false;
				this.dateFechaFin.Enabled = false;
				this.dateFechaIni.Enabled = false;
				this.dateHoraFin.Enabled = false;
				this.dateHoraIni.Enabled = false;
				this.cmbxSerie.Enabled = false;
				this.btnAplicar.Enabled = false;
				this.btnCancelar.Enabled = false;
				this.btnVistaPrevia.Enabled = false;
				this.BtnHorario.Visible = false;
				this.Label27.Visible = false;
				this.BtnHorario.Enabled = false;
				this.Button1.Enabled = false;
			}
		}

		// Token: 0x06000BC5 RID: 3013 RVA: 0x00105220 File Offset: 0x00103620
		private int FoliosSeleccionados()
		{
			int n = 0;
			try
			{
				foreach (DataGridViewRow r in this.dgvNotas.Rows)
				{
					object v = r.Cells["Eliminar"].Value;
					if (v != null && Conversions.ToBoolean(v)) { n++; }
				}
			}
			catch { }
			return n;
		}

		private void btnAplicar_Click(object sender, EventArgs e)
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
					Interaction.MsgBox("No hay licencia activa en el panel para " + LicenciaOnline.MesNombre(fm.Month) + " " + fm.Year + "." + Environment.NewLine + "No se puede eliminar ni refoliar ese mes.", MsgBoxStyle.Critical, "Licencia");
					return;
				}
			}
			this.COdigoUnicoCOrteGenerar();
			this.lblfechayhora.Text = DateTime.Now.ToString("dd-MM-yyyy hh:mm:ss tt");
			string text = Conversions.ToDate(this.dateFechaIni.Text + " " + this.dateHoraIni.Text).ToString(Tools.strFormatoFechaLargo);
			string text2 = Conversions.ToDate(this.dateFechaFin.Text + " " + this.dateHoraFin.Text).ToString(Tools.strFormatoFechaLargo);
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			bool flag = Operators.CompareString(this.lblTipoArchivo.Text, "ARCHIVO REAL", false) == 0;
			if (flag)
			{
				this.lblAfectadboreal.Text = "1";
			}
			bool flag2 = Operators.CompareString(this.lblTipoArchivo.Text, "ARCHIVO FISCAL", false) == 0;
			if (flag2)
			{
				this.lblAfectadboreal.Text = "0";
			}
			bool flag3 = Operators.CompareString(this.lblTipoArchivo.Text, "ARCHIVO REAL", false) == 0;
			checked
			{
				if (flag3)
				{
					object obj = "Se eliminarán " + this.FoliosSeleccionados() + " folio(s) del período " + this.dateFechaIni.Value.ToShortDateString() + " al " + this.dateFechaFin.Value.ToShortDateString() + ". Esta acción no se puede deshacer. ¿Deseas continuar?";
					object obj2 = 276;
					object obj3 = "ATENCIÓN!!!";
					object obj4 = Interaction.MsgBox(RuntimeHelpers.GetObjectValue(obj), (MsgBoxStyle)Conversions.ToInteger(obj2), RuntimeHelpers.GetObjectValue(obj3));
					bool flag4 = Operators.ConditionalCompareObjectEqual(obj4, MsgBoxResult.Yes, false);
					if (flag4)
					{
						string text3 = "Select ab from H";
						SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text3);
						bool hasRows = sqlDataReader.HasRows;
						if (hasRows)
						{
							while (sqlDataReader.Read())
							{
								string text4 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
								bool flag5 = Operators.CompareString(text4, "1", false) == 0;
								if (flag5)
								{
									this.EnvioMail();
								}
							}
							sqlDataReader.Close();
						}
						this.lblAfectadboreal.Text = "1";
						this.progBar.Value = 10;
						this.habilitaControles(false);
						string text5 = "";
						double num = 0.0;
						SqlQuery sqlQuery = new SqlQuery();
						SqlQuery sqlQuery2 = new SqlQuery();
						string text6 = this.cmbxSerie.Text;
						this.progBar.Value = 20;
						SqlQuery sqlQuery3 = new SqlQuery();
						SqlQuery sqlQuery4 = new SqlQuery();
						List<string> list = new List<string>();
						string text7 = string.Concat(new string[] { "select distinct (idturno) from turnos where apertura between '", text, "' and '", text2, "' and cierre is not null" });
						SqlDataReader sqlDataReader2 = (SqlDataReader)sqlQuery4.execReader(text7);
						bool hasRows2 = sqlDataReader2.HasRows;
						if (hasRows2)
						{
							while (sqlDataReader2.Read())
							{
								list.Add(Conversions.ToString(sqlDataReader2[0]));
							}
							sqlDataReader2.Close();
						}
						text7 = string.Concat(new string[] { "Select count(*) from turnos where apertura between '", text, "' and '", text2, "' and cierre is not null" });
						sqlDataReader2 = (SqlDataReader)sqlQuery4.execReader(text7);
						bool hasRows3 = sqlDataReader2.HasRows;
						if (hasRows3)
						{
							sqlDataReader2.Read();
						}
						sqlDataReader2.Close();
						try
						{
						}
						catch (Exception ex)
						{
						}
						this.progBar.Value = 24;
						try
						{
							foreach (string text8 in list)
							{
								string text9 = "Select g from H";
								SqlDataReader sqlDataReader3 = (SqlDataReader)sqlQuery_Conn.execReader_conn(text9);
								bool hasRows4 = sqlDataReader3.HasRows;
								if (hasRows4)
								{
									while (sqlDataReader3.Read())
									{
										bool flag6 = Operators.CompareString(Tools.Desencriptar(sqlDataReader3[0].ToString().Trim()), "1", false) == 0;
										if (flag6)
										{
											text7 = "select apertura from turnos where idturno = '" + text8 + "'";
											sqlDataReader2 = (SqlDataReader)sqlQuery4.execReader(text7);
											bool hasRows5 = sqlDataReader2.HasRows;
											DateTime dateTime = default(DateTime);
											if (hasRows5)
											{
												while (sqlDataReader2.Read())
												{
													dateTime = Conversions.ToDate(sqlDataReader2[0]);
												}
											}
											sqlDataReader2.Close();
											text7 = "Select m from K where m = '" + dateTime.ToString(Tools.strFormatoFechaLargo) + "' ";
											SqlDataReader sqlDataReader4 = (SqlDataReader)sqlQuery_Conn.execReader_conn(text7);
											bool hasRows6 = sqlDataReader4.HasRows;
											if (!hasRows6)
											{
												text7 = string.Concat(new string[]
												{
													"Select ISNULL(SUM(totalalimentossindescuentos),0) as alimentos,ISNULL(SUM(totalbebidassindescuentos),0) as bebidas, ISNULL(SUM(totalotrossindescuentos),0) as otros, \r\n                                    ISNULL(SUM(totalcortesias),0) as cortesias,ISNULL(SUM(totaldescuentos),0) as descuentos, ISNULL(SUM(subtotal),0) as subtotal, ISNULL(SUM(totalimpuesto1),0) as iva, \r\n                                    ISNULL(SUM(total),0) as total, ISNULL(SUM(propina),0) as propina, ISNULL(SUM(total+propina),0) as totalconpropina,\r\n                                    ISNULL(SUM(nopersonas),0) as nopersonas,COUNT(folio) as cuentas , '",
													dateTime.ToString(Tools.strFormatoFechaLargo),
													"' from cheques where  idturno = '",
													text8,
													"' AND cierre is not null  and cancelado=0"
												});
												sqlDataReader2 = (SqlDataReader)sqlQuery4.execReader(text7);
												bool hasRows7 = sqlDataReader2.HasRows;
												if (hasRows7)
												{
													while (sqlDataReader2.Read())
													{
														string text10 = Conversions.ToString(sqlDataReader2[0]);
														string text11 = Conversions.ToString(sqlDataReader2[1]);
														string text12 = Conversions.ToString(sqlDataReader2[2]);
														string text13 = Conversions.ToString(sqlDataReader2[3]);
														string text14 = Conversions.ToString(sqlDataReader2[4]);
														string text15 = Conversions.ToString(sqlDataReader2[5]);
														string text16 = Conversions.ToString(sqlDataReader2[6]);
														string text17 = Conversions.ToString(sqlDataReader2[7]);
														string text18 = Conversions.ToString(sqlDataReader2[8]);
														string text19 = Conversions.ToString(sqlDataReader2[9]);
														string text20 = Conversions.ToString(sqlDataReader2[10]);
														string text21 = Conversions.ToString(sqlDataReader2[11]);
														text7 = string.Concat(new string[]
														{
															"Insert into ",
															Tools.BaseDatos_Modulo,
															".dbo.K (a,b,c,d,e,f,g,h,i,j,k,l,m)\r\n\r\n                                                    Values ('",
															Tools.Encriptar(text10.ToString().Trim()),
															"',\r\n                                                            '",
															Tools.Encriptar(text11.ToString().Trim()),
															"',\r\n                                                            '",
															Tools.Encriptar(text12.ToString().Trim()),
															"',\r\n                                                            '",
															Tools.Encriptar(text13.ToString().Trim()),
															"',\r\n                                                            '",
															Tools.Encriptar(text14.ToString().Trim()),
															"',\r\n                                                            '",
															Tools.Encriptar(text15.ToString().Trim()),
															"',\r\n                                                            '",
															Tools.Encriptar(text16.ToString().Trim()),
															"',\r\n                                                            '",
															Tools.Encriptar(text17.ToString().Trim()),
															"',\r\n                                                            '",
															Tools.Encriptar(text18.ToString().Trim()),
															"',                                        \r\n                                                            '",
															Tools.Encriptar(text19.ToString().Trim()),
															"',\r\n                                                            '",
															Tools.Encriptar(text20.ToString().Trim()),
															"',\r\n                                                            '",
															Tools.Encriptar(text21.ToString().Trim()),
															"',\r\n                                                            '",
															dateTime.ToString(Tools.strFormatoFechaLargo),
															"')"
														});
														sqlQuery4.execQuery(text7);
														this.progBar.Value = 26;
													}
													text7 = "   Select a.idproducto ,b.descripcion, a.precio,a.cantidad,a.hora  from cheqdet A\r\n                                                         Inner JOIN productos B on b.idproducto = a.idproducto where a.foliodet in  (select folio from cheques where idturno = '" + text8 + "' AND cierre is not null  and cancelado=0)";
													sqlDataReader2 = (SqlDataReader)sqlQuery4.execReader(text7);
													bool hasRows8 = sqlDataReader2.HasRows;
													if (hasRows8)
													{
														while (sqlDataReader2.Read())
														{
															string text22 = Conversions.ToString(sqlDataReader2[0]);
															string text23 = Conversions.ToString(sqlDataReader2[1]);
															string text24 = Conversions.ToString(sqlDataReader2[2]);
															string text25 = Conversions.ToString(sqlDataReader2[3]);
															DateTime dateTime2 = Conversions.ToDate(sqlDataReader2[4]);
															text7 = string.Concat(new string[]
															{
																"Insert into ",
																Tools.BaseDatos_Modulo,
																".dbo.J (a,b,c,d,e)\r\n                                                        Values ('",
																Tools.Encriptar(text22.ToString().Trim()),
																"',\r\n                                                                '",
																Tools.Encriptar(text23.ToString().Trim()),
																"',\r\n                                                                '",
																Tools.Encriptar(text24.ToString().Trim()),
																"',\r\n                                                                '",
																Tools.Encriptar(text25.ToString().Trim()),
																"',\r\n                                                                '",
																dateTime2.ToString(Tools.strFormatoFechaLargo),
																"')"
															});
															sqlQuery4.execQuery(text7);
															this.progBar.Value = 28;
														}
													}
												}
												sqlDataReader2.Close();
											}
											sqlDataReader4.Close();
										}
									}
									sqlDataReader3.Close();
								}
							}
						}
						finally
						{
							List<string>.Enumerator enumerator = default(List<string>.Enumerator);
							((IDisposable)enumerator).Dispose();
						}
						List<string> list2 = new List<string>();
						try
						{
							foreach (object obj5 in ((IEnumerable)this.dgvNotas.Rows))
							{
								DataGridViewRow dataGridViewRow = (DataGridViewRow)obj5;
								bool flag7 = Operators.ConditionalCompareObjectEqual(dataGridViewRow.Cells["Eliminar"].Value, true, false);
								if (flag7)
								{
									text5 = Conversions.ToString(Operators.AddObject(text5, dataGridViewRow.Cells["id_nota"].Value));
									text5 += ",";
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
						text5 = text5.Remove(text5.Length - 1, 1);
						text7 = string.Concat(new string[] { "select distinct (idturno) from turnos where apertura between '", text, "' and '", text2, "' and cierre is not null" });
						sqlDataReader2 = (SqlDataReader)sqlQuery4.execReader(text7);
						bool hasRows9 = sqlDataReader2.HasRows;
						if (hasRows9)
						{
							while (sqlDataReader2.Read())
							{
								list2.Add(Conversions.ToString(sqlDataReader2[0]));
							}
							sqlDataReader2.Close();
						}
						this.progBar.Value = 30;
						try
						{
							foreach (string text26 in list2)
							{
								SqlQuery sqlQuery5 = new SqlQuery();
								string text27 = "select n from H";
								SqlDataReader sqlDataReader5 = (SqlDataReader)sqlQuery_Conn.execReader_conn(text27);
								bool hasRows10 = sqlDataReader5.HasRows;
								if (hasRows10)
								{
									while (sqlDataReader5.Read())
									{
										bool flag8 = Operators.CompareString(Tools.Desencriptar(sqlDataReader5[0].ToString().Trim()), "1", false) == 0;
										if (flag8)
										{
											text27 = "delete from movsinv where idconcepto='SPV' and idturno ='" + text26 + "'";
											sqlQuery5.execQuery(text27);
										}
									}
								}
								try
								{
									foreach (object obj6 in ((IEnumerable)this.dgvNotas.Rows))
									{
										DataGridViewRow dataGridViewRow2 = (DataGridViewRow)obj6;
										bool flag9 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(dataGridViewRow2.Cells["Eliminar"].Value, true, false), Operators.CompareObjectGreater(dataGridViewRow2.Cells["Propina"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow2.Cells["Cancel."].Value, "No", false)));
										if (flag9)
										{
											string text28 = Conversions.ToString(dataGridViewRow2.Cells["Folio Cuenta"].Value);
											string text29 = Conversions.ToString(dataGridViewRow2.Cells["Folio Propina"].Value);
											string text30 = Conversions.ToString(dataGridViewRow2.Cells["Serie"].Value);
											bool flag10 = Operators.CompareString(text6, "Todas", false) == 0;
											if (flag10)
											{
												text7 = string.Concat(new string[]
												{
													"Update movtoscaja Set importe = importe - (Select propina from cheques where numcheque ='",
													text28.ToString(),
													"' and seriefolio='",
													text30,
													"') where folio=  '",
													text29,
													"'"
												});
												sqlQuery2.execQuery(text7);
											}
											bool flag11 = Operators.CompareString(text6, "Todas", false) != 0;
											if (flag11)
											{
												text7 = string.Concat(new string[]
												{
													"Update movtoscaja Set importe = importe - (Select propina from cheques where numcheque ='",
													text28.ToString(),
													"' and seriefolio = '",
													text6,
													"') where folio=  '",
													text29,
													"'"
												});
												sqlQuery2.execQuery(text7);
											}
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
								bool @checked = this.chkCtasCortesia.Checked;
								if (@checked)
								{
									bool flag12 = Operators.CompareString(text6, "Todas", false) == 0;
									if (flag12)
									{
										text7 = string.Concat(new string[]
										{
											"delete from  chequespagos where  folio in (SELECT folio from cheques where idturno in (\r\n                                        SELECT idturno FROM turnos \r\n                                        WHERE turnos.apertura BETWEEN '",
											text,
											"' AND '",
											text2,
											"' AND \r\n                                        cierre is not null and idempresa='",
											Tools.id_Empresa,
											"')\r\n                                        and idempresa='",
											Tools.id_Empresa,
											"' and cancelado='1' and descuento='100')"
										});
										sqlQuery4.execQuery(text7);
										text7 = string.Concat(new string[]
										{
											"delete from  cheqdet where  foliodet in (SELECT folio from cheques where idturno in (\r\n                                        SELECT idturno FROM turnos \r\n                                        WHERE turnos.apertura BETWEEN '",
											text,
											"' AND '",
											text2,
											"' AND \r\n                                        cierre is not null and idempresa='",
											Tools.id_Empresa,
											"')\r\n                                        and idempresa='",
											Tools.id_Empresa,
											"' and descuento='100')"
										});
										sqlQuery4.execQuery(text7);
										text7 = string.Concat(new string[]
										{
											"Delete from cheques where idturno in (\r\n                                        SELECT idturno FROM turnos \r\n                                        WHERE turnos.apertura BETWEEN '",
											text,
											"' AND '",
											text2,
											"' AND \r\n                                        cierre is not null and idempresa='",
											Tools.id_Empresa,
											"')\r\n                                        and idempresa='",
											Tools.id_Empresa,
											"' and descuento='100'"
										});
										sqlQuery4.execQuery(text7);
									}
									bool flag13 = Operators.CompareString(text6, "Todas", false) != 0;
									if (flag13)
									{
										text7 = string.Concat(new string[]
										{
											"Delete from  chequespagos where  folio in (SELECT folio from cheques where idturno in (\r\n                                        SELECT idturno FROM turnos \r\n                                        WHERE turnos.apertura BETWEEN '",
											text,
											"' AND '",
											text2,
											"' AND \r\n                                        cierre is not null and idempresa='",
											Tools.id_Empresa,
											"')\r\n                                        and idempresa='",
											Tools.id_Empresa,
											"' and descuento='100' and seriefolio = '",
											text6,
											"')"
										});
										sqlQuery4.execQuery(text7);
										text7 = string.Concat(new string[]
										{
											"Delete from  cheqdet where  foliodet in (SELECT folio from cheques where idturno in (\r\n                                        SELECT idturno FROM turnos \r\n                                        WHERE turnos.apertura BETWEEN '",
											text,
											"' AND '",
											text2,
											"' AND \r\n                                        cierre is not null and idempresa='",
											Tools.id_Empresa,
											"')\r\n                                        and idempresa='",
											Tools.id_Empresa,
											"' and descuento='100' and seriefolio = '",
											text6,
											"')"
										});
										sqlQuery4.execQuery(text7);
										text7 = string.Concat(new string[]
										{
											"Delete from cheques where  idturno in (\r\n                                        SELECT idturno FROM turnos \r\n                                        WHERE turnos.apertura BETWEEN '",
											text,
											"' AND '",
											text2,
											"' AND \r\n                                        cierre is not null and idempresa='",
											Tools.id_Empresa,
											"')\r\n                                        and idempresa='",
											Tools.id_Empresa,
											"' and descuento='100' and seriefolio = '",
											text6,
											"'"
										});
										sqlQuery4.execQuery(text7);
									}
								}
								bool checked2 = this.CheckBoxCuentasCanceladas.Checked;
								if (checked2)
								{
									bool flag14 = Operators.CompareString(text6, "Todas", false) == 0;
									if (flag14)
									{
										text7 = string.Concat(new string[]
										{
											"delete from  chequespagos where  folio in (SELECT folio from cheques where idturno in (\r\n                                        SELECT idturno FROM turnos \r\n                                        WHERE turnos.apertura BETWEEN '",
											text,
											"' AND '",
											text2,
											"' AND \r\n                                        cierre is not null and idempresa='",
											Tools.id_Empresa,
											"')\r\n                                        and idempresa='",
											Tools.id_Empresa,
											"' and cancelado='1')"
										});
										sqlQuery4.execQuery(text7);
										text7 = string.Concat(new string[]
										{
											"delete from  cheqdet where  foliodet in (SELECT folio from cheques where idturno in (\r\n                                        SELECT idturno FROM turnos \r\n                                        WHERE turnos.apertura BETWEEN '",
											text,
											"' AND '",
											text2,
											"' AND \r\n                                        cierre is not null and idempresa='",
											Tools.id_Empresa,
											"')\r\n                                        and idempresa='",
											Tools.id_Empresa,
											"' and cancelado='1')"
										});
										sqlQuery4.execQuery(text7);
										text7 = string.Concat(new string[]
										{
											"Delete from cheques where idturno in (\r\n                                        SELECT idturno FROM turnos \r\n                                        WHERE turnos.apertura BETWEEN '",
											text,
											"' AND '",
											text2,
											"' AND \r\n                                        cierre is not null and idempresa='",
											Tools.id_Empresa,
											"')\r\n                                        and idempresa='",
											Tools.id_Empresa,
											"' and cancelado='1'"
										});
										sqlQuery4.execQuery(text7);
									}
									bool flag15 = Operators.CompareString(text6, "Todas", false) != 0;
									if (flag15)
									{
										text7 = string.Concat(new string[]
										{
											"Delete from  chequespagos where  folio in (SELECT folio from cheques where idturno in (\r\n                                        SELECT idturno FROM turnos \r\n                                        WHERE turnos.apertura BETWEEN '",
											text,
											"' AND '",
											text2,
											"' AND \r\n                                        cierre is not null and idempresa='",
											Tools.id_Empresa,
											"')\r\n                                        and idempresa='",
											Tools.id_Empresa,
											"' and cancelado='1' and seriefolio = '",
											text6,
											"')"
										});
										sqlQuery4.execQuery(text7);
										text7 = string.Concat(new string[]
										{
											"Delete from  cheqdet where  foliodet in (SELECT folio from cheques where idturno in (\r\n                                        SELECT idturno FROM turnos \r\n                                        WHERE turnos.apertura BETWEEN '",
											text,
											"' AND '",
											text2,
											"' AND \r\n                                        cierre is not null and idempresa='",
											Tools.id_Empresa,
											"')\r\n                                        and idempresa='",
											Tools.id_Empresa,
											"' and cancelado='1' and seriefolio = '",
											text6,
											"')"
										});
										sqlQuery4.execQuery(text7);
										text7 = string.Concat(new string[]
										{
											"Delete from cheques where  idturno in (\r\n                                        SELECT idturno FROM turnos \r\n                                        WHERE turnos.apertura BETWEEN '",
											text,
											"' AND '",
											text2,
											"' AND \r\n                                        cierre is not null and idempresa='",
											Tools.id_Empresa,
											"')\r\n                                        and idempresa='",
											Tools.id_Empresa,
											"' and cancelado='1' and seriefolio = '",
											text6,
											"'"
										});
										sqlQuery4.execQuery(text7);
									}
								}
								this.progBar.Value = 50;
								bool checked3 = this.chkEliminaProp.Checked;
								if (checked3)
								{
									text7 = "delete from movtoscaja where idturno = '" + text26 + "' And  pagodepropina = 1";
									sqlQuery4.execQuery(text7);
									bool flag16 = Operators.CompareString(text6, "Todas", false) == 0;
									if (flag16)
									{
										text7 = "update cheques set propina=0 , propinafoliomovtocaja =0 where idturno='" + text26 + "'";
										sqlQuery4.execQuery(text7);
									}
									bool flag17 = Operators.CompareString(text6, "Todas", false) != 0;
									if (flag17)
									{
										text7 = string.Concat(new string[] { "update cheques set propina=0 , propinafoliomovtocaja =0 where idturno='", text26, "' and seriefolio = '", text6, "'" });
										sqlQuery4.execQuery(text7);
									}
								}
								else
								{
									text7 = "Select ISNULL(sum(importe),0) from movtoscaja Where idturno = '" + text26 + "' And  pagodepropina = 1";
									sqlDataReader2 = (SqlDataReader)sqlQuery4.execReader(text7);
									sqlDataReader2.Read();
									num = Conversions.ToDouble(sqlDataReader2[0]);
									sqlDataReader2.Close();
								}
								bool checked4 = this.chkEliminaRet.Checked;
								if (checked4)
								{
									text7 = "delete from movtoscaja Where idturno = '" + text26 + "' And pagodepropina <1";
									sqlQuery4.execQuery(text7);
								}
								bool flag18 = Conversions.ToDouble(this.txtImpAnterior.Text) != 0.0;
								if (flag18)
								{
									text7 = " delete from chequespagos where folio In (" + text5 + ")";
									sqlQuery4.execQuery(text7);
									text7 = "delete from cheqdet where foliodet In (" + text5 + ")";
									sqlQuery4.execQuery(text7);
									bool flag19 = Operators.CompareString(text6, "Todas", false) == 0;
									if (flag19)
									{
										text7 = "delete from cheques where folio In (" + text5 + ")";
										sqlQuery4.execQuery(text7);
									}
									bool flag20 = Operators.CompareString(text6, "Todas", false) != 0;
									if (flag20)
									{
										text7 = string.Concat(new string[] { "delete from cheques where folio In (", text5, ") and seriefolio = '", text6, "'" });
										sqlQuery4.execQuery(text7);
									}
								}
								this.progBar.Value = 60;
								bool flag21 = Operators.CompareString(text6, "Todas", false) != 0;
								if (flag21)
								{
									text7 = string.Concat(new string[]
									{
										"Select \r\n                            ISNULL(sum(efectivo),0),\r\n                            ISNULL(sum(tarjeta),0),\r\n                            ISNULL(sum(vales),0),\r\n                            ISNULL(sum(otros),0)\r\n                            from cheques WHERE idempresa='",
										Tools.id_Empresa,
										"' and  idturno = '",
										text26,
										"' and seriefolio = '",
										text6,
										"'"
									});
									sqlDataReader2 = (SqlDataReader)sqlQuery4.execReader(text7);
									sqlDataReader2.Read();
									double num2 = Conversions.ToDouble(Operators.SubtractObject(sqlDataReader2[0], num));
									double num3 = Conversions.ToDouble(sqlDataReader2[1]);
									double num4 = Conversions.ToDouble(sqlDataReader2[2]);
									double num5 = Conversions.ToDouble(sqlDataReader2[3]);
									double num6 = num2;
									text7 = string.Concat(new string[]
									{
										"Update turnos Set efectivo='",
										num6.ToString("N2"),
										"',tarjeta='",
										num3.ToString("N2"),
										"',vales='",
										num4.ToString("N2"),
										"', credito='",
										num5.ToString("N2"),
										"' Where idturno = '",
										text26,
										"'"
									});
									sqlQuery4.execQuery(text7);
								}
								bool flag22 = Operators.CompareString(text6, "Todas", false) == 0;
								if (flag22)
								{
									text7 = string.Concat(new string[]
									{
										"Select \r\n                            ISNULL(sum(efectivo),0),\r\n                            ISNULL(sum(tarjeta),0),\r\n                            ISNULL(sum(vales),0),\r\n                            ISNULL(sum(otros),0)\r\n                            from cheques WHERE idempresa='",
										Tools.id_Empresa,
										"' and  idturno = '",
										text26,
										"'"
									});
									sqlDataReader2 = (SqlDataReader)sqlQuery4.execReader(text7);
									sqlDataReader2.Read();
									double num2 = Conversions.ToDouble(Operators.SubtractObject(sqlDataReader2[0], num));
									double num3 = Conversions.ToDouble(sqlDataReader2[1]);
									double num4 = Conversions.ToDouble(sqlDataReader2[2]);
									double num5 = Conversions.ToDouble(sqlDataReader2[3]);
									double num6 = num2;
									text7 = string.Concat(new string[]
									{
										"Update turnos Set efectivo='",
										num6.ToString("N2"),
										"',tarjeta='",
										num3.ToString("N2"),
										"',vales='",
										num4.ToString("N2"),
										"', credito='",
										num5.ToString("N2"),
										"' Where idturno = '",
										text26,
										"'"
									});
									sqlQuery4.execQuery(text7);
								}
								bool checked5 = this.CheckBoxfondocaja.Checked;
								if (checked5)
								{
									text7 = "update turnos set fondo=0 Where idturno = '" + text26 + "'";
									sqlQuery4.execQuery(text7);
								}
							}
						}
						finally
						{
							List<string>.Enumerator enumerator3 = default(List<string>.Enumerator);
							((IDisposable)enumerator3).Dispose();
						}
						this.progBar.Value = 70;
						sqlDataReader2.Close();
						this.txtMinimo.Text = Conversions.ToString(0);
						this.txtDescto.Text = Conversions.ToString(0);
						string text31 = DateAndTime.Now.ToString(Tools.strFormatoFechaLargo);
						string text32 = this.txtCuentasModificar.Text;
						string text33 = this.txtCuentasTotal.Text;
						double num7 = Conversions.ToDouble(this.txtImpAnterior.Text);
						double num8 = Conversions.ToDouble(this.txtImpNuevo.Text);
						double num9 = Conversions.ToDouble(this.txtEfectivoAnt.Text);
						double num10 = Conversions.ToDouble(this.txtEfectivoFiscal.Text);
						double num11 = Conversions.ToDouble(this.txtVentaTarjeta.Text);
						double num12 = Conversions.ToDouble(this.txtDifTarjeta.Text);
						double num13 = Conversions.ToDouble(this.txtVentasOtros.Text);
						double num14 = Conversions.ToDouble(this.txtdifotros.Text);
						double num15 = Conversions.ToDouble(this.txtVales.Text);
						double num16 = Conversions.ToDouble(this.txtdifvales.Text);
						double num17 = Conversions.ToDouble(this.txtTotalPropinas.Text);
						double num18 = Conversions.ToDouble(this.txtPropinasNuevo.Text);
						string text34 = MyProject.Forms.main.lblNombreUsuario.Text;
						this.progBar.Value = 80;
						string text35 = this.cmbxEmpresa.Text;
						text7 = "Select h from H";
						sqlDataReader2 = (SqlDataReader)sqlQuery_Conn.execReader_conn(text7);
						bool hasRows11 = sqlDataReader2.HasRows;
						if (hasRows11)
						{
							while (sqlDataReader2.Read())
							{
								bool flag23 = Operators.CompareString(Tools.Desencriptar(sqlDataReader2[0].ToString().Trim()), "1", false) == 0;
								if (flag23)
								{
									try
									{
										text7 = string.Concat(new string[]
										{
											"Insert into I ( a ,b ,c ,d ,e ,f ,g ,h ,i ,j , k , l , m, n , o , p , q , r , s , t , u , w , x  )Values ( '",
											text31,
											"','",
											text,
											"','",
											text2,
											"','",
											Tools.Encriptar(this.txtCuentasTotal.Text.Trim()),
											"','",
											Tools.Encriptar(this.txtCuentasModificar.Text.Trim()),
											"','",
											Tools.Encriptar(this.txtImpAnterior.Text.Trim()),
											"','",
											Tools.Encriptar(this.txtImpNuevo.Text.Trim()),
											"','",
											Tools.Encriptar(this.txtEfectivoAnt.Text.Trim()),
											"','",
											Tools.Encriptar(this.txtEfectivoFiscal.Text.Trim()),
											"','",
											Tools.Encriptar(this.txtDifPorcen.Text.Trim()),
											"','",
											Tools.Encriptar(this.lbltipobarrido.Text.Trim()),
											"','",
											Tools.Encriptar(this.lblAfectadboreal.Text.Trim()),
											"','",
											Tools.Encriptar(this.cmbxEmpresa.Text.Trim()),
											"','",
											Tools.Encriptar(this.txtVentaTarjeta.Text.Trim()),
											"','",
											Tools.Encriptar(this.txtDifTarjeta.Text.Trim()),
											"','",
											Tools.Encriptar(this.txtVales.Text.Trim()),
											"','",
											Tools.Encriptar(this.txtdifvales.Text.Trim()),
											"','",
											Tools.Encriptar(this.txtVentasOtros.Text.Trim()),
											"','",
											Tools.Encriptar(this.txtdifotros.Text.Trim()),
											"','",
											Tools.Encriptar(this.txtTotalPropinas.Text.Trim()),
											"','",
											Tools.Encriptar(this.txtPropinasNuevo.Text.Trim()),
											"','",
											Tools.Encriptar(MyProject.Forms.main.lblNombreUsuario.Text.Trim()),
											"' , '",
											Tools.Encriptar(this.lblCOdigoUnicoCorte.Text).Trim(),
											"')"
										});
										sqlQuery_Conn.execQuery_conn(text7);
										this.InsertarCorteBitacora();
									}
									catch (Exception ex2)
									{
									}
								}
							}
							sqlDataReader2.Close();
						}
						try
						{
							text7 = "Delete from movtoscaja where importe <=0";
							sqlQuery2.execQuery(text7);
						}
						catch (Exception ex3)
						{
						}
						SqlQuery sqlQuery6 = new SqlQuery();
						string text36 = "Select f from H";
						SqlDataReader sqlDataReader6 = (SqlDataReader)sqlQuery_Conn.execReader_conn(text36);
						bool hasRows12 = sqlDataReader6.HasRows;
						if (hasRows12)
						{
							sqlDataReader6.Read();
							this.IFolioInirenumerar = Tools.Desencriptar(sqlDataReader6[0].ToString().Trim());
						}
						sqlDataReader6.Close();
						bool flag24 = Operators.CompareString(text6, "Todas", false) != 0;
						if (flag24)
						{
							frmAvisoDistintoTodas frmAvisoDistintoTodas = new frmAvisoDistintoTodas();
							frmAvisoDistintoTodas.ShowDialog();
							bool checked6 = this.chkRenumerar.Checked;
							if (checked6)
							{
								text7 = string.Concat(new string[] { "select count(*) from cheques where fecha >='", text, "' and  seriefolio = '", text6, "'" });
								sqlDataReader2 = (SqlDataReader)sqlQuery4.execReader(text7);
								bool hasRows13 = sqlDataReader2.HasRows;
								if (hasRows13)
								{
									sqlDataReader2.Read();
									int num19 = Conversions.ToInteger(sqlDataReader2[0]);
								}
								sqlDataReader2.Close();
								text7 = string.Concat(new string[]
								{
									"Select folio, numcheque, folionotadeconsumo  from cheques where numcheque >= ",
									this.IFolioInirenumerar.ToString(),
									" and  seriefolio = '",
									text6,
									"' order by fecha asc, folio asc"
								});
								sqlDataReader2 = (SqlDataReader)sqlQuery4.execReader(text7);
								bool hasRows14 = sqlDataReader2.HasRows;
								if (hasRows14)
								{
									object obj7 = this.IFolioInirenumerar;
									try
									{
									}
									catch (Exception ex4)
									{
									}
									while (sqlDataReader2.Read())
									{
										bool flag25 = Operators.ConditionalCompareObjectEqual(sqlDataReader2[2], 0, false);
										if (flag25)
										{
											text7 = string.Concat(new string[]
											{
												"update cheques Set numcheque = ",
												obj7.ToString(),
												" where folio = ",
												sqlDataReader2[0].ToString(),
												" and  seriefolio = '",
												text6,
												"'"
											});
										}
										else
										{
											text7 = string.Concat(new string[]
											{
												"update cheques Set numcheque = ",
												obj7.ToString(),
												", folionotadeconsumo = ",
												obj7.ToString(),
												" where folio = ",
												sqlDataReader2[0].ToString(),
												" and  seriefolio = '",
												text6,
												"'"
											});
										}
										sqlQuery4.execQuery(text7);
										obj7 = Operators.AddObject(obj7, 1);
									}
									sqlDataReader2.Close();
									text7 = "Select Case When Max(numcheque) is Null then 0 Else Max(numcheque) end from cheques where (seriefolio)= '" + text6 + "' ";
									sqlDataReader2 = (SqlDataReader)sqlQuery4.execReader(text7);
									sqlDataReader2.Read();
									text7 = string.Concat(new string[]
									{
										"Update folios set ultimofolio='",
										sqlDataReader2[0].ToString(),
										"' , ultimofolionotadeconsumo='",
										sqlDataReader2[0].ToString(),
										"' where (serie)='",
										text6,
										"'"
									});
									sqlQuery4.execQuery(text7);
									sqlDataReader2.Close();
								}
							}
						}
						bool flag26 = Operators.CompareString(text6, "Todas", false) == 0;
						if (flag26)
						{
							text7 = "DELETE FROM L";
							sqlQuery_Conn.execQuery_conn(text7);
							bool checked7 = this.chkRenumerar.Checked;
							if (checked7)
							{
								try
								{
									foreach (object obj8 in ((IEnumerable)this.DataGridFoliosRenumerar.Rows))
									{
										DataGridViewRow dataGridViewRow3 = (DataGridViewRow)obj8;
										string text37 = Conversions.ToString(dataGridViewRow3.Cells["Serie"].Value);
										string text38 = Conversions.ToString(dataGridViewRow3.Cells["Folio"].Value);
										text7 = string.Concat(new string[]
										{
											"INSERT INTO L VALUES ('",
											Tools.Encriptar(text37),
											"','",
											Tools.Encriptar(text38),
											"')"
										});
										sqlQuery_Conn.execQuery_conn(text7);
									}
								}
								finally
								{
									IEnumerator enumerator5 = default(IEnumerator);
									if (enumerator5 is IDisposable)
									{
										(enumerator5 as IDisposable).Dispose();
									}
								}
								frmAvisoTodas frmAvisoTodas = new frmAvisoTodas();
								frmAvisoTodas.ShowDialog();
								this.DataGridFoliosRenumerar.Rows.Clear();
								text7 = "SELECT a , b FROM L";
								sqlDataReader2 = (SqlDataReader)sqlQuery_Conn.execReader_conn(text7);
								bool hasRows15 = sqlDataReader2.HasRows;
								if (hasRows15)
								{
									this.iniciaGriSeriesFolios();
									while (sqlDataReader2.Read())
									{
										string text39 = Tools.Desencriptar(sqlDataReader2[0].ToString().Trim());
										string text40 = Tools.Desencriptar(sqlDataReader2[1].ToString().Trim());
										this.DataGridFoliosRenumerar.Rows.Add(new object[] { text39, text40 });
									}
								}
								text7 = "select count(*) from cheques where fecha >='" + text + "'";
								sqlDataReader2 = (SqlDataReader)sqlQuery4.execReader(text7);
								bool hasRows16 = sqlDataReader2.HasRows;
								if (hasRows16)
								{
									sqlDataReader2.Read();
									int num19 = Conversions.ToInteger(sqlDataReader2[0]);
								}
								sqlDataReader2.Close();
								try
								{
									foreach (object obj9 in ((IEnumerable)this.DataGridFoliosRenumerar.Rows))
									{
										DataGridViewRow dataGridViewRow4 = (DataGridViewRow)obj9;
										bool flag27 = Operators.ConditionalCompareObjectNotEqual(dataGridViewRow4.Cells["Folio"].Value, "", false);
										if (flag27)
										{
											string text37 = Conversions.ToString(dataGridViewRow4.Cells["Serie"].Value);
											string text38 = Conversions.ToString(dataGridViewRow4.Cells["Folio"].Value);
											text7 = string.Concat(new string[]
											{
												"Select  folio, numcheque, folionotadeconsumo  from cheques where numcheque >= ",
												text38.ToString(),
												" and seriefolio='",
												text37.ToString(),
												"'  order by fecha asc, folio asc"
											});
											sqlDataReader2 = (SqlDataReader)sqlQuery4.execReader(text7);
											bool hasRows17 = sqlDataReader2.HasRows;
											if (hasRows17)
											{
												object obj7 = text38;
												try
												{
												}
												catch (Exception ex5)
												{
												}
												while (sqlDataReader2.Read())
												{
													bool flag28 = Operators.ConditionalCompareObjectEqual(sqlDataReader2[2], 0, false);
													if (flag28)
													{
														text7 = ("update cheques Set numcheque = " + obj7.ToString() + " where folio = " + sqlDataReader2[0].ToString()) ?? "";
													}
													else
													{
														text7 = string.Concat(new string[]
														{
															"update cheques Set numcheque = ",
															obj7.ToString(),
															", folionotadeconsumo = ",
															obj7.ToString(),
															" where folio = ",
															sqlDataReader2[0].ToString()
														}) ?? "";
													}
													sqlQuery4.execQuery(text7);
													obj7 = Operators.AddObject(obj7, 1);
												}
												sqlDataReader2.Close();
											}
										}
									}
								}
								finally
								{
									IEnumerator enumerator6 = default(IEnumerator);
									if (enumerator6 is IDisposable)
									{
										(enumerator6 as IDisposable).Dispose();
									}
								}
								this.progBar.Value = 90;
								this.iniciaGriSeriesFolios();
								text7 = "select distinct serie from folios order by serie asc";
								sqlDataReader2 = (SqlDataReader)sqlQuery4.execReader(text7);
								bool hasRows18 = sqlDataReader2.HasRows;
								if (hasRows18)
								{
									while (sqlDataReader2.Read())
									{
										string text41 = Conversions.ToString(sqlDataReader2[0]);
										this.DataGridFoliosRenumerar.Rows.Add(new object[] { text41 });
									}
									sqlDataReader2.Close();
								}
								try
								{
									foreach (object obj10 in ((IEnumerable)this.DataGridFoliosRenumerar.Rows))
									{
										DataGridViewRow dataGridViewRow5 = (DataGridViewRow)obj10;
										string text42 = Conversions.ToString(dataGridViewRow5.Cells["Serie"].Value);
										text7 = "Select Case When Max(numcheque) is Null then 0 Else Max(numcheque) end from cheques where seriefolio = '" + text42 + "'";
										sqlDataReader2 = (SqlDataReader)sqlQuery4.execReader(text7);
										bool hasRows19 = sqlDataReader2.HasRows;
										if (hasRows19)
										{
											while (sqlDataReader2.Read())
											{
												string text43 = Conversions.ToString(sqlDataReader2[0]);
												dataGridViewRow5.Cells["Folio"].Value = text43;
												text7 = string.Concat(new string[]
												{
													"Update folios set ultimofolio='",
													sqlDataReader2[0].ToString(),
													"' , ultimofolionotadeconsumo='",
													sqlDataReader2[0].ToString(),
													"' where (serie) = '",
													text42,
													"'"
												});
												sqlQuery4.execQuery(text7);
											}
										}
									}
								}
								finally
								{
									IEnumerator enumerator7 = default(IEnumerator);
									if (enumerator7 is IDisposable)
									{
										(enumerator7 as IDisposable).Dispose();
									}
								}
							}
						}
						text7 = "Update Folios set UltimaOrden=0 , UltimofolioProduccion=0 where ultimofolio=0";
						sqlQuery4.execQuery(text7);
						this.progBar.Value = 100;
						Interaction.MsgBox("Proceso Finalizado, los totales se actualizaron en el software para restaurante!", MsgBoxStyle.OkOnly, null);
						this.iniciaGridFolio();
						this.progBar.Value = 0;
						this.habilitaControles(true);
						this.refrescaDatos();
					}
					bool flag29 = Operators.ConditionalCompareObjectEqual(obj4, MsgBoxResult.No, false);
					if (flag29)
					{
						return;
					}
				}
				bool flag30 = Operators.CompareString(this.lblTipoArchivo.Text, "ARCHIVO FISCAL", false) == 0;
				if (flag30)
				{
					object obj = "Se eliminarán " + this.FoliosSeleccionados() + " folio(s) del período " + this.dateFechaIni.Value.ToShortDateString() + " al " + this.dateFechaFin.Value.ToShortDateString() + ". Esta acción no se puede deshacer. ¿Deseas continuar?";
					object obj2 = 276;
					object obj3 = "ATENCIÓN!!!";
					object obj4 = Interaction.MsgBox(RuntimeHelpers.GetObjectValue(obj), (MsgBoxStyle)Conversions.ToInteger(obj2), RuntimeHelpers.GetObjectValue(obj3));
					bool flag31 = Operators.ConditionalCompareObjectEqual(obj4, MsgBoxResult.Yes, false);
					if (flag31)
					{
						string text3 = "Select ab from H";
						SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text3);
						bool hasRows20 = sqlDataReader.HasRows;
						if (hasRows20)
						{
							while (sqlDataReader.Read())
							{
								string text4 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
								bool flag32 = Operators.CompareString(text4, "1", false) == 0;
								if (flag32)
								{
									this.EnvioMail();
								}
							}
							sqlDataReader.Close();
						}
						this.progBar.Value = 10;
						this.habilitaControles(false);
						string text44 = "";
						double num20 = 0.0;
						SqlQuery sqlQuery7 = new SqlQuery();
						SqlQuery sqlQuery8 = new SqlQuery();
						string text45 = this.cmbxSerie.Text;
						SqlQuery sqlQuery9 = new SqlQuery();
						this.progBar.Value = 20;
						List<string> list3 = new List<string>();
						try
						{
							foreach (object obj11 in ((IEnumerable)this.dgvNotas.Rows))
							{
								DataGridViewRow dataGridViewRow6 = (DataGridViewRow)obj11;
								bool flag33 = Operators.ConditionalCompareObjectEqual(dataGridViewRow6.Cells["Eliminar"].Value, true, false);
								if (flag33)
								{
									text44 = Conversions.ToString(Operators.AddObject(text44, dataGridViewRow6.Cells["id_nota"].Value));
									text44 += ",";
								}
							}
						}
						finally
						{
							IEnumerator enumerator8 = default(IEnumerator);
							if (enumerator8 is IDisposable)
							{
								(enumerator8 as IDisposable).Dispose();
							}
						}
						text44 = text44.Remove(text44.Length - 1, 1);
						string text46 = string.Concat(new string[] { "select distinct (idturno) from turnosf where apertura between '", text, "' and '", text2, "' and cierre is not null" });
						SqlDataReader sqlDataReader2 = (SqlDataReader)sqlQuery9.execReader(text46);
						bool hasRows21 = sqlDataReader2.HasRows;
						if (hasRows21)
						{
							while (sqlDataReader2.Read())
							{
								list3.Add(Conversions.ToString(sqlDataReader2[0]));
							}
							sqlDataReader2.Close();
						}
						this.progBar.Value = 30;
						try
						{
							foreach (string text47 in list3)
							{
								SqlQuery sqlQuery10 = new SqlQuery();
								bool checked8 = this.chkCtasCortesia.Checked;
								if (checked8)
								{
									bool flag34 = Operators.CompareString(text45, "Todas", false) == 0;
									if (flag34)
									{
										text46 = string.Concat(new string[]
										{
											"delete from  chequespagosf where  folio in (SELECT folio from chequesf where idturno in (\r\n                                        SELECT idturno FROM turnosf \r\n                                        WHERE turnosf.apertura BETWEEN '",
											text,
											"' AND '",
											text2,
											"' AND \r\n                                        cierre is not null and idempresa='",
											Tools.id_Empresa,
											"')\r\n                                        and idempresa='",
											Tools.id_Empresa,
											"' and cancelado='1' and descuento='100')"
										});
										sqlQuery9.execQuery(text46);
										text46 = string.Concat(new string[]
										{
											"delete from  cheqdetf where  foliodet in (SELECT folio from chequesf where idturno in (\r\n                                        SELECT idturno FROM turnosf \r\n                                        WHERE turnosf.apertura BETWEEN '",
											text,
											"' AND '",
											text2,
											"' AND \r\n                                        cierre is not null and idempresa='",
											Tools.id_Empresa,
											"')\r\n                                        and idempresa='",
											Tools.id_Empresa,
											"' and descuento='100')"
										});
										sqlQuery9.execQuery(text46);
										text46 = string.Concat(new string[]
										{
											"Delete from chequesf where idturno in (\r\n                                        SELECT idturno FROM turnosf \r\n                                        WHERE turnosf.apertura BETWEEN '",
											text,
											"' AND '",
											text2,
											"' AND \r\n                                        cierre is not null and idempresa='",
											Tools.id_Empresa,
											"')\r\n                                        and idempresa='",
											Tools.id_Empresa,
											"' and descuento='100'"
										});
										sqlQuery9.execQuery(text46);
									}
									bool flag35 = Operators.CompareString(text45, "Todas", false) != 0;
									if (flag35)
									{
										text46 = string.Concat(new string[]
										{
											"Delete from  chequespagosf where  folio in (SELECT folio from chequesf where idturno in (\r\n                                        SELECT idturno FROM turnosf \r\n                                        WHERE turnosf.apertura BETWEEN '",
											text,
											"' AND '",
											text2,
											"' AND \r\n                                        cierre is not null and idempresa='",
											Tools.id_Empresa,
											"')\r\n                                        and idempresa='",
											Tools.id_Empresa,
											"' and descuento='100' and seriefolio = '",
											text45,
											"')"
										});
										sqlQuery9.execQuery(text46);
										text46 = string.Concat(new string[]
										{
											"Delete from  cheqdetf where  foliodet in (SELECT folio from chequesf where idturno in (\r\n                                        SELECT idturno FROM turnosf \r\n                                        WHERE turnosf.apertura BETWEEN '",
											text,
											"' AND '",
											text2,
											"' AND \r\n                                        cierre is not null and idempresa='",
											Tools.id_Empresa,
											"')\r\n                                        and idempresa='",
											Tools.id_Empresa,
											"' and descuento='100' and seriefolio = '",
											text45,
											"')"
										});
										sqlQuery9.execQuery(text46);
										text46 = string.Concat(new string[]
										{
											"Delete from chequesf where  idturno in (\r\n                                        SELECT idturno FROM turnosf \r\n                                        WHERE turnosf.apertura BETWEEN '",
											text,
											"' AND '",
											text2,
											"' AND \r\n                                        cierre is not null and idempresa='",
											Tools.id_Empresa,
											"')\r\n                                        and idempresa='",
											Tools.id_Empresa,
											"' and descuento='100' and seriefolio = '",
											text45,
											"'"
										});
										sqlQuery9.execQuery(text46);
									}
								}
								bool checked9 = this.CheckBoxCuentasCanceladas.Checked;
								if (checked9)
								{
									bool flag36 = Operators.CompareString(text45, "Todas", false) == 0;
									if (flag36)
									{
										text46 = string.Concat(new string[]
										{
											"delete from  chequespagosf where  folio in (SELECT folio from chequesf where idturno in (\r\n                                        SELECT idturno FROM turnosf \r\n                                        WHERE turnosf.apertura BETWEEN '",
											text,
											"' AND '",
											text2,
											"' AND \r\n                                        cierre is not null and idempresa='",
											Tools.id_Empresa,
											"')\r\n                                        and idempresa='",
											Tools.id_Empresa,
											"' and cancelado='1')"
										});
										sqlQuery9.execQuery(text46);
										text46 = string.Concat(new string[]
										{
											"delete from  cheqdetf where  foliodet in (SELECT folio from chequesf where idturno in (\r\n                                        SELECT idturno FROM turnosf \r\n                                        WHERE turnosf.apertura BETWEEN '",
											text,
											"' AND '",
											text2,
											"' AND \r\n                                        cierre is not null and idempresa='",
											Tools.id_Empresa,
											"')\r\n                                        and idempresa='",
											Tools.id_Empresa,
											"' and cancelado='1')"
										});
										sqlQuery9.execQuery(text46);
										text46 = string.Concat(new string[]
										{
											"Delete from chequesf where idturno in (\r\n                                        SELECT idturno FROM turnosf \r\n                                        WHERE turnosf.apertura BETWEEN '",
											text,
											"' AND '",
											text2,
											"' AND \r\n                                        cierre is not null and idempresa='",
											Tools.id_Empresa,
											"')\r\n                                        and idempresa='",
											Tools.id_Empresa,
											"' and cancelado='1'"
										});
										sqlQuery9.execQuery(text46);
									}
									bool flag37 = Operators.CompareString(text45, "Todas", false) != 0;
									if (flag37)
									{
										text46 = string.Concat(new string[]
										{
											"Delete from  chequespagosf where  folio in (SELECT folio from chequesf where idturno in (\r\n                                        SELECT idturno FROM turnosf \r\n                                        WHERE turnosf.apertura BETWEEN '",
											text,
											"' AND '",
											text2,
											"' AND \r\n                                        cierre is not null and idempresa='",
											Tools.id_Empresa,
											"')\r\n                                        and idempresa='",
											Tools.id_Empresa,
											"' and cancelado='1' and seriefolio = '",
											text45,
											"')"
										});
										sqlQuery9.execQuery(text46);
										text46 = string.Concat(new string[]
										{
											"Delete from  cheqdetf where  foliodet in (SELECT folio from chequesf where idturno in (\r\n                                        SELECT idturno FROM turnosf \r\n                                        WHERE turnosf.apertura BETWEEN '",
											text,
											"' AND '",
											text2,
											"' AND \r\n                                        cierre is not null and idempresa='",
											Tools.id_Empresa,
											"')\r\n                                        and idempresa='",
											Tools.id_Empresa,
											"' and cancelado='1' and seriefolio = '",
											text45,
											"')"
										});
										sqlQuery9.execQuery(text46);
										text46 = string.Concat(new string[]
										{
											"Delete from chequesf where  idturno in (\r\n                                        SELECT idturno FROM turnosf \r\n                                        WHERE turnosf.apertura BETWEEN '",
											text,
											"' AND '",
											text2,
											"' AND \r\n                                        cierre is not null and idempresa='",
											Tools.id_Empresa,
											"')\r\n                                        and idempresa='",
											Tools.id_Empresa,
											"' and cancelado='1' and seriefolio = '",
											text45,
											"'"
										});
										sqlQuery9.execQuery(text46);
									}
								}
								this.progBar.Value = 50;
								bool checked10 = this.chkEliminaProp.Checked;
								if (checked10)
								{
									bool flag38 = Operators.CompareString(text45, "Todas", false) == 0;
									if (flag38)
									{
										text46 = "update chequesf set propina=0 , propinafoliomovtocaja =0 where idturno='" + text47 + "'";
										sqlQuery9.execQuery(text46);
									}
									bool flag39 = Operators.CompareString(text45, "Todas", false) != 0;
									if (flag39)
									{
										text46 = string.Concat(new string[] { "update chequesf set propina=0 , propinafoliomovtocaja =0 where idturno='", text47, "' and seriefolio = '", text45, "'" });
										sqlQuery9.execQuery(text46);
									}
								}
								else
								{
									text46 = "Select ISNULL(sum(propina),0) from Chequesf Where idturno = '" + text47 + "' And  propinafoliomovtocaja <> '0'";
									sqlDataReader2 = (SqlDataReader)sqlQuery9.execReader(text46);
									sqlDataReader2.Read();
									num20 = Conversions.ToDouble(sqlDataReader2[0]);
									sqlDataReader2.Close();
								}
								bool checked11 = this.chkEliminaRet.Checked;
								if (checked11)
								{
								}
								bool flag40 = Conversions.ToDouble(this.txtImpAnterior.Text) != 0.0;
								if (flag40)
								{
									text46 = " delete from chequespagosf where folio In (" + text44 + ")";
									sqlQuery9.execQuery(text46);
									text46 = "delete from cheqdetf where foliodet In (" + text44 + ")";
									sqlQuery9.execQuery(text46);
									bool flag41 = Operators.CompareString(text45, "Todas", false) == 0;
									if (flag41)
									{
										text46 = "delete from chequesf where folio In (" + text44 + ")";
										sqlQuery9.execQuery(text46);
									}
									bool flag42 = Operators.CompareString(text45, "Todas", false) != 0;
									if (flag42)
									{
										text46 = string.Concat(new string[] { "delete from chequesf where folio In (", text44, ") and seriefolio = '", text45, "'" });
										sqlQuery9.execQuery(text46);
									}
								}
								this.progBar.Value = 60;
								bool flag43 = Operators.CompareString(text45, "Todas", false) != 0;
								if (flag43)
								{
									text46 = string.Concat(new string[]
									{
										"Select \r\n                            ISNULL(sum(efectivo),0),\r\n                            ISNULL(sum(tarjeta),0),\r\n                            ISNULL(sum(vales),0),\r\n                            ISNULL(sum(otros),0)\r\n                            from chequesf WHERE idempresa='",
										Tools.id_Empresa,
										"' and  idturno = '",
										text47,
										"' and seriefolio = '",
										text45,
										"'"
									});
									sqlDataReader2 = (SqlDataReader)sqlQuery9.execReader(text46);
									sqlDataReader2.Read();
									double num21 = Conversions.ToDouble(Operators.SubtractObject(sqlDataReader2[0], num20));
									double num22 = Conversions.ToDouble(sqlDataReader2[1]);
									double num23 = Conversions.ToDouble(sqlDataReader2[2]);
									double num24 = Conversions.ToDouble(sqlDataReader2[3]);
									double num25 = num21;
									text46 = string.Concat(new string[]
									{
										"Update turnosf Set efectivo='",
										num25.ToString("N2"),
										"',tarjeta='",
										num22.ToString("N2"),
										"',vales='",
										num23.ToString("N2"),
										"', credito='",
										num24.ToString("N2"),
										"' Where idturno = '",
										text47,
										"'"
									});
									sqlQuery9.execQuery(text46);
								}
								bool flag44 = Operators.CompareString(text45, "Todas", false) == 0;
								if (flag44)
								{
									text46 = string.Concat(new string[]
									{
										"Select \r\n                            ISNULL(sum(efectivo),0),\r\n                            ISNULL(sum(tarjeta),0),\r\n                            ISNULL(sum(vales),0),\r\n                            ISNULL(sum(otros),0)\r\n                            from chequesf WHERE idempresa='",
										Tools.id_Empresa,
										"' and  idturno = '",
										text47,
										"'"
									});
									sqlDataReader2 = (SqlDataReader)sqlQuery9.execReader(text46);
									sqlDataReader2.Read();
									double num21 = Conversions.ToDouble(Operators.SubtractObject(sqlDataReader2[0], num20));
									double num22 = Conversions.ToDouble(sqlDataReader2[1]);
									double num23 = Conversions.ToDouble(sqlDataReader2[2]);
									double num24 = Conversions.ToDouble(sqlDataReader2[3]);
									double num25 = num21;
									text46 = string.Concat(new string[]
									{
										"Update turnosf Set efectivo='",
										num25.ToString("N2"),
										"',tarjeta='",
										num22.ToString("N2"),
										"',vales='",
										num23.ToString("N2"),
										"', credito='",
										num24.ToString("N2"),
										"' Where idturno = '",
										text47,
										"'"
									});
									sqlQuery9.execQuery(text46);
								}
								bool checked12 = this.CheckBoxfondocaja.Checked;
								if (checked12)
								{
									text46 = "update turnosf set fondo=0 Where idturno = '" + text47 + "'";
									sqlQuery9.execQuery(text46);
								}
								text46 = "Update TurnosF set procesadoweb = '1' WHERE idturno = '" + text47 + "'";
								sqlQuery9.execQuery(text46);
							}
						}
						finally
						{
							List<string>.Enumerator enumerator9 = default(List<string>.Enumerator);
							((IDisposable)enumerator9).Dispose();
						}
						this.progBar.Value = 70;
						sqlDataReader2.Close();
						this.txtMinimo.Text = Conversions.ToString(0);
						this.txtDescto.Text = Conversions.ToString(0);
						string text48 = DateAndTime.Now.ToString(Tools.strFormatoFechaLargo);
						string text49 = this.txtCuentasModificar.Text;
						string text50 = this.txtCuentasTotal.Text;
						double num26 = Conversions.ToDouble(this.txtImpAnterior.Text);
						double num27 = Conversions.ToDouble(this.txtImpNuevo.Text);
						double num28 = Conversions.ToDouble(this.txtEfectivoAnt.Text);
						double num29 = Conversions.ToDouble(this.txtEfectivoFiscal.Text);
						double num30 = Conversions.ToDouble(this.txtVentaTarjeta.Text);
						double num31 = Conversions.ToDouble(this.txtDifTarjeta.Text);
						double num32 = Conversions.ToDouble(this.txtVentasOtros.Text);
						double num33 = Conversions.ToDouble(this.txtdifotros.Text);
						double num34 = Conversions.ToDouble(this.txtVales.Text);
						double num35 = Conversions.ToDouble(this.txtdifvales.Text);
						double num36 = Conversions.ToDouble(this.txtTotalPropinas.Text);
						double num37 = Conversions.ToDouble(this.txtPropinasNuevo.Text);
						string text51 = MyProject.Forms.main.lblNombreUsuario.Text;
						this.progBar.Value = 80;
						string text52 = this.cmbxEmpresa.Text;
						text46 = "Select h from H";
						sqlDataReader2 = (SqlDataReader)sqlQuery_Conn.execReader_conn(text46);
						bool hasRows22 = sqlDataReader2.HasRows;
						if (hasRows22)
						{
							while (sqlDataReader2.Read())
							{
								bool flag45 = Operators.CompareString(Tools.Desencriptar(sqlDataReader2[0].ToString().Trim()), "1", false) == 0;
								if (flag45)
								{
									try
									{
										text46 = string.Concat(new string[]
										{
											"Insert into I ( a ,b ,c ,d ,e ,f ,g ,h ,i ,j , k , l , m, n , o , p , q , r , s , t , u , w , x  )Values ( '",
											text48,
											"','",
											text,
											"','",
											text2,
											"','",
											Tools.Encriptar(this.txtCuentasTotal.Text.Trim()),
											"','",
											Tools.Encriptar(this.txtCuentasModificar.Text.Trim()),
											"','",
											Tools.Encriptar(this.txtImpAnterior.Text.Trim()),
											"','",
											Tools.Encriptar(this.txtImpNuevo.Text.Trim()),
											"','",
											Tools.Encriptar(this.txtEfectivoAnt.Text.Trim()),
											"','",
											Tools.Encriptar(this.txtEfectivoFiscal.Text.Trim()),
											"','",
											Tools.Encriptar(this.txtDifPorcen.Text.Trim()),
											"','",
											Tools.Encriptar(this.lbltipobarrido.Text.Trim()),
											"','",
											Tools.Encriptar(this.lblAfectadboreal.Text.Trim()),
											"','",
											Tools.Encriptar(this.cmbxEmpresa.Text.Trim()),
											"','",
											Tools.Encriptar(this.txtVentaTarjeta.Text.Trim()),
											"','",
											Tools.Encriptar(this.txtDifTarjeta.Text.Trim()),
											"','",
											Tools.Encriptar(this.txtVales.Text.Trim()),
											"','",
											Tools.Encriptar(this.txtdifvales.Text.Trim()),
											"','",
											Tools.Encriptar(this.txtVentasOtros.Text.Trim()),
											"','",
											Tools.Encriptar(this.txtdifotros.Text.Trim()),
											"','",
											Tools.Encriptar(this.txtTotalPropinas.Text.Trim()),
											"','",
											Tools.Encriptar(this.txtPropinasNuevo.Text.Trim()),
											"','",
											Tools.Encriptar(MyProject.Forms.main.lblNombreUsuario.Text.Trim()),
											"' , '",
											Tools.Encriptar(this.lblCOdigoUnicoCorte.Text).Trim(),
											"')"
										});
										sqlQuery_Conn.execQuery_conn(text46);
										this.InsertarCorteBitacora();
									}
									catch (Exception ex6)
									{
									}
								}
							}
							sqlDataReader2.Close();
						}
						SqlQuery sqlQuery11 = new SqlQuery();
						string text53 = "Select f from H";
						SqlDataReader sqlDataReader7 = (SqlDataReader)sqlQuery_Conn.execReader_conn(text53);
						bool hasRows23 = sqlDataReader7.HasRows;
						if (hasRows23)
						{
							sqlDataReader7.Read();
							this.IFolioInirenumerar = Tools.Desencriptar(sqlDataReader7[0].ToString().Trim());
						}
						sqlDataReader7.Close();
						bool flag46 = Operators.CompareString(text45, "Todas", false) != 0;
						if (flag46)
						{
							frmAvisoDistintoTodas frmAvisoDistintoTodas2 = new frmAvisoDistintoTodas();
							frmAvisoDistintoTodas2.ShowDialog();
							bool checked13 = this.chkRenumerar.Checked;
							if (checked13)
							{
								text46 = string.Concat(new string[] { "select count(*) from chequesf where fecha >='", text, "' and  seriefolio = '", text45, "'" });
								sqlDataReader2 = (SqlDataReader)sqlQuery9.execReader(text46);
								bool hasRows24 = sqlDataReader2.HasRows;
								if (hasRows24)
								{
									sqlDataReader2.Read();
									int num19 = Conversions.ToInteger(sqlDataReader2[0]);
								}
								sqlDataReader2.Close();
								text46 = string.Concat(new string[]
								{
									"Select folio, numcheque, folionotadeconsumo  from chequesf where numcheque >= ",
									this.IFolioInirenumerar.ToString(),
									" and  seriefolio = '",
									text45,
									"' order by fecha asc, folio asc"
								});
								sqlDataReader2 = (SqlDataReader)sqlQuery9.execReader(text46);
								bool hasRows25 = sqlDataReader2.HasRows;
								if (hasRows25)
								{
									object obj7 = this.IFolioInirenumerar;
									try
									{
									}
									catch (Exception ex7)
									{
									}
									while (sqlDataReader2.Read())
									{
										bool flag47 = Operators.ConditionalCompareObjectEqual(sqlDataReader2[2], 0, false);
										if (flag47)
										{
											text46 = string.Concat(new string[]
											{
												"update chequesf Set numcheque = ",
												obj7.ToString(),
												" where folio = ",
												sqlDataReader2[0].ToString(),
												" and  seriefolio = '",
												text45,
												"'"
											});
										}
										else
										{
											text46 = string.Concat(new string[]
											{
												"update chequesf Set numcheque = ",
												obj7.ToString(),
												", folionotadeconsumo = ",
												obj7.ToString(),
												" where folio = ",
												sqlDataReader2[0].ToString(),
												" and  seriefolio = '",
												text45,
												"'"
											});
										}
										sqlQuery9.execQuery(text46);
										obj7 = Operators.AddObject(obj7, 1);
									}
									sqlDataReader2.Close();
								}
							}
						}
						bool flag48 = Operators.CompareString(text45, "Todas", false) == 0;
						if (flag48)
						{
							text46 = "DELETE FROM L";
							sqlQuery_Conn.execQuery_conn(text46);
							bool checked14 = this.chkRenumerar.Checked;
							if (checked14)
							{
								try
								{
									foreach (object obj12 in ((IEnumerable)this.DataGridFoliosRenumerar.Rows))
									{
										DataGridViewRow dataGridViewRow7 = (DataGridViewRow)obj12;
										string text37 = Conversions.ToString(dataGridViewRow7.Cells["Serie"].Value);
										string text38 = Conversions.ToString(dataGridViewRow7.Cells["Folio"].Value);
										text46 = string.Concat(new string[]
										{
											"INSERT INTO L VALUES ('",
											Tools.Encriptar(text37),
											"','",
											Tools.Encriptar(text38),
											"')"
										});
										sqlQuery_Conn.execQuery_conn(text46);
									}
								}
								finally
								{
									IEnumerator enumerator10 = default(IEnumerator);
									if (enumerator10 is IDisposable)
									{
										(enumerator10 as IDisposable).Dispose();
									}
								}
								frmAvisoTodas frmAvisoTodas2 = new frmAvisoTodas();
								frmAvisoTodas2.ShowDialog();
								this.DataGridFoliosRenumerar.Rows.Clear();
								text46 = "SELECT a , b FROM L";
								sqlDataReader2 = (SqlDataReader)sqlQuery_Conn.execReader_conn(text46);
								bool hasRows26 = sqlDataReader2.HasRows;
								if (hasRows26)
								{
									this.iniciaGriSeriesFolios();
									while (sqlDataReader2.Read())
									{
										string text54 = Tools.Desencriptar(sqlDataReader2[0].ToString().Trim());
										string text55 = Tools.Desencriptar(sqlDataReader2[1].ToString().Trim());
										this.DataGridFoliosRenumerar.Rows.Add(new object[] { text54, text55 });
									}
								}
								text46 = "select count(*) from chequesf where fecha >='" + text + "'";
								sqlDataReader2 = (SqlDataReader)sqlQuery9.execReader(text46);
								bool hasRows27 = sqlDataReader2.HasRows;
								if (hasRows27)
								{
									sqlDataReader2.Read();
									int num19 = Conversions.ToInteger(sqlDataReader2[0]);
								}
								sqlDataReader2.Close();
								try
								{
									foreach (object obj13 in ((IEnumerable)this.DataGridFoliosRenumerar.Rows))
									{
										DataGridViewRow dataGridViewRow8 = (DataGridViewRow)obj13;
										bool flag49 = Operators.ConditionalCompareObjectNotEqual(dataGridViewRow8.Cells["Folio"].Value, "", false);
										if (flag49)
										{
											string text37 = Conversions.ToString(dataGridViewRow8.Cells["Serie"].Value);
											string text38 = Conversions.ToString(dataGridViewRow8.Cells["Folio"].Value);
											text46 = string.Concat(new string[]
											{
												"Select  folio, numcheque, folionotadeconsumo  from chequesf where numcheque >= ",
												text38.ToString(),
												" and seriefolio='",
												text37.ToString(),
												"'  order by fecha asc, folio asc"
											});
											sqlDataReader2 = (SqlDataReader)sqlQuery9.execReader(text46);
											bool hasRows28 = sqlDataReader2.HasRows;
											if (hasRows28)
											{
												object obj7 = text38;
												try
												{
												}
												catch (Exception ex8)
												{
												}
												while (sqlDataReader2.Read())
												{
													bool flag50 = Operators.ConditionalCompareObjectEqual(sqlDataReader2[2], 0, false);
													if (flag50)
													{
														text46 = ("update chequesf Set numcheque = " + obj7.ToString() + " where folio = " + sqlDataReader2[0].ToString()) ?? "";
													}
													else
													{
														text46 = string.Concat(new string[]
														{
															"update chequesf Set numcheque = ",
															obj7.ToString(),
															", folionotadeconsumo = ",
															obj7.ToString(),
															" where folio = ",
															sqlDataReader2[0].ToString()
														}) ?? "";
													}
													sqlQuery9.execQuery(text46);
													obj7 = Operators.AddObject(obj7, 1);
												}
												sqlDataReader2.Close();
											}
										}
									}
								}
								finally
								{
									IEnumerator enumerator11 = default(IEnumerator);
									if (enumerator11 is IDisposable)
									{
										(enumerator11 as IDisposable).Dispose();
									}
								}
								this.progBar.Value = 90;
							}
						}
						this.progBar.Value = 100;
						Interaction.MsgBox("Proceso Finalizado, los totales se actualizaron en el software para restaurante!", MsgBoxStyle.OkOnly, null);
						this.iniciaGridFolio();
						this.progBar.Value = 0;
						this.habilitaControles(true);
						this.refrescaDatos();
					}
					bool flag51 = Operators.ConditionalCompareObjectEqual(obj4, MsgBoxResult.No, false);
					if (flag51)
					{
					}
				}
			}
		}

		// Token: 0x06000BC6 RID: 3014 RVA: 0x00109390 File Offset: 0x00107790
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
				this.Button2.Enabled = true;
			}
			sqlDataReader.Close();
		}

		// Token: 0x06000BC7 RID: 3015 RVA: 0x0010967C File Offset: 0x00107A7C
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
						this.habilitaControles(false);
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
						this.dateFechaIni.Value = this.dateFechaIni.MinDate;
						this.dateFechaFin.Value = this.dateFechaFin.MinDate;
					}
				}
				else
				{
					this.habilitaControles(false);
					sqlDataReader.Close();
				}
			}
		}

		// Token: 0x06000BC8 RID: 3016 RVA: 0x000020A9 File Offset: 0x000004A9
		private void txtEfectivoAnt_TextChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x06000BC9 RID: 3017 RVA: 0x0005CF48 File Offset: 0x0005B348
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
			base.Hide();
		}

		// Token: 0x06000BCA RID: 3018 RVA: 0x000080E4 File Offset: 0x000064E4
		private void dgvNotas_MouseUp(object sender, MouseEventArgs e)
		{
			this.dgvNotas.ClearSelection();
		}

		// Token: 0x06000BCB RID: 3019 RVA: 0x000080F3 File Offset: 0x000064F3
		private void btnCancelar_Click(object sender, EventArgs e)
		{
			base.Hide();
		}

		// Token: 0x06000BCC RID: 3020 RVA: 0x000080FD File Offset: 0x000064FD
		private void txtDescto_TextChanged(object sender, EventArgs e)
		{
			this.txtMinimo.Text = Conversions.ToString(0);
		}

		// Token: 0x06000BCD RID: 3021 RVA: 0x00008112 File Offset: 0x00006512
		private void txtDescto_Click(object sender, EventArgs e)
		{
			this.txtMinimo.Text = Conversions.ToString(0);
			this.txtDescto.SelectAll();
		}

		// Token: 0x06000BCE RID: 3022 RVA: 0x00008133 File Offset: 0x00006533
		private void txtMinimo_TextChanged(object sender, EventArgs e)
		{
			this.txtDescto.Text = Conversions.ToString(0);
		}

		// Token: 0x06000BCF RID: 3023 RVA: 0x00008148 File Offset: 0x00006548
		private void txtMinimo_Click(object sender, EventArgs e)
		{
			this.txtDescto.Text = Conversions.ToString(0);
			this.txtMinimo.SelectAll();
		}

		// Token: 0x06000BD0 RID: 3024 RVA: 0x000020A9 File Offset: 0x000004A9
		private void txtventasinfacturar_TextChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x06000BD1 RID: 3025 RVA: 0x00008169 File Offset: 0x00006569
		private void BtnHorario_Click(object sender, EventArgs e)
		{
			this.BtnHorario.Enabled = false;
			this.dateHoraIni.Enabled = true;
			this.dateHoraFin.Enabled = true;
		}

		// Token: 0x06000BD2 RID: 3026 RVA: 0x000020A9 File Offset: 0x000004A9
		private void PictureBox2_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06000BD3 RID: 3027 RVA: 0x000020A9 File Offset: 0x000004A9
		private void PictureBox2_DoubleClick(object sender, EventArgs e)
		{
		}

		// Token: 0x06000BD4 RID: 3028 RVA: 0x000020A9 File Offset: 0x000004A9
		private void Panel2_Paint(object sender, PaintEventArgs e)
		{
		}

		// Token: 0x06000BD5 RID: 3029 RVA: 0x000020A9 File Offset: 0x000004A9
		private void Button1_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06000BD6 RID: 3030 RVA: 0x00008193 File Offset: 0x00006593
		private void PictureBox3_Click(object sender, EventArgs e)
		{
			this.Panelvercortes.Visible = false;
		}

		// Token: 0x06000BD7 RID: 3031 RVA: 0x000020A9 File Offset: 0x000004A9
		private void PictureBox4_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06000BD8 RID: 3032 RVA: 0x000020A9 File Offset: 0x000004A9
		private void groupPeriodo_Enter(object sender, EventArgs e)
		{
		}

		// Token: 0x06000BD9 RID: 3033 RVA: 0x000081A3 File Offset: 0x000065A3
		private void PictureBox6_Click(object sender, EventArgs e)
		{
			this.Panel1.Visible = true;
		}

		// Token: 0x06000BDA RID: 3034 RVA: 0x000081B3 File Offset: 0x000065B3
		private void PictureBox5_Click(object sender, EventArgs e)
		{
			this.Panel1.Visible = false;
		}

		// Token: 0x06000BDB RID: 3035 RVA: 0x000020A9 File Offset: 0x000004A9
		private void lblPorcentaje_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06000BDC RID: 3036 RVA: 0x000020A9 File Offset: 0x000004A9
		private void lblFolioIni_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06000BDD RID: 3037 RVA: 0x000020A9 File Offset: 0x000004A9
		private void dgvNotas_CellContentClick(object sender, DataGridViewCellEventArgs e)
		{
		}

		// Token: 0x06000BDE RID: 3038 RVA: 0x000081C3 File Offset: 0x000065C3
		private void btnCorteZ_Click(object sender, EventArgs e)
		{
			this.Panelvercortes.Visible = true;
		}

		// Token: 0x06000BDF RID: 3039 RVA: 0x00109948 File Offset: 0x00107D48
		private void Button1_Click_1(object sender, EventArgs e)
		{
			this.txtVales.Visible = true;
			this.txtVentasOtros.Visible = true;
			this.txtVentaTarjeta.Visible = true;
			this.lblventaenotros.Visible = true;
			this.lblVentaentarjeta.Visible = true;
			this.lblventaenVales.Visible = true;
			this.txtdifotros.Visible = true;
			this.txtDifTarjeta.Visible = true;
			this.txtdifvales.Visible = true;
			this.lbldifotros.Visible = true;
			this.lbldifTarjeta.Visible = true;
			this.lbldifvales.Visible = true;
		}

		// Token: 0x06000BE0 RID: 3040 RVA: 0x001099F4 File Offset: 0x00107DF4
		private void Button1_DoubleClick(object sender, EventArgs e)
		{
			this.txtVales.Visible = false;
			this.txtVentasOtros.Visible = false;
			this.txtVentaTarjeta.Visible = false;
			this.lblventaenotros.Visible = false;
			this.lblVentaentarjeta.Visible = false;
			this.lblventaenVales.Visible = false;
			this.txtdifotros.Visible = false;
			this.txtDifTarjeta.Visible = false;
			this.txtdifvales.Visible = false;
			this.lbldifotros.Visible = false;
			this.lbldifTarjeta.Visible = false;
			this.lbldifvales.Visible = false;
		}

		// Token: 0x06000BE1 RID: 3041 RVA: 0x000020A9 File Offset: 0x000004A9
		private void txtVentaFacturada_TextChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x06000BE2 RID: 3042 RVA: 0x00109AA0 File Offset: 0x00107EA0
		public void InsertarCorteBitacora()
		{
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			string text = string.Concat(new string[]
			{
				"INSERT INTO M (a , b , c , d , e , f , g , h , i , j , k , l , m , n , o , p , q , r , s , t , u , v , w , x , y , z , aa)\r\n\r\n                    Values (\r\n                    '",
				Tools.Encriptar(this.lblCOdigoUnicoCorte.Text).Trim(),
				"',\r\n                    '",
				Tools.Encriptar(this.lblcortefondoinicialanterior.Text).Trim(),
				"',\r\n                    '",
				Tools.Encriptar(this.lblcorteefectivoanterior.Text).Trim(),
				"',\r\n                    '",
				Tools.Encriptar(this.lblcortetarjetaanterior.Text).Trim(),
				"',\r\n                    '",
				Tools.Encriptar(this.lblcorteanteriorvales.Text).Trim(),
				"',\r\n                    '",
				Tools.Encriptar(this.lblcorteanteriorotros.Text).Trim(),
				"',\r\n                    '",
				Tools.Encriptar(this.lblcorteanteriordepositosenefectivo.Text).Trim(),
				"',\r\n                    '",
				Tools.Encriptar(this.lblcorteanteriorretirosefectivo.Text).Trim(),
				"',\r\n                    '",
				Tools.Encriptar(this.lblcorteanteriorpropinas.Text).Trim(),
				"',\r\n                    '",
				Tools.Encriptar(this.lblcorteanteriorsaldo.Text).Trim(),
				"',\r\n                    '",
				Tools.Encriptar(this.lblcorteanteriorefectivofinal.Text).Trim(),
				"',\r\n                    '",
				Tools.Encriptar(this.lblventaFacturada.Text).Trim(),
				"',\r\n                    '",
				Tools.Encriptar(this.lblventasinfacturarcorte.Text).Trim(),
				"',\r\n                    '",
				Tools.Encriptar(this.lblfacturapub.Text).Trim(),
				"',\r\n\r\n                    '",
				Tools.Encriptar(this.lblfondoinicialnuevo.Text).Trim(),
				"',\r\n                    '",
				Tools.Encriptar(this.lblcorteefectivonuevo.Text).Trim(),
				"',\r\n                    '",
				Tools.Encriptar(this.lblcortetarjetanuevo.Text).Trim(),
				"',\r\n                    '",
				Tools.Encriptar(this.lblcortenuevovales.Text).Trim(),
				"',\r\n                    '",
				Tools.Encriptar(this.lblcortenuevotros.Text).Trim(),
				"',\r\n                    '",
				Tools.Encriptar(this.lblcortenuevodepositos.Text).Trim(),
				"',\r\n                    '",
				Tools.Encriptar(this.lblcortenuevoretiros.Text).Trim(),
				"',\r\n                    '",
				Tools.Encriptar(this.lblpropinascortenuevo.Text).Trim(),
				"',\r\n                    '",
				Tools.Encriptar(this.lblsaldofinarlcortenuevo.Text).Trim(),
				"',\r\n                    '",
				Tools.Encriptar(this.lblEfectivonuevocorte.Text).Trim(),
				"',\r\n                    '",
				Tools.Encriptar(this.lblventafacturanew.Text).Trim(),
				"',\r\n                    '",
				Tools.Encriptar(this.lblventasinfacturarnew.Text).Trim(),
				"',\r\n                    '",
				Tools.Encriptar(this.lblventasinfacturarnew.Text).Trim(),
				"')"
			});
			sqlQuery_Conn.execQuery_conn(text);
		}

		// Token: 0x06000BE3 RID: 3043 RVA: 0x00109E60 File Offset: 0x00108260
		public void COdigoUnicoCOrteGenerar()
		{
			SqlQuery sqlQuery = new SqlQuery();
			string text = "Select \r\n\tCHAR(65 + ROUND( RAND()* 25, 0)) +\r\n\tCHAR(65 + ROUND( RAND()* 25, 0)) +\r\n\tCHAR(65 + ROUND( RAND()* 25, 0)) +\r\n\tCHAR(65 + ROUND( RAND()* 25, 0)) +\r\n\tCHAR(65 + ROUND( RAND()* 25, 0)) +\r\n\tCHAR(48 + ROUND( RAND()* 9, 0)) +\r\n\tCHAR(48 + ROUND( RAND()* 9, 0)) +\r\n\tCHAR(48 + ROUND( RAND()* 9, 0)) +\r\n\tCHAR(48 + ROUND( RAND()* 9, 0)) +\r\n\tCHAR(48 + ROUND( RAND()* 9, 0)) +\r\n\tCHAR(48 + ROUND( RAND()* 9, 0)) as 'Codigo Empresa'";
			SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery.execReader(text);
			bool flag = sqlDataReader.Read();
			if (flag)
			{
				string text2 = Conversions.ToString(sqlDataReader[0]);
				this.lblCOdigoUnicoCorte.Text = text2;
			}
			sqlDataReader.Close();
		}

		// Token: 0x06000BE4 RID: 3044 RVA: 0x00109EB8 File Offset: 0x001082B8
		private void Button2_Click(object sender, EventArgs e)
		{
			try
			{
				foreach (object obj in ((IEnumerable)this.dgvNotas.Rows))
				{
					DataGridViewRow dataGridViewRow = (DataGridViewRow)obj;
					DataRow dataRow = this.table.NewRow();
					dataRow["id_nota"] = RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells["id_nota"].Value);
					dataRow["Serie"] = RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells["Serie"].Value);
					int num = Conversions.ToInteger(dataGridViewRow.Cells["Folio Cuenta"].Value);
					dataRow["FolioCuenta"] = num;
					dataRow["Folio Nota Consumo"] = RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells["Folio Nota Consumo"].Value);
					dataRow["Mesa"] = RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells["Mesa"].Value);
					dataRow["Fecha"] = RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells["Fecha"].Value);
					dataRow["Cancel."] = RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells["Cancel."].Value);
					dataRow["Facturado"] = RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells["Facturado"].Value);
					dataRow["Descto %"] = RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells["Descto %"].Value);
					dataRow["Total Original"] = RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells["Total Original"].Value);
					dataRow["Prod. Eliminados"] = RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells["Prod. Eliminados"].Value);
					dataRow["Total con Descuento"] = RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells["Total con Descuento"].Value);
					dataRow["Efectivo"] = RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells["Efectivo"].Value);
					dataRow["Tarjeta"] = RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells["Tarjeta"].Value);
					dataRow["Vales"] = RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells["Vales"].Value);
					dataRow["Otros"] = RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells["Otros"].Value);
					dataRow["Folio Propina"] = RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells["Folio Propina"].Value);
					dataRow["Propina"] = RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells["Propina"].Value);
					dataRow["Eliminar"] = RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells["Eliminar"].Value);
					this.table.Rows.Add(dataRow);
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
			this.view = this.table.DefaultView;
			this.view.Sort = this.table.Columns["Serie"].ColumnName + " Asc, " + this.table.Columns["FolioCuenta"].ColumnName + " Asc";
			this.DataGridView1.DataSource = this.table;
			this.dgvNotas.Rows.Clear();
			try
			{
				foreach (object obj2 in ((IEnumerable)this.DataGridView1.Rows))
				{
					DataGridViewRow dataGridViewRow2 = (DataGridViewRow)obj2;
					string text = Conversions.ToString(dataGridViewRow2.Cells["id_nota"].Value);
					string text2 = Conversions.ToString(dataGridViewRow2.Cells["Serie"].Value);
					int num2 = Conversions.ToInteger(dataGridViewRow2.Cells["FolioCuenta"].Value);
					string text3 = Conversions.ToString(dataGridViewRow2.Cells["Folio Nota Consumo"].Value);
					string text4 = Conversions.ToString(dataGridViewRow2.Cells["Mesa"].Value);
					string text5 = Conversions.ToString(dataGridViewRow2.Cells["Fecha"].Value);
					string text6 = Conversions.ToString(dataGridViewRow2.Cells["Cancel."].Value);
					string text7 = Conversions.ToString(dataGridViewRow2.Cells["Facturado"].Value);
					string text8 = Conversions.ToString(dataGridViewRow2.Cells["Descto %"].Value);
					double num3 = Conversions.ToDouble(dataGridViewRow2.Cells["Total Original"].Value);
					string text9 = Conversions.ToString(dataGridViewRow2.Cells["Prod. Eliminados"].Value);
					string text10 = Conversions.ToString(dataGridViewRow2.Cells["Total con Descuento"].Value);
					double num4 = Conversions.ToDouble(dataGridViewRow2.Cells["Efectivo"].Value);
					double num5 = Conversions.ToDouble(dataGridViewRow2.Cells["Tarjeta"].Value);
					double num6 = Conversions.ToDouble(dataGridViewRow2.Cells["Vales"].Value);
					double num7 = Conversions.ToDouble(dataGridViewRow2.Cells["Otros"].Value);
					string text11 = Conversions.ToString(dataGridViewRow2.Cells["Folio Propina"].Value);
					double num8 = Conversions.ToDouble(dataGridViewRow2.Cells["Propina"].Value);
					string text12 = Conversions.ToString(dataGridViewRow2.Cells["Eliminar"].Value);
					this.dgvNotas.Rows.Add(new object[]
					{
						text, text2, num2, text3, text4, text5, text6, text7, text8, num3,
						text9, text10, num4, num5, num6, num7, text11, num8, text12
					});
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
			bool flag = Operators.CompareString(this.txtDescto.Text, "0", false) > 0;
			if (flag)
			{
				try
				{
					foreach (object obj3 in ((IEnumerable)this.dgvNotas.Rows))
					{
						DataGridViewRow dataGridViewRow3 = (DataGridViewRow)obj3;
						bool flag2 = Operators.ConditionalCompareObjectEqual(dataGridViewRow3.Cells["Eliminar"].Value, true, false);
						if (flag2)
						{
							dataGridViewRow3.DefaultCellStyle.BackColor = Color.Red;
							dataGridViewRow3.DefaultCellStyle.Font = new Font("Microsoft Sans Serif", 8f, FontStyle.Bold);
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
				this.dgvNotas.ClearSelection();
			}
			bool flag3 = Operators.CompareString(this.txtMinimo.Text, "0", false) > 0;
			if (flag3)
			{
				try
				{
					foreach (object obj4 in ((IEnumerable)this.dgvNotas.Rows))
					{
						DataGridViewRow dataGridViewRow4 = (DataGridViewRow)obj4;
						bool flag4 = Operators.ConditionalCompareObjectEqual(dataGridViewRow4.Cells["Eliminar"].Value, true, false);
						if (flag4)
						{
							dataGridViewRow4.DefaultCellStyle.BackColor = Color.Red;
							dataGridViewRow4.DefaultCellStyle.Font = new Font("Microsoft Sans Serif", 8f, FontStyle.Bold);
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
				this.dgvNotas.ClearSelection();
			}
			this.dgvNotas.ClearSelection();
			this.DataGridView1.DataSource = null;
			this.DataGridView1.Refresh();
			this.table.Clear();
		}

		// Token: 0x06000BE5 RID: 3045 RVA: 0x000020A9 File Offset: 0x000004A9
		private void dgvNotas_CellContextMenuStripChanged(object sender, DataGridViewCellEventArgs e)
		{
		}

		// Token: 0x06000BE6 RID: 3046 RVA: 0x0010A80C File Offset: 0x00108C0C
		public void SacandoDiferencias()
		{
			double num = Conversions.ToDouble(this.lblcortefondoinicialanterior.Text);
			double num2 = Conversions.ToDouble(this.lblfondoinicialnuevo.Text);
			double num3 = num - num2;
			this.lblFondoInicialDiferencia.Text = "$ " + num3.ToString("N2");
			this.lblFondoPorcentaje.Text = "% " + (100.0 / num * num3).ToString("N2");
			bool flag = Operators.CompareString(this.lblFondoPorcentaje.Text, "% NaN", false) == 0;
			if (flag)
			{
				this.lblFondoPorcentaje.Text = "% 0.00";
			}
			double num4 = Conversions.ToDouble(this.lblcorteefectivoanterior.Text);
			double num5 = Conversions.ToDouble(this.lblcorteefectivonuevo.Text);
			double num6 = num4 - num5;
			this.lblDiferenciaEfectivo.Text = "$ " + num6.ToString("N2");
			this.lblPorcentajeEfectivo.Text = "% " + (100.0 / num4 * num6).ToString("N2");
			bool flag2 = Operators.CompareString(this.lblPorcentajeEfectivo.Text, "% NaN", false) == 0;
			if (flag2)
			{
				this.lblPorcentajeEfectivo.Text = "% 0.00";
			}
			double num7 = Conversions.ToDouble(this.lblcortetarjetaanterior.Text);
			double num8 = Conversions.ToDouble(this.lblcortetarjetanuevo.Text);
			double num9 = num7 - num8;
			this.lblDiferenciaTarjeta.Text = "$ " + num9.ToString("N2");
			this.lblPorcentajeTarjeta.Text = "% " + (100.0 / num7 * num9).ToString("N2");
			bool flag3 = Operators.CompareString(this.lblPorcentajeTarjeta.Text, "% NaN", false) == 0;
			if (flag3)
			{
				this.lblPorcentajeTarjeta.Text = "% 0.00";
			}
			double num10 = Conversions.ToDouble(this.lblcorteanteriorvales.Text);
			double num11 = Conversions.ToDouble(this.lblcortenuevovales.Text);
			double num12 = num10 - num11;
			this.lblDiferenciaVales.Text = "$ " + num12.ToString("N2");
			double num13 = 100.0 / num10 * num12;
			this.lblPorcentajeVales.Text = "% " + num13.ToString("N2");
			bool flag4 = Operators.CompareString(this.lblPorcentajeVales.Text, "% NaN", false) == 0;
			if (flag4)
			{
				this.lblPorcentajeVales.Text = "% 0.00";
			}
			double num14 = Conversions.ToDouble(this.lblcorteanteriorotros.Text);
			double num15 = Conversions.ToDouble(this.lblcortenuevotros.Text);
			double num16 = num14 - num15;
			this.lblDiferenciaOtros.Text = "$ " + num16.ToString("N2");
			double num17 = 100.0 / num14 * num16;
			this.lblPorcentajeOtros.Text = "% " + num17.ToString("N2");
			bool flag5 = Operators.CompareString(this.lblPorcentajeOtros.Text, "% NaN", false) == 0;
			if (flag5)
			{
				this.lblPorcentajeOtros.Text = "% 0.00";
			}
			double num18 = Conversions.ToDouble(this.lblcorteanteriordepositosenefectivo.Text);
			double num19 = Conversions.ToDouble(this.lblcortenuevodepositos.Text);
			double num20 = num18 - num19;
			this.lblDiferenciaDepositos.Text = "$ " + num20.ToString("N2");
			double num21 = 100.0 / num18 * num20;
			this.lblPorcentajeDepositos.Text = "% " + num21.ToString("N2");
			bool flag6 = Operators.CompareString(this.lblPorcentajeDepositos.Text, "% NaN", false) == 0;
			if (flag6)
			{
				this.lblPorcentajeDepositos.Text = "% 0.00";
			}
			double num22 = Conversions.ToDouble(this.lblcorteanteriorretirosefectivo.Text);
			double num23 = Conversions.ToDouble(this.lblcortenuevoretiros.Text);
			double num24 = num22 - num23;
			this.lblDiferenciaRetiros.Text = "$ " + num24.ToString("N2");
			double num25 = 100.0 / num22 * num24;
			this.lblPorcentajeRetiros.Text = "% " + num25.ToString("N2");
			bool flag7 = Operators.CompareString(this.lblPorcentajeRetiros.Text, "% NaN", false) == 0;
			if (flag7)
			{
				this.lblPorcentajeRetiros.Text = "% 0.00";
			}
			double num26 = Conversions.ToDouble(this.lblcorteanteriorpropinas.Text);
			double num27 = Conversions.ToDouble(this.lblpropinascortenuevo.Text);
			double num28 = num26 - num27;
			this.lblDiferenciaPropinas.Text = "$ " + num28.ToString("N2");
			double num29 = 100.0 / num26 * num28;
			this.lblPorcentajePropinas.Text = "% " + num29.ToString("N2");
			bool flag8 = Operators.CompareString(this.lblPorcentajePropinas.Text, "% NaN", false) == 0;
			if (flag8)
			{
				this.lblPorcentajePropinas.Text = "% 0.00";
			}
			double num30 = Conversions.ToDouble(this.lblcorteanteriorsaldo.Text);
			double num31 = Conversions.ToDouble(this.lblsaldofinarlcortenuevo.Text);
			double num32 = num30 - num31;
			this.lblDiferenciaSaldoFInal.Text = "$ " + num32.ToString("N2");
			double num33 = 100.0 / num30 * num32;
			this.lblPorcentajeSaldoFInal.Text = "% " + num33.ToString("N2");
			bool flag9 = Operators.CompareString(this.lblPorcentajeSaldoFInal.Text, "% NaN", false) == 0;
			if (flag9)
			{
				this.lblPorcentajeSaldoFInal.Text = "% 0.00";
			}
			double num34 = Conversions.ToDouble(this.lblcorteanteriorefectivofinal.Text);
			double num35 = Conversions.ToDouble(this.lblEfectivonuevocorte.Text);
			double num36 = num34 - num35;
			this.lblDiferenciaEFEDeposito.Text = "$ " + num36.ToString("N2");
			double num37 = 100.0 / num34 * num36;
			this.lblPorcentajeEFEDeposito.Text = "% " + num37.ToString("N2");
			bool flag10 = Operators.CompareString(this.lblPorcentajeEFEDeposito.Text, "% NaN", false) == 0;
			if (flag10)
			{
				this.lblPorcentajeEFEDeposito.Text = "% 0.00";
			}
			double num38 = Conversions.ToDouble(this.lblventaFacturada.Text);
			double num39 = Conversions.ToDouble(this.lblventafacturanew.Text);
			double num40 = num38 - num39;
			this.lblDiferenciaVentaFacturada.Text = "$ " + num40.ToString("N2");
			double num41 = 100.0 / num38 * num40;
			this.lblPorcentajeVentaFacturada.Text = "% " + num41.ToString("N2");
			bool flag11 = Operators.CompareString(this.lblPorcentajeVentaFacturada.Text, "% NaN", false) == 0;
			if (flag11)
			{
				this.lblPorcentajeVentaFacturada.Text = "% 0.00";
			}
			double num42 = Conversions.ToDouble(this.lblventasinfacturarcorte.Text);
			double num43 = Conversions.ToDouble(this.lblventasinfacturarnew.Text);
			double num44 = num42 - num43;
			this.lblDiferenciaSinFacturada.Text = "$ " + num44.ToString("N2");
			double num45 = 100.0 / num42 * num44;
			this.lblPorcentajeSinFacturada.Text = "% " + num45.ToString("N2");
			bool flag12 = Operators.CompareString(this.lblPorcentajeSinFacturada.Text, "% NaN", false) == 0;
			if (flag12)
			{
				this.lblPorcentajeSinFacturada.Text = "% 0.00";
			}
			double num46 = Conversions.ToDouble(this.lblfacturapub.Text);
			double num47 = Conversions.ToDouble(this.lblfacturapubnew.Text);
			double num48 = num46 - num47;
			this.lblDiferenciaPublico.Text = "$ " + num48.ToString("N2");
			double num49 = 100.0 / num46 * num48;
			this.lblPorcentajePublico.Text = "% " + num49.ToString("N2");
			bool flag13 = Operators.CompareString(this.lblPorcentajePublico.Text, "% NaN", false) == 0;
			if (flag13)
			{
				this.lblPorcentajePublico.Text = "% 0.00";
			}
		}

		// Token: 0x06000BE7 RID: 3047 RVA: 0x0010B11C File Offset: 0x0010951C
		public void RecargarVentasFiscales()
		{
			string text = Conversions.ToDate(this.dateFechaIni.Text + " " + this.dateHoraIni.Text).ToString(Tools.strFormatoFechaLargo);
			string text2 = Conversions.ToDate(this.dateFechaFin.Text + " " + this.dateHoraFin.Text).ToString(Tools.strFormatoFechaLargo);
			SqlQuery sqlQuery = new SqlQuery();
			SqlQuery sqlQuery2 = new SqlQuery();
			List<string> list = new List<string>();
			string text3 = string.Concat(new string[] { "select distinct (idturno) from turnos where apertura between '", text, "' and '", text2, "' and cierre is not null" });
			SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery2.execReader(text3);
			bool hasRows = sqlDataReader.HasRows;
			if (hasRows)
			{
				while (sqlDataReader.Read())
				{
					list.Add(Conversions.ToString(sqlDataReader[0]));
				}
				sqlDataReader.Close();
			}
			try
			{
				foreach (string text4 in list)
				{
					text3 = "DELETE FROM turnosf WHERE idturno='" + text4 + "'";
					sqlQuery2.execQuery(text3);
					text3 = "SET IDENTITY_INSERT dbo.turnosf ON\r\n\r\n                                INSERT INTO turnosf  (idturnointerno , idturno  , fondo , apertura  , cierre , idestacion , cajero , efectivo , tarjeta , vales , credito , procesadoweb , idempresa , enviadoacentral , fechaenviado , usuarioenvio , offline , fondodolares)\r\n                                SELECT idturnointerno , idturno  , fondo , apertura  , cierre , idestacion , cajero , efectivo , tarjeta , vales , credito , '0' , idempresa , enviadoacentral , fechaenviado , usuarioenvio , offline , fondodolares \r\n                                from turnos WHERE idturno='" + text4 + "'\r\n                                    \r\n                                SET IDENTITY_INSERT dbo.turnosf OFF";
					sqlQuery2.execQuery(text3);
					text3 = "DELETE FROM chequesf WHERE idturno='" + text4 + "'";
					sqlQuery2.execQuery(text3);
					text3 = "SET IDENTITY_INSERT dbo.chequesf ON\r\n\r\n                               INSERT INTO chequesf\r\n                                           (folio,\r\n                                            seriefolio,\r\n                                            numcheque,\r\n                                            fecha,\r\n                                            salidarepartidor,\r\n                                            arriborepartidor,\r\n                                            cierre,\r\n                                            mesa,\r\n                                            nopersonas,\r\n                                            idmesero,\r\n                                            pagado,\r\n                                            cancelado,\r\n                                            impreso,\r\n                                            impresiones,\r\n                                            cambio,\r\n                                            descuento,\r\n                                            reabiertas,\r\n                                            razoncancelado,\r\n                                            orden,\r\n                                            facturado,\r\n                                            idcliente,\r\n                                            idarearestaurant,                                    \r\n                                            tipodeservicio,\r\n                                            idturno,\r\n                                            usuariocancelo,\r\n                                            comentariodescuento,\r\n                                            estacion,\r\n                                            cambiorepartidor,\r\n                                            usuariodescuento,\r\n                                            fechacancelado,\r\n                                            idtipodescuento,\r\n                                            numerotarjeta,\r\n                                            folionotadeconsumo,\r\n                                            notadeconsumo,\r\n                                            propinapagada,\r\n                                            propinafoliomovtocaja,\r\n                                            puntosmonederogenerados,\r\n                                            propinaincluida,\r\n                                            tarjetadescuento,\r\n                                            porcentajefac,\r\n                                            propinamanual,\r\n                                            usuariopago,\r\n                                            idclientefacturacion,\r\n                                            observaciones,\r\n                                            idclientedomicilio,\r\n                                            iddireccion,\r\n                                            telefonousadodomicilio,\r\n                                            totalarticulos,\r\n                                            subtotal,\r\n                                            subtotalsinimpuestos,\r\n                                            total,\r\n                                            totalconpropina,\r\n                                            totalimpuesto1,\r\n                                            cargo,\r\n                                            totalconcargo,\r\n                                            totalconpropinacargo,\r\n                                            descuentoimporte,\r\n                                            efectivo,\r\n                                            tarjeta,\r\n                                            vales,\r\n                                            otros,\r\n                                            propina,\r\n                                            propinatarjeta,\r\n                                            campoadicional1,\r\n                                            idreservacion,\r\n                                            idcomisionista,\r\n                                            importecomision,\r\n                                            comisionpagada,\r\n                                            fechapagocomision,\r\n                                            foliopagocomision,\r\n                                            tipoventarapida,\r\n                                            callcenter,\r\n                                            idordencompra,\r\n                                            idempresa,\r\n                                            totalsindescuento,\r\n                                            totalalimentos,\r\n                                            totalbebidas,\r\n                                            totalotros,\r\n                                            totaldescuentos,\r\n                                            totaldescuentoalimentos,\r\n                                            totaldescuentobebidas,\r\n                                            totaldescuentootros,\r\n                                            totalcortesias,\r\n                                            totalcortesiaalimentos,\r\n                                            totalcortesiabebidas,\r\n                                            totalcortesiaotros,\r\n                                            totaldescuentoycortesia,\r\n                                            totalalimentossindescuentos,\r\n                                            totalbebidassindescuentos,\r\n                                            totalotrossindescuentos,\r\n                                            descuentocriterio,\r\n                                            descuentomonedero,\r\n                                            idmenucomedor,\r\n                                            subtotalcondescuento,\r\n                                            comisionpax,\r\n                                            procesadointerfaz,\r\n                                            domicilioprogramado,\r\n                                            fechadomicilioprogramado,\r\n                                            numerocuenta,\r\n                                            codigo_unico_af,\r\n                                            EnviadoRW,\r\n                                            usuarioapertura,\r\n                                            autorizacionfolio,\r\n                                            fechalimiteemision,\r\n                                            totalimpuestod1,\r\n                                            totalimpuestod2,\r\n                                            totalimpuestod3,\r\n                                            idmotivocancela,\r\n                                            titulartarjetamonedero,\r\n                                            saldoanteriormonedero,\r\n                                            ncf,\r\n                                            idformadepagoDescuento,\r\n                                            titulartarjetamonederodescuento,\r\n                                            surveycode,\r\n                                            TKC_Authorization,\r\n                                            TKC_Cupon,\r\n                                            TKC_ExpirationDate,\r\n                                            TKC_Recompensa,\r\n                                            campoadicional2,\r\n                                            campoadicional3,\r\n                                            estrateca_CardNumber,\r\n                                            estrateca_VoucherText,\r\n                                            campoadicional4,\r\n                                            campoadicional5,\r\n                                            sacoa_CardNumber,\r\n                                            sacoa_credits,\r\n                                            estrateca_TypeDisccount,\r\n                                            estrateca_DiscountCode,\r\n                                            estrateca_DiscountID,\r\n                                            estrateca_DiscountAmount,\r\n                                            desc_imp_original,\r\n                                            donativo,\r\n                                            totalcondonativo,\r\n                                            totalconpropinacargodonativo,\r\n                                            orderreference,\r\n                                            appname,\r\n                                            paymentproviderid,\r\n                                            paymentprovider,\r\n                                            ChangeStatusSRX,\r\n                                            DateDownload,\r\n                                            empaquetado,\r\n                                            status_domicilio,\r\n                                            asignacion,\r\n                                            enviopagado,\r\n                                            sl_cupon_descuento,\r\n                                            sl_tipo_cupon,\r\n                                            sl_importe_descuento,\r\n                                            TUKI_CardNumber,\r\n                                            TUKI_AccumulatedPoints,\r\n                                            TUKI_CurrentPoints,\r\n                                            sl_num_cupones,\r\n                                            subtotal_ec,\r\n                                            total_ec,\r\n                                            totalconpropinacargo_ec,\r\n                                            mv_room,\r\n                                            mv_lastname)\r\n                            \r\n\r\n\r\n                                            SELECT folio,\r\n                                            seriefolio,\r\n                                            numcheque,\r\n                                            fecha,\r\n                                            salidarepartidor,\r\n                                            arriborepartidor,\r\n                                            cierre,\r\n                                            mesa,\r\n                                            nopersonas,\r\n                                            idmesero,\r\n                                            pagado,\r\n                                            cancelado,\r\n                                            impreso,\r\n                                            impresiones,\r\n                                            cambio,\r\n                                            descuento,\r\n                                            reabiertas,\r\n                                            razoncancelado,\r\n                                            orden,\r\n                                            facturado,\r\n                                            idcliente,\r\n                                            idarearestaurant,\r\n                                            tipodeservicio,\r\n                                            idturno,\r\n                                            usuariocancelo,\r\n                                            comentariodescuento,\r\n                                            estacion,\r\n                                            cambiorepartidor,\r\n                                            usuariodescuento,\r\n                                            fechacancelado,\r\n                                            idtipodescuento,\r\n                                            numerotarjeta,\r\n                                            folionotadeconsumo,\r\n                                            notadeconsumo,\r\n                                            propinapagada,\r\n                                            propinafoliomovtocaja,\r\n                                            puntosmonederogenerados,\r\n                                            propinaincluida,\r\n                                            tarjetadescuento,\r\n                                            porcentajefac,\r\n                                            propinamanual,\r\n                                            usuariopago,\r\n                                            idclientefacturacion,\r\n                                            observaciones,\r\n                                            idclientedomicilio,\r\n                                            iddireccion,\r\n                                            telefonousadodomicilio,\r\n                                            totalarticulos,\r\n                                            subtotal,\r\n                                            subtotalsinimpuestos,\r\n                                            total,\r\n                                            totalconpropina,\r\n                                            totalimpuesto1,\r\n                                            cargo,\r\n                                            totalconcargo,\r\n                                            totalconpropinacargo,\r\n                                            descuentoimporte,\r\n                                            efectivo,\r\n                                            tarjeta,\r\n                                            vales,\r\n                                            otros,\r\n                                            propina,\r\n                                            propinatarjeta,\r\n                                            campoadicional1,\r\n                                            idreservacion,\r\n                                            idcomisionista,\r\n                                            importecomision,\r\n                                            comisionpagada,\r\n                                            fechapagocomision,\r\n                                            foliopagocomision,\r\n                                            tipoventarapida,\r\n                                            callcenter,\r\n                                            idordencompra,\r\n                                            idempresa,\r\n                                            totalsindescuento,\r\n                                            totalalimentos,\r\n                                            totalbebidas,\r\n                                            totalotros,\r\n                                            totaldescuentos,\r\n                                            totaldescuentoalimentos,\r\n                                            totaldescuentobebidas,\r\n                                            totaldescuentootros,\r\n                                            totalcortesias,\r\n                                            totalcortesiaalimentos,\r\n                                            totalcortesiabebidas,\r\n                                            totalcortesiaotros,\r\n                                            totaldescuentoycortesia,\r\n                                            totalalimentossindescuentos,\r\n                                            totalbebidassindescuentos,\r\n                                            totalotrossindescuentos,\r\n                                            descuentocriterio,\r\n                                            descuentomonedero,\r\n                                            idmenucomedor,\r\n                                            subtotalcondescuento,\r\n                                            comisionpax,\r\n                                            procesadointerfaz,\r\n                                            domicilioprogramado,\r\n                                            fechadomicilioprogramado,\r\n                                            numerocuenta,\r\n                                            codigo_unico_af,\r\n                                            EnviadoRW,\r\n                                            usuarioapertura,\r\n                                            autorizacionfolio,\r\n                                            fechalimiteemision,\r\n                                            totalimpuestod1,\r\n                                            totalimpuestod2,\r\n                                            totalimpuestod3,\r\n                                            idmotivocancela,\r\n                                            titulartarjetamonedero,\r\n                                            saldoanteriormonedero,\r\n                                            ncf,\r\n                                            idformadepagoDescuento,\r\n                                            titulartarjetamonederodescuento,\r\n                                            surveycode,\r\n                                            TKC_Authorization,\r\n                                            TKC_Cupon,\r\n                                            TKC_ExpirationDate,\r\n                                            TKC_Recompensa,\r\n                                            campoadicional2,\r\n                                            campoadicional3,\r\n                                            estrateca_CardNumber,\r\n                                            estrateca_VoucherText,\r\n                                            campoadicional4,\r\n                                            campoadicional5,\r\n                                            sacoa_CardNumber,\r\n                                            sacoa_credits,\r\n                                            estrateca_TypeDisccount,\r\n                                            estrateca_DiscountCode,\r\n                                            estrateca_DiscountID,\r\n                                            estrateca_DiscountAmount,\r\n                                            desc_imp_original,\r\n                                            donativo,\r\n                                            totalcondonativo,\r\n                                            totalconpropinacargodonativo,\r\n                                            orderreference,\r\n                                            appname,\r\n                                            paymentproviderid,\r\n                                            paymentprovider,\r\n                                            ChangeStatusSRX,\r\n                                            DateDownload,\r\n                                            empaquetado,\r\n                                            status_domicilio,\r\n                                            asignacion,\r\n                                            enviopagado,\r\n                                            sl_cupon_descuento,\r\n                                            sl_tipo_cupon,\r\n                                            sl_importe_descuento,\r\n                                            TUKI_CardNumber,\r\n                                            TUKI_AccumulatedPoints,\r\n                                            TUKI_CurrentPoints,\r\n                                            sl_num_cupones,\r\n                                            subtotal_ec,\r\n                                            total_ec,\r\n                                            totalconpropinacargo_ec,\r\n                                            mv_room,\r\n                                            mv_lastname\r\n                                            from cheques WHERE idturno='" + text4 + "'\r\n                                    \r\n                                SET IDENTITY_INSERT dbo.chequesf OFF";
					sqlQuery2.execQuery(text3);
					text3 = "DELETE FROM CHEQDETF WHERE foliodet in (select folio FROM Cheques where idturno='" + text4 + "')";
					sqlQuery2.execQuery(text3);
					text3 = "INSERT INTO cheqdetf\r\n                               (foliodet,\r\n                               movimiento,\r\n                               comanda,\r\n                               cantidad,\r\n                               idproducto,\r\n                               descuento,\r\n                               precio,\r\n                               impuesto1,\r\n                               impuesto2,\r\n                               impuesto3,\r\n                               preciosinimpuestos,\r\n                               tiempo,\r\n                               hora,\r\n                               modificador,\r\n                               mitad,\r\n                               comentario,\r\n                               idestacion,\r\n                               usuariodescuento,\r\n                               comentariodescuento,\r\n                               idtipodescuento,\r\n                               horaproduccion,\r\n                               idproductocompuesto,\r\n                               productocompuestoprincipal,\r\n                               preciocatalogo,\r\n                               marcar,\r\n                               idmeseroproducto,\r\n                               prioridadproduccion,\r\n                               estatuspatin,\r\n                               idcortesia,\r\n                               numerotarjeta,\r\n                               llavemovto,\r\n                               idmovtobillar,\r\n                               estrateca_DiscountCode,\r\n                               estrateca_DiscountID,\r\n                               estrateca_DiscountAmount,\r\n                               preciosinimpuestos_ec,\r\n                               precio_ec,\r\n                               escargoarea)\r\n\r\n\r\n\r\n                               SELECT foliodet,\r\n                               movimiento,\r\n                               comanda,\r\n                               cantidad,\r\n                               idproducto,\r\n                               descuento,\r\n                               precio,\r\n                               impuesto1,\r\n                               impuesto2,\r\n                               impuesto3,\r\n                               preciosinimpuestos,\r\n                               tiempo,\r\n                               hora,\r\n                               modificador,\r\n                               mitad,\r\n                               comentario,\r\n                               idestacion,\r\n                               usuariodescuento,\r\n                               comentariodescuento,\r\n                               idtipodescuento,\r\n                               horaproduccion,\r\n                               idproductocompuesto,\r\n                               productocompuestoprincipal,\r\n                               preciocatalogo,\r\n                               marcar,\r\n                               idmeseroproducto,\r\n                               prioridadproduccion,\r\n                               estatuspatin,\r\n                               idcortesia,\r\n                               numerotarjeta,\r\n                               llavemovto,\r\n                               idmovtobillar,\r\n                               estrateca_DiscountCode,\r\n                               estrateca_DiscountID,\r\n                               estrateca_DiscountAmount,\r\n                               preciosinimpuestos_ec,\r\n                               precio_ec,\r\n                               escargoarea\r\n                               from cheqdet WHERE foliodet in (select folio from cheques where idturno='" + text4 + "' )        \r\n                              ";
					sqlQuery2.execQuery(text3);
					text3 = "DELETE FROM chequespagosf WHERE folio in (select folio FROM Cheques where idturno='" + text4 + "')";
					sqlQuery2.execQuery(text3);
					text3 = "INSERT INTO chequespagosf\r\n                             (folio,\r\n                              idformadepago,\r\n                              importe,\r\n                              propina,\r\n                              tipodecambio,\r\n                              referencia,\r\n                              sistema_envio,\r\n                              importe_ec,\r\n                              propina_ec)\r\n\r\n\r\n                              SELECT folio,\r\n                              idformadepago,\r\n                              importe,\r\n                              propina,\r\n                              tipodecambio,\r\n                              referencia,\r\n                              sistema_envio,\r\n                              importe_ec,\r\n                              propina_ec\r\n                              from chequespagos WHERE folio in (select folio from cheques where idturno='" + text4 + "' )        \r\n                              ";
					sqlQuery2.execQuery(text3);
				}
			}
			finally
			{
				List<string>.Enumerator enumerator = default(List<string>.Enumerator);
				((IDisposable)enumerator).Dispose();
			}
		}

		// Token: 0x04000573 RID: 1395
		private object iFolioInicial;

		// Token: 0x04000574 RID: 1396
		private object iNumChequeInicial;

		// Token: 0x04000575 RID: 1397
		private DataTable table;

		// Token: 0x04000576 RID: 1398
		private DataView view;

		// Token: 0x04000577 RID: 1399
		private string DifPorcentajeSin;

		// Token: 0x04000578 RID: 1400
		private string IFolioInirenumerar;
	}
}







