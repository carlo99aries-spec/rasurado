using System;
using System.Collections;
using System.Data;
using System.Data.Sql;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using ModuloAdicional.My;

namespace ModuloAdicional
{
	// Token: 0x0200003E RID: 62
	[StandardModule]
	internal sealed class Tools
	{
		// Token: 0x060014F2 RID: 5362 RVA: 0x001879C8 File Offset: 0x00185DC8
		public static void abrir()
		{
			bool flag = Tools.conexion.State == ConnectionState.Closed;
			if (flag)
			{
				Tools.conexion.Open();
			}
		}

		// Token: 0x060014F3 RID: 5363 RVA: 0x001879F4 File Offset: 0x00185DF4
		public static void cerrar()
		{
			bool flag = Tools.conexion.State == ConnectionState.Open;
			if (flag)
			{
				Tools.conexion.Close();
			}
		}

		// Token: 0x060014F4 RID: 5364 RVA: 0x00187A20 File Offset: 0x00185E20
		public static void setServer()
		{
			string[] array = new string[2];
			SqlDataSourceEnumerator instance = SqlDataSourceEnumerator.Instance;
			DataTable dataSources = instance.GetDataSources();
			int num = 0;
			checked
			{
				try
				{
					foreach (object obj in dataSources.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						bool flag = Operators.CompareString(dataRow[1].ToString(), "SOFTRESTAURANT", false) == 0;
						if (flag)
						{
							array[num] = dataRow[0].ToString();
							num++;
							break;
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
				Tools.strServerLocal = array[num - 1];
			}
		}

		// Token: 0x060014F5 RID: 5365 RVA: 0x00187ADC File Offset: 0x00185EDC
		public static string formateaPrecio(string strCantidadPar)
		{
			string text = strCantidadPar;
			int num = text.IndexOf("$");
			bool flag = num > -1;
			checked
			{
				if (flag)
				{
					text = text.Substring(2, text.Length - 2);
				}
				int num2 = text.IndexOf(".");
				int num3 = text.IndexOf(",");
				string text2 = text;
				bool flag2 = (num2 > -1) & (num3 == -1);
				if (flag2)
				{
					bool flag3 = text.Length - (num2 + 1) < 2;
					if (flag3)
					{
						text2 = text.Substring(0, num2) + "." + text.Substring(num2 + 1, 1) + "0";
					}
					bool flag4 = text.Length - (num2 + 1) >= 2;
					if (flag4)
					{
						text2 = text;
					}
				}
				bool flag5 = (num3 > -1) & (num2 == -1);
				if (flag5)
				{
					bool flag6 = text.Length - (num3 + 1) < 2;
					if (flag6)
					{
						text2 = text.Substring(0, num3) + "." + text.Substring(num3 + 1, 1) + "0";
					}
					bool flag7 = text.Length - (num3 + 1) >= 2;
					if (flag7)
					{
						text2 = text;
					}
				}
				bool flag8 = (num2 == -1) & (num3 == -1);
				if (flag8)
				{
					text2 = text + ".00 ";
				}
				return "$ " + text2;
			}
		}

		// Token: 0x060014F6 RID: 5366 RVA: 0x00187C28 File Offset: 0x00186028
		public static object ConexionLocal()
		{
			SqlQuery sqlQuery = new SqlQuery();
			Tools.strConexionServerLocal = Tools.strFile;
			SqlConnection sqlConnection = new SqlConnection(Tools.strConexionServerLocal);
			object obj;
			try
			{
				SqlCommand sqlCommand = sqlConnection.CreateCommand();
				sqlConnection.Open();
				sqlCommand.CommandText = "select idempresa from empresas";
				SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
				bool hasRows = sqlDataReader.HasRows;
				if (hasRows)
				{
					sqlDataReader.Read();
					Tools.id_Empresa = sqlDataReader[0].ToString();
				}
				sqlDataReader.Close();
				sqlConnection.Close();
				obj = true;
			}
			catch (Exception ex)
			{
				sqlConnection.Close();
				obj = false;
			}
			return obj;
		}

		// Token: 0x060014F7 RID: 5367 RVA: 0x00187CE0 File Offset: 0x001860E0
		public static void DisableMenu()
		{
			try
			{
				foreach (object obj in MyProject.Forms.main.mainMenu.Items)
				{
					ToolStripItem toolStripItem = (ToolStripItem)obj;
					toolStripItem.Enabled = false;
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

		// Token: 0x060014F8 RID: 5368 RVA: 0x00187D50 File Offset: 0x00186150
		public static void EnableMenu()
		{
			try
			{
				foreach (object obj in MyProject.Forms.main.mainMenu.Items)
				{
					ToolStripItem toolStripItem = (ToolStripItem)obj;
					toolStripItem.Enabled = true;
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

		// Token: 0x060014F9 RID: 5369 RVA: 0x00187DC0 File Offset: 0x001861C0
		public static bool ValidaLicencia()
		{
			// TRIAL INTERINO: con el periodo de prueba vigente la licencia se da
			// por buena para que los módulos se habiliten sin códigos instalados.
			// Al liberar el hub de licencias: Trial.Activo = false.
			if (Trial.Activo) { return Trial.Vigente(); }
			bool flag = Tools.licencia.Length == 0;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				try
				{
					Tools.licenciaDec = Tools.Decrypt(Tools.licencia, Tools.strCte + Tools.strServ + Tools.strId);
					flag2 = true;
				}
				catch (Exception ex)
				{
					Interaction.MsgBox("Oppps la licencia no es valida, intenta nuevamente!", MsgBoxStyle.OkOnly, null);
					flag2 = false;
				}
			}
			return flag2;
		}

		// Token: 0x060014FA RID: 5370 RVA: 0x00187E3C File Offset: 0x0018623C
		public static string Gm(string f)
		{
			string text = "";
			bool flag = Operators.CompareString(f, "Enero", false) == 0;
			if (flag)
			{
				text = "1";
			}
			bool flag2 = Operators.CompareString(f, "Febrero", false) == 0;
			if (flag2)
			{
				text = "2";
			}
			bool flag3 = Operators.CompareString(f, "Marzo", false) == 0;
			if (flag3)
			{
				text = "3";
			}
			bool flag4 = Operators.CompareString(f, "Abril", false) == 0;
			if (flag4)
			{
				text = "4";
			}
			bool flag5 = Operators.CompareString(f, "Mayo", false) == 0;
			if (flag5)
			{
				text = "5";
			}
			bool flag6 = Operators.CompareString(f, "Junio", false) == 0;
			if (flag6)
			{
				text = "6";
			}
			bool flag7 = Operators.CompareString(f, "Julio", false) == 0;
			if (flag7)
			{
				text = "7";
			}
			bool flag8 = Operators.CompareString(f, "Agosto", false) == 0;
			if (flag8)
			{
				text = "8";
			}
			bool flag9 = Operators.CompareString(f, "Septiembre", false) == 0;
			if (flag9)
			{
				text = "9";
			}
			bool flag10 = Operators.CompareString(f, "Octubre", false) == 0;
			if (flag10)
			{
				text = "10";
			}
			bool flag11 = Operators.CompareString(f, "Noviembre", false) == 0;
			if (flag11)
			{
				text = "11";
			}
			bool flag12 = Operators.CompareString(f, "Diciembre", false) == 0;
			if (flag12)
			{
				text = "12";
			}
			return text;
		}

		// Token: 0x060014FB RID: 5371 RVA: 0x00187F98 File Offset: 0x00186398
		public static string Gm(int f)
		{
			string text = "";
			bool flag = (double)f == Conversions.ToDouble("1");
			if (flag)
			{
				text = "Enero";
			}
			bool flag2 = (double)f == Conversions.ToDouble("2");
			if (flag2)
			{
				text = "Febrero";
			}
			bool flag3 = (double)f == Conversions.ToDouble("3");
			if (flag3)
			{
				text = "Marzo";
			}
			bool flag4 = (double)f == Conversions.ToDouble("4");
			if (flag4)
			{
				text = "Abril";
			}
			bool flag5 = (double)f == Conversions.ToDouble("5");
			if (flag5)
			{
				text = "Mayo";
			}
			bool flag6 = (double)f == Conversions.ToDouble("6");
			if (flag6)
			{
				text = "Junio";
			}
			bool flag7 = (double)f == Conversions.ToDouble("7");
			if (flag7)
			{
				text = "Julio";
			}
			bool flag8 = (double)f == Conversions.ToDouble("8");
			if (flag8)
			{
				text = "Agosto";
			}
			bool flag9 = (double)f == Conversions.ToDouble("9");
			if (flag9)
			{
				text = "Septiembre";
			}
			bool flag10 = (double)f == Conversions.ToDouble("10");
			if (flag10)
			{
				text = "Octubre";
			}
			bool flag11 = (double)f == Conversions.ToDouble("11");
			if (flag11)
			{
				text = "Noviembre";
			}
			bool flag12 = (double)f == Conversions.ToDouble("12");
			if (flag12)
			{
				text = "Diciembre";
			}
			return text;
		}

		// Token: 0x060014FC RID: 5372 RVA: 0x001880E8 File Offset: 0x001864E8
		public static string Encrypt(string plainText, string secretKey)
		{
			string text = null;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				RijndaelManaged algorithm = Tools.GetAlgorithm(secretKey);
				using (CryptoStream cryptoStream = new CryptoStream(memoryStream, algorithm.CreateEncryptor(), CryptoStreamMode.Write))
				{
					byte[] bytes = Encoding.Unicode.GetBytes(plainText);
					cryptoStream.Write(bytes, 0, bytes.Length);
					cryptoStream.FlushFinalBlock();
					text = Convert.ToBase64String(memoryStream.ToArray());
				}
			}
			return text;
		}

		// Token: 0x060014FD RID: 5373 RVA: 0x00188188 File Offset: 0x00186588
		public static string Decrypt(string encryptedBytes, string secretKey)
		{
			string text = null;
			checked
			{
				using (MemoryStream memoryStream = new MemoryStream(Convert.FromBase64String(encryptedBytes)))
				{
					RijndaelManaged algorithm = Tools.GetAlgorithm(secretKey);
					using (CryptoStream cryptoStream = new CryptoStream(memoryStream, algorithm.CreateDecryptor(), CryptoStreamMode.Read))
					{
						byte[] array = new byte[(int)(memoryStream.Length - 1L) + 1];
						int num = cryptoStream.Read(array, 0, (int)memoryStream.Length);
						text = Encoding.Unicode.GetString(array, 0, num);
					}
				}
				return text;
			}
		}

		// Token: 0x060014FE RID: 5374 RVA: 0x00188234 File Offset: 0x00186634
		private static RijndaelManaged GetAlgorithm(string secretKey)
		{
			string text = "vault-core-9174 ops key" + Tools.strCte + Tools.strServ + Tools.strId;
			Rfc2898DeriveBytes rfc2898DeriveBytes = new Rfc2898DeriveBytes(secretKey, Encoding.Unicode.GetBytes(text));
			RijndaelManaged rijndaelManaged = new RijndaelManaged();
			rijndaelManaged.KeySize = 256;
			checked
			{
				rijndaelManaged.IV = rfc2898DeriveBytes.GetBytes((int)Math.Round((double)rijndaelManaged.BlockSize / 8.0));
				rijndaelManaged.Key = rfc2898DeriveBytes.GetBytes((int)Math.Round((double)rijndaelManaged.KeySize / 8.0));
				rijndaelManaged.Padding = PaddingMode.PKCS7;
				return rijndaelManaged;
			}
		}

		// Token: 0x060014FF RID: 5375 RVA: 0x001882D8 File Offset: 0x001866D8
		public static void Multilinea(ref DataGridView List)
		{
			List.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
			List.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			List.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			List.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
			List.EnableHeadersVisualStyles = false;
			DataGridViewCellStyle dataGridViewCellStyle = new DataGridViewCellStyle();
			dataGridViewCellStyle.BackColor = Color.White;
			dataGridViewCellStyle.ForeColor = Color.Black;
			dataGridViewCellStyle.Font = new Font("Microsoft Sans Serif", 7.85f, FontStyle.Regular);
			List.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle;
		}

		// Token: 0x06001500 RID: 5376 RVA: 0x00188364 File Offset: 0x00186764
		public static string Encriptar(string texto)
		{
			string text = default(string);
			try
			{
				bool flag = Operators.CompareString(Strings.Trim(texto), "", false) == 0;
				if (flag)
				{
					text = "";
				}
				else
				{
					Tools.des.Key = Tools.hashmd5.ComputeHash(new UnicodeEncoding().GetBytes(Tools.myKey));
					Tools.des.Mode = CipherMode.ECB;
					ICryptoTransform cryptoTransform = Tools.des.CreateEncryptor();
					byte[] bytes = Encoding.ASCII.GetBytes(texto);
					text = Convert.ToBase64String(cryptoTransform.TransformFinalBlock(bytes, 0, bytes.Length));
				}
				text = text;
			}
			catch (Exception ex)
			{
				Interaction.MsgBox("Opsss no es posible establecer conexion, Contacta a tu administrador del sistema!", MsgBoxStyle.OkOnly, null);
				MyProject.Forms.main.Close();
			}
			return text;
		}

		// Token: 0x06001501 RID: 5377 RVA: 0x00188434 File Offset: 0x00186834
		public static string Desencriptar(string texto)
		{
			string text = default(string);
			try
			{
				bool flag = Operators.CompareString(Strings.Trim(texto), "", false) == 0;
				if (flag)
				{
					text = "";
				}
				else
				{
					Tools.des.Key = Tools.hashmd5.ComputeHash(new UnicodeEncoding().GetBytes(Tools.myKey));
					Tools.des.Mode = CipherMode.ECB;
					ICryptoTransform cryptoTransform = Tools.des.CreateDecryptor();
					byte[] array = Convert.FromBase64String(texto);
					text = Encoding.ASCII.GetString(cryptoTransform.TransformFinalBlock(array, 0, array.Length));
				}
				text = text;
			}
			catch (Exception ex)
			{
				Interaction.MsgBox("Opsss no es posible establecer conexion, Contacta a tu administrador del sistema!", MsgBoxStyle.OkOnly, null);
				MyProject.Forms.main.Close();
			}
			return text;
		}

		// Token: 0x0400094F RID: 2383
		public static int AceptaCierraVentasFiscales = 0;

		// Token: 0x04000950 RID: 2384
		public static string ToolsTopipoDelArchivo;

		// Token: 0x04000951 RID: 2385
		public static string id_Empresa;

		// Token: 0x04000952 RID: 2386
		public static string id_Empresa_conn;

		// Token: 0x04000953 RID: 2387
		public static int id_NivelUsuario;

		// Token: 0x04000954 RID: 2388
		public static int iAnio;

		// Token: 0x04000955 RID: 2389
		public static int id_Semana;

		// Token: 0x04000956 RID: 2390
		public static string strNombreUsuario;

		// Token: 0x04000957 RID: 2391
		public static bool boolStatusServRemoto;

		// Token: 0x04000958 RID: 2392
		public static bool boolStatusServLocal;

		// Token: 0x04000959 RID: 2393
		public static string strServerLocal;

		// Token: 0x0400095A RID: 2394
		public static string strConexionServerLocal;

		// Token: 0x0400095B RID: 2395
		public static string strCodigoBuscar;

		// Token: 0x0400095C RID: 2396
		public static string strCodigoBuscarEmpresa;

		// Token: 0x0400095D RID: 2397
		public static string strNombreEmpresa;

		// Token: 0x0400095E RID: 2398
		public static string strFechaPagoNomia;

		// Token: 0x0400095F RID: 2399
		public static string ConnBasePOS;

		// Token: 0x04000960 RID: 2400
		public static string BaseDatos_Modulo;

		// Token: 0x04000961 RID: 2401
		public static string ToolsStrFechaIni;

		// Token: 0x04000962 RID: 2402
		public static string ToolsStrFechaFin;

		// Token: 0x04000963 RID: 2403
		public static string strFormatoFechaLargo = "yyyy-dd-MM HH:mm:ss";

		// Token: 0x04000964 RID: 2404
		public static string strFormatoFechaLargo1 = "yyyyMMdd HH:mm:ss";

		// Token: 0x04000965 RID: 2405
		public static bool boolMsgRes;

		// Token: 0x04000966 RID: 2406
		public static string strFile;

		// Token: 0x04000967 RID: 2407
		public static string licencia;

		// Token: 0x04000968 RID: 2408
		public static string licenciaDec;

		// Token: 0x04000969 RID: 2409
		public static string strCte;

		// Token: 0x0400096A RID: 2410
		public static string strServ;

		// Token: 0x0400096B RID: 2411
		public static string strInstancia;

		// Token: 0x0400096C RID: 2412
		public static string strUsuariosql;

		// Token: 0x0400096D RID: 2413
		public static string strpasswordsql;

		// Token: 0x0400096E RID: 2414
		public static string strId;

		// Token: 0x0400096F RID: 2415
		public static string FoliodetFormaPago;

		// Token: 0x04000970 RID: 2416
		public static string idtipo;

		// Token: 0x04000971 RID: 2417
		public static string idFormadePago1Tomas;

		// Token: 0x04000972 RID: 2418
		public static double Consumo;

		// Token: 0x04000973 RID: 2419
		public static string FolioRedBull;

		// Token: 0x04000974 RID: 2420
		public static int NumeroFilaFormasDePago;

		// Token: 0x04000975 RID: 2421
		public static double PrecioCargaProdAlien;

		// Token: 0x04000976 RID: 2422
		public static string ArchivoEjecutar;

		// Token: 0x04000977 RID: 2423
		public static int ActualizaFormaPagoCuentas;

		// Token: 0x04000978 RID: 2424
		public static string SerieDelTicketLG;

		// Token: 0x04000979 RID: 2425
		public static string NumchequeDelticketLG;

		// Token: 0x0400097A RID: 2426
		public static double DescuentoMia_Renta;

		// Token: 0x0400097B RID: 2427
		public static string FolioParaAgregar_ProductosEliminarProductos;

		// Token: 0x0400097C RID: 2428
		public static bool boolReady;

		// Token: 0x0400097D RID: 2429
		public static SqlConnection conexion;

		// Token: 0x0400097E RID: 2430
		public static int Ventanita = 0;

		// Token: 0x0400097F RID: 2431
		public static TripleDESCryptoServiceProvider des = new TripleDESCryptoServiceProvider();

		// Token: 0x04000980 RID: 2432
		public static MD5CryptoServiceProvider hashmd5 = new MD5CryptoServiceProvider();

		// Token: 0x04000981 RID: 2433
		public static string myKey = "La Puta MADRE CONH E LCOSIGSFSFGSD";
	}
}







