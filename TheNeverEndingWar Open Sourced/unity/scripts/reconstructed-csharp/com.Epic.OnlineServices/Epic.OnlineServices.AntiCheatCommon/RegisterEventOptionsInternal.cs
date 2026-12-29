using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.AntiCheatCommon;

[Token(Token = "0x2000746")]
internal struct RegisterEventOptionsInternal : ISettable<RegisterEventOptions>, IDisposable
{
	[Token(Token = "0x400140A")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x400140B")]
	[FieldOffset(Offset = "0x4")]
	private uint m_EventId;

	[Token(Token = "0x400140C")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_EventName;

	[Token(Token = "0x400140D")]
	[FieldOffset(Offset = "0x10")]
	private AntiCheatCommonEventType m_EventType;

	[Token(Token = "0x400140E")]
	[FieldOffset(Offset = "0x14")]
	private uint m_ParamDefsCount;

	[Token(Token = "0x400140F")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_ParamDefs;

	[Token(Token = "0x6001E68")]
	[Address(RVA = "0x1BB8A54", Offset = "0x1BB4A54", Length = "0xB8")]
	public void Set(ref RegisterEventOptions other)
	{
		Dispose();
		m_ApiVersion = 1;
		m_EventId = other.EventId__BackingField;
		Helper.Set(other.EventName__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<RegisterEventOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		ref IntPtr to = ref System.Runtime.CompilerServices.Unsafe.As<RegisterEventOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24));
		ref uint arrayLength = ref System.Runtime.CompilerServices.Unsafe.As<RegisterEventOptionsInternal, uint>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 20));
		m_EventType = other.EventType__BackingField;
		Helper.Set<RegisterEventParamDef, RegisterEventParamDefInternal>(other.ParamDefs__BackingField, ref to, out arrayLength, false);
	}

	[Token(Token = "0x6001E69")]
	[Address(RVA = "0x1BBB588", Offset = "0x1BB7588", Length = "0x64")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<RegisterEventOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<RegisterEventOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24)));
	}
}
