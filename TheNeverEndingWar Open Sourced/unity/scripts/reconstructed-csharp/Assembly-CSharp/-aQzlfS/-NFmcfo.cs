using System;
using Obfuz;

namespace _0024aQzlfS;

[Token(Token = "0x200022F")]
public class _0024NFmcfo : EncryptorBase
{
	[Token(Token = "0x400178C")]
	private const int _0024eUhOSK = 8;

	[Token(Token = "0x400178D")]
	private const int _0024mnneCb = 256;

	[Token(Token = "0x400178E")]
	private const int _0024PGOMQw = 255;

	[Token(Token = "0x400178F")]
	[FieldOffset(Offset = "0x10")]
	private readonly int[] _0024egnsVd;

	[Token(Token = "0x17000271")]
	public override int _0024ZMneaX
	{
		[Token(Token = "0x600129B")]
		[Address(RVA = "0x1A65F48", Offset = "0x1A61F48", Length = "0x8")]
		get
		{
			return 256;
		}
	}

	[Token(Token = "0x600129A")]
	[Address(RVA = "0x1A65F0C", Offset = "0x1A61F0C", Length = "0x3C")]
	public _0024NFmcfo(byte[] _1)
	{
		int[] array = EncryptorBase.ConvertToIntKey(_1);
		object obj = this + 16;
		obj = array;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x600129C")]
	[Address(RVA = "0x1A65F50", Offset = "0x1A61F50", Length = "0x6C")]
	public override int Encrypt(int _1, int _2, int _3)
	{
		int num = default;
		int num4 = default;
		if (num != 0)
		{
			int num2;
			object obj4;
			do
			{
				num2 = num >> 8;
				// not recovered: Not implemented instruction: "Instruction BFI not yet implemented."
				bool flag = num < 255;
				object obj = !flag;
				object obj2 = num - 255;
				bool flag2 = obj2 == null;
				object obj3 = !flag2;
				obj4 = obj & obj3;
			}
			while (obj4 != null);
			bool flag3 = num2 == 0;
			int num3 = num4;
			if (!flag3)
			{
				object obj8;
				do
				{
					int _4 = num2 & 0xFF;
					int num5 = _0024rAowTw(num4, _4, _3);
					bool flag4 = num2 < 255;
					object obj5 = !flag4;
					object obj6 = num2 - 255;
					bool flag5 = obj6 == null;
					object obj7 = !flag5;
					obj8 = obj5 & obj7;
					num4 = num5;
					num3 = num5;
				}
				while (obj8 != null);
			}
			num4 = num3;
		}
		return num4;
	}

	[Token(Token = "0x600129D")]
	[Address(RVA = "0x1A68FC8", Offset = "0x1A64FC8", Length = "0x4C")]
	public override int Decrypt(int _1, int _2, int _3)
	{
		int num2 = default;
		if (_2 != 0)
		{
			int num;
			object obj4;
			do
			{
				int _4 = _2 & 0xFF;
				num = _0024XjNCIt(num2, _4, _3);
				bool flag = _2 < 255;
				object obj = !flag;
				object obj2 = _2 - 255;
				bool flag2 = obj2 == null;
				object obj3 = !flag2;
				obj4 = obj & obj3;
				num2 = num;
			}
			while (obj4 != null);
			num2 = num;
		}
		return num2;
	}

	[Token(Token = "0x600129E")]
	[Address(RVA = "0x1A65FBC", Offset = "0x1A61FBC", Length = "0x300C")]
	private int _0024rAowTw(int _1, int _2, int _3)
	{
		bool flag = _2 < 255;
		object obj = !flag;
		object obj2 = _2 - 255;
		bool flag2 = obj2 == null;
		object obj3 = !flag2;
		object obj4 = obj & obj3;
		if (obj4 == null)
		{
			object obj5 = 10874880 + 972;
			// not recovered: Unmanaged memory load: [v20 @ X9_v2+_2 @ X2 (System.Int32)*2]
			object obj6 = (nint)27680744 + (nint)0;
			// not recovered: Indirect jump: v23 @ X10_v2 (should have been resolved before IL gen)
		}
		// not recovered: Unmanaged memory load: [3CD4FE0]
		object obj7 = 0;
		// not recovered: Method not found @1833988
		// not recovered: Method not found @18338E0
		string format = default;
		object arg = default;
		string message = string.Format(format, arg);
		// not recovered: Unmanaged memory load: [3CD4FE8]
		object obj8 = 0;
		Exception ex = new Exception(message);
		// not recovered: Method not found @18338E0
		ArgumentNullException ex2 = new ArgumentNullException();
		return (int)ex2;
	}

	[Token(Token = "0x600129F")]
	[Address(RVA = "0x1A69014", Offset = "0x1A65014", Length = "0x3220")]
	private int _0024XjNCIt(int _1, int _2, int _3)
	{
		bool flag = _2 < 255;
		object obj = !flag;
		object obj2 = _2 - 255;
		bool flag2 = obj2 == null;
		object obj3 = !flag2;
		object obj4 = obj & obj3;
		if (obj4 == null)
		{
			object obj5 = 10874880 + 1484;
			// not recovered: Unmanaged memory load: [v20 @ X9_v2+_2 @ X2 (System.Int32)*2]
			object obj6 = (nint)27693120 + (nint)0;
			// not recovered: Indirect jump: v23 @ X10_v2 (should have been resolved before IL gen)
		}
		// not recovered: Unmanaged memory load: [3CD4FE0]
		object obj7 = 0;
		// not recovered: Method not found @1833988
		// not recovered: Method not found @18338E0
		string format = default;
		object arg = default;
		string message = string.Format(format, arg);
		// not recovered: Unmanaged memory load: [3CD4FE8]
		object obj8 = 0;
		Exception ex = new Exception(message);
		// not recovered: Method not found @18338E0
		ArgumentNullException ex2 = new ArgumentNullException();
		return (int)ex2;
	}
}
