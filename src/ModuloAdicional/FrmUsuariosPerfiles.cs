using System;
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
	// Token: 0x02000028 RID: 40
	[DesignerGenerated]
	public partial class FrmUsuariosPerfiles : Form
	{
		// Token: 0x060012C2 RID: 4802 RVA: 0x0000B638 File Offset: 0x00009A38
		public FrmUsuariosPerfiles()
		{
			base.Load += this.FrmUsuariosPerfiles_Load;
			this.InitializeComponent();
			Theme.Apply(this);
		}

		// Token: 0x170007CD RID: 1997
		// (get) Token: 0x060012C5 RID: 4805 RVA: 0x0000B658 File Offset: 0x00009A58
		// (set) Token: 0x060012C6 RID: 4806 RVA: 0x0000B662 File Offset: 0x00009A62
		private Panel _Panel1;
		internal virtual Panel Panel1
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170007CE RID: 1998
		// (get) Token: 0x060012C7 RID: 4807 RVA: 0x0000B66B File Offset: 0x00009A6B
		// (set) Token: 0x060012C8 RID: 4808 RVA: 0x00179B6C File Offset: 0x00177F6C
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

		// Token: 0x170007CF RID: 1999
		// (get) Token: 0x060012C9 RID: 4809 RVA: 0x0000B675 File Offset: 0x00009A75
		// (set) Token: 0x060012CA RID: 4810 RVA: 0x00179BB0 File Offset: 0x00177FB0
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

		// Token: 0x170007D0 RID: 2000
		// (get) Token: 0x060012CB RID: 4811 RVA: 0x0000B67F File Offset: 0x00009A7F
		// (set) Token: 0x060012CC RID: 4812 RVA: 0x00179BF4 File Offset: 0x00177FF4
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

		// Token: 0x170007D1 RID: 2001
		// (get) Token: 0x060012CD RID: 4813 RVA: 0x0000B689 File Offset: 0x00009A89
		// (set) Token: 0x060012CE RID: 4814 RVA: 0x0000B693 File Offset: 0x00009A93
		private Panel _PanelForms;
		internal virtual Panel PanelForms
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170007D2 RID: 2002
		// (get) Token: 0x060012CF RID: 4815 RVA: 0x0000B69C File Offset: 0x00009A9C
		// (set) Token: 0x060012D0 RID: 4816 RVA: 0x0000B6A6 File Offset: 0x00009AA6
		private Panel _PanelUsuarios;
		internal virtual Panel PanelUsuarios
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170007D3 RID: 2003
		// (get) Token: 0x060012D1 RID: 4817 RVA: 0x0000B6AF File Offset: 0x00009AAF
		// (set) Token: 0x060012D2 RID: 4818 RVA: 0x0000B6B9 File Offset: 0x00009AB9
		private Label _Label5;
		internal virtual Label Label5
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170007D4 RID: 2004
		// (get) Token: 0x060012D3 RID: 4819 RVA: 0x0000B6C2 File Offset: 0x00009AC2
		// (set) Token: 0x060012D4 RID: 4820 RVA: 0x0000B6CC File Offset: 0x00009ACC
		private TextBox _txtconfirmarcontrasena;
		internal virtual TextBox txtconfirmarcontrasena
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170007D5 RID: 2005
		// (get) Token: 0x060012D5 RID: 4821 RVA: 0x0000B6D5 File Offset: 0x00009AD5
		// (set) Token: 0x060012D6 RID: 4822 RVA: 0x0000B6DF File Offset: 0x00009ADF
		private Label _Label4;
		internal virtual Label Label4
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170007D6 RID: 2006
		// (get) Token: 0x060012D7 RID: 4823 RVA: 0x0000B6E8 File Offset: 0x00009AE8
		// (set) Token: 0x060012D8 RID: 4824 RVA: 0x0000B6F2 File Offset: 0x00009AF2
		private TextBox _txtContrasena;
		internal virtual TextBox txtContrasena
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170007D7 RID: 2007
		// (get) Token: 0x060012D9 RID: 4825 RVA: 0x0000B6FB File Offset: 0x00009AFB
		// (set) Token: 0x060012DA RID: 4826 RVA: 0x0000B705 File Offset: 0x00009B05
		private Label _Label3;
		internal virtual Label Label3
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170007D8 RID: 2008
		// (get) Token: 0x060012DB RID: 4827 RVA: 0x0000B70E File Offset: 0x00009B0E
		// (set) Token: 0x060012DC RID: 4828 RVA: 0x0000B718 File Offset: 0x00009B18
		private TextBox _txtLogin;
		internal virtual TextBox txtLogin
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170007D9 RID: 2009
		// (get) Token: 0x060012DD RID: 4829 RVA: 0x0000B721 File Offset: 0x00009B21
		// (set) Token: 0x060012DE RID: 4830 RVA: 0x0000B72B File Offset: 0x00009B2B
		private Label _Label2;
		internal virtual Label Label2
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170007DA RID: 2010
		// (get) Token: 0x060012DF RID: 4831 RVA: 0x0000B734 File Offset: 0x00009B34
		// (set) Token: 0x060012E0 RID: 4832 RVA: 0x0000B73E File Offset: 0x00009B3E
		private TextBox _txtNombreUsuario;
		internal virtual TextBox txtNombreUsuario
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170007DB RID: 2011
		// (get) Token: 0x060012E1 RID: 4833 RVA: 0x0000B747 File Offset: 0x00009B47
		// (set) Token: 0x060012E2 RID: 4834 RVA: 0x0000B751 File Offset: 0x00009B51
		private Label _Label1;
		internal virtual Label Label1
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170007DC RID: 2012
		// (get) Token: 0x060012E3 RID: 4835 RVA: 0x0000B75A File Offset: 0x00009B5A
		// (set) Token: 0x060012E4 RID: 4836 RVA: 0x0000B764 File Offset: 0x00009B64
		private Panel _Panel3;
		internal virtual Panel Panel3
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170007DD RID: 2013
		// (get) Token: 0x060012E5 RID: 4837 RVA: 0x0000B76D File Offset: 0x00009B6D
		// (set) Token: 0x060012E6 RID: 4838 RVA: 0x00179C38 File Offset: 0x00178038
		private Button _btnEliminar;
		internal virtual Button btnEliminar
		{
			[CompilerGenerated]
			get
			{
				return this._btnEliminar;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.btnEliminar_Click);
				Button button = this._btnEliminar;
				if (button != null)
				{
					button.Click -= eventHandler;
				}
				this._btnEliminar = value;
				button = this._btnEliminar;
				if (button != null)
				{
					button.Click += eventHandler;
				}
			}
		}

		// Token: 0x170007DE RID: 2014
		// (get) Token: 0x060012E7 RID: 4839 RVA: 0x0000B777 File Offset: 0x00009B77
		// (set) Token: 0x060012E8 RID: 4840 RVA: 0x00179C7C File Offset: 0x0017807C
		private Button _btnEditar;
		internal virtual Button btnEditar
		{
			[CompilerGenerated]
			get
			{
				return this._btnEditar;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.btnEditar_Click);
				Button button = this._btnEditar;
				if (button != null)
				{
					button.Click -= eventHandler;
				}
				this._btnEditar = value;
				button = this._btnEditar;
				if (button != null)
				{
					button.Click += eventHandler;
				}
			}
		}

		// Token: 0x170007DF RID: 2015
		// (get) Token: 0x060012E9 RID: 4841 RVA: 0x0000B781 File Offset: 0x00009B81
		// (set) Token: 0x060012EA RID: 4842 RVA: 0x0000B78B File Offset: 0x00009B8B
		private Panel _Panel4;
		internal virtual Panel Panel4
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170007E0 RID: 2016
		// (get) Token: 0x060012EB RID: 4843 RVA: 0x0000B794 File Offset: 0x00009B94
		// (set) Token: 0x060012EC RID: 4844 RVA: 0x00179CC0 File Offset: 0x001780C0
		private Button _btnGuardarCambios;
		internal virtual Button btnGuardarCambios
		{
			[CompilerGenerated]
			get
			{
				return this._btnGuardarCambios;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.btnGuardarCambios_Click);
				Button button = this._btnGuardarCambios;
				if (button != null)
				{
					button.Click -= eventHandler;
				}
				this._btnGuardarCambios = value;
				button = this._btnGuardarCambios;
				if (button != null)
				{
					button.Click += eventHandler;
				}
			}
		}

		// Token: 0x170007E1 RID: 2017
		// (get) Token: 0x060012ED RID: 4845 RVA: 0x0000B79E File Offset: 0x00009B9E
		// (set) Token: 0x060012EE RID: 4846 RVA: 0x00179D04 File Offset: 0x00178104
		private Button _btnGuardar;
		internal virtual Button btnGuardar
		{
			[CompilerGenerated]
			get
			{
				return this._btnGuardar;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.btnGuardar_Click);
				Button button = this._btnGuardar;
				if (button != null)
				{
					button.Click -= eventHandler;
				}
				this._btnGuardar = value;
				button = this._btnGuardar;
				if (button != null)
				{
					button.Click += eventHandler;
				}
			}
		}

		// Token: 0x170007E2 RID: 2018
		// (get) Token: 0x060012EF RID: 4847 RVA: 0x0000B7A8 File Offset: 0x00009BA8
		// (set) Token: 0x060012F0 RID: 4848 RVA: 0x00179D48 File Offset: 0x00178148
		private Button _btnNuevo;
		internal virtual Button btnNuevo
		{
			[CompilerGenerated]
			get
			{
				return this._btnNuevo;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.btnNuevo_Click);
				Button button = this._btnNuevo;
				if (button != null)
				{
					button.Click -= eventHandler;
				}
				this._btnNuevo = value;
				button = this._btnNuevo;
				if (button != null)
				{
					button.Click += eventHandler;
				}
			}
		}

		// Token: 0x170007E3 RID: 2019
		// (get) Token: 0x060012F1 RID: 4849 RVA: 0x0000B7B2 File Offset: 0x00009BB2
		// (set) Token: 0x060012F2 RID: 4850 RVA: 0x0000B7BC File Offset: 0x00009BBC
		private Panel _Panel2;
		internal virtual Panel Panel2
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170007E4 RID: 2020
		// (get) Token: 0x060012F3 RID: 4851 RVA: 0x0000B7C5 File Offset: 0x00009BC5
		// (set) Token: 0x060012F4 RID: 4852 RVA: 0x00179D8C File Offset: 0x0017818C
		private DataGridView _dvgUsuarios;
		internal virtual DataGridView dvgUsuarios
		{
			[CompilerGenerated]
			get
			{
				return this._dvgUsuarios;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				DataGridViewCellEventHandler dataGridViewCellEventHandler = new DataGridViewCellEventHandler(this.dvgUsuarios_CellDoubleClick);
				DataGridViewCellEventHandler dataGridViewCellEventHandler2 = new DataGridViewCellEventHandler(this.dvgUsuarios_CellContentClick_1);
				DataGridView dataGridView = this._dvgUsuarios;
				if (dataGridView != null)
				{
					dataGridView.CellDoubleClick -= dataGridViewCellEventHandler;
					dataGridView.CellContentClick -= dataGridViewCellEventHandler2;
				}
				this._dvgUsuarios = value;
				dataGridView = this._dvgUsuarios;
				if (dataGridView != null)
				{
					dataGridView.CellDoubleClick += dataGridViewCellEventHandler;
					dataGridView.CellContentClick += dataGridViewCellEventHandler2;
				}
			}
		}

		// Token: 0x170007E5 RID: 2021
		// (get) Token: 0x060012F5 RID: 4853 RVA: 0x0000B7CF File Offset: 0x00009BCF
		// (set) Token: 0x060012F6 RID: 4854 RVA: 0x00179DEC File Offset: 0x001781EC
		private Panel _PanelPerfil;
		internal virtual Panel PanelPerfil
		{
			[CompilerGenerated]
			get
			{
				return this._PanelPerfil;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				PaintEventHandler paintEventHandler = new PaintEventHandler(this.PanelPerfil_Paint);
				Panel panel = this._PanelPerfil;
				if (panel != null)
				{
					panel.Paint -= paintEventHandler;
				}
				this._PanelPerfil = value;
				panel = this._PanelPerfil;
				if (panel != null)
				{
					panel.Paint += paintEventHandler;
				}
			}
		}

		// Token: 0x170007E6 RID: 2022
		// (get) Token: 0x060012F7 RID: 4855 RVA: 0x0000B7D9 File Offset: 0x00009BD9
		// (set) Token: 0x060012F8 RID: 4856 RVA: 0x0000B7E3 File Offset: 0x00009BE3
		private Panel _Panel5;
		internal virtual Panel Panel5
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170007E7 RID: 2023
		// (get) Token: 0x060012F9 RID: 4857 RVA: 0x0000B7EC File Offset: 0x00009BEC
		// (set) Token: 0x060012FA RID: 4858 RVA: 0x00179E30 File Offset: 0x00178230
		private DataGridView _dgvPerfiles;
		internal virtual DataGridView dgvPerfiles
		{
			[CompilerGenerated]
			get
			{
				return this._dgvPerfiles;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				DataGridViewCellEventHandler dataGridViewCellEventHandler = new DataGridViewCellEventHandler(this.dgvPerfiles_CellDoubleClick);
				DataGridView dataGridView = this._dgvPerfiles;
				if (dataGridView != null)
				{
					dataGridView.CellDoubleClick -= dataGridViewCellEventHandler;
				}
				this._dgvPerfiles = value;
				dataGridView = this._dgvPerfiles;
				if (dataGridView != null)
				{
					dataGridView.CellDoubleClick += dataGridViewCellEventHandler;
				}
			}
		}

		// Token: 0x170007E8 RID: 2024
		// (get) Token: 0x060012FB RID: 4859 RVA: 0x0000B7F6 File Offset: 0x00009BF6
		// (set) Token: 0x060012FC RID: 4860 RVA: 0x0000B800 File Offset: 0x00009C00
		private Label _Label6;
		internal virtual Label Label6
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170007E9 RID: 2025
		// (get) Token: 0x060012FD RID: 4861 RVA: 0x0000B809 File Offset: 0x00009C09
		// (set) Token: 0x060012FE RID: 4862 RVA: 0x0000B813 File Offset: 0x00009C13
		private TextBox _txtDescripcionPerfil;
		internal virtual TextBox txtDescripcionPerfil
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170007EA RID: 2026
		// (get) Token: 0x060012FF RID: 4863 RVA: 0x0000B81C File Offset: 0x00009C1C
		// (set) Token: 0x06001300 RID: 4864 RVA: 0x0000B826 File Offset: 0x00009C26
		private Panel _Panel6;
		internal virtual Panel Panel6
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170007EB RID: 2027
		// (get) Token: 0x06001301 RID: 4865 RVA: 0x0000B82F File Offset: 0x00009C2F
		// (set) Token: 0x06001302 RID: 4866 RVA: 0x00179E74 File Offset: 0x00178274
		private Button _btnEliminarPerfil;
		internal virtual Button btnEliminarPerfil
		{
			[CompilerGenerated]
			get
			{
				return this._btnEliminarPerfil;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.btnEliminarPerfil_Click);
				Button button = this._btnEliminarPerfil;
				if (button != null)
				{
					button.Click -= eventHandler;
				}
				this._btnEliminarPerfil = value;
				button = this._btnEliminarPerfil;
				if (button != null)
				{
					button.Click += eventHandler;
				}
			}
		}

		// Token: 0x170007EC RID: 2028
		// (get) Token: 0x06001303 RID: 4867 RVA: 0x0000B839 File Offset: 0x00009C39
		// (set) Token: 0x06001304 RID: 4868 RVA: 0x00179EB8 File Offset: 0x001782B8
		private Button _btnEditarPerfil;
		internal virtual Button btnEditarPerfil
		{
			[CompilerGenerated]
			get
			{
				return this._btnEditarPerfil;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.btnEditarPerfil_Click);
				Button button = this._btnEditarPerfil;
				if (button != null)
				{
					button.Click -= eventHandler;
				}
				this._btnEditarPerfil = value;
				button = this._btnEditarPerfil;
				if (button != null)
				{
					button.Click += eventHandler;
				}
			}
		}

		// Token: 0x170007ED RID: 2029
		// (get) Token: 0x06001305 RID: 4869 RVA: 0x0000B843 File Offset: 0x00009C43
		// (set) Token: 0x06001306 RID: 4870 RVA: 0x0000B84D File Offset: 0x00009C4D
		private Panel _Panel7;
		internal virtual Panel Panel7
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170007EE RID: 2030
		// (get) Token: 0x06001307 RID: 4871 RVA: 0x0000B856 File Offset: 0x00009C56
		// (set) Token: 0x06001308 RID: 4872 RVA: 0x00179EFC File Offset: 0x001782FC
		private Button _btnGuardarPerfil;
		internal virtual Button btnGuardarPerfil
		{
			[CompilerGenerated]
			get
			{
				return this._btnGuardarPerfil;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.btnGuardarPerfil_Click);
				Button button = this._btnGuardarPerfil;
				if (button != null)
				{
					button.Click -= eventHandler;
				}
				this._btnGuardarPerfil = value;
				button = this._btnGuardarPerfil;
				if (button != null)
				{
					button.Click += eventHandler;
				}
			}
		}

		// Token: 0x170007EF RID: 2031
		// (get) Token: 0x06001309 RID: 4873 RVA: 0x0000B860 File Offset: 0x00009C60
		// (set) Token: 0x0600130A RID: 4874 RVA: 0x00179F40 File Offset: 0x00178340
		private Button _btnNuevoPerfiles;
		internal virtual Button btnNuevoPerfiles
		{
			[CompilerGenerated]
			get
			{
				return this._btnNuevoPerfiles;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.btnNuevoPerfiles_Click);
				Button button = this._btnNuevoPerfiles;
				if (button != null)
				{
					button.Click -= eventHandler;
				}
				this._btnNuevoPerfiles = value;
				button = this._btnNuevoPerfiles;
				if (button != null)
				{
					button.Click += eventHandler;
				}
			}
		}

		// Token: 0x170007F0 RID: 2032
		// (get) Token: 0x0600130B RID: 4875 RVA: 0x0000B86A File Offset: 0x00009C6A
		// (set) Token: 0x0600130C RID: 4876 RVA: 0x0000B874 File Offset: 0x00009C74
		private CheckBox _CheckBoxBaseDeDatos;
		internal virtual CheckBox CheckBoxBaseDeDatos
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170007F1 RID: 2033
		// (get) Token: 0x0600130D RID: 4877 RVA: 0x0000B87D File Offset: 0x00009C7D
		// (set) Token: 0x0600130E RID: 4878 RVA: 0x00179F84 File Offset: 0x00178384
		private CheckBox _CheckBoxConfiguracion;
		internal virtual CheckBox CheckBoxConfiguracion
		{
			[CompilerGenerated]
			get
			{
				return this._CheckBoxConfiguracion;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.CheckBoxConfiguracion_CheckedChanged);
				CheckBox checkBox = this._CheckBoxConfiguracion;
				if (checkBox != null)
				{
					checkBox.CheckedChanged -= eventHandler;
				}
				this._CheckBoxConfiguracion = value;
				checkBox = this._CheckBoxConfiguracion;
				if (checkBox != null)
				{
					checkBox.CheckedChanged += eventHandler;
				}
			}
		}

		// Token: 0x170007F2 RID: 2034
		// (get) Token: 0x0600130F RID: 4879 RVA: 0x0000B887 File Offset: 0x00009C87
		// (set) Token: 0x06001310 RID: 4880 RVA: 0x0000B891 File Offset: 0x00009C91
		private CheckBox _CheckBoxBitacoraProcesos;
		internal virtual CheckBox CheckBoxBitacoraProcesos
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170007F3 RID: 2035
		// (get) Token: 0x06001311 RID: 4881 RVA: 0x0000B89A File Offset: 0x00009C9A
		// (set) Token: 0x06001312 RID: 4882 RVA: 0x0000B8A4 File Offset: 0x00009CA4
		private CheckBox _CheckBoxSOS;
		internal virtual CheckBox CheckBoxSOS
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170007F4 RID: 2036
		// (get) Token: 0x06001313 RID: 4883 RVA: 0x0000B8AD File Offset: 0x00009CAD
		// (set) Token: 0x06001314 RID: 4884 RVA: 0x0000B8B7 File Offset: 0x00009CB7
		private CheckBox _CheckBoxReportes;
		internal virtual CheckBox CheckBoxReportes
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170007F5 RID: 2037
		// (get) Token: 0x06001315 RID: 4885 RVA: 0x0000B8C0 File Offset: 0x00009CC0
		// (set) Token: 0x06001316 RID: 4886 RVA: 0x0000B8CA File Offset: 0x00009CCA
		private CheckBox _CheckBoxModificaTurnos;
		internal virtual CheckBox CheckBoxModificaTurnos
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170007F6 RID: 2038
		// (get) Token: 0x06001317 RID: 4887 RVA: 0x0000B8D3 File Offset: 0x00009CD3
		// (set) Token: 0x06001318 RID: 4888 RVA: 0x0000B8DD File Offset: 0x00009CDD
		private CheckBox _CheckBoxEliminarProductos;
		internal virtual CheckBox CheckBoxEliminarProductos
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170007F7 RID: 2039
		// (get) Token: 0x06001319 RID: 4889 RVA: 0x0000B8E6 File Offset: 0x00009CE6
		// (set) Token: 0x0600131A RID: 4890 RVA: 0x0000B8F0 File Offset: 0x00009CF0
		private CheckBox _CheckBoxEliminaFolios;
		internal virtual CheckBox CheckBoxEliminaFolios
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170007F8 RID: 2040
		// (get) Token: 0x0600131B RID: 4891 RVA: 0x0000B8F9 File Offset: 0x00009CF9
		// (set) Token: 0x0600131C RID: 4892 RVA: 0x0000B903 File Offset: 0x00009D03
		private CheckBox _CheckBoxModificaTicket;
		internal virtual CheckBox CheckBoxModificaTicket
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170007F9 RID: 2041
		// (get) Token: 0x0600131D RID: 4893 RVA: 0x0000B90C File Offset: 0x00009D0C
		// (set) Token: 0x0600131E RID: 4894 RVA: 0x0000B916 File Offset: 0x00009D16
		private Label _lblidperfil;
		internal virtual Label lblidperfil
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170007FA RID: 2042
		// (get) Token: 0x0600131F RID: 4895 RVA: 0x0000B91F File Offset: 0x00009D1F
		// (set) Token: 0x06001320 RID: 4896 RVA: 0x00179FC8 File Offset: 0x001783C8
		private Button _btnGuardarCambiosPerfiles;
		internal virtual Button btnGuardarCambiosPerfiles
		{
			[CompilerGenerated]
			get
			{
				return this._btnGuardarCambiosPerfiles;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.btnGuardarCambiosPerfiles_Click);
				Button button = this._btnGuardarCambiosPerfiles;
				if (button != null)
				{
					button.Click -= eventHandler;
				}
				this._btnGuardarCambiosPerfiles = value;
				button = this._btnGuardarCambiosPerfiles;
				if (button != null)
				{
					button.Click += eventHandler;
				}
			}
		}

		// Token: 0x170007FB RID: 2043
		// (get) Token: 0x06001321 RID: 4897 RVA: 0x0000B929 File Offset: 0x00009D29
		// (set) Token: 0x06001322 RID: 4898 RVA: 0x0000B933 File Offset: 0x00009D33
		private Label _lblIdPerfilUSuario;
		internal virtual Label lblIdPerfilUSuario
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170007FC RID: 2044
		// (get) Token: 0x06001323 RID: 4899 RVA: 0x0000B93C File Offset: 0x00009D3C
		// (set) Token: 0x06001324 RID: 4900 RVA: 0x0000B946 File Offset: 0x00009D46
		private Label _lblidloging;
		internal virtual Label lblidloging
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170007FD RID: 2045
		// (get) Token: 0x06001325 RID: 4901 RVA: 0x0000B94F File Offset: 0x00009D4F
		// (set) Token: 0x06001326 RID: 4902 RVA: 0x0000B959 File Offset: 0x00009D59
		private Label _idperfilperfil;
		internal virtual Label idperfilperfil
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170007FE RID: 2046
		// (get) Token: 0x06001327 RID: 4903 RVA: 0x0000B962 File Offset: 0x00009D62
		// (set) Token: 0x06001328 RID: 4904 RVA: 0x0017A00C File Offset: 0x0017840C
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

		// Token: 0x170007FF RID: 2047
		// (get) Token: 0x06001329 RID: 4905 RVA: 0x0000B96C File Offset: 0x00009D6C
		// (set) Token: 0x0600132A RID: 4906 RVA: 0x0000B976 File Offset: 0x00009D76
		private Label _lblCambiarContasena;
		internal virtual Label lblCambiarContasena
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000800 RID: 2048
		// (get) Token: 0x0600132B RID: 4907 RVA: 0x0000B97F File Offset: 0x00009D7F
		// (set) Token: 0x0600132C RID: 4908 RVA: 0x0017A050 File Offset: 0x00178450
		private PictureBox _btnCambiarContrasena;
		internal virtual PictureBox btnCambiarContrasena
		{
			[CompilerGenerated]
			get
			{
				return this._btnCambiarContrasena;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.btnCambiarContrasena_Click);
				PictureBox pictureBox = this._btnCambiarContrasena;
				if (pictureBox != null)
				{
					pictureBox.Click -= eventHandler;
				}
				this._btnCambiarContrasena = value;
				pictureBox = this._btnCambiarContrasena;
				if (pictureBox != null)
				{
					pictureBox.Click += eventHandler;
				}
			}
		}

		// Token: 0x17000801 RID: 2049
		// (get) Token: 0x0600132D RID: 4909 RVA: 0x0000B989 File Offset: 0x00009D89
		// (set) Token: 0x0600132E RID: 4910 RVA: 0x0000B993 File Offset: 0x00009D93
		private Panel _PanelPassword;
		internal virtual Panel PanelPassword
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000802 RID: 2050
		// (get) Token: 0x0600132F RID: 4911 RVA: 0x0000B99C File Offset: 0x00009D9C
		// (set) Token: 0x06001330 RID: 4912 RVA: 0x0000B9A6 File Offset: 0x00009DA6
		private Panel _Panel8;
		internal virtual Panel Panel8
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000803 RID: 2051
		// (get) Token: 0x06001331 RID: 4913 RVA: 0x0000B9AF File Offset: 0x00009DAF
		// (set) Token: 0x06001332 RID: 4914 RVA: 0x0017A094 File Offset: 0x00178494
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

		// Token: 0x17000804 RID: 2052
		// (get) Token: 0x06001333 RID: 4915 RVA: 0x0000B9B9 File Offset: 0x00009DB9
		// (set) Token: 0x06001334 RID: 4916 RVA: 0x0000B9C3 File Offset: 0x00009DC3
		private Label _Label9;
		internal virtual Label Label9
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000805 RID: 2053
		// (get) Token: 0x06001335 RID: 4917 RVA: 0x0000B9CC File Offset: 0x00009DCC
		// (set) Token: 0x06001336 RID: 4918 RVA: 0x0017A0D8 File Offset: 0x001784D8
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
				EventHandler eventHandler = new EventHandler(this.PictureBox2_Click);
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

		// Token: 0x17000806 RID: 2054
		// (get) Token: 0x06001337 RID: 4919 RVA: 0x0000B9D6 File Offset: 0x00009DD6
		// (set) Token: 0x06001338 RID: 4920 RVA: 0x0000B9E0 File Offset: 0x00009DE0
		private Label _Label7;
		internal virtual Label Label7
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000807 RID: 2055
		// (get) Token: 0x06001339 RID: 4921 RVA: 0x0000B9E9 File Offset: 0x00009DE9
		// (set) Token: 0x0600133A RID: 4922 RVA: 0x0000B9F3 File Offset: 0x00009DF3
		private Label _Label8;
		internal virtual Label Label8
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000808 RID: 2056
		// (get) Token: 0x0600133B RID: 4923 RVA: 0x0000B9FC File Offset: 0x00009DFC
		// (set) Token: 0x0600133C RID: 4924 RVA: 0x0017A11C File Offset: 0x0017851C
		private TextBox _txtCambiarContrasenaConfirmar;
		internal virtual TextBox txtCambiarContrasenaConfirmar
		{
			[CompilerGenerated]
			get
			{
				return this._txtCambiarContrasenaConfirmar;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.txtCambiarContrasenaConfirmar_TextChanged);
				EventHandler eventHandler2 = new EventHandler(this.txtCambiarContrasenaConfirmar_Click);
				TextBox textBox = this._txtCambiarContrasenaConfirmar;
				if (textBox != null)
				{
					textBox.TextChanged -= eventHandler;
					textBox.Click -= eventHandler2;
				}
				this._txtCambiarContrasenaConfirmar = value;
				textBox = this._txtCambiarContrasenaConfirmar;
				if (textBox != null)
				{
					textBox.TextChanged += eventHandler;
					textBox.Click += eventHandler2;
				}
			}
		}

		// Token: 0x17000809 RID: 2057
		// (get) Token: 0x0600133D RID: 4925 RVA: 0x0000BA06 File Offset: 0x00009E06
		// (set) Token: 0x0600133E RID: 4926 RVA: 0x0017A17C File Offset: 0x0017857C
		private TextBox _txtCambiarContrasena;
		internal virtual TextBox txtCambiarContrasena
		{
			[CompilerGenerated]
			get
			{
				return this._txtCambiarContrasena;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.txtCambiarContrasena_TextChanged);
				EventHandler eventHandler2 = new EventHandler(this.txtCambiarContrasena_Click);
				TextBox textBox = this._txtCambiarContrasena;
				if (textBox != null)
				{
					textBox.TextChanged -= eventHandler;
					textBox.Click -= eventHandler2;
				}
				this._txtCambiarContrasena = value;
				textBox = this._txtCambiarContrasena;
				if (textBox != null)
				{
					textBox.TextChanged += eventHandler;
					textBox.Click += eventHandler2;
				}
			}
		}

		// Token: 0x1700080A RID: 2058
		// (get) Token: 0x0600133F RID: 4927 RVA: 0x0000BA10 File Offset: 0x00009E10
		// (set) Token: 0x06001340 RID: 4928 RVA: 0x0000BA1A File Offset: 0x00009E1A
		private Label _lblnuevacontrasena;
		internal virtual Label lblnuevacontrasena
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700080B RID: 2059
		// (get) Token: 0x06001341 RID: 4929 RVA: 0x0000BA23 File Offset: 0x00009E23
		// (set) Token: 0x06001342 RID: 4930 RVA: 0x0000BA2D File Offset: 0x00009E2D
		private Label _lblcontrasena;
		internal virtual Label lblcontrasena
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700080C RID: 2060
		// (get) Token: 0x06001343 RID: 4931 RVA: 0x0000BA36 File Offset: 0x00009E36
		// (set) Token: 0x06001344 RID: 4932 RVA: 0x0000BA40 File Offset: 0x00009E40
		private Label _lblloging;
		internal virtual Label lblloging
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700080D RID: 2061
		// (get) Token: 0x06001345 RID: 4933 RVA: 0x0000BA49 File Offset: 0x00009E49
		// (set) Token: 0x06001346 RID: 4934 RVA: 0x0000BA53 File Offset: 0x00009E53
		private Label _lblNombreusuario;
		internal virtual Label lblNombreusuario
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700080E RID: 2062
		// (get) Token: 0x06001347 RID: 4935 RVA: 0x0000BA5C File Offset: 0x00009E5C
		// (set) Token: 0x06001348 RID: 4936 RVA: 0x0000BA66 File Offset: 0x00009E66
		private GroupBox _GroupBox1;
		internal virtual GroupBox GroupBox1
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700080F RID: 2063
		// (get) Token: 0x06001349 RID: 4937 RVA: 0x0000BA6F File Offset: 0x00009E6F
		// (set) Token: 0x0600134A RID: 4938 RVA: 0x0000BA79 File Offset: 0x00009E79
		private CheckBox _CheckBoxUsuariosPerfiles;
		internal virtual CheckBox CheckBoxUsuariosPerfiles
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000810 RID: 2064
		// (get) Token: 0x0600134B RID: 4939 RVA: 0x0000BA82 File Offset: 0x00009E82
		// (set) Token: 0x0600134C RID: 4940 RVA: 0x0000BA8C File Offset: 0x00009E8C
		private CheckBox _CheckBoxConexiondbo;
		internal virtual CheckBox CheckBoxConexiondbo
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000811 RID: 2065
		// (get) Token: 0x0600134D RID: 4941 RVA: 0x0000BA95 File Offset: 0x00009E95
		// (set) Token: 0x0600134E RID: 4942 RVA: 0x0000BA9F File Offset: 0x00009E9F
		private CheckBox _CheckBoxParametros;
		internal virtual CheckBox CheckBoxParametros
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000812 RID: 2066
		// (get) Token: 0x0600134F RID: 4943 RVA: 0x0000BAA8 File Offset: 0x00009EA8
		// (set) Token: 0x06001350 RID: 4944 RVA: 0x0000BAB2 File Offset: 0x00009EB2
		private CheckBox _CheckBoxActDesacAutoFactura;
		internal virtual CheckBox CheckBoxActDesacAutoFactura
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000813 RID: 2067
		// (get) Token: 0x06001351 RID: 4945 RVA: 0x0000BABB File Offset: 0x00009EBB
		// (set) Token: 0x06001352 RID: 4946 RVA: 0x0000BAC5 File Offset: 0x00009EC5
		private CheckBox _CheckBoxAsignarProducto;
		internal virtual CheckBox CheckBoxAsignarProducto
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000814 RID: 2068
		// (get) Token: 0x06001353 RID: 4947 RVA: 0x0000BACE File Offset: 0x00009ECE
		// (set) Token: 0x06001354 RID: 4948 RVA: 0x0017A1DC File Offset: 0x001785DC
		private CheckBox _CheckBoxLicencias;
		internal virtual CheckBox CheckBoxLicencias
		{
			[CompilerGenerated]
			get
			{
				return this._CheckBoxLicencias;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.CheckBoxLicencias_CheckedChanged);
				CheckBox checkBox = this._CheckBoxLicencias;
				if (checkBox != null)
				{
					checkBox.CheckedChanged -= eventHandler;
				}
				this._CheckBoxLicencias = value;
				checkBox = this._CheckBoxLicencias;
				if (checkBox != null)
				{
					checkBox.CheckedChanged += eventHandler;
				}
			}
		}

		// Token: 0x17000815 RID: 2069
		// (get) Token: 0x06001355 RID: 4949 RVA: 0x0000BAD8 File Offset: 0x00009ED8
		// (set) Token: 0x06001356 RID: 4950 RVA: 0x0000BAE2 File Offset: 0x00009EE2
		private CheckBox _CheckBoxEmail;
		internal virtual CheckBox CheckBoxEmail
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000816 RID: 2070
		// (get) Token: 0x06001357 RID: 4951 RVA: 0x0000BAEB File Offset: 0x00009EEB
		// (set) Token: 0x06001358 RID: 4952 RVA: 0x0000BAF5 File Offset: 0x00009EF5
		private CheckBox _CheckBoxEliminarReemplazar;
		internal virtual CheckBox CheckBoxEliminarReemplazar
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000817 RID: 2071
		// (get) Token: 0x06001359 RID: 4953 RVA: 0x0000BAFE File Offset: 0x00009EFE
		// (set) Token: 0x0600135A RID: 4954 RVA: 0x0000BB08 File Offset: 0x00009F08
		private CheckBox _CheckBoxSustituirProductos;
		internal virtual CheckBox CheckBoxSustituirProductos
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000818 RID: 2072
		// (get) Token: 0x0600135B RID: 4955 RVA: 0x0000BB11 File Offset: 0x00009F11
		// (set) Token: 0x0600135C RID: 4956 RVA: 0x0000BB1B File Offset: 0x00009F1B
		private CheckBox _CheckboxImprimirTickets;
		internal virtual CheckBox CheckboxImprimirTickets
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000819 RID: 2073
		// (get) Token: 0x0600135D RID: 4957 RVA: 0x0000BB24 File Offset: 0x00009F24
		// (set) Token: 0x0600135E RID: 4958 RVA: 0x0000BB2E File Offset: 0x00009F2E
		private CheckBox _CheckBoxEmpresaTickets;
		internal virtual CheckBox CheckBoxEmpresaTickets
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x0600135F RID: 4959 RVA: 0x0000BB37 File Offset: 0x00009F37
		private void BtnVolver_Click(object sender, EventArgs e)
		{
			base.Close();
			MyProject.Forms.main.PanelContenedorForms.Visible = false;
			MyProject.Forms.main.btnUsuariosyPerfiles.BackColor = SystemColors.InactiveCaption;
		}

		// Token: 0x06001360 RID: 4960 RVA: 0x00010F50 File Offset: 0x0000F350
		public void DoubleBufferedASD(DataGridView dgv, bool setting)
		{
			Type type = dgv.GetType();
			PropertyInfo property = type.GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic);
			property.SetValue(dgv, setting, null);
		}

		// Token: 0x06001361 RID: 4961 RVA: 0x0017A220 File Offset: 0x00178620
		public void MostrarReporteUsuarios()
		{
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			string text = Conversions.ToString(0);
			string text2 = "Select a.a,a.b,a.f,a.c,a.d,b.b from D A\r\n                    Inner join E b on b.u = a.f";
			SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text2);
			this.iniciaGridUsuarios();
			this.DoubleBufferedASD(this.dvgUsuarios, true);
			bool hasRows = sqlDataReader.HasRows;
			if (hasRows)
			{
				while (sqlDataReader.Read())
				{
					string text3 = Conversions.ToString(sqlDataReader[0]);
					text = Tools.Desencriptar(sqlDataReader[1].ToString().Trim());
					string text4 = Tools.Desencriptar(sqlDataReader[2].ToString().Trim());
					string text5 = Tools.Desencriptar(sqlDataReader[3].ToString().Trim());
					string text6 = Tools.Desencriptar(sqlDataReader[4].ToString().Trim());
					string text7 = Tools.Desencriptar(sqlDataReader[5].ToString().Trim());
					this.dvgUsuarios.Rows.Add(new object[] { text3, text, text4, text5, text6, text7 });
				}
				sqlDataReader.Close();
			}
		}

		// Token: 0x06001362 RID: 4962 RVA: 0x0017A34C File Offset: 0x0017874C
		private void iniciaGridUsuarios()
		{
			this.DoubleBufferedASD(this.dvgUsuarios, true);
			this.dvgUsuarios.Rows.Clear();
			this.dvgUsuarios.ColumnCount = 6;
			this.dvgUsuarios.Columns[0].Name = "ID";
			this.dvgUsuarios.Columns[0].Visible = false;
			this.dvgUsuarios.Columns[0].ReadOnly = true;
			this.dvgUsuarios.Columns[0].Width = 40;
			this.dvgUsuarios.Columns[1].Name = "Nombre";
			this.dvgUsuarios.Columns[1].Width = 100;
			this.dvgUsuarios.Columns[1].ReadOnly = true;
			this.dvgUsuarios.Columns[2].Name = "Perfil";
			this.dvgUsuarios.Columns[2].Width = 90;
			this.dvgUsuarios.Columns[2].ReadOnly = false;
			this.dvgUsuarios.Columns[2].Visible = false;
			this.dvgUsuarios.Columns[3].Name = "Login";
			this.dvgUsuarios.Columns[3].Visible = false;
			this.dvgUsuarios.Columns[3].Width = 95;
			this.dvgUsuarios.Columns[3].ReadOnly = true;
			this.dvgUsuarios.Columns[4].Name = "Password";
			this.dvgUsuarios.Columns[4].Visible = false;
			this.dvgUsuarios.Columns[4].Width = 95;
			this.dvgUsuarios.Columns[4].ReadOnly = true;
			this.dvgUsuarios.Columns[5].Name = "Perfil Asinado";
			this.dvgUsuarios.Columns[5].Visible = true;
			this.dvgUsuarios.Columns[5].Width = 95;
			this.dvgUsuarios.Columns[5].ReadOnly = true;
		}

		// Token: 0x06001363 RID: 4963 RVA: 0x0017A5CC File Offset: 0x001789CC
		private void Button1_Click(object sender, EventArgs e)
		{
			this.iniciaGridUsuarios();
			this.MostrarReporteUsuarios();
			this.dvgUsuarios.ClearSelection();
			this.PanelUsuarios.Visible = true;
			this.PanelPerfil.Visible = false;
			this.txtNombreUsuario.Enabled = false;
			this.txtLogin.Enabled = false;
			this.txtContrasena.Enabled = false;
			this.txtconfirmarcontrasena.Enabled = false;
			this.ComboBox1.Enabled = false;
			this.lblCambiarContasena.Visible = false;
			this.btnCambiarContrasena.Visible = false;
			this.btnEliminar.Enabled = false;
			this.btnGuardar.Enabled = false;
			this.btnEditar.Enabled = false;
			this.btnNuevo.Enabled = true;
			this.btnGuardarCambios.Visible = false;
			this.txtNombreUsuario.Text = "";
			this.txtLogin.Text = "";
			this.txtContrasena.Text = "";
			this.txtconfirmarcontrasena.Text = "";
			this.ComboBox1.Text = "";
			this.Button1.BackColor = SystemColors.InactiveCaption;
			this.Button2.BackColor = SystemColors.ActiveCaption;
		}

		// Token: 0x06001364 RID: 4964 RVA: 0x0000BB71 File Offset: 0x00009F71
		private void FrmUsuariosPerfiles_Load(object sender, EventArgs e)
		{
			this.PanelUsuarios.Visible = false;
			this.PanelPerfil.Visible = false;
			this.PanelPassword.Visible = false;
			this.Button1.PerformClick();
		}

		// Token: 0x06001365 RID: 4965 RVA: 0x000020A9 File Offset: 0x000004A9
		private void dvgUsuarios_CellContentClick(object sender, DataGridViewCellEventArgs e)
		{
		}

		// Token: 0x06001366 RID: 4966 RVA: 0x0017A724 File Offset: 0x00178B24
		private void dvgUsuarios_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
		{
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			int index = this.dvgUsuarios.CurrentRow.Index;
			this.txtNombreUsuario.Text = Conversions.ToString(this.dvgUsuarios.Rows[index].Cells[1].Value);
			this.txtLogin.Text = Conversions.ToString(this.dvgUsuarios.Rows[index].Cells[3].Value);
			this.txtContrasena.Text = Conversions.ToString(this.dvgUsuarios.Rows[index].Cells[4].Value);
			this.txtconfirmarcontrasena.Text = Conversions.ToString(this.dvgUsuarios.Rows[index].Cells[4].Value);
			this.lblidloging.Text = Conversions.ToString(this.dvgUsuarios.Rows[index].Cells[0].Value);
			this.lblIdPerfilUSuario.Text = Conversions.ToString(this.dvgUsuarios.Rows[index].Cells[2].Value);
			string text = "select a.f , b.b  from D A \r\n                    inner join E b on b.u = a.f where a.a = '" + this.lblidloging.Text + "'";
			SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
			bool hasRows = sqlDataReader.HasRows;
			if (hasRows)
			{
				while (sqlDataReader.Read())
				{
					string text2 = Conversions.ToString(sqlDataReader[1]);
					this.ComboBox1.Text = Tools.Desencriptar(sqlDataReader[1].ToString().Trim());
				}
			}
			sqlDataReader.Close();
			this.dvgUsuarios.ClearSelection();
			this.btnNuevo.Enabled = false;
			this.btnEditar.Enabled = true;
			this.btnEliminar.Enabled = true;
			this.btnCambiarContrasena.Visible = true;
			this.lblCambiarContasena.Visible = true;
		}

		// Token: 0x06001367 RID: 4967 RVA: 0x0017A944 File Offset: 0x00178D44
		private void btnNuevo_Click(object sender, EventArgs e)
		{
			this.txtNombreUsuario.Enabled = true;
			this.txtLogin.Enabled = true;
			this.txtContrasena.Enabled = true;
			this.txtconfirmarcontrasena.Enabled = true;
			this.ComboBox1.Enabled = true;
			this.btnGuardar.Enabled = true;
			this.btnGuardarCambios.Visible = false;
			this.btnNuevo.Enabled = false;
			this.lblCambiarContasena.Visible = false;
			this.btnCambiarContrasena.Visible = false;
			this.MostrarComboboxperfil();
		}

		// Token: 0x06001368 RID: 4968 RVA: 0x0017A9DC File Offset: 0x00178DDC
		public void MostrarComboboxperfil()
		{
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			string text = "select a , b from E";
			SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
			bool hasRows = sqlDataReader.HasRows;
			if (hasRows)
			{
				while (sqlDataReader.Read())
				{
					string text2 = Conversions.ToString(sqlDataReader[0]);
					string text3 = Tools.Desencriptar(sqlDataReader[1].ToString().Trim());
					this.ComboBox1.Items.Add(text3);
				}
			}
			sqlDataReader.Close();
		}

		// Token: 0x06001369 RID: 4969 RVA: 0x0017AA60 File Offset: 0x00178E60
		private void Button2_Click(object sender, EventArgs e)
		{
			this.PanelPerfil.Visible = true;
			this.PanelUsuarios.Visible = false;
			this.btnNuevoPerfiles.Enabled = true;
			this.btnGuardarCambiosPerfiles.Visible = false;
			this.btnEditarPerfil.Enabled = false;
			this.btnEliminarPerfil.Enabled = false;
			this.btnGuardarPerfil.Enabled = false;
			this.CheckBoxModificaTicket.Enabled = false;
			this.CheckBoxEliminaFolios.Enabled = false;
			this.CheckBoxEliminarProductos.Enabled = false;
			this.CheckBoxModificaTurnos.Enabled = false;
			this.CheckBoxReportes.Enabled = false;
			this.CheckBoxSOS.Enabled = false;
			this.CheckBoxBitacoraProcesos.Enabled = false;
			this.CheckBoxConfiguracion.Enabled = false;
			this.CheckBoxBaseDeDatos.Enabled = false;
			this.CheckBoxUsuariosPerfiles.Enabled = false;
			this.CheckBoxParametros.Enabled = false;
			this.CheckBoxConexiondbo.Enabled = false;
			this.CheckBoxActDesacAutoFactura.Enabled = false;
			this.CheckBoxAsignarProducto.Enabled = false;
			this.CheckBoxLicencias.Enabled = false;
			this.CheckBoxEmail.Enabled = false;
			this.CheckBoxSustituirProductos.Enabled = false;
			this.CheckBoxEliminarReemplazar.Enabled = false;
			this.CheckBoxEmpresaTickets.Enabled = false;
			this.CheckboxImprimirTickets.Enabled = false;
			this.txtDescripcionPerfil.Enabled = false;
			this.txtDescripcionPerfil.Text = "";
			this.Button2.BackColor = SystemColors.InactiveCaption;
			this.Button1.BackColor = SystemColors.ActiveCaption;
			this.iniciaGriPerfiles();
			this.MostrarPerfiles();
			this.dgvPerfiles.ClearSelection();
		}

		// Token: 0x0600136A RID: 4970 RVA: 0x0017AC28 File Offset: 0x00179028
		private void iniciaGriPerfiles()
		{
			this.DoubleBufferedASD(this.dgvPerfiles, true);
			this.dgvPerfiles.Rows.Clear();
			this.dgvPerfiles.ColumnCount = 22;
			this.dgvPerfiles.Columns[0].Name = "ID";
			this.dgvPerfiles.Columns[0].Visible = false;
			this.dgvPerfiles.Columns[0].ReadOnly = true;
			this.dgvPerfiles.Columns[0].Width = 40;
			this.dgvPerfiles.Columns[1].Name = "Descripcion";
			this.dgvPerfiles.Columns[1].Width = 195;
			this.dgvPerfiles.Columns[1].ReadOnly = true;
			this.dgvPerfiles.Columns[1].Visible = true;
			this.dgvPerfiles.Columns[2].Name = "ModificaTicket";
			this.dgvPerfiles.Columns[2].Width = 95;
			this.dgvPerfiles.Columns[2].ReadOnly = true;
			this.dgvPerfiles.Columns[2].Visible = false;
			this.dgvPerfiles.Columns[3].Name = "EliminaFolios";
			this.dgvPerfiles.Columns[3].Visible = false;
			this.dgvPerfiles.Columns[3].Width = 95;
			this.dgvPerfiles.Columns[3].ReadOnly = true;
			this.dgvPerfiles.Columns[4].Name = "EliminaProductos";
			this.dgvPerfiles.Columns[4].Visible = false;
			this.dgvPerfiles.Columns[4].Width = 95;
			this.dgvPerfiles.Columns[4].ReadOnly = true;
			this.dgvPerfiles.Columns[5].Name = "ModificaTurnos";
			this.dgvPerfiles.Columns[5].Visible = false;
			this.dgvPerfiles.Columns[5].Width = 95;
			this.dgvPerfiles.Columns[5].ReadOnly = true;
			this.dgvPerfiles.Columns[6].Name = "Reportes";
			this.dgvPerfiles.Columns[6].Visible = false;
			this.dgvPerfiles.Columns[6].Width = 95;
			this.dgvPerfiles.Columns[6].ReadOnly = true;
			this.dgvPerfiles.Columns[7].Name = "SOS";
			this.dgvPerfiles.Columns[7].Visible = false;
			this.dgvPerfiles.Columns[7].Width = 95;
			this.dgvPerfiles.Columns[7].ReadOnly = true;
			this.dgvPerfiles.Columns[8].Name = "BitacoraProcesos";
			this.dgvPerfiles.Columns[8].Visible = false;
			this.dgvPerfiles.Columns[8].Width = 95;
			this.dgvPerfiles.Columns[8].ReadOnly = true;
			this.dgvPerfiles.Columns[9].Name = "Configuracion";
			this.dgvPerfiles.Columns[9].Visible = false;
			this.dgvPerfiles.Columns[9].Width = 95;
			this.dgvPerfiles.Columns[9].ReadOnly = true;
			this.dgvPerfiles.Columns[10].Name = "BaseDeDatos";
			this.dgvPerfiles.Columns[10].Visible = false;
			this.dgvPerfiles.Columns[10].Width = 95;
			this.dgvPerfiles.Columns[10].ReadOnly = true;
			this.dgvPerfiles.Columns[11].Name = "Usuarioperfil";
			this.dgvPerfiles.Columns[11].Visible = false;
			this.dgvPerfiles.Columns[11].Width = 95;
			this.dgvPerfiles.Columns[11].ReadOnly = true;
			this.dgvPerfiles.Columns[12].Name = "Parametros";
			this.dgvPerfiles.Columns[12].Visible = false;
			this.dgvPerfiles.Columns[12].Width = 95;
			this.dgvPerfiles.Columns[12].ReadOnly = true;
			this.dgvPerfiles.Columns[13].Name = "Conexiondbo";
			this.dgvPerfiles.Columns[13].Visible = false;
			this.dgvPerfiles.Columns[13].Width = 95;
			this.dgvPerfiles.Columns[13].ReadOnly = true;
			this.dgvPerfiles.Columns[14].Name = "Autofactura";
			this.dgvPerfiles.Columns[14].Visible = false;
			this.dgvPerfiles.Columns[14].Width = 95;
			this.dgvPerfiles.Columns[14].ReadOnly = true;
			this.dgvPerfiles.Columns[15].Name = "Asignar Producto";
			this.dgvPerfiles.Columns[15].Visible = false;
			this.dgvPerfiles.Columns[15].Width = 95;
			this.dgvPerfiles.Columns[15].ReadOnly = true;
			this.dgvPerfiles.Columns[16].Name = "Licencias";
			this.dgvPerfiles.Columns[16].Visible = false;
			this.dgvPerfiles.Columns[16].Width = 95;
			this.dgvPerfiles.Columns[16].ReadOnly = true;
			this.dgvPerfiles.Columns[17].Name = "Email";
			this.dgvPerfiles.Columns[17].Visible = false;
			this.dgvPerfiles.Columns[17].Width = 95;
			this.dgvPerfiles.Columns[17].ReadOnly = true;
			this.dgvPerfiles.Columns[18].Name = "SustituirProd";
			this.dgvPerfiles.Columns[18].Visible = false;
			this.dgvPerfiles.Columns[18].Width = 95;
			this.dgvPerfiles.Columns[18].ReadOnly = true;
			this.dgvPerfiles.Columns[19].Name = "EliminaReemplaza";
			this.dgvPerfiles.Columns[19].Visible = false;
			this.dgvPerfiles.Columns[19].Width = 95;
			this.dgvPerfiles.Columns[19].ReadOnly = true;
			this.dgvPerfiles.Columns[20].Name = "ImprimirTicket";
			this.dgvPerfiles.Columns[20].Visible = false;
			this.dgvPerfiles.Columns[20].Width = 95;
			this.dgvPerfiles.Columns[20].ReadOnly = true;
			this.dgvPerfiles.Columns[21].Name = "Empresa_Ticket";
			this.dgvPerfiles.Columns[21].Visible = false;
			this.dgvPerfiles.Columns[21].Width = 95;
			this.dgvPerfiles.Columns[21].ReadOnly = true;
		}

		// Token: 0x0600136B RID: 4971 RVA: 0x000020A9 File Offset: 0x000004A9
		private void PanelPerfil_Paint(object sender, PaintEventArgs e)
		{
		}

		// Token: 0x0600136C RID: 4972 RVA: 0x0017B548 File Offset: 0x00179948
		public void MostrarPerfiles()
		{
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			string text = Conversions.ToString(0);
			string text2 = "select a,b,c,d,e,f,g,h,i,j,k,l,m,n,o,p,q,r,s,t,w,x from E";
			SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text2);
			this.iniciaGridUsuarios();
			this.DoubleBufferedASD(this.dvgUsuarios, true);
			bool hasRows = sqlDataReader.HasRows;
			if (hasRows)
			{
				while (sqlDataReader.Read())
				{
					string text3 = Conversions.ToString(sqlDataReader[0]);
					text = Tools.Desencriptar(sqlDataReader[1].ToString().Trim());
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
					string text18 = Tools.Desencriptar(sqlDataReader[16].ToString().Trim());
					string text19 = Tools.Desencriptar(sqlDataReader[17].ToString().Trim());
					string text20 = Tools.Desencriptar(sqlDataReader[18].ToString().Trim());
					string text21 = Tools.Desencriptar(sqlDataReader[19].ToString().Trim());
					string text22 = Tools.Desencriptar(sqlDataReader[20].ToString().Trim());
					string text23 = Tools.Desencriptar(sqlDataReader[21].ToString().Trim());
					this.dgvPerfiles.Rows.Add(new object[]
					{
						text3, text, text4, text5, text6, text7, text8, text9, text10, text11,
						text12, text13, text14, text15, text16, text17, text18, text19, text20, text21,
						text22, text23
					});
				}
				sqlDataReader.Close();
			}
		}

		// Token: 0x0600136D RID: 4973 RVA: 0x0017B860 File Offset: 0x00179C60
		private void btnNuevoPerfiles_Click(object sender, EventArgs e)
		{
			this.btnNuevoPerfiles.Enabled = false;
			this.btnGuardarCambiosPerfiles.Visible = false;
			this.btnEditarPerfil.Enabled = false;
			this.btnEliminarPerfil.Enabled = false;
			this.btnGuardarPerfil.Enabled = true;
			this.CheckBoxModificaTicket.Enabled = true;
			this.CheckBoxEliminaFolios.Enabled = true;
			this.CheckBoxEliminarProductos.Enabled = true;
			this.CheckBoxModificaTurnos.Enabled = true;
			this.CheckBoxReportes.Enabled = true;
			this.CheckBoxSOS.Enabled = true;
			this.CheckBoxBitacoraProcesos.Enabled = true;
			this.CheckBoxConfiguracion.Enabled = true;
			this.CheckBoxBaseDeDatos.Enabled = true;
			this.CheckBoxSustituirProductos.Enabled = true;
			this.CheckBoxEliminarReemplazar.Enabled = true;
			this.CheckBoxUsuariosPerfiles.Enabled = true;
			this.CheckBoxParametros.Enabled = true;
			this.CheckBoxConexiondbo.Enabled = true;
			this.CheckBoxActDesacAutoFactura.Enabled = true;
			this.CheckBoxAsignarProducto.Enabled = true;
			this.CheckBoxLicencias.Enabled = true;
			this.CheckBoxEmail.Enabled = true;
			this.CheckboxImprimirTickets.Enabled = true;
			this.CheckBoxEmpresaTickets.Enabled = true;
			this.txtDescripcionPerfil.Enabled = true;
		}

		// Token: 0x0600136E RID: 4974 RVA: 0x0017B9C0 File Offset: 0x00179DC0
		private void btnGuardarPerfil_Click(object sender, EventArgs e)
		{
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			string text = "select b from E where b='" + Tools.Encriptar(this.txtDescripcionPerfil.Text.Trim()) + "'";
			SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
			bool hasRows = sqlDataReader.HasRows;
			if (hasRows)
			{
				while (sqlDataReader.Read())
				{
					this.valorvalidacion = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
				}
			}
			bool flag = Operators.CompareString(this.txtDescripcionPerfil.Text, "", false) == 0;
			if (flag)
			{
				Interaction.MsgBox("La descripción no puede quedar vacía. Ingresa al menos un carácter.", MsgBoxStyle.OkOnly, null);
			}
			else
			{
				bool flag2 = Operators.CompareString(this.valorvalidacion, this.txtDescripcionPerfil.Text, false) == 0;
				if (flag2)
				{
					Interaction.MsgBox("Ya existe un perfil con ese nombre. Verifica la información.", MsgBoxStyle.OkOnly, null);
				}
				else
				{
					bool @checked = this.CheckBoxModificaTicket.Checked;
					string text2;
					if (@checked)
					{
						text2 = Conversions.ToString(1);
					}
					else
					{
						text2 = Conversions.ToString(0);
					}
					bool checked2 = this.CheckBoxEliminaFolios.Checked;
					string text3;
					if (checked2)
					{
						text3 = Conversions.ToString(1);
					}
					else
					{
						text3 = Conversions.ToString(0);
					}
					bool checked3 = this.CheckBoxEliminarProductos.Checked;
					string text4;
					if (checked3)
					{
						text4 = Conversions.ToString(1);
					}
					else
					{
						text4 = Conversions.ToString(0);
					}
					bool checked4 = this.CheckBoxSustituirProductos.Checked;
					string text5;
					if (checked4)
					{
						text5 = Conversions.ToString(1);
					}
					else
					{
						text5 = Conversions.ToString(0);
					}
					bool checked5 = this.CheckBoxEliminarReemplazar.Checked;
					string text6;
					if (checked5)
					{
						text6 = Conversions.ToString(1);
					}
					else
					{
						text6 = Conversions.ToString(0);
					}
					bool checked6 = this.CheckBoxModificaTurnos.Checked;
					string text7;
					if (checked6)
					{
						text7 = Conversions.ToString(1);
					}
					else
					{
						text7 = Conversions.ToString(0);
					}
					bool checked7 = this.CheckBoxReportes.Checked;
					string text8;
					if (checked7)
					{
						text8 = Conversions.ToString(1);
					}
					else
					{
						text8 = Conversions.ToString(0);
					}
					bool checked8 = this.CheckBoxSOS.Checked;
					string text9;
					if (checked8)
					{
						text9 = Conversions.ToString(1);
					}
					else
					{
						text9 = Conversions.ToString(0);
					}
					bool checked9 = this.CheckBoxBitacoraProcesos.Checked;
					string text10;
					if (checked9)
					{
						text10 = Conversions.ToString(1);
					}
					else
					{
						text10 = Conversions.ToString(0);
					}
					bool checked10 = this.CheckBoxConfiguracion.Checked;
					string text11;
					if (checked10)
					{
						text11 = Conversions.ToString(1);
					}
					else
					{
						text11 = Conversions.ToString(0);
					}
					bool checked11 = this.CheckBoxBaseDeDatos.Checked;
					string text12;
					if (checked11)
					{
						text12 = Conversions.ToString(1);
					}
					else
					{
						text12 = Conversions.ToString(0);
					}
					bool checked12 = this.CheckBoxUsuariosPerfiles.Checked;
					string text13;
					if (checked12)
					{
						text13 = Conversions.ToString(1);
					}
					else
					{
						text13 = Conversions.ToString(0);
					}
					bool checked13 = this.CheckBoxParametros.Checked;
					string text14;
					if (checked13)
					{
						text14 = Conversions.ToString(1);
					}
					else
					{
						text14 = Conversions.ToString(0);
					}
					bool checked14 = this.CheckBoxConexiondbo.Checked;
					string text15;
					if (checked14)
					{
						text15 = Conversions.ToString(1);
					}
					else
					{
						text15 = Conversions.ToString(0);
					}
					bool checked15 = this.CheckBoxActDesacAutoFactura.Checked;
					string text16;
					if (checked15)
					{
						text16 = Conversions.ToString(1);
					}
					else
					{
						text16 = Conversions.ToString(0);
					}
					bool checked16 = this.CheckBoxAsignarProducto.Checked;
					string text17;
					if (checked16)
					{
						text17 = Conversions.ToString(1);
					}
					else
					{
						text17 = Conversions.ToString(0);
					}
					bool checked17 = this.CheckBoxLicencias.Checked;
					string text18;
					if (checked17)
					{
						text18 = Conversions.ToString(1);
					}
					else
					{
						text18 = Conversions.ToString(0);
					}
					bool checked18 = this.CheckBoxEmail.Checked;
					string text19;
					if (checked18)
					{
						text19 = Conversions.ToString(1);
					}
					else
					{
						text19 = Conversions.ToString(0);
					}
					bool checked19 = this.CheckboxImprimirTickets.Checked;
					string text20;
					if (checked19)
					{
						text20 = Conversions.ToString(1);
					}
					else
					{
						text20 = Conversions.ToString(0);
					}
					bool checked20 = this.CheckBoxEmpresaTickets.Checked;
					string text21;
					if (checked20)
					{
						text21 = Conversions.ToString(1);
					}
					else
					{
						text21 = Conversions.ToString(0);
					}
					string text22 = Tools.Encriptar(this.txtDescripcionPerfil.Text.Trim());
					text = "select top 1 a from E order by a desc";
					sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
					bool flag3 = sqlDataReader.Read();
					string text23;
					if (flag3)
					{
						text23 = Conversions.ToString(Operators.AddObject(sqlDataReader[0], 1));
					}
					else
					{
						text23 = "1";
					}
					sqlDataReader.Close();
					text = string.Concat(new string[]
					{
						"insert into E (b,c,d,e,f,g,h,i,j,k,l,m,n,o,p,q,r,s,t,u,w,x)\r\n                    VALUES ('",
						text22,
						"','",
						Tools.Encriptar(text2.ToString().Trim()),
						"','",
						Tools.Encriptar(text3.ToString().Trim()),
						"','",
						Tools.Encriptar(text4.ToString().Trim()),
						"','",
						Tools.Encriptar(text7.ToString().Trim()),
						"','",
						Tools.Encriptar(text8.ToString().Trim()),
						"','",
						Tools.Encriptar(text9.ToString().Trim()),
						"','",
						Tools.Encriptar(text10.ToString().Trim()),
						"','",
						Tools.Encriptar(text11.ToString().Trim()),
						"','",
						Tools.Encriptar(text12.ToString().Trim()),
						"','",
						Tools.Encriptar(text13.ToString().Trim()),
						"' ,'",
						Tools.Encriptar(text14.ToString().Trim()),
						"','",
						Tools.Encriptar(text15.ToString().Trim()),
						"','",
						Tools.Encriptar(text16.ToString().Trim()),
						"','",
						Tools.Encriptar(text17.ToString().Trim()),
						"','",
						Tools.Encriptar(text18.ToString().Trim()),
						"','",
						Tools.Encriptar(text19.ToString().Trim()),
						"','",
						Tools.Encriptar(text5.ToString().Trim()),
						"','",
						Tools.Encriptar(text6.ToString().Trim()),
						"' , '",
						Tools.Encriptar(text23.ToString().Trim()),
						"', '",
						Tools.Encriptar(text20.ToString().Trim()),
						"', '",
						Tools.Encriptar(text21.ToString().Trim()),
						"')"
					});
					sqlQuery_Conn.execQuery_conn(text);
					this.btnGuardarPerfil.Enabled = false;
					this.btnNuevoPerfiles.Enabled = true;
					this.txtDescripcionPerfil.Text = "";
					this.CheckBoxModificaTicket.Enabled = false;
					this.CheckBoxEliminaFolios.Enabled = false;
					this.CheckBoxEliminarProductos.Enabled = false;
					this.CheckBoxModificaTurnos.Enabled = false;
					this.CheckBoxReportes.Enabled = false;
					this.CheckBoxSOS.Enabled = false;
					this.CheckBoxBitacoraProcesos.Enabled = false;
					this.CheckBoxConfiguracion.Enabled = false;
					this.CheckBoxBaseDeDatos.Enabled = false;
					this.CheckBoxUsuariosPerfiles.Enabled = false;
					this.CheckBoxParametros.Enabled = false;
					this.CheckBoxConexiondbo.Enabled = false;
					this.CheckBoxActDesacAutoFactura.Enabled = false;
					this.CheckBoxAsignarProducto.Enabled = false;
					this.CheckBoxLicencias.Enabled = false;
					this.CheckBoxEmail.Enabled = false;
					this.CheckBoxSustituirProductos.Enabled = false;
					this.CheckBoxEmpresaTickets.Enabled = false;
					this.CheckboxImprimirTickets.Enabled = false;
					this.txtDescripcionPerfil.Enabled = false;
					this.iniciaGriPerfiles();
					this.MostrarPerfiles();
					this.dgvPerfiles.ClearSelection();
				}
			}
			sqlDataReader.Close();
		}

		// Token: 0x0600136F RID: 4975 RVA: 0x0017C1F4 File Offset: 0x0017A5F4
		private void dgvPerfiles_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
		{
			this.CheckBoxModificaTicket.Checked = false;
			this.CheckBoxEliminaFolios.Checked = false;
			this.CheckBoxEliminarProductos.Checked = false;
			this.CheckBoxModificaTurnos.Checked = false;
			this.CheckBoxReportes.Checked = false;
			this.CheckBoxSOS.Checked = false;
			this.CheckBoxBitacoraProcesos.Checked = false;
			this.CheckBoxConfiguracion.Checked = false;
			this.CheckBoxBaseDeDatos.Checked = false;
			this.CheckBoxUsuariosPerfiles.Enabled = false;
			this.CheckBoxParametros.Enabled = false;
			this.CheckBoxConexiondbo.Enabled = false;
			this.CheckBoxActDesacAutoFactura.Enabled = false;
			this.CheckBoxAsignarProducto.Enabled = false;
			this.CheckBoxLicencias.Enabled = false;
			this.CheckBoxEmail.Enabled = false;
			this.CheckBoxSustituirProductos.Enabled = false;
			this.CheckBoxEliminarReemplazar.Enabled = false;
			this.CheckBoxEmpresaTickets.Enabled = false;
			this.CheckboxImprimirTickets.Enabled = false;
			int index = this.dgvPerfiles.CurrentRow.Index;
			this.lblidperfil.Text = Conversions.ToString(this.dgvPerfiles.Rows[index].Cells[0].Value);
			this.txtDescripcionPerfil.Text = Conversions.ToString(this.dgvPerfiles.Rows[index].Cells[1].Value);
			bool flag = Operators.ConditionalCompareObjectEqual(this.dgvPerfiles.Rows[index].Cells[2].Value, 1, false);
			if (flag)
			{
				this.CheckBoxModificaTicket.Checked = true;
			}
			else
			{
				this.CheckBoxModificaTicket.Checked = false;
			}
			bool flag2 = Operators.ConditionalCompareObjectEqual(this.dgvPerfiles.Rows[index].Cells[3].Value, 1, false);
			if (flag2)
			{
				this.CheckBoxEliminaFolios.Checked = true;
			}
			else
			{
				this.CheckBoxEliminaFolios.Checked = false;
			}
			bool flag3 = Operators.ConditionalCompareObjectEqual(this.dgvPerfiles.Rows[index].Cells[4].Value, 1, false);
			if (flag3)
			{
				this.CheckBoxEliminarProductos.Checked = true;
			}
			else
			{
				this.CheckBoxEliminarProductos.Checked = false;
			}
			bool flag4 = Operators.ConditionalCompareObjectEqual(this.dgvPerfiles.Rows[index].Cells[5].Value, 1, false);
			if (flag4)
			{
				this.CheckBoxModificaTurnos.Checked = true;
			}
			else
			{
				this.CheckBoxModificaTurnos.Checked = false;
			}
			bool flag5 = Operators.ConditionalCompareObjectEqual(this.dgvPerfiles.Rows[index].Cells[6].Value, 1, false);
			if (flag5)
			{
				this.CheckBoxReportes.Checked = true;
			}
			else
			{
				this.CheckBoxReportes.Checked = false;
			}
			bool flag6 = Operators.ConditionalCompareObjectEqual(this.dgvPerfiles.Rows[index].Cells[7].Value, 1, false);
			if (flag6)
			{
				this.CheckBoxSOS.Checked = true;
			}
			else
			{
				this.CheckBoxSOS.Checked = false;
			}
			bool flag7 = Operators.ConditionalCompareObjectEqual(this.dgvPerfiles.Rows[index].Cells[8].Value, 1, false);
			if (flag7)
			{
				this.CheckBoxBitacoraProcesos.Checked = true;
			}
			else
			{
				this.CheckBoxBitacoraProcesos.Checked = false;
			}
			bool flag8 = Operators.ConditionalCompareObjectEqual(this.dgvPerfiles.Rows[index].Cells[9].Value, 1, false);
			if (flag8)
			{
				this.CheckBoxConfiguracion.Checked = true;
			}
			else
			{
				this.CheckBoxConfiguracion.Checked = false;
				this.GroupBox1.Enabled = false;
			}
			bool flag9 = Operators.ConditionalCompareObjectEqual(this.dgvPerfiles.Rows[index].Cells[10].Value, 1, false);
			if (flag9)
			{
				this.CheckBoxBaseDeDatos.Checked = true;
			}
			else
			{
				this.CheckBoxBaseDeDatos.Checked = false;
			}
			bool flag10 = Operators.ConditionalCompareObjectEqual(this.dgvPerfiles.Rows[index].Cells[11].Value, 1, false);
			if (flag10)
			{
				this.CheckBoxUsuariosPerfiles.Checked = true;
			}
			else
			{
				this.CheckBoxUsuariosPerfiles.Checked = false;
			}
			bool flag11 = Operators.ConditionalCompareObjectEqual(this.dgvPerfiles.Rows[index].Cells[12].Value, 1, false);
			if (flag11)
			{
				this.CheckBoxParametros.Checked = true;
			}
			else
			{
				this.CheckBoxParametros.Checked = false;
			}
			bool flag12 = Operators.ConditionalCompareObjectEqual(this.dgvPerfiles.Rows[index].Cells[13].Value, 1, false);
			if (flag12)
			{
				this.CheckBoxConexiondbo.Checked = true;
			}
			else
			{
				this.CheckBoxConexiondbo.Checked = false;
			}
			bool flag13 = Operators.ConditionalCompareObjectEqual(this.dgvPerfiles.Rows[index].Cells[14].Value, 1, false);
			if (flag13)
			{
				this.CheckBoxActDesacAutoFactura.Checked = true;
			}
			else
			{
				this.CheckBoxActDesacAutoFactura.Checked = false;
			}
			bool flag14 = Operators.ConditionalCompareObjectEqual(this.dgvPerfiles.Rows[index].Cells[15].Value, 1, false);
			if (flag14)
			{
				this.CheckBoxAsignarProducto.Checked = true;
			}
			else
			{
				this.CheckBoxAsignarProducto.Checked = false;
			}
			bool flag15 = Operators.ConditionalCompareObjectEqual(this.dgvPerfiles.Rows[index].Cells[16].Value, 1, false);
			if (flag15)
			{
				this.CheckBoxLicencias.Checked = true;
			}
			else
			{
				this.CheckBoxLicencias.Checked = false;
			}
			bool flag16 = Operators.ConditionalCompareObjectEqual(this.dgvPerfiles.Rows[index].Cells[17].Value, 1, false);
			if (flag16)
			{
				this.CheckBoxEmail.Checked = true;
			}
			else
			{
				this.CheckBoxEmail.Checked = false;
			}
			bool flag17 = Operators.ConditionalCompareObjectEqual(this.dgvPerfiles.Rows[index].Cells[18].Value, 1, false);
			if (flag17)
			{
				this.CheckBoxSustituirProductos.Checked = true;
			}
			else
			{
				this.CheckBoxSustituirProductos.Checked = false;
			}
			bool flag18 = Operators.ConditionalCompareObjectEqual(this.dgvPerfiles.Rows[index].Cells[19].Value, 1, false);
			if (flag18)
			{
				this.CheckBoxEliminarReemplazar.Checked = true;
			}
			else
			{
				this.CheckBoxEliminarReemplazar.Checked = false;
			}
			bool flag19 = Operators.ConditionalCompareObjectEqual(this.dgvPerfiles.Rows[index].Cells[20].Value, 1, false);
			if (flag19)
			{
				this.CheckboxImprimirTickets.Checked = true;
			}
			else
			{
				this.CheckboxImprimirTickets.Checked = false;
			}
			bool flag20 = Operators.ConditionalCompareObjectEqual(this.dgvPerfiles.Rows[index].Cells[21].Value, 1, false);
			if (flag20)
			{
				this.CheckBoxEmpresaTickets.Checked = true;
			}
			else
			{
				this.CheckBoxEmpresaTickets.Checked = false;
			}
			this.dgvPerfiles.ClearSelection();
			this.btnNuevoPerfiles.Enabled = false;
			this.btnEditarPerfil.Enabled = true;
			this.btnEliminarPerfil.Enabled = true;
		}

		// Token: 0x06001370 RID: 4976 RVA: 0x0017CA2C File Offset: 0x0017AE2C
		private void btnEditarPerfil_Click(object sender, EventArgs e)
		{
			this.CheckBoxModificaTicket.Enabled = true;
			this.CheckBoxEliminaFolios.Enabled = true;
			this.CheckBoxEliminarProductos.Enabled = true;
			this.CheckBoxModificaTurnos.Enabled = true;
			this.CheckBoxReportes.Enabled = true;
			this.CheckBoxSOS.Enabled = true;
			this.CheckBoxBitacoraProcesos.Enabled = true;
			this.CheckBoxConfiguracion.Enabled = true;
			this.CheckBoxBaseDeDatos.Enabled = true;
			this.CheckBoxSustituirProductos.Enabled = true;
			this.CheckBoxEliminarReemplazar.Enabled = true;
			this.CheckBoxUsuariosPerfiles.Enabled = true;
			this.CheckBoxParametros.Enabled = true;
			this.CheckBoxConexiondbo.Enabled = true;
			this.CheckBoxActDesacAutoFactura.Enabled = true;
			this.CheckBoxAsignarProducto.Enabled = true;
			this.CheckBoxLicencias.Enabled = true;
			this.CheckBoxEmail.Enabled = true;
			this.CheckboxImprimirTickets.Enabled = true;
			this.CheckBoxEmpresaTickets.Enabled = true;
			this.txtDescripcionPerfil.Enabled = true;
			this.btnEliminarPerfil.Enabled = false;
			this.btnGuardarCambiosPerfiles.Visible = true;
			this.btnGuardarPerfil.Visible = false;
			this.txtDescripcionPerfil.Enabled = false;
			this.btnEditarPerfil.Enabled = false;
		}

		// Token: 0x06001371 RID: 4977 RVA: 0x0017CB8C File Offset: 0x0017AF8C
		private void btnGuardarCambiosPerfiles_Click(object sender, EventArgs e)
		{
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			bool @checked = this.CheckBoxModificaTicket.Checked;
			string text;
			if (@checked)
			{
				text = Conversions.ToString(1);
			}
			else
			{
				text = Conversions.ToString(0);
			}
			bool checked2 = this.CheckBoxEliminaFolios.Checked;
			string text2;
			if (checked2)
			{
				text2 = Conversions.ToString(1);
			}
			else
			{
				text2 = Conversions.ToString(0);
			}
			bool checked3 = this.CheckBoxSustituirProductos.Checked;
			string text3;
			if (checked3)
			{
				text3 = Conversions.ToString(1);
			}
			else
			{
				text3 = Conversions.ToString(0);
			}
			bool checked4 = this.CheckBoxEliminarReemplazar.Checked;
			string text4;
			if (checked4)
			{
				text4 = Conversions.ToString(1);
			}
			else
			{
				text4 = Conversions.ToString(0);
			}
			bool checked5 = this.CheckBoxEliminarProductos.Checked;
			string text5;
			if (checked5)
			{
				text5 = Conversions.ToString(1);
			}
			else
			{
				text5 = Conversions.ToString(0);
			}
			bool checked6 = this.CheckBoxModificaTurnos.Checked;
			string text6;
			if (checked6)
			{
				text6 = Conversions.ToString(1);
			}
			else
			{
				text6 = Conversions.ToString(0);
			}
			bool checked7 = this.CheckBoxReportes.Checked;
			string text7;
			if (checked7)
			{
				text7 = Conversions.ToString(1);
			}
			else
			{
				text7 = Conversions.ToString(0);
			}
			bool checked8 = this.CheckBoxSOS.Checked;
			string text8;
			if (checked8)
			{
				text8 = Conversions.ToString(1);
			}
			else
			{
				text8 = Conversions.ToString(0);
			}
			bool checked9 = this.CheckBoxBitacoraProcesos.Checked;
			string text9;
			if (checked9)
			{
				text9 = Conversions.ToString(1);
			}
			else
			{
				text9 = Conversions.ToString(0);
			}
			bool checked10 = this.CheckBoxConfiguracion.Checked;
			string text10;
			if (checked10)
			{
				text10 = Conversions.ToString(1);
			}
			else
			{
				text10 = Conversions.ToString(0);
			}
			bool checked11 = this.CheckBoxBaseDeDatos.Checked;
			string text11;
			if (checked11)
			{
				text11 = Conversions.ToString(1);
			}
			else
			{
				text11 = Conversions.ToString(0);
			}
			bool checked12 = this.CheckBoxUsuariosPerfiles.Checked;
			string text12;
			if (checked12)
			{
				text12 = Conversions.ToString(1);
			}
			else
			{
				text12 = Conversions.ToString(0);
			}
			bool checked13 = this.CheckBoxParametros.Checked;
			string text13;
			if (checked13)
			{
				text13 = Conversions.ToString(1);
			}
			else
			{
				text13 = Conversions.ToString(0);
			}
			bool checked14 = this.CheckBoxConexiondbo.Checked;
			string text14;
			if (checked14)
			{
				text14 = Conversions.ToString(1);
			}
			else
			{
				text14 = Conversions.ToString(0);
			}
			bool checked15 = this.CheckBoxActDesacAutoFactura.Checked;
			string text15;
			if (checked15)
			{
				text15 = Conversions.ToString(1);
			}
			else
			{
				text15 = Conversions.ToString(0);
			}
			bool checked16 = this.CheckBoxAsignarProducto.Checked;
			string text16;
			if (checked16)
			{
				text16 = Conversions.ToString(1);
			}
			else
			{
				text16 = Conversions.ToString(0);
			}
			bool checked17 = this.CheckBoxLicencias.Checked;
			string text17;
			if (checked17)
			{
				text17 = Conversions.ToString(1);
			}
			else
			{
				text17 = Conversions.ToString(0);
			}
			bool checked18 = this.CheckBoxEmail.Checked;
			string text18;
			if (checked18)
			{
				text18 = Conversions.ToString(1);
			}
			else
			{
				text18 = Conversions.ToString(0);
			}
			bool checked19 = this.CheckboxImprimirTickets.Checked;
			string text19;
			if (checked19)
			{
				text19 = Conversions.ToString(1);
			}
			else
			{
				text19 = Conversions.ToString(0);
			}
			bool checked20 = this.CheckBoxEmpresaTickets.Checked;
			string text20;
			if (checked20)
			{
				text20 = Conversions.ToString(1);
			}
			else
			{
				text20 = Conversions.ToString(0);
			}
			string text21 = string.Concat(new string[]
			{
				"update E set b = '",
				Tools.Encriptar(this.txtDescripcionPerfil.Text.Trim()),
				"', c= '",
				Tools.Encriptar(text.ToString().Trim()),
				"', d='",
				Tools.Encriptar(text2.ToString().Trim()),
				"', e='",
				Tools.Encriptar(text5.ToString().Trim()),
				"', f='",
				Tools.Encriptar(text6.ToString().Trim()),
				"', g='",
				Tools.Encriptar(text7.ToString().Trim()),
				"', h = '",
				Tools.Encriptar(text8.ToString().Trim()),
				"', i='",
				Tools.Encriptar(text9.ToString().Trim()),
				"', j='",
				Tools.Encriptar(text10.ToString().Trim()),
				"', k='",
				Tools.Encriptar(text11.ToString().Trim()),
				"', l='",
				Tools.Encriptar(text12.ToString().Trim()),
				"', m='",
				Tools.Encriptar(text13.ToString().Trim()),
				"', n='",
				Tools.Encriptar(text14.ToString().Trim()),
				"', o='",
				Tools.Encriptar(text15.ToString().Trim()),
				"', p='",
				Tools.Encriptar(text16.ToString().Trim()),
				"', q='",
				Tools.Encriptar(text17.ToString().Trim()),
				"', r='",
				Tools.Encriptar(text18.ToString().Trim()),
				"' , s ='",
				Tools.Encriptar(text3.ToString().Trim()),
				"' ,  t ='",
				Tools.Encriptar(text4.ToString().Trim()),
				"' ,w ='",
				Tools.Encriptar(text19.ToString().Trim()),
				"' , X = '",
				Tools.Encriptar(text20.ToString().Trim()),
				"' where a=",
				this.lblidperfil.Text
			}) ?? "";
			sqlQuery_Conn.execQuery_conn(text21);
			this.btnNuevoPerfiles.Enabled = true;
			this.btnGuardarPerfil.Visible = true;
			this.btnGuardarCambiosPerfiles.Visible = false;
			this.CheckBoxModificaTicket.Enabled = false;
			this.CheckBoxEliminaFolios.Enabled = false;
			this.CheckBoxEliminarProductos.Enabled = false;
			this.CheckBoxModificaTurnos.Enabled = false;
			this.CheckBoxReportes.Enabled = false;
			this.CheckBoxSOS.Enabled = false;
			this.CheckBoxBitacoraProcesos.Enabled = false;
			this.CheckBoxConfiguracion.Enabled = false;
			this.CheckBoxBaseDeDatos.Enabled = false;
			this.CheckBoxUsuariosPerfiles.Enabled = false;
			this.CheckBoxParametros.Enabled = false;
			this.CheckBoxConexiondbo.Enabled = false;
			this.CheckBoxActDesacAutoFactura.Enabled = false;
			this.CheckBoxAsignarProducto.Enabled = false;
			this.CheckBoxLicencias.Enabled = false;
			this.CheckBoxEmail.Enabled = false;
			this.CheckBoxSustituirProductos.Enabled = false;
			this.CheckBoxEliminarReemplazar.Enabled = false;
			this.CheckboxImprimirTickets.Enabled = false;
			this.CheckBoxEmpresaTickets.Enabled = false;
			this.txtDescripcionPerfil.Enabled = false;
			this.txtDescripcionPerfil.Text = "";
			this.iniciaGriPerfiles();
			this.MostrarPerfiles();
			this.dgvPerfiles.ClearSelection();
		}

		// Token: 0x06001372 RID: 4978 RVA: 0x0017D29C File Offset: 0x0017B69C
		private void btnEliminarPerfil_Click(object sender, EventArgs e)
		{
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			object obj = "SE ELIMINARÁ EL PERFIL " + this.txtDescripcionPerfil.Text + " , si algun usuario tenia este perfil tendras que asignarle uno nuevo, Deseas continuar?";
			object obj2 = 276;
			object obj3 = "ATENCIÓN!!!";
			object obj4 = Interaction.MsgBox(RuntimeHelpers.GetObjectValue(obj), (MsgBoxStyle)Conversions.ToInteger(obj2), RuntimeHelpers.GetObjectValue(obj3));
			bool flag = Operators.ConditionalCompareObjectEqual(obj4, MsgBoxResult.Yes, false);
			if (flag)
			{
				string text = "Delete from E where a='" + this.lblidperfil.Text + "'";
				sqlQuery_Conn.execQuery_conn(text);
				this.iniciaGriPerfiles();
				this.MostrarPerfiles();
				this.btnEliminarPerfil.Enabled = false;
				this.btnEditarPerfil.Enabled = false;
				this.btnNuevoPerfiles.Enabled = true;
				this.CheckBoxModificaTicket.Enabled = false;
				this.CheckBoxEliminaFolios.Enabled = false;
				this.CheckBoxEliminarProductos.Enabled = false;
				this.CheckBoxModificaTurnos.Enabled = false;
				this.CheckBoxReportes.Enabled = false;
				this.CheckBoxSOS.Enabled = false;
				this.CheckBoxBitacoraProcesos.Enabled = false;
				this.CheckBoxConfiguracion.Enabled = false;
				this.CheckBoxBaseDeDatos.Enabled = false;
				this.CheckBoxUsuariosPerfiles.Enabled = false;
				this.CheckBoxParametros.Enabled = false;
				this.CheckBoxConexiondbo.Enabled = false;
				this.CheckBoxActDesacAutoFactura.Enabled = false;
				this.CheckBoxAsignarProducto.Enabled = false;
				this.CheckBoxLicencias.Enabled = false;
				this.CheckBoxEmail.Enabled = false;
				this.CheckBoxSustituirProductos.Enabled = false;
				this.CheckBoxEliminarReemplazar.Enabled = false;
				this.CheckboxImprimirTickets.Enabled = false;
				this.CheckBoxEmpresaTickets.Enabled = false;
				this.txtDescripcionPerfil.Enabled = false;
				this.txtDescripcionPerfil.Text = "";
				this.dgvPerfiles.ClearSelection();
			}
		}

		// Token: 0x06001373 RID: 4979 RVA: 0x0017D4A0 File Offset: 0x0017B8A0
		private void btnGuardar_Click(object sender, EventArgs e)
		{
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			string text = "select b  from D where b='" + Tools.Encriptar(this.txtNombreUsuario.Text.Trim()) + "'";
			SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
			bool flag = sqlDataReader.Read();
			if (flag)
			{
				this.nombre = Conversions.ToString(sqlDataReader[0]);
				this.lblNombreusuario.Text = this.nombre;
			}
			sqlDataReader.Close();
			text = "select c  from D where C ='" + Tools.Encriptar(this.txtLogin.Text.Trim()) + "'";
			sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
			bool flag2 = sqlDataReader.Read();
			if (flag2)
			{
				this.login = Conversions.ToString(sqlDataReader[0]);
				this.lblloging.Text = this.login;
			}
			sqlDataReader.Close();
			text = "select d  from d where d = '" + Tools.Encriptar(this.txtContrasena.Text.Trim()) + "'";
			sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
			bool flag3 = sqlDataReader.Read();
			if (flag3)
			{
				this.password = Conversions.ToString(sqlDataReader[0]);
				this.lblcontrasena.Text = this.password;
			}
			sqlDataReader.Close();
			bool flag4 = Operators.CompareString(this.lblloging.Text, Tools.Encriptar(this.txtLogin.Text.Trim()), false) == 0;
			if (flag4)
			{
				Interaction.MsgBox("No puedes usar este login. Intenta con otro.", MsgBoxStyle.OkOnly, null);
			}
			else
			{
				bool flag5 = Operators.CompareString(this.lblNombreusuario.Text, this.txtNombreUsuario.Text, false) == 0;
				if (flag5)
				{
					Interaction.MsgBox("No puedes usar este nombre de usuario. Intenta con otro.", MsgBoxStyle.OkOnly, null);
				}
				else
				{
					bool flag6 = Operators.CompareString(this.lblcontrasena.Text, Tools.Encriptar(this.txtContrasena.Text.Trim()), false) == 0;
					if (flag6)
					{
						Interaction.MsgBox("Esa contraseña no se puede asignar. Intenta con otra.", MsgBoxStyle.OkOnly, null);
					}
					else
					{
						bool flag7 = Operators.CompareString(this.txtLogin.Text, "", false) == 0;
						if (flag7)
						{
							Interaction.MsgBox("El campo login no puede quedar vacío", MsgBoxStyle.OkOnly, null);
						}
						else
						{
							bool flag8 = Operators.CompareString(this.txtNombreUsuario.Text, "", false) == 0;
							if (flag8)
							{
								Interaction.MsgBox("El campo nombre de usuario no puede quedar vacío.", MsgBoxStyle.OkOnly, null);
							}
							else
							{
								bool flag9 = Operators.CompareString(this.txtContrasena.Text, "", false) == 0;
								if (flag9)
								{
									Interaction.MsgBox("El campo contraseña no puede quedar vacío.", MsgBoxStyle.OkOnly, null);
								}
								else
								{
									bool flag10 = Operators.CompareString(this.txtconfirmarcontrasena.Text, "", false) == 0;
									if (flag10)
									{
										Interaction.MsgBox("El campo de confirmación de la contraseña no puede quedar vacío.", MsgBoxStyle.OkOnly, null);
									}
									else
									{
										bool flag11 = Operators.CompareString(this.ComboBox1.Text, "", false) == 0;
										if (flag11)
										{
											Interaction.MsgBox("El campo perfil no puede quedar vacío.", MsgBoxStyle.OkOnly, null);
										}
										else
										{
											bool flag12 = Operators.CompareString(this.txtContrasena.Text, this.txtconfirmarcontrasena.Text, false) != 0;
											if (flag12)
											{
												Interaction.MsgBox("Las contraseñas no coinciden. Verifica la información", MsgBoxStyle.OkOnly, null);
											}
											else
											{
												string text2 = "0";
												string text3 = "0";
												text2 = Tools.Encriptar(text2.ToString().Trim());
												text3 = Tools.Encriptar(text3.ToString().Trim());
												text = string.Concat(new string[]
												{
													"Insert into D (b,c,d,e,f,g) values ('",
													Tools.Encriptar(this.txtNombreUsuario.Text.Trim()),
													"','",
													Tools.Encriptar(this.txtLogin.Text.Trim()),
													"','",
													Tools.Encriptar(this.txtContrasena.Text.Trim()),
													"','",
													text2.ToString(),
													"','",
													Tools.Encriptar(this.lblIdPerfilUSuario.Text.Trim()),
													"','",
													text3.ToString(),
													"')"
												});
												sqlQuery_Conn.execQuery_conn(text);
												this.txtNombreUsuario.Text = " ";
												this.txtLogin.Text = "";
												this.txtContrasena.Text = "";
												this.txtconfirmarcontrasena.Text = "";
												this.ComboBox1.SelectedValue = "";
												this.btnGuardar.Enabled = false;
												this.btnNuevo.Enabled = true;
												this.txtNombreUsuario.Enabled = false;
												this.txtLogin.Enabled = false;
												this.txtContrasena.Enabled = false;
												this.txtconfirmarcontrasena.Enabled = false;
												this.ComboBox1.Items.Clear();
												this.ComboBox1.Enabled = false;
												this.iniciaGridUsuarios();
												this.MostrarReporteUsuarios();
												this.dvgUsuarios.ClearSelection();
											}
										}
									}
								}
							}
						}
					}
				}
			}
			sqlDataReader.Close();
		}

		// Token: 0x06001374 RID: 4980 RVA: 0x000020A9 File Offset: 0x000004A9
		private void dvgUsuarios_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
		{
		}

		// Token: 0x06001375 RID: 4981 RVA: 0x0017D9C0 File Offset: 0x0017BDC0
		private void ComboBox1_SelectedIndexChanged(object sender, EventArgs e)
		{
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			string text = "select a from E where b = '" + Tools.Encriptar(this.ComboBox1.SelectedItem.ToString().Trim()) + "'";
			SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
			while (sqlDataReader.Read())
			{
				this.lblIdPerfilUSuario.Text = Conversions.ToString(sqlDataReader[0]);
			}
			sqlDataReader.Close();
		}

		// Token: 0x06001376 RID: 4982 RVA: 0x0017DA38 File Offset: 0x0017BE38
		private void btnEditar_Click(object sender, EventArgs e)
		{
			this.txtNombreUsuario.Enabled = false;
			this.txtContrasena.Enabled = false;
			this.txtLogin.Enabled = false;
			this.txtContrasena.Enabled = false;
			this.txtconfirmarcontrasena.Enabled = false;
			this.ComboBox1.Enabled = true;
			this.MostrarComboboxperfil();
			this.btnEditar.Enabled = false;
			this.btnEliminar.Enabled = false;
			this.btnGuardarCambios.Visible = true;
			this.btnGuardarCambios.Enabled = true;
			this.btnGuardar.Visible = false;
			this.lblCambiarContasena.Visible = false;
			this.btnCambiarContrasena.Visible = false;
		}

		// Token: 0x06001377 RID: 4983 RVA: 0x0017DAF8 File Offset: 0x0017BEF8
		private void btnGuardarCambios_Click(object sender, EventArgs e)
		{
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			string text = "select b , c , d, a from D";
			SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
			bool hasRows = sqlDataReader.HasRows;
			if (hasRows)
			{
				while (sqlDataReader.Read())
				{
					this.nombre = Conversions.ToString(sqlDataReader[0]);
					this.login = Conversions.ToString(sqlDataReader[1]);
					this.password = Conversions.ToString(sqlDataReader[2]);
				}
				bool flag = Operators.CompareString(Tools.Encriptar(this.txtContrasena.Text.Trim()), Tools.Encriptar(this.txtconfirmarcontrasena.Text.Trim()), false) != 0;
				if (flag)
				{
					Interaction.MsgBox("Las contraseñas no coinciden. Verifica la información!", MsgBoxStyle.OkOnly, null);
				}
				else
				{
					bool flag2 = Operators.CompareString(this.txtLogin.Text, "", false) == 0;
					if (flag2)
					{
						Interaction.MsgBox("El campo login no puede quedar vacío.", MsgBoxStyle.OkOnly, null);
					}
					else
					{
						bool flag3 = Operators.CompareString(this.txtContrasena.Text, "", false) == 0;
						if (flag3)
						{
							Interaction.MsgBox("El campo contraseña no puede quedar vacío.", MsgBoxStyle.OkOnly, null);
						}
						else
						{
							bool flag4 = Operators.CompareString(this.txtconfirmarcontrasena.Text, "", false) == 0;
							if (flag4)
							{
								Interaction.MsgBox("El campo de confirmación de la contraseña no puede quedar vacío.", MsgBoxStyle.OkOnly, null);
							}
							else
							{
								text = string.Concat(new string[]
								{
									"update D set c = '",
									Tools.Encriptar(this.txtLogin.Text.Trim()),
									"', d = '",
									Tools.Encriptar(this.txtContrasena.Text.Trim()),
									"', f = '",
									Tools.Encriptar(this.lblIdPerfilUSuario.Text.Trim()),
									"' where a='",
									this.lblidloging.Text,
									"'"
								});
								sqlQuery_Conn.execQuery_conn(text);
								this.iniciaGridUsuarios();
								this.MostrarReporteUsuarios();
								this.txtDescripcionPerfil.Text = "";
								this.txtLogin.Text = "";
								this.txtContrasena.Text = "";
								this.txtNombreUsuario.Text = "";
								this.txtconfirmarcontrasena.Text = "";
								this.ComboBox1.Text = "";
								this.lblCambiarContasena.Visible = false;
								this.btnCambiarContrasena.Visible = false;
								this.txtDescripcionPerfil.Enabled = false;
								this.txtLogin.Enabled = false;
								this.txtContrasena.Enabled = false;
								this.txtconfirmarcontrasena.Enabled = false;
								this.ComboBox1.Enabled = false;
								this.btnGuardarCambios.Enabled = false;
								this.btnGuardarCambios.Visible = false;
								this.btnGuardar.Visible = true;
								this.ComboBox1.Items.Clear();
								this.btnNuevo.Enabled = true;
							}
						}
					}
				}
			}
			sqlDataReader.Close();
		}

		// Token: 0x06001378 RID: 4984 RVA: 0x0017DE08 File Offset: 0x0017C208
		private void btnEliminar_Click(object sender, EventArgs e)
		{
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			object obj = "SE ELIMINARÁ EL Usuario " + this.txtNombreUsuario.Text + " , Deseas continuar?";
			object obj2 = 276;
			object obj3 = "ATENCIÓN!!!";
			object obj4 = Interaction.MsgBox(RuntimeHelpers.GetObjectValue(obj), (MsgBoxStyle)Conversions.ToInteger(obj2), RuntimeHelpers.GetObjectValue(obj3));
			bool flag = Operators.ConditionalCompareObjectEqual(obj4, MsgBoxResult.Yes, false);
			if (flag)
			{
				string text = "Delete from D where a='" + Tools.Encriptar(this.lblidloging.Text.Trim()) + "'";
				sqlQuery_Conn.execQuery_conn(text);
				this.btnEliminar.Enabled = false;
				this.btnEditar.Enabled = false;
				this.btnNuevo.Enabled = true;
				this.txtNombreUsuario.Enabled = false;
				this.txtNombreUsuario.Text = "";
				this.txtLogin.Text = "";
				this.txtLogin.Enabled = false;
				this.txtContrasena.Text = "";
				this.txtContrasena.Enabled = false;
				this.txtconfirmarcontrasena.Enabled = false;
				this.txtconfirmarcontrasena.Text = "";
				this.ComboBox1.Items.Clear();
				this.ComboBox1.Text = "";
				this.dvgUsuarios.ClearSelection();
				this.iniciaGridUsuarios();
				this.MostrarReporteUsuarios();
				this.btnCambiarContrasena.Visible = false;
				this.lblCambiarContasena.Visible = false;
			}
			else
			{
				this.btnEliminar.Enabled = true;
			}
		}

		// Token: 0x06001379 RID: 4985 RVA: 0x0000BBA7 File Offset: 0x00009FA7
		private void PictureBox1_Click(object sender, EventArgs e)
		{
			this.PanelPassword.Visible = false;
			this.txtCambiarContrasena.Text = "";
			this.txtCambiarContrasenaConfirmar.Text = "";
		}

		// Token: 0x0600137A RID: 4986 RVA: 0x0000BBD9 File Offset: 0x00009FD9
		private void btnCambiarContrasena_Click(object sender, EventArgs e)
		{
			this.PanelPassword.Visible = true;
		}

		// Token: 0x0600137B RID: 4987 RVA: 0x0017DFB4 File Offset: 0x0017C3B4
		private void PictureBox2_Click(object sender, EventArgs e)
		{
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			string text = "select d from D where d='" + Tools.Encriptar(this.txtCambiarContrasena.Text.Trim()) + "'";
			SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
			bool hasRows = sqlDataReader.HasRows;
			if (hasRows)
			{
				while (sqlDataReader.Read())
				{
					this.passwordcambiar = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
				}
			}
			bool flag = Operators.CompareString(this.txtCambiarContrasena.Text, "", false) == 0;
			if (flag)
			{
				Interaction.MsgBox("El campo contraseña no puede quedar vacío.", MsgBoxStyle.OkOnly, null);
			}
			else
			{
				bool flag2 = Operators.CompareString(this.txtCambiarContrasenaConfirmar.Text, "", false) == 0;
				if (flag2)
				{
					Interaction.MsgBox("El campo de confirmación de la contraseña no puede quedar vacío.", MsgBoxStyle.OkOnly, null);
				}
				else
				{
					bool flag3 = Operators.CompareString(this.txtCambiarContrasena.Text, this.txtCambiarContrasenaConfirmar.Text, false) != 0;
					if (flag3)
					{
						Interaction.MsgBox("Las contraseñas no coinciden. Verifica la información!", MsgBoxStyle.OkOnly, null);
					}
					else
					{
						bool flag4 = Operators.CompareString(this.txtCambiarContrasena.Text, this.passwordcambiar, false) == 0;
						if (flag4)
						{
							Interaction.MsgBox("Esa contraseña no se puede asignar. Intenta con otra.", MsgBoxStyle.OkOnly, null);
						}
						else
						{
							text = string.Concat(new string[]
							{
								"Update D set D = '",
								Tools.Encriptar(this.txtCambiarContrasena.Text.Trim()),
								"' where a = '",
								this.lblidloging.Text,
								"'"
							});
							sqlQuery_Conn.execQuery_conn(text);
							this.iniciaGridUsuarios();
							this.MostrarReporteUsuarios();
							this.btnCambiarContrasena.Visible = false;
							this.lblCambiarContasena.Visible = false;
							this.btnEditar.Enabled = false;
							this.btnEliminar.Enabled = false;
							this.txtCambiarContrasena.Text = "";
							this.txtCambiarContrasenaConfirmar.Text = "";
							this.PanelPassword.Visible = false;
							this.dvgUsuarios.ClearSelection();
						}
					}
				}
			}
			sqlDataReader.Close();
		}

		// Token: 0x0600137C RID: 4988 RVA: 0x000020A9 File Offset: 0x000004A9
		private void txtCambiarContrasena_TextChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x0600137D RID: 4989 RVA: 0x000020A9 File Offset: 0x000004A9
		private void txtCambiarContrasenaConfirmar_TextChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x0600137E RID: 4990 RVA: 0x0000BBE9 File Offset: 0x00009FE9
		private void txtCambiarContrasena_Click(object sender, EventArgs e)
		{
			this.txtCambiarContrasena.SelectAll();
		}

		// Token: 0x0600137F RID: 4991 RVA: 0x0000BBF8 File Offset: 0x00009FF8
		private void txtCambiarContrasenaConfirmar_Click(object sender, EventArgs e)
		{
			this.txtCambiarContrasenaConfirmar.SelectAll();
		}

		// Token: 0x06001380 RID: 4992 RVA: 0x0017E1D8 File Offset: 0x0017C5D8
		private void CheckBoxConfiguracion_CheckedChanged(object sender, EventArgs e)
		{
			bool @checked = this.CheckBoxConfiguracion.Checked;
			if (@checked)
			{
				this.GroupBox1.Enabled = true;
			}
			else
			{
				this.GroupBox1.Enabled = false;
				this.CheckBoxUsuariosPerfiles.Checked = false;
				this.CheckBoxParametros.Checked = false;
				this.CheckBoxConexiondbo.Checked = false;
				this.CheckBoxAsignarProducto.Checked = false;
				this.CheckBoxActDesacAutoFactura.Checked = false;
				this.CheckBoxLicencias.Checked = false;
				this.CheckBoxEmail.Checked = false;
			}
		}

		// Token: 0x06001381 RID: 4993 RVA: 0x000020A9 File Offset: 0x000004A9
		private void CheckBoxLicencias_CheckedChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x040008B7 RID: 2231
		private string valorvalidacion;

		// Token: 0x040008B8 RID: 2232
		private string nombre;

		// Token: 0x040008B9 RID: 2233
		private string login;

		// Token: 0x040008BA RID: 2234
		private string password;

		// Token: 0x040008BB RID: 2235
		private string passwordcambiar;
	}
}

