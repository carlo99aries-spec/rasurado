using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200004D RID: 77
	[DefaultMember("_Default")]
	[CompilerGenerated]
	[TypeIdentifier]
	[Guid("000208D5-0000-0000-C000-000000000046")]
	public interface _Application
	{
		// Token: 0x06001563 RID: 5475
		void _VtblGap1_45();

		// Token: 0x170008C2 RID: 2242
		// (get) Token: 0x06001564 RID: 5476
		[DispId(572)]
		Workbooks Workbooks
		{
			[DispId(572)]
			[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06001565 RID: 5477
		void _VtblGap2_60();

		// Token: 0x170008C3 RID: 2243
		// (get) Token: 0x06001566 RID: 5478
		[DispId(0)]
		string _Default
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
			[return: MarshalAs(UnmanagedType.BStr)]
			get;
		}

		// Token: 0x06001567 RID: 5479
		void _VtblGap3_116();

		// Token: 0x06001568 RID: 5480
		[DispId(302)]
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		void Quit();
	}
}
