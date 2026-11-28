using System;
using System.ComponentModel;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using ModuloAdicional.My;
using MySqlConnector;

namespace ModuloAdicional
{
	// Token: 0x0200002B RID: 43
	[DesignerGenerated]
	public partial class main : Form
	{
		// Token: 0x0600138E RID: 5006 RVA: 0x0017E660 File Offset: 0x0017CA60
		public main()
		{
			base.Load += this.main_Load;
			base.FormClosing += this.main_FormClosing;
			base.KeyUp += this.main_KeyUp;
			this.keyPressAltF4 = false;
			this.InitializeComponent();
			this.OrdenarMenuSuperior();
			this.PanelMenuModulo.Resize += delegate { this.OrdenarMenuSuperior(); };
			this.PanelConfiguracion.Resize += delegate { this.OrdenarMenuSuperior(); };
			Theme.Apply(this);
			this.Text = "MantenimientoV" + Trial.SufijoTitulo();
			// Segundo candado del trial: aquí ya hay conexión, así que Vigente()
			// también valida contra la fecha del servidor SQL (atrasar el reloj
			// de la PC no revive el periodo de prueba).
			if (!Trial.Vigente())
			{
				base.Shown += delegate
				{
					Trial.AvisarVencido();
					Application.Exit();
				};
			}
			else
			{
				// Siembra el catálogo demo (tabla G) para que los filtros de
				// Año/Mes de todos los módulos estén disponibles durante el trial.
				Trial.AsegurarCatalogoDemo();
			}
			this.ConstruirSidebar();
		}

		private bool _sidebarBuilt;
		private System.Collections.Generic.List<System.Windows.Forms.Button> _navBtns = new System.Collections.Generic.List<System.Windows.Forms.Button>();
		private System.Collections.Generic.HashSet<System.Windows.Forms.Button> _navDanger = new System.Collections.Generic.HashSet<System.Windows.Forms.Button>();

		private void MarcarActivo(System.Windows.Forms.Button activo)
		{
			try
			{
				foreach (System.Windows.Forms.Button b in this._navBtns)
				{
					bool dang = this._navDanger.Contains(b);
					b.BackColor = (b == activo) ? Theme.AcentoSoft : Theme.Panel;
					b.ForeColor = dang ? Theme.Peligro : Theme.Texto;
				}
			}
			catch { }
		}

		private void ConstruirSidebar()
		{
			try
			{
				// Marcar al INICIO: cualquier Resize durante la construcción dispara OrdenarMenuSuperior,
				// que debe salir temprano para no re-colorear ni re-dimensionar los botones.
				this._sidebarBuilt = true;
				System.Windows.Forms.Panel side = new System.Windows.Forms.Panel();
				side.Dock = System.Windows.Forms.DockStyle.Left;
				side.Width = 256;
				side.BackColor = Theme.Panel;

				System.Windows.Forms.Panel header = new System.Windows.Forms.Panel();
				header.Dock = System.Windows.Forms.DockStyle.Top; header.Height = 66; header.BackColor = Theme.Panel;
				System.Windows.Forms.Label logo = new System.Windows.Forms.Label();
				logo.Text = "M"; logo.Size = new System.Drawing.Size(38, 38); logo.Location = new System.Drawing.Point(16, 15);
				logo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
				logo.Font = new System.Drawing.Font(Theme.Fuente, 15f, System.Drawing.FontStyle.Bold);
				logo.ForeColor = System.Drawing.Color.White; logo.BackColor = Theme.Acento;
				System.Windows.Forms.Label nom = new System.Windows.Forms.Label();
				nom.Text = "MantenimientoV"; nom.AutoSize = true; nom.Location = new System.Drawing.Point(64, 17);
				nom.Font = new System.Drawing.Font(Theme.Fuente, 12f, System.Drawing.FontStyle.Bold);
				nom.ForeColor = Theme.Texto; nom.BackColor = System.Drawing.Color.Transparent;
				System.Windows.Forms.Label sub = new System.Windows.Forms.Label();
				sub.Text = "SoftRestaurant 12"; sub.AutoSize = true; sub.Location = new System.Drawing.Point(65, 39);
				sub.Font = new System.Drawing.Font(Theme.Fuente, 8.25f); sub.ForeColor = Theme.Muted; sub.BackColor = System.Drawing.Color.Transparent;
				header.Controls.Add(logo); header.Controls.Add(nom); header.Controls.Add(sub);

				System.Windows.Forms.FlowLayoutPanel flow = new System.Windows.Forms.FlowLayoutPanel();
				flow.Dock = System.Windows.Forms.DockStyle.Fill; flow.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
				flow.WrapContents = false; flow.AutoScroll = true; flow.BackColor = Theme.Panel;
				flow.Padding = new System.Windows.Forms.Padding(10, 4, 10, 12);

				System.Action<string> grupo = delegate(string txt)
				{
					System.Windows.Forms.Label l = new System.Windows.Forms.Label();
					l.Text = txt.ToUpperInvariant(); l.AutoSize = false; l.Width = 230; l.Height = 26;
					l.TextAlign = System.Drawing.ContentAlignment.BottomLeft; l.Padding = new System.Windows.Forms.Padding(8, 0, 0, 4);
					l.Font = new System.Drawing.Font(Theme.Fuente, 8f, System.Drawing.FontStyle.Bold);
					l.ForeColor = Theme.Muted; l.BackColor = System.Drawing.Color.Transparent;
					l.Margin = new System.Windows.Forms.Padding(0, 8, 0, 2);
					flow.Controls.Add(l);
				};
				System.Action<System.Windows.Forms.Button, bool> nav = delegate(System.Windows.Forms.Button b, bool peligro)
				{
					if (b == null) { return; }
					string t = (b.Text ?? "").Replace("\r", " ").Replace("\n", " ").Trim();
					while (t.Contains("  ")) { t = t.Replace("  ", " "); }
					b.Text = t;
					b.Dock = System.Windows.Forms.DockStyle.None;
					b.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Top;
					b.AutoSize = false; b.AutoEllipsis = false; b.Width = 230; b.Height = 42; b.Margin = new System.Windows.Forms.Padding(0, 1, 0, 1);
					b.FlatStyle = System.Windows.Forms.FlatStyle.Flat; b.FlatAppearance.BorderSize = 0;
					b.Cursor = System.Windows.Forms.Cursors.Hand;
					b.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
					b.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
					b.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
					b.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
					b.Font = new System.Drawing.Font(Theme.Fuente, 10f, peligro ? System.Drawing.FontStyle.Bold : System.Drawing.FontStyle.Regular);
					b.UseVisualStyleBackColor = false; b.BackColor = Theme.Panel;
					b.ForeColor = peligro ? Theme.Peligro : Theme.Texto;
					b.FlatAppearance.MouseOverBackColor = Theme.Panel3;
					b.Visible = true;
					this._navBtns.Add(b);
					if (peligro) { this._navDanger.Add(b); }
					b.Click += delegate { this.MarcarActivo(b); };
					flow.Controls.Add(b);
				};

				grupo("Operación");
				nav(this.BtnModificar1Ticket, false);
				nav(this.BtnModificarTurnos, false);
				nav(this.btnEliminacionMasiva, true);
				nav(this.btnEliminarProductos, true);
				nav(this.btnRemplazarProductos, false);
				nav(this.btnEliminaYRemplaza, false);
				nav(this.btnReImprimirTickets, false);
				nav(this.BtnReportes, false);
				nav(this.BtnBitacora, false);
				nav(this.btnPanico, true);
				grupo("Configuración");
				nav(this.btnEmpresa, false);
				nav(this.Parametros, false);
				nav(this.btnTablas, false);
				nav(this.btnUsuariosyPerfiles, false);
				nav(this.btnEmail, false);
				nav(this.BtnAutoFactura, false);
				nav(this.BtnLicencia, false);
				nav(this.BtnRespaldar, false);
				grupo("Sesión");
				nav(this.btnSalir, true);

				side.Controls.Add(flow);
				side.Controls.Add(header);
				this.Controls.Add(side);
				side.BringToFront();

				// Separador acoplado entre la barra lateral y el contenido. A diferencia
				// de Padding (que los formularios incrustados ignoran), un panel Dock=Left
				// SÍ reserva espacio, así el contenido nunca queda pegado ni debajo del menú.
				System.Windows.Forms.Panel gutter = new System.Windows.Forms.Panel();
				gutter.Dock = System.Windows.Forms.DockStyle.Left;
				gutter.Width = 16;
				gutter.BackColor = Theme.Fondo;
				this.Controls.Add(gutter);
				gutter.BringToFront();

				// CRÍTICO: el dock se calcula del fondo del z-order hacia el frente.
				// El contenedor Dock=Fill debe quedar AL FRENTE para acoplarse al
				// final y ocupar solo el espacio restante a la derecha de la barra;
				// si no, se acomoda desde x=0 y la barra tapa el inicio del módulo.
				this.PanelContenedorForms.BringToFront();

				this.PanelMenuModulo.Visible = false;
				this.PanelConfiguracion.Visible = false;
				try { this.mainMenu.Visible = false; } catch { }
			}
			catch { }
		}

		internal static void Trace(string s)
		{
			try { System.IO.File.AppendAllText(System.IO.Path.Combine(Application.StartupPath, "trace.log"), DateTime.Now.ToString("HH:mm:ss.fff") + " " + s + Environment.NewLine); } catch { }
		}
		private static string ConnValue(string cs, string[] keys)
		{
			if (string.IsNullOrEmpty(cs)) { return ""; }
			cs = System.Text.RegularExpressions.Regex.Replace(cs, @"\s*=\s*", "=");
			foreach (string k in keys)
			{
				int i = cs.IndexOf(k, StringComparison.OrdinalIgnoreCase);
				if (i >= 0)
				{
					int s = i + k.Length;
					int e = cs.IndexOf(';', s);
					if (e < 0) { e = cs.Length; }
					return cs.Substring(s, e - s).Trim();
				}
			}
			return "";
		}
		private void OrdenarMenuSuperior()
		{
			if (this._sidebarBuilt) { return; }
			Control[] fila1 = new Control[] { this.BtnModificar1Ticket, this.btnEliminacionMasiva, this.btnEliminarProductos, this.btnRemplazarProductos, this.btnEliminaYRemplaza, this.BtnModificarTurnos, this.btnReImprimirTickets, this.BtnReportes, this.btnPanico, this.BtnBitacora, this.btnConfiguracion, this.BtnRespaldar, this.btnSalir };
			int ancho1 = Math.Max(70, (this.PanelMenuModulo.ClientSize.Width - 4) / fila1.Length);
			int x = 2;
			foreach (Control c in fila1)
			{
				c.Size = new Size(ancho1, 48);
				c.Location = new Point(x, 2);
				c.Anchor = AnchorStyles.Top | AnchorStyles.Left;
				if (c is Button) { Button b = (Button)c; b.AutoEllipsis = true; b.UseVisualStyleBackColor = false; b.FlatStyle = FlatStyle.Flat; b.BackColor = SystemColors.ActiveCaption; }
				x += ancho1;
			}
			Control[] fila2 = new Control[] { this.btnEmpresa, this.BtnCambiarPassword, this.btnUpdater, this.btnEmail, this.btnUsuariosyPerfiles, this.BtnServerConfig, this.BtnAutoFactura, this.btnTablas, this.BtnLicencia };
			int ancho2 = 111;
			int total2 = ancho2 * fila2.Length;
			int x2 = Math.Max(2, (this.PanelConfiguracion.ClientSize.Width - total2) / 2);
			foreach (Control c in fila2)
			{
				c.Size = new Size(ancho2, 48);
				c.Location = new Point(x2, 2);
				c.Anchor = AnchorStyles.Top | AnchorStyles.Left;
				if (c is Button) { Button b = (Button)c; b.AutoEllipsis = true; b.UseVisualStyleBackColor = false; b.FlatStyle = FlatStyle.Flat; b.BackColor = SystemColors.ActiveCaption; }
				x2 += ancho2;
			}
		}

