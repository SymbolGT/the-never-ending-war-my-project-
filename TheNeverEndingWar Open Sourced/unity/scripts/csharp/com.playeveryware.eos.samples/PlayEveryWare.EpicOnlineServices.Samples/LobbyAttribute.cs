using Cpp2ILInjected;
using Epic.OnlineServices;
using Epic.OnlineServices.Lobby;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x2000023")]
public class LobbyAttribute
{
	[Token(Token = "0x40000A9")]
	[FieldOffset(Offset = "0x10")]
	public LobbyAttributeVisibility Visibility;

	[Token(Token = "0x40000AA")]
	[FieldOffset(Offset = "0x14")]
	public AttributeType ValueType;

	[Token(Token = "0x40000AB")]
	[FieldOffset(Offset = "0x18")]
	public string Key;

	[Token(Token = "0x40000AC")]
	[FieldOffset(Offset = "0x20")]
	public long? AsInt64;

	[Token(Token = "0x40000AD")]
	[FieldOffset(Offset = "0x30")]
	public double? AsDouble;

	[Token(Token = "0x40000AE")]
	[FieldOffset(Offset = "0x40")]
	public bool? AsBool;

	[Token(Token = "0x40000AF")]
	[FieldOffset(Offset = "0x48")]
	public string AsString;

	[Token(Token = "0x17000003")]
	public AttributeData AsAttribute
	{
		[Token(Token = "0x60000E9")]
		[Address(RVA = "0x1C00848", Offset = "0x1BFC848", Length = "0x16C")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x60000EA")]
	[Address(RVA = "0x1C009B4", Offset = "0x1BFC9B4", Length = "0x174")]
	public override bool Equals(object other)
	{
		return false;
	}

	[Token(Token = "0x60000EB")]
	[Address(RVA = "0x1C00B28", Offset = "0x1BFCB28", Length = "0x14")]
	public override int GetHashCode()
	{
		return 0;
	}

	[Token(Token = "0x60000EC")]
	[Address(RVA = "0x1C00234", Offset = "0x1BFC234", Length = "0x214")]
	public void InitFromAttribute(Attribute? attributeParam)
	{
	}

	[Token(Token = "0x60000ED")]
	[Address(RVA = "0x1BF4F84", Offset = "0x1BF0F84", Length = "0x80")]
	public LobbyAttribute()
	{
	}
}
