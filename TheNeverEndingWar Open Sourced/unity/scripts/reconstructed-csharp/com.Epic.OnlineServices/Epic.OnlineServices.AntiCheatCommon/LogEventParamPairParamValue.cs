using System;
using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.AntiCheatCommon;

[Token(Token = "0x2000727")]
public struct LogEventParamPairParamValue
{
	[Token(Token = "0x4001369")]
	[FieldOffset(Offset = "0x0")]
	private IntPtr? m_ClientHandle;

	[Token(Token = "0x400136A")]
	[FieldOffset(Offset = "0x10")]
	private Utf8String m_String;

	[Token(Token = "0x400136B")]
	[FieldOffset(Offset = "0x18")]
	private uint? m_UInt32;

	[Token(Token = "0x400136C")]
	[FieldOffset(Offset = "0x20")]
	private int? m_Int32;

	[Token(Token = "0x400136D")]
	[FieldOffset(Offset = "0x28")]
	private ulong? m_UInt64;

	[Token(Token = "0x400136E")]
	[FieldOffset(Offset = "0x38")]
	private long? m_Int64;

	[Token(Token = "0x400136F")]
	[FieldOffset(Offset = "0x48")]
	private Vec3f? m_Vec3f;

	[Token(Token = "0x4001370")]
	[FieldOffset(Offset = "0x58")]
	private Quat? m_Quat;

	[Token(Token = "0x4001371")]
	[FieldOffset(Offset = "0x6C")]
	private float? m_Float;

	[Token(Token = "0x4001372")]
	[FieldOffset(Offset = "0x74")]
	private AntiCheatCommonEventParamType m_ParamValueType;

	[Token(Token = "0x1700072D")]
	public IntPtr? ClientHandle
	{
		[Token(Token = "0x6001D9F")]
		[Address(RVA = "0x1BBA278", Offset = "0x1BB6278", Length = "0x28")]
		get
		{
			if (m_ParamValueType == AntiCheatCommonEventParamType.ClientHandle)
			{
				return m_ClientHandle;
			}
			return (IntPtr?)(object)0;
		}
		[Token(Token = "0x6001DA0")]
		[Address(RVA = "0x1BBA2A0", Offset = "0x1BB62A0", Length = "0x10")]
		set
		{
			m_ClientHandle = value;
			m_ParamValueType = AntiCheatCommonEventParamType.ClientHandle;
		}
	}

