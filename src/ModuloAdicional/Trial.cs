using System;
using System.Globalization;
using System.IO;
using System.Windows.Forms;

namespace ModuloAdicional
{
	// ============================================================
	//  TRIAL INTERINO — mientras el hub de licencias entra en producción
	//  ------------------------------------------------------------
	//  - El sistema funciona NORMAL (sin consultar el hub) mientras el
	//    periodo de prueba esté vigente: hasta el 31/dic/2026 inclusive.
	//  - Desde el 1 de enero de 2027 el programa ya no abre.
	//  - Probar el bloqueo sin mover el reloj:   MantenimientoV.exe /vencido
	//  - Cuando el hub esté en producción: poner  Activo = false  (una línea)
	//    y el trial deja de aplicar; MesActivo vuelve a consultar el hub.
	//  Anti-trampa: además del reloj local se usa la fecha del servidor SQL
	//  (cuando hay conexión) y un sello de "última fecha vista" en registro
	//  y archivo, para que atrasar el reloj de la PC no reviva el trial.
	// ============================================================
	public static class Trial
	{
		public static bool Activo = true;
		public static readonly DateTime Vence = new DateTime(2027, 1, 1);

		private static bool _simularVencido;
		private const string RegClave = "HKEY_CURRENT_USER\\Software\\MantenimientoV";
		private const string RegValor = "ux";
		private const long Mascara = 0x5A3C96E1B4D27F08;

		public static void LeerArgumentos(string[] args)
		{
			try
			{
				if (args == null) { return; }
				foreach (string a in args)
				{
					if (string.Equals((a ?? "").Trim(), "/vencido", StringComparison.OrdinalIgnoreCase))
					{
						_simularVencido = true;
					}
				}
			}
			catch { }
		}

		// true = se puede usar; false = periodo de prueba terminado.
		public static bool Vigente()
		{
			try
			{
				if (!Activo) { return true; }
				if (_simularVencido) { return false; }

				DateTime hoy = DateTime.Now.Date;

				// La fecha del servidor SQL (si hay conexión) manda sobre el reloj local.
				DateTime? srv = FechaServidorSql();
				if (srv.HasValue && srv.Value.Date > hoy) { hoy = srv.Value.Date; }

				// Sello anti-retroceso: nunca aceptar una fecha menor a la ya vista.
				DateTime sello = LeerSello();
				if (sello > hoy) { hoy = sello; }
				else if (hoy > sello) { GuardarSello(hoy); }

				return hoy < Vence;
			}
			catch
			{
				// Ante una falla inesperada del candado no se deja al cliente fuera.
				return true;
			}
		}

		public static string SufijoTitulo()
		{
			try
			{
				if (!Activo) { return ""; }
				int dias = (int)(Vence - DateTime.Now.Date).TotalDays;
				if (dias < 0) { dias = 0; }
				return "   |   Versión de prueba — vence el " + Vence.ToString("dd/MM/yyyy") +
					" (" + dias + (dias == 1 ? " día)" : " días)");
			}
			catch { return ""; }
		}

		public static void AvisarVencido()
		{
			try
			{
				string fecha;
				try { fecha = Vence.ToString("d 'de' MMMM 'de' yyyy", new CultureInfo("es-MX")); }
				catch { fecha = Vence.ToString("dd/MM/yyyy"); }
				MessageBox.Show(
					"El período de prueba de MantenimientoV terminó (venció el " + fecha + ")." +
					Environment.NewLine + Environment.NewLine +
					"Para seguir utilizando el sistema contacte a su proveedor y active su licencia.",
					"MantenimientoV — Período de prueba terminado",
					MessageBoxButtons.OK, MessageBoxIcon.Warning);
			}
			catch { }
		}

