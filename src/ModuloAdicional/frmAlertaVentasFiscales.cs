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
	// Token: 0x0200000F RID: 15
	[DesignerGenerated]
	public partial class frmAlertaVentasFiscales : Form
	{
		// Token: 0x060001E2 RID: 482 RVA: 0x00002DFA File Offset: 0x000011FA
		public frmAlertaVentasFiscales()
		{
			base.Load += this.frmAlertaVentasFiscales_Load;
			this.InitializeComponent();
			Theme.Apply(this);
		}

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x060001E5 RID: 485 RVA: 0x00002E1A File Offset: 0x0000121A
		// (set) Token: 0x060001E6 RID: 486 RVA: 0x00002E24 File Offset: 0x00001224
		private Panel _Panel1;
		internal virtual Panel Panel1
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x060001E7 RID: 487 RVA: 0x00002E2D File Offset: 0x0000122D
		// (set) Token: 0x060001E8 RID: 488 RVA: 0x00002E37 File Offset: 0x00001237
		private Label _lblidformapago;
		internal virtual Label lblidformapago
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x060001E9 RID: 489 RVA: 0x00002E40 File Offset: 0x00001240
		// (set) Token: 0x060001EA RID: 490 RVA: 0x000228FC File Offset: 0x00020CFC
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

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x060001EB RID: 491 RVA: 0x00002E4A File Offset: 0x0000124A
		// (set) Token: 0x060001EC RID: 492 RVA: 0x00002E54 File Offset: 0x00001254
		private Label _Label1;
		internal virtual Label Label1
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x060001ED RID: 493 RVA: 0x00002E5D File Offset: 0x0000125D
		// (set) Token: 0x060001EE RID: 494 RVA: 0x00022940 File Offset: 0x00020D40
		private Panel _Panel2;
		internal virtual Panel Panel2
		{
			[CompilerGenerated]
			get
			{
				return this._Panel2;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				PaintEventHandler paintEventHandler = new PaintEventHandler(this.Panel2_Paint);
				Panel panel = this._Panel2;
				if (panel != null)
				{
					panel.Paint -= paintEventHandler;
				}
				this._Panel2 = value;
				panel = this._Panel2;
				if (panel != null)
				{
					panel.Paint += paintEventHandler;
				}
			}
		}

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x060001EF RID: 495 RVA: 0x00002E67 File Offset: 0x00001267
		// (set) Token: 0x060001F0 RID: 496 RVA: 0x00002E71 File Offset: 0x00001271
		private Label _Label2;
		internal virtual Label Label2
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x060001F1 RID: 497 RVA: 0x00002E7A File Offset: 0x0000127A
		// (set) Token: 0x060001F2 RID: 498 RVA: 0x00002E84 File Offset: 0x00001284
		private Label _Label3;
		internal virtual Label Label3
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x060001F3 RID: 499 RVA: 0x00002E8D File Offset: 0x0000128D
		// (set) Token: 0x060001F4 RID: 500 RVA: 0x00002E97 File Offset: 0x00001297
		private Label _Label4;
		internal virtual Label Label4
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x060001F5 RID: 501 RVA: 0x00002EA0 File Offset: 0x000012A0
		// (set) Token: 0x060001F6 RID: 502 RVA: 0x00002EAA File Offset: 0x000012AA
		private Label _Label5;
		internal virtual Label Label5
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x060001F7 RID: 503 RVA: 0x00002EB3 File Offset: 0x000012B3
		// (set) Token: 0x060001F8 RID: 504 RVA: 0x00022984 File Offset: 0x00020D84
		private Panel _Panel3;
		internal virtual Panel Panel3
		{
			[CompilerGenerated]
			get
			{
				return this._Panel3;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				PaintEventHandler paintEventHandler = new PaintEventHandler(this.Panel3_Paint);
				Panel panel = this._Panel3;
				if (panel != null)
				{
					panel.Paint -= paintEventHandler;
				}
				this._Panel3 = value;
				panel = this._Panel3;
				if (panel != null)
				{
					panel.Paint += paintEventHandler;
				}
			}
		}

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x060001F9 RID: 505 RVA: 0x00002EBD File Offset: 0x000012BD
		// (set) Token: 0x060001FA RID: 506 RVA: 0x000229C8 File Offset: 0x00020DC8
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
				DataGridViewCellEventHandler dataGridViewCellEventHandler = new DataGridViewCellEventHandler(this.dgvNotas_CellContentClick);
				DataGridView dataGridView = this._dgvNotas;
				if (dataGridView != null)
				{
					dataGridView.CellContentClick -= dataGridViewCellEventHandler;
				}
				this._dgvNotas = value;
				dataGridView = this._dgvNotas;
				if (dataGridView != null)
				{
					dataGridView.CellContentClick += dataGridViewCellEventHandler;
				}
			}
		}

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x060001FB RID: 507 RVA: 0x00002EC7 File Offset: 0x000012C7
		// (set) Token: 0x060001FC RID: 508 RVA: 0x00022A0C File Offset: 0x00020E0C
		private Button _btnCancelar;
		internal virtual Button btnCancelar
		{
			[CompilerGenerated]
			get
			{
				return this._btnCancelar;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.btnCancelar_Click);
				Button button = this._btnCancelar;
				if (button != null)
				{
					button.Click -= eventHandler;
				}
				this._btnCancelar = value;
				button = this._btnCancelar;
				if (button != null)
				{
					button.Click += eventHandler;
				}
			}
		}

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x060001FD RID: 509 RVA: 0x00002ED1 File Offset: 0x000012D1
		// (set) Token: 0x060001FE RID: 510 RVA: 0x00022A50 File Offset: 0x00020E50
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

		// Token: 0x060001FF RID: 511 RVA: 0x00002EDB File Offset: 0x000012DB
		private void PictureBox1_Click(object sender, EventArgs e)
		{
			Tools.AceptaCierraVentasFiscales = 0;
			base.Close();
		}

		// Token: 0x06000200 RID: 512 RVA: 0x00022A94 File Offset: 0x00020E94
		public void CargarDatosDeTurnos()
		{
			SqlQuery sqlQuery = new SqlQuery();
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			string text = "";
			bool flag = true;
			string text2 = string.Concat(new string[]
			{
				"SELECT idturno , apertura , cierre , cajero  , idestacion FROM Turnosf WHERE apertura >= '",
				Tools.ToolsStrFechaIni,
				"' and cierre <='",
				Tools.ToolsStrFechaFin,
				"' and procesadoweb = '1' "
			});
			SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery.execReader(text2);
			bool hasRows = sqlDataReader.HasRows;
			if (hasRows)
			{
				this.iniciaGridFolio();
				while (sqlDataReader.Read())
				{
					string text3 = Conversions.ToString(sqlDataReader[0]);
					DateTime dateTime = Conversions.ToDate(sqlDataReader[1]);
					DateTime dateTime2 = Conversions.ToDate(sqlDataReader[2]);
					string text4 = Conversions.ToString(sqlDataReader[3]);
					string text5 = Conversions.ToString(sqlDataReader[4]);
					this.dgvNotas.Rows.Add(new object[] { text3, dateTime, dateTime2, text5, text4, flag });
					text = Conversions.ToString(sqlDataReader[0]);
					text += text;
					text += ",";
				}
				text = text.Remove(checked(text.Length - 1), 1);
			}
			else
			{
				this.iniciaGridFolio();
			}
			sqlDataReader.Close();
			string text6 = Conversions.ToString(this.dgvNotas.Rows.Count);
			bool flag2 = Conversions.ToDouble(text6) < 15.0;
			if (flag2)
			{
				double num = 15.0 - Conversions.ToDouble(text6);
				double num2 = num;
				for (double num3 = 1.0; num3 <= num2; num3 += 1.0)
				{
					this.dgvNotas.Rows.Add(new object[] { "" });
				}
			}
			this.dgvNotas.ClearSelection();
		}

		// Token: 0x06000201 RID: 513 RVA: 0x00022CA0 File Offset: 0x000210A0
		private void iniciaGridFolio()
		{
			DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn = new DataGridViewCheckBoxColumn();
			this.dgvNotas.Rows.Clear();
			this.dgvNotas.ColumnCount = 5;
			this.dgvNotas.Columns[0].Name = "#";
			this.dgvNotas.Columns[0].Width = 50;
			this.dgvNotas.Columns[0].Visible = true;
			this.dgvNotas.Columns[1].Name = "Apertura";
			this.dgvNotas.Columns[1].Width = 150;
			this.dgvNotas.Columns[2].Name = "Cierre";
			this.dgvNotas.Columns[2].Width = 150;
			this.dgvNotas.Columns[3].Name = "Estación";
			this.dgvNotas.Columns[3].Width = 150;
			this.dgvNotas.Columns[4].Name = "Cajero";
			this.dgvNotas.Columns[4].Width = 100;
			dataGridViewCheckBoxColumn.Width = 60;
			dataGridViewCheckBoxColumn.Name = "Elegir";
			this.dgvNotas.Columns.Add(dataGridViewCheckBoxColumn);
		}

		// Token: 0x06000202 RID: 514 RVA: 0x00002EEB File Offset: 0x000012EB
		private void frmAlertaVentasFiscales_Load(object sender, EventArgs e)
		{
			this.iniciaGridFolio();
			this.CargarDatosDeTurnos();
		}

		// Token: 0x06000203 RID: 515 RVA: 0x000020A9 File Offset: 0x000004A9
		private void Panel3_Paint(object sender, PaintEventArgs e)
		{
		}

		// Token: 0x06000204 RID: 516 RVA: 0x00022E24 File Offset: 0x00021224
		private void dgvNotas_CellContentClick(object sender, DataGridViewCellEventArgs e)
		{
			int rowIndex = e.RowIndex;
			bool flag = e.RowIndex >= 0 && e.ColumnIndex == 5;
			if (flag)
			{
				bool flag2 = Operators.ConditionalCompareObjectEqual(this.dgvNotas.Rows[rowIndex].Cells["Elegir"].Value, false, false);
				if (flag2)
				{
					this.dgvNotas.Rows[rowIndex].Cells["Elegir"].Value = true;
				}
				else
				{
					this.dgvNotas.Rows[rowIndex].Cells["Elegir"].Value = false;
				}
				this.dgvNotas.ClearSelection();
			}
		}

		// Token: 0x06000205 RID: 517 RVA: 0x000020A9 File Offset: 0x000004A9
		private void Panel2_Paint(object sender, PaintEventArgs e)
		{
		}

		// Token: 0x06000206 RID: 518 RVA: 0x00022EF8 File Offset: 0x000212F8
		private void btnAplicar_Click(object sender, EventArgs e)
		{
			SqlQuery sqlQuery = new SqlQuery();
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			string text = "";
			string text3;
			try
			{
				foreach (object obj in ((IEnumerable)this.dgvNotas.Rows))
				{
					DataGridViewRow dataGridViewRow = (DataGridViewRow)obj;
					bool flag = Conversions.ToBoolean(Operators.AndObject(Operators.CompareObjectEqual(dataGridViewRow.Cells["Elegir"].Value, true, false), Operators.CompareObjectNotEqual(dataGridViewRow.Cells["#"].Value, "", false)));
					if (flag)
					{
						string text2 = Conversions.ToString(dataGridViewRow.Cells["#"].Value);
						text = Conversions.ToString(Operators.AddObject(text, dataGridViewRow.Cells["#"].Value));
						text += ",";
					}
					bool flag2 = Conversions.ToBoolean(Operators.AndObject(Operators.CompareObjectEqual(dataGridViewRow.Cells["Elegir"].Value, false, false), Operators.CompareObjectNotEqual(dataGridViewRow.Cells["#"].Value, "", false)));
					if (flag2)
					{
						string text2 = Conversions.ToString(dataGridViewRow.Cells["#"].Value);
						text = Conversions.ToString(Operators.AddObject(text, dataGridViewRow.Cells["#"].Value));
						text += ",";
						text3 = "DELETE FROM turnosf WHERE idturno='" + text2 + "'";
						sqlQuery.execQuery(text3);
						text3 = "SET IDENTITY_INSERT dbo.turnosf ON\r\n\r\n                                INSERT INTO turnosf  (idturnointerno , idturno  , fondo , apertura  , cierre , idestacion , cajero , efectivo , tarjeta , vales , credito , procesadoweb , idempresa , enviadoacentral , fechaenviado , usuarioenvio , offline , fondodolares)\r\n                                SELECT idturnointerno , idturno  , fondo , apertura  , cierre , idestacion , cajero , efectivo , tarjeta , vales , credito , '0' , idempresa , enviadoacentral , fechaenviado , usuarioenvio , offline , fondodolares \r\n                                from turnos WHERE idturno='" + text2 + "'\r\n                                    \r\n                                SET IDENTITY_INSERT dbo.turnosf OFF";
						sqlQuery.execQuery(text3);
						text3 = "DELETE FROM chequesf WHERE idturno='" + text2 + "'";
						sqlQuery.execQuery(text3);
						text3 = "SET IDENTITY_INSERT dbo.chequesf ON\r\n\r\n                               INSERT INTO chequesf\r\n                                           (folio,\r\n                                            seriefolio,\r\n                                            numcheque,\r\n                                            fecha,\r\n                                            salidarepartidor,\r\n                                            arriborepartidor,\r\n                                            cierre,\r\n                                            mesa,\r\n                                            nopersonas,\r\n                                            idmesero,\r\n                                            pagado,\r\n                                            cancelado,\r\n                                            impreso,\r\n                                            impresiones,\r\n                                            cambio,\r\n                                            descuento,\r\n                                            reabiertas,\r\n                                            razoncancelado,\r\n                                            orden,\r\n                                            facturado,\r\n                                            idcliente,\r\n                                            idarearestaurant,                                    \r\n                                            tipodeservicio,\r\n                                            idturno,\r\n                                            usuariocancelo,\r\n                                            comentariodescuento,\r\n                                            estacion,\r\n                                            cambiorepartidor,\r\n                                            usuariodescuento,\r\n                                            fechacancelado,\r\n                                            idtipodescuento,\r\n                                            numerotarjeta,\r\n                                            folionotadeconsumo,\r\n                                            notadeconsumo,\r\n                                            propinapagada,\r\n                                            propinafoliomovtocaja,\r\n                                            puntosmonederogenerados,\r\n                                            propinaincluida,\r\n                                            tarjetadescuento,\r\n                                            porcentajefac,\r\n                                            propinamanual,\r\n                                            usuariopago,\r\n                                            idclientefacturacion,\r\n                                            observaciones,\r\n                                            idclientedomicilio,\r\n                                            iddireccion,\r\n                                            telefonousadodomicilio,\r\n                                            totalarticulos,\r\n                                            subtotal,\r\n                                            subtotalsinimpuestos,\r\n                                            total,\r\n                                            totalconpropina,\r\n                                            totalimpuesto1,\r\n                                            cargo,\r\n                                            totalconcargo,\r\n                                            totalconpropinacargo,\r\n                                            descuentoimporte,\r\n                                            efectivo,\r\n                                            tarjeta,\r\n                                            vales,\r\n                                            otros,\r\n                                            propina,\r\n                                            propinatarjeta,\r\n                                            campoadicional1,\r\n                                            idreservacion,\r\n                                            idcomisionista,\r\n                                            importecomision,\r\n                                            comisionpagada,\r\n                                            fechapagocomision,\r\n                                            foliopagocomision,\r\n                                            tipoventarapida,\r\n                                            callcenter,\r\n                                            idordencompra,\r\n                                            idempresa,\r\n                                            totalsindescuento,\r\n                                            totalalimentos,\r\n                                            totalbebidas,\r\n                                            totalotros,\r\n                                            totaldescuentos,\r\n                                            totaldescuentoalimentos,\r\n                                            totaldescuentobebidas,\r\n                                            totaldescuentootros,\r\n                                            totalcortesias,\r\n                                            totalcortesiaalimentos,\r\n                                            totalcortesiabebidas,\r\n                                            totalcortesiaotros,\r\n                                            totaldescuentoycortesia,\r\n                                            totalalimentossindescuentos,\r\n                                            totalbebidassindescuentos,\r\n                                            totalotrossindescuentos,\r\n                                            descuentocriterio,\r\n                                            descuentomonedero,\r\n                                            idmenucomedor,\r\n                                            subtotalcondescuento,\r\n                                            comisionpax,\r\n                                            procesadointerfaz,\r\n                                            domicilioprogramado,\r\n                                            fechadomicilioprogramado,\r\n                                            numerocuenta,\r\n                                            codigo_unico_af,\r\n                                            EnviadoRW,\r\n                                            usuarioapertura,\r\n                                            autorizacionfolio,\r\n                                            fechalimiteemision,\r\n                                            totalimpuestod1,\r\n                                            totalimpuestod2,\r\n                                            totalimpuestod3,\r\n                                            idmotivocancela,\r\n                                            titulartarjetamonedero,\r\n                                            saldoanteriormonedero,\r\n                                            ncf,\r\n                                            idformadepagoDescuento,\r\n                                            titulartarjetamonederodescuento,\r\n                                            surveycode,\r\n                                            TKC_Authorization,\r\n                                            TKC_Cupon,\r\n                                            TKC_ExpirationDate,\r\n                                            TKC_Recompensa,\r\n                                            campoadicional2,\r\n                                            campoadicional3,\r\n                                            estrateca_CardNumber,\r\n                                            estrateca_VoucherText,\r\n                                            campoadicional4,\r\n                                            campoadicional5,\r\n                                            sacoa_CardNumber,\r\n                                            sacoa_credits,\r\n                                            estrateca_TypeDisccount,\r\n                                            estrateca_DiscountCode,\r\n                                            estrateca_DiscountID,\r\n                                            estrateca_DiscountAmount,\r\n                                            desc_imp_original,\r\n                                            donativo,\r\n                                            totalcondonativo,\r\n                                            totalconpropinacargodonativo,\r\n                                            orderreference,\r\n                                            appname,\r\n                                            paymentproviderid,\r\n                                            paymentprovider,\r\n                                            ChangeStatusSRX,\r\n                                            DateDownload,\r\n                                            empaquetado,\r\n                                            status_domicilio,\r\n                                            asignacion,\r\n                                            enviopagado,\r\n                                            sl_cupon_descuento,\r\n                                            sl_tipo_cupon,\r\n                                            sl_importe_descuento,\r\n                                            TUKI_CardNumber,\r\n                                            TUKI_AccumulatedPoints,\r\n                                            TUKI_CurrentPoints,\r\n                                            sl_num_cupones,\r\n                                            subtotal_ec,\r\n                                            total_ec,\r\n                                            totalconpropinacargo_ec,\r\n                                            mv_room,\r\n                                            mv_lastname)\r\n                            \r\n\r\n\r\n                                            SELECT folio,\r\n                                            seriefolio,\r\n                                            numcheque,\r\n                                            fecha,\r\n                                            salidarepartidor,\r\n                                            arriborepartidor,\r\n                                            cierre,\r\n                                            mesa,\r\n                                            nopersonas,\r\n                                            idmesero,\r\n                                            pagado,\r\n                                            cancelado,\r\n                                            impreso,\r\n                                            impresiones,\r\n                                            cambio,\r\n                                            descuento,\r\n                                            reabiertas,\r\n                                            razoncancelado,\r\n                                            orden,\r\n                                            facturado,\r\n                                            idcliente,\r\n                                            idarearestaurant,\r\n                                            tipodeservicio,\r\n                                            idturno,\r\n                                            usuariocancelo,\r\n                                            comentariodescuento,\r\n                                            estacion,\r\n                                            cambiorepartidor,\r\n                                            usuariodescuento,\r\n                                            fechacancelado,\r\n                                            idtipodescuento,\r\n                                            numerotarjeta,\r\n                                            folionotadeconsumo,\r\n                                            notadeconsumo,\r\n                                            propinapagada,\r\n                                            propinafoliomovtocaja,\r\n                                            puntosmonederogenerados,\r\n                                            propinaincluida,\r\n                                            tarjetadescuento,\r\n                                            porcentajefac,\r\n                                            propinamanual,\r\n                                            usuariopago,\r\n                                            idclientefacturacion,\r\n                                            observaciones,\r\n                                            idclientedomicilio,\r\n                                            iddireccion,\r\n                                            telefonousadodomicilio,\r\n                                            totalarticulos,\r\n                                            subtotal,\r\n                                            subtotalsinimpuestos,\r\n                                            total,\r\n                                            totalconpropina,\r\n                                            totalimpuesto1,\r\n                                            cargo,\r\n                                            totalconcargo,\r\n                                            totalconpropinacargo,\r\n                                            descuentoimporte,\r\n                                            efectivo,\r\n                                            tarjeta,\r\n                                            vales,\r\n                                            otros,\r\n                                            propina,\r\n                                            propinatarjeta,\r\n                                            campoadicional1,\r\n                                            idreservacion,\r\n                                            idcomisionista,\r\n                                            importecomision,\r\n                                            comisionpagada,\r\n                                            fechapagocomision,\r\n                                            foliopagocomision,\r\n                                            tipoventarapida,\r\n                                            callcenter,\r\n                                            idordencompra,\r\n                                            idempresa,\r\n                                            totalsindescuento,\r\n                                            totalalimentos,\r\n                                            totalbebidas,\r\n                                            totalotros,\r\n                                            totaldescuentos,\r\n                                            totaldescuentoalimentos,\r\n                                            totaldescuentobebidas,\r\n                                            totaldescuentootros,\r\n                                            totalcortesias,\r\n                                            totalcortesiaalimentos,\r\n                                            totalcortesiabebidas,\r\n                                            totalcortesiaotros,\r\n                                            totaldescuentoycortesia,\r\n                                            totalalimentossindescuentos,\r\n                                            totalbebidassindescuentos,\r\n                                            totalotrossindescuentos,\r\n                                            descuentocriterio,\r\n                                            descuentomonedero,\r\n                                            idmenucomedor,\r\n                                            subtotalcondescuento,\r\n                                            comisionpax,\r\n                                            procesadointerfaz,\r\n                                            domicilioprogramado,\r\n                                            fechadomicilioprogramado,\r\n                                            numerocuenta,\r\n                                            codigo_unico_af,\r\n                                            EnviadoRW,\r\n                                            usuarioapertura,\r\n                                            autorizacionfolio,\r\n                                            fechalimiteemision,\r\n                                            totalimpuestod1,\r\n                                            totalimpuestod2,\r\n                                            totalimpuestod3,\r\n                                            idmotivocancela,\r\n                                            titulartarjetamonedero,\r\n                                            saldoanteriormonedero,\r\n                                            ncf,\r\n                                            idformadepagoDescuento,\r\n                                            titulartarjetamonederodescuento,\r\n                                            surveycode,\r\n                                            TKC_Authorization,\r\n                                            TKC_Cupon,\r\n                                            TKC_ExpirationDate,\r\n                                            TKC_Recompensa,\r\n                                            campoadicional2,\r\n                                            campoadicional3,\r\n                                            estrateca_CardNumber,\r\n                                            estrateca_VoucherText,\r\n                                            campoadicional4,\r\n                                            campoadicional5,\r\n                                            sacoa_CardNumber,\r\n                                            sacoa_credits,\r\n                                            estrateca_TypeDisccount,\r\n                                            estrateca_DiscountCode,\r\n                                            estrateca_DiscountID,\r\n                                            estrateca_DiscountAmount,\r\n                                            desc_imp_original,\r\n                                            donativo,\r\n                                            totalcondonativo,\r\n                                            totalconpropinacargodonativo,\r\n                                            orderreference,\r\n                                            appname,\r\n                                            paymentproviderid,\r\n                                            paymentprovider,\r\n                                            ChangeStatusSRX,\r\n                                            DateDownload,\r\n                                            empaquetado,\r\n                                            status_domicilio,\r\n                                            asignacion,\r\n                                            enviopagado,\r\n                                            sl_cupon_descuento,\r\n                                            sl_tipo_cupon,\r\n                                            sl_importe_descuento,\r\n                                            TUKI_CardNumber,\r\n                                            TUKI_AccumulatedPoints,\r\n                                            TUKI_CurrentPoints,\r\n                                            sl_num_cupones,\r\n                                            subtotal_ec,\r\n                                            total_ec,\r\n                                            totalconpropinacargo_ec,\r\n                                            mv_room,\r\n                                            mv_lastname\r\n                                            from cheques WHERE idturno='" + text2 + "'\r\n                                    \r\n                                SET IDENTITY_INSERT dbo.chequesf OFF";
						sqlQuery.execQuery(text3);
						text3 = "DELETE FROM CHEQDETF WHERE foliodet in (select folio FROM Cheques where idturno='" + text2 + "')";
						sqlQuery.execQuery(text3);
						text3 = "INSERT INTO cheqdetf\r\n                               (foliodet,\r\n                               movimiento,\r\n                               comanda,\r\n                               cantidad,\r\n                               idproducto,\r\n                               descuento,\r\n                               precio,\r\n                               impuesto1,\r\n                               impuesto2,\r\n                               impuesto3,\r\n                               preciosinimpuestos,\r\n                               tiempo,\r\n                               hora,\r\n                               modificador,\r\n                               mitad,\r\n                               comentario,\r\n                               idestacion,\r\n                               usuariodescuento,\r\n                               comentariodescuento,\r\n                               idtipodescuento,\r\n                               horaproduccion,\r\n                               idproductocompuesto,\r\n                               productocompuestoprincipal,\r\n                               preciocatalogo,\r\n                               marcar,\r\n                               idmeseroproducto,\r\n                               prioridadproduccion,\r\n                               estatuspatin,\r\n                               idcortesia,\r\n                               numerotarjeta,\r\n                               llavemovto,\r\n                               idmovtobillar,\r\n                               estrateca_DiscountCode,\r\n                               estrateca_DiscountID,\r\n                               estrateca_DiscountAmount,\r\n                               preciosinimpuestos_ec,\r\n                               precio_ec,\r\n                               escargoarea)\r\n\r\n\r\n\r\n                               SELECT foliodet,\r\n                               movimiento,\r\n                               comanda,\r\n                               cantidad,\r\n                               idproducto,\r\n                               descuento,\r\n                               precio,\r\n                               impuesto1,\r\n                               impuesto2,\r\n                               impuesto3,\r\n                               preciosinimpuestos,\r\n                               tiempo,\r\n                               hora,\r\n                               modificador,\r\n                               mitad,\r\n                               comentario,\r\n                               idestacion,\r\n                               usuariodescuento,\r\n                               comentariodescuento,\r\n                               idtipodescuento,\r\n                               horaproduccion,\r\n                               idproductocompuesto,\r\n                               productocompuestoprincipal,\r\n                               preciocatalogo,\r\n                               marcar,\r\n                               idmeseroproducto,\r\n                               prioridadproduccion,\r\n                               estatuspatin,\r\n                               idcortesia,\r\n                               numerotarjeta,\r\n                               llavemovto,\r\n                               idmovtobillar,\r\n                               estrateca_DiscountCode,\r\n                               estrateca_DiscountID,\r\n                               estrateca_DiscountAmount,\r\n                               preciosinimpuestos_ec,\r\n                               precio_ec,\r\n                               escargoarea\r\n                               from cheqdet WHERE foliodet in (select folio from cheques where idturno='" + text2 + "' )        \r\n                              ";
						sqlQuery.execQuery(text3);
						text3 = "DELETE FROM chequespagosf WHERE folio in (select folio FROM Cheques where idturno='" + text2 + "')";
						sqlQuery.execQuery(text3);
						text3 = "INSERT INTO chequespagosf\r\n                             (folio,\r\n                              idformadepago,\r\n                              importe,\r\n                              propina,\r\n                              tipodecambio,\r\n                              referencia,\r\n                              sistema_envio,\r\n                              importe_ec,\r\n                              propina_ec)\r\n\r\n\r\n                              SELECT folio,\r\n                              idformadepago,\r\n                              importe,\r\n                              propina,\r\n                              tipodecambio,\r\n                              referencia,\r\n                              sistema_envio,\r\n                              importe_ec,\r\n                              propina_ec\r\n                              from chequespagos WHERE folio in (select folio from cheques where idturno='" + text2 + "' )        \r\n                              ";
						sqlQuery.execQuery(text3);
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
			text = text.Remove(checked(text.Length - 1), 1);
			text3 = string.Concat(new string[]
			{
				"SELECT idturno  FROM Turnos WHERE apertura >= '",
				Tools.ToolsStrFechaIni,
				"' and cierre <='",
				Tools.ToolsStrFechaFin,
				"' and idturno not in (",
				text,
				")  "
			});
			SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery.execReader(text3);
			bool hasRows = sqlDataReader.HasRows;
			if (hasRows)
			{
				while (sqlDataReader.Read())
				{
					string text4 = Conversions.ToString(sqlDataReader[0]);
					text3 = "DELETE FROM turnosf WHERE idturno='" + text4 + "'";
					sqlQuery.execQuery(text3);
					text3 = "SET IDENTITY_INSERT dbo.turnosf ON\r\n\r\n                                INSERT INTO turnosf  (idturnointerno , idturno  , fondo , apertura  , cierre , idestacion , cajero , efectivo , tarjeta , vales , credito , procesadoweb , idempresa , enviadoacentral , fechaenviado , usuarioenvio , offline , fondodolares)\r\n                                SELECT idturnointerno , idturno  , fondo , apertura  , cierre , idestacion , cajero , efectivo , tarjeta , vales , credito , '0' , idempresa , enviadoacentral , fechaenviado , usuarioenvio , offline , fondodolares \r\n                                from turnos WHERE idturno='" + text4 + "'\r\n                                    \r\n                                SET IDENTITY_INSERT dbo.turnosf OFF";
					sqlQuery.execQuery(text3);
					text3 = "DELETE FROM chequesf WHERE idturno='" + text4 + "'";
					sqlQuery.execQuery(text3);
					text3 = "SET IDENTITY_INSERT dbo.chequesf ON\r\n\r\n                               INSERT INTO chequesf\r\n                                           (folio,\r\n                                            seriefolio,\r\n                                            numcheque,\r\n                                            fecha,\r\n                                            salidarepartidor,\r\n                                            arriborepartidor,\r\n                                            cierre,\r\n                                            mesa,\r\n                                            nopersonas,\r\n                                            idmesero,\r\n                                            pagado,\r\n                                            cancelado,\r\n                                            impreso,\r\n                                            impresiones,\r\n                                            cambio,\r\n                                            descuento,\r\n                                            reabiertas,\r\n                                            razoncancelado,\r\n                                            orden,\r\n                                            facturado,\r\n                                            idcliente,\r\n                                            idarearestaurant,                                    \r\n                                            tipodeservicio,\r\n                                            idturno,\r\n                                            usuariocancelo,\r\n                                            comentariodescuento,\r\n                                            estacion,\r\n                                            cambiorepartidor,\r\n                                            usuariodescuento,\r\n                                            fechacancelado,\r\n                                            idtipodescuento,\r\n                                            numerotarjeta,\r\n                                            folionotadeconsumo,\r\n                                            notadeconsumo,\r\n                                            propinapagada,\r\n                                            propinafoliomovtocaja,\r\n                                            puntosmonederogenerados,\r\n                                            propinaincluida,\r\n                                            tarjetadescuento,\r\n                                            porcentajefac,\r\n                                            propinamanual,\r\n                                            usuariopago,\r\n                                            idclientefacturacion,\r\n                                            observaciones,\r\n                                            idclientedomicilio,\r\n                                            iddireccion,\r\n                                            telefonousadodomicilio,\r\n                                            totalarticulos,\r\n                                            subtotal,\r\n                                            subtotalsinimpuestos,\r\n                                            total,\r\n                                            totalconpropina,\r\n                                            totalimpuesto1,\r\n                                            cargo,\r\n                                            totalconcargo,\r\n                                            totalconpropinacargo,\r\n                                            descuentoimporte,\r\n                                            efectivo,\r\n                                            tarjeta,\r\n                                            vales,\r\n                                            otros,\r\n                                            propina,\r\n                                            propinatarjeta,\r\n                                            campoadicional1,\r\n                                            idreservacion,\r\n                                            idcomisionista,\r\n                                            importecomision,\r\n                                            comisionpagada,\r\n                                            fechapagocomision,\r\n                                            foliopagocomision,\r\n                                            tipoventarapida,\r\n                                            callcenter,\r\n                                            idordencompra,\r\n                                            idempresa,\r\n                                            totalsindescuento,\r\n                                            totalalimentos,\r\n                                            totalbebidas,\r\n                                            totalotros,\r\n                                            totaldescuentos,\r\n                                            totaldescuentoalimentos,\r\n                                            totaldescuentobebidas,\r\n                                            totaldescuentootros,\r\n                                            totalcortesias,\r\n                                            totalcortesiaalimentos,\r\n                                            totalcortesiabebidas,\r\n                                            totalcortesiaotros,\r\n                                            totaldescuentoycortesia,\r\n                                            totalalimentossindescuentos,\r\n                                            totalbebidassindescuentos,\r\n                                            totalotrossindescuentos,\r\n                                            descuentocriterio,\r\n                                            descuentomonedero,\r\n                                            idmenucomedor,\r\n                                            subtotalcondescuento,\r\n                                            comisionpax,\r\n                                            procesadointerfaz,\r\n                                            domicilioprogramado,\r\n                                            fechadomicilioprogramado,\r\n                                            numerocuenta,\r\n                                            codigo_unico_af,\r\n                                            EnviadoRW,\r\n                                            usuarioapertura,\r\n                                            autorizacionfolio,\r\n                                            fechalimiteemision,\r\n                                            totalimpuestod1,\r\n                                            totalimpuestod2,\r\n                                            totalimpuestod3,\r\n                                            idmotivocancela,\r\n                                            titulartarjetamonedero,\r\n                                            saldoanteriormonedero,\r\n                                            ncf,\r\n                                            idformadepagoDescuento,\r\n                                            titulartarjetamonederodescuento,\r\n                                            surveycode,\r\n                                            TKC_Authorization,\r\n                                            TKC_Cupon,\r\n                                            TKC_ExpirationDate,\r\n                                            TKC_Recompensa,\r\n                                            campoadicional2,\r\n                                            campoadicional3,\r\n                                            estrateca_CardNumber,\r\n                                            estrateca_VoucherText,\r\n                                            campoadicional4,\r\n                                            campoadicional5,\r\n                                            sacoa_CardNumber,\r\n                                            sacoa_credits,\r\n                                            estrateca_TypeDisccount,\r\n                                            estrateca_DiscountCode,\r\n                                            estrateca_DiscountID,\r\n                                            estrateca_DiscountAmount,\r\n                                            desc_imp_original,\r\n                                            donativo,\r\n                                            totalcondonativo,\r\n                                            totalconpropinacargodonativo,\r\n                                            orderreference,\r\n                                            appname,\r\n                                            paymentproviderid,\r\n                                            paymentprovider,\r\n                                            ChangeStatusSRX,\r\n                                            DateDownload,\r\n                                            empaquetado,\r\n                                            status_domicilio,\r\n                                            asignacion,\r\n                                            enviopagado,\r\n                                            sl_cupon_descuento,\r\n                                            sl_tipo_cupon,\r\n                                            sl_importe_descuento,\r\n                                            TUKI_CardNumber,\r\n                                            TUKI_AccumulatedPoints,\r\n                                            TUKI_CurrentPoints,\r\n                                            sl_num_cupones,\r\n                                            subtotal_ec,\r\n                                            total_ec,\r\n                                            totalconpropinacargo_ec,\r\n                                            mv_room,\r\n                                            mv_lastname)\r\n                            \r\n\r\n\r\n                                            SELECT folio,\r\n                                            seriefolio,\r\n                                            numcheque,\r\n                                            fecha,\r\n                                            salidarepartidor,\r\n                                            arriborepartidor,\r\n                                            cierre,\r\n                                            mesa,\r\n                                            nopersonas,\r\n                                            idmesero,\r\n                                            pagado,\r\n                                            cancelado,\r\n                                            impreso,\r\n                                            impresiones,\r\n                                            cambio,\r\n                                            descuento,\r\n                                            reabiertas,\r\n                                            razoncancelado,\r\n                                            orden,\r\n                                            facturado,\r\n                                            idcliente,\r\n                                            idarearestaurant,\r\n                                            tipodeservicio,\r\n                                            idturno,\r\n                                            usuariocancelo,\r\n                                            comentariodescuento,\r\n                                            estacion,\r\n                                            cambiorepartidor,\r\n                                            usuariodescuento,\r\n                                            fechacancelado,\r\n                                            idtipodescuento,\r\n                                            numerotarjeta,\r\n                                            folionotadeconsumo,\r\n                                            notadeconsumo,\r\n                                            propinapagada,\r\n                                            propinafoliomovtocaja,\r\n                                            puntosmonederogenerados,\r\n                                            propinaincluida,\r\n                                            tarjetadescuento,\r\n                                            porcentajefac,\r\n                                            propinamanual,\r\n                                            usuariopago,\r\n                                            idclientefacturacion,\r\n                                            observaciones,\r\n                                            idclientedomicilio,\r\n                                            iddireccion,\r\n                                            telefonousadodomicilio,\r\n                                            totalarticulos,\r\n                                            subtotal,\r\n                                            subtotalsinimpuestos,\r\n                                            total,\r\n                                            totalconpropina,\r\n                                            totalimpuesto1,\r\n                                            cargo,\r\n                                            totalconcargo,\r\n                                            totalconpropinacargo,\r\n                                            descuentoimporte,\r\n                                            efectivo,\r\n                                            tarjeta,\r\n                                            vales,\r\n                                            otros,\r\n                                            propina,\r\n                                            propinatarjeta,\r\n                                            campoadicional1,\r\n                                            idreservacion,\r\n                                            idcomisionista,\r\n                                            importecomision,\r\n                                            comisionpagada,\r\n                                            fechapagocomision,\r\n                                            foliopagocomision,\r\n                                            tipoventarapida,\r\n                                            callcenter,\r\n                                            idordencompra,\r\n                                            idempresa,\r\n                                            totalsindescuento,\r\n                                            totalalimentos,\r\n                                            totalbebidas,\r\n                                            totalotros,\r\n                                            totaldescuentos,\r\n                                            totaldescuentoalimentos,\r\n                                            totaldescuentobebidas,\r\n                                            totaldescuentootros,\r\n                                            totalcortesias,\r\n                                            totalcortesiaalimentos,\r\n                                            totalcortesiabebidas,\r\n                                            totalcortesiaotros,\r\n                                            totaldescuentoycortesia,\r\n                                            totalalimentossindescuentos,\r\n                                            totalbebidassindescuentos,\r\n                                            totalotrossindescuentos,\r\n                                            descuentocriterio,\r\n                                            descuentomonedero,\r\n                                            idmenucomedor,\r\n                                            subtotalcondescuento,\r\n                                            comisionpax,\r\n                                            procesadointerfaz,\r\n                                            domicilioprogramado,\r\n                                            fechadomicilioprogramado,\r\n                                            numerocuenta,\r\n                                            codigo_unico_af,\r\n                                            EnviadoRW,\r\n                                            usuarioapertura,\r\n                                            autorizacionfolio,\r\n                                            fechalimiteemision,\r\n                                            totalimpuestod1,\r\n                                            totalimpuestod2,\r\n                                            totalimpuestod3,\r\n                                            idmotivocancela,\r\n                                            titulartarjetamonedero,\r\n                                            saldoanteriormonedero,\r\n                                            ncf,\r\n                                            idformadepagoDescuento,\r\n                                            titulartarjetamonederodescuento,\r\n                                            surveycode,\r\n                                            TKC_Authorization,\r\n                                            TKC_Cupon,\r\n                                            TKC_ExpirationDate,\r\n                                            TKC_Recompensa,\r\n                                            campoadicional2,\r\n                                            campoadicional3,\r\n                                            estrateca_CardNumber,\r\n                                            estrateca_VoucherText,\r\n                                            campoadicional4,\r\n                                            campoadicional5,\r\n                                            sacoa_CardNumber,\r\n                                            sacoa_credits,\r\n                                            estrateca_TypeDisccount,\r\n                                            estrateca_DiscountCode,\r\n                                            estrateca_DiscountID,\r\n                                            estrateca_DiscountAmount,\r\n                                            desc_imp_original,\r\n                                            donativo,\r\n                                            totalcondonativo,\r\n                                            totalconpropinacargodonativo,\r\n                                            orderreference,\r\n                                            appname,\r\n                                            paymentproviderid,\r\n                                            paymentprovider,\r\n                                            ChangeStatusSRX,\r\n                                            DateDownload,\r\n                                            empaquetado,\r\n                                            status_domicilio,\r\n                                            asignacion,\r\n                                            enviopagado,\r\n                                            sl_cupon_descuento,\r\n                                            sl_tipo_cupon,\r\n                                            sl_importe_descuento,\r\n                                            TUKI_CardNumber,\r\n                                            TUKI_AccumulatedPoints,\r\n                                            TUKI_CurrentPoints,\r\n                                            sl_num_cupones,\r\n                                            subtotal_ec,\r\n                                            total_ec,\r\n                                            totalconpropinacargo_ec,\r\n                                            mv_room,\r\n                                            mv_lastname\r\n                                            from cheques WHERE idturno='" + text4 + "'\r\n                                    \r\n                                SET IDENTITY_INSERT dbo.chequesf OFF";
					sqlQuery.execQuery(text3);
					text3 = "DELETE FROM CHEQDETF WHERE foliodet in (select folio FROM Cheques where idturno='" + text4 + "')";
					sqlQuery.execQuery(text3);
					text3 = "INSERT INTO cheqdetf\r\n                               (foliodet,\r\n                               movimiento,\r\n                               comanda,\r\n                               cantidad,\r\n                               idproducto,\r\n                               descuento,\r\n                               precio,\r\n                               impuesto1,\r\n                               impuesto2,\r\n                               impuesto3,\r\n                               preciosinimpuestos,\r\n                               tiempo,\r\n                               hora,\r\n                               modificador,\r\n                               mitad,\r\n                               comentario,\r\n                               idestacion,\r\n                               usuariodescuento,\r\n                               comentariodescuento,\r\n                               idtipodescuento,\r\n                               horaproduccion,\r\n                               idproductocompuesto,\r\n                               productocompuestoprincipal,\r\n                               preciocatalogo,\r\n                               marcar,\r\n                               idmeseroproducto,\r\n                               prioridadproduccion,\r\n                               estatuspatin,\r\n                               idcortesia,\r\n                               numerotarjeta,\r\n                               llavemovto,\r\n                               idmovtobillar,\r\n                               estrateca_DiscountCode,\r\n                               estrateca_DiscountID,\r\n                               estrateca_DiscountAmount,\r\n                               preciosinimpuestos_ec,\r\n                               precio_ec,\r\n                               escargoarea)\r\n\r\n\r\n\r\n                               SELECT foliodet,\r\n                               movimiento,\r\n                               comanda,\r\n                               cantidad,\r\n                               idproducto,\r\n                               descuento,\r\n                               precio,\r\n                               impuesto1,\r\n                               impuesto2,\r\n                               impuesto3,\r\n                               preciosinimpuestos,\r\n                               tiempo,\r\n                               hora,\r\n                               modificador,\r\n                               mitad,\r\n                               comentario,\r\n                               idestacion,\r\n                               usuariodescuento,\r\n                               comentariodescuento,\r\n                               idtipodescuento,\r\n                               horaproduccion,\r\n                               idproductocompuesto,\r\n                               productocompuestoprincipal,\r\n                               preciocatalogo,\r\n                               marcar,\r\n                               idmeseroproducto,\r\n                               prioridadproduccion,\r\n                               estatuspatin,\r\n                               idcortesia,\r\n                               numerotarjeta,\r\n                               llavemovto,\r\n                               idmovtobillar,\r\n                               estrateca_DiscountCode,\r\n                               estrateca_DiscountID,\r\n                               estrateca_DiscountAmount,\r\n                               preciosinimpuestos_ec,\r\n                               precio_ec,\r\n                               escargoarea\r\n                               from cheqdet WHERE foliodet in (select folio from cheques where idturno='" + text4 + "' )        \r\n                              ";
					sqlQuery.execQuery(text3);
					text3 = "DELETE FROM chequespagosf WHERE folio in (select folio FROM Cheques where idturno='" + text4 + "')";
					sqlQuery.execQuery(text3);
					text3 = "INSERT INTO chequespagosf\r\n                             (folio,\r\n                              idformadepago,\r\n                              importe,\r\n                              propina,\r\n                              tipodecambio,\r\n                              referencia,\r\n                              sistema_envio,\r\n                              importe_ec,\r\n                              propina_ec)\r\n\r\n\r\n                              SELECT folio,\r\n                              idformadepago,\r\n                              importe,\r\n                              propina,\r\n                              tipodecambio,\r\n                              referencia,\r\n                              sistema_envio,\r\n                              importe_ec,\r\n                              propina_ec\r\n                              from chequespagos WHERE folio in (select folio from cheques where idturno='" + text4 + "' )        \r\n                              ";
					sqlQuery.execQuery(text3);
				}
			}
			sqlDataReader.Close();
			Tools.AceptaCierraVentasFiscales = 1;
			base.Close();
		}

		// Token: 0x06000207 RID: 519 RVA: 0x00002EDB File Offset: 0x000012DB
		private void btnCancelar_Click(object sender, EventArgs e)
		{
			Tools.AceptaCierraVentasFiscales = 0;
			base.Close();
		}
	}
}



