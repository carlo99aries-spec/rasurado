using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200004E RID: 78
	[TypeIdentifier]
	[CompilerGenerated]
	[Guid("000208DA-0000-0000-C000-000000000046")]
	public interface _Workbook
	{
		// Token: 0x06001569 RID: 5481
		void _VtblGap1_20();

		// Token: 0x0600156A RID: 5482
		[LCIDConversion(3)]
		[DispId(277)]
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		void Close([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SaveChanges, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Filename, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object RouteWorkbook);

		// Token: 0x0600156B RID: 5483
		void _VtblGap2_84();

		// Token: 0x170008C4 RID: 2244
		// (get) Token: 0x0600156C RID: 5484
		[DispId(485)]
		Sheets Sheets
		{
			[DispId(485)]
			[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}
	}
}