		// Token: 0x0600138F RID: 5007 RVA: 0x0017E6BC File Offset: 0x0017CABC
		[MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
		private bool KillFileWithAttributes(string StrFile)
		{
			try
			{
				FileSystem.SetAttr(StrFile, FileAttribute.Normal);
				FileSystem.Kill(StrFile);
				return Information.Err().Number == 0;
			}
			catch (Exception ex)
			{
				return false;
			}
		}

		// Token: 0x06001390 RID: 5008 RVA: 0x0017E77C File Offset: 0x0017CB7C
		private void main_Load(object sender, EventArgs e)
		{
			Trace("main_Load inicio");
			this.lblNombreUsuario.Text = "";
			object obj = new CultureInfo("es-MX");
			CultureInfo.DefaultThreadCurrentCulture = (CultureInfo)obj;
			CultureInfo.DefaultThreadCurrentUICulture = (CultureInfo)obj;
			SqlQuery sqlQuery = new SqlQuery();
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			this.PanelMenuModulo.Visible = false;
			this.PanelConfiguracion.Visible = false;
			this.ToolTip_EliminarFolios.SetToolTip(this.btnEliminacionMasiva, "Elimina folios y renumera los consecutivos.");
			this.ToolTip_EliminarProductos.SetToolTip(this.btnEliminarProductos, "Elimina productos de los folios de forma aleatoria y elige cuántos productos dejar por folio.");
			this.ToolTip_SustituirProd.SetToolTip(this.btnRemplazarProductos, "Sustituye productos específicos en los folios.");
			this.ToolTip_EliminaRempllaza.SetToolTip(this.btnEliminaYRemplaza, "Reemplaza un producto específico en todos los folios.");
			this.ToolTip_ModificarTikcet.SetToolTip(this.BtnModificar1Ticket, "Carga y elimina productos, o edita la forma de pago de un folio específico.");
			this.lblIdrevision.Text = "2.0.3.0";
			bool flag = MyProject.Computer.FileSystem.FileExists(Tools.ArchivoEjecutar);
			checked
			{
				if (flag)
				{
					StreamReader streamReader = MyProject.Computer.FileSystem.OpenTextFileReader(Tools.ArchivoEjecutar);
					this.stringReader = streamReader.ReadLine();
					bool flag2 = FileSystem.FileLen(Tools.ArchivoEjecutar) > 0L;
					if (flag2)
					{
						this.lblCadenaModulo.Text = MyProject.Computer.FileSystem.ReadAllText(Tools.ArchivoEjecutar);
						this.lblCadenaModulo.Text = Tools.Desencriptar(this.stringReader.ToString().Trim());
						Conn_Local.strFile_conn = this.lblCadenaModulo.Text;
						bool flag3 = Conversions.ToBoolean(Conn_Local.ConexionLocal_Modulo_DBO());
						if (flag3)
						{
							Tools.Ventanita = 0;
							Conn_Local.strConexionServerLocal_Local_Modulo_DBO = Conn_Local.strFile_conn.Substring(Conn_Local.strFile_conn.IndexOf(";#####;") + 7, Conn_Local.strFile_conn.IndexOf(";######;") - Conn_Local.strFile_conn.IndexOf(";#####;") - 6);
							this.lbldatasource.Text = Conn_Local.strConexionServerLocal_Local_Modulo_DBO;
							Tools.strCte = Conn_Local.strFile_conn.Substring(0, Conn_Local.strFile_conn.IndexOf(";#####;"));
			Trace("config leida " + Tools.strCte);
			// bloque de esquema omitido: columnas ya existen (migracion aparte)
			// restaurar conexion a SoftRestaurant (segunda linea del config)
			try
			{
				string[] cfgLines = System.IO.File.ReadAllLines(Tools.ArchivoEjecutar);
				if (cfgLines.Length > 1) { Tools.strFile = Tools.Desencriptar(cfgLines[1].Trim()); }
				Trace("cfgLines=" + cfgLines.Length + " l2=" + (cfgLines.Length > 1 ? cfgLines[1].Length : 0) + " strFileLen=" + (Tools.strFile == null ? 0 : Tools.strFile.Length));
			}
			catch (Exception exCfg) { Trace("cfg2 EX " + exCfg.Message); }
							Tools.strConexionServerLocal = Tools.strFile;
			Trace("conexion parseada");
			string ds = ConnValue(Tools.strConexionServerLocal, new string[] { "Data Source=", "Server=", "Servidor=" });
			int bs = ds.IndexOf('\\');
			Tools.strInstancia = (bs >= 0) ? ds.Substring(bs + 1) : ds;
			Tools.strServ = (bs >= 0) ? ds.Substring(0, bs) : ds;
			Trace("strServ=" + Tools.strServ + " strId=" + Tools.strId);
			Tools.strUsuariosql = ConnValue(Tools.strConexionServerLocal, new string[] { "User Id=", "Uid=", "User=" });
			Tools.ConnBasePOS = ConnValue(Tools.strConexionServerLocal, new string[] { "Database=", "Initial Catalog=" });
			this.lblnombreconn_basedatos.Text = Tools.ConnBasePOS;
			Tools.BaseDatos_Modulo = ConnValue(Conn_Local.strConexionServerLocal_Local_Modulo_DBO, new string[] { "Database=", "Initial Catalog=" });
			this.lblnombre_dbo_modulo.Text = Tools.BaseDatos_Modulo;
			Tools.strpasswordsql = ConnValue(Tools.strConexionServerLocal, new string[] { "Password=", "Pwd=" });
			this.lblpasswordsql.Text = Tools.strpasswordsql;
			this.Label1.Text = Tools.strServ;
							this.lblInstancia.Text = Tools.strInstancia;
							this.lblUsuariosql.Text = Tools.strUsuariosql;
			try
			{
				System.Data.SqlClient.SqlDataReader rId = (System.Data.SqlClient.SqlDataReader)sqlQuery_Conn.execReader_conn("select t from H");
				if (rId.Read() && rId[0] != DBNull.Value) { this.lblidlic.Text = Tools.Desencriptar(rId[0].ToString().Trim()); }
				rId.Close();
			}
			catch (Exception exId) { Trace("id EX " + exId.Message); }
							Tools.strId = this.lblidlic.Text;
			Trace("strId=[" + Tools.strId + "]");
			try
			{
				System.Data.SqlClient.SqlDataReader rEmp = (System.Data.SqlClient.SqlDataReader)new SqlQuery().execReader("select top 1 idempresa from empresas");
				if (rEmp.Read()) { Tools.id_Empresa = rEmp[0].ToString().Trim(); }
				rEmp.Close();
			}
			catch (Exception exEmp) { Trace("empresa EX " + exEmp.Message); }
			Trace("idEmpresa=[" + Tools.id_Empresa + "]");
			
							this.Empresa.Text = Tools.strCte;
			Trace("labels ok");
							base.KeyPreview = true;
			Trace("antes delete F");
							string text = "DELETE FROM F";
							sqlQuery_Conn.execQuery_conn(text);
			Trace("despues delete F");
			Trace("antes icono");
							base.Icon = MyProject.Forms.gIco.Icon;
			Trace("despues icono");
			Trace("antes menu");
							Tools.EnableMenu();
			Trace("despues menu");
			Trace("antes login");
							MyProject.Forms.frmLogin.ShowDialog();
			Trace("despues del login");
							this.FondoPantalla.Visible = false;
							this.PanelConfiguracion.Visible = false;
							this.PanelMenuModulo.Visible = true;
							this.ConfiguracionToolStripMenuItem.Visible = false;
						}
						else
						{
							bool flag45 = Conversions.ToBoolean(Operators.NotObject(Tools.ConexionLocal()));
							if (flag45)
							{
								Interaction.MsgBox("No existe conexion con el Servidor , verifique que este encendido y conectado a la Red o contacte a su administrador de sistemas , para intertar de nuevo haga clic en Aceptar", MsgBoxStyle.OkOnly, null);
							}
						}
					}
					else
					{
						FileStream fileStream = File.Create(Tools.ArchivoEjecutar);
						fileStream.Close();
						base.Icon = MyProject.Forms.rIco.Icon;
					}
				}
			}
		}

		// Token: 0x1700081D RID: 2077
		// (get) Token: 0x06001391 RID: 5009 RVA: 0x001806FC File Offset: 0x0017EAFC
		protected override CreateParams CreateParams
		{
			get
			{
				CreateParams createParams = base.CreateParams;
				createParams.ClassStyle |= 512;
				return createParams;
			}
		}

		// Token: 0x06001392 RID: 5010 RVA: 0x000020A9 File Offset: 0x000004A9
		private void ProductosYFoliosMasivoToolStripMenuItem_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06001393 RID: 5011 RVA: 0x0000BC5C File Offset: 0x0000A05C
		private void ServidorToolStripMenuItem_Click(object sender, EventArgs e)
		{
			MyProject.Forms.frmServConfig.MdiParent = this;
			MyProject.Forms.frmServConfig.Show();
			this.PanelContenedorForms.Visible = false;
			this.Panel1.Visible = false;
		}

		// Token: 0x06001394 RID: 5012 RVA: 0x000020A9 File Offset: 0x000004A9
		private void LicenciaToolStripMenuItem_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06001395 RID: 5013 RVA: 0x000020A9 File Offset: 0x000004A9
		private void ModificarFolioToolStripMenuItem_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06001396 RID: 5014 RVA: 0x000020A9 File Offset: 0x000004A9
		private void LognToolStripMenuItem_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06001397 RID: 5015 RVA: 0x000020A9 File Offset: 0x000004A9
		private void UsuariosToolStripMenuItem_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06001398 RID: 5016 RVA: 0x000020A9 File Offset: 0x000004A9
		private void ConfiguracionToolStripMenuItem_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06001399 RID: 5017 RVA: 0x000020A9 File Offset: 0x000004A9
		private void RespaldoToolStripMenuItem_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x0600139A RID: 5018 RVA: 0x000020A9 File Offset: 0x000004A9
		private void HerramientasToolStripMenuItem_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x0600139B RID: 5019 RVA: 0x000020A9 File Offset: 0x000004A9
		private void RespaldoToolStripMenuItem1_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x0600139C RID: 5020 RVA: 0x000020A9 File Offset: 0x000004A9
		private void BtnModificar1Ticket_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x0600139D RID: 5021 RVA: 0x000020A9 File Offset: 0x000004A9
		private void btnEliminacionMasiva_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x0600139E RID: 5022 RVA: 0x0018072C File Offset: 0x0017EB2C
		private void btnSalir_Click(object sender, EventArgs e)
		{
			System.Threading.Tasks.Task.Run(delegate
			{
			try
			{
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			SqlQuery sqlQuery = new SqlQuery();
			string text = "Delete from K where a is null and b is null and c is null";
			sqlQuery_Conn.execQuery_conn(text);
			text = "delete from chequespagos where folio in ( select folio from cheques where numcheque=0)";
			sqlQuery.execQuery(text);
			text = "delete from cheqdet where foliodet in ( select folio from cheques where numcheque=0)";
			sqlQuery.execQuery(text);
			text = "delete from cheques where numcheque=0";
			sqlQuery.execQuery(text);
			text = "Update Movtoscaja set pagodepropina=0 where pagodepropina is null";
			sqlQuery.execQuery(text);
			text = "delete from F";
			sqlQuery_Conn.execQuery_conn(text);
			text = "delete from FF";
			sqlQuery_Conn.execQuery_conn(text);
			}
			catch (Exception exSalir) { ModuloAdicional.main.Trace("salir EX " + exSalir.Message); }
			});
			MyProject.Forms.frmElegirEmpresa.Show();
			base.Close();
			MyProject.Forms.frmLogin.Close();
		}

		// Token: 0x0600139F RID: 5023 RVA: 0x000020A9 File Offset: 0x000004A9
		private void Button3_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x060013A0 RID: 5024 RVA: 0x001807D0 File Offset: 0x0017EBD0
		private void BtnServerConfig_Click(object sender, EventArgs e)
		{
			this.btnEmail.BackColor = SystemColors.InactiveCaption;
			this.btnUsuariosyPerfiles.BackColor = SystemColors.InactiveCaption;
			this.Parametros.BackColor = SystemColors.InactiveCaption;
			this.BtnServerConfig.BackColor = SystemColors.ActiveCaption;
			this.BtnAutoFactura.BackColor = SystemColors.InactiveCaption;
			this.btnTablas.BackColor = SystemColors.InactiveCaption;
			this.BtnLicencia.BackColor = SystemColors.InactiveCaption;
			this.btnEmpresa.BackColor = SystemColors.InactiveCaption;
			this.PanelContenedorForms.Visible = false;
			this.Panel1.Visible = false;
			MyProject.Forms.frmServConfig.MdiParent = this;
			MyProject.Forms.frmServConfig.Show();
		}

		// Token: 0x060013A1 RID: 5025 RVA: 0x001808A4 File Offset: 0x0017ECA4
		private void BtnLicencia_Click(object sender, EventArgs e)
		{
			this.btnUsuariosyPerfiles.BackColor = SystemColors.InactiveCaption;
			this.Parametros.BackColor = SystemColors.InactiveCaption;
			this.BtnServerConfig.BackColor = SystemColors.InactiveCaption;
			this.BtnAutoFactura.BackColor = SystemColors.InactiveCaption;
			this.btnTablas.BackColor = SystemColors.InactiveCaption;
			this.BtnLicencia.BackColor = SystemColors.ActiveCaption;
			this.btnEmail.BackColor = SystemColors.InactiveCaption;
			this.btnEmpresa.BackColor = SystemColors.InactiveCaption;
			MyProject.Forms.frmLicencias.MdiParent = this;
			MyProject.Forms.frmLicencias.Show();
			this.PanelContenedorForms.Visible = false;
			this.Panel1.Visible = false;
		}

		// Token: 0x060013A2 RID: 5026 RVA: 0x00180978 File Offset: 0x0017ED78
		private void btnTablas_Click(object sender, EventArgs e)
		{
			this.btnUsuariosyPerfiles.BackColor = SystemColors.InactiveCaption;
			this.Parametros.BackColor = SystemColors.InactiveCaption;
			this.BtnServerConfig.BackColor = SystemColors.InactiveCaption;
			this.BtnAutoFactura.BackColor = SystemColors.InactiveCaption;
			this.btnTablas.BackColor = SystemColors.ActiveCaption;
			this.BtnLicencia.BackColor = SystemColors.InactiveCaption;
			this.btnEmail.BackColor = SystemColors.InactiveCaption;
			this.btnEmpresa.BackColor = SystemColors.InactiveCaption;
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			string text = "Select a from H";
			SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
			bool flag = sqlDataReader.Read();
			if (flag)
			{
				string text2 = Conversions.ToString(sqlDataReader[0]);
				bool flag2 = Operators.CompareString(text2, "0", false) == 0;
				if (flag2)
				{
					MyProject.Forms.frmProductos.Show();
				}
				bool flag3 = Operators.CompareString(text2, "", false) == 0;
				if (flag3)
				{
					MyProject.Forms.frmProductos.Show();
				}
				bool flag4 = (Operators.CompareString(text2, "0", false) != 0) & (Operators.CompareString(text2, "", false) != 0);
				if (flag4)
				{
					object obj = "SE ELIMINARÁ EL PRODUCTO ALMACENADO UTLIZADO PARA REMPLAZAR EN CUENTAS Tendras que  almacenar una nuevo, Deseas continuar?";
					object obj2 = 276;
					object obj3 = "ATENCIÓN!!!";
					object obj4 = Interaction.MsgBox(RuntimeHelpers.GetObjectValue(obj), (MsgBoxStyle)Conversions.ToInteger(obj2), RuntimeHelpers.GetObjectValue(obj3));
					bool flag5 = Operators.ConditionalCompareObjectEqual(obj4, MsgBoxResult.Yes, false);
					if (flag5)
					{
						this.PanelConfiguracion.Enabled = false;
						text = "Update H Set a='' , b='' , c='', d='' , e=''";
						sqlQuery_Conn.execQuery_conn(text);
						MyProject.Forms.frmProductos.Show();
					}
					else
					{
						bool flag6 = Operators.ConditionalCompareObjectEqual(obj4, MsgBoxResult.No, false);
						if (flag6)
						{
							this.PanelConfiguracion.Enabled = true;
							MyProject.Forms.frmProductos.Close();
						}
					}
				}
			}
			sqlDataReader.Close();
		}

		// Token: 0x060013A3 RID: 5027 RVA: 0x00180B80 File Offset: 0x0017EF80
		private void btnConfiguracion_Click(object sender, EventArgs e)
		{
			this.btnEliminarProductos.BackColor = SystemColors.ActiveCaption;
			this.btnEliminacionMasiva.BackColor = SystemColors.ActiveCaption;
			this.BtnModificar1Ticket.BackColor = SystemColors.ActiveCaption;
			this.BtnModificarTurnos.BackColor = SystemColors.ActiveCaption;
			this.BtnReportes.BackColor = SystemColors.ActiveCaption;
			this.btnPanico.BackColor = SystemColors.ActiveCaption;
			this.BtnBitacora.BackColor = SystemColors.ActiveCaption;
			this.btnConfiguracion.BackColor = SystemColors.InactiveCaption;
			this.BtnRespaldar.BackColor = SystemColors.ActiveCaption;
			this.btnEliminaYRemplaza.BackColor = SystemColors.ActiveCaption;
			this.btnRemplazarProductos.BackColor = SystemColors.ActiveCaption;
			this.btnReImprimirTickets.BackColor = SystemColors.ActiveCaption;
			this.PanelConfiguracion.Visible = true;
			this.PanelMenuModulo.Visible = false;
			this.PanelContenedorForms.Visible = false;
			this.Panel1.Visible = false;
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			SqlQuery sqlQuery = new SqlQuery();
			string text = "Delete from K where a is null and b is null and c is null";
			sqlQuery_Conn.execQuery_conn(text);
			text = "delete from chequespagos where folio in ( select folio from cheques where numcheque=0)";
			sqlQuery.execQuery(text);
			text = "delete from cheqdet where foliodet in ( select folio from cheques where numcheque=0)";
			sqlQuery.execQuery(text);
			text = "delete from cheques where numcheque=0";
			sqlQuery.execQuery(text);
			text = "Update Movtoscaja set pagodepropina=0 where pagodepropina is null";
			sqlQuery.execQuery(text);
			text = "delete from F";
			sqlQuery_Conn.execQuery_conn(text);
			text = "delete from FF";
			sqlQuery_Conn.execQuery_conn(text);
		}

		// Token: 0x060013A4 RID: 5028 RVA: 0x00180CFC File Offset: 0x0017F0FC
		private void AbrirFormEnPanel(object Formhijo)
		{
			bool flag = this.PanelContenedorForms.Controls.Count > 0;
			if (flag)
			{
				this.PanelContenedorForms.Controls.RemoveAt(0);
			}
			try { this.PanelContenedorForms.AutoScroll = true; } catch { }
			Form form = Formhijo as Form;
			form.TopLevel = false;
			form.FormBorderStyle = FormBorderStyle.None;
			// Tamaño mínimo = diseño del formulario: con Dock=Fill no se encoge por
			// debajo, así el contenedor muestra scroll en vez de recortar el contenido.
			try { form.MinimumSize = form.Size; } catch { }
			form.Dock = DockStyle.Fill;
			this.PanelContenedorForms.Controls.Add(form);
			this.PanelContenedorForms.Tag = form;
			form.Show();
		}

		// Token: 0x060013A5 RID: 5029 RVA: 0x00180D78 File Offset: 0x0017F178
		private void Button1_Click(object sender, EventArgs e)
		{
			this.PanelContenedorForms.Controls.Clear();
			this.btnEliminarProductos.BackColor = SystemColors.ActiveCaption;
			this.btnEliminacionMasiva.BackColor = SystemColors.ActiveCaption;
			this.BtnModificar1Ticket.BackColor = SystemColors.ActiveCaption;
			this.BtnModificarTurnos.BackColor = SystemColors.ActiveCaption;
			this.BtnReportes.BackColor = SystemColors.ActiveCaption;
			this.btnPanico.BackColor = SystemColors.ActiveCaption;
			this.BtnBitacora.BackColor = SystemColors.ActiveCaption;
			this.btnConfiguracion.BackColor = SystemColors.ActiveCaption;
			this.BtnRespaldar.BackColor = SystemColors.ActiveCaption;
			this.btnEliminaYRemplaza.BackColor = SystemColors.ActiveCaption;
			this.btnReImprimirTickets.BackColor = SystemColors.ActiveCaption;
			this.btnEmpresa.BackColor = SystemColors.ActiveCaption;
			this.PanelConfiguracion.Visible = false;
			this.PanelContenedorForms.Visible = true;
			this.PanelMenuModulo.Visible = true;
		}

		// Token: 0x060013A6 RID: 5030 RVA: 0x00180E8C File Offset: 0x0017F28C
		private void BtnRespaldar_Click(object sender, EventArgs e)
		{
			this.btnEliminarProductos.BackColor = SystemColors.ActiveCaption;
			this.btnEliminacionMasiva.BackColor = SystemColors.ActiveCaption;
			this.BtnModificar1Ticket.BackColor = SystemColors.ActiveCaption;
			this.BtnModificarTurnos.BackColor = SystemColors.ActiveCaption;
			this.BtnReportes.BackColor = SystemColors.ActiveCaption;
			this.btnPanico.BackColor = SystemColors.ActiveCaption;
			this.BtnBitacora.BackColor = SystemColors.ActiveCaption;
			this.btnConfiguracion.BackColor = SystemColors.ActiveCaption;
			this.BtnRespaldar.BackColor = SystemColors.InactiveCaption;
			this.btnEliminaYRemplaza.BackColor = SystemColors.ActiveCaption;
			this.btnRemplazarProductos.BackColor = SystemColors.ActiveCaption;
			this.btnReImprimirTickets.BackColor = SystemColors.ActiveCaption;
			this.PanelContenedorForms.Visible = false;
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			SqlQuery sqlQuery = new SqlQuery();
			string text = "Delete from K where a is null and b is null and c is null";
			sqlQuery_Conn.execQuery_conn(text);
			text = "delete from chequespagos where folio in ( select folio from cheques where numcheque=0)";
			sqlQuery.execQuery(text);
			text = "delete from cheqdet where foliodet in ( select folio from cheques where numcheque=0)";
			sqlQuery.execQuery(text);
			text = "delete from cheques where numcheque=0";
			sqlQuery.execQuery(text);
			text = "Update Movtoscaja set pagodepropina=0 where pagodepropina is null";
			sqlQuery.execQuery(text);
			text = "delete from F";
			sqlQuery_Conn.execQuery_conn(text);
			text = "delete from FF";
			sqlQuery_Conn.execQuery_conn(text);
			this.Panel1.Visible = false;
			MyProject.Forms.FormRespaldoSQL.MdiParent = this;
			MyProject.Forms.FormRespaldoSQL.Show();
		}

		// Token: 0x060013A7 RID: 5031 RVA: 0x000020A9 File Offset: 0x000004A9
		private void btnEliminarProductos_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x060013A8 RID: 5032 RVA: 0x000020A9 File Offset: 0x000004A9
		private void BtnCargarEventos_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x060013A9 RID: 5033 RVA: 0x0000BC9A File Offset: 0x0000A09A
		private void BtnCambiarPassword_Click(object sender, EventArgs e)
		{
			this.PanelContenedorForms.Visible = false;
			this.Panel1.Visible = false;
		}

		// Token: 0x060013AA RID: 5034 RVA: 0x000020A9 File Offset: 0x000004A9
		private void BtnModificarTurnos_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x060013AB RID: 5035 RVA: 0x000020A9 File Offset: 0x000004A9
		private void BtnBitacora_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x060013AC RID: 5036 RVA: 0x00181010 File Offset: 0x0017F410
		private void BtnBitacora_Click_1(object sender, EventArgs e)
		{
			this.PanelContenedorForms.Controls.Clear();
			this.btnEliminarProductos.BackColor = SystemColors.ActiveCaption;
			this.btnEliminacionMasiva.BackColor = SystemColors.ActiveCaption;
			this.BtnModificar1Ticket.BackColor = SystemColors.ActiveCaption;
			this.BtnModificarTurnos.BackColor = SystemColors.ActiveCaption;
			this.BtnReportes.BackColor = SystemColors.ActiveCaption;
			this.btnPanico.BackColor = SystemColors.ActiveCaption;
			this.BtnBitacora.BackColor = SystemColors.InactiveCaption;
			this.btnConfiguracion.BackColor = SystemColors.ActiveCaption;
			this.BtnRespaldar.BackColor = SystemColors.ActiveCaption;
			this.btnEliminaYRemplaza.BackColor = SystemColors.ActiveCaption;
			this.btnRemplazarProductos.BackColor = SystemColors.ActiveCaption;
			this.btnReImprimirTickets.BackColor = SystemColors.ActiveCaption;
			this.PanelContenedorForms.Visible = true;
			this.Panel1.Visible = true;
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			SqlQuery sqlQuery = new SqlQuery();
			string text = "Delete from K where a is null and b is null and c is null";
			sqlQuery_Conn.execQuery_conn(text);
			text = "delete from chequespagos where folio in ( select folio from cheques where numcheque=0)";
			sqlQuery.execQuery(text);
			text = "delete from cheqdet where foliodet in ( select folio from cheques where numcheque=0)";
			sqlQuery.execQuery(text);
			text = "delete from cheques where numcheque=0";
			sqlQuery.execQuery(text);
			text = "Update Movtoscaja set pagodepropina=0 where pagodepropina is null";
			sqlQuery.execQuery(text);
			text = "delete from F";
			sqlQuery_Conn.execQuery_conn(text);
			text = "delete from FF";
			sqlQuery_Conn.execQuery_conn(text);
			this.AbrirFormEnPanel(new FrmBitacora());
		}

		// Token: 0x060013AD RID: 5037 RVA: 0x00181190 File Offset: 0x0017F590
		private void BtnAutoFactura_Click(object sender, EventArgs e)
		{
			this.btnUsuariosyPerfiles.BackColor = SystemColors.InactiveCaption;
			this.Parametros.BackColor = SystemColors.InactiveCaption;
			this.BtnServerConfig.BackColor = SystemColors.InactiveCaption;
			this.BtnAutoFactura.BackColor = SystemColors.ActiveCaption;
			this.btnTablas.BackColor = SystemColors.InactiveCaption;
			this.BtnLicencia.BackColor = SystemColors.InactiveCaption;
			this.btnEmail.BackColor = SystemColors.InactiveCaption;
			this.btnEmpresa.BackColor = SystemColors.InactiveCaption;
			this.PanelContenedorForms.Visible = false;
			this.Panel1.Visible = false;
			MyProject.Forms.frmAutoFactura.MdiParent = this;
			MyProject.Forms.frmAutoFactura.Show();
		}

		// Token: 0x060013AE RID: 5038 RVA: 0x00181264 File Offset: 0x0017F664
		private void btnPanico_Click(object sender, EventArgs e)
		{
			this.btnEliminarProductos.BackColor = SystemColors.ActiveCaption;
			this.btnEliminacionMasiva.BackColor = SystemColors.ActiveCaption;
			this.BtnModificar1Ticket.BackColor = SystemColors.ActiveCaption;
			this.BtnModificarTurnos.BackColor = SystemColors.ActiveCaption;
			this.BtnReportes.BackColor = SystemColors.ActiveCaption;
			this.btnPanico.BackColor = SystemColors.InactiveCaption;
			this.BtnBitacora.BackColor = SystemColors.ActiveCaption;
			this.btnConfiguracion.BackColor = SystemColors.ActiveCaption;
			this.BtnRespaldar.BackColor = SystemColors.ActiveCaption;
			this.btnEliminaYRemplaza.BackColor = SystemColors.ActiveCaption;
			this.btnRemplazarProductos.BackColor = SystemColors.ActiveCaption;
			this.btnReImprimirTickets.BackColor = SystemColors.ActiveCaption;
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			SqlQuery sqlQuery = new SqlQuery();
			string text = "Delete from K where a is null and b is null and c is null";
			sqlQuery_Conn.execQuery_conn(text);
			text = "Update Movtoscaja set pagodepropina=0 where pagodepropina is null";
			sqlQuery.execQuery(text);
			text = "delete from chequespagos where folio in ( select folio from cheques where numcheque=0)";
			sqlQuery.execQuery(text);
			text = "delete from cheqdet where foliodet in ( select folio from cheques where numcheque=0)";
			sqlQuery.execQuery(text);
			text = "delete from cheques where numcheque=0";
			sqlQuery.execQuery(text);
			text = "delete from F";
			sqlQuery_Conn.execQuery_conn(text);
			text = "delete from FF";
			sqlQuery_Conn.execQuery_conn(text);
			this.PanelContenedorForms.Visible = false;
			this.Panel1.Visible = false;
			MyProject.Forms.FrmAlertaDePanico.MdiParent = this;
			MyProject.Forms.FrmAlertaDePanico.Show();
		}

		// Token: 0x060013AF RID: 5039 RVA: 0x001813E8 File Offset: 0x0017F7E8
		private void BtnReportes_Click(object sender, EventArgs e)
		{
			this.PanelContenedorForms.Controls.Clear();
			this.btnEliminarProductos.BackColor = SystemColors.ActiveCaption;
			this.btnEliminacionMasiva.BackColor = SystemColors.ActiveCaption;
			this.BtnModificar1Ticket.BackColor = SystemColors.ActiveCaption;
			this.BtnModificarTurnos.BackColor = SystemColors.ActiveCaption;
			this.BtnReportes.BackColor = SystemColors.InactiveCaption;
			this.btnPanico.BackColor = SystemColors.ActiveCaption;
			this.BtnBitacora.BackColor = SystemColors.ActiveCaption;
			this.btnConfiguracion.BackColor = SystemColors.ActiveCaption;
			this.BtnRespaldar.BackColor = SystemColors.ActiveCaption;
			this.btnEliminaYRemplaza.BackColor = SystemColors.ActiveCaption;
			this.btnRemplazarProductos.BackColor = SystemColors.ActiveCaption;
			this.btnReImprimirTickets.BackColor = SystemColors.ActiveCaption;
			this.PanelContenedorForms.Visible = true;
			this.Panel1.Visible = true;
			this.AbrirFormEnPanel(new frmReportes());
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			SqlQuery sqlQuery = new SqlQuery();
			string text = "Delete from K where a is null and b is null and c is null";
			sqlQuery_Conn.execQuery_conn(text);
			text = "delete from chequespagos where folio in ( select folio from cheques where numcheque=0)";
			sqlQuery.execQuery(text);
			text = "delete from cheqdet where foliodet in ( select folio from cheques where numcheque=0)";
			sqlQuery.execQuery(text);
			text = "delete from cheques where numcheque=0";
			sqlQuery.execQuery(text);
			text = "Update Movtoscaja set pagodepropina=0 where pagodepropina is null";
			sqlQuery.execQuery(text);
			text = "delete from F";
			sqlQuery_Conn.execQuery_conn(text);
		}

		// Token: 0x060013B0 RID: 5040 RVA: 0x0018155C File Offset: 0x0017F95C
		private void Parametros_Click(object sender, EventArgs e)
		{
			this.btnUsuariosyPerfiles.BackColor = SystemColors.InactiveCaption;
			this.Parametros.BackColor = SystemColors.ActiveCaption;
			this.BtnServerConfig.BackColor = SystemColors.InactiveCaption;
			this.BtnAutoFactura.BackColor = SystemColors.InactiveCaption;
			this.btnTablas.BackColor = SystemColors.InactiveCaption;
			this.BtnLicencia.BackColor = SystemColors.InactiveCaption;
			this.btnEmail.BackColor = SystemColors.InactiveCaption;
			this.btnEmpresa.BackColor = SystemColors.InactiveCaption;
			this.PanelContenedorForms.Visible = false;
			this.Panel1.Visible = false;
			MyProject.Forms.frmParametros.MdiParent = this;
			MyProject.Forms.frmParametros.Show();
		}

		// Token: 0x060013B1 RID: 5041 RVA: 0x00181630 File Offset: 0x0017FA30
		private void btnUsuariosyPerfiles_Click(object sender, EventArgs e)
		{
			this.btnUsuariosyPerfiles.BackColor = SystemColors.ActiveCaption;
			this.Parametros.BackColor = SystemColors.InactiveCaption;
			this.BtnServerConfig.BackColor = SystemColors.InactiveCaption;
			this.BtnAutoFactura.BackColor = SystemColors.InactiveCaption;
			this.btnTablas.BackColor = SystemColors.InactiveCaption;
			this.BtnLicencia.BackColor = SystemColors.InactiveCaption;
			this.btnEmail.BackColor = SystemColors.InactiveCaption;
			this.btnEmpresa.BackColor = SystemColors.InactiveCaption;
			this.PanelContenedorForms.Visible = false;
			this.Panel1.Visible = false;
			MyProject.Forms.FrmUsuariosPerfiles.MdiParent = this;
			MyProject.Forms.FrmUsuariosPerfiles.Show();
		}

		// Token: 0x060013B2 RID: 5042 RVA: 0x00181704 File Offset: 0x0017FB04
		private void btnRemplazarProductos_Click(object sender, EventArgs e)
		{
			this.PanelContenedorForms.Controls.Clear();
			this.AbrirFormEnPanel(new FrmRemplazarProductos());
			this.btnEliminarProductos.BackColor = SystemColors.ActiveCaption;
			this.btnEliminacionMasiva.BackColor = SystemColors.ActiveCaption;
			this.BtnModificar1Ticket.BackColor = SystemColors.ActiveCaption;
			this.BtnModificarTurnos.BackColor = SystemColors.ActiveCaption;
			this.BtnReportes.BackColor = SystemColors.ActiveCaption;
			this.btnPanico.BackColor = SystemColors.ActiveCaption;
			this.BtnBitacora.BackColor = SystemColors.ActiveCaption;
			this.btnConfiguracion.BackColor = SystemColors.ActiveCaption;
			this.BtnRespaldar.BackColor = SystemColors.ActiveCaption;
			this.btnEliminaYRemplaza.BackColor = SystemColors.ActiveCaption;
			this.btnRemplazarProductos.BackColor = SystemColors.InactiveCaption;
			this.btnReImprimirTickets.BackColor = SystemColors.ActiveCaption;
			this.PanelContenedorForms.Visible = true;
			this.Panel1.Visible = true;
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			SqlQuery sqlQuery = new SqlQuery();
			string text = "delete from F";
			sqlQuery_Conn.execQuery_conn(text);
			text = "delete from FF";
			sqlQuery_Conn.execQuery_conn(text);
			text = "Update Movtoscaja Set pagodepropina=0 where pagodepropina Is null";
			sqlQuery.execQuery(text);
			text = "delete from chequespagos where folio in ( select folio from cheques where numcheque=0)";
			sqlQuery.execQuery(text);
			text = "delete from cheqdet where foliodet in ( select folio from cheques where numcheque=0)";
			sqlQuery.execQuery(text);
			text = "delete from cheques where numcheque=0";
			sqlQuery.execQuery(text);
		}

		// Token: 0x060013B3 RID: 5043 RVA: 0x00181878 File Offset: 0x0017FC78
		private void BtnModificar1Ticket_Click_1(object sender, EventArgs e)
		{
			this.PanelContenedorForms.Controls.Clear();
			this.btnEliminarProductos.BackColor = SystemColors.ActiveCaption;
			this.btnEliminacionMasiva.BackColor = SystemColors.ActiveCaption;
			this.BtnModificar1Ticket.BackColor = SystemColors.InactiveCaption;
			this.BtnModificarTurnos.BackColor = SystemColors.ActiveCaption;
			this.BtnReportes.BackColor = SystemColors.ActiveCaption;
			this.btnPanico.BackColor = SystemColors.ActiveCaption;
			this.BtnBitacora.BackColor = SystemColors.ActiveCaption;
			this.btnConfiguracion.BackColor = SystemColors.ActiveCaption;
			this.BtnRespaldar.BackColor = SystemColors.ActiveCaption;
			this.btnEliminaYRemplaza.BackColor = SystemColors.ActiveCaption;
			this.btnRemplazarProductos.BackColor = SystemColors.ActiveCaption;
			this.btnReImprimirTickets.BackColor = SystemColors.ActiveCaption;
			this.AbrirFormEnPanel(new FormModificarTicket());
			this.PanelContenedorForms.Visible = true;
			this.Panel1.Visible = true;
			SqlQuery sqlQuery = new SqlQuery();
			string text = "Update Movtoscaja Set pagodepropina=0 where pagodepropina Is null";
			sqlQuery.execQuery(text);
			text = "delete from chequespagos where folio in ( select folio from cheques where numcheque=0)";
			sqlQuery.execQuery(text);
			text = "delete from cheqdet where foliodet in ( select folio from cheques where numcheque=0)";
			sqlQuery.execQuery(text);
			text = "delete from cheques where numcheque=0";
			sqlQuery.execQuery(text);
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			text = "delete from F";
			sqlQuery_Conn.execQuery_conn(text);
		}

		// Token: 0x060013B4 RID: 5044 RVA: 0x001819DC File Offset: 0x0017FDDC
		private void btnEliminacionMasiva_Click_1(object sender, EventArgs e)
		{
			SqlQuery sqlQuery = new SqlQuery();
			this.PanelContenedorForms.Controls.Clear();
			this.btnEliminarProductos.BackColor = SystemColors.ActiveCaption;
			this.btnEliminacionMasiva.BackColor = SystemColors.InactiveCaption;
			this.BtnModificar1Ticket.BackColor = SystemColors.ActiveCaption;
			this.BtnModificarTurnos.BackColor = SystemColors.ActiveCaption;
			this.BtnReportes.BackColor = SystemColors.ActiveCaption;
			this.btnPanico.BackColor = SystemColors.ActiveCaption;
			this.BtnBitacora.BackColor = SystemColors.ActiveCaption;
			this.btnConfiguracion.BackColor = SystemColors.ActiveCaption;
			this.BtnRespaldar.BackColor = SystemColors.ActiveCaption;
			this.btnEliminaYRemplaza.BackColor = SystemColors.ActiveCaption;
			this.btnRemplazarProductos.BackColor = SystemColors.ActiveCaption;
			this.btnReImprimirTickets.BackColor = SystemColors.ActiveCaption;
			this.AbrirFormEnPanel(new frmEMPF());
			this.PanelContenedorForms.Visible = true;
			this.Panel1.Visible = true;
			string text = "Update Movtoscaja Set pagodepropina=0 where pagodepropina Is null";
			sqlQuery.execQuery(text);
			text = "delete from chequespagos where folio in ( select folio from cheques where numcheque=0)";
			sqlQuery.execQuery(text);
			text = "delete from cheqdet where foliodet in ( select folio from cheques where numcheque=0)";
			sqlQuery.execQuery(text);
			text = "delete from cheques where numcheque=0";
			sqlQuery.execQuery(text);
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			text = "delete from F";
			sqlQuery_Conn.execQuery_conn(text);
			text = "delete from FF";
			sqlQuery_Conn.execQuery_conn(text);
		}

		// Token: 0x060013B5 RID: 5045 RVA: 0x00181B50 File Offset: 0x0017FF50
		private void btnEliminarProductos_Click_1(object sender, EventArgs e)
		{
			this.PanelContenedorForms.Controls.Clear();
			this.btnEliminarProductos.BackColor = SystemColors.InactiveCaption;
			this.btnEliminacionMasiva.BackColor = SystemColors.ActiveCaption;
			this.BtnModificar1Ticket.BackColor = SystemColors.ActiveCaption;
			this.BtnModificarTurnos.BackColor = SystemColors.ActiveCaption;
			this.BtnReportes.BackColor = SystemColors.ActiveCaption;
			this.btnPanico.BackColor = SystemColors.ActiveCaption;
			this.BtnBitacora.BackColor = SystemColors.ActiveCaption;
			this.btnConfiguracion.BackColor = SystemColors.ActiveCaption;
			this.BtnRespaldar.BackColor = SystemColors.ActiveCaption;
			this.btnEliminaYRemplaza.BackColor = SystemColors.ActiveCaption;
			this.btnRemplazarProductos.BackColor = SystemColors.ActiveCaption;
			this.btnReImprimirTickets.BackColor = SystemColors.ActiveCaption;
			this.PanelContenedorForms.Visible = true;
			this.Panel1.Visible = true;
			SqlQuery sqlQuery = new SqlQuery();
			string text = "Update Movtoscaja set pagodepropina=0 where pagodepropina is null";
			sqlQuery.execQuery(text);
			text = "delete from chequespagos where folio in ( select folio from cheques where numcheque=0)";
			sqlQuery.execQuery(text);
			text = "delete from cheqdet where foliodet in ( select folio from cheques where numcheque=0)";
			sqlQuery.execQuery(text);
			text = "delete from cheques where numcheque=0";
			sqlQuery.execQuery(text);
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			text = "Select Top 1 a from FF";
			SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
			bool hasRows = sqlDataReader.HasRows;
			if (hasRows)
			{
				text = "delete from FF";
				sqlQuery_Conn.execQuery_conn(text);
			}
			text = "Select Top 1 a from F";
			sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
			bool hasRows2 = sqlDataReader.HasRows;
			if (hasRows2)
			{
				text = "delete from F";
				sqlQuery_Conn.execQuery_conn(text);
			}
			this.AbrirFormEnPanel(new frmEliminarProducto());
		}

		// Token: 0x060013B6 RID: 5046 RVA: 0x00181D04 File Offset: 0x00180104
		private void BtnModificarTurnos_Click_1(object sender, EventArgs e)
		{
			this.PanelContenedorForms.Controls.Clear();
			this.btnEliminarProductos.BackColor = SystemColors.ActiveCaption;
			this.btnEliminacionMasiva.BackColor = SystemColors.ActiveCaption;
			this.BtnModificar1Ticket.BackColor = SystemColors.ActiveCaption;
			this.BtnModificarTurnos.BackColor = SystemColors.InactiveCaption;
			this.BtnReportes.BackColor = SystemColors.ActiveCaption;
			this.btnPanico.BackColor = SystemColors.ActiveCaption;
			this.BtnBitacora.BackColor = SystemColors.ActiveCaption;
			this.btnConfiguracion.BackColor = SystemColors.ActiveCaption;
			this.BtnRespaldar.BackColor = SystemColors.ActiveCaption;
			this.btnEliminaYRemplaza.BackColor = SystemColors.ActiveCaption;
			this.btnRemplazarProductos.BackColor = SystemColors.ActiveCaption;
			this.btnReImprimirTickets.BackColor = SystemColors.ActiveCaption;
			this.PanelContenedorForms.Visible = true;
			this.Panel1.Visible = true;
			SqlQuery sqlQuery = new SqlQuery();
			string text = "Update Movtoscaja set pagodepropina=0 where pagodepropina is null";
			sqlQuery.execQuery(text);
			text = "delete from chequespagos where folio in ( select folio from cheques where numcheque=0)";
			sqlQuery.execQuery(text);
			text = "delete from cheqdet where foliodet in ( select folio from cheques where numcheque=0)";
			sqlQuery.execQuery(text);
			text = "delete from cheques where numcheque=0";
			sqlQuery.execQuery(text);
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			text = "delete from F";
			sqlQuery_Conn.execQuery_conn(text);
			text = "delete from FF";
			sqlQuery_Conn.execQuery_conn(text);
			this.AbrirFormEnPanel(new frmEditarTurnos());
		}

		// Token: 0x060013B7 RID: 5047 RVA: 0x00181E78 File Offset: 0x00180278
		private void btnEliminaYRemplaza_Click(object sender, EventArgs e)
		{
			this.PanelContenedorForms.Controls.Clear();
			this.btnEliminarProductos.BackColor = SystemColors.ActiveCaption;
			this.btnEliminacionMasiva.BackColor = SystemColors.ActiveCaption;
			this.BtnModificar1Ticket.BackColor = SystemColors.ActiveCaption;
			this.BtnModificarTurnos.BackColor = SystemColors.ActiveCaption;
			this.BtnReportes.BackColor = SystemColors.ActiveCaption;
			this.btnPanico.BackColor = SystemColors.ActiveCaption;
			this.BtnBitacora.BackColor = SystemColors.ActiveCaption;
			this.btnConfiguracion.BackColor = SystemColors.ActiveCaption;
			this.BtnRespaldar.BackColor = SystemColors.ActiveCaption;
			this.btnEliminaYRemplaza.BackColor = SystemColors.InactiveCaption;
			this.btnRemplazarProductos.BackColor = SystemColors.ActiveCaption;
			this.btnReImprimirTickets.BackColor = SystemColors.ActiveCaption;
			this.PanelContenedorForms.Visible = true;
			this.Panel1.Visible = true;
			SqlQuery sqlQuery = new SqlQuery();
			string text = "Update Movtoscaja set pagodepropina=0 where pagodepropina is null";
			sqlQuery.execQuery(text);
			text = "delete from chequespagos where folio in ( select folio from cheques where numcheque=0)";
			sqlQuery.execQuery(text);
			text = "delete from cheqdet where foliodet in ( select folio from cheques where numcheque=0)";
			sqlQuery.execQuery(text);
			text = "delete from cheques where numcheque=0";
			sqlQuery.execQuery(text);
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			text = "delete from F";
			sqlQuery_Conn.execQuery_conn(text);
			text = "delete from FF";
			sqlQuery_Conn.execQuery_conn(text);
			this.AbrirFormEnPanel(new frmEliminar1Producto());
		}

		// Token: 0x060013B8 RID: 5048 RVA: 0x00181FEC File Offset: 0x001803EC
		private void Button2_Click(object sender, EventArgs e)
		{
			this.btnUsuariosyPerfiles.BackColor = SystemColors.InactiveCaption;
			this.Parametros.BackColor = SystemColors.InactiveCaption;
			this.BtnServerConfig.BackColor = SystemColors.InactiveCaption;
			this.BtnAutoFactura.BackColor = SystemColors.InactiveCaption;
			this.btnTablas.BackColor = SystemColors.InactiveCaption;
			this.BtnLicencia.BackColor = SystemColors.InactiveCaption;
			this.btnEmail.BackColor = SystemColors.ActiveCaption;
			this.btnEmpresa.BackColor = SystemColors.InactiveCaption;
			this.PanelContenedorForms.Visible = false;
			this.Panel1.Visible = false;
			MyProject.Forms.frmEmail.MdiParent = this;
			MyProject.Forms.frmEmail.Show();
		}

		// Token: 0x060013B9 RID: 5049 RVA: 0x001820C0 File Offset: 0x001804C0
		private void btnUpdater_Click(object sender, EventArgs e)
		{
			this.btnUsuariosyPerfiles.BackColor = SystemColors.InactiveCaption;
			this.Parametros.BackColor = SystemColors.InactiveCaption;
			this.BtnServerConfig.BackColor = SystemColors.InactiveCaption;
			this.BtnAutoFactura.BackColor = SystemColors.InactiveCaption;
			this.btnTablas.BackColor = SystemColors.InactiveCaption;
			this.BtnLicencia.BackColor = SystemColors.InactiveCaption;
			this.btnEmail.BackColor = SystemColors.ActiveCaption;
			this.PanelContenedorForms.Visible = false;
			this.Panel1.Visible = false;
			MyProject.Forms.frmAutoUpdate.MdiParent = this;
			MyProject.Forms.frmAutoUpdate.Show();
		}

		// Token: 0x060013BA RID: 5050 RVA: 0x00182180 File Offset: 0x00180580
		private void btnReImprimirTickets_Click(object sender, EventArgs e)
		{
			this.PanelContenedorForms.Controls.Clear();
			this.btnEliminarProductos.BackColor = SystemColors.ActiveCaption;
			this.btnEliminacionMasiva.BackColor = SystemColors.ActiveCaption;
			this.BtnModificar1Ticket.BackColor = SystemColors.ActiveCaption;
			this.BtnModificarTurnos.BackColor = SystemColors.ActiveCaption;
			this.BtnReportes.BackColor = SystemColors.ActiveCaption;
			this.btnPanico.BackColor = SystemColors.ActiveCaption;
			this.BtnBitacora.BackColor = SystemColors.ActiveCaption;
			this.btnConfiguracion.BackColor = SystemColors.ActiveCaption;
			this.BtnRespaldar.BackColor = SystemColors.ActiveCaption;
			this.btnEliminaYRemplaza.BackColor = SystemColors.ActiveCaption;
			this.btnRemplazarProductos.BackColor = SystemColors.ActiveCaption;
			this.btnReImprimirTickets.BackColor = SystemColors.InactiveCaption;
			this.PanelContenedorForms.Visible = true;
			this.Panel1.Visible = true;
			SqlQuery sqlQuery = new SqlQuery();
			string text = "Update Movtoscaja set pagodepropina=0 where pagodepropina is null";
			sqlQuery.execQuery(text);
			text = "delete from chequespagos where folio in ( select folio from cheques where numcheque=0)";
			sqlQuery.execQuery(text);
			text = "delete from cheqdet where foliodet in ( select folio from cheques where numcheque=0)";
			sqlQuery.execQuery(text);
			text = "delete from cheques where numcheque=0";
			sqlQuery.execQuery(text);
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			text = "delete from F";
			sqlQuery_Conn.execQuery_conn(text);
			text = "delete from FF";
			sqlQuery_Conn.execQuery_conn(text);
			this.AbrirFormEnPanel(new frmImprimir_Tickets());
		}

		// Token: 0x060013BB RID: 5051 RVA: 0x001822F4 File Offset: 0x001806F4
		private void btnEmpresa_Click(object sender, EventArgs e)
		{
			this.btnUsuariosyPerfiles.BackColor = SystemColors.InactiveCaption;
			this.Parametros.BackColor = SystemColors.InactiveCaption;
			this.BtnServerConfig.BackColor = SystemColors.InactiveCaption;
			this.BtnAutoFactura.BackColor = SystemColors.InactiveCaption;
			this.btnTablas.BackColor = SystemColors.InactiveCaption;
			this.BtnLicencia.BackColor = SystemColors.InactiveCaption;
			this.btnEmail.BackColor = SystemColors.InactiveCaption;
			this.btnEmpresa.BackColor = SystemColors.ActiveCaption;
			this.PanelContenedorForms.Visible = false;
			this.Panel1.Visible = false;
			MyProject.Forms.frmDatosEmpresa.MdiParent = this;
			MyProject.Forms.frmDatosEmpresa.Show();
		}

		// Token: 0x060013BC RID: 5052 RVA: 0x001823C8 File Offset: 0x001807C8
		private void main_FormClosing(object sender, FormClosingEventArgs e)
		{
			bool flag = this.keyPressAltF4;
			if (flag)
			{
				this.keyPressAltF4 = false;
				e.Cancel = true;
			}
		}

		// Token: 0x060013BD RID: 5053 RVA: 0x001823F4 File Offset: 0x001807F4
		private void main_KeyUp(object sender, KeyEventArgs e)
		{
			this.keyPressAltF4 = false;
			bool alt = e.Alt;
			if (alt)
			{
				bool flag = e.KeyCode == Keys.F4;
				if (flag)
				{
					e.Handled = true;
					e = null;
					this.keyPressAltF4 = true;
				}
			}
		}

		// Token: 0x060013BE RID: 5054 RVA: 0x000020A9 File Offset: 0x000004A9
		private void ToolTip1_Popup(object sender, PopupEventArgs e)
		{
		}

		// Token: 0x060013BF RID: 5055 RVA: 0x000020A9 File Offset: 0x000004A9
		private void BtnCambiarPassword_Click_1(object sender, EventArgs e)
		{
		}

		// Token: 0x060013C0 RID: 5056 RVA: 0x0000BC9A File Offset: 0x0000A09A
		private void Button2_Click_1(object sender, EventArgs e)
		{
			this.PanelContenedorForms.Visible = false;
			this.Panel1.Visible = false;
		}

		// Token: 0x1700081E RID: 2078
		// (get) Token: 0x060013C3 RID: 5059 RVA: 0x0000BCB7 File Offset: 0x0000A0B7
		// (set) Token: 0x060013C4 RID: 5060 RVA: 0x0000BCC1 File Offset: 0x0000A0C1
		private MenuStrip _mainMenu;
		internal virtual MenuStrip mainMenu
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700081F RID: 2079
		// (get) Token: 0x060013C5 RID: 5061 RVA: 0x0000BCCA File Offset: 0x0000A0CA
		// (set) Token: 0x060013C6 RID: 5062 RVA: 0x00186228 File Offset: 0x00184628
		private ToolStripMenuItem _ConfiguracionToolStripMenuItem;
		internal virtual ToolStripMenuItem ConfiguracionToolStripMenuItem
		{
			[CompilerGenerated]
			get
			{
				return this._ConfiguracionToolStripMenuItem;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.ConfiguracionToolStripMenuItem_Click);
				ToolStripMenuItem toolStripMenuItem = this._ConfiguracionToolStripMenuItem;
				if (toolStripMenuItem != null)
				{
					toolStripMenuItem.Click -= eventHandler;
				}
				this._ConfiguracionToolStripMenuItem = value;
				toolStripMenuItem = this._ConfiguracionToolStripMenuItem;
				if (toolStripMenuItem != null)
				{
					toolStripMenuItem.Click += eventHandler;
				}
			}
		}

