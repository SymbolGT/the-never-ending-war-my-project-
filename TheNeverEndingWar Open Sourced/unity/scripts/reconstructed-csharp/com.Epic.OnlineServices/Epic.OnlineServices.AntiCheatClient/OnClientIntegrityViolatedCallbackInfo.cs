using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.AntiCheatClient;

[Token(Token = "0x2000770")]
public struct OnClientIntegrityViolatedCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x4001476")]
	[FieldOffset(Offset = "0x0")]
	private object ClientData__BackingField;

	[Token(Token = "0x17000790")]
	public object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x6001ED6")]
		[Address(RVA = "0x1BBDCB4", Offset = "0x1BB9CB4", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6001ED7")]
		[Address(RVA = "0x1BBDCBC", Offset = "0x1BB9CBC", Length = "0x8")]
		set
		{
			ClientData__BackingField = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000791")]
	[field: Token(Token = "0x4001477")]
	[field: FieldOffset(Offset = "0x8")]
	public AntiCheatClientViolationType ViolationType
	{
		[Token(Token = "0x6001ED8")]
		[Address(RVA = "0x1BBDCC4", Offset = "0x1BB9CC4", Length = "0x8")]
		get;
		[Token(Token = "0x6001ED9")]
		[Address(RVA = "0x1BBDCCC", Offset = "0x1BB9CCC", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000792")]
	[field: Token(Token = "0x4001478")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe Utf8String ViolationMessage
	{
		[Token(Token = "0x6001EDA")]
		[Address(RVA = "0x1BBDCD4", Offset = "0x1BB9CD4", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001EDB")]
		[Address(RVA = "0x1BBDCDC", Offset = "0x1BB9CDC", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6001EDC")]
	[Address(RVA = "0x1BBDCE4", Offset = "0x1BB9CE4", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x6001EDD")]
	[Address(RVA = "0x1BBDCEC", Offset = "0x1BB9CEC", Length = "0x8")]
	public Result? GetResultCode()
	{
		return (Result?)(object)0;
	}
}
