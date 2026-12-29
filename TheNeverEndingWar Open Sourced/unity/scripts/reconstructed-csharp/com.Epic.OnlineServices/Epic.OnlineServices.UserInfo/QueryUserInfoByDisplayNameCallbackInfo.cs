using System.Runtime.CompilerServices;
using Unity.IL2CPP.Metadata;

namespace Epic.OnlineServices.UserInfo;

[Token(Token = "0x2000046")]
public struct QueryUserInfoByDisplayNameCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x40001AD")]
	[FieldOffset(Offset = "0x0")]
	private Result ResultCode__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x40001AE")]
	[FieldOffset(Offset = "0x8")]
	private object ClientData__BackingField;

	[Token(Token = "0x1700002C")]
	public Result ResultCode
	{
		[CompilerGenerated]
		[Token(Token = "0x60003CB")]
		[Address(RVA = "0x1B49354", Offset = "0x1B45354", Length = "0x8")]
		readonly get
		{
			return ResultCode__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x60003CC")]
		[Address(RVA = "0x1B4935C", Offset = "0x1B4535C", Length = "0x8")]
		set
		{
			ResultCode__BackingField = value;
		}
	}

	[Token(Token = "0x1700002D")]
	public unsafe object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x60003CD")]
		[Address(RVA = "0x1B49364", Offset = "0x1B45364", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x60003CE")]
		[Address(RVA = "0x1B4936C", Offset = "0x1B4536C", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700002E")]
	[field: Token(Token = "0x40001AF")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe EpicAccountId LocalUserId
	{
		[Token(Token = "0x60003CF")]
		[Address(RVA = "0x1B49374", Offset = "0x1B45374", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60003D0")]
		[Address(RVA = "0x1B4937C", Offset = "0x1B4537C", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700002F")]
	[field: Token(Token = "0x40001B0")]
	[field: FieldOffset(Offset = "0x18")]
	public unsafe EpicAccountId TargetUserId
	{
		[Token(Token = "0x60003D1")]
		[Address(RVA = "0x1B49384", Offset = "0x1B45384", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60003D2")]
		[Address(RVA = "0x1B4938C", Offset = "0x1B4538C", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000030")]
	[field: Token(Token = "0x40001B1")]
	[field: FieldOffset(Offset = "0x20")]
	public unsafe Utf8String DisplayName
	{
		[Token(Token = "0x60003D3")]
		[Address(RVA = "0x1B49394", Offset = "0x1B45394", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60003D4")]
		[Address(RVA = "0x1B4939C", Offset = "0x1B4539C", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x60003D5")]
	[Address(RVA = "0x1B493A4", Offset = "0x1B453A4", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x60003D6")]
	[Address(RVA = "0x1B493AC", Offset = "0x1B453AC", Length = "0x20")]
	public Result? GetResultCode()
	{
		return (Result?)new Unity.IL2CPP.Metadata.__Il2CppInt32Enum?((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)ResultCode__BackingField);
	}
}
