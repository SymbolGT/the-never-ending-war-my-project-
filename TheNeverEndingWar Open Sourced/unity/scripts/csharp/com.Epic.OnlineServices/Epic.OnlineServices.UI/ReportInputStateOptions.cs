using Cpp2ILInjected;

namespace Epic.OnlineServices.UI;

[Token(Token = "0x200009A")]
public struct ReportInputStateOptions
{
	[Token(Token = "0x17000078")]
	[field: Token(Token = "0x40002E2")]
	[field: FieldOffset(Offset = "0x0")]
	public InputStateButtonFlags ButtonDownFlags
	{
		[Token(Token = "0x60004E5")]
		[Address(RVA = "0x1B4D7AC", Offset = "0x1B497AC", Length = "0x8")]
		get;
		[Token(Token = "0x60004E6")]
		[Address(RVA = "0x1B4D7B4", Offset = "0x1B497B4", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000079")]
	[field: Token(Token = "0x40002E3")]
	[field: FieldOffset(Offset = "0x4")]
	public bool AcceptIsFaceButtonRight
	{
		[Token(Token = "0x60004E7")]
		[Address(RVA = "0x1B4D7BC", Offset = "0x1B497BC", Length = "0x8")]
		get;
		[Token(Token = "0x60004E8")]
		[Address(RVA = "0x1B4D7C4", Offset = "0x1B497C4", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700007A")]
	[field: Token(Token = "0x40002E4")]
	[field: FieldOffset(Offset = "0x5")]
	public bool MouseButtonDown
	{
		[Token(Token = "0x60004E9")]
		[Address(RVA = "0x1B4D7CC", Offset = "0x1B497CC", Length = "0x8")]
		get;
		[Token(Token = "0x60004EA")]
		[Address(RVA = "0x1B4D7D4", Offset = "0x1B497D4", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700007B")]
	[field: Token(Token = "0x40002E5")]
	[field: FieldOffset(Offset = "0x8")]
	public uint MousePosX
	{
		[Token(Token = "0x60004EB")]
		[Address(RVA = "0x1B4D7DC", Offset = "0x1B497DC", Length = "0x8")]
		get;
		[Token(Token = "0x60004EC")]
		[Address(RVA = "0x1B4D7E4", Offset = "0x1B497E4", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700007C")]
	[field: Token(Token = "0x40002E6")]
	[field: FieldOffset(Offset = "0xC")]
	public uint MousePosY
	{
		[Token(Token = "0x60004ED")]
		[Address(RVA = "0x1B4D7EC", Offset = "0x1B497EC", Length = "0x8")]
		get;
		[Token(Token = "0x60004EE")]
		[Address(RVA = "0x1B4D7F4", Offset = "0x1B497F4", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700007D")]
	[field: Token(Token = "0x40002E7")]
	[field: FieldOffset(Offset = "0x10")]
	public uint GamepadIndex
	{
		[Token(Token = "0x60004EF")]
		[Address(RVA = "0x1B4D7FC", Offset = "0x1B497FC", Length = "0x8")]
		get;
		[Token(Token = "0x60004F0")]
		[Address(RVA = "0x1B4D804", Offset = "0x1B49804", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700007E")]
	[field: Token(Token = "0x40002E8")]
	[field: FieldOffset(Offset = "0x14")]
	public float LeftStickX
	{
		[Token(Token = "0x60004F1")]
		[Address(RVA = "0x1B4D80C", Offset = "0x1B4980C", Length = "0x8")]
		get;
		[Token(Token = "0x60004F2")]
		[Address(RVA = "0x1B4D814", Offset = "0x1B49814", Length = "0x8")]
		set;
	}

	[Token(Token = "0x1700007F")]
	[field: Token(Token = "0x40002E9")]
	[field: FieldOffset(Offset = "0x18")]
	public float LeftStickY
	{
		[Token(Token = "0x60004F3")]
		[Address(RVA = "0x1B4D81C", Offset = "0x1B4981C", Length = "0x8")]
		get;
		[Token(Token = "0x60004F4")]
		[Address(RVA = "0x1B4D824", Offset = "0x1B49824", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000080")]
	[field: Token(Token = "0x40002EA")]
	[field: FieldOffset(Offset = "0x1C")]
	public float RightStickX
	{
		[Token(Token = "0x60004F5")]
		[Address(RVA = "0x1B4D82C", Offset = "0x1B4982C", Length = "0x8")]
		get;
		[Token(Token = "0x60004F6")]
		[Address(RVA = "0x1B4D834", Offset = "0x1B49834", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000081")]
	[field: Token(Token = "0x40002EB")]
	[field: FieldOffset(Offset = "0x20")]
	public float RightStickY
	{
		[Token(Token = "0x60004F7")]
		[Address(RVA = "0x1B4D83C", Offset = "0x1B4983C", Length = "0x8")]
		get;
		[Token(Token = "0x60004F8")]
		[Address(RVA = "0x1B4D844", Offset = "0x1B49844", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000082")]
	[field: Token(Token = "0x40002EC")]
	[field: FieldOffset(Offset = "0x24")]
	public float LeftTrigger
	{
		[Token(Token = "0x60004F9")]
		[Address(RVA = "0x1B4D84C", Offset = "0x1B4984C", Length = "0x8")]
		get;
		[Token(Token = "0x60004FA")]
		[Address(RVA = "0x1B4D854", Offset = "0x1B49854", Length = "0x8")]
		set;
	}

	[Token(Token = "0x17000083")]
	[field: Token(Token = "0x40002ED")]
	[field: FieldOffset(Offset = "0x28")]
	public float RightTrigger
	{
		[Token(Token = "0x60004FB")]
		[Address(RVA = "0x1B4D85C", Offset = "0x1B4985C", Length = "0x8")]
		get;
		[Token(Token = "0x60004FC")]
		[Address(RVA = "0x1B4D864", Offset = "0x1B49864", Length = "0x8")]
		set;
	}
}
