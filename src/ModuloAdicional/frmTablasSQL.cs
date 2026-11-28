using System;
using System.ComponentModel;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using ModuloAdicional.My;

namespace ModuloAdicional
{
	// Token: 0x02000027 RID: 39
	[DesignerGenerated]
	public partial class frmTablasSQL : Form
	{
		// Token: 0x060012B2 RID: 4786 RVA: 0x0000B5CB File Offset: 0x000099CB
		public frmTablasSQL()
		{
			base.Load += this.frmTablasSQL_Load;
			this.InitializeComponent();
			Theme.Apply(this);
		}

		// Token: 0x170007C8 RID: 1992
		// (get) Token: 0x060012B5 RID: 4789 RVA: 0x0000B5EB File Offset: 0x000099EB
		// (set) Token: 0x060012B6 RID: 4790 RVA: 0x0000B5F5 File Offset: 0x000099F5
		private GroupBox _GroupBox1;
		internal virtual GroupBox GroupBox1
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170007C9 RID: 1993
		// (get) Token: 0x060012B7 RID: 4791 RVA: 0x0000B5FE File Offset: 0x000099FE
		// (set) Token: 0x060012B8 RID: 4792 RVA: 0x00175858 File Offset: 0x00173C58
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

		// Token: 0x170007CA RID: 1994
		// (get) Token: 0x060012B9 RID: 4793 RVA: 0x0000B608 File Offset: 0x00009A08
		// (set) Token: 0x060012BA RID: 4794 RVA: 0x0000B612 File Offset: 0x00009A12
		private GroupBox _GroupBox2;
		internal virtual GroupBox GroupBox2
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170007CB RID: 1995
		// (get) Token: 0x060012BB RID: 4795 RVA: 0x0000B61B File Offset: 0x00009A1B
		// (set) Token: 0x060012BC RID: 4796 RVA: 0x0017589C File Offset: 0x00173C9C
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

		// Token: 0x170007CC RID: 1996
		// (get) Token: 0x060012BD RID: 4797 RVA: 0x0000B625 File Offset: 0x00009A25
		// (set) Token: 0x060012BE RID: 4798 RVA: 0x0000B62F File Offset: 0x00009A2F
		private Button _Button3;
		internal virtual Button Button3
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x060012BF RID: 4799 RVA: 0x000020A9 File Offset: 0x000004A9
		private void frmTablasSQL_Load(object sender, EventArgs e)
		{
		}

		// Token: 0x060012C0 RID: 4800 RVA: 0x001758E0 File Offset: 0x00173CE0
		private void Button1_Click(object sender, EventArgs e)
		{
			SqlQuery sqlQuery = new SqlQuery();
			string text = "CREATE SCHEMA Numerar ;";
			sqlQuery.execQuery(text);
			text = "CREATE SEQUENCE Numerar.CountBy1 START WITH 1  INCREMENT BY 1 ;";
			sqlQuery.execQuery(text);
		}

		// Token: 0x060012C1 RID: 4801 RVA: 0x00175910 File Offset: 0x00173D10
		private void Button2_Click(object sender, EventArgs e)
		{
			object obj = "SE ELIMINARÁN LOS PRODUCTOS ALMACENADOS, Deseas continuar?";
			object obj2 = 276;
			object obj3 = "ATENCIÓN!!!";
			object obj4 = Interaction.MsgBox(RuntimeHelpers.GetObjectValue(obj), (MsgBoxStyle)Conversions.ToInteger(obj2), RuntimeHelpers.GetObjectValue(obj3));
			bool flag = Operators.ConditionalCompareObjectEqual(obj4, MsgBoxResult.Yes, false);
			if (flag)
			{
				bool flag2 = MyProject.Computer.FileSystem.FileExists("d.txt");
				if (flag2)
				{
					Tools.strConexionServerLocal = checked(Tools.strFile.Substring(Tools.strFile.IndexOf(";###;") + 5, Tools.strFile.IndexOf(";####;") - Tools.strFile.IndexOf(";###;") - 4));
				}
				string text = "Delete from parametro";
				SqlConnection sqlConnection = new SqlConnection(Tools.strConexionServerLocal);
				SqlCommand sqlCommand = new SqlCommand(text, sqlConnection);
				try
				{
					sqlConnection.Open();
					sqlCommand.ExecuteNonQuery();
				}
				catch (Exception ex)
				{
				}
				sqlConnection.Close();
				MyProject.Forms.frmProductos.Show();
			}
			bool flag3 = Operators.ConditionalCompareObjectEqual(obj4, MsgBoxResult.No, false);
			if (flag3)
			{
				MyProject.Forms.frmProductos.Close();
			}
		}
	}
}