	[Token(Token = "0x1700072E")]
	public unsafe Utf8String String
	{
		[Token(Token = "0x6001DA1")]
		[Address(RVA = "0x1BBA2B0", Offset = "0x1BB62B0", Length = "0x1C")]
		get
		{
			if (m_ParamValueType == AntiCheatCommonEventParamType.String)
			{
				return m_String;
			}
			return null;
		}
		[Token(Token = "0x6001DA2")]
		[Address(RVA = "0x1BBA2CC", Offset = "0x1BB62CC", Length = "0x24")]
		set
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			obj = value;
			// not recovered: Method not found @1833880
			_ = 2;
		}
	}

	[Token(Token = "0x1700072F")]
	public uint? UInt32
	{
		[Token(Token = "0x6001DA3")]
		[Address(RVA = "0x1BBA2F0", Offset = "0x1BB62F0", Length = "0x1C")]
		get
		{
			if (m_ParamValueType == AntiCheatCommonEventParamType.UInt32)
			{
				return m_UInt32;
			}
			return (uint?)(object)0;
		}
		[Token(Token = "0x6001DA4")]
		[Address(RVA = "0x1BBA30C", Offset = "0x1BB630C", Length = "0x10")]
		set
		{
			m_UInt32 = value;
			m_ParamValueType = AntiCheatCommonEventParamType.UInt32;
		}
	}

	[Token(Token = "0x17000730")]
	public int? Int32
	{
		[Token(Token = "0x6001DA5")]
		[Address(RVA = "0x1BBA31C", Offset = "0x1BB631C", Length = "0x1C")]
		get
		{
			if (m_ParamValueType == AntiCheatCommonEventParamType.Int32)
			{
				return m_Int32;
			}
			return (int?)(object)0;
		}
		[Token(Token = "0x6001DA6")]
		[Address(RVA = "0x1BBA338", Offset = "0x1BB6338", Length = "0x10")]
		set
		{
			m_Int32 = value;
			m_ParamValueType = AntiCheatCommonEventParamType.Int32;
		}
	}

	[Token(Token = "0x17000731")]
	public ulong? UInt64
	{
		[Token(Token = "0x6001DA7")]
		[Address(RVA = "0x1BBA348", Offset = "0x1BB6348", Length = "0x28")]
		get
		{
			if (m_ParamValueType == AntiCheatCommonEventParamType.UInt64)
			{
				return m_UInt64;
			}
			return (ulong?)(object)0;
		}
		[Token(Token = "0x6001DA8")]
		[Address(RVA = "0x1BBA370", Offset = "0x1BB6370", Length = "0x10")]
		set
		{
			m_UInt64 = value;
			m_ParamValueType = AntiCheatCommonEventParamType.UInt64;
		}
	}

	[Token(Token = "0x17000732")]
	public long? Int64
	{
		[Token(Token = "0x6001DA9")]
		[Address(RVA = "0x1BBA380", Offset = "0x1BB6380", Length = "0x28")]
		get
		{
			if (m_ParamValueType == AntiCheatCommonEventParamType.Int64)
			{
				return m_Int64;
			}
			return (long?)(object)0;
		}
		[Token(Token = "0x6001DAA")]
		[Address(RVA = "0x1BBA3A8", Offset = "0x1BB63A8", Length = "0x10")]
		set
		{
			m_Int64 = value;
			m_ParamValueType = AntiCheatCommonEventParamType.Int64;
		}
	}

	[Token(Token = "0x17000733")]
	public Vec3f? Vec3f
	{
		[Token(Token = "0x6001DAB")]
		[Address(RVA = "0x1BBA3B8", Offset = "0x1BB63B8", Length = "0x28")]
		get
		{
			if (m_ParamValueType == AntiCheatCommonEventParamType.Vector3f)
			{
				return m_Vec3f;
			}
			return (Vec3f?)(object)0;
		}
		[Token(Token = "0x6001DAC")]
		[Address(RVA = "0x1BBA3E0", Offset = "0x1BB63E0", Length = "0x10")]
		set
		{
			m_Vec3f = value;
			m_ParamValueType = AntiCheatCommonEventParamType.Vector3f;
		}
	}

	[Token(Token = "0x17000734")]
	public unsafe Quat? Quat
	{
		[Token(Token = "0x6001DAD")]
		[Address(RVA = "0x1BBA3F0", Offset = "0x1BB63F0", Length = "0x2C")]
		get
		{
			object obj;
			if (m_ParamValueType == AntiCheatCommonEventParamType.Quat)
			{
				obj = m_Quat;
				// not recovered: Unmanaged memory load: [this @ X0 (Epic.OnlineServices.AntiCheatCommon.LogEventParamPairParamValue)+68]
				_ = 0;
				return (Quat?)(object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
			}
			obj = 0;
			_ = 0;
			_ = 0;
			return (Quat?)(object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
		}
		[Token(Token = "0x6001DAE")]
		[Address(RVA = "0x1BBA41C", Offset = "0x1BB641C", Length = "0x1C")]
		set
		{
			m_ParamValueType = AntiCheatCommonEventParamType.Quat;
			// not recovered: Unmanaged memory load: [value @ X1 (System.Nullable`1<Epic.OnlineServices.AntiCheatCommon.Quat>)+10]
			_ = 0;
			m_Quat = value;
		}
	}

	[Token(Token = "0x17000735")]
	public float? Float
	{
		[Token(Token = "0x6001DAF")]
		[Address(RVA = "0x1BBA438", Offset = "0x1BB6438", Length = "0x1C")]
		get
		{
			if (m_ParamValueType == AntiCheatCommonEventParamType.Float)
			{
				return m_Float;
			}
			return (float?)(object)0;
		}
		[Token(Token = "0x6001DB0")]
		[Address(RVA = "0x1BBA454", Offset = "0x1BB6454", Length = "0x10")]
		set
		{
			m_Float = value;
			m_ParamValueType = AntiCheatCommonEventParamType.Float;
		}
	}

	[Token(Token = "0x17000736")]
	public AntiCheatCommonEventParamType ParamValueType
	{
		[Token(Token = "0x6001DB1")]
		[Address(RVA = "0x1BBA464", Offset = "0x1BB6464", Length = "0x8")]
		get
		{
			return m_ParamValueType;
		}
	}

	[Token(Token = "0x6001DB2")]
	[Address(RVA = "0x1BBA46C", Offset = "0x1BB646C", Length = "0x20")]
	public unsafe static implicit operator LogEventParamPairParamValue(IntPtr? value)
	{
		LogEventParamPairParamValue logEventParamPairParamValue = default;
		((LogEventParamPairParamValue*)(nint)logEventParamPairParamValue)->m_ClientHandle = value;
		_ = 4294967296L;
		System.Runtime.CompilerServices.Unsafe.Write(&((LogEventParamPairParamValue*)(nint)logEventParamPairParamValue)->m_String, null);
		((LogEventParamPairParamValue*)(nint)logEventParamPairParamValue)->m_Int32 = (int?)(object)0;
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		return value;
	}

	[Token(Token = "0x6001DB3")]
	[Address(RVA = "0x1BBA48C", Offset = "0x1BB648C", Length = "0x5C")]
	public unsafe static implicit operator LogEventParamPairParamValue(Utf8String value)
	{
		object obj2 = default;
		object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 16));
		// not recovered: Method not found @1833880
		// not recovered: Method not found @3AE3D60
		LogEventParamPairParamValue result = default;
		return result;
	}

	[Token(Token = "0x6001DB4")]
	[Address(RVA = "0x1BBA4E8", Offset = "0x1BB64E8", Length = "0xB4")]
	public unsafe static implicit operator LogEventParamPairParamValue(string value)
	{
		Utf8String utf8String = value;
		object obj2 = default;
		object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 16));
		// not recovered: Method not found @1833880
		// not recovered: Method not found @3AE3D60
		LogEventParamPairParamValue result = default;
		return result;
	}

	[Token(Token = "0x6001DB5")]
	[Address(RVA = "0x1BBA59C", Offset = "0x1BB659C", Length = "0x24")]
	public unsafe static implicit operator LogEventParamPairParamValue(uint? value)
	{
		LogEventParamPairParamValue logEventParamPairParamValue = default;
		((LogEventParamPairParamValue*)(nint)logEventParamPairParamValue)->m_ClientHandle = (IntPtr?)(object)0;
		_ = 0;
		System.Runtime.CompilerServices.Unsafe.Write(&((LogEventParamPairParamValue*)(nint)logEventParamPairParamValue)->m_String, null);
		((LogEventParamPairParamValue*)(nint)logEventParamPairParamValue)->m_UInt32 = value;
		_ = 12884901888L;
		((LogEventParamPairParamValue*)(nint)logEventParamPairParamValue)->m_Int32 = (int?)(object)0;
		_ = 0;
		_ = 0;
		_ = 0;
		_ = 0;
		return value;
	}

	[Token(Token = "0x6001DB6")]
	[Address(RVA = "0x1BBA5C0", Offset = "0x1BB65C0", Length = "0x2C")]
	public unsafe static implicit operator LogEventParamPairParamValue(int? value)
	{
		LogEventParamPairParamValue logEventParamPairParamValue = default;
		((LogEventParamPairParamValue*)(nint)logEventParamPairParamValue)->m_Int32 = value;
		((LogEventParamPairParamValue*)(nint)logEventParamPairParamValue)->m_ParamValueType = AntiCheatCommonEventParamType.Int32;
		((LogEventParamPairParamValue*)(nint)logEventParamPairParamValue)->m_ClientHandle = (IntPtr?)(object)0;
		System.Runtime.CompilerServices.Unsafe.Write(&((LogEventParamPairParamValue*)(nint)logEventParamPairParamValue)->m_String, null);
		((LogEventParamPairParamValue*)(nint)logEventParamPairParamValue)->m_UInt64 = (ulong?)(object)0;
		((LogEventParamPairParamValue*)(nint)logEventParamPairParamValue)->m_Int64 = (long?)(object)0;
		((LogEventParamPairParamValue*)(nint)logEventParamPairParamValue)->m_Vec3f = (Vec3f?)(object)0;
		((LogEventParamPairParamValue*)(nint)logEventParamPairParamValue)->m_Quat = (Quat?)(object)0;
		_ = 0;
		return value;
	}

	[Token(Token = "0x6001DB7")]
	[Address(RVA = "0x1BBA5EC", Offset = "0x1BB65EC", Length = "0x2C")]
	public unsafe static implicit operator LogEventParamPairParamValue(ulong? value)
	{
		LogEventParamPairParamValue logEventParamPairParamValue = default;
		((LogEventParamPairParamValue*)(nint)logEventParamPairParamValue)->m_Int32 = (int?)(object)0;
		((LogEventParamPairParamValue*)(nint)logEventParamPairParamValue)->m_UInt64 = value;
		((LogEventParamPairParamValue*)(nint)logEventParamPairParamValue)->m_ParamValueType = AntiCheatCommonEventParamType.UInt64;
		((LogEventParamPairParamValue*)(nint)logEventParamPairParamValue)->m_ClientHandle = (IntPtr?)(object)0;
		System.Runtime.CompilerServices.Unsafe.Write(&((LogEventParamPairParamValue*)(nint)logEventParamPairParamValue)->m_String, null);
		((LogEventParamPairParamValue*)(nint)logEventParamPairParamValue)->m_Int64 = (long?)(object)0;
		((LogEventParamPairParamValue*)(nint)logEventParamPairParamValue)->m_Vec3f = (Vec3f?)(object)0;
		((LogEventParamPairParamValue*)(nint)logEventParamPairParamValue)->m_Quat = (Quat?)(object)0;
		_ = 0;
		return value;
	}

	[Token(Token = "0x6001DB8")]
	[Address(RVA = "0x1BBA618", Offset = "0x1BB6618", Length = "0x2C")]
	public unsafe static implicit operator LogEventParamPairParamValue(long? value)
	{
		_ = 0;
		LogEventParamPairParamValue logEventParamPairParamValue = default;
		((LogEventParamPairParamValue*)(nint)logEventParamPairParamValue)->m_Int64 = value;
		((LogEventParamPairParamValue*)(nint)logEventParamPairParamValue)->m_ParamValueType = AntiCheatCommonEventParamType.Int64;
		System.Runtime.CompilerServices.Unsafe.Write(&((LogEventParamPairParamValue*)(nint)logEventParamPairParamValue)->m_String, null);
		((LogEventParamPairParamValue*)(nint)logEventParamPairParamValue)->m_Int32 = (int?)(object)0;
		((LogEventParamPairParamValue*)(nint)logEventParamPairParamValue)->m_ClientHandle = (IntPtr?)(object)0;
		((LogEventParamPairParamValue*)(nint)logEventParamPairParamValue)->m_Vec3f = (Vec3f?)(object)0;
		((LogEventParamPairParamValue*)(nint)logEventParamPairParamValue)->m_Quat = (Quat?)(object)0;
		_ = 0;
		return value;
	}

	[Token(Token = "0x6001DB9")]
	[Address(RVA = "0x1BBA644", Offset = "0x1BB6644", Length = "0x24")]
	public unsafe static implicit operator LogEventParamPairParamValue(Vec3f? value)
	{
		_ = 0;
		LogEventParamPairParamValue logEventParamPairParamValue = default;
		((LogEventParamPairParamValue*)(nint)logEventParamPairParamValue)->m_Vec3f = value;
		((LogEventParamPairParamValue*)(nint)logEventParamPairParamValue)->m_Quat = (Quat?)(object)0;
		_ = 0;
		_ = 0;
		_ = 30064771072L;
		((LogEventParamPairParamValue*)(nint)logEventParamPairParamValue)->m_ClientHandle = (IntPtr?)(object)0;
		System.Runtime.CompilerServices.Unsafe.Write(&((LogEventParamPairParamValue*)(nint)logEventParamPairParamValue)->m_String, null);
		((LogEventParamPairParamValue*)(nint)logEventParamPairParamValue)->m_Int32 = (int?)(object)0;
		_ = 0;
		return value;
	}

	[Token(Token = "0x6001DBA")]
	[Address(RVA = "0x1BBA668", Offset = "0x1BB6668", Length = "0x80")]
	public unsafe static implicit operator LogEventParamPairParamValue(Quat? value)
	{
		// not recovered: Method not found @3AE3D60
		LogEventParamPairParamValue logEventParamPairParamValue = default;
		((LogEventParamPairParamValue*)(nint)logEventParamPairParamValue)->m_ParamValueType = AntiCheatCommonEventParamType.Quat;
		// not recovered: Unmanaged memory load: [v7 @ SYSREG+28]
		nint num = 0;
		// not recovered: Unmanaged memory load: [v7 @ SYSREG+28]
		LogEventParamPairParamValue result = default;
		if (num == 0)
		{
			return result;
		}
		// not recovered: Method not found @3AE3E30
		LogEventParamPairParamValue result2 = default;
		return result2;
	}

	[Token(Token = "0x6001DBB")]
	[Address(RVA = "0x1BBA6E8", Offset = "0x1BB66E8", Length = "0x24")]
	public unsafe static implicit operator LogEventParamPairParamValue(float? value)
	{
		LogEventParamPairParamValue logEventParamPairParamValue = default;
		((LogEventParamPairParamValue*)(nint)logEventParamPairParamValue)->m_Float = value;
		((LogEventParamPairParamValue*)(nint)logEventParamPairParamValue)->m_ParamValueType = AntiCheatCommonEventParamType.Float;
		_ = 0;
		((LogEventParamPairParamValue*)(nint)logEventParamPairParamValue)->m_ClientHandle = (IntPtr?)(object)0;
		System.Runtime.CompilerServices.Unsafe.Write(&((LogEventParamPairParamValue*)(nint)logEventParamPairParamValue)->m_String, null);
		((LogEventParamPairParamValue*)(nint)logEventParamPairParamValue)->m_Int32 = (int?)(object)0;
		_ = 0;
		_ = 0;
		_ = 0;
		return value;
	}
}
