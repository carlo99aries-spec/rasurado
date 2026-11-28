using System;
using System.Drawing;
using System.Windows.Forms;

namespace ModuloAdicional
{
	// Tema oscuro moderno. Centraliza color, tipografía, estilo de botones (semántico),
	// teclado y legibilidad para TODAS las pantallas.
	internal static class Theme
	{
		// ==================================================================
		//  PALETA — TEMA CLARO.  EDITA LOS COLORES AQUÍ.
		//  ------------------------------------------------------------------
		//  ¿No quieres recompilar? Crea un archivo de texto llamado  tema.ini
		//  junto a MantenimientoV.exe con una línea por color, por ejemplo:
		//
		//        acento = #2563EB
		//        fondo  = #F4F5F7
		//
		//  Claves válidas: fondo, panel, panel2, panel3, texto, muted,
		//                  acento, peligro, exito, borde.
		//  (los tonos de hover/selección se calculan solos a partir de estos)
		// ==================================================================

		// --- Superficies ---
		public static Color Fondo = Hex("#F4F5F7");        // fondo de la ventana
		public static Color Panel = Hex("#FFFFFF");        // tarjetas y barra lateral
		public static Color Panel2 = Hex("#FFFFFF");       // campos de captura
		public static Color Panel3 = Hex("#EEF0F4");       // superficie secundaria / hover
		public static Color FilaAlterna = Hex("#F7F8FA");  // filas alternas de tablas
		public static Color Rejilla = Hex("#E3E6EB");      // líneas de tablas
		public static Color Borde = Hex("#DADEE5");        // bordes

		// --- Texto ---
		public static Color Texto = Hex("#1E2430");        // texto principal
		public static Color Muted = Hex("#6B7280");        // texto secundario

		// --- Marca y semánticos ---
		public static Color Acento = Hex("#7C5CFF");       // primario (violeta)
		public static Color AcentoHover = Hex("#6A49F2");
		public static Color AcentoSoft = Hex("#EDE9FF");   // selección en el menú
		public static Color Peligro = Hex("#E5484D");      // destructivo (rojo)
		public static Color PeligroHover = Hex("#CF363B");
		public static Color Advertencia = Hex("#D98A1F");
		public static Color Exito = Hex("#15A34A");        // confirmar / crear (verde)
		public static Color ExitoHover = Hex("#12833C");
		public static Color Neutro = Hex("#EEF0F4");       // botón secundario (fondo claro)

		public const string Fuente = "Segoe UI";

		static Theme() { CargarTema(); }

		// Convierte "#RRGGBB" en Color (tolerante a errores).
		private static Color Hex(string s)
		{
			try
			{
				s = (s ?? "").Trim().TrimStart('#');
				if (s.Length == 6)
				{
					return Color.FromArgb(
						Convert.ToInt32(s.Substring(0, 2), 16),
						Convert.ToInt32(s.Substring(2, 2), 16),
						Convert.ToInt32(s.Substring(4, 2), 16));
				}
			}
			catch { }
			return Color.Gray;
		}

		// Mezcla dos colores (t=0 → a, t=1 → b). Para derivar hover/selección.
		private static Color Mezcla(Color a, Color b, double t)
		{
			return Color.FromArgb(
				(int)(a.R + (b.R - a.R) * t),
				(int)(a.G + (b.G - a.G) * t),
				(int)(a.B + (b.B - a.B) * t));
		}

		// Lee tema.ini (si existe) junto al .exe y recalcula los tonos derivados.
		private static void CargarTema()
		{
			try
			{
				string ruta = System.IO.Path.Combine(Application.StartupPath, "tema.ini");
				if (System.IO.File.Exists(ruta))
				{
					foreach (string lineaRaw in System.IO.File.ReadAllLines(ruta))
					{
						string linea = (lineaRaw ?? "").Trim();
						if (linea.Length == 0 || linea.StartsWith("#") || linea.StartsWith(";") || !linea.Contains("=")) { continue; }
						int p = linea.IndexOf('=');
						string clave = linea.Substring(0, p).Trim().ToLowerInvariant();
						Color v = Hex(linea.Substring(p + 1));
						switch (clave)
						{
							case "fondo": Fondo = v; break;
							case "panel": Panel = v; break;
							case "panel2": Panel2 = v; break;
							case "panel3": Panel3 = v; Neutro = v; break;
							case "texto": Texto = v; break;
							case "muted": Muted = v; break;
							case "acento": Acento = v; break;
							case "peligro": Peligro = v; break;
							case "exito": Exito = v; break;
							case "borde": Borde = v; Rejilla = v; break;
						}
					}
				}
			}
			catch { }
			// Tonos derivados: un cambio en el .ini se refleja solo en hover/selección.
			AcentoHover = Mezcla(Acento, Color.Black, 0.12);
			AcentoSoft = Mezcla(Acento, Color.White, 0.86);
			PeligroHover = Mezcla(Peligro, Color.Black, 0.12);
			ExitoHover = Mezcla(Exito, Color.Black, 0.14);
		}

