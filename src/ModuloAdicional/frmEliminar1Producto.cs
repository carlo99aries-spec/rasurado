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
	// Token: 0x02000018 RID: 24
	[DesignerGenerated]
	public partial class frmEliminar1Producto : Form
	{
		// Token: 0x06000522 RID: 1314 RVA: 0x0000476B File Offset: 0x00002B6B
		public frmEliminar1Producto()
		{
			base.Load += this.frmEliminarProducto_Load;
			this.table = new DataTable();
			this.view = new DataView(this.table);
			this.InitializeComponent();
			Theme.Apply(this);
		}

		// Token: 0x1700020E RID: 526
		// (get) Token: 0x06000525 RID: 1317 RVA: 0x000047AA File Offset: 0x00002BAA
		// (set) Token: 0x06000526 RID: 1318 RVA: 0x000047B4 File Offset: 0x00002BB4
		private TextBox _txtCuentasModificar;
		internal virtual TextBox txtCuentasModificar
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700020F RID: 527
		// (get) Token: 0x06000527 RID: 1319 RVA: 0x000047BD File Offset: 0x00002BBD
		// (set) Token: 0x06000528 RID: 1320 RVA: 0x000047C7 File Offset: 0x00002BC7
		private Label _Label12;
		internal virtual Label Label12
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000210 RID: 528
		// (get) Token: 0x06000529 RID: 1321 RVA: 0x000047D0 File Offset: 0x00002BD0
		// (set) Token: 0x0600052A RID: 1322 RVA: 0x0004BCF4 File Offset: 0x0004A0F4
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

		// Token: 0x17000211 RID: 529
		// (get) Token: 0x0600052B RID: 1323 RVA: 0x000047DA File Offset: 0x00002BDA
		// (set) Token: 0x0600052C RID: 1324 RVA: 0x000047E4 File Offset: 0x00002BE4
		private TextBox _txtCuentasTotal;
		internal virtual TextBox txtCuentasTotal
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000212 RID: 530
		// (get) Token: 0x0600052D RID: 1325 RVA: 0x000047ED File Offset: 0x00002BED
		// (set) Token: 0x0600052E RID: 1326 RVA: 0x0004BD38 File Offset: 0x0004A138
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

		// Token: 0x17000213 RID: 531
		// (get) Token: 0x0600052F RID: 1327 RVA: 0x000047F7 File Offset: 0x00002BF7
		// (set) Token: 0x06000530 RID: 1328 RVA: 0x00004801 File Offset: 0x00002C01
		private Label _Label11;
		internal virtual Label Label11
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000214 RID: 532
		// (get) Token: 0x06000531 RID: 1329 RVA: 0x0000480A File Offset: 0x00002C0A
		// (set) Token: 0x06000532 RID: 1330 RVA: 0x00004814 File Offset: 0x00002C14
		private TextBox _txtDifPorcen;
		internal virtual TextBox txtDifPorcen
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000215 RID: 533
		// (get) Token: 0x06000533 RID: 1331 RVA: 0x0000481D File Offset: 0x00002C1D
		// (set) Token: 0x06000534 RID: 1332 RVA: 0x00004827 File Offset: 0x00002C27
		private Label _Label9;
		internal virtual Label Label9
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000216 RID: 534
		// (get) Token: 0x06000535 RID: 1333 RVA: 0x00004830 File Offset: 0x00002C30
		// (set) Token: 0x06000536 RID: 1334 RVA: 0x0000483A File Offset: 0x00002C3A
		private TextBox _txtEfectivoAnt;
		internal virtual TextBox txtEfectivoAnt
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000217 RID: 535
		// (get) Token: 0x06000537 RID: 1335 RVA: 0x00004843 File Offset: 0x00002C43
		// (set) Token: 0x06000538 RID: 1336 RVA: 0x0000484D File Offset: 0x00002C4D
		private TextBox _txtEfectivoCaja;
		internal virtual TextBox txtEfectivoCaja
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000218 RID: 536
		// (get) Token: 0x06000539 RID: 1337 RVA: 0x00004856 File Offset: 0x00002C56
		// (set) Token: 0x0600053A RID: 1338 RVA: 0x00004860 File Offset: 0x00002C60
		private Label _Label13;
		internal virtual Label Label13
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000219 RID: 537
		// (get) Token: 0x0600053B RID: 1339 RVA: 0x00004869 File Offset: 0x00002C69
		// (set) Token: 0x0600053C RID: 1340 RVA: 0x00004873 File Offset: 0x00002C73
		private Label _Label10;
		internal virtual Label Label10
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700021A RID: 538
		// (get) Token: 0x0600053D RID: 1341 RVA: 0x0000487C File Offset: 0x00002C7C
		// (set) Token: 0x0600053E RID: 1342 RVA: 0x00004886 File Offset: 0x00002C86
		private TextBox _txtDifImporte;
		internal virtual TextBox txtDifImporte
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700021B RID: 539
		// (get) Token: 0x0600053F RID: 1343 RVA: 0x0000488F File Offset: 0x00002C8F
		// (set) Token: 0x06000540 RID: 1344 RVA: 0x00004899 File Offset: 0x00002C99
		private TextBox _txtEfectivoFiscal;
		internal virtual TextBox txtEfectivoFiscal
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700021C RID: 540
		// (get) Token: 0x06000541 RID: 1345 RVA: 0x000048A2 File Offset: 0x00002CA2
		// (set) Token: 0x06000542 RID: 1346 RVA: 0x000048AC File Offset: 0x00002CAC
		private Label _Label14;
		internal virtual Label Label14
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700021D RID: 541
		// (get) Token: 0x06000543 RID: 1347 RVA: 0x000048B5 File Offset: 0x00002CB5
		// (set) Token: 0x06000544 RID: 1348 RVA: 0x000048BF File Offset: 0x00002CBF
		private Panel _Panel2;
		internal virtual Panel Panel2
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700021E RID: 542
		// (get) Token: 0x06000545 RID: 1349 RVA: 0x000048C8 File Offset: 0x00002CC8
		// (set) Token: 0x06000546 RID: 1350 RVA: 0x000048D2 File Offset: 0x00002CD2
		private Label _Label16;
		internal virtual Label Label16
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700021F RID: 543
		// (get) Token: 0x06000547 RID: 1351 RVA: 0x000048DB File Offset: 0x00002CDB
		// (set) Token: 0x06000548 RID: 1352 RVA: 0x000048E5 File Offset: 0x00002CE5
		private TextBox _txtImpNuevo;
		internal virtual TextBox txtImpNuevo
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000220 RID: 544
		// (get) Token: 0x06000549 RID: 1353 RVA: 0x000048EE File Offset: 0x00002CEE
		// (set) Token: 0x0600054A RID: 1354 RVA: 0x000048F8 File Offset: 0x00002CF8
		private TextBox _txtImpAnterior;
		internal virtual TextBox txtImpAnterior
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000221 RID: 545
		// (get) Token: 0x0600054B RID: 1355 RVA: 0x00004901 File Offset: 0x00002D01
		// (set) Token: 0x0600054C RID: 1356 RVA: 0x0000490B File Offset: 0x00002D0B
		private Label _Label15;
		internal virtual Label Label15
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000222 RID: 546
		// (get) Token: 0x0600054D RID: 1357 RVA: 0x00004914 File Offset: 0x00002D14
		// (set) Token: 0x0600054E RID: 1358 RVA: 0x0000491E File Offset: 0x00002D1E
		private Label _Label18;
		internal virtual Label Label18
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000223 RID: 547
		// (get) Token: 0x0600054F RID: 1359 RVA: 0x00004927 File Offset: 0x00002D27
		// (set) Token: 0x06000550 RID: 1360 RVA: 0x0004BD7C File Offset: 0x0004A17C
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

		// Token: 0x17000224 RID: 548
		// (get) Token: 0x06000551 RID: 1361 RVA: 0x00004931 File Offset: 0x00002D31
		// (set) Token: 0x06000552 RID: 1362 RVA: 0x0000493B File Offset: 0x00002D3B
		private DateTimePicker _dateHoraFin;
		internal virtual DateTimePicker dateHoraFin
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000225 RID: 549
		// (get) Token: 0x06000553 RID: 1363 RVA: 0x00004944 File Offset: 0x00002D44
		// (set) Token: 0x06000554 RID: 1364 RVA: 0x0004BDC0 File Offset: 0x0004A1C0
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

		// Token: 0x17000226 RID: 550
		// (get) Token: 0x06000555 RID: 1365 RVA: 0x0000494E File Offset: 0x00002D4E
		// (set) Token: 0x06000556 RID: 1366 RVA: 0x0004BE04 File Offset: 0x0004A204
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

		// Token: 0x17000227 RID: 551
		// (get) Token: 0x06000557 RID: 1367 RVA: 0x00004958 File Offset: 0x00002D58
		// (set) Token: 0x06000558 RID: 1368 RVA: 0x00004962 File Offset: 0x00002D62
		private ProgressBar _progBar;
		internal virtual ProgressBar progBar
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000228 RID: 552
		// (get) Token: 0x06000559 RID: 1369 RVA: 0x0000496B File Offset: 0x00002D6B
		// (set) Token: 0x0600055A RID: 1370 RVA: 0x00004975 File Offset: 0x00002D75
		private Panel _Panel1;
		internal virtual Panel Panel1
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000229 RID: 553
		// (get) Token: 0x0600055B RID: 1371 RVA: 0x0000497E File Offset: 0x00002D7E
		// (set) Token: 0x0600055C RID: 1372 RVA: 0x0004BE48 File Offset: 0x0004A248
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

		// Token: 0x1700022A RID: 554
		// (get) Token: 0x0600055D RID: 1373 RVA: 0x00004988 File Offset: 0x00002D88
		// (set) Token: 0x0600055E RID: 1374 RVA: 0x00004992 File Offset: 0x00002D92
		private GroupBox _groupPeriodo;
		internal virtual GroupBox groupPeriodo
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700022B RID: 555
		// (get) Token: 0x0600055F RID: 1375 RVA: 0x0000499B File Offset: 0x00002D9B
		// (set) Token: 0x06000560 RID: 1376 RVA: 0x000049A5 File Offset: 0x00002DA5
		private Label _Label17;
		internal virtual Label Label17
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700022C RID: 556
		// (get) Token: 0x06000561 RID: 1377 RVA: 0x000049AE File Offset: 0x00002DAE
		// (set) Token: 0x06000562 RID: 1378 RVA: 0x000049B8 File Offset: 0x00002DB8
		private DateTimePicker _dateHoraIni;
		internal virtual DateTimePicker dateHoraIni
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700022D RID: 557
		// (get) Token: 0x06000563 RID: 1379 RVA: 0x000049C1 File Offset: 0x00002DC1
		// (set) Token: 0x06000564 RID: 1380 RVA: 0x000049CB File Offset: 0x00002DCB
		private ComboBox _cmbxSerie;
		internal virtual ComboBox cmbxSerie
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700022E RID: 558
		// (get) Token: 0x06000565 RID: 1381 RVA: 0x000049D4 File Offset: 0x00002DD4
		// (set) Token: 0x06000566 RID: 1382 RVA: 0x000049DE File Offset: 0x00002DDE
		private Label _Label7;
		internal virtual Label Label7
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700022F RID: 559
		// (get) Token: 0x06000567 RID: 1383 RVA: 0x000049E7 File Offset: 0x00002DE7
		// (set) Token: 0x06000568 RID: 1384 RVA: 0x000049F1 File Offset: 0x00002DF1
		private DateTimePicker _dateFechaFin;
		internal virtual DateTimePicker dateFechaFin
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000230 RID: 560
		// (get) Token: 0x06000569 RID: 1385 RVA: 0x000049FA File Offset: 0x00002DFA
		// (set) Token: 0x0600056A RID: 1386 RVA: 0x00004A04 File Offset: 0x00002E04
		private Label _Label3;
		internal virtual Label Label3
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000231 RID: 561
		// (get) Token: 0x0600056B RID: 1387 RVA: 0x00004A0D File Offset: 0x00002E0D
		// (set) Token: 0x0600056C RID: 1388 RVA: 0x00004A17 File Offset: 0x00002E17
		private DateTimePicker _dateFechaIni;
		internal virtual DateTimePicker dateFechaIni
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000232 RID: 562
		// (get) Token: 0x0600056D RID: 1389 RVA: 0x00004A20 File Offset: 0x00002E20
		// (set) Token: 0x0600056E RID: 1390 RVA: 0x00004A2A File Offset: 0x00002E2A
		private Label _Label8;
		internal virtual Label Label8
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000233 RID: 563
		// (get) Token: 0x0600056F RID: 1391 RVA: 0x00004A33 File Offset: 0x00002E33
		// (set) Token: 0x06000570 RID: 1392 RVA: 0x0004BE8C File Offset: 0x0004A28C
		private GroupBox _groupParametros;
		internal virtual GroupBox groupParametros
		{
			[CompilerGenerated]
			get
			{
				return this._groupParametros;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.groupParametros_Enter);
				GroupBox groupBox = this._groupParametros;
				if (groupBox != null)
				{
					groupBox.Enter -= eventHandler;
				}
				this._groupParametros = value;
				groupBox = this._groupParametros;
				if (groupBox != null)
				{
					groupBox.Enter += eventHandler;
				}
			}
		}

		// Token: 0x17000234 RID: 564
		// (get) Token: 0x06000571 RID: 1393 RVA: 0x00004A3D File Offset: 0x00002E3D
		// (set) Token: 0x06000572 RID: 1394 RVA: 0x00004A47 File Offset: 0x00002E47
		private TextBox _txtObjetivo;
		internal virtual TextBox txtObjetivo
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000235 RID: 565
		// (get) Token: 0x06000573 RID: 1395 RVA: 0x00004A50 File Offset: 0x00002E50
		// (set) Token: 0x06000574 RID: 1396 RVA: 0x00004A5A File Offset: 0x00002E5A
		private GroupBox _GroupBox3;
		internal virtual GroupBox GroupBox3
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000236 RID: 566
		// (get) Token: 0x06000575 RID: 1397 RVA: 0x00004A63 File Offset: 0x00002E63
		// (set) Token: 0x06000576 RID: 1398 RVA: 0x00004A6D File Offset: 0x00002E6D
		private CheckBox _chkEliminaRet;
		internal virtual CheckBox chkEliminaRet
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000237 RID: 567
		// (get) Token: 0x06000577 RID: 1399 RVA: 0x00004A76 File Offset: 0x00002E76
		// (set) Token: 0x06000578 RID: 1400 RVA: 0x00004A80 File Offset: 0x00002E80
		private CheckBox _chkEliminaProp;
		internal virtual CheckBox chkEliminaProp
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000238 RID: 568
		// (get) Token: 0x06000579 RID: 1401 RVA: 0x00004A89 File Offset: 0x00002E89
		// (set) Token: 0x0600057A RID: 1402 RVA: 0x00004A93 File Offset: 0x00002E93
		private CheckBox _chkRenumerar;
		internal virtual CheckBox chkRenumerar
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000239 RID: 569
		// (get) Token: 0x0600057B RID: 1403 RVA: 0x00004A9C File Offset: 0x00002E9C
		// (set) Token: 0x0600057C RID: 1404 RVA: 0x00004AA6 File Offset: 0x00002EA6
		private CheckBox _chkCtasCortesia;
		internal virtual CheckBox chkCtasCortesia
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700023A RID: 570
		// (get) Token: 0x0600057D RID: 1405 RVA: 0x00004AAF File Offset: 0x00002EAF
		// (set) Token: 0x0600057E RID: 1406 RVA: 0x00004AB9 File Offset: 0x00002EB9
		private CheckBox _chkTarjCred;
		internal virtual CheckBox chkTarjCred
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700023B RID: 571
		// (get) Token: 0x0600057F RID: 1407 RVA: 0x00004AC2 File Offset: 0x00002EC2
		// (set) Token: 0x06000580 RID: 1408 RVA: 0x00004ACC File Offset: 0x00002ECC
		private CheckBox _chkVales;
		internal virtual CheckBox chkVales
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700023C RID: 572
		// (get) Token: 0x06000581 RID: 1409 RVA: 0x00004AD5 File Offset: 0x00002ED5
		// (set) Token: 0x06000582 RID: 1410 RVA: 0x00004ADF File Offset: 0x00002EDF
		private CheckBox _chkReimpresas;
		internal virtual CheckBox chkReimpresas
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700023D RID: 573
		// (get) Token: 0x06000583 RID: 1411 RVA: 0x00004AE8 File Offset: 0x00002EE8
		// (set) Token: 0x06000584 RID: 1412 RVA: 0x0004BED0 File Offset: 0x0004A2D0
		private CheckBox _chkReemplazar;
		internal virtual CheckBox chkReemplazar
		{
			[CompilerGenerated]
			get
			{
				return this._chkReemplazar;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.chkReemplazar_CheckedChanged);
				CheckBox checkBox = this._chkReemplazar;
				if (checkBox != null)
				{
					checkBox.CheckedChanged -= eventHandler;
				}
				this._chkReemplazar = value;
				checkBox = this._chkReemplazar;
				if (checkBox != null)
				{
					checkBox.CheckedChanged += eventHandler;
				}
			}
		}

		// Token: 0x1700023E RID: 574
		// (get) Token: 0x06000585 RID: 1413 RVA: 0x00004AF2 File Offset: 0x00002EF2
		// (set) Token: 0x06000586 RID: 1414 RVA: 0x00004AFC File Offset: 0x00002EFC
		private CheckBox _chkOtros;
		internal virtual CheckBox chkOtros
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700023F RID: 575
		// (get) Token: 0x06000587 RID: 1415 RVA: 0x00004B05 File Offset: 0x00002F05
		// (set) Token: 0x06000588 RID: 1416 RVA: 0x00004B0F File Offset: 0x00002F0F
		private CheckBox _chkFacturada;
		internal virtual CheckBox chkFacturada
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000240 RID: 576
		// (get) Token: 0x06000589 RID: 1417 RVA: 0x00004B18 File Offset: 0x00002F18
		// (set) Token: 0x0600058A RID: 1418 RVA: 0x00004B22 File Offset: 0x00002F22
		private CheckBox _chkNotaConsumo;
		internal virtual CheckBox chkNotaConsumo
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000241 RID: 577
		// (get) Token: 0x0600058B RID: 1419 RVA: 0x00004B2B File Offset: 0x00002F2B
		// (set) Token: 0x0600058C RID: 1420 RVA: 0x00004B35 File Offset: 0x00002F35
		private CheckBox _chkEfectivo;
		internal virtual CheckBox chkEfectivo
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000242 RID: 578
		// (get) Token: 0x0600058D RID: 1421 RVA: 0x00004B3E File Offset: 0x00002F3E
		// (set) Token: 0x0600058E RID: 1422 RVA: 0x00004B48 File Offset: 0x00002F48
		private ComboBox _cmbxEmpresa;
		internal virtual ComboBox cmbxEmpresa
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000243 RID: 579
		// (get) Token: 0x0600058F RID: 1423 RVA: 0x00004B51 File Offset: 0x00002F51
		// (set) Token: 0x06000590 RID: 1424 RVA: 0x00004B5B File Offset: 0x00002F5B
		private Label _Label4;
		internal virtual Label Label4
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000244 RID: 580
		// (get) Token: 0x06000591 RID: 1425 RVA: 0x00004B64 File Offset: 0x00002F64
		// (set) Token: 0x06000592 RID: 1426 RVA: 0x00004B6E File Offset: 0x00002F6E
		private Label _Label2;
		internal virtual Label Label2
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000245 RID: 581
		// (get) Token: 0x06000593 RID: 1427 RVA: 0x00004B77 File Offset: 0x00002F77
		// (set) Token: 0x06000594 RID: 1428 RVA: 0x0004BF14 File Offset: 0x0004A314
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

		// Token: 0x17000246 RID: 582
		// (get) Token: 0x06000595 RID: 1429 RVA: 0x00004B81 File Offset: 0x00002F81
		// (set) Token: 0x06000596 RID: 1430 RVA: 0x00004B8B File Offset: 0x00002F8B
		private Label _Label1;
		internal virtual Label Label1
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000247 RID: 583
		// (get) Token: 0x06000597 RID: 1431 RVA: 0x00004B94 File Offset: 0x00002F94
		// (set) Token: 0x06000598 RID: 1432 RVA: 0x0004BF74 File Offset: 0x0004A374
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

		// Token: 0x17000248 RID: 584
		// (get) Token: 0x06000599 RID: 1433 RVA: 0x00004B9E File Offset: 0x00002F9E
		// (set) Token: 0x0600059A RID: 1434 RVA: 0x00004BA8 File Offset: 0x00002FA8
		private Label _Label6;
		internal virtual Label Label6
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000249 RID: 585
		// (get) Token: 0x0600059B RID: 1435 RVA: 0x00004BB1 File Offset: 0x00002FB1
		// (set) Token: 0x0600059C RID: 1436 RVA: 0x00004BBB File Offset: 0x00002FBB
		private ComboBox _cmbxTipo;
		internal virtual ComboBox cmbxTipo
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700024A RID: 586
		// (get) Token: 0x0600059D RID: 1437 RVA: 0x00004BC4 File Offset: 0x00002FC4
		// (set) Token: 0x0600059E RID: 1438 RVA: 0x00004BCE File Offset: 0x00002FCE
		private Label _Label5;
		internal virtual Label Label5
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700024B RID: 587
		// (get) Token: 0x0600059F RID: 1439 RVA: 0x00004BD7 File Offset: 0x00002FD7
		// (set) Token: 0x060005A0 RID: 1440 RVA: 0x00004BE1 File Offset: 0x00002FE1
		private Panel _Panel3;
		internal virtual Panel Panel3
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700024C RID: 588
		// (get) Token: 0x060005A1 RID: 1441 RVA: 0x00004BEA File Offset: 0x00002FEA
		// (set) Token: 0x060005A2 RID: 1442 RVA: 0x0004BFD4 File Offset: 0x0004A3D4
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
				DataGridView dataGridView = this._dgvNotas;
				if (dataGridView != null)
				{
					dataGridView.CellClick -= dataGridViewCellEventHandler;
					dataGridView.MouseUp -= mouseEventHandler;
					dataGridView.CellContentClick -= dataGridViewCellEventHandler2;
				}
				this._dgvNotas = value;
				dataGridView = this._dgvNotas;
				if (dataGridView != null)
				{
					dataGridView.CellClick += dataGridViewCellEventHandler;
					dataGridView.MouseUp += mouseEventHandler;
					dataGridView.CellContentClick += dataGridViewCellEventHandler2;
				}
			}
		}

		// Token: 0x1700024D RID: 589
		// (get) Token: 0x060005A3 RID: 1443 RVA: 0x00004BF4 File Offset: 0x00002FF4
		// (set) Token: 0x060005A4 RID: 1444 RVA: 0x00004BFE File Offset: 0x00002FFE
		private Label _Label19;
		internal virtual Label Label19
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700024E RID: 590
		// (get) Token: 0x060005A5 RID: 1445 RVA: 0x00004C07 File Offset: 0x00003007
		// (set) Token: 0x060005A6 RID: 1446 RVA: 0x00004C11 File Offset: 0x00003011
		private Label _lblFechaInicio;
		internal virtual Label lblFechaInicio
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700024F RID: 591
		// (get) Token: 0x060005A7 RID: 1447 RVA: 0x00004C1A File Offset: 0x0000301A
		// (set) Token: 0x060005A8 RID: 1448 RVA: 0x00004C24 File Offset: 0x00003024
		private Label _lblFechaFin;
		internal virtual Label lblFechaFin
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000250 RID: 592
		// (get) Token: 0x060005A9 RID: 1449 RVA: 0x00004C2D File Offset: 0x0000302D
		// (set) Token: 0x060005AA RID: 1450 RVA: 0x00004C37 File Offset: 0x00003037
		private Label _lblfechahoy;
		internal virtual Label lblfechahoy
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000251 RID: 593
		// (get) Token: 0x060005AB RID: 1451 RVA: 0x00004C40 File Offset: 0x00003040
		// (set) Token: 0x060005AC RID: 1452 RVA: 0x00004C4A File Offset: 0x0000304A
		private Label _Label22;
		internal virtual Label Label22
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000252 RID: 594
		// (get) Token: 0x060005AD RID: 1453 RVA: 0x00004C53 File Offset: 0x00003053
		// (set) Token: 0x060005AE RID: 1454 RVA: 0x00004C5D File Offset: 0x0000305D
		private TextBox _txtDepositos;
		internal virtual TextBox txtDepositos
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000253 RID: 595
		// (get) Token: 0x060005AF RID: 1455 RVA: 0x00004C66 File Offset: 0x00003066
		// (set) Token: 0x060005B0 RID: 1456 RVA: 0x00004C70 File Offset: 0x00003070
		private Label _Label21;
		internal virtual Label Label21
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000254 RID: 596
		// (get) Token: 0x060005B1 RID: 1457 RVA: 0x00004C79 File Offset: 0x00003079
		// (set) Token: 0x060005B2 RID: 1458 RVA: 0x00004C83 File Offset: 0x00003083
		private TextBox _txtretirostotal;
		internal virtual TextBox txtretirostotal
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000255 RID: 597
		// (get) Token: 0x060005B3 RID: 1459 RVA: 0x00004C8C File Offset: 0x0000308C
		// (set) Token: 0x060005B4 RID: 1460 RVA: 0x00004C96 File Offset: 0x00003096
		private Label _Label20;
		internal virtual Label Label20
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000256 RID: 598
		// (get) Token: 0x060005B5 RID: 1461 RVA: 0x00004C9F File Offset: 0x0000309F
		// (set) Token: 0x060005B6 RID: 1462 RVA: 0x00004CA9 File Offset: 0x000030A9
		private TextBox _txtTotalPropinas;
		internal virtual TextBox txtTotalPropinas
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000257 RID: 599
		// (get) Token: 0x060005B7 RID: 1463 RVA: 0x00004CB2 File Offset: 0x000030B2
		// (set) Token: 0x060005B8 RID: 1464 RVA: 0x00004CBC File Offset: 0x000030BC
		private Label _Label26;
		internal virtual Label Label26
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000258 RID: 600
		// (get) Token: 0x060005B9 RID: 1465 RVA: 0x00004CC5 File Offset: 0x000030C5
		// (set) Token: 0x060005BA RID: 1466 RVA: 0x00004CCF File Offset: 0x000030CF
		private TextBox _txtFacturaPUB;
		internal virtual TextBox txtFacturaPUB
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000259 RID: 601
		// (get) Token: 0x060005BB RID: 1467 RVA: 0x00004CD8 File Offset: 0x000030D8
		// (set) Token: 0x060005BC RID: 1468 RVA: 0x00004CE2 File Offset: 0x000030E2
		private Label _lblVentaSinFacturar;
		internal virtual Label lblVentaSinFacturar
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700025A RID: 602
		// (get) Token: 0x060005BD RID: 1469 RVA: 0x00004CEB File Offset: 0x000030EB
		// (set) Token: 0x060005BE RID: 1470 RVA: 0x00004CF5 File Offset: 0x000030F5
		private TextBox _txtventasinfacturar;
		internal virtual TextBox txtventasinfacturar
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700025B RID: 603
		// (get) Token: 0x060005BF RID: 1471 RVA: 0x00004CFE File Offset: 0x000030FE
		// (set) Token: 0x060005C0 RID: 1472 RVA: 0x00004D08 File Offset: 0x00003108
		private Label _Label24;
		internal virtual Label Label24
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700025C RID: 604
		// (get) Token: 0x060005C1 RID: 1473 RVA: 0x00004D11 File Offset: 0x00003111
		// (set) Token: 0x060005C2 RID: 1474 RVA: 0x00004D1B File Offset: 0x0000311B
		private TextBox _txtVentaFacturada;
		internal virtual TextBox txtVentaFacturada
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700025D RID: 605
		// (get) Token: 0x060005C3 RID: 1475 RVA: 0x00004D24 File Offset: 0x00003124
		// (set) Token: 0x060005C4 RID: 1476 RVA: 0x00004D2E File Offset: 0x0000312E
		private Label _Label27;
		internal virtual Label Label27
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700025E RID: 606
		// (get) Token: 0x060005C5 RID: 1477 RVA: 0x00004D37 File Offset: 0x00003137
		// (set) Token: 0x060005C6 RID: 1478 RVA: 0x0004C050 File Offset: 0x0004A450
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

		// Token: 0x1700025F RID: 607
		// (get) Token: 0x060005C7 RID: 1479 RVA: 0x00004D41 File Offset: 0x00003141
		// (set) Token: 0x060005C8 RID: 1480 RVA: 0x00004D4B File Offset: 0x0000314B
		private Label _lblVentaentarjeta;
		internal virtual Label lblVentaentarjeta
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000260 RID: 608
		// (get) Token: 0x060005C9 RID: 1481 RVA: 0x00004D54 File Offset: 0x00003154
		// (set) Token: 0x060005CA RID: 1482 RVA: 0x0004C094 File Offset: 0x0004A494
		private TextBox _txtVentaTarjeta;
		internal virtual TextBox txtVentaTarjeta
		{
			[CompilerGenerated]
			get
			{
				return this._txtVentaTarjeta;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.txtVentaTarjeta_TextChanged);
				TextBox textBox = this._txtVentaTarjeta;
				if (textBox != null)
				{
					textBox.TextChanged -= eventHandler;
				}
				this._txtVentaTarjeta = value;
				textBox = this._txtVentaTarjeta;
				if (textBox != null)
				{
					textBox.TextChanged += eventHandler;
				}
			}
		}

		// Token: 0x17000261 RID: 609
		// (get) Token: 0x060005CB RID: 1483 RVA: 0x00004D5E File Offset: 0x0000315E
		// (set) Token: 0x060005CC RID: 1484 RVA: 0x00004D68 File Offset: 0x00003168
		private Label _lblventaenotros;
		internal virtual Label lblventaenotros
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000262 RID: 610
		// (get) Token: 0x060005CD RID: 1485 RVA: 0x00004D71 File Offset: 0x00003171
		// (set) Token: 0x060005CE RID: 1486 RVA: 0x00004D7B File Offset: 0x0000317B
		private TextBox _txtVentasOtros;
		internal virtual TextBox txtVentasOtros
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000263 RID: 611
		// (get) Token: 0x060005CF RID: 1487 RVA: 0x00004D84 File Offset: 0x00003184
		// (set) Token: 0x060005D0 RID: 1488 RVA: 0x00004D8E File Offset: 0x0000318E
		private Label _lblventaenVales;
		internal virtual Label lblventaenVales
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000264 RID: 612
		// (get) Token: 0x060005D1 RID: 1489 RVA: 0x00004D97 File Offset: 0x00003197
		// (set) Token: 0x060005D2 RID: 1490 RVA: 0x00004DA1 File Offset: 0x000031A1
		private TextBox _txtVales;
		internal virtual TextBox txtVales
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000265 RID: 613
		// (get) Token: 0x060005D3 RID: 1491 RVA: 0x00004DAA File Offset: 0x000031AA
		// (set) Token: 0x060005D4 RID: 1492 RVA: 0x00004DB4 File Offset: 0x000031B4
		private Label _Label25;
		internal virtual Label Label25
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000266 RID: 614
		// (get) Token: 0x060005D5 RID: 1493 RVA: 0x00004DBD File Offset: 0x000031BD
		// (set) Token: 0x060005D6 RID: 1494 RVA: 0x00004DC7 File Offset: 0x000031C7
		private TextBox _txttotalnuevopropinas;
		internal virtual TextBox txttotalnuevopropinas
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000267 RID: 615
		// (get) Token: 0x060005D7 RID: 1495 RVA: 0x00004DD0 File Offset: 0x000031D0
		// (set) Token: 0x060005D8 RID: 1496 RVA: 0x00004DDA File Offset: 0x000031DA
		private CheckBox _CheckBoxfondocaja;
		internal virtual CheckBox CheckBoxfondocaja
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000268 RID: 616
		// (get) Token: 0x060005D9 RID: 1497 RVA: 0x00004DE3 File Offset: 0x000031E3
		// (set) Token: 0x060005DA RID: 1498 RVA: 0x00004DED File Offset: 0x000031ED
		private Label _lbldifvales;
		internal virtual Label lbldifvales
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000269 RID: 617
		// (get) Token: 0x060005DB RID: 1499 RVA: 0x00004DF6 File Offset: 0x000031F6
		// (set) Token: 0x060005DC RID: 1500 RVA: 0x00004E00 File Offset: 0x00003200
		private TextBox _txtdifvales;
		internal virtual TextBox txtdifvales
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700026A RID: 618
		// (get) Token: 0x060005DD RID: 1501 RVA: 0x00004E09 File Offset: 0x00003209
		// (set) Token: 0x060005DE RID: 1502 RVA: 0x00004E13 File Offset: 0x00003213
		private Label _lbldifotros;
		internal virtual Label lbldifotros
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700026B RID: 619
		// (get) Token: 0x060005DF RID: 1503 RVA: 0x00004E1C File Offset: 0x0000321C
		// (set) Token: 0x060005E0 RID: 1504 RVA: 0x00004E26 File Offset: 0x00003226
		private TextBox _txtdifotros;
		internal virtual TextBox txtdifotros
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700026C RID: 620
		// (get) Token: 0x060005E1 RID: 1505 RVA: 0x00004E2F File Offset: 0x0000322F
		// (set) Token: 0x060005E2 RID: 1506 RVA: 0x00004E39 File Offset: 0x00003239
		private Label _lbldifTarjeta;
		internal virtual Label lbldifTarjeta
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700026D RID: 621
		// (get) Token: 0x060005E3 RID: 1507 RVA: 0x00004E42 File Offset: 0x00003242
		// (set) Token: 0x060005E4 RID: 1508 RVA: 0x00004E4C File Offset: 0x0000324C
		private TextBox _txtDifTarjeta;
		internal virtual TextBox txtDifTarjeta
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700026E RID: 622
		// (get) Token: 0x060005E5 RID: 1509 RVA: 0x00004E55 File Offset: 0x00003255
		// (set) Token: 0x060005E6 RID: 1510 RVA: 0x00004E5F File Offset: 0x0000325F
		private Label _Label50;
		internal virtual Label Label50
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700026F RID: 623
		// (get) Token: 0x060005E7 RID: 1511 RVA: 0x00004E68 File Offset: 0x00003268
		// (set) Token: 0x060005E8 RID: 1512 RVA: 0x00004E72 File Offset: 0x00003272
		private Panel _Panel4;
		internal virtual Panel Panel4
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000270 RID: 624
		// (get) Token: 0x060005E9 RID: 1513 RVA: 0x00004E7B File Offset: 0x0000327B
		// (set) Token: 0x060005EA RID: 1514 RVA: 0x00004E85 File Offset: 0x00003285
		private Label _Label54;
		internal virtual Label Label54
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000271 RID: 625
		// (get) Token: 0x060005EB RID: 1515 RVA: 0x00004E8E File Offset: 0x0000328E
		// (set) Token: 0x060005EC RID: 1516 RVA: 0x00004E98 File Offset: 0x00003298
		private Panel _Panel11;
		internal virtual Panel Panel11
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000272 RID: 626
		// (get) Token: 0x060005ED RID: 1517 RVA: 0x00004EA1 File Offset: 0x000032A1
		// (set) Token: 0x060005EE RID: 1518 RVA: 0x00004EAB File Offset: 0x000032AB
		private Label _lblfechayhora;
		internal virtual Label lblfechayhora
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000273 RID: 627
		// (get) Token: 0x060005EF RID: 1519 RVA: 0x00004EB4 File Offset: 0x000032B4
		// (set) Token: 0x060005F0 RID: 1520 RVA: 0x00004EBE File Offset: 0x000032BE
		private Panel _Panel7;
		internal virtual Panel Panel7
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000274 RID: 628
		// (get) Token: 0x060005F1 RID: 1521 RVA: 0x00004EC7 File Offset: 0x000032C7
		// (set) Token: 0x060005F2 RID: 1522 RVA: 0x0004C0D8 File Offset: 0x0004A4D8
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

		// Token: 0x17000275 RID: 629
		// (get) Token: 0x060005F3 RID: 1523 RVA: 0x00004ED1 File Offset: 0x000032D1
		// (set) Token: 0x060005F4 RID: 1524 RVA: 0x0004C11C File Offset: 0x0004A51C
		private PictureBox _PictureBox7;
		internal virtual PictureBox PictureBox7
		{
			[CompilerGenerated]
			get
			{
				return this._PictureBox7;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.PictureBox7_Click);
				PictureBox pictureBox = this._PictureBox7;
				if (pictureBox != null)
				{
					pictureBox.Click -= eventHandler;
				}
				this._PictureBox7 = value;
				pictureBox = this._PictureBox7;
				if (pictureBox != null)
				{
					pictureBox.Click += eventHandler;
				}
			}
		}

		// Token: 0x17000276 RID: 630
		// (get) Token: 0x060005F5 RID: 1525 RVA: 0x00004EDB File Offset: 0x000032DB
		// (set) Token: 0x060005F6 RID: 1526 RVA: 0x00004EE5 File Offset: 0x000032E5
		private Label _lblOrdenDeCuentas;
		internal virtual Label lblOrdenDeCuentas
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000277 RID: 631
		// (get) Token: 0x060005F7 RID: 1527 RVA: 0x00004EEE File Offset: 0x000032EE
		// (set) Token: 0x060005F8 RID: 1528 RVA: 0x00004EF8 File Offset: 0x000032F8
		private CheckBox _CheckBoxCuentasCanceladas;
		internal virtual CheckBox CheckBoxCuentasCanceladas
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000278 RID: 632
		// (get) Token: 0x060005F9 RID: 1529 RVA: 0x00004F01 File Offset: 0x00003301
		// (set) Token: 0x060005FA RID: 1530 RVA: 0x00004F0B File Offset: 0x0000330B
		private Panel _Panel10;
		internal virtual Panel Panel10
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000279 RID: 633
		// (get) Token: 0x060005FB RID: 1531 RVA: 0x00004F14 File Offset: 0x00003314
		// (set) Token: 0x060005FC RID: 1532 RVA: 0x00004F1E File Offset: 0x0000331E
		private Label _lblAfectadboreal;
		internal virtual Label lblAfectadboreal
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700027A RID: 634
		// (get) Token: 0x060005FD RID: 1533 RVA: 0x00004F27 File Offset: 0x00003327
		// (set) Token: 0x060005FE RID: 1534 RVA: 0x00004F31 File Offset: 0x00003331
		private Label _lbltipobarrido;
		internal virtual Label lbltipobarrido
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700027B RID: 635
		// (get) Token: 0x060005FF RID: 1535 RVA: 0x00004F3A File Offset: 0x0000333A
		// (set) Token: 0x06000600 RID: 1536 RVA: 0x00004F44 File Offset: 0x00003344
		private Label _lblfecha_btm;
		internal virtual Label lblfecha_btm
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700027C RID: 636
		// (get) Token: 0x06000601 RID: 1537 RVA: 0x00004F4D File Offset: 0x0000334D
		// (set) Token: 0x06000602 RID: 1538 RVA: 0x0004C160 File Offset: 0x0004A560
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

		// Token: 0x1700027D RID: 637
		// (get) Token: 0x06000603 RID: 1539 RVA: 0x00004F57 File Offset: 0x00003357
		// (set) Token: 0x06000604 RID: 1540 RVA: 0x0004C1C0 File Offset: 0x0004A5C0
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

		// Token: 0x1700027E RID: 638
		// (get) Token: 0x06000605 RID: 1541 RVA: 0x00004F61 File Offset: 0x00003361
		// (set) Token: 0x06000606 RID: 1542 RVA: 0x00004F6B File Offset: 0x0000336B
		private Label _Label23;
		internal virtual Label Label23
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700027F RID: 639
		// (get) Token: 0x06000607 RID: 1543 RVA: 0x00004F74 File Offset: 0x00003374
		// (set) Token: 0x06000608 RID: 1544 RVA: 0x00004F7E File Offset: 0x0000337E
		private Label _lblCOdigoUnicoCorte;
		internal virtual Label lblCOdigoUnicoCorte
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000280 RID: 640
		// (get) Token: 0x06000609 RID: 1545 RVA: 0x00004F87 File Offset: 0x00003387
		// (set) Token: 0x0600060A RID: 1546 RVA: 0x0004C204 File Offset: 0x0004A604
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

		// Token: 0x17000281 RID: 641
		// (get) Token: 0x0600060B RID: 1547 RVA: 0x00004F91 File Offset: 0x00003391
		// (set) Token: 0x0600060C RID: 1548 RVA: 0x00004F9B File Offset: 0x0000339B
		private DataGridView _DataGridView1;
		internal virtual DataGridView DataGridView1
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000282 RID: 642
		// (get) Token: 0x0600060D RID: 1549 RVA: 0x00004FA4 File Offset: 0x000033A4
		// (set) Token: 0x0600060E RID: 1550 RVA: 0x00004FAE File Offset: 0x000033AE
		private Panel _Panelvercortes;
		internal virtual Panel Panelvercortes
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000283 RID: 643
		// (get) Token: 0x0600060F RID: 1551 RVA: 0x00004FB7 File Offset: 0x000033B7
		// (set) Token: 0x06000610 RID: 1552 RVA: 0x00004FC1 File Offset: 0x000033C1
		private Panel _Panel18;
		internal virtual Panel Panel18
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000284 RID: 644
		// (get) Token: 0x06000611 RID: 1553 RVA: 0x00004FCA File Offset: 0x000033CA
		// (set) Token: 0x06000612 RID: 1554 RVA: 0x00004FD4 File Offset: 0x000033D4
		private Label _lblPorcentajePublico;
		internal virtual Label lblPorcentajePublico
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000285 RID: 645
		// (get) Token: 0x06000613 RID: 1555 RVA: 0x00004FDD File Offset: 0x000033DD
		// (set) Token: 0x06000614 RID: 1556 RVA: 0x00004FE7 File Offset: 0x000033E7
		private Label _lblDiferenciaPublico;
		internal virtual Label lblDiferenciaPublico
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000286 RID: 646
		// (get) Token: 0x06000615 RID: 1557 RVA: 0x00004FF0 File Offset: 0x000033F0
		// (set) Token: 0x06000616 RID: 1558 RVA: 0x00004FFA File Offset: 0x000033FA
		private PictureBox _PictureBox17;
		internal virtual PictureBox PictureBox17
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000287 RID: 647
		// (get) Token: 0x06000617 RID: 1559 RVA: 0x00005003 File Offset: 0x00003403
		// (set) Token: 0x06000618 RID: 1560 RVA: 0x0000500D File Offset: 0x0000340D
		private Label _lblPorcentajeSinFacturada;
		internal virtual Label lblPorcentajeSinFacturada
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000288 RID: 648
		// (get) Token: 0x06000619 RID: 1561 RVA: 0x00005016 File Offset: 0x00003416
		// (set) Token: 0x0600061A RID: 1562 RVA: 0x00005020 File Offset: 0x00003420
		private Label _lblDiferenciaSinFacturada;
		internal virtual Label lblDiferenciaSinFacturada
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000289 RID: 649
		// (get) Token: 0x0600061B RID: 1563 RVA: 0x00005029 File Offset: 0x00003429
		// (set) Token: 0x0600061C RID: 1564 RVA: 0x00005033 File Offset: 0x00003433
		private PictureBox _PictureBox16;
		internal virtual PictureBox PictureBox16
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700028A RID: 650
		// (get) Token: 0x0600061D RID: 1565 RVA: 0x0000503C File Offset: 0x0000343C
		// (set) Token: 0x0600061E RID: 1566 RVA: 0x00005046 File Offset: 0x00003446
		private Label _lblPorcentajeVentaFacturada;
		internal virtual Label lblPorcentajeVentaFacturada
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700028B RID: 651
		// (get) Token: 0x0600061F RID: 1567 RVA: 0x0000504F File Offset: 0x0000344F
		// (set) Token: 0x06000620 RID: 1568 RVA: 0x00005059 File Offset: 0x00003459
		private Label _lblDiferenciaVentaFacturada;
		internal virtual Label lblDiferenciaVentaFacturada
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700028C RID: 652
		// (get) Token: 0x06000621 RID: 1569 RVA: 0x00005062 File Offset: 0x00003462
		// (set) Token: 0x06000622 RID: 1570 RVA: 0x0000506C File Offset: 0x0000346C
		private PictureBox _PictureBox15;
		internal virtual PictureBox PictureBox15
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700028D RID: 653
		// (get) Token: 0x06000623 RID: 1571 RVA: 0x00005075 File Offset: 0x00003475
		// (set) Token: 0x06000624 RID: 1572 RVA: 0x0000507F File Offset: 0x0000347F
		private Label _lblPorcentajeEFEDeposito;
		internal virtual Label lblPorcentajeEFEDeposito
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700028E RID: 654
		// (get) Token: 0x06000625 RID: 1573 RVA: 0x00005088 File Offset: 0x00003488
		// (set) Token: 0x06000626 RID: 1574 RVA: 0x00005092 File Offset: 0x00003492
		private Label _lblDiferenciaEFEDeposito;
		internal virtual Label lblDiferenciaEFEDeposito
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700028F RID: 655
		// (get) Token: 0x06000627 RID: 1575 RVA: 0x0000509B File Offset: 0x0000349B
		// (set) Token: 0x06000628 RID: 1576 RVA: 0x000050A5 File Offset: 0x000034A5
		private PictureBox _PictureBox14;
		internal virtual PictureBox PictureBox14
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000290 RID: 656
		// (get) Token: 0x06000629 RID: 1577 RVA: 0x000050AE File Offset: 0x000034AE
		// (set) Token: 0x0600062A RID: 1578 RVA: 0x000050B8 File Offset: 0x000034B8
		private Label _lblPorcentajeSaldoFInal;
		internal virtual Label lblPorcentajeSaldoFInal
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000291 RID: 657
		// (get) Token: 0x0600062B RID: 1579 RVA: 0x000050C1 File Offset: 0x000034C1
		// (set) Token: 0x0600062C RID: 1580 RVA: 0x000050CB File Offset: 0x000034CB
		private Label _lblDiferenciaSaldoFInal;
		internal virtual Label lblDiferenciaSaldoFInal
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000292 RID: 658
		// (get) Token: 0x0600062D RID: 1581 RVA: 0x000050D4 File Offset: 0x000034D4
		// (set) Token: 0x0600062E RID: 1582 RVA: 0x000050DE File Offset: 0x000034DE
		private PictureBox _PictureBox13;
		internal virtual PictureBox PictureBox13
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000293 RID: 659
		// (get) Token: 0x0600062F RID: 1583 RVA: 0x000050E7 File Offset: 0x000034E7
		// (set) Token: 0x06000630 RID: 1584 RVA: 0x000050F1 File Offset: 0x000034F1
		private Label _lblPorcentajePropinas;
		internal virtual Label lblPorcentajePropinas
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000294 RID: 660
		// (get) Token: 0x06000631 RID: 1585 RVA: 0x000050FA File Offset: 0x000034FA
		// (set) Token: 0x06000632 RID: 1586 RVA: 0x00005104 File Offset: 0x00003504
		private Label _lblDiferenciaPropinas;
		internal virtual Label lblDiferenciaPropinas
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000295 RID: 661
		// (get) Token: 0x06000633 RID: 1587 RVA: 0x0000510D File Offset: 0x0000350D
		// (set) Token: 0x06000634 RID: 1588 RVA: 0x00005117 File Offset: 0x00003517
		private PictureBox _PictureBox12;
		internal virtual PictureBox PictureBox12
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000296 RID: 662
		// (get) Token: 0x06000635 RID: 1589 RVA: 0x00005120 File Offset: 0x00003520
		// (set) Token: 0x06000636 RID: 1590 RVA: 0x0000512A File Offset: 0x0000352A
		private Label _lblPorcentajeRetiros;
		internal virtual Label lblPorcentajeRetiros
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000297 RID: 663
		// (get) Token: 0x06000637 RID: 1591 RVA: 0x00005133 File Offset: 0x00003533
		// (set) Token: 0x06000638 RID: 1592 RVA: 0x0000513D File Offset: 0x0000353D
		private Label _lblDiferenciaRetiros;
		internal virtual Label lblDiferenciaRetiros
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000298 RID: 664
		// (get) Token: 0x06000639 RID: 1593 RVA: 0x00005146 File Offset: 0x00003546
		// (set) Token: 0x0600063A RID: 1594 RVA: 0x00005150 File Offset: 0x00003550
		private PictureBox _PictureBox11;
		internal virtual PictureBox PictureBox11
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000299 RID: 665
		// (get) Token: 0x0600063B RID: 1595 RVA: 0x00005159 File Offset: 0x00003559
		// (set) Token: 0x0600063C RID: 1596 RVA: 0x00005163 File Offset: 0x00003563
		private Label _lblPorcentajeDepositos;
		internal virtual Label lblPorcentajeDepositos
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700029A RID: 666
		// (get) Token: 0x0600063D RID: 1597 RVA: 0x0000516C File Offset: 0x0000356C
		// (set) Token: 0x0600063E RID: 1598 RVA: 0x00005176 File Offset: 0x00003576
		private Label _lblDiferenciaDepositos;
		internal virtual Label lblDiferenciaDepositos
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700029B RID: 667
		// (get) Token: 0x0600063F RID: 1599 RVA: 0x0000517F File Offset: 0x0000357F
		// (set) Token: 0x06000640 RID: 1600 RVA: 0x00005189 File Offset: 0x00003589
		private PictureBox _PictureBox10;
		internal virtual PictureBox PictureBox10
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700029C RID: 668
		// (get) Token: 0x06000641 RID: 1601 RVA: 0x00005192 File Offset: 0x00003592
		// (set) Token: 0x06000642 RID: 1602 RVA: 0x0000519C File Offset: 0x0000359C
		private Label _lblPorcentajeOtros;
		internal virtual Label lblPorcentajeOtros
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700029D RID: 669
		// (get) Token: 0x06000643 RID: 1603 RVA: 0x000051A5 File Offset: 0x000035A5
		// (set) Token: 0x06000644 RID: 1604 RVA: 0x000051AF File Offset: 0x000035AF
		private Label _lblDiferenciaOtros;
		internal virtual Label lblDiferenciaOtros
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700029E RID: 670
		// (get) Token: 0x06000645 RID: 1605 RVA: 0x000051B8 File Offset: 0x000035B8
		// (set) Token: 0x06000646 RID: 1606 RVA: 0x000051C2 File Offset: 0x000035C2
		private PictureBox _PictureBox3;
		internal virtual PictureBox PictureBox3
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700029F RID: 671
		// (get) Token: 0x06000647 RID: 1607 RVA: 0x000051CB File Offset: 0x000035CB
		// (set) Token: 0x06000648 RID: 1608 RVA: 0x000051D5 File Offset: 0x000035D5
		private Label _lblPorcentajeVales;
		internal virtual Label lblPorcentajeVales
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170002A0 RID: 672
		// (get) Token: 0x06000649 RID: 1609 RVA: 0x000051DE File Offset: 0x000035DE
		// (set) Token: 0x0600064A RID: 1610 RVA: 0x000051E8 File Offset: 0x000035E8
		private Label _lblDiferenciaVales;
		internal virtual Label lblDiferenciaVales
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170002A1 RID: 673
		// (get) Token: 0x0600064B RID: 1611 RVA: 0x000051F1 File Offset: 0x000035F1
		// (set) Token: 0x0600064C RID: 1612 RVA: 0x000051FB File Offset: 0x000035FB
		private PictureBox _PictureBox18;
		internal virtual PictureBox PictureBox18
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170002A2 RID: 674
		// (get) Token: 0x0600064D RID: 1613 RVA: 0x00005204 File Offset: 0x00003604
		// (set) Token: 0x0600064E RID: 1614 RVA: 0x0000520E File Offset: 0x0000360E
		private Label _lblPorcentajeTarjeta;
		internal virtual Label lblPorcentajeTarjeta
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170002A3 RID: 675
		// (get) Token: 0x0600064F RID: 1615 RVA: 0x00005217 File Offset: 0x00003617
		// (set) Token: 0x06000650 RID: 1616 RVA: 0x00005221 File Offset: 0x00003621
		private Label _lblDiferenciaTarjeta;
		internal virtual Label lblDiferenciaTarjeta
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170002A4 RID: 676
		// (get) Token: 0x06000651 RID: 1617 RVA: 0x0000522A File Offset: 0x0000362A
		// (set) Token: 0x06000652 RID: 1618 RVA: 0x00005234 File Offset: 0x00003634
		private PictureBox _PictureBox19;
		internal virtual PictureBox PictureBox19
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170002A5 RID: 677
		// (get) Token: 0x06000653 RID: 1619 RVA: 0x0000523D File Offset: 0x0000363D
		// (set) Token: 0x06000654 RID: 1620 RVA: 0x00005247 File Offset: 0x00003647
		private Label _lblPorcentajeEfectivo;
		internal virtual Label lblPorcentajeEfectivo
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170002A6 RID: 678
		// (get) Token: 0x06000655 RID: 1621 RVA: 0x00005250 File Offset: 0x00003650
		// (set) Token: 0x06000656 RID: 1622 RVA: 0x0000525A File Offset: 0x0000365A
		private Label _lblDiferenciaEfectivo;
		internal virtual Label lblDiferenciaEfectivo
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170002A7 RID: 679
		// (get) Token: 0x06000657 RID: 1623 RVA: 0x00005263 File Offset: 0x00003663
		// (set) Token: 0x06000658 RID: 1624 RVA: 0x0000526D File Offset: 0x0000366D
		private PictureBox _PictureBox20;
		internal virtual PictureBox PictureBox20
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170002A8 RID: 680
		// (get) Token: 0x06000659 RID: 1625 RVA: 0x00005276 File Offset: 0x00003676
		// (set) Token: 0x0600065A RID: 1626 RVA: 0x00005280 File Offset: 0x00003680
		private PictureBox _PictureBox21;
		internal virtual PictureBox PictureBox21
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170002A9 RID: 681
		// (get) Token: 0x0600065B RID: 1627 RVA: 0x00005289 File Offset: 0x00003689
		// (set) Token: 0x0600065C RID: 1628 RVA: 0x00005293 File Offset: 0x00003693
		private Label _lblFondoPorcentaje;
		internal virtual Label lblFondoPorcentaje
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170002AA RID: 682
		// (get) Token: 0x0600065D RID: 1629 RVA: 0x0000529C File Offset: 0x0000369C
		// (set) Token: 0x0600065E RID: 1630 RVA: 0x000052A6 File Offset: 0x000036A6
		private Label _lblFondoInicialDiferencia;
		internal virtual Label lblFondoInicialDiferencia
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170002AB RID: 683
		// (get) Token: 0x0600065F RID: 1631 RVA: 0x000052AF File Offset: 0x000036AF
		// (set) Token: 0x06000660 RID: 1632 RVA: 0x000052B9 File Offset: 0x000036B9
		private Panel _Panel19;
		internal virtual Panel Panel19
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170002AC RID: 684
		// (get) Token: 0x06000661 RID: 1633 RVA: 0x000052C2 File Offset: 0x000036C2
		// (set) Token: 0x06000662 RID: 1634 RVA: 0x000052CC File Offset: 0x000036CC
		private Label _Label63;
		internal virtual Label Label63
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170002AD RID: 685
		// (get) Token: 0x06000663 RID: 1635 RVA: 0x000052D5 File Offset: 0x000036D5
		// (set) Token: 0x06000664 RID: 1636 RVA: 0x000052DF File Offset: 0x000036DF
		private Label _Label77;
		internal virtual Label Label77
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170002AE RID: 686
		// (get) Token: 0x06000665 RID: 1637 RVA: 0x000052E8 File Offset: 0x000036E8
		// (set) Token: 0x06000666 RID: 1638 RVA: 0x000052F2 File Offset: 0x000036F2
		private Label _Label78;
		internal virtual Label Label78
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170002AF RID: 687
		// (get) Token: 0x06000667 RID: 1639 RVA: 0x000052FB File Offset: 0x000036FB
		// (set) Token: 0x06000668 RID: 1640 RVA: 0x00005305 File Offset: 0x00003705
		private Panel _Panel20;
		internal virtual Panel Panel20
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170002B0 RID: 688
		// (get) Token: 0x06000669 RID: 1641 RVA: 0x0000530E File Offset: 0x0000370E
		// (set) Token: 0x0600066A RID: 1642 RVA: 0x00005318 File Offset: 0x00003718
		private Label _Label39;
		internal virtual Label Label39
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170002B1 RID: 689
		// (get) Token: 0x0600066B RID: 1643 RVA: 0x00005321 File Offset: 0x00003721
		// (set) Token: 0x0600066C RID: 1644 RVA: 0x0000532B File Offset: 0x0000372B
		private Label _Label49;
		internal virtual Label Label49
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170002B2 RID: 690
		// (get) Token: 0x0600066D RID: 1645 RVA: 0x00005334 File Offset: 0x00003734
		// (set) Token: 0x0600066E RID: 1646 RVA: 0x0004C248 File Offset: 0x0004A648
		private PictureBox _PictureBox22;
		internal virtual PictureBox PictureBox22
		{
			[CompilerGenerated]
			get
			{
				return this._PictureBox22;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.PictureBox22_Click);
				PictureBox pictureBox = this._PictureBox22;
				if (pictureBox != null)
				{
					pictureBox.Click -= eventHandler;
				}
				this._PictureBox22 = value;
				pictureBox = this._PictureBox22;
				if (pictureBox != null)
				{
					pictureBox.Click += eventHandler;
				}
			}
		}

		// Token: 0x170002B3 RID: 691
		// (get) Token: 0x0600066F RID: 1647 RVA: 0x0000533E File Offset: 0x0000373E
		// (set) Token: 0x06000670 RID: 1648 RVA: 0x00005348 File Offset: 0x00003748
		private Label _lblfacturapubnew;
		internal virtual Label lblfacturapubnew
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170002B4 RID: 692
		// (get) Token: 0x06000671 RID: 1649 RVA: 0x00005351 File Offset: 0x00003751
		// (set) Token: 0x06000672 RID: 1650 RVA: 0x0000535B File Offset: 0x0000375B
		private Label _Label48;
		internal virtual Label Label48
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170002B5 RID: 693
		// (get) Token: 0x06000673 RID: 1651 RVA: 0x00005364 File Offset: 0x00003764
		// (set) Token: 0x06000674 RID: 1652 RVA: 0x0000536E File Offset: 0x0000376E
		private Label _lblventasinfacturarnew;
		internal virtual Label lblventasinfacturarnew
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170002B6 RID: 694
		// (get) Token: 0x06000675 RID: 1653 RVA: 0x00005377 File Offset: 0x00003777
		// (set) Token: 0x06000676 RID: 1654 RVA: 0x00005381 File Offset: 0x00003781
		private Label _Label47;
		internal virtual Label Label47
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170002B7 RID: 695
		// (get) Token: 0x06000677 RID: 1655 RVA: 0x0000538A File Offset: 0x0000378A
		// (set) Token: 0x06000678 RID: 1656 RVA: 0x00005394 File Offset: 0x00003794
		private Label _lblventafacturanew;
		internal virtual Label lblventafacturanew
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170002B8 RID: 696
		// (get) Token: 0x06000679 RID: 1657 RVA: 0x0000539D File Offset: 0x0000379D
		// (set) Token: 0x0600067A RID: 1658 RVA: 0x000053A7 File Offset: 0x000037A7
		private Label _Label46;
		internal virtual Label Label46
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170002B9 RID: 697
		// (get) Token: 0x0600067B RID: 1659 RVA: 0x000053B0 File Offset: 0x000037B0
		// (set) Token: 0x0600067C RID: 1660 RVA: 0x000053BA File Offset: 0x000037BA
		private Label _Label60;
		internal virtual Label Label60
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170002BA RID: 698
		// (get) Token: 0x0600067D RID: 1661 RVA: 0x000053C3 File Offset: 0x000037C3
		// (set) Token: 0x0600067E RID: 1662 RVA: 0x000053CD File Offset: 0x000037CD
		private Label _Label45;
		internal virtual Label Label45
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170002BB RID: 699
		// (get) Token: 0x0600067F RID: 1663 RVA: 0x000053D6 File Offset: 0x000037D6
		// (set) Token: 0x06000680 RID: 1664 RVA: 0x000053E0 File Offset: 0x000037E0
		private Label _Label61;
		internal virtual Label Label61
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170002BC RID: 700
		// (get) Token: 0x06000681 RID: 1665 RVA: 0x000053E9 File Offset: 0x000037E9
		// (set) Token: 0x06000682 RID: 1666 RVA: 0x000053F3 File Offset: 0x000037F3
		private Label _Label44;
		internal virtual Label Label44
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170002BD RID: 701
		// (get) Token: 0x06000683 RID: 1667 RVA: 0x000053FC File Offset: 0x000037FC
		// (set) Token: 0x06000684 RID: 1668 RVA: 0x00005406 File Offset: 0x00003806
		private Label _Label62;
		internal virtual Label Label62
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170002BE RID: 702
		// (get) Token: 0x06000685 RID: 1669 RVA: 0x0000540F File Offset: 0x0000380F
		// (set) Token: 0x06000686 RID: 1670 RVA: 0x00005419 File Offset: 0x00003819
		private Label _Label43;
		internal virtual Label Label43
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170002BF RID: 703
		// (get) Token: 0x06000687 RID: 1671 RVA: 0x00005422 File Offset: 0x00003822
		// (set) Token: 0x06000688 RID: 1672 RVA: 0x0000542C File Offset: 0x0000382C
		private Label _Label42;
		internal virtual Label Label42
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170002C0 RID: 704
		// (get) Token: 0x06000689 RID: 1673 RVA: 0x00005435 File Offset: 0x00003835
		// (set) Token: 0x0600068A RID: 1674 RVA: 0x0000543F File Offset: 0x0000383F
		private Label _Label40;
		internal virtual Label Label40
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170002C1 RID: 705
		// (get) Token: 0x0600068B RID: 1675 RVA: 0x00005448 File Offset: 0x00003848
		// (set) Token: 0x0600068C RID: 1676 RVA: 0x00005452 File Offset: 0x00003852
		private Label _Label41;
		internal virtual Label Label41
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170002C2 RID: 706
		// (get) Token: 0x0600068D RID: 1677 RVA: 0x0000545B File Offset: 0x0000385B
		// (set) Token: 0x0600068E RID: 1678 RVA: 0x00005465 File Offset: 0x00003865
		private Label _lblfondoinicialnuevo;
		internal virtual Label lblfondoinicialnuevo
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170002C3 RID: 707
		// (get) Token: 0x0600068F RID: 1679 RVA: 0x0000546E File Offset: 0x0000386E
		// (set) Token: 0x06000690 RID: 1680 RVA: 0x00005478 File Offset: 0x00003878
		private Label _lblEfectivonuevocorte;
		internal virtual Label lblEfectivonuevocorte
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170002C4 RID: 708
		// (get) Token: 0x06000691 RID: 1681 RVA: 0x00005481 File Offset: 0x00003881
		// (set) Token: 0x06000692 RID: 1682 RVA: 0x0000548B File Offset: 0x0000388B
		private Label _lblcorteefectivonuevo;
		internal virtual Label lblcorteefectivonuevo
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170002C5 RID: 709
		// (get) Token: 0x06000693 RID: 1683 RVA: 0x00005494 File Offset: 0x00003894
		// (set) Token: 0x06000694 RID: 1684 RVA: 0x0000549E File Offset: 0x0000389E
		private Label _lblsaldofinarlcortenuevo;
		internal virtual Label lblsaldofinarlcortenuevo
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170002C6 RID: 710
		// (get) Token: 0x06000695 RID: 1685 RVA: 0x000054A7 File Offset: 0x000038A7
		// (set) Token: 0x06000696 RID: 1686 RVA: 0x000054B1 File Offset: 0x000038B1
		private Label _lblcortetarjetanuevo;
		internal virtual Label lblcortetarjetanuevo
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170002C7 RID: 711
		// (get) Token: 0x06000697 RID: 1687 RVA: 0x000054BA File Offset: 0x000038BA
		// (set) Token: 0x06000698 RID: 1688 RVA: 0x000054C4 File Offset: 0x000038C4
		private Label _lblpropinascortenuevo;
		internal virtual Label lblpropinascortenuevo
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170002C8 RID: 712
		// (get) Token: 0x06000699 RID: 1689 RVA: 0x000054CD File Offset: 0x000038CD
		// (set) Token: 0x0600069A RID: 1690 RVA: 0x000054D7 File Offset: 0x000038D7
		private Label _lblcortenuevovales;
		internal virtual Label lblcortenuevovales
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170002C9 RID: 713
		// (get) Token: 0x0600069B RID: 1691 RVA: 0x000054E0 File Offset: 0x000038E0
		// (set) Token: 0x0600069C RID: 1692 RVA: 0x000054EA File Offset: 0x000038EA
		private Label _lblcortenuevoretiros;
		internal virtual Label lblcortenuevoretiros
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170002CA RID: 714
		// (get) Token: 0x0600069D RID: 1693 RVA: 0x000054F3 File Offset: 0x000038F3
		// (set) Token: 0x0600069E RID: 1694 RVA: 0x000054FD File Offset: 0x000038FD
		private Label _lblcortenuevotros;
		internal virtual Label lblcortenuevotros
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170002CB RID: 715
		// (get) Token: 0x0600069F RID: 1695 RVA: 0x00005506 File Offset: 0x00003906
		// (set) Token: 0x060006A0 RID: 1696 RVA: 0x00005510 File Offset: 0x00003910
		private Label _lblcortenuevodepositos;
		internal virtual Label lblcortenuevodepositos
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170002CC RID: 716
		// (get) Token: 0x060006A1 RID: 1697 RVA: 0x00005519 File Offset: 0x00003919
		// (set) Token: 0x060006A2 RID: 1698 RVA: 0x00005523 File Offset: 0x00003923
		private Label _Label52;
		internal virtual Label Label52
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170002CD RID: 717
		// (get) Token: 0x060006A3 RID: 1699 RVA: 0x0000552C File Offset: 0x0000392C
		// (set) Token: 0x060006A4 RID: 1700 RVA: 0x00005536 File Offset: 0x00003936
		private Label _Label28;
		internal virtual Label Label28
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170002CE RID: 718
		// (get) Token: 0x060006A5 RID: 1701 RVA: 0x0000553F File Offset: 0x0000393F
		// (set) Token: 0x060006A6 RID: 1702 RVA: 0x00005549 File Offset: 0x00003949
		private Panel _Panel21;
		internal virtual Panel Panel21
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170002CF RID: 719
		// (get) Token: 0x060006A7 RID: 1703 RVA: 0x00005552 File Offset: 0x00003952
		// (set) Token: 0x060006A8 RID: 1704 RVA: 0x0000555C File Offset: 0x0000395C
		private Label _Label29;
		internal virtual Label Label29
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170002D0 RID: 720
		// (get) Token: 0x060006A9 RID: 1705 RVA: 0x00005565 File Offset: 0x00003965
		// (set) Token: 0x060006AA RID: 1706 RVA: 0x0000556F File Offset: 0x0000396F
		private Label _Label30;
		internal virtual Label Label30
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170002D1 RID: 721
		// (get) Token: 0x060006AB RID: 1707 RVA: 0x00005578 File Offset: 0x00003978
		// (set) Token: 0x060006AC RID: 1708 RVA: 0x00005582 File Offset: 0x00003982
		private Label _Label31;
		internal virtual Label Label31
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170002D2 RID: 722
		// (get) Token: 0x060006AD RID: 1709 RVA: 0x0000558B File Offset: 0x0000398B
		// (set) Token: 0x060006AE RID: 1710 RVA: 0x00005595 File Offset: 0x00003995
		private Label _Label32;
		internal virtual Label Label32
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170002D3 RID: 723
		// (get) Token: 0x060006AF RID: 1711 RVA: 0x0000559E File Offset: 0x0000399E
		// (set) Token: 0x060006B0 RID: 1712 RVA: 0x000055A8 File Offset: 0x000039A8
		private Label _Label33;
		internal virtual Label Label33
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170002D4 RID: 724
		// (get) Token: 0x060006B1 RID: 1713 RVA: 0x000055B1 File Offset: 0x000039B1
		// (set) Token: 0x060006B2 RID: 1714 RVA: 0x000055BB File Offset: 0x000039BB
		private Label _lblfacturapub;
		internal virtual Label lblfacturapub
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170002D5 RID: 725
		// (get) Token: 0x060006B3 RID: 1715 RVA: 0x000055C4 File Offset: 0x000039C4
		// (set) Token: 0x060006B4 RID: 1716 RVA: 0x000055CE File Offset: 0x000039CE
		private Label _Label34;
		internal virtual Label Label34
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170002D6 RID: 726
		// (get) Token: 0x060006B5 RID: 1717 RVA: 0x000055D7 File Offset: 0x000039D7
		// (set) Token: 0x060006B6 RID: 1718 RVA: 0x000055E1 File Offset: 0x000039E1
		private Label _lblventasinfacturarcorte;
		internal virtual Label lblventasinfacturarcorte
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170002D7 RID: 727
		// (get) Token: 0x060006B7 RID: 1719 RVA: 0x000055EA File Offset: 0x000039EA
		// (set) Token: 0x060006B8 RID: 1720 RVA: 0x000055F4 File Offset: 0x000039F4
		private Label _Label35;
		internal virtual Label Label35
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170002D8 RID: 728
		// (get) Token: 0x060006B9 RID: 1721 RVA: 0x000055FD File Offset: 0x000039FD
		// (set) Token: 0x060006BA RID: 1722 RVA: 0x00005607 File Offset: 0x00003A07
		private Label _lblventaFacturada;
		internal virtual Label lblventaFacturada
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170002D9 RID: 729
		// (get) Token: 0x060006BB RID: 1723 RVA: 0x00005610 File Offset: 0x00003A10
		// (set) Token: 0x060006BC RID: 1724 RVA: 0x0000561A File Offset: 0x00003A1A
		private Label _Label36;
		internal virtual Label Label36
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170002DA RID: 730
		// (get) Token: 0x060006BD RID: 1725 RVA: 0x00005623 File Offset: 0x00003A23
		// (set) Token: 0x060006BE RID: 1726 RVA: 0x0000562D File Offset: 0x00003A2D
		private Label _Label37;
		internal virtual Label Label37
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170002DB RID: 731
		// (get) Token: 0x060006BF RID: 1727 RVA: 0x00005636 File Offset: 0x00003A36
		// (set) Token: 0x060006C0 RID: 1728 RVA: 0x00005640 File Offset: 0x00003A40
		private Label _Label38;
		internal virtual Label Label38
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170002DC RID: 732
		// (get) Token: 0x060006C1 RID: 1729 RVA: 0x00005649 File Offset: 0x00003A49
		// (set) Token: 0x060006C2 RID: 1730 RVA: 0x00005653 File Offset: 0x00003A53
		private Label _Label51;
		internal virtual Label Label51
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170002DD RID: 733
		// (get) Token: 0x060006C3 RID: 1731 RVA: 0x0000565C File Offset: 0x00003A5C
		// (set) Token: 0x060006C4 RID: 1732 RVA: 0x00005666 File Offset: 0x00003A66
		private Label _Label53;
		internal virtual Label Label53
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170002DE RID: 734
		// (get) Token: 0x060006C5 RID: 1733 RVA: 0x0000566F File Offset: 0x00003A6F
		// (set) Token: 0x060006C6 RID: 1734 RVA: 0x00005679 File Offset: 0x00003A79
		private Label _lblcortetarjetaanterior;
		internal virtual Label lblcortetarjetaanterior
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170002DF RID: 735
		// (get) Token: 0x060006C7 RID: 1735 RVA: 0x00005682 File Offset: 0x00003A82
		// (set) Token: 0x060006C8 RID: 1736 RVA: 0x0000568C File Offset: 0x00003A8C
		private Label _Label58;
		internal virtual Label Label58
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170002E0 RID: 736
		// (get) Token: 0x060006C9 RID: 1737 RVA: 0x00005695 File Offset: 0x00003A95
		// (set) Token: 0x060006CA RID: 1738 RVA: 0x0000569F File Offset: 0x00003A9F
		private Label _lblcorteefectivoanterior;
		internal virtual Label lblcorteefectivoanterior
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170002E1 RID: 737
		// (get) Token: 0x060006CB RID: 1739 RVA: 0x000056A8 File Offset: 0x00003AA8
		// (set) Token: 0x060006CC RID: 1740 RVA: 0x000056B2 File Offset: 0x00003AB2
		private Label _Label64;
		internal virtual Label Label64
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170002E2 RID: 738
		// (get) Token: 0x060006CD RID: 1741 RVA: 0x000056BB File Offset: 0x00003ABB
		// (set) Token: 0x060006CE RID: 1742 RVA: 0x000056C5 File Offset: 0x00003AC5
		private Label _lblcorteanteriorvales;
		internal virtual Label lblcorteanteriorvales
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170002E3 RID: 739
		// (get) Token: 0x060006CF RID: 1743 RVA: 0x000056CE File Offset: 0x00003ACE
		// (set) Token: 0x060006D0 RID: 1744 RVA: 0x000056D8 File Offset: 0x00003AD8
		private Label _lblcorteanteriorotros;
		internal virtual Label lblcorteanteriorotros
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170002E4 RID: 740
		// (get) Token: 0x060006D1 RID: 1745 RVA: 0x000056E1 File Offset: 0x00003AE1
		// (set) Token: 0x060006D2 RID: 1746 RVA: 0x000056EB File Offset: 0x00003AEB
		private Label _lblcorteanteriordepositosenefectivo;
		internal virtual Label lblcorteanteriordepositosenefectivo
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170002E5 RID: 741
		// (get) Token: 0x060006D3 RID: 1747 RVA: 0x000056F4 File Offset: 0x00003AF4
		// (set) Token: 0x060006D4 RID: 1748 RVA: 0x000056FE File Offset: 0x00003AFE
		private Label _lblcorteanteriorretirosefectivo;
		internal virtual Label lblcorteanteriorretirosefectivo
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170002E6 RID: 742
		// (get) Token: 0x060006D5 RID: 1749 RVA: 0x00005707 File Offset: 0x00003B07
		// (set) Token: 0x060006D6 RID: 1750 RVA: 0x00005711 File Offset: 0x00003B11
		private Label _lblcorteanteriorpropinas;
		internal virtual Label lblcorteanteriorpropinas
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170002E7 RID: 743
		// (get) Token: 0x060006D7 RID: 1751 RVA: 0x0000571A File Offset: 0x00003B1A
		// (set) Token: 0x060006D8 RID: 1752 RVA: 0x00005724 File Offset: 0x00003B24
		private Label _lblcorteanteriorsaldo;
		internal virtual Label lblcorteanteriorsaldo
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170002E8 RID: 744
		// (get) Token: 0x060006D9 RID: 1753 RVA: 0x0000572D File Offset: 0x00003B2D
		// (set) Token: 0x060006DA RID: 1754 RVA: 0x00005737 File Offset: 0x00003B37
		private Label _lblcorteanteriorefectivofinal;
		internal virtual Label lblcorteanteriorefectivofinal
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170002E9 RID: 745
		// (get) Token: 0x060006DB RID: 1755 RVA: 0x00005740 File Offset: 0x00003B40
		// (set) Token: 0x060006DC RID: 1756 RVA: 0x0000574A File Offset: 0x00003B4A
		private Label _lblcortefondoinicialanterior;
		internal virtual Label lblcortefondoinicialanterior
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170002EA RID: 746
		// (get) Token: 0x060006DD RID: 1757 RVA: 0x00005753 File Offset: 0x00003B53
		// (set) Token: 0x060006DE RID: 1758 RVA: 0x0000575D File Offset: 0x00003B5D
		private Label _Label65;
		internal virtual Label Label65
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170002EB RID: 747
		// (get) Token: 0x060006DF RID: 1759 RVA: 0x00005766 File Offset: 0x00003B66
		// (set) Token: 0x060006E0 RID: 1760 RVA: 0x00005770 File Offset: 0x00003B70
		private Label _Label69;
		internal virtual Label Label69
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170002EC RID: 748
		// (get) Token: 0x060006E1 RID: 1761 RVA: 0x00005779 File Offset: 0x00003B79
		// (set) Token: 0x060006E2 RID: 1762 RVA: 0x00005783 File Offset: 0x00003B83
		private Label _Label55;
		internal virtual Label Label55
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170002ED RID: 749
		// (get) Token: 0x060006E3 RID: 1763 RVA: 0x0000578C File Offset: 0x00003B8C
		// (set) Token: 0x060006E4 RID: 1764 RVA: 0x00005796 File Offset: 0x00003B96
		private Label _lblTipoArchivo;
		internal virtual Label lblTipoArchivo
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x060006E5 RID: 1765 RVA: 0x0004C28C File Offset: 0x0004A68C
		private void frmEliminarProducto_Load(object sender, EventArgs e)
		{
			this.Panelvercortes.Visible = false;
			this.btnCorteZ.Enabled = false;
			this.DoubleBufferedASD(this.dgvNotas, true);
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
			text = "Select a from H";
			sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
			bool hasRows = sqlDataReader.HasRows;
			if (hasRows)
			{
				while (sqlDataReader.Read())
				{
					string text3 = Conversions.ToString(sqlDataReader[0]);
					bool flag2 = (Operators.CompareString(text3, "0", false) != 0) & (Operators.CompareString(text3, "", false) != 0);
					if (flag2)
					{
						this.habilitaControles(false);
						this.iniciaGridFolio();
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
						this.Button2.Enabled = false;
						this.ActulizarORden();
						this.cmbAnio.Enabled = true;
					}
					else
					{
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
						this.cmbAnio.Enabled = false;
						this.dgvNotas.Enabled = false;
						this.txtVales.Visible = false;
						this.txtVentasOtros.Visible = false;
						this.txtVentaTarjeta.Visible = false;
						this.txtventasinfacturar.Visible = false;
						this.lblventaenotros.Visible = false;
						this.lblVentaentarjeta.Visible = false;
						this.lblventaenVales.Visible = false;
						this.lblVentaSinFacturar.Visible = false;
						this.txtdifotros.Visible = false;
						this.txtDifTarjeta.Visible = false;
						this.txtdifvales.Visible = false;
						this.lbldifotros.Visible = false;
						this.lbldifTarjeta.Visible = false;
						this.lbldifvales.Visible = false;
						this.Button2.Enabled = false;
						this.ActulizarORden();
						Interaction.MsgBox("No puedes utilizar esta funcion necesitas asignar un producto , Ve a Configuracion >> Asignar Producto!", MsgBoxStyle.OkOnly, null);
					}
				}
			}
			sqlDataReader.Close();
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
		}

		// Token: 0x060006E6 RID: 1766 RVA: 0x0004C89C File Offset: 0x0004AC9C
		public void ActulizarORden()
		{
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			string text = "Select ac from H";
			SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
			bool flag = sqlDataReader.Read();
			if (flag)
			{
				string text2 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
				bool flag2 = Conversions.ToDouble(text2) == 0.0;
				if (flag2)
				{
					this.lblOrdenDeCuentas.Text = "Orden de Cuentas Continuo";
				}
				bool flag3 = Conversions.ToDouble(text2) == 1.0;
				if (flag3)
				{
					this.lblOrdenDeCuentas.Text = "Orden de Cuentas Aleatorio";
				}
			}
		}

		// Token: 0x060006E7 RID: 1767 RVA: 0x0004C93C File Offset: 0x0004AD3C
		private void iniciaGridFolio()
		{
			DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn = new DataGridViewCheckBoxColumn();
			this.dgvNotas.Rows.Clear();
			this.dgvNotas.ColumnCount = 18;
			this.dgvNotas.Columns[0].Name = "id_nota";
			this.dgvNotas.Columns[0].Visible = false;
			this.dgvNotas.Columns[0].ReadOnly = true;
			this.dgvNotas.Columns[1].Name = "Serie";
			this.dgvNotas.Columns[1].Width = 50;
			this.dgvNotas.Columns[1].ReadOnly = true;
			this.dgvNotas.Columns[2].Name = "Folio Cuenta";
			this.dgvNotas.Columns[2].Width = 70;
			this.dgvNotas.Columns[2].ReadOnly = true;
			this.dgvNotas.Columns[3].Name = "Folio Nota Consumo";
			this.dgvNotas.Columns[3].Width = 70;
			this.dgvNotas.Columns[3].ReadOnly = true;
			this.dgvNotas.Columns[4].Name = "Mesa";
			this.dgvNotas.Columns[4].Width = 70;
			this.dgvNotas.Columns[4].ReadOnly = true;
			this.dgvNotas.Columns[5].Name = "Fecha";
			this.dgvNotas.Columns[5].Width = 170;
			this.dgvNotas.Columns[5].ReadOnly = true;
			this.dgvNotas.Columns[6].Name = "Cancel.";
			this.dgvNotas.Columns[6].Width = 50;
			this.dgvNotas.Columns[6].ReadOnly = true;
			this.dgvNotas.Columns[7].Name = "Facturado";
			this.dgvNotas.Columns[7].Width = 70;
			this.dgvNotas.Columns[7].ReadOnly = true;
			this.dgvNotas.Columns[8].Name = "Descto %";
			this.dgvNotas.Columns[8].Width = 60;
			this.dgvNotas.Columns[8].ReadOnly = true;
			this.dgvNotas.Columns[9].Name = "Total Original";
			this.dgvNotas.Columns[9].Width = 80;
			this.dgvNotas.Columns[9].ReadOnly = true;
			this.dgvNotas.Columns[10].Name = "Prod. Eliminados";
			this.dgvNotas.Columns[10].Width = 80;
			this.dgvNotas.Columns[10].ReadOnly = true;
			this.dgvNotas.Columns[11].Name = "Total con Prod. Eliminados";
			this.dgvNotas.Columns[11].Width = 80;
			this.dgvNotas.Columns[11].ReadOnly = true;
			this.dgvNotas.Columns[12].Name = "Efectivo";
			this.dgvNotas.Columns[12].Width = 80;
			this.dgvNotas.Columns[12].ReadOnly = true;
			this.dgvNotas.Columns[13].Name = "Tarjeta";
			this.dgvNotas.Columns[13].Width = 80;
			this.dgvNotas.Columns[13].ReadOnly = true;
			this.dgvNotas.Columns[14].Name = "Vales";
			this.dgvNotas.Columns[14].Width = 80;
			this.dgvNotas.Columns[14].ReadOnly = true;
			this.dgvNotas.Columns[15].Name = "Otros";
			this.dgvNotas.Columns[15].Width = 80;
			this.dgvNotas.Columns[15].ReadOnly = true;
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

		// Token: 0x060006E8 RID: 1768 RVA: 0x0004CF20 File Offset: 0x0004B320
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
			this.cmbxTipo.Items.Add("Reemplazar 1 Producto");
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

		// Token: 0x060006E9 RID: 1769 RVA: 0x0004D09C File Offset: 0x0004B49C
		private void btnVistaPrevia_Click(object sender, EventArgs e)
		{
			this.progBar.Value = 0;
			this.btnCorteZ.Enabled = true;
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
							sqlDataReader.Close();
						}
					}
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

		// Token: 0x060006EA RID: 1770 RVA: 0x00010F50 File Offset: 0x0000F350
		public void DoubleBufferedASD(DataGridView dgv, bool setting)
		{
			Type type = dgv.GetType();
			PropertyInfo property = type.GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic);
			property.SetValue(dgv, setting, null);
		}

		// Token: 0x060006EB RID: 1771 RVA: 0x0004DB30 File Offset: 0x0004BF30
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
			string text3 = this.cmbxSerie.Text;
			bool flag2 = Operators.CompareString(this.lblTipoArchivo.Text, "ARCHIVO REAL", false) == 0;
			bool flag11 = default(bool);
			double num11 = default(double);
			double num12 = default(double);
			double num13 = default(double);
			double num14 = default(double);
			double num16 = default(double);
			double num17 = default(double);
			double num19 = default(double);
			double num20 = default(double);
			double num21 = default(double);
			double num22 = default(double);
			double num23 = default(double);
			double num24 = default(double);
			double num25 = default(double);
			double num26 = default(double);
			double num28 = default(double);
			if (flag2)
			{
				string text4 = "SELECT ac FROM H";
				SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text4);
				bool flag3 = sqlDataReader.Read();
				if (flag3)
				{
					string text5 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
					bool flag4 = Operators.CompareString(text5, "1", false) == 0;
					if (flag4)
					{
						bool flag5 = Operators.CompareString(text3, "Todas", false) == 0;
						if (flag5)
						{
							text4 = "SELECT c from H";
							sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text4);
							bool flag6 = sqlDataReader.Read();
							if (flag6)
							{
								this.PrecioNuevo = Conversions.ToDouble(Tools.Desencriptar(sqlDataReader[0].ToString().Trim()));
								text4 = string.Concat(new string[]
								{
									"SELECT folio,numcheque,fecha,cancelado,facturado, \r\n                    folionotadeconsumo,impresiones,descuento,total,efectivo,\r\n                    tarjeta,vales,otros,notadeconsumo,totalarticulos , (select c from ",
									Tools.BaseDatos_Modulo,
									".dbo.h) as PrecioNuevo, idmesero , estacion , idturno ,propinafoliomovtocaja,propina,seriefolio,mesa  from cheques \r\n\t\t\t\t\t\r\n                    where idturno in (\r\n                    SELECT idturno FROM turnos \r\n                    WHERE turnos.apertura BETWEEN '",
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
								bool hasRows = sqlDataReader.HasRows;
								if (hasRows)
								{
									checked
									{
										while (sqlDataReader.Read())
										{
											bool flag7 = Operators.ConditionalCompareObjectLessEqual(this.iFolioInicial, 0, false);
											if (flag7)
											{
												this.iFolioInicial = RuntimeHelpers.GetObjectValue(sqlDataReader[0]);
												this.iNumChequeInicial = RuntimeHelpers.GetObjectValue(sqlDataReader[1]);
											}
											string text6 = Conversions.ToString(sqlDataReader[0]);
											int num3 = Conversions.ToInteger(sqlDataReader[1]);
											string text7 = Conversions.ToString(sqlDataReader[2]);
											bool flag8 = Operators.ConditionalCompareObjectEqual(sqlDataReader[3], true, false);
											string text8;
											if (flag8)
											{
												text8 = "Si";
											}
											else
											{
												text8 = "No";
											}
											bool flag9 = Operators.ConditionalCompareObjectEqual(sqlDataReader[4], true, false);
											string text9;
											if (flag9)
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
											this.idmesero = Conversions.ToString(sqlDataReader[16]);
											this.estacion = Conversions.ToString(sqlDataReader[17]);
											this.FechaTicket = Conversions.ToDate(sqlDataReader[2]);
											this.idTurnoTicket = Conversions.ToString(sqlDataReader[18]);
											double num9 = Conversions.ToDouble(sqlDataReader[19]);
											double num10 = Conversions.ToDouble(sqlDataReader[20]);
											string text15 = Conversions.ToString(sqlDataReader[21]);
											string text16 = Conversions.ToString(sqlDataReader[22]);
											bool flag10 = this.chkTarjCred.Checked & (num6 > 0.0);
											if (flag10)
											{
												flag11 = true;
											}
											bool flag12 = this.chkVales.Checked & (num7 > 0.0);
											if (flag12)
											{
												flag11 = true;
											}
											bool flag13 = this.chkFacturada.Checked & (Operators.CompareString(text9, "Si", false) == 0);
											if (flag13)
											{
												flag11 = true;
											}
											bool flag14 = this.chkOtros.Checked & (num8 > 0.0);
											if (flag14)
											{
												flag11 = true;
											}
											bool flag15 = this.chkEfectivo.Checked & (num5 > 0.0);
											if (flag15)
											{
												flag11 = true;
											}
											bool flag16 = this.chkCtasCortesia.Checked & (Operators.CompareString(text12, "100", false) == 0);
											if (flag16)
											{
												flag11 = true;
											}
											bool flag17 = this.chkNotaConsumo.Checked & (Operators.CompareString(text10, "0", false) != 0);
											if (flag17)
											{
												flag11 = true;
											}
											bool flag18 = !this.chkTarjCred.Checked & (num6 > 0.0);
											if (flag18)
											{
												flag11 = false;
											}
											bool flag19 = !this.chkVales.Checked & (num7 > 0.0);
											if (flag19)
											{
												flag11 = false;
											}
											bool flag20 = !this.chkFacturada.Checked & (Operators.CompareString(text9, "Si", false) == 0);
											if (flag20)
											{
												flag11 = false;
											}
											bool flag21 = !this.chkOtros.Checked & (num8 > 0.0);
											if (flag21)
											{
												flag11 = false;
											}
											bool flag22 = !this.chkEfectivo.Checked & (num5 > 0.0);
											if (flag22)
											{
												flag11 = false;
											}
											bool flag23 = !this.chkCtasCortesia.Checked & (Operators.CompareString(text12, "100", false) == 0);
											if (flag23)
											{
												flag11 = false;
											}
											bool flag24 = !this.chkNotaConsumo.Checked & (Operators.CompareString(text10, "0", false) != 0);
											if (flag24)
											{
												flag11 = false;
											}
											bool flag25 = this.chkReimpresas.Checked & (Conversions.ToDouble(text11) > 1.0);
											if (flag25)
											{
												flag11 = false;
											}
											bool flag26 = this.CheckBoxCuentasCanceladas.Checked & (Operators.CompareString(text8, "Si", false) == 0);
											if (flag26)
											{
												flag11 = true;
											}
											bool flag27 = !this.CheckBoxCuentasCanceladas.Checked & (Operators.CompareString(text8, "Si", false) == 0);
											if (flag27)
											{
												flag11 = false;
											}
											bool flag28 = Operators.CompareString(this.txtMinimo.Text, "", false) != 0;
											if (flag28)
											{
											}
											this.dgvNotas.Rows.Add(new object[]
											{
												text6, text15, num3, text10, text16, text7, text8, text9, text12, num4,
												text14, "0", num5, num6, num7, num8, num9, num10, flag11
											});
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
										bool flag29 = sqlDataReader.Read();
										if (flag29)
										{
											num11 = Conversions.ToDouble(sqlDataReader[0]);
										}
									}
									num12 += num11;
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
									bool flag30 = sqlDataReader.Read();
									if (flag30)
									{
										num13 = Conversions.ToDouble(sqlDataReader[0]);
									}
									num14 += num13;
								}
							}
							sqlDataReader.Close();
						}
						bool flag31 = Operators.CompareString(text3, "Todas", false) != 0;
						if (flag31)
						{
							text4 = "SELECT c from H";
							sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text4);
							bool flag32 = sqlDataReader.Read();
							if (flag32)
							{
								this.PrecioNuevo = Conversions.ToDouble(Tools.Desencriptar(sqlDataReader[0].ToString().Trim()));
								text4 = string.Concat(new string[]
								{
									"SELECT folio,numcheque,fecha,cancelado,facturado, \r\n                    folionotadeconsumo,impresiones,descuento,total,efectivo,\r\n                    tarjeta,vales,otros,notadeconsumo,totalarticulos , (select c from ",
									Tools.BaseDatos_Modulo,
									".dbo.h) as PrecioNuevo, idmesero , estacion , idturno ,propinafoliomovtocaja,propina,seriefolio,mesa  from cheques \r\n\t\t\t\t\t\r\n                    where idturno in (\r\n                    SELECT idturno FROM turnos \r\n                    WHERE turnos.apertura BETWEEN '",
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
								bool hasRows2 = sqlDataReader.HasRows;
								if (hasRows2)
								{
									checked
									{
										while (sqlDataReader.Read())
										{
											bool flag33 = Operators.ConditionalCompareObjectLessEqual(this.iFolioInicial, 0, false);
											if (flag33)
											{
												this.iFolioInicial = RuntimeHelpers.GetObjectValue(sqlDataReader[0]);
												this.iNumChequeInicial = RuntimeHelpers.GetObjectValue(sqlDataReader[1]);
											}
											string text6 = Conversions.ToString(sqlDataReader[0]);
											int num3 = Conversions.ToInteger(sqlDataReader[1]);
											string text7 = Conversions.ToString(sqlDataReader[2]);
											bool flag34 = Operators.ConditionalCompareObjectEqual(sqlDataReader[3], true, false);
											string text8;
											if (flag34)
											{
												text8 = "Si";
											}
											else
											{
												text8 = "No";
											}
											bool flag35 = Operators.ConditionalCompareObjectEqual(sqlDataReader[4], true, false);
											string text9;
											if (flag35)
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
											this.idmesero = Conversions.ToString(sqlDataReader[16]);
											this.estacion = Conversions.ToString(sqlDataReader[17]);
											this.FechaTicket = Conversions.ToDate(sqlDataReader[2]);
											this.idTurnoTicket = Conversions.ToString(sqlDataReader[18]);
											double num9 = Conversions.ToDouble(sqlDataReader[19]);
											double num10 = Conversions.ToDouble(sqlDataReader[20]);
											string text17 = Conversions.ToString(sqlDataReader[21]);
											string text16 = Conversions.ToString(sqlDataReader[22]);
											bool flag36 = this.chkTarjCred.Checked & (num6 > 0.0);
											if (flag36)
											{
												flag11 = true;
											}
											bool flag37 = this.chkVales.Checked & (num7 > 0.0);
											if (flag37)
											{
												flag11 = true;
											}
											bool flag38 = this.chkFacturada.Checked & (Operators.CompareString(text9, "Si", false) == 0);
											if (flag38)
											{
												flag11 = true;
											}
											bool flag39 = this.chkOtros.Checked & (num8 > 0.0);
											if (flag39)
											{
												flag11 = true;
											}
											bool flag40 = this.chkEfectivo.Checked & (num5 > 0.0);
											if (flag40)
											{
												flag11 = true;
											}
											bool flag41 = this.chkCtasCortesia.Checked & (Operators.CompareString(text12, "100", false) == 0);
											if (flag41)
											{
												flag11 = true;
											}
											bool flag42 = this.chkNotaConsumo.Checked & (Operators.CompareString(text10, "0", false) != 0);
											if (flag42)
											{
												flag11 = true;
											}
											bool flag43 = !this.chkTarjCred.Checked & (num6 > 0.0);
											if (flag43)
											{
												flag11 = false;
											}
											bool flag44 = !this.chkVales.Checked & (num7 > 0.0);
											if (flag44)
											{
												flag11 = false;
											}
											bool flag45 = !this.chkFacturada.Checked & (Operators.CompareString(text9, "Si", false) == 0);
											if (flag45)
											{
												flag11 = false;
											}
											bool flag46 = !this.chkOtros.Checked & (num8 > 0.0);
											if (flag46)
											{
												flag11 = false;
											}
											bool flag47 = !this.chkEfectivo.Checked & (num5 > 0.0);
											if (flag47)
											{
												flag11 = false;
											}
											bool flag48 = !this.chkCtasCortesia.Checked & (Operators.CompareString(text12, "100", false) == 0);
											if (flag48)
											{
												flag11 = false;
											}
											bool flag49 = !this.chkNotaConsumo.Checked & (Operators.CompareString(text10, "0", false) != 0);
											if (flag49)
											{
												flag11 = false;
											}
											bool flag50 = this.chkReimpresas.Checked & (Conversions.ToDouble(text11) > 1.0);
											if (flag50)
											{
												flag11 = false;
											}
											bool flag51 = this.CheckBoxCuentasCanceladas.Checked & (Operators.CompareString(text8, "Si", false) == 0);
											if (flag51)
											{
												flag11 = true;
											}
											bool flag52 = !this.CheckBoxCuentasCanceladas.Checked & (Operators.CompareString(text8, "Si", false) == 0);
											if (flag52)
											{
												flag11 = false;
											}
											bool flag53 = Operators.CompareString(this.txtMinimo.Text, "", false) != 0;
											if (flag53)
											{
											}
											this.dgvNotas.Rows.Add(new object[]
											{
												text6, text17, num3, text10, text16, text7, text8, text9, text12, num4,
												text14, "0", num5, num6, num7, num8, num9, num10, flag11
											});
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
										bool flag54 = sqlDataReader.Read();
										if (flag54)
										{
											num11 = Conversions.ToDouble(sqlDataReader[0]);
										}
									}
									num12 += num11;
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
									bool flag55 = sqlDataReader.Read();
									if (flag55)
									{
										num13 = Conversions.ToDouble(sqlDataReader[0]);
									}
									num14 += num13;
								}
							}
							sqlDataReader.Close();
						}
					}
					bool flag56 = Conversions.ToDouble(text5) == 0.0;
					if (flag56)
					{
						bool flag57 = Operators.CompareString(text3, "Todas", false) == 0;
						if (flag57)
						{
							text4 = "SELECT c from H";
							sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text4);
							bool flag58 = sqlDataReader.Read();
							if (flag58)
							{
								this.PrecioNuevo = Conversions.ToDouble(Tools.Desencriptar(sqlDataReader[0].ToString().Trim()));
								text4 = string.Concat(new string[]
								{
									"SELECT folio,numcheque,fecha,cancelado,facturado, \r\n                    folionotadeconsumo,impresiones,descuento,total,efectivo,\r\n                    tarjeta,vales,otros,notadeconsumo,totalarticulos , (select c from ",
									Tools.BaseDatos_Modulo,
									".dbo.h) as PrecioNuevo, idmesero , estacion , idturno ,propinafoliomovtocaja,propina,seriefolio,mesa  from cheques \r\n\t\t\t\t\t\r\n                    where idturno in (\r\n                    SELECT idturno FROM turnos \r\n                    WHERE turnos.apertura BETWEEN '",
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
								bool hasRows3 = sqlDataReader.HasRows;
								if (hasRows3)
								{
									checked
									{
										while (sqlDataReader.Read())
										{
											bool flag59 = Operators.ConditionalCompareObjectLessEqual(this.iFolioInicial, 0, false);
											if (flag59)
											{
												this.iFolioInicial = RuntimeHelpers.GetObjectValue(sqlDataReader[0]);
												this.iNumChequeInicial = RuntimeHelpers.GetObjectValue(sqlDataReader[1]);
											}
											string text6 = Conversions.ToString(sqlDataReader[0]);
											int num3 = Conversions.ToInteger(sqlDataReader[1]);
											string text7 = Conversions.ToString(sqlDataReader[2]);
											bool flag60 = Operators.ConditionalCompareObjectEqual(sqlDataReader[3], true, false);
											string text8;
											if (flag60)
											{
												text8 = "Si";
											}
											else
											{
												text8 = "No";
											}
											bool flag61 = Operators.ConditionalCompareObjectEqual(sqlDataReader[4], true, false);
											string text9;
											if (flag61)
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
											this.idmesero = Conversions.ToString(sqlDataReader[16]);
											this.estacion = Conversions.ToString(sqlDataReader[17]);
											this.FechaTicket = Conversions.ToDate(sqlDataReader[2]);
											this.idTurnoTicket = Conversions.ToString(sqlDataReader[18]);
											double num9 = Conversions.ToDouble(sqlDataReader[19]);
											double num10 = Conversions.ToDouble(sqlDataReader[20]);
											string text18 = Conversions.ToString(sqlDataReader[21]);
											string text16 = Conversions.ToString(sqlDataReader[22]);
											bool flag62 = this.chkTarjCred.Checked & (num6 > 0.0);
											if (flag62)
											{
												flag11 = true;
											}
											bool flag63 = this.chkVales.Checked & (num7 > 0.0);
											if (flag63)
											{
												flag11 = true;
											}
											bool flag64 = this.chkFacturada.Checked & (Operators.CompareString(text9, "Si", false) == 0);
											if (flag64)
											{
												flag11 = true;
											}
											bool flag65 = this.chkOtros.Checked & (num8 > 0.0);
											if (flag65)
											{
												flag11 = true;
											}
											bool flag66 = this.chkEfectivo.Checked & (num5 > 0.0);
											if (flag66)
											{
												flag11 = true;
											}
											bool flag67 = this.chkCtasCortesia.Checked & (Operators.CompareString(text12, "100", false) == 0);
											if (flag67)
											{
												flag11 = true;
											}
											bool flag68 = this.chkNotaConsumo.Checked & (Operators.CompareString(text10, "0", false) != 0);
											if (flag68)
											{
												flag11 = true;
											}
											bool flag69 = !this.chkTarjCred.Checked & (num6 > 0.0);
											if (flag69)
											{
												flag11 = false;
											}
											bool flag70 = !this.chkVales.Checked & (num7 > 0.0);
											if (flag70)
											{
												flag11 = false;
											}
											bool flag71 = !this.chkFacturada.Checked & (Operators.CompareString(text9, "Si", false) == 0);
											if (flag71)
											{
												flag11 = false;
											}
											bool flag72 = !this.chkOtros.Checked & (num8 > 0.0);
											if (flag72)
											{
												flag11 = false;
											}
											bool flag73 = !this.chkEfectivo.Checked & (num5 > 0.0);
											if (flag73)
											{
												flag11 = false;
											}
											bool flag74 = !this.chkCtasCortesia.Checked & (Operators.CompareString(text12, "100", false) == 0);
											if (flag74)
											{
												flag11 = false;
											}
											bool flag75 = !this.chkNotaConsumo.Checked & (Operators.CompareString(text10, "0", false) != 0);
											if (flag75)
											{
												flag11 = false;
											}
											bool flag76 = this.chkReimpresas.Checked & (Conversions.ToDouble(text11) > 1.0);
											if (flag76)
											{
												flag11 = false;
											}
											bool flag77 = this.CheckBoxCuentasCanceladas.Checked & (Operators.CompareString(text8, "Si", false) == 0);
											if (flag77)
											{
												flag11 = true;
											}
											bool flag78 = !this.CheckBoxCuentasCanceladas.Checked & (Operators.CompareString(text8, "Si", false) == 0);
											if (flag78)
											{
												flag11 = false;
											}
											bool flag79 = Operators.CompareString(this.txtMinimo.Text, "", false) != 0;
											if (flag79)
											{
											}
											this.dgvNotas.Rows.Add(new object[]
											{
												text6, text18, num3, text10, text16, text7, text8, text9, text12, num4,
												text14, "0", num5, num6, num7, num8, num9, num10, flag11
											});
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
										bool flag80 = sqlDataReader.Read();
										if (flag80)
										{
											num11 = Conversions.ToDouble(sqlDataReader[0]);
										}
									}
									num12 += num11;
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
									bool flag81 = sqlDataReader.Read();
									if (flag81)
									{
										num13 = Conversions.ToDouble(sqlDataReader[0]);
									}
									num14 += num13;
								}
							}
							sqlDataReader.Close();
						}
						bool flag82 = Operators.CompareString(text3, "Todas", false) != 0;
						if (flag82)
						{
							text4 = "SELECT c from H";
							sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text4);
							bool flag83 = sqlDataReader.Read();
							if (flag83)
							{
								this.PrecioNuevo = Conversions.ToDouble(Tools.Desencriptar(sqlDataReader[0].ToString().Trim()));
								text4 = string.Concat(new string[]
								{
									"SELECT folio,numcheque,fecha,cancelado,facturado, \r\n                    folionotadeconsumo,impresiones,descuento,total,efectivo,\r\n                    tarjeta,vales,otros,notadeconsumo,totalarticulos , (select c from ",
									Tools.BaseDatos_Modulo,
									".dbo.h) as PrecioNuevo, idmesero , estacion , idturno ,propinafoliomovtocaja,propina,seriefolio,mesa  from cheques \r\n\t\t\t\t\t\r\n                    where idturno in (\r\n                    SELECT idturno FROM turnos \r\n                    WHERE turnos.apertura BETWEEN '",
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
											bool flag84 = Operators.ConditionalCompareObjectLessEqual(this.iFolioInicial, 0, false);
											if (flag84)
											{
												this.iFolioInicial = RuntimeHelpers.GetObjectValue(sqlDataReader[0]);
												this.iNumChequeInicial = RuntimeHelpers.GetObjectValue(sqlDataReader[1]);
											}
											string text6 = Conversions.ToString(sqlDataReader[0]);
											int num3 = Conversions.ToInteger(sqlDataReader[1]);
											string text7 = Conversions.ToString(sqlDataReader[2]);
											bool flag85 = Operators.ConditionalCompareObjectEqual(sqlDataReader[3], true, false);
											string text8;
											if (flag85)
											{
												text8 = "Si";
											}
											else
											{
												text8 = "No";
											}
											bool flag86 = Operators.ConditionalCompareObjectEqual(sqlDataReader[4], true, false);
											string text9;
											if (flag86)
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
											this.idmesero = Conversions.ToString(sqlDataReader[16]);
											this.estacion = Conversions.ToString(sqlDataReader[17]);
											this.FechaTicket = Conversions.ToDate(sqlDataReader[2]);
											this.idTurnoTicket = Conversions.ToString(sqlDataReader[18]);
											double num9 = Conversions.ToDouble(sqlDataReader[19]);
											double num10 = Conversions.ToDouble(sqlDataReader[20]);
											string text19 = Conversions.ToString(sqlDataReader[21]);
											string text16 = Conversions.ToString(sqlDataReader[22]);
											bool flag87 = this.chkTarjCred.Checked & (num6 > 0.0);
											if (flag87)
											{
												flag11 = true;
											}
											bool flag88 = this.chkVales.Checked & (num7 > 0.0);
											if (flag88)
											{
												flag11 = true;
											}
											bool flag89 = this.chkFacturada.Checked & (Operators.CompareString(text9, "Si", false) == 0);
											if (flag89)
											{
												flag11 = true;
											}
											bool flag90 = this.chkOtros.Checked & (num8 > 0.0);
											if (flag90)
											{
												flag11 = true;
											}
											bool flag91 = this.chkEfectivo.Checked & (num5 > 0.0);
											if (flag91)
											{
												flag11 = true;
											}
											bool flag92 = this.chkCtasCortesia.Checked & (Operators.CompareString(text12, "100", false) == 0);
											if (flag92)
											{
												flag11 = true;
											}
											bool flag93 = this.chkNotaConsumo.Checked & (Operators.CompareString(text10, "0", false) != 0);
											if (flag93)
											{
												flag11 = true;
											}
											bool flag94 = !this.chkTarjCred.Checked & (num6 > 0.0);
											if (flag94)
											{
												flag11 = false;
											}
											bool flag95 = !this.chkVales.Checked & (num7 > 0.0);
											if (flag95)
											{
												flag11 = false;
											}
											bool flag96 = !this.chkFacturada.Checked & (Operators.CompareString(text9, "Si", false) == 0);
											if (flag96)
											{
												flag11 = false;
											}
											bool flag97 = !this.chkOtros.Checked & (num8 > 0.0);
											if (flag97)
											{
												flag11 = false;
											}
											bool flag98 = !this.chkEfectivo.Checked & (num5 > 0.0);
											if (flag98)
											{
												flag11 = false;
											}
											bool flag99 = !this.chkCtasCortesia.Checked & (Operators.CompareString(text12, "100", false) == 0);
											if (flag99)
											{
												flag11 = false;
											}
											bool flag100 = !this.chkNotaConsumo.Checked & (Operators.CompareString(text10, "0", false) != 0);
											if (flag100)
											{
												flag11 = false;
											}
											bool flag101 = this.chkReimpresas.Checked & (Conversions.ToDouble(text11) > 1.0);
											if (flag101)
											{
												flag11 = false;
											}
											bool flag102 = this.CheckBoxCuentasCanceladas.Checked & (Operators.CompareString(text8, "Si", false) == 0);
											if (flag102)
											{
												flag11 = true;
											}
											bool flag103 = !this.CheckBoxCuentasCanceladas.Checked & (Operators.CompareString(text8, "Si", false) == 0);
											if (flag103)
											{
												flag11 = false;
											}
											bool flag104 = Operators.CompareString(this.txtMinimo.Text, "", false) != 0;
											if (flag104)
											{
											}
											this.dgvNotas.Rows.Add(new object[]
											{
												text6, text19, num3, text10, text16, text7, text8, text9, text12, num4,
												text14, "0", num5, num6, num7, num8, num9, num10, flag11
											});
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
										bool flag105 = sqlDataReader.Read();
										if (flag105)
										{
											num11 = Conversions.ToDouble(sqlDataReader[0]);
										}
									}
									num12 += num11;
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
									bool flag106 = sqlDataReader.Read();
									if (flag106)
									{
										num13 = Conversions.ToDouble(sqlDataReader[0]);
									}
									num14 += num13;
								}
							}
							sqlDataReader.Close();
						}
					}
				}
				double num15 = Conversions.ToDouble(this.txtMinimo.Text);
				bool flag107 = Conversions.ToDouble(this.txtMinimo.Text) != 0.0;
				double num27 = default(double);
				if (flag107)
				{
					num16 = num12 - (num12 - num15);
					try
					{
						foreach (object obj in ((IEnumerable)this.dgvNotas.Rows))
						{
							DataGridViewRow dataGridViewRow = (DataGridViewRow)obj;
							bool flag108 = num16 > num12 - num17 && flag;
							if (flag108)
							{
								flag = false;
							}
							bool flag109 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(dataGridViewRow.Cells["Eliminar"].Value, true, false), Operators.CompareObjectEqual(dataGridViewRow.Cells["Cancel."].Value, "No", false)), flag));
							if (flag109)
							{
								text4 = "SELECT c from H";
								sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text4);
								bool flag110 = sqlDataReader.Read();
								if (flag110)
								{
									this.PrecioNuevo = Conversions.ToDouble(Tools.Desencriptar(sqlDataReader[0].ToString().Trim()));
								}
								dataGridViewRow.DefaultCellStyle.BackColor = Color.Red;
								dataGridViewRow.DefaultCellStyle.Font = new Font("Microsoft Sans Serif", 8f, FontStyle.Bold);
								double num18 = Conversions.ToDouble(dataGridViewRow.Cells["Descto %"].Value);
								this.PrecioNuevo = Conversions.ToDouble((this.PrecioNuevo - this.PrecioNuevo / 100.0 * num18).ToString());
								dataGridViewRow.Cells[11].Value = this.PrecioNuevo.ToString();
								num17 += Conversions.ToDouble(dataGridViewRow.Cells["Total Original"].Value) - Conversions.ToDouble(this.PrecioNuevo.ToString());
								bool flag111 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(dataGridViewRow.Cells["Eliminar"].Value, true, false), Operators.CompareObjectEqual(dataGridViewRow.Cells["Cancel."].Value, "No", false)), Operators.CompareObjectEqual(dataGridViewRow.Cells["Otros"].Value, 0, false)), Operators.CompareObjectNotEqual(dataGridViewRow.Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow.Cells["Vales"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow.Cells["Tarjeta"].Value, 0, false)));
								if (flag111)
								{
									num19 += Conversions.ToDouble(dataGridViewRow.Cells["Efectivo"].Value);
									text4 = "Select i from H";
									sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text4);
									bool flag112 = sqlDataReader.Read();
									if (flag112)
									{
										string text20 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
										text4 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text20.ToString() + "'";
										sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
										bool hasRows5 = sqlDataReader.HasRows;
										if (hasRows5)
										{
											while (sqlDataReader.Read())
											{
												string text21 = Conversions.ToString(sqlDataReader[0]);
												string text22 = Conversions.ToString(sqlDataReader[1]);
												bool flag113 = Conversions.ToDouble(text22) == 4.0;
												if (flag113)
												{
													num20 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag114 = Conversions.ToDouble(text22) == 3.0;
												if (flag114)
												{
													num21 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag115 = Conversions.ToDouble(text22) == 1.0;
												if (flag115)
												{
													num22 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag116 = Conversions.ToDouble(text22) == 2.0;
												if (flag116)
												{
													num23 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
											}
										}
										else
										{
											num19 += 0.0;
										}
									}
									sqlDataReader.Close();
								}
								bool flag117 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(dataGridViewRow.Cells["Eliminar"].Value, true, false), Operators.CompareObjectEqual(dataGridViewRow.Cells["Cancel."].Value, "No", false)), Operators.CompareObjectEqual(dataGridViewRow.Cells["Otros"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow.Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow.Cells["Vales"].Value, 0, false)), Operators.CompareObjectNotEqual(dataGridViewRow.Cells["Tarjeta"].Value, 0, false)));
								if (flag117)
								{
									num24 += Conversions.ToDouble(dataGridViewRow.Cells["Tarjeta"].Value);
									text4 = "Select j from H";
									sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text4);
									bool flag118 = sqlDataReader.Read();
									if (flag118)
									{
										string text23 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
										text4 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text23.ToString() + "'";
										sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
										bool hasRows6 = sqlDataReader.HasRows;
										if (hasRows6)
										{
											while (sqlDataReader.Read())
											{
												string text21 = Conversions.ToString(sqlDataReader[0]);
												string text22 = Conversions.ToString(sqlDataReader[1]);
												bool flag119 = Conversions.ToDouble(text22) == 4.0;
												if (flag119)
												{
													num20 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag120 = Conversions.ToDouble(text22) == 3.0;
												if (flag120)
												{
													num21 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag121 = Conversions.ToDouble(text22) == 1.0;
												if (flag121)
												{
													num22 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag122 = Conversions.ToDouble(text22) == 2.0;
												if (flag122)
												{
													num23 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
											}
										}
										else
										{
											num24 += 0.0;
										}
									}
									sqlDataReader.Close();
								}
								bool flag123 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(dataGridViewRow.Cells["Eliminar"].Value, true, false), Operators.CompareObjectEqual(dataGridViewRow.Cells["Cancel."].Value, "No", false)), Operators.CompareObjectNotEqual(dataGridViewRow.Cells["Otros"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow.Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow.Cells["Vales"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow.Cells["Tarjeta"].Value, 0, false)));
								if (flag123)
								{
									num25 += Conversions.ToDouble(dataGridViewRow.Cells["Otros"].Value);
									text4 = "Select l from H";
									sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text4);
									bool flag124 = sqlDataReader.Read();
									if (flag124)
									{
										string text24 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
										text4 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text24.ToString() + "'";
										sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
										bool hasRows7 = sqlDataReader.HasRows;
										if (hasRows7)
										{
											while (sqlDataReader.Read())
											{
												string text21 = Conversions.ToString(sqlDataReader[0]);
												string text22 = Conversions.ToString(sqlDataReader[1]);
												bool flag125 = Conversions.ToDouble(text22) == 4.0;
												if (flag125)
												{
													num20 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag126 = Conversions.ToDouble(text22) == 3.0;
												if (flag126)
												{
													num21 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag127 = Conversions.ToDouble(text22) == 1.0;
												if (flag127)
												{
													num22 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag128 = Conversions.ToDouble(text22) == 2.0;
												if (flag128)
												{
													num23 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
											}
										}
										else
										{
											num25 += 0.0;
										}
									}
									sqlDataReader.Close();
								}
								bool flag129 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(dataGridViewRow.Cells["Eliminar"].Value, true, false), Operators.CompareObjectEqual(dataGridViewRow.Cells["Cancel."].Value, "No", false)), Operators.CompareObjectEqual(dataGridViewRow.Cells["Otros"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow.Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectNotEqual(dataGridViewRow.Cells["Vales"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow.Cells["Tarjeta"].Value, 0, false)));
								if (flag129)
								{
									num26 += Conversions.ToDouble(dataGridViewRow.Cells["Vales"].Value);
									text4 = "Select k from H";
									sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text4);
									bool flag130 = sqlDataReader.Read();
									if (flag130)
									{
										string text25 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
										text4 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text25.ToString() + "'";
										sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
										bool hasRows8 = sqlDataReader.HasRows;
										if (hasRows8)
										{
											while (sqlDataReader.Read())
											{
												string text21 = Conversions.ToString(sqlDataReader[0]);
												string text22 = Conversions.ToString(sqlDataReader[1]);
												bool flag131 = Conversions.ToDouble(text22) == 4.0;
												if (flag131)
												{
													num20 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag132 = Conversions.ToDouble(text22) == 3.0;
												if (flag132)
												{
													num21 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag133 = Conversions.ToDouble(text22) == 1.0;
												if (flag133)
												{
													num22 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag134 = Conversions.ToDouble(text22) == 2.0;
												if (flag134)
												{
													num23 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
											}
										}
										else
										{
											num26 += 0.0;
										}
									}
									sqlDataReader.Close();
								}
								bool flag135 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(dataGridViewRow.Cells["Eliminar"].Value, true, false), Operators.CompareObjectEqual(dataGridViewRow.Cells["Cancel."].Value, "No", false)), Operators.CompareObjectEqual(dataGridViewRow.Cells["Otros"].Value, 0, false)), Operators.CompareObjectNotEqual(dataGridViewRow.Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow.Cells["Vales"].Value, 0, false)), Operators.CompareObjectNotEqual(dataGridViewRow.Cells["Tarjeta"].Value, 0, false)));
								if (flag135)
								{
									num19 += Conversions.ToDouble(dataGridViewRow.Cells["Efectivo"].Value);
									num24 += Conversions.ToDouble(dataGridViewRow.Cells["Tarjeta"].Value);
									text4 = "Select m from H";
									sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text4);
									bool flag136 = sqlDataReader.Read();
									if (flag136)
									{
										string text26 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
										text4 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text26.ToString() + "'";
										sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
										bool hasRows9 = sqlDataReader.HasRows;
										if (hasRows9)
										{
											while (sqlDataReader.Read())
											{
												string text21 = Conversions.ToString(sqlDataReader[0]);
												string text22 = Conversions.ToString(sqlDataReader[1]);
												bool flag137 = Conversions.ToDouble(text22) == 4.0;
												if (flag137)
												{
													num20 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag138 = Conversions.ToDouble(text22) == 3.0;
												if (flag138)
												{
													num21 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag139 = Conversions.ToDouble(text22) == 1.0;
												if (flag139)
												{
													num22 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag140 = Conversions.ToDouble(text22) == 2.0;
												if (flag140)
												{
													num23 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
											}
										}
										else
										{
											num24 += 0.0;
											num19 += 0.0;
										}
									}
									sqlDataReader.Close();
								}
								bool flag141 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(dataGridViewRow.Cells["Eliminar"].Value, true, false), Operators.CompareObjectEqual(dataGridViewRow.Cells["Cancel."].Value, "No", false)), Operators.CompareObjectEqual(dataGridViewRow.Cells["Otros"].Value, 0, false)), Operators.CompareObjectNotEqual(dataGridViewRow.Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectNotEqual(dataGridViewRow.Cells["Vales"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow.Cells["Tarjeta"].Value, 0, false)));
								if (flag141)
								{
									num19 += Conversions.ToDouble(dataGridViewRow.Cells["Efectivo"].Value);
									num26 += Conversions.ToDouble(dataGridViewRow.Cells["Vales"].Value);
									text4 = "Select m from H";
									sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text4);
									bool flag142 = sqlDataReader.Read();
									if (flag142)
									{
										string text26 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
										text4 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text26.ToString() + "'";
										sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
										bool hasRows10 = sqlDataReader.HasRows;
										if (hasRows10)
										{
											while (sqlDataReader.Read())
											{
												string text21 = Conversions.ToString(sqlDataReader[0]);
												string text22 = Conversions.ToString(sqlDataReader[1]);
												bool flag143 = Conversions.ToDouble(text22) == 4.0;
												if (flag143)
												{
													num20 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag144 = Conversions.ToDouble(text22) == 3.0;
												if (flag144)
												{
													num21 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag145 = Conversions.ToDouble(text22) == 1.0;
												if (flag145)
												{
													num22 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag146 = Conversions.ToDouble(text22) == 2.0;
												if (flag146)
												{
													num23 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
											}
										}
										else
										{
											num26 += 0.0;
											num19 += 0.0;
										}
									}
									sqlDataReader.Close();
								}
								bool flag147 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(dataGridViewRow.Cells["Eliminar"].Value, true, false), Operators.CompareObjectEqual(dataGridViewRow.Cells["Cancel."].Value, "No", false)), Operators.CompareObjectNotEqual(dataGridViewRow.Cells["Otros"].Value, 0, false)), Operators.CompareObjectNotEqual(dataGridViewRow.Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow.Cells["Vales"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow.Cells["Tarjeta"].Value, 0, false)));
								if (flag147)
								{
									num19 += Conversions.ToDouble(dataGridViewRow.Cells["Efectivo"].Value);
									num25 += Conversions.ToDouble(dataGridViewRow.Cells["Otros"].Value);
									text4 = "Select m from H";
									sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text4);
									bool flag148 = sqlDataReader.Read();
									if (flag148)
									{
										string text26 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
										text4 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text26.ToString() + "'";
										sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
										bool hasRows11 = sqlDataReader.HasRows;
										if (hasRows11)
										{
											while (sqlDataReader.Read())
											{
												string text21 = Conversions.ToString(sqlDataReader[0]);
												string text22 = Conversions.ToString(sqlDataReader[1]);
												bool flag149 = Conversions.ToDouble(text22) == 4.0;
												if (flag149)
												{
													num20 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag150 = Conversions.ToDouble(text22) == 3.0;
												if (flag150)
												{
													num21 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag151 = Conversions.ToDouble(text22) == 1.0;
												if (flag151)
												{
													num22 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag152 = Conversions.ToDouble(text22) == 2.0;
												if (flag152)
												{
													num23 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
											}
										}
										else
										{
											num25 += 0.0;
											num19 += 0.0;
										}
									}
									sqlDataReader.Close();
								}
								bool flag153 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(dataGridViewRow.Cells["Eliminar"].Value, true, false), Operators.CompareObjectEqual(dataGridViewRow.Cells["Cancel."].Value, "No", false)), Operators.CompareObjectEqual(dataGridViewRow.Cells["Otros"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow.Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectNotEqual(dataGridViewRow.Cells["Vales"].Value, 0, false)), Operators.CompareObjectNotEqual(dataGridViewRow.Cells["Tarjeta"].Value, 0, false)));
								if (flag153)
								{
									num24 += Conversions.ToDouble(dataGridViewRow.Cells["Tarjeta"].Value);
									num26 += Conversions.ToDouble(dataGridViewRow.Cells["Vales"].Value);
									text4 = "Select m from H";
									sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text4);
									bool flag154 = sqlDataReader.Read();
									if (flag154)
									{
										string text26 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
										text4 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text26.ToString() + "'";
										sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
										bool hasRows12 = sqlDataReader.HasRows;
										if (hasRows12)
										{
											while (sqlDataReader.Read())
											{
												string text21 = Conversions.ToString(sqlDataReader[0]);
												string text22 = Conversions.ToString(sqlDataReader[1]);
												bool flag155 = Conversions.ToDouble(text22) == 4.0;
												if (flag155)
												{
													num20 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag156 = Conversions.ToDouble(text22) == 3.0;
												if (flag156)
												{
													num21 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag157 = Conversions.ToDouble(text22) == 1.0;
												if (flag157)
												{
													num22 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag158 = Conversions.ToDouble(text22) == 2.0;
												if (flag158)
												{
													num23 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
											}
										}
										else
										{
											num24 += 0.0;
											num26 += 0.0;
										}
									}
									sqlDataReader.Close();
								}
								bool flag159 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(dataGridViewRow.Cells["Eliminar"].Value, true, false), Operators.CompareObjectEqual(dataGridViewRow.Cells["Cancel."].Value, "No", false)), Operators.CompareObjectNotEqual(dataGridViewRow.Cells["Otros"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow.Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow.Cells["Vales"].Value, 0, false)), Operators.CompareObjectNotEqual(dataGridViewRow.Cells["Tarjeta"].Value, 0, false)));
								if (flag159)
								{
									num24 += Conversions.ToDouble(dataGridViewRow.Cells["Tarjeta"].Value);
									num25 += Conversions.ToDouble(dataGridViewRow.Cells["Otros"].Value);
									text4 = "Select m from H";
									sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text4);
									bool flag160 = sqlDataReader.Read();
									if (flag160)
									{
										string text26 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
										text4 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text26.ToString() + "'";
										sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
										bool hasRows13 = sqlDataReader.HasRows;
										if (hasRows13)
										{
											while (sqlDataReader.Read())
											{
												string text21 = Conversions.ToString(sqlDataReader[0]);
												string text22 = Conversions.ToString(sqlDataReader[1]);
												bool flag161 = Conversions.ToDouble(text22) == 4.0;
												if (flag161)
												{
													num20 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag162 = Conversions.ToDouble(text22) == 3.0;
												if (flag162)
												{
													num21 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag163 = Conversions.ToDouble(text22) == 1.0;
												if (flag163)
												{
													num22 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag164 = Conversions.ToDouble(text22) == 2.0;
												if (flag164)
												{
													num23 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
											}
										}
										else
										{
											num25 += 0.0;
											num24 += 0.0;
										}
									}
									sqlDataReader.Close();
								}
								bool flag165 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(dataGridViewRow.Cells["Eliminar"].Value, true, false), Operators.CompareObjectEqual(dataGridViewRow.Cells["Cancel."].Value, "No", false)), Operators.CompareObjectNotEqual(dataGridViewRow.Cells["Otros"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow.Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectNotEqual(dataGridViewRow.Cells["Vales"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow.Cells["Tarjeta"].Value, 0, false)));
								if (flag165)
								{
									num26 += Conversions.ToDouble(dataGridViewRow.Cells["Vales"].Value);
									num25 += Conversions.ToDouble(dataGridViewRow.Cells["Otros"].Value);
									text4 = "Select m from H";
									sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text4);
									bool flag166 = sqlDataReader.Read();
									if (flag166)
									{
										string text26 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
										text4 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text26.ToString() + "'";
										sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
										bool hasRows14 = sqlDataReader.HasRows;
										if (hasRows14)
										{
											while (sqlDataReader.Read())
											{
												string text21 = Conversions.ToString(sqlDataReader[0]);
												string text22 = Conversions.ToString(sqlDataReader[1]);
												bool flag167 = Conversions.ToDouble(text22) == 4.0;
												if (flag167)
												{
													num20 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag168 = Conversions.ToDouble(text22) == 3.0;
												if (flag168)
												{
													num21 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag169 = Conversions.ToDouble(text22) == 1.0;
												if (flag169)
												{
													num22 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag170 = Conversions.ToDouble(text22) == 2.0;
												if (flag170)
												{
													num23 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
											}
										}
										else
										{
											num25 += 0.0;
											num26 += 0.0;
										}
									}
									sqlDataReader.Close();
								}
								num27 += Conversions.ToDouble(dataGridViewRow.Cells["Propina"].Value);
								bool flag171 = Operators.ConditionalCompareObjectEqual(dataGridViewRow.Cells["Facturado"].Value, "Si", false);
								if (flag171)
								{
									num28 += Conversions.ToDouble(dataGridViewRow.Cells["Total Original"].Value) - this.PrecioNuevo;
								}
								checked
								{
									num2++;
								}
							}
							else
							{
								dataGridViewRow.DefaultCellStyle.BackColor = Color.White;
								dataGridViewRow.Cells["Eliminar"].Value = false;
							}
							bool flag172 = Conversions.ToBoolean(Operators.AndObject(this.CheckBoxCuentasCanceladas.Checked, Operators.CompareObjectEqual(dataGridViewRow.Cells["Cancel."].Value, "Si", false)));
							checked
							{
								if (flag172)
								{
									dataGridViewRow.DefaultCellStyle.BackColor = Color.Red;
									dataGridViewRow.Cells["Eliminar"].Value = true;
									dataGridViewRow.Cells[11].Value = this.PrecioNuevo.ToString();
									num2++;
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
				bool flag173 = Conversions.ToDouble(this.txtDescto.Text) > 0.0;
				if (flag173)
				{
					num16 = num12 - num12 * (Conversions.ToDouble(this.txtDescto.Text) / 100.0);
					try
					{
						foreach (object obj2 in ((IEnumerable)this.dgvNotas.Rows))
						{
							DataGridViewRow dataGridViewRow2 = (DataGridViewRow)obj2;
							bool flag174 = num16 > num12 - num17 && flag;
							if (flag174)
							{
								flag = false;
							}
							bool flag175 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(dataGridViewRow2.Cells["Eliminar"].Value, true, false), Operators.CompareObjectEqual(dataGridViewRow2.Cells["Cancel."].Value, "No", false)), flag));
							if (flag175)
							{
								dataGridViewRow2.DefaultCellStyle.BackColor = Color.Red;
								dataGridViewRow2.DefaultCellStyle.Font = new Font("Microsoft Sans Serif", 8f, FontStyle.Bold);
								num17 += Conversions.ToDouble(dataGridViewRow2.Cells["Total Original"].Value) - Conversions.ToDouble(this.PrecioNuevo.ToString());
								text4 = "SELECT c from H";
								sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text4);
								bool flag176 = sqlDataReader.Read();
								if (flag176)
								{
									this.PrecioNuevo = Conversions.ToDouble(Tools.Desencriptar(sqlDataReader[0].ToString().Trim()));
								}
								double num18 = Conversions.ToDouble(dataGridViewRow2.Cells["Descto %"].Value);
								this.PrecioNuevo = Conversions.ToDouble((this.PrecioNuevo - this.PrecioNuevo / 100.0 * num18).ToString());
								dataGridViewRow2.Cells[11].Value = this.PrecioNuevo.ToString();
								bool flag177 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(dataGridViewRow2.Cells["Eliminar"].Value, true, false), Operators.CompareObjectEqual(dataGridViewRow2.Cells["Cancel."].Value, "No", false)), Operators.CompareObjectEqual(dataGridViewRow2.Cells["Otros"].Value, 0, false)), Operators.CompareObjectNotEqual(dataGridViewRow2.Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow2.Cells["Vales"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow2.Cells["Tarjeta"].Value, 0, false)));
								if (flag177)
								{
									num19 += Conversions.ToDouble(dataGridViewRow2.Cells["Efectivo"].Value);
									text4 = "Select i from H";
									sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text4);
									bool flag178 = sqlDataReader.Read();
									if (flag178)
									{
										string text20 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
										text4 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text20.ToString() + "'";
										sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
										bool hasRows15 = sqlDataReader.HasRows;
										if (hasRows15)
										{
											while (sqlDataReader.Read())
											{
												string text21 = Conversions.ToString(sqlDataReader[0]);
												string text22 = Conversions.ToString(sqlDataReader[1]);
												bool flag179 = Conversions.ToDouble(text22) == 4.0;
												if (flag179)
												{
													num20 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag180 = Conversions.ToDouble(text22) == 3.0;
												if (flag180)
												{
													num21 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag181 = Conversions.ToDouble(text22) == 1.0;
												if (flag181)
												{
													num22 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag182 = Conversions.ToDouble(text22) == 2.0;
												if (flag182)
												{
													num23 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
											}
										}
										else
										{
											num19 += 0.0;
										}
									}
									sqlDataReader.Close();
								}
								bool flag183 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(dataGridViewRow2.Cells["Eliminar"].Value, true, false), Operators.CompareObjectEqual(dataGridViewRow2.Cells["Cancel."].Value, "No", false)), Operators.CompareObjectEqual(dataGridViewRow2.Cells["Otros"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow2.Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow2.Cells["Vales"].Value, 0, false)), Operators.CompareObjectNotEqual(dataGridViewRow2.Cells["Tarjeta"].Value, 0, false)));
								if (flag183)
								{
									num24 += Conversions.ToDouble(dataGridViewRow2.Cells["Tarjeta"].Value);
									text4 = "Select j from H";
									sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text4);
									bool flag184 = sqlDataReader.Read();
									if (flag184)
									{
										string text23 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
										text4 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text23.ToString() + "'";
										sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
										bool hasRows16 = sqlDataReader.HasRows;
										if (hasRows16)
										{
											while (sqlDataReader.Read())
											{
												string text21 = Conversions.ToString(sqlDataReader[0]);
												string text22 = Conversions.ToString(sqlDataReader[1]);
												bool flag185 = Conversions.ToDouble(text22) == 4.0;
												if (flag185)
												{
													num20 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag186 = Conversions.ToDouble(text22) == 3.0;
												if (flag186)
												{
													num21 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag187 = Conversions.ToDouble(text22) == 1.0;
												if (flag187)
												{
													num22 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag188 = Conversions.ToDouble(text22) == 2.0;
												if (flag188)
												{
													num23 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
											}
										}
										else
										{
											num24 += 0.0;
										}
									}
									sqlDataReader.Close();
								}
								bool flag189 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(dataGridViewRow2.Cells["Eliminar"].Value, true, false), Operators.CompareObjectEqual(dataGridViewRow2.Cells["Cancel."].Value, "No", false)), Operators.CompareObjectNotEqual(dataGridViewRow2.Cells["Otros"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow2.Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow2.Cells["Vales"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow2.Cells["Tarjeta"].Value, 0, false)));
								if (flag189)
								{
									num25 += Conversions.ToDouble(dataGridViewRow2.Cells["Otros"].Value);
									text4 = "Select l from H";
									sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text4);
									bool flag190 = sqlDataReader.Read();
									if (flag190)
									{
										string text24 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
										text4 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text24.ToString() + "'";
										sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
										bool hasRows17 = sqlDataReader.HasRows;
										if (hasRows17)
										{
											while (sqlDataReader.Read())
											{
												string text21 = Conversions.ToString(sqlDataReader[0]);
												string text22 = Conversions.ToString(sqlDataReader[1]);
												bool flag191 = Conversions.ToDouble(text22) == 4.0;
												if (flag191)
												{
													num20 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag192 = Conversions.ToDouble(text22) == 3.0;
												if (flag192)
												{
													num21 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag193 = Conversions.ToDouble(text22) == 1.0;
												if (flag193)
												{
													num22 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag194 = Conversions.ToDouble(text22) == 2.0;
												if (flag194)
												{
													num23 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
											}
										}
										else
										{
											num25 += 0.0;
										}
									}
									sqlDataReader.Close();
								}
								bool flag195 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(dataGridViewRow2.Cells["Eliminar"].Value, true, false), Operators.CompareObjectEqual(dataGridViewRow2.Cells["Cancel."].Value, "No", false)), Operators.CompareObjectEqual(dataGridViewRow2.Cells["Otros"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow2.Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectNotEqual(dataGridViewRow2.Cells["Vales"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow2.Cells["Tarjeta"].Value, 0, false)));
								if (flag195)
								{
									num26 += Conversions.ToDouble(dataGridViewRow2.Cells["Vales"].Value);
									text4 = "Select k from H";
									sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text4);
									bool flag196 = sqlDataReader.Read();
									if (flag196)
									{
										string text25 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
										text4 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text25.ToString() + "'";
										sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
										bool hasRows18 = sqlDataReader.HasRows;
										if (hasRows18)
										{
											while (sqlDataReader.Read())
											{
												string text21 = Conversions.ToString(sqlDataReader[0]);
												string text22 = Conversions.ToString(sqlDataReader[1]);
												bool flag197 = Conversions.ToDouble(text22) == 4.0;
												if (flag197)
												{
													num20 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag198 = Conversions.ToDouble(text22) == 3.0;
												if (flag198)
												{
													num21 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag199 = Conversions.ToDouble(text22) == 1.0;
												if (flag199)
												{
													num22 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag200 = Conversions.ToDouble(text22) == 2.0;
												if (flag200)
												{
													num23 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
											}
										}
										else
										{
											num26 += 0.0;
										}
									}
									sqlDataReader.Close();
								}
								bool flag201 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(dataGridViewRow2.Cells["Eliminar"].Value, true, false), Operators.CompareObjectEqual(dataGridViewRow2.Cells["Cancel."].Value, "No", false)), Operators.CompareObjectEqual(dataGridViewRow2.Cells["Otros"].Value, 0, false)), Operators.CompareObjectNotEqual(dataGridViewRow2.Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow2.Cells["Vales"].Value, 0, false)), Operators.CompareObjectNotEqual(dataGridViewRow2.Cells["Tarjeta"].Value, 0, false)));
								if (flag201)
								{
									num19 += Conversions.ToDouble(dataGridViewRow2.Cells["Efectivo"].Value);
									num24 += Conversions.ToDouble(dataGridViewRow2.Cells["Tarjeta"].Value);
									text4 = "Select m from H";
									sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text4);
									bool flag202 = sqlDataReader.Read();
									if (flag202)
									{
										string text26 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
										text4 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text26.ToString() + "'";
										sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
										bool hasRows19 = sqlDataReader.HasRows;
										if (hasRows19)
										{
											while (sqlDataReader.Read())
											{
												string text21 = Conversions.ToString(sqlDataReader[0]);
												string text22 = Conversions.ToString(sqlDataReader[1]);
												bool flag203 = Conversions.ToDouble(text22) == 4.0;
												if (flag203)
												{
													num20 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag204 = Conversions.ToDouble(text22) == 3.0;
												if (flag204)
												{
													num21 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag205 = Conversions.ToDouble(text22) == 1.0;
												if (flag205)
												{
													num22 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag206 = Conversions.ToDouble(text22) == 2.0;
												if (flag206)
												{
													num23 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
											}
										}
										else
										{
											num24 += 0.0;
											num19 += 0.0;
										}
									}
									sqlDataReader.Close();
								}
								bool flag207 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(dataGridViewRow2.Cells["Eliminar"].Value, true, false), Operators.CompareObjectEqual(dataGridViewRow2.Cells["Cancel."].Value, "No", false)), Operators.CompareObjectEqual(dataGridViewRow2.Cells["Otros"].Value, 0, false)), Operators.CompareObjectNotEqual(dataGridViewRow2.Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectNotEqual(dataGridViewRow2.Cells["Vales"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow2.Cells["Tarjeta"].Value, 0, false)));
								if (flag207)
								{
									num19 += Conversions.ToDouble(dataGridViewRow2.Cells["Efectivo"].Value);
									num26 += Conversions.ToDouble(dataGridViewRow2.Cells["Vales"].Value);
									text4 = "Select m from H";
									sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text4);
									bool flag208 = sqlDataReader.Read();
									if (flag208)
									{
										string text26 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
										text4 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text26.ToString() + "'";
										sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
										bool hasRows20 = sqlDataReader.HasRows;
										if (hasRows20)
										{
											while (sqlDataReader.Read())
											{
												string text21 = Conversions.ToString(sqlDataReader[0]);
												string text22 = Conversions.ToString(sqlDataReader[1]);
												bool flag209 = Conversions.ToDouble(text22) == 4.0;
												if (flag209)
												{
													num20 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag210 = Conversions.ToDouble(text22) == 3.0;
												if (flag210)
												{
													num21 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag211 = Conversions.ToDouble(text22) == 1.0;
												if (flag211)
												{
													num22 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag212 = Conversions.ToDouble(text22) == 2.0;
												if (flag212)
												{
													num23 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
											}
										}
										else
										{
											num26 += 0.0;
											num19 += 0.0;
										}
									}
									sqlDataReader.Close();
								}
								bool flag213 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(dataGridViewRow2.Cells["Eliminar"].Value, true, false), Operators.CompareObjectEqual(dataGridViewRow2.Cells["Cancel."].Value, "No", false)), Operators.CompareObjectNotEqual(dataGridViewRow2.Cells["Otros"].Value, 0, false)), Operators.CompareObjectNotEqual(dataGridViewRow2.Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow2.Cells["Vales"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow2.Cells["Tarjeta"].Value, 0, false)));
								if (flag213)
								{
									num19 += Conversions.ToDouble(dataGridViewRow2.Cells["Efectivo"].Value);
									num25 += Conversions.ToDouble(dataGridViewRow2.Cells["Otros"].Value);
									text4 = "Select m from H";
									sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text4);
									bool flag214 = sqlDataReader.Read();
									if (flag214)
									{
										string text26 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
										text4 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text26.ToString() + "'";
										sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
										bool hasRows21 = sqlDataReader.HasRows;
										if (hasRows21)
										{
											while (sqlDataReader.Read())
											{
												string text21 = Conversions.ToString(sqlDataReader[0]);
												string text22 = Conversions.ToString(sqlDataReader[1]);
												bool flag215 = Conversions.ToDouble(text22) == 4.0;
												if (flag215)
												{
													num20 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag216 = Conversions.ToDouble(text22) == 3.0;
												if (flag216)
												{
													num21 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag217 = Conversions.ToDouble(text22) == 1.0;
												if (flag217)
												{
													num22 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag218 = Conversions.ToDouble(text22) == 2.0;
												if (flag218)
												{
													num23 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
											}
										}
										else
										{
											num25 += 0.0;
											num19 += 0.0;
										}
									}
									sqlDataReader.Close();
								}
								bool flag219 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(dataGridViewRow2.Cells["Eliminar"].Value, true, false), Operators.CompareObjectEqual(dataGridViewRow2.Cells["Cancel."].Value, "No", false)), Operators.CompareObjectEqual(dataGridViewRow2.Cells["Otros"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow2.Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectNotEqual(dataGridViewRow2.Cells["Vales"].Value, 0, false)), Operators.CompareObjectNotEqual(dataGridViewRow2.Cells["Tarjeta"].Value, 0, false)));
								if (flag219)
								{
									num24 += Conversions.ToDouble(dataGridViewRow2.Cells["Tarjeta"].Value);
									num26 += Conversions.ToDouble(dataGridViewRow2.Cells["Vales"].Value);
									text4 = "Select m from H";
									sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text4);
									bool flag220 = sqlDataReader.Read();
									if (flag220)
									{
										string text26 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
										text4 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text26.ToString() + "'";
										sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
										bool hasRows22 = sqlDataReader.HasRows;
										if (hasRows22)
										{
											while (sqlDataReader.Read())
											{
												string text21 = Conversions.ToString(sqlDataReader[0]);
												string text22 = Conversions.ToString(sqlDataReader[1]);
												bool flag221 = Conversions.ToDouble(text22) == 4.0;
												if (flag221)
												{
													num20 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag222 = Conversions.ToDouble(text22) == 3.0;
												if (flag222)
												{
													num21 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag223 = Conversions.ToDouble(text22) == 1.0;
												if (flag223)
												{
													num22 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag224 = Conversions.ToDouble(text22) == 2.0;
												if (flag224)
												{
													num23 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
											}
										}
										else
										{
											num24 += 0.0;
											num26 += 0.0;
										}
									}
									sqlDataReader.Close();
								}
								bool flag225 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(dataGridViewRow2.Cells["Eliminar"].Value, true, false), Operators.CompareObjectEqual(dataGridViewRow2.Cells["Cancel."].Value, "No", false)), Operators.CompareObjectNotEqual(dataGridViewRow2.Cells["Otros"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow2.Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow2.Cells["Vales"].Value, 0, false)), Operators.CompareObjectNotEqual(dataGridViewRow2.Cells["Tarjeta"].Value, 0, false)));
								if (flag225)
								{
									num24 += Conversions.ToDouble(dataGridViewRow2.Cells["Tarjeta"].Value);
									num25 += Conversions.ToDouble(dataGridViewRow2.Cells["Otros"].Value);
									text4 = "Select m from H";
									sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text4);
									bool flag226 = sqlDataReader.Read();
									if (flag226)
									{
										string text26 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
										text4 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text26.ToString() + "'";
										sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
										bool hasRows23 = sqlDataReader.HasRows;
										if (hasRows23)
										{
											while (sqlDataReader.Read())
											{
												string text21 = Conversions.ToString(sqlDataReader[0]);
												string text22 = Conversions.ToString(sqlDataReader[1]);
												bool flag227 = Conversions.ToDouble(text22) == 4.0;
												if (flag227)
												{
													num20 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag228 = Conversions.ToDouble(text22) == 3.0;
												if (flag228)
												{
													num21 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag229 = Conversions.ToDouble(text22) == 1.0;
												if (flag229)
												{
													num22 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag230 = Conversions.ToDouble(text22) == 2.0;
												if (flag230)
												{
													num23 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
											}
										}
										else
										{
											num25 += 0.0;
											num24 += 0.0;
										}
									}
									sqlDataReader.Close();
								}
								bool flag231 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(dataGridViewRow2.Cells["Eliminar"].Value, true, false), Operators.CompareObjectEqual(dataGridViewRow2.Cells["Cancel."].Value, "No", false)), Operators.CompareObjectNotEqual(dataGridViewRow2.Cells["Otros"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow2.Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectNotEqual(dataGridViewRow2.Cells["Vales"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow2.Cells["Tarjeta"].Value, 0, false)));
								if (flag231)
								{
									num26 += Conversions.ToDouble(dataGridViewRow2.Cells["Vales"].Value);
									num25 += Conversions.ToDouble(dataGridViewRow2.Cells["Otros"].Value);
									text4 = "Select m from H";
									sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text4);
									bool flag232 = sqlDataReader.Read();
									if (flag232)
									{
										string text26 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
										text4 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text26.ToString() + "'";
										sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
										bool hasRows24 = sqlDataReader.HasRows;
										if (hasRows24)
										{
											while (sqlDataReader.Read())
											{
												string text21 = Conversions.ToString(sqlDataReader[0]);
												string text22 = Conversions.ToString(sqlDataReader[1]);
												bool flag233 = Conversions.ToDouble(text22) == 4.0;
												if (flag233)
												{
													num20 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag234 = Conversions.ToDouble(text22) == 3.0;
												if (flag234)
												{
													num21 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag235 = Conversions.ToDouble(text22) == 1.0;
												if (flag235)
												{
													num22 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag236 = Conversions.ToDouble(text22) == 2.0;
												if (flag236)
												{
													num23 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
											}
										}
										else
										{
											num25 += 0.0;
											num26 += 0.0;
										}
									}
									sqlDataReader.Close();
								}
								num27 += Conversions.ToDouble(dataGridViewRow2.Cells["Propina"].Value);
								bool flag237 = Operators.ConditionalCompareObjectEqual(dataGridViewRow2.Cells["Facturado"].Value, "Si", false);
								if (flag237)
								{
									num28 += Conversions.ToDouble(dataGridViewRow2.Cells["Total Original"].Value) - this.PrecioNuevo;
								}
								checked
								{
									num2++;
								}
							}
							else
							{
								dataGridViewRow2.DefaultCellStyle.BackColor = Color.White;
								dataGridViewRow2.Cells["Eliminar"].Value = false;
							}
							bool flag238 = Conversions.ToBoolean(Operators.AndObject(this.CheckBoxCuentasCanceladas.Checked, Operators.CompareObjectEqual(dataGridViewRow2.Cells["Cancel."].Value, "Si", false)));
							checked
							{
								if (flag238)
								{
									dataGridViewRow2.DefaultCellStyle.BackColor = Color.Red;
									dataGridViewRow2.Cells["Eliminar"].Value = true;
									dataGridViewRow2.Cells[11].Value = this.PrecioNuevo.ToString();
									num2++;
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
				bool @checked = this.chkEliminaProp.Checked;
				if (@checked)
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
					bool hasRows25 = sqlDataReader.HasRows;
					if (hasRows25)
					{
						double num29 = Conversions.ToDouble(sqlDataReader[0]);
					}
					sqlDataReader.Close();
				}
				bool checked2 = this.chkEliminaRet.Checked;
				if (checked2)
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
					bool hasRows26 = sqlDataReader.HasRows;
					if (hasRows26)
					{
						double num30 = Conversions.ToDouble(sqlDataReader[0]);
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
				bool hasRows27 = sqlDataReader.HasRows;
				if (hasRows27)
				{
					double num31 = Conversions.ToDouble(sqlDataReader[0]);
				}
				sqlDataReader.Close();
				bool flag239 = Operators.CompareString(text3, "Todas", false) == 0;
				double num32 = default(double);
				if (flag239)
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
					bool hasRows28 = sqlDataReader.HasRows;
					if (hasRows28)
					{
						num32 = Conversions.ToDouble(sqlDataReader[0]);
					}
					sqlDataReader.Close();
				}
				bool flag240 = Operators.CompareString(text3, "Todas", false) != 0;
				if (flag240)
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
					bool hasRows29 = sqlDataReader.HasRows;
					if (hasRows29)
					{
						num32 = Conversions.ToDouble(sqlDataReader[0]);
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
					"' and tipo = 1 "
				});
				sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
				sqlDataReader.Read();
				bool hasRows30 = sqlDataReader.HasRows;
				double num33 = default(double);
				if (hasRows30)
				{
					num33 = Conversions.ToDouble(sqlDataReader[0]);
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
				bool hasRows31 = sqlDataReader.HasRows;
				double num34 = default(double);
				if (hasRows31)
				{
					num34 = Conversions.ToDouble(sqlDataReader[0]);
				}
				sqlDataReader.Close();
				bool flag241 = Operators.CompareString(text3, "Todas", false) == 0;
				double num35 = default(double);
				double num36 = default(double);
				if (flag241)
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
						"' and facturado = '1'  and cancelado='0' "
					});
					sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
					sqlDataReader.Read();
					bool hasRows32 = sqlDataReader.HasRows;
					if (hasRows32)
					{
						num35 = Conversions.ToDouble(sqlDataReader[0]);
						num36 = Conversions.ToDouble(sqlDataReader[0]);
						this.lblventaFacturada.Text = "$ " + num36.ToString("N2");
					}
					sqlDataReader.Close();
				}
				bool flag242 = Operators.CompareString(text3, "Todas", false) != 0;
				if (flag242)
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
						"'  and cancelado='0'"
					});
					sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
					sqlDataReader.Read();
					bool hasRows33 = sqlDataReader.HasRows;
					if (hasRows33)
					{
						num35 = Conversions.ToDouble(sqlDataReader[0]);
						num36 = Conversions.ToDouble(sqlDataReader[0]);
						this.lblventaFacturada.Text = "$ " + num36.ToString("N2");
					}
					sqlDataReader.Close();
				}
				bool flag243 = Operators.CompareString(text3, "Todas", false) == 0;
				double num37 = default(double);
				if (flag243)
				{
					text4 = string.Concat(new string[]
					{
						"select case when sum(tarjeta) is null Then 0 else sum(tarjeta ) end from cheques where idturno in (\r\n                    SELECT idturno FROM turnos \r\n                    WHERE turnos.apertura BETWEEN '",
						text,
						"' AND '",
						text2,
						"' AND \r\n                    cierre is not null and idempresa='",
						Tools.id_Empresa,
						"'  and cancelado='0')\r\n                    and idempresa='",
						Tools.id_Empresa,
						"'"
					});
					sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
					sqlDataReader.Read();
					bool hasRows34 = sqlDataReader.HasRows;
					if (hasRows34)
					{
						num37 = Conversions.ToDouble(sqlDataReader[0]);
					}
					sqlDataReader.Close();
				}
				bool flag244 = Operators.CompareString(text3, "Todas", false) != 0;
				if (flag244)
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
						"'  and cancelado='0'"
					});
					sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
					sqlDataReader.Read();
					bool hasRows35 = sqlDataReader.HasRows;
					if (hasRows35)
					{
						num37 = Conversions.ToDouble(sqlDataReader[0]);
					}
					sqlDataReader.Close();
				}
				bool flag245 = Operators.CompareString(text3, "Todas", false) == 0;
				double num38 = default(double);
				if (flag245)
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
						"'  and cancelado='0'"
					});
					sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
					sqlDataReader.Read();
					bool hasRows36 = sqlDataReader.HasRows;
					if (hasRows36)
					{
						num38 = Conversions.ToDouble(sqlDataReader[0]);
					}
					sqlDataReader.Close();
				}
				bool flag246 = Operators.CompareString(text3, "Todas", false) != 0;
				if (flag246)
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
						"'  and cancelado='0'"
					});
					sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
					sqlDataReader.Read();
					bool hasRows37 = sqlDataReader.HasRows;
					if (hasRows37)
					{
						num38 = Conversions.ToDouble(sqlDataReader[0]);
					}
					sqlDataReader.Close();
				}
				bool flag247 = Operators.CompareString(text3, "Todas", false) == 0;
				double num39 = default(double);
				if (flag247)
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
						"'  and cancelado='0'"
					});
					sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
					sqlDataReader.Read();
					bool hasRows38 = sqlDataReader.HasRows;
					if (hasRows38)
					{
						num39 = Conversions.ToDouble(sqlDataReader[0]);
					}
					sqlDataReader.Close();
				}
				bool flag248 = Operators.CompareString(text3, "Todas", false) != 0;
				if (flag248)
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
					bool hasRows39 = sqlDataReader.HasRows;
					if (hasRows39)
					{
						num39 = Conversions.ToDouble(sqlDataReader[0]);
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
				bool hasRows40 = sqlDataReader.HasRows;
				double num40 = default(double);
				if (hasRows40)
				{
					num40 = Conversions.ToDouble(sqlDataReader[0]);
				}
				sqlDataReader.Close();
				this.lblcortetarjetaanterior.Text = "$ " + num37.ToString("N2");
				this.lblcorteefectivoanterior.Text = "$ " + num14.ToString("N2");
				this.lblcorteanteriorvales.Text = "$ " + num39.ToString("N2");
				this.lblcorteanteriorotros.Text = "$ " + num38.ToString("N2");
				this.lblcorteanteriordepositosenefectivo.Text = "$ " + num34.ToString("N2");
				this.lblcorteanteriorretirosefectivo.Text = "$ " + num33.ToString("N2");
				this.lblcorteanteriorpropinas.Text = "$ " + num32.ToString("N2");
				this.lblcorteanteriorsaldo.Text = "$ " + (num14 + num37 + num38 + num39 + num34 - num33 - num32 + num40).ToString("N2");
				this.lblcorteanteriorefectivofinal.Text = "$ " + (num14 + num34 - num33 - num32 + num40).ToString("N2");
				this.lblcortefondoinicialanterior.Text = "$ " + num40.ToString("N2");
				bool checked3 = this.CheckBoxfondocaja.Checked;
				if (checked3)
				{
					this.lblfondoinicialnuevo.Text = "$ 0.00";
				}
				else
				{
					this.lblfondoinicialnuevo.Text = "$ " + num40.ToString("N2");
				}
				this.txtVales.Text = "$ " + num39.ToString("N2");
				this.txtdifvales.Text = "$ " + (num39 - num26 - num21).ToString("N2");
				this.txtVentasOtros.Text = "$ " + num38.ToString("N2");
				this.txtdifotros.Text = "$ " + (num38 - num25 - num20).ToString("N2");
				this.txtVentaTarjeta.Text = "$ " + num37.ToString("N2");
				this.txtDifTarjeta.Text = "$ " + (num37 - num24 - num23).ToString("N2");
				this.txtDepositos.Text = "$ " + num34.ToString("N2");
				this.txtretirostotal.Text = "$ " + num33.ToString("N2");
				this.txtTotalPropinas.Text = "$ " + num32.ToString("N2");
				this.txttotalnuevopropinas.Text = "$ " + (num32 - num27).ToString("N2");
				this.txtCuentasModificar.Text = num2.ToString();
				this.txtCuentasTotal.Text = num.ToString();
				this.txtImpAnterior.Text = "$ " + num12.ToString("N2");
				this.txtImpNuevo.Text = "$ " + (num12 - num17).ToString("N2");
				this.txtEfectivoAnt.Text = "$ " + num14.ToString("N2");
				this.txtEfectivoFiscal.Text = "$ " + (num14 - num19 - num22).ToString("N2");
				this.txtDifImporte.Text = "$ " + num17.ToString("N2");
				this.txtDifPorcen.Text = "% " + (100.0 / Conversions.ToDouble(this.txtImpAnterior.Text) * Conversions.ToDouble(this.txtDifImporte.Text)).ToString("N2");
				this.txtObjetivo.Text = "$ " + num16.ToString("N2");
				bool flag249 = !this.chkEliminaRet.Checked;
				if (flag249)
				{
					this.lblcortenuevodepositos.Text = "$ " + num34.ToString("N2");
					this.lblcortenuevoretiros.Text = "$ " + num33.ToString("N2");
				}
				else
				{
					this.lblcortenuevodepositos.Text = "$ 0.00";
					this.lblcortenuevoretiros.Text = "$ 0.00";
				}
				bool flag250 = !this.chkEliminaProp.Checked;
				if (flag250)
				{
					this.lblpropinascortenuevo.Text = "$ " + (num32 - num27).ToString("N2");
				}
				else
				{
					this.lblpropinascortenuevo.Text = "$ 0.00";
				}
				double num41 = num12 - num36;
				this.lblventasinfacturarcorte.Text = "$ " + num41.ToString("N2");
				this.lblfacturapub.Text = "$ " + num41.ToString("N2");
				double num42 = Conversions.ToDouble(this.txtImpNuevo.Text);
				this.txtVentaFacturada.Text = "$ " + (num35 - num28).ToString("N2");
				double num43 = Conversions.ToDouble(this.txtVentaFacturada.Text);
				this.txtFacturaPUB.Text = "$ " + (num42 - num43).ToString("N2");
				this.txtventasinfacturar.Text = "$ " + (num42 - num43).ToString("N2");
				double num44 = Conversions.ToDouble(this.txtdifvales.Text);
				this.lblcortenuevovales.Text = "$ " + num44.ToString("N2");
				double num45 = Conversions.ToDouble(this.txtdifotros.Text);
				this.lblcortenuevotros.Text = "$ " + num45.ToString("N2");
				double num46 = Conversions.ToDouble(this.txtDifTarjeta.Text);
				this.lblcortetarjetanuevo.Text = "$ " + num46.ToString("N2");
				double num47 = Conversions.ToDouble(this.txtEfectivoFiscal.Text);
				this.lblcorteefectivonuevo.Text = "$ " + num47.ToString("N2");
				double num48 = Conversions.ToDouble(this.lblpropinascortenuevo.Text);
				double num49 = Conversions.ToDouble(this.lblcortenuevoretiros.Text);
				double num50 = Conversions.ToDouble(this.lblcortenuevodepositos.Text);
				double num51 = Conversions.ToDouble(this.lblfondoinicialnuevo.Text);
				this.lblsaldofinarlcortenuevo.Text = "$ " + (num47 + num46 + num45 + num44 - num48 - num49 + num50 + num51).ToString("N2");
				this.lblEfectivonuevocorte.Text = "$ " + (num47 - num48 - num49 + num50 + num51).ToString("N2");
				this.txtEfectivoCaja.Text = "$ " + (num47 - num48 - num49 + num50 + num51).ToString("N2");
				this.DifPorcentajeSin = (100.0 / Conversions.ToDouble(this.txtImpAnterior.Text) * Conversions.ToDouble(this.txtDifImporte.Text)).ToString("N2");
				this.lblventafacturanew.Text = this.txtVentaFacturada.Text;
				this.lblventasinfacturarnew.Text = this.txtventasinfacturar.Text;
				this.lblfacturapubnew.Text = this.txtFacturaPUB.Text;
				bool flag251 = (Conversions.ToDouble(this.txtMinimo.Text) == 0.0) & (Conversions.ToDouble(this.txtDescto.Text) == 0.0);
				if (flag251)
				{
					this.dgvNotas.Columns[18].Visible = false;
				}
				else
				{
					bool flag252 = (Conversions.ToDouble(this.txtMinimo.Text) != 0.0) & (Conversions.ToDouble(this.txtDescto.Text) == 0.0);
					if (flag252)
					{
						this.dgvNotas.Columns[18].Visible = true;
					}
					else
					{
						bool flag253 = (Conversions.ToDouble(this.txtMinimo.Text) == 0.0) & (Conversions.ToDouble(this.txtDescto.Text) != 0.0);
						if (flag253)
						{
							this.dgvNotas.Columns[18].Visible = true;
						}
					}
				}
				try
				{
					foreach (object obj3 in ((IEnumerable)this.dgvNotas.Rows))
					{
						DataGridViewRow dataGridViewRow3 = (DataGridViewRow)obj3;
						bool flag254 = Operators.ConditionalCompareObjectEqual(dataGridViewRow3.Cells["Total Original"].Value, 0, false);
						if (flag254)
						{
							dataGridViewRow3.DefaultCellStyle.BackColor = Color.LightBlue;
							dataGridViewRow3.Cells["Eliminar"].Value = false;
							dataGridViewRow3.Cells["Total con Prod. Eliminados"].Value = 0;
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
				bool flag255 = Conversions.ToDouble(this.txtCuentasModificar.Text) != 0.0;
				if (flag255)
				{
					this.btnAplicar.Enabled = true;
				}
				bool flag256 = Operators.CompareString(this.txtCuentasTotal.Text, "0", false) == 0;
				if (flag256)
				{
					Interaction.MsgBox("No hay cuentas para modificar en le periodo seleccionado, intenta nuevamente con otro periodo o contacta a tu administrador del sistema!", MsgBoxStyle.OkOnly, null);
				}
				this.SacandoDiferencias();
				this.dgvNotas.ClearSelection();
			}
			bool flag257 = Operators.CompareString(this.lblTipoArchivo.Text, "ARCHIVO FISCAL", false) == 0;
			if (flag257)
			{
				string text4 = "SELECT ac FROM H";
				SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text4);
				bool flag258 = sqlDataReader.Read();
				if (flag258)
				{
					string text5 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
					bool flag259 = Operators.CompareString(text5, "1", false) == 0;
					if (flag259)
					{
						bool flag260 = Operators.CompareString(text3, "Todas", false) == 0;
						if (flag260)
						{
							text4 = "SELECT c from H";
							sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text4);
							bool flag261 = sqlDataReader.Read();
							if (flag261)
							{
								this.PrecioNuevo = Conversions.ToDouble(Tools.Desencriptar(sqlDataReader[0].ToString().Trim()));
								text4 = string.Concat(new string[]
								{
									"SELECT folio,numcheque,fecha,cancelado,facturado, \r\n                    folionotadeconsumo,impresiones,descuento,total,efectivo,\r\n                    tarjeta,vales,otros,notadeconsumo,totalarticulos , (select c from ",
									Tools.BaseDatos_Modulo,
									".dbo.h) as PrecioNuevo, idmesero , estacion , idturno ,propinafoliomovtocaja,propina,seriefolio,mesa  from chequesf \r\n\t\t\t\t\t\r\n                    where idturno in (\r\n                    SELECT idturno FROM turnosf \r\n                    WHERE turnosf.apertura BETWEEN '",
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
								bool hasRows41 = sqlDataReader.HasRows;
								if (hasRows41)
								{
									checked
									{
										while (sqlDataReader.Read())
										{
											bool flag262 = Operators.ConditionalCompareObjectLessEqual(this.iFolioInicial, 0, false);
											if (flag262)
											{
												this.iFolioInicial = RuntimeHelpers.GetObjectValue(sqlDataReader[0]);
												this.iNumChequeInicial = RuntimeHelpers.GetObjectValue(sqlDataReader[1]);
											}
											string text6 = Conversions.ToString(sqlDataReader[0]);
											int num3 = Conversions.ToInteger(sqlDataReader[1]);
											string text7 = Conversions.ToString(sqlDataReader[2]);
											bool flag263 = Operators.ConditionalCompareObjectEqual(sqlDataReader[3], true, false);
											string text8;
											if (flag263)
											{
												text8 = "Si";
											}
											else
											{
												text8 = "No";
											}
											bool flag264 = Operators.ConditionalCompareObjectEqual(sqlDataReader[4], true, false);
											string text9;
											if (flag264)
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
											this.idmesero = Conversions.ToString(sqlDataReader[16]);
											this.estacion = Conversions.ToString(sqlDataReader[17]);
											this.FechaTicket = Conversions.ToDate(sqlDataReader[2]);
											this.idTurnoTicket = Conversions.ToString(sqlDataReader[18]);
											double num9 = Conversions.ToDouble(sqlDataReader[19]);
											double num10 = Conversions.ToDouble(sqlDataReader[20]);
											string text27 = Conversions.ToString(sqlDataReader[21]);
											string text16 = Conversions.ToString(sqlDataReader[22]);
											bool flag265 = this.chkTarjCred.Checked & (num6 > 0.0);
											if (flag265)
											{
												flag11 = true;
											}
											bool flag266 = this.chkVales.Checked & (num7 > 0.0);
											if (flag266)
											{
												flag11 = true;
											}
											bool flag267 = this.chkFacturada.Checked & (Operators.CompareString(text9, "Si", false) == 0);
											if (flag267)
											{
												flag11 = true;
											}
											bool flag268 = this.chkOtros.Checked & (num8 > 0.0);
											if (flag268)
											{
												flag11 = true;
											}
											bool flag269 = this.chkEfectivo.Checked & (num5 > 0.0);
											if (flag269)
											{
												flag11 = true;
											}
											bool flag270 = this.chkCtasCortesia.Checked & (Operators.CompareString(text12, "100", false) == 0);
											if (flag270)
											{
												flag11 = true;
											}
											bool flag271 = this.chkNotaConsumo.Checked & (Operators.CompareString(text10, "0", false) != 0);
											if (flag271)
											{
												flag11 = true;
											}
											bool flag272 = !this.chkTarjCred.Checked & (num6 > 0.0);
											if (flag272)
											{
												flag11 = false;
											}
											bool flag273 = !this.chkVales.Checked & (num7 > 0.0);
											if (flag273)
											{
												flag11 = false;
											}
											bool flag274 = !this.chkFacturada.Checked & (Operators.CompareString(text9, "Si", false) == 0);
											if (flag274)
											{
												flag11 = false;
											}
											bool flag275 = !this.chkOtros.Checked & (num8 > 0.0);
											if (flag275)
											{
												flag11 = false;
											}
											bool flag276 = !this.chkEfectivo.Checked & (num5 > 0.0);
											if (flag276)
											{
												flag11 = false;
											}
											bool flag277 = !this.chkCtasCortesia.Checked & (Operators.CompareString(text12, "100", false) == 0);
											if (flag277)
											{
												flag11 = false;
											}
											bool flag278 = !this.chkNotaConsumo.Checked & (Operators.CompareString(text10, "0", false) != 0);
											if (flag278)
											{
												flag11 = false;
											}
											bool flag279 = this.chkReimpresas.Checked & (Conversions.ToDouble(text11) > 1.0);
											if (flag279)
											{
												flag11 = false;
											}
											bool flag280 = this.CheckBoxCuentasCanceladas.Checked & (Operators.CompareString(text8, "Si", false) == 0);
											if (flag280)
											{
												flag11 = true;
											}
											bool flag281 = !this.CheckBoxCuentasCanceladas.Checked & (Operators.CompareString(text8, "Si", false) == 0);
											if (flag281)
											{
												flag11 = false;
											}
											bool flag282 = Operators.CompareString(this.txtMinimo.Text, "", false) != 0;
											if (flag282)
											{
											}
											this.dgvNotas.Rows.Add(new object[]
											{
												text6, text27, num3, text10, text16, text7, text8, text9, text12, num4,
												text14, "0", num5, num6, num7, num8, num9, num10, flag11
											});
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
										bool flag283 = sqlDataReader.Read();
										if (flag283)
										{
											num11 = Conversions.ToDouble(sqlDataReader[0]);
										}
									}
									num12 += num11;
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
									bool flag284 = sqlDataReader.Read();
									if (flag284)
									{
										num13 = Conversions.ToDouble(sqlDataReader[0]);
									}
									num14 += num13;
								}
							}
							sqlDataReader.Close();
						}
						bool flag285 = Operators.CompareString(text3, "Todas", false) != 0;
						if (flag285)
						{
							text4 = "SELECT c from H";
							sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text4);
							bool flag286 = sqlDataReader.Read();
							if (flag286)
							{
								this.PrecioNuevo = Conversions.ToDouble(Tools.Desencriptar(sqlDataReader[0].ToString().Trim()));
								text4 = string.Concat(new string[]
								{
									"SELECT folio,numcheque,fecha,cancelado,facturado, \r\n                    folionotadeconsumo,impresiones,descuento,total,efectivo,\r\n                    tarjeta,vales,otros,notadeconsumo,totalarticulos , (select c from ",
									Tools.BaseDatos_Modulo,
									".dbo.h) as PrecioNuevo, idmesero , estacion , idturno ,propinafoliomovtocaja,propina,seriefolio,mesa  from chequesf \r\n\t\t\t\t\t\r\n                    where idturno in (\r\n                    SELECT idturno FROM turnosf \r\n                    WHERE turnosf.apertura BETWEEN '",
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
								bool hasRows42 = sqlDataReader.HasRows;
								if (hasRows42)
								{
									checked
									{
										while (sqlDataReader.Read())
										{
											bool flag287 = Operators.ConditionalCompareObjectLessEqual(this.iFolioInicial, 0, false);
											if (flag287)
											{
												this.iFolioInicial = RuntimeHelpers.GetObjectValue(sqlDataReader[0]);
												this.iNumChequeInicial = RuntimeHelpers.GetObjectValue(sqlDataReader[1]);
											}
											string text6 = Conversions.ToString(sqlDataReader[0]);
											int num3 = Conversions.ToInteger(sqlDataReader[1]);
											string text7 = Conversions.ToString(sqlDataReader[2]);
											bool flag288 = Operators.ConditionalCompareObjectEqual(sqlDataReader[3], true, false);
											string text8;
											if (flag288)
											{
												text8 = "Si";
											}
											else
											{
												text8 = "No";
											}
											bool flag289 = Operators.ConditionalCompareObjectEqual(sqlDataReader[4], true, false);
											string text9;
											if (flag289)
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
											this.idmesero = Conversions.ToString(sqlDataReader[16]);
											this.estacion = Conversions.ToString(sqlDataReader[17]);
											this.FechaTicket = Conversions.ToDate(sqlDataReader[2]);
											this.idTurnoTicket = Conversions.ToString(sqlDataReader[18]);
											double num9 = Conversions.ToDouble(sqlDataReader[19]);
											double num10 = Conversions.ToDouble(sqlDataReader[20]);
											string text28 = Conversions.ToString(sqlDataReader[21]);
											string text16 = Conversions.ToString(sqlDataReader[22]);
											bool flag290 = this.chkTarjCred.Checked & (num6 > 0.0);
											if (flag290)
											{
												flag11 = true;
											}
											bool flag291 = this.chkVales.Checked & (num7 > 0.0);
											if (flag291)
											{
												flag11 = true;
											}
											bool flag292 = this.chkFacturada.Checked & (Operators.CompareString(text9, "Si", false) == 0);
											if (flag292)
											{
												flag11 = true;
											}
											bool flag293 = this.chkOtros.Checked & (num8 > 0.0);
											if (flag293)
											{
												flag11 = true;
											}
											bool flag294 = this.chkEfectivo.Checked & (num5 > 0.0);
											if (flag294)
											{
												flag11 = true;
											}
											bool flag295 = this.chkCtasCortesia.Checked & (Operators.CompareString(text12, "100", false) == 0);
											if (flag295)
											{
												flag11 = true;
											}
											bool flag296 = this.chkNotaConsumo.Checked & (Operators.CompareString(text10, "0", false) != 0);
											if (flag296)
											{
												flag11 = true;
											}
											bool flag297 = !this.chkTarjCred.Checked & (num6 > 0.0);
											if (flag297)
											{
												flag11 = false;
											}
											bool flag298 = !this.chkVales.Checked & (num7 > 0.0);
											if (flag298)
											{
												flag11 = false;
											}
											bool flag299 = !this.chkFacturada.Checked & (Operators.CompareString(text9, "Si", false) == 0);
											if (flag299)
											{
												flag11 = false;
											}
											bool flag300 = !this.chkOtros.Checked & (num8 > 0.0);
											if (flag300)
											{
												flag11 = false;
											}
											bool flag301 = !this.chkEfectivo.Checked & (num5 > 0.0);
											if (flag301)
											{
												flag11 = false;
											}
											bool flag302 = !this.chkCtasCortesia.Checked & (Operators.CompareString(text12, "100", false) == 0);
											if (flag302)
											{
												flag11 = false;
											}
											bool flag303 = !this.chkNotaConsumo.Checked & (Operators.CompareString(text10, "0", false) != 0);
											if (flag303)
											{
												flag11 = false;
											}
											bool flag304 = this.chkReimpresas.Checked & (Conversions.ToDouble(text11) > 1.0);
											if (flag304)
											{
												flag11 = false;
											}
											bool flag305 = this.CheckBoxCuentasCanceladas.Checked & (Operators.CompareString(text8, "Si", false) == 0);
											if (flag305)
											{
												flag11 = true;
											}
											bool flag306 = !this.CheckBoxCuentasCanceladas.Checked & (Operators.CompareString(text8, "Si", false) == 0);
											if (flag306)
											{
												flag11 = false;
											}
											bool flag307 = Operators.CompareString(this.txtMinimo.Text, "", false) != 0;
											if (flag307)
											{
											}
											this.dgvNotas.Rows.Add(new object[]
											{
												text6, text28, num3, text10, text16, text7, text8, text9, text12, num4,
												text14, "0", num5, num6, num7, num8, num9, num10, flag11
											});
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
											text3,
											"'"
										});
										sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
										bool flag308 = sqlDataReader.Read();
										if (flag308)
										{
											num11 = Conversions.ToDouble(sqlDataReader[0]);
										}
									}
									num12 += num11;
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
										text3,
										"'"
									});
									sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
									bool flag309 = sqlDataReader.Read();
									if (flag309)
									{
										num13 = Conversions.ToDouble(sqlDataReader[0]);
									}
									num14 += num13;
								}
							}
							sqlDataReader.Close();
						}
					}
					bool flag310 = Conversions.ToDouble(text5) == 0.0;
					if (flag310)
					{
						bool flag311 = Operators.CompareString(text3, "Todas", false) == 0;
						if (flag311)
						{
							text4 = "SELECT c from H";
							sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text4);
							bool flag312 = sqlDataReader.Read();
							if (flag312)
							{
								this.PrecioNuevo = Conversions.ToDouble(Tools.Desencriptar(sqlDataReader[0].ToString().Trim()));
								text4 = string.Concat(new string[]
								{
									"SELECT folio,numcheque,fecha,cancelado,facturado, \r\n                    folionotadeconsumo,impresiones,descuento,total,efectivo,\r\n                    tarjeta,vales,otros,notadeconsumo,totalarticulos , (select c from ",
									Tools.BaseDatos_Modulo,
									".dbo.h) as PrecioNuevo, idmesero , estacion , idturno ,propinafoliomovtocaja,propina,seriefolio,mesa  from chequesf \r\n\t\t\t\t\t\r\n                    where idturno in (\r\n                    SELECT idturno FROM turnosf \r\n                    WHERE turnosf.apertura BETWEEN '",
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
								bool hasRows43 = sqlDataReader.HasRows;
								if (hasRows43)
								{
									checked
									{
										while (sqlDataReader.Read())
										{
											bool flag313 = Operators.ConditionalCompareObjectLessEqual(this.iFolioInicial, 0, false);
											if (flag313)
											{
												this.iFolioInicial = RuntimeHelpers.GetObjectValue(sqlDataReader[0]);
												this.iNumChequeInicial = RuntimeHelpers.GetObjectValue(sqlDataReader[1]);
											}
											string text6 = Conversions.ToString(sqlDataReader[0]);
											int num3 = Conversions.ToInteger(sqlDataReader[1]);
											string text7 = Conversions.ToString(sqlDataReader[2]);
											bool flag314 = Operators.ConditionalCompareObjectEqual(sqlDataReader[3], true, false);
											string text8;
											if (flag314)
											{
												text8 = "Si";
											}
											else
											{
												text8 = "No";
											}
											bool flag315 = Operators.ConditionalCompareObjectEqual(sqlDataReader[4], true, false);
											string text9;
											if (flag315)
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
											this.idmesero = Conversions.ToString(sqlDataReader[16]);
											this.estacion = Conversions.ToString(sqlDataReader[17]);
											this.FechaTicket = Conversions.ToDate(sqlDataReader[2]);
											this.idTurnoTicket = Conversions.ToString(sqlDataReader[18]);
											double num9 = Conversions.ToDouble(sqlDataReader[19]);
											double num10 = Conversions.ToDouble(sqlDataReader[20]);
											string text29 = Conversions.ToString(sqlDataReader[21]);
											string text16 = Conversions.ToString(sqlDataReader[22]);
											bool flag316 = this.chkTarjCred.Checked & (num6 > 0.0);
											if (flag316)
											{
												flag11 = true;
											}
											bool flag317 = this.chkVales.Checked & (num7 > 0.0);
											if (flag317)
											{
												flag11 = true;
											}
											bool flag318 = this.chkFacturada.Checked & (Operators.CompareString(text9, "Si", false) == 0);
											if (flag318)
											{
												flag11 = true;
											}
											bool flag319 = this.chkOtros.Checked & (num8 > 0.0);
											if (flag319)
											{
												flag11 = true;
											}
											bool flag320 = this.chkEfectivo.Checked & (num5 > 0.0);
											if (flag320)
											{
												flag11 = true;
											}
											bool flag321 = this.chkCtasCortesia.Checked & (Operators.CompareString(text12, "100", false) == 0);
											if (flag321)
											{
												flag11 = true;
											}
											bool flag322 = this.chkNotaConsumo.Checked & (Operators.CompareString(text10, "0", false) != 0);
											if (flag322)
											{
												flag11 = true;
											}
											bool flag323 = !this.chkTarjCred.Checked & (num6 > 0.0);
											if (flag323)
											{
												flag11 = false;
											}
											bool flag324 = !this.chkVales.Checked & (num7 > 0.0);
											if (flag324)
											{
												flag11 = false;
											}
											bool flag325 = !this.chkFacturada.Checked & (Operators.CompareString(text9, "Si", false) == 0);
											if (flag325)
											{
												flag11 = false;
											}
											bool flag326 = !this.chkOtros.Checked & (num8 > 0.0);
											if (flag326)
											{
												flag11 = false;
											}
											bool flag327 = !this.chkEfectivo.Checked & (num5 > 0.0);
											if (flag327)
											{
												flag11 = false;
											}
											bool flag328 = !this.chkCtasCortesia.Checked & (Operators.CompareString(text12, "100", false) == 0);
											if (flag328)
											{
												flag11 = false;
											}
											bool flag329 = !this.chkNotaConsumo.Checked & (Operators.CompareString(text10, "0", false) != 0);
											if (flag329)
											{
												flag11 = false;
											}
											bool flag330 = this.chkReimpresas.Checked & (Conversions.ToDouble(text11) > 1.0);
											if (flag330)
											{
												flag11 = false;
											}
											bool flag331 = this.CheckBoxCuentasCanceladas.Checked & (Operators.CompareString(text8, "Si", false) == 0);
											if (flag331)
											{
												flag11 = true;
											}
											bool flag332 = !this.CheckBoxCuentasCanceladas.Checked & (Operators.CompareString(text8, "Si", false) == 0);
											if (flag332)
											{
												flag11 = false;
											}
											bool flag333 = Operators.CompareString(this.txtMinimo.Text, "", false) != 0;
											if (flag333)
											{
											}
											this.dgvNotas.Rows.Add(new object[]
											{
												text6, text29, num3, text10, text16, text7, text8, text9, text12, num4,
												text14, "0", num5, num6, num7, num8, num9, num10, flag11
											});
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
										bool flag334 = sqlDataReader.Read();
										if (flag334)
										{
											num11 = Conversions.ToDouble(sqlDataReader[0]);
										}
									}
									num12 += num11;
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
									bool flag335 = sqlDataReader.Read();
									if (flag335)
									{
										num13 = Conversions.ToDouble(sqlDataReader[0]);
									}
									num14 += num13;
								}
							}
							sqlDataReader.Close();
						}
						bool flag336 = Operators.CompareString(text3, "Todas", false) != 0;
						if (flag336)
						{
							text4 = "SELECT c from H";
							sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text4);
							bool flag337 = sqlDataReader.Read();
							if (flag337)
							{
								this.PrecioNuevo = Conversions.ToDouble(Tools.Desencriptar(sqlDataReader[0].ToString().Trim()));
								text4 = string.Concat(new string[]
								{
									"SELECT folio,numcheque,fecha,cancelado,facturado, \r\n                    folionotadeconsumo,impresiones,descuento,total,efectivo,\r\n                    tarjeta,vales,otros,notadeconsumo,totalarticulos , (select c from ",
									Tools.BaseDatos_Modulo,
									".dbo.h) as PrecioNuevo, idmesero , estacion , idturno ,propinafoliomovtocaja,propina,seriefolio,mesa  from chequesf \r\n\t\t\t\t\t\r\n                    where idturno in (\r\n                    SELECT idturno FROM turnosf \r\n                    WHERE turnosf.apertura BETWEEN '",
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
								bool hasRows44 = sqlDataReader.HasRows;
								if (hasRows44)
								{
									checked
									{
										while (sqlDataReader.Read())
										{
											bool flag338 = Operators.ConditionalCompareObjectLessEqual(this.iFolioInicial, 0, false);
											if (flag338)
											{
												this.iFolioInicial = RuntimeHelpers.GetObjectValue(sqlDataReader[0]);
												this.iNumChequeInicial = RuntimeHelpers.GetObjectValue(sqlDataReader[1]);
											}
											string text6 = Conversions.ToString(sqlDataReader[0]);
											int num3 = Conversions.ToInteger(sqlDataReader[1]);
											string text7 = Conversions.ToString(sqlDataReader[2]);
											bool flag339 = Operators.ConditionalCompareObjectEqual(sqlDataReader[3], true, false);
											string text8;
											if (flag339)
											{
												text8 = "Si";
											}
											else
											{
												text8 = "No";
											}
											bool flag340 = Operators.ConditionalCompareObjectEqual(sqlDataReader[4], true, false);
											string text9;
											if (flag340)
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
											this.idmesero = Conversions.ToString(sqlDataReader[16]);
											this.estacion = Conversions.ToString(sqlDataReader[17]);
											this.FechaTicket = Conversions.ToDate(sqlDataReader[2]);
											this.idTurnoTicket = Conversions.ToString(sqlDataReader[18]);
											double num9 = Conversions.ToDouble(sqlDataReader[19]);
											double num10 = Conversions.ToDouble(sqlDataReader[20]);
											string text30 = Conversions.ToString(sqlDataReader[21]);
											string text16 = Conversions.ToString(sqlDataReader[22]);
											bool flag341 = this.chkTarjCred.Checked & (num6 > 0.0);
											if (flag341)
											{
												flag11 = true;
											}
											bool flag342 = this.chkVales.Checked & (num7 > 0.0);
											if (flag342)
											{
												flag11 = true;
											}
											bool flag343 = this.chkFacturada.Checked & (Operators.CompareString(text9, "Si", false) == 0);
											if (flag343)
											{
												flag11 = true;
											}
											bool flag344 = this.chkOtros.Checked & (num8 > 0.0);
											if (flag344)
											{
												flag11 = true;
											}
											bool flag345 = this.chkEfectivo.Checked & (num5 > 0.0);
											if (flag345)
											{
												flag11 = true;
											}
											bool flag346 = this.chkCtasCortesia.Checked & (Operators.CompareString(text12, "100", false) == 0);
											if (flag346)
											{
												flag11 = true;
											}
											bool flag347 = this.chkNotaConsumo.Checked & (Operators.CompareString(text10, "0", false) != 0);
											if (flag347)
											{
												flag11 = true;
											}
											bool flag348 = !this.chkTarjCred.Checked & (num6 > 0.0);
											if (flag348)
											{
												flag11 = false;
											}
											bool flag349 = !this.chkVales.Checked & (num7 > 0.0);
											if (flag349)
											{
												flag11 = false;
											}
											bool flag350 = !this.chkFacturada.Checked & (Operators.CompareString(text9, "Si", false) == 0);
											if (flag350)
											{
												flag11 = false;
											}
											bool flag351 = !this.chkOtros.Checked & (num8 > 0.0);
											if (flag351)
											{
												flag11 = false;
											}
											bool flag352 = !this.chkEfectivo.Checked & (num5 > 0.0);
											if (flag352)
											{
												flag11 = false;
											}
											bool flag353 = !this.chkCtasCortesia.Checked & (Operators.CompareString(text12, "100", false) == 0);
											if (flag353)
											{
												flag11 = false;
											}
											bool flag354 = !this.chkNotaConsumo.Checked & (Operators.CompareString(text10, "0", false) != 0);
											if (flag354)
											{
												flag11 = false;
											}
											bool flag355 = this.chkReimpresas.Checked & (Conversions.ToDouble(text11) > 1.0);
											if (flag355)
											{
												flag11 = false;
											}
											bool flag356 = this.CheckBoxCuentasCanceladas.Checked & (Operators.CompareString(text8, "Si", false) == 0);
											if (flag356)
											{
												flag11 = true;
											}
											bool flag357 = !this.CheckBoxCuentasCanceladas.Checked & (Operators.CompareString(text8, "Si", false) == 0);
											if (flag357)
											{
												flag11 = false;
											}
											bool flag358 = Operators.CompareString(this.txtMinimo.Text, "", false) != 0;
											if (flag358)
											{
											}
											this.dgvNotas.Rows.Add(new object[]
											{
												text6, text30, num3, text10, text16, text7, text8, text9, text12, num4,
												text14, "0", num5, num6, num7, num8, num9, num10, flag11
											});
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
											text3,
											"'"
										});
										sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
										bool flag359 = sqlDataReader.Read();
										if (flag359)
										{
											num11 = Conversions.ToDouble(sqlDataReader[0]);
										}
									}
									num12 += num11;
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
										text3,
										"'"
									});
									sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
									bool flag360 = sqlDataReader.Read();
									if (flag360)
									{
										num13 = Conversions.ToDouble(sqlDataReader[0]);
									}
									num14 += num13;
								}
							}
							sqlDataReader.Close();
						}
					}
				}
				double num52 = Conversions.ToDouble(this.txtMinimo.Text);
				bool flag361 = Conversions.ToDouble(this.txtMinimo.Text) != 0.0;
				double num54 = default(double);
				if (flag361)
				{
					num16 = num12 - (num12 - num52);
					try
					{
						foreach (object obj4 in ((IEnumerable)this.dgvNotas.Rows))
						{
							DataGridViewRow dataGridViewRow4 = (DataGridViewRow)obj4;
							bool flag362 = num16 > num12 - num17 && flag;
							if (flag362)
							{
								flag = false;
							}
							bool flag363 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(dataGridViewRow4.Cells["Eliminar"].Value, true, false), Operators.CompareObjectEqual(dataGridViewRow4.Cells["Cancel."].Value, "No", false)), flag));
							if (flag363)
							{
								text4 = "SELECT c from H";
								sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text4);
								bool flag364 = sqlDataReader.Read();
								if (flag364)
								{
									this.PrecioNuevo = Conversions.ToDouble(Tools.Desencriptar(sqlDataReader[0].ToString().Trim()));
								}
								dataGridViewRow4.DefaultCellStyle.BackColor = Color.Red;
								dataGridViewRow4.DefaultCellStyle.Font = new Font("Microsoft Sans Serif", 8f, FontStyle.Bold);
								double num53 = Conversions.ToDouble(dataGridViewRow4.Cells["Descto %"].Value);
								this.PrecioNuevo = Conversions.ToDouble((this.PrecioNuevo - this.PrecioNuevo / 100.0 * num53).ToString());
								dataGridViewRow4.Cells[11].Value = this.PrecioNuevo.ToString();
								num17 += Conversions.ToDouble(dataGridViewRow4.Cells["Total Original"].Value) - Conversions.ToDouble(this.PrecioNuevo.ToString());
								bool flag365 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(dataGridViewRow4.Cells["Eliminar"].Value, true, false), Operators.CompareObjectEqual(dataGridViewRow4.Cells["Cancel."].Value, "No", false)), Operators.CompareObjectEqual(dataGridViewRow4.Cells["Otros"].Value, 0, false)), Operators.CompareObjectNotEqual(dataGridViewRow4.Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow4.Cells["Vales"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow4.Cells["Tarjeta"].Value, 0, false)));
								if (flag365)
								{
									num19 += Conversions.ToDouble(dataGridViewRow4.Cells["Efectivo"].Value);
									text4 = "Select i from H";
									sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text4);
									bool flag366 = sqlDataReader.Read();
									if (flag366)
									{
										string text20 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
										text4 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text20.ToString() + "'";
										sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
										bool hasRows45 = sqlDataReader.HasRows;
										if (hasRows45)
										{
											while (sqlDataReader.Read())
											{
												string text21 = Conversions.ToString(sqlDataReader[0]);
												string text22 = Conversions.ToString(sqlDataReader[1]);
												bool flag367 = Conversions.ToDouble(text22) == 4.0;
												if (flag367)
												{
													num20 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag368 = Conversions.ToDouble(text22) == 3.0;
												if (flag368)
												{
													num21 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag369 = Conversions.ToDouble(text22) == 1.0;
												if (flag369)
												{
													num22 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag370 = Conversions.ToDouble(text22) == 2.0;
												if (flag370)
												{
													num23 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
											}
										}
										else
										{
											num19 += 0.0;
										}
									}
									sqlDataReader.Close();
								}
								bool flag371 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(dataGridViewRow4.Cells["Eliminar"].Value, true, false), Operators.CompareObjectEqual(dataGridViewRow4.Cells["Cancel."].Value, "No", false)), Operators.CompareObjectEqual(dataGridViewRow4.Cells["Otros"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow4.Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow4.Cells["Vales"].Value, 0, false)), Operators.CompareObjectNotEqual(dataGridViewRow4.Cells["Tarjeta"].Value, 0, false)));
								if (flag371)
								{
									num24 += Conversions.ToDouble(dataGridViewRow4.Cells["Tarjeta"].Value);
									text4 = "Select j from H";
									sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text4);
									bool flag372 = sqlDataReader.Read();
									if (flag372)
									{
										string text23 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
										text4 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text23.ToString() + "'";
										sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
										bool hasRows46 = sqlDataReader.HasRows;
										if (hasRows46)
										{
											while (sqlDataReader.Read())
											{
												string text21 = Conversions.ToString(sqlDataReader[0]);
												string text22 = Conversions.ToString(sqlDataReader[1]);
												bool flag373 = Conversions.ToDouble(text22) == 4.0;
												if (flag373)
												{
													num20 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag374 = Conversions.ToDouble(text22) == 3.0;
												if (flag374)
												{
													num21 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag375 = Conversions.ToDouble(text22) == 1.0;
												if (flag375)
												{
													num22 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag376 = Conversions.ToDouble(text22) == 2.0;
												if (flag376)
												{
													num23 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
											}
										}
										else
										{
											num24 += 0.0;
										}
									}
									sqlDataReader.Close();
								}
								bool flag377 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(dataGridViewRow4.Cells["Eliminar"].Value, true, false), Operators.CompareObjectEqual(dataGridViewRow4.Cells["Cancel."].Value, "No", false)), Operators.CompareObjectNotEqual(dataGridViewRow4.Cells["Otros"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow4.Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow4.Cells["Vales"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow4.Cells["Tarjeta"].Value, 0, false)));
								if (flag377)
								{
									num25 += Conversions.ToDouble(dataGridViewRow4.Cells["Otros"].Value);
									text4 = "Select l from H";
									sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text4);
									bool flag378 = sqlDataReader.Read();
									if (flag378)
									{
										string text24 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
										text4 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text24.ToString() + "'";
										sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
										bool hasRows47 = sqlDataReader.HasRows;
										if (hasRows47)
										{
											while (sqlDataReader.Read())
											{
												string text21 = Conversions.ToString(sqlDataReader[0]);
												string text22 = Conversions.ToString(sqlDataReader[1]);
												bool flag379 = Conversions.ToDouble(text22) == 4.0;
												if (flag379)
												{
													num20 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag380 = Conversions.ToDouble(text22) == 3.0;
												if (flag380)
												{
													num21 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag381 = Conversions.ToDouble(text22) == 1.0;
												if (flag381)
												{
													num22 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag382 = Conversions.ToDouble(text22) == 2.0;
												if (flag382)
												{
													num23 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
											}
										}
										else
										{
											num25 += 0.0;
										}
									}
									sqlDataReader.Close();
								}
								bool flag383 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(dataGridViewRow4.Cells["Eliminar"].Value, true, false), Operators.CompareObjectEqual(dataGridViewRow4.Cells["Cancel."].Value, "No", false)), Operators.CompareObjectEqual(dataGridViewRow4.Cells["Otros"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow4.Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectNotEqual(dataGridViewRow4.Cells["Vales"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow4.Cells["Tarjeta"].Value, 0, false)));
								if (flag383)
								{
									num26 += Conversions.ToDouble(dataGridViewRow4.Cells["Vales"].Value);
									text4 = "Select k from H";
									sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text4);
									bool flag384 = sqlDataReader.Read();
									if (flag384)
									{
										string text25 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
										text4 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text25.ToString() + "'";
										sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
										bool hasRows48 = sqlDataReader.HasRows;
										if (hasRows48)
										{
											while (sqlDataReader.Read())
											{
												string text21 = Conversions.ToString(sqlDataReader[0]);
												string text22 = Conversions.ToString(sqlDataReader[1]);
												bool flag385 = Conversions.ToDouble(text22) == 4.0;
												if (flag385)
												{
													num20 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag386 = Conversions.ToDouble(text22) == 3.0;
												if (flag386)
												{
													num21 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag387 = Conversions.ToDouble(text22) == 1.0;
												if (flag387)
												{
													num22 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag388 = Conversions.ToDouble(text22) == 2.0;
												if (flag388)
												{
													num23 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
											}
										}
										else
										{
											num26 += 0.0;
										}
									}
									sqlDataReader.Close();
								}
								bool flag389 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(dataGridViewRow4.Cells["Eliminar"].Value, true, false), Operators.CompareObjectEqual(dataGridViewRow4.Cells["Cancel."].Value, "No", false)), Operators.CompareObjectEqual(dataGridViewRow4.Cells["Otros"].Value, 0, false)), Operators.CompareObjectNotEqual(dataGridViewRow4.Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow4.Cells["Vales"].Value, 0, false)), Operators.CompareObjectNotEqual(dataGridViewRow4.Cells["Tarjeta"].Value, 0, false)));
								if (flag389)
								{
									num19 += Conversions.ToDouble(dataGridViewRow4.Cells["Efectivo"].Value);
									num24 += Conversions.ToDouble(dataGridViewRow4.Cells["Tarjeta"].Value);
									text4 = "Select m from H";
									sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text4);
									bool flag390 = sqlDataReader.Read();
									if (flag390)
									{
										string text26 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
										text4 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text26.ToString() + "'";
										sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
										bool hasRows49 = sqlDataReader.HasRows;
										if (hasRows49)
										{
											while (sqlDataReader.Read())
											{
												string text21 = Conversions.ToString(sqlDataReader[0]);
												string text22 = Conversions.ToString(sqlDataReader[1]);
												bool flag391 = Conversions.ToDouble(text22) == 4.0;
												if (flag391)
												{
													num20 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag392 = Conversions.ToDouble(text22) == 3.0;
												if (flag392)
												{
													num21 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag393 = Conversions.ToDouble(text22) == 1.0;
												if (flag393)
												{
													num22 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag394 = Conversions.ToDouble(text22) == 2.0;
												if (flag394)
												{
													num23 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
											}
										}
										else
										{
											num24 += 0.0;
											num19 += 0.0;
										}
									}
									sqlDataReader.Close();
								}
								bool flag395 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(dataGridViewRow4.Cells["Eliminar"].Value, true, false), Operators.CompareObjectEqual(dataGridViewRow4.Cells["Cancel."].Value, "No", false)), Operators.CompareObjectEqual(dataGridViewRow4.Cells["Otros"].Value, 0, false)), Operators.CompareObjectNotEqual(dataGridViewRow4.Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectNotEqual(dataGridViewRow4.Cells["Vales"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow4.Cells["Tarjeta"].Value, 0, false)));
								if (flag395)
								{
									num19 += Conversions.ToDouble(dataGridViewRow4.Cells["Efectivo"].Value);
									num26 += Conversions.ToDouble(dataGridViewRow4.Cells["Vales"].Value);
									text4 = "Select m from H";
									sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text4);
									bool flag396 = sqlDataReader.Read();
									if (flag396)
									{
										string text26 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
										text4 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text26.ToString() + "'";
										sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
										bool hasRows50 = sqlDataReader.HasRows;
										if (hasRows50)
										{
											while (sqlDataReader.Read())
											{
												string text21 = Conversions.ToString(sqlDataReader[0]);
												string text22 = Conversions.ToString(sqlDataReader[1]);
												bool flag397 = Conversions.ToDouble(text22) == 4.0;
												if (flag397)
												{
													num20 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag398 = Conversions.ToDouble(text22) == 3.0;
												if (flag398)
												{
													num21 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag399 = Conversions.ToDouble(text22) == 1.0;
												if (flag399)
												{
													num22 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag400 = Conversions.ToDouble(text22) == 2.0;
												if (flag400)
												{
													num23 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
											}
										}
										else
										{
											num26 += 0.0;
											num19 += 0.0;
										}
									}
									sqlDataReader.Close();
								}
								bool flag401 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(dataGridViewRow4.Cells["Eliminar"].Value, true, false), Operators.CompareObjectEqual(dataGridViewRow4.Cells["Cancel."].Value, "No", false)), Operators.CompareObjectNotEqual(dataGridViewRow4.Cells["Otros"].Value, 0, false)), Operators.CompareObjectNotEqual(dataGridViewRow4.Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow4.Cells["Vales"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow4.Cells["Tarjeta"].Value, 0, false)));
								if (flag401)
								{
									num19 += Conversions.ToDouble(dataGridViewRow4.Cells["Efectivo"].Value);
									num25 += Conversions.ToDouble(dataGridViewRow4.Cells["Otros"].Value);
									text4 = "Select m from H";
									sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text4);
									bool flag402 = sqlDataReader.Read();
									if (flag402)
									{
										string text26 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
										text4 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text26.ToString() + "'";
										sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
										bool hasRows51 = sqlDataReader.HasRows;
										if (hasRows51)
										{
											while (sqlDataReader.Read())
											{
												string text21 = Conversions.ToString(sqlDataReader[0]);
												string text22 = Conversions.ToString(sqlDataReader[1]);
												bool flag403 = Conversions.ToDouble(text22) == 4.0;
												if (flag403)
												{
													num20 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag404 = Conversions.ToDouble(text22) == 3.0;
												if (flag404)
												{
													num21 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag405 = Conversions.ToDouble(text22) == 1.0;
												if (flag405)
												{
													num22 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag406 = Conversions.ToDouble(text22) == 2.0;
												if (flag406)
												{
													num23 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
											}
										}
										else
										{
											num25 += 0.0;
											num19 += 0.0;
										}
									}
									sqlDataReader.Close();
								}
								bool flag407 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(dataGridViewRow4.Cells["Eliminar"].Value, true, false), Operators.CompareObjectEqual(dataGridViewRow4.Cells["Cancel."].Value, "No", false)), Operators.CompareObjectEqual(dataGridViewRow4.Cells["Otros"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow4.Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectNotEqual(dataGridViewRow4.Cells["Vales"].Value, 0, false)), Operators.CompareObjectNotEqual(dataGridViewRow4.Cells["Tarjeta"].Value, 0, false)));
								if (flag407)
								{
									num24 += Conversions.ToDouble(dataGridViewRow4.Cells["Tarjeta"].Value);
									num26 += Conversions.ToDouble(dataGridViewRow4.Cells["Vales"].Value);
									text4 = "Select m from H";
									sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text4);
									bool flag408 = sqlDataReader.Read();
									if (flag408)
									{
										string text26 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
										text4 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text26.ToString() + "'";
										sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
										bool hasRows52 = sqlDataReader.HasRows;
										if (hasRows52)
										{
											while (sqlDataReader.Read())
											{
												string text21 = Conversions.ToString(sqlDataReader[0]);
												string text22 = Conversions.ToString(sqlDataReader[1]);
												bool flag409 = Conversions.ToDouble(text22) == 4.0;
												if (flag409)
												{
													num20 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag410 = Conversions.ToDouble(text22) == 3.0;
												if (flag410)
												{
													num21 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag411 = Conversions.ToDouble(text22) == 1.0;
												if (flag411)
												{
													num22 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag412 = Conversions.ToDouble(text22) == 2.0;
												if (flag412)
												{
													num23 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
											}
										}
										else
										{
											num24 += 0.0;
											num26 += 0.0;
										}
									}
									sqlDataReader.Close();
								}
								bool flag413 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(dataGridViewRow4.Cells["Eliminar"].Value, true, false), Operators.CompareObjectEqual(dataGridViewRow4.Cells["Cancel."].Value, "No", false)), Operators.CompareObjectNotEqual(dataGridViewRow4.Cells["Otros"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow4.Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow4.Cells["Vales"].Value, 0, false)), Operators.CompareObjectNotEqual(dataGridViewRow4.Cells["Tarjeta"].Value, 0, false)));
								if (flag413)
								{
									num24 += Conversions.ToDouble(dataGridViewRow4.Cells["Tarjeta"].Value);
									num25 += Conversions.ToDouble(dataGridViewRow4.Cells["Otros"].Value);
									text4 = "Select m from H";
									sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text4);
									bool flag414 = sqlDataReader.Read();
									if (flag414)
									{
										string text26 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
										text4 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text26.ToString() + "'";
										sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
										bool hasRows53 = sqlDataReader.HasRows;
										if (hasRows53)
										{
											while (sqlDataReader.Read())
											{
												string text21 = Conversions.ToString(sqlDataReader[0]);
												string text22 = Conversions.ToString(sqlDataReader[1]);
												bool flag415 = Conversions.ToDouble(text22) == 4.0;
												if (flag415)
												{
													num20 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag416 = Conversions.ToDouble(text22) == 3.0;
												if (flag416)
												{
													num21 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag417 = Conversions.ToDouble(text22) == 1.0;
												if (flag417)
												{
													num22 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag418 = Conversions.ToDouble(text22) == 2.0;
												if (flag418)
												{
													num23 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
											}
										}
										else
										{
											num25 += 0.0;
											num24 += 0.0;
										}
									}
									sqlDataReader.Close();
								}
								bool flag419 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(dataGridViewRow4.Cells["Eliminar"].Value, true, false), Operators.CompareObjectEqual(dataGridViewRow4.Cells["Cancel."].Value, "No", false)), Operators.CompareObjectNotEqual(dataGridViewRow4.Cells["Otros"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow4.Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectNotEqual(dataGridViewRow4.Cells["Vales"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow4.Cells["Tarjeta"].Value, 0, false)));
								if (flag419)
								{
									num26 += Conversions.ToDouble(dataGridViewRow4.Cells["Vales"].Value);
									num25 += Conversions.ToDouble(dataGridViewRow4.Cells["Otros"].Value);
									text4 = "Select m from H";
									sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text4);
									bool flag420 = sqlDataReader.Read();
									if (flag420)
									{
										string text26 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
										text4 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text26.ToString() + "'";
										sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
										bool hasRows54 = sqlDataReader.HasRows;
										if (hasRows54)
										{
											while (sqlDataReader.Read())
											{
												string text21 = Conversions.ToString(sqlDataReader[0]);
												string text22 = Conversions.ToString(sqlDataReader[1]);
												bool flag421 = Conversions.ToDouble(text22) == 4.0;
												if (flag421)
												{
													num20 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag422 = Conversions.ToDouble(text22) == 3.0;
												if (flag422)
												{
													num21 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag423 = Conversions.ToDouble(text22) == 1.0;
												if (flag423)
												{
													num22 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag424 = Conversions.ToDouble(text22) == 2.0;
												if (flag424)
												{
													num23 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
											}
										}
										else
										{
											num25 += 0.0;
											num26 += 0.0;
										}
									}
									sqlDataReader.Close();
								}
								num54 += Conversions.ToDouble(dataGridViewRow4.Cells["Propina"].Value);
								bool flag425 = Operators.ConditionalCompareObjectEqual(dataGridViewRow4.Cells["Facturado"].Value, "Si", false);
								if (flag425)
								{
									num28 += Conversions.ToDouble(dataGridViewRow4.Cells["Total Original"].Value) - this.PrecioNuevo;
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
							bool flag426 = Conversions.ToBoolean(Operators.AndObject(this.CheckBoxCuentasCanceladas.Checked, Operators.CompareObjectEqual(dataGridViewRow4.Cells["Cancel."].Value, "Si", false)));
							checked
							{
								if (flag426)
								{
									dataGridViewRow4.DefaultCellStyle.BackColor = Color.Red;
									dataGridViewRow4.Cells["Eliminar"].Value = true;
									dataGridViewRow4.Cells[11].Value = this.PrecioNuevo.ToString();
									num2++;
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
				bool flag427 = Conversions.ToDouble(this.txtDescto.Text) > 0.0;
				if (flag427)
				{
					num16 = num12 - num12 * (Conversions.ToDouble(this.txtDescto.Text) / 100.0);
					try
					{
						foreach (object obj5 in ((IEnumerable)this.dgvNotas.Rows))
						{
							DataGridViewRow dataGridViewRow5 = (DataGridViewRow)obj5;
							bool flag428 = num16 > num12 - num17 && flag;
							if (flag428)
							{
								flag = false;
							}
							bool flag429 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(dataGridViewRow5.Cells["Eliminar"].Value, true, false), Operators.CompareObjectEqual(dataGridViewRow5.Cells["Cancel."].Value, "No", false)), flag));
							if (flag429)
							{
								dataGridViewRow5.DefaultCellStyle.BackColor = Color.Red;
								dataGridViewRow5.DefaultCellStyle.Font = new Font("Microsoft Sans Serif", 8f, FontStyle.Bold);
								num17 += Conversions.ToDouble(dataGridViewRow5.Cells["Total Original"].Value) - Conversions.ToDouble(this.PrecioNuevo.ToString());
								text4 = "SELECT c from H";
								sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text4);
								bool flag430 = sqlDataReader.Read();
								if (flag430)
								{
									this.PrecioNuevo = Conversions.ToDouble(Tools.Desencriptar(sqlDataReader[0].ToString().Trim()));
								}
								double num53 = Conversions.ToDouble(dataGridViewRow5.Cells["Descto %"].Value);
								this.PrecioNuevo = Conversions.ToDouble((this.PrecioNuevo - this.PrecioNuevo / 100.0 * num53).ToString());
								dataGridViewRow5.Cells[11].Value = this.PrecioNuevo.ToString();
								bool flag431 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(dataGridViewRow5.Cells["Eliminar"].Value, true, false), Operators.CompareObjectEqual(dataGridViewRow5.Cells["Cancel."].Value, "No", false)), Operators.CompareObjectEqual(dataGridViewRow5.Cells["Otros"].Value, 0, false)), Operators.CompareObjectNotEqual(dataGridViewRow5.Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow5.Cells["Vales"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow5.Cells["Tarjeta"].Value, 0, false)));
								if (flag431)
								{
									num19 += Conversions.ToDouble(dataGridViewRow5.Cells["Efectivo"].Value);
									text4 = "Select i from H";
									sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text4);
									bool flag432 = sqlDataReader.Read();
									if (flag432)
									{
										string text20 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
										text4 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text20.ToString() + "'";
										sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
										bool hasRows55 = sqlDataReader.HasRows;
										if (hasRows55)
										{
											while (sqlDataReader.Read())
											{
												string text21 = Conversions.ToString(sqlDataReader[0]);
												string text22 = Conversions.ToString(sqlDataReader[1]);
												bool flag433 = Conversions.ToDouble(text22) == 4.0;
												if (flag433)
												{
													num20 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag434 = Conversions.ToDouble(text22) == 3.0;
												if (flag434)
												{
													num21 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag435 = Conversions.ToDouble(text22) == 1.0;
												if (flag435)
												{
													num22 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag436 = Conversions.ToDouble(text22) == 2.0;
												if (flag436)
												{
													num23 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
											}
										}
										else
										{
											num19 += 0.0;
										}
									}
									sqlDataReader.Close();
								}
								bool flag437 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(dataGridViewRow5.Cells["Eliminar"].Value, true, false), Operators.CompareObjectEqual(dataGridViewRow5.Cells["Cancel."].Value, "No", false)), Operators.CompareObjectEqual(dataGridViewRow5.Cells["Otros"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow5.Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow5.Cells["Vales"].Value, 0, false)), Operators.CompareObjectNotEqual(dataGridViewRow5.Cells["Tarjeta"].Value, 0, false)));
								if (flag437)
								{
									num24 += Conversions.ToDouble(dataGridViewRow5.Cells["Tarjeta"].Value);
									text4 = "Select j from H";
									sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text4);
									bool flag438 = sqlDataReader.Read();
									if (flag438)
									{
										string text23 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
										text4 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text23.ToString() + "'";
										sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
										bool hasRows56 = sqlDataReader.HasRows;
										if (hasRows56)
										{
											while (sqlDataReader.Read())
											{
												string text21 = Conversions.ToString(sqlDataReader[0]);
												string text22 = Conversions.ToString(sqlDataReader[1]);
												bool flag439 = Conversions.ToDouble(text22) == 4.0;
												if (flag439)
												{
													num20 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag440 = Conversions.ToDouble(text22) == 3.0;
												if (flag440)
												{
													num21 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag441 = Conversions.ToDouble(text22) == 1.0;
												if (flag441)
												{
													num22 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag442 = Conversions.ToDouble(text22) == 2.0;
												if (flag442)
												{
													num23 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
											}
										}
										else
										{
											num24 += 0.0;
										}
									}
									sqlDataReader.Close();
								}
								bool flag443 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(dataGridViewRow5.Cells["Eliminar"].Value, true, false), Operators.CompareObjectEqual(dataGridViewRow5.Cells["Cancel."].Value, "No", false)), Operators.CompareObjectNotEqual(dataGridViewRow5.Cells["Otros"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow5.Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow5.Cells["Vales"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow5.Cells["Tarjeta"].Value, 0, false)));
								if (flag443)
								{
									num25 += Conversions.ToDouble(dataGridViewRow5.Cells["Otros"].Value);
									text4 = "Select l from H";
									sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text4);
									bool flag444 = sqlDataReader.Read();
									if (flag444)
									{
										string text24 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
										text4 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text24.ToString() + "'";
										sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
										bool hasRows57 = sqlDataReader.HasRows;
										if (hasRows57)
										{
											while (sqlDataReader.Read())
											{
												string text21 = Conversions.ToString(sqlDataReader[0]);
												string text22 = Conversions.ToString(sqlDataReader[1]);
												bool flag445 = Conversions.ToDouble(text22) == 4.0;
												if (flag445)
												{
													num20 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag446 = Conversions.ToDouble(text22) == 3.0;
												if (flag446)
												{
													num21 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag447 = Conversions.ToDouble(text22) == 1.0;
												if (flag447)
												{
													num22 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag448 = Conversions.ToDouble(text22) == 2.0;
												if (flag448)
												{
													num23 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
											}
										}
										else
										{
											num25 += 0.0;
										}
									}
									sqlDataReader.Close();
								}
								bool flag449 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(dataGridViewRow5.Cells["Eliminar"].Value, true, false), Operators.CompareObjectEqual(dataGridViewRow5.Cells["Cancel."].Value, "No", false)), Operators.CompareObjectEqual(dataGridViewRow5.Cells["Otros"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow5.Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectNotEqual(dataGridViewRow5.Cells["Vales"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow5.Cells["Tarjeta"].Value, 0, false)));
								if (flag449)
								{
									num26 += Conversions.ToDouble(dataGridViewRow5.Cells["Vales"].Value);
									text4 = "Select k from H";
									sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text4);
									bool flag450 = sqlDataReader.Read();
									if (flag450)
									{
										string text25 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
										text4 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text25.ToString() + "'";
										sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
										bool hasRows58 = sqlDataReader.HasRows;
										if (hasRows58)
										{
											while (sqlDataReader.Read())
											{
												string text21 = Conversions.ToString(sqlDataReader[0]);
												string text22 = Conversions.ToString(sqlDataReader[1]);
												bool flag451 = Conversions.ToDouble(text22) == 4.0;
												if (flag451)
												{
													num20 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag452 = Conversions.ToDouble(text22) == 3.0;
												if (flag452)
												{
													num21 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag453 = Conversions.ToDouble(text22) == 1.0;
												if (flag453)
												{
													num22 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag454 = Conversions.ToDouble(text22) == 2.0;
												if (flag454)
												{
													num23 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
											}
										}
										else
										{
											num26 += 0.0;
										}
									}
									sqlDataReader.Close();
								}
								bool flag455 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(dataGridViewRow5.Cells["Eliminar"].Value, true, false), Operators.CompareObjectEqual(dataGridViewRow5.Cells["Cancel."].Value, "No", false)), Operators.CompareObjectEqual(dataGridViewRow5.Cells["Otros"].Value, 0, false)), Operators.CompareObjectNotEqual(dataGridViewRow5.Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow5.Cells["Vales"].Value, 0, false)), Operators.CompareObjectNotEqual(dataGridViewRow5.Cells["Tarjeta"].Value, 0, false)));
								if (flag455)
								{
									num19 += Conversions.ToDouble(dataGridViewRow5.Cells["Efectivo"].Value);
									num24 += Conversions.ToDouble(dataGridViewRow5.Cells["Tarjeta"].Value);
									text4 = "Select m from H";
									sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text4);
									bool flag456 = sqlDataReader.Read();
									if (flag456)
									{
										string text26 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
										text4 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text26.ToString() + "'";
										sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
										bool hasRows59 = sqlDataReader.HasRows;
										if (hasRows59)
										{
											while (sqlDataReader.Read())
											{
												string text21 = Conversions.ToString(sqlDataReader[0]);
												string text22 = Conversions.ToString(sqlDataReader[1]);
												bool flag457 = Conversions.ToDouble(text22) == 4.0;
												if (flag457)
												{
													num20 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag458 = Conversions.ToDouble(text22) == 3.0;
												if (flag458)
												{
													num21 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag459 = Conversions.ToDouble(text22) == 1.0;
												if (flag459)
												{
													num22 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag460 = Conversions.ToDouble(text22) == 2.0;
												if (flag460)
												{
													num23 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
											}
										}
										else
										{
											num24 += 0.0;
											num19 += 0.0;
										}
									}
									sqlDataReader.Close();
								}
								bool flag461 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(dataGridViewRow5.Cells["Eliminar"].Value, true, false), Operators.CompareObjectEqual(dataGridViewRow5.Cells["Cancel."].Value, "No", false)), Operators.CompareObjectEqual(dataGridViewRow5.Cells["Otros"].Value, 0, false)), Operators.CompareObjectNotEqual(dataGridViewRow5.Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectNotEqual(dataGridViewRow5.Cells["Vales"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow5.Cells["Tarjeta"].Value, 0, false)));
								if (flag461)
								{
									num19 += Conversions.ToDouble(dataGridViewRow5.Cells["Efectivo"].Value);
									num26 += Conversions.ToDouble(dataGridViewRow5.Cells["Vales"].Value);
									text4 = "Select m from H";
									sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text4);
									bool flag462 = sqlDataReader.Read();
									if (flag462)
									{
										string text26 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
										text4 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text26.ToString() + "'";
										sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
										bool hasRows60 = sqlDataReader.HasRows;
										if (hasRows60)
										{
											while (sqlDataReader.Read())
											{
												string text21 = Conversions.ToString(sqlDataReader[0]);
												string text22 = Conversions.ToString(sqlDataReader[1]);
												bool flag463 = Conversions.ToDouble(text22) == 4.0;
												if (flag463)
												{
													num20 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag464 = Conversions.ToDouble(text22) == 3.0;
												if (flag464)
												{
													num21 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag465 = Conversions.ToDouble(text22) == 1.0;
												if (flag465)
												{
													num22 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag466 = Conversions.ToDouble(text22) == 2.0;
												if (flag466)
												{
													num23 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
											}
										}
										else
										{
											num26 += 0.0;
											num19 += 0.0;
										}
									}
									sqlDataReader.Close();
								}
								bool flag467 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(dataGridViewRow5.Cells["Eliminar"].Value, true, false), Operators.CompareObjectEqual(dataGridViewRow5.Cells["Cancel."].Value, "No", false)), Operators.CompareObjectNotEqual(dataGridViewRow5.Cells["Otros"].Value, 0, false)), Operators.CompareObjectNotEqual(dataGridViewRow5.Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow5.Cells["Vales"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow5.Cells["Tarjeta"].Value, 0, false)));
								if (flag467)
								{
									num19 += Conversions.ToDouble(dataGridViewRow5.Cells["Efectivo"].Value);
									num25 += Conversions.ToDouble(dataGridViewRow5.Cells["Otros"].Value);
									text4 = "Select m from H";
									sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text4);
									bool flag468 = sqlDataReader.Read();
									if (flag468)
									{
										string text26 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
										text4 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text26.ToString() + "'";
										sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
										bool hasRows61 = sqlDataReader.HasRows;
										if (hasRows61)
										{
											while (sqlDataReader.Read())
											{
												string text21 = Conversions.ToString(sqlDataReader[0]);
												string text22 = Conversions.ToString(sqlDataReader[1]);
												bool flag469 = Conversions.ToDouble(text22) == 4.0;
												if (flag469)
												{
													num20 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag470 = Conversions.ToDouble(text22) == 3.0;
												if (flag470)
												{
													num21 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag471 = Conversions.ToDouble(text22) == 1.0;
												if (flag471)
												{
													num22 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag472 = Conversions.ToDouble(text22) == 2.0;
												if (flag472)
												{
													num23 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
											}
										}
										else
										{
											num25 += 0.0;
											num19 += 0.0;
										}
									}
									sqlDataReader.Close();
								}
								bool flag473 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(dataGridViewRow5.Cells["Eliminar"].Value, true, false), Operators.CompareObjectEqual(dataGridViewRow5.Cells["Cancel."].Value, "No", false)), Operators.CompareObjectEqual(dataGridViewRow5.Cells["Otros"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow5.Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectNotEqual(dataGridViewRow5.Cells["Vales"].Value, 0, false)), Operators.CompareObjectNotEqual(dataGridViewRow5.Cells["Tarjeta"].Value, 0, false)));
								if (flag473)
								{
									num24 += Conversions.ToDouble(dataGridViewRow5.Cells["Tarjeta"].Value);
									num26 += Conversions.ToDouble(dataGridViewRow5.Cells["Vales"].Value);
									text4 = "Select m from H";
									sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text4);
									bool flag474 = sqlDataReader.Read();
									if (flag474)
									{
										string text26 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
										text4 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text26.ToString() + "'";
										sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
										bool hasRows62 = sqlDataReader.HasRows;
										if (hasRows62)
										{
											while (sqlDataReader.Read())
											{
												string text21 = Conversions.ToString(sqlDataReader[0]);
												string text22 = Conversions.ToString(sqlDataReader[1]);
												bool flag475 = Conversions.ToDouble(text22) == 4.0;
												if (flag475)
												{
													num20 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag476 = Conversions.ToDouble(text22) == 3.0;
												if (flag476)
												{
													num21 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag477 = Conversions.ToDouble(text22) == 1.0;
												if (flag477)
												{
													num22 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag478 = Conversions.ToDouble(text22) == 2.0;
												if (flag478)
												{
													num23 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
											}
										}
										else
										{
											num24 += 0.0;
											num26 += 0.0;
										}
									}
									sqlDataReader.Close();
								}
								bool flag479 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(dataGridViewRow5.Cells["Eliminar"].Value, true, false), Operators.CompareObjectEqual(dataGridViewRow5.Cells["Cancel."].Value, "No", false)), Operators.CompareObjectNotEqual(dataGridViewRow5.Cells["Otros"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow5.Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow5.Cells["Vales"].Value, 0, false)), Operators.CompareObjectNotEqual(dataGridViewRow5.Cells["Tarjeta"].Value, 0, false)));
								if (flag479)
								{
									num24 += Conversions.ToDouble(dataGridViewRow5.Cells["Tarjeta"].Value);
									num25 += Conversions.ToDouble(dataGridViewRow5.Cells["Otros"].Value);
									text4 = "Select m from H";
									sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text4);
									bool flag480 = sqlDataReader.Read();
									if (flag480)
									{
										string text26 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
										text4 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text26.ToString() + "'";
										sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
										bool hasRows63 = sqlDataReader.HasRows;
										if (hasRows63)
										{
											while (sqlDataReader.Read())
											{
												string text21 = Conversions.ToString(sqlDataReader[0]);
												string text22 = Conversions.ToString(sqlDataReader[1]);
												bool flag481 = Conversions.ToDouble(text22) == 4.0;
												if (flag481)
												{
													num20 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag482 = Conversions.ToDouble(text22) == 3.0;
												if (flag482)
												{
													num21 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag483 = Conversions.ToDouble(text22) == 1.0;
												if (flag483)
												{
													num22 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag484 = Conversions.ToDouble(text22) == 2.0;
												if (flag484)
												{
													num23 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
											}
										}
										else
										{
											num25 += 0.0;
											num24 += 0.0;
										}
									}
									sqlDataReader.Close();
								}
								bool flag485 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(dataGridViewRow5.Cells["Eliminar"].Value, true, false), Operators.CompareObjectEqual(dataGridViewRow5.Cells["Cancel."].Value, "No", false)), Operators.CompareObjectNotEqual(dataGridViewRow5.Cells["Otros"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow5.Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectNotEqual(dataGridViewRow5.Cells["Vales"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow5.Cells["Tarjeta"].Value, 0, false)));
								if (flag485)
								{
									num26 += Conversions.ToDouble(dataGridViewRow5.Cells["Vales"].Value);
									num25 += Conversions.ToDouble(dataGridViewRow5.Cells["Otros"].Value);
									text4 = "Select m from H";
									sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text4);
									bool flag486 = sqlDataReader.Read();
									if (flag486)
									{
										string text26 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
										text4 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text26.ToString() + "'";
										sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
										bool hasRows64 = sqlDataReader.HasRows;
										if (hasRows64)
										{
											while (sqlDataReader.Read())
											{
												string text21 = Conversions.ToString(sqlDataReader[0]);
												string text22 = Conversions.ToString(sqlDataReader[1]);
												bool flag487 = Conversions.ToDouble(text22) == 4.0;
												if (flag487)
												{
													num20 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag488 = Conversions.ToDouble(text22) == 3.0;
												if (flag488)
												{
													num21 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag489 = Conversions.ToDouble(text22) == 1.0;
												if (flag489)
												{
													num22 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
												bool flag490 = Conversions.ToDouble(text22) == 2.0;
												if (flag490)
												{
													num23 += -Conversions.ToDouble(this.PrecioNuevo.ToString());
												}
											}
										}
										else
										{
											num25 += 0.0;
											num26 += 0.0;
										}
									}
									sqlDataReader.Close();
								}
								num54 += Conversions.ToDouble(dataGridViewRow5.Cells["Propina"].Value);
								bool flag491 = Operators.ConditionalCompareObjectEqual(dataGridViewRow5.Cells["Facturado"].Value, "Si", false);
								if (flag491)
								{
									num28 += Conversions.ToDouble(dataGridViewRow5.Cells["Total Original"].Value) - this.PrecioNuevo;
								}
								checked
								{
									num2++;
								}
							}
							else
							{
								dataGridViewRow5.DefaultCellStyle.BackColor = Color.White;
								dataGridViewRow5.Cells["Eliminar"].Value = false;
							}
							bool flag492 = Conversions.ToBoolean(Operators.AndObject(this.CheckBoxCuentasCanceladas.Checked, Operators.CompareObjectEqual(dataGridViewRow5.Cells["Cancel."].Value, "Si", false)));
							checked
							{
								if (flag492)
								{
									dataGridViewRow5.DefaultCellStyle.BackColor = Color.Red;
									dataGridViewRow5.Cells["Eliminar"].Value = true;
									dataGridViewRow5.Cells[11].Value = this.PrecioNuevo.ToString();
									num2++;
								}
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
				}
				bool checked4 = this.chkEliminaProp.Checked;
				if (checked4)
				{
				}
				bool checked5 = this.chkEliminaRet.Checked;
				if (checked5)
				{
					bool flag493 = Operators.CompareString(text3, "Todas", false) == 0;
					double num55 = default(double);
					if (flag493)
					{
						text4 = string.Concat(new string[]
						{
							"select case when sum(propina) is null Then 0 else sum(propina ) end from chequesf where idturno in (\r\n                    SELECT idturno FROM turnosf\r\n                    WHERE turnosf.apertura BETWEEN   '",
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
						bool hasRows65 = sqlDataReader.HasRows;
						if (hasRows65)
						{
							num55 = Conversions.ToDouble(sqlDataReader[0]);
						}
						sqlDataReader.Close();
					}
					bool flag494 = Operators.CompareString(text3, "Todas", false) != 0;
					if (flag494)
					{
						text4 = string.Concat(new string[]
						{
							"select case when sum(propina) is null Then 0 else sum(propina ) end from chequesf where idturno in (\r\n                    SELECT idturno FROM turnosf \r\n                    WHERE turnosf.apertura BETWEEN   '",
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
						bool hasRows66 = sqlDataReader.HasRows;
						if (hasRows66)
						{
							num55 = Conversions.ToDouble(sqlDataReader[0]);
						}
						sqlDataReader.Close();
					}
					double num56 = 0.0;
					double num57 = 0.0;
					bool flag495 = Operators.CompareString(text3, "Todas", false) == 0;
					double num58 = default(double);
					double num59 = default(double);
					if (flag495)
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
							"' and facturado = '1'  and cancelado='0' "
						});
						sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
						sqlDataReader.Read();
						bool hasRows67 = sqlDataReader.HasRows;
						if (hasRows67)
						{
							num58 = Conversions.ToDouble(sqlDataReader[0]);
							num59 = Conversions.ToDouble(sqlDataReader[0]);
							this.lblventaFacturada.Text = "$ " + num59.ToString("N2");
						}
						sqlDataReader.Close();
					}
					bool flag496 = Operators.CompareString(text3, "Todas", false) != 0;
					if (flag496)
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
							text3,
							"'  and cancelado='0'"
						});
						sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
						sqlDataReader.Read();
						bool hasRows68 = sqlDataReader.HasRows;
						if (hasRows68)
						{
							num58 = Conversions.ToDouble(sqlDataReader[0]);
							num59 = Conversions.ToDouble(sqlDataReader[0]);
							this.lblventaFacturada.Text = "$ " + num59.ToString("N2");
						}
						sqlDataReader.Close();
					}
					bool flag497 = Operators.CompareString(text3, "Todas", false) == 0;
					double num60 = default(double);
					if (flag497)
					{
						text4 = string.Concat(new string[]
						{
							"select case when sum(tarjeta) is null Then 0 else sum(tarjeta ) end from chequesf where idturno in (\r\n                    SELECT idturno FROM turnosf \r\n                    WHERE turnosf.apertura BETWEEN '",
							text,
							"' AND '",
							text2,
							"' AND \r\n                    cierre is not null and idempresa='",
							Tools.id_Empresa,
							"'  and cancelado='0')\r\n                    and idempresa='",
							Tools.id_Empresa,
							"'"
						});
						sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
						sqlDataReader.Read();
						bool hasRows69 = sqlDataReader.HasRows;
						if (hasRows69)
						{
							num60 = Conversions.ToDouble(sqlDataReader[0]);
						}
						sqlDataReader.Close();
					}
					bool flag498 = Operators.CompareString(text3, "Todas", false) != 0;
					if (flag498)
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
							text3,
							"'  and cancelado='0'"
						});
						sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
						sqlDataReader.Read();
						bool hasRows70 = sqlDataReader.HasRows;
						if (hasRows70)
						{
							num60 = Conversions.ToDouble(sqlDataReader[0]);
						}
						sqlDataReader.Close();
					}
					bool flag499 = Operators.CompareString(text3, "Todas", false) == 0;
					double num61 = default(double);
					if (flag499)
					{
						text4 = string.Concat(new string[]
						{
							"select case when sum(otros) is null Then 0 else sum(otros) end from chequesf where idturno in (\r\n                    SELECT idturno FROM turnosf\r\n                    WHERE turnosf.apertura BETWEEN '",
							text,
							"' AND '",
							text2,
							"' AND \r\n                    cierre is not null and idempresa='",
							Tools.id_Empresa,
							"')\r\n                    and idempresa='",
							Tools.id_Empresa,
							"'  and cancelado='0'"
						});
						sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
						sqlDataReader.Read();
						bool hasRows71 = sqlDataReader.HasRows;
						if (hasRows71)
						{
							num61 = Conversions.ToDouble(sqlDataReader[0]);
						}
						sqlDataReader.Close();
					}
					bool flag500 = Operators.CompareString(text3, "Todas", false) != 0;
					if (flag500)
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
							text3,
							"'  and cancelado='0'"
						});
						sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
						sqlDataReader.Read();
						bool hasRows72 = sqlDataReader.HasRows;
						if (hasRows72)
						{
							num61 = Conversions.ToDouble(sqlDataReader[0]);
						}
						sqlDataReader.Close();
					}
					bool flag501 = Operators.CompareString(text3, "Todas", false) == 0;
					double num62 = default(double);
					if (flag501)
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
							"'  and cancelado='0'"
						});
						sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
						sqlDataReader.Read();
						bool hasRows73 = sqlDataReader.HasRows;
						if (hasRows73)
						{
							num62 = Conversions.ToDouble(sqlDataReader[0]);
						}
						sqlDataReader.Close();
					}
					bool flag502 = Operators.CompareString(text3, "Todas", false) != 0;
					if (flag502)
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
							text3,
							"' and cancelado='0'"
						});
						sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
						sqlDataReader.Read();
						bool hasRows74 = sqlDataReader.HasRows;
						if (hasRows74)
						{
							num62 = Conversions.ToDouble(sqlDataReader[0]);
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
					bool hasRows75 = sqlDataReader.HasRows;
					double num63 = default(double);
					if (hasRows75)
					{
						num63 = Conversions.ToDouble(sqlDataReader[0]);
					}
					sqlDataReader.Close();
					this.lblcortetarjetaanterior.Text = "$ " + num60.ToString("N2");
					this.lblcorteefectivoanterior.Text = "$ " + num14.ToString("N2");
					this.lblcorteanteriorvales.Text = "$ " + num62.ToString("N2");
					this.lblcorteanteriorotros.Text = "$ " + num61.ToString("N2");
					this.lblcorteanteriordepositosenefectivo.Text = "$ " + num57.ToString("N2");
					this.lblcorteanteriorretirosefectivo.Text = "$ " + num56.ToString("N2");
					this.lblcorteanteriorpropinas.Text = "$ " + num55.ToString("N2");
					this.lblcorteanteriorsaldo.Text = "$ " + (num14 + num60 + num61 + num62 + num57 - num56 - num55 + num63).ToString("N2");
					this.lblcorteanteriorefectivofinal.Text = "$ " + (num14 + num57 - num56 - num55 + num63).ToString("N2");
					this.lblcortefondoinicialanterior.Text = "$ " + num63.ToString("N2");
					bool checked6 = this.CheckBoxfondocaja.Checked;
					if (checked6)
					{
						this.lblfondoinicialnuevo.Text = "$ 0.00";
					}
					else
					{
						this.lblfondoinicialnuevo.Text = "$ " + num63.ToString("N2");
					}
					this.txtVales.Text = "$ " + num62.ToString("N2");
					this.txtdifvales.Text = "$ " + (num62 - num26 - num21).ToString("N2");
					this.txtVentasOtros.Text = "$ " + num61.ToString("N2");
					this.txtdifotros.Text = "$ " + (num61 - num25 - num20).ToString("N2");
					this.txtVentaTarjeta.Text = "$ " + num60.ToString("N2");
					this.txtDifTarjeta.Text = "$ " + (num60 - num24 - num23).ToString("N2");
					this.txtDepositos.Text = "$ " + num57.ToString("N2");
					this.txtretirostotal.Text = "$ " + num56.ToString("N2");
					this.txtTotalPropinas.Text = "$ " + num55.ToString("N2");
					this.txttotalnuevopropinas.Text = "$ " + (num55 - num54).ToString("N2");
					this.txtCuentasModificar.Text = num2.ToString();
					this.txtCuentasTotal.Text = num.ToString();
					this.txtImpAnterior.Text = "$ " + num12.ToString("N2");
					this.txtImpNuevo.Text = "$ " + (num12 - num17).ToString("N2");
					this.txtEfectivoAnt.Text = "$ " + num14.ToString("N2");
					this.txtEfectivoFiscal.Text = "$ " + (num14 - num19 - num22).ToString("N2");
					this.txtDifImporte.Text = "$ " + num17.ToString("N2");
					this.txtDifPorcen.Text = "% " + (100.0 / Conversions.ToDouble(this.txtImpAnterior.Text) * Conversions.ToDouble(this.txtDifImporte.Text)).ToString("N2");
					this.txtObjetivo.Text = "$ " + num16.ToString("N2");
					bool flag503 = !this.chkEliminaRet.Checked;
					if (flag503)
					{
						this.lblcortenuevodepositos.Text = "$ " + num57.ToString("N2");
						this.lblcortenuevoretiros.Text = "$ " + num56.ToString("N2");
					}
					else
					{
						this.lblcortenuevodepositos.Text = "$ 0.00";
						this.lblcortenuevoretiros.Text = "$ 0.00";
					}
					bool flag504 = !this.chkEliminaProp.Checked;
					if (flag504)
					{
						this.lblpropinascortenuevo.Text = "$ " + (num55 - num54).ToString("N2");
					}
					else
					{
						this.lblpropinascortenuevo.Text = "$ 0.00";
					}
					double num64 = num12 - num59;
					this.lblventasinfacturarcorte.Text = "$ " + num64.ToString("N2");
					this.lblfacturapub.Text = "$ " + num64.ToString("N2");
					double num65 = Conversions.ToDouble(this.txtImpNuevo.Text);
					this.txtVentaFacturada.Text = "$ " + (num58 - num28).ToString("N2");
					double num66 = Conversions.ToDouble(this.txtVentaFacturada.Text);
					this.txtFacturaPUB.Text = "$ " + (num65 - num66).ToString("N2");
					this.txtventasinfacturar.Text = "$ " + (num65 - num66).ToString("N2");
					double num44 = Conversions.ToDouble(this.txtdifvales.Text);
					this.lblcortenuevovales.Text = "$ " + num44.ToString("N2");
					double num45 = Conversions.ToDouble(this.txtdifotros.Text);
					this.lblcortenuevotros.Text = "$ " + num45.ToString("N2");
					double num46 = Conversions.ToDouble(this.txtDifTarjeta.Text);
					this.lblcortetarjetanuevo.Text = "$ " + num46.ToString("N2");
					double num47 = Conversions.ToDouble(this.txtEfectivoFiscal.Text);
					this.lblcorteefectivonuevo.Text = "$ " + num47.ToString("N2");
					double num48 = Conversions.ToDouble(this.lblpropinascortenuevo.Text);
					double num49 = Conversions.ToDouble(this.lblcortenuevoretiros.Text);
					double num50 = Conversions.ToDouble(this.lblcortenuevodepositos.Text);
					double num51 = Conversions.ToDouble(this.lblfondoinicialnuevo.Text);
					this.lblsaldofinarlcortenuevo.Text = "$ " + (num47 + num46 + num45 + num44 - num48 - num49 + num50 + num51).ToString("N2");
					this.lblEfectivonuevocorte.Text = "$ " + (num47 - num48 - num49 + num50 + num51).ToString("N2");
					this.txtEfectivoCaja.Text = "$ " + (num47 - num48 - num49 + num50 + num51).ToString("N2");
					this.DifPorcentajeSin = (100.0 / Conversions.ToDouble(this.txtImpAnterior.Text) * Conversions.ToDouble(this.txtDifImporte.Text)).ToString("N2");
					this.lblventafacturanew.Text = this.txtVentaFacturada.Text;
					this.lblventasinfacturarnew.Text = this.txtventasinfacturar.Text;
					this.lblfacturapubnew.Text = this.txtFacturaPUB.Text;
					bool flag505 = (Conversions.ToDouble(this.txtMinimo.Text) == 0.0) & (Conversions.ToDouble(this.txtDescto.Text) == 0.0);
					if (flag505)
					{
						this.dgvNotas.Columns[18].Visible = false;
					}
					else
					{
						bool flag506 = (Conversions.ToDouble(this.txtMinimo.Text) != 0.0) & (Conversions.ToDouble(this.txtDescto.Text) == 0.0);
						if (flag506)
						{
							this.dgvNotas.Columns[18].Visible = true;
						}
						else
						{
							bool flag507 = (Conversions.ToDouble(this.txtMinimo.Text) == 0.0) & (Conversions.ToDouble(this.txtDescto.Text) != 0.0);
							if (flag507)
							{
								this.dgvNotas.Columns[18].Visible = true;
							}
						}
					}
					try
					{
						foreach (object obj6 in ((IEnumerable)this.dgvNotas.Rows))
						{
							DataGridViewRow dataGridViewRow6 = (DataGridViewRow)obj6;
							bool flag508 = Operators.ConditionalCompareObjectEqual(dataGridViewRow6.Cells["Total Original"].Value, 0, false);
							if (flag508)
							{
								dataGridViewRow6.DefaultCellStyle.BackColor = Color.LightBlue;
								dataGridViewRow6.Cells["Eliminar"].Value = false;
								dataGridViewRow6.Cells["Total con Prod. Eliminados"].Value = 0;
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
					bool flag509 = Conversions.ToDouble(this.txtCuentasModificar.Text) != 0.0;
					if (flag509)
					{
						this.btnAplicar.Enabled = true;
					}
					bool flag510 = Operators.CompareString(this.txtCuentasTotal.Text, "0", false) == 0;
					if (flag510)
					{
						Interaction.MsgBox("No hay cuentas para modificar en le periodo seleccionado, intenta nuevamente con otro periodo o contacta a tu administrador del sistema!", MsgBoxStyle.OkOnly, null);
					}
					this.SacandoDiferencias();
					this.dgvNotas.ClearSelection();
				}
			}
		}

		// Token: 0x060006EC RID: 1772 RVA: 0x0005CF48 File Offset: 0x0005B348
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

		// Token: 0x060006ED RID: 1773 RVA: 0x0005D048 File Offset: 0x0005B448
		private void dgvNotas_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			SqlQuery sqlQuery = new SqlQuery();
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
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
					string text = "SELECT c from H";
					SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
					bool flag3 = sqlDataReader.Read();
					if (flag3)
					{
						this.PrecioNuevo = Conversions.ToDouble(Tools.Desencriptar(sqlDataReader[0].ToString().Trim()));
					}
					double num = Conversions.ToDouble(this.dgvNotas.Rows[rowIndex].Cells["Descto %"].Value);
					this.PrecioNuevo -= this.PrecioNuevo / 100.0 * num;
					TextBox textBox;
					(textBox = this.txtCuentasModificar).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + 1.0);
					(textBox = this.txtImpNuevo).Text = Conversions.ToString(Operators.SubtractObject(textBox.Text, Operators.SubtractObject(this.dgvNotas.Rows[rowIndex].Cells["Total Original"].Value, this.PrecioNuevo.ToString())));
					(textBox = this.txtDifImporte).Text = Conversions.ToString(Operators.AddObject(textBox.Text, Operators.SubtractObject(this.dgvNotas.Rows[rowIndex].Cells["Total Original"].Value, this.PrecioNuevo.ToString())));
					this.dgvNotas.Rows[e.RowIndex].Cells[11].Value = this.PrecioNuevo.ToString();
					bool flag4 = Conversions.ToBoolean(Operators.AndObject(Operators.CompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["Cancel."].Value, "Si", false), Operators.CompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["Eliminar"].Value, true, false)));
					if (flag4)
					{
						(textBox = this.txtImpNuevo).Text = Conversions.ToString(Operators.AddObject(textBox.Text, Operators.SubtractObject(this.dgvNotas.Rows[rowIndex].Cells["Total Original"].Value, this.PrecioNuevo.ToString())));
						(textBox = this.txtDifImporte).Text = Conversions.ToString(Operators.SubtractObject(textBox.Text, Operators.SubtractObject(this.dgvNotas.Rows[rowIndex].Cells["Total Original"].Value, this.PrecioNuevo.ToString())));
					}
					bool flag5 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["Eliminar"].Value, true, false), Operators.CompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["Cancel."].Value, "No", false)), Operators.CompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["Otros"].Value, 0, false)), Operators.CompareObjectNotEqual(this.dgvNotas.Rows[rowIndex].Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectNotEqual(this.dgvNotas.Rows[rowIndex].Cells["Efectivo"].Value, this.dgvNotas.Rows[rowIndex].Cells["Total con Prod. Eliminados"].Value, false)), Operators.CompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["Vales"].Value, 0, false)), Operators.CompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["Tarjeta"].Value, 0, false)));
					if (flag5)
					{
						(textBox = this.txtEfectivoFiscal).Text = Conversions.ToString(Operators.SubtractObject(textBox.Text, this.dgvNotas.Rows[rowIndex].Cells["Efectivo"].Value));
						(textBox = this.txtEfectivoCaja).Text = Conversions.ToString(Operators.SubtractObject(textBox.Text, this.dgvNotas.Rows[rowIndex].Cells["Efectivo"].Value));
						text = "Select i from H";
						sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
						bool flag6 = sqlDataReader.Read();
						if (flag6)
						{
							string text2 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
							text = "select idformadepago , tipo from formasdepago where idformadepago = '" + text2.ToString() + "'";
							sqlDataReader = (SqlDataReader)sqlQuery.execReader(text);
							bool hasRows = sqlDataReader.HasRows;
							if (hasRows)
							{
								while (sqlDataReader.Read())
								{
									string text3 = Conversions.ToString(sqlDataReader[0]);
									string text4 = Conversions.ToString(sqlDataReader[1]);
									bool flag7 = Conversions.ToDouble(text4) == 4.0;
									if (flag7)
									{
										(textBox = this.txtdifotros).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + Conversions.ToDouble(this.PrecioNuevo.ToString()));
									}
									bool flag8 = Conversions.ToDouble(text4) == 3.0;
									if (flag8)
									{
										(textBox = this.txtdifvales).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + Conversions.ToDouble(this.PrecioNuevo.ToString()));
									}
									bool flag9 = Conversions.ToDouble(text4) == 1.0;
									if (flag9)
									{
										(textBox = this.txtEfectivoFiscal).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + Conversions.ToDouble(this.PrecioNuevo.ToString()));
										(textBox = this.txtEfectivoCaja).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + Conversions.ToDouble(this.PrecioNuevo.ToString()));
									}
									bool flag10 = Conversions.ToDouble(text4) == 2.0;
									if (flag10)
									{
										(textBox = this.txtDifTarjeta).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + Conversions.ToDouble(this.PrecioNuevo.ToString()));
									}
								}
							}
							else
							{
								(textBox = this.txtEfectivoFiscal).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + 0.0);
								(textBox = this.txtEfectivoCaja).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + 0.0);
							}
						}
						sqlDataReader.Close();
					}
					bool flag11 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["Eliminar"].Value, true, false), Operators.CompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["Cancel."].Value, "No", false)), Operators.CompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["Otros"].Value, 0, false)), Operators.CompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["Vales"].Value, 0, false)), Operators.CompareObjectNotEqual(this.dgvNotas.Rows[rowIndex].Cells["Tarjeta"].Value, 0, false)));
					if (flag11)
					{
						(textBox = this.txtDifTarjeta).Text = Conversions.ToString(Operators.SubtractObject(textBox.Text, this.dgvNotas.Rows[rowIndex].Cells["Tarjeta"].Value));
						text = "Select j from H";
						sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
						bool flag12 = sqlDataReader.Read();
						if (flag12)
						{
							string text5 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
							text = "select idformadepago , tipo from formasdepago where idformadepago = '" + text5.ToString() + "'";
							sqlDataReader = (SqlDataReader)sqlQuery.execReader(text);
							bool hasRows2 = sqlDataReader.HasRows;
							if (hasRows2)
							{
								while (sqlDataReader.Read())
								{
									string text3 = Conversions.ToString(sqlDataReader[0]);
									string text4 = Conversions.ToString(sqlDataReader[1]);
									bool flag13 = Conversions.ToDouble(text4) == 4.0;
									if (flag13)
									{
										(textBox = this.txtdifotros).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + Conversions.ToDouble(this.PrecioNuevo.ToString()));
									}
									bool flag14 = Conversions.ToDouble(text4) == 3.0;
									if (flag14)
									{
										(textBox = this.txtdifvales).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + Conversions.ToDouble(this.PrecioNuevo.ToString()));
									}
									bool flag15 = Conversions.ToDouble(text4) == 1.0;
									if (flag15)
									{
										(textBox = this.txtEfectivoFiscal).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + Conversions.ToDouble(this.PrecioNuevo.ToString()));
										(textBox = this.txtEfectivoCaja).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + Conversions.ToDouble(this.PrecioNuevo.ToString()));
									}
									bool flag16 = Conversions.ToDouble(text4) == 2.0;
									if (flag16)
									{
										(textBox = this.txtDifTarjeta).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + Conversions.ToDouble(this.PrecioNuevo.ToString()));
									}
								}
							}
							else
							{
								(textBox = this.txtDifTarjeta).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + 0.0);
							}
						}
						sqlDataReader.Close();
					}
					bool flag17 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["Eliminar"].Value, true, false), Operators.CompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["Cancel."].Value, "No", false)), Operators.CompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["Otros"].Value, 0, false)), Operators.CompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectNotEqual(this.dgvNotas.Rows[rowIndex].Cells["Vales"].Value, 0, false)), Operators.CompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["Tarjeta"].Value, 0, false)));
					if (flag17)
					{
						(textBox = this.txtdifvales).Text = Conversions.ToString(Operators.SubtractObject(textBox.Text, this.dgvNotas.Rows[rowIndex].Cells["Vales"].Value));
						text = "Select k from H";
						sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
						bool flag18 = sqlDataReader.Read();
						if (flag18)
						{
							string text6 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
							text = "select idformadepago , tipo from formasdepago where idformadepago = '" + text6.ToString() + "'";
							sqlDataReader = (SqlDataReader)sqlQuery.execReader(text);
							bool hasRows3 = sqlDataReader.HasRows;
							if (hasRows3)
							{
								while (sqlDataReader.Read())
								{
									string text3 = Conversions.ToString(sqlDataReader[0]);
									string text4 = Conversions.ToString(sqlDataReader[1]);
									bool flag19 = Conversions.ToDouble(text4) == 4.0;
									if (flag19)
									{
										(textBox = this.txtdifotros).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + Conversions.ToDouble(this.PrecioNuevo.ToString()));
									}
									bool flag20 = Conversions.ToDouble(text4) == 3.0;
									if (flag20)
									{
										(textBox = this.txtdifvales).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + Conversions.ToDouble(this.PrecioNuevo.ToString()));
									}
									bool flag21 = Conversions.ToDouble(text4) == 1.0;
									if (flag21)
									{
										(textBox = this.txtEfectivoFiscal).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + Conversions.ToDouble(this.PrecioNuevo.ToString()));
										(textBox = this.txtEfectivoCaja).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + Conversions.ToDouble(this.PrecioNuevo.ToString()));
									}
									bool flag22 = Conversions.ToDouble(text4) == 2.0;
									if (flag22)
									{
										(textBox = this.txtDifTarjeta).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + Conversions.ToDouble(this.PrecioNuevo.ToString()));
									}
								}
							}
							else
							{
								(textBox = this.txtdifvales).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + 0.0);
							}
						}
						sqlDataReader.Close();
					}
					bool flag23 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["Eliminar"].Value, true, false), Operators.CompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["Cancel."].Value, "No", false)), Operators.CompareObjectNotEqual(this.dgvNotas.Rows[rowIndex].Cells["Otros"].Value, 0, false)), Operators.CompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["Vales"].Value, 0, false)), Operators.CompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["Tarjeta"].Value, 0, false)));
					if (flag23)
					{
						(textBox = this.txtdifotros).Text = Conversions.ToString(Operators.SubtractObject(textBox.Text, this.dgvNotas.Rows[rowIndex].Cells["Otros"].Value));
						text = "Select l from H";
						sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
						bool flag24 = sqlDataReader.Read();
						if (flag24)
						{
							string text7 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
							text = "select idformadepago , tipo from formasdepago where idformadepago = '" + text7.ToString() + "'";
							sqlDataReader = (SqlDataReader)sqlQuery.execReader(text);
							bool hasRows4 = sqlDataReader.HasRows;
							if (hasRows4)
							{
								while (sqlDataReader.Read())
								{
									string text3 = Conversions.ToString(sqlDataReader[0]);
									string text4 = Conversions.ToString(sqlDataReader[1]);
									bool flag25 = Conversions.ToDouble(text4) == 4.0;
									if (flag25)
									{
										(textBox = this.txtdifotros).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + Conversions.ToDouble(this.PrecioNuevo.ToString()));
									}
									bool flag26 = Conversions.ToDouble(text4) == 3.0;
									if (flag26)
									{
										(textBox = this.txtdifvales).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + Conversions.ToDouble(this.PrecioNuevo.ToString()));
									}
									bool flag27 = Conversions.ToDouble(text4) == 1.0;
									if (flag27)
									{
										(textBox = this.txtEfectivoFiscal).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + Conversions.ToDouble(this.PrecioNuevo.ToString()));
										(textBox = this.txtEfectivoCaja).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + Conversions.ToDouble(this.PrecioNuevo.ToString()));
									}
									bool flag28 = Conversions.ToDouble(text4) == 2.0;
									if (flag28)
									{
										(textBox = this.txtDifTarjeta).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + Conversions.ToDouble(this.PrecioNuevo.ToString()));
									}
								}
							}
							else
							{
								(textBox = this.txtdifotros).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + 0.0);
							}
						}
						sqlDataReader.Close();
					}
					bool flag29 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["Eliminar"].Value, true, false), Operators.CompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["Cancel."].Value, "No", false)), Operators.CompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["Otros"].Value, 0, false)), Operators.CompareObjectNotEqual(this.dgvNotas.Rows[rowIndex].Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["Vales"].Value, 0, false)), Operators.CompareObjectNotEqual(this.dgvNotas.Rows[rowIndex].Cells["Tarjeta"].Value, 0, false)));
					if (flag29)
					{
						(textBox = this.txtDifTarjeta).Text = Conversions.ToString(Operators.SubtractObject(textBox.Text, this.dgvNotas.Rows[rowIndex].Cells["Tarjeta"].Value));
						(textBox = this.txtEfectivoCaja).Text = Conversions.ToString(Operators.SubtractObject(textBox.Text, this.dgvNotas.Rows[rowIndex].Cells["Efectivo"].Value));
						(textBox = this.txtEfectivoFiscal).Text = Conversions.ToString(Operators.SubtractObject(textBox.Text, this.dgvNotas.Rows[rowIndex].Cells["Efectivo"].Value));
						text = "Select m from H";
						sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
						bool flag30 = sqlDataReader.Read();
						if (flag30)
						{
							string text8 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
							text = "select idformadepago , tipo from formasdepago where idformadepago = '" + text8.ToString() + "'";
							sqlDataReader = (SqlDataReader)sqlQuery.execReader(text);
							bool hasRows5 = sqlDataReader.HasRows;
							if (hasRows5)
							{
								while (sqlDataReader.Read())
								{
									string text3 = Conversions.ToString(sqlDataReader[0]);
									string text4 = Conversions.ToString(sqlDataReader[1]);
									bool flag31 = Conversions.ToDouble(text4) == 4.0;
									if (flag31)
									{
										(textBox = this.txtdifotros).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + Conversions.ToDouble(this.PrecioNuevo.ToString()));
									}
									bool flag32 = Conversions.ToDouble(text4) == 3.0;
									if (flag32)
									{
										(textBox = this.txtdifvales).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + Conversions.ToDouble(this.PrecioNuevo.ToString()));
									}
									bool flag33 = Conversions.ToDouble(text4) == 1.0;
									if (flag33)
									{
										(textBox = this.txtEfectivoFiscal).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + Conversions.ToDouble(this.PrecioNuevo.ToString()));
										(textBox = this.txtEfectivoCaja).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + Conversions.ToDouble(this.PrecioNuevo.ToString()));
									}
									bool flag34 = Conversions.ToDouble(text4) == 2.0;
									if (flag34)
									{
										(textBox = this.txtDifTarjeta).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + Conversions.ToDouble(this.PrecioNuevo.ToString()));
									}
								}
							}
							else
							{
								(textBox = this.txtEfectivoFiscal).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + 0.0);
								(textBox = this.txtDifTarjeta).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + 0.0);
								(textBox = this.txtEfectivoCaja).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + 0.0);
							}
						}
						sqlDataReader.Close();
					}
					bool flag35 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["Eliminar"].Value, true, false), Operators.CompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["Cancel."].Value, "No", false)), Operators.CompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["Otros"].Value, 0, false)), Operators.CompareObjectNotEqual(this.dgvNotas.Rows[rowIndex].Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectNotEqual(this.dgvNotas.Rows[rowIndex].Cells["Vales"].Value, 0, false)), Operators.CompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["Tarjeta"].Value, 0, false)));
					if (flag35)
					{
						(textBox = this.txtdifvales).Text = Conversions.ToString(Operators.SubtractObject(textBox.Text, this.dgvNotas.Rows[rowIndex].Cells["Vales"].Value));
						(textBox = this.txtEfectivoCaja).Text = Conversions.ToString(Operators.SubtractObject(textBox.Text, this.dgvNotas.Rows[rowIndex].Cells["Efectivo"].Value));
						(textBox = this.txtEfectivoFiscal).Text = Conversions.ToString(Operators.SubtractObject(textBox.Text, this.dgvNotas.Rows[rowIndex].Cells["Efectivo"].Value));
						text = "Select m from H";
						sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
						bool flag36 = sqlDataReader.Read();
						if (flag36)
						{
							string text8 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
							text = "select idformadepago , tipo from formasdepago where idformadepago = '" + text8.ToString() + "'";
							sqlDataReader = (SqlDataReader)sqlQuery.execReader(text);
							bool hasRows6 = sqlDataReader.HasRows;
							if (hasRows6)
							{
								while (sqlDataReader.Read())
								{
									string text3 = Conversions.ToString(sqlDataReader[0]);
									string text4 = Conversions.ToString(sqlDataReader[1]);
									bool flag37 = Conversions.ToDouble(text4) == 4.0;
									if (flag37)
									{
										(textBox = this.txtdifotros).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + Conversions.ToDouble(this.PrecioNuevo.ToString()));
									}
									bool flag38 = Conversions.ToDouble(text4) == 3.0;
									if (flag38)
									{
										(textBox = this.txtdifvales).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + Conversions.ToDouble(this.PrecioNuevo.ToString()));
									}
									bool flag39 = Conversions.ToDouble(text4) == 1.0;
									if (flag39)
									{
										(textBox = this.txtEfectivoFiscal).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + Conversions.ToDouble(this.PrecioNuevo.ToString()));
										(textBox = this.txtEfectivoCaja).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + Conversions.ToDouble(this.PrecioNuevo.ToString()));
									}
									bool flag40 = Conversions.ToDouble(text4) == 2.0;
									if (flag40)
									{
										(textBox = this.txtDifTarjeta).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + Conversions.ToDouble(this.PrecioNuevo.ToString()));
									}
								}
							}
							else
							{
								(textBox = this.txtEfectivoFiscal).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + 0.0);
								(textBox = this.txtdifvales).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + 0.0);
								(textBox = this.txtEfectivoCaja).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + 0.0);
							}
						}
						sqlDataReader.Close();
					}
					bool flag41 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["Eliminar"].Value, true, false), Operators.CompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["Cancel."].Value, "No", false)), Operators.CompareObjectNotEqual(this.dgvNotas.Rows[rowIndex].Cells["Otros"].Value, 0, false)), Operators.CompareObjectNotEqual(this.dgvNotas.Rows[rowIndex].Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["Vales"].Value, 0, false)), Operators.CompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["Tarjeta"].Value, 0, false)));
					if (flag41)
					{
						(textBox = this.txtdifotros).Text = Conversions.ToString(Operators.SubtractObject(textBox.Text, this.dgvNotas.Rows[rowIndex].Cells["Otros"].Value));
						(textBox = this.txtEfectivoCaja).Text = Conversions.ToString(Operators.SubtractObject(textBox.Text, this.dgvNotas.Rows[rowIndex].Cells["Efectivo"].Value));
						(textBox = this.txtEfectivoFiscal).Text = Conversions.ToString(Operators.SubtractObject(textBox.Text, this.dgvNotas.Rows[rowIndex].Cells["Efectivo"].Value));
						text = "Select m from H";
						sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
						bool flag42 = sqlDataReader.Read();
						if (flag42)
						{
							string text8 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
							text = "select idformadepago , tipo from formasdepago where idformadepago = '" + text8.ToString() + "'";
							sqlDataReader = (SqlDataReader)sqlQuery.execReader(text);
							bool hasRows7 = sqlDataReader.HasRows;
							if (hasRows7)
							{
								while (sqlDataReader.Read())
								{
									string text3 = Conversions.ToString(sqlDataReader[0]);
									string text4 = Conversions.ToString(sqlDataReader[1]);
									bool flag43 = Conversions.ToDouble(text4) == 4.0;
									if (flag43)
									{
										(textBox = this.txtdifotros).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + Conversions.ToDouble(this.PrecioNuevo.ToString()));
									}
									bool flag44 = Conversions.ToDouble(text4) == 3.0;
									if (flag44)
									{
										(textBox = this.txtdifvales).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + Conversions.ToDouble(this.PrecioNuevo.ToString()));
									}
									bool flag45 = Conversions.ToDouble(text4) == 1.0;
									if (flag45)
									{
										(textBox = this.txtEfectivoFiscal).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + Conversions.ToDouble(this.PrecioNuevo.ToString()));
										(textBox = this.txtEfectivoCaja).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + Conversions.ToDouble(this.PrecioNuevo.ToString()));
									}
									bool flag46 = Conversions.ToDouble(text4) == 2.0;
									if (flag46)
									{
										(textBox = this.txtDifTarjeta).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + Conversions.ToDouble(this.PrecioNuevo.ToString()));
									}
								}
							}
							else
							{
								(textBox = this.txtEfectivoFiscal).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + 0.0);
								(textBox = this.txtdifotros).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + 0.0);
								(textBox = this.txtEfectivoCaja).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + 0.0);
							}
						}
						sqlDataReader.Close();
					}
					bool flag47 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["Eliminar"].Value, true, false), Operators.CompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["Cancel."].Value, "No", false)), Operators.CompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["Otros"].Value, 0, false)), Operators.CompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectNotEqual(this.dgvNotas.Rows[rowIndex].Cells["Vales"].Value, 0, false)), Operators.CompareObjectNotEqual(this.dgvNotas.Rows[rowIndex].Cells["Tarjeta"].Value, 0, false)));
					if (flag47)
					{
						(textBox = this.txtDifTarjeta).Text = Conversions.ToString(Operators.SubtractObject(textBox.Text, this.dgvNotas.Rows[rowIndex].Cells["Tarjeta"].Value));
						(textBox = this.txtdifvales).Text = Conversions.ToString(Operators.SubtractObject(textBox.Text, this.dgvNotas.Rows[rowIndex].Cells["Vales"].Value));
						text = "Select m from H";
						sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
						bool flag48 = sqlDataReader.Read();
						if (flag48)
						{
							string text8 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
							text = "select idformadepago , tipo from formasdepago where idformadepago = '" + text8.ToString() + "'";
							sqlDataReader = (SqlDataReader)sqlQuery.execReader(text);
							bool hasRows8 = sqlDataReader.HasRows;
							if (hasRows8)
							{
								while (sqlDataReader.Read())
								{
									string text3 = Conversions.ToString(sqlDataReader[0]);
									string text4 = Conversions.ToString(sqlDataReader[1]);
									bool flag49 = Conversions.ToDouble(text4) == 4.0;
									if (flag49)
									{
										(textBox = this.txtdifotros).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + Conversions.ToDouble(this.PrecioNuevo.ToString()));
									}
									bool flag50 = Conversions.ToDouble(text4) == 3.0;
									if (flag50)
									{
										(textBox = this.txtdifvales).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + Conversions.ToDouble(this.PrecioNuevo.ToString()));
									}
									bool flag51 = Conversions.ToDouble(text4) == 1.0;
									if (flag51)
									{
										(textBox = this.txtEfectivoFiscal).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + Conversions.ToDouble(this.PrecioNuevo.ToString()));
										(textBox = this.txtEfectivoCaja).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + Conversions.ToDouble(this.PrecioNuevo.ToString()));
									}
									bool flag52 = Conversions.ToDouble(text4) == 2.0;
									if (flag52)
									{
										(textBox = this.txtDifTarjeta).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + Conversions.ToDouble(this.PrecioNuevo.ToString()));
									}
								}
							}
							else
							{
								(textBox = this.txtDifTarjeta).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + 0.0);
								(textBox = this.txtdifvales).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + 0.0);
							}
						}
						sqlDataReader.Close();
					}
					bool flag53 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["Eliminar"].Value, true, false), Operators.CompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["Cancel."].Value, "No", false)), Operators.CompareObjectNotEqual(this.dgvNotas.Rows[rowIndex].Cells["Otros"].Value, 0, false)), Operators.CompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["Vales"].Value, 0, false)), Operators.CompareObjectNotEqual(this.dgvNotas.Rows[rowIndex].Cells["Tarjeta"].Value, 0, false)));
					if (flag53)
					{
						(textBox = this.txtDifTarjeta).Text = Conversions.ToString(Operators.SubtractObject(textBox.Text, this.dgvNotas.Rows[rowIndex].Cells["Tarjeta"].Value));
						(textBox = this.txtdifotros).Text = Conversions.ToString(Operators.SubtractObject(textBox.Text, this.dgvNotas.Rows[rowIndex].Cells["Otros"].Value));
						text = "Select m from H";
						sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
						bool flag54 = sqlDataReader.Read();
						if (flag54)
						{
							string text8 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
							text = "select idformadepago , tipo from formasdepago where idformadepago = '" + text8.ToString() + "'";
							sqlDataReader = (SqlDataReader)sqlQuery.execReader(text);
							bool hasRows9 = sqlDataReader.HasRows;
							if (hasRows9)
							{
								while (sqlDataReader.Read())
								{
									string text3 = Conversions.ToString(sqlDataReader[0]);
									string text4 = Conversions.ToString(sqlDataReader[1]);
									bool flag55 = Conversions.ToDouble(text4) == 4.0;
									if (flag55)
									{
										(textBox = this.txtdifotros).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + Conversions.ToDouble(this.PrecioNuevo.ToString()));
									}
									bool flag56 = Conversions.ToDouble(text4) == 3.0;
									if (flag56)
									{
										(textBox = this.txtdifvales).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + Conversions.ToDouble(this.PrecioNuevo.ToString()));
									}
									bool flag57 = Conversions.ToDouble(text4) == 1.0;
									if (flag57)
									{
										(textBox = this.txtEfectivoFiscal).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + Conversions.ToDouble(this.PrecioNuevo.ToString()));
										(textBox = this.txtEfectivoCaja).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + Conversions.ToDouble(this.PrecioNuevo.ToString()));
									}
									bool flag58 = Conversions.ToDouble(text4) == 2.0;
									if (flag58)
									{
										(textBox = this.txtDifTarjeta).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + Conversions.ToDouble(this.PrecioNuevo.ToString()));
									}
								}
							}
							else
							{
								(textBox = this.txtDifTarjeta).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + 0.0);
								(textBox = this.txtdifotros).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + 0.0);
							}
						}
						sqlDataReader.Close();
					}
					bool flag59 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["Eliminar"].Value, true, false), Operators.CompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["Cancel."].Value, "No", false)), Operators.CompareObjectNotEqual(this.dgvNotas.Rows[rowIndex].Cells["Otros"].Value, 0, false)), Operators.CompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectNotEqual(this.dgvNotas.Rows[rowIndex].Cells["Vales"].Value, 0, false)), Operators.CompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["Tarjeta"].Value, 0, false)));
					if (flag59)
					{
						(textBox = this.txtdifvales).Text = Conversions.ToString(Operators.SubtractObject(textBox.Text, this.dgvNotas.Rows[rowIndex].Cells["Vales"].Value));
						(textBox = this.txtdifotros).Text = Conversions.ToString(Operators.SubtractObject(textBox.Text, this.dgvNotas.Rows[rowIndex].Cells["Otros"].Value));
						text = "Select m from H";
						sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
						bool flag60 = sqlDataReader.Read();
						if (flag60)
						{
							string text8 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
							text = "select idformadepago , tipo from formasdepago where idformadepago = '" + text8.ToString() + "'";
							sqlDataReader = (SqlDataReader)sqlQuery.execReader(text);
							bool hasRows10 = sqlDataReader.HasRows;
							if (hasRows10)
							{
								while (sqlDataReader.Read())
								{
									string text3 = Conversions.ToString(sqlDataReader[0]);
									string text4 = Conversions.ToString(sqlDataReader[1]);
									bool flag61 = Conversions.ToDouble(text4) == 4.0;
									if (flag61)
									{
										(textBox = this.txtdifotros).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + Conversions.ToDouble(this.PrecioNuevo.ToString()));
									}
									bool flag62 = Conversions.ToDouble(text4) == 3.0;
									if (flag62)
									{
										(textBox = this.txtdifvales).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + Conversions.ToDouble(this.PrecioNuevo.ToString()));
									}
									bool flag63 = Conversions.ToDouble(text4) == 1.0;
									if (flag63)
									{
										(textBox = this.txtEfectivoFiscal).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + Conversions.ToDouble(this.PrecioNuevo.ToString()));
										(textBox = this.txtEfectivoCaja).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + Conversions.ToDouble(this.PrecioNuevo.ToString()));
									}
									bool flag64 = Conversions.ToDouble(text4) == 2.0;
									if (flag64)
									{
										(textBox = this.txtDifTarjeta).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + Conversions.ToDouble(this.PrecioNuevo.ToString()));
									}
								}
							}
							else
							{
								(textBox = this.txtdifvales).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + 0.0);
								(textBox = this.txtdifotros).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + 0.0);
							}
						}
						sqlDataReader.Close();
					}
					bool flag65 = Conversions.ToBoolean(Operators.AndObject(!this.chkEliminaProp.Checked, Operators.CompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["Cancel."].Value, "No", false)));
					if (flag65)
					{
						Label label;
						(label = this.lblpropinascortenuevo).Text = Conversions.ToString(Operators.SubtractObject(label.Text, this.dgvNotas.Rows[rowIndex].Cells["Propina"].Value));
						(textBox = this.txttotalnuevopropinas).Text = Conversions.ToString(Operators.SubtractObject(textBox.Text, this.dgvNotas.Rows[rowIndex].Cells["Propina"].Value));
						(textBox = this.txtEfectivoCaja).Text = Conversions.ToString(Operators.AddObject(textBox.Text, this.dgvNotas.Rows[rowIndex].Cells["Propina"].Value));
					}
					else
					{
						this.lblpropinascortenuevo.Text = "$ 0.00";
					}
					bool flag66 = Conversions.ToBoolean(Operators.AndObject(Operators.CompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["Facturado"].Value, "Si", false), Operators.CompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["Cancel."].Value, "No", false)));
					if (flag66)
					{
						(textBox = this.txtVentaFacturada).Text = Conversions.ToString(Operators.SubtractObject(textBox.Text, Operators.SubtractObject(this.dgvNotas.Rows[rowIndex].Cells["Total Original"].Value, this.PrecioNuevo.ToString())));
					}
				}
				else
				{
					this.dgvNotas.Rows[rowIndex].Cells["Eliminar"].Value = false;
					this.dgvNotas.Rows[rowIndex].DefaultCellStyle.BackColor = Color.White;
					this.dgvNotas.Rows[rowIndex].DefaultCellStyle.Font = new Font("Microsoft Sans Serif", 7.875f, FontStyle.Regular);
					this.dgvNotas.Rows[e.RowIndex].Cells[11].Value = "0";
					TextBox textBox;
					(textBox = this.txtCuentasModificar).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) - 1.0);
					string text = "SELECT c from H";
					SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
					bool flag67 = sqlDataReader.Read();
					if (flag67)
					{
						this.PrecioNuevo = Conversions.ToDouble(Tools.Desencriptar(sqlDataReader[0].ToString().Trim()));
					}
					double num = Conversions.ToDouble(this.dgvNotas.Rows[rowIndex].Cells["Descto %"].Value);
					this.PrecioNuevo -= this.PrecioNuevo / 100.0 * num;
					(textBox = this.txtImpNuevo).Text = Conversions.ToString(Operators.AddObject(textBox.Text, Operators.SubtractObject(this.dgvNotas.Rows[rowIndex].Cells["Total Original"].Value, this.PrecioNuevo.ToString())));
					(textBox = this.txtDifImporte).Text = Conversions.ToString(Operators.SubtractObject(textBox.Text, Operators.SubtractObject(this.dgvNotas.Rows[rowIndex].Cells["Total Original"].Value, this.PrecioNuevo.ToString())));
					bool flag68 = Conversions.ToBoolean(Operators.AndObject(Operators.CompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["Cancel."].Value, "Si", false), Operators.CompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["Eliminar"].Value, false, false)));
					if (flag68)
					{
						(textBox = this.txtImpNuevo).Text = Conversions.ToString(Operators.SubtractObject(textBox.Text, Operators.SubtractObject(this.dgvNotas.Rows[rowIndex].Cells["Total Original"].Value, this.PrecioNuevo.ToString())));
						(textBox = this.txtDifImporte).Text = Conversions.ToString(Operators.AddObject(textBox.Text, Operators.SubtractObject(this.dgvNotas.Rows[rowIndex].Cells["Total Original"].Value, this.PrecioNuevo.ToString())));
					}
					bool flag69 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["Eliminar"].Value, false, false), Operators.CompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["Cancel."].Value, "No", false)), Operators.CompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["Otros"].Value, 0, false)), Operators.CompareObjectNotEqual(this.dgvNotas.Rows[rowIndex].Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["Vales"].Value, 0, false)), Operators.CompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["Tarjeta"].Value, 0, false)));
					if (flag69)
					{
						(textBox = this.txtEfectivoFiscal).Text = Conversions.ToString(Operators.AddObject(textBox.Text, this.dgvNotas.Rows[rowIndex].Cells["Efectivo"].Value));
						(textBox = this.txtEfectivoCaja).Text = Conversions.ToString(Operators.AddObject(textBox.Text, this.dgvNotas.Rows[rowIndex].Cells["Efectivo"].Value));
						text = "Select i from H";
						sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
						bool flag70 = sqlDataReader.Read();
						if (flag70)
						{
							string text2 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
							text = "select idformadepago , tipo from formasdepago where idformadepago = '" + text2.ToString() + "'";
							sqlDataReader = (SqlDataReader)sqlQuery.execReader(text);
							bool hasRows11 = sqlDataReader.HasRows;
							if (hasRows11)
							{
								while (sqlDataReader.Read())
								{
									string text3 = Conversions.ToString(sqlDataReader[0]);
									string text4 = Conversions.ToString(sqlDataReader[1]);
									bool flag71 = Conversions.ToDouble(text4) == 4.0;
									if (flag71)
									{
										(textBox = this.txtdifotros).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + -Conversions.ToDouble(this.PrecioNuevo.ToString()));
									}
									bool flag72 = Conversions.ToDouble(text4) == 3.0;
									if (flag72)
									{
										(textBox = this.txtdifvales).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + -Conversions.ToDouble(this.PrecioNuevo.ToString()));
									}
									bool flag73 = Conversions.ToDouble(text4) == 1.0;
									if (flag73)
									{
										(textBox = this.txtEfectivoFiscal).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + -Conversions.ToDouble(this.PrecioNuevo.ToString()));
										(textBox = this.txtEfectivoCaja).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + -Conversions.ToDouble(this.PrecioNuevo.ToString()));
									}
									bool flag74 = Conversions.ToDouble(text4) == 2.0;
									if (flag74)
									{
										(textBox = this.txtDifTarjeta).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + -Conversions.ToDouble(this.PrecioNuevo.ToString()));
									}
								}
							}
							else
							{
								(textBox = this.txtEfectivoFiscal).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + 0.0);
								(textBox = this.txtEfectivoCaja).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + 0.0);
							}
						}
						sqlDataReader.Close();
					}
					bool flag75 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["Eliminar"].Value, false, false), Operators.CompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["Cancel."].Value, "No", false)), Operators.CompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["Otros"].Value, 0, false)), Operators.CompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["Vales"].Value, 0, false)), Operators.CompareObjectNotEqual(this.dgvNotas.Rows[rowIndex].Cells["Tarjeta"].Value, 0, false)));
					if (flag75)
					{
						(textBox = this.txtDifTarjeta).Text = Conversions.ToString(Operators.AddObject(textBox.Text, this.dgvNotas.Rows[rowIndex].Cells["Tarjeta"].Value));
						text = "Select j from H";
						sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
						bool flag76 = sqlDataReader.Read();
						if (flag76)
						{
							string text5 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
							text = "select idformadepago , tipo from formasdepago where idformadepago = '" + text5.ToString() + "'";
							sqlDataReader = (SqlDataReader)sqlQuery.execReader(text);
							bool hasRows12 = sqlDataReader.HasRows;
							if (hasRows12)
							{
								while (sqlDataReader.Read())
								{
									string text3 = Conversions.ToString(sqlDataReader[0]);
									string text4 = Conversions.ToString(sqlDataReader[1]);
									bool flag77 = Conversions.ToDouble(text4) == 4.0;
									if (flag77)
									{
										(textBox = this.txtdifotros).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + -Conversions.ToDouble(this.PrecioNuevo.ToString()));
									}
									bool flag78 = Conversions.ToDouble(text4) == 3.0;
									if (flag78)
									{
										(textBox = this.txtdifvales).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + -Conversions.ToDouble(this.PrecioNuevo.ToString()));
									}
									bool flag79 = Conversions.ToDouble(text4) == 1.0;
									if (flag79)
									{
										(textBox = this.txtEfectivoFiscal).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + -Conversions.ToDouble(this.PrecioNuevo.ToString()));
										(textBox = this.txtEfectivoCaja).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + -Conversions.ToDouble(this.PrecioNuevo.ToString()));
									}
									bool flag80 = Conversions.ToDouble(text4) == 2.0;
									if (flag80)
									{
										(textBox = this.txtDifTarjeta).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + -Conversions.ToDouble(this.PrecioNuevo.ToString()));
									}
								}
							}
							else
							{
								(textBox = this.txtDifTarjeta).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + 0.0);
							}
						}
						sqlDataReader.Close();
					}
					bool flag81 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["Eliminar"].Value, false, false), Operators.CompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["Cancel."].Value, "No", false)), Operators.CompareObjectNotEqual(this.dgvNotas.Rows[rowIndex].Cells["Otros"].Value, 0, false)), Operators.CompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["Vales"].Value, 0, false)), Operators.CompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["Tarjeta"].Value, 0, false)));
					if (flag81)
					{
						(textBox = this.txtdifotros).Text = Conversions.ToString(Operators.AddObject(textBox.Text, this.dgvNotas.Rows[rowIndex].Cells["Otros"].Value));
						text = "Select l from H";
						sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
						bool flag82 = sqlDataReader.Read();
						if (flag82)
						{
							string text5 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
							text = "select idformadepago , tipo from formasdepago where idformadepago = '" + text5.ToString() + "'";
							sqlDataReader = (SqlDataReader)sqlQuery.execReader(text);
							bool hasRows13 = sqlDataReader.HasRows;
							if (hasRows13)
							{
								while (sqlDataReader.Read())
								{
									string text3 = Conversions.ToString(sqlDataReader[0]);
									string text4 = Conversions.ToString(sqlDataReader[1]);
									bool flag83 = Conversions.ToDouble(text4) == 4.0;
									if (flag83)
									{
										(textBox = this.txtdifotros).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + -Conversions.ToDouble(this.PrecioNuevo.ToString()));
									}
									bool flag84 = Conversions.ToDouble(text4) == 3.0;
									if (flag84)
									{
										(textBox = this.txtdifvales).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + -Conversions.ToDouble(this.PrecioNuevo.ToString()));
									}
									bool flag85 = Conversions.ToDouble(text4) == 1.0;
									if (flag85)
									{
										(textBox = this.txtEfectivoFiscal).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + -Conversions.ToDouble(this.PrecioNuevo.ToString()));
										(textBox = this.txtEfectivoCaja).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + -Conversions.ToDouble(this.PrecioNuevo.ToString()));
									}
									bool flag86 = Conversions.ToDouble(text4) == 2.0;
									if (flag86)
									{
										(textBox = this.txtDifTarjeta).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + -Conversions.ToDouble(this.PrecioNuevo.ToString()));
									}
								}
							}
							else
							{
								(textBox = this.txtdifotros).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + 0.0);
							}
						}
						sqlDataReader.Close();
					}
					bool flag87 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["Eliminar"].Value, false, false), Operators.CompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["Cancel."].Value, "No", false)), Operators.CompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["Otros"].Value, 0, false)), Operators.CompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectNotEqual(this.dgvNotas.Rows[rowIndex].Cells["Vales"].Value, 0, false)), Operators.CompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["Tarjeta"].Value, 0, false)));
					if (flag87)
					{
						(textBox = this.txtdifvales).Text = Conversions.ToString(Operators.AddObject(textBox.Text, this.dgvNotas.Rows[rowIndex].Cells["Vales"].Value));
						text = "Select k from H";
						sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
						bool flag88 = sqlDataReader.Read();
						if (flag88)
						{
							string text6 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
							text = "select idformadepago , tipo from formasdepago where idformadepago = '" + text6.ToString() + "'";
							sqlDataReader = (SqlDataReader)sqlQuery.execReader(text);
							bool hasRows14 = sqlDataReader.HasRows;
							if (hasRows14)
							{
								while (sqlDataReader.Read())
								{
									string text3 = Conversions.ToString(sqlDataReader[0]);
									string text4 = Conversions.ToString(sqlDataReader[1]);
									bool flag89 = Conversions.ToDouble(text4) == 4.0;
									if (flag89)
									{
										(textBox = this.txtdifotros).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + -Conversions.ToDouble(this.PrecioNuevo.ToString()));
									}
									bool flag90 = Conversions.ToDouble(text4) == 3.0;
									if (flag90)
									{
										(textBox = this.txtdifvales).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + -Conversions.ToDouble(this.PrecioNuevo.ToString()));
									}
									bool flag91 = Conversions.ToDouble(text4) == 1.0;
									if (flag91)
									{
										(textBox = this.txtEfectivoFiscal).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + -Conversions.ToDouble(this.PrecioNuevo.ToString()));
										(textBox = this.txtEfectivoCaja).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + -Conversions.ToDouble(this.PrecioNuevo.ToString()));
									}
									bool flag92 = Conversions.ToDouble(text4) == 2.0;
									if (flag92)
									{
										(textBox = this.txtDifTarjeta).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + -Conversions.ToDouble(this.PrecioNuevo.ToString()));
									}
								}
							}
							else
							{
								(textBox = this.txtdifvales).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + 0.0);
							}
						}
						sqlDataReader.Close();
					}
					bool flag93 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["Eliminar"].Value, false, false), Operators.CompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["Cancel."].Value, "No", false)), Operators.CompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["Otros"].Value, 0, false)), Operators.CompareObjectNotEqual(this.dgvNotas.Rows[rowIndex].Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["Vales"].Value, 0, false)), Operators.CompareObjectNotEqual(this.dgvNotas.Rows[rowIndex].Cells["Tarjeta"].Value, 0, false)));
					if (flag93)
					{
						(textBox = this.txtDifTarjeta).Text = Conversions.ToString(Operators.AddObject(textBox.Text, this.dgvNotas.Rows[rowIndex].Cells["Tarjeta"].Value));
						(textBox = this.txtEfectivoCaja).Text = Conversions.ToString(Operators.AddObject(textBox.Text, this.dgvNotas.Rows[rowIndex].Cells["Efectivo"].Value));
						(textBox = this.txtEfectivoFiscal).Text = Conversions.ToString(Operators.AddObject(textBox.Text, this.dgvNotas.Rows[rowIndex].Cells["Efectivo"].Value));
						text = "Select m from H";
						sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
						bool flag94 = sqlDataReader.Read();
						if (flag94)
						{
							string text8 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
							text = "select idformadepago , tipo from formasdepago where idformadepago = '" + text8.ToString() + "'";
							sqlDataReader = (SqlDataReader)sqlQuery.execReader(text);
							bool hasRows15 = sqlDataReader.HasRows;
							if (hasRows15)
							{
								while (sqlDataReader.Read())
								{
									string text3 = Conversions.ToString(sqlDataReader[0]);
									string text4 = Conversions.ToString(sqlDataReader[1]);
									bool flag95 = Conversions.ToDouble(text4) == 4.0;
									if (flag95)
									{
										(textBox = this.txtdifotros).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + -Conversions.ToDouble(this.PrecioNuevo.ToString()));
									}
									bool flag96 = Conversions.ToDouble(text4) == 3.0;
									if (flag96)
									{
										(textBox = this.txtdifvales).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + -Conversions.ToDouble(this.PrecioNuevo.ToString()));
									}
									bool flag97 = Conversions.ToDouble(text4) == 1.0;
									if (flag97)
									{
										(textBox = this.txtEfectivoFiscal).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + -Conversions.ToDouble(this.PrecioNuevo.ToString()));
										(textBox = this.txtEfectivoCaja).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + -Conversions.ToDouble(this.PrecioNuevo.ToString()));
									}
									bool flag98 = Conversions.ToDouble(text4) == 2.0;
									if (flag98)
									{
										(textBox = this.txtDifTarjeta).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + -Conversions.ToDouble(this.PrecioNuevo.ToString()));
									}
								}
							}
							else
							{
								(textBox = this.txtEfectivoFiscal).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + 0.0);
								(textBox = this.txtDifTarjeta).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + 0.0);
								(textBox = this.txtEfectivoCaja).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + 0.0);
							}
						}
						sqlDataReader.Close();
					}
					bool flag99 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["Eliminar"].Value, false, false), Operators.CompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["Cancel."].Value, "No", false)), Operators.CompareObjectNotEqual(this.dgvNotas.Rows[rowIndex].Cells["Otros"].Value, 0, false)), Operators.CompareObjectNotEqual(this.dgvNotas.Rows[rowIndex].Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["Vales"].Value, 0, false)), Operators.CompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["Tarjeta"].Value, 0, false)));
					if (flag99)
					{
						(textBox = this.txtdifotros).Text = Conversions.ToString(Operators.AddObject(textBox.Text, this.dgvNotas.Rows[rowIndex].Cells["Otros"].Value));
						(textBox = this.txtEfectivoCaja).Text = Conversions.ToString(Operators.AddObject(textBox.Text, this.dgvNotas.Rows[rowIndex].Cells["Efectivo"].Value));
						(textBox = this.txtEfectivoFiscal).Text = Conversions.ToString(Operators.AddObject(textBox.Text, this.dgvNotas.Rows[rowIndex].Cells["Efectivo"].Value));
						text = "Select m from H";
						sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
						bool flag100 = sqlDataReader.Read();
						if (flag100)
						{
							string text8 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
							text = "select idformadepago , tipo from formasdepago where idformadepago = '" + text8.ToString() + "'";
							sqlDataReader = (SqlDataReader)sqlQuery.execReader(text);
							bool hasRows16 = sqlDataReader.HasRows;
							if (hasRows16)
							{
								while (sqlDataReader.Read())
								{
									string text3 = Conversions.ToString(sqlDataReader[0]);
									string text4 = Conversions.ToString(sqlDataReader[1]);
									bool flag101 = Conversions.ToDouble(text4) == 4.0;
									if (flag101)
									{
										(textBox = this.txtdifotros).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + -Conversions.ToDouble(this.PrecioNuevo.ToString()));
									}
									bool flag102 = Conversions.ToDouble(text4) == 3.0;
									if (flag102)
									{
										(textBox = this.txtdifvales).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + -Conversions.ToDouble(this.PrecioNuevo.ToString()));
									}
									bool flag103 = Conversions.ToDouble(text4) == 1.0;
									if (flag103)
									{
										(textBox = this.txtEfectivoFiscal).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + -Conversions.ToDouble(this.PrecioNuevo.ToString()));
										(textBox = this.txtEfectivoCaja).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + -Conversions.ToDouble(this.PrecioNuevo.ToString()));
									}
									bool flag104 = Conversions.ToDouble(text4) == 2.0;
									if (flag104)
									{
										(textBox = this.txtDifTarjeta).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + -Conversions.ToDouble(this.PrecioNuevo.ToString()));
									}
								}
							}
							else
							{
								(textBox = this.txtEfectivoFiscal).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + 0.0);
								(textBox = this.txtdifotros).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + 0.0);
								(textBox = this.txtEfectivoCaja).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + 0.0);
							}
						}
						sqlDataReader.Close();
					}
					bool flag105 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["Eliminar"].Value, false, false), Operators.CompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["Cancel."].Value, "No", false)), Operators.CompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["Otros"].Value, 0, false)), Operators.CompareObjectNotEqual(this.dgvNotas.Rows[rowIndex].Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectNotEqual(this.dgvNotas.Rows[rowIndex].Cells["Vales"].Value, 0, false)), Operators.CompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["Tarjeta"].Value, 0, false)));
					if (flag105)
					{
						(textBox = this.txtdifvales).Text = Conversions.ToString(Operators.AddObject(textBox.Text, this.dgvNotas.Rows[rowIndex].Cells["Otros"].Value));
						(textBox = this.txtEfectivoCaja).Text = Conversions.ToString(Operators.AddObject(textBox.Text, this.dgvNotas.Rows[rowIndex].Cells["Efectivo"].Value));
						(textBox = this.txtEfectivoFiscal).Text = Conversions.ToString(Operators.AddObject(textBox.Text, this.dgvNotas.Rows[rowIndex].Cells["Efectivo"].Value));
						text = "Select m from H";
						sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
						bool flag106 = sqlDataReader.Read();
						if (flag106)
						{
							string text8 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
							text = "select idformadepago , tipo from formasdepago where idformadepago = '" + text8.ToString() + "'";
							sqlDataReader = (SqlDataReader)sqlQuery.execReader(text);
							bool hasRows17 = sqlDataReader.HasRows;
							if (hasRows17)
							{
								while (sqlDataReader.Read())
								{
									string text3 = Conversions.ToString(sqlDataReader[0]);
									string text4 = Conversions.ToString(sqlDataReader[1]);
									bool flag107 = Conversions.ToDouble(text4) == 4.0;
									if (flag107)
									{
										(textBox = this.txtdifotros).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + -Conversions.ToDouble(this.PrecioNuevo.ToString()));
									}
									bool flag108 = Conversions.ToDouble(text4) == 3.0;
									if (flag108)
									{
										(textBox = this.txtdifvales).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + -Conversions.ToDouble(this.PrecioNuevo.ToString()));
									}
									bool flag109 = Conversions.ToDouble(text4) == 1.0;
									if (flag109)
									{
										(textBox = this.txtEfectivoFiscal).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + -Conversions.ToDouble(this.PrecioNuevo.ToString()));
										(textBox = this.txtEfectivoCaja).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + -Conversions.ToDouble(this.PrecioNuevo.ToString()));
									}
									bool flag110 = Conversions.ToDouble(text4) == 2.0;
									if (flag110)
									{
										(textBox = this.txtDifTarjeta).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + -Conversions.ToDouble(this.PrecioNuevo.ToString()));
									}
								}
							}
							else
							{
								(textBox = this.txtEfectivoFiscal).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + 0.0);
								(textBox = this.txtdifvales).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + 0.0);
								(textBox = this.txtEfectivoCaja).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + 0.0);
							}
						}
						sqlDataReader.Close();
					}
					bool flag111 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["Eliminar"].Value, false, false), Operators.CompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["Cancel."].Value, "No", false)), Operators.CompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["Otros"].Value, 0, false)), Operators.CompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectNotEqual(this.dgvNotas.Rows[rowIndex].Cells["Vales"].Value, 0, false)), Operators.CompareObjectNotEqual(this.dgvNotas.Rows[rowIndex].Cells["Tarjeta"].Value, 0, false)));
					if (flag111)
					{
						(textBox = this.txtdifvales).Text = Conversions.ToString(Operators.AddObject(textBox.Text, this.dgvNotas.Rows[rowIndex].Cells["vales"].Value));
						(textBox = this.txtDifTarjeta).Text = Conversions.ToString(Operators.AddObject(textBox.Text, this.dgvNotas.Rows[rowIndex].Cells["Tarjeta"].Value));
						text = "Select m from H";
						sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
						bool flag112 = sqlDataReader.Read();
						if (flag112)
						{
							string text8 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
							text = "select idformadepago , tipo from formasdepago where idformadepago = '" + text8.ToString() + "'";
							sqlDataReader = (SqlDataReader)sqlQuery.execReader(text);
							bool hasRows18 = sqlDataReader.HasRows;
							if (hasRows18)
							{
								while (sqlDataReader.Read())
								{
									string text3 = Conversions.ToString(sqlDataReader[0]);
									string text4 = Conversions.ToString(sqlDataReader[1]);
									bool flag113 = Conversions.ToDouble(text4) == 4.0;
									if (flag113)
									{
										(textBox = this.txtdifotros).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + -Conversions.ToDouble(this.PrecioNuevo.ToString()));
									}
									bool flag114 = Conversions.ToDouble(text4) == 3.0;
									if (flag114)
									{
										(textBox = this.txtdifvales).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + -Conversions.ToDouble(this.PrecioNuevo.ToString()));
									}
									bool flag115 = Conversions.ToDouble(text4) == 1.0;
									if (flag115)
									{
										(textBox = this.txtEfectivoFiscal).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + -Conversions.ToDouble(this.PrecioNuevo.ToString()));
										(textBox = this.txtEfectivoCaja).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + -Conversions.ToDouble(this.PrecioNuevo.ToString()));
									}
									bool flag116 = Conversions.ToDouble(text4) == 2.0;
									if (flag116)
									{
										(textBox = this.txtDifTarjeta).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + -Conversions.ToDouble(this.PrecioNuevo.ToString()));
									}
								}
							}
							else
							{
								(textBox = this.txtdifvales).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + 0.0);
								(textBox = this.txtDifTarjeta).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + 0.0);
							}
						}
						sqlDataReader.Close();
					}
					bool flag117 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["Eliminar"].Value, false, false), Operators.CompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["Cancel."].Value, "No", false)), Operators.CompareObjectNotEqual(this.dgvNotas.Rows[rowIndex].Cells["Otros"].Value, 0, false)), Operators.CompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["Vales"].Value, 0, false)), Operators.CompareObjectNotEqual(this.dgvNotas.Rows[rowIndex].Cells["Tarjeta"].Value, 0, false)));
					if (flag117)
					{
						(textBox = this.txtdifotros).Text = Conversions.ToString(Operators.AddObject(textBox.Text, this.dgvNotas.Rows[rowIndex].Cells["Otros"].Value));
						(textBox = this.txtDifTarjeta).Text = Conversions.ToString(Operators.AddObject(textBox.Text, this.dgvNotas.Rows[rowIndex].Cells["Tarjeta"].Value));
						text = "Select m from H";
						sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
						bool flag118 = sqlDataReader.Read();
						if (flag118)
						{
							string text8 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
							text = "select idformadepago , tipo from formasdepago where idformadepago = '" + text8.ToString() + "'";
							sqlDataReader = (SqlDataReader)sqlQuery.execReader(text);
							bool hasRows19 = sqlDataReader.HasRows;
							if (hasRows19)
							{
								while (sqlDataReader.Read())
								{
									string text3 = Conversions.ToString(sqlDataReader[0]);
									string text4 = Conversions.ToString(sqlDataReader[1]);
									bool flag119 = Conversions.ToDouble(text4) == 4.0;
									if (flag119)
									{
										(textBox = this.txtdifotros).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + -Conversions.ToDouble(this.PrecioNuevo.ToString()));
									}
									bool flag120 = Conversions.ToDouble(text4) == 3.0;
									if (flag120)
									{
										(textBox = this.txtdifvales).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + -Conversions.ToDouble(this.PrecioNuevo.ToString()));
									}
									bool flag121 = Conversions.ToDouble(text4) == 1.0;
									if (flag121)
									{
										(textBox = this.txtEfectivoFiscal).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + -Conversions.ToDouble(this.PrecioNuevo.ToString()));
										(textBox = this.txtEfectivoCaja).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + -Conversions.ToDouble(this.PrecioNuevo.ToString()));
									}
									bool flag122 = Conversions.ToDouble(text4) == 2.0;
									if (flag122)
									{
										(textBox = this.txtDifTarjeta).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + -Conversions.ToDouble(this.PrecioNuevo.ToString()));
									}
								}
							}
							else
							{
								(textBox = this.txtdifotros).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + 0.0);
								(textBox = this.txtDifTarjeta).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + 0.0);
							}
						}
						sqlDataReader.Close();
					}
					bool flag123 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["Eliminar"].Value, false, false), Operators.CompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["Cancel."].Value, "No", false)), Operators.CompareObjectNotEqual(this.dgvNotas.Rows[rowIndex].Cells["Otros"].Value, 0, false)), Operators.CompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["Vales"].Value, 0, false)), Operators.CompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["Tarjeta"].Value, 0, false)));
					if (flag123)
					{
						(textBox = this.txtdifvales).Text = Conversions.ToString(Operators.AddObject(textBox.Text, this.dgvNotas.Rows[rowIndex].Cells["vales"].Value));
						(textBox = this.txtdifotros).Text = Conversions.ToString(Operators.AddObject(textBox.Text, this.dgvNotas.Rows[rowIndex].Cells["Otros"].Value));
						text = "Select m from H";
						sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
						bool flag124 = sqlDataReader.Read();
						if (flag124)
						{
							string text8 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
							text = "select idformadepago , tipo from formasdepago where idformadepago = '" + text8.ToString() + "'";
							sqlDataReader = (SqlDataReader)sqlQuery.execReader(text);
							bool hasRows20 = sqlDataReader.HasRows;
							if (hasRows20)
							{
								while (sqlDataReader.Read())
								{
									string text3 = Conversions.ToString(sqlDataReader[0]);
									string text4 = Conversions.ToString(sqlDataReader[1]);
									bool flag125 = Conversions.ToDouble(text4) == 4.0;
									if (flag125)
									{
										(textBox = this.txtdifotros).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + -Conversions.ToDouble(this.PrecioNuevo.ToString()));
									}
									bool flag126 = Conversions.ToDouble(text4) == 3.0;
									if (flag126)
									{
										(textBox = this.txtdifvales).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + -Conversions.ToDouble(this.PrecioNuevo.ToString()));
									}
									bool flag127 = Conversions.ToDouble(text4) == 1.0;
									if (flag127)
									{
										(textBox = this.txtEfectivoFiscal).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + -Conversions.ToDouble(this.PrecioNuevo.ToString()));
										(textBox = this.txtEfectivoCaja).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + -Conversions.ToDouble(this.PrecioNuevo.ToString()));
									}
									bool flag128 = Conversions.ToDouble(text4) == 2.0;
									if (flag128)
									{
										(textBox = this.txtDifTarjeta).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + -Conversions.ToDouble(this.PrecioNuevo.ToString()));
									}
								}
							}
							else
							{
								(textBox = this.txtdifvales).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + 0.0);
								(textBox = this.txtdifotros).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + 0.0);
							}
						}
						sqlDataReader.Close();
					}
					bool flag129 = Conversions.ToBoolean(Operators.AndObject(!this.chkEliminaProp.Checked, Operators.CompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["Cancel."].Value, "No", false)));
					if (flag129)
					{
						Label label;
						(label = this.lblpropinascortenuevo).Text = Conversions.ToString(Operators.AddObject(label.Text, Operators.NegateObject(this.dgvNotas.Rows[rowIndex].Cells["Propina"].Value)));
						(textBox = this.txttotalnuevopropinas).Text = Conversions.ToString(Operators.AddObject(textBox.Text, this.dgvNotas.Rows[rowIndex].Cells["Propina"].Value));
						(textBox = this.txtEfectivoCaja).Text = Conversions.ToString(Operators.SubtractObject(textBox.Text, this.dgvNotas.Rows[rowIndex].Cells["Propina"].Value));
					}
					else
					{
						this.lblpropinascortenuevo.Text = "$ 0.00";
					}
					bool flag130 = Conversions.ToBoolean(Operators.AndObject(Operators.CompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["Facturado"].Value, "Si", false), Operators.CompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["Cancel."].Value, "No", false)));
					if (flag130)
					{
						(textBox = this.txtVentaFacturada).Text = Conversions.ToString(Operators.AddObject(textBox.Text, Operators.SubtractObject(this.dgvNotas.Rows[rowIndex].Cells["Total Original"].Value, this.PrecioNuevo.ToString())));
					}
				}
				double num2 = Conversions.ToDouble(this.txtdifvales.Text);
				this.txtdifvales.Text = "$ " + num2.ToString("N2");
				double num3 = Conversions.ToDouble(this.txtdifotros.Text);
				this.txtdifotros.Text = "$ " + num3.ToString("N2");
				double num4 = Conversions.ToDouble(this.txtDifTarjeta.Text);
				this.txtDifTarjeta.Text = "$ " + num4.ToString("N2");
				this.lblcortetarjetanuevo.Text = num4.ToString("N2");
				double num5 = Conversions.ToDouble(this.txttotalnuevopropinas.Text);
				this.txttotalnuevopropinas.Text = "$ " + num5.ToString("N2");
				double num6 = Conversions.ToDouble(this.txtVentaFacturada.Text);
				this.txtVentaFacturada.Text = "$ " + num6.ToString("N2");
				double num7 = Conversions.ToDouble(this.txtVentasOtros.Text);
				double num8 = Conversions.ToDouble(this.txtVentaTarjeta.Text);
				double num9 = Conversions.ToDouble(this.txtVales.Text);
				double num10 = Conversions.ToDouble(this.txtEfectivoFiscal.Text);
				double num11 = Conversions.ToDouble(this.txtImpNuevo.Text);
				this.txtEfectivoFiscal.Text = "$ " + num10.ToString("N2");
				this.lblcorteefectivonuevo.Text = "$ " + num10.ToString("N2");
				double num12 = Conversions.ToDouble(this.txtDifImporte.Text);
				this.txtVales.Text = "$ " + num9.ToString("N2");
				this.txtVentasOtros.Text = "$ " + num7.ToString("N2");
				this.txtVentaTarjeta.Text = "$ " + num8.ToString("N2");
				this.txtImpNuevo.Text = "$ " + num11.ToString("N2");
				this.txtDifImporte.Text = "$ " + num12.ToString("N2");
				this.txtDifPorcen.Text = "% " + (100.0 / Conversions.ToDouble(this.txtImpAnterior.Text) * Conversions.ToDouble(this.txtDifImporte.Text)).ToString("N2");
				double num13 = Conversions.ToDouble(this.txttotalnuevopropinas.Text);
				this.lblpropinascortenuevo.Text = "$ " + num13.ToString("N2");
				num5 = Conversions.ToDouble(this.txttotalnuevopropinas.Text);
				this.txttotalnuevopropinas.Text = "$ " + num5.ToString("N2");
				double num14 = Conversions.ToDouble(this.lblcorteefectivonuevo.Text);
				this.lblcorteefectivonuevo.Text = "$ " + num14.ToString("N2");
				double num15 = Conversions.ToDouble(this.lblcortetarjetanuevo.Text);
				this.lblcortetarjetanuevo.Text = "$ " + num15.ToString("N2");
				double num16 = Conversions.ToDouble(this.lblcortenuevotros.Text);
				this.lblcortenuevotros.Text = "$ " + num16.ToString("N2");
				double num17 = Conversions.ToDouble(this.lblcortenuevovales.Text);
				this.lblcortenuevovales.Text = "$ " + num17.ToString("N2");
				double num18 = Conversions.ToDouble(this.lblcortenuevodepositos.Text);
				double num19 = Conversions.ToDouble(this.lblcortenuevoretiros.Text);
				double num20 = num14 + num15 + num16 + num17 - num5 + num18 - num19;
				double num21 = num14 - num5 - num19 + num18;
				this.lblsaldofinarlcortenuevo.Text = "$ " + num20.ToString("N2");
				double num22 = Conversions.ToDouble(this.txtEfectivoCaja.Text);
				this.txtEfectivoCaja.Text = "$ " + num22.ToString("N2");
				this.lblEfectivonuevocorte.Text = "$ " + num22.ToString("N2");
				double num23 = Conversions.ToDouble(this.txtImpNuevo.Text);
				double num24 = Conversions.ToDouble(this.txtVentaFacturada.Text);
				double num25 = Conversion.Val(num23) - Conversion.Val(num24);
				this.txtventasinfacturar.Text = "$ " + num25.ToString("N2");
				this.txtFacturaPUB.Text = "$ " + num25.ToString("N2");
				this.lblventafacturanew.Text = this.txtVentaFacturada.Text;
				this.lblventasinfacturarnew.Text = this.txtventasinfacturar.Text;
				this.lblfacturapubnew.Text = this.txtFacturaPUB.Text;
			}
			bool flag131 = Conversions.ToDouble(this.txtCuentasModificar.Text) != 0.0;
			if (flag131)
			{
				this.btnAplicar.Enabled = true;
			}
			this.SacandoDiferencias();
			this.dgvNotas.ClearSelection();
		}

		// Token: 0x060006EE RID: 1774 RVA: 0x0000579F File Offset: 0x00003B9F
		private void dgvNotas_MouseUp(object sender, MouseEventArgs e)
		{
			this.dgvNotas.ClearSelection();
		}

		// Token: 0x060006EF RID: 1775 RVA: 0x000637B0 File Offset: 0x00061BB0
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

		// Token: 0x060006F0 RID: 1776 RVA: 0x000638B0 File Offset: 0x00061CB0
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

		// Token: 0x060006F1 RID: 1777 RVA: 0x00063A5C File Offset: 0x00061E5C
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
			string text = "SELECT u , v,w,y,z  from H";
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
						"<br>\r\n            Vales Nuevo : ",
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
			sqlDataReader.Close();
		}

		// Token: 0x060006F2 RID: 1778 RVA: 0x00063EF8 File Offset: 0x000622F8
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
					Interaction.MsgBox("No hay licencia activa en el panel para " + LicenciaOnline.MesNombre(fm.Month) + " " + fm.Year + "." + Environment.NewLine + "No se puede ejecutar la operacion.", MsgBoxStyle.Critical, "Licencia");
					return;
				}
			}
			string text = this.cmbxSerie.Text;
			SqlQuery sqlQuery = new SqlQuery();
			this.lblfechayhora.Text = DateTime.Now.ToString("dd-MM-yyyy hh:mm:ss tt");
			SqlQuery sqlQuery2 = new SqlQuery();
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			object obj = "Se modificarán " + this.FoliosSeleccionados() + " folio(s) del período " + this.dateFechaIni.Value.ToShortDateString() + " al " + this.dateFechaFin.Value.ToShortDateString() + ". Se reemplazará el producto indicado. Esta acción no se puede deshacer. ¿Deseas continuar?";
			object obj2 = 276;
			object obj3 = "ATENCIÓN!!!";
			object obj4 = Interaction.MsgBox(RuntimeHelpers.GetObjectValue(obj), (MsgBoxStyle)Conversions.ToInteger(obj2), RuntimeHelpers.GetObjectValue(obj3));
			bool flag = Operators.ConditionalCompareObjectEqual(obj4, MsgBoxResult.Yes, false);
			if (flag)
			{
				this.COdigoUnicoCOrteGenerar();
				string text2 = "Select ab from H";
				SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text2);
				bool hasRows = sqlDataReader.HasRows;
				if (hasRows)
				{
					while (sqlDataReader.Read())
					{
						string text3 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
						bool flag2 = Operators.CompareString(text3, "1", false) == 0;
						if (flag2)
						{
							this.EnvioMail();
						}
					}
					sqlDataReader.Close();
				}
				this.progBar.Value = 10;
				this.habilitaControles(false);
				string text4 = "";
				double num = 0.0;
				SqlQuery sqlQuery3 = new SqlQuery();
				SqlQuery sqlQuery4 = new SqlQuery();
				SqlQuery sqlQuery5 = new SqlQuery();
				List<string> list = new List<string>();
				string text5 = Conversions.ToDate(this.dateFechaIni.Text + " " + this.dateHoraIni.Text).ToString(Tools.strFormatoFechaLargo);
				string text6 = Conversions.ToDate(this.dateFechaFin.Text + " " + this.dateHoraFin.Text).ToString(Tools.strFormatoFechaLargo);
				bool flag3 = Operators.CompareString(this.lblTipoArchivo.Text, "ARCHIVO REAL", false) == 0;
				if (flag3)
				{
					this.lblAfectadboreal.Text = "1";
					string text7 = string.Concat(new string[] { "select distinct (idturno) from turnos where apertura between '", text5, "' and '", text6, "' and cierre is not null" });
					SqlDataReader sqlDataReader2 = (SqlDataReader)sqlQuery5.execReader(text7);
					bool hasRows2 = sqlDataReader2.HasRows;
					if (hasRows2)
					{
						while (sqlDataReader2.Read())
						{
							list.Add(Conversions.ToString(sqlDataReader2[0]));
						}
						sqlDataReader2.Close();
					}
					text7 = string.Concat(new string[] { "Select count(*) from turnos where apertura between '", text5, "' and '", text6, "' and cierre is not null" });
					sqlDataReader2 = (SqlDataReader)sqlQuery5.execReader(text7);
					bool hasRows3 = sqlDataReader2.HasRows;
					if (hasRows3)
					{
						sqlDataReader2.Read();
						this.progBar.Value = 15;
					}
					sqlDataReader2.Close();
					try
					{
					}
					catch (Exception ex)
					{
					}
					try
					{
						foreach (string text8 in list)
						{
							this.progBar.Value = 18;
							string text9 = "Select g from h";
							SqlDataReader sqlDataReader3 = (SqlDataReader)sqlQuery_Conn.execReader_conn(text9);
							bool hasRows4 = sqlDataReader3.HasRows;
							if (hasRows4)
							{
								while (sqlDataReader3.Read())
								{
									bool flag4 = Operators.CompareString(Tools.Desencriptar(sqlDataReader3[0].ToString().Trim()), "1", false) == 0;
									if (flag4)
									{
										text7 = "select apertura from turnos where idturno = '" + text8 + "'";
										sqlDataReader2 = (SqlDataReader)sqlQuery5.execReader(text7);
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
											sqlDataReader2 = (SqlDataReader)sqlQuery5.execReader(text7);
											bool hasRows7 = sqlDataReader2.HasRows;
											if (hasRows7)
											{
												while (sqlDataReader2.Read())
												{
													this.progBar.Value = 19;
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
													sqlQuery5.execQuery(text7);
												}
												text7 = "   Select a.idproducto ,b.descripcion, a.precio,a.cantidad,a.hora  from cheqdet A\r\n                                                         Inner JOIN productos B on b.idproducto = a.idproducto where a.foliodet in  (select folio from cheques where idturno = '" + text8 + "' AND cierre is not null  and cancelado=0)";
												sqlDataReader2 = (SqlDataReader)sqlQuery5.execReader(text7);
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
														sqlQuery5.execQuery(text7);
														this.progBar.Value = 20;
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
					try
					{
						foreach (object obj5 in ((IEnumerable)this.dgvNotas.Rows))
						{
							DataGridViewRow dataGridViewRow = (DataGridViewRow)obj5;
							bool flag5 = Conversions.ToBoolean(Operators.AndObject(Operators.CompareObjectEqual(dataGridViewRow.Cells["Eliminar"].Value, true, false), Operators.CompareObjectGreater(dataGridViewRow.Cells["Propina"].Value, 0, false)));
							if (flag5)
							{
								string text26 = Conversions.ToString(dataGridViewRow.Cells["Folio Cuenta"].Value);
								string text27 = Conversions.ToString(dataGridViewRow.Cells["Folio Propina"].Value);
								string text28 = Conversions.ToString(dataGridViewRow.Cells["Serie"].Value);
								bool flag6 = Operators.CompareString(text, "Todas", false) != 0;
								if (flag6)
								{
									text7 = string.Concat(new string[]
									{
										"Update movtoscaja Set importe = importe - (Select propina from cheques where numcheque ='",
										text26.ToString(),
										"' and seriefolio = '",
										text,
										"') where folio=  '",
										text27,
										"'"
									});
									sqlQuery4.execQuery(text7);
									text7 = string.Concat(new string[]
									{
										"update cheques set propina=0 , propinafoliomovtocaja =0 where numcheque='",
										text26.ToString(),
										"' and seriefolio = '",
										text,
										"'"
									});
									sqlQuery4.execQuery(text7);
								}
								bool flag7 = Operators.CompareString(text, "Todas", false) == 0;
								if (flag7)
								{
									text7 = string.Concat(new string[]
									{
										"Update movtoscaja Set importe = importe - (Select propina from cheques where numcheque ='",
										text26.ToString(),
										"' and seriefolio='",
										text28,
										"') where folio=  '",
										text27,
										"'"
									});
									sqlQuery4.execQuery(text7);
									text7 = "update cheques set propina=0 , propinafoliomovtocaja =0 where numcheque='" + text26.ToString() + "'";
									sqlQuery4.execQuery(text7);
								}
							}
							this.progBar.Value = 25;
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
					List<string> list2 = new List<string>();
					try
					{
						foreach (object obj6 in ((IEnumerable)this.dgvNotas.Rows))
						{
							DataGridViewRow dataGridViewRow2 = (DataGridViewRow)obj6;
							bool flag8 = Operators.ConditionalCompareObjectEqual(dataGridViewRow2.Cells["Eliminar"].Value, true, false);
							if (flag8)
							{
								text4 = Conversions.ToString(Operators.AddObject(text4, dataGridViewRow2.Cells["id_nota"].Value));
								text4 += ",";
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
					text4 = text4.Remove(checked(text4.Length - 1), 1);
					this.progBar.Value = 30;
					try
					{
						foreach (object obj7 in ((IEnumerable)this.dgvNotas.Rows))
						{
							object objectValue = RuntimeHelpers.GetObjectValue(obj7);
							bool flag9 = Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "Cells", new object[] { "Eliminar" }, null, null, null), null, "Value", new object[0], null, null, null), true, false);
							if (flag9)
							{
								string text29 = Conversions.ToString(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "Cells", new object[] { "id_nota" }, null, null, null), null, "Value", new object[0], null, null, null));
								DateTime dateTime3 = Conversions.ToDate(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "Cells", new object[] { "Fecha" }, null, null, null), null, "Value", new object[0], null, null, null));
								double num2 = Conversions.ToDouble(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "Cells", new object[] { "Descto %" }, null, null, null), null, "Value", new object[0], null, null, null));
								double num3 = Conversions.ToDouble(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "cells", new object[] { "Total con Prod. Eliminados" }, null, null, null), null, "Value", new object[0], null, null, null));
								text7 = " delete from chequespagos where folio = '" + text29 + "'";
								sqlQuery5.execQuery(text7);
								text7 = "delete from cheqdet where foliodet = '" + text29 + "'";
								sqlQuery5.execQuery(text7);
								bool flag10 = Operators.CompareString(text, "Todas", false) != 0;
								if (flag10)
								{
									text7 = string.Concat(new string[] { "update cheques Set nopersonas =1 , cambio=0 , totalarticulos=1 where folio = '", text29, "' and seriefolio = '", text, "'" });
									sqlQuery5.execQuery(text7);
								}
								bool flag11 = Operators.CompareString(text, "Todas", false) == 0;
								if (flag11)
								{
									text7 = "update cheques Set nopersonas =1 , cambio=0 , totalarticulos=1 where folio = '" + text29 + "'";
									sqlQuery5.execQuery(text7);
								}
								this.progBar.Value = 40;
								SqlQuery sqlQuery6 = new SqlQuery();
								bool flag12 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "Cells", new object[] { "Eliminar" }, null, null, null), null, "Value", new object[0], null, null, null), true, false), Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "cells", new object[] { "Otros" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectNotEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "cells", new object[] { "Efectivo" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "cells", new object[] { "Vales" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "cells", new object[] { "Tarjeta" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)));
								if (flag12)
								{
									text7 = "Select i from H";
									sqlDataReader2 = (SqlDataReader)sqlQuery_Conn.execReader_conn(text7);
									bool flag13 = sqlDataReader2.Read();
									if (flag13)
									{
										string text30 = Tools.Desencriptar(sqlDataReader2[0].ToString().Trim());
										string text31 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text30.ToString() + "'";
										SqlDataReader sqlDataReader5 = (SqlDataReader)sqlQuery5.execReader(text31);
										bool hasRows9 = sqlDataReader5.HasRows;
										if (hasRows9)
										{
											while (sqlDataReader5.Read())
											{
												string text32 = Conversions.ToString(sqlDataReader5[0]);
												string text33 = Conversions.ToString(sqlDataReader5[1]);
												try
												{
													text7 = string.Concat(new string[]
													{
														" insert into chequespagos (folio,idformadepago,importe,propina,tipodecambio,referencia,idturno_cierre,procesado,sistema_envio)\r\n                values ('",
														text29.ToString(),
														"','",
														text32.ToString(),
														"','",
														this.PrecioNuevo.ToString("N2"),
														"','0','1','','",
														this.idTurnoTicket.ToString(),
														"','1','1')"
													});
													sqlQuery5.execQuery(text7);
													bool flag14 = Operators.CompareString(text, "Todas", false) == 0;
													if (flag14)
													{
														text7 = "Update cheques set efectivo='0.00' , tarjeta='0.00' , vales = '0.00' , otros='0.00' where folio= '" + text29 + "'";
														sqlQuery5.execQuery(text7);
													}
													bool flag15 = Operators.CompareString(text, "Todas", false) != 0;
													if (flag15)
													{
														text7 = string.Concat(new string[] { "Update cheques set efectivo='0.00' , tarjeta='0.00' , vales = '0.00' , otros='0.00' where folio= '", text29, "' and seriefolio = '", text, "'" });
														sqlQuery5.execQuery(text7);
													}
													bool flag16 = Conversions.ToDouble(text33) == 4.0;
													if (flag16)
													{
														bool flag17 = Operators.CompareString(text, "Todas", false) == 0;
														if (flag17)
														{
															text7 = string.Concat(new string[]
															{
																"Update cheques set Otros = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text29,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
														bool flag18 = Operators.CompareString(text, "Todas", false) != 0;
														if (flag18)
														{
															text7 = string.Concat(new string[]
															{
																"Update cheques set Otros = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text29,
																"' and seriefolio = '",
																text,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
													}
													bool flag19 = Conversions.ToDouble(text33) == 3.0;
													if (flag19)
													{
														bool flag20 = Operators.CompareString(text, "Todas", false) == 0;
														if (flag20)
														{
															text7 = string.Concat(new string[]
															{
																"Update cheques set Vales = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text29,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
														bool flag21 = Operators.CompareString(text, "Todas", false) != 0;
														if (flag21)
														{
															text7 = string.Concat(new string[]
															{
																"Update cheques set Vales = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text29,
																"' and seriefolio = '",
																text,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
													}
													bool flag22 = Conversions.ToDouble(text33) == 1.0;
													if (flag22)
													{
														bool flag23 = Operators.CompareString(text, "Todas", false) == 0;
														if (flag23)
														{
															text7 = string.Concat(new string[]
															{
																"Update cheques set Efectivo = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text29,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
														bool flag24 = Operators.CompareString(text, "Todas", false) != 0;
														if (flag24)
														{
															text7 = string.Concat(new string[]
															{
																"Update cheques set Efectivo = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text29,
																"' and seriefolio = '",
																text,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
													}
													bool flag25 = Conversions.ToDouble(text33) == 2.0;
													if (flag25)
													{
														bool flag26 = Operators.CompareString(text, "Todas", false) == 0;
														if (flag26)
														{
															text7 = string.Concat(new string[]
															{
																"Update cheques set Tarjeta = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text29,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
														bool flag27 = Operators.CompareString(text, "Todas", false) != 0;
														if (flag27)
														{
															text7 = string.Concat(new string[]
															{
																"Update cheques set Tarjeta = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text29,
																"' and seriefolio = '",
																text,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
													}
												}
												catch (Exception ex2)
												{
												}
											}
										}
										sqlDataReader5.Close();
									}
									sqlDataReader2.Close();
								}
								bool flag28 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "Cells", new object[] { "Eliminar" }, null, null, null), null, "Value", new object[0], null, null, null), true, false), Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "cells", new object[] { "Otros" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "cells", new object[] { "Efectivo" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "cells", new object[] { "Vales" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectNotEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "cells", new object[] { "Tarjeta" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)));
								if (flag28)
								{
									text7 = "Select j from H";
									sqlDataReader2 = (SqlDataReader)sqlQuery_Conn.execReader_conn(text7);
									bool flag29 = sqlDataReader2.Read();
									if (flag29)
									{
										string text34 = Tools.Desencriptar(sqlDataReader2[0].ToString().Trim());
										string text31 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text34.ToString() + "'";
										SqlDataReader sqlDataReader5 = (SqlDataReader)sqlQuery5.execReader(text31);
										bool hasRows10 = sqlDataReader5.HasRows;
										if (hasRows10)
										{
											while (sqlDataReader5.Read())
											{
												string text32 = Conversions.ToString(sqlDataReader5[0]);
												string text33 = Conversions.ToString(sqlDataReader5[1]);
												try
												{
													text7 = string.Concat(new string[]
													{
														" insert into chequespagos (folio,idformadepago,importe,propina,tipodecambio,referencia,idturno_cierre,procesado,sistema_envio)\r\n                values ('",
														text29.ToString(),
														"','",
														text32.ToString(),
														"','",
														this.PrecioNuevo.ToString("N2"),
														"','0','1','','",
														this.idTurnoTicket.ToString(),
														"','1','1')"
													});
													sqlQuery5.execQuery(text7);
													bool flag30 = Operators.CompareString(text, "Todas", false) == 0;
													if (flag30)
													{
														text7 = "Update cheques set efectivo='0.00' , tarjeta='0.00' , vales = '0.00' , otros='0.00' where folio= '" + text29 + "'";
														sqlQuery5.execQuery(text7);
													}
													bool flag31 = Operators.CompareString(text, "Todas", false) != 0;
													if (flag31)
													{
														text7 = string.Concat(new string[] { "Update cheques set efectivo='0.00' , tarjeta='0.00' , vales = '0.00' , otros='0.00' where folio= '", text29, "' and seriefolio = '", text, "'" });
														sqlQuery5.execQuery(text7);
													}
													bool flag32 = Conversions.ToDouble(text33) == 4.0;
													if (flag32)
													{
														bool flag33 = Operators.CompareString(text, "Todas", false) == 0;
														if (flag33)
														{
															text7 = string.Concat(new string[]
															{
																"Update cheques set Otros = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text29,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
														bool flag34 = Operators.CompareString(text, "Todas", false) != 0;
														if (flag34)
														{
															text7 = string.Concat(new string[]
															{
																"Update cheques set Otros = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text29,
																"' and seriefolio = '",
																text,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
													}
													bool flag35 = Conversions.ToDouble(text33) == 3.0;
													if (flag35)
													{
														bool flag36 = Operators.CompareString(text, "Todas ", false) == 0;
														if (flag36)
														{
															text7 = string.Concat(new string[]
															{
																"Update cheques set Vales = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text29,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
														bool flag37 = Operators.CompareString(text, "Todas ", false) != 0;
														if (flag37)
														{
															text7 = string.Concat(new string[]
															{
																"Update cheques set Vales = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text29,
																"' and seriefolio = '",
																text,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
													}
													bool flag38 = Conversions.ToDouble(text33) == 1.0;
													if (flag38)
													{
														bool flag39 = Operators.CompareString(text, "Todas", false) == 0;
														if (flag39)
														{
															text7 = string.Concat(new string[]
															{
																"Update cheques set Efectivo = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text29,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
														bool flag40 = Operators.CompareString(text, "Todas", false) != 0;
														if (flag40)
														{
															text7 = string.Concat(new string[]
															{
																"Update cheques set Efectivo = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text29,
																"' and seriefolio = '",
																text,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
													}
													bool flag41 = Conversions.ToDouble(text33) == 2.0;
													if (flag41)
													{
														bool flag42 = Operators.CompareString(text, "Todas", false) == 0;
														if (flag42)
														{
															text7 = string.Concat(new string[]
															{
																"Update cheques set Tarjeta = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text29,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
														bool flag43 = Operators.CompareString(text, "Todas", false) != 0;
														if (flag43)
														{
															text7 = string.Concat(new string[]
															{
																"Update cheques set Tarjeta = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text29,
																"' and seriefolio = '",
																text,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
													}
												}
												catch (Exception ex3)
												{
												}
											}
										}
										sqlDataReader5.Close();
									}
									sqlDataReader2.Close();
								}
								bool flag44 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "Cells", new object[] { "Eliminar" }, null, null, null), null, "Value", new object[0], null, null, null), true, false), Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "cells", new object[] { "Otros" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "cells", new object[] { "Efectivo" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectNotEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "cells", new object[] { "Vales" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "cells", new object[] { "Tarjeta" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)));
								if (flag44)
								{
									text7 = "Select k from H";
									sqlDataReader2 = (SqlDataReader)sqlQuery_Conn.execReader_conn(text7);
									bool flag45 = sqlDataReader2.Read();
									if (flag45)
									{
										string text35 = Tools.Desencriptar(sqlDataReader2[0].ToString().Trim());
										string text31 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text35.ToString() + "'";
										SqlDataReader sqlDataReader5 = (SqlDataReader)sqlQuery5.execReader(text31);
										bool hasRows11 = sqlDataReader5.HasRows;
										if (hasRows11)
										{
											while (sqlDataReader5.Read())
											{
												string text32 = Conversions.ToString(sqlDataReader5[0]);
												string text33 = Conversions.ToString(sqlDataReader5[1]);
												try
												{
													text7 = string.Concat(new string[]
													{
														" insert into chequespagos (folio,idformadepago,importe,propina,tipodecambio,referencia,idturno_cierre,procesado,sistema_envio)\r\n                values ('",
														text29.ToString(),
														"','",
														text32.ToString(),
														"','",
														this.PrecioNuevo.ToString("N2"),
														"','0','1','','",
														this.idTurnoTicket.ToString(),
														"','1','1')"
													});
													sqlQuery5.execQuery(text7);
													bool flag46 = Operators.CompareString(text, "Todas", false) == 0;
													if (flag46)
													{
														text7 = "Update cheques set efectivo='0.00' , tarjeta='0.00' , vales = '0.00' , otros='0.00' where folio= '" + text29 + "'";
														sqlQuery5.execQuery(text7);
													}
													bool flag47 = Operators.CompareString(text, "Todas", false) != 0;
													if (flag47)
													{
														text7 = string.Concat(new string[] { "Update cheques set efectivo='0.00' , tarjeta='0.00' , vales = '0.00' , otros='0.00' where folio= '", text29, "' and seriefolio = '", text, "'" });
														sqlQuery5.execQuery(text7);
													}
													bool flag48 = Conversions.ToDouble(text33) == 4.0;
													if (flag48)
													{
														bool flag49 = Operators.CompareString(text, "Todas", false) == 0;
														if (flag49)
														{
															text7 = string.Concat(new string[]
															{
																"Update cheques set Otros = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text29,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
														bool flag50 = Operators.CompareString(text, "Todas", false) != 0;
														if (flag50)
														{
															text7 = string.Concat(new string[]
															{
																"Update cheques set Otros = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text29,
																"' and seriefolio = '",
																text,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
													}
													bool flag51 = Conversions.ToDouble(text33) == 3.0;
													if (flag51)
													{
														bool flag52 = Operators.CompareString(text, "Todas", false) == 0;
														if (flag52)
														{
															text7 = string.Concat(new string[]
															{
																"Update cheques set Vales = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text29,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
														bool flag53 = Operators.CompareString(text, "Todas", false) != 0;
														if (flag53)
														{
															text7 = string.Concat(new string[]
															{
																"Update cheques set Vales = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text29,
																"' and seriefolio = '",
																text,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
													}
													bool flag54 = Conversions.ToDouble(text33) == 1.0;
													if (flag54)
													{
														bool flag55 = Operators.CompareString(text, "Todas", false) == 0;
														if (flag55)
														{
															text7 = string.Concat(new string[]
															{
																"Update cheques set Efectivo = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text29,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
														bool flag56 = Operators.CompareString(text, "Todas", false) != 0;
														if (flag56)
														{
															text7 = string.Concat(new string[]
															{
																"Update cheques set Efectivo = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text29,
																"' and seriefolio = '",
																text,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
													}
													bool flag57 = Conversions.ToDouble(text33) == 2.0;
													if (flag57)
													{
														bool flag58 = Operators.CompareString(text, "Todas", false) == 0;
														if (flag58)
														{
															text7 = string.Concat(new string[]
															{
																"Update cheques set Tarjeta = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text29,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
														bool flag59 = Operators.CompareString(text, "Todas", false) != 0;
														if (flag59)
														{
															text7 = string.Concat(new string[]
															{
																"Update cheques set Tarjeta = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text29,
																"' and seriefolio = '",
																text,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
													}
												}
												catch (Exception ex4)
												{
												}
											}
										}
										sqlDataReader5.Close();
									}
									sqlDataReader2.Close();
								}
								bool flag60 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "Cells", new object[] { "Eliminar" }, null, null, null), null, "Value", new object[0], null, null, null), true, false), Operators.CompareObjectNotEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "cells", new object[] { "Otros" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "cells", new object[] { "Efectivo" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "cells", new object[] { "Vales" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "cells", new object[] { "Tarjeta" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)));
								if (flag60)
								{
									text7 = "Select l from H";
									sqlDataReader2 = (SqlDataReader)sqlQuery_Conn.execReader_conn(text7);
									bool flag61 = sqlDataReader2.Read();
									if (flag61)
									{
										string text36 = Tools.Desencriptar(sqlDataReader2[0].ToString().Trim());
										string text31 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text36.ToString() + "'";
										SqlDataReader sqlDataReader5 = (SqlDataReader)sqlQuery5.execReader(text31);
										bool hasRows12 = sqlDataReader5.HasRows;
										if (hasRows12)
										{
											while (sqlDataReader5.Read())
											{
												string text32 = Conversions.ToString(sqlDataReader5[0]);
												string text33 = Conversions.ToString(sqlDataReader5[1]);
												try
												{
													text7 = string.Concat(new string[]
													{
														" insert into chequespagos (folio,idformadepago,importe,propina,tipodecambio,referencia,idturno_cierre,procesado,sistema_envio)\r\n                values ('",
														text29.ToString(),
														"','",
														text32.ToString(),
														"','",
														this.PrecioNuevo.ToString("N2"),
														"','0','1','','",
														this.idTurnoTicket.ToString(),
														"','1','1')"
													});
													sqlQuery5.execQuery(text7);
													bool flag62 = Operators.CompareString(text, "Todas", false) == 0;
													if (flag62)
													{
														text7 = "Update cheques set efectivo='0.00' , tarjeta='0.00' , vales = '0.00' , otros='0.00' where folio= '" + text29 + "'";
														sqlQuery5.execQuery(text7);
													}
													bool flag63 = Operators.CompareString(text, "Todas", false) != 0;
													if (flag63)
													{
														text7 = string.Concat(new string[] { "Update cheques set efectivo='0.00' , tarjeta='0.00' , vales = '0.00' , otros='0.00' where folio= '", text29, "' and seriefolio = '", text, "'" });
														sqlQuery5.execQuery(text7);
													}
													bool flag64 = Conversions.ToDouble(text33) == 4.0;
													if (flag64)
													{
														bool flag65 = Operators.CompareString(text, "Todas", false) == 0;
														if (flag65)
														{
															text7 = string.Concat(new string[]
															{
																"Update cheques set Otros = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text29,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
														bool flag66 = Operators.CompareString(text, "Todas", false) != 0;
														if (flag66)
														{
															text7 = string.Concat(new string[]
															{
																"Update cheques set Otros = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text29,
																"' and seriefolio = '",
																text,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
													}
													bool flag67 = Conversions.ToDouble(text33) == 3.0;
													if (flag67)
													{
														bool flag68 = Operators.CompareString(text, "Todas", false) == 0;
														if (flag68)
														{
															text7 = string.Concat(new string[]
															{
																"Update cheques set Vales = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text29,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
														bool flag69 = Operators.CompareString(text, "Todas", false) != 0;
														if (flag69)
														{
															text7 = string.Concat(new string[]
															{
																"Update cheques set Vales = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text29,
																"' and seriefolio = '",
																text,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
													}
													bool flag70 = Conversions.ToDouble(text33) == 1.0;
													if (flag70)
													{
														bool flag71 = Operators.CompareString(text, "Todas", false) == 0;
														if (flag71)
														{
															text7 = string.Concat(new string[]
															{
																"Update cheques set Efectivo = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text29,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
														bool flag72 = Operators.CompareString(text, "Todas", false) != 0;
														if (flag72)
														{
															text7 = string.Concat(new string[]
															{
																"Update cheques set Efectivo = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text29,
																"' and seriefolio = '",
																text,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
													}
													bool flag73 = Conversions.ToDouble(text33) == 2.0;
													if (flag73)
													{
														bool flag74 = Operators.CompareString(text, "Todas", false) == 0;
														if (flag74)
														{
															text7 = string.Concat(new string[]
															{
																"Update cheques set Tarjeta = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text29,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
														bool flag75 = Operators.CompareString(text, "Todas", false) != 0;
														if (flag75)
														{
															text7 = string.Concat(new string[]
															{
																"Update cheques set Tarjeta = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text29,
																"' and seriefolio = '",
																text,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
													}
												}
												catch (Exception ex5)
												{
												}
											}
										}
										sqlDataReader5.Close();
									}
									sqlDataReader2.Close();
								}
								bool flag76 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "Cells", new object[] { "Eliminar" }, null, null, null), null, "Value", new object[0], null, null, null), true, false), Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "cells", new object[] { "Otros" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectNotEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "cells", new object[] { "Efectivo" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "cells", new object[] { "Vales" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectNotEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "cells", new object[] { "Tarjeta" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)));
								if (flag76)
								{
									text7 = "Select m from H";
									sqlDataReader2 = (SqlDataReader)sqlQuery_Conn.execReader_conn(text7);
									bool flag77 = sqlDataReader2.Read();
									if (flag77)
									{
										string text37 = Tools.Desencriptar(sqlDataReader2[0].ToString().Trim());
										string text31 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text37.ToString() + "'";
										SqlDataReader sqlDataReader5 = (SqlDataReader)sqlQuery5.execReader(text31);
										bool hasRows13 = sqlDataReader5.HasRows;
										if (hasRows13)
										{
											while (sqlDataReader5.Read())
											{
												string text32 = Conversions.ToString(sqlDataReader5[0]);
												string text33 = Conversions.ToString(sqlDataReader5[1]);
												try
												{
													text7 = string.Concat(new string[]
													{
														" insert into chequespagos (folio,idformadepago,importe,propina,tipodecambio,referencia,idturno_cierre,procesado,sistema_envio)\r\n                values ('",
														text29.ToString(),
														"','",
														text32.ToString(),
														"','",
														this.PrecioNuevo.ToString("N2"),
														"','0','1','','",
														this.idTurnoTicket.ToString(),
														"','1','1')"
													});
													sqlQuery5.execQuery(text7);
													bool flag78 = Operators.CompareString(text, "Todas", false) == 0;
													if (flag78)
													{
														text7 = "Update cheques set efectivo='0.00' , tarjeta='0.00' , vales = '0.00' , otros='0.00' where folio= '" + text29 + "'";
														sqlQuery5.execQuery(text7);
													}
													bool flag79 = Operators.CompareString(text, "Todas", false) != 0;
													if (flag79)
													{
														text7 = string.Concat(new string[] { "Update cheques set efectivo='0.00' , tarjeta='0.00' , vales = '0.00' , otros='0.00' where folio= '", text29, "' and seriefolio = '", text, "'" });
														sqlQuery5.execQuery(text7);
													}
													bool flag80 = Conversions.ToDouble(text33) == 4.0;
													if (flag80)
													{
														bool flag81 = Operators.CompareString(text, "Todas", false) == 0;
														if (flag81)
														{
															text7 = string.Concat(new string[]
															{
																"Update cheques set Otros = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text29,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
														bool flag82 = Operators.CompareString(text, "Todas", false) != 0;
														if (flag82)
														{
															text7 = string.Concat(new string[]
															{
																"Update cheques set Otros = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text29,
																"' and seriefolio = '",
																text,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
													}
													bool flag83 = Conversions.ToDouble(text33) == 3.0;
													if (flag83)
													{
														bool flag84 = Operators.CompareString(text, "Todas", false) == 0;
														if (flag84)
														{
															text7 = string.Concat(new string[]
															{
																"Update cheques set Vales = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text29,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
														bool flag85 = Operators.CompareString(text, "Todas", false) != 0;
														if (flag85)
														{
															text7 = string.Concat(new string[]
															{
																"Update cheques set Vales = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text29,
																"' and seriefolio = '",
																text,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
													}
													bool flag86 = Conversions.ToDouble(text33) == 1.0;
													if (flag86)
													{
														bool flag87 = Operators.CompareString(text, "Todas", false) == 0;
														if (flag87)
														{
															text7 = string.Concat(new string[]
															{
																"Update cheques set Efectivo = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text29,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
														bool flag88 = Operators.CompareString(text, "Todas", false) != 0;
														if (flag88)
														{
															text7 = string.Concat(new string[]
															{
																"Update cheques set Efectivo = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text29,
																"' and seriefolio = '",
																text,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
													}
													bool flag89 = Conversions.ToDouble(text33) == 2.0;
													if (flag89)
													{
														bool flag90 = Operators.CompareString(text, "Todas", false) == 0;
														if (flag90)
														{
															text7 = string.Concat(new string[]
															{
																"Update cheques set Tarjeta = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text29,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
														bool flag91 = Operators.CompareString(text, "Todas", false) != 0;
														if (flag91)
														{
															text7 = string.Concat(new string[]
															{
																"Update cheques set Tarjeta = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text29,
																"' and seriefolio = '",
																text,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
													}
												}
												catch (Exception ex6)
												{
												}
											}
										}
										sqlDataReader5.Close();
									}
									sqlDataReader2.Close();
								}
								bool flag92 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "Cells", new object[] { "Eliminar" }, null, null, null), null, "Value", new object[0], null, null, null), true, false), Operators.CompareObjectNotEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "cells", new object[] { "Otros" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectNotEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "cells", new object[] { "Efectivo" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "cells", new object[] { "Vales" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "cells", new object[] { "Tarjeta" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)));
								if (flag92)
								{
									text7 = "Select m from H";
									sqlDataReader2 = (SqlDataReader)sqlQuery_Conn.execReader_conn(text7);
									bool flag93 = sqlDataReader2.Read();
									if (flag93)
									{
										string text37 = Tools.Desencriptar(sqlDataReader2[0].ToString().Trim());
										string text31 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text37.ToString() + "'";
										SqlDataReader sqlDataReader5 = (SqlDataReader)sqlQuery5.execReader(text31);
										bool hasRows14 = sqlDataReader5.HasRows;
										if (hasRows14)
										{
											while (sqlDataReader5.Read())
											{
												string text32 = Conversions.ToString(sqlDataReader5[0]);
												string text33 = Conversions.ToString(sqlDataReader5[1]);
												try
												{
													text7 = string.Concat(new string[]
													{
														" insert into chequespagos (folio,idformadepago,importe,propina,tipodecambio,referencia,idturno_cierre,procesado,sistema_envio)\r\n                values ('",
														text29.ToString(),
														"','",
														text32.ToString(),
														"','",
														this.PrecioNuevo.ToString("N2"),
														"','0','1','','",
														this.idTurnoTicket.ToString(),
														"','1','1')"
													});
													sqlQuery5.execQuery(text7);
													bool flag94 = Operators.CompareString(text, "Todas", false) == 0;
													if (flag94)
													{
														text7 = "Update cheques set efectivo='0.00' , tarjeta='0.00' , vales = '0.00' , otros='0.00' where folio= '" + text29 + "'";
														sqlQuery5.execQuery(text7);
													}
													bool flag95 = Operators.CompareString(text, "Todas", false) != 0;
													if (flag95)
													{
														text7 = string.Concat(new string[] { "Update cheques set efectivo='0.00' , tarjeta='0.00' , vales = '0.00' , otros='0.00' where folio= '", text29, "' and seriefolio = '", text, "'" });
														sqlQuery5.execQuery(text7);
													}
													bool flag96 = Conversions.ToDouble(text33) == 4.0;
													if (flag96)
													{
														bool flag97 = Operators.CompareString(text, "Todas", false) == 0;
														if (flag97)
														{
															text7 = string.Concat(new string[]
															{
																"Update cheques set Otros = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text29,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
														bool flag98 = Operators.CompareString(text, "Todas", false) != 0;
														if (flag98)
														{
															text7 = string.Concat(new string[]
															{
																"Update cheques set Otros = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text29,
																"' and seriefolio = '",
																text,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
													}
													bool flag99 = Conversions.ToDouble(text33) == 3.0;
													if (flag99)
													{
														bool flag100 = Operators.CompareString(text, "Todas", false) == 0;
														if (flag100)
														{
															text7 = string.Concat(new string[]
															{
																"Update cheques set Vales = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text29,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
														bool flag101 = Operators.CompareString(text, "Todas", false) != 0;
														if (flag101)
														{
															text7 = string.Concat(new string[]
															{
																"Update cheques set Vales = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text29,
																"' and seriefolio = '",
																text,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
													}
													bool flag102 = Conversions.ToDouble(text33) == 1.0;
													if (flag102)
													{
														bool flag103 = Operators.CompareString(text, "Todas", false) == 0;
														if (flag103)
														{
															text7 = string.Concat(new string[]
															{
																"Update cheques set Efectivo = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text29,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
														bool flag104 = Operators.CompareString(text, "Todas", false) != 0;
														if (flag104)
														{
															text7 = string.Concat(new string[]
															{
																"Update cheques set Efectivo = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text29,
																"' and seriefolio = '",
																text,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
													}
													bool flag105 = Conversions.ToDouble(text33) == 2.0;
													if (flag105)
													{
														bool flag106 = Operators.CompareString(text, "Todas", false) == 0;
														if (flag106)
														{
															text7 = string.Concat(new string[]
															{
																"Update cheques set Tarjeta = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text29,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
														bool flag107 = Operators.CompareString(text, "Todas", false) != 0;
														if (flag107)
														{
															text7 = string.Concat(new string[]
															{
																"Update cheques set Tarjeta = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text29,
																"' and seriefolio = '",
																text,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
													}
												}
												catch (Exception ex7)
												{
												}
											}
										}
										sqlDataReader5.Close();
									}
									sqlDataReader2.Close();
								}
								bool flag108 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "Cells", new object[] { "Eliminar" }, null, null, null), null, "Value", new object[0], null, null, null), true, false), Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "cells", new object[] { "Otros" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectNotEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "cells", new object[] { "Efectivo" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectNotEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "cells", new object[] { "Vales" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "cells", new object[] { "Tarjeta" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)));
								if (flag108)
								{
									text7 = "Select m from H";
									sqlDataReader2 = (SqlDataReader)sqlQuery_Conn.execReader_conn(text7);
									bool flag109 = sqlDataReader2.Read();
									if (flag109)
									{
										string text37 = Tools.Desencriptar(sqlDataReader2[0].ToString().Trim());
										string text31 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text37.ToString() + "'";
										SqlDataReader sqlDataReader5 = (SqlDataReader)sqlQuery5.execReader(text31);
										bool hasRows15 = sqlDataReader5.HasRows;
										if (hasRows15)
										{
											while (sqlDataReader5.Read())
											{
												string text32 = Conversions.ToString(sqlDataReader5[0]);
												string text33 = Conversions.ToString(sqlDataReader5[1]);
												try
												{
													text7 = string.Concat(new string[]
													{
														" insert into chequespagos (folio,idformadepago,importe,propina,tipodecambio,referencia,idturno_cierre,procesado,sistema_envio)\r\n                values ('",
														text29.ToString(),
														"','",
														text32.ToString(),
														"','",
														this.PrecioNuevo.ToString("N2"),
														"','0','1','','",
														this.idTurnoTicket.ToString(),
														"','1','1')"
													});
													sqlQuery5.execQuery(text7);
													bool flag110 = Operators.CompareString(text, "Todas", false) == 0;
													if (flag110)
													{
														text7 = "Update cheques set efectivo='0.00' , tarjeta='0.00' , vales = '0.00' , otros='0.00' where folio= '" + text29 + "'";
														sqlQuery5.execQuery(text7);
													}
													bool flag111 = Operators.CompareString(text, "Todas", false) != 0;
													if (flag111)
													{
														text7 = string.Concat(new string[] { "Update cheques set efectivo='0.00' , tarjeta='0.00' , vales = '0.00' , otros='0.00' where folio= '", text29, "' and seriefolio = '", text, "'" });
														sqlQuery5.execQuery(text7);
													}
													bool flag112 = Conversions.ToDouble(text33) == 4.0;
													if (flag112)
													{
														bool flag113 = Operators.CompareString(text, "Todas", false) == 0;
														if (flag113)
														{
															text7 = string.Concat(new string[]
															{
																"Update cheques set Otros = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text29,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
														bool flag114 = Operators.CompareString(text, "Todas", false) != 0;
														if (flag114)
														{
															text7 = string.Concat(new string[]
															{
																"Update cheques set Otros = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text29,
																"' and seriefolio = '",
																text,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
													}
													bool flag115 = Conversions.ToDouble(text33) == 3.0;
													if (flag115)
													{
														bool flag116 = Operators.CompareString(text, "Todas", false) == 0;
														if (flag116)
														{
															text7 = string.Concat(new string[]
															{
																"Update cheques set Vales = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text29,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
														bool flag117 = Operators.CompareString(text, "Todas", false) != 0;
														if (flag117)
														{
															text7 = string.Concat(new string[]
															{
																"Update cheques set Vales = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text29,
																"' and seriefolio = '",
																text,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
													}
													bool flag118 = Conversions.ToDouble(text33) == 1.0;
													if (flag118)
													{
														bool flag119 = Operators.CompareString(text, "Todas", false) == 0;
														if (flag119)
														{
															text7 = string.Concat(new string[]
															{
																"Update cheques set Efectivo = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text29,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
														bool flag120 = Operators.CompareString(text, "Todas", false) != 0;
														if (flag120)
														{
															text7 = string.Concat(new string[]
															{
																"Update cheques set Efectivo = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text29,
																"' and seriefolio = '",
																text,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
													}
													bool flag121 = Conversions.ToDouble(text33) == 2.0;
													if (flag121)
													{
														bool flag122 = Operators.CompareString(text, "Todas", false) == 0;
														if (flag122)
														{
															text7 = string.Concat(new string[]
															{
																"Update cheques set Tarjeta = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text29,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
														bool flag123 = Operators.CompareString(text, "Todas", false) != 0;
														if (flag123)
														{
															text7 = string.Concat(new string[]
															{
																"Update cheques set Tarjeta = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text29,
																"' and seriefolio = '",
																text,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
													}
												}
												catch (Exception ex8)
												{
												}
											}
										}
										sqlDataReader5.Close();
									}
									sqlDataReader2.Close();
								}
								bool flag124 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "Cells", new object[] { "Eliminar" }, null, null, null), null, "Value", new object[0], null, null, null), true, false), Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "cells", new object[] { "Otros" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "cells", new object[] { "Efectivo" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectNotEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "cells", new object[] { "Vales" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectNotEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "cells", new object[] { "Tarjeta" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)));
								if (flag124)
								{
									text7 = "Select m from H";
									sqlDataReader2 = (SqlDataReader)sqlQuery_Conn.execReader_conn(text7);
									bool flag125 = sqlDataReader2.Read();
									if (flag125)
									{
										string text37 = Tools.Desencriptar(sqlDataReader2[0].ToString().Trim());
										string text31 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text37.ToString() + "'";
										SqlDataReader sqlDataReader5 = (SqlDataReader)sqlQuery5.execReader(text31);
										bool hasRows16 = sqlDataReader5.HasRows;
										if (hasRows16)
										{
											while (sqlDataReader5.Read())
											{
												string text32 = Conversions.ToString(sqlDataReader5[0]);
												string text33 = Conversions.ToString(sqlDataReader5[1]);
												try
												{
													text7 = string.Concat(new string[]
													{
														" insert into chequespagos (folio,idformadepago,importe,propina,tipodecambio,referencia,idturno_cierre,procesado,sistema_envio)\r\n                values ('",
														text29.ToString(),
														"','",
														text32.ToString(),
														"','",
														this.PrecioNuevo.ToString("N2"),
														"','0','1','','",
														this.idTurnoTicket.ToString(),
														"','1','1')"
													});
													sqlQuery5.execQuery(text7);
													bool flag126 = Operators.CompareString(text, "Todas", false) == 0;
													if (flag126)
													{
														text7 = "Update cheques set efectivo='0.00' , tarjeta='0.00' , vales = '0.00' , otros='0.00' where folio= '" + text29 + "'";
														sqlQuery5.execQuery(text7);
													}
													bool flag127 = Operators.CompareString(text, "Todas", false) != 0;
													if (flag127)
													{
														text7 = string.Concat(new string[] { "Update cheques set efectivo='0.00' , tarjeta='0.00' , vales = '0.00' , otros='0.00' where folio= '", text29, "' and seriefolio = '", text, "'" });
														sqlQuery5.execQuery(text7);
													}
													bool flag128 = Conversions.ToDouble(text33) == 4.0;
													if (flag128)
													{
														bool flag129 = Operators.CompareString(text, "Todas", false) == 0;
														if (flag129)
														{
															text7 = string.Concat(new string[]
															{
																"Update cheques set Otros = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text29,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
														bool flag130 = Operators.CompareString(text, "Todas", false) != 0;
														if (flag130)
														{
															text7 = string.Concat(new string[]
															{
																"Update cheques set Otros = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text29,
																"' and seriefolio = '",
																text,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
													}
													bool flag131 = Conversions.ToDouble(text33) == 3.0;
													if (flag131)
													{
														bool flag132 = Operators.CompareString(text, "Todas", false) == 0;
														if (flag132)
														{
															text7 = string.Concat(new string[]
															{
																"Update cheques set Vales = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text29,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
														bool flag133 = Operators.CompareString(text, "Todas", false) != 0;
														if (flag133)
														{
															text7 = string.Concat(new string[]
															{
																"Update cheques set Vales = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text29,
																"' and seriefolio = '",
																text,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
													}
													bool flag134 = Conversions.ToDouble(text33) == 1.0;
													if (flag134)
													{
														bool flag135 = Operators.CompareString(text, "Todas", false) == 0;
														if (flag135)
														{
															text7 = string.Concat(new string[]
															{
																"Update cheques set Efectivo = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text29,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
														bool flag136 = Operators.CompareString(text, "Todas", false) != 0;
														if (flag136)
														{
															text7 = string.Concat(new string[]
															{
																"Update cheques set Efectivo = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text29,
																"' and seriefolio = '",
																text,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
													}
													bool flag137 = Conversions.ToDouble(text33) == 2.0;
													if (flag137)
													{
														bool flag138 = Operators.CompareString(text, "Todas", false) == 0;
														if (flag138)
														{
															text7 = string.Concat(new string[]
															{
																"Update cheques set Tarjeta = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text29,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
														bool flag139 = Operators.CompareString(text, "Todas", false) != 0;
														if (flag139)
														{
															text7 = string.Concat(new string[]
															{
																"Update cheques set Tarjeta = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text29,
																"' and seriefolio = '",
																text,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
													}
												}
												catch (Exception ex9)
												{
												}
											}
										}
										sqlDataReader5.Close();
									}
									sqlDataReader2.Close();
								}
								bool flag140 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "Cells", new object[] { "Eliminar" }, null, null, null), null, "Value", new object[0], null, null, null), true, false), Operators.CompareObjectNotEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "cells", new object[] { "Otros" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "cells", new object[] { "Efectivo" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "cells", new object[] { "Vales" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectNotEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "cells", new object[] { "Tarjeta" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)));
								if (flag140)
								{
									text7 = "Select m from H";
									sqlDataReader2 = (SqlDataReader)sqlQuery_Conn.execReader_conn(text7);
									bool flag141 = sqlDataReader2.Read();
									if (flag141)
									{
										string text37 = Tools.Desencriptar(sqlDataReader2[0].ToString().Trim());
										string text31 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text37.ToString() + "'";
										SqlDataReader sqlDataReader5 = (SqlDataReader)sqlQuery5.execReader(text31);
										bool hasRows17 = sqlDataReader5.HasRows;
										if (hasRows17)
										{
											while (sqlDataReader5.Read())
											{
												string text32 = Conversions.ToString(sqlDataReader5[0]);
												string text33 = Conversions.ToString(sqlDataReader5[1]);
												try
												{
													text7 = string.Concat(new string[]
													{
														" insert into chequespagos (folio,idformadepago,importe,propina,tipodecambio,referencia,idturno_cierre,procesado,sistema_envio)\r\n                values ('",
														text29.ToString(),
														"','",
														text32.ToString(),
														"','",
														this.PrecioNuevo.ToString("N2"),
														"','0','1','','",
														this.idTurnoTicket.ToString(),
														"','1','1')"
													});
													sqlQuery5.execQuery(text7);
													bool flag142 = Operators.CompareString(text, "Todas", false) == 0;
													if (flag142)
													{
														text7 = "Update cheques set efectivo='0.00' , tarjeta='0.00' , vales = '0.00' , otros='0.00' where folio= '" + text29 + "'";
														sqlQuery5.execQuery(text7);
													}
													bool flag143 = Operators.CompareString(text, "Todas", false) != 0;
													if (flag143)
													{
														text7 = string.Concat(new string[] { "Update cheques set efectivo='0.00' , tarjeta='0.00' , vales = '0.00' , otros='0.00' where folio= '", text29, "' and seriefolio = '", text, "'" });
														sqlQuery5.execQuery(text7);
													}
													bool flag144 = Conversions.ToDouble(text33) == 4.0;
													if (flag144)
													{
														bool flag145 = Operators.CompareString(text, "Todas", false) == 0;
														if (flag145)
														{
															text7 = string.Concat(new string[]
															{
																"Update cheques set Otros = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text29,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
														bool flag146 = Operators.CompareString(text, "Todas", false) != 0;
														if (flag146)
														{
															text7 = string.Concat(new string[]
															{
																"Update cheques set Otros = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text29,
																"' and seriefolio = '",
																text,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
													}
													bool flag147 = Conversions.ToDouble(text33) == 3.0;
													if (flag147)
													{
														bool flag148 = Operators.CompareString(text, "Todas", false) == 0;
														if (flag148)
														{
															text7 = string.Concat(new string[]
															{
																"Update cheques set Vales = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text29,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
														bool flag149 = Operators.CompareString(text, "Todas", false) != 0;
														if (flag149)
														{
															text7 = string.Concat(new string[]
															{
																"Update cheques set Vales = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text29,
																"' and seriefolio = '",
																text,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
													}
													bool flag150 = Conversions.ToDouble(text33) == 1.0;
													if (flag150)
													{
														bool flag151 = Operators.CompareString(text, "Todas", false) == 0;
														if (flag151)
														{
															text7 = string.Concat(new string[]
															{
																"Update cheques set Efectivo = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text29,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
														bool flag152 = Operators.CompareString(text, "Todas", false) != 0;
														if (flag152)
														{
															text7 = string.Concat(new string[]
															{
																"Update cheques set Efectivo = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text29,
																"' and seriefolio = '",
																text,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
													}
													bool flag153 = Conversions.ToDouble(text33) == 2.0;
													if (flag153)
													{
														bool flag154 = Operators.CompareString(text, "Todas", false) == 0;
														if (flag154)
														{
															text7 = string.Concat(new string[]
															{
																"Update cheques set Tarjeta = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text29,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
														bool flag155 = Operators.CompareString(text, "Todas", false) != 0;
														if (flag155)
														{
															text7 = string.Concat(new string[]
															{
																"Update cheques set Tarjeta = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text29,
																"' and seriefolio = '",
																text,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
													}
												}
												catch (Exception ex10)
												{
												}
											}
										}
										sqlDataReader5.Close();
									}
									sqlDataReader2.Close();
								}
								this.progBar.Value = 60;
								bool flag156 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "Cells", new object[] { "Eliminar" }, null, null, null), null, "Value", new object[0], null, null, null), true, false), Operators.CompareObjectNotEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "cells", new object[] { "Otros" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "cells", new object[] { "Efectivo" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectNotEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "cells", new object[] { "Vales" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "cells", new object[] { "Tarjeta" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)));
								if (flag156)
								{
									text7 = "Select m from H";
									sqlDataReader2 = (SqlDataReader)sqlQuery_Conn.execReader_conn(text7);
									bool flag157 = sqlDataReader2.Read();
									if (flag157)
									{
										string text37 = Tools.Desencriptar(sqlDataReader2[0].ToString().Trim());
										string text31 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text37.ToString() + "'";
										SqlDataReader sqlDataReader5 = (SqlDataReader)sqlQuery5.execReader(text31);
										bool hasRows18 = sqlDataReader5.HasRows;
										if (hasRows18)
										{
											while (sqlDataReader5.Read())
											{
												string text32 = Conversions.ToString(sqlDataReader5[0]);
												string text33 = Conversions.ToString(sqlDataReader5[1]);
												try
												{
													text7 = string.Concat(new string[]
													{
														" insert into chequespagos (folio,idformadepago,importe,propina,tipodecambio,referencia,idturno_cierre,procesado,sistema_envio)\r\n                values ('",
														text29.ToString(),
														"','",
														text32.ToString(),
														"','",
														this.PrecioNuevo.ToString("N2"),
														"','0','1','','",
														this.idTurnoTicket.ToString(),
														"','1','1')"
													});
													sqlQuery5.execQuery(text7);
													bool flag158 = Operators.CompareString(text, "Todas", false) == 0;
													if (flag158)
													{
														text7 = "Update cheques set efectivo='0.00' , tarjeta='0.00' , vales = '0.00' , otros='0.00' where folio= '" + text29 + "'";
														sqlQuery5.execQuery(text7);
													}
													bool flag159 = Operators.CompareString(text, "Todas", false) != 0;
													if (flag159)
													{
														text7 = string.Concat(new string[] { "Update cheques set efectivo='0.00' , tarjeta='0.00' , vales = '0.00' , otros='0.00' where folio= '", text29, "' and seriefolio = '", text, "'" });
														sqlQuery5.execQuery(text7);
													}
													bool flag160 = Conversions.ToDouble(text33) == 4.0;
													if (flag160)
													{
														bool flag161 = Operators.CompareString(text, "Todas", false) == 0;
														if (flag161)
														{
															text7 = string.Concat(new string[]
															{
																"Update cheques set Otros = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text29,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
														bool flag162 = Operators.CompareString(text, "Todas", false) != 0;
														if (flag162)
														{
															text7 = string.Concat(new string[]
															{
																"Update cheques set Otros = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text29,
																"' and seriefolio = '",
																text,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
													}
													bool flag163 = Conversions.ToDouble(text33) == 3.0;
													if (flag163)
													{
														bool flag164 = Operators.CompareString(text, "Todas", false) == 0;
														if (flag164)
														{
															text7 = string.Concat(new string[]
															{
																"Update cheques set Vales = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text29,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
														bool flag165 = Operators.CompareString(text, "Todas", false) != 0;
														if (flag165)
														{
															text7 = string.Concat(new string[]
															{
																"Update cheques set Vales = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text29,
																"' and seriefolio = '",
																text,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
													}
													bool flag166 = Conversions.ToDouble(text33) == 1.0;
													if (flag166)
													{
														bool flag167 = Operators.CompareString(text, "Todas", false) == 0;
														if (flag167)
														{
															text7 = string.Concat(new string[]
															{
																"Update cheques set Efectivo = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text29,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
														bool flag168 = Operators.CompareString(text, "Todas", false) != 0;
														if (flag168)
														{
															text7 = string.Concat(new string[]
															{
																"Update cheques set Efectivo = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text29,
																"' and seriefolio = '",
																text,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
													}
													bool flag169 = Conversions.ToDouble(text33) == 2.0;
													if (flag169)
													{
														bool flag170 = Operators.CompareString(text, "Todas", false) == 0;
														if (flag170)
														{
															text7 = string.Concat(new string[]
															{
																"Update cheques set Tarjeta = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text29,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
														bool flag171 = Operators.CompareString(text, "Todas", false) != 0;
														if (flag171)
														{
															text7 = string.Concat(new string[]
															{
																"Update cheques set Tarjeta = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text29,
																"' and seriefolio = '",
																text,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
													}
												}
												catch (Exception ex11)
												{
												}
											}
										}
										sqlDataReader5.Close();
									}
									sqlDataReader2.Close();
								}
								try
								{
									text7 = "Select fecha , estacion from cheques where folio = " + text29 + " ";
									sqlDataReader2 = (SqlDataReader)sqlQuery5.execReader(text7);
									bool hasRows19 = sqlDataReader2.HasRows;
									if (hasRows19)
									{
										sqlDataReader2.Read();
										this.fechaProducto = Conversions.ToDate(sqlDataReader2[0]);
										this.Estacion1 = Conversions.ToString(sqlDataReader2[1]);
									}
									text7 = "Select a , c , d ,e  from H";
									sqlDataReader2 = (SqlDataReader)sqlQuery_Conn.execReader_conn(text7);
									bool hasRows20 = sqlDataReader2.HasRows;
									if (hasRows20)
									{
										while (sqlDataReader2.Read())
										{
											string text38 = Tools.Desencriptar(sqlDataReader2[0].ToString().Trim());
											double num4 = Conversions.ToDouble(Tools.Desencriptar(sqlDataReader2[1].ToString().Trim()));
											double num5 = Conversions.ToDouble(Tools.Desencriptar(sqlDataReader2[2].ToString().Trim()));
											double num6 = Conversions.ToDouble(Tools.Desencriptar(sqlDataReader2[3].ToString().Trim()));
											double num7 = num4 - num5;
											text7 = "SELECT impuesto1 from productosdetalle where idproducto='" + text38.ToString() + "'";
											sqlDataReader2 = (SqlDataReader)sqlQuery5.execReader(text7);
											bool flag172 = sqlDataReader2.Read();
											if (flag172)
											{
												double num8 = Conversions.ToDouble(sqlDataReader2[0]);
												double num9 = num4 - num5 / 100.0 * num8;
												text7 = string.Concat(new string[]
												{
													"insert into cheqdet (\r\n                                Foliodet,\r\n                                movimiento,\r\n                                comanda,\r\n                                cantidad,\r\n                                idproducto,\r\n                                descuento,\r\n                                precio,\r\n                                impuesto1,\r\n                                impuesto2,\r\n                                impuesto3,\r\n                                preciosinimpuestos,\r\n                                tiempo,\r\n                                hora,\r\n                                modificador,\r\n                                mitad,\r\n                                comentario,\r\n                                idestacion,\r\n                                usuariodescuento,\r\n                                comentariodescuento,\r\n                                idtipodescuento,\r\n                                horaproduccion,\r\n                                idproductocompuesto,\r\n                                productocompuestoprincipal,\r\n                                preciocatalogo,\r\n                                marcar,\r\n                                idmeseroproducto,\r\n                                prioridadproduccion,\r\n                                estatuspatin,\r\n                                idcortesia,\r\n                                numerotarjeta,\r\n                                estadomonitor,\r\n                                llavemovto,\r\n                                horameserofinalizado,\r\n                                meserofinalizado,\r\n                                sistema_envio,\r\n                                idturno_cierre,\r\n                                procesado,\r\n                                promovolumen,\r\n                                iddispositivo,\r\n                                productsyncidsr,\r\n                                subtotalsrx,\r\n                                totalsrx,\r\n                                idlistaprecio,\r\n                                tipocambio,\r\n                                idmovtobillar,\r\n                                impuestoimporte3,\r\n                                estrateca_DiscountCode,\r\n                                estrateca_DiscountID,\r\n                                estrateca_DiscountAmount)\r\n\r\n\r\n                                Values(\r\n                                '",
													text29.ToString(),
													"',\r\n                                '1',\r\n                                '',\r\n                                '1',\r\n                                '",
													text38.ToString(),
													"',\r\n                                '0',\r\n                                '",
													num4.ToString("N2"),
													"',\r\n                                '",
													num8.ToString("N2"),
													"',\r\n                                '0.00',\r\n                                '0.00',\r\n                                '",
													num5.ToString("N2"),
													"',\r\n                                '',\r\n                                '",
													dateTime3.ToString(Tools.strFormatoFechaLargo),
													"',\r\n                                '0',\r\n                                '0',\r\n                                '',\r\n                                '",
													this.estacion.ToString(),
													"',\r\n                                '',\r\n                                '',\r\n                                '',\r\n                                NULL,\r\n                                '',\r\n                                '0',\r\n                                '",
													num5.ToString("N2"),
													"',\r\n                                        '0',\r\n                                '",
													this.idmesero.ToString(),
													"',\r\n                                        NULL,\r\n                                '0',\r\n                                        '',\r\n                                        '',\r\n                                        '0',\r\n                                        NULL,\r\n                                NULL,\r\n                                NULL,\r\n                                '1',\r\n                                '",
													this.idTurnoTicket.ToString(),
													"',\r\n                                        '1',\r\n                                        '0',\r\n                                        '-1',\r\n                                        '-1',\r\n                                        '-1.00000',\r\n                                        '-1.00000',\r\n                                        NULL,\r\n                                NULL,\r\n                                '0',\r\n                                        '0.00',\r\n                                        '',\r\n                                        '',\r\n                                        '0.00')"
												});
												sqlQuery5.execQuery(text7);
												bool flag173 = Operators.CompareString(text, "Todas", false) == 0;
												if (flag173)
												{
													bool flag174 = num2 == 100.0;
													if (flag174)
													{
														text7 = "UPDATE Cheques set descuentoimporte='0.00' ,totalalimentos='0.00', totalalimentossindescuentos='0.00', totalsindescuento='0.00',subtotalcondescuento='0.00' , subtotal='0.00', totalbebidas='0.00' ,  totalbebidassindescuentos='0.00' , totalotrossindescuentos='0.00' , totaldescuentoalimentos= '0.00' , totaldescuentobebidas='0.00' , totaldescuentootros='0.00' , totaldescuentos='0.00' , totaldescuentoycortesia='0.00' Where folio='" + text29 + "'";
														sqlQuery5.execQuery(text7);
														text7 = "SELECT Cantidad , Descuento , PreciosinImpuestos FROM Cheqdet Where foliodet='" + text29 + "' ";
														sqlDataReader2 = (SqlDataReader)sqlQuery5.execReader(text7);
														bool hasRows21 = sqlDataReader2.HasRows;
														if (hasRows21)
														{
															while (sqlDataReader2.Read())
															{
																double num10 = Conversions.ToDouble(sqlDataReader2[0]);
																double num11 = Conversions.ToDouble(sqlDataReader2[1]);
																double num12 = Conversions.ToDouble(sqlDataReader2[2]);
																double num13 = num10 * num12 / 100.0 * num2;
																text7 = string.Concat(new string[]
																{
																	"UPDATE Cheques set DescuentoImporte = DescuentoImporte + '",
																	num13.ToString("N2"),
																	"'  , totaldescuentoycortesia = totaldescuentoycortesia + '",
																	num13.ToString("N2"),
																	"' Where folio='",
																	text29,
																	"'"
																});
																sqlQuery5.execQuery(text7);
															}
															sqlDataReader2.Close();
														}
														text7 = "select ISNULL(sum(preciosinimpuestos*cantidad),0)  from cheqdet A \r\n                                            Inner Join Productos B on B.idproducto = a.idproducto\r\n                                            Inner join grupos C on C.idgrupo = b.idgrupo\r\n                                            Inner Join gruposiclasificacion D on D.clasificacionventa = c.clasificacion \r\n                                            WHERE\r\n                                            a.foliodet='" + text29 + "' and d.clasificacionventa=1";
														sqlDataReader2 = (SqlDataReader)sqlQuery5.execReader(text7);
														bool hasRows22 = sqlDataReader2.HasRows;
														if (hasRows22)
														{
															while (sqlDataReader2.Read())
															{
																double num14 = Conversions.ToDouble(sqlDataReader2[0]);
																text7 = string.Concat(new string[]
																{
																	"Update Cheques set  totalbebidassindescuentos='",
																	num14.ToString("N2"),
																	"' , totalsindescuento = totalsindescuento + '",
																	num14.ToString("N2"),
																	"' , subtotal= subtotal + '",
																	num14.ToString("N2"),
																	"' where folio='",
																	text29,
																	"'"
																});
																sqlQuery5.execQuery(text7);
															}
															sqlDataReader2.Close();
														}
														text7 = "select ISNULL(sum(preciosinimpuestos*cantidad),0)   from cheqdet A \r\n                                                        Inner Join Productos B on B.idproducto = a.idproducto\r\n                                                        Inner join grupos C on C.idgrupo = b.idgrupo\r\n                                                        Inner Join gruposiclasificacion D on D.clasificacionventa = c.clasificacion \r\n                                                        WHERE\r\n                                                        a.foliodet='" + text29 + "' and d.clasificacionventa=2";
														sqlDataReader2 = (SqlDataReader)sqlQuery5.execReader(text7);
														bool hasRows23 = sqlDataReader2.HasRows;
														if (hasRows23)
														{
															while (sqlDataReader2.Read())
															{
																double num15 = Conversions.ToDouble(sqlDataReader2[0]);
																text7 = string.Concat(new string[]
																{
																	"Update Cheques set  totalalimentossindescuentos='",
																	num15.ToString("N2"),
																	"' , totalsindescuento= totalsindescuento + '",
																	num15.ToString("N2"),
																	"' , subtotal= subtotal + '",
																	num15.ToString("N2"),
																	"' where folio='",
																	text29,
																	"'"
																});
																sqlQuery5.execQuery(text7);
															}
															sqlDataReader2.Close();
														}
														text7 = "select ISNULL(sum(preciosinimpuestos*cantidad),0)  from cheqdet A \r\n                                                        Inner Join Productos B on B.idproducto = a.idproducto\r\n                                                        Inner join grupos C on C.idgrupo = b.idgrupo\r\n                                                        Inner Join gruposiclasificacion D on D.clasificacionventa = c.clasificacion \r\n                                                        WHERE\r\n                                                        a.foliodet='" + text29 + "' and d.clasificacionventa=3";
														sqlDataReader2 = (SqlDataReader)sqlQuery5.execReader(text7);
														bool hasRows24 = sqlDataReader2.HasRows;
														if (hasRows24)
														{
															while (sqlDataReader2.Read())
															{
																double num16 = Conversions.ToDouble(sqlDataReader2[0]);
																text7 = string.Concat(new string[]
																{
																	"Update Cheques set  totalotrossindescuentos='",
																	num16.ToString("N2"),
																	"' ,totalsindescuento= totalsindescuento +'",
																	num16.ToString("N2"),
																	"' , subtotal= subtotal + '",
																	num16.ToString("N2"),
																	"'  where folio='",
																	text29,
																	"'"
																});
																sqlQuery5.execQuery(text7);
															}
														}
														sqlDataReader2.Close();
													}
													bool flag175 = (num2 >= 0.0) & (num2 < 100.0);
													if (flag175)
													{
														text7 = "UPDATE Cheques set descuentoimporte='0.00' ,totalalimentos='0.00', totalalimentossindescuentos='0.00', totalsindescuento='0.00',subtotalcondescuento='0.00' , subtotal='0.00', totalbebidas='0.00' ,  totalbebidassindescuentos='0.00' , totalotrossindescuentos='0.00' , totaldescuentoalimentos= '0.00' , totaldescuentobebidas='0.00' , totaldescuentootros='0.00' , totaldescuentos='0.00' , totaldescuentoycortesia='0.00' Where folio='" + text29 + "'";
														sqlQuery5.execQuery(text7);
														text7 = "SELECT Cantidad , Descuento , PreciosinImpuestos FROM Cheqdet Where foliodet='" + text29 + "' and descuento > 0 ";
														sqlDataReader2 = (SqlDataReader)sqlQuery5.execReader(text7);
														bool hasRows25 = sqlDataReader2.HasRows;
														if (hasRows25)
														{
															while (sqlDataReader2.Read())
															{
																double num10 = Conversions.ToDouble(sqlDataReader2[0]);
																double num11 = Conversions.ToDouble(sqlDataReader2[1]);
																double num12 = Conversions.ToDouble(sqlDataReader2[2]);
																text7 = string.Concat(new string[]
																{
																	"Update Cheques set  totaldescuentoycortesia= totaldescuentoycortesia +'",
																	(num10 * num12 / 100.0 * num11).ToString("N2"),
																	"'  where folio='",
																	text29,
																	"'"
																});
																sqlQuery5.execQuery(text7);
															}
															sqlDataReader2.Close();
														}
														text7 = "select ISNULL(sum(preciosinimpuestos*cantidad),0)  from cheqdet A \r\n                                            Inner Join Productos B on B.idproducto = a.idproducto\r\n                                            Inner join grupos C on C.idgrupo = b.idgrupo\r\n                                            Inner Join gruposiclasificacion D on D.clasificacionventa = c.clasificacion \r\n                                            WHERE\r\n                                            a.foliodet='" + text29 + "' and d.clasificacionventa=1";
														sqlDataReader2 = (SqlDataReader)sqlQuery5.execReader(text7);
														bool hasRows26 = sqlDataReader2.HasRows;
														if (hasRows26)
														{
															while (sqlDataReader2.Read())
															{
																text7 = string.Concat(new string[]
																{
																	"Update Cheques set  totalbebidassindescuentos= totalbebidassindescuentos +'",
																	Conversions.ToDouble(sqlDataReader2[0]).ToString("N2"),
																	"' where folio='",
																	text29,
																	"'"
																});
																sqlQuery5.execQuery(text7);
															}
															sqlDataReader2.Close();
														}
														text7 = "select a.Cantidad , a.Descuento , a.PreciosinImpuestos from cheqdet A \r\n                                            Inner Join Productos B on B.idproducto = a.idproducto\r\n                                            Inner join grupos C on C.idgrupo = b.idgrupo\r\n                                            Inner Join gruposiclasificacion D on D.clasificacionventa = c.clasificacion \r\n                                            WHERE\r\n                                            a.foliodet='" + text29 + "' and d.clasificacionventa=1";
														sqlDataReader2 = (SqlDataReader)sqlQuery5.execReader(text7);
														bool hasRows27 = sqlDataReader2.HasRows;
														if (hasRows27)
														{
															while (sqlDataReader2.Read())
															{
																double num10 = Conversions.ToDouble(sqlDataReader2[0]);
																double num11 = Conversions.ToDouble(sqlDataReader2[1]);
																double num12 = Conversions.ToDouble(sqlDataReader2[2]);
																double num17 = Conversions.ToDouble((num10 * num12 - num10 * num12 / 100.0 * num11).ToString("n2"));
																text7 = string.Concat(new string[]
																{
																	"Update Cheques set  totalbebidas= totalbebidas +'",
																	num17.ToString("N2"),
																	"' ,subtotal= subtotal + '",
																	num17.ToString("N2"),
																	"' , subtotalcondescuento = subtotalcondescuento +  '",
																	num17.ToString("N2"),
																	"' , TotalSinDescuento=TotalSinDescuento + '",
																	num17.ToString("N2"),
																	"'    where folio='",
																	text29,
																	"'"
																});
																sqlQuery5.execQuery(text7);
															}
															sqlDataReader2.Close();
														}
														text7 = "select ISNULL(sum(preciosinimpuestos*cantidad),0)   from cheqdet A \r\n                                                        Inner Join Productos B on B.idproducto = a.idproducto\r\n                                                        Inner join grupos C on C.idgrupo = b.idgrupo\r\n                                                        Inner Join gruposiclasificacion D on D.clasificacionventa = c.clasificacion \r\n                                                        WHERE\r\n                                                        a.foliodet='" + text29 + "' and d.clasificacionventa=2";
														sqlDataReader2 = (SqlDataReader)sqlQuery5.execReader(text7);
														bool hasRows28 = sqlDataReader2.HasRows;
														if (hasRows28)
														{
															while (sqlDataReader2.Read())
															{
																text7 = string.Concat(new string[]
																{
																	"Update Cheques set  totalalimentossindescuentos= totalalimentossindescuentos+ '",
																	Conversions.ToDouble(sqlDataReader2[0]).ToString("N2"),
																	"' where folio='",
																	text29,
																	"'"
																});
																sqlQuery5.execQuery(text7);
															}
															sqlDataReader2.Close();
														}
														text7 = "select a.Cantidad , a.Descuento , a.PreciosinImpuestos from cheqdet A \r\n                                            Inner Join Productos B on B.idproducto = a.idproducto\r\n                                            Inner join grupos C on C.idgrupo = b.idgrupo\r\n                                            Inner Join gruposiclasificacion D on D.clasificacionventa = c.clasificacion \r\n                                            WHERE\r\n                                            a.foliodet='" + text29 + "' and d.clasificacionventa=2";
														sqlDataReader2 = (SqlDataReader)sqlQuery5.execReader(text7);
														bool hasRows29 = sqlDataReader2.HasRows;
														if (hasRows29)
														{
															while (sqlDataReader2.Read())
															{
																double num10 = Conversions.ToDouble(sqlDataReader2[0]);
																double num11 = Conversions.ToDouble(sqlDataReader2[1]);
																double num12 = Conversions.ToDouble(sqlDataReader2[2]);
																double num18 = Conversions.ToDouble((num10 * num12 - num10 * num12 / 100.0 * num11).ToString("n2"));
																text7 = string.Concat(new string[]
																{
																	"Update Cheques set  totalalimentos= totalalimentos + '",
																	num18.ToString("N2"),
																	"' , subtotal= subtotal + '",
																	num18.ToString("N2"),
																	"' , subtotalcondescuento = subtotalcondescuento +  '",
																	num18.ToString("N2"),
																	"' ,  TotalSinDescuento=TotalSinDescuento + '",
																	num18.ToString("N2"),
																	"'  where folio='",
																	text29,
																	"'"
																});
																sqlQuery5.execQuery(text7);
															}
															sqlDataReader2.Close();
														}
														text7 = "select ISNULL(sum(preciosinimpuestos*cantidad),0)  from cheqdet A \r\n                                                        Inner Join Productos B on B.idproducto = a.idproducto\r\n                                                        Inner join grupos C on C.idgrupo = b.idgrupo\r\n                                                        Inner Join gruposiclasificacion D on D.clasificacionventa = c.clasificacion \r\n                                                        WHERE\r\n                                                        a.foliodet='" + text29 + "' and d.clasificacionventa=3";
														sqlDataReader2 = (SqlDataReader)sqlQuery5.execReader(text7);
														bool hasRows30 = sqlDataReader2.HasRows;
														if (hasRows30)
														{
															while (sqlDataReader2.Read())
															{
																text7 = string.Concat(new string[]
																{
																	"Update Cheques set  totalotrossindescuentos='",
																	Conversions.ToDouble(sqlDataReader2[0]).ToString("N2"),
																	"' where folio='",
																	text29,
																	"'"
																});
																sqlQuery5.execQuery(text7);
															}
															sqlDataReader2.Close();
														}
														text7 = "select a.Cantidad , a.Descuento , a.PreciosinImpuestos from cheqdet A \r\n                                            Inner Join Productos B on B.idproducto = a.idproducto\r\n                                            Inner join grupos C on C.idgrupo = b.idgrupo\r\n                                            Inner Join gruposiclasificacion D on D.clasificacionventa = c.clasificacion \r\n                                            WHERE\r\n                                            a.foliodet='" + text29 + "' and d.clasificacionventa=3";
														sqlDataReader2 = (SqlDataReader)sqlQuery5.execReader(text7);
														bool hasRows31 = sqlDataReader2.HasRows;
														if (hasRows31)
														{
															while (sqlDataReader2.Read())
															{
																double num10 = Conversions.ToDouble(sqlDataReader2[0]);
																double num11 = Conversions.ToDouble(sqlDataReader2[1]);
																double num12 = Conversions.ToDouble(sqlDataReader2[2]);
																double num19 = Conversions.ToDouble((num10 * num12 - num10 * num12 / 100.0 * num11).ToString("n2"));
																text7 = string.Concat(new string[]
																{
																	"Update Cheques set  totalotros= totalotros +'",
																	num19.ToString("N2"),
																	"' ,  subtotal= subtotal + '",
																	num19.ToString("N2"),
																	"' , subtotalcondescuento = subtotalcondescuento +  '",
																	num19.ToString("N2"),
																	"' , TotalSinDescuento=TotalSinDescuento + '",
																	num19.ToString("N2"),
																	"'   where folio='",
																	text29,
																	"'"
																});
																sqlQuery5.execQuery(text7);
															}
														}
														bool flag176 = (num2 > 0.0) & (num2 < 100.0);
														if (flag176)
														{
															text7 = "Select Subtotal from Cheques where folio='" + text29 + "'";
															sqlDataReader2 = (SqlDataReader)sqlQuery5.execReader(text7);
															bool flag177 = sqlDataReader2.Read();
															if (flag177)
															{
																double num20 = Conversions.ToDouble(sqlDataReader2[0]);
																num20 = num20 / 100.0 * num2;
																double num21 = Conversions.ToDouble(sqlDataReader2[0]);
																text7 = string.Concat(new string[]
																{
																	"Update Cheques set  subtotalcondescuento ='",
																	(num21 - num21 / 100.0 * num2).ToString("N2"),
																	"' , DescuentoImporte = DescuentoImporte + '",
																	num20.ToString("N2"),
																	"' ,totaldescuentos = totaldescuentos + '",
																	num20.ToString("N2"),
																	"' , totaldescuentoycortesia = totaldescuentoycortesia + '",
																	num20.ToString("N2"),
																	"'  where Folio = '",
																	text29,
																	"'  "
																});
																sqlQuery5.execQuery(text7);
															}
															sqlDataReader2.Close();
															text7 = "select a.Cantidad , a.Descuento , a.PreciosinImpuestos from cheqdet A \r\n                                            Inner Join Productos B on B.idproducto = a.idproducto\r\n                                            Inner join grupos C on C.idgrupo = b.idgrupo\r\n                                            Inner Join gruposiclasificacion D on D.clasificacionventa = c.clasificacion \r\n                                            WHERE\r\n                                            a.foliodet='" + text29 + "' and d.clasificacionventa=1";
															sqlDataReader2 = (SqlDataReader)sqlQuery5.execReader(text7);
															bool hasRows32 = sqlDataReader2.HasRows;
															if (hasRows32)
															{
																while (sqlDataReader2.Read())
																{
																	double num10 = Conversions.ToDouble(sqlDataReader2[0]);
																	double num11 = Conversions.ToDouble(sqlDataReader2[1]);
																	double num12 = Conversions.ToDouble(sqlDataReader2[2]);
																	double num22 = num10 * num12 / 100.0 * num11;
																	double num17 = num10 * num12 - num10 * num12 / 100.0 * num11;
																	text7 = string.Concat(new string[]
																	{
																		"Update Cheques set  totaldescuentobebidas= totaldescuentobebidas +'",
																		Conversions.ToDouble((num17 - num17 / 100.0 * num2).ToString("n2")).ToString("N2"),
																		"' where folio='",
																		text29,
																		"'"
																	});
																	sqlQuery5.execQuery(text7);
																}
															}
															text7 = "select a.Cantidad , a.Descuento , a.PreciosinImpuestos from cheqdet A \r\n                                            Inner Join Productos B on B.idproducto = a.idproducto\r\n                                            Inner join grupos C on C.idgrupo = b.idgrupo\r\n                                            Inner Join gruposiclasificacion D on D.clasificacionventa = c.clasificacion \r\n                                            WHERE\r\n                                            a.foliodet='" + text29 + "' and d.clasificacionventa=2";
															sqlDataReader2 = (SqlDataReader)sqlQuery5.execReader(text7);
															bool hasRows33 = sqlDataReader2.HasRows;
															if (hasRows33)
															{
																while (sqlDataReader2.Read())
																{
																	double num10 = Conversions.ToDouble(sqlDataReader2[0]);
																	double num11 = Conversions.ToDouble(sqlDataReader2[1]);
																	double num12 = Conversions.ToDouble(sqlDataReader2[2]);
																	double num22 = num10 * num12 / 100.0 * num11;
																	double num18 = num10 * num12 - num10 * num12 / 100.0 * num11;
																	text7 = string.Concat(new string[]
																	{
																		"Update Cheques set  totaldescuentoalimentos= totaldescuentoalimentos +'",
																		Conversions.ToDouble((num18 - num18 / 100.0 * num2).ToString("n2")).ToString("N2"),
																		"'  where folio='",
																		text29,
																		"'"
																	});
																	sqlQuery5.execQuery(text7);
																}
															}
															text7 = "select a.Cantidad , a.Descuento , a.PreciosinImpuestos from cheqdet A \r\n                                            Inner Join Productos B on B.idproducto = a.idproducto\r\n                                            Inner join grupos C on C.idgrupo = b.idgrupo\r\n                                            Inner Join gruposiclasificacion D on D.clasificacionventa = c.clasificacion \r\n                                            WHERE\r\n                                            a.foliodet='" + text29 + "' and d.clasificacionventa=3";
															sqlDataReader2 = (SqlDataReader)sqlQuery5.execReader(text7);
															bool hasRows34 = sqlDataReader2.HasRows;
															if (hasRows34)
															{
																while (sqlDataReader2.Read())
																{
																	double num10 = Conversions.ToDouble(sqlDataReader2[0]);
																	double num11 = Conversions.ToDouble(sqlDataReader2[1]);
																	double num12 = Conversions.ToDouble(sqlDataReader2[2]);
																	double num22 = num10 * num12 / 100.0 * num11;
																	double num19 = num10 * num12 - num10 * num12 / 100.0 * num11;
																	text7 = string.Concat(new string[]
																	{
																		"Update Cheques set  totaldescuentootros= totaldescuentootros +'",
																		Conversions.ToDouble((num19 - num19 / 100.0 * num2).ToString("n2")).ToString("N2"),
																		"' where folio='",
																		text29,
																		"'"
																	});
																	sqlQuery5.execQuery(text7);
																}
															}
														}
													}
													sqlDataReader2.Close();
												}
												bool flag178 = Operators.CompareString(text, "Todas", false) != 0;
												if (flag178)
												{
													bool flag179 = num2 == 100.0;
													if (flag179)
													{
														text7 = "UPDATE Cheques set descuentoimporte='0.00' ,totalalimentos='0.00', totalalimentossindescuentos='0.00', totalsindescuento='0.00',subtotalcondescuento='0.00' , subtotal='0.00', totalbebidas='0.00' ,  totalbebidassindescuentos='0.00' , totalotrossindescuentos='0.00' , totaldescuentoalimentos= '0.00' , totaldescuentobebidas='0.00' , totaldescuentootros='0.00' , totaldescuentos='0.00' , totaldescuentoycortesia='0.00' Where folio='" + text29 + "'";
														sqlQuery5.execQuery(text7);
														text7 = "SELECT Cantidad , Descuento , PreciosinImpuestos FROM Cheqdet Where foliodet='" + text29 + "' ";
														sqlDataReader2 = (SqlDataReader)sqlQuery5.execReader(text7);
														bool hasRows35 = sqlDataReader2.HasRows;
														if (hasRows35)
														{
															while (sqlDataReader2.Read())
															{
																double num10 = Conversions.ToDouble(sqlDataReader2[0]);
																double num11 = Conversions.ToDouble(sqlDataReader2[1]);
																double num12 = Conversions.ToDouble(sqlDataReader2[2]);
																double num13 = num10 * num12 / 100.0 * num2;
																text7 = string.Concat(new string[]
																{
																	"UPDATE Cheques set DescuentoImporte = DescuentoImporte + '",
																	num13.ToString("N2"),
																	"'  , totaldescuentoycortesia = totaldescuentoycortesia + '",
																	num13.ToString("N2"),
																	"' Where folio='",
																	text29,
																	"' and seriefolio='",
																	text,
																	"'"
																});
																sqlQuery5.execQuery(text7);
															}
															sqlDataReader2.Close();
														}
														text7 = "select ISNULL(sum(preciosinimpuestos*cantidad),0)  from cheqdet A \r\n                                            Inner Join Productos B on B.idproducto = a.idproducto\r\n                                            Inner join grupos C on C.idgrupo = b.idgrupo\r\n                                            Inner Join gruposiclasificacion D on D.clasificacionventa = c.clasificacion \r\n                                            WHERE\r\n                                            a.foliodet='" + text29 + "' and d.clasificacionventa=1";
														sqlDataReader2 = (SqlDataReader)sqlQuery5.execReader(text7);
														bool hasRows36 = sqlDataReader2.HasRows;
														if (hasRows36)
														{
															while (sqlDataReader2.Read())
															{
																double num14 = Conversions.ToDouble(sqlDataReader2[0]);
																text7 = string.Concat(new string[]
																{
																	"Update Cheques set  totalbebidassindescuentos='",
																	num14.ToString("N2"),
																	"' , totalsindescuento = totalsindescuento + '",
																	num14.ToString("N2"),
																	"' , subtotal= subtotal + '",
																	num14.ToString("N2"),
																	"' where folio='",
																	text29,
																	"' and seriefolio='",
																	text,
																	"'"
																});
																sqlQuery5.execQuery(text7);
															}
															sqlDataReader2.Close();
														}
														text7 = "select ISNULL(sum(preciosinimpuestos*cantidad),0)   from cheqdet A \r\n                                                        Inner Join Productos B on B.idproducto = a.idproducto\r\n                                                        Inner join grupos C on C.idgrupo = b.idgrupo\r\n                                                        Inner Join gruposiclasificacion D on D.clasificacionventa = c.clasificacion \r\n                                                        WHERE\r\n                                                        a.foliodet='" + text29 + "' and d.clasificacionventa=2";
														sqlDataReader2 = (SqlDataReader)sqlQuery5.execReader(text7);
														bool hasRows37 = sqlDataReader2.HasRows;
														if (hasRows37)
														{
															while (sqlDataReader2.Read())
															{
																double num15 = Conversions.ToDouble(sqlDataReader2[0]);
																text7 = string.Concat(new string[]
																{
																	"Update Cheques set  totalalimentossindescuentos='",
																	num15.ToString("N2"),
																	"' , totalsindescuento= totalsindescuento + '",
																	num15.ToString("N2"),
																	"' , subtotal= subtotal + '",
																	num15.ToString("N2"),
																	"' where folio='",
																	text29,
																	"' and seriefolio='",
																	text,
																	"'"
																});
																sqlQuery5.execQuery(text7);
															}
															sqlDataReader2.Close();
														}
														text7 = "select ISNULL(sum(preciosinimpuestos*cantidad),0)  from cheqdet A \r\n                                                        Inner Join Productos B on B.idproducto = a.idproducto\r\n                                                        Inner join grupos C on C.idgrupo = b.idgrupo\r\n                                                        Inner Join gruposiclasificacion D on D.clasificacionventa = c.clasificacion \r\n                                                        WHERE\r\n                                                        a.foliodet='" + text29 + "' and d.clasificacionventa=3";
														sqlDataReader2 = (SqlDataReader)sqlQuery5.execReader(text7);
														bool hasRows38 = sqlDataReader2.HasRows;
														if (hasRows38)
														{
															while (sqlDataReader2.Read())
															{
																double num16 = Conversions.ToDouble(sqlDataReader2[0]);
																text7 = string.Concat(new string[]
																{
																	"Update Cheques set  totalotrossindescuentos='",
																	num16.ToString("N2"),
																	"' ,totalsindescuento= totalsindescuento +'",
																	num16.ToString("N2"),
																	"' , subtotal= subtotal + '",
																	num16.ToString("N2"),
																	"'  where folio='",
																	text29,
																	"' and seriefolio='",
																	text,
																	"'"
																});
																sqlQuery5.execQuery(text7);
															}
														}
														sqlDataReader2.Close();
													}
													bool flag180 = (num2 >= 0.0) & (num2 < 100.0);
													if (flag180)
													{
														text7 = "UPDATE Cheques set descuentoimporte='0.00' ,totalalimentos='0.00', totalalimentossindescuentos='0.00', totalsindescuento='0.00',subtotalcondescuento='0.00' , subtotal='0.00', totalbebidas='0.00' ,  totalbebidassindescuentos='0.00' , totalotrossindescuentos='0.00' , totaldescuentoalimentos= '0.00' , totaldescuentobebidas='0.00' , totaldescuentootros='0.00' , totaldescuentos='0.00' , totaldescuentoycortesia='0.00' Where folio='" + text29 + "'";
														sqlQuery5.execQuery(text7);
														text7 = "SELECT Cantidad , Descuento , PreciosinImpuestos FROM Cheqdet Where foliodet='" + text29 + "' and descuento > 0 ";
														sqlDataReader2 = (SqlDataReader)sqlQuery5.execReader(text7);
														bool hasRows39 = sqlDataReader2.HasRows;
														if (hasRows39)
														{
															while (sqlDataReader2.Read())
															{
																double num10 = Conversions.ToDouble(sqlDataReader2[0]);
																double num11 = Conversions.ToDouble(sqlDataReader2[1]);
																double num12 = Conversions.ToDouble(sqlDataReader2[2]);
																text7 = string.Concat(new string[]
																{
																	"Update Cheques set  totaldescuentoycortesia= totaldescuentoycortesia +'",
																	(num10 * num12 / 100.0 * num11).ToString("N2"),
																	"'  where folio='",
																	text29,
																	"'"
																});
																sqlQuery5.execQuery(text7);
															}
															sqlDataReader2.Close();
														}
														text7 = "select ISNULL(sum(preciosinimpuestos*cantidad),0)  from cheqdet A \r\n                                            Inner Join Productos B on B.idproducto = a.idproducto\r\n                                            Inner join grupos C on C.idgrupo = b.idgrupo\r\n                                            Inner Join gruposiclasificacion D on D.clasificacionventa = c.clasificacion \r\n                                            WHERE\r\n                                            a.foliodet='" + text29 + "' and d.clasificacionventa=1";
														sqlDataReader2 = (SqlDataReader)sqlQuery5.execReader(text7);
														bool hasRows40 = sqlDataReader2.HasRows;
														if (hasRows40)
														{
															while (sqlDataReader2.Read())
															{
																text7 = string.Concat(new string[]
																{
																	"Update Cheques set  totalbebidassindescuentos= totalbebidassindescuentos +'",
																	Conversions.ToDouble(sqlDataReader2[0]).ToString("N2"),
																	"' where folio='",
																	text29,
																	"'"
																});
																sqlQuery5.execQuery(text7);
															}
															sqlDataReader2.Close();
														}
														text7 = "select a.Cantidad , a.Descuento , a.PreciosinImpuestos from cheqdet A \r\n                                            Inner Join Productos B on B.idproducto = a.idproducto\r\n                                            Inner join grupos C on C.idgrupo = b.idgrupo\r\n                                            Inner Join gruposiclasificacion D on D.clasificacionventa = c.clasificacion \r\n                                            WHERE\r\n                                            a.foliodet='" + text29 + "' and d.clasificacionventa=1";
														sqlDataReader2 = (SqlDataReader)sqlQuery5.execReader(text7);
														bool hasRows41 = sqlDataReader2.HasRows;
														if (hasRows41)
														{
															while (sqlDataReader2.Read())
															{
																double num10 = Conversions.ToDouble(sqlDataReader2[0]);
																double num11 = Conversions.ToDouble(sqlDataReader2[1]);
																double num12 = Conversions.ToDouble(sqlDataReader2[2]);
																double num17 = Conversions.ToDouble((num10 * num12 - num10 * num12 / 100.0 * num11).ToString("n2"));
																text7 = string.Concat(new string[]
																{
																	"Update Cheques set  totalbebidas= totalbebidas +'",
																	num17.ToString("N2"),
																	"' ,subtotal= subtotal + '",
																	num17.ToString("N2"),
																	"' , subtotalcondescuento = subtotalcondescuento +  '",
																	num17.ToString("N2"),
																	"' , TotalSinDescuento=TotalSinDescuento + '",
																	num17.ToString("N2"),
																	"'    where folio='",
																	text29,
																	"' and seriefolio='",
																	text,
																	"'"
																});
																sqlQuery5.execQuery(text7);
															}
															sqlDataReader2.Close();
														}
														text7 = "select ISNULL(sum(preciosinimpuestos*cantidad),0)   from cheqdet A \r\n                                                        Inner Join Productos B on B.idproducto = a.idproducto\r\n                                                        Inner join grupos C on C.idgrupo = b.idgrupo\r\n                                                        Inner Join gruposiclasificacion D on D.clasificacionventa = c.clasificacion \r\n                                                        WHERE\r\n                                                        a.foliodet='" + text29 + "' and d.clasificacionventa=2";
														sqlDataReader2 = (SqlDataReader)sqlQuery5.execReader(text7);
														bool hasRows42 = sqlDataReader2.HasRows;
														if (hasRows42)
														{
															while (sqlDataReader2.Read())
															{
																text7 = string.Concat(new string[]
																{
																	"Update Cheques set  totalalimentossindescuentos= totalalimentossindescuentos+ '",
																	Conversions.ToDouble(sqlDataReader2[0]).ToString("N2"),
																	"' where folio='",
																	text29,
																	"'"
																});
																sqlQuery5.execQuery(text7);
															}
															sqlDataReader2.Close();
														}
														text7 = "select a.Cantidad , a.Descuento , a.PreciosinImpuestos from cheqdet A \r\n                                            Inner Join Productos B on B.idproducto = a.idproducto\r\n                                            Inner join grupos C on C.idgrupo = b.idgrupo\r\n                                            Inner Join gruposiclasificacion D on D.clasificacionventa = c.clasificacion \r\n                                            WHERE\r\n                                            a.foliodet='" + text29 + "' and d.clasificacionventa=2";
														sqlDataReader2 = (SqlDataReader)sqlQuery5.execReader(text7);
														bool hasRows43 = sqlDataReader2.HasRows;
														if (hasRows43)
														{
															while (sqlDataReader2.Read())
															{
																double num10 = Conversions.ToDouble(sqlDataReader2[0]);
																double num11 = Conversions.ToDouble(sqlDataReader2[1]);
																double num12 = Conversions.ToDouble(sqlDataReader2[2]);
																double num18 = Conversions.ToDouble((num10 * num12 - num10 * num12 / 100.0 * num11).ToString("n2"));
																text7 = string.Concat(new string[]
																{
																	"Update Cheques set  totalalimentos= totalalimentos + '",
																	num18.ToString("N2"),
																	"' , subtotal= subtotal + '",
																	num18.ToString("N2"),
																	"' , subtotalcondescuento = subtotalcondescuento +  '",
																	num18.ToString("N2"),
																	"' ,  TotalSinDescuento=TotalSinDescuento + '",
																	num18.ToString("N2"),
																	"'  where folio='",
																	text29,
																	"' and seriefolio='",
																	text,
																	"'"
																});
																sqlQuery5.execQuery(text7);
															}
															sqlDataReader2.Close();
														}
														text7 = "select ISNULL(sum(preciosinimpuestos*cantidad),0)  from cheqdet A \r\n                                                        Inner Join Productos B on B.idproducto = a.idproducto\r\n                                                        Inner join grupos C on C.idgrupo = b.idgrupo\r\n                                                        Inner Join gruposiclasificacion D on D.clasificacionventa = c.clasificacion \r\n                                                        WHERE\r\n                                                        a.foliodet='" + text29 + "' and d.clasificacionventa=3";
														sqlDataReader2 = (SqlDataReader)sqlQuery5.execReader(text7);
														bool hasRows44 = sqlDataReader2.HasRows;
														if (hasRows44)
														{
															while (sqlDataReader2.Read())
															{
																text7 = string.Concat(new string[]
																{
																	"Update Cheques set  totalotrossindescuentos='",
																	Conversions.ToDouble(sqlDataReader2[0]).ToString("N2"),
																	"' where folio='",
																	text29,
																	"'"
																});
																sqlQuery5.execQuery(text7);
															}
															sqlDataReader2.Close();
														}
														text7 = "select a.Cantidad , a.Descuento , a.PreciosinImpuestos from cheqdet A \r\n                                            Inner Join Productos B on B.idproducto = a.idproducto\r\n                                            Inner join grupos C on C.idgrupo = b.idgrupo\r\n                                            Inner Join gruposiclasificacion D on D.clasificacionventa = c.clasificacion \r\n                                            WHERE\r\n                                            a.foliodet='" + text29 + "' and d.clasificacionventa=3";
														sqlDataReader2 = (SqlDataReader)sqlQuery5.execReader(text7);
														bool hasRows45 = sqlDataReader2.HasRows;
														if (hasRows45)
														{
															while (sqlDataReader2.Read())
															{
																double num10 = Conversions.ToDouble(sqlDataReader2[0]);
																double num11 = Conversions.ToDouble(sqlDataReader2[1]);
																double num12 = Conversions.ToDouble(sqlDataReader2[2]);
																double num19 = Conversions.ToDouble((num10 * num12 - num10 * num12 / 100.0 * num11).ToString("n2"));
																text7 = string.Concat(new string[]
																{
																	"Update Cheques set  totalotros= totalotros +'",
																	num19.ToString("N2"),
																	"' ,  subtotal= subtotal + '",
																	num19.ToString("N2"),
																	"' , subtotalcondescuento = subtotalcondescuento +  '",
																	num19.ToString("N2"),
																	"' , TotalSinDescuento=TotalSinDescuento + '",
																	num19.ToString("N2"),
																	"'   where folio='",
																	text29,
																	"' and seriefolio='",
																	text,
																	"'"
																});
																sqlQuery5.execQuery(text7);
															}
														}
														bool flag181 = (num2 > 0.0) & (num2 < 100.0);
														if (flag181)
														{
															text7 = "Select Subtotal from Cheques where folio='" + text29 + "'";
															sqlDataReader2 = (SqlDataReader)sqlQuery5.execReader(text7);
															bool flag182 = sqlDataReader2.Read();
															if (flag182)
															{
																double num23 = Conversions.ToDouble(sqlDataReader2[0]);
																num23 = num23 / 100.0 * num2;
																double num24 = Conversions.ToDouble(sqlDataReader2[0]);
																text7 = string.Concat(new string[]
																{
																	"Update Cheques set  subtotalcondescuento ='",
																	(num24 - num24 / 100.0 * num2).ToString("N2"),
																	"' , DescuentoImporte = DescuentoImporte + '",
																	num23.ToString("N2"),
																	"' ,totaldescuentos = totaldescuentos + '",
																	num23.ToString("N2"),
																	"' , totaldescuentoycortesia = totaldescuentoycortesia + '",
																	num23.ToString("N2"),
																	"'  where Folio = '",
																	text29,
																	"' and seriefolio='",
																	text,
																	"' "
																});
																sqlQuery5.execQuery(text7);
															}
															sqlDataReader2.Close();
															text7 = "select a.Cantidad , a.Descuento , a.PreciosinImpuestos from cheqdet A \r\n                                            Inner Join Productos B on B.idproducto = a.idproducto\r\n                                            Inner join grupos C on C.idgrupo = b.idgrupo\r\n                                            Inner Join gruposiclasificacion D on D.clasificacionventa = c.clasificacion \r\n                                            WHERE\r\n                                            a.foliodet='" + text29 + "' and d.clasificacionventa=1";
															sqlDataReader2 = (SqlDataReader)sqlQuery5.execReader(text7);
															bool hasRows46 = sqlDataReader2.HasRows;
															if (hasRows46)
															{
																while (sqlDataReader2.Read())
																{
																	double num10 = Conversions.ToDouble(sqlDataReader2[0]);
																	double num11 = Conversions.ToDouble(sqlDataReader2[1]);
																	double num12 = Conversions.ToDouble(sqlDataReader2[2]);
																	double num25 = num10 * num12 / 100.0 * num11;
																	double num17 = num10 * num12 - num10 * num12 / 100.0 * num11;
																	text7 = string.Concat(new string[]
																	{
																		"Update Cheques set  totaldescuentobebidas= totaldescuentobebidas +'",
																		Conversions.ToDouble((num17 - num17 / 100.0 * num2).ToString("n2")).ToString("N2"),
																		"' where folio='",
																		text29,
																		"'"
																	});
																	sqlQuery5.execQuery(text7);
																}
															}
															text7 = "select a.Cantidad , a.Descuento , a.PreciosinImpuestos from cheqdet A \r\n                                            Inner Join Productos B on B.idproducto = a.idproducto\r\n                                            Inner join grupos C on C.idgrupo = b.idgrupo\r\n                                            Inner Join gruposiclasificacion D on D.clasificacionventa = c.clasificacion \r\n                                            WHERE\r\n                                            a.foliodet='" + text29 + "' and d.clasificacionventa=2";
															sqlDataReader2 = (SqlDataReader)sqlQuery5.execReader(text7);
															bool hasRows47 = sqlDataReader2.HasRows;
															if (hasRows47)
															{
																while (sqlDataReader2.Read())
																{
																	double num10 = Conversions.ToDouble(sqlDataReader2[0]);
																	double num11 = Conversions.ToDouble(sqlDataReader2[1]);
																	double num12 = Conversions.ToDouble(sqlDataReader2[2]);
																	double num25 = num10 * num12 / 100.0 * num11;
																	double num18 = num10 * num12 - num10 * num12 / 100.0 * num11;
																	text7 = string.Concat(new string[]
																	{
																		"Update Cheques set  totaldescuentoalimentos= totaldescuentoalimentos +'",
																		Conversions.ToDouble((num18 - num18 / 100.0 * num2).ToString("n2")).ToString("N2"),
																		"'  where folio='",
																		text29,
																		"' and seriefolio='",
																		text,
																		"'"
																	});
																	sqlQuery5.execQuery(text7);
																}
															}
															text7 = "select a.Cantidad , a.Descuento , a.PreciosinImpuestos from cheqdet A \r\n                                            Inner Join Productos B on B.idproducto = a.idproducto\r\n                                            Inner join grupos C on C.idgrupo = b.idgrupo\r\n                                            Inner Join gruposiclasificacion D on D.clasificacionventa = c.clasificacion \r\n                                            WHERE\r\n                                            a.foliodet='" + text29 + "' and d.clasificacionventa=3";
															sqlDataReader2 = (SqlDataReader)sqlQuery5.execReader(text7);
															bool hasRows48 = sqlDataReader2.HasRows;
															if (hasRows48)
															{
																while (sqlDataReader2.Read())
																{
																	double num10 = Conversions.ToDouble(sqlDataReader2[0]);
																	double num11 = Conversions.ToDouble(sqlDataReader2[1]);
																	double num12 = Conversions.ToDouble(sqlDataReader2[2]);
																	double num25 = num10 * num12 / 100.0 * num11;
																	double num19 = num10 * num12 - num10 * num12 / 100.0 * num11;
																	text7 = string.Concat(new string[]
																	{
																		"Update Cheques set  totaldescuentootros= totaldescuentootros +'",
																		Conversions.ToDouble((num19 - num19 / 100.0 * num2).ToString("n2")).ToString("N2"),
																		"' where folio='",
																		text29,
																		"' and seriefolio='",
																		text,
																		"'"
																	});
																	sqlQuery5.execQuery(text7);
																}
															}
														}
													}
													sqlDataReader2.Close();
												}
												text7 = "select ISNULL(sum(preciosinimpuestos*cantidad/100 *impuesto1),0) from cheqdet where foliodet = '" + text29 + "'";
												sqlDataReader2 = (SqlDataReader)sqlQuery5.execReader(text7);
												bool flag183 = sqlDataReader2.Read();
												double num26 = default(double);
												if (flag183)
												{
													num26 = Conversions.ToDouble(sqlDataReader2[0]);
													num26 -= num26 / 100.0 * num2;
												}
												text7 = "select ISNULL(sum(precio*cantidad-(preciosinimpuestos*cantidad/100*impuesto1)),0) from cheqdet where foliodet = '" + text29 + "'";
												sqlDataReader2 = (SqlDataReader)sqlQuery5.execReader(text7);
												bool flag184 = sqlDataReader2.Read();
												if (flag184)
												{
													double num12 = Conversions.ToDouble(sqlDataReader2[0]);
													num12 -= num12 / 100.0 * num2;
												}
												try
												{
													bool flag185 = Operators.CompareString(text, "Todas", false) == 0;
													if (flag185)
													{
														text7 = string.Concat(new string[]
														{
															"Update cheques Set total = '",
															num3.ToString("N2"),
															"'  , totalconpropina = '",
															num3.ToString("N2"),
															"' , TotalConCargo='",
															num3.ToString("N2"),
															"' ,  TotalConPropinaCargo='",
															num3.ToString("N2"),
															"'    where folio = '",
															text29,
															"'"
														});
														sqlQuery5.execQuery(text7);
													}
													bool flag186 = Operators.CompareString(text, "Todas", false) != 0;
													if (flag186)
													{
														text7 = string.Concat(new string[]
														{
															"Update cheques set total = '",
															num3.ToString("N2"),
															"'  ,totalconpropina = '",
															num3.ToString("N2"),
															"' , TotalConCargo='",
															num3.ToString("N2"),
															"' ,  TotalConPropinaCargo='",
															num3.ToString("N2"),
															"'   where folio = '",
															text29,
															"' and seriefolio = '",
															text,
															"'"
														});
														sqlQuery5.execQuery(text7);
													}
												}
												catch (Exception ex12)
												{
												}
												bool flag187 = Operators.CompareString(text, "Todas", false) == 0;
												if (flag187)
												{
													try
													{
														bool flag188 = num6 == 1.0;
														if (flag188)
														{
															text7 = string.Concat(new string[]
															{
																"Update cheques Set   totalimpuesto1='",
																num26.ToString("N2"),
																"' ,  totalimpuestod1='",
																num26.ToString("N2"),
																"' where folio = '",
																text29,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
														else
														{
															bool flag189 = num6 == 2.0;
															if (flag189)
															{
																text7 = string.Concat(new string[]
																{
																	"Update cheques Set  totalimpuesto1='",
																	num26.ToString("N2"),
																	"' ,  totalimpuestod1='",
																	num26.ToString("N2"),
																	"' where folio = '",
																	text29,
																	"'"
																});
																sqlQuery5.execQuery(text7);
															}
															else
															{
																bool flag190 = num6 == 3.0;
																if (flag190)
																{
																	text7 = string.Concat(new string[]
																	{
																		"Update cheques   totalimpuesto1='",
																		num26.ToString("N2"),
																		"' ,  totalimpuestod1='",
																		num26.ToString("N2"),
																		"' where folio = '",
																		text29,
																		"'"
																	});
																	sqlQuery5.execQuery(text7);
																}
															}
														}
													}
													catch (Exception ex13)
													{
													}
												}
												bool flag191 = Operators.CompareString(text, "Todas", false) != 0;
												if (flag191)
												{
													try
													{
														bool flag192 = num6 == 1.0;
														if (flag192)
														{
															text7 = string.Concat(new string[]
															{
																"Update cheques Set totalimpuesto1='",
																num26.ToString("N2"),
																"' ,  totalimpuestod1='",
																num26.ToString("N2"),
																"' where folio = '",
																text29,
																"' and seriefolio = '",
																text,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
														else
														{
															bool flag193 = num6 == 2.0;
															if (flag193)
															{
																text7 = string.Concat(new string[]
																{
																	"Update cheques Set   totalimpuesto1='",
																	num26.ToString("N2"),
																	"' ,  totalimpuestod1='",
																	num26.ToString("N2"),
																	"' where folio = '",
																	text29,
																	"' and seriefolio = '",
																	text,
																	"'"
																});
																sqlQuery5.execQuery(text7);
															}
															else
															{
																bool flag194 = num6 == 3.0;
																if (flag194)
																{
																	text7 = string.Concat(new string[]
																	{
																		"Update cheques Set   totalimpuesto1='",
																		num26.ToString("N2"),
																		"' ,  totalimpuestod1='",
																		num26.ToString("N2"),
																		"' where folio = '",
																		text29,
																		"' and seriefolio = '",
																		text,
																		"'"
																	});
																	sqlQuery5.execQuery(text7);
																}
															}
														}
													}
													catch (Exception ex14)
													{
													}
												}
											}
										}
									}
								}
								catch (Exception ex15)
								{
								}
							}
							this.progBar.Value = 60;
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
					text7 = string.Concat(new string[] { "select distinct (idturno) from turnos where apertura between '", text5, "' and '", text6, "' and cierre is not  null" });
					sqlDataReader2 = (SqlDataReader)sqlQuery5.execReader(text7);
					bool hasRows49 = sqlDataReader2.HasRows;
					if (hasRows49)
					{
						while (sqlDataReader2.Read())
						{
							list2.Add(Conversions.ToString(sqlDataReader2[0]));
						}
						sqlDataReader2.Close();
					}
					text7 = string.Concat(new string[] { "Select count(*) from turnos where apertura between '", text5, "' and '", text6, "' and cierre is not  null" });
					sqlDataReader2 = (SqlDataReader)sqlQuery5.execReader(text7);
					bool hasRows50 = sqlDataReader2.HasRows;
					if (hasRows50)
					{
						sqlDataReader2.Read();
						int num27 = Conversions.ToInteger(sqlDataReader2[0]);
					}
					sqlDataReader2.Close();
					try
					{
					}
					catch (Exception ex16)
					{
					}
					try
					{
						foreach (string text39 in list2)
						{
							SqlQuery sqlQuery7 = new SqlQuery();
							string text40 = "select n from H";
							SqlDataReader sqlDataReader6 = (SqlDataReader)sqlQuery_Conn.execReader_conn(text40);
							bool hasRows51 = sqlDataReader6.HasRows;
							if (hasRows51)
							{
								while (sqlDataReader6.Read())
								{
									bool flag195 = Operators.CompareString(Tools.Desencriptar(sqlDataReader6[0].ToString().Trim()), "1", false) == 0;
									if (flag195)
									{
										text40 = "delete from movsinv where idconcepto='SPV' and idturno ='" + text39 + "'";
										sqlQuery7.execQuery(text40);
									}
								}
							}
							bool @checked = this.chkEliminaProp.Checked;
							if (@checked)
							{
								text7 = "delete from movtoscaja where idturno  = '" + text39 + "' And  pagodepropina = 1";
								sqlQuery5.execQuery(text7);
								bool flag196 = Operators.CompareString(text, "Todas", false) == 0;
								if (flag196)
								{
									text7 = "update cheques set propina=0 , propinafoliomovtocaja =0 where idturno='" + text39 + "'";
									sqlQuery5.execQuery(text7);
								}
								bool flag197 = Operators.CompareString(text, "Todas", false) != 0;
								if (flag197)
								{
									text7 = string.Concat(new string[] { "update cheques set propina=0 , propinafoliomovtocaja =0 where idturno='", text39, "' and seriefolio = '", text, "'" });
									sqlQuery5.execQuery(text7);
								}
							}
							else
							{
								text7 = "Select ISNULL(sum(importe),0) from movtoscaja Where idturno = '" + text39 + "' And  pagodepropina = 1";
								sqlDataReader2 = (SqlDataReader)sqlQuery5.execReader(text7);
								sqlDataReader2.Read();
								num = Conversions.ToDouble(sqlDataReader2[0]);
								sqlDataReader2.Close();
							}
							bool checked2 = this.chkEliminaRet.Checked;
							if (checked2)
							{
								text7 = "delete from movtoscaja Where idturno = '" + text39 + "' And pagodepropina <1";
								sqlQuery5.execQuery(text7);
							}
							bool flag198 = Operators.CompareString(text, "Todas", false) == 0;
							if (flag198)
							{
								text7 = string.Concat(new string[]
								{
									"Select \r\n                            ISNULL(sum(efectivo),0),\r\n                            ISNULL(sum(tarjeta),0),\r\n                            ISNULL(sum(vales),0),\r\n                            ISNULL(sum(otros),0)\r\n                            from cheques WHERE idempresa='",
									Tools.id_Empresa,
									"' and  idturno = '",
									text39,
									"'"
								});
								sqlDataReader2 = (SqlDataReader)sqlQuery5.execReader(text7);
								sqlDataReader2.Read();
								double num28 = Conversions.ToDouble(Operators.SubtractObject(sqlDataReader2[0], num));
								double num29 = Conversions.ToDouble(sqlDataReader2[1]);
								double num30 = Conversions.ToDouble(sqlDataReader2[2]);
								double num31 = Conversions.ToDouble(sqlDataReader2[3]);
								double num32 = num28;
								text7 = string.Concat(new string[]
								{
									"Update turnos Set efectivo='",
									num32.ToString("N2"),
									"',tarjeta='",
									num29.ToString("N2"),
									"',vales='",
									num30.ToString("N2"),
									"', credito='",
									num31.ToString("N2"),
									"' Where idturno = '",
									text39,
									"'"
								});
								sqlQuery5.execQuery(text7);
							}
							bool flag199 = Operators.CompareString(text, "Todas", false) != 0;
							if (flag199)
							{
								text7 = string.Concat(new string[]
								{
									"Select \r\n                            ISNULL(sum(efectivo),0),\r\n                            ISNULL(sum(tarjeta),0),\r\n                            ISNULL(sum(vales),0),\r\n                            ISNULL(sum(otros),0)\r\n                            from cheques WHERE idempresa='",
									Tools.id_Empresa,
									"' and  idturno = '",
									text39,
									"' and seriefolio = '",
									text,
									"'"
								});
								sqlDataReader2 = (SqlDataReader)sqlQuery5.execReader(text7);
								sqlDataReader2.Read();
								double num28 = Conversions.ToDouble(Operators.SubtractObject(sqlDataReader2[0], num));
								double num29 = Conversions.ToDouble(sqlDataReader2[1]);
								double num30 = Conversions.ToDouble(sqlDataReader2[2]);
								double num31 = Conversions.ToDouble(sqlDataReader2[3]);
								double num32 = num28;
								text7 = string.Concat(new string[]
								{
									"Update turnos Set efectivo='",
									num32.ToString("N2"),
									"',tarjeta='",
									num29.ToString("N2"),
									"',vales='",
									num30.ToString("N2"),
									"', credito='",
									num31.ToString("N2"),
									"' Where idturno = '",
									text39,
									"'"
								});
								sqlQuery5.execQuery(text7);
							}
							bool checked3 = this.CheckBoxfondocaja.Checked;
							if (checked3)
							{
								text7 = "update turnos set fondo=0 Where idturno = '" + text39 + "'";
								sqlQuery5.execQuery(text7);
							}
							try
							{
							}
							catch (Exception ex17)
							{
							}
						}
					}
					finally
					{
						List<string>.Enumerator enumerator5 = default(List<string>.Enumerator);
						((IDisposable)enumerator5).Dispose();
					}
					this.progBar.Value = 80;
					this.txtMinimo.Text = Conversions.ToString(0);
					this.txtDescto.Text = Conversions.ToString(0);
					string text41 = DateAndTime.Now.ToString(Tools.strFormatoFechaLargo);
					string text42 = this.txtCuentasModificar.Text;
					string text43 = this.txtCuentasTotal.Text;
					double num33 = Conversions.ToDouble(this.txtImpAnterior.Text);
					double num34 = Conversions.ToDouble(this.txtImpNuevo.Text);
					double num35 = Conversions.ToDouble(this.txtEfectivoAnt.Text);
					double num36 = Conversions.ToDouble(this.txtEfectivoFiscal.Text);
					double num37 = Conversions.ToDouble(this.txtVentaTarjeta.Text);
					double num38 = Conversions.ToDouble(this.txtDifTarjeta.Text);
					double num39 = Conversions.ToDouble(this.txtVentasOtros.Text);
					double num40 = Conversions.ToDouble(this.txtdifotros.Text);
					double num41 = Conversions.ToDouble(this.txtVales.Text);
					double num42 = Conversions.ToDouble(this.txtdifvales.Text);
					double num43 = Conversions.ToDouble(this.txtTotalPropinas.Text);
					double num44 = Conversions.ToDouble(this.txttotalnuevopropinas.Text);
					string text44 = MyProject.Forms.main.lblNombreUsuario.Text;
					string text45 = this.cmbxEmpresa.Text;
					text7 = "Select h from H";
					sqlDataReader2 = (SqlDataReader)sqlQuery_Conn.execReader_conn(text7);
					this.progBar.Value = 90;
					bool hasRows52 = sqlDataReader2.HasRows;
					if (hasRows52)
					{
						while (sqlDataReader2.Read())
						{
							bool flag200 = Operators.CompareString(Tools.Desencriptar(sqlDataReader2[0].ToString().Trim()), "1", false) == 0;
							if (flag200)
							{
								try
								{
									text7 = string.Concat(new string[]
									{
										"Insert into I ( a ,b ,c ,d ,e ,f ,g ,h ,i ,j , k , l , m, n , o , p , q , r , s , t , u , w , x )Values ( '",
										text41,
										"','",
										text5,
										"','",
										text6,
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
										Tools.Encriptar(this.txttotalnuevopropinas.Text.Trim()),
										"','",
										Tools.Encriptar(MyProject.Forms.main.lblNombreUsuario.Text.Trim()),
										"','",
										Tools.Encriptar(this.lblCOdigoUnicoCorte.Text.Trim()),
										"')"
									});
									sqlQuery_Conn.execQuery_conn(text7);
									this.InsertarCorteBitacora();
								}
								catch (Exception ex18)
								{
								}
							}
						}
						sqlDataReader2.Close();
					}
					sqlDataReader2.Close();
					this.progBar.Value = 100;
					Interaction.MsgBox("Proceso Finalizado, los totales se actualizaron en el software para restaurante!", MsgBoxStyle.OkOnly, null);
					this.progBar.Value = 0;
					this.iniciaGridFolio();
					this.habilitaControles(true);
					this.refrescaDatos();
					this.btnAplicar.Enabled = false;
					try
					{
						foreach (object obj8 in ((IEnumerable)this.dgvNotas.Rows))
						{
							object objectValue2 = RuntimeHelpers.GetObjectValue(obj8);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue2, null, "cells", new object[] { 18 }, null, null, null), null, "value", new object[] { false }, null, null, false, true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue2, null, "DefaultCellStyle", new object[0], null, null, null), null, "BackColor", new object[] { Color.White }, null, null, false, true);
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
					this.dgvNotas.Enabled = false;
					this.txtCuentasModificar.Text = Conversions.ToString(0);
				}
				bool flag201 = Operators.CompareString(this.lblTipoArchivo.Text, "ARCHIVO FISCAL", false) == 0;
				if (flag201)
				{
					this.lblAfectadboreal.Text = "0";
					string text7 = string.Concat(new string[] { "select distinct (idturno) from turnosf where apertura between '", text5, "' and '", text6, "' and cierre is not null" });
					SqlDataReader sqlDataReader2 = (SqlDataReader)sqlQuery5.execReader(text7);
					bool hasRows53 = sqlDataReader2.HasRows;
					if (hasRows53)
					{
						while (sqlDataReader2.Read())
						{
							list.Add(Conversions.ToString(sqlDataReader2[0]));
						}
						sqlDataReader2.Close();
					}
					text7 = string.Concat(new string[] { "Select count(*) from turnosf where apertura between '", text5, "' and '", text6, "' and cierre is not null" });
					sqlDataReader2 = (SqlDataReader)sqlQuery5.execReader(text7);
					bool hasRows54 = sqlDataReader2.HasRows;
					if (hasRows54)
					{
						sqlDataReader2.Read();
						this.progBar.Value = 15;
					}
					sqlDataReader2.Close();
					try
					{
					}
					catch (Exception ex19)
					{
					}
					try
					{
						foreach (object obj9 in ((IEnumerable)this.dgvNotas.Rows))
						{
							DataGridViewRow dataGridViewRow3 = (DataGridViewRow)obj9;
							bool flag202 = Conversions.ToBoolean(Operators.AndObject(Operators.CompareObjectEqual(dataGridViewRow3.Cells["Eliminar"].Value, true, false), Operators.CompareObjectGreater(dataGridViewRow3.Cells["Propina"].Value, 0, false)));
							if (flag202)
							{
								string text26 = Conversions.ToString(dataGridViewRow3.Cells["Folio Cuenta"].Value);
								string text27 = Conversions.ToString(dataGridViewRow3.Cells["Folio Propina"].Value);
								string text28 = Conversions.ToString(dataGridViewRow3.Cells["Serie"].Value);
								bool flag203 = Operators.CompareString(text, "Todas", false) != 0;
								if (flag203)
								{
									text7 = string.Concat(new string[]
									{
										"update chequesf set propina=0 , propinafoliomovtocaja =0 where numcheque='",
										text26.ToString(),
										"' and seriefolio = '",
										text,
										"'"
									});
									sqlQuery4.execQuery(text7);
								}
								bool flag204 = Operators.CompareString(text, "Todas", false) == 0;
								if (flag204)
								{
									text7 = "update chequesf set propina=0 , propinafoliomovtocaja =0 where numcheque='" + text26.ToString() + "'";
									sqlQuery4.execQuery(text7);
								}
							}
							this.progBar.Value = 25;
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
					List<string> list3 = new List<string>();
					try
					{
						foreach (object obj10 in ((IEnumerable)this.dgvNotas.Rows))
						{
							DataGridViewRow dataGridViewRow4 = (DataGridViewRow)obj10;
							bool flag205 = Operators.ConditionalCompareObjectEqual(dataGridViewRow4.Cells["Eliminar"].Value, true, false);
							if (flag205)
							{
								text4 = Conversions.ToString(Operators.AddObject(text4, dataGridViewRow4.Cells["id_nota"].Value));
								text4 += ",";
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
					text4 = text4.Remove(checked(text4.Length - 1), 1);
					this.progBar.Value = 30;
					try
					{
						foreach (object obj11 in ((IEnumerable)this.dgvNotas.Rows))
						{
							object objectValue3 = RuntimeHelpers.GetObjectValue(obj11);
							bool flag206 = Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Cells", new object[] { "Eliminar" }, null, null, null), null, "Value", new object[0], null, null, null), true, false);
							if (flag206)
							{
								string text46 = Conversions.ToString(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Cells", new object[] { "id_nota" }, null, null, null), null, "Value", new object[0], null, null, null));
								DateTime dateTime4 = Conversions.ToDate(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Cells", new object[] { "Fecha" }, null, null, null), null, "Value", new object[0], null, null, null));
								double num2 = Conversions.ToDouble(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Cells", new object[] { "Descto %" }, null, null, null), null, "Value", new object[0], null, null, null));
								double num45 = Conversions.ToDouble(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "cells", new object[] { "Total con Prod. Eliminados" }, null, null, null), null, "Value", new object[0], null, null, null));
								text7 = " delete from chequespagosf where folio = '" + text46 + "'";
								sqlQuery5.execQuery(text7);
								text7 = "delete from cheqdetf where foliodet = '" + text46 + "'";
								sqlQuery5.execQuery(text7);
								bool flag207 = Operators.CompareString(text, "Todas", false) != 0;
								if (flag207)
								{
									text7 = string.Concat(new string[] { "update chequesf Set nopersonas =1 , cambio=0 , totalarticulos=1 where folio = '", text46, "' and seriefolio = '", text, "'" });
									sqlQuery5.execQuery(text7);
								}
								bool flag208 = Operators.CompareString(text, "Todas", false) == 0;
								if (flag208)
								{
									text7 = "update chequesf Set nopersonas =1 , cambio=0 , totalarticulos=1 where folio = '" + text46 + "'";
									sqlQuery5.execQuery(text7);
								}
								this.progBar.Value = 40;
								SqlQuery sqlQuery8 = new SqlQuery();
								bool flag209 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Cells", new object[] { "Eliminar" }, null, null, null), null, "Value", new object[0], null, null, null), true, false), Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "cells", new object[] { "Otros" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectNotEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "cells", new object[] { "Efectivo" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "cells", new object[] { "Vales" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "cells", new object[] { "Tarjeta" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)));
								if (flag209)
								{
									text7 = "Select i from H";
									sqlDataReader2 = (SqlDataReader)sqlQuery_Conn.execReader_conn(text7);
									bool flag210 = sqlDataReader2.Read();
									if (flag210)
									{
										string text30 = Tools.Desencriptar(sqlDataReader2[0].ToString().Trim());
										string text47 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text30.ToString() + "'";
										SqlDataReader sqlDataReader7 = (SqlDataReader)sqlQuery5.execReader(text47);
										bool hasRows55 = sqlDataReader7.HasRows;
										if (hasRows55)
										{
											while (sqlDataReader7.Read())
											{
												string text48 = Conversions.ToString(sqlDataReader7[0]);
												string text49 = Conversions.ToString(sqlDataReader7[1]);
												try
												{
													text7 = string.Concat(new string[]
													{
														" insert into chequespagosf (folio,idformadepago,importe,propina,tipodecambio,referencia,idturno_cierre,procesado,sistema_envio)\r\n                values ('",
														text46.ToString(),
														"','",
														text48.ToString(),
														"','",
														this.PrecioNuevo.ToString("N2"),
														"','0','1','','",
														this.idTurnoTicket.ToString(),
														"','1','1')"
													});
													sqlQuery5.execQuery(text7);
													bool flag211 = Operators.CompareString(text, "Todas", false) == 0;
													if (flag211)
													{
														text7 = "Update chequesf set efectivo='0.00' , tarjeta='0.00' , vales = '0.00' , otros='0.00' where folio= '" + text46 + "'";
														sqlQuery5.execQuery(text7);
													}
													bool flag212 = Operators.CompareString(text, "Todas", false) != 0;
													if (flag212)
													{
														text7 = string.Concat(new string[] { "Update chequesf set efectivo='0.00' , tarjeta='0.00' , vales = '0.00' , otros='0.00' where folio= '", text46, "' and seriefolio = '", text, "'" });
														sqlQuery5.execQuery(text7);
													}
													bool flag213 = Conversions.ToDouble(text49) == 4.0;
													if (flag213)
													{
														bool flag214 = Operators.CompareString(text, "Todas", false) == 0;
														if (flag214)
														{
															text7 = string.Concat(new string[]
															{
																"Update chequesf set Otros = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text46,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
														bool flag215 = Operators.CompareString(text, "Todas", false) != 0;
														if (flag215)
														{
															text7 = string.Concat(new string[]
															{
																"Update chequesf set Otros = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text46,
																"' and seriefolio = '",
																text,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
													}
													bool flag216 = Conversions.ToDouble(text49) == 3.0;
													if (flag216)
													{
														bool flag217 = Operators.CompareString(text, "Todas", false) == 0;
														if (flag217)
														{
															text7 = string.Concat(new string[]
															{
																"Update chequesf set Vales = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text46,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
														bool flag218 = Operators.CompareString(text, "Todas", false) != 0;
														if (flag218)
														{
															text7 = string.Concat(new string[]
															{
																"Update chequesf set Vales = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text46,
																"' and seriefolio = '",
																text,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
													}
													bool flag219 = Conversions.ToDouble(text49) == 1.0;
													if (flag219)
													{
														bool flag220 = Operators.CompareString(text, "Todas", false) == 0;
														if (flag220)
														{
															text7 = string.Concat(new string[]
															{
																"Update chequesf set Efectivo = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text46,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
														bool flag221 = Operators.CompareString(text, "Todas", false) != 0;
														if (flag221)
														{
															text7 = string.Concat(new string[]
															{
																"Update chequesf set Efectivo = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text46,
																"' and seriefolio = '",
																text,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
													}
													bool flag222 = Conversions.ToDouble(text49) == 2.0;
													if (flag222)
													{
														bool flag223 = Operators.CompareString(text, "Todas", false) == 0;
														if (flag223)
														{
															text7 = string.Concat(new string[]
															{
																"Update chequesf set Tarjeta = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text46,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
														bool flag224 = Operators.CompareString(text, "Todas", false) != 0;
														if (flag224)
														{
															text7 = string.Concat(new string[]
															{
																"Update chequesf set Tarjeta = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text46,
																"' and seriefolio = '",
																text,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
													}
												}
												catch (Exception ex20)
												{
												}
											}
										}
										sqlDataReader7.Close();
									}
									sqlDataReader2.Close();
								}
								bool flag225 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Cells", new object[] { "Eliminar" }, null, null, null), null, "Value", new object[0], null, null, null), true, false), Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "cells", new object[] { "Otros" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "cells", new object[] { "Efectivo" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "cells", new object[] { "Vales" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectNotEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "cells", new object[] { "Tarjeta" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)));
								if (flag225)
								{
									text7 = "Select j from H";
									sqlDataReader2 = (SqlDataReader)sqlQuery_Conn.execReader_conn(text7);
									bool flag226 = sqlDataReader2.Read();
									if (flag226)
									{
										string text34 = Tools.Desencriptar(sqlDataReader2[0].ToString().Trim());
										string text47 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text34.ToString() + "'";
										SqlDataReader sqlDataReader7 = (SqlDataReader)sqlQuery5.execReader(text47);
										bool hasRows56 = sqlDataReader7.HasRows;
										if (hasRows56)
										{
											while (sqlDataReader7.Read())
											{
												string text48 = Conversions.ToString(sqlDataReader7[0]);
												string text49 = Conversions.ToString(sqlDataReader7[1]);
												try
												{
													text7 = string.Concat(new string[]
													{
														" insert into chequespagosf (folio,idformadepago,importe,propina,tipodecambio,referencia,idturno_cierre,procesado,sistema_envio)\r\n                values ('",
														text46.ToString(),
														"','",
														text48.ToString(),
														"','",
														this.PrecioNuevo.ToString("N2"),
														"','0','1','','",
														this.idTurnoTicket.ToString(),
														"','1','1')"
													});
													sqlQuery5.execQuery(text7);
													bool flag227 = Operators.CompareString(text, "Todas", false) == 0;
													if (flag227)
													{
														text7 = "Update chequesf set efectivo='0.00' , tarjeta='0.00' , vales = '0.00' , otros='0.00' where folio= '" + text46 + "'";
														sqlQuery5.execQuery(text7);
													}
													bool flag228 = Operators.CompareString(text, "Todas", false) != 0;
													if (flag228)
													{
														text7 = string.Concat(new string[] { "Update chequesf set efectivo='0.00' , tarjeta='0.00' , vales = '0.00' , otros='0.00' where folio= '", text46, "' and seriefolio = '", text, "'" });
														sqlQuery5.execQuery(text7);
													}
													bool flag229 = Conversions.ToDouble(text49) == 4.0;
													if (flag229)
													{
														bool flag230 = Operators.CompareString(text, "Todas", false) == 0;
														if (flag230)
														{
															text7 = string.Concat(new string[]
															{
																"Update chequesf set Otros = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text46,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
														bool flag231 = Operators.CompareString(text, "Todas", false) != 0;
														if (flag231)
														{
															text7 = string.Concat(new string[]
															{
																"Update chequesf set Otros = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text46,
																"' and seriefolio = '",
																text,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
													}
													bool flag232 = Conversions.ToDouble(text49) == 3.0;
													if (flag232)
													{
														bool flag233 = Operators.CompareString(text, "Todas ", false) == 0;
														if (flag233)
														{
															text7 = string.Concat(new string[]
															{
																"Update chequesf set Vales = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text46,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
														bool flag234 = Operators.CompareString(text, "Todas ", false) != 0;
														if (flag234)
														{
															text7 = string.Concat(new string[]
															{
																"Update chequesf set Vales = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text46,
																"' and seriefolio = '",
																text,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
													}
													bool flag235 = Conversions.ToDouble(text49) == 1.0;
													if (flag235)
													{
														bool flag236 = Operators.CompareString(text, "Todas", false) == 0;
														if (flag236)
														{
															text7 = string.Concat(new string[]
															{
																"Update chequesf set Efectivo = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text46,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
														bool flag237 = Operators.CompareString(text, "Todas", false) != 0;
														if (flag237)
														{
															text7 = string.Concat(new string[]
															{
																"Update chequesf set Efectivo = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text46,
																"' and seriefolio = '",
																text,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
													}
													bool flag238 = Conversions.ToDouble(text49) == 2.0;
													if (flag238)
													{
														bool flag239 = Operators.CompareString(text, "Todas", false) == 0;
														if (flag239)
														{
															text7 = string.Concat(new string[]
															{
																"Update chequesf set Tarjeta = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text46,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
														bool flag240 = Operators.CompareString(text, "Todas", false) != 0;
														if (flag240)
														{
															text7 = string.Concat(new string[]
															{
																"Update chequesf set Tarjeta = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text46,
																"' and seriefolio = '",
																text,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
													}
												}
												catch (Exception ex21)
												{
												}
											}
										}
										sqlDataReader7.Close();
									}
									sqlDataReader2.Close();
								}
								bool flag241 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Cells", new object[] { "Eliminar" }, null, null, null), null, "Value", new object[0], null, null, null), true, false), Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "cells", new object[] { "Otros" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "cells", new object[] { "Efectivo" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectNotEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "cells", new object[] { "Vales" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "cells", new object[] { "Tarjeta" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)));
								if (flag241)
								{
									text7 = "Select k from H";
									sqlDataReader2 = (SqlDataReader)sqlQuery_Conn.execReader_conn(text7);
									bool flag242 = sqlDataReader2.Read();
									if (flag242)
									{
										string text35 = Tools.Desencriptar(sqlDataReader2[0].ToString().Trim());
										string text47 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text35.ToString() + "'";
										SqlDataReader sqlDataReader7 = (SqlDataReader)sqlQuery5.execReader(text47);
										bool hasRows57 = sqlDataReader7.HasRows;
										if (hasRows57)
										{
											while (sqlDataReader7.Read())
											{
												string text48 = Conversions.ToString(sqlDataReader7[0]);
												string text49 = Conversions.ToString(sqlDataReader7[1]);
												try
												{
													text7 = string.Concat(new string[]
													{
														" insert into chequespagosf (folio,idformadepago,importe,propina,tipodecambio,referencia,idturno_cierre,procesado,sistema_envio)\r\n                values ('",
														text46.ToString(),
														"','",
														text48.ToString(),
														"','",
														this.PrecioNuevo.ToString("N2"),
														"','0','1','','",
														this.idTurnoTicket.ToString(),
														"','1','1')"
													});
													sqlQuery5.execQuery(text7);
													bool flag243 = Operators.CompareString(text, "Todas", false) == 0;
													if (flag243)
													{
														text7 = "Update chequesf set efectivo='0.00' , tarjeta='0.00' , vales = '0.00' , otros='0.00' where folio= '" + text46 + "'";
														sqlQuery5.execQuery(text7);
													}
													bool flag244 = Operators.CompareString(text, "Todas", false) != 0;
													if (flag244)
													{
														text7 = string.Concat(new string[] { "Update chequesf set efectivo='0.00' , tarjeta='0.00' , vales = '0.00' , otros='0.00' where folio= '", text46, "' and seriefolio = '", text, "'" });
														sqlQuery5.execQuery(text7);
													}
													bool flag245 = Conversions.ToDouble(text49) == 4.0;
													if (flag245)
													{
														bool flag246 = Operators.CompareString(text, "Todas", false) == 0;
														if (flag246)
														{
															text7 = string.Concat(new string[]
															{
																"Update chequesf set Otros = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text46,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
														bool flag247 = Operators.CompareString(text, "Todas", false) != 0;
														if (flag247)
														{
															text7 = string.Concat(new string[]
															{
																"Update chequesf set Otros = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text46,
																"' and seriefolio = '",
																text,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
													}
													bool flag248 = Conversions.ToDouble(text49) == 3.0;
													if (flag248)
													{
														bool flag249 = Operators.CompareString(text, "Todas", false) == 0;
														if (flag249)
														{
															text7 = string.Concat(new string[]
															{
																"Update chequesf set Vales = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text46,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
														bool flag250 = Operators.CompareString(text, "Todas", false) != 0;
														if (flag250)
														{
															text7 = string.Concat(new string[]
															{
																"Update chequesf set Vales = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text46,
																"' and seriefolio = '",
																text,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
													}
													bool flag251 = Conversions.ToDouble(text49) == 1.0;
													if (flag251)
													{
														bool flag252 = Operators.CompareString(text, "Todas", false) == 0;
														if (flag252)
														{
															text7 = string.Concat(new string[]
															{
																"Update chequesf set Efectivo = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text46,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
														bool flag253 = Operators.CompareString(text, "Todas", false) != 0;
														if (flag253)
														{
															text7 = string.Concat(new string[]
															{
																"Update chequesf set Efectivo = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text46,
																"' and seriefolio = '",
																text,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
													}
													bool flag254 = Conversions.ToDouble(text49) == 2.0;
													if (flag254)
													{
														bool flag255 = Operators.CompareString(text, "Todas", false) == 0;
														if (flag255)
														{
															text7 = string.Concat(new string[]
															{
																"Update chequesf set Tarjeta = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text46,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
														bool flag256 = Operators.CompareString(text, "Todas", false) != 0;
														if (flag256)
														{
															text7 = string.Concat(new string[]
															{
																"Update chequesf set Tarjeta = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text46,
																"' and seriefolio = '",
																text,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
													}
												}
												catch (Exception ex22)
												{
												}
											}
										}
										sqlDataReader7.Close();
									}
									sqlDataReader2.Close();
								}
								bool flag257 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Cells", new object[] { "Eliminar" }, null, null, null), null, "Value", new object[0], null, null, null), true, false), Operators.CompareObjectNotEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "cells", new object[] { "Otros" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "cells", new object[] { "Efectivo" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "cells", new object[] { "Vales" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "cells", new object[] { "Tarjeta" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)));
								if (flag257)
								{
									text7 = "Select l from H";
									sqlDataReader2 = (SqlDataReader)sqlQuery_Conn.execReader_conn(text7);
									bool flag258 = sqlDataReader2.Read();
									if (flag258)
									{
										string text36 = Tools.Desencriptar(sqlDataReader2[0].ToString().Trim());
										string text47 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text36.ToString() + "'";
										SqlDataReader sqlDataReader7 = (SqlDataReader)sqlQuery5.execReader(text47);
										bool hasRows58 = sqlDataReader7.HasRows;
										if (hasRows58)
										{
											while (sqlDataReader7.Read())
											{
												string text48 = Conversions.ToString(sqlDataReader7[0]);
												string text49 = Conversions.ToString(sqlDataReader7[1]);
												try
												{
													text7 = string.Concat(new string[]
													{
														" insert into chequespagosf (folio,idformadepago,importe,propina,tipodecambio,referencia,idturno_cierre,procesado,sistema_envio)\r\n                values ('",
														text46.ToString(),
														"','",
														text48.ToString(),
														"','",
														this.PrecioNuevo.ToString("N2"),
														"','0','1','','",
														this.idTurnoTicket.ToString(),
														"','1','1')"
													});
													sqlQuery5.execQuery(text7);
													bool flag259 = Operators.CompareString(text, "Todas", false) == 0;
													if (flag259)
													{
														text7 = "Update chequesf set efectivo='0.00' , tarjeta='0.00' , vales = '0.00' , otros='0.00' where folio= '" + text46 + "'";
														sqlQuery5.execQuery(text7);
													}
													bool flag260 = Operators.CompareString(text, "Todas", false) != 0;
													if (flag260)
													{
														text7 = string.Concat(new string[] { "Update chequesf set efectivo='0.00' , tarjeta='0.00' , vales = '0.00' , otros='0.00' where folio= '", text46, "' and seriefolio = '", text, "'" });
														sqlQuery5.execQuery(text7);
													}
													bool flag261 = Conversions.ToDouble(text49) == 4.0;
													if (flag261)
													{
														bool flag262 = Operators.CompareString(text, "Todas", false) == 0;
														if (flag262)
														{
															text7 = string.Concat(new string[]
															{
																"Update chequesf set Otros = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text46,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
														bool flag263 = Operators.CompareString(text, "Todas", false) != 0;
														if (flag263)
														{
															text7 = string.Concat(new string[]
															{
																"Update chequesf set Otros = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text46,
																"' and seriefolio = '",
																text,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
													}
													bool flag264 = Conversions.ToDouble(text49) == 3.0;
													if (flag264)
													{
														bool flag265 = Operators.CompareString(text, "Todas", false) == 0;
														if (flag265)
														{
															text7 = string.Concat(new string[]
															{
																"Update chequesf set Vales = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text46,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
														bool flag266 = Operators.CompareString(text, "Todas", false) != 0;
														if (flag266)
														{
															text7 = string.Concat(new string[]
															{
																"Update chequesf set Vales = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text46,
																"' and seriefolio = '",
																text,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
													}
													bool flag267 = Conversions.ToDouble(text49) == 1.0;
													if (flag267)
													{
														bool flag268 = Operators.CompareString(text, "Todas", false) == 0;
														if (flag268)
														{
															text7 = string.Concat(new string[]
															{
																"Update chequesf set Efectivo = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text46,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
														bool flag269 = Operators.CompareString(text, "Todas", false) != 0;
														if (flag269)
														{
															text7 = string.Concat(new string[]
															{
																"Update chequesf set Efectivo = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text46,
																"' and seriefolio = '",
																text,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
													}
													bool flag270 = Conversions.ToDouble(text49) == 2.0;
													if (flag270)
													{
														bool flag271 = Operators.CompareString(text, "Todas", false) == 0;
														if (flag271)
														{
															text7 = string.Concat(new string[]
															{
																"Update chequesf set Tarjeta = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text46,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
														bool flag272 = Operators.CompareString(text, "Todas", false) != 0;
														if (flag272)
														{
															text7 = string.Concat(new string[]
															{
																"Update chequesf set Tarjeta = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text46,
																"' and seriefolio = '",
																text,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
													}
												}
												catch (Exception ex23)
												{
												}
											}
										}
										sqlDataReader7.Close();
									}
									sqlDataReader2.Close();
								}
								bool flag273 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Cells", new object[] { "Eliminar" }, null, null, null), null, "Value", new object[0], null, null, null), true, false), Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "cells", new object[] { "Otros" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectNotEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "cells", new object[] { "Efectivo" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "cells", new object[] { "Vales" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectNotEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "cells", new object[] { "Tarjeta" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)));
								if (flag273)
								{
									text7 = "Select m from H";
									sqlDataReader2 = (SqlDataReader)sqlQuery_Conn.execReader_conn(text7);
									bool flag274 = sqlDataReader2.Read();
									if (flag274)
									{
										string text37 = Tools.Desencriptar(sqlDataReader2[0].ToString().Trim());
										string text47 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text37.ToString() + "'";
										SqlDataReader sqlDataReader7 = (SqlDataReader)sqlQuery5.execReader(text47);
										bool hasRows59 = sqlDataReader7.HasRows;
										if (hasRows59)
										{
											while (sqlDataReader7.Read())
											{
												string text48 = Conversions.ToString(sqlDataReader7[0]);
												string text49 = Conversions.ToString(sqlDataReader7[1]);
												try
												{
													text7 = string.Concat(new string[]
													{
														" insert into chequespagosf (folio,idformadepago,importe,propina,tipodecambio,referencia,idturno_cierre,procesado,sistema_envio)\r\n                values ('",
														text46.ToString(),
														"','",
														text48.ToString(),
														"','",
														this.PrecioNuevo.ToString("N2"),
														"','0','1','','",
														this.idTurnoTicket.ToString(),
														"','1','1')"
													});
													sqlQuery5.execQuery(text7);
													bool flag275 = Operators.CompareString(text, "Todas", false) == 0;
													if (flag275)
													{
														text7 = "Update chequesf set efectivo='0.00' , tarjeta='0.00' , vales = '0.00' , otros='0.00' where folio= '" + text46 + "'";
														sqlQuery5.execQuery(text7);
													}
													bool flag276 = Operators.CompareString(text, "Todas", false) != 0;
													if (flag276)
													{
														text7 = string.Concat(new string[] { "Update chequesf set efectivo='0.00' , tarjeta='0.00' , vales = '0.00' , otros='0.00' where folio= '", text46, "' and seriefolio = '", text, "'" });
														sqlQuery5.execQuery(text7);
													}
													bool flag277 = Conversions.ToDouble(text49) == 4.0;
													if (flag277)
													{
														bool flag278 = Operators.CompareString(text, "Todas", false) == 0;
														if (flag278)
														{
															text7 = string.Concat(new string[]
															{
																"Update chequesf set Otros = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text46,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
														bool flag279 = Operators.CompareString(text, "Todas", false) != 0;
														if (flag279)
														{
															text7 = string.Concat(new string[]
															{
																"Update chequesf set Otros = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text46,
																"' and seriefolio = '",
																text,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
													}
													bool flag280 = Conversions.ToDouble(text49) == 3.0;
													if (flag280)
													{
														bool flag281 = Operators.CompareString(text, "Todas", false) == 0;
														if (flag281)
														{
															text7 = string.Concat(new string[]
															{
																"Update chequesf set Vales = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text46,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
														bool flag282 = Operators.CompareString(text, "Todas", false) != 0;
														if (flag282)
														{
															text7 = string.Concat(new string[]
															{
																"Update chequesf set Vales = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text46,
																"' and seriefolio = '",
																text,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
													}
													bool flag283 = Conversions.ToDouble(text49) == 1.0;
													if (flag283)
													{
														bool flag284 = Operators.CompareString(text, "Todas", false) == 0;
														if (flag284)
														{
															text7 = string.Concat(new string[]
															{
																"Update chequesf set Efectivo = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text46,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
														bool flag285 = Operators.CompareString(text, "Todas", false) != 0;
														if (flag285)
														{
															text7 = string.Concat(new string[]
															{
																"Update chequesf set Efectivo = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text46,
																"' and seriefolio = '",
																text,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
													}
													bool flag286 = Conversions.ToDouble(text49) == 2.0;
													if (flag286)
													{
														bool flag287 = Operators.CompareString(text, "Todas", false) == 0;
														if (flag287)
														{
															text7 = string.Concat(new string[]
															{
																"Update chequesf set Tarjeta = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text46,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
														bool flag288 = Operators.CompareString(text, "Todas", false) != 0;
														if (flag288)
														{
															text7 = string.Concat(new string[]
															{
																"Update chequesf set Tarjeta = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text46,
																"' and seriefolio = '",
																text,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
													}
												}
												catch (Exception ex24)
												{
												}
											}
										}
										sqlDataReader7.Close();
									}
									sqlDataReader2.Close();
								}
								bool flag289 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Cells", new object[] { "Eliminar" }, null, null, null), null, "Value", new object[0], null, null, null), true, false), Operators.CompareObjectNotEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "cells", new object[] { "Otros" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectNotEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "cells", new object[] { "Efectivo" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "cells", new object[] { "Vales" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "cells", new object[] { "Tarjeta" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)));
								if (flag289)
								{
									text7 = "Select m from H";
									sqlDataReader2 = (SqlDataReader)sqlQuery_Conn.execReader_conn(text7);
									bool flag290 = sqlDataReader2.Read();
									if (flag290)
									{
										string text37 = Tools.Desencriptar(sqlDataReader2[0].ToString().Trim());
										string text47 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text37.ToString() + "'";
										SqlDataReader sqlDataReader7 = (SqlDataReader)sqlQuery5.execReader(text47);
										bool hasRows60 = sqlDataReader7.HasRows;
										if (hasRows60)
										{
											while (sqlDataReader7.Read())
											{
												string text48 = Conversions.ToString(sqlDataReader7[0]);
												string text49 = Conversions.ToString(sqlDataReader7[1]);
												try
												{
													text7 = string.Concat(new string[]
													{
														" insert into chequespagosf (folio,idformadepago,importe,propina,tipodecambio,referencia,idturno_cierre,procesado,sistema_envio)\r\n                values ('",
														text46.ToString(),
														"','",
														text48.ToString(),
														"','",
														this.PrecioNuevo.ToString("N2"),
														"','0','1','','",
														this.idTurnoTicket.ToString(),
														"','1','1')"
													});
													sqlQuery5.execQuery(text7);
													bool flag291 = Operators.CompareString(text, "Todas", false) == 0;
													if (flag291)
													{
														text7 = "Update chequesf set efectivo='0.00' , tarjeta='0.00' , vales = '0.00' , otros='0.00' where folio= '" + text46 + "'";
														sqlQuery5.execQuery(text7);
													}
													bool flag292 = Operators.CompareString(text, "Todas", false) != 0;
													if (flag292)
													{
														text7 = string.Concat(new string[] { "Update chequesf set efectivo='0.00' , tarjeta='0.00' , vales = '0.00' , otros='0.00' where folio= '", text46, "' and seriefolio = '", text, "'" });
														sqlQuery5.execQuery(text7);
													}
													bool flag293 = Conversions.ToDouble(text49) == 4.0;
													if (flag293)
													{
														bool flag294 = Operators.CompareString(text, "Todas", false) == 0;
														if (flag294)
														{
															text7 = string.Concat(new string[]
															{
																"Update chequesf set Otros = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text46,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
														bool flag295 = Operators.CompareString(text, "Todas", false) != 0;
														if (flag295)
														{
															text7 = string.Concat(new string[]
															{
																"Update chequesf set Otros = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text46,
																"' and seriefolio = '",
																text,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
													}
													bool flag296 = Conversions.ToDouble(text49) == 3.0;
													if (flag296)
													{
														bool flag297 = Operators.CompareString(text, "Todas", false) == 0;
														if (flag297)
														{
															text7 = string.Concat(new string[]
															{
																"Update chequesf set Vales = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text46,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
														bool flag298 = Operators.CompareString(text, "Todas", false) != 0;
														if (flag298)
														{
															text7 = string.Concat(new string[]
															{
																"Update chequesf set Vales = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text46,
																"' and seriefolio = '",
																text,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
													}
													bool flag299 = Conversions.ToDouble(text49) == 1.0;
													if (flag299)
													{
														bool flag300 = Operators.CompareString(text, "Todas", false) == 0;
														if (flag300)
														{
															text7 = string.Concat(new string[]
															{
																"Update chequesf set Efectivo = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text46,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
														bool flag301 = Operators.CompareString(text, "Todas", false) != 0;
														if (flag301)
														{
															text7 = string.Concat(new string[]
															{
																"Update chequesf set Efectivo = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text46,
																"' and seriefolio = '",
																text,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
													}
													bool flag302 = Conversions.ToDouble(text49) == 2.0;
													if (flag302)
													{
														bool flag303 = Operators.CompareString(text, "Todas", false) == 0;
														if (flag303)
														{
															text7 = string.Concat(new string[]
															{
																"Update chequesf set Tarjeta = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text46,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
														bool flag304 = Operators.CompareString(text, "Todas", false) != 0;
														if (flag304)
														{
															text7 = string.Concat(new string[]
															{
																"Update chequesf set Tarjeta = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text46,
																"' and seriefolio = '",
																text,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
													}
												}
												catch (Exception ex25)
												{
												}
											}
										}
										sqlDataReader7.Close();
									}
									sqlDataReader2.Close();
								}
								bool flag305 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Cells", new object[] { "Eliminar" }, null, null, null), null, "Value", new object[0], null, null, null), true, false), Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "cells", new object[] { "Otros" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectNotEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "cells", new object[] { "Efectivo" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectNotEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "cells", new object[] { "Vales" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "cells", new object[] { "Tarjeta" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)));
								if (flag305)
								{
									text7 = "Select m from H";
									sqlDataReader2 = (SqlDataReader)sqlQuery_Conn.execReader_conn(text7);
									bool flag306 = sqlDataReader2.Read();
									if (flag306)
									{
										string text37 = Tools.Desencriptar(sqlDataReader2[0].ToString().Trim());
										string text47 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text37.ToString() + "'";
										SqlDataReader sqlDataReader7 = (SqlDataReader)sqlQuery5.execReader(text47);
										bool hasRows61 = sqlDataReader7.HasRows;
										if (hasRows61)
										{
											while (sqlDataReader7.Read())
											{
												string text48 = Conversions.ToString(sqlDataReader7[0]);
												string text49 = Conversions.ToString(sqlDataReader7[1]);
												try
												{
													text7 = string.Concat(new string[]
													{
														" insert into chequespagosf (folio,idformadepago,importe,propina,tipodecambio,referencia,idturno_cierre,procesado,sistema_envio)\r\n                values ('",
														text46.ToString(),
														"','",
														text48.ToString(),
														"','",
														this.PrecioNuevo.ToString("N2"),
														"','0','1','','",
														this.idTurnoTicket.ToString(),
														"','1','1')"
													});
													sqlQuery5.execQuery(text7);
													bool flag307 = Operators.CompareString(text, "Todas", false) == 0;
													if (flag307)
													{
														text7 = "Update chequesf set efectivo='0.00' , tarjeta='0.00' , vales = '0.00' , otros='0.00' where folio= '" + text46 + "'";
														sqlQuery5.execQuery(text7);
													}
													bool flag308 = Operators.CompareString(text, "Todas", false) != 0;
													if (flag308)
													{
														text7 = string.Concat(new string[] { "Update chequesf set efectivo='0.00' , tarjeta='0.00' , vales = '0.00' , otros='0.00' where folio= '", text46, "' and seriefolio = '", text, "'" });
														sqlQuery5.execQuery(text7);
													}
													bool flag309 = Conversions.ToDouble(text49) == 4.0;
													if (flag309)
													{
														bool flag310 = Operators.CompareString(text, "Todas", false) == 0;
														if (flag310)
														{
															text7 = string.Concat(new string[]
															{
																"Update chequesf set Otros = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text46,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
														bool flag311 = Operators.CompareString(text, "Todas", false) != 0;
														if (flag311)
														{
															text7 = string.Concat(new string[]
															{
																"Update chequesf set Otros = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text46,
																"' and seriefolio = '",
																text,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
													}
													bool flag312 = Conversions.ToDouble(text49) == 3.0;
													if (flag312)
													{
														bool flag313 = Operators.CompareString(text, "Todas", false) == 0;
														if (flag313)
														{
															text7 = string.Concat(new string[]
															{
																"Update chequesf set Vales = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text46,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
														bool flag314 = Operators.CompareString(text, "Todas", false) != 0;
														if (flag314)
														{
															text7 = string.Concat(new string[]
															{
																"Update chequesf set Vales = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text46,
																"' and seriefolio = '",
																text,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
													}
													bool flag315 = Conversions.ToDouble(text49) == 1.0;
													if (flag315)
													{
														bool flag316 = Operators.CompareString(text, "Todas", false) == 0;
														if (flag316)
														{
															text7 = string.Concat(new string[]
															{
																"Update chequesf set Efectivo = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text46,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
														bool flag317 = Operators.CompareString(text, "Todas", false) != 0;
														if (flag317)
														{
															text7 = string.Concat(new string[]
															{
																"Update chequesf set Efectivo = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text46,
																"' and seriefolio = '",
																text,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
													}
													bool flag318 = Conversions.ToDouble(text49) == 2.0;
													if (flag318)
													{
														bool flag319 = Operators.CompareString(text, "Todas", false) == 0;
														if (flag319)
														{
															text7 = string.Concat(new string[]
															{
																"Update chequesf set Tarjeta = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text46,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
														bool flag320 = Operators.CompareString(text, "Todas", false) != 0;
														if (flag320)
														{
															text7 = string.Concat(new string[]
															{
																"Update chequesf set Tarjeta = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text46,
																"' and seriefolio = '",
																text,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
													}
												}
												catch (Exception ex26)
												{
												}
											}
										}
										sqlDataReader7.Close();
									}
									sqlDataReader2.Close();
								}
								bool flag321 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Cells", new object[] { "Eliminar" }, null, null, null), null, "Value", new object[0], null, null, null), true, false), Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "cells", new object[] { "Otros" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "cells", new object[] { "Efectivo" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectNotEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "cells", new object[] { "Vales" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectNotEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "cells", new object[] { "Tarjeta" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)));
								if (flag321)
								{
									text7 = "Select m from H";
									sqlDataReader2 = (SqlDataReader)sqlQuery_Conn.execReader_conn(text7);
									bool flag322 = sqlDataReader2.Read();
									if (flag322)
									{
										string text37 = Tools.Desencriptar(sqlDataReader2[0].ToString().Trim());
										string text47 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text37.ToString() + "'";
										SqlDataReader sqlDataReader7 = (SqlDataReader)sqlQuery5.execReader(text47);
										bool hasRows62 = sqlDataReader7.HasRows;
										if (hasRows62)
										{
											while (sqlDataReader7.Read())
											{
												string text48 = Conversions.ToString(sqlDataReader7[0]);
												string text49 = Conversions.ToString(sqlDataReader7[1]);
												try
												{
													text7 = string.Concat(new string[]
													{
														" insert into chequespagosf (folio,idformadepago,importe,propina,tipodecambio,referencia,idturno_cierre,procesado,sistema_envio)\r\n                values ('",
														text46.ToString(),
														"','",
														text48.ToString(),
														"','",
														this.PrecioNuevo.ToString("N2"),
														"','0','1','','",
														this.idTurnoTicket.ToString(),
														"','1','1')"
													});
													sqlQuery5.execQuery(text7);
													bool flag323 = Operators.CompareString(text, "Todas", false) == 0;
													if (flag323)
													{
														text7 = "Update chequesf set efectivo='0.00' , tarjeta='0.00' , vales = '0.00' , otros='0.00' where folio= '" + text46 + "'";
														sqlQuery5.execQuery(text7);
													}
													bool flag324 = Operators.CompareString(text, "Todas", false) != 0;
													if (flag324)
													{
														text7 = string.Concat(new string[] { "Update chequesf set efectivo='0.00' , tarjeta='0.00' , vales = '0.00' , otros='0.00' where folio= '", text46, "' and seriefolio = '", text, "'" });
														sqlQuery5.execQuery(text7);
													}
													bool flag325 = Conversions.ToDouble(text49) == 4.0;
													if (flag325)
													{
														bool flag326 = Operators.CompareString(text, "Todas", false) == 0;
														if (flag326)
														{
															text7 = string.Concat(new string[]
															{
																"Update chequesf set Otros = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text46,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
														bool flag327 = Operators.CompareString(text, "Todas", false) != 0;
														if (flag327)
														{
															text7 = string.Concat(new string[]
															{
																"Update chequesf set Otros = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text46,
																"' and seriefolio = '",
																text,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
													}
													bool flag328 = Conversions.ToDouble(text49) == 3.0;
													if (flag328)
													{
														bool flag329 = Operators.CompareString(text, "Todas", false) == 0;
														if (flag329)
														{
															text7 = string.Concat(new string[]
															{
																"Update chequesf set Vales = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text46,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
														bool flag330 = Operators.CompareString(text, "Todas", false) != 0;
														if (flag330)
														{
															text7 = string.Concat(new string[]
															{
																"Update chequesf set Vales = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text46,
																"' and seriefolio = '",
																text,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
													}
													bool flag331 = Conversions.ToDouble(text49) == 1.0;
													if (flag331)
													{
														bool flag332 = Operators.CompareString(text, "Todas", false) == 0;
														if (flag332)
														{
															text7 = string.Concat(new string[]
															{
																"Update chequesf set Efectivo = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text46,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
														bool flag333 = Operators.CompareString(text, "Todas", false) != 0;
														if (flag333)
														{
															text7 = string.Concat(new string[]
															{
																"Update chequesf set Efectivo = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text46,
																"' and seriefolio = '",
																text,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
													}
													bool flag334 = Conversions.ToDouble(text49) == 2.0;
													if (flag334)
													{
														bool flag335 = Operators.CompareString(text, "Todas", false) == 0;
														if (flag335)
														{
															text7 = string.Concat(new string[]
															{
																"Update chequesf set Tarjeta = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text46,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
														bool flag336 = Operators.CompareString(text, "Todas", false) != 0;
														if (flag336)
														{
															text7 = string.Concat(new string[]
															{
																"Update chequesf set Tarjeta = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text46,
																"' and seriefolio = '",
																text,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
													}
												}
												catch (Exception ex27)
												{
												}
											}
										}
										sqlDataReader7.Close();
									}
									sqlDataReader2.Close();
								}
								bool flag337 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Cells", new object[] { "Eliminar" }, null, null, null), null, "Value", new object[0], null, null, null), true, false), Operators.CompareObjectNotEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "cells", new object[] { "Otros" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "cells", new object[] { "Efectivo" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "cells", new object[] { "Vales" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectNotEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "cells", new object[] { "Tarjeta" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)));
								if (flag337)
								{
									text7 = "Select m from H";
									sqlDataReader2 = (SqlDataReader)sqlQuery_Conn.execReader_conn(text7);
									bool flag338 = sqlDataReader2.Read();
									if (flag338)
									{
										string text37 = Tools.Desencriptar(sqlDataReader2[0].ToString().Trim());
										string text47 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text37.ToString() + "'";
										SqlDataReader sqlDataReader7 = (SqlDataReader)sqlQuery5.execReader(text47);
										bool hasRows63 = sqlDataReader7.HasRows;
										if (hasRows63)
										{
											while (sqlDataReader7.Read())
											{
												string text48 = Conversions.ToString(sqlDataReader7[0]);
												string text49 = Conversions.ToString(sqlDataReader7[1]);
												try
												{
													text7 = string.Concat(new string[]
													{
														" insert into chequespagosf (folio,idformadepago,importe,propina,tipodecambio,referencia,idturno_cierre,procesado,sistema_envio)\r\n                values ('",
														text46.ToString(),
														"','",
														text48.ToString(),
														"','",
														this.PrecioNuevo.ToString("N2"),
														"','0','1','','",
														this.idTurnoTicket.ToString(),
														"','1','1')"
													});
													sqlQuery5.execQuery(text7);
													bool flag339 = Operators.CompareString(text, "Todas", false) == 0;
													if (flag339)
													{
														text7 = "Update chequesf set efectivo='0.00' , tarjeta='0.00' , vales = '0.00' , otros='0.00' where folio= '" + text46 + "'";
														sqlQuery5.execQuery(text7);
													}
													bool flag340 = Operators.CompareString(text, "Todas", false) != 0;
													if (flag340)
													{
														text7 = string.Concat(new string[] { "Update chequesf set efectivo='0.00' , tarjeta='0.00' , vales = '0.00' , otros='0.00' where folio= '", text46, "' and seriefolio = '", text, "'" });
														sqlQuery5.execQuery(text7);
													}
													bool flag341 = Conversions.ToDouble(text49) == 4.0;
													if (flag341)
													{
														bool flag342 = Operators.CompareString(text, "Todas", false) == 0;
														if (flag342)
														{
															text7 = string.Concat(new string[]
															{
																"Update chequesf set Otros = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text46,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
														bool flag343 = Operators.CompareString(text, "Todas", false) != 0;
														if (flag343)
														{
															text7 = string.Concat(new string[]
															{
																"Update chequesf set Otros = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text46,
																"' and seriefolio = '",
																text,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
													}
													bool flag344 = Conversions.ToDouble(text49) == 3.0;
													if (flag344)
													{
														bool flag345 = Operators.CompareString(text, "Todas", false) == 0;
														if (flag345)
														{
															text7 = string.Concat(new string[]
															{
																"Update chequesf set Vales = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text46,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
														bool flag346 = Operators.CompareString(text, "Todas", false) != 0;
														if (flag346)
														{
															text7 = string.Concat(new string[]
															{
																"Update chequesf set Vales = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text46,
																"' and seriefolio = '",
																text,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
													}
													bool flag347 = Conversions.ToDouble(text49) == 1.0;
													if (flag347)
													{
														bool flag348 = Operators.CompareString(text, "Todas", false) == 0;
														if (flag348)
														{
															text7 = string.Concat(new string[]
															{
																"Update chequesf set Efectivo = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text46,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
														bool flag349 = Operators.CompareString(text, "Todas", false) != 0;
														if (flag349)
														{
															text7 = string.Concat(new string[]
															{
																"Update chequesf set Efectivo = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text46,
																"' and seriefolio = '",
																text,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
													}
													bool flag350 = Conversions.ToDouble(text49) == 2.0;
													if (flag350)
													{
														bool flag351 = Operators.CompareString(text, "Todas", false) == 0;
														if (flag351)
														{
															text7 = string.Concat(new string[]
															{
																"Update chequesf set Tarjeta = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text46,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
														bool flag352 = Operators.CompareString(text, "Todas", false) != 0;
														if (flag352)
														{
															text7 = string.Concat(new string[]
															{
																"Update chequesf set Tarjeta = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text46,
																"' and seriefolio = '",
																text,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
													}
												}
												catch (Exception ex28)
												{
												}
											}
										}
										sqlDataReader7.Close();
									}
									sqlDataReader2.Close();
								}
								this.progBar.Value = 60;
								bool flag353 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Cells", new object[] { "Eliminar" }, null, null, null), null, "Value", new object[0], null, null, null), true, false), Operators.CompareObjectNotEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "cells", new object[] { "Otros" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "cells", new object[] { "Efectivo" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectNotEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "cells", new object[] { "Vales" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "cells", new object[] { "Tarjeta" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)));
								if (flag353)
								{
									text7 = "Select m from H";
									sqlDataReader2 = (SqlDataReader)sqlQuery_Conn.execReader_conn(text7);
									bool flag354 = sqlDataReader2.Read();
									if (flag354)
									{
										string text37 = Tools.Desencriptar(sqlDataReader2[0].ToString().Trim());
										string text47 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text37.ToString() + "'";
										SqlDataReader sqlDataReader7 = (SqlDataReader)sqlQuery5.execReader(text47);
										bool hasRows64 = sqlDataReader7.HasRows;
										if (hasRows64)
										{
											while (sqlDataReader7.Read())
											{
												string text48 = Conversions.ToString(sqlDataReader7[0]);
												string text49 = Conversions.ToString(sqlDataReader7[1]);
												try
												{
													text7 = string.Concat(new string[]
													{
														" insert into chequespagosf (folio,idformadepago,importe,propina,tipodecambio,referencia,idturno_cierre,procesado,sistema_envio)\r\n                values ('",
														text46.ToString(),
														"','",
														text48.ToString(),
														"','",
														this.PrecioNuevo.ToString("N2"),
														"','0','1','','",
														this.idTurnoTicket.ToString(),
														"','1','1')"
													});
													sqlQuery5.execQuery(text7);
													bool flag355 = Operators.CompareString(text, "Todas", false) == 0;
													if (flag355)
													{
														text7 = "Update chequesf set efectivo='0.00' , tarjeta='0.00' , vales = '0.00' , otros='0.00' where folio= '" + text46 + "'";
														sqlQuery5.execQuery(text7);
													}
													bool flag356 = Operators.CompareString(text, "Todas", false) != 0;
													if (flag356)
													{
														text7 = string.Concat(new string[] { "Update chequesf set efectivo='0.00' , tarjeta='0.00' , vales = '0.00' , otros='0.00' where folio= '", text46, "' and seriefolio = '", text, "'" });
														sqlQuery5.execQuery(text7);
													}
													bool flag357 = Conversions.ToDouble(text49) == 4.0;
													if (flag357)
													{
														bool flag358 = Operators.CompareString(text, "Todas", false) == 0;
														if (flag358)
														{
															text7 = string.Concat(new string[]
															{
																"Update chequesf set Otros = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text46,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
														bool flag359 = Operators.CompareString(text, "Todas", false) != 0;
														if (flag359)
														{
															text7 = string.Concat(new string[]
															{
																"Update chequesf set Otros = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text46,
																"' and seriefolio = '",
																text,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
													}
													bool flag360 = Conversions.ToDouble(text49) == 3.0;
													if (flag360)
													{
														bool flag361 = Operators.CompareString(text, "Todas", false) == 0;
														if (flag361)
														{
															text7 = string.Concat(new string[]
															{
																"Update chequesf set Vales = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text46,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
														bool flag362 = Operators.CompareString(text, "Todas", false) != 0;
														if (flag362)
														{
															text7 = string.Concat(new string[]
															{
																"Update chequesf set Vales = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text46,
																"' and seriefolio = '",
																text,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
													}
													bool flag363 = Conversions.ToDouble(text49) == 1.0;
													if (flag363)
													{
														bool flag364 = Operators.CompareString(text, "Todas", false) == 0;
														if (flag364)
														{
															text7 = string.Concat(new string[]
															{
																"Update chequesf set Efectivo = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text46,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
														bool flag365 = Operators.CompareString(text, "Todas", false) != 0;
														if (flag365)
														{
															text7 = string.Concat(new string[]
															{
																"Update chequesf set Efectivo = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text46,
																"' and seriefolio = '",
																text,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
													}
													bool flag366 = Conversions.ToDouble(text49) == 2.0;
													if (flag366)
													{
														bool flag367 = Operators.CompareString(text, "Todas", false) == 0;
														if (flag367)
														{
															text7 = string.Concat(new string[]
															{
																"Update chequesf set Tarjeta = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text46,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
														bool flag368 = Operators.CompareString(text, "Todas", false) != 0;
														if (flag368)
														{
															text7 = string.Concat(new string[]
															{
																"Update chequesf set Tarjeta = '",
																this.PrecioNuevo.ToString("N2"),
																"' where folio='",
																text46,
																"' and seriefolio = '",
																text,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
													}
												}
												catch (Exception ex29)
												{
												}
											}
										}
										sqlDataReader7.Close();
									}
									sqlDataReader2.Close();
								}
								try
								{
									text7 = "Select fecha , estacion from chequesf where folio = " + text46 + " ";
									sqlDataReader2 = (SqlDataReader)sqlQuery5.execReader(text7);
									bool hasRows65 = sqlDataReader2.HasRows;
									if (hasRows65)
									{
										sqlDataReader2.Read();
										this.fechaProducto = Conversions.ToDate(sqlDataReader2[0]);
										this.Estacion1 = Conversions.ToString(sqlDataReader2[1]);
									}
									text7 = "Select a , c , d ,e  from H";
									sqlDataReader2 = (SqlDataReader)sqlQuery_Conn.execReader_conn(text7);
									bool hasRows66 = sqlDataReader2.HasRows;
									if (hasRows66)
									{
										while (sqlDataReader2.Read())
										{
											string text50 = Tools.Desencriptar(sqlDataReader2[0].ToString().Trim());
											double num46 = Conversions.ToDouble(Tools.Desencriptar(sqlDataReader2[1].ToString().Trim()));
											double num47 = Conversions.ToDouble(Tools.Desencriptar(sqlDataReader2[2].ToString().Trim()));
											double num48 = Conversions.ToDouble(Tools.Desencriptar(sqlDataReader2[3].ToString().Trim()));
											double num49 = num46 - num47;
											text7 = "SELECT impuesto1 from productosdetalle where idproducto='" + text50.ToString() + "'";
											sqlDataReader2 = (SqlDataReader)sqlQuery5.execReader(text7);
											bool flag369 = sqlDataReader2.Read();
											if (flag369)
											{
												double num50 = Conversions.ToDouble(sqlDataReader2[0]);
												double num51 = num46 - num47 / 100.0 * num50;
												text7 = string.Concat(new string[]
												{
													"insert into cheqdetf (\r\n                                Foliodet,\r\n                                movimiento,\r\n                                comanda,\r\n                                cantidad,\r\n                                idproducto,\r\n                                descuento,\r\n                                precio,\r\n                                impuesto1,\r\n                                impuesto2,\r\n                                impuesto3,\r\n                                preciosinimpuestos,\r\n                                tiempo,\r\n                                hora,\r\n                                modificador,\r\n                                mitad,\r\n                                comentario,\r\n                                idestacion,\r\n                                usuariodescuento,\r\n                                comentariodescuento,\r\n                                idtipodescuento,\r\n                                horaproduccion,\r\n                                idproductocompuesto,\r\n                                productocompuestoprincipal,\r\n                                preciocatalogo,\r\n                                marcar,\r\n                                idmeseroproducto,\r\n                                prioridadproduccion,\r\n                                estatuspatin,\r\n                                idcortesia,\r\n                                numerotarjeta,\r\n                                estadomonitor,\r\n                                llavemovto,\r\n                                horameserofinalizado,\r\n                                meserofinalizado,\r\n                                sistema_envio,\r\n                                idturno_cierre,\r\n                                procesado,\r\n                                promovolumen,\r\n                                iddispositivo,\r\n                                productsyncidsr,\r\n                                subtotalsrx,\r\n                                totalsrx,\r\n                                idlistaprecio,\r\n                                tipocambio,\r\n                                idmovtobillar,\r\n                                impuestoimporte3,\r\n                                estrateca_DiscountCode,\r\n                                estrateca_DiscountID,\r\n                                estrateca_DiscountAmount)\r\n\r\n\r\n                                Values(\r\n                                '",
													text46.ToString(),
													"',\r\n                                '1',\r\n                                '',\r\n                                '1',\r\n                                '",
													text50.ToString(),
													"',\r\n                                '0',\r\n                                '",
													num46.ToString("N2"),
													"',\r\n                                '",
													num50.ToString("N2"),
													"',\r\n                                '0.00',\r\n                                '0.00',\r\n                                '",
													num47.ToString("N2"),
													"',\r\n                                '',\r\n                                '",
													dateTime4.ToString(Tools.strFormatoFechaLargo),
													"',\r\n                                '0',\r\n                                '0',\r\n                                '',\r\n                                '",
													this.estacion.ToString(),
													"',\r\n                                '',\r\n                                '',\r\n                                '',\r\n                                NULL,\r\n                                '',\r\n                                '0',\r\n                                '",
													num47.ToString("N2"),
													"',\r\n                                        '0',\r\n                                '",
													this.idmesero.ToString(),
													"',\r\n                                        NULL,\r\n                                '0',\r\n                                        '',\r\n                                        '',\r\n                                        '0',\r\n                                        NULL,\r\n                                NULL,\r\n                                NULL,\r\n                                '1',\r\n                                '",
													this.idTurnoTicket.ToString(),
													"',\r\n                                        '1',\r\n                                        '0',\r\n                                        '-1',\r\n                                        '-1',\r\n                                        '-1.00000',\r\n                                        '-1.00000',\r\n                                        NULL,\r\n                                NULL,\r\n                                '0',\r\n                                        '0.00',\r\n                                        '',\r\n                                        '',\r\n                                        '0.00')"
												});
												sqlQuery5.execQuery(text7);
												bool flag370 = Operators.CompareString(text, "Todas", false) == 0;
												if (flag370)
												{
													bool flag371 = num2 == 100.0;
													if (flag371)
													{
														text7 = "UPDATE Chequesf set descuentoimporte='0.00' ,totalalimentos='0.00', totalalimentossindescuentos='0.00', totalsindescuento='0.00',subtotalcondescuento='0.00' , subtotal='0.00', totalbebidas='0.00' ,  totalbebidassindescuentos='0.00' , totalotrossindescuentos='0.00' , totaldescuentoalimentos= '0.00' , totaldescuentobebidas='0.00' , totaldescuentootros='0.00' , totaldescuentos='0.00' , totaldescuentoycortesia='0.00' Where folio='" + text46 + "'";
														sqlQuery5.execQuery(text7);
														text7 = "SELECT Cantidad , Descuento , PreciosinImpuestos FROM Cheqdetf Where foliodet='" + text46 + "' ";
														sqlDataReader2 = (SqlDataReader)sqlQuery5.execReader(text7);
														bool hasRows67 = sqlDataReader2.HasRows;
														if (hasRows67)
														{
															while (sqlDataReader2.Read())
															{
																double num52 = Conversions.ToDouble(sqlDataReader2[0]);
																double num53 = Conversions.ToDouble(sqlDataReader2[1]);
																double num12 = Conversions.ToDouble(sqlDataReader2[2]);
																double num54 = num52 * num12 / 100.0 * num2;
																text7 = string.Concat(new string[]
																{
																	"UPDATE Chequesf set DescuentoImporte = DescuentoImporte + '",
																	num54.ToString("N2"),
																	"'  , totaldescuentoycortesia = totaldescuentoycortesia + '",
																	num54.ToString("N2"),
																	"' Where folio='",
																	text46,
																	"'"
																});
																sqlQuery5.execQuery(text7);
															}
															sqlDataReader2.Close();
														}
														text7 = "select ISNULL(sum(preciosinimpuestos*cantidad),0)  from cheqdetf A \r\n                                            Inner Join Productos B on B.idproducto = a.idproducto\r\n                                            Inner join grupos C on C.idgrupo = b.idgrupo\r\n                                            Inner Join gruposiclasificacion D on D.clasificacionventa = c.clasificacion \r\n                                            WHERE\r\n                                            a.foliodet='" + text46 + "' and d.clasificacionventa=1";
														sqlDataReader2 = (SqlDataReader)sqlQuery5.execReader(text7);
														bool hasRows68 = sqlDataReader2.HasRows;
														if (hasRows68)
														{
															while (sqlDataReader2.Read())
															{
																double num14 = Conversions.ToDouble(sqlDataReader2[0]);
																text7 = string.Concat(new string[]
																{
																	"Update Chequesf set  totalbebidassindescuentos='",
																	num14.ToString("N2"),
																	"' , totalsindescuento = totalsindescuento + '",
																	num14.ToString("N2"),
																	"' , subtotal= subtotal + '",
																	num14.ToString("N2"),
																	"' where folio='",
																	text46,
																	"'"
																});
																sqlQuery5.execQuery(text7);
															}
															sqlDataReader2.Close();
														}
														text7 = "select ISNULL(sum(preciosinimpuestos*cantidad),0)   from cheqdetf A \r\n                                                        Inner Join Productos B on B.idproducto = a.idproducto\r\n                                                        Inner join grupos C on C.idgrupo = b.idgrupo\r\n                                                        Inner Join gruposiclasificacion D on D.clasificacionventa = c.clasificacion \r\n                                                        WHERE\r\n                                                        a.foliodet='" + text46 + "' and d.clasificacionventa=2";
														sqlDataReader2 = (SqlDataReader)sqlQuery5.execReader(text7);
														bool hasRows69 = sqlDataReader2.HasRows;
														if (hasRows69)
														{
															while (sqlDataReader2.Read())
															{
																double num15 = Conversions.ToDouble(sqlDataReader2[0]);
																text7 = string.Concat(new string[]
																{
																	"Update Chequesf set  totalalimentossindescuentos='",
																	num15.ToString("N2"),
																	"' , totalsindescuento= totalsindescuento + '",
																	num15.ToString("N2"),
																	"' , subtotal= subtotal + '",
																	num15.ToString("N2"),
																	"' where folio='",
																	text46,
																	"'"
																});
																sqlQuery5.execQuery(text7);
															}
															sqlDataReader2.Close();
														}
														text7 = "select ISNULL(sum(preciosinimpuestos*cantidad),0)  from cheqdetf A \r\n                                                        Inner Join Productos B on B.idproducto = a.idproducto\r\n                                                        Inner join grupos C on C.idgrupo = b.idgrupo\r\n                                                        Inner Join gruposiclasificacion D on D.clasificacionventa = c.clasificacion \r\n                                                        WHERE\r\n                                                        a.foliodet='" + text46 + "' and d.clasificacionventa=3";
														sqlDataReader2 = (SqlDataReader)sqlQuery5.execReader(text7);
														bool hasRows70 = sqlDataReader2.HasRows;
														if (hasRows70)
														{
															while (sqlDataReader2.Read())
															{
																double num16 = Conversions.ToDouble(sqlDataReader2[0]);
																text7 = string.Concat(new string[]
																{
																	"Update Chequesf set  totalotrossindescuentos='",
																	num16.ToString("N2"),
																	"' ,totalsindescuento= totalsindescuento +'",
																	num16.ToString("N2"),
																	"' , subtotal= subtotal + '",
																	num16.ToString("N2"),
																	"'  where folio='",
																	text46,
																	"'"
																});
																sqlQuery5.execQuery(text7);
															}
														}
														sqlDataReader2.Close();
													}
													bool flag372 = (num2 >= 0.0) & (num2 < 100.0);
													if (flag372)
													{
														text7 = "UPDATE Chequesf set descuentoimporte='0.00' ,totalalimentos='0.00', totalalimentossindescuentos='0.00', totalsindescuento='0.00',subtotalcondescuento='0.00' , subtotal='0.00', totalbebidas='0.00' ,  totalbebidassindescuentos='0.00' , totalotrossindescuentos='0.00' , totaldescuentoalimentos= '0.00' , totaldescuentobebidas='0.00' , totaldescuentootros='0.00' , totaldescuentos='0.00' , totaldescuentoycortesia='0.00' Where folio='" + text46 + "'";
														sqlQuery5.execQuery(text7);
														text7 = "SELECT Cantidad , Descuento , PreciosinImpuestos FROM Cheqdetf Where foliodet='" + text46 + "' and descuento > 0 ";
														sqlDataReader2 = (SqlDataReader)sqlQuery5.execReader(text7);
														bool hasRows71 = sqlDataReader2.HasRows;
														if (hasRows71)
														{
															while (sqlDataReader2.Read())
															{
																double num52 = Conversions.ToDouble(sqlDataReader2[0]);
																double num53 = Conversions.ToDouble(sqlDataReader2[1]);
																double num12 = Conversions.ToDouble(sqlDataReader2[2]);
																text7 = string.Concat(new string[]
																{
																	"Update Chequesf set  totaldescuentoycortesia= totaldescuentoycortesia +'",
																	(num52 * num12 / 100.0 * num53).ToString("N2"),
																	"'  where folio='",
																	text46,
																	"'"
																});
																sqlQuery5.execQuery(text7);
															}
															sqlDataReader2.Close();
														}
														text7 = "select ISNULL(sum(preciosinimpuestos*cantidad),0)  from cheqdetf A \r\n                                            Inner Join Productos B on B.idproducto = a.idproducto\r\n                                            Inner join grupos C on C.idgrupo = b.idgrupo\r\n                                            Inner Join gruposiclasificacion D on D.clasificacionventa = c.clasificacion \r\n                                            WHERE\r\n                                            a.foliodet='" + text46 + "' and d.clasificacionventa=1";
														sqlDataReader2 = (SqlDataReader)sqlQuery5.execReader(text7);
														bool hasRows72 = sqlDataReader2.HasRows;
														if (hasRows72)
														{
															while (sqlDataReader2.Read())
															{
																text7 = string.Concat(new string[]
																{
																	"Update Chequesf set  totalbebidassindescuentos= totalbebidassindescuentos +'",
																	Conversions.ToDouble(sqlDataReader2[0]).ToString("N2"),
																	"' where folio='",
																	text46,
																	"'"
																});
																sqlQuery5.execQuery(text7);
															}
															sqlDataReader2.Close();
														}
														text7 = "select a.Cantidad , a.Descuento , a.PreciosinImpuestos from cheqdetf A \r\n                                            Inner Join Productos B on B.idproducto = a.idproducto\r\n                                            Inner join grupos C on C.idgrupo = b.idgrupo\r\n                                            Inner Join gruposiclasificacion D on D.clasificacionventa = c.clasificacion \r\n                                            WHERE\r\n                                            a.foliodet='" + text46 + "' and d.clasificacionventa=1";
														sqlDataReader2 = (SqlDataReader)sqlQuery5.execReader(text7);
														bool hasRows73 = sqlDataReader2.HasRows;
														if (hasRows73)
														{
															while (sqlDataReader2.Read())
															{
																double num52 = Conversions.ToDouble(sqlDataReader2[0]);
																double num53 = Conversions.ToDouble(sqlDataReader2[1]);
																double num12 = Conversions.ToDouble(sqlDataReader2[2]);
																double num17 = Conversions.ToDouble((num52 * num12 - num52 * num12 / 100.0 * num53).ToString("n2"));
																text7 = string.Concat(new string[]
																{
																	"Update Chequesf set  totalbebidas= totalbebidas +'",
																	num17.ToString("N2"),
																	"' ,subtotal= subtotal + '",
																	num17.ToString("N2"),
																	"' , subtotalcondescuento = subtotalcondescuento +  '",
																	num17.ToString("N2"),
																	"' , TotalSinDescuento=TotalSinDescuento + '",
																	num17.ToString("N2"),
																	"'    where folio='",
																	text46,
																	"'"
																});
																sqlQuery5.execQuery(text7);
															}
															sqlDataReader2.Close();
														}
														text7 = "select ISNULL(sum(preciosinimpuestos*cantidad),0)   from cheqdetf A \r\n                                                        Inner Join Productos B on B.idproducto = a.idproducto\r\n                                                        Inner join grupos C on C.idgrupo = b.idgrupo\r\n                                                        Inner Join gruposiclasificacion D on D.clasificacionventa = c.clasificacion \r\n                                                        WHERE\r\n                                                        a.foliodet='" + text46 + "' and d.clasificacionventa=2";
														sqlDataReader2 = (SqlDataReader)sqlQuery5.execReader(text7);
														bool hasRows74 = sqlDataReader2.HasRows;
														if (hasRows74)
														{
															while (sqlDataReader2.Read())
															{
																text7 = string.Concat(new string[]
																{
																	"Update Chequesf set  totalalimentossindescuentos= totalalimentossindescuentos+ '",
																	Conversions.ToDouble(sqlDataReader2[0]).ToString("N2"),
																	"' where folio='",
																	text46,
																	"'"
																});
																sqlQuery5.execQuery(text7);
															}
															sqlDataReader2.Close();
														}
														text7 = "select a.Cantidad , a.Descuento , a.PreciosinImpuestos from cheqdetf A \r\n                                            Inner Join Productos B on B.idproducto = a.idproducto\r\n                                            Inner join grupos C on C.idgrupo = b.idgrupo\r\n                                            Inner Join gruposiclasificacion D on D.clasificacionventa = c.clasificacion \r\n                                            WHERE\r\n                                            a.foliodet='" + text46 + "' and d.clasificacionventa=2";
														sqlDataReader2 = (SqlDataReader)sqlQuery5.execReader(text7);
														bool hasRows75 = sqlDataReader2.HasRows;
														if (hasRows75)
														{
															while (sqlDataReader2.Read())
															{
																double num52 = Conversions.ToDouble(sqlDataReader2[0]);
																double num53 = Conversions.ToDouble(sqlDataReader2[1]);
																double num12 = Conversions.ToDouble(sqlDataReader2[2]);
																double num18 = Conversions.ToDouble((num52 * num12 - num52 * num12 / 100.0 * num53).ToString("n2"));
																text7 = string.Concat(new string[]
																{
																	"Update Chequesf set  totalalimentos= totalalimentos + '",
																	num18.ToString("N2"),
																	"' , subtotal= subtotal + '",
																	num18.ToString("N2"),
																	"' , subtotalcondescuento = subtotalcondescuento +  '",
																	num18.ToString("N2"),
																	"' ,  TotalSinDescuento=TotalSinDescuento + '",
																	num18.ToString("N2"),
																	"'  where folio='",
																	text46,
																	"'"
																});
																sqlQuery5.execQuery(text7);
															}
															sqlDataReader2.Close();
														}
														text7 = "select ISNULL(sum(preciosinimpuestos*cantidad),0)  from cheqdetf A \r\n                                                        Inner Join Productos B on B.idproducto = a.idproducto\r\n                                                        Inner join grupos C on C.idgrupo = b.idgrupo\r\n                                                        Inner Join gruposiclasificacion D on D.clasificacionventa = c.clasificacion \r\n                                                        WHERE\r\n                                                        a.foliodet='" + text46 + "' and d.clasificacionventa=3";
														sqlDataReader2 = (SqlDataReader)sqlQuery5.execReader(text7);
														bool hasRows76 = sqlDataReader2.HasRows;
														if (hasRows76)
														{
															while (sqlDataReader2.Read())
															{
																text7 = string.Concat(new string[]
																{
																	"Update Chequesf set  totalotrossindescuentos='",
																	Conversions.ToDouble(sqlDataReader2[0]).ToString("N2"),
																	"' where folio='",
																	text46,
																	"'"
																});
																sqlQuery5.execQuery(text7);
															}
															sqlDataReader2.Close();
														}
														text7 = "select a.Cantidad , a.Descuento , a.PreciosinImpuestos from cheqdetf A \r\n                                            Inner Join Productos B on B.idproducto = a.idproducto\r\n                                            Inner join grupos C on C.idgrupo = b.idgrupo\r\n                                            Inner Join gruposiclasificacion D on D.clasificacionventa = c.clasificacion \r\n                                            WHERE\r\n                                            a.foliodet='" + text46 + "' and d.clasificacionventa=3";
														sqlDataReader2 = (SqlDataReader)sqlQuery5.execReader(text7);
														bool hasRows77 = sqlDataReader2.HasRows;
														if (hasRows77)
														{
															while (sqlDataReader2.Read())
															{
																double num52 = Conversions.ToDouble(sqlDataReader2[0]);
																double num53 = Conversions.ToDouble(sqlDataReader2[1]);
																double num12 = Conversions.ToDouble(sqlDataReader2[2]);
																double num19 = Conversions.ToDouble((num52 * num12 - num52 * num12 / 100.0 * num53).ToString("n2"));
																text7 = string.Concat(new string[]
																{
																	"Update Chequesf set  totalotros= totalotros +'",
																	num19.ToString("N2"),
																	"' ,  subtotal= subtotal + '",
																	num19.ToString("N2"),
																	"' , subtotalcondescuento = subtotalcondescuento +  '",
																	num19.ToString("N2"),
																	"' , TotalSinDescuento=TotalSinDescuento + '",
																	num19.ToString("N2"),
																	"'   where folio='",
																	text46,
																	"'"
																});
																sqlQuery5.execQuery(text7);
															}
														}
														bool flag373 = (num2 > 0.0) & (num2 < 100.0);
														if (flag373)
														{
															text7 = "Select Subtotal from Chequesf where folio='" + text46 + "'";
															sqlDataReader2 = (SqlDataReader)sqlQuery5.execReader(text7);
															bool flag374 = sqlDataReader2.Read();
															if (flag374)
															{
																double num55 = Conversions.ToDouble(sqlDataReader2[0]);
																num55 = num55 / 100.0 * num2;
																double num56 = Conversions.ToDouble(sqlDataReader2[0]);
																text7 = string.Concat(new string[]
																{
																	"Update Chequesf set  subtotalcondescuento ='",
																	(num56 - num56 / 100.0 * num2).ToString("N2"),
																	"' , DescuentoImporte = DescuentoImporte + '",
																	num55.ToString("N2"),
																	"' ,totaldescuentos = totaldescuentos + '",
																	num55.ToString("N2"),
																	"' , totaldescuentoycortesia = totaldescuentoycortesia + '",
																	num55.ToString("N2"),
																	"'  where Folio = '",
																	text46,
																	"'  "
																});
																sqlQuery5.execQuery(text7);
															}
															sqlDataReader2.Close();
															text7 = "select a.Cantidad , a.Descuento , a.PreciosinImpuestos from cheqdetf A \r\n                                            Inner Join Productos B on B.idproducto = a.idproducto\r\n                                            Inner join grupos C on C.idgrupo = b.idgrupo\r\n                                            Inner Join gruposiclasificacion D on D.clasificacionventa = c.clasificacion \r\n                                            WHERE\r\n                                            a.foliodet='" + text46 + "' and d.clasificacionventa=1";
															sqlDataReader2 = (SqlDataReader)sqlQuery5.execReader(text7);
															bool hasRows78 = sqlDataReader2.HasRows;
															if (hasRows78)
															{
																while (sqlDataReader2.Read())
																{
																	double num52 = Conversions.ToDouble(sqlDataReader2[0]);
																	double num53 = Conversions.ToDouble(sqlDataReader2[1]);
																	double num12 = Conversions.ToDouble(sqlDataReader2[2]);
																	double num57 = num52 * num12 / 100.0 * num53;
																	double num17 = num52 * num12 - num52 * num12 / 100.0 * num53;
																	text7 = string.Concat(new string[]
																	{
																		"Update Chequesf set  totaldescuentobebidas= totaldescuentobebidas +'",
																		Conversions.ToDouble((num17 - num17 / 100.0 * num2).ToString("n2")).ToString("N2"),
																		"' where folio='",
																		text46,
																		"'"
																	});
																	sqlQuery5.execQuery(text7);
																}
															}
															text7 = "select a.Cantidad , a.Descuento , a.PreciosinImpuestos from cheqdetf A \r\n                                            Inner Join Productos B on B.idproducto = a.idproducto\r\n                                            Inner join grupos C on C.idgrupo = b.idgrupo\r\n                                            Inner Join gruposiclasificacion D on D.clasificacionventa = c.clasificacion \r\n                                            WHERE\r\n                                            a.foliodet='" + text46 + "' and d.clasificacionventa=2";
															sqlDataReader2 = (SqlDataReader)sqlQuery5.execReader(text7);
															bool hasRows79 = sqlDataReader2.HasRows;
															if (hasRows79)
															{
																while (sqlDataReader2.Read())
																{
																	double num52 = Conversions.ToDouble(sqlDataReader2[0]);
																	double num53 = Conversions.ToDouble(sqlDataReader2[1]);
																	double num12 = Conversions.ToDouble(sqlDataReader2[2]);
																	double num57 = num52 * num12 / 100.0 * num53;
																	double num18 = num52 * num12 - num52 * num12 / 100.0 * num53;
																	text7 = string.Concat(new string[]
																	{
																		"Update Chequesf set  totaldescuentoalimentos= totaldescuentoalimentos +'",
																		Conversions.ToDouble((num18 - num18 / 100.0 * num2).ToString("n2")).ToString("N2"),
																		"'  where folio='",
																		text46,
																		"'"
																	});
																	sqlQuery5.execQuery(text7);
																}
															}
															text7 = "select a.Cantidad , a.Descuento , a.PreciosinImpuestos from cheqdetf A \r\n                                            Inner Join Productos B on B.idproducto = a.idproducto\r\n                                            Inner join grupos C on C.idgrupo = b.idgrupo\r\n                                            Inner Join gruposiclasificacion D on D.clasificacionventa = c.clasificacion \r\n                                            WHERE\r\n                                            a.foliodet='" + text46 + "' and d.clasificacionventa=3";
															sqlDataReader2 = (SqlDataReader)sqlQuery5.execReader(text7);
															bool hasRows80 = sqlDataReader2.HasRows;
															if (hasRows80)
															{
																while (sqlDataReader2.Read())
																{
																	double num52 = Conversions.ToDouble(sqlDataReader2[0]);
																	double num53 = Conversions.ToDouble(sqlDataReader2[1]);
																	double num12 = Conversions.ToDouble(sqlDataReader2[2]);
																	double num57 = num52 * num12 / 100.0 * num53;
																	double num19 = num52 * num12 - num52 * num12 / 100.0 * num53;
																	text7 = string.Concat(new string[]
																	{
																		"Update Chequesf set  totaldescuentootros= totaldescuentootros +'",
																		Conversions.ToDouble((num19 - num19 / 100.0 * num2).ToString("n2")).ToString("N2"),
																		"' where folio='",
																		text46,
																		"'"
																	});
																	sqlQuery5.execQuery(text7);
																}
															}
														}
													}
													sqlDataReader2.Close();
												}
												bool flag375 = Operators.CompareString(text, "Todas", false) != 0;
												if (flag375)
												{
													bool flag376 = num2 == 100.0;
													if (flag376)
													{
														text7 = "UPDATE Chequesf set descuentoimporte='0.00' ,totalalimentos='0.00', totalalimentossindescuentos='0.00', totalsindescuento='0.00',subtotalcondescuento='0.00' , subtotal='0.00', totalbebidas='0.00' ,  totalbebidassindescuentos='0.00' , totalotrossindescuentos='0.00' , totaldescuentoalimentos= '0.00' , totaldescuentobebidas='0.00' , totaldescuentootros='0.00' , totaldescuentos='0.00' , totaldescuentoycortesia='0.00' Where folio='" + text46 + "'";
														sqlQuery5.execQuery(text7);
														text7 = "SELECT Cantidad , Descuento , PreciosinImpuestos FROM Cheqdetf Where foliodet='" + text46 + "' ";
														sqlDataReader2 = (SqlDataReader)sqlQuery5.execReader(text7);
														bool hasRows81 = sqlDataReader2.HasRows;
														if (hasRows81)
														{
															while (sqlDataReader2.Read())
															{
																double num52 = Conversions.ToDouble(sqlDataReader2[0]);
																double num53 = Conversions.ToDouble(sqlDataReader2[1]);
																double num12 = Conversions.ToDouble(sqlDataReader2[2]);
																double num54 = num52 * num12 / 100.0 * num2;
																text7 = string.Concat(new string[]
																{
																	"UPDATE Chequesf set DescuentoImporte = DescuentoImporte + '",
																	num54.ToString("N2"),
																	"'  , totaldescuentoycortesia = totaldescuentoycortesia + '",
																	num54.ToString("N2"),
																	"' Where folio='",
																	text46,
																	"' and seriefolio='",
																	text,
																	"'"
																});
																sqlQuery5.execQuery(text7);
															}
															sqlDataReader2.Close();
														}
														text7 = "select ISNULL(sum(preciosinimpuestos*cantidad),0)  from cheqdetf A \r\n                                            Inner Join Productos B on B.idproducto = a.idproducto\r\n                                            Inner join grupos C on C.idgrupo = b.idgrupo\r\n                                            Inner Join gruposiclasificacion D on D.clasificacionventa = c.clasificacion \r\n                                            WHERE\r\n                                            a.foliodet='" + text46 + "' and d.clasificacionventa=1";
														sqlDataReader2 = (SqlDataReader)sqlQuery5.execReader(text7);
														bool hasRows82 = sqlDataReader2.HasRows;
														if (hasRows82)
														{
															while (sqlDataReader2.Read())
															{
																double num14 = Conversions.ToDouble(sqlDataReader2[0]);
																text7 = string.Concat(new string[]
																{
																	"Update Chequesf set  totalbebidassindescuentos='",
																	num14.ToString("N2"),
																	"' , totalsindescuento = totalsindescuento + '",
																	num14.ToString("N2"),
																	"' , subtotal= subtotal + '",
																	num14.ToString("N2"),
																	"' where folio='",
																	text46,
																	"' and seriefolio='",
																	text,
																	"'"
																});
																sqlQuery5.execQuery(text7);
															}
															sqlDataReader2.Close();
														}
														text7 = "select ISNULL(sum(preciosinimpuestos*cantidad),0)   from cheqdetf A \r\n                                                        Inner Join Productos B on B.idproducto = a.idproducto\r\n                                                        Inner join grupos C on C.idgrupo = b.idgrupo\r\n                                                        Inner Join gruposiclasificacion D on D.clasificacionventa = c.clasificacion \r\n                                                        WHERE\r\n                                                        a.foliodet='" + text46 + "' and d.clasificacionventa=2";
														sqlDataReader2 = (SqlDataReader)sqlQuery5.execReader(text7);
														bool hasRows83 = sqlDataReader2.HasRows;
														if (hasRows83)
														{
															while (sqlDataReader2.Read())
															{
																double num15 = Conversions.ToDouble(sqlDataReader2[0]);
																text7 = string.Concat(new string[]
																{
																	"Update Chequesf set  totalalimentossindescuentos='",
																	num15.ToString("N2"),
																	"' , totalsindescuento= totalsindescuento + '",
																	num15.ToString("N2"),
																	"' , subtotal= subtotal + '",
																	num15.ToString("N2"),
																	"' where folio='",
																	text46,
																	"' and seriefolio='",
																	text,
																	"'"
																});
																sqlQuery5.execQuery(text7);
															}
															sqlDataReader2.Close();
														}
														text7 = "select ISNULL(sum(preciosinimpuestos*cantidad),0)  from cheqdetf A \r\n                                                        Inner Join Productos B on B.idproducto = a.idproducto\r\n                                                        Inner join grupos C on C.idgrupo = b.idgrupo\r\n                                                        Inner Join gruposiclasificacion D on D.clasificacionventa = c.clasificacion \r\n                                                        WHERE\r\n                                                        a.foliodet='" + text46 + "' and d.clasificacionventa=3";
														sqlDataReader2 = (SqlDataReader)sqlQuery5.execReader(text7);
														bool hasRows84 = sqlDataReader2.HasRows;
														if (hasRows84)
														{
															while (sqlDataReader2.Read())
															{
																double num16 = Conversions.ToDouble(sqlDataReader2[0]);
																text7 = string.Concat(new string[]
																{
																	"Update Chequesf set  totalotrossindescuentos='",
																	num16.ToString("N2"),
																	"' ,totalsindescuento= totalsindescuento +'",
																	num16.ToString("N2"),
																	"' , subtotal= subtotal + '",
																	num16.ToString("N2"),
																	"'  where folio='",
																	text46,
																	"' and seriefolio='",
																	text,
																	"'"
																});
																sqlQuery5.execQuery(text7);
															}
														}
														sqlDataReader2.Close();
													}
													bool flag377 = (num2 >= 0.0) & (num2 < 100.0);
													if (flag377)
													{
														text7 = "UPDATE Chequesf set descuentoimporte='0.00' ,totalalimentos='0.00', totalalimentossindescuentos='0.00', totalsindescuento='0.00',subtotalcondescuento='0.00' , subtotal='0.00', totalbebidas='0.00' ,  totalbebidassindescuentos='0.00' , totalotrossindescuentos='0.00' , totaldescuentoalimentos= '0.00' , totaldescuentobebidas='0.00' , totaldescuentootros='0.00' , totaldescuentos='0.00' , totaldescuentoycortesia='0.00' Where folio='" + text46 + "'";
														sqlQuery5.execQuery(text7);
														text7 = "SELECT Cantidad , Descuento , PreciosinImpuestos FROM Cheqdetf Where foliodet='" + text46 + "' and descuento > 0 ";
														sqlDataReader2 = (SqlDataReader)sqlQuery5.execReader(text7);
														bool hasRows85 = sqlDataReader2.HasRows;
														if (hasRows85)
														{
															while (sqlDataReader2.Read())
															{
																double num52 = Conversions.ToDouble(sqlDataReader2[0]);
																double num53 = Conversions.ToDouble(sqlDataReader2[1]);
																double num12 = Conversions.ToDouble(sqlDataReader2[2]);
																text7 = string.Concat(new string[]
																{
																	"Update Chequesf set  totaldescuentoycortesia= totaldescuentoycortesia +'",
																	(num52 * num12 / 100.0 * num53).ToString("N2"),
																	"'  where folio='",
																	text46,
																	"'"
																});
																sqlQuery5.execQuery(text7);
															}
															sqlDataReader2.Close();
														}
														text7 = "select ISNULL(sum(preciosinimpuestos*cantidad),0)  from cheqdetf A \r\n                                            Inner Join Productos B on B.idproducto = a.idproducto\r\n                                            Inner join grupos C on C.idgrupo = b.idgrupo\r\n                                            Inner Join gruposiclasificacion D on D.clasificacionventa = c.clasificacion \r\n                                            WHERE\r\n                                            a.foliodet='" + text46 + "' and d.clasificacionventa=1";
														sqlDataReader2 = (SqlDataReader)sqlQuery5.execReader(text7);
														bool hasRows86 = sqlDataReader2.HasRows;
														if (hasRows86)
														{
															while (sqlDataReader2.Read())
															{
																text7 = string.Concat(new string[]
																{
																	"Update Chequesf set  totalbebidassindescuentos= totalbebidassindescuentos +'",
																	Conversions.ToDouble(sqlDataReader2[0]).ToString("N2"),
																	"' where folio='",
																	text46,
																	"'"
																});
																sqlQuery5.execQuery(text7);
															}
															sqlDataReader2.Close();
														}
														text7 = "select a.Cantidad , a.Descuento , a.PreciosinImpuestos from cheqdetf A \r\n                                            Inner Join Productos B on B.idproducto = a.idproducto\r\n                                            Inner join grupos C on C.idgrupo = b.idgrupo\r\n                                            Inner Join gruposiclasificacion D on D.clasificacionventa = c.clasificacion \r\n                                            WHERE\r\n                                            a.foliodet='" + text46 + "' and d.clasificacionventa=1";
														sqlDataReader2 = (SqlDataReader)sqlQuery5.execReader(text7);
														bool hasRows87 = sqlDataReader2.HasRows;
														if (hasRows87)
														{
															while (sqlDataReader2.Read())
															{
																double num52 = Conversions.ToDouble(sqlDataReader2[0]);
																double num53 = Conversions.ToDouble(sqlDataReader2[1]);
																double num12 = Conversions.ToDouble(sqlDataReader2[2]);
																double num17 = Conversions.ToDouble((num52 * num12 - num52 * num12 / 100.0 * num53).ToString("n2"));
																text7 = string.Concat(new string[]
																{
																	"Update Chequesf set  totalbebidas= totalbebidas +'",
																	num17.ToString("N2"),
																	"' ,subtotal= subtotal + '",
																	num17.ToString("N2"),
																	"' , subtotalcondescuento = subtotalcondescuento +  '",
																	num17.ToString("N2"),
																	"' , TotalSinDescuento=TotalSinDescuento + '",
																	num17.ToString("N2"),
																	"'    where folio='",
																	text46,
																	"' and seriefolio='",
																	text,
																	"'"
																});
																sqlQuery5.execQuery(text7);
															}
															sqlDataReader2.Close();
														}
														text7 = "select ISNULL(sum(preciosinimpuestos*cantidad),0)   from cheqdetf A \r\n                                                        Inner Join Productos B on B.idproducto = a.idproducto\r\n                                                        Inner join grupos C on C.idgrupo = b.idgrupo\r\n                                                        Inner Join gruposiclasificacion D on D.clasificacionventa = c.clasificacion \r\n                                                        WHERE\r\n                                                        a.foliodet='" + text46 + "' and d.clasificacionventa=2";
														sqlDataReader2 = (SqlDataReader)sqlQuery5.execReader(text7);
														bool hasRows88 = sqlDataReader2.HasRows;
														if (hasRows88)
														{
															while (sqlDataReader2.Read())
															{
																text7 = string.Concat(new string[]
																{
																	"Update Chequesf set  totalalimentossindescuentos= totalalimentossindescuentos+ '",
																	Conversions.ToDouble(sqlDataReader2[0]).ToString("N2"),
																	"' where folio='",
																	text46,
																	"'"
																});
																sqlQuery5.execQuery(text7);
															}
															sqlDataReader2.Close();
														}
														text7 = "select a.Cantidad , a.Descuento , a.PreciosinImpuestos from cheqdetf A \r\n                                            Inner Join Productos B on B.idproducto = a.idproducto\r\n                                            Inner join grupos C on C.idgrupo = b.idgrupo\r\n                                            Inner Join gruposiclasificacion D on D.clasificacionventa = c.clasificacion \r\n                                            WHERE\r\n                                            a.foliodet='" + text46 + "' and d.clasificacionventa=2";
														sqlDataReader2 = (SqlDataReader)sqlQuery5.execReader(text7);
														bool hasRows89 = sqlDataReader2.HasRows;
														if (hasRows89)
														{
															while (sqlDataReader2.Read())
															{
																double num52 = Conversions.ToDouble(sqlDataReader2[0]);
																double num53 = Conversions.ToDouble(sqlDataReader2[1]);
																double num12 = Conversions.ToDouble(sqlDataReader2[2]);
																double num18 = Conversions.ToDouble((num52 * num12 - num52 * num12 / 100.0 * num53).ToString("n2"));
																text7 = string.Concat(new string[]
																{
																	"Update Chequesf set  totalalimentos= totalalimentos + '",
																	num18.ToString("N2"),
																	"' , subtotal= subtotal + '",
																	num18.ToString("N2"),
																	"' , subtotalcondescuento = subtotalcondescuento +  '",
																	num18.ToString("N2"),
																	"' ,  TotalSinDescuento=TotalSinDescuento + '",
																	num18.ToString("N2"),
																	"'  where folio='",
																	text46,
																	"' and seriefolio='",
																	text,
																	"'"
																});
																sqlQuery5.execQuery(text7);
															}
															sqlDataReader2.Close();
														}
														text7 = "select ISNULL(sum(preciosinimpuestos*cantidad),0)  from cheqdetf A \r\n                                                        Inner Join Productos B on B.idproducto = a.idproducto\r\n                                                        Inner join grupos C on C.idgrupo = b.idgrupo\r\n                                                        Inner Join gruposiclasificacion D on D.clasificacionventa = c.clasificacion \r\n                                                        WHERE\r\n                                                        a.foliodet='" + text46 + "' and d.clasificacionventa=3";
														sqlDataReader2 = (SqlDataReader)sqlQuery5.execReader(text7);
														bool hasRows90 = sqlDataReader2.HasRows;
														if (hasRows90)
														{
															while (sqlDataReader2.Read())
															{
																text7 = string.Concat(new string[]
																{
																	"Update Chequesf set  totalotrossindescuentos='",
																	Conversions.ToDouble(sqlDataReader2[0]).ToString("N2"),
																	"' where folio='",
																	text46,
																	"'"
																});
																sqlQuery5.execQuery(text7);
															}
															sqlDataReader2.Close();
														}
														text7 = "select a.Cantidad , a.Descuento , a.PreciosinImpuestos from cheqdetf A \r\n                                            Inner Join Productos B on B.idproducto = a.idproducto\r\n                                            Inner join grupos C on C.idgrupo = b.idgrupo\r\n                                            Inner Join gruposiclasificacion D on D.clasificacionventa = c.clasificacion \r\n                                            WHERE\r\n                                            a.foliodet='" + text46 + "' and d.clasificacionventa=3";
														sqlDataReader2 = (SqlDataReader)sqlQuery5.execReader(text7);
														bool hasRows91 = sqlDataReader2.HasRows;
														if (hasRows91)
														{
															while (sqlDataReader2.Read())
															{
																double num52 = Conversions.ToDouble(sqlDataReader2[0]);
																double num53 = Conversions.ToDouble(sqlDataReader2[1]);
																double num12 = Conversions.ToDouble(sqlDataReader2[2]);
																double num19 = Conversions.ToDouble((num52 * num12 - num52 * num12 / 100.0 * num53).ToString("n2"));
																text7 = string.Concat(new string[]
																{
																	"Update Chequesf set  totalotros= totalotros +'",
																	num19.ToString("N2"),
																	"' ,  subtotal= subtotal + '",
																	num19.ToString("N2"),
																	"' , subtotalcondescuento = subtotalcondescuento +  '",
																	num19.ToString("N2"),
																	"' , TotalSinDescuento=TotalSinDescuento + '",
																	num19.ToString("N2"),
																	"'   where folio='",
																	text46,
																	"' and seriefolio='",
																	text,
																	"'"
																});
																sqlQuery5.execQuery(text7);
															}
														}
														bool flag378 = (num2 > 0.0) & (num2 < 100.0);
														if (flag378)
														{
															text7 = "Select Subtotal from Chequesf where folio='" + text46 + "'";
															sqlDataReader2 = (SqlDataReader)sqlQuery5.execReader(text7);
															bool flag379 = sqlDataReader2.Read();
															if (flag379)
															{
																double num58 = Conversions.ToDouble(sqlDataReader2[0]);
																num58 = num58 / 100.0 * num2;
																double num59 = Conversions.ToDouble(sqlDataReader2[0]);
																text7 = string.Concat(new string[]
																{
																	"Update Chequesf set  subtotalcondescuento ='",
																	(num59 - num59 / 100.0 * num2).ToString("N2"),
																	"' , DescuentoImporte = DescuentoImporte + '",
																	num58.ToString("N2"),
																	"' ,totaldescuentos = totaldescuentos + '",
																	num58.ToString("N2"),
																	"' , totaldescuentoycortesia = totaldescuentoycortesia + '",
																	num58.ToString("N2"),
																	"'  where Folio = '",
																	text46,
																	"' and seriefolio='",
																	text,
																	"' "
																});
																sqlQuery5.execQuery(text7);
															}
															sqlDataReader2.Close();
															text7 = "select a.Cantidad , a.Descuento , a.PreciosinImpuestos from cheqdetf A \r\n                                            Inner Join Productos B on B.idproducto = a.idproducto\r\n                                            Inner join grupos C on C.idgrupo = b.idgrupo\r\n                                            Inner Join gruposiclasificacion D on D.clasificacionventa = c.clasificacion \r\n                                            WHERE\r\n                                            a.foliodet='" + text46 + "' and d.clasificacionventa=1";
															sqlDataReader2 = (SqlDataReader)sqlQuery5.execReader(text7);
															bool hasRows92 = sqlDataReader2.HasRows;
															if (hasRows92)
															{
																while (sqlDataReader2.Read())
																{
																	double num52 = Conversions.ToDouble(sqlDataReader2[0]);
																	double num53 = Conversions.ToDouble(sqlDataReader2[1]);
																	double num12 = Conversions.ToDouble(sqlDataReader2[2]);
																	double num60 = num52 * num12 / 100.0 * num53;
																	double num17 = num52 * num12 - num52 * num12 / 100.0 * num53;
																	text7 = string.Concat(new string[]
																	{
																		"Update Chequesf set  totaldescuentobebidas= totaldescuentobebidas +'",
																		Conversions.ToDouble((num17 - num17 / 100.0 * num2).ToString("n2")).ToString("N2"),
																		"' where folio='",
																		text46,
																		"'"
																	});
																	sqlQuery5.execQuery(text7);
																}
															}
															text7 = "select a.Cantidad , a.Descuento , a.PreciosinImpuestos from cheqdetf A \r\n                                            Inner Join Productos B on B.idproducto = a.idproducto\r\n                                            Inner join grupos C on C.idgrupo = b.idgrupo\r\n                                            Inner Join gruposiclasificacion D on D.clasificacionventa = c.clasificacion \r\n                                            WHERE\r\n                                            a.foliodet='" + text46 + "' and d.clasificacionventa=2";
															sqlDataReader2 = (SqlDataReader)sqlQuery5.execReader(text7);
															bool hasRows93 = sqlDataReader2.HasRows;
															if (hasRows93)
															{
																while (sqlDataReader2.Read())
																{
																	double num52 = Conversions.ToDouble(sqlDataReader2[0]);
																	double num53 = Conversions.ToDouble(sqlDataReader2[1]);
																	double num12 = Conversions.ToDouble(sqlDataReader2[2]);
																	double num60 = num52 * num12 / 100.0 * num53;
																	double num18 = num52 * num12 - num52 * num12 / 100.0 * num53;
																	text7 = string.Concat(new string[]
																	{
																		"Update Chequesf set  totaldescuentoalimentos= totaldescuentoalimentos +'",
																		Conversions.ToDouble((num18 - num18 / 100.0 * num2).ToString("n2")).ToString("N2"),
																		"'  where folio='",
																		text46,
																		"' and seriefolio='",
																		text,
																		"'"
																	});
																	sqlQuery5.execQuery(text7);
																}
															}
															text7 = "select a.Cantidad , a.Descuento , a.PreciosinImpuestos from cheqdetf A \r\n                                            Inner Join Productos B on B.idproducto = a.idproducto\r\n                                            Inner join grupos C on C.idgrupo = b.idgrupo\r\n                                            Inner Join gruposiclasificacion D on D.clasificacionventa = c.clasificacion \r\n                                            WHERE\r\n                                            a.foliodet='" + text46 + "' and d.clasificacionventa=3";
															sqlDataReader2 = (SqlDataReader)sqlQuery5.execReader(text7);
															bool hasRows94 = sqlDataReader2.HasRows;
															if (hasRows94)
															{
																while (sqlDataReader2.Read())
																{
																	double num52 = Conversions.ToDouble(sqlDataReader2[0]);
																	double num53 = Conversions.ToDouble(sqlDataReader2[1]);
																	double num12 = Conversions.ToDouble(sqlDataReader2[2]);
																	double num60 = num52 * num12 / 100.0 * num53;
																	double num19 = num52 * num12 - num52 * num12 / 100.0 * num53;
																	text7 = string.Concat(new string[]
																	{
																		"Update Chequesf set  totaldescuentootros= totaldescuentootros +'",
																		Conversions.ToDouble((num19 - num19 / 100.0 * num2).ToString("n2")).ToString("N2"),
																		"' where folio='",
																		text46,
																		"' and seriefolio='",
																		text,
																		"'"
																	});
																	sqlQuery5.execQuery(text7);
																}
															}
														}
													}
													sqlDataReader2.Close();
												}
												text7 = "select ISNULL(sum(preciosinimpuestos*cantidad/100 *impuesto1),0) from cheqdetf where foliodet = '" + text46 + "'";
												sqlDataReader2 = (SqlDataReader)sqlQuery5.execReader(text7);
												bool flag380 = sqlDataReader2.Read();
												double num61 = default(double);
												if (flag380)
												{
													num61 = Conversions.ToDouble(sqlDataReader2[0]);
													num61 -= num61 / 100.0 * num2;
												}
												text7 = "select ISNULL(sum(precio*cantidad-(preciosinimpuestos*cantidad/100*impuesto1)),0) from cheqdetf where foliodet = '" + text46 + "'";
												sqlDataReader2 = (SqlDataReader)sqlQuery5.execReader(text7);
												bool flag381 = sqlDataReader2.Read();
												if (flag381)
												{
													double num12 = Conversions.ToDouble(sqlDataReader2[0]);
													num12 -= num12 / 100.0 * num2;
												}
												try
												{
													bool flag382 = Operators.CompareString(text, "Todas", false) == 0;
													if (flag382)
													{
														text7 = string.Concat(new string[]
														{
															"Update chequesf Set total = '",
															num45.ToString("N2"),
															"'  , totalconpropina = '",
															num45.ToString("N2"),
															"' , TotalConCargo='",
															num45.ToString("N2"),
															"' ,  TotalConPropinaCargo='",
															num45.ToString("N2"),
															"'    where folio = '",
															text46,
															"'"
														});
														sqlQuery5.execQuery(text7);
													}
													bool flag383 = Operators.CompareString(text, "Todas", false) != 0;
													if (flag383)
													{
														text7 = string.Concat(new string[]
														{
															"Update chequesf set total = '",
															num45.ToString("N2"),
															"'  ,totalconpropina = '",
															num45.ToString("N2"),
															"' , TotalConCargo='",
															num45.ToString("N2"),
															"' ,  TotalConPropinaCargo='",
															num45.ToString("N2"),
															"'   where folio = '",
															text46,
															"' and seriefolio = '",
															text,
															"'"
														});
														sqlQuery5.execQuery(text7);
													}
												}
												catch (Exception ex30)
												{
												}
												bool flag384 = Operators.CompareString(text, "Todas", false) == 0;
												if (flag384)
												{
													try
													{
														bool flag385 = num48 == 1.0;
														if (flag385)
														{
															text7 = string.Concat(new string[]
															{
																"Update chequesf Set   totalimpuesto1='",
																num61.ToString("N2"),
																"' ,  totalimpuestod1='",
																num61.ToString("N2"),
																"' where folio = '",
																text46,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
														else
														{
															bool flag386 = num48 == 2.0;
															if (flag386)
															{
																text7 = string.Concat(new string[]
																{
																	"Update chequesf Set  totalimpuesto1='",
																	num61.ToString("N2"),
																	"' ,  totalimpuestod1='",
																	num61.ToString("N2"),
																	"' where folio = '",
																	text46,
																	"'"
																});
																sqlQuery5.execQuery(text7);
															}
															else
															{
																bool flag387 = num48 == 3.0;
																if (flag387)
																{
																	text7 = string.Concat(new string[]
																	{
																		"Update chequesf   totalimpuesto1='",
																		num61.ToString("N2"),
																		"' ,  totalimpuestod1='",
																		num61.ToString("N2"),
																		"' where folio = '",
																		text46,
																		"'"
																	});
																	sqlQuery5.execQuery(text7);
																}
															}
														}
													}
													catch (Exception ex31)
													{
													}
												}
												bool flag388 = Operators.CompareString(text, "Todas", false) != 0;
												if (flag388)
												{
													try
													{
														bool flag389 = num48 == 1.0;
														if (flag389)
														{
															text7 = string.Concat(new string[]
															{
																"Update chequesf Set totalimpuesto1='",
																num61.ToString("N2"),
																"' ,  totalimpuestod1='",
																num61.ToString("N2"),
																"' where folio = '",
																text46,
																"' and seriefolio = '",
																text,
																"'"
															});
															sqlQuery5.execQuery(text7);
														}
														else
														{
															bool flag390 = num48 == 2.0;
															if (flag390)
															{
																text7 = string.Concat(new string[]
																{
																	"Update chequesf Set   totalimpuesto1='",
																	num61.ToString("N2"),
																	"' ,  totalimpuestod1='",
																	num61.ToString("N2"),
																	"' where folio = '",
																	text46,
																	"' and seriefolio = '",
																	text,
																	"'"
																});
																sqlQuery5.execQuery(text7);
															}
															else
															{
																bool flag391 = num48 == 3.0;
																if (flag391)
																{
																	text7 = string.Concat(new string[]
																	{
																		"Update chequesf Set   totalimpuesto1='",
																		num61.ToString("N2"),
																		"' ,  totalimpuestod1='",
																		num61.ToString("N2"),
																		"' where folio = '",
																		text46,
																		"' and seriefolio = '",
																		text,
																		"'"
																	});
																	sqlQuery5.execQuery(text7);
																}
															}
														}
													}
													catch (Exception ex32)
													{
													}
												}
											}
										}
									}
								}
								catch (Exception ex33)
								{
								}
							}
							this.progBar.Value = 60;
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
					text7 = string.Concat(new string[] { "select distinct (idturno) from turnosf where apertura between '", text5, "' and '", text6, "' and cierre is not  null" });
					sqlDataReader2 = (SqlDataReader)sqlQuery5.execReader(text7);
					bool hasRows95 = sqlDataReader2.HasRows;
					if (hasRows95)
					{
						while (sqlDataReader2.Read())
						{
							list3.Add(Conversions.ToString(sqlDataReader2[0]));
						}
						sqlDataReader2.Close();
					}
					text7 = string.Concat(new string[] { "Select count(*) from turnosf where apertura between '", text5, "' and '", text6, "' and cierre is not  null" });
					sqlDataReader2 = (SqlDataReader)sqlQuery5.execReader(text7);
					bool hasRows96 = sqlDataReader2.HasRows;
					if (hasRows96)
					{
						sqlDataReader2.Read();
						int num27 = Conversions.ToInteger(sqlDataReader2[0]);
					}
					sqlDataReader2.Close();
					try
					{
					}
					catch (Exception ex34)
					{
					}
					try
					{
						foreach (string text51 in list3)
						{
							SqlQuery sqlQuery9 = new SqlQuery();
							bool checked4 = this.chkEliminaProp.Checked;
							if (checked4)
							{
								bool flag392 = Operators.CompareString(text, "Todas", false) == 0;
								if (flag392)
								{
									text7 = "update chequesf set propina=0 , propinafoliomovtocaja =0 where idturno='" + text51 + "'";
									sqlQuery5.execQuery(text7);
								}
								bool flag393 = Operators.CompareString(text, "Todas", false) != 0;
								if (flag393)
								{
									text7 = string.Concat(new string[] { "update chequesf set propina=0 , propinafoliomovtocaja =0 where idturno='", text51, "' and seriefolio = '", text, "'" });
									sqlQuery5.execQuery(text7);
								}
							}
							else
							{
								text7 = "Select ISNULL(sum(propina),0) from Chequesf Where idturno = '" + text51 + "' And  propinafoliomovtocaja <> '0'";
								sqlDataReader2 = (SqlDataReader)sqlQuery5.execReader(text7);
								sqlDataReader2.Read();
								num = Conversions.ToDouble(sqlDataReader2[0]);
								sqlDataReader2.Close();
							}
							bool checked5 = this.chkEliminaRet.Checked;
							if (checked5)
							{
							}
							bool flag394 = Operators.CompareString(text, "Todas", false) == 0;
							if (flag394)
							{
								text7 = string.Concat(new string[]
								{
									"Select \r\n                            ISNULL(sum(efectivo),0),\r\n                            ISNULL(sum(tarjeta),0),\r\n                            ISNULL(sum(vales),0),\r\n                            ISNULL(sum(otros),0)\r\n                            from chequesf WHERE idempresa='",
									Tools.id_Empresa,
									"' and  idturno = '",
									text51,
									"'"
								});
								sqlDataReader2 = (SqlDataReader)sqlQuery5.execReader(text7);
								sqlDataReader2.Read();
								double num28 = Conversions.ToDouble(Operators.SubtractObject(sqlDataReader2[0], num));
								double num29 = Conversions.ToDouble(sqlDataReader2[1]);
								double num30 = Conversions.ToDouble(sqlDataReader2[2]);
								double num31 = Conversions.ToDouble(sqlDataReader2[3]);
								double num32 = num28;
								text7 = string.Concat(new string[]
								{
									"Update turnosf Set efectivo='",
									num32.ToString("N2"),
									"',tarjeta='",
									num29.ToString("N2"),
									"',vales='",
									num30.ToString("N2"),
									"', credito='",
									num31.ToString("N2"),
									"' Where idturno = '",
									text51,
									"'"
								});
								sqlQuery5.execQuery(text7);
							}
							bool flag395 = Operators.CompareString(text, "Todas", false) != 0;
							if (flag395)
							{
								text7 = string.Concat(new string[]
								{
									"Select \r\n                            ISNULL(sum(efectivo),0),\r\n                            ISNULL(sum(tarjeta),0),\r\n                            ISNULL(sum(vales),0),\r\n                            ISNULL(sum(otros),0)\r\n                            from chequesf WHERE idempresa='",
									Tools.id_Empresa,
									"' and  idturno = '",
									text51,
									"' and seriefolio = '",
									text,
									"'"
								});
								sqlDataReader2 = (SqlDataReader)sqlQuery5.execReader(text7);
								sqlDataReader2.Read();
								double num28 = Conversions.ToDouble(Operators.SubtractObject(sqlDataReader2[0], num));
								double num29 = Conversions.ToDouble(sqlDataReader2[1]);
								double num30 = Conversions.ToDouble(sqlDataReader2[2]);
								double num31 = Conversions.ToDouble(sqlDataReader2[3]);
								double num32 = num28;
								text7 = string.Concat(new string[]
								{
									"Update turnosf Set efectivo='",
									num32.ToString("N2"),
									"',tarjeta='",
									num29.ToString("N2"),
									"',vales='",
									num30.ToString("N2"),
									"', credito='",
									num31.ToString("N2"),
									"' Where idturno = '",
									text51,
									"'"
								});
								sqlQuery5.execQuery(text7);
							}
							text7 = "update turnosf set procesadoweb=1 Where idturno = '" + text51 + "'";
							sqlQuery5.execQuery(text7);
							bool checked6 = this.CheckBoxfondocaja.Checked;
							if (checked6)
							{
								text7 = "update turnosf set fondo=0 Where idturno = '" + text51 + "'";
								sqlQuery5.execQuery(text7);
							}
							try
							{
							}
							catch (Exception ex35)
							{
							}
						}
					}
					finally
					{
						List<string>.Enumerator enumerator10 = default(List<string>.Enumerator);
						((IDisposable)enumerator10).Dispose();
					}
					this.progBar.Value = 80;
					this.txtMinimo.Text = Conversions.ToString(0);
					this.txtDescto.Text = Conversions.ToString(0);
					string text52 = DateAndTime.Now.ToString(Tools.strFormatoFechaLargo);
					string text53 = this.txtCuentasModificar.Text;
					string text54 = this.txtCuentasTotal.Text;
					double num62 = Conversions.ToDouble(this.txtImpAnterior.Text);
					double num63 = Conversions.ToDouble(this.txtImpNuevo.Text);
					double num64 = Conversions.ToDouble(this.txtEfectivoAnt.Text);
					double num65 = Conversions.ToDouble(this.txtEfectivoFiscal.Text);
					double num66 = Conversions.ToDouble(this.txtVentaTarjeta.Text);
					double num67 = Conversions.ToDouble(this.txtDifTarjeta.Text);
					double num68 = Conversions.ToDouble(this.txtVentasOtros.Text);
					double num69 = Conversions.ToDouble(this.txtdifotros.Text);
					double num70 = Conversions.ToDouble(this.txtVales.Text);
					double num71 = Conversions.ToDouble(this.txtdifvales.Text);
					double num72 = Conversions.ToDouble(this.txtTotalPropinas.Text);
					double num73 = Conversions.ToDouble(this.txttotalnuevopropinas.Text);
					string text55 = MyProject.Forms.main.lblNombreUsuario.Text;
					string text56 = this.cmbxEmpresa.Text;
					text7 = "Select h from H";
					sqlDataReader2 = (SqlDataReader)sqlQuery_Conn.execReader_conn(text7);
					this.progBar.Value = 90;
					bool hasRows97 = sqlDataReader2.HasRows;
					if (hasRows97)
					{
						while (sqlDataReader2.Read())
						{
							bool flag396 = Operators.CompareString(Tools.Desencriptar(sqlDataReader2[0].ToString().Trim()), "1", false) == 0;
							if (flag396)
							{
								try
								{
									text7 = string.Concat(new string[]
									{
										"Insert into I ( a ,b ,c ,d ,e ,f ,g ,h ,i ,j , k , l , m, n , o , p , q , r , s , t , u , w , x )Values ( '",
										text52,
										"','",
										text5,
										"','",
										text6,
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
										Tools.Encriptar(this.txttotalnuevopropinas.Text.Trim()),
										"','",
										Tools.Encriptar(MyProject.Forms.main.lblNombreUsuario.Text.Trim()),
										"','",
										Tools.Encriptar(this.lblCOdigoUnicoCorte.Text.Trim()),
										"')"
									});
									sqlQuery_Conn.execQuery_conn(text7);
									this.InsertarCorteBitacora();
								}
								catch (Exception ex36)
								{
								}
							}
						}
						sqlDataReader2.Close();
					}
					sqlDataReader2.Close();
					this.progBar.Value = 100;
					Interaction.MsgBox("Proceso Finalizado, los totales se actualizaron en el software para restaurante!", MsgBoxStyle.OkOnly, null);
					this.progBar.Value = 0;
					this.iniciaGridFolio();
					this.habilitaControles(true);
					this.refrescaDatos();
					this.btnAplicar.Enabled = false;
					try
					{
						foreach (object obj12 in ((IEnumerable)this.dgvNotas.Rows))
						{
							object objectValue4 = RuntimeHelpers.GetObjectValue(obj12);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "cells", new object[] { 18 }, null, null, null), null, "value", new object[] { false }, null, null, false, true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "DefaultCellStyle", new object[0], null, null, null), null, "BackColor", new object[] { Color.White }, null, null, false, true);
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
					this.dgvNotas.Enabled = false;
					this.txtCuentasModificar.Text = Conversions.ToString(0);
				}
				bool flag397 = Operators.ConditionalCompareObjectEqual(obj4, MsgBoxResult.No, false);
				if (flag397)
				{
				}
			}
		}

		// Token: 0x060006F3 RID: 1779 RVA: 0x00075CD8 File Offset: 0x000740D8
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

		// Token: 0x060006F4 RID: 1780 RVA: 0x00075FC4 File Offset: 0x000743C4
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

		// Token: 0x060006F5 RID: 1781 RVA: 0x000020A9 File Offset: 0x000004A9
		private void chkReemplazar_CheckedChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x060006F6 RID: 1782 RVA: 0x000020A9 File Offset: 0x000004A9
		private void dgvNotas_CellContentClick(object sender, DataGridViewCellEventArgs e)
		{
		}

		// Token: 0x060006F7 RID: 1783 RVA: 0x000057AE File Offset: 0x00003BAE
		private void txtDescto_TextChanged(object sender, EventArgs e)
		{
			this.txtMinimo.Text = Conversions.ToString(0);
		}

		// Token: 0x060006F8 RID: 1784 RVA: 0x000020A9 File Offset: 0x000004A9
		private void obtener_datos_DoWork(object sender, DoWorkEventArgs e)
		{
		}

		// Token: 0x060006F9 RID: 1785 RVA: 0x00076290 File Offset: 0x00074690
		private void btnCancelar_Click(object sender, EventArgs e)
		{
			SqlQuery sqlQuery = new SqlQuery();
			string text = Conversions.ToDate(this.dateFechaIni.Text + " " + this.dateHoraIni.Text).ToString(Tools.strFormatoFechaLargo);
			string text2 = Conversions.ToDate(this.dateFechaFin.Text + " " + this.dateHoraFin.Text).ToString(Tools.strFormatoFechaLargo);
			bool flag = Operators.CompareString(this.lblTipoArchivo.Text, "ARCHIVO REAL", false) == 0;
			if (flag)
			{
				base.Hide();
			}
			bool flag2 = Operators.CompareString(this.lblTipoArchivo.Text, "ARCHIVO FISCAL", false) == 0;
			if (flag2)
			{
				string text3 = string.Concat(new string[] { "select idturno from turnosf where apertura >= '", text, "'  and cierre <='", text2, "' and procesadoweb='0'" });
				SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery.execReader(text3);
				bool hasRows = sqlDataReader.HasRows;
				if (hasRows)
				{
					while (sqlDataReader.Read())
					{
						string text4 = Conversions.ToString(sqlDataReader[0]);
						text3 = "DELETE FROM CHEQDETf WHERE FOLIODET IN (SELECT FOLIO FROM CHEQUESF WHERE IDTURNO = '" + text4 + "')";
						sqlQuery.execQuery(text3);
						text3 = "DELETE FROM CHEQUESPAGOSF WHERE FOLIO IN (SELECT FOLIO FROM CHEQUESF WHERE IDTURNO = '" + text4 + "')";
						sqlQuery.execQuery(text3);
						text3 = "DELETE FROM CHEQUESF WHERE IDTURNO = '" + text4 + "'";
						sqlQuery.execQuery(text3);
						text3 = "DELETE FROM TURNOSF WHERE IDTURNO = '" + text4 + "'";
						sqlQuery.execQuery(text3);
					}
				}
				sqlDataReader.Close();
				base.Close();
			}
		}

		// Token: 0x060006FA RID: 1786 RVA: 0x000057C3 File Offset: 0x00003BC3
		private void txtDescto_Click(object sender, EventArgs e)
		{
			this.txtMinimo.Text = Conversions.ToString(0);
			this.txtDescto.SelectAll();
		}

		// Token: 0x060006FB RID: 1787 RVA: 0x000057E4 File Offset: 0x00003BE4
		private void txtMinimo_TextChanged(object sender, EventArgs e)
		{
			this.txtDescto.Text = Conversions.ToString(0);
		}

		// Token: 0x060006FC RID: 1788 RVA: 0x000057F9 File Offset: 0x00003BF9
		private void txtMinimo_Click(object sender, EventArgs e)
		{
			this.txtDescto.Text = Conversions.ToString(0);
			this.txtMinimo.SelectAll();
		}

		// Token: 0x060006FD RID: 1789 RVA: 0x0000581A File Offset: 0x00003C1A
		private void BtnHorario_Click(object sender, EventArgs e)
		{
			this.BtnHorario.Enabled = false;
			this.dateHoraIni.Enabled = true;
			this.dateHoraFin.Enabled = true;
		}

		// Token: 0x060006FE RID: 1790 RVA: 0x000020A9 File Offset: 0x000004A9
		private void txtVentaTarjeta_TextChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x060006FF RID: 1791 RVA: 0x000020A9 File Offset: 0x000004A9
		private void PictureBox2_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06000700 RID: 1792 RVA: 0x000020A9 File Offset: 0x000004A9
		private void PictureBox2_DoubleClick(object sender, EventArgs e)
		{
		}

		// Token: 0x06000701 RID: 1793 RVA: 0x000020A9 File Offset: 0x000004A9
		private void PictureBox4_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06000702 RID: 1794 RVA: 0x00005844 File Offset: 0x00003C44
		private void PictureBox3_Click(object sender, EventArgs e)
		{
			this.Panelvercortes.Visible = false;
		}

		// Token: 0x06000703 RID: 1795 RVA: 0x00005854 File Offset: 0x00003C54
		private void PictureBox7_Click(object sender, EventArgs e)
		{
			this.Panel1.Visible = false;
		}

		// Token: 0x06000704 RID: 1796 RVA: 0x00005864 File Offset: 0x00003C64
		private void PictureBox6_Click(object sender, EventArgs e)
		{
			this.Panel1.Visible = true;
		}

		// Token: 0x06000705 RID: 1797 RVA: 0x00076444 File Offset: 0x00074844
		private void Button1_Click(object sender, EventArgs e)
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

		// Token: 0x06000706 RID: 1798 RVA: 0x000764F0 File Offset: 0x000748F0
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

		// Token: 0x06000707 RID: 1799 RVA: 0x00005874 File Offset: 0x00003C74
		private void btnCorteZ_Click(object sender, EventArgs e)
		{
			this.Panelvercortes.Visible = true;
		}

		// Token: 0x06000708 RID: 1800 RVA: 0x0007659C File Offset: 0x0007499C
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

		// Token: 0x06000709 RID: 1801 RVA: 0x0007695C File Offset: 0x00074D5C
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

		// Token: 0x0600070A RID: 1802 RVA: 0x000769B4 File Offset: 0x00074DB4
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
					dataRow["Total con Descuento"] = RuntimeHelpers.GetObjectValue(dataGridViewRow.Cells["Total con Prod. Eliminados"].Value);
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

		// Token: 0x0600070B RID: 1803 RVA: 0x00077308 File Offset: 0x00075708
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

		// Token: 0x0600070C RID: 1804 RVA: 0x00005844 File Offset: 0x00003C44
		private void PictureBox22_Click(object sender, EventArgs e)
		{
			this.Panelvercortes.Visible = false;
		}

		// Token: 0x0600070D RID: 1805 RVA: 0x000020A9 File Offset: 0x000004A9
		private void groupParametros_Enter(object sender, EventArgs e)
		{
		}

		// Token: 0x0600070E RID: 1806 RVA: 0x00077C18 File Offset: 0x00076018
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

		// Token: 0x0400032D RID: 813
		private object iFolioInicial;

		// Token: 0x0400032E RID: 814
		private object iNumChequeInicial;

		// Token: 0x0400032F RID: 815
		private string strFolio;

		// Token: 0x04000330 RID: 816
		private DataTable table;

		// Token: 0x04000331 RID: 817
		private DataView view;

		// Token: 0x04000332 RID: 818
		private double PrecioNuevo;

		// Token: 0x04000333 RID: 819
		private string idmesero;

		// Token: 0x04000334 RID: 820
		private string estacion;

		// Token: 0x04000335 RID: 821
		private DateTime FechaTicket;

		// Token: 0x04000336 RID: 822
		private string idTurnoTicket;

		// Token: 0x04000337 RID: 823
		private string DifPorcentajeSin;

		// Token: 0x04000338 RID: 824
		private DateTime fechaProducto;

		// Token: 0x04000339 RID: 825
		private string Estacion1;
	}
}







