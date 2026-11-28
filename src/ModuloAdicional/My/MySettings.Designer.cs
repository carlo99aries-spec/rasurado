using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Configuration;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic.CompilerServices;

namespace ModuloAdicional.My
{
	// Token: 0x02000030 RID: 48
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	[CompilerGenerated]
	[GeneratedCode("Microsoft.VisualStudio.Editors.SettingsDesigner.SettingsSingleFileGenerator", "14.0.0.0")]
	internal sealed partial class MySettings : ApplicationSettingsBase
	{
		// Token: 0x0600146B RID: 5227 RVA: 0x00186ED8 File Offset: 0x001852D8
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		[DebuggerNonUserCode]
		private static void AutoSaveSettings(object sender, EventArgs e)
		{
			bool saveMySettingsOnExit = MyProject.Application.SaveMySettingsOnExit;
			if (saveMySettingsOnExit)
			{
				MySettingsProperty.Settings.Save();
			}
		}

		// Token: 0x1700086D RID: 2157
		// (get) Token: 0x0600146C RID: 5228 RVA: 0x00186F04 File Offset: 0x00185304
		public static MySettings Default
		{
			get
			{
				bool flag = !MySettings.addedHandler;
				if (flag)
				{
					object obj = MySettings.addedHandlerLockObject;
					ObjectFlowControl.CheckForSyncLockOnValueType(obj);
					lock (obj)
					{
						bool flag3 = !MySettings.addedHandler;
						if (flag3)
						{
							MyProject.Application.Shutdown += MySettings.AutoSaveSettings;
							MySettings.addedHandler = true;
						}
					}
				}
				return MySettings.defaultInstance;
			}
		}

		// Token: 0x1700086E RID: 2158
		// (get) Token: 0x0600146D RID: 5229 RVA: 0x00186F90 File Offset: 0x00185390
		// (set) Token: 0x0600146E RID: 5230 RVA: 0x0000C1D8 File Offset: 0x0000A5D8
		[UserScopedSetting]
		[DefaultSettingValue("False")]
		[DebuggerNonUserCode]
		public bool AutoUpdate
		{
			get
			{
				return Conversions.ToBoolean(this["AutoUpdate"]);
			}
			set
			{
				this["AutoUpdate"] = value;
			}
		}

		// Token: 0x1700086F RID: 2159
		// (get) Token: 0x0600146F RID: 5231 RVA: 0x00186FB4 File Offset: 0x001853B4
		// (set) Token: 0x06001470 RID: 5232 RVA: 0x0000C1ED File Offset: 0x0000A5ED
		[DefaultSettingValue("")]
		[UserScopedSetting]
		[DebuggerNonUserCode]
		public string UpdateLink
		{
			get
			{
				return Conversions.ToString(this["UpdateLink"]);
			}
			set
			{
				this["UpdateLink"] = value;
			}
		}

		// Token: 0x17000870 RID: 2160
		// (get) Token: 0x06001471 RID: 5233 RVA: 0x00186FD8 File Offset: 0x001853D8
		// (set) Token: 0x06001472 RID: 5234 RVA: 0x0000C1FD File Offset: 0x0000A5FD
		[DefaultSettingValue("")]
		[UserScopedSetting]
		[DebuggerNonUserCode]
		public string DownloadLink
		{
			get
			{
				return Conversions.ToString(this["DownloadLink"]);
			}
			set
			{
				this["DownloadLink"] = value;
			}
		}

		// Token: 0x04000918 RID: 2328
		private static MySettings defaultInstance = (MySettings)SettingsBase.Synchronized(new MySettings());

		// Token: 0x04000919 RID: 2329
		private static bool addedHandler;

		// Token: 0x0400091A RID: 2330
		private static object addedHandlerLockObject = RuntimeHelpers.GetObjectValue(new object());
	}
}
