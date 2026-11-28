using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.ApplicationServices;
using Microsoft.VisualBasic.CompilerServices;

namespace ModuloAdicional.My
{
	// Token: 0x02000033 RID: 51
	[HideModuleName]
	[GeneratedCode("MyTemplate", "11.0.0.0")]
	[StandardModule]
	internal sealed class MyProject
	{
		// Token: 0x17000872 RID: 2162
		// (get) Token: 0x06001475 RID: 5237 RVA: 0x00187014 File Offset: 0x00185414
		[HelpKeyword("My.Computer")]
		internal static MyComputer Computer
		{
			[DebuggerHidden]
			get
			{
				return MyProject.m_ComputerObjectProvider.GetInstance;
			}
		}

		// Token: 0x17000873 RID: 2163
		// (get) Token: 0x06001476 RID: 5238 RVA: 0x00187030 File Offset: 0x00185430
		[HelpKeyword("My.Application")]
		internal static MyApplication Application
		{
			[DebuggerHidden]
			get
			{
				return MyProject.m_AppObjectProvider.GetInstance;
			}
		}

		// Token: 0x17000874 RID: 2164
		// (get) Token: 0x06001477 RID: 5239 RVA: 0x0018704C File Offset: 0x0018544C
		[HelpKeyword("My.User")]
		internal static User User
		{
			[DebuggerHidden]
			get
			{
				return MyProject.m_UserObjectProvider.GetInstance;
			}
		}

		// Token: 0x17000875 RID: 2165
		// (get) Token: 0x06001478 RID: 5240 RVA: 0x00187068 File Offset: 0x00185468
		[HelpKeyword("My.Forms")]
		internal static MyProject.MyForms Forms
		{
			[DebuggerHidden]
			get
			{
				return MyProject.m_MyFormsObjectProvider.GetInstance;
			}
		}

		// Token: 0x17000876 RID: 2166
		// (get) Token: 0x06001479 RID: 5241 RVA: 0x00187084 File Offset: 0x00185484
		[HelpKeyword("My.WebServices")]
		internal static MyProject.MyWebServices WebServices
		{
			[DebuggerHidden]
			get
			{
				return MyProject.m_MyWebServicesObjectProvider.GetInstance;
			}
		}

		// Token: 0x0400091B RID: 2331
		private static readonly MyProject.ThreadSafeObjectProvider<MyComputer> m_ComputerObjectProvider = new MyProject.ThreadSafeObjectProvider<MyComputer>();

		// Token: 0x0400091C RID: 2332
		private static readonly MyProject.ThreadSafeObjectProvider<MyApplication> m_AppObjectProvider = new MyProject.ThreadSafeObjectProvider<MyApplication>();

		// Token: 0x0400091D RID: 2333
		private static readonly MyProject.ThreadSafeObjectProvider<User> m_UserObjectProvider = new MyProject.ThreadSafeObjectProvider<User>();

		// Token: 0x0400091E RID: 2334
		private static MyProject.ThreadSafeObjectProvider<MyProject.MyForms> m_MyFormsObjectProvider = new MyProject.ThreadSafeObjectProvider<MyProject.MyForms>();

		// Token: 0x0400091F RID: 2335
		private static readonly MyProject.ThreadSafeObjectProvider<MyProject.MyWebServices> m_MyWebServicesObjectProvider = new MyProject.ThreadSafeObjectProvider<MyProject.MyWebServices>();

