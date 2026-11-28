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
using MySqlConnector;

namespace ModuloAdicional
{
	// Token: 0x02000026 RID: 38
	[DesignerGenerated]
	public partial class frmServConfig : Form
	{
		// Token: 0x060011EF RID: 4591 RVA: 0x0000B28D File Offset: 0x0000968D
		public frmServConfig()
		{
			base.Load += this.frmServConfig_Load;
			this.InitializeComponent();
			Theme.Apply(this);
		}

		// Token: 0x17000786 RID: 1926
		// (get) Token: 0x060011F2 RID: 4594 RVA: 0x0000B2AD File Offset: 0x000096AD
		// (set) Token: 0x060011F3 RID: 4595 RVA: 0x001724CC File Offset: 0x001708CC
		private Label _Label3;
		internal virtual Label Label3
		{
			[CompilerGenerated]
			get
			{
				return this._Label3;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.Label3_Click);
				Label label = this._Label3;
				if (label != null)
				{
					label.Click -= eventHandler;
				}
				this._Label3 = value;
				label = this._Label3;
				if (label != null)
				{
					label.Click += eventHandler;
				}
			}
		}

		// Token: 0x17000787 RID: 1927
		// (get) Token: 0x060011F4 RID: 4596 RVA: 0x0000B2B7 File Offset: 0x000096B7
		// (set) Token: 0x060011F5 RID: 4597 RVA: 0x00172510 File Offset: 0x00170910
		private TextBox _txtNomServ;
		internal virtual TextBox txtNomServ
		{
			[CompilerGenerated]
			get
			{
				return this._txtNomServ;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.txtNomServ_TextChanged);
				TextBox textBox = this._txtNomServ;
				if (textBox != null)
				{
					textBox.TextChanged -= eventHandler;
				}
				this._txtNomServ = value;
				textBox = this._txtNomServ;
				if (textBox != null)
				{
					textBox.TextChanged += eventHandler;
				}
			}
		}

		// Token: 0x17000788 RID: 1928
		// (get) Token: 0x060011F6 RID: 4598 RVA: 0x0000B2C1 File Offset: 0x000096C1
		// (set) Token: 0x060011F7 RID: 4599 RVA: 0x00172554 File Offset: 0x00170954
		private Button _btnGuardarConexion;
		internal virtual Button btnGuardarConexion
		{
			[CompilerGenerated]
			get
			{
				return this._btnGuardarConexion;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.btnGuardarConexion_Click);
				Button button = this._btnGuardarConexion;
				if (button != null)
				{
					button.Click -= eventHandler;
				}
				this._btnGuardarConexion = value;
				button = this._btnGuardarConexion;
				if (button != null)
				{
					button.Click += eventHandler;
				}
			}
		}

		// Token: 0x17000789 RID: 1929
		// (get) Token: 0x060011F8 RID: 4600 RVA: 0x0000B2CB File Offset: 0x000096CB
		// (set) Token: 0x060011F9 RID: 4601 RVA: 0x00172598 File Offset: 0x00170998
		private Button _btnProbarConexion;
		internal virtual Button btnProbarConexion
		{
			[CompilerGenerated]
			get
			{
				return this._btnProbarConexion;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.btnProbarConexion_Click);
				Button button = this._btnProbarConexion;
				if (button != null)
				{
					button.Click -= eventHandler;
				}
				this._btnProbarConexion = value;
				button = this._btnProbarConexion;
				if (button != null)
				{
					button.Click += eventHandler;
				}
			}
		}

		// Token: 0x1700078A RID: 1930
		// (get) Token: 0x060011FA RID: 4602 RVA: 0x0000B2D5 File Offset: 0x000096D5
		// (set) Token: 0x060011FB RID: 4603 RVA: 0x001725DC File Offset: 0x001709DC
		private Label _Label1;
		internal virtual Label Label1
		{
			[CompilerGenerated]
			get
			{
				return this._Label1;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.Label1_Click);
				Label label = this._Label1;
				if (label != null)
				{
					label.Click -= eventHandler;
				}
				this._Label1 = value;
				label = this._Label1;
				if (label != null)
				{
					label.Click += eventHandler;
				}
			}
		}

		// Token: 0x1700078B RID: 1931
		// (get) Token: 0x060011FC RID: 4604 RVA: 0x0000B2DF File Offset: 0x000096DF
		// (set) Token: 0x060011FD RID: 4605 RVA: 0x00172620 File Offset: 0x00170A20
		private TextBox _txtBaseDatos;
		internal virtual TextBox txtBaseDatos
		{
			[CompilerGenerated]
			get
			{
				return this._txtBaseDatos;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.txtBaseDatos_TextChanged);
				TextBox textBox = this._txtBaseDatos;
				if (textBox != null)
				{
					textBox.TextChanged -= eventHandler;
				}
				this._txtBaseDatos = value;
				textBox = this._txtBaseDatos;
				if (textBox != null)
				{
					textBox.TextChanged += eventHandler;
				}
			}
		}

		// Token: 0x1700078C RID: 1932
		// (get) Token: 0x060011FE RID: 4606 RVA: 0x0000B2E9 File Offset: 0x000096E9
		// (set) Token: 0x060011FF RID: 4607 RVA: 0x00172664 File Offset: 0x00170A64
		private Label _Label2;
		internal virtual Label Label2
		{
			[CompilerGenerated]
			get
			{
				return this._Label2;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.Label2_Click);
				Label label = this._Label2;
				if (label != null)
				{
					label.Click -= eventHandler;
				}
				this._Label2 = value;
				label = this._Label2;
				if (label != null)
				{
					label.Click += eventHandler;
				}
			}
		}

		// Token: 0x1700078D RID: 1933
		// (get) Token: 0x06001200 RID: 4608 RVA: 0x0000B2F3 File Offset: 0x000096F3
		// (set) Token: 0x06001201 RID: 4609 RVA: 0x001726A8 File Offset: 0x00170AA8
		private TextBox _txtContrasena;
		internal virtual TextBox txtContrasena
		{
			[CompilerGenerated]
			get
			{
				return this._txtContrasena;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.txtContrasena_TextChanged);
				TextBox textBox = this._txtContrasena;
				if (textBox != null)
				{
					textBox.TextChanged -= eventHandler;
				}
				this._txtContrasena = value;
				textBox = this._txtContrasena;
				if (textBox != null)
				{
					textBox.TextChanged += eventHandler;
				}
			}
		}

		// Token: 0x1700078E RID: 1934
		// (get) Token: 0x06001202 RID: 4610 RVA: 0x0000B2FD File Offset: 0x000096FD
		// (set) Token: 0x06001203 RID: 4611 RVA: 0x001726EC File Offset: 0x00170AEC
		private Label _Label4;
		internal virtual Label Label4
		{
			[CompilerGenerated]
			get
			{
				return this._Label4;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.Label4_Click);
				Label label = this._Label4;
				if (label != null)
				{
					label.Click -= eventHandler;
				}
				this._Label4 = value;
				label = this._Label4;
				if (label != null)
				{
					label.Click += eventHandler;
				}
			}
		}

		// Token: 0x1700078F RID: 1935
		// (get) Token: 0x06001204 RID: 4612 RVA: 0x0000B307 File Offset: 0x00009707
		// (set) Token: 0x06001205 RID: 4613 RVA: 0x00172730 File Offset: 0x00170B30
		private TextBox _txtInicioSesion;
		internal virtual TextBox txtInicioSesion
		{
			[CompilerGenerated]
			get
			{
				return this._txtInicioSesion;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.txtInicioSesion_TextChanged);
				TextBox textBox = this._txtInicioSesion;
				if (textBox != null)
				{
					textBox.TextChanged -= eventHandler;
				}
				this._txtInicioSesion = value;
				textBox = this._txtInicioSesion;
				if (textBox != null)
				{
					textBox.TextChanged += eventHandler;
				}
			}
		}

		// Token: 0x17000790 RID: 1936
		// (get) Token: 0x06001206 RID: 4614 RVA: 0x0000B311 File Offset: 0x00009711
		// (set) Token: 0x06001207 RID: 4615 RVA: 0x00172774 File Offset: 0x00170B74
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

		// Token: 0x17000791 RID: 1937
		// (get) Token: 0x06001208 RID: 4616 RVA: 0x0000B31B File Offset: 0x0000971B
		// (set) Token: 0x06001209 RID: 4617 RVA: 0x001727B8 File Offset: 0x00170BB8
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

		// Token: 0x17000792 RID: 1938
		// (get) Token: 0x0600120A RID: 4618 RVA: 0x0000B325 File Offset: 0x00009725
		// (set) Token: 0x0600120B RID: 4619 RVA: 0x001727FC File Offset: 0x00170BFC
		private TextBox _txtCte;
		internal virtual TextBox txtCte
		{
			[CompilerGenerated]
			get
			{
				return this._txtCte;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.txtCte_TextChanged);
				TextBox textBox = this._txtCte;
				if (textBox != null)
				{
					textBox.TextChanged -= eventHandler;
				}
				this._txtCte = value;
				textBox = this._txtCte;
				if (textBox != null)
				{
					textBox.TextChanged += eventHandler;
				}
			}
		}

		// Token: 0x17000793 RID: 1939
		// (get) Token: 0x0600120C RID: 4620 RVA: 0x0000B32F File Offset: 0x0000972F
		// (set) Token: 0x0600120D RID: 4621 RVA: 0x00172840 File Offset: 0x00170C40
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

		// Token: 0x17000794 RID: 1940
		// (get) Token: 0x0600120E RID: 4622 RVA: 0x0000B339 File Offset: 0x00009739
		// (set) Token: 0x0600120F RID: 4623 RVA: 0x00172884 File Offset: 0x00170C84
		private Label _Label6;
		internal virtual Label Label6
		{
			[CompilerGenerated]
			get
			{
				return this._Label6;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.Label6_Click);
				Label label = this._Label6;
				if (label != null)
				{
					label.Click -= eventHandler;
				}
				this._Label6 = value;
				label = this._Label6;
				if (label != null)
				{
					label.Click += eventHandler;
				}
			}
		}

		// Token: 0x17000795 RID: 1941
		// (get) Token: 0x06001210 RID: 4624 RVA: 0x0000B343 File Offset: 0x00009743
		// (set) Token: 0x06001211 RID: 4625 RVA: 0x001728C8 File Offset: 0x00170CC8
		private TextBox _txtInstancia;
		internal virtual TextBox txtInstancia
		{
			[CompilerGenerated]
			get
			{
				return this._txtInstancia;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.txtInstancia_TextChanged);
				TextBox textBox = this._txtInstancia;
				if (textBox != null)
				{
					textBox.TextChanged -= eventHandler;
				}
				this._txtInstancia = value;
				textBox = this._txtInstancia;
				if (textBox != null)
				{
					textBox.TextChanged += eventHandler;
				}
			}
		}

		// Token: 0x17000796 RID: 1942
		// (get) Token: 0x06001212 RID: 4626 RVA: 0x0000B34D File Offset: 0x0000974D
		// (set) Token: 0x06001213 RID: 4627 RVA: 0x0017290C File Offset: 0x00170D0C
		private Label _Label7;
		internal virtual Label Label7
		{
			[CompilerGenerated]
			get
			{
				return this._Label7;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.Label7_Click);
				Label label = this._Label7;
				if (label != null)
				{
					label.Click -= eventHandler;
				}
				this._Label7 = value;
				label = this._Label7;
				if (label != null)
				{
					label.Click += eventHandler;
				}
			}
		}

		// Token: 0x17000797 RID: 1943
		// (get) Token: 0x06001214 RID: 4628 RVA: 0x0000B357 File Offset: 0x00009757
		// (set) Token: 0x06001215 RID: 4629 RVA: 0x00172950 File Offset: 0x00170D50
		private TextBox _txtID;
		internal virtual TextBox txtID
		{
			[CompilerGenerated]
			get
			{
				return this._txtID;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.txtID_TextChanged);
				TextBox textBox = this._txtID;
				if (textBox != null)
				{
					textBox.TextChanged -= eventHandler;
				}
				this._txtID = value;
				textBox = this._txtID;
				if (textBox != null)
				{
					textBox.TextChanged += eventHandler;
				}
			}
		}

		// Token: 0x17000798 RID: 1944
		// (get) Token: 0x06001216 RID: 4630 RVA: 0x0000B361 File Offset: 0x00009761
		// (set) Token: 0x06001217 RID: 4631 RVA: 0x00172994 File Offset: 0x00170D94
		private Label _Label8;
		internal virtual Label Label8
		{
			[CompilerGenerated]
			get
			{
				return this._Label8;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.Label8_Click);
				Label label = this._Label8;
				if (label != null)
				{
					label.Click -= eventHandler;
				}
				this._Label8 = value;
				label = this._Label8;
				if (label != null)
				{
					label.Click += eventHandler;
				}
			}
		}

		// Token: 0x17000799 RID: 1945
		// (get) Token: 0x06001218 RID: 4632 RVA: 0x0000B36B File Offset: 0x0000976B
		// (set) Token: 0x06001219 RID: 4633 RVA: 0x001729D8 File Offset: 0x00170DD8
		private Button _btnCrearDBO;
		internal virtual Button btnCrearDBO
		{
			[CompilerGenerated]
			get
			{
				return this._btnCrearDBO;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.btnCrearDBO_Click);
				Button button = this._btnCrearDBO;
				if (button != null)
				{
					button.Click -= eventHandler;
				}
				this._btnCrearDBO = value;
				button = this._btnCrearDBO;
				if (button != null)
				{
					button.Click += eventHandler;
				}
			}
		}

		// Token: 0x1700079A RID: 1946
		// (get) Token: 0x0600121A RID: 4634 RVA: 0x0000B375 File Offset: 0x00009775
		// (set) Token: 0x0600121B RID: 4635 RVA: 0x00172A1C File Offset: 0x00170E1C
		private GroupBox _GroupBoxBase_Modulo;
		internal virtual GroupBox GroupBoxBase_Modulo
		{
			[CompilerGenerated]
			get
			{
				return this._GroupBoxBase_Modulo;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.GroupBoxBase_Modulo_Enter);
				GroupBox groupBox = this._GroupBoxBase_Modulo;
				if (groupBox != null)
				{
					groupBox.Enter -= eventHandler;
				}
				this._GroupBoxBase_Modulo = value;
				groupBox = this._GroupBoxBase_Modulo;
				if (groupBox != null)
				{
					groupBox.Enter += eventHandler;
				}
			}
		}

		// Token: 0x1700079B RID: 1947
		// (get) Token: 0x0600121C RID: 4636 RVA: 0x0000B37F File Offset: 0x0000977F
		// (set) Token: 0x0600121D RID: 4637 RVA: 0x00172A60 File Offset: 0x00170E60
		private TextBox _txtbaseDatos_Modulo;
		internal virtual TextBox txtbaseDatos_Modulo
		{
			[CompilerGenerated]
			get
			{
				return this._txtbaseDatos_Modulo;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.txtbaseDatos_Modulo_TextChanged);
				TextBox textBox = this._txtbaseDatos_Modulo;
				if (textBox != null)
				{
					textBox.TextChanged -= eventHandler;
				}
				this._txtbaseDatos_Modulo = value;
				textBox = this._txtbaseDatos_Modulo;
				if (textBox != null)
				{
					textBox.TextChanged += eventHandler;
				}
			}
		}

		// Token: 0x1700079C RID: 1948
		// (get) Token: 0x0600121E RID: 4638 RVA: 0x0000B389 File Offset: 0x00009789
		// (set) Token: 0x0600121F RID: 4639 RVA: 0x00172AA4 File Offset: 0x00170EA4
		private GroupBox _GroupBox_ConexionSQL;
		internal virtual GroupBox GroupBox_ConexionSQL
		{
			[CompilerGenerated]
			get
			{
				return this._GroupBox_ConexionSQL;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.GroupBox2_Enter);
				GroupBox groupBox = this._GroupBox_ConexionSQL;
				if (groupBox != null)
				{
					groupBox.Enter -= eventHandler;
				}
				this._GroupBox_ConexionSQL = value;
				groupBox = this._GroupBox_ConexionSQL;
				if (groupBox != null)
				{
					groupBox.Enter += eventHandler;
				}
			}
		}

		// Token: 0x1700079D RID: 1949
		// (get) Token: 0x06001220 RID: 4640 RVA: 0x0000B393 File Offset: 0x00009793
		// (set) Token: 0x06001221 RID: 4641 RVA: 0x00172AE8 File Offset: 0x00170EE8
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

		// Token: 0x1700079E RID: 1950
		// (get) Token: 0x06001222 RID: 4642 RVA: 0x0000B39D File Offset: 0x0000979D
		// (set) Token: 0x06001223 RID: 4643 RVA: 0x00172B2C File Offset: 0x00170F2C
		private BackgroundWorker _BackgroundWorker1;
		internal virtual BackgroundWorker BackgroundWorker1
		{
			[CompilerGenerated]
			get
			{
				return this._BackgroundWorker1;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				DoWorkEventHandler doWorkEventHandler = new DoWorkEventHandler(this.BackgroundWorker1_DoWork);
				BackgroundWorker backgroundWorker = this._BackgroundWorker1;
				if (backgroundWorker != null)
				{
					backgroundWorker.DoWork -= doWorkEventHandler;
				}
				this._BackgroundWorker1 = value;
				backgroundWorker = this._BackgroundWorker1;
				if (backgroundWorker != null)
				{
					backgroundWorker.DoWork += doWorkEventHandler;
				}
			}
		}

		// Token: 0x1700079F RID: 1951
		// (get) Token: 0x06001224 RID: 4644 RVA: 0x0000B3A7 File Offset: 0x000097A7
		// (set) Token: 0x06001225 RID: 4645 RVA: 0x00172B70 File Offset: 0x00170F70
		private GroupBox _GroupBox_Adicionales;
		internal virtual GroupBox GroupBox_Adicionales
		{
			[CompilerGenerated]
			get
			{
				return this._GroupBox_Adicionales;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.GroupBox_Adicionales_Enter);
				GroupBox groupBox = this._GroupBox_Adicionales;
				if (groupBox != null)
				{
					groupBox.Enter -= eventHandler;
				}
				this._GroupBox_Adicionales = value;
				groupBox = this._GroupBox_Adicionales;
				if (groupBox != null)
				{
					groupBox.Enter += eventHandler;
				}
			}
		}

		// Token: 0x170007A0 RID: 1952
		// (get) Token: 0x06001226 RID: 4646 RVA: 0x0000B3B1 File Offset: 0x000097B1
		// (set) Token: 0x06001227 RID: 4647 RVA: 0x00172BB4 File Offset: 0x00170FB4
		private Label _Label9;
		internal virtual Label Label9
		{
			[CompilerGenerated]
			get
			{
				return this._Label9;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.Label9_Click);
				Label label = this._Label9;
				if (label != null)
				{
					label.Click -= eventHandler;
				}
				this._Label9 = value;
				label = this._Label9;
				if (label != null)
				{
					label.Click += eventHandler;
				}
			}
		}

		// Token: 0x170007A1 RID: 1953
		// (get) Token: 0x06001228 RID: 4648 RVA: 0x0000B3BB File Offset: 0x000097BB
		// (set) Token: 0x06001229 RID: 4649 RVA: 0x00172BF8 File Offset: 0x00170FF8
		private Label _Label12;
		internal virtual Label Label12
		{
			[CompilerGenerated]
			get
			{
				return this._Label12;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.Label12_Click);
				Label label = this._Label12;
				if (label != null)
				{
					label.Click -= eventHandler;
				}
				this._Label12 = value;
				label = this._Label12;
				if (label != null)
				{
					label.Click += eventHandler;
				}
			}
		}

		// Token: 0x170007A2 RID: 1954
		// (get) Token: 0x0600122A RID: 4650 RVA: 0x0000B3C5 File Offset: 0x000097C5
		// (set) Token: 0x0600122B RID: 4651 RVA: 0x00172C3C File Offset: 0x0017103C
		private Label _Label11;
		internal virtual Label Label11
		{
			[CompilerGenerated]
			get
			{
				return this._Label11;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.Label11_Click);
				Label label = this._Label11;
				if (label != null)
				{
					label.Click -= eventHandler;
				}
				this._Label11 = value;
				label = this._Label11;
				if (label != null)
				{
					label.Click += eventHandler;
				}
			}
		}

		// Token: 0x170007A3 RID: 1955
		// (get) Token: 0x0600122C RID: 4652 RVA: 0x0000B3CF File Offset: 0x000097CF
		// (set) Token: 0x0600122D RID: 4653 RVA: 0x00172C80 File Offset: 0x00171080
		private Label _Label10;
		internal virtual Label Label10
		{
			[CompilerGenerated]
			get
			{
				return this._Label10;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.Label10_Click);
				Label label = this._Label10;
				if (label != null)
				{
					label.Click -= eventHandler;
				}
				this._Label10 = value;
				label = this._Label10;
				if (label != null)
				{
					label.Click += eventHandler;
				}
			}
		}

		// Token: 0x170007A4 RID: 1956
		// (get) Token: 0x0600122E RID: 4654 RVA: 0x0000B3D9 File Offset: 0x000097D9
		// (set) Token: 0x0600122F RID: 4655 RVA: 0x00172CC4 File Offset: 0x001710C4
		private Label _Label15;
		internal virtual Label Label15
		{
			[CompilerGenerated]
			get
			{
				return this._Label15;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.Label15_Click);
				Label label = this._Label15;
				if (label != null)
				{
					label.Click -= eventHandler;
				}
				this._Label15 = value;
				label = this._Label15;
				if (label != null)
				{
					label.Click += eventHandler;
				}
			}
		}

		// Token: 0x170007A5 RID: 1957
		// (get) Token: 0x06001230 RID: 4656 RVA: 0x0000B3E3 File Offset: 0x000097E3
		// (set) Token: 0x06001231 RID: 4657 RVA: 0x00172D08 File Offset: 0x00171108
		private Label _Label14;
		internal virtual Label Label14
		{
			[CompilerGenerated]
			get
			{
				return this._Label14;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.Label14_Click);
				Label label = this._Label14;
				if (label != null)
				{
					label.Click -= eventHandler;
				}
				this._Label14 = value;
				label = this._Label14;
				if (label != null)
				{
					label.Click += eventHandler;
				}
			}
		}

		// Token: 0x170007A6 RID: 1958
		// (get) Token: 0x06001232 RID: 4658 RVA: 0x0000B3ED File Offset: 0x000097ED
		// (set) Token: 0x06001233 RID: 4659 RVA: 0x00172D4C File Offset: 0x0017114C
		private Label _Label13;
		internal virtual Label Label13
		{
			[CompilerGenerated]
			get
			{
				return this._Label13;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.Label13_Click);
				Label label = this._Label13;
				if (label != null)
				{
					label.Click -= eventHandler;
				}
				this._Label13 = value;
				label = this._Label13;
				if (label != null)
				{
					label.Click += eventHandler;
				}
			}
		}

		// Token: 0x170007A7 RID: 1959
		// (get) Token: 0x06001234 RID: 4660 RVA: 0x0000B3F7 File Offset: 0x000097F7
		// (set) Token: 0x06001235 RID: 4661 RVA: 0x00172D90 File Offset: 0x00171190
		private Label _Label16;
		internal virtual Label Label16
		{
			[CompilerGenerated]
			get
			{
				return this._Label16;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.Label16_Click);
				Label label = this._Label16;
				if (label != null)
				{
					label.Click -= eventHandler;
				}
				this._Label16 = value;
				label = this._Label16;
				if (label != null)
				{
					label.Click += eventHandler;
				}
			}
		}

		// Token: 0x170007A8 RID: 1960
		// (get) Token: 0x06001236 RID: 4662 RVA: 0x0000B401 File Offset: 0x00009801
		// (set) Token: 0x06001237 RID: 4663 RVA: 0x00172DD4 File Offset: 0x001711D4
		private Label _lblcodigoEmpresa;
		internal virtual Label lblcodigoEmpresa
		{
			[CompilerGenerated]
			get
			{
				return this._lblcodigoEmpresa;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.lblcodigoEmpresa_Click);
				Label label = this._lblcodigoEmpresa;
				if (label != null)
				{
					label.Click -= eventHandler;
				}
				this._lblcodigoEmpresa = value;
				label = this._lblcodigoEmpresa;
				if (label != null)
				{
					label.Click += eventHandler;
				}
			}
		}

		// Token: 0x170007A9 RID: 1961
		// (get) Token: 0x06001238 RID: 4664 RVA: 0x0000B40B File Offset: 0x0000980B
		// (set) Token: 0x06001239 RID: 4665 RVA: 0x00172E18 File Offset: 0x00171218
		private Label _lblfechaRegistro;
		internal virtual Label lblfechaRegistro
		{
			[CompilerGenerated]
			get
			{
				return this._lblfechaRegistro;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.lblfechaRegistro_Click);
				Label label = this._lblfechaRegistro;
				if (label != null)
				{
					label.Click -= eventHandler;
				}
				this._lblfechaRegistro = value;
				label = this._lblfechaRegistro;
				if (label != null)
				{
					label.Click += eventHandler;
				}
			}
		}

		// Token: 0x170007AA RID: 1962
		// (get) Token: 0x0600123A RID: 4666 RVA: 0x0000B415 File Offset: 0x00009815
		// (set) Token: 0x0600123B RID: 4667 RVA: 0x00172E5C File Offset: 0x0017125C
		private Label _lblid_licenciajc;
		internal virtual Label lblid_licenciajc
		{
			[CompilerGenerated]
			get
			{
				return this._lblid_licenciajc;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.lblid_licenciajc_Click);
				Label label = this._lblid_licenciajc;
				if (label != null)
				{
					label.Click -= eventHandler;
				}
				this._lblid_licenciajc = value;
				label = this._lblid_licenciajc;
				if (label != null)
				{
					label.Click += eventHandler;
				}
			}
		}

		// Token: 0x170007AB RID: 1963
		// (get) Token: 0x0600123C RID: 4668 RVA: 0x0000B41F File Offset: 0x0000981F
		// (set) Token: 0x0600123D RID: 4669 RVA: 0x00172EA0 File Offset: 0x001712A0
		private PictureBox _PictureBoxError;
		internal virtual PictureBox PictureBoxError
		{
			[CompilerGenerated]
			get
			{
				return this._PictureBoxError;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.PictureBoxError_Click);
				PictureBox pictureBox = this._PictureBoxError;
				if (pictureBox != null)
				{
					pictureBox.Click -= eventHandler;
				}
				this._PictureBoxError = value;
				pictureBox = this._PictureBoxError;
				if (pictureBox != null)
				{
					pictureBox.Click += eventHandler;
				}
			}
		}

		// Token: 0x170007AC RID: 1964
		// (get) Token: 0x0600123E RID: 4670 RVA: 0x0000B429 File Offset: 0x00009829
		// (set) Token: 0x0600123F RID: 4671 RVA: 0x00172EE4 File Offset: 0x001712E4
		private PictureBox _PictureBoxCorrecto;
		internal virtual PictureBox PictureBoxCorrecto
		{
			[CompilerGenerated]
			get
			{
				return this._PictureBoxCorrecto;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.PictureBoxCorrecto_Click);
				PictureBox pictureBox = this._PictureBoxCorrecto;
				if (pictureBox != null)
				{
					pictureBox.Click -= eventHandler;
				}
				this._PictureBoxCorrecto = value;
				pictureBox = this._PictureBoxCorrecto;
				if (pictureBox != null)
				{
					pictureBox.Click += eventHandler;
				}
			}
		}

		// Token: 0x170007AD RID: 1965
		// (get) Token: 0x06001240 RID: 4672 RVA: 0x0000B433 File Offset: 0x00009833
		// (set) Token: 0x06001241 RID: 4673 RVA: 0x00172F28 File Offset: 0x00171328
		private Label _lblbombresr;
		internal virtual Label lblbombresr
		{
			[CompilerGenerated]
			get
			{
				return this._lblbombresr;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.lblbombresr_Click);
				Label label = this._lblbombresr;
				if (label != null)
				{
					label.Click -= eventHandler;
				}
				this._lblbombresr = value;
				label = this._lblbombresr;
				if (label != null)
				{
					label.Click += eventHandler;
				}
			}
		}

		// Token: 0x170007AE RID: 1966
		// (get) Token: 0x06001242 RID: 4674 RVA: 0x0000B43D File Offset: 0x0000983D
		// (set) Token: 0x06001243 RID: 4675 RVA: 0x00172F6C File Offset: 0x0017136C
		private Label _lblrfc;
		internal virtual Label lblrfc
		{
			[CompilerGenerated]
			get
			{
				return this._lblrfc;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.lblrfc_Click);
				Label label = this._lblrfc;
				if (label != null)
				{
					label.Click -= eventHandler;
				}
				this._lblrfc = value;
				label = this._lblrfc;
				if (label != null)
				{
					label.Click += eventHandler;
				}
			}
		}

		// Token: 0x170007AF RID: 1967
		// (get) Token: 0x06001244 RID: 4676 RVA: 0x0000B447 File Offset: 0x00009847
		// (set) Token: 0x06001245 RID: 4677 RVA: 0x00172FB0 File Offset: 0x001713B0
		private PictureBox _PictureBoxModOK;
		internal virtual PictureBox PictureBoxModOK
		{
			[CompilerGenerated]
			get
			{
				return this._PictureBoxModOK;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.PictureBoxModOK_Click);
				PictureBox pictureBox = this._PictureBoxModOK;
				if (pictureBox != null)
				{
					pictureBox.Click -= eventHandler;
				}
				this._PictureBoxModOK = value;
				pictureBox = this._PictureBoxModOK;
				if (pictureBox != null)
				{
					pictureBox.Click += eventHandler;
				}
			}
		}

		// Token: 0x170007B0 RID: 1968
		// (get) Token: 0x06001246 RID: 4678 RVA: 0x0000B451 File Offset: 0x00009851
		// (set) Token: 0x06001247 RID: 4679 RVA: 0x00172FF4 File Offset: 0x001713F4
		private PictureBox _PictureBoxModCancelar;
		internal virtual PictureBox PictureBoxModCancelar
		{
			[CompilerGenerated]
			get
			{
				return this._PictureBoxModCancelar;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.PictureBoxModCancelar_Click);
				PictureBox pictureBox = this._PictureBoxModCancelar;
				if (pictureBox != null)
				{
					pictureBox.Click -= eventHandler;
				}
				this._PictureBoxModCancelar = value;
				pictureBox = this._PictureBoxModCancelar;
				if (pictureBox != null)
				{
					pictureBox.Click += eventHandler;
				}
			}
		}

		// Token: 0x170007B1 RID: 1969
		// (get) Token: 0x06001248 RID: 4680 RVA: 0x0000B45B File Offset: 0x0000985B
		// (set) Token: 0x06001249 RID: 4681 RVA: 0x00173038 File Offset: 0x00171438
		private Panel _PanelDatosLicencia;
		internal virtual Panel PanelDatosLicencia
		{
			[CompilerGenerated]
			get
			{
				return this._PanelDatosLicencia;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				PaintEventHandler paintEventHandler = new PaintEventHandler(this.PanelDatosLicencia_Paint);
				Panel panel = this._PanelDatosLicencia;
				if (panel != null)
				{
					panel.Paint -= paintEventHandler;
				}
				this._PanelDatosLicencia = value;
				panel = this._PanelDatosLicencia;
				if (panel != null)
				{
					panel.Paint += paintEventHandler;
				}
			}
		}

		// Token: 0x170007B2 RID: 1970
		// (get) Token: 0x0600124A RID: 4682 RVA: 0x0000B465 File Offset: 0x00009865
		// (set) Token: 0x0600124B RID: 4683 RVA: 0x0017307C File Offset: 0x0017147C
		private Label _Label22;
		internal virtual Label Label22
		{
			[CompilerGenerated]
			get
			{
				return this._Label22;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.Label22_Click);
				Label label = this._Label22;
				if (label != null)
				{
					label.Click -= eventHandler;
				}
				this._Label22 = value;
				label = this._Label22;
				if (label != null)
				{
					label.Click += eventHandler;
				}
			}
		}

		// Token: 0x170007B3 RID: 1971
		// (get) Token: 0x0600124C RID: 4684 RVA: 0x0000B46F File Offset: 0x0000986F
		// (set) Token: 0x0600124D RID: 4685 RVA: 0x001730C0 File Offset: 0x001714C0
		private Label _Label21;
		internal virtual Label Label21
		{
			[CompilerGenerated]
			get
			{
				return this._Label21;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.Label21_Click);
				Label label = this._Label21;
				if (label != null)
				{
					label.Click -= eventHandler;
				}
				this._Label21 = value;
				label = this._Label21;
				if (label != null)
				{
					label.Click += eventHandler;
				}
			}
		}

		// Token: 0x170007B4 RID: 1972
		// (get) Token: 0x0600124E RID: 4686 RVA: 0x0000B479 File Offset: 0x00009879
		// (set) Token: 0x0600124F RID: 4687 RVA: 0x00173104 File Offset: 0x00171504
		private Label _Label20;
		internal virtual Label Label20
		{
			[CompilerGenerated]
			get
			{
				return this._Label20;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.Label20_Click);
				Label label = this._Label20;
				if (label != null)
				{
					label.Click -= eventHandler;
				}
				this._Label20 = value;
				label = this._Label20;
				if (label != null)
				{
					label.Click += eventHandler;
				}
			}
		}

		// Token: 0x170007B5 RID: 1973
		// (get) Token: 0x06001250 RID: 4688 RVA: 0x0000B483 File Offset: 0x00009883
		// (set) Token: 0x06001251 RID: 4689 RVA: 0x00173148 File Offset: 0x00171548
		private Label _Label19;
		internal virtual Label Label19
		{
			[CompilerGenerated]
			get
			{
				return this._Label19;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.Label19_Click);
				Label label = this._Label19;
				if (label != null)
				{
					label.Click -= eventHandler;
				}
				this._Label19 = value;
				label = this._Label19;
				if (label != null)
				{
					label.Click += eventHandler;
				}
			}
		}

		// Token: 0x170007B6 RID: 1974
		// (get) Token: 0x06001252 RID: 4690 RVA: 0x0000B48D File Offset: 0x0000988D
		// (set) Token: 0x06001253 RID: 4691 RVA: 0x0017318C File Offset: 0x0017158C
		private Label _Label18;
		internal virtual Label Label18
		{
			[CompilerGenerated]
			get
			{
				return this._Label18;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.Label18_Click);
				Label label = this._Label18;
				if (label != null)
				{
					label.Click -= eventHandler;
				}
				this._Label18 = value;
				label = this._Label18;
				if (label != null)
				{
					label.Click += eventHandler;
				}
			}
		}

		// Token: 0x170007B7 RID: 1975
		// (get) Token: 0x06001254 RID: 4692 RVA: 0x0000B497 File Offset: 0x00009897
		// (set) Token: 0x06001255 RID: 4693 RVA: 0x001731D0 File Offset: 0x001715D0
		private Label _Label17;
		internal virtual Label Label17
		{
			[CompilerGenerated]
			get
			{
				return this._Label17;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.Label17_Click);
				Label label = this._Label17;
				if (label != null)
				{
					label.Click -= eventHandler;
				}
				this._Label17 = value;
				label = this._Label17;
				if (label != null)
				{
					label.Click += eventHandler;
				}
			}
		}

		// Token: 0x170007B8 RID: 1976
		// (get) Token: 0x06001256 RID: 4694 RVA: 0x0000B4A1 File Offset: 0x000098A1
		// (set) Token: 0x06001257 RID: 4695 RVA: 0x00173214 File Offset: 0x00171614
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

		// Token: 0x170007B9 RID: 1977
		// (get) Token: 0x06001258 RID: 4696 RVA: 0x0000B4AB File Offset: 0x000098AB
		// (set) Token: 0x06001259 RID: 4697 RVA: 0x00173258 File Offset: 0x00171658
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

		// Token: 0x170007BA RID: 1978
		// (get) Token: 0x0600125A RID: 4698 RVA: 0x0000B4B5 File Offset: 0x000098B5
		// (set) Token: 0x0600125B RID: 4699 RVA: 0x0017329C File Offset: 0x0017169C
		private TextBox _txtLicenciaID;
		internal virtual TextBox txtLicenciaID
		{
			[CompilerGenerated]
			get
			{
				return this._txtLicenciaID;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.txtLicenciaID_TextChanged);
				TextBox textBox = this._txtLicenciaID;
				if (textBox != null)
				{
					textBox.TextChanged -= eventHandler;
				}
				this._txtLicenciaID = value;
				textBox = this._txtLicenciaID;
				if (textBox != null)
				{
					textBox.TextChanged += eventHandler;
				}
			}
		}

		// Token: 0x170007BB RID: 1979
		// (get) Token: 0x0600125C RID: 4700 RVA: 0x0000B4BF File Offset: 0x000098BF
		// (set) Token: 0x0600125D RID: 4701 RVA: 0x001732E0 File Offset: 0x001716E0
		private TextBox _txtLicenciaCliente;
		internal virtual TextBox txtLicenciaCliente
		{
			[CompilerGenerated]
			get
			{
				return this._txtLicenciaCliente;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.txtLicenciaCliente_TextChanged);
				TextBox textBox = this._txtLicenciaCliente;
				if (textBox != null)
				{
					textBox.TextChanged -= eventHandler;
				}
				this._txtLicenciaCliente = value;
				textBox = this._txtLicenciaCliente;
				if (textBox != null)
				{
					textBox.TextChanged += eventHandler;
				}
			}
		}

		// Token: 0x170007BC RID: 1980
		// (get) Token: 0x0600125E RID: 4702 RVA: 0x0000B4C9 File Offset: 0x000098C9
		// (set) Token: 0x0600125F RID: 4703 RVA: 0x00173324 File Offset: 0x00171724
		private TextBox _txtLicenciaServidor;
		internal virtual TextBox txtLicenciaServidor
		{
			[CompilerGenerated]
			get
			{
				return this._txtLicenciaServidor;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.txtLicenciaServidor_TextChanged);
				TextBox textBox = this._txtLicenciaServidor;
				if (textBox != null)
				{
					textBox.TextChanged -= eventHandler;
				}
				this._txtLicenciaServidor = value;
				textBox = this._txtLicenciaServidor;
				if (textBox != null)
				{
					textBox.TextChanged += eventHandler;
				}
			}
		}

		// Token: 0x170007BD RID: 1981
		// (get) Token: 0x06001260 RID: 4704 RVA: 0x0000B4D3 File Offset: 0x000098D3
		// (set) Token: 0x06001261 RID: 4705 RVA: 0x00173368 File Offset: 0x00171768
		private TextBox _txtCodigoEmpresa;
		internal virtual TextBox txtCodigoEmpresa
		{
			[CompilerGenerated]
			get
			{
				return this._txtCodigoEmpresa;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.txtCodigoEmpresa_TextChanged);
				TextBox textBox = this._txtCodigoEmpresa;
				if (textBox != null)
				{
					textBox.TextChanged -= eventHandler;
				}
				this._txtCodigoEmpresa = value;
				textBox = this._txtCodigoEmpresa;
				if (textBox != null)
				{
					textBox.TextChanged += eventHandler;
				}
			}
		}

		// Token: 0x170007BE RID: 1982
		// (get) Token: 0x06001262 RID: 4706 RVA: 0x0000B4DD File Offset: 0x000098DD
		// (set) Token: 0x06001263 RID: 4707 RVA: 0x001733AC File Offset: 0x001717AC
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

		// Token: 0x170007BF RID: 1983
		// (get) Token: 0x06001264 RID: 4708 RVA: 0x0000B4E7 File Offset: 0x000098E7
		// (set) Token: 0x06001265 RID: 4709 RVA: 0x001733F0 File Offset: 0x001717F0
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

		// Token: 0x170007C0 RID: 1984
		// (get) Token: 0x06001266 RID: 4710 RVA: 0x0000B4F1 File Offset: 0x000098F1
		// (set) Token: 0x06001267 RID: 4711 RVA: 0x0000B4FB File Offset: 0x000098FB
		private GroupBox _GroupBoxEstacion;
		internal virtual GroupBox GroupBoxEstacion
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170007C1 RID: 1985
		// (get) Token: 0x06001268 RID: 4712 RVA: 0x0000B504 File Offset: 0x00009904
		// (set) Token: 0x06001269 RID: 4713 RVA: 0x0000B50E File Offset: 0x0000990E
		private Label _Label23;
		internal virtual Label Label23
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170007C2 RID: 1986
		// (get) Token: 0x0600126A RID: 4714 RVA: 0x0000B517 File Offset: 0x00009917
		// (set) Token: 0x0600126B RID: 4715 RVA: 0x0000B521 File Offset: 0x00009921
		private ComboBox _cboBaseDatos;
		internal virtual ComboBox cboBaseDatos
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170007C3 RID: 1987
		// (get) Token: 0x0600126C RID: 4716 RVA: 0x0000B52A File Offset: 0x0000992A
		// (set) Token: 0x0600126D RID: 4717 RVA: 0x00173434 File Offset: 0x00171834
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

		// Token: 0x170007C4 RID: 1988
		// (get) Token: 0x0600126E RID: 4718 RVA: 0x0000B534 File Offset: 0x00009934
		// (set) Token: 0x0600126F RID: 4719 RVA: 0x0000B53E File Offset: 0x0000993E
		private PictureBox _PictureBox2;
		internal virtual PictureBox PictureBox2
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170007C5 RID: 1989
		// (get) Token: 0x06001270 RID: 4720 RVA: 0x0000B547 File Offset: 0x00009947
		// (set) Token: 0x06001271 RID: 4721 RVA: 0x0000B551 File Offset: 0x00009951
		private PictureBox _PictureBox3;
		internal virtual PictureBox PictureBox3
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170007C6 RID: 1990
		// (get) Token: 0x06001272 RID: 4722 RVA: 0x0000B55A File Offset: 0x0000995A
		// (set) Token: 0x06001273 RID: 4723 RVA: 0x0000B564 File Offset: 0x00009964
		private TextBox _txtNombreArchivo;
		internal virtual TextBox txtNombreArchivo
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170007C7 RID: 1991
		// (get) Token: 0x06001274 RID: 4724 RVA: 0x0000B56D File Offset: 0x0000996D
		// (set) Token: 0x06001275 RID: 4725 RVA: 0x0000B577 File Offset: 0x00009977
		private Label _Label24;
		internal virtual Label Label24
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x06001276 RID: 4726 RVA: 0x00173478 File Offset: 0x00171878
		private void frmServConfig_Load(object sender, EventArgs e)
		{
			this.btnGuardarConexion.Enabled = false;
			this.txtNomServ.Enabled = true;
			this.GroupBoxBase_Modulo.Enabled = false;
			this.GroupBox_Adicionales.Enabled = false;
			DateTime now = DateTime.Now;
			this.PanelDatosLicencia.Visible = false;
			this.lblfechaRegistro.Text = now.ToString("yyyy-MM-dd HH:mm:ss");
			this.PictureBox2.Visible = false;
			this.PictureBox3.Visible = false;
			this.cboBaseDatos.Enabled = false;
			this.CheckBox1.Enabled = false;
			this.CheckBox2.Enabled = false;
			this.GroupBoxBase_Modulo.Enabled = false;
			this.GroupBoxEstacion.Enabled = false;
		}

		// Token: 0x06001277 RID: 4727 RVA: 0x00173540 File Offset: 0x00171940
		private void btnProbarConexion_Click(object sender, EventArgs e)
		{
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			SqlQuery sqlQuery = new SqlQuery();
			Tools.strConexionServerLocal = string.Concat(new string[]
			{
				"Server = ",
				this.txtNomServ.Text,
				"\\",
				this.txtInstancia.Text,
				";Min Pool Size=0;Max Pool Size=10024;Pooling=true;Database=",
				this.txtBaseDatos.Text,
				";User Id=",
				this.txtInicioSesion.Text,
				";Password=",
				this.txtContrasena.Text,
				";Connect Timeout=10;"
			});
			string strConexionServerLocal = Tools.strConexionServerLocal;
			Tools.strFile = Tools.strConexionServerLocal;
			bool flag = Conversions.ToBoolean(Tools.ConexionLocal());
			if (flag)
			{
				Interaction.MsgBox(("Conexión EXITOSA a la base de datos " + this.txtBaseDatos.Text) ?? "", MsgBoxStyle.OkOnly, "Conexión");
				this.PictureBoxCorrecto.Visible = true;
				this.PictureBoxError.Visible = false;
				this.GroupBoxBase_Modulo.Enabled = true;
				this.GroupBox_Adicionales.Enabled = true;
				this.txtID.Enabled = false;
				this.CheckBox1.Enabled = true;
				this.CheckBox2.Enabled = true;
				string text = "SELECT \r\n\tCHAR(65 + ROUND( RAND()* 25, 0)) +\r\n\tCHAR(65 + ROUND( RAND()* 25, 0)) +\r\n\tCHAR(65 + ROUND( RAND()* 25, 0)) +\r\n\tCHAR(65 + ROUND( RAND()* 25, 0)) +\r\n\tCHAR(65 + ROUND( RAND()* 25, 0)) +\r\n\tCHAR(48 + ROUND( RAND()* 9, 0)) +\r\n\tCHAR(48 + ROUND( RAND()* 9, 0)) +\r\n\tCHAR(48 + ROUND( RAND()* 9, 0)) +\r\n\tCHAR(48 + ROUND( RAND()* 9, 0)) +\r\n\tCHAR(48 + ROUND( RAND()* 9, 0)) +\r\n\tCHAR(48 + ROUND( RAND()* 9, 0)) as 'Codigo Empresa'";
				SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery.execReader(text);
				bool flag2 = sqlDataReader.Read();
				if (flag2)
				{
					string text2 = Conversions.ToString(sqlDataReader[0]);
					this.lblid_licenciajc.Text = text2;
					this.txtID.Text = this.lblid_licenciajc.Text;
				}
				text = "SELECT \r\n\tCHAR(65 + ROUND( RAND()* 25, 0)) +\r\n\tCHAR(65 + ROUND( RAND()* 25, 0)) +\r\n\tCHAR(65 + ROUND( RAND()* 25, 0)) +\r\n\tCHAR(48 + ROUND( RAND()* 9, 0)) +\r\n\tCHAR(48 + ROUND( RAND()* 9, 0)) as 'Codigo Empresa'";
				sqlDataReader = (SqlDataReader)sqlQuery.execReader(text);
				bool flag3 = sqlDataReader.Read();
				if (flag3)
				{
					string text3 = Conversions.ToString(sqlDataReader[0]);
					this.txtNombreArchivo.Text = text3.ToString();
				}
				text = "SELECT \r\n\tCHAR(65 + ROUND( RAND()* 25, 0)) +\r\n\tCHAR(65 + ROUND( RAND()* 25, 0)) +\r\n\tCHAR(65 + ROUND( RAND()* 25, 0)) +\r\n\tCHAR(65 + ROUND( RAND()* 25, 0)) +\r\n\tCHAR(65 + ROUND( RAND()* 25, 0)) +\r\n\tCHAR(48 + ROUND( RAND()* 9, 0)) +\r\n\tCHAR(48 + ROUND( RAND()* 9, 0)) +\r\n\tCHAR(48 + ROUND( RAND()* 9, 0)) +\r\n\tCHAR(48 + ROUND( RAND()* 9, 0)) +\r\n\tCHAR(48 + ROUND( RAND()* 9, 0)) as 'Codigo Empresa'";
				sqlDataReader = (SqlDataReader)sqlQuery.execReader(text);
				bool flag4 = sqlDataReader.Read();
				if (flag4)
				{
					string text4 = Conversions.ToString(sqlDataReader[0]);
					this.lblcodigoEmpresa.Text = text4;
				}
				text = "SELECT nombre from Empresas";
				sqlDataReader = (SqlDataReader)sqlQuery.execReader(text);
				bool flag5 = sqlDataReader.Read();
				if (flag5)
				{
					string text5 = Conversions.ToString(sqlDataReader[0]);
					this.lblbombresr.Text = Tools.Encriptar(text5.ToString().Trim());
				}
				text = "SELECT rfc FROM Empresas";
				sqlDataReader = (SqlDataReader)sqlQuery.execReader(text);
				bool flag6 = sqlDataReader.Read();
				if (flag6)
				{
					string text6 = Conversions.ToString(sqlDataReader[0]);
					this.lblrfc.Text = Tools.Encriptar(text6.ToString().Trim());
				}
				this.Button1.Enabled = false;
			}
			else
			{
				this.PictureBoxCorrecto.Visible = false;
				this.PictureBoxError.Visible = true;
				this.btnGuardarConexion.Enabled = false;
				Tools.strConexionServerLocal = strConexionServerLocal;
			}
		}

		// Token: 0x06001278 RID: 4728 RVA: 0x0000B580 File Offset: 0x00009980
		private void Button1_Click(object sender, EventArgs e)
		{
			Tools.setServer();
			this.txtNomServ.Text = Tools.strServerLocal;
			this.txtNomServ.Enabled = true;
		}

		// Token: 0x06001279 RID: 4729 RVA: 0x00173838 File Offset: 0x00171C38
		private void btnGuardarConexion_Click(object sender, EventArgs e)
		{
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			SqlQuery sqlQuery = new SqlQuery();
			string text = this.txtNombreArchivo.Text;
			DateTime now = DateTime.Now;
			bool @checked = this.CheckBox1.Checked;
			if (@checked)
			{
				Conn_Local.strConexionServerLocal_Local_Modulo_DBO = string.Concat(new string[]
				{
					"Server = ",
					this.txtNomServ.Text,
					"\\",
					this.txtInstancia.Text,
					";Min Pool Size=0;Max Pool Size=10024;Pooling=true;Database=",
					this.txtbaseDatos_Modulo.Text,
					";User Id=",
					this.txtInicioSesion.Text,
					";Password=",
					this.txtContrasena.Text,
					";Connect Timeout=10;"
				});
			}
			bool checked2 = this.CheckBox2.Checked;
			if (checked2)
			{
				Conn_Local.strConexionServerLocal_Local_Modulo_DBO = string.Concat(new string[]
				{
					"Server = ",
					this.txtNomServ.Text,
					"\\",
					this.txtInstancia.Text,
					";Min Pool Size=0;Max Pool Size=10024;Pooling=true;Database=",
					this.cboBaseDatos.Text,
					";User Id=",
					this.txtInicioSesion.Text,
					";Password=",
					this.txtContrasena.Text,
					";Connect Timeout=10;"
				});
			}
			bool flag = (Operators.CompareString(this.txtCte.Text, "", false) == 0) & (Operators.CompareString(this.txtID.Text, "", false) == 0);
			if (flag)
			{
				Interaction.MsgBox("Los campos Cliente e ID no pueden quedar vacíos.", MsgBoxStyle.OkOnly, null);
			}
			bool flag2 = Operators.CompareString(this.txtCte.Text, "", false) == 0;
			if (flag2)
			{
				Interaction.MsgBox("El campo Cliente no puede quedar vacío.", MsgBoxStyle.OkOnly, null);
			}
			bool flag3 = Operators.CompareString(this.txtID.Text, "", false) == 0;
			if (flag3)
			{
				Interaction.MsgBox("El campo ID no puede quedar vacío.", MsgBoxStyle.OkOnly, null);
			}
			bool flag4 = (Operators.CompareString(this.txtCte.Text, "", false) != 0) & (Operators.CompareString(this.txtID.Text, "", false) != 0);
			checked
			{
				if (flag4)
				{
					string text2 = "SELECT a from H";
					SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text2);
					bool hasRows = sqlDataReader.HasRows;
					if (hasRows)
					{
						while (sqlDataReader.Read())
						{
							text2 = "SELECT am from H";
							sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text2);
							bool hasRows2 = sqlDataReader.HasRows;
							if (hasRows2)
							{
								while (sqlDataReader.Read())
								{
									bool flag5 = sqlDataReader[0] == DBNull.Value;
									if (flag5)
									{
										try
										{
											text2 = "Update H set am = '" + Tools.Encriptar(this.txtCte.Text.Trim()) + "'";
											sqlQuery_Conn.execQuery_conn(text2);
										}
										catch (Exception ex)
										{
										}
									}
								}
							}
							Interaction.MsgBox("Estación configurada correctamente. El módulo se cerrará automáticamente\r\nVuelve a ejecutarlo.", MsgBoxStyle.OkOnly, null);
							string text3 = "d_" + text + ".txt";
							string[] array = new string[]
							{
								Tools.Encriptar(this.txtCte.Text + ";#####;" + Conn_Local.strConexionServerLocal_Local_Modulo_DBO + "######;").ToString().Trim(),
								Tools.Encriptar(Tools.strConexionServerLocal).ToString().Trim()
							};
							StreamWriter streamWriter = new StreamWriter(text3);
							int num = 0;
							do
							{
								streamWriter.WriteLine(array[num]);
								num++;
							}
							while (num <= 1);
							streamWriter.Close();
							base.Close();
						}
					}
					else
					{
						string text4 = "0";
						string text5 = "1";
						string text6 = "1";
						string text7 = "1";
						string text8 = "0";
						string text9 = "1";
						string text10 = "1";
						string text11 = "0";
						string text12 = "1";
						string text13 = "2029";
						string text14 = "0";
						string text15 = "1";
						string text16 = "1";
						string text17 = "0";
						string text18 = "ARCHIVO REAL";
						text2 = string.Concat(new string[]
						{
							"insert into H (a,g,h,n,i,o,s,t,u,v,w,y,z,aa,ab,ac,ad,ae,af,ag,ah,ai,aj,ak,al,am,an,ao) values ('",
							Tools.Encriptar(text4.ToString().Trim()),
							"','",
							Tools.Encriptar(text5.ToString().Trim()),
							"','",
							Tools.Encriptar(text6.ToString().Trim()),
							"','",
							Tools.Encriptar(text7.ToString().Trim()),
							"','",
							Tools.Encriptar(text8.ToString().Trim()),
							"','",
							Tools.Encriptar(text9.ToString().Trim()),
							"','",
							Tools.Encriptar(this.txtNomServ.Text.Trim()),
							"','",
							Tools.Encriptar(this.txtID.Text.Trim()),
							"','','','','','','",
							Tools.Encriptar(text10.ToString().Trim()),
							"','",
							Tools.Encriptar(text11.ToString().Trim()),
							"','",
							Tools.Encriptar(text12.ToString().Trim()),
							"','",
							Tools.Encriptar(text13.ToString().Trim()),
							"','",
							Tools.Encriptar(text14.ToString().Trim()),
							"','','",
							Tools.Encriptar(text15.ToString().Trim()),
							"','",
							Tools.Encriptar(text16.ToString().Trim()),
							"','",
							Tools.Encriptar(this.lblcodigoEmpresa.Text.Trim()),
							"' , '",
							this.lblbombresr.Text,
							"' , '",
							this.lblrfc.Text,
							"','','",
							Tools.Encriptar(this.txtCte.Text.Trim()),
							"','",
							Tools.Encriptar(text17.ToString().Trim()),
							"','",
							Tools.Encriptar(text18).ToString().Trim(),
							"')"
						});
						sqlQuery_Conn.execQuery_conn(text2);
						text2 = "IF not exists\r\n                                    (\r\n                                    SELECT *\r\n                                    FROM INFORMATION_SCHEMA.COLUMNS\r\n                                    WHERE COLUMN_NAME = 'sistema_envio' AND TABLE_NAME = 'cheques'\r\n                                    )\r\n                                    BEGIN\r\n                                      ALTER TABLE cheques ADD sistema_envio int not null default\u00a0('1')\r\n                                    END";
						sqlQuery.execQuery(text2);
						text2 = "INSERT INTO BB (a)\r\n                            values('')";
						sqlQuery_Conn.execQuery_conn(text2);
						text2 = "Insert Into C Values ( '" + Tools.Encriptar(Tools.strConexionServerLocal.ToString().Trim()) + "')";
						sqlQuery_Conn.execQuery_conn(text2);
						string text19 = "d_" + text + ".txt";
						string[] array2 = new string[]
						{
							Tools.Encriptar(this.txtCte.Text + ";#####;" + Conn_Local.strConexionServerLocal_Local_Modulo_DBO + "######;").ToString().Trim(),
							Tools.Encriptar(Tools.strConexionServerLocal).ToString().Trim()
						};
						StreamWriter streamWriter2 = new StreamWriter(text19);
						int num2 = 0;
						do
						{
							streamWriter2.WriteLine(array2[num2]);
							num2++;
						}
						while (num2 <= 1);
						streamWriter2.Close();
						this.Panel1.Visible = false;
						this.PanelDatosLicencia.Visible = true;
						this.txtLicenciaServidor.Text = this.txtNomServ.Text;
						this.txtLicenciaCliente.Text = this.txtCte.Text;
						this.txtLicenciaID.Text = this.txtID.Text;
						this.txtCodigoEmpresa.Text = this.lblcodigoEmpresa.Text;
						this.txtLicenciaServidor.Enabled = true;
						this.txtLicenciaCliente.Enabled = true;
						this.txtLicenciaID.Enabled = true;
						this.txtCodigoEmpresa.Enabled = true;
					}
					sqlDataReader.Close();
				}
			}
		}

		// Token: 0x0600127A RID: 4730 RVA: 0x0000B5A7 File Offset: 0x000099A7
		private void PictureBox1_Click(object sender, EventArgs e)
		{
			base.Close();
			MyProject.Forms.main.BtnServerConfig.BackColor = SystemColors.InactiveCaption;
		}

		// Token: 0x0600127B RID: 4731 RVA: 0x0017408C File Offset: 0x0017248C
		private void btnCrearDBO_Click(object sender, EventArgs e)
		{
			Conn_Local.strConexionServerLocal_Local_Modulo_DBO = string.Concat(new string[]
			{
				"Server = ",
				this.txtNomServ.Text,
				"\\",
				this.txtInstancia.Text,
				";Min Pool Size=0;Max Pool Size=10024;Pooling=True;Database=",
				this.txtbaseDatos_Modulo.Text,
				";User Id=",
				this.txtInicioSesion.Text,
				";Password=",
				this.txtContrasena.Text,
				";Connect Timeout=10;"
			});
			SqlConnection sqlConnection = new SqlConnection(string.Concat(new string[]
			{
				"Data Source=",
				this.txtNomServ.Text,
				" \\",
				this.txtInstancia.Text,
				";Initial Catalog=master;User Id=",
				this.txtInicioSesion.Text,
				";Password=",
				this.txtContrasena.Text,
				";Connect Timeout=10;"
			}));
			string text = ("CREATE database " + this.txtbaseDatos_Modulo.Text) ?? "";
			SqlCommand sqlCommand = new SqlCommand(text, sqlConnection);
			try
			{
				sqlCommand.Connection.Open();
				sqlCommand.ExecuteNonQuery();
				Interaction.MsgBox("La base de datos " + this.txtbaseDatos_Modulo.Text + " se creo correctamente!! ", MsgBoxStyle.OkOnly, null);
				this.PictureBoxModCancelar.Visible = false;
				this.PictureBoxModOK.Visible = true;
				sqlCommand.Connection.Close();
			}
			catch (Exception ex)
			{
				Interaction.MsgBox("La base de datos " + this.txtbaseDatos_Modulo.Text + " ya existe en el servidor , verifica el nombre o intenta con otro nombre! ", MsgBoxStyle.OkOnly, null);
				this.PictureBoxModCancelar.Visible = true;
				this.PictureBoxModOK.Visible = false;
				return;
			}
			try
			{
				SqlConnection sqlConnection2 = new SqlConnection(string.Concat(new string[]
				{
					"Data Source=",
					this.txtNomServ.Text,
					" \\",
					this.txtInstancia.Text,
					";Initial Catalog=",
					this.txtbaseDatos_Modulo.Text,
					";User Id=",
					this.txtInicioSesion.Text,
					";Password=",
					this.txtContrasena.Text,
					";Connect Timeout=10;"
				}));
				string text2 = "If OBJECT_ID('D', 'U') IS NOT NULL  \r\n                        Select * from D \r\n\t\t\r\n\r\n\t\r\n                        IF OBJECT_ID('D', 'U') IS NULL \r\n\r\n                       CREATE TABLE [dbo].[D](\r\n\t                    [a] [int] IDENTITY(1,1) NOT NULL,\r\n\t                    [b] [varchar](200) NULL,\r\n\t                    [c] [varchar](200) NULL,\r\n\t                    [d] [varchar](200) NULL,\r\n\t                    [e] [varchar](200) NULL,\r\n\t                    [f] [varchar](200) NULL,\r\n\t                    [g] [varchar](200) NULL)";
				sqlCommand = new SqlCommand(text2, sqlConnection2);
				sqlCommand.Connection.Open();
				sqlCommand.ExecuteNonQuery();
				sqlCommand.Connection.Close();
			}
			catch (Exception ex2)
			{
				Interaction.MsgBox("La tabla D ya existe en la base de datos.", MsgBoxStyle.OkOnly, null);
			}
			try
			{
				SqlConnection sqlConnection3 = new SqlConnection(string.Concat(new string[]
				{
					"Data Source=",
					this.txtNomServ.Text,
					"\\",
					this.txtInstancia.Text,
					";Initial Catalog=",
					this.txtbaseDatos_Modulo.Text,
					";User Id=",
					this.txtInicioSesion.Text,
					";Password=",
					this.txtContrasena.Text,
					";Connect Timeout=10;"
				}));
				string text3 = "IF OBJECT_ID('H', 'U') IS NOT NULL  \r\n                        Select * from H \r\n\t\t\r\n                        IF OBJECT_ID('H', 'U') IS NULL \r\n\r\n          CREATE TABLE [dbo].[H](\r\n\t[a] [varchar](200) NULL,\r\n\t[b] [varchar](200) NULL,\r\n\t[c] [varchar](200) NULL,\r\n\t[d] [varchar](200) NULL,\r\n\t[e] [varchar](200) NULL,\r\n\t[f] [varchar](200) NULL,\r\n\t[g] [varchar](200) NULL,\r\n\t[h] [varchar](200) NULL,\r\n\t[i] [varchar](200) NULL,\r\n\t[j] [varchar](200) NULL,\r\n\t[k] [varchar](200) NULL,\r\n\t[l] [varchar](200) NULL,\r\n\t[m] [varchar](200) NULL,\r\n\t[n] [varchar](200) NULL,\r\n\t[o] [varchar](200) NULL,\r\n\t[p] [varchar](200) NULL,\r\n\t[q] [varchar](200) NULL,\r\n\t[r] [varchar](200) NULL,\r\n\t[s] [varchar](200) NULL DEFAULT ((0)),\r\n\t[t] [varchar](300) NULL,\r\n\t[u] [varchar](200) NULL,\r\n\t[v] [varchar](200) NULL,\r\n\t[w] [varchar](200) NULL,\r\n\t[x] [varchar](200) NULL,\r\n\t[y] [varchar](200) NULL,\r\n\t[z] [varchar](200) NULL,\r\n\t[aa] [varchar](200) NULL,\r\n\t[ab] [varchar](200) NULL,\r\n\t[ac] [varchar](200) NULL,\r\n\t[ad] [varchar](200) NULL,\r\n\t[ae] [varchar](200) NULL,\r\n\t[af] [varchar](200) NULL,\r\n\t[ag] [varchar](200) NULL,\r\n\t[ah] [varchar](200) NULL,\r\n\t[ai] [varchar](200) NULL,\r\n\t[aj] [varchar](300) NULL,\r\n\t[ak] [varchar](300) NULL,\r\n    [al] [varchar](300) NULL,\r\n    [am] [varchar](300) NULL,\r\n    [an] [varchar](300) NULL,\r\n    [ao] [varchar](300) NULL)";
				sqlCommand = new SqlCommand(text3, sqlConnection3);
				sqlCommand.Connection.Open();
				sqlCommand.ExecuteNonQuery();
				sqlCommand.Connection.Close();
			}
			catch (Exception ex3)
			{
				Interaction.MsgBox("La tabla H ya existe en la base de datos", MsgBoxStyle.OkOnly, null);
			}
			try
			{
				SqlConnection sqlConnection4 = new SqlConnection(string.Concat(new string[]
				{
					"Data Source=",
					this.txtNomServ.Text,
					" \\",
					this.txtInstancia.Text,
					";Initial Catalog=",
					this.txtbaseDatos_Modulo.Text,
					";User Id=",
					this.txtInicioSesion.Text,
					";Password=",
					this.txtContrasena.Text,
					";Connect Timeout=10;"
				}));
				string text4 = "IF OBJECT_ID('G', 'U') IS NOT NULL  \r\n                        Select * from G   \r\n\t\t\r\n\r\n\t\r\n                        IF OBJECT_ID('G', 'U') IS NULL \r\n                       CREATE TABLE [dbo].[G](\r\n\t                    [a] [varchar](250) NOT NULL,\r\n\t                    [b] [varchar](50) NOT NULL,\r\n\t                    [c] [varchar](50) NOT NULL)";
				sqlCommand = new SqlCommand(text4, sqlConnection4);
				sqlCommand.Connection.Open();
				sqlCommand.ExecuteNonQuery();
				sqlCommand.Connection.Close();
			}
			catch (Exception ex4)
			{
				Interaction.MsgBox("La tabla G no se pudo crear en la base de datos. Contacta a tu administrador del sistema.", MsgBoxStyle.OkOnly, null);
			}
			try
			{
				SqlConnection sqlConnection5 = new SqlConnection(string.Concat(new string[]
				{
					"Data Source=",
					this.txtNomServ.Text,
					"\\",
					this.txtInstancia.Text,
					";Initial Catalog=",
					this.txtbaseDatos_Modulo.Text,
					";User Id=",
					this.txtInicioSesion.Text,
					";Password=",
					this.txtContrasena.Text,
					";Connect Timeout=10;"
				}));
				string text5 = "If OBJECT_ID('I', 'U') IS NOT NULL  \r\n                        Select * From I \r\n\r\n\r\n\r\n                        If OBJECT_ID('I', 'U') IS NULL \r\n\r\n                  CREATE TABLE [dbo].[I](\r\n\t[id] [int] IDENTITY(1,1) NOT NULL,\r\n\t[a] [datetime] NULL,\r\n\t[b] [datetime] NULL,\r\n\t[c] [datetime] NULL,\r\n\t[d] [varchar](50) NULL,\r\n\t[e] [varchar](50) NULL,\r\n\t[f] [varchar](50) NULL,\r\n\t[g] [varchar](50) NULL,\r\n\t[h] [varchar](50) NULL,\r\n\t[i] [varchar](50) NULL,\r\n\t[j] [varchar](50) NULL,\r\n\t[k] [varchar](50) NULL,\r\n\t[l] [varchar](50) NULL,\r\n\t[m] [varchar](50) NULL,\r\n\t[n] [varchar](50) NULL,\r\n\t[o] [varchar](50) NULL,\r\n\t[p] [varchar](50) NULL,\r\n\t[q] [varchar](50) NULL,\r\n\t[r] [varchar](50) NULL,\r\n\t[s] [varchar](50) NULL,\r\n\t[t] [varchar](50) NULL,\r\n\t[u] [varchar](50) NULL,\r\n\t[w] [varchar](100) NULL,\r\n    [x] [varchar](100) NULL)";
				sqlCommand = new SqlCommand(text5, sqlConnection5);
				sqlCommand.Connection.Open();
				sqlCommand.ExecuteNonQuery();
				sqlCommand.Connection.Close();
			}
			catch (Exception ex5)
			{
				Interaction.MsgBox("La tabla FP no se pudo crear en la base de datos. Contacta a tu administrador del sistema.", MsgBoxStyle.OkOnly, null);
			}
			try
			{
				SqlConnection sqlConnection6 = new SqlConnection(string.Concat(new string[]
				{
					"Data Source=",
					this.txtNomServ.Text,
					"\\",
					this.txtInstancia.Text,
					";Initial Catalog=",
					this.txtbaseDatos_Modulo.Text,
					";User Id=",
					this.txtInicioSesion.Text,
					";Password=",
					this.txtContrasena.Text,
					";Connect Timeout=10;"
				}));
				string text6 = "IF OBJECT_ID('K', 'U') IS NOT NULL  \r\n                        Select * from K  \r\n\r\n\r\n             IF OBJECT_ID('K', 'U') IS NULL \r\n\r\n           CREATE TABLE [dbo].[K](\r\n\t[a] [varchar](100) NULL,\r\n\t[b] [varchar](100) NULL,\r\n\t[c] [varchar](100) NULL,\r\n\t[d] [varchar](100) NULL,\r\n\t[e] [varchar](100) NULL,\r\n\t[f] [varchar](100) NULL,\r\n\t[g] [varchar](100) NULL,\r\n\t[h] [varchar](100) NULL,\r\n\t[i] [varchar](100) NULL,\r\n\t[j] [varchar](100) NULL,\r\n\t[k] [varchar](50) NULL,\r\n\t[l] [varchar](50) NULL,\r\n\t[m] [datetime] NULL)";
				sqlCommand = new SqlCommand(text6, sqlConnection6);
				sqlCommand.Connection.Open();
				sqlCommand.ExecuteNonQuery();
				sqlCommand.Connection.Close();
			}
			catch (Exception ex6)
			{
				Interaction.MsgBox("La tabla VentasModulo no se pudo crear en la base de datos. Contacta a tu administrador del sistema.", MsgBoxStyle.OkOnly, null);
			}
			try
			{
				SqlConnection sqlConnection7 = new SqlConnection(string.Concat(new string[]
				{
					"Data Source=",
					this.txtNomServ.Text,
					"\\",
					this.txtInstancia.Text,
					";Initial Catalog=",
					this.txtbaseDatos_Modulo.Text,
					";User Id=",
					this.txtInicioSesion.Text,
					";Password=",
					this.txtContrasena.Text,
					";Connect Timeout=10;"
				}));
				string text7 = "IF OBJECT_ID('J', 'U') IS NOT NULL  \r\n                        Select * from J  \r\n\r\n                            IF OBJECT_ID('J', 'U') IS NULL \r\n\r\n\r\n\r\n\r\n                           CREATE TABLE [dbo].[J](\r\n\t[a] [varchar](50) NULL,\r\n\t[b] [varchar](250) NULL,\r\n\t[c] [varchar](50) NULL,\r\n\t[d] [varchar](50) NULL,\r\n\t[e] [datetime] NULL)";
				sqlCommand = new SqlCommand(text7, sqlConnection7);
				sqlCommand.Connection.Open();
				sqlCommand.ExecuteNonQuery();
				sqlCommand.Connection.Close();
			}
			catch (Exception ex7)
			{
				Interaction.MsgBox("La tabla Pm no se pudo crear en la base de datos. Contacta a tu administrador del sistema.", MsgBoxStyle.OkOnly, null);
			}
			try
			{
				SqlConnection sqlConnection8 = new SqlConnection(string.Concat(new string[]
				{
					"Data Source=",
					this.txtNomServ.Text,
					"\\",
					this.txtInstancia.Text,
					";Initial Catalog=",
					this.txtbaseDatos_Modulo.Text,
					";User Id=",
					this.txtInicioSesion.Text,
					";Password=",
					this.txtContrasena.Text,
					";Connect Timeout=10;"
				}));
				string text8 = "IF OBJECT_ID('AA', 'U') IS NOT NULL  \r\n                        Select * from Aa  \r\n\r\n                            IF OBJECT_ID('AA', 'U') IS NULL \r\n\r\n\r\n                          CREATE TABLE [dbo].[AA](\r\n\t                        [a] [varchar](50) NULL,\r\n\t                        [b] [varchar](250) NULL,\r\n\t                        [c] [money] NULL,\r\n\t                        [d] [numeric](3, 0) NULL,\r\n\t                        [e] [datetime] NULL)";
				sqlCommand = new SqlCommand(text8, sqlConnection8);
				sqlCommand.Connection.Open();
				sqlCommand.ExecuteNonQuery();
				sqlCommand.Connection.Close();
			}
			catch (Exception ex8)
			{
				Interaction.MsgBox("La tabla Aa no se pudo crear en la base de datos. Contacta a tu administrador del sistema.", MsgBoxStyle.OkOnly, null);
			}
			try
			{
				SqlConnection sqlConnection9 = new SqlConnection(string.Concat(new string[]
				{
					"Data Source=",
					this.txtNomServ.Text,
					"\\",
					this.txtInstancia.Text,
					";Initial Catalog=",
					this.txtbaseDatos_Modulo.Text,
					";User Id=",
					this.txtInicioSesion.Text,
					";Password=",
					this.txtContrasena.Text,
					";Connect Timeout=10;"
				}));
				string text9 = "IF OBJECT_ID('E', 'U') IS NOT NULL  \r\n                        Select * from E  \r\n\r\n                            IF OBJECT_ID('E', 'U') IS NULL \r\n\r\n\r\n\r\n                         CREATE TABLE [dbo].[E](\r\n\t[a] [int] IDENTITY(1,1) NOT NULL,\r\n\t[b] [varchar](200) NULL,\r\n\t[c] [varchar](200) NULL,\r\n\t[d] [varchar](200) NULL,\r\n\t[e] [varchar](200) NULL,\r\n\t[f] [varchar](200) NULL,\r\n\t[g] [varchar](200) NULL,\r\n\t[h] [varchar](200) NULL,\r\n\t[i] [varchar](200) NULL,\r\n\t[j] [varchar](200) NULL,\r\n\t[k] [varchar](200) NULL,\r\n\t[l] [varchar](200) NULL,\r\n\t[m] [varchar](200) NULL,\r\n\t[n] [varchar](200) NULL,\r\n\t[o] [varchar](200) NULL,\r\n\t[p] [varchar](200) NULL,\r\n\t[q] [varchar](200) NULL,\r\n\t[r] [varchar](200) NULL,\r\n\t[s] [varchar](200) NULL,\r\n\t[t] [varchar](200) NULL,\r\n\t[u] [varchar](200) NULL,\r\n\t[w] [varchar](200) NULL,\r\n\t[x] [varchar](200) NULL)";
				sqlCommand = new SqlCommand(text9, sqlConnection9);
				sqlCommand.Connection.Open();
				sqlCommand.ExecuteNonQuery();
				sqlCommand.Connection.Close();
			}
			catch (Exception ex9)
			{
				Interaction.MsgBox("La tabla E no se pudo crear en la base de datos. Contacta a tu administrador del sistema.", MsgBoxStyle.OkOnly, null);
			}
			try
			{
				SqlConnection sqlConnection10 = new SqlConnection(string.Concat(new string[]
				{
					"Data Source=",
					this.txtNomServ.Text,
					"\\",
					this.txtInstancia.Text,
					";Initial Catalog=",
					this.txtbaseDatos_Modulo.Text,
					";User Id=",
					this.txtInicioSesion.Text,
					";Password=",
					this.txtContrasena.Text,
					";Connect Timeout=10;"
				}));
				string text10 = "IF OBJECT_ID('BB', 'U') IS NOT NULL  \r\n                        Select * from Bb   \r\n\t\t\r\n\r\n\t\r\n                        IF OBJECT_ID('BB', 'U') IS NULL \r\n\r\n                       CREATE TABLE [dbo].[BB](\r\n\t[a] [varchar](100) NULL,\r\n\t[b] [varchar](100) NULL,\r\n\t[c] [varchar](100) NULL,\r\n\t[d] [varchar](100) NULL,\r\n\t[e] [varchar](100) NULL,\r\n\t[f] [varchar](100) NULL,\r\n\t[g] [varchar](100) NULL,\r\n\t[h] [varchar](100) NULL,\r\n\t[i] [varchar](100) NULL,\r\n\t[j] [varchar](100) NULL,\r\n\t[k] [varchar](100) NULL,\r\n\t[l] [varchar](100) NULL,\r\n\t[m] [varchar](100) NULL,\r\n\t[n] [varchar](100) NULL,\r\n\t[o] [varchar](100) NULL,\r\n\t[p] [varchar](100) NULL)";
				sqlCommand = new SqlCommand(text10, sqlConnection10);
				sqlCommand.Connection.Open();
				sqlCommand.ExecuteNonQuery();
				sqlCommand.Connection.Close();
			}
			catch (Exception ex10)
			{
				Interaction.MsgBox("La tabla Bb no se pudo crear en la base de datos. Contacta a tu administrador del sistema.", MsgBoxStyle.OkOnly, null);
			}
			try
			{
				SqlConnection sqlConnection11 = new SqlConnection(string.Concat(new string[]
				{
					"Data Source=",
					this.txtNomServ.Text,
					"\\",
					this.txtInstancia.Text,
					";Initial Catalog=",
					this.txtbaseDatos_Modulo.Text,
					";User Id=",
					this.txtInicioSesion.Text,
					";Password=",
					this.txtContrasena.Text,
					";Connect Timeout=10;"
				}));
				string text11 = "If OBJECT_ID('F', 'U') IS NOT NULL  \r\n                        Select * from F   \r\n\t\t\r\n\r\n\t\r\n                        IF OBJECT_ID('F', 'U') IS NULL \r\n\r\n                                                CREATE TABLE [dbo].[F](\r\n\t                                            [a] [varchar](50) NULL,\r\n\t                                            [b] [varchar](50) NULL,\r\n\t                                            [c] [varchar](50) NULL,\r\n\t                                            [d] [varchar](50) NULL,\r\n\t                                            [e] [money] NULL,\r\n\t                                            [f] [varchar](50) NULL,\r\n\t                                            [g] [money] NULL,\r\n\t                                            [h] [money] NULL,\r\n\t                                            [i] [money] NULL,\r\n\t                                            [j] [int] NOT NULL DEFAULT (('0')),\r\n\t                                            [K] [int] NOT NULL DEFAULT (('0')))";
				sqlCommand = new SqlCommand(text11, sqlConnection11);
				sqlCommand.Connection.Open();
				sqlCommand.ExecuteNonQuery();
				sqlCommand.Connection.Close();
			}
			catch (Exception ex11)
			{
				Interaction.MsgBox("La tabla F no se pudo crear en la base de datos. Contacta a tu administrador del sistema.", MsgBoxStyle.OkOnly, null);
			}
			try
			{
				SqlConnection sqlConnection12 = new SqlConnection(string.Concat(new string[]
				{
					"Data Source=",
					this.txtNomServ.Text,
					"\\",
					this.txtInstancia.Text,
					";Initial Catalog=",
					this.txtbaseDatos_Modulo.Text,
					";User Id=",
					this.txtInicioSesion.Text,
					";Password=",
					this.txtContrasena.Text,
					";Connect Timeout=10;"
				}));
				string text12 = "If OBJECT_ID('C', 'U') IS NOT NULL  \r\n                        Select * from C   \r\n\t\t\r\n\r\n\t\r\n                        IF OBJECT_ID('C', 'U') IS NULL \r\n\r\n                        CREATE TABLE [dbo].[C](\r\n\t                    [a] [varchar](1000) NULL)";
				sqlCommand = new SqlCommand(text12, sqlConnection12);
				sqlCommand.Connection.Open();
				sqlCommand.ExecuteNonQuery();
				sqlCommand.Connection.Close();
			}
			catch (Exception ex12)
			{
				Interaction.MsgBox("La tabla C no se pudo crear en la base de datos. Contacta a tu administrador del sistema.", MsgBoxStyle.OkOnly, null);
			}
			try
			{
				SqlConnection sqlConnection13 = new SqlConnection(string.Concat(new string[]
				{
					"Data Source=",
					this.txtNomServ.Text,
					"\\",
					this.txtInstancia.Text,
					";Initial Catalog=",
					this.txtbaseDatos_Modulo.Text,
					";User Id=",
					this.txtInicioSesion.Text,
					";Password=",
					this.txtContrasena.Text,
					";Connect Timeout=10;"
				}));
				string text13 = "If OBJECT_ID('L', 'U') IS NOT NULL  \r\n                        Select * from L   \r\n\t\t\r\n\r\n\t\r\n                        IF OBJECT_ID('L', 'U') IS NULL \r\n\r\n                      CREATE TABLE [dbo].[L](\r\n\t                  [a] [varchar](200) NULL,\r\n\t                  [b] [varchar](200) NULL)";
				sqlCommand = new SqlCommand(text13, sqlConnection13);
				sqlCommand.Connection.Open();
				sqlCommand.ExecuteNonQuery();
				sqlCommand.Connection.Close();
			}
			catch (Exception ex13)
			{
				Interaction.MsgBox("La tabla L no se pudo crear en la base de datos. Contacta a tu administrador del sistema.", MsgBoxStyle.OkOnly, null);
			}
			try
			{
				SqlConnection sqlConnection14 = new SqlConnection(string.Concat(new string[]
				{
					"Data Source=",
					this.txtNomServ.Text,
					"\\",
					this.txtInstancia.Text,
					";Initial Catalog=",
					this.txtbaseDatos_Modulo.Text,
					";User Id=",
					this.txtInicioSesion.Text,
					";Password=",
					this.txtContrasena.Text,
					";Connect Timeout=10;"
				}));
				string text14 = "If OBJECT_ID('M', 'U') IS NOT NULL  \r\n                        Select * from M  \r\n\t\t\r\n\r\n\t\r\n                        IF OBJECT_ID('M', 'U') IS NULL \r\n\r\n                      CREATE TABLE [dbo].[M](\r\n\t[a] [varchar](100) NULL,\r\n\t[b] [varchar](100) NULL,\r\n\t[c] [varchar](100) NULL,\r\n\t[d] [varchar](100) NULL,\r\n\t[e] [varchar](100) NULL,\r\n\t[f] [varchar](100) NULL,\r\n\t[g] [varchar](100) NULL,\r\n\t[h] [varchar](100) NULL,\r\n\t[i] [varchar](100) NULL,\r\n\t[j] [varchar](100) NULL,\r\n\t[k] [varchar](100) NULL,\r\n\t[l] [varchar](100) NULL,\r\n\t[m] [varchar](100) NULL,\r\n\t[n] [varchar](100) NULL,\r\n\t[o] [varchar](100) NULL,\r\n\t[p] [varchar](100) NULL,\r\n\t[q] [varchar](100) NULL,\r\n\t[r] [varchar](100) NULL,\r\n\t[s] [varchar](100) NULL,\r\n\t[t] [varchar](100) NULL,\r\n\t[u] [varchar](100) NULL,\r\n\t[v] [varchar](100) NULL,\r\n\t[w] [varchar](100) NULL,\r\n\t[x] [varchar](100) NULL,\r\n\t[y] [varchar](100) NULL,\r\n\t[z] [varchar](100) NULL,\r\n\t[aa] [varchar](100) NULL)";
				sqlCommand = new SqlCommand(text14, sqlConnection14);
				sqlCommand.Connection.Open();
				sqlCommand.ExecuteNonQuery();
				sqlCommand.Connection.Close();
			}
			catch (Exception ex14)
			{
				Interaction.MsgBox("La tabla M no se pudo crear en la base de datos. Contacta a tu administrador del sistema.", MsgBoxStyle.OkOnly, null);
			}
			try
			{
				SqlConnection sqlConnection15 = new SqlConnection(string.Concat(new string[]
				{
					"Data Source=",
					this.txtNomServ.Text,
					"\\",
					this.txtInstancia.Text,
					";Initial Catalog=",
					this.txtbaseDatos_Modulo.Text,
					";User Id=",
					this.txtInicioSesion.Text,
					";Password=",
					this.txtContrasena.Text,
					";Connect Timeout=10;"
				}));
				string text15 = "If OBJECT_ID('FF', 'U') IS NOT NULL  \r\n                        Select * from FF   \r\n\t\t\r\n\r\n\t\r\n                        IF OBJECT_ID('FF', 'U') IS NULL \r\nCREATE TABLE [dbo].[FF](\r\n\t[a] [bigint] NULL,\r\n\t[b] [numeric](5, 0) NULL,\r\n\t[c] [varchar](8) NULL,\r\n\t[d] [numeric](14, 6) NULL,\r\n\t[e] [varchar](15) NULL,\r\n\t[f] [numeric](6, 2) NULL,\r\n\t[g] [money] NULL,\r\n\t[h] [numeric](5, 2) NULL,\r\n\t[i] [numeric](5, 2) NULL,\r\n\t[j] [numeric](5, 2) NULL,\r\n\t[k] [money] NULL,\r\n\t[l] [varchar](20) NULL,\r\n\t[m] [datetime] NULL,\r\n\t[n] [bit] NULL DEFAULT ((0)),\r\n\t[o] [numeric](1, 0) NULL,\r\n\t[p] [varchar](254) NULL,\r\n\t[q] [varchar](40) NULL,\r\n\t[r] [varchar](15) NULL,\r\n\t[s] [varchar](60) NULL,\r\n\t[t] [varchar](5) NULL,\r\n\t[u] [datetime] NULL,\r\n\t[w] [varchar](15) NULL,\r\n\t[x] [bit] NULL  DEFAULT ((0)),\r\n\t[y] [money] NULL,\r\n\t[z] [bit] NULL DEFAULT ((0)),\r\n\t[aa] [varchar](4) NULL,\r\n\t[bb] [varchar](1) NULL,\r\n\t[cc] [numeric](1, 0)   DEFAULT ((0)),\r\n\t[dd] [varchar](5) NULL,\r\n\t[ee] [varchar](16) NULL,\r\n\t[ff] [numeric](1, 0)  DEFAULT ((0)),\r\n\t[gg] [varchar](100) NULL,\r\n\t[hh] [datetime] NULL,\r\n\t[ii] [varchar](4) NULL,\r\n\t[jj] [int] NOT NULL DEFAULT ((1)),\r\n\t[kk] [bigint] NULL,\r\n\t[ll] [bit] NULL,\r\n\t[mm] [bit] NOT NULL DEFAULT ((0)),\r\n\t[nn] [int] NOT NULL DEFAULT ((-1)),\r\n\t[oo] [int] NOT NULL DEFAULT ('-1'),\r\n\t[pp] [numeric](7, 5) NOT NULL DEFAULT ('-1'),\r\n\t[qq] [numeric](7, 5) NOT NULL DEFAULT ('-1'),\r\n\t[rr] [bigint] NOT NULL DEFAULT ((0)),\r\n\t[ss] [int] NULL,\r\n\t[tt] [money] NULL,\r\n\t[uu] [money] NOT NULL DEFAULT ((0)),\r\n\t[ww] [varchar](50) NOT NULL DEFAULT (''),\r\n\t[xx] [varchar](50) NOT NULL DEFAULT (''),\r\n\t[yy] [money] NOT NULL DEFAULT ((0)),\r\n\t[zz] [varchar](250) NULL)";
				sqlCommand = new SqlCommand(text15, sqlConnection15);
				sqlCommand.Connection.Open();
				sqlCommand.ExecuteNonQuery();
				sqlCommand.Connection.Close();
			}
			catch (Exception ex15)
			{
				Interaction.MsgBox("La tabla FF no se pudo crear en la base de datos. Contacta a tu administrador del sistema.", MsgBoxStyle.OkOnly, null);
			}
			try
			{
				SqlConnection sqlConnection16 = new SqlConnection(string.Concat(new string[]
				{
					"Data Source=",
					this.txtNomServ.Text,
					"\\",
					this.txtInstancia.Text,
					";Initial Catalog=",
					this.txtbaseDatos_Modulo.Text,
					";User Id=",
					this.txtInicioSesion.Text,
					";Password=",
					this.txtContrasena.Text,
					";Connect Timeout=10;"
				}));
				string text16 = "If OBJECT_ID('N', 'U') IS NOT NULL  \r\n                        Select * from N \r\n\t\t\r\n\r\n\t\r\n                        IF OBJECT_ID('N', 'U') IS NULL \r\n                        CREATE TABLE [dbo].[N](\r\n\t                        [a] [varchar](50) NULL,\r\n\t                        [b] [varchar](50) NULL,\r\n                            [c] [varchar](50) NULL)";
				sqlCommand = new SqlCommand(text16, sqlConnection16);
				sqlCommand.Connection.Open();
				sqlCommand.ExecuteNonQuery();
				sqlCommand.Connection.Close();
			}
			catch (Exception ex16)
			{
				Interaction.MsgBox("La tabla N no se pudo crear en la base de datos. Contacta a tu administrador del sistema.", MsgBoxStyle.OkOnly, null);
			}
			this.btnGuardarConexion.Enabled = true;
			this.GroupBox_ConexionSQL.Enabled = false;
		}

		// Token: 0x0600127C RID: 4732 RVA: 0x000020A9 File Offset: 0x000004A9
		private void GroupBox2_Enter(object sender, EventArgs e)
		{
		}

		// Token: 0x0600127D RID: 4733 RVA: 0x00174FFC File Offset: 0x001733FC
		private void Button2_Click(object sender, EventArgs e)
		{
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			SqlQuery sqlQuery = new SqlQuery();
			string text = "IF not exists\r\n                                    (\r\n                                    SELECT *\r\n                                    FROM INFORMATION_SCHEMA.COLUMNS\r\n                                    WHERE COLUMN_NAME = 'sistema_envio' AND TABLE_NAME = 'cheques'\r\n                                    )\r\n                                    BEGIN\r\n                                      ALTER TABLE cheques ADD sistema_envio int not null default\u00a0('1')\r\n                                    END";
			sqlQuery.execQuery(text);
			MyProject.Forms.main.Icon = MyProject.Forms.gIco.Icon;
			Tools.EnableMenu();
			base.Close();
		}

		// Token: 0x0600127E RID: 4734 RVA: 0x000020A9 File Offset: 0x000004A9
		private void txtNomServ_TextChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x0600127F RID: 4735 RVA: 0x000020A9 File Offset: 0x000004A9
		private void Label1_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06001280 RID: 4736 RVA: 0x000020A9 File Offset: 0x000004A9
		private void txtBaseDatos_TextChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x06001281 RID: 4737 RVA: 0x000020A9 File Offset: 0x000004A9
		private void Label2_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06001282 RID: 4738 RVA: 0x000020A9 File Offset: 0x000004A9
		private void txtContrasena_TextChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x06001283 RID: 4739 RVA: 0x000020A9 File Offset: 0x000004A9
		private void Label4_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06001284 RID: 4740 RVA: 0x000020A9 File Offset: 0x000004A9
		private void txtInicioSesion_TextChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x06001285 RID: 4741 RVA: 0x000020A9 File Offset: 0x000004A9
		private void Label5_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06001286 RID: 4742 RVA: 0x000020A9 File Offset: 0x000004A9
		private void txtCte_TextChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x06001287 RID: 4743 RVA: 0x000020A9 File Offset: 0x000004A9
		private void PanelDatosLicencia_Paint(object sender, PaintEventArgs e)
		{
		}

		// Token: 0x06001288 RID: 4744 RVA: 0x000020A9 File Offset: 0x000004A9
		private void Label6_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06001289 RID: 4745 RVA: 0x000020A9 File Offset: 0x000004A9
		private void txtInstancia_TextChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x0600128A RID: 4746 RVA: 0x000020A9 File Offset: 0x000004A9
		private void Label7_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x0600128B RID: 4747 RVA: 0x000020A9 File Offset: 0x000004A9
		private void txtID_TextChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x0600128C RID: 4748 RVA: 0x000020A9 File Offset: 0x000004A9
		private void Label8_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x0600128D RID: 4749 RVA: 0x000020A9 File Offset: 0x000004A9
		private void GroupBoxBase_Modulo_Enter(object sender, EventArgs e)
		{
		}

		// Token: 0x0600128E RID: 4750 RVA: 0x000020A9 File Offset: 0x000004A9
		private void PictureBoxModOK_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x0600128F RID: 4751 RVA: 0x000020A9 File Offset: 0x000004A9
		private void PictureBoxModCancelar_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06001290 RID: 4752 RVA: 0x000020A9 File Offset: 0x000004A9
		private void Label15_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06001291 RID: 4753 RVA: 0x000020A9 File Offset: 0x000004A9
		private void txtbaseDatos_Modulo_TextChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x06001292 RID: 4754 RVA: 0x000020A9 File Offset: 0x000004A9
		private void PictureBoxError_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06001293 RID: 4755 RVA: 0x000020A9 File Offset: 0x000004A9
		private void PictureBoxCorrecto_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06001294 RID: 4756 RVA: 0x000020A9 File Offset: 0x000004A9
		private void Label14_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06001295 RID: 4757 RVA: 0x000020A9 File Offset: 0x000004A9
		private void Label13_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06001296 RID: 4758 RVA: 0x000020A9 File Offset: 0x000004A9
		private void Label12_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06001297 RID: 4759 RVA: 0x000020A9 File Offset: 0x000004A9
		private void Label11_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06001298 RID: 4760 RVA: 0x000020A9 File Offset: 0x000004A9
		private void Label10_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06001299 RID: 4761 RVA: 0x000020A9 File Offset: 0x000004A9
		private void Panel1_Paint(object sender, PaintEventArgs e)
		{
		}

		// Token: 0x0600129A RID: 4762 RVA: 0x000020A9 File Offset: 0x000004A9
		private void Label9_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x0600129B RID: 4763 RVA: 0x000020A9 File Offset: 0x000004A9
		private void lblid_licenciajc_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x0600129C RID: 4764 RVA: 0x000020A9 File Offset: 0x000004A9
		private void BackgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
		{
		}

		// Token: 0x0600129D RID: 4765 RVA: 0x000020A9 File Offset: 0x000004A9
		private void GroupBox_Adicionales_Enter(object sender, EventArgs e)
		{
		}

		// Token: 0x0600129E RID: 4766 RVA: 0x000020A9 File Offset: 0x000004A9
		private void Label16_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x0600129F RID: 4767 RVA: 0x000020A9 File Offset: 0x000004A9
		private void lblcodigoEmpresa_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x060012A0 RID: 4768 RVA: 0x000020A9 File Offset: 0x000004A9
		private void lblfechaRegistro_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x060012A1 RID: 4769 RVA: 0x000020A9 File Offset: 0x000004A9
		private void lblbombresr_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x060012A2 RID: 4770 RVA: 0x000020A9 File Offset: 0x000004A9
		private void lblrfc_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x060012A3 RID: 4771 RVA: 0x000020A9 File Offset: 0x000004A9
		private void Panel2_Paint(object sender, PaintEventArgs e)
		{
		}

		// Token: 0x060012A4 RID: 4772 RVA: 0x000020A9 File Offset: 0x000004A9
		private void txtLicenciaID_TextChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x060012A5 RID: 4773 RVA: 0x000020A9 File Offset: 0x000004A9
		private void txtLicenciaCliente_TextChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x060012A6 RID: 4774 RVA: 0x000020A9 File Offset: 0x000004A9
		private void txtLicenciaServidor_TextChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x060012A7 RID: 4775 RVA: 0x000020A9 File Offset: 0x000004A9
		private void txtCodigoEmpresa_TextChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x060012A8 RID: 4776 RVA: 0x000020A9 File Offset: 0x000004A9
		private void Label22_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x060012A9 RID: 4777 RVA: 0x000020A9 File Offset: 0x000004A9
		private void Label21_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x060012AA RID: 4778 RVA: 0x000020A9 File Offset: 0x000004A9
		private void Label20_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x060012AB RID: 4779 RVA: 0x000020A9 File Offset: 0x000004A9
		private void Label19_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x060012AC RID: 4780 RVA: 0x000020A9 File Offset: 0x000004A9
		private void Label18_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x060012AD RID: 4781 RVA: 0x000020A9 File Offset: 0x000004A9
		private void Label17_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x060012AE RID: 4782 RVA: 0x000020A9 File Offset: 0x000004A9
		private void Label3_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x060012AF RID: 4783 RVA: 0x00175050 File Offset: 0x00173450
		private void CheckBox2_CheckedChanged(object sender, EventArgs e)
		{
			bool @checked = this.CheckBox2.Checked;
			if (@checked)
			{
				this.cboBaseDatos.Enabled = false;
				this.GroupBoxEstacion.Enabled = true;
				this.cboBaseDatos.Items.Clear();
				SqlQuery sqlQuery = new SqlQuery();
				SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery.execReader("SELECT name from sys.databases");
				while (sqlDataReader.Read())
				{
					this.cboBaseDatos.Items.Add(sqlDataReader[0].ToString());
				}
				sqlDataReader.Close();
				this.cboBaseDatos.SelectedIndex = 0;
				this.cboBaseDatos.Enabled = true;
				this.GroupBoxBase_Modulo.Visible = false;
				this.GroupBoxEstacion.Visible = true;
				this.CheckBox2.Checked = true;
				this.CheckBox1.Checked = false;
			}
			bool flag = !this.CheckBox2.Checked;
			if (flag)
			{
				this.GroupBoxBase_Modulo.Visible = true;
				this.GroupBoxEstacion.Visible = false;
				this.CheckBox1.Checked = true;
				this.CheckBox2.Checked = false;
			}
		}

		// Token: 0x060012B0 RID: 4784 RVA: 0x00175180 File Offset: 0x00173580
		private void Button3_Click(object sender, EventArgs e)
		{
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			Conn_Local.strConexionServerLocal_Local_Modulo_DBO = string.Concat(new string[]
			{
				"Server = ",
				this.txtNomServ.Text,
				"\\",
				this.txtInstancia.Text,
				";Min Pool Size=0;Max Pool Size=10024;Pooling=true;Database=",
				this.cboBaseDatos.Text,
				";User Id=",
				this.txtInicioSesion.Text,
				";Password=",
				this.txtContrasena.Text,
				";Connect Timeout=10;"
			});
			string text = "SELECT a from H";
			SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
			bool hasRows = sqlDataReader.HasRows;
			if (hasRows)
			{
				while (sqlDataReader.Read())
				{
					this.PictureBox3.Visible = true;
					this.PictureBox2.Visible = false;
					try
					{
						text = "select t,am from H";
						sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
						bool hasRows2 = sqlDataReader.HasRows;
						if (hasRows2)
						{
							this.txtCte.Enabled = false;
							sqlDataReader.Read();
							string text2 = Conversions.ToString(sqlDataReader[0]);
							text2 = Tools.Desencriptar(text2.ToString().Trim());
							this.txtID.Text = text2;
							string text3 = Conversions.ToString(sqlDataReader[1]);
							text3 = Tools.Desencriptar(text3.ToString().Trim());
							this.txtCte.Text = text3;
							Interaction.MsgBox("Nombre de Empresa y ID Unico Descargados exitosamente!", MsgBoxStyle.OkOnly, null);
							this.btnGuardarConexion.Enabled = true;
							this.PictureBox3.Visible = true;
							this.PictureBox2.Visible = false;
						}
					}
					catch (Exception ex)
					{
						Interaction.MsgBox("El valor Empresa aun no se encuentra registrado en el servidor , actualiza el sistema en el servidor e intenta nuevamente!", MsgBoxStyle.OkOnly, null);
						MyProject.Forms.main.Close();
					}
				}
			}
			else
			{
				Interaction.MsgBox("Conexion a base de datos " + this.cboBaseDatos.Text + ", INCORRECTA , INTENTA NUEVA MENTE!", MsgBoxStyle.OkOnly, null);
				this.PictureBox2.Visible = true;
				this.PictureBox3.Visible = false;
			}
			sqlDataReader.Close();
		}

		// Token: 0x060012B1 RID: 4785 RVA: 0x001753C0 File Offset: 0x001737C0
		private void CheckBox1_CheckedChanged(object sender, EventArgs e)
		{
			bool @checked = this.CheckBox1.Checked;
			if (@checked)
			{
				this.GroupBoxBase_Modulo.Visible = true;
				this.GroupBoxEstacion.Visible = false;
				this.GroupBoxBase_Modulo.Enabled = true;
				this.GroupBoxEstacion.Enabled = true;
				this.CheckBox2.Checked = false;
			}
			bool flag = !this.CheckBox1.Checked;
			if (flag)
			{
				this.GroupBoxBase_Modulo.Visible = false;
				this.GroupBoxEstacion.Visible = true;
				this.CheckBox2.Checked = true;
				this.CheckBox1.Checked = false;
				this.GroupBoxBase_Modulo.Enabled = true;
				this.GroupBoxEstacion.Enabled = true;
			}
		}

		// Token: 0x04000860 RID: 2144
		private MySqlConnection MySqlConRemoto;

		// Token: 0x04000861 RID: 2145
		private MySqlCommand MySqlCmdRemoto;

		// Token: 0x04000862 RID: 2146
		private MySqlDataReader MySqlDRremoto;
	}
}


