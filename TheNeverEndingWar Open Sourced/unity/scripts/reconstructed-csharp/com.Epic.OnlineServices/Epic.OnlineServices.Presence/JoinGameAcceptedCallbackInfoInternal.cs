using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Presence;

[Token(Token = "0x2000326")]
internal struct JoinGameAcceptedCallbackInfoInternal : ICallbackInfoInternal, IGettable<JoinGameAcceptedCallbackInfo>
{
	[Token(Token = "0x400092F")]
	[FieldOffset(Offset = "0x0")]
	private IntPtr m_ClientData;

	[Token(Token = "0x4000930")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_JoinInfo;

	[Token(Token = "0x4000931")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x4000932")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_TargetUserId;

	[Token(Token = "0x4000933")]
	[FieldOffset(Offset = "0x20")]
	private ulong m_UiEventId;

	[Token(Token = "0x17000324")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6000EAA")]
		[Address(RVA = "0x1B777A4", Offset = "0x1B737A4", Length = "0x8")]
		get
		{
			return m_ClientData;
		}
	}

	[Token(Token = "0x6000EAB")]
	[Address(RVA = "0x1B777AC", Offset = "0x1B737AC", Length = "0x11C")]
	public unsafe void Get(out JoinGameAcceptedCallbackInfo other)
	{
		other.UiEventId__BackingField = 0uL;
		other.ClientData__BackingField = null;
		other.LocalUserId__BackingField = null;
		// not recovered: Unmanaged memory load: [3CDBC28]
		object obj = 0;
		Helper.Get(m_ClientData, out object to);
		other.ClientData__BackingField = to;
		// not recovered: Method not found @1833880
		Helper.Get(m_JoinInfo, out Utf8String to2);
		object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 8));
		obj2 = to2;
		// not recovered: Method not found @1833880
		// not recovered: Method not found @1EA0CC8
		object obj3 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 16));
		object obj4 = default;
		obj3 = obj4;
		// not recovered: Method not found @1833880
		// not recovered: Method not found @1EA0CC8
		object obj5 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 24));
		object obj6 = default;
		obj5 = obj6;
		// not recovered: Method not found @1833880
		_ = m_UiEventId;
	}
}
