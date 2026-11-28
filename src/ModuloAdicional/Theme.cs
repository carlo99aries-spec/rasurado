using System;
using System.Drawing;
using System.Windows.Forms;

namespace ModuloAdicional
{
	internal static class Theme
	{
		// --- Paleta base ---
		public static readonly Color Fondo = Color.FromArgb(246, 244, 251);
		public static readonly Color Panel = Color.FromArgb(255, 255, 255);
		public static readonly Color Acento = Color.FromArgb(109, 40, 217);
		public static readonly Color AcentoHover = Color.FromArgb(124, 58, 237);
		public static readonly Color Texto = Color.FromArgb(26, 21, 38);
		public static readonly Color Rejilla = Color.FromArgb(216, 212, 230);

		// --- Colores semánticos ---
		public static readonly Color Peligro = Color.FromArgb(220, 38, 38);
		public static readonly Color PeligroHover = Color.FromArgb(185, 28, 28);
		public static readonly Color Advertencia = Color.FromArgb(217, 119, 6);
		public static readonly Color Exito = Color.FromArgb(5, 150, 105);
		public static readonly Color ExitoHover = Color.FromArgb(4, 120, 87);
		public static readonly Color Neutro = Color.FromArgb(233, 230, 242);
		public static readonly Color FilaAlterna = Color.FromArgb(250, 249, 253);

		// --- Tipografía ---
		public const string Fuente = "Segoe UI";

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

		// Tamaño mínimo legible para el texto de trabajo (datos).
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

		// Enter = acción primaria, Esc = cancelar/cerrar, foco inicial en el primer campo.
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

		// Cambia la familia a Segoe UI conservando tamaño y estilo. No toca fuentes de icono.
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

		private static bool EsDestructivo(Control c)
		{
			string s = ((c.Name ?? string.Empty) + " " + (c.Text ?? string.Empty)).ToLowerInvariant();
			return s.Contains("elimin") || s.Contains("borrar") || s.Contains("refoli")
				|| s.Contains("salir") || s.Contains("panico") || s.Contains("pánico") || s.Contains("sos");
		}

		private static bool EsSecundario(Control c)
		{
			string s = (c.Text ?? string.Empty).ToLowerInvariant();
			return s.Contains("cancel") || s.Contains("cerrar") || s.Contains("regresar") || s.Contains("volver");
		}

		// Confirmar / crear / aplicar -> verde.
		private static bool EsConfirmar(Control c)
		{
			string s = ((c.Name ?? string.Empty) + " " + (c.Text ?? string.Empty)).ToLowerInvariant();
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
					if (nivel <= 3) { c.BackColor = Panel; }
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
					c.BackColor = Color.White;
					c.ForeColor = Texto;
					c.Font = Minimo(c.Font, 9.75f);
				}
				else if (c is DataGridView)
				{
					DataGridView d = (DataGridView)c;
					d.BackgroundColor = Color.White;
					d.GridColor = Rejilla;
					d.BorderStyle = BorderStyle.None;
					d.EnableHeadersVisualStyles = false;
					d.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
					d.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
					d.DefaultCellStyle.BackColor = Color.White;
					d.DefaultCellStyle.ForeColor = Texto;
					d.DefaultCellStyle.Font = new Font(Fuente, 9.75f, FontStyle.Regular);
					d.DefaultCellStyle.SelectionBackColor = Acento;
					d.DefaultCellStyle.SelectionForeColor = Color.White;
					d.DefaultCellStyle.Padding = new Padding(4, 2, 4, 2);
					d.AlternatingRowsDefaultCellStyle.BackColor = FilaAlterna;
					d.ColumnHeadersDefaultCellStyle.BackColor = Acento;
					d.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
					d.ColumnHeadersDefaultCellStyle.Font = new Font(Fuente, 9.75f, FontStyle.Bold);
					try { d.ColumnHeadersHeight = 30; } catch { }
					try { d.RowTemplate.Height = 26; } catch { }
					d.RowHeadersVisible = false;
				}
				else if (c is Panel || c is GroupBox || c is TabControl || c is TabPage)
				{
					if (nivel <= 3) { c.BackColor = Panel; }
				}
				else if (c is Button)
				{
					Button btn = (Button)c;
					// En el contenedor principal (main) la barra se gestiona aparte; no se recolorea.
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
	}
}
