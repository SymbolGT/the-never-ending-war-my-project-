using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.UI;

[Token(Token = "0x200009B")]
internal struct ReportInputStateOptionsInternal : ISettable<ReportInputStateOptions>, IDisposable
{
	[Token(Token = "0x40002EE")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40002EF")]
	[FieldOffset(Offset = "0x4")]
	private InputStateButtonFlags m_ButtonDownFlags;

	[Token(Token = "0x40002F0")]
	[FieldOffset(Offset = "0x8")]
	private int m_AcceptIsFaceButtonRight;

	[Token(Token = "0x40002F1")]
	[FieldOffset(Offset = "0xC")]
	private int m_MouseButtonDown;

	[Token(Token = "0x40002F2")]
	[FieldOffset(Offset = "0x10")]
	private uint m_MousePosX;

	[Token(Token = "0x40002F3")]
	[FieldOffset(Offset = "0x14")]
	private uint m_MousePosY;

	[Token(Token = "0x40002F4")]
	[FieldOffset(Offset = "0x18")]
	private uint m_GamepadIndex;

	[Token(Token = "0x40002F5")]
	[FieldOffset(Offset = "0x1C")]
	private float m_LeftStickX;

	[Token(Token = "0x40002F6")]
	[FieldOffset(Offset = "0x20")]
	private float m_LeftStickY;

	[Token(Token = "0x40002F7")]
	[FieldOffset(Offset = "0x24")]
	private float m_RightStickX;

	[Token(Token = "0x40002F8")]
	[FieldOffset(Offset = "0x28")]
	private float m_RightStickY;

	[Token(Token = "0x40002F9")]
	[FieldOffset(Offset = "0x2C")]
	private float m_LeftTrigger;

	[Token(Token = "0x40002FA")]
	[FieldOffset(Offset = "0x30")]
	private float m_RightTrigger;

	[Token(Token = "0x60004FD")]
	[Address(RVA = "0x1B4D86C", Offset = "0x1B4986C", Length = "0xD4")]
	public void Set(ref ReportInputStateOptions other)
	{
		m_ApiVersion = 2;
		m_ButtonDownFlags = other.ButtonDownFlags__BackingField;
		bool flag = !other.AcceptIsFaceButtonRight__BackingField;
		ref int to = ref System.Runtime.CompilerServices.Unsafe.As<ReportInputStateOptionsInternal, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
		bool flag2 = !flag;
		Helper.Set(flag2, ref to);
		Helper.Set(other.MouseButtonDown__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<ReportInputStateOptionsInternal, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 12)));
		m_MousePosX = other.MousePosX__BackingField;
		m_MousePosY = other.MousePosY__BackingField;
		m_GamepadIndex = other.GamepadIndex__BackingField;
		m_LeftStickX = other.LeftStickX__BackingField;
		m_LeftStickY = other.LeftStickY__BackingField;
		m_RightStickX = other.RightStickX__BackingField;
		m_RightStickY = other.RightStickY__BackingField;
		m_LeftTrigger = other.LeftTrigger__BackingField;
		m_RightTrigger = other.RightTrigger__BackingField;
	}

	[Token(Token = "0x60004FE")]
	[Address(RVA = "0x1B4D940", Offset = "0x1B49940", Length = "0x4")]
	public void Dispose()
	{
	}
}
