using System.Runtime.CompilerServices;
using Unity.IL2CPP.Metadata;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x2000414")]
public struct JoinLobbyCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x4000BB0")]
	[FieldOffset(Offset = "0x0")]
	private Result ResultCode__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x4000BB1")]
	[FieldOffset(Offset = "0x8")]
	private object ClientData__BackingField;

	[Token(Token = "0x17000422")]
	public Result ResultCode
	{
		[CompilerGenerated]
		[Token(Token = "0x6001223")]
		[Address(RVA = "0x1B85DE0", Offset = "0x1B81DE0", Length = "0x8")]
		readonly get
		{
			return ResultCode__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6001224")]
		[Address(RVA = "0x1B85DE8", Offset = "0x1B81DE8", Length = "0x8")]
		set
		{
			ResultCode__BackingField = value;
		}
	}

	[Token(Token = "0x17000423")]
	public unsafe object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x6001225")]
		[Address(RVA = "0x1B85DF0", Offset = "0x1B81DF0", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6001226")]
		[Address(RVA = "0x1B85DF8", Offset = "0x1B81DF8", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000424")]
	[field: Token(Token = "0x4000BB2")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe Utf8String LobbyId
	{
		[Token(Token = "0x6001227")]
		[Address(RVA = "0x1B85E00", Offset = "0x1B81E00", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001228")]
		[Address(RVA = "0x1B85E08", Offset = "0x1B81E08", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6001229")]
	[Address(RVA = "0x1B85E10", Offset = "0x1B81E10", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x600122A")]
	[Address(RVA = "0x1B85E18", Offset = "0x1B81E18", Length = "0x20")]
	public Result? GetResultCode()
	{
		return (Result?)new Unity.IL2CPP.Metadata.__Il2CppInt32Enum?((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)ResultCode__BackingField);
	}
}
