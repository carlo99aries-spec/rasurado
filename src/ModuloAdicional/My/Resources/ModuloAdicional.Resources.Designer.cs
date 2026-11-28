using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace ModuloAdicional.My.Resources
{
	// Token: 0x0200002F RID: 47
	[DebuggerNonUserCode]
	[CompilerGenerated]
	[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "4.0.0.0")]
	[HideModuleName]
	[StandardModule]
	internal sealed class Resources
	{
		// Token: 0x17000869 RID: 2153
		// (get) Token: 0x06001464 RID: 5220 RVA: 0x00186E10 File Offset: 0x00185210
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		internal static ResourceManager ResourceManager
		{
			get
			{
				bool flag = object.ReferenceEquals(Resources.resourceMan, null);
				if (flag)
				{
					ResourceManager resourceManager = new ResourceManager("ModuloAdicional.Resources", typeof(Resources).Assembly);
					Resources.resourceMan = resourceManager;
				}
				return Resources.resourceMan;
			}
		}

		// Token: 0x1700086A RID: 2154
		// (get) Token: 0x06001465 RID: 5221 RVA: 0x00186E58 File Offset: 0x00185258
		// (set) Token: 0x06001466 RID: 5222 RVA: 0x0000C1A2 File Offset: 0x0000A5A2
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		internal static CultureInfo Culture
		{
			get
			{
				return Resources.resourceCulture;
			}
			set
			{
				Resources.resourceCulture = value;
			}
		}

		// Token: 0x1700086B RID: 2155
		// (get) Token: 0x06001467 RID: 5223 RVA: 0x00186E70 File Offset: 0x00185270
		internal static Bitmap loading_progress_bar
		{
			get
			{
				object objectValue = RuntimeHelpers.GetObjectValue(Resources.ResourceManager.GetObject("loading_progress_bar", Resources.resourceCulture));
				return (Bitmap)objectValue;
			}
		}

		// Token: 0x1700086C RID: 2156
		// (get) Token: 0x06001468 RID: 5224 RVA: 0x00186EA4 File Offset: 0x001852A4
		internal static Bitmap Reload_1s_200px
		{
			get
			{
				object objectValue = RuntimeHelpers.GetObjectValue(Resources.ResourceManager.GetObject("Reload_1s_200px", Resources.resourceCulture));
				return (Bitmap)objectValue;
			}
		}

		// Token: 0x04000916 RID: 2326
		private static ResourceManager resourceMan;

		// Token: 0x04000917 RID: 2327
		private static CultureInfo resourceCulture;
	}
}
