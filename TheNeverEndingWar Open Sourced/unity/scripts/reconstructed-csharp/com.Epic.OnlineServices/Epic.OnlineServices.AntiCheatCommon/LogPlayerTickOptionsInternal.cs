using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.AntiCheatCommon;

[Token(Token = "0x2000736")]
internal struct LogPlayerTickOptionsInternal : ISettable<LogPlayerTickOptions>, IDisposable
{
	[Token(Token = "0x40013C7")]
	[FieldOffset(Offset = "0x0")]
	private int m_ApiVersion;

	[Token(Token = "0x40013C8")]
	[FieldOffset(Offset = "0x8")]
	private IntPtr m_PlayerHandle;

	[Token(Token = "0x40013C9")]
	[FieldOffset(Offset = "0x10")]
	private IntPtr m_PlayerPosition;

	[Token(Token = "0x40013CA")]
	[FieldOffset(Offset = "0x18")]
	private IntPtr m_PlayerViewRotation;

	[Token(Token = "0x40013CB")]
	[FieldOffset(Offset = "0x20")]
	private int m_IsPlayerViewZoomed;

	[Token(Token = "0x40013CC")]
	[FieldOffset(Offset = "0x24")]
	private float m_PlayerHealth;

	[Token(Token = "0x40013CD")]
	[FieldOffset(Offset = "0x28")]
	private AntiCheatCommonPlayerMovementState m_PlayerMovementState;

	[Token(Token = "0x40013CE")]
	[FieldOffset(Offset = "0x30")]
	private IntPtr m_PlayerViewPosition;

	[Token(Token = "0x6001E16")]
	[Address(RVA = "0x1BB8254", Offset = "0x1BB4254", Length = "0x114")]
	public unsafe void Set(ref LogPlayerTickOptions other)
	{
		Dispose();
		m_ApiVersion = 3;
		m_PlayerHandle = other.PlayerHandle__BackingField;
		Vec3f? vec3f = other.PlayerPosition__BackingField;
		// not recovered: Unmanaged memory load: [other @ X1 (Epic.OnlineServices.AntiCheatCommon.LogPlayerTickOptions&)+10]
		Helper.Set<Vec3f, Vec3fInternal>(vec3f, ref *(IntPtr*)null);
		object obj = default;
		Helper.Set<Quat, QuatInternal>((Quat?)(object)(&obj), ref System.Runtime.CompilerServices.Unsafe.As<LogPlayerTickOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24)));
		Helper.Set(other.IsPlayerViewZoomed__BackingField, ref System.Runtime.CompilerServices.Unsafe.As<LogPlayerTickOptionsInternal, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32)));
		m_PlayerHealth = other.PlayerHealth__BackingField;
		m_PlayerMovementState = other.PlayerMovementState__BackingField;
		Vec3f? vec3f2 = other.PlayerViewPosition__BackingField;
		// not recovered: Unmanaged memory load: [other @ X1 (Epic.OnlineServices.AntiCheatCommon.LogPlayerTickOptions&)+40]
		Helper.Set<Vec3f, Vec3fInternal>(vec3f2, ref *(IntPtr*)null);
	}

	[Token(Token = "0x6001E17")]
	[Address(RVA = "0x1BBAE70", Offset = "0x1BB6E70", Length = "0x70")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<LogPlayerTickOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<LogPlayerTickOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 24)));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<LogPlayerTickOptionsInternal, IntPtr>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 48)));
	}
}