		private static Icon _ico;
		private static bool _enMain;

		public static void Apply(Form f)
		{
			Apply(f, false);
		}

		public static void Apply(Form f, bool limpiarImagenes)
		{
			try
			{
				f.BackColor = Fondo;
				f.ForeColor = Texto;
				f.BackgroundImage = null;
				f.Font = Reemplazar(f.Font);
				if (_ico == null)
				{
					try { _ico = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }
				}
				if (_ico != null) { f.Icon = _ico; }
				_enMain = (f.GetType().Name == "main");
				foreach (Control c in f.Controls) { Aplicar(c, 0, limpiarImagenes); }
				CablearTeclado(f);
			}
			catch { }
		}

		private static Font Reemplazar(Font actual)
		{
			try
			{
				if (actual != null && actual.FontFamily.Name == "Microsoft Sans Serif")
				{
					return new Font(Fuente, actual.Size, actual.Style, actual.Unit);
				}
			}
			catch { }
			return actual;
		}

		private static Font Minimo(Font actual, float min)
		{
			try
			{
				if (actual == null) { return new Font(Fuente, min, FontStyle.Regular); }
				if (actual.Size < min) { return new Font(Fuente, min, actual.Style, actual.Unit); }
			}
			catch { }
			return actual;
		}

		// Normaliza: minúsculas y SIN espacios (varios botones usan texto espaciado tipo "I n g r e s a r").
		private static string Norm(Control c, bool incluirNombre)
		{
			string s = (incluirNombre ? (c.Name ?? string.Empty) + " " : string.Empty) + (c.Text ?? string.Empty);
			return s.ToLowerInvariant().Replace(" ", "").Replace("\r", "").Replace("\n", "");
		}

		// Encabezado de página moderno (título + subtítulo). Mete el contenido existente en un panel
		// Fill y coloca el encabezado Top encima: preserva posiciones y desplaza todo parejo.
		public static void AgregarEncabezado(Form f, string titulo, string subtitulo)
		{
			try
			{
				const int H = 58;
				Panel content = new Panel();
				content.Dock = DockStyle.Fill; content.BackColor = Fondo;
				Control[] kids = new Control[f.Controls.Count];
				f.Controls.CopyTo(kids, 0);
				foreach (Control c in kids) { content.Controls.Add(c); }

				Panel head = new Panel();
				head.Dock = DockStyle.Top; head.Height = H; head.BackColor = Panel;
				Label t = new Label();
				t.Text = titulo; t.AutoSize = true; t.Location = new Point(18, 9);
				t.Font = new Font(Fuente, 15f, FontStyle.Bold); t.ForeColor = Texto; t.BackColor = Color.Transparent;
				head.Controls.Add(t);
				if (!string.IsNullOrEmpty(subtitulo))
				{
					Label s = new Label();
					s.Text = subtitulo; s.AutoSize = true; s.Location = new Point(20, 35);
					s.Font = new Font(Fuente, 9f); s.ForeColor = Muted; s.BackColor = Color.Transparent;
					head.Controls.Add(s);
				}
				f.Controls.Add(content);
				f.Controls.Add(head);
				content.BringToFront();
				head.BringToFront();
			}
			catch { }
		}

		private static bool EsDestructivo(Control c)
		{
			string s = Norm(c, true);
			return s.Contains("elimin") || s.Contains("borrar") || s.Contains("refoli")
				|| s.Contains("salir") || s.Contains("panico") || s.Contains("pánico") || s.Contains("sos");
		}

		private static bool EsSecundario(Control c)
		{
			string s = Norm(c, false);
			return s.Contains("cancel") || s.Contains("cerrar") || s.Contains("regresar") || s.Contains("volver");
		}

		private static bool EsConfirmar(Control c)
		{
			string s = Norm(c, true);
			return s.Contains("guardar") || s.Contains("aceptar") || s.Contains("aplicar")
				|| s.Contains("ingresar") || s.Contains("entrar") || s.Contains("nueva") || s.Contains("nuevo")
				|| s.Contains("agregar") || s.Contains("crear") || s.Contains("confirm") || s.Contains("continuar")
				|| s.Contains("enviar") || s.Contains("descargar") || s.Contains("respald") || s.Contains("recuperar") || s.Contains("restaur");
		}

