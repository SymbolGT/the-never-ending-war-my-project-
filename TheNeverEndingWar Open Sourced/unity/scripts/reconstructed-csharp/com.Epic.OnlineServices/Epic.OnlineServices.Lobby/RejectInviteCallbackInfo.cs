using System.Runtime.CompilerServices;
using Unity.IL2CPP.Metadata;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x20004D5")]
public struct RejectInviteCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x4000D4E")]
	[FieldOffset(Offset = "0x0")]
	private Result ResultCode__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x4000D4F")]
	[FieldOffset(Offset = "0x8")]
	private object ClientData__BackingField;

	[Token(Token = "0x170004C8")]
	public Result ResultCode
	{
		[CompilerGenerated]
		[Token(Token = "0x60014F8")]
		[Address(RVA = "0x1B94D38", Offset = "0x1B90D38", Length = "0x8")]
		readonly get
		{
			return ResultCode__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x60014F9")]
		[Address(RVA = "0x1B94D40", Offset = "0x1B90D40", Length = "0x8")]
		set
		{
			ResultCode__BackingField = value;
		}
	}

	[Token(Token = "0x170004C9")]
	public unsafe object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x60014FA")]
		[Address(RVA = "0x1B94D48", Offset = "0x1B90D48", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x60014FB")]
		[Address(RVA = "0x1B94D50", Offset = "0x1B90D50", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170004CA")]
	[field: Token(Token = "0x4000D50")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe Utf8String InviteId
	{
		[Token(Token = "0x60014FC")]
		[Address(RVA = "0x1B94D58", Offset = "0x1B90D58", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60014FD")]
		[Address(RVA = "0x1B94D60", Offset = "0x1B90D60", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x60014FE")]
	[Address(RVA = "0x1B94D68", Offset = "0x1B90D68", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x60014FF")]
	[Address(RVA = "0x1B94D70", Offset = "0x1B90D70", Length = "0x20")]
	public Result? GetResultCode()
	{
		return (Result?)new Unity.IL2CPP.Metadata.__Il2CppInt32Enum?((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)ResultCode__BackingField);
	}
}
