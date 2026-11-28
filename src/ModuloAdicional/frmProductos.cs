using System;
using System.Collections;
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
	// Token: 0x02000023 RID: 35
	[DesignerGenerated]
	public partial class frmProductos : Form
	{
		// Token: 0x06000EFC RID: 3836 RVA: 0x00009A91 File Offset: 0x00007E91
		public frmProductos()
		{
			base.Load += this.frmProductos_Load;
			this.InitializeComponent();
			Theme.Apply(this);
		}

		// Token: 0x17000647 RID: 1607
		// (get) Token: 0x06000EFF RID: 3839 RVA: 0x00009AB1 File Offset: 0x00007EB1
		// (set) Token: 0x06000F00 RID: 3840 RVA: 0x00009ABB File Offset: 0x00007EBB
		private Panel _Panel1;
		internal virtual Panel Panel1
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000648 RID: 1608
		// (get) Token: 0x06000F01 RID: 3841 RVA: 0x00009AC4 File Offset: 0x00007EC4
		// (set) Token: 0x06000F02 RID: 3842 RVA: 0x00009ACE File Offset: 0x00007ECE
		private Panel _Panel2;
		internal virtual Panel Panel2
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000649 RID: 1609
		// (get) Token: 0x06000F03 RID: 3843 RVA: 0x00009AD7 File Offset: 0x00007ED7
		// (set) Token: 0x06000F04 RID: 3844 RVA: 0x0012CCA0 File Offset: 0x0012B0A0
		private DataGridView _dgvProductos;
		internal virtual DataGridView dgvProductos
		{
			[CompilerGenerated]
			get
			{
				return this._dgvProductos;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				DataGridViewCellEventHandler dataGridViewCellEventHandler = new DataGridViewCellEventHandler(this.dgvProductos_CellContentClick);
				DataGridViewCellEventHandler dataGridViewCellEventHandler2 = new DataGridViewCellEventHandler(this.dgvProductos_CellClick);
				DataGridView dataGridView = this._dgvProductos;
				if (dataGridView != null)
				{
					dataGridView.CellContentClick -= dataGridViewCellEventHandler;
					dataGridView.CellClick -= dataGridViewCellEventHandler2;
				}
				this._dgvProductos = value;
				dataGridView = this._dgvProductos;
				if (dataGridView != null)
				{
					dataGridView.CellContentClick += dataGridViewCellEventHandler;
					dataGridView.CellClick += dataGridViewCellEventHandler2;
				}
			}
		}

		// Token: 0x1700064A RID: 1610
		// (get) Token: 0x06000F05 RID: 3845 RVA: 0x00009AE1 File Offset: 0x00007EE1
		// (set) Token: 0x06000F06 RID: 3846 RVA: 0x0012CD00 File Offset: 0x0012B100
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

		// Token: 0x1700064B RID: 1611
		// (get) Token: 0x06000F07 RID: 3847 RVA: 0x00009AEB File Offset: 0x00007EEB
		// (set) Token: 0x06000F08 RID: 3848 RVA: 0x0012CD44 File Offset: 0x0012B144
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

		// Token: 0x1700064C RID: 1612
		// (get) Token: 0x06000F09 RID: 3849 RVA: 0x00009AF5 File Offset: 0x00007EF5
		// (set) Token: 0x06000F0A RID: 3850 RVA: 0x0012CD88 File Offset: 0x0012B188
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

		// Token: 0x06000F0B RID: 3851 RVA: 0x0012CDE8 File Offset: 0x0012B1E8
		private void frmProductos_Load(object sender, EventArgs e)
		{
			this.txtBuscarProducto.Text = "Buscar Producto...";
			this.iniciaGridFolio();
			this.MostarReporte_Sin_Fitro();
			this.PictureBox2.Visible = false;
			MyProject.Forms.main.PanelConfiguracion.Enabled = false;
			this.PictureBox1.Visible = false;
		}

		// Token: 0x06000F0C RID: 3852 RVA: 0x0012CE48 File Offset: 0x0012B248
		private void iniciaGridFolio()
		{
			DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn = new DataGridViewCheckBoxColumn();
			this.dgvProductos.Rows.Clear();
			this.dgvProductos.ColumnCount = 6;
			this.dgvProductos.Columns[0].Name = "id_Producto";
			this.dgvProductos.Columns[0].Visible = false;
			this.dgvProductos.Columns[1].Name = "DESCRIPCION";
			this.dgvProductos.Columns[1].Width = 265;
			this.dgvProductos.Columns[2].Name = "PRECIO";
			this.dgvProductos.Columns[2].Width = 80;
			this.dgvProductos.Columns[3].Name = "PRECIO SIN IMPUESTOS";
			this.dgvProductos.Columns[3].Width = 80;
			this.dgvProductos.Columns[3].Visible = true;
			this.dgvProductos.Columns[4].Name = "id_grupo";
			this.dgvProductos.Columns[4].Width = 70;
			this.dgvProductos.Columns[4].Visible = false;
			this.dgvProductos.Columns[5].Name = "id_clasificacion";
			this.dgvProductos.Columns[5].Width = 70;
			this.dgvProductos.Columns[5].Visible = false;
			dataGridViewCheckBoxColumn.Width = 60;
			dataGridViewCheckBoxColumn.Name = "Agregar";
			this.dgvProductos.Columns.Add(dataGridViewCheckBoxColumn);
			this.DoubleBufferedASD(this.dgvProductos, true);
		}

		// Token: 0x06000F0D RID: 3853 RVA: 0x00010F50 File Offset: 0x0000F350
		public void DoubleBufferedASD(DataGridView dgv, bool setting)
		{
			Type type = dgv.GetType();
			PropertyInfo property = type.GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic);
			property.SetValue(dgv, setting, null);
		}

		// Token: 0x06000F0E RID: 3854 RVA: 0x0012D038 File Offset: 0x0012B438
		private void PictureBox1_Click(object sender, EventArgs e)
		{
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			string text = "Select a from H";
			SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
			bool hasRows = sqlDataReader.HasRows;
			if (hasRows)
			{
				base.Close();
				MyProject.Forms.main.PanelConfiguracion.Enabled = true;
				MyProject.Forms.main.btnTablas.BackColor = SystemColors.InactiveCaption;
			}
			else
			{
				bool flag = !sqlDataReader.HasRows;
				if (flag)
				{
					Interaction.MsgBox("No puedes salir de esta pantalla sin guardar un producto!", MsgBoxStyle.OkOnly, null);
				}
			}
			sqlDataReader.Close();
		}

		// Token: 0x06000F0F RID: 3855 RVA: 0x0012D0C8 File Offset: 0x0012B4C8
		public void MostarReporte()
		{
			SqlQuery sqlQuery = new SqlQuery();
			try
			{
				string text = "select a.idproducto , a.descripcion  , b.precio , b.preciosinimpuestos , g.idgrupo , z.clasificacionventa\r\n                    from productos A \r\n                    INNER JOIN productosdetalle B on b.idproducto = a.idproducto\r\n\t\t\t\t\tLEFT JOIN grupos G on g.idgrupo = a.idgrupo\r\n\t\t\t\t\tLEFT JOIN gruposiclasificacion Z on z.clasificacionventa = g.clasificacion\r\n\t\t\t\t\tWHERE a.Descripcion Like '%" + this.txtBuscarProducto.Text + "%'\r\n\t\t\t\t\torder by descripcion asc";
				SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery.execReader(text);
				this.iniciaGridFolio();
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
						this.dgvProductos.Rows.Add(new object[]
						{
							text2,
							text3,
							"$ " + num.ToString("N2"),
							"$ " + num2.ToString("N2"),
							text4,
							text5
						});
					}
				}
				sqlDataReader.Close();
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000F10 RID: 3856 RVA: 0x0012D218 File Offset: 0x0012B618
		private void Button1_Click(object sender, EventArgs e)
		{
			try
			{
				foreach (object obj in ((IEnumerable)this.dgvProductos.Rows))
				{
					DataGridViewRow dataGridViewRow = (DataGridViewRow)obj;
					dataGridViewRow.Cells[3].Value = true;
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

		// Token: 0x06000F11 RID: 3857 RVA: 0x0012D290 File Offset: 0x0012B690
		private void btnDesmarcar_Click(object sender, EventArgs e)
		{
			try
			{
				foreach (object obj in ((IEnumerable)this.dgvProductos.Rows))
				{
					DataGridViewRow dataGridViewRow = (DataGridViewRow)obj;
					dataGridViewRow.Cells[3].Value = false;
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

		// Token: 0x06000F12 RID: 3858 RVA: 0x000020A9 File Offset: 0x000004A9
		private void dgvProductos_CellContentClick(object sender, DataGridViewCellEventArgs e)
		{
		}

		// Token: 0x06000F13 RID: 3859 RVA: 0x0012D308 File Offset: 0x0012B708
		private void dgvProductos_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			int rowIndex = e.RowIndex;
			bool flag = e.RowIndex >= 0 && e.ColumnIndex == 6;
			if (flag)
			{
				bool flag2 = Operators.ConditionalCompareObjectEqual(this.dgvProductos.Rows[rowIndex].Cells["Agregar"].Value, false, false);
				if (flag2)
				{
					this.dgvProductos.Rows[rowIndex].Cells["Agregar"].Value = true;
					this.dgvProductos.Rows[rowIndex].DefaultCellStyle.BackColor = Color.Red;
					this.dgvProductos.Enabled = true;
					this.PictureBox2.Visible = true;
					this.PictureBox1.Visible = false;
					MyProject.Forms.main.PanelConfiguracion.Enabled = false;
				}
				else
				{
					this.dgvProductos.Rows[rowIndex].Cells["Agregar"].Value = false;
					this.dgvProductos.Rows[rowIndex].DefaultCellStyle.BackColor = Color.White;
					this.dgvProductos.Enabled = true;
					this.PictureBox2.Visible = false;
					this.PictureBox1.Visible = true;
					MyProject.Forms.main.PanelConfiguracion.Enabled = true;
				}
			}
			this.dgvProductos.ClearSelection();
		}

		// Token: 0x06000F14 RID: 3860 RVA: 0x0012D49C File Offset: 0x0012B89C
		private void PictureBox2_Click(object sender, EventArgs e)
		{
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			try
			{
				foreach (object obj in ((IEnumerable)this.dgvProductos.Rows))
				{
					DataGridViewRow dataGridViewRow = (DataGridViewRow)obj;
					bool flag = Operators.ConditionalCompareObjectEqual(dataGridViewRow.Cells["Agregar"].Value, true, false);
					if (flag)
					{
						string text = Conversions.ToString(dataGridViewRow.Cells["id_producto"].Value);
						string text2 = Conversions.ToString(dataGridViewRow.Cells["DESCRIPCION"].Value);
						double num = Conversions.ToDouble(dataGridViewRow.Cells["PRECIO"].Value);
						double num2 = Conversions.ToDouble(dataGridViewRow.Cells["PRECIO SIN IMPUESTOS"].Value);
						string text3 = Conversions.ToString(dataGridViewRow.Cells["id_clasificacion"].Value);
						try
						{
							string text4 = string.Concat(new string[]
							{
								"Update H set a='",
								Tools.Encriptar(text.ToString().Trim()),
								"' , b='",
								Tools.Encriptar(text2.ToString().Trim()),
								"' , c='",
								Tools.Encriptar(num.ToString("N2").Trim()),
								"',d='",
								Tools.Encriptar(num2.ToString("N2").Trim()),
								"' , e='",
								Tools.Encriptar(text3.ToString().Trim()),
								"'"
							});
							sqlQuery_Conn.execQuery_conn(text4);
						}
						catch (Exception ex)
						{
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
			Interaction.MsgBox("Producto guardado exitosamente!", MsgBoxStyle.OkOnly, null);
			base.Close();
			MyProject.Forms.main.PanelConfiguracion.Enabled = true;
		}

		// Token: 0x06000F15 RID: 3861 RVA: 0x00009AFF File Offset: 0x00007EFF
		private void txtBuscarProducto_TextChanged(object sender, EventArgs e)
		{
			this.MostarReporte();
		}

		// Token: 0x06000F16 RID: 3862 RVA: 0x000020A9 File Offset: 0x000004A9
		private void txtBuscarProducto_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06000F17 RID: 3863 RVA: 0x0012D6E8 File Offset: 0x0012BAE8
		public void MostarReporte_Sin_Fitro()
		{
			SqlQuery sqlQuery = new SqlQuery();
			try
			{
				string text = "select a.idproducto , a.descripcion  , b.precio , b.preciosinimpuestos , g.idgrupo , z.clasificacionventa\r\n                    from productos A \r\n                    INNER JOIN productosdetalle B on b.idproducto = a.idproducto\r\n\t\t\t\t\tLEFT JOIN grupos G on g.idgrupo = a.idgrupo\r\n\t\t\t\t\tLEFT JOIN gruposiclasificacion Z on z.clasificacionventa = g.clasificacion\r\n\t\t\t\t\t\r\n\t\t\t\t\torder by descripcion asc";
				SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery.execReader(text);
				this.iniciaGridFolio();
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
						this.dgvProductos.Rows.Add(new object[]
						{
							text2,
							text3,
							"$ " + num.ToString("N2"),
							"$ " + num2.ToString("N2"),
							text4,
							text5
						});
					}
				}
				sqlDataReader.Close();
			}
			catch (Exception ex)
			{
			}
		}
	}
}



