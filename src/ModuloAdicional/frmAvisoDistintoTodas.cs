using System;
using System.ComponentModel;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace ModuloAdicional
{
	// Token: 0x02000003 RID: 3
	[DesignerGenerated]
	public partial class frmAvisoDistintoTodas : Form
	{
		// Token: 0x06000005 RID: 5 RVA: 0x00002000 File Offset: 0x00000400
		public frmAvisoDistintoTodas()
		{
			base.Load += this.frmAvisoDistintoTodas_Load;
			this.InitializeComponent();
			Theme.Apply(this);
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000008 RID: 8 RVA: 0x00002020 File Offset: 0x00000420
		// (set) Token: 0x06000009 RID: 9 RVA: 0x0000202A File Offset: 0x0000042A
		private Panel _Panel1;
		internal virtual Panel Panel1
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x0600000A RID: 10 RVA: 0x00002033 File Offset: 0x00000433
		// (set) Token: 0x0600000B RID: 11 RVA: 0x0000203D File Offset: 0x0000043D
		private Label _Label1;
		internal virtual Label Label1
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x0600000C RID: 12 RVA: 0x00002046 File Offset: 0x00000446
		// (set) Token: 0x0600000D RID: 13 RVA: 0x00002050 File Offset: 0x00000450
		private Panel _Panel2;
		internal virtual Panel Panel2
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600000E RID: 14 RVA: 0x00002059 File Offset: 0x00000459
		// (set) Token: 0x0600000F RID: 15 RVA: 0x0000E434 File Offset: 0x0000C834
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

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000010 RID: 16 RVA: 0x00002063 File Offset: 0x00000463
		// (set) Token: 0x06000011 RID: 17 RVA: 0x0000E478 File Offset: 0x0000C878
		private TextBox _txtSerie;
		internal virtual TextBox txtSerie
		{
			[CompilerGenerated]
			get
			{
				return this._txtSerie;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.txtSerie_TextChanged);
				TextBox textBox = this._txtSerie;
				if (textBox != null)
				{
					textBox.TextChanged -= eventHandler;
				}
				this._txtSerie = value;
				textBox = this._txtSerie;
				if (textBox != null)
				{
					textBox.TextChanged += eventHandler;
				}
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000012 RID: 18 RVA: 0x0000206D File Offset: 0x0000046D
		// (set) Token: 0x06000013 RID: 19 RVA: 0x00002077 File Offset: 0x00000477
		private TextBox _txtFolio;
		internal virtual TextBox txtFolio
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000014 RID: 20 RVA: 0x00002080 File Offset: 0x00000480
		// (set) Token: 0x06000015 RID: 21 RVA: 0x0000208A File Offset: 0x0000048A
		private Label _Label2;
		internal virtual Label Label2
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x06000016 RID: 22 RVA: 0x0000E4BC File Offset: 0x0000C8BC
		public void ObtenerFOlios()
		{
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			string text = "SELECT f , al FROM H";
			SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
			bool hasRows = sqlDataReader.HasRows;
			if (hasRows)
			{
				while (sqlDataReader.Read())
				{
					string text2 = Tools.Desencriptar(sqlDataReader[1].ToString().Trim());
					string text3 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
					this.txtSerie.Text = text2;
					this.txtFolio.Text = text3;
				}
			}
			sqlDataReader.Close();
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00002093 File Offset: 0x00000493
		private void frmAvisoDistintoTodas_Load(object sender, EventArgs e)
		{
			this.ObtenerFOlios();
			this.Label2.Focus();
		}

		// Token: 0x06000018 RID: 24 RVA: 0x0000E554 File Offset: 0x0000C954
		private void btnAplicar_Click(object sender, EventArgs e)
		{
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			string text = this.txtSerie.Text;
			string text2 = this.txtFolio.Text;
			string text3 = string.Concat(new string[]
			{
				"Update H set f = '",
				Tools.Encriptar(text2.ToString().Trim()),
				"' , al='",
				Tools.Encriptar(text.ToString().Trim()),
				"'"
			});
			sqlQuery_Conn.execQuery_conn(text3);
			this.txtFolio.Clear();
			this.txtFolio.Clear();
			base.Close();
		}

		// Token: 0x06000019 RID: 25 RVA: 0x000020A9 File Offset: 0x000004A9
		private void txtSerie_TextChanged(object sender, EventArgs e)
		{
		}
	}
}

