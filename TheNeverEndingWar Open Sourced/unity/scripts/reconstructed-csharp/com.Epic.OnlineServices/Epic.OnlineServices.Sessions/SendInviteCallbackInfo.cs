using System.Runtime.CompilerServices;
using Unity.IL2CPP.Metadata;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x2000174")]
public struct SendInviteCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x40004BF")]
	[FieldOffset(Offset = "0x0")]
	private Result ResultCode__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x40004C0")]
	[FieldOffset(Offset = "0x8")]
	private object ClientData__BackingField;

	[Token(Token = "0x17000145")]
	public Result ResultCode
	{
		[CompilerGenerated]
		[Token(Token = "0x6000805")]
		[Address(RVA = "0x1B5B1E8", Offset = "0x1B571E8", Length = "0x8")]
		readonly get
		{
			return ResultCode__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000806")]
		[Address(RVA = "0x1B5B1F0", Offset = "0x1B571F0", Length = "0x8")]
		set
		{
			ResultCode__BackingField = value;
		}
	}

	[Token(Token = "0x17000146")]
	public unsafe object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x6000807")]
		[Address(RVA = "0x1B5B1F8", Offset = "0x1B571F8", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000808")]
		[Address(RVA = "0x1B5B200", Offset = "0x1B57200", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6000809")]
	[Address(RVA = "0x1B5B208", Offset = "0x1B57208", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x600080A")]
	[Address(RVA = "0x1B5B210", Offset = "0x1B57210", Length = "0x20")]
	public Result? GetResultCode()
	{
		return (Result?)new Unity.IL2CPP.Metadata.__Il2CppInt32Enum?((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)ResultCode__BackingField);
	}
}
