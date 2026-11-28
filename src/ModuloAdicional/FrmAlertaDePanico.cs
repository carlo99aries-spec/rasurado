using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using ModuloAdicional.My;

namespace ModuloAdicional
{
	// Token: 0x0200000E RID: 14
	[DesignerGenerated]
	public partial class FrmAlertaDePanico : Form
	{
		// Token: 0x060001C5 RID: 453 RVA: 0x00002D40 File Offset: 0x00001140
		public FrmAlertaDePanico()
		{
			base.Load += this.FrmAlertaDePanico_Load;
			this.InitializeComponent();
			Theme.Apply(this);
		}

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x060001C8 RID: 456 RVA: 0x00002D60 File Offset: 0x00001160
		// (set) Token: 0x060001C9 RID: 457 RVA: 0x00002D6A File Offset: 0x0000116A
		private Panel _Panel1;
		internal virtual Panel Panel1
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x060001CA RID: 458 RVA: 0x00002D73 File Offset: 0x00001173
		// (set) Token: 0x060001CB RID: 459 RVA: 0x00002D7D File Offset: 0x0000117D
		private Label _Label1;
		internal virtual Label Label1
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x060001CC RID: 460 RVA: 0x00002D86 File Offset: 0x00001186
		// (set) Token: 0x060001CD RID: 461 RVA: 0x00002D90 File Offset: 0x00001190
		private Label _Label2;
		internal virtual Label Label2
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x060001CE RID: 462 RVA: 0x00002D99 File Offset: 0x00001199
		// (set) Token: 0x060001CF RID: 463 RVA: 0x00002DA3 File Offset: 0x000011A3
		private Label _Label3;
		internal virtual Label Label3
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x060001D0 RID: 464 RVA: 0x00002DAC File Offset: 0x000011AC
		// (set) Token: 0x060001D1 RID: 465 RVA: 0x00002DB6 File Offset: 0x000011B6
		private Label _Label4;
		internal virtual Label Label4
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x060001D2 RID: 466 RVA: 0x00002DBF File Offset: 0x000011BF
		// (set) Token: 0x060001D3 RID: 467 RVA: 0x00002DC9 File Offset: 0x000011C9
		private Label _Label5;
		internal virtual Label Label5
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x060001D4 RID: 468 RVA: 0x00002DD2 File Offset: 0x000011D2
		// (set) Token: 0x060001D5 RID: 469 RVA: 0x000219C0 File Offset: 0x0001FDC0
		private Button _BtnParametros;
		internal virtual Button BtnParametros
		{
			[CompilerGenerated]
			get
			{
				return this._BtnParametros;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.BtnParametros_Click);
				Button button = this._BtnParametros;
				if (button != null)
				{
					button.Click -= eventHandler;
				}
				this._BtnParametros = value;
				button = this._BtnParametros;
				if (button != null)
				{
					button.Click += eventHandler;
				}
			}
		}

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x060001D6 RID: 470 RVA: 0x00002DDC File Offset: 0x000011DC
		// (set) Token: 0x060001D7 RID: 471 RVA: 0x00021A04 File Offset: 0x0001FE04
		private Button _btnVenta;
		internal virtual Button btnVenta
		{
			[CompilerGenerated]
			get
			{
				return this._btnVenta;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.btnVenta_Click);
				Button button = this._btnVenta;
				if (button != null)
				{
					button.Click -= eventHandler;
				}
				this._btnVenta = value;
				button = this._btnVenta;
				if (button != null)
				{
					button.Click += eventHandler;
				}
			}
		}

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x060001D8 RID: 472 RVA: 0x00002DE6 File Offset: 0x000011E6
		// (set) Token: 0x060001D9 RID: 473 RVA: 0x00021A48 File Offset: 0x0001FE48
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
				EventHandler eventHandler = new EventHandler(this.PictureBox1_Click_2);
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

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x060001DA RID: 474 RVA: 0x00002DF0 File Offset: 0x000011F0
		// (set) Token: 0x060001DB RID: 475 RVA: 0x00021A8C File Offset: 0x0001FE8C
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

		// Token: 0x060001DC RID: 476 RVA: 0x000020A9 File Offset: 0x000004A9
		private void FrmAlertaDePanico_Load(object sender, EventArgs e)
		{
		}

		// Token: 0x060001DD RID: 477 RVA: 0x000020A9 File Offset: 0x000004A9
		private void PictureBox1_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x060001DE RID: 478 RVA: 0x00020B34 File Offset: 0x0001EF34
		private void PictureBox1_Click_2(object sender, EventArgs e)
		{
			base.Close();
			MyProject.Forms.main.PanelContenedorForms.Visible = true;
			MyProject.Forms.main.btnEliminarProductos.BackColor = SystemColors.ActiveCaption;
			MyProject.Forms.main.btnEliminacionMasiva.BackColor = SystemColors.ActiveCaption;
			MyProject.Forms.main.BtnModificar1Ticket.BackColor = SystemColors.ActiveCaption;
			MyProject.Forms.main.BtnModificarTurnos.BackColor = SystemColors.ActiveCaption;
			MyProject.Forms.main.BtnReportes.BackColor = SystemColors.ActiveCaption;
			MyProject.Forms.main.btnPanico.BackColor = SystemColors.ActiveCaption;
			MyProject.Forms.main.BtnBitacora.BackColor = SystemColors.ActiveCaption;
			MyProject.Forms.main.btnConfiguracion.BackColor = SystemColors.ActiveCaption;
			MyProject.Forms.main.BtnRespaldar.BackColor = SystemColors.ActiveCaption;
		}

		// Token: 0x060001DF RID: 479 RVA: 0x00021AD0 File Offset: 0x0001FED0
		private void BtnParametros_Click(object sender, EventArgs e)
		{
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			object obj = "SE ELIMINARAN LOS PARAMETROS DEL MANTENIMIENTO V, Deseas continuar?";
			object obj2 = 276;
			object obj3 = "ATENCIÓN!!!";
			object obj4 = Interaction.MsgBox(RuntimeHelpers.GetObjectValue(obj), (MsgBoxStyle)Conversions.ToInteger(obj2), RuntimeHelpers.GetObjectValue(obj3));
			bool flag = Operators.ConditionalCompareObjectEqual(obj4, MsgBoxResult.Yes, false);
			if (flag)
			{
				string text = "delete from Parametro";
				sqlQuery_Conn.execQuery_conn(text);
				text = "delete from FP";
				sqlQuery_Conn.execQuery_conn(text);
				text = "delete from usuario2";
				sqlQuery_Conn.execQuery_conn(text);
				text = "delete from ModuloProducto";
				sqlQuery_Conn.execQuery_conn(text);
				text = "delete from VentasModulo";
				sqlQuery_Conn.execQuery_conn(text);
				text = "delete from Usuarioperfil2";
				sqlQuery_Conn.execQuery_conn(text);
				text = "delete from Usuarioperfil";
				sqlQuery_Conn.execQuery_conn(text);
				text = "delete from ProductosEliminar";
				sqlQuery_Conn.execQuery_conn(text);
				Interaction.MsgBox("Proceso Finalizado!", MsgBoxStyle.OkOnly, null);
			}
			else
			{
				bool flag2 = Operators.ConditionalCompareObjectEqual(obj4, MsgBoxResult.No, false);
				if (flag2)
				{
				}
			}
		}

		// Token: 0x060001E0 RID: 480 RVA: 0x00021BDC File Offset: 0x0001FFDC
		private void btnVenta_Click(object sender, EventArgs e)
		{
			SqlQuery sqlQuery = new SqlQuery();
			object obj = "SE ELIMINARAN TODOS LOS REGISTROS DE VENTAS, Deseas continuar?";
			object obj2 = 276;
			object obj3 = "ATENCIÓN!!!";
			object obj4 = Interaction.MsgBox(RuntimeHelpers.GetObjectValue(obj), (MsgBoxStyle)Conversions.ToInteger(obj2), RuntimeHelpers.GetObjectValue(obj3));
			bool flag = Operators.ConditionalCompareObjectEqual(obj4, MsgBoxResult.Yes, false);
			if (flag)
			{
				string text = "delete from chequespagos";
				sqlQuery.execQuery(text);
				text = "Delete from cheques";
				sqlQuery.execQuery(text);
				text = "Delete movtoscaja";
				sqlQuery.execQuery(text);
				text = "Delete from cheqdet";
				sqlQuery.execQuery(text);
				text = "Delete from cancela";
				sqlQuery.execQuery(text);
				text = "Delete from turnos";
				sqlQuery.execQuery(text);
				Interaction.MsgBox("Proceso Finalizado!", MsgBoxStyle.OkOnly, null);
			}
			else
			{
				bool flag2 = Operators.ConditionalCompareObjectEqual(obj4, MsgBoxResult.No, false);
				if (flag2)
				{
				}
			}
		}

		// Token: 0x060001E1 RID: 481 RVA: 0x00021CC4 File Offset: 0x000200C4
		private void Button1_Click(object sender, EventArgs e)
		{
			SqlQuery sqlQuery = new SqlQuery();
			object obj = "SE ELIMINARAN TODOS LOS REGISTROS DE VENTAS REALES ALMACENADOS EN EL MODULO , Deseas continuar?";
			object obj2 = 276;
			object obj3 = "ATENCIÓN!!!";
			object obj4 = Interaction.MsgBox(RuntimeHelpers.GetObjectValue(obj), (MsgBoxStyle)Conversions.ToInteger(obj2), RuntimeHelpers.GetObjectValue(obj3));
			bool flag = Operators.ConditionalCompareObjectEqual(obj4, MsgBoxResult.Yes, false);
			if (flag)
			{
				string text = "Delete Table ModuloProductos";
				sqlQuery.execQuery(text);
				text = "Delete Table VentasModulo";
				sqlQuery.execQuery(text);
				Interaction.MsgBox("Proceso Finalizado!", MsgBoxStyle.OkOnly, null);
			}
			else
			{
				bool flag2 = Operators.ConditionalCompareObjectEqual(obj4, MsgBoxResult.No, false);
				if (flag2)
				{
				}
			}
		}
	}
}


