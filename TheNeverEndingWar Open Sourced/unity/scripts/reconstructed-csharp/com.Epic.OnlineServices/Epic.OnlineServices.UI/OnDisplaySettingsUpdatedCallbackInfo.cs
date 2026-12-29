using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.UI;

[Token(Token = "0x2000075")]
public struct OnDisplaySettingsUpdatedCallbackInfo : ICallbackInfo
{
	[CompilerGenerated]
	[Token(Token = "0x40002A4")]
	[FieldOffset(Offset = "0x0")]
	private object ClientData__BackingField;

	[Token(Token = "0x1700005A")]
	public object ClientData
	{
		[CompilerGenerated]
		[Token(Token = "0x6000463")]
		[Address(RVA = "0x1B4B1FC", Offset = "0x1B471FC", Length = "0x8")]
		readonly get
		{
			return ClientData__BackingField;
		}
		[CompilerGenerated]
		[Token(Token = "0x6000464")]
		[Address(RVA = "0x1B4B204", Offset = "0x1B47204", Length = "0x8")]
		set
		{
			ClientData__BackingField = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x1700005B")]
	[field: Token(Token = "0x40002A5")]
	[field: FieldOffset(Offset = "0x8")]
	public bool IsVisible
	{
		[Token(Token = "0x6000465")]
		[Address(RVA = "0x1B4B20C", Offset = "0x1B4720C", Length = "0x8")]
		get;
		[Token(Token = "0x6000466")]
		[Address(RVA = "0x1B4B214", Offset = "0x1B47214", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700005C")]
	[field: Token(Token = "0x40002A6")]
	[field: FieldOffset(Offset = "0x9")]
	public bool IsExclusiveInput
	{
		[Token(Token = "0x6000467")]
		[Address(RVA = "0x1B4B21C", Offset = "0x1B4721C", Length = "0x8")]
		get;
		[Token(Token = "0x6000468")]
		[Address(RVA = "0x1B4B224", Offset = "0x1B47224", Length = "0x8")]
		set;
	}

	[Token(Token = "0x6000469")]
	[Address(RVA = "0x1B4B22C", Offset = "0x1B4722C", Length = "0x8")]
	public object GetClientData()
	{
		return ClientData__BackingField;
	}

	[Token(Token = "0x600046A")]
	[Address(RVA = "0x1B4B234", Offset = "0x1B47234", Length = "0x8")]
	public Result? GetResultCode()
	{
		return (Result?)(object)0;
	}
}
