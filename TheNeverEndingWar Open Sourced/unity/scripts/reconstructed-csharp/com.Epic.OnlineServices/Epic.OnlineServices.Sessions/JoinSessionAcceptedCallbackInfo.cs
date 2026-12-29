using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x200012E")]
public struct JoinSessionAcceptedCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x4000467")]
	[FieldOffset(Offset = "0x0")]
	private object ClientData__BackingField;

	[Token(Token = "0x17000115")]
	public object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x6000711")]
		[Address(RVA = "0x1B55EA4", Offset = "0x1B51EA4", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000712")]
		[Address(RVA = "0x1B55EAC", Offset = "0x1B51EAC", Length = "0x8")]
		set
		{
			ClientData__BackingField = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000116")]
	[field: Token(Token = "0x4000468")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe ProductUserId LocalUserId
	{
		[Token(Token = "0x6000713")]
		[Address(RVA = "0x1B55EB4", Offset = "0x1B51EB4", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000714")]
		[Address(RVA = "0x1B55EBC", Offset = "0x1B51EBC", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000117")]
	[field: Token(Token = "0x4000469")]
	[field: FieldOffset(Offset = "0x10")]
	public ulong UiEventId
	{
		[Token(Token = "0x6000715")]
		[Address(RVA = "0x1B55EC4", Offset = "0x1B51EC4", Length = "0x8")]
		get;
		[Token(Token = "0x6000716")]
		[Address(RVA = "0x1B55ECC", Offset = "0x1B51ECC", Length = "0x8")]
		set;
	}

	[Token(Token = "0x6000717")]
	[Address(RVA = "0x1B55ED4", Offset = "0x1B51ED4", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x6000718")]
	[Address(RVA = "0x1B55EDC", Offset = "0x1B51EDC", Length = "0x8")]
	public Result? GetResultCode()
	{
		return (Result?)(object)0;
	}
}
