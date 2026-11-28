using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000047 RID: 71
	[CompilerGenerated]
	[TypeIdentifier]
	[Guid("000208D7-0000-0000-C000-000000000046")]
	public interface Sheets : IEnumerable
	{
		// Token: 0x0600155D RID: 5469
		void _VtblGap1_18();

		// Token: 0x170008C0 RID: 2240
		[DispId(0)]
		[IndexerName("_Default")]
		object this[[MarshalAs(UnmanagedType.Struct)] [In] object Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
			[return: MarshalAs(UnmanagedType.IDispatch)]
			get;
		}
	}
}
