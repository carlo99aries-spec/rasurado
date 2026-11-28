using System;
using System.ComponentModel;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace ModuloAdicional
{
	// Token: 0x02000019 RID: 25
	[DesignerGenerated]
	public partial class frmEliminarProdFormasdePago : Form
	{
		// Token: 0x0600070F RID: 1807 RVA: 0x00005884 File Offset: 0x00003C84
		public frmEliminarProdFormasdePago()
		{
			base.Load += this.frmEliminarProdFormasdePago_Load;
			this.InitializeComponent();
			Theme.Apply(this);
		}

		// Token: 0x170002EE RID: 750
		// (get) Token: 0x06000712 RID: 1810 RVA: 0x000058A4 File Offset: 0x00003CA4
		// (set) Token: 0x06000713 RID: 1811 RVA: 0x000058AE File Offset: 0x00003CAE
		private Panel _Panel4;
		internal virtual Panel Panel4
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170002EF RID: 751
		// (get) Token: 0x06000714 RID: 1812 RVA: 0x000058B7 File Offset: 0x00003CB7
		// (set) Token: 0x06000715 RID: 1813 RVA: 0x000058C1 File Offset: 0x00003CC1
		private PictureBox _btnEliminarProducto;
		internal virtual PictureBox btnEliminarProducto
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170002F0 RID: 752
		// (get) Token: 0x06000716 RID: 1814 RVA: 0x000058CA File Offset: 0x00003CCA
		// (set) Token: 0x06000717 RID: 1815 RVA: 0x000058D4 File Offset: 0x00003CD4
		private Label _Label29;
		internal virtual Label Label29
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170002F1 RID: 753
		// (get) Token: 0x06000718 RID: 1816 RVA: 0x000058DD File Offset: 0x00003CDD
		// (set) Token: 0x06000719 RID: 1817 RVA: 0x000782D8 File Offset: 0x000766D8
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
				DataGridViewCellEventHandler dataGridViewCellEventHandler = new DataGridViewCellEventHandler(this.dgvNotas_CellClick);
				DataGridView dataGridView = this._dgvNotas;
				if (dataGridView != null)
				{
					dataGridView.CellClick -= dataGridViewCellEventHandler;
				}
				this._dgvNotas = value;
				dataGridView = this._dgvNotas;
				if (dataGridView != null)
				{
					dataGridView.CellClick += dataGridViewCellEventHandler;
				}
			}
		}

		// Token: 0x0600071A RID: 1818 RVA: 0x0007831C File Offset: 0x0007671C
		public void MosstrarFormasdePago()
		{
			DataGridViewButtonColumn dataGridViewButtonColumn = new DataGridViewButtonColumn();
			this.dgvNotas.Rows.Clear();
			this.dgvNotas.ColumnCount = 7;
			this.dgvNotas.Columns[0].Name = "id_nota";
			this.dgvNotas.Columns[0].Visible = false;
			this.dgvNotas.Columns[1].Name = "ID";
			this.dgvNotas.Columns[1].Width = 50;
			this.dgvNotas.Columns[2].Name = "Descripcion";
			this.dgvNotas.Columns[2].Width = 200;
			this.dgvNotas.Columns[3].Name = "Importe";
			this.dgvNotas.Columns[3].Width = 70;
			this.dgvNotas.Columns[3].Visible = true;
			this.dgvNotas.Columns[4].Name = "Propina";
			this.dgvNotas.Columns[4].Width = 70;
			this.dgvNotas.Columns[5].Name = "idTipo";
			this.dgvNotas.Columns[5].Width = 70;
			this.dgvNotas.Columns[5].Visible = false;
			this.dgvNotas.Columns[6].Name = "Tipo";
			this.dgvNotas.Columns[6].Width = 135;
			dataGridViewButtonColumn.Width = 60;
			dataGridViewButtonColumn.Name = "Aplicar";
			this.dgvNotas.Columns.Add(dataGridViewButtonColumn);
			this.DoubleBufferedASD(this.dgvNotas, true);
		}

		// Token: 0x0600071B RID: 1819 RVA: 0x00010F50 File Offset: 0x0000F350
		public void DoubleBufferedASD(DataGridView dgv, bool setting)
		{
			Type type = dgv.GetType();
			PropertyInfo property = type.GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic);
			property.SetValue(dgv, setting, null);
		}

		// Token: 0x0600071C RID: 1820 RVA: 0x000058E7 File Offset: 0x00003CE7
		private void frmEliminarProdFormasdePago_Load(object sender, EventArgs e)
		{
			this.MosstrarFormasdePago();
			this.DEtalleFormaDePago();
		}

		// Token: 0x0600071D RID: 1821 RVA: 0x0007852C File Offset: 0x0007692C
		public void DEtalleFormaDePago()
		{
			SqlQuery sqlQuery = new SqlQuery();
			string text = "Select folio , a.idformadepago ,b.descripcion, importe , propina , b.tipo from Chequespagos A \r\n                    INNER JOIN formasdepago B on b.idformadepago = a.idformadepago\r\n                    where folio='" + Tools.FoliodetFormaPago + "'";
			SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery.execReader(text);
			bool hasRows = sqlDataReader.HasRows;
			if (hasRows)
			{
				this.MosstrarFormasdePago();
				while (sqlDataReader.Read())
				{
					string text2 = Conversions.ToString(sqlDataReader[0]);
					string text3 = Conversions.ToString(sqlDataReader[1]);
					string text4 = Conversions.ToString(sqlDataReader[2]);
					double num = Conversions.ToDouble(sqlDataReader[3]);
					double num2 = Conversions.ToDouble(sqlDataReader[4]);
					int num3 = Conversions.ToInteger(sqlDataReader[5]);
					bool flag = num3 == 1;
					if (flag)
					{
						this.DescripTipo = "EFECTIVO";
					}
					bool flag2 = num3 == 2;
					if (flag2)
					{
						this.DescripTipo = "TARJETA";
					}
					bool flag3 = num3 == 3;
					if (flag3)
					{
						this.DescripTipo = "VALES";
					}
					bool flag4 = num3 == 4;
					if (flag4)
					{
						this.DescripTipo = "CREDITO";
					}
					this.dgvNotas.Rows.Add(new object[] { text2, text3, text4, num, num2, num3, this.DescripTipo });
				}
			}
			sqlDataReader.Close();
			this.dgvNotas.ClearSelection();
		}

		// Token: 0x0600071E RID: 1822 RVA: 0x000786A4 File Offset: 0x00076AA4
		private void dgvNotas_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			int rowIndex = e.RowIndex;
			bool flag = e.RowIndex >= 0 && e.ColumnIndex == 7;
			if (flag)
			{
				Tools.idtipo = Conversions.ToString(this.dgvNotas.Rows[rowIndex].Cells["idTipo"].Value);
				Tools.idFormadePago1Tomas = Conversions.ToString(this.dgvNotas.Rows[rowIndex].Cells["ID"].Value);
				base.Close();
			}
		}

		// Token: 0x0400033F RID: 831
		private string DescripTipo;
	}
}

