using System.Runtime.CompilerServices;
using Unity.IL2CPP.Metadata;

namespace Epic.OnlineServices.RTCAdmin;

[Token(Token = "0x20002AA")]
public struct KickCompleteCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x40007EE")]
	[FieldOffset(Offset = "0x0")]
	private Result ResultCode__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x40007EF")]
	[FieldOffset(Offset = "0x8")]
	private object ClientData__BackingField;

	[Token(Token = "0x17000292")]
	public Result ResultCode
	{
		[CompilerGenerated]
		[Token(Token = "0x6000CB6")]
		[Address(RVA = "0x1B6F860", Offset = "0x1B6B860", Length = "0x8")]
		readonly get
		{
			return ResultCode__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000CB7")]
		[Address(RVA = "0x1B6F868", Offset = "0x1B6B868", Length = "0x8")]
		set
		{
			ResultCode__BackingField = value;
		}
	}

	[Token(Token = "0x17000293")]
	public unsafe object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x6000CB8")]
		[Address(RVA = "0x1B6F870", Offset = "0x1B6B870", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000CB9")]
		[Address(RVA = "0x1B6F878", Offset = "0x1B6B878", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6000CBA")]
	[Address(RVA = "0x1B6F880", Offset = "0x1B6B880", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x6000CBB")]
	[Address(RVA = "0x1B6F888", Offset = "0x1B6B888", Length = "0x20")]
	public Result? GetResultCode()
	{
		return (Result?)new Unity.IL2CPP.Metadata.__Il2CppInt32Enum?((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)ResultCode__BackingField);
	}
}
