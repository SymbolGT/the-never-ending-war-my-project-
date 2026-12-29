using System.Runtime.CompilerServices;
using Unity.IL2CPP.Metadata;

namespace Epic.OnlineServices.Achievements;

[Token(Token = "0x2000838")]
public struct OnQueryDefinitionsCompleteCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x40016EE")]
	[FieldOffset(Offset = "0x0")]
	private Result ResultCode__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x40016EF")]
	[FieldOffset(Offset = "0x8")]
	private object ClientData__BackingField;

	[Token(Token = "0x17000887")]
	public Result ResultCode
	{
		[CompilerGenerated]
		[Token(Token = "0x6002233")]
		[Address(RVA = "0x1BCB81C", Offset = "0x1BC781C", Length = "0x8")]
		readonly get
		{
			return ResultCode__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6002234")]
		[Address(RVA = "0x1BCB824", Offset = "0x1BC7824", Length = "0x8")]
		set
		{
			ResultCode__BackingField = value;
		}
	}

	[Token(Token = "0x17000888")]
	public unsafe object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x6002235")]
		[Address(RVA = "0x1BCB82C", Offset = "0x1BC782C", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6002236")]
		[Address(RVA = "0x1BCB834", Offset = "0x1BC7834", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6002237")]
	[Address(RVA = "0x1BCB83C", Offset = "0x1BC783C", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x6002238")]
	[Address(RVA = "0x1BCB844", Offset = "0x1BC7844", Length = "0x20")]
	public Result? GetResultCode()
	{
		return (Result?)new Unity.IL2CPP.Metadata.__Il2CppInt32Enum?((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)ResultCode__BackingField);
	}
}
