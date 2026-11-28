using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Net;
using System.Net.Mail;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using ModuloAdicional.My;

namespace ModuloAdicional
{
	// Token: 0x02000024 RID: 36
	[DesignerGenerated]
	public partial class FrmRemplazarProductos : Form
	{
		// Token: 0x06000F18 RID: 3864 RVA: 0x0012D818 File Offset: 0x0012BC18
		public FrmRemplazarProductos()
		{
			base.Load += this.FrmRemplazarProductos_Load;
			this.dblPrecioProdSustituir = 0.0;
			this.dblPrecioPodAnterior = 0.0;
			this.InitializeComponent();
			Theme.Apply(this);
		}

		// Token: 0x1700064D RID: 1613
		// (get) Token: 0x06000F1B RID: 3867 RVA: 0x00009B09 File Offset: 0x00007F09
		// (set) Token: 0x06000F1C RID: 3868 RVA: 0x0013A78C File Offset: 0x00138B8C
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

		// Token: 0x1700064E RID: 1614
		// (get) Token: 0x06000F1D RID: 3869 RVA: 0x00009B13 File Offset: 0x00007F13
		// (set) Token: 0x06000F1E RID: 3870 RVA: 0x00009B1D File Offset: 0x00007F1D
		private Label _Label19;
		internal virtual Label Label19
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700064F RID: 1615
		// (get) Token: 0x06000F1F RID: 3871 RVA: 0x00009B26 File Offset: 0x00007F26
		// (set) Token: 0x06000F20 RID: 3872 RVA: 0x0013A7D0 File Offset: 0x00138BD0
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

		// Token: 0x17000650 RID: 1616
		// (get) Token: 0x06000F21 RID: 3873 RVA: 0x00009B30 File Offset: 0x00007F30
		// (set) Token: 0x06000F22 RID: 3874 RVA: 0x00009B3A File Offset: 0x00007F3A
		private GroupBox _groupPeriodo;
		internal virtual GroupBox groupPeriodo
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000651 RID: 1617
		// (get) Token: 0x06000F23 RID: 3875 RVA: 0x00009B43 File Offset: 0x00007F43
		// (set) Token: 0x06000F24 RID: 3876 RVA: 0x00009B4D File Offset: 0x00007F4D
		private Label _Label18;
		internal virtual Label Label18
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000652 RID: 1618
		// (get) Token: 0x06000F25 RID: 3877 RVA: 0x00009B56 File Offset: 0x00007F56
		// (set) Token: 0x06000F26 RID: 3878 RVA: 0x0013A814 File Offset: 0x00138C14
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

		// Token: 0x17000653 RID: 1619
		// (get) Token: 0x06000F27 RID: 3879 RVA: 0x00009B60 File Offset: 0x00007F60
		// (set) Token: 0x06000F28 RID: 3880 RVA: 0x00009B6A File Offset: 0x00007F6A
		private Label _Label17;
		internal virtual Label Label17
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000654 RID: 1620
		// (get) Token: 0x06000F29 RID: 3881 RVA: 0x00009B73 File Offset: 0x00007F73
		// (set) Token: 0x06000F2A RID: 3882 RVA: 0x0013A858 File Offset: 0x00138C58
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

		// Token: 0x17000655 RID: 1621
		// (get) Token: 0x06000F2B RID: 3883 RVA: 0x00009B7D File Offset: 0x00007F7D
		// (set) Token: 0x06000F2C RID: 3884 RVA: 0x00009B87 File Offset: 0x00007F87
		private DateTimePicker _dateHoraFin;
		internal virtual DateTimePicker dateHoraFin
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000656 RID: 1622
		// (get) Token: 0x06000F2D RID: 3885 RVA: 0x00009B90 File Offset: 0x00007F90
		// (set) Token: 0x06000F2E RID: 3886 RVA: 0x00009B9A File Offset: 0x00007F9A
		private DateTimePicker _dateHoraIni;
		internal virtual DateTimePicker dateHoraIni
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000657 RID: 1623
		// (get) Token: 0x06000F2F RID: 3887 RVA: 0x00009BA3 File Offset: 0x00007FA3
		// (set) Token: 0x06000F30 RID: 3888 RVA: 0x00009BAD File Offset: 0x00007FAD
		private DateTimePicker _dateFechaFin;
		internal virtual DateTimePicker dateFechaFin
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000658 RID: 1624
		// (get) Token: 0x06000F31 RID: 3889 RVA: 0x00009BB6 File Offset: 0x00007FB6
		// (set) Token: 0x06000F32 RID: 3890 RVA: 0x00009BC0 File Offset: 0x00007FC0
		private Label _Label3;
		internal virtual Label Label3
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000659 RID: 1625
		// (get) Token: 0x06000F33 RID: 3891 RVA: 0x00009BC9 File Offset: 0x00007FC9
		// (set) Token: 0x06000F34 RID: 3892 RVA: 0x00009BD3 File Offset: 0x00007FD3
		private DateTimePicker _dateFechaIni;
		internal virtual DateTimePicker dateFechaIni
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700065A RID: 1626
		// (get) Token: 0x06000F35 RID: 3893 RVA: 0x00009BDC File Offset: 0x00007FDC
		// (set) Token: 0x06000F36 RID: 3894 RVA: 0x00009BE6 File Offset: 0x00007FE6
		private Label _Label8;
		internal virtual Label Label8
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700065B RID: 1627
		// (get) Token: 0x06000F37 RID: 3895 RVA: 0x00009BEF File Offset: 0x00007FEF
		// (set) Token: 0x06000F38 RID: 3896 RVA: 0x00009BF9 File Offset: 0x00007FF9
		private ProgressBar _progBar;
		internal virtual ProgressBar progBar
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700065C RID: 1628
		// (get) Token: 0x06000F39 RID: 3897 RVA: 0x00009C02 File Offset: 0x00008002
		// (set) Token: 0x06000F3A RID: 3898 RVA: 0x00009C0C File Offset: 0x0000800C
		private GroupBox _groupParametros;
		internal virtual GroupBox groupParametros
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700065D RID: 1629
		// (get) Token: 0x06000F3B RID: 3899 RVA: 0x00009C15 File Offset: 0x00008015
		// (set) Token: 0x06000F3C RID: 3900 RVA: 0x00009C1F File Offset: 0x0000801F
		private GroupBox _GroupBox3;
		internal virtual GroupBox GroupBox3
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700065E RID: 1630
		// (get) Token: 0x06000F3D RID: 3901 RVA: 0x00009C28 File Offset: 0x00008028
		// (set) Token: 0x06000F3E RID: 3902 RVA: 0x00009C32 File Offset: 0x00008032
		private CheckBox _chkTarjCred;
		internal virtual CheckBox chkTarjCred
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700065F RID: 1631
		// (get) Token: 0x06000F3F RID: 3903 RVA: 0x00009C3B File Offset: 0x0000803B
		// (set) Token: 0x06000F40 RID: 3904 RVA: 0x00009C45 File Offset: 0x00008045
		private CheckBox _chkVales;
		internal virtual CheckBox chkVales
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000660 RID: 1632
		// (get) Token: 0x06000F41 RID: 3905 RVA: 0x00009C4E File Offset: 0x0000804E
		// (set) Token: 0x06000F42 RID: 3906 RVA: 0x00009C58 File Offset: 0x00008058
		private CheckBox _chkOtros;
		internal virtual CheckBox chkOtros
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000661 RID: 1633
		// (get) Token: 0x06000F43 RID: 3907 RVA: 0x00009C61 File Offset: 0x00008061
		// (set) Token: 0x06000F44 RID: 3908 RVA: 0x00009C6B File Offset: 0x0000806B
		private CheckBox _chkEfectivo;
		internal virtual CheckBox chkEfectivo
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000662 RID: 1634
		// (get) Token: 0x06000F45 RID: 3909 RVA: 0x00009C74 File Offset: 0x00008074
		// (set) Token: 0x06000F46 RID: 3910 RVA: 0x00009C7E File Offset: 0x0000807E
		private ComboBox _cmbxEmpresa;
		internal virtual ComboBox cmbxEmpresa
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000663 RID: 1635
		// (get) Token: 0x06000F47 RID: 3911 RVA: 0x00009C87 File Offset: 0x00008087
		// (set) Token: 0x06000F48 RID: 3912 RVA: 0x00009C91 File Offset: 0x00008091
		private Label _Label4;
		internal virtual Label Label4
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000664 RID: 1636
		// (get) Token: 0x06000F49 RID: 3913 RVA: 0x00009C9A File Offset: 0x0000809A
		// (set) Token: 0x06000F4A RID: 3914 RVA: 0x00009CA4 File Offset: 0x000080A4
		private ComboBox _cmbxTipo;
		internal virtual ComboBox cmbxTipo
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000665 RID: 1637
		// (get) Token: 0x06000F4B RID: 3915 RVA: 0x00009CAD File Offset: 0x000080AD
		// (set) Token: 0x06000F4C RID: 3916 RVA: 0x00009CB7 File Offset: 0x000080B7
		private Label _Label5;
		internal virtual Label Label5
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000666 RID: 1638
		// (get) Token: 0x06000F4D RID: 3917 RVA: 0x00009CC0 File Offset: 0x000080C0
		// (set) Token: 0x06000F4E RID: 3918 RVA: 0x00009CCA File Offset: 0x000080CA
		private Panel _Panel2;
		internal virtual Panel Panel2
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000667 RID: 1639
		// (get) Token: 0x06000F4F RID: 3919 RVA: 0x00009CD3 File Offset: 0x000080D3
		// (set) Token: 0x06000F50 RID: 3920 RVA: 0x0013A89C File Offset: 0x00138C9C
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
				DataGridViewCellEventHandler dataGridViewCellEventHandler = new DataGridViewCellEventHandler(this.dgvNotas_CellContentClick);
				DataGridViewCellEventHandler dataGridViewCellEventHandler2 = new DataGridViewCellEventHandler(this.dgvNotas_CellClick);
				DataGridViewCellEventHandler dataGridViewCellEventHandler3 = new DataGridViewCellEventHandler(this.dgvNotas_CellDoubleClick);
				DataGridViewEditingControlShowingEventHandler dataGridViewEditingControlShowingEventHandler = new DataGridViewEditingControlShowingEventHandler(this.dgvNotas_EditingControlShowing);
				DataGridViewCellEventHandler dataGridViewCellEventHandler4 = new DataGridViewCellEventHandler(this.dgvNotas_CellEndEdit);
				DataGridView dataGridView = this._dgvNotas;
				if (dataGridView != null)
				{
					dataGridView.CellContentClick -= dataGridViewCellEventHandler;
					dataGridView.CellClick -= dataGridViewCellEventHandler2;
					dataGridView.CellDoubleClick -= dataGridViewCellEventHandler3;
					dataGridView.EditingControlShowing -= dataGridViewEditingControlShowingEventHandler;
					dataGridView.CellEndEdit -= dataGridViewCellEventHandler4;
				}
				this._dgvNotas = value;
				dataGridView = this._dgvNotas;
				if (dataGridView != null)
				{
					dataGridView.CellContentClick += dataGridViewCellEventHandler;
					dataGridView.CellClick += dataGridViewCellEventHandler2;
					dataGridView.CellDoubleClick += dataGridViewCellEventHandler3;
					dataGridView.EditingControlShowing += dataGridViewEditingControlShowingEventHandler;
					dataGridView.CellEndEdit += dataGridViewCellEventHandler4;
				}
			}
		}

		// Token: 0x17000668 RID: 1640
		// (get) Token: 0x06000F51 RID: 3921 RVA: 0x00009CDD File Offset: 0x000080DD
		// (set) Token: 0x06000F52 RID: 3922 RVA: 0x00009CE7 File Offset: 0x000080E7
		private Panel _PanelChequesproductos;
		internal virtual Panel PanelChequesproductos
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000669 RID: 1641
		// (get) Token: 0x06000F53 RID: 3923 RVA: 0x00009CF0 File Offset: 0x000080F0
		// (set) Token: 0x06000F54 RID: 3924 RVA: 0x00009CFA File Offset: 0x000080FA
		private Panel _Panel4;
		internal virtual Panel Panel4
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700066A RID: 1642
		// (get) Token: 0x06000F55 RID: 3925 RVA: 0x00009D03 File Offset: 0x00008103
		// (set) Token: 0x06000F56 RID: 3926 RVA: 0x0013A95C File Offset: 0x00138D5C
		private DataGridView _DataGridCheques;
		internal virtual DataGridView DataGridCheques
		{
			[CompilerGenerated]
			get
			{
				return this._DataGridCheques;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				DataGridViewCellEventHandler dataGridViewCellEventHandler = new DataGridViewCellEventHandler(this.DataGridCheques_CellContentClick);
				DataGridViewCellEventHandler dataGridViewCellEventHandler2 = new DataGridViewCellEventHandler(this.DataGridCheques_CellClick);
				DataGridView dataGridView = this._DataGridCheques;
				if (dataGridView != null)
				{
					dataGridView.CellContentClick -= dataGridViewCellEventHandler;
					dataGridView.CellClick -= dataGridViewCellEventHandler2;
				}
				this._DataGridCheques = value;
				dataGridView = this._DataGridCheques;
				if (dataGridView != null)
				{
					dataGridView.CellContentClick += dataGridViewCellEventHandler;
					dataGridView.CellClick += dataGridViewCellEventHandler2;
				}
			}
		}

		// Token: 0x1700066B RID: 1643
		// (get) Token: 0x06000F57 RID: 3927 RVA: 0x00009D0D File Offset: 0x0000810D
		// (set) Token: 0x06000F58 RID: 3928 RVA: 0x00009D17 File Offset: 0x00008117
		private Panel _Panel3;
		internal virtual Panel Panel3
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700066C RID: 1644
		// (get) Token: 0x06000F59 RID: 3929 RVA: 0x00009D20 File Offset: 0x00008120
		// (set) Token: 0x06000F5A RID: 3930 RVA: 0x00009D2A File Offset: 0x0000812A
		private Label _Label1;
		internal virtual Label Label1
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700066D RID: 1645
		// (get) Token: 0x06000F5B RID: 3931 RVA: 0x00009D33 File Offset: 0x00008133
		// (set) Token: 0x06000F5C RID: 3932 RVA: 0x0013A9BC File Offset: 0x00138DBC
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

		// Token: 0x1700066E RID: 1646
		// (get) Token: 0x06000F5D RID: 3933 RVA: 0x00009D3D File Offset: 0x0000813D
		// (set) Token: 0x06000F5E RID: 3934 RVA: 0x00009D47 File Offset: 0x00008147
		private Label _lblidproducto;
		internal virtual Label lblidproducto
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700066F RID: 1647
		// (get) Token: 0x06000F5F RID: 3935 RVA: 0x00009D50 File Offset: 0x00008150
		// (set) Token: 0x06000F60 RID: 3936 RVA: 0x0013AA00 File Offset: 0x00138E00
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

		// Token: 0x17000670 RID: 1648
		// (get) Token: 0x06000F61 RID: 3937 RVA: 0x00009D5A File Offset: 0x0000815A
		// (set) Token: 0x06000F62 RID: 3938 RVA: 0x00009D64 File Offset: 0x00008164
		private Label _label2;
		internal virtual Label label2
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000671 RID: 1649
		// (get) Token: 0x06000F63 RID: 3939 RVA: 0x00009D6D File Offset: 0x0000816D
		// (set) Token: 0x06000F64 RID: 3940 RVA: 0x00009D77 File Offset: 0x00008177
		private CheckBox _chkFacturada;
		internal virtual CheckBox chkFacturada
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000672 RID: 1650
		// (get) Token: 0x06000F65 RID: 3941 RVA: 0x00009D80 File Offset: 0x00008180
		// (set) Token: 0x06000F66 RID: 3942 RVA: 0x00009D8A File Offset: 0x0000818A
		private Label _lblidProdNew;
		internal virtual Label lblidProdNew
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000673 RID: 1651
		// (get) Token: 0x06000F67 RID: 3943 RVA: 0x00009D93 File Offset: 0x00008193
		// (set) Token: 0x06000F68 RID: 3944 RVA: 0x00009D9D File Offset: 0x0000819D
		private Label _lnlnumerodefila;
		internal virtual Label lnlnumerodefila
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000674 RID: 1652
		// (get) Token: 0x06000F69 RID: 3945 RVA: 0x00009DA6 File Offset: 0x000081A6
		// (set) Token: 0x06000F6A RID: 3946 RVA: 0x00009DB0 File Offset: 0x000081B0
		private Panel _PanelAplicar;
		internal virtual Panel PanelAplicar
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000675 RID: 1653
		// (get) Token: 0x06000F6B RID: 3947 RVA: 0x00009DB9 File Offset: 0x000081B9
		// (set) Token: 0x06000F6C RID: 3948 RVA: 0x00009DC3 File Offset: 0x000081C3
		private Label _Label25;
		internal virtual Label Label25
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000676 RID: 1654
		// (get) Token: 0x06000F6D RID: 3949 RVA: 0x00009DCC File Offset: 0x000081CC
		// (set) Token: 0x06000F6E RID: 3950 RVA: 0x00009DD6 File Offset: 0x000081D6
		private TextBox _txtPropinasNuevo;
		internal virtual TextBox txtPropinasNuevo
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000677 RID: 1655
		// (get) Token: 0x06000F6F RID: 3951 RVA: 0x00009DDF File Offset: 0x000081DF
		// (set) Token: 0x06000F70 RID: 3952 RVA: 0x00009DE9 File Offset: 0x000081E9
		private Label _lbldifvales;
		internal virtual Label lbldifvales
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000678 RID: 1656
		// (get) Token: 0x06000F71 RID: 3953 RVA: 0x00009DF2 File Offset: 0x000081F2
		// (set) Token: 0x06000F72 RID: 3954 RVA: 0x00009DFC File Offset: 0x000081FC
		private TextBox _txtdifvales;
		internal virtual TextBox txtdifvales
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000679 RID: 1657
		// (get) Token: 0x06000F73 RID: 3955 RVA: 0x00009E05 File Offset: 0x00008205
		// (set) Token: 0x06000F74 RID: 3956 RVA: 0x00009E0F File Offset: 0x0000820F
		private Label _lbldifotros;
		internal virtual Label lbldifotros
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700067A RID: 1658
		// (get) Token: 0x06000F75 RID: 3957 RVA: 0x00009E18 File Offset: 0x00008218
		// (set) Token: 0x06000F76 RID: 3958 RVA: 0x00009E22 File Offset: 0x00008222
		private TextBox _txtdifotros;
		internal virtual TextBox txtdifotros
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700067B RID: 1659
		// (get) Token: 0x06000F77 RID: 3959 RVA: 0x00009E2B File Offset: 0x0000822B
		// (set) Token: 0x06000F78 RID: 3960 RVA: 0x00009E35 File Offset: 0x00008235
		private Label _lbldifTarjeta;
		internal virtual Label lbldifTarjeta
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700067C RID: 1660
		// (get) Token: 0x06000F79 RID: 3961 RVA: 0x00009E3E File Offset: 0x0000823E
		// (set) Token: 0x06000F7A RID: 3962 RVA: 0x00009E48 File Offset: 0x00008248
		private TextBox _txtDifTarjeta;
		internal virtual TextBox txtDifTarjeta
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700067D RID: 1661
		// (get) Token: 0x06000F7B RID: 3963 RVA: 0x00009E51 File Offset: 0x00008251
		// (set) Token: 0x06000F7C RID: 3964 RVA: 0x00009E5B File Offset: 0x0000825B
		private Label _lblventaenVales;
		internal virtual Label lblventaenVales
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700067E RID: 1662
		// (get) Token: 0x06000F7D RID: 3965 RVA: 0x00009E64 File Offset: 0x00008264
		// (set) Token: 0x06000F7E RID: 3966 RVA: 0x00009E6E File Offset: 0x0000826E
		private TextBox _txtVales;
		internal virtual TextBox txtVales
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700067F RID: 1663
		// (get) Token: 0x06000F7F RID: 3967 RVA: 0x00009E77 File Offset: 0x00008277
		// (set) Token: 0x06000F80 RID: 3968 RVA: 0x00009E81 File Offset: 0x00008281
		private Label _lblventaenotros;
		internal virtual Label lblventaenotros
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000680 RID: 1664
		// (get) Token: 0x06000F81 RID: 3969 RVA: 0x00009E8A File Offset: 0x0000828A
		// (set) Token: 0x06000F82 RID: 3970 RVA: 0x00009E94 File Offset: 0x00008294
		private TextBox _txtVentasOtros;
		internal virtual TextBox txtVentasOtros
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000681 RID: 1665
		// (get) Token: 0x06000F83 RID: 3971 RVA: 0x00009E9D File Offset: 0x0000829D
		// (set) Token: 0x06000F84 RID: 3972 RVA: 0x00009EA7 File Offset: 0x000082A7
		private Label _lblVentaentarjeta;
		internal virtual Label lblVentaentarjeta
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000682 RID: 1666
		// (get) Token: 0x06000F85 RID: 3973 RVA: 0x00009EB0 File Offset: 0x000082B0
		// (set) Token: 0x06000F86 RID: 3974 RVA: 0x00009EBA File Offset: 0x000082BA
		private TextBox _txtVentaTarjeta;
		internal virtual TextBox txtVentaTarjeta
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000683 RID: 1667
		// (get) Token: 0x06000F87 RID: 3975 RVA: 0x00009EC3 File Offset: 0x000082C3
		// (set) Token: 0x06000F88 RID: 3976 RVA: 0x00009ECD File Offset: 0x000082CD
		private Label _lblventasinfacturar;
		internal virtual Label lblventasinfacturar
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000684 RID: 1668
		// (get) Token: 0x06000F89 RID: 3977 RVA: 0x00009ED6 File Offset: 0x000082D6
		// (set) Token: 0x06000F8A RID: 3978 RVA: 0x00009EE0 File Offset: 0x000082E0
		private TextBox _txtventasinfacturar;
		internal virtual TextBox txtventasinfacturar
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000685 RID: 1669
		// (get) Token: 0x06000F8B RID: 3979 RVA: 0x00009EE9 File Offset: 0x000082E9
		// (set) Token: 0x06000F8C RID: 3980 RVA: 0x00009EF3 File Offset: 0x000082F3
		private Label _Label24;
		internal virtual Label Label24
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000686 RID: 1670
		// (get) Token: 0x06000F8D RID: 3981 RVA: 0x00009EFC File Offset: 0x000082FC
		// (set) Token: 0x06000F8E RID: 3982 RVA: 0x00009F06 File Offset: 0x00008306
		private TextBox _txtVentaFacturada;
		internal virtual TextBox txtVentaFacturada
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000687 RID: 1671
		// (get) Token: 0x06000F8F RID: 3983 RVA: 0x00009F0F File Offset: 0x0000830F
		// (set) Token: 0x06000F90 RID: 3984 RVA: 0x00009F19 File Offset: 0x00008319
		private Label _Label22;
		internal virtual Label Label22
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000688 RID: 1672
		// (get) Token: 0x06000F91 RID: 3985 RVA: 0x00009F22 File Offset: 0x00008322
		// (set) Token: 0x06000F92 RID: 3986 RVA: 0x00009F2C File Offset: 0x0000832C
		private TextBox _txtDepositos;
		internal virtual TextBox txtDepositos
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000689 RID: 1673
		// (get) Token: 0x06000F93 RID: 3987 RVA: 0x00009F35 File Offset: 0x00008335
		// (set) Token: 0x06000F94 RID: 3988 RVA: 0x00009F3F File Offset: 0x0000833F
		private Label _Label21;
		internal virtual Label Label21
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700068A RID: 1674
		// (get) Token: 0x06000F95 RID: 3989 RVA: 0x00009F48 File Offset: 0x00008348
		// (set) Token: 0x06000F96 RID: 3990 RVA: 0x00009F52 File Offset: 0x00008352
		private TextBox _txtretirostotal;
		internal virtual TextBox txtretirostotal
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700068B RID: 1675
		// (get) Token: 0x06000F97 RID: 3991 RVA: 0x00009F5B File Offset: 0x0000835B
		// (set) Token: 0x06000F98 RID: 3992 RVA: 0x00009F65 File Offset: 0x00008365
		private Label _Label20;
		internal virtual Label Label20
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700068C RID: 1676
		// (get) Token: 0x06000F99 RID: 3993 RVA: 0x00009F6E File Offset: 0x0000836E
		// (set) Token: 0x06000F9A RID: 3994 RVA: 0x00009F78 File Offset: 0x00008378
		private TextBox _txtTotalPropinas;
		internal virtual TextBox txtTotalPropinas
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700068D RID: 1677
		// (get) Token: 0x06000F9B RID: 3995 RVA: 0x00009F81 File Offset: 0x00008381
		// (set) Token: 0x06000F9C RID: 3996 RVA: 0x00009F8B File Offset: 0x0000838B
		private TextBox _txtCuentasModificar;
		internal virtual TextBox txtCuentasModificar
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700068E RID: 1678
		// (get) Token: 0x06000F9D RID: 3997 RVA: 0x00009F94 File Offset: 0x00008394
		// (set) Token: 0x06000F9E RID: 3998 RVA: 0x00009F9E File Offset: 0x0000839E
		private Label _Label12;
		internal virtual Label Label12
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700068F RID: 1679
		// (get) Token: 0x06000F9F RID: 3999 RVA: 0x00009FA7 File Offset: 0x000083A7
		// (set) Token: 0x06000FA0 RID: 4000 RVA: 0x00009FB1 File Offset: 0x000083B1
		private TextBox _txtCuentasTotal;
		internal virtual TextBox txtCuentasTotal
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000690 RID: 1680
		// (get) Token: 0x06000FA1 RID: 4001 RVA: 0x00009FBA File Offset: 0x000083BA
		// (set) Token: 0x06000FA2 RID: 4002 RVA: 0x00009FC4 File Offset: 0x000083C4
		private Label _Label11;
		internal virtual Label Label11
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000691 RID: 1681
		// (get) Token: 0x06000FA3 RID: 4003 RVA: 0x00009FCD File Offset: 0x000083CD
		// (set) Token: 0x06000FA4 RID: 4004 RVA: 0x00009FD7 File Offset: 0x000083D7
		private TextBox _txtDifPorcen;
		internal virtual TextBox txtDifPorcen
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000692 RID: 1682
		// (get) Token: 0x06000FA5 RID: 4005 RVA: 0x00009FE0 File Offset: 0x000083E0
		// (set) Token: 0x06000FA6 RID: 4006 RVA: 0x00009FEA File Offset: 0x000083EA
		private Label _Label9;
		internal virtual Label Label9
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000693 RID: 1683
		// (get) Token: 0x06000FA7 RID: 4007 RVA: 0x00009FF3 File Offset: 0x000083F3
		// (set) Token: 0x06000FA8 RID: 4008 RVA: 0x00009FFD File Offset: 0x000083FD
		private TextBox _txtEfectivoAnt;
		internal virtual TextBox txtEfectivoAnt
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000694 RID: 1684
		// (get) Token: 0x06000FA9 RID: 4009 RVA: 0x0000A006 File Offset: 0x00008406
		// (set) Token: 0x06000FAA RID: 4010 RVA: 0x0000A010 File Offset: 0x00008410
		private TextBox _txtEfectivoCaja;
		internal virtual TextBox txtEfectivoCaja
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000695 RID: 1685
		// (get) Token: 0x06000FAB RID: 4011 RVA: 0x0000A019 File Offset: 0x00008419
		// (set) Token: 0x06000FAC RID: 4012 RVA: 0x0000A023 File Offset: 0x00008423
		private Label _Label13;
		internal virtual Label Label13
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000696 RID: 1686
		// (get) Token: 0x06000FAD RID: 4013 RVA: 0x0000A02C File Offset: 0x0000842C
		// (set) Token: 0x06000FAE RID: 4014 RVA: 0x0000A036 File Offset: 0x00008436
		private Label _Label10;
		internal virtual Label Label10
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000697 RID: 1687
		// (get) Token: 0x06000FAF RID: 4015 RVA: 0x0000A03F File Offset: 0x0000843F
		// (set) Token: 0x06000FB0 RID: 4016 RVA: 0x0000A049 File Offset: 0x00008449
		private TextBox _txtDifImporte;
		internal virtual TextBox txtDifImporte
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000698 RID: 1688
		// (get) Token: 0x06000FB1 RID: 4017 RVA: 0x0000A052 File Offset: 0x00008452
		// (set) Token: 0x06000FB2 RID: 4018 RVA: 0x0000A05C File Offset: 0x0000845C
		private TextBox _txtEfectivoFiscal;
		internal virtual TextBox txtEfectivoFiscal
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000699 RID: 1689
		// (get) Token: 0x06000FB3 RID: 4019 RVA: 0x0000A065 File Offset: 0x00008465
		// (set) Token: 0x06000FB4 RID: 4020 RVA: 0x0000A06F File Offset: 0x0000846F
		private Label _Label14;
		internal virtual Label Label14
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700069A RID: 1690
		// (get) Token: 0x06000FB5 RID: 4021 RVA: 0x0000A078 File Offset: 0x00008478
		// (set) Token: 0x06000FB6 RID: 4022 RVA: 0x0000A082 File Offset: 0x00008482
		private Label _Label16;
		internal virtual Label Label16
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700069B RID: 1691
		// (get) Token: 0x06000FB7 RID: 4023 RVA: 0x0000A08B File Offset: 0x0000848B
		// (set) Token: 0x06000FB8 RID: 4024 RVA: 0x0000A095 File Offset: 0x00008495
		private TextBox _txtImpNuevo;
		internal virtual TextBox txtImpNuevo
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700069C RID: 1692
		// (get) Token: 0x06000FB9 RID: 4025 RVA: 0x0000A09E File Offset: 0x0000849E
		// (set) Token: 0x06000FBA RID: 4026 RVA: 0x0000A0A8 File Offset: 0x000084A8
		private TextBox _txtImpAnterior;
		internal virtual TextBox txtImpAnterior
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700069D RID: 1693
		// (get) Token: 0x06000FBB RID: 4027 RVA: 0x0000A0B1 File Offset: 0x000084B1
		// (set) Token: 0x06000FBC RID: 4028 RVA: 0x0000A0BB File Offset: 0x000084BB
		private Label _Label15;
		internal virtual Label Label15
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700069E RID: 1694
		// (get) Token: 0x06000FBD RID: 4029 RVA: 0x0000A0C4 File Offset: 0x000084C4
		// (set) Token: 0x06000FBE RID: 4030 RVA: 0x0013AA60 File Offset: 0x00138E60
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

		// Token: 0x1700069F RID: 1695
		// (get) Token: 0x06000FBF RID: 4031 RVA: 0x0000A0CE File Offset: 0x000084CE
		// (set) Token: 0x06000FC0 RID: 4032 RVA: 0x0013AAA4 File Offset: 0x00138EA4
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

		// Token: 0x170006A0 RID: 1696
		// (get) Token: 0x06000FC1 RID: 4033 RVA: 0x0000A0D8 File Offset: 0x000084D8
		// (set) Token: 0x06000FC2 RID: 4034 RVA: 0x0000A0E2 File Offset: 0x000084E2
		private Panel _PanelAsignarProducto;
		internal virtual Panel PanelAsignarProducto
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170006A1 RID: 1697
		// (get) Token: 0x06000FC3 RID: 4035 RVA: 0x0000A0EB File Offset: 0x000084EB
		// (set) Token: 0x06000FC4 RID: 4036 RVA: 0x0000A0F5 File Offset: 0x000084F5
		private Panel _Panel8;
		internal virtual Panel Panel8
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170006A2 RID: 1698
		// (get) Token: 0x06000FC5 RID: 4037 RVA: 0x0000A0FE File Offset: 0x000084FE
		// (set) Token: 0x06000FC6 RID: 4038 RVA: 0x0013AAE8 File Offset: 0x00138EE8
		private DataGridView _dgvProdNuevos;
		internal virtual DataGridView dgvProdNuevos
		{
			[CompilerGenerated]
			get
			{
				return this._dgvProdNuevos;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				DataGridViewCellEventHandler dataGridViewCellEventHandler = new DataGridViewCellEventHandler(this.dgvProdNuevos_CellClick);
				DataGridViewCellEventHandler dataGridViewCellEventHandler2 = new DataGridViewCellEventHandler(this.dgvProdNuevos_CellContentClick_1);
				DataGridViewCellEventHandler dataGridViewCellEventHandler3 = new DataGridViewCellEventHandler(this.dgvProdNuevos_CellDoubleClick);
				DataGridView dataGridView = this._dgvProdNuevos;
				if (dataGridView != null)
				{
					dataGridView.CellClick -= dataGridViewCellEventHandler;
					dataGridView.CellContentClick -= dataGridViewCellEventHandler2;
					dataGridView.CellDoubleClick -= dataGridViewCellEventHandler3;
				}
				this._dgvProdNuevos = value;
				dataGridView = this._dgvProdNuevos;
				if (dataGridView != null)
				{
					dataGridView.CellClick += dataGridViewCellEventHandler;
					dataGridView.CellContentClick += dataGridViewCellEventHandler2;
					dataGridView.CellDoubleClick += dataGridViewCellEventHandler3;
				}
			}
		}

		// Token: 0x170006A3 RID: 1699
		// (get) Token: 0x06000FC7 RID: 4039 RVA: 0x0000A108 File Offset: 0x00008508
		// (set) Token: 0x06000FC8 RID: 4040 RVA: 0x0000A112 File Offset: 0x00008512
		private Panel _Panel7;
		internal virtual Panel Panel7
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170006A4 RID: 1700
		// (get) Token: 0x06000FC9 RID: 4041 RVA: 0x0000A11B File Offset: 0x0000851B
		// (set) Token: 0x06000FCA RID: 4042 RVA: 0x0013AB64 File Offset: 0x00138F64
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

		// Token: 0x170006A5 RID: 1701
		// (get) Token: 0x06000FCB RID: 4043 RVA: 0x0000A125 File Offset: 0x00008525
		// (set) Token: 0x06000FCC RID: 4044 RVA: 0x0000A12F File Offset: 0x0000852F
		private Panel _Panel6;
		internal virtual Panel Panel6
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170006A6 RID: 1702
		// (get) Token: 0x06000FCD RID: 4045 RVA: 0x0000A138 File Offset: 0x00008538
		// (set) Token: 0x06000FCE RID: 4046 RVA: 0x0000A142 File Offset: 0x00008542
		private Label _lblContarfilas;
		internal virtual Label lblContarfilas
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170006A7 RID: 1703
		// (get) Token: 0x06000FCF RID: 4047 RVA: 0x0000A14B File Offset: 0x0000854B
		// (set) Token: 0x06000FD0 RID: 4048 RVA: 0x0013ABA8 File Offset: 0x00138FA8
		private TextBox _txtBuscarProdNuevo;
		internal virtual TextBox txtBuscarProdNuevo
		{
			[CompilerGenerated]
			get
			{
				return this._txtBuscarProdNuevo;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.txtBuscarProdNuevo_TextChanged);
				TextBox textBox = this._txtBuscarProdNuevo;
				if (textBox != null)
				{
					textBox.TextChanged -= eventHandler;
				}
				this._txtBuscarProdNuevo = value;
				textBox = this._txtBuscarProdNuevo;
				if (textBox != null)
				{
					textBox.TextChanged += eventHandler;
				}
			}
		}

		// Token: 0x170006A8 RID: 1704
		// (get) Token: 0x06000FD1 RID: 4049 RVA: 0x0000A155 File Offset: 0x00008555
		// (set) Token: 0x06000FD2 RID: 4050 RVA: 0x0000A15F File Offset: 0x0000855F
		private Label _Label6;
		internal virtual Label Label6
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170006A9 RID: 1705
		// (get) Token: 0x06000FD3 RID: 4051 RVA: 0x0000A168 File Offset: 0x00008568
		// (set) Token: 0x06000FD4 RID: 4052 RVA: 0x0013ABEC File Offset: 0x00138FEC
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
				EventHandler eventHandler = new EventHandler(this.PictureBox5_Click_1);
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

		// Token: 0x170006AA RID: 1706
		// (get) Token: 0x06000FD5 RID: 4053 RVA: 0x0000A172 File Offset: 0x00008572
		// (set) Token: 0x06000FD6 RID: 4054 RVA: 0x0000A17C File Offset: 0x0000857C
		private Label _Label7;
		internal virtual Label Label7
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170006AB RID: 1707
		// (get) Token: 0x06000FD7 RID: 4055 RVA: 0x0000A185 File Offset: 0x00008585
		// (set) Token: 0x06000FD8 RID: 4056 RVA: 0x0000A18F File Offset: 0x0000858F
		private Panel _Panel5;
		internal virtual Panel Panel5
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170006AC RID: 1708
		// (get) Token: 0x06000FD9 RID: 4057 RVA: 0x0000A198 File Offset: 0x00008598
		// (set) Token: 0x06000FDA RID: 4058 RVA: 0x0000A1A2 File Offset: 0x000085A2
		private Label _Label26;
		internal virtual Label Label26
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170006AD RID: 1709
		// (get) Token: 0x06000FDB RID: 4059 RVA: 0x0000A1AB File Offset: 0x000085AB
		// (set) Token: 0x06000FDC RID: 4060 RVA: 0x0000A1B5 File Offset: 0x000085B5
		private Panel _Panel9;
		internal virtual Panel Panel9
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170006AE RID: 1710
		// (get) Token: 0x06000FDD RID: 4061 RVA: 0x0000A1BE File Offset: 0x000085BE
		// (set) Token: 0x06000FDE RID: 4062 RVA: 0x0000A1C8 File Offset: 0x000085C8
		private Label _Label27;
		internal virtual Label Label27
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170006AF RID: 1711
		// (get) Token: 0x06000FDF RID: 4063 RVA: 0x0000A1D1 File Offset: 0x000085D1
		// (set) Token: 0x06000FE0 RID: 4064 RVA: 0x0000A1DB File Offset: 0x000085DB
		private Panel _Panel10;
		internal virtual Panel Panel10
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170006B0 RID: 1712
		// (get) Token: 0x06000FE1 RID: 4065 RVA: 0x0000A1E4 File Offset: 0x000085E4
		// (set) Token: 0x06000FE2 RID: 4066 RVA: 0x0000A1EE File Offset: 0x000085EE
		private Label _lblidprod;
		internal virtual Label lblidprod
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170006B1 RID: 1713
		// (get) Token: 0x06000FE3 RID: 4067 RVA: 0x0000A1F7 File Offset: 0x000085F7
		// (set) Token: 0x06000FE4 RID: 4068 RVA: 0x0000A201 File Offset: 0x00008601
		private CheckBox _chkEliminaProp;
		internal virtual CheckBox chkEliminaProp
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170006B2 RID: 1714
		// (get) Token: 0x06000FE5 RID: 4069 RVA: 0x0000A20A File Offset: 0x0000860A
		// (set) Token: 0x06000FE6 RID: 4070 RVA: 0x0000A214 File Offset: 0x00008614
		private CheckBox _chkEliminaRet;
		internal virtual CheckBox chkEliminaRet
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170006B3 RID: 1715
		// (get) Token: 0x06000FE7 RID: 4071 RVA: 0x0000A21D File Offset: 0x0000861D
		// (set) Token: 0x06000FE8 RID: 4072 RVA: 0x0000A227 File Offset: 0x00008627
		private CheckBox _CheckBoxfondocaja;
		internal virtual CheckBox CheckBoxfondocaja
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170006B4 RID: 1716
		// (get) Token: 0x06000FE9 RID: 4073 RVA: 0x0000A230 File Offset: 0x00008630
		// (set) Token: 0x06000FEA RID: 4074 RVA: 0x0000A23A File Offset: 0x0000863A
		private Label _lblfondoincial;
		internal virtual Label lblfondoincial
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170006B5 RID: 1717
		// (get) Token: 0x06000FEB RID: 4075 RVA: 0x0000A243 File Offset: 0x00008643
		// (set) Token: 0x06000FEC RID: 4076 RVA: 0x0013AC30 File Offset: 0x00139030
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

		// Token: 0x170006B6 RID: 1718
		// (get) Token: 0x06000FED RID: 4077 RVA: 0x0000A24D File Offset: 0x0000864D
		// (set) Token: 0x06000FEE RID: 4078 RVA: 0x0000A257 File Offset: 0x00008657
		private DataGridView _DataGridProductosElimiminar;
		internal virtual DataGridView DataGridProductosElimiminar
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170006B7 RID: 1719
		// (get) Token: 0x06000FEF RID: 4079 RVA: 0x0000A260 File Offset: 0x00008660
		// (set) Token: 0x06000FF0 RID: 4080 RVA: 0x0000A26A File Offset: 0x0000866A
		private ComboBox _cmbxSerie;
		internal virtual ComboBox cmbxSerie
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170006B8 RID: 1720
		// (get) Token: 0x06000FF1 RID: 4081 RVA: 0x0000A273 File Offset: 0x00008673
		// (set) Token: 0x06000FF2 RID: 4082 RVA: 0x0000A27D File Offset: 0x0000867D
		private Label _Label54;
		internal virtual Label Label54
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170006B9 RID: 1721
		// (get) Token: 0x06000FF3 RID: 4083 RVA: 0x0000A286 File Offset: 0x00008686
		// (set) Token: 0x06000FF4 RID: 4084 RVA: 0x0000A290 File Offset: 0x00008690
		private Label _lblfechayhora;
		internal virtual Label lblfechayhora
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170006BA RID: 1722
		// (get) Token: 0x06000FF5 RID: 4085 RVA: 0x0000A299 File Offset: 0x00008699
		// (set) Token: 0x06000FF6 RID: 4086 RVA: 0x0013AC74 File Offset: 0x00139074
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

		// Token: 0x170006BB RID: 1723
		// (get) Token: 0x06000FF7 RID: 4087 RVA: 0x0000A2A3 File Offset: 0x000086A3
		// (set) Token: 0x06000FF8 RID: 4088 RVA: 0x0000A2AD File Offset: 0x000086AD
		private Label _lblidturnodelticket;
		internal virtual Label lblidturnodelticket
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170006BC RID: 1724
		// (get) Token: 0x06000FF9 RID: 4089 RVA: 0x0000A2B6 File Offset: 0x000086B6
		// (set) Token: 0x06000FFA RID: 4090 RVA: 0x0000A2C0 File Offset: 0x000086C0
		private Label _lblidproductonew;
		internal virtual Label lblidproductonew
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170006BD RID: 1725
		// (get) Token: 0x06000FFB RID: 4091 RVA: 0x0000A2C9 File Offset: 0x000086C9
		// (set) Token: 0x06000FFC RID: 4092 RVA: 0x0013ACB8 File Offset: 0x001390B8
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

		// Token: 0x170006BE RID: 1726
		// (get) Token: 0x06000FFD RID: 4093 RVA: 0x0000A2D3 File Offset: 0x000086D3
		// (set) Token: 0x06000FFE RID: 4094 RVA: 0x0000A2DD File Offset: 0x000086DD
		private Panel _Panel13;
		internal virtual Panel Panel13
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170006BF RID: 1727
		// (get) Token: 0x06000FFF RID: 4095 RVA: 0x0000A2E6 File Offset: 0x000086E6
		// (set) Token: 0x06001000 RID: 4096 RVA: 0x0013ACFC File Offset: 0x001390FC
		private PictureBox _PictureBox9;
		internal virtual PictureBox PictureBox9
		{
			[CompilerGenerated]
			get
			{
				return this._PictureBox9;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.PictureBox9_Click);
				PictureBox pictureBox = this._PictureBox9;
				if (pictureBox != null)
				{
					pictureBox.Click -= eventHandler;
				}
				this._PictureBox9 = value;
				pictureBox = this._PictureBox9;
				if (pictureBox != null)
				{
					pictureBox.Click += eventHandler;
				}
			}
		}

		// Token: 0x170006C0 RID: 1728
		// (get) Token: 0x06001001 RID: 4097 RVA: 0x0000A2F0 File Offset: 0x000086F0
		// (set) Token: 0x06001002 RID: 4098 RVA: 0x0013AD40 File Offset: 0x00139140
		private PictureBox _PictureBox10;
		internal virtual PictureBox PictureBox10
		{
			[CompilerGenerated]
			get
			{
				return this._PictureBox10;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.PictureBox10_Click);
				PictureBox pictureBox = this._PictureBox10;
				if (pictureBox != null)
				{
					pictureBox.Click -= eventHandler;
				}
				this._PictureBox10 = value;
				pictureBox = this._PictureBox10;
				if (pictureBox != null)
				{
					pictureBox.Click += eventHandler;
				}
			}
		}

		// Token: 0x170006C1 RID: 1729
		// (get) Token: 0x06001003 RID: 4099 RVA: 0x0000A2FA File Offset: 0x000086FA
		// (set) Token: 0x06001004 RID: 4100 RVA: 0x0000A304 File Offset: 0x00008704
		private Label _lbleditarturnos;
		internal virtual Label lbleditarturnos
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170006C2 RID: 1730
		// (get) Token: 0x06001005 RID: 4101 RVA: 0x0000A30D File Offset: 0x0000870D
		// (set) Token: 0x06001006 RID: 4102 RVA: 0x0013AD84 File Offset: 0x00139184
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

		// Token: 0x170006C3 RID: 1731
		// (get) Token: 0x06001007 RID: 4103 RVA: 0x0000A317 File Offset: 0x00008717
		// (set) Token: 0x06001008 RID: 4104 RVA: 0x0013ADC8 File Offset: 0x001391C8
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

		// Token: 0x170006C4 RID: 1732
		// (get) Token: 0x06001009 RID: 4105 RVA: 0x0000A321 File Offset: 0x00008721
		// (set) Token: 0x0600100A RID: 4106 RVA: 0x0013AE0C File Offset: 0x0013920C
		private Button _Button5;
		internal virtual Button Button5
		{
			[CompilerGenerated]
			get
			{
				return this._Button5;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.Button5_Click);
				Button button = this._Button5;
				if (button != null)
				{
					button.Click -= eventHandler;
				}
				this._Button5 = value;
				button = this._Button5;
				if (button != null)
				{
					button.Click += eventHandler;
				}
			}
		}

		// Token: 0x170006C5 RID: 1733
		// (get) Token: 0x0600100B RID: 4107 RVA: 0x0000A32B File Offset: 0x0000872B
		// (set) Token: 0x0600100C RID: 4108 RVA: 0x0000A335 File Offset: 0x00008735
		private CheckBox _CheckBoxCuentasCanceladas;
		internal virtual CheckBox CheckBoxCuentasCanceladas
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170006C6 RID: 1734
		// (get) Token: 0x0600100D RID: 4109 RVA: 0x0000A33E File Offset: 0x0000873E
		// (set) Token: 0x0600100E RID: 4110 RVA: 0x0000A348 File Offset: 0x00008748
		private Panel _Panel14;
		internal virtual Panel Panel14
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170006C7 RID: 1735
		// (get) Token: 0x0600100F RID: 4111 RVA: 0x0000A351 File Offset: 0x00008751
		// (set) Token: 0x06001010 RID: 4112 RVA: 0x0000A35B File Offset: 0x0000875B
		private Label _lblAfectadboreal;
		internal virtual Label lblAfectadboreal
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170006C8 RID: 1736
		// (get) Token: 0x06001011 RID: 4113 RVA: 0x0000A364 File Offset: 0x00008764
		// (set) Token: 0x06001012 RID: 4114 RVA: 0x0000A36E File Offset: 0x0000876E
		private Label _lbltipobarrido;
		internal virtual Label lbltipobarrido
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170006C9 RID: 1737
		// (get) Token: 0x06001013 RID: 4115 RVA: 0x0000A377 File Offset: 0x00008777
		// (set) Token: 0x06001014 RID: 4116 RVA: 0x0000A381 File Offset: 0x00008781
		private Label _lblfecha_btm;
		internal virtual Label lblfecha_btm
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170006CA RID: 1738
		// (get) Token: 0x06001015 RID: 4117 RVA: 0x0000A38A File Offset: 0x0000878A
		// (set) Token: 0x06001016 RID: 4118 RVA: 0x0013AE50 File Offset: 0x00139250
		private Button _Button6;
		internal virtual Button Button6
		{
			[CompilerGenerated]
			get
			{
				return this._Button6;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.Button6_Click);
				EventHandler eventHandler2 = new EventHandler(this.Button6_DoubleClick);
				Button button = this._Button6;
				if (button != null)
				{
					button.Click -= eventHandler;
					button.DoubleClick -= eventHandler2;
				}
				this._Button6 = value;
				button = this._Button6;
				if (button != null)
				{
					button.Click += eventHandler;
					button.DoubleClick += eventHandler2;
				}
			}
		}

		// Token: 0x170006CB RID: 1739
		// (get) Token: 0x06001017 RID: 4119 RVA: 0x0000A394 File Offset: 0x00008794
		// (set) Token: 0x06001018 RID: 4120 RVA: 0x0013AEB0 File Offset: 0x001392B0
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

		// Token: 0x170006CC RID: 1740
		// (get) Token: 0x06001019 RID: 4121 RVA: 0x0000A39E File Offset: 0x0000879E
		// (set) Token: 0x0600101A RID: 4122 RVA: 0x0000A3A8 File Offset: 0x000087A8
		private TextBox _txtFacturaPUB;
		internal virtual TextBox txtFacturaPUB
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170006CD RID: 1741
		// (get) Token: 0x0600101B RID: 4123 RVA: 0x0000A3B1 File Offset: 0x000087B1
		// (set) Token: 0x0600101C RID: 4124 RVA: 0x0000A3BB File Offset: 0x000087BB
		private Label _Label23;
		internal virtual Label Label23
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170006CE RID: 1742
		// (get) Token: 0x0600101D RID: 4125 RVA: 0x0000A3C4 File Offset: 0x000087C4
		// (set) Token: 0x0600101E RID: 4126 RVA: 0x0000A3CE File Offset: 0x000087CE
		private CheckBox _chkNotaConsumo;
		internal virtual CheckBox chkNotaConsumo
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170006CF RID: 1743
		// (get) Token: 0x0600101F RID: 4127 RVA: 0x0000A3D7 File Offset: 0x000087D7
		// (set) Token: 0x06001020 RID: 4128 RVA: 0x0000A3E1 File Offset: 0x000087E1
		private Label _lblCOdigoUnicoCorte;
		internal virtual Label lblCOdigoUnicoCorte
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170006D0 RID: 1744
		// (get) Token: 0x06001021 RID: 4129 RVA: 0x0000A3EA File Offset: 0x000087EA
		// (set) Token: 0x06001022 RID: 4130 RVA: 0x0000A3F4 File Offset: 0x000087F4
		private Panel _PanelVerProductos;
		internal virtual Panel PanelVerProductos
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170006D1 RID: 1745
		// (get) Token: 0x06001023 RID: 4131 RVA: 0x0000A3FD File Offset: 0x000087FD
		// (set) Token: 0x06001024 RID: 4132 RVA: 0x0000A407 File Offset: 0x00008807
		private Panel _Panel16;
		internal virtual Panel Panel16
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170006D2 RID: 1746
		// (get) Token: 0x06001025 RID: 4133 RVA: 0x0000A410 File Offset: 0x00008810
		// (set) Token: 0x06001026 RID: 4134 RVA: 0x0013AEF4 File Offset: 0x001392F4
		private DataGridView _dgvVerProductos;
		internal virtual DataGridView dgvVerProductos
		{
			[CompilerGenerated]
			get
			{
				return this._dgvVerProductos;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				DataGridViewCellEventHandler dataGridViewCellEventHandler = new DataGridViewCellEventHandler(this.dgvVerProductos_CellContentClick_1);
				DataGridViewCellEventHandler dataGridViewCellEventHandler2 = new DataGridViewCellEventHandler(this.dgvVerProductos_CellDoubleClick);
				DataGridView dataGridView = this._dgvVerProductos;
				if (dataGridView != null)
				{
					dataGridView.CellContentClick -= dataGridViewCellEventHandler;
					dataGridView.CellDoubleClick -= dataGridViewCellEventHandler2;
				}
				this._dgvVerProductos = value;
				dataGridView = this._dgvVerProductos;
				if (dataGridView != null)
				{
					dataGridView.CellContentClick += dataGridViewCellEventHandler;
					dataGridView.CellDoubleClick += dataGridViewCellEventHandler2;
				}
			}
		}

		// Token: 0x170006D3 RID: 1747
		// (get) Token: 0x06001027 RID: 4135 RVA: 0x0000A41A File Offset: 0x0000881A
		// (set) Token: 0x06001028 RID: 4136 RVA: 0x0000A424 File Offset: 0x00008824
		private Panel _Panel17;
		internal virtual Panel Panel17
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170006D4 RID: 1748
		// (get) Token: 0x06001029 RID: 4137 RVA: 0x0000A42D File Offset: 0x0000882D
		// (set) Token: 0x0600102A RID: 4138 RVA: 0x0000A437 File Offset: 0x00008837
		private Label _lblnumerodefila;
		internal virtual Label lblnumerodefila
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170006D5 RID: 1749
		// (get) Token: 0x0600102B RID: 4139 RVA: 0x0000A440 File Offset: 0x00008840
		// (set) Token: 0x0600102C RID: 4140 RVA: 0x0013AF54 File Offset: 0x00139354
		private TextBox _TextBox1;
		internal virtual TextBox TextBox1
		{
			[CompilerGenerated]
			get
			{
				return this._TextBox1;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.TextBox1_TextChanged_1);
				TextBox textBox = this._TextBox1;
				if (textBox != null)
				{
					textBox.TextChanged -= eventHandler;
				}
				this._TextBox1 = value;
				textBox = this._TextBox1;
				if (textBox != null)
				{
					textBox.TextChanged += eventHandler;
				}
			}
		}

		// Token: 0x170006D6 RID: 1750
		// (get) Token: 0x0600102D RID: 4141 RVA: 0x0000A44A File Offset: 0x0000884A
		// (set) Token: 0x0600102E RID: 4142 RVA: 0x0000A454 File Offset: 0x00008854
		private Label _Label56;
		internal virtual Label Label56
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170006D7 RID: 1751
		// (get) Token: 0x0600102F RID: 4143 RVA: 0x0000A45D File Offset: 0x0000885D
		// (set) Token: 0x06001030 RID: 4144 RVA: 0x0013AF98 File Offset: 0x00139398
		private PictureBox _PictureBox12;
		internal virtual PictureBox PictureBox12
		{
			[CompilerGenerated]
			get
			{
				return this._PictureBox12;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.PictureBox12_Click_1);
				PictureBox pictureBox = this._PictureBox12;
				if (pictureBox != null)
				{
					pictureBox.Click -= eventHandler;
				}
				this._PictureBox12 = value;
				pictureBox = this._PictureBox12;
				if (pictureBox != null)
				{
					pictureBox.Click += eventHandler;
				}
			}
		}

		// Token: 0x170006D8 RID: 1752
		// (get) Token: 0x06001031 RID: 4145 RVA: 0x0000A467 File Offset: 0x00008867
		// (set) Token: 0x06001032 RID: 4146 RVA: 0x0000A471 File Offset: 0x00008871
		private Panel _Panel15;
		internal virtual Panel Panel15
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170006D9 RID: 1753
		// (get) Token: 0x06001033 RID: 4147 RVA: 0x0000A47A File Offset: 0x0000887A
		// (set) Token: 0x06001034 RID: 4148 RVA: 0x0013AFDC File Offset: 0x001393DC
		private PictureBox _PictureBox11;
		internal virtual PictureBox PictureBox11
		{
			[CompilerGenerated]
			get
			{
				return this._PictureBox11;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.PictureBox11_Click_1);
				PictureBox pictureBox = this._PictureBox11;
				if (pictureBox != null)
				{
					pictureBox.Click -= eventHandler;
				}
				this._PictureBox11 = value;
				pictureBox = this._PictureBox11;
				if (pictureBox != null)
				{
					pictureBox.Click += eventHandler;
				}
			}
		}

		// Token: 0x170006DA RID: 1754
		// (get) Token: 0x06001035 RID: 4149 RVA: 0x0000A484 File Offset: 0x00008884
		// (set) Token: 0x06001036 RID: 4150 RVA: 0x0000A48E File Offset: 0x0000888E
		private Panel _Panelvercortes;
		internal virtual Panel Panelvercortes
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170006DB RID: 1755
		// (get) Token: 0x06001037 RID: 4151 RVA: 0x0000A497 File Offset: 0x00008897
		// (set) Token: 0x06001038 RID: 4152 RVA: 0x0000A4A1 File Offset: 0x000088A1
		private Panel _Panel18;
		internal virtual Panel Panel18
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170006DC RID: 1756
		// (get) Token: 0x06001039 RID: 4153 RVA: 0x0000A4AA File Offset: 0x000088AA
		// (set) Token: 0x0600103A RID: 4154 RVA: 0x0000A4B4 File Offset: 0x000088B4
		private Label _lblPorcentajePublico;
		internal virtual Label lblPorcentajePublico
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170006DD RID: 1757
		// (get) Token: 0x0600103B RID: 4155 RVA: 0x0000A4BD File Offset: 0x000088BD
		// (set) Token: 0x0600103C RID: 4156 RVA: 0x0000A4C7 File Offset: 0x000088C7
		private Label _lblDiferenciaPublico;
		internal virtual Label lblDiferenciaPublico
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170006DE RID: 1758
		// (get) Token: 0x0600103D RID: 4157 RVA: 0x0000A4D0 File Offset: 0x000088D0
		// (set) Token: 0x0600103E RID: 4158 RVA: 0x0000A4DA File Offset: 0x000088DA
		private PictureBox _PictureBox17;
		internal virtual PictureBox PictureBox17
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170006DF RID: 1759
		// (get) Token: 0x0600103F RID: 4159 RVA: 0x0000A4E3 File Offset: 0x000088E3
		// (set) Token: 0x06001040 RID: 4160 RVA: 0x0000A4ED File Offset: 0x000088ED
		private Label _lblPorcentajeSinFacturada;
		internal virtual Label lblPorcentajeSinFacturada
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170006E0 RID: 1760
		// (get) Token: 0x06001041 RID: 4161 RVA: 0x0000A4F6 File Offset: 0x000088F6
		// (set) Token: 0x06001042 RID: 4162 RVA: 0x0000A500 File Offset: 0x00008900
		private Label _lblDiferenciaSinFacturada;
		internal virtual Label lblDiferenciaSinFacturada
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170006E1 RID: 1761
		// (get) Token: 0x06001043 RID: 4163 RVA: 0x0000A509 File Offset: 0x00008909
		// (set) Token: 0x06001044 RID: 4164 RVA: 0x0000A513 File Offset: 0x00008913
		private PictureBox _PictureBox16;
		internal virtual PictureBox PictureBox16
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170006E2 RID: 1762
		// (get) Token: 0x06001045 RID: 4165 RVA: 0x0000A51C File Offset: 0x0000891C
		// (set) Token: 0x06001046 RID: 4166 RVA: 0x0000A526 File Offset: 0x00008926
		private Label _lblPorcentajeVentaFacturada;
		internal virtual Label lblPorcentajeVentaFacturada
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170006E3 RID: 1763
		// (get) Token: 0x06001047 RID: 4167 RVA: 0x0000A52F File Offset: 0x0000892F
		// (set) Token: 0x06001048 RID: 4168 RVA: 0x0000A539 File Offset: 0x00008939
		private Label _lblDiferenciaVentaFacturada;
		internal virtual Label lblDiferenciaVentaFacturada
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170006E4 RID: 1764
		// (get) Token: 0x06001049 RID: 4169 RVA: 0x0000A542 File Offset: 0x00008942
		// (set) Token: 0x0600104A RID: 4170 RVA: 0x0000A54C File Offset: 0x0000894C
		private PictureBox _PictureBox15;
		internal virtual PictureBox PictureBox15
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170006E5 RID: 1765
		// (get) Token: 0x0600104B RID: 4171 RVA: 0x0000A555 File Offset: 0x00008955
		// (set) Token: 0x0600104C RID: 4172 RVA: 0x0000A55F File Offset: 0x0000895F
		private Label _lblPorcentajeEFEDeposito;
		internal virtual Label lblPorcentajeEFEDeposito
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170006E6 RID: 1766
		// (get) Token: 0x0600104D RID: 4173 RVA: 0x0000A568 File Offset: 0x00008968
		// (set) Token: 0x0600104E RID: 4174 RVA: 0x0000A572 File Offset: 0x00008972
		private Label _lblDiferenciaEFEDeposito;
		internal virtual Label lblDiferenciaEFEDeposito
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170006E7 RID: 1767
		// (get) Token: 0x0600104F RID: 4175 RVA: 0x0000A57B File Offset: 0x0000897B
		// (set) Token: 0x06001050 RID: 4176 RVA: 0x0000A585 File Offset: 0x00008985
		private PictureBox _PictureBox14;
		internal virtual PictureBox PictureBox14
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170006E8 RID: 1768
		// (get) Token: 0x06001051 RID: 4177 RVA: 0x0000A58E File Offset: 0x0000898E
		// (set) Token: 0x06001052 RID: 4178 RVA: 0x0000A598 File Offset: 0x00008998
		private Label _lblPorcentajeSaldoFInal;
		internal virtual Label lblPorcentajeSaldoFInal
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170006E9 RID: 1769
		// (get) Token: 0x06001053 RID: 4179 RVA: 0x0000A5A1 File Offset: 0x000089A1
		// (set) Token: 0x06001054 RID: 4180 RVA: 0x0000A5AB File Offset: 0x000089AB
		private Label _lblDiferenciaSaldoFInal;
		internal virtual Label lblDiferenciaSaldoFInal
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170006EA RID: 1770
		// (get) Token: 0x06001055 RID: 4181 RVA: 0x0000A5B4 File Offset: 0x000089B4
		// (set) Token: 0x06001056 RID: 4182 RVA: 0x0000A5BE File Offset: 0x000089BE
		private PictureBox _PictureBox13;
		internal virtual PictureBox PictureBox13
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170006EB RID: 1771
		// (get) Token: 0x06001057 RID: 4183 RVA: 0x0000A5C7 File Offset: 0x000089C7
		// (set) Token: 0x06001058 RID: 4184 RVA: 0x0000A5D1 File Offset: 0x000089D1
		private Label _lblPorcentajePropinas;
		internal virtual Label lblPorcentajePropinas
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170006EC RID: 1772
		// (get) Token: 0x06001059 RID: 4185 RVA: 0x0000A5DA File Offset: 0x000089DA
		// (set) Token: 0x0600105A RID: 4186 RVA: 0x0000A5E4 File Offset: 0x000089E4
		private Label _lblDiferenciaPropinas;
		internal virtual Label lblDiferenciaPropinas
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170006ED RID: 1773
		// (get) Token: 0x0600105B RID: 4187 RVA: 0x0000A5ED File Offset: 0x000089ED
		// (set) Token: 0x0600105C RID: 4188 RVA: 0x0000A5F7 File Offset: 0x000089F7
		private PictureBox _PictureBox3;
		internal virtual PictureBox PictureBox3
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170006EE RID: 1774
		// (get) Token: 0x0600105D RID: 4189 RVA: 0x0000A600 File Offset: 0x00008A00
		// (set) Token: 0x0600105E RID: 4190 RVA: 0x0000A60A File Offset: 0x00008A0A
		private Label _lblPorcentajeRetiros;
		internal virtual Label lblPorcentajeRetiros
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170006EF RID: 1775
		// (get) Token: 0x0600105F RID: 4191 RVA: 0x0000A613 File Offset: 0x00008A13
		// (set) Token: 0x06001060 RID: 4192 RVA: 0x0000A61D File Offset: 0x00008A1D
		private Label _lblDiferenciaRetiros;
		internal virtual Label lblDiferenciaRetiros
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170006F0 RID: 1776
		// (get) Token: 0x06001061 RID: 4193 RVA: 0x0000A626 File Offset: 0x00008A26
		// (set) Token: 0x06001062 RID: 4194 RVA: 0x0000A630 File Offset: 0x00008A30
		private PictureBox _PictureBox4;
		internal virtual PictureBox PictureBox4
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170006F1 RID: 1777
		// (get) Token: 0x06001063 RID: 4195 RVA: 0x0000A639 File Offset: 0x00008A39
		// (set) Token: 0x06001064 RID: 4196 RVA: 0x0000A643 File Offset: 0x00008A43
		private Label _lblPorcentajeDepositos;
		internal virtual Label lblPorcentajeDepositos
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170006F2 RID: 1778
		// (get) Token: 0x06001065 RID: 4197 RVA: 0x0000A64C File Offset: 0x00008A4C
		// (set) Token: 0x06001066 RID: 4198 RVA: 0x0000A656 File Offset: 0x00008A56
		private Label _lblDiferenciaDepositos;
		internal virtual Label lblDiferenciaDepositos
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170006F3 RID: 1779
		// (get) Token: 0x06001067 RID: 4199 RVA: 0x0000A65F File Offset: 0x00008A5F
		// (set) Token: 0x06001068 RID: 4200 RVA: 0x0000A669 File Offset: 0x00008A69
		private PictureBox _PictureBox8;
		internal virtual PictureBox PictureBox8
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170006F4 RID: 1780
		// (get) Token: 0x06001069 RID: 4201 RVA: 0x0000A672 File Offset: 0x00008A72
		// (set) Token: 0x0600106A RID: 4202 RVA: 0x0000A67C File Offset: 0x00008A7C
		private Label _lblPorcentajeOtros;
		internal virtual Label lblPorcentajeOtros
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170006F5 RID: 1781
		// (get) Token: 0x0600106B RID: 4203 RVA: 0x0000A685 File Offset: 0x00008A85
		// (set) Token: 0x0600106C RID: 4204 RVA: 0x0000A68F File Offset: 0x00008A8F
		private Label _lblDiferenciaOtros;
		internal virtual Label lblDiferenciaOtros
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170006F6 RID: 1782
		// (get) Token: 0x0600106D RID: 4205 RVA: 0x0000A698 File Offset: 0x00008A98
		// (set) Token: 0x0600106E RID: 4206 RVA: 0x0000A6A2 File Offset: 0x00008AA2
		private PictureBox _PictureBox18;
		internal virtual PictureBox PictureBox18
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170006F7 RID: 1783
		// (get) Token: 0x0600106F RID: 4207 RVA: 0x0000A6AB File Offset: 0x00008AAB
		// (set) Token: 0x06001070 RID: 4208 RVA: 0x0000A6B5 File Offset: 0x00008AB5
		private Label _lblPorcentajeVales;
		internal virtual Label lblPorcentajeVales
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170006F8 RID: 1784
		// (get) Token: 0x06001071 RID: 4209 RVA: 0x0000A6BE File Offset: 0x00008ABE
		// (set) Token: 0x06001072 RID: 4210 RVA: 0x0000A6C8 File Offset: 0x00008AC8
		private Label _lblDiferenciaVales;
		internal virtual Label lblDiferenciaVales
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170006F9 RID: 1785
		// (get) Token: 0x06001073 RID: 4211 RVA: 0x0000A6D1 File Offset: 0x00008AD1
		// (set) Token: 0x06001074 RID: 4212 RVA: 0x0000A6DB File Offset: 0x00008ADB
		private PictureBox _PictureBox19;
		internal virtual PictureBox PictureBox19
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170006FA RID: 1786
		// (get) Token: 0x06001075 RID: 4213 RVA: 0x0000A6E4 File Offset: 0x00008AE4
		// (set) Token: 0x06001076 RID: 4214 RVA: 0x0000A6EE File Offset: 0x00008AEE
		private Label _lblPorcentajeTarjeta;
		internal virtual Label lblPorcentajeTarjeta
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170006FB RID: 1787
		// (get) Token: 0x06001077 RID: 4215 RVA: 0x0000A6F7 File Offset: 0x00008AF7
		// (set) Token: 0x06001078 RID: 4216 RVA: 0x0000A701 File Offset: 0x00008B01
		private Label _lblDiferenciaTarjeta;
		internal virtual Label lblDiferenciaTarjeta
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170006FC RID: 1788
		// (get) Token: 0x06001079 RID: 4217 RVA: 0x0000A70A File Offset: 0x00008B0A
		// (set) Token: 0x0600107A RID: 4218 RVA: 0x0000A714 File Offset: 0x00008B14
		private PictureBox _PictureBox20;
		internal virtual PictureBox PictureBox20
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170006FD RID: 1789
		// (get) Token: 0x0600107B RID: 4219 RVA: 0x0000A71D File Offset: 0x00008B1D
		// (set) Token: 0x0600107C RID: 4220 RVA: 0x0000A727 File Offset: 0x00008B27
		private Label _lblPorcentajeEfectivo;
		internal virtual Label lblPorcentajeEfectivo
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170006FE RID: 1790
		// (get) Token: 0x0600107D RID: 4221 RVA: 0x0000A730 File Offset: 0x00008B30
		// (set) Token: 0x0600107E RID: 4222 RVA: 0x0000A73A File Offset: 0x00008B3A
		private Label _lblDiferenciaEfectivo;
		internal virtual Label lblDiferenciaEfectivo
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170006FF RID: 1791
		// (get) Token: 0x0600107F RID: 4223 RVA: 0x0000A743 File Offset: 0x00008B43
		// (set) Token: 0x06001080 RID: 4224 RVA: 0x0000A74D File Offset: 0x00008B4D
		private PictureBox _PictureBox21;
		internal virtual PictureBox PictureBox21
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000700 RID: 1792
		// (get) Token: 0x06001081 RID: 4225 RVA: 0x0000A756 File Offset: 0x00008B56
		// (set) Token: 0x06001082 RID: 4226 RVA: 0x0000A760 File Offset: 0x00008B60
		private PictureBox _PictureBox22;
		internal virtual PictureBox PictureBox22
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000701 RID: 1793
		// (get) Token: 0x06001083 RID: 4227 RVA: 0x0000A769 File Offset: 0x00008B69
		// (set) Token: 0x06001084 RID: 4228 RVA: 0x0000A773 File Offset: 0x00008B73
		private Label _lblFondoPorcentaje;
		internal virtual Label lblFondoPorcentaje
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000702 RID: 1794
		// (get) Token: 0x06001085 RID: 4229 RVA: 0x0000A77C File Offset: 0x00008B7C
		// (set) Token: 0x06001086 RID: 4230 RVA: 0x0000A786 File Offset: 0x00008B86
		private Label _lblFondoInicialDiferencia;
		internal virtual Label lblFondoInicialDiferencia
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000703 RID: 1795
		// (get) Token: 0x06001087 RID: 4231 RVA: 0x0000A78F File Offset: 0x00008B8F
		// (set) Token: 0x06001088 RID: 4232 RVA: 0x0000A799 File Offset: 0x00008B99
		private Panel _Panel19;
		internal virtual Panel Panel19
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000704 RID: 1796
		// (get) Token: 0x06001089 RID: 4233 RVA: 0x0000A7A2 File Offset: 0x00008BA2
		// (set) Token: 0x0600108A RID: 4234 RVA: 0x0000A7AC File Offset: 0x00008BAC
		private Label _Label63;
		internal virtual Label Label63
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000705 RID: 1797
		// (get) Token: 0x0600108B RID: 4235 RVA: 0x0000A7B5 File Offset: 0x00008BB5
		// (set) Token: 0x0600108C RID: 4236 RVA: 0x0000A7BF File Offset: 0x00008BBF
		private Label _Label77;
		internal virtual Label Label77
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000706 RID: 1798
		// (get) Token: 0x0600108D RID: 4237 RVA: 0x0000A7C8 File Offset: 0x00008BC8
		// (set) Token: 0x0600108E RID: 4238 RVA: 0x0000A7D2 File Offset: 0x00008BD2
		private Label _Label78;
		internal virtual Label Label78
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000707 RID: 1799
		// (get) Token: 0x0600108F RID: 4239 RVA: 0x0000A7DB File Offset: 0x00008BDB
		// (set) Token: 0x06001090 RID: 4240 RVA: 0x0000A7E5 File Offset: 0x00008BE5
		private Panel _Panel20;
		internal virtual Panel Panel20
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000708 RID: 1800
		// (get) Token: 0x06001091 RID: 4241 RVA: 0x0000A7EE File Offset: 0x00008BEE
		// (set) Token: 0x06001092 RID: 4242 RVA: 0x0000A7F8 File Offset: 0x00008BF8
		private Label _Label39;
		internal virtual Label Label39
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000709 RID: 1801
		// (get) Token: 0x06001093 RID: 4243 RVA: 0x0000A801 File Offset: 0x00008C01
		// (set) Token: 0x06001094 RID: 4244 RVA: 0x0000A80B File Offset: 0x00008C0B
		private Label _Label49;
		internal virtual Label Label49
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700070A RID: 1802
		// (get) Token: 0x06001095 RID: 4245 RVA: 0x0000A814 File Offset: 0x00008C14
		// (set) Token: 0x06001096 RID: 4246 RVA: 0x0013B020 File Offset: 0x00139420
		private PictureBox _PictureBox23;
		internal virtual PictureBox PictureBox23
		{
			[CompilerGenerated]
			get
			{
				return this._PictureBox23;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.PictureBox23_Click);
				PictureBox pictureBox = this._PictureBox23;
				if (pictureBox != null)
				{
					pictureBox.Click -= eventHandler;
				}
				this._PictureBox23 = value;
				pictureBox = this._PictureBox23;
				if (pictureBox != null)
				{
					pictureBox.Click += eventHandler;
				}
			}
		}

		// Token: 0x1700070B RID: 1803
		// (get) Token: 0x06001097 RID: 4247 RVA: 0x0000A81E File Offset: 0x00008C1E
		// (set) Token: 0x06001098 RID: 4248 RVA: 0x0000A828 File Offset: 0x00008C28
		private Label _lblfacturapubnew;
		internal virtual Label lblfacturapubnew
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700070C RID: 1804
		// (get) Token: 0x06001099 RID: 4249 RVA: 0x0000A831 File Offset: 0x00008C31
		// (set) Token: 0x0600109A RID: 4250 RVA: 0x0000A83B File Offset: 0x00008C3B
		private Label _Label48;
		internal virtual Label Label48
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700070D RID: 1805
		// (get) Token: 0x0600109B RID: 4251 RVA: 0x0000A844 File Offset: 0x00008C44
		// (set) Token: 0x0600109C RID: 4252 RVA: 0x0000A84E File Offset: 0x00008C4E
		private Label _lblventasinfacturarnew;
		internal virtual Label lblventasinfacturarnew
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700070E RID: 1806
		// (get) Token: 0x0600109D RID: 4253 RVA: 0x0000A857 File Offset: 0x00008C57
		// (set) Token: 0x0600109E RID: 4254 RVA: 0x0000A861 File Offset: 0x00008C61
		private Label _Label47;
		internal virtual Label Label47
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700070F RID: 1807
		// (get) Token: 0x0600109F RID: 4255 RVA: 0x0000A86A File Offset: 0x00008C6A
		// (set) Token: 0x060010A0 RID: 4256 RVA: 0x0000A874 File Offset: 0x00008C74
		private Label _lblventafacturanew;
		internal virtual Label lblventafacturanew
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000710 RID: 1808
		// (get) Token: 0x060010A1 RID: 4257 RVA: 0x0000A87D File Offset: 0x00008C7D
		// (set) Token: 0x060010A2 RID: 4258 RVA: 0x0000A887 File Offset: 0x00008C87
		private Label _Label46;
		internal virtual Label Label46
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000711 RID: 1809
		// (get) Token: 0x060010A3 RID: 4259 RVA: 0x0000A890 File Offset: 0x00008C90
		// (set) Token: 0x060010A4 RID: 4260 RVA: 0x0000A89A File Offset: 0x00008C9A
		private Label _Label60;
		internal virtual Label Label60
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000712 RID: 1810
		// (get) Token: 0x060010A5 RID: 4261 RVA: 0x0000A8A3 File Offset: 0x00008CA3
		// (set) Token: 0x060010A6 RID: 4262 RVA: 0x0000A8AD File Offset: 0x00008CAD
		private Label _Label45;
		internal virtual Label Label45
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000713 RID: 1811
		// (get) Token: 0x060010A7 RID: 4263 RVA: 0x0000A8B6 File Offset: 0x00008CB6
		// (set) Token: 0x060010A8 RID: 4264 RVA: 0x0000A8C0 File Offset: 0x00008CC0
		private Label _Label61;
		internal virtual Label Label61
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000714 RID: 1812
		// (get) Token: 0x060010A9 RID: 4265 RVA: 0x0000A8C9 File Offset: 0x00008CC9
		// (set) Token: 0x060010AA RID: 4266 RVA: 0x0000A8D3 File Offset: 0x00008CD3
		private Label _Label44;
		internal virtual Label Label44
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000715 RID: 1813
		// (get) Token: 0x060010AB RID: 4267 RVA: 0x0000A8DC File Offset: 0x00008CDC
		// (set) Token: 0x060010AC RID: 4268 RVA: 0x0000A8E6 File Offset: 0x00008CE6
		private Label _Label62;
		internal virtual Label Label62
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000716 RID: 1814
		// (get) Token: 0x060010AD RID: 4269 RVA: 0x0000A8EF File Offset: 0x00008CEF
		// (set) Token: 0x060010AE RID: 4270 RVA: 0x0000A8F9 File Offset: 0x00008CF9
		private Label _Label43;
		internal virtual Label Label43
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000717 RID: 1815
		// (get) Token: 0x060010AF RID: 4271 RVA: 0x0000A902 File Offset: 0x00008D02
		// (set) Token: 0x060010B0 RID: 4272 RVA: 0x0000A90C File Offset: 0x00008D0C
		private Label _Label42;
		internal virtual Label Label42
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000718 RID: 1816
		// (get) Token: 0x060010B1 RID: 4273 RVA: 0x0000A915 File Offset: 0x00008D15
		// (set) Token: 0x060010B2 RID: 4274 RVA: 0x0000A91F File Offset: 0x00008D1F
		private Label _Label40;
		internal virtual Label Label40
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000719 RID: 1817
		// (get) Token: 0x060010B3 RID: 4275 RVA: 0x0000A928 File Offset: 0x00008D28
		// (set) Token: 0x060010B4 RID: 4276 RVA: 0x0000A932 File Offset: 0x00008D32
		private Label _Label41;
		internal virtual Label Label41
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700071A RID: 1818
		// (get) Token: 0x060010B5 RID: 4277 RVA: 0x0000A93B File Offset: 0x00008D3B
		// (set) Token: 0x060010B6 RID: 4278 RVA: 0x0000A945 File Offset: 0x00008D45
		private Label _lblfondoinicialnuevo;
		internal virtual Label lblfondoinicialnuevo
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700071B RID: 1819
		// (get) Token: 0x060010B7 RID: 4279 RVA: 0x0000A94E File Offset: 0x00008D4E
		// (set) Token: 0x060010B8 RID: 4280 RVA: 0x0000A958 File Offset: 0x00008D58
		private Label _lblEfectivonuevocorte;
		internal virtual Label lblEfectivonuevocorte
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700071C RID: 1820
		// (get) Token: 0x060010B9 RID: 4281 RVA: 0x0000A961 File Offset: 0x00008D61
		// (set) Token: 0x060010BA RID: 4282 RVA: 0x0000A96B File Offset: 0x00008D6B
		private Label _lblcorteefectivonuevo;
		internal virtual Label lblcorteefectivonuevo
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700071D RID: 1821
		// (get) Token: 0x060010BB RID: 4283 RVA: 0x0000A974 File Offset: 0x00008D74
		// (set) Token: 0x060010BC RID: 4284 RVA: 0x0000A97E File Offset: 0x00008D7E
		private Label _lblsaldofinarlcortenuevo;
		internal virtual Label lblsaldofinarlcortenuevo
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700071E RID: 1822
		// (get) Token: 0x060010BD RID: 4285 RVA: 0x0000A987 File Offset: 0x00008D87
		// (set) Token: 0x060010BE RID: 4286 RVA: 0x0000A991 File Offset: 0x00008D91
		private Label _lblcortetarjetanuevo;
		internal virtual Label lblcortetarjetanuevo
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700071F RID: 1823
		// (get) Token: 0x060010BF RID: 4287 RVA: 0x0000A99A File Offset: 0x00008D9A
		// (set) Token: 0x060010C0 RID: 4288 RVA: 0x0000A9A4 File Offset: 0x00008DA4
		private Label _lblpropinascortenuevo;
		internal virtual Label lblpropinascortenuevo
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000720 RID: 1824
		// (get) Token: 0x060010C1 RID: 4289 RVA: 0x0000A9AD File Offset: 0x00008DAD
		// (set) Token: 0x060010C2 RID: 4290 RVA: 0x0000A9B7 File Offset: 0x00008DB7
		private Label _lblcortenuevovales;
		internal virtual Label lblcortenuevovales
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000721 RID: 1825
		// (get) Token: 0x060010C3 RID: 4291 RVA: 0x0000A9C0 File Offset: 0x00008DC0
		// (set) Token: 0x060010C4 RID: 4292 RVA: 0x0000A9CA File Offset: 0x00008DCA
		private Label _lblcortenuevoretiros;
		internal virtual Label lblcortenuevoretiros
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000722 RID: 1826
		// (get) Token: 0x060010C5 RID: 4293 RVA: 0x0000A9D3 File Offset: 0x00008DD3
		// (set) Token: 0x060010C6 RID: 4294 RVA: 0x0000A9DD File Offset: 0x00008DDD
		private Label _lblcortenuevotros;
		internal virtual Label lblcortenuevotros
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000723 RID: 1827
		// (get) Token: 0x060010C7 RID: 4295 RVA: 0x0000A9E6 File Offset: 0x00008DE6
		// (set) Token: 0x060010C8 RID: 4296 RVA: 0x0000A9F0 File Offset: 0x00008DF0
		private Label _lblcortenuevodepositos;
		internal virtual Label lblcortenuevodepositos
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000724 RID: 1828
		// (get) Token: 0x060010C9 RID: 4297 RVA: 0x0000A9F9 File Offset: 0x00008DF9
		// (set) Token: 0x060010CA RID: 4298 RVA: 0x0000AA03 File Offset: 0x00008E03
		private Label _Label52;
		internal virtual Label Label52
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000725 RID: 1829
		// (get) Token: 0x060010CB RID: 4299 RVA: 0x0000AA0C File Offset: 0x00008E0C
		// (set) Token: 0x060010CC RID: 4300 RVA: 0x0000AA16 File Offset: 0x00008E16
		private Label _Label29;
		internal virtual Label Label29
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000726 RID: 1830
		// (get) Token: 0x060010CD RID: 4301 RVA: 0x0000AA1F File Offset: 0x00008E1F
		// (set) Token: 0x060010CE RID: 4302 RVA: 0x0000AA29 File Offset: 0x00008E29
		private Panel _Panel21;
		internal virtual Panel Panel21
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000727 RID: 1831
		// (get) Token: 0x060010CF RID: 4303 RVA: 0x0000AA32 File Offset: 0x00008E32
		// (set) Token: 0x060010D0 RID: 4304 RVA: 0x0000AA3C File Offset: 0x00008E3C
		private Label _Label30;
		internal virtual Label Label30
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000728 RID: 1832
		// (get) Token: 0x060010D1 RID: 4305 RVA: 0x0000AA45 File Offset: 0x00008E45
		// (set) Token: 0x060010D2 RID: 4306 RVA: 0x0000AA4F File Offset: 0x00008E4F
		private Label _Label31;
		internal virtual Label Label31
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000729 RID: 1833
		// (get) Token: 0x060010D3 RID: 4307 RVA: 0x0000AA58 File Offset: 0x00008E58
		// (set) Token: 0x060010D4 RID: 4308 RVA: 0x0000AA62 File Offset: 0x00008E62
		private Label _Label32;
		internal virtual Label Label32
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700072A RID: 1834
		// (get) Token: 0x060010D5 RID: 4309 RVA: 0x0000AA6B File Offset: 0x00008E6B
		// (set) Token: 0x060010D6 RID: 4310 RVA: 0x0000AA75 File Offset: 0x00008E75
		private Label _Label33;
		internal virtual Label Label33
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700072B RID: 1835
		// (get) Token: 0x060010D7 RID: 4311 RVA: 0x0000AA7E File Offset: 0x00008E7E
		// (set) Token: 0x060010D8 RID: 4312 RVA: 0x0000AA88 File Offset: 0x00008E88
		private Label _Label34;
		internal virtual Label Label34
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700072C RID: 1836
		// (get) Token: 0x060010D9 RID: 4313 RVA: 0x0000AA91 File Offset: 0x00008E91
		// (set) Token: 0x060010DA RID: 4314 RVA: 0x0000AA9B File Offset: 0x00008E9B
		private Label _lblfacturapub;
		internal virtual Label lblfacturapub
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700072D RID: 1837
		// (get) Token: 0x060010DB RID: 4315 RVA: 0x0000AAA4 File Offset: 0x00008EA4
		// (set) Token: 0x060010DC RID: 4316 RVA: 0x0000AAAE File Offset: 0x00008EAE
		private Label _Label35;
		internal virtual Label Label35
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700072E RID: 1838
		// (get) Token: 0x060010DD RID: 4317 RVA: 0x0000AAB7 File Offset: 0x00008EB7
		// (set) Token: 0x060010DE RID: 4318 RVA: 0x0000AAC1 File Offset: 0x00008EC1
		private Label _lblventasinfacturarcorte;
		internal virtual Label lblventasinfacturarcorte
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700072F RID: 1839
		// (get) Token: 0x060010DF RID: 4319 RVA: 0x0000AACA File Offset: 0x00008ECA
		// (set) Token: 0x060010E0 RID: 4320 RVA: 0x0000AAD4 File Offset: 0x00008ED4
		private Label _Label36;
		internal virtual Label Label36
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000730 RID: 1840
		// (get) Token: 0x060010E1 RID: 4321 RVA: 0x0000AADD File Offset: 0x00008EDD
		// (set) Token: 0x060010E2 RID: 4322 RVA: 0x0000AAE7 File Offset: 0x00008EE7
		private Label _lblventaFacturada;
		internal virtual Label lblventaFacturada
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000731 RID: 1841
		// (get) Token: 0x060010E3 RID: 4323 RVA: 0x0000AAF0 File Offset: 0x00008EF0
		// (set) Token: 0x060010E4 RID: 4324 RVA: 0x0000AAFA File Offset: 0x00008EFA
		private Label _Label37;
		internal virtual Label Label37
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000732 RID: 1842
		// (get) Token: 0x060010E5 RID: 4325 RVA: 0x0000AB03 File Offset: 0x00008F03
		// (set) Token: 0x060010E6 RID: 4326 RVA: 0x0000AB0D File Offset: 0x00008F0D
		private Label _Label38;
		internal virtual Label Label38
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000733 RID: 1843
		// (get) Token: 0x060010E7 RID: 4327 RVA: 0x0000AB16 File Offset: 0x00008F16
		// (set) Token: 0x060010E8 RID: 4328 RVA: 0x0000AB20 File Offset: 0x00008F20
		private Label _Label50;
		internal virtual Label Label50
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000734 RID: 1844
		// (get) Token: 0x060010E9 RID: 4329 RVA: 0x0000AB29 File Offset: 0x00008F29
		// (set) Token: 0x060010EA RID: 4330 RVA: 0x0000AB33 File Offset: 0x00008F33
		private Label _Label51;
		internal virtual Label Label51
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000735 RID: 1845
		// (get) Token: 0x060010EB RID: 4331 RVA: 0x0000AB3C File Offset: 0x00008F3C
		// (set) Token: 0x060010EC RID: 4332 RVA: 0x0000AB46 File Offset: 0x00008F46
		private Label _Label53;
		internal virtual Label Label53
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000736 RID: 1846
		// (get) Token: 0x060010ED RID: 4333 RVA: 0x0000AB4F File Offset: 0x00008F4F
		// (set) Token: 0x060010EE RID: 4334 RVA: 0x0000AB59 File Offset: 0x00008F59
		private Label _lblcortetarjetaanterior;
		internal virtual Label lblcortetarjetaanterior
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000737 RID: 1847
		// (get) Token: 0x060010EF RID: 4335 RVA: 0x0000AB62 File Offset: 0x00008F62
		// (set) Token: 0x060010F0 RID: 4336 RVA: 0x0000AB6C File Offset: 0x00008F6C
		private Label _Label58;
		internal virtual Label Label58
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000738 RID: 1848
		// (get) Token: 0x060010F1 RID: 4337 RVA: 0x0000AB75 File Offset: 0x00008F75
		// (set) Token: 0x060010F2 RID: 4338 RVA: 0x0000AB7F File Offset: 0x00008F7F
		private Label _lblcorteefectivoanterior;
		internal virtual Label lblcorteefectivoanterior
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000739 RID: 1849
		// (get) Token: 0x060010F3 RID: 4339 RVA: 0x0000AB88 File Offset: 0x00008F88
		// (set) Token: 0x060010F4 RID: 4340 RVA: 0x0000AB92 File Offset: 0x00008F92
		private Label _Label64;
		internal virtual Label Label64
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700073A RID: 1850
		// (get) Token: 0x060010F5 RID: 4341 RVA: 0x0000AB9B File Offset: 0x00008F9B
		// (set) Token: 0x060010F6 RID: 4342 RVA: 0x0000ABA5 File Offset: 0x00008FA5
		private Label _lblcorteanteriorvales;
		internal virtual Label lblcorteanteriorvales
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700073B RID: 1851
		// (get) Token: 0x060010F7 RID: 4343 RVA: 0x0000ABAE File Offset: 0x00008FAE
		// (set) Token: 0x060010F8 RID: 4344 RVA: 0x0000ABB8 File Offset: 0x00008FB8
		private Label _lblcorteanteriorotros;
		internal virtual Label lblcorteanteriorotros
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700073C RID: 1852
		// (get) Token: 0x060010F9 RID: 4345 RVA: 0x0000ABC1 File Offset: 0x00008FC1
		// (set) Token: 0x060010FA RID: 4346 RVA: 0x0000ABCB File Offset: 0x00008FCB
		private Label _lblcorteanteriordepositosenefectivo;
		internal virtual Label lblcorteanteriordepositosenefectivo
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700073D RID: 1853
		// (get) Token: 0x060010FB RID: 4347 RVA: 0x0000ABD4 File Offset: 0x00008FD4
		// (set) Token: 0x060010FC RID: 4348 RVA: 0x0000ABDE File Offset: 0x00008FDE
		private Label _lblcorteanteriorretirosefectivo;
		internal virtual Label lblcorteanteriorretirosefectivo
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700073E RID: 1854
		// (get) Token: 0x060010FD RID: 4349 RVA: 0x0000ABE7 File Offset: 0x00008FE7
		// (set) Token: 0x060010FE RID: 4350 RVA: 0x0000ABF1 File Offset: 0x00008FF1
		private Label _lblcorteanteriorpropinas;
		internal virtual Label lblcorteanteriorpropinas
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700073F RID: 1855
		// (get) Token: 0x060010FF RID: 4351 RVA: 0x0000ABFA File Offset: 0x00008FFA
		// (set) Token: 0x06001100 RID: 4352 RVA: 0x0000AC04 File Offset: 0x00009004
		private Label _lblcorteanteriorsaldo;
		internal virtual Label lblcorteanteriorsaldo
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000740 RID: 1856
		// (get) Token: 0x06001101 RID: 4353 RVA: 0x0000AC0D File Offset: 0x0000900D
		// (set) Token: 0x06001102 RID: 4354 RVA: 0x0000AC17 File Offset: 0x00009017
		private Label _lblcorteanteriorefectivofinal;
		internal virtual Label lblcorteanteriorefectivofinal
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000741 RID: 1857
		// (get) Token: 0x06001103 RID: 4355 RVA: 0x0000AC20 File Offset: 0x00009020
		// (set) Token: 0x06001104 RID: 4356 RVA: 0x0000AC2A File Offset: 0x0000902A
		private Label _lblcortefondoinicialanterior;
		internal virtual Label lblcortefondoinicialanterior
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000742 RID: 1858
		// (get) Token: 0x06001105 RID: 4357 RVA: 0x0000AC33 File Offset: 0x00009033
		// (set) Token: 0x06001106 RID: 4358 RVA: 0x0000AC3D File Offset: 0x0000903D
		private Label _Label65;
		internal virtual Label Label65
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000743 RID: 1859
		// (get) Token: 0x06001107 RID: 4359 RVA: 0x0000AC46 File Offset: 0x00009046
		// (set) Token: 0x06001108 RID: 4360 RVA: 0x0000AC50 File Offset: 0x00009050
		private Label _Label69;
		internal virtual Label Label69
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000744 RID: 1860
		// (get) Token: 0x06001109 RID: 4361 RVA: 0x0000AC59 File Offset: 0x00009059
		// (set) Token: 0x0600110A RID: 4362 RVA: 0x0000AC63 File Offset: 0x00009063
		private Panel _PanelCheqdetalle;
		internal virtual Panel PanelCheqdetalle
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000745 RID: 1861
		// (get) Token: 0x0600110B RID: 4363 RVA: 0x0000AC6C File Offset: 0x0000906C
		// (set) Token: 0x0600110C RID: 4364 RVA: 0x0000AC76 File Offset: 0x00009076
		private Panel _Panel11;
		internal virtual Panel Panel11
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000746 RID: 1862
		// (get) Token: 0x0600110D RID: 4365 RVA: 0x0000AC7F File Offset: 0x0000907F
		// (set) Token: 0x0600110E RID: 4366 RVA: 0x0000AC89 File Offset: 0x00009089
		private DataGridView _DataGridVerTicket;
		internal virtual DataGridView DataGridVerTicket
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000747 RID: 1863
		// (get) Token: 0x0600110F RID: 4367 RVA: 0x0000AC92 File Offset: 0x00009092
		// (set) Token: 0x06001110 RID: 4368 RVA: 0x0000AC9C File Offset: 0x0000909C
		private Panel _Panel12;
		internal virtual Panel Panel12
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000748 RID: 1864
		// (get) Token: 0x06001111 RID: 4369 RVA: 0x0000ACA5 File Offset: 0x000090A5
		// (set) Token: 0x06001112 RID: 4370 RVA: 0x0000ACAF File Offset: 0x000090AF
		private Label _lblnumchequevista;
		internal virtual Label lblnumchequevista
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000749 RID: 1865
		// (get) Token: 0x06001113 RID: 4371 RVA: 0x0000ACB8 File Offset: 0x000090B8
		// (set) Token: 0x06001114 RID: 4372 RVA: 0x0000ACC2 File Offset: 0x000090C2
		private Label _Label28;
		internal virtual Label Label28
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700074A RID: 1866
		// (get) Token: 0x06001115 RID: 4373 RVA: 0x0000ACCB File Offset: 0x000090CB
		// (set) Token: 0x06001116 RID: 4374 RVA: 0x0013B064 File Offset: 0x00139464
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

		// Token: 0x1700074B RID: 1867
		// (get) Token: 0x06001117 RID: 4375 RVA: 0x0000ACD5 File Offset: 0x000090D5
		// (set) Token: 0x06001118 RID: 4376 RVA: 0x0000ACDF File Offset: 0x000090DF
		private Label _Label70;
		internal virtual Label Label70
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700074C RID: 1868
		// (get) Token: 0x06001119 RID: 4377 RVA: 0x0000ACE8 File Offset: 0x000090E8
		// (set) Token: 0x0600111A RID: 4378 RVA: 0x0000ACF2 File Offset: 0x000090F2
		private Label _lblTipoArchivo;
		internal virtual Label lblTipoArchivo
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x0600111B RID: 4379 RVA: 0x0013B0A8 File Offset: 0x001394A8
		private void tb_KeyPress(object sender, KeyPressEventArgs e)
		{
			bool flag = !char.IsControl(e.KeyChar) & !char.IsDigit(e.KeyChar) & (Operators.CompareString(Conversions.ToString(e.KeyChar), ".", false) != 0);
			if (flag)
			{
				e.Handled = true;
			}
		}

		// Token: 0x0600111C RID: 4380 RVA: 0x0013B0FC File Offset: 0x001394FC
		private void TextBox_keyPress(object sender, KeyPressEventArgs e)
		{
			bool flag = e.KeyChar != '\b';
			if (flag)
			{
				e.Handled = !char.IsDigit(e.KeyChar);
			}
		}

		// Token: 0x0600111D RID: 4381 RVA: 0x0000ACFB File Offset: 0x000090FB
		private void PictureBox1_Click(object sender, EventArgs e)
		{
			base.Hide();
			this.PanelAplicar.Visible = false;
		}

		// Token: 0x0600111E RID: 4382 RVA: 0x0013B134 File Offset: 0x00139534
		private void llenaCombos()
		{
			SqlQuery sqlQuery = new SqlQuery();
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			this.cmbxEmpresa.Items.Clear();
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
			this.cmbxTipo.Items.Add("Sustituir Productos");
			sqlDataReader.Close();
			this.cmbxTipo.SelectedIndex = 0;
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

		// Token: 0x0600111F RID: 4383 RVA: 0x0013B294 File Offset: 0x00139694
		private void FrmRemplazarProductos_Load(object sender, EventArgs e)
		{
			SqlQuery sqlQuery = new SqlQuery();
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
			text = "select i from H";
			sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
			bool hasRows = sqlDataReader.HasRows;
			if (hasRows)
			{
				while (sqlDataReader.Read())
				{
					string text3 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
					bool flag2 = Operators.CompareString(text3, "0", false) != 0;
					if (flag2)
					{
						this.btnVistaPrevia.Enabled = false;
						this.llenaCombos();
						this.iniciaGridFolio();
						this.MostrarPRoductos();
						this.DoubleBufferedASD(this.dgvNotas, true);
						this.DoubleBufferedASD(this.DataGridCheques, true);
						this.DoubleBufferedASD(this.dgvProdNuevos, true);
						this.PanelAplicar.Visible = false;
						this.PanelCheqdetalle.Visible = false;
						this.Panelvercortes.Visible = false;
						this.cmbxSerie.Enabled = false;
						this.PanelVerProductos.Visible = false;
						this.habilitaControles(false);
						this.dgvNotas.Enabled = false;
						this.PanelChequesproductos.Visible = false;
						this.txtBuscarProducto.Enabled = false;
						this.PanelAsignarProducto.Visible = false;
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
						this.cmbxSerie.Text = "Todas";
						this.cmbAnio.Enabled = true;
						this.DataGridCheques.ClearSelection();
						this.dgvNotas.ClearSelection();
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
						this.BtnHorario.Visible = false;
						this.lbleditarturnos.Visible = false;
					}
					bool flag3 = Operators.CompareString(text3, "0", false) == 0;
					if (flag3)
					{
						this.habilitaControles(false);
						this.iniciaGridFolio();
						this.llenaCombos();
						this.dateHoraFin.Format = DateTimePickerFormat.Custom;
						this.dateHoraFin.CustomFormat = "hh:mm:ss tt";
						this.dateHoraIni.Format = DateTimePickerFormat.Custom;
						this.dateHoraIni.CustomFormat = "hh:mm:ss tt";
						this.dateFechaIni.Text = Conversions.ToString(this.dateFechaIni.MinDate);
						this.dateFechaFin.Text = Conversions.ToString(this.dateFechaFin.MinDate);
						this.btnVistaPrevia.Text = "Vista Previa";
						this.cmbAnio.Enabled = false;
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
						this.BtnHorario.Visible = false;
						this.lbleditarturnos.Visible = false;
						this.PanelAplicar.Visible = false;
						this.PanelCheqdetalle.Visible = false;
						this.Panelvercortes.Visible = false;
						this.btnVistaPrevia.Enabled = false;
						this.cmbxSerie.Enabled = false;
						this.PanelVerProductos.Visible = false;
						this.habilitaControles(false);
						this.dgvNotas.Enabled = false;
						this.PanelChequesproductos.Visible = false;
						this.txtBuscarProducto.Enabled = false;
						this.PanelAsignarProducto.Visible = false;
						Interaction.MsgBox("Necesitas asignar las formas de pago dentro de Parametros,para poder utilizar esta funcion!", MsgBoxStyle.OkOnly, null);
					}
				}
			}
		}

		// Token: 0x06001120 RID: 4384 RVA: 0x00010F50 File Offset: 0x0000F350
		public void DoubleBufferedASD(DataGridView dgv, bool setting)
		{
			Type type = dgv.GetType();
			PropertyInfo property = type.GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic);
			property.SetValue(dgv, setting, null);
		}

		// Token: 0x06001121 RID: 4385 RVA: 0x0013B7E0 File Offset: 0x00139BE0
		private void habilitaControles(bool boolDeasbilita)
		{
			if (boolDeasbilita)
			{
				this.groupParametros.Enabled = true;
				this.groupPeriodo.Enabled = true;
				this.dateHoraFin.Enabled = false;
				this.dateHoraIni.Enabled = false;
				this.dateFechaIni.Enabled = true;
				this.dateFechaFin.Enabled = true;
			}
			else
			{
				this.groupParametros.Enabled = false;
				this.ComboBox1.Enabled = false;
				this.dateFechaFin.Enabled = false;
				this.dateFechaIni.Enabled = false;
				this.dateHoraFin.Enabled = false;
				this.dateHoraIni.Enabled = false;
			}
		}

		// Token: 0x06001122 RID: 4386 RVA: 0x0013B894 File Offset: 0x00139C94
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

		// Token: 0x06001123 RID: 4387 RVA: 0x0013BB70 File Offset: 0x00139F70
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
						this.dgvNotas.Enabled = true;
						this.txtBuscarProducto.Enabled = true;
						this.btnVistaPrevia.Enabled = false;
						this.cmbxSerie.Enabled = true;
						this.BtnHorario.Visible = true;
						this.lbleditarturnos.Visible = true;
						try
						{
							foreach (object obj in ((IEnumerable)this.dgvNotas.Rows))
							{
								DataGridViewRow dataGridViewRow = (DataGridViewRow)obj;
								bool flag2 = Operators.ConditionalCompareObjectNotEqual(dataGridViewRow.Cells["ID Producto."].Value, "", false);
								if (flag2)
								{
									this.btnVistaPrevia.Enabled = true;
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
						this.dateFechaIni.MaxDate = new DateTime(2100, 1, 1);
						this.dateFechaFin.MaxDate = new DateTime(2100, 1, 1);
						this.dateFechaIni.MinDate = new DateTime(Conversions.ToInteger(this.cmbAnio.Text), Conversions.ToInteger(Tools.Gm(this.ComboBox1.Text)), 1);
						this.dateFechaFin.MinDate = new DateTime(Conversions.ToInteger(this.cmbAnio.Text), Conversions.ToInteger(Tools.Gm(this.ComboBox1.Text)), 1);
						bool flag3 = Operators.CompareString(Tools.Gm(this.ComboBox1.Text), "12", false) == 0;
						if (flag3)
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

		// Token: 0x06001124 RID: 4388 RVA: 0x0013BF18 File Offset: 0x0013A318
		private void iniciaGridFolio()
		{
			DataGridViewButtonColumn dataGridViewButtonColumn = new DataGridViewButtonColumn();
			DataGridViewButtonColumn dataGridViewButtonColumn2 = new DataGridViewButtonColumn();
			this.dgvNotas.Rows.Clear();
			this.dgvNotas.ColumnCount = 11;
			this.dgvNotas.Columns[0].Name = "ID Producto";
			this.dgvNotas.Columns[0].Visible = true;
			this.dgvNotas.Columns[0].ReadOnly = true;
			this.dgvNotas.Columns[0].Width = 60;
			this.dgvNotas.Columns[1].Name = "Descripcion";
			this.dgvNotas.Columns[1].Width = 230;
			this.dgvNotas.Columns[1].ReadOnly = true;
			this.dgvNotas.Columns[2].Name = "Precio";
			this.dgvNotas.Columns[2].Width = 80;
			this.dgvNotas.Columns[2].ReadOnly = true;
			this.dgvNotas.Columns[3].Name = "Precio sin impuestos";
			this.dgvNotas.Columns[3].Width = 80;
			this.dgvNotas.Columns[3].ReadOnly = true;
			this.dgvNotas.Columns[4].Name = "Impuesto.";
			this.dgvNotas.Columns[4].Width = 80;
			this.dgvNotas.Columns[4].ReadOnly = true;
			this.dgvNotas.Columns[5].Name = "ID Producto.";
			this.dgvNotas.Columns[5].Width = 60;
			this.dgvNotas.Columns[5].ReadOnly = true;
			this.dgvNotas.Columns[6].Name = "Cantidad";
			this.dgvNotas.Columns[6].Width = 60;
			this.dgvNotas.Columns[6].ReadOnly = false;
			this.dgvNotas.Columns[7].Name = "Producto a sustituir";
			this.dgvNotas.Columns[7].Width = 230;
			this.dgvNotas.Columns[7].ReadOnly = true;
			this.dgvNotas.Columns[8].Name = "Precio a sustituir";
			this.dgvNotas.Columns[8].Width = 80;
			this.dgvNotas.Columns[8].ReadOnly = true;
			this.dgvNotas.Columns[9].Name = "Precio sin impuestos a sustitur";
			this.dgvNotas.Columns[9].Width = 80;
			this.dgvNotas.Columns[9].ReadOnly = true;
			this.dgvNotas.Columns[10].Name = "Estado";
			this.dgvNotas.Columns[10].Width = 80;
			this.dgvNotas.Columns[10].Visible = false;
			this.dgvNotas.Columns[10].ReadOnly = true;
			dataGridViewButtonColumn2.Width = 60;
			dataGridViewButtonColumn2.Name = "Elegir Prod.";
			this.dgvNotas.Columns.Add(dataGridViewButtonColumn2);
			dataGridViewButtonColumn.Width = 60;
			dataGridViewButtonColumn.Name = "Borrar";
			this.dgvNotas.Columns.Add(dataGridViewButtonColumn);
		}

		// Token: 0x06001125 RID: 4389 RVA: 0x0013C32C File Offset: 0x0013A72C
		public void LimpiarGrids()
		{
			try
			{
				foreach (object obj in ((IEnumerable)this.dgvNotas.Rows))
				{
					DataGridViewRow dataGridViewRow = (DataGridViewRow)obj;
					bool flag = Conversions.ToBoolean(Operators.AndObject(Operators.CompareObjectNotEqual(dataGridViewRow.Cells["ID Producto."].Value, "", false), Operators.CompareObjectEqual(dataGridViewRow.Cells["Cantidad"].Value, "", false)));
					if (flag)
					{
						dataGridViewRow.Cells["Cantidad"].Value = "1";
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

		// Token: 0x06001126 RID: 4390 RVA: 0x0013C3FC File Offset: 0x0013A7FC
		public void MostrarPRoductos()
		{
			SqlQuery sqlQuery = new SqlQuery();
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			string text = "select a.idproducto ,b.descripcion, a.precio , a.preciosinimpuestos , a.impuesto1 ,a.bloqueado from productosdetalle A \r\n                    Inner join productos B on b.idproducto = a.idproducto order by a.idproducto asc";
			SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery.execReader(text);
			bool hasRows = sqlDataReader.HasRows;
			if (hasRows)
			{
				while (sqlDataReader.Read())
				{
					string text2 = Conversions.ToString(sqlDataReader[0]);
					string text3 = Conversions.ToString(sqlDataReader[1]);
					double num = Conversions.ToDouble(sqlDataReader[2]);
					double num2 = Conversions.ToDouble(sqlDataReader[3]);
					string text4 = Conversions.ToString(sqlDataReader[4]);
					string text5 = Conversions.ToString(sqlDataReader[5]);
					bool flag = Operators.ConditionalCompareObjectEqual(sqlDataReader[5], false, false);
					if (flag)
					{
						text5 = "0";
					}
					else
					{
						text5 = "1";
					}
					this.dgvNotas.Rows.Add(new object[]
					{
						text2,
						text3,
						num.ToString("N2"),
						num2.ToString("N2"),
						text4,
						"",
						"",
						"",
						"",
						"",
						text5
					});
				}
			}
			try
			{
				foreach (object obj in ((IEnumerable)this.dgvNotas.Rows))
				{
					DataGridViewRow dataGridViewRow = (DataGridViewRow)obj;
					bool flag2 = Operators.ConditionalCompareObjectEqual(dataGridViewRow.Cells["Estado"].Value, "0", false);
					if (flag2)
					{
						dataGridViewRow.DefaultCellStyle.BackColor = Color.White;
						bool flag3 = Operators.ConditionalCompareObjectEqual(dataGridViewRow.Cells["Precio"].Value, "0.00", false);
						if (flag3)
						{
							dataGridViewRow.DefaultCellStyle.BackColor = Color.Coral;
						}
					}
					else
					{
						dataGridViewRow.Cells["Estado"].Value = "1";
						dataGridViewRow.DefaultCellStyle.BackColor = Color.Yellow;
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
			text = "SELECT TOP 1 A from N";
			sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
			bool hasRows2 = sqlDataReader.HasRows;
			if (hasRows2)
			{
				try
				{
					foreach (object obj2 in ((IEnumerable)this.dgvNotas.Rows))
					{
						DataGridViewRow dataGridViewRow2 = (DataGridViewRow)obj2;
						string text6 = Conversions.ToString(dataGridViewRow2.Cells["ID Producto"].Value);
						bool flag4 = Operators.ConditionalCompareObjectNotEqual(dataGridViewRow2.Cells["ID Producto"].Value, "", false);
						if (flag4)
						{
							text = "SELECT a , b , c  from N where a = '" + Tools.Encriptar(text6.ToString().Trim()) + "'";
							sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
							bool hasRows3 = sqlDataReader.HasRows;
							if (hasRows3)
							{
								while (sqlDataReader.Read())
								{
									string text7 = Conversions.ToString(sqlDataReader[1]);
									string text8 = Conversions.ToString(sqlDataReader[2]);
									text = "select a.idproducto ,b.descripcion, a.precio , a.preciosinimpuestos , a.impuesto1 ,a.bloqueado from productosdetalle A \r\n                                    Inner join productos B on b.idproducto = a.idproducto where a.idproducto = '" + Tools.Desencriptar(text7.ToString().Trim()) + "'";
									sqlDataReader = (SqlDataReader)sqlQuery.execReader(text);
									bool hasRows4 = sqlDataReader.HasRows;
									if (hasRows4)
									{
										while (sqlDataReader.Read())
										{
											string text9 = Conversions.ToString(sqlDataReader[1]);
											double num3 = Conversions.ToDouble(sqlDataReader[2]);
											double num4 = Conversions.ToDouble(sqlDataReader[3]);
											dataGridViewRow2.Cells["ID Producto."].Value = Tools.Desencriptar(text7.ToString().Trim());
											dataGridViewRow2.Cells["Producto a sustituir"].Value = text9;
											dataGridViewRow2.Cells["Precio a sustituir"].Value = num3.ToString("N2");
											dataGridViewRow2.Cells["Precio sin impuestos a sustitur"].Value = num4.ToString("N2");
											dataGridViewRow2.Cells["Cantidad"].Value = Tools.Desencriptar(text8.ToString().Trim());
											dataGridViewRow2.DefaultCellStyle.BackColor = Color.Red;
											dataGridViewRow2.DefaultCellStyle.Font = new Font("Microsoft Sans Serif", 8f, FontStyle.Bold);
										}
									}
								}
							}
							sqlDataReader.Close();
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
			this.dgvNotas.RowsDefaultCellStyle.ForeColor = Color.Black;
			this.dgvNotas.DefaultCellStyle.BackColor = Color.White;
			sqlDataReader.Close();
			this.dgvNotas.ClearSelection();
		}

		// Token: 0x06001127 RID: 4391 RVA: 0x000020A9 File Offset: 0x000004A9
		private void dgvNotas_CellContentClick(object sender, DataGridViewCellEventArgs e)
		{
		}

		// Token: 0x06001128 RID: 4392 RVA: 0x0013C93C File Offset: 0x0013AD3C
		private void dgvNotas_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			int rowIndex = e.RowIndex;
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			bool flag = e.RowIndex >= 0 && e.ColumnIndex == 12;
			if (flag)
			{
				string text = Conversions.ToString(this.dgvNotas.Rows[rowIndex].Cells["ID Producto"].Value);
				string text2 = "DELETE FROM N where a = '" + Tools.Encriptar(text.ToString().Trim()) + "'";
				sqlQuery_Conn.execQuery_conn(text2);
				this.dgvNotas.Rows[rowIndex].Cells["ID Producto."].Value = "";
				this.dgvNotas.Rows[rowIndex].Cells["Producto a sustituir"].Value = "";
				this.dgvNotas.Rows[rowIndex].Cells["Precio a sustituir"].Value = "";
				this.dgvNotas.Rows[rowIndex].Cells["Cantidad"].Value = "";
				this.dgvNotas.Rows[rowIndex].Cells["Precio sin impuestos a sustitur"].Value = "";
				this.dgvNotas.Rows[rowIndex].DefaultCellStyle.BackColor = Color.White;
				this.dgvNotas.Rows[rowIndex].DefaultCellStyle.Font = new Font("Microsoft Sans Serif", 7.875f, FontStyle.Regular);
				try
				{
					foreach (object obj in ((IEnumerable)this.dgvNotas.Rows))
					{
						DataGridViewRow dataGridViewRow = (DataGridViewRow)obj;
						bool flag2 = Conversions.ToBoolean(Operators.AndObject(Operators.CompareObjectEqual(dataGridViewRow.Cells["Estado"].Value, "0", false), Operators.CompareObjectEqual(dataGridViewRow.Cells["ID Producto."].Value, "", false)));
						if (flag2)
						{
							dataGridViewRow.DefaultCellStyle.BackColor = Color.White;
							bool flag3 = Operators.ConditionalCompareObjectEqual(dataGridViewRow.Cells["Precio"].Value, "0.00", false);
							if (flag3)
							{
								dataGridViewRow.DefaultCellStyle.BackColor = Color.Coral;
							}
						}
						bool flag4 = Conversions.ToBoolean(Operators.AndObject(Operators.CompareObjectEqual(dataGridViewRow.Cells["Estado"].Value, "1", false), Operators.CompareObjectEqual(dataGridViewRow.Cells["ID Producto."].Value, "", false)));
						if (flag4)
						{
							dataGridViewRow.Cells["Estado"].Value = "1";
							dataGridViewRow.DefaultCellStyle.BackColor = Color.Yellow;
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
			bool flag5 = e.RowIndex >= 0 && e.ColumnIndex == 11;
			if (flag5)
			{
				string text3 = Conversions.ToString(this.dgvNotas.Rows[rowIndex].Cells["ID Producto"].Value);
				this.lblidproducto.Text = text3;
				this.dgvNotas.Enabled = false;
				this.PanelChequesproductos.Visible = false;
				this.Panel1.Visible = true;
				this.PanelAsignarProducto.Visible = true;
				this.iniciaGridNuevoProducto();
				this.MostrarPRoductos1();
				bool flag6 = this.dgvNotas.SelectedRows.Count > 0;
				if (flag6)
				{
					int index = this.dgvNotas.CurrentRow.Index;
					this.lnlnumerodefila.Text = Conversions.ToString(index);
				}
			}
			this.dgvNotas.ClearSelection();
			this.txtBuscarProdNuevo.Focus();
		}

		// Token: 0x06001129 RID: 4393 RVA: 0x000020A9 File Offset: 0x000004A9
		private void PictureBox2_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x0600112A RID: 4394 RVA: 0x0013CD78 File Offset: 0x0013B178
		private void iniciaGridChequesProducto()
		{
			this.DoubleBufferedASD(this.DataGridCheques, true);
			DataGridViewButtonColumn dataGridViewButtonColumn = new DataGridViewButtonColumn();
			DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn = new DataGridViewCheckBoxColumn();
			this.DataGridCheques.Rows.Clear();
			this.DataGridCheques.ColumnCount = 16;
			this.DataGridCheques.Columns[0].Name = "id_folio";
			this.DataGridCheques.Columns[0].Visible = false;
			this.DataGridCheques.Columns[1].Name = "Serie";
			this.DataGridCheques.Columns[1].Visible = true;
			this.DataGridCheques.Columns[1].Width = 70;
			this.DataGridCheques.Columns[2].Name = "Folio Cuenta";
			this.DataGridCheques.Columns[2].Width = 70;
			this.DataGridCheques.Columns[3].Name = "Folio Nota Consumo";
			this.DataGridCheques.Columns[3].Width = 70;
			this.DataGridCheques.Columns[4].Name = "Mesa";
			this.DataGridCheques.Columns[4].Width = 70;
			this.DataGridCheques.Columns[5].Name = "Fecha";
			this.DataGridCheques.Columns[5].Width = 170;
			this.DataGridCheques.Columns[6].Name = "Descuento %";
			this.DataGridCheques.Columns[6].Width = 90;
			this.DataGridCheques.Columns[7].Name = "Facturado";
			this.DataGridCheques.Columns[7].Width = 70;
			this.DataGridCheques.Columns[8].Name = "Total Original";
			this.DataGridCheques.Columns[8].Width = 90;
			this.DataGridCheques.Columns[9].Name = "Total Prod. Encontrados";
			this.DataGridCheques.Columns[9].Width = 90;
			this.DataGridCheques.Columns[10].Name = "Total con Descuento";
			this.DataGridCheques.Columns[10].Width = 70;
			this.DataGridCheques.Columns[11].Name = "Efectivo";
			this.DataGridCheques.Columns[11].Width = 70;
			this.DataGridCheques.Columns[12].Name = "Tarjeta";
			this.DataGridCheques.Columns[12].Width = 70;
			this.DataGridCheques.Columns[13].Name = "Vales";
			this.DataGridCheques.Columns[13].Width = 70;
			this.DataGridCheques.Columns[14].Name = "Otros";
			this.DataGridCheques.Columns[14].Width = 70;
			this.DataGridCheques.Columns[15].Name = "Propina";
			this.DataGridCheques.Columns[15].Width = 70;
			dataGridViewButtonColumn.Width = 70;
			dataGridViewButtonColumn.Name = "Ver Ticket";
			this.DataGridCheques.Columns.Add(dataGridViewButtonColumn);
			dataGridViewCheckBoxColumn.Width = 70;
			dataGridViewCheckBoxColumn.Name = "Modificar";
			this.DataGridCheques.Columns.Add(dataGridViewCheckBoxColumn);
		}

		// Token: 0x0600112B RID: 4395 RVA: 0x0013D188 File Offset: 0x0013B588
		private void PictureBox2_Click_1(object sender, EventArgs e)
		{
			this.PanelChequesproductos.Visible = false;
			this.dgvNotas.Enabled = true;
			this.Panel1.Visible = true;
			this.PanelAplicar.Visible = false;
			this.btnVistaPrevia.Enabled = true;
		}

		// Token: 0x0600112C RID: 4396 RVA: 0x000020A9 File Offset: 0x000004A9
		private void DataGridCheques_CellContentClick(object sender, DataGridViewCellEventArgs e)
		{
		}

		// Token: 0x0600112D RID: 4397 RVA: 0x0013D1D8 File Offset: 0x0013B5D8
		private void DataGridCheques_CellClick(object sender, DataGridViewCellEventArgs e)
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
			int rowIndex = e.RowIndex;
			SqlQuery sqlQuery = new SqlQuery();
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			double num = 0.0;
			int num2 = 900;
			int num3 = 0;
			double num4 = Conversions.ToDouble(this.txtDifTarjeta.Text);
			double num5 = Conversions.ToDouble(this.txtEfectivoFiscal.Text);
			double num6 = Conversions.ToDouble(this.txtEfectivoCaja.Text);
			double num7 = Conversions.ToDouble(this.txtdifotros.Text);
			double num8 = Conversions.ToDouble(this.txtdifvales.Text);
			double num9 = Conversions.ToDouble(this.txtVentaFacturada.Text);
			bool flag = Operators.CompareString(this.lblTipoArchivo.Text, "ARCHIVO REAL", false) == 0;
			if (flag)
			{
				bool flag2 = e.RowIndex >= 0 && e.ColumnIndex == 17;
				if (flag2)
				{
					bool flag3 = Operators.ConditionalCompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Modificar"].Value, false, false);
					if (flag3)
					{
						this.DataGridCheques.Rows[rowIndex].Cells["Modificar"].Value = true;
						this.DataGridCheques.Rows[rowIndex].DefaultCellStyle.BackColor = Color.Red;
						this.DataGridCheques.Rows[rowIndex].DefaultCellStyle.Font = new Font("Microsoft Sans Serif", 8f, FontStyle.Bold);
						TextBox textBox;
						(textBox = this.txtCuentasModificar).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + 1.0);
						string text = Conversions.ToString(this.DataGridCheques.Rows[rowIndex].Cells["id_folio"].Value);
						double num10 = Conversions.ToDouble(this.dblPrecioPodAnterior.ToString());
						double num11 = Conversions.ToDouble(this.dblPrecioProdSustituir.ToString());
						string text2 = Conversions.ToString(this.DataGridCheques.Rows[rowIndex].Cells["Total Prod. Encontrados"].Value);
						double num12 = Conversions.ToDouble(this.DataGridCheques.Rows[rowIndex].Cells["Total Original"].Value);
						string text3 = "Select Foliodet from Cheqdet where foliodet ='" + text + "' and cantidad > '1'";
						SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery.execReader(text3);
						bool hasRows = sqlDataReader.HasRows;
						if (hasRows)
						{
							text3 = string.Concat(new string[]
							{
								"Insert Into ",
								Tools.BaseDatos_Modulo,
								".dbo.FF ( a,\r\n                                b,\r\n                                c,\r\n                                d,\r\n                                e,\r\n                                f,\r\n                                g,\r\n                                h,\r\n                                i,\r\n                                j,\r\n                                k,\r\n                                l,\r\n                                m,\r\n                                n,\r\n                                o,\r\n                                p,\r\n                                q,\r\n                                r,\r\n                                s,\r\n                                t,\r\n                                u,\r\n                                w,\r\n                                x,\r\n                                y,\r\n                                z,\r\n                                aa,\r\n                                bb,\r\n                                cc,\r\n                                dd,\r\n                                ee,\r\n                                ff,\r\n                                gg,\r\n                                hh,\r\n                                ii,\r\n                                jj,\r\n                                kk,\r\n                                ll,\r\n                                mm,\r\n                                nn,\r\n                                oo,\r\n                                pp,\r\n                                qq,\r\n                                rr,\r\n                                ss,\r\n                                tt,\r\n                                uu,\r\n                                ww,\r\n                                xx,\r\n                                yy,\r\n                                zz)\r\n\r\n\r\n\r\n                select foliodet , movimiento , comanda ,cantidad, idproducto , precio , descuento ,  impuesto1 , impuesto2 , impuesto3 , preciosinimpuestos , tiempo , hora ,\r\n                modificador , mitad ,comentario , idestacion , usuariodescuento , comentariodescuento , idtipodescuento , Isnull(horaproduccion,'') as horaproduccion , idproductocompuesto , \r\n                productocompuestoprincipal , preciocatalogo , marcar , idmeseroproducto , ISNULL(prioridadproduccion,'') as prioridadproduccion , estatuspatin , idcortesia , numerotarjeta ,\r\n                estadomonitor , ISNULL(llavemovto,'') as llavemovto , ISNULL(horameserofinalizado,'')  as horameserofinalizado , ISNULL(meserofinalizado,'') as meserofinalizado , sistema_envio ,\r\n                ISNULL(idturno_cierre,'') , ISNULL(procesado,'0') , promovolumen , iddispositivo , productsyncidsr , subtotalsrx , totalsrx , idmovtobillar, ISNULL(idlistaprecio,'') as idlistaprecio , \r\n                ISNULL(tipocambio,'') as tipocambio , impuestoimporte3 , estrateca_DiscountCode , estrateca_DiscountID , estrateca_DiscountAmount , ISNULL(saledetailid,0) as saledetailid\r\n                from cheqdet where foliodet = '",
								text,
								"'"
							});
							sqlQuery.execQuery(text3);
						}
						sqlDataReader.Close();
						text3 = "select foliodet , movimiento , comanda ,cantidad, idproducto , precio , descuento ,  impuesto1 , impuesto2 , impuesto3 , preciosinimpuestos , tiempo , hora ,\r\n                modificador , mitad ,comentario , idestacion , usuariodescuento , comentariodescuento , idtipodescuento , Isnull(horaproduccion,'') as horaproduccion , idproductocompuesto , \r\n                productocompuestoprincipal , preciocatalogo , marcar , idmeseroproducto , ISNULL(prioridadproduccion,'') as prioridadproduccion , estatuspatin , idcortesia , numerotarjeta ,\r\n                estadomonitor , ISNULL(llavemovto,'') as llavemovto , ISNULL(horameserofinalizado,'')  as horameserofinalizado , ISNULL(meserofinalizado,'') as meserofinalizado , sistema_envio ,\r\n                ISNULL(idturno_cierre,'') , ISNULL(procesado,'0') , promovolumen , iddispositivo , productsyncidsr , subtotalsrx , totalsrx , idmovtobillar, ISNULL(idlistaprecio,'') as idlistaprecio , \r\n                ISNULL(tipocambio,'') as tipocambio , impuestoimporte3 , estrateca_DiscountCode , estrateca_DiscountID , estrateca_DiscountAmount , ISNULL(saledetailid,0) as saledetailid\r\n                from cheqdet where foliodet = '" + text + "' and cantidad > 1 ";
						sqlDataReader = (SqlDataReader)sqlQuery.execReader(text3);
						bool hasRows2 = sqlDataReader.HasRows;
						string text43;
						bool hasRows4;
						checked
						{
							if (hasRows2)
							{
								while (sqlDataReader.Read())
								{
									int num13 = Conversions.ToInteger(sqlDataReader[3]);
									string text4 = Conversions.ToString(sqlDataReader[2]);
									string text5 = Conversions.ToString(sqlDataReader[4]);
									double num14 = Conversions.ToDouble(sqlDataReader[5]);
									double num15 = Conversions.ToDouble(sqlDataReader[6]);
									double num16 = Conversions.ToDouble(sqlDataReader[7]);
									double num17 = Conversions.ToDouble(sqlDataReader[8]);
									double num18 = Conversions.ToDouble(sqlDataReader[9]);
									double num19 = Conversions.ToDouble(sqlDataReader[10]);
									string text6 = Conversions.ToString(sqlDataReader[11]);
									DateTime dateTime = Conversions.ToDate(sqlDataReader[12]);
									string text7 = Conversions.ToString(sqlDataReader[13]);
									string text8 = Conversions.ToString(sqlDataReader[14]);
									string text9 = Conversions.ToString(sqlDataReader[15]);
									string text10 = Conversions.ToString(sqlDataReader[16]);
									string text11 = Conversions.ToString(sqlDataReader[17]);
									string text12 = Conversions.ToString(sqlDataReader[18]);
									string text13 = Conversions.ToString(sqlDataReader[19]);
									DateTime dateTime2 = Conversions.ToDate(sqlDataReader[20]);
									string text14 = Conversions.ToString(sqlDataReader[21]);
									string text15 = Conversions.ToString(sqlDataReader[22]);
									double num20 = Conversions.ToDouble(sqlDataReader[23]);
									string text16 = Conversions.ToString(sqlDataReader[24]);
									string text17 = Conversions.ToString(sqlDataReader[25]);
									string text18 = Conversions.ToString(sqlDataReader[26]);
									string text19 = Conversions.ToString(sqlDataReader[27]);
									string text20 = Conversions.ToString(sqlDataReader[28]);
									string text21 = Conversions.ToString(sqlDataReader[29]);
									string text22 = Conversions.ToString(sqlDataReader[30]);
									string text23 = Conversions.ToString(sqlDataReader[31]);
									string text24 = Conversions.ToString(sqlDataReader[32]);
									string text25 = Conversions.ToString(sqlDataReader[33]);
									string text26 = Conversions.ToString(sqlDataReader[34]);
									string text27 = Conversions.ToString(sqlDataReader[35]);
									string text28 = Conversions.ToString(sqlDataReader[36]);
									string text29 = Conversions.ToString(sqlDataReader[37]);
									string text30 = Conversions.ToString(sqlDataReader[38]);
									string text31 = Conversions.ToString(sqlDataReader[39]);
									string text32 = Conversions.ToString(sqlDataReader[40]);
									string text33 = Conversions.ToString(sqlDataReader[41]);
									string text34 = Conversions.ToString(sqlDataReader[42]);
									string text35 = Conversions.ToString(sqlDataReader[43]);
									string text36 = Conversions.ToString(sqlDataReader[44]);
									double num21 = Conversions.ToDouble(sqlDataReader[45]);
									string text37 = Conversions.ToString(sqlDataReader[46]);
									string text38 = Conversions.ToString(sqlDataReader[47]);
									string text39 = Conversions.ToString(sqlDataReader[48]);
									string text40 = Conversions.ToString(sqlDataReader[49]);
									int num22 = num13;
									for (int i = 1; i <= num22; i++)
									{
										text3 = string.Concat(new string[]
										{
											"insert into cheqdet (\r\n                                Foliodet,\r\n                                movimiento,\r\n                                comanda,\r\n                                cantidad,\r\n                                idproducto,\r\n                                descuento,\r\n                                precio,\r\n                                impuesto1,\r\n                                impuesto2,\r\n                                impuesto3,\r\n                                preciosinimpuestos,\r\n                                tiempo,\r\n                                hora,\r\n                                modificador,\r\n                                mitad,\r\n                                comentario,\r\n                                idestacion,\r\n                                usuariodescuento,\r\n                                comentariodescuento,\r\n                                idtipodescuento,\r\n                                horaproduccion,\r\n                                idproductocompuesto,\r\n                                productocompuestoprincipal,\r\n                                preciocatalogo,\r\n                                marcar,\r\n                                idmeseroproducto,\r\n                                prioridadproduccion,\r\n                                estatuspatin,\r\n                                idcortesia,\r\n                                numerotarjeta,\r\n                                estadomonitor,\r\n                                llavemovto,\r\n                                horameserofinalizado,\r\n                                meserofinalizado,\r\n                                sistema_envio,\r\n                                idturno_cierre,\r\n                                procesado,\r\n                                promovolumen,\r\n                                iddispositivo,\r\n                                productsyncidsr,\r\n                                subtotalsrx,\r\n                                totalsrx,\r\n                                idmovtobillar,\r\n                                idlistaprecio,\r\n                                tipocambio,\r\n                                impuestoimporte3,\r\n                                estrateca_DiscountCode,\r\n                                estrateca_DiscountID,\r\n                                estrateca_DiscountAmount,\r\n                                saledetailid\r\n\r\n                               )\r\n\r\n\r\n                                Values(\r\n                                '",
											text.ToString(),
											"',\r\n                                '",
											num2.ToString(),
											"',\r\n                                '',\r\n                                '1',\r\n                                '",
											text5.ToString(),
											"',\r\n                                '",
											num15.ToString(),
											"',\r\n                                '",
											num14.ToString("N2"),
											"',\r\n                                '",
											num16.ToString("N2"),
											"',\r\n                                '",
											num17.ToString("N2"),
											"',\r\n                                '",
											num18.ToString("N2"),
											"',\r\n                                '",
											num19.ToString("N2"),
											"',\r\n                                '",
											text6,
											"',\r\n                                '",
											dateTime.ToString(Tools.strFormatoFechaLargo),
											"',\r\n                                '",
											text7.ToString(),
											"',\r\n                                '",
											text8.ToString(),
											"',\r\n                                '",
											text9.ToString(),
											"',\r\n                                '",
											text10.ToString(),
											"',\r\n                                '",
											text11,
											"',\r\n                                '",
											text12.ToString(),
											"',\r\n                                '",
											text13.ToString(),
											"',\r\n                                '",
											dateTime2.ToString(Tools.strFormatoFechaLargo),
											"',\r\n                                '",
											text14.ToString(),
											"',\r\n                                '",
											text15.ToString(),
											"',\r\n                                '",
											num20.ToString("N2"),
											"',\r\n                                '",
											text16.ToString(),
											"',\r\n                                '",
											text17.ToString(),
											"',\r\n                                '",
											text18.ToString(),
											"',\r\n                                ",
											text19.ToString(),
											",\r\n                                '",
											text20.ToString(),
											"',\r\n                                '",
											text21.ToString(),
											"',\r\n                                '",
											text22.ToString(),
											"',\r\n                                '",
											text23.ToString(),
											"',\r\n                                '",
											text24.ToString(),
											"',\r\n                                '",
											text25.ToString(),
											"',\r\n                                '",
											text26.ToString(),
											"',\r\n                                '",
											text27.ToString(),
											"',\r\n                                '",
											text28.ToString(),
											"',\r\n                                '",
											text29.ToString(),
											"',\r\n                                '",
											text30.ToString(),
											"',\r\n                                '",
											text31.ToString(),
											"',\r\n                                '",
											text32.ToString(),
											"',\r\n                                '",
											text33.ToString(),
											"',\r\n                                '",
											text34.ToString(),
											"',\r\n                                '",
											text35.ToString(),
											"',\r\n                                '",
											text36.ToString(),
											"',\r\n                                '",
											num21.ToString("N2"),
											"',                            \r\n                                '",
											text37.ToString(),
											"',\r\n                                '",
											text38.ToString(),
											"',\r\n                                '",
											text39,
											"',\r\n                                '",
											text40.ToString(),
											"')"
										});
										sqlQuery.execQuery(text3);
										num2++;
									}
									text3 = string.Concat(new string[]
									{
										"DELETE FROM CHEQDET WHERE Cantidad = '",
										num13.ToString(),
										"' and Foliodet = '",
										text,
										"'"
									});
									sqlQuery.execQuery(text3);
									num2 = 900;
								}
								text3 = "SELECT foliodet , movimiento , hora , idproducto , precio from cheqdet WITH (NOLOCK) where foliodet ='" + text + "' order by movimiento asc";
								sqlDataReader = (SqlDataReader)sqlQuery.execReader(text3);
								bool hasRows3 = sqlDataReader.HasRows;
								if (hasRows3)
								{
									while (sqlDataReader.Read())
									{
										string text41 = Conversions.ToString(sqlDataReader[1]);
										DateTime dateTime3 = Conversions.ToDate(sqlDataReader[2]);
										num3++;
										double num23 = Conversions.ToDouble(sqlDataReader[4]);
										string text42 = Conversions.ToString(sqlDataReader[3]);
										text3 = string.Concat(new string[]
										{
											"Set transaction isolation level read uncommitted\r\n\r\n                                                Update cheqdet set movimiento ='",
											num3.ToString(),
											"' where foliodet = '",
											text,
											"' and movimiento= '",
											text41.ToString(),
											"' and idproducto='",
											text42.ToString(),
											"' and hora = '",
											dateTime3.ToString(Tools.strFormatoFechaLargo),
											"' and Precio='",
											num23.ToString("N2"),
											"'"
										});
										sqlQuery.execQuery(text3);
									}
									num3 = 0;
								}
							}
							sqlDataReader.Close();
							text43 = "";
							try
							{
								foreach (object obj in ((IEnumerable)this.dgvNotas.Rows))
								{
									DataGridViewRow dataGridViewRow = (DataGridViewRow)obj;
									bool flag4 = Operators.ConditionalCompareObjectNotEqual(dataGridViewRow.Cells["ID Producto."].Value, "", false);
									if (flag4)
									{
										text43 += "'";
										text43 = Conversions.ToString(Operators.AddObject(text43, dataGridViewRow.Cells["ID Producto"].Value));
										text43 += "'";
										text43 += ",";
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
							text43 = text43.Remove(text43.Length - 1, 1);
							text3 = ("Select foliodet , movimiento , cantidad , idproducto , precio , impuesto1 , preciosinimpuestos  , descuento from cheqdet where idproducto in  (" + text43 + ") and foliodet = " + text) ?? "";
							sqlDataReader = (SqlDataReader)sqlQuery.execReader(text3);
							hasRows4 = sqlDataReader.HasRows;
						}
						if (hasRows4)
						{
							while (sqlDataReader.Read())
							{
								string text44 = Conversions.ToString(sqlDataReader[0]);
								string text45 = Conversions.ToString(sqlDataReader[1]);
								string text46 = Conversions.ToString(sqlDataReader[2]);
								string text47 = Conversions.ToString(sqlDataReader[3]);
								double num24 = Conversions.ToDouble(sqlDataReader[4]);
								double num25 = Conversions.ToDouble(sqlDataReader[5]);
								double num26 = Conversions.ToDouble(sqlDataReader[6]);
								double num27 = Conversions.ToDouble(sqlDataReader[7]);
								double num28 = Conversions.ToDouble(text46) * num26 - Conversions.ToDouble(text46) * num26 / 100.0 * num27;
								double num29 = (Conversions.ToDouble(text46) * num26 - Conversions.ToDouble(text46) * num26 / 100.0 * num27) / 100.0 * num25;
								double num30 = num28 + num29;
								text3 = string.Concat(new string[]
								{
									"Insert into F (a,b,c,d,e,f,g,h,i,j) \r\n                                values ('",
									text44,
									"','",
									text45,
									"','",
									text46,
									"','",
									text47.ToString(),
									"','",
									num24.ToString("N2"),
									"','",
									num25.ToString("N2"),
									"','",
									num26.ToString("N2"),
									"' , '",
									num27.ToString("N2"),
									"' , '",
									num30.ToString("N2"),
									"' , '0')"
								});
								sqlQuery_Conn.execQuery_conn(text3);
								text3 = "SELECT b , c FROM N WHERE a = '" + Tools.Encriptar(text47).ToString().Trim() + "'";
								SqlDataReader sqlDataReader2 = (SqlDataReader)sqlQuery_Conn.execReader_conn(text3);
								bool flag5 = sqlDataReader2.Read();
								if (flag5)
								{
									string text48 = Tools.Desencriptar(Conversions.ToString(sqlDataReader2[0])).ToString().Trim();
									double num31 = Conversions.ToDouble(Tools.Desencriptar(Conversions.ToString(sqlDataReader2[1])).ToString().Trim());
									text3 = string.Concat(new string[]
									{
										"Update F set d = '",
										text48.ToString(),
										"' , c = '",
										num31.ToString("0.0000"),
										"' WHERE \r\n                                d ='",
										text47.ToString(),
										"' and a = '",
										text,
										"'"
									});
									sqlQuery_Conn.execQuery_conn(text3);
									text3 = "SELECT precio , preciosinimpuestos FROM ProductosDetalle WHERE idProducto = '" + text48 + "'";
									SqlDataReader sqlDataReader3 = (SqlDataReader)sqlQuery.execReader(text3);
									bool flag6 = sqlDataReader3.Read();
									if (flag6)
									{
										double num32 = Conversions.ToDouble(sqlDataReader3[0]);
										double num33 = Conversions.ToDouble(sqlDataReader3[1]);
										text3 = string.Concat(new string[]
										{
											"Update F set e = '",
											num32.ToString("N2"),
											"'  , g = '",
											num33.ToString("N2"),
											"'  WHERE \r\n                                d ='",
											text48.ToString(),
											"' and a = '",
											text,
											"'"
										});
										sqlQuery_Conn.execQuery_conn(text3);
									}
									sqlDataReader3.Close();
								}
								sqlDataReader2.Close();
							}
						}
						sqlDataReader.Close();
						text3 = "SELECT a , c  , e  , f , g , h , b   FROM F WHERE a = '" + text + "'  order by a ASC";
						sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text3);
						bool hasRows5 = sqlDataReader.HasRows;
						if (hasRows5)
						{
							while (sqlDataReader.Read())
							{
								string text49 = Conversions.ToString(sqlDataReader[0]);
								double num34 = Conversions.ToDouble(sqlDataReader[1]);
								double num35 = Conversions.ToDouble(sqlDataReader[2]);
								double num36 = Conversions.ToDouble(sqlDataReader[3]);
								double num37 = Conversions.ToDouble(sqlDataReader[4]);
								double num38 = Conversions.ToDouble(sqlDataReader[5]);
								string text50 = Conversions.ToString(sqlDataReader[6]);
								double num39 = num34 * num37 - num34 * num37 / 100.0 * num38;
								double num40 = (num34 * num37 - num34 * num37 / 100.0 * num38) / 100.0 * num36;
								double num41 = num39 + num40;
								text3 = string.Concat(new string[]
								{
									"UPDATE F SET i = '",
									Math.Round(num41).ToString("N2"),
									"' WHERE a = '",
									text49,
									"' AND b = '",
									text50,
									"'"
								});
								sqlQuery_Conn.execQuery_conn(text3);
							}
						}
						sqlDataReader.Close();
						text3 = ("Select foliodet , cantidad , precio , impuesto1 , preciosinimpuestos , descuento , movimiento from cheqdet where idproducto In  (" + text43 + ") And foliodet =  " + text) ?? "";
						sqlDataReader = (SqlDataReader)sqlQuery.execReader(text3);
						bool hasRows6 = sqlDataReader.HasRows;
						double num42 = default(double);
						if (hasRows6)
						{
							num42 = 0.0;
							double num48 = default(double);
							double num49 = default(double);
							while (sqlDataReader.Read())
							{
								string text51 = Conversions.ToString(sqlDataReader[0]);
								double num43 = Conversions.ToDouble(sqlDataReader[1]);
								double num44 = Conversions.ToDouble(sqlDataReader[2]);
								double num45 = Conversions.ToDouble(sqlDataReader[3]);
								double num46 = Conversions.ToDouble(sqlDataReader[4]);
								double num47 = Conversions.ToDouble(sqlDataReader[5]);
								string text52 = Conversions.ToString(sqlDataReader[6]);
								num48 += num43 * num46 - num43 * num46 / 100.0 * num47;
								num49 += (num43 * num46 - num43 * num46 / 100.0 * num47) / 100.0 * num45;
							}
							num42 = num48 + num49;
							sqlDataReader.Close();
						}
						text3 = "Select sum(i) FROM F where a='" + text.ToString() + "'";
						sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text3);
						bool hasRows7 = sqlDataReader.HasRows;
						if (hasRows7)
						{
							while (sqlDataReader.Read())
							{
								double num50 = Conversions.ToDouble(sqlDataReader[0]);
								double num51 = num12;
								this.DataGridCheques.Rows[rowIndex].Cells["Total con Descuento"].Value = (num51 - num42 + num50).ToString("N2");
								num = Conversions.ToDouble(this.DataGridCheques.Rows[rowIndex].Cells["Total con Descuento"].Value);
							}
							sqlDataReader.Close();
						}
						bool flag7 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Modificar"].Value, true, false), Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Otros"].Value, 0, false)), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Efectivo"].Value, this.DataGridCheques.Rows[rowIndex].Cells["Total con Descuento"].Value, false)), Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Vales"].Value, 0, false)), Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Tarjeta"].Value, 0, false)));
						if (flag7)
						{
							num5 = Conversions.ToDouble(Operators.SubtractObject(num5, this.DataGridCheques.Rows[rowIndex].Cells["Efectivo"].Value));
							num6 = Conversions.ToDouble(Operators.SubtractObject(num6, this.DataGridCheques.Rows[rowIndex].Cells["Efectivo"].Value));
							text3 = "SELECT i from H";
							sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text3);
							bool flag8 = sqlDataReader.Read();
							if (flag8)
							{
								string text53 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
								text3 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text53.ToString() + "'";
								sqlDataReader = (SqlDataReader)sqlQuery.execReader(text3);
								bool hasRows8 = sqlDataReader.HasRows;
								if (hasRows8)
								{
									while (sqlDataReader.Read())
									{
										string text54 = Conversions.ToString(sqlDataReader[0]);
										string text55 = Conversions.ToString(sqlDataReader[1]);
										bool flag9 = Conversions.ToDouble(text55) == 4.0;
										if (flag9)
										{
											num7 += Conversions.ToDouble(num.ToString());
										}
										bool flag10 = Conversions.ToDouble(text55) == 3.0;
										if (flag10)
										{
											num8 += Conversions.ToDouble(num.ToString());
										}
										bool flag11 = Conversions.ToDouble(text55) == 1.0;
										if (flag11)
										{
											num6 += Conversions.ToDouble(num.ToString());
											num5 += Conversions.ToDouble(num.ToString());
										}
										bool flag12 = Conversions.ToDouble(text55) == 2.0;
										if (flag12)
										{
											num4 += Conversions.ToDouble(num.ToString());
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
						bool flag13 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Modificar"].Value, true, false), Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Otros"].Value, 0, false)), Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Tarjeta"].Value, this.DataGridCheques.Rows[rowIndex].Cells["Total con Descuento"].Value, false)), Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Vales"].Value, 0, false)), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Tarjeta"].Value, 0, false)));
						if (flag13)
						{
							num4 = Conversions.ToDouble(Operators.SubtractObject(num4, this.DataGridCheques.Rows[rowIndex].Cells["Tarjeta"].Value));
							text3 = "SELECT j from H";
							sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text3);
							bool flag14 = sqlDataReader.Read();
							if (flag14)
							{
								string text56 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
								text3 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text56.ToString() + "'";
								sqlDataReader = (SqlDataReader)sqlQuery.execReader(text3);
								bool hasRows9 = sqlDataReader.HasRows;
								if (hasRows9)
								{
									while (sqlDataReader.Read())
									{
										string text54 = Conversions.ToString(sqlDataReader[0]);
										string text55 = Conversions.ToString(sqlDataReader[1]);
										bool flag15 = Conversions.ToDouble(text55) == 4.0;
										if (flag15)
										{
											num7 += Conversions.ToDouble(num.ToString());
										}
										bool flag16 = Conversions.ToDouble(text55) == 3.0;
										if (flag16)
										{
											num8 += Conversions.ToDouble(num.ToString());
										}
										bool flag17 = Conversions.ToDouble(text55) == 1.0;
										if (flag17)
										{
											num5 += Conversions.ToDouble(num.ToString());
											num6 += Conversions.ToDouble(num.ToString());
										}
										bool flag18 = Conversions.ToDouble(text55) == 2.0;
										if (flag18)
										{
											num4 += Conversions.ToDouble(num.ToString());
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
						bool flag19 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Modificar"].Value, true, false), Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Otros"].Value, 0, false)), Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Vales"].Value, this.DataGridCheques.Rows[rowIndex].Cells["Total con Descuento"].Value, false)), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Vales"].Value, 0, false)), Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Tarjeta"].Value, 0, false)));
						if (flag19)
						{
							num8 = Conversions.ToDouble(Operators.SubtractObject(num8, this.DataGridCheques.Rows[rowIndex].Cells["Vales"].Value));
							text3 = "SELECT k from H";
							sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text3);
							bool flag20 = sqlDataReader.Read();
							if (flag20)
							{
								string text57 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
								text3 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text57.ToString() + "'";
								sqlDataReader = (SqlDataReader)sqlQuery.execReader(text3);
								bool hasRows10 = sqlDataReader.HasRows;
								if (hasRows10)
								{
									while (sqlDataReader.Read())
									{
										string text54 = Conversions.ToString(sqlDataReader[0]);
										string text55 = Conversions.ToString(sqlDataReader[1]);
										bool flag21 = Conversions.ToDouble(text55) == 4.0;
										if (flag21)
										{
											num7 += Conversions.ToDouble(num.ToString());
										}
										bool flag22 = Conversions.ToDouble(text55) == 3.0;
										if (flag22)
										{
											num8 += Conversions.ToDouble(num.ToString());
										}
										bool flag23 = Conversions.ToDouble(text55) == 1.0;
										if (flag23)
										{
											num6 += Conversions.ToDouble(num.ToString());
											num5 += Conversions.ToDouble(num.ToString());
										}
										bool flag24 = Conversions.ToDouble(text55) == 2.0;
										if (flag24)
										{
											num4 += Conversions.ToDouble(num.ToString());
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
						bool flag25 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Modificar"].Value, true, false), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Otros"].Value, 0, false)), Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Otros"].Value, this.DataGridCheques.Rows[rowIndex].Cells["Total con Descuento"].Value, false)), Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Vales"].Value, 0, false)), Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Tarjeta"].Value, 0, false)));
						if (flag25)
						{
							num7 = Conversions.ToDouble(Operators.SubtractObject(num7, this.DataGridCheques.Rows[rowIndex].Cells["Otros"].Value));
							text3 = "SELECT l from H";
							sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text3);
							bool flag26 = sqlDataReader.Read();
							if (flag26)
							{
								string text58 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
								text3 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text58.ToString() + "'";
								sqlDataReader = (SqlDataReader)sqlQuery.execReader(text3);
								bool hasRows11 = sqlDataReader.HasRows;
								if (hasRows11)
								{
									while (sqlDataReader.Read())
									{
										string text54 = Conversions.ToString(sqlDataReader[0]);
										string text55 = Conversions.ToString(sqlDataReader[1]);
										bool flag27 = Conversions.ToDouble(text55) == 4.0;
										if (flag27)
										{
											num7 += Conversions.ToDouble(num.ToString());
										}
										bool flag28 = Conversions.ToDouble(text55) == 3.0;
										if (flag28)
										{
											num8 += Conversions.ToDouble(num.ToString());
										}
										bool flag29 = Conversions.ToDouble(text55) == 1.0;
										if (flag29)
										{
											num6 += Conversions.ToDouble(num.ToString());
											num5 += Conversions.ToDouble(num.ToString());
										}
										bool flag30 = Conversions.ToDouble(text55) == 2.0;
										if (flag30)
										{
											num4 += Conversions.ToDouble(num.ToString());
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
						bool flag31 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Modificar"].Value, true, false), Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Otros"].Value, 0, false)), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Efectivo"].Value, this.DataGridCheques.Rows[rowIndex].Cells["Total con Descuento"].Value, false)), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Tarjeta"].Value, this.DataGridCheques.Rows[rowIndex].Cells["Total con Descuento"].Value, false)), Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Vales"].Value, 0, false)), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Tarjeta"].Value, 0, false)));
						if (flag31)
						{
							num4 = Conversions.ToDouble(Operators.SubtractObject(num4, this.DataGridCheques.Rows[rowIndex].Cells["Tarjeta"].Value));
							num6 = Conversions.ToDouble(Operators.SubtractObject(num6, this.DataGridCheques.Rows[rowIndex].Cells["Efectivo"].Value));
							num5 = Conversions.ToDouble(Operators.SubtractObject(num5, this.DataGridCheques.Rows[rowIndex].Cells["Efectivo"].Value));
							text3 = "SELECT m from H";
							sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text3);
							bool flag32 = sqlDataReader.Read();
							if (flag32)
							{
								string text59 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
								text3 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text59.ToString() + "'";
								sqlDataReader = (SqlDataReader)sqlQuery.execReader(text3);
								bool hasRows12 = sqlDataReader.HasRows;
								if (hasRows12)
								{
									while (sqlDataReader.Read())
									{
										string text54 = Conversions.ToString(sqlDataReader[0]);
										string text55 = Conversions.ToString(sqlDataReader[1]);
										bool flag33 = Conversions.ToDouble(text55) == 4.0;
										if (flag33)
										{
											num7 += Conversions.ToDouble(num.ToString());
										}
										bool flag34 = Conversions.ToDouble(text55) == 3.0;
										if (flag34)
										{
											num8 += Conversions.ToDouble(num.ToString());
										}
										bool flag35 = Conversions.ToDouble(text55) == 1.0;
										if (flag35)
										{
											num6 += Conversions.ToDouble(num.ToString());
											num5 += Conversions.ToDouble(num.ToString());
										}
										bool flag36 = Conversions.ToDouble(text55) == 2.0;
										if (flag36)
										{
											num4 += Conversions.ToDouble(num.ToString());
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
						bool flag37 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Modificar"].Value, true, false), Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Otros"].Value, 0, false)), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Efectivo"].Value, this.DataGridCheques.Rows[rowIndex].Cells["Total con Descuento"].Value, false)), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Vales"].Value, this.DataGridCheques.Rows[rowIndex].Cells["Total con Descuento"].Value, false)), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Vales"].Value, 0, false)), Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Tarjeta"].Value, 0, false)));
						if (flag37)
						{
							num8 = Conversions.ToDouble(Operators.SubtractObject(num8, this.DataGridCheques.Rows[rowIndex].Cells["Vales"].Value));
							num6 = Conversions.ToDouble(Operators.SubtractObject(num6, this.DataGridCheques.Rows[rowIndex].Cells["Efectivo"].Value));
							num5 = Conversions.ToDouble(Operators.SubtractObject(num5, this.DataGridCheques.Rows[rowIndex].Cells["Efectivo"].Value));
							text3 = "SELECT m from H";
							sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text3);
							bool flag38 = sqlDataReader.Read();
							if (flag38)
							{
								string text59 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
								text3 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text59.ToString() + "'";
								sqlDataReader = (SqlDataReader)sqlQuery.execReader(text3);
								bool hasRows13 = sqlDataReader.HasRows;
								if (hasRows13)
								{
									while (sqlDataReader.Read())
									{
										string text54 = Conversions.ToString(sqlDataReader[0]);
										string text55 = Conversions.ToString(sqlDataReader[1]);
										bool flag39 = Conversions.ToDouble(text55) == 4.0;
										if (flag39)
										{
											num7 += Conversions.ToDouble(num.ToString());
										}
										bool flag40 = Conversions.ToDouble(text55) == 3.0;
										if (flag40)
										{
											num8 += Conversions.ToDouble(num.ToString());
										}
										bool flag41 = Conversions.ToDouble(text55) == 1.0;
										if (flag41)
										{
											num5 += Conversions.ToDouble(num.ToString());
											num6 += Conversions.ToDouble(num.ToString());
										}
										bool flag42 = Conversions.ToDouble(text55) == 2.0;
										if (flag42)
										{
											num4 += Conversions.ToDouble(num.ToString());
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
						bool flag43 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Modificar"].Value, true, false), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Otros"].Value, 0, false)), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Efectivo"].Value, this.DataGridCheques.Rows[rowIndex].Cells["Total con Descuento"].Value, false)), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Otros"].Value, this.DataGridCheques.Rows[rowIndex].Cells["Total con Descuento"].Value, false)), Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Vales"].Value, 0, false)), Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Tarjeta"].Value, 0, false)));
						if (flag43)
						{
							num7 = Conversions.ToDouble(Operators.SubtractObject(num7, this.DataGridCheques.Rows[rowIndex].Cells["Otros"].Value));
							num6 = Conversions.ToDouble(Operators.SubtractObject(num6, this.DataGridCheques.Rows[rowIndex].Cells["Efectivo"].Value));
							num5 = Conversions.ToDouble(Operators.SubtractObject(num5, this.DataGridCheques.Rows[rowIndex].Cells["Efectivo"].Value));
							text3 = "SELECT m from H";
							sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text3);
							bool flag44 = sqlDataReader.Read();
							if (flag44)
							{
								string text59 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
								text3 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text59.ToString() + "'";
								sqlDataReader = (SqlDataReader)sqlQuery.execReader(text3);
								bool hasRows14 = sqlDataReader.HasRows;
								if (hasRows14)
								{
									while (sqlDataReader.Read())
									{
										string text54 = Conversions.ToString(sqlDataReader[0]);
										string text55 = Conversions.ToString(sqlDataReader[1]);
										bool flag45 = Conversions.ToDouble(text55) == 4.0;
										if (flag45)
										{
											num7 += Conversions.ToDouble(num.ToString());
										}
										bool flag46 = Conversions.ToDouble(text55) == 3.0;
										if (flag46)
										{
											num8 += Conversions.ToDouble(num.ToString());
										}
										bool flag47 = Conversions.ToDouble(text55) == 1.0;
										if (flag47)
										{
											num6 += Conversions.ToDouble(num.ToString());
											num5 += Conversions.ToDouble(num.ToString());
										}
										bool flag48 = Conversions.ToDouble(text55) == 2.0;
										if (flag48)
										{
											num4 += Conversions.ToDouble(num.ToString());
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
						bool flag49 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Modificar"].Value, true, false), Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Otros"].Value, 0, false)), Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Tarjeta"].Value, this.DataGridCheques.Rows[rowIndex].Cells["Total con Descuento"].Value, false)), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Vales"].Value, this.DataGridCheques.Rows[rowIndex].Cells["Total con Descuento"].Value, false)), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Vales"].Value, 0, false)), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Tarjeta"].Value, 0, false)));
						if (flag49)
						{
							num4 = Conversions.ToDouble(Operators.SubtractObject(num4, this.DataGridCheques.Rows[rowIndex].Cells["Tarjeta"].Value));
							num8 = Conversions.ToDouble(Operators.SubtractObject(num8, this.DataGridCheques.Rows[rowIndex].Cells["Vales"].Value));
							text3 = "SELECT m from H";
							sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text3);
							bool flag50 = sqlDataReader.Read();
							if (flag50)
							{
								string text59 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
								text3 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text59.ToString() + "'";
								sqlDataReader = (SqlDataReader)sqlQuery.execReader(text3);
								bool hasRows15 = sqlDataReader.HasRows;
								if (hasRows15)
								{
									while (sqlDataReader.Read())
									{
										string text54 = Conversions.ToString(sqlDataReader[0]);
										string text55 = Conversions.ToString(sqlDataReader[1]);
										bool flag51 = Conversions.ToDouble(text55) == 4.0;
										if (flag51)
										{
											num7 += Conversions.ToDouble(num.ToString());
										}
										bool flag52 = Conversions.ToDouble(text55) == 3.0;
										if (flag52)
										{
											num8 += Conversions.ToDouble(num.ToString());
										}
										bool flag53 = Conversions.ToDouble(text55) == 1.0;
										if (flag53)
										{
											num6 += Conversions.ToDouble(num.ToString());
											num5 += Conversions.ToDouble(num.ToString());
										}
										bool flag54 = Conversions.ToDouble(text55) == 2.0;
										if (flag54)
										{
											num4 += Conversions.ToDouble(num.ToString());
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
						bool flag55 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Modificar"].Value, true, false), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Otros"].Value, 0, false)), Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Tarjeta"].Value, this.DataGridCheques.Rows[rowIndex].Cells["Total con Descuento"].Value, false)), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Otros"].Value, this.DataGridCheques.Rows[rowIndex].Cells["Total con Descuento"].Value, false)), Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Vales"].Value, 0, false)), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Tarjeta"].Value, 0, false)));
						if (flag55)
						{
							num4 = Conversions.ToDouble(Operators.SubtractObject(num4, this.DataGridCheques.Rows[rowIndex].Cells["Tarjeta"].Value));
							num7 = Conversions.ToDouble(Operators.SubtractObject(num7, this.DataGridCheques.Rows[rowIndex].Cells["Otros"].Value));
							text3 = "SELECT m from H";
							sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text3);
							bool flag56 = sqlDataReader.Read();
							if (flag56)
							{
								string text59 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
								text3 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text59.ToString() + "'";
								sqlDataReader = (SqlDataReader)sqlQuery.execReader(text3);
								bool hasRows16 = sqlDataReader.HasRows;
								if (hasRows16)
								{
									while (sqlDataReader.Read())
									{
										string text54 = Conversions.ToString(sqlDataReader[0]);
										string text55 = Conversions.ToString(sqlDataReader[1]);
										bool flag57 = Conversions.ToDouble(text55) == 4.0;
										if (flag57)
										{
											num7 += Conversions.ToDouble(num.ToString());
										}
										bool flag58 = Conversions.ToDouble(text55) == 3.0;
										if (flag58)
										{
											num8 += Conversions.ToDouble(num.ToString());
										}
										bool flag59 = Conversions.ToDouble(text55) == 1.0;
										if (flag59)
										{
											num6 += Conversions.ToDouble(num.ToString());
											num5 += Conversions.ToDouble(num.ToString());
										}
										bool flag60 = Conversions.ToDouble(text55) == 2.0;
										if (flag60)
										{
											num4 += Conversions.ToDouble(num.ToString());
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
						bool flag61 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Modificar"].Value, true, false), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Otros"].Value, 0, false)), Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Vales"].Value, this.DataGridCheques.Rows[rowIndex].Cells["Total con Descuento"].Value, false)), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Otros"].Value, this.DataGridCheques.Rows[rowIndex].Cells["Total con Descuento"].Value, false)), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Vales"].Value, 0, false)), Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Tarjeta"].Value, 0, false)));
						if (flag61)
						{
							num8 = Conversions.ToDouble(Operators.SubtractObject(num8, this.DataGridCheques.Rows[rowIndex].Cells["Vales"].Value));
							num7 = Conversions.ToDouble(Operators.SubtractObject(num7, this.DataGridCheques.Rows[rowIndex].Cells["Otros"].Value));
							text3 = "SELECT m from H";
							sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text3);
							bool flag62 = sqlDataReader.Read();
							if (flag62)
							{
								string text59 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
								text3 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text59.ToString() + "'";
								sqlDataReader = (SqlDataReader)sqlQuery.execReader(text3);
								bool hasRows17 = sqlDataReader.HasRows;
								if (hasRows17)
								{
									while (sqlDataReader.Read())
									{
										string text54 = Conversions.ToString(sqlDataReader[0]);
										string text55 = Conversions.ToString(sqlDataReader[1]);
										bool flag63 = Conversions.ToDouble(text55) == 4.0;
										if (flag63)
										{
											num7 += Conversions.ToDouble(num.ToString());
										}
										bool flag64 = Conversions.ToDouble(text55) == 3.0;
										if (flag64)
										{
											num8 += Conversions.ToDouble(num.ToString());
										}
										bool flag65 = Conversions.ToDouble(text55) == 1.0;
										if (flag65)
										{
											num6 += Conversions.ToDouble(num.ToString());
											num5 += Conversions.ToDouble(num.ToString());
										}
										bool flag66 = Conversions.ToDouble(text55) == 2.0;
										if (flag66)
										{
											num4 += Conversions.ToDouble(num.ToString());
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
						bool flag67 = !this.chkEliminaProp.Checked;
						if (flag67)
						{
							(textBox = this.txtPropinasNuevo).Text = Conversions.ToString(Operators.AddObject(textBox.Text, Operators.NegateObject(this.DataGridCheques.Rows[rowIndex].Cells["Propina"].Value)));
							num6 = Conversions.ToDouble(Operators.AddObject(num6, Operators.PlusObject(this.DataGridCheques.Rows[rowIndex].Cells["Propina"].Value)));
						}
						else
						{
							this.lblpropinascortenuevo.Text = "$ 0.00";
							this.txtPropinasNuevo.Text = "$ 0.00";
						}
						bool flag68 = Operators.ConditionalCompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Facturado"].Value, "Si", false);
						if (flag68)
						{
							num9 = Conversions.ToDouble(Operators.AddObject(num9, Operators.SubtractObject(Operators.PlusObject(this.DataGridCheques.Rows[rowIndex].Cells["Total con Descuento"].Value), this.DataGridCheques.Rows[rowIndex].Cells["Total Original"].Value)));
						}
						(textBox = this.txtImpNuevo).Text = Conversions.ToString(Operators.SubtractObject(textBox.Text, Operators.SubtractObject(this.DataGridCheques.Rows[rowIndex].Cells["Total Original"].Value, this.DataGridCheques.Rows[rowIndex].Cells["Total con Descuento"].Value)));
						(textBox = this.txtDifImporte).Text = Conversions.ToString(Operators.AddObject(textBox.Text, Operators.SubtractObject(this.DataGridCheques.Rows[rowIndex].Cells["Total Original"].Value, this.DataGridCheques.Rows[rowIndex].Cells["Total con Descuento"].Value)));
						this.txtVentaFacturada.Text = num9.ToString();
					}
					else
					{
						this.DataGridCheques.Rows[rowIndex].Cells["Modificar"].Value = false;
						this.DataGridCheques.Rows[rowIndex].DefaultCellStyle.BackColor = Color.White;
						this.DataGridCheques.Rows[rowIndex].DefaultCellStyle.Font = new Font("Microsoft Sans Serif", 7.875f, FontStyle.Regular);
						TextBox textBox;
						(textBox = this.txtCuentasModificar).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) - 1.0);
						double num52 = Conversions.ToDouble(this.DataGridCheques.Rows[rowIndex].Cells["Total Original"].Value);
						double num53 = Conversions.ToDouble(this.DataGridCheques.Rows[rowIndex].Cells["Total con Descuento"].Value);
						(textBox = this.txtDifImporte).Text = Conversions.ToString(Operators.SubtractObject(textBox.Text, Operators.SubtractObject(this.DataGridCheques.Rows[rowIndex].Cells["Total Original"].Value, num53.ToString())));
						(textBox = this.txtImpNuevo).Text = Conversions.ToString(Operators.AddObject(textBox.Text, Operators.SubtractObject(this.DataGridCheques.Rows[rowIndex].Cells["Total Original"].Value, num53.ToString())));
						bool flag69 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Modificar"].Value, false, false), Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Otros"].Value, 0, false)), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Efectivo"].Value, this.DataGridCheques.Rows[rowIndex].Cells["Total con Descuento"].Value, false)), Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Vales"].Value, 0, false)), Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Tarjeta"].Value, 0, false)));
						string text3;
						if (flag69)
						{
							num5 = Conversions.ToDouble(Operators.AddObject(num5, this.DataGridCheques.Rows[rowIndex].Cells["Efectivo"].Value));
							num6 = Conversions.ToDouble(Operators.AddObject(num6, this.DataGridCheques.Rows[rowIndex].Cells["Efectivo"].Value));
							text3 = "SELECT i from H";
							SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text3);
							bool flag70 = sqlDataReader.Read();
							if (flag70)
							{
								string text53 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
								text3 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text53.ToString() + "'";
								sqlDataReader = (SqlDataReader)sqlQuery.execReader(text3);
								bool hasRows18 = sqlDataReader.HasRows;
								if (hasRows18)
								{
									while (sqlDataReader.Read())
									{
										string text54 = Conversions.ToString(sqlDataReader[0]);
										string text55 = Conversions.ToString(sqlDataReader[1]);
										bool flag71 = Conversions.ToDouble(text55) == 4.0;
										if (flag71)
										{
											num7 += -Conversions.ToDouble(num53.ToString());
										}
										bool flag72 = Conversions.ToDouble(text55) == 3.0;
										if (flag72)
										{
											num8 += -Conversions.ToDouble(num53.ToString());
										}
										bool flag73 = Conversions.ToDouble(text55) == 1.0;
										if (flag73)
										{
											num5 += -Conversions.ToDouble(num53.ToString());
											num6 += -Conversions.ToDouble(num53.ToString());
										}
										bool flag74 = Conversions.ToDouble(text55) == 2.0;
										if (flag74)
										{
											num4 += -Conversions.ToDouble(num53.ToString());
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
						bool flag75 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Modificar"].Value, false, false), Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Otros"].Value, 0, false)), Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Tarjeta"].Value, this.DataGridCheques.Rows[rowIndex].Cells["Total con Descuento"].Value, false)), Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Vales"].Value, 0, false)), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Tarjeta"].Value, 0, false)));
						if (flag75)
						{
							num4 = Conversions.ToDouble(Operators.AddObject(num4, this.DataGridCheques.Rows[rowIndex].Cells["Tarjeta"].Value));
							text3 = "SELECT j from H";
							SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text3);
							bool flag76 = sqlDataReader.Read();
							if (flag76)
							{
								string text56 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
								text3 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text56.ToString() + "'";
								sqlDataReader = (SqlDataReader)sqlQuery.execReader(text3);
								bool hasRows19 = sqlDataReader.HasRows;
								if (hasRows19)
								{
									while (sqlDataReader.Read())
									{
										string text54 = Conversions.ToString(sqlDataReader[0]);
										string text55 = Conversions.ToString(sqlDataReader[1]);
										bool flag77 = Conversions.ToDouble(text55) == 4.0;
										if (flag77)
										{
											num7 += -Conversions.ToDouble(num53.ToString());
										}
										bool flag78 = Conversions.ToDouble(text55) == 3.0;
										if (flag78)
										{
											num8 += -Conversions.ToDouble(num53.ToString());
										}
										bool flag79 = Conversions.ToDouble(text55) == 1.0;
										if (flag79)
										{
											num5 += -Conversions.ToDouble(num53.ToString());
											num6 += -Conversions.ToDouble(num53.ToString());
										}
										bool flag80 = Conversions.ToDouble(text55) == 2.0;
										if (flag80)
										{
											num4 += -Conversions.ToDouble(num53.ToString());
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
						bool flag81 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Modificar"].Value, false, false), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Otros"].Value, 0, false)), Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Otros"].Value, this.DataGridCheques.Rows[rowIndex].Cells["Total con Descuento"].Value, false)), Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Vales"].Value, 0, false)), Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Tarjeta"].Value, 0, false)));
						if (flag81)
						{
							num7 = Conversions.ToDouble(Operators.AddObject(num7, this.DataGridCheques.Rows[rowIndex].Cells["Otros"].Value));
							text3 = "SELECT l from H";
							SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text3);
							bool flag82 = sqlDataReader.Read();
							if (flag82)
							{
								string text58 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
								text3 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text58.ToString() + "'";
								sqlDataReader = (SqlDataReader)sqlQuery.execReader(text3);
								bool hasRows20 = sqlDataReader.HasRows;
								if (hasRows20)
								{
									while (sqlDataReader.Read())
									{
										string text54 = Conversions.ToString(sqlDataReader[0]);
										string text55 = Conversions.ToString(sqlDataReader[1]);
										bool flag83 = Conversions.ToDouble(text55) == 4.0;
										if (flag83)
										{
											num7 += -Conversions.ToDouble(num53.ToString());
										}
										bool flag84 = Conversions.ToDouble(text55) == 3.0;
										if (flag84)
										{
											num8 += -Conversions.ToDouble(num53.ToString());
										}
										bool flag85 = Conversions.ToDouble(text55) == 1.0;
										if (flag85)
										{
											num5 += -Conversions.ToDouble(num53.ToString());
											num6 += -Conversions.ToDouble(num53.ToString());
										}
										bool flag86 = Conversions.ToDouble(text55) == 2.0;
										if (flag86)
										{
											num4 += -Conversions.ToDouble(num53.ToString());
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
						bool flag87 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Modificar"].Value, false, false), Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Otros"].Value, 0, false)), Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Vales"].Value, this.DataGridCheques.Rows[rowIndex].Cells["Total con Descuento"].Value, false)), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Vales"].Value, 0, false)), Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Tarjeta"].Value, 0, false)));
						if (flag87)
						{
							num8 = Conversions.ToDouble(Operators.AddObject(num8, this.DataGridCheques.Rows[rowIndex].Cells["Vales"].Value));
							text3 = "SELECT k from H";
							SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text3);
							bool flag88 = sqlDataReader.Read();
							if (flag88)
							{
								string text57 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
								text3 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text57.ToString() + "'";
								sqlDataReader = (SqlDataReader)sqlQuery.execReader(text3);
								bool hasRows21 = sqlDataReader.HasRows;
								if (hasRows21)
								{
									while (sqlDataReader.Read())
									{
										string text54 = Conversions.ToString(sqlDataReader[0]);
										string text55 = Conversions.ToString(sqlDataReader[1]);
										bool flag89 = Conversions.ToDouble(text55) == 4.0;
										if (flag89)
										{
											num7 += -Conversions.ToDouble(num53.ToString());
										}
										bool flag90 = Conversions.ToDouble(text55) == 3.0;
										if (flag90)
										{
											num8 += -Conversions.ToDouble(num53.ToString());
										}
										bool flag91 = Conversions.ToDouble(text55) == 1.0;
										if (flag91)
										{
											num5 += -Conversions.ToDouble(num53.ToString());
											num6 += -Conversions.ToDouble(num53.ToString());
										}
										bool flag92 = Conversions.ToDouble(text55) == 2.0;
										if (flag92)
										{
											num4 += -Conversions.ToDouble(num53.ToString());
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
						bool flag93 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Modificar"].Value, false, false), Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Otros"].Value, 0, false)), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Efectivo"].Value, this.DataGridCheques.Rows[rowIndex].Cells["Total con Descuento"].Value, false)), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Tarjeta"].Value, this.DataGridCheques.Rows[rowIndex].Cells["Total con Descuento"].Value, false)), Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Vales"].Value, 0, false)), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Tarjeta"].Value, 0, false)));
						if (flag93)
						{
							num4 = Conversions.ToDouble(Operators.AddObject(num4, this.DataGridCheques.Rows[rowIndex].Cells["Tarjeta"].Value));
							num6 = Conversions.ToDouble(Operators.AddObject(num6, this.DataGridCheques.Rows[rowIndex].Cells["Efectivo"].Value));
							num5 = Conversions.ToDouble(Operators.AddObject(num5, this.DataGridCheques.Rows[rowIndex].Cells["Efectivo"].Value));
							text3 = "SELECT m from H";
							SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text3);
							bool flag94 = sqlDataReader.Read();
							if (flag94)
							{
								string text59 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
								text3 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text59.ToString() + "'";
								sqlDataReader = (SqlDataReader)sqlQuery.execReader(text3);
								bool hasRows22 = sqlDataReader.HasRows;
								if (hasRows22)
								{
									while (sqlDataReader.Read())
									{
										string text54 = Conversions.ToString(sqlDataReader[0]);
										string text55 = Conversions.ToString(sqlDataReader[1]);
										bool flag95 = Conversions.ToDouble(text55) == 4.0;
										if (flag95)
										{
											num7 += -Conversions.ToDouble(num53.ToString());
										}
										bool flag96 = Conversions.ToDouble(text55) == 3.0;
										if (flag96)
										{
											num8 += -Conversions.ToDouble(num53.ToString());
										}
										bool flag97 = Conversions.ToDouble(text55) == 1.0;
										if (flag97)
										{
											num5 += -Conversions.ToDouble(num53.ToString());
											num6 += -Conversions.ToDouble(num53.ToString());
										}
										bool flag98 = Conversions.ToDouble(text55) == 2.0;
										if (flag98)
										{
											num4 += -Conversions.ToDouble(num53.ToString());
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
						bool flag99 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Modificar"].Value, false, false), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Otros"].Value, 0, false)), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Efectivo"].Value, this.DataGridCheques.Rows[rowIndex].Cells["Total con Descuento"].Value, false)), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Otros"].Value, this.DataGridCheques.Rows[rowIndex].Cells["Total con Descuento"].Value, false)), Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Vales"].Value, 0, false)), Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Tarjeta"].Value, 0, false)));
						if (flag99)
						{
							num7 = Conversions.ToDouble(Operators.AddObject(num7, this.DataGridCheques.Rows[rowIndex].Cells["Otros"].Value));
							num6 = Conversions.ToDouble(Operators.AddObject(num6, this.DataGridCheques.Rows[rowIndex].Cells["Efectivo"].Value));
							num5 = Conversions.ToDouble(Operators.AddObject(num5, this.DataGridCheques.Rows[rowIndex].Cells["Efectivo"].Value));
							text3 = "SELECT m from H";
							SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text3);
							bool flag100 = sqlDataReader.Read();
							if (flag100)
							{
								string text59 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
								text3 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text59.ToString() + "'";
								sqlDataReader = (SqlDataReader)sqlQuery.execReader(text3);
								bool hasRows23 = sqlDataReader.HasRows;
								if (hasRows23)
								{
									while (sqlDataReader.Read())
									{
										string text54 = Conversions.ToString(sqlDataReader[0]);
										string text55 = Conversions.ToString(sqlDataReader[1]);
										bool flag101 = Conversions.ToDouble(text55) == 4.0;
										if (flag101)
										{
											num7 += -Conversions.ToDouble(num53.ToString());
										}
										bool flag102 = Conversions.ToDouble(text55) == 3.0;
										if (flag102)
										{
											num8 += -Conversions.ToDouble(num53.ToString());
										}
										bool flag103 = Conversions.ToDouble(text55) == 1.0;
										if (flag103)
										{
											num6 += -Conversions.ToDouble(num53.ToString());
											num5 = -Conversions.ToDouble(num53.ToString());
										}
										bool flag104 = Conversions.ToDouble(text55) == 2.0;
										if (flag104)
										{
											num4 += -Conversions.ToDouble(num53.ToString());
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
						bool flag105 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Modificar"].Value, false, false), Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Otros"].Value, 0, false)), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Efectivo"].Value, this.DataGridCheques.Rows[rowIndex].Cells["Total con Descuento"].Value, false)), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Vales"].Value, this.DataGridCheques.Rows[rowIndex].Cells["Total con Descuento"].Value, false)), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Vales"].Value, 0, false)), Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Tarjeta"].Value, 0, false)));
						if (flag105)
						{
							num8 = Conversions.ToDouble(Operators.AddObject(num8, this.DataGridCheques.Rows[rowIndex].Cells["Vales"].Value));
							num6 = Conversions.ToDouble(Operators.AddObject(num6, this.DataGridCheques.Rows[rowIndex].Cells["Efectivo"].Value));
							num5 = Conversions.ToDouble(Operators.AddObject(num5, this.DataGridCheques.Rows[rowIndex].Cells["Efectivo"].Value));
							text3 = "SELECT m from H";
							SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text3);
							bool flag106 = sqlDataReader.Read();
							if (flag106)
							{
								string text59 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
								text3 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text59.ToString() + "'";
								sqlDataReader = (SqlDataReader)sqlQuery.execReader(text3);
								bool hasRows24 = sqlDataReader.HasRows;
								if (hasRows24)
								{
									while (sqlDataReader.Read())
									{
										string text54 = Conversions.ToString(sqlDataReader[0]);
										string text55 = Conversions.ToString(sqlDataReader[1]);
										bool flag107 = Conversions.ToDouble(text55) == 4.0;
										if (flag107)
										{
											num7 += -Conversions.ToDouble(num53.ToString());
										}
										bool flag108 = Conversions.ToDouble(text55) == 3.0;
										if (flag108)
										{
											num8 += -Conversions.ToDouble(num53.ToString());
										}
										bool flag109 = Conversions.ToDouble(text55) == 1.0;
										if (flag109)
										{
											num6 += -Conversions.ToDouble(num53.ToString());
											num5 += -Conversions.ToDouble(num53.ToString());
										}
										bool flag110 = Conversions.ToDouble(text55) == 2.0;
										if (flag110)
										{
											num4 += -Conversions.ToDouble(num53.ToString());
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
						bool flag111 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Modificar"].Value, false, false), Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Otros"].Value, 0, false)), Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Tarjeta"].Value, this.DataGridCheques.Rows[rowIndex].Cells["Total con Descuento"].Value, false)), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Vales"].Value, this.DataGridCheques.Rows[rowIndex].Cells["Total con Descuento"].Value, false)), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Vales"].Value, 0, false)), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Tarjeta"].Value, 0, false)));
						if (flag111)
						{
							num8 = Conversions.ToDouble(Operators.AddObject(num8, this.DataGridCheques.Rows[rowIndex].Cells["vales"].Value));
							num4 = Conversions.ToDouble(Operators.AddObject(num4, this.DataGridCheques.Rows[rowIndex].Cells["Tarjeta"].Value));
							text3 = "SELECT m from H";
							SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text3);
							bool flag112 = sqlDataReader.Read();
							if (flag112)
							{
								string text59 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
								text3 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text59.ToString() + "'";
								sqlDataReader = (SqlDataReader)sqlQuery.execReader(text3);
								bool hasRows25 = sqlDataReader.HasRows;
								if (hasRows25)
								{
									while (sqlDataReader.Read())
									{
										string text54 = Conversions.ToString(sqlDataReader[0]);
										string text55 = Conversions.ToString(sqlDataReader[1]);
										bool flag113 = Conversions.ToDouble(text55) == 4.0;
										if (flag113)
										{
											num7 += -Conversions.ToDouble(num53.ToString());
										}
										bool flag114 = Conversions.ToDouble(text55) == 3.0;
										if (flag114)
										{
											num8 += -Conversions.ToDouble(num53.ToString());
										}
										bool flag115 = Conversions.ToDouble(text55) == 1.0;
										if (flag115)
										{
											num6 += -Conversions.ToDouble(num53.ToString());
											num5 += -Conversions.ToDouble(num53.ToString());
										}
										bool flag116 = Conversions.ToDouble(text55) == 2.0;
										if (flag116)
										{
											num4 += -Conversions.ToDouble(num53.ToString());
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
						bool flag117 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Modificar"].Value, false, false), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Otros"].Value, 0, false)), Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Tarjeta"].Value, this.DataGridCheques.Rows[rowIndex].Cells["Total con Descuento"].Value, false)), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Otros"].Value, this.DataGridCheques.Rows[rowIndex].Cells["Total con Descuento"].Value, false)), Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Vales"].Value, 0, false)), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Tarjeta"].Value, 0, false)));
						if (flag117)
						{
							num7 = Conversions.ToDouble(Operators.AddObject(num7, this.DataGridCheques.Rows[rowIndex].Cells["Otros"].Value));
							num4 = Conversions.ToDouble(Operators.AddObject(num4, this.DataGridCheques.Rows[rowIndex].Cells["Tarjeta"].Value));
							text3 = "SELECT m from H";
							SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text3);
							bool flag118 = sqlDataReader.Read();
							if (flag118)
							{
								string text59 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
								text3 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text59.ToString() + "'";
								sqlDataReader = (SqlDataReader)sqlQuery.execReader(text3);
								bool hasRows26 = sqlDataReader.HasRows;
								if (hasRows26)
								{
									while (sqlDataReader.Read())
									{
										string text54 = Conversions.ToString(sqlDataReader[0]);
										string text55 = Conversions.ToString(sqlDataReader[1]);
										bool flag119 = Conversions.ToDouble(text55) == 4.0;
										if (flag119)
										{
											num7 += -Conversions.ToDouble(num53.ToString());
										}
										bool flag120 = Conversions.ToDouble(text55) == 3.0;
										if (flag120)
										{
											num8 += -Conversions.ToDouble(num53.ToString());
										}
										bool flag121 = Conversions.ToDouble(text55) == 1.0;
										if (flag121)
										{
											num6 += -Conversions.ToDouble(num53.ToString());
											num5 += -Conversions.ToDouble(num53.ToString());
										}
										bool flag122 = Conversions.ToDouble(text55) == 2.0;
										if (flag122)
										{
											num4 += -Conversions.ToDouble(num53.ToString());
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
						bool flag123 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Modificar"].Value, false, false), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Otros"].Value, 0, false)), Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Otros"].Value, this.DataGridCheques.Rows[rowIndex].Cells["Total con Descuento"].Value, false)), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Vales"].Value, this.DataGridCheques.Rows[rowIndex].Cells["Total con Descuento"].Value, false)), Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Vales"].Value, 0, false)), Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Tarjeta"].Value, 0, false)));
						if (flag123)
						{
							num8 = Conversions.ToDouble(Operators.AddObject(num8, this.DataGridCheques.Rows[rowIndex].Cells["vales"].Value));
							num7 = Conversions.ToDouble(Operators.AddObject(num7, this.DataGridCheques.Rows[rowIndex].Cells["Otros"].Value));
							text3 = "SELECT m from H";
							SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text3);
							bool flag124 = sqlDataReader.Read();
							if (flag124)
							{
								string text59 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
								text3 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text59.ToString() + "'";
								sqlDataReader = (SqlDataReader)sqlQuery.execReader(text3);
								bool hasRows27 = sqlDataReader.HasRows;
								if (hasRows27)
								{
									while (sqlDataReader.Read())
									{
										string text54 = Conversions.ToString(sqlDataReader[0]);
										string text55 = Conversions.ToString(sqlDataReader[1]);
										bool flag125 = Conversions.ToDouble(text55) == 4.0;
										if (flag125)
										{
											num7 += -Conversions.ToDouble(num53.ToString());
										}
										bool flag126 = Conversions.ToDouble(text55) == 3.0;
										if (flag126)
										{
											num8 += -Conversions.ToDouble(num53.ToString());
										}
										bool flag127 = Conversions.ToDouble(text55) == 1.0;
										if (flag127)
										{
											num6 += -Conversions.ToDouble(num53.ToString());
											num5 += -Conversions.ToDouble(num53.ToString());
										}
										bool flag128 = Conversions.ToDouble(text55) == 2.0;
										if (flag128)
										{
											num4 += -Conversions.ToDouble(num53.ToString());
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
						bool flag129 = !this.chkEliminaProp.Checked;
						if (flag129)
						{
							(textBox = this.txtPropinasNuevo).Text = Conversions.ToString(Operators.AddObject(textBox.Text, Operators.PlusObject(this.DataGridCheques.Rows[rowIndex].Cells["Propina"].Value)));
							num6 = Conversions.ToDouble(Operators.AddObject(num6, Operators.NegateObject(this.DataGridCheques.Rows[rowIndex].Cells["Propina"].Value)));
						}
						else
						{
							this.lblpropinascortenuevo.Text = "$ 0.00";
							this.txtPropinasNuevo.Text = "$ 0.00";
						}
						bool flag130 = Operators.ConditionalCompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Facturado"].Value, "Si", false);
						if (flag130)
						{
							num9 = Conversions.ToDouble(Operators.AddObject(num9, Operators.SubtractObject(Operators.PlusObject(this.DataGridCheques.Rows[rowIndex].Cells["Total Original"].Value), this.DataGridCheques.Rows[rowIndex].Cells["Total con Descuento"].Value)));
						}
						this.txtVentaFacturada.Text = num9.ToString("N2");
						string text = Conversions.ToString(this.DataGridCheques.Rows[rowIndex].Cells["id_folio"].Value);
						text3 = "Delete from F where a='" + text + "'";
						sqlQuery_Conn.execQuery_conn(text3);
						this.DataGridCheques.Rows[rowIndex].Cells["Total con Descuento"].Value = "0";
					}
				}
				this.txtDifTarjeta.Text = Conversions.ToString(num4);
				this.txtEfectivoFiscal.Text = Conversions.ToString(num5);
				this.txtEfectivoCaja.Text = Conversions.ToString(num6);
				this.txtdifotros.Text = Conversions.ToString(num7);
				this.txtdifvales.Text = Conversions.ToString(num8);
				double num54 = Conversions.ToDouble(this.txtventasinfacturar.Text);
				this.txtventasinfacturar.Text = "$ " + num54.ToString("N2");
				double num55 = Conversions.ToDouble(this.txtImpNuevo.Text);
				this.txtImpNuevo.Text = "$ " + num55.ToString("N2");
				double num56 = Conversions.ToDouble(this.txtPropinasNuevo.Text);
				this.txtPropinasNuevo.Text = "$ " + num56.ToString("N2");
				this.lblpropinascortenuevo.Text = this.txtPropinasNuevo.Text;
				double num57 = Conversions.ToDouble(this.txtDifImporte.Text);
				this.txtDifImporte.Text = "$ " + num57.ToString("N2");
				double num58 = Conversions.ToDouble(this.txtVentaFacturada.Text);
				double num59 = Conversions.ToDouble(this.txtImpNuevo.Text);
				this.txtVentaFacturada.Text = "$ " + num58.ToString("N2");
				double num60 = Conversions.ToDouble(this.txtVentaFacturada.Text);
				this.txtFacturaPUB.Text = "$ " + (num59 - num60).ToString("N2");
				this.txtventasinfacturar.Text = "$ " + (num59 - num60).ToString("N2");
				double num61 = Conversions.ToDouble(this.txtdifvales.Text);
				this.txtdifvales.Text = "$ " + num61.ToString("N2");
				this.lblcortenuevovales.Text = this.txtdifvales.Text;
				double num62 = Conversions.ToDouble(this.txtdifotros.Text);
				this.txtdifotros.Text = "$ " + num62.ToString("N2");
				this.lblcortenuevotros.Text = this.txtdifotros.Text;
				double num63 = Conversions.ToDouble(this.txtEfectivoFiscal.Text);
				this.txtEfectivoFiscal.Text = "$ " + num63.ToString("N2");
				this.lblcorteefectivonuevo.Text = this.txtEfectivoFiscal.Text;
				double num64 = Conversions.ToDouble(this.txtEfectivoCaja.Text);
				this.txtEfectivoCaja.Text = "$ " + num64.ToString("N2");
				this.lblEfectivonuevocorte.Text = this.txtEfectivoCaja.Text;
				double num65 = Conversions.ToDouble(this.txtDifTarjeta.Text);
				this.txtDifTarjeta.Text = "$ " + num65.ToString("N2");
				this.lblcortetarjetanuevo.Text = this.txtDifTarjeta.Text;
				double num66 = Conversions.ToDouble(this.lblfondoinicialnuevo.Text);
				double num67 = Conversions.ToDouble(this.lblcorteefectivonuevo.Text);
				double num68 = Conversions.ToDouble(this.lblcortetarjetanuevo.Text);
				double num69 = Conversions.ToDouble(this.lblcortenuevovales.Text);
				double num70 = Conversions.ToDouble(this.lblcortenuevotros.Text);
				double num71 = Conversions.ToDouble(this.lblcortenuevodepositos.Text);
				double num72 = Conversions.ToDouble(this.lblcortenuevoretiros.Text);
				double num73 = Conversions.ToDouble(this.lblpropinascortenuevo.Text);
				double num74 = num66 + num67 + num68 + num69 + num70 + num71 - num72 - num73;
				this.lblsaldofinarlcortenuevo.Text = "$ " + num74.ToString("N2");
				this.txtDifPorcen.Text = "% " + (100.0 / Conversions.ToDouble(this.txtImpAnterior.Text) * Conversions.ToDouble(this.txtDifImporte.Text)).ToString("N2");
				this.lblventafacturanew.Text = this.txtVentaFacturada.Text;
				this.lblventasinfacturarnew.Text = this.txtventasinfacturar.Text;
				this.lblfacturapubnew.Text = this.txtFacturaPUB.Text;
				bool flag131 = e.RowIndex >= 0 && e.ColumnIndex == 16;
				if (flag131)
				{
					this.DataGridCheques.Enabled = false;
					this.iniciaGridCheqdet();
					string text60 = Conversions.ToString(this.DataGridCheques.Rows[rowIndex].Cells["id_folio"].Value);
					this.lblnumchequevista.Text = Conversions.ToString(this.DataGridCheques.Rows[rowIndex].Cells["Folio Cuenta"].Value);
					this.PanelCheqdetalle.Visible = true;
					string text3 = "Select a.foliodet, a.Movimiento, a.cantidad, a.idproducto, b.descripcion, a.descuento, a.precio from cheqdet A             \r\n                        Inner join productos B on b.idproducto = a.idproducto  where foliodet = '" + text60.ToString() + "' order by a.movimiento ";
					SqlDataReader sqlDataReader4 = (SqlDataReader)sqlQuery.execReader(text3);
					bool hasRows28 = sqlDataReader4.HasRows;
					if (hasRows28)
					{
						while (sqlDataReader4.Read())
						{
							string text61 = Conversions.ToString(sqlDataReader4[0]);
							string text62 = Conversions.ToString(sqlDataReader4[1]);
							string text63 = Conversions.ToString(sqlDataReader4[2]);
							string text64 = Conversions.ToString(sqlDataReader4[3]);
							string text65 = Conversions.ToString(sqlDataReader4[4]);
							string text66 = Conversions.ToString(sqlDataReader4[5]);
							double num75 = Conversions.ToDouble(sqlDataReader4[6]);
							this.DataGridVerTicket.Rows.Add(new object[]
							{
								text61,
								text62,
								text63,
								text64,
								text65,
								text66,
								num75.ToString("N2")
							});
						}
					}
					try
					{
						foreach (object obj2 in ((IEnumerable)this.dgvNotas.Rows))
						{
							DataGridViewRow dataGridViewRow2 = (DataGridViewRow)obj2;
							bool flag132 = Operators.ConditionalCompareObjectNotEqual(dataGridViewRow2.Cells["ID Producto."].Value, "", false);
							if (flag132)
							{
								string text67 = Conversions.ToString(dataGridViewRow2.Cells["ID Producto"].Value);
								try
								{
									foreach (object obj3 in ((IEnumerable)this.DataGridVerTicket.Rows))
									{
										DataGridViewRow dataGridViewRow3 = (DataGridViewRow)obj3;
										bool flag133 = Operators.ConditionalCompareObjectEqual(dataGridViewRow3.Cells["ID Producto"].Value, text67, false);
										if (flag133)
										{
											bool flag134 = Operators.ConditionalCompareObjectEqual(dataGridViewRow3.Cells["Modificar"].Value, false, false);
											if (flag134)
											{
												dataGridViewRow3.Cells["Modificar"].Value = true;
												dataGridViewRow3.DefaultCellStyle.BackColor = Color.Red;
												dataGridViewRow3.DefaultCellStyle.Font = new Font("Microsoft Sans Serif", 8f, FontStyle.Bold);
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
				this.DataGridVerTicket.ClearSelection();
				this.DataGridCheques.ClearSelection();
				this.MostrarProductosReemplaza();
				bool flag135 = Conversions.ToDouble(this.txtCuentasModificar.Text) != 0.0;
				if (flag135)
				{
					this.Button1.Enabled = true;
				}
				else
				{
					this.Button1.Enabled = false;
				}
				this.SacandoDiferencias();
			}
			bool flag136 = Operators.CompareString(this.lblTipoArchivo.Text, "ARCHIVO FISCAL", false) == 0;
			if (flag136)
			{
				bool flag137 = e.RowIndex >= 0 && e.ColumnIndex == 17;
				if (flag137)
				{
					bool flag138 = Operators.ConditionalCompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Modificar"].Value, false, false);
					if (flag138)
					{
						this.DataGridCheques.Rows[rowIndex].Cells["Modificar"].Value = true;
						this.DataGridCheques.Rows[rowIndex].DefaultCellStyle.BackColor = Color.Red;
						this.DataGridCheques.Rows[rowIndex].DefaultCellStyle.Font = new Font("Microsoft Sans Serif", 8f, FontStyle.Bold);
						TextBox textBox;
						(textBox = this.txtCuentasModificar).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) + 1.0);
						string text = Conversions.ToString(this.DataGridCheques.Rows[rowIndex].Cells["id_folio"].Value);
						double num10 = Conversions.ToDouble(this.dblPrecioPodAnterior.ToString());
						double num11 = Conversions.ToDouble(this.dblPrecioProdSustituir.ToString());
						string text2 = Conversions.ToString(this.DataGridCheques.Rows[rowIndex].Cells["Total Prod. Encontrados"].Value);
						double num12 = Conversions.ToDouble(this.DataGridCheques.Rows[rowIndex].Cells["Total Original"].Value);
						string text3 = "Select Foliodet from Cheqdetf where foliodet ='" + text + "' and cantidad > '1'";
						SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery.execReader(text3);
						bool hasRows29 = sqlDataReader.HasRows;
						if (hasRows29)
						{
							text3 = string.Concat(new string[]
							{
								"Insert Into ",
								Tools.BaseDatos_Modulo,
								".dbo.FF ( a,\r\n                                b,\r\n                                c,\r\n                                d,\r\n                                e,\r\n                                f,\r\n                                g,\r\n                                h,\r\n                                i,\r\n                                j,\r\n                                k,\r\n                                l,\r\n                                m,\r\n                                n,\r\n                                o,\r\n                                p,\r\n                                q,\r\n                                r,\r\n                                s,\r\n                                t,\r\n                                u,\r\n                                w,\r\n                                x,\r\n                                y,\r\n                                z,\r\n                                aa,\r\n                                bb,\r\n                                cc,\r\n                                dd,\r\n                                ee,\r\n                                ff,\r\n                                gg,\r\n                                hh,\r\n                                ii,\r\n                                jj,\r\n                                kk,\r\n                                ll,\r\n                                mm,\r\n                                nn,\r\n                                oo,\r\n                                pp,\r\n                                qq,\r\n                                rr,\r\n                                ss,\r\n                                tt,\r\n                                uu,\r\n                                ww,\r\n                                xx,\r\n                                yy,\r\n                                zz)\r\n\r\n\r\n\r\n                select foliodet , movimiento , comanda ,cantidad, idproducto , precio , descuento ,  impuesto1 , impuesto2 , impuesto3 , preciosinimpuestos , tiempo , hora ,\r\n                modificador , mitad ,comentario , idestacion , usuariodescuento , comentariodescuento , idtipodescuento , Isnull(horaproduccion,'') as horaproduccion , idproductocompuesto , \r\n                productocompuestoprincipal , preciocatalogo , marcar , idmeseroproducto , ISNULL(prioridadproduccion,'') as prioridadproduccion , estatuspatin , idcortesia , numerotarjeta ,\r\n                estadomonitor , ISNULL(llavemovto,'') as llavemovto , ISNULL(horameserofinalizado,'')  as horameserofinalizado , ISNULL(meserofinalizado,'') as meserofinalizado , sistema_envio ,\r\n                ISNULL(idturno_cierre,'') , ISNULL(procesado,'0') , promovolumen , iddispositivo , productsyncidsr , subtotalsrx , totalsrx , idmovtobillar, ISNULL(idlistaprecio,'') as idlistaprecio , \r\n                ISNULL(tipocambio,'') as tipocambio , impuestoimporte3 , estrateca_DiscountCode , estrateca_DiscountID , estrateca_DiscountAmount , ISNULL(saledetailid,0) as saledetailid\r\n                from cheqdetf where foliodet = '",
								text,
								"'"
							});
							sqlQuery.execQuery(text3);
						}
						sqlDataReader.Close();
						text3 = "select foliodet , movimiento , comanda ,cantidad, idproducto , precio , descuento ,  impuesto1 , impuesto2 , impuesto3 , preciosinimpuestos , tiempo , hora ,\r\n                modificador , mitad ,comentario , idestacion , usuariodescuento , comentariodescuento , idtipodescuento , Isnull(horaproduccion,'') as horaproduccion , idproductocompuesto , \r\n                productocompuestoprincipal , preciocatalogo , marcar , idmeseroproducto , ISNULL(prioridadproduccion,'') as prioridadproduccion , estatuspatin , idcortesia , numerotarjeta ,\r\n                estadomonitor , ISNULL(llavemovto,'') as llavemovto , ISNULL(horameserofinalizado,'')  as horameserofinalizado , ISNULL(meserofinalizado,'') as meserofinalizado , sistema_envio ,\r\n                ISNULL(idturno_cierre,'') , ISNULL(procesado,'0') , promovolumen , iddispositivo , productsyncidsr , subtotalsrx , totalsrx , idmovtobillar, ISNULL(idlistaprecio,'') as idlistaprecio , \r\n                ISNULL(tipocambio,'') as tipocambio , impuestoimporte3 , estrateca_DiscountCode , estrateca_DiscountID , estrateca_DiscountAmount , ISNULL(saledetailid,0) as saledetailid\r\n                from cheqdetf where foliodet = '" + text + "' and cantidad > 1 ";
						sqlDataReader = (SqlDataReader)sqlQuery.execReader(text3);
						bool hasRows30 = sqlDataReader.HasRows;
						string text68;
						bool hasRows32;
						checked
						{
							if (hasRows30)
							{
								while (sqlDataReader.Read())
								{
									int num13 = Conversions.ToInteger(sqlDataReader[3]);
									string text4 = Conversions.ToString(sqlDataReader[2]);
									string text5 = Conversions.ToString(sqlDataReader[4]);
									double num14 = Conversions.ToDouble(sqlDataReader[5]);
									double num15 = Conversions.ToDouble(sqlDataReader[6]);
									double num16 = Conversions.ToDouble(sqlDataReader[7]);
									double num17 = Conversions.ToDouble(sqlDataReader[8]);
									double num18 = Conversions.ToDouble(sqlDataReader[9]);
									double num19 = Conversions.ToDouble(sqlDataReader[10]);
									string text6 = Conversions.ToString(sqlDataReader[11]);
									DateTime dateTime = Conversions.ToDate(sqlDataReader[12]);
									string text7 = Conversions.ToString(sqlDataReader[13]);
									string text8 = Conversions.ToString(sqlDataReader[14]);
									string text9 = Conversions.ToString(sqlDataReader[15]);
									string text10 = Conversions.ToString(sqlDataReader[16]);
									string text11 = Conversions.ToString(sqlDataReader[17]);
									string text12 = Conversions.ToString(sqlDataReader[18]);
									string text13 = Conversions.ToString(sqlDataReader[19]);
									DateTime dateTime2 = Conversions.ToDate(sqlDataReader[20]);
									string text14 = Conversions.ToString(sqlDataReader[21]);
									string text15 = Conversions.ToString(sqlDataReader[22]);
									double num20 = Conversions.ToDouble(sqlDataReader[23]);
									string text16 = Conversions.ToString(sqlDataReader[24]);
									string text17 = Conversions.ToString(sqlDataReader[25]);
									string text18 = Conversions.ToString(sqlDataReader[26]);
									string text19 = Conversions.ToString(sqlDataReader[27]);
									string text20 = Conversions.ToString(sqlDataReader[28]);
									string text21 = Conversions.ToString(sqlDataReader[29]);
									string text22 = Conversions.ToString(sqlDataReader[30]);
									string text23 = Conversions.ToString(sqlDataReader[31]);
									string text24 = Conversions.ToString(sqlDataReader[32]);
									string text25 = Conversions.ToString(sqlDataReader[33]);
									string text26 = Conversions.ToString(sqlDataReader[34]);
									string text27 = Conversions.ToString(sqlDataReader[35]);
									string text28 = Conversions.ToString(sqlDataReader[36]);
									string text29 = Conversions.ToString(sqlDataReader[37]);
									string text30 = Conversions.ToString(sqlDataReader[38]);
									string text31 = Conversions.ToString(sqlDataReader[39]);
									string text32 = Conversions.ToString(sqlDataReader[40]);
									string text33 = Conversions.ToString(sqlDataReader[41]);
									string text34 = Conversions.ToString(sqlDataReader[42]);
									string text35 = Conversions.ToString(sqlDataReader[43]);
									string text36 = Conversions.ToString(sqlDataReader[44]);
									double num21 = Conversions.ToDouble(sqlDataReader[45]);
									string text37 = Conversions.ToString(sqlDataReader[46]);
									string text38 = Conversions.ToString(sqlDataReader[47]);
									string text39 = Conversions.ToString(sqlDataReader[48]);
									string text40 = Conversions.ToString(sqlDataReader[49]);
									int num76 = num13;
									for (int i = 1; i <= num76; i++)
									{
										text3 = string.Concat(new string[]
										{
											"insert into cheqdetf (\r\n                                Foliodet,\r\n                                movimiento,\r\n                                comanda,\r\n                                cantidad,\r\n                                idproducto,\r\n                                descuento,\r\n                                precio,\r\n                                impuesto1,\r\n                                impuesto2,\r\n                                impuesto3,\r\n                                preciosinimpuestos,\r\n                                tiempo,\r\n                                hora,\r\n                                modificador,\r\n                                mitad,\r\n                                comentario,\r\n                                idestacion,\r\n                                usuariodescuento,\r\n                                comentariodescuento,\r\n                                idtipodescuento,\r\n                                horaproduccion,\r\n                                idproductocompuesto,\r\n                                productocompuestoprincipal,\r\n                                preciocatalogo,\r\n                                marcar,\r\n                                idmeseroproducto,\r\n                                prioridadproduccion,\r\n                                estatuspatin,\r\n                                idcortesia,\r\n                                numerotarjeta,\r\n                                estadomonitor,\r\n                                llavemovto,\r\n                                horameserofinalizado,\r\n                                meserofinalizado,\r\n                                sistema_envio,\r\n                                idturno_cierre,\r\n                                procesado,\r\n                                promovolumen,\r\n                                iddispositivo,\r\n                                productsyncidsr,\r\n                                subtotalsrx,\r\n                                totalsrx,\r\n                                idmovtobillar,\r\n                                idlistaprecio,\r\n                                tipocambio,\r\n                                impuestoimporte3,\r\n                                estrateca_DiscountCode,\r\n                                estrateca_DiscountID,\r\n                                estrateca_DiscountAmount,\r\n                                saledetailid\r\n\r\n                               )\r\n\r\n\r\n                                Values(\r\n                                '",
											text.ToString(),
											"',\r\n                                '",
											num2.ToString(),
											"',\r\n                                '',\r\n                                '1',\r\n                                '",
											text5.ToString(),
											"',\r\n                                '",
											num15.ToString(),
											"',\r\n                                '",
											num14.ToString("N2"),
											"',\r\n                                '",
											num16.ToString("N2"),
											"',\r\n                                '",
											num17.ToString("N2"),
											"',\r\n                                '",
											num18.ToString("N2"),
											"',\r\n                                '",
											num19.ToString("N2"),
											"',\r\n                                '",
											text6,
											"',\r\n                                '",
											dateTime.ToString(Tools.strFormatoFechaLargo),
											"',\r\n                                '",
											text7.ToString(),
											"',\r\n                                '",
											text8.ToString(),
											"',\r\n                                '",
											text9.ToString(),
											"',\r\n                                '",
											text10.ToString(),
											"',\r\n                                '",
											text11,
											"',\r\n                                '",
											text12.ToString(),
											"',\r\n                                '",
											text13.ToString(),
											"',\r\n                                '",
											dateTime2.ToString(Tools.strFormatoFechaLargo),
											"',\r\n                                '",
											text14.ToString(),
											"',\r\n                                '",
											text15.ToString(),
											"',\r\n                                '",
											num20.ToString("N2"),
											"',\r\n                                '",
											text16.ToString(),
											"',\r\n                                '",
											text17.ToString(),
											"',\r\n                                '",
											text18.ToString(),
											"',\r\n                                ",
											text19.ToString(),
											",\r\n                                '",
											text20.ToString(),
											"',\r\n                                '",
											text21.ToString(),
											"',\r\n                                '",
											text22.ToString(),
											"',\r\n                                '",
											text23.ToString(),
											"',\r\n                                '",
											text24.ToString(),
											"',\r\n                                '",
											text25.ToString(),
											"',\r\n                                '",
											text26.ToString(),
											"',\r\n                                '",
											text27.ToString(),
											"',\r\n                                '",
											text28.ToString(),
											"',\r\n                                '",
											text29.ToString(),
											"',\r\n                                '",
											text30.ToString(),
											"',\r\n                                '",
											text31.ToString(),
											"',\r\n                                '",
											text32.ToString(),
											"',\r\n                                '",
											text33.ToString(),
											"',\r\n                                '",
											text34.ToString(),
											"',\r\n                                '",
											text35.ToString(),
											"',\r\n                                '",
											text36.ToString(),
											"',\r\n                                '",
											num21.ToString("N2"),
											"',                            \r\n                                '",
											text37.ToString(),
											"',\r\n                                '",
											text38.ToString(),
											"',\r\n                                '",
											text39,
											"',\r\n                                '",
											text40.ToString(),
											"')"
										});
										sqlQuery.execQuery(text3);
										num2++;
									}
									text3 = string.Concat(new string[]
									{
										"DELETE FROM CHEQDETf WHERE Cantidad = '",
										num13.ToString(),
										"' and Foliodet = '",
										text,
										"'"
									});
									sqlQuery.execQuery(text3);
									num2 = 900;
								}
								text3 = "SELECT foliodet , movimiento , hora , idproducto , precio from cheqdetf WITH (NOLOCK) where foliodet ='" + text + "' order by movimiento asc";
								sqlDataReader = (SqlDataReader)sqlQuery.execReader(text3);
								bool hasRows31 = sqlDataReader.HasRows;
								if (hasRows31)
								{
									while (sqlDataReader.Read())
									{
										string text41 = Conversions.ToString(sqlDataReader[1]);
										DateTime dateTime3 = Conversions.ToDate(sqlDataReader[2]);
										num3++;
										double num23 = Conversions.ToDouble(sqlDataReader[4]);
										string text42 = Conversions.ToString(sqlDataReader[3]);
										text3 = string.Concat(new string[]
										{
											"Set transaction isolation level read uncommitted\r\n\r\n                                                Update cheqdetf set movimiento ='",
											num3.ToString(),
											"' where foliodet = '",
											text,
											"' and movimiento= '",
											text41.ToString(),
											"' and idproducto='",
											text42.ToString(),
											"' and hora = '",
											dateTime3.ToString(Tools.strFormatoFechaLargo),
											"' and Precio='",
											num23.ToString("N2"),
											"'"
										});
										sqlQuery.execQuery(text3);
									}
									num3 = 0;
								}
							}
							sqlDataReader.Close();
							text68 = "";
							try
							{
								foreach (object obj4 in ((IEnumerable)this.dgvNotas.Rows))
								{
									DataGridViewRow dataGridViewRow4 = (DataGridViewRow)obj4;
									bool flag139 = Operators.ConditionalCompareObjectNotEqual(dataGridViewRow4.Cells["ID Producto."].Value, "", false);
									if (flag139)
									{
										text68 += "'";
										text68 = Conversions.ToString(Operators.AddObject(text68, dataGridViewRow4.Cells["ID Producto"].Value));
										text68 += "'";
										text68 += ",";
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
							text68 = text68.Remove(text68.Length - 1, 1);
							text3 = ("Select foliodet , movimiento , cantidad , idproducto , precio , impuesto1 , preciosinimpuestos  , descuento from cheqdetf where idproducto in  (" + text68 + ") and foliodet = " + text) ?? "";
							sqlDataReader = (SqlDataReader)sqlQuery.execReader(text3);
							hasRows32 = sqlDataReader.HasRows;
						}
						if (hasRows32)
						{
							while (sqlDataReader.Read())
							{
								string text69 = Conversions.ToString(sqlDataReader[0]);
								string text70 = Conversions.ToString(sqlDataReader[1]);
								string text71 = Conversions.ToString(sqlDataReader[2]);
								string text72 = Conversions.ToString(sqlDataReader[3]);
								double num77 = Conversions.ToDouble(sqlDataReader[4]);
								double num78 = Conversions.ToDouble(sqlDataReader[5]);
								double num79 = Conversions.ToDouble(sqlDataReader[6]);
								double num80 = Conversions.ToDouble(sqlDataReader[7]);
								double num81 = Conversions.ToDouble(text71) * num79 - Conversions.ToDouble(text71) * num79 / 100.0 * num80;
								double num82 = (Conversions.ToDouble(text71) * num79 - Conversions.ToDouble(text71) * num79 / 100.0 * num80) / 100.0 * num78;
								double num83 = num81 + num82;
								text3 = string.Concat(new string[]
								{
									"Insert into F (a,b,c,d,e,f,g,h,i,j) \r\n                                values ('",
									text69,
									"','",
									text70,
									"','",
									text71,
									"','",
									text72.ToString(),
									"','",
									num77.ToString("N2"),
									"','",
									num78.ToString("N2"),
									"','",
									num79.ToString("N2"),
									"' , '",
									num80.ToString("N2"),
									"' , '",
									num83.ToString("N2"),
									"' , '0')"
								});
								sqlQuery_Conn.execQuery_conn(text3);
								text3 = "SELECT b , c FROM N WHERE a = '" + Tools.Encriptar(text72).ToString().Trim() + "'";
								SqlDataReader sqlDataReader5 = (SqlDataReader)sqlQuery_Conn.execReader_conn(text3);
								bool flag140 = sqlDataReader5.Read();
								if (flag140)
								{
									string text73 = Tools.Desencriptar(Conversions.ToString(sqlDataReader5[0])).ToString().Trim();
									double num84 = Conversions.ToDouble(Tools.Desencriptar(Conversions.ToString(sqlDataReader5[1])).ToString().Trim());
									text3 = string.Concat(new string[]
									{
										"Update F set d = '",
										text73.ToString(),
										"' , c = '",
										num84.ToString("0.0000"),
										"' WHERE \r\n                                d ='",
										text72.ToString(),
										"' and a = '",
										text,
										"'"
									});
									sqlQuery_Conn.execQuery_conn(text3);
									text3 = "SELECT precio , preciosinimpuestos FROM ProductosDetalle WHERE idProducto = '" + text73 + "'";
									SqlDataReader sqlDataReader6 = (SqlDataReader)sqlQuery.execReader(text3);
									bool flag141 = sqlDataReader6.Read();
									if (flag141)
									{
										double num85 = Conversions.ToDouble(sqlDataReader6[0]);
										double num86 = Conversions.ToDouble(sqlDataReader6[1]);
										text3 = string.Concat(new string[]
										{
											"Update F set e = '",
											num85.ToString("N2"),
											"'  , g = '",
											num86.ToString("N2"),
											"'  WHERE \r\n                                d ='",
											text73.ToString(),
											"' and a = '",
											text,
											"'"
										});
										sqlQuery_Conn.execQuery_conn(text3);
									}
									sqlDataReader6.Close();
								}
								sqlDataReader5.Close();
							}
						}
						sqlDataReader.Close();
						text3 = "SELECT a , c  , e  , f , g , h , b   FROM F WHERE a = '" + text + "'  order by a ASC";
						sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text3);
						bool hasRows33 = sqlDataReader.HasRows;
						if (hasRows33)
						{
							while (sqlDataReader.Read())
							{
								string text74 = Conversions.ToString(sqlDataReader[0]);
								double num87 = Conversions.ToDouble(sqlDataReader[1]);
								double num88 = Conversions.ToDouble(sqlDataReader[2]);
								double num89 = Conversions.ToDouble(sqlDataReader[3]);
								double num90 = Conversions.ToDouble(sqlDataReader[4]);
								double num91 = Conversions.ToDouble(sqlDataReader[5]);
								string text75 = Conversions.ToString(sqlDataReader[6]);
								double num92 = num87 * num90 - num87 * num90 / 100.0 * num91;
								double num93 = (num87 * num90 - num87 * num90 / 100.0 * num91) / 100.0 * num89;
								double num94 = num92 + num93;
								text3 = string.Concat(new string[]
								{
									"UPDATE F SET i = '",
									Math.Round(num94).ToString("N2"),
									"' WHERE a = '",
									text74,
									"' AND b = '",
									text75,
									"'"
								});
								sqlQuery_Conn.execQuery_conn(text3);
							}
						}
						sqlDataReader.Close();
						text3 = ("Select foliodet , cantidad , precio , impuesto1 , preciosinimpuestos , descuento , movimiento from cheqdetf where idproducto In  (" + text68 + ") And foliodet =  " + text) ?? "";
						sqlDataReader = (SqlDataReader)sqlQuery.execReader(text3);
						bool hasRows34 = sqlDataReader.HasRows;
						double num95 = default(double);
						if (hasRows34)
						{
							num95 = 0.0;
							double num101 = default(double);
							double num102 = default(double);
							while (sqlDataReader.Read())
							{
								string text76 = Conversions.ToString(sqlDataReader[0]);
								double num96 = Conversions.ToDouble(sqlDataReader[1]);
								double num97 = Conversions.ToDouble(sqlDataReader[2]);
								double num98 = Conversions.ToDouble(sqlDataReader[3]);
								double num99 = Conversions.ToDouble(sqlDataReader[4]);
								double num100 = Conversions.ToDouble(sqlDataReader[5]);
								string text77 = Conversions.ToString(sqlDataReader[6]);
								num101 += num96 * num99 - num96 * num99 / 100.0 * num100;
								num102 += (num96 * num99 - num96 * num99 / 100.0 * num100) / 100.0 * num98;
							}
							num95 = num101 + num102;
							sqlDataReader.Close();
						}
						text3 = "Select sum(i) FROM F where a='" + text.ToString() + "'";
						sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text3);
						bool hasRows35 = sqlDataReader.HasRows;
						if (hasRows35)
						{
							while (sqlDataReader.Read())
							{
								double num103 = Conversions.ToDouble(sqlDataReader[0]);
								double num104 = num12;
								this.DataGridCheques.Rows[rowIndex].Cells["Total con Descuento"].Value = (num104 - num95 + num103).ToString("N2");
								num = Conversions.ToDouble(this.DataGridCheques.Rows[rowIndex].Cells["Total con Descuento"].Value);
							}
							sqlDataReader.Close();
						}
						bool flag142 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Modificar"].Value, true, false), Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Otros"].Value, 0, false)), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Efectivo"].Value, this.DataGridCheques.Rows[rowIndex].Cells["Total con Descuento"].Value, false)), Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Vales"].Value, 0, false)), Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Tarjeta"].Value, 0, false)));
						if (flag142)
						{
							num5 = Conversions.ToDouble(Operators.SubtractObject(num5, this.DataGridCheques.Rows[rowIndex].Cells["Efectivo"].Value));
							num6 = Conversions.ToDouble(Operators.SubtractObject(num6, this.DataGridCheques.Rows[rowIndex].Cells["Efectivo"].Value));
							text3 = "SELECT i from H";
							sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text3);
							bool flag143 = sqlDataReader.Read();
							if (flag143)
							{
								string text53 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
								text3 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text53.ToString() + "'";
								sqlDataReader = (SqlDataReader)sqlQuery.execReader(text3);
								bool hasRows36 = sqlDataReader.HasRows;
								if (hasRows36)
								{
									while (sqlDataReader.Read())
									{
										string text54 = Conversions.ToString(sqlDataReader[0]);
										string text55 = Conversions.ToString(sqlDataReader[1]);
										bool flag144 = Conversions.ToDouble(text55) == 4.0;
										if (flag144)
										{
											num7 += Conversions.ToDouble(num.ToString());
										}
										bool flag145 = Conversions.ToDouble(text55) == 3.0;
										if (flag145)
										{
											num8 += Conversions.ToDouble(num.ToString());
										}
										bool flag146 = Conversions.ToDouble(text55) == 1.0;
										if (flag146)
										{
											num6 += Conversions.ToDouble(num.ToString());
											num5 += Conversions.ToDouble(num.ToString());
										}
										bool flag147 = Conversions.ToDouble(text55) == 2.0;
										if (flag147)
										{
											num4 += Conversions.ToDouble(num.ToString());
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
						bool flag148 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Modificar"].Value, true, false), Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Otros"].Value, 0, false)), Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Tarjeta"].Value, this.DataGridCheques.Rows[rowIndex].Cells["Total con Descuento"].Value, false)), Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Vales"].Value, 0, false)), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Tarjeta"].Value, 0, false)));
						if (flag148)
						{
							num4 = Conversions.ToDouble(Operators.SubtractObject(num4, this.DataGridCheques.Rows[rowIndex].Cells["Tarjeta"].Value));
							text3 = "SELECT j from H";
							sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text3);
							bool flag149 = sqlDataReader.Read();
							if (flag149)
							{
								string text56 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
								text3 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text56.ToString() + "'";
								sqlDataReader = (SqlDataReader)sqlQuery.execReader(text3);
								bool hasRows37 = sqlDataReader.HasRows;
								if (hasRows37)
								{
									while (sqlDataReader.Read())
									{
										string text54 = Conversions.ToString(sqlDataReader[0]);
										string text55 = Conversions.ToString(sqlDataReader[1]);
										bool flag150 = Conversions.ToDouble(text55) == 4.0;
										if (flag150)
										{
											num7 += Conversions.ToDouble(num.ToString());
										}
										bool flag151 = Conversions.ToDouble(text55) == 3.0;
										if (flag151)
										{
											num8 += Conversions.ToDouble(num.ToString());
										}
										bool flag152 = Conversions.ToDouble(text55) == 1.0;
										if (flag152)
										{
											num5 += Conversions.ToDouble(num.ToString());
											num6 += Conversions.ToDouble(num.ToString());
										}
										bool flag153 = Conversions.ToDouble(text55) == 2.0;
										if (flag153)
										{
											num4 += Conversions.ToDouble(num.ToString());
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
						bool flag154 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Modificar"].Value, true, false), Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Otros"].Value, 0, false)), Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Vales"].Value, this.DataGridCheques.Rows[rowIndex].Cells["Total con Descuento"].Value, false)), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Vales"].Value, 0, false)), Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Tarjeta"].Value, 0, false)));
						if (flag154)
						{
							num8 = Conversions.ToDouble(Operators.SubtractObject(num8, this.DataGridCheques.Rows[rowIndex].Cells["Vales"].Value));
							text3 = "SELECT k from H";
							sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text3);
							bool flag155 = sqlDataReader.Read();
							if (flag155)
							{
								string text57 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
								text3 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text57.ToString() + "'";
								sqlDataReader = (SqlDataReader)sqlQuery.execReader(text3);
								bool hasRows38 = sqlDataReader.HasRows;
								if (hasRows38)
								{
									while (sqlDataReader.Read())
									{
										string text54 = Conversions.ToString(sqlDataReader[0]);
										string text55 = Conversions.ToString(sqlDataReader[1]);
										bool flag156 = Conversions.ToDouble(text55) == 4.0;
										if (flag156)
										{
											num7 += Conversions.ToDouble(num.ToString());
										}
										bool flag157 = Conversions.ToDouble(text55) == 3.0;
										if (flag157)
										{
											num8 += Conversions.ToDouble(num.ToString());
										}
										bool flag158 = Conversions.ToDouble(text55) == 1.0;
										if (flag158)
										{
											num6 += Conversions.ToDouble(num.ToString());
											num5 += Conversions.ToDouble(num.ToString());
										}
										bool flag159 = Conversions.ToDouble(text55) == 2.0;
										if (flag159)
										{
											num4 += Conversions.ToDouble(num.ToString());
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
						bool flag160 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Modificar"].Value, true, false), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Otros"].Value, 0, false)), Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Otros"].Value, this.DataGridCheques.Rows[rowIndex].Cells["Total con Descuento"].Value, false)), Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Vales"].Value, 0, false)), Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Tarjeta"].Value, 0, false)));
						if (flag160)
						{
							num7 = Conversions.ToDouble(Operators.SubtractObject(num7, this.DataGridCheques.Rows[rowIndex].Cells["Otros"].Value));
							text3 = "SELECT l from H";
							sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text3);
							bool flag161 = sqlDataReader.Read();
							if (flag161)
							{
								string text58 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
								text3 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text58.ToString() + "'";
								sqlDataReader = (SqlDataReader)sqlQuery.execReader(text3);
								bool hasRows39 = sqlDataReader.HasRows;
								if (hasRows39)
								{
									while (sqlDataReader.Read())
									{
										string text54 = Conversions.ToString(sqlDataReader[0]);
										string text55 = Conversions.ToString(sqlDataReader[1]);
										bool flag162 = Conversions.ToDouble(text55) == 4.0;
										if (flag162)
										{
											num7 += Conversions.ToDouble(num.ToString());
										}
										bool flag163 = Conversions.ToDouble(text55) == 3.0;
										if (flag163)
										{
											num8 += Conversions.ToDouble(num.ToString());
										}
										bool flag164 = Conversions.ToDouble(text55) == 1.0;
										if (flag164)
										{
											num6 += Conversions.ToDouble(num.ToString());
											num5 += Conversions.ToDouble(num.ToString());
										}
										bool flag165 = Conversions.ToDouble(text55) == 2.0;
										if (flag165)
										{
											num4 += Conversions.ToDouble(num.ToString());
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
						bool flag166 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Modificar"].Value, true, false), Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Otros"].Value, 0, false)), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Efectivo"].Value, this.DataGridCheques.Rows[rowIndex].Cells["Total con Descuento"].Value, false)), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Tarjeta"].Value, this.DataGridCheques.Rows[rowIndex].Cells["Total con Descuento"].Value, false)), Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Vales"].Value, 0, false)), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Tarjeta"].Value, 0, false)));
						if (flag166)
						{
							num4 = Conversions.ToDouble(Operators.SubtractObject(num4, this.DataGridCheques.Rows[rowIndex].Cells["Tarjeta"].Value));
							num6 = Conversions.ToDouble(Operators.SubtractObject(num6, this.DataGridCheques.Rows[rowIndex].Cells["Efectivo"].Value));
							num5 = Conversions.ToDouble(Operators.SubtractObject(num5, this.DataGridCheques.Rows[rowIndex].Cells["Efectivo"].Value));
							text3 = "SELECT m from H";
							sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text3);
							bool flag167 = sqlDataReader.Read();
							if (flag167)
							{
								string text59 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
								text3 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text59.ToString() + "'";
								sqlDataReader = (SqlDataReader)sqlQuery.execReader(text3);
								bool hasRows40 = sqlDataReader.HasRows;
								if (hasRows40)
								{
									while (sqlDataReader.Read())
									{
										string text54 = Conversions.ToString(sqlDataReader[0]);
										string text55 = Conversions.ToString(sqlDataReader[1]);
										bool flag168 = Conversions.ToDouble(text55) == 4.0;
										if (flag168)
										{
											num7 += Conversions.ToDouble(num.ToString());
										}
										bool flag169 = Conversions.ToDouble(text55) == 3.0;
										if (flag169)
										{
											num8 += Conversions.ToDouble(num.ToString());
										}
										bool flag170 = Conversions.ToDouble(text55) == 1.0;
										if (flag170)
										{
											num6 += Conversions.ToDouble(num.ToString());
											num5 += Conversions.ToDouble(num.ToString());
										}
										bool flag171 = Conversions.ToDouble(text55) == 2.0;
										if (flag171)
										{
											num4 += Conversions.ToDouble(num.ToString());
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
						bool flag172 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Modificar"].Value, true, false), Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Otros"].Value, 0, false)), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Efectivo"].Value, this.DataGridCheques.Rows[rowIndex].Cells["Total con Descuento"].Value, false)), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Vales"].Value, this.DataGridCheques.Rows[rowIndex].Cells["Total con Descuento"].Value, false)), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Vales"].Value, 0, false)), Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Tarjeta"].Value, 0, false)));
						if (flag172)
						{
							num8 = Conversions.ToDouble(Operators.SubtractObject(num8, this.DataGridCheques.Rows[rowIndex].Cells["Vales"].Value));
							num6 = Conversions.ToDouble(Operators.SubtractObject(num6, this.DataGridCheques.Rows[rowIndex].Cells["Efectivo"].Value));
							num5 = Conversions.ToDouble(Operators.SubtractObject(num5, this.DataGridCheques.Rows[rowIndex].Cells["Efectivo"].Value));
							text3 = "SELECT m from H";
							sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text3);
							bool flag173 = sqlDataReader.Read();
							if (flag173)
							{
								string text59 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
								text3 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text59.ToString() + "'";
								sqlDataReader = (SqlDataReader)sqlQuery.execReader(text3);
								bool hasRows41 = sqlDataReader.HasRows;
								if (hasRows41)
								{
									while (sqlDataReader.Read())
									{
										string text54 = Conversions.ToString(sqlDataReader[0]);
										string text55 = Conversions.ToString(sqlDataReader[1]);
										bool flag174 = Conversions.ToDouble(text55) == 4.0;
										if (flag174)
										{
											num7 += Conversions.ToDouble(num.ToString());
										}
										bool flag175 = Conversions.ToDouble(text55) == 3.0;
										if (flag175)
										{
											num8 += Conversions.ToDouble(num.ToString());
										}
										bool flag176 = Conversions.ToDouble(text55) == 1.0;
										if (flag176)
										{
											num5 += Conversions.ToDouble(num.ToString());
											num6 += Conversions.ToDouble(num.ToString());
										}
										bool flag177 = Conversions.ToDouble(text55) == 2.0;
										if (flag177)
										{
											num4 += Conversions.ToDouble(num.ToString());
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
						bool flag178 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Modificar"].Value, true, false), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Otros"].Value, 0, false)), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Efectivo"].Value, this.DataGridCheques.Rows[rowIndex].Cells["Total con Descuento"].Value, false)), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Otros"].Value, this.DataGridCheques.Rows[rowIndex].Cells["Total con Descuento"].Value, false)), Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Vales"].Value, 0, false)), Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Tarjeta"].Value, 0, false)));
						if (flag178)
						{
							num7 = Conversions.ToDouble(Operators.SubtractObject(num7, this.DataGridCheques.Rows[rowIndex].Cells["Otros"].Value));
							num6 = Conversions.ToDouble(Operators.SubtractObject(num6, this.DataGridCheques.Rows[rowIndex].Cells["Efectivo"].Value));
							num5 = Conversions.ToDouble(Operators.SubtractObject(num5, this.DataGridCheques.Rows[rowIndex].Cells["Efectivo"].Value));
							text3 = "SELECT m from H";
							sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text3);
							bool flag179 = sqlDataReader.Read();
							if (flag179)
							{
								string text59 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
								text3 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text59.ToString() + "'";
								sqlDataReader = (SqlDataReader)sqlQuery.execReader(text3);
								bool hasRows42 = sqlDataReader.HasRows;
								if (hasRows42)
								{
									while (sqlDataReader.Read())
									{
										string text54 = Conversions.ToString(sqlDataReader[0]);
										string text55 = Conversions.ToString(sqlDataReader[1]);
										bool flag180 = Conversions.ToDouble(text55) == 4.0;
										if (flag180)
										{
											num7 += Conversions.ToDouble(num.ToString());
										}
										bool flag181 = Conversions.ToDouble(text55) == 3.0;
										if (flag181)
										{
											num8 += Conversions.ToDouble(num.ToString());
										}
										bool flag182 = Conversions.ToDouble(text55) == 1.0;
										if (flag182)
										{
											num6 += Conversions.ToDouble(num.ToString());
											num5 += Conversions.ToDouble(num.ToString());
										}
										bool flag183 = Conversions.ToDouble(text55) == 2.0;
										if (flag183)
										{
											num4 += Conversions.ToDouble(num.ToString());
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
						bool flag184 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Modificar"].Value, true, false), Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Otros"].Value, 0, false)), Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Tarjeta"].Value, this.DataGridCheques.Rows[rowIndex].Cells["Total con Descuento"].Value, false)), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Vales"].Value, this.DataGridCheques.Rows[rowIndex].Cells["Total con Descuento"].Value, false)), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Vales"].Value, 0, false)), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Tarjeta"].Value, 0, false)));
						if (flag184)
						{
							num4 = Conversions.ToDouble(Operators.SubtractObject(num4, this.DataGridCheques.Rows[rowIndex].Cells["Tarjeta"].Value));
							num8 = Conversions.ToDouble(Operators.SubtractObject(num8, this.DataGridCheques.Rows[rowIndex].Cells["Vales"].Value));
							text3 = "SELECT m from H";
							sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text3);
							bool flag185 = sqlDataReader.Read();
							if (flag185)
							{
								string text59 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
								text3 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text59.ToString() + "'";
								sqlDataReader = (SqlDataReader)sqlQuery.execReader(text3);
								bool hasRows43 = sqlDataReader.HasRows;
								if (hasRows43)
								{
									while (sqlDataReader.Read())
									{
										string text54 = Conversions.ToString(sqlDataReader[0]);
										string text55 = Conversions.ToString(sqlDataReader[1]);
										bool flag186 = Conversions.ToDouble(text55) == 4.0;
										if (flag186)
										{
											num7 += Conversions.ToDouble(num.ToString());
										}
										bool flag187 = Conversions.ToDouble(text55) == 3.0;
										if (flag187)
										{
											num8 += Conversions.ToDouble(num.ToString());
										}
										bool flag188 = Conversions.ToDouble(text55) == 1.0;
										if (flag188)
										{
											num6 += Conversions.ToDouble(num.ToString());
											num5 += Conversions.ToDouble(num.ToString());
										}
										bool flag189 = Conversions.ToDouble(text55) == 2.0;
										if (flag189)
										{
											num4 += Conversions.ToDouble(num.ToString());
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
						bool flag190 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Modificar"].Value, true, false), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Otros"].Value, 0, false)), Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Tarjeta"].Value, this.DataGridCheques.Rows[rowIndex].Cells["Total con Descuento"].Value, false)), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Otros"].Value, this.DataGridCheques.Rows[rowIndex].Cells["Total con Descuento"].Value, false)), Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Vales"].Value, 0, false)), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Tarjeta"].Value, 0, false)));
						if (flag190)
						{
							num4 = Conversions.ToDouble(Operators.SubtractObject(num4, this.DataGridCheques.Rows[rowIndex].Cells["Tarjeta"].Value));
							num7 = Conversions.ToDouble(Operators.SubtractObject(num7, this.DataGridCheques.Rows[rowIndex].Cells["Otros"].Value));
							text3 = "SELECT m from H";
							sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text3);
							bool flag191 = sqlDataReader.Read();
							if (flag191)
							{
								string text59 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
								text3 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text59.ToString() + "'";
								sqlDataReader = (SqlDataReader)sqlQuery.execReader(text3);
								bool hasRows44 = sqlDataReader.HasRows;
								if (hasRows44)
								{
									while (sqlDataReader.Read())
									{
										string text54 = Conversions.ToString(sqlDataReader[0]);
										string text55 = Conversions.ToString(sqlDataReader[1]);
										bool flag192 = Conversions.ToDouble(text55) == 4.0;
										if (flag192)
										{
											num7 += Conversions.ToDouble(num.ToString());
										}
										bool flag193 = Conversions.ToDouble(text55) == 3.0;
										if (flag193)
										{
											num8 += Conversions.ToDouble(num.ToString());
										}
										bool flag194 = Conversions.ToDouble(text55) == 1.0;
										if (flag194)
										{
											num6 += Conversions.ToDouble(num.ToString());
											num5 += Conversions.ToDouble(num.ToString());
										}
										bool flag195 = Conversions.ToDouble(text55) == 2.0;
										if (flag195)
										{
											num4 += Conversions.ToDouble(num.ToString());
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
						bool flag196 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Modificar"].Value, true, false), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Otros"].Value, 0, false)), Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Vales"].Value, this.DataGridCheques.Rows[rowIndex].Cells["Total con Descuento"].Value, false)), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Otros"].Value, this.DataGridCheques.Rows[rowIndex].Cells["Total con Descuento"].Value, false)), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Vales"].Value, 0, false)), Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Tarjeta"].Value, 0, false)));
						if (flag196)
						{
							num8 = Conversions.ToDouble(Operators.SubtractObject(num8, this.DataGridCheques.Rows[rowIndex].Cells["Vales"].Value));
							num7 = Conversions.ToDouble(Operators.SubtractObject(num7, this.DataGridCheques.Rows[rowIndex].Cells["Otros"].Value));
							text3 = "SELECT m from H";
							sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text3);
							bool flag197 = sqlDataReader.Read();
							if (flag197)
							{
								string text59 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
								text3 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text59.ToString() + "'";
								sqlDataReader = (SqlDataReader)sqlQuery.execReader(text3);
								bool hasRows45 = sqlDataReader.HasRows;
								if (hasRows45)
								{
									while (sqlDataReader.Read())
									{
										string text54 = Conversions.ToString(sqlDataReader[0]);
										string text55 = Conversions.ToString(sqlDataReader[1]);
										bool flag198 = Conversions.ToDouble(text55) == 4.0;
										if (flag198)
										{
											num7 += Conversions.ToDouble(num.ToString());
										}
										bool flag199 = Conversions.ToDouble(text55) == 3.0;
										if (flag199)
										{
											num8 += Conversions.ToDouble(num.ToString());
										}
										bool flag200 = Conversions.ToDouble(text55) == 1.0;
										if (flag200)
										{
											num6 += Conversions.ToDouble(num.ToString());
											num5 += Conversions.ToDouble(num.ToString());
										}
										bool flag201 = Conversions.ToDouble(text55) == 2.0;
										if (flag201)
										{
											num4 += Conversions.ToDouble(num.ToString());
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
						bool flag202 = !this.chkEliminaProp.Checked;
						if (flag202)
						{
							(textBox = this.txtPropinasNuevo).Text = Conversions.ToString(Operators.AddObject(textBox.Text, Operators.NegateObject(this.DataGridCheques.Rows[rowIndex].Cells["Propina"].Value)));
							num6 = Conversions.ToDouble(Operators.AddObject(num6, Operators.PlusObject(this.DataGridCheques.Rows[rowIndex].Cells["Propina"].Value)));
						}
						else
						{
							this.lblpropinascortenuevo.Text = "$ 0.00";
							this.txtPropinasNuevo.Text = "$ 0.00";
						}
						bool flag203 = Operators.ConditionalCompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Facturado"].Value, "Si", false);
						if (flag203)
						{
							num9 = Conversions.ToDouble(Operators.AddObject(num9, Operators.SubtractObject(Operators.PlusObject(this.DataGridCheques.Rows[rowIndex].Cells["Total con Descuento"].Value), this.DataGridCheques.Rows[rowIndex].Cells["Total Original"].Value)));
						}
						(textBox = this.txtImpNuevo).Text = Conversions.ToString(Operators.SubtractObject(textBox.Text, Operators.SubtractObject(this.DataGridCheques.Rows[rowIndex].Cells["Total Original"].Value, this.DataGridCheques.Rows[rowIndex].Cells["Total con Descuento"].Value)));
						(textBox = this.txtDifImporte).Text = Conversions.ToString(Operators.AddObject(textBox.Text, Operators.SubtractObject(this.DataGridCheques.Rows[rowIndex].Cells["Total Original"].Value, this.DataGridCheques.Rows[rowIndex].Cells["Total con Descuento"].Value)));
						this.txtVentaFacturada.Text = num9.ToString();
					}
					else
					{
						this.DataGridCheques.Rows[rowIndex].Cells["Modificar"].Value = false;
						this.DataGridCheques.Rows[rowIndex].DefaultCellStyle.BackColor = Color.White;
						this.DataGridCheques.Rows[rowIndex].DefaultCellStyle.Font = new Font("Microsoft Sans Serif", 7.875f, FontStyle.Regular);
						TextBox textBox;
						(textBox = this.txtCuentasModificar).Text = Conversions.ToString(Conversions.ToDouble(textBox.Text) - 1.0);
						double num105 = Conversions.ToDouble(this.DataGridCheques.Rows[rowIndex].Cells["Total Original"].Value);
						double num106 = Conversions.ToDouble(this.DataGridCheques.Rows[rowIndex].Cells["Total con Descuento"].Value);
						(textBox = this.txtDifImporte).Text = Conversions.ToString(Operators.SubtractObject(textBox.Text, Operators.SubtractObject(this.DataGridCheques.Rows[rowIndex].Cells["Total Original"].Value, num106.ToString())));
						(textBox = this.txtImpNuevo).Text = Conversions.ToString(Operators.AddObject(textBox.Text, Operators.SubtractObject(this.DataGridCheques.Rows[rowIndex].Cells["Total Original"].Value, num106.ToString())));
						bool flag204 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Modificar"].Value, false, false), Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Otros"].Value, 0, false)), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Efectivo"].Value, this.DataGridCheques.Rows[rowIndex].Cells["Total con Descuento"].Value, false)), Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Vales"].Value, 0, false)), Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Tarjeta"].Value, 0, false)));
						string text3;
						if (flag204)
						{
							num5 = Conversions.ToDouble(Operators.AddObject(num5, this.DataGridCheques.Rows[rowIndex].Cells["Efectivo"].Value));
							num6 = Conversions.ToDouble(Operators.AddObject(num6, this.DataGridCheques.Rows[rowIndex].Cells["Efectivo"].Value));
							text3 = "SELECT i from H";
							SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text3);
							bool flag205 = sqlDataReader.Read();
							if (flag205)
							{
								string text53 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
								text3 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text53.ToString() + "'";
								sqlDataReader = (SqlDataReader)sqlQuery.execReader(text3);
								bool hasRows46 = sqlDataReader.HasRows;
								if (hasRows46)
								{
									while (sqlDataReader.Read())
									{
										string text54 = Conversions.ToString(sqlDataReader[0]);
										string text55 = Conversions.ToString(sqlDataReader[1]);
										bool flag206 = Conversions.ToDouble(text55) == 4.0;
										if (flag206)
										{
											num7 += -Conversions.ToDouble(num106.ToString());
										}
										bool flag207 = Conversions.ToDouble(text55) == 3.0;
										if (flag207)
										{
											num8 += -Conversions.ToDouble(num106.ToString());
										}
										bool flag208 = Conversions.ToDouble(text55) == 1.0;
										if (flag208)
										{
											num5 += -Conversions.ToDouble(num106.ToString());
											num6 += -Conversions.ToDouble(num106.ToString());
										}
										bool flag209 = Conversions.ToDouble(text55) == 2.0;
										if (flag209)
										{
											num4 += -Conversions.ToDouble(num106.ToString());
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
						bool flag210 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Modificar"].Value, false, false), Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Otros"].Value, 0, false)), Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Tarjeta"].Value, this.DataGridCheques.Rows[rowIndex].Cells["Total con Descuento"].Value, false)), Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Vales"].Value, 0, false)), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Tarjeta"].Value, 0, false)));
						if (flag210)
						{
							num4 = Conversions.ToDouble(Operators.AddObject(num4, this.DataGridCheques.Rows[rowIndex].Cells["Tarjeta"].Value));
							text3 = "SELECT j from H";
							SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text3);
							bool flag211 = sqlDataReader.Read();
							if (flag211)
							{
								string text56 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
								text3 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text56.ToString() + "'";
								sqlDataReader = (SqlDataReader)sqlQuery.execReader(text3);
								bool hasRows47 = sqlDataReader.HasRows;
								if (hasRows47)
								{
									while (sqlDataReader.Read())
									{
										string text54 = Conversions.ToString(sqlDataReader[0]);
										string text55 = Conversions.ToString(sqlDataReader[1]);
										bool flag212 = Conversions.ToDouble(text55) == 4.0;
										if (flag212)
										{
											num7 += -Conversions.ToDouble(num106.ToString());
										}
										bool flag213 = Conversions.ToDouble(text55) == 3.0;
										if (flag213)
										{
											num8 += -Conversions.ToDouble(num106.ToString());
										}
										bool flag214 = Conversions.ToDouble(text55) == 1.0;
										if (flag214)
										{
											num5 += -Conversions.ToDouble(num106.ToString());
											num6 += -Conversions.ToDouble(num106.ToString());
										}
										bool flag215 = Conversions.ToDouble(text55) == 2.0;
										if (flag215)
										{
											num4 += -Conversions.ToDouble(num106.ToString());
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
						bool flag216 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Modificar"].Value, false, false), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Otros"].Value, 0, false)), Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Otros"].Value, this.DataGridCheques.Rows[rowIndex].Cells["Total con Descuento"].Value, false)), Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Vales"].Value, 0, false)), Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Tarjeta"].Value, 0, false)));
						if (flag216)
						{
							num7 = Conversions.ToDouble(Operators.AddObject(num7, this.DataGridCheques.Rows[rowIndex].Cells["Otros"].Value));
							text3 = "SELECT l from H";
							SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text3);
							bool flag217 = sqlDataReader.Read();
							if (flag217)
							{
								string text58 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
								text3 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text58.ToString() + "'";
								sqlDataReader = (SqlDataReader)sqlQuery.execReader(text3);
								bool hasRows48 = sqlDataReader.HasRows;
								if (hasRows48)
								{
									while (sqlDataReader.Read())
									{
										string text54 = Conversions.ToString(sqlDataReader[0]);
										string text55 = Conversions.ToString(sqlDataReader[1]);
										bool flag218 = Conversions.ToDouble(text55) == 4.0;
										if (flag218)
										{
											num7 += -Conversions.ToDouble(num106.ToString());
										}
										bool flag219 = Conversions.ToDouble(text55) == 3.0;
										if (flag219)
										{
											num8 += -Conversions.ToDouble(num106.ToString());
										}
										bool flag220 = Conversions.ToDouble(text55) == 1.0;
										if (flag220)
										{
											num5 += -Conversions.ToDouble(num106.ToString());
											num6 += -Conversions.ToDouble(num106.ToString());
										}
										bool flag221 = Conversions.ToDouble(text55) == 2.0;
										if (flag221)
										{
											num4 += -Conversions.ToDouble(num106.ToString());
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
						bool flag222 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Modificar"].Value, false, false), Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Otros"].Value, 0, false)), Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Vales"].Value, this.DataGridCheques.Rows[rowIndex].Cells["Total con Descuento"].Value, false)), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Vales"].Value, 0, false)), Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Tarjeta"].Value, 0, false)));
						if (flag222)
						{
							num8 = Conversions.ToDouble(Operators.AddObject(num8, this.DataGridCheques.Rows[rowIndex].Cells["Vales"].Value));
							text3 = "SELECT k from H";
							SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text3);
							bool flag223 = sqlDataReader.Read();
							if (flag223)
							{
								string text57 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
								text3 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text57.ToString() + "'";
								sqlDataReader = (SqlDataReader)sqlQuery.execReader(text3);
								bool hasRows49 = sqlDataReader.HasRows;
								if (hasRows49)
								{
									while (sqlDataReader.Read())
									{
										string text54 = Conversions.ToString(sqlDataReader[0]);
										string text55 = Conversions.ToString(sqlDataReader[1]);
										bool flag224 = Conversions.ToDouble(text55) == 4.0;
										if (flag224)
										{
											num7 += -Conversions.ToDouble(num106.ToString());
										}
										bool flag225 = Conversions.ToDouble(text55) == 3.0;
										if (flag225)
										{
											num8 += -Conversions.ToDouble(num106.ToString());
										}
										bool flag226 = Conversions.ToDouble(text55) == 1.0;
										if (flag226)
										{
											num5 += -Conversions.ToDouble(num106.ToString());
											num6 += -Conversions.ToDouble(num106.ToString());
										}
										bool flag227 = Conversions.ToDouble(text55) == 2.0;
										if (flag227)
										{
											num4 += -Conversions.ToDouble(num106.ToString());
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
						bool flag228 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Modificar"].Value, false, false), Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Otros"].Value, 0, false)), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Efectivo"].Value, this.DataGridCheques.Rows[rowIndex].Cells["Total con Descuento"].Value, false)), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Tarjeta"].Value, this.DataGridCheques.Rows[rowIndex].Cells["Total con Descuento"].Value, false)), Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Vales"].Value, 0, false)), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Tarjeta"].Value, 0, false)));
						if (flag228)
						{
							num4 = Conversions.ToDouble(Operators.AddObject(num4, this.DataGridCheques.Rows[rowIndex].Cells["Tarjeta"].Value));
							num6 = Conversions.ToDouble(Operators.AddObject(num6, this.DataGridCheques.Rows[rowIndex].Cells["Efectivo"].Value));
							num5 = Conversions.ToDouble(Operators.AddObject(num5, this.DataGridCheques.Rows[rowIndex].Cells["Efectivo"].Value));
							text3 = "SELECT m from H";
							SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text3);
							bool flag229 = sqlDataReader.Read();
							if (flag229)
							{
								string text59 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
								text3 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text59.ToString() + "'";
								sqlDataReader = (SqlDataReader)sqlQuery.execReader(text3);
								bool hasRows50 = sqlDataReader.HasRows;
								if (hasRows50)
								{
									while (sqlDataReader.Read())
									{
										string text54 = Conversions.ToString(sqlDataReader[0]);
										string text55 = Conversions.ToString(sqlDataReader[1]);
										bool flag230 = Conversions.ToDouble(text55) == 4.0;
										if (flag230)
										{
											num7 += -Conversions.ToDouble(num106.ToString());
										}
										bool flag231 = Conversions.ToDouble(text55) == 3.0;
										if (flag231)
										{
											num8 += -Conversions.ToDouble(num106.ToString());
										}
										bool flag232 = Conversions.ToDouble(text55) == 1.0;
										if (flag232)
										{
											num5 += -Conversions.ToDouble(num106.ToString());
											num6 += -Conversions.ToDouble(num106.ToString());
										}
										bool flag233 = Conversions.ToDouble(text55) == 2.0;
										if (flag233)
										{
											num4 += -Conversions.ToDouble(num106.ToString());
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
						bool flag234 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Modificar"].Value, false, false), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Otros"].Value, 0, false)), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Efectivo"].Value, this.DataGridCheques.Rows[rowIndex].Cells["Total con Descuento"].Value, false)), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Otros"].Value, this.DataGridCheques.Rows[rowIndex].Cells["Total con Descuento"].Value, false)), Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Vales"].Value, 0, false)), Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Tarjeta"].Value, 0, false)));
						if (flag234)
						{
							num7 = Conversions.ToDouble(Operators.AddObject(num7, this.DataGridCheques.Rows[rowIndex].Cells["Otros"].Value));
							num6 = Conversions.ToDouble(Operators.AddObject(num6, this.DataGridCheques.Rows[rowIndex].Cells["Efectivo"].Value));
							num5 = Conversions.ToDouble(Operators.AddObject(num5, this.DataGridCheques.Rows[rowIndex].Cells["Efectivo"].Value));
							text3 = "SELECT m from H";
							SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text3);
							bool flag235 = sqlDataReader.Read();
							if (flag235)
							{
								string text59 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
								text3 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text59.ToString() + "'";
								sqlDataReader = (SqlDataReader)sqlQuery.execReader(text3);
								bool hasRows51 = sqlDataReader.HasRows;
								if (hasRows51)
								{
									while (sqlDataReader.Read())
									{
										string text54 = Conversions.ToString(sqlDataReader[0]);
										string text55 = Conversions.ToString(sqlDataReader[1]);
										bool flag236 = Conversions.ToDouble(text55) == 4.0;
										if (flag236)
										{
											num7 += -Conversions.ToDouble(num106.ToString());
										}
										bool flag237 = Conversions.ToDouble(text55) == 3.0;
										if (flag237)
										{
											num8 += -Conversions.ToDouble(num106.ToString());
										}
										bool flag238 = Conversions.ToDouble(text55) == 1.0;
										if (flag238)
										{
											num6 += -Conversions.ToDouble(num106.ToString());
											num5 = -Conversions.ToDouble(num106.ToString());
										}
										bool flag239 = Conversions.ToDouble(text55) == 2.0;
										if (flag239)
										{
											num4 += -Conversions.ToDouble(num106.ToString());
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
						bool flag240 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Modificar"].Value, false, false), Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Otros"].Value, 0, false)), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Efectivo"].Value, this.DataGridCheques.Rows[rowIndex].Cells["Total con Descuento"].Value, false)), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Vales"].Value, this.DataGridCheques.Rows[rowIndex].Cells["Total con Descuento"].Value, false)), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Vales"].Value, 0, false)), Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Tarjeta"].Value, 0, false)));
						if (flag240)
						{
							num8 = Conversions.ToDouble(Operators.AddObject(num8, this.DataGridCheques.Rows[rowIndex].Cells["Vales"].Value));
							num6 = Conversions.ToDouble(Operators.AddObject(num6, this.DataGridCheques.Rows[rowIndex].Cells["Efectivo"].Value));
							num5 = Conversions.ToDouble(Operators.AddObject(num5, this.DataGridCheques.Rows[rowIndex].Cells["Efectivo"].Value));
							text3 = "SELECT m from H";
							SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text3);
							bool flag241 = sqlDataReader.Read();
							if (flag241)
							{
								string text59 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
								text3 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text59.ToString() + "'";
								sqlDataReader = (SqlDataReader)sqlQuery.execReader(text3);
								bool hasRows52 = sqlDataReader.HasRows;
								if (hasRows52)
								{
									while (sqlDataReader.Read())
									{
										string text54 = Conversions.ToString(sqlDataReader[0]);
										string text55 = Conversions.ToString(sqlDataReader[1]);
										bool flag242 = Conversions.ToDouble(text55) == 4.0;
										if (flag242)
										{
											num7 += -Conversions.ToDouble(num106.ToString());
										}
										bool flag243 = Conversions.ToDouble(text55) == 3.0;
										if (flag243)
										{
											num8 += -Conversions.ToDouble(num106.ToString());
										}
										bool flag244 = Conversions.ToDouble(text55) == 1.0;
										if (flag244)
										{
											num6 += -Conversions.ToDouble(num106.ToString());
											num5 += -Conversions.ToDouble(num106.ToString());
										}
										bool flag245 = Conversions.ToDouble(text55) == 2.0;
										if (flag245)
										{
											num4 += -Conversions.ToDouble(num106.ToString());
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
						bool flag246 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Modificar"].Value, false, false), Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Otros"].Value, 0, false)), Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Tarjeta"].Value, this.DataGridCheques.Rows[rowIndex].Cells["Total con Descuento"].Value, false)), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Vales"].Value, this.DataGridCheques.Rows[rowIndex].Cells["Total con Descuento"].Value, false)), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Vales"].Value, 0, false)), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Tarjeta"].Value, 0, false)));
						if (flag246)
						{
							num8 = Conversions.ToDouble(Operators.AddObject(num8, this.DataGridCheques.Rows[rowIndex].Cells["vales"].Value));
							num4 = Conversions.ToDouble(Operators.AddObject(num4, this.DataGridCheques.Rows[rowIndex].Cells["Tarjeta"].Value));
							text3 = "SELECT m from H";
							SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text3);
							bool flag247 = sqlDataReader.Read();
							if (flag247)
							{
								string text59 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
								text3 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text59.ToString() + "'";
								sqlDataReader = (SqlDataReader)sqlQuery.execReader(text3);
								bool hasRows53 = sqlDataReader.HasRows;
								if (hasRows53)
								{
									while (sqlDataReader.Read())
									{
										string text54 = Conversions.ToString(sqlDataReader[0]);
										string text55 = Conversions.ToString(sqlDataReader[1]);
										bool flag248 = Conversions.ToDouble(text55) == 4.0;
										if (flag248)
										{
											num7 += -Conversions.ToDouble(num106.ToString());
										}
										bool flag249 = Conversions.ToDouble(text55) == 3.0;
										if (flag249)
										{
											num8 += -Conversions.ToDouble(num106.ToString());
										}
										bool flag250 = Conversions.ToDouble(text55) == 1.0;
										if (flag250)
										{
											num6 += -Conversions.ToDouble(num106.ToString());
											num5 += -Conversions.ToDouble(num106.ToString());
										}
										bool flag251 = Conversions.ToDouble(text55) == 2.0;
										if (flag251)
										{
											num4 += -Conversions.ToDouble(num106.ToString());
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
						bool flag252 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Modificar"].Value, false, false), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Otros"].Value, 0, false)), Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Tarjeta"].Value, this.DataGridCheques.Rows[rowIndex].Cells["Total con Descuento"].Value, false)), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Otros"].Value, this.DataGridCheques.Rows[rowIndex].Cells["Total con Descuento"].Value, false)), Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Vales"].Value, 0, false)), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Tarjeta"].Value, 0, false)));
						if (flag252)
						{
							num7 = Conversions.ToDouble(Operators.AddObject(num7, this.DataGridCheques.Rows[rowIndex].Cells["Otros"].Value));
							num4 = Conversions.ToDouble(Operators.AddObject(num4, this.DataGridCheques.Rows[rowIndex].Cells["Tarjeta"].Value));
							text3 = "SELECT m from H";
							SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text3);
							bool flag253 = sqlDataReader.Read();
							if (flag253)
							{
								string text59 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
								text3 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text59.ToString() + "'";
								sqlDataReader = (SqlDataReader)sqlQuery.execReader(text3);
								bool hasRows54 = sqlDataReader.HasRows;
								if (hasRows54)
								{
									while (sqlDataReader.Read())
									{
										string text54 = Conversions.ToString(sqlDataReader[0]);
										string text55 = Conversions.ToString(sqlDataReader[1]);
										bool flag254 = Conversions.ToDouble(text55) == 4.0;
										if (flag254)
										{
											num7 += -Conversions.ToDouble(num106.ToString());
										}
										bool flag255 = Conversions.ToDouble(text55) == 3.0;
										if (flag255)
										{
											num8 += -Conversions.ToDouble(num106.ToString());
										}
										bool flag256 = Conversions.ToDouble(text55) == 1.0;
										if (flag256)
										{
											num6 += -Conversions.ToDouble(num106.ToString());
											num5 += -Conversions.ToDouble(num106.ToString());
										}
										bool flag257 = Conversions.ToDouble(text55) == 2.0;
										if (flag257)
										{
											num4 += -Conversions.ToDouble(num106.ToString());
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
						bool flag258 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Modificar"].Value, false, false), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Otros"].Value, 0, false)), Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Otros"].Value, this.DataGridCheques.Rows[rowIndex].Cells["Total con Descuento"].Value, false)), Operators.CompareObjectNotEqual(this.DataGridCheques.Rows[rowIndex].Cells["Vales"].Value, this.DataGridCheques.Rows[rowIndex].Cells["Total con Descuento"].Value, false)), Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Vales"].Value, 0, false)), Operators.CompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Tarjeta"].Value, 0, false)));
						if (flag258)
						{
							num8 = Conversions.ToDouble(Operators.AddObject(num8, this.DataGridCheques.Rows[rowIndex].Cells["vales"].Value));
							num7 = Conversions.ToDouble(Operators.AddObject(num7, this.DataGridCheques.Rows[rowIndex].Cells["Otros"].Value));
							text3 = "SELECT m from H";
							SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text3);
							bool flag259 = sqlDataReader.Read();
							if (flag259)
							{
								string text59 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
								text3 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text59.ToString() + "'";
								sqlDataReader = (SqlDataReader)sqlQuery.execReader(text3);
								bool hasRows55 = sqlDataReader.HasRows;
								if (hasRows55)
								{
									while (sqlDataReader.Read())
									{
										string text54 = Conversions.ToString(sqlDataReader[0]);
										string text55 = Conversions.ToString(sqlDataReader[1]);
										bool flag260 = Conversions.ToDouble(text55) == 4.0;
										if (flag260)
										{
											num7 += -Conversions.ToDouble(num106.ToString());
										}
										bool flag261 = Conversions.ToDouble(text55) == 3.0;
										if (flag261)
										{
											num8 += -Conversions.ToDouble(num106.ToString());
										}
										bool flag262 = Conversions.ToDouble(text55) == 1.0;
										if (flag262)
										{
											num6 += -Conversions.ToDouble(num106.ToString());
											num5 += -Conversions.ToDouble(num106.ToString());
										}
										bool flag263 = Conversions.ToDouble(text55) == 2.0;
										if (flag263)
										{
											num4 += -Conversions.ToDouble(num106.ToString());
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
						bool flag264 = !this.chkEliminaProp.Checked;
						if (flag264)
						{
							(textBox = this.txtPropinasNuevo).Text = Conversions.ToString(Operators.AddObject(textBox.Text, Operators.PlusObject(this.DataGridCheques.Rows[rowIndex].Cells["Propina"].Value)));
							num6 = Conversions.ToDouble(Operators.AddObject(num6, Operators.NegateObject(this.DataGridCheques.Rows[rowIndex].Cells["Propina"].Value)));
						}
						else
						{
							this.lblpropinascortenuevo.Text = "$ 0.00";
							this.txtPropinasNuevo.Text = "$ 0.00";
						}
						bool flag265 = Operators.ConditionalCompareObjectEqual(this.DataGridCheques.Rows[rowIndex].Cells["Facturado"].Value, "Si", false);
						if (flag265)
						{
							num9 = Conversions.ToDouble(Operators.AddObject(num9, Operators.SubtractObject(Operators.PlusObject(this.DataGridCheques.Rows[rowIndex].Cells["Total Original"].Value), this.DataGridCheques.Rows[rowIndex].Cells["Total con Descuento"].Value)));
						}
						this.txtVentaFacturada.Text = num9.ToString("N2");
						string text = Conversions.ToString(this.DataGridCheques.Rows[rowIndex].Cells["id_folio"].Value);
						text3 = "Delete from F where a='" + text + "'";
						sqlQuery_Conn.execQuery_conn(text3);
						this.DataGridCheques.Rows[rowIndex].Cells["Total con Descuento"].Value = "0";
					}
				}
				this.txtDifTarjeta.Text = Conversions.ToString(num4);
				this.txtEfectivoFiscal.Text = Conversions.ToString(num5);
				this.txtEfectivoCaja.Text = Conversions.ToString(num6);
				this.txtdifotros.Text = Conversions.ToString(num7);
				this.txtdifvales.Text = Conversions.ToString(num8);
				double num107 = Conversions.ToDouble(this.txtventasinfacturar.Text);
				this.txtventasinfacturar.Text = "$ " + num107.ToString("N2");
				double num108 = Conversions.ToDouble(this.txtImpNuevo.Text);
				this.txtImpNuevo.Text = "$ " + num108.ToString("N2");
				double num109 = Conversions.ToDouble(this.txtPropinasNuevo.Text);
				this.txtPropinasNuevo.Text = "$ " + num109.ToString("N2");
				this.lblpropinascortenuevo.Text = this.txtPropinasNuevo.Text;
				double num110 = Conversions.ToDouble(this.txtDifImporte.Text);
				this.txtDifImporte.Text = "$ " + num110.ToString("N2");
				double num111 = Conversions.ToDouble(this.txtVentaFacturada.Text);
				double num112 = Conversions.ToDouble(this.txtImpNuevo.Text);
				this.txtVentaFacturada.Text = "$ " + num111.ToString("N2");
				double num113 = Conversions.ToDouble(this.txtVentaFacturada.Text);
				this.txtFacturaPUB.Text = "$ " + (num112 - num113).ToString("N2");
				this.txtventasinfacturar.Text = "$ " + (num112 - num113).ToString("N2");
				double num114 = Conversions.ToDouble(this.txtdifvales.Text);
				this.txtdifvales.Text = "$ " + num114.ToString("N2");
				this.lblcortenuevovales.Text = this.txtdifvales.Text;
				double num115 = Conversions.ToDouble(this.txtdifotros.Text);
				this.txtdifotros.Text = "$ " + num115.ToString("N2");
				this.lblcortenuevotros.Text = this.txtdifotros.Text;
				double num116 = Conversions.ToDouble(this.txtEfectivoFiscal.Text);
				this.txtEfectivoFiscal.Text = "$ " + num116.ToString("N2");
				this.lblcorteefectivonuevo.Text = this.txtEfectivoFiscal.Text;
				double num117 = Conversions.ToDouble(this.txtEfectivoCaja.Text);
				this.txtEfectivoCaja.Text = "$ " + num117.ToString("N2");
				this.lblEfectivonuevocorte.Text = this.txtEfectivoCaja.Text;
				double num118 = Conversions.ToDouble(this.txtDifTarjeta.Text);
				this.txtDifTarjeta.Text = "$ " + num118.ToString("N2");
				this.lblcortetarjetanuevo.Text = this.txtDifTarjeta.Text;
				double num119 = Conversions.ToDouble(this.lblfondoinicialnuevo.Text);
				double num120 = Conversions.ToDouble(this.lblcorteefectivonuevo.Text);
				double num121 = Conversions.ToDouble(this.lblcortetarjetanuevo.Text);
				double num122 = Conversions.ToDouble(this.lblcortenuevovales.Text);
				double num123 = Conversions.ToDouble(this.lblcortenuevotros.Text);
				double num124 = Conversions.ToDouble(this.lblcortenuevodepositos.Text);
				double num125 = Conversions.ToDouble(this.lblcortenuevoretiros.Text);
				double num126 = Conversions.ToDouble(this.lblpropinascortenuevo.Text);
				double num127 = num119 + num120 + num121 + num122 + num123 + num124 - num125 - num126;
				this.lblsaldofinarlcortenuevo.Text = "$ " + num127.ToString("N2");
				this.txtDifPorcen.Text = "% " + (100.0 / Conversions.ToDouble(this.txtImpAnterior.Text) * Conversions.ToDouble(this.txtDifImporte.Text)).ToString("N2");
				this.lblventafacturanew.Text = this.txtVentaFacturada.Text;
				this.lblventasinfacturarnew.Text = this.txtventasinfacturar.Text;
				this.lblfacturapubnew.Text = this.txtFacturaPUB.Text;
				bool flag266 = e.RowIndex >= 0 && e.ColumnIndex == 16;
				if (flag266)
				{
					this.DataGridCheques.Enabled = false;
					this.iniciaGridCheqdet();
					string text78 = Conversions.ToString(this.DataGridCheques.Rows[rowIndex].Cells["id_folio"].Value);
					this.lblnumchequevista.Text = Conversions.ToString(this.DataGridCheques.Rows[rowIndex].Cells["Folio Cuenta"].Value);
					this.PanelCheqdetalle.Visible = true;
					string text3 = "Select a.foliodet, a.Movimiento, a.cantidad, a.idproducto, b.descripcion, a.descuento, a.precio from cheqdetf A             \r\n                        Inner join productos B on b.idproducto = a.idproducto  where foliodet = '" + text78.ToString() + "' order by a.movimiento ";
					SqlDataReader sqlDataReader4 = (SqlDataReader)sqlQuery.execReader(text3);
					bool hasRows56 = sqlDataReader4.HasRows;
					if (hasRows56)
					{
						while (sqlDataReader4.Read())
						{
							string text79 = Conversions.ToString(sqlDataReader4[0]);
							string text80 = Conversions.ToString(sqlDataReader4[1]);
							string text81 = Conversions.ToString(sqlDataReader4[2]);
							string text82 = Conversions.ToString(sqlDataReader4[3]);
							string text83 = Conversions.ToString(sqlDataReader4[4]);
							string text84 = Conversions.ToString(sqlDataReader4[5]);
							double num128 = Conversions.ToDouble(sqlDataReader4[6]);
							this.DataGridVerTicket.Rows.Add(new object[]
							{
								text79,
								text80,
								text81,
								text82,
								text83,
								text84,
								num128.ToString("N2")
							});
						}
					}
					try
					{
						foreach (object obj5 in ((IEnumerable)this.dgvNotas.Rows))
						{
							DataGridViewRow dataGridViewRow5 = (DataGridViewRow)obj5;
							bool flag267 = Operators.ConditionalCompareObjectNotEqual(dataGridViewRow5.Cells["ID Producto."].Value, "", false);
							if (flag267)
							{
								string text85 = Conversions.ToString(dataGridViewRow5.Cells["ID Producto"].Value);
								try
								{
									foreach (object obj6 in ((IEnumerable)this.DataGridVerTicket.Rows))
									{
										DataGridViewRow dataGridViewRow6 = (DataGridViewRow)obj6;
										bool flag268 = Operators.ConditionalCompareObjectEqual(dataGridViewRow6.Cells["ID Producto"].Value, text85, false);
										if (flag268)
										{
											bool flag269 = Operators.ConditionalCompareObjectEqual(dataGridViewRow6.Cells["Modificar"].Value, false, false);
											if (flag269)
											{
												dataGridViewRow6.Cells["Modificar"].Value = true;
												dataGridViewRow6.DefaultCellStyle.BackColor = Color.Red;
												dataGridViewRow6.DefaultCellStyle.Font = new Font("Microsoft Sans Serif", 8f, FontStyle.Bold);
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
				this.DataGridVerTicket.ClearSelection();
				this.DataGridCheques.ClearSelection();
				this.MostrarProductosReemplaza();
				bool flag270 = Conversions.ToDouble(this.txtCuentasModificar.Text) != 0.0;
				if (flag270)
				{
					this.Button1.Enabled = true;
				}
				else
				{
					this.Button1.Enabled = false;
				}
				this.SacandoDiferencias();
			}
		}

		// Token: 0x0600112E RID: 4398 RVA: 0x0014BF80 File Offset: 0x0014A380
		private void iniciaGridCheqdet()
		{
			DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn = new DataGridViewCheckBoxColumn();
			this.DataGridVerTicket.Rows.Clear();
			this.DataGridVerTicket.ColumnCount = 7;
			this.DataGridVerTicket.Columns[0].Name = "id_Ticket";
			this.DataGridVerTicket.Columns[0].Visible = false;
			this.DataGridVerTicket.Columns[0].Width = 60;
			this.DataGridVerTicket.Columns[1].Name = "Mov.";
			this.DataGridVerTicket.Columns[1].Width = 60;
			this.DataGridVerTicket.Columns[2].Name = "Cantidad";
			this.DataGridVerTicket.Columns[2].Width = 60;
			this.DataGridVerTicket.Columns[3].Name = "ID Producto";
			this.DataGridVerTicket.Columns[3].Width = 60;
			this.DataGridVerTicket.Columns[4].Name = "Descripcion";
			this.DataGridVerTicket.Columns[4].Width = 230;
			this.DataGridVerTicket.Columns[5].Name = "Descuento";
			this.DataGridVerTicket.Columns[5].Width = 80;
			this.DataGridVerTicket.Columns[6].Name = "Precio";
			this.DataGridVerTicket.Columns[6].Width = 60;
			dataGridViewCheckBoxColumn.Width = 70;
			dataGridViewCheckBoxColumn.Name = "Modificar";
			this.DataGridVerTicket.Columns.Add(dataGridViewCheckBoxColumn);
			this.DataGridVerTicket.RowsDefaultCellStyle.ForeColor = Color.Black;
			this.DataGridVerTicket.DefaultCellStyle.BackColor = Color.White;
		}

		// Token: 0x0600112F RID: 4399 RVA: 0x0014C194 File Offset: 0x0014A594
		public void MostrarPRoductosBuscar()
		{
			SqlQuery sqlQuery = new SqlQuery();
			string text = "select a.idproducto ,b.descripcion, a.precio , a.preciosinimpuestos , a.impuesto1 from productosdetalle A \r\n                    Inner join productos B on b.idproducto = a.idproducto where b.Descripcion Like '%" + this.txtBuscarProducto.Text + "%' order by a.idproducto asc";
			SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery.execReader(text);
			bool hasRows = sqlDataReader.HasRows;
			if (hasRows)
			{
				while (sqlDataReader.Read())
				{
					string text2 = Conversions.ToString(sqlDataReader[0]);
					string text3 = Conversions.ToString(sqlDataReader[1]);
					double num = Conversions.ToDouble(sqlDataReader[2]);
					double num2 = Conversions.ToDouble(sqlDataReader[3]);
					string text4 = Conversions.ToString(sqlDataReader[4]);
					this.dgvNotas.Rows.Add(new object[]
					{
						text2,
						text3,
						num.ToString("N2"),
						num2.ToString("N2"),
						text4
					});
				}
			}
			sqlDataReader.Close();
			this.dgvNotas.ClearSelection();
		}

		// Token: 0x06001130 RID: 4400 RVA: 0x000020A9 File Offset: 0x000004A9
		private void txtBuscarProducto_TextChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x06001131 RID: 4401 RVA: 0x0014C294 File Offset: 0x0014A694
		private void iniciaGridNuevoProducto()
		{
			this.dgvProdNuevos.Rows.Clear();
			this.dgvProdNuevos.ColumnCount = 5;
			this.dgvProdNuevos.Columns[0].Name = "ID Producto";
			this.dgvProdNuevos.Columns[0].Visible = true;
			this.dgvProdNuevos.Columns[0].Width = 60;
			this.dgvProdNuevos.Columns[1].Name = "Descripcion";
			this.dgvProdNuevos.Columns[1].Width = 230;
			this.dgvProdNuevos.Columns[2].Name = "Precio";
			this.dgvProdNuevos.Columns[2].Width = 80;
			this.dgvProdNuevos.Columns[3].Name = "Precio sin impuestos";
			this.dgvProdNuevos.Columns[3].Width = 80;
			this.dgvProdNuevos.Columns[4].Name = "Impuesto.";
			this.dgvProdNuevos.Columns[4].Width = 80;
			this.dgvProdNuevos.RowsDefaultCellStyle.ForeColor = Color.Black;
			this.dgvProdNuevos.DefaultCellStyle.BackColor = Color.White;
		}

		// Token: 0x06001132 RID: 4402 RVA: 0x0014C410 File Offset: 0x0014A810
		public void MostrarPRoductos1()
		{
			SqlQuery sqlQuery = new SqlQuery();
			string text = "select a.idproducto ,b.descripcion, a.precio , a.preciosinimpuestos , a.impuesto1 from productosdetalle A \r\n                    Inner join productos B on b.idproducto = a.idproducto order by a.idproducto asc";
			SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery.execReader(text);
			bool hasRows = sqlDataReader.HasRows;
			if (hasRows)
			{
				while (sqlDataReader.Read())
				{
					string text2 = Conversions.ToString(sqlDataReader[0]);
					string text3 = Conversions.ToString(sqlDataReader[1]);
					double num = Conversions.ToDouble(sqlDataReader[2]);
					double num2 = Conversions.ToDouble(sqlDataReader[3]);
					string text4 = Conversions.ToString(sqlDataReader[4]);
					this.dgvProdNuevos.Rows.Add(new object[]
					{
						text2,
						text3,
						num.ToString("N2"),
						num2.ToString("N2"),
						text4
					});
				}
			}
			sqlDataReader.Close();
			this.dgvProdNuevos.ClearSelection();
		}

		// Token: 0x06001133 RID: 4403 RVA: 0x0014C4F8 File Offset: 0x0014A8F8
		public void MostrarPRoductosBuscar1()
		{
			SqlQuery sqlQuery = new SqlQuery();
			string text = "select a.idproducto ,b.descripcion, a.precio , a.preciosinimpuestos , a.impuesto1 from productosdetalle A \r\n                    Inner join productos B on b.idproducto = a.idproducto where b.Descripcion Like '%" + this.txtBuscarProdNuevo.Text + "%' order by a.idproducto asc";
			SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery.execReader(text);
			this.iniciaGridNuevoProducto();
			bool hasRows = sqlDataReader.HasRows;
			if (hasRows)
			{
				while (sqlDataReader.Read())
				{
					string text2 = Conversions.ToString(sqlDataReader[0]);
					string text3 = Conversions.ToString(sqlDataReader[1]);
					double num = Conversions.ToDouble(sqlDataReader[2]);
					double num2 = Conversions.ToDouble(sqlDataReader[3]);
					string text4 = Conversions.ToString(sqlDataReader[4]);
					this.dgvProdNuevos.Rows.Add(new object[]
					{
						text2,
						text3,
						num.ToString("N2"),
						num2.ToString("N2"),
						text4
					});
				}
			}
			sqlDataReader.Close();
			this.dgvProdNuevos.ClearSelection();
		}

		// Token: 0x06001134 RID: 4404 RVA: 0x0000AD12 File Offset: 0x00009112
		private void txtBuscarProdNuevo_TextChanged(object sender, EventArgs e)
		{
			this.MostrarPRoductosBuscar1();
		}

		// Token: 0x06001135 RID: 4405 RVA: 0x000020A9 File Offset: 0x000004A9
		private void dgvProdNuevos_CellClick(object sender, DataGridViewCellEventArgs e)
		{
		}

		// Token: 0x06001136 RID: 4406 RVA: 0x000020A9 File Offset: 0x000004A9
		private void PictureBox6_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06001137 RID: 4407 RVA: 0x000020A9 File Offset: 0x000004A9
		private void dgvProdNuevos_CellContentClick(object sender, DataGridViewCellEventArgs e)
		{
		}

		// Token: 0x06001138 RID: 4408 RVA: 0x0000AD1C File Offset: 0x0000911C
		private void PictureBox5_Click_1(object sender, EventArgs e)
		{
			this.PanelAsignarProducto.Visible = false;
			this.dgvNotas.Enabled = true;
			this.PanelAplicar.Visible = false;
			this.txtBuscarProdNuevo.Clear();
		}

		// Token: 0x06001139 RID: 4409 RVA: 0x000020A9 File Offset: 0x000004A9
		private void Panel1_Paint(object sender, PaintEventArgs e)
		{
		}

		// Token: 0x0600113A RID: 4410 RVA: 0x0000AD52 File Offset: 0x00009152
		private void PictureBox7_Click(object sender, EventArgs e)
		{
			this.PanelCheqdetalle.Visible = false;
			this.DataGridCheques.Enabled = true;
		}

		// Token: 0x0600113B RID: 4411 RVA: 0x000020A9 File Offset: 0x000004A9
		private void PictureBox4_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x0600113C RID: 4412 RVA: 0x0000AD6F File Offset: 0x0000916F
		private void PictureBox8_Click(object sender, EventArgs e)
		{
			this.Panelvercortes.Visible = false;
		}

		// Token: 0x0600113D RID: 4413 RVA: 0x0014C5FC File Offset: 0x0014A9FC
		private void btnVistaPrevia_Click(object sender, EventArgs e)
		{
			this.progBar.Value = 0;
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			SqlQuery sqlQuery = new SqlQuery();
			bool flag = Operators.CompareString(this.lblTipoArchivo.Text, "ARCHIVO REAL", false) == 0;
			if (flag)
			{
				string text = "DELETE FROM FF";
				sqlQuery_Conn.execQuery_conn(text);
				text = "DELETE FROM F";
				sqlQuery_Conn.execQuery_conn(text);
				this.btnCorteZ.Enabled = true;
				string text2 = Conversions.ToDate(this.dateFechaIni.Text + " " + this.dateHoraIni.Text).ToString(Tools.strFormatoFechaLargo);
				string text3 = Conversions.ToDate(this.dateFechaFin.Text + " " + this.dateHoraFin.Text).ToString(Tools.strFormatoFechaLargo);
				text = string.Concat(new string[] { "select * from I where b >= '", text2, "' and c <='", text3, "'" });
				SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
				bool flag2 = !sqlDataReader.HasRows;
				if (flag2)
				{
					this.progBar.Value = 20;
					frmWaitMsg frmWaitMsg = new frmWaitMsg();
					frmWaitMsg.Show();
					Application.DoEvents();
					this.habilitaControles(false);
					this.RecargarsDatos();
					this.habilitaControles(true);
					this.dgvNotas.Enabled = true;
					frmWaitMsg.Hide();
					this.progBar.Value = 100;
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
						bool flag3 = Operators.ConditionalCompareObjectEqual(obj4, MsgBoxResult.Yes, false);
						if (flag3)
						{
							frmWaitMsg frmWaitMsg2 = new frmWaitMsg();
							frmWaitMsg2.Show();
							Application.DoEvents();
							this.progBar.Value = 20;
							this.habilitaControles(false);
							this.RecargarsDatos();
							this.habilitaControles(true);
							this.dgvNotas.Enabled = true;
							frmWaitMsg2.Hide();
							this.progBar.Value = 100;
						}
						else
						{
							bool flag4 = Operators.ConditionalCompareObjectEqual(obj4, MsgBoxResult.No, false);
							if (flag4)
							{
							}
						}
						sqlDataReader.Close();
					}
				}
			}
			bool flag5 = Operators.CompareString(this.lblTipoArchivo.Text, "ARCHIVO FISCAL", false) == 0;
			if (flag5)
			{
				string text4 = Conversions.ToDate(this.dateFechaIni.Text + " " + this.dateHoraIni.Text).ToString(Tools.strFormatoFechaLargo);
				string text5 = Conversions.ToDate(this.dateFechaFin.Text + " " + this.dateHoraFin.Text).ToString(Tools.strFormatoFechaLargo);
				string text = string.Concat(new string[] { "SELECT * FROM Turnosf WHERE apertura >= '", text4, "' and cierre <='", text5, "' and procesadoweb='1' " });
				SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery.execReader(text);
				bool flag6 = !sqlDataReader.HasRows;
				if (flag6)
				{
					this.RecargarVentasFiscales();
					this.habilitaControles(false);
					this.RecargarsDatos();
					this.habilitaControles(true);
					this.dgvNotas.Enabled = true;
					this.progBar.Value = 0;
					this.SacandoDiferencias();
				}
				else
				{
					bool hasRows2 = sqlDataReader.HasRows;
					if (hasRows2)
					{
						Tools.ToolsStrFechaIni = text4;
						Tools.ToolsStrFechaFin = text5;
						MyProject.Forms.frmAlertaVentasFiscales.ShowDialog();
						bool flag7 = Tools.AceptaCierraVentasFiscales == 1;
						if (flag7)
						{
							this.habilitaControles(false);
							this.RecargarsDatos();
							this.habilitaControles(true);
							this.dgvNotas.Enabled = true;
							this.progBar.Value = 0;
							this.SacandoDiferencias();
							Tools.AceptaCierraVentasFiscales = 0;
						}
						else
						{
							sqlDataReader.Close();
							bool flag8 = Tools.AceptaCierraVentasFiscales == 0;
							if (flag8)
							{
							}
						}
					}
				}
			}
		}

		// Token: 0x0600113E RID: 4414 RVA: 0x0014CA18 File Offset: 0x0014AE18
		public void RecargarsDatos()
		{
			string text = Conversions.ToDate(this.dateFechaIni.Text + " " + this.dateHoraIni.Text).ToString(Tools.strFormatoFechaLargo);
			string text2 = Conversions.ToDate(this.dateFechaFin.Text + " " + this.dateHoraFin.Text).ToString(Tools.strFormatoFechaLargo);
			SqlQuery sqlQuery = new SqlQuery();
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			string text3 = "";
			frmWaitMsg frmWaitMsg = new frmWaitMsg();
			string text4 = "Delete from F";
			sqlQuery_Conn.execQuery_conn(text4);
			text4 = "Delete from FF";
			sqlQuery_Conn.execQuery_conn(text4);
			try
			{
				try
				{
					foreach (object obj in ((IEnumerable)this.dgvNotas.Rows))
					{
						DataGridViewRow dataGridViewRow = (DataGridViewRow)obj;
						bool flag = Operators.ConditionalCompareObjectNotEqual(dataGridViewRow.Cells["ID Producto."].Value, "", false);
						if (flag)
						{
							text3 += "'";
							text3 = Conversions.ToString(Operators.AddObject(text3, dataGridViewRow.Cells["ID Producto"].Value));
							text3 += "'";
							text3 += ",";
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
				text3 = text3.Remove(checked(text3.Length - 1), 1);
			}
			catch (Exception ex)
			{
				Interaction.MsgBox("Asigna almenos 1 Producto para sustituir,intenta nuevamente!", MsgBoxStyle.OkOnly, null);
				return;
			}
			this.PanelChequesproductos.Visible = true;
			int num = 0;
			int num2 = 0;
			string text5 = this.cmbxSerie.Text;
			bool flag2 = Operators.CompareString(this.lblTipoArchivo.Text, "ARCHIVO REAL", false) == 0;
			bool flag7 = default(bool);
			if (flag2)
			{
				bool flag3 = Operators.CompareString(text5, "Todas", false) == 0;
				SqlDataReader sqlDataReader;
				bool hasRows9;
				checked
				{
					if (flag3)
					{
						text4 = string.Concat(new string[]
						{
							"Select folio,numcheque ,fecha, Descuento , total , efectivo,tarjeta,vales,otros,propina,totalarticulos,facturado,seriefolio,mesa,cancelado, folionotadeconsumo from cheques where folio In ( Select foliodet from cheqdet where idproducto in  (",
							text3,
							")) and \r\n                    idturno in (\r\n                    SELECT idturno FROM turnos \r\n                    WHERE turnos.apertura BETWEEN '",
							text,
							"' AND '",
							text2,
							"' AND \r\n                    cierre is not null and idempresa='",
							Tools.id_Empresa,
							"')\r\n                    and idempresa='",
							Tools.id_Empresa,
							"' and cancelado='0' and total > '0' order by seriefolio,numcheque "
						});
						sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
						this.iniciaGridChequesProducto();
						bool hasRows = sqlDataReader.HasRows;
						if (hasRows)
						{
							frmWaitMsg.Show();
							Application.DoEvents();
							while (sqlDataReader.Read())
							{
								string text6 = Conversions.ToString(sqlDataReader[0]);
								int num3 = Conversions.ToInteger(sqlDataReader[1]);
								DateTime dateTime = Conversions.ToDate(sqlDataReader[2]);
								string text7 = Conversions.ToString(sqlDataReader[3]);
								double num4 = Conversions.ToDouble(sqlDataReader[4]);
								double num5 = Conversions.ToDouble(sqlDataReader[5]);
								double num6 = Conversions.ToDouble(sqlDataReader[6]);
								double num7 = Conversions.ToDouble(sqlDataReader[7]);
								double num8 = Conversions.ToDouble(sqlDataReader[8]);
								double num9 = Conversions.ToDouble(sqlDataReader[9]);
								string text8 = Conversions.ToString(sqlDataReader[10]);
								string text9 = Conversions.ToString(sqlDataReader[12]);
								bool flag4 = Operators.ConditionalCompareObjectEqual(sqlDataReader[14], true, false);
								string text10;
								if (flag4)
								{
									text10 = "Si";
								}
								else
								{
									text10 = "No";
								}
								bool flag5 = Operators.ConditionalCompareObjectEqual(sqlDataReader[11], true, false);
								string text11;
								if (flag5)
								{
									text11 = "Si";
								}
								else
								{
									text11 = "No";
								}
								string text12 = Conversions.ToString(sqlDataReader[13]);
								string text13 = Conversions.ToString(sqlDataReader[15]);
								bool flag6 = this.chkTarjCred.Checked & (num6 > 0.0);
								if (flag6)
								{
									flag7 = true;
								}
								bool flag8 = this.chkVales.Checked & (num7 > 0.0);
								if (flag8)
								{
									flag7 = true;
								}
								bool flag9 = this.chkOtros.Checked & (num8 > 0.0);
								if (flag9)
								{
									flag7 = true;
								}
								bool flag10 = this.chkEfectivo.Checked & (num5 > 0.0);
								if (flag10)
								{
									flag7 = true;
								}
								bool flag11 = this.chkFacturada.Checked & (Operators.CompareString(text11, "Si", false) == 0);
								if (flag11)
								{
									flag7 = true;
								}
								bool flag12 = this.chkNotaConsumo.Checked & (Operators.CompareString(text13, "0", false) != 0);
								if (flag12)
								{
									flag7 = true;
								}
								bool flag13 = !this.chkTarjCred.Checked & (num6 > 0.0);
								if (flag13)
								{
									flag7 = false;
								}
								bool flag14 = !this.chkVales.Checked & (num7 > 0.0);
								if (flag14)
								{
									flag7 = false;
								}
								bool flag15 = !this.chkOtros.Checked & (num8 > 0.0);
								if (flag15)
								{
									flag7 = false;
								}
								bool flag16 = !this.chkEfectivo.Checked & (num5 > 0.0);
								if (flag16)
								{
									flag7 = false;
								}
								bool flag17 = !this.chkFacturada.Checked & (Operators.CompareString(text11, "Si", false) == 0);
								if (flag17)
								{
									flag7 = false;
								}
								bool flag18 = !this.chkNotaConsumo.Checked & (Operators.CompareString(text13, "0", false) != 0);
								if (flag18)
								{
									flag7 = false;
								}
								bool flag19 = this.CheckBoxCuentasCanceladas.Checked & (Operators.CompareString(text10, "Si", false) == 0);
								if (flag19)
								{
									flag7 = true;
								}
								bool flag20 = !this.CheckBoxCuentasCanceladas.Checked & (Operators.CompareString(text10, "Si", false) == 0);
								if (flag20)
								{
									flag7 = false;
								}
								this.DataGridCheques.Rows.Add(new object[]
								{
									text6,
									text9.ToString(),
									num3,
									text13,
									text12,
									dateTime.ToString(),
									text7,
									text11,
									num4.ToString("N2"),
									"0",
									"0",
									num5.ToString("N2"),
									num6.ToString("N2"),
									num7.ToString("N2"),
									num8.ToString("N2"),
									num9.ToString("N2"),
									"",
									flag7
								});
								num++;
							}
							this.DataGridCheques.RowsDefaultCellStyle.ForeColor = Color.Black;
							this.DataGridCheques.DefaultCellStyle.BackColor = Color.White;
						}
					}
					bool flag21 = Operators.CompareString(text5, "Todas", false) != 0;
					if (flag21)
					{
						text4 = string.Concat(new string[]
						{
							"Select folio,numcheque ,fecha, Descuento , total , efectivo,tarjeta,vales,otros,propina,totalarticulos,facturado,seriefolio,mesa,cancelado,folionotadeconsumo from cheques where folio In ( Select foliodet from cheqdet where idproducto in  (",
							text3,
							")) and \r\n                    idturno in (\r\n                    SELECT idturno FROM turnos \r\n                    WHERE turnos.apertura BETWEEN '",
							text,
							"' AND '",
							text2,
							"' AND \r\n                    cierre is not null and idempresa='",
							Tools.id_Empresa,
							"')\r\n                     And idempresa ='",
							Tools.id_Empresa,
							"' and seriefolio = '",
							text5,
							"' and cancelado='0' and total > '0'  order by seriefolio,numcheque"
						});
						sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
						this.iniciaGridChequesProducto();
						bool hasRows2 = sqlDataReader.HasRows;
						if (hasRows2)
						{
							frmWaitMsg.Show();
							Application.DoEvents();
							while (sqlDataReader.Read())
							{
								string text6 = Conversions.ToString(sqlDataReader[0]);
								int num3 = Conversions.ToInteger(sqlDataReader[1]);
								DateTime dateTime = Conversions.ToDate(sqlDataReader[2]);
								string text7 = Conversions.ToString(sqlDataReader[3]);
								double num4 = Conversions.ToDouble(sqlDataReader[4]);
								double num5 = Conversions.ToDouble(sqlDataReader[5]);
								double num6 = Conversions.ToDouble(sqlDataReader[6]);
								double num7 = Conversions.ToDouble(sqlDataReader[7]);
								double num8 = Conversions.ToDouble(sqlDataReader[8]);
								double num9 = Conversions.ToDouble(sqlDataReader[9]);
								string text8 = Conversions.ToString(sqlDataReader[10]);
								string text9 = Conversions.ToString(sqlDataReader[12]);
								bool flag22 = Operators.ConditionalCompareObjectEqual(sqlDataReader[14], true, false);
								string text10;
								if (flag22)
								{
									text10 = "Si";
								}
								else
								{
									text10 = "No";
								}
								bool flag23 = Operators.ConditionalCompareObjectEqual(sqlDataReader[11], true, false);
								string text11;
								if (flag23)
								{
									text11 = "Si";
								}
								else
								{
									text11 = "No";
								}
								string text12 = Conversions.ToString(sqlDataReader[13]);
								string text13 = Conversions.ToString(sqlDataReader[15]);
								bool flag24 = this.chkTarjCred.Checked & (num6 > 0.0);
								if (flag24)
								{
									flag7 = true;
								}
								bool flag25 = this.chkVales.Checked & (num7 > 0.0);
								if (flag25)
								{
									flag7 = true;
								}
								bool flag26 = this.chkOtros.Checked & (num8 > 0.0);
								if (flag26)
								{
									flag7 = true;
								}
								bool flag27 = this.chkEfectivo.Checked & (num5 > 0.0);
								if (flag27)
								{
									flag7 = true;
								}
								bool flag28 = this.chkFacturada.Checked & (Operators.CompareString(text11, "Si", false) == 0);
								if (flag28)
								{
									flag7 = true;
								}
								bool flag29 = this.chkNotaConsumo.Checked & (Operators.CompareString(text13, "0", false) != 0);
								if (flag29)
								{
									flag7 = true;
								}
								bool flag30 = !this.chkTarjCred.Checked & (num6 > 0.0);
								if (flag30)
								{
									flag7 = false;
								}
								bool flag31 = !this.chkVales.Checked & (num7 > 0.0);
								if (flag31)
								{
									flag7 = false;
								}
								bool flag32 = !this.chkOtros.Checked & (num8 > 0.0);
								if (flag32)
								{
									flag7 = false;
								}
								bool flag33 = !this.chkEfectivo.Checked & (num5 > 0.0);
								if (flag33)
								{
									flag7 = false;
								}
								bool flag34 = !this.chkFacturada.Checked & (Operators.CompareString(text11, "Si", false) == 0);
								if (flag34)
								{
									flag7 = false;
								}
								bool flag35 = !this.chkNotaConsumo.Checked & (Operators.CompareString(text13, "0", false) != 0);
								if (flag35)
								{
									flag7 = false;
								}
								bool flag36 = this.CheckBoxCuentasCanceladas.Checked & (Operators.CompareString(text10, "Si", false) == 0);
								if (flag36)
								{
									flag7 = true;
								}
								bool flag37 = !this.CheckBoxCuentasCanceladas.Checked & (Operators.CompareString(text10, "Si", false) == 0);
								if (flag37)
								{
									flag7 = false;
								}
								this.DataGridCheques.Rows.Add(new object[]
								{
									text6,
									text9.ToString(),
									num3,
									text13,
									text12,
									dateTime.ToString(),
									text7,
									text11,
									num4.ToString("N2"),
									"0",
									"0",
									num5.ToString("N2"),
									num6.ToString("N2"),
									num7.ToString("N2"),
									num8.ToString("N2"),
									num9.ToString("N2"),
									"",
									flag7
								});
								num++;
							}
							this.DataGridCheques.RowsDefaultCellStyle.ForeColor = Color.Black;
							this.DataGridCheques.DefaultCellStyle.BackColor = Color.White;
						}
					}
					int num10 = 900;
					int num11 = 0;
					try
					{
						foreach (object obj2 in ((IEnumerable)this.DataGridCheques.Rows))
						{
							DataGridViewRow dataGridViewRow2 = (DataGridViewRow)obj2;
							bool flag38 = Operators.ConditionalCompareObjectEqual(dataGridViewRow2.Cells["Modificar"].Value, true, false);
							if (flag38)
							{
								dataGridViewRow2.DefaultCellStyle.BackColor = Color.Red;
								dataGridViewRow2.DefaultCellStyle.Font = new Font("Microsoft Sans Serif", 8f, FontStyle.Bold);
								string text14 = Conversions.ToString(dataGridViewRow2.Cells["id_folio"].Value);
								num2++;
								text4 = "Select Foliodet from Cheqdet where foliodet ='" + text14 + "' and cantidad > '1'";
								sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
								bool hasRows3 = sqlDataReader.HasRows;
								if (hasRows3)
								{
									text4 = string.Concat(new string[]
									{
										"Insert Into ",
										Tools.BaseDatos_Modulo,
										".dbo.FF ( a,\r\n                                b,\r\n                                c,\r\n                                d,\r\n                                e,\r\n                                f,\r\n                                g,\r\n                                h,\r\n                                i,\r\n                                j,\r\n                                k,\r\n                                l,\r\n                                m,\r\n                                n,\r\n                                o,\r\n                                p,\r\n                                q,\r\n                                r,\r\n                                s,\r\n                                t,\r\n                                u,\r\n                                w,\r\n                                x,\r\n                                y,\r\n                                z,\r\n                                aa,\r\n                                bb,\r\n                                cc,\r\n                                dd,\r\n                                ee,\r\n                                ff,\r\n                                gg,\r\n                                hh,\r\n                                ii,\r\n                                jj,\r\n                                kk,\r\n                                ll,\r\n                                mm,\r\n                                nn,\r\n                                oo,\r\n                                pp,\r\n                                qq,\r\n                                rr,\r\n                                ss,\r\n                                tt,\r\n                                uu,\r\n                                ww,\r\n                                xx,\r\n                                yy,\r\n                                zz)\r\n\r\n\r\n\r\n                select foliodet , movimiento , comanda ,cantidad, idproducto , precio , descuento ,  impuesto1 , impuesto2 , impuesto3 , preciosinimpuestos , tiempo , hora ,\r\n                modificador , mitad ,comentario , idestacion , usuariodescuento , comentariodescuento , idtipodescuento , Isnull(horaproduccion,'') as horaproduccion , idproductocompuesto , \r\n                productocompuestoprincipal , preciocatalogo , marcar , idmeseroproducto , ISNULL(prioridadproduccion,'') as prioridadproduccion , estatuspatin , idcortesia , numerotarjeta ,\r\n                estadomonitor , ISNULL(llavemovto,'') as llavemovto , ISNULL(horameserofinalizado,'')  as horameserofinalizado , ISNULL(meserofinalizado,'') as meserofinalizado , sistema_envio ,\r\n                ISNULL(idturno_cierre,'') , ISNULL(procesado,'0') , promovolumen , iddispositivo , productsyncidsr , subtotalsrx , totalsrx , idmovtobillar, ISNULL(idlistaprecio,'') as idlistaprecio , \r\n                ISNULL(tipocambio,'') as tipocambio , impuestoimporte3 , estrateca_DiscountCode , estrateca_DiscountID , estrateca_DiscountAmount , ISNULL(saledetailid,0) as saledetailid\r\n                from cheqdet where foliodet = '",
										text14,
										"'"
									});
									sqlQuery.execQuery(text4);
								}
								sqlDataReader.Close();
								text4 = "select foliodet , movimiento , comanda ,cantidad, idproducto , precio , descuento ,  impuesto1 , impuesto2 , impuesto3 , preciosinimpuestos , tiempo , hora ,\r\n                modificador , mitad ,comentario , idestacion , usuariodescuento , comentariodescuento , idtipodescuento , Isnull(horaproduccion,'') as horaproduccion , idproductocompuesto , \r\n                productocompuestoprincipal , preciocatalogo , marcar , idmeseroproducto , ISNULL(prioridadproduccion,'') as prioridadproduccion , estatuspatin , idcortesia , numerotarjeta ,\r\n                estadomonitor , ISNULL(llavemovto,'') as llavemovto , ISNULL(horameserofinalizado,'')  as horameserofinalizado , ISNULL(meserofinalizado,'') as meserofinalizado , sistema_envio ,\r\n                ISNULL(idturno_cierre,'') , ISNULL(procesado,'0') , promovolumen , iddispositivo , productsyncidsr , subtotalsrx , totalsrx , idmovtobillar, ISNULL(idlistaprecio,'') as idlistaprecio , \r\n                ISNULL(tipocambio,'') as tipocambio , impuestoimporte3 , estrateca_DiscountCode , estrateca_DiscountID , estrateca_DiscountAmount , ISNULL(saledetailid,0) as saledetailid\r\n                from cheqdet where foliodet = '" + text14 + "' and cantidad > 1 ";
								sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
								bool hasRows4 = sqlDataReader.HasRows;
								if (hasRows4)
								{
									while (sqlDataReader.Read())
									{
										int num12 = Conversions.ToInteger(sqlDataReader[3]);
										string text15 = Conversions.ToString(sqlDataReader[2]);
										string text16 = Conversions.ToString(sqlDataReader[4]);
										double num13 = Conversions.ToDouble(sqlDataReader[5]);
										double num14 = Conversions.ToDouble(sqlDataReader[6]);
										double num15 = Conversions.ToDouble(sqlDataReader[7]);
										double num16 = Conversions.ToDouble(sqlDataReader[8]);
										double num17 = Conversions.ToDouble(sqlDataReader[9]);
										double num18 = Conversions.ToDouble(sqlDataReader[10]);
										string text17 = Conversions.ToString(sqlDataReader[11]);
										DateTime dateTime2 = Conversions.ToDate(sqlDataReader[12]);
										string text18 = Conversions.ToString(sqlDataReader[13]);
										string text19 = Conversions.ToString(sqlDataReader[14]);
										string text20 = Conversions.ToString(sqlDataReader[15]);
										string text21 = Conversions.ToString(sqlDataReader[16]);
										string text22 = Conversions.ToString(sqlDataReader[17]);
										string text23 = Conversions.ToString(sqlDataReader[18]);
										string text24 = Conversions.ToString(sqlDataReader[19]);
										DateTime dateTime3 = Conversions.ToDate(sqlDataReader[20]);
										string text25 = Conversions.ToString(sqlDataReader[21]);
										string text26 = Conversions.ToString(sqlDataReader[22]);
										double num19 = Conversions.ToDouble(sqlDataReader[23]);
										string text27 = Conversions.ToString(sqlDataReader[24]);
										string text28 = Conversions.ToString(sqlDataReader[25]);
										string text29 = Conversions.ToString(sqlDataReader[26]);
										string text30 = Conversions.ToString(sqlDataReader[27]);
										string text31 = Conversions.ToString(sqlDataReader[28]);
										string text32 = Conversions.ToString(sqlDataReader[29]);
										string text33 = Conversions.ToString(sqlDataReader[30]);
										string text34 = Conversions.ToString(sqlDataReader[31]);
										string text35 = Conversions.ToString(sqlDataReader[32]);
										string text36 = Conversions.ToString(sqlDataReader[33]);
										string text37 = Conversions.ToString(sqlDataReader[34]);
										string text38 = Conversions.ToString(sqlDataReader[35]);
										string text39 = Conversions.ToString(sqlDataReader[36]);
										string text40 = Conversions.ToString(sqlDataReader[37]);
										string text41 = Conversions.ToString(sqlDataReader[38]);
										string text42 = Conversions.ToString(sqlDataReader[39]);
										string text43 = Conversions.ToString(sqlDataReader[40]);
										string text44 = Conversions.ToString(sqlDataReader[41]);
										string text45 = Conversions.ToString(sqlDataReader[42]);
										string text46 = Conversions.ToString(sqlDataReader[43]);
										string text47 = Conversions.ToString(sqlDataReader[44]);
										double num20 = Conversions.ToDouble(sqlDataReader[45]);
										string text48 = Conversions.ToString(sqlDataReader[46]);
										string text49 = Conversions.ToString(sqlDataReader[47]);
										string text50 = Conversions.ToString(sqlDataReader[48]);
										string text51 = Conversions.ToString(sqlDataReader[49]);
										int num21 = num12;
										for (int i = 1; i <= num21; i++)
										{
											text4 = string.Concat(new string[]
											{
												"insert into cheqdet (\r\n                                Foliodet,\r\n                                movimiento,\r\n                                comanda,\r\n                                cantidad,\r\n                                idproducto,\r\n                                descuento,\r\n                                precio,\r\n                                impuesto1,\r\n                                impuesto2,\r\n                                impuesto3,\r\n                                preciosinimpuestos,\r\n                                tiempo,\r\n                                hora,\r\n                                modificador,\r\n                                mitad,\r\n                                comentario,\r\n                                idestacion,\r\n                                usuariodescuento,\r\n                                comentariodescuento,\r\n                                idtipodescuento,\r\n                                horaproduccion,\r\n                                idproductocompuesto,\r\n                                productocompuestoprincipal,\r\n                                preciocatalogo,\r\n                                marcar,\r\n                                idmeseroproducto,\r\n                                prioridadproduccion,\r\n                                estatuspatin,\r\n                                idcortesia,\r\n                                numerotarjeta,\r\n                                estadomonitor,\r\n                                llavemovto,\r\n                                horameserofinalizado,\r\n                                meserofinalizado,\r\n                                sistema_envio,\r\n                                idturno_cierre,\r\n                                procesado,\r\n                                promovolumen,\r\n                                iddispositivo,\r\n                                productsyncidsr,\r\n                                subtotalsrx,\r\n                                totalsrx,\r\n                                idmovtobillar,\r\n                                idlistaprecio,\r\n                                tipocambio,\r\n                                impuestoimporte3,\r\n                                estrateca_DiscountCode,\r\n                                estrateca_DiscountID,\r\n                                estrateca_DiscountAmount,\r\n                                saledetailid\r\n\r\n                               )\r\n\r\n\r\n                                Values(\r\n                                '",
												text14.ToString(),
												"',\r\n                                '",
												num10.ToString(),
												"',\r\n                                '',\r\n                                '1',\r\n                                '",
												text16.ToString(),
												"',\r\n                                '",
												num14.ToString(),
												"',\r\n                                '",
												num13.ToString("N2"),
												"',\r\n                                '",
												num15.ToString("N2"),
												"',\r\n                                '",
												num16.ToString("N2"),
												"',\r\n                                '",
												num17.ToString("N2"),
												"',\r\n                                '",
												num18.ToString("N2"),
												"',\r\n                                '",
												text17,
												"',\r\n                                '",
												dateTime2.ToString(Tools.strFormatoFechaLargo),
												"',\r\n                                '",
												text18.ToString(),
												"',\r\n                                '",
												text19.ToString(),
												"',\r\n                                '",
												text20.ToString(),
												"',\r\n                                '",
												text21.ToString(),
												"',\r\n                                '",
												text22,
												"',\r\n                                '",
												text23.ToString(),
												"',\r\n                                '",
												text24.ToString(),
												"',\r\n                                '",
												dateTime3.ToString(Tools.strFormatoFechaLargo),
												"',\r\n                                '",
												text25.ToString(),
												"',\r\n                                '",
												text26.ToString(),
												"',\r\n                                '",
												num19.ToString("N2"),
												"',\r\n                                '",
												text27.ToString(),
												"',\r\n                                '",
												text28.ToString(),
												"',\r\n                                '",
												text29.ToString(),
												"',\r\n                                ",
												text30.ToString(),
												",\r\n                                '",
												text31.ToString(),
												"',\r\n                                '",
												text32.ToString(),
												"',\r\n                                '",
												text33.ToString(),
												"',\r\n                                '",
												text34.ToString(),
												"',\r\n                                '",
												text35.ToString(),
												"',\r\n                                '",
												text36.ToString(),
												"',\r\n                                '",
												text37.ToString(),
												"',\r\n                                '",
												text38.ToString(),
												"',\r\n                                '",
												text39.ToString(),
												"',\r\n                                '",
												text40.ToString(),
												"',\r\n                                '",
												text41.ToString(),
												"',\r\n                                '",
												text42.ToString(),
												"',\r\n                                '",
												text43.ToString(),
												"',\r\n                                '",
												text44.ToString(),
												"',\r\n                                '",
												text45.ToString(),
												"',\r\n                                '",
												text46.ToString(),
												"',\r\n                                '",
												text47.ToString(),
												"',\r\n                                '",
												num20.ToString("N2"),
												"',                            \r\n                                '",
												text48.ToString(),
												"',\r\n                                '",
												text49.ToString(),
												"',\r\n                                '",
												text50,
												"',\r\n                                '",
												text51.ToString(),
												"')"
											});
											sqlQuery.execQuery(text4);
											num10++;
										}
										text4 = string.Concat(new string[]
										{
											"DELETE FROM CHEQDET WHERE Cantidad = '",
											num12.ToString(),
											"' and Foliodet = '",
											text14,
											"'"
										});
										sqlQuery.execQuery(text4);
										num10 = 900;
									}
									text4 = "SELECT foliodet , movimiento , hora , idproducto , precio from cheqdet WITH (NOLOCK) where foliodet ='" + text14 + "' order by movimiento asc";
									sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
									bool hasRows5 = sqlDataReader.HasRows;
									if (hasRows5)
									{
										while (sqlDataReader.Read())
										{
											string text52 = Conversions.ToString(sqlDataReader[1]);
											DateTime dateTime4 = Conversions.ToDate(sqlDataReader[2]);
											num11++;
											double num22 = Conversions.ToDouble(sqlDataReader[4]);
											string text53 = Conversions.ToString(sqlDataReader[3]);
											text4 = string.Concat(new string[]
											{
												"Set transaction isolation level read uncommitted\r\n\r\n                                                Update cheqdet set movimiento ='",
												num11.ToString(),
												"' where foliodet = '",
												text14,
												"' and movimiento= '",
												text52.ToString(),
												"' and idproducto='",
												text53.ToString(),
												"' and hora = '",
												dateTime4.ToString(Tools.strFormatoFechaLargo),
												"' and Precio='",
												num22.ToString("N2"),
												"'"
											});
											sqlQuery.execQuery(text4);
										}
										num11 = 0;
									}
								}
								sqlDataReader.Close();
								text4 = ("Select foliodet , movimiento , cantidad , idproducto , precio , impuesto1 , preciosinimpuestos , descuento from cheqdet where idproducto in  (" + text3 + ") and foliodet = " + text14) ?? "";
								sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
								bool hasRows6 = sqlDataReader.HasRows;
								unchecked
								{
									if (hasRows6)
									{
										while (sqlDataReader.Read())
										{
											string text54 = Conversions.ToString(sqlDataReader[0]);
											string text55 = Conversions.ToString(sqlDataReader[1]);
											string text56 = Conversions.ToString(sqlDataReader[2]);
											string text57 = Conversions.ToString(sqlDataReader[3]);
											double num23 = Conversions.ToDouble(sqlDataReader[4]);
											double num24 = Conversions.ToDouble(sqlDataReader[5]);
											double num25 = Conversions.ToDouble(sqlDataReader[6]);
											double num26 = Conversions.ToDouble(sqlDataReader[7]);
											double num27 = Conversions.ToDouble(text56) * num25 - Conversions.ToDouble(text56) * num25 / 100.0 * num26;
											double num28 = (Conversions.ToDouble(text56) * num25 - Conversions.ToDouble(text56) * num25 / 100.0 * num26) / 100.0 * num24;
											double num29 = num27 + num28;
											text4 = string.Concat(new string[]
											{
												"Insert into F (a,b,c,d,e,f,g,h,i,j) \r\n                                values ('",
												text54,
												"','",
												text55,
												"','",
												text56,
												"','",
												text57.ToString(),
												"','",
												num23.ToString("N2"),
												"','",
												num24.ToString("N2"),
												"','",
												num25.ToString("N2"),
												"' , '",
												num26.ToString("N2"),
												"' , '",
												num29.ToString("N2"),
												"' , '0')"
											});
											sqlQuery_Conn.execQuery_conn(text4);
										}
									}
									sqlDataReader.Close();
									text4 = ("Select count(cantidad) from cheqdet where idproducto In  (" + text3 + ") And foliodet = " + text14) ?? "";
									sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
									bool hasRows7 = sqlDataReader.HasRows;
									if (hasRows7)
									{
										sqlDataReader.Read();
										int num30 = Conversions.ToInteger(sqlDataReader[0]);
										dataGridViewRow2.Cells[9].Value = num30;
									}
									sqlDataReader.Close();
								}
							}
							else
							{
								bool flag39 = Operators.ConditionalCompareObjectEqual(dataGridViewRow2.Cells["Modificar"].Value, false, false);
								if (flag39)
								{
									string text58 = Conversions.ToString(dataGridViewRow2.Cells["id_folio"].Value);
									dataGridViewRow2.DefaultCellStyle.BackColor = Color.White;
									text4 = ("Select count(cantidad) from cheqdet where idproducto In  (" + text3 + ") And foliodet = " + text58) ?? "";
									sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
									bool hasRows8 = sqlDataReader.HasRows;
									if (hasRows8)
									{
										sqlDataReader.Read();
										string text59 = Conversions.ToString(sqlDataReader[0]);
										dataGridViewRow2.Cells[9].Value = text59;
									}
									sqlDataReader.Close();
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
					decimal num31 = 0m;
					try
					{
						foreach (object obj3 in ((IEnumerable)this.dgvNotas.Rows))
						{
							DataGridViewRow dataGridViewRow3 = (DataGridViewRow)obj3;
							bool flag40 = Operators.ConditionalCompareObjectNotEqual(dataGridViewRow3.Cells["ID Producto."].Value, "", false);
							if (flag40)
							{
								string text60 = Conversions.ToString(dataGridViewRow3.Cells["ID Producto"].Value);
								string text61 = Conversions.ToString(dataGridViewRow3.Cells["ID Producto."].Value);
								double num32 = Conversions.ToDouble(dataGridViewRow3.Cells["Precio a sustituir"].Value);
								double num33 = Conversions.ToDouble(dataGridViewRow3.Cells["Precio sin impuestos a sustitur"].Value);
								num31 = Conversions.ToDecimal(dataGridViewRow3.Cells["Cantidad"].Value);
								text4 = string.Concat(new string[]
								{
									"Update F set d = '",
									text61.ToString(),
									"' , e = '",
									num32.ToString("N2"),
									"'  , g = '",
									num33.ToString("N2"),
									"' , c = '",
									num31.ToString("0.0000"),
									"' WHERE \r\n                            d ='",
									text60.ToString(),
									"'"
								});
								sqlQuery_Conn.execQuery_conn(text4);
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
					text4 = "SELECT a , c  , e  , f , g , h , b   FROM F  order by a ASC";
					sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text4);
					hasRows9 = sqlDataReader.HasRows;
				}
				if (hasRows9)
				{
					while (sqlDataReader.Read())
					{
						string text62 = Conversions.ToString(sqlDataReader[0]);
						double num34 = Conversions.ToDouble(sqlDataReader[1]);
						double num35 = Conversions.ToDouble(sqlDataReader[2]);
						double num36 = Conversions.ToDouble(sqlDataReader[3]);
						double num37 = Conversions.ToDouble(sqlDataReader[4]);
						double num38 = Conversions.ToDouble(sqlDataReader[5]);
						string text63 = Conversions.ToString(sqlDataReader[6]);
						double num39 = num34 * num37 - num34 * num37 / 100.0 * num38;
						double num40 = (num34 * num37 - num34 * num37 / 100.0 * num38) / 100.0 * num36;
						double num41 = num39 + num40;
						text4 = string.Concat(new string[]
						{
							"UPDATE F SET i = '",
							Math.Round(num41).ToString("N2"),
							"' WHERE a = '",
							text62,
							"' AND b = '",
							text63,
							"'"
						});
						sqlQuery_Conn.execQuery_conn(text4);
					}
				}
				sqlDataReader.Close();
				double num42 = 0.0;
				double num43 = 0.0;
				double num44 = 0.0;
				double num45 = 0.0;
				try
				{
					foreach (object obj4 in ((IEnumerable)this.DataGridCheques.Rows))
					{
						DataGridViewRow dataGridViewRow4 = (DataGridViewRow)obj4;
						bool flag41 = Operators.ConditionalCompareObjectEqual(dataGridViewRow4.Cells["Modificar"].Value, true, false);
						if (flag41)
						{
							string text64 = Conversions.ToString(dataGridViewRow4.Cells["id_folio"].Value);
							double num46 = Conversions.ToDouble(dataGridViewRow4.Cells["Total Original"].Value);
							text4 = ("Select foliodet , cantidad , precio , impuesto1 , preciosinimpuestos , descuento , movimiento from cheqdet where idproducto In  (" + text3 + ") And foliodet =  " + text64) ?? "";
							sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
							bool hasRows10 = sqlDataReader.HasRows;
							if (hasRows10)
							{
								while (sqlDataReader.Read())
								{
									string text65 = Conversions.ToString(sqlDataReader[0]);
									double num47 = Conversions.ToDouble(sqlDataReader[1]);
									double num48 = Conversions.ToDouble(sqlDataReader[2]);
									double num49 = Conversions.ToDouble(sqlDataReader[3]);
									double num50 = Conversions.ToDouble(sqlDataReader[4]);
									double num51 = Conversions.ToDouble(sqlDataReader[5]);
									string text66 = Conversions.ToString(sqlDataReader[6]);
									num42 += num47 * num50 - num47 * num50 / 100.0 * num51;
									num43 += (num47 * num50 - num47 * num50 / 100.0 * num51) / 100.0 * num49;
								}
								num45 = num42 + num43;
								sqlDataReader.Close();
							}
							text4 = "Select  sum(i) from F where a = '" + text64 + "'";
							sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text4);
							bool hasRows11 = sqlDataReader.HasRows;
							if (hasRows11)
							{
								while (sqlDataReader.Read())
								{
									num44 = Conversions.ToDouble(sqlDataReader[0]);
								}
							}
							sqlDataReader.Close();
							dataGridViewRow4.Cells[10].Value = (num46 - num45 + num44).ToString("N2");
							num42 = 0.0;
							num43 = 0.0;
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
				try
				{
					foreach (object obj5 in ((IEnumerable)this.DataGridCheques.Rows))
					{
						DataGridViewRow dataGridViewRow5 = (DataGridViewRow)obj5;
						string text67 = Conversions.ToString(dataGridViewRow5.Cells["id_folio"].Value);
						bool flag42 = Operators.ConditionalCompareObjectEqual(dataGridViewRow5.Cells["Modificar"].Value, true, false);
						if (flag42)
						{
							dataGridViewRow5.Cells["Total con Descuento"].Selected = true;
							double num52 = Conversions.ToDouble(dataGridViewRow5.Cells["Descuento %"].Value);
							int i = this.DataGridCheques.CurrentRow.Index;
							double num53 = Conversions.ToDouble(dataGridViewRow5.Cells["Total con Descuento"].Value);
							double num54 = num53 - num53 / 100.0 * num52;
							this.DataGridCheques[10, i].Value = num54.ToString("N2");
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
				double num55 = default(double);
				double num56 = default(double);
				double num57 = default(double);
				double num58 = default(double);
				double num59 = default(double);
				double num60 = default(double);
				double num61 = default(double);
				double num62 = default(double);
				double num63 = default(double);
				double num64 = default(double);
				double num65 = default(double);
				double num66 = default(double);
				try
				{
					foreach (object obj6 in ((IEnumerable)this.DataGridCheques.Rows))
					{
						DataGridViewRow dataGridViewRow6 = (DataGridViewRow)obj6;
						bool flag43 = Operators.ConditionalCompareObjectEqual(dataGridViewRow6.Cells["Modificar"].Value, true, false);
						if (flag43)
						{
							dataGridViewRow6.DefaultCellStyle.BackColor = Color.Red;
							string text14 = Conversions.ToString(dataGridViewRow6.Cells["id_folio"].Value);
							dataGridViewRow6.DefaultCellStyle.Font = new Font("Microsoft Sans Serif", 8f, FontStyle.Bold);
							num55 += Conversions.ToDouble(dataGridViewRow6.Cells["Total Original"].Value);
							num56 += Conversions.ToDouble(dataGridViewRow6.Cells["Propina"].Value);
							bool flag44 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(dataGridViewRow6.Cells["Modificar"].Value, true, false), Operators.CompareObjectNotEqual(dataGridViewRow6.Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow6.Cells["Tarjeta"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow6.Cells["Otros"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow6.Cells["Vales"].Value, 0, false)));
							if (flag44)
							{
								num57 += Conversions.ToDouble(dataGridViewRow6.Cells["Efectivo"].Value);
								num58 += Conversions.ToDouble(dataGridViewRow6.Cells["Total con Descuento"].Value);
								text4 = "SELECT i from H";
								sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text4);
								bool flag45 = sqlDataReader.Read();
								if (flag45)
								{
									string text68 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
									text4 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text68.ToString() + "'";
									sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
									bool hasRows12 = sqlDataReader.HasRows;
									if (hasRows12)
									{
										while (sqlDataReader.Read())
										{
											string text69 = Conversions.ToString(sqlDataReader[0]);
											string text70 = Conversions.ToString(sqlDataReader[1]);
											bool flag46 = Conversions.ToDouble(text70) == 4.0;
											if (flag46)
											{
												num59 += Conversions.ToDouble(dataGridViewRow6.Cells["Total con Descuento"].Value);
											}
											bool flag47 = Conversions.ToDouble(text70) == 3.0;
											if (flag47)
											{
												num60 += Conversions.ToDouble(dataGridViewRow6.Cells["Total con Descuento"].Value);
											}
											bool flag48 = Conversions.ToDouble(text70) == 1.0;
											if (flag48)
											{
												num61 += Conversions.ToDouble(dataGridViewRow6.Cells["Total con Descuento"].Value);
											}
											bool flag49 = Conversions.ToDouble(text70) == 2.0;
											if (flag49)
											{
												num62 += Conversions.ToDouble(dataGridViewRow6.Cells["Total con Descuento"].Value);
											}
										}
									}
									else
									{
										num57 += 0.0;
										num58 += 0.0;
									}
								}
							}
							bool flag50 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(dataGridViewRow6.Cells["Modificar"].Value, true, false), Operators.CompareObjectEqual(dataGridViewRow6.Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectNotEqual(dataGridViewRow6.Cells["Tarjeta"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow6.Cells["Otros"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow6.Cells["Vales"].Value, 0, false)));
							if (flag50)
							{
								num58 += Conversions.ToDouble(dataGridViewRow6.Cells["Total con Descuento"].Value);
								num63 += Conversions.ToDouble(dataGridViewRow6.Cells["Tarjeta"].Value);
								text4 = "SELECT j from H";
								sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text4);
								bool flag51 = sqlDataReader.Read();
								if (flag51)
								{
									string text71 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
									text4 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text71.ToString() + "'";
									sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
									bool hasRows13 = sqlDataReader.HasRows;
									if (hasRows13)
									{
										while (sqlDataReader.Read())
										{
											string text69 = Conversions.ToString(sqlDataReader[0]);
											string text70 = Conversions.ToString(sqlDataReader[1]);
											bool flag52 = Conversions.ToDouble(text70) == 4.0;
											if (flag52)
											{
												num59 += Conversions.ToDouble(dataGridViewRow6.Cells["Total con Descuento"].Value);
											}
											bool flag53 = Conversions.ToDouble(text70) == 3.0;
											if (flag53)
											{
												num60 += Conversions.ToDouble(dataGridViewRow6.Cells["Total con Descuento"].Value);
											}
											bool flag54 = Conversions.ToDouble(text70) == 1.0;
											if (flag54)
											{
												num61 += Conversions.ToDouble(dataGridViewRow6.Cells["Total con Descuento"].Value);
											}
											bool flag55 = Conversions.ToDouble(text70) == 2.0;
											if (flag55)
											{
												num62 += Conversions.ToDouble(dataGridViewRow6.Cells["Total con Descuento"].Value);
											}
										}
									}
									else
									{
										num58 += 0.0;
										num63 += 0.0;
									}
								}
							}
							bool flag56 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(dataGridViewRow6.Cells["Modificar"].Value, true, false), Operators.CompareObjectEqual(dataGridViewRow6.Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow6.Cells["Tarjeta"].Value, 0, false)), Operators.CompareObjectNotEqual(dataGridViewRow6.Cells["Otros"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow6.Cells["Vales"].Value, 0, false)));
							if (flag56)
							{
								num58 += Conversions.ToDouble(dataGridViewRow6.Cells["Total con Descuento"].Value);
								num64 += Conversions.ToDouble(dataGridViewRow6.Cells["Otros"].Value);
								text4 = "SELECT l from H";
								sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text4);
								bool flag57 = sqlDataReader.Read();
								if (flag57)
								{
									string text72 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
									text4 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text72.ToString() + "'";
									sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
									bool hasRows14 = sqlDataReader.HasRows;
									if (hasRows14)
									{
										while (sqlDataReader.Read())
										{
											string text69 = Conversions.ToString(sqlDataReader[0]);
											string text70 = Conversions.ToString(sqlDataReader[1]);
											bool flag58 = Conversions.ToDouble(text70) == 4.0;
											if (flag58)
											{
												num59 += Conversions.ToDouble(dataGridViewRow6.Cells["Total con Descuento"].Value);
											}
											bool flag59 = Conversions.ToDouble(text70) == 3.0;
											if (flag59)
											{
												num60 += Conversions.ToDouble(dataGridViewRow6.Cells["Total con Descuento"].Value);
											}
											bool flag60 = Conversions.ToDouble(text70) == 1.0;
											if (flag60)
											{
												num61 += Conversions.ToDouble(dataGridViewRow6.Cells["Total con Descuento"].Value);
											}
											bool flag61 = Conversions.ToDouble(text70) == 2.0;
											if (flag61)
											{
												num62 += Conversions.ToDouble(dataGridViewRow6.Cells["Total con Descuento"].Value);
											}
										}
									}
									else
									{
										num58 += 0.0;
										num64 += 0.0;
									}
								}
							}
							bool flag62 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(dataGridViewRow6.Cells["Modificar"].Value, true, false), Operators.CompareObjectEqual(dataGridViewRow6.Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow6.Cells["Tarjeta"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow6.Cells["Otros"].Value, 0, false)), Operators.CompareObjectNotEqual(dataGridViewRow6.Cells["Vales"].Value, 0, false)));
							if (flag62)
							{
								num58 += Conversions.ToDouble(dataGridViewRow6.Cells["Total con Descuento"].Value);
								num65 += Conversions.ToDouble(dataGridViewRow6.Cells["Vales"].Value);
								text4 = "SELECT k from H";
								sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text4);
								bool flag63 = sqlDataReader.Read();
								if (flag63)
								{
									string text73 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
									text4 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text73.ToString() + "'";
									sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
									bool hasRows15 = sqlDataReader.HasRows;
									if (hasRows15)
									{
										while (sqlDataReader.Read())
										{
											string text69 = Conversions.ToString(sqlDataReader[0]);
											string text70 = Conversions.ToString(sqlDataReader[1]);
											bool flag64 = Conversions.ToDouble(text70) == 4.0;
											if (flag64)
											{
												num59 += Conversions.ToDouble(dataGridViewRow6.Cells["Total con Descuento"].Value);
											}
											bool flag65 = Conversions.ToDouble(text70) == 3.0;
											if (flag65)
											{
												num60 += Conversions.ToDouble(dataGridViewRow6.Cells["Total con Descuento"].Value);
											}
											bool flag66 = Conversions.ToDouble(text70) == 1.0;
											if (flag66)
											{
												num61 += Conversions.ToDouble(dataGridViewRow6.Cells["Total con Descuento"].Value);
											}
											bool flag67 = Conversions.ToDouble(text70) == 2.0;
											if (flag67)
											{
												num62 += Conversions.ToDouble(dataGridViewRow6.Cells["Total con Descuento"].Value);
											}
										}
									}
									else
									{
										num58 += 0.0;
										num65 += 0.0;
									}
								}
							}
							bool flag68 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(dataGridViewRow6.Cells["Modificar"].Value, true, false), Operators.CompareObjectNotEqual(dataGridViewRow6.Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectNotEqual(dataGridViewRow6.Cells["Tarjeta"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow6.Cells["Otros"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow6.Cells["Vales"].Value, 0, false)));
							if (flag68)
							{
								num58 += Conversions.ToDouble(dataGridViewRow6.Cells["Total con Descuento"].Value);
								num63 += Conversions.ToDouble(dataGridViewRow6.Cells["Tarjeta"].Value);
								num57 += Conversions.ToDouble(dataGridViewRow6.Cells["Efectivo"].Value);
								text4 = "SELECT m from H";
								sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text4);
								bool flag69 = sqlDataReader.Read();
								if (flag69)
								{
									string text74 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
									text4 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text74.ToString() + "'";
									sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
									bool hasRows16 = sqlDataReader.HasRows;
									if (hasRows16)
									{
										while (sqlDataReader.Read())
										{
											string text69 = Conversions.ToString(sqlDataReader[0]);
											string text70 = Conversions.ToString(sqlDataReader[1]);
											bool flag70 = Conversions.ToDouble(text70) == 4.0;
											if (flag70)
											{
												num59 += Conversions.ToDouble(dataGridViewRow6.Cells["Total con Descuento"].Value);
											}
											bool flag71 = Conversions.ToDouble(text70) == 3.0;
											if (flag71)
											{
												num60 += Conversions.ToDouble(dataGridViewRow6.Cells["Total con Descuento"].Value);
											}
											bool flag72 = Conversions.ToDouble(text70) == 1.0;
											if (flag72)
											{
												num61 += Conversions.ToDouble(dataGridViewRow6.Cells["Total con Descuento"].Value);
											}
											bool flag73 = Conversions.ToDouble(text70) == 2.0;
											if (flag73)
											{
												num62 += Conversions.ToDouble(dataGridViewRow6.Cells["Total con Descuento"].Value);
											}
										}
									}
									else
									{
										num58 += 0.0;
										num63 += 0.0;
										num57 += 0.0;
									}
								}
							}
							bool flag74 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(dataGridViewRow6.Cells["Modificar"].Value, true, false), Operators.CompareObjectNotEqual(dataGridViewRow6.Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow6.Cells["Tarjeta"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow6.Cells["Otros"].Value, 0, false)), Operators.CompareObjectNotEqual(dataGridViewRow6.Cells["Vales"].Value, 0, false)));
							if (flag74)
							{
								num58 += Conversions.ToDouble(dataGridViewRow6.Cells["Total con Descuento"].Value);
								num65 += Conversions.ToDouble(dataGridViewRow6.Cells["Vales"].Value);
								num57 += Conversions.ToDouble(dataGridViewRow6.Cells["Efectivo"].Value);
								text4 = "SELECT m from H";
								sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text4);
								bool flag75 = sqlDataReader.Read();
								if (flag75)
								{
									string text74 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
									text4 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text74.ToString() + "'";
									sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
									bool hasRows17 = sqlDataReader.HasRows;
									if (hasRows17)
									{
										while (sqlDataReader.Read())
										{
											string text69 = Conversions.ToString(sqlDataReader[0]);
											string text70 = Conversions.ToString(sqlDataReader[1]);
											bool flag76 = Conversions.ToDouble(text70) == 4.0;
											if (flag76)
											{
												num59 += Conversions.ToDouble(dataGridViewRow6.Cells["Total con Descuento"].Value);
											}
											bool flag77 = Conversions.ToDouble(text70) == 3.0;
											if (flag77)
											{
												num60 += Conversions.ToDouble(dataGridViewRow6.Cells["Total con Descuento"].Value);
											}
											bool flag78 = Conversions.ToDouble(text70) == 1.0;
											if (flag78)
											{
												num61 += Conversions.ToDouble(dataGridViewRow6.Cells["Total con Descuento"].Value);
											}
											bool flag79 = Conversions.ToDouble(text70) == 2.0;
											if (flag79)
											{
												num62 += Conversions.ToDouble(dataGridViewRow6.Cells["Total con Descuento"].Value);
											}
										}
									}
									else
									{
										num58 += 0.0;
										num65 += 0.0;
										num57 += 0.0;
									}
								}
							}
							bool flag80 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(dataGridViewRow6.Cells["Modificar"].Value, true, false), Operators.CompareObjectNotEqual(dataGridViewRow6.Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow6.Cells["Tarjeta"].Value, 0, false)), Operators.CompareObjectNotEqual(dataGridViewRow6.Cells["Otros"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow6.Cells["Vales"].Value, 0, false)));
							if (flag80)
							{
								num58 += Conversions.ToDouble(dataGridViewRow6.Cells["Total con Descuento"].Value);
								num64 += Conversions.ToDouble(dataGridViewRow6.Cells["Otros"].Value);
								num57 += Conversions.ToDouble(dataGridViewRow6.Cells["Efectivo"].Value);
								text4 = "SELECT m from H";
								sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text4);
								bool flag81 = sqlDataReader.Read();
								if (flag81)
								{
									string text74 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
									text4 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text74.ToString() + "'";
									sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
									bool hasRows18 = sqlDataReader.HasRows;
									if (hasRows18)
									{
										while (sqlDataReader.Read())
										{
											string text69 = Conversions.ToString(sqlDataReader[0]);
											string text70 = Conversions.ToString(sqlDataReader[1]);
											bool flag82 = Conversions.ToDouble(text70) == 4.0;
											if (flag82)
											{
												num59 += Conversions.ToDouble(dataGridViewRow6.Cells["Total con Descuento"].Value);
											}
											bool flag83 = Conversions.ToDouble(text70) == 3.0;
											if (flag83)
											{
												num60 += Conversions.ToDouble(dataGridViewRow6.Cells["Total con Descuento"].Value);
											}
											bool flag84 = Conversions.ToDouble(text70) == 1.0;
											if (flag84)
											{
												num61 += Conversions.ToDouble(dataGridViewRow6.Cells["Total con Descuento"].Value);
											}
											bool flag85 = Conversions.ToDouble(text70) == 2.0;
											if (flag85)
											{
												num62 += Conversions.ToDouble(dataGridViewRow6.Cells["Total con Descuento"].Value);
											}
										}
									}
									else
									{
										num58 += 0.0;
										num64 += 0.0;
										num57 += 0.0;
									}
								}
							}
							bool flag86 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(dataGridViewRow6.Cells["Modificar"].Value, true, false), Operators.CompareObjectEqual(dataGridViewRow6.Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectNotEqual(dataGridViewRow6.Cells["Tarjeta"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow6.Cells["Otros"].Value, 0, false)), Operators.CompareObjectNotEqual(dataGridViewRow6.Cells["Vales"].Value, 0, false)));
							if (flag86)
							{
								num58 += Conversions.ToDouble(dataGridViewRow6.Cells["Total con Descuento"].Value);
								num63 += Conversions.ToDouble(dataGridViewRow6.Cells["Tarjeta"].Value);
								num65 += Conversions.ToDouble(dataGridViewRow6.Cells["Vales"].Value);
								text4 = "SELECT m from H";
								sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text4);
								bool flag87 = sqlDataReader.Read();
								if (flag87)
								{
									string text74 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
									text4 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text74.ToString() + "'";
									sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
									bool hasRows19 = sqlDataReader.HasRows;
									if (hasRows19)
									{
										while (sqlDataReader.Read())
										{
											string text69 = Conversions.ToString(sqlDataReader[0]);
											string text70 = Conversions.ToString(sqlDataReader[1]);
											bool flag88 = Conversions.ToDouble(text70) == 4.0;
											if (flag88)
											{
												num59 += Conversions.ToDouble(dataGridViewRow6.Cells["Total con Descuento"].Value);
											}
											bool flag89 = Conversions.ToDouble(text70) == 3.0;
											if (flag89)
											{
												num60 += Conversions.ToDouble(dataGridViewRow6.Cells["Total con Descuento"].Value);
											}
											bool flag90 = Conversions.ToDouble(text70) == 1.0;
											if (flag90)
											{
												num61 += Conversions.ToDouble(dataGridViewRow6.Cells["Total con Descuento"].Value);
											}
											bool flag91 = Conversions.ToDouble(text70) == 2.0;
											if (flag91)
											{
												num62 += Conversions.ToDouble(dataGridViewRow6.Cells["Total con Descuento"].Value);
											}
										}
									}
									else
									{
										num58 += 0.0;
										num63 += 0.0;
										num64 += 0.0;
									}
								}
							}
							bool flag92 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(dataGridViewRow6.Cells["Modificar"].Value, true, false), Operators.CompareObjectEqual(dataGridViewRow6.Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectNotEqual(dataGridViewRow6.Cells["Tarjeta"].Value, 0, false)), Operators.CompareObjectNotEqual(dataGridViewRow6.Cells["Otros"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow6.Cells["Vales"].Value, 0, false)));
							if (flag92)
							{
								num58 += Conversions.ToDouble(dataGridViewRow6.Cells["Total con Descuento"].Value);
								num63 += Conversions.ToDouble(dataGridViewRow6.Cells["Tarjeta"].Value);
								num64 += Conversions.ToDouble(dataGridViewRow6.Cells["Otros"].Value);
								text4 = "SELECT m from H";
								sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text4);
								bool flag93 = sqlDataReader.Read();
								if (flag93)
								{
									string text74 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
									text4 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text74.ToString() + "'";
									sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
									bool hasRows20 = sqlDataReader.HasRows;
									if (hasRows20)
									{
										while (sqlDataReader.Read())
										{
											string text69 = Conversions.ToString(sqlDataReader[0]);
											string text70 = Conversions.ToString(sqlDataReader[1]);
											bool flag94 = Conversions.ToDouble(text70) == 4.0;
											if (flag94)
											{
												num59 += Conversions.ToDouble(dataGridViewRow6.Cells["Total con Descuento"].Value);
											}
											bool flag95 = Conversions.ToDouble(text70) == 3.0;
											if (flag95)
											{
												num60 += Conversions.ToDouble(dataGridViewRow6.Cells["Total con Descuento"].Value);
											}
											bool flag96 = Conversions.ToDouble(text70) == 1.0;
											if (flag96)
											{
												num61 += Conversions.ToDouble(dataGridViewRow6.Cells["Total con Descuento"].Value);
											}
											bool flag97 = Conversions.ToDouble(text70) == 2.0;
											if (flag97)
											{
												num62 += Conversions.ToDouble(dataGridViewRow6.Cells["Total con Descuento"].Value);
											}
										}
									}
									else
									{
										num58 += 0.0;
										num63 += 0.0;
										num64 += 0.0;
									}
								}
							}
							bool flag98 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(dataGridViewRow6.Cells["Modificar"].Value, true, false), Operators.CompareObjectEqual(dataGridViewRow6.Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow6.Cells["Tarjeta"].Value, 0, false)), Operators.CompareObjectNotEqual(dataGridViewRow6.Cells["Otros"].Value, 0, false)), Operators.CompareObjectNotEqual(dataGridViewRow6.Cells["Vales"].Value, 0, false)));
							if (flag98)
							{
								num58 += Conversions.ToDouble(dataGridViewRow6.Cells["Total con Descuento"].Value);
								num65 += Conversions.ToDouble(dataGridViewRow6.Cells["Vales"].Value);
								num64 += Conversions.ToDouble(dataGridViewRow6.Cells["Otros"].Value);
								text4 = "SELECT m from H";
								sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text4);
								bool flag99 = sqlDataReader.Read();
								if (flag99)
								{
									string text74 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
									text4 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text74.ToString() + "'";
									sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
									bool hasRows21 = sqlDataReader.HasRows;
									if (hasRows21)
									{
										while (sqlDataReader.Read())
										{
											string text69 = Conversions.ToString(sqlDataReader[0]);
											string text70 = Conversions.ToString(sqlDataReader[1]);
											bool flag100 = Conversions.ToDouble(text70) == 4.0;
											if (flag100)
											{
												num59 += Conversions.ToDouble(dataGridViewRow6.Cells["Total con Descuento"].Value);
											}
											bool flag101 = Conversions.ToDouble(text70) == 3.0;
											if (flag101)
											{
												num60 += Conversions.ToDouble(dataGridViewRow6.Cells["Total con Descuento"].Value);
											}
											bool flag102 = Conversions.ToDouble(text70) == 1.0;
											if (flag102)
											{
												num61 += Conversions.ToDouble(dataGridViewRow6.Cells["Total con Descuento"].Value);
											}
											bool flag103 = Conversions.ToDouble(text70) == 2.0;
											if (flag103)
											{
												num62 += Conversions.ToDouble(dataGridViewRow6.Cells["Total con Descuento"].Value);
											}
										}
									}
									else
									{
										num58 += 0.0;
										num65 += 0.0;
										num64 += 0.0;
									}
								}
							}
							bool flag104 = Operators.ConditionalCompareObjectEqual(dataGridViewRow6.Cells["Facturado"].Value, "Si", false);
							if (flag104)
							{
								num66 += Conversions.ToDouble(dataGridViewRow6.Cells["Total Original"].Value) - Conversions.ToDouble(dataGridViewRow6.Cells["Total con Descuento"].Value);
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
				bool flag105 = Operators.CompareString(text5, "Todas", false) == 0;
				double num67 = default(double);
				if (flag105)
				{
					text4 = string.Concat(new string[]
					{
						"select case when sum(Total) IS NULL then 0 else sum(Total) end from cheques where  idturno in (\r\n                    SELECT idturno FROM turnos \r\n                    WHERE turnos.apertura BETWEEN '",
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
					bool hasRows22 = sqlDataReader.HasRows;
					if (hasRows22)
					{
						while (sqlDataReader.Read())
						{
							num67 = Conversions.ToDouble(sqlDataReader[0]);
						}
						sqlDataReader.Close();
					}
				}
				bool flag106 = Operators.CompareString(text5, "Todas", false) != 0;
				if (flag106)
				{
					text4 = string.Concat(new string[]
					{
						"select case when sum(Total) IS NULL then 0 else sum(Total) end from cheques where  idturno in (\r\n                    SELECT idturno FROM turnos \r\n                    WHERE turnos.apertura BETWEEN '",
						text,
						"' AND '",
						text2,
						"' AND \r\n                    cierre is not null and idempresa='",
						Tools.id_Empresa,
						"')\r\n                    and idempresa='",
						Tools.id_Empresa,
						"' and seriefolio='",
						text5,
						"' and cancelado='0'"
					});
					sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
					bool hasRows23 = sqlDataReader.HasRows;
					if (hasRows23)
					{
						while (sqlDataReader.Read())
						{
							num67 = Conversions.ToDouble(sqlDataReader[0]);
						}
						sqlDataReader.Close();
					}
				}
				bool flag107 = Operators.CompareString(text5, "Todas", false) == 0;
				double num68 = default(double);
				if (flag107)
				{
					text4 = string.Concat(new string[]
					{
						"select case when sum(Efectivo) IS NULL then 0 else sum(Efectivo) end from cheques where  idturno in (\r\n                    SELECT idturno FROM turnos \r\n                    WHERE turnos.apertura BETWEEN '",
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
					bool hasRows24 = sqlDataReader.HasRows;
					if (hasRows24)
					{
						while (sqlDataReader.Read())
						{
							num68 = Conversions.ToDouble(sqlDataReader[0]);
						}
						sqlDataReader.Close();
					}
				}
				bool flag108 = Operators.CompareString(text5, "Todas", false) != 0;
				if (flag108)
				{
					text4 = string.Concat(new string[]
					{
						"select case when sum(Efectivo) IS NULL then 0 else sum(Efectivo) end from cheques where  idturno in (\r\n                    SELECT idturno FROM turnos \r\n                    WHERE turnos.apertura BETWEEN '",
						text,
						"' AND '",
						text2,
						"' AND \r\n                    cierre is not null and idempresa='",
						Tools.id_Empresa,
						"')\r\n                    and idempresa='",
						Tools.id_Empresa,
						"' and seriefolio='",
						text5,
						"' and cancelado='0'"
					});
					sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
					bool hasRows25 = sqlDataReader.HasRows;
					if (hasRows25)
					{
						while (sqlDataReader.Read())
						{
							num68 = Conversions.ToDouble(sqlDataReader[0]);
						}
						sqlDataReader.Close();
					}
				}
				bool flag109 = Operators.CompareString(text5, "Todas", false) == 0;
				double num69 = default(double);
				if (flag109)
				{
					text4 = string.Concat(new string[]
					{
						"select case when sum(Tarjeta) IS NULL then 0 else sum(Tarjeta) end from cheques where  idturno in (\r\n                    SELECT idturno FROM turnos \r\n                    WHERE turnos.apertura BETWEEN '",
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
					bool hasRows26 = sqlDataReader.HasRows;
					if (hasRows26)
					{
						while (sqlDataReader.Read())
						{
							num69 = Conversions.ToDouble(sqlDataReader[0]);
						}
						sqlDataReader.Close();
					}
				}
				bool flag110 = Operators.CompareString(text5, "Todas", false) != 0;
				if (flag110)
				{
					text4 = string.Concat(new string[]
					{
						"select case when sum(Tarjeta) IS NULL then 0 else sum(Tarjeta) end from cheques where  idturno in (\r\n                    SELECT idturno FROM turnos \r\n                    WHERE turnos.apertura BETWEEN '",
						text,
						"' AND '",
						text2,
						"' AND \r\n                    cierre is not null and idempresa='",
						Tools.id_Empresa,
						"')\r\n                    and idempresa='",
						Tools.id_Empresa,
						"' and seriefolio='",
						text5,
						"' and cancelado='0'"
					});
					sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
					bool hasRows27 = sqlDataReader.HasRows;
					if (hasRows27)
					{
						while (sqlDataReader.Read())
						{
							num69 = Conversions.ToDouble(sqlDataReader[0]);
						}
						sqlDataReader.Close();
					}
				}
				bool flag111 = Operators.CompareString(text5, "Todas", false) == 0;
				double num70 = default(double);
				if (flag111)
				{
					text4 = string.Concat(new string[]
					{
						"select case when sum(Vales) IS NULL then 0 else sum(Vales) end from cheques where  idturno in (\r\n                    SELECT idturno FROM turnos \r\n                    WHERE turnos.apertura BETWEEN '",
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
					bool hasRows28 = sqlDataReader.HasRows;
					if (hasRows28)
					{
						while (sqlDataReader.Read())
						{
							num70 = Conversions.ToDouble(sqlDataReader[0]);
						}
						sqlDataReader.Close();
					}
				}
				bool flag112 = Operators.CompareString(text5, "Todas", false) != 0;
				if (flag112)
				{
					text4 = string.Concat(new string[]
					{
						"select case when sum(Vales) IS NULL then 0 else sum(Vales) end from cheques where  idturno in (\r\n                    SELECT idturno FROM turnos \r\n                    WHERE turnos.apertura BETWEEN '",
						text,
						"' AND '",
						text2,
						"' AND \r\n                    cierre is not null and idempresa='",
						Tools.id_Empresa,
						"')\r\n                    and idempresa='",
						Tools.id_Empresa,
						"' and seriefolio='",
						text5,
						"' and cancelado='0'"
					});
					sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
					bool hasRows29 = sqlDataReader.HasRows;
					if (hasRows29)
					{
						while (sqlDataReader.Read())
						{
							num70 = Conversions.ToDouble(sqlDataReader[0]);
						}
						sqlDataReader.Close();
					}
				}
				bool flag113 = Operators.CompareString(text5, "Todas", false) == 0;
				double num71 = default(double);
				if (flag113)
				{
					text4 = string.Concat(new string[]
					{
						"select case when sum(Otros) IS NULL then 0 else sum(Otros) end from cheques where  idturno in (\r\n                    SELECT idturno FROM turnos \r\n                    WHERE turnos.apertura BETWEEN '",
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
					bool hasRows30 = sqlDataReader.HasRows;
					if (hasRows30)
					{
						while (sqlDataReader.Read())
						{
							num71 = Conversions.ToDouble(sqlDataReader[0]);
						}
						sqlDataReader.Close();
					}
				}
				bool flag114 = Operators.CompareString(text5, "Todas", false) != 0;
				if (flag114)
				{
					text4 = string.Concat(new string[]
					{
						"select case when sum(Otros) IS NULL then 0 else sum(Otros) end from cheques where  idturno in (\r\n                    SELECT idturno FROM turnos \r\n                    WHERE turnos.apertura BETWEEN '",
						text,
						"' AND '",
						text2,
						"' AND \r\n                    cierre is not null and idempresa='",
						Tools.id_Empresa,
						"')\r\n                    and idempresa='",
						Tools.id_Empresa,
						"' and seriefolio='",
						text5,
						"' and cancelado='0'"
					});
					sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
					bool hasRows31 = sqlDataReader.HasRows;
					if (hasRows31)
					{
						while (sqlDataReader.Read())
						{
							num71 = Conversions.ToDouble(sqlDataReader[0]);
						}
						sqlDataReader.Close();
					}
				}
				bool flag115 = Operators.CompareString(text5, "Todas", false) == 0;
				double num72 = default(double);
				if (flag115)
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
					bool hasRows32 = sqlDataReader.HasRows;
					if (hasRows32)
					{
						while (sqlDataReader.Read())
						{
							num72 = Conversions.ToDouble(sqlDataReader[0]);
						}
						sqlDataReader.Close();
					}
				}
				bool flag116 = Operators.CompareString(text5, "Todas", false) != 0;
				if (flag116)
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
						text5,
						"'"
					});
					sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
					bool hasRows33 = sqlDataReader.HasRows;
					if (hasRows33)
					{
						while (sqlDataReader.Read())
						{
							num72 = Conversions.ToDouble(sqlDataReader[0]);
						}
						sqlDataReader.Close();
					}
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
					"' and tipo = '1' "
				});
				sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
				sqlDataReader.Read();
				bool hasRows34 = sqlDataReader.HasRows;
				double num73 = default(double);
				if (hasRows34)
				{
					num73 = Conversions.ToDouble(sqlDataReader[0]);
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
					"' and tipo = '2' "
				});
				sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
				sqlDataReader.Read();
				bool hasRows35 = sqlDataReader.HasRows;
				double num74 = default(double);
				if (hasRows35)
				{
					num74 = Conversions.ToDouble(sqlDataReader[0]);
				}
				sqlDataReader.Close();
				bool flag117 = Operators.CompareString(text5, "Todas", false) == 0;
				double num75 = default(double);
				double num76 = default(double);
				if (flag117)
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
						"' and facturado = '1' and cancelado='0' "
					});
					sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
					sqlDataReader.Read();
					bool hasRows36 = sqlDataReader.HasRows;
					if (hasRows36)
					{
						num75 = Conversions.ToDouble(sqlDataReader[0]);
						num76 = Conversions.ToDouble(sqlDataReader[0]);
						this.lblventaFacturada.Text = "$ " + num76.ToString("N2");
					}
					sqlDataReader.Close();
				}
				bool flag118 = Operators.CompareString(text5, "Todas", false) != 0;
				if (flag118)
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
						"' and facturado = '1' and seriefolio='",
						text5,
						"' and cancelado='0'"
					});
					sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
					sqlDataReader.Read();
					bool hasRows37 = sqlDataReader.HasRows;
					if (hasRows37)
					{
						num75 = Conversions.ToDouble(sqlDataReader[0]);
						num76 = Conversions.ToDouble(sqlDataReader[0]);
						this.lblventaFacturada.Text = "$ " + num76.ToString("N2");
					}
					sqlDataReader.Close();
				}
				this.DataGridCheques.ClearSelection();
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
				bool hasRows38 = sqlDataReader.HasRows;
				double num77 = default(double);
				if (hasRows38)
				{
					num77 = Conversions.ToDouble(sqlDataReader[0]);
				}
				sqlDataReader.Close();
				bool flag119 = !this.chkEliminaProp.Checked;
				double num78;
				if (flag119)
				{
					this.lblpropinascortenuevo.Text = "$ " + (num72 - num56).ToString("N2");
					num78 = Conversions.ToDouble((num72 - num56).ToString("N2"));
				}
				else
				{
					this.lblpropinascortenuevo.Text = "$ 0.00";
					num78 = Conversions.ToDouble("$ 0.00");
				}
				bool flag120 = !this.chkEliminaRet.Checked;
				if (flag120)
				{
					this.lblcortenuevodepositos.Text = "$ " + num74.ToString("N2");
					this.lblcortenuevoretiros.Text = "$ " + num73.ToString("N2");
				}
				else
				{
					this.lblcortenuevodepositos.Text = "$ 0.00";
					this.lblcortenuevoretiros.Text = "$ 0.00";
					num73 = 0.0;
					num74 = 0.0;
				}
				bool @checked = this.CheckBoxfondocaja.Checked;
				if (@checked)
				{
					this.lblfondoincial.Text = "$ 0.00";
				}
				else
				{
					this.lblfondoincial.Text = "$ " + num77.ToString("N2");
				}
				this.txtCuentasModificar.Text = num2.ToString();
				this.txtCuentasTotal.Text = num.ToString();
				this.txtImpAnterior.Text = "$ " + num67.ToString("N2");
				this.txtEfectivoAnt.Text = "$ " + num68.ToString("N2");
				this.txtTotalPropinas.Text = "$ " + num72.ToString("N2");
				this.txtVentaTarjeta.Text = "$ " + num69.ToString("N2");
				this.txtVentasOtros.Text = "$ " + num71.ToString("N2");
				this.txtVales.Text = "$ " + num70.ToString("N2");
				this.txtretirostotal.Text = "$ " + num73.ToString("N2");
				this.txtDepositos.Text = "$ " + num74.ToString("N2");
				this.txtVentaFacturada.Text = "$ " + num75.ToString("N2");
				this.txtImpNuevo.Text = "$ " + (num67 - num55 + num58).ToString("N2");
				double num79 = Conversions.ToDouble(this.txtImpNuevo.Text);
				this.txtDifImporte.Text = "$ " + (num67 - num79).ToString("N2");
				this.txtEfectivoFiscal.Text = "$ " + (num68 - num57 + num61).ToString("N2");
				double num80 = Conversions.ToDouble(this.txtEfectivoFiscal.Text);
				this.txtDifTarjeta.Text = "$ " + (num69 - num63 + num62).ToString("N2");
				this.txtdifotros.Text = "$ " + (num71 - num64 + num59).ToString("N2");
				this.txtdifvales.Text = "$ " + (num70 - num65 + num60).ToString("N2");
				this.txtDifPorcen.Text = "$ " + (100.0 / Conversions.ToDouble(this.txtImpAnterior.Text) * Conversions.ToDouble(this.txtDifImporte.Text)).ToString("N2");
				this.txtPropinasNuevo.Text = "$ " + num78.ToString("N2");
				this.txtEfectivoCaja.Text = "$ " + (num80 - num78 - num73 + num74 + num77).ToString("N2");
				double num81 = Conversions.ToDouble(this.txtEfectivoCaja.Text);
				this.txtVentaFacturada.Text = "$ " + (num75 - num66).ToString("N2");
				double num82 = Conversions.ToDouble(this.txtImpNuevo.Text);
				this.txtVentaFacturada.Text = "$ " + (num75 - num66).ToString("N2");
				double num83 = Conversions.ToDouble(this.txtVentaFacturada.Text);
				this.txtFacturaPUB.Text = "$ " + (num82 - num83).ToString("N2");
				this.txtventasinfacturar.Text = "$ " + (num82 - num83).ToString("N2");
				double num84 = num67 - num76;
				this.lblventasinfacturarcorte.Text = "$ " + num84.ToString("N2");
				this.lblfacturapub.Text = "$ " + num84.ToString("N2");
				this.lblcortefondoinicialanterior.Text = "$ " + num77.ToString("N2");
				this.lblcorteefectivoanterior.Text = "$ " + num68.ToString("N2");
				this.lblcortetarjetaanterior.Text = "$ " + num69.ToString("N2");
				this.lblcorteanteriorvales.Text = "$ " + num70.ToString("N2");
				this.lblcorteanteriorotros.Text = "$ " + num71.ToString("N2");
				this.lblcorteanteriordepositosenefectivo.Text = "$ " + num74.ToString("N2");
				this.lblcorteanteriorretirosefectivo.Text = "$ " + num73.ToString("N2");
				this.lblcorteanteriorpropinas.Text = "$ " + num72.ToString("N2");
				double num85 = num77 + num68 + num69 + num70 + num71 + num74 - num73 - num72;
				double num86 = num77 + num68 + num74 - num73 - num72;
				this.lblcorteanteriorefectivofinal.Text = "$ " + num86.ToString("N2");
				this.lblcorteanteriorsaldo.Text = "$ " + num85.ToString("N2");
				double num87 = Conversions.ToDouble(this.lblcortenuevodepositos.Text);
				double num88 = Conversions.ToDouble(this.lblcortenuevoretiros.Text);
				double num89 = Conversions.ToDouble(this.lblpropinascortenuevo.Text);
				double num90 = Conversions.ToDouble(this.txtEfectivoFiscal.Text);
				double num91 = Conversions.ToDouble(this.txtDifTarjeta.Text);
				double num92 = Conversions.ToDouble(this.txtdifvales.Text);
				double num93 = Conversions.ToDouble(this.txtdifotros.Text);
				double num94 = Conversions.ToDouble(this.lblfondoincial.Text);
				double num95 = Conversions.ToDouble(this.txtEfectivoCaja.Text);
				double num96 = num94 + num90 + num87 - num88 - num89;
				double num97 = num94 + num90 + num91 + num92 + num93 + num87 - num88 - num89;
				this.lblEfectivonuevocorte.Text = "$ " + num95.ToString("N2");
				this.lblcorteefectivonuevo.Text = "$ " + num90.ToString("N2");
				this.lblcortetarjetanuevo.Text = "$ " + num91.ToString("N2");
				this.lblcortenuevovales.Text = "$ " + num92.ToString("N2");
				this.lblcortenuevotros.Text = "$ " + num93.ToString("N2");
				this.lblfondoinicialnuevo.Text = "$ " + num94.ToString("N2");
				this.lblEfectivonuevocorte.Text = "$ " + num96.ToString("N2");
				this.lblsaldofinarlcortenuevo.Text = "$ " + num97.ToString("N2");
				this.txtDifPorcen.Text = "% " + (100.0 / Conversions.ToDouble(this.txtImpAnterior.Text) * Conversions.ToDouble(this.txtDifImporte.Text)).ToString("N2");
				this.DifPorcentajeSin = (100.0 / Conversions.ToDouble(this.txtImpAnterior.Text) * Conversions.ToDouble(this.txtDifImporte.Text)).ToString("N2");
				this.lblventafacturanew.Text = this.txtVentaFacturada.Text;
				this.lblventasinfacturarnew.Text = this.txtventasinfacturar.Text;
				this.lblfacturapubnew.Text = this.txtFacturaPUB.Text;
				this.PanelAplicar.Visible = true;
				this.MostrarProductosReemplaza();
				bool flag121 = Conversions.ToDouble(this.txtCuentasModificar.Text) != 0.0;
				if (flag121)
				{
					this.Button1.Enabled = true;
				}
				else
				{
					this.Button1.Enabled = false;
				}
				bool flag122 = Operators.CompareString(this.txtImpAnterior.Text, "$ 0.00", false) == 0;
				if (flag122)
				{
					Interaction.MsgBox("No hay registros para mostrar en el periodo seleccionado, intenta nuevamente!", MsgBoxStyle.OkOnly, null);
				}
				this.ComboBox1.Enabled = false;
				this.Button6.PerformClick();
				frmWaitMsg.Hide();
				this.SacandoDiferencias();
			}
			bool flag123 = Operators.CompareString(this.lblTipoArchivo.Text, "ARCHIVO FISCAL", false) == 0;
			if (flag123)
			{
				bool flag124 = Operators.CompareString(text5, "Todas", false) == 0;
				SqlDataReader sqlDataReader;
				bool hasRows47;
				checked
				{
					if (flag124)
					{
						text4 = string.Concat(new string[]
						{
							"Select folio,numcheque ,fecha, Descuento , total , efectivo,tarjeta,vales,otros,propina,totalarticulos,facturado,seriefolio,mesa,cancelado, folionotadeconsumo from chequesf where folio In ( Select foliodet from cheqdetf where idproducto in  (",
							text3,
							")) and \r\n                    idturno in (\r\n                    SELECT idturno FROM turnosf \r\n                    WHERE turnosf.apertura BETWEEN '",
							text,
							"' AND '",
							text2,
							"' AND \r\n                    cierre is not null and idempresa='",
							Tools.id_Empresa,
							"')\r\n                    and idempresa='",
							Tools.id_Empresa,
							"' and cancelado='0' and total > '0' order by seriefolio,numcheque "
						});
						sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
						this.iniciaGridChequesProducto();
						bool hasRows39 = sqlDataReader.HasRows;
						if (hasRows39)
						{
							frmWaitMsg.Show();
							Application.DoEvents();
							while (sqlDataReader.Read())
							{
								string text6 = Conversions.ToString(sqlDataReader[0]);
								int num3 = Conversions.ToInteger(sqlDataReader[1]);
								DateTime dateTime = Conversions.ToDate(sqlDataReader[2]);
								string text7 = Conversions.ToString(sqlDataReader[3]);
								double num4 = Conversions.ToDouble(sqlDataReader[4]);
								double num5 = Conversions.ToDouble(sqlDataReader[5]);
								double num6 = Conversions.ToDouble(sqlDataReader[6]);
								double num7 = Conversions.ToDouble(sqlDataReader[7]);
								double num8 = Conversions.ToDouble(sqlDataReader[8]);
								double num9 = Conversions.ToDouble(sqlDataReader[9]);
								string text8 = Conversions.ToString(sqlDataReader[10]);
								string text9 = Conversions.ToString(sqlDataReader[12]);
								bool flag125 = Operators.ConditionalCompareObjectEqual(sqlDataReader[14], true, false);
								string text10;
								if (flag125)
								{
									text10 = "Si";
								}
								else
								{
									text10 = "No";
								}
								bool flag126 = Operators.ConditionalCompareObjectEqual(sqlDataReader[11], true, false);
								string text11;
								if (flag126)
								{
									text11 = "Si";
								}
								else
								{
									text11 = "No";
								}
								string text12 = Conversions.ToString(sqlDataReader[13]);
								string text13 = Conversions.ToString(sqlDataReader[15]);
								bool flag127 = this.chkTarjCred.Checked & (num6 > 0.0);
								if (flag127)
								{
									flag7 = true;
								}
								bool flag128 = this.chkVales.Checked & (num7 > 0.0);
								if (flag128)
								{
									flag7 = true;
								}
								bool flag129 = this.chkOtros.Checked & (num8 > 0.0);
								if (flag129)
								{
									flag7 = true;
								}
								bool flag130 = this.chkEfectivo.Checked & (num5 > 0.0);
								if (flag130)
								{
									flag7 = true;
								}
								bool flag131 = this.chkFacturada.Checked & (Operators.CompareString(text11, "Si", false) == 0);
								if (flag131)
								{
									flag7 = true;
								}
								bool flag132 = this.chkNotaConsumo.Checked & (Operators.CompareString(text13, "0", false) != 0);
								if (flag132)
								{
									flag7 = true;
								}
								bool flag133 = !this.chkTarjCred.Checked & (num6 > 0.0);
								if (flag133)
								{
									flag7 = false;
								}
								bool flag134 = !this.chkVales.Checked & (num7 > 0.0);
								if (flag134)
								{
									flag7 = false;
								}
								bool flag135 = !this.chkOtros.Checked & (num8 > 0.0);
								if (flag135)
								{
									flag7 = false;
								}
								bool flag136 = !this.chkEfectivo.Checked & (num5 > 0.0);
								if (flag136)
								{
									flag7 = false;
								}
								bool flag137 = !this.chkFacturada.Checked & (Operators.CompareString(text11, "Si", false) == 0);
								if (flag137)
								{
									flag7 = false;
								}
								bool flag138 = !this.chkNotaConsumo.Checked & (Operators.CompareString(text13, "0", false) != 0);
								if (flag138)
								{
									flag7 = false;
								}
								bool flag139 = this.CheckBoxCuentasCanceladas.Checked & (Operators.CompareString(text10, "Si", false) == 0);
								if (flag139)
								{
									flag7 = true;
								}
								bool flag140 = !this.CheckBoxCuentasCanceladas.Checked & (Operators.CompareString(text10, "Si", false) == 0);
								if (flag140)
								{
									flag7 = false;
								}
								this.DataGridCheques.Rows.Add(new object[]
								{
									text6,
									text9.ToString(),
									num3,
									text13,
									text12,
									dateTime.ToString(),
									text7,
									text11,
									num4.ToString("N2"),
									"0",
									"0",
									num5.ToString("N2"),
									num6.ToString("N2"),
									num7.ToString("N2"),
									num8.ToString("N2"),
									num9.ToString("N2"),
									"",
									flag7
								});
								num++;
							}
							this.DataGridCheques.RowsDefaultCellStyle.ForeColor = Color.Black;
							this.DataGridCheques.DefaultCellStyle.BackColor = Color.White;
						}
					}
					bool flag141 = Operators.CompareString(text5, "Todas", false) != 0;
					if (flag141)
					{
						text4 = string.Concat(new string[]
						{
							"Select folio,numcheque ,fecha, Descuento , total , efectivo,tarjeta,vales,otros,propina,totalarticulos,facturado,seriefolio,mesa,cancelado,folionotadeconsumo from chequesf where folio In ( Select foliodet from cheqdetf where idproducto in  (",
							text3,
							")) and \r\n                    idturno in (\r\n                    SELECT idturno FROM turnosf \r\n                    WHERE turnosf.apertura BETWEEN '",
							text,
							"' AND '",
							text2,
							"' AND \r\n                    cierre is not null and idempresa='",
							Tools.id_Empresa,
							"')\r\n                     And idempresa ='",
							Tools.id_Empresa,
							"' and seriefolio = '",
							text5,
							"' and cancelado='0' and total > '0'  order by seriefolio,numcheque"
						});
						sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
						this.iniciaGridChequesProducto();
						bool hasRows40 = sqlDataReader.HasRows;
						if (hasRows40)
						{
							frmWaitMsg.Show();
							Application.DoEvents();
							while (sqlDataReader.Read())
							{
								string text6 = Conversions.ToString(sqlDataReader[0]);
								int num3 = Conversions.ToInteger(sqlDataReader[1]);
								DateTime dateTime = Conversions.ToDate(sqlDataReader[2]);
								string text7 = Conversions.ToString(sqlDataReader[3]);
								double num4 = Conversions.ToDouble(sqlDataReader[4]);
								double num5 = Conversions.ToDouble(sqlDataReader[5]);
								double num6 = Conversions.ToDouble(sqlDataReader[6]);
								double num7 = Conversions.ToDouble(sqlDataReader[7]);
								double num8 = Conversions.ToDouble(sqlDataReader[8]);
								double num9 = Conversions.ToDouble(sqlDataReader[9]);
								string text8 = Conversions.ToString(sqlDataReader[10]);
								string text9 = Conversions.ToString(sqlDataReader[12]);
								bool flag142 = Operators.ConditionalCompareObjectEqual(sqlDataReader[14], true, false);
								string text10;
								if (flag142)
								{
									text10 = "Si";
								}
								else
								{
									text10 = "No";
								}
								bool flag143 = Operators.ConditionalCompareObjectEqual(sqlDataReader[11], true, false);
								string text11;
								if (flag143)
								{
									text11 = "Si";
								}
								else
								{
									text11 = "No";
								}
								string text12 = Conversions.ToString(sqlDataReader[13]);
								string text13 = Conversions.ToString(sqlDataReader[15]);
								bool flag144 = this.chkTarjCred.Checked & (num6 > 0.0);
								if (flag144)
								{
									flag7 = true;
								}
								bool flag145 = this.chkVales.Checked & (num7 > 0.0);
								if (flag145)
								{
									flag7 = true;
								}
								bool flag146 = this.chkOtros.Checked & (num8 > 0.0);
								if (flag146)
								{
									flag7 = true;
								}
								bool flag147 = this.chkEfectivo.Checked & (num5 > 0.0);
								if (flag147)
								{
									flag7 = true;
								}
								bool flag148 = this.chkFacturada.Checked & (Operators.CompareString(text11, "Si", false) == 0);
								if (flag148)
								{
									flag7 = true;
								}
								bool flag149 = this.chkNotaConsumo.Checked & (Operators.CompareString(text13, "0", false) != 0);
								if (flag149)
								{
									flag7 = true;
								}
								bool flag150 = !this.chkTarjCred.Checked & (num6 > 0.0);
								if (flag150)
								{
									flag7 = false;
								}
								bool flag151 = !this.chkVales.Checked & (num7 > 0.0);
								if (flag151)
								{
									flag7 = false;
								}
								bool flag152 = !this.chkOtros.Checked & (num8 > 0.0);
								if (flag152)
								{
									flag7 = false;
								}
								bool flag153 = !this.chkEfectivo.Checked & (num5 > 0.0);
								if (flag153)
								{
									flag7 = false;
								}
								bool flag154 = !this.chkFacturada.Checked & (Operators.CompareString(text11, "Si", false) == 0);
								if (flag154)
								{
									flag7 = false;
								}
								bool flag155 = !this.chkNotaConsumo.Checked & (Operators.CompareString(text13, "0", false) != 0);
								if (flag155)
								{
									flag7 = false;
								}
								bool flag156 = this.CheckBoxCuentasCanceladas.Checked & (Operators.CompareString(text10, "Si", false) == 0);
								if (flag156)
								{
									flag7 = true;
								}
								bool flag157 = !this.CheckBoxCuentasCanceladas.Checked & (Operators.CompareString(text10, "Si", false) == 0);
								if (flag157)
								{
									flag7 = false;
								}
								this.DataGridCheques.Rows.Add(new object[]
								{
									text6,
									text9.ToString(),
									num3,
									text13,
									text12,
									dateTime.ToString(),
									text7,
									text11,
									num4.ToString("N2"),
									"0",
									"0",
									num5.ToString("N2"),
									num6.ToString("N2"),
									num7.ToString("N2"),
									num8.ToString("N2"),
									num9.ToString("N2"),
									"",
									flag7
								});
								num++;
							}
							this.DataGridCheques.RowsDefaultCellStyle.ForeColor = Color.Black;
							this.DataGridCheques.DefaultCellStyle.BackColor = Color.White;
						}
					}
					int num98 = 900;
					int num99 = 0;
					try
					{
						foreach (object obj7 in ((IEnumerable)this.DataGridCheques.Rows))
						{
							DataGridViewRow dataGridViewRow7 = (DataGridViewRow)obj7;
							bool flag158 = Operators.ConditionalCompareObjectEqual(dataGridViewRow7.Cells["Modificar"].Value, true, false);
							if (flag158)
							{
								dataGridViewRow7.DefaultCellStyle.BackColor = Color.Red;
								dataGridViewRow7.DefaultCellStyle.Font = new Font("Microsoft Sans Serif", 8f, FontStyle.Bold);
								string text75 = Conversions.ToString(dataGridViewRow7.Cells["id_folio"].Value);
								num2++;
								text4 = "Select Foliodet from Cheqdetf where foliodet ='" + text75 + "' and cantidad > '1'";
								sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
								bool hasRows41 = sqlDataReader.HasRows;
								if (hasRows41)
								{
									text4 = string.Concat(new string[]
									{
										"Insert Into ",
										Tools.BaseDatos_Modulo,
										".dbo.FF ( a,\r\n                                b,\r\n                                c,\r\n                                d,\r\n                                e,\r\n                                f,\r\n                                g,\r\n                                h,\r\n                                i,\r\n                                j,\r\n                                k,\r\n                                l,\r\n                                m,\r\n                                n,\r\n                                o,\r\n                                p,\r\n                                q,\r\n                                r,\r\n                                s,\r\n                                t,\r\n                                u,\r\n                                w,\r\n                                x,\r\n                                y,\r\n                                z,\r\n                                aa,\r\n                                bb,\r\n                                cc,\r\n                                dd,\r\n                                ee,\r\n                                ff,\r\n                                gg,\r\n                                hh,\r\n                                ii,\r\n                                jj,\r\n                                kk,\r\n                                ll,\r\n                                mm,\r\n                                nn,\r\n                                oo,\r\n                                pp,\r\n                                qq,\r\n                                rr,\r\n                                ss,\r\n                                tt,\r\n                                uu,\r\n                                ww,\r\n                                xx,\r\n                                yy,\r\n                                zz)\r\n\r\n\r\n\r\n                select foliodet , movimiento , comanda ,cantidad, idproducto , precio , descuento ,  impuesto1 , impuesto2 , impuesto3 , preciosinimpuestos , tiempo , hora ,\r\n                modificador , mitad ,comentario , idestacion , usuariodescuento , comentariodescuento , idtipodescuento , Isnull(horaproduccion,'') as horaproduccion , idproductocompuesto , \r\n                productocompuestoprincipal , preciocatalogo , marcar , idmeseroproducto , ISNULL(prioridadproduccion,'') as prioridadproduccion , estatuspatin , idcortesia , numerotarjeta ,\r\n                estadomonitor , ISNULL(llavemovto,'') as llavemovto , ISNULL(horameserofinalizado,'')  as horameserofinalizado , ISNULL(meserofinalizado,'') as meserofinalizado , sistema_envio ,\r\n                ISNULL(idturno_cierre,'') , ISNULL(procesado,'0') , promovolumen , iddispositivo , productsyncidsr , subtotalsrx , totalsrx , idmovtobillar, ISNULL(idlistaprecio,'') as idlistaprecio , \r\n                ISNULL(tipocambio,'') as tipocambio , impuestoimporte3 , estrateca_DiscountCode , estrateca_DiscountID , estrateca_DiscountAmount , ISNULL(saledetailid,0) as saledetailid\r\n                from cheqdetf where foliodet = '",
										text75,
										"'"
									});
									sqlQuery.execQuery(text4);
								}
								sqlDataReader.Close();
								text4 = "select foliodet , movimiento , comanda ,cantidad, idproducto , precio , descuento ,  impuesto1 , impuesto2 , impuesto3 , preciosinimpuestos , tiempo , hora ,\r\n                modificador , mitad ,comentario , idestacion , usuariodescuento , comentariodescuento , idtipodescuento , Isnull(horaproduccion,'') as horaproduccion , idproductocompuesto , \r\n                productocompuestoprincipal , preciocatalogo , marcar , idmeseroproducto , ISNULL(prioridadproduccion,'') as prioridadproduccion , estatuspatin , idcortesia , numerotarjeta ,\r\n                estadomonitor , ISNULL(llavemovto,'') as llavemovto , ISNULL(horameserofinalizado,'')  as horameserofinalizado , ISNULL(meserofinalizado,'') as meserofinalizado , sistema_envio ,\r\n                ISNULL(idturno_cierre,'') , ISNULL(procesado,'0') , promovolumen , iddispositivo , productsyncidsr , subtotalsrx , totalsrx , idmovtobillar, ISNULL(idlistaprecio,'') as idlistaprecio , \r\n                ISNULL(tipocambio,'') as tipocambio , impuestoimporte3 , estrateca_DiscountCode , estrateca_DiscountID , estrateca_DiscountAmount , ISNULL(saledetailid,0) as saledetailid\r\n                from cheqdetf where foliodet = '" + text75 + "' and cantidad > 1 ";
								sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
								bool hasRows42 = sqlDataReader.HasRows;
								if (hasRows42)
								{
									while (sqlDataReader.Read())
									{
										int num100 = Conversions.ToInteger(sqlDataReader[3]);
										string text76 = Conversions.ToString(sqlDataReader[2]);
										string text77 = Conversions.ToString(sqlDataReader[4]);
										double num101 = Conversions.ToDouble(sqlDataReader[5]);
										double num102 = Conversions.ToDouble(sqlDataReader[6]);
										double num103 = Conversions.ToDouble(sqlDataReader[7]);
										double num104 = Conversions.ToDouble(sqlDataReader[8]);
										double num105 = Conversions.ToDouble(sqlDataReader[9]);
										double num106 = Conversions.ToDouble(sqlDataReader[10]);
										string text78 = Conversions.ToString(sqlDataReader[11]);
										DateTime dateTime5 = Conversions.ToDate(sqlDataReader[12]);
										string text79 = Conversions.ToString(sqlDataReader[13]);
										string text80 = Conversions.ToString(sqlDataReader[14]);
										string text81 = Conversions.ToString(sqlDataReader[15]);
										string text82 = Conversions.ToString(sqlDataReader[16]);
										string text83 = Conversions.ToString(sqlDataReader[17]);
										string text84 = Conversions.ToString(sqlDataReader[18]);
										string text85 = Conversions.ToString(sqlDataReader[19]);
										DateTime dateTime6 = Conversions.ToDate(sqlDataReader[20]);
										string text86 = Conversions.ToString(sqlDataReader[21]);
										string text87 = Conversions.ToString(sqlDataReader[22]);
										double num107 = Conversions.ToDouble(sqlDataReader[23]);
										string text88 = Conversions.ToString(sqlDataReader[24]);
										string text89 = Conversions.ToString(sqlDataReader[25]);
										string text90 = Conversions.ToString(sqlDataReader[26]);
										string text91 = Conversions.ToString(sqlDataReader[27]);
										string text92 = Conversions.ToString(sqlDataReader[28]);
										string text93 = Conversions.ToString(sqlDataReader[29]);
										string text94 = Conversions.ToString(sqlDataReader[30]);
										string text95 = Conversions.ToString(sqlDataReader[31]);
										string text96 = Conversions.ToString(sqlDataReader[32]);
										string text97 = Conversions.ToString(sqlDataReader[33]);
										string text98 = Conversions.ToString(sqlDataReader[34]);
										string text99 = Conversions.ToString(sqlDataReader[35]);
										string text100 = Conversions.ToString(sqlDataReader[36]);
										string text101 = Conversions.ToString(sqlDataReader[37]);
										string text102 = Conversions.ToString(sqlDataReader[38]);
										string text103 = Conversions.ToString(sqlDataReader[39]);
										string text104 = Conversions.ToString(sqlDataReader[40]);
										string text105 = Conversions.ToString(sqlDataReader[41]);
										string text106 = Conversions.ToString(sqlDataReader[42]);
										string text107 = Conversions.ToString(sqlDataReader[43]);
										string text108 = Conversions.ToString(sqlDataReader[44]);
										double num108 = Conversions.ToDouble(sqlDataReader[45]);
										string text109 = Conversions.ToString(sqlDataReader[46]);
										string text110 = Conversions.ToString(sqlDataReader[47]);
										string text111 = Conversions.ToString(sqlDataReader[48]);
										string text112 = Conversions.ToString(sqlDataReader[49]);
										int num109 = num100;
										for (int j = 1; j <= num109; j++)
										{
											text4 = string.Concat(new string[]
											{
												"insert into cheqdetf (\r\n                                Foliodet,\r\n                                movimiento,\r\n                                comanda,\r\n                                cantidad,\r\n                                idproducto,\r\n                                descuento,\r\n                                precio,\r\n                                impuesto1,\r\n                                impuesto2,\r\n                                impuesto3,\r\n                                preciosinimpuestos,\r\n                                tiempo,\r\n                                hora,\r\n                                modificador,\r\n                                mitad,\r\n                                comentario,\r\n                                idestacion,\r\n                                usuariodescuento,\r\n                                comentariodescuento,\r\n                                idtipodescuento,\r\n                                horaproduccion,\r\n                                idproductocompuesto,\r\n                                productocompuestoprincipal,\r\n                                preciocatalogo,\r\n                                marcar,\r\n                                idmeseroproducto,\r\n                                prioridadproduccion,\r\n                                estatuspatin,\r\n                                idcortesia,\r\n                                numerotarjeta,\r\n                                estadomonitor,\r\n                                llavemovto,\r\n                                horameserofinalizado,\r\n                                meserofinalizado,\r\n                                sistema_envio,\r\n                                idturno_cierre,\r\n                                procesado,\r\n                                promovolumen,\r\n                                iddispositivo,\r\n                                productsyncidsr,\r\n                                subtotalsrx,\r\n                                totalsrx,\r\n                                idmovtobillar,\r\n                                idlistaprecio,\r\n                                tipocambio,\r\n                                impuestoimporte3,\r\n                                estrateca_DiscountCode,\r\n                                estrateca_DiscountID,\r\n                                estrateca_DiscountAmount,\r\n                                saledetailid\r\n\r\n                               )\r\n\r\n\r\n                                Values(\r\n                                '",
												text75.ToString(),
												"',\r\n                                '",
												num98.ToString(),
												"',\r\n                                '',\r\n                                '1',\r\n                                '",
												text77.ToString(),
												"',\r\n                                '",
												num102.ToString(),
												"',\r\n                                '",
												num101.ToString("N2"),
												"',\r\n                                '",
												num103.ToString("N2"),
												"',\r\n                                '",
												num104.ToString("N2"),
												"',\r\n                                '",
												num105.ToString("N2"),
												"',\r\n                                '",
												num106.ToString("N2"),
												"',\r\n                                '",
												text78,
												"',\r\n                                '",
												dateTime5.ToString(Tools.strFormatoFechaLargo),
												"',\r\n                                '",
												text79.ToString(),
												"',\r\n                                '",
												text80.ToString(),
												"',\r\n                                '",
												text81.ToString(),
												"',\r\n                                '",
												text82.ToString(),
												"',\r\n                                '",
												text83,
												"',\r\n                                '",
												text84.ToString(),
												"',\r\n                                '",
												text85.ToString(),
												"',\r\n                                '",
												dateTime6.ToString(Tools.strFormatoFechaLargo),
												"',\r\n                                '",
												text86.ToString(),
												"',\r\n                                '",
												text87.ToString(),
												"',\r\n                                '",
												num107.ToString("N2"),
												"',\r\n                                '",
												text88.ToString(),
												"',\r\n                                '",
												text89.ToString(),
												"',\r\n                                '",
												text90.ToString(),
												"',\r\n                                ",
												text91.ToString(),
												",\r\n                                '",
												text92.ToString(),
												"',\r\n                                '",
												text93.ToString(),
												"',\r\n                                '",
												text94.ToString(),
												"',\r\n                                '",
												text95.ToString(),
												"',\r\n                                '",
												text96.ToString(),
												"',\r\n                                '",
												text97.ToString(),
												"',\r\n                                '",
												text98.ToString(),
												"',\r\n                                '",
												text99.ToString(),
												"',\r\n                                '",
												text100.ToString(),
												"',\r\n                                '",
												text101.ToString(),
												"',\r\n                                '",
												text102.ToString(),
												"',\r\n                                '",
												text103.ToString(),
												"',\r\n                                '",
												text104.ToString(),
												"',\r\n                                '",
												text105.ToString(),
												"',\r\n                                '",
												text106.ToString(),
												"',\r\n                                '",
												text107.ToString(),
												"',\r\n                                '",
												text108.ToString(),
												"',\r\n                                '",
												num108.ToString("N2"),
												"',                            \r\n                                '",
												text109.ToString(),
												"',\r\n                                '",
												text110.ToString(),
												"',\r\n                                '",
												text111,
												"',\r\n                                '",
												text112.ToString(),
												"')"
											});
											sqlQuery.execQuery(text4);
											num98++;
										}
										text4 = string.Concat(new string[]
										{
											"DELETE FROM CHEQDETf WHERE Cantidad = '",
											num100.ToString(),
											"' and Foliodet = '",
											text75,
											"'"
										});
										sqlQuery.execQuery(text4);
										num98 = 900;
									}
									text4 = "SELECT foliodet , movimiento , hora , idproducto , precio from cheqdetf WITH (NOLOCK) where foliodet ='" + text75 + "' order by movimiento asc";
									sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
									bool hasRows43 = sqlDataReader.HasRows;
									if (hasRows43)
									{
										while (sqlDataReader.Read())
										{
											string text113 = Conversions.ToString(sqlDataReader[1]);
											DateTime dateTime7 = Conversions.ToDate(sqlDataReader[2]);
											num99++;
											double num110 = Conversions.ToDouble(sqlDataReader[4]);
											string text114 = Conversions.ToString(sqlDataReader[3]);
											text4 = string.Concat(new string[]
											{
												"Set transaction isolation level read uncommitted\r\n\r\n                                                Update cheqdetf set movimiento ='",
												num99.ToString(),
												"' where foliodet = '",
												text75,
												"' and movimiento= '",
												text113.ToString(),
												"' and idproducto='",
												text114.ToString(),
												"' and hora = '",
												dateTime7.ToString(Tools.strFormatoFechaLargo),
												"' and Precio='",
												num110.ToString("N2"),
												"'"
											});
											sqlQuery.execQuery(text4);
										}
										num99 = 0;
									}
								}
								sqlDataReader.Close();
								text4 = ("Select foliodet , movimiento , cantidad , idproducto , precio , impuesto1 , preciosinimpuestos , descuento from cheqdetf where idproducto in  (" + text3 + ") and foliodet = " + text75) ?? "";
								sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
								bool hasRows44 = sqlDataReader.HasRows;
								unchecked
								{
									if (hasRows44)
									{
										while (sqlDataReader.Read())
										{
											string text115 = Conversions.ToString(sqlDataReader[0]);
											string text116 = Conversions.ToString(sqlDataReader[1]);
											string text117 = Conversions.ToString(sqlDataReader[2]);
											string text118 = Conversions.ToString(sqlDataReader[3]);
											double num111 = Conversions.ToDouble(sqlDataReader[4]);
											double num112 = Conversions.ToDouble(sqlDataReader[5]);
											double num113 = Conversions.ToDouble(sqlDataReader[6]);
											double num114 = Conversions.ToDouble(sqlDataReader[7]);
											double num115 = Conversions.ToDouble(text117) * num113 - Conversions.ToDouble(text117) * num113 / 100.0 * num114;
											double num116 = (Conversions.ToDouble(text117) * num113 - Conversions.ToDouble(text117) * num113 / 100.0 * num114) / 100.0 * num112;
											double num117 = num115 + num116;
											text4 = string.Concat(new string[]
											{
												"Insert into F (a,b,c,d,e,f,g,h,i,j) \r\n                                values ('",
												text115,
												"','",
												text116,
												"','",
												text117,
												"','",
												text118.ToString(),
												"','",
												num111.ToString("N2"),
												"','",
												num112.ToString("N2"),
												"','",
												num113.ToString("N2"),
												"' , '",
												num114.ToString("N2"),
												"' , '",
												num117.ToString("N2"),
												"' , '0')"
											});
											sqlQuery_Conn.execQuery_conn(text4);
										}
									}
									sqlDataReader.Close();
									text4 = ("Select count(cantidad) from cheqdetf where idproducto In  (" + text3 + ") And foliodet = " + text75) ?? "";
									sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
									bool hasRows45 = sqlDataReader.HasRows;
									if (hasRows45)
									{
										sqlDataReader.Read();
										int num118 = Conversions.ToInteger(sqlDataReader[0]);
										dataGridViewRow7.Cells[9].Value = num118;
									}
									sqlDataReader.Close();
								}
							}
							else
							{
								bool flag159 = Operators.ConditionalCompareObjectEqual(dataGridViewRow7.Cells["Modificar"].Value, false, false);
								if (flag159)
								{
									string text119 = Conversions.ToString(dataGridViewRow7.Cells["id_folio"].Value);
									dataGridViewRow7.DefaultCellStyle.BackColor = Color.White;
									text4 = ("Select count(cantidad) from cheqdetf where idproducto In  (" + text3 + ") And foliodet = " + text119) ?? "";
									sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
									bool hasRows46 = sqlDataReader.HasRows;
									if (hasRows46)
									{
										sqlDataReader.Read();
										string text120 = Conversions.ToString(sqlDataReader[0]);
										dataGridViewRow7.Cells[9].Value = text120;
									}
									sqlDataReader.Close();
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
					decimal num119 = 0m;
					try
					{
						foreach (object obj8 in ((IEnumerable)this.dgvNotas.Rows))
						{
							DataGridViewRow dataGridViewRow8 = (DataGridViewRow)obj8;
							bool flag160 = Operators.ConditionalCompareObjectNotEqual(dataGridViewRow8.Cells["ID Producto."].Value, "", false);
							if (flag160)
							{
								string text121 = Conversions.ToString(dataGridViewRow8.Cells["ID Producto"].Value);
								string text122 = Conversions.ToString(dataGridViewRow8.Cells["ID Producto."].Value);
								double num120 = Conversions.ToDouble(dataGridViewRow8.Cells["Precio a sustituir"].Value);
								double num121 = Conversions.ToDouble(dataGridViewRow8.Cells["Precio sin impuestos a sustitur"].Value);
								num119 = Conversions.ToDecimal(dataGridViewRow8.Cells["Cantidad"].Value);
								text4 = string.Concat(new string[]
								{
									"Update F set d = '",
									text122.ToString(),
									"' , e = '",
									num120.ToString("N2"),
									"'  , g = '",
									num121.ToString("N2"),
									"' , c = '",
									num119.ToString("0.0000"),
									"' WHERE \r\n                            d ='",
									text121.ToString(),
									"'"
								});
								sqlQuery_Conn.execQuery_conn(text4);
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
					text4 = "SELECT a , c  , e  , f , g , h , b   FROM F  order by a ASC";
					sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text4);
					hasRows47 = sqlDataReader.HasRows;
				}
				if (hasRows47)
				{
					while (sqlDataReader.Read())
					{
						string text123 = Conversions.ToString(sqlDataReader[0]);
						double num122 = Conversions.ToDouble(sqlDataReader[1]);
						double num123 = Conversions.ToDouble(sqlDataReader[2]);
						double num124 = Conversions.ToDouble(sqlDataReader[3]);
						double num125 = Conversions.ToDouble(sqlDataReader[4]);
						double num126 = Conversions.ToDouble(sqlDataReader[5]);
						string text124 = Conversions.ToString(sqlDataReader[6]);
						double num127 = num122 * num125 - num122 * num125 / 100.0 * num126;
						double num128 = (num122 * num125 - num122 * num125 / 100.0 * num126) / 100.0 * num124;
						double num129 = num127 + num128;
						text4 = string.Concat(new string[]
						{
							"UPDATE F SET i = '",
							Math.Round(num129).ToString("N2"),
							"' WHERE a = '",
							text123,
							"' AND b = '",
							text124,
							"'"
						});
						sqlQuery_Conn.execQuery_conn(text4);
					}
				}
				sqlDataReader.Close();
				double num130 = 0.0;
				double num131 = 0.0;
				double num132 = 0.0;
				double num133 = 0.0;
				try
				{
					foreach (object obj9 in ((IEnumerable)this.DataGridCheques.Rows))
					{
						DataGridViewRow dataGridViewRow9 = (DataGridViewRow)obj9;
						bool flag161 = Operators.ConditionalCompareObjectEqual(dataGridViewRow9.Cells["Modificar"].Value, true, false);
						if (flag161)
						{
							string text125 = Conversions.ToString(dataGridViewRow9.Cells["id_folio"].Value);
							double num134 = Conversions.ToDouble(dataGridViewRow9.Cells["Total Original"].Value);
							text4 = ("Select foliodet , cantidad , precio , impuesto1 , preciosinimpuestos , descuento , movimiento from cheqdetf where idproducto In  (" + text3 + ") And foliodet =  " + text125) ?? "";
							sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
							bool hasRows48 = sqlDataReader.HasRows;
							if (hasRows48)
							{
								while (sqlDataReader.Read())
								{
									string text126 = Conversions.ToString(sqlDataReader[0]);
									double num135 = Conversions.ToDouble(sqlDataReader[1]);
									double num136 = Conversions.ToDouble(sqlDataReader[2]);
									double num137 = Conversions.ToDouble(sqlDataReader[3]);
									double num138 = Conversions.ToDouble(sqlDataReader[4]);
									double num139 = Conversions.ToDouble(sqlDataReader[5]);
									string text127 = Conversions.ToString(sqlDataReader[6]);
									num130 += num135 * num138 - num135 * num138 / 100.0 * num139;
									num131 += (num135 * num138 - num135 * num138 / 100.0 * num139) / 100.0 * num137;
								}
								num133 = num130 + num131;
								sqlDataReader.Close();
							}
							text4 = "Select  sum(i) from F where a = '" + text125 + "'";
							sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text4);
							bool hasRows49 = sqlDataReader.HasRows;
							if (hasRows49)
							{
								while (sqlDataReader.Read())
								{
									num132 = Conversions.ToDouble(sqlDataReader[0]);
								}
							}
							sqlDataReader.Close();
							dataGridViewRow9.Cells[10].Value = (num134 - num133 + num132).ToString("N2");
							num130 = 0.0;
							num131 = 0.0;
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
				try
				{
					foreach (object obj10 in ((IEnumerable)this.DataGridCheques.Rows))
					{
						DataGridViewRow dataGridViewRow10 = (DataGridViewRow)obj10;
						string text128 = Conversions.ToString(dataGridViewRow10.Cells["id_folio"].Value);
						bool flag162 = Operators.ConditionalCompareObjectEqual(dataGridViewRow10.Cells["Modificar"].Value, true, false);
						if (flag162)
						{
							dataGridViewRow10.Cells["Total con Descuento"].Selected = true;
							double num140 = Conversions.ToDouble(dataGridViewRow10.Cells["Descuento %"].Value);
							int j = this.DataGridCheques.CurrentRow.Index;
							double num141 = Conversions.ToDouble(dataGridViewRow10.Cells["Total con Descuento"].Value);
							double num142 = num141 - num141 / 100.0 * num140;
							this.DataGridCheques[10, j].Value = num142.ToString("N2");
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
				double num143 = default(double);
				double num144 = default(double);
				double num145 = default(double);
				double num146 = default(double);
				double num147 = default(double);
				double num148 = default(double);
				double num149 = default(double);
				double num150 = default(double);
				double num151 = default(double);
				double num152 = default(double);
				double num153 = default(double);
				double num154 = default(double);
				try
				{
					foreach (object obj11 in ((IEnumerable)this.DataGridCheques.Rows))
					{
						DataGridViewRow dataGridViewRow11 = (DataGridViewRow)obj11;
						bool flag163 = Operators.ConditionalCompareObjectEqual(dataGridViewRow11.Cells["Modificar"].Value, true, false);
						if (flag163)
						{
							dataGridViewRow11.DefaultCellStyle.BackColor = Color.Red;
							string text75 = Conversions.ToString(dataGridViewRow11.Cells["id_folio"].Value);
							dataGridViewRow11.DefaultCellStyle.Font = new Font("Microsoft Sans Serif", 8f, FontStyle.Bold);
							num143 += Conversions.ToDouble(dataGridViewRow11.Cells["Total Original"].Value);
							num144 += Conversions.ToDouble(dataGridViewRow11.Cells["Propina"].Value);
							bool flag164 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(dataGridViewRow11.Cells["Modificar"].Value, true, false), Operators.CompareObjectNotEqual(dataGridViewRow11.Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow11.Cells["Tarjeta"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow11.Cells["Otros"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow11.Cells["Vales"].Value, 0, false)));
							if (flag164)
							{
								num145 += Conversions.ToDouble(dataGridViewRow11.Cells["Efectivo"].Value);
								num146 += Conversions.ToDouble(dataGridViewRow11.Cells["Total con Descuento"].Value);
								text4 = "SELECT i from H";
								sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text4);
								bool flag165 = sqlDataReader.Read();
								if (flag165)
								{
									string text68 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
									text4 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text68.ToString() + "'";
									sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
									bool hasRows50 = sqlDataReader.HasRows;
									if (hasRows50)
									{
										while (sqlDataReader.Read())
										{
											string text129 = Conversions.ToString(sqlDataReader[0]);
											string text130 = Conversions.ToString(sqlDataReader[1]);
											bool flag166 = Conversions.ToDouble(text130) == 4.0;
											if (flag166)
											{
												num147 += Conversions.ToDouble(dataGridViewRow11.Cells["Total con Descuento"].Value);
											}
											bool flag167 = Conversions.ToDouble(text130) == 3.0;
											if (flag167)
											{
												num148 += Conversions.ToDouble(dataGridViewRow11.Cells["Total con Descuento"].Value);
											}
											bool flag168 = Conversions.ToDouble(text130) == 1.0;
											if (flag168)
											{
												num149 += Conversions.ToDouble(dataGridViewRow11.Cells["Total con Descuento"].Value);
											}
											bool flag169 = Conversions.ToDouble(text130) == 2.0;
											if (flag169)
											{
												num150 += Conversions.ToDouble(dataGridViewRow11.Cells["Total con Descuento"].Value);
											}
										}
									}
									else
									{
										num145 += 0.0;
										num146 += 0.0;
									}
								}
							}
							bool flag170 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(dataGridViewRow11.Cells["Modificar"].Value, true, false), Operators.CompareObjectEqual(dataGridViewRow11.Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectNotEqual(dataGridViewRow11.Cells["Tarjeta"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow11.Cells["Otros"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow11.Cells["Vales"].Value, 0, false)));
							if (flag170)
							{
								num146 += Conversions.ToDouble(dataGridViewRow11.Cells["Total con Descuento"].Value);
								num151 += Conversions.ToDouble(dataGridViewRow11.Cells["Tarjeta"].Value);
								text4 = "SELECT j from H";
								sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text4);
								bool flag171 = sqlDataReader.Read();
								if (flag171)
								{
									string text71 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
									text4 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text71.ToString() + "'";
									sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
									bool hasRows51 = sqlDataReader.HasRows;
									if (hasRows51)
									{
										while (sqlDataReader.Read())
										{
											string text129 = Conversions.ToString(sqlDataReader[0]);
											string text130 = Conversions.ToString(sqlDataReader[1]);
											bool flag172 = Conversions.ToDouble(text130) == 4.0;
											if (flag172)
											{
												num147 += Conversions.ToDouble(dataGridViewRow11.Cells["Total con Descuento"].Value);
											}
											bool flag173 = Conversions.ToDouble(text130) == 3.0;
											if (flag173)
											{
												num148 += Conversions.ToDouble(dataGridViewRow11.Cells["Total con Descuento"].Value);
											}
											bool flag174 = Conversions.ToDouble(text130) == 1.0;
											if (flag174)
											{
												num149 += Conversions.ToDouble(dataGridViewRow11.Cells["Total con Descuento"].Value);
											}
											bool flag175 = Conversions.ToDouble(text130) == 2.0;
											if (flag175)
											{
												num150 += Conversions.ToDouble(dataGridViewRow11.Cells["Total con Descuento"].Value);
											}
										}
									}
									else
									{
										num146 += 0.0;
										num151 += 0.0;
									}
								}
							}
							bool flag176 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(dataGridViewRow11.Cells["Modificar"].Value, true, false), Operators.CompareObjectEqual(dataGridViewRow11.Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow11.Cells["Tarjeta"].Value, 0, false)), Operators.CompareObjectNotEqual(dataGridViewRow11.Cells["Otros"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow11.Cells["Vales"].Value, 0, false)));
							if (flag176)
							{
								num146 += Conversions.ToDouble(dataGridViewRow11.Cells["Total con Descuento"].Value);
								num152 += Conversions.ToDouble(dataGridViewRow11.Cells["Otros"].Value);
								text4 = "SELECT l from H";
								sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text4);
								bool flag177 = sqlDataReader.Read();
								if (flag177)
								{
									string text72 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
									text4 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text72.ToString() + "'";
									sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
									bool hasRows52 = sqlDataReader.HasRows;
									if (hasRows52)
									{
										while (sqlDataReader.Read())
										{
											string text129 = Conversions.ToString(sqlDataReader[0]);
											string text130 = Conversions.ToString(sqlDataReader[1]);
											bool flag178 = Conversions.ToDouble(text130) == 4.0;
											if (flag178)
											{
												num147 += Conversions.ToDouble(dataGridViewRow11.Cells["Total con Descuento"].Value);
											}
											bool flag179 = Conversions.ToDouble(text130) == 3.0;
											if (flag179)
											{
												num148 += Conversions.ToDouble(dataGridViewRow11.Cells["Total con Descuento"].Value);
											}
											bool flag180 = Conversions.ToDouble(text130) == 1.0;
											if (flag180)
											{
												num149 += Conversions.ToDouble(dataGridViewRow11.Cells["Total con Descuento"].Value);
											}
											bool flag181 = Conversions.ToDouble(text130) == 2.0;
											if (flag181)
											{
												num150 += Conversions.ToDouble(dataGridViewRow11.Cells["Total con Descuento"].Value);
											}
										}
									}
									else
									{
										num146 += 0.0;
										num152 += 0.0;
									}
								}
							}
							bool flag182 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(dataGridViewRow11.Cells["Modificar"].Value, true, false), Operators.CompareObjectEqual(dataGridViewRow11.Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow11.Cells["Tarjeta"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow11.Cells["Otros"].Value, 0, false)), Operators.CompareObjectNotEqual(dataGridViewRow11.Cells["Vales"].Value, 0, false)));
							if (flag182)
							{
								num146 += Conversions.ToDouble(dataGridViewRow11.Cells["Total con Descuento"].Value);
								num153 += Conversions.ToDouble(dataGridViewRow11.Cells["Vales"].Value);
								text4 = "SELECT k from H";
								sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text4);
								bool flag183 = sqlDataReader.Read();
								if (flag183)
								{
									string text73 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
									text4 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text73.ToString() + "'";
									sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
									bool hasRows53 = sqlDataReader.HasRows;
									if (hasRows53)
									{
										while (sqlDataReader.Read())
										{
											string text129 = Conversions.ToString(sqlDataReader[0]);
											string text130 = Conversions.ToString(sqlDataReader[1]);
											bool flag184 = Conversions.ToDouble(text130) == 4.0;
											if (flag184)
											{
												num147 += Conversions.ToDouble(dataGridViewRow11.Cells["Total con Descuento"].Value);
											}
											bool flag185 = Conversions.ToDouble(text130) == 3.0;
											if (flag185)
											{
												num148 += Conversions.ToDouble(dataGridViewRow11.Cells["Total con Descuento"].Value);
											}
											bool flag186 = Conversions.ToDouble(text130) == 1.0;
											if (flag186)
											{
												num149 += Conversions.ToDouble(dataGridViewRow11.Cells["Total con Descuento"].Value);
											}
											bool flag187 = Conversions.ToDouble(text130) == 2.0;
											if (flag187)
											{
												num150 += Conversions.ToDouble(dataGridViewRow11.Cells["Total con Descuento"].Value);
											}
										}
									}
									else
									{
										num146 += 0.0;
										num153 += 0.0;
									}
								}
							}
							bool flag188 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(dataGridViewRow11.Cells["Modificar"].Value, true, false), Operators.CompareObjectNotEqual(dataGridViewRow11.Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectNotEqual(dataGridViewRow11.Cells["Tarjeta"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow11.Cells["Otros"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow11.Cells["Vales"].Value, 0, false)));
							if (flag188)
							{
								num146 += Conversions.ToDouble(dataGridViewRow11.Cells["Total con Descuento"].Value);
								num151 += Conversions.ToDouble(dataGridViewRow11.Cells["Tarjeta"].Value);
								num145 += Conversions.ToDouble(dataGridViewRow11.Cells["Efectivo"].Value);
								text4 = "SELECT m from H";
								sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text4);
								bool flag189 = sqlDataReader.Read();
								if (flag189)
								{
									string text74 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
									text4 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text74.ToString() + "'";
									sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
									bool hasRows54 = sqlDataReader.HasRows;
									if (hasRows54)
									{
										while (sqlDataReader.Read())
										{
											string text129 = Conversions.ToString(sqlDataReader[0]);
											string text130 = Conversions.ToString(sqlDataReader[1]);
											bool flag190 = Conversions.ToDouble(text130) == 4.0;
											if (flag190)
											{
												num147 += Conversions.ToDouble(dataGridViewRow11.Cells["Total con Descuento"].Value);
											}
											bool flag191 = Conversions.ToDouble(text130) == 3.0;
											if (flag191)
											{
												num148 += Conversions.ToDouble(dataGridViewRow11.Cells["Total con Descuento"].Value);
											}
											bool flag192 = Conversions.ToDouble(text130) == 1.0;
											if (flag192)
											{
												num149 += Conversions.ToDouble(dataGridViewRow11.Cells["Total con Descuento"].Value);
											}
											bool flag193 = Conversions.ToDouble(text130) == 2.0;
											if (flag193)
											{
												num150 += Conversions.ToDouble(dataGridViewRow11.Cells["Total con Descuento"].Value);
											}
										}
									}
									else
									{
										num146 += 0.0;
										num151 += 0.0;
										num145 += 0.0;
									}
								}
							}
							bool flag194 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(dataGridViewRow11.Cells["Modificar"].Value, true, false), Operators.CompareObjectNotEqual(dataGridViewRow11.Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow11.Cells["Tarjeta"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow11.Cells["Otros"].Value, 0, false)), Operators.CompareObjectNotEqual(dataGridViewRow11.Cells["Vales"].Value, 0, false)));
							if (flag194)
							{
								num146 += Conversions.ToDouble(dataGridViewRow11.Cells["Total con Descuento"].Value);
								num153 += Conversions.ToDouble(dataGridViewRow11.Cells["Vales"].Value);
								num145 += Conversions.ToDouble(dataGridViewRow11.Cells["Efectivo"].Value);
								text4 = "SELECT m from H";
								sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text4);
								bool flag195 = sqlDataReader.Read();
								if (flag195)
								{
									string text74 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
									text4 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text74.ToString() + "'";
									sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
									bool hasRows55 = sqlDataReader.HasRows;
									if (hasRows55)
									{
										while (sqlDataReader.Read())
										{
											string text129 = Conversions.ToString(sqlDataReader[0]);
											string text130 = Conversions.ToString(sqlDataReader[1]);
											bool flag196 = Conversions.ToDouble(text130) == 4.0;
											if (flag196)
											{
												num147 += Conversions.ToDouble(dataGridViewRow11.Cells["Total con Descuento"].Value);
											}
											bool flag197 = Conversions.ToDouble(text130) == 3.0;
											if (flag197)
											{
												num148 += Conversions.ToDouble(dataGridViewRow11.Cells["Total con Descuento"].Value);
											}
											bool flag198 = Conversions.ToDouble(text130) == 1.0;
											if (flag198)
											{
												num149 += Conversions.ToDouble(dataGridViewRow11.Cells["Total con Descuento"].Value);
											}
											bool flag199 = Conversions.ToDouble(text130) == 2.0;
											if (flag199)
											{
												num150 += Conversions.ToDouble(dataGridViewRow11.Cells["Total con Descuento"].Value);
											}
										}
									}
									else
									{
										num146 += 0.0;
										num153 += 0.0;
										num145 += 0.0;
									}
								}
							}
							bool flag200 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(dataGridViewRow11.Cells["Modificar"].Value, true, false), Operators.CompareObjectNotEqual(dataGridViewRow11.Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow11.Cells["Tarjeta"].Value, 0, false)), Operators.CompareObjectNotEqual(dataGridViewRow11.Cells["Otros"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow11.Cells["Vales"].Value, 0, false)));
							if (flag200)
							{
								num146 += Conversions.ToDouble(dataGridViewRow11.Cells["Total con Descuento"].Value);
								num152 += Conversions.ToDouble(dataGridViewRow11.Cells["Otros"].Value);
								num145 += Conversions.ToDouble(dataGridViewRow11.Cells["Efectivo"].Value);
								text4 = "SELECT m from H";
								sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text4);
								bool flag201 = sqlDataReader.Read();
								if (flag201)
								{
									string text74 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
									text4 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text74.ToString() + "'";
									sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
									bool hasRows56 = sqlDataReader.HasRows;
									if (hasRows56)
									{
										while (sqlDataReader.Read())
										{
											string text129 = Conversions.ToString(sqlDataReader[0]);
											string text130 = Conversions.ToString(sqlDataReader[1]);
											bool flag202 = Conversions.ToDouble(text130) == 4.0;
											if (flag202)
											{
												num147 += Conversions.ToDouble(dataGridViewRow11.Cells["Total con Descuento"].Value);
											}
											bool flag203 = Conversions.ToDouble(text130) == 3.0;
											if (flag203)
											{
												num148 += Conversions.ToDouble(dataGridViewRow11.Cells["Total con Descuento"].Value);
											}
											bool flag204 = Conversions.ToDouble(text130) == 1.0;
											if (flag204)
											{
												num149 += Conversions.ToDouble(dataGridViewRow11.Cells["Total con Descuento"].Value);
											}
											bool flag205 = Conversions.ToDouble(text130) == 2.0;
											if (flag205)
											{
												num150 += Conversions.ToDouble(dataGridViewRow11.Cells["Total con Descuento"].Value);
											}
										}
									}
									else
									{
										num146 += 0.0;
										num152 += 0.0;
										num145 += 0.0;
									}
								}
							}
							bool flag206 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(dataGridViewRow11.Cells["Modificar"].Value, true, false), Operators.CompareObjectEqual(dataGridViewRow11.Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectNotEqual(dataGridViewRow11.Cells["Tarjeta"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow11.Cells["Otros"].Value, 0, false)), Operators.CompareObjectNotEqual(dataGridViewRow11.Cells["Vales"].Value, 0, false)));
							if (flag206)
							{
								num146 += Conversions.ToDouble(dataGridViewRow11.Cells["Total con Descuento"].Value);
								num151 += Conversions.ToDouble(dataGridViewRow11.Cells["Tarjeta"].Value);
								num153 += Conversions.ToDouble(dataGridViewRow11.Cells["Vales"].Value);
								text4 = "SELECT m from H";
								sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text4);
								bool flag207 = sqlDataReader.Read();
								if (flag207)
								{
									string text74 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
									text4 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text74.ToString() + "'";
									sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
									bool hasRows57 = sqlDataReader.HasRows;
									if (hasRows57)
									{
										while (sqlDataReader.Read())
										{
											string text129 = Conversions.ToString(sqlDataReader[0]);
											string text130 = Conversions.ToString(sqlDataReader[1]);
											bool flag208 = Conversions.ToDouble(text130) == 4.0;
											if (flag208)
											{
												num147 += Conversions.ToDouble(dataGridViewRow11.Cells["Total con Descuento"].Value);
											}
											bool flag209 = Conversions.ToDouble(text130) == 3.0;
											if (flag209)
											{
												num148 += Conversions.ToDouble(dataGridViewRow11.Cells["Total con Descuento"].Value);
											}
											bool flag210 = Conversions.ToDouble(text130) == 1.0;
											if (flag210)
											{
												num149 += Conversions.ToDouble(dataGridViewRow11.Cells["Total con Descuento"].Value);
											}
											bool flag211 = Conversions.ToDouble(text130) == 2.0;
											if (flag211)
											{
												num150 += Conversions.ToDouble(dataGridViewRow11.Cells["Total con Descuento"].Value);
											}
										}
									}
									else
									{
										num146 += 0.0;
										num151 += 0.0;
										num152 += 0.0;
									}
								}
							}
							bool flag212 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(dataGridViewRow11.Cells["Modificar"].Value, true, false), Operators.CompareObjectEqual(dataGridViewRow11.Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectNotEqual(dataGridViewRow11.Cells["Tarjeta"].Value, 0, false)), Operators.CompareObjectNotEqual(dataGridViewRow11.Cells["Otros"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow11.Cells["Vales"].Value, 0, false)));
							if (flag212)
							{
								num146 += Conversions.ToDouble(dataGridViewRow11.Cells["Total con Descuento"].Value);
								num151 += Conversions.ToDouble(dataGridViewRow11.Cells["Tarjeta"].Value);
								num152 += Conversions.ToDouble(dataGridViewRow11.Cells["Otros"].Value);
								text4 = "SELECT m from H";
								sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text4);
								bool flag213 = sqlDataReader.Read();
								if (flag213)
								{
									string text74 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
									text4 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text74.ToString() + "'";
									sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
									bool hasRows58 = sqlDataReader.HasRows;
									if (hasRows58)
									{
										while (sqlDataReader.Read())
										{
											string text129 = Conversions.ToString(sqlDataReader[0]);
											string text130 = Conversions.ToString(sqlDataReader[1]);
											bool flag214 = Conversions.ToDouble(text130) == 4.0;
											if (flag214)
											{
												num147 += Conversions.ToDouble(dataGridViewRow11.Cells["Total con Descuento"].Value);
											}
											bool flag215 = Conversions.ToDouble(text130) == 3.0;
											if (flag215)
											{
												num148 += Conversions.ToDouble(dataGridViewRow11.Cells["Total con Descuento"].Value);
											}
											bool flag216 = Conversions.ToDouble(text130) == 1.0;
											if (flag216)
											{
												num149 += Conversions.ToDouble(dataGridViewRow11.Cells["Total con Descuento"].Value);
											}
											bool flag217 = Conversions.ToDouble(text130) == 2.0;
											if (flag217)
											{
												num150 += Conversions.ToDouble(dataGridViewRow11.Cells["Total con Descuento"].Value);
											}
										}
									}
									else
									{
										num146 += 0.0;
										num151 += 0.0;
										num152 += 0.0;
									}
								}
							}
							bool flag218 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(dataGridViewRow11.Cells["Modificar"].Value, true, false), Operators.CompareObjectEqual(dataGridViewRow11.Cells["Efectivo"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow11.Cells["Tarjeta"].Value, 0, false)), Operators.CompareObjectNotEqual(dataGridViewRow11.Cells["Otros"].Value, 0, false)), Operators.CompareObjectNotEqual(dataGridViewRow11.Cells["Vales"].Value, 0, false)));
							if (flag218)
							{
								num146 += Conversions.ToDouble(dataGridViewRow11.Cells["Total con Descuento"].Value);
								num153 += Conversions.ToDouble(dataGridViewRow11.Cells["Vales"].Value);
								num152 += Conversions.ToDouble(dataGridViewRow11.Cells["Otros"].Value);
								text4 = "SELECT m from H";
								sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text4);
								bool flag219 = sqlDataReader.Read();
								if (flag219)
								{
									string text74 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
									text4 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text74.ToString() + "'";
									sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
									bool hasRows59 = sqlDataReader.HasRows;
									if (hasRows59)
									{
										while (sqlDataReader.Read())
										{
											string text129 = Conversions.ToString(sqlDataReader[0]);
											string text130 = Conversions.ToString(sqlDataReader[1]);
											bool flag220 = Conversions.ToDouble(text130) == 4.0;
											if (flag220)
											{
												num147 += Conversions.ToDouble(dataGridViewRow11.Cells["Total con Descuento"].Value);
											}
											bool flag221 = Conversions.ToDouble(text130) == 3.0;
											if (flag221)
											{
												num148 += Conversions.ToDouble(dataGridViewRow11.Cells["Total con Descuento"].Value);
											}
											bool flag222 = Conversions.ToDouble(text130) == 1.0;
											if (flag222)
											{
												num149 += Conversions.ToDouble(dataGridViewRow11.Cells["Total con Descuento"].Value);
											}
											bool flag223 = Conversions.ToDouble(text130) == 2.0;
											if (flag223)
											{
												num150 += Conversions.ToDouble(dataGridViewRow11.Cells["Total con Descuento"].Value);
											}
										}
									}
									else
									{
										num146 += 0.0;
										num153 += 0.0;
										num152 += 0.0;
									}
								}
							}
							bool flag224 = Operators.ConditionalCompareObjectEqual(dataGridViewRow11.Cells["Facturado"].Value, "Si", false);
							if (flag224)
							{
								num154 += Conversions.ToDouble(dataGridViewRow11.Cells["Total Original"].Value) - Conversions.ToDouble(dataGridViewRow11.Cells["Total con Descuento"].Value);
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
				bool flag225 = Operators.CompareString(text5, "Todas", false) == 0;
				double num155 = default(double);
				if (flag225)
				{
					text4 = string.Concat(new string[]
					{
						"select case when sum(Total) IS NULL then 0 else sum(Total) end from chequesf where  idturno in (\r\n                    SELECT idturno FROM turnosf \r\n                    WHERE turnosf.apertura BETWEEN '",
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
					bool hasRows60 = sqlDataReader.HasRows;
					if (hasRows60)
					{
						while (sqlDataReader.Read())
						{
							num155 = Conversions.ToDouble(sqlDataReader[0]);
						}
						sqlDataReader.Close();
					}
				}
				bool flag226 = Operators.CompareString(text5, "Todas", false) != 0;
				if (flag226)
				{
					text4 = string.Concat(new string[]
					{
						"select case when sum(Total) IS NULL then 0 else sum(Total) end from chequesf where  idturno in (\r\n                    SELECT idturno FROM turnosf \r\n                    WHERE turnosf.apertura BETWEEN '",
						text,
						"' AND '",
						text2,
						"' AND \r\n                    cierre is not null and idempresa='",
						Tools.id_Empresa,
						"')\r\n                    and idempresa='",
						Tools.id_Empresa,
						"' and seriefolio='",
						text5,
						"' and cancelado='0'"
					});
					sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
					bool hasRows61 = sqlDataReader.HasRows;
					if (hasRows61)
					{
						while (sqlDataReader.Read())
						{
							num155 = Conversions.ToDouble(sqlDataReader[0]);
						}
						sqlDataReader.Close();
					}
				}
				bool flag227 = Operators.CompareString(text5, "Todas", false) == 0;
				double num156 = default(double);
				if (flag227)
				{
					text4 = string.Concat(new string[]
					{
						"select case when sum(Efectivo) IS NULL then 0 else sum(Efectivo) end from chequesf where  idturno in (\r\n                    SELECT idturno FROM turnosf \r\n                    WHERE turnosf.apertura BETWEEN '",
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
					bool hasRows62 = sqlDataReader.HasRows;
					if (hasRows62)
					{
						while (sqlDataReader.Read())
						{
							num156 = Conversions.ToDouble(sqlDataReader[0]);
						}
						sqlDataReader.Close();
					}
				}
				bool flag228 = Operators.CompareString(text5, "Todas", false) != 0;
				if (flag228)
				{
					text4 = string.Concat(new string[]
					{
						"select case when sum(Efectivo) IS NULL then 0 else sum(Efectivo) end from chequesf where  idturno in (\r\n                    SELECT idturno FROM turnosf \r\n                    WHERE turnosf.apertura BETWEEN '",
						text,
						"' AND '",
						text2,
						"' AND \r\n                    cierre is not null and idempresa='",
						Tools.id_Empresa,
						"')\r\n                    and idempresa='",
						Tools.id_Empresa,
						"' and seriefolio='",
						text5,
						"' and cancelado='0'"
					});
					sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
					bool hasRows63 = sqlDataReader.HasRows;
					if (hasRows63)
					{
						while (sqlDataReader.Read())
						{
							num156 = Conversions.ToDouble(sqlDataReader[0]);
						}
						sqlDataReader.Close();
					}
				}
				bool flag229 = Operators.CompareString(text5, "Todas", false) == 0;
				double num157 = default(double);
				if (flag229)
				{
					text4 = string.Concat(new string[]
					{
						"select case when sum(Tarjeta) IS NULL then 0 else sum(Tarjeta) end from chequesf where  idturno in (\r\n                    SELECT idturno FROM turnosf \r\n                    WHERE turnosf.apertura BETWEEN '",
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
					bool hasRows64 = sqlDataReader.HasRows;
					if (hasRows64)
					{
						while (sqlDataReader.Read())
						{
							num157 = Conversions.ToDouble(sqlDataReader[0]);
						}
						sqlDataReader.Close();
					}
				}
				bool flag230 = Operators.CompareString(text5, "Todas", false) != 0;
				if (flag230)
				{
					text4 = string.Concat(new string[]
					{
						"select case when sum(Tarjeta) IS NULL then 0 else sum(Tarjeta) end from chequesf where  idturno in (\r\n                    SELECT idturno FROM turnosf \r\n                    WHERE turnosf.apertura BETWEEN '",
						text,
						"' AND '",
						text2,
						"' AND \r\n                    cierre is not null and idempresa='",
						Tools.id_Empresa,
						"')\r\n                    and idempresa='",
						Tools.id_Empresa,
						"' and seriefolio='",
						text5,
						"' and cancelado='0'"
					});
					sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
					bool hasRows65 = sqlDataReader.HasRows;
					if (hasRows65)
					{
						while (sqlDataReader.Read())
						{
							num157 = Conversions.ToDouble(sqlDataReader[0]);
						}
						sqlDataReader.Close();
					}
				}
				bool flag231 = Operators.CompareString(text5, "Todas", false) == 0;
				double num158 = default(double);
				if (flag231)
				{
					text4 = string.Concat(new string[]
					{
						"select case when sum(Vales) IS NULL then 0 else sum(Vales) end from chequesf where  idturno in (\r\n                    SELECT idturno FROM turnosf \r\n                    WHERE turnosf.apertura BETWEEN '",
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
					bool hasRows66 = sqlDataReader.HasRows;
					if (hasRows66)
					{
						while (sqlDataReader.Read())
						{
							num158 = Conversions.ToDouble(sqlDataReader[0]);
						}
						sqlDataReader.Close();
					}
				}
				bool flag232 = Operators.CompareString(text5, "Todas", false) != 0;
				if (flag232)
				{
					text4 = string.Concat(new string[]
					{
						"select case when sum(Vales) IS NULL then 0 else sum(Vales) end from chequesf where  idturno in (\r\n                    SELECT idturno FROM turnosf \r\n                    WHERE turnosf.apertura BETWEEN '",
						text,
						"' AND '",
						text2,
						"' AND \r\n                    cierre is not null and idempresa='",
						Tools.id_Empresa,
						"')\r\n                    and idempresa='",
						Tools.id_Empresa,
						"' and seriefolio='",
						text5,
						"' and cancelado='0'"
					});
					sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
					bool hasRows67 = sqlDataReader.HasRows;
					if (hasRows67)
					{
						while (sqlDataReader.Read())
						{
							num158 = Conversions.ToDouble(sqlDataReader[0]);
						}
						sqlDataReader.Close();
					}
				}
				bool flag233 = Operators.CompareString(text5, "Todas", false) == 0;
				double num159 = default(double);
				if (flag233)
				{
					text4 = string.Concat(new string[]
					{
						"select case when sum(Otros) IS NULL then 0 else sum(Otros) end from chequesf where  idturno in (\r\n                    SELECT idturno FROM turnosf \r\n                    WHERE turnosf.apertura BETWEEN '",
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
					bool hasRows68 = sqlDataReader.HasRows;
					if (hasRows68)
					{
						while (sqlDataReader.Read())
						{
							num159 = Conversions.ToDouble(sqlDataReader[0]);
						}
						sqlDataReader.Close();
					}
				}
				bool flag234 = Operators.CompareString(text5, "Todas", false) != 0;
				if (flag234)
				{
					text4 = string.Concat(new string[]
					{
						"select case when sum(Otros) IS NULL then 0 else sum(Otros) end from chequesf where  idturno in (\r\n                    SELECT idturno FROM turnosf \r\n                    WHERE turnosf.apertura BETWEEN '",
						text,
						"' AND '",
						text2,
						"' AND \r\n                    cierre is not null and idempresa='",
						Tools.id_Empresa,
						"')\r\n                    and idempresa='",
						Tools.id_Empresa,
						"' and seriefolio='",
						text5,
						"' and cancelado='0'"
					});
					sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
					bool hasRows69 = sqlDataReader.HasRows;
					if (hasRows69)
					{
						while (sqlDataReader.Read())
						{
							num159 = Conversions.ToDouble(sqlDataReader[0]);
						}
						sqlDataReader.Close();
					}
				}
				bool flag235 = Operators.CompareString(text5, "Todas", false) == 0;
				double num160 = default(double);
				if (flag235)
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
						"'  and cancelado='0'"
					});
					sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
					bool hasRows70 = sqlDataReader.HasRows;
					if (hasRows70)
					{
						while (sqlDataReader.Read())
						{
							num160 = Conversions.ToDouble(sqlDataReader[0]);
						}
						sqlDataReader.Close();
					}
				}
				bool flag236 = Operators.CompareString(text5, "Todas", false) != 0;
				if (flag236)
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
						text5,
						"'"
					});
					sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
					bool hasRows71 = sqlDataReader.HasRows;
					if (hasRows71)
					{
						while (sqlDataReader.Read())
						{
							num160 = Conversions.ToDouble(sqlDataReader[0]);
						}
						sqlDataReader.Close();
					}
				}
				double num161 = 0.0;
				double num162 = 0.0;
				bool flag237 = Operators.CompareString(text5, "Todas", false) == 0;
				double num163 = default(double);
				double num164 = default(double);
				if (flag237)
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
						"' and facturado = '1' and cancelado='0' "
					});
					sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
					sqlDataReader.Read();
					bool hasRows72 = sqlDataReader.HasRows;
					if (hasRows72)
					{
						num163 = Conversions.ToDouble(sqlDataReader[0]);
						num164 = Conversions.ToDouble(sqlDataReader[0]);
						this.lblventaFacturada.Text = "$ " + num164.ToString("N2");
					}
					sqlDataReader.Close();
				}
				bool flag238 = Operators.CompareString(text5, "Todas", false) != 0;
				if (flag238)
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
						"' and facturado = '1' and seriefolio='",
						text5,
						"' and cancelado='0'"
					});
					sqlDataReader = (SqlDataReader)sqlQuery.execReader(text4);
					sqlDataReader.Read();
					bool hasRows73 = sqlDataReader.HasRows;
					if (hasRows73)
					{
						num163 = Conversions.ToDouble(sqlDataReader[0]);
						num164 = Conversions.ToDouble(sqlDataReader[0]);
						this.lblventaFacturada.Text = "$ " + num164.ToString("N2");
					}
					sqlDataReader.Close();
				}
				this.DataGridCheques.ClearSelection();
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
				bool hasRows74 = sqlDataReader.HasRows;
				double num165 = default(double);
				if (hasRows74)
				{
					num165 = Conversions.ToDouble(sqlDataReader[0]);
				}
				sqlDataReader.Close();
				bool flag239 = !this.chkEliminaProp.Checked;
				double num166;
				if (flag239)
				{
					this.lblpropinascortenuevo.Text = "$ " + (num160 - num144).ToString("N2");
					num166 = Conversions.ToDouble((num160 - num144).ToString("N2"));
				}
				else
				{
					this.lblpropinascortenuevo.Text = "$ 0.00";
					num166 = Conversions.ToDouble("$ 0.00");
				}
				bool flag240 = !this.chkEliminaRet.Checked;
				if (flag240)
				{
					this.lblcortenuevodepositos.Text = "$ " + num162.ToString("N2");
					this.lblcortenuevoretiros.Text = "$ " + num161.ToString("N2");
				}
				else
				{
					this.lblcortenuevodepositos.Text = "$ 0.00";
					this.lblcortenuevoretiros.Text = "$ 0.00";
					num161 = 0.0;
					num162 = 0.0;
				}
				bool checked2 = this.CheckBoxfondocaja.Checked;
				if (checked2)
				{
					this.lblfondoincial.Text = "$ 0.00";
				}
				else
				{
					this.lblfondoincial.Text = "$ " + num165.ToString("N2");
				}
				this.txtCuentasModificar.Text = num2.ToString();
				this.txtCuentasTotal.Text = num.ToString();
				this.txtImpAnterior.Text = "$ " + num155.ToString("N2");
				this.txtEfectivoAnt.Text = "$ " + num156.ToString("N2");
				this.txtTotalPropinas.Text = "$ " + num160.ToString("N2");
				this.txtVentaTarjeta.Text = "$ " + num157.ToString("N2");
				this.txtVentasOtros.Text = "$ " + num159.ToString("N2");
				this.txtVales.Text = "$ " + num158.ToString("N2");
				this.txtretirostotal.Text = "$ " + num161.ToString("N2");
				this.txtDepositos.Text = "$ " + num162.ToString("N2");
				this.txtVentaFacturada.Text = "$ " + num163.ToString("N2");
				this.txtImpNuevo.Text = "$ " + (num155 - num143 + num146).ToString("N2");
				double num167 = Conversions.ToDouble(this.txtImpNuevo.Text);
				this.txtDifImporte.Text = "$ " + (num155 - num167).ToString("N2");
				this.txtEfectivoFiscal.Text = "$ " + (num156 - num145 + num149).ToString("N2");
				double num168 = Conversions.ToDouble(this.txtEfectivoFiscal.Text);
				this.txtDifTarjeta.Text = "$ " + (num157 - num151 + num150).ToString("N2");
				this.txtdifotros.Text = "$ " + (num159 - num152 + num147).ToString("N2");
				this.txtdifvales.Text = "$ " + (num158 - num153 + num148).ToString("N2");
				this.txtDifPorcen.Text = "$ " + (100.0 / Conversions.ToDouble(this.txtImpAnterior.Text) * Conversions.ToDouble(this.txtDifImporte.Text)).ToString("N2");
				this.txtPropinasNuevo.Text = "$ " + num166.ToString("N2");
				this.txtEfectivoCaja.Text = "$ " + (num168 - num166 - num161 + num162 + num165).ToString("N2");
				double num169 = Conversions.ToDouble(this.txtEfectivoCaja.Text);
				this.txtVentaFacturada.Text = "$ " + (num163 - num154).ToString("N2");
				double num170 = Conversions.ToDouble(this.txtImpNuevo.Text);
				this.txtVentaFacturada.Text = "$ " + (num163 - num154).ToString("N2");
				double num171 = Conversions.ToDouble(this.txtVentaFacturada.Text);
				this.txtFacturaPUB.Text = "$ " + (num170 - num171).ToString("N2");
				this.txtventasinfacturar.Text = "$ " + (num170 - num171).ToString("N2");
				double num172 = num155 - num164;
				this.lblventasinfacturarcorte.Text = "$ " + num172.ToString("N2");
				this.lblfacturapub.Text = "$ " + num172.ToString("N2");
				this.lblcortefondoinicialanterior.Text = "$ " + num165.ToString("N2");
				this.lblcorteefectivoanterior.Text = "$ " + num156.ToString("N2");
				this.lblcortetarjetaanterior.Text = "$ " + num157.ToString("N2");
				this.lblcorteanteriorvales.Text = "$ " + num158.ToString("N2");
				this.lblcorteanteriorotros.Text = "$ " + num159.ToString("N2");
				this.lblcorteanteriordepositosenefectivo.Text = "$ " + num162.ToString("N2");
				this.lblcorteanteriorretirosefectivo.Text = "$ " + num161.ToString("N2");
				this.lblcorteanteriorpropinas.Text = "$ " + num160.ToString("N2");
				double num173 = num165 + num156 + num157 + num158 + num159 + num162 - num161 - num160;
				double num174 = num165 + num156 + num162 - num161 - num160;
				this.lblcorteanteriorefectivofinal.Text = "$ " + num174.ToString("N2");
				this.lblcorteanteriorsaldo.Text = "$ " + num173.ToString("N2");
				double num175 = Conversions.ToDouble(this.lblcortenuevodepositos.Text);
				double num176 = Conversions.ToDouble(this.lblcortenuevoretiros.Text);
				double num177 = Conversions.ToDouble(this.lblpropinascortenuevo.Text);
				double num178 = Conversions.ToDouble(this.txtEfectivoFiscal.Text);
				double num179 = Conversions.ToDouble(this.txtDifTarjeta.Text);
				double num180 = Conversions.ToDouble(this.txtdifvales.Text);
				double num181 = Conversions.ToDouble(this.txtdifotros.Text);
				double num182 = Conversions.ToDouble(this.lblfondoincial.Text);
				double num183 = Conversions.ToDouble(this.txtEfectivoCaja.Text);
				double num184 = num182 + num178 + num175 - num176 - num177;
				double num185 = num182 + num178 + num179 + num180 + num181 + num175 - num176 - num177;
				this.lblEfectivonuevocorte.Text = "$ " + num183.ToString("N2");
				this.lblcorteefectivonuevo.Text = "$ " + num178.ToString("N2");
				this.lblcortetarjetanuevo.Text = "$ " + num179.ToString("N2");
				this.lblcortenuevovales.Text = "$ " + num180.ToString("N2");
				this.lblcortenuevotros.Text = "$ " + num181.ToString("N2");
				this.lblfondoinicialnuevo.Text = "$ " + num182.ToString("N2");
				this.lblEfectivonuevocorte.Text = "$ " + num184.ToString("N2");
				this.lblsaldofinarlcortenuevo.Text = "$ " + num185.ToString("N2");
				this.txtDifPorcen.Text = "% " + (100.0 / Conversions.ToDouble(this.txtImpAnterior.Text) * Conversions.ToDouble(this.txtDifImporte.Text)).ToString("N2");
				this.DifPorcentajeSin = (100.0 / Conversions.ToDouble(this.txtImpAnterior.Text) * Conversions.ToDouble(this.txtDifImporte.Text)).ToString("N2");
				this.lblventafacturanew.Text = this.txtVentaFacturada.Text;
				this.lblventasinfacturarnew.Text = this.txtventasinfacturar.Text;
				this.lblfacturapubnew.Text = this.txtFacturaPUB.Text;
				this.PanelAplicar.Visible = true;
				this.MostrarProductosReemplaza();
				bool flag241 = Conversions.ToDouble(this.txtCuentasModificar.Text) != 0.0;
				if (flag241)
				{
					this.Button1.Enabled = true;
				}
				else
				{
					this.Button1.Enabled = false;
				}
				bool flag242 = Operators.CompareString(this.txtImpAnterior.Text, "$ 0.00", false) == 0;
				if (flag242)
				{
					Interaction.MsgBox("No hay registros para mostrar en el periodo seleccionado, intenta nuevamente!", MsgBoxStyle.OkOnly, null);
				}
				this.ComboBox1.Enabled = false;
				this.Button6.PerformClick();
				frmWaitMsg.Hide();
				this.SacandoDiferencias();
			}
		}

		// Token: 0x0600113F RID: 4415 RVA: 0x0015885C File Offset: 0x00156C5C
		private void iniciaGridProductoReemplazar()
		{
			this.DataGridProductosElimiminar.Rows.Clear();
			this.DataGridProductosElimiminar.ColumnCount = 7;
			this.DataGridProductosElimiminar.Columns[0].Name = "Foliodet";
			this.DataGridProductosElimiminar.Columns[0].Visible = true;
			this.DataGridProductosElimiminar.Columns[1].Name = "Movimiento";
			this.DataGridProductosElimiminar.Columns[1].Width = 80;
			this.DataGridProductosElimiminar.Columns[2].Name = "Cantidad";
			this.DataGridProductosElimiminar.Columns[2].Width = 80;
			this.DataGridProductosElimiminar.Columns[3].Name = "Idproducto";
			this.DataGridProductosElimiminar.Columns[3].Width = 80;
			this.DataGridProductosElimiminar.Columns[4].Name = "Precio";
			this.DataGridProductosElimiminar.Columns[4].Width = 80;
			this.DataGridProductosElimiminar.Columns[5].Name = "Impuestos";
			this.DataGridProductosElimiminar.Columns[5].Width = 80;
			this.DataGridProductosElimiminar.Columns[6].Name = "Precio sin impuestos";
			this.DataGridProductosElimiminar.Columns[6].Width = 80;
			this.dgvProdNuevos.RowsDefaultCellStyle.ForeColor = Color.Black;
			this.dgvProdNuevos.DefaultCellStyle.BackColor = Color.White;
		}

		// Token: 0x06001140 RID: 4416 RVA: 0x00158A28 File Offset: 0x00156E28
		public void MostrarProductosReemplaza()
		{
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			this.iniciaGridProductoReemplazar();
			string text = " select a,b,c,d,e,f,g from F";
			SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
			bool hasRows = sqlDataReader.HasRows;
			if (hasRows)
			{
				while (sqlDataReader.Read())
				{
					string text2 = Conversions.ToString(sqlDataReader[0]);
					string text3 = Conversions.ToString(sqlDataReader[1]);
					string text4 = Conversions.ToString(sqlDataReader[2]);
					string text5 = Conversions.ToString(sqlDataReader[3]);
					double num = Conversions.ToDouble(sqlDataReader[4]);
					double num2 = Conversions.ToDouble(sqlDataReader[5]);
					double num3 = Conversions.ToDouble(sqlDataReader[6]);
					this.DataGridProductosElimiminar.Rows.Add(new object[]
					{
						text2.ToString(),
						text3.ToString(),
						text4.ToString(),
						text5.ToString(),
						num.ToString("N2"),
						num2.ToString("N2"),
						num3.ToString("N2")
					});
				}
			}
			sqlDataReader.Close();
		}

		// Token: 0x06001141 RID: 4417 RVA: 0x000020A9 File Offset: 0x000004A9
		private void dgvNotas_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
		{
		}

		// Token: 0x06001142 RID: 4418 RVA: 0x000020A9 File Offset: 0x000004A9
		private void dgvProdNuevos_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
		{
		}

		// Token: 0x06001143 RID: 4419 RVA: 0x00158B50 File Offset: 0x00156F50
		private void dgvProdNuevos_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
		{
			int rowIndex = e.RowIndex;
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			int num = Conversions.ToInteger(this.lnlnumerodefila.Text);
			try
			{
				string text = Conversions.ToString(this.dgvNotas[0, num].Value);
				this.dgvNotas[5, num].Value = RuntimeHelpers.GetObjectValue(this.dgvProdNuevos.Rows[rowIndex].Cells["ID Producto"].Value);
				this.dgvNotas[6, num].Value = "1";
				this.dgvNotas[7, num].Value = RuntimeHelpers.GetObjectValue(this.dgvProdNuevos.Rows[rowIndex].Cells["Descripcion"].Value);
				this.dgvNotas[8, num].Value = RuntimeHelpers.GetObjectValue(this.dgvProdNuevos.Rows[rowIndex].Cells["Precio"].Value);
				this.dgvNotas[9, num].Value = RuntimeHelpers.GetObjectValue(this.dgvProdNuevos.Rows[rowIndex].Cells["Precio sin impuestos"].Value);
				string text2 = Conversions.ToString(this.dgvProdNuevos.Rows[rowIndex].Cells["ID Producto"].Value);
				string text3 = "1";
				string text4 = "SELECT * FROM N WHERE a = '" + Tools.Encriptar(text.ToString().Trim()) + "'";
				SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text4);
				bool hasRows = sqlDataReader.HasRows;
				if (hasRows)
				{
					text4 = string.Concat(new string[]
					{
						"Update N SET b = '",
						Tools.Encriptar(text2.ToString().Trim()),
						"' WHERE a = '",
						Tools.Encriptar(text.ToString().Trim()),
						"'"
					});
					sqlQuery_Conn.execQuery_conn(text4);
				}
				else
				{
					text4 = string.Concat(new string[]
					{
						"INSERT INTO N (a,b,c) values ('",
						Tools.Encriptar(text.ToString().Trim()),
						"' , '",
						Tools.Encriptar(text2.ToString().Trim()),
						"' , '",
						Tools.Encriptar(text3.ToString().Trim()),
						"')"
					});
					sqlQuery_Conn.execQuery_conn(text4);
				}
			}
			catch (Exception ex)
			{
			}
			this.PanelAsignarProducto.Visible = false;
			this.dgvNotas.Enabled = true;
			try
			{
				foreach (object obj in ((IEnumerable)this.dgvNotas.Rows))
				{
					DataGridViewRow dataGridViewRow = (DataGridViewRow)obj;
					bool flag = Operators.ConditionalCompareObjectGreater(dataGridViewRow.Cells["Precio a sustituir"].Value, "0", false);
					if (flag)
					{
						dataGridViewRow.DefaultCellStyle.BackColor = Color.Red;
						dataGridViewRow.DefaultCellStyle.Font = new Font("Microsoft Sans Serif", 8f, FontStyle.Bold);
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
			this.btnVistaPrevia.Enabled = true;
		}

		// Token: 0x06001144 RID: 4420 RVA: 0x00158EFC File Offset: 0x001572FC
		public void EnvioMail()
		{
			MailMessage mailMessage = new MailMessage();
			SmtpClient smtpClient = new SmtpClient();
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

		// Token: 0x06001145 RID: 4421 RVA: 0x00159390 File Offset: 0x00157790
		private int FoliosSeleccionados()
		{
			int n = 0;
			try
			{
				foreach (DataGridViewRow r in this.dgvNotas.Rows)
				{
					object v = r.Cells["Modificar"].Value;
					if (v != null && Conversions.ToBoolean(v)) { n++; }
				}
			}
			catch { }
			return n;
		}

		private void Button1_Click(object sender, EventArgs e)
		{
			this.lblfechayhora.Text = DateTime.Now.ToString("dd-MM-yyyy hh:mm:ss tt");
			this.progBar.Value = 0;
			SqlQuery sqlQuery = new SqlQuery();
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			SqlQuery sqlQuery2 = new SqlQuery();
			object obj = "Se modificarán " + this.FoliosSeleccionados() + " folio(s) del período " + this.dateFechaIni.Value.ToShortDateString() + " al " + this.dateFechaFin.Value.ToShortDateString() + ". Se sustituirán los productos indicados. Esta acción no se puede deshacer. ¿Deseas continuar?";
			object obj2 = 276;
			object obj3 = "ATENCIÓN!!!";
			object obj4 = Interaction.MsgBox(RuntimeHelpers.GetObjectValue(obj), (MsgBoxStyle)Conversions.ToInteger(obj2), RuntimeHelpers.GetObjectValue(obj3));
			bool flag = Operators.ConditionalCompareObjectEqual(obj4, MsgBoxResult.Yes, false);
			if (flag)
			{
				this.COdigoUnicoCOrteGenerar();
				this.progBar.Value = 10;
				string text = "Select ab from H";
				SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
				bool hasRows = sqlDataReader.HasRows;
				if (hasRows)
				{
					while (sqlDataReader.Read())
					{
						string text2 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
						bool flag2 = Conversions.ToDouble(text2) == 1.0;
						if (flag2)
						{
							this.EnvioMail();
						}
					}
					sqlDataReader.Close();
				}
				SqlQuery sqlQuery3 = new SqlQuery();
				string text3 = Conversions.ToDate(this.dateFechaIni.Text + " " + this.dateHoraIni.Text).ToString(Tools.strFormatoFechaLargo);
				string text4 = Conversions.ToDate(this.dateFechaFin.Text + " " + this.dateHoraFin.Text).ToString(Tools.strFormatoFechaLargo);
				List<string> list = new List<string>();
				bool flag3 = Operators.CompareString(this.lblTipoArchivo.Text, "ARCHIVO REAL", false) == 0;
				if (flag3)
				{
					this.lblAfectadboreal.Text = "1";
					string text5 = string.Concat(new string[] { "select distinct (idturno) from turnos where apertura between '", text3, "' and '", text4, "' and cierre is not null" });
					SqlDataReader sqlDataReader2 = (SqlDataReader)sqlQuery.execReader(text5);
					bool hasRows2 = sqlDataReader2.HasRows;
					if (hasRows2)
					{
						while (sqlDataReader2.Read())
						{
							list.Add(Conversions.ToString(sqlDataReader2[0]));
						}
						sqlDataReader2.Close();
					}
					this.progBar.Value = 20;
					string text8;
					try
					{
						foreach (string text6 in list)
						{
							string text7 = "Select g from h";
							SqlDataReader sqlDataReader3 = (SqlDataReader)sqlQuery_Conn.execReader_conn(text7);
							bool hasRows3 = sqlDataReader3.HasRows;
							if (hasRows3)
							{
								while (sqlDataReader3.Read())
								{
									bool flag4 = Operators.CompareString(Tools.Desencriptar(sqlDataReader3[0].ToString().Trim()), "1", false) == 0;
									if (flag4)
									{
										text8 = "select apertura from turnos where idturno = '" + text6 + "'";
										sqlDataReader2 = (SqlDataReader)sqlQuery.execReader(text8);
										bool hasRows4 = sqlDataReader2.HasRows;
										DateTime dateTime = default(DateTime);
										if (hasRows4)
										{
											while (sqlDataReader2.Read())
											{
												dateTime = Conversions.ToDate(sqlDataReader2[0]);
											}
										}
										sqlDataReader2.Close();
										text8 = "Select m from K where m = '" + dateTime.ToString(Tools.strFormatoFechaLargo) + "' ";
										SqlDataReader sqlDataReader4 = (SqlDataReader)sqlQuery_Conn.execReader_conn(text8);
										bool hasRows5 = sqlDataReader4.HasRows;
										if (!hasRows5)
										{
											text8 = string.Concat(new string[]
											{
												"Select ISNULL(SUM(totalalimentossindescuentos),0) as alimentos,ISNULL(SUM(totalbebidassindescuentos),0) as bebidas, ISNULL(SUM(totalotrossindescuentos),0) as otros, \r\n                                        ISNULL(SUM(totalcortesias),0) as cortesias,ISNULL(SUM(totaldescuentos),0) as descuentos, ISNULL(SUM(subtotal),0) as subtotal, ISNULL(SUM(totalimpuesto1),0) as iva, \r\n                                        ISNULL(SUM(total),0) as total, ISNULL(SUM(propina),0) as propina, ISNULL(SUM(total+propina),0) as totalconpropina,\r\n                                        ISNULL(SUM(nopersonas),0) as nopersonas,COUNT(folio) as cuentas ,  '",
												dateTime.ToString(Tools.strFormatoFechaLargo),
												"' from cheques where  idturno = '",
												text6,
												"' AND cierre is not null  and cancelado=0"
											});
											sqlDataReader2 = (SqlDataReader)sqlQuery.execReader(text8);
											bool hasRows6 = sqlDataReader2.HasRows;
											if (hasRows6)
											{
												while (sqlDataReader2.Read())
												{
													string text9 = Conversions.ToString(sqlDataReader2[0]);
													string text10 = Conversions.ToString(sqlDataReader2[1]);
													string text11 = Conversions.ToString(sqlDataReader2[2]);
													string text12 = Conversions.ToString(sqlDataReader2[3]);
													string text13 = Conversions.ToString(sqlDataReader2[4]);
													string text14 = Conversions.ToString(sqlDataReader2[5]);
													string text15 = Conversions.ToString(sqlDataReader2[6]);
													string text16 = Conversions.ToString(sqlDataReader2[7]);
													string text17 = Conversions.ToString(sqlDataReader2[8]);
													string text18 = Conversions.ToString(sqlDataReader2[9]);
													string text19 = Conversions.ToString(sqlDataReader2[10]);
													string text20 = Conversions.ToString(sqlDataReader2[11]);
													text8 = string.Concat(new string[]
													{
														"Insert into ",
														Tools.BaseDatos_Modulo,
														".dbo.K (a,b,c,d,e,f,g,h,i,j,k,l,m)\r\n\r\n                                                    Values ('",
														Tools.Encriptar(text9.ToString().Trim()),
														"',\r\n                                                            '",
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
														"',                                        \r\n                                                            '",
														Tools.Encriptar(text18.ToString().Trim()),
														"',\r\n                                                            '",
														Tools.Encriptar(text19.ToString().Trim()),
														"',\r\n                                                            '",
														Tools.Encriptar(text20.ToString().Trim()),
														"',\r\n                                                            '",
														dateTime.ToString(Tools.strFormatoFechaLargo),
														"')"
													});
													sqlQuery.execQuery(text8);
													this.progBar.Value = 25;
												}
												text8 = "   Select a.idproducto ,b.descripcion, a.precio,a.cantidad,a.hora  from cheqdet A\r\n                                                         Inner JOIN productos B on b.idproducto = a.idproducto where a.foliodet in  (select folio from cheques where idturno = '" + text6 + "' AND cierre is not null  and cancelado=0)";
												sqlDataReader2 = (SqlDataReader)sqlQuery.execReader(text8);
												bool hasRows7 = sqlDataReader2.HasRows;
												if (hasRows7)
												{
													while (sqlDataReader2.Read())
													{
														string text21 = Conversions.ToString(sqlDataReader2[0]);
														string text22 = Conversions.ToString(sqlDataReader2[1]);
														string text23 = Conversions.ToString(sqlDataReader2[2]);
														string text24 = Conversions.ToString(sqlDataReader2[3]);
														DateTime dateTime2 = Conversions.ToDate(sqlDataReader2[4]);
														text8 = string.Concat(new string[]
														{
															"Insert into ",
															Tools.BaseDatos_Modulo,
															".dbo.J (a,b,c,d,e)\r\n                                                        Values ('",
															Tools.Encriptar(text21.ToString().Trim()),
															"',\r\n                                                                '",
															Tools.Encriptar(text22.ToString().Trim()),
															"',\r\n                                                                '",
															Tools.Encriptar(text23.ToString().Trim()),
															"',\r\n                                                                '",
															Tools.Encriptar(text24.ToString().Trim()),
															"',\r\n                                                                '",
															dateTime2.ToString(Tools.strFormatoFechaLargo),
															"')"
														});
														sqlQuery.execQuery(text8);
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
					this.progBar.Value = 33;
					this.habilitaControles(false);
					string text25 = "";
					double num = 0.0;
					SqlQuery sqlQuery4 = new SqlQuery();
					SqlQuery sqlQuery5 = new SqlQuery();
					string text26 = this.cmbxSerie.Text;
					this.progBar.Value = 40;
					try
					{
						foreach (object obj5 in ((IEnumerable)this.DataGridProductosElimiminar.Rows))
						{
							DataGridViewRow dataGridViewRow = (DataGridViewRow)obj5;
							string text27 = Conversions.ToString(dataGridViewRow.Cells["foliodet"].Value);
							string text28 = Conversions.ToString(dataGridViewRow.Cells["Idproducto"].Value);
							this.lblidproductonew.Text = text28;
							string text29 = Conversions.ToString(dataGridViewRow.Cells["Movimiento"].Value);
							double num2 = Conversions.ToDouble(dataGridViewRow.Cells["Precio"].Value);
							double num3 = Conversions.ToDouble(dataGridViewRow.Cells["Impuestos"].Value);
							double num4 = Conversions.ToDouble(dataGridViewRow.Cells["Precio sin impuestos"].Value);
							text8 = string.Concat(new string[]
							{
								"UPDATE cheqdet set idproducto='",
								text28,
								"', precio='",
								num2.ToString("N2"),
								"' ,impuesto1='",
								num3.ToString("N2"),
								"' , preciosinimpuestos='",
								num4.ToString("N2"),
								"' where foliodet = '",
								text27.ToString(),
								"' and movimiento='",
								text29.ToString(),
								"'"
							});
							sqlQuery.execQuery(text8);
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
					this.progBar.Value = 40;
					try
					{
						foreach (object obj6 in ((IEnumerable)this.DataGridCheques.Rows))
						{
							object objectValue = RuntimeHelpers.GetObjectValue(obj6);
							bool flag5 = Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "Cells", new object[] { "Modificar" }, null, null, null), null, "Value", new object[0], null, null, null), true, false);
							if (flag5)
							{
								string text30 = Conversions.ToString(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "Cells", new object[] { "id_Folio" }, null, null, null), null, "Value", new object[0], null, null, null));
								double num5 = Conversions.ToDouble(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "Cells", new object[] { "Total con Descuento" }, null, null, null), null, "Value", new object[0], null, null, null));
								text8 = "select idturno from cheques where folio = '" + text30 + "'";
								sqlDataReader2 = (SqlDataReader)sqlQuery.execReader(text8);
								bool hasRows8 = sqlDataReader2.HasRows;
								if (hasRows8)
								{
									while (sqlDataReader2.Read())
									{
										string text31 = Conversions.ToString(sqlDataReader2[0]);
										this.lblidturnodelticket.Text = text31;
									}
									sqlDataReader2.Close();
								}
								text8 = " delete from chequespagos where folio = '" + text30 + "'";
								sqlQuery.execQuery(text8);
								bool flag6 = Operators.CompareString(text26, "Todas", false) == 0;
								if (flag6)
								{
									text8 = "update cheques Set  cambio=0  where folio = '" + text30 + "'";
									sqlQuery.execQuery(text8);
								}
								bool flag7 = Operators.CompareString(text26, "Todas", false) != 0;
								if (flag7)
								{
									text8 = string.Concat(new string[] { "update cheques Set  cambio=0  where folio = '", text30, "' and  seriefolio = '", text26, "'" });
									sqlQuery.execQuery(text8);
								}
								bool flag8 = Operators.CompareString(text26, "TODAS", false) == 0;
								if (flag8)
								{
									text8 = "SELECT Cantidad , Descuento , PreciosinImpuestos FROM Cheqdet Where foliodet='" + text30 + "' and descuento > 0";
									sqlDataReader2 = (SqlDataReader)sqlQuery.execReader(text8);
									bool hasRows9 = sqlDataReader2.HasRows;
									if (hasRows9)
									{
										text8 = "UPDATE Cheques set Totaldescuentos='0.00' , totaldescuentoycortesia='0.00' Where folio='" + text30 + "'";
										sqlQuery.execQuery(text8);
										while (sqlDataReader2.Read())
										{
											double num6 = Conversions.ToDouble(sqlDataReader2[0]);
											double num7 = Conversions.ToDouble(sqlDataReader2[1]);
											double num8 = Conversions.ToDouble(sqlDataReader2[2]);
											double num9 = num6 * num8 / 100.0 * num7;
											text8 = string.Concat(new string[]
											{
												"UPDATE Cheques set Totaldescuentos= Totaldescuentos +  '",
												num9.ToString("N2"),
												"' , totaldescuentoycortesia= totaldescuentoycortesia +'",
												num9.ToString("N2"),
												"' Where folio='",
												text30,
												"'"
											});
											sqlQuery.execQuery(text8);
										}
									}
									else
									{
										text8 = "UPDATE Cheques set Totaldescuentos='0.00' , totaldescuentoycortesia='0.00' Where folio='" + text30 + "'";
										sqlQuery.execQuery(text8);
									}
									sqlDataReader2.Close();
								}
								bool flag9 = Operators.CompareString(text26, "TODAS", false) != 0;
								if (flag9)
								{
									text8 = "SELECT Cantidad , Descuento , PreciosinImpuestos FROM Cheqdet Where foliodet='" + text30 + "' and descuento > 0";
									sqlDataReader2 = (SqlDataReader)sqlQuery.execReader(text8);
									bool hasRows10 = sqlDataReader2.HasRows;
									if (hasRows10)
									{
										text8 = "UPDATE Cheques set Totaldescuentos='0.00' , totaldescuentoycortesia='0.00' Where folio='" + text30 + "'";
										sqlQuery.execQuery(text8);
										while (sqlDataReader2.Read())
										{
											double num6 = Conversions.ToDouble(sqlDataReader2[0]);
											double num7 = Conversions.ToDouble(sqlDataReader2[1]);
											double num8 = Conversions.ToDouble(sqlDataReader2[2]);
											double num9 = num6 * num8 / 100.0 * num7;
											text8 = string.Concat(new string[]
											{
												"UPDATE Cheques set Totaldescuentos= Totaldescuentos +  '",
												num9.ToString("N2"),
												"' , totaldescuentoycortesia= totaldescuentoycortesia +'",
												num9.ToString("N2"),
												"' Where folio='",
												text30,
												"'"
											});
											sqlQuery.execQuery(text8);
										}
									}
									else
									{
										text8 = "UPDATE Cheques set Totaldescuentos='0.00' , totaldescuentoycortesia='0.00' Where folio='" + text30 + "'";
										sqlQuery.execQuery(text8);
									}
									sqlDataReader2.Close();
								}
								SqlQuery sqlQuery6 = new SqlQuery();
								bool flag10 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "Cells", new object[] { "Modificar" }, null, null, null), null, "Value", new object[0], null, null, null), true, false), Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "cells", new object[] { "Otros" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectNotEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "cells", new object[] { "Efectivo" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "cells", new object[] { "Vales" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "cells", new object[] { "Tarjeta" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)));
								if (flag10)
								{
									text8 = "SELECT i from H";
									sqlDataReader2 = (SqlDataReader)sqlQuery_Conn.execReader_conn(text8);
									bool flag11 = sqlDataReader2.Read();
									if (flag11)
									{
										string text32 = Tools.Desencriptar(sqlDataReader2[0].ToString().Trim());
										string text33 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text32.ToString() + "'";
										SqlDataReader sqlDataReader5 = (SqlDataReader)sqlQuery.execReader(text33);
										bool hasRows11 = sqlDataReader5.HasRows;
										if (hasRows11)
										{
											while (sqlDataReader5.Read())
											{
												string text34 = Conversions.ToString(sqlDataReader5[0]);
												string text35 = Conversions.ToString(sqlDataReader5[1]);
												try
												{
													text8 = string.Concat(new string[]
													{
														" insert into chequespagos (folio,idformadepago,importe,propina,tipodecambio,referencia,idturno_cierre,procesado,sistema_envio)\r\n                                        values ('",
														text30.ToString(),
														"','",
														text34.ToString(),
														"','",
														num5.ToString("N2"),
														"','0','1','','",
														this.lblidturnodelticket.Text,
														"','1','1')"
													});
													sqlQuery.execQuery(text8);
													bool flag12 = Operators.CompareString(text26, "Todas", false) == 0;
													if (flag12)
													{
														text8 = "Update cheques set efectivo='0.00' , tarjeta='0.00' , vales = '0.00' , otros='0.00' where folio= '" + text30 + "'";
														sqlQuery.execQuery(text8);
													}
													bool flag13 = Operators.CompareString(text26, "Todas", false) != 0;
													if (flag13)
													{
														text8 = string.Concat(new string[] { "Update cheques set efectivo='0.00' , tarjeta='0.00' , vales = '0.00' , otros='0.00' where folio= '", text30, "' and seriefolio = '", text26, "'" });
														sqlQuery.execQuery(text8);
													}
													bool flag14 = Conversions.ToDouble(text35) == 4.0;
													if (flag14)
													{
														bool flag15 = Operators.CompareString(text26, "Todas", false) == 0;
														if (flag15)
														{
															text8 = string.Concat(new string[]
															{
																"Update cheques set Otros = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
														bool flag16 = Operators.CompareString(text26, "Todas", false) != 0;
														if (flag16)
														{
															text8 = string.Concat(new string[]
															{
																"Update cheques set Otros = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"' and seriefolio = '",
																text26,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
													}
													bool flag17 = Conversions.ToDouble(text35) == 3.0;
													if (flag17)
													{
														bool flag18 = Operators.CompareString(text26, "Todas", false) == 0;
														if (flag18)
														{
															text8 = string.Concat(new string[]
															{
																"Update cheques set Vales = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
														bool flag19 = Operators.CompareString(text26, "Todas", false) != 0;
														if (flag19)
														{
															text8 = string.Concat(new string[]
															{
																"Update cheques set Vales = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"' and seriefolio = '",
																text26,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
													}
													bool flag20 = Conversions.ToDouble(text35) == 1.0;
													if (flag20)
													{
														bool flag21 = Operators.CompareString(text26, "Todas", false) == 0;
														if (flag21)
														{
															text8 = string.Concat(new string[]
															{
																"Update cheques set Efectivo = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
														bool flag22 = Operators.CompareString(text26, "Todas", false) != 0;
														if (flag22)
														{
															text8 = string.Concat(new string[]
															{
																"Update cheques set Efectivo = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"' and seriefolio = '",
																text26,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
													}
													bool flag23 = Conversions.ToDouble(text35) == 2.0;
													if (flag23)
													{
														bool flag24 = Operators.CompareString(text26, "Todas", false) == 0;
														if (flag24)
														{
															text8 = string.Concat(new string[]
															{
																"Update cheques set Tarjeta = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
														bool flag25 = Operators.CompareString(text26, "Todas", false) != 0;
														if (flag25)
														{
															text8 = string.Concat(new string[]
															{
																"Update cheques set Tarjeta = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"' and seriefolio = '",
																text26,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
													}
												}
												catch (Exception ex)
												{
												}
											}
										}
										sqlDataReader5.Close();
									}
									sqlDataReader2.Close();
								}
								bool flag26 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "Cells", new object[] { "Modificar" }, null, null, null), null, "Value", new object[0], null, null, null), true, false), Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "cells", new object[] { "Otros" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "cells", new object[] { "Efectivo" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "cells", new object[] { "Vales" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectNotEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "cells", new object[] { "Tarjeta" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)));
								if (flag26)
								{
									text8 = "SELECT j from H";
									sqlDataReader2 = (SqlDataReader)sqlQuery_Conn.execReader_conn(text8);
									bool flag27 = sqlDataReader2.Read();
									if (flag27)
									{
										string text36 = Tools.Desencriptar(sqlDataReader2[0].ToString().Trim());
										string text33 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text36.ToString() + "'";
										SqlDataReader sqlDataReader5 = (SqlDataReader)sqlQuery.execReader(text33);
										bool hasRows12 = sqlDataReader5.HasRows;
										if (hasRows12)
										{
											while (sqlDataReader5.Read())
											{
												string text34 = Conversions.ToString(sqlDataReader5[0]);
												string text35 = Conversions.ToString(sqlDataReader5[1]);
												try
												{
													text8 = string.Concat(new string[]
													{
														" insert into chequespagos (folio,idformadepago,importe,propina,tipodecambio,referencia,idturno_cierre,procesado,sistema_envio)\r\n                                        values ('",
														text30.ToString(),
														"','",
														text34.ToString(),
														"','",
														num5.ToString("N2"),
														"','0','1','','",
														this.lblidturnodelticket.Text,
														"','1','1')"
													});
													sqlQuery.execQuery(text8);
													bool flag28 = Operators.CompareString(text26, "Todas", false) == 0;
													if (flag28)
													{
														text8 = "Update cheques set efectivo='0.00' , tarjeta='0.00' , vales = '0.00' , otros='0.00' where folio= '" + text30 + "'";
														sqlQuery.execQuery(text8);
													}
													bool flag29 = Operators.CompareString(text26, "Todas", false) != 0;
													if (flag29)
													{
														text8 = string.Concat(new string[] { "Update cheques set efectivo='0.00' , tarjeta='0.00' , vales = '0.00' , otros='0.00' where folio= '", text30, "' and seriefolio = '", text26, "'" });
														sqlQuery.execQuery(text8);
													}
													bool flag30 = Conversions.ToDouble(text35) == 4.0;
													if (flag30)
													{
														bool flag31 = Operators.CompareString(text26, "Todas", false) == 0;
														if (flag31)
														{
															text8 = string.Concat(new string[]
															{
																"Update cheques set Otros = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
														bool flag32 = Operators.CompareString(text26, "Todas", false) != 0;
														if (flag32)
														{
															text8 = string.Concat(new string[]
															{
																"Update cheques set Otros = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"' and seriefolio = '",
																text26,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
													}
													bool flag33 = Conversions.ToDouble(text35) == 3.0;
													if (flag33)
													{
														bool flag34 = Operators.CompareString(text26, "Todas", false) == 0;
														if (flag34)
														{
															text8 = string.Concat(new string[]
															{
																"Update cheques set Vales = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
														bool flag35 = Operators.CompareString(text26, "Todas", false) != 0;
														if (flag35)
														{
															text8 = string.Concat(new string[]
															{
																"Update cheques set Vales = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"' and seriefolio = '",
																text26,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
													}
													bool flag36 = Conversions.ToDouble(text35) == 1.0;
													if (flag36)
													{
														bool flag37 = Operators.CompareString(text26, "Todas", false) == 0;
														if (flag37)
														{
															text8 = string.Concat(new string[]
															{
																"Update cheques set Efectivo = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
														bool flag38 = Operators.CompareString(text26, "Todas", false) != 0;
														if (flag38)
														{
															text8 = string.Concat(new string[]
															{
																"Update cheques set Efectivo = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"' and seriefolio = '",
																text26,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
													}
													bool flag39 = Conversions.ToDouble(text35) == 2.0;
													if (flag39)
													{
														bool flag40 = Operators.CompareString(text26, "Todas", false) == 0;
														if (flag40)
														{
															text8 = string.Concat(new string[]
															{
																"Update cheques set Tarjeta = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
														bool flag41 = Operators.CompareString(text26, "Todas", false) != 0;
														if (flag41)
														{
															text8 = string.Concat(new string[]
															{
																"Update cheques set Tarjeta = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"' and seriefolio = '",
																text26,
																"'"
															});
															sqlQuery.execQuery(text8);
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
								bool flag42 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "Cells", new object[] { "Modificar" }, null, null, null), null, "Value", new object[0], null, null, null), true, false), Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "cells", new object[] { "Otros" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "cells", new object[] { "Efectivo" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectNotEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "cells", new object[] { "Vales" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "cells", new object[] { "Tarjeta" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)));
								if (flag42)
								{
									text8 = "SELECT k from H";
									sqlDataReader2 = (SqlDataReader)sqlQuery_Conn.execReader_conn(text8);
									bool flag43 = sqlDataReader2.Read();
									if (flag43)
									{
										string text37 = Tools.Desencriptar(sqlDataReader2[0].ToString().Trim());
										string text33 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text37.ToString() + "'";
										SqlDataReader sqlDataReader5 = (SqlDataReader)sqlQuery.execReader(text33);
										bool hasRows13 = sqlDataReader5.HasRows;
										if (hasRows13)
										{
											while (sqlDataReader5.Read())
											{
												string text34 = Conversions.ToString(sqlDataReader5[0]);
												string text35 = Conversions.ToString(sqlDataReader5[1]);
												try
												{
													text8 = string.Concat(new string[]
													{
														" insert into chequespagos (folio,idformadepago,importe,propina,tipodecambio,referencia,idturno_cierre,procesado,sistema_envio)\r\n                                        values ('",
														text30.ToString(),
														"','",
														text34.ToString(),
														"','",
														num5.ToString("N2"),
														"','0','1','','",
														this.lblidturnodelticket.Text,
														"','1','1')"
													});
													sqlQuery.execQuery(text8);
													bool flag44 = Operators.CompareString(text26, "Todas", false) == 0;
													if (flag44)
													{
														text8 = "Update cheques set efectivo='0.00' , tarjeta='0.00' , vales = '0.00' , otros='0.00' where folio= '" + text30 + "'";
														sqlQuery.execQuery(text8);
													}
													bool flag45 = Operators.CompareString(text26, "Todas", false) != 0;
													if (flag45)
													{
														text8 = string.Concat(new string[] { "Update cheques set efectivo='0.00' , tarjeta='0.00' , vales = '0.00' , otros='0.00' where folio= '", text30, "' and seriefolio = '", text26, "'" });
														sqlQuery.execQuery(text8);
													}
													bool flag46 = Conversions.ToDouble(text35) == 4.0;
													if (flag46)
													{
														bool flag47 = Operators.CompareString(text26, "Todas", false) == 0;
														if (flag47)
														{
															text8 = string.Concat(new string[]
															{
																"Update cheques set Otros = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
														bool flag48 = Operators.CompareString(text26, "Todas", false) != 0;
														if (flag48)
														{
															text8 = string.Concat(new string[]
															{
																"Update cheques set Otros = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"' and seriefolio = '",
																text26,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
													}
													bool flag49 = Conversions.ToDouble(text35) == 3.0;
													if (flag49)
													{
														bool flag50 = Operators.CompareString(text26, "Todas", false) == 0;
														if (flag50)
														{
															text8 = string.Concat(new string[]
															{
																"Update cheques set Vales = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
														bool flag51 = Operators.CompareString(text26, "Todas", false) != 0;
														if (flag51)
														{
															text8 = string.Concat(new string[]
															{
																"Update cheques set Vales = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"' and seriefolio = '",
																text26,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
													}
													bool flag52 = Conversions.ToDouble(text35) == 1.0;
													if (flag52)
													{
														bool flag53 = Operators.CompareString(text26, "Todas", false) == 0;
														if (flag53)
														{
															text8 = string.Concat(new string[]
															{
																"Update cheques set Efectivo = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
														bool flag54 = Operators.CompareString(text26, "Todas", false) != 0;
														if (flag54)
														{
															text8 = string.Concat(new string[]
															{
																"Update cheques set Efectivo = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"' and seriefolio = '",
																text26,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
													}
													bool flag55 = Conversions.ToDouble(text35) == 2.0;
													if (flag55)
													{
														bool flag56 = Operators.CompareString(text26, "Todas", false) == 0;
														if (flag56)
														{
															text8 = string.Concat(new string[]
															{
																"Update cheques set Tarjeta = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
														bool flag57 = Operators.CompareString(text26, "Todas", false) != 0;
														if (flag57)
														{
															text8 = string.Concat(new string[]
															{
																"Update cheques set Tarjeta = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"' and seriefolio = '",
																text26,
																"'"
															});
															sqlQuery.execQuery(text8);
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
								this.progBar.Value = 50;
								bool flag58 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "Cells", new object[] { "Modificar" }, null, null, null), null, "Value", new object[0], null, null, null), true, false), Operators.CompareObjectNotEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "cells", new object[] { "Otros" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "cells", new object[] { "Efectivo" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "cells", new object[] { "Vales" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "cells", new object[] { "Tarjeta" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)));
								if (flag58)
								{
									text8 = "SELECT l from H";
									sqlDataReader2 = (SqlDataReader)sqlQuery_Conn.execReader_conn(text8);
									bool flag59 = sqlDataReader2.Read();
									if (flag59)
									{
										string text38 = Tools.Desencriptar(sqlDataReader2[0].ToString().Trim());
										string text33 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text38.ToString() + "'";
										SqlDataReader sqlDataReader5 = (SqlDataReader)sqlQuery.execReader(text33);
										bool hasRows14 = sqlDataReader5.HasRows;
										if (hasRows14)
										{
											while (sqlDataReader5.Read())
											{
												string text34 = Conversions.ToString(sqlDataReader5[0]);
												string text35 = Conversions.ToString(sqlDataReader5[1]);
												try
												{
													text8 = string.Concat(new string[]
													{
														" insert into chequespagos (folio,idformadepago,importe,propina,tipodecambio,referencia,idturno_cierre,procesado,sistema_envio)\r\n                values ('",
														text30.ToString(),
														"','",
														text34.ToString(),
														"','",
														num5.ToString("N2"),
														"','0','1','','",
														this.lblidturnodelticket.Text,
														"','1','1')"
													});
													sqlQuery.execQuery(text8);
													bool flag60 = Operators.CompareString(text26, "Todas", false) == 0;
													if (flag60)
													{
														text8 = "Update cheques set efectivo='0.00' , tarjeta='0.00' , vales = '0.00' , otros='0.00' where folio= '" + text30 + "'";
														sqlQuery.execQuery(text8);
													}
													bool flag61 = Operators.CompareString(text26, "Todas", false) != 0;
													if (flag61)
													{
														text8 = string.Concat(new string[] { "Update cheques set efectivo='0.00' , tarjeta='0.00' , vales = '0.00' , otros='0.00' where folio= '", text30, "'  and seriefolio = '", text26, "'" });
														sqlQuery.execQuery(text8);
													}
													bool flag62 = Conversions.ToDouble(text35) == 4.0;
													if (flag62)
													{
														bool flag63 = Operators.CompareString(text26, "Todas", false) == 0;
														if (flag63)
														{
															text8 = string.Concat(new string[]
															{
																"Update cheques set Otros = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
														bool flag64 = Operators.CompareString(text26, "Todas", false) != 0;
														if (flag64)
														{
															text8 = string.Concat(new string[]
															{
																"Update cheques set Otros = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"'  and seriefolio = '",
																text26,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
													}
													bool flag65 = Conversions.ToDouble(text35) == 3.0;
													if (flag65)
													{
														bool flag66 = Operators.CompareString(text26, "Todas", false) == 0;
														if (flag66)
														{
															text8 = string.Concat(new string[]
															{
																"Update cheques set Vales = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
														bool flag67 = Operators.CompareString(text26, "Todas", false) != 0;
														if (flag67)
														{
															text8 = string.Concat(new string[]
															{
																"Update cheques set Vales = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"'  and seriefolio = '",
																text26,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
													}
													bool flag68 = Conversions.ToDouble(text35) == 1.0;
													if (flag68)
													{
														bool flag69 = Operators.CompareString(text26, "Todas", false) == 0;
														if (flag69)
														{
															text8 = string.Concat(new string[]
															{
																"Update cheques set Efectivo = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
														bool flag70 = Operators.CompareString(text26, "Todas", false) != 0;
														if (flag70)
														{
															text8 = string.Concat(new string[]
															{
																"Update cheques set Efectivo = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"' and seriefolio = '",
																text26,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
													}
													bool flag71 = Conversions.ToDouble(text35) == 2.0;
													if (flag71)
													{
														bool flag72 = Operators.CompareString(text26, "Todas", false) == 0;
														if (flag72)
														{
															text8 = string.Concat(new string[]
															{
																"Update cheques set Tarjeta = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
														bool flag73 = Operators.CompareString(text26, "Todas", false) != 0;
														if (flag73)
														{
															text8 = string.Concat(new string[]
															{
																"Update cheques set Tarjeta = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"' and seriefolio = '",
																text26,
																"'"
															});
															sqlQuery.execQuery(text8);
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
								bool flag74 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "Cells", new object[] { "Modificar" }, null, null, null), null, "Value", new object[0], null, null, null), true, false), Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "cells", new object[] { "Otros" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectNotEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "cells", new object[] { "Efectivo" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "cells", new object[] { "Vales" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectNotEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "cells", new object[] { "Tarjeta" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)));
								if (flag74)
								{
									text8 = "SELECT m from H";
									sqlDataReader2 = (SqlDataReader)sqlQuery_Conn.execReader_conn(text8);
									bool flag75 = sqlDataReader2.Read();
									if (flag75)
									{
										string text39 = Tools.Desencriptar(sqlDataReader2[0].ToString().Trim());
										string text33 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text39.ToString() + "'";
										SqlDataReader sqlDataReader5 = (SqlDataReader)sqlQuery.execReader(text33);
										bool hasRows15 = sqlDataReader5.HasRows;
										if (hasRows15)
										{
											while (sqlDataReader5.Read())
											{
												string text34 = Conversions.ToString(sqlDataReader5[0]);
												string text35 = Conversions.ToString(sqlDataReader5[1]);
												try
												{
													text8 = string.Concat(new string[]
													{
														" insert into chequespagos (folio,idformadepago,importe,propina,tipodecambio,referencia,idturno_cierre,procesado,sistema_envio)\r\n                values ('",
														text30.ToString(),
														"','",
														text34.ToString(),
														"','",
														num5.ToString("N2"),
														"','0','1','','",
														this.lblidturnodelticket.Text,
														"','1','1')"
													});
													sqlQuery.execQuery(text8);
													bool flag76 = Operators.CompareString(text26, "Todas", false) == 0;
													if (flag76)
													{
														text8 = "Update cheques set efectivo='0.00' , tarjeta='0.00' , vales = '0.00' , otros='0.00' where folio= '" + text30 + "'";
														sqlQuery.execQuery(text8);
													}
													bool flag77 = Operators.CompareString(text26, "Todas", false) != 0;
													if (flag77)
													{
														text8 = string.Concat(new string[] { "Update cheques set efectivo='0.00' , tarjeta='0.00' , vales = '0.00' , otros='0.00' where folio= '", text30, "' and seriefolio = '", text26, "'" });
														sqlQuery.execQuery(text8);
													}
													bool flag78 = Conversions.ToDouble(text35) == 4.0;
													if (flag78)
													{
														bool flag79 = Operators.CompareString(text26, "Todas", false) == 0;
														if (flag79)
														{
															text8 = string.Concat(new string[]
															{
																"Update cheques set Otros = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
														bool flag80 = Operators.CompareString(text26, "Todas", false) != 0;
														if (flag80)
														{
															text8 = string.Concat(new string[]
															{
																"Update cheques set Otros = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"' and seriefolio = '",
																text26,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
													}
													bool flag81 = Conversions.ToDouble(text35) == 3.0;
													if (flag81)
													{
														bool flag82 = Operators.CompareString(text26, "Todas", false) == 0;
														if (flag82)
														{
															text8 = string.Concat(new string[]
															{
																"Update cheques set Vales = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
														bool flag83 = Operators.CompareString(text26, "Todas", false) != 0;
														if (flag83)
														{
															text8 = string.Concat(new string[]
															{
																"Update cheques set Vales = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"' and seriefolio = '",
																text26,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
													}
													bool flag84 = Conversions.ToDouble(text35) == 1.0;
													if (flag84)
													{
														bool flag85 = Operators.CompareString(text26, "Todas", false) == 0;
														if (flag85)
														{
															text8 = string.Concat(new string[]
															{
																"Update cheques set Efectivo = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
														bool flag86 = Operators.CompareString(text26, "Todas", false) != 0;
														if (flag86)
														{
															text8 = string.Concat(new string[]
															{
																"Update cheques set Efectivo = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"' and seriefolio = '",
																text26,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
													}
													bool flag87 = Conversions.ToDouble(text35) == 2.0;
													if (flag87)
													{
														bool flag88 = Operators.CompareString(text26, "Todas", false) == 0;
														if (flag88)
														{
															text8 = string.Concat(new string[]
															{
																"Update cheques set Tarjeta = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
														bool flag89 = Operators.CompareString(text26, "Todas", false) != 0;
														if (flag89)
														{
															text8 = string.Concat(new string[]
															{
																"Update cheques set Tarjeta = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"' and seriefolio = '",
																text26,
																"'"
															});
															sqlQuery.execQuery(text8);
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
								bool flag90 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "Cells", new object[] { "Modificar" }, null, null, null), null, "Value", new object[0], null, null, null), true, false), Operators.CompareObjectNotEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "cells", new object[] { "Otros" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectNotEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "cells", new object[] { "Efectivo" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "cells", new object[] { "Vales" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "cells", new object[] { "Tarjeta" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)));
								if (flag90)
								{
									text8 = "SELECT m from H";
									sqlDataReader2 = (SqlDataReader)sqlQuery_Conn.execReader_conn(text8);
									bool flag91 = sqlDataReader2.Read();
									if (flag91)
									{
										string text39 = Tools.Desencriptar(sqlDataReader2[0].ToString().Trim());
										string text33 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text39.ToString() + "'";
										SqlDataReader sqlDataReader5 = (SqlDataReader)sqlQuery.execReader(text33);
										bool hasRows16 = sqlDataReader5.HasRows;
										if (hasRows16)
										{
											while (sqlDataReader5.Read())
											{
												string text34 = Conversions.ToString(sqlDataReader5[0]);
												string text35 = Conversions.ToString(sqlDataReader5[1]);
												try
												{
													text8 = string.Concat(new string[]
													{
														" insert into chequespagos (folio,idformadepago,importe,propina,tipodecambio,referencia,idturno_cierre,procesado,sistema_envio)\r\n                values ('",
														text30.ToString(),
														"','",
														text34.ToString(),
														"','",
														num5.ToString("N2"),
														"','0','1','','",
														this.lblidturnodelticket.Text,
														"','1','1')"
													});
													sqlQuery.execQuery(text8);
													bool flag92 = Operators.CompareString(text26, "Todas", false) == 0;
													if (flag92)
													{
														text8 = "Update cheques set efectivo='0.00' , tarjeta='0.00' , vales = '0.00' , otros='0.00' where folio= '" + text30 + "'";
														sqlQuery.execQuery(text8);
													}
													bool flag93 = Operators.CompareString(text26, "Todas", false) != 0;
													if (flag93)
													{
														text8 = string.Concat(new string[] { "Update cheques set efectivo='0.00' , tarjeta='0.00' , vales = '0.00' , otros='0.00' where folio= '", text30, "' and seriefolio = '", text26, "'" });
														sqlQuery.execQuery(text8);
													}
													bool flag94 = Conversions.ToDouble(text35) == 4.0;
													if (flag94)
													{
														bool flag95 = Operators.CompareString(text26, "Todas", false) == 0;
														if (flag95)
														{
															text8 = string.Concat(new string[]
															{
																"Update cheques set Otros = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
														bool flag96 = Operators.CompareString(text26, "Todas", false) != 0;
														if (flag96)
														{
															text8 = string.Concat(new string[]
															{
																"Update cheques set Otros = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"' and seriefolio = '",
																text26,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
													}
													bool flag97 = Conversions.ToDouble(text35) == 3.0;
													if (flag97)
													{
														bool flag98 = Operators.CompareString(text26, "Todas", false) == 0;
														if (flag98)
														{
															text8 = string.Concat(new string[]
															{
																"Update cheques set Vales = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
														bool flag99 = Operators.CompareString(text26, "Todas", false) != 0;
														if (flag99)
														{
															text8 = string.Concat(new string[]
															{
																"Update cheques set Vales = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"' and seriefolio = '",
																text26,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
													}
													bool flag100 = Conversions.ToDouble(text35) == 1.0;
													if (flag100)
													{
														bool flag101 = Operators.CompareString(text26, "Todas", false) == 0;
														if (flag101)
														{
															text8 = string.Concat(new string[]
															{
																"Update cheques set Efectivo = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
														bool flag102 = Operators.CompareString(text26, "Todas", false) != 0;
														if (flag102)
														{
															text8 = string.Concat(new string[]
															{
																"Update cheques set Efectivo = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"' and seriefolio = '",
																text26,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
													}
													bool flag103 = Conversions.ToDouble(text35) == 2.0;
													if (flag103)
													{
														bool flag104 = Operators.CompareString(text26, "Todas", false) == 0;
														if (flag104)
														{
															text8 = string.Concat(new string[]
															{
																"Update cheques set Tarjeta = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
														bool flag105 = Operators.CompareString(text26, "Todas", false) != 0;
														if (flag105)
														{
															text8 = string.Concat(new string[]
															{
																"Update cheques set Tarjeta = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"' and seriefolio = '",
																text26,
																"'"
															});
															sqlQuery.execQuery(text8);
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
								bool flag106 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "Cells", new object[] { "Modificar" }, null, null, null), null, "Value", new object[0], null, null, null), true, false), Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "cells", new object[] { "Otros" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectNotEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "cells", new object[] { "Efectivo" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectNotEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "cells", new object[] { "Vales" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "cells", new object[] { "Tarjeta" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)));
								if (flag106)
								{
									text8 = "SELECT m from H";
									sqlDataReader2 = (SqlDataReader)sqlQuery_Conn.execReader_conn(text8);
									bool flag107 = sqlDataReader2.Read();
									if (flag107)
									{
										string text39 = Tools.Desencriptar(sqlDataReader2[0].ToString().Trim());
										string text33 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text39.ToString() + "'";
										SqlDataReader sqlDataReader5 = (SqlDataReader)sqlQuery.execReader(text33);
										bool hasRows17 = sqlDataReader5.HasRows;
										if (hasRows17)
										{
											while (sqlDataReader5.Read())
											{
												string text34 = Conversions.ToString(sqlDataReader5[0]);
												string text35 = Conversions.ToString(sqlDataReader5[1]);
												try
												{
													text8 = string.Concat(new string[]
													{
														" insert into chequespagos (folio,idformadepago,importe,propina,tipodecambio,referencia,idturno_cierre,procesado,sistema_envio)\r\n                values ('",
														text30.ToString(),
														"','",
														text34.ToString(),
														"','",
														num5.ToString("N2"),
														"','0','1','','",
														this.lblidturnodelticket.Text,
														"','1','1')"
													});
													sqlQuery.execQuery(text8);
													bool flag108 = Operators.CompareString(text26, "Todas", false) == 0;
													if (flag108)
													{
														text8 = "Update cheques set efectivo='0.00' , tarjeta='0.00' , vales = '0.00' , otros='0.00' where folio= '" + text30 + "'";
														sqlQuery.execQuery(text8);
													}
													bool flag109 = Operators.CompareString(text26, "Todas", false) != 0;
													if (flag109)
													{
														text8 = string.Concat(new string[] { "Update cheques set efectivo='0.00' , tarjeta='0.00' , vales = '0.00' , otros='0.00' where folio= '", text30, "' and seriefolio = '", text26, "'" });
														sqlQuery.execQuery(text8);
													}
													bool flag110 = Conversions.ToDouble(text35) == 4.0;
													if (flag110)
													{
														bool flag111 = Operators.CompareString(text26, "Todas", false) == 0;
														if (flag111)
														{
															text8 = string.Concat(new string[]
															{
																"Update cheques set Otros = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
														bool flag112 = Operators.CompareString(text26, "Todas", false) != 0;
														if (flag112)
														{
															text8 = string.Concat(new string[]
															{
																"Update cheques set Otros = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"' and seriefolio = '",
																text26,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
													}
													bool flag113 = Conversions.ToDouble(text35) == 3.0;
													if (flag113)
													{
														bool flag114 = Operators.CompareString(text26, "Todas", false) == 0;
														if (flag114)
														{
															text8 = string.Concat(new string[]
															{
																"Update cheques set Vales = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
														bool flag115 = Operators.CompareString(text26, "Todas", false) != 0;
														if (flag115)
														{
															text8 = string.Concat(new string[]
															{
																"Update cheques set Vales = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"' and seriefolio = '",
																text26,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
													}
													bool flag116 = Conversions.ToDouble(text35) == 1.0;
													if (flag116)
													{
														bool flag117 = Operators.CompareString(text26, "Todas", false) == 0;
														if (flag117)
														{
															text8 = string.Concat(new string[]
															{
																"Update cheques set Efectivo = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
														bool flag118 = Operators.CompareString(text26, "Todas", false) != 0;
														if (flag118)
														{
															text8 = string.Concat(new string[]
															{
																"Update cheques set Efectivo = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"' and seriefolio = '",
																text26,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
													}
													bool flag119 = Conversions.ToDouble(text35) == 2.0;
													if (flag119)
													{
														bool flag120 = Operators.CompareString(text26, "Todas", false) == 0;
														if (flag120)
														{
															text8 = string.Concat(new string[]
															{
																"Update cheques set Tarjeta = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
														bool flag121 = Operators.CompareString(text26, "Todas", false) != 0;
														if (flag121)
														{
															text8 = string.Concat(new string[]
															{
																"Update cheques set Tarjeta = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"' and seriefolio = '",
																text26,
																"'"
															});
															sqlQuery.execQuery(text8);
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
								bool flag122 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "Cells", new object[] { "Modificar" }, null, null, null), null, "Value", new object[0], null, null, null), true, false), Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "cells", new object[] { "Otros" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "cells", new object[] { "Efectivo" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectNotEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "cells", new object[] { "Vales" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectNotEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "cells", new object[] { "Tarjeta" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)));
								if (flag122)
								{
									text8 = "SELECT m from H";
									sqlDataReader2 = (SqlDataReader)sqlQuery_Conn.execReader_conn(text8);
									bool flag123 = sqlDataReader2.Read();
									if (flag123)
									{
										string text39 = Tools.Desencriptar(sqlDataReader2[0].ToString().Trim());
										string text33 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text39.ToString() + "'";
										SqlDataReader sqlDataReader5 = (SqlDataReader)sqlQuery.execReader(text33);
										bool hasRows18 = sqlDataReader5.HasRows;
										if (hasRows18)
										{
											while (sqlDataReader5.Read())
											{
												string text34 = Conversions.ToString(sqlDataReader5[0]);
												string text35 = Conversions.ToString(sqlDataReader5[1]);
												try
												{
													text8 = string.Concat(new string[]
													{
														" insert into chequespagos (folio,idformadepago,importe,propina,tipodecambio,referencia,idturno_cierre,procesado,sistema_envio)\r\n                values ('",
														text30.ToString(),
														"','",
														text34.ToString(),
														"','",
														num5.ToString("N2"),
														"','0','1','','",
														this.lblidturnodelticket.Text,
														"','1','1')"
													});
													sqlQuery.execQuery(text8);
													bool flag124 = Operators.CompareString(text26, "Todas", false) == 0;
													if (flag124)
													{
														text8 = "Update cheques set efectivo='0.00' , tarjeta='0.00' , vales = '0.00' , otros='0.00' where folio= '" + text30 + "'";
														sqlQuery.execQuery(text8);
													}
													bool flag125 = Operators.CompareString(text26, "Todas", false) != 0;
													if (flag125)
													{
														text8 = string.Concat(new string[] { "Update cheques set efectivo='0.00' , tarjeta='0.00' , vales = '0.00' , otros='0.00' where folio= '", text30, "' and seriefolio = '", text26, "'" });
														sqlQuery.execQuery(text8);
													}
													bool flag126 = Conversions.ToDouble(text35) == 4.0;
													if (flag126)
													{
														bool flag127 = Operators.CompareString(text26, "Todas", false) == 0;
														if (flag127)
														{
															text8 = string.Concat(new string[]
															{
																"Update cheques set Otros = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
														bool flag128 = Operators.CompareString(text26, "Todas", false) != 0;
														if (flag128)
														{
															text8 = string.Concat(new string[]
															{
																"Update cheques set Otros = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"' and seriefolio = '",
																text26,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
													}
													bool flag129 = Conversions.ToDouble(text35) == 3.0;
													if (flag129)
													{
														bool flag130 = Operators.CompareString(text26, "Todas", false) == 0;
														if (flag130)
														{
															text8 = string.Concat(new string[]
															{
																"Update cheques set Vales = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
														bool flag131 = Operators.CompareString(text26, "Todas", false) != 0;
														if (flag131)
														{
															text8 = string.Concat(new string[]
															{
																"Update cheques set Vales = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"' and seriefolio = '",
																text26,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
													}
													bool flag132 = Conversions.ToDouble(text35) == 1.0;
													if (flag132)
													{
														bool flag133 = Operators.CompareString(text26, "Todas", false) == 0;
														if (flag133)
														{
															text8 = string.Concat(new string[]
															{
																"Update cheques set Efectivo = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
														bool flag134 = Operators.CompareString(text26, "Todas", false) != 0;
														if (flag134)
														{
															text8 = string.Concat(new string[]
															{
																"Update cheques set Efectivo = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"' and seriefolio = '",
																text26,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
													}
													bool flag135 = Conversions.ToDouble(text35) == 2.0;
													if (flag135)
													{
														bool flag136 = Operators.CompareString(text26, "Todas", false) == 0;
														if (flag136)
														{
															text8 = string.Concat(new string[]
															{
																"Update cheques set Tarjeta = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
														bool flag137 = Operators.CompareString(text26, "Todas", false) != 0;
														if (flag137)
														{
															text8 = string.Concat(new string[]
															{
																"Update cheques set Tarjeta = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"' and seriefolio = '",
																text26,
																"'"
															});
															sqlQuery.execQuery(text8);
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
								bool flag138 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "Cells", new object[] { "Modificar" }, null, null, null), null, "Value", new object[0], null, null, null), true, false), Operators.CompareObjectNotEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "cells", new object[] { "Otros" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "cells", new object[] { "Efectivo" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "cells", new object[] { "Vales" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectNotEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "cells", new object[] { "Tarjeta" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)));
								if (flag138)
								{
									text8 = "SELECT m from H";
									sqlDataReader2 = (SqlDataReader)sqlQuery_Conn.execReader_conn(text8);
									bool flag139 = sqlDataReader2.Read();
									if (flag139)
									{
										string text39 = Tools.Desencriptar(sqlDataReader2[0].ToString().Trim());
										string text33 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text39.ToString() + "'";
										SqlDataReader sqlDataReader5 = (SqlDataReader)sqlQuery.execReader(text33);
										bool hasRows19 = sqlDataReader5.HasRows;
										if (hasRows19)
										{
											while (sqlDataReader5.Read())
											{
												string text34 = Conversions.ToString(sqlDataReader5[0]);
												string text35 = Conversions.ToString(sqlDataReader5[1]);
												try
												{
													text8 = string.Concat(new string[]
													{
														" insert into chequespagos (folio,idformadepago,importe,propina,tipodecambio,referencia,idturno_cierre,procesado,sistema_envio)\r\n                values ('",
														text30.ToString(),
														"','",
														text34.ToString(),
														"','",
														num5.ToString("N2"),
														"','0','1','','",
														this.lblidturnodelticket.Text,
														"','1','1')"
													});
													sqlQuery.execQuery(text8);
													bool flag140 = Operators.CompareString(text26, "Todas", false) == 0;
													if (flag140)
													{
														text8 = "Update cheques set efectivo='0.00' , tarjeta='0.00' , vales = '0.00' , otros='0.00' where folio= '" + text30 + "'";
														sqlQuery.execQuery(text8);
													}
													bool flag141 = Operators.CompareString(text26, "Todas", false) != 0;
													if (flag141)
													{
														text8 = string.Concat(new string[] { "Update cheques set efectivo='0.00' , tarjeta='0.00' , vales = '0.00' , otros='0.00' where folio= '", text30, "' and seriefolio = '", text26, "'" });
														sqlQuery.execQuery(text8);
													}
													bool flag142 = Conversions.ToDouble(text35) == 4.0;
													if (flag142)
													{
														bool flag143 = Operators.CompareString(text26, "Todas", false) == 0;
														if (flag143)
														{
															text8 = string.Concat(new string[]
															{
																"Update cheques set Otros = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
														bool flag144 = Operators.CompareString(text26, "Todas", false) != 0;
														if (flag144)
														{
															text8 = string.Concat(new string[]
															{
																"Update cheques set Otros = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"' and seriefolio = '",
																text26,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
													}
													bool flag145 = Conversions.ToDouble(text35) == 3.0;
													if (flag145)
													{
														bool flag146 = Operators.CompareString(text26, "Todas", false) == 0;
														if (flag146)
														{
															text8 = string.Concat(new string[]
															{
																"Update cheques set Vales = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
														bool flag147 = Operators.CompareString(text26, "Todas", false) != 0;
														if (flag147)
														{
															text8 = string.Concat(new string[]
															{
																"Update cheques set Vales = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"' and seriefolio = '",
																text26,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
													}
													bool flag148 = Conversions.ToDouble(text35) == 1.0;
													if (flag148)
													{
														bool flag149 = Operators.CompareString(text26, "Todas", false) == 0;
														if (flag149)
														{
															text8 = string.Concat(new string[]
															{
																"Update cheques set Efectivo = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
														bool flag150 = Operators.CompareString(text26, "Todas", false) != 0;
														if (flag150)
														{
															text8 = string.Concat(new string[]
															{
																"Update cheques set Efectivo = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"' and seriefolio = '",
																text26,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
													}
													bool flag151 = Conversions.ToDouble(text35) == 2.0;
													if (flag151)
													{
														bool flag152 = Operators.CompareString(text26, "Todas", false) == 0;
														if (flag152)
														{
															text8 = string.Concat(new string[]
															{
																"Update cheques set Tarjeta = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
														bool flag153 = Operators.CompareString(text26, "Todas", false) != 0;
														if (flag153)
														{
															text8 = string.Concat(new string[]
															{
																"Update cheques set Tarjeta = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"' and seriefolio = '",
																text26,
																"'"
															});
															sqlQuery.execQuery(text8);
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
								bool flag154 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "Cells", new object[] { "Modificar" }, null, null, null), null, "Value", new object[0], null, null, null), true, false), Operators.CompareObjectNotEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "cells", new object[] { "Otros" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "cells", new object[] { "Efectivo" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectNotEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "cells", new object[] { "Vales" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "cells", new object[] { "Tarjeta" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)));
								if (flag154)
								{
									text8 = "SELECT m from H";
									sqlDataReader2 = (SqlDataReader)sqlQuery_Conn.execReader_conn(text8);
									bool flag155 = sqlDataReader2.Read();
									if (flag155)
									{
										string text39 = Tools.Desencriptar(sqlDataReader2[0].ToString().Trim());
										string text33 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text39.ToString() + "'";
										SqlDataReader sqlDataReader5 = (SqlDataReader)sqlQuery.execReader(text33);
										bool hasRows20 = sqlDataReader5.HasRows;
										if (hasRows20)
										{
											while (sqlDataReader5.Read())
											{
												string text34 = Conversions.ToString(sqlDataReader5[0]);
												string text35 = Conversions.ToString(sqlDataReader5[1]);
												try
												{
													text8 = string.Concat(new string[]
													{
														" insert into chequespagos (folio,idformadepago,importe,propina,tipodecambio,referencia,idturno_cierre,procesado,sistema_envio)\r\n                values ('",
														text30.ToString(),
														"','",
														text34.ToString(),
														"','",
														num5.ToString("N2"),
														"','0','1','','",
														this.lblidturnodelticket.Text,
														"','1','1')"
													});
													sqlQuery.execQuery(text8);
													bool flag156 = Operators.CompareString(text26, "Todas", false) == 0;
													if (flag156)
													{
														text8 = "Update cheques set efectivo='0.00' , tarjeta='0.00' , vales = '0.00' , otros='0.00' where folio= '" + text30 + "'";
														sqlQuery.execQuery(text8);
													}
													bool flag157 = Operators.CompareString(text26, "Todas", false) != 0;
													if (flag157)
													{
														text8 = string.Concat(new string[] { "Update cheques set efectivo='0.00' , tarjeta='0.00' , vales = '0.00' , otros='0.00' where folio= '", text30, "' and seriefolio = '", text26, "'" });
														sqlQuery.execQuery(text8);
													}
													bool flag158 = Conversions.ToDouble(text35) == 4.0;
													if (flag158)
													{
														bool flag159 = Operators.CompareString(text26, "Todas", false) == 0;
														if (flag159)
														{
															text8 = string.Concat(new string[]
															{
																"Update cheques set Otros = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
														bool flag160 = Operators.CompareString(text26, "Todas", false) != 0;
														if (flag160)
														{
															text8 = string.Concat(new string[]
															{
																"Update cheques set Otros = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"' and seriefolio = '",
																text26,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
													}
													bool flag161 = Conversions.ToDouble(text35) == 3.0;
													if (flag161)
													{
														bool flag162 = Operators.CompareString(text26, "Todas", false) == 0;
														if (flag162)
														{
															text8 = string.Concat(new string[]
															{
																"Update cheques set Vales = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
														bool flag163 = Operators.CompareString(text26, "Todas", false) != 0;
														if (flag163)
														{
															text8 = string.Concat(new string[]
															{
																"Update cheques set Vales = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"' and seriefolio = '",
																text26,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
													}
													bool flag164 = Conversions.ToDouble(text35) == 1.0;
													if (flag164)
													{
														bool flag165 = Operators.CompareString(text26, "Todas", false) == 0;
														if (flag165)
														{
															text8 = string.Concat(new string[]
															{
																"Update cheques set Efectivo = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
														bool flag166 = Operators.CompareString(text26, "Todas", false) != 0;
														if (flag166)
														{
															text8 = string.Concat(new string[]
															{
																"Update cheques set Efectivo = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"' and seriefolio = '",
																text26,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
													}
													bool flag167 = Conversions.ToDouble(text35) == 2.0;
													if (flag167)
													{
														bool flag168 = Operators.CompareString(text26, "Todas", false) == 0;
														if (flag168)
														{
															text8 = string.Concat(new string[]
															{
																"Update cheques set Tarjeta = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
														bool flag169 = Operators.CompareString(text26, "Todas", false) != 0;
														if (flag169)
														{
															text8 = string.Concat(new string[]
															{
																"Update cheques set Tarjeta = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"' and seriefolio = '",
																text26,
																"'"
															});
															sqlQuery.execQuery(text8);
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
								double num10 = default(double);
								try
								{
									text8 = "select ISNULL(sum(preciosinimpuestos*cantidad/100 *impuesto1),0) from cheqdet where foliodet = '" + text30 + "'";
									sqlDataReader2 = (SqlDataReader)sqlQuery.execReader(text8);
									bool flag170 = sqlDataReader2.Read();
									if (flag170)
									{
										num10 = Conversions.ToDouble(sqlDataReader2[0]);
									}
									text8 = "select ISNULL(sum(precio*cantidad-(preciosinimpuestos*cantidad/100*impuesto1)),0) from cheqdet where foliodet = '" + text30 + "'";
									sqlDataReader2 = (SqlDataReader)sqlQuery.execReader(text8);
									bool flag171 = sqlDataReader2.Read();
									double num11 = default(double);
									if (flag171)
									{
										num11 = Conversions.ToDouble(sqlDataReader2[0]);
									}
									bool flag172 = Operators.CompareString(text26, "Todas", false) == 0;
									if (flag172)
									{
										text8 = string.Concat(new string[]
										{
											"Update cheques set total = '",
											num5.ToString("N2"),
											"' , subtotal='",
											num11.ToString("N2"),
											"' ,  descuento = 0 , usuariodescuento='' , idtipodescuento='' , descuentoimporte=0 ,totalconpropina = '",
											num5.ToString("N2"),
											"' , TotalConCargo='",
											num5.ToString("N2"),
											"' ,  TotalConPropinaCargo='",
											num5.ToString("N2"),
											"' ,  TotalSinDescuento='",
											num5.ToString("N2"),
											"',  SubtotalConDescuento='",
											num11.ToString("N2"),
											"'   where folio = '",
											text30,
											"'"
										});
										sqlQuery.execQuery(text8);
									}
									bool flag173 = Operators.CompareString(text26, "Todas", false) != 0;
									if (flag173)
									{
										text8 = string.Concat(new string[]
										{
											"Update cheques set total = '",
											num5.ToString("N2"),
											"' , subtotal='",
											num11.ToString("N2"),
											"' ,  descuento = 0 , usuariodescuento='' , idtipodescuento='' , descuentoimporte=0 ,totalconpropina = '",
											num5.ToString("N2"),
											"' , TotalConCargo='",
											num5.ToString("N2"),
											"' ,  TotalConPropinaCargo='",
											num5.ToString("N2"),
											"' ,  TotalSinDescuento='",
											num5.ToString("N2"),
											"',  SubtotalConDescuento='",
											num11.ToString("N2"),
											"'   where folio = '",
											text30,
											"' and seriefolio = '",
											text26,
											"'"
										});
										sqlQuery.execQuery(text8);
									}
								}
								catch (Exception ex11)
								{
								}
								this.progBar.Value = 60;
								SqlQuery sqlQuery7 = new SqlQuery();
								bool flag174 = Operators.CompareString(text26, "Todas", false) == 0;
								if (flag174)
								{
									try
									{
										text8 = "select ISNULL(sum(preciosinimpuestos*cantidad),0)  from cheqdet A \r\n                                            Inner Join Productos B on B.idproducto = a.idproducto\r\n                                            Inner join grupos C on C.idgrupo = b.idgrupo\r\n                                            Inner Join gruposiclasificacion D on D.clasificacionventa = c.clasificacion \r\n                                            WHERE\r\n                                            a.foliodet='" + text30 + "' and d.clasificacionventa=1";
										sqlDataReader2 = (SqlDataReader)sqlQuery7.execReader(text8);
										bool hasRows21 = sqlDataReader2.HasRows;
										if (hasRows21)
										{
											while (sqlDataReader2.Read())
											{
												text8 = string.Concat(new string[]
												{
													"Update cheques Set   totalbebidas='",
													Conversions.ToDouble(sqlDataReader2[0]).ToString("N2"),
													"' , totalimpuesto1='",
													num10.ToString("N2"),
													"' ,  totalimpuestod1='",
													num10.ToString("N2"),
													"' where folio = '",
													text30,
													"'"
												});
												sqlQuery.execQuery(text8);
											}
										}
										text8 = "select ISNULL(sum(preciosinimpuestos*cantidad),0)   from cheqdet A \r\n                                                        Inner Join Productos B on B.idproducto = a.idproducto\r\n                                                        Inner join grupos C on C.idgrupo = b.idgrupo\r\n                                                        Inner Join gruposiclasificacion D on D.clasificacionventa = c.clasificacion \r\n                                                        WHERE\r\n                                                        a.foliodet='" + text30 + "' and d.clasificacionventa=2";
										sqlDataReader2 = (SqlDataReader)sqlQuery7.execReader(text8);
										bool hasRows22 = sqlDataReader2.HasRows;
										if (hasRows22)
										{
											while (sqlDataReader2.Read())
											{
												text8 = string.Concat(new string[]
												{
													"Update cheques Set totalalimentos = '",
													Conversions.ToDouble(sqlDataReader2[0]).ToString("N2"),
													"' , totalimpuesto1='",
													num10.ToString("N2"),
													"' ,  totalimpuestod1='",
													num10.ToString("N2"),
													"' where folio = '",
													text30,
													"'"
												});
												sqlQuery.execQuery(text8);
											}
										}
										text8 = "select ISNULL(sum(preciosinimpuestos*cantidad),0)   from cheqdet A \r\n                                                        Inner Join Productos B on B.idproducto = a.idproducto\r\n                                                        Inner join grupos C on C.idgrupo = b.idgrupo\r\n                                                        Inner Join gruposiclasificacion D on D.clasificacionventa = c.clasificacion \r\n                                                        WHERE\r\n                                                        a.foliodet='" + text30 + "' and d.clasificacionventa=3";
										sqlDataReader2 = (SqlDataReader)sqlQuery7.execReader(text8);
										bool hasRows23 = sqlDataReader2.HasRows;
										if (hasRows23)
										{
											while (sqlDataReader2.Read())
											{
												text8 = string.Concat(new string[]
												{
													"Update cheques Set  totalotros='",
													Conversions.ToDouble(sqlDataReader2[0]).ToString("N2"),
													"' ,  totalimpuesto1='",
													num10.ToString("N2"),
													"' ,  totalimpuestod1='",
													num10.ToString("N2"),
													"' where folio = '",
													text30,
													"'"
												});
												sqlQuery.execQuery(text8);
											}
										}
									}
									catch (Exception ex12)
									{
									}
								}
								bool flag175 = Operators.CompareString(text26, "Todas", false) != 0;
								if (flag175)
								{
									try
									{
										text8 = "select ISNULL(sum(preciosinimpuestos*cantidad),0)  from cheqdet A \r\n                                            Inner Join Productos B on B.idproducto = a.idproducto\r\n                                            Inner join grupos C on C.idgrupo = b.idgrupo\r\n                                            Inner Join gruposiclasificacion D on D.clasificacionventa = c.clasificacion \r\n                                            WHERE\r\n                                            a.foliodet='" + text30 + "' and d.clasificacionventa=1";
										sqlDataReader2 = (SqlDataReader)sqlQuery7.execReader(text8);
										bool hasRows24 = sqlDataReader2.HasRows;
										if (hasRows24)
										{
											while (sqlDataReader2.Read())
											{
												text8 = string.Concat(new string[]
												{
													"Update cheques Set  totalbebidas='",
													Conversions.ToDouble(sqlDataReader2[0]).ToString("N2"),
													"' , totalimpuesto1='",
													num10.ToString("N2"),
													"' ,  totalimpuestod1='",
													num10.ToString("N2"),
													"' where folio = '",
													text30,
													"' and seriefolio = '",
													text26,
													"'"
												});
												sqlQuery.execQuery(text8);
											}
											sqlDataReader2.Close();
										}
										text8 = "select ISNULL(sum(preciosinimpuestos*cantidad),0)  from cheqdet A \r\n                                                        Inner Join Productos B on B.idproducto = a.idproducto\r\n                                                        Inner join grupos C on C.idgrupo = b.idgrupo\r\n                                                        Inner Join gruposiclasificacion D on D.clasificacionventa = c.clasificacion \r\n                                                        WHERE\r\n                                                        a.foliodet='" + text30 + "' and d.clasificacionventa=2";
										sqlDataReader2 = (SqlDataReader)sqlQuery7.execReader(text8);
										bool hasRows25 = sqlDataReader2.HasRows;
										if (hasRows25)
										{
											while (sqlDataReader2.Read())
											{
												text8 = string.Concat(new string[]
												{
													"Update cheques Set totalalimentos = '",
													Conversions.ToDouble(sqlDataReader2[0]).ToString("N2"),
													"' , totalimpuesto1='",
													num10.ToString("N2"),
													"' ,  totalimpuestod1='",
													num10.ToString("N2"),
													"' where folio = '",
													text30,
													"' and seriefolio = '",
													text26,
													"'"
												});
												sqlQuery.execQuery(text8);
											}
										}
										text8 = "select ISNULL(sum(preciosinimpuestos*cantidad),0)  from cheqdet A \r\n                                                        Inner Join Productos B on B.idproducto = a.idproducto\r\n                                                        Inner join grupos C on C.idgrupo = b.idgrupo\r\n                                                        Inner Join gruposiclasificacion D on D.clasificacionventa = c.clasificacion \r\n                                                        WHERE\r\n                                                        a.foliodet='" + text30 + "' and d.clasificacionventa=3";
										sqlDataReader2 = (SqlDataReader)sqlQuery7.execReader(text8);
										bool hasRows26 = sqlDataReader2.HasRows;
										if (hasRows26)
										{
											while (sqlDataReader2.Read())
											{
												double num12 = Conversions.ToDouble(sqlDataReader2[0]);
												sqlQuery.execQuery(text8);
												text8 = string.Concat(new string[]
												{
													"Update cheques Set totalotros='",
													num12.ToString("N2"),
													"' ,  totalimpuesto1='",
													num10.ToString("N2"),
													"' ,  totalimpuestod1='",
													num10.ToString("N2"),
													"' where folio = '",
													text30,
													"' and seriefolio = '",
													text26,
													"'"
												});
												sqlQuery.execQuery(text8);
											}
										}
									}
									catch (Exception ex13)
									{
									}
								}
								this.progBar.Value = 70;
								bool flag176 = Operators.CompareString(text26, "Todas", false) == 0;
								if (flag176)
								{
									try
									{
										text8 = "select ISNULL(sum(preciosinimpuestos*cantidad),0)   from cheqdet A \r\n                                            Inner Join Productos B on B.idproducto = a.idproducto\r\n                                            Inner join grupos C on C.idgrupo = b.idgrupo\r\n                                            Inner Join gruposiclasificacion D on D.clasificacionventa = c.clasificacion \r\n                                            WHERE\r\n                                            a.foliodet='" + text30 + "' and d.clasificacionventa=1";
										sqlDataReader2 = (SqlDataReader)sqlQuery7.execReader(text8);
										bool hasRows27 = sqlDataReader2.HasRows;
										if (hasRows27)
										{
											while (sqlDataReader2.Read())
											{
												text8 = string.Concat(new string[]
												{
													"Update cheques Set  totalbebidassindescuentos='",
													Conversions.ToDouble(sqlDataReader2[0]).ToString("N2"),
													"'  where folio = '",
													text30,
													"'"
												});
												sqlQuery.execQuery(text8);
											}
										}
										text8 = "select ISNULL(sum(preciosinimpuestos*cantidad),0)   from cheqdet A \r\n                                                        Inner Join Productos B on B.idproducto = a.idproducto\r\n                                                        Inner join grupos C on C.idgrupo = b.idgrupo\r\n                                                        Inner Join gruposiclasificacion D on D.clasificacionventa = c.clasificacion \r\n                                                        WHERE\r\n                                                        a.foliodet='" + text30 + "' and d.clasificacionventa=2";
										sqlDataReader2 = (SqlDataReader)sqlQuery7.execReader(text8);
										bool hasRows28 = sqlDataReader2.HasRows;
										if (hasRows28)
										{
											while (sqlDataReader2.Read())
											{
												text8 = string.Concat(new string[]
												{
													"Update cheques Set totalalimentossindescuentos = '",
													Conversions.ToDouble(sqlDataReader2[0]).ToString("N2"),
													"'  where folio = '",
													text30,
													"'"
												});
												sqlQuery.execQuery(text8);
											}
										}
										text8 = "select ISNULL(sum(preciosinimpuestos*cantidad),0)   from cheqdet A \r\n                                                        Inner Join Productos B on B.idproducto = a.idproducto\r\n                                                        Inner join grupos C on C.idgrupo = b.idgrupo\r\n                                                        Inner Join gruposiclasificacion D on D.clasificacionventa = c.clasificacion \r\n                                                        WHERE\r\n                                                        a.foliodet='" + text30 + "' and d.clasificacionventa=3";
										sqlDataReader2 = (SqlDataReader)sqlQuery7.execReader(text8);
										bool hasRows29 = sqlDataReader2.HasRows;
										if (hasRows29)
										{
											while (sqlDataReader2.Read())
											{
												text8 = string.Concat(new string[]
												{
													"Update cheques Set totalotrossindescuentos='",
													Conversions.ToDouble(sqlDataReader2[0]).ToString("N2"),
													"'  where folio = '",
													text30,
													"'"
												});
												sqlQuery.execQuery(text8);
											}
										}
									}
									catch (Exception ex14)
									{
									}
									bool flag177 = Operators.CompareString(text26, "Todas", false) != 0;
									if (flag177)
									{
										try
										{
											text8 = "select ISNULL(sum(preciosinimpuestos*cantidad),0)  from cheqdet A \r\n                                            Inner Join Productos B on B.idproducto = a.idproducto\r\n                                            Inner join grupos C on C.idgrupo = b.idgrupo\r\n                                            Inner Join gruposiclasificacion D on D.clasificacionventa = c.clasificacion \r\n                                            WHERE\r\n                                            a.foliodet='" + text30 + "' and d.clasificacionventa=1";
											sqlDataReader2 = (SqlDataReader)sqlQuery7.execReader(text8);
											bool hasRows30 = sqlDataReader2.HasRows;
											if (hasRows30)
											{
												while (sqlDataReader2.Read())
												{
													text8 = string.Concat(new string[]
													{
														"Update cheques Set  totalbebidassindescuentos='",
														Conversions.ToDouble(sqlDataReader2[0]).ToString("N2"),
														"' ,   where folio = '",
														text30,
														"' and seriefolio = '",
														text26,
														"'"
													});
													sqlQuery.execQuery(text8);
												}
											}
											text8 = "select ISNULL(sum(preciosinimpuestos*cantidad),0)   from cheqdet A \r\n                                                        Inner Join Productos B on B.idproducto = a.idproducto\r\n                                                        Inner join grupos C on C.idgrupo = b.idgrupo\r\n                                                        Inner Join gruposiclasificacion D on D.clasificacionventa = c.clasificacion \r\n                                                        WHERE\r\n                                                        a.foliodet='" + text30 + "' and d.clasificacionventa=2";
											sqlDataReader2 = (SqlDataReader)sqlQuery7.execReader(text8);
											bool hasRows31 = sqlDataReader2.HasRows;
											if (hasRows31)
											{
												while (sqlDataReader2.Read())
												{
													text8 = string.Concat(new string[]
													{
														"Update cheques Set totalalimentossindescuentos = '",
														Conversions.ToDouble(sqlDataReader2[0]).ToString("N2"),
														"'  where folio = '",
														text30,
														"' and seriefolio = '",
														text26,
														"'"
													});
													sqlQuery.execQuery(text8);
												}
											}
											text8 = "select ISNULL(sum(preciosinimpuestos*cantidad),0)  from cheqdet A \r\n                                                        Inner Join Productos B on B.idproducto = a.idproducto\r\n                                                        Inner join grupos C on C.idgrupo = b.idgrupo\r\n                                                        Inner Join gruposiclasificacion D on D.clasificacionventa = c.clasificacion \r\n                                                        WHERE\r\n                                                        a.foliodet='" + text30 + "' and d.clasificacionventa=3";
											sqlDataReader2 = (SqlDataReader)sqlQuery7.execReader(text8);
											bool hasRows32 = sqlDataReader2.HasRows;
											if (hasRows32)
											{
												while (sqlDataReader2.Read())
												{
													text8 = string.Concat(new string[]
													{
														"Update cheques Set  totalotrossindescuentos='",
														Conversions.ToDouble(sqlDataReader2[0]).ToString("N2"),
														"'  where folio = '",
														text30,
														"' and seriefolio = '",
														text26,
														"'"
													});
													sqlQuery.execQuery(text8);
												}
											}
										}
										catch (Exception ex15)
										{
										}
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
					this.progBar.Value = 80;
					try
					{
						foreach (object obj7 in ((IEnumerable)this.DataGridCheques.Rows))
						{
							DataGridViewRow dataGridViewRow2 = (DataGridViewRow)obj7;
							bool flag178 = Conversions.ToBoolean(Operators.AndObject(Operators.CompareObjectEqual(dataGridViewRow2.Cells["Modificar"].Value, true, false), Operators.CompareObjectGreater(dataGridViewRow2.Cells["Propina"].Value, 0, false)));
							if (flag178)
							{
								string text40 = Conversions.ToString(dataGridViewRow2.Cells["Folio Cuenta"].Value);
								string text41 = Conversions.ToString(dataGridViewRow2.Cells["Serie"].Value);
								bool flag179 = Operators.CompareString(text26, "Todas", false) == 0;
								if (flag179)
								{
									text8 = "Select propinafoliomovtocaja from cheques where numcheque='" + text40.ToString() + "'";
									sqlDataReader2 = (SqlDataReader)sqlQuery.execReader(text8);
									bool hasRows33 = sqlDataReader2.HasRows;
									if (hasRows33)
									{
										while (sqlDataReader2.Read())
										{
											string text42 = Conversions.ToString(sqlDataReader2[0]);
											text8 = string.Concat(new string[]
											{
												"Update movtoscaja Set importe = importe - (Select propina from cheques where numcheque ='",
												text40.ToString(),
												"' and seriefolio='",
												text41,
												"') where folio=  '",
												text42,
												"'"
											});
											sqlQuery5.execQuery(text8);
											text8 = "update cheques set propina=0 , propinafoliomovtocaja =0 where numcheque='" + text40.ToString() + "'";
											sqlQuery5.execQuery(text8);
										}
									}
									sqlDataReader2.Close();
								}
								bool flag180 = Operators.CompareString(text26, "Todas", false) != 0;
								if (flag180)
								{
									text8 = "Select propinafoliomovtocaja from cheques where numcheque='" + text40.ToString() + "'";
									sqlDataReader2 = (SqlDataReader)sqlQuery.execReader(text8);
									bool hasRows34 = sqlDataReader2.HasRows;
									if (hasRows34)
									{
										while (sqlDataReader2.Read())
										{
											string text42 = Conversions.ToString(sqlDataReader2[0]);
											text8 = string.Concat(new string[]
											{
												"Update movtoscaja Set importe = importe - (Select propina from cheques where numcheque ='",
												text40.ToString(),
												"' and  seriefolio = '",
												text26,
												"') where folio=  '",
												text42,
												"'"
											});
											sqlQuery5.execQuery(text8);
											text8 = string.Concat(new string[]
											{
												"update cheques set propina=0 , propinafoliomovtocaja =0 where numcheque='",
												text40.ToString(),
												"' and  seriefolio = '",
												text26,
												"'"
											});
											sqlQuery5.execQuery(text8);
										}
									}
									sqlDataReader2.Close();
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
					List<string> list2 = new List<string>();
					try
					{
						foreach (object obj8 in ((IEnumerable)this.DataGridCheques.Rows))
						{
							DataGridViewRow dataGridViewRow3 = (DataGridViewRow)obj8;
							bool flag181 = Operators.ConditionalCompareObjectEqual(dataGridViewRow3.Cells["Modificar"].Value, true, false);
							if (flag181)
							{
								text25 = Conversions.ToString(Operators.AddObject(text25, dataGridViewRow3.Cells["id_folio"].Value));
								text25 += ",";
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
					text25 = text25.Remove(checked(text25.Length - 1), 1);
					text8 = string.Concat(new string[] { "select distinct (idturno) from turnos where apertura between '", text3, "' and '", text4, "' and cierre is not  null" });
					sqlDataReader2 = (SqlDataReader)sqlQuery.execReader(text8);
					bool hasRows35 = sqlDataReader2.HasRows;
					if (hasRows35)
					{
						while (sqlDataReader2.Read())
						{
							list2.Add(Conversions.ToString(sqlDataReader2[0]));
						}
						sqlDataReader2.Close();
					}
					text8 = string.Concat(new string[] { "Select count(*) from turnos where apertura between '", text3, "' and '", text4, "' and cierre is not  null" });
					sqlDataReader2 = (SqlDataReader)sqlQuery.execReader(text8);
					bool hasRows36 = sqlDataReader2.HasRows;
					if (hasRows36)
					{
						sqlDataReader2.Read();
						int num13 = Conversions.ToInteger(sqlDataReader2[0]);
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
						foreach (string text43 in list2)
						{
							SqlQuery sqlQuery8 = new SqlQuery();
							string text44 = "select n from h";
							SqlDataReader sqlDataReader6 = (SqlDataReader)sqlQuery_Conn.execReader_conn(text44);
							bool hasRows37 = sqlDataReader6.HasRows;
							if (hasRows37)
							{
								while (sqlDataReader6.Read())
								{
									bool flag182 = Operators.CompareString(Tools.Desencriptar(sqlDataReader6[0].ToString().Trim()), "1", false) == 0;
									if (flag182)
									{
										text44 = "delete from movsinv where idconcepto='SPV' and idturno ='" + text43 + "'";
										sqlQuery8.execQuery(text44);
									}
								}
							}
							bool @checked = this.chkEliminaProp.Checked;
							if (@checked)
							{
								text8 = "delete from movtoscaja where idturno  = '" + text43 + "' And  pagodepropina = 1";
								sqlQuery.execQuery(text8);
								bool flag183 = Operators.CompareString(text26, "Todas", false) == 0;
								if (flag183)
								{
									text8 = "update cheques set propina=0 , propinafoliomovtocaja =0 where idturno='" + text43 + "'";
									sqlQuery.execQuery(text8);
								}
								bool flag184 = Operators.CompareString(text26, "Todas", false) != 0;
								if (flag184)
								{
									text8 = string.Concat(new string[] { "update cheques set propina=0 , propinafoliomovtocaja =0 where idturno='", text43, "' and seriefolio = '", text26, "'" });
									sqlQuery.execQuery(text8);
								}
							}
							else
							{
								text8 = "Select ISNULL(sum(importe),0) from movtoscaja Where idturno = '" + text43 + "' And  pagodepropina = 1";
								sqlDataReader2 = (SqlDataReader)sqlQuery.execReader(text8);
								sqlDataReader2.Read();
								num = Conversions.ToDouble(sqlDataReader2[0]);
								sqlDataReader2.Close();
							}
							bool checked2 = this.chkEliminaRet.Checked;
							if (checked2)
							{
								text8 = "delete from movtoscaja Where idturno = '" + text43 + "' And pagodepropina <1";
								sqlQuery.execQuery(text8);
							}
							bool flag185 = Operators.CompareString(text26, "Todas", false) == 0;
							if (flag185)
							{
								text8 = string.Concat(new string[]
								{
									"Select \r\n                            ISNULL(sum(efectivo),0),\r\n                            ISNULL(sum(tarjeta),0),\r\n                            ISNULL(sum(vales),0),\r\n                            ISNULL(sum(otros),0)\r\n                            from cheques WHERE idempresa='",
									Tools.id_Empresa,
									"' and  idturno = '",
									text43,
									"'"
								});
								sqlDataReader2 = (SqlDataReader)sqlQuery.execReader(text8);
								sqlDataReader2.Read();
								double num14 = Conversions.ToDouble(Operators.SubtractObject(sqlDataReader2[0], num));
								double num15 = Conversions.ToDouble(sqlDataReader2[1]);
								double num16 = Conversions.ToDouble(sqlDataReader2[2]);
								double num17 = Conversions.ToDouble(sqlDataReader2[3]);
								double num18 = num14;
								text8 = string.Concat(new string[]
								{
									"Update turnos Set efectivo='",
									num18.ToString(),
									"',tarjeta='",
									num15.ToString(),
									"',vales='",
									num16.ToString(),
									"', credito='",
									num17.ToString(),
									"' Where idturno = '",
									text43,
									"'"
								});
								sqlQuery.execQuery(text8);
							}
							bool flag186 = Operators.CompareString(text26, "Todas", false) != 0;
							if (flag186)
							{
								text8 = string.Concat(new string[]
								{
									"Select \r\n                            ISNULL(sum(efectivo),0),\r\n                            ISNULL(sum(tarjeta),0),\r\n                            ISNULL(sum(vales),0),\r\n                            ISNULL(sum(otros),0)\r\n                            from cheques WHERE idempresa='",
									Tools.id_Empresa,
									"' and  idturno = '",
									text43,
									"' and seriefolio = '",
									text26,
									"'"
								});
								sqlDataReader2 = (SqlDataReader)sqlQuery.execReader(text8);
								sqlDataReader2.Read();
								double num14 = Conversions.ToDouble(Operators.SubtractObject(sqlDataReader2[0], num));
								double num15 = Conversions.ToDouble(sqlDataReader2[1]);
								double num16 = Conversions.ToDouble(sqlDataReader2[2]);
								double num17 = Conversions.ToDouble(sqlDataReader2[3]);
								double num18 = num14;
								text8 = string.Concat(new string[]
								{
									"Update turnos Set efectivo='",
									num18.ToString(),
									"',tarjeta='",
									num15.ToString(),
									"',vales='",
									num16.ToString(),
									"', credito='",
									num17.ToString(),
									"' Where idturno = '",
									text43,
									"'"
								});
								sqlQuery.execQuery(text8);
							}
							try
							{
							}
							catch (Exception ex17)
							{
							}
							bool checked3 = this.CheckBoxfondocaja.Checked;
							if (checked3)
							{
								text8 = "update turnos set fondo=0 Where idturno = '" + text43 + "'";
								sqlQuery.execQuery(text8);
							}
							this.progBar.Value = 90;
						}
					}
					finally
					{
						List<string>.Enumerator enumerator6 = default(List<string>.Enumerator);
						((IDisposable)enumerator6).Dispose();
					}
					string text45 = DateAndTime.Now.ToString(Tools.strFormatoFechaLargo);
					string text46 = this.txtCuentasModificar.Text;
					string text47 = this.txtCuentasTotal.Text;
					double num19 = Conversions.ToDouble(this.txtImpAnterior.Text);
					double num20 = Conversions.ToDouble(this.txtImpNuevo.Text);
					double num21 = Conversions.ToDouble(this.txtEfectivoAnt.Text);
					double num22 = Conversions.ToDouble(this.txtEfectivoFiscal.Text);
					double num23 = Conversions.ToDouble(this.txtVentaTarjeta.Text);
					double num24 = Conversions.ToDouble(this.txtDifTarjeta.Text);
					double num25 = Conversions.ToDouble(this.txtVentasOtros.Text);
					double num26 = Conversions.ToDouble(this.txtdifotros.Text);
					double num27 = Conversions.ToDouble(this.txtVales.Text);
					double num28 = Conversions.ToDouble(this.txtdifvales.Text);
					double num29 = Conversions.ToDouble(this.txtTotalPropinas.Text);
					double num30 = Conversions.ToDouble(this.txtPropinasNuevo.Text);
					string text48 = MyProject.Forms.main.lblNombreUsuario.Text;
					string text49 = this.cmbxEmpresa.Text;
					text8 = "Select h from H";
					sqlDataReader2 = (SqlDataReader)sqlQuery_Conn.execReader_conn(text8);
					bool hasRows38 = sqlDataReader2.HasRows;
					if (hasRows38)
					{
						while (sqlDataReader2.Read())
						{
							bool flag187 = Operators.CompareString(Tools.Desencriptar(sqlDataReader2[0].ToString().Trim()), "1", false) == 0;
							if (flag187)
							{
								try
								{
									text8 = string.Concat(new string[]
									{
										"Insert into I ( a ,b ,c ,d ,e ,f ,g ,h ,i ,j , k , l , m, n , o , p , q , r , s , t , u , w , x )Values ( '",
										text45,
										"','",
										text3,
										"','",
										text4,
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
										"','",
										Tools.Encriptar(this.lblCOdigoUnicoCorte.Text.Trim()),
										"')"
									});
									sqlQuery_Conn.execQuery_conn(text8);
									this.InsertarCorteBitacora();
								}
								catch (Exception ex18)
								{
								}
							}
						}
						sqlDataReader2.Close();
					}
					text8 = "Delete from F";
					sqlQuery_Conn.execQuery_conn(text8);
					this.progBar.Value = 100;
					Interaction.MsgBox("Proceso Finalizado, los totales se actualizaron en el software para restaurante!", MsgBoxStyle.OkOnly, null);
					this.progBar.Value = 0;
					this.habilitaControles(true);
					this.RecargarsDatos();
					this.Button1.Enabled = false;
					bool flag188 = Conversions.ToDouble(this.txtCuentasModificar.Text) != 0.0;
					if (flag188)
					{
						this.Button1.Enabled = true;
					}
					else
					{
						this.Button1.Enabled = false;
					}
				}
				bool flag189 = Operators.CompareString(this.lblTipoArchivo.Text, "ARCHIVO FISCAL", false) == 0;
				if (flag189)
				{
					this.lblAfectadboreal.Text = "0";
					string text5 = string.Concat(new string[] { "select distinct (idturno) from turnosf where apertura between '", text3, "' and '", text4, "' and cierre is not null" });
					SqlDataReader sqlDataReader2 = (SqlDataReader)sqlQuery.execReader(text5);
					bool hasRows39 = sqlDataReader2.HasRows;
					if (hasRows39)
					{
						while (sqlDataReader2.Read())
						{
							list.Add(Conversions.ToString(sqlDataReader2[0]));
						}
						sqlDataReader2.Close();
					}
					this.progBar.Value = 20;
					this.progBar.Value = 33;
					this.habilitaControles(false);
					string text50 = "";
					double num31 = 0.0;
					SqlQuery sqlQuery9 = new SqlQuery();
					SqlQuery sqlQuery10 = new SqlQuery();
					string text51 = this.cmbxSerie.Text;
					this.progBar.Value = 40;
					string text8;
					try
					{
						foreach (object obj9 in ((IEnumerable)this.DataGridProductosElimiminar.Rows))
						{
							DataGridViewRow dataGridViewRow4 = (DataGridViewRow)obj9;
							string text52 = Conversions.ToString(dataGridViewRow4.Cells["foliodet"].Value);
							string text53 = Conversions.ToString(dataGridViewRow4.Cells["Idproducto"].Value);
							this.lblidproductonew.Text = text53;
							string text54 = Conversions.ToString(dataGridViewRow4.Cells["Movimiento"].Value);
							double num32 = Conversions.ToDouble(dataGridViewRow4.Cells["Precio"].Value);
							double num33 = Conversions.ToDouble(dataGridViewRow4.Cells["Impuestos"].Value);
							double num34 = Conversions.ToDouble(dataGridViewRow4.Cells["Precio sin impuestos"].Value);
							text8 = string.Concat(new string[]
							{
								"UPDATE cheqdetf set idproducto='",
								text53,
								"', precio='",
								num32.ToString("N2"),
								"' ,impuesto1='",
								num33.ToString("N2"),
								"' , preciosinimpuestos='",
								num34.ToString("N2"),
								"' where foliodet = '",
								text52.ToString(),
								"' and movimiento='",
								text54.ToString(),
								"'"
							});
							sqlQuery.execQuery(text8);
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
					this.progBar.Value = 40;
					try
					{
						foreach (object obj10 in ((IEnumerable)this.DataGridCheques.Rows))
						{
							object objectValue2 = RuntimeHelpers.GetObjectValue(obj10);
							bool flag190 = Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue2, null, "Cells", new object[] { "Modificar" }, null, null, null), null, "Value", new object[0], null, null, null), true, false);
							if (flag190)
							{
								string text30 = Conversions.ToString(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue2, null, "Cells", new object[] { "id_Folio" }, null, null, null), null, "Value", new object[0], null, null, null));
								double num5 = Conversions.ToDouble(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue2, null, "Cells", new object[] { "Total con Descuento" }, null, null, null), null, "Value", new object[0], null, null, null));
								text8 = "select idturno from chequesf where folio = '" + text30 + "'";
								sqlDataReader2 = (SqlDataReader)sqlQuery.execReader(text8);
								bool hasRows40 = sqlDataReader2.HasRows;
								if (hasRows40)
								{
									while (sqlDataReader2.Read())
									{
										string text31 = Conversions.ToString(sqlDataReader2[0]);
										this.lblidturnodelticket.Text = text31;
									}
									sqlDataReader2.Close();
								}
								text8 = " delete from chequespagosf where folio = '" + text30 + "'";
								sqlQuery.execQuery(text8);
								bool flag191 = Operators.CompareString(text51, "Todas", false) == 0;
								if (flag191)
								{
									text8 = "update chequesf Set  cambio=0  where folio = '" + text30 + "'";
									sqlQuery.execQuery(text8);
								}
								bool flag192 = Operators.CompareString(text51, "Todas", false) != 0;
								if (flag192)
								{
									text8 = string.Concat(new string[] { "update chequesf Set  cambio=0  where folio = '", text30, "' and  seriefolio = '", text51, "'" });
									sqlQuery.execQuery(text8);
								}
								bool flag193 = Operators.CompareString(text51, "TODAS", false) == 0;
								if (flag193)
								{
									text8 = "SELECT Cantidad , Descuento , PreciosinImpuestos FROM Cheqdetf Where foliodet='" + text30 + "' and descuento > 0";
									sqlDataReader2 = (SqlDataReader)sqlQuery.execReader(text8);
									bool hasRows41 = sqlDataReader2.HasRows;
									if (hasRows41)
									{
										text8 = "UPDATE Chequesf set Totaldescuentos='0.00' , totaldescuentoycortesia='0.00' Where folio='" + text30 + "'";
										sqlQuery.execQuery(text8);
										while (sqlDataReader2.Read())
										{
											double num35 = Conversions.ToDouble(sqlDataReader2[0]);
											double num36 = Conversions.ToDouble(sqlDataReader2[1]);
											double num37 = Conversions.ToDouble(sqlDataReader2[2]);
											double num38 = num35 * num37 / 100.0 * num36;
											text8 = string.Concat(new string[]
											{
												"UPDATE Chequesf set Totaldescuentos= Totaldescuentos +  '",
												num38.ToString("N2"),
												"' , totaldescuentoycortesia= totaldescuentoycortesia +'",
												num38.ToString("N2"),
												"' Where folio='",
												text30,
												"'"
											});
											sqlQuery.execQuery(text8);
										}
									}
									else
									{
										text8 = "UPDATE Chequesf set Totaldescuentos='0.00' , totaldescuentoycortesia='0.00' Where folio='" + text30 + "'";
										sqlQuery.execQuery(text8);
									}
									sqlDataReader2.Close();
								}
								bool flag194 = Operators.CompareString(text51, "TODAS", false) != 0;
								if (flag194)
								{
									text8 = "SELECT Cantidad , Descuento , PreciosinImpuestos FROM Cheqdetf Where foliodet='" + text30 + "' and descuento > 0";
									sqlDataReader2 = (SqlDataReader)sqlQuery.execReader(text8);
									bool hasRows42 = sqlDataReader2.HasRows;
									if (hasRows42)
									{
										text8 = "UPDATE Chequesf set Totaldescuentos='0.00' , totaldescuentoycortesia='0.00' Where folio='" + text30 + "'";
										sqlQuery.execQuery(text8);
										while (sqlDataReader2.Read())
										{
											double num35 = Conversions.ToDouble(sqlDataReader2[0]);
											double num36 = Conversions.ToDouble(sqlDataReader2[1]);
											double num37 = Conversions.ToDouble(sqlDataReader2[2]);
											double num38 = num35 * num37 / 100.0 * num36;
											text8 = string.Concat(new string[]
											{
												"UPDATE Chequesf set Totaldescuentos= Totaldescuentos +  '",
												num38.ToString("N2"),
												"' , totaldescuentoycortesia= totaldescuentoycortesia +'",
												num38.ToString("N2"),
												"' Where folio='",
												text30,
												"'"
											});
											sqlQuery.execQuery(text8);
										}
									}
									else
									{
										text8 = "UPDATE Chequesf set Totaldescuentos='0.00' , totaldescuentoycortesia='0.00' Where folio='" + text30 + "'";
										sqlQuery.execQuery(text8);
									}
									sqlDataReader2.Close();
								}
								SqlQuery sqlQuery11 = new SqlQuery();
								bool flag195 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue2, null, "Cells", new object[] { "Modificar" }, null, null, null), null, "Value", new object[0], null, null, null), true, false), Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue2, null, "cells", new object[] { "Otros" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectNotEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue2, null, "cells", new object[] { "Efectivo" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue2, null, "cells", new object[] { "Vales" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue2, null, "cells", new object[] { "Tarjeta" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)));
								if (flag195)
								{
									text8 = "SELECT i from H";
									sqlDataReader2 = (SqlDataReader)sqlQuery_Conn.execReader_conn(text8);
									bool flag196 = sqlDataReader2.Read();
									if (flag196)
									{
										string text32 = Tools.Desencriptar(sqlDataReader2[0].ToString().Trim());
										string text55 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text32.ToString() + "'";
										SqlDataReader sqlDataReader7 = (SqlDataReader)sqlQuery.execReader(text55);
										bool hasRows43 = sqlDataReader7.HasRows;
										if (hasRows43)
										{
											while (sqlDataReader7.Read())
											{
												string text56 = Conversions.ToString(sqlDataReader7[0]);
												string text57 = Conversions.ToString(sqlDataReader7[1]);
												try
												{
													text8 = string.Concat(new string[]
													{
														" insert into chequespagosf (folio,idformadepago,importe,propina,tipodecambio,referencia,idturno_cierre,procesado,sistema_envio)\r\n                                        values ('",
														text30.ToString(),
														"','",
														text56.ToString(),
														"','",
														num5.ToString("N2"),
														"','0','1','','",
														this.lblidturnodelticket.Text,
														"','1','1')"
													});
													sqlQuery.execQuery(text8);
													bool flag197 = Operators.CompareString(text51, "Todas", false) == 0;
													if (flag197)
													{
														text8 = "Update chequesf set efectivo='0.00' , tarjeta='0.00' , vales = '0.00' , otros='0.00' where folio= '" + text30 + "'";
														sqlQuery.execQuery(text8);
													}
													bool flag198 = Operators.CompareString(text51, "Todas", false) != 0;
													if (flag198)
													{
														text8 = string.Concat(new string[] { "Update chequesf set efectivo='0.00' , tarjeta='0.00' , vales = '0.00' , otros='0.00' where folio= '", text30, "' and seriefolio = '", text51, "'" });
														sqlQuery.execQuery(text8);
													}
													bool flag199 = Conversions.ToDouble(text57) == 4.0;
													if (flag199)
													{
														bool flag200 = Operators.CompareString(text51, "Todas", false) == 0;
														if (flag200)
														{
															text8 = string.Concat(new string[]
															{
																"Update chequesf set Otros = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
														bool flag201 = Operators.CompareString(text51, "Todas", false) != 0;
														if (flag201)
														{
															text8 = string.Concat(new string[]
															{
																"Update chequesf set Otros = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"' and seriefolio = '",
																text51,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
													}
													bool flag202 = Conversions.ToDouble(text57) == 3.0;
													if (flag202)
													{
														bool flag203 = Operators.CompareString(text51, "Todas", false) == 0;
														if (flag203)
														{
															text8 = string.Concat(new string[]
															{
																"Update chequesf set Vales = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
														bool flag204 = Operators.CompareString(text51, "Todas", false) != 0;
														if (flag204)
														{
															text8 = string.Concat(new string[]
															{
																"Update chequesf set Vales = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"' and seriefolio = '",
																text51,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
													}
													bool flag205 = Conversions.ToDouble(text57) == 1.0;
													if (flag205)
													{
														bool flag206 = Operators.CompareString(text51, "Todas", false) == 0;
														if (flag206)
														{
															text8 = string.Concat(new string[]
															{
																"Update chequesf set Efectivo = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
														bool flag207 = Operators.CompareString(text51, "Todas", false) != 0;
														if (flag207)
														{
															text8 = string.Concat(new string[]
															{
																"Update chequesf set Efectivo = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"' and seriefolio = '",
																text51,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
													}
													bool flag208 = Conversions.ToDouble(text57) == 2.0;
													if (flag208)
													{
														bool flag209 = Operators.CompareString(text51, "Todas", false) == 0;
														if (flag209)
														{
															text8 = string.Concat(new string[]
															{
																"Update chequesf set Tarjeta = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
														bool flag210 = Operators.CompareString(text51, "Todas", false) != 0;
														if (flag210)
														{
															text8 = string.Concat(new string[]
															{
																"Update chequesf set Tarjeta = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"' and seriefolio = '",
																text51,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
													}
												}
												catch (Exception ex19)
												{
												}
											}
										}
										sqlDataReader7.Close();
									}
									sqlDataReader2.Close();
								}
								bool flag211 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue2, null, "Cells", new object[] { "Modificar" }, null, null, null), null, "Value", new object[0], null, null, null), true, false), Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue2, null, "cells", new object[] { "Otros" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue2, null, "cells", new object[] { "Efectivo" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue2, null, "cells", new object[] { "Vales" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectNotEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue2, null, "cells", new object[] { "Tarjeta" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)));
								if (flag211)
								{
									text8 = "SELECT j from H";
									sqlDataReader2 = (SqlDataReader)sqlQuery_Conn.execReader_conn(text8);
									bool flag212 = sqlDataReader2.Read();
									if (flag212)
									{
										string text36 = Tools.Desencriptar(sqlDataReader2[0].ToString().Trim());
										string text55 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text36.ToString() + "'";
										SqlDataReader sqlDataReader7 = (SqlDataReader)sqlQuery.execReader(text55);
										bool hasRows44 = sqlDataReader7.HasRows;
										if (hasRows44)
										{
											while (sqlDataReader7.Read())
											{
												string text56 = Conversions.ToString(sqlDataReader7[0]);
												string text57 = Conversions.ToString(sqlDataReader7[1]);
												try
												{
													text8 = string.Concat(new string[]
													{
														" insert into chequespagosf (folio,idformadepago,importe,propina,tipodecambio,referencia,idturno_cierre,procesado,sistema_envio)\r\n                                        values ('",
														text30.ToString(),
														"','",
														text56.ToString(),
														"','",
														num5.ToString("N2"),
														"','0','1','','",
														this.lblidturnodelticket.Text,
														"','1','1')"
													});
													sqlQuery.execQuery(text8);
													bool flag213 = Operators.CompareString(text51, "Todas", false) == 0;
													if (flag213)
													{
														text8 = "Update chequesf set efectivo='0.00' , tarjeta='0.00' , vales = '0.00' , otros='0.00' where folio= '" + text30 + "'";
														sqlQuery.execQuery(text8);
													}
													bool flag214 = Operators.CompareString(text51, "Todas", false) != 0;
													if (flag214)
													{
														text8 = string.Concat(new string[] { "Update chequesf set efectivo='0.00' , tarjeta='0.00' , vales = '0.00' , otros='0.00' where folio= '", text30, "' and seriefolio = '", text51, "'" });
														sqlQuery.execQuery(text8);
													}
													bool flag215 = Conversions.ToDouble(text57) == 4.0;
													if (flag215)
													{
														bool flag216 = Operators.CompareString(text51, "Todas", false) == 0;
														if (flag216)
														{
															text8 = string.Concat(new string[]
															{
																"Update chequesf set Otros = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
														bool flag217 = Operators.CompareString(text51, "Todas", false) != 0;
														if (flag217)
														{
															text8 = string.Concat(new string[]
															{
																"Update chequesf set Otros = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"' and seriefolio = '",
																text51,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
													}
													bool flag218 = Conversions.ToDouble(text57) == 3.0;
													if (flag218)
													{
														bool flag219 = Operators.CompareString(text51, "Todas", false) == 0;
														if (flag219)
														{
															text8 = string.Concat(new string[]
															{
																"Update chequesf set Vales = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
														bool flag220 = Operators.CompareString(text51, "Todas", false) != 0;
														if (flag220)
														{
															text8 = string.Concat(new string[]
															{
																"Update chequesf set Vales = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"' and seriefolio = '",
																text51,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
													}
													bool flag221 = Conversions.ToDouble(text57) == 1.0;
													if (flag221)
													{
														bool flag222 = Operators.CompareString(text51, "Todas", false) == 0;
														if (flag222)
														{
															text8 = string.Concat(new string[]
															{
																"Update chequesf set Efectivo = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
														bool flag223 = Operators.CompareString(text51, "Todas", false) != 0;
														if (flag223)
														{
															text8 = string.Concat(new string[]
															{
																"Update chequesf set Efectivo = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"' and seriefolio = '",
																text51,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
													}
													bool flag224 = Conversions.ToDouble(text57) == 2.0;
													if (flag224)
													{
														bool flag225 = Operators.CompareString(text51, "Todas", false) == 0;
														if (flag225)
														{
															text8 = string.Concat(new string[]
															{
																"Update chequesf set Tarjeta = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
														bool flag226 = Operators.CompareString(text51, "Todas", false) != 0;
														if (flag226)
														{
															text8 = string.Concat(new string[]
															{
																"Update chequesf set Tarjeta = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"' and seriefolio = '",
																text51,
																"'"
															});
															sqlQuery.execQuery(text8);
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
								bool flag227 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue2, null, "Cells", new object[] { "Modificar" }, null, null, null), null, "Value", new object[0], null, null, null), true, false), Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue2, null, "cells", new object[] { "Otros" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue2, null, "cells", new object[] { "Efectivo" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectNotEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue2, null, "cells", new object[] { "Vales" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue2, null, "cells", new object[] { "Tarjeta" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)));
								if (flag227)
								{
									text8 = "SELECT k from H";
									sqlDataReader2 = (SqlDataReader)sqlQuery_Conn.execReader_conn(text8);
									bool flag228 = sqlDataReader2.Read();
									if (flag228)
									{
										string text37 = Tools.Desencriptar(sqlDataReader2[0].ToString().Trim());
										string text55 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text37.ToString() + "'";
										SqlDataReader sqlDataReader7 = (SqlDataReader)sqlQuery.execReader(text55);
										bool hasRows45 = sqlDataReader7.HasRows;
										if (hasRows45)
										{
											while (sqlDataReader7.Read())
											{
												string text56 = Conversions.ToString(sqlDataReader7[0]);
												string text57 = Conversions.ToString(sqlDataReader7[1]);
												try
												{
													text8 = string.Concat(new string[]
													{
														" insert into chequespagosf (folio,idformadepago,importe,propina,tipodecambio,referencia,idturno_cierre,procesado,sistema_envio)\r\n                                        values ('",
														text30.ToString(),
														"','",
														text56.ToString(),
														"','",
														num5.ToString("N2"),
														"','0','1','','",
														this.lblidturnodelticket.Text,
														"','1','1')"
													});
													sqlQuery.execQuery(text8);
													bool flag229 = Operators.CompareString(text51, "Todas", false) == 0;
													if (flag229)
													{
														text8 = "Update chequesf set efectivo='0.00' , tarjeta='0.00' , vales = '0.00' , otros='0.00' where folio= '" + text30 + "'";
														sqlQuery.execQuery(text8);
													}
													bool flag230 = Operators.CompareString(text51, "Todas", false) != 0;
													if (flag230)
													{
														text8 = string.Concat(new string[] { "Update chequesf set efectivo='0.00' , tarjeta='0.00' , vales = '0.00' , otros='0.00' where folio= '", text30, "' and seriefolio = '", text51, "'" });
														sqlQuery.execQuery(text8);
													}
													bool flag231 = Conversions.ToDouble(text57) == 4.0;
													if (flag231)
													{
														bool flag232 = Operators.CompareString(text51, "Todas", false) == 0;
														if (flag232)
														{
															text8 = string.Concat(new string[]
															{
																"Update chequesf set Otros = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
														bool flag233 = Operators.CompareString(text51, "Todas", false) != 0;
														if (flag233)
														{
															text8 = string.Concat(new string[]
															{
																"Update chequesf set Otros = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"' and seriefolio = '",
																text51,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
													}
													bool flag234 = Conversions.ToDouble(text57) == 3.0;
													if (flag234)
													{
														bool flag235 = Operators.CompareString(text51, "Todas", false) == 0;
														if (flag235)
														{
															text8 = string.Concat(new string[]
															{
																"Update chequesf set Vales = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
														bool flag236 = Operators.CompareString(text51, "Todas", false) != 0;
														if (flag236)
														{
															text8 = string.Concat(new string[]
															{
																"Update chequesf set Vales = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"' and seriefolio = '",
																text51,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
													}
													bool flag237 = Conversions.ToDouble(text57) == 1.0;
													if (flag237)
													{
														bool flag238 = Operators.CompareString(text51, "Todas", false) == 0;
														if (flag238)
														{
															text8 = string.Concat(new string[]
															{
																"Update chequesf set Efectivo = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
														bool flag239 = Operators.CompareString(text51, "Todas", false) != 0;
														if (flag239)
														{
															text8 = string.Concat(new string[]
															{
																"Update chequesf set Efectivo = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"' and seriefolio = '",
																text51,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
													}
													bool flag240 = Conversions.ToDouble(text57) == 2.0;
													if (flag240)
													{
														bool flag241 = Operators.CompareString(text51, "Todas", false) == 0;
														if (flag241)
														{
															text8 = string.Concat(new string[]
															{
																"Update chequesf set Tarjeta = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
														bool flag242 = Operators.CompareString(text51, "Todas", false) != 0;
														if (flag242)
														{
															text8 = string.Concat(new string[]
															{
																"Update chequesf set Tarjeta = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"' and seriefolio = '",
																text51,
																"'"
															});
															sqlQuery.execQuery(text8);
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
								this.progBar.Value = 50;
								bool flag243 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue2, null, "Cells", new object[] { "Modificar" }, null, null, null), null, "Value", new object[0], null, null, null), true, false), Operators.CompareObjectNotEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue2, null, "cells", new object[] { "Otros" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue2, null, "cells", new object[] { "Efectivo" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue2, null, "cells", new object[] { "Vales" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue2, null, "cells", new object[] { "Tarjeta" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)));
								if (flag243)
								{
									text8 = "SELECT l from H";
									sqlDataReader2 = (SqlDataReader)sqlQuery_Conn.execReader_conn(text8);
									bool flag244 = sqlDataReader2.Read();
									if (flag244)
									{
										string text38 = Tools.Desencriptar(sqlDataReader2[0].ToString().Trim());
										string text55 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text38.ToString() + "'";
										SqlDataReader sqlDataReader7 = (SqlDataReader)sqlQuery.execReader(text55);
										bool hasRows46 = sqlDataReader7.HasRows;
										if (hasRows46)
										{
											while (sqlDataReader7.Read())
											{
												string text56 = Conversions.ToString(sqlDataReader7[0]);
												string text57 = Conversions.ToString(sqlDataReader7[1]);
												try
												{
													text8 = string.Concat(new string[]
													{
														" insert into chequespagosf (folio,idformadepago,importe,propina,tipodecambio,referencia,idturno_cierre,procesado,sistema_envio)\r\n                values ('",
														text30.ToString(),
														"','",
														text56.ToString(),
														"','",
														num5.ToString("N2"),
														"','0','1','','",
														this.lblidturnodelticket.Text,
														"','1','1')"
													});
													sqlQuery.execQuery(text8);
													bool flag245 = Operators.CompareString(text51, "Todas", false) == 0;
													if (flag245)
													{
														text8 = "Update chequesf set efectivo='0.00' , tarjeta='0.00' , vales = '0.00' , otros='0.00' where folio= '" + text30 + "'";
														sqlQuery.execQuery(text8);
													}
													bool flag246 = Operators.CompareString(text51, "Todas", false) != 0;
													if (flag246)
													{
														text8 = string.Concat(new string[] { "Update chequesf set efectivo='0.00' , tarjeta='0.00' , vales = '0.00' , otros='0.00' where folio= '", text30, "'  and seriefolio = '", text51, "'" });
														sqlQuery.execQuery(text8);
													}
													bool flag247 = Conversions.ToDouble(text57) == 4.0;
													if (flag247)
													{
														bool flag248 = Operators.CompareString(text51, "Todas", false) == 0;
														if (flag248)
														{
															text8 = string.Concat(new string[]
															{
																"Update chequesf set Otros = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
														bool flag249 = Operators.CompareString(text51, "Todas", false) != 0;
														if (flag249)
														{
															text8 = string.Concat(new string[]
															{
																"Update chequesf set Otros = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"'  and seriefolio = '",
																text51,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
													}
													bool flag250 = Conversions.ToDouble(text57) == 3.0;
													if (flag250)
													{
														bool flag251 = Operators.CompareString(text51, "Todas", false) == 0;
														if (flag251)
														{
															text8 = string.Concat(new string[]
															{
																"Update chequesf set Vales = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
														bool flag252 = Operators.CompareString(text51, "Todas", false) != 0;
														if (flag252)
														{
															text8 = string.Concat(new string[]
															{
																"Update chequesf set Vales = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"'  and seriefolio = '",
																text51,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
													}
													bool flag253 = Conversions.ToDouble(text57) == 1.0;
													if (flag253)
													{
														bool flag254 = Operators.CompareString(text51, "Todas", false) == 0;
														if (flag254)
														{
															text8 = string.Concat(new string[]
															{
																"Update chequesf set Efectivo = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
														bool flag255 = Operators.CompareString(text51, "Todas", false) != 0;
														if (flag255)
														{
															text8 = string.Concat(new string[]
															{
																"Update chequesf set Efectivo = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"' and seriefolio = '",
																text51,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
													}
													bool flag256 = Conversions.ToDouble(text57) == 2.0;
													if (flag256)
													{
														bool flag257 = Operators.CompareString(text51, "Todas", false) == 0;
														if (flag257)
														{
															text8 = string.Concat(new string[]
															{
																"Update chequesf set Tarjeta = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
														bool flag258 = Operators.CompareString(text51, "Todas", false) != 0;
														if (flag258)
														{
															text8 = string.Concat(new string[]
															{
																"Update chequesf set Tarjeta = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"' and seriefolio = '",
																text51,
																"'"
															});
															sqlQuery.execQuery(text8);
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
								bool flag259 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue2, null, "Cells", new object[] { "Modificar" }, null, null, null), null, "Value", new object[0], null, null, null), true, false), Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue2, null, "cells", new object[] { "Otros" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectNotEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue2, null, "cells", new object[] { "Efectivo" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue2, null, "cells", new object[] { "Vales" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectNotEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue2, null, "cells", new object[] { "Tarjeta" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)));
								if (flag259)
								{
									text8 = "SELECT m from H";
									sqlDataReader2 = (SqlDataReader)sqlQuery_Conn.execReader_conn(text8);
									bool flag260 = sqlDataReader2.Read();
									if (flag260)
									{
										string text39 = Tools.Desencriptar(sqlDataReader2[0].ToString().Trim());
										string text55 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text39.ToString() + "'";
										SqlDataReader sqlDataReader7 = (SqlDataReader)sqlQuery.execReader(text55);
										bool hasRows47 = sqlDataReader7.HasRows;
										if (hasRows47)
										{
											while (sqlDataReader7.Read())
											{
												string text56 = Conversions.ToString(sqlDataReader7[0]);
												string text57 = Conversions.ToString(sqlDataReader7[1]);
												try
												{
													text8 = string.Concat(new string[]
													{
														" insert into chequespagosf (folio,idformadepago,importe,propina,tipodecambio,referencia,idturno_cierre,procesado,sistema_envio)\r\n                values ('",
														text30.ToString(),
														"','",
														text56.ToString(),
														"','",
														num5.ToString("N2"),
														"','0','1','','",
														this.lblidturnodelticket.Text,
														"','1','1')"
													});
													sqlQuery.execQuery(text8);
													bool flag261 = Operators.CompareString(text51, "Todas", false) == 0;
													if (flag261)
													{
														text8 = "Update chequesf set efectivo='0.00' , tarjeta='0.00' , vales = '0.00' , otros='0.00' where folio= '" + text30 + "'";
														sqlQuery.execQuery(text8);
													}
													bool flag262 = Operators.CompareString(text51, "Todas", false) != 0;
													if (flag262)
													{
														text8 = string.Concat(new string[] { "Update chequesf set efectivo='0.00' , tarjeta='0.00' , vales = '0.00' , otros='0.00' where folio= '", text30, "' and seriefolio = '", text51, "'" });
														sqlQuery.execQuery(text8);
													}
													bool flag263 = Conversions.ToDouble(text57) == 4.0;
													if (flag263)
													{
														bool flag264 = Operators.CompareString(text51, "Todas", false) == 0;
														if (flag264)
														{
															text8 = string.Concat(new string[]
															{
																"Update chequesf set Otros = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
														bool flag265 = Operators.CompareString(text51, "Todas", false) != 0;
														if (flag265)
														{
															text8 = string.Concat(new string[]
															{
																"Update chequesf set Otros = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"' and seriefolio = '",
																text51,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
													}
													bool flag266 = Conversions.ToDouble(text57) == 3.0;
													if (flag266)
													{
														bool flag267 = Operators.CompareString(text51, "Todas", false) == 0;
														if (flag267)
														{
															text8 = string.Concat(new string[]
															{
																"Update chequesf set Vales = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
														bool flag268 = Operators.CompareString(text51, "Todas", false) != 0;
														if (flag268)
														{
															text8 = string.Concat(new string[]
															{
																"Update chequesf set Vales = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"' and seriefolio = '",
																text51,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
													}
													bool flag269 = Conversions.ToDouble(text57) == 1.0;
													if (flag269)
													{
														bool flag270 = Operators.CompareString(text51, "Todas", false) == 0;
														if (flag270)
														{
															text8 = string.Concat(new string[]
															{
																"Update chequesf set Efectivo = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
														bool flag271 = Operators.CompareString(text51, "Todas", false) != 0;
														if (flag271)
														{
															text8 = string.Concat(new string[]
															{
																"Update chequesf set Efectivo = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"' and seriefolio = '",
																text51,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
													}
													bool flag272 = Conversions.ToDouble(text57) == 2.0;
													if (flag272)
													{
														bool flag273 = Operators.CompareString(text51, "Todas", false) == 0;
														if (flag273)
														{
															text8 = string.Concat(new string[]
															{
																"Update chequesf set Tarjeta = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
														bool flag274 = Operators.CompareString(text51, "Todas", false) != 0;
														if (flag274)
														{
															text8 = string.Concat(new string[]
															{
																"Update chequesf set Tarjeta = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"' and seriefolio = '",
																text51,
																"'"
															});
															sqlQuery.execQuery(text8);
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
								bool flag275 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue2, null, "Cells", new object[] { "Modificar" }, null, null, null), null, "Value", new object[0], null, null, null), true, false), Operators.CompareObjectNotEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue2, null, "cells", new object[] { "Otros" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectNotEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue2, null, "cells", new object[] { "Efectivo" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue2, null, "cells", new object[] { "Vales" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue2, null, "cells", new object[] { "Tarjeta" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)));
								if (flag275)
								{
									text8 = "SELECT m from H";
									sqlDataReader2 = (SqlDataReader)sqlQuery_Conn.execReader_conn(text8);
									bool flag276 = sqlDataReader2.Read();
									if (flag276)
									{
										string text39 = Tools.Desencriptar(sqlDataReader2[0].ToString().Trim());
										string text55 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text39.ToString() + "'";
										SqlDataReader sqlDataReader7 = (SqlDataReader)sqlQuery.execReader(text55);
										bool hasRows48 = sqlDataReader7.HasRows;
										if (hasRows48)
										{
											while (sqlDataReader7.Read())
											{
												string text56 = Conversions.ToString(sqlDataReader7[0]);
												string text57 = Conversions.ToString(sqlDataReader7[1]);
												try
												{
													text8 = string.Concat(new string[]
													{
														" insert into chequespagosf (folio,idformadepago,importe,propina,tipodecambio,referencia,idturno_cierre,procesado,sistema_envio)\r\n                values ('",
														text30.ToString(),
														"','",
														text56.ToString(),
														"','",
														num5.ToString("N2"),
														"','0','1','','",
														this.lblidturnodelticket.Text,
														"','1','1')"
													});
													sqlQuery.execQuery(text8);
													bool flag277 = Operators.CompareString(text51, "Todas", false) == 0;
													if (flag277)
													{
														text8 = "Update chequesf set efectivo='0.00' , tarjeta='0.00' , vales = '0.00' , otros='0.00' where folio= '" + text30 + "'";
														sqlQuery.execQuery(text8);
													}
													bool flag278 = Operators.CompareString(text51, "Todas", false) != 0;
													if (flag278)
													{
														text8 = string.Concat(new string[] { "Update chequesf set efectivo='0.00' , tarjeta='0.00' , vales = '0.00' , otros='0.00' where folio= '", text30, "' and seriefolio = '", text51, "'" });
														sqlQuery.execQuery(text8);
													}
													bool flag279 = Conversions.ToDouble(text57) == 4.0;
													if (flag279)
													{
														bool flag280 = Operators.CompareString(text51, "Todas", false) == 0;
														if (flag280)
														{
															text8 = string.Concat(new string[]
															{
																"Update chequesf set Otros = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
														bool flag281 = Operators.CompareString(text51, "Todas", false) != 0;
														if (flag281)
														{
															text8 = string.Concat(new string[]
															{
																"Update chequesf set Otros = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"' and seriefolio = '",
																text51,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
													}
													bool flag282 = Conversions.ToDouble(text57) == 3.0;
													if (flag282)
													{
														bool flag283 = Operators.CompareString(text51, "Todas", false) == 0;
														if (flag283)
														{
															text8 = string.Concat(new string[]
															{
																"Update chequesf set Vales = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
														bool flag284 = Operators.CompareString(text51, "Todas", false) != 0;
														if (flag284)
														{
															text8 = string.Concat(new string[]
															{
																"Update chequesf set Vales = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"' and seriefolio = '",
																text51,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
													}
													bool flag285 = Conversions.ToDouble(text57) == 1.0;
													if (flag285)
													{
														bool flag286 = Operators.CompareString(text51, "Todas", false) == 0;
														if (flag286)
														{
															text8 = string.Concat(new string[]
															{
																"Update chequesf set Efectivo = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
														bool flag287 = Operators.CompareString(text51, "Todas", false) != 0;
														if (flag287)
														{
															text8 = string.Concat(new string[]
															{
																"Update chequesf set Efectivo = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"' and seriefolio = '",
																text51,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
													}
													bool flag288 = Conversions.ToDouble(text57) == 2.0;
													if (flag288)
													{
														bool flag289 = Operators.CompareString(text51, "Todas", false) == 0;
														if (flag289)
														{
															text8 = string.Concat(new string[]
															{
																"Update chequesf set Tarjeta = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
														bool flag290 = Operators.CompareString(text51, "Todas", false) != 0;
														if (flag290)
														{
															text8 = string.Concat(new string[]
															{
																"Update chequesf set Tarjeta = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"' and seriefolio = '",
																text51,
																"'"
															});
															sqlQuery.execQuery(text8);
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
								bool flag291 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue2, null, "Cells", new object[] { "Modificar" }, null, null, null), null, "Value", new object[0], null, null, null), true, false), Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue2, null, "cells", new object[] { "Otros" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectNotEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue2, null, "cells", new object[] { "Efectivo" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectNotEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue2, null, "cells", new object[] { "Vales" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue2, null, "cells", new object[] { "Tarjeta" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)));
								if (flag291)
								{
									text8 = "SELECT m from H";
									sqlDataReader2 = (SqlDataReader)sqlQuery_Conn.execReader_conn(text8);
									bool flag292 = sqlDataReader2.Read();
									if (flag292)
									{
										string text39 = Tools.Desencriptar(sqlDataReader2[0].ToString().Trim());
										string text55 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text39.ToString() + "'";
										SqlDataReader sqlDataReader7 = (SqlDataReader)sqlQuery.execReader(text55);
										bool hasRows49 = sqlDataReader7.HasRows;
										if (hasRows49)
										{
											while (sqlDataReader7.Read())
											{
												string text56 = Conversions.ToString(sqlDataReader7[0]);
												string text57 = Conversions.ToString(sqlDataReader7[1]);
												try
												{
													text8 = string.Concat(new string[]
													{
														" insert into chequespagosf (folio,idformadepago,importe,propina,tipodecambio,referencia,idturno_cierre,procesado,sistema_envio)\r\n                values ('",
														text30.ToString(),
														"','",
														text56.ToString(),
														"','",
														num5.ToString("N2"),
														"','0','1','','",
														this.lblidturnodelticket.Text,
														"','1','1')"
													});
													sqlQuery.execQuery(text8);
													bool flag293 = Operators.CompareString(text51, "Todas", false) == 0;
													if (flag293)
													{
														text8 = "Update chequesf set efectivo='0.00' , tarjeta='0.00' , vales = '0.00' , otros='0.00' where folio= '" + text30 + "'";
														sqlQuery.execQuery(text8);
													}
													bool flag294 = Operators.CompareString(text51, "Todas", false) != 0;
													if (flag294)
													{
														text8 = string.Concat(new string[] { "Update chequesf set efectivo='0.00' , tarjeta='0.00' , vales = '0.00' , otros='0.00' where folio= '", text30, "' and seriefolio = '", text51, "'" });
														sqlQuery.execQuery(text8);
													}
													bool flag295 = Conversions.ToDouble(text57) == 4.0;
													if (flag295)
													{
														bool flag296 = Operators.CompareString(text51, "Todas", false) == 0;
														if (flag296)
														{
															text8 = string.Concat(new string[]
															{
																"Update chequesf set Otros = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
														bool flag297 = Operators.CompareString(text51, "Todas", false) != 0;
														if (flag297)
														{
															text8 = string.Concat(new string[]
															{
																"Update chequesf set Otros = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"' and seriefolio = '",
																text51,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
													}
													bool flag298 = Conversions.ToDouble(text57) == 3.0;
													if (flag298)
													{
														bool flag299 = Operators.CompareString(text51, "Todas", false) == 0;
														if (flag299)
														{
															text8 = string.Concat(new string[]
															{
																"Update chequesf set Vales = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
														bool flag300 = Operators.CompareString(text51, "Todas", false) != 0;
														if (flag300)
														{
															text8 = string.Concat(new string[]
															{
																"Update chequesf set Vales = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"' and seriefolio = '",
																text51,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
													}
													bool flag301 = Conversions.ToDouble(text57) == 1.0;
													if (flag301)
													{
														bool flag302 = Operators.CompareString(text51, "Todas", false) == 0;
														if (flag302)
														{
															text8 = string.Concat(new string[]
															{
																"Update chequesf set Efectivo = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
														bool flag303 = Operators.CompareString(text51, "Todas", false) != 0;
														if (flag303)
														{
															text8 = string.Concat(new string[]
															{
																"Update chequesf set Efectivo = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"' and seriefolio = '",
																text51,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
													}
													bool flag304 = Conversions.ToDouble(text57) == 2.0;
													if (flag304)
													{
														bool flag305 = Operators.CompareString(text51, "Todas", false) == 0;
														if (flag305)
														{
															text8 = string.Concat(new string[]
															{
																"Update chequesf set Tarjeta = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
														bool flag306 = Operators.CompareString(text51, "Todas", false) != 0;
														if (flag306)
														{
															text8 = string.Concat(new string[]
															{
																"Update chequesf set Tarjeta = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"' and seriefolio = '",
																text51,
																"'"
															});
															sqlQuery.execQuery(text8);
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
								bool flag307 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue2, null, "Cells", new object[] { "Modificar" }, null, null, null), null, "Value", new object[0], null, null, null), true, false), Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue2, null, "cells", new object[] { "Otros" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue2, null, "cells", new object[] { "Efectivo" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectNotEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue2, null, "cells", new object[] { "Vales" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectNotEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue2, null, "cells", new object[] { "Tarjeta" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)));
								if (flag307)
								{
									text8 = "SELECT m from H";
									sqlDataReader2 = (SqlDataReader)sqlQuery_Conn.execReader_conn(text8);
									bool flag308 = sqlDataReader2.Read();
									if (flag308)
									{
										string text39 = Tools.Desencriptar(sqlDataReader2[0].ToString().Trim());
										string text55 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text39.ToString() + "'";
										SqlDataReader sqlDataReader7 = (SqlDataReader)sqlQuery.execReader(text55);
										bool hasRows50 = sqlDataReader7.HasRows;
										if (hasRows50)
										{
											while (sqlDataReader7.Read())
											{
												string text56 = Conversions.ToString(sqlDataReader7[0]);
												string text57 = Conversions.ToString(sqlDataReader7[1]);
												try
												{
													text8 = string.Concat(new string[]
													{
														" insert into chequespagosf (folio,idformadepago,importe,propina,tipodecambio,referencia,idturno_cierre,procesado,sistema_envio)\r\n                values ('",
														text30.ToString(),
														"','",
														text56.ToString(),
														"','",
														num5.ToString("N2"),
														"','0','1','','",
														this.lblidturnodelticket.Text,
														"','1','1')"
													});
													sqlQuery.execQuery(text8);
													bool flag309 = Operators.CompareString(text51, "Todas", false) == 0;
													if (flag309)
													{
														text8 = "Update chequesf set efectivo='0.00' , tarjeta='0.00' , vales = '0.00' , otros='0.00' where folio= '" + text30 + "'";
														sqlQuery.execQuery(text8);
													}
													bool flag310 = Operators.CompareString(text51, "Todas", false) != 0;
													if (flag310)
													{
														text8 = string.Concat(new string[] { "Update chequesf set efectivo='0.00' , tarjeta='0.00' , vales = '0.00' , otros='0.00' where folio= '", text30, "' and seriefolio = '", text51, "'" });
														sqlQuery.execQuery(text8);
													}
													bool flag311 = Conversions.ToDouble(text57) == 4.0;
													if (flag311)
													{
														bool flag312 = Operators.CompareString(text51, "Todas", false) == 0;
														if (flag312)
														{
															text8 = string.Concat(new string[]
															{
																"Update chequesf set Otros = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
														bool flag313 = Operators.CompareString(text51, "Todas", false) != 0;
														if (flag313)
														{
															text8 = string.Concat(new string[]
															{
																"Update chequesf set Otros = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"' and seriefolio = '",
																text51,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
													}
													bool flag314 = Conversions.ToDouble(text57) == 3.0;
													if (flag314)
													{
														bool flag315 = Operators.CompareString(text51, "Todas", false) == 0;
														if (flag315)
														{
															text8 = string.Concat(new string[]
															{
																"Update chequesf set Vales = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
														bool flag316 = Operators.CompareString(text51, "Todas", false) != 0;
														if (flag316)
														{
															text8 = string.Concat(new string[]
															{
																"Update chequesf set Vales = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"' and seriefolio = '",
																text51,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
													}
													bool flag317 = Conversions.ToDouble(text57) == 1.0;
													if (flag317)
													{
														bool flag318 = Operators.CompareString(text51, "Todas", false) == 0;
														if (flag318)
														{
															text8 = string.Concat(new string[]
															{
																"Update chequesf set Efectivo = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
														bool flag319 = Operators.CompareString(text51, "Todas", false) != 0;
														if (flag319)
														{
															text8 = string.Concat(new string[]
															{
																"Update chequesf set Efectivo = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"' and seriefolio = '",
																text51,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
													}
													bool flag320 = Conversions.ToDouble(text57) == 2.0;
													if (flag320)
													{
														bool flag321 = Operators.CompareString(text51, "Todas", false) == 0;
														if (flag321)
														{
															text8 = string.Concat(new string[]
															{
																"Update chequesf set Tarjeta = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
														bool flag322 = Operators.CompareString(text51, "Todas", false) != 0;
														if (flag322)
														{
															text8 = string.Concat(new string[]
															{
																"Update chequesf set Tarjeta = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"' and seriefolio = '",
																text51,
																"'"
															});
															sqlQuery.execQuery(text8);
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
								bool flag323 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue2, null, "Cells", new object[] { "Modificar" }, null, null, null), null, "Value", new object[0], null, null, null), true, false), Operators.CompareObjectNotEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue2, null, "cells", new object[] { "Otros" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue2, null, "cells", new object[] { "Efectivo" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue2, null, "cells", new object[] { "Vales" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectNotEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue2, null, "cells", new object[] { "Tarjeta" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)));
								if (flag323)
								{
									text8 = "SELECT m from H";
									sqlDataReader2 = (SqlDataReader)sqlQuery_Conn.execReader_conn(text8);
									bool flag324 = sqlDataReader2.Read();
									if (flag324)
									{
										string text39 = Tools.Desencriptar(sqlDataReader2[0].ToString().Trim());
										string text55 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text39.ToString() + "'";
										SqlDataReader sqlDataReader7 = (SqlDataReader)sqlQuery.execReader(text55);
										bool hasRows51 = sqlDataReader7.HasRows;
										if (hasRows51)
										{
											while (sqlDataReader7.Read())
											{
												string text56 = Conversions.ToString(sqlDataReader7[0]);
												string text57 = Conversions.ToString(sqlDataReader7[1]);
												try
												{
													text8 = string.Concat(new string[]
													{
														" insert into chequespagosf (folio,idformadepago,importe,propina,tipodecambio,referencia,idturno_cierre,procesado,sistema_envio)\r\n                values ('",
														text30.ToString(),
														"','",
														text56.ToString(),
														"','",
														num5.ToString("N2"),
														"','0','1','','",
														this.lblidturnodelticket.Text,
														"','1','1')"
													});
													sqlQuery.execQuery(text8);
													bool flag325 = Operators.CompareString(text51, "Todas", false) == 0;
													if (flag325)
													{
														text8 = "Update chequesf set efectivo='0.00' , tarjeta='0.00' , vales = '0.00' , otros='0.00' where folio= '" + text30 + "'";
														sqlQuery.execQuery(text8);
													}
													bool flag326 = Operators.CompareString(text51, "Todas", false) != 0;
													if (flag326)
													{
														text8 = string.Concat(new string[] { "Update chequesf set efectivo='0.00' , tarjeta='0.00' , vales = '0.00' , otros='0.00' where folio= '", text30, "' and seriefolio = '", text51, "'" });
														sqlQuery.execQuery(text8);
													}
													bool flag327 = Conversions.ToDouble(text57) == 4.0;
													if (flag327)
													{
														bool flag328 = Operators.CompareString(text51, "Todas", false) == 0;
														if (flag328)
														{
															text8 = string.Concat(new string[]
															{
																"Update chequesf set Otros = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
														bool flag329 = Operators.CompareString(text51, "Todas", false) != 0;
														if (flag329)
														{
															text8 = string.Concat(new string[]
															{
																"Update chequesf set Otros = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"' and seriefolio = '",
																text51,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
													}
													bool flag330 = Conversions.ToDouble(text57) == 3.0;
													if (flag330)
													{
														bool flag331 = Operators.CompareString(text51, "Todas", false) == 0;
														if (flag331)
														{
															text8 = string.Concat(new string[]
															{
																"Update chequesf set Vales = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
														bool flag332 = Operators.CompareString(text51, "Todas", false) != 0;
														if (flag332)
														{
															text8 = string.Concat(new string[]
															{
																"Update chequesf set Vales = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"' and seriefolio = '",
																text51,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
													}
													bool flag333 = Conversions.ToDouble(text57) == 1.0;
													if (flag333)
													{
														bool flag334 = Operators.CompareString(text51, "Todas", false) == 0;
														if (flag334)
														{
															text8 = string.Concat(new string[]
															{
																"Update chequesf set Efectivo = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
														bool flag335 = Operators.CompareString(text51, "Todas", false) != 0;
														if (flag335)
														{
															text8 = string.Concat(new string[]
															{
																"Update chequesf set Efectivo = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"' and seriefolio = '",
																text51,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
													}
													bool flag336 = Conversions.ToDouble(text57) == 2.0;
													if (flag336)
													{
														bool flag337 = Operators.CompareString(text51, "Todas", false) == 0;
														if (flag337)
														{
															text8 = string.Concat(new string[]
															{
																"Update chequesf set Tarjeta = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
														bool flag338 = Operators.CompareString(text51, "Todas", false) != 0;
														if (flag338)
														{
															text8 = string.Concat(new string[]
															{
																"Update chequesf set Tarjeta = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"' and seriefolio = '",
																text51,
																"'"
															});
															sqlQuery.execQuery(text8);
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
								bool flag339 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue2, null, "Cells", new object[] { "Modificar" }, null, null, null), null, "Value", new object[0], null, null, null), true, false), Operators.CompareObjectNotEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue2, null, "cells", new object[] { "Otros" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue2, null, "cells", new object[] { "Efectivo" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectNotEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue2, null, "cells", new object[] { "Vales" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)), Operators.CompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue2, null, "cells", new object[] { "Tarjeta" }, null, null, null), null, "value", new object[0], null, null, null), 0, false)));
								if (flag339)
								{
									text8 = "SELECT m from H";
									sqlDataReader2 = (SqlDataReader)sqlQuery_Conn.execReader_conn(text8);
									bool flag340 = sqlDataReader2.Read();
									if (flag340)
									{
										string text39 = Tools.Desencriptar(sqlDataReader2[0].ToString().Trim());
										string text55 = "select idformadepago , tipo from formasdepago where idformadepago = '" + text39.ToString() + "'";
										SqlDataReader sqlDataReader7 = (SqlDataReader)sqlQuery.execReader(text55);
										bool hasRows52 = sqlDataReader7.HasRows;
										if (hasRows52)
										{
											while (sqlDataReader7.Read())
											{
												string text56 = Conversions.ToString(sqlDataReader7[0]);
												string text57 = Conversions.ToString(sqlDataReader7[1]);
												try
												{
													text8 = string.Concat(new string[]
													{
														" insert into chequespagosf (folio,idformadepago,importe,propina,tipodecambio,referencia,idturno_cierre,procesado,sistema_envio)\r\n                values ('",
														text30.ToString(),
														"','",
														text56.ToString(),
														"','",
														num5.ToString("N2"),
														"','0','1','','",
														this.lblidturnodelticket.Text,
														"','1','1')"
													});
													sqlQuery.execQuery(text8);
													bool flag341 = Operators.CompareString(text51, "Todas", false) == 0;
													if (flag341)
													{
														text8 = "Update chequesf set efectivo='0.00' , tarjeta='0.00' , vales = '0.00' , otros='0.00' where folio= '" + text30 + "'";
														sqlQuery.execQuery(text8);
													}
													bool flag342 = Operators.CompareString(text51, "Todas", false) != 0;
													if (flag342)
													{
														text8 = string.Concat(new string[] { "Update chequesf set efectivo='0.00' , tarjeta='0.00' , vales = '0.00' , otros='0.00' where folio= '", text30, "' and seriefolio = '", text51, "'" });
														sqlQuery.execQuery(text8);
													}
													bool flag343 = Conversions.ToDouble(text57) == 4.0;
													if (flag343)
													{
														bool flag344 = Operators.CompareString(text51, "Todas", false) == 0;
														if (flag344)
														{
															text8 = string.Concat(new string[]
															{
																"Update chequesf set Otros = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
														bool flag345 = Operators.CompareString(text51, "Todas", false) != 0;
														if (flag345)
														{
															text8 = string.Concat(new string[]
															{
																"Update chequesf set Otros = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"' and seriefolio = '",
																text51,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
													}
													bool flag346 = Conversions.ToDouble(text57) == 3.0;
													if (flag346)
													{
														bool flag347 = Operators.CompareString(text51, "Todas", false) == 0;
														if (flag347)
														{
															text8 = string.Concat(new string[]
															{
																"Update chequesf set Vales = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
														bool flag348 = Operators.CompareString(text51, "Todas", false) != 0;
														if (flag348)
														{
															text8 = string.Concat(new string[]
															{
																"Update chequesf set Vales = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"' and seriefolio = '",
																text51,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
													}
													bool flag349 = Conversions.ToDouble(text57) == 1.0;
													if (flag349)
													{
														bool flag350 = Operators.CompareString(text51, "Todas", false) == 0;
														if (flag350)
														{
															text8 = string.Concat(new string[]
															{
																"Update chequesf set Efectivo = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
														bool flag351 = Operators.CompareString(text51, "Todas", false) != 0;
														if (flag351)
														{
															text8 = string.Concat(new string[]
															{
																"Update chequesf set Efectivo = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"' and seriefolio = '",
																text51,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
													}
													bool flag352 = Conversions.ToDouble(text57) == 2.0;
													if (flag352)
													{
														bool flag353 = Operators.CompareString(text51, "Todas", false) == 0;
														if (flag353)
														{
															text8 = string.Concat(new string[]
															{
																"Update chequesf set Tarjeta = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"'"
															});
															sqlQuery.execQuery(text8);
														}
														bool flag354 = Operators.CompareString(text51, "Todas", false) != 0;
														if (flag354)
														{
															text8 = string.Concat(new string[]
															{
																"Update chequesf set Tarjeta = '",
																num5.ToString("N2"),
																"' where folio='",
																text30,
																"' and seriefolio = '",
																text51,
																"'"
															});
															sqlQuery.execQuery(text8);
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
								double num39 = default(double);
								try
								{
									text8 = "select ISNULL(sum(preciosinimpuestos*cantidad/100 *impuesto1),0) from cheqdetf where foliodet = '" + text30 + "'";
									sqlDataReader2 = (SqlDataReader)sqlQuery.execReader(text8);
									bool flag355 = sqlDataReader2.Read();
									if (flag355)
									{
										num39 = Conversions.ToDouble(sqlDataReader2[0]);
									}
									text8 = "select ISNULL(sum(precio*cantidad-(preciosinimpuestos*cantidad/100*impuesto1)),0) from cheqdetf where foliodet = '" + text30 + "'";
									sqlDataReader2 = (SqlDataReader)sqlQuery.execReader(text8);
									bool flag356 = sqlDataReader2.Read();
									double num40 = default(double);
									if (flag356)
									{
										num40 = Conversions.ToDouble(sqlDataReader2[0]);
									}
									bool flag357 = Operators.CompareString(text51, "Todas", false) == 0;
									if (flag357)
									{
										text8 = string.Concat(new string[]
										{
											"Update chequesf set total = '",
											num5.ToString("N2"),
											"' , subtotal='",
											num40.ToString("N2"),
											"' ,  descuento = 0 , usuariodescuento='' , idtipodescuento='' , descuentoimporte=0 ,totalconpropina = '",
											num5.ToString("N2"),
											"' , TotalConCargo='",
											num5.ToString("N2"),
											"' ,  TotalConPropinaCargo='",
											num5.ToString("N2"),
											"' ,  TotalSinDescuento='",
											num5.ToString("N2"),
											"',  SubtotalConDescuento='",
											num40.ToString("N2"),
											"'   where folio = '",
											text30,
											"'"
										});
										sqlQuery.execQuery(text8);
									}
									bool flag358 = Operators.CompareString(text51, "Todas", false) != 0;
									if (flag358)
									{
										text8 = string.Concat(new string[]
										{
											"Update chequesf set total = '",
											num5.ToString("N2"),
											"' , subtotal='",
											num40.ToString("N2"),
											"' ,  descuento = 0 , usuariodescuento='' , idtipodescuento='' , descuentoimporte=0 ,totalconpropina = '",
											num5.ToString("N2"),
											"' , TotalConCargo='",
											num5.ToString("N2"),
											"' ,  TotalConPropinaCargo='",
											num5.ToString("N2"),
											"' ,  TotalSinDescuento='",
											num5.ToString("N2"),
											"',  SubtotalConDescuento='",
											num40.ToString("N2"),
											"'   where folio = '",
											text30,
											"' and seriefolio = '",
											text51,
											"'"
										});
										sqlQuery.execQuery(text8);
									}
								}
								catch (Exception ex29)
								{
								}
								this.progBar.Value = 60;
								SqlQuery sqlQuery12 = new SqlQuery();
								bool flag359 = Operators.CompareString(text51, "Todas", false) == 0;
								if (flag359)
								{
									try
									{
										text8 = "select ISNULL(sum(preciosinimpuestos*cantidad),0)  from cheqdetf A \r\n                                            Inner Join Productos B on B.idproducto = a.idproducto\r\n                                            Inner join grupos C on C.idgrupo = b.idgrupo\r\n                                            Inner Join gruposiclasificacion D on D.clasificacionventa = c.clasificacion \r\n                                            WHERE\r\n                                            a.foliodet='" + text30 + "' and d.clasificacionventa=1";
										sqlDataReader2 = (SqlDataReader)sqlQuery12.execReader(text8);
										bool hasRows53 = sqlDataReader2.HasRows;
										if (hasRows53)
										{
											while (sqlDataReader2.Read())
											{
												text8 = string.Concat(new string[]
												{
													"Update chequesf Set   totalbebidas='",
													Conversions.ToDouble(sqlDataReader2[0]).ToString("N2"),
													"' , totalimpuesto1='",
													num39.ToString("N2"),
													"' ,  totalimpuestod1='",
													num39.ToString("N2"),
													"' where folio = '",
													text30,
													"'"
												});
												sqlQuery.execQuery(text8);
											}
										}
										text8 = "select ISNULL(sum(preciosinimpuestos*cantidad),0)   from cheqdetf A \r\n                                                        Inner Join Productos B on B.idproducto = a.idproducto\r\n                                                        Inner join grupos C on C.idgrupo = b.idgrupo\r\n                                                        Inner Join gruposiclasificacion D on D.clasificacionventa = c.clasificacion \r\n                                                        WHERE\r\n                                                        a.foliodet='" + text30 + "' and d.clasificacionventa=2";
										sqlDataReader2 = (SqlDataReader)sqlQuery12.execReader(text8);
										bool hasRows54 = sqlDataReader2.HasRows;
										if (hasRows54)
										{
											while (sqlDataReader2.Read())
											{
												text8 = string.Concat(new string[]
												{
													"Update chequesf Set totalalimentos = '",
													Conversions.ToDouble(sqlDataReader2[0]).ToString("N2"),
													"' , totalimpuesto1='",
													num39.ToString("N2"),
													"' ,  totalimpuestod1='",
													num39.ToString("N2"),
													"' where folio = '",
													text30,
													"'"
												});
												sqlQuery.execQuery(text8);
											}
										}
										text8 = "select ISNULL(sum(preciosinimpuestos*cantidad),0)   from cheqdetf A \r\n                                                        Inner Join Productos B on B.idproducto = a.idproducto\r\n                                                        Inner join grupos C on C.idgrupo = b.idgrupo\r\n                                                        Inner Join gruposiclasificacion D on D.clasificacionventa = c.clasificacion \r\n                                                        WHERE\r\n                                                        a.foliodet='" + text30 + "' and d.clasificacionventa=3";
										sqlDataReader2 = (SqlDataReader)sqlQuery12.execReader(text8);
										bool hasRows55 = sqlDataReader2.HasRows;
										if (hasRows55)
										{
											while (sqlDataReader2.Read())
											{
												text8 = string.Concat(new string[]
												{
													"Update chequesf Set  totalotros='",
													Conversions.ToDouble(sqlDataReader2[0]).ToString("N2"),
													"' ,  totalimpuesto1='",
													num39.ToString("N2"),
													"' ,  totalimpuestod1='",
													num39.ToString("N2"),
													"' where folio = '",
													text30,
													"'"
												});
												sqlQuery.execQuery(text8);
											}
										}
									}
									catch (Exception ex30)
									{
									}
								}
								bool flag360 = Operators.CompareString(text51, "Todas", false) != 0;
								if (flag360)
								{
									try
									{
										text8 = "select ISNULL(sum(preciosinimpuestos*cantidad),0)  from cheqdetf A \r\n                                            Inner Join Productos B on B.idproducto = a.idproducto\r\n                                            Inner join grupos C on C.idgrupo = b.idgrupo\r\n                                            Inner Join gruposiclasificacion D on D.clasificacionventa = c.clasificacion \r\n                                            WHERE\r\n                                            a.foliodet='" + text30 + "' and d.clasificacionventa=1";
										sqlDataReader2 = (SqlDataReader)sqlQuery12.execReader(text8);
										bool hasRows56 = sqlDataReader2.HasRows;
										if (hasRows56)
										{
											while (sqlDataReader2.Read())
											{
												text8 = string.Concat(new string[]
												{
													"Update chequesf Set  totalbebidas='",
													Conversions.ToDouble(sqlDataReader2[0]).ToString("N2"),
													"' , totalimpuesto1='",
													num39.ToString("N2"),
													"' ,  totalimpuestod1='",
													num39.ToString("N2"),
													"' where folio = '",
													text30,
													"' and seriefolio = '",
													text51,
													"'"
												});
												sqlQuery.execQuery(text8);
											}
											sqlDataReader2.Close();
										}
										text8 = "select ISNULL(sum(preciosinimpuestos*cantidad),0)  from cheqdetf A \r\n                                                        Inner Join Productos B on B.idproducto = a.idproducto\r\n                                                        Inner join grupos C on C.idgrupo = b.idgrupo\r\n                                                        Inner Join gruposiclasificacion D on D.clasificacionventa = c.clasificacion \r\n                                                        WHERE\r\n                                                        a.foliodet='" + text30 + "' and d.clasificacionventa=2";
										sqlDataReader2 = (SqlDataReader)sqlQuery12.execReader(text8);
										bool hasRows57 = sqlDataReader2.HasRows;
										if (hasRows57)
										{
											while (sqlDataReader2.Read())
											{
												text8 = string.Concat(new string[]
												{
													"Update chequesf Set totalalimentos = '",
													Conversions.ToDouble(sqlDataReader2[0]).ToString("N2"),
													"' , totalimpuesto1='",
													num39.ToString("N2"),
													"' ,  totalimpuestod1='",
													num39.ToString("N2"),
													"' where folio = '",
													text30,
													"' and seriefolio = '",
													text51,
													"'"
												});
												sqlQuery.execQuery(text8);
											}
										}
										text8 = "select ISNULL(sum(preciosinimpuestos*cantidad),0)  from cheqdetf A \r\n                                                        Inner Join Productos B on B.idproducto = a.idproducto\r\n                                                        Inner join grupos C on C.idgrupo = b.idgrupo\r\n                                                        Inner Join gruposiclasificacion D on D.clasificacionventa = c.clasificacion \r\n                                                        WHERE\r\n                                                        a.foliodet='" + text30 + "' and d.clasificacionventa=3";
										sqlDataReader2 = (SqlDataReader)sqlQuery12.execReader(text8);
										bool hasRows58 = sqlDataReader2.HasRows;
										if (hasRows58)
										{
											while (sqlDataReader2.Read())
											{
												double num41 = Conversions.ToDouble(sqlDataReader2[0]);
												sqlQuery.execQuery(text8);
												text8 = string.Concat(new string[]
												{
													"Update chequesf Set totalotros='",
													num41.ToString("N2"),
													"' ,  totalimpuesto1='",
													num39.ToString("N2"),
													"' ,  totalimpuestod1='",
													num39.ToString("N2"),
													"' where folio = '",
													text30,
													"' and seriefolio = '",
													text51,
													"'"
												});
												sqlQuery.execQuery(text8);
											}
										}
									}
									catch (Exception ex31)
									{
									}
								}
								this.progBar.Value = 70;
								bool flag361 = Operators.CompareString(text51, "Todas", false) == 0;
								if (flag361)
								{
									try
									{
										text8 = "select ISNULL(sum(preciosinimpuestos*cantidad),0)   from cheqdetf A \r\n                                            Inner Join Productos B on B.idproducto = a.idproducto\r\n                                            Inner join grupos C on C.idgrupo = b.idgrupo\r\n                                            Inner Join gruposiclasificacion D on D.clasificacionventa = c.clasificacion \r\n                                            WHERE\r\n                                            a.foliodet='" + text30 + "' and d.clasificacionventa=1";
										sqlDataReader2 = (SqlDataReader)sqlQuery12.execReader(text8);
										bool hasRows59 = sqlDataReader2.HasRows;
										if (hasRows59)
										{
											while (sqlDataReader2.Read())
											{
												text8 = string.Concat(new string[]
												{
													"Update chequesf Set  totalbebidassindescuentos='",
													Conversions.ToDouble(sqlDataReader2[0]).ToString("N2"),
													"'  where folio = '",
													text30,
													"'"
												});
												sqlQuery.execQuery(text8);
											}
										}
										text8 = "select ISNULL(sum(preciosinimpuestos*cantidad),0)   from cheqdetf A \r\n                                                        Inner Join Productos B on B.idproducto = a.idproducto\r\n                                                        Inner join grupos C on C.idgrupo = b.idgrupo\r\n                                                        Inner Join gruposiclasificacion D on D.clasificacionventa = c.clasificacion \r\n                                                        WHERE\r\n                                                        a.foliodet='" + text30 + "' and d.clasificacionventa=2";
										sqlDataReader2 = (SqlDataReader)sqlQuery12.execReader(text8);
										bool hasRows60 = sqlDataReader2.HasRows;
										if (hasRows60)
										{
											while (sqlDataReader2.Read())
											{
												text8 = string.Concat(new string[]
												{
													"Update chequesf Set totalalimentossindescuentos = '",
													Conversions.ToDouble(sqlDataReader2[0]).ToString("N2"),
													"'  where folio = '",
													text30,
													"'"
												});
												sqlQuery.execQuery(text8);
											}
										}
										text8 = "select ISNULL(sum(preciosinimpuestos*cantidad),0)   from cheqdetf A \r\n                                                        Inner Join Productos B on B.idproducto = a.idproducto\r\n                                                        Inner join grupos C on C.idgrupo = b.idgrupo\r\n                                                        Inner Join gruposiclasificacion D on D.clasificacionventa = c.clasificacion \r\n                                                        WHERE\r\n                                                        a.foliodet='" + text30 + "' and d.clasificacionventa=3";
										sqlDataReader2 = (SqlDataReader)sqlQuery12.execReader(text8);
										bool hasRows61 = sqlDataReader2.HasRows;
										if (hasRows61)
										{
											while (sqlDataReader2.Read())
											{
												text8 = string.Concat(new string[]
												{
													"Update chequesf Set totalotrossindescuentos='",
													Conversions.ToDouble(sqlDataReader2[0]).ToString("N2"),
													"'  where folio = '",
													text30,
													"'"
												});
												sqlQuery.execQuery(text8);
											}
										}
									}
									catch (Exception ex32)
									{
									}
									bool flag362 = Operators.CompareString(text51, "Todas", false) != 0;
									if (flag362)
									{
										try
										{
											text8 = "select ISNULL(sum(preciosinimpuestos*cantidad),0)  from cheqdetf A \r\n                                            Inner Join Productos B on B.idproducto = a.idproducto\r\n                                            Inner join grupos C on C.idgrupo = b.idgrupo\r\n                                            Inner Join gruposiclasificacion D on D.clasificacionventa = c.clasificacion \r\n                                            WHERE\r\n                                            a.foliodet='" + text30 + "' and d.clasificacionventa=1";
											sqlDataReader2 = (SqlDataReader)sqlQuery12.execReader(text8);
											bool hasRows62 = sqlDataReader2.HasRows;
											if (hasRows62)
											{
												while (sqlDataReader2.Read())
												{
													text8 = string.Concat(new string[]
													{
														"Update chequesf Set  totalbebidassindescuentos='",
														Conversions.ToDouble(sqlDataReader2[0]).ToString("N2"),
														"' ,   where folio = '",
														text30,
														"' and seriefolio = '",
														text51,
														"'"
													});
													sqlQuery.execQuery(text8);
												}
											}
											text8 = "select ISNULL(sum(preciosinimpuestos*cantidad),0)   from cheqdetf A \r\n                                                        Inner Join Productos B on B.idproducto = a.idproducto\r\n                                                        Inner join grupos C on C.idgrupo = b.idgrupo\r\n                                                        Inner Join gruposiclasificacion D on D.clasificacionventa = c.clasificacion \r\n                                                        WHERE\r\n                                                        a.foliodet='" + text30 + "' and d.clasificacionventa=2";
											sqlDataReader2 = (SqlDataReader)sqlQuery12.execReader(text8);
											bool hasRows63 = sqlDataReader2.HasRows;
											if (hasRows63)
											{
												while (sqlDataReader2.Read())
												{
													text8 = string.Concat(new string[]
													{
														"Update chequesf Set totalalimentossindescuentos = '",
														Conversions.ToDouble(sqlDataReader2[0]).ToString("N2"),
														"'  where folio = '",
														text30,
														"' and seriefolio = '",
														text51,
														"'"
													});
													sqlQuery.execQuery(text8);
												}
											}
											text8 = "select ISNULL(sum(preciosinimpuestos*cantidad),0)  from cheqdetf A \r\n                                                        Inner Join Productos B on B.idproducto = a.idproducto\r\n                                                        Inner join grupos C on C.idgrupo = b.idgrupo\r\n                                                        Inner Join gruposiclasificacion D on D.clasificacionventa = c.clasificacion \r\n                                                        WHERE\r\n                                                        a.foliodet='" + text30 + "' and d.clasificacionventa=3";
											sqlDataReader2 = (SqlDataReader)sqlQuery12.execReader(text8);
											bool hasRows64 = sqlDataReader2.HasRows;
											if (hasRows64)
											{
												while (sqlDataReader2.Read())
												{
													text8 = string.Concat(new string[]
													{
														"Update chequesf Set  totalotrossindescuentos='",
														Conversions.ToDouble(sqlDataReader2[0]).ToString("N2"),
														"'  where folio = '",
														text30,
														"' and seriefolio = '",
														text51,
														"'"
													});
													sqlQuery.execQuery(text8);
												}
											}
										}
										catch (Exception ex33)
										{
										}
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
					this.progBar.Value = 80;
					try
					{
						foreach (object obj11 in ((IEnumerable)this.DataGridCheques.Rows))
						{
							DataGridViewRow dataGridViewRow5 = (DataGridViewRow)obj11;
							bool flag363 = Conversions.ToBoolean(Operators.AndObject(Operators.CompareObjectEqual(dataGridViewRow5.Cells["Modificar"].Value, true, false), Operators.CompareObjectGreater(dataGridViewRow5.Cells["Propina"].Value, 0, false)));
							if (flag363)
							{
								string text58 = Conversions.ToString(dataGridViewRow5.Cells["Folio Cuenta"].Value);
								string text59 = Conversions.ToString(dataGridViewRow5.Cells["Serie"].Value);
								bool flag364 = Operators.CompareString(text51, "Todas", false) == 0;
								if (flag364)
								{
									text8 = "Select propinafoliomovtocaja from chequesf where numcheque='" + text58.ToString() + "'";
									sqlDataReader2 = (SqlDataReader)sqlQuery.execReader(text8);
									bool hasRows65 = sqlDataReader2.HasRows;
									if (hasRows65)
									{
										while (sqlDataReader2.Read())
										{
											string text60 = Conversions.ToString(sqlDataReader2[0]);
											text8 = "update chequesf set propina=0 , propinafoliomovtocaja =0 where numcheque='" + text58.ToString() + "'";
											sqlQuery10.execQuery(text8);
										}
									}
									sqlDataReader2.Close();
								}
								bool flag365 = Operators.CompareString(text51, "Todas", false) != 0;
								if (flag365)
								{
									text8 = "Select propinafoliomovtocaja from chequesf where numcheque='" + text58.ToString() + "'";
									sqlDataReader2 = (SqlDataReader)sqlQuery.execReader(text8);
									bool hasRows66 = sqlDataReader2.HasRows;
									if (hasRows66)
									{
										while (sqlDataReader2.Read())
										{
											string text60 = Conversions.ToString(sqlDataReader2[0]);
											text8 = string.Concat(new string[]
											{
												"update chequesf set propina=0 , propinafoliomovtocaja =0 where numcheque='",
												text58.ToString(),
												"' and  seriefolio = '",
												text51,
												"'"
											});
											sqlQuery10.execQuery(text8);
										}
									}
									sqlDataReader2.Close();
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
					List<string> list3 = new List<string>();
					try
					{
						foreach (object obj12 in ((IEnumerable)this.DataGridCheques.Rows))
						{
							DataGridViewRow dataGridViewRow6 = (DataGridViewRow)obj12;
							bool flag366 = Operators.ConditionalCompareObjectEqual(dataGridViewRow6.Cells["Modificar"].Value, true, false);
							if (flag366)
							{
								text50 = Conversions.ToString(Operators.AddObject(text50, dataGridViewRow6.Cells["id_folio"].Value));
								text50 += ",";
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
					text50 = text50.Remove(checked(text50.Length - 1), 1);
					text8 = string.Concat(new string[] { "select distinct (idturno) from turnosf where apertura between '", text3, "' and '", text4, "' and cierre is not  null" });
					sqlDataReader2 = (SqlDataReader)sqlQuery.execReader(text8);
					bool hasRows67 = sqlDataReader2.HasRows;
					if (hasRows67)
					{
						while (sqlDataReader2.Read())
						{
							list3.Add(Conversions.ToString(sqlDataReader2[0]));
						}
						sqlDataReader2.Close();
					}
					text8 = string.Concat(new string[] { "Select count(*) from turnosf where apertura between '", text3, "' and '", text4, "' and cierre is not  null" });
					sqlDataReader2 = (SqlDataReader)sqlQuery.execReader(text8);
					bool hasRows68 = sqlDataReader2.HasRows;
					if (hasRows68)
					{
						sqlDataReader2.Read();
						int num13 = Conversions.ToInteger(sqlDataReader2[0]);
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
						foreach (string text61 in list3)
						{
							SqlQuery sqlQuery13 = new SqlQuery();
							bool checked4 = this.chkEliminaProp.Checked;
							if (checked4)
							{
								bool flag367 = Operators.CompareString(text51, "Todas", false) == 0;
								if (flag367)
								{
									text8 = "update chequesf set propina=0 , propinafoliomovtocaja =0 where idturno='" + text61 + "'";
									sqlQuery.execQuery(text8);
								}
								bool flag368 = Operators.CompareString(text51, "Todas", false) != 0;
								if (flag368)
								{
									text8 = string.Concat(new string[] { "update chequesf set propina=0 , propinafoliomovtocaja =0 where idturno='", text61, "' and seriefolio = '", text51, "'" });
									sqlQuery.execQuery(text8);
								}
							}
							else
							{
								text8 = "Select ISNULL(sum(propina),0) from Chequesf Where idturno = '" + text61 + "' And  propinafoliomovtocaja <> '0'";
								sqlDataReader2 = (SqlDataReader)sqlQuery.execReader(text8);
								sqlDataReader2.Read();
								num31 = Conversions.ToDouble(sqlDataReader2[0]);
								sqlDataReader2.Close();
							}
							bool checked5 = this.chkEliminaRet.Checked;
							if (checked5)
							{
							}
							bool flag369 = Operators.CompareString(text51, "Todas", false) == 0;
							if (flag369)
							{
								text8 = string.Concat(new string[]
								{
									"Select \r\n                            ISNULL(sum(efectivo),0),\r\n                            ISNULL(sum(tarjeta),0),\r\n                            ISNULL(sum(vales),0),\r\n                            ISNULL(sum(otros),0)\r\n                            from chequesf WHERE idempresa='",
									Tools.id_Empresa,
									"' and  idturno = '",
									text61,
									"'"
								});
								sqlDataReader2 = (SqlDataReader)sqlQuery.execReader(text8);
								sqlDataReader2.Read();
								double num42 = Conversions.ToDouble(Operators.SubtractObject(sqlDataReader2[0], num31));
								double num43 = Conversions.ToDouble(sqlDataReader2[1]);
								double num44 = Conversions.ToDouble(sqlDataReader2[2]);
								double num45 = Conversions.ToDouble(sqlDataReader2[3]);
								double num46 = num42;
								text8 = string.Concat(new string[]
								{
									"Update turnosf Set efectivo='",
									num46.ToString(),
									"',tarjeta='",
									num43.ToString(),
									"',vales='",
									num44.ToString(),
									"', credito='",
									num45.ToString(),
									"' Where idturno = '",
									text61,
									"'"
								});
								sqlQuery.execQuery(text8);
							}
							bool flag370 = Operators.CompareString(text51, "Todas", false) != 0;
							if (flag370)
							{
								text8 = string.Concat(new string[]
								{
									"Select \r\n                            ISNULL(sum(efectivo),0),\r\n                            ISNULL(sum(tarjeta),0),\r\n                            ISNULL(sum(vales),0),\r\n                            ISNULL(sum(otros),0)\r\n                            from chequesf WHERE idempresa='",
									Tools.id_Empresa,
									"' and  idturno = '",
									text61,
									"' and seriefolio = '",
									text51,
									"'"
								});
								sqlDataReader2 = (SqlDataReader)sqlQuery.execReader(text8);
								sqlDataReader2.Read();
								double num42 = Conversions.ToDouble(Operators.SubtractObject(sqlDataReader2[0], num31));
								double num43 = Conversions.ToDouble(sqlDataReader2[1]);
								double num44 = Conversions.ToDouble(sqlDataReader2[2]);
								double num45 = Conversions.ToDouble(sqlDataReader2[3]);
								double num46 = num42;
								text8 = string.Concat(new string[]
								{
									"Update turnosf Set efectivo='",
									num46.ToString(),
									"',tarjeta='",
									num43.ToString(),
									"',vales='",
									num44.ToString(),
									"', credito='",
									num45.ToString(),
									"' Where idturno = '",
									text61,
									"'"
								});
								sqlQuery.execQuery(text8);
							}
							try
							{
							}
							catch (Exception ex35)
							{
							}
							bool checked6 = this.CheckBoxfondocaja.Checked;
							if (checked6)
							{
								text8 = "update turnosf set fondo=0 Where idturno = '" + text61 + "'";
								sqlQuery.execQuery(text8);
							}
							this.progBar.Value = 90;
							text8 = "update turnosf set procesadoweb=1 Where idturno = '" + text61 + "'";
							sqlQuery.execQuery(text8);
						}
					}
					finally
					{
						List<string>.Enumerator enumerator11 = default(List<string>.Enumerator);
						((IDisposable)enumerator11).Dispose();
					}
					string text62 = DateAndTime.Now.ToString(Tools.strFormatoFechaLargo);
					string text63 = this.txtCuentasModificar.Text;
					string text64 = this.txtCuentasTotal.Text;
					double num47 = Conversions.ToDouble(this.txtImpAnterior.Text);
					double num48 = Conversions.ToDouble(this.txtImpNuevo.Text);
					double num49 = Conversions.ToDouble(this.txtEfectivoAnt.Text);
					double num50 = Conversions.ToDouble(this.txtEfectivoFiscal.Text);
					double num51 = Conversions.ToDouble(this.txtVentaTarjeta.Text);
					double num52 = Conversions.ToDouble(this.txtDifTarjeta.Text);
					double num53 = Conversions.ToDouble(this.txtVentasOtros.Text);
					double num54 = Conversions.ToDouble(this.txtdifotros.Text);
					double num55 = Conversions.ToDouble(this.txtVales.Text);
					double num56 = Conversions.ToDouble(this.txtdifvales.Text);
					double num57 = Conversions.ToDouble(this.txtTotalPropinas.Text);
					double num58 = Conversions.ToDouble(this.txtPropinasNuevo.Text);
					string text65 = MyProject.Forms.main.lblNombreUsuario.Text;
					string text66 = this.cmbxEmpresa.Text;
					text8 = "Select h from H";
					sqlDataReader2 = (SqlDataReader)sqlQuery_Conn.execReader_conn(text8);
					bool hasRows69 = sqlDataReader2.HasRows;
					if (hasRows69)
					{
						while (sqlDataReader2.Read())
						{
							bool flag371 = Operators.CompareString(Tools.Desencriptar(sqlDataReader2[0].ToString().Trim()), "1", false) == 0;
							if (flag371)
							{
								try
								{
									text8 = string.Concat(new string[]
									{
										"Insert into I ( a ,b ,c ,d ,e ,f ,g ,h ,i ,j , k , l , m, n , o , p , q , r , s , t , u , w , x )Values ( '",
										text62,
										"','",
										text3,
										"','",
										text4,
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
										"','",
										Tools.Encriptar(this.lblCOdigoUnicoCorte.Text.Trim()),
										"')"
									});
									sqlQuery_Conn.execQuery_conn(text8);
									this.InsertarCorteBitacora();
								}
								catch (Exception ex36)
								{
								}
							}
						}
						sqlDataReader2.Close();
					}
					text8 = "Delete from F";
					sqlQuery_Conn.execQuery_conn(text8);
					this.progBar.Value = 100;
					Interaction.MsgBox("Proceso Finalizado, los totales se actualizaron en el software para restaurante!", MsgBoxStyle.OkOnly, null);
					this.progBar.Value = 0;
					this.habilitaControles(true);
					this.Button1.Enabled = false;
					this.RecargarsDatos();
					bool flag372 = Conversions.ToDouble(this.txtCuentasModificar.Text) != 0.0;
					if (flag372)
					{
						this.Button1.Enabled = true;
					}
					else
					{
						this.Button1.Enabled = false;
					}
				}
			}
			bool flag373 = Operators.ConditionalCompareObjectEqual(obj4, MsgBoxResult.No, false);
			if (flag373)
			{
			}
			this.txtBuscarProducto.Text = "";
		}

		// Token: 0x06001146 RID: 4422 RVA: 0x0000AD7F File Offset: 0x0000917F
		private void Button2_Click(object sender, EventArgs e)
		{
			this.MostrarProductosReemplaza();
		}

		// Token: 0x06001147 RID: 4423 RVA: 0x00167E34 File Offset: 0x00166234
		private void Button3_Click(object sender, EventArgs e)
		{
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			string text = "SELECT TOP 1 a from N";
			SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
			bool hasRows = sqlDataReader.HasRows;
			if (hasRows)
			{
				object obj = "SE ELIMINARAN LOS PRODUCTOS ALMACENADOS PARA SUSTITUIR, Deseas continuar?";
				object obj2 = 276;
				object obj3 = "ATENCIÓN!!!";
				object obj4 = Interaction.MsgBox(RuntimeHelpers.GetObjectValue(obj), (MsgBoxStyle)Conversions.ToInteger(obj2), RuntimeHelpers.GetObjectValue(obj3));
				bool flag = Operators.ConditionalCompareObjectEqual(obj4, MsgBoxResult.Yes, false);
				if (flag)
				{
					text = "DELETE FROM N";
					sqlQuery_Conn.execQuery_conn(text);
					this.dgvNotas.Rows.Clear();
					this.MostrarPRoductos();
					this.btnVistaPrevia.Enabled = false;
				}
			}
			else
			{
				Interaction.MsgBox("El listado se encuentra vacio!", MsgBoxStyle.OkOnly, null);
			}
			sqlDataReader.Close();
		}

		// Token: 0x06001148 RID: 4424 RVA: 0x0000AD89 File Offset: 0x00009189
		private void PictureBox10_Click(object sender, EventArgs e)
		{
			this.Panel1.Visible = false;
		}

		// Token: 0x06001149 RID: 4425 RVA: 0x0000AD99 File Offset: 0x00009199
		private void PictureBox9_Click(object sender, EventArgs e)
		{
			this.Panel1.Visible = true;
		}

		// Token: 0x0600114A RID: 4426 RVA: 0x000020A9 File Offset: 0x000004A9
		private void PictureBox3_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x0600114B RID: 4427 RVA: 0x000020A9 File Offset: 0x000004A9
		private void PictureBox3_DoubleClick(object sender, EventArgs e)
		{
		}

		// Token: 0x0600114C RID: 4428 RVA: 0x0000ADA9 File Offset: 0x000091A9
		private void BtnHorario_Click(object sender, EventArgs e)
		{
			this.BtnHorario.Enabled = false;
			this.dateHoraIni.Enabled = true;
			this.dateHoraFin.Enabled = true;
		}

		// Token: 0x0600114D RID: 4429 RVA: 0x00167F08 File Offset: 0x00166308
		private void Button4_Click(object sender, EventArgs e)
		{
			int num = 0;
			try
			{
				foreach (object obj in ((IEnumerable)this.dgvNotas.Rows))
				{
					DataGridViewRow dataGridViewRow = (DataGridViewRow)obj;
					bool flag = Operators.CompareString(Conversions.ToString(dataGridViewRow.Cells["Descripcion"].Value).ToLower(), this.txtBuscarProducto.Text.ToLower(), false) == 0;
					if (flag)
					{
						dataGridViewRow.Selected = true;
						num = dataGridViewRow.Index;
						break;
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
			this.dgvNotas.Rows[num].Selected = true;
			this.dgvNotas.CurrentCell = this.dgvNotas.Rows[num].Cells[0];
		}

		// Token: 0x0600114E RID: 4430 RVA: 0x0000ADD3 File Offset: 0x000091D3
		private void PictureBox12_Click(object sender, EventArgs e)
		{
			this.PanelVerProductos.Visible = false;
		}

		// Token: 0x0600114F RID: 4431 RVA: 0x0000ADE3 File Offset: 0x000091E3
		private void Button5_Click(object sender, EventArgs e)
		{
			this.PanelVerProductos.Visible = true;
			this.VerProductos();
		}

		// Token: 0x06001150 RID: 4432 RVA: 0x00167FFC File Offset: 0x001663FC
		public void VerProductos()
		{
			SqlQuery sqlQuery = new SqlQuery();
			this.iniciaGridVerProductos();
			string text = "select a.idproducto ,b.descripcion, a.precio , a.preciosinimpuestos , a.impuesto1 ,a.bloqueado from productosdetalle A \r\n                    Inner join productos B on b.idproducto = a.idproducto order by a.idproducto asc";
			SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery.execReader(text);
			bool hasRows = sqlDataReader.HasRows;
			if (hasRows)
			{
				while (sqlDataReader.Read())
				{
					string text2 = Conversions.ToString(sqlDataReader[0]);
					string text3 = Conversions.ToString(sqlDataReader[1]);
					double num = Conversions.ToDouble(sqlDataReader[2]);
					double num2 = Conversions.ToDouble(sqlDataReader[3]);
					string text4 = Conversions.ToString(sqlDataReader[4]);
					string text5 = Conversions.ToString(sqlDataReader[5]);
					bool flag = Operators.ConditionalCompareObjectEqual(sqlDataReader[5], false, false);
					if (flag)
					{
					}
					this.dgvVerProductos.Rows.Add(new object[]
					{
						text2,
						text3,
						num.ToString("N2"),
						num2.ToString("N2"),
						text4
					});
				}
			}
			this.dgvVerProductos.RowsDefaultCellStyle.ForeColor = Color.Black;
			this.dgvVerProductos.DefaultCellStyle.BackColor = Color.White;
			sqlDataReader.Close();
			this.dgvVerProductos.ClearSelection();
		}

		// Token: 0x06001151 RID: 4433 RVA: 0x00168150 File Offset: 0x00166550
		private void iniciaGridVerProductos()
		{
			this.DoubleBufferedASD(this.dgvVerProductos, true);
			this.dgvVerProductos.Rows.Clear();
			this.dgvVerProductos.ColumnCount = 5;
			this.dgvVerProductos.Columns[0].Name = "id_Producto";
			this.dgvVerProductos.Columns[0].Visible = false;
			this.dgvVerProductos.Columns[0].Width = 60;
			this.dgvVerProductos.Columns[1].Name = "Descripcion";
			this.dgvVerProductos.Columns[1].Width = 270;
			this.dgvVerProductos.Columns[2].Name = "Precio";
			this.dgvVerProductos.Columns[2].Width = 80;
			this.dgvVerProductos.Columns[3].Name = "Precio S/IVA";
			this.dgvVerProductos.Columns[3].Width = 80;
			this.dgvVerProductos.Columns[4].Name = "Impuesto";
			this.dgvVerProductos.Columns[4].Width = 80;
			this.dgvVerProductos.RowsDefaultCellStyle.ForeColor = Color.Black;
			this.dgvVerProductos.DefaultCellStyle.BackColor = Color.White;
		}

		// Token: 0x06001152 RID: 4434 RVA: 0x001682DC File Offset: 0x001666DC
		public void VerProductosBuscar()
		{
			SqlQuery sqlQuery = new SqlQuery();
			string text = "select a.idproducto ,b.descripcion, a.precio , a.preciosinimpuestos , a.impuesto1 from productosdetalle A \r\n                    Inner join productos B on b.idproducto = a.idproducto where b.Descripcion Like '%" + this.TextBox1.Text + "%' order by a.idproducto asc";
			SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery.execReader(text);
			bool hasRows = sqlDataReader.HasRows;
			if (hasRows)
			{
				while (sqlDataReader.Read())
				{
					string text2 = Conversions.ToString(sqlDataReader[0]);
					string text3 = Conversions.ToString(sqlDataReader[1]);
					double num = Conversions.ToDouble(sqlDataReader[2]);
					double num2 = Conversions.ToDouble(sqlDataReader[3]);
					string text4 = Conversions.ToString(sqlDataReader[4]);
					this.dgvVerProductos.Rows.Add(new object[]
					{
						text2,
						text3,
						num.ToString("N2"),
						num2.ToString("N2"),
						text4
					});
				}
			}
			sqlDataReader.Close();
			this.dgvVerProductos.ClearSelection();
		}

		// Token: 0x06001153 RID: 4435 RVA: 0x0000ADFA File Offset: 0x000091FA
		private void TextBox1_TextChanged(object sender, EventArgs e)
		{
			this.iniciaGridVerProductos();
			this.VerProductosBuscar();
		}

		// Token: 0x06001154 RID: 4436 RVA: 0x000020A9 File Offset: 0x000004A9
		private void dgvVerProductos_CellContentClick(object sender, DataGridViewCellEventArgs e)
		{
		}

		// Token: 0x06001155 RID: 4437 RVA: 0x0000AE0B File Offset: 0x0000920B
		private void txtBuscarProducto_Click(object sender, EventArgs e)
		{
			this.txtBuscarProducto.SelectAll();
		}

		// Token: 0x06001156 RID: 4438 RVA: 0x0000AE1A File Offset: 0x0000921A
		private void TextBox1_Click(object sender, EventArgs e)
		{
			this.TextBox1.SelectAll();
		}

		// Token: 0x06001157 RID: 4439 RVA: 0x001683DC File Offset: 0x001667DC
		private void btnCancelar_Click(object sender, EventArgs e)
		{
			SqlQuery sqlQuery = new SqlQuery();
			string text = Conversions.ToDate(this.dateFechaIni.Text + " " + this.dateHoraIni.Text).ToString(Tools.strFormatoFechaLargo);
			string text2 = Conversions.ToDate(this.dateFechaFin.Text + " " + this.dateHoraFin.Text).ToString(Tools.strFormatoFechaLargo);
			bool flag = Operators.CompareString(this.lblTipoArchivo.Text, "ARCHIVO REAL", false) == 0;
			if (flag)
			{
				base.Close();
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

		// Token: 0x06001158 RID: 4440 RVA: 0x000020A9 File Offset: 0x000004A9
		private void PictureBox11_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06001159 RID: 4441 RVA: 0x00168590 File Offset: 0x00166990
		private void Button6_Click(object sender, EventArgs e)
		{
			this.txtVales.Visible = true;
			this.txtVentasOtros.Visible = true;
			this.txtVentaTarjeta.Visible = true;
			this.txtventasinfacturar.Visible = true;
			this.lblventaenotros.Visible = true;
			this.lblVentaentarjeta.Visible = true;
			this.lblventaenVales.Visible = true;
			this.lblventasinfacturar.Visible = true;
			this.txtdifotros.Visible = true;
			this.txtDifTarjeta.Visible = true;
			this.txtdifvales.Visible = true;
			this.lbldifotros.Visible = true;
			this.lbldifTarjeta.Visible = true;
			this.lbldifvales.Visible = true;
		}

		// Token: 0x0600115A RID: 4442 RVA: 0x00168654 File Offset: 0x00166A54
		private void Button6_DoubleClick(object sender, EventArgs e)
		{
			this.txtVales.Visible = false;
			this.txtVentasOtros.Visible = false;
			this.txtVentaTarjeta.Visible = false;
			this.txtventasinfacturar.Visible = false;
			this.lblventaenotros.Visible = false;
			this.lblVentaentarjeta.Visible = false;
			this.lblventaenVales.Visible = false;
			this.lblventasinfacturar.Visible = false;
			this.txtdifotros.Visible = false;
			this.txtDifTarjeta.Visible = false;
			this.txtdifvales.Visible = false;
			this.lbldifotros.Visible = false;
			this.lbldifTarjeta.Visible = false;
			this.lbldifvales.Visible = false;
		}

		// Token: 0x0600115B RID: 4443 RVA: 0x0000AE29 File Offset: 0x00009229
		private void btnCorteZ_Click(object sender, EventArgs e)
		{
			this.Panelvercortes.Visible = true;
		}

		// Token: 0x0600115C RID: 4444 RVA: 0x00168718 File Offset: 0x00166B18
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

		// Token: 0x0600115D RID: 4445 RVA: 0x00168AD8 File Offset: 0x00166ED8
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

		// Token: 0x0600115E RID: 4446 RVA: 0x000020A9 File Offset: 0x000004A9
		private void PictureBox11_Click_1(object sender, EventArgs e)
		{
		}

		// Token: 0x0600115F RID: 4447 RVA: 0x000020A9 File Offset: 0x000004A9
		private void dgvVerProductos_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
		{
		}

		// Token: 0x06001160 RID: 4448 RVA: 0x00168B30 File Offset: 0x00166F30
		private void dgvVerProductos_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
		{
			int rowIndex = e.RowIndex;
			this.txtBuscarProducto.Text = Conversions.ToString(this.dgvVerProductos.Rows[rowIndex].Cells["Descripcion"].Value);
			this.PanelVerProductos.Visible = false;
			this.dgvNotas.Enabled = true;
			try
			{
				foreach (object obj in ((IEnumerable)this.dgvNotas.Rows))
				{
					DataGridViewRow dataGridViewRow = (DataGridViewRow)obj;
					bool flag = Operators.ConditionalCompareObjectGreater(dataGridViewRow.Cells["Precio a sustituir"].Value, "0", false);
					if (flag)
					{
						dataGridViewRow.DefaultCellStyle.BackColor = Color.Red;
						dataGridViewRow.DefaultCellStyle.Font = new Font("Microsoft Sans Serif", 8f, FontStyle.Bold);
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
			this.btnVistaPrevia.Enabled = false;
			this.Button4.PerformClick();
		}

		// Token: 0x06001161 RID: 4449 RVA: 0x0000ADFA File Offset: 0x000091FA
		private void TextBox1_TextChanged_1(object sender, EventArgs e)
		{
			this.iniciaGridVerProductos();
			this.VerProductosBuscar();
		}

		// Token: 0x06001162 RID: 4450 RVA: 0x0000AE39 File Offset: 0x00009239
		private void PictureBox12_Click_1(object sender, EventArgs e)
		{
			this.PanelVerProductos.Visible = false;
			this.TextBox1.Clear();
		}

		// Token: 0x06001163 RID: 4451 RVA: 0x0000AD6F File Offset: 0x0000916F
		private void PictureBox23_Click(object sender, EventArgs e)
		{
			this.Panelvercortes.Visible = false;
		}

		// Token: 0x06001164 RID: 4452 RVA: 0x00168C60 File Offset: 0x00167060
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

		// Token: 0x06001165 RID: 4453 RVA: 0x00169570 File Offset: 0x00167970
		private void dgvNotas_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
		{
			bool flag = e.Control is TextBox;
			if (flag)
			{
				TextBox textBox = e.Control as TextBox;
				textBox.KeyPress -= this.tb_KeyPress;
				bool flag2 = this.dgvNotas.CurrentCell.ColumnIndex == 6;
				if (flag2)
				{
					textBox.KeyPress += this.tb_KeyPress;
				}
			}
			this.LimpiarGrids();
		}

		// Token: 0x06001166 RID: 4454 RVA: 0x001695E4 File Offset: 0x001679E4
		private void dgvNotas_CellEndEdit(object sender, DataGridViewCellEventArgs e)
		{
			this.LimpiarGrids();
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			SqlQuery sqlQuery = new SqlQuery();
			int rowIndex = e.RowIndex;
			bool flag = e.RowIndex >= 0 && e.ColumnIndex == 6;
			if (flag)
			{
				bool flag2 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.CompareObjectNotEqual(this.dgvNotas.Rows[rowIndex].Cells["ID Producto."].Value, "", false), Operators.CompareObjectNotEqual(this.dgvNotas.Rows[rowIndex].Cells["ID Producto"].Value, "", false)), Operators.CompareObjectGreaterEqual(this.dgvNotas.Rows[rowIndex].Cells["Cantidad"].Value, 0, false)));
				if (flag2)
				{
					string text = Conversions.ToString(this.dgvNotas.Rows[rowIndex].Cells["ID Producto"].Value);
					string text2 = Conversions.ToString(this.dgvNotas.Rows[rowIndex].Cells["ID Producto."].Value);
					string text3 = Conversions.ToString(this.dgvNotas.Rows[rowIndex].Cells["Cantidad"].Value);
					string text4 = string.Concat(new string[]
					{
						"UPDATE N set c = '",
						Tools.Encriptar(text3.ToString()).Trim(),
						"' WHERE a = '",
						Tools.Encriptar(text).ToString().Trim(),
						"' and b = '",
						Tools.Encriptar(text2).ToString().Trim(),
						"'"
					});
					sqlQuery_Conn.execQuery_conn(text4);
				}
			}
		}

		// Token: 0x06001167 RID: 4455 RVA: 0x001697D4 File Offset: 0x00167BD4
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

		// Token: 0x040007DA RID: 2010
		private string idprodmodificar;

		// Token: 0x040007DB RID: 2011
		private string Preciomodificar;

		// Token: 0x040007DC RID: 2012
		private double dblGrantotal;

		// Token: 0x040007DD RID: 2013
		private double dblPrecioProdSustituir;

		// Token: 0x040007DE RID: 2014
		private double dblPrecioPodAnterior;

		// Token: 0x040007DF RID: 2015
		private string idnoteprueba;

		// Token: 0x040007E0 RID: 2016
		private string cantidadprodpelon;

		// Token: 0x040007E1 RID: 2017
		private string Contadrprodrepetidos;

		// Token: 0x040007E2 RID: 2018
		private string DifPorcentajeSin;
	}
}







