using System.Runtime.CompilerServices;
using Unity.IL2CPP.Metadata;

namespace Epic.OnlineServices.Friends;

[Token(Token = "0x200059A")]
public struct SendInviteCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x4000F1C")]
	[FieldOffset(Offset = "0x0")]
	private Result ResultCode__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x4000F1D")]
	[FieldOffset(Offset = "0x8")]
	private object ClientData__BackingField;

	[Token(Token = "0x1700058D")]
	public Result ResultCode
	{
		[CompilerGenerated]
		[Token(Token = "0x60017C4")]
		[Address(RVA = "0x1BA06E4", Offset = "0x1B9C6E4", Length = "0x8")]
		readonly get
		{
			return ResultCode__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x60017C5")]
		[Address(RVA = "0x1BA06EC", Offset = "0x1B9C6EC", Length = "0x8")]
		set
		{
			ResultCode__BackingField = value;
		}
	}

	[Token(Token = "0x1700058E")]
	public unsafe object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x60017C6")]
		[Address(RVA = "0x1BA06F4", Offset = "0x1B9C6F4", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x60017C7")]
		[Address(RVA = "0x1BA06FC", Offset = "0x1B9C6FC", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700058F")]
	[field: Token(Token = "0x4000F1E")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe EpicAccountId LocalUserId
	{
		[Token(Token = "0x60017C8")]
		[Address(RVA = "0x1BA0704", Offset = "0x1B9C704", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60017C9")]
		[Address(RVA = "0x1BA070C", Offset = "0x1B9C70C", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000590")]
	[field: Token(Token = "0x4000F1F")]
	[field: FieldOffset(Offset = "0x18")]
	public unsafe EpicAccountId TargetUserId
	{
		[Token(Token = "0x60017CA")]
		[Address(RVA = "0x1BA0714", Offset = "0x1B9C714", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60017CB")]
		[Address(RVA = "0x1BA071C", Offset = "0x1B9C71C", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x60017CC")]
	[Address(RVA = "0x1BA0724", Offset = "0x1B9C724", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x60017CD")]
	[Address(RVA = "0x1BA072C", Offset = "0x1B9C72C", Length = "0x20")]
	public Result? GetResultCode()
	{
		return (Result?)new Unity.IL2CPP.Metadata.__Il2CppInt32Enum?((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)ResultCode__BackingField);
	}
}
