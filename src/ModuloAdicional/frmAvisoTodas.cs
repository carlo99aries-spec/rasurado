using System;
using System.Collections;
using System.ComponentModel;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace ModuloAdicional
{
	// Token: 0x02000004 RID: 4
	[DesignerGenerated]
	public partial class frmAvisoTodas : Form
	{
		// Token: 0x0600001A RID: 26 RVA: 0x000020AC File Offset: 0x000004AC
		public frmAvisoTodas()
		{
			base.Load += this.frmAvisoTodas_Load;
			this.InitializeComponent();
			Theme.Apply(this);
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x0600001D RID: 29 RVA: 0x000020CC File Offset: 0x000004CC
		// (set) Token: 0x0600001E RID: 30 RVA: 0x000020D6 File Offset: 0x000004D6
		private Panel _Panel1;
		internal virtual Panel Panel1
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x0600001F RID: 31 RVA: 0x000020DF File Offset: 0x000004DF
		// (set) Token: 0x06000020 RID: 32 RVA: 0x000020E9 File Offset: 0x000004E9
		private Label _Label1;
		internal virtual Label Label1
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000021 RID: 33 RVA: 0x000020F2 File Offset: 0x000004F2
		// (set) Token: 0x06000022 RID: 34 RVA: 0x000020FC File Offset: 0x000004FC
		private Panel _Panel2;
		internal virtual Panel Panel2
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000023 RID: 35 RVA: 0x00002105 File Offset: 0x00000505
		// (set) Token: 0x06000024 RID: 36 RVA: 0x0000210F File Offset: 0x0000050F
		private DataGridView _DataGridFoliosRenumerar;
		internal virtual DataGridView DataGridFoliosRenumerar
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000025 RID: 37 RVA: 0x00002118 File Offset: 0x00000518
		// (set) Token: 0x06000026 RID: 38 RVA: 0x0000ECF0 File Offset: 0x0000D0F0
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

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000027 RID: 39 RVA: 0x00002122 File Offset: 0x00000522
		// (set) Token: 0x06000028 RID: 40 RVA: 0x0000212C File Offset: 0x0000052C
		private Label _Label2;
		internal virtual Label Label2
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00002135 File Offset: 0x00000535
		private void frmAvisoTodas_Load(object sender, EventArgs e)
		{
			this.ObtenerFOlios();
		}

		// Token: 0x0600002A RID: 42 RVA: 0x0000ED34 File Offset: 0x0000D134
		private void iniciaGriSeriesFolios()
		{
			DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn = new DataGridViewCheckBoxColumn();
			this.DataGridFoliosRenumerar.Rows.Clear();
			this.DataGridFoliosRenumerar.ColumnCount = 2;
			this.DataGridFoliosRenumerar.Columns[0].Name = "Serie";
			this.DataGridFoliosRenumerar.Columns[0].Visible = true;
			this.DataGridFoliosRenumerar.Columns[0].ReadOnly = true;
			this.DataGridFoliosRenumerar.Columns[0].Width = 60;
			this.DataGridFoliosRenumerar.Columns[1].Name = "Folio";
			this.DataGridFoliosRenumerar.Columns[1].Width = 118;
			this.DataGridFoliosRenumerar.Columns[1].ReadOnly = false;
			this.DataGridFoliosRenumerar.DefaultCellStyle.Font = new Font("Microsoft Sans Serif", 10f, FontStyle.Bold);
		}

		// Token: 0x0600002B RID: 43 RVA: 0x0000EE3C File Offset: 0x0000D23C
		public void ObtenerFOlios()
		{
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			string text = "SELECT a , b FROM L";
			SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
			bool hasRows = sqlDataReader.HasRows;
			if (hasRows)
			{
				this.iniciaGriSeriesFolios();
				while (sqlDataReader.Read())
				{
					string text2 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
					string text3 = Tools.Desencriptar(sqlDataReader[1].ToString().Trim());
					this.DataGridFoliosRenumerar.Rows.Add(new object[] { text2, text3 });
				}
			}
			sqlDataReader.Close();
			this.DataGridFoliosRenumerar.ClearSelection();
		}

		// Token: 0x0600002C RID: 44 RVA: 0x0000EEEC File Offset: 0x0000D2EC
		private void btnAplicar_Click(object sender, EventArgs e)
		{
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			string text = "DELETE FROM L";
			sqlQuery_Conn.execQuery_conn(text);
			try
			{
				foreach (object obj in ((IEnumerable)this.DataGridFoliosRenumerar.Rows))
				{
					DataGridViewRow dataGridViewRow = (DataGridViewRow)obj;
					string text2 = Conversions.ToString(dataGridViewRow.Cells["Serie"].Value);
					string text3 = Conversions.ToString(dataGridViewRow.Cells["Folio"].Value);
					text = string.Concat(new string[]
					{
						"INSERT INTO L VALUES ('",
						Tools.Encriptar(text2),
						"','",
						Tools.Encriptar(text3),
						"')"
					});
					sqlQuery_Conn.execQuery_conn(text);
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
			base.Close();
		}
	}
}



