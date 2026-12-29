using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using UnityEngine;

[Token(Token = "0x200005A")]
public static class _0024rLwSEC
{
	[Token(Token = "0x200005B")]
	public delegate int _0024DxBeIK(ulong _1, byte[] _2, int _3);

	[Token(Token = "0x200005C")]
	public class _0024KKUBVR
	{
		[Token(Token = "0x40003ED")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x10")]
		public int _0024XZXhaw;

		[Token(Token = "0x40003EE")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x14")]
		public int _0024VrCYTJ;

		[Token(Token = "0x40003EF")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x18")]
		public string _0024wJImoo;

		[Token(Token = "0x40003F0")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		public int _0024JvhmrF;

		[Token(Token = "0x40003F1")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x24")]
		public int _0024zAFByM;

		[Token(Token = "0x40003F2")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		public long _0024VxUcJD;

		[Token(Token = "0x60002AA")]
		[Address(RVA = "0x1A87888", Offset = "0x1A83888", Length = "0x58")]
		public _0024KKUBVR()
		{
			// not recovered: Unmanaged memory load: [3CD4A78]
			object obj = 0;
			object obj2 = this + 24;
			obj2 = obj;
			// not recovered: Method not found @1833880
			base._002Ector();
		}
	}

	[Token(Token = "0x200005D")]
	private class _0024pNimYU
	{
		[Token(Token = "0x40003F3")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x10")]
		public ulong _0024WGmuQL;

		[Token(Token = "0x40003F4")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x18")]
		public long _0024xwapKq;

		[Token(Token = "0x40003F5")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		public long _0024CUatai;

		[Token(Token = "0x60002AB")]
		[Address(RVA = "0x1A86BB8", Offset = "0x1A82BB8", Length = "0x8")]
		public _0024pNimYU()
		{
		}
	}

	[Token(Token = "0x200005E")]
	private struct _0024zbUKsJ
	{
		[Token(Token = "0x40003F6")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public IntPtr _0024mbMQNr;

		[Token(Token = "0x40003F7")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public IntPtr _0024qePsfy;
	}

	[Token(Token = "0x40003CE")]
	public const int _0024XVeSJA = 1;

	[Token(Token = "0x40003CF")]
	public const int _0024Hzlctm = 2;

	[Token(Token = "0x40003D0")]
	public const int _0024URpIDE = 4;

	[Token(Token = "0x40003D1")]
	public const int _0024ycTrhY = 8;

	[Token(Token = "0x40003D2")]
	public const int _0024czrLOB = 16;

	[Token(Token = "0x40003D3")]
	public const int _0024ZjZSok = 32;

	[Token(Token = "0x40003D4")]
	public const int _0024rZRQMP = 64;

	[Token(Token = "0x40003D5")]
	private static readonly string[] _0024KKhhjd;

	[Token(Token = "0x40003D6")]
	private static readonly string[] _0024Hpmgic;

	[Token(Token = "0x40003D7")]
	private static readonly string[] _0024ZXYLJa;

	[Token(Token = "0x40003D8")]
	private static readonly string[] _0024VwfQJM;

	[Token(Token = "0x40003D9")]
	private const string _0024AqjCfE = "";

	[Token(Token = "0x40003DA")]
	private const string _0024FRsLyM = "";

	[Token(Token = "0x40003DB")]
	private const int _0024qrLITH = 4096;

	[Token(Token = "0x40003DC")]
	private const int _0024YpFesa = 40;

	[Token(Token = "0x40003DD")]
	public const int _0024xmGlge = 2;

	[Token(Token = "0x40003DE")]
	private static int _0024gUOXSi;

	[Token(Token = "0x40003DF")]
	private static _0024KKUBVR _0024rCQbQW;

	[Token(Token = "0x40003E0")]
	private static bool _0024rnFdOm;

	[Token(Token = "0x40003E1")]
	private static bool _0024wxHTdq;

	[Token(Token = "0x40003E2")]
	private static bool _0024zZoWhm;

	[Token(Token = "0x40003E3")]
	private static bool _0024rnXzel;

	[Token(Token = "0x40003E4")]
	private static long _0024zPwvMd;

	[Token(Token = "0x40003E5")]
	private static long _0024hWCTsa;

	[Token(Token = "0x40003E6")]
	private static Stopwatch _0024NkypUc;

	[CompilerGenerated]
	[Token(Token = "0x40003E7")]
	private static bool _0024VBvPCo;

	[CompilerGenerated]
	[Token(Token = "0x40003E8")]
	private static int _0024mERDJb;

	[CompilerGenerated]
	[Token(Token = "0x40003E9")]
	private static int _0024vOkAlo;

	[CompilerGenerated]
	[Token(Token = "0x40003EA")]
	private static int _0024mIMdbD;

	[CompilerGenerated]
	[Token(Token = "0x40003EB")]
	private static string _0024YCtVcC;

	[CompilerGenerated]
	[Token(Token = "0x40003EC")]
	private static string _0024UtfJDD;

	[Token(Token = "0x17000047")]
	public static bool _0024ZMneaX
	{
		[Token(Token = "0x600027B")]
		[Address(RVA = "0x1A83A84", Offset = "0x1A7FA84", Length = "0x60")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD7560]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v40 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Method not found @18338EC
			// not recovered: Unmanaged memory load: [v42 @ X8_v4+31]
			return false;
		}
	}

	[Token(Token = "0x17000048")]
	public static bool _0024TuhcKq
	{
		[CompilerGenerated]
		[Token(Token = "0x600027C")]
		[Address(RVA = "0x1A83AE4", Offset = "0x1A7FAE4", Length = "0x58")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD7560]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v40 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v42 @ X8_v4+50]
			return false;
		}
		[CompilerGenerated]
		[Token(Token = "0x600027D")]
		[Address(RVA = "0x1A83B3C", Offset = "0x1A7FB3C", Length = "0x60")]
		private set
		{
			// not recovered: Unmanaged memory load: [3CD7560]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v43 @ X0_v3+98]
			object obj3 = 0;
		}
	}

	[Token(Token = "0x17000049")]
	public static int _0024RNniif
	{
		[CompilerGenerated]
		[Token(Token = "0x600027E")]
		[Address(RVA = "0x1A83B9C", Offset = "0x1A7FB9C", Length = "0x58")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD7560]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v40 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v42 @ X8_v4+54]
			return 0;
		}
		[CompilerGenerated]
		[Token(Token = "0x600027F")]
		[Address(RVA = "0x1A83BF4", Offset = "0x1A7FBF4", Length = "0x5C")]
		private set
		{
			// not recovered: Unmanaged memory load: [3CD7560]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v43 @ X0_v3+98]
			object obj3 = 0;
		}
	}

	[Token(Token = "0x1700004A")]
	public static int _0024rBVOZE
	{
		[CompilerGenerated]
		[Token(Token = "0x6000280")]
		[Address(RVA = "0x1A83C50", Offset = "0x1A7FC50", Length = "0x58")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD7560]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v40 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v42 @ X8_v4+58]
			return 0;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000281")]
		[Address(RVA = "0x1A83CA8", Offset = "0x1A7FCA8", Length = "0x5C")]
		private set
		{
			// not recovered: Unmanaged memory load: [3CD7560]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v43 @ X0_v3+98]
			object obj3 = 0;
		}
	}

	[Token(Token = "0x1700004B")]
	public static int _0024RDPaOs
	{
		[CompilerGenerated]
		[Token(Token = "0x6000282")]
		[Address(RVA = "0x1A83D04", Offset = "0x1A7FD04", Length = "0x58")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD7560]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v40 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v42 @ X8_v4+5C]
			return 0;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000283")]
		[Address(RVA = "0x1A83D5C", Offset = "0x1A7FD5C", Length = "0x5C")]
		private set
		{
			// not recovered: Unmanaged memory load: [3CD7560]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v43 @ X0_v3+98]
			object obj3 = 0;
		}
	}

	[Token(Token = "0x1700004C")]
	public static string _0024yOjqiO
	{
		[CompilerGenerated]
		[Token(Token = "0x6000284")]
		[Address(RVA = "0x1A83DB8", Offset = "0x1A7FDB8", Length = "0x58")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD7560]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v40 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v42 @ X8_v4+60]
			return (string)0;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000285")]
		[Address(RVA = "0x1A83E10", Offset = "0x1A7FE10", Length = "0x68")]
		private set
		{
			// not recovered: Unmanaged memory load: [3CD7560]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v43 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v43 @ X0_v3+98]
			object obj4 = (nint)0 + (nint)96;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700004D")]
	public static string _0024WGppCI
	{
		[CompilerGenerated]
		[Token(Token = "0x6000286")]
		[Address(RVA = "0x1A83E78", Offset = "0x1A7FE78", Length = "0x58")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD7560]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v40 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v42 @ X8_v4+68]
			return (string)0;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000287")]
		[Address(RVA = "0x1A83ED0", Offset = "0x1A7FED0", Length = "0x68")]
		private set
		{
			// not recovered: Unmanaged memory load: [3CD7560]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v43 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v43 @ X0_v3+98]
			object obj4 = (nint)0 + (nint)104;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700004E")]
	public static bool _0024OrCBuW
	{
		[Token(Token = "0x6000288")]
		[Address(RVA = "0x1A83F38", Offset = "0x1A7FF38", Length = "0x94")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD7560]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v56 @ X0_v6+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v58 @ X8_v7+20]
			nint num = 0;
			// not recovered: Unmanaged memory load: [v58 @ X8_v7+54]
			object obj4 = num & 0;
			bool flag = obj4 == null;
			return !flag;
		}
	}

	[Token(Token = "0x1700004F")]
	public static bool _0024IVYkWz
	{
		[Token(Token = "0x6000289")]
		[Address(RVA = "0x1A83FCC", Offset = "0x1A7FFCC", Length = "0x94")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD7560]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v56 @ X0_v6+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v58 @ X8_v7+54]
			nint num = 0;
			// not recovered: Unmanaged memory load: [v58 @ X8_v7+20]
			object obj4 = num & 0;
			return (byte)(obj4 & 1) != 0;
		}
	}

	[Token(Token = "0x17000050")]
	public unsafe static float _0024qpRVuG
	{
		[Token(Token = "0x600028A")]
		[Address(RVA = "0x1A84060", Offset = "0x1A80060", Length = "0xD4")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD7560]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v44 @ X0_v3+98]
			long num = Interlocked.Read(ref *(long*)((nint)0 + (nint)64));
			object obj3 = obj;
			// not recovered: Unmanaged memory load: [v50 @ X8_v5+98]
			object obj4 = 0;
			// not recovered: Method not found @18338EC
			// not recovered: Unmanaged memory load: [v52 @ X8_v6+31]
			bool flag = (nint)0 == 0;
			double num2 = 1.0;
			if (flag)
			{
				bool flag2 = num < 1;
				num2 = 0.0;
				if (!flag2)
				{
					object obj5 = obj;
					// not recovered: Unmanaged memory load: [v124 @ X8_v7+98]
					long num3 = Interlocked.Read(ref *(long*)((nint)0 + (nint)56));
					long num4 = num3 / num;
					bool flag3 = num4 < 0;
					num2 = 0.0;
					if (!flag3)
					{
						bool flag4 = !((double)num4 > 1.0);
						num2 = num4;
						if (!flag4)
						{
							num2 = 1.0;
						}
					}
				}
			}
			return (float)num2;
		}
	}

