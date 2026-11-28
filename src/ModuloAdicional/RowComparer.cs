using System;
using System.Collections;
using System.Windows.Forms;

namespace ModuloAdicional
{
	// Token: 0x0200003B RID: 59
	public class RowComparer : IComparer
	{
		// Token: 0x060014E9 RID: 5353 RVA: 0x00187570 File Offset: 0x00185970
		public RowComparer(SortOrder sortOrder)
		{
			this.sortOrderModifier = 1;
			bool flag = sortOrder == SortOrder.Descending;
			if (flag)
			{
				this.sortOrderModifier = -1;
			}
			else
			{
				bool flag2 = sortOrder == SortOrder.Ascending;
				if (flag2)
				{
					this.sortOrderModifier = 1;
				}
			}
		}

		// Token: 0x060014EA RID: 5354 RVA: 0x001875B0 File Offset: 0x001859B0
		public int Compare(object x, object y)
		{
			DataGridViewRow dataGridViewRow = (DataGridViewRow)x;
			DataGridViewRow dataGridViewRow2 = (DataGridViewRow)y;
			int num = string.Compare(dataGridViewRow.Cells[1].Value.ToString(), dataGridViewRow2.Cells[2].Value.ToString());
			bool flag = num == 0;
			if (flag)
			{
				num = string.Compare(dataGridViewRow.Cells[2].Value.ToString(), dataGridViewRow2.Cells[2].Value.ToString());
			}
			return checked(num * this.sortOrderModifier);
		}

		// Token: 0x0400094E RID: 2382
		private int sortOrderModifier;
	}
}
