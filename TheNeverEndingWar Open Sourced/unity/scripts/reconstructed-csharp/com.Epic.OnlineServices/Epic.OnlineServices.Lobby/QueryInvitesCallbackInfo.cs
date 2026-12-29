using System.Runtime.CompilerServices;
using Unity.IL2CPP.Metadata;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x20004CF")]
public struct QueryInvitesCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x4000D3B")]
	[FieldOffset(Offset = "0x0")]
	private Result ResultCode__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x4000D3C")]
	[FieldOffset(Offset = "0x8")]
	private object ClientData__BackingField;

	[Token(Token = "0x170004BD")]
	public Result ResultCode
	{
		[CompilerGenerated]
		[Token(Token = "0x60014DC")]
		[Address(RVA = "0x1B94A24", Offset = "0x1B90A24", Length = "0x8")]
		readonly get
		{
			return ResultCode__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x60014DD")]
		[Address(RVA = "0x1B94A2C", Offset = "0x1B90A2C", Length = "0x8")]
		set
		{
			ResultCode__BackingField = value;
		}
	}

	[Token(Token = "0x170004BE")]
	public unsafe object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x60014DE")]
		[Address(RVA = "0x1B94A34", Offset = "0x1B90A34", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x60014DF")]
		[Address(RVA = "0x1B94A3C", Offset = "0x1B90A3C", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170004BF")]
	[field: Token(Token = "0x4000D3D")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe ProductUserId LocalUserId
	{
		[Token(Token = "0x60014E0")]
		[Address(RVA = "0x1B94A44", Offset = "0x1B90A44", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60014E1")]
		[Address(RVA = "0x1B94A4C", Offset = "0x1B90A4C", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x60014E2")]
	[Address(RVA = "0x1B94A54", Offset = "0x1B90A54", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x60014E3")]
	[Address(RVA = "0x1B94A5C", Offset = "0x1B90A5C", Length = "0x20")]
	public Result? GetResultCode()
	{
		return (Result?)new Unity.IL2CPP.Metadata.__Il2CppInt32Enum?((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)ResultCode__BackingField);
	}
}
