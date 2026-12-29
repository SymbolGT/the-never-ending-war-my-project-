using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Metrics;

[Token(Token = "0x20003C4")]
internal struct BeginPlayerSessionOptionsInternal : ISettable<BeginPlayerSessionOptions>, IDisposable
{
	[Token(Token = "0x4000ABD")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x4000ABE")]
	[FieldOffset(Offset = "0x4")]
	private MetricsAccountIdType m_AccountIdType;

	[Token(Token = "0x4000ABF")]
	[FieldOffset(Offset = "0x8")]
	private BeginPlayerSessionOptionsAccountIdInternal m_AccountId;

	[Token(Token = "0x4000AC0")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_DisplayName;

	[Token(Token = "0x4000AC1")]
	[FieldOffset(Offset = "0x18")]
	private UserControllerType m_ControllerType;

	[Token(Token = "0x4000AC2")]
	[FieldOffset(Offset = "0x20")]
	private IntPtr m_ServerIp;

	[Token(Token = "0x4000AC3")]
	[FieldOffset(Offset = "0x28")]
	private IntPtr m_GameSessionId;

	[Token(Token = "0x600111C")]
	[Address(RVA = "0x1B82E40", Offset = "0x1B7EE40", Length = "0xF4")]
	public unsafe void Set(ref BeginPlayerSessionOptions other)
	{
		Dispose();
		m_ApiVersion = 1;
		object obj = default;
		BeginPlayerSessionOptionsAccountId? beginPlayerSessionOptionsAccountId = (BeginPlayerSessionOptionsAccountId)(&obj);
		object obj2 = default;
		Helper.Set((BeginPlayerSessionOptionsAccountId?)(object)(&obj2), ref System.Runtime.CompilerServices.Unsafe.As<BeginPlayerSessionOptionsInternal, BeginPlayerSessionOptionsAccountIdInternal>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		ref IntPtr to = ref System.Runtime.CompilerServices.Unsafe.As<BeginPlayerSessionOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
		// not recovered: Unmanaged memory load: [other @ X1 (Epic.OnlineServices.Metrics.BeginPlayerSessionOptions&)+10]
		m_AccountIdType = MetricsAccountIdType.Epic;
		Helper.Set(other.DisplayName__BackingField, ref to);
		ref IntPtr to2 = ref System.Runtime.CompilerServices.Unsafe.As<BeginPlayerSessionOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32));
		m_ControllerType = other.ControllerType__BackingField;
		Helper.Set(other.ServerIp__BackingField, ref to2);
		Helper.Set(other.GameSessionId__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<BeginPlayerSessionOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 40)));
	}

	[Token(Token = "0x600111D")]
	[Address(RVA = "0x1B82F34", Offset = "0x1B7EF34", Length = "0x7C")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<BeginPlayerSessionOptionsInternal, BeginPlayerSessionOptionsAccountIdInternal>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<BeginPlayerSessionOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<BeginPlayerSessionOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<BeginPlayerSessionOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 40)));
	}
}
