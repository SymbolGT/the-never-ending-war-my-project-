using System.Runtime.CompilerServices;
using Unity.IL2CPP.Metadata;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x20006AF")]
public struct LogoutCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x400122E")]
	[FieldOffset(Offset = "0x0")]
	private Result ResultCode__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x400122F")]
	[FieldOffset(Offset = "0x8")]
	private object ClientData__BackingField;

	[Token(Token = "0x170006D2")]
	public Result ResultCode
	{
		[CompilerGenerated]
		[Token(Token = "0x6001C14")]
		[Address(RVA = "0x1BB248C", Offset = "0x1BAE48C", Length = "0x8")]
		readonly get
		{
			return ResultCode__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6001C15")]
		[Address(RVA = "0x1BB2494", Offset = "0x1BAE494", Length = "0x8")]
		set
		{
			ResultCode__BackingField = value;
		}
	}

	[Token(Token = "0x170006D3")]
	public unsafe object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x6001C16")]
		[Address(RVA = "0x1BB249C", Offset = "0x1BAE49C", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6001C17")]
		[Address(RVA = "0x1BB24A4", Offset = "0x1BAE4A4", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170006D4")]
	[field: Token(Token = "0x4001230")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe ProductUserId LocalUserId
	{
		[Token(Token = "0x6001C18")]
		[Address(RVA = "0x1BB24AC", Offset = "0x1BAE4AC", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001C19")]
		[Address(RVA = "0x1BB24B4", Offset = "0x1BAE4B4", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6001C1A")]
	[Address(RVA = "0x1BB24BC", Offset = "0x1BAE4BC", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x6001C1B")]
	[Address(RVA = "0x1BB24C4", Offset = "0x1BAE4C4", Length = "0x20")]
	public Result? GetResultCode()
	{
		return (Result?)new Unity.IL2CPP.Metadata.__Il2CppInt32Enum?((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)ResultCode__BackingField);
	}
}
