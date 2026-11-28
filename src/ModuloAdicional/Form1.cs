using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace ModuloAdicional
{
	// Token: 0x0200000A RID: 10
	[DesignerGenerated]
	public partial class Form1 : Form
	{
		// Token: 0x0600005C RID: 92 RVA: 0x0000F114 File Offset: 0x0000D514
		public Form1()
		{
			base.Load += this.Form1_Load;
			this.sc = new SplitContainer();
			this.b1 = new Button();
			this.b2 = new Button();
			this.DGV = new DataGridView();
			this.tb1 = new TextBox();
			this.matchColour = Color.Red;
			this.unmatchColour = Color.White;
			this.table = new DataTable();
			this.view = new DataView(this.table);
			this.InitializeComponent();
			Theme.Apply(this);
		}

		// Token: 0x0600005F RID: 95 RVA: 0x0000F268 File Offset: 0x0000D668
		private void Form1_Load(object sender, EventArgs e)
		{
			this.sc.Dock = DockStyle.Fill;
			this.sc.Orientation = Orientation.Horizontal;
			this.sc.SplitterDistance = 210;
			this.sc.FixedPanel = FixedPanel.Panel2;
			this.sc.IsSplitterFixed = true;
			base.Controls.Add(this.sc);
			this.tb1.Location = new Point(20, 0);
			checked
			{
				this.b1.Location = new Point(this.tb1.Right + 10, this.tb1.Top);
				this.tb1.Font = new Font("Ariel", 12f);
				this.tb1.BackColor = Color.LightGray;
				this.b1.Text = "Match";
				this.b2.Text = "Sort";
				this.b2.Location = new Point(this.b1.Right + 8, this.b1.Top);
				this.sc.Panel2.Controls.AddRange(new Control[] { this.tb1, this.b1, this.b2 });
				this.b1.Click += this.b1_Click;
				this.b2.Click += this.sortDGV;
				this.table.Columns.Add("One");
				this.table.Columns.Add("Two");
				this.table.Columns.Add("Three");
				this.table.Rows.Add(new object[] { "A1", "1", "ccc" });
				this.table.Rows.Add(new object[] { "B1", "1", "fff" });
				this.table.Rows.Add(new object[] { "A2", "2", "ccc" });
				this.table.Rows.Add(new object[] { "B2", "2", "fff" });
				this.table.Rows.Add(new object[] { "A11", "2", "ccc" });
				this.table.Rows.Add(new object[] { "B11", "2", "fff" });
				this.table.Rows.Add(new object[] { "A20", "2", "ccc" });
				this.table.Rows.Add(new object[] { "B20", "2", "fff" });
				this.table.Rows.Add(new object[] { "A101", "2", "ccc" });
				this.table.Rows.Add(new object[] { "B101", "2", "fff" });
				this.view = this.table.DefaultView;
				this.DGV.DataSource = this.view;
				this.DGV.Font = new Font("Ariel", 12f);
				this.DGV.Dock = DockStyle.Fill;
				this.sc.Panel1.Controls.Add(this.DGV);
				this.DGV.Columns[2].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
			}
		}

		// Token: 0x06000060 RID: 96 RVA: 0x000022D6 File Offset: 0x000006D6
		private void sortDGV(object sender, EventArgs e)
		{
			this.view.Sort = "One asc, two asc";
		}

		// Token: 0x06000061 RID: 97 RVA: 0x0000F684 File Offset: 0x0000DA84
		private void b1_Click(object sender, EventArgs e)
		{
			checked
			{
				int num = this.DGV.RowCount - 1;
				for (int i = 0; i <= num; i++)
				{
					DataGridViewRow dataGridViewRow = this.DGV.Rows[i];
					try
					{
						foreach (object obj in dataGridViewRow.Cells)
						{
							DataGridViewCell dataGridViewCell = (DataGridViewCell)obj;
							bool flag = !dataGridViewRow.IsNewRow;
							if (flag)
							{
								bool flag2 = Operators.CompareString(dataGridViewCell.Value.ToString().ToLower(), this.tb1.Text.ToLower(), false) == 0;
								if (flag2)
								{
									dataGridViewCell.Style.BackColor = this.matchColour;
								}
								else
								{
									dataGridViewCell.Style.BackColor = this.unmatchColour;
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
			}
		}

		// Token: 0x04000028 RID: 40
		private SplitContainer sc;

		// Token: 0x04000029 RID: 41
		private Button b1;

		// Token: 0x0400002A RID: 42
		private Button b2;

		// Token: 0x0400002B RID: 43
		private DataGridView DGV;

		// Token: 0x0400002C RID: 44
		private TextBox tb1;

		// Token: 0x0400002D RID: 45
		private Color matchColour;

		// Token: 0x0400002E RID: 46
		private Color unmatchColour;

		// Token: 0x0400002F RID: 47
		private DataTable table;

		// Token: 0x04000030 RID: 48
		private DataView view;
	}
}