		private static void Aplicar(Control c, int nivel, bool limpiar)
		{
			try
			{
				c.Font = Reemplazar(c.Font);

				if (c is PictureBox)
				{
					if (limpiar) { ((PictureBox)c).Image = null; }
					c.BackColor = Panel;
					return;
				}
				if (c is MenuStrip || c is ToolStrip)
				{
					c.BackColor = Panel;
					c.ForeColor = Texto;
					return;
				}
				if (c is Label || c is CheckBox || c is RadioButton || c is LinkLabel)
				{
					c.ForeColor = Texto;
					try { c.BackColor = Color.Transparent; } catch { }
				}
				else if (c is TextBox || c is ComboBox || c is MaskedTextBox || c is NumericUpDown || c is ListBox || c is CheckedListBox)
				{
					c.BackColor = Panel2;
					c.ForeColor = Texto;
					c.Font = Minimo(c.Font, 9.75f);
				}
				else if (c is DataGridView)
				{
					DataGridView d = (DataGridView)c;
					d.BackgroundColor = Panel;
					d.GridColor = Rejilla;
					d.BorderStyle = BorderStyle.None;
					d.EnableHeadersVisualStyles = false;
					d.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
					d.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
					d.DefaultCellStyle.BackColor = Panel;
					d.DefaultCellStyle.ForeColor = Texto;
					d.DefaultCellStyle.SelectionBackColor = Acento;
					d.DefaultCellStyle.SelectionForeColor = Color.White;
					d.DefaultCellStyle.Padding = new Padding(4, 2, 4, 2);
					d.DefaultCellStyle.Font = new Font(Fuente, 9.75f, FontStyle.Regular);
					d.AlternatingRowsDefaultCellStyle.BackColor = FilaAlterna;
					d.AlternatingRowsDefaultCellStyle.ForeColor = Texto;
					d.ColumnHeadersDefaultCellStyle.BackColor = Panel3;
					d.ColumnHeadersDefaultCellStyle.ForeColor = Muted;
					d.ColumnHeadersDefaultCellStyle.Font = new Font(Fuente, 9.75f, FontStyle.Bold);
					try { d.ColumnHeadersHeight = 32; } catch { }
					try { d.RowTemplate.Height = 28; } catch { }
					d.RowHeadersVisible = false;
				}
				else if (c is Panel || c is GroupBox || c is TabControl || c is TabPage)
				{
					// En oscuro recoloreamos TODOS los niveles para no dejar zonas claras con texto claro.
					c.BackColor = Panel;
					c.ForeColor = Texto;
				}
				else if (c is Button)
				{
					Button btn = (Button)c;
					if (!_enMain)
					{
						btn.FlatStyle = FlatStyle.Flat;
						btn.FlatAppearance.BorderSize = 0;
						btn.Cursor = Cursors.Hand;
						btn.UseVisualStyleBackColor = false;
						if (EsDestructivo(btn))
						{
							btn.BackColor = Peligro;
							btn.ForeColor = Color.White;
							btn.FlatAppearance.MouseOverBackColor = PeligroHover;
						}
						else if (EsSecundario(btn))
						{
							btn.BackColor = Neutro;
							btn.ForeColor = Texto;
							btn.FlatAppearance.BorderSize = 1;
							btn.FlatAppearance.BorderColor = Borde;
							btn.FlatAppearance.MouseOverBackColor = Rejilla;
						}
						else if (EsConfirmar(btn))
						{
							btn.BackColor = Exito;
							btn.ForeColor = Color.White;
							btn.FlatAppearance.MouseOverBackColor = ExitoHover;
						}
						else
						{
							btn.BackColor = Acento;
							btn.ForeColor = Color.White;
							btn.FlatAppearance.MouseOverBackColor = AcentoHover;
						}
					}
				}
				foreach (Control hijo in c.Controls) { Aplicar(hijo, nivel + 1, limpiar); }
			}
			catch { }
		}

		private static void CablearTeclado(Form f)
		{
			try
			{
				if (f.IsMdiContainer || f.GetType().Name == "main") { return; }
				f.KeyPreview = true;
				IButtonControl aceptar = null, cancelar = null;
				Control primerCampo = null;
				BuscarControles(f, ref aceptar, ref cancelar, ref primerCampo);
				if (aceptar != null && f.AcceptButton == null) { f.AcceptButton = aceptar; }
				if (cancelar != null && f.CancelButton == null) { f.CancelButton = cancelar; }
				if (primerCampo != null) { try { f.ActiveControl = primerCampo; } catch { } }
			}
			catch { }
		}

		private static void BuscarControles(Control cont, ref IButtonControl aceptar, ref IButtonControl cancelar, ref Control primerCampo)
		{
			foreach (Control c in cont.Controls)
			{
				try
				{
					if (c is Button && c.Visible && c.Enabled)
					{
						string s = (c.Text ?? string.Empty).ToLowerInvariant();
						if (cancelar == null && (s.Contains("cancel") || s.Contains("cerrar") || s.Contains("regresar") || s.Contains("volver") || s.Contains("salir")))
						{ cancelar = (IButtonControl)c; }
						else if (aceptar == null && (s.Contains("aceptar") || s.Contains("guardar") || s.Contains("aplicar") || s.Contains("entrar") || s.Contains("continuar") || s.Contains("agregar")))
						{ aceptar = (IButtonControl)c; }
					}
					if (primerCampo == null && c.Visible && c.Enabled && c.TabStop && (c is TextBox || c is ComboBox || c is MaskedTextBox || c is NumericUpDown))
					{ primerCampo = c; }
				}
				catch { }
				if (c.Controls.Count > 0) { BuscarControles(c, ref aceptar, ref cancelar, ref primerCampo); }
			}
		}
	}
}
