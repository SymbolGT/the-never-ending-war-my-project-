using System.Runtime.CompilerServices;
using Unity.IL2CPP.Metadata;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x200024F")]
public struct OnQueryOutputDevicesInformationCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x40006EB")]
	[FieldOffset(Offset = "0x0")]
	private Result ResultCode__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x40006EC")]
	[FieldOffset(Offset = "0x8")]
	private object ClientData__BackingField;

	[Token(Token = "0x17000224")]
	public Result ResultCode
	{
		[CompilerGenerated]
		[Token(Token = "0x6000B31")]
		[Address(RVA = "0x1B6888C", Offset = "0x1B6488C", Length = "0x8")]
		readonly get
		{
			return ResultCode__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000B32")]
		[Address(RVA = "0x1B68894", Offset = "0x1B64894", Length = "0x8")]
		set
		{
			ResultCode__BackingField = value;
		}
	}

	[Token(Token = "0x17000225")]
	public unsafe object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x6000B33")]
		[Address(RVA = "0x1B6889C", Offset = "0x1B6489C", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000B34")]
		[Address(RVA = "0x1B688A4", Offset = "0x1B648A4", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6000B35")]
	[Address(RVA = "0x1B688AC", Offset = "0x1B648AC", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x6000B36")]
	[Address(RVA = "0x1B688B4", Offset = "0x1B648B4", Length = "0x20")]
	public Result? GetResultCode()
	{
		return (Result?)new Unity.IL2CPP.Metadata.__Il2CppInt32Enum?((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)ResultCode__BackingField);
	}
}
