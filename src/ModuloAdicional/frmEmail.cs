using System;
using System.ComponentModel;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Net;
using System.Net.Mail;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using ModuloAdicional.My;

namespace ModuloAdicional
{
	// Token: 0x0200001B RID: 27
	[DesignerGenerated]
	public partial class frmEmail : Form
	{
		// Token: 0x060009A1 RID: 2465 RVA: 0x00006E34 File Offset: 0x00005234
		public frmEmail()
		{
			base.Load += this.frmEmail_Load;
			this.InitializeComponent();
			Theme.Apply(this);
		}

		// Token: 0x1700040E RID: 1038
		// (get) Token: 0x060009A4 RID: 2468 RVA: 0x00006E54 File Offset: 0x00005254
		// (set) Token: 0x060009A5 RID: 2469 RVA: 0x00006E5E File Offset: 0x0000525E
		private Panel _Panel1;
		internal virtual Panel Panel1
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700040F RID: 1039
		// (get) Token: 0x060009A6 RID: 2470 RVA: 0x00006E67 File Offset: 0x00005267
		// (set) Token: 0x060009A7 RID: 2471 RVA: 0x00006E71 File Offset: 0x00005271
		private Label _Label1;
		internal virtual Label Label1
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000410 RID: 1040
		// (get) Token: 0x060009A8 RID: 2472 RVA: 0x00006E7A File Offset: 0x0000527A
		// (set) Token: 0x060009A9 RID: 2473 RVA: 0x00006E84 File Offset: 0x00005284
		private Label _Label2;
		internal virtual Label Label2
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000411 RID: 1041
		// (get) Token: 0x060009AA RID: 2474 RVA: 0x00006E8D File Offset: 0x0000528D
		// (set) Token: 0x060009AB RID: 2475 RVA: 0x00006E97 File Offset: 0x00005297
		private Label _Label3;
		internal virtual Label Label3
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000412 RID: 1042
		// (get) Token: 0x060009AC RID: 2476 RVA: 0x00006EA0 File Offset: 0x000052A0
		// (set) Token: 0x060009AD RID: 2477 RVA: 0x00006EAA File Offset: 0x000052AA
		private Label _Label4;
		internal virtual Label Label4
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000413 RID: 1043
		// (get) Token: 0x060009AE RID: 2478 RVA: 0x00006EB3 File Offset: 0x000052B3
		// (set) Token: 0x060009AF RID: 2479 RVA: 0x00006EBD File Offset: 0x000052BD
		private Label _Label5;
		internal virtual Label Label5
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000414 RID: 1044
		// (get) Token: 0x060009B0 RID: 2480 RVA: 0x00006EC6 File Offset: 0x000052C6
		// (set) Token: 0x060009B1 RID: 2481 RVA: 0x00006ED0 File Offset: 0x000052D0
		private CheckBox _CheckBox1;
		internal virtual CheckBox CheckBox1
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000415 RID: 1045
		// (get) Token: 0x060009B2 RID: 2482 RVA: 0x00006ED9 File Offset: 0x000052D9
		// (set) Token: 0x060009B3 RID: 2483 RVA: 0x00006EE3 File Offset: 0x000052E3
		private Label _Label6;
		internal virtual Label Label6
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000416 RID: 1046
		// (get) Token: 0x060009B4 RID: 2484 RVA: 0x00006EEC File Offset: 0x000052EC
		// (set) Token: 0x060009B5 RID: 2485 RVA: 0x00006EF6 File Offset: 0x000052F6
		private TextBox _txtWebmail;
		internal virtual TextBox txtWebmail
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000417 RID: 1047
		// (get) Token: 0x060009B6 RID: 2486 RVA: 0x00006EFF File Offset: 0x000052FF
		// (set) Token: 0x060009B7 RID: 2487 RVA: 0x00006F09 File Offset: 0x00005309
		private TextBox _txtPuerto;
		internal virtual TextBox txtPuerto
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000418 RID: 1048
		// (get) Token: 0x060009B8 RID: 2488 RVA: 0x00006F12 File Offset: 0x00005312
		// (set) Token: 0x060009B9 RID: 2489 RVA: 0x00006F1C File Offset: 0x0000531C
		private TextBox _txtEmail;
		internal virtual TextBox txtEmail
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000419 RID: 1049
		// (get) Token: 0x060009BA RID: 2490 RVA: 0x00006F25 File Offset: 0x00005325
		// (set) Token: 0x060009BB RID: 2491 RVA: 0x000ECA94 File Offset: 0x000EAE94
		private TextBox _txtPassword;
		internal virtual TextBox txtPassword
		{
			[CompilerGenerated]
			get
			{
				return this._txtPassword;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.txtPassword_TextChanged);
				EventHandler eventHandler2 = new EventHandler(this.txtPassword_Click);
				TextBox textBox = this._txtPassword;
				if (textBox != null)
				{
					textBox.TextChanged -= eventHandler;
					textBox.Click -= eventHandler2;
				}
				this._txtPassword = value;
				textBox = this._txtPassword;
				if (textBox != null)
				{
					textBox.TextChanged += eventHandler;
					textBox.Click += eventHandler2;
				}
			}
		}

