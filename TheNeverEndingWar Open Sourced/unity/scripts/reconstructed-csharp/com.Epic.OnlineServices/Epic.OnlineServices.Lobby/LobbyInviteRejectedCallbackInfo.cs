using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Lobby;

[Token(Token = "0x200044B")]
public struct LobbyInviteRejectedCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x4000C9F")]
	[FieldOffset(Offset = "0x0")]
	private object ClientData__BackingField;

	[Token(Token = "0x1700046E")]
	public object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x600132B")]
		[Address(RVA = "0x1B8C818", Offset = "0x1B88818", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x600132C")]
		[Address(RVA = "0x1B8C820", Offset = "0x1B88820", Length = "0x8")]
		set
		{
			ClientData__BackingField = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700046F")]
	[field: Token(Token = "0x4000CA0")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe Utf8String InviteId
	{
		[Token(Token = "0x600132D")]
		[Address(RVA = "0x1B8C828", Offset = "0x1B88828", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x600132E")]
		[Address(RVA = "0x1B8C830", Offset = "0x1B88830", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000470")]
	[field: Token(Token = "0x4000CA1")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe ProductUserId LocalUserId
	{
		[Token(Token = "0x600132F")]
		[Address(RVA = "0x1B8C838", Offset = "0x1B88838", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001330")]
		[Address(RVA = "0x1B8C840", Offset = "0x1B88840", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000471")]
	[field: Token(Token = "0x4000CA2")]
	[field: FieldOffset(Offset = "0x18")]
	public unsafe ProductUserId TargetUserId
	{
		[Token(Token = "0x6001331")]
		[Address(RVA = "0x1B8C848", Offset = "0x1B88848", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001332")]
		[Address(RVA = "0x1B8C850", Offset = "0x1B88850", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000472")]
	[field: Token(Token = "0x4000CA3")]
	[field: FieldOffset(Offset = "0x20")]
	public unsafe Utf8String LobbyId
	{
		[Token(Token = "0x6001333")]
		[Address(RVA = "0x1B8C858", Offset = "0x1B88858", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6001334")]
		[Address(RVA = "0x1B8C860", Offset = "0x1B88860", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6001335")]
	[Address(RVA = "0x1B8C868", Offset = "0x1B88868", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x6001336")]
	[Address(RVA = "0x1B8C870", Offset = "0x1B88870", Length = "0x8")]
	public Result? GetResultCode()
	{
		return (Result?)(object)0;
	}
}
