using System;
using System.Collections;
using System.Windows.Forms;

namespace ModuloAdicional
{
	// Token: 0x02000037 RID: 55
	public class OrdenaComoYoQuiero : IComparer
	{
		// Token: 0x060014D9 RID: 5337 RVA: 0x0000CD47 File Offset: 0x0000B147
		public OrdenaComoYoQuiero()
		{
			this.Descendente = true;
		}

		// Token: 0x060014DA RID: 5338 RVA: 0x001872B0 File Offset: 0x001856B0
		public int Compare(object x, object y)
		{
			DataGridViewRow dataGridViewRow = (DataGridViewRow)x;
			DataGridViewRow dataGridViewRow2 = (DataGridViewRow)y;
			int num = dataGridViewRow.Cells[1].Value.ToString().CompareTo(dataGridViewRow2.Cells[1].Value.ToString());
			bool flag = num == 0;
			if (flag)
			{
				num = dataGridViewRow2.Cells[1].Value.ToString().CompareTo(dataGridViewRow.Cells[1].Value.ToString());
			}
			return this.Descendente ? checked(-1 * num) : num;
		}

		// Token: 0x04000949 RID: 2377
		public bool Descendente;
	}
}
