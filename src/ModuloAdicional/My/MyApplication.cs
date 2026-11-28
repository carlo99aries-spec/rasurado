using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.ApplicationServices;

namespace ModuloAdicional.My
{
	// Token: 0x0200002E RID: 46
	[EditorBrowsable(EditorBrowsableState.Never)]
	[GeneratedCode("MyTemplate", "11.0.0.0")]
	internal class MyApplication : WindowsFormsApplicationBase
	{
		// Token: 0x06001461 RID: 5217 RVA: 0x00186DD4 File Offset: 0x001851D4
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		[DebuggerHidden]
		[STAThread]
		[MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
		internal static void Main(string[] Args)
		{
			try
			{
				Application.SetCompatibleTextRenderingDefault(WindowsFormsApplicationBase.UseCompatibleTextRendering);
			}
			finally
			{
			}
			Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
			Application.ThreadException += delegate(object s, System.Threading.ThreadExceptionEventArgs te)
			{
				try { System.IO.File.AppendAllText(System.IO.Path.Combine(Application.StartupPath, "error.log"), DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " " + te.Exception.ToString() + Environment.NewLine); } catch { }
				MessageBox.Show("Ocurrio un error inesperado.\n\n" + te.Exception.Message + "\n\nEl detalle se guardo en error.log.", "MantenimientoV", MessageBoxButtons.OK, MessageBoxIcon.Error);
			};
			AppDomain.CurrentDomain.UnhandledException += delegate(object s, System.UnhandledExceptionEventArgs ue)
			{
				Exception exu = ue.ExceptionObject as Exception;
				try { System.IO.File.AppendAllText(System.IO.Path.Combine(Application.StartupPath, "error.log"), DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " " + (exu != null ? exu.ToString() : "desconocido") + Environment.NewLine); } catch { }
			};
			Trial.LeerArgumentos(Args);
			if (!Trial.Vigente())
			{
				Trial.AvisarVencido();
				return;
			}
			MyProject.Application.Run(Args);
		}

		// Token: 0x06001462 RID: 5218 RVA: 0x0000C163 File Offset: 0x0000A563
		[DebuggerStepThrough]
		public MyApplication()
			: base(AuthenticationMode.Windows)
		{
			base.IsSingleInstance = false;
			base.EnableVisualStyles = true;
			base.SaveMySettingsOnExit = true;
			base.ShutdownStyle = ShutdownMode.AfterAllFormsClose;
		}

		// Token: 0x06001463 RID: 5219 RVA: 0x0000C18E File Offset: 0x0000A58E
		[DebuggerStepThrough]
		protected override void OnCreateMainForm()
		{
			base.MainForm = MyProject.Forms.frmElegirEmpresa;
		}
	}
}
