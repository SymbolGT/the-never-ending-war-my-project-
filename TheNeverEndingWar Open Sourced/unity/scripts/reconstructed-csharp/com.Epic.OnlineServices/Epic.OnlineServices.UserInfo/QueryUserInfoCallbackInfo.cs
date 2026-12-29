using System.Runtime.CompilerServices;
using Unity.IL2CPP.Metadata;

namespace Epic.OnlineServices.UserInfo;

[Token(Token = "0x200004E")]
public struct QueryUserInfoCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x40001CF")]
	[FieldOffset(Offset = "0x0")]
	private Result ResultCode__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x40001D0")]
	[FieldOffset(Offset = "0x8")]
	private object ClientData__BackingField;

	[Token(Token = "0x1700003E")]
	public Result ResultCode
	{
		[CompilerGenerated]
		[Token(Token = "0x60003F7")]
		[Address(RVA = "0x1B498B0", Offset = "0x1B458B0", Length = "0x8")]
		readonly get
		{
			return ResultCode__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x60003F8")]
		[Address(RVA = "0x1B498B8", Offset = "0x1B458B8", Length = "0x8")]
		set
		{
			ResultCode__BackingField = value;
		}
	}

	[Token(Token = "0x1700003F")]
	public unsafe object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x60003F9")]
		[Address(RVA = "0x1B498C0", Offset = "0x1B458C0", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x60003FA")]
		[Address(RVA = "0x1B498C8", Offset = "0x1B458C8", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000040")]
	[field: Token(Token = "0x40001D1")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe EpicAccountId LocalUserId
	{
		[Token(Token = "0x60003FB")]
		[Address(RVA = "0x1B498D0", Offset = "0x1B458D0", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60003FC")]
		[Address(RVA = "0x1B498D8", Offset = "0x1B458D8", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000041")]
	[field: Token(Token = "0x40001D2")]
	[field: FieldOffset(Offset = "0x18")]
	public unsafe EpicAccountId TargetUserId
	{
		[Token(Token = "0x60003FD")]
		[Address(RVA = "0x1B498E0", Offset = "0x1B458E0", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60003FE")]
		[Address(RVA = "0x1B498E8", Offset = "0x1B458E8", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x60003FF")]
	[Address(RVA = "0x1B498F0", Offset = "0x1B458F0", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x6000400")]
	[Address(RVA = "0x1B498F8", Offset = "0x1B458F8", Length = "0x20")]
	public Result? GetResultCode()
	{
		return (Result?)new Unity.IL2CPP.Metadata.__Il2CppInt32Enum?((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)ResultCode__BackingField);
	}
}
