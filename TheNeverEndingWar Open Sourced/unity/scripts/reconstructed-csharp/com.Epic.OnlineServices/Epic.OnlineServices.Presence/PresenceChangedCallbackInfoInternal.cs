using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Presence;

[Token(Token = "0x2000331")]
internal struct PresenceChangedCallbackInfoInternal : ICallbackInfoInternal, IGettable<PresenceChangedCallbackInfo>
{
	[Token(Token = "0x400093A")]
	[FieldOffset(Offset = "0x0")]
	private IntPtr m_ClientData;

	[Token(Token = "0x400093B")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_LocalUserId;

	[Token(Token = "0x400093C")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_PresenceUserId;

	[Token(Token = "0x1700032B")]
	public IntPtr ClientDataPointer
	{
		[Token(Token = "0x6000ED2")]
		[Address(RVA = "0x1B78698", Offset = "0x1B74698", Length = "0x8")]
		get
		{
			return m_ClientData;
		}
	}

	[Token(Token = "0x6000ED3")]
	[Address(RVA = "0x1B786A0", Offset = "0x1B746A0", Length = "0xEC")]
	public unsafe void Get(out PresenceChangedCallbackInfo other)
	{
		other.LocalUserId__BackingField = null;
		other.PresenceUserId__BackingField = null;
		other.ClientData__BackingField = null;
		// not recovered: Unmanaged memory load: [3CDBC28]
		object obj = 0;
		Helper.Get(m_ClientData, out object to);
		other.ClientData__BackingField = to;
		// not recovered: Method not found @1833880
		// not recovered: Method not found @1EA0CC8
		object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 8));
		object obj3 = default;
		obj2 = obj3;
		// not recovered: Method not found @1833880
		// not recovered: Method not found @1EA0CC8
		object obj4 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 16));
		object obj5 = default;
		obj4 = obj5;
		// not recovered: Method not found @1833880
	}
}