		// Token: 0x17000820 RID: 2080
		// (get) Token: 0x060013C7 RID: 5063 RVA: 0x0000BCD4 File Offset: 0x0000A0D4
		// (set) Token: 0x060013C8 RID: 5064 RVA: 0x0018626C File Offset: 0x0018466C
		private ToolStripMenuItem _ServidorToolStripMenuItem;
		internal virtual ToolStripMenuItem ServidorToolStripMenuItem
		{
			[CompilerGenerated]
			get
			{
				return this._ServidorToolStripMenuItem;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.ServidorToolStripMenuItem_Click);
				ToolStripMenuItem toolStripMenuItem = this._ServidorToolStripMenuItem;
				if (toolStripMenuItem != null)
				{
					toolStripMenuItem.Click -= eventHandler;
				}
				this._ServidorToolStripMenuItem = value;
				toolStripMenuItem = this._ServidorToolStripMenuItem;
				if (toolStripMenuItem != null)
				{
					toolStripMenuItem.Click += eventHandler;
				}
			}
		}

		// Token: 0x17000821 RID: 2081
		// (get) Token: 0x060013C9 RID: 5065 RVA: 0x0000BCDE File Offset: 0x0000A0DE
		// (set) Token: 0x060013CA RID: 5066 RVA: 0x0000BCE8 File Offset: 0x0000A0E8
		private Panel _PanelMenuModulo;
		internal virtual Panel PanelMenuModulo
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000822 RID: 2082
		// (get) Token: 0x060013CB RID: 5067 RVA: 0x0000BCF1 File Offset: 0x0000A0F1
		// (set) Token: 0x060013CC RID: 5068 RVA: 0x001862B0 File Offset: 0x001846B0
		private Button _BtnRespaldar;
		internal virtual Button BtnRespaldar
		{
			[CompilerGenerated]
			get
			{
				return this._BtnRespaldar;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.BtnRespaldar_Click);
				Button button = this._BtnRespaldar;
				if (button != null)
				{
					button.Click -= eventHandler;
				}
				this._BtnRespaldar = value;
				button = this._BtnRespaldar;
				if (button != null)
				{
					button.Click += eventHandler;
				}
			}
		}

		// Token: 0x17000823 RID: 2083
		// (get) Token: 0x060013CD RID: 5069 RVA: 0x0000BCFB File Offset: 0x0000A0FB
		// (set) Token: 0x060013CE RID: 5070 RVA: 0x001862F4 File Offset: 0x001846F4
		private Button _btnSalir;
		internal virtual Button btnSalir
		{
			[CompilerGenerated]
			get
			{
				return this._btnSalir;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.btnSalir_Click);
				Button button = this._btnSalir;
				if (button != null)
				{
					button.Click -= eventHandler;
				}
				this._btnSalir = value;
				button = this._btnSalir;
				if (button != null)
				{
					button.Click += eventHandler;
				}
			}
		}

		// Token: 0x17000824 RID: 2084
		// (get) Token: 0x060013CF RID: 5071 RVA: 0x0000BD05 File Offset: 0x0000A105
		// (set) Token: 0x060013D0 RID: 5072 RVA: 0x0000BD0F File Offset: 0x0000A10F
		private Panel _PanelConfiguracion;
		internal virtual Panel PanelConfiguracion
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000825 RID: 2085
		// (get) Token: 0x060013D1 RID: 5073 RVA: 0x0000BD18 File Offset: 0x0000A118
		// (set) Token: 0x060013D2 RID: 5074 RVA: 0x00186338 File Offset: 0x00184738
		private Button _btnConfiguracion;
		internal virtual Button btnConfiguracion
		{
			[CompilerGenerated]
			get
			{
				return this._btnConfiguracion;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.btnConfiguracion_Click);
				Button button = this._btnConfiguracion;
				if (button != null)
				{
					button.Click -= eventHandler;
				}
				this._btnConfiguracion = value;
				button = this._btnConfiguracion;
				if (button != null)
				{
					button.Click += eventHandler;
				}
			}
		}

		// Token: 0x17000826 RID: 2086
		// (get) Token: 0x060013D3 RID: 5075 RVA: 0x0000BD22 File Offset: 0x0000A122
		// (set) Token: 0x060013D4 RID: 5076 RVA: 0x0018637C File Offset: 0x0018477C
		private Button _BtnServerConfig;
		internal virtual Button BtnServerConfig
		{
			[CompilerGenerated]
			get
			{
				return this._BtnServerConfig;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.BtnServerConfig_Click);
				Button button = this._BtnServerConfig;
				if (button != null)
				{
					button.Click -= eventHandler;
				}
				this._BtnServerConfig = value;
				button = this._BtnServerConfig;
				if (button != null)
				{
					button.Click += eventHandler;
				}
			}
		}

		// Token: 0x17000827 RID: 2087
		// (get) Token: 0x060013D5 RID: 5077 RVA: 0x0000BD2C File Offset: 0x0000A12C
		// (set) Token: 0x060013D6 RID: 5078 RVA: 0x001863C0 File Offset: 0x001847C0
		private Button _btnTablas;
		internal virtual Button btnTablas
		{
			[CompilerGenerated]
			get
			{
				return this._btnTablas;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.btnTablas_Click);
				Button button = this._btnTablas;
				if (button != null)
				{
					button.Click -= eventHandler;
				}
				this._btnTablas = value;
				button = this._btnTablas;
				if (button != null)
				{
					button.Click += eventHandler;
				}
			}
		}

		// Token: 0x17000828 RID: 2088
		// (get) Token: 0x060013D7 RID: 5079 RVA: 0x0000BD36 File Offset: 0x0000A136
		// (set) Token: 0x060013D8 RID: 5080 RVA: 0x00186404 File Offset: 0x00184804
		private Button _BtnLicencia;
		internal virtual Button BtnLicencia
		{
			[CompilerGenerated]
			get
			{
				return this._BtnLicencia;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.BtnLicencia_Click);
				Button button = this._BtnLicencia;
				if (button != null)
				{
					button.Click -= eventHandler;
				}
				this._BtnLicencia = value;
				button = this._BtnLicencia;
				if (button != null)
				{
					button.Click += eventHandler;
				}
			}
		}

		// Token: 0x17000829 RID: 2089
		// (get) Token: 0x060013D9 RID: 5081 RVA: 0x0000BD40 File Offset: 0x0000A140
		// (set) Token: 0x060013DA RID: 5082 RVA: 0x00186448 File Offset: 0x00184848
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

		// Token: 0x1700082A RID: 2090
		// (get) Token: 0x060013DB RID: 5083 RVA: 0x0000BD4A File Offset: 0x0000A14A
		// (set) Token: 0x060013DC RID: 5084 RVA: 0x0000BD54 File Offset: 0x0000A154
		private Panel _Panel1;
		internal virtual Panel Panel1
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700082B RID: 2091
		// (get) Token: 0x060013DD RID: 5085 RVA: 0x0000BD5D File Offset: 0x0000A15D
		// (set) Token: 0x060013DE RID: 5086 RVA: 0x0000BD67 File Offset: 0x0000A167
		private Panel _PanelContenedorForms;
		internal virtual Panel PanelContenedorForms
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700082C RID: 2092
		// (get) Token: 0x060013DF RID: 5087 RVA: 0x0000BD70 File Offset: 0x0000A170
		// (set) Token: 0x060013E0 RID: 5088 RVA: 0x0018648C File Offset: 0x0018488C
		private Button _BtnBitacora;
		internal virtual Button BtnBitacora
		{
			[CompilerGenerated]
			get
			{
				return this._BtnBitacora;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.BtnBitacora_Click_1);
				Button button = this._BtnBitacora;
				if (button != null)
				{
					button.Click -= eventHandler;
				}
				this._BtnBitacora = value;
				button = this._BtnBitacora;
				if (button != null)
				{
					button.Click += eventHandler;
				}
			}
		}

		// Token: 0x1700082D RID: 2093
		// (get) Token: 0x060013E1 RID: 5089 RVA: 0x0000BD7A File Offset: 0x0000A17A
		// (set) Token: 0x060013E2 RID: 5090 RVA: 0x001864D0 File Offset: 0x001848D0
		private Button _BtnAutoFactura;
		internal virtual Button BtnAutoFactura
		{
			[CompilerGenerated]
			get
			{
				return this._BtnAutoFactura;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.BtnAutoFactura_Click);
				Button button = this._BtnAutoFactura;
				if (button != null)
				{
					button.Click -= eventHandler;
				}
				this._BtnAutoFactura = value;
				button = this._BtnAutoFactura;
				if (button != null)
				{
					button.Click += eventHandler;
				}
			}
		}

		// Token: 0x1700082E RID: 2094
		// (get) Token: 0x060013E3 RID: 5091 RVA: 0x0000BD84 File Offset: 0x0000A184
		// (set) Token: 0x060013E4 RID: 5092 RVA: 0x00186514 File Offset: 0x00184914
		private Button _btnPanico;
		internal virtual Button btnPanico
		{
			[CompilerGenerated]
			get
			{
				return this._btnPanico;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.btnPanico_Click);
				Button button = this._btnPanico;
				if (button != null)
				{
					button.Click -= eventHandler;
				}
				this._btnPanico = value;
				button = this._btnPanico;
				if (button != null)
				{
					button.Click += eventHandler;
				}
			}
		}

		// Token: 0x1700082F RID: 2095
		// (get) Token: 0x060013E5 RID: 5093 RVA: 0x0000BD8E File Offset: 0x0000A18E
		// (set) Token: 0x060013E6 RID: 5094 RVA: 0x00186558 File Offset: 0x00184958
		private Button _BtnReportes;
		internal virtual Button BtnReportes
		{
			[CompilerGenerated]
			get
			{
				return this._BtnReportes;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.BtnReportes_Click);
				Button button = this._BtnReportes;
				if (button != null)
				{
					button.Click -= eventHandler;
				}
				this._BtnReportes = value;
				button = this._BtnReportes;
				if (button != null)
				{
					button.Click += eventHandler;
				}
			}
		}

		// Token: 0x17000830 RID: 2096
		// (get) Token: 0x060013E7 RID: 5095 RVA: 0x0000BD98 File Offset: 0x0000A198
		// (set) Token: 0x060013E8 RID: 5096 RVA: 0x0018659C File Offset: 0x0018499C
		private Button _Parametros;
		internal virtual Button Parametros
		{
			[CompilerGenerated]
			get
			{
				return this._Parametros;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.Parametros_Click);
				Button button = this._Parametros;
				if (button != null)
				{
					button.Click -= eventHandler;
				}
				this._Parametros = value;
				button = this._Parametros;
				if (button != null)
				{
					button.Click += eventHandler;
				}
			}
		}

		// Token: 0x17000831 RID: 2097
		// (get) Token: 0x060013E9 RID: 5097 RVA: 0x0000BDA2 File Offset: 0x0000A1A2
		// (set) Token: 0x060013EA RID: 5098 RVA: 0x001865E0 File Offset: 0x001849E0
		private Button _btnUsuariosyPerfiles;
		internal virtual Button btnUsuariosyPerfiles
		{
			[CompilerGenerated]
			get
			{
				return this._btnUsuariosyPerfiles;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.btnUsuariosyPerfiles_Click);
				Button button = this._btnUsuariosyPerfiles;
				if (button != null)
				{
					button.Click -= eventHandler;
				}
				this._btnUsuariosyPerfiles = value;
				button = this._btnUsuariosyPerfiles;
				if (button != null)
				{
					button.Click += eventHandler;
				}
			}
		}

		// Token: 0x17000832 RID: 2098
		// (get) Token: 0x060013EB RID: 5099 RVA: 0x0000BDAC File Offset: 0x0000A1AC
		// (set) Token: 0x060013EC RID: 5100 RVA: 0x00186624 File Offset: 0x00184A24
		private Button _BtnCambiarPassword;
		internal virtual Button BtnCambiarPassword
		{
			[CompilerGenerated]
			get
			{
				return this._BtnCambiarPassword;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.BtnCambiarPassword_Click_1);
				Button button = this._BtnCambiarPassword;
				if (button != null)
				{
					button.Click -= eventHandler;
				}
				this._BtnCambiarPassword = value;
				button = this._BtnCambiarPassword;
				if (button != null)
				{
					button.Click += eventHandler;
				}
			}
		}

		// Token: 0x17000833 RID: 2099
		// (get) Token: 0x060013ED RID: 5101 RVA: 0x0000BDB6 File Offset: 0x0000A1B6
		// (set) Token: 0x060013EE RID: 5102 RVA: 0x00186668 File Offset: 0x00184A68
		private Button _btnRemplazarProductos;
		internal virtual Button btnRemplazarProductos
		{
			[CompilerGenerated]
			get
			{
				return this._btnRemplazarProductos;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.btnRemplazarProductos_Click);
				Button button = this._btnRemplazarProductos;
				if (button != null)
				{
					button.Click -= eventHandler;
				}
				this._btnRemplazarProductos = value;
				button = this._btnRemplazarProductos;
				if (button != null)
				{
					button.Click += eventHandler;
				}
			}
		}

		// Token: 0x17000834 RID: 2100
		// (get) Token: 0x060013EF RID: 5103 RVA: 0x0000BDC0 File Offset: 0x0000A1C0
		// (set) Token: 0x060013F0 RID: 5104 RVA: 0x0000BDCA File Offset: 0x0000A1CA
		private Label _Label1;
		internal virtual Label Label1
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000835 RID: 2101
		// (get) Token: 0x060013F1 RID: 5105 RVA: 0x0000BDD3 File Offset: 0x0000A1D3
		// (set) Token: 0x060013F2 RID: 5106 RVA: 0x0000BDDD File Offset: 0x0000A1DD
		private Panel _Panel2;
		internal virtual Panel Panel2
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000836 RID: 2102
		// (get) Token: 0x060013F3 RID: 5107 RVA: 0x0000BDE6 File Offset: 0x0000A1E6
		// (set) Token: 0x060013F4 RID: 5108 RVA: 0x0000BDF0 File Offset: 0x0000A1F0
		private Label _lblIdrevision;
		internal virtual Label lblIdrevision
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000837 RID: 2103
		// (get) Token: 0x060013F5 RID: 5109 RVA: 0x0000BDF9 File Offset: 0x0000A1F9
		// (set) Token: 0x060013F6 RID: 5110 RVA: 0x0000BE03 File Offset: 0x0000A203
		private Label _Label3;
		internal virtual Label Label3
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000838 RID: 2104
		// (get) Token: 0x060013F7 RID: 5111 RVA: 0x0000BE0C File Offset: 0x0000A20C
		// (set) Token: 0x060013F8 RID: 5112 RVA: 0x0000BE16 File Offset: 0x0000A216
		private Label _Label2;
		internal virtual Label Label2
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000839 RID: 2105
		// (get) Token: 0x060013F9 RID: 5113 RVA: 0x0000BE1F File Offset: 0x0000A21F
		// (set) Token: 0x060013FA RID: 5114 RVA: 0x0000BE29 File Offset: 0x0000A229
		private Label _lblInstancia;
		internal virtual Label lblInstancia
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700083A RID: 2106
		// (get) Token: 0x060013FB RID: 5115 RVA: 0x0000BE32 File Offset: 0x0000A232
		// (set) Token: 0x060013FC RID: 5116 RVA: 0x0000BE3C File Offset: 0x0000A23C
		private Label _Label5;
		internal virtual Label Label5
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700083B RID: 2107
		// (get) Token: 0x060013FD RID: 5117 RVA: 0x0000BE45 File Offset: 0x0000A245
		// (set) Token: 0x060013FE RID: 5118 RVA: 0x0000BE4F File Offset: 0x0000A24F
		private Label _lblUsuariosql;
		internal virtual Label lblUsuariosql
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700083C RID: 2108
		// (get) Token: 0x060013FF RID: 5119 RVA: 0x0000BE58 File Offset: 0x0000A258
		// (set) Token: 0x06001400 RID: 5120 RVA: 0x0000BE62 File Offset: 0x0000A262
		private Label _lblpasswordsql;
		internal virtual Label lblpasswordsql
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700083D RID: 2109
		// (get) Token: 0x06001401 RID: 5121 RVA: 0x0000BE6B File Offset: 0x0000A26B
		// (set) Token: 0x06001402 RID: 5122 RVA: 0x0000BE75 File Offset: 0x0000A275
		private Label _lblidlic;
		internal virtual Label lblidlic
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700083E RID: 2110
		// (get) Token: 0x06001403 RID: 5123 RVA: 0x0000BE7E File Offset: 0x0000A27E
		// (set) Token: 0x06001404 RID: 5124 RVA: 0x0000BE88 File Offset: 0x0000A288
		private Label _Empresa;
		internal virtual Label Empresa
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700083F RID: 2111
		// (get) Token: 0x06001405 RID: 5125 RVA: 0x0000BE91 File Offset: 0x0000A291
		// (set) Token: 0x06001406 RID: 5126 RVA: 0x0000BE9B File Offset: 0x0000A29B
		private Label _Label4;
		internal virtual Label Label4
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000840 RID: 2112
		// (get) Token: 0x06001407 RID: 5127 RVA: 0x0000BEA4 File Offset: 0x0000A2A4
		// (set) Token: 0x06001408 RID: 5128 RVA: 0x001866AC File Offset: 0x00184AAC
		private Button _BtnModificar1Ticket;
		internal virtual Button BtnModificar1Ticket
		{
			[CompilerGenerated]
			get
			{
				return this._BtnModificar1Ticket;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.BtnModificar1Ticket_Click_1);
				Button button = this._BtnModificar1Ticket;
				if (button != null)
				{
					button.Click -= eventHandler;
				}
				this._BtnModificar1Ticket = value;
				button = this._BtnModificar1Ticket;
				if (button != null)
				{
					button.Click += eventHandler;
				}
			}
		}

		// Token: 0x17000841 RID: 2113
		// (get) Token: 0x06001409 RID: 5129 RVA: 0x0000BEAE File Offset: 0x0000A2AE
		// (set) Token: 0x0600140A RID: 5130 RVA: 0x001866F0 File Offset: 0x00184AF0
		private Button _btnEliminacionMasiva;
		internal virtual Button btnEliminacionMasiva
		{
			[CompilerGenerated]
			get
			{
				return this._btnEliminacionMasiva;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.btnEliminacionMasiva_Click_1);
				Button button = this._btnEliminacionMasiva;
				if (button != null)
				{
					button.Click -= eventHandler;
				}
				this._btnEliminacionMasiva = value;
				button = this._btnEliminacionMasiva;
				if (button != null)
				{
					button.Click += eventHandler;
				}
			}
		}

		// Token: 0x17000842 RID: 2114
		// (get) Token: 0x0600140B RID: 5131 RVA: 0x0000BEB8 File Offset: 0x0000A2B8
		// (set) Token: 0x0600140C RID: 5132 RVA: 0x00186734 File Offset: 0x00184B34
		private Button _btnEliminarProductos;
		internal virtual Button btnEliminarProductos
		{
			[CompilerGenerated]
			get
			{
				return this._btnEliminarProductos;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.btnEliminarProductos_Click_1);
				Button button = this._btnEliminarProductos;
				if (button != null)
				{
					button.Click -= eventHandler;
				}
				this._btnEliminarProductos = value;
				button = this._btnEliminarProductos;
				if (button != null)
				{
					button.Click += eventHandler;
				}
			}
		}

		// Token: 0x17000843 RID: 2115
		// (get) Token: 0x0600140D RID: 5133 RVA: 0x0000BEC2 File Offset: 0x0000A2C2
		// (set) Token: 0x0600140E RID: 5134 RVA: 0x00186778 File Offset: 0x00184B78
		private Button _BtnModificarTurnos;
		internal virtual Button BtnModificarTurnos
		{
			[CompilerGenerated]
			get
			{
				return this._BtnModificarTurnos;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.BtnModificarTurnos_Click_1);
				Button button = this._BtnModificarTurnos;
				if (button != null)
				{
					button.Click -= eventHandler;
				}
				this._BtnModificarTurnos = value;
				button = this._BtnModificarTurnos;
				if (button != null)
				{
					button.Click += eventHandler;
				}
			}
		}

		// Token: 0x17000844 RID: 2116
		// (get) Token: 0x0600140F RID: 5135 RVA: 0x0000BECC File Offset: 0x0000A2CC
		// (set) Token: 0x06001410 RID: 5136 RVA: 0x001867BC File Offset: 0x00184BBC
		private Button _btnEliminaYRemplaza;
		internal virtual Button btnEliminaYRemplaza
		{
			[CompilerGenerated]
			get
			{
				return this._btnEliminaYRemplaza;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.btnEliminaYRemplaza_Click);
				Button button = this._btnEliminaYRemplaza;
				if (button != null)
				{
					button.Click -= eventHandler;
				}
				this._btnEliminaYRemplaza = value;
				button = this._btnEliminaYRemplaza;
				if (button != null)
				{
					button.Click += eventHandler;
				}
			}
		}

		// Token: 0x17000845 RID: 2117
		// (get) Token: 0x06001411 RID: 5137 RVA: 0x0000BED6 File Offset: 0x0000A2D6
		// (set) Token: 0x06001412 RID: 5138 RVA: 0x00186800 File Offset: 0x00184C00
		private Button _btnEmail;
		internal virtual Button btnEmail
		{
			[CompilerGenerated]
			get
			{
				return this._btnEmail;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.Button2_Click);
				Button button = this._btnEmail;
				if (button != null)
				{
					button.Click -= eventHandler;
				}
				this._btnEmail = value;
				button = this._btnEmail;
				if (button != null)
				{
					button.Click += eventHandler;
				}
			}
		}

		// Token: 0x17000846 RID: 2118
		// (get) Token: 0x06001413 RID: 5139 RVA: 0x0000BEE0 File Offset: 0x0000A2E0
		// (set) Token: 0x06001414 RID: 5140 RVA: 0x0000BEEA File Offset: 0x0000A2EA
		private Label _lblNombreUsuario;
		internal virtual Label lblNombreUsuario
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000847 RID: 2119
		// (get) Token: 0x06001415 RID: 5141 RVA: 0x0000BEF3 File Offset: 0x0000A2F3
		// (set) Token: 0x06001416 RID: 5142 RVA: 0x0000BEFD File Offset: 0x0000A2FD
		private Label _Label7;
		internal virtual Label Label7
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000848 RID: 2120
		// (get) Token: 0x06001417 RID: 5143 RVA: 0x0000BF06 File Offset: 0x0000A306
		// (set) Token: 0x06001418 RID: 5144 RVA: 0x00186844 File Offset: 0x00184C44
		private Button _btnUpdater;
		internal virtual Button btnUpdater
		{
			[CompilerGenerated]
			get
			{
				return this._btnUpdater;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.btnUpdater_Click);
				Button button = this._btnUpdater;
				if (button != null)
				{
					button.Click -= eventHandler;
				}
				this._btnUpdater = value;
				button = this._btnUpdater;
				if (button != null)
				{
					button.Click += eventHandler;
				}
			}
		}

		// Token: 0x17000849 RID: 2121
		// (get) Token: 0x06001419 RID: 5145 RVA: 0x0000BF10 File Offset: 0x0000A310
		// (set) Token: 0x0600141A RID: 5146 RVA: 0x0000BF1A File Offset: 0x0000A31A
		private Label _lbldatasource;
		internal virtual Label lbldatasource
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700084A RID: 2122
		// (get) Token: 0x0600141B RID: 5147 RVA: 0x0000BF23 File Offset: 0x0000A323
		// (set) Token: 0x0600141C RID: 5148 RVA: 0x0000BF2D File Offset: 0x0000A32D
		private Label _lblnombreconn_basedatos;
		internal virtual Label lblnombreconn_basedatos
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700084B RID: 2123
		// (get) Token: 0x0600141D RID: 5149 RVA: 0x0000BF36 File Offset: 0x0000A336
		// (set) Token: 0x0600141E RID: 5150 RVA: 0x0000BF40 File Offset: 0x0000A340
		private Label _lblnombre_dbo_modulo;
		internal virtual Label lblnombre_dbo_modulo
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700084C RID: 2124
		// (get) Token: 0x0600141F RID: 5151 RVA: 0x0000BF49 File Offset: 0x0000A349
		// (set) Token: 0x06001420 RID: 5152 RVA: 0x00186888 File Offset: 0x00184C88
		private Button _btnReImprimirTickets;
		internal virtual Button btnReImprimirTickets
		{
			[CompilerGenerated]
			get
			{
				return this._btnReImprimirTickets;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.btnReImprimirTickets_Click);
				Button button = this._btnReImprimirTickets;
				if (button != null)
				{
					button.Click -= eventHandler;
				}
				this._btnReImprimirTickets = value;
				button = this._btnReImprimirTickets;
				if (button != null)
				{
					button.Click += eventHandler;
				}
			}
		}

		// Token: 0x1700084D RID: 2125
		// (get) Token: 0x06001421 RID: 5153 RVA: 0x0000BF53 File Offset: 0x0000A353
		// (set) Token: 0x06001422 RID: 5154 RVA: 0x001868CC File Offset: 0x00184CCC
		private Button _btnEmpresa;
		internal virtual Button btnEmpresa
		{
			[CompilerGenerated]
			get
			{
				return this._btnEmpresa;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.btnEmpresa_Click);
				Button button = this._btnEmpresa;
				if (button != null)
				{
					button.Click -= eventHandler;
				}
				this._btnEmpresa = value;
				button = this._btnEmpresa;
				if (button != null)
				{
					button.Click += eventHandler;
				}
			}
		}

		// Token: 0x1700084E RID: 2126
		// (get) Token: 0x06001423 RID: 5155 RVA: 0x0000BF5D File Offset: 0x0000A35D
		// (set) Token: 0x06001424 RID: 5156 RVA: 0x0000BF67 File Offset: 0x0000A367
		private Label _lblCodigo_Empresa;
		internal virtual Label lblCodigo_Empresa
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700084F RID: 2127
		// (get) Token: 0x06001425 RID: 5157 RVA: 0x0000BF70 File Offset: 0x0000A370
		// (set) Token: 0x06001426 RID: 5158 RVA: 0x0000BF7A File Offset: 0x0000A37A
		private Label _Label6;
		internal virtual Label Label6
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000850 RID: 2128
		// (get) Token: 0x06001427 RID: 5159 RVA: 0x0000BF83 File Offset: 0x0000A383
		// (set) Token: 0x06001428 RID: 5160 RVA: 0x0000BF8D File Offset: 0x0000A38D
		private Label _lblMainModulo;
		internal virtual Label lblMainModulo
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000851 RID: 2129
		// (get) Token: 0x06001429 RID: 5161 RVA: 0x0000BF96 File Offset: 0x0000A396
		// (set) Token: 0x0600142A RID: 5162 RVA: 0x0000BFA0 File Offset: 0x0000A3A0
		private Label _lblMainSR;
		internal virtual Label lblMainSR
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000852 RID: 2130
		// (get) Token: 0x0600142B RID: 5163 RVA: 0x0000BFA9 File Offset: 0x0000A3A9
		// (set) Token: 0x0600142C RID: 5164 RVA: 0x0000BFB3 File Offset: 0x0000A3B3
		private Label _lblrfcSR;
		internal virtual Label lblrfcSR
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000853 RID: 2131
		// (get) Token: 0x0600142D RID: 5165 RVA: 0x0000BFBC File Offset: 0x0000A3BC
		// (set) Token: 0x0600142E RID: 5166 RVA: 0x0000BFC6 File Offset: 0x0000A3C6
		private Label _lblRFIDMOD;
		internal virtual Label lblRFIDMOD
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000854 RID: 2132
		// (get) Token: 0x0600142F RID: 5167 RVA: 0x0000BFCF File Offset: 0x0000A3CF
		// (set) Token: 0x06001430 RID: 5168 RVA: 0x0000BFD9 File Offset: 0x0000A3D9
		private Label _lblCadenaSoft;
		internal virtual Label lblCadenaSoft
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000855 RID: 2133
		// (get) Token: 0x06001431 RID: 5169 RVA: 0x0000BFE2 File Offset: 0x0000A3E2
		// (set) Token: 0x06001432 RID: 5170 RVA: 0x0000BFEC File Offset: 0x0000A3EC
		private Label _lblCadenaModulo;
		internal virtual Label lblCadenaModulo
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000856 RID: 2134
		// (get) Token: 0x06001433 RID: 5171 RVA: 0x0000BFF5 File Offset: 0x0000A3F5
		// (set) Token: 0x06001434 RID: 5172 RVA: 0x00186910 File Offset: 0x00184D10
		private ToolTip _ToolTip_EliminarFolios;
		internal virtual ToolTip ToolTip_EliminarFolios
		{
			[CompilerGenerated]
			get
			{
				return this._ToolTip_EliminarFolios;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				PopupEventHandler popupEventHandler = new PopupEventHandler(this.ToolTip1_Popup);
				ToolTip toolTip = this._ToolTip_EliminarFolios;
				if (toolTip != null)
				{
					toolTip.Popup -= popupEventHandler;
				}
				this._ToolTip_EliminarFolios = value;
				toolTip = this._ToolTip_EliminarFolios;
				if (toolTip != null)
				{
					toolTip.Popup += popupEventHandler;
				}
			}
		}

		// Token: 0x17000857 RID: 2135
		// (get) Token: 0x06001435 RID: 5173 RVA: 0x0000BFFF File Offset: 0x0000A3FF
		// (set) Token: 0x06001436 RID: 5174 RVA: 0x0000C009 File Offset: 0x0000A409
		private ToolTip _ToolTip_EliminarProductos;
		internal virtual ToolTip ToolTip_EliminarProductos
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000858 RID: 2136
		// (get) Token: 0x06001437 RID: 5175 RVA: 0x0000C012 File Offset: 0x0000A412
		// (set) Token: 0x06001438 RID: 5176 RVA: 0x0000C01C File Offset: 0x0000A41C
		private ToolTip _ToolTip_SustituirProd;
		internal virtual ToolTip ToolTip_SustituirProd
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000859 RID: 2137
		// (get) Token: 0x06001439 RID: 5177 RVA: 0x0000C025 File Offset: 0x0000A425
		// (set) Token: 0x0600143A RID: 5178 RVA: 0x0000C02F File Offset: 0x0000A42F
		private ToolTip _ToolTip_EliminaRempllaza;
		internal virtual ToolTip ToolTip_EliminaRempllaza
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700085A RID: 2138
		// (get) Token: 0x0600143B RID: 5179 RVA: 0x0000C038 File Offset: 0x0000A438
		// (set) Token: 0x0600143C RID: 5180 RVA: 0x0000C042 File Offset: 0x0000A442
		private ToolTip _ToolTip_ModificarTikcet;
		internal virtual ToolTip ToolTip_ModificarTikcet
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700085B RID: 2139
		// (get) Token: 0x0600143D RID: 5181 RVA: 0x0000C04B File Offset: 0x0000A44B
		// (set) Token: 0x0600143E RID: 5182 RVA: 0x0000C055 File Offset: 0x0000A455
		private Label _Label8;
		internal virtual Label Label8
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700085C RID: 2140
		// (get) Token: 0x0600143F RID: 5183 RVA: 0x0000C05E File Offset: 0x0000A45E
		// (set) Token: 0x06001440 RID: 5184 RVA: 0x0000C068 File Offset: 0x0000A468
		private PictureBox _FondoPantalla;
		internal virtual PictureBox FondoPantalla
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700085D RID: 2141
		// (get) Token: 0x06001441 RID: 5185 RVA: 0x0000C071 File Offset: 0x0000A471
		// (set) Token: 0x06001442 RID: 5186 RVA: 0x00186954 File Offset: 0x00184D54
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
				EventHandler eventHandler = new EventHandler(this.Button2_Click_1);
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

		// Token: 0x040008C1 RID: 2241
		private MySqlConnection MySqlConRemoto;

		// Token: 0x040008C2 RID: 2242
		private MySqlCommand MySqlCmdRemoto;

		// Token: 0x040008C3 RID: 2243
		private MySqlDataReader MySqlDRremoto;

		// Token: 0x040008C4 RID: 2244
		private string strMySqlConnection;

		// Token: 0x040008C5 RID: 2245
		private bool keyPressAltF4;

		// Token: 0x040008C6 RID: 2246
		private string stringReader;

		// Token: 0x040008C7 RID: 2247
		private const int CP_NOCLOSE_BUTTON = 512;
	}
}









