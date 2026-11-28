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
	// Token: 0x02000021 RID: 33
	[DesignerGenerated]
	public partial class FrmModificarTicket : Form
	{
		// Token: 0x06000CFD RID: 3325 RVA: 0x00008AC0 File Offset: 0x00006EC0
		public FrmModificarTicket()
		{
			base.Load += this.FrmModificarTicket_Load;
			this.InitializeComponent();
			Theme.Apply(this);
		}

		// Token: 0x1700057F RID: 1407
		// (get) Token: 0x06000D00 RID: 3328 RVA: 0x00008AE0 File Offset: 0x00006EE0
		// (set) Token: 0x06000D01 RID: 3329 RVA: 0x00008AEA File Offset: 0x00006EEA
		private GroupBox _GroupBox1;
		internal virtual GroupBox GroupBox1
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000580 RID: 1408
		// (get) Token: 0x06000D02 RID: 3330 RVA: 0x00008AF3 File Offset: 0x00006EF3
		// (set) Token: 0x06000D03 RID: 3331 RVA: 0x0011D7A0 File Offset: 0x0011BBA0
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

		// Token: 0x17000581 RID: 1409
		// (get) Token: 0x06000D04 RID: 3332 RVA: 0x00008AFD File Offset: 0x00006EFD
		// (set) Token: 0x06000D05 RID: 3333 RVA: 0x0011D7E4 File Offset: 0x0011BBE4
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

		// Token: 0x17000582 RID: 1410
		// (get) Token: 0x06000D06 RID: 3334 RVA: 0x00008B07 File Offset: 0x00006F07
		// (set) Token: 0x06000D07 RID: 3335 RVA: 0x00008B11 File Offset: 0x00006F11
		private Label _Label8;
		internal virtual Label Label8
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000583 RID: 1411
		// (get) Token: 0x06000D08 RID: 3336 RVA: 0x00008B1A File Offset: 0x00006F1A
		// (set) Token: 0x06000D09 RID: 3337 RVA: 0x00008B24 File Offset: 0x00006F24
		private TextBox _txtPropina;
		internal virtual TextBox txtPropina
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000584 RID: 1412
		// (get) Token: 0x06000D0A RID: 3338 RVA: 0x00008B2D File Offset: 0x00006F2D
		// (set) Token: 0x06000D0B RID: 3339 RVA: 0x00008B37 File Offset: 0x00006F37
		private Label _lblPropina;
		internal virtual Label lblPropina
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000585 RID: 1413
		// (get) Token: 0x06000D0C RID: 3340 RVA: 0x00008B40 File Offset: 0x00006F40
		// (set) Token: 0x06000D0D RID: 3341 RVA: 0x00008B4A File Offset: 0x00006F4A
		private TextBox _txtotros;
		internal virtual TextBox txtotros
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000586 RID: 1414
		// (get) Token: 0x06000D0E RID: 3342 RVA: 0x00008B53 File Offset: 0x00006F53
		// (set) Token: 0x06000D0F RID: 3343 RVA: 0x00008B5D File Offset: 0x00006F5D
		private Label _lblOtros;
		internal virtual Label lblOtros
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000587 RID: 1415
		// (get) Token: 0x06000D10 RID: 3344 RVA: 0x00008B66 File Offset: 0x00006F66
		// (set) Token: 0x06000D11 RID: 3345 RVA: 0x00008B70 File Offset: 0x00006F70
		private TextBox _txtvales;
		internal virtual TextBox txtvales
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000588 RID: 1416
		// (get) Token: 0x06000D12 RID: 3346 RVA: 0x00008B79 File Offset: 0x00006F79
		// (set) Token: 0x06000D13 RID: 3347 RVA: 0x00008B83 File Offset: 0x00006F83
		private Label _lblVales;
		internal virtual Label lblVales
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000589 RID: 1417
		// (get) Token: 0x06000D14 RID: 3348 RVA: 0x00008B8C File Offset: 0x00006F8C
		// (set) Token: 0x06000D15 RID: 3349 RVA: 0x00008B96 File Offset: 0x00006F96
		private TextBox _txtTarjeta;
		internal virtual TextBox txtTarjeta
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700058A RID: 1418
		// (get) Token: 0x06000D16 RID: 3350 RVA: 0x00008B9F File Offset: 0x00006F9F
		// (set) Token: 0x06000D17 RID: 3351 RVA: 0x00008BA9 File Offset: 0x00006FA9
		private Label _lbltarjeta;
		internal virtual Label lbltarjeta
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700058B RID: 1419
		// (get) Token: 0x06000D18 RID: 3352 RVA: 0x00008BB2 File Offset: 0x00006FB2
		// (set) Token: 0x06000D19 RID: 3353 RVA: 0x00008BBC File Offset: 0x00006FBC
		private TextBox _txtEfectivo;
		internal virtual TextBox txtEfectivo
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700058C RID: 1420
		// (get) Token: 0x06000D1A RID: 3354 RVA: 0x00008BC5 File Offset: 0x00006FC5
		// (set) Token: 0x06000D1B RID: 3355 RVA: 0x00008BCF File Offset: 0x00006FCF
		private Label _lblefectivo;
		internal virtual Label lblefectivo
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700058D RID: 1421
		// (get) Token: 0x06000D1C RID: 3356 RVA: 0x00008BD8 File Offset: 0x00006FD8
		// (set) Token: 0x06000D1D RID: 3357 RVA: 0x00008BE2 File Offset: 0x00006FE2
		private Label _Label19;
		internal virtual Label Label19
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700058E RID: 1422
		// (get) Token: 0x06000D1E RID: 3358 RVA: 0x00008BEB File Offset: 0x00006FEB
		// (set) Token: 0x06000D1F RID: 3359 RVA: 0x00008BF5 File Offset: 0x00006FF5
		private Label _lblEmpresa;
		internal virtual Label lblEmpresa
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700058F RID: 1423
		// (get) Token: 0x06000D20 RID: 3360 RVA: 0x00008BFE File Offset: 0x00006FFE
		// (set) Token: 0x06000D21 RID: 3361 RVA: 0x00008C08 File Offset: 0x00007008
		private ComboBox _ComboBoxIdEmpresa;
		internal virtual ComboBox ComboBoxIdEmpresa
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000590 RID: 1424
		// (get) Token: 0x06000D22 RID: 3362 RVA: 0x00008C11 File Offset: 0x00007011
		// (set) Token: 0x06000D23 RID: 3363 RVA: 0x0011D828 File Offset: 0x0011BC28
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

		// Token: 0x17000591 RID: 1425
		// (get) Token: 0x06000D24 RID: 3364 RVA: 0x00008C1B File Offset: 0x0000701B
		// (set) Token: 0x06000D25 RID: 3365 RVA: 0x00008C25 File Offset: 0x00007025
		private TextBox _txtSerie;
		internal virtual TextBox txtSerie
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000592 RID: 1426
		// (get) Token: 0x06000D26 RID: 3366 RVA: 0x00008C2E File Offset: 0x0000702E
		// (set) Token: 0x06000D27 RID: 3367 RVA: 0x0011D86C File Offset: 0x0011BC6C
		private TextBox _txtBuscarFolio;
		public virtual TextBox txtBuscarFolio
		{
			[CompilerGenerated]
			get
			{
				return this._txtBuscarFolio;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.txtBuscarFolio_TextChanged);
				EventHandler eventHandler2 = new EventHandler(this.txtBuscarFolio_Click);
				TextBox textBox = this._txtBuscarFolio;
				if (textBox != null)
				{
					textBox.TextChanged -= eventHandler;
					textBox.Click -= eventHandler2;
				}
				this._txtBuscarFolio = value;
				textBox = this._txtBuscarFolio;
				if (textBox != null)
				{
					textBox.TextChanged += eventHandler;
					textBox.Click += eventHandler2;
				}
			}
		}

		// Token: 0x17000593 RID: 1427
		// (get) Token: 0x06000D28 RID: 3368 RVA: 0x00008C38 File Offset: 0x00007038
		// (set) Token: 0x06000D29 RID: 3369 RVA: 0x00008C42 File Offset: 0x00007042
		private Label _lblSerie;
		internal virtual Label lblSerie
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000594 RID: 1428
		// (get) Token: 0x06000D2A RID: 3370 RVA: 0x00008C4B File Offset: 0x0000704B
		// (set) Token: 0x06000D2B RID: 3371 RVA: 0x00008C55 File Offset: 0x00007055
		private GroupBox _GroupBox2;
		internal virtual GroupBox GroupBox2
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000595 RID: 1429
		// (get) Token: 0x06000D2C RID: 3372 RVA: 0x00008C5E File Offset: 0x0000705E
		// (set) Token: 0x06000D2D RID: 3373 RVA: 0x00008C68 File Offset: 0x00007068
		private Label _Label3;
		internal virtual Label Label3
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000596 RID: 1430
		// (get) Token: 0x06000D2E RID: 3374 RVA: 0x00008C71 File Offset: 0x00007071
		// (set) Token: 0x06000D2F RID: 3375 RVA: 0x00008C7B File Offset: 0x0000707B
		private TextBox _txtTotal;
		internal virtual TextBox txtTotal
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000597 RID: 1431
		// (get) Token: 0x06000D30 RID: 3376 RVA: 0x00008C84 File Offset: 0x00007084
		// (set) Token: 0x06000D31 RID: 3377 RVA: 0x00008C8E File Offset: 0x0000708E
		private TextBox _txtSubtotal;
		internal virtual TextBox txtSubtotal
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000598 RID: 1432
		// (get) Token: 0x06000D32 RID: 3378 RVA: 0x00008C97 File Offset: 0x00007097
		// (set) Token: 0x06000D33 RID: 3379 RVA: 0x00008CA1 File Offset: 0x000070A1
		private Label _Label5;
		internal virtual Label Label5
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000599 RID: 1433
		// (get) Token: 0x06000D34 RID: 3380 RVA: 0x00008CAA File Offset: 0x000070AA
		// (set) Token: 0x06000D35 RID: 3381 RVA: 0x00008CB4 File Offset: 0x000070B4
		private TextBox _txtDescuento;
		internal virtual TextBox txtDescuento
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700059A RID: 1434
		// (get) Token: 0x06000D36 RID: 3382 RVA: 0x00008CBD File Offset: 0x000070BD
		// (set) Token: 0x06000D37 RID: 3383 RVA: 0x00008CC7 File Offset: 0x000070C7
		private Label _Label4;
		internal virtual Label Label4
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700059B RID: 1435
		// (get) Token: 0x06000D38 RID: 3384 RVA: 0x00008CD0 File Offset: 0x000070D0
		// (set) Token: 0x06000D39 RID: 3385 RVA: 0x00008CDA File Offset: 0x000070DA
		private Label _Label2;
		internal virtual Label Label2
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700059C RID: 1436
		// (get) Token: 0x06000D3A RID: 3386 RVA: 0x00008CE3 File Offset: 0x000070E3
		// (set) Token: 0x06000D3B RID: 3387 RVA: 0x00008CED File Offset: 0x000070ED
		private Panel _PanelVariables;
		internal virtual Panel PanelVariables
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700059D RID: 1437
		// (get) Token: 0x06000D3C RID: 3388 RVA: 0x00008CF6 File Offset: 0x000070F6
		// (set) Token: 0x06000D3D RID: 3389 RVA: 0x00008D00 File Offset: 0x00007100
		private Label _lblEfectivoTurno1;
		internal virtual Label lblEfectivoTurno1
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700059E RID: 1438
		// (get) Token: 0x06000D3E RID: 3390 RVA: 0x00008D09 File Offset: 0x00007109
		// (set) Token: 0x06000D3F RID: 3391 RVA: 0x00008D13 File Offset: 0x00007113
		private DateTimePicker _dateHoraFin;
		internal virtual DateTimePicker dateHoraFin
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700059F RID: 1439
		// (get) Token: 0x06000D40 RID: 3392 RVA: 0x00008D1C File Offset: 0x0000711C
		// (set) Token: 0x06000D41 RID: 3393 RVA: 0x00008D26 File Offset: 0x00007126
		private DateTimePicker _dateHoraIni;
		internal virtual DateTimePicker dateHoraIni
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170005A0 RID: 1440
		// (get) Token: 0x06000D42 RID: 3394 RVA: 0x00008D2F File Offset: 0x0000712F
		// (set) Token: 0x06000D43 RID: 3395 RVA: 0x00008D39 File Offset: 0x00007139
		private Label _Label10;
		internal virtual Label Label10
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170005A1 RID: 1441
		// (get) Token: 0x06000D44 RID: 3396 RVA: 0x00008D42 File Offset: 0x00007142
		// (set) Token: 0x06000D45 RID: 3397 RVA: 0x00008D4C File Offset: 0x0000714C
		private Label _Label11;
		internal virtual Label Label11
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170005A2 RID: 1442
		// (get) Token: 0x06000D46 RID: 3398 RVA: 0x00008D55 File Offset: 0x00007155
		// (set) Token: 0x06000D47 RID: 3399 RVA: 0x00008D5F File Offset: 0x0000715F
		private Label _lblTotalOtrosSinDescuento;
		internal virtual Label lblTotalOtrosSinDescuento
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170005A3 RID: 1443
		// (get) Token: 0x06000D48 RID: 3400 RVA: 0x00008D68 File Offset: 0x00007168
		// (set) Token: 0x06000D49 RID: 3401 RVA: 0x00008D72 File Offset: 0x00007172
		private Label _lblTotalOtros;
		internal virtual Label lblTotalOtros
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170005A4 RID: 1444
		// (get) Token: 0x06000D4A RID: 3402 RVA: 0x00008D7B File Offset: 0x0000717B
		// (set) Token: 0x06000D4B RID: 3403 RVA: 0x00008D85 File Offset: 0x00007185
		private Label _lblTotalBebidasDesc;
		internal virtual Label lblTotalBebidasDesc
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170005A5 RID: 1445
		// (get) Token: 0x06000D4C RID: 3404 RVA: 0x00008D8E File Offset: 0x0000718E
		// (set) Token: 0x06000D4D RID: 3405 RVA: 0x00008D98 File Offset: 0x00007198
		private Label _lblTotalAlimentos;
		internal virtual Label lblTotalAlimentos
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170005A6 RID: 1446
		// (get) Token: 0x06000D4E RID: 3406 RVA: 0x00008DA1 File Offset: 0x000071A1
		// (set) Token: 0x06000D4F RID: 3407 RVA: 0x00008DAB File Offset: 0x000071AB
		private Label _lblTotalAlimentosDescuento;
		internal virtual Label lblTotalAlimentosDescuento
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170005A7 RID: 1447
		// (get) Token: 0x06000D50 RID: 3408 RVA: 0x00008DB4 File Offset: 0x000071B4
		// (set) Token: 0x06000D51 RID: 3409 RVA: 0x00008DBE File Offset: 0x000071BE
		private Label _lblTotalBebidas;
		internal virtual Label lblTotalBebidas
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170005A8 RID: 1448
		// (get) Token: 0x06000D52 RID: 3410 RVA: 0x00008DC7 File Offset: 0x000071C7
		// (set) Token: 0x06000D53 RID: 3411 RVA: 0x00008DD1 File Offset: 0x000071D1
		private Label _lblFechadelProducto;
		internal virtual Label lblFechadelProducto
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170005A9 RID: 1449
		// (get) Token: 0x06000D54 RID: 3412 RVA: 0x00008DDA File Offset: 0x000071DA
		// (set) Token: 0x06000D55 RID: 3413 RVA: 0x00008DE4 File Offset: 0x000071E4
		private Label _lblidFoliodet;
		internal virtual Label lblidFoliodet
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170005AA RID: 1450
		// (get) Token: 0x06000D56 RID: 3414 RVA: 0x00008DED File Offset: 0x000071ED
		// (set) Token: 0x06000D57 RID: 3415 RVA: 0x00008DF7 File Offset: 0x000071F7
		private Label _lblContarFilas;
		internal virtual Label lblContarFilas
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170005AB RID: 1451
		// (get) Token: 0x06000D58 RID: 3416 RVA: 0x00008E00 File Offset: 0x00007200
		// (set) Token: 0x06000D59 RID: 3417 RVA: 0x00008E0A File Offset: 0x0000720A
		private CheckBox _chkRenumerar;
		internal virtual CheckBox chkRenumerar
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170005AC RID: 1452
		// (get) Token: 0x06000D5A RID: 3418 RVA: 0x00008E13 File Offset: 0x00007213
		// (set) Token: 0x06000D5B RID: 3419 RVA: 0x00008E1D File Offset: 0x0000721D
		private Label _lblIdEstacion;
		internal virtual Label lblIdEstacion
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170005AD RID: 1453
		// (get) Token: 0x06000D5C RID: 3420 RVA: 0x00008E26 File Offset: 0x00007226
		// (set) Token: 0x06000D5D RID: 3421 RVA: 0x00008E30 File Offset: 0x00007230
		private Label _lblRefolear;
		internal virtual Label lblRefolear
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170005AE RID: 1454
		// (get) Token: 0x06000D5E RID: 3422 RVA: 0x00008E39 File Offset: 0x00007239
		// (set) Token: 0x06000D5F RID: 3423 RVA: 0x00008E43 File Offset: 0x00007243
		private Label _lblMesero;
		internal virtual Label lblMesero
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170005AF RID: 1455
		// (get) Token: 0x06000D60 RID: 3424 RVA: 0x00008E4C File Offset: 0x0000724C
		// (set) Token: 0x06000D61 RID: 3425 RVA: 0x00008E56 File Offset: 0x00007256
		private Panel _Panel4;
		internal virtual Panel Panel4
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170005B0 RID: 1456
		// (get) Token: 0x06000D62 RID: 3426 RVA: 0x00008E5F File Offset: 0x0000725F
		// (set) Token: 0x06000D63 RID: 3427 RVA: 0x0011D8CC File Offset: 0x0011BCCC
		private PictureBox _btnEliminarProducto;
		internal virtual PictureBox btnEliminarProducto
		{
			[CompilerGenerated]
			get
			{
				return this._btnEliminarProducto;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.btnEliminarProducto_Click);
				PictureBox pictureBox = this._btnEliminarProducto;
				if (pictureBox != null)
				{
					pictureBox.Click -= eventHandler;
				}
				this._btnEliminarProducto = value;
				pictureBox = this._btnEliminarProducto;
				if (pictureBox != null)
				{
					pictureBox.Click += eventHandler;
				}
			}
		}

		// Token: 0x170005B1 RID: 1457
		// (get) Token: 0x06000D64 RID: 3428 RVA: 0x00008E69 File Offset: 0x00007269
		// (set) Token: 0x06000D65 RID: 3429 RVA: 0x0011D910 File Offset: 0x0011BD10
		private PictureBox _BtnAgregarProducto;
		internal virtual PictureBox BtnAgregarProducto
		{
			[CompilerGenerated]
			get
			{
				return this._BtnAgregarProducto;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.BtnAgregarProducto_Click);
				PictureBox pictureBox = this._BtnAgregarProducto;
				if (pictureBox != null)
				{
					pictureBox.Click -= eventHandler;
				}
				this._BtnAgregarProducto = value;
				pictureBox = this._BtnAgregarProducto;
				if (pictureBox != null)
				{
					pictureBox.Click += eventHandler;
				}
			}
		}

		// Token: 0x170005B2 RID: 1458
		// (get) Token: 0x06000D66 RID: 3430 RVA: 0x00008E73 File Offset: 0x00007273
		// (set) Token: 0x06000D67 RID: 3431 RVA: 0x0011D954 File Offset: 0x0011BD54
		private PictureBox _BtnVolver;
		internal virtual PictureBox BtnVolver
		{
			[CompilerGenerated]
			get
			{
				return this._BtnVolver;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.BtnVolver_Click);
				PictureBox pictureBox = this._BtnVolver;
				if (pictureBox != null)
				{
					pictureBox.Click -= eventHandler;
				}
				this._BtnVolver = value;
				pictureBox = this._BtnVolver;
				if (pictureBox != null)
				{
					pictureBox.Click += eventHandler;
				}
			}
		}

		// Token: 0x170005B3 RID: 1459
		// (get) Token: 0x06000D68 RID: 3432 RVA: 0x00008E7D File Offset: 0x0000727D
		// (set) Token: 0x06000D69 RID: 3433 RVA: 0x00008E87 File Offset: 0x00007287
		private Panel _Panel16;
		internal virtual Panel Panel16
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170005B4 RID: 1460
		// (get) Token: 0x06000D6A RID: 3434 RVA: 0x00008E90 File Offset: 0x00007290
		// (set) Token: 0x06000D6B RID: 3435 RVA: 0x00008E9A File Offset: 0x0000729A
		private Label _Label18;
		internal virtual Label Label18
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170005B5 RID: 1461
		// (get) Token: 0x06000D6C RID: 3436 RVA: 0x00008EA3 File Offset: 0x000072A3
		// (set) Token: 0x06000D6D RID: 3437 RVA: 0x0011D998 File Offset: 0x0011BD98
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

		// Token: 0x170005B6 RID: 1462
		// (get) Token: 0x06000D6E RID: 3438 RVA: 0x00008EAD File Offset: 0x000072AD
		// (set) Token: 0x06000D6F RID: 3439 RVA: 0x00008EB7 File Offset: 0x000072B7
		private Label _Label17;
		internal virtual Label Label17
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170005B7 RID: 1463
		// (get) Token: 0x06000D70 RID: 3440 RVA: 0x00008EC0 File Offset: 0x000072C0
		// (set) Token: 0x06000D71 RID: 3441 RVA: 0x0011D9DC File Offset: 0x0011BDDC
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

		// Token: 0x170005B8 RID: 1464
		// (get) Token: 0x06000D72 RID: 3442 RVA: 0x00008ECA File Offset: 0x000072CA
		// (set) Token: 0x06000D73 RID: 3443 RVA: 0x00008ED4 File Offset: 0x000072D4
		private DateTimePicker _dateFechaFin;
		internal virtual DateTimePicker dateFechaFin
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170005B9 RID: 1465
		// (get) Token: 0x06000D74 RID: 3444 RVA: 0x00008EDD File Offset: 0x000072DD
		// (set) Token: 0x06000D75 RID: 3445 RVA: 0x00008EE7 File Offset: 0x000072E7
		private Label _Label1;
		internal virtual Label Label1
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170005BA RID: 1466
		// (get) Token: 0x06000D76 RID: 3446 RVA: 0x00008EF0 File Offset: 0x000072F0
		// (set) Token: 0x06000D77 RID: 3447 RVA: 0x00008EFA File Offset: 0x000072FA
		private DateTimePicker _dateFechaIni;
		internal virtual DateTimePicker dateFechaIni
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170005BB RID: 1467
		// (get) Token: 0x06000D78 RID: 3448 RVA: 0x00008F03 File Offset: 0x00007303
		// (set) Token: 0x06000D79 RID: 3449 RVA: 0x00008F0D File Offset: 0x0000730D
		private Label _Label6;
		internal virtual Label Label6
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170005BC RID: 1468
		// (get) Token: 0x06000D7A RID: 3450 RVA: 0x00008F16 File Offset: 0x00007316
		// (set) Token: 0x06000D7B RID: 3451 RVA: 0x00008F20 File Offset: 0x00007320
		private Label _lblFolioIdentity;
		internal virtual Label lblFolioIdentity
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170005BD RID: 1469
		// (get) Token: 0x06000D7C RID: 3452 RVA: 0x00008F29 File Offset: 0x00007329
		// (set) Token: 0x06000D7D RID: 3453 RVA: 0x00008F33 File Offset: 0x00007333
		private Label _lblFolioPagoPropina;
		internal virtual Label lblFolioPagoPropina
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170005BE RID: 1470
		// (get) Token: 0x06000D7E RID: 3454 RVA: 0x00008F3C File Offset: 0x0000733C
		// (set) Token: 0x06000D7F RID: 3455 RVA: 0x00008F46 File Offset: 0x00007346
		private Label _lblditurnoformadepago;
		internal virtual Label lblditurnoformadepago
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170005BF RID: 1471
		// (get) Token: 0x06000D80 RID: 3456 RVA: 0x00008F4F File Offset: 0x0000734F
		// (set) Token: 0x06000D81 RID: 3457 RVA: 0x00008F59 File Offset: 0x00007359
		private Label _lblfoliopropinasincuenta;
		internal virtual Label lblfoliopropinasincuenta
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170005C0 RID: 1472
		// (get) Token: 0x06000D82 RID: 3458 RVA: 0x00008F62 File Offset: 0x00007362
		// (set) Token: 0x06000D83 RID: 3459 RVA: 0x00008F6C File Offset: 0x0000736C
		private Label _lblNuevoFOlioPropina;
		internal virtual Label lblNuevoFOlioPropina
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170005C1 RID: 1473
		// (get) Token: 0x06000D84 RID: 3460 RVA: 0x00008F75 File Offset: 0x00007375
		// (set) Token: 0x06000D85 RID: 3461 RVA: 0x00008F7F File Offset: 0x0000737F
		private Label _Label27;
		internal virtual Label Label27
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170005C2 RID: 1474
		// (get) Token: 0x06000D86 RID: 3462 RVA: 0x00008F88 File Offset: 0x00007388
		// (set) Token: 0x06000D87 RID: 3463 RVA: 0x00008F92 File Offset: 0x00007392
		private Label _Label50;
		internal virtual Label Label50
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170005C3 RID: 1475
		// (get) Token: 0x06000D88 RID: 3464 RVA: 0x00008F9B File Offset: 0x0000739B
		// (set) Token: 0x06000D89 RID: 3465 RVA: 0x00008FA5 File Offset: 0x000073A5
		private Panel _Panel7;
		internal virtual Panel Panel7
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170005C4 RID: 1476
		// (get) Token: 0x06000D8A RID: 3466 RVA: 0x00008FAE File Offset: 0x000073AE
		// (set) Token: 0x06000D8B RID: 3467 RVA: 0x00008FB8 File Offset: 0x000073B8
		private Label _lblContarFilasEliminar;
		internal virtual Label lblContarFilasEliminar
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170005C5 RID: 1477
		// (get) Token: 0x06000D8C RID: 3468 RVA: 0x00008FC1 File Offset: 0x000073C1
		// (set) Token: 0x06000D8D RID: 3469 RVA: 0x00008FCB File Offset: 0x000073CB
		private Label _lblTotalDeFilasDGV;
		internal virtual Label lblTotalDeFilasDGV
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170005C6 RID: 1478
		// (get) Token: 0x06000D8E RID: 3470 RVA: 0x00008FD4 File Offset: 0x000073D4
		// (set) Token: 0x06000D8F RID: 3471 RVA: 0x00008FDE File Offset: 0x000073DE
		private Label _Label30;
		internal virtual Label Label30
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170005C7 RID: 1479
		// (get) Token: 0x06000D90 RID: 3472 RVA: 0x00008FE7 File Offset: 0x000073E7
		// (set) Token: 0x06000D91 RID: 3473 RVA: 0x00008FF1 File Offset: 0x000073F1
		private Panel _Panel11;
		internal virtual Panel Panel11
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170005C8 RID: 1480
		// (get) Token: 0x06000D92 RID: 3474 RVA: 0x00008FFA File Offset: 0x000073FA
		// (set) Token: 0x06000D93 RID: 3475 RVA: 0x0011DA20 File Offset: 0x0011BE20
		private Button _BtnVerTickets;
		internal virtual Button BtnVerTickets
		{
			[CompilerGenerated]
			get
			{
				return this._BtnVerTickets;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.BtnVerTickets_Click);
				Button button = this._BtnVerTickets;
				if (button != null)
				{
					button.Click -= eventHandler;
				}
				this._BtnVerTickets = value;
				button = this._BtnVerTickets;
				if (button != null)
				{
					button.Click += eventHandler;
				}
			}
		}

		// Token: 0x170005C9 RID: 1481
		// (get) Token: 0x06000D94 RID: 3476 RVA: 0x00009004 File Offset: 0x00007404
		// (set) Token: 0x06000D95 RID: 3477 RVA: 0x0011DA64 File Offset: 0x0011BE64
		private DataGridView _DgvTicketsPeriodo;
		internal virtual DataGridView DgvTicketsPeriodo
		{
			[CompilerGenerated]
			get
			{
				return this._DgvTicketsPeriodo;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				DataGridViewCellEventHandler dataGridViewCellEventHandler = new DataGridViewCellEventHandler(this.DgvTicketsPeriodo_CellContentClick);
				DataGridViewCellEventHandler dataGridViewCellEventHandler2 = new DataGridViewCellEventHandler(this.DgvTicketsPeriodo_CellDoubleClick);
				DataGridView dataGridView = this._DgvTicketsPeriodo;
				if (dataGridView != null)
				{
					dataGridView.CellContentClick -= dataGridViewCellEventHandler;
					dataGridView.CellDoubleClick -= dataGridViewCellEventHandler2;
				}
				this._DgvTicketsPeriodo = value;
				dataGridView = this._DgvTicketsPeriodo;
				if (dataGridView != null)
				{
					dataGridView.CellContentClick += dataGridViewCellEventHandler;
					dataGridView.CellDoubleClick += dataGridViewCellEventHandler2;
				}
			}
		}

		// Token: 0x170005CA RID: 1482
		// (get) Token: 0x06000D96 RID: 3478 RVA: 0x0000900E File Offset: 0x0000740E
		// (set) Token: 0x06000D97 RID: 3479 RVA: 0x00009018 File Offset: 0x00007418
		private Panel _Panel14;
		internal virtual Panel Panel14
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170005CB RID: 1483
		// (get) Token: 0x06000D98 RID: 3480 RVA: 0x00009021 File Offset: 0x00007421
		// (set) Token: 0x06000D99 RID: 3481 RVA: 0x0000902B File Offset: 0x0000742B
		private Panel _PanelDGW;
		internal virtual Panel PanelDGW
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170005CC RID: 1484
		// (get) Token: 0x06000D9A RID: 3482 RVA: 0x00009034 File Offset: 0x00007434
		// (set) Token: 0x06000D9B RID: 3483 RVA: 0x0000903E File Offset: 0x0000743E
		private Panel _PanelBuscarProducto;
		internal virtual Panel PanelBuscarProducto
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170005CD RID: 1485
		// (get) Token: 0x06000D9C RID: 3484 RVA: 0x00009047 File Offset: 0x00007447
		// (set) Token: 0x06000D9D RID: 3485 RVA: 0x00009051 File Offset: 0x00007451
		private Panel _Panel17;
		internal virtual Panel Panel17
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170005CE RID: 1486
		// (get) Token: 0x06000D9E RID: 3486 RVA: 0x0000905A File Offset: 0x0000745A
		// (set) Token: 0x06000D9F RID: 3487 RVA: 0x0011DAC4 File Offset: 0x0011BEC4
		private DataGridView _dgwProductos;
		internal virtual DataGridView dgwProductos
		{
			[CompilerGenerated]
			get
			{
				return this._dgwProductos;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				DataGridViewCellEventHandler dataGridViewCellEventHandler = new DataGridViewCellEventHandler(this.dgwProductos_CellValueChanged);
				DataGridViewCellEventHandler dataGridViewCellEventHandler2 = new DataGridViewCellEventHandler(this.dgwProductos_CellContentClick);
				DataGridViewCellEventHandler dataGridViewCellEventHandler3 = new DataGridViewCellEventHandler(this.dgwProductos_CellClick);
				DataGridViewCellMouseEventHandler dataGridViewCellMouseEventHandler = new DataGridViewCellMouseEventHandler(this.dgwProductos_CellMouseClick);
				DataGridView dataGridView = this._dgwProductos;
				if (dataGridView != null)
				{
					dataGridView.CellValueChanged -= dataGridViewCellEventHandler;
					dataGridView.CellContentClick -= dataGridViewCellEventHandler2;
					dataGridView.CellClick -= dataGridViewCellEventHandler3;
					dataGridView.CellMouseClick -= dataGridViewCellMouseEventHandler;
				}
				this._dgwProductos = value;
				dataGridView = this._dgwProductos;
				if (dataGridView != null)
				{
					dataGridView.CellValueChanged += dataGridViewCellEventHandler;
					dataGridView.CellContentClick += dataGridViewCellEventHandler2;
					dataGridView.CellClick += dataGridViewCellEventHandler3;
					dataGridView.CellMouseClick += dataGridViewCellMouseEventHandler;
				}
			}
		}

		// Token: 0x170005CF RID: 1487
		// (get) Token: 0x06000DA0 RID: 3488 RVA: 0x00009064 File Offset: 0x00007464
		// (set) Token: 0x06000DA1 RID: 3489 RVA: 0x0000906E File Offset: 0x0000746E
		private Panel _Panel5;
		internal virtual Panel Panel5
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170005D0 RID: 1488
		// (get) Token: 0x06000DA2 RID: 3490 RVA: 0x00009077 File Offset: 0x00007477
		// (set) Token: 0x06000DA3 RID: 3491 RVA: 0x0011DB64 File Offset: 0x0011BF64
		private PictureBox _PictureBox2;
		internal virtual PictureBox PictureBox2
		{
			[CompilerGenerated]
			get
			{
				return this._PictureBox2;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.PictureBox2_Click_1);
				PictureBox pictureBox = this._PictureBox2;
				if (pictureBox != null)
				{
					pictureBox.Click -= eventHandler;
				}
				this._PictureBox2 = value;
				pictureBox = this._PictureBox2;
				if (pictureBox != null)
				{
					pictureBox.Click += eventHandler;
				}
			}
		}

		// Token: 0x170005D1 RID: 1489
		// (get) Token: 0x06000DA4 RID: 3492 RVA: 0x00009081 File Offset: 0x00007481
		// (set) Token: 0x06000DA5 RID: 3493 RVA: 0x0000908B File Offset: 0x0000748B
		private Panel _Panel6;
		internal virtual Panel Panel6
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170005D2 RID: 1490
		// (get) Token: 0x06000DA6 RID: 3494 RVA: 0x00009094 File Offset: 0x00007494
		// (set) Token: 0x06000DA7 RID: 3495 RVA: 0x0000909E File Offset: 0x0000749E
		private Label _lblContadorJC;
		internal virtual Label lblContadorJC
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170005D3 RID: 1491
		// (get) Token: 0x06000DA8 RID: 3496 RVA: 0x000090A7 File Offset: 0x000074A7
		// (set) Token: 0x06000DA9 RID: 3497 RVA: 0x000090B1 File Offset: 0x000074B1
		private Label _Label29;
		internal virtual Label Label29
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170005D4 RID: 1492
		// (get) Token: 0x06000DAA RID: 3498 RVA: 0x000090BA File Offset: 0x000074BA
		// (set) Token: 0x06000DAB RID: 3499 RVA: 0x0011DBA8 File Offset: 0x0011BFA8
		private TextBox _txtBuscarProducto;
		internal virtual TextBox txtBuscarProducto
		{
			[CompilerGenerated]
			get
			{
				return this._txtBuscarProducto;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.txtBuscarProducto_TextChanged);
				EventHandler eventHandler2 = new EventHandler(this.txtBuscarProducto_Click);
				TextBox textBox = this._txtBuscarProducto;
				if (textBox != null)
				{
					textBox.TextChanged -= eventHandler;
					textBox.Click -= eventHandler2;
				}
				this._txtBuscarProducto = value;
				textBox = this._txtBuscarProducto;
				if (textBox != null)
				{
					textBox.TextChanged += eventHandler;
					textBox.Click += eventHandler2;
				}
			}
		}

		// Token: 0x170005D5 RID: 1493
		// (get) Token: 0x06000DAC RID: 3500 RVA: 0x000090C4 File Offset: 0x000074C4
		// (set) Token: 0x06000DAD RID: 3501 RVA: 0x0011DC08 File Offset: 0x0011C008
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

		// Token: 0x170005D6 RID: 1494
		// (get) Token: 0x06000DAE RID: 3502 RVA: 0x000090CE File Offset: 0x000074CE
		// (set) Token: 0x06000DAF RID: 3503 RVA: 0x000090D8 File Offset: 0x000074D8
		private Panel _PanelFormasdePago;
		internal virtual Panel PanelFormasdePago
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170005D7 RID: 1495
		// (get) Token: 0x06000DB0 RID: 3504 RVA: 0x000090E1 File Offset: 0x000074E1
		// (set) Token: 0x06000DB1 RID: 3505 RVA: 0x000090EB File Offset: 0x000074EB
		private Panel _Panel10;
		internal virtual Panel Panel10
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170005D8 RID: 1496
		// (get) Token: 0x06000DB2 RID: 3506 RVA: 0x000090F4 File Offset: 0x000074F4
		// (set) Token: 0x06000DB3 RID: 3507 RVA: 0x000090FE File Offset: 0x000074FE
		private Label _Label26;
		internal virtual Label Label26
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170005D9 RID: 1497
		// (get) Token: 0x06000DB4 RID: 3508 RVA: 0x00009107 File Offset: 0x00007507
		// (set) Token: 0x06000DB5 RID: 3509 RVA: 0x00009111 File Offset: 0x00007511
		private Label _Label22;
		internal virtual Label Label22
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170005DA RID: 1498
		// (get) Token: 0x06000DB6 RID: 3510 RVA: 0x0000911A File Offset: 0x0000751A
		// (set) Token: 0x06000DB7 RID: 3511 RVA: 0x00009124 File Offset: 0x00007524
		private Label _Label23;
		internal virtual Label Label23
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170005DB RID: 1499
		// (get) Token: 0x06000DB8 RID: 3512 RVA: 0x0000912D File Offset: 0x0000752D
		// (set) Token: 0x06000DB9 RID: 3513 RVA: 0x00009137 File Offset: 0x00007537
		private Label _Label24;
		internal virtual Label Label24
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170005DC RID: 1500
		// (get) Token: 0x06000DBA RID: 3514 RVA: 0x00009140 File Offset: 0x00007540
		// (set) Token: 0x06000DBB RID: 3515 RVA: 0x0000914A File Offset: 0x0000754A
		private Label _Label25;
		internal virtual Label Label25
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170005DD RID: 1501
		// (get) Token: 0x06000DBC RID: 3516 RVA: 0x00009153 File Offset: 0x00007553
		// (set) Token: 0x06000DBD RID: 3517 RVA: 0x0011DC4C File Offset: 0x0011C04C
		private TextBox _TxtPropinaEnOtros;
		internal virtual TextBox TxtPropinaEnOtros
		{
			[CompilerGenerated]
			get
			{
				return this._TxtPropinaEnOtros;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.TxtPropinaEnOtros_TextChanged);
				EventHandler eventHandler2 = new EventHandler(this.TxtPropinaEnOtros_Click);
				TextBox textBox = this._TxtPropinaEnOtros;
				if (textBox != null)
				{
					textBox.TextChanged -= eventHandler;
					textBox.Click -= eventHandler2;
				}
				this._TxtPropinaEnOtros = value;
				textBox = this._TxtPropinaEnOtros;
				if (textBox != null)
				{
					textBox.TextChanged += eventHandler;
					textBox.Click += eventHandler2;
				}
			}
		}

		// Token: 0x170005DE RID: 1502
		// (get) Token: 0x06000DBE RID: 3518 RVA: 0x0000915D File Offset: 0x0000755D
		// (set) Token: 0x06000DBF RID: 3519 RVA: 0x0011DCAC File Offset: 0x0011C0AC
		private TextBox _txtPropinaEnVales;
		internal virtual TextBox txtPropinaEnVales
		{
			[CompilerGenerated]
			get
			{
				return this._txtPropinaEnVales;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.txtPropinaEnVales_TextChanged);
				EventHandler eventHandler2 = new EventHandler(this.txtPropinaEnVales_Click);
				TextBox textBox = this._txtPropinaEnVales;
				if (textBox != null)
				{
					textBox.TextChanged -= eventHandler;
					textBox.Click -= eventHandler2;
				}
				this._txtPropinaEnVales = value;
				textBox = this._txtPropinaEnVales;
				if (textBox != null)
				{
					textBox.TextChanged += eventHandler;
					textBox.Click += eventHandler2;
				}
			}
		}

		// Token: 0x170005DF RID: 1503
		// (get) Token: 0x06000DC0 RID: 3520 RVA: 0x00009167 File Offset: 0x00007567
		// (set) Token: 0x06000DC1 RID: 3521 RVA: 0x0011DD0C File Offset: 0x0011C10C
		private TextBox _txtPropinaEnTarjeta;
		internal virtual TextBox txtPropinaEnTarjeta
		{
			[CompilerGenerated]
			get
			{
				return this._txtPropinaEnTarjeta;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.txtPropinaEnTarjeta_TextChanged);
				EventHandler eventHandler2 = new EventHandler(this.txtPropinaEnTarjeta_Click);
				TextBox textBox = this._txtPropinaEnTarjeta;
				if (textBox != null)
				{
					textBox.TextChanged -= eventHandler;
					textBox.Click -= eventHandler2;
				}
				this._txtPropinaEnTarjeta = value;
				textBox = this._txtPropinaEnTarjeta;
				if (textBox != null)
				{
					textBox.TextChanged += eventHandler;
					textBox.Click += eventHandler2;
				}
			}
		}

		// Token: 0x170005E0 RID: 1504
		// (get) Token: 0x06000DC2 RID: 3522 RVA: 0x00009171 File Offset: 0x00007571
		// (set) Token: 0x06000DC3 RID: 3523 RVA: 0x0011DD6C File Offset: 0x0011C16C
		private TextBox _TxtPropinaEnEfectivo;
		internal virtual TextBox TxtPropinaEnEfectivo
		{
			[CompilerGenerated]
			get
			{
				return this._TxtPropinaEnEfectivo;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.TxtPropinaEnEfectivo_TextChanged);
				EventHandler eventHandler2 = new EventHandler(this.TxtPropinaEnEfectivo_Click);
				TextBox textBox = this._TxtPropinaEnEfectivo;
				if (textBox != null)
				{
					textBox.TextChanged -= eventHandler;
					textBox.Click -= eventHandler2;
				}
				this._TxtPropinaEnEfectivo = value;
				textBox = this._TxtPropinaEnEfectivo;
				if (textBox != null)
				{
					textBox.TextChanged += eventHandler;
					textBox.Click += eventHandler2;
				}
			}
		}

		// Token: 0x170005E1 RID: 1505
		// (get) Token: 0x06000DC4 RID: 3524 RVA: 0x0000917B File Offset: 0x0000757B
		// (set) Token: 0x06000DC5 RID: 3525 RVA: 0x00009185 File Offset: 0x00007585
		private Label _Label20;
		internal virtual Label Label20
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170005E2 RID: 1506
		// (get) Token: 0x06000DC6 RID: 3526 RVA: 0x0000918E File Offset: 0x0000758E
		// (set) Token: 0x06000DC7 RID: 3527 RVA: 0x00009198 File Offset: 0x00007598
		private Label _Label21;
		internal virtual Label Label21
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170005E3 RID: 1507
		// (get) Token: 0x06000DC8 RID: 3528 RVA: 0x000091A1 File Offset: 0x000075A1
		// (set) Token: 0x06000DC9 RID: 3529 RVA: 0x000091AB File Offset: 0x000075AB
		private Label _Label16;
		internal virtual Label Label16
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170005E4 RID: 1508
		// (get) Token: 0x06000DCA RID: 3530 RVA: 0x000091B4 File Offset: 0x000075B4
		// (set) Token: 0x06000DCB RID: 3531 RVA: 0x000091BE File Offset: 0x000075BE
		private Label _Label15;
		internal virtual Label Label15
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170005E5 RID: 1509
		// (get) Token: 0x06000DCC RID: 3532 RVA: 0x000091C7 File Offset: 0x000075C7
		// (set) Token: 0x06000DCD RID: 3533 RVA: 0x000091D1 File Offset: 0x000075D1
		private Label _Label14;
		internal virtual Label Label14
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170005E6 RID: 1510
		// (get) Token: 0x06000DCE RID: 3534 RVA: 0x000091DA File Offset: 0x000075DA
		// (set) Token: 0x06000DCF RID: 3535 RVA: 0x000091E4 File Offset: 0x000075E4
		private Label _Label13;
		internal virtual Label Label13
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170005E7 RID: 1511
		// (get) Token: 0x06000DD0 RID: 3536 RVA: 0x000091ED File Offset: 0x000075ED
		// (set) Token: 0x06000DD1 RID: 3537 RVA: 0x000091F7 File Offset: 0x000075F7
		private Label _Label12;
		internal virtual Label Label12
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170005E8 RID: 1512
		// (get) Token: 0x06000DD2 RID: 3538 RVA: 0x00009200 File Offset: 0x00007600
		// (set) Token: 0x06000DD3 RID: 3539 RVA: 0x0011DDCC File Offset: 0x0011C1CC
		private TextBox _txtPagoPropina;
		internal virtual TextBox txtPagoPropina
		{
			[CompilerGenerated]
			get
			{
				return this._txtPagoPropina;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.txtPagoPropina_TextChanged);
				EventHandler eventHandler2 = new EventHandler(this.txtPagoPropina_Click);
				TextBox textBox = this._txtPagoPropina;
				if (textBox != null)
				{
					textBox.TextChanged -= eventHandler;
					textBox.Click -= eventHandler2;
				}
				this._txtPagoPropina = value;
				textBox = this._txtPagoPropina;
				if (textBox != null)
				{
					textBox.TextChanged += eventHandler;
					textBox.Click += eventHandler2;
				}
			}
		}

		// Token: 0x170005E9 RID: 1513
		// (get) Token: 0x06000DD4 RID: 3540 RVA: 0x0000920A File Offset: 0x0000760A
		// (set) Token: 0x06000DD5 RID: 3541 RVA: 0x0011DE2C File Offset: 0x0011C22C
		private TextBox _txtPagoOtros;
		internal virtual TextBox txtPagoOtros
		{
			[CompilerGenerated]
			get
			{
				return this._txtPagoOtros;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.txtPagoOtros_TextChanged);
				EventHandler eventHandler2 = new EventHandler(this.txtPagoOtros_Click);
				TextBox textBox = this._txtPagoOtros;
				if (textBox != null)
				{
					textBox.TextChanged -= eventHandler;
					textBox.Click -= eventHandler2;
				}
				this._txtPagoOtros = value;
				textBox = this._txtPagoOtros;
				if (textBox != null)
				{
					textBox.TextChanged += eventHandler;
					textBox.Click += eventHandler2;
				}
			}
		}

		// Token: 0x170005EA RID: 1514
		// (get) Token: 0x06000DD6 RID: 3542 RVA: 0x00009214 File Offset: 0x00007614
		// (set) Token: 0x06000DD7 RID: 3543 RVA: 0x0011DE8C File Offset: 0x0011C28C
		private TextBox _txtPagoVales;
		internal virtual TextBox txtPagoVales
		{
			[CompilerGenerated]
			get
			{
				return this._txtPagoVales;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.txtPagoVales_TextChanged);
				EventHandler eventHandler2 = new EventHandler(this.txtPagoVales_Click);
				TextBox textBox = this._txtPagoVales;
				if (textBox != null)
				{
					textBox.TextChanged -= eventHandler;
					textBox.Click -= eventHandler2;
				}
				this._txtPagoVales = value;
				textBox = this._txtPagoVales;
				if (textBox != null)
				{
					textBox.TextChanged += eventHandler;
					textBox.Click += eventHandler2;
				}
			}
		}

		// Token: 0x170005EB RID: 1515
		// (get) Token: 0x06000DD8 RID: 3544 RVA: 0x0000921E File Offset: 0x0000761E
		// (set) Token: 0x06000DD9 RID: 3545 RVA: 0x0011DEEC File Offset: 0x0011C2EC
		private TextBox _txtPagoTarjeta;
		internal virtual TextBox txtPagoTarjeta
		{
			[CompilerGenerated]
			get
			{
				return this._txtPagoTarjeta;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.txtPagoTarjeta_TextChanged);
				EventHandler eventHandler2 = new EventHandler(this.txtPagoTarjeta_Click);
				TextBox textBox = this._txtPagoTarjeta;
				if (textBox != null)
				{
					textBox.TextChanged -= eventHandler;
					textBox.Click -= eventHandler2;
				}
				this._txtPagoTarjeta = value;
				textBox = this._txtPagoTarjeta;
				if (textBox != null)
				{
					textBox.TextChanged += eventHandler;
					textBox.Click += eventHandler2;
				}
			}
		}

		// Token: 0x170005EC RID: 1516
		// (get) Token: 0x06000DDA RID: 3546 RVA: 0x00009228 File Offset: 0x00007628
		// (set) Token: 0x06000DDB RID: 3547 RVA: 0x0011DF4C File Offset: 0x0011C34C
		private TextBox _txtPagoEfectivo;
		internal virtual TextBox txtPagoEfectivo
		{
			[CompilerGenerated]
			get
			{
				return this._txtPagoEfectivo;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.txtPagoEfectivo_TextChanged);
				EventHandler eventHandler2 = new EventHandler(this.txtPagoEfectivo_Click);
				TextBox textBox = this._txtPagoEfectivo;
				if (textBox != null)
				{
					textBox.TextChanged -= eventHandler;
					textBox.Click -= eventHandler2;
				}
				this._txtPagoEfectivo = value;
				textBox = this._txtPagoEfectivo;
				if (textBox != null)
				{
					textBox.TextChanged += eventHandler;
					textBox.Click += eventHandler2;
				}
			}
		}

		// Token: 0x170005ED RID: 1517
		// (get) Token: 0x06000DDC RID: 3548 RVA: 0x00009232 File Offset: 0x00007632
		// (set) Token: 0x06000DDD RID: 3549 RVA: 0x0000923C File Offset: 0x0000763C
		private Panel _Panel9;
		internal virtual Panel Panel9
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170005EE RID: 1518
		// (get) Token: 0x06000DDE RID: 3550 RVA: 0x00009245 File Offset: 0x00007645
		// (set) Token: 0x06000DDF RID: 3551 RVA: 0x0000924F File Offset: 0x0000764F
		private Label _labeltotalformasdepago;
		internal virtual Label labeltotalformasdepago
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170005EF RID: 1519
		// (get) Token: 0x06000DE0 RID: 3552 RVA: 0x00009258 File Offset: 0x00007658
		// (set) Token: 0x06000DE1 RID: 3553 RVA: 0x00009262 File Offset: 0x00007662
		private Label _lbltotalpropinasvalidacion;
		internal virtual Label lbltotalpropinasvalidacion
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170005F0 RID: 1520
		// (get) Token: 0x06000DE2 RID: 3554 RVA: 0x0000926B File Offset: 0x0000766B
		// (set) Token: 0x06000DE3 RID: 3555 RVA: 0x00009275 File Offset: 0x00007675
		private Label _lbltotalvalidacion;
		internal virtual Label lbltotalvalidacion
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170005F1 RID: 1521
		// (get) Token: 0x06000DE4 RID: 3556 RVA: 0x0000927E File Offset: 0x0000767E
		// (set) Token: 0x06000DE5 RID: 3557 RVA: 0x0011DFAC File Offset: 0x0011C3AC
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

		// Token: 0x170005F2 RID: 1522
		// (get) Token: 0x06000DE6 RID: 3558 RVA: 0x00009288 File Offset: 0x00007688
		// (set) Token: 0x06000DE7 RID: 3559 RVA: 0x00009292 File Offset: 0x00007692
		private Panel _Panel8;
		internal virtual Panel Panel8
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170005F3 RID: 1523
		// (get) Token: 0x06000DE8 RID: 3560 RVA: 0x0000929B File Offset: 0x0000769B
		// (set) Token: 0x06000DE9 RID: 3561 RVA: 0x000092A5 File Offset: 0x000076A5
		private Label _lblTotalFormapagoconpropina;
		internal virtual Label lblTotalFormapagoconpropina
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170005F4 RID: 1524
		// (get) Token: 0x06000DEA RID: 3562 RVA: 0x000092AE File Offset: 0x000076AE
		// (set) Token: 0x06000DEB RID: 3563 RVA: 0x000092B8 File Offset: 0x000076B8
		private Label _lbldiefectivotarjeta;
		internal virtual Label lbldiefectivotarjeta
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170005F5 RID: 1525
		// (get) Token: 0x06000DEC RID: 3564 RVA: 0x000092C1 File Offset: 0x000076C1
		// (set) Token: 0x06000DED RID: 3565 RVA: 0x000092CB File Offset: 0x000076CB
		private Label _lblidefectivo;
		internal virtual Label lblidefectivo
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170005F6 RID: 1526
		// (get) Token: 0x06000DEE RID: 3566 RVA: 0x000092D4 File Offset: 0x000076D4
		// (set) Token: 0x06000DEF RID: 3567 RVA: 0x000092DE File Offset: 0x000076DE
		private Label _lblPropinasSumar;
		internal virtual Label lblPropinasSumar
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170005F7 RID: 1527
		// (get) Token: 0x06000DF0 RID: 3568 RVA: 0x000092E7 File Offset: 0x000076E7
		// (set) Token: 0x06000DF1 RID: 3569 RVA: 0x000092F1 File Offset: 0x000076F1
		private Label _lblOtrosSUmar;
		internal virtual Label lblOtrosSUmar
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170005F8 RID: 1528
		// (get) Token: 0x06000DF2 RID: 3570 RVA: 0x000092FA File Offset: 0x000076FA
		// (set) Token: 0x06000DF3 RID: 3571 RVA: 0x00009304 File Offset: 0x00007704
		private Label _lblValesSumar;
		internal virtual Label lblValesSumar
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170005F9 RID: 1529
		// (get) Token: 0x06000DF4 RID: 3572 RVA: 0x0000930D File Offset: 0x0000770D
		// (set) Token: 0x06000DF5 RID: 3573 RVA: 0x00009317 File Offset: 0x00007717
		private Label _lblTarjetasumar;
		internal virtual Label lblTarjetasumar
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170005FA RID: 1530
		// (get) Token: 0x06000DF6 RID: 3574 RVA: 0x00009320 File Offset: 0x00007720
		// (set) Token: 0x06000DF7 RID: 3575 RVA: 0x0000932A File Offset: 0x0000772A
		private Label _lblEfectivoSumar;
		internal virtual Label lblEfectivoSumar
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170005FB RID: 1531
		// (get) Token: 0x06000DF8 RID: 3576 RVA: 0x00009333 File Offset: 0x00007733
		// (set) Token: 0x06000DF9 RID: 3577 RVA: 0x0011DFF0 File Offset: 0x0011C3F0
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

		// Token: 0x170005FC RID: 1532
		// (get) Token: 0x06000DFA RID: 3578 RVA: 0x0000933D File Offset: 0x0000773D
		// (set) Token: 0x06000DFB RID: 3579 RVA: 0x00009347 File Offset: 0x00007747
		private Label _Label9;
		internal virtual Label Label9
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170005FD RID: 1533
		// (get) Token: 0x06000DFC RID: 3580 RVA: 0x00009350 File Offset: 0x00007750
		// (set) Token: 0x06000DFD RID: 3581 RVA: 0x0011E034 File Offset: 0x0011C434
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
				DataGridViewCellEventHandler dataGridViewCellEventHandler2 = new DataGridViewCellEventHandler(this.dgvNotas_CellContentClick);
				DataGridView dataGridView = this._dgvNotas;
				if (dataGridView != null)
				{
					dataGridView.CellClick -= dataGridViewCellEventHandler;
					dataGridView.CellContentClick -= dataGridViewCellEventHandler2;
				}
				this._dgvNotas = value;
				dataGridView = this._dgvNotas;
				if (dataGridView != null)
				{
					dataGridView.CellClick += dataGridViewCellEventHandler;
					dataGridView.CellContentClick += dataGridViewCellEventHandler2;
				}
			}
		}

		// Token: 0x170005FE RID: 1534
		// (get) Token: 0x06000DFE RID: 3582 RVA: 0x0000935A File Offset: 0x0000775A
		// (set) Token: 0x06000DFF RID: 3583 RVA: 0x00009364 File Offset: 0x00007764
		private Panel _Panel12;
		internal virtual Panel Panel12
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170005FF RID: 1535
		// (get) Token: 0x06000E00 RID: 3584 RVA: 0x0000936D File Offset: 0x0000776D
		// (set) Token: 0x06000E01 RID: 3585 RVA: 0x00009377 File Offset: 0x00007777
		private GroupBox _GroupBox3;
		internal virtual GroupBox GroupBox3
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000600 RID: 1536
		// (get) Token: 0x06000E02 RID: 3586 RVA: 0x00009380 File Offset: 0x00007780
		// (set) Token: 0x06000E03 RID: 3587 RVA: 0x0000938A File Offset: 0x0000778A
		private Label _Label28;
		internal virtual Label Label28
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000601 RID: 1537
		// (get) Token: 0x06000E04 RID: 3588 RVA: 0x00009393 File Offset: 0x00007793
		// (set) Token: 0x06000E05 RID: 3589 RVA: 0x0000939D File Offset: 0x0000779D
		private Label _lblFolio;
		internal virtual Label lblFolio
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000602 RID: 1538
		// (get) Token: 0x06000E06 RID: 3590 RVA: 0x000093A6 File Offset: 0x000077A6
		// (set) Token: 0x06000E07 RID: 3591 RVA: 0x000093B0 File Offset: 0x000077B0
		private TextBox _txtFechadelTicket;
		internal virtual TextBox txtFechadelTicket
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000603 RID: 1539
		// (get) Token: 0x06000E08 RID: 3592 RVA: 0x000093B9 File Offset: 0x000077B9
		// (set) Token: 0x06000E09 RID: 3593 RVA: 0x000093C3 File Offset: 0x000077C3
		private TextBox _TxtFacturado;
		internal virtual TextBox TxtFacturado
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000604 RID: 1540
		// (get) Token: 0x06000E0A RID: 3594 RVA: 0x000093CC File Offset: 0x000077CC
		// (set) Token: 0x06000E0B RID: 3595 RVA: 0x000093D6 File Offset: 0x000077D6
		private Label _Label7;
		internal virtual Label Label7
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000605 RID: 1541
		// (get) Token: 0x06000E0C RID: 3596 RVA: 0x000093DF File Offset: 0x000077DF
		// (set) Token: 0x06000E0D RID: 3597 RVA: 0x000093E9 File Offset: 0x000077E9
		private TextBox _txtPersonas;
		internal virtual TextBox txtPersonas
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000606 RID: 1542
		// (get) Token: 0x06000E0E RID: 3598 RVA: 0x000093F2 File Offset: 0x000077F2
		// (set) Token: 0x06000E0F RID: 3599 RVA: 0x000093FC File Offset: 0x000077FC
		private Label _lblPersonas;
		internal virtual Label lblPersonas
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000607 RID: 1543
		// (get) Token: 0x06000E10 RID: 3600 RVA: 0x00009405 File Offset: 0x00007805
		// (set) Token: 0x06000E11 RID: 3601 RVA: 0x0011E094 File Offset: 0x0011C494
		private Button _btnCambiarFormadePago;
		internal virtual Button btnCambiarFormadePago
		{
			[CompilerGenerated]
			get
			{
				return this._btnCambiarFormadePago;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.Button1_Click);
				Button button = this._btnCambiarFormadePago;
				if (button != null)
				{
					button.Click -= eventHandler;
				}
				this._btnCambiarFormadePago = value;
				button = this._btnCambiarFormadePago;
				if (button != null)
				{
					button.Click += eventHandler;
				}
			}
		}

		// Token: 0x17000608 RID: 1544
		// (get) Token: 0x06000E12 RID: 3602 RVA: 0x0000940F File Offset: 0x0000780F
		// (set) Token: 0x06000E13 RID: 3603 RVA: 0x00009419 File Offset: 0x00007819
		private Label _Label32;
		internal virtual Label Label32
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000609 RID: 1545
		// (get) Token: 0x06000E14 RID: 3604 RVA: 0x00009422 File Offset: 0x00007822
		// (set) Token: 0x06000E15 RID: 3605 RVA: 0x0000942C File Offset: 0x0000782C
		private Panel _Panel13;
		internal virtual Panel Panel13
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700060A RID: 1546
		// (get) Token: 0x06000E16 RID: 3606 RVA: 0x00009435 File Offset: 0x00007835
		// (set) Token: 0x06000E17 RID: 3607 RVA: 0x0000943F File Offset: 0x0000783F
		private Label _Label31;
		internal virtual Label Label31
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700060B RID: 1547
		// (get) Token: 0x06000E18 RID: 3608 RVA: 0x00009448 File Offset: 0x00007848
		// (set) Token: 0x06000E19 RID: 3609 RVA: 0x00009452 File Offset: 0x00007852
		private Panel _Panel3;
		internal virtual Panel Panel3
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700060C RID: 1548
		// (get) Token: 0x06000E1A RID: 3610 RVA: 0x0000945B File Offset: 0x0000785B
		// (set) Token: 0x06000E1B RID: 3611 RVA: 0x00009465 File Offset: 0x00007865
		private TextBox _txtFormasPago;
		internal virtual TextBox txtFormasPago
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700060D RID: 1549
		// (get) Token: 0x06000E1C RID: 3612 RVA: 0x0000946E File Offset: 0x0000786E
		// (set) Token: 0x06000E1D RID: 3613 RVA: 0x00009478 File Offset: 0x00007878
		private TextBox _txtTotaldelTicket;
		internal virtual TextBox txtTotaldelTicket
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700060E RID: 1550
		// (get) Token: 0x06000E1E RID: 3614 RVA: 0x00009481 File Offset: 0x00007881
		// (set) Token: 0x06000E1F RID: 3615 RVA: 0x0000948B File Offset: 0x0000788B
		private Label _lblidturno_jc;
		internal virtual Label lblidturno_jc
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x06000E20 RID: 3616 RVA: 0x000020A9 File Offset: 0x000004A9
		private void Panel2_Paint(object sender, PaintEventArgs e)
		{
		}

		// Token: 0x06000E21 RID: 3617 RVA: 0x000020A9 File Offset: 0x000004A9
		private void GroupBox3_Enter(object sender, EventArgs e)
		{
		}

		// Token: 0x06000E22 RID: 3618 RVA: 0x0011E0D8 File Offset: 0x0011C4D8
		private void FrmModificarTicket_Load(object sender, EventArgs e)
		{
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
			this.MostrarReporteProductos1();
			this.iniciaGridVerTickets();
			string text = "select o from H";
			SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
			bool hasRows = sqlDataReader.HasRows;
			if (hasRows)
			{
				while (sqlDataReader.Read())
				{
					string text2 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
					bool flag = Operators.CompareString(text2, "0", false) != 0;
					if (flag)
					{
						this.llenaCombos();
						this.ComboBoxIdEmpresa.Enabled = false;
						this.txtSerie.Enabled = false;
						this.txtBuscarFolio.Text = "000000000";
						this.iniciaGridFolio();
						this.BtnVerTickets.Enabled = false;
						this.PanelFormasdePago.Visible = false;
						this.txtPersonas.Text = "0";
						this.TxtFacturado.Text = "N/A";
						this.txtFechadelTicket.Text = "N/A";
						this.txtEfectivo.Text = "$ 0.00";
						this.txtTarjeta.Text = "$ 0.00";
						this.txtvales.Text = "$ 0.00";
						this.txtotros.Text = "$ 0.00";
						this.txtDescuento.Text = "$ 0.00";
						this.txtPropina.Text = "$ 0.00";
						this.txtSubtotal.Text = "$ 0.00";
						this.txtTotal.Text = "$ 0.00";
						this.txtSerie.Text = "";
						this.PanelBuscarProducto.Visible = false;
						this.btnCambiarFormadePago.Visible = false;
						this.BtnAgregarProducto.Visible = false;
						this.btnEliminarProducto.Visible = false;
						this.PanelVariables.Visible = false;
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
						this.dateHoraFin.Enabled = false;
						this.dateHoraIni.Enabled = false;
						this.dateFechaIni.Enabled = false;
						this.dateFechaFin.Enabled = false;
						this.PictureBox1.Visible = false;
						this.txtBuscarFolio.Enabled = false;
						this.txtPersonas.Enabled = false;
						this.txtFechadelTicket.Enabled = false;
						this.TxtFacturado.Enabled = false;
						this.ComboBox1.Enabled = false;
						this.cmbAnio.Enabled = true;
						this.DoubleBufferedASD(this.dgvNotas, true);
						try
						{
							text = "UPDATE Cheqdet set idMeseroProducto='' where idmeseroproducto  is null";
							sqlQuery.execQuery(text);
						}
						catch (Exception ex)
						{
						}
					}
					bool flag2 = Operators.CompareString(text2, "0", false) == 0;
					if (flag2)
					{
						this.llenaCombos();
						this.ComboBoxIdEmpresa.Enabled = false;
						this.txtSerie.Enabled = false;
						this.txtBuscarFolio.Text = "000000000";
						this.iniciaGridFolio();
						this.PanelFormasdePago.Visible = false;
						this.txtPersonas.Text = "0";
						this.TxtFacturado.Text = "N/A";
						this.txtFechadelTicket.Text = "N/A";
						this.txtEfectivo.Text = "$ 0.00";
						this.txtTarjeta.Text = "$ 0.00";
						this.txtvales.Text = "$ 0.00";
						this.txtotros.Text = "$ 0.00";
						this.txtDescuento.Text = "$ 0.00";
						this.txtPropina.Text = "$ 0.00";
						this.txtSubtotal.Text = "$ 0.00";
						this.txtTotal.Text = "$ 0.00";
						this.txtSerie.Text = "";
						this.PanelBuscarProducto.Visible = false;
						this.btnCambiarFormadePago.Visible = false;
						this.BtnAgregarProducto.Visible = false;
						this.btnEliminarProducto.Visible = false;
						this.PanelVariables.Visible = false;
						this.dateHoraFin.Format = DateTimePickerFormat.Custom;
						this.dateHoraFin.CustomFormat = "hh:mm:ss tt";
						this.dateHoraIni.Format = DateTimePickerFormat.Custom;
						this.dateHoraIni.CustomFormat = "hh:mm:ss tt";
						this.dateFechaIni.Text = Conversions.ToString(this.dateFechaIni.MinDate);
						this.dateFechaFin.Text = Conversions.ToString(this.dateFechaFin.MinDate);
						this.dateHoraFin.Enabled = false;
						this.dateHoraIni.Enabled = false;
						this.dateFechaIni.Enabled = false;
						this.dateFechaFin.Enabled = false;
						this.PictureBox1.Visible = false;
						this.txtBuscarFolio.Enabled = false;
						this.txtPersonas.Enabled = false;
						this.txtFechadelTicket.Enabled = false;
						this.TxtFacturado.Enabled = false;
						this.ComboBox1.Enabled = false;
						this.cmbAnio.Enabled = false;
						this.DoubleBufferedASD(this.dgvNotas, true);
						Interaction.MsgBox("Necesitas asignar las formas de pago dentro de Parametros,para poder utilizar esta funcion!", MsgBoxStyle.OkOnly, null);
					}
				}
			}
		}

		// Token: 0x06000E23 RID: 3619 RVA: 0x0011E748 File Offset: 0x0011CB48
		private void iniciaGridFolio()
		{
			DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn = new DataGridViewCheckBoxColumn();
			this.dgvNotas.Rows.Clear();
			this.dgvNotas.ColumnCount = 30;
			this.dgvNotas.Columns[0].Name = "id_nota";
			this.dgvNotas.Columns[0].Visible = false;
			this.dgvNotas.Columns[1].Name = "Mov.";
			this.dgvNotas.Columns[1].Width = 60;
			this.dgvNotas.Columns[2].Name = "Cantidad";
			this.dgvNotas.Columns[2].Width = 100;
			this.dgvNotas.Columns[3].Name = "Clave";
			this.dgvNotas.Columns[3].Width = 60;
			this.dgvNotas.Columns[3].Visible = false;
			this.dgvNotas.Columns[4].Name = "Descripcion del Producto";
			this.dgvNotas.Columns[4].Width = 200;
			this.dgvNotas.Columns[5].Name = "Descuento Producto %";
			this.dgvNotas.Columns[5].Width = 70;
			this.dgvNotas.Columns[6].Name = "Precio C/Descuento S/IVA";
			this.dgvNotas.Columns[6].Width = 80;
			this.dgvNotas.Columns[7].Name = "Precio C/Descuento C/IVA";
			this.dgvNotas.Columns[7].Width = 80;
			this.dgvNotas.Columns[8].Name = "Fecha";
			this.dgvNotas.Columns[8].Visible = false;
			this.dgvNotas.Columns[8].Width = 80;
			this.dgvNotas.Columns[9].Name = "Personas";
			this.dgvNotas.Columns[9].Visible = false;
			this.dgvNotas.Columns[9].Width = 80;
			this.dgvNotas.Columns[10].Name = "Descuento";
			this.dgvNotas.Columns[10].Visible = false;
			this.dgvNotas.Columns[10].Width = 80;
			this.dgvNotas.Columns[11].Name = "Subtotal";
			this.dgvNotas.Columns[11].Visible = false;
			this.dgvNotas.Columns[11].Width = 80;
			this.dgvNotas.Columns[12].Name = "Total";
			this.dgvNotas.Columns[12].Visible = false;
			this.dgvNotas.Columns[12].Width = 80;
			this.dgvNotas.Columns[13].Name = "PROPINA";
			this.dgvNotas.Columns[13].Visible = false;
			this.dgvNotas.Columns[13].Width = 80;
			this.dgvNotas.Columns[14].Name = "TARJETA";
			this.dgvNotas.Columns[14].Visible = false;
			this.dgvNotas.Columns[14].Width = 80;
			this.dgvNotas.Columns[15].Name = "EFECTIVO";
			this.dgvNotas.Columns[15].Visible = false;
			this.dgvNotas.Columns[15].Width = 80;
			this.dgvNotas.Columns[16].Name = "VALES";
			this.dgvNotas.Columns[16].Visible = false;
			this.dgvNotas.Columns[16].Width = 80;
			this.dgvNotas.Columns[17].Name = "OTROS";
			this.dgvNotas.Columns[17].Visible = false;
			this.dgvNotas.Columns[17].Width = 80;
			this.dgvNotas.Columns[18].Name = "IMPUESTOS";
			this.dgvNotas.Columns[18].Visible = false;
			this.dgvNotas.Columns[18].Width = 80;
			this.dgvNotas.Columns[19].Name = "FACTURADO";
			this.dgvNotas.Columns[19].Visible = false;
			this.dgvNotas.Columns[19].Width = 80;
			this.dgvNotas.Columns[20].Name = "Precio de Venta Unitario";
			this.dgvNotas.Columns[20].Visible = true;
			this.dgvNotas.Columns[20].Width = 80;
			this.dgvNotas.Columns[21].Name = "ig_grupo";
			this.dgvNotas.Columns[21].Visible = false;
			this.dgvNotas.Columns[21].Width = 80;
			this.dgvNotas.Columns[22].Name = "idgrupo_clasificacion";
			this.dgvNotas.Columns[22].Visible = false;
			this.dgvNotas.Columns[22].Width = 80;
			this.dgvNotas.Columns[23].Name = "TotalAlimentos";
			this.dgvNotas.Columns[23].Visible = false;
			this.dgvNotas.Columns[23].Width = 80;
			this.dgvNotas.Columns[24].Name = "TotalBebidas";
			this.dgvNotas.Columns[24].Visible = false;
			this.dgvNotas.Columns[24].Width = 80;
			this.dgvNotas.Columns[25].Name = "TotalOtros";
			this.dgvNotas.Columns[25].Visible = false;
			this.dgvNotas.Columns[25].Width = 80;
			this.dgvNotas.Columns[26].Name = "TotalAlimentosSinDecs";
			this.dgvNotas.Columns[26].Visible = false;
			this.dgvNotas.Columns[26].Width = 80;
			this.dgvNotas.Columns[27].Name = "TotalBebidasSinDec";
			this.dgvNotas.Columns[27].Visible = false;
			this.dgvNotas.Columns[27].Width = 80;
			this.dgvNotas.Columns[28].Name = "TotalOtrosSinDec";
			this.dgvNotas.Columns[28].Visible = false;
			this.dgvNotas.Columns[28].Width = 80;
			this.dgvNotas.Columns[29].Name = "PrecioSinImpuestos";
			this.dgvNotas.Columns[29].Visible = false;
			this.dgvNotas.Columns[29].Width = 80;
			this.dgvNotas.DefaultCellStyle.Font = new Font("Microsoft Sans Serif", 7.85f, FontStyle.Regular);
			this.dgvNotas.ColumnHeadersDefaultCellStyle.Font = new Font("Microsoft Sans Serif", 7.85f, FontStyle.Regular);
			dataGridViewCheckBoxColumn.Width = 60;
			dataGridViewCheckBoxColumn.Name = "Eliminar";
			this.dgvNotas.Columns.Add(dataGridViewCheckBoxColumn);
			this.DoubleBufferedASD(this.dgvNotas, true);
		}

		// Token: 0x06000E24 RID: 3620 RVA: 0x00010F50 File Offset: 0x0000F350
		public void DoubleBufferedASD(DataGridView dgv, bool setting)
		{
			Type type = dgv.GetType();
			PropertyInfo property = type.GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic);
			property.SetValue(dgv, setting, null);
		}

		// Token: 0x06000E25 RID: 3621 RVA: 0x0011F094 File Offset: 0x0011D494
		private void llenaCombos()
		{
			SqlQuery sqlQuery = new SqlQuery();
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			this.ComboBoxIdEmpresa.Items.Clear();
			this.txtSerie.Clear();
			SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery.execReader("Select distinct(idempresa) from empresas");
			while (sqlDataReader.Read())
			{
				this.ComboBoxIdEmpresa.Items.Add(sqlDataReader[0].ToString());
			}
			sqlDataReader = (SqlDataReader)sqlQuery.execReader("Select distinct(serie) from folios");
			while (sqlDataReader.Read())
			{
			}
			sqlDataReader.Close();
			this.ComboBoxIdEmpresa.SelectedIndex = 0;
			sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn("Select distinct (b) from G");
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

		// Token: 0x06000E26 RID: 3622 RVA: 0x000020A9 File Offset: 0x000004A9
		private void txtBuscarFolio_TextChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x06000E27 RID: 3623 RVA: 0x0003670C File Offset: 0x00034B0C
		private void BtnVolver_Click(object sender, EventArgs e)
		{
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
		}

		// Token: 0x06000E28 RID: 3624 RVA: 0x0011F198 File Offset: 0x0011D598
		public void MostarReporte()
		{
			SqlQuery sqlQuery = new SqlQuery();
			string text = Conversions.ToDate(this.dateFechaIni.Text + " " + this.dateHoraIni.Text).ToString(Tools.strFormatoFechaLargo);
			string text2 = Conversions.ToDate(this.dateFechaFin.Text + " " + this.dateHoraFin.Text).ToString(Tools.strFormatoFechaLargo);
			string text3 = this.txtSerie.Text;
			string text4 = this.txtBuscarFolio.Text;
			string text5 = string.Concat(new string[]
			{
				"select idturno from cheques where numcheque='",
				text4.ToString(),
				"' and fecha between '",
				text,
				"' and  '",
				text2,
				"' and seriefolio = '",
				text3,
				"'"
			});
			SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery.execReader(text5);
			bool flag = sqlDataReader.Read();
			if (flag)
			{
				string text6 = sqlDataReader[0].ToString();
				this.lblidturno_jc.Text = text6;
			}
			text5 = string.Concat(new string[]
			{
				"Select a.foliodet, a.movimiento , a.cantidad ,a.idproducto, e.descripcion , CONVERT(numeric(10,0),a.descuento) as descuento , convert(numeric(10,2), a.preciosinimpuestos * a.descuento / -100) + (a.preciosinimpuestos) as 'preciosinimpuestos', convert(numeric(10,2), a.precio * a.descuento / -100) + (a.precio) as 'precio' , \r\n                    c.fecha , c.nopersonas , c.descuentoimporte , c.subtotal , c.total , c.propina , c.tarjeta , c.efectivo , c.vales , c.otros ,a.impuesto1 , c.facturado , a.precio as 'Precio Catalogo',\r\n\t\t\t\t\tg.idgrupo , z.clasificacionventa , c.totalalimentos , c.totalbebidas , c.totalotros , c.totalalimentossindescuentos , c.totalbebidassindescuentos , c.totalotrossindescuentos , a.preciosinimpuestos as 'PrecioSinImpuestos' , a.idestacion  , a.idmeseroproducto  , convert(datetime,a.hora) as hora\r\n                    from cheqdet A\r\n                    LEFT JOIN productos E on e.idproducto = a.idproducto\r\n                    LEFT JOIN CHEQUES C on c.folio= a.foliodet\r\n\t\t\t\t\tLEFT JOIN grupos G on g.idgrupo = e.idgrupo\r\n\t\t\t\t\tLEFT JOIN gruposiclasificacion Z on z.clasificacionventa = g.clasificacion\r\n                    where a.foliodet in ( select folio from cheques where numcheque='",
				text4.ToString(),
				"' and fecha between '",
				text,
				"' and  '",
				text2,
				"' and seriefolio = '",
				text3,
				"' ) order by a.movimiento"
			});
			try
			{
				sqlDataReader = (SqlDataReader)sqlQuery.execReader(text5);
				this.iniciaGridFolio();
				bool flag2 = !sqlDataReader.HasRows;
				if (flag2)
				{
					this.txtPersonas.Text = "0";
					this.TxtFacturado.Text = "N/A";
					this.txtFechadelTicket.Text = "N/A";
					this.txtEfectivo.Text = "$ 0.00";
					this.txtTarjeta.Text = "$ 0.00";
					this.txtvales.Text = "$ 0.00";
					this.txtotros.Text = "$ 0.00";
					this.txtDescuento.Text = "$ 0.00";
					this.txtPropina.Text = "$ 0.00";
					this.txtSubtotal.Text = "$ 0.00";
					this.txtTotal.Text = "$ 0.00";
					this.BtnAgregarProducto.Visible = false;
					this.btnEliminarProducto.Visible = false;
					this.btnCambiarFormadePago.Visible = false;
					Interaction.MsgBox("No existe el ticket en la base de datos o esta fuera del rango de tu licencia , verifica el folio que estas ingresando! ", MsgBoxStyle.Information, this.Text);
					this.BtnAgregarProducto.Visible = false;
				}
				bool hasRows = sqlDataReader.HasRows;
				if (hasRows)
				{
					while (sqlDataReader.Read())
					{
						string text7 = Conversions.ToString(sqlDataReader[0]);
						this.movimiento = Conversions.ToString(sqlDataReader[1]);
						double num = Conversions.ToDouble(sqlDataReader[2]);
						string text8 = Conversions.ToString(sqlDataReader[3]);
						string text9 = Conversions.ToString(sqlDataReader[4]);
						bool flag3 = Operators.ConditionalCompareObjectEqual(sqlDataReader[5], "0", false);
						string text10;
						if (flag3)
						{
							text10 = "0";
						}
						else
						{
							text10 = Conversions.ToString(sqlDataReader[5]);
						}
						double num2 = Conversions.ToDouble(sqlDataReader[6]);
						double num3 = Conversions.ToDouble(sqlDataReader[7]);
						string text11 = Conversions.ToString(sqlDataReader[8]);
						string text12 = Conversions.ToString(sqlDataReader[9]);
						double num4 = Conversions.ToDouble(sqlDataReader[10]);
						double num5 = Conversions.ToDouble(sqlDataReader[11]);
						double num6 = Conversions.ToDouble(sqlDataReader[12]);
						double num7 = Conversions.ToDouble(sqlDataReader[13]);
						double num8 = Conversions.ToDouble(sqlDataReader[14]);
						double num9 = Conversions.ToDouble(sqlDataReader[15]);
						double num10 = Conversions.ToDouble(sqlDataReader[15]);
						double num11 = Conversions.ToDouble(sqlDataReader[16]);
						double num12 = Conversions.ToDouble(sqlDataReader[17]);
						string text13 = Conversions.ToString(sqlDataReader[18]);
						double num13 = Conversions.ToDouble((num * num2).ToString());
						double num14 = Conversions.ToDouble((num * num3).ToString());
						bool flag4 = Operators.ConditionalCompareObjectEqual(sqlDataReader[19], 0, false);
						string text14;
						if (flag4)
						{
							text14 = "NO FACTURADO";
						}
						else
						{
							text14 = "FACTURADO";
						}
						double num15 = Conversions.ToDouble(sqlDataReader[20]);
						string text15 = Conversions.ToString(sqlDataReader[21]);
						string text16 = Conversions.ToString(sqlDataReader[22]);
						double num16 = Conversions.ToDouble(sqlDataReader[23]);
						double num17 = Conversions.ToDouble(sqlDataReader[24]);
						double num18 = Conversions.ToDouble(sqlDataReader[25]);
						double num19 = Conversions.ToDouble(sqlDataReader[26]);
						double num20 = Conversions.ToDouble(sqlDataReader[27]);
						double num21 = Conversions.ToDouble(sqlDataReader[28]);
						double num22 = Conversions.ToDouble(sqlDataReader[29]);
						string text17 = Conversions.ToString(sqlDataReader[30]);
						string text18 = Conversions.ToString(sqlDataReader[31]);
						this.lblEfectivoTurno1.Text = num10.ToString("N2");
						this.lblFolioIdentity.Text = text7;
						this.lblEfectivoSumar.Text = Conversions.ToString(num9);
						this.lblTarjetasumar.Text = Conversions.ToString(num8);
						this.lblValesSumar.Text = Conversions.ToString(num11);
						this.lblOtrosSUmar.Text = Conversions.ToString(num12);
						this.lblPropinasSumar.Text = Conversions.ToString(num7);
						this.lbltotalvalidacion.Text = Conversions.ToString(num6);
						string text19 = Conversions.ToString(sqlDataReader[32]);
						this.lblIdEstacion.Text = text17;
						this.lblMesero.Text = text18;
						this.lblFechadelProducto.Text = text19;
						this.lblFechadelProducto.Text = Conversions.ToDate(this.lblFechadelProducto.Text).ToString(Tools.strFormatoFechaLargo);
						this.lblidFoliodet.Text = text7;
						this.lblTotalAlimentos.Text = num16.ToString("N2");
						this.lblTotalBebidas.Text = num17.ToString("N2");
						this.lblTotalOtros.Text = num18.ToString("N2");
						this.lblTotalAlimentosDescuento.Text = num19.ToString("N2");
						this.lblTotalBebidasDesc.Text = num20.ToString("N2");
						this.lblTotalOtrosSinDescuento.Text = num21.ToString("N2");
						this.dgvNotas.Rows.Add(new object[]
						{
							text7,
							this.movimiento,
							num,
							text8,
							text9,
							text10 + "% ",
							"$ " + num13.ToString("N2"),
							"$ " + num14.ToString("N2"),
							text11,
							text12,
							"$ " + num4.ToString("N2"),
							"$ " + num5.ToString("N2"),
							"$ " + num6.ToString("N2"),
							"$ " + num7.ToString("N2"),
							"$ " + num8.ToString("N2"),
							"$ " + num9.ToString("N2"),
							"$ " + num11.ToString("N2"),
							"$ " + num12.ToString("N2"),
							text13,
							text14,
							"$ " + num15.ToString("N2"),
							text15,
							text16,
							"$ " + num16.ToString("N2"),
							"$ " + num17.ToString("N2"),
							"$ " + num18.ToString("N2"),
							"$ " + num19.ToString("N2"),
							"$ " + num20.ToString("N2"),
							"$ " + num21.ToString("N2"),
							"$ " + num22.ToString("N2")
						});
						this.txtFechadelTicket.Text = text11;
						this.txtPersonas.Text = text12;
						this.txtDescuento.Text = "$ " + num4.ToString("N2");
						this.txtPropina.Text = "$ " + num7.ToString("N2");
						this.txtSubtotal.Text = "$ " + num5.ToString("N2");
						this.txtTotal.Text = "$ " + num6.ToString("N2");
						this.TxtFacturado.Text = text14;
						this.txtEfectivo.Text = "$ " + num9.ToString("N2");
						this.txtTarjeta.Text = "$ " + num8.ToString("N2");
						this.txtvales.Text = "$ " + num11.ToString("N2");
						this.txtotros.Text = "$ " + num12.ToString("N2");
					}
					bool flag5 = Operators.CompareString(this.TxtFacturado.Text, "FACTURADO", false) == 0;
					if (flag5)
					{
						Interaction.MsgBox("Esta ingresando un folio facturado no puedes editarlo , intenta con otro!", MsgBoxStyle.OkOnly, null);
						this.dgvNotas.Enabled = false;
						this.BtnAgregarProducto.Visible = false;
						this.btnEliminarProducto.Visible = false;
						this.btnCambiarFormadePago.Visible = false;
					}
					this.lblContarFilas.Text = Conversions.ToString(this.dgvNotas.RowCount);
					bool flag6 = this.dgvNotas.RowCount > 0;
					if (flag6)
					{
						this.btnCambiarFormadePago.Visible = true;
					}
				}
				sqlDataReader.Close();
			}
			catch (Exception ex)
			{
			}
			text5 = string.Concat(new string[]
			{
				"select propinafoliomovtocaja from cheques where numcheque = '",
				this.txtBuscarFolio.Text,
				"' and seriefolio = '",
				text3,
				"'"
			});
			sqlDataReader = (SqlDataReader)sqlQuery.execReader(text5);
			bool hasRows2 = sqlDataReader.HasRows;
			if (hasRows2)
			{
				while (sqlDataReader.Read())
				{
					string text20 = Conversions.ToString(sqlDataReader[0]);
					this.lblFolioPagoPropina.Text = text20.ToString();
				}
				sqlDataReader.Close();
			}
			bool flag7 = (Conversions.ToDouble(this.txtDescuento.Text) > 0.0) & (Conversions.ToDouble(this.txtSubtotal.Text) > 0.0);
			if (flag7)
			{
				this.BtnAgregarProducto.Visible = true;
			}
			bool flag8 = Conversions.ToDouble(this.txtSubtotal.Text) < 0.0;
			if (flag8)
			{
				this.txtSubtotal.Text = "$ 0.00";
			}
			this.lblContarFilasEliminar.Text = Conversions.ToString(0);
			this.lblTotalDeFilasDGV.Text = Conversions.ToString(this.dgvNotas.RowCount);
			try
			{
				foreach (object obj in ((IEnumerable)this.dgvNotas.Rows))
				{
					DataGridViewRow dataGridViewRow = (DataGridViewRow)obj;
					bool flag9 = Operators.ConditionalCompareObjectEqual(dataGridViewRow.Cells["Precio C/Descuento S/IVA"].Value, 0, false);
					if (flag9)
					{
						dataGridViewRow.DefaultCellStyle.BackColor = Color.LightBlue;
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
			this.dgvNotas.ClearSelection();
		}

		// Token: 0x06000E29 RID: 3625 RVA: 0x00009494 File Offset: 0x00007894
		private void txtBuscarFolio_Click(object sender, EventArgs e)
		{
			this.txtBuscarFolio.SelectAll();
		}

		// Token: 0x06000E2A RID: 3626 RVA: 0x0011FE6C File Offset: 0x0011E26C
		private void PictureBox1_Click(object sender, EventArgs e)
		{
			this.MostarReporte();
			bool flag = Operators.CompareString(this.TxtFacturado.Text, "FACTURADO", false) == 0;
			if (flag)
			{
				this.dgvNotas.Enabled = false;
				this.btnCambiarFormadePago.Visible = false;
			}
			else
			{
				bool flag2 = (Conversions.ToDouble(this.txtTarjeta.Text) != 0.0) & (Conversions.ToDouble(this.txtEfectivo.Text) != 0.0);
				if (flag2)
				{
					this.dgvNotas.Enabled = true;
					this.btnEliminarProducto.Visible = false;
				}
				else
				{
					bool flag3 = Conversions.ToDouble(this.txtTarjeta.Text) != 0.0;
					if (flag3)
					{
						this.dgvNotas.Enabled = false;
					}
					else
					{
						bool flag4 = Conversions.ToDouble(this.txtEfectivo.Text) != 0.0;
						if (flag4)
						{
							this.dgvNotas.Enabled = true;
							this.btnEliminarProducto.Visible = false;
						}
						else
						{
							bool flag5 = Conversions.ToDouble(this.txtotros.Text) != 0.0;
							if (flag5)
							{
								this.dgvNotas.Enabled = true;
							}
						}
					}
				}
			}
		}

		// Token: 0x06000E2B RID: 3627 RVA: 0x0011FFC4 File Offset: 0x0011E3C4
		private void dgvNotas_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			int rowIndex = e.RowIndex;
			bool flag = e.RowIndex >= 0 && e.ColumnIndex == 30;
			if (flag)
			{
				bool flag2 = this.dgvNotas.RowCount > 0;
				if (flag2)
				{
					bool flag3 = (Conversions.ToDouble(this.txtEfectivo.Text) == 0.0) & (Conversions.ToDouble(this.txtDescuento.Text) >= 0.0);
					if (flag3)
					{
						bool flag4 = Operators.ConditionalCompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["Eliminar"].Value, false, false);
						if (flag4)
						{
							this.dgvNotas.Rows[rowIndex].Cells["Eliminar"].Value = true;
							this.dgvNotas.Rows[rowIndex].DefaultCellStyle.BackColor = Color.Red;
							this.btnEliminarProducto.Visible = true;
							TextBox textBox;
							(textBox = this.txtSubtotal).Text = Conversions.ToString(Operators.AddObject(textBox.Text, Operators.NegateObject(this.dgvNotas.Rows[rowIndex].Cells["Precio C/Descuento S/IVA"].Value)));
							(textBox = this.txtDescuento).Text = Conversions.ToString(Operators.AddObject(textBox.Text, Operators.NegateObject(this.dgvNotas.Rows[rowIndex].Cells["Precio C/Descuento S/IVA"].Value)));
						}
						else
						{
							this.dgvNotas.Rows[rowIndex].Cells["Eliminar"].Value = false;
							this.dgvNotas.Rows[rowIndex].DefaultCellStyle.BackColor = Color.White;
							TextBox textBox;
							(textBox = this.txtSubtotal).Text = Conversions.ToString(Operators.AddObject(textBox.Text, Operators.PlusObject(this.dgvNotas.Rows[rowIndex].Cells["Precio C/Descuento S/IVA"].Value)));
							(textBox = this.txtDescuento).Text = Conversions.ToString(Operators.AddObject(textBox.Text, Operators.PlusObject(this.dgvNotas.Rows[rowIndex].Cells["Precio C/Descuento S/IVA"].Value)));
						}
						double num = Conversions.ToDouble(this.txtSubtotal.Text);
						double num2 = Conversions.ToDouble(this.txtDescuento.Text);
						this.txtSubtotal.Text = "$ " + num.ToString("N2");
						this.txtDescuento.Text = "$ " + num2.ToString("N2");
					}
					this.lblTotalDeFilasDGV.Text = Conversions.ToString(this.dgvNotas.RowCount);
					this.lblContarFilasEliminar.Text = Conversions.ToString(0);
					bool flag6;
					checked
					{
						int num3 = default(int);
						try
						{
							foreach (object obj in ((IEnumerable)this.dgvNotas.Rows))
							{
								DataGridViewRow dataGridViewRow = (DataGridViewRow)obj;
								bool flag5 = Operators.ConditionalCompareObjectEqual(dataGridViewRow.Cells["Eliminar"].Value, true, false);
								if (flag5)
								{
									num3++;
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
						this.lblContarFilasEliminar.Text = num3.ToString();
						double num4 = Conversions.ToDouble(num3.ToString());
						double num5 = (double)this.dgvNotas.RowCount;
						flag6 = num4 == num5;
					}
					if (flag6)
					{
						Interaction.MsgBox("La Cantidad de Productos en el Ticket no puede ser MENOR a 1!", MsgBoxStyle.OkOnly, null);
						Label label;
						(label = this.lblContarFilasEliminar).Text = Conversions.ToString(Conversions.ToDouble(label.Text) - 1.0);
						this.dgvNotas.Rows[rowIndex].Cells["Eliminar"].Value = false;
						this.dgvNotas.Rows[rowIndex].DefaultCellStyle.BackColor = Color.White;
						TextBox textBox;
						(textBox = this.txtSubtotal).Text = Conversions.ToString(Operators.AddObject(textBox.Text, Operators.PlusObject(this.dgvNotas.Rows[rowIndex].Cells["Precio C/Descuento S/IVA"].Value)));
						(textBox = this.txtDescuento).Text = Conversions.ToString(Operators.AddObject(textBox.Text, Operators.PlusObject(this.dgvNotas.Rows[rowIndex].Cells["Precio C/Descuento S/IVA"].Value)));
						double num6 = Conversions.ToDouble(this.txtSubtotal.Text);
						double num7 = Conversions.ToDouble(this.txtDescuento.Text);
						this.txtSubtotal.Text = "$ " + num6.ToString("N2");
						this.txtDescuento.Text = "$ " + num7.ToString("N2");
					}
					bool flag7 = Conversions.ToDouble(this.txtEfectivo.Text) < 0.0;
					if (flag7)
					{
						Interaction.MsgBox("El Efectivo no puede ser menor a $ 0.00!", MsgBoxStyle.OkOnly, null);
						TextBox textBox;
						(textBox = this.txtSubtotal).Text = Conversions.ToString(Operators.AddObject(textBox.Text, Operators.PlusObject(this.dgvNotas.Rows[rowIndex].Cells["Precio C/Descuento S/IVA"].Value)));
						(textBox = this.txtEfectivo).Text = Conversions.ToString(Operators.AddObject(textBox.Text, Operators.PlusObject(this.dgvNotas.Rows[rowIndex].Cells["Precio C/Descuento C/IVA"].Value)));
						this.txtTotal.Text = Conversions.ToString(this.dgvNotas.Rows[rowIndex].Cells["Precio C/Descuento C/IVA"].Value);
						this.dgvNotas.Rows[rowIndex].Cells["Eliminar"].Value = false;
						this.dgvNotas.Rows[rowIndex].DefaultCellStyle.BackColor = Color.White;
						double num8 = Conversions.ToDouble(this.txtSubtotal.Text);
						double num9 = Conversions.ToDouble(this.txtEfectivo.Text);
						double num10 = Conversions.ToDouble(this.txtTotal.Text);
						this.txtSubtotal.Text = "$ " + num8.ToString("N2");
						this.txtEfectivo.Text = "$ " + num9.ToString("N2");
						this.txtTotal.Text = "$ " + num10.ToString("N2");
					}
				}
				bool flag8 = (Conversions.ToDouble(this.txtEfectivo.Text) > 0.0) & (Conversions.ToDouble(this.txtTotal.Text) > 0.0);
				if (flag8)
				{
					bool flag9 = Operators.ConditionalCompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["Eliminar"].Value, false, false);
					if (flag9)
					{
						this.dgvNotas.Rows[rowIndex].Cells["Eliminar"].Value = true;
						this.dgvNotas.Rows[rowIndex].DefaultCellStyle.BackColor = Color.Red;
						this.btnEliminarProducto.Visible = true;
						double num11 = Conversions.ToDouble(this.dgvNotas.Rows[rowIndex].Cells["Precio C/Descuento C/IVA"].Value);
						double num12 = Conversions.ToDouble(this.dgvNotas.Rows[rowIndex].Cells["Precio C/Descuento S/IVA"].Value);
						double num13 = Conversions.ToDouble(this.dgvNotas.Rows[rowIndex].Cells["PrecioSinImpuestos"].Value);
						TextBox textBox;
						(textBox = this.txtSubtotal).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) - Conversions.ToDouble(num12.ToString("N2")));
						(textBox = this.txtTotal).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) - Conversions.ToDouble(num11.ToString("N2")));
						(textBox = this.txtEfectivo).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) - Conversions.ToDouble(num11.ToString("N2")));
						double num14 = Conversions.ToDouble(this.txtSubtotal.Text);
						double num15 = Conversions.ToDouble(this.txtTotal.Text);
						double num16 = Conversions.ToDouble(this.txtEfectivo.Text);
						this.txtSubtotal.Text = "$ " + num14.ToString("N2");
						this.txtTotal.Text = "$ " + num15.ToString("N2");
						this.txtEfectivo.Text = "$ " + num16.ToString("N2");
						bool flag10 = Operators.ConditionalCompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["idgrupo_clasificacion"].Value, "2", false);
						if (flag10)
						{
							Label label;
							(label = this.lblTotalAlimentos).Text = Conversions.ToString(Conversions.ToDouble(label.Text) - Conversions.ToDouble(num12.ToString("N2")));
							(label = this.lblTotalAlimentosDescuento).Text = Conversions.ToString(Conversions.ToDouble(label.Text) - Conversions.ToDouble(num13.ToString("N2")));
						}
						else
						{
							bool flag11 = Operators.ConditionalCompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["idgrupo_clasificacion"].Value, "1", false);
							if (flag11)
							{
								Label label;
								(label = this.lblTotalBebidas).Text = Conversions.ToString(Conversions.ToDouble(label.Text) - Conversions.ToDouble(num12.ToString("N2")));
								(label = this.lblTotalBebidasDesc).Text = Conversions.ToString(Conversions.ToDouble(label.Text) - Conversions.ToDouble(num13.ToString("N2")));
							}
							else
							{
								bool flag12 = Operators.ConditionalCompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["idgrupo_clasificacion"].Value, "3", false);
								if (flag12)
								{
									Label label;
									(label = this.lblTotalOtros).Text = Conversions.ToString(Conversions.ToDouble(label.Text) - Conversions.ToDouble(num12.ToString("N2")));
									(label = this.lblTotalOtrosSinDescuento).Text = Conversions.ToString(Conversions.ToDouble(label.Text) - Conversions.ToDouble(num13.ToString("N2")));
								}
							}
						}
					}
					else
					{
						this.dgvNotas.Rows[rowIndex].Cells["Eliminar"].Value = false;
						this.dgvNotas.Rows[rowIndex].DefaultCellStyle.BackColor = Color.White;
						TextBox textBox;
						(textBox = this.txtTotal).Text = Conversions.ToString(Operators.AddObject(textBox.Text, Operators.PlusObject(this.dgvNotas.Rows[rowIndex].Cells["Precio C/Descuento C/IVA"].Value)));
						(textBox = this.txtSubtotal).Text = Conversions.ToString(Operators.AddObject(textBox.Text, Operators.PlusObject(this.dgvNotas.Rows[rowIndex].Cells["Precio C/Descuento S/IVA"].Value)));
						(textBox = this.txtEfectivo).Text = Conversions.ToString(Operators.AddObject(textBox.Text, Operators.PlusObject(this.dgvNotas.Rows[rowIndex].Cells["Precio C/Descuento C/IVA"].Value)));
						bool flag13 = Operators.ConditionalCompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["idgrupo_clasificacion"].Value, "2", false);
						if (flag13)
						{
							Label label;
							(label = this.lblTotalAlimentos).Text = Conversions.ToString(Operators.AddObject(label.Text, Operators.PlusObject(this.dgvNotas.Rows[rowIndex].Cells["Precio C/Descuento S/IVA"].Value)));
							(label = this.lblTotalAlimentosDescuento).Text = Conversions.ToString(Operators.AddObject(label.Text, Operators.PlusObject(this.dgvNotas.Rows[rowIndex].Cells["PrecioSinImpuestos"].Value)));
						}
						else
						{
							bool flag14 = Operators.ConditionalCompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["idgrupo_clasificacion"].Value, "1", false);
							if (flag14)
							{
								Label label;
								(label = this.lblTotalBebidas).Text = Conversions.ToString(Operators.AddObject(label.Text, Operators.PlusObject(this.dgvNotas.Rows[rowIndex].Cells["Precio C/Descuento S/IVA"].Value)));
								(label = this.lblTotalBebidasDesc).Text = Conversions.ToString(Operators.AddObject(label.Text, Operators.PlusObject(this.dgvNotas.Rows[rowIndex].Cells["PrecioSinImpuestos"].Value)));
							}
							else
							{
								bool flag15 = Operators.ConditionalCompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["idgrupo_clasificacion"].Value, "3", false);
								if (flag15)
								{
									Label label;
									(label = this.lblTotalOtros).Text = Conversions.ToString(Operators.AddObject(label.Text, Operators.PlusObject(this.dgvNotas.Rows[rowIndex].Cells["Precio C/Descuento S/IVA"].Value)));
									(label = this.lblTotalOtrosSinDescuento).Text = Conversions.ToString(Operators.AddObject(label.Text, Operators.PlusObject(this.dgvNotas.Rows[rowIndex].Cells["PrecioSinImpuestos"].Value)));
								}
							}
						}
						double num17 = Conversions.ToDouble(this.txtTotal.Text);
						double num18 = Conversions.ToDouble(this.txtSubtotal.Text);
						double num19 = Conversions.ToDouble(this.txtEfectivo.Text);
						this.txtTotal.Text = "$ " + num17.ToString("N2");
						this.txtSubtotal.Text = "$ " + num18.ToString("N2");
						this.txtEfectivo.Text = "$ " + num19.ToString("N2");
					}
					this.lblTotalDeFilasDGV.Text = Conversions.ToString(this.dgvNotas.RowCount);
					bool flag17;
					checked
					{
						int num20 = default(int);
						try
						{
							foreach (object obj2 in ((IEnumerable)this.dgvNotas.Rows))
							{
								DataGridViewRow dataGridViewRow2 = (DataGridViewRow)obj2;
								bool flag16 = Operators.ConditionalCompareObjectEqual(dataGridViewRow2.Cells["Eliminar"].Value, true, false);
								if (flag16)
								{
									num20++;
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
						this.lblContarFilasEliminar.Text = num20.ToString();
						double num21 = Conversions.ToDouble(num20.ToString());
						double num22 = (double)this.dgvNotas.RowCount;
						flag17 = num21 == num22;
					}
					if (flag17)
					{
						Interaction.MsgBox("La Cantidad de Productos en el Ticket no puede ser MENOR a 1!", MsgBoxStyle.OkOnly, null);
						Label label;
						(label = this.lblContarFilasEliminar).Text = Conversions.ToString(Conversions.ToDouble(label.Text) - 1.0);
						this.dgvNotas.Rows[rowIndex].Cells["Eliminar"].Value = false;
						this.dgvNotas.Rows[rowIndex].DefaultCellStyle.BackColor = Color.White;
						TextBox textBox;
						(textBox = this.txtSubtotal).Text = Conversions.ToString(Operators.AddObject(textBox.Text, Operators.PlusObject(this.dgvNotas.Rows[rowIndex].Cells["Precio C/Descuento S/IVA"].Value)));
						(textBox = this.txtEfectivo).Text = Conversions.ToString(Operators.AddObject(textBox.Text, Operators.PlusObject(this.dgvNotas.Rows[rowIndex].Cells["Precio C/Descuento C/IVA"].Value)));
						this.txtTotal.Text = Conversions.ToString(this.dgvNotas.Rows[rowIndex].Cells["Precio C/Descuento C/IVA"].Value);
						double num23 = Conversions.ToDouble(this.txtSubtotal.Text);
						double num24 = Conversions.ToDouble(this.txtEfectivo.Text);
						double num25 = Conversions.ToDouble(this.txtTotal.Text);
						this.txtSubtotal.Text = "$ " + num23.ToString("N2");
						this.txtEfectivo.Text = "$ " + num24.ToString("N2");
						this.txtTotal.Text = "$ " + num25.ToString("N2");
					}
					bool flag18 = Conversions.ToDouble(this.txtEfectivo.Text) < 0.0;
					if (flag18)
					{
						Interaction.MsgBox("El Efectivo no puede ser menor a $ 0.00!", MsgBoxStyle.OkOnly, null);
						TextBox textBox;
						(textBox = this.txtSubtotal).Text = Conversions.ToString(Operators.AddObject(textBox.Text, Operators.PlusObject(this.dgvNotas.Rows[rowIndex].Cells["Precio C/Descuento S/IVA"].Value)));
						(textBox = this.txtEfectivo).Text = Conversions.ToString(Operators.AddObject(textBox.Text, Operators.PlusObject(this.dgvNotas.Rows[rowIndex].Cells["Precio C/Descuento C/IVA"].Value)));
						this.txtTotal.Text = Conversions.ToString(this.dgvNotas.Rows[rowIndex].Cells["Precio C/Descuento C/IVA"].Value);
						this.dgvNotas.Rows[rowIndex].Cells["Eliminar"].Value = false;
						this.dgvNotas.Rows[rowIndex].DefaultCellStyle.BackColor = Color.White;
						double num26 = Conversions.ToDouble(this.txtSubtotal.Text);
						double num27 = Conversions.ToDouble(this.txtEfectivo.Text);
						double num28 = Conversions.ToDouble(this.txtTotal.Text);
						this.txtSubtotal.Text = "$ " + num26.ToString("N2");
						this.txtEfectivo.Text = "$ " + num27.ToString("N2");
						this.txtTotal.Text = "$ " + num28.ToString("N2");
					}
				}
			}
			try
			{
				foreach (object obj3 in ((IEnumerable)this.dgvNotas.Rows))
				{
					DataGridViewRow dataGridViewRow3 = (DataGridViewRow)obj3;
					bool flag19 = Conversions.ToBoolean(Operators.AndObject(Operators.CompareObjectEqual(dataGridViewRow3.Cells["Precio C/Descuento S/IVA"].Value, 0, false), Operators.CompareObjectEqual(dataGridViewRow3.Cells["Eliminar"].Value, false, false)));
					if (flag19)
					{
						dataGridViewRow3.DefaultCellStyle.BackColor = Color.LightBlue;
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
			this.lblContarFilas.Text = Conversions.ToString(this.dgvNotas.RowCount);
			this.dgvNotas.ClearSelection();
		}

		// Token: 0x06000E2C RID: 3628 RVA: 0x00121570 File Offset: 0x0011F970
		private void btnEliminarProducto_Click(object sender, EventArgs e)
		{
			string text = this.txtSerie.Text;
			object obj = "SE ELIMINARÁN LOS PRODUCTOS SELECCIONADOS, Deseas continuar?";
			object obj2 = 276;
			object obj3 = "ATENCIÓN!!!";
			object obj4 = Interaction.MsgBox(RuntimeHelpers.GetObjectValue(obj), (MsgBoxStyle)Conversions.ToInteger(obj2), RuntimeHelpers.GetObjectValue(obj3));
			bool flag = Operators.ConditionalCompareObjectEqual(obj4, MsgBoxResult.Yes, false);
			if (flag)
			{
				this.btnCambiarFormadePago.Visible = false;
				this.btnEliminarProducto.Visible = false;
				SqlQuery sqlQuery = new SqlQuery();
				string text8;
				try
				{
					foreach (object obj5 in ((IEnumerable)this.dgvNotas.Rows))
					{
						DataGridViewRow dataGridViewRow = (DataGridViewRow)obj5;
						double num = Conversions.ToDouble(this.txtSubtotal.Text);
						bool flag2 = Operators.ConditionalCompareObjectEqual(dataGridViewRow.Cells["Eliminar"].Value, true, false);
						if (flag2)
						{
							string text2 = Conversions.ToString(dataGridViewRow.Cells["id_nota"].Value);
							string text3 = Conversions.ToString(dataGridViewRow.Cells["Mov."].Value);
							double num2 = Conversions.ToDouble(this.txtSubtotal.Text);
							double num3 = Conversions.ToDouble(this.txtTotal.Text);
							double num4 = Conversions.ToDouble(this.txtTarjeta.Text);
							double num5 = Conversions.ToDouble(this.txtEfectivo.Text);
							double num6 = Conversions.ToDouble(this.txtvales.Text);
							double num7 = Conversions.ToDouble(this.txtotros.Text);
							double num8 = Conversions.ToDouble(this.lblTotalAlimentos.Text);
							double num9 = Conversions.ToDouble(this.lblTotalBebidas.Text);
							double num10 = Conversions.ToDouble(this.lblTotalOtros.Text);
							double num11 = num * 0.16;
							string text4 = this.lblTotalAlimentosDescuento.Text;
							double num12 = Conversions.ToDouble(this.lblTotalBebidasDesc.Text);
							double num13 = Conversions.ToDouble(this.lblTotalOtrosSinDescuento.Text);
							string text5 = this.lblidturno_jc.Text;
							double num14 = Conversions.ToDouble(this.lblEfectivoTurno1.Text);
							SqlQuery sqlQuery2 = new SqlQuery();
							string text6 = "Select idformadepago from formasdepago where descripcion = 'Efectivo'";
							SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery.execReader(text6);
							bool hasRows = sqlDataReader.HasRows;
							if (hasRows)
							{
								sqlDataReader.Read();
								string text7 = Conversions.ToString(sqlDataReader[0]);
								try
								{
									text8 = string.Concat(new string[] { "delete from chequespagos where idformadepago ='", text7, "' and folio in  ( ", text2, ")" });
									sqlQuery.execQuery(text8);
								}
								catch (Exception ex)
								{
								}
							}
							sqlDataReader.Close();
							try
							{
								text8 = string.Concat(new string[]
								{
									"Update Turnos set Efectivo = Efectivo - ",
									num14.ToString(),
									"  where idturno = '",
									text5.ToString(),
									"' "
								});
								sqlQuery.execQuery(text8);
							}
							catch (Exception ex2)
							{
							}
							try
							{
								text8 = string.Concat(new string[] { "delete from cheqdet where foliodet In ( ", text2, ")  And movimiento In ( ", text3, ") " });
								sqlQuery.execQuery(text8);
							}
							catch (Exception ex3)
							{
							}
							try
							{
								text8 = string.Concat(new string[]
								{
									"Update cheques Set total = '",
									num3.ToString(),
									"' , subtotal='",
									num2.ToString(),
									"' ,  Tarjeta='",
									num4.ToString(),
									"' ,  Efectivo='",
									num5.ToString(),
									"',  Vales='",
									num6.ToString(),
									"' ,  Otros='",
									num7.ToString(),
									"'   where folio in  ( ",
									text2,
									") and seriefolio = '",
									text,
									"' "
								});
								sqlQuery.execQuery(text8);
							}
							catch (Exception ex4)
							{
							}
							string text9 = this.lblidturno_jc.Text;
							try
							{
								text8 = string.Concat(new string[]
								{
									"Update cheques set totalconpropina = '",
									num3.ToString(),
									"' , TotalConCargo='",
									num3.ToString(),
									"' ,  TotalConPropinaCargo='",
									num3.ToString(),
									"' ,  TotalSinDescuento='",
									num2.ToString(),
									"',  SubtotalConDescuento='",
									num2.ToString(),
									"' ,  totalalimentos='",
									num8.ToString(),
									"' ,  totalbebidas='",
									num9.ToString(),
									"' ,  totalotros='",
									num10.ToString(),
									"' ,  totalimpuesto1='",
									num11.ToString(),
									"' ,  totalimpuestod1='",
									num11.ToString(),
									"'    where folio in  ( ",
									text2,
									") and seriefolio = '",
									text,
									"'"
								});
								sqlQuery.execQuery(text8);
							}
							catch (Exception ex5)
							{
							}
							SqlQuery sqlQuery3 = new SqlQuery();
							string text10 = "Select idformadepago from formasdepago where descripcion = 'Efectivo'";
							SqlDataReader sqlDataReader2 = (SqlDataReader)sqlQuery.execReader(text10);
							bool hasRows2 = sqlDataReader2.HasRows;
							if (hasRows2)
							{
								while (sqlDataReader2.Read())
								{
									string text11 = Conversions.ToString(sqlDataReader2[0]);
									try
									{
										text8 = string.Concat(new string[]
										{
											" insert into chequespagos (folio,idformadepago,importe,propina,tipodecambio,referencia,idturno_cierre,procesado,sistema_envio)\r\n                values ('",
											text2.ToString(),
											"','",
											text11.ToString(),
											"','",
											num5.ToString(),
											"','0','1','','",
											text9.ToString(),
											"','1','1')"
										});
										sqlQuery.execQuery(text8);
									}
									catch (Exception ex6)
									{
									}
								}
							}
							sqlDataReader2.Close();
							try
							{
								text8 = string.Concat(new string[]
								{
									"Update cheques set totalalimentossindescuentos = '",
									text4.ToString(),
									"' , totalbebidassindescuentos = '",
									num12.ToString(),
									"' , totalotrossindescuentos = '",
									num13.ToString(),
									"' where folio in  ( ",
									text2,
									") and seriefolio = '",
									text,
									"'"
								});
								sqlQuery.execQuery(text8);
							}
							catch (Exception ex7)
							{
							}
							try
							{
								text8 = string.Concat(new string[]
								{
									"Update Turnos set Efectivo = Efectivo + ",
									num5.ToString(),
									"  where idturno = '",
									text5.ToString(),
									"' "
								});
								sqlQuery.execQuery(text8);
							}
							catch (Exception ex8)
							{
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
				SqlQuery sqlQuery4 = new SqlQuery();
				SqlQuery sqlQuery5 = new SqlQuery();
				string text12 = this.txtPersonas.Text;
				string text13 = this.lblidFoliodet.Text;
				string text14 = this.lblContarFilas.Text;
				try
				{
					string text15 = string.Concat(new string[]
					{
						"Update cheques Set nopersonas = '",
						text12.ToString(),
						"' , descuentoimporte='",
						this.txtDescuento.Text,
						"'  where folio in  ( ",
						text13.ToString(),
						") and seriefolio = '",
						text,
						"' "
					});
					sqlQuery5.execQuery(text15);
				}
				catch (Exception ex9)
				{
				}
				try
				{
					string text15 = string.Concat(new string[]
					{
						"Update cheques set cambio=0  where folio in  ( ",
						text13.ToString(),
						") and seriefolio = '",
						text,
						"' "
					});
					sqlQuery5.execQuery(text15);
				}
				catch (Exception ex10)
				{
				}
				try
				{
					string text15 = string.Concat(new string[]
					{
						"Update cheques set totalarticulos = '",
						text14.ToString(),
						"' where folio in  ( ",
						text13.ToString(),
						") and seriefolio = '",
						text,
						"' "
					});
					sqlQuery5.execQuery(text15);
				}
				catch (Exception ex11)
				{
				}
				int num15 = 0;
				text8 = "SELECT movimiento,hora,idproducto from cheqdet where foliodet ='" + text13.ToString() + "' order by hora,movimiento asc";
				SqlDataReader sqlDataReader3 = (SqlDataReader)sqlQuery.execReader(text8);
				bool hasRows3 = sqlDataReader3.HasRows;
				checked
				{
					if (hasRows3)
					{
						while (sqlDataReader3.Read())
						{
							int num16 = Conversions.ToInteger(sqlDataReader3[0]);
							DateTime dateTime = Conversions.ToDate(sqlDataReader3[1]);
							string text16 = Conversions.ToString(sqlDataReader3[2]);
							num15++;
							text8 = string.Concat(new string[]
							{
								"  Update cheqdet set movimiento = ",
								num15.ToString(),
								" where foliodet ='",
								text13.ToString(),
								"' and movimiento=",
								num16.ToString(),
								" and hora='",
								dateTime.ToString(Tools.strFormatoFechaLargo),
								"' and idproducto='",
								text16.ToString(),
								"'"
							});
							sqlQuery.execQuery(text8);
						}
					}
					this.MostarReporte();
					this.BtnVolver.Visible = false;
					this.BtnAgregarProducto.Visible = true;
					this.btnEliminarProducto.Visible = false;
				}
			}
			bool flag3 = Operators.ConditionalCompareObjectEqual(obj4, MsgBoxResult.No, false);
			if (flag3)
			{
				this.btnEliminarProducto.Visible = false;
				this.MostarReporte();
				this.btnEliminarProducto.Visible = false;
			}
			this.DgvTicketsPeriodo.Rows.Clear();
			this.iniciaGridVerTickets();
			this.MostrarTickets();
		}

		// Token: 0x06000E2D RID: 3629 RVA: 0x000020A9 File Offset: 0x000004A9
		private void btnAplicar_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06000E2E RID: 3630 RVA: 0x001220A0 File Offset: 0x001204A0
		private void BtnAgregarProducto_Click(object sender, EventArgs e)
		{
			this.PanelBuscarProducto.Visible = true;
			this.BtnVolver.Visible = true;
			this.iniciaGridProductos();
			this.MostrarReporteProductos1();
			this.lblContadorJC.Text = Conversions.ToString(0);
			this.txtBuscarProducto.Text = "";
		}

		// Token: 0x06000E2F RID: 3631 RVA: 0x000094A3 File Offset: 0x000078A3
		private void PictureBox4_Click(object sender, EventArgs e)
		{
			this.PanelBuscarProducto.Visible = false;
			this.btnEliminarProducto.Visible = false;
			this.MostarReporte();
		}

		// Token: 0x06000E30 RID: 3632 RVA: 0x001220FC File Offset: 0x001204FC
		private void iniciaGridProductos()
		{
			this.DoubleBufferedASD(this.dgwProductos, true);
			DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn = new DataGridViewCheckBoxColumn();
			this.dgwProductos.Rows.Clear();
			this.dgwProductos.ColumnCount = 30;
			this.dgwProductos.Columns[0].Name = "id_Producto";
			this.dgwProductos.Columns[0].Visible = false;
			this.dgwProductos.Columns[0].ReadOnly = true;
			this.dgwProductos.Columns[1].Name = "Cant.";
			this.dgwProductos.Columns[1].Width = 60;
			this.dgwProductos.Columns[1].ReadOnly = false;
			this.dgwProductos.Columns[2].Name = "Descripcion";
			this.dgwProductos.Columns[2].Width = 250;
			this.dgwProductos.Columns[2].ReadOnly = true;
			this.dgwProductos.Columns[3].Name = "Descuento %";
			this.dgwProductos.Columns[3].Width = 80;
			this.dgwProductos.Columns[3].Visible = true;
			this.dgwProductos.Columns[3].ReadOnly = false;
			this.dgwProductos.Columns[4].Name = "Precio C/Descuento S/IVA";
			this.dgwProductos.Columns[4].Width = 90;
			this.dgwProductos.Columns[4].Visible = false;
			this.dgwProductos.Columns[4].ReadOnly = true;
			this.dgwProductos.Columns[5].Name = "Precio C/Descuento C/IVA";
			this.dgwProductos.Columns[5].Width = 90;
			this.dgwProductos.Columns[5].Visible = false;
			this.dgwProductos.Columns[5].ReadOnly = true;
			this.dgwProductos.Columns[6].Name = "Precio Venta C/IVA";
			this.dgwProductos.Columns[6].Width = 90;
			this.dgwProductos.Columns[6].Visible = true;
			this.dgwProductos.Columns[6].ReadOnly = true;
			this.dgwProductos.Columns[7].Name = "Precio sin mpuestos C/Descuento";
			this.dgwProductos.Columns[7].Width = 90;
			this.dgwProductos.Columns[7].Visible = true;
			this.dgwProductos.Columns[7].ReadOnly = true;
			this.dgwProductos.Columns[8].Name = "Precio con impuestos C/Descuento";
			this.dgwProductos.Columns[8].Visible = true;
			this.dgwProductos.Columns[8].Width = 90;
			this.dgwProductos.Columns[8].ReadOnly = true;
			this.dgwProductos.Columns[9].Name = "ID_Grupo";
			this.dgwProductos.Columns[9].Visible = false;
			this.dgwProductos.Columns[9].Width = 80;
			this.dgwProductos.Columns[10].Name = "Id_grupo_clasificacion";
			this.dgwProductos.Columns[10].Visible = false;
			this.dgwProductos.Columns[10].Width = 80;
			this.dgwProductos.Columns[11].Name = "Preciosinimpuestos";
			this.dgwProductos.Columns[11].Visible = false;
			this.dgwProductos.Columns[11].Width = 80;
			this.dgwProductos.Columns[12].Name = "Total";
			this.dgwProductos.Columns[12].Visible = false;
			this.dgwProductos.Columns[12].Width = 80;
			this.dgwProductos.Columns[13].Name = "Propina";
			this.dgwProductos.Columns[13].Visible = false;
			this.dgwProductos.Columns[13].Width = 80;
			this.dgwProductos.Columns[14].Name = "Tarjeta";
			this.dgwProductos.Columns[14].Visible = false;
			this.dgwProductos.Columns[14].Width = 80;
			this.dgwProductos.Columns[15].Name = "Efectivo";
			this.dgwProductos.Columns[15].Visible = false;
			this.dgwProductos.Columns[15].Width = 80;
			this.dgwProductos.Columns[16].Name = "Vales";
			this.dgwProductos.Columns[16].Visible = false;
			this.dgwProductos.Columns[16].Width = 80;
			this.dgwProductos.Columns[17].Name = "Otros";
			this.dgwProductos.Columns[17].Visible = false;
			this.dgwProductos.Columns[17].Width = 80;
			this.dgwProductos.Columns[18].Name = "Impuesto";
			this.dgwProductos.Columns[18].Visible = false;
			this.dgwProductos.Columns[18].Width = 80;
			this.dgwProductos.Columns[19].Name = "Facturado";
			this.dgwProductos.Columns[19].Visible = false;
			this.dgwProductos.Columns[19].Width = 80;
			this.dgwProductos.Columns[20].Name = "Precio de Venta";
			this.dgwProductos.Columns[20].Visible = false;
			this.dgwProductos.Columns[20].Width = 80;
			this.dgwProductos.Columns[21].Name = "ig_grupo";
			this.dgwProductos.Columns[21].Visible = false;
			this.dgwProductos.Columns[21].Width = 80;
			this.dgwProductos.Columns[22].Name = "idgrupo_clasificacion";
			this.dgwProductos.Columns[22].Visible = false;
			this.dgwProductos.Columns[22].Width = 80;
			this.dgwProductos.Columns[23].Name = "TotalAlimentos";
			this.dgwProductos.Columns[23].Visible = false;
			this.dgwProductos.Columns[23].Width = 80;
			this.dgwProductos.Columns[24].Name = "TotalBebidas";
			this.dgwProductos.Columns[24].Visible = false;
			this.dgwProductos.Columns[24].Width = 80;
			this.dgwProductos.Columns[25].Name = "TotalOtros";
			this.dgwProductos.Columns[25].Visible = false;
			this.dgwProductos.Columns[25].Width = 80;
			this.dgwProductos.Columns[26].Name = "TotalAlimentosSinDecs";
			this.dgwProductos.Columns[26].Visible = false;
			this.dgwProductos.Columns[26].Width = 80;
			this.dgwProductos.Columns[27].Name = "TotalBebidasSinDec";
			this.dgwProductos.Columns[27].Visible = false;
			this.dgwProductos.Columns[27].Width = 80;
			this.dgwProductos.Columns[28].Name = "TotalOtrosSinDec";
			this.dgwProductos.Columns[28].Visible = false;
			this.dgwProductos.Columns[28].Width = 80;
			this.dgwProductos.Columns[29].Name = "PrecioSinImpuestos";
			this.dgwProductos.Columns[29].Visible = false;
			this.dgwProductos.Columns[29].Width = 80;
			dataGridViewCheckBoxColumn.Width = 60;
			dataGridViewCheckBoxColumn.Name = "Agregar";
			this.dgwProductos.Columns.Add(dataGridViewCheckBoxColumn);
		}

		// Token: 0x06000E31 RID: 3633 RVA: 0x00122B3C File Offset: 0x00120F3C
		public void MostrarReporteProductos()
		{
			SqlQuery sqlQuery = new SqlQuery();
			string text = this.txtBuscarProducto.Text;
			string text2 = this.txtSerie.Text;
			string text3 = "SELECT a.idproducto ,a.Descripcion , b.preciosinimpuestos , b.precio , b.precio as 'Precio de Venta' , c.idgrupo , d.clasificacionventa , b.preciosinimpuestos  FROM productos A \r\n\t                Inner Join Productosdetalle B on b.idproducto = a.idproducto\r\n\t\t\t\t\tInner Join grupos c on c.idgrupo = a.idgrupo\r\n\t\t\t\t\tINNER JOIN gruposiclasificacion d on d.clasificacionventa = c.clasificacion\r\n        WHERE a.Descripcion Like '%" + this.txtBuscarProducto.Text + "%'";
			SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery.execReader(text3);
			this.iniciaGridProductos();
			this.DoubleBufferedASD(this.dgwProductos, true);
			bool hasRows = sqlDataReader.HasRows;
			if (hasRows)
			{
				while (sqlDataReader.Read())
				{
					string text4 = Conversions.ToString(sqlDataReader[0]);
					string text5 = Conversions.ToString(sqlDataReader[1]);
					double num = Conversions.ToDouble(sqlDataReader[2]);
					double num2 = Conversions.ToDouble(sqlDataReader[3]);
					double num3 = Conversions.ToDouble(sqlDataReader[4]);
					string text6 = Conversions.ToString(sqlDataReader[5]);
					string text7 = Conversions.ToString(sqlDataReader[6]);
					double num4 = Conversions.ToDouble(sqlDataReader[7]);
					this.dgwProductos.Rows.Add(new object[]
					{
						text4,
						"1",
						text5,
						"0",
						"$ " + num.ToString("N2"),
						"$ " + num2.ToString("N2"),
						"$ " + num3.ToString("N2"),
						"0.00",
						"0.00",
						text6,
						text7,
						num4
					});
				}
				sqlDataReader.Close();
			}
		}

		// Token: 0x06000E32 RID: 3634 RVA: 0x00122CE8 File Offset: 0x001210E8
		public void MostrarReporteProductos1()
		{
			SqlQuery sqlQuery = new SqlQuery();
			string text = this.txtBuscarProducto.Text;
			string text2 = this.txtSerie.Text;
			string text3 = "SELECT a.idproducto ,a.Descripcion , b.preciosinimpuestos , b.precio , b.precio as 'Precio de Venta' , c.idgrupo , d.clasificacionventa , b.preciosinimpuestos  FROM productos A \r\n\t                Inner Join Productosdetalle B on b.idproducto = a.idproducto\r\n\t\t\t\t\tInner Join grupos c on c.idgrupo = a.idgrupo\r\n\t\t\t\t\tINNER JOIN gruposiclasificacion d on d.clasificacionventa = c.clasificacion";
			SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery.execReader(text3);
			this.iniciaGridProductos();
			this.DoubleBufferedASD(this.dgwProductos, true);
			bool hasRows = sqlDataReader.HasRows;
			if (hasRows)
			{
				while (sqlDataReader.Read())
				{
					string text4 = Conversions.ToString(sqlDataReader[0]);
					string text5 = Conversions.ToString(sqlDataReader[1]);
					double num = Conversions.ToDouble(sqlDataReader[2]);
					double num2 = Conversions.ToDouble(sqlDataReader[3]);
					double num3 = Conversions.ToDouble(sqlDataReader[4]);
					string text6 = Conversions.ToString(sqlDataReader[5]);
					string text7 = Conversions.ToString(sqlDataReader[6]);
					double num4 = Conversions.ToDouble(sqlDataReader[7]);
					this.dgwProductos.Rows.Add(new object[]
					{
						text4,
						"1",
						text5,
						"0",
						"$ " + num.ToString("N2"),
						"$ " + num2.ToString("N2"),
						"$ " + num3.ToString("N2"),
						"0.00",
						"0.00",
						text6,
						text7,
						num4
					});
				}
				sqlDataReader.Close();
			}
		}

		// Token: 0x06000E33 RID: 3635 RVA: 0x000094C7 File Offset: 0x000078C7
		private void txtBuscarProducto_TextChanged(object sender, EventArgs e)
		{
			this.MostrarReporteProductos();
		}

		// Token: 0x06000E34 RID: 3636 RVA: 0x000094D1 File Offset: 0x000078D1
		private void txtBuscarProducto_Click(object sender, EventArgs e)
		{
			this.txtBuscarProducto.SelectAll();
		}

		// Token: 0x06000E35 RID: 3637 RVA: 0x00122E80 File Offset: 0x00121280
		private void dgwProductos_CellValueChanged(object sender, DataGridViewCellEventArgs e)
		{
			double num = 0.0;
			double num2 = 0.0;
			double num3 = 0.0;
			bool flag = this.dgwProductos[1, e.RowIndex].Value != null;
			if (flag)
			{
				num = Conversions.ToDouble(this.dgwProductos[1, e.RowIndex].Value);
			}
			bool flag2 = this.dgwProductos[4, e.RowIndex].Value != null;
			if (flag2)
			{
				num2 = Conversions.ToDouble(this.dgwProductos[4, e.RowIndex].Value);
			}
			bool flag3 = this.dgwProductos[3, e.RowIndex].Value != null;
			if (flag3)
			{
				num3 = Conversions.ToDouble(this.dgwProductos[3, e.RowIndex].Value);
			}
			bool flag4 = this.dgwProductos[7, e.RowIndex].Value != null;
			if (flag4)
			{
				double num4 = Conversions.ToDouble(this.dgwProductos[7, e.RowIndex].Value);
			}
			double num5 = (num * num2 + num * num2 * (-num3 / 100.0)) * Conversions.ToDouble(1.16.ToString("N2"));
			double num6 = Conversions.ToDouble((num * num2 + num * num2 * (-num3 / 100.0)).ToString("N2"));
			this.dgwProductos[7, e.RowIndex].Value = "$ " + num6.ToString("N2");
			double num7 = Conversions.ToDouble(Math.Round(num5).ToString("N2"));
			this.dgwProductos[8, e.RowIndex].Value = "$ " + num7.ToString("N2");
		}

		// Token: 0x06000E36 RID: 3638 RVA: 0x000020A9 File Offset: 0x000004A9
		private void dgwProductos_CellContentClick(object sender, DataGridViewCellEventArgs e)
		{
		}

		// Token: 0x06000E37 RID: 3639 RVA: 0x00123094 File Offset: 0x00121494
		private void dgwProductos_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			int rowIndex = e.RowIndex;
			bool flag = e.RowIndex >= 0 && e.ColumnIndex == 30;
			if (flag)
			{
				bool flag2 = Operators.ConditionalCompareObjectEqual(this.dgwProductos.Rows[rowIndex].Cells["Agregar"].Value, false, false);
				if (flag2)
				{
					this.dgwProductos.Rows[rowIndex].Cells["Agregar"].Value = true;
					this.dgwProductos.Rows[rowIndex].DefaultCellStyle.BackColor = Color.Red;
					Label label;
					(label = this.lblContadorJC).Text = Conversions.ToString(Conversions.ToDouble(label.Text) + 1.0);
					double num = Conversions.ToDouble(this.dgwProductos.Rows[rowIndex].Cells["Precio sin mpuestos C/Descuento"].Value);
					double num2 = Conversions.ToDouble(this.dgwProductos.Rows[rowIndex].Cells["Precio con impuestos C/Descuento"].Value);
					double num3 = Conversions.ToDouble(this.dgwProductos.Rows[rowIndex].Cells["Preciosinimpuestos"].Value);
					TextBox textBox;
					(textBox = this.txtSubtotal).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + Conversions.ToDouble(num.ToString("N2")));
					(textBox = this.txtTotal).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + Conversions.ToDouble(num2.ToString("N2")));
					(textBox = this.txtEfectivo).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + Conversions.ToDouble(num2.ToString("N2")));
					bool flag3 = Operators.ConditionalCompareObjectEqual(this.dgwProductos.Rows[rowIndex].Cells["Id_grupo_clasificacion"].Value, "2", false);
					if (flag3)
					{
						(label = this.lblTotalAlimentos).Text = Conversions.ToString(Conversions.ToDouble(label.Text) + Conversions.ToDouble(num.ToString("N2")));
						(label = this.lblTotalAlimentosDescuento).Text = Conversions.ToString(Conversions.ToDouble(label.Text) + Conversions.ToDouble(num3.ToString("N2")));
					}
					else
					{
						bool flag4 = Operators.ConditionalCompareObjectEqual(this.dgwProductos.Rows[rowIndex].Cells["Id_grupo_clasificacion"].Value, "1", false);
						if (flag4)
						{
							(label = this.lblTotalBebidas).Text = Conversions.ToString(Conversions.ToDouble(label.Text) + Conversions.ToDouble(num.ToString("N2")));
							(label = this.lblTotalBebidasDesc).Text = Conversions.ToString(Conversions.ToDouble(label.Text) + Conversions.ToDouble(num3.ToString("N2")));
						}
						else
						{
							bool flag5 = Operators.ConditionalCompareObjectEqual(this.dgwProductos.Rows[rowIndex].Cells["id_grupo_clasificacion"].Value, "3", false);
							if (flag5)
							{
								(label = this.lblTotalOtros).Text = Conversions.ToString(Conversions.ToDouble(label.Text) + Conversions.ToDouble(num.ToString("N2")));
								(label = this.lblTotalOtrosSinDescuento).Text = Conversions.ToString(Conversions.ToDouble(label.Text) + Conversions.ToDouble(num3.ToString("N2")));
							}
						}
					}
				}
				else
				{
					this.dgwProductos.Rows[rowIndex].Cells["Agregar"].Value = false;
					this.dgwProductos.Rows[rowIndex].DefaultCellStyle.BackColor = Color.White;
					Label label;
					(label = this.lblContadorJC).Text = Conversions.ToString(Conversions.ToDouble(label.Text) - 1.0);
					TextBox textBox;
					(textBox = this.txtSubtotal).Text = Conversions.ToString(Operators.SubtractObject(textBox.Text, this.dgwProductos.Rows[rowIndex].Cells["Precio sin mpuestos C/Descuento"].Value));
					(textBox = this.txtTotal).Text = Conversions.ToString(Operators.SubtractObject(textBox.Text, this.dgwProductos.Rows[rowIndex].Cells["Precio con impuestos C/Descuento"].Value));
					(textBox = this.txtEfectivo).Text = Conversions.ToString(Operators.SubtractObject(textBox.Text, this.dgwProductos.Rows[rowIndex].Cells["Precio con impuestos C/Descuento"].Value));
					double num4 = Conversions.ToDouble(this.dgwProductos.Rows[rowIndex].Cells["Precio sin mpuestos C/Descuento"].Value);
					double num5 = Conversions.ToDouble(this.dgwProductos.Rows[rowIndex].Cells["Preciosinimpuestos"].Value);
					bool flag6 = Operators.ConditionalCompareObjectEqual(this.dgwProductos.Rows[rowIndex].Cells["Id_grupo_clasificacion"].Value, "1", false);
					if (flag6)
					{
						(label = this.lblTotalBebidas).Text = Conversions.ToString(Conversions.ToDouble(label.Text) - Conversions.ToDouble(num4.ToString("N2")));
						(label = this.lblTotalBebidasDesc).Text = Conversions.ToString(Conversions.ToDouble(label.Text) - Conversions.ToDouble(num5.ToString("N2")));
					}
					else
					{
						bool flag7 = Operators.ConditionalCompareObjectEqual(this.dgwProductos.Rows[rowIndex].Cells["Id_grupo_clasificacion"].Value, "2", false);
						if (flag7)
						{
							(label = this.lblTotalAlimentos).Text = Conversions.ToString(Conversions.ToDouble(label.Text) - Conversions.ToDouble(num4.ToString("N2")));
							(label = this.lblTotalAlimentosDescuento).Text = Conversions.ToString(Conversions.ToDouble(label.Text) - Conversions.ToDouble(num5.ToString("N2")));
						}
						else
						{
							bool flag8 = Operators.ConditionalCompareObjectEqual(this.dgwProductos.Rows[rowIndex].Cells["id_grupo_clasificacion"].Value, "3", false);
							if (flag8)
							{
								(label = this.lblTotalOtros).Text = Conversions.ToString(Conversions.ToDouble(label.Text) - Conversions.ToDouble(num4.ToString("N2")));
								(label = this.lblTotalOtrosSinDescuento).Text = Conversions.ToString(Conversions.ToDouble(label.Text) - Conversions.ToDouble(num5.ToString("N2")));
							}
						}
					}
				}
			}
			double num6 = Conversions.ToDouble(this.txtEfectivo.Text);
			double num7 = Conversions.ToDouble(this.txtTotal.Text);
			double num8 = Conversions.ToDouble(this.txtSubtotal.Text);
			this.txtEfectivo.Text = "$ " + num6.ToString("N2");
			this.txtTotal.Text = "$ " + num7.ToString("N2");
			this.txtSubtotal.Text = "$ " + num8.ToString("N2");
		}

		// Token: 0x06000E38 RID: 3640 RVA: 0x000020A9 File Offset: 0x000004A9
		private void dgwProductos_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
		{
		}

		// Token: 0x06000E39 RID: 3641 RVA: 0x000020A9 File Offset: 0x000004A9
		private void PictureBox2_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06000E3A RID: 3642 RVA: 0x0012388C File Offset: 0x00121C8C
		public void MostarReporteConCambios()
		{
			SqlQuery sqlQuery = new SqlQuery();
			string text = this.txtSerie.Text;
			string text2 = this.txtBuscarFolio.Text;
			string text3 = string.Concat(new string[] { "Select a.foliodet, a.movimiento , a.cantidad ,a.idproducto, e.descripcion , CONVERT(numeric(10,0),a.descuento) as descuento , convert(numeric(10,2), a.preciosinimpuestos * a.descuento / -100) + (a.preciosinimpuestos) as 'preciosinimpuestos', convert(numeric(10,2), a.precio * a.descuento / -100) + (a.precio) as 'precio' , \r\n                    c.fecha , c.nopersonas , c.descuentoimporte , c.subtotal , c.total , c.propina , c.tarjeta , c.efectivo , c.vales , c.otros ,a.impuesto1 , c.facturado , a.precio as 'Precio Catalogo',\r\n\t\t\t\t\tg.idgrupo , z.idgruposiclasificacion , c.totalalimentos , c.totalbebidas , c.totalotros , c.totalalimentossindescuentos , c.totalbebidassindescuentos , c.totalotrossindescuentos , a.preciosinimpuestos as 'PrecioSinImpuestos' , a.idestacion  , a.idmeseroproducto , convert(datetime,a.hora) as hora\r\n                    from cheqdet A\r\n                    LEFT JOIN productos E on e.idproducto = a.idproducto\r\n                    LEFT JOIN CHEQUES C on c.folio= a.foliodet\r\n\t\t\t\t\tLEFT JOIN grupos G on g.idgrupo = e.idgrupo\r\n\t\t\t\t\tLEFT JOIN gruposiclasificacion Z on z.clasificacionventa = g.clasificacion\r\n                    where a.foliodet in ( select folio from cheques where numcheque='", text2, "' and seriefolio = '", text, "' ) order by a.movimiento" });
			try
			{
				SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery.execReader(text3);
				this.iniciaGridFolio();
				bool flag = !sqlDataReader.HasRows;
				if (flag)
				{
					Interaction.MsgBox("No existe el ticket en la base de datos , verifica el folio que estas ingresando! ", MsgBoxStyle.Information, this.Text);
					this.txtPersonas.Text = "0";
					this.TxtFacturado.Text = "N/A";
					this.txtFechadelTicket.Text = "N/A";
					this.txtEfectivo.Text = "$ 0.00";
					this.txtTarjeta.Text = "$ 0.00";
					this.txtvales.Text = "$ 0.00";
					this.txtotros.Text = "$ 0.00";
					this.txtDescuento.Text = "$ 0.00";
					this.txtPropina.Text = "$ 0.00";
					this.txtSubtotal.Text = "$ 0.00";
					this.txtTotal.Text = "$ 0.00";
					this.txtSerie.Text = "N/A";
				}
				bool hasRows = sqlDataReader.HasRows;
				if (hasRows)
				{
				}
				while (sqlDataReader.Read())
				{
					string text4 = Conversions.ToString(sqlDataReader[0]);
					this.movimiento = Conversions.ToString(sqlDataReader[1]);
					string text5 = Conversions.ToString(sqlDataReader[2]);
					string text6 = Conversions.ToString(sqlDataReader[3]);
					string text7 = Conversions.ToString(sqlDataReader[4]);
					bool flag2 = Operators.ConditionalCompareObjectEqual(sqlDataReader[5], "0", false);
					string text8;
					if (flag2)
					{
						text8 = "0";
					}
					else
					{
						text8 = Conversions.ToString(sqlDataReader[5]);
					}
					double num = Conversions.ToDouble(sqlDataReader[6]);
					double num2 = Conversions.ToDouble(sqlDataReader[7]);
					string text9 = Conversions.ToString(sqlDataReader[8]);
					string text10 = Conversions.ToString(sqlDataReader[9]);
					double num3 = Conversions.ToDouble(sqlDataReader[10]);
					double num4 = Conversions.ToDouble(sqlDataReader[11]);
					double num5 = Conversions.ToDouble(sqlDataReader[12]);
					double num6 = Conversions.ToDouble(sqlDataReader[13]);
					double num7 = Conversions.ToDouble(sqlDataReader[14]);
					double num8 = Conversions.ToDouble(sqlDataReader[15]);
					double num9 = Conversions.ToDouble(sqlDataReader[16]);
					double num10 = Conversions.ToDouble(sqlDataReader[17]);
					string text11 = Conversions.ToString(sqlDataReader[18]);
					bool flag3 = Operators.ConditionalCompareObjectEqual(sqlDataReader[19], 0, false);
					string text12;
					if (flag3)
					{
						text12 = "NO FACTURADO";
					}
					else
					{
						text12 = "FACTURADO";
					}
					double num11 = Conversions.ToDouble(sqlDataReader[20]);
					string text13 = Conversions.ToString(sqlDataReader[21]);
					string text14 = Conversions.ToString(sqlDataReader[22]);
					double num12 = Conversions.ToDouble(sqlDataReader[23]);
					double num13 = Conversions.ToDouble(sqlDataReader[24]);
					double num14 = Conversions.ToDouble(sqlDataReader[25]);
					double num15 = Conversions.ToDouble(sqlDataReader[26]);
					double num16 = Conversions.ToDouble(sqlDataReader[27]);
					double num17 = Conversions.ToDouble(sqlDataReader[28]);
					double num18 = Conversions.ToDouble(sqlDataReader[29]);
					string text15 = Conversions.ToString(sqlDataReader[30]);
					string text16 = Conversions.ToString(sqlDataReader[31]);
					string text17 = Conversions.ToString(sqlDataReader[32]);
					this.lblIdEstacion.Text = text15;
					this.lblMesero.Text = text16;
					this.lblFechadelProducto.Text = text17;
					this.lblFechadelProducto.Text = Conversions.ToDate(this.lblFechadelProducto.Text).ToString(Tools.strFormatoFechaLargo);
					this.lblidFoliodet.Text = text4;
					this.lblTotalAlimentos.Text = num12.ToString("N2");
					this.lblTotalBebidas.Text = num13.ToString("N2");
					this.lblTotalOtros.Text = num14.ToString("N2");
					this.lblTotalAlimentosDescuento.Text = num15.ToString("N2");
					this.lblTotalBebidasDesc.Text = num16.ToString("N2");
					this.lblTotalOtrosSinDescuento.Text = num17.ToString("N2");
					this.dgvNotas.Rows.Add(new object[]
					{
						text4,
						this.movimiento,
						text5,
						text6,
						text7,
						text8 + "% ",
						"$ " + num.ToString("N2"),
						"$ " + num2.ToString("N2"),
						text9,
						text10,
						"$ " + num3.ToString("N2"),
						"$ " + num4.ToString("N2"),
						"$ " + num5.ToString("N2"),
						"$ " + num6.ToString("N2"),
						"$ " + num7.ToString("N2"),
						"$ " + num8.ToString("N2"),
						"$ " + num9.ToString("N2"),
						"$ " + num10.ToString("N2"),
						text11,
						text12,
						"$ " + num11.ToString("N2"),
						text13,
						text14,
						"$ " + num12.ToString("N2"),
						"$ " + num13.ToString("N2"),
						"$ " + num14.ToString("N2"),
						"$ " + num15.ToString("N2"),
						"$ " + num16.ToString("N2"),
						"$ " + num17.ToString("N2"),
						"$ " + num18.ToString("N2")
					});
					this.txtFechadelTicket.Text = text9;
					this.txtPersonas.Text = text10;
					this.txtDescuento.Text = "$ " + num3.ToString("N2");
					this.txtPropina.Text = "$ " + num6.ToString("N2");
					this.txtSubtotal.Text = "$ " + num4.ToString("N2");
					this.txtTotal.Text = "$ " + num5.ToString("N2");
					this.TxtFacturado.Text = text12;
					this.txtEfectivo.Text = "$ " + num8.ToString("N2");
					this.txtTarjeta.Text = "$ " + num7.ToString("N2");
					this.txtvales.Text = "$ " + num9.ToString("N2");
					this.txtotros.Text = "$ " + num10.ToString("N2");
				}
				sqlDataReader.Close();
			}
			catch (Exception ex)
			{
			}
			this.lblContarFilas.Text = Conversions.ToString(this.dgvNotas.RowCount);
		}

		// Token: 0x06000E3B RID: 3643 RVA: 0x001240F0 File Offset: 0x001224F0
		public void MostarReporte1()
		{
			SqlQuery sqlQuery = new SqlQuery();
			string text = this.txtSerie.Text;
			string text2 = this.txtBuscarFolio.Text;
			string text3 = string.Concat(new string[] { "Select a.foliodet, a.movimiento , a.cantidad ,a.idproducto, e.descripcion , CONVERT(numeric(10,0),a.descuento) as descuento , convert(numeric(10,2), a.preciosinimpuestos * a.descuento / -100) + (a.preciosinimpuestos) as 'preciosinimpuestos', convert(numeric(10,2), a.precio * a.descuento / -100) + (a.precio) as 'precio' , \r\n                    c.fecha , c.nopersonas , c.descuentoimporte , c.subtotal , c.total , c.propina , c.tarjeta , c.efectivo , c.vales , c.otros ,a.impuesto1 , c.facturado , a.precio as 'Precio Catalogo',\r\n\t\t\t\t\tg.idgrupo , z.idgruposiclasificacion , c.totalalimentos , c.totalbebidas , c.totalotros , c.totalalimentossindescuentos , c.totalbebidassindescuentos , c.totalotrossindescuentos , a.preciosinimpuestos as 'PrecioSinImpuestos' , a.idestacion  , a.idmeseroproducto  , convert(datetime,a.hora) as hora\r\n                    from cheqdet A\r\n                    LEFT JOIN productos E on e.idproducto = a.idproducto\r\n                    LEFT JOIN CHEQUES C on c.folio= a.foliodet\r\n\t\t\t\t\tLEFT JOIN grupos G on g.idgrupo = e.idgrupo\r\n\t\t\t\t\tLEFT JOIN gruposiclasificacion Z on z.clasificacionventa = g.clasificacion\r\n                    where a.foliodet in ( select folio from cheques where numcheque='", text2, "' and seriefolio = '", text, "' ) order by a.movimiento" });
			try
			{
				SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery.execReader(text3);
				this.iniciaGridFolio();
				bool flag = !sqlDataReader.HasRows;
				if (flag)
				{
					Interaction.MsgBox("No existe el ticket en la base de datos , verifica el folio que estas ingresando! ", MsgBoxStyle.Information, this.Text);
					this.txtPersonas.Text = "0";
					this.TxtFacturado.Text = "N/A";
					this.txtFechadelTicket.Text = "N/A";
					this.txtEfectivo.Text = "$ 0.00";
					this.txtTarjeta.Text = "$ 0.00";
					this.txtvales.Text = "$ 0.00";
					this.txtotros.Text = "$ 0.00";
					this.txtDescuento.Text = "$ 0.00";
					this.txtPropina.Text = "$ 0.00";
					this.txtSubtotal.Text = "$ 0.00";
					this.txtTotal.Text = "$ 0.00";
					this.txtSerie.Text = "N/A";
				}
				bool hasRows = sqlDataReader.HasRows;
				if (hasRows)
				{
				}
				while (sqlDataReader.Read())
				{
					string text4 = Conversions.ToString(sqlDataReader[0]);
					this.movimiento = Conversions.ToString(sqlDataReader[1]);
					string text5 = Conversions.ToString(sqlDataReader[2]);
					string text6 = Conversions.ToString(sqlDataReader[3]);
					string text7 = Conversions.ToString(sqlDataReader[4]);
					bool flag2 = Operators.ConditionalCompareObjectEqual(sqlDataReader[5], "0", false);
					string text8;
					if (flag2)
					{
						text8 = "0";
					}
					else
					{
						text8 = Conversions.ToString(sqlDataReader[5]);
					}
					double num = Conversions.ToDouble(sqlDataReader[6]);
					double num2 = Conversions.ToDouble(sqlDataReader[7]);
					string text9 = Conversions.ToString(sqlDataReader[8]);
					string text10 = Conversions.ToString(sqlDataReader[9]);
					double num3 = Conversions.ToDouble(sqlDataReader[10]);
					double num4 = Conversions.ToDouble(sqlDataReader[11]);
					double num5 = Conversions.ToDouble(sqlDataReader[12]);
					double num6 = Conversions.ToDouble(sqlDataReader[13]);
					double num7 = Conversions.ToDouble(sqlDataReader[14]);
					double num8 = Conversions.ToDouble(sqlDataReader[15]);
					double num9 = Conversions.ToDouble(sqlDataReader[16]);
					double num10 = Conversions.ToDouble(sqlDataReader[17]);
					string text11 = Conversions.ToString(sqlDataReader[18]);
					bool flag3 = Operators.ConditionalCompareObjectEqual(sqlDataReader[19], 0, false);
					string text12;
					if (flag3)
					{
						text12 = "NO FACTURADO";
					}
					else
					{
						text12 = "FACTURADO";
					}
					double num11 = Conversions.ToDouble(sqlDataReader[20]);
					string text13 = Conversions.ToString(sqlDataReader[21]);
					string text14 = Conversions.ToString(sqlDataReader[22]);
					double num12 = Conversions.ToDouble(sqlDataReader[23]);
					double num13 = Conversions.ToDouble(sqlDataReader[24]);
					double num14 = Conversions.ToDouble(sqlDataReader[25]);
					double num15 = Conversions.ToDouble(sqlDataReader[26]);
					double num16 = Conversions.ToDouble(sqlDataReader[27]);
					double num17 = Conversions.ToDouble(sqlDataReader[28]);
					double num18 = Conversions.ToDouble(sqlDataReader[29]);
					string text15 = Conversions.ToString(sqlDataReader[30]);
					string text16 = Conversions.ToString(sqlDataReader[31]);
					string text17 = Conversions.ToString(sqlDataReader[32]);
					this.lblIdEstacion.Text = text15;
					this.lblMesero.Text = text16;
					this.lblFechadelProducto.Text = text17;
					this.lblFechadelProducto.Text = Conversions.ToDate(this.lblFechadelProducto.Text).ToString(Tools.strFormatoFechaLargo);
					this.lblidFoliodet.Text = text4;
					this.lblTotalAlimentos.Text = num12.ToString("N2");
					this.lblTotalBebidas.Text = num13.ToString("N2");
					this.lblTotalOtros.Text = num14.ToString("N2");
					this.lblTotalAlimentosDescuento.Text = num15.ToString("N2");
					this.lblTotalBebidasDesc.Text = num16.ToString("N2");
					this.lblTotalOtrosSinDescuento.Text = num17.ToString("N2");
					this.dgvNotas.Rows.Add(new object[]
					{
						text4,
						this.movimiento,
						text5,
						text6,
						text7,
						text8 + "% ",
						"$ " + num.ToString("N2"),
						"$ " + num2.ToString("N2"),
						text9,
						text10,
						"$ " + num3.ToString("N2"),
						"$ " + num4.ToString("N2"),
						"$ " + num5.ToString("N2"),
						"$ " + num6.ToString("N2"),
						"$ " + num7.ToString("N2"),
						"$ " + num8.ToString("N2"),
						"$ " + num9.ToString("N2"),
						"$ " + num10.ToString("N2"),
						text11,
						text12,
						"$ " + num11.ToString("N2"),
						text13,
						text14,
						"$ " + num12.ToString("N2"),
						"$ " + num13.ToString("N2"),
						"$ " + num14.ToString("N2"),
						"$ " + num15.ToString("N2"),
						"$ " + num16.ToString("N2"),
						"$ " + num17.ToString("N2"),
						"$ " + num18.ToString("N2")
					});
					this.txtFechadelTicket.Text = text9;
					this.txtPersonas.Text = text10;
					this.txtDescuento.Text = "$ " + num3.ToString("N2");
					this.txtPropina.Text = "$ " + num6.ToString("N2");
					this.txtSubtotal.Text = "$ " + num4.ToString("N2");
					this.txtTotal.Text = "$ " + num5.ToString("N2");
					this.TxtFacturado.Text = text12;
					this.txtEfectivo.Text = "$ " + num8.ToString("N2");
					this.txtTarjeta.Text = "$ " + num7.ToString("N2");
					this.txtvales.Text = "$ " + num9.ToString("N2");
					this.txtotros.Text = "$ " + num10.ToString("N2");
				}
				sqlDataReader.Close();
			}
			catch (Exception ex)
			{
			}
			this.lblContarFilas.Text = Conversions.ToString(this.dgvNotas.RowCount);
		}

		// Token: 0x06000E3C RID: 3644 RVA: 0x00124954 File Offset: 0x00122D54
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
				this.cmbAnio.Enabled = true;
			}
			sqlDataReader.Close();
		}

		// Token: 0x06000E3D RID: 3645 RVA: 0x00124C40 File Offset: 0x00123040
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
						this.dateHoraFin.Enabled = false;
						this.dateHoraIni.Enabled = false;
						this.dateFechaIni.Enabled = false;
						this.dateFechaFin.Enabled = false;
						this.PictureBox1.Visible = false;
						this.txtBuscarFolio.Enabled = false;
						this.txtPersonas.Enabled = false;
						this.txtFechadelTicket.Enabled = false;
						this.TxtFacturado.Enabled = false;
						this.ComboBox1.Enabled = false;
						this.txtSerie.Enabled = false;
						this.BtnVerTickets.Enabled = false;
						sqlDataReader.Close();
					}
					else
					{
						sqlDataReader.Close();
						this.dateHoraFin.Enabled = false;
						this.dateHoraIni.Enabled = false;
						this.dateFechaIni.Enabled = true;
						this.dateFechaFin.Enabled = true;
						this.PictureBox1.Visible = true;
						this.txtBuscarFolio.Enabled = true;
						this.txtPersonas.Enabled = true;
						this.txtFechadelTicket.Enabled = false;
						this.TxtFacturado.Enabled = false;
						this.ComboBox1.Enabled = true;
						this.txtSerie.Enabled = true;
						this.BtnVerTickets.Enabled = true;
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

		// Token: 0x06000E3E RID: 3646 RVA: 0x00125004 File Offset: 0x00123404
		private void PictureBox2_Click_1(object sender, EventArgs e)
		{
			int num = 0;
			bool flag = Conversions.ToDouble(this.lblContadorJC.Text) == 0.0;
			if (flag)
			{
				Interaction.MsgBox("Elige al MENOS 1 PRODUCTO para Agregar!", MsgBoxStyle.OkOnly, null);
			}
			else
			{
				object obj = "SE CARGARAN LOS PRODUCTOS SELECCIONADOS, Deseas continuar?";
				object obj2 = 276;
				object obj3 = "ATENCIÓN!!!";
				object obj4 = Interaction.MsgBox(RuntimeHelpers.GetObjectValue(obj), (MsgBoxStyle)Conversions.ToInteger(obj2), RuntimeHelpers.GetObjectValue(obj3));
				bool flag2 = Operators.ConditionalCompareObjectEqual(obj4, MsgBoxResult.Yes, false);
				if (flag2)
				{
					this.btnCambiarFormadePago.Visible = false;
					SqlQuery sqlQuery = new SqlQuery();
					try
					{
						foreach (object obj5 in ((IEnumerable)this.dgwProductos.Rows))
						{
							DataGridViewRow dataGridViewRow = (DataGridViewRow)obj5;
							bool flag3 = Operators.ConditionalCompareObjectEqual(dataGridViewRow.Cells["Agregar"].Value, true, false);
							if (flag3)
							{
								string text = this.lblidFoliodet.Text;
								string text2 = Conversions.ToString(dataGridViewRow.Cells["Cant."].Value);
								string text3 = Conversions.ToString(dataGridViewRow.Cells["id_Producto"].Value);
								string text4 = Conversions.ToString(dataGridViewRow.Cells["Descuento %"].Value);
								double num2 = Conversions.ToDouble(dataGridViewRow.Cells["Precio C/Descuento C/IVA"].Value);
								double num3 = Conversions.ToDouble(dataGridViewRow.Cells["Precio C/Descuento S/IVA"].Value);
								string text5 = this.lblIdEstacion.Text;
								string text6 = this.lblMesero.Text;
								double num4 = Conversions.ToDouble(dataGridViewRow.Cells["Precio Venta C/IVA"].Value);
								string text7 = this.lblidturno_jc.Text;
								string text8 = "select Top 1 Movimiento from cheqdet where foliodet='" + text + "' order by movimiento desc";
								SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery.execReader(text8);
								bool flag4 = sqlDataReader.Read();
								if (flag4)
								{
									num = Conversions.ToInteger(Operators.AddObject(sqlDataReader[0], 1));
								}
								text8 = string.Concat(new string[]
								{
									"insert into cheqdet (\r\nFoliodet,\r\nmovimiento,\r\ncomanda,\r\ncantidad,\r\nidproducto,\r\ndescuento,\r\nprecio,\r\nimpuesto1,\r\nimpuesto2,\r\nimpuesto3,\r\npreciosinimpuestos,\r\ntiempo,\r\nhora,\r\nmodificador,\r\nmitad,\r\ncomentario,\r\nidestacion,\r\nusuariodescuento,\r\ncomentariodescuento,\r\nidtipodescuento,\r\nhoraproduccion,\r\nidproductocompuesto,\r\nproductocompuestoprincipal,\r\npreciocatalogo,\r\nmarcar,\r\nidmeseroproducto,\r\nprioridadproduccion,\r\nestatuspatin,\r\nidcortesia,\r\nnumerotarjeta,\r\nestadomonitor,\r\nllavemovto,\r\nhorameserofinalizado,\r\nmeserofinalizado,\r\nsistema_envio,\r\nidturno_cierre,\r\nprocesado,\r\npromovolumen,\r\niddispositivo,\r\nproductsyncidsr,\r\nsubtotalsrx,\r\ntotalsrx,\r\nidlistaprecio,\r\ntipocambio,\r\nidmovtobillar,\r\nimpuestoimporte3,\r\nestrateca_DiscountCode,\r\nestrateca_DiscountID,\r\nestrateca_DiscountAmount)\r\n\r\n\r\nValues(\r\n'",
									text.ToString(),
									"',\r\n",
									num.ToString(),
									",\r\n'',\r\n'",
									text2.ToString(),
									"',\r\n'",
									text3.ToString(),
									"',\r\n'",
									text4.ToString(),
									"',\r\n'",
									num2.ToString(),
									"',\r\n'16.0',\r\n'0.00',\r\n'0.00',\r\n'",
									num3.ToString(),
									"',\r\n'',\r\n'",
									this.lblFechadelProducto.Text,
									"',\r\n'0',\r\n'0',\r\n'',\r\n'",
									text5.ToString(),
									"',\r\n'',\r\n'',\r\n'',\r\nNULL,\r\n'',\r\n'0',\r\n'",
									num4.ToString(),
									"',\r\n        '0',\r\n'",
									text6.ToString(),
									"',\r\n        NULL,\r\n'0',\r\n        '',\r\n        '',\r\n        '0',\r\n        NULL,\r\nNULL,\r\nNULL,\r\n'1',\r\n'",
									text7.ToString(),
									"',\r\n        '1',\r\n        '0',\r\n        '-1',\r\n        '-1',\r\n        '-1.00000',\r\n        '-1.00000',\r\n        NULL,\r\nNULL,\r\n'0',\r\n        '0.00',\r\n        '',\r\n        '',\r\n        '0.00')"
								});
								sqlQuery.execQuery(text8);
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
					SqlQuery sqlQuery2 = new SqlQuery();
					string text9 = this.txtSerie.Text;
					try
					{
						foreach (object obj6 in ((IEnumerable)this.dgwProductos.Rows))
						{
							DataGridViewRow dataGridViewRow2 = (DataGridViewRow)obj6;
							bool flag5 = Operators.ConditionalCompareObjectEqual(dataGridViewRow2.Cells["Agregar"].Value, true, false);
							if (flag5)
							{
								string text = this.lblidFoliodet.Text;
								double num5 = Conversions.ToDouble(this.txtSubtotal.Text);
								double num6 = Conversions.ToDouble(this.txtTotal.Text);
								double num7 = Conversions.ToDouble(this.txtTarjeta.Text);
								double num8 = Conversions.ToDouble(this.txtEfectivo.Text);
								double num9 = Conversions.ToDouble(this.txtvales.Text);
								double num10 = Conversions.ToDouble(this.txtotros.Text);
								double num11 = Conversions.ToDouble(this.lblTotalAlimentos.Text);
								double num12 = Conversions.ToDouble(this.lblTotalBebidas.Text);
								double num13 = Conversions.ToDouble(this.lblTotalOtros.Text);
								double num14 = Conversions.ToDouble(this.txtTotal.Text) - Conversions.ToDouble(this.txtSubtotal.Text);
								string text10 = this.lblTotalAlimentosDescuento.Text;
								double num15 = Conversions.ToDouble(this.lblTotalBebidasDesc.Text);
								double num16 = Conversions.ToDouble(this.lblTotalOtrosSinDescuento.Text);
								string text11 = this.lblidturno_jc.Text;
								double num17 = Conversions.ToDouble(this.lblEfectivoTurno1.Text);
								SqlQuery sqlQuery3 = new SqlQuery();
								string text12 = "Select idformadepago from formasdepago where descripcion = 'Efectivo'";
								SqlDataReader sqlDataReader2 = (SqlDataReader)sqlQuery2.execReader(text12);
								bool hasRows = sqlDataReader2.HasRows;
								if (hasRows)
								{
									while (sqlDataReader2.Read())
									{
										string text13 = Conversions.ToString(sqlDataReader2[0]);
										try
										{
											string text8 = string.Concat(new string[]
											{
												"delete from chequespagos where idformadepago ='",
												text13.ToString(),
												"' and folio in  ( ",
												text,
												")"
											});
											sqlQuery2.execQuery(text8);
										}
										catch (Exception ex)
										{
										}
									}
								}
								sqlDataReader2.Close();
								try
								{
									string text8 = string.Concat(new string[]
									{
										"Update Turnos set Efectivo = Efectivo - ",
										num17.ToString(),
										"  where idturno = '",
										text11.ToString(),
										"' "
									});
									sqlQuery2.execQuery(text8);
								}
								catch (Exception ex2)
								{
								}
								try
								{
									string text8 = string.Concat(new string[]
									{
										"Update cheques Set total = '",
										num6.ToString(),
										"' , subtotal='",
										num5.ToString(),
										"' ,  Tarjeta='",
										num7.ToString(),
										"' ,  Efectivo='",
										num8.ToString(),
										"',  Vales='",
										num9.ToString(),
										"' ,  Otros='",
										num10.ToString(),
										"'   where folio in  ( ",
										text,
										") and seriefolio = '",
										text9,
										"' "
									});
									sqlQuery2.execQuery(text8);
								}
								catch (Exception ex3)
								{
								}
								try
								{
									string text8 = string.Concat(new string[]
									{
										"Update cheques set totalconpropina = '",
										num6.ToString(),
										"' , TotalConCargo='",
										num6.ToString(),
										"' ,  TotalConPropinaCargo='",
										num6.ToString(),
										"' ,  TotalSinDescuento='",
										num5.ToString(),
										"',  SubtotalConDescuento='",
										num5.ToString(),
										"' ,  totalalimentos='",
										num11.ToString(),
										"' ,  totalbebidas='",
										num12.ToString(),
										"' ,  totalotros='",
										num13.ToString(),
										"' ,  totalimpuesto1='",
										num14.ToString(),
										"' ,  totalimpuestod1='",
										num14.ToString(),
										"'    where folio in  ( ",
										text,
										") and seriefolio = '",
										text9,
										"' "
									});
									sqlQuery2.execQuery(text8);
								}
								catch (Exception ex4)
								{
								}
								SqlQuery sqlQuery4 = new SqlQuery();
								SqlDataReader sqlDataReader3 = (SqlDataReader)sqlQuery4.execReader(text12);
								bool hasRows2 = sqlDataReader3.HasRows;
								if (hasRows2)
								{
									while (sqlDataReader3.Read())
									{
										string text14 = Conversions.ToString(sqlDataReader3[0]);
										try
										{
											string text8 = string.Concat(new string[]
											{
												" insert into chequespagos (folio,idformadepago,importe,propina,tipodecambio,referencia,idturno_cierre,procesado,sistema_envio)\r\n                values ('",
												text.ToString(),
												"','",
												text14.ToString(),
												"','",
												num8.ToString(),
												"','0','1','','",
												text11.ToString(),
												"','1','1')"
											});
											sqlQuery2.execQuery(text8);
										}
										catch (Exception ex5)
										{
										}
									}
								}
								sqlDataReader3.Close();
								try
								{
									string text8 = string.Concat(new string[]
									{
										"Update cheques set totalalimentossindescuentos = '",
										text10.ToString(),
										"' , totalbebidassindescuentos = '",
										num15.ToString(),
										"' , totalotrossindescuentos = '",
										num16.ToString(),
										"' where folio in  ( ",
										text,
										") and seriefolio = '",
										text9,
										"' "
									});
									sqlQuery2.execQuery(text8);
								}
								catch (Exception ex6)
								{
								}
								try
								{
									string text8 = string.Concat(new string[]
									{
										"Update Turnos set Efectivo = Efectivo + ",
										num8.ToString(),
										"  where idturno = '",
										text11.ToString(),
										"' "
									});
									sqlQuery2.execQuery(text8);
								}
								catch (Exception ex7)
								{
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
					try
					{
						foreach (object obj7 in ((IEnumerable)this.dgwProductos.Rows))
						{
							DataGridViewRow dataGridViewRow3 = (DataGridViewRow)obj7;
							bool flag6 = Operators.ConditionalCompareObjectEqual(dataGridViewRow3.Cells["Agregar"].Value, true, false);
							if (flag6)
							{
							}
							SqlQuery sqlQuery5 = new SqlQuery();
							string text15 = this.txtPersonas.Text;
							string text16 = this.lblidFoliodet.Text;
							string text17 = this.lblContarFilas.Text;
							try
							{
								string text18 = string.Concat(new string[]
								{
									"Update cheques Set nopersonas = '",
									text15.ToString(),
									"' , descuentoimporte='",
									this.txtDescuento.Text,
									"'  where folio in  ( ",
									text16.ToString(),
									") and seriefolio = '",
									text9,
									"' "
								});
								sqlQuery5.execQuery(text18);
							}
							catch (Exception ex8)
							{
							}
							try
							{
								string text18 = string.Concat(new string[]
								{
									"Update cheques set cambio=0  where folio in  ( ",
									text16.ToString(),
									") and seriefolio = '",
									text9,
									"' "
								});
								sqlQuery5.execQuery(text18);
							}
							catch (Exception ex9)
							{
							}
							try
							{
								string text18 = string.Concat(new string[]
								{
									"Update cheques set totalarticulos = '",
									text17.ToString(),
									"' where folio in  ( ",
									text16.ToString(),
									") and seriefolio = '",
									text9,
									"' "
								});
								sqlQuery5.execQuery(text18);
							}
							catch (Exception ex10)
							{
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
					this.MostarReporte();
					this.PanelBuscarProducto.Visible = false;
					this.btnEliminarProducto.Visible = false;
					this.BtnAgregarProducto.Visible = true;
				}
				bool flag7 = Operators.ConditionalCompareObjectEqual(obj4, MsgBoxResult.No, false);
				if (flag7)
				{
					this.PanelBuscarProducto.Visible = true;
				}
			}
			this.DgvTicketsPeriodo.Rows.Clear();
			this.iniciaGridVerTickets();
			this.MostrarTickets();
		}

		// Token: 0x06000E3F RID: 3647 RVA: 0x000020A9 File Offset: 0x000004A9
		private void btnCambiarFormadePago_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06000E40 RID: 3648 RVA: 0x000094E0 File Offset: 0x000078E0
		private void PictureBox3_Click(object sender, EventArgs e)
		{
			this.PanelFormasdePago.Visible = false;
		}

		// Token: 0x06000E41 RID: 3649 RVA: 0x00125D14 File Offset: 0x00124114
		private void PictureBox5_Click(object sender, EventArgs e)
		{
			SqlQuery sqlQuery = new SqlQuery();
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			string text = this.lbltotalvalidacion.Text;
			string text2 = this.lbltotalpropinasvalidacion.Text;
			string text3 = this.txtSerie.Text;
			bool flag = Math.Abs(Conversion.Val(this.labeltotalformasdepago.Text) - (Conversion.Val(text) + Conversion.Val(text2))) > 0.009;
			if (flag)
			{
				Interaction.MsgBox("El total de formas de pago no puede ser distinto al total del ticket", MsgBoxStyle.OkOnly, null);
			}
			else
			{
				bool flag2 = false;
				if (flag2)
				{
					Interaction.MsgBox("El total de formas de pago no puede ser distinto al total del ticket", MsgBoxStyle.OkOnly, null);
				}
				else
				{
					string text4;
					try
					{
						text4 = ("delete from chequespagos where folio=" + this.lblFolioIdentity.Text) ?? "";
						sqlQuery.execQuery(text4);
						text4 = string.Concat(new string[]
						{
							"update cheques set efectivo= '0.00' , tarjeta='0.00' , vales='0.00' , otros ='0.00' where folio=",
							this.lblFolioIdentity.Text,
							" and seriefolio = '",
							text3,
							"' "
						});
						sqlQuery.execQuery(text4);
					}
					catch (Exception ex)
					{
					}
					bool flag3 = Conversions.ToDouble(this.txtPagoPropina.Text) == 0.0;
					if (flag3)
					{
						text4 = string.Concat(new string[]
						{
							"Update movtoscaja Set importe = importe - (Select propina from cheques where numcheque ='",
							this.txtBuscarFolio.Text,
							"') where folio=  '",
							this.lblFolioPagoPropina.Text,
							"'"
						});
						sqlQuery.execQuery(text4);
						text4 = string.Concat(new string[]
						{
							"update cheques set propina=0 , propinafoliomovtocaja =0 where numcheque='",
							this.txtBuscarFolio.Text,
							"' and seriefolio = '",
							text3,
							"' "
						});
						sqlQuery.execQuery(text4);
					}
					bool flag4 = Operators.CompareString(this.txtPagoPropina.Text, this.txtPropina.Text, false) != 0;
					if (flag4)
					{
						text4 = string.Concat(new string[]
						{
							"select idturno from cheques where numcheque='",
							this.txtBuscarFolio.Text,
							"' and seriefolio = '",
							text3,
							"' "
						});
						SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
						bool hasRows = sqlDataReader.HasRows;
						if (hasRows)
						{
							while (sqlDataReader.Read())
							{
								string text5 = Conversions.ToString(sqlDataReader[0]);
								this.lblditurnoformadepago.Text = text5;
							}
							sqlDataReader.Close();
						}
						text4 = "select Top (1) propinafoliomovtocaja from cheques where idturno=" + this.lblditurnoformadepago.Text + " and propinafoliomovtocaja > 0";
						sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
						bool hasRows2 = sqlDataReader.HasRows;
						if (hasRows2)
						{
							while (sqlDataReader.Read())
							{
								string text6 = Conversions.ToString(sqlDataReader[0]);
								this.lblfoliopropinasincuenta.Text = text6;
							}
							sqlDataReader.Close();
						}
						bool flag5 = Operators.CompareString(this.lblFolioPagoPropina.Text, "0", false) == 0;
						if (flag5)
						{
							this.lblNuevoFOlioPropina.Text = this.lblfoliopropinasincuenta.Text;
						}
						else
						{
							this.lblNuevoFOlioPropina.Text = this.lblFolioPagoPropina.Text;
						}
						text4 = string.Concat(new string[]
						{
							"Update movtoscaja Set importe = importe - (Select propina from cheques where numcheque ='",
							this.txtBuscarFolio.Text,
							"' and seriefolio = '",
							text3,
							"' ) where folio=  '",
							this.lblNuevoFOlioPropina.Text,
							"'"
						});
						sqlQuery.execQuery(text4);
						text4 = string.Concat(new string[]
						{
							"update cheques set propina=",
							this.txtPagoPropina.Text,
							" , propinafoliomovtocaja='",
							this.lblNuevoFOlioPropina.Text,
							"'  where numcheque='",
							this.txtBuscarFolio.Text,
							"' and seriefolio = '",
							text3,
							"' "
						});
						sqlQuery.execQuery(text4);
						text4 = string.Concat(new string[]
						{
							"Update movtoscaja Set importe = importe + (Select propina from cheques where numcheque ='",
							this.txtBuscarFolio.Text,
							"' and seriefolio = '",
							text3,
							"' ) where folio=  '",
							this.lblNuevoFOlioPropina.Text,
							"'"
						});
						sqlQuery.execQuery(text4);
					}
					SqlQuery sqlQuery2 = new SqlQuery();
					bool flag6 = Conversions.ToDouble(this.txtPagoEfectivo.Text) >= 0.0;
					if (flag6)
					{
						text4 = "SELECT i from H";
						SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text4);
						bool flag7 = sqlDataReader.Read();
						if (flag7)
						{
							string text7 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
							string text8 = "Select idformadepago , tipo from formasdepago where idformadepago = '" + text7.ToString() + "'";
							SqlDataReader sqlDataReader2 = (SqlDataReader)sqlQuery.execReader(text8);
							bool hasRows3 = sqlDataReader2.HasRows;
							if (hasRows3)
							{
								while (sqlDataReader2.Read())
								{
									string text9 = Conversions.ToString(sqlDataReader2[0]);
									string text10 = Conversions.ToString(sqlDataReader2[1]);
									this.lblidefectivo.Text = text9;
									string text11 = Conversions.ToString(Conversion.Val(this.txtPagoEfectivo.Text) + Conversion.Val(this.TxtPropinaEnEfectivo.Text));
									this.lblTotalFormapagoconpropina.Text = text11;
									try
									{
										text4 = string.Concat(new string[]
										{
											"Update cheques set efectivo=",
											text11,
											" where folio='",
											this.lblidFoliodet.Text,
											"' and seriefolio = '",
											text3,
											"' "
										});
										sqlQuery.execQuery(text4);
										text4 = string.Concat(new string[]
										{
											" insert into chequespagos (folio,idformadepago,importe,propina,tipodecambio,referencia,idturno_cierre,procesado,sistema_envio)\r\n                values ('",
											this.lblidFoliodet.Text,
											"','",
											text9.ToString(),
											"','",
											this.txtPagoEfectivo.Text,
											"','",
											this.TxtPropinaEnEfectivo.Text,
											"','1','','",
											this.lblidturno_jc.Text,
											"','1','1')"
										});
										sqlQuery.execQuery(text4);
									}
									catch (Exception ex2)
									{
									}
								}
							}
							sqlDataReader2.Close();
						}
						sqlDataReader.Close();
					}
					bool flag8 = Conversions.ToDouble(this.txtPagoTarjeta.Text) >= 0.0;
					if (flag8)
					{
						text4 = "SELECT j from H";
						SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text4);
						bool flag9 = sqlDataReader.Read();
						if (flag9)
						{
							string text12 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
							string text13 = "Select idformadepago , tipo from formasdepago where idformadepago = '" + text12.ToString() + "'";
							SqlDataReader sqlDataReader3 = (SqlDataReader)sqlQuery.execReader(text13);
							bool hasRows4 = sqlDataReader3.HasRows;
							if (hasRows4)
							{
								while (sqlDataReader3.Read())
								{
									string text14 = Conversions.ToString(sqlDataReader3[0]);
									string text15 = Conversions.ToString(sqlDataReader3[1]);
									string text16 = Conversions.ToString(Conversion.Val(this.txtPagoTarjeta.Text) + Conversion.Val(this.txtPropinaEnTarjeta.Text));
									try
									{
										text4 = string.Concat(new string[]
										{
											"Update cheques set Tarjeta=",
											text16,
											" where folio='",
											this.lblidFoliodet.Text,
											"' and seriefolio = '",
											text3,
											"' "
										});
										sqlQuery.execQuery(text4);
										text4 = string.Concat(new string[]
										{
											" insert into chequespagos (folio,idformadepago,importe,propina,tipodecambio,referencia,idturno_cierre,procesado,sistema_envio)\r\n                values ('",
											this.lblidFoliodet.Text,
											"','",
											text14.ToString(),
											"','",
											this.txtPagoTarjeta.Text,
											"','",
											this.txtPropinaEnTarjeta.Text,
											"','1','','",
											this.lblidturno_jc.Text,
											"','1','1')"
										});
										sqlQuery.execQuery(text4);
									}
									catch (Exception ex3)
									{
									}
								}
							}
							sqlDataReader3.Close();
						}
						sqlDataReader.Close();
					}
					bool flag10 = Conversions.ToDouble(this.txtPagoVales.Text) >= 0.0;
					if (flag10)
					{
						text4 = "SELECT k from H";
						SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text4);
						bool flag11 = sqlDataReader.Read();
						if (flag11)
						{
							string text17 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
							string text18 = "Select idformadepago , tipo from formasdepago where idformadepago = '" + text17.ToString() + "'";
							SqlDataReader sqlDataReader4 = (SqlDataReader)sqlQuery.execReader(text18);
							bool hasRows5 = sqlDataReader4.HasRows;
							if (hasRows5)
							{
								while (sqlDataReader4.Read())
								{
									string text19 = Conversions.ToString(sqlDataReader4[0]);
									string text20 = Conversions.ToString(sqlDataReader4[1]);
									string text21 = Conversions.ToString(Conversion.Val(this.txtPagoVales.Text) + Conversion.Val(this.txtPropinaEnVales.Text));
									try
									{
										text4 = string.Concat(new string[]
										{
											"Update cheques set Vales=",
											text21,
											" where folio='",
											this.lblidFoliodet.Text,
											"' and seriefolio = '",
											text3,
											"' "
										});
										sqlQuery.execQuery(text4);
										text4 = string.Concat(new string[]
										{
											" insert into chequespagos (folio,idformadepago,importe,propina,tipodecambio,referencia,idturno_cierre,procesado,sistema_envio)\r\n                values ('",
											this.lblidFoliodet.Text,
											"','",
											text19.ToString(),
											"','",
											this.txtPagoVales.Text,
											"','",
											this.txtPropinaEnVales.Text,
											"','1','','",
											this.lblidturno_jc.Text,
											"','1','1')"
										});
										sqlQuery.execQuery(text4);
									}
									catch (Exception ex4)
									{
									}
								}
							}
							sqlDataReader4.Close();
						}
						sqlDataReader.Close();
					}
					bool flag12 = Conversions.ToDouble(this.txtPagoOtros.Text) >= 0.0;
					if (flag12)
					{
						text4 = "SELECT l from H";
						SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text4);
						bool flag13 = sqlDataReader.Read();
						if (flag13)
						{
							string text22 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
							string text23 = "Select idformadepago , tipo from formasdepago where idformadepago = '" + text22.ToString() + "'";
							SqlDataReader sqlDataReader5 = (SqlDataReader)sqlQuery.execReader(text23);
							bool hasRows6 = sqlDataReader5.HasRows;
							if (hasRows6)
							{
								while (sqlDataReader5.Read())
								{
									string text24 = Conversions.ToString(sqlDataReader5[0]);
									string text25 = Conversions.ToString(sqlDataReader5[1]);
									string text26 = Conversions.ToString(Conversion.Val(this.txtPagoOtros.Text) + Conversion.Val(this.TxtPropinaEnOtros.Text));
									try
									{
										text4 = string.Concat(new string[]
										{
											"Update cheques set Otros=",
											text26,
											" where folio='",
											this.lblidFoliodet.Text,
											"' and seriefolio = '",
											text3,
											"' "
										});
										sqlQuery.execQuery(text4);
										text4 = string.Concat(new string[]
										{
											" insert into chequespagos (folio,idformadepago,importe,propina,tipodecambio,referencia,idturno_cierre,procesado,sistema_envio)\r\n                values ('",
											this.lblidFoliodet.Text,
											"','",
											text24.ToString(),
											"','",
											this.txtPagoOtros.Text,
											"','",
											this.TxtPropinaEnOtros.Text,
											"','1','','",
											this.lblidturno_jc.Text,
											"','1','1')"
										});
										sqlQuery.execQuery(text4);
									}
									catch (Exception ex5)
									{
									}
								}
							}
							sqlDataReader5.Close();
						}
						sqlDataReader.Close();
					}
					text4 = string.Concat(new string[]
					{
						"Update cheques set propinafoliomovtocaja=0 where propina=0 and folio = '",
						this.lblidFoliodet.Text,
						"' and seriefolio = '",
						text3,
						"'  "
					});
					sqlQuery.execQuery(text4);
					this.MostarReporte();
					this.PanelFormasdePago.Visible = false;
					text4 = "delete from chequespagos where importe=0 and folio='" + this.lblidFoliodet.Text + "'";
					sqlQuery.execQuery(text4);
				}
			}
		}

		// Token: 0x06000E42 RID: 3650 RVA: 0x00126A28 File Offset: 0x00124E28
		public void Sumartextbox()
		{
			string text = this.txtPagoEfectivo.Text;
			string text2 = this.txtPagoTarjeta.Text;
			string text3 = this.txtPagoVales.Text;
			string text4 = this.txtPagoOtros.Text;
			string text5 = this.txtPagoPropina.Text;
			this.lbltotalpropinasvalidacion.Text = text5;
			double num = Conversion.Val(text) + Conversion.Val(text2) + Conversion.Val(text3) + Conversions.ToDouble(Conversion.Val(text4).ToString()) + Conversions.ToDouble(Conversion.Val(text5).ToString());
			this.labeltotalformasdepago.Text = Conversions.ToString(num);
			this.txtFormasPago.Text = "$ " + num.ToString("N2");
		}

		// Token: 0x06000E43 RID: 3651 RVA: 0x00126AF8 File Offset: 0x00124EF8
		private void txtPagoEfectivo_TextChanged(object sender, EventArgs e)
		{
			this.Sumartextbox();
			bool flag = Operators.CompareString(this.txtPagoEfectivo.Text, "", false) == 0;
			if (flag)
			{
				this.txtPagoEfectivo.Text = Conversions.ToString(0);
			}
		}

		// Token: 0x06000E44 RID: 3652 RVA: 0x00126B40 File Offset: 0x00124F40
		private void txtPagoTarjeta_TextChanged(object sender, EventArgs e)
		{
			this.Sumartextbox();
			bool flag = Operators.CompareString(this.txtPagoTarjeta.Text, "", false) == 0;
			if (flag)
			{
				this.txtPagoTarjeta.Text = Conversions.ToString(0);
			}
		}

		// Token: 0x06000E45 RID: 3653 RVA: 0x00126B88 File Offset: 0x00124F88
		private void txtPagoVales_TextChanged(object sender, EventArgs e)
		{
			this.Sumartextbox();
			bool flag = Operators.CompareString(this.txtPagoVales.Text, "", false) == 0;
			if (flag)
			{
				this.txtPagoVales.Text = Conversions.ToString(0);
			}
		}

		// Token: 0x06000E46 RID: 3654 RVA: 0x00126BD0 File Offset: 0x00124FD0
		private void txtPagoOtros_TextChanged(object sender, EventArgs e)
		{
			this.Sumartextbox();
			bool flag = Operators.CompareString(this.txtPagoOtros.Text, "", false) == 0;
			if (flag)
			{
				this.txtPagoOtros.Text = Conversions.ToString(0);
			}
		}

		// Token: 0x06000E47 RID: 3655 RVA: 0x000094F0 File Offset: 0x000078F0
		private void txtPagoEfectivo_Click(object sender, EventArgs e)
		{
			this.txtPagoEfectivo.SelectAll();
		}

		// Token: 0x06000E48 RID: 3656 RVA: 0x000094FF File Offset: 0x000078FF
		private void txtPagoTarjeta_Click(object sender, EventArgs e)
		{
			this.txtPagoTarjeta.SelectAll();
		}

		// Token: 0x06000E49 RID: 3657 RVA: 0x0000950E File Offset: 0x0000790E
		private void txtPagoVales_Click(object sender, EventArgs e)
		{
			this.txtPagoVales.SelectAll();
		}

		// Token: 0x06000E4A RID: 3658 RVA: 0x0000951D File Offset: 0x0000791D
		private void txtPagoOtros_Click(object sender, EventArgs e)
		{
			this.txtPagoOtros.SelectAll();
		}

		// Token: 0x06000E4B RID: 3659 RVA: 0x0000952C File Offset: 0x0000792C
		private void txtPagoPropina_TextChanged(object sender, EventArgs e)
		{
			this.Sumartextbox();
		}

		// Token: 0x06000E4C RID: 3660 RVA: 0x00009536 File Offset: 0x00007936
		private void txtPagoPropina_Click(object sender, EventArgs e)
		{
			this.txtPagoPropina.SelectAll();
		}

		// Token: 0x06000E4D RID: 3661 RVA: 0x00126C18 File Offset: 0x00125018
		public void MostrarPropinasTxt()
		{
			this.TxtPropinaEnEfectivo.Text = Conversions.ToString(0);
			this.TxtPropinaEnOtros.Text = Conversions.ToString(0);
			this.txtPropinaEnVales.Text = Conversions.ToString(0);
			this.txtPropinaEnTarjeta.Text = Conversions.ToString(0);
			SqlQuery sqlQuery = new SqlQuery();
			string text = " select a.idformadepago , a.propina , b.tipo from chequespagos A\r\n                    Inner join formasdepago b on b.idformadepago = a.idformadepago where a.folio = '" + this.lblFolioIdentity.Text + "'";
			SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery.execReader(text);
			bool hasRows = sqlDataReader.HasRows;
			if (hasRows)
			{
				while (sqlDataReader.Read())
				{
					string text2 = Conversions.ToString(sqlDataReader[0]);
					double num = Conversions.ToDouble(sqlDataReader[1]);
					string text3 = Conversions.ToString(sqlDataReader[2]);
					bool flag = Conversions.ToDouble(text3) == 1.0;
					if (flag)
					{
						this.TxtPropinaEnEfectivo.Text = Conversions.ToString(num);
					}
					else
					{
						bool flag2 = Conversions.ToDouble(text3) == 2.0;
						if (flag2)
						{
							this.txtPropinaEnTarjeta.Text = Conversions.ToString(num);
						}
						else
						{
							bool flag3 = Conversions.ToDouble(text3) == 3.0;
							if (flag3)
							{
								this.txtPropinaEnVales.Text = Conversions.ToString(num);
							}
							else
							{
								bool flag4 = Conversions.ToDouble(text3) == 4.0;
								if (flag4)
								{
									this.TxtPropinaEnOtros.Text = Conversions.ToString(num);
								}
							}
						}
					}
				}
				sqlDataReader.Close();
			}
		}

		// Token: 0x06000E4E RID: 3662 RVA: 0x00126DA8 File Offset: 0x001251A8
		public void Sumartextboxpropinas()
		{
			string text = this.TxtPropinaEnEfectivo.Text;
			string text2 = this.txtPropinaEnTarjeta.Text;
			string text3 = this.txtPropinaEnVales.Text;
			string text4 = this.TxtPropinaEnOtros.Text;
			double num = Conversion.Val(text) + Conversion.Val(text2) + Conversion.Val(text4) + Conversions.ToDouble(Conversion.Val(text3).ToString());
			this.txtPagoPropina.Text = Conversions.ToString(num);
		}

		// Token: 0x06000E4F RID: 3663 RVA: 0x00126E24 File Offset: 0x00125224
		private void TxtPropinaEnEfectivo_TextChanged(object sender, EventArgs e)
		{
			this.Sumartextboxpropinas();
			bool flag = Operators.CompareString(this.TxtPropinaEnEfectivo.Text, "", false) == 0;
			if (flag)
			{
				this.TxtPropinaEnEfectivo.Text = Conversions.ToString(0);
			}
		}

		// Token: 0x06000E50 RID: 3664 RVA: 0x00126E6C File Offset: 0x0012526C
		private void txtPropinaEnTarjeta_TextChanged(object sender, EventArgs e)
		{
			this.Sumartextboxpropinas();
			bool flag = Operators.CompareString(this.txtPropinaEnTarjeta.Text, "", false) == 0;
			if (flag)
			{
				this.txtPropinaEnTarjeta.Text = Conversions.ToString(0);
			}
		}

		// Token: 0x06000E51 RID: 3665 RVA: 0x00126EB4 File Offset: 0x001252B4
		private void txtPropinaEnVales_TextChanged(object sender, EventArgs e)
		{
			this.Sumartextboxpropinas();
			bool flag = Operators.CompareString(this.txtPropinaEnVales.Text, "", false) == 0;
			if (flag)
			{
				this.txtPropinaEnVales.Text = Conversions.ToString(0);
			}
		}

		// Token: 0x06000E52 RID: 3666 RVA: 0x00126EFC File Offset: 0x001252FC
		private void TxtPropinaEnOtros_TextChanged(object sender, EventArgs e)
		{
			this.Sumartextboxpropinas();
			bool flag = Operators.CompareString(this.TxtPropinaEnOtros.Text, "", false) == 0;
			if (flag)
			{
				this.TxtPropinaEnOtros.Text = Conversions.ToString(0);
			}
		}

		// Token: 0x06000E53 RID: 3667 RVA: 0x00009545 File Offset: 0x00007945
		private void TxtPropinaEnEfectivo_Click(object sender, EventArgs e)
		{
			this.TxtPropinaEnEfectivo.SelectAll();
		}

		// Token: 0x06000E54 RID: 3668 RVA: 0x00009554 File Offset: 0x00007954
		private void txtPropinaEnTarjeta_Click(object sender, EventArgs e)
		{
			this.txtPropinaEnTarjeta.SelectAll();
		}

		// Token: 0x06000E55 RID: 3669 RVA: 0x00009563 File Offset: 0x00007963
		private void txtPropinaEnVales_Click(object sender, EventArgs e)
		{
			this.txtPropinaEnVales.SelectAll();
		}

		// Token: 0x06000E56 RID: 3670 RVA: 0x00009572 File Offset: 0x00007972
		private void TxtPropinaEnOtros_Click(object sender, EventArgs e)
		{
			this.TxtPropinaEnOtros.SelectAll();
		}

		// Token: 0x06000E57 RID: 3671 RVA: 0x000020A9 File Offset: 0x000004A9
		private void Panel1_Paint(object sender, PaintEventArgs e)
		{
		}

		// Token: 0x06000E58 RID: 3672 RVA: 0x00009581 File Offset: 0x00007981
		private void PictureBox6_Click(object sender, EventArgs e)
		{
			this.DgvTicketsPeriodo.Rows.Clear();
		}

		// Token: 0x06000E59 RID: 3673 RVA: 0x00009595 File Offset: 0x00007995
		private void BtnVerTickets_Click(object sender, EventArgs e)
		{
			this.DgvTicketsPeriodo.Rows.Clear();
			this.iniciaGridVerTickets();
			this.MostrarTickets();
		}

		// Token: 0x06000E5A RID: 3674 RVA: 0x00126F44 File Offset: 0x00125344
		private void iniciaGridVerTickets()
		{
			this.DoubleBufferedASD(this.DgvTicketsPeriodo, true);
			this.dgwProductos.Rows.Clear();
			this.DgvTicketsPeriodo.ColumnCount = 11;
			this.DgvTicketsPeriodo.Columns[0].Name = "id_Folio";
			this.DgvTicketsPeriodo.Columns[0].Visible = false;
			this.DgvTicketsPeriodo.Columns[0].ReadOnly = true;
			this.DgvTicketsPeriodo.Columns[1].Name = "Serie";
			this.DgvTicketsPeriodo.Columns[1].Width = 37;
			this.DgvTicketsPeriodo.Columns[1].ReadOnly = false;
			this.DgvTicketsPeriodo.Columns[2].Name = "Folio";
			this.DgvTicketsPeriodo.Columns[2].Width = 50;
			this.DgvTicketsPeriodo.Columns[2].ReadOnly = true;
			this.DgvTicketsPeriodo.Columns[3].Name = "Descuento %";
			this.DgvTicketsPeriodo.Columns[3].Width = 40;
			this.DgvTicketsPeriodo.Columns[3].Visible = false;
			this.DgvTicketsPeriodo.Columns[3].ReadOnly = true;
			this.DgvTicketsPeriodo.Columns[4].Name = "Facturado";
			this.DgvTicketsPeriodo.Columns[4].Width = 60;
			this.DgvTicketsPeriodo.Columns[4].Visible = true;
			this.DgvTicketsPeriodo.Columns[4].ReadOnly = true;
			this.DgvTicketsPeriodo.Columns[5].Name = "Total";
			this.DgvTicketsPeriodo.Columns[5].Width = 60;
			this.DgvTicketsPeriodo.Columns[5].Visible = true;
			this.DgvTicketsPeriodo.Columns[5].ReadOnly = true;
			this.DgvTicketsPeriodo.Columns[6].Name = "Efectivo";
			this.DgvTicketsPeriodo.Columns[6].Width = 60;
			this.DgvTicketsPeriodo.Columns[6].Visible = true;
			this.DgvTicketsPeriodo.Columns[6].ReadOnly = true;
			this.DgvTicketsPeriodo.Columns[7].Name = "Tarjeta";
			this.DgvTicketsPeriodo.Columns[7].Width = 60;
			this.DgvTicketsPeriodo.Columns[7].Visible = true;
			this.DgvTicketsPeriodo.Columns[7].ReadOnly = true;
			this.DgvTicketsPeriodo.Columns[8].Name = "Vales";
			this.DgvTicketsPeriodo.Columns[8].Width = 60;
			this.DgvTicketsPeriodo.Columns[8].Visible = true;
			this.DgvTicketsPeriodo.Columns[8].ReadOnly = true;
			this.DgvTicketsPeriodo.Columns[9].Name = "Otros";
			this.DgvTicketsPeriodo.Columns[9].Visible = true;
			this.DgvTicketsPeriodo.Columns[9].Width = 60;
			this.DgvTicketsPeriodo.Columns[9].ReadOnly = true;
			this.DgvTicketsPeriodo.Columns[10].Name = "Propina";
			this.DgvTicketsPeriodo.Columns[10].Visible = true;
			this.DgvTicketsPeriodo.Columns[10].Width = 60;
			this.DgvTicketsPeriodo.Columns[10].Visible = false;
		}

		// Token: 0x06000E5B RID: 3675 RVA: 0x00127398 File Offset: 0x00125798
		public void MostrarTickets()
		{
			string text = Conversions.ToDate(this.dateFechaIni.Text + " " + this.dateHoraIni.Text).ToString(Tools.strFormatoFechaLargo);
			string text2 = Conversions.ToDate(this.dateFechaFin.Text + " " + this.dateHoraFin.Text).ToString(Tools.strFormatoFechaLargo);
			SqlQuery sqlQuery = new SqlQuery();
			string text3 = string.Concat(new string[]
			{
				" SELECT folio,Seriefolio,Numcheque,Facturado,descuento,Total,Efectivo,Tarjeta,Vales,Otros,propina from cheques\r\n                    where idturno in (\r\n                    SELECT idturno FROM turnos \r\n                    WHERE turnos.apertura BETWEEN '",
				text,
				"' AND '",
				text2,
				"' AND \r\n                    cierre is not null and idempresa='",
				Tools.id_Empresa,
				"')\r\n                    and idempresa='",
				Tools.id_Empresa,
				"' order by folio"
			});
			SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery.execReader(text3);
			this.iniciaGridVerTickets();
			this.DoubleBufferedASD(this.DgvTicketsPeriodo, true);
			bool hasRows = sqlDataReader.HasRows;
			if (hasRows)
			{
				this.ComboBox1.Enabled = false;
				while (sqlDataReader.Read())
				{
					string text4 = Conversions.ToString(sqlDataReader[0]);
					string text5 = Conversions.ToString(sqlDataReader[1]);
					string text6 = Conversions.ToString(sqlDataReader[2]);
					bool flag = Operators.ConditionalCompareObjectEqual(sqlDataReader[3], true, false);
					string text7;
					if (flag)
					{
						text7 = "Si";
					}
					else
					{
						text7 = "No";
					}
					double num = Conversions.ToDouble(sqlDataReader[4]);
					double num2 = Conversions.ToDouble(sqlDataReader[5]);
					double num3 = Conversions.ToDouble(sqlDataReader[6]);
					double num4 = Conversions.ToDouble(sqlDataReader[7]);
					double num5 = Conversions.ToDouble(sqlDataReader[8]);
					double num6 = Conversions.ToDouble(sqlDataReader[9]);
					double num7 = Conversions.ToDouble(sqlDataReader[10]);
					this.DgvTicketsPeriodo.Rows.Add(new object[]
					{
						text4,
						text5,
						text6,
						num,
						text7,
						num2.ToString("N2"),
						num3.ToString("N2"),
						num4.ToString("N2"),
						num5.ToString("N2"),
						num6.ToString("N2"),
						num7.ToString("N2")
					});
				}
				sqlDataReader.Close();
			}
			try
			{
				foreach (object obj in ((IEnumerable)this.DgvTicketsPeriodo.Rows))
				{
					DataGridViewRow dataGridViewRow = (DataGridViewRow)obj;
					bool flag2 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectGreater(dataGridViewRow.Cells["Efectivo"].Value, 0, false), Operators.CompareObjectEqual(dataGridViewRow.Cells["Facturado"].Value, "No", false)), Operators.CompareObjectEqual(dataGridViewRow.Cells["Tarjeta"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow.Cells["Vales"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow.Cells["Otros"].Value, 0, false)));
					if (flag2)
					{
						dataGridViewRow.DefaultCellStyle.BackColor = Color.Green;
						dataGridViewRow.DefaultCellStyle.Font = new Font("Microsoft Sans Serif", 7f, FontStyle.Bold);
						dataGridViewRow.DefaultCellStyle.ForeColor = Color.White;
					}
					bool flag3 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectGreater(dataGridViewRow.Cells["Efectivo"].Value, 0, false), Operators.CompareObjectEqual(dataGridViewRow.Cells["Facturado"].Value, "No", false)), Operators.CompareObjectGreater(dataGridViewRow.Cells["Tarjeta"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow.Cells["Vales"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow.Cells["Otros"].Value, 0, false)));
					if (flag3)
					{
						dataGridViewRow.DefaultCellStyle.BackColor = Color.Black;
						dataGridViewRow.DefaultCellStyle.Font = new Font("Microsoft Sans Serif", 7f, FontStyle.Bold);
						dataGridViewRow.DefaultCellStyle.ForeColor = Color.White;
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
			this.DgvTicketsPeriodo.ClearSelection();
		}

		// Token: 0x06000E5C RID: 3676 RVA: 0x000020A9 File Offset: 0x000004A9
		private void DgvTicketsPeriodo_CellContentClick(object sender, DataGridViewCellEventArgs e)
		{
		}

		// Token: 0x06000E5D RID: 3677 RVA: 0x00127898 File Offset: 0x00125C98
		private void DgvTicketsPeriodo_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
		{
			int rowIndex = e.RowIndex;
			try
			{
				this.txtSerie.Text = Conversions.ToString(this.DgvTicketsPeriodo.Rows[rowIndex].Cells["Serie"].Value);
				this.txtBuscarFolio.Text = Conversions.ToString(this.DgvTicketsPeriodo.Rows[rowIndex].Cells["Folio"].Value);
			}
			catch (Exception ex)
			{
			}
			this.MostarReporte();
			bool flag = Operators.CompareString(this.TxtFacturado.Text, "FACTURADO", false) == 0;
			if (flag)
			{
				this.dgvNotas.Enabled = false;
				this.btnCambiarFormadePago.Visible = false;
			}
			else
			{
				bool flag2 = (Conversions.ToDouble(this.txtTarjeta.Text) != 0.0) & (Conversions.ToDouble(this.txtEfectivo.Text) != 0.0);
				if (flag2)
				{
					this.dgvNotas.Enabled = true;
					this.btnEliminarProducto.Visible = false;
				}
				else
				{
					bool flag3 = Conversions.ToDouble(this.txtTarjeta.Text) != 0.0;
					if (flag3)
					{
						this.dgvNotas.Enabled = false;
					}
					else
					{
						bool flag4 = Conversions.ToDouble(this.txtEfectivo.Text) != 0.0;
						if (flag4)
						{
							this.dgvNotas.Enabled = true;
							this.btnEliminarProducto.Visible = false;
						}
						else
						{
							bool flag5 = Conversions.ToDouble(this.txtotros.Text) != 0.0;
							if (flag5)
							{
								this.dgvNotas.Enabled = false;
							}
						}
					}
				}
			}
			this.DgvTicketsPeriodo.ClearSelection();
		}

		// Token: 0x06000E5E RID: 3678 RVA: 0x00127A94 File Offset: 0x00125E94
		private void Button1_Click(object sender, EventArgs e)
		{
			this.PanelFormasdePago.Visible = true;
			this.txtPagoEfectivo.Text = this.lblEfectivoSumar.Text;
			this.txtPagoOtros.Text = this.lblOtrosSUmar.Text;
			this.txtPagoVales.Text = this.lblValesSumar.Text;
			this.txtPagoTarjeta.Text = this.lblTarjetasumar.Text;
			this.txtPagoPropina.Text = this.lblPropinasSumar.Text;
			double num = Conversions.ToDouble(this.txtPagoEfectivo.Text);
			double num2 = Conversions.ToDouble(this.txtPagoTarjeta.Text);
			double num3 = Conversions.ToDouble(this.txtPagoVales.Text);
			double num4 = Conversions.ToDouble(this.txtPagoOtros.Text);
			double num5 = Conversions.ToDouble(this.txtPagoPropina.Text);
			this.lbltotalpropinasvalidacion.Text = Conversions.ToString(num5);
			this.txtTotaldelTicket.Text = this.txtTotal.Text;
			this.txtFormasPago.Text = "$ " + (num + num2 + num3 + num4 + num5).ToString("N2");
			this.MostrarPropinasTxt();
			this.txtPagoEfectivo.Text = Conversions.ToString(Conversion.Val(this.txtPagoEfectivo.Text) - Conversion.Val(this.TxtPropinaEnEfectivo.Text));
			this.txtPagoTarjeta.Text = Conversions.ToString(Conversion.Val(this.txtPagoTarjeta.Text) - Conversion.Val(this.txtPropinaEnTarjeta.Text));
			this.txtPagoVales.Text = Conversions.ToString(Conversion.Val(this.txtPagoVales.Text) - Conversion.Val(this.txtPropinaEnVales.Text));
			this.txtPagoOtros.Text = Conversions.ToString(Conversion.Val(this.txtPagoOtros.Text) - Conversion.Val(this.TxtPropinaEnOtros.Text));
		}

		// Token: 0x06000E5F RID: 3679 RVA: 0x000020A9 File Offset: 0x000004A9
		private void dgvNotas_CellContentClick(object sender, DataGridViewCellEventArgs e)
		{
		}

		// Token: 0x04000693 RID: 1683
		private object iFolioInicial;

		// Token: 0x04000694 RID: 1684
		private object iNumChequeInicial;

		// Token: 0x04000695 RID: 1685
		private string movimiento;
	}
}





