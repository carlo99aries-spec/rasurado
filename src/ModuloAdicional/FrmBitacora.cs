using System;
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
	// Token: 0x02000012 RID: 18
	[DesignerGenerated]
	public partial class FrmBitacora : Form
	{
		// Token: 0x0600023A RID: 570 RVA: 0x000030A5 File Offset: 0x000014A5
		public FrmBitacora()
		{
			base.Load += this.FrmBitacora_Load;
			this.InitializeComponent();
			Theme.Apply(this);
		}

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x0600023D RID: 573 RVA: 0x000030C5 File Offset: 0x000014C5
		// (set) Token: 0x0600023E RID: 574 RVA: 0x000030CF File Offset: 0x000014CF
		private Panel _Panel1;
		internal virtual Panel Panel1
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x0600023F RID: 575 RVA: 0x000030D8 File Offset: 0x000014D8
		// (set) Token: 0x06000240 RID: 576 RVA: 0x000030E2 File Offset: 0x000014E2
		private Label _Label1;
		internal virtual Label Label1
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x06000241 RID: 577 RVA: 0x000030EB File Offset: 0x000014EB
		// (set) Token: 0x06000242 RID: 578 RVA: 0x0002A2E8 File Offset: 0x000286E8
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

		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x06000243 RID: 579 RVA: 0x000030F5 File Offset: 0x000014F5
		// (set) Token: 0x06000244 RID: 580 RVA: 0x0002A32C File Offset: 0x0002872C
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

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x06000245 RID: 581 RVA: 0x000030FF File Offset: 0x000014FF
		// (set) Token: 0x06000246 RID: 582 RVA: 0x00003109 File Offset: 0x00001509
		private Panel _Panelvercortes;
		internal virtual Panel Panelvercortes
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x06000247 RID: 583 RVA: 0x00003112 File Offset: 0x00001512
		// (set) Token: 0x06000248 RID: 584 RVA: 0x0000311C File Offset: 0x0000151C
		private Label _lblfacturapubnew;
		internal virtual Label lblfacturapubnew
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x06000249 RID: 585 RVA: 0x00003125 File Offset: 0x00001525
		// (set) Token: 0x0600024A RID: 586 RVA: 0x0000312F File Offset: 0x0000152F
		private Label _lblventasinfacturarnew;
		internal virtual Label lblventasinfacturarnew
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x0600024B RID: 587 RVA: 0x00003138 File Offset: 0x00001538
		// (set) Token: 0x0600024C RID: 588 RVA: 0x00003142 File Offset: 0x00001542
		private Label _lblventafacturanew;
		internal virtual Label lblventafacturanew
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000DE RID: 222
		// (get) Token: 0x0600024D RID: 589 RVA: 0x0000314B File Offset: 0x0000154B
		// (set) Token: 0x0600024E RID: 590 RVA: 0x00003155 File Offset: 0x00001555
		private Label _lblfacturapub;
		internal virtual Label lblfacturapub
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000DF RID: 223
		// (get) Token: 0x0600024F RID: 591 RVA: 0x0000315E File Offset: 0x0000155E
		// (set) Token: 0x06000250 RID: 592 RVA: 0x00003168 File Offset: 0x00001568
		private Label _lblventasinfacturarcorte;
		internal virtual Label lblventasinfacturarcorte
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x06000251 RID: 593 RVA: 0x00003171 File Offset: 0x00001571
		// (set) Token: 0x06000252 RID: 594 RVA: 0x0000317B File Offset: 0x0000157B
		private Label _lblventaFacturada;
		internal virtual Label lblventaFacturada
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x06000253 RID: 595 RVA: 0x00003184 File Offset: 0x00001584
		// (set) Token: 0x06000254 RID: 596 RVA: 0x0000318E File Offset: 0x0000158E
		private Label _Label60;
		internal virtual Label Label60
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x06000255 RID: 597 RVA: 0x00003197 File Offset: 0x00001597
		// (set) Token: 0x06000256 RID: 598 RVA: 0x000031A1 File Offset: 0x000015A1
		private Label _Label61;
		internal virtual Label Label61
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x06000257 RID: 599 RVA: 0x000031AA File Offset: 0x000015AA
		// (set) Token: 0x06000258 RID: 600 RVA: 0x000031B4 File Offset: 0x000015B4
		private Label _Label62;
		internal virtual Label Label62
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x06000259 RID: 601 RVA: 0x000031BD File Offset: 0x000015BD
		// (set) Token: 0x0600025A RID: 602 RVA: 0x000031C7 File Offset: 0x000015C7
		private Label _Label59;
		internal virtual Label Label59
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x0600025B RID: 603 RVA: 0x000031D0 File Offset: 0x000015D0
		// (set) Token: 0x0600025C RID: 604 RVA: 0x000031DA File Offset: 0x000015DA
		private Label _Label58;
		internal virtual Label Label58
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x0600025D RID: 605 RVA: 0x000031E3 File Offset: 0x000015E3
		// (set) Token: 0x0600025E RID: 606 RVA: 0x000031ED File Offset: 0x000015ED
		private Label _Label57;
		internal virtual Label Label57
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x0600025F RID: 607 RVA: 0x000031F6 File Offset: 0x000015F6
		// (set) Token: 0x06000260 RID: 608 RVA: 0x00003200 File Offset: 0x00001600
		private Label _Label53;
		internal virtual Label Label53
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x06000261 RID: 609 RVA: 0x00003209 File Offset: 0x00001609
		// (set) Token: 0x06000262 RID: 610 RVA: 0x00003213 File Offset: 0x00001613
		private Label _Label56;
		internal virtual Label Label56
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x06000263 RID: 611 RVA: 0x0000321C File Offset: 0x0000161C
		// (set) Token: 0x06000264 RID: 612 RVA: 0x00003226 File Offset: 0x00001626
		private Label _Label40;
		internal virtual Label Label40
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000EA RID: 234
		// (get) Token: 0x06000265 RID: 613 RVA: 0x0000322F File Offset: 0x0000162F
		// (set) Token: 0x06000266 RID: 614 RVA: 0x00003239 File Offset: 0x00001639
		private Label _Label51;
		internal virtual Label Label51
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x06000267 RID: 615 RVA: 0x00003242 File Offset: 0x00001642
		// (set) Token: 0x06000268 RID: 616 RVA: 0x0000324C File Offset: 0x0000164C
		private Label _Label52;
		internal virtual Label Label52
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x06000269 RID: 617 RVA: 0x00003255 File Offset: 0x00001655
		// (set) Token: 0x0600026A RID: 618 RVA: 0x0000325F File Offset: 0x0000165F
		private Label _lblEfectivonuevocorte;
		internal virtual Label lblEfectivonuevocorte
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x0600026B RID: 619 RVA: 0x00003268 File Offset: 0x00001668
		// (set) Token: 0x0600026C RID: 620 RVA: 0x00003272 File Offset: 0x00001672
		private Label _lblsaldofinarlcortenuevo;
		internal virtual Label lblsaldofinarlcortenuevo
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x0600026D RID: 621 RVA: 0x0000327B File Offset: 0x0000167B
		// (set) Token: 0x0600026E RID: 622 RVA: 0x00003285 File Offset: 0x00001685
		private Label _lblpropinascortenuevo;
		internal virtual Label lblpropinascortenuevo
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x0600026F RID: 623 RVA: 0x0000328E File Offset: 0x0000168E
		// (set) Token: 0x06000270 RID: 624 RVA: 0x00003298 File Offset: 0x00001698
		private Label _lblcortenuevoretiros;
		internal virtual Label lblcortenuevoretiros
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x06000271 RID: 625 RVA: 0x000032A1 File Offset: 0x000016A1
		// (set) Token: 0x06000272 RID: 626 RVA: 0x000032AB File Offset: 0x000016AB
		private Label _lblcortenuevodepositos;
		internal virtual Label lblcortenuevodepositos
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x06000273 RID: 627 RVA: 0x000032B4 File Offset: 0x000016B4
		// (set) Token: 0x06000274 RID: 628 RVA: 0x000032BE File Offset: 0x000016BE
		private Label _lblcortenuevotros;
		internal virtual Label lblcortenuevotros
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x06000275 RID: 629 RVA: 0x000032C7 File Offset: 0x000016C7
		// (set) Token: 0x06000276 RID: 630 RVA: 0x000032D1 File Offset: 0x000016D1
		private Label _lblcortenuevovales;
		internal virtual Label lblcortenuevovales
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x06000277 RID: 631 RVA: 0x000032DA File Offset: 0x000016DA
		// (set) Token: 0x06000278 RID: 632 RVA: 0x000032E4 File Offset: 0x000016E4
		private Label _lblcortetarjetanuevo;
		internal virtual Label lblcortetarjetanuevo
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x06000279 RID: 633 RVA: 0x000032ED File Offset: 0x000016ED
		// (set) Token: 0x0600027A RID: 634 RVA: 0x0002A370 File Offset: 0x00028770
		private PictureBox _PictureBox3;
		internal virtual PictureBox PictureBox3
		{
			[CompilerGenerated]
			get
			{
				return this._PictureBox3;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.PictureBox3_Click);
				PictureBox pictureBox = this._PictureBox3;
				if (pictureBox != null)
				{
					pictureBox.Click -= eventHandler;
				}
				this._PictureBox3 = value;
				pictureBox = this._PictureBox3;
				if (pictureBox != null)
				{
					pictureBox.Click += eventHandler;
				}
			}
		}

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x0600027B RID: 635 RVA: 0x000032F7 File Offset: 0x000016F7
		// (set) Token: 0x0600027C RID: 636 RVA: 0x00003301 File Offset: 0x00001701
		private Label _lblcorteefectivonuevo;
		internal virtual Label lblcorteefectivonuevo
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x0600027D RID: 637 RVA: 0x0000330A File Offset: 0x0000170A
		// (set) Token: 0x0600027E RID: 638 RVA: 0x00003314 File Offset: 0x00001714
		private Label _lblfondoinicialnuevo;
		internal virtual Label lblfondoinicialnuevo
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x0600027F RID: 639 RVA: 0x0000331D File Offset: 0x0000171D
		// (set) Token: 0x06000280 RID: 640 RVA: 0x00003327 File Offset: 0x00001727
		private Label _lblcortefondoinicialanterior;
		internal virtual Label lblcortefondoinicialanterior
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x06000281 RID: 641 RVA: 0x00003330 File Offset: 0x00001730
		// (set) Token: 0x06000282 RID: 642 RVA: 0x0000333A File Offset: 0x0000173A
		private Label _Label41;
		internal virtual Label Label41
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x06000283 RID: 643 RVA: 0x00003343 File Offset: 0x00001743
		// (set) Token: 0x06000284 RID: 644 RVA: 0x0000334D File Offset: 0x0000174D
		private Label _Label42;
		internal virtual Label Label42
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000FA RID: 250
		// (get) Token: 0x06000285 RID: 645 RVA: 0x00003356 File Offset: 0x00001756
		// (set) Token: 0x06000286 RID: 646 RVA: 0x00003360 File Offset: 0x00001760
		private Label _Label43;
		internal virtual Label Label43
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x06000287 RID: 647 RVA: 0x00003369 File Offset: 0x00001769
		// (set) Token: 0x06000288 RID: 648 RVA: 0x00003373 File Offset: 0x00001773
		private Label _Label44;
		internal virtual Label Label44
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x06000289 RID: 649 RVA: 0x0000337C File Offset: 0x0000177C
		// (set) Token: 0x0600028A RID: 650 RVA: 0x00003386 File Offset: 0x00001786
		private Label _Label45;
		internal virtual Label Label45
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x0600028B RID: 651 RVA: 0x0000338F File Offset: 0x0000178F
		// (set) Token: 0x0600028C RID: 652 RVA: 0x00003399 File Offset: 0x00001799
		private Label _Label46;
		internal virtual Label Label46
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000FE RID: 254
		// (get) Token: 0x0600028D RID: 653 RVA: 0x000033A2 File Offset: 0x000017A2
		// (set) Token: 0x0600028E RID: 654 RVA: 0x000033AC File Offset: 0x000017AC
		private Label _Label47;
		internal virtual Label Label47
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x170000FF RID: 255
		// (get) Token: 0x0600028F RID: 655 RVA: 0x000033B5 File Offset: 0x000017B5
		// (set) Token: 0x06000290 RID: 656 RVA: 0x000033BF File Offset: 0x000017BF
		private Label _Label48;
		internal virtual Label Label48
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x06000291 RID: 657 RVA: 0x000033C8 File Offset: 0x000017C8
		// (set) Token: 0x06000292 RID: 658 RVA: 0x000033D2 File Offset: 0x000017D2
		private Label _Label49;
		internal virtual Label Label49
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x06000293 RID: 659 RVA: 0x000033DB File Offset: 0x000017DB
		// (set) Token: 0x06000294 RID: 660 RVA: 0x000033E5 File Offset: 0x000017E5
		private Label _Label39;
		internal virtual Label Label39
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x06000295 RID: 661 RVA: 0x000033EE File Offset: 0x000017EE
		// (set) Token: 0x06000296 RID: 662 RVA: 0x000033F8 File Offset: 0x000017F8
		private Label _lblcorteanteriorefectivofinal;
		internal virtual Label lblcorteanteriorefectivofinal
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000103 RID: 259
		// (get) Token: 0x06000297 RID: 663 RVA: 0x00003401 File Offset: 0x00001801
		// (set) Token: 0x06000298 RID: 664 RVA: 0x0000340B File Offset: 0x0000180B
		private Label _lblcorteanteriorsaldo;
		internal virtual Label lblcorteanteriorsaldo
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000104 RID: 260
		// (get) Token: 0x06000299 RID: 665 RVA: 0x00003414 File Offset: 0x00001814
		// (set) Token: 0x0600029A RID: 666 RVA: 0x0000341E File Offset: 0x0000181E
		private Label _lblcorteanteriorpropinas;
		internal virtual Label lblcorteanteriorpropinas
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000105 RID: 261
		// (get) Token: 0x0600029B RID: 667 RVA: 0x00003427 File Offset: 0x00001827
		// (set) Token: 0x0600029C RID: 668 RVA: 0x00003431 File Offset: 0x00001831
		private Label _lblcorteanteriorretirosefectivo;
		internal virtual Label lblcorteanteriorretirosefectivo
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000106 RID: 262
		// (get) Token: 0x0600029D RID: 669 RVA: 0x0000343A File Offset: 0x0000183A
		// (set) Token: 0x0600029E RID: 670 RVA: 0x00003444 File Offset: 0x00001844
		private Label _lblcorteanteriordepositosenefectivo;
		internal virtual Label lblcorteanteriordepositosenefectivo
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x0600029F RID: 671 RVA: 0x0000344D File Offset: 0x0000184D
		// (set) Token: 0x060002A0 RID: 672 RVA: 0x00003457 File Offset: 0x00001857
		private Label _lblcorteanteriorotros;
		internal virtual Label lblcorteanteriorotros
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000108 RID: 264
		// (get) Token: 0x060002A1 RID: 673 RVA: 0x00003460 File Offset: 0x00001860
		// (set) Token: 0x060002A2 RID: 674 RVA: 0x0000346A File Offset: 0x0000186A
		private Label _lblcorteanteriorvales;
		internal virtual Label lblcorteanteriorvales
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000109 RID: 265
		// (get) Token: 0x060002A3 RID: 675 RVA: 0x00003473 File Offset: 0x00001873
		// (set) Token: 0x060002A4 RID: 676 RVA: 0x0000347D File Offset: 0x0000187D
		private Label _lblcorteefectivoanterior;
		internal virtual Label lblcorteefectivoanterior
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x060002A5 RID: 677 RVA: 0x00003486 File Offset: 0x00001886
		// (set) Token: 0x060002A6 RID: 678 RVA: 0x00003490 File Offset: 0x00001890
		private Label _lblcortetarjetaanterior;
		internal virtual Label lblcortetarjetaanterior
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x060002A7 RID: 679 RVA: 0x00003499 File Offset: 0x00001899
		// (set) Token: 0x060002A8 RID: 680 RVA: 0x000034A3 File Offset: 0x000018A3
		private Label _Label38;
		internal virtual Label Label38
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x060002A9 RID: 681 RVA: 0x000034AC File Offset: 0x000018AC
		// (set) Token: 0x060002AA RID: 682 RVA: 0x000034B6 File Offset: 0x000018B6
		private Label _Label37;
		internal virtual Label Label37
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700010D RID: 269
		// (get) Token: 0x060002AB RID: 683 RVA: 0x000034BF File Offset: 0x000018BF
		// (set) Token: 0x060002AC RID: 684 RVA: 0x000034C9 File Offset: 0x000018C9
		private Label _Label36;
		internal virtual Label Label36
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x060002AD RID: 685 RVA: 0x000034D2 File Offset: 0x000018D2
		// (set) Token: 0x060002AE RID: 686 RVA: 0x000034DC File Offset: 0x000018DC
		private Label _Label35;
		internal virtual Label Label35
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x060002AF RID: 687 RVA: 0x000034E5 File Offset: 0x000018E5
		// (set) Token: 0x060002B0 RID: 688 RVA: 0x000034EF File Offset: 0x000018EF
		private Label _Label34;
		internal virtual Label Label34
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x060002B1 RID: 689 RVA: 0x000034F8 File Offset: 0x000018F8
		// (set) Token: 0x060002B2 RID: 690 RVA: 0x00003502 File Offset: 0x00001902
		private Label _Label33;
		internal virtual Label Label33
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x060002B3 RID: 691 RVA: 0x0000350B File Offset: 0x0000190B
		// (set) Token: 0x060002B4 RID: 692 RVA: 0x00003515 File Offset: 0x00001915
		private Label _Label32;
		internal virtual Label Label32
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x060002B5 RID: 693 RVA: 0x0000351E File Offset: 0x0000191E
		// (set) Token: 0x060002B6 RID: 694 RVA: 0x00003528 File Offset: 0x00001928
		private Label _Label31;
		internal virtual Label Label31
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x060002B7 RID: 695 RVA: 0x00003531 File Offset: 0x00001931
		// (set) Token: 0x060002B8 RID: 696 RVA: 0x0000353B File Offset: 0x0000193B
		private Label _Label30;
		internal virtual Label Label30
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x060002B9 RID: 697 RVA: 0x00003544 File Offset: 0x00001944
		// (set) Token: 0x060002BA RID: 698 RVA: 0x0000354E File Offset: 0x0000194E
		private Label _Label29;
		internal virtual Label Label29
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000115 RID: 277
		// (get) Token: 0x060002BB RID: 699 RVA: 0x00003557 File Offset: 0x00001957
		// (set) Token: 0x060002BC RID: 700 RVA: 0x00003561 File Offset: 0x00001961
		private Label _Label28;
		internal virtual Label Label28
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000116 RID: 278
		// (get) Token: 0x060002BD RID: 701 RVA: 0x0000356A File Offset: 0x0000196A
		// (set) Token: 0x060002BE RID: 702 RVA: 0x00003574 File Offset: 0x00001974
		private Panel _Panel2;
		internal virtual Panel Panel2
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000117 RID: 279
		// (get) Token: 0x060002BF RID: 703 RVA: 0x0000357D File Offset: 0x0000197D
		// (set) Token: 0x060002C0 RID: 704 RVA: 0x00003587 File Offset: 0x00001987
		private Panel _Panel3;
		internal virtual Panel Panel3
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000118 RID: 280
		// (get) Token: 0x060002C1 RID: 705 RVA: 0x00003590 File Offset: 0x00001990
		// (set) Token: 0x060002C2 RID: 706 RVA: 0x0000359A File Offset: 0x0000199A
		private Panel _Panel6;
		internal virtual Panel Panel6
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000119 RID: 281
		// (get) Token: 0x060002C3 RID: 707 RVA: 0x000035A3 File Offset: 0x000019A3
		// (set) Token: 0x060002C4 RID: 708 RVA: 0x000035AD File Offset: 0x000019AD
		private Label _lblPorcentajePublico;
		internal virtual Label lblPorcentajePublico
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700011A RID: 282
		// (get) Token: 0x060002C5 RID: 709 RVA: 0x000035B6 File Offset: 0x000019B6
		// (set) Token: 0x060002C6 RID: 710 RVA: 0x000035C0 File Offset: 0x000019C0
		private Label _lblDiferenciaPublico;
		internal virtual Label lblDiferenciaPublico
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700011B RID: 283
		// (get) Token: 0x060002C7 RID: 711 RVA: 0x000035C9 File Offset: 0x000019C9
		// (set) Token: 0x060002C8 RID: 712 RVA: 0x000035D3 File Offset: 0x000019D3
		private PictureBox _PictureBox17;
		internal virtual PictureBox PictureBox17
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700011C RID: 284
		// (get) Token: 0x060002C9 RID: 713 RVA: 0x000035DC File Offset: 0x000019DC
		// (set) Token: 0x060002CA RID: 714 RVA: 0x000035E6 File Offset: 0x000019E6
		private Label _lblPorcentajeSinFacturada;
		internal virtual Label lblPorcentajeSinFacturada
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700011D RID: 285
		// (get) Token: 0x060002CB RID: 715 RVA: 0x000035EF File Offset: 0x000019EF
		// (set) Token: 0x060002CC RID: 716 RVA: 0x000035F9 File Offset: 0x000019F9
		private Label _lblDiferenciaSinFacturada;
		internal virtual Label lblDiferenciaSinFacturada
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700011E RID: 286
		// (get) Token: 0x060002CD RID: 717 RVA: 0x00003602 File Offset: 0x00001A02
		// (set) Token: 0x060002CE RID: 718 RVA: 0x0000360C File Offset: 0x00001A0C
		private PictureBox _PictureBox16;
		internal virtual PictureBox PictureBox16
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700011F RID: 287
		// (get) Token: 0x060002CF RID: 719 RVA: 0x00003615 File Offset: 0x00001A15
		// (set) Token: 0x060002D0 RID: 720 RVA: 0x0000361F File Offset: 0x00001A1F
		private Label _lblPorcentajeVentaFacturada;
		internal virtual Label lblPorcentajeVentaFacturada
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x060002D1 RID: 721 RVA: 0x00003628 File Offset: 0x00001A28
		// (set) Token: 0x060002D2 RID: 722 RVA: 0x00003632 File Offset: 0x00001A32
		private Label _lblDiferenciaVentaFacturada;
		internal virtual Label lblDiferenciaVentaFacturada
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x060002D3 RID: 723 RVA: 0x0000363B File Offset: 0x00001A3B
		// (set) Token: 0x060002D4 RID: 724 RVA: 0x00003645 File Offset: 0x00001A45
		private PictureBox _PictureBox15;
		internal virtual PictureBox PictureBox15
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x060002D5 RID: 725 RVA: 0x0000364E File Offset: 0x00001A4E
		// (set) Token: 0x060002D6 RID: 726 RVA: 0x00003658 File Offset: 0x00001A58
		private Label _lblPorcentajeEFEDeposito;
		internal virtual Label lblPorcentajeEFEDeposito
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000123 RID: 291
		// (get) Token: 0x060002D7 RID: 727 RVA: 0x00003661 File Offset: 0x00001A61
		// (set) Token: 0x060002D8 RID: 728 RVA: 0x0000366B File Offset: 0x00001A6B
		private Label _lblDiferenciaEFEDeposito;
		internal virtual Label lblDiferenciaEFEDeposito
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x060002D9 RID: 729 RVA: 0x00003674 File Offset: 0x00001A74
		// (set) Token: 0x060002DA RID: 730 RVA: 0x0000367E File Offset: 0x00001A7E
		private PictureBox _PictureBox14;
		internal virtual PictureBox PictureBox14
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x060002DB RID: 731 RVA: 0x00003687 File Offset: 0x00001A87
		// (set) Token: 0x060002DC RID: 732 RVA: 0x00003691 File Offset: 0x00001A91
		private Label _lblPorcentajeSaldoFInal;
		internal virtual Label lblPorcentajeSaldoFInal
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000126 RID: 294
		// (get) Token: 0x060002DD RID: 733 RVA: 0x0000369A File Offset: 0x00001A9A
		// (set) Token: 0x060002DE RID: 734 RVA: 0x000036A4 File Offset: 0x00001AA4
		private Label _lblDiferenciaSaldoFInal;
		internal virtual Label lblDiferenciaSaldoFInal
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000127 RID: 295
		// (get) Token: 0x060002DF RID: 735 RVA: 0x000036AD File Offset: 0x00001AAD
		// (set) Token: 0x060002E0 RID: 736 RVA: 0x000036B7 File Offset: 0x00001AB7
		private PictureBox _PictureBox13;
		internal virtual PictureBox PictureBox13
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x060002E1 RID: 737 RVA: 0x000036C0 File Offset: 0x00001AC0
		// (set) Token: 0x060002E2 RID: 738 RVA: 0x000036CA File Offset: 0x00001ACA
		private Label _lblPorcentajePropinas;
		internal virtual Label lblPorcentajePropinas
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x060002E3 RID: 739 RVA: 0x000036D3 File Offset: 0x00001AD3
		// (set) Token: 0x060002E4 RID: 740 RVA: 0x000036DD File Offset: 0x00001ADD
		private Label _lblDiferenciaPropinas;
		internal virtual Label lblDiferenciaPropinas
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x060002E5 RID: 741 RVA: 0x000036E6 File Offset: 0x00001AE6
		// (set) Token: 0x060002E6 RID: 742 RVA: 0x000036F0 File Offset: 0x00001AF0
		private PictureBox _PictureBox12;
		internal virtual PictureBox PictureBox12
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x060002E7 RID: 743 RVA: 0x000036F9 File Offset: 0x00001AF9
		// (set) Token: 0x060002E8 RID: 744 RVA: 0x00003703 File Offset: 0x00001B03
		private Label _lblPorcentajeRetiros;
		internal virtual Label lblPorcentajeRetiros
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700012C RID: 300
		// (get) Token: 0x060002E9 RID: 745 RVA: 0x0000370C File Offset: 0x00001B0C
		// (set) Token: 0x060002EA RID: 746 RVA: 0x00003716 File Offset: 0x00001B16
		private Label _lblDiferenciaRetiros;
		internal virtual Label lblDiferenciaRetiros
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700012D RID: 301
		// (get) Token: 0x060002EB RID: 747 RVA: 0x0000371F File Offset: 0x00001B1F
		// (set) Token: 0x060002EC RID: 748 RVA: 0x00003729 File Offset: 0x00001B29
		private PictureBox _PictureBox11;
		internal virtual PictureBox PictureBox11
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700012E RID: 302
		// (get) Token: 0x060002ED RID: 749 RVA: 0x00003732 File Offset: 0x00001B32
		// (set) Token: 0x060002EE RID: 750 RVA: 0x0000373C File Offset: 0x00001B3C
		private Label _lblPorcentajeDepositos;
		internal virtual Label lblPorcentajeDepositos
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x060002EF RID: 751 RVA: 0x00003745 File Offset: 0x00001B45
		// (set) Token: 0x060002F0 RID: 752 RVA: 0x0000374F File Offset: 0x00001B4F
		private Label _lblDiferenciaDepositos;
		internal virtual Label lblDiferenciaDepositos
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x060002F1 RID: 753 RVA: 0x00003758 File Offset: 0x00001B58
		// (set) Token: 0x060002F2 RID: 754 RVA: 0x00003762 File Offset: 0x00001B62
		private PictureBox _PictureBox10;
		internal virtual PictureBox PictureBox10
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000131 RID: 305
		// (get) Token: 0x060002F3 RID: 755 RVA: 0x0000376B File Offset: 0x00001B6B
		// (set) Token: 0x060002F4 RID: 756 RVA: 0x00003775 File Offset: 0x00001B75
		private Label _lblPorcentajeOtros;
		internal virtual Label lblPorcentajeOtros
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000132 RID: 306
		// (get) Token: 0x060002F5 RID: 757 RVA: 0x0000377E File Offset: 0x00001B7E
		// (set) Token: 0x060002F6 RID: 758 RVA: 0x00003788 File Offset: 0x00001B88
		private Label _lblDiferenciaOtros;
		internal virtual Label lblDiferenciaOtros
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000133 RID: 307
		// (get) Token: 0x060002F7 RID: 759 RVA: 0x00003791 File Offset: 0x00001B91
		// (set) Token: 0x060002F8 RID: 760 RVA: 0x0000379B File Offset: 0x00001B9B
		private PictureBox _PictureBox9;
		internal virtual PictureBox PictureBox9
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000134 RID: 308
		// (get) Token: 0x060002F9 RID: 761 RVA: 0x000037A4 File Offset: 0x00001BA4
		// (set) Token: 0x060002FA RID: 762 RVA: 0x000037AE File Offset: 0x00001BAE
		private Label _lblPorcentajeVales;
		internal virtual Label lblPorcentajeVales
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000135 RID: 309
		// (get) Token: 0x060002FB RID: 763 RVA: 0x000037B7 File Offset: 0x00001BB7
		// (set) Token: 0x060002FC RID: 764 RVA: 0x000037C1 File Offset: 0x00001BC1
		private Label _lblDiferenciaVales;
		internal virtual Label lblDiferenciaVales
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x060002FD RID: 765 RVA: 0x000037CA File Offset: 0x00001BCA
		// (set) Token: 0x060002FE RID: 766 RVA: 0x000037D4 File Offset: 0x00001BD4
		private PictureBox _PictureBox8;
		internal virtual PictureBox PictureBox8
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000137 RID: 311
		// (get) Token: 0x060002FF RID: 767 RVA: 0x000037DD File Offset: 0x00001BDD
		// (set) Token: 0x06000300 RID: 768 RVA: 0x000037E7 File Offset: 0x00001BE7
		private Label _lblPorcentajeTarjeta;
		internal virtual Label lblPorcentajeTarjeta
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000138 RID: 312
		// (get) Token: 0x06000301 RID: 769 RVA: 0x000037F0 File Offset: 0x00001BF0
		// (set) Token: 0x06000302 RID: 770 RVA: 0x000037FA File Offset: 0x00001BFA
		private Label _lblDiferenciaTarjeta;
		internal virtual Label lblDiferenciaTarjeta
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000139 RID: 313
		// (get) Token: 0x06000303 RID: 771 RVA: 0x00003803 File Offset: 0x00001C03
		// (set) Token: 0x06000304 RID: 772 RVA: 0x0000380D File Offset: 0x00001C0D
		private PictureBox _PictureBox7;
		internal virtual PictureBox PictureBox7
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700013A RID: 314
		// (get) Token: 0x06000305 RID: 773 RVA: 0x00003816 File Offset: 0x00001C16
		// (set) Token: 0x06000306 RID: 774 RVA: 0x00003820 File Offset: 0x00001C20
		private Label _lblPorcentajeEfectivo;
		internal virtual Label lblPorcentajeEfectivo
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700013B RID: 315
		// (get) Token: 0x06000307 RID: 775 RVA: 0x00003829 File Offset: 0x00001C29
		// (set) Token: 0x06000308 RID: 776 RVA: 0x00003833 File Offset: 0x00001C33
		private Label _lblDiferenciaEfectivo;
		internal virtual Label lblDiferenciaEfectivo
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700013C RID: 316
		// (get) Token: 0x06000309 RID: 777 RVA: 0x0000383C File Offset: 0x00001C3C
		// (set) Token: 0x0600030A RID: 778 RVA: 0x00003846 File Offset: 0x00001C46
		private PictureBox _PictureBox4;
		internal virtual PictureBox PictureBox4
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700013D RID: 317
		// (get) Token: 0x0600030B RID: 779 RVA: 0x0000384F File Offset: 0x00001C4F
		// (set) Token: 0x0600030C RID: 780 RVA: 0x00003859 File Offset: 0x00001C59
		private PictureBox _PictureBox2;
		internal virtual PictureBox PictureBox2
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700013E RID: 318
		// (get) Token: 0x0600030D RID: 781 RVA: 0x00003862 File Offset: 0x00001C62
		// (set) Token: 0x0600030E RID: 782 RVA: 0x0000386C File Offset: 0x00001C6C
		private Label _lblFondoPorcentaje;
		internal virtual Label lblFondoPorcentaje
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700013F RID: 319
		// (get) Token: 0x0600030F RID: 783 RVA: 0x00003875 File Offset: 0x00001C75
		// (set) Token: 0x06000310 RID: 784 RVA: 0x0000387F File Offset: 0x00001C7F
		private Label _lblFondoInicialDiferencia;
		internal virtual Label lblFondoInicialDiferencia
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000140 RID: 320
		// (get) Token: 0x06000311 RID: 785 RVA: 0x00003888 File Offset: 0x00001C88
		// (set) Token: 0x06000312 RID: 786 RVA: 0x00003892 File Offset: 0x00001C92
		private Panel _Panel7;
		internal virtual Panel Panel7
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000141 RID: 321
		// (get) Token: 0x06000313 RID: 787 RVA: 0x0000389B File Offset: 0x00001C9B
		// (set) Token: 0x06000314 RID: 788 RVA: 0x000038A5 File Offset: 0x00001CA5
		private Label _Label63;
		internal virtual Label Label63
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000142 RID: 322
		// (get) Token: 0x06000315 RID: 789 RVA: 0x000038AE File Offset: 0x00001CAE
		// (set) Token: 0x06000316 RID: 790 RVA: 0x000038B8 File Offset: 0x00001CB8
		private Label _Label77;
		internal virtual Label Label77
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000143 RID: 323
		// (get) Token: 0x06000317 RID: 791 RVA: 0x000038C1 File Offset: 0x00001CC1
		// (set) Token: 0x06000318 RID: 792 RVA: 0x000038CB File Offset: 0x00001CCB
		private Label _Label78;
		internal virtual Label Label78
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x06000319 RID: 793 RVA: 0x000038D4 File Offset: 0x00001CD4
		private void FrmBitacora_Load(object sender, EventArgs e)
		{
			this.Panelvercortes.Visible = false;
			this.iniciaGridFolio();
			this.MostarReporte();
		}

		// Token: 0x0600031A RID: 794 RVA: 0x0002A3B4 File Offset: 0x000287B4
		private void iniciaGridFolio()
		{
			DataGridViewButtonColumn dataGridViewButtonColumn = new DataGridViewButtonColumn();
			this.dgvNotas.Rows.Clear();
			this.dgvNotas.ColumnCount = 23;
			this.dgvNotas.Columns[0].Name = "Fecha Aplicacion";
			this.dgvNotas.Columns[0].Visible = true;
			this.dgvNotas.Columns[0].Width = 140;
			this.dgvNotas.Columns[1].Name = "Periodo Inicial";
			this.dgvNotas.Columns[1].Width = 140;
			this.dgvNotas.Columns[2].Name = "Periodo Final ";
			this.dgvNotas.Columns[2].Width = 140;
			this.dgvNotas.Columns[3].Name = "Cuentas Total";
			this.dgvNotas.Columns[3].Width = 80;
			this.dgvNotas.Columns[4].Name = "Cuentas Modificadas";
			this.dgvNotas.Columns[4].Width = 80;
			this.dgvNotas.Columns[5].Name = "Venta Anterior";
			this.dgvNotas.Columns[5].Width = 80;
			this.dgvNotas.Columns[6].Name = "Venta Nueva";
			this.dgvNotas.Columns[6].Width = 80;
			this.dgvNotas.Columns[7].Name = "Efectivo Anterior";
			this.dgvNotas.Columns[7].Width = 80;
			this.dgvNotas.Columns[8].Name = "Efectivo Nuevo";
			this.dgvNotas.Columns[8].Width = 80;
			this.dgvNotas.Columns[9].Name = "Tarjeta Anterior";
			this.dgvNotas.Columns[9].Width = 80;
			this.dgvNotas.Columns[10].Name = "Tarjeta Nuevo";
			this.dgvNotas.Columns[10].Width = 80;
			this.dgvNotas.Columns[11].Name = "Vales Anterior";
			this.dgvNotas.Columns[11].Width = 80;
			this.dgvNotas.Columns[12].Name = "Vales Nuevo";
			this.dgvNotas.Columns[12].Width = 80;
			this.dgvNotas.Columns[13].Name = "Otros Anterior";
			this.dgvNotas.Columns[13].Width = 80;
			this.dgvNotas.Columns[14].Name = "Otros Nuevo";
			this.dgvNotas.Columns[14].Width = 80;
			this.dgvNotas.Columns[15].Name = "Propinas Anterior";
			this.dgvNotas.Columns[15].Width = 80;
			this.dgvNotas.Columns[16].Name = "Propinas Nuevo";
			this.dgvNotas.Columns[16].Width = 80;
			this.dgvNotas.Columns[17].Name = "Descuento %";
			this.dgvNotas.Columns[17].Width = 80;
			this.dgvNotas.Columns[18].Name = "Tipo";
			this.dgvNotas.Columns[18].Width = 150;
			this.dgvNotas.Columns[19].Name = "Base de Datos";
			this.dgvNotas.Columns[19].Width = 80;
			this.dgvNotas.Columns[20].Name = "Empresa";
			this.dgvNotas.Columns[20].Width = 80;
			this.dgvNotas.Columns[21].Name = "Usuario";
			this.dgvNotas.Columns[21].Width = 80;
			this.dgvNotas.Columns[22].Name = "CodigoUnico";
			this.dgvNotas.Columns[22].Width = 80;
			this.dgvNotas.Columns[22].Visible = false;
			dataGridViewButtonColumn.Width = 60;
			dataGridViewButtonColumn.Name = "Ver Corte";
			this.dgvNotas.Columns.Add(dataGridViewButtonColumn);
			this.DoubleBufferedASD(this.dgvNotas, true);
		}

		// Token: 0x0600031B RID: 795 RVA: 0x00010F50 File Offset: 0x0000F350
		public void DoubleBufferedASD(DataGridView dgv, bool setting)
		{
			Type type = dgv.GetType();
			PropertyInfo property = type.GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic);
			property.SetValue(dgv, setting, null);
		}

		// Token: 0x0600031C RID: 796 RVA: 0x0002A938 File Offset: 0x00028D38
		private void PictureBox1_Click(object sender, EventArgs e)
		{
			MyProject.Forms.main.btnEliminarProductos.BackColor = SystemColors.ActiveCaption;
			MyProject.Forms.main.btnEliminacionMasiva.BackColor = SystemColors.ActiveCaption;
			MyProject.Forms.main.BtnModificar1Ticket.BackColor = SystemColors.ActiveCaption;
			MyProject.Forms.main.BtnModificarTurnos.BackColor = SystemColors.ActiveCaption;
			MyProject.Forms.main.BtnReportes.BackColor = SystemColors.ActiveCaption;
			MyProject.Forms.main.btnPanico.BackColor = SystemColors.ActiveCaption;
			MyProject.Forms.main.BtnBitacora.BackColor = SystemColors.ActiveCaption;
			MyProject.Forms.main.btnConfiguracion.BackColor = SystemColors.ActiveCaption;
			MyProject.Forms.main.BtnRespaldar.BackColor = SystemColors.ActiveCaption;
			base.Close();
		}

		// Token: 0x0600031D RID: 797 RVA: 0x0002AA38 File Offset: 0x00028E38
		public void MostarReporte()
		{
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			string text = "";
			string text2 = "select a , b , c ,d ,e ,f ,g ,h ,i ,j ,k ,l ,m ,n ,o ,p ,q , r , s , t , u , w , x   from I order by id desc";
			SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text2);
			sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text2);
			this.iniciaGridFolio();
			bool hasRows = sqlDataReader.HasRows;
			if (hasRows)
			{
				while (sqlDataReader.Read())
				{
					DateTime dateTime = Conversions.ToDate(sqlDataReader[0]);
					DateTime dateTime2 = Conversions.ToDate(sqlDataReader[1]);
					DateTime dateTime3 = Conversions.ToDate(sqlDataReader[2]);
					string text3 = Conversions.ToString(sqlDataReader[3]);
					string text4 = Conversions.ToString(sqlDataReader[4]);
					string text5 = Conversions.ToString(sqlDataReader[5]);
					string text6 = Conversions.ToString(sqlDataReader[6]);
					string text7 = Conversions.ToString(sqlDataReader[7]);
					string text8 = Conversions.ToString(sqlDataReader[8]);
					string text9 = Conversions.ToString(sqlDataReader[9]);
					string text10 = Conversions.ToString(sqlDataReader[10]);
					bool flag = Operators.CompareString(Tools.Desencriptar(sqlDataReader[11].ToString().Trim()), "1", false) == 0;
					if (flag)
					{
						text = "REAL";
					}
					bool flag2 = Operators.CompareString(Tools.Desencriptar(sqlDataReader[11].ToString().Trim()), "0", false) == 0;
					if (flag2)
					{
						text = "FISCAL";
					}
					string text11 = Conversions.ToString(sqlDataReader[12]);
					string text12 = Conversions.ToString(sqlDataReader[13]);
					string text13 = Conversions.ToString(sqlDataReader[14]);
					string text14 = Conversions.ToString(sqlDataReader[15]);
					string text15 = Conversions.ToString(sqlDataReader[16]);
					string text16 = Conversions.ToString(sqlDataReader[17]);
					string text17 = Conversions.ToString(sqlDataReader[18]);
					string text18 = Conversions.ToString(sqlDataReader[19]);
					string text19 = Conversions.ToString(sqlDataReader[20]);
					string text20 = Conversions.ToString(sqlDataReader[21]);
					string text21 = Conversions.ToString(sqlDataReader[22]);
					this.dgvNotas.Rows.Add(new object[]
					{
						dateTime.ToString("dd-MM-yyyy hh:mm:ss tt"),
						dateTime2.ToString("dd-MM-yyyy hh:mm:ss tt"),
						dateTime3.ToString("dd-MM-yyyy hh:mm:ss tt"),
						Tools.Desencriptar(text3.ToString().Trim()),
						Tools.Desencriptar(text4.ToString().Trim()),
						Tools.Desencriptar(text5.ToString().Trim()),
						Tools.Desencriptar(text6.ToString().Trim()),
						Tools.Desencriptar(text7.ToString().Trim()),
						Tools.Desencriptar(text8.ToString().Trim()),
						Tools.Desencriptar(text12.ToString().Trim()),
						Tools.Desencriptar(text13.ToString().Trim()),
						Tools.Desencriptar(text14.ToString().Trim()),
						Tools.Desencriptar(text15.ToString().Trim()),
						Tools.Desencriptar(text16.ToString().Trim()),
						Tools.Desencriptar(text17.ToString().Trim()),
						Tools.Desencriptar(text18.ToString().Trim()),
						Tools.Desencriptar(text19.ToString().Trim()),
						Tools.Desencriptar(text9.ToString().Trim()),
						Tools.Desencriptar(text10.ToString().Trim()),
						text.ToString().Trim(),
						Tools.Desencriptar(text11.ToString().Trim()),
						Tools.Desencriptar(text20.ToString().Trim()),
						Tools.Desencriptar(text21.ToString().Trim())
					});
				}
			}
			sqlDataReader.Close();
		}

		// Token: 0x0600031E RID: 798 RVA: 0x0002AE38 File Offset: 0x00029238
		private void dgvNotas_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			int rowIndex = e.RowIndex;
			bool flag = e.RowIndex >= 0 && e.ColumnIndex == 23;
			if (flag)
			{
				string text = Conversions.ToString(this.dgvNotas.Rows[rowIndex].Cells["CodigoUnico"].Value);
				string text2 = "SELECT b,c,d,e,f,g,h,i,j,k,l,m,n,o,p,q,r,s,t,u,v,w,x,y,z,aa from M where a='" + Tools.Encriptar(text.ToString().Trim()) + "'";
				SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text2);
				bool hasRows = sqlDataReader.HasRows;
				if (hasRows)
				{
					this.Panelvercortes.Visible = true;
					while (sqlDataReader.Read())
					{
						string text3 = Conversions.ToString(sqlDataReader[0]);
						string text4 = Conversions.ToString(sqlDataReader[1]);
						string text5 = Conversions.ToString(sqlDataReader[2]);
						string text6 = Conversions.ToString(sqlDataReader[3]);
						string text7 = Conversions.ToString(sqlDataReader[4]);
						string text8 = Conversions.ToString(sqlDataReader[5]);
						string text9 = Conversions.ToString(sqlDataReader[6]);
						string text10 = Conversions.ToString(sqlDataReader[7]);
						string text11 = Conversions.ToString(sqlDataReader[8]);
						string text12 = Conversions.ToString(sqlDataReader[9]);
						string text13 = Conversions.ToString(sqlDataReader[10]);
						string text14 = Conversions.ToString(sqlDataReader[11]);
						string text15 = Conversions.ToString(sqlDataReader[12]);
						string text16 = Conversions.ToString(sqlDataReader[13]);
						string text17 = Conversions.ToString(sqlDataReader[14]);
						string text18 = Conversions.ToString(sqlDataReader[15]);
						string text19 = Conversions.ToString(sqlDataReader[16]);
						string text20 = Conversions.ToString(sqlDataReader[17]);
						string text21 = Conversions.ToString(sqlDataReader[18]);
						string text22 = Conversions.ToString(sqlDataReader[19]);
						string text23 = Conversions.ToString(sqlDataReader[20]);
						string text24 = Conversions.ToString(sqlDataReader[21]);
						string text25 = Conversions.ToString(sqlDataReader[22]);
						string text26 = Conversions.ToString(sqlDataReader[23]);
						string text27 = Conversions.ToString(sqlDataReader[24]);
						string text28 = Conversions.ToString(sqlDataReader[25]);
						this.lblcortefondoinicialanterior.Text = Tools.Desencriptar(text3.ToString()).Trim();
						this.lblcorteefectivoanterior.Text = Tools.Desencriptar(text4.ToString()).Trim();
						this.lblcortetarjetaanterior.Text = Tools.Desencriptar(text5.ToString()).Trim();
						this.lblcorteanteriorvales.Text = Tools.Desencriptar(text6.ToString()).Trim();
						this.lblcorteanteriorotros.Text = Tools.Desencriptar(text7.ToString()).Trim();
						this.lblcorteanteriordepositosenefectivo.Text = Tools.Desencriptar(text8.ToString()).Trim();
						this.lblcorteanteriorretirosefectivo.Text = Tools.Desencriptar(text9.ToString()).Trim();
						this.lblcorteanteriorpropinas.Text = Tools.Desencriptar(text10.ToString()).Trim();
						this.lblcorteanteriorsaldo.Text = Tools.Desencriptar(text11.ToString()).Trim();
						this.lblcorteanteriorefectivofinal.Text = Tools.Desencriptar(text12.ToString()).Trim();
						this.lblventaFacturada.Text = Tools.Desencriptar(text13.ToString()).Trim();
						this.lblventasinfacturarcorte.Text = Tools.Desencriptar(text14.ToString()).Trim();
						this.lblfacturapub.Text = Tools.Desencriptar(text15.ToString()).Trim();
						this.lblfondoinicialnuevo.Text = Tools.Desencriptar(text16.ToString()).Trim();
						this.lblcorteefectivonuevo.Text = Tools.Desencriptar(text17.ToString()).Trim();
						this.lblcortetarjetanuevo.Text = Tools.Desencriptar(text18.ToString()).Trim();
						this.lblcortenuevovales.Text = Tools.Desencriptar(text19.ToString()).Trim();
						this.lblcortenuevotros.Text = Tools.Desencriptar(text20.ToString()).Trim();
						this.lblcortenuevodepositos.Text = Tools.Desencriptar(text21.ToString()).Trim();
						this.lblcortenuevoretiros.Text = Tools.Desencriptar(text22.ToString()).Trim();
						this.lblpropinascortenuevo.Text = Tools.Desencriptar(text23.ToString()).Trim();
						this.lblsaldofinarlcortenuevo.Text = Tools.Desencriptar(text24.ToString()).Trim();
						this.lblEfectivonuevocorte.Text = Tools.Desencriptar(text25.ToString()).Trim();
						this.lblventafacturanew.Text = Tools.Desencriptar(text26.ToString()).Trim();
						this.lblventasinfacturarnew.Text = Tools.Desencriptar(text27.ToString()).Trim();
						this.lblfacturapubnew.Text = Tools.Desencriptar(text28.ToString()).Trim();
					}
					this.SacandoDiferencias();
				}
				else
				{
					this.Panelvercortes.Visible = false;
					Interaction.MsgBox("No hay registros para consultar. Intenta con otro período.", MsgBoxStyle.OkOnly, null);
				}
				sqlDataReader.Close();
			}
		}

		// Token: 0x0600031F RID: 799 RVA: 0x000038F2 File Offset: 0x00001CF2
		private void PictureBox3_Click(object sender, EventArgs e)
		{
			this.Panelvercortes.Visible = false;
		}

		// Token: 0x06000320 RID: 800 RVA: 0x0002B39C File Offset: 0x0002979C
		public void SacandoDiferencias()
		{
			double num = Conversions.ToDouble(this.lblcortefondoinicialanterior.Text);
			double num2 = Conversions.ToDouble(this.lblfondoinicialnuevo.Text);
			double num3 = num - num2;
			this.lblFondoInicialDiferencia.Text = "$ " + num3.ToString("N2");
			this.lblFondoPorcentaje.Text = "% " + (100.0 / num * num3).ToString("N2");
			bool flag = Operators.CompareString(this.lblFondoPorcentaje.Text, "% NaN", false) == 0;
			if (flag)
			{
				this.lblFondoPorcentaje.Text = "% 0.00";
			}
			double num4 = Conversions.ToDouble(this.lblcorteefectivoanterior.Text);
			double num5 = Conversions.ToDouble(this.lblcorteefectivonuevo.Text);
			double num6 = num4 - num5;
			this.lblDiferenciaEfectivo.Text = "$ " + num6.ToString("N2");
			this.lblPorcentajeEfectivo.Text = "% " + (100.0 / num4 * num6).ToString("N2");
			bool flag2 = Operators.CompareString(this.lblPorcentajeEfectivo.Text, "% NaN", false) == 0;
			if (flag2)
			{
				this.lblPorcentajeEfectivo.Text = "% 0.00";
			}
			double num7 = Conversions.ToDouble(this.lblcortetarjetaanterior.Text);
			double num8 = Conversions.ToDouble(this.lblcortetarjetanuevo.Text);
			double num9 = num7 - num8;
			this.lblDiferenciaTarjeta.Text = "$ " + num9.ToString("N2");
			this.lblPorcentajeTarjeta.Text = "% " + (100.0 / num7 * num9).ToString("N2");
			bool flag3 = Operators.CompareString(this.lblPorcentajeTarjeta.Text, "% NaN", false) == 0;
			if (flag3)
			{
				this.lblPorcentajeTarjeta.Text = "% 0.00";
			}
			double num10 = Conversions.ToDouble(this.lblcorteanteriorvales.Text);
			double num11 = Conversions.ToDouble(this.lblcortenuevovales.Text);
			double num12 = num10 - num11;
			this.lblDiferenciaVales.Text = "$ " + num12.ToString("N2");
			double num13 = 100.0 / num10 * num12;
			this.lblPorcentajeVales.Text = "% " + num13.ToString("N2");
			bool flag4 = Operators.CompareString(this.lblPorcentajeVales.Text, "% NaN", false) == 0;
			if (flag4)
			{
				this.lblPorcentajeVales.Text = "% 0.00";
			}
			double num14 = Conversions.ToDouble(this.lblcorteanteriorotros.Text);
			double num15 = Conversions.ToDouble(this.lblcortenuevotros.Text);
			double num16 = num14 - num15;
			this.lblDiferenciaOtros.Text = "$ " + num16.ToString("N2");
			double num17 = 100.0 / num14 * num16;
			this.lblPorcentajeOtros.Text = "% " + num17.ToString("N2");
			bool flag5 = Operators.CompareString(this.lblPorcentajeOtros.Text, "% NaN", false) == 0;
			if (flag5)
			{
				this.lblPorcentajeOtros.Text = "% 0.00";
			}
			double num18 = Conversions.ToDouble(this.lblcorteanteriordepositosenefectivo.Text);
			double num19 = Conversions.ToDouble(this.lblcortenuevodepositos.Text);
			double num20 = num18 - num19;
			this.lblDiferenciaDepositos.Text = "$ " + num20.ToString("N2");
			double num21 = 100.0 / num18 * num20;
			this.lblPorcentajeDepositos.Text = "% " + num21.ToString("N2");
			bool flag6 = Operators.CompareString(this.lblPorcentajeDepositos.Text, "% NaN", false) == 0;
			if (flag6)
			{
				this.lblPorcentajeDepositos.Text = "% 0.00";
			}
			double num22 = Conversions.ToDouble(this.lblcorteanteriorretirosefectivo.Text);
			double num23 = Conversions.ToDouble(this.lblcortenuevoretiros.Text);
			double num24 = num22 - num23;
			this.lblDiferenciaRetiros.Text = "$ " + num24.ToString("N2");
			double num25 = 100.0 / num22 * num24;
			this.lblPorcentajeRetiros.Text = "% " + num25.ToString("N2");
			bool flag7 = Operators.CompareString(this.lblPorcentajeRetiros.Text, "% NaN", false) == 0;
			if (flag7)
			{
				this.lblPorcentajeRetiros.Text = "% 0.00";
			}
			double num26 = Conversions.ToDouble(this.lblcorteanteriorpropinas.Text);
			double num27 = Conversions.ToDouble(this.lblpropinascortenuevo.Text);
			double num28 = num26 - num27;
			this.lblDiferenciaPropinas.Text = "$ " + num28.ToString("N2");
			double num29 = 100.0 / num26 * num28;
			this.lblPorcentajePropinas.Text = "% " + num29.ToString("N2");
			bool flag8 = Operators.CompareString(this.lblPorcentajePropinas.Text, "% NaN", false) == 0;
			if (flag8)
			{
				this.lblPorcentajePropinas.Text = "% 0.00";
			}
			double num30 = Conversions.ToDouble(this.lblcorteanteriorsaldo.Text);
			double num31 = Conversions.ToDouble(this.lblsaldofinarlcortenuevo.Text);
			double num32 = num30 - num31;
			this.lblDiferenciaSaldoFInal.Text = "$ " + num32.ToString("N2");
			double num33 = 100.0 / num30 * num32;
			this.lblPorcentajeSaldoFInal.Text = "% " + num33.ToString("N2");
			bool flag9 = Operators.CompareString(this.lblPorcentajeSaldoFInal.Text, "% NaN", false) == 0;
			if (flag9)
			{
				this.lblPorcentajeSaldoFInal.Text = "% 0.00";
			}
			double num34 = Conversions.ToDouble(this.lblcorteanteriorefectivofinal.Text);
			double num35 = Conversions.ToDouble(this.lblEfectivonuevocorte.Text);
			double num36 = num34 - num35;
			this.lblDiferenciaEFEDeposito.Text = "$ " + num36.ToString("N2");
			double num37 = 100.0 / num34 * num36;
			this.lblPorcentajeEFEDeposito.Text = "% " + num37.ToString("N2");
			bool flag10 = Operators.CompareString(this.lblPorcentajeEFEDeposito.Text, "% NaN", false) == 0;
			if (flag10)
			{
				this.lblPorcentajeEFEDeposito.Text = "% 0.00";
			}
			double num38 = Conversions.ToDouble(this.lblventaFacturada.Text);
			double num39 = Conversions.ToDouble(this.lblventafacturanew.Text);
			double num40 = num38 - num39;
			this.lblDiferenciaVentaFacturada.Text = "$ " + num40.ToString("N2");
			double num41 = 100.0 / num38 * num40;
			this.lblPorcentajeVentaFacturada.Text = "% " + num41.ToString("N2");
			bool flag11 = Operators.CompareString(this.lblPorcentajeVentaFacturada.Text, "% NaN", false) == 0;
			if (flag11)
			{
				this.lblPorcentajeVentaFacturada.Text = "% 0.00";
			}
			double num42 = Conversions.ToDouble(this.lblventasinfacturarcorte.Text);
			double num43 = Conversions.ToDouble(this.lblventasinfacturarnew.Text);
			double num44 = num42 - num43;
			this.lblDiferenciaSinFacturada.Text = "$ " + num44.ToString("N2");
			double num45 = 100.0 / num42 * num44;
			this.lblPorcentajeSinFacturada.Text = "% " + num45.ToString("N2");
			bool flag12 = Operators.CompareString(this.lblPorcentajeSinFacturada.Text, "% NaN", false) == 0;
			if (flag12)
			{
				this.lblPorcentajeSinFacturada.Text = "% 0.00";
			}
			double num46 = Conversions.ToDouble(this.lblfacturapub.Text);
			double num47 = Conversions.ToDouble(this.lblfacturapubnew.Text);
			double num48 = num46 - num47;
			this.lblDiferenciaPublico.Text = "$ " + num48.ToString("N2");
			double num49 = 100.0 / num46 * num48;
			this.lblPorcentajePublico.Text = "% " + num49.ToString("N2");
			bool flag13 = Operators.CompareString(this.lblPorcentajePublico.Text, "% NaN", false) == 0;
			if (flag13)
			{
				this.lblPorcentajePublico.Text = "% 0.00";
			}
		}
	}
}

