using System.Runtime.CompilerServices;
using Unity.IL2CPP.Metadata;

namespace Epic.OnlineServices.Sessions;

[Token(Token = "0x20001BA")]
public struct StartSessionCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x40005A1")]
	[FieldOffset(Offset = "0x0")]
	private Result ResultCode__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x40005A2")]
	[FieldOffset(Offset = "0x8")]
	private object ClientData__BackingField;

	[Token(Token = "0x1700018B")]
	public Result ResultCode
	{
		[CompilerGenerated]
		[Token(Token = "0x6000916")]
		[Address(RVA = "0x1B607F8", Offset = "0x1B5C7F8", Length = "0x8")]
		readonly get
		{
			return ResultCode__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000917")]
		[Address(RVA = "0x1B60800", Offset = "0x1B5C800", Length = "0x8")]
		set
		{
			ResultCode__BackingField = value;
		}
	}

	[Token(Token = "0x1700018C")]
	public unsafe object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x6000918")]
		[Address(RVA = "0x1B60808", Offset = "0x1B5C808", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000919")]
		[Address(RVA = "0x1B60810", Offset = "0x1B5C810", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x600091A")]
	[Address(RVA = "0x1B60818", Offset = "0x1B5C818", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x600091B")]
	[Address(RVA = "0x1B60820", Offset = "0x1B5C820", Length = "0x20")]
	public Result? GetResultCode()
	{
		return (Result?)new Unity.IL2CPP.Metadata.__Il2CppInt32Enum?((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)ResultCode__BackingField);
	}
}