		// Token: 0x1700041A RID: 1050
		// (get) Token: 0x060009BC RID: 2492 RVA: 0x00006F2F File Offset: 0x0000532F
		// (set) Token: 0x060009BD RID: 2493 RVA: 0x000ECAF4 File Offset: 0x000EAEF4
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

		// Token: 0x1700041B RID: 1051
		// (get) Token: 0x060009BE RID: 2494 RVA: 0x00006F39 File Offset: 0x00005339
		// (set) Token: 0x060009BF RID: 2495 RVA: 0x000ECB38 File Offset: 0x000EAF38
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

		// Token: 0x1700041C RID: 1052
		// (get) Token: 0x060009C0 RID: 2496 RVA: 0x00006F43 File Offset: 0x00005343
		// (set) Token: 0x060009C1 RID: 2497 RVA: 0x00006F4D File Offset: 0x0000534D
		private TextBox _txtDestinatario;
		internal virtual TextBox txtDestinatario
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700041D RID: 1053
		// (get) Token: 0x060009C2 RID: 2498 RVA: 0x00006F56 File Offset: 0x00005356
		// (set) Token: 0x060009C3 RID: 2499 RVA: 0x00006F60 File Offset: 0x00005360
		private Label _Label7;
		internal virtual Label Label7
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x1700041E RID: 1054
		// (get) Token: 0x060009C4 RID: 2500 RVA: 0x00006F69 File Offset: 0x00005369
		// (set) Token: 0x060009C5 RID: 2501 RVA: 0x000ECB7C File Offset: 0x000EAF7C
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

