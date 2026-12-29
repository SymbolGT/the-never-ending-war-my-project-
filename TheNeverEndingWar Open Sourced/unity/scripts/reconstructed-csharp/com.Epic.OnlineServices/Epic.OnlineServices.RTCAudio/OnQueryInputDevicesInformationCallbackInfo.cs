using System.Runtime.CompilerServices;
using Unity.IL2CPP.Metadata;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x200024A")]
public struct OnQueryInputDevicesInformationCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x40006E6")]
	[FieldOffset(Offset = "0x0")]
	private Result ResultCode__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x40006E7")]
	[FieldOffset(Offset = "0x8")]
	private object ClientData__BackingField;

	[Token(Token = "0x17000220")]
	public Result ResultCode
	{
		[CompilerGenerated]
		[Token(Token = "0x6000B1F")]
		[Address(RVA = "0x1B6832C", Offset = "0x1B6432C", Length = "0x8")]
		readonly get
		{
			return ResultCode__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000B20")]
		[Address(RVA = "0x1B68334", Offset = "0x1B64334", Length = "0x8")]
		set
		{
			ResultCode__BackingField = value;
		}
	}

	[Token(Token = "0x17000221")]
	public unsafe object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x6000B21")]
		[Address(RVA = "0x1B6833C", Offset = "0x1B6433C", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000B22")]
		[Address(RVA = "0x1B68344", Offset = "0x1B64344", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6000B23")]
	[Address(RVA = "0x1B6834C", Offset = "0x1B6434C", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x6000B24")]
	[Address(RVA = "0x1B68354", Offset = "0x1B64354", Length = "0x20")]
	public Result? GetResultCode()
	{
		return (Result?)new Unity.IL2CPP.Metadata.__Il2CppInt32Enum?((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)ResultCode__BackingField);
	}
}
