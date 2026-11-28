using System;
using System.Collections;
using System.Collections.Generic;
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
	// Token: 0x0200000C RID: 12
	[DesignerGenerated]
	public partial class FormModificarTicket : Form
	{
		// Token: 0x060000A2 RID: 162 RVA: 0x000024BE File Offset: 0x000008BE
		public FormModificarTicket()
		{
			base.Load += this.FormModificarTicket_Load;
			this.InitializeComponent();
			Theme.Apply(this);
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x060000A5 RID: 165 RVA: 0x000024DE File Offset: 0x000008DE
		// (set) Token: 0x060000A6 RID: 166 RVA: 0x000024E8 File Offset: 0x000008E8
		private Panel _Panel1;
		internal virtual Panel Panel1
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x060000A7 RID: 167 RVA: 0x000024F1 File Offset: 0x000008F1
		// (set) Token: 0x060000A8 RID: 168 RVA: 0x000024FB File Offset: 0x000008FB
		private Label _lblFechaInicio;
		internal virtual Label lblFechaInicio
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x060000A9 RID: 169 RVA: 0x00002504 File Offset: 0x00000904
		// (set) Token: 0x060000AA RID: 170 RVA: 0x0000250E File Offset: 0x0000090E
		private Label _lblFechaFin;
		internal virtual Label lblFechaFin
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x060000AB RID: 171 RVA: 0x00002517 File Offset: 0x00000917
		// (set) Token: 0x060000AC RID: 172 RVA: 0x00002521 File Offset: 0x00000921
		private Label _Label19;
		internal virtual Label Label19
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x060000AD RID: 173 RVA: 0x0000252A File Offset: 0x0000092A
		// (set) Token: 0x060000AE RID: 174 RVA: 0x00002534 File Offset: 0x00000934
		private GroupBox _groupPeriodo;
		internal virtual GroupBox groupPeriodo
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x060000AF RID: 175 RVA: 0x0000253D File Offset: 0x0000093D
		// (set) Token: 0x060000B0 RID: 176 RVA: 0x00002547 File Offset: 0x00000947
		private Label _Label27;
		internal virtual Label Label27
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x060000B1 RID: 177 RVA: 0x00002550 File Offset: 0x00000950
		// (set) Token: 0x060000B2 RID: 178 RVA: 0x0000255A File Offset: 0x0000095A
		private PictureBox _BtnHorario;
		internal virtual PictureBox BtnHorario
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x060000B3 RID: 179 RVA: 0x00002563 File Offset: 0x00000963
		// (set) Token: 0x060000B4 RID: 180 RVA: 0x0000256D File Offset: 0x0000096D
		private Label _Label18;
		internal virtual Label Label18
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x060000B5 RID: 181 RVA: 0x00002576 File Offset: 0x00000976
		// (set) Token: 0x060000B6 RID: 182 RVA: 0x000170B8 File Offset: 0x000154B8
		private ComboBox _ComboBox1;
		internal virtual ComboBox ComboBox1
		{
			[CompilerGenerated]
			get
			{
				return this._ComboBox1;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.ComboBox1_SelectedIndexChanged);
				ComboBox comboBox = this._ComboBox1;
				if (comboBox != null)
				{
					comboBox.SelectedIndexChanged -= eventHandler;
				}
				this._ComboBox1 = value;
				comboBox = this._ComboBox1;
				if (comboBox != null)
				{
					comboBox.SelectedIndexChanged += eventHandler;
				}
			}
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x060000B7 RID: 183 RVA: 0x00002580 File Offset: 0x00000980
		// (set) Token: 0x060000B8 RID: 184 RVA: 0x0000258A File Offset: 0x0000098A
		private Label _lblfechahoy;
		internal virtual Label lblfechahoy
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x060000B9 RID: 185 RVA: 0x00002593 File Offset: 0x00000993
		// (set) Token: 0x060000BA RID: 186 RVA: 0x0000259D File Offset: 0x0000099D
		private Label _Label17;
		internal virtual Label Label17
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x060000BB RID: 187 RVA: 0x000025A6 File Offset: 0x000009A6
		// (set) Token: 0x060000BC RID: 188 RVA: 0x000170FC File Offset: 0x000154FC
		private ComboBox _cmbAnio;
		internal virtual ComboBox cmbAnio
		{
			[CompilerGenerated]
			get
			{
				return this._cmbAnio;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.cmbAnio_SelectedIndexChanged);
				ComboBox comboBox = this._cmbAnio;
				if (comboBox != null)
				{
					comboBox.SelectedIndexChanged -= eventHandler;
				}
				this._cmbAnio = value;
				comboBox = this._cmbAnio;
				if (comboBox != null)
				{
					comboBox.SelectedIndexChanged += eventHandler;
				}
			}
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x060000BD RID: 189 RVA: 0x000025B0 File Offset: 0x000009B0
		// (set) Token: 0x060000BE RID: 190 RVA: 0x000025BA File Offset: 0x000009BA
		private DateTimePicker _dateHoraFin;
		internal virtual DateTimePicker dateHoraFin
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x060000BF RID: 191 RVA: 0x000025C3 File Offset: 0x000009C3
		// (set) Token: 0x060000C0 RID: 192 RVA: 0x000025CD File Offset: 0x000009CD
		private DateTimePicker _dateHoraIni;
		internal virtual DateTimePicker dateHoraIni
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x060000C1 RID: 193 RVA: 0x000025D6 File Offset: 0x000009D6
		// (set) Token: 0x060000C2 RID: 194 RVA: 0x000025E0 File Offset: 0x000009E0
		private DateTimePicker _dateFechaFin;
		internal virtual DateTimePicker dateFechaFin
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x060000C3 RID: 195 RVA: 0x000025E9 File Offset: 0x000009E9
		// (set) Token: 0x060000C4 RID: 196 RVA: 0x000025F3 File Offset: 0x000009F3
		private Label _Label3;
		internal virtual Label Label3
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x060000C5 RID: 197 RVA: 0x000025FC File Offset: 0x000009FC
		// (set) Token: 0x060000C6 RID: 198 RVA: 0x00002606 File Offset: 0x00000A06
		private DateTimePicker _dateFechaIni;
		internal virtual DateTimePicker dateFechaIni
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x060000C7 RID: 199 RVA: 0x0000260F File Offset: 0x00000A0F
		// (set) Token: 0x060000C8 RID: 200 RVA: 0x00002619 File Offset: 0x00000A19
		private Label _Label8;
		internal virtual Label Label8
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x060000C9 RID: 201 RVA: 0x00002622 File Offset: 0x00000A22
		// (set) Token: 0x060000CA RID: 202 RVA: 0x0000262C File Offset: 0x00000A2C
		private GroupBox _groupParametros;
		internal virtual GroupBox groupParametros
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x060000CB RID: 203 RVA: 0x00002635 File Offset: 0x00000A35
		// (set) Token: 0x060000CC RID: 204 RVA: 0x0000263F File Offset: 0x00000A3F
		private ComboBox _cmbxEmpresa;
		internal virtual ComboBox cmbxEmpresa
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x060000CD RID: 205 RVA: 0x00002648 File Offset: 0x00000A48
		// (set) Token: 0x060000CE RID: 206 RVA: 0x00002652 File Offset: 0x00000A52
		private Label _Label4;
		internal virtual Label Label4
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x060000CF RID: 207 RVA: 0x0000265B File Offset: 0x00000A5B
		// (set) Token: 0x060000D0 RID: 208 RVA: 0x00002665 File Offset: 0x00000A65
		private ComboBox _cmbxTipo;
		internal virtual ComboBox cmbxTipo
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x060000D1 RID: 209 RVA: 0x0000266E File Offset: 0x00000A6E
		// (set) Token: 0x060000D2 RID: 210 RVA: 0x00002678 File Offset: 0x00000A78
		private Label _Label5;
		internal virtual Label Label5
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x060000D3 RID: 211 RVA: 0x00002681 File Offset: 0x00000A81
		// (set) Token: 0x060000D4 RID: 212 RVA: 0x00017140 File Offset: 0x00015540
		private Button _btnVistaPrevia;
		internal virtual Button btnVistaPrevia
		{
			[CompilerGenerated]
			get
			{
				return this._btnVistaPrevia;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.btnVistaPrevia_Click);
				Button button = this._btnVistaPrevia;
				if (button != null)
				{
					button.Click -= eventHandler;
				}
				this._btnVistaPrevia = value;
				button = this._btnVistaPrevia;
				if (button != null)
				{
					button.Click += eventHandler;
				}
			}
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x060000D5 RID: 213 RVA: 0x0000268B File Offset: 0x00000A8B
		// (set) Token: 0x060000D6 RID: 214 RVA: 0x00002695 File Offset: 0x00000A95
		private CheckBox _chkReemplazar;
		internal virtual CheckBox chkReemplazar
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x060000D7 RID: 215 RVA: 0x0000269E File Offset: 0x00000A9E
		// (set) Token: 0x060000D8 RID: 216 RVA: 0x000026A8 File Offset: 0x00000AA8
		private Label _Label32;
		internal virtual Label Label32
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x060000D9 RID: 217 RVA: 0x000026B1 File Offset: 0x00000AB1
		// (set) Token: 0x060000DA RID: 218 RVA: 0x000026BB File Offset: 0x00000ABB
		private Panel _Panel13;
		internal virtual Panel Panel13
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x060000DB RID: 219 RVA: 0x000026C4 File Offset: 0x00000AC4
		// (set) Token: 0x060000DC RID: 220 RVA: 0x000026CE File Offset: 0x00000ACE
		private Label _Label31;
		internal virtual Label Label31
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x060000DD RID: 221 RVA: 0x000026D7 File Offset: 0x00000AD7
		// (set) Token: 0x060000DE RID: 222 RVA: 0x000026E1 File Offset: 0x00000AE1
		private Panel _Panel3;
		internal virtual Panel Panel3
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x060000DF RID: 223 RVA: 0x000026EA File Offset: 0x00000AEA
		// (set) Token: 0x060000E0 RID: 224 RVA: 0x000026F4 File Offset: 0x00000AF4
		private Label _Label30;
		internal virtual Label Label30
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x060000E1 RID: 225 RVA: 0x000026FD File Offset: 0x00000AFD
		// (set) Token: 0x060000E2 RID: 226 RVA: 0x00002707 File Offset: 0x00000B07
		private Panel _Panel4;
		internal virtual Panel Panel4
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x060000E3 RID: 227 RVA: 0x00002710 File Offset: 0x00000B10
		// (set) Token: 0x060000E4 RID: 228 RVA: 0x0000271A File Offset: 0x00000B1A
		private Label _Label1;
		internal virtual Label Label1
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x060000E5 RID: 229 RVA: 0x00002723 File Offset: 0x00000B23
		// (set) Token: 0x060000E6 RID: 230 RVA: 0x0000272D File Offset: 0x00000B2D
		private Panel _Panel7;
		internal virtual Panel Panel7
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x060000E7 RID: 231 RVA: 0x00002736 File Offset: 0x00000B36
		// (set) Token: 0x060000E8 RID: 232 RVA: 0x00002740 File Offset: 0x00000B40
		private Panel _Panel14;
		internal virtual Panel Panel14
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x060000E9 RID: 233 RVA: 0x00002749 File Offset: 0x00000B49
		// (set) Token: 0x060000EA RID: 234 RVA: 0x00017184 File Offset: 0x00015584
		private DataGridView _DgvTicketsPeriodo;
		internal virtual DataGridView DgvTicketsPeriodo
		{
			[CompilerGenerated]
			get
			{
				return this._DgvTicketsPeriodo;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				DataGridViewCellEventHandler dataGridViewCellEventHandler = new DataGridViewCellEventHandler(this.DgvTicketsPeriodo_CellContentClick);
				DataGridViewCellEventHandler dataGridViewCellEventHandler2 = new DataGridViewCellEventHandler(this.DgvTicketsPeriodo_CellDoubleClick);
				DataGridView dataGridView = this._DgvTicketsPeriodo;
				if (dataGridView != null)
				{
					dataGridView.CellContentClick -= dataGridViewCellEventHandler;
					dataGridView.CellDoubleClick -= dataGridViewCellEventHandler2;
				}
				this._DgvTicketsPeriodo = value;
				dataGridView = this._DgvTicketsPeriodo;
				if (dataGridView != null)
				{
					dataGridView.CellContentClick += dataGridViewCellEventHandler;
					dataGridView.CellDoubleClick += dataGridViewCellEventHandler2;
				}
			}
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x060000EB RID: 235 RVA: 0x00002753 File Offset: 0x00000B53
		// (set) Token: 0x060000EC RID: 236 RVA: 0x0000275D File Offset: 0x00000B5D
		private Panel _Panel2;
		internal virtual Panel Panel2
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x060000ED RID: 237 RVA: 0x00002766 File Offset: 0x00000B66
		// (set) Token: 0x060000EE RID: 238 RVA: 0x00002770 File Offset: 0x00000B70
		private Panel _Panel6;
		internal virtual Panel Panel6
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x060000EF RID: 239 RVA: 0x00002779 File Offset: 0x00000B79
		// (set) Token: 0x060000F0 RID: 240 RVA: 0x00002783 File Offset: 0x00000B83
		private Panel _Panel_MovtosTicket;
		internal virtual Panel Panel_MovtosTicket
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x060000F1 RID: 241 RVA: 0x0000278C File Offset: 0x00000B8C
		// (set) Token: 0x060000F2 RID: 242 RVA: 0x000171E4 File Offset: 0x000155E4
		private Button _btnAddMovto;
		internal virtual Button btnAddMovto
		{
			[CompilerGenerated]
			get
			{
				return this._btnAddMovto;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.btnAddMovto_Click);
				Button button = this._btnAddMovto;
				if (button != null)
				{
					button.Click -= eventHandler;
				}
				this._btnAddMovto = value;
				button = this._btnAddMovto;
				if (button != null)
				{
					button.Click += eventHandler;
				}
			}
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x060000F3 RID: 243 RVA: 0x00002796 File Offset: 0x00000B96
		// (set) Token: 0x060000F4 RID: 244 RVA: 0x00017228 File Offset: 0x00015628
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

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x060000F5 RID: 245 RVA: 0x000027A0 File Offset: 0x00000BA0
		// (set) Token: 0x060000F6 RID: 246 RVA: 0x0001726C File Offset: 0x0001566C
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

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x060000F7 RID: 247 RVA: 0x000027AA File Offset: 0x00000BAA
		// (set) Token: 0x060000F8 RID: 248 RVA: 0x000027B4 File Offset: 0x00000BB4
		private Label _Label9;
		internal virtual Label Label9
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x060000F9 RID: 249 RVA: 0x000027BD File Offset: 0x00000BBD
		// (set) Token: 0x060000FA RID: 250 RVA: 0x000027C7 File Offset: 0x00000BC7
		private TextBox _txtTotal;
		internal virtual TextBox txtTotal
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x060000FB RID: 251 RVA: 0x000027D0 File Offset: 0x00000BD0
		// (set) Token: 0x060000FC RID: 252 RVA: 0x000027DA File Offset: 0x00000BDA
		private Label _Label7;
		internal virtual Label Label7
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x060000FD RID: 253 RVA: 0x000027E3 File Offset: 0x00000BE3
		// (set) Token: 0x060000FE RID: 254 RVA: 0x000027ED File Offset: 0x00000BED
		private Label _Label2;
		internal virtual Label Label2
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x060000FF RID: 255 RVA: 0x000027F6 File Offset: 0x00000BF6
		// (set) Token: 0x06000100 RID: 256 RVA: 0x00002800 File Offset: 0x00000C00
		private TextBox _txtSubtotal;
		internal virtual TextBox txtSubtotal
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x06000101 RID: 257 RVA: 0x00002809 File Offset: 0x00000C09
		// (set) Token: 0x06000102 RID: 258 RVA: 0x000172B0 File Offset: 0x000156B0
		private TextBox _txtDescuento;
		internal virtual TextBox txtDescuento
		{
			[CompilerGenerated]
			get
			{
				return this._txtDescuento;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.txtDescuento_TextChanged);
				TextBox textBox = this._txtDescuento;
				if (textBox != null)
				{
					textBox.TextChanged -= eventHandler;
				}
				this._txtDescuento = value;
				textBox = this._txtDescuento;
				if (textBox != null)
				{
					textBox.TextChanged += eventHandler;
				}
			}
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x06000103 RID: 259 RVA: 0x00002813 File Offset: 0x00000C13
		// (set) Token: 0x06000104 RID: 260 RVA: 0x0000281D File Offset: 0x00000C1D
		private TextBox _txtPropina;
		internal virtual TextBox txtPropina
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x06000105 RID: 261 RVA: 0x00002826 File Offset: 0x00000C26
		// (set) Token: 0x06000106 RID: 262 RVA: 0x00002830 File Offset: 0x00000C30
		private Label _Label6;
		internal virtual Label Label6
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x06000107 RID: 263 RVA: 0x00002839 File Offset: 0x00000C39
		// (set) Token: 0x06000108 RID: 264 RVA: 0x00002843 File Offset: 0x00000C43
		private Label _lblPropina;
		internal virtual Label lblPropina
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x06000109 RID: 265 RVA: 0x0000284C File Offset: 0x00000C4C
		// (set) Token: 0x0600010A RID: 266 RVA: 0x00002856 File Offset: 0x00000C56
		private GroupBox _GroupBox2;
		internal virtual GroupBox GroupBox2
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x0600010B RID: 267 RVA: 0x0000285F File Offset: 0x00000C5F
		// (set) Token: 0x0600010C RID: 268 RVA: 0x00002869 File Offset: 0x00000C69
		private Label _Label10;
		internal virtual Label Label10
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x0600010D RID: 269 RVA: 0x00002872 File Offset: 0x00000C72
		// (set) Token: 0x0600010E RID: 270 RVA: 0x0000287C File Offset: 0x00000C7C
		private TextBox _txtBuscarFolio;
		public virtual TextBox txtBuscarFolio
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x0600010F RID: 271 RVA: 0x00002885 File Offset: 0x00000C85
		// (set) Token: 0x06000110 RID: 272 RVA: 0x0000288F File Offset: 0x00000C8F
		private TextBox _txtSerie;
		internal virtual TextBox txtSerie
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x06000111 RID: 273 RVA: 0x00002898 File Offset: 0x00000C98
		// (set) Token: 0x06000112 RID: 274 RVA: 0x000028A2 File Offset: 0x00000CA2
		private Label _lblSerie;
		internal virtual Label lblSerie
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x06000113 RID: 275 RVA: 0x000028AB File Offset: 0x00000CAB
		// (set) Token: 0x06000114 RID: 276 RVA: 0x000028B5 File Offset: 0x00000CB5
		private CheckBox _CheckBox_Facturado;
		internal virtual CheckBox CheckBox_Facturado
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x06000115 RID: 277 RVA: 0x000028BE File Offset: 0x00000CBE
		// (set) Token: 0x06000116 RID: 278 RVA: 0x000172F4 File Offset: 0x000156F4
		private Button _Button4;
		internal virtual Button Button4
		{
			[CompilerGenerated]
			get
			{
				return this._Button4;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.Button4_Click);
				Button button = this._Button4;
				if (button != null)
				{
					button.Click -= eventHandler;
				}
				this._Button4 = value;
				button = this._Button4;
				if (button != null)
				{
					button.Click += eventHandler;
				}
			}
		}

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x06000117 RID: 279 RVA: 0x000028C8 File Offset: 0x00000CC8
		// (set) Token: 0x06000118 RID: 280 RVA: 0x00017338 File Offset: 0x00015738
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
				DataGridViewCellFormattingEventHandler dataGridViewCellFormattingEventHandler = new DataGridViewCellFormattingEventHandler(this.dgvNotas_CellFormatting);
				DataGridViewCellEventHandler dataGridViewCellEventHandler = new DataGridViewCellEventHandler(this.dgvNotas_CellClick);
				DataGridViewCellEventHandler dataGridViewCellEventHandler2 = new DataGridViewCellEventHandler(this.dgvNotas_CellContentClick_1);
				DataGridViewCellValidatingEventHandler dataGridViewCellValidatingEventHandler = new DataGridViewCellValidatingEventHandler(this.dgvNotas_CellValidating);
				DataGridViewCellMouseEventHandler dataGridViewCellMouseEventHandler = new DataGridViewCellMouseEventHandler(this.dgvNotas_CellMouseMove);
				DataGridViewCellEventHandler dataGridViewCellEventHandler3 = new DataGridViewCellEventHandler(this.dgvNotas_CellMouseLeave);
				DataGridViewCellMouseEventHandler dataGridViewCellMouseEventHandler2 = new DataGridViewCellMouseEventHandler(this.dgvNotas_CellMouseClick);
				DataGridViewCellEventHandler dataGridViewCellEventHandler4 = new DataGridViewCellEventHandler(this.dgvNotas_CellEndEdit);
				DataGridView dataGridView = this._dgvNotas;
				if (dataGridView != null)
				{
					dataGridView.CellFormatting -= dataGridViewCellFormattingEventHandler;
					dataGridView.CellClick -= dataGridViewCellEventHandler;
					dataGridView.CellContentClick -= dataGridViewCellEventHandler2;
					dataGridView.CellValidating -= dataGridViewCellValidatingEventHandler;
					dataGridView.CellMouseMove -= dataGridViewCellMouseEventHandler;
					dataGridView.CellMouseLeave -= dataGridViewCellEventHandler3;
					dataGridView.CellMouseClick -= dataGridViewCellMouseEventHandler2;
					dataGridView.CellEndEdit -= dataGridViewCellEventHandler4;
				}
				this._dgvNotas = value;
				dataGridView = this._dgvNotas;
				if (dataGridView != null)
				{
					dataGridView.CellFormatting += dataGridViewCellFormattingEventHandler;
					dataGridView.CellClick += dataGridViewCellEventHandler;
					dataGridView.CellContentClick += dataGridViewCellEventHandler2;
					dataGridView.CellValidating += dataGridViewCellValidatingEventHandler;
					dataGridView.CellMouseMove += dataGridViewCellMouseEventHandler;
					dataGridView.CellMouseLeave += dataGridViewCellEventHandler3;
					dataGridView.CellMouseClick += dataGridViewCellMouseEventHandler2;
					dataGridView.CellEndEdit += dataGridViewCellEventHandler4;
				}
			}
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x06000119 RID: 281 RVA: 0x000028D2 File Offset: 0x00000CD2
		// (set) Token: 0x0600011A RID: 282 RVA: 0x000028DC File Offset: 0x00000CDC
		private Panel _PanelBuscarProducto;
		internal virtual Panel PanelBuscarProducto
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x0600011B RID: 283 RVA: 0x000028E5 File Offset: 0x00000CE5
		// (set) Token: 0x0600011C RID: 284 RVA: 0x000028EF File Offset: 0x00000CEF
		private Panel _Panel17;
		internal virtual Panel Panel17
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x0600011D RID: 285 RVA: 0x000028F8 File Offset: 0x00000CF8
		// (set) Token: 0x0600011E RID: 286 RVA: 0x00017458 File Offset: 0x00015858
		private DataGridView _dgwProductos;
		internal virtual DataGridView dgwProductos
		{
			[CompilerGenerated]
			get
			{
				return this._dgwProductos;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				DataGridViewCellEventHandler dataGridViewCellEventHandler = new DataGridViewCellEventHandler(this.dgwProductos_CellDoubleClick);
				DataGridViewCellEventHandler dataGridViewCellEventHandler2 = new DataGridViewCellEventHandler(this.dgwProductos_CellContentClick);
				DataGridView dataGridView = this._dgwProductos;
				if (dataGridView != null)
				{
					dataGridView.CellDoubleClick -= dataGridViewCellEventHandler;
					dataGridView.CellContentClick -= dataGridViewCellEventHandler2;
				}
				this._dgwProductos = value;
				dataGridView = this._dgwProductos;
				if (dataGridView != null)
				{
					dataGridView.CellDoubleClick += dataGridViewCellEventHandler;
					dataGridView.CellContentClick += dataGridViewCellEventHandler2;
				}
			}
		}

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x0600011F RID: 287 RVA: 0x00002902 File Offset: 0x00000D02
		// (set) Token: 0x06000120 RID: 288 RVA: 0x0000290C File Offset: 0x00000D0C
		private Panel _Panel8;
		internal virtual Panel Panel8
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x06000121 RID: 289 RVA: 0x00002915 File Offset: 0x00000D15
		// (set) Token: 0x06000122 RID: 290 RVA: 0x0000291F File Offset: 0x00000D1F
		private Label _Label29;
		internal virtual Label Label29
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x06000123 RID: 291 RVA: 0x00002928 File Offset: 0x00000D28
		// (set) Token: 0x06000124 RID: 292 RVA: 0x000174B8 File Offset: 0x000158B8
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
				EventHandler eventHandler = new EventHandler(this.txtBuscarProducto_TextChanged_1);
				TextBox textBox = this._txtBuscarProducto;
				if (textBox != null)
				{
					textBox.TextChanged -= eventHandler;
				}
				this._txtBuscarProducto = value;
				textBox = this._txtBuscarProducto;
				if (textBox != null)
				{
					textBox.TextChanged += eventHandler;
				}
			}
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x06000125 RID: 293 RVA: 0x00002932 File Offset: 0x00000D32
		// (set) Token: 0x06000126 RID: 294 RVA: 0x000174FC File Offset: 0x000158FC
		private PictureBox _PictureBox4;
		internal virtual PictureBox PictureBox4
		{
			[CompilerGenerated]
			get
			{
				return this._PictureBox4;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.PictureBox4_Click);
				PictureBox pictureBox = this._PictureBox4;
				if (pictureBox != null)
				{
					pictureBox.Click -= eventHandler;
				}
				this._PictureBox4 = value;
				pictureBox = this._PictureBox4;
				if (pictureBox != null)
				{
					pictureBox.Click += eventHandler;
				}
			}
		}

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x06000127 RID: 295 RVA: 0x0000293C File Offset: 0x00000D3C
		// (set) Token: 0x06000128 RID: 296 RVA: 0x00002946 File Offset: 0x00000D46
		private Label _Label12;
		internal virtual Label Label12
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x06000129 RID: 297 RVA: 0x0000294F File Offset: 0x00000D4F
		// (set) Token: 0x0600012A RID: 298 RVA: 0x00002959 File Offset: 0x00000D59
		private TextBox _TextBox1;
		internal virtual TextBox TextBox1
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x0600012B RID: 299 RVA: 0x00002962 File Offset: 0x00000D62
		// (set) Token: 0x0600012C RID: 300 RVA: 0x0000296C File Offset: 0x00000D6C
		private Panel _Panel5;
		internal virtual Panel Panel5
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x0600012D RID: 301 RVA: 0x00002975 File Offset: 0x00000D75
		// (set) Token: 0x0600012E RID: 302 RVA: 0x00017540 File Offset: 0x00015940
		private DataGridView _DgvFormasPago;
		internal virtual DataGridView DgvFormasPago
		{
			[CompilerGenerated]
			get
			{
				return this._DgvFormasPago;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				DataGridViewCellEventHandler dataGridViewCellEventHandler = new DataGridViewCellEventHandler(this.DgvFormasPago_CellClick);
				DataGridView dataGridView = this._DgvFormasPago;
				if (dataGridView != null)
				{
					dataGridView.CellClick -= dataGridViewCellEventHandler;
				}
				this._DgvFormasPago = value;
				dataGridView = this._DgvFormasPago;
				if (dataGridView != null)
				{
					dataGridView.CellClick += dataGridViewCellEventHandler;
				}
			}
		}

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x0600012F RID: 303 RVA: 0x0000297F File Offset: 0x00000D7F
		// (set) Token: 0x06000130 RID: 304 RVA: 0x00002989 File Offset: 0x00000D89
		private Panel _Panel9;
		internal virtual Panel Panel9
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x06000131 RID: 305 RVA: 0x00002992 File Offset: 0x00000D92
		// (set) Token: 0x06000132 RID: 306 RVA: 0x0000299C File Offset: 0x00000D9C
		private Label _Label11;
		internal virtual Label Label11
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x06000133 RID: 307 RVA: 0x000029A5 File Offset: 0x00000DA5
		// (set) Token: 0x06000134 RID: 308 RVA: 0x000029AF File Offset: 0x00000DAF
		private Label _lblNumeroFilaFormaPago;
		internal virtual Label lblNumeroFilaFormaPago
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x06000135 RID: 309 RVA: 0x000029B8 File Offset: 0x00000DB8
		// (set) Token: 0x06000136 RID: 310 RVA: 0x000029C2 File Offset: 0x00000DC2
		private Label _lblhoradelticket;
		internal virtual Label lblhoradelticket
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x06000137 RID: 311 RVA: 0x000029CB File Offset: 0x00000DCB
		// (set) Token: 0x06000138 RID: 312 RVA: 0x000029D5 File Offset: 0x00000DD5
		private Label _lblestacionName;
		internal virtual Label lblestacionName
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x06000139 RID: 313 RVA: 0x000029DE File Offset: 0x00000DDE
		// (set) Token: 0x0600013A RID: 314 RVA: 0x000029E8 File Offset: 0x00000DE8
		private Label _lblidmesero;
		internal virtual Label lblidmesero
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x0600013B RID: 315 RVA: 0x000029F1 File Offset: 0x00000DF1
		// (set) Token: 0x0600013C RID: 316 RVA: 0x000029FB File Offset: 0x00000DFB
		private Label _lblidturno;
		internal virtual Label lblidturno
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x0600013D RID: 317 RVA: 0x00002A04 File Offset: 0x00000E04
		// (set) Token: 0x0600013E RID: 318 RVA: 0x00002A0E File Offset: 0x00000E0E
		private Label _lblFacturado;
		internal virtual Label lblFacturado
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x0600013F RID: 319 RVA: 0x00002A17 File Offset: 0x00000E17
		// (set) Token: 0x06000140 RID: 320 RVA: 0x00002A21 File Offset: 0x00000E21
		private Label _Label64;
		internal virtual Label Label64
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x06000141 RID: 321 RVA: 0x00002A2A File Offset: 0x00000E2A
		// (set) Token: 0x06000142 RID: 322 RVA: 0x00002A34 File Offset: 0x00000E34
		private Label _lblTipoArchivo;
		internal virtual Label lblTipoArchivo
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x06000143 RID: 323 RVA: 0x00017584 File Offset: 0x00015984
		private void FormModificarTicket_Load(object sender, EventArgs e)
		{
			SqlQuery sqlQuery = new SqlQuery();
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			string text = "SELECT Top 1 ao FROM H";
			SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
			bool flag = sqlDataReader.Read();
			if (flag)
			{
				string text2 = Conversions.ToString(sqlDataReader[0]);
				this.lblTipoArchivo.Text = Tools.Desencriptar(text2).ToString().Trim();
				Tools.ToolsTopipoDelArchivo = this.lblTipoArchivo.Text;
			}
			sqlDataReader.Close();
			this.llenaCombos();
			this.habilitaControles(false);
			this.iniciaGridFolio();
			this.iniciaGridFiormasPago();
			this.PanelBuscarProducto.Visible = false;
			this.dateHoraFin.Format = DateTimePickerFormat.Custom;
			this.dateHoraFin.CustomFormat = "hh:mm:ss tt";
			this.dateHoraIni.Format = DateTimePickerFormat.Custom;
			this.dateHoraIni.CustomFormat = "hh:mm:ss tt";
			this.dateFechaIni.Format = DateTimePickerFormat.Custom;
			this.dateFechaIni.CustomFormat = "dd/MM/yyyy";
			this.dateFechaFin.Format = DateTimePickerFormat.Custom;
			this.dateFechaFin.CustomFormat = "dd/MM/yyyy";
			this.dateFechaIni.Value = this.dateFechaIni.MinDate;
			this.dateFechaFin.Value = this.dateFechaFin.MinDate;
		}

		// Token: 0x06000144 RID: 324 RVA: 0x000176D8 File Offset: 0x00015AD8
		private void llenaCombos()
		{
			SqlQuery sqlQuery = new SqlQuery();
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			this.cmbxEmpresa.Items.Clear();
			this.cmbxTipo.Items.Clear();
			SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery.execReader("select distinct(idempresa) from empresas");
			while (sqlDataReader.Read())
			{
				this.cmbxEmpresa.Items.Add(sqlDataReader[0].ToString());
			}
			this.cmbxTipo.Items.Add("Modificar 1 Ticket");
			sqlDataReader.Close();
			this.cmbxTipo.SelectedIndex = 0;
			this.cmbxEmpresa.SelectedIndex = 0;
			sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn("select distinct (b) from G");
			bool hasRows = sqlDataReader.HasRows;
			if (hasRows)
			{
				while (sqlDataReader.Read())
				{
					this.cmbAnio.Items.Add(Tools.Desencriptar(sqlDataReader[0].ToString().Trim()));
				}
			}
			sqlDataReader.Close();
		}

		// Token: 0x06000145 RID: 325 RVA: 0x00010F50 File Offset: 0x0000F350
		public void DoubleBufferedASD(DataGridView dgv, bool setting)
		{
			Type type = dgv.GetType();
			PropertyInfo property = type.GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic);
			property.SetValue(dgv, setting, null);
		}

		// Token: 0x06000146 RID: 326 RVA: 0x000177E4 File Offset: 0x00015BE4
		private void habilitaControles(bool boolDeasbilita)
		{
			if (boolDeasbilita)
			{
				this.btnVistaPrevia.Text = "Vista Previa";
				this.groupParametros.Enabled = true;
				this.groupPeriodo.Enabled = true;
				this.dateHoraFin.Enabled = false;
				this.dateHoraIni.Enabled = false;
				this.dateFechaIni.Enabled = true;
				this.dateFechaFin.Enabled = true;
				this.btnVistaPrevia.Enabled = true;
				this.BtnHorario.Visible = true;
				this.Label27.Visible = true;
				this.BtnHorario.Enabled = true;
				this.Panel_MovtosTicket.Enabled = true;
				this.dgvNotas.Enabled = true;
			}
			else
			{
				this.btnVistaPrevia.Text = "Espere...";
				this.Panel_MovtosTicket.Enabled = false;
				this.groupParametros.Enabled = false;
				this.ComboBox1.Enabled = false;
				this.dateFechaFin.Enabled = false;
				this.dateFechaIni.Enabled = false;
				this.dateHoraFin.Enabled = false;
				this.dateHoraIni.Enabled = false;
				this.btnVistaPrevia.Enabled = false;
				this.BtnHorario.Visible = false;
				this.Label27.Visible = false;
				this.BtnHorario.Enabled = false;
				this.dgvNotas.Enabled = false;
			}
		}

		// Token: 0x06000147 RID: 327 RVA: 0x0001795C File Offset: 0x00015D5C
		private void ComboBox1_SelectedIndexChanged(object sender, EventArgs e)
		{
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(string.Concat(new string[]
			{
				"select a,b,c from G where c='",
				Tools.Encriptar(this.ComboBox1.Text.Trim()),
				"' and b ='",
				Tools.Encriptar(this.cmbAnio.Text.Trim()),
				"'"
			}));
			bool hasRows = sqlDataReader.HasRows;
			checked
			{
				if (hasRows)
				{
					sqlDataReader.Read();
					Tools.licencia = Conversions.ToString(sqlDataReader[0]);
					bool flag = !Tools.ValidaLicencia();
					if (flag)
					{
						this.habilitaControles(false);
						sqlDataReader.Close();
					}
					else
					{
						sqlDataReader.Close();
						this.habilitaControles(true);
						this.dateFechaIni.MaxDate = new DateTime(2100, 1, 1);
						this.dateFechaFin.MaxDate = new DateTime(2100, 1, 1);
						this.dateFechaIni.MinDate = new DateTime(Conversions.ToInteger(this.cmbAnio.Text), Conversions.ToInteger(Tools.Gm(this.ComboBox1.Text)), 1);
						this.dateFechaFin.MinDate = new DateTime(Conversions.ToInteger(this.cmbAnio.Text), Conversions.ToInteger(Tools.Gm(this.ComboBox1.Text)), 1);
						bool flag2 = Operators.CompareString(Tools.Gm(this.ComboBox1.Text), "12", false) == 0;
						if (flag2)
						{
							this.dateFechaIni.MaxDate = new DateTime((int)Math.Round(unchecked(Conversions.ToDouble(this.cmbAnio.Text) + 1.0)), 1, 1);
							this.dateFechaFin.MaxDate = new DateTime((int)Math.Round(unchecked(Conversions.ToDouble(this.cmbAnio.Text) + 1.0)), 1, 6);
						}
						else
						{
							this.dateFechaIni.MaxDate = new DateTime(Conversions.ToInteger(this.cmbAnio.Text), (int)Math.Round(unchecked(Conversions.ToDouble(Tools.Gm(this.ComboBox1.Text)) + 1.0)), 1);
							this.dateFechaFin.MaxDate = new DateTime(Conversions.ToInteger(this.cmbAnio.Text), (int)Math.Round(unchecked(Conversions.ToDouble(Tools.Gm(this.ComboBox1.Text)) + 1.0)), 6);
						}
						this.dateFechaIni.Value = this.dateFechaIni.MinDate;
						this.dateFechaFin.Value = this.dateFechaFin.MinDate;
					}
				}
				else
				{
					this.habilitaControles(false);
					sqlDataReader.Close();
				}
			}
		}

		// Token: 0x06000148 RID: 328 RVA: 0x00017C28 File Offset: 0x00016028
		private void cmbAnio_SelectedIndexChanged(object sender, EventArgs e)
		{
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			this.ComboBox1.Items.Clear();
			string text = "Enero";
			text = Tools.Encriptar(text.ToString().Trim());
			string text2 = "Febrero";
			text2 = Tools.Encriptar(text2.ToString().Trim());
			string text3 = "Marzo";
			text3 = Tools.Encriptar(text3.ToString().Trim());
			string text4 = "Abril";
			text4 = Tools.Encriptar(text4.ToString().Trim());
			string text5 = "Mayo";
			text5 = Tools.Encriptar(text5.ToString().Trim());
			string text6 = "Junio";
			text6 = Tools.Encriptar(text6.ToString().Trim());
			string text7 = "Julio";
			text7 = Tools.Encriptar(text7.ToString().Trim());
			string text8 = "Agosto";
			text8 = Tools.Encriptar(text8.ToString().Trim());
			string text9 = "Septiembre";
			text9 = Tools.Encriptar(text9.ToString().Trim());
			string text10 = "Octubre";
			text10 = Tools.Encriptar(text10.ToString().Trim());
			string text11 = "Noviembre";
			text11 = Tools.Encriptar(text11.ToString().Trim());
			string text12 = "Diciembre";
			text12 = Tools.Encriptar(text12.ToString().Trim());
			SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(string.Concat(new string[]
			{
				"select distinct(c), CASE WHEN c = '",
				text.ToString(),
				"' THEN 1 WHEN c = '",
				text2.ToString(),
				"' THEN 2 WHEN c = '",
				text3.ToString(),
				"' THEN 3\tWHEN c = '",
				text4.ToString(),
				"' THEN 4\tWHEN c = '",
				text5.ToString(),
				"' THEN 5\tWHEN c = '",
				text6.ToString(),
				"' THEN 6\tWHEN c = '",
				text7.ToString().Trim(),
				"' THEN 7\tWHEN c = '",
				text8.ToString(),
				"' THEN 8\tWHEN c = '",
				text9.ToString(),
				"' THEN 9\tWHEN c = '",
				text10.ToString(),
				"' THEN 10\tWHEN c = '",
				text11.ToString(),
				"' THEN 11\tWHEN c = '",
				text12.ToString(),
				"' THEN 12 END AS monthNum from G where b = '",
				Tools.Encriptar(this.cmbAnio.Text.Trim()),
				"' order by monthNum"
			}));
			bool hasRows = sqlDataReader.HasRows;
			if (hasRows)
			{
				while (sqlDataReader.Read())
				{
					this.ComboBox1.Items.Add(Tools.Desencriptar(sqlDataReader[0].ToString().Trim()));
				}
				this.ComboBox1.Enabled = true;
			}
			sqlDataReader.Close();
		}

		// Token: 0x06000149 RID: 329 RVA: 0x00017F04 File Offset: 0x00016304
		private void iniciaGridVerTickets()
		{
			this.DgvTicketsPeriodo.Rows.Clear();
			this.DgvTicketsPeriodo.ColumnCount = 11;
			this.DgvTicketsPeriodo.Columns[0].Name = "id_Folio";
			this.DgvTicketsPeriodo.Columns[0].Visible = false;
			this.DgvTicketsPeriodo.Columns[0].ReadOnly = true;
			this.DgvTicketsPeriodo.Columns[1].Name = "Serie";
			this.DgvTicketsPeriodo.Columns[1].Width = 37;
			this.DgvTicketsPeriodo.Columns[1].ReadOnly = false;
			this.DgvTicketsPeriodo.Columns[2].Name = "Folio";
			this.DgvTicketsPeriodo.Columns[2].Width = 50;
			this.DgvTicketsPeriodo.Columns[2].ReadOnly = true;
			this.DgvTicketsPeriodo.Columns[3].Name = "Descuento %";
			this.DgvTicketsPeriodo.Columns[3].Width = 40;
			this.DgvTicketsPeriodo.Columns[3].Visible = false;
			this.DgvTicketsPeriodo.Columns[3].ReadOnly = true;
			this.DgvTicketsPeriodo.Columns[4].Name = "Facturado";
			this.DgvTicketsPeriodo.Columns[4].Width = 60;
			this.DgvTicketsPeriodo.Columns[4].Visible = true;
			this.DgvTicketsPeriodo.Columns[4].ReadOnly = true;
			this.DgvTicketsPeriodo.Columns[5].Name = "Total";
			this.DgvTicketsPeriodo.Columns[5].Width = 60;
			this.DgvTicketsPeriodo.Columns[5].Visible = true;
			this.DgvTicketsPeriodo.Columns[5].ReadOnly = true;
			this.DgvTicketsPeriodo.Columns[6].Name = "Efectivo";
			this.DgvTicketsPeriodo.Columns[6].Width = 60;
			this.DgvTicketsPeriodo.Columns[6].Visible = true;
			this.DgvTicketsPeriodo.Columns[6].ReadOnly = true;
			this.DgvTicketsPeriodo.Columns[7].Name = "Tarjeta";
			this.DgvTicketsPeriodo.Columns[7].Width = 60;
			this.DgvTicketsPeriodo.Columns[7].Visible = true;
			this.DgvTicketsPeriodo.Columns[7].ReadOnly = true;
			this.DgvTicketsPeriodo.Columns[8].Name = "Vales";
			this.DgvTicketsPeriodo.Columns[8].Width = 60;
			this.DgvTicketsPeriodo.Columns[8].Visible = true;
			this.DgvTicketsPeriodo.Columns[8].ReadOnly = true;
			this.DgvTicketsPeriodo.Columns[9].Name = "Otros";
			this.DgvTicketsPeriodo.Columns[9].Visible = true;
			this.DgvTicketsPeriodo.Columns[9].Width = 60;
			this.DgvTicketsPeriodo.Columns[9].ReadOnly = true;
			this.DgvTicketsPeriodo.Columns[10].Name = "Propina";
			this.DgvTicketsPeriodo.Columns[10].Visible = true;
			this.DgvTicketsPeriodo.Columns[10].Width = 60;
			this.DgvTicketsPeriodo.Columns[10].Visible = false;
			this.DoubleBufferedASD(this.DgvTicketsPeriodo, true);
		}

		// Token: 0x0600014A RID: 330 RVA: 0x00018358 File Offset: 0x00016758
		public void MostrarTickets()
		{
			string text = Conversions.ToDate(this.dateFechaIni.Text + " " + this.dateHoraIni.Text).ToString(Tools.strFormatoFechaLargo);
			string text2 = Conversions.ToDate(this.dateFechaFin.Text + " " + this.dateHoraFin.Text).ToString(Tools.strFormatoFechaLargo);
			SqlQuery sqlQuery = new SqlQuery();
			bool flag = Operators.CompareString(this.lblTipoArchivo.Text, "ARCHIVO REAL", false) == 0;
			if (flag)
			{
				string text3 = string.Concat(new string[]
				{
					" SELECT folio,Seriefolio,Numcheque,Facturado,descuento,Total,Efectivo,Tarjeta,Vales,Otros,propina from cheques\r\n                    where idturno in (\r\n                    SELECT idturno FROM turnos \r\n                    WHERE turnos.apertura BETWEEN '",
					text,
					"' AND '",
					text2,
					"' AND \r\n                    cierre is not null and idempresa='",
					Tools.id_Empresa,
					"')\r\n                    and idempresa='",
					Tools.id_Empresa,
					"' order by folio"
				});
				SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery.execReader(text3);
				this.iniciaGridVerTickets();
				this.DoubleBufferedASD(this.DgvTicketsPeriodo, true);
				bool hasRows = sqlDataReader.HasRows;
				if (!hasRows)
				{
					Interaction.MsgBox("No se encontraron tickets en el período seleccionado. Intenta con otro período.", MsgBoxStyle.Information, null);
					return;
				}
				this.ComboBox1.Enabled = false;
				while (sqlDataReader.Read())
				{
					string text4 = Conversions.ToString(sqlDataReader[0]);
					string text5 = Conversions.ToString(sqlDataReader[1]);
					string text6 = Conversions.ToString(sqlDataReader[2]);
					bool flag2 = Operators.ConditionalCompareObjectEqual(sqlDataReader[3], true, false);
					string text7;
					if (flag2)
					{
						text7 = "Si";
					}
					else
					{
						text7 = "No";
					}
					double num = Conversions.ToDouble(sqlDataReader[4]);
					double num2 = Conversions.ToDouble(sqlDataReader[5]);
					double num3 = Conversions.ToDouble(sqlDataReader[6]);
					double num4 = Conversions.ToDouble(sqlDataReader[7]);
					double num5 = Conversions.ToDouble(sqlDataReader[8]);
					double num6 = Conversions.ToDouble(sqlDataReader[9]);
					double num7 = Conversions.ToDouble(sqlDataReader[10]);
					this.DgvTicketsPeriodo.Rows.Add(new object[]
					{
						text4,
						text5,
						text6,
						num,
						text7,
						Math.Round(num2).ToString("N2"),
						Math.Round(num3).ToString("N2"),
						Math.Round(num4).ToString("N2"),
						Math.Round(num5).ToString("N2"),
						Math.Round(num6).ToString("N2"),
						num7.ToString("N2")
					});
				}
				sqlDataReader.Close();
				try
				{
					foreach (object obj in ((IEnumerable)this.DgvTicketsPeriodo.Rows))
					{
						DataGridViewRow dataGridViewRow = (DataGridViewRow)obj;
						bool flag3 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectGreater(dataGridViewRow.Cells["Efectivo"].Value, 0, false), Operators.CompareObjectEqual(dataGridViewRow.Cells["Facturado"].Value, "No", false)), Operators.CompareObjectEqual(dataGridViewRow.Cells["Tarjeta"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow.Cells["Vales"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow.Cells["Otros"].Value, 0, false)));
						if (flag3)
						{
							dataGridViewRow.DefaultCellStyle.BackColor = Color.Green;
							dataGridViewRow.DefaultCellStyle.Font = new Font("Microsoft Sans Serif", 7f, FontStyle.Bold);
							dataGridViewRow.DefaultCellStyle.ForeColor = Color.White;
						}
						bool flag4 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectGreater(dataGridViewRow.Cells["Efectivo"].Value, 0, false), Operators.CompareObjectEqual(dataGridViewRow.Cells["Facturado"].Value, "No", false)), Operators.CompareObjectGreater(dataGridViewRow.Cells["Tarjeta"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow.Cells["Vales"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow.Cells["Otros"].Value, 0, false)));
						if (flag4)
						{
							dataGridViewRow.DefaultCellStyle.BackColor = Color.Black;
							dataGridViewRow.DefaultCellStyle.Font = new Font("Microsoft Sans Serif", 7f, FontStyle.Bold);
							dataGridViewRow.DefaultCellStyle.ForeColor = Color.White;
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
				this.DgvTicketsPeriodo.ClearSelection();
			}
			bool flag5 = Operators.CompareString(this.lblTipoArchivo.Text, "ARCHIVO FISCAL", false) == 0;
			if (flag5)
			{
				string text3 = string.Concat(new string[]
				{
					" SELECT folio,Seriefolio,Numcheque,Facturado,descuento,Total,Efectivo,Tarjeta,Vales,Otros,propina from chequesf\r\n                    where idturno in (\r\n                    SELECT idturno FROM turnosf \r\n                    WHERE turnosf.apertura BETWEEN '",
					text,
					"' AND '",
					text2,
					"' AND \r\n                    cierre is not null and idempresa='",
					Tools.id_Empresa,
					"')\r\n                    and idempresa='",
					Tools.id_Empresa,
					"' order by folio"
				});
				SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery.execReader(text3);
				this.iniciaGridVerTickets();
				this.DoubleBufferedASD(this.DgvTicketsPeriodo, true);
				bool hasRows2 = sqlDataReader.HasRows;
				if (hasRows2)
				{
					this.ComboBox1.Enabled = false;
					while (sqlDataReader.Read())
					{
						string text4 = Conversions.ToString(sqlDataReader[0]);
						string text5 = Conversions.ToString(sqlDataReader[1]);
						string text6 = Conversions.ToString(sqlDataReader[2]);
						bool flag6 = Operators.ConditionalCompareObjectEqual(sqlDataReader[3], true, false);
						string text7;
						if (flag6)
						{
							text7 = "Si";
						}
						else
						{
							text7 = "No";
						}
						double num = Conversions.ToDouble(sqlDataReader[4]);
						double num2 = Conversions.ToDouble(sqlDataReader[5]);
						double num3 = Conversions.ToDouble(sqlDataReader[6]);
						double num4 = Conversions.ToDouble(sqlDataReader[7]);
						double num5 = Conversions.ToDouble(sqlDataReader[8]);
						double num6 = Conversions.ToDouble(sqlDataReader[9]);
						double num7 = Conversions.ToDouble(sqlDataReader[10]);
						this.DgvTicketsPeriodo.Rows.Add(new object[]
						{
							text4,
							text5,
							text6,
							num,
							text7,
							Math.Round(num2).ToString("N2"),
							Math.Round(num3).ToString("N2"),
							Math.Round(num4).ToString("N2"),
							Math.Round(num5).ToString("N2"),
							Math.Round(num6).ToString("N2"),
							num7.ToString("N2")
						});
					}
					sqlDataReader.Close();
					try
					{
						foreach (object obj2 in ((IEnumerable)this.DgvTicketsPeriodo.Rows))
						{
							DataGridViewRow dataGridViewRow2 = (DataGridViewRow)obj2;
							bool flag7 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectGreater(dataGridViewRow2.Cells["Efectivo"].Value, 0, false), Operators.CompareObjectEqual(dataGridViewRow2.Cells["Facturado"].Value, "No", false)), Operators.CompareObjectEqual(dataGridViewRow2.Cells["Tarjeta"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow2.Cells["Vales"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow2.Cells["Otros"].Value, 0, false)));
							if (flag7)
							{
								dataGridViewRow2.DefaultCellStyle.BackColor = Color.Green;
								dataGridViewRow2.DefaultCellStyle.Font = new Font("Microsoft Sans Serif", 7f, FontStyle.Bold);
								dataGridViewRow2.DefaultCellStyle.ForeColor = Color.White;
							}
							bool flag8 = Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.CompareObjectGreater(dataGridViewRow2.Cells["Efectivo"].Value, 0, false), Operators.CompareObjectEqual(dataGridViewRow2.Cells["Facturado"].Value, "No", false)), Operators.CompareObjectGreater(dataGridViewRow2.Cells["Tarjeta"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow2.Cells["Vales"].Value, 0, false)), Operators.CompareObjectEqual(dataGridViewRow2.Cells["Otros"].Value, 0, false)));
							if (flag8)
							{
								dataGridViewRow2.DefaultCellStyle.BackColor = Color.Black;
								dataGridViewRow2.DefaultCellStyle.Font = new Font("Microsoft Sans Serif", 7f, FontStyle.Bold);
								dataGridViewRow2.DefaultCellStyle.ForeColor = Color.White;
							}
						}
					}
					finally
					{
						IEnumerator enumerator2 = default(IEnumerator);
						if (enumerator2 is IDisposable)
						{
							(enumerator2 as IDisposable).Dispose();
						}
					}
					this.DgvTicketsPeriodo.ClearSelection();
				}
				else
				{
					Interaction.MsgBox("No se encontraron tickets fiscales en el período seleccionado. Intenta con otro período.", MsgBoxStyle.Information, null);
				}
			}
		}

		// Token: 0x0600014B RID: 331 RVA: 0x00002A3D File Offset: 0x00000E3D
		private void btnVistaPrevia_Click(object sender, EventArgs e)
		{
			this.MostrarTickets();
		}

		// Token: 0x0600014C RID: 332 RVA: 0x00018DA4 File Offset: 0x000171A4
		private void iniciaGridFolio()
		{
			DataGridViewButtonColumn dataGridViewButtonColumn = new DataGridViewButtonColumn();
			this.dgvNotas.Rows.Clear();
			this.dgvNotas.ColumnCount = 11;
			this.dgvNotas.Columns[0].Name = "id_nota";
			this.dgvNotas.Columns[0].Visible = false;
			this.dgvNotas.Columns[1].Name = "Mov.";
			this.dgvNotas.Columns[1].Width = 40;
			this.dgvNotas.Columns[1].ReadOnly = true;
			this.dgvNotas.Columns[2].Name = "Cantidad";
			this.dgvNotas.Columns[2].Width = 40;
			this.dgvNotas.Columns[2].ReadOnly = false;
			this.dgvNotas.Columns[3].Name = "Clave";
			this.dgvNotas.Columns[3].Width = 60;
			this.dgvNotas.Columns[3].Visible = false;
			this.dgvNotas.Columns[4].Name = "Descripcion";
			this.dgvNotas.Columns[4].Width = 150;
			this.dgvNotas.Columns[4].ReadOnly = true;
			this.dgvNotas.Columns[5].Name = "Desc. %";
			this.dgvNotas.Columns[5].Width = 60;
			this.dgvNotas.Columns[5].ReadOnly = false;
			this.dgvNotas.Columns[6].Name = "Impuesto";
			this.dgvNotas.Columns[6].Width = 80;
			this.dgvNotas.Columns[6].ReadOnly = true;
			this.dgvNotas.Columns[7].Name = "Precio";
			this.dgvNotas.Columns[7].Width = 80;
			this.dgvNotas.Columns[7].ReadOnly = false;
			this.dgvNotas.Columns[8].Name = "Importe";
			this.dgvNotas.Columns[8].Width = 80;
			this.dgvNotas.Columns[8].ReadOnly = true;
			this.dgvNotas.Columns[9].Name = "PrecioSinImpuestos";
			this.dgvNotas.Columns[9].Width = 80;
			this.dgvNotas.Columns[9].ReadOnly = true;
			this.dgvNotas.Columns[9].Visible = true;
			this.dgvNotas.Columns[10].Name = "Importe Sin Impuestos";
			this.dgvNotas.Columns[10].Width = 80;
			this.dgvNotas.Columns[10].ReadOnly = true;
			this.dgvNotas.Columns[10].Visible = true;
			dataGridViewButtonColumn.Width = 60;
			dataGridViewButtonColumn.Name = "Eliminar";
			this.dgvNotas.Columns.Add(dataGridViewButtonColumn);
			this.DoubleBufferedASD(this.dgvNotas, true);
		}

		// Token: 0x0600014D RID: 333 RVA: 0x000020A9 File Offset: 0x000004A9
		private void DgvTicketsPeriodo_CellContentClick(object sender, DataGridViewCellEventArgs e)
		{
		}

		// Token: 0x0600014E RID: 334 RVA: 0x00019180 File Offset: 0x00017580
		private void DgvTicketsPeriodo_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
		{
			int rowIndex = e.RowIndex;
			try
			{
				this.txtSerie.Text = Conversions.ToString(this.DgvTicketsPeriodo.Rows[rowIndex].Cells["Serie"].Value);
				this.txtBuscarFolio.Text = Conversions.ToString(this.DgvTicketsPeriodo.Rows[rowIndex].Cells["Folio"].Value);
				string text = Conversions.ToString(this.DgvTicketsPeriodo.Rows[rowIndex].Cells["Facturado"].Value);
				bool flag = Operators.CompareString(text, "Si", false) == 0;
				if (flag)
				{
					this.CheckBox_Facturado.Checked = true;
					this.lblFacturado.Text = "TICKET FACTURADO";
					this.lblFacturado.ForeColor = Color.Red;
				}
				bool flag2 = Operators.CompareString(text, "No", false) == 0;
				if (flag2)
				{
					this.CheckBox_Facturado.Checked = false;
					this.lblFacturado.Text = "TICKET SIN FACTURAR";
					this.lblFacturado.ForeColor = Color.Green;
				}
			}
			catch (Exception ex)
			{
			}
			this.MostrarReporteDetalleTickets();
			this.MostrarFormasDePago();
			bool @checked = this.CheckBox_Facturado.Checked;
			if (@checked)
			{
				this.dgvNotas.Enabled = false;
			}
			bool flag3 = !this.CheckBox_Facturado.Checked;
			if (flag3)
			{
				this.dgvNotas.Enabled = true;
			}
			this.DgvTicketsPeriodo.ClearSelection();
		}

		// Token: 0x0600014F RID: 335 RVA: 0x00019344 File Offset: 0x00017744
		public void MostrarReporteDetalleTickets()
		{
			SqlQuery sqlQuery = new SqlQuery();
			bool flag = Operators.CompareString(this.lblTipoArchivo.Text, "ARCHIVO REAL", false) == 0;
			double num10 = default(double);
			if (flag)
			{
				string text = string.Concat(new string[]
				{
					"select folio from cheques where seriefolio='",
					this.txtSerie.Text,
					"' and numcheque='",
					this.txtBuscarFolio.Text,
					"'"
				});
				SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery.execReader(text);
				bool hasRows = sqlDataReader.HasRows;
				if (!hasRows)
				{
					Interaction.MsgBox("El Folio no existe, intenta de nuevo!", MsgBoxStyle.OkOnly, null);
					return;
				}
				while (sqlDataReader.Read())
				{
					string text2 = Conversions.ToString(sqlDataReader[0]);
					this.Foliodet = text2;
					Tools.FolioRedBull = text2;
				}
				sqlDataReader.Close();
				text = "select foliodet , movimiento , cantidad , a.idproducto , b.descripcion , a.descuento ,a.impuesto1 , a.precio  , a.preciosinimpuestos from cheqdet A \r\n                            INNER JOIN Productos B on b.idproducto = a.idproducto Where a.foliodet='" + this.Foliodet + "' order by a.movimiento asc";
				sqlDataReader = (SqlDataReader)sqlQuery.execReader(text);
				bool hasRows2 = sqlDataReader.HasRows;
				if (hasRows2)
				{
					this.iniciaGridFolio();
					while (sqlDataReader.Read())
					{
						string text3 = Conversions.ToString(sqlDataReader[0]);
						int num = Conversions.ToInteger(sqlDataReader[1]);
						int num2 = Conversions.ToInteger(sqlDataReader[2]);
						string text4 = Conversions.ToString(sqlDataReader[3]);
						string text5 = Conversions.ToString(sqlDataReader[4]);
						double num3 = Conversions.ToDouble(sqlDataReader[5]);
						double num4 = Conversions.ToDouble(sqlDataReader[6]);
						double num5 = Conversions.ToDouble(sqlDataReader[7]);
						double num6 = Conversions.ToDouble(sqlDataReader[8]);
						double num7 = (double)num2 * num5 - (double)num2 * num5 / 100.0 * num3;
						double num8 = (double)num2 * num6 - (double)num2 * num6 / 100.0 * num3;
						this.dgvNotas.Rows.Add(new object[]
						{
							text3,
							num,
							num2,
							text4,
							text5,
							num3.ToString("N2"),
							num4.ToString("N2"),
							Math.Round(num5).ToString("N2"),
							Math.Round(num7).ToString("N2"),
							num6.ToString("N2"),
							num8.ToString("N2")
						});
					}
				}
				else
				{
					this.iniciaGridFolio();
				}
				sqlDataReader.Close();
				text = "SELECT SUM(PROPINA) FROM Cheques WHERE Folio='" + this.Foliodet + "'";
				sqlDataReader = (SqlDataReader)sqlQuery.execReader(text);
				bool hasRows3 = sqlDataReader.HasRows;
				if (hasRows3)
				{
					while (sqlDataReader.Read())
					{
						double num9 = Conversions.ToDouble(sqlDataReader[0]);
						this.txtPropina.Text = num9.ToString("N2");
					}
				}
				sqlDataReader.Close();
				text = "SELECT ISNULL(Descuento,0) FROM Cheques WHERE Folio='" + this.Foliodet + "'";
				sqlDataReader = (SqlDataReader)sqlQuery.execReader(text);
				bool hasRows4 = sqlDataReader.HasRows;
				if (hasRows4)
				{
					while (sqlDataReader.Read())
					{
						num10 = Conversions.ToDouble(sqlDataReader[0]);
						this.txtDescuento.Text = num10.ToString("N2");
					}
				}
				sqlDataReader.Close();
				text = "SELECT Top 1 hora FROM Cheqdet WHERE foliodet='" + this.Foliodet + "' ORDER BY hora desc ";
				sqlDataReader = (SqlDataReader)sqlQuery.execReader(text);
				bool hasRows5 = sqlDataReader.HasRows;
				if (hasRows5)
				{
					while (sqlDataReader.Read())
					{
						bool flag2 = sqlDataReader[0] == DBNull.Value;
						DateTime dateTime;
						if (flag2)
						{
							text = "SELECT Fecha FROM Cheques WHERE folio='" + this.Foliodet + "'";
							bool hasRows6 = sqlDataReader.HasRows;
							if (hasRows6)
							{
								while (sqlDataReader.Read())
								{
									dateTime = Conversions.ToDate(sqlDataReader[0]);
									this.lblhoradelticket.Text = Conversions.ToString(dateTime);
								}
							}
						}
						bool flag3 = sqlDataReader[0] != DBNull.Value;
						if (flag3)
						{
							dateTime = Conversions.ToDate(sqlDataReader[0]);
							this.lblhoradelticket.Text = Conversions.ToString(dateTime);
						}
						dateTime = Conversions.ToDate(sqlDataReader[0]);
						this.lblhoradelticket.Text = Conversions.ToString(dateTime);
					}
				}
				else
				{
					text = "SELECT Fecha FROM Cheques WHERE folio='" + this.Foliodet + "'";
					bool hasRows7 = sqlDataReader.HasRows;
					if (hasRows7)
					{
						while (sqlDataReader.Read())
						{
							DateTime dateTime = Conversions.ToDate(sqlDataReader[0]);
							this.lblhoradelticket.Text = Conversions.ToString(dateTime);
						}
					}
				}
				sqlDataReader.Close();
				text = "SELECT Top 1 idestacion FROM Cheqdet WHERE foliodet='" + this.Foliodet + "' ORDER BY hora desc ";
				sqlDataReader = (SqlDataReader)sqlQuery.execReader(text);
				bool flag4 = sqlDataReader.Read();
				if (flag4)
				{
					string text6 = Conversions.ToString(sqlDataReader[0]);
					this.lblestacionName.Text = text6.ToString();
				}
				sqlDataReader.Close();
				text = "SELECT Top 1 idmeseroproducto FROM Cheqdet WHERE foliodet='" + this.Foliodet + "' ORDER BY hora desc ";
				sqlDataReader = (SqlDataReader)sqlQuery.execReader(text);
				bool flag5 = sqlDataReader.Read();
				if (flag5)
				{
					bool flag6 = sqlDataReader[0] == DBNull.Value;
					if (flag6)
					{
						this.lblidmesero.Text = "NULL";
					}
					bool flag7 = sqlDataReader[0] != DBNull.Value;
					if (flag7)
					{
						string text7 = Conversions.ToString(sqlDataReader[0]);
						this.lblidmesero.Text = text7.ToString();
					}
				}
				sqlDataReader.Close();
				text = "SELECT idturno FROM Cheques WHERE folio='" + this.Foliodet + "'";
				sqlDataReader = (SqlDataReader)sqlQuery.execReader(text);
				bool flag8 = sqlDataReader.Read();
				if (flag8)
				{
					bool flag9 = sqlDataReader[0] == DBNull.Value;
					if (flag9)
					{
						this.lblidturno.Text = "NULL";
					}
					bool flag10 = sqlDataReader[0] != DBNull.Value;
					if (flag10)
					{
						string text8 = Conversions.ToString(sqlDataReader[0]);
						this.lblidturno.Text = text8.ToString();
					}
				}
				sqlDataReader.Close();
				try
				{
					foreach (object obj in ((IEnumerable)this.dgvNotas.Rows))
					{
						DataGridViewRow dataGridViewRow = (DataGridViewRow)obj;
						double num11 = default(double);
						num11 = Conversions.ToDouble(Operators.AddObject(num11, dataGridViewRow.Cells["Importe"].Value));
						string text9 = Conversions.ToString(dataGridViewRow.Cells["Impuesto"].Value);
						double num12 = default(double);
						num12 = Conversions.ToDouble(Operators.AddObject(num12, dataGridViewRow.Cells["Importe Sin Impuestos"].Value));
						double num13 = num11 - num11 / 100.0 * num10;
						double num14 = num12 - num12 / 100.0 * num10;
						this.txtTotal.Text = Math.Round(num13).ToString("N2");
						this.txtSubtotal.Text = num14.ToString("N2");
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
				this.dgvNotas.ClearSelection();
				this.dgvNotas.ClearSelection();
			}
			bool flag11 = Operators.CompareString(this.lblTipoArchivo.Text, "ARCHIVO FISCAL", false) == 0;
			if (flag11)
			{
				string text = string.Concat(new string[]
				{
					"select folio from chequesf where seriefolio='",
					this.txtSerie.Text,
					"' and numcheque='",
					this.txtBuscarFolio.Text,
					"'"
				});
				SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery.execReader(text);
				bool hasRows8 = sqlDataReader.HasRows;
				if (hasRows8)
				{
					while (sqlDataReader.Read())
					{
						string text2 = Conversions.ToString(sqlDataReader[0]);
						this.Foliodet = text2;
						Tools.FolioRedBull = text2;
					}
					sqlDataReader.Close();
					text = "select foliodet , movimiento , cantidad , a.idproducto , b.descripcion , a.descuento ,a.impuesto1 , a.precio  , a.preciosinimpuestos from cheqdetf A \r\n                            INNER JOIN Productos B on b.idproducto = a.idproducto Where a.foliodet='" + this.Foliodet + "' order by a.movimiento asc";
					sqlDataReader = (SqlDataReader)sqlQuery.execReader(text);
					bool hasRows9 = sqlDataReader.HasRows;
					if (hasRows9)
					{
						this.iniciaGridFolio();
						while (sqlDataReader.Read())
						{
							string text3 = Conversions.ToString(sqlDataReader[0]);
							int num = Conversions.ToInteger(sqlDataReader[1]);
							int num2 = Conversions.ToInteger(sqlDataReader[2]);
							string text4 = Conversions.ToString(sqlDataReader[3]);
							string text5 = Conversions.ToString(sqlDataReader[4]);
							double num3 = Conversions.ToDouble(sqlDataReader[5]);
							double num4 = Conversions.ToDouble(sqlDataReader[6]);
							double num5 = Conversions.ToDouble(sqlDataReader[7]);
							double num6 = Conversions.ToDouble(sqlDataReader[8]);
							double num7 = (double)num2 * num5 - (double)num2 * num5 / 100.0 * num3;
							double num8 = (double)num2 * num6 - (double)num2 * num6 / 100.0 * num3;
							this.dgvNotas.Rows.Add(new object[]
							{
								text3,
								num,
								num2,
								text4,
								text5,
								num3.ToString("N2"),
								num4.ToString("N2"),
								Math.Round(num5).ToString("N2"),
								Math.Round(num7).ToString("N2"),
								num6.ToString("N2"),
								num8.ToString("N2")
							});
						}
					}
					else
					{
						this.iniciaGridFolio();
					}
					sqlDataReader.Close();
					text = "SELECT SUM(PROPINA) FROM Chequesf WHERE Folio='" + this.Foliodet + "'";
					sqlDataReader = (SqlDataReader)sqlQuery.execReader(text);
					bool hasRows10 = sqlDataReader.HasRows;
					if (hasRows10)
					{
						while (sqlDataReader.Read())
						{
							double num9 = Conversions.ToDouble(sqlDataReader[0]);
							this.txtPropina.Text = num9.ToString("N2");
						}
					}
					sqlDataReader.Close();
					text = "SELECT ISNULL(Descuento,0) FROM Chequesf WHERE Folio='" + this.Foliodet + "'";
					sqlDataReader = (SqlDataReader)sqlQuery.execReader(text);
					bool hasRows11 = sqlDataReader.HasRows;
					if (hasRows11)
					{
						while (sqlDataReader.Read())
						{
							num10 = Conversions.ToDouble(sqlDataReader[0]);
							this.txtDescuento.Text = num10.ToString("N2");
						}
					}
					sqlDataReader.Close();
					text = "SELECT Top 1 hora FROM Cheqdetf WHERE foliodet='" + this.Foliodet + "' ORDER BY hora desc ";
					sqlDataReader = (SqlDataReader)sqlQuery.execReader(text);
					bool hasRows12 = sqlDataReader.HasRows;
					if (hasRows12)
					{
						while (sqlDataReader.Read())
						{
							bool flag12 = sqlDataReader[0] == DBNull.Value;
							DateTime dateTime;
							if (flag12)
							{
								text = "SELECT Fecha FROM Chequesf WHERE folio='" + this.Foliodet + "'";
								bool hasRows13 = sqlDataReader.HasRows;
								if (hasRows13)
								{
									while (sqlDataReader.Read())
									{
										dateTime = Conversions.ToDate(sqlDataReader[0]);
										this.lblhoradelticket.Text = Conversions.ToString(dateTime);
									}
								}
							}
							bool flag13 = sqlDataReader[0] != DBNull.Value;
							if (flag13)
							{
								dateTime = Conversions.ToDate(sqlDataReader[0]);
								this.lblhoradelticket.Text = Conversions.ToString(dateTime);
							}
							dateTime = Conversions.ToDate(sqlDataReader[0]);
							this.lblhoradelticket.Text = Conversions.ToString(dateTime);
						}
					}
					else
					{
						text = "SELECT Fecha FROM Chequesf WHERE folio='" + this.Foliodet + "'";
						bool hasRows14 = sqlDataReader.HasRows;
						if (hasRows14)
						{
							while (sqlDataReader.Read())
							{
								DateTime dateTime = Conversions.ToDate(sqlDataReader[0]);
								this.lblhoradelticket.Text = Conversions.ToString(dateTime);
							}
						}
					}
					sqlDataReader.Close();
					text = "SELECT Top 1 idestacion FROM Cheqdetf WHERE foliodet='" + this.Foliodet + "' ORDER BY hora desc ";
					sqlDataReader = (SqlDataReader)sqlQuery.execReader(text);
					bool flag14 = sqlDataReader.Read();
					if (flag14)
					{
						string text6 = Conversions.ToString(sqlDataReader[0]);
						this.lblestacionName.Text = text6.ToString();
					}
					sqlDataReader.Close();
					text = "SELECT Top 1 idmeseroproducto FROM Cheqdetf WHERE foliodet='" + this.Foliodet + "' ORDER BY hora desc ";
					sqlDataReader = (SqlDataReader)sqlQuery.execReader(text);
					bool flag15 = sqlDataReader.Read();
					if (flag15)
					{
						bool flag16 = sqlDataReader[0] == DBNull.Value;
						if (flag16)
						{
							this.lblidmesero.Text = "NULL";
						}
						bool flag17 = sqlDataReader[0] != DBNull.Value;
						if (flag17)
						{
							string text7 = Conversions.ToString(sqlDataReader[0]);
							this.lblidmesero.Text = text7.ToString();
						}
					}
					sqlDataReader.Close();
					text = "SELECT idturno FROM Chequesf WHERE folio='" + this.Foliodet + "'";
					sqlDataReader = (SqlDataReader)sqlQuery.execReader(text);
					bool flag18 = sqlDataReader.Read();
					if (flag18)
					{
						bool flag19 = sqlDataReader[0] == DBNull.Value;
						if (flag19)
						{
							this.lblidturno.Text = "NULL";
						}
						bool flag20 = sqlDataReader[0] != DBNull.Value;
						if (flag20)
						{
							string text8 = Conversions.ToString(sqlDataReader[0]);
							this.lblidturno.Text = text8.ToString();
						}
					}
					sqlDataReader.Close();
					try
					{
						foreach (object obj2 in ((IEnumerable)this.dgvNotas.Rows))
						{
							DataGridViewRow dataGridViewRow2 = (DataGridViewRow)obj2;
							double num15 = default(double);
							num15 = Conversions.ToDouble(Operators.AddObject(num15, dataGridViewRow2.Cells["Importe"].Value));
							string text10 = Conversions.ToString(dataGridViewRow2.Cells["Impuesto"].Value);
							double num16 = default(double);
							num16 = Conversions.ToDouble(Operators.AddObject(num16, dataGridViewRow2.Cells["Importe Sin Impuestos"].Value));
							double num17 = num15 - num15 / 100.0 * num10;
							double num18 = num16 - num16 / 100.0 * num10;
							this.txtTotal.Text = Math.Round(num17).ToString("N2");
							this.txtSubtotal.Text = num18.ToString("N2");
						}
					}
					finally
					{
						IEnumerator enumerator2 = default(IEnumerator);
						if (enumerator2 is IDisposable)
						{
							(enumerator2 as IDisposable).Dispose();
						}
					}
					this.dgvNotas.ClearSelection();
					this.dgvNotas.ClearSelection();
				}
				else
				{
					Interaction.MsgBox("El Folio no existe, intenta de nuevo!", MsgBoxStyle.OkOnly, null);
				}
			}
		}

		// Token: 0x06000150 RID: 336 RVA: 0x00002A47 File Offset: 0x00000E47
		private void Button4_Click(object sender, EventArgs e)
		{
			this.MostrarReporteDetalleTickets();
			this.MostrarFormasDePago();
		}

		// Token: 0x06000151 RID: 337 RVA: 0x000020A9 File Offset: 0x000004A9
		private void dgvNotas_CellContentClick(object sender, DataGridViewCellEventArgs e)
		{
		}

		// Token: 0x06000152 RID: 338 RVA: 0x0001A2A4 File Offset: 0x000186A4
		private void dgvNotas_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
		{
			bool flag = e.ColumnIndex == 2;
			if (flag)
			{
				e.CellStyle.BackColor = SystemColors.Info;
			}
			bool flag2 = e.ColumnIndex == 5;
			if (flag2)
			{
				e.CellStyle.BackColor = SystemColors.Info;
			}
			bool flag3 = e.ColumnIndex == 7;
			if (flag3)
			{
				e.CellStyle.BackColor = SystemColors.Info;
			}
		}

		// Token: 0x06000153 RID: 339 RVA: 0x0001A314 File Offset: 0x00018714
		private void dgvNotas_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			double num = 0.0;
			double num2 = 0.0;
			double num3 = Conversions.ToDouble(this.txtDescuento.Text);
			int num4 = 1;
			int rowIndex = e.RowIndex;
			bool flag = e.RowIndex >= 0 && e.ColumnIndex == 11;
			if (flag)
			{
				int index = this.dgvNotas.CurrentRow.Index;
				this.dgvNotas.Rows.Remove(this.dgvNotas.Rows[index]);
			}
			checked
			{
				try
				{
					foreach (object obj in ((IEnumerable)this.dgvNotas.Rows))
					{
						DataGridViewRow dataGridViewRow = (DataGridViewRow)obj;
						dataGridViewRow.Cells["Mov."].Value = num4;
						num4++;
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
			try
			{
				foreach (object obj2 in ((IEnumerable)this.dgvNotas.Rows))
				{
					DataGridViewRow dataGridViewRow2 = (DataGridViewRow)obj2;
					num = Conversions.ToDouble(Operators.AddObject(num, dataGridViewRow2.Cells["Importe"].Value));
					double num5 = Conversions.ToDouble(dataGridViewRow2.Cells["Impuesto"].Value);
					num2 = Conversions.ToDouble(Operators.AddObject(num2, dataGridViewRow2.Cells["Importe Sin Impuestos"].Value));
					double num6 = num - num / 100.0 * num3;
					double num7 = num2 - num2 / 100.0 * num3;
					this.txtTotal.Text = Math.Round(num6).ToString("N2");
					this.txtSubtotal.Text = num7.ToString("N2");
				}
			}
			finally
			{
				IEnumerator enumerator2 = default(IEnumerator);
				if (enumerator2 is IDisposable)
				{
					(enumerator2 as IDisposable).Dispose();
				}
			}
			bool flag2 = this.dgvNotas.Rows.Count == 0;
			if (flag2)
			{
				this.txtTotal.Text = "0.00";
				this.txtSubtotal.Text = "0.00";
			}
		}

		// Token: 0x06000154 RID: 340 RVA: 0x00002A58 File Offset: 0x00000E58
		private void btnAddMovto_Click(object sender, EventArgs e)
		{
			this.PanelBuscarProducto.Visible = true;
			this.MostrarProductosAsignar();
			this.txtBuscarProducto.Text = "";
		}

		// Token: 0x06000155 RID: 341 RVA: 0x0001A590 File Offset: 0x00018990
		public void MostrarProductosAsignar()
		{
			SqlQuery sqlQuery = new SqlQuery();
			string text = "select a.idproducto , a.descripcion , b.preciosinimpuestos , b.impuesto1 , b.precio from productos A \r\n                    Inner Join productosdetalle B on b.idproducto = a.idproducto order by a.descripcion asc";
			SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery.execReader(text);
			bool hasRows = sqlDataReader.HasRows;
			if (hasRows)
			{
				this.iniciaGridProductos();
				while (sqlDataReader.Read())
				{
					string text2 = Conversions.ToString(sqlDataReader[0]);
					string text3 = Conversions.ToString(sqlDataReader[1]);
					double num = Conversions.ToDouble(sqlDataReader[2]);
					double num2 = Conversions.ToDouble(sqlDataReader[3]);
					double num3 = Conversions.ToDouble(sqlDataReader[4]);
					this.dgwProductos.Rows.Add(new object[]
					{
						text2,
						text3,
						num.ToString("N2"),
						num2.ToString("N2"),
						Math.Round(num3).ToString("N2")
					});
				}
			}
			sqlDataReader.Close();
		}

		// Token: 0x06000156 RID: 342 RVA: 0x0001A688 File Offset: 0x00018A88
		private void iniciaGridProductos()
		{
			DataGridViewButtonColumn dataGridViewButtonColumn = new DataGridViewButtonColumn();
			this.dgwProductos.Rows.Clear();
			this.dgwProductos.ColumnCount = 5;
			this.dgwProductos.Columns[0].Name = "Clave";
			this.dgwProductos.Columns[0].Width = 60;
			this.dgwProductos.Columns[1].Name = "Descripcion";
			this.dgwProductos.Columns[1].Width = 200;
			this.dgwProductos.Columns[2].Name = "Precio S/Impuesto";
			this.dgwProductos.Columns[2].Width = 100;
			this.dgwProductos.Columns[3].Name = "Impuesto";
			this.dgwProductos.Columns[3].Width = 100;
			this.dgwProductos.Columns[4].Name = "Precio";
			this.dgwProductos.Columns[4].Width = 100;
			this.DoubleBufferedASD(this.dgwProductos, true);
		}

		// Token: 0x06000157 RID: 343 RVA: 0x0001A7D4 File Offset: 0x00018BD4
		public void MostrarProductosAsignarBuscar()
		{
			SqlQuery sqlQuery = new SqlQuery();
			string text = "select a.idproducto , a.descripcion , b.preciosinimpuestos , b.impuesto1 , b.precio from productos A \r\n                    Inner Join productosdetalle B on b.idproducto = a.idproducto where a.descripcion like '%" + this.txtBuscarProducto.Text + "%' order by a.descripcion asc";
			SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery.execReader(text);
			bool hasRows = sqlDataReader.HasRows;
			if (hasRows)
			{
				this.iniciaGridProductos();
				while (sqlDataReader.Read())
				{
					string text2 = Conversions.ToString(sqlDataReader[0]);
					string text3 = Conversions.ToString(sqlDataReader[1]);
					double num = Conversions.ToDouble(sqlDataReader[2]);
					double num2 = Conversions.ToDouble(sqlDataReader[3]);
					double num3 = Conversions.ToDouble(sqlDataReader[4]);
					this.dgwProductos.Rows.Add(new object[]
					{
						text2,
						text3,
						num.ToString("N2"),
						num2.ToString("N2"),
						num3.ToString("N2")
					});
				}
			}
			sqlDataReader.Close();
		}

		// Token: 0x06000158 RID: 344 RVA: 0x00002A80 File Offset: 0x00000E80
		private void txtBuscarProducto_TextChanged_1(object sender, EventArgs e)
		{
			this.MostrarProductosAsignarBuscar();
		}

		// Token: 0x06000159 RID: 345 RVA: 0x00002A8A File Offset: 0x00000E8A
		private void PictureBox4_Click(object sender, EventArgs e)
		{
			this.PanelBuscarProducto.Visible = false;
		}

		// Token: 0x0600015A RID: 346 RVA: 0x0001A8D8 File Offset: 0x00018CD8
		private void dgwProductos_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
		{
			int num = 1;
			int rowIndex = e.RowIndex;
			int num2 = 1;
			double num3 = Conversions.ToDouble(this.txtDescuento.Text);
			try
			{
				string text = Conversions.ToString(this.dgwProductos.Rows[rowIndex].Cells["Clave"].Value);
				string text2 = Conversions.ToString(this.dgwProductos.Rows[rowIndex].Cells["Descripcion"].Value);
				double num4 = Conversions.ToDouble(this.dgwProductos.Rows[rowIndex].Cells["Impuesto"].Value);
				double num5 = Conversions.ToDouble(this.dgwProductos.Rows[rowIndex].Cells["Precio"].Value);
				double num6 = Conversions.ToDouble(this.dgwProductos.Rows[rowIndex].Cells["Precio S/Impuesto"].Value);
				double num7 = (double)num2 * num5;
				double num8 = (double)num2 * num6;
				this.dgvNotas.Rows.Add(new object[]
				{
					this.Foliodet,
					"",
					"1",
					text,
					text2,
					"0.00",
					num4,
					num5.ToString("N2"),
					num7.ToString("N2"),
					num6.ToString("N2"),
					num8.ToString("N2")
				});
			}
			catch (Exception ex)
			{
			}
			checked
			{
				try
				{
					foreach (object obj in ((IEnumerable)this.dgvNotas.Rows))
					{
						DataGridViewRow dataGridViewRow = (DataGridViewRow)obj;
						dataGridViewRow.Cells["Mov."].Value = num;
						num++;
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
				num = 0;
			}
			try
			{
				foreach (object obj2 in ((IEnumerable)this.dgvNotas.Rows))
				{
					DataGridViewRow dataGridViewRow2 = (DataGridViewRow)obj2;
					double num9 = default(double);
					num9 = Conversions.ToDouble(Operators.AddObject(num9, dataGridViewRow2.Cells["Importe"].Value));
					double num10 = Conversions.ToDouble(dataGridViewRow2.Cells["Impuesto"].Value);
					double num11 = default(double);
					num11 = Conversions.ToDouble(Operators.AddObject(num11, dataGridViewRow2.Cells["Importe Sin Impuestos"].Value));
					double num12 = num9 - num9 / 100.0 * num3;
					double num13 = num11 - num11 / 100.0 * num3;
					this.txtTotal.Text = Math.Round(num12).ToString("N2");
					this.txtSubtotal.Text = num13.ToString("N2");
				}
			}
			finally
			{
				IEnumerator enumerator2 = default(IEnumerator);
				if (enumerator2 is IDisposable)
				{
					(enumerator2 as IDisposable).Dispose();
				}
			}
			bool flag = this.dgvNotas.Rows.Count == 0;
			if (flag)
			{
				this.txtTotal.Text = "0.00";
				this.txtSubtotal.Text = "0.00";
			}
			this.PanelBuscarProducto.Visible = false;
		}

		// Token: 0x0600015B RID: 347 RVA: 0x000020A9 File Offset: 0x000004A9
		private void dgvNotas_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
		{
		}

		// Token: 0x0600015C RID: 348 RVA: 0x0001ACB0 File Offset: 0x000190B0
		private void iniciaGridFiormasPago()
		{
			DataGridViewButtonColumn dataGridViewButtonColumn = new DataGridViewButtonColumn();
			DataGridViewButtonColumn dataGridViewButtonColumn2 = new DataGridViewButtonColumn();
			this.DgvFormasPago.Rows.Clear();
			this.DgvFormasPago.ColumnCount = 4;
			this.DgvFormasPago.Columns[0].Name = "Clave";
			this.DgvFormasPago.Columns[0].Width = 60;
			this.DgvFormasPago.Columns[1].Name = "Descripcion";
			this.DgvFormasPago.Columns[1].Width = 200;
			this.DgvFormasPago.Columns[2].Name = "Importe";
			this.DgvFormasPago.Columns[2].Width = 100;
			this.DgvFormasPago.Columns[3].Name = "Propina";
			this.DgvFormasPago.Columns[3].Width = 100;
			dataGridViewButtonColumn.Width = 90;
			dataGridViewButtonColumn.Name = "Seleccionar...";
			dataGridViewButtonColumn.Visible = false;
			dataGridViewButtonColumn2.Width = 90;
			dataGridViewButtonColumn2.Name = "Eliminar Propina";
			dataGridViewButtonColumn2.Visible = false;
			this.DgvFormasPago.Columns.Add(dataGridViewButtonColumn);
			this.DgvFormasPago.Columns.Add(dataGridViewButtonColumn2);
			this.DoubleBufferedASD(this.DgvFormasPago, true);
		}

		// Token: 0x0600015D RID: 349 RVA: 0x0001AE2C File Offset: 0x0001922C
		public void MostrarFormasDePago()
		{
			SqlQuery sqlQuery = new SqlQuery();
			bool flag = Operators.CompareString(this.lblTipoArchivo.Text, "ARCHIVO REAL", false) == 0;
			if (flag)
			{
				string text = "select a.idformadepago ,b.descripcion , a.importe , a.propina  from chequespagos A \r\n                    Inner Join formasdepago B on b.idformadepago = a.idformadepago where folio='" + this.Foliodet + "'";
				SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery.execReader(text);
				bool hasRows = sqlDataReader.HasRows;
				if (hasRows)
				{
					this.iniciaGridFiormasPago();
					while (sqlDataReader.Read())
					{
						string text2 = Conversions.ToString(sqlDataReader[0]);
						string text3 = Conversions.ToString(sqlDataReader[1]);
						double num = Conversions.ToDouble(sqlDataReader[2]);
						double num2 = Conversions.ToDouble(sqlDataReader[3]);
						this.DgvFormasPago.Rows.Add(new object[]
						{
							text2,
							text3,
							Math.Round(num).ToString("N2"),
							num2.ToString("N2")
						});
					}
				}
				else
				{
					this.iniciaGridFiormasPago();
				}
				sqlDataReader.Close();
				try
				{
					this.DgvFormasPago.Rows[0].Selected = true;
					int num3 = this.DgvFormasPago.CurrentRow.Index;
					Tools.NumeroFilaFormasDePago = this.DgvFormasPago.CurrentRow.Index;
					this.lblNumeroFilaFormaPago.Text = Conversions.ToString(num3);
				}
				catch (Exception ex)
				{
				}
				this.DgvFormasPago.ClearSelection();
			}
			bool flag2 = Operators.CompareString(this.lblTipoArchivo.Text, "ARCHIVO FISCAL", false) == 0;
			if (flag2)
			{
				string text = "select a.idformadepago ,b.descripcion , a.importe , a.propina  from chequespagosf A \r\n                    Inner Join formasdepago B on b.idformadepago = a.idformadepago where folio='" + this.Foliodet + "'";
				SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery.execReader(text);
				bool hasRows2 = sqlDataReader.HasRows;
				if (hasRows2)
				{
					this.iniciaGridFiormasPago();
					while (sqlDataReader.Read())
					{
						string text2 = Conversions.ToString(sqlDataReader[0]);
						string text3 = Conversions.ToString(sqlDataReader[1]);
						double num = Conversions.ToDouble(sqlDataReader[2]);
						double num2 = Conversions.ToDouble(sqlDataReader[3]);
						this.DgvFormasPago.Rows.Add(new object[]
						{
							text2,
							text3,
							Math.Round(num).ToString("N2"),
							num2.ToString("N2")
						});
					}
				}
				else
				{
					this.iniciaGridFiormasPago();
				}
				sqlDataReader.Close();
				try
				{
					this.DgvFormasPago.Rows[0].Selected = true;
					int num3 = this.DgvFormasPago.CurrentRow.Index;
					Tools.NumeroFilaFormasDePago = this.DgvFormasPago.CurrentRow.Index;
					this.lblNumeroFilaFormaPago.Text = Conversions.ToString(num3);
				}
				catch (Exception ex2)
				{
				}
				this.DgvFormasPago.ClearSelection();
			}
		}

		// Token: 0x0600015E RID: 350 RVA: 0x0001B148 File Offset: 0x00019548
		private void DgvFormasPago_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			int rowIndex = e.RowIndex;
			bool flag = e.RowIndex >= 0 && e.ColumnIndex == 4;
			if (flag)
			{
				int index = this.DgvFormasPago.CurrentRow.Index;
				Tools.NumeroFilaFormasDePago = this.DgvFormasPago.CurrentRow.Index;
				this.lblNumeroFilaFormaPago.Text = Conversions.ToString(index);
			}
			bool flag2 = e.RowIndex >= 0 && e.ColumnIndex == 5;
			if (flag2)
			{
				this.DgvFormasPago.Rows[rowIndex].Cells[3].Value = "0.00";
				this.txtPropina.Text = "0.00";
			}
		}

		// Token: 0x0600015F RID: 351 RVA: 0x0001B204 File Offset: 0x00019604
		private void Button2_Click(object sender, EventArgs e)
		{
			DateTime fIni = this.dateFechaIni.Value.Date;
			DateTime fFin = this.dateFechaFin.Value.Date;
			if (fFin < fIni)
			{
				Interaction.MsgBox("La fecha final es menor que la fecha inicial.", MsgBoxStyle.Exclamation, "Licencia");
				return;
			}
			for (DateTime fm = new DateTime(fIni.Year, fIni.Month, 1); fm <= new DateTime(fFin.Year, fFin.Month, 1); fm = fm.AddMonths(1))
			{
				if (!LicenciaOnline.MesActivo(fm.Year, fm.Month))
				{
					Interaction.MsgBox("No hay licencia activa en el panel para " + LicenciaOnline.MesNombre(fm.Month) + " " + fm.Year + "." + Environment.NewLine + "No se puede ejecutar la operación.", MsgBoxStyle.Critical, "Licencia");
					return;
				}
			}
			SqlQuery sqlQuery = new SqlQuery();
			string text = this.txtBuscarFolio.Text;
			string text2 = this.txtSerie.Text;
			Tools.Consumo = Conversions.ToDouble(this.txtTotal.Text);
			Tools.DescuentoMia_Renta = Conversions.ToDouble(this.txtDescuento.Text);
			Tools.SerieDelTicketLG = this.txtSerie.Text;
			Tools.NumchequeDelticketLG = this.txtBuscarFolio.Text;
			MyProject.Forms.FormListadoFormasDePago.ShowDialog();
			DateTime dateTime = Conversions.ToDate(this.lblhoradelticket.Text);
			string text3 = this.lblestacionName.Text;
			string text4 = this.lblidmesero.Text;
			string text5 = this.lblidturno.Text;
			double num = Conversions.ToDouble(this.txtDescuento.Text);
			bool flag = Operators.CompareString(this.lblTipoArchivo.Text, "ARCHIVO REAL", false) == 0;
			if (flag)
			{
				bool flag2 = Tools.ActualizaFormaPagoCuentas == 1;
				if (flag2)
				{
					this.MostrarFormasDePago();
					string text6 = "SELECT Propina FROM cheques WHERE folio='" + this.Foliodet + "'";
					SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery.execReader(text6);
					bool flag3 = sqlDataReader.Read();
					if (flag3)
					{
						double num2 = Conversions.ToDouble(sqlDataReader[0]);
						bool flag4 = num2 != 0.0;
						if (flag4)
						{
							text6 = "SELECT TOP 1 Folio From MovtosCaja WHERE idturno='" + this.lblidturno.Text + "'";
							sqlDataReader = (SqlDataReader)sqlQuery.execReader(text6);
							bool flag5 = sqlDataReader.Read();
							if (flag5)
							{
								string text7 = Conversions.ToString(sqlDataReader[0]);
								text6 = string.Concat(new string[]
								{
									"Update movtoscaja Set importe = importe + (Select propina from cheques where numcheque ='",
									Tools.NumchequeDelticketLG.ToString(),
									"' and  seriefolio = '",
									Tools.SerieDelTicketLG,
									"') where folio=  '",
									text7,
									"'"
								});
								sqlQuery.execQuery(text6);
							}
						}
					}
					sqlDataReader.Close();
					try
					{
						foreach (object obj in ((IEnumerable)this.dgvNotas.Rows))
						{
							DataGridViewRow dataGridViewRow = (DataGridViewRow)obj;
							string text8 = Conversions.ToString(dataGridViewRow.Cells["Mov."].Value);
							string text9 = Conversions.ToString(dataGridViewRow.Cells["Cantidad"].Value);
							string text10 = Conversions.ToString(dataGridViewRow.Cells["Clave"].Value);
							double num3 = Conversions.ToDouble(dataGridViewRow.Cells["Desc. %"].Value);
							double num4 = Conversions.ToDouble(dataGridViewRow.Cells["Precio"].Value);
							double num5 = Conversions.ToDouble(dataGridViewRow.Cells["Impuesto"].Value);
							double num6 = Conversions.ToDouble(dataGridViewRow.Cells["PrecioSinImpuestos"].Value);
							text6 = string.Concat(new string[]
							{
								"insert into cheqdet (\r\n                                Foliodet,\r\n                                movimiento,\r\n                                comanda,\r\n                                Cantidad,\r\n                                idproducto,\r\n                                Descuento,\r\n                                Precio,\r\n                                impuesto1,\r\n                                impuesto2,\r\n                                impuesto3,\r\n                                preciosinimpuestos,\r\n                                tiempo,\r\n                                hora,\r\n                                modificador,\r\n                                mitad,\r\n                                comentario,\r\n                                idEstacion,\r\n                                usuariodescuento,\r\n                                comentariodescuento,\r\n                                idtipodescuento,\r\n                                horaproduccion,\r\n                                idproductocompuesto,\r\n                                productocompuestoprincipal,\r\n                                preciocatalogo,\r\n                                marcar,\r\n                                idmeseroproducto,\r\n                                prioridadproduccion,\r\n                                estatuspatin,\r\n                                idcortesia,\r\n                                numerotarjeta,\r\n                                estadomonitor,\r\n                                llavemovto,\r\n                                horameserofinalizado,\r\n                                meserofinalizado,\r\n                                sistema_envio,\r\n                                idturno_cierre,\r\n                                procesado,\r\n                                promovolumen,\r\n                                iddispositivo,\r\n                                productsyncidsr,\r\n                                subtotalsrx,\r\n                                totalsrx,\r\n                                idlistaprecio,\r\n                                tipocambio,\r\n                                idmovtobillar,\r\n                                impuestoimporte3,\r\n                                estrateca_DiscountCode,\r\n                                estrateca_DiscountID,\r\n                                estrateca_DiscountAmount)\r\n\r\n\r\n                                Values(\r\n                                '",
								this.Foliodet.ToString(),
								"',\r\n                                '",
								text8,
								"',\r\n                                '',\r\n                                '",
								text9,
								"',\r\n                                '",
								text10.ToString(),
								"',\r\n                                '",
								num3.ToString(),
								"',\r\n                                '",
								num4.ToString("N2"),
								"',\r\n                                '",
								num5.ToString("N2"),
								"',\r\n                                '0.00',\r\n                                '0.00',\r\n                                '",
								num6.ToString("N2"),
								"',\r\n                                '',\r\n                                '",
								dateTime.ToString(Tools.strFormatoFechaLargo),
								"',\r\n                                '0',\r\n                                '0',\r\n                                '',\r\n                                '",
								text3.ToString(),
								"',\r\n                                '',\r\n                                '',\r\n                                '',\r\n                                NULL,\r\n                                   '',\r\n                                '0',\r\n                                '",
								num4.ToString("N2"),
								"',\r\n                                '0',\r\n                                '",
								text4.ToString(),
								"',\r\n                                NULL,\r\n                                '0',\r\n                                '',\r\n                                '',\r\n                                '0',\r\n                                NULL,\r\n                                NULL,\r\n                                NULL,\r\n                                '1',\r\n                                '",
								text5.ToString(),
								"',\r\n                                '1',\r\n                                '0',\r\n                                '-1',\r\n                                '-1',\r\n                                '-1.00000',\r\n                                '-1.00000',\r\n                                NULL,\r\n                                NULL,\r\n                                '0',\r\n                                '0.00',\r\n                                '',\r\n                                '',\r\n                                '0.00')"
							});
							sqlQuery.execQuery(text6);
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
					bool flag6 = num == 100.0;
					if (flag6)
					{
						text6 = "UPDATE Cheques set descuentoimporte='0.00' ,totalalimentos='0.00', totalalimentossindescuentos='0.00', totalsindescuento='0.00',subtotalcondescuento='0.00' , subtotal='0.00', totalbebidas='0.00' ,  totalbebidassindescuentos='0.00' , totalotrossindescuentos='0.00' , totaldescuentoalimentos= '0.00' , totaldescuentobebidas='0.00' , totaldescuentootros='0.00' , totaldescuentos='0.00' , totaldescuentoycortesia='0.00' Where folio='" + this.Foliodet + "'";
						sqlQuery.execQuery(text6);
						text6 = "SELECT Cantidad , Descuento , PreciosinImpuestos FROM Cheqdet Where foliodet='" + this.Foliodet + "' ";
						sqlDataReader = (SqlDataReader)sqlQuery.execReader(text6);
						bool hasRows = sqlDataReader.HasRows;
						if (hasRows)
						{
							while (sqlDataReader.Read())
							{
								double num7 = Conversions.ToDouble(sqlDataReader[0]);
								double num8 = Conversions.ToDouble(sqlDataReader[1]);
								double num9 = Conversions.ToDouble(sqlDataReader[2]);
								double num10 = num7 * num9 / 100.0 * num;
								text6 = string.Concat(new string[]
								{
									"UPDATE Cheques set DescuentoImporte = DescuentoImporte + '",
									num10.ToString("N2"),
									"'  , totaldescuentoycortesia = totaldescuentoycortesia + '",
									num10.ToString("N2"),
									"' Where folio='",
									this.Foliodet,
									"'"
								});
								sqlQuery.execQuery(text6);
							}
							sqlDataReader.Close();
						}
						text6 = "select ISNULL(sum(preciosinimpuestos*cantidad),0)  from cheqdet A \r\n                                            Inner Join Productos B on B.idproducto = a.idproducto\r\n                                            Inner join grupos C on C.idgrupo = b.idgrupo\r\n                                            Inner Join gruposiclasificacion D on D.clasificacionventa = c.clasificacion \r\n                                            WHERE\r\n                                            a.foliodet='" + this.Foliodet + "' and d.clasificacionventa=1";
						sqlDataReader = (SqlDataReader)sqlQuery.execReader(text6);
						bool hasRows2 = sqlDataReader.HasRows;
						if (hasRows2)
						{
							while (sqlDataReader.Read())
							{
								double num11 = Conversions.ToDouble(sqlDataReader[0]);
								text6 = string.Concat(new string[]
								{
									"Update Cheques set  totalbebidassindescuentos='",
									num11.ToString("N2"),
									"' , totalsindescuento = totalsindescuento + '",
									num11.ToString("N2"),
									"' , subtotal= subtotal + '",
									num11.ToString("N2"),
									"' where folio='",
									this.Foliodet,
									"'"
								});
								sqlQuery.execQuery(text6);
							}
							sqlDataReader.Close();
						}
						text6 = "select ISNULL(sum(preciosinimpuestos*cantidad),0)   from cheqdet A \r\n                                                        Inner Join Productos B on B.idproducto = a.idproducto\r\n                                                        Inner join grupos C on C.idgrupo = b.idgrupo\r\n                                                        Inner Join gruposiclasificacion D on D.clasificacionventa = c.clasificacion \r\n                                                        WHERE\r\n                                                        a.foliodet='" + this.Foliodet + "' and d.clasificacionventa=2";
						sqlDataReader = (SqlDataReader)sqlQuery.execReader(text6);
						bool hasRows3 = sqlDataReader.HasRows;
						if (hasRows3)
						{
							while (sqlDataReader.Read())
							{
								double num12 = Conversions.ToDouble(sqlDataReader[0]);
								text6 = string.Concat(new string[]
								{
									"Update Cheques set  totalalimentossindescuentos='",
									num12.ToString("N2"),
									"' , totalsindescuento= totalsindescuento + '",
									num12.ToString("N2"),
									"' , subtotal= subtotal + '",
									num12.ToString("N2"),
									"' where folio='",
									this.Foliodet,
									"'"
								});
								sqlQuery.execQuery(text6);
							}
							sqlDataReader.Close();
						}
						text6 = "select ISNULL(sum(preciosinimpuestos*cantidad),0)  from cheqdet A \r\n                                                        Inner Join Productos B on B.idproducto = a.idproducto\r\n                                                        Inner join grupos C on C.idgrupo = b.idgrupo\r\n                                                        Inner Join gruposiclasificacion D on D.clasificacionventa = c.clasificacion \r\n                                                        WHERE\r\n                                                        a.foliodet='" + this.Foliodet + "' and d.clasificacionventa=3";
						sqlDataReader = (SqlDataReader)sqlQuery.execReader(text6);
						bool hasRows4 = sqlDataReader.HasRows;
						if (hasRows4)
						{
							while (sqlDataReader.Read())
							{
								double num13 = Conversions.ToDouble(sqlDataReader[0]);
								text6 = string.Concat(new string[]
								{
									"Update Cheques set  totalotrossindescuentos='",
									num13.ToString("N2"),
									"' ,totalsindescuento= totalsindescuento +'",
									num13.ToString("N2"),
									"' , subtotal= subtotal + '",
									num13.ToString("N2"),
									"'  where folio='",
									this.Foliodet,
									"'"
								});
								sqlQuery.execQuery(text6);
							}
						}
						sqlDataReader.Close();
					}
					bool flag7 = (num >= 0.0) & (num < 100.0);
					if (flag7)
					{
						text6 = "UPDATE Cheques set descuentoimporte='0.00' ,totalalimentos='0.00', totalalimentossindescuentos='0.00', totalsindescuento='0.00',subtotalcondescuento='0.00' , subtotal='0.00', totalbebidas='0.00' ,  totalbebidassindescuentos='0.00' , totalotrossindescuentos='0.00' , totaldescuentoalimentos= '0.00' , totaldescuentobebidas='0.00' , totaldescuentootros='0.00' , totaldescuentos='0.00' , totaldescuentoycortesia='0.00' Where folio='" + this.Foliodet + "'";
						sqlQuery.execQuery(text6);
						text6 = "SELECT Cantidad , Descuento , PreciosinImpuestos FROM Cheqdet Where foliodet='" + this.Foliodet + "' and descuento > 0 ";
						sqlDataReader = (SqlDataReader)sqlQuery.execReader(text6);
						bool hasRows5 = sqlDataReader.HasRows;
						if (hasRows5)
						{
							while (sqlDataReader.Read())
							{
								double num7 = Conversions.ToDouble(sqlDataReader[0]);
								double num8 = Conversions.ToDouble(sqlDataReader[1]);
								double num9 = Conversions.ToDouble(sqlDataReader[2]);
								text6 = string.Concat(new string[]
								{
									"Update Cheques set  totaldescuentoycortesia= totaldescuentoycortesia +'",
									(num7 * num9 / 100.0 * num8).ToString("N2"),
									"'  where folio='",
									this.Foliodet,
									"'"
								});
								sqlQuery.execQuery(text6);
							}
							sqlDataReader.Close();
						}
						text6 = "select ISNULL(sum(preciosinimpuestos*cantidad),0)  from cheqdet A \r\n                                            Inner Join Productos B on B.idproducto = a.idproducto\r\n                                            Inner join grupos C on C.idgrupo = b.idgrupo\r\n                                            Inner Join gruposiclasificacion D on D.clasificacionventa = c.clasificacion \r\n                                            WHERE\r\n                                            a.foliodet='" + this.Foliodet + "' and d.clasificacionventa=1";
						sqlDataReader = (SqlDataReader)sqlQuery.execReader(text6);
						bool hasRows6 = sqlDataReader.HasRows;
						if (hasRows6)
						{
							while (sqlDataReader.Read())
							{
								text6 = string.Concat(new string[]
								{
									"Update Cheques set  totalbebidassindescuentos= totalbebidassindescuentos +'",
									Conversions.ToDouble(sqlDataReader[0]).ToString("N2"),
									"' where folio='",
									this.Foliodet,
									"'"
								});
								sqlQuery.execQuery(text6);
							}
							sqlDataReader.Close();
						}
						text6 = "select a.Cantidad , a.Descuento , a.PreciosinImpuestos from cheqdet A \r\n                                            Inner Join Productos B on B.idproducto = a.idproducto\r\n                                            Inner join grupos C on C.idgrupo = b.idgrupo\r\n                                            Inner Join gruposiclasificacion D on D.clasificacionventa = c.clasificacion \r\n                                            WHERE\r\n                                            a.foliodet='" + this.Foliodet + "' and d.clasificacionventa=1";
						sqlDataReader = (SqlDataReader)sqlQuery.execReader(text6);
						bool hasRows7 = sqlDataReader.HasRows;
						if (hasRows7)
						{
							while (sqlDataReader.Read())
							{
								double num7 = Conversions.ToDouble(sqlDataReader[0]);
								double num8 = Conversions.ToDouble(sqlDataReader[1]);
								double num9 = Conversions.ToDouble(sqlDataReader[2]);
								double num14 = Conversions.ToDouble((num7 * num9 - num7 * num9 / 100.0 * num8).ToString("n2"));
								text6 = string.Concat(new string[]
								{
									"Update Cheques set  totalbebidas= totalbebidas +'",
									num14.ToString("N2"),
									"' ,subtotal= subtotal + '",
									num14.ToString("N2"),
									"' , subtotalcondescuento = subtotalcondescuento +  '",
									num14.ToString("N2"),
									"' , TotalSinDescuento=TotalSinDescuento + '",
									num14.ToString("N2"),
									"'    where folio='",
									this.Foliodet,
									"'"
								});
								sqlQuery.execQuery(text6);
							}
							sqlDataReader.Close();
						}
						text6 = "select ISNULL(sum(preciosinimpuestos*cantidad),0)   from cheqdet A \r\n                                                        Inner Join Productos B on B.idproducto = a.idproducto\r\n                                                        Inner join grupos C on C.idgrupo = b.idgrupo\r\n                                                        Inner Join gruposiclasificacion D on D.clasificacionventa = c.clasificacion \r\n                                                        WHERE\r\n                                                        a.foliodet='" + this.Foliodet + "' and d.clasificacionventa=2";
						sqlDataReader = (SqlDataReader)sqlQuery.execReader(text6);
						bool hasRows8 = sqlDataReader.HasRows;
						if (hasRows8)
						{
							while (sqlDataReader.Read())
							{
								text6 = string.Concat(new string[]
								{
									"Update Cheques set  totalalimentossindescuentos= totalalimentossindescuentos+ '",
									Conversions.ToDouble(sqlDataReader[0]).ToString("N2"),
									"' where folio='",
									this.Foliodet,
									"'"
								});
								sqlQuery.execQuery(text6);
							}
							sqlDataReader.Close();
						}
						text6 = "select a.Cantidad , a.Descuento , a.PreciosinImpuestos from cheqdet A \r\n                                            Inner Join Productos B on B.idproducto = a.idproducto\r\n                                            Inner join grupos C on C.idgrupo = b.idgrupo\r\n                                            Inner Join gruposiclasificacion D on D.clasificacionventa = c.clasificacion \r\n                                            WHERE\r\n                                            a.foliodet='" + this.Foliodet + "' and d.clasificacionventa=2";
						sqlDataReader = (SqlDataReader)sqlQuery.execReader(text6);
						bool hasRows9 = sqlDataReader.HasRows;
						if (hasRows9)
						{
							while (sqlDataReader.Read())
							{
								double num7 = Conversions.ToDouble(sqlDataReader[0]);
								double num8 = Conversions.ToDouble(sqlDataReader[1]);
								double num9 = Conversions.ToDouble(sqlDataReader[2]);
								double num15 = Conversions.ToDouble((num7 * num9 - num7 * num9 / 100.0 * num8).ToString("n2"));
								text6 = string.Concat(new string[]
								{
									"Update Cheques set  totalalimentos= totalalimentos + '",
									num15.ToString("N2"),
									"' , subtotal= subtotal + '",
									num15.ToString("N2"),
									"' , subtotalcondescuento = subtotalcondescuento +  '",
									num15.ToString("N2"),
									"' ,  TotalSinDescuento=TotalSinDescuento + '",
									num15.ToString("N2"),
									"'  where folio='",
									this.Foliodet,
									"'"
								});
								sqlQuery.execQuery(text6);
							}
							sqlDataReader.Close();
						}
						text6 = "select ISNULL(sum(preciosinimpuestos*cantidad),0)  from cheqdet A \r\n                                                        Inner Join Productos B on B.idproducto = a.idproducto\r\n                                                        Inner join grupos C on C.idgrupo = b.idgrupo\r\n                                                        Inner Join gruposiclasificacion D on D.clasificacionventa = c.clasificacion \r\n                                                        WHERE\r\n                                                        a.foliodet='" + this.Foliodet + "' and d.clasificacionventa=3";
						sqlDataReader = (SqlDataReader)sqlQuery.execReader(text6);
						bool hasRows10 = sqlDataReader.HasRows;
						if (hasRows10)
						{
							while (sqlDataReader.Read())
							{
								text6 = string.Concat(new string[]
								{
									"Update Cheques set  totalotrossindescuentos='",
									Conversions.ToDouble(sqlDataReader[0]).ToString("N2"),
									"' where folio='",
									this.Foliodet,
									"'"
								});
								sqlQuery.execQuery(text6);
							}
							sqlDataReader.Close();
						}
						text6 = "select a.Cantidad , a.Descuento , a.PreciosinImpuestos from cheqdet A \r\n                                            Inner Join Productos B on B.idproducto = a.idproducto\r\n                                            Inner join grupos C on C.idgrupo = b.idgrupo\r\n                                            Inner Join gruposiclasificacion D on D.clasificacionventa = c.clasificacion \r\n                                            WHERE\r\n                                            a.foliodet='" + this.Foliodet + "' and d.clasificacionventa=3";
						sqlDataReader = (SqlDataReader)sqlQuery.execReader(text6);
						bool hasRows11 = sqlDataReader.HasRows;
						if (hasRows11)
						{
							while (sqlDataReader.Read())
							{
								double num7 = Conversions.ToDouble(sqlDataReader[0]);
								double num8 = Conversions.ToDouble(sqlDataReader[1]);
								double num9 = Conversions.ToDouble(sqlDataReader[2]);
								double num16 = Conversions.ToDouble((num7 * num9 - num7 * num9 / 100.0 * num8).ToString("n2"));
								text6 = string.Concat(new string[]
								{
									"Update Cheques set  totalotros= totalotros +'",
									num16.ToString("N2"),
									"' ,  subtotal= subtotal + '",
									num16.ToString("N2"),
									"' , subtotalcondescuento = subtotalcondescuento +  '",
									num16.ToString("N2"),
									"' , TotalSinDescuento=TotalSinDescuento + '",
									num16.ToString("N2"),
									"'   where folio='",
									this.Foliodet,
									"'"
								});
								sqlQuery.execQuery(text6);
							}
						}
					}
					bool flag8 = (num > 0.0) & (num < 100.0);
					if (flag8)
					{
						text6 = "Select Subtotal from Cheques where folio='" + this.Foliodet + "'";
						sqlDataReader = (SqlDataReader)sqlQuery.execReader(text6);
						bool flag9 = sqlDataReader.Read();
						if (flag9)
						{
							double num17 = Conversions.ToDouble(sqlDataReader[0]);
							num17 = num17 / 100.0 * num;
							double num18 = Conversions.ToDouble(sqlDataReader[0]);
							text6 = string.Concat(new string[]
							{
								"Update Cheques set  subtotalcondescuento ='",
								(num18 - num18 / 100.0 * num).ToString("N2"),
								"' , DescuentoImporte = DescuentoImporte + '",
								num17.ToString("N2"),
								"' ,totaldescuentos = totaldescuentos + '",
								num17.ToString("N2"),
								"' , totaldescuentoycortesia = totaldescuentoycortesia + '",
								num17.ToString("N2"),
								"'  where Folio = '",
								this.Foliodet,
								"' "
							});
							sqlQuery.execQuery(text6);
						}
						sqlDataReader.Close();
						text6 = "select a.Cantidad , a.Descuento , a.PreciosinImpuestos from cheqdet A \r\n                                            Inner Join Productos B on B.idproducto = a.idproducto\r\n                                            Inner join grupos C on C.idgrupo = b.idgrupo\r\n                                            Inner Join gruposiclasificacion D on D.clasificacionventa = c.clasificacion \r\n                                            WHERE\r\n                                            a.foliodet='" + this.Foliodet + "' and d.clasificacionventa=1";
						sqlDataReader = (SqlDataReader)sqlQuery.execReader(text6);
						bool hasRows12 = sqlDataReader.HasRows;
						if (hasRows12)
						{
							while (sqlDataReader.Read())
							{
								double num7 = Conversions.ToDouble(sqlDataReader[0]);
								double num8 = Conversions.ToDouble(sqlDataReader[1]);
								double num9 = Conversions.ToDouble(sqlDataReader[2]);
								double num19 = num7 * num9 / 100.0 * num8;
								double num14 = num7 * num9 - num7 * num9 / 100.0 * num8;
								text6 = string.Concat(new string[]
								{
									"Update Cheques set  totaldescuentobebidas= totaldescuentobebidas +'",
									Conversions.ToDouble((num14 - num14 / 100.0 * num).ToString("n2")).ToString("N2"),
									"' where folio='",
									this.Foliodet,
									"'"
								});
								sqlQuery.execQuery(text6);
							}
						}
						text6 = "select a.Cantidad , a.Descuento , a.PreciosinImpuestos from cheqdet A \r\n                                            Inner Join Productos B on B.idproducto = a.idproducto\r\n                                            Inner join grupos C on C.idgrupo = b.idgrupo\r\n                                            Inner Join gruposiclasificacion D on D.clasificacionventa = c.clasificacion \r\n                                            WHERE\r\n                                            a.foliodet='" + this.Foliodet + "' and d.clasificacionventa=2";
						sqlDataReader = (SqlDataReader)sqlQuery.execReader(text6);
						bool hasRows13 = sqlDataReader.HasRows;
						if (hasRows13)
						{
							while (sqlDataReader.Read())
							{
								double num7 = Conversions.ToDouble(sqlDataReader[0]);
								double num8 = Conversions.ToDouble(sqlDataReader[1]);
								double num9 = Conversions.ToDouble(sqlDataReader[2]);
								double num19 = num7 * num9 / 100.0 * num8;
								double num15 = num7 * num9 - num7 * num9 / 100.0 * num8;
								text6 = string.Concat(new string[]
								{
									"Update Cheques set  totaldescuentoalimentos= totaldescuentoalimentos +'",
									Conversions.ToDouble((num15 - num15 / 100.0 * num).ToString("n2")).ToString("N2"),
									"'  where folio='",
									this.Foliodet,
									"'"
								});
								sqlQuery.execQuery(text6);
							}
						}
						text6 = "select a.Cantidad , a.Descuento , a.PreciosinImpuestos from cheqdet A \r\n                                            Inner Join Productos B on B.idproducto = a.idproducto\r\n                                            Inner join grupos C on C.idgrupo = b.idgrupo\r\n                                            Inner Join gruposiclasificacion D on D.clasificacionventa = c.clasificacion \r\n                                            WHERE\r\n                                            a.foliodet='" + this.Foliodet + "' and d.clasificacionventa=3";
						sqlDataReader = (SqlDataReader)sqlQuery.execReader(text6);
						bool hasRows14 = sqlDataReader.HasRows;
						if (hasRows14)
						{
							while (sqlDataReader.Read())
							{
								double num7 = Conversions.ToDouble(sqlDataReader[0]);
								double num8 = Conversions.ToDouble(sqlDataReader[1]);
								double num9 = Conversions.ToDouble(sqlDataReader[2]);
								double num19 = num7 * num9 / 100.0 * num8;
								double num16 = num7 * num9 - num7 * num9 / 100.0 * num8;
								text6 = string.Concat(new string[]
								{
									"Update Cheques set  totaldescuentootros= totaldescuentootros +'",
									Conversions.ToDouble((num16 - num16 / 100.0 * num).ToString("n2")).ToString("N2"),
									"' where folio='",
									this.Foliodet,
									"'"
								});
								sqlQuery.execQuery(text6);
							}
						}
					}
					text6 = "select ISNULL(sum(preciosinimpuestos*cantidad/100 *impuesto1),0) from cheqdet where foliodet = '" + this.Foliodet + "'";
					sqlDataReader = (SqlDataReader)sqlQuery.execReader(text6);
					bool flag10 = sqlDataReader.Read();
					if (flag10)
					{
						double num20 = Conversions.ToDouble(sqlDataReader[0]);
						num20 -= num20 / 100.0 * num;
					}
					text6 = "select ISNULL(sum(precio*cantidad-(preciosinimpuestos*cantidad/100*impuesto1)),0) from cheqdet where foliodet = '" + this.Foliodet + "'";
					sqlDataReader = (SqlDataReader)sqlQuery.execReader(text6);
					bool flag11 = sqlDataReader.Read();
					if (flag11)
					{
						double num21 = Conversions.ToDouble(sqlDataReader[0]);
						num21 -= num21 / 100.0 * num;
					}
					double num22 = Conversions.ToDouble(this.txtTotal.Text);
					text6 = string.Concat(new string[]
					{
						"Update cheques Set total = '",
						num22.ToString("N2"),
						"'  , totalconpropina = '",
						num22.ToString("N2"),
						"' , TotalConCargo='",
						num22.ToString("N2"),
						"' ,  TotalConPropinaCargo='",
						num22.ToString("N2"),
						"'    where folio = '",
						this.Foliodet,
						"'"
					});
					sqlQuery.execQuery(text6);
					string text11 = Conversions.ToDate(this.dateFechaIni.Text + " " + this.dateHoraIni.Text).ToString(Tools.strFormatoFechaLargo);
					string text12 = Conversions.ToDate(this.dateFechaFin.Text + " " + this.dateHoraFin.Text).ToString(Tools.strFormatoFechaLargo);
					List<string> list = new List<string>();
					text6 = "select distinct (idturno) from Cheques  where folio ='" + this.Foliodet + "' and cierre is not  null";
					sqlDataReader = (SqlDataReader)sqlQuery.execReader(text6);
					bool hasRows15 = sqlDataReader.HasRows;
					if (hasRows15)
					{
						while (sqlDataReader.Read())
						{
							list.Add(Conversions.ToString(sqlDataReader[0]));
						}
						sqlDataReader.Close();
					}
					try
					{
						foreach (string text13 in list)
						{
							text6 = "Select ISNULL(sum(importe),0) from movtoscaja Where idturno = '" + text13 + "' And  pagodepropina = 1";
							sqlDataReader = (SqlDataReader)sqlQuery.execReader(text6);
							sqlDataReader.Read();
							double num23 = Conversions.ToDouble(sqlDataReader[0]);
							sqlDataReader.Close();
							text6 = string.Concat(new string[]
							{
								"Select \r\n                            ISNULL(sum(efectivo),0),\r\n                            ISNULL(sum(tarjeta),0),\r\n                            ISNULL(sum(vales),0),\r\n                            ISNULL(sum(otros),0)\r\n                            from cheques WHERE idempresa='",
								Tools.id_Empresa,
								"' and  idturno = '",
								text13,
								"'"
							});
							sqlDataReader = (SqlDataReader)sqlQuery.execReader(text6);
							sqlDataReader.Read();
							double num24 = Conversions.ToDouble(Operators.SubtractObject(sqlDataReader[0], num23));
							double num25 = Conversions.ToDouble(sqlDataReader[1]);
							double num26 = Conversions.ToDouble(sqlDataReader[2]);
							double num27 = Conversions.ToDouble(sqlDataReader[3]);
							double num28 = num24;
							text6 = string.Concat(new string[]
							{
								"Update turnos Set efectivo='",
								num28.ToString("N2"),
								"',tarjeta='",
								num25.ToString("N2"),
								"',vales='",
								num26.ToString("N2"),
								"', credito='",
								num27.ToString("N2"),
								"' Where idturno = '",
								text13,
								"'"
							});
							sqlQuery.execQuery(text6);
							this.MostrarReporteDetalleTickets();
						}
					}
					finally
					{
						List<string>.Enumerator enumerator2 = default(List<string>.Enumerator);
						((IDisposable)enumerator2).Dispose();
					}
				}
			}
			bool flag12 = Operators.CompareString(this.lblTipoArchivo.Text, "ARCHIVO FISCAL", false) == 0;
			if (flag12)
			{
				bool flag13 = Tools.ActualizaFormaPagoCuentas == 1;
				if (flag13)
				{
					this.MostrarFormasDePago();
					string text6 = "SELECT Propina FROM chequesf WHERE folio='" + this.Foliodet + "'";
					SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery.execReader(text6);
					bool flag14 = sqlDataReader.Read();
					if (flag14)
					{
						double num2 = Conversions.ToDouble(sqlDataReader[0]);
					}
					sqlDataReader.Close();
					try
					{
						foreach (object obj2 in ((IEnumerable)this.dgvNotas.Rows))
						{
							DataGridViewRow dataGridViewRow2 = (DataGridViewRow)obj2;
							string text8 = Conversions.ToString(dataGridViewRow2.Cells["Mov."].Value);
							string text9 = Conversions.ToString(dataGridViewRow2.Cells["Cantidad"].Value);
							string text10 = Conversions.ToString(dataGridViewRow2.Cells["Clave"].Value);
							double num3 = Conversions.ToDouble(dataGridViewRow2.Cells["Desc. %"].Value);
							double num4 = Conversions.ToDouble(dataGridViewRow2.Cells["Precio"].Value);
							double num5 = Conversions.ToDouble(dataGridViewRow2.Cells["Impuesto"].Value);
							double num6 = Conversions.ToDouble(dataGridViewRow2.Cells["PrecioSinImpuestos"].Value);
							text6 = string.Concat(new string[]
							{
								"insert into cheqdetf (\r\n                                Foliodet,\r\n                                movimiento,\r\n                                comanda,\r\n                                Cantidad,\r\n                                idproducto,\r\n                                Descuento,\r\n                                Precio,\r\n                                impuesto1,\r\n                                impuesto2,\r\n                                impuesto3,\r\n                                preciosinimpuestos,\r\n                                tiempo,\r\n                                hora,\r\n                                modificador,\r\n                                mitad,\r\n                                comentario,\r\n                                idEstacion,\r\n                                usuariodescuento,\r\n                                comentariodescuento,\r\n                                idtipodescuento,\r\n                                horaproduccion,\r\n                                idproductocompuesto,\r\n                                productocompuestoprincipal,\r\n                                preciocatalogo,\r\n                                marcar,\r\n                                idmeseroproducto,\r\n                                prioridadproduccion,\r\n                                estatuspatin,\r\n                                idcortesia,\r\n                                numerotarjeta,\r\n                                estadomonitor,\r\n                                llavemovto,\r\n                                horameserofinalizado,\r\n                                meserofinalizado,\r\n                                sistema_envio,\r\n                                idturno_cierre,\r\n                                procesado,\r\n                                promovolumen,\r\n                                iddispositivo,\r\n                                productsyncidsr,\r\n                                subtotalsrx,\r\n                                totalsrx,\r\n                                idlistaprecio,\r\n                                tipocambio,\r\n                                idmovtobillar,\r\n                                impuestoimporte3,\r\n                                estrateca_DiscountCode,\r\n                                estrateca_DiscountID,\r\n                                estrateca_DiscountAmount)\r\n\r\n\r\n                                Values(\r\n                                '",
								this.Foliodet.ToString(),
								"',\r\n                                '",
								text8,
								"',\r\n                                '',\r\n                                '",
								text9,
								"',\r\n                                '",
								text10.ToString(),
								"',\r\n                                '",
								num3.ToString(),
								"',\r\n                                '",
								num4.ToString("N2"),
								"',\r\n                                '",
								num5.ToString("N2"),
								"',\r\n                                '0.00',\r\n                                '0.00',\r\n                                '",
								num6.ToString("N2"),
								"',\r\n                                '',\r\n                                '",
								dateTime.ToString(Tools.strFormatoFechaLargo),
								"',\r\n                                '0',\r\n                                '0',\r\n                                '',\r\n                                '",
								text3.ToString(),
								"',\r\n                                '',\r\n                                '',\r\n                                '',\r\n                                NULL,\r\n                                   '',\r\n                                '0',\r\n                                '",
								num4.ToString("N2"),
								"',\r\n                                '0',\r\n                                '",
								text4.ToString(),
								"',\r\n                                NULL,\r\n                                '0',\r\n                                '',\r\n                                '',\r\n                                '0',\r\n                                NULL,\r\n                                NULL,\r\n                                NULL,\r\n                                '1',\r\n                                '",
								text5.ToString(),
								"',\r\n                                '1',\r\n                                '0',\r\n                                '-1',\r\n                                '-1',\r\n                                '-1.00000',\r\n                                '-1.00000',\r\n                                NULL,\r\n                                NULL,\r\n                                '0',\r\n                                '0.00',\r\n                                '',\r\n                                '',\r\n                                '0.00')"
							});
							sqlQuery.execQuery(text6);
						}
					}
					finally
					{
						IEnumerator enumerator3 = default(IEnumerator);
						if (enumerator3 is IDisposable)
						{
							(enumerator3 as IDisposable).Dispose();
						}
					}
					bool flag15 = num == 100.0;
					if (flag15)
					{
						text6 = "UPDATE Chequesf set descuentoimporte='0.00' ,totalalimentos='0.00', totalalimentossindescuentos='0.00', totalsindescuento='0.00',subtotalcondescuento='0.00' , subtotal='0.00', totalbebidas='0.00' ,  totalbebidassindescuentos='0.00' , totalotrossindescuentos='0.00' , totaldescuentoalimentos= '0.00' , totaldescuentobebidas='0.00' , totaldescuentootros='0.00' , totaldescuentos='0.00' , totaldescuentoycortesia='0.00' Where folio='" + this.Foliodet + "'";
						sqlQuery.execQuery(text6);
						text6 = "SELECT Cantidad , Descuento , PreciosinImpuestos FROM Cheqdetf Where foliodet='" + this.Foliodet + "' ";
						sqlDataReader = (SqlDataReader)sqlQuery.execReader(text6);
						bool hasRows16 = sqlDataReader.HasRows;
						if (hasRows16)
						{
							while (sqlDataReader.Read())
							{
								double num29 = Conversions.ToDouble(sqlDataReader[0]);
								double num30 = Conversions.ToDouble(sqlDataReader[1]);
								double num31 = Conversions.ToDouble(sqlDataReader[2]);
								double num32 = num29 * num31 / 100.0 * num;
								text6 = string.Concat(new string[]
								{
									"UPDATE Chequesf set DescuentoImporte = DescuentoImporte + '",
									num32.ToString("N2"),
									"'  , totaldescuentoycortesia = totaldescuentoycortesia + '",
									num32.ToString("N2"),
									"' Where folio='",
									this.Foliodet,
									"'"
								});
								sqlQuery.execQuery(text6);
							}
							sqlDataReader.Close();
						}
						text6 = "select ISNULL(sum(preciosinimpuestos*cantidad),0)  from cheqdetf A \r\n                                            Inner Join Productos B on B.idproducto = a.idproducto\r\n                                            Inner join grupos C on C.idgrupo = b.idgrupo\r\n                                            Inner Join gruposiclasificacion D on D.clasificacionventa = c.clasificacion \r\n                                            WHERE\r\n                                            a.foliodet='" + this.Foliodet + "' and d.clasificacionventa=1";
						sqlDataReader = (SqlDataReader)sqlQuery.execReader(text6);
						bool hasRows17 = sqlDataReader.HasRows;
						if (hasRows17)
						{
							while (sqlDataReader.Read())
							{
								double num33 = Conversions.ToDouble(sqlDataReader[0]);
								text6 = string.Concat(new string[]
								{
									"Update Chequesf set  totalbebidassindescuentos='",
									num33.ToString("N2"),
									"' , totalsindescuento = totalsindescuento + '",
									num33.ToString("N2"),
									"' , subtotal= subtotal + '",
									num33.ToString("N2"),
									"' where folio='",
									this.Foliodet,
									"'"
								});
								sqlQuery.execQuery(text6);
							}
							sqlDataReader.Close();
						}
						text6 = "select ISNULL(sum(preciosinimpuestos*cantidad),0)   from cheqdetf A \r\n                                                        Inner Join Productos B on B.idproducto = a.idproducto\r\n                                                        Inner join grupos C on C.idgrupo = b.idgrupo\r\n                                                        Inner Join gruposiclasificacion D on D.clasificacionventa = c.clasificacion \r\n                                                        WHERE\r\n                                                        a.foliodet='" + this.Foliodet + "' and d.clasificacionventa=2";
						sqlDataReader = (SqlDataReader)sqlQuery.execReader(text6);
						bool hasRows18 = sqlDataReader.HasRows;
						if (hasRows18)
						{
							while (sqlDataReader.Read())
							{
								double num34 = Conversions.ToDouble(sqlDataReader[0]);
								text6 = string.Concat(new string[]
								{
									"Update Chequesf set  totalalimentossindescuentos='",
									num34.ToString("N2"),
									"' , totalsindescuento= totalsindescuento + '",
									num34.ToString("N2"),
									"' , subtotal= subtotal + '",
									num34.ToString("N2"),
									"' where folio='",
									this.Foliodet,
									"'"
								});
								sqlQuery.execQuery(text6);
							}
							sqlDataReader.Close();
						}
						text6 = "select ISNULL(sum(preciosinimpuestos*cantidad),0)  from cheqdetf A \r\n                                                        Inner Join Productos B on B.idproducto = a.idproducto\r\n                                                        Inner join grupos C on C.idgrupo = b.idgrupo\r\n                                                        Inner Join gruposiclasificacion D on D.clasificacionventa = c.clasificacion \r\n                                                        WHERE\r\n                                                        a.foliodet='" + this.Foliodet + "' and d.clasificacionventa=3";
						sqlDataReader = (SqlDataReader)sqlQuery.execReader(text6);
						bool hasRows19 = sqlDataReader.HasRows;
						if (hasRows19)
						{
							while (sqlDataReader.Read())
							{
								double num35 = Conversions.ToDouble(sqlDataReader[0]);
								text6 = string.Concat(new string[]
								{
									"Update Chequesf set  totalotrossindescuentos='",
									num35.ToString("N2"),
									"' ,totalsindescuento= totalsindescuento +'",
									num35.ToString("N2"),
									"' , subtotal= subtotal + '",
									num35.ToString("N2"),
									"'  where folio='",
									this.Foliodet,
									"'"
								});
								sqlQuery.execQuery(text6);
							}
						}
						sqlDataReader.Close();
					}
					bool flag16 = (num >= 0.0) & (num < 100.0);
					if (flag16)
					{
						text6 = "UPDATE Chequesf set descuentoimporte='0.00' ,totalalimentos='0.00', totalalimentossindescuentos='0.00', totalsindescuento='0.00',subtotalcondescuento='0.00' , subtotal='0.00', totalbebidas='0.00' ,  totalbebidassindescuentos='0.00' , totalotrossindescuentos='0.00' , totaldescuentoalimentos= '0.00' , totaldescuentobebidas='0.00' , totaldescuentootros='0.00' , totaldescuentos='0.00' , totaldescuentoycortesia='0.00' Where folio='" + this.Foliodet + "'";
						sqlQuery.execQuery(text6);
						text6 = "SELECT Cantidad , Descuento , PreciosinImpuestos FROM Cheqdetf Where foliodet='" + this.Foliodet + "' and descuento > 0 ";
						sqlDataReader = (SqlDataReader)sqlQuery.execReader(text6);
						bool hasRows20 = sqlDataReader.HasRows;
						if (hasRows20)
						{
							while (sqlDataReader.Read())
							{
								double num29 = Conversions.ToDouble(sqlDataReader[0]);
								double num30 = Conversions.ToDouble(sqlDataReader[1]);
								double num31 = Conversions.ToDouble(sqlDataReader[2]);
								text6 = string.Concat(new string[]
								{
									"Update Chequesf set  totaldescuentoycortesia= totaldescuentoycortesia +'",
									(num29 * num31 / 100.0 * num30).ToString("N2"),
									"'  where folio='",
									this.Foliodet,
									"'"
								});
								sqlQuery.execQuery(text6);
							}
							sqlDataReader.Close();
						}
						text6 = "select ISNULL(sum(preciosinimpuestos*cantidad),0)  from cheqdetf A \r\n                                            Inner Join Productos B on B.idproducto = a.idproducto\r\n                                            Inner join grupos C on C.idgrupo = b.idgrupo\r\n                                            Inner Join gruposiclasificacion D on D.clasificacionventa = c.clasificacion \r\n                                            WHERE\r\n                                            a.foliodet='" + this.Foliodet + "' and d.clasificacionventa=1";
						sqlDataReader = (SqlDataReader)sqlQuery.execReader(text6);
						bool hasRows21 = sqlDataReader.HasRows;
						if (hasRows21)
						{
							while (sqlDataReader.Read())
							{
								text6 = string.Concat(new string[]
								{
									"Update Chequesf set  totalbebidassindescuentos= totalbebidassindescuentos +'",
									Conversions.ToDouble(sqlDataReader[0]).ToString("N2"),
									"' where folio='",
									this.Foliodet,
									"'"
								});
								sqlQuery.execQuery(text6);
							}
							sqlDataReader.Close();
						}
						text6 = "select a.Cantidad , a.Descuento , a.PreciosinImpuestos from cheqdetf A \r\n                                            Inner Join Productos B on B.idproducto = a.idproducto\r\n                                            Inner join grupos C on C.idgrupo = b.idgrupo\r\n                                            Inner Join gruposiclasificacion D on D.clasificacionventa = c.clasificacion \r\n                                            WHERE\r\n                                            a.foliodet='" + this.Foliodet + "' and d.clasificacionventa=1";
						sqlDataReader = (SqlDataReader)sqlQuery.execReader(text6);
						bool hasRows22 = sqlDataReader.HasRows;
						if (hasRows22)
						{
							while (sqlDataReader.Read())
							{
								double num29 = Conversions.ToDouble(sqlDataReader[0]);
								double num30 = Conversions.ToDouble(sqlDataReader[1]);
								double num31 = Conversions.ToDouble(sqlDataReader[2]);
								double num36 = Conversions.ToDouble((num29 * num31 - num29 * num31 / 100.0 * num30).ToString("n2"));
								text6 = string.Concat(new string[]
								{
									"Update Chequesf set  totalbebidas= totalbebidas +'",
									num36.ToString("N2"),
									"' ,subtotal= subtotal + '",
									num36.ToString("N2"),
									"' , subtotalcondescuento = subtotalcondescuento +  '",
									num36.ToString("N2"),
									"' , TotalSinDescuento=TotalSinDescuento + '",
									num36.ToString("N2"),
									"'    where folio='",
									this.Foliodet,
									"'"
								});
								sqlQuery.execQuery(text6);
							}
							sqlDataReader.Close();
						}
						text6 = "select ISNULL(sum(preciosinimpuestos*cantidad),0)   from cheqdetf A \r\n                                                        Inner Join Productos B on B.idproducto = a.idproducto\r\n                                                        Inner join grupos C on C.idgrupo = b.idgrupo\r\n                                                        Inner Join gruposiclasificacion D on D.clasificacionventa = c.clasificacion \r\n                                                        WHERE\r\n                                                        a.foliodet='" + this.Foliodet + "' and d.clasificacionventa=2";
						sqlDataReader = (SqlDataReader)sqlQuery.execReader(text6);
						bool hasRows23 = sqlDataReader.HasRows;
						if (hasRows23)
						{
							while (sqlDataReader.Read())
							{
								text6 = string.Concat(new string[]
								{
									"Update Chequesf set  totalalimentossindescuentos= totalalimentossindescuentos+ '",
									Conversions.ToDouble(sqlDataReader[0]).ToString("N2"),
									"' where folio='",
									this.Foliodet,
									"'"
								});
								sqlQuery.execQuery(text6);
							}
							sqlDataReader.Close();
						}
						text6 = "select a.Cantidad , a.Descuento , a.PreciosinImpuestos from cheqdetf A \r\n                                            Inner Join Productos B on B.idproducto = a.idproducto\r\n                                            Inner join grupos C on C.idgrupo = b.idgrupo\r\n                                            Inner Join gruposiclasificacion D on D.clasificacionventa = c.clasificacion \r\n                                            WHERE\r\n                                            a.foliodet='" + this.Foliodet + "' and d.clasificacionventa=2";
						sqlDataReader = (SqlDataReader)sqlQuery.execReader(text6);
						bool hasRows24 = sqlDataReader.HasRows;
						if (hasRows24)
						{
							while (sqlDataReader.Read())
							{
								double num29 = Conversions.ToDouble(sqlDataReader[0]);
								double num30 = Conversions.ToDouble(sqlDataReader[1]);
								double num31 = Conversions.ToDouble(sqlDataReader[2]);
								double num37 = Conversions.ToDouble((num29 * num31 - num29 * num31 / 100.0 * num30).ToString("n2"));
								text6 = string.Concat(new string[]
								{
									"Update Chequesf set  totalalimentos= totalalimentos + '",
									num37.ToString("N2"),
									"' , subtotal= subtotal + '",
									num37.ToString("N2"),
									"' , subtotalcondescuento = subtotalcondescuento +  '",
									num37.ToString("N2"),
									"' ,  TotalSinDescuento=TotalSinDescuento + '",
									num37.ToString("N2"),
									"'  where folio='",
									this.Foliodet,
									"'"
								});
								sqlQuery.execQuery(text6);
							}
							sqlDataReader.Close();
						}
						text6 = "select ISNULL(sum(preciosinimpuestos*cantidad),0)  from cheqdetf A \r\n                                                        Inner Join Productos B on B.idproducto = a.idproducto\r\n                                                        Inner join grupos C on C.idgrupo = b.idgrupo\r\n                                                        Inner Join gruposiclasificacion D on D.clasificacionventa = c.clasificacion \r\n                                                        WHERE\r\n                                                        a.foliodet='" + this.Foliodet + "' and d.clasificacionventa=3";
						sqlDataReader = (SqlDataReader)sqlQuery.execReader(text6);
						bool hasRows25 = sqlDataReader.HasRows;
						if (hasRows25)
						{
							while (sqlDataReader.Read())
							{
								text6 = string.Concat(new string[]
								{
									"Update Chequesf set  totalotrossindescuentos='",
									Conversions.ToDouble(sqlDataReader[0]).ToString("N2"),
									"' where folio='",
									this.Foliodet,
									"'"
								});
								sqlQuery.execQuery(text6);
							}
							sqlDataReader.Close();
						}
						text6 = "select a.Cantidad , a.Descuento , a.PreciosinImpuestos from cheqdetf A \r\n                                            Inner Join Productos B on B.idproducto = a.idproducto\r\n                                            Inner join grupos C on C.idgrupo = b.idgrupo\r\n                                            Inner Join gruposiclasificacion D on D.clasificacionventa = c.clasificacion \r\n                                            WHERE\r\n                                            a.foliodet='" + this.Foliodet + "' and d.clasificacionventa=3";
						sqlDataReader = (SqlDataReader)sqlQuery.execReader(text6);
						bool hasRows26 = sqlDataReader.HasRows;
						if (hasRows26)
						{
							while (sqlDataReader.Read())
							{
								double num29 = Conversions.ToDouble(sqlDataReader[0]);
								double num30 = Conversions.ToDouble(sqlDataReader[1]);
								double num31 = Conversions.ToDouble(sqlDataReader[2]);
								double num38 = Conversions.ToDouble((num29 * num31 - num29 * num31 / 100.0 * num30).ToString("n2"));
								text6 = string.Concat(new string[]
								{
									"Update Chequesf set  totalotros= totalotros +'",
									num38.ToString("N2"),
									"' ,  subtotal= subtotal + '",
									num38.ToString("N2"),
									"' , subtotalcondescuento = subtotalcondescuento +  '",
									num38.ToString("N2"),
									"' , TotalSinDescuento=TotalSinDescuento + '",
									num38.ToString("N2"),
									"'   where folio='",
									this.Foliodet,
									"'"
								});
								sqlQuery.execQuery(text6);
							}
						}
					}
					bool flag17 = (num > 0.0) & (num < 100.0);
					if (flag17)
					{
						text6 = "Select Subtotal from Chequesf where folio='" + this.Foliodet + "'";
						sqlDataReader = (SqlDataReader)sqlQuery.execReader(text6);
						bool flag18 = sqlDataReader.Read();
						if (flag18)
						{
							double num39 = Conversions.ToDouble(sqlDataReader[0]);
							num39 = num39 / 100.0 * num;
							double num40 = Conversions.ToDouble(sqlDataReader[0]);
							text6 = string.Concat(new string[]
							{
								"Update Chequesf set  subtotalcondescuento ='",
								(num40 - num40 / 100.0 * num).ToString("N2"),
								"' , DescuentoImporte = DescuentoImporte + '",
								num39.ToString("N2"),
								"' ,totaldescuentos = totaldescuentos + '",
								num39.ToString("N2"),
								"' , totaldescuentoycortesia = totaldescuentoycortesia + '",
								num39.ToString("N2"),
								"'  where Folio = '",
								this.Foliodet,
								"' "
							});
							sqlQuery.execQuery(text6);
						}
						sqlDataReader.Close();
						text6 = "select a.Cantidad , a.Descuento , a.PreciosinImpuestos from cheqdetf A \r\n                                            Inner Join Productos B on B.idproducto = a.idproducto\r\n                                            Inner join grupos C on C.idgrupo = b.idgrupo\r\n                                            Inner Join gruposiclasificacion D on D.clasificacionventa = c.clasificacion \r\n                                            WHERE\r\n                                            a.foliodet='" + this.Foliodet + "' and d.clasificacionventa=1";
						sqlDataReader = (SqlDataReader)sqlQuery.execReader(text6);
						bool hasRows27 = sqlDataReader.HasRows;
						if (hasRows27)
						{
							while (sqlDataReader.Read())
							{
								double num29 = Conversions.ToDouble(sqlDataReader[0]);
								double num30 = Conversions.ToDouble(sqlDataReader[1]);
								double num31 = Conversions.ToDouble(sqlDataReader[2]);
								double num41 = num29 * num31 / 100.0 * num30;
								double num36 = num29 * num31 - num29 * num31 / 100.0 * num30;
								text6 = string.Concat(new string[]
								{
									"Update Chequesf set  totaldescuentobebidas= totaldescuentobebidas +'",
									Conversions.ToDouble((num36 - num36 / 100.0 * num).ToString("n2")).ToString("N2"),
									"' where folio='",
									this.Foliodet,
									"'"
								});
								sqlQuery.execQuery(text6);
							}
						}
						text6 = "select a.Cantidad , a.Descuento , a.PreciosinImpuestos from cheqdetf A \r\n                                            Inner Join Productos B on B.idproducto = a.idproducto\r\n                                            Inner join grupos C on C.idgrupo = b.idgrupo\r\n                                            Inner Join gruposiclasificacion D on D.clasificacionventa = c.clasificacion \r\n                                            WHERE\r\n                                            a.foliodet='" + this.Foliodet + "' and d.clasificacionventa=2";
						sqlDataReader = (SqlDataReader)sqlQuery.execReader(text6);
						bool hasRows28 = sqlDataReader.HasRows;
						if (hasRows28)
						{
							while (sqlDataReader.Read())
							{
								double num29 = Conversions.ToDouble(sqlDataReader[0]);
								double num30 = Conversions.ToDouble(sqlDataReader[1]);
								double num31 = Conversions.ToDouble(sqlDataReader[2]);
								double num41 = num29 * num31 / 100.0 * num30;
								double num37 = num29 * num31 - num29 * num31 / 100.0 * num30;
								text6 = string.Concat(new string[]
								{
									"Update Chequesf set  totaldescuentoalimentos= totaldescuentoalimentos +'",
									Conversions.ToDouble((num37 - num37 / 100.0 * num).ToString("n2")).ToString("N2"),
									"'  where folio='",
									this.Foliodet,
									"'"
								});
								sqlQuery.execQuery(text6);
							}
						}
						text6 = "select a.Cantidad , a.Descuento , a.PreciosinImpuestos from cheqdetf A \r\n                                            Inner Join Productos B on B.idproducto = a.idproducto\r\n                                            Inner join grupos C on C.idgrupo = b.idgrupo\r\n                                            Inner Join gruposiclasificacion D on D.clasificacionventa = c.clasificacion \r\n                                            WHERE\r\n                                            a.foliodet='" + this.Foliodet + "' and d.clasificacionventa=3";
						sqlDataReader = (SqlDataReader)sqlQuery.execReader(text6);
						bool hasRows29 = sqlDataReader.HasRows;
						if (hasRows29)
						{
							while (sqlDataReader.Read())
							{
								double num29 = Conversions.ToDouble(sqlDataReader[0]);
								double num30 = Conversions.ToDouble(sqlDataReader[1]);
								double num31 = Conversions.ToDouble(sqlDataReader[2]);
								double num41 = num29 * num31 / 100.0 * num30;
								double num38 = num29 * num31 - num29 * num31 / 100.0 * num30;
								text6 = string.Concat(new string[]
								{
									"Update Chequesf set  totaldescuentootros= totaldescuentootros +'",
									Conversions.ToDouble((num38 - num38 / 100.0 * num).ToString("n2")).ToString("N2"),
									"' where folio='",
									this.Foliodet,
									"'"
								});
								sqlQuery.execQuery(text6);
							}
						}
					}
					text6 = "select ISNULL(sum(preciosinimpuestos*cantidad/100 *impuesto1),0) from cheqdetf where foliodet = '" + this.Foliodet + "'";
					sqlDataReader = (SqlDataReader)sqlQuery.execReader(text6);
					bool flag19 = sqlDataReader.Read();
					if (flag19)
					{
						double num20 = Conversions.ToDouble(sqlDataReader[0]);
						num20 -= num20 / 100.0 * num;
					}
					text6 = "select ISNULL(sum(precio*cantidad-(preciosinimpuestos*cantidad/100*impuesto1)),0) from cheqdetf where foliodet = '" + this.Foliodet + "'";
					sqlDataReader = (SqlDataReader)sqlQuery.execReader(text6);
					bool flag20 = sqlDataReader.Read();
					if (flag20)
					{
						double num21 = Conversions.ToDouble(sqlDataReader[0]);
						num21 -= num21 / 100.0 * num;
					}
					double num42 = Conversions.ToDouble(this.txtTotal.Text);
					text6 = string.Concat(new string[]
					{
						"Update chequesf Set total = '",
						num42.ToString("N2"),
						"'  , totalconpropina = '",
						num42.ToString("N2"),
						"' , TotalConCargo='",
						num42.ToString("N2"),
						"' ,  TotalConPropinaCargo='",
						num42.ToString("N2"),
						"'    where folio = '",
						this.Foliodet,
						"'"
					});
					sqlQuery.execQuery(text6);
					string text14 = Conversions.ToDate(this.dateFechaIni.Text + " " + this.dateHoraIni.Text).ToString(Tools.strFormatoFechaLargo);
					string text15 = Conversions.ToDate(this.dateFechaFin.Text + " " + this.dateHoraFin.Text).ToString(Tools.strFormatoFechaLargo);
					List<string> list2 = new List<string>();
					text6 = "select distinct (idturno) from Chequesf  where folio ='" + this.Foliodet + "' and cierre is not  null";
					sqlDataReader = (SqlDataReader)sqlQuery.execReader(text6);
					bool hasRows30 = sqlDataReader.HasRows;
					if (hasRows30)
					{
						while (sqlDataReader.Read())
						{
							list2.Add(Conversions.ToString(sqlDataReader[0]));
						}
						sqlDataReader.Close();
					}
					try
					{
						foreach (string text16 in list2)
						{
							text6 = "Select ISNULL(sum(propina),0) from Chequesf Where idturno = '" + text16 + "' And  propinafoliomovtocaja <> '0'";
							sqlDataReader = (SqlDataReader)sqlQuery.execReader(text6);
							sqlDataReader.Read();
							double num43 = Conversions.ToDouble(sqlDataReader[0]);
							sqlDataReader.Close();
							text6 = string.Concat(new string[]
							{
								"Select \r\n                            ISNULL(sum(efectivo),0),\r\n                            ISNULL(sum(tarjeta),0),\r\n                            ISNULL(sum(vales),0),\r\n                            ISNULL(sum(otros),0)\r\n                            from chequesf WHERE idempresa='",
								Tools.id_Empresa,
								"' and  idturno = '",
								text16,
								"'"
							});
							sqlDataReader = (SqlDataReader)sqlQuery.execReader(text6);
							sqlDataReader.Read();
							double num44 = Conversions.ToDouble(Operators.SubtractObject(sqlDataReader[0], num43));
							double num45 = Conversions.ToDouble(sqlDataReader[1]);
							double num46 = Conversions.ToDouble(sqlDataReader[2]);
							double num47 = Conversions.ToDouble(sqlDataReader[3]);
							double num48 = num44;
							text6 = string.Concat(new string[]
							{
								"Update turnosf Set efectivo='",
								num48.ToString("N2"),
								"',tarjeta='",
								num45.ToString("N2"),
								"',vales='",
								num46.ToString("N2"),
								"', credito='",
								num47.ToString("N2"),
								"' Where idturno = '",
								text16,
								"'"
							});
							sqlQuery.execQuery(text6);
							this.MostrarReporteDetalleTickets();
						}
					}
					finally
					{
						List<string>.Enumerator enumerator4 = default(List<string>.Enumerator);
						((IDisposable)enumerator4).Dispose();
					}
				}
			}
		}

		// Token: 0x06000160 RID: 352 RVA: 0x0001DE0C File Offset: 0x0001C20C
		private void txtDescuento_TextChanged(object sender, EventArgs e)
		{
			bool flag = Operators.CompareString(this.txtDescuento.Text, "", false) == 0;
			if (flag)
			{
				this.txtDescuento.Text = "0.00";
			}
			bool flag2 = Operators.CompareString(this.txtDescuento.Text, "", false) != 0;
			if (flag2)
			{
				double num = Conversions.ToDouble(this.txtDescuento.Text);
				try
				{
					foreach (object obj in ((IEnumerable)this.dgvNotas.Rows))
					{
						DataGridViewRow dataGridViewRow = (DataGridViewRow)obj;
						double num2 = default(double);
						num2 = Conversions.ToDouble(Operators.AddObject(num2, dataGridViewRow.Cells["Importe"].Value));
						double num3 = Conversions.ToDouble(dataGridViewRow.Cells["Impuesto"].Value);
						double num4 = default(double);
						num4 = Conversions.ToDouble(Operators.AddObject(num4, dataGridViewRow.Cells["Importe Sin Impuestos"].Value));
						double num5 = num2 - num2 / 100.0 * num;
						double num6 = num4 - num4 / 100.0 * num;
						this.txtTotal.Text = Math.Round(num5).ToString("N2");
						this.txtSubtotal.Text = num6.ToString("N2");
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
				bool flag3 = this.dgvNotas.Rows.Count == 0;
				if (flag3)
				{
					this.txtTotal.Text = "0.00";
					this.txtSubtotal.Text = "0.00";
				}
			}
		}

		// Token: 0x06000161 RID: 353 RVA: 0x00002A47 File Offset: 0x00000E47
		private void Button1_Click(object sender, EventArgs e)
		{
			this.MostrarReporteDetalleTickets();
			this.MostrarFormasDePago();
		}

		// Token: 0x06000162 RID: 354 RVA: 0x0001DFF0 File Offset: 0x0001C3F0
		private void dgvNotas_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
		{
			bool flag = Operators.CompareString(this.dgvNotas.Columns[e.ColumnIndex].Name, "Cantidad", false) == 0;
			if (flag)
			{
				bool flag2 = string.IsNullOrEmpty(e.FormattedValue.ToString());
				if (flag2)
				{
					Interaction.MsgBox("La cantidad no puede quedar vacia!", MsgBoxStyle.OkOnly, null);
					e.Cancel = true;
					return;
				}
				e.Cancel = false;
			}
			bool flag3 = Operators.CompareString(this.dgvNotas.Columns[e.ColumnIndex].Name, "Desc. %", false) == 0;
			if (flag3)
			{
				bool flag4 = string.IsNullOrEmpty(e.FormattedValue.ToString());
				if (flag4)
				{
					Interaction.MsgBox("El descuento no puede quedar vacio!", MsgBoxStyle.OkOnly, null);
					e.Cancel = true;
					return;
				}
				e.Cancel = false;
			}
			bool flag5 = Operators.CompareString(this.dgvNotas.Columns[e.ColumnIndex].Name, "Precio", false) == 0;
			if (flag5)
			{
				bool flag6 = string.IsNullOrEmpty(e.FormattedValue.ToString());
				if (flag6)
				{
					Interaction.MsgBox("El precio no puede quedar vacio!", MsgBoxStyle.OkOnly, null);
					e.Cancel = true;
					return;
				}
				e.Cancel = false;
			}
			bool flag7 = e.ColumnIndex == 2;
			if (flag7)
			{
				bool flag8 = !Versioned.IsNumeric(e.FormattedValue.ToString());
				if (flag8)
				{
					MessageBox.Show("La cantidad debe ser un número.");
					this.dgvNotas.Rows[e.RowIndex].Cells[e.ColumnIndex].Value = 1;
					e.Cancel = true;
					return;
				}
				e.Cancel = false;
			}
			bool flag9 = e.ColumnIndex == 2;
			if (flag9)
			{
				bool flag10 = Operators.ConditionalCompareObjectLessEqual(e.FormattedValue, 0, false);
				if (flag10)
				{
					Interaction.MsgBox("Valor invalido columna : Cantidad - Ingresa un valor igual o  mayor a 1!", MsgBoxStyle.OkOnly, null);
					e.Cancel = true;
					return;
				}
			}
			bool flag11 = e.ColumnIndex == 5;
			if (flag11)
			{
				bool flag12 = !Versioned.IsNumeric(e.FormattedValue.ToString());
				if (flag12)
				{
					MessageBox.Show("El descuento (%) debe ser un número.");
					this.dgvNotas.Rows[e.RowIndex].Cells[e.ColumnIndex].Value = 1;
					e.Cancel = true;
					return;
				}
				e.Cancel = false;
			}
			bool flag13 = e.ColumnIndex == 5;
			if (flag13)
			{
				bool flag14 = Operators.ConditionalCompareObjectLess(e.FormattedValue, 0, false);
				if (flag14)
				{
					Interaction.MsgBox("Valor invalido columna : Desc %. - Ingresa un valor igual o  mayor a 0!", MsgBoxStyle.OkOnly, null);
					e.Cancel = true;
					return;
				}
			}
			bool flag15 = e.ColumnIndex == 7;
			if (flag15)
			{
				bool flag16 = !Versioned.IsNumeric(e.FormattedValue.ToString());
				if (flag16)
				{
					MessageBox.Show("El precio debe ser un número.");
					this.dgvNotas.Rows[e.RowIndex].Cells[e.ColumnIndex].Value = 1;
					e.Cancel = true;
					return;
				}
				e.Cancel = false;
			}
			bool flag17 = e.ColumnIndex == 7;
			if (flag17)
			{
				bool flag18 = Operators.ConditionalCompareObjectLess(e.FormattedValue, 0, false);
				if (flag18)
				{
					Interaction.MsgBox("Valor invalido columna : Precio - Ingresa un valor igual o  mayor a 0!", MsgBoxStyle.OkOnly, null);
					e.Cancel = true;
				}
			}
		}

		// Token: 0x06000163 RID: 355 RVA: 0x000020A9 File Offset: 0x000004A9
		private void dgvNotas_CellMouseMove(object sender, DataGridViewCellMouseEventArgs e)
		{
		}

		// Token: 0x06000164 RID: 356 RVA: 0x000020A9 File Offset: 0x000004A9
		private void dgvNotas_CellMouseLeave(object sender, DataGridViewCellEventArgs e)
		{
		}

		// Token: 0x06000165 RID: 357 RVA: 0x000020A9 File Offset: 0x000004A9
		private void dgvNotas_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
		{
		}

		// Token: 0x06000166 RID: 358 RVA: 0x0001E378 File Offset: 0x0001C778
		private void dgvNotas_CellEndEdit(object sender, DataGridViewCellEventArgs e)
		{
			double num = 0.0;
			double num2 = 0.0;
			double num3 = 0.0;
			double num4 = 0.0;
			double num5 = 0.0;
			double num6 = Conversions.ToDouble(this.txtDescuento.Text);
			try
			{
				bool flag = this.dgvNotas[2, e.RowIndex].Value != null;
				if (flag)
				{
					num = Conversions.ToDouble(this.dgvNotas[2, e.RowIndex].Value);
				}
			}
			catch (Exception ex)
			{
				return;
			}
			try
			{
				bool flag2 = this.dgvNotas[7, e.RowIndex].Value != null;
				if (flag2)
				{
					num2 = Conversions.ToDouble(this.dgvNotas[7, e.RowIndex].Value);
				}
			}
			catch (Exception ex2)
			{
				return;
			}
			try
			{
				bool flag3 = this.dgvNotas[5, e.RowIndex].Value != null;
				if (flag3)
				{
					num3 = Conversions.ToDouble(this.dgvNotas[5, e.RowIndex].Value);
				}
			}
			catch (Exception ex3)
			{
				return;
			}
			try
			{
				bool flag4 = this.dgvNotas[6, e.RowIndex].Value != null;
				if (flag4)
				{
					num4 = Conversions.ToDouble(this.dgvNotas[6, e.RowIndex].Value);
				}
			}
			catch (Exception ex4)
			{
				return;
			}
			try
			{
				bool flag5 = this.dgvNotas[9, e.RowIndex].Value != null;
				if (flag5)
				{
					num5 = Conversions.ToDouble(this.dgvNotas[9, e.RowIndex].Value);
				}
			}
			catch (Exception ex5)
			{
				return;
			}
			double num7 = Conversions.ToDouble(("1." + num4.ToString()) ?? "");
			double num8 = num2 / num7;
			this.dgvNotas[9, e.RowIndex].Value = num8.ToString("N2");
			try
			{
				bool flag6 = this.dgvNotas[9, e.RowIndex].Value != null;
				if (flag6)
				{
					num5 = Conversions.ToDouble(this.dgvNotas[9, e.RowIndex].Value);
				}
			}
			catch (Exception ex6)
			{
				return;
			}
			double num9 = num * num2 - num * num2 / 100.0 * num3;
			double num10 = num * num5 - num * num5 / 100.0 * num3;
			double num11 = Conversions.ToDouble(Math.Round(num9).ToString("N2"));
			double num12 = Conversions.ToDouble(num10.ToString("N2"));
			this.dgvNotas[8, e.RowIndex].Value = num11.ToString("N2");
			this.dgvNotas[10, e.RowIndex].Value = num12.ToString("N2");
			try
			{
				foreach (object obj in ((IEnumerable)this.dgvNotas.Rows))
				{
					DataGridViewRow dataGridViewRow = (DataGridViewRow)obj;
					double num13 = default(double);
					num13 = Conversions.ToDouble(Operators.AddObject(num13, dataGridViewRow.Cells["Importe"].Value));
					double num14 = Conversions.ToDouble(dataGridViewRow.Cells["Impuesto"].Value);
					double num15 = default(double);
					num15 = Conversions.ToDouble(Operators.AddObject(num15, dataGridViewRow.Cells["Importe Sin Impuestos"].Value));
					double num16 = num13 - num13 / 100.0 * num6;
					double num17 = num15 - num15 / 100.0 * num6;
					this.txtTotal.Text = Math.Round(num16).ToString("N2");
					this.txtSubtotal.Text = num17.ToString("N2");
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
			bool flag7 = this.dgvNotas.Rows.Count == 0;
			if (flag7)
			{
				this.txtTotal.Text = "0.00";
				this.txtSubtotal.Text = "0.00";
			}
		}

		// Token: 0x06000167 RID: 359 RVA: 0x000020A9 File Offset: 0x000004A9
		private void dgwProductos_CellContentClick(object sender, DataGridViewCellEventArgs e)
		{
		}

		// Token: 0x0400009A RID: 154
		private string Foliodet;
	}
}





