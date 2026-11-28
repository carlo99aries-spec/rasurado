using System;
using System.ComponentModel;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;
using ModuloAdicional.My;

namespace ModuloAdicional
{
	// Token: 0x02000022 RID: 34
	[DesignerGenerated]
	public partial class frmParametros : Form
	{
		// Token: 0x06000E60 RID: 3680 RVA: 0x000095B7 File Offset: 0x000079B7
		public frmParametros()
		{
			base.Load += this.frmParametros_Load;
			this.TipoActulizarArchivoCombo = 0;
			this.InitializeComponent();
			Theme.Apply(this);
		}

		// Token: 0x1700060F RID: 1551
		// (get) Token: 0x06000E63 RID: 3683 RVA: 0x000095E1 File Offset: 0x000079E1
		// (set) Token: 0x06000E64 RID: 3684 RVA: 0x000095EB File Offset: 0x000079EB
		private GroupBox _GroupBox1;
		internal virtual GroupBox GroupBox1
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000610 RID: 1552
		// (get) Token: 0x06000E65 RID: 3685 RVA: 0x000095F4 File Offset: 0x000079F4
		// (set) Token: 0x06000E66 RID: 3686 RVA: 0x0012A430 File Offset: 0x00128830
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
				CheckBox checkBox = this._CheckBox1;
				if (checkBox != null)
				{
					checkBox.CheckedChanged -= eventHandler;
				}
				this._CheckBox1 = value;
				checkBox = this._CheckBox1;
				if (checkBox != null)
				{
					checkBox.CheckedChanged += eventHandler;
				}
			}
		}

		// Token: 0x17000611 RID: 1553
		// (get) Token: 0x06000E67 RID: 3687 RVA: 0x000095FE File Offset: 0x000079FE
		// (set) Token: 0x06000E68 RID: 3688 RVA: 0x00009608 File Offset: 0x00007A08
		private BackgroundWorker _BackgroundWorker1;
		internal virtual BackgroundWorker BackgroundWorker1
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000612 RID: 1554
		// (get) Token: 0x06000E69 RID: 3689 RVA: 0x00009611 File Offset: 0x00007A11
		// (set) Token: 0x06000E6A RID: 3690 RVA: 0x0000961B File Offset: 0x00007A1B
		private Panel _Panel1;
		internal virtual Panel Panel1
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000613 RID: 1555
		// (get) Token: 0x06000E6B RID: 3691 RVA: 0x00009624 File Offset: 0x00007A24
		// (set) Token: 0x06000E6C RID: 3692 RVA: 0x0012A474 File Offset: 0x00128874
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

		// Token: 0x17000614 RID: 1556
		// (get) Token: 0x06000E6D RID: 3693 RVA: 0x0000962E File Offset: 0x00007A2E
		// (set) Token: 0x06000E6E RID: 3694 RVA: 0x00009638 File Offset: 0x00007A38
		private Label _Label1;
		internal virtual Label Label1
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000615 RID: 1557
		// (get) Token: 0x06000E6F RID: 3695 RVA: 0x00009641 File Offset: 0x00007A41
		// (set) Token: 0x06000E70 RID: 3696 RVA: 0x0000964B File Offset: 0x00007A4B
		private Label _lblventasnoalmacenadas;
		internal virtual Label lblventasnoalmacenadas
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000616 RID: 1558
		// (get) Token: 0x06000E71 RID: 3697 RVA: 0x00009654 File Offset: 0x00007A54
		// (set) Token: 0x06000E72 RID: 3698 RVA: 0x0000965E File Offset: 0x00007A5E
		private Label _lblAlmacenaVentasAcrivo;
		internal virtual Label lblAlmacenaVentasAcrivo
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000617 RID: 1559
		// (get) Token: 0x06000E73 RID: 3699 RVA: 0x00009667 File Offset: 0x00007A67
		// (set) Token: 0x06000E74 RID: 3700 RVA: 0x00009671 File Offset: 0x00007A71
		private Label _lblBitacoraActiva;
		internal virtual Label lblBitacoraActiva
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000618 RID: 1560
		// (get) Token: 0x06000E75 RID: 3701 RVA: 0x0000967A File Offset: 0x00007A7A
		// (set) Token: 0x06000E76 RID: 3702 RVA: 0x00009684 File Offset: 0x00007A84
		private Label _lblBitacoraDesactivada;
		internal virtual Label lblBitacoraDesactivada
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000619 RID: 1561
		// (get) Token: 0x06000E77 RID: 3703 RVA: 0x0000968D File Offset: 0x00007A8D
		// (set) Token: 0x06000E78 RID: 3704 RVA: 0x0012A4B8 File Offset: 0x001288B8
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
				CheckBox checkBox = this._CheckBox2;
				if (checkBox != null)
				{
					checkBox.CheckedChanged -= eventHandler;
				}
				this._CheckBox2 = value;
				checkBox = this._CheckBox2;
				if (checkBox != null)
				{
					checkBox.CheckedChanged += eventHandler;
				}
			}
		}

		// Token: 0x1700061A RID: 1562
		// (get) Token: 0x06000E79 RID: 3705 RVA: 0x00009697 File Offset: 0x00007A97
		// (set) Token: 0x06000E7A RID: 3706 RVA: 0x000096A1 File Offset: 0x00007AA1
		private GroupBox _GroupBox2;
		internal virtual GroupBox GroupBox2
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700061B RID: 1563
		// (get) Token: 0x06000E7B RID: 3707 RVA: 0x000096AA File Offset: 0x00007AAA
		// (set) Token: 0x06000E7C RID: 3708 RVA: 0x000096B4 File Offset: 0x00007AB4
		private Label _Label5;
		internal virtual Label Label5
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700061C RID: 1564
		// (get) Token: 0x06000E7D RID: 3709 RVA: 0x000096BD File Offset: 0x00007ABD
		// (set) Token: 0x06000E7E RID: 3710 RVA: 0x000096C7 File Offset: 0x00007AC7
		private Label _Label4;
		internal virtual Label Label4
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700061D RID: 1565
		// (get) Token: 0x06000E7F RID: 3711 RVA: 0x000096D0 File Offset: 0x00007AD0
		// (set) Token: 0x06000E80 RID: 3712 RVA: 0x000096DA File Offset: 0x00007ADA
		private Label _Label3;
		internal virtual Label Label3
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700061E RID: 1566
		// (get) Token: 0x06000E81 RID: 3713 RVA: 0x000096E3 File Offset: 0x00007AE3
		// (set) Token: 0x06000E82 RID: 3714 RVA: 0x000096ED File Offset: 0x00007AED
		private Label _Label2;
		internal virtual Label Label2
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700061F RID: 1567
		// (get) Token: 0x06000E83 RID: 3715 RVA: 0x000096F6 File Offset: 0x00007AF6
		// (set) Token: 0x06000E84 RID: 3716 RVA: 0x0012A4FC File Offset: 0x001288FC
		private ComboBox _ComboBoxOtros;
		internal virtual ComboBox ComboBoxOtros
		{
			[CompilerGenerated]
			get
			{
				return this._ComboBoxOtros;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.ComboBoxOtros_SelectedIndexChanged);
				ComboBox comboBox = this._ComboBoxOtros;
				if (comboBox != null)
				{
					comboBox.SelectedIndexChanged -= eventHandler;
				}
				this._ComboBoxOtros = value;
				comboBox = this._ComboBoxOtros;
				if (comboBox != null)
				{
					comboBox.SelectedIndexChanged += eventHandler;
				}
			}
		}

		// Token: 0x17000620 RID: 1568
		// (get) Token: 0x06000E85 RID: 3717 RVA: 0x00009700 File Offset: 0x00007B00
		// (set) Token: 0x06000E86 RID: 3718 RVA: 0x0012A540 File Offset: 0x00128940
		private ComboBox _ComboBoxVales;
		internal virtual ComboBox ComboBoxVales
		{
			[CompilerGenerated]
			get
			{
				return this._ComboBoxVales;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.ComboBoxVales_SelectedIndexChanged);
				ComboBox comboBox = this._ComboBoxVales;
				if (comboBox != null)
				{
					comboBox.SelectedIndexChanged -= eventHandler;
				}
				this._ComboBoxVales = value;
				comboBox = this._ComboBoxVales;
				if (comboBox != null)
				{
					comboBox.SelectedIndexChanged += eventHandler;
				}
			}
		}

		// Token: 0x17000621 RID: 1569
		// (get) Token: 0x06000E87 RID: 3719 RVA: 0x0000970A File Offset: 0x00007B0A
		// (set) Token: 0x06000E88 RID: 3720 RVA: 0x0012A584 File Offset: 0x00128984
		private ComboBox _ComboBoxEfectivo;
		internal virtual ComboBox ComboBoxEfectivo
		{
			[CompilerGenerated]
			get
			{
				return this._ComboBoxEfectivo;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.ComboBoxEfectivo_SelectedIndexChanged);
				EventHandler eventHandler2 = new EventHandler(this.ComboBoxEfectivo_Click);
				EventHandler eventHandler3 = new EventHandler(this.ComboBoxEfectivo_SelectedValueChanged);
				ComboBox comboBox = this._ComboBoxEfectivo;
				if (comboBox != null)
				{
					comboBox.SelectedIndexChanged -= eventHandler;
					comboBox.Click -= eventHandler2;
					comboBox.SelectedValueChanged -= eventHandler3;
				}
				this._ComboBoxEfectivo = value;
				comboBox = this._ComboBoxEfectivo;
				if (comboBox != null)
				{
					comboBox.SelectedIndexChanged += eventHandler;
					comboBox.Click += eventHandler2;
					comboBox.SelectedValueChanged += eventHandler3;
				}
			}
		}

		// Token: 0x17000622 RID: 1570
		// (get) Token: 0x06000E89 RID: 3721 RVA: 0x00009714 File Offset: 0x00007B14
		// (set) Token: 0x06000E8A RID: 3722 RVA: 0x0012A600 File Offset: 0x00128A00
		private ComboBox _ComboBoxTarjeta;
		internal virtual ComboBox ComboBoxTarjeta
		{
			[CompilerGenerated]
			get
			{
				return this._ComboBoxTarjeta;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.ComboBoxTarjeta_SelectedValueChanged);
				ComboBox comboBox = this._ComboBoxTarjeta;
				if (comboBox != null)
				{
					comboBox.SelectedValueChanged -= eventHandler;
				}
				this._ComboBoxTarjeta = value;
				comboBox = this._ComboBoxTarjeta;
				if (comboBox != null)
				{
					comboBox.SelectedValueChanged += eventHandler;
				}
			}
		}

		// Token: 0x17000623 RID: 1571
		// (get) Token: 0x06000E8B RID: 3723 RVA: 0x0000971E File Offset: 0x00007B1E
		// (set) Token: 0x06000E8C RID: 3724 RVA: 0x00009728 File Offset: 0x00007B28
		private BackgroundWorker _BackgroundWorker2;
		internal virtual BackgroundWorker BackgroundWorker2
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000624 RID: 1572
		// (get) Token: 0x06000E8D RID: 3725 RVA: 0x00009731 File Offset: 0x00007B31
		// (set) Token: 0x06000E8E RID: 3726 RVA: 0x0000973B File Offset: 0x00007B3B
		private Label _lblidformapago;
		internal virtual Label lblidformapago
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000625 RID: 1573
		// (get) Token: 0x06000E8F RID: 3727 RVA: 0x00009744 File Offset: 0x00007B44
		// (set) Token: 0x06000E90 RID: 3728 RVA: 0x0012A644 File Offset: 0x00128A44
		private PictureBox _PictureOtros;
		internal virtual PictureBox PictureOtros
		{
			[CompilerGenerated]
			get
			{
				return this._PictureOtros;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.PictureOtros_Click);
				PictureBox pictureBox = this._PictureOtros;
				if (pictureBox != null)
				{
					pictureBox.Click -= eventHandler;
				}
				this._PictureOtros = value;
				pictureBox = this._PictureOtros;
				if (pictureBox != null)
				{
					pictureBox.Click += eventHandler;
				}
			}
		}

		// Token: 0x17000626 RID: 1574
		// (get) Token: 0x06000E91 RID: 3729 RVA: 0x0000974E File Offset: 0x00007B4E
		// (set) Token: 0x06000E92 RID: 3730 RVA: 0x0012A688 File Offset: 0x00128A88
		private PictureBox _PictureBoxVales;
		internal virtual PictureBox PictureBoxVales
		{
			[CompilerGenerated]
			get
			{
				return this._PictureBoxVales;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.PictureBoxVales_Click);
				PictureBox pictureBox = this._PictureBoxVales;
				if (pictureBox != null)
				{
					pictureBox.Click -= eventHandler;
				}
				this._PictureBoxVales = value;
				pictureBox = this._PictureBoxVales;
				if (pictureBox != null)
				{
					pictureBox.Click += eventHandler;
				}
			}
		}

		// Token: 0x17000627 RID: 1575
		// (get) Token: 0x06000E93 RID: 3731 RVA: 0x00009758 File Offset: 0x00007B58
		// (set) Token: 0x06000E94 RID: 3732 RVA: 0x0012A6CC File Offset: 0x00128ACC
		private PictureBox _PictureBoxTarjeta;
		internal virtual PictureBox PictureBoxTarjeta
		{
			[CompilerGenerated]
			get
			{
				return this._PictureBoxTarjeta;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.PictureBoxTarjeta_Click);
				PictureBox pictureBox = this._PictureBoxTarjeta;
				if (pictureBox != null)
				{
					pictureBox.Click -= eventHandler;
				}
				this._PictureBoxTarjeta = value;
				pictureBox = this._PictureBoxTarjeta;
				if (pictureBox != null)
				{
					pictureBox.Click += eventHandler;
				}
			}
		}

		// Token: 0x17000628 RID: 1576
		// (get) Token: 0x06000E95 RID: 3733 RVA: 0x00009762 File Offset: 0x00007B62
		// (set) Token: 0x06000E96 RID: 3734 RVA: 0x0012A710 File Offset: 0x00128B10
		private PictureBox _PictureBoxEfectivo;
		internal virtual PictureBox PictureBoxEfectivo
		{
			[CompilerGenerated]
			get
			{
				return this._PictureBoxEfectivo;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.PictureBoxEfectivo_Click);
				PictureBox pictureBox = this._PictureBoxEfectivo;
				if (pictureBox != null)
				{
					pictureBox.Click -= eventHandler;
				}
				this._PictureBoxEfectivo = value;
				pictureBox = this._PictureBoxEfectivo;
				if (pictureBox != null)
				{
					pictureBox.Click += eventHandler;
				}
			}
		}

		// Token: 0x17000629 RID: 1577
		// (get) Token: 0x06000E97 RID: 3735 RVA: 0x0000976C File Offset: 0x00007B6C
		// (set) Token: 0x06000E98 RID: 3736 RVA: 0x0012A754 File Offset: 0x00128B54
		private PictureBox _PictureBox2formas;
		internal virtual PictureBox PictureBox2formas
		{
			[CompilerGenerated]
			get
			{
				return this._PictureBox2formas;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.PictureBox2formas_Click);
				PictureBox pictureBox = this._PictureBox2formas;
				if (pictureBox != null)
				{
					pictureBox.Click -= eventHandler;
				}
				this._PictureBox2formas = value;
				pictureBox = this._PictureBox2formas;
				if (pictureBox != null)
				{
					pictureBox.Click += eventHandler;
				}
			}
		}

		// Token: 0x1700062A RID: 1578
		// (get) Token: 0x06000E99 RID: 3737 RVA: 0x00009776 File Offset: 0x00007B76
		// (set) Token: 0x06000E9A RID: 3738 RVA: 0x00009780 File Offset: 0x00007B80
		private Label _Label6;
		internal virtual Label Label6
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700062B RID: 1579
		// (get) Token: 0x06000E9B RID: 3739 RVA: 0x00009789 File Offset: 0x00007B89
		// (set) Token: 0x06000E9C RID: 3740 RVA: 0x0012A798 File Offset: 0x00128B98
		private ComboBox _ComboBox2Formas;
		internal virtual ComboBox ComboBox2Formas
		{
			[CompilerGenerated]
			get
			{
				return this._ComboBox2Formas;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.ComboBox2Formas_SelectedIndexChanged);
				ComboBox comboBox = this._ComboBox2Formas;
				if (comboBox != null)
				{
					comboBox.SelectedIndexChanged -= eventHandler;
				}
				this._ComboBox2Formas = value;
				comboBox = this._ComboBox2Formas;
				if (comboBox != null)
				{
					comboBox.SelectedIndexChanged += eventHandler;
				}
			}
		}

		// Token: 0x1700062C RID: 1580
		// (get) Token: 0x06000E9D RID: 3741 RVA: 0x00009793 File Offset: 0x00007B93
		// (set) Token: 0x06000E9E RID: 3742 RVA: 0x0000979D File Offset: 0x00007B9D
		private GroupBox _GroupBox3;
		internal virtual GroupBox GroupBox3
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700062D RID: 1581
		// (get) Token: 0x06000E9F RID: 3743 RVA: 0x000097A6 File Offset: 0x00007BA6
		// (set) Token: 0x06000EA0 RID: 3744 RVA: 0x000097B0 File Offset: 0x00007BB0
		private Label _lblNoalmacenaInv;
		internal virtual Label lblNoalmacenaInv
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700062E RID: 1582
		// (get) Token: 0x06000EA1 RID: 3745 RVA: 0x000097B9 File Offset: 0x00007BB9
		// (set) Token: 0x06000EA2 RID: 3746 RVA: 0x000097C3 File Offset: 0x00007BC3
		private Label _lblAlmacenaInv;
		internal virtual Label lblAlmacenaInv
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700062F RID: 1583
		// (get) Token: 0x06000EA3 RID: 3747 RVA: 0x000097CC File Offset: 0x00007BCC
		// (set) Token: 0x06000EA4 RID: 3748 RVA: 0x0012A7DC File Offset: 0x00128BDC
		private CheckBox _CheckBoxInventarios;
		internal virtual CheckBox CheckBoxInventarios
		{
			[CompilerGenerated]
			get
			{
				return this._CheckBoxInventarios;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.CheckBoxInventarios_CheckedChanged);
				CheckBox checkBox = this._CheckBoxInventarios;
				if (checkBox != null)
				{
					checkBox.CheckedChanged -= eventHandler;
				}
				this._CheckBoxInventarios = value;
				checkBox = this._CheckBoxInventarios;
				if (checkBox != null)
				{
					checkBox.CheckedChanged += eventHandler;
				}
			}
		}

		// Token: 0x17000630 RID: 1584
		// (get) Token: 0x06000EA5 RID: 3749 RVA: 0x000097D6 File Offset: 0x00007BD6
		// (set) Token: 0x06000EA6 RID: 3750 RVA: 0x000097E0 File Offset: 0x00007BE0
		private GroupBox _GroupBox4;
		internal virtual GroupBox GroupBox4
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000631 RID: 1585
		// (get) Token: 0x06000EA7 RID: 3751 RVA: 0x000097E9 File Offset: 0x00007BE9
		// (set) Token: 0x06000EA8 RID: 3752 RVA: 0x0012A820 File Offset: 0x00128C20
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

		// Token: 0x17000632 RID: 1586
		// (get) Token: 0x06000EA9 RID: 3753 RVA: 0x000097F3 File Offset: 0x00007BF3
		// (set) Token: 0x06000EAA RID: 3754 RVA: 0x0012A864 File Offset: 0x00128C64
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

		// Token: 0x17000633 RID: 1587
		// (get) Token: 0x06000EAB RID: 3755 RVA: 0x000097FD File Offset: 0x00007BFD
		// (set) Token: 0x06000EAC RID: 3756 RVA: 0x0012A8A8 File Offset: 0x00128CA8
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

		// Token: 0x17000634 RID: 1588
		// (get) Token: 0x06000EAD RID: 3757 RVA: 0x00009807 File Offset: 0x00007C07
		// (set) Token: 0x06000EAE RID: 3758 RVA: 0x0012A8EC File Offset: 0x00128CEC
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

		// Token: 0x17000635 RID: 1589
		// (get) Token: 0x06000EAF RID: 3759 RVA: 0x00009811 File Offset: 0x00007C11
		// (set) Token: 0x06000EB0 RID: 3760 RVA: 0x0000981B File Offset: 0x00007C1B
		private Label _Label8;
		internal virtual Label Label8
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000636 RID: 1590
		// (get) Token: 0x06000EB1 RID: 3761 RVA: 0x00009824 File Offset: 0x00007C24
		// (set) Token: 0x06000EB2 RID: 3762 RVA: 0x0000982E File Offset: 0x00007C2E
		private Label _Label9;
		internal virtual Label Label9
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000637 RID: 1591
		// (get) Token: 0x06000EB3 RID: 3763 RVA: 0x00009837 File Offset: 0x00007C37
		// (set) Token: 0x06000EB4 RID: 3764 RVA: 0x00009841 File Offset: 0x00007C41
		private Label _Label10;
		internal virtual Label Label10
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000638 RID: 1592
		// (get) Token: 0x06000EB5 RID: 3765 RVA: 0x0000984A File Offset: 0x00007C4A
		// (set) Token: 0x06000EB6 RID: 3766 RVA: 0x00009854 File Offset: 0x00007C54
		private Label _Label11;
		internal virtual Label Label11
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000639 RID: 1593
		// (get) Token: 0x06000EB7 RID: 3767 RVA: 0x0000985D File Offset: 0x00007C5D
		// (set) Token: 0x06000EB8 RID: 3768 RVA: 0x0012A930 File Offset: 0x00128D30
		private ComboBox _ComboBoxOtrosTicket;
		internal virtual ComboBox ComboBoxOtrosTicket
		{
			[CompilerGenerated]
			get
			{
				return this._ComboBoxOtrosTicket;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.ComboBoxOtrosTicket_SelectedIndexChanged);
				ComboBox comboBox = this._ComboBoxOtrosTicket;
				if (comboBox != null)
				{
					comboBox.SelectedIndexChanged -= eventHandler;
				}
				this._ComboBoxOtrosTicket = value;
				comboBox = this._ComboBoxOtrosTicket;
				if (comboBox != null)
				{
					comboBox.SelectedIndexChanged += eventHandler;
				}
			}
		}

		// Token: 0x1700063A RID: 1594
		// (get) Token: 0x06000EB9 RID: 3769 RVA: 0x00009867 File Offset: 0x00007C67
		// (set) Token: 0x06000EBA RID: 3770 RVA: 0x0012A974 File Offset: 0x00128D74
		private ComboBox _ComboBoxValesTicket;
		internal virtual ComboBox ComboBoxValesTicket
		{
			[CompilerGenerated]
			get
			{
				return this._ComboBoxValesTicket;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.ComboBoxValesTicket_SelectedIndexChanged);
				ComboBox comboBox = this._ComboBoxValesTicket;
				if (comboBox != null)
				{
					comboBox.SelectedIndexChanged -= eventHandler;
				}
				this._ComboBoxValesTicket = value;
				comboBox = this._ComboBoxValesTicket;
				if (comboBox != null)
				{
					comboBox.SelectedIndexChanged += eventHandler;
				}
			}
		}

		// Token: 0x1700063B RID: 1595
		// (get) Token: 0x06000EBB RID: 3771 RVA: 0x00009871 File Offset: 0x00007C71
		// (set) Token: 0x06000EBC RID: 3772 RVA: 0x0012A9B8 File Offset: 0x00128DB8
		private ComboBox _ComboBoxEfectivoTicket;
		internal virtual ComboBox ComboBoxEfectivoTicket
		{
			[CompilerGenerated]
			get
			{
				return this._ComboBoxEfectivoTicket;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.ComboBoxEfectivoTicket_SelectedIndexChanged);
				ComboBox comboBox = this._ComboBoxEfectivoTicket;
				if (comboBox != null)
				{
					comboBox.SelectedIndexChanged -= eventHandler;
				}
				this._ComboBoxEfectivoTicket = value;
				comboBox = this._ComboBoxEfectivoTicket;
				if (comboBox != null)
				{
					comboBox.SelectedIndexChanged += eventHandler;
				}
			}
		}

		// Token: 0x1700063C RID: 1596
		// (get) Token: 0x06000EBD RID: 3773 RVA: 0x0000987B File Offset: 0x00007C7B
		// (set) Token: 0x06000EBE RID: 3774 RVA: 0x0012A9FC File Offset: 0x00128DFC
		private ComboBox _ComboBoxTarjetaTicket;
		internal virtual ComboBox ComboBoxTarjetaTicket
		{
			[CompilerGenerated]
			get
			{
				return this._ComboBoxTarjetaTicket;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.ComboBoxTarjetaTicket_SelectedIndexChanged);
				ComboBox comboBox = this._ComboBoxTarjetaTicket;
				if (comboBox != null)
				{
					comboBox.SelectedIndexChanged -= eventHandler;
				}
				this._ComboBoxTarjetaTicket = value;
				comboBox = this._ComboBoxTarjetaTicket;
				if (comboBox != null)
				{
					comboBox.SelectedIndexChanged += eventHandler;
				}
			}
		}

		// Token: 0x1700063D RID: 1597
		// (get) Token: 0x06000EBF RID: 3775 RVA: 0x00009885 File Offset: 0x00007C85
		// (set) Token: 0x06000EC0 RID: 3776 RVA: 0x0000988F File Offset: 0x00007C8F
		private Label _lblidOtros;
		internal virtual Label lblidOtros
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700063E RID: 1598
		// (get) Token: 0x06000EC1 RID: 3777 RVA: 0x00009898 File Offset: 0x00007C98
		// (set) Token: 0x06000EC2 RID: 3778 RVA: 0x000098A2 File Offset: 0x00007CA2
		private Label _lblidVales;
		internal virtual Label lblidVales
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700063F RID: 1599
		// (get) Token: 0x06000EC3 RID: 3779 RVA: 0x000098AB File Offset: 0x00007CAB
		// (set) Token: 0x06000EC4 RID: 3780 RVA: 0x000098B5 File Offset: 0x00007CB5
		private Label _lblidTarjeta;
		internal virtual Label lblidTarjeta
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000640 RID: 1600
		// (get) Token: 0x06000EC5 RID: 3781 RVA: 0x000098BE File Offset: 0x00007CBE
		// (set) Token: 0x06000EC6 RID: 3782 RVA: 0x000098C8 File Offset: 0x00007CC8
		private Label _lbldiEfectivo;
		internal virtual Label lbldiEfectivo
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000641 RID: 1601
		// (get) Token: 0x06000EC7 RID: 3783 RVA: 0x000098D1 File Offset: 0x00007CD1
		// (set) Token: 0x06000EC8 RID: 3784 RVA: 0x000098DB File Offset: 0x00007CDB
		private GroupBox _GroupBox5;
		internal virtual GroupBox GroupBox5
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000642 RID: 1602
		// (get) Token: 0x06000EC9 RID: 3785 RVA: 0x000098E4 File Offset: 0x00007CE4
		// (set) Token: 0x06000ECA RID: 3786 RVA: 0x0012AA40 File Offset: 0x00128E40
		private CheckBox _CheckBoxAleatorio;
		internal virtual CheckBox CheckBoxAleatorio
		{
			[CompilerGenerated]
			get
			{
				return this._CheckBoxAleatorio;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.CheckBoxAleatorio_CheckedChanged);
				CheckBox checkBox = this._CheckBoxAleatorio;
				if (checkBox != null)
				{
					checkBox.CheckedChanged -= eventHandler;
				}
				this._CheckBoxAleatorio = value;
				checkBox = this._CheckBoxAleatorio;
				if (checkBox != null)
				{
					checkBox.CheckedChanged += eventHandler;
				}
			}
		}

		// Token: 0x17000643 RID: 1603
		// (get) Token: 0x06000ECB RID: 3787 RVA: 0x000098EE File Offset: 0x00007CEE
		// (set) Token: 0x06000ECC RID: 3788 RVA: 0x0012AA84 File Offset: 0x00128E84
		private CheckBox _CheckBoxContinuo;
		internal virtual CheckBox CheckBoxContinuo
		{
			[CompilerGenerated]
			get
			{
				return this._CheckBoxContinuo;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.CheckBoxContinuo_CheckedChanged);
				CheckBox checkBox = this._CheckBoxContinuo;
				if (checkBox != null)
				{
					checkBox.CheckedChanged -= eventHandler;
				}
				this._CheckBoxContinuo = value;
				checkBox = this._CheckBoxContinuo;
				if (checkBox != null)
				{
					checkBox.CheckedChanged += eventHandler;
				}
			}
		}

		// Token: 0x17000644 RID: 1604
		// (get) Token: 0x06000ECD RID: 3789 RVA: 0x000098F8 File Offset: 0x00007CF8
		// (set) Token: 0x06000ECE RID: 3790 RVA: 0x0012AAC8 File Offset: 0x00128EC8
		private CheckBox _CheckBox_SepararProductos;
		internal virtual CheckBox CheckBox_SepararProductos
		{
			[CompilerGenerated]
			get
			{
				return this._CheckBox_SepararProductos;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.CheckBox_SepararProductos_CheckedChanged);
				CheckBox checkBox = this._CheckBox_SepararProductos;
				if (checkBox != null)
				{
					checkBox.CheckedChanged -= eventHandler;
				}
				this._CheckBox_SepararProductos = value;
				checkBox = this._CheckBox_SepararProductos;
				if (checkBox != null)
				{
					checkBox.CheckedChanged += eventHandler;
				}
			}
		}

		// Token: 0x17000645 RID: 1605
		// (get) Token: 0x06000ECF RID: 3791 RVA: 0x00009902 File Offset: 0x00007D02
		// (set) Token: 0x06000ED0 RID: 3792 RVA: 0x0000990C File Offset: 0x00007D0C
		private GroupBox _GroupBox6;
		internal virtual GroupBox GroupBox6
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000646 RID: 1606
		// (get) Token: 0x06000ED1 RID: 3793 RVA: 0x00009915 File Offset: 0x00007D15
		// (set) Token: 0x06000ED2 RID: 3794 RVA: 0x0012AB0C File Offset: 0x00128F0C
		private ComboBox _ComboBoxTipoArchivo;
		internal virtual ComboBox ComboBoxTipoArchivo
		{
			[CompilerGenerated]
			get
			{
				return this._ComboBoxTipoArchivo;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.ComboBoxTipoArchivo_SelectedIndexChanged);
				EventHandler eventHandler2 = new EventHandler(this.ComboBoxTipoArchivo_CausesValidationChanged);
				EventHandler eventHandler3 = new EventHandler(this.ComboBoxTipoArchivo_Click);
				ComboBox comboBox = this._ComboBoxTipoArchivo;
				if (comboBox != null)
				{
					comboBox.SelectedIndexChanged -= eventHandler;
					comboBox.CausesValidationChanged -= eventHandler2;
					comboBox.Click -= eventHandler3;
				}
				this._ComboBoxTipoArchivo = value;
				comboBox = this._ComboBoxTipoArchivo;
				if (comboBox != null)
				{
					comboBox.SelectedIndexChanged += eventHandler;
					comboBox.CausesValidationChanged += eventHandler2;
					comboBox.Click += eventHandler3;
				}
			}
		}

		// Token: 0x06000ED3 RID: 3795 RVA: 0x0012AB88 File Offset: 0x00128F88
		private void frmParametros_Load(object sender, EventArgs e)
		{
			this.TipoActulizarArchivoCombo = 0;
			this.LlenarCombosTipoDeArchivos();
			this.lblventasnoalmacenadas.Visible = false;
			this.lblAlmacenaVentasAcrivo.Visible = false;
			this.lblBitacoraActiva.Visible = false;
			this.lblBitacoraDesactivada.Visible = false;
			this.lblAlmacenaInv.Visible = false;
			this.lblNoalmacenaInv.Visible = false;
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			SqlQuery sqlQuery = new SqlQuery();
			string text = "Select g from H";
			SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
			bool hasRows = sqlDataReader.HasRows;
			if (hasRows)
			{
				while (sqlDataReader.Read())
				{
					bool flag = Operators.CompareString(Tools.Desencriptar(sqlDataReader[0].ToString().Trim()), "1", false) == 0;
					if (flag)
					{
						this.CheckBox1.Checked = true;
						this.lblventasnoalmacenadas.Visible = false;
						this.lblAlmacenaVentasAcrivo.Visible = true;
					}
					bool flag2 = Operators.CompareString(Tools.Desencriptar(sqlDataReader[0].ToString().Trim()), "0", false) == 0;
					if (flag2)
					{
						this.CheckBox1.Checked = false;
						this.lblventasnoalmacenadas.Visible = true;
						this.lblAlmacenaVentasAcrivo.Visible = false;
					}
				}
				sqlDataReader.Close();
			}
			text = "Select h from H";
			sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
			bool hasRows2 = sqlDataReader.HasRows;
			if (hasRows2)
			{
				while (sqlDataReader.Read())
				{
					bool flag3 = Operators.CompareString(Tools.Desencriptar(sqlDataReader[0].ToString().Trim()), "1", false) == 0;
					if (flag3)
					{
						this.CheckBox2.Checked = true;
						this.lblBitacoraActiva.Visible = true;
						this.lblBitacoraDesactivada.Visible = false;
					}
					bool flag4 = Operators.CompareString(Tools.Desencriptar(sqlDataReader[0].ToString().Trim()), "0", false) == 0;
					if (flag4)
					{
						this.CheckBox2.Checked = false;
						this.lblBitacoraActiva.Visible = false;
						this.lblBitacoraDesactivada.Visible = true;
					}
				}
				sqlDataReader.Close();
			}
			text = "Select n from h";
			sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
			bool hasRows3 = sqlDataReader.HasRows;
			if (hasRows3)
			{
				while (sqlDataReader.Read())
				{
					bool flag5 = Operators.CompareString(Tools.Desencriptar(sqlDataReader[0].ToString().Trim()), "1", false) == 0;
					if (flag5)
					{
						this.CheckBoxInventarios.Checked = true;
						this.lblAlmacenaInv.Visible = true;
						this.lblNoalmacenaInv.Visible = false;
					}
					bool flag6 = Operators.CompareString(Tools.Desencriptar(sqlDataReader[0].ToString().Trim()), "0", false) == 0;
					if (flag6)
					{
						this.CheckBoxInventarios.Checked = false;
						this.lblAlmacenaInv.Visible = false;
						this.lblNoalmacenaInv.Visible = true;
					}
				}
				sqlDataReader.Close();
			}
			text = "SELECT o from H";
			sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
			bool flag7 = sqlDataReader.Read();
			if (flag7)
			{
				string text2 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
				text = "select descripcion From formasdepago where  idformadepago= '" + text2.ToString() + "'";
				sqlDataReader = (SqlDataReader)sqlQuery.execReader(text);
				while (sqlDataReader.Read())
				{
					string text3 = Conversions.ToString(sqlDataReader[0]);
					this.ComboBoxEfectivoTicket.Text = text3;
				}
				sqlDataReader.Close();
			}
			text = "SELECT i from H";
			sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
			bool flag8 = sqlDataReader.Read();
			if (flag8)
			{
				string text4 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
				text = "select descripcion from formasdepago where idformadepago='" + text4.ToString() + "'";
				sqlDataReader = (SqlDataReader)sqlQuery.execReader(text);
				while (sqlDataReader.Read())
				{
					string text5 = Conversions.ToString(sqlDataReader[0]);
					this.ComboBoxEfectivo.Text = text5;
				}
				sqlDataReader.Close();
			}
			text = "SELECT j from H";
			sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
			bool flag9 = sqlDataReader.Read();
			if (flag9)
			{
				string text6 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
				text = "select descripcion from formasdepago where idformadepago= '" + text6.ToString() + "'";
				sqlDataReader = (SqlDataReader)sqlQuery.execReader(text);
				while (sqlDataReader.Read())
				{
					string text7 = Conversions.ToString(sqlDataReader[0]);
					this.ComboBoxTarjeta.Text = text7;
				}
				sqlDataReader.Close();
			}
			text = "SELECT p from H";
			sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
			bool flag10 = sqlDataReader.Read();
			if (flag10)
			{
				string text8 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
				text = "select descripcion from formasdepago where  idformadepago='" + text8.ToString() + "'";
				sqlDataReader = (SqlDataReader)sqlQuery.execReader(text);
				while (sqlDataReader.Read())
				{
					string text9 = Conversions.ToString(sqlDataReader[0]);
					this.ComboBoxTarjetaTicket.Text = text9;
				}
				sqlDataReader.Close();
			}
			text = "SELECT k from H";
			sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
			bool flag11 = sqlDataReader.Read();
			if (flag11)
			{
				string text10 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
				text = "select descripcion from formasdepago where  idformadepago= '" + text10.ToString() + "'";
				sqlDataReader = (SqlDataReader)sqlQuery.execReader(text);
				while (sqlDataReader.Read())
				{
					string text11 = Conversions.ToString(sqlDataReader[0]);
					this.ComboBoxVales.Text = text11;
				}
				sqlDataReader.Close();
			}
			text = "SELECT q from H";
			sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
			bool flag12 = sqlDataReader.Read();
			if (flag12)
			{
				string text12 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
				text = "select descripcion from formasdepago where  idformadepago= '" + text12 + "'";
				sqlDataReader = (SqlDataReader)sqlQuery.execReader(text);
				while (sqlDataReader.Read())
				{
					string text13 = Conversions.ToString(sqlDataReader[0]);
					this.ComboBoxValesTicket.Text = text13;
				}
				sqlDataReader.Close();
			}
			text = "SELECT l from H";
			sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
			bool flag13 = sqlDataReader.Read();
			if (flag13)
			{
				string text14 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
				text = "select descripcion from  formasdepago where  idformadepago= '" + text14.ToString() + "'";
				sqlDataReader = (SqlDataReader)sqlQuery.execReader(text);
				while (sqlDataReader.Read())
				{
					string text15 = Conversions.ToString(sqlDataReader[0]);
					this.ComboBoxOtros.Text = text15;
				}
				sqlDataReader.Close();
			}
			text = "SELECT r from H";
			sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
			bool flag14 = sqlDataReader.Read();
			if (flag14)
			{
				string text16 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
				text = "select descripcion from formasdepago where  idformadepago= '" + text16.ToString() + "'";
				sqlDataReader = (SqlDataReader)sqlQuery.execReader(text);
				while (sqlDataReader.Read())
				{
					string text17 = Conversions.ToString(sqlDataReader[0]);
					this.ComboBoxOtrosTicket.Text = text17;
				}
				sqlDataReader.Close();
			}
			text = "SELECT m from H";
			sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
			bool flag15 = sqlDataReader.Read();
			if (flag15)
			{
				string text18 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
				text = "select descripcion from  formasdepago where  idformadepago  = '" + text18.ToString() + "'";
				sqlDataReader = (SqlDataReader)sqlQuery.execReader(text);
				while (sqlDataReader.Read())
				{
					string text19 = Conversions.ToString(sqlDataReader[0]);
					this.ComboBox2Formas.Text = text19;
				}
				sqlDataReader.Close();
			}
			text = "SELECT ac from H";
			sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
			bool hasRows4 = sqlDataReader.HasRows;
			if (hasRows4)
			{
				while (sqlDataReader.Read())
				{
					string text20 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
					bool flag16 = Operators.CompareString(text20, "1", false) == 0;
					if (flag16)
					{
						this.CheckBoxAleatorio.Checked = true;
					}
					else
					{
						this.CheckBoxContinuo.Checked = true;
					}
				}
			}
			sqlDataReader.Close();
			text = "SELECT an from H";
			sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
			bool hasRows5 = sqlDataReader.HasRows;
			if (hasRows5)
			{
				while (sqlDataReader.Read())
				{
					string text21 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
					bool flag17 = Operators.CompareString(text21, "1", false) == 0;
					if (flag17)
					{
						this.CheckBox_SepararProductos.Checked = true;
					}
					bool flag18 = Operators.CompareString(text21, "0", false) == 0;
					if (flag18)
					{
						this.CheckBox_SepararProductos.Checked = false;
					}
				}
			}
			sqlDataReader.Close();
			text = "SELECT ao FROM H";
			sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
			bool flag19 = sqlDataReader.Read();
			if (flag19)
			{
				string text22 = Conversions.ToString(sqlDataReader[0]);
				this.ComboBoxTipoArchivo.Text = Tools.Desencriptar(text22).ToString().Trim();
			}
			sqlDataReader.Close();
			this.ComboBoxEfectivo.Enabled = false;
			this.ComboBoxTarjeta.Enabled = false;
			this.ComboBoxVales.Enabled = false;
			this.ComboBoxOtros.Enabled = false;
			this.ComboBox2Formas.Enabled = false;
			this.ComboBoxEfectivoTicket.Enabled = false;
			this.ComboBoxTarjetaTicket.Enabled = false;
			this.ComboBoxOtrosTicket.Enabled = false;
			this.ComboBoxValesTicket.Enabled = false;
		}

		// Token: 0x06000ED4 RID: 3796 RVA: 0x0000991F File Offset: 0x00007D1F
		private void PictureBox1_Click(object sender, EventArgs e)
		{
			base.Close();
			MyProject.Forms.main.Parametros.BackColor = SystemColors.InactiveCaption;
		}

		// Token: 0x06000ED5 RID: 3797 RVA: 0x0012B5A0 File Offset: 0x001299A0
		public void LlenarCombosTipoDeArchivos()
		{
			this.ComboBoxTipoArchivo.Items.Clear();
			this.ComboBoxTipoArchivo.Items.Add("ARCHIVO REAL");
			this.ComboBoxTipoArchivo.Items.Add("ARCHIVO FISCAL");
			this.ComboBoxTipoArchivo.SelectedIndex = 0;
		}

		// Token: 0x06000ED6 RID: 3798 RVA: 0x0012B5F8 File Offset: 0x001299F8
		private void CheckBox1_CheckedChanged(object sender, EventArgs e)
		{
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			string text = "1";
			string text2 = "0";
			bool @checked = this.CheckBox1.Checked;
			if (@checked)
			{
				string text3 = "Update H set g='" + Tools.Encriptar(text.ToString().Trim()) + "'";
				sqlQuery_Conn.execQuery_conn(text3);
				this.lblventasnoalmacenadas.Visible = false;
				this.lblAlmacenaVentasAcrivo.Visible = true;
			}
			bool flag = !this.CheckBox1.Checked;
			if (flag)
			{
				string text3 = "Update H set g='" + Tools.Encriptar(text2.ToString().Trim()) + "'";
				sqlQuery_Conn.execQuery_conn(text3);
				this.lblventasnoalmacenadas.Visible = true;
				this.lblAlmacenaVentasAcrivo.Visible = false;
			}
		}

		// Token: 0x06000ED7 RID: 3799 RVA: 0x0012B6C8 File Offset: 0x00129AC8
		private void CheckBox2_CheckedChanged(object sender, EventArgs e)
		{
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			string text = "1";
			string text2 = "0";
			bool @checked = this.CheckBox2.Checked;
			if (@checked)
			{
				string text3 = "Update H set h='" + Tools.Encriptar(text.ToString().Trim()) + "'";
				sqlQuery_Conn.execQuery_conn(text3);
				this.lblBitacoraActiva.Visible = true;
				this.lblBitacoraDesactivada.Visible = false;
			}
			bool flag = !this.CheckBox2.Checked;
			if (flag)
			{
				string text3 = "Update h set H='" + Tools.Encriptar(text2.ToString().Trim()) + "'";
				sqlQuery_Conn.execQuery_conn(text3);
				this.lblBitacoraActiva.Visible = false;
				this.lblBitacoraDesactivada.Visible = true;
			}
		}

		// Token: 0x06000ED8 RID: 3800 RVA: 0x0012B798 File Offset: 0x00129B98
		public void llenarcomboboxefectivo()
		{
			SqlQuery sqlQuery = new SqlQuery();
			string text = "select descripcion from formasdepago";
			SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery.execReader(text);
			while (sqlDataReader.Read())
			{
				this.idDescripcionformapagodescripcion = Conversions.ToString(sqlDataReader[0]);
				this.ComboBoxEfectivo.Items.Add(this.idDescripcionformapagodescripcion);
			}
			sqlDataReader.Close();
		}

		// Token: 0x06000ED9 RID: 3801 RVA: 0x0012B7FC File Offset: 0x00129BFC
		public void llenarcomboboxeTarjeta()
		{
			SqlQuery sqlQuery = new SqlQuery();
			string text = "select descripcion from formasdepago";
			SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery.execReader(text);
			while (sqlDataReader.Read())
			{
				this.idDescripcionformapagodescripcion = Conversions.ToString(sqlDataReader[0]);
				this.ComboBoxTarjeta.Items.Add(this.idDescripcionformapagodescripcion);
			}
			sqlDataReader.Close();
		}

		// Token: 0x06000EDA RID: 3802 RVA: 0x0012B860 File Offset: 0x00129C60
		public void llenarcomboboxVales()
		{
			SqlQuery sqlQuery = new SqlQuery();
			string text = "select descripcion from formasdepago";
			SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery.execReader(text);
			while (sqlDataReader.Read())
			{
				this.idDescripcionformapagodescripcion = Conversions.ToString(sqlDataReader[0]);
				this.ComboBoxVales.Items.Add(this.idDescripcionformapagodescripcion);
			}
			sqlDataReader.Close();
		}

		// Token: 0x06000EDB RID: 3803 RVA: 0x0012B8C4 File Offset: 0x00129CC4
		public void llenarcomboboxOtros()
		{
			SqlQuery sqlQuery = new SqlQuery();
			string text = "select descripcion from formasdepago";
			SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery.execReader(text);
			while (sqlDataReader.Read())
			{
				this.idDescripcionformapagodescripcion = Conversions.ToString(sqlDataReader[0]);
				this.ComboBoxOtros.Items.Add(this.idDescripcionformapagodescripcion);
			}
			sqlDataReader.Close();
		}

		// Token: 0x06000EDC RID: 3804 RVA: 0x0012B928 File Offset: 0x00129D28
		public void llenarcombobo2FormasPago()
		{
			SqlQuery sqlQuery = new SqlQuery();
			string text = "select descripcion from formasdepago";
			SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery.execReader(text);
			while (sqlDataReader.Read())
			{
				this.idDescripcionformapagodescripcion = Conversions.ToString(sqlDataReader[0]);
				this.ComboBox2Formas.Items.Add(this.idDescripcionformapagodescripcion);
			}
			sqlDataReader.Close();
		}

		// Token: 0x06000EDD RID: 3805 RVA: 0x0012B98C File Offset: 0x00129D8C
		private void ComboBoxTarjeta_SelectedValueChanged(object sender, EventArgs e)
		{
			SqlQuery sqlQuery = new SqlQuery();
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			string text = Conversions.ToString(Operators.AddObject(Operators.AddObject("select idformadepago from formasdepago where descripcion = '", this.ComboBoxTarjeta.SelectedItem), "'"));
			SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery.execReader(text);
			while (sqlDataReader.Read())
			{
				this.idformadepago = Conversions.ToString(sqlDataReader[0]);
				this.lblidformapago.Text = Conversions.ToString(sqlDataReader[0]);
			}
			sqlDataReader.Close();
			text = "Update H Set j = '" + Tools.Encriptar(this.idformadepago.ToString().Trim()) + "'";
			sqlQuery_Conn.execQuery_conn(text);
		}

		// Token: 0x06000EDE RID: 3806 RVA: 0x0012BA48 File Offset: 0x00129E48
		private void ComboBoxEfectivo_SelectedIndexChanged(object sender, EventArgs e)
		{
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			SqlQuery sqlQuery = new SqlQuery();
			string text = Conversions.ToString(Operators.AddObject(Operators.AddObject("select idformadepago from formasdepago where descripcion = '", this.ComboBoxEfectivo.SelectedItem), "'"));
			SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery.execReader(text);
			while (sqlDataReader.Read())
			{
				this.idformadepago = Conversions.ToString(sqlDataReader[0]);
				this.lblidformapago.Text = Conversions.ToString(sqlDataReader[0]);
			}
			sqlDataReader.Close();
			text = "Update H Set i = '" + Tools.Encriptar(this.idformadepago.ToString().Trim()) + "'";
			sqlQuery_Conn.execQuery_conn(text);
		}

		// Token: 0x06000EDF RID: 3807 RVA: 0x0012BB04 File Offset: 0x00129F04
		private void ComboBoxVales_SelectedIndexChanged(object sender, EventArgs e)
		{
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			SqlQuery sqlQuery = new SqlQuery();
			string text = Conversions.ToString(Operators.AddObject(Operators.AddObject("select idformadepago from formasdepago where descripcion = '", this.ComboBoxVales.SelectedItem), "'"));
			SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery.execReader(text);
			while (sqlDataReader.Read())
			{
				this.idformadepago = Conversions.ToString(sqlDataReader[0]);
				this.lblidformapago.Text = Conversions.ToString(sqlDataReader[0]);
			}
			sqlDataReader.Close();
			text = "Update H Set k = '" + Tools.Encriptar(this.idformadepago.ToString().Trim()) + "'";
			sqlQuery_Conn.execQuery_conn(text);
		}

		// Token: 0x06000EE0 RID: 3808 RVA: 0x0012BBC0 File Offset: 0x00129FC0
		private void ComboBoxOtros_SelectedIndexChanged(object sender, EventArgs e)
		{
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			SqlQuery sqlQuery = new SqlQuery();
			string text = Conversions.ToString(Operators.AddObject(Operators.AddObject("select idformadepago from formasdepago where descripcion = '", this.ComboBoxOtros.SelectedItem), "'"));
			SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery.execReader(text);
			while (sqlDataReader.Read())
			{
				this.idformadepago = Conversions.ToString(sqlDataReader[0]);
				this.lblidformapago.Text = Conversions.ToString(sqlDataReader[0]);
			}
			sqlDataReader.Close();
			text = "Update H Set l = '" + Tools.Encriptar(this.idformadepago.ToString().Trim()) + "'";
			sqlQuery_Conn.execQuery_conn(text);
		}

		// Token: 0x06000EE1 RID: 3809 RVA: 0x000020A9 File Offset: 0x000004A9
		private void ComboBoxEfectivo_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06000EE2 RID: 3810 RVA: 0x000020A9 File Offset: 0x000004A9
		private void ComboBoxEfectivo_SelectedValueChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x06000EE3 RID: 3811 RVA: 0x00009943 File Offset: 0x00007D43
		private void PictureBoxEfectivo_Click(object sender, EventArgs e)
		{
			this.llenarcomboboxefectivo();
			this.PictureBoxEfectivo.Enabled = false;
			this.ComboBoxEfectivo.Enabled = true;
		}

		// Token: 0x06000EE4 RID: 3812 RVA: 0x00009967 File Offset: 0x00007D67
		private void PictureBoxTarjeta_Click(object sender, EventArgs e)
		{
			this.llenarcomboboxeTarjeta();
			this.PictureBoxTarjeta.Enabled = false;
			this.ComboBoxTarjeta.Enabled = true;
		}

		// Token: 0x06000EE5 RID: 3813 RVA: 0x0000998B File Offset: 0x00007D8B
		private void PictureBoxVales_Click(object sender, EventArgs e)
		{
			this.llenarcomboboxVales();
			this.PictureBoxVales.Enabled = false;
			this.ComboBoxVales.Enabled = true;
		}

		// Token: 0x06000EE6 RID: 3814 RVA: 0x000099AF File Offset: 0x00007DAF
		private void PictureOtros_Click(object sender, EventArgs e)
		{
			this.llenarcomboboxOtros();
			this.PictureOtros.Enabled = false;
			this.ComboBoxOtros.Enabled = true;
		}

		// Token: 0x06000EE7 RID: 3815 RVA: 0x000099D3 File Offset: 0x00007DD3
		private void PictureBox2formas_Click(object sender, EventArgs e)
		{
			this.llenarcombobo2FormasPago();
			this.PictureBox2formas.Enabled = false;
			this.ComboBox2Formas.Enabled = true;
		}

		// Token: 0x06000EE8 RID: 3816 RVA: 0x0012BC7C File Offset: 0x0012A07C
		private void ComboBox2Formas_SelectedIndexChanged(object sender, EventArgs e)
		{
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			SqlQuery sqlQuery = new SqlQuery();
			string text = Conversions.ToString(Operators.AddObject(Operators.AddObject("select idformadepago from formasdepago where descripcion = '", this.ComboBox2Formas.SelectedItem), "'"));
			SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery.execReader(text);
			while (sqlDataReader.Read())
			{
				this.idformadepago = Conversions.ToString(sqlDataReader[0]);
				this.lblidformapago.Text = Conversions.ToString(sqlDataReader[0]);
			}
			sqlDataReader.Close();
			text = "Update h Set m = '" + Tools.Encriptar(this.idformadepago.ToString().Trim()) + "'";
			sqlQuery_Conn.execQuery_conn(text);
		}

		// Token: 0x06000EE9 RID: 3817 RVA: 0x0012BD38 File Offset: 0x0012A138
		private void CheckBoxInventarios_CheckedChanged(object sender, EventArgs e)
		{
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			string text = "1";
			string text2 = "0";
			bool @checked = this.CheckBoxInventarios.Checked;
			if (@checked)
			{
				string text3 = "Update H set n='" + Tools.Encriptar(text.ToString().Trim()) + "'";
				sqlQuery_Conn.execQuery_conn(text3);
				this.lblAlmacenaInv.Visible = true;
				this.lblNoalmacenaInv.Visible = false;
			}
			bool flag = !this.CheckBoxInventarios.Checked;
			if (flag)
			{
				string text3 = "Update h set n='" + Tools.Encriptar(text2.ToString().Trim()) + "'";
				sqlQuery_Conn.execQuery_conn(text3);
				this.lblAlmacenaInv.Visible = false;
				this.lblNoalmacenaInv.Visible = true;
			}
		}

		// Token: 0x06000EEA RID: 3818 RVA: 0x0012BE08 File Offset: 0x0012A208
		public void llenarcomboboxefectivo1()
		{
			SqlQuery sqlQuery = new SqlQuery();
			string text = "select idformadepago , descripcion from formasdepago where tipo=1";
			SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery.execReader(text);
			while (sqlDataReader.Read())
			{
				string text2 = Conversions.ToString(sqlDataReader[0]);
				string text3 = Conversions.ToString(sqlDataReader[1]);
				this.ComboBoxEfectivoTicket.Items.Add(text3);
			}
			sqlDataReader.Close();
		}

		// Token: 0x06000EEB RID: 3819 RVA: 0x0012BE74 File Offset: 0x0012A274
		public void llenarcomboboxTarjeta1()
		{
			SqlQuery sqlQuery = new SqlQuery();
			string text = "select idformadepago , descripcion from formasdepago where tipo=2";
			SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery.execReader(text);
			while (sqlDataReader.Read())
			{
				string text2 = Conversions.ToString(sqlDataReader[0]);
				string text3 = Conversions.ToString(sqlDataReader[1]);
				this.ComboBoxTarjetaTicket.Items.Add(text3);
			}
			sqlDataReader.Close();
		}

		// Token: 0x06000EEC RID: 3820 RVA: 0x0012BEE0 File Offset: 0x0012A2E0
		public void llenarcomboboxVales1()
		{
			SqlQuery sqlQuery = new SqlQuery();
			string text = "select idformadepago , descripcion from formasdepago where tipo=3";
			SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery.execReader(text);
			while (sqlDataReader.Read())
			{
				string text2 = Conversions.ToString(sqlDataReader[0]);
				string text3 = Conversions.ToString(sqlDataReader[1]);
				this.ComboBoxValesTicket.Items.Add(text3);
			}
			sqlDataReader.Close();
		}

		// Token: 0x06000EED RID: 3821 RVA: 0x0012BF4C File Offset: 0x0012A34C
		public void llenarcomboboxOtros1()
		{
			SqlQuery sqlQuery = new SqlQuery();
			string text = "select idformadepago , descripcion from formasdepago where tipo=4";
			SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery.execReader(text);
			while (sqlDataReader.Read())
			{
				string text2 = Conversions.ToString(sqlDataReader[0]);
				string text3 = Conversions.ToString(sqlDataReader[1]);
				this.ComboBoxOtrosTicket.Items.Add(text3);
			}
			sqlDataReader.Close();
		}

		// Token: 0x06000EEE RID: 3822 RVA: 0x000099F7 File Offset: 0x00007DF7
		private void PictureBox6_Click(object sender, EventArgs e)
		{
			this.ComboBoxEfectivoTicket.Enabled = true;
			this.PictureBox6.Enabled = false;
			this.llenarcomboboxefectivo1();
		}

		// Token: 0x06000EEF RID: 3823 RVA: 0x00009A1B File Offset: 0x00007E1B
		private void PictureBox5_Click(object sender, EventArgs e)
		{
			this.PictureBox5.Enabled = false;
			this.ComboBoxTarjetaTicket.Enabled = true;
			this.llenarcomboboxTarjeta1();
		}

		// Token: 0x06000EF0 RID: 3824 RVA: 0x00009A3F File Offset: 0x00007E3F
		private void PictureBox4_Click(object sender, EventArgs e)
		{
			this.PictureBox4.Enabled = false;
			this.ComboBoxValesTicket.Enabled = true;
			this.llenarcomboboxVales1();
		}

		// Token: 0x06000EF1 RID: 3825 RVA: 0x00009A63 File Offset: 0x00007E63
		private void PictureBox3_Click(object sender, EventArgs e)
		{
			this.PictureBox3.Enabled = false;
			this.ComboBoxOtrosTicket.Enabled = true;
			this.llenarcomboboxOtros1();
		}

		// Token: 0x06000EF2 RID: 3826 RVA: 0x0012BFB8 File Offset: 0x0012A3B8
		private void ComboBoxEfectivoTicket_SelectedIndexChanged(object sender, EventArgs e)
		{
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			SqlQuery sqlQuery = new SqlQuery();
			string text = Conversions.ToString(Operators.AddObject(Operators.AddObject("select idformadepago from formasdepago where descripcion = '", this.ComboBoxEfectivoTicket.SelectedItem), "'"));
			SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery.execReader(text);
			while (sqlDataReader.Read())
			{
				string text2 = Conversions.ToString(sqlDataReader[0]);
				this.lbldiEfectivo.Text = Conversions.ToString(sqlDataReader[0]);
			}
			sqlDataReader.Close();
			text = "Update H Set O = '" + Tools.Encriptar(this.lbldiEfectivo.Text.Trim()) + "'";
			sqlQuery_Conn.execQuery_conn(text);
		}

		// Token: 0x06000EF3 RID: 3827 RVA: 0x0012C070 File Offset: 0x0012A470
		private void ComboBoxTarjetaTicket_SelectedIndexChanged(object sender, EventArgs e)
		{
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			SqlQuery sqlQuery = new SqlQuery();
			string text = Conversions.ToString(Operators.AddObject(Operators.AddObject("select idformadepago from formasdepago where descripcion = '", this.ComboBoxTarjetaTicket.SelectedItem), "'"));
			SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery.execReader(text);
			while (sqlDataReader.Read())
			{
				string text2 = Conversions.ToString(sqlDataReader[0]);
				this.lblidTarjeta.Text = Conversions.ToString(sqlDataReader[0]);
			}
			sqlDataReader.Close();
			text = "Update H Set p = '" + Tools.Encriptar(this.lblidTarjeta.Text.Trim()) + "'";
			sqlQuery_Conn.execQuery_conn(text);
		}

		// Token: 0x06000EF4 RID: 3828 RVA: 0x0012C128 File Offset: 0x0012A528
		private void ComboBoxValesTicket_SelectedIndexChanged(object sender, EventArgs e)
		{
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			SqlQuery sqlQuery = new SqlQuery();
			string text = Conversions.ToString(Operators.AddObject(Operators.AddObject("select idformadepago from formasdepago where descripcion = '", this.ComboBoxValesTicket.SelectedItem), "'"));
			SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery.execReader(text);
			while (sqlDataReader.Read())
			{
				string text2 = Conversions.ToString(sqlDataReader[0]);
				this.lblidVales.Text = Conversions.ToString(sqlDataReader[0]);
			}
			sqlDataReader.Close();
			text = "Update H Set q = '" + Tools.Encriptar(this.lblidVales.Text.Trim()) + "'";
			sqlQuery_Conn.execQuery_conn(text);
		}

		// Token: 0x06000EF5 RID: 3829 RVA: 0x0012C1E0 File Offset: 0x0012A5E0
		private void ComboBoxOtrosTicket_SelectedIndexChanged(object sender, EventArgs e)
		{
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			SqlQuery sqlQuery = new SqlQuery();
			string text = Conversions.ToString(Operators.AddObject(Operators.AddObject("select idformadepago from formasdepago where descripcion = '", this.ComboBoxOtrosTicket.SelectedItem), "'"));
			SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery.execReader(text);
			while (sqlDataReader.Read())
			{
				string text2 = Conversions.ToString(sqlDataReader[0]);
				this.lblidOtros.Text = Conversions.ToString(sqlDataReader[0]);
			}
			sqlDataReader.Close();
			text = "Update H Set r = '" + Tools.Encriptar(this.lblidOtros.Text.Trim()) + "'";
			sqlQuery_Conn.execQuery_conn(text);
		}

		// Token: 0x06000EF6 RID: 3830 RVA: 0x0012C298 File Offset: 0x0012A698
		private void CheckBoxContinuo_CheckedChanged(object sender, EventArgs e)
		{
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			string text = "1";
			string text2 = "0";
			bool @checked = this.CheckBoxContinuo.Checked;
			if (@checked)
			{
				string text3 = "Update H set ac='" + Tools.Encriptar(text2.ToString().Trim()) + "'";
				sqlQuery_Conn.execQuery_conn(text3);
				this.CheckBoxAleatorio.Checked = false;
				this.CheckBoxContinuo.Checked = true;
			}
			else
			{
				string text3 = "Update H set ac='" + Tools.Encriptar(text.ToString().Trim()) + "'";
				sqlQuery_Conn.execQuery_conn(text3);
				this.CheckBoxContinuo.Checked = false;
				this.CheckBoxAleatorio.Checked = true;
			}
		}

		// Token: 0x06000EF7 RID: 3831 RVA: 0x0012C354 File Offset: 0x0012A754
		private void CheckBoxAleatorio_CheckedChanged(object sender, EventArgs e)
		{
			string text = "1";
			string text2 = "0";
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			bool @checked = this.CheckBoxAleatorio.Checked;
			if (@checked)
			{
				string text3 = "Update h set ac='" + Tools.Encriptar(text.ToString().Trim()) + "'";
				sqlQuery_Conn.execQuery_conn(text3);
				this.CheckBoxContinuo.Checked = false;
				this.CheckBoxAleatorio.Checked = true;
			}
			else
			{
				string text3 = "Update h set ac='" + Tools.Encriptar(text2.ToString().Trim()) + "'";
				sqlQuery_Conn.execQuery_conn(text3);
				this.CheckBoxAleatorio.Checked = false;
				this.CheckBoxContinuo.Checked = true;
			}
		}

		// Token: 0x06000EF8 RID: 3832 RVA: 0x0012C410 File Offset: 0x0012A810
		private void CheckBox_SepararProductos_CheckedChanged(object sender, EventArgs e)
		{
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			string text = "1";
			string text2 = "0";
			bool @checked = this.CheckBox_SepararProductos.Checked;
			if (@checked)
			{
				string text3 = "Update H set an='" + Tools.Encriptar(text.ToString().Trim()) + "'";
				sqlQuery_Conn.execQuery_conn(text3);
				this.CheckBox_SepararProductos.Checked = true;
			}
			else
			{
				string text3 = "Update H set an='" + Tools.Encriptar(text2.ToString().Trim()) + "'";
				sqlQuery_Conn.execQuery_conn(text3);
				this.CheckBox_SepararProductos.Checked = false;
			}
		}

		// Token: 0x06000EF9 RID: 3833 RVA: 0x0012C4B0 File Offset: 0x0012A8B0
		private void ComboBoxTipoArchivo_SelectedIndexChanged(object sender, EventArgs e)
		{
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			SqlQuery sqlQuery = new SqlQuery();
			string text = this.ComboBoxTipoArchivo.Text;
			bool flag = this.TipoActulizarArchivoCombo == 1;
			if (flag)
			{
				string text2 = "UPDATE H set ao = '" + Tools.Encriptar(text).ToString().Trim() + "'";
				sqlQuery_Conn.execQuery_conn(text2);
			}
			bool flag2 = Operators.CompareString(text, "ARCHIVO REAL", false) == 0;
			if (flag2)
			{
				string text2 = "SELECT * FROM registro_licencias WHERE nombre = 'MANTENIMIENTOVENTAS'";
				SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery.execReader(text2);
				bool hasRows = sqlDataReader.HasRows;
				if (hasRows)
				{
					text2 = "DELETE FROM registro_licencias WHERE nombre = 'MANTENIMIENTOVENTAS' ";
					sqlQuery.execQuery(text2);
				}
			}
			bool flag3 = Operators.CompareString(text, "ARCHIVO FISCAL", false) == 0;
			if (flag3)
			{
				double num = 0.0;
				string text3 = "";
				string text2 = "SELECT TOP 1 idregistros FROM registro_licencias order by idregistros DESC";
				SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery.execReader(text2);
				bool flag4 = sqlDataReader.Read();
				if (flag4)
				{
					num = Conversions.ToDouble(sqlDataReader[0]);
					num += 1.0;
				}
				sqlDataReader.Close();
				text2 = "SELECT Distinct idempresa FROM Empresas";
				sqlDataReader = (SqlDataReader)sqlQuery.execReader(text2);
				bool flag5 = sqlDataReader.Read();
				if (flag5)
				{
					text3 = Conversions.ToString(sqlDataReader[0]);
				}
				sqlDataReader.Close();
				text2 = "SELECT * FROM registro_licencias WHERE nombre = 'MANTENIMIENTOVENTAS'";
				sqlDataReader = (SqlDataReader)sqlQuery.execReader(text2);
				bool hasRows2 = sqlDataReader.HasRows;
				if (!hasRows2)
				{
					text2 = string.Concat(new string[]
					{
						"INSERT INTO registro_licencias (idregistros,tipomodulo,nombre,fechacompra,numerofactura,numerocontrol,contraseniacontrol,tipolicencia,licencia,estaciones,idempresa,fecharegistro,seriesistema)\r\n                        VALUES \r\n                        ('",
						num.ToString(),
						"' ,\r\n                        '2',\r\n                        'MANTENIMIENTOVENTAS',\r\n                        '",
						DateTime.Now.ToString(Tools.strFormatoFechaLargo),
						"',\r\n                        'NS666',\r\n                        'L3k+391z8kPTeRYegvJ6NdzpcnKAVOa7WS7Prc6ZMj0=',\r\n                        'gf2lLVdcB4Oj8jEb6dBjAg==' ,\r\n                        '1',\r\n                        '0IaTofw9LtRRshDgX7Jnkw==' ,\r\n                        '10',\r\n                        '",
						text3,
						"',\r\n                        '",
						DateTime.Now.ToString(Tools.strFormatoFechaLargo),
						"',\r\n                        'SR10-00010-17360814500-MANTENIMIENTOVENTAS')"
					});
					sqlQuery.execQuery(text2);
				}
			}
		}

		// Token: 0x06000EFA RID: 3834 RVA: 0x000020A9 File Offset: 0x000004A9
		private void ComboBoxTipoArchivo_CausesValidationChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x06000EFB RID: 3835 RVA: 0x00009A87 File Offset: 0x00007E87
		private void ComboBoxTipoArchivo_Click(object sender, EventArgs e)
		{
			this.TipoActulizarArchivoCombo = 1;
		}

		// Token: 0x040006CF RID: 1743
		private string idformadepago;

		// Token: 0x040006D0 RID: 1744
		private string idDescripcionformapagodescripcion;

		// Token: 0x040006D1 RID: 1745
		private int TipoActulizarArchivoCombo;
	}
}

