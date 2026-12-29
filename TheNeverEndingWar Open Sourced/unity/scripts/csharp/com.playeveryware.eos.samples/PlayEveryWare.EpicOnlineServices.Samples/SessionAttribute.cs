using Cpp2ILInjected;
using Epic.OnlineServices;
using Epic.OnlineServices.Sessions;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x200003B")]
public class SessionAttribute
{
	[Token(Token = "0x400010A")]
	[FieldOffset(Offset = "0x10")]
	public AttributeType ValueType;

	[Token(Token = "0x400010B")]
	[FieldOffset(Offset = "0x18")]
	public string Key;

	[Token(Token = "0x400010C")]
	[FieldOffset(Offset = "0x20")]
	public long? AsInt64;

	[Token(Token = "0x400010D")]
	[FieldOffset(Offset = "0x30")]
	public double? AsDouble;

	[Token(Token = "0x400010E")]
	[FieldOffset(Offset = "0x40")]
	public bool? AsBool;

	[Token(Token = "0x400010F")]
	[FieldOffset(Offset = "0x48")]
	public string AsString;

	[Token(Token = "0x4000110")]
	[FieldOffset(Offset = "0x50")]
	public SessionAttributeAdvertisementType Advertisement;

	[Token(Token = "0x17000008")]
	public AttributeData AsAttribute
	{
		[Token(Token = "0x6000194")]
		[Address(RVA = "0x1C107D8", Offset = "0x1C0C7D8", Length = "0x194")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x6000195")]
	[Address(RVA = "0x1C1096C", Offset = "0x1C0C96C", Length = "0x174")]
	public override bool Equals(object other)
	{
		return false;
	}

	[Token(Token = "0x6000196")]
	[Address(RVA = "0x1C10AE0", Offset = "0x1C0CAE0", Length = "0x14")]
	public override int GetHashCode()
	{
		return 0;
	}

	[Token(Token = "0x6000197")]
	[Address(RVA = "0x1C10AF4", Offset = "0x1C0CAF4", Length = "0x80")]
	public SessionAttribute()
	{
	}
}
