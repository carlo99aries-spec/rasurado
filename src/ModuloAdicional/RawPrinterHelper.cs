using System;
using System.IO;
using System.Runtime.InteropServices;

namespace ModuloAdicional
{
	// Token: 0x02000038 RID: 56
	public class RawPrinterHelper
	{
		// Token: 0x060014DC RID: 5340
		[DllImport("winspool.Drv", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode, EntryPoint = "OpenPrinterW", ExactSpelling = true, SetLastError = true)]
		public static extern bool OpenPrinter(string src, ref IntPtr hPrinter, long pd);

		// Token: 0x060014DD RID: 5341
		[DllImport("winspool.Drv", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode, ExactSpelling = true, SetLastError = true)]
		public static extern bool ClosePrinter(IntPtr hPrinter);

		// Token: 0x060014DE RID: 5342
		[DllImport("winspool.Drv", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode, EntryPoint = "StartDocPrinterW", ExactSpelling = true, SetLastError = true)]
		public static extern bool StartDocPrinter(IntPtr hPrinter, int level, ref RawPrinterHelper.DOCINFOW pDI);

		// Token: 0x060014DF RID: 5343
		[DllImport("winspool.Drv", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode, ExactSpelling = true, SetLastError = true)]
		public static extern bool EndDocPrinter(IntPtr hPrinter);

		// Token: 0x060014E0 RID: 5344
		[DllImport("winspool.Drv", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode, ExactSpelling = true, SetLastError = true)]
		public static extern bool StartPagePrinter(IntPtr hPrinter);

		// Token: 0x060014E1 RID: 5345
		[DllImport("winspool.Drv", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode, ExactSpelling = true, SetLastError = true)]
		public static extern bool EndPagePrinter(IntPtr hPrinter);

		// Token: 0x060014E2 RID: 5346
		[DllImport("winspool.Drv", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode, ExactSpelling = true, SetLastError = true)]
		public static extern bool WritePrinter(IntPtr hPrinter, IntPtr pBytes, int dwCount, ref int dwWritten);

		// Token: 0x060014E3 RID: 5347 RVA: 0x00187350 File Offset: 0x00185750
		public static bool SendBytesToPrinter(string szPrinterName, IntPtr pBytes, int dwCount)
		{
			RawPrinterHelper.DOCINFOW docinfow = default(RawPrinterHelper.DOCINFOW);
			docinfow.pDocName = "Ticket de Venta";
			docinfow.pDataType = "RAW";
			bool flag = false;
			IntPtr intPtr = default(IntPtr);
			bool flag2 = RawPrinterHelper.OpenPrinter(szPrinterName, ref intPtr, 0L);
			if (flag2)
			{
				bool flag3 = RawPrinterHelper.StartDocPrinter(intPtr, 1, ref docinfow);
				if (flag3)
				{
					bool flag4 = RawPrinterHelper.StartPagePrinter(intPtr);
					if (flag4)
					{
						int num = default(int);
						flag = RawPrinterHelper.WritePrinter(intPtr, pBytes, dwCount, ref num);
						RawPrinterHelper.EndPagePrinter(intPtr);
					}
					RawPrinterHelper.EndDocPrinter(intPtr);
				}
				RawPrinterHelper.ClosePrinter(intPtr);
			}
			bool flag5 = !flag;
			if (flag5)
			{
				int lastWin32Error = Marshal.GetLastWin32Error();
			}
			return flag;
		}

		// Token: 0x060014E4 RID: 5348 RVA: 0x001873E8 File Offset: 0x001857E8
		public static bool SendFileToPrinter(string szPrinterName, string szFileName)
		{
			FileStream fileStream = new FileStream(szFileName, FileMode.Open);
			BinaryReader binaryReader = new BinaryReader(fileStream);
			checked
			{
				byte[] array = new byte[(int)fileStream.Length + 1];
				array = binaryReader.ReadBytes((int)fileStream.Length);
				IntPtr intPtr = Marshal.AllocCoTaskMem((int)fileStream.Length);
				Marshal.Copy(array, 0, intPtr, (int)fileStream.Length);
				bool flag = RawPrinterHelper.SendBytesToPrinter(szPrinterName, intPtr, (int)fileStream.Length);
				Marshal.FreeCoTaskMem(intPtr);
				return flag;
			}
		}

		// Token: 0x060014E5 RID: 5349 RVA: 0x00187460 File Offset: 0x00185860
		public static object SendStringToPrinter(string szPrinterName, string szString)
		{
			int length = szString.Length;
			IntPtr intPtr = Marshal.StringToCoTaskMemAnsi(szString);
			RawPrinterHelper.SendBytesToPrinter(szPrinterName, intPtr, length);
			Marshal.FreeCoTaskMem(intPtr);
			object obj = default(object);
			return obj;
		}

		// Token: 0x02000039 RID: 57
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
		public struct DOCINFOW
		{
			// Token: 0x0400094A RID: 2378
			[MarshalAs(UnmanagedType.LPWStr)]
			public string pDocName;

			// Token: 0x0400094B RID: 2379
			[MarshalAs(UnmanagedType.LPWStr)]
			public string pOutputFile;

			// Token: 0x0400094C RID: 2380
			[MarshalAs(UnmanagedType.LPWStr)]
			public string pDataType;
		}
	}
}



