using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Presence;

[Token(Token = "0x2000330")]
public struct PresenceChangedCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x4000937")]
	[FieldOffset(Offset = "0x0")]
	private object ClientData__BackingField;

	[Token(Token = "0x17000328")]
	public object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x6000ECA")]
		[Address(RVA = "0x1B78658", Offset = "0x1B74658", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000ECB")]
		[Address(RVA = "0x1B78660", Offset = "0x1B74660", Length = "0x8")]
		set
		{
			ClientData__BackingField = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000329")]
	[field: Token(Token = "0x4000938")]
	[field: FieldOffset(Offset = "0x8")]
	public unsafe EpicAccountId LocalUserId
	{
		[Token(Token = "0x6000ECC")]
		[Address(RVA = "0x1B78668", Offset = "0x1B74668", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000ECD")]
		[Address(RVA = "0x1B78670", Offset = "0x1B74670", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700032A")]
	[field: Token(Token = "0x4000939")]
	[field: FieldOffset(Offset = "0x10")]
	public unsafe EpicAccountId PresenceUserId
	{
		[Token(Token = "0x6000ECE")]
		[Address(RVA = "0x1B78678", Offset = "0x1B74678", Length = "0x8")]
		get;
		[CompilerGenerated]
		[Token(Token = "0x6000ECF")]
		[Address(RVA = "0x1B78680", Offset = "0x1B74680", Length = "0x8")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6000ED0")]
	[Address(RVA = "0x1B78688", Offset = "0x1B74688", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x6000ED1")]
	[Address(RVA = "0x1B78690", Offset = "0x1B74690", Length = "0x8")]
	public Result? GetResultCode()
	{
		return (Result?)(object)0;
	}
}
