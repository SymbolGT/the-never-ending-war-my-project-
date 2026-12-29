using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.IntegratedPlatform;

[Token(Token = "0x2000564")]
public struct UserLoginStatusChangedCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x4000EA2")]
	[FieldOffset(Offset = "0x0")]
	private object ClientData__BackingField;

	[Token(Token = "0x17000553")]
	public object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x60016EF")]
		[Address(RVA = "0x1B9CB80", Offset = "0x1B98B80", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x60016F0")]
		[Address(RVA = "0x1B9CB88", Offset = "0x1B98B88", Length = "0x8")]
		set
		{
			ClientData__BackingField = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000554")]
	[field: Token(Token = "0x4000EA3")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String PlatformType
	{
		[Token(Token = "0x60016F1")]
		[Address(RVA = "0x1B9CB90", Offset = "0x1B98B90", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60016F2")]
		[Address(RVA = "0x1B9CB98", Offset = "0x1B98B98", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000555")]
	[field: Token(Token = "0x4000EA4")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe Utf8String LocalPlatformUserId
	{
		[Token(Token = "0x60016F3")]
		[Address(RVA = "0x1B9CBA0", Offset = "0x1B98BA0", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60016F4")]
		[Address(RVA = "0x1B9CBA8", Offset = "0x1B98BA8", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000556")]
	[field: Token(Token = "0x4000EA5")]
	[field: FieldOffset(Offset = "0x18")]
	public unsafe EpicAccountId AccountId
	{
		[Token(Token = "0x60016F5")]
		[Address(RVA = "0x1B9CBB0", Offset = "0x1B98BB0", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60016F6")]
		[Address(RVA = "0x1B9CBB8", Offset = "0x1B98BB8", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000557")]
	[field: Token(Token = "0x4000EA6")]
	[field: FieldOffset(Offset = "0x20")]
	public unsafe ProductUserId ProductUserId
	{
		[Token(Token = "0x60016F7")]
		[Address(RVA = "0x1B9CBC0", Offset = "0x1B98BC0", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x60016F8")]
		[Address(RVA = "0x1B9CBC8", Offset = "0x1B98BC8", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000558")]
	[field: Token(Token = "0x4000EA7")]
	[field: FieldOffset(Offset = "0x28")]
	public LoginStatus PreviousLoginStatus
	{
		[Token(Token = "0x60016F9")]
		[Address(RVA = "0x1B9CBD0", Offset = "0x1B98BD0", Length = "0x8")]
		get;
		[Token(Token = "0x60016FA")]
		[Address(RVA = "0x1B9CBD8", Offset = "0x1B98BD8", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000559")]
	[field: Token(Token = "0x4000EA8")]
	[field: FieldOffset(Offset = "0x2C")]
	public LoginStatus CurrentLoginStatus
	{
		[Token(Token = "0x60016FB")]
		[Address(RVA = "0x1B9CBE0", Offset = "0x1B98BE0", Length = "0x8")]
		get;
		[Token(Token = "0x60016FC")]
		[Address(RVA = "0x1B9CBE8", Offset = "0x1B98BE8", Length = "0x8")]
		set;
	}

	[Token(Token = "0x60016FD")]
	[Address(RVA = "0x1B9CBF0", Offset = "0x1B98BF0", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x60016FE")]
	[Address(RVA = "0x1B9CBF8", Offset = "0x1B98BF8", Length = "0x8")]
	public Result? GetResultCode()
	{
		return (Result?)(object)0;
	}
}