	[Token(Token = "0x600028B")]
	[Address(RVA = "0x1A84134", Offset = "0x1A80134", Length = "0x264")]
	public static void _0024cjIZoM()
	{
		// not recovered: Unmanaged memory load: [3CD7560]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v47 @ X0_v3+98]
		object obj3 = 0;
		_ = 0;
		// not recovered: Unmanaged memory load: [v47 @ X0_v3+98]
		object obj4 = (nint)0 + (nint)40;
		// not recovered: Method not found @1833880
		object obj5 = obj;
		// not recovered: Unmanaged memory load: [v54 @ X8_v6+98]
		object obj6 = 0;
		_ = 0;
		// not recovered: Method not found @18338EC
		object obj7 = obj;
		// not recovered: Unmanaged memory load: [v57 @ X8_v8+98]
		object obj8 = 0;
		_ = 0;
		// not recovered: Method not found @18338EC
		object obj9 = obj;
		// not recovered: Unmanaged memory load: [v60 @ X8_v10+98]
		object obj10 = 0;
		_ = 0;
		// not recovered: Method not found @18338EC
		object obj11 = obj;
		// not recovered: Unmanaged memory load: [v152 @ X0_v19+98]
		object obj12 = 0;
		_ = 0;
		// not recovered: Unmanaged memory load: [v152 @ X0_v19+98]
		object obj13 = 0;
		_ = 0;
		// not recovered: Unmanaged memory load: [v152 @ X0_v19+98]
		object obj14 = 0;
		_ = 0;
		// not recovered: Unmanaged memory load: [v152 @ X0_v19+98]
		object obj15 = 0;
		_ = 0;
		// not recovered: Unmanaged memory load: [v152 @ X0_v19+98]
		object obj16 = 0;
		_ = 0;
		// not recovered: Unmanaged memory load: [v152 @ X0_v19+98]
		object obj17 = 0;
		_ = 0;
		// not recovered: Unmanaged memory load: [3CD4A78]
		object obj18 = 0;
		// not recovered: Unmanaged memory load: [v152 @ X0_v19+98]
		object obj19 = 0;
		_ = 0;
		// not recovered: Unmanaged memory load: [v152 @ X0_v19+98]
		object obj20 = 0;
		// not recovered: Unmanaged memory load: [v152 @ X0_v19+98]
		object obj21 = (nint)0 + (nint)96;
		// not recovered: Method not found @1833880
		object obj22 = obj;
		// not recovered: Unmanaged memory load: [v175 @ X0_v24+98]
		object obj23 = 0;
		// not recovered: Unmanaged memory load: [v175 @ X0_v24+98]
		object obj24 = (nint)0 + (nint)104;
		// not recovered: Method not found @1833880
		object obj25 = obj;
		// not recovered: Unmanaged memory load: [v182 @ X8_v36+98]
		object obj26 = 0;
		_ = 0;
		// not recovered: Unmanaged memory load: [v182 @ X8_v36+98]
		object obj27 = (nint)0 + (nint)72;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x600028C")]
	[Address(RVA = "0x1A84398", Offset = "0x1A80398", Length = "0x1CC")]
	public static void _0024GVWdIF()
	{
		// not recovered: Unmanaged memory load: [3CD9170]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD7560]
		object obj2 = 0;
		object obj3 = new object();
		object obj4 = obj2;
		// not recovered: Unmanaged memory load: [v58 @ X0_v5+98]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [v60 @ X8_v4+30]
		if ((nint)0 == 0)
		{
			_ = 1;
			string dataPath = Application.dataPath;
			object obj6 = obj3 + 16;
			obj6 = dataPath;
			// not recovered: Method not found @1833880
			string deviceModel = SystemInfo.deviceModel;
			object obj7 = obj3 + 24;
			obj7 = deviceModel;
			// not recovered: Method not found @1833880
			Stopwatch stopwatch = Stopwatch.StartNew();
			object obj8 = obj2;
			// not recovered: Unmanaged memory load: [v143 @ X8_v10+98]
			object obj9 = 0;
			// not recovered: Unmanaged memory load: [v143 @ X8_v10+98]
			object obj10 = (nint)0 + (nint)72;
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [3CD9180]
			object obj11 = 0;
			object obj12 = default;
			ThreadStart start = new ThreadStart(obj3, (IntPtr)obj12);
			// not recovered: Unmanaged memory load: [3CD9188]
			obj12 = 0;
			// not recovered: Unmanaged memory load: [3CD9190]
			object obj13 = 0;
			Thread thread = new Thread(start);
			thread.IsBackground = true;
			thread.Priority = ThreadPriority.BelowNormal;
			thread.Start();
		}
	}

	[Token(Token = "0x600028D")]
	[Address(RVA = "0x1A8456C", Offset = "0x1A8056C", Length = "0x110")]
	private static void _0024yamHjQ(Func<_0024KKUBVR> _1)
	{
		// not recovered: Indirect call: _1.invoke_impl (System.IntPtr) (should have been resolved before IL gen)
		// not recovered: Unmanaged memory load: [3CD7560]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v42 @ X0_v5+10]
		object obj4 = default;
		if ((nint)0 == 0)
		{
			object obj3 = obj4;
		}
		else
		{
			// not recovered: Unmanaged memory load: [v94 @ X0_v12+98]
			object obj5 = 0;
			// not recovered: Method not found @18338EC
			// not recovered: Unmanaged memory load: [v96 @ X8_v11+32]
			bool flag = (nint)0 == 0;
			object obj6 = !flag;
			object obj3 = obj4;
			if (obj6 == null)
			{
				Thread.Sleep(2000);
				// not recovered: Indirect call: _1.invoke_impl (System.IntPtr) (should have been resolved before IL gen)
				// not recovered: Unmanaged memory load: [v42 @ X0_v5+10]
				nint num = 0;
				// not recovered: Unmanaged memory load: [v54 @ X0_v16+10]
				object obj7 = num & 0;
				// not recovered: Unmanaged memory load: [v42 @ X0_v5+14]
				nint num2 = 0;
				// not recovered: Unmanaged memory load: [v54 @ X0_v16+14]
				object obj8 = num2 | 0;
				object obj9 = default;
				obj3 = obj9;
			}
		}
		object obj10 = obj;
		// not recovered: Unmanaged memory load: [v110 @ X8_v7+98]
		object obj11 = 0;
		// not recovered: Unmanaged memory load: [v110 @ X8_v7+98]
		object obj12 = (nint)0 + (nint)40;
		// not recovered: Method not found @1833880
		// not recovered: Method not found @18338EC
		object obj13 = obj;
		// not recovered: Unmanaged memory load: [v118 @ X8_v9+98]
		object obj14 = 0;
		_ = 1;
	}

	[Token(Token = "0x600028E")]
	[Address(RVA = "0x1A8467C", Offset = "0x1A8067C", Length = "0xA48")]
	public unsafe static void _0024indNUe()
	{
		// not recovered: Unmanaged memory load: [3CD7560]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v266 @ X0_v203+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v79 @ X8_v7+50]
		if ((nint)0 != 0)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [v266 @ X0_v203+98]
		object obj4 = 0;
		_ = 1;
		// not recovered: Unmanaged memory load: [v266 @ X0_v203+98]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [v269 @ X8_v144+28]
		object obj27;
		object obj28;
		if ((nint)0 != 0)
		{
			// not recovered: Method not found @18338EC
			object obj6 = obj;
			// not recovered: Unmanaged memory load: [v274 @ X8_v151+98]
			obj5 = 0;
			// not recovered: Unmanaged memory load: [v269 @ X8_v144+31]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v269 @ X8_v144+28]
				object obj7 = 0;
				// not recovered: Unmanaged memory load: [v269 @ X8_v144+28]
				if ((nint)0 == 0)
				{
					goto IL_0898;
				}
				// not recovered: Unmanaged memory load: [v276 @ X8_v153+10]
				object obj8 = 0;
				bool isDebugBuild = Debug.isDebugBuild;
				// not recovered: Unmanaged memory load: [v276 @ X8_v153+10]
				object obj9 = 0 & 0xFFFFFFBFL;
				bool flag = !isDebugBuild;
				object obj10 = !flag;
				object obj11 = ~obj10;
				if (obj11 == null)
				{
					obj8 = obj9;
				}
				object obj12 = obj;
				// not recovered: Unmanaged memory load: [v533 @ X0_v221+98]
				object obj13 = 0;
				bool isDebugBuild2 = Debug.isDebugBuild;
				object obj14 = obj;
				// not recovered: Unmanaged memory load: [v931 @ X0_v234+98]
				object obj15 = 0;
				// not recovered: Unmanaged memory load: [v560 @ X9_v24+28]
				object obj16 = 0;
				if (isDebugBuild2)
				{
					// not recovered: Unmanaged memory load: [v560 @ X9_v24+28]
					if ((nint)0 == 0)
					{
						goto IL_0898;
					}
					// not recovered: Unmanaged memory load: [v338 @ X9_v25+14]
					object obj17 = 0;
				}
				else
				{
					// not recovered: Unmanaged memory load: [v560 @ X9_v24+28]
					if ((nint)0 == 0)
					{
						goto IL_0898;
					}
					// not recovered: Unmanaged memory load: [v338 @ X9_v25+14]
					object obj17 = 0 & 0xFFFFFFDFL;
				}
				// not recovered: Unmanaged memory load: [v931 @ X0_v234+98]
				object obj18 = 0;
				// not recovered: Unmanaged memory load: [v931 @ X0_v234+98]
				object obj19 = 0;
				// not recovered: Unmanaged memory load: [v677 @ X8_v166+54]
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [v677 @ X8_v166+28]
					object obj20 = 0;
					// not recovered: Unmanaged memory load: [v677 @ X8_v166+28]
					if ((nint)0 == 0)
					{
						goto IL_0898;
					}
					// not recovered: Unmanaged memory load: [v369 @ X8_v187+24]
					object obj21 = 0;
				}
				else
				{
					object obj21 = 0;
				}
				// not recovered: Unmanaged memory load: [v931 @ X0_v234+98]
				object obj22 = 0;
				// not recovered: Unmanaged memory load: [v931 @ X0_v234+98]
				object obj23 = 0;
				// not recovered: Unmanaged memory load: [v860 @ X8_v174+54]
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [v860 @ X8_v174+28]
					if ((nint)0 == 0)
					{
						goto IL_0898;
					}
					// not recovered: Unmanaged memory load: [v860 @ X8_v174+28]
					object obj24 = (nint)0 + (nint)24;
				}
				else
				{
					// not recovered: Unmanaged memory load: [3CD4A78]
					object obj24 = 0;
				}
				// not recovered: Unmanaged memory load: [v931 @ X0_v234+98]
				object obj25 = 0;
				// not recovered: Unmanaged memory load: [v931 @ X0_v234+98]
				object obj26 = (nint)0 + (nint)96;
				// not recovered: Method not found @1833880
				obj27 = 1;
				obj28 = 0;
				goto IL_0c1e;
			}
		}
		// not recovered: Method not found @18338EC
		// not recovered: Unmanaged memory load: [v269 @ X8_v144+31]
		if ((nint)0 != 0)
		{
			obj27 = 0;
		}
		else
		{
			object obj29 = obj;
			// not recovered: Unmanaged memory load: [v462 @ X0_v9+98]
			object obj30 = 0;
			_ = 8;
			obj27 = 0;
		}
		obj28 = 1;
		goto IL_0c1e;
		IL_0898:
		NullReferenceException ex = new NullReferenceException();
		goto IL_08a6;
		IL_0c1e:
		object obj31 = obj;
		// not recovered: Unmanaged memory load: [v470 @ X8_v15+98]
		object obj32 = 0;
		// not recovered: Method not found @18338EC
		// not recovered: Unmanaged memory load: [v471 @ X8_v16+33]
		if ((nint)0 != 0)
		{
			object obj33 = obj;
			// not recovered: Unmanaged memory load: [v525 @ X0_v180+98]
			object obj34 = 0;
			if (obj28 != null)
			{
			}
			bool isDebugBuild3 = Debug.isDebugBuild;
			bool flag2 = !isDebugBuild3;
			object obj35 = !flag2;
			object obj36 = ~obj35;
			object obj37 = ((obj36 != null) ? ((object)64) : ((object)0));
			object obj38 = obj;
			// not recovered: Unmanaged memory load: [v527 @ X8_v131+54]
			object obj39 = obj37 | 0;
			// not recovered: Unmanaged memory load: [v493 @ X0_v11+98]
			object obj40 = 0;
			obj27 = 1;
		}
		// not recovered: Method not found @18338EC
		object obj41 = obj;
		// not recovered: Unmanaged memory load: [v512 @ X8_v18+98]
		object obj42 = 0;
		_ = 1;
		// not recovered: Unmanaged memory load: [v512 @ X8_v18+98]
		object obj43 = 0;
		// not recovered: Unmanaged memory load: [v513 @ X8_v19+48]
		if ((nint)0 == 0)
		{
			return;
		}
		bool flag3 = obj27 == null;
		object obj44 = !flag3;
		if (obj44 == null)
		{
		}
		if (!Debug.isDebugBuild)
		{
			return;
		}
		object obj45 = obj;
		// not recovered: Unmanaged memory load: [v739 @ X0_v131+98]
		object obj46 = 0;
		// not recovered: Unmanaged memory load: [v604 @ X8_v25+54]
		bool flag4 = (nint)0 == 0;
		object obj47 = !flag4;
		object obj49;
		string text2;
		if (obj47 == null)
		{
			// not recovered: Unmanaged memory load: [v739 @ X0_v131+98]
			object obj48 = 0;
			// not recovered: Unmanaged memory load: [v668 @ X8_v118+58]
			if ((nint)0 == 0)
			{
				string text = _0024heeIMv._0024GSIWlx(138);
				obj49 = 1;
				text2 = text;
				goto IL_0b60;
			}
		}
		// not recovered: Unmanaged memory load: [v739 @ X0_v131+98]
		object obj50 = 0;
		// not recovered: Unmanaged memory load: [v672 @ X8_v79+54]
		string text3;
		if ((nint)0 == 0)
		{
			// not recovered: Unmanaged memory load: [3CD4A78]
			object obj51 = 0;
			text3 = (string)obj51;
			obj49 = 0;
		}
		else
		{
			// not recovered: Unmanaged memory load: [v739 @ X0_v131+98]
			object obj52 = 0;
			// not recovered: Unmanaged memory load: [v741 @ X8_v104+54]
			string text4 = _0024vEzfFe(0);
			string text5 = _0024heeIMv._0024GSIWlx(136);
			object obj53 = obj;
			// not recovered: Unmanaged memory load: [v884 @ X0_v139+98]
			object obj54 = 0;
			// not recovered: Unmanaged memory load: [v724 @ X8_v111+60]
			string text6 = text4 + text5 + (string)0;
			obj49 = 1;
			text3 = text6;
		}
		object obj55 = obj;
		// not recovered: Unmanaged memory load: [v784 @ X0_v104+98]
		object obj56 = 0;
		// not recovered: Unmanaged memory load: [v786 @ X8_v84+58]
		string text10;
		if ((nint)0 != 0)
		{
			// not recovered: Unmanaged memory load: [v672 @ X8_v79+54]
			bool flag5 = (nint)0 == 0;
			object obj57 = !flag5;
			if (obj57 == null)
			{
			}
			string text7 = _0024heeIMv._0024GSIWlx(137);
			object obj58 = obj;
			// not recovered: Unmanaged memory load: [v907 @ X0_v113+98]
			object obj59 = 0;
			// not recovered: Unmanaged memory load: [v856 @ X8_v93+58]
			string text8 = _0024vEzfFe(0);
			string text9 = text7 + text8;
			text10 = text9;
			obj49 = 1;
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CD4A78]
			object obj60 = 0;
			text10 = (string)obj60;
		}
		string text11 = text3 + text10;
		text2 = text11;
		goto IL_0b60;
		IL_0b60:
		object obj61 = obj;
		// not recovered: Unmanaged memory load: [v827 @ X0_v22+98]
		object obj62 = 0;
		// not recovered: Unmanaged memory load: [v827 @ X0_v22+98]
		object obj63 = (nint)0 + (nint)104;
		// not recovered: Method not found @1833880
		object obj64 = obj;
		// not recovered: Unmanaged memory load: [v862 @ X8_v33+98]
		object obj65 = 0;
		// not recovered: Unmanaged memory load: [v863 @ X8_v34+28]
		if ((nint)0 == 0)
		{
			return;
		}
		// not recovered: Unmanaged memory load: [3CD4B68]
		object obj66 = 0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		object obj67 = obj;
		string[] array = default;
		if (array != null)
		{
			// not recovered: Unmanaged memory load: [v354 @ X0_v29+98]
			object obj68 = 0;
			object obj69 = array + 32;
			// not recovered: Unmanaged memory load: [v937 @ X8_v42+68]
			obj69 = 0;
			// not recovered: Method not found @1833880
			bool flag6 = obj49 == null;
			object obj70 = !flag6;
			if (obj70 == null)
			{
			}
			string text12 = _0024heeIMv._0024GSIWlx(139);
			object obj71 = array + 40;
			obj71 = text12;
			// not recovered: Method not found @1833880
			object obj72 = obj;
			// not recovered: Unmanaged memory load: [v957 @ X8_v45+98]
			object obj73 = 0;
			// not recovered: Unmanaged memory load: [v958 @ X8_v46+28]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v958 @ X8_v46+28]
				int num = (int)((nint)0 + (nint)32);
				string text13 = ((int*)num)->ToString();
				bool flag7 = array.Length < 2;
				object obj74 = !flag7;
				object obj75 = array.Length - 2;
				bool flag8 = obj75 == null;
				object obj76 = ~obj74;
				object obj77 = obj76 | flag8;
				if (obj77 == null)
				{
					object obj78 = array + 48;
					obj78 = text13;
					// not recovered: Method not found @1833880
					string text14 = _0024heeIMv._0024GSIWlx(140);
					object obj79 = array + 56;
					obj79 = text14;
					// not recovered: Method not found @1833880
					object obj80 = obj;
					// not recovered: Unmanaged memory load: [v969 @ X8_v50+98]
					object obj81 = 0;
					// not recovered: Unmanaged memory load: [v970 @ X8_v51+28]
					if ((nint)0 == 0)
					{
						goto IL_0898;
					}
					// not recovered: Not implemented instruction: "Instruction SMULH not yet implemented."
					long num2 = default;
					string text15 = num2.ToString();
					bool flag9 = array.Length < 4;
					object obj82 = !flag9;
					object obj83 = array.Length - 4;
					bool flag10 = obj83 == null;
					object obj84 = ~obj82;
					object obj85 = obj84 | flag10;
					if (obj85 == null)
					{
						object obj86 = array + 64;
						obj86 = text15;
						// not recovered: Method not found @1833880
						string text16 = _0024heeIMv._0024GSIWlx(141);
						// not recovered: Unmanaged memory load: [v348 @ X21_v6-28]
						bool flag11 = (nint)0 < (nint)5;
						object obj87 = !flag11;
						// not recovered: Unmanaged memory load: [v348 @ X21_v6-28]
						object obj88 = -5;
						bool flag12 = obj88 == null;
						object obj89 = ~obj87;
						object obj90 = obj89 | flag12;
						if (obj90 == null)
						{
							object obj91 = array + 72;
							obj91 = text16;
							// not recovered: Method not found @1833880
							object obj92 = obj;
							// not recovered: Unmanaged memory load: [v990 @ X8_v57+98]
							object obj93 = 0;
							// not recovered: Unmanaged memory load: [v374 @ X8_v58+48]
							if ((nint)0 == 0)
							{
								goto IL_0898;
							}
							// not recovered: Unmanaged memory load: [v374 @ X8_v58+48]
							TimeSpan elapsed = ((Stopwatch)0).Elapsed;
							TimeSpan timeSpan = default;
							double totalSeconds = timeSpan.TotalSeconds;
							string text17 = _0024heeIMv._0024GSIWlx(142);
							double num3 = default;
							string text18 = num3.ToString(text17);
							bool flag13 = array.Length < 6;
							object obj94 = !flag13;
							object obj95 = array.Length - 6;
							bool flag14 = obj95 == null;
							object obj96 = ~obj94;
							object obj97 = obj96 | flag14;
							if (obj97 == null)
							{
								object obj98 = array + 80;
								obj98 = text18;
								// not recovered: Method not found @1833880
								string text19 = _0024heeIMv._0024GSIWlx(143);
								object obj99 = array + 88;
								obj99 = text19;
								// not recovered: Method not found @1833880
								string text20 = string.Concat(array);
								object obj100 = obj;
								// not recovered: Unmanaged memory load: [v1033 @ X0_v76+98]
								object obj101 = 0;
								// not recovered: Unmanaged memory load: [v1033 @ X0_v76+98]
								object obj102 = (nint)0 + (nint)104;
								// not recovered: Method not found @1833880
								return;
							}
						}
					}
				}
				goto IL_08a6;
			}
		}
		goto IL_0898;
		IL_08a6:
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x600028F")]
	[Address(RVA = "0x1A850C4", Offset = "0x1A810C4", Length = "0x10")]
	public static int _0024WMdvTU(int _1, bool _2)
	{
		int num = default;
		int result = (int)(num & 0xFFFFFFBFL);
		bool flag = !_2;
		object obj = !flag;
		object obj2 = ~obj;
		if (obj2 == null)
		{
		}
		return result;
	}

	[Token(Token = "0x6000290")]
	[Address(RVA = "0x1A850D4", Offset = "0x1A810D4", Length = "0x160")]
	public static string _0024vEzfFe(int _1)
	{
		// not recovered: Unmanaged memory load: [3CD4A78]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD7560]
		object obj2 = 0;
		string text = (string)obj;
		object obj3 = obj2;
		object obj4 = 0;
		object obj5 = 0;
		int num2 = default;
		int num = num2;
		object obj6 = 0;
		object obj7 = 0;
		object obj8 = 0;
		int num3 = num2;
		object obj9 = obj2;
		string text2 = (string)obj;
		while (true)
		{
			// not recovered: Unmanaged memory load: [v113 @ X8_v7+98]
			object obj10 = 0;
			object obj11 = obj10;
			if (obj10 != null)
			{
				object obj12 = obj7;
				// not recovered: Unmanaged memory load: [v229 @ X9_v7+18]
				if ((nint)obj12 < 0)
				{
					int num4 = num2 >> (int)obj7;
					if ((num4 & 1) != 0)
					{
						if (text2 == null)
						{
							goto IL_019b;
						}
						string text4;
						if (text2._stringLength > 0)
						{
							bool flag = obj8 == null;
							object obj13 = !flag;
							if (obj13 == null)
							{
								obj8 = 1;
							}
							string text3 = _0024heeIMv._0024GSIWlx(66);
							object obj14 = obj2;
							// not recovered: Unmanaged memory load: [v289 @ X8_v14+98]
							object obj15 = 0;
							obj11 = obj15;
							if (obj15 == null)
							{
								goto IL_019b;
							}
							text4 = text3;
						}
						else
						{
							text4 = (string)obj;
						}
						object obj16 = obj7;
						// not recovered: Unmanaged memory load: [v229 @ X9_v7+18]
						bool flag2 = (nint)obj16 < 0;
						object obj17 = !flag2;
						if (obj17 != null)
						{
							break;
						}
						object obj18 = obj11 + obj7;
						string text5 = text2;
						string text6 = text4;
						// not recovered: Unmanaged memory load: [v290 @ X8_v11+20]
						string text7 = text5 + text6 + (string)0;
						obj9 = obj2;
						num3 = (int)text7;
						text2 = text7;
					}
					obj7++;
					bool flag3 = obj6 == null;
					object obj19 = !flag3;
					if (obj19 == null)
					{
						obj4 = obj7;
						obj5 = obj8;
						num = num3;
						obj3 = obj9;
						text = text2;
						obj6 = 1;
						obj7 = obj4;
						obj8 = obj5;
						num3 = num;
						obj9 = obj3;
						text2 = text;
					}
					continue;
				}
				return text2;
			}
			goto IL_019b;
			IL_019b:
			NullReferenceException ex = new NullReferenceException();
			break;
		}
		return (string)(object)new IndexOutOfRangeException();
	}

	[Token(Token = "0x6000291")]
	[Address(RVA = "0x1A85234", Offset = "0x1A81234", Length = "0xFC")]
	public static bool _0024OjzppP(string _1)
	{
		// not recovered: Unmanaged memory load: [3CD4A78]
		object obj = 0;
		string text = default;
		if (text == null)
		{
		}
		object obj10;
		if (obj != null)
		{
			// not recovered: Unmanaged memory load: [3CD7560]
			object obj2 = 0;
			string text2 = ((string)obj).ToLowerInvariant();
			object obj3 = obj2;
			// not recovered: Unmanaged memory load: [v141 @ X8_v7+98]
			object obj4 = 0;
			// not recovered: Unmanaged memory load: [v105 @ X8_v8+8]
			object obj5 = 0;
			// not recovered: Unmanaged memory load: [v105 @ X8_v8+8]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v111 @ X20_v6+18]
				bool flag = (nint)0 < (nint)0;
				// not recovered: Unmanaged memory load: [v111 @ X20_v6+18]
				bool flag2 = (nint)0 == 0;
				// not recovered: Unmanaged memory load: [v111 @ X20_v6+18]
				nint num = 0;
				// not recovered: Unmanaged memory load: [v111 @ X20_v6+18]
				object obj6 = num ^ 0;
				// not recovered: Unmanaged memory load: [v111 @ X20_v6+18]
				object obj7 = 0 & obj6;
				bool flag3 = (nint)obj7 < 0;
				bool flag4 = flag == flag3;
				object obj8 = !flag2;
				object obj9 = flag4 & obj8;
				// not recovered: Unmanaged memory load: [v111 @ X20_v6+18]
				bool flag5 = (nint)0 < (nint)1;
				obj10 = obj9;
				if (flag5)
				{
					goto IL_027f;
				}
				// not recovered: Unmanaged memory load: [v111 @ X20_v6+18]
				object obj11 = 0 & 0xFFFFFFFFL;
				// not recovered: Unmanaged memory load: [v105 @ X8_v8+8]
				object obj12 = (nint)0 + (nint)32;
				object obj13 = 0;
				object obj14 = obj9;
				while (true)
				{
					bool flag6 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj13) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj11);
					object obj15 = !flag6;
					if (obj15 != null)
					{
						break;
					}
					if (text2 != null)
					{
						// not recovered: Unmanaged memory load: [v67 @ X23_v5+v69 @ X22_v6*8]
						bool flag7 = text2.Contains((string)0);
						bool flag8 = !flag7;
						object obj16 = !flag8;
						obj10 = obj14;
						if (obj16 == null)
						{
							// not recovered: Unmanaged memory load: [v111 @ X20_v6+18]
							obj11 = 0;
							obj13++;
							object obj17 = obj13;
							// not recovered: Unmanaged memory load: [v111 @ X20_v6+18]
							object obj18 = obj17 - 0;
							bool flag9 = (nint)obj18 < 0;
							object obj19 = obj13;
							// not recovered: Unmanaged memory load: [v111 @ X20_v6+18]
							object obj20 = obj19 ^ 0;
							object obj21 = obj13 ^ obj18;
							object obj22 = obj20 & obj21;
							bool flag10 = (nint)obj22 < 0;
							bool flag11 = flag9 == flag10;
							object obj23 = !flag11;
							object obj24 = obj13;
							// not recovered: Unmanaged memory load: [v111 @ X20_v6+18]
							bool flag12 = (nint)obj24 < 0;
							obj10 = obj23;
							obj14 = obj23;
							if (flag12)
							{
								continue;
							}
						}
						goto IL_027f;
					}
					goto IL_0292;
				}
				goto IL_02a0;
			}
		}
		goto IL_0292;
		IL_0292:
		NullReferenceException ex = new NullReferenceException();
		goto IL_02a0;
		IL_02a0:
		IndexOutOfRangeException ex2 = new IndexOutOfRangeException();
		return (byte)(int)ex2 != 0;
		IL_027f:
		return (byte)(obj10 & 1) != 0;
	}

	[Token(Token = "0x6000292")]
	[Address(RVA = "0x1A85330", Offset = "0x1A81330", Length = "0x110")]
	public static bool _0024MLuTyX(string _1)
	{
		string value = _0024heeIMv._0024GSIWlx(144);
		bool flag4;
		if (_1 != null)
		{
			bool flag = _1.StartsWith(value, StringComparison.Ordinal);
			bool flag2 = !flag;
			object obj = !flag2;
			if (obj != null)
			{
				goto IL_017b;
			}
			// not recovered: Unmanaged memory load: [3CD7560]
			object obj2 = 0;
			object obj3 = obj2;
			// not recovered: Unmanaged memory load: [v95 @ X0_v15+98]
			object obj4 = 0;
			// not recovered: Unmanaged memory load: [v101 @ X8_v8+10]
			object obj5 = 0;
			// not recovered: Unmanaged memory load: [v101 @ X8_v8+10]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v105 @ X20_v8+18]
				if ((nint)0 < (nint)1)
				{
					goto IL_017b;
				}
				// not recovered: Unmanaged memory load: [v105 @ X20_v8+18]
				object obj6 = 0 & 0xFFFFFFFFL;
				// not recovered: Unmanaged memory load: [v101 @ X8_v8+10]
				object obj7 = (nint)0 + (nint)32;
				object obj8 = 0;
				while (true)
				{
					bool flag3 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj8) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj6);
					object obj9 = !flag3;
					if (obj9 != null)
					{
						break;
					}
					// not recovered: Unmanaged memory load: [v59 @ X22_v4+v103 @ X21_v7*8]
					flag4 = _1.StartsWith((string)0, StringComparison.Ordinal);
					bool flag5 = !flag4;
					object obj10 = !flag5;
					if (obj10 == null)
					{
						// not recovered: Unmanaged memory load: [v105 @ X20_v8+18]
						obj6 = 0;
						obj8++;
						object obj11 = obj8;
						// not recovered: Unmanaged memory load: [v105 @ X20_v8+18]
						if ((nint)obj11 < 0)
						{
							continue;
						}
					}
					goto IL_01ef;
				}
				IndexOutOfRangeException ex = new IndexOutOfRangeException();
			}
		}
		NullReferenceException ex2 = new NullReferenceException();
		return (byte)(int)ex2 != 0;
		IL_017b:
		flag4 = false;
		goto IL_01ef;
		IL_01ef:
		return flag4;
	}

	[Token(Token = "0x6000293")]
	[Address(RVA = "0x1A85440", Offset = "0x1A81440", Length = "0xD8")]
	private static void _0024EvlOQd(_0024KKUBVR _1, int _2, Func<bool> _3)
	{
		Func<bool> func = default;
		int num;
		if (func != null)
		{
			// not recovered: Unmanaged memory load: [v117 @ X2_v2 (System.Func`1<System.Boolean>)+28]
			num = 0;
			// not recovered: Indirect call: [v117 @ X2_v2 (System.Func`1<System.Boolean>)+18] (should have been resolved before IL gen)
			object obj2 = default;
			object obj = obj2 & 1;
			if (obj == null)
			{
				return;
			}
			if (_1 != null)
			{
				int num2 = _1._0024XZXhaw | _2;
				_1._0024XZXhaw = num2;
				return;
			}
		}
		else
		{
			NullReferenceException ex = new NullReferenceException();
			num = _2;
		}
		NullReferenceException ex2 = new NullReferenceException();
		bool flag = num != 1;
		NullReferenceException ex3 = ex2;
		if (!flag)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Unmanaged memory load: [3CD4FE8]
			object obj3 = 0;
			object obj5 = default;
			object obj4 = obj5;
			num = (int)obj4;
			// not recovered: Method not found @1834088
			object obj7 = default;
			object obj6 = obj7 & 1;
			if (obj6 != null)
			{
				// not recovered: Method not found @3AE3D80
				if (_1 != null)
				{
					int num3 = _1._0024VrCYTJ | _2;
					_1._0024VrCYTJ = num3;
					return;
				}
			}
			else
			{
				// not recovered: Method not found @3AE3E10
				object obj8 = obj5;
				num = 61775872 + 568;
				// not recovered: Method not found @3AE3E20
			}
			NullReferenceException ex4 = new NullReferenceException();
			// not recovered: Method not found @3AE3D80
			ex3 = ex4;
		}
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
	}

	[Token(Token = "0x6000294")]
	[Address(RVA = "0x1A85518", Offset = "0x1A81518", Length = "0x124")]
	private static void _0024slPHHD(_0024KKUBVR _1, string _2)
	{
		object obj = _1 + 24;
		string text = (string)obj;
		string text4;
		if (text._stringLength > 0)
		{
			string text2 = _0024heeIMv._0024GSIWlx(136);
			string text3 = text + text2;
			text4 = text3;
		}
		else
		{
			// not recovered: Unmanaged memory load: [3CD4A78]
			object obj2 = 0;
			text4 = (string)obj2;
		}
		string text5 = _0024kALyIs(_2);
		string text6 = text4 + text5;
		bool flag = text6._stringLength < 41;
		int num = 0;
		string text7 = text6;
		if (!flag)
		{
			string text8 = text6.Substring(0, 40);
			num = 40;
			text7 = text8;
		}
		obj = text7;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x6000295")]
	[Address(RVA = "0x1A8563C", Offset = "0x1A8163C", Length = "0x11C")]
	public static string _0024kALyIs(string _1)
	{
		// not recovered: Unmanaged memory load: [3CD6F20]
		object obj = 0;
		StringBuilder stringBuilder = new StringBuilder();
		if (_1 != null)
		{
			if (_1._stringLength < 1)
			{
				goto IL_01df;
			}
			int num = 0;
			while (true)
			{
				char c = _1[num];
				object obj2 = c - 48;
				object obj3 = obj2 & 0xFFFF;
				bool flag = (nint)obj3 < 10;
				object obj4 = !flag;
				object obj5 = ~obj4;
				if (obj5 == null)
				{
					int num2 = (int)((int)c & 0xFFFFFFDFL);
					object obj6 = num2 - 65;
					object obj7 = obj6 & 0xFFFF;
					bool flag2 = (nint)obj7 < 26;
					object obj8 = !flag2;
					object obj9 = ~obj8;
					if (obj9 == null)
					{
						int num3 = c & 0xFFFF;
						object obj10 = num3 - 32;
						bool flag3 = (nint)obj10 < 63;
						object obj11 = !flag3;
						object obj12 = obj10 - 63;
						bool flag4 = obj12 == null;
						object obj13 = !flag4;
						object obj14 = obj11 & obj13;
						if (obj14 == null)
						{
							object obj15 = 1 << (int)obj10;
							if ((int)(obj15 & -9223372036854751231L) != 0)
							{
								goto IL_017d;
							}
						}
						goto IL_01b0;
					}
				}
				goto IL_017d;
				IL_01b0:
				num++;
				if (num < _1._stringLength)
				{
					continue;
				}
				goto IL_01df;
				IL_017d:
				if (stringBuilder == null)
				{
					break;
				}
				StringBuilder stringBuilder2 = stringBuilder.Append(c);
				goto IL_01b0;
			}
		}
		goto IL_0277;
		IL_0277:
		return (string)(object)new NullReferenceException();
		IL_01df:
		if (stringBuilder != null)
		{
			int length = stringBuilder.Length;
			if (length > 40)
			{
				return stringBuilder.ToString(0, 40);
			}
			nint num4 = (nint)stringBuilder;
			// not recovered: Unmanaged memory load: [v195 @ X8_v7 (Il2CppClass<System.Text.StringBuilder>)+160]
			object obj16 = 0;
			// not recovered: Unmanaged memory load: [v195 @ X8_v7 (Il2CppClass<System.Text.StringBuilder>)+168]
			object obj17 = 0;
			// not recovered: Indirect jump: v153 @ X2_v3 (should have been resolved before IL gen)
		}
		goto IL_0277;
	}

	[Token(Token = "0x6000296")]
	[Address(RVA = "0x1A85758", Offset = "0x1A81758", Length = "0x154")]
	public static bool _0024PoalOU(byte[] _1, _0024KKUBVR _2)
	{
		if (_1 == null || _0024uJNaVh._0024qIXcOe(_1))
		{
			return false;
		}
		string text = _0024heeIMv._0024GSIWlx(145);
		string text2 = BitConverter.ToString(_1, 0, 3);
		string oldValue = _0024heeIMv._0024GSIWlx(146);
		if (text2 != null)
		{
			// not recovered: Unmanaged memory load: [3CD4A78]
			object newValue = 0;
			string text3 = text2.Replace(oldValue, (string)newValue);
			string _3 = text + text3;
			// not recovered: Unmanaged memory load: [3CD7560]
			object obj = 0;
			_0024slPHHD(_2, _3);
			// not recovered: Method not found @18338EC
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v139 @ X8_v14+98]
			object obj3 = 0;
			_ = 1;
			return true;
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	[Token(Token = "0x6000297")]
	[Address(RVA = "0x1A858AC", Offset = "0x1A818AC", Length = "0x210")]
	public static bool _0024NBtvlz(string[] _1, _0024KKUBVR _2)
	{
		if (_1 == null)
		{
			goto IL_04b8;
		}
		object obj = _1.Length;
		bool flag = _1.Length < 0;
		bool flag2 = _1.Length == 0;
		object obj2 = _1.Length ^ _1.Length;
		object obj3 = _1.Length & obj2;
		bool flag3 = (nint)obj3 < 0;
		bool flag4 = flag == flag3;
		object obj4 = !flag2;
		object obj5 = flag4 & obj4;
		bool flag5 = _1.Length < 1;
		object obj6 = obj5;
		if (flag5)
		{
			goto IL_0455;
		}
		object obj7 = 0;
		object obj8 = 0;
		object obj9 = 0;
		object obj10 = obj5;
		while (true)
		{
			bool flag6 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj7) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj);
			object obj11 = !flag6;
			if (obj11 != null)
			{
				break;
			}
			object obj12 = (object)_1 + obj7;
			// not recovered: Unmanaged memory load: [v154 @ X8_v8+20]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v154 @ X8_v8+20]
				int num = ((string)0).IndexOf('/');
				// not recovered: Unmanaged memory load: [v154 @ X8_v8+20]
				int num2 = ((string)0).IndexOf(' ');
				int index = num - 1;
				if (num >= 1)
				{
					int num3 = (int)(num2 & 0x80000000L);
					bool flag7 = num3 == 0;
					object obj13 = !flag7;
					if (obj13 == null)
					{
						object obj14 = num2 + 4;
						if ((nint)obj14 < num)
						{
							// not recovered: Unmanaged memory load: [v154 @ X8_v8+20]
							char c = ((string)0)[index];
							int num4 = c & 0xFFFF;
							if (num4 == 32)
							{
								int index2 = num2 + 3;
								// not recovered: Unmanaged memory load: [v154 @ X8_v8+20]
								char c2 = ((string)0)[index2];
								int num5 = c2 & 0xFFFF;
								if (num5 == 120)
								{
									// not recovered: Unmanaged memory load: [v154 @ X8_v8+20]
									string text = ((string)0).Substring(num);
									bool flag8 = obj9 == null;
									object obj15 = !flag8;
									if (obj15 == null)
									{
										obj9 = 1;
									}
									string value = _0024heeIMv._0024GSIWlx(71);
									if (text == null)
									{
										goto IL_04b8;
									}
									int num6 = text.IndexOf(value, StringComparison.Ordinal);
									int num7 = (int)(num6 & 0x80000000L);
									bool flag9 = num7 == 0;
									object obj16 = !flag9;
									if (obj16 == null)
									{
										bool flag10 = obj8 == null;
										object obj17 = !flag10;
										if (obj17 == null)
										{
											obj8 = 1;
										}
										bool flag11 = _0024MLuTyX(text);
										bool flag12 = !flag11;
										object obj18 = !flag12;
										if (obj18 == null)
										{
											string value2 = _0024heeIMv._0024GSIWlx(147);
											bool flag13 = text.StartsWith(value2, StringComparison.Ordinal);
											bool flag14 = !flag13;
											object obj19 = !flag14;
											if (obj19 == null)
											{
												goto IL_03a0;
											}
										}
										int num8 = text.LastIndexOf('/');
										int startIndex = num8 + 1;
										string _3 = text.Substring(startIndex);
										_0024slPHHD(_2, _3);
										obj6 = obj10;
										goto IL_0455;
									}
								}
							}
						}
					}
				}
				goto IL_03a0;
			}
			goto IL_04b8;
			IL_03a0:
			obj = _1.Length;
			obj7++;
			object obj20 = obj7 - _1.Length;
			bool flag15 = (nint)obj20 < 0;
			object obj21 = obj7 ^ _1.Length;
			object obj22 = obj7 ^ obj20;
			object obj23 = obj21 & obj22;
			bool flag16 = (nint)obj23 < 0;
			bool flag17 = flag15 == flag16;
			object obj24 = !flag17;
			bool flag18 = (nint)obj7 < _1.Length;
			obj6 = obj24;
			obj10 = obj24;
			if (flag18)
			{
				continue;
			}
			goto IL_0455;
		}
		goto IL_04c6;
		IL_0455:
		return (byte)(obj6 & 1) != 0;
		IL_04b8:
		NullReferenceException ex = new NullReferenceException();
		goto IL_04c6;
		IL_04c6:
		IndexOutOfRangeException ex2 = new IndexOutOfRangeException();
		return (byte)(int)ex2 != 0;
	}

	[Token(Token = "0x6000298")]
	[Address(RVA = "0x1A85ABC", Offset = "0x1A81ABC", Length = "0x234")]
	public unsafe static bool _0024rXgfsP(Func<string, int> _1, _0024KKUBVR _2)
	{
		// not recovered: Unmanaged memory load: [3CD60A8]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v52 @ X0_v3+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v54 @ X8_v4+18]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [v54 @ X8_v4+18]
		bool flag = (nint)0 == 0;
		_0024KKUBVR obj5 = _2;
		object obj10;
		object obj6;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [v55 @ X22_v2+18]
			bool flag2 = (nint)0 == 0;
			obj5 = _2;
			if (flag2)
			{
				goto IL_0320;
			}
			// not recovered: Unmanaged memory load: [v55 @ X22_v2+20]
			bool flag3 = (nint)0 == 0;
			obj5 = _2;
			if (!flag3)
			{
				// not recovered: Unmanaged memory load: [v55 @ X22_v2+20]
				int num = ((string)0).LastIndexOf('/');
				int length = num + 1;
				// not recovered: Unmanaged memory load: [v55 @ X22_v2+20]
				string text = ((string)0).Substring(0, length);
				Guid guid = Guid.NewGuid();
				string text2 = _0024heeIMv._0024GSIWlx(148);
				Guid guid2 = default;
				string text3 = guid2.ToString(text2);
				string text4 = text + text3;
				bool flag4 = _1 == null;
				obj6 = 0;
				nint num2 = unchecked((nint)null);
				obj5 = (_0024KKUBVR)(object)text3;
				if (!flag4)
				{
					// not recovered: Unmanaged memory load: [_1 @ X0 (System.Func`2<System.String, System.Int32>)+28]
					num2 = 0;
					// not recovered: Indirect call: [_1 @ X0 (System.Func`2<System.String, System.Int32>)+18] (should have been resolved before IL gen)
					object obj7 = default;
					bool flag5 = (nint)obj7 != 2;
					obj6 = 0;
					obj5 = (_0024KKUBVR)(object)text4;
					if (!flag5)
					{
						// not recovered: Unmanaged memory load: [v55 @ X22_v2+18]
						if ((nint)0 < (nint)1)
						{
							goto IL_0272;
						}
						// not recovered: Unmanaged memory load: [v55 @ X22_v2+18]
						object obj8 = 0 & 0xFFFFFFFFL;
						// not recovered: Unmanaged memory load: [v54 @ X8_v4+18]
						object obj9 = (nint)0 + (nint)32;
						obj5 = (_0024KKUBVR)(object)text4;
						obj10 = 0;
						object obj12 = default;
						while (true)
						{
							bool flag6 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj10) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj8);
							object obj11 = !flag6;
							obj6 = 0;
							if (obj11 != null)
							{
								break;
							}
							// not recovered: Unmanaged memory load: [v123 @ X23_v9+v141 @ X21_v12*8]
							obj5 = (_0024KKUBVR)0;
							// not recovered: Unmanaged memory load: [_1 @ X0 (System.Func`2<System.String, System.Int32>)+28]
							num2 = 0;
							// not recovered: Indirect call: [_1 @ X0 (System.Func`2<System.String, System.Int32>)+18] (should have been resolved before IL gen)
							if ((nint)obj12 == 2)
							{
								// not recovered: Unmanaged memory load: [v55 @ X22_v2+18]
								obj8 = 0;
								obj10++;
								object obj13 = obj10;
								// not recovered: Unmanaged memory load: [v55 @ X22_v2+18]
								if ((nint)obj13 < 0)
								{
									continue;
								}
								goto IL_0272;
							}
							goto IL_0280;
						}
						goto IL_0320;
					}
					// not recovered: Method not found @18338E0
					IOException ex = new IOException();
					// not recovered: Method not found @18338E0
					ArgumentNullException ex2 = new ArgumentNullException();
					return (byte)(int)ex2 != 0;
				}
			}
		}
		goto IL_032e;
		IL_0272:
		return false;
		IL_0320:
		IndexOutOfRangeException ex3 = new IndexOutOfRangeException();
		goto IL_032e;
		IL_0280:
		bool flag7 = _2 == null;
		obj6 = 0;
		if (!flag7)
		{
			int value = obj10 + 1;
			int num3 = _2 + 36;
			((int*)num3)->m_value = value;
			string text5 = _0024heeIMv._0024GSIWlx(149);
			string text6 = ((int*)num3)->ToString();
			string _3 = text5 + text6;
			_0024slPHHD(_2, _3);
			return true;
		}
		goto IL_032e;
		IL_032e:
		throw new NullReferenceException();
	}

	[Token(Token = "0x6000299")]
	[Address(RVA = "0x1A85CF0", Offset = "0x1A81CF0", Length = "0xEC8")]
	public unsafe static bool _0024akrcIM(Stream _1, string _2, string[] _3, _0024DxBeIK _4, _0024KKUBVR _5)
	{
		// not recovered: Unmanaged memory load: [3CD91A0]
		ulong num = 0uL;
		// not recovered: Unmanaged memory load: [3CD6328]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD6320]
		object obj2 = 0;
		Dictionary<System.__Canon, System.__Canon> dictionary = new Dictionary<System.__Canon, System.__Canon>();
		Dictionary<System.__Canon, int> dictionary2 = new Dictionary<System.__Canon, int>();
		int num2 = (int)obj2;
		dictionary2._002Ector();
		bool flag = _3 == null;
		int num3 = 0;
		List<System.__Canon>.Enumerator enumerator = (List<System.__Canon>.Enumerator)0;
		Dictionary<System.__Canon, int>.Enumerator enumerator2 = (Dictionary<System.__Canon, int>.Enumerator)0;
		IEnumerator<System.__Canon> enumerator3 = null;
		ZipArchive zipArchive = null;
		int num4 = 0;
		System.__Canon _Canon = null;
		_0024DxBeIK obj3 = _4;
		_0024KKUBVR obj4 = _5;
		string[] array = _3;
		int num5 = 0;
		_0024DxBeIK obj5 = _4;
		Dictionary<System.__Canon, System.__Canon> dictionary3 = dictionary;
		if (flag)
		{
			goto IL_229f;
		}
		object obj6 = _3.Length;
		bool flag2 = _3.Length < 1;
		object obj7 = !flag2;
		object obj8 = _3.Length - 1;
		bool flag3 = obj8 == null;
		bool flag4 = _3.Length < 1;
		num4 = 0;
		_Canon = null;
		num5 = 0;
		_0024DxBeIK obj9 = _4;
		if (flag4)
		{
			goto IL_0cab;
		}
		object obj11 = default;
		object obj10 = obj11;
		int num7 = default;
		int num6 = num7;
		num4 = 0;
		_Canon = null;
		nint num9 = default;
		nint num8 = num9;
		obj3 = _4;
		obj4 = _5;
		int num11 = default;
		int num10 = num11;
		array = _3;
		string text2 = default;
		string text = text2;
		int num12 = 0;
		num5 = 0;
		obj5 = _4;
		string text3 = _2;
		int num13;
		while (true)
		{
			bool flag5 = num12 < (nint)obj6;
			object obj12 = !flag5;
			num3 = 0;
			enumerator = (List<System.__Canon>.Enumerator)0;
			enumerator2 = (Dictionary<System.__Canon, int>.Enumerator)0;
			enumerator3 = null;
			zipArchive = null;
			obj11 = obj10;
			num7 = num6;
			num9 = num8;
			num11 = num10;
			text2 = text;
			num13 = num12;
			dictionary3 = dictionary;
			if (obj12 != null)
			{
				break;
			}
			object obj13 = _3 + num12;
			// not recovered: Unmanaged memory load: [v324 @ X8_v109+20]
			text2 = (string)0;
			// not recovered: Unmanaged memory load: [v324 @ X8_v109+20]
			bool flag6 = (nint)0 == 0;
			num3 = 0;
			enumerator = (List<System.__Canon>.Enumerator)0;
			enumerator2 = (Dictionary<System.__Canon, int>.Enumerator)0;
			enumerator3 = null;
			zipArchive = null;
			obj11 = obj10;
			num7 = num6;
			num9 = num8;
			num11 = num10;
			num13 = num12;
			dictionary3 = dictionary;
			if (flag6)
			{
				goto IL_229f;
			}
			// not recovered: Unmanaged memory load: [v324 @ X8_v109+20]
			int num14 = ((string)0).IndexOf('/');
			// not recovered: Unmanaged memory load: [v324 @ X8_v109+20]
			int num15 = ((string)0).IndexOf(' ');
			int num16 = (int)(num14 & 0x80000000L);
			bool flag7 = num16 == 0;
			object obj14 = !flag7;
			array = null;
			num2 = 32;
			if (obj14 == null)
			{
				int num17 = num15 + 6;
				bool flag8 = num17 >= num14;
				num10 = num15;
				array = null;
				num2 = 32;
				if (!flag8)
				{
					num2 = num15 + 3;
					// not recovered: Unmanaged memory load: [v324 @ X8_v109+20]
					char c = ((string)0)[num2];
					int num18 = c & 0xFFFF;
					bool flag9 = num18 != 120;
					num10 = num15;
					array = null;
					if (!flag9)
					{
						bool flag10 = text3 == null;
						num3 = 0;
						enumerator = (List<System.__Canon>.Enumerator)0;
						enumerator2 = (Dictionary<System.__Canon, int>.Enumerator)0;
						enumerator3 = null;
						zipArchive = null;
						obj11 = obj10;
						num7 = num6;
						num9 = num8;
						num11 = num15;
						array = null;
						num13 = num12;
						dictionary3 = dictionary;
						if (!flag10)
						{
							// not recovered: Unmanaged memory load: [v324 @ X8_v109+20]
							int num19 = string.CompareOrdinal((string)0, num14, text3, 0, text3._stringLength);
							bool flag11 = num19 == 0;
							object obj15 = !flag11;
							num8 = unchecked((nint)null);
							obj3 = null;
							obj4 = (_0024KKUBVR)text3._stringLength;
							num10 = num15;
							array = (string[])(object)text3;
							num2 = num14;
							if (obj15 != null)
							{
								goto IL_253b;
							}
							// not recovered: Unmanaged memory load: [v324 @ X8_v109+20]
							int num20 = ((string)0).IndexOf('-');
							// not recovered: Unmanaged memory load: [v324 @ X8_v109+20]
							string s = ((string)0).Substring(0, num20);
							ulong num21 = ulong.Parse(s, NumberStyles.HexNumber);
							int num22 = ~num20;
							int startIndex = num20 + 1;
							int length = num15 + num22;
							// not recovered: Unmanaged memory load: [v324 @ X8_v109+20]
							string s2 = ((string)0).Substring(startIndex, length);
							ulong num23 = ulong.Parse(s2, NumberStyles.HexNumber);
							// not recovered: Unmanaged memory load: [v324 @ X8_v109+20]
							int num24 = ((string)0).LastIndexOf('/');
							num2 = num24 + 1;
							// not recovered: Unmanaged memory load: [v324 @ X8_v109+20]
							string text4 = ((string)0).Substring(num2);
							bool flag12 = dictionary == null;
							num3 = 0;
							enumerator = (List<System.__Canon>.Enumerator)0;
							enumerator2 = (Dictionary<System.__Canon, int>.Enumerator)0;
							enumerator3 = null;
							zipArchive = null;
							obj11 = obj10;
							num7 = num6;
							num9 = unchecked((nint)null);
							obj3 = null;
							obj4 = (_0024KKUBVR)text3._stringLength;
							num11 = num15;
							array = null;
							num13 = num12;
							obj5 = (_0024DxBeIK)num21;
							dictionary3 = dictionary;
							if (!flag12)
							{
								// not recovered: Unmanaged memory load: [3CD91C8]
								object obj16 = 0;
								obj3 = (_0024DxBeIK)obj16;
								bool flag13 = dictionary.TryGetValue((System.__Canon)(object)text4, out _Canon);
								bool flag14 = !flag13;
								object obj17 = !flag14;
								if (obj17 == null)
								{
									// not recovered: Unmanaged memory load: [3CD9210]
									object obj18 = 0;
									List<System.__Canon> list = new List<System.__Canon>();
									// not recovered: Unmanaged memory load: [3CD91D8]
									object obj19 = 0;
									obj3 = (_0024DxBeIK)obj19;
									dictionary[(System.__Canon)(object)text4] = (System.__Canon)(object)list;
									_Canon = (System.__Canon)(object)list;
									text3 = _2;
								}
								num2 = num15 + 2;
								char c2 = text2[num2];
								int num25 = c2 & 0xFFFF;
								if (num25 == 119)
								{
									bool flag15 = dictionary2 == null;
									num3 = 0;
									enumerator = (List<System.__Canon>.Enumerator)0;
									enumerator2 = (Dictionary<System.__Canon, int>.Enumerator)0;
									enumerator3 = null;
									zipArchive = null;
									obj11 = obj10;
									num7 = num6;
									num9 = unchecked((nint)null);
									obj4 = (_0024KKUBVR)text3._stringLength;
									num11 = num15;
									array = null;
									num13 = num12;
									obj5 = (_0024DxBeIK)num21;
									dictionary3 = dictionary;
									if (!flag15)
									{
										bool flag16 = dictionary2.TryGetValue((System.__Canon)(object)text4, out num4);
										object obj20 = num23 - num21;
										// not recovered: Unmanaged memory load: [3CD6230]
										num6 = 0;
										object obj21 = obj20 >> 12;
										obj3 = (_0024DxBeIK)((int*)num6)->m_value;
										int num26 = (dictionary2[(System.__Canon)(object)text4] = num4 + obj21);
										num8 = unchecked((nint)null);
										obj4 = (_0024KKUBVR)text3._stringLength;
										num10 = num15;
										array = (string[])num26;
										num2 = (int)text4;
										obj5 = (_0024DxBeIK)num21;
										goto IL_253b;
									}
								}
								else
								{
									// not recovered: Unmanaged memory load: [3CD9220]
									object obj22 = 0;
									object obj23 = new object();
									bool flag17 = obj23 == null;
									num3 = 0;
									enumerator = (List<System.__Canon>.Enumerator)0;
									enumerator2 = (Dictionary<System.__Canon, int>.Enumerator)0;
									enumerator3 = null;
									zipArchive = null;
									obj11 = obj10;
									num7 = num6;
									num9 = unchecked((nint)null);
									obj4 = (_0024KKUBVR)text3._stringLength;
									num11 = num15;
									array = null;
									num13 = num12;
									num2 = 0;
									obj5 = (_0024DxBeIK)num21;
									dictionary3 = dictionary;
									if (!flag17)
									{
										object obj24 = num23 - num21;
										int num28 = text2.IndexOf(' ', num17);
										object obj25 = num28 - num15;
										int length2 = obj25 - 6;
										string s3 = text2.Substring(num17, length2);
										long num29 = long.Parse(s3, NumberStyles.HexNumber);
										bool flag18 = _Canon == null;
										num3 = 0;
										enumerator = (List<System.__Canon>.Enumerator)0;
										enumerator2 = (Dictionary<System.__Canon, int>.Enumerator)0;
										enumerator3 = null;
										zipArchive = null;
										obj11 = obj10;
										num7 = num6;
										num9 = unchecked((nint)null);
										obj3 = null;
										obj4 = (_0024KKUBVR)text3._stringLength;
										num11 = num15;
										array = null;
										num13 = num12;
										num2 = 515;
										obj5 = (_0024DxBeIK)num21;
										dictionary3 = dictionary;
										if (!flag18)
										{
											// not recovered: Unmanaged memory load: [v158 @ stack_-70_v26 (System.__Canon)+10]
											object obj26 = 0;
											// not recovered: Unmanaged memory load: [3CD91F0]
											object obj27 = 0;
											// not recovered: Unmanaged memory load: [v158 @ stack_-70_v26 (System.__Canon)+1C]
											num7 = (int)((nint)0 + (nint)1);
											num13 = (int)obj27;
											// not recovered: Unmanaged memory load: [v158 @ stack_-70_v26 (System.__Canon)+10]
											bool flag19 = (nint)0 == 0;
											num3 = 0;
											enumerator = (List<System.__Canon>.Enumerator)0;
											enumerator2 = (Dictionary<System.__Canon, int>.Enumerator)0;
											enumerator3 = null;
											zipArchive = null;
											obj11 = obj10;
											num9 = unchecked((nint)null);
											obj3 = null;
											obj4 = (_0024KKUBVR)text3._stringLength;
											num11 = num15;
											array = null;
											num2 = 515;
											obj5 = (_0024DxBeIK)num21;
											dictionary3 = dictionary;
											if (!flag19)
											{
												// not recovered: Unmanaged memory load: [v158 @ stack_-70_v26 (System.__Canon)+18]
												num7 = 0;
												// not recovered: Unmanaged memory load: [v330 @ X8_v122+18]
												obj11 = 0;
												// not recovered: Unmanaged memory load: [v158 @ stack_-70_v26 (System.__Canon)+18]
												nint num30 = 0;
												// not recovered: Unmanaged memory load: [v330 @ X8_v122+18]
												bool flag20 = num30 < 0;
												object obj28 = !flag20;
												if (obj28 == null)
												{
													// not recovered: Unmanaged memory load: [v158 @ stack_-70_v26 (System.__Canon)+18]
													object obj29 = (nint)0 + (nint)1;
													// not recovered: Unmanaged memory load: [v330 @ X8_v122+18]
													num13 = 0;
													// not recovered: Unmanaged memory load: [v158 @ stack_-70_v26 (System.__Canon)+18]
													nint num31 = 0;
													// not recovered: Unmanaged memory load: [v330 @ X8_v122+18]
													bool flag21 = num31 < 0;
													object obj30 = !flag21;
													num3 = 0;
													enumerator = (List<System.__Canon>.Enumerator)0;
													enumerator2 = (Dictionary<System.__Canon, int>.Enumerator)0;
													enumerator3 = null;
													zipArchive = null;
													num9 = unchecked((nint)null);
													obj3 = null;
													obj4 = (_0024KKUBVR)text3._stringLength;
													num11 = num15;
													array = null;
													num2 = 515;
													obj5 = (_0024DxBeIK)num21;
													dictionary3 = dictionary;
													if (obj30 != null)
													{
														break;
													}
													// not recovered: Unmanaged memory load: [v158 @ stack_-70_v26 (System.__Canon)+10]
													nint num32 = 0;
													// not recovered: Unmanaged memory load: [v158 @ stack_-70_v26 (System.__Canon)+18]
													object obj31 = num32 + 0;
													object obj32 = obj31 + 32;
													obj32 = obj23;
													// not recovered: Method not found @1833880
													array = null;
													num2 = (int)obj23;
												}
												else
												{
													// not recovered: Unmanaged memory load: [v202 @ X9_v35 (System.Int32)+38]
													object obj33 = 0;
													// not recovered: Unmanaged memory load: [v2839 @ X8_v124+58]
													array = (string[])0;
													((List<System.__Canon>)(object)_Canon).AddWithResize((System.__Canon)obj23);
													num2 = (int)obj23;
												}
												obj10 = obj11;
												num6 = num7;
												num8 = unchecked((nint)null);
												obj3 = null;
												obj4 = (_0024KKUBVR)text3._stringLength;
												num10 = num15;
												obj5 = (_0024DxBeIK)num21;
												text3 = _2;
												goto IL_253b;
											}
										}
									}
								}
							}
						}
						goto IL_229f;
					}
				}
			}
			goto IL_253b;
			IL_253b:
			obj6 = _3.Length;
			num13 = num5 + 1;
			bool flag22 = num13 < _3.Length;
			obj7 = !flag22;
			obj8 = num13 - _3.Length;
			flag3 = obj8 == null;
			flag4 = num13 < _3.Length;
			obj11 = obj10;
			num7 = num6;
			num9 = num8;
			num11 = num10;
			num5 = num13;
			obj9 = obj5;
			text = text2;
			num12 = num13;
			num5 = num13;
			if (flag4)
			{
				continue;
			}
			goto IL_0cab;
		}
		goto IL_22ad;
		IL_23f3:
		NullReferenceException ex = new NullReferenceException();
		goto IL_2401;
		IL_229f:
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_22ad;
		IL_22ad:
		IndexOutOfRangeException ex3 = new IndexOutOfRangeException();
		goto IL_22bb;
		IL_177a:
		Dictionary<System.__Canon, int>.Enumerator enumerator4 = (Dictionary<System.__Canon, int>.Enumerator)0;
		num3 = 0;
		enumerator = (List<System.__Canon>.Enumerator)0;
		enumerator2 = (Dictionary<System.__Canon, int>.Enumerator)0;
		Dictionary<System.__Canon, int> dictionary4 = null;
		NullReferenceException ex4 = null;
		NullReferenceException ex5 = (NullReferenceException)(&zipArchive);
		bool flag23 = false;
		obj4 = null;
		num2 = 0;
		obj9 = obj5;
		goto IL_2862;
		IL_22d7:
		NullReferenceException ex6 = new NullReferenceException();
		NullReferenceException ex7 = new NullReferenceException();
		NullReferenceException ex8 = new NullReferenceException();
		NullReferenceException ex9 = new NullReferenceException();
		NullReferenceException ex10 = new NullReferenceException();
		goto IL_231d;
		IL_231d:
		NullReferenceException ex11 = new NullReferenceException();
		enumerator4 = (Dictionary<System.__Canon, int>.Enumerator)0;
		goto IL_2336;
		IL_13a1:
		enumerator4 = (Dictionary<System.__Canon, int>.Enumerator)0;
		num3 = 0;
		enumerator = (List<System.__Canon>.Enumerator)0;
		enumerator2 = (Dictionary<System.__Canon, int>.Enumerator)0;
		dictionary4 = null;
		ex4 = null;
		ex5 = (NullReferenceException)(&zipArchive);
		flag23 = false;
		obj4 = null;
		System.__Canon _Canon2;
		num2 = (int)_Canon2;
		obj9 = obj5;
		goto IL_2862;
		IL_2862:
		NullReferenceException ex12 = new NullReferenceException();
		goto IL_2387;
		IL_22c9:
		NullReferenceException ex13 = new NullReferenceException();
		goto IL_22d7;
		IL_22bb:
		NullReferenceException ex14 = new NullReferenceException();
		goto IL_22c9;
		IL_2387:
		OutOfMemoryException ex15 = new OutOfMemoryException();
		// not recovered: Method not found @186C100
		NullReferenceException ex16 = new NullReferenceException();
		OutOfMemoryException ex17 = new OutOfMemoryException();
		string text5 = (string)num2;
		// not recovered: Method not found @186C100
		NullReferenceException ex18 = new NullReferenceException();
		goto IL_23e5;
		IL_23e5:
		NullReferenceException ex19 = new NullReferenceException();
		goto IL_23f3;
		IL_2379:
		NullReferenceException ex20 = new NullReferenceException();
		goto IL_2862;
		IL_0cab:
		// not recovered: Unmanaged memory load: [3CD9228]
		object obj34 = 0;
		// not recovered: Unmanaged memory load: [3CD9208]
		object obj35 = 0;
		ZipArchive zipArchive2 = new ZipArchive(_1, ZipArchiveMode.Read, leaveOpen: true);
		List<System.__Canon> list2 = new List<System.__Canon>();
		// not recovered: Unmanaged memory load: [3CD9200]
		object obj36 = 0;
		num2 = (int)obj36;
		bool flag24 = zipArchive2 == null;
		enumerator4 = (Dictionary<System.__Canon, int>.Enumerator)0;
		num3 = 0;
		enumerator = (List<System.__Canon>.Enumerator)0;
		enumerator2 = (Dictionary<System.__Canon, int>.Enumerator)0;
		enumerator3 = null;
		dictionary4 = null;
		ex4 = null;
		ex5 = (NullReferenceException)(&zipArchive);
		zipArchive = zipArchive2;
		flag23 = true;
		obj4 = null;
		_0024DxBeIK obj37 = (_0024DxBeIK)num11;
		ZipArchiveMode zipArchiveMode = ZipArchiveMode.Read;
		dictionary3 = dictionary;
		if (flag24)
		{
			goto IL_236b;
		}
		ReadOnlyCollection<ZipArchiveEntry> entries = zipArchive2.Entries;
		bool flag25 = entries == null;
		enumerator4 = (Dictionary<System.__Canon, int>.Enumerator)0;
		num3 = 0;
		enumerator = (List<System.__Canon>.Enumerator)0;
		enumerator2 = (Dictionary<System.__Canon, int>.Enumerator)0;
		enumerator3 = null;
		dictionary4 = null;
		ex4 = null;
		ex5 = (NullReferenceException)(&zipArchive);
		zipArchive = zipArchive2;
		flag23 = true;
		obj4 = null;
		obj37 = (_0024DxBeIK)num11;
		zipArchiveMode = ZipArchiveMode.Read;
		num2 = 0;
		dictionary3 = dictionary;
		if (flag25)
		{
			goto IL_2379;
		}
		// not recovered: Unmanaged memory load: [3CD9218]
		object obj38 = 0;
		num2 = (int)obj38;
		IEnumerator<System.__Canon> enumerator5 = ((ReadOnlyCollection<System.__Canon>)(object)entries).GetEnumerator();
		bool flag26 = enumerator5 == null;
		enumerator4 = (Dictionary<System.__Canon, int>.Enumerator)0;
		num3 = 0;
		enumerator = (List<System.__Canon>.Enumerator)0;
		enumerator2 = (Dictionary<System.__Canon, int>.Enumerator)0;
		enumerator3 = enumerator5;
		dictionary4 = null;
		ex4 = null;
		ex5 = (NullReferenceException)(&zipArchive);
		zipArchive = zipArchive2;
		flag23 = true;
		obj4 = null;
		obj37 = (_0024DxBeIK)num11;
		zipArchiveMode = ZipArchiveMode.Read;
		dictionary3 = dictionary;
		if (flag26)
		{
			goto IL_2862;
		}
		// not recovered: Unmanaged memory load: [3CD4D10]
		text2 = (string)0;
		// not recovered: Unmanaged memory load: [3CD91E0]
		obj5 = (_0024DxBeIK)0;
		// not recovered: Unmanaged memory load: [3CD91B0]
		obj37 = (_0024DxBeIK)0;
		obj3 = (_0024DxBeIK)1;
		object obj39 = 0;
		zipArchiveMode = ZipArchiveMode.Read;
		object obj40 = 0;
		IEnumerator<System.__Canon> enumerator6 = enumerator5;
		object obj44 = default;
		ZipArchiveEntry zipArchiveEntry = default;
		while (true)
		{
			nint num33 = (nint)enumerator6;
			// not recovered: Unmanaged memory load: [v1569 @ X8_v45 (Il2CppClass<System.Collections.Generic.IEnumerator`1<System.__Canon>>)+126]
			num13 = 0;
			// not recovered: Unmanaged memory load: [v1569 @ X8_v45 (Il2CppClass<System.Collections.Generic.IEnumerator`1<System.__Canon>>)+126]
			if ((nint)0 == 0)
			{
				goto IL_1002;
			}
			// not recovered: Unmanaged memory load: [v1569 @ X8_v45 (Il2CppClass<System.Collections.Generic.IEnumerator`1<System.__Canon>>)+90]
			int num34 = (int)((nint)0 + (nint)8);
			bool flag27 = flag4;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v1727 @ X10_v57 (System.Int32)-8]
				obj11 = 0;
				// not recovered: Unmanaged memory load: [v1727 @ X10_v57 (System.Int32)-8]
				bool flag28 = 0 < (nint)text2;
				obj7 = !flag28;
				// not recovered: Unmanaged memory load: [v1727 @ X10_v57 (System.Int32)-8]
				obj8 = 0 - text2;
				// not recovered: Unmanaged memory load: [v1727 @ X10_v57 (System.Int32)-8]
				if (0 == (nint)text2)
				{
					break;
				}
				// not recovered: Unmanaged memory load: [v1569 @ X8_v45 (Il2CppClass<System.Collections.Generic.IEnumerator`1<System.__Canon>>)+126]
				num13 = (int)(-1);
				bool flag29 = num13 < 1;
				obj7 = !flag29;
				obj8 = num13 - 1;
				flag3 = obj8 == null;
				num7 = num34 + 16;
				flag4 = num13 != 1;
				num34 = num7;
				flag27 = flag4;
				if (flag4)
				{
					continue;
				}
				goto IL_1002;
			}
			num13 = ((int*)num34)->m_value;
			object obj41 = num33 + ((int*)num34)->m_value;
			object obj42 = obj41 + 304;
			num7 = num34;
			array = (string[])zipArchiveMode;
			flag4 = flag27;
			goto IL_2666;
			IL_2666:
			// not recovered: Unmanaged memory load: [v1816 @ X0_v83+8]
			num2 = 0;
			// not recovered: Indirect call: [v1816 @ X0_v83] (should have been resolved before IL gen)
			object obj43 = obj44 & 1;
			if (obj43 == null)
			{
				break;
			}
			bool flag30 = enumerator5 == null;
			num3 = 0;
			enumerator = (List<System.__Canon>.Enumerator)0;
			enumerator2 = (Dictionary<System.__Canon, int>.Enumerator)0;
			enumerator3 = enumerator5;
			dictionary4 = null;
			ex4 = null;
			ex5 = (NullReferenceException)(&zipArchive);
			zipArchive = zipArchive2;
			obj4 = null;
			dictionary3 = dictionary;
			if (flag30)
			{
				goto IL_22c9;
			}
			nint num35 = (nint)enumerator5;
			// not recovered: Unmanaged memory load: [v1964 @ X8_v96 (Il2CppClass<System.Collections.Generic.IEnumerator`1<System.__Canon>>)+126]
			num13 = 0;
			// not recovered: Unmanaged memory load: [v1964 @ X8_v96 (Il2CppClass<System.Collections.Generic.IEnumerator`1<System.__Canon>>)+126]
			if ((nint)0 == 0)
			{
				goto IL_11bb;
			}
			// not recovered: Unmanaged memory load: [v1964 @ X8_v96 (Il2CppClass<System.Collections.Generic.IEnumerator`1<System.__Canon>>)+90]
			int num36 = (int)((nint)0 + (nint)8);
			bool flag31 = flag4;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v2148 @ X10_v52 (System.Int32)-8]
				obj11 = 0;
				// not recovered: Unmanaged memory load: [v2148 @ X10_v52 (System.Int32)-8]
				bool flag32 = 0 < (nint)obj5;
				obj7 = !flag32;
				// not recovered: Unmanaged memory load: [v2148 @ X10_v52 (System.Int32)-8]
				obj8 = 0 - obj5;
				// not recovered: Unmanaged memory load: [v2148 @ X10_v52 (System.Int32)-8]
				if (0 == (nint)obj5)
				{
					break;
				}
				// not recovered: Unmanaged memory load: [v1964 @ X8_v96 (Il2CppClass<System.Collections.Generic.IEnumerator`1<System.__Canon>>)+126]
				num13 = (int)(-1);
				bool flag33 = num13 < 1;
				obj7 = !flag33;
				obj8 = num13 - 1;
				flag3 = obj8 == null;
				num7 = num36 + 16;
				flag4 = num13 != 1;
				num36 = num7;
				flag31 = flag4;
				if (flag4)
				{
					continue;
				}
				goto IL_11bb;
			}
			num13 = ((int*)num36)->m_value;
			object obj45 = num35 + ((int*)num36)->m_value;
			object obj46 = obj45 + 304;
			num7 = num36;
			flag4 = flag31;
			goto IL_271a;
			IL_271a:
			// not recovered: Unmanaged memory load: [v2267 @ X0_v162+8]
			num2 = 0;
			// not recovered: Indirect call: [v2267 @ X0_v162] (should have been resolved before IL gen)
			bool flag34 = zipArchiveEntry == null;
			num3 = 0;
			enumerator = (List<System.__Canon>.Enumerator)0;
			enumerator2 = (Dictionary<System.__Canon, int>.Enumerator)0;
			enumerator3 = enumerator5;
			dictionary4 = null;
			ex4 = null;
			ex5 = (NullReferenceException)(&zipArchive);
			zipArchive = zipArchive2;
			obj4 = null;
			dictionary3 = dictionary;
			if (flag34)
			{
				goto IL_22bb;
			}
			bool flag35 = obj39 == null;
			object obj47 = !flag35;
			if (obj47 == null)
			{
				obj39 = 1;
			}
			string text6 = _0024heeIMv._0024GSIWlx(150);
			bool flag36 = zipArchiveEntry._storedEntryName == null;
			num3 = 0;
			enumerator = (List<System.__Canon>.Enumerator)0;
			enumerator2 = (Dictionary<System.__Canon, int>.Enumerator)0;
			enumerator3 = enumerator5;
			dictionary4 = null;
			ex4 = null;
			ex5 = (NullReferenceException)(&zipArchive);
			zipArchive = zipArchive2;
			obj4 = null;
			num2 = (int)text6;
			dictionary3 = dictionary;
			if (!flag36)
			{
				bool flag37 = zipArchiveEntry._storedEntryName.StartsWith(text6, StringComparison.Ordinal);
				bool flag38 = !flag37;
				zipArchiveMode = (ZipArchiveMode)4;
				_Canon2 = (System.__Canon)(object)text6;
				if (!flag38)
				{
					string name = zipArchiveEntry.Name;
					bool flag39 = dictionary == null;
					num3 = 0;
					enumerator = (List<System.__Canon>.Enumerator)0;
					enumerator2 = (Dictionary<System.__Canon, int>.Enumerator)0;
					enumerator3 = enumerator5;
					dictionary4 = null;
					ex4 = null;
					ex5 = (NullReferenceException)(&zipArchive);
					zipArchive = zipArchive2;
					obj3 = null;
					obj4 = null;
					array = (string[])4;
					num2 = (int)name;
					dictionary3 = dictionary;
					if (flag39)
					{
						goto IL_231d;
					}
					zipArchiveMode = (ZipArchiveMode)obj37;
					bool flag40 = dictionary.ContainsKey((System.__Canon)(object)name);
					bool flag41 = !flag40;
					object obj48 = !flag41;
					_Canon2 = (System.__Canon)(object)name;
					if (obj48 != null)
					{
						bool flag42 = list2 == null;
						enumerator4 = (Dictionary<System.__Canon, int>.Enumerator)0;
						num3 = 0;
						enumerator = (List<System.__Canon>.Enumerator)0;
						enumerator2 = (Dictionary<System.__Canon, int>.Enumerator)0;
						enumerator3 = enumerator5;
						dictionary4 = null;
						ex4 = null;
						ex5 = (NullReferenceException)(&zipArchive);
						zipArchive = zipArchive2;
						flag23 = false;
						obj4 = null;
						text5 = name;
						obj9 = obj5;
						dictionary3 = dictionary;
						if (!flag42)
						{
							System.__Canon[] items = list2._items;
							// not recovered: Unmanaged memory load: [3CD91E8]
							object obj49 = 0;
							num7 = list2._version + 1;
							num13 = (int)obj49;
							list2._version = num7;
							bool flag43 = list2._items == null;
							enumerator4 = (Dictionary<System.__Canon, int>.Enumerator)0;
							num3 = 0;
							enumerator = (List<System.__Canon>.Enumerator)0;
							enumerator2 = (Dictionary<System.__Canon, int>.Enumerator)0;
							enumerator3 = enumerator5;
							dictionary4 = null;
							ex4 = null;
							ex5 = (NullReferenceException)(&zipArchive);
							zipArchive = zipArchive2;
							flag23 = false;
							obj4 = null;
							text5 = name;
							obj9 = obj5;
							dictionary3 = dictionary;
							if (!flag43)
							{
								num7 = list2._size;
								bool flag44 = list2._size < items.Length;
								obj7 = !flag44;
								obj8 = list2._size - items.Length;
								flag3 = obj8 == null;
								if (obj7 == null)
								{
									int size = list2._size + 1;
									list2._size = size;
									num13 = items.Length;
									bool flag45 = list2._size < items.Length;
									obj7 = !flag45;
									obj8 = list2._size - items.Length;
									flag3 = obj8 == null;
									enumerator4 = (Dictionary<System.__Canon, int>.Enumerator)0;
									num3 = 0;
									enumerator = (List<System.__Canon>.Enumerator)0;
									enumerator2 = (Dictionary<System.__Canon, int>.Enumerator)0;
									enumerator3 = enumerator5;
									dictionary4 = null;
									ex4 = null;
									ex5 = (NullReferenceException)(&zipArchive);
									zipArchive = zipArchive2;
									flag23 = false;
									obj4 = null;
									text5 = name;
									obj9 = obj5;
									dictionary3 = dictionary;
									if (obj7 != null)
									{
										goto IL_2401;
									}
									object obj50 = list2._items + list2._size;
									object obj51 = obj50 + 32;
									obj51 = zipArchiveEntry;
									// not recovered: Method not found @1833880
								}
								else
								{
									// not recovered: Unmanaged memory load: [v202 @ X9_v35 (System.Int32)+38]
									object obj52 = 0;
									// not recovered: Unmanaged memory load: [v2793 @ X8_v102+58]
									zipArchiveMode = ZipArchiveMode.Read;
									list2.AddWithResize((System.__Canon)(object)zipArchiveEntry);
								}
								long length3 = zipArchiveEntry.Length;
								obj40 = length3 + obj40;
								bool flag46 = enumerator5 == null;
								object obj53 = !flag46;
								obj3 = null;
								enumerator6 = enumerator5;
								if (obj53 != null)
								{
									continue;
								}
								goto IL_177a;
							}
							goto IL_23e5;
						}
						goto IL_23f3;
					}
				}
				bool flag47 = enumerator5 == null;
				object obj54 = !flag47;
				obj3 = null;
				enumerator6 = enumerator5;
				if (obj54 != null)
				{
					continue;
				}
				goto IL_13a1;
			}
			goto IL_22d7;
			IL_11bb:
			// not recovered: Method not found @186D9C8
			array = null;
			goto IL_271a;
			IL_1002:
			// not recovered: Method not found @186D9C8
			array = null;
			goto IL_2666;
		}
		// not recovered: Unmanaged memory load: [3CD7560]
		text2 = (string)0;
		// not recovered: Unmanaged memory load: [3CD4D08]
		obj9 = (_0024DxBeIK)0;
		int num37 = (int)(&enumerator3);
		int value = ((int*)num37)->m_value;
		bool flag48 = ((int*)num37)->m_value == 0;
		zipArchiveMode = (ZipArchiveMode)array;
		if (flag48)
		{
			goto IL_2870;
		}
		int value2 = ((int*)value)->m_value;
		// not recovered: Unmanaged memory load: [v2063 @ X8_v92 (System.Int32)+126]
		num13 = 0;
		// not recovered: Unmanaged memory load: [v2063 @ X8_v92 (System.Int32)+126]
		if ((nint)0 == 0)
		{
			goto IL_18a8;
		}
		// not recovered: Unmanaged memory load: [v2063 @ X8_v92 (System.Int32)+90]
		int num38 = (int)((nint)0 + (nint)8);
		while (true)
		{
			// not recovered: Unmanaged memory load: [v2271 @ X10_v43 (System.Int32)-8]
			obj11 = 0;
			// not recovered: Unmanaged memory load: [v2271 @ X10_v43 (System.Int32)-8]
			if (0 == (nint)obj9)
			{
				break;
			}
			// not recovered: Unmanaged memory load: [v2063 @ X8_v92 (System.Int32)+126]
			num13 = (int)(-1);
			num7 = num38 + 16;
			bool flag49 = num13 != 1;
			num38 = num7;
			if (flag49)
			{
				continue;
			}
			goto IL_18a8;
		}
		num13 = ((int*)num38)->m_value;
		object obj55 = value2 + ((int*)num38)->m_value;
		object obj56 = obj55 + 304;
		num7 = num38;
		zipArchiveMode = (ZipArchiveMode)array;
		goto IL_290a;
		IL_2336:
		// not recovered: Method not found @186C100
		flag23 = (byte)(int)obj3 != 0;
		zipArchiveMode = (ZipArchiveMode)array;
		OutOfMemoryException ex21 = new OutOfMemoryException();
		obj9 = obj5;
		goto IL_236b;
		IL_2401:
		IndexOutOfRangeException ex22 = new IndexOutOfRangeException();
		NullReferenceException ex23;
		IndexOutOfRangeException ex24;
		if ((nint)text5 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			dictionary4 = (Dictionary<System.__Canon, int>)1;
			ex23 = ex4;
		}
		else
		{
			bool flag50 = (nint)text5 != 1;
			ex24 = ex22;
			if (flag50)
			{
				goto IL_2c2f;
			}
			// not recovered: Method not found @3AE3D70
			object obj57 = default;
			ex23 = (NullReferenceException)obj57;
			// not recovered: Method not found @3AE3D80
			ex4 = (NullReferenceException)obj57;
		}
		// not recovered: Method not found @27AFA94
		bool flag51 = ex23 == null;
		obj3 = (_0024DxBeIK)flag23;
		array = (string[])zipArchiveMode;
		num2 = 0;
		ex11 = ex5;
		nint num39 = 1;
		if (flag51)
		{
			bool flag52 = dictionary4 == null;
			object obj58 = !flag52;
			obj5 = obj9;
			if (obj58 == null)
			{
				return (byte)(num39 & 1) != 0;
			}
			goto IL_2336;
		}
		OutOfMemoryException ex25 = new OutOfMemoryException();
		text5 = null;
		ex24 = (IndexOutOfRangeException)(object)ex25;
		goto IL_2c2f;
		IL_2870:
		enumerator4 = (Dictionary<System.__Canon, int>.Enumerator)0;
		num3 = 0;
		enumerator = (List<System.__Canon>.Enumerator)0;
		enumerator2 = (Dictionary<System.__Canon, int>.Enumerator)0;
		enumerator3 = enumerator5;
		dictionary4 = null;
		ex4 = null;
		ex5 = (NullReferenceException)(&zipArchive);
		zipArchive = zipArchive2;
		flag23 = (byte)(int)obj3 != 0;
		obj4 = null;
		dictionary3 = dictionary;
		goto IL_2387;
		IL_2c2f:
		// not recovered: Method not found @15D4A28
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		bool result = default;
		return result;
		IL_290a:
		// not recovered: Unmanaged memory load: [v2300 @ X0_v156+8]
		num2 = 0;
		// not recovered: Indirect call: [v2300 @ X0_v156] (should have been resolved before IL gen)
		goto IL_2870;
		IL_18a8:
		// not recovered: Method not found @186D9C8
		zipArchiveMode = ZipArchiveMode.Read;
		goto IL_290a;
		IL_236b:
		NullReferenceException ex26 = new NullReferenceException();
		goto IL_2379;
	}

	[Token(Token = "0x600029A")]
	[Address(RVA = "0x1A86BC0", Offset = "0x1A82BC0", Length = "0x578")]
	private unsafe static int _0024yhfuIq(ZipArchiveEntry _1, List<_0024pNimYU> _2, _0024DxBeIK _3, _0024KKUBVR _4)
	{
		// not recovered: Unmanaged memory load: [3CD48C8]
		object obj = 0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		// not recovered: Unknown call target operand: "SzArrayNew"
		bool flag = _1 == null;
		long num = 65536L;
		List<System.__Canon>.Enumerator enumerator;
		_0024KKUBVR obj5;
		int num2;
		long num3;
		object obj8;
		long num4 = default;
		_0024DxBeIK obj14;
		_0024DxBeIK obj3;
		_0024DxBeIK obj4 = default;
		_0024KKUBVR obj6 = default;
		if (!flag)
		{
			// not recovered: Unmanaged memory load: [3CD7560]
			object obj2 = 0;
			Stream stream = _1.Open();
			enumerator = (List<System.__Canon>.Enumerator)0;
			obj3 = obj4;
			obj5 = obj6;
			num2 = 0;
			object obj7 = 0;
			num3 = 0L;
			obj8 = 0;
			num = 0L;
			object obj9 = obj2;
			bool flag2 = obj7 == null;
			object obj10 = !flag2;
			if (obj10 == null)
			{
				obj7 = 1;
			}
			// not recovered: Unmanaged memory load: [v368 @ X0_v95+98]
			object obj11 = 0;
			// not recovered: Method not found @18338EC
			// not recovered: Unmanaged memory load: [v372 @ X8_v23+32]
			bool flag3 = (nint)0 == 0;
			object obj12 = !flag3;
			if (obj12 == null)
			{
				if (num4 != 0)
				{
					// not recovered: Unmanaged memory load: [v63 @ X0_v3 (System.Int64)+18]
					object obj13 = 0;
					// not recovered: Unmanaged memory load: [v63 @ X0_v3 (System.Int64)+18]
					if ((nint)0 < (nint)1)
					{
						obj14 = null;
						goto IL_0920;
					}
					obj14 = null;
					object obj15 = default;
					while (stream != null)
					{
						nint num5 = (nint)stream;
						obj5 = (_0024KKUBVR)(obj13 - (object)obj14);
						// not recovered: Unmanaged memory load: [v231 @ X9_v20 (Il2CppClass<System.IO.Stream>)+358]
						nint num6 = 0;
						// not recovered: Indirect call: [v231 @ X9_v20 (Il2CppClass<System.IO.Stream>)+350] (should have been resolved before IL gen)
						bool flag4 = (nint)obj15 < 1;
						obj3 = obj14;
						num = num4;
						if (!flag4)
						{
							// not recovered: Unmanaged memory load: [v63 @ X0_v3 (System.Int64)+18]
							obj13 = 0;
							_0024DxBeIK obj16 = (_0024DxBeIK)(object)(obj15 + (object)obj14);
							// not recovered: Unmanaged memory load: [v63 @ X0_v3 (System.Int64)+18]
							bool flag5 = (nint)obj16 < 0;
							obj3 = obj14;
							obj14 = obj16;
							num = num4;
							if (flag5)
							{
								continue;
							}
							obj3 = obj16;
							obj14 = obj16;
							num = num4;
						}
						goto IL_0920;
					}
					NullReferenceException ex = new NullReferenceException();
				}
				throw new NullReferenceException();
			}
			// not recovered: Method not found @18338E0
			OperationCanceledException ex2 = new OperationCanceledException();
			// not recovered: Method not found @18338E0
			ArgumentNullException ex3 = new ArgumentNullException();
			long num7 = default;
			num = num7;
			goto IL_0640;
		}
		goto IL_0691;
		IL_05a5:
		NullReferenceException ex4 = new NullReferenceException();
		List<System.__Canon>.Enumerator enumerator3 = default;
		List<System.__Canon>.Enumerator enumerator2 = enumerator3;
		enumerator3 = (List<System.__Canon>.Enumerator)(&enumerator);
		_0024DxBeIK obj17 = default;
		obj4 = obj17;
		_0024KKUBVR obj18;
		obj6 = obj18;
		object obj19 = 0;
		OutOfMemoryException ex5 = null;
		object obj21 = default;
		object obj20 = (object)(&obj21);
		goto IL_0ae7;
		IL_0bdc:
		object obj22 = obj20;
		if (obj20 == null)
		{
			goto IL_0b71;
		}
		object obj23 = obj22;
		// not recovered: Unmanaged memory load: [v733 @ X8_v9+126]
		object obj24 = 0;
		// not recovered: Unmanaged memory load: [3CD4D08]
		object obj25 = 0;
		// not recovered: Unmanaged memory load: [v733 @ X8_v9+126]
		if ((nint)0 == 0)
		{
			goto IL_07e6;
		}
		// not recovered: Unmanaged memory load: [v733 @ X8_v9+90]
		object obj26 = (nint)0 + (nint)8;
		while (true)
		{
			// not recovered: Unmanaged memory load: [v941 @ X10_v9-8]
			if (0 == (nint)obj25)
			{
				break;
			}
			obj24--;
			obj26 += 16;
			if ((nint)obj24 != 1)
			{
				continue;
			}
			goto IL_07e6;
		}
		object obj27 = obj23 + obj26;
		object obj28 = obj27 + 304;
		goto IL_0bbd;
		IL_0920:
		bool flag6 = obj14 == null;
		obj19 = 0;
		ex5 = null;
		obj20 = (object)(&obj21);
		if (!flag6)
		{
			if (_2 == null)
			{
				goto IL_0640;
			}
			List<System.__Canon>.Enumerator enumerator4 = ((List<System.__Canon>)(object)_2).GetEnumerator();
			long val = num3 + obj14;
			object obj29 = -num3;
			int num8 = num2;
			object obj32 = default;
			while (enumerator.MoveNext())
			{
				if (0 == 0)
				{
					goto IL_0517;
				}
				bool flag7 = obj8 == null;
				object obj30 = !flag7;
				if (obj30 == null)
				{
					obj8 = 1;
				}
				// not recovered: Unmanaged memory load: [v314 @ stack_-A0_v6 (System.Int32)+18]
				long num9 = Math.Max(num3, 0L);
				// not recovered: Unmanaged memory load: [v314 @ stack_-A0_v6 (System.Int32)+20]
				nint num5 = 0;
				// not recovered: Unmanaged memory load: [v314 @ stack_-A0_v6 (System.Int32)+20]
				nint num10 = 0;
				// not recovered: Unmanaged memory load: [v314 @ stack_-A0_v6 (System.Int32)+18]
				num = num10 + 0;
				long num11 = Math.Min(val, num);
				bool flag8 = num11 <= num9;
				long num12 = num9;
				obj3 = null;
				if (flag8)
				{
					continue;
				}
				if (obj4 == null)
				{
					goto IL_0564;
				}
				// not recovered: Unmanaged memory load: [v314 @ stack_-A0_v6 (System.Int32)+10]
				num5 = 0;
				obj18 = (_0024KKUBVR)(num11 - num9);
				nint num6 = ((Delegate)obj4).method;
				// not recovered: Unmanaged memory load: [v314 @ stack_-A0_v6 (System.Int32)+18]
				object obj31 = num9 - 0;
				// not recovered: Unmanaged memory load: [v314 @ stack_-A0_v6 (System.Int32)+10]
				num = obj31 + 0;
				// not recovered: Indirect call: v512.invoke_impl (System.IntPtr) (should have been resolved before IL gen)
				if (obj32 == obj18)
				{
					int _5 = (int)(num9 - num3);
					bool flag9 = _0024IKeefT((byte[])num4, _5, (byte[])(object)obj17, 0, (int)obj18);
					bool flag10 = !flag9;
					object obj33 = !flag10;
					num12 = num9;
					obj3 = obj17;
					num6 = (nint)obj18;
					obj5 = null;
					if (obj33 != null)
					{
						continue;
					}
					bool flag11 = (nint)obj18 < 1;
					num12 = num9;
					obj3 = obj17;
					num6 = (nint)obj18;
					obj5 = null;
					if (!flag11)
					{
						int num13 = (int)(num11 - num9);
						num12 = obj29 + num9;
						int num14 = 0;
						int num15;
						do
						{
							num15 = Math.Min(4096, num13);
							int _6 = (int)(num12 + num14);
							bool flag12 = _0024IKeefT((byte[])num4, _6, (byte[])(object)obj17, num14, num15);
							num14 += 4096;
							num13 -= 4096;
							object obj34 = !flag12;
							object obj35 = 1 & obj34;
							num8 += obj35;
						}
						while (num14 < (nint)obj18);
						obj3 = obj17;
						num6 = num15;
						obj5 = (_0024KKUBVR)num14;
					}
					continue;
				}
				if (obj6 != null)
				{
					int num16 = obj6._0024VrCYTJ | 8;
					obj6._0024VrCYTJ = num16;
					num12 = num9;
					obj3 = obj17;
					obj5 = obj18;
					num5 = (nint)obj6;
					continue;
				}
				goto IL_05a5;
			}
			// not recovered: Method not found @277284C
			// not recovered: Unmanaged memory load: [3CD7560]
			object obj2 = 0;
			enumerator2 = enumerator3;
			enumerator3 = (List<System.__Canon>.Enumerator)(&enumerator);
			num = 0L;
			goto IL_065d;
		}
		goto IL_0bdc;
		IL_0564:
		ex4 = new NullReferenceException();
		enumerator2 = enumerator3;
		enumerator3 = (List<System.__Canon>.Enumerator)(&enumerator);
		obj4 = null;
		obj6 = obj5;
		obj19 = 0;
		ex5 = null;
		obj20 = (object)(&obj21);
		goto IL_0ae7;
		IL_0640:
		NullReferenceException ex6 = new NullReferenceException();
		// not recovered: Method not found @186C100
		goto IL_065d;
		IL_07e6:
		// not recovered: Method not found @186D9C8
		obj3 = null;
		goto IL_0bbd;
		IL_0691:
		ex4 = new NullReferenceException();
		goto IL_0ae7;
		IL_065d:
		OutOfMemoryException ex7 = new OutOfMemoryException();
		obj4 = obj3;
		obj6 = obj5;
		obj19 = 0;
		ex5 = null;
		obj20 = (object)(&obj21);
		goto IL_0691;
		IL_0ae7:
		// not recovered: Method not found @15D4A5C
		NullReferenceException ex8;
		if (num == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj3 = obj4;
			obj5 = obj6;
			obj19 = 1;
		}
		else
		{
			bool flag13 = num != 1;
			ex8 = ex4;
			if (flag13)
			{
				goto IL_0b4e;
			}
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj3 = obj4;
			obj5 = obj6;
			object obj36 = default;
			ex5 = (OutOfMemoryException)obj36;
		}
		num2 = 0;
		goto IL_0bdc;
		IL_0517:
		ex4 = new NullReferenceException();
		enumerator2 = enumerator3;
		enumerator3 = (List<System.__Canon>.Enumerator)(&enumerator);
		obj4 = obj3;
		obj6 = obj5;
		obj19 = 0;
		ex5 = null;
		obj20 = (object)(&obj21);
		num = 0L;
		goto IL_0ae7;
		IL_0b4e:
		// not recovered: Method not found @15D4AE8
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		int result = default;
		return result;
		IL_0b71:
		bool flag14 = ex5 == null;
		object obj37 = !flag14;
		if (obj37 == null)
		{
			bool flag15 = obj19 == null;
			object obj38 = !flag15;
			OutOfMemoryException ex9 = ex5;
			if (obj38 == null)
			{
				return num2;
			}
		}
		else
		{
			OutOfMemoryException ex9 = new OutOfMemoryException();
		}
		// not recovered: Method not found @186C100
		obj4 = obj3;
		obj6 = obj5;
		NullReferenceException ex10 = default;
		ex8 = ex10;
		goto IL_0b4e;
		IL_0bbd:
		// not recovered: Unmanaged memory load: [v968 @ X0_v13+8]
		num = 0L;
		// not recovered: Indirect call: [v968 @ X0_v13] (should have been resolved before IL gen)
		goto IL_0b71;
	}

	[Token(Token = "0x600029B")]
	[Address(RVA = "0x1A87138", Offset = "0x1A83138", Length = "0x110")]
	private static bool _0024IKeefT(byte[] _1, int _2, byte[] _3, int _4, int _5)
	{
		if (_1 != null)
		{
			object obj = _1.Length - _2;
			bool flag = (nint)obj < _2;
			object obj2 = !flag;
			object obj3 = ~obj2;
			if (obj3 == null)
			{
				bool flag2 = (nint)obj < _5;
				object obj4 = !flag2;
				if (obj4 != null)
				{
					goto IL_008d;
				}
			}
			System.ThrowHelper.ThrowArgumentOutOfRangeException();
			goto IL_008d;
		}
		if ((_5 | _2) != 0)
		{
			System.ThrowHelper.ThrowArgumentOutOfRangeException();
		}
		bool flag3 = _3 == null;
		object obj5 = !flag3;
		object obj6 = 0;
		int num = 0;
		object obj7 = 0;
		int num2 = 0;
		if (obj5 != null)
		{
			goto IL_00dd;
		}
		goto IL_0205;
		IL_008d:
		object obj8 = _1 + _2;
		obj6 = obj8 + 32;
		bool flag4 = _3 == null;
		num = _5;
		obj7 = obj6;
		num2 = _5;
		if (!flag4)
		{
			goto IL_00dd;
		}
		goto IL_0205;
		IL_00dd:
		object obj9 = _3.Length - _4;
		bool flag5 = (nint)obj9 < _4;
		object obj10 = !flag5;
		object obj11 = ~obj10;
		if (obj11 == null)
		{
			bool flag6 = (nint)obj9 < _5;
			object obj12 = !flag6;
			if (obj12 != null)
			{
				goto IL_014d;
			}
		}
		System.ThrowHelper.ThrowArgumentOutOfRangeException();
		goto IL_014d;
		IL_0289:
		int num3;
		if (num2 == num3)
		{
			// not recovered: Method not found @1F3290C
			// not recovered: Method not found @1F3290C
			ref byte first = default;
			ref byte second = default;
			return System.SpanHelpers.SequenceEqual(ref first, ref second, (ulong)num2);
		}
		return false;
		IL_0205:
		if ((_5 | _4) != 0)
		{
			System.ThrowHelper.ThrowArgumentOutOfRangeException();
		}
		num3 = 0;
		object obj13 = 0;
		goto IL_0289;
		IL_014d:
		object obj14 = _3 + _4;
		obj13 = obj14 + 32;
		obj7 = obj6;
		num3 = _5;
		num2 = num;
		goto IL_0289;
	}

	[PreserveSig]
	[Token(Token = "0x600029C")]
	[Address(RVA = "0x1A87248", Offset = "0x1A83248", Length = "0x94")]
	private static extern int _0024ZxeXzV(string _1, int _2);

	[PreserveSig]
	[Token(Token = "0x600029D")]
	[Address(RVA = "0x1A872DC", Offset = "0x1A832DC", Length = "0x74")]
	private static extern int _0024Tkuvog(int _1);

	[PreserveSig]
	[Token(Token = "0x600029E")]
	[Address(RVA = "0x1A87350", Offset = "0x1A83350", Length = "0x9C")]
	private static extern int _0024ebPOcP(string _1, int _2);

	[PreserveSig]
	[Token(Token = "0x600029F")]
	[Address(RVA = "0x1A873EC", Offset = "0x1A833EC", Length = "0xB0")]
	private static extern IntPtr _0024KDgJlf(string _1, byte[] _2, IntPtr _3);

	[PreserveSig]
	[Token(Token = "0x60002A0")]
	[Address(RVA = "0x1A8749C", Offset = "0x1A8349C", Length = "0x60")]
	private static extern int _0024WbyYrB();

	[PreserveSig]
	[Token(Token = "0x60002A1")]
	[Address(RVA = "0x1A874FC", Offset = "0x1A834FC", Length = "0xB0")]
	private static extern IntPtr _0024Itxoox(int _1, ref _0024zbUKsJ _2, IntPtr _3, ref _0024zbUKsJ _4, IntPtr _5, IntPtr _6);

	[Token(Token = "0x60002A2")]
	[Address(RVA = "0x1A875AC", Offset = "0x1A835AC", Length = "0x2D4")]
	private static _0024KKUBVR _0024MKzJPN(string _1, string _2)
	{
		// not recovered: Unmanaged memory load: [3CD9240]
		object obj = 0;
		object obj2 = new object();
		if (obj2 != null)
		{
			// not recovered: Unmanaged memory load: [3CD9278]
			object obj3 = 0;
			object obj4 = obj2 + 24;
			obj4 = _1;
			// not recovered: Method not found @1833880
			_0024KKUBVR obj5 = new _0024KKUBVR();
			object obj6 = obj2 + 32;
			obj6 = obj5;
			// not recovered: Method not found @1833880
			object obj7 = obj2 + 40;
			obj7 = 0;
			// not recovered: Method not found @1833880
			object obj8 = obj2 + 16;
			obj8 = 0;
			// not recovered: Method not found @1833880
			bool flag = _0024OjzppP(_2);
			bool flag2 = !flag;
			object obj9 = !flag2;
			if (obj9 == null)
			{
				object obj10 = obj6;
				if (obj6 == null)
				{
					goto IL_024b;
				}
				// not recovered: Unmanaged memory load: [v84 @ X8_v6+10]
				object obj11 = (nint)0 | (nint)1;
			}
			// not recovered: Unmanaged memory load: [3CD8A10]
			object obj12 = 0;
			// not recovered: Unmanaged memory load: [3CD9250]
			object obj13 = 0;
			// not recovered: Unmanaged memory load: [3CD9270]
			object obj14 = 0;
			// not recovered: Unmanaged memory load: [3CD9248]
			object obj15 = 0;
			// not recovered: Unmanaged memory load: [3CD9260]
			object obj16 = 0;
			// not recovered: Unmanaged memory load: [3CD9268]
			object obj17 = 0;
			// not recovered: Unmanaged memory load: [3CD9258]
			object obj18 = 0;
			Func<bool> _3 = new Func<bool>(obj2, (IntPtr)obj13);
			// not recovered: Unmanaged memory load: [v53 @ X0_v3 (System.Object)+20]
			_0024EvlOQd((_0024KKUBVR)0, 2, _3);
			Func<bool> _4 = new Func<bool>(obj2, (IntPtr)obj14);
			// not recovered: Unmanaged memory load: [v53 @ X0_v3 (System.Object)+20]
			_0024EvlOQd((_0024KKUBVR)0, 64, _4);
			Func<bool> _5 = new Func<bool>(obj2, (IntPtr)obj15);
			// not recovered: Unmanaged memory load: [v53 @ X0_v3 (System.Object)+20]
			_0024EvlOQd((_0024KKUBVR)0, 4, _5);
			Func<bool> _6 = new Func<bool>(obj2, (IntPtr)obj16);
			// not recovered: Unmanaged memory load: [v53 @ X0_v3 (System.Object)+20]
			_0024EvlOQd((_0024KKUBVR)0, 32, _6);
			Func<bool> _7 = new Func<bool>(obj2, (IntPtr)obj17);
			// not recovered: Unmanaged memory load: [v53 @ X0_v3 (System.Object)+20]
			_0024EvlOQd((_0024KKUBVR)0, 16, _7);
			Func<bool> _8 = new Func<bool>(obj2, (IntPtr)obj18);
			// not recovered: Unmanaged memory load: [v53 @ X0_v3 (System.Object)+20]
			_0024EvlOQd((_0024KKUBVR)0, 8, _8);
			// not recovered: Unmanaged memory load: [v53 @ X0_v3 (System.Object)+20]
			return (_0024KKUBVR)0;
		}
		goto IL_024b;
		IL_024b:
		return (_0024KKUBVR)(object)new NullReferenceException();
	}

	[Token(Token = "0x60002A3")]
	[Address(RVA = "0x1A878E0", Offset = "0x1A838E0", Length = "0x2DC")]
	private unsafe static string _0024WPeSIt(string _1)
	{
		int num = _0024ZxeXzV(_1, 0);
		int num2 = (int)(num & 0x80000000L);
		bool flag = num2 == 0;
		object obj = !flag;
		object obj5 = default;
		object obj3;
		OutOfMemoryException ex;
		object obj6;
		string result;
		string text3;
		object obj4;
		if (obj == null)
		{
			// not recovered: Unmanaged memory load: [3CD48C8]
			object obj2 = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			string text = _0024heeIMv._0024GSIWlx(151);
			int num3 = default;
			string text2 = num3.ToString();
			string _2 = text + text2;
			byte[] array = default;
			bool flag2 = array == null;
			nint num4 = 0;
			obj3 = 0;
			ex = null;
			obj4 = (object)(&obj5);
			obj6 = (object)(&num3);
			text3 = text2;
			if (flag2)
			{
				goto IL_0285;
			}
			IntPtr intPtr = new IntPtr(array.Length);
			bool flag3 = obj5 == null;
			object obj7 = !flag3;
			if (obj7 == null)
			{
				obj5 = 1;
			}
			IntPtr intPtr2 = _0024KDgJlf(_2, array, intPtr);
			int num5 = (int)intPtr2;
			bool flag4 = num5 <= 0;
			num4 = intPtr;
			obj3 = 0;
			ex = null;
			obj4 = (object)(&obj5);
			obj6 = (object)(&num3);
			text3 = null;
			if (!flag4)
			{
				Encoding uTF = Encoding.UTF8;
				bool flag5 = uTF == null;
				num4 = intPtr;
				obj3 = 0;
				ex = null;
				obj4 = (object)(&obj5);
				obj6 = (object)(&num3);
				text3 = null;
				if (!flag5)
				{
					nint num6 = (nint)uTF;
					// not recovered: Indirect call: [v345 @ X8_v26 (Il2CppClass<System.Text.Encoding>)+360] (should have been resolved before IL gen)
					num4 = 0;
					obj3 = 0;
					ex = null;
					obj4 = (object)(&obj5);
					obj6 = (object)(&num3);
					text3 = (string)(object)array;
					string text4 = default;
					result = text4;
					goto IL_043e;
				}
			}
			else
			{
				// not recovered: Method not found @18338E0
				IOException ex2 = new IOException();
				// not recovered: Method not found @18338E0
				ArgumentNullException ex3 = new ArgumentNullException();
				string text5 = default;
				text3 = text5;
			}
			NullReferenceException ex4 = new NullReferenceException();
			if ((nint)text3 == 2)
			{
				// not recovered: Method not found @3AE3D70
				// not recovered: Method not found @3AE3D80
				obj3 = 1;
			}
			else
			{
				if ((nint)text3 != 1)
				{
					// not recovered: Method not found @15D5750
					// not recovered: Method not found @1924FDC
					// not recovered: Method not found @15D4904
					string result2 = default;
					return result2;
				}
				// not recovered: Method not found @3AE3D70
				// not recovered: Method not found @3AE3D80
				object obj8 = default;
				ex = (OutOfMemoryException)obj8;
			}
			result = null;
			goto IL_043e;
		}
		// not recovered: Method not found @18338E0
		IOException ex5 = new IOException();
		// not recovered: Method not found @18338E0
		ArgumentNullException ex6 = new ArgumentNullException();
		obj5 = 1;
		string text6 = default;
		text3 = text6;
		goto IL_0268;
		IL_043e:
		bool flag6 = obj4 == null;
		object obj9 = !flag6;
		if (obj9 == null)
		{
			obj4 = 1;
		}
		int num7 = _0024Tkuvog((int)obj6);
		bool flag7 = ex == null;
		object obj10 = !flag7;
		if (obj10 != null)
		{
			goto IL_0268;
		}
		bool flag8 = obj3 == null;
		object obj11 = !flag8;
		OutOfMemoryException ex7 = ex;
		if (obj11 == null)
		{
			return result;
		}
		goto IL_0276;
		IL_0268:
		ex7 = new OutOfMemoryException();
		goto IL_0276;
		IL_0285:
		throw new NullReferenceException();
		IL_0276:
		// not recovered: Method not found @186C100
		goto IL_0285;
	}

	[Token(Token = "0x60002A4")]
	[Address(RVA = "0x1A87BBC", Offset = "0x1A83BBC", Length = "0x1FC")]
	private unsafe static int _0024rRYxrU(ulong _1, byte[] _2, int _3)
	{
		GCHandle gCHandle = GCHandle.Alloc(_2, GCHandleType.Pinned);
		GCHandle gCHandle2 = default;
		IntPtr intPtr = gCHandle2.AddrOfPinnedObject();
		IntPtr intPtr2 = new IntPtr(_3);
		IntPtr intPtr3 = new IntPtr((long)_1);
		IntPtr intPtr4 = new IntPtr(_3);
		int _4 = _0024WbyYrB();
		IntPtr _5 = new IntPtr(1);
		IntPtr _6 = new IntPtr(1);
		_0024zbUKsJ _7 = default;
		_0024zbUKsJ _8 = default;
		IntPtr intPtr5 = _0024Itxoox(_4, ref _7, _5, ref _8, _6, (IntPtr)0);
		int num = (int)intPtr5;
		gCHandle2.Free();
		object obj = 0;
		object obj2 = 0;
		int num2 = 0;
		GCHandle gCHandle3 = (GCHandle)(&gCHandle2);
		int num3 = num;
		OutOfMemoryException ex2 = default;
		object obj4 = default;
		while (true)
		{
			bool flag = obj2 == null;
			object obj3 = !flag;
			if (obj3 == null)
			{
				return num3;
			}
			// not recovered: Method not found @186C100
			if ((nint)obj == 2)
			{
				// not recovered: Method not found @3AE3D70
				// not recovered: Method not found @3AE3D80
				obj2 = 1;
				num3 = num2;
			}
			else
			{
				bool flag2 = (nint)obj != 1;
				OutOfMemoryException ex = ex2;
				if (flag2)
				{
					break;
				}
				// not recovered: Method not found @3AE3D70
				num3 = (int)obj4;
				// not recovered: Method not found @3AE3D80
				num2 = (int)obj4;
			}
			gCHandle2.Free();
			bool flag3 = num3 == 0;
			obj = 0;
			gCHandle3 = (GCHandle)(&gCHandle2);
			if (!flag3)
			{
				OutOfMemoryException ex3 = new OutOfMemoryException();
				obj = 0;
				OutOfMemoryException ex = ex3;
				break;
			}
		}
		// not recovered: Method not found @15D57B8
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		int result = default;
		return result;
	}

	[Token(Token = "0x60002A5")]
	[Address(RVA = "0x1A87DB8", Offset = "0x1A83DB8", Length = "0x494")]
	static _0024rLwSEC()
	{
		// not recovered: Unmanaged memory load: [3CD4B68]
		object obj = 0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		string text = _0024heeIMv._0024GSIWlx(152);
		// not recovered: Unmanaged memory load: [v44 @ X0_v3+18]
		if ((nint)0 != 0)
		{
			object obj3 = default;
			object obj2 = obj3 + 32;
			obj2 = text;
			// not recovered: Method not found @1833880
			string text2 = _0024heeIMv._0024GSIWlx(153);
			// not recovered: Unmanaged memory load: [v161 @ X20_v5-8]
			object obj4 = 0 & 0xFFFFFFFEL;
			if (obj4 != null)
			{
				object obj5 = obj3 + 40;
				obj5 = text2;
				// not recovered: Method not found @1833880
				string text3 = _0024heeIMv._0024GSIWlx(154);
				// not recovered: Unmanaged memory load: [v288 @ X20_v7-10]
				bool flag = (nint)0 < (nint)2;
				object obj6 = !flag;
				// not recovered: Unmanaged memory load: [v288 @ X20_v7-10]
				object obj7 = -2;
				bool flag2 = obj7 == null;
				object obj8 = ~obj6;
				object obj9 = obj8 | flag2;
				if (obj9 == null)
				{
					object obj10 = obj3 + 48;
					obj10 = text3;
					// not recovered: Method not found @1833880
					string text4 = _0024heeIMv._0024GSIWlx(155);
					// not recovered: Unmanaged memory load: [v289 @ X20_v9-18]
					object obj11 = 0 & 0xFFFFFFFCL;
					if (obj11 != null)
					{
						object obj12 = obj3 + 56;
						obj12 = text4;
						// not recovered: Method not found @1833880
						string text5 = _0024heeIMv._0024GSIWlx(156);
						// not recovered: Unmanaged memory load: [v290 @ X20_v11-20]
						bool flag3 = (nint)0 < (nint)4;
						object obj13 = !flag3;
						// not recovered: Unmanaged memory load: [v290 @ X20_v11-20]
						object obj14 = -4;
						bool flag4 = obj14 == null;
						object obj15 = ~obj13;
						object obj16 = obj15 | flag4;
						if (obj16 == null)
						{
							object obj17 = obj3 + 64;
							obj17 = text5;
							// not recovered: Method not found @1833880
							string text6 = _0024heeIMv._0024GSIWlx(157);
							// not recovered: Unmanaged memory load: [v291 @ X20_v13-28]
							bool flag5 = (nint)0 < (nint)5;
							object obj18 = !flag5;
							// not recovered: Unmanaged memory load: [v291 @ X20_v13-28]
							object obj19 = -5;
							bool flag6 = obj19 == null;
							object obj20 = ~obj18;
							object obj21 = obj20 | flag6;
							if (obj21 == null)
							{
								object obj22 = obj3 + 72;
								obj22 = text6;
								// not recovered: Method not found @1833880
								string text7 = _0024heeIMv._0024GSIWlx(158);
								// not recovered: Unmanaged memory load: [v155 @ X20_v15-30]
								bool flag7 = (nint)0 < (nint)6;
								object obj23 = !flag7;
								// not recovered: Unmanaged memory load: [v155 @ X20_v15-30]
								object obj24 = -6;
								bool flag8 = obj24 == null;
								object obj25 = ~obj23;
								object obj26 = obj25 | flag8;
								if (obj26 == null)
								{
									// not recovered: Unmanaged memory load: [3CD7560]
									object obj27 = 0;
									object obj28 = obj3 + 80;
									obj28 = text7;
									// not recovered: Method not found @1833880
									object obj29 = obj27;
									// not recovered: Unmanaged memory load: [v368 @ X8_v13+98]
									object obj30 = 0;
									obj30 = obj3;
									object obj31 = obj27;
									// not recovered: Method not found @1833880
									// not recovered: Unknown call target operand: "SzArrayNew"
									string text8 = _0024heeIMv._0024GSIWlx(159);
									// not recovered: Unmanaged memory load: [v375 @ X0_v41+18]
									if ((nint)0 != 0)
									{
										object obj33 = default;
										object obj32 = obj33 + 32;
										obj32 = text8;
										// not recovered: Method not found @1833880
										string text9 = _0024heeIMv._0024GSIWlx(160);
										// not recovered: Unmanaged memory load: [v292 @ X20_v17-8]
										object obj34 = 0 & 0xFFFFFFFEL;
										if (obj34 != null)
										{
											object obj35 = obj33 + 40;
											obj35 = text9;
											// not recovered: Method not found @1833880
											string text10 = _0024heeIMv._0024GSIWlx(161);
											// not recovered: Unmanaged memory load: [v156 @ X20_v19-10]
											bool flag9 = (nint)0 < (nint)2;
											object obj36 = !flag9;
											// not recovered: Unmanaged memory load: [v156 @ X20_v19-10]
											object obj37 = -2;
											bool flag10 = obj37 == null;
											object obj38 = ~obj36;
											object obj39 = obj38 | flag10;
											if (obj39 == null)
											{
												object obj40 = obj33 + 48;
												obj40 = text10;
												// not recovered: Method not found @1833880
												object obj41 = obj27;
												// not recovered: Unmanaged memory load: [v393 @ X8_v19+98]
												object obj42 = 0;
												// not recovered: Unmanaged memory load: [v393 @ X8_v19+98]
												object obj43 = (nint)0 + (nint)8;
												// not recovered: Method not found @1833880
												// not recovered: Unknown call target operand: "SzArrayNew"
												string text11 = _0024heeIMv._0024GSIWlx(162);
												// not recovered: Unmanaged memory load: [v399 @ X0_v58+18]
												if ((nint)0 != 0)
												{
													object obj45 = default;
													object obj44 = obj45 + 32;
													obj44 = text11;
													// not recovered: Method not found @1833880
													string text12 = _0024heeIMv._0024GSIWlx(163);
													// not recovered: Unmanaged memory load: [v293 @ X20_v21-8]
													object obj46 = 0 & 0xFFFFFFFEL;
													if (obj46 != null)
													{
														object obj47 = obj45 + 40;
														obj47 = text12;
														// not recovered: Method not found @1833880
														string text13 = _0024heeIMv._0024GSIWlx(164);
														// not recovered: Unmanaged memory load: [v294 @ X20_v23-10]
														bool flag11 = (nint)0 < (nint)2;
														object obj48 = !flag11;
														// not recovered: Unmanaged memory load: [v294 @ X20_v23-10]
														object obj49 = -2;
														bool flag12 = obj49 == null;
														object obj50 = ~obj48;
														object obj51 = obj50 | flag12;
														if (obj51 == null)
														{
															object obj52 = obj45 + 48;
															obj52 = text13;
															// not recovered: Method not found @1833880
															string text14 = _0024heeIMv._0024GSIWlx(165);
															// not recovered: Unmanaged memory load: [v295 @ X20_v25-18]
															object obj53 = 0 & 0xFFFFFFFCL;
															if (obj53 != null)
															{
																object obj54 = obj45 + 56;
																obj54 = text14;
																// not recovered: Method not found @1833880
																string text15 = _0024heeIMv._0024GSIWlx(0);
																// not recovered: Unmanaged memory load: [v296 @ X20_v27-20]
																bool flag13 = (nint)0 < (nint)4;
																object obj55 = !flag13;
																// not recovered: Unmanaged memory load: [v296 @ X20_v27-20]
																object obj56 = -4;
																bool flag14 = obj56 == null;
																object obj57 = ~obj55;
																object obj58 = obj57 | flag14;
																if (obj58 == null)
																{
																	object obj59 = obj45 + 64;
																	obj59 = text15;
																	// not recovered: Method not found @1833880
																	string text16 = _0024heeIMv._0024GSIWlx(167);
																	// not recovered: Unmanaged memory load: [v157 @ X20_v29-28]
																	bool flag15 = (nint)0 < (nint)5;
																	object obj60 = !flag15;
																	// not recovered: Unmanaged memory load: [v157 @ X20_v29-28]
																	object obj61 = -5;
																	bool flag16 = obj61 == null;
																	object obj62 = ~obj60;
																	object obj63 = obj62 | flag16;
																	if (obj63 == null)
																	{
																		object obj64 = obj45 + 72;
																		obj64 = text16;
																		// not recovered: Method not found @1833880
																		object obj65 = obj27;
																		// not recovered: Unmanaged memory load: [v436 @ X8_v27+98]
																		object obj66 = 0;
																		// not recovered: Unmanaged memory load: [v436 @ X8_v27+98]
																		object obj67 = (nint)0 + (nint)16;
																		// not recovered: Method not found @1833880
																		// not recovered: Unknown call target operand: "SzArrayNew"
																		string text17 = _0024heeIMv._0024GSIWlx(168);
																		// not recovered: Unmanaged memory load: [v442 @ X0_v87+18]
																		if ((nint)0 != 0)
																		{
																			object obj69 = default;
																			object obj68 = obj69 + 32;
																			obj68 = text17;
																			// not recovered: Method not found @1833880
																			string text18 = _0024heeIMv._0024GSIWlx(169);
																			// not recovered: Unmanaged memory load: [v297 @ X20_v31-8]
																			object obj70 = 0 & 0xFFFFFFFEL;
																			if (obj70 != null)
																			{
																				// not recovered: Unmanaged memory load: [3CD4A78]
																				object obj71 = 0;
																				object obj72 = obj69 + 40;
																				obj72 = text18;
																				// not recovered: Method not found @1833880
																				object obj73 = obj27;
																				// not recovered: Unmanaged memory load: [v455 @ X8_v31+98]
																				object obj74 = 0;
																				// not recovered: Unmanaged memory load: [v455 @ X8_v31+98]
																				object obj75 = (nint)0 + (nint)24;
																				// not recovered: Method not found @1833880
																				object obj76 = obj27;
																				// not recovered: Unmanaged memory load: [v461 @ X8_v33+98]
																				object obj77 = 0;
																				_ = 64;
																				// not recovered: Unmanaged memory load: [v461 @ X8_v33+98]
																				object obj78 = 0;
																				// not recovered: Unmanaged memory load: [v461 @ X8_v33+98]
																				object obj79 = (nint)0 + (nint)96;
																				// not recovered: Method not found @1833880
																				object obj80 = obj27;
																				// not recovered: Unmanaged memory load: [v468 @ X8_v35+98]
																				object obj81 = 0;
																				// not recovered: Unmanaged memory load: [v468 @ X8_v35+98]
																				object obj82 = (nint)0 + (nint)104;
																				// not recovered: Method not found @1833880
																				return;
																			}
																		}
																	}
																}
															}
														}
													}
												}
											}
										}
									}
								}
							}
						}
					}
				}
			}
		}
		IndexOutOfRangeException ex = new IndexOutOfRangeException();
		throw new NullReferenceException();
	}
}