		// Token: 0x02000034 RID: 52
		[MyGroupCollection("System.Windows.Forms.Form", "Create__Instance__", "Dispose__Instance__", "My.MyProject.Forms")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		internal sealed class MyForms
		{
			// Token: 0x0600147B RID: 5243 RVA: 0x001870A0 File Offset: 0x001854A0
			[DebuggerHidden]
			private static T Create__Instance__<T>(T Instance) where T : Form, new()
			{
				bool flag = Instance == null || Instance.IsDisposed;
				if (flag)
				{
					bool flag2 = MyProject.MyForms.m_FormBeingCreated != null;
					if (flag2)
					{
						bool flag3 = MyProject.MyForms.m_FormBeingCreated.ContainsKey(typeof(T));
						if (flag3)
						{
							throw new InvalidOperationException(Utils.GetResourceString("WinForms_RecursiveFormCreate", new string[0]));
						}
					}
					else
					{
						MyProject.MyForms.m_FormBeingCreated = new Hashtable();
					}
					MyProject.MyForms.m_FormBeingCreated.Add(typeof(T), null);
					try
					{
						return new T();
					}
					catch (TargetInvocationException ex) when (ex.InnerException != null)
					{
						string resourceString = Utils.GetResourceString("WinForms_SeeInnerException", new string[] { ex.InnerException.Message });
						throw new InvalidOperationException(resourceString, ex.InnerException);
					}
					finally
					{
						MyProject.MyForms.m_FormBeingCreated.Remove(typeof(T));
					}
				}
				return Instance;
			}

			// Token: 0x0600147C RID: 5244 RVA: 0x0000C24B File Offset: 0x0000A64B
			[DebuggerHidden]
			private void Dispose__Instance__<T>(ref T instance) where T : Form
			{
				instance.Dispose();
				instance = default(T);
			}

			// Token: 0x0600147D RID: 5245 RVA: 0x0000C262 File Offset: 0x0000A662
			[EditorBrowsable(EditorBrowsableState.Never)]
			[DebuggerHidden]
			public MyForms()
			{
			}

			// Token: 0x0600147E RID: 5246 RVA: 0x001871C8 File Offset: 0x001855C8
			[EditorBrowsable(EditorBrowsableState.Never)]
			public override bool Equals(object o)
			{
				return base.Equals(RuntimeHelpers.GetObjectValue(o));
			}

			// Token: 0x0600147F RID: 5247 RVA: 0x001871E8 File Offset: 0x001855E8
			[EditorBrowsable(EditorBrowsableState.Never)]
			public override int GetHashCode()
			{
				return base.GetHashCode();
			}

			// Token: 0x06001480 RID: 5248 RVA: 0x00187200 File Offset: 0x00185600
			[EditorBrowsable(EditorBrowsableState.Never)]
			internal new Type GetType()
			{
				return typeof(MyProject.MyForms);
			}

			// Token: 0x06001481 RID: 5249 RVA: 0x0018721C File Offset: 0x0018561C
			[EditorBrowsable(EditorBrowsableState.Never)]
			public override string ToString()
			{
				return base.ToString();
			}

			// Token: 0x17000877 RID: 2167
			// (get) Token: 0x06001482 RID: 5250 RVA: 0x0000C26C File Offset: 0x0000A66C
			// (set) Token: 0x060014A9 RID: 5289 RVA: 0x0000C689 File Offset: 0x0000AA89
			public Form1 Form1
			{
				[DebuggerHidden]
				get
				{
					this.m_Form1 = MyProject.MyForms.Create__Instance__<Form1>(this.m_Form1);
					return this.m_Form1;
				}
				[DebuggerHidden]
				set
				{
					if (value != this.m_Form1)
					{
						if (value != null)
						{
							throw new ArgumentException("Property can only be set to Nothing");
						}
						this.Dispose__Instance__<Form1>(ref this.m_Form1);
					}
				}
			}

			// Token: 0x17000878 RID: 2168
			// (get) Token: 0x06001483 RID: 5251 RVA: 0x0000C287 File Offset: 0x0000A687
			// (set) Token: 0x060014AA RID: 5290 RVA: 0x0000C6B5 File Offset: 0x0000AAB5
			public FormListadoFormasDePago FormListadoFormasDePago
			{
				[DebuggerHidden]
				get
				{
					this.m_FormListadoFormasDePago = MyProject.MyForms.Create__Instance__<FormListadoFormasDePago>(this.m_FormListadoFormasDePago);
					return this.m_FormListadoFormasDePago;
				}
				[DebuggerHidden]
				set
				{
					if (value != this.m_FormListadoFormasDePago)
					{
						if (value != null)
						{
							throw new ArgumentException("Property can only be set to Nothing");
						}
						this.Dispose__Instance__<FormListadoFormasDePago>(ref this.m_FormListadoFormasDePago);
					}
				}
			}

			// Token: 0x17000879 RID: 2169
			// (get) Token: 0x06001484 RID: 5252 RVA: 0x0000C2A2 File Offset: 0x0000A6A2
			// (set) Token: 0x060014AB RID: 5291 RVA: 0x0000C6E1 File Offset: 0x0000AAE1
			public FormModificarTicket FormModificarTicket
			{
				[DebuggerHidden]
				get
				{
					this.m_FormModificarTicket = MyProject.MyForms.Create__Instance__<FormModificarTicket>(this.m_FormModificarTicket);
					return this.m_FormModificarTicket;
				}
				[DebuggerHidden]
				set
				{
					if (value != this.m_FormModificarTicket)
					{
						if (value != null)
						{
							throw new ArgumentException("Property can only be set to Nothing");
						}
						this.Dispose__Instance__<FormModificarTicket>(ref this.m_FormModificarTicket);
					}
				}
			}

			// Token: 0x1700087A RID: 2170
			// (get) Token: 0x06001485 RID: 5253 RVA: 0x0000C2BD File Offset: 0x0000A6BD
			// (set) Token: 0x060014AC RID: 5292 RVA: 0x0000C70D File Offset: 0x0000AB0D
			public FormRespaldoSQL FormRespaldoSQL
			{
				[DebuggerHidden]
				get
				{
					this.m_FormRespaldoSQL = MyProject.MyForms.Create__Instance__<FormRespaldoSQL>(this.m_FormRespaldoSQL);
					return this.m_FormRespaldoSQL;
				}
				[DebuggerHidden]
				set
				{
					if (value != this.m_FormRespaldoSQL)
					{
						if (value != null)
						{
							throw new ArgumentException("Property can only be set to Nothing");
						}
						this.Dispose__Instance__<FormRespaldoSQL>(ref this.m_FormRespaldoSQL);
					}
				}
			}

			// Token: 0x1700087B RID: 2171
			// (get) Token: 0x06001486 RID: 5254 RVA: 0x0000C2D8 File Offset: 0x0000A6D8
			// (set) Token: 0x060014AD RID: 5293 RVA: 0x0000C739 File Offset: 0x0000AB39
			public FrmAlertaDePanico FrmAlertaDePanico
			{
				[DebuggerHidden]
				get
				{
					this.m_FrmAlertaDePanico = MyProject.MyForms.Create__Instance__<FrmAlertaDePanico>(this.m_FrmAlertaDePanico);
					return this.m_FrmAlertaDePanico;
				}
				[DebuggerHidden]
				set
				{
					if (value != this.m_FrmAlertaDePanico)
					{
						if (value != null)
						{
							throw new ArgumentException("Property can only be set to Nothing");
						}
						this.Dispose__Instance__<FrmAlertaDePanico>(ref this.m_FrmAlertaDePanico);
					}
				}
			}

			// Token: 0x1700087C RID: 2172
			// (get) Token: 0x06001487 RID: 5255 RVA: 0x0000C2F3 File Offset: 0x0000A6F3
			// (set) Token: 0x060014AE RID: 5294 RVA: 0x0000C765 File Offset: 0x0000AB65
			public frmAlertaVentasFiscales frmAlertaVentasFiscales
			{
				[DebuggerHidden]
				get
				{
					this.m_frmAlertaVentasFiscales = MyProject.MyForms.Create__Instance__<frmAlertaVentasFiscales>(this.m_frmAlertaVentasFiscales);
					return this.m_frmAlertaVentasFiscales;
				}
				[DebuggerHidden]
				set
				{
					if (value != this.m_frmAlertaVentasFiscales)
					{
						if (value != null)
						{
							throw new ArgumentException("Property can only be set to Nothing");
						}
						this.Dispose__Instance__<frmAlertaVentasFiscales>(ref this.m_frmAlertaVentasFiscales);
					}
				}
			}

			// Token: 0x1700087D RID: 2173
			// (get) Token: 0x06001488 RID: 5256 RVA: 0x0000C30E File Offset: 0x0000A70E
			// (set) Token: 0x060014AF RID: 5295 RVA: 0x0000C791 File Offset: 0x0000AB91
			public frmAutoFactura frmAutoFactura
			{
				[DebuggerHidden]
				get
				{
					this.m_frmAutoFactura = MyProject.MyForms.Create__Instance__<frmAutoFactura>(this.m_frmAutoFactura);
					return this.m_frmAutoFactura;
				}
				[DebuggerHidden]
				set
				{
					if (value != this.m_frmAutoFactura)
					{
						if (value != null)
						{
							throw new ArgumentException("Property can only be set to Nothing");
						}
						this.Dispose__Instance__<frmAutoFactura>(ref this.m_frmAutoFactura);
					}
				}
			}

			// Token: 0x1700087E RID: 2174
			// (get) Token: 0x06001489 RID: 5257 RVA: 0x0000C329 File Offset: 0x0000A729
			// (set) Token: 0x060014B0 RID: 5296 RVA: 0x0000C7BD File Offset: 0x0000ABBD
			public frmAutoUpdate frmAutoUpdate
			{
				[DebuggerHidden]
				get
				{
					this.m_frmAutoUpdate = MyProject.MyForms.Create__Instance__<frmAutoUpdate>(this.m_frmAutoUpdate);
					return this.m_frmAutoUpdate;
				}
				[DebuggerHidden]
				set
				{
					if (value != this.m_frmAutoUpdate)
					{
						if (value != null)
						{
							throw new ArgumentException("Property can only be set to Nothing");
						}
						this.Dispose__Instance__<frmAutoUpdate>(ref this.m_frmAutoUpdate);
					}
				}
			}

			// Token: 0x1700087F RID: 2175
			// (get) Token: 0x0600148A RID: 5258 RVA: 0x0000C344 File Offset: 0x0000A744
			// (set) Token: 0x060014B1 RID: 5297 RVA: 0x0000C7E9 File Offset: 0x0000ABE9
			public frmAvisoDistintoTodas frmAvisoDistintoTodas
			{
				[DebuggerHidden]
				get
				{
					this.m_frmAvisoDistintoTodas = MyProject.MyForms.Create__Instance__<frmAvisoDistintoTodas>(this.m_frmAvisoDistintoTodas);
					return this.m_frmAvisoDistintoTodas;
				}
				[DebuggerHidden]
				set
				{
					if (value != this.m_frmAvisoDistintoTodas)
					{
						if (value != null)
						{
							throw new ArgumentException("Property can only be set to Nothing");
						}
						this.Dispose__Instance__<frmAvisoDistintoTodas>(ref this.m_frmAvisoDistintoTodas);
					}
				}
			}

			// Token: 0x17000880 RID: 2176
			// (get) Token: 0x0600148B RID: 5259 RVA: 0x0000C35F File Offset: 0x0000A75F
			// (set) Token: 0x060014B2 RID: 5298 RVA: 0x0000C815 File Offset: 0x0000AC15
			public frmAvisoTodas frmAvisoTodas
			{
				[DebuggerHidden]
				get
				{
					this.m_frmAvisoTodas = MyProject.MyForms.Create__Instance__<frmAvisoTodas>(this.m_frmAvisoTodas);
					return this.m_frmAvisoTodas;
				}
				[DebuggerHidden]
				set
				{
					if (value != this.m_frmAvisoTodas)
					{
						if (value != null)
						{
							throw new ArgumentException("Property can only be set to Nothing");
						}
						this.Dispose__Instance__<frmAvisoTodas>(ref this.m_frmAvisoTodas);
					}
				}
			}

			// Token: 0x17000881 RID: 2177
			// (get) Token: 0x0600148C RID: 5260 RVA: 0x0000C37A File Offset: 0x0000A77A
			// (set) Token: 0x060014B3 RID: 5299 RVA: 0x0000C841 File Offset: 0x0000AC41
			public FrmBitacora FrmBitacora
			{
				[DebuggerHidden]
				get
				{
					this.m_FrmBitacora = MyProject.MyForms.Create__Instance__<FrmBitacora>(this.m_FrmBitacora);
					return this.m_FrmBitacora;
				}
				[DebuggerHidden]
				set
				{
					if (value != this.m_FrmBitacora)
					{
						if (value != null)
						{
							throw new ArgumentException("Property can only be set to Nothing");
						}
						this.Dispose__Instance__<FrmBitacora>(ref this.m_FrmBitacora);
					}
				}
			}

			// Token: 0x17000882 RID: 2178
			// (get) Token: 0x0600148D RID: 5261 RVA: 0x0000C395 File Offset: 0x0000A795
			// (set) Token: 0x060014B4 RID: 5300 RVA: 0x0000C86D File Offset: 0x0000AC6D
			public frmDatosEmpresa frmDatosEmpresa
			{
				[DebuggerHidden]
				get
				{
					this.m_frmDatosEmpresa = MyProject.MyForms.Create__Instance__<frmDatosEmpresa>(this.m_frmDatosEmpresa);
					return this.m_frmDatosEmpresa;
				}
				[DebuggerHidden]
				set
				{
					if (value != this.m_frmDatosEmpresa)
					{
						if (value != null)
						{
							throw new ArgumentException("Property can only be set to Nothing");
						}
						this.Dispose__Instance__<frmDatosEmpresa>(ref this.m_frmDatosEmpresa);
					}
				}
			}

			// Token: 0x17000883 RID: 2179
			// (get) Token: 0x0600148E RID: 5262 RVA: 0x0000C3B0 File Offset: 0x0000A7B0
			// (set) Token: 0x060014B5 RID: 5301 RVA: 0x0000C899 File Offset: 0x0000AC99
			public frmDownLicencias frmDownLicencias
			{
				[DebuggerHidden]
				get
				{
					this.m_frmDownLicencias = MyProject.MyForms.Create__Instance__<frmDownLicencias>(this.m_frmDownLicencias);
					return this.m_frmDownLicencias;
				}
				[DebuggerHidden]
				set
				{
					if (value != this.m_frmDownLicencias)
					{
						if (value != null)
						{
							throw new ArgumentException("Property can only be set to Nothing");
						}
						this.Dispose__Instance__<frmDownLicencias>(ref this.m_frmDownLicencias);
					}
				}
			}

			// Token: 0x17000884 RID: 2180
			// (get) Token: 0x0600148F RID: 5263 RVA: 0x0000C3CB File Offset: 0x0000A7CB
			// (set) Token: 0x060014B6 RID: 5302 RVA: 0x0000C8C5 File Offset: 0x0000ACC5
			public frmEditarTicketvb frmEditarTicketvb
			{
				[DebuggerHidden]
				get
				{
					this.m_frmEditarTicketvb = MyProject.MyForms.Create__Instance__<frmEditarTicketvb>(this.m_frmEditarTicketvb);
					return this.m_frmEditarTicketvb;
				}
				[DebuggerHidden]
				set
				{
					if (value != this.m_frmEditarTicketvb)
					{
						if (value != null)
						{
							throw new ArgumentException("Property can only be set to Nothing");
						}
						this.Dispose__Instance__<frmEditarTicketvb>(ref this.m_frmEditarTicketvb);
					}
				}
			}

			// Token: 0x17000885 RID: 2181
			// (get) Token: 0x06001490 RID: 5264 RVA: 0x0000C3E6 File Offset: 0x0000A7E6
			// (set) Token: 0x060014B7 RID: 5303 RVA: 0x0000C8F1 File Offset: 0x0000ACF1
			public frmEditarTurnos frmEditarTurnos
			{
				[DebuggerHidden]
				get
				{
					this.m_frmEditarTurnos = MyProject.MyForms.Create__Instance__<frmEditarTurnos>(this.m_frmEditarTurnos);
					return this.m_frmEditarTurnos;
				}
				[DebuggerHidden]
				set
				{
					if (value != this.m_frmEditarTurnos)
					{
						if (value != null)
						{
							throw new ArgumentException("Property can only be set to Nothing");
						}
						this.Dispose__Instance__<frmEditarTurnos>(ref this.m_frmEditarTurnos);
					}
				}
			}

			// Token: 0x17000886 RID: 2182
			// (get) Token: 0x06001491 RID: 5265 RVA: 0x0000C401 File Offset: 0x0000A801
			// (set) Token: 0x060014B8 RID: 5304 RVA: 0x0000C91D File Offset: 0x0000AD1D
			public frmElegirEmpresa frmElegirEmpresa
			{
				[DebuggerHidden]
				get
				{
					this.m_frmElegirEmpresa = MyProject.MyForms.Create__Instance__<frmElegirEmpresa>(this.m_frmElegirEmpresa);
					return this.m_frmElegirEmpresa;
				}
				[DebuggerHidden]
				set
				{
					if (value != this.m_frmElegirEmpresa)
					{
						if (value != null)
						{
							throw new ArgumentException("Property can only be set to Nothing");
						}
						this.Dispose__Instance__<frmElegirEmpresa>(ref this.m_frmElegirEmpresa);
					}
				}
			}

			// Token: 0x17000887 RID: 2183
			// (get) Token: 0x06001492 RID: 5266 RVA: 0x0000C41C File Offset: 0x0000A81C
			// (set) Token: 0x060014B9 RID: 5305 RVA: 0x0000C949 File Offset: 0x0000AD49
			public frmEliminar1Producto frmEliminar1Producto
			{
				[DebuggerHidden]
				get
				{
					this.m_frmEliminar1Producto = MyProject.MyForms.Create__Instance__<frmEliminar1Producto>(this.m_frmEliminar1Producto);
					return this.m_frmEliminar1Producto;
				}
				[DebuggerHidden]
				set
				{
					if (value != this.m_frmEliminar1Producto)
					{
						if (value != null)
						{
							throw new ArgumentException("Property can only be set to Nothing");
						}
						this.Dispose__Instance__<frmEliminar1Producto>(ref this.m_frmEliminar1Producto);
					}
				}
			}

			// Token: 0x17000888 RID: 2184
			// (get) Token: 0x06001493 RID: 5267 RVA: 0x0000C437 File Offset: 0x0000A837
			// (set) Token: 0x060014BA RID: 5306 RVA: 0x0000C975 File Offset: 0x0000AD75
			public frmEliminarProdFormasdePago frmEliminarProdFormasdePago
			{
				[DebuggerHidden]
				get
				{
					this.m_frmEliminarProdFormasdePago = MyProject.MyForms.Create__Instance__<frmEliminarProdFormasdePago>(this.m_frmEliminarProdFormasdePago);
					return this.m_frmEliminarProdFormasdePago;
				}
				[DebuggerHidden]
				set
				{
					if (value != this.m_frmEliminarProdFormasdePago)
					{
						if (value != null)
						{
							throw new ArgumentException("Property can only be set to Nothing");
						}
						this.Dispose__Instance__<frmEliminarProdFormasdePago>(ref this.m_frmEliminarProdFormasdePago);
					}
				}
			}

			// Token: 0x17000889 RID: 2185
			// (get) Token: 0x06001494 RID: 5268 RVA: 0x0000C452 File Offset: 0x0000A852
			// (set) Token: 0x060014BB RID: 5307 RVA: 0x0000C9A1 File Offset: 0x0000ADA1
			public frmEliminarProducto frmEliminarProducto
			{
				[DebuggerHidden]
				get
				{
					this.m_frmEliminarProducto = MyProject.MyForms.Create__Instance__<frmEliminarProducto>(this.m_frmEliminarProducto);
					return this.m_frmEliminarProducto;
				}
				[DebuggerHidden]
				set
				{
					if (value != this.m_frmEliminarProducto)
					{
						if (value != null)
						{
							throw new ArgumentException("Property can only be set to Nothing");
						}
						this.Dispose__Instance__<frmEliminarProducto>(ref this.m_frmEliminarProducto);
					}
				}
			}

			// Token: 0x1700088A RID: 2186
			// (get) Token: 0x06001495 RID: 5269 RVA: 0x0000C46D File Offset: 0x0000A86D
			// (set) Token: 0x060014BC RID: 5308 RVA: 0x0000C9CD File Offset: 0x0000ADCD
			public frmEmail frmEmail
			{
				[DebuggerHidden]
				get
				{
					this.m_frmEmail = MyProject.MyForms.Create__Instance__<frmEmail>(this.m_frmEmail);
					return this.m_frmEmail;
				}
				[DebuggerHidden]
				set
				{
					if (value != this.m_frmEmail)
					{
						if (value != null)
						{
							throw new ArgumentException("Property can only be set to Nothing");
						}
						this.Dispose__Instance__<frmEmail>(ref this.m_frmEmail);
					}
				}
			}

			// Token: 0x1700088B RID: 2187
			// (get) Token: 0x06001496 RID: 5270 RVA: 0x0000C488 File Offset: 0x0000A888
			// (set) Token: 0x060014BD RID: 5309 RVA: 0x0000C9F9 File Offset: 0x0000ADF9
			public frmEMPF frmEMPF
			{
				[DebuggerHidden]
				get
				{
					this.m_frmEMPF = MyProject.MyForms.Create__Instance__<frmEMPF>(this.m_frmEMPF);
					return this.m_frmEMPF;
				}
				[DebuggerHidden]
				set
				{
					if (value != this.m_frmEMPF)
					{
						if (value != null)
						{
							throw new ArgumentException("Property can only be set to Nothing");
						}
						this.Dispose__Instance__<frmEMPF>(ref this.m_frmEMPF);
					}
				}
			}

			// Token: 0x1700088C RID: 2188
			// (get) Token: 0x06001497 RID: 5271 RVA: 0x0000C4A3 File Offset: 0x0000A8A3
			// (set) Token: 0x060014BE RID: 5310 RVA: 0x0000CA25 File Offset: 0x0000AE25
			public frmImprimir_Tickets frmImprimir_Tickets
			{
				[DebuggerHidden]
				get
				{
					this.m_frmImprimir_Tickets = MyProject.MyForms.Create__Instance__<frmImprimir_Tickets>(this.m_frmImprimir_Tickets);
					return this.m_frmImprimir_Tickets;
				}
				[DebuggerHidden]
				set
				{
					if (value != this.m_frmImprimir_Tickets)
					{
						if (value != null)
						{
							throw new ArgumentException("Property can only be set to Nothing");
						}
						this.Dispose__Instance__<frmImprimir_Tickets>(ref this.m_frmImprimir_Tickets);
					}
				}
			}

			// Token: 0x1700088D RID: 2189
			// (get) Token: 0x06001498 RID: 5272 RVA: 0x0000C4BE File Offset: 0x0000A8BE
			// (set) Token: 0x060014BF RID: 5311 RVA: 0x0000CA51 File Offset: 0x0000AE51
			public frmLicencia frmLicencia
			{
				[DebuggerHidden]
				get
				{
					this.m_frmLicencia = MyProject.MyForms.Create__Instance__<frmLicencia>(this.m_frmLicencia);
					return this.m_frmLicencia;
				}
				[DebuggerHidden]
				set
				{
					if (value != this.m_frmLicencia)
					{
						if (value != null)
						{
							throw new ArgumentException("Property can only be set to Nothing");
						}
						this.Dispose__Instance__<frmLicencia>(ref this.m_frmLicencia);
					}
				}
			}

			// Token: 0x1700088E RID: 2190
			// (get) Token: 0x06001499 RID: 5273 RVA: 0x0000C4D9 File Offset: 0x0000A8D9
			// (set) Token: 0x060014C0 RID: 5312 RVA: 0x0000CA7D File Offset: 0x0000AE7D
			public frmLicencias frmLicencias
			{
				[DebuggerHidden]
				get
				{
					this.m_frmLicencias = MyProject.MyForms.Create__Instance__<frmLicencias>(this.m_frmLicencias);
					return this.m_frmLicencias;
				}
				[DebuggerHidden]
				set
				{
					if (value != this.m_frmLicencias)
					{
						if (value != null)
						{
							throw new ArgumentException("Property can only be set to Nothing");
						}
						this.Dispose__Instance__<frmLicencias>(ref this.m_frmLicencias);
					}
				}
			}

			// Token: 0x1700088F RID: 2191
			// (get) Token: 0x0600149A RID: 5274 RVA: 0x0000C4F4 File Offset: 0x0000A8F4
			// (set) Token: 0x060014C1 RID: 5313 RVA: 0x0000CAA9 File Offset: 0x0000AEA9
			public frmLogin frmLogin
			{
				[DebuggerHidden]
				get
				{
					this.m_frmLogin = MyProject.MyForms.Create__Instance__<frmLogin>(this.m_frmLogin);
					return this.m_frmLogin;
				}
				[DebuggerHidden]
				set
				{
					if (value != this.m_frmLogin)
					{
						if (value != null)
						{
							throw new ArgumentException("Property can only be set to Nothing");
						}
						this.Dispose__Instance__<frmLogin>(ref this.m_frmLogin);
					}
				}
			}

			// Token: 0x17000890 RID: 2192
			// (get) Token: 0x0600149B RID: 5275 RVA: 0x0000C50F File Offset: 0x0000A90F
			// (set) Token: 0x060014C2 RID: 5314 RVA: 0x0000CAD5 File Offset: 0x0000AED5
			public FrmModificarTicket FrmModificarTicket
			{
				[DebuggerHidden]
				get
				{
					this.m_FrmModificarTicket = MyProject.MyForms.Create__Instance__<FrmModificarTicket>(this.m_FrmModificarTicket);
					return this.m_FrmModificarTicket;
				}
				[DebuggerHidden]
				set
				{
					if (value != this.m_FrmModificarTicket)
					{
						if (value != null)
						{
							throw new ArgumentException("Property can only be set to Nothing");
						}
						this.Dispose__Instance__<FrmModificarTicket>(ref this.m_FrmModificarTicket);
					}
				}
			}

			// Token: 0x17000891 RID: 2193
			// (get) Token: 0x0600149C RID: 5276 RVA: 0x0000C52A File Offset: 0x0000A92A
			// (set) Token: 0x060014C3 RID: 5315 RVA: 0x0000CB01 File Offset: 0x0000AF01
			public frmParametros frmParametros
			{
				[DebuggerHidden]
				get
				{
					this.m_frmParametros = MyProject.MyForms.Create__Instance__<frmParametros>(this.m_frmParametros);
					return this.m_frmParametros;
				}
				[DebuggerHidden]
				set
				{
					if (value != this.m_frmParametros)
					{
						if (value != null)
						{
							throw new ArgumentException("Property can only be set to Nothing");
						}
						this.Dispose__Instance__<frmParametros>(ref this.m_frmParametros);
					}
				}
			}

			// Token: 0x17000892 RID: 2194
			// (get) Token: 0x0600149D RID: 5277 RVA: 0x0000C545 File Offset: 0x0000A945
			// (set) Token: 0x060014C4 RID: 5316 RVA: 0x0000CB2D File Offset: 0x0000AF2D
			public frmProductos frmProductos
			{
				[DebuggerHidden]
				get
				{
					this.m_frmProductos = MyProject.MyForms.Create__Instance__<frmProductos>(this.m_frmProductos);
					return this.m_frmProductos;
				}
				[DebuggerHidden]
				set
				{
					if (value != this.m_frmProductos)
					{
						if (value != null)
						{
							throw new ArgumentException("Property can only be set to Nothing");
						}
						this.Dispose__Instance__<frmProductos>(ref this.m_frmProductos);
					}
				}
			}

			// Token: 0x17000893 RID: 2195
			// (get) Token: 0x0600149E RID: 5278 RVA: 0x0000C560 File Offset: 0x0000A960
			// (set) Token: 0x060014C5 RID: 5317 RVA: 0x0000CB59 File Offset: 0x0000AF59
			public FrmRemplazarProductos FrmRemplazarProductos
			{
				[DebuggerHidden]
				get
				{
					this.m_FrmRemplazarProductos = MyProject.MyForms.Create__Instance__<FrmRemplazarProductos>(this.m_FrmRemplazarProductos);
					return this.m_FrmRemplazarProductos;
				}
				[DebuggerHidden]
				set
				{
					if (value != this.m_FrmRemplazarProductos)
					{
						if (value != null)
						{
							throw new ArgumentException("Property can only be set to Nothing");
						}
						this.Dispose__Instance__<FrmRemplazarProductos>(ref this.m_FrmRemplazarProductos);
					}
				}
			}

			// Token: 0x17000894 RID: 2196
			// (get) Token: 0x0600149F RID: 5279 RVA: 0x0000C57B File Offset: 0x0000A97B
			// (set) Token: 0x060014C6 RID: 5318 RVA: 0x0000CB85 File Offset: 0x0000AF85
			public frmReportes frmReportes
			{
				[DebuggerHidden]
				get
				{
					this.m_frmReportes = MyProject.MyForms.Create__Instance__<frmReportes>(this.m_frmReportes);
					return this.m_frmReportes;
				}
				[DebuggerHidden]
				set
				{
					if (value != this.m_frmReportes)
					{
						if (value != null)
						{
							throw new ArgumentException("Property can only be set to Nothing");
						}
						this.Dispose__Instance__<frmReportes>(ref this.m_frmReportes);
					}
				}
			}

			// Token: 0x17000895 RID: 2197
			// (get) Token: 0x060014A0 RID: 5280 RVA: 0x0000C596 File Offset: 0x0000A996
			// (set) Token: 0x060014C7 RID: 5319 RVA: 0x0000CBB1 File Offset: 0x0000AFB1
			public frmServConfig frmServConfig
			{
				[DebuggerHidden]
				get
				{
					this.m_frmServConfig = MyProject.MyForms.Create__Instance__<frmServConfig>(this.m_frmServConfig);
					return this.m_frmServConfig;
				}
				[DebuggerHidden]
				set
				{
					if (value != this.m_frmServConfig)
					{
						if (value != null)
						{
							throw new ArgumentException("Property can only be set to Nothing");
						}
						this.Dispose__Instance__<frmServConfig>(ref this.m_frmServConfig);
					}
				}
			}

			// Token: 0x17000896 RID: 2198
			// (get) Token: 0x060014A1 RID: 5281 RVA: 0x0000C5B1 File Offset: 0x0000A9B1
			// (set) Token: 0x060014C8 RID: 5320 RVA: 0x0000CBDD File Offset: 0x0000AFDD
			public frmServLocales frmServLocales
			{
				[DebuggerHidden]
				get
				{
					this.m_frmServLocales = MyProject.MyForms.Create__Instance__<frmServLocales>(this.m_frmServLocales);
					return this.m_frmServLocales;
				}
				[DebuggerHidden]
				set
				{
					if (value != this.m_frmServLocales)
					{
						if (value != null)
						{
							throw new ArgumentException("Property can only be set to Nothing");
						}
						this.Dispose__Instance__<frmServLocales>(ref this.m_frmServLocales);
					}
				}
			}

			// Token: 0x17000897 RID: 2199
			// (get) Token: 0x060014A2 RID: 5282 RVA: 0x0000C5CC File Offset: 0x0000A9CC
			// (set) Token: 0x060014C9 RID: 5321 RVA: 0x0000CC09 File Offset: 0x0000B009
			public frmTablasSQL frmTablasSQL
			{
				[DebuggerHidden]
				get
				{
					this.m_frmTablasSQL = MyProject.MyForms.Create__Instance__<frmTablasSQL>(this.m_frmTablasSQL);
					return this.m_frmTablasSQL;
				}
				[DebuggerHidden]
				set
				{
					if (value != this.m_frmTablasSQL)
					{
						if (value != null)
						{
							throw new ArgumentException("Property can only be set to Nothing");
						}
						this.Dispose__Instance__<frmTablasSQL>(ref this.m_frmTablasSQL);
					}
				}
			}

			// Token: 0x17000898 RID: 2200
			// (get) Token: 0x060014A3 RID: 5283 RVA: 0x0000C5E7 File Offset: 0x0000A9E7
			// (set) Token: 0x060014CA RID: 5322 RVA: 0x0000CC35 File Offset: 0x0000B035
			public frmUsuario frmUsuario
			{
				[DebuggerHidden]
				get
				{
					this.m_frmUsuario = MyProject.MyForms.Create__Instance__<frmUsuario>(this.m_frmUsuario);
					return this.m_frmUsuario;
				}
				[DebuggerHidden]
				set
				{
					if (value != this.m_frmUsuario)
					{
						if (value != null)
						{
							throw new ArgumentException("Property can only be set to Nothing");
						}
						this.Dispose__Instance__<frmUsuario>(ref this.m_frmUsuario);
					}
				}
			}

			// Token: 0x17000899 RID: 2201
			// (get) Token: 0x060014A4 RID: 5284 RVA: 0x0000C602 File Offset: 0x0000AA02
			// (set) Token: 0x060014CB RID: 5323 RVA: 0x0000CC61 File Offset: 0x0000B061
			public FrmUsuariosPerfiles FrmUsuariosPerfiles
			{
				[DebuggerHidden]
				get
				{
					this.m_FrmUsuariosPerfiles = MyProject.MyForms.Create__Instance__<FrmUsuariosPerfiles>(this.m_FrmUsuariosPerfiles);
					return this.m_FrmUsuariosPerfiles;
				}
				[DebuggerHidden]
				set
				{
					if (value != this.m_FrmUsuariosPerfiles)
					{
						if (value != null)
						{
							throw new ArgumentException("Property can only be set to Nothing");
						}
						this.Dispose__Instance__<FrmUsuariosPerfiles>(ref this.m_FrmUsuariosPerfiles);
					}
				}
			}

			// Token: 0x1700089A RID: 2202
			// (get) Token: 0x060014A5 RID: 5285 RVA: 0x0000C61D File Offset: 0x0000AA1D
			// (set) Token: 0x060014CC RID: 5324 RVA: 0x0000CC8D File Offset: 0x0000B08D
			public frmWaitMsg frmWaitMsg
			{
				[DebuggerHidden]
				get
				{
					this.m_frmWaitMsg = MyProject.MyForms.Create__Instance__<frmWaitMsg>(this.m_frmWaitMsg);
					return this.m_frmWaitMsg;
				}
				[DebuggerHidden]
				set
				{
					if (value != this.m_frmWaitMsg)
					{
						if (value != null)
						{
							throw new ArgumentException("Property can only be set to Nothing");
						}
						this.Dispose__Instance__<frmWaitMsg>(ref this.m_frmWaitMsg);
					}
				}
			}

			// Token: 0x1700089B RID: 2203
			// (get) Token: 0x060014A6 RID: 5286 RVA: 0x0000C638 File Offset: 0x0000AA38
			// (set) Token: 0x060014CD RID: 5325 RVA: 0x0000CCB9 File Offset: 0x0000B0B9
			public gIco gIco
			{
				[DebuggerHidden]
				get
				{
					this.m_gIco = MyProject.MyForms.Create__Instance__<gIco>(this.m_gIco);
					return this.m_gIco;
				}
				[DebuggerHidden]
				set
				{
					if (value != this.m_gIco)
					{
						if (value != null)
						{
							throw new ArgumentException("Property can only be set to Nothing");
						}
						this.Dispose__Instance__<gIco>(ref this.m_gIco);
					}
				}
			}

			// Token: 0x1700089C RID: 2204
			// (get) Token: 0x060014A7 RID: 5287 RVA: 0x0000C653 File Offset: 0x0000AA53
			// (set) Token: 0x060014CE RID: 5326 RVA: 0x0000CCE5 File Offset: 0x0000B0E5
			public main main
			{
				[DebuggerHidden]
				get
				{
					this.m_main = MyProject.MyForms.Create__Instance__<main>(this.m_main);
					return this.m_main;
				}
				[DebuggerHidden]
				set
				{
					if (value != this.m_main)
					{
						if (value != null)
						{
							throw new ArgumentException("Property can only be set to Nothing");
						}
						this.Dispose__Instance__<main>(ref this.m_main);
					}
				}
			}

			// Token: 0x1700089D RID: 2205
			// (get) Token: 0x060014A8 RID: 5288 RVA: 0x0000C66E File Offset: 0x0000AA6E
			// (set) Token: 0x060014CF RID: 5327 RVA: 0x0000CD11 File Offset: 0x0000B111
			public rIco rIco
			{
				[DebuggerHidden]
				get
				{
					this.m_rIco = MyProject.MyForms.Create__Instance__<rIco>(this.m_rIco);
					return this.m_rIco;
				}
				[DebuggerHidden]
				set
				{
					if (value != this.m_rIco)
					{
						if (value != null)
						{
							throw new ArgumentException("Property can only be set to Nothing");
						}
						this.Dispose__Instance__<rIco>(ref this.m_rIco);
					}
				}
			}

			// Token: 0x04000920 RID: 2336
			[ThreadStatic]
			private static Hashtable m_FormBeingCreated;

			// Token: 0x04000921 RID: 2337
			[EditorBrowsable(EditorBrowsableState.Never)]
			public Form1 m_Form1;

			// Token: 0x04000922 RID: 2338
			[EditorBrowsable(EditorBrowsableState.Never)]
			public FormListadoFormasDePago m_FormListadoFormasDePago;

			// Token: 0x04000923 RID: 2339
			[EditorBrowsable(EditorBrowsableState.Never)]
			public FormModificarTicket m_FormModificarTicket;

			// Token: 0x04000924 RID: 2340
			[EditorBrowsable(EditorBrowsableState.Never)]
			public FormRespaldoSQL m_FormRespaldoSQL;

			// Token: 0x04000925 RID: 2341
			[EditorBrowsable(EditorBrowsableState.Never)]
			public FrmAlertaDePanico m_FrmAlertaDePanico;

			// Token: 0x04000926 RID: 2342
			[EditorBrowsable(EditorBrowsableState.Never)]
			public frmAlertaVentasFiscales m_frmAlertaVentasFiscales;

			// Token: 0x04000927 RID: 2343
			[EditorBrowsable(EditorBrowsableState.Never)]
			public frmAutoFactura m_frmAutoFactura;

			// Token: 0x04000928 RID: 2344
			[EditorBrowsable(EditorBrowsableState.Never)]
			public frmAutoUpdate m_frmAutoUpdate;

			// Token: 0x04000929 RID: 2345
			[EditorBrowsable(EditorBrowsableState.Never)]
			public frmAvisoDistintoTodas m_frmAvisoDistintoTodas;

			// Token: 0x0400092A RID: 2346
			[EditorBrowsable(EditorBrowsableState.Never)]
			public frmAvisoTodas m_frmAvisoTodas;

			// Token: 0x0400092B RID: 2347
			[EditorBrowsable(EditorBrowsableState.Never)]
			public FrmBitacora m_FrmBitacora;

			// Token: 0x0400092C RID: 2348
			[EditorBrowsable(EditorBrowsableState.Never)]
			public frmDatosEmpresa m_frmDatosEmpresa;

			// Token: 0x0400092D RID: 2349
			[EditorBrowsable(EditorBrowsableState.Never)]
			public frmDownLicencias m_frmDownLicencias;

			// Token: 0x0400092E RID: 2350
			[EditorBrowsable(EditorBrowsableState.Never)]
			public frmEditarTicketvb m_frmEditarTicketvb;

			// Token: 0x0400092F RID: 2351
			[EditorBrowsable(EditorBrowsableState.Never)]
			public frmEditarTurnos m_frmEditarTurnos;

			// Token: 0x04000930 RID: 2352
			[EditorBrowsable(EditorBrowsableState.Never)]
			public frmElegirEmpresa m_frmElegirEmpresa;

			// Token: 0x04000931 RID: 2353
			[EditorBrowsable(EditorBrowsableState.Never)]
			public frmEliminar1Producto m_frmEliminar1Producto;

			// Token: 0x04000932 RID: 2354
			[EditorBrowsable(EditorBrowsableState.Never)]
			public frmEliminarProdFormasdePago m_frmEliminarProdFormasdePago;

			// Token: 0x04000933 RID: 2355
			[EditorBrowsable(EditorBrowsableState.Never)]
			public frmEliminarProducto m_frmEliminarProducto;

			// Token: 0x04000934 RID: 2356
			[EditorBrowsable(EditorBrowsableState.Never)]
			public frmEmail m_frmEmail;

			// Token: 0x04000935 RID: 2357
			[EditorBrowsable(EditorBrowsableState.Never)]
			public frmEMPF m_frmEMPF;

			// Token: 0x04000936 RID: 2358
			[EditorBrowsable(EditorBrowsableState.Never)]
			public frmImprimir_Tickets m_frmImprimir_Tickets;

			// Token: 0x04000937 RID: 2359
			[EditorBrowsable(EditorBrowsableState.Never)]
			public frmLicencia m_frmLicencia;

			// Token: 0x04000938 RID: 2360
			[EditorBrowsable(EditorBrowsableState.Never)]
			public frmLicencias m_frmLicencias;

			// Token: 0x04000939 RID: 2361
			[EditorBrowsable(EditorBrowsableState.Never)]
			public frmLogin m_frmLogin;

			// Token: 0x0400093A RID: 2362
			[EditorBrowsable(EditorBrowsableState.Never)]
			public FrmModificarTicket m_FrmModificarTicket;

			// Token: 0x0400093B RID: 2363
			[EditorBrowsable(EditorBrowsableState.Never)]
			public frmParametros m_frmParametros;

			// Token: 0x0400093C RID: 2364
			[EditorBrowsable(EditorBrowsableState.Never)]
			public frmProductos m_frmProductos;

			// Token: 0x0400093D RID: 2365
			[EditorBrowsable(EditorBrowsableState.Never)]
			public FrmRemplazarProductos m_FrmRemplazarProductos;

			// Token: 0x0400093E RID: 2366
			[EditorBrowsable(EditorBrowsableState.Never)]
			public frmReportes m_frmReportes;

			// Token: 0x0400093F RID: 2367
			[EditorBrowsable(EditorBrowsableState.Never)]
			public frmServConfig m_frmServConfig;

			// Token: 0x04000940 RID: 2368
			[EditorBrowsable(EditorBrowsableState.Never)]
			public frmServLocales m_frmServLocales;

			// Token: 0x04000941 RID: 2369
			[EditorBrowsable(EditorBrowsableState.Never)]
			public frmTablasSQL m_frmTablasSQL;

			// Token: 0x04000942 RID: 2370
			[EditorBrowsable(EditorBrowsableState.Never)]
			public frmUsuario m_frmUsuario;

			// Token: 0x04000943 RID: 2371
			[EditorBrowsable(EditorBrowsableState.Never)]
			public FrmUsuariosPerfiles m_FrmUsuariosPerfiles;

			// Token: 0x04000944 RID: 2372
			[EditorBrowsable(EditorBrowsableState.Never)]
			public frmWaitMsg m_frmWaitMsg;

			// Token: 0x04000945 RID: 2373
			[EditorBrowsable(EditorBrowsableState.Never)]
			public gIco m_gIco;

			// Token: 0x04000946 RID: 2374
			[EditorBrowsable(EditorBrowsableState.Never)]
			public main m_main;

			// Token: 0x04000947 RID: 2375
			[EditorBrowsable(EditorBrowsableState.Never)]
			public rIco m_rIco;
		}

		// Token: 0x02000035 RID: 53
		[EditorBrowsable(EditorBrowsableState.Never)]
		[MyGroupCollection("System.Web.Services.Protocols.SoapHttpClientProtocol", "Create__Instance__", "Dispose__Instance__", "")]
		internal sealed class MyWebServices
		{
			// Token: 0x060014D0 RID: 5328 RVA: 0x001871C8 File Offset: 0x001855C8
			[DebuggerHidden]
			[EditorBrowsable(EditorBrowsableState.Never)]
			public override bool Equals(object o)
			{
				return base.Equals(RuntimeHelpers.GetObjectValue(o));
			}

			// Token: 0x060014D1 RID: 5329 RVA: 0x001871E8 File Offset: 0x001855E8
			[EditorBrowsable(EditorBrowsableState.Never)]
			[DebuggerHidden]
			public override int GetHashCode()
			{
				return base.GetHashCode();
			}

			// Token: 0x060014D2 RID: 5330 RVA: 0x00187234 File Offset: 0x00185634
			[DebuggerHidden]
			[EditorBrowsable(EditorBrowsableState.Never)]
			internal new Type GetType()
			{
				return typeof(MyProject.MyWebServices);
			}

			// Token: 0x060014D3 RID: 5331 RVA: 0x0018721C File Offset: 0x0018561C
			[EditorBrowsable(EditorBrowsableState.Never)]
			[DebuggerHidden]
			public override string ToString()
			{
				return base.ToString();
			}

			// Token: 0x060014D4 RID: 5332 RVA: 0x00187250 File Offset: 0x00185650
			[DebuggerHidden]
			private static T Create__Instance__<T>(T instance) where T : new()
			{
				bool flag = instance == null;
				T t;
				if (flag)
				{
					t = new T();
				}
				else
				{
					t = instance;
				}
				return t;
			}

			// Token: 0x060014D5 RID: 5333 RVA: 0x0000CD3D File Offset: 0x0000B13D
			[DebuggerHidden]
			private void Dispose__Instance__<T>(ref T instance)
			{
				instance = default(T);
			}

			// Token: 0x060014D6 RID: 5334 RVA: 0x0000C262 File Offset: 0x0000A662
			[EditorBrowsable(EditorBrowsableState.Never)]
			[DebuggerHidden]
			public MyWebServices()
			{
			}
		}

		// Token: 0x02000036 RID: 54
		[EditorBrowsable(EditorBrowsableState.Never)]
		[ComVisible(false)]
		internal sealed class ThreadSafeObjectProvider<T> where T : new()
		{
			// Token: 0x1700089E RID: 2206
			// (get) Token: 0x060014D7 RID: 5335 RVA: 0x0018727C File Offset: 0x0018567C
			internal T GetInstance
			{
				[DebuggerHidden]
				get
				{
					bool flag = MyProject.ThreadSafeObjectProvider<T>.m_ThreadStaticValue == null;
					if (flag)
					{
						MyProject.ThreadSafeObjectProvider<T>.m_ThreadStaticValue = new T();
					}
					return MyProject.ThreadSafeObjectProvider<T>.m_ThreadStaticValue;
				}
			}

			// Token: 0x060014D8 RID: 5336 RVA: 0x0000C262 File Offset: 0x0000A662
			[DebuggerHidden]
			[EditorBrowsable(EditorBrowsableState.Never)]
			public ThreadSafeObjectProvider()
			{
			}

			// Token: 0x04000948 RID: 2376
			[CompilerGenerated]
			[ThreadStatic]
			private static T m_ThreadStaticValue;
		}
	}
}
