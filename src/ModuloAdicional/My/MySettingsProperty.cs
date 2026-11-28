using System;
using System.ComponentModel.Design;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace ModuloAdicional.My
{
	// Token: 0x02000031 RID: 49
	[HideModuleName]
	[DebuggerNonUserCode]
	[CompilerGenerated]
	[StandardModule]
	internal sealed class MySettingsProperty
	{
		// Token: 0x17000871 RID: 2161
		// (get) Token: 0x06001473 RID: 5235 RVA: 0x00186FFC File Offset: 0x001853FC
		[HelpKeyword("My.Settings")]
		internal static MySettings Settings
		{
			get
			{
				return MySettings.Default;
			}
		}
	}
}
