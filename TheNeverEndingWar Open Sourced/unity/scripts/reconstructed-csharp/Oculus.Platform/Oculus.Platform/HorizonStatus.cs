using System;

namespace Oculus.Platform;

[Token(Token = "0x2000078")]
public class HorizonStatus
{
	[Token(Token = "0x40000D1")]
	[FieldOffset(Offset = "0x10")]
	private int code;

	[Token(Token = "0x40000D2")]
	[FieldOffset(Offset = "0x18")]
	private string context;

	[Token(Token = "0x6000173")]
	[Address(RVA = "0x2F605B8", Offset = "0x2F5C5B8", Length = "0x38")]
	public HorizonStatus(int code, string context)
	{
		object obj = this + 24;
		obj = context;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x6000174")]
	[Address(RVA = "0x2F605A8", Offset = "0x2F5C5A8", Length = "0x10")]
	public bool IsSuccess()
	{
		return code == 0;
	}

	[Token(Token = "0x6000175")]
	[Address(RVA = "0x2F605F0", Offset = "0x2F5C5F0", Length = "0x32C")]
	public void ThrowIfError()
	{
		bool flag = code == 0;
		object obj = !flag;
		if (obj == null)
		{
			return;
		}
		object obj2 = code - 1;
		bool flag2 = (nint)obj2 < 18;
		object obj3 = !flag2;
		object obj4 = obj2 - 18;
		bool flag3 = obj4 == null;
		object obj5 = !flag3;
		object obj6 = obj3 & obj5;
		string message = default;
		if (obj6 == null)
		{
			object obj7 = 11374592 + 2900;
			// not recovered: Unmanaged memory load: [v41 @ X9_v2+v13 @ X8_v2]
			object obj8 = (nint)49677872 + (nint)0;
			// not recovered: Indirect jump: v38 @ X10_v2 (should have been resolved before IL gen)
		}
		else
		{
			// not recovered: Method not found @18338E0
			string text = default;
			message = text + context;
			// not recovered: Method not found @18338E0
		}
		HorizonException ex = new HorizonException(message);
		// not recovered: Method not found @18338E0
		throw new ArgumentNullException();
	}

	[Token(Token = "0x6000176")]
	[Address(RVA = "0x2F68BF0", Offset = "0x2F64BF0", Length = "0x8")]
	public int Code()
	{
		return code;
	}

	[Token(Token = "0x6000177")]
	[Address(RVA = "0x2F68BF8", Offset = "0x2F64BF8", Length = "0x8")]
	public string GetContext()
	{
		return context;
	}
}
