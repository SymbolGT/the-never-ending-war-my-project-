using System.Runtime.CompilerServices;
using Unity.IL2CPP.Metadata;

namespace Epic.OnlineServices.Ecom;

[Token(Token = "0x2000614")]
public struct RedeemEntitlementsCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x40010CA")]
	[FieldOffset(Offset = "0x0")]
	private Result ResultCode__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x40010CB")]
	[FieldOffset(Offset = "0x8")]
	private object ClientData__BackingField;

	[Token(Token = "0x17000635")]
	public Result ResultCode
	{
		[CompilerGenerated]
		[Token(Token = "0x60019CE")]
		[Address(RVA = "0x1BA82F0", Offset = "0x1BA42F0", Length = "0x8")]
		readonly get
		{
			return ResultCode__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x60019CF")]
		[Address(RVA = "0x1BA82F8", Offset = "0x1BA42F8", Length = "0x8")]
		set
		{
			ResultCode__BackingField = value;
		}
	}

	[Token(Token = "0x17000636")]
	public unsafe object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x60019D0")]
		[Address(RVA = "0x1BA8300", Offset = "0x1BA4300", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x60019D1")]
		[Address(RVA = "0x1BA8308", Offset = "0x1BA4308", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000637")]
	[field: Token(Token = "0x40010CC")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe EpicAccountId LocalUserId
	{
		[Token(Token = "0x60019D2")]
		[Address(RVA = "0x1BA8310", Offset = "0x1BA4310", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60019D3")]
		[Address(RVA = "0x1BA8318", Offset = "0x1BA4318", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000638")]
	[field: Token(Token = "0x40010CD")]
	[field: FieldOffset(Offset = "0x18")]
	public uint RedeemedEntitlementIdsCount
	{
		[Token(Token = "0x60019D4")]
		[Address(RVA = "0x1BA8320", Offset = "0x1BA4320", Length = "0x8")]
		get;
		[Token(Token = "0x60019D5")]
		[Address(RVA = "0x1BA8328", Offset = "0x1BA4328", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000639")]
	[field: Token(Token = "0x40010CE")]
	[field: FieldOffset(Offset = "0x1C")]
	public uint PreviouslyRedeemedEntitlementIdsCount
	{
		[Token(Token = "0x60019D6")]
		[Address(RVA = "0x1BA8330", Offset = "0x1BA4330", Length = "0x8")]
		get;
		[Token(Token = "0x60019D7")]
		[Address(RVA = "0x1BA8338", Offset = "0x1BA4338", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700063A")]
	[field: Token(Token = "0x40010CF")]
	[field: FieldOffset(Offset = "0x20")]
	public uint InvalidEntitlementIdsCount
	{
		[Token(Token = "0x60019D8")]
		[Address(RVA = "0x1BA8340", Offset = "0x1BA4340", Length = "0x8")]
		get;
		[Token(Token = "0x60019D9")]
		[Address(RVA = "0x1BA8348", Offset = "0x1BA4348", Length = "0x8")]
		set;
	}

	[Token(Token = "0x60019DA")]
	[Address(RVA = "0x1BA8350", Offset = "0x1BA4350", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x60019DB")]
	[Address(RVA = "0x1BA8358", Offset = "0x1BA4358", Length = "0x20")]
	public Result? GetResultCode()
	{
		return (Result?)new Unity.IL2CPP.Metadata.__Il2CppInt32Enum?((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)ResultCode__BackingField);
	}
}
