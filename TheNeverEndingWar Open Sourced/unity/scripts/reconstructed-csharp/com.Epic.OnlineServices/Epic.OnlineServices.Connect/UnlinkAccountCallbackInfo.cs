using System.Runtime.CompilerServices;
using Unity.IL2CPP.Metadata;

namespace Epic.OnlineServices.Connect;

[Token(Token = "0x20006E6")]
public struct UnlinkAccountCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x400126D")]
	[FieldOffset(Offset = "0x0")]
	private Result ResultCode__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x400126E")]
	[FieldOffset(Offset = "0x8")]
	private object ClientData__BackingField;

	[Token(Token = "0x170006F9")]
	public Result ResultCode
	{
		[CompilerGenerated]
		[Token(Token = "0x6001CDA")]
		[Address(RVA = "0x1BB68C0", Offset = "0x1BB28C0", Length = "0x8")]
		readonly get
		{
			return ResultCode__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6001CDB")]
		[Address(RVA = "0x1BB68C8", Offset = "0x1BB28C8", Length = "0x8")]
		set
		{
			ResultCode__BackingField = value;
		}
	}

	[Token(Token = "0x170006FA")]
	public unsafe object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x6001CDC")]
		[Address(RVA = "0x1BB68D0", Offset = "0x1BB28D0", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6001CDD")]
		[Address(RVA = "0x1BB68D8", Offset = "0x1BB28D8", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x170006FB")]
	[field: Token(Token = "0x400126F")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe ProductUserId LocalUserId
	{
		[Token(Token = "0x6001CDE")]
		[Address(RVA = "0x1BB68E0", Offset = "0x1BB28E0", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001CDF")]
		[Address(RVA = "0x1BB68E8", Offset = "0x1BB28E8", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6001CE0")]
	[Address(RVA = "0x1BB68F0", Offset = "0x1BB28F0", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x6001CE1")]
	[Address(RVA = "0x1BB68F8", Offset = "0x1BB28F8", Length = "0x20")]
	public Result? GetResultCode()
	{
		return (Result?)new Unity.IL2CPP.Metadata.__Il2CppInt32Enum?((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)ResultCode__BackingField);
	}
}
