using System.Runtime.CompilerServices;
using Unity.IL2CPP.Metadata;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x20001A6")]
public struct SessionSearchFindCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x4000540")]
	[FieldOffset(Offset = "0x0")]
	private Result ResultCode__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x4000541")]
	[FieldOffset(Offset = "0x8")]
	private object ClientData__BackingField;

	[Token(Token = "0x1700017F")]
	public Result ResultCode
	{
		[CompilerGenerated]
		[Token(Token = "0x60008C2")]
		[Address(RVA = "0x1B5D964", Offset = "0x1B59964", Length = "0x8")]
		readonly get
		{
			return ResultCode__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x60008C3")]
		[Address(RVA = "0x1B5D96C", Offset = "0x1B5996C", Length = "0x8")]
		set
		{
			ResultCode__BackingField = value;
		}
	}

	[Token(Token = "0x17000180")]
	public unsafe object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x60008C4")]
		[Address(RVA = "0x1B5D974", Offset = "0x1B59974", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x60008C5")]
		[Address(RVA = "0x1B5D97C", Offset = "0x1B5997C", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x60008C6")]
	[Address(RVA = "0x1B5D984", Offset = "0x1B59984", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x60008C7")]
	[Address(RVA = "0x1B5D98C", Offset = "0x1B5998C", Length = "0x20")]
	public Result? GetResultCode()
	{
		return (Result?)new Unity.IL2CPP.Metadata.__Il2CppInt32Enum?((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)ResultCode__BackingField);
	}
}
