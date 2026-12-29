using System.Runtime.CompilerServices;
using Unity.IL2CPP.Metadata;

namespace Epic.OnlineServices.RTCAudio;

[Token(Token = "0x200025E")]
public struct OnSetOutputDeviceSettingsCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x40006FE")]
	[FieldOffset(Offset = "0x0")]
	private Result ResultCode__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x40006FF")]
	[FieldOffset(Offset = "0x8")]
	private object ClientData__BackingField;

	[Token(Token = "0x17000232")]
	public Result ResultCode
	{
		[CompilerGenerated]
		[Token(Token = "0x6000B6B")]
		[Address(RVA = "0x1B69944", Offset = "0x1B65944", Length = "0x8")]
		readonly get
		{
			return ResultCode__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000B6C")]
		[Address(RVA = "0x1B6994C", Offset = "0x1B6594C", Length = "0x8")]
		set
		{
			ResultCode__BackingField = value;
		}
	}

	[Token(Token = "0x17000233")]
	public unsafe object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x6000B6D")]
		[Address(RVA = "0x1B69954", Offset = "0x1B65954", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000B6E")]
		[Address(RVA = "0x1B6995C", Offset = "0x1B6595C", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000234")]
	[field: Token(Token = "0x4000700")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe Utf8String RealDeviceId
	{
		[Token(Token = "0x6000B6F")]
		[Address(RVA = "0x1B69964", Offset = "0x1B65964", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000B70")]
		[Address(RVA = "0x1B6996C", Offset = "0x1B6596C", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6000B71")]
	[Address(RVA = "0x1B69974", Offset = "0x1B65974", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x6000B72")]
	[Address(RVA = "0x1B6997C", Offset = "0x1B6597C", Length = "0x20")]
	public Result? GetResultCode()
	{
		return (Result?)new Unity.IL2CPP.Metadata.__Il2CppInt32Enum?((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)ResultCode__BackingField);
	}
}
