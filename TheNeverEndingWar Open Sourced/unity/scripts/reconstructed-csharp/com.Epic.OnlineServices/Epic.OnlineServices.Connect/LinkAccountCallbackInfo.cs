using System.Runtime.CompilerServices;
using Unity.IL2CPP.Metadata;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x20006A5")]
public struct LinkAccountCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x400120E")]
	[FieldOffset(Offset = "0x0")]
	private Result ResultCode__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x400120F")]
	[FieldOffset(Offset = "0x8")]
	private object ClientData__BackingField;

	[Token(Token = "0x170006C0")]
	public Result ResultCode
	{
		[CompilerGenerated]
		[Token(Token = "0x6001BE6")]
		[Address(RVA = "0x1BB1DDC", Offset = "0x1BADDDC", Length = "0x8")]
		readonly get
		{
			return ResultCode__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6001BE7")]
		[Address(RVA = "0x1BB1DE4", Offset = "0x1BADDE4", Length = "0x8")]
		set
		{
			ResultCode__BackingField = value;
		}
	}

	[Token(Token = "0x170006C1")]
	public unsafe object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x6001BE8")]
		[Address(RVA = "0x1BB1DEC", Offset = "0x1BADDEC", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6001BE9")]
		[Address(RVA = "0x1BB1DF4", Offset = "0x1BADDF4", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170006C2")]
	[field: Token(Token = "0x4001210")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe ProductUserId LocalUserId
	{
		[Token(Token = "0x6001BEA")]
		[Address(RVA = "0x1BB1DFC", Offset = "0x1BADDFC", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001BEB")]
		[Address(RVA = "0x1BB1E04", Offset = "0x1BADE04", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6001BEC")]
	[Address(RVA = "0x1BB1E0C", Offset = "0x1BADE0C", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x6001BED")]
	[Address(RVA = "0x1BB1E14", Offset = "0x1BADE14", Length = "0x20")]
	public Result? GetResultCode()
	{
		return (Result?)new Unity.IL2CPP.Metadata.__Il2CppInt32Enum?((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)ResultCode__BackingField);
	}
}
