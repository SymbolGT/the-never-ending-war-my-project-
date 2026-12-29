using System.Runtime.CompilerServices;
using Unity.IL2CPP.Metadata;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x2000170")]
public struct RejectInviteCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x40004B6")]
	[FieldOffset(Offset = "0x0")]
	private Result ResultCode__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x40004B7")]
	[FieldOffset(Offset = "0x8")]
	private object ClientData__BackingField;

	[Token(Token = "0x17000140")]
	public Result ResultCode
	{
		[CompilerGenerated]
		[Token(Token = "0x60007F7")]
		[Address(RVA = "0x1B5AFF8", Offset = "0x1B56FF8", Length = "0x8")]
		readonly get
		{
			return ResultCode__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x60007F8")]
		[Address(RVA = "0x1B5B000", Offset = "0x1B57000", Length = "0x8")]
		set
		{
			ResultCode__BackingField = value;
		}
	}

	[Token(Token = "0x17000141")]
	public unsafe object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x60007F9")]
		[Address(RVA = "0x1B5B008", Offset = "0x1B57008", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x60007FA")]
		[Address(RVA = "0x1B5B010", Offset = "0x1B57010", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x60007FB")]
	[Address(RVA = "0x1B5B018", Offset = "0x1B57018", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x60007FC")]
	[Address(RVA = "0x1B5B020", Offset = "0x1B57020", Length = "0x20")]
	public Result? GetResultCode()
	{
		return (Result?)new Unity.IL2CPP.Metadata.__Il2CppInt32Enum?((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)ResultCode__BackingField);
	}
}
