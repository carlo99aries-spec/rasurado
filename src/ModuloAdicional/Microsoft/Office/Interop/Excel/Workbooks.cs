using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200004B RID: 75
	[TypeIdentifier]
	[Guid("000208DB-0000-0000-C000-000000000046")]
	[CompilerGenerated]
	public interface Workbooks : IEnumerable
	{
		// Token: 0x0600155F RID: 5471
		void _VtblGap1_3();

		// Token: 0x06001560 RID: 5472
		[LCIDConversion(1)]
		[DispId(181)]
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Workbook Add([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Template);

		// Token: 0x06001561 RID: 5473
		void _VtblGap2_6();

		// Token: 0x170008C1 RID: 2241
		[DispId(0)]
		[IndexerName("_Default")]
		Workbook this[[MarshalAs(UnmanagedType.Struct)] [In] object Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}
	}
}
