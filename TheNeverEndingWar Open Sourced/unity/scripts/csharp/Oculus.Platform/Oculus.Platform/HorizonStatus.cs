using Cpp2ILInjected;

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
	}

	[Token(Token = "0x6000174")]
	[Address(RVA = "0x2F605A8", Offset = "0x2F5C5A8", Length = "0x10")]
	public bool IsSuccess()
	{
		return false;
	}

	[Token(Token = "0x6000175")]
	[Address(RVA = "0x2F605F0", Offset = "0x2F5C5F0", Length = "0x32C")]
	public void ThrowIfError()
	{
	}

	[Token(Token = "0x6000176")]
	[Address(RVA = "0x2F68BF0", Offset = "0x2F64BF0", Length = "0x8")]
	public int Code()
	{
		return 0;
	}

	[Token(Token = "0x6000177")]
	[Address(RVA = "0x2F68BF8", Offset = "0x2F64BF8", Length = "0x8")]
	public string GetContext()
	{
		return null;
	}
}