		// ------------------------------------------------------------
		// Catálogo demo: los filtros de Año/Mes de todos los módulos se
		// llenan desde la tabla G (códigos de licencia). En el trial G está
		// vacía, así que aquí se siembran filas demo (código "TRIAL") para
		// los años con datos del restaurante × los 12 meses. Es idempotente:
		// solo inserta las combinaciones que falten.
		// Limpieza al liberar el hub:  DELETE FROM G WHERE a = <Encriptar("TRIAL")>
		// ------------------------------------------------------------
		public static void AsegurarCatalogoDemo()
		{
			try
			{
				if (!Activo || !Vigente()) { return; }
				SqlQuery_Conn q = new SqlQuery_Conn();
				System.Data.SqlClient.SqlDataReader r =
					q.execReader_conn("select b, c from G") as System.Data.SqlClient.SqlDataReader;
				if (r == null) { return; }
				System.Collections.Generic.HashSet<string> existentes =
					new System.Collections.Generic.HashSet<string>(StringComparer.Ordinal);
				while (r.Read())
				{
					string b0 = (r[0] == null) ? "" : r[0].ToString().Trim();
					string c0 = (r[1] == null) ? "" : r[1].ToString().Trim();
					existentes.Add(b0 + "|" + c0);
				}
				r.Close();

				int desde, hasta;
				RangoAnios(out desde, out hasta);

				string[] meses = { "Enero", "Febrero", "Marzo", "Abril", "Mayo", "Junio",
					"Julio", "Agosto", "Septiembre", "Octubre", "Noviembre", "Diciembre" };
				string codigo = Tools.Encriptar("TRIAL");
				System.Text.StringBuilder sb = new System.Text.StringBuilder();
				int n = 0;
				for (int a = desde; a <= hasta; a++)
				{
					string bEnc = Tools.Encriptar(a.ToString(CultureInfo.InvariantCulture));
					for (int m = 0; m < meses.Length; m++)
					{
						string cEnc = Tools.Encriptar(meses[m]);
						if (existentes.Contains(bEnc + "|" + cEnc)) { continue; }
						sb.Append("INSERT INTO G (a,b,c) VALUES ('")
						  .Append(codigo).Append("','").Append(bEnc).Append("','").Append(cEnc).Append("');");
						n++;
					}
				}
				if (n > 0) { q.execQuery_conn(sb.ToString()); }
			}
			catch { }
		}

		// Años a sembrar: los que tienen datos en el restaurante (cheques),
		// siempre incluyendo el año en curso; si no se puede leer, los
		// últimos 8 años. El rango se acota a 15 años por sanidad.
		private static void RangoAnios(out int desde, out int hasta)
		{
			int actual = DateTime.Now.Year;
			desde = actual - 7;
			hasta = actual;
			try
			{
				System.Data.SqlClient.SqlDataReader r =
					new SqlQuery().execReader("select min(year(fecha)), max(year(fecha)) from cheques")
					as System.Data.SqlClient.SqlDataReader;
				if (r != null)
				{
					if (r.Read())
					{
						if (!r.IsDBNull(0))
						{
							int mn = Convert.ToInt32(r[0]);
							if (mn >= 2000 && mn <= actual) { desde = mn; }
						}
					}
					r.Close();
				}
			}
			catch { }
			if (hasta - desde > 14) { desde = hasta - 14; }
		}

		private static DateTime? FechaServidorSql()
		{
			try
			{
				object o = new SqlQuery_Conn().execReader_conn("SELECT GETDATE()");
				System.Data.SqlClient.SqlDataReader r = o as System.Data.SqlClient.SqlDataReader;
				if (r == null) { return null; }
				DateTime? f = null;
				if (r.Read() && !r.IsDBNull(0)) { f = r.GetDateTime(0); }
				r.Close();
				return f;
			}
			catch { return null; }
		}

		private static string RutaArchivo()
		{
			return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ux.dat");
		}

		private static DateTime LeerSello()
		{
			long t = Math.Max(LeerSelloCrudo(LeerReg()), LeerSelloCrudo(LeerArchivo()));
			if (t <= 0) { return DateTime.MinValue; }
			try { return new DateTime(t); } catch { return DateTime.MinValue; }
		}

		private static long LeerSelloCrudo(string crudo)
		{
			try
			{
				if (string.IsNullOrEmpty(crudo)) { return 0; }
				long v;
				if (!long.TryParse(crudo.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out v)) { return 0; }
				long t = v ^ Mascara;
				// Solo sellos razonables (años 2000–2100); lo demás se ignora.
				if (t < new DateTime(2000, 1, 1).Ticks || t > new DateTime(2100, 1, 1).Ticks) { return 0; }
				return t;
			}
			catch { return 0; }
		}

		private static string LeerReg()
		{
			try
			{
				object o = Microsoft.Win32.Registry.GetValue(RegClave, RegValor, null);
				return (o == null) ? null : o.ToString();
			}
			catch { return null; }
		}

		private static string LeerArchivo()
		{
			try
			{
				string ruta = RutaArchivo();
				return File.Exists(ruta) ? File.ReadAllText(ruta) : null;
			}
			catch { return null; }
		}

		private static void GuardarSello(DateTime f)
		{
			string v = (f.Ticks ^ Mascara).ToString(CultureInfo.InvariantCulture);
			try { Microsoft.Win32.Registry.SetValue(RegClave, RegValor, v); } catch { }
			try { File.WriteAllText(RutaArchivo(), v); } catch { }
		}
	}
}
