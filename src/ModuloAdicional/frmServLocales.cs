using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace ModuloAdicional
{
	// Token: 0x0200002C RID: 44
	[DesignerGenerated]
	public partial class frmServLocales : Form
	{
		// Token: 0x06001443 RID: 5187 RVA: 0x0000C07B File Offset: 0x0000A47B
		public frmServLocales()
		{
			base.Load += this.frmServLocales_Load;
			this.InitializeComponent();
			Theme.Apply(this);
		}

		// Token: 0x1700085E RID: 2142
		// (get) Token: 0x06001446 RID: 5190 RVA: 0x0000C09B File Offset: 0x0000A49B
		// (set) Token: 0x06001447 RID: 5191 RVA: 0x00186C68 File Offset: 0x00185068
		private DataGridView _dgvServidores;
		internal virtual DataGridView dgvServidores
		{
			[CompilerGenerated]
			get
			{
				return this._dgvServidores;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				DataGridViewCellEventHandler dataGridViewCellEventHandler = new DataGridViewCellEventHandler(this.dgvServidores_CellContentClick);
				DataGridViewCellMouseEventHandler dataGridViewCellMouseEventHandler = new DataGridViewCellMouseEventHandler(this.dgvServidores_CellMouseDoubleClick);
				DataGridView dataGridView = this._dgvServidores;
				if (dataGridView != null)
				{
					dataGridView.CellContentClick -= dataGridViewCellEventHandler;
					dataGridView.CellMouseDoubleClick -= dataGridViewCellMouseEventHandler;
				}
				this._dgvServidores = value;
				dataGridView = this._dgvServidores;
				if (dataGridView != null)
				{
					dataGridView.CellContentClick += dataGridViewCellEventHandler;
					dataGridView.CellMouseDoubleClick += dataGridViewCellMouseEventHandler;
				}
			}
		}

		// Token: 0x1700085F RID: 2143
		// (get) Token: 0x06001448 RID: 5192 RVA: 0x0000C0A5 File Offset: 0x0000A4A5
		// (set) Token: 0x06001449 RID: 5193 RVA: 0x0000C0AF File Offset: 0x0000A4AF
		private Label _Label1;
		internal virtual Label Label1
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x0600144A RID: 5194 RVA: 0x000020A9 File Offset: 0x000004A9
		private void frmServLocales_Load(object sender, EventArgs e)
		{
		}

		// Token: 0x0600144B RID: 5195 RVA: 0x00186CC8 File Offset: 0x001850C8
		public object inicializa(string[] strServName, string[] strInstanceName)
		{
			this.dgvServidores.ColumnCount = 1;
			this.dgvServidores.Columns[0].Name = "Servidor";
			this.dgvServidores.Columns[0].Width = 200;
			checked
			{
				int num = strServName.Count<string>() - 2;
				for (int i = 0; i <= num; i++)
				{
					this.dgvServidores.Rows.Add(new object[] { strServName[i] });
				}
				base.ShowDialog();
				return this.strServNameAux;
			}
		}

		// Token: 0x0600144C RID: 5196 RVA: 0x000020A9 File Offset: 0x000004A9
		private void dgvServidores_CellContentClick(object sender, DataGridViewCellEventArgs e)
		{
		}

		// Token: 0x0600144D RID: 5197 RVA: 0x00186D60 File Offset: 0x00185160
		private void dgvServidores_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
		{
			bool flag = e.RowIndex >= 0 && e.ColumnIndex >= 0;
			if (flag)
			{
				int rowIndex = e.RowIndex;
				this.strServNameAux = this.dgvServidores.Rows[Conversions.ToInteger(rowIndex.ToString())].Cells[0].Value.ToString();
				base.Close();
			}
		}

		// Token: 0x0400090C RID: 2316
		private string strServNameAux;
	}
}