		// Token: 0x1700041F RID: 1055
		// (get) Token: 0x060009C6 RID: 2502 RVA: 0x00006F73 File Offset: 0x00005373
		// (set) Token: 0x060009C7 RID: 2503 RVA: 0x00006F7D File Offset: 0x0000537D
		private PictureBox _PictureBox1;
		internal virtual PictureBox PictureBox1
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000420 RID: 1056
		// (get) Token: 0x060009C8 RID: 2504 RVA: 0x00006F86 File Offset: 0x00005386
		// (set) Token: 0x060009C9 RID: 2505 RVA: 0x000ECBC0 File Offset: 0x000EAFC0
		private CheckBox _CheckBox2;
		internal virtual CheckBox CheckBox2
		{
			[CompilerGenerated]
			get
			{
				return this._CheckBox2;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.CheckBox2_CheckedChanged);
				CheckBox checkBox = this._CheckBox2;
				if (checkBox != null)
				{
					checkBox.CheckedChanged -= eventHandler;
				}
				this._CheckBox2 = value;
				checkBox = this._CheckBox2;
				if (checkBox != null)
				{
					checkBox.CheckedChanged += eventHandler;
				}
			}
		}

		// Token: 0x17000421 RID: 1057
		// (get) Token: 0x060009CA RID: 2506 RVA: 0x00006F90 File Offset: 0x00005390
		// (set) Token: 0x060009CB RID: 2507 RVA: 0x000ECC04 File Offset: 0x000EB004
		private CheckBox _CheckBox3;
		internal virtual CheckBox CheckBox3
		{
			[CompilerGenerated]
			get
			{
				return this._CheckBox3;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.CheckBox3_CheckedChanged);
				CheckBox checkBox = this._CheckBox3;
				if (checkBox != null)
				{
					checkBox.CheckedChanged -= eventHandler;
				}
				this._CheckBox3 = value;
				checkBox = this._CheckBox3;
				if (checkBox != null)
				{
					checkBox.CheckedChanged += eventHandler;
				}
			}
		}

		// Token: 0x17000422 RID: 1058
		// (get) Token: 0x060009CC RID: 2508 RVA: 0x00006F9A File Offset: 0x0000539A
		// (set) Token: 0x060009CD RID: 2509 RVA: 0x00006FA4 File Offset: 0x000053A4
		private Label _lblServidor;
		internal virtual Label lblServidor
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000423 RID: 1059
		// (get) Token: 0x060009CE RID: 2510 RVA: 0x00006FAD File Offset: 0x000053AD
		// (set) Token: 0x060009CF RID: 2511 RVA: 0x00006FB7 File Offset: 0x000053B7
		private Label _lblPuerto;
		internal virtual Label lblPuerto
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000424 RID: 1060
		// (get) Token: 0x060009D0 RID: 2512 RVA: 0x00006FC0 File Offset: 0x000053C0
		// (set) Token: 0x060009D1 RID: 2513 RVA: 0x00006FCA File Offset: 0x000053CA
		private Label _lblemailenvio;
		internal virtual Label lblemailenvio
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000425 RID: 1061
		// (get) Token: 0x060009D2 RID: 2514 RVA: 0x00006FD3 File Offset: 0x000053D3
		// (set) Token: 0x060009D3 RID: 2515 RVA: 0x00006FDD File Offset: 0x000053DD
		private Label _lblpwd;
		internal virtual Label lblpwd
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000426 RID: 1062
		// (get) Token: 0x060009D4 RID: 2516 RVA: 0x00006FE6 File Offset: 0x000053E6
		// (set) Token: 0x060009D5 RID: 2517 RVA: 0x000ECC48 File Offset: 0x000EB048
		private CheckBox _CheckBox4;
		internal virtual CheckBox CheckBox4
		{
			[CompilerGenerated]
			get
			{
				return this._CheckBox4;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.CheckBox4_CheckedChanged);
				CheckBox checkBox = this._CheckBox4;
				if (checkBox != null)
				{
					checkBox.CheckedChanged -= eventHandler;
				}
				this._CheckBox4 = value;
				checkBox = this._CheckBox4;
				if (checkBox != null)
				{
					checkBox.CheckedChanged += eventHandler;
				}
			}
		}

		// Token: 0x17000427 RID: 1063
		// (get) Token: 0x060009D6 RID: 2518 RVA: 0x00006FF0 File Offset: 0x000053F0
		// (set) Token: 0x060009D7 RID: 2519 RVA: 0x000ECC8C File Offset: 0x000EB08C
		private CheckBox _CheckBoxActivar;
		internal virtual CheckBox CheckBoxActivar
		{
			[CompilerGenerated]
			get
			{
				return this._CheckBoxActivar;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler eventHandler = new EventHandler(this.CheckBoxActivar_CheckedChanged);
				CheckBox checkBox = this._CheckBoxActivar;
				if (checkBox != null)
				{
					checkBox.CheckedChanged -= eventHandler;
				}
				this._CheckBoxActivar = value;
				checkBox = this._CheckBoxActivar;
				if (checkBox != null)
				{
					checkBox.CheckedChanged += eventHandler;
				}
			}
		}

		// Token: 0x17000428 RID: 1064
		// (get) Token: 0x060009D8 RID: 2520 RVA: 0x00006FFA File Offset: 0x000053FA
		// (set) Token: 0x060009D9 RID: 2521 RVA: 0x00007004 File Offset: 0x00005404
		private Label _lblEncrpPassword;
		internal virtual Label lblEncrpPassword
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x17000429 RID: 1065
		// (get) Token: 0x060009DA RID: 2522 RVA: 0x0000700D File Offset: 0x0000540D
		// (set) Token: 0x060009DB RID: 2523 RVA: 0x00007017 File Offset: 0x00005417
		private Label _lblDesencriptarpwd;
		internal virtual Label lblDesencriptarpwd
		{
			get; [MethodImpl(MethodImplOptions.Synchronized)]
			set;
		}

		// Token: 0x060009DC RID: 2524 RVA: 0x00007020 File Offset: 0x00005420
		private void Button2_Click(object sender, EventArgs e)
		{
			this.lblEncrpPassword.Text = Tools.Encriptar(this.txtPassword.Text.Trim());
			this.EnvioMail();
		}

		// Token: 0x060009DD RID: 2525 RVA: 0x000ECCD0 File Offset: 0x000EB0D0
		public void EnvioMail()
		{
			MailMessage mailMessage = new MailMessage();
			SmtpClient smtpClient = new SmtpClient();
			bool flag = Operators.CompareString(this.txtWebmail.Text, "", false) == 0;
			if (flag)
			{
				Interaction.MsgBox("Ingresa el nombre del servidor!", MsgBoxStyle.OkOnly, null);
			}
			else
			{
				bool flag2 = Operators.CompareString(this.txtPuerto.Text, "", false) == 0;
				if (flag2)
				{
					Interaction.MsgBox("Ingresa el puerto del servidor!", MsgBoxStyle.OkOnly, null);
				}
				else
				{
					bool flag3 = Operators.CompareString(this.txtEmail.Text, "", false) == 0;
					if (flag3)
					{
						Interaction.MsgBox("Ingresa el correo electronico!", MsgBoxStyle.OkOnly, null);
					}
					else
					{
						bool flag4 = Operators.CompareString(this.txtDestinatario.Text, "", false) == 0;
						if (flag4)
						{
							Interaction.MsgBox("Ingresa el destinatario!", MsgBoxStyle.OkOnly, null);
						}
						else
						{
							mailMessage.From = new MailAddress(this.txtEmail.Text, "Modulo de Proyeccion", Encoding.UTF8);
							mailMessage.To.Add(this.txtDestinatario.Text);
							mailMessage.SubjectEncoding = Encoding.UTF8;
							mailMessage.Subject = "Evento Realizado";
							mailMessage.Body = "Este es un correo de prueba enviado para recibir las Alertas Automaticas";
							mailMessage.BodyEncoding = Encoding.UTF8;
							mailMessage.IsBodyHtml = true;
							mailMessage.Priority = MailPriority.High;
							smtpClient.Credentials = new NetworkCredential(this.txtEmail.Text, this.txtPassword.Text);
							smtpClient.Port = Conversions.ToInteger(this.txtPuerto.Text);
							smtpClient.Host = this.txtWebmail.Text;
							smtpClient.EnableSsl = true;
							try
							{
								smtpClient.Send(mailMessage);
								this.Button1.Enabled = true;
								Interaction.MsgBox("Correo de prueba enviado correctamente, verifica tu Bandeja de Entrada!", MsgBoxStyle.OkOnly, null);
								this.txtDestinatario.Enabled = false;
								this.txtEmail.Enabled = false;
								this.txtPassword.Enabled = false;
								this.txtPuerto.Enabled = false;
								this.txtWebmail.Enabled = false;
								this.Button2.Enabled = false;
							}
							catch (Exception ex)
							{
								Interaction.MsgBox("No pudimos conectarnos con tu servidor,revisa la configuracion.", MsgBoxStyle.OkOnly, null);
							}
						}
					}
				}
			}
		}

		// Token: 0x060009DE RID: 2526 RVA: 0x000ECF1C File Offset: 0x000EB31C
		private void Button1_Click(object sender, EventArgs e)
		{
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			string text = string.Concat(new string[]
			{
				"Update H set u='",
				Tools.Encriptar(this.txtWebmail.Text.Trim()),
				"' , v = '",
				Tools.Encriptar(this.txtPuerto.Text.Trim()),
				"', w = '",
				Tools.Encriptar(this.txtEmail.Text.Trim()),
				"', y =  '",
				this.lblEncrpPassword.Text,
				"', z='",
				Tools.Encriptar(this.txtDestinatario.Text.Trim()),
				"'"
			});
			sqlQuery_Conn.execQuery_conn(text);
			Interaction.MsgBox("Correo Almacenado para recibir las Alertas Automaticas!", MsgBoxStyle.OkOnly, null);
			base.Close();
		}

		// Token: 0x060009DF RID: 2527 RVA: 0x000ECFFC File Offset: 0x000EB3FC
		private void frmEmail_Load(object sender, EventArgs e)
		{
			this.txtDestinatario.Enabled = true;
			this.txtEmail.Enabled = true;
			this.txtPassword.Enabled = true;
			this.txtPuerto.Enabled = true;
			this.txtWebmail.Enabled = true;
			this.Button1.Enabled = false;
			this.CheckBox4.Enabled = false;
			this.txtDestinatario.Clear();
			this.txtEmail.Clear();
			this.txtPassword.Clear();
			this.txtPuerto.Clear();
			this.txtWebmail.Clear();
			this.Button1.Enabled = false;
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			this.txtWebmail.Text = this.lblServidor.Text;
			this.txtPuerto.Text = this.lblPuerto.Text;
			this.txtEmail.Text = this.lblemailenvio.Text;
			this.txtPassword.Text = this.lblpwd.Text;
			string text = "Select ab from H";
			SqlDataReader sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
			bool hasRows = sqlDataReader.HasRows;
			if (hasRows)
			{
				while (sqlDataReader.Read())
				{
					string text2 = Tools.Desencriptar(sqlDataReader[0].ToString().Trim());
					bool flag = Operators.CompareString(text2, "1", false) == 0;
					if (flag)
					{
						this.CheckBoxActivar.Checked = true;
						this.CheckBoxActivar.ForeColor = Color.Green;
					}
					bool flag2 = Operators.CompareString(text2, "0", false) == 0;
					if (flag2)
					{
						this.CheckBoxActivar.Checked = false;
						this.CheckBoxActivar.ForeColor = Color.Red;
					}
				}
			}
			text = "SELECT u,v,w,y,z from H";
			sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
			bool hasRows2 = sqlDataReader.HasRows;
			if (hasRows2)
			{
				while (sqlDataReader.Read())
				{
					bool flag3 = Operators.ConditionalCompareObjectEqual(sqlDataReader[0], "", false);
					string text3;
					if (flag3)
					{
						text3 = Tools.Encriptar(this.lblServidor.Text.Trim());
					}
					else
					{
						text3 = Conversions.ToString(sqlDataReader[0]);
					}
					bool flag4 = Operators.ConditionalCompareObjectEqual(sqlDataReader[1], "", false);
					string text4;
					if (flag4)
					{
						text4 = Tools.Encriptar(this.lblPuerto.Text.Trim());
					}
					else
					{
						text4 = Conversions.ToString(sqlDataReader[1]);
					}
					bool flag5 = Operators.ConditionalCompareObjectEqual(sqlDataReader[2], "", false);
					string text5;
					if (flag5)
					{
						text5 = Tools.Encriptar(this.lblemailenvio.Text.Trim());
					}
					else
					{
						text5 = Conversions.ToString(sqlDataReader[2]);
					}
					bool flag6 = Operators.ConditionalCompareObjectEqual(sqlDataReader[3], "", false);
					string text6;
					if (flag6)
					{
						text6 = Tools.Encriptar(this.lblpwd.Text.Trim());
					}
					else
					{
						text6 = Conversions.ToString(sqlDataReader[3]);
					}
					bool flag7 = Operators.ConditionalCompareObjectEqual(sqlDataReader[4], "", false);
					string text7;
					if (flag7)
					{
						text7 = Tools.Encriptar(this.lblemailenvio.Text.Trim());
					}
					else
					{
						text7 = Conversions.ToString(sqlDataReader[4]);
					}
					this.txtWebmail.Text = Tools.Desencriptar(text3.ToString().Trim());
					this.txtPuerto.Text = Tools.Desencriptar(text4.ToString().Trim());
					this.txtEmail.Text = Tools.Desencriptar(text5.ToString().Trim());
					this.txtPassword.Text = Tools.Desencriptar(text6.ToString().Trim());
					this.txtDestinatario.Text = Tools.Desencriptar(text7.ToString().Trim());
					this.lblDesencriptarpwd.Text = this.txtPassword.Text;
				}
			}
			sqlDataReader.Close();
			text = "Select aa from H";
			sqlDataReader = (SqlDataReader)sqlQuery_Conn.execReader_conn(text);
			bool hasRows3 = sqlDataReader.HasRows;
			if (hasRows3)
			{
				while (sqlDataReader.Read())
				{
					int num = Conversions.ToInteger(Tools.Desencriptar(sqlDataReader[0].ToString().Trim()));
					bool flag8 = (double)num == Conversions.ToDouble("0");
					if (flag8)
					{
						this.CheckBox3.Checked = false;
					}
					bool flag9 = (double)num == Conversions.ToDouble("1");
					if (flag9)
					{
						this.CheckBox3.Checked = true;
					}
				}
			}
		}

		// Token: 0x060009E0 RID: 2528 RVA: 0x0000704B File Offset: 0x0000544B
		private void PictureBox3_Click(object sender, EventArgs e)
		{
			base.Close();
			MyProject.Forms.main.btnEmail.BackColor = SystemColors.InactiveCaption;
		}

		// Token: 0x060009E1 RID: 2529 RVA: 0x000020A9 File Offset: 0x000004A9
		private void txtPassword_TextChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x060009E2 RID: 2530 RVA: 0x0000706F File Offset: 0x0000546F
		private void txtPassword_Click(object sender, EventArgs e)
		{
			this.txtPassword.SelectAll();
		}

		// Token: 0x060009E3 RID: 2531 RVA: 0x000ED488 File Offset: 0x000EB888
		private void CheckBox2_CheckedChanged(object sender, EventArgs e)
		{
			bool @checked = this.CheckBox2.Checked;
			if (@checked)
			{
				this.txtPassword.Enabled = true;
			}
			bool flag = !this.CheckBox2.Checked;
			if (flag)
			{
				this.txtPassword.Enabled = false;
			}
		}

		// Token: 0x060009E4 RID: 2532 RVA: 0x000ED4D8 File Offset: 0x000EB8D8
		private void CheckBox3_CheckedChanged(object sender, EventArgs e)
		{
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			string text = "0";
			string text2 = "1";
			bool flag = !this.CheckBox3.Checked;
			if (flag)
			{
				string text3 = "Update H set aa='" + Tools.Encriptar(text.ToString().Trim()) + "'";
				sqlQuery_Conn.execQuery_conn(text3);
				this.CheckBox4.Enabled = true;
				this.txtDestinatario.Clear();
				this.txtEmail.Clear();
				this.txtPassword.Clear();
				this.txtPuerto.Clear();
				this.txtWebmail.Clear();
				this.txtWebmail.Enabled = true;
				this.txtPuerto.Enabled = true;
				this.txtEmail.Enabled = true;
				this.txtPassword.Enabled = true;
			}
			bool @checked = this.CheckBox3.Checked;
			if (@checked)
			{
				string text3 = "Update H set aa='" + Tools.Encriptar(text2.ToString().Trim()) + "'";
				sqlQuery_Conn.execQuery_conn(text3);
				this.txtWebmail.Text = this.lblServidor.Text;
				this.txtPuerto.Text = this.lblPuerto.Text;
				this.txtEmail.Text = this.lblemailenvio.Text;
				this.txtPassword.Text = this.lblpwd.Text;
				this.txtDestinatario.Text = this.lblemailenvio.Text;
				this.CheckBox4.Enabled = false;
				this.txtWebmail.Enabled = false;
				this.txtPuerto.Enabled = false;
				this.txtEmail.Enabled = false;
				this.txtPassword.Enabled = false;
			}
		}

		// Token: 0x060009E5 RID: 2533 RVA: 0x000ED6A8 File Offset: 0x000EBAA8
		private void CheckBox4_CheckedChanged(object sender, EventArgs e)
		{
			bool @checked = this.CheckBox4.Checked;
			if (@checked)
			{
				this.txtPassword.UseSystemPasswordChar = false;
			}
			else
			{
				this.txtPassword.UseSystemPasswordChar = true;
			}
		}

		// Token: 0x060009E6 RID: 2534 RVA: 0x000ED6E4 File Offset: 0x000EBAE4
		private void CheckBoxActivar_CheckedChanged(object sender, EventArgs e)
		{
			SqlQuery_Conn sqlQuery_Conn = new SqlQuery_Conn();
			string text = "0";
			string text2 = "1";
			bool @checked = this.CheckBoxActivar.Checked;
			if (@checked)
			{
				string text3 = "Update H set ab='" + Tools.Encriptar(text2.ToString().Trim()) + "'";
				sqlQuery_Conn.execQuery_conn(text3);
				this.CheckBoxActivar.ForeColor = Color.Green;
			}
			bool flag = !this.CheckBoxActivar.Checked;
			if (flag)
			{
				string text3 = "Update H set ab='" + Tools.Encriptar(text.ToString().Trim()) + "'";
				sqlQuery_Conn.execQuery_conn(text3);
				this.CheckBoxActivar.ForeColor = Color.Red;
			}
		}
	}
}

