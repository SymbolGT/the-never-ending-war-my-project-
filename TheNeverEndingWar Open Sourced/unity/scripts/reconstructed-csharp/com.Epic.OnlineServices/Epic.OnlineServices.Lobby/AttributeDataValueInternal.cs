using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Lobby;

[StructLayout((LayoutKind)2)]
[Token(Token = "0x20003EF")]
internal struct AttributeDataValueInternal : IGettable<AttributeDataValue, AttributeType>, ISettable<AttributeDataValue>, IDisposable
{
	[System.Runtime.InteropServices.FieldOffset(0)]
	[Token(Token = "0x4000B2C")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
	private long m_AsInt64;

	[System.Runtime.InteropServices.FieldOffset(0)]
	[Token(Token = "0x4000B2D")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
	private double m_AsDouble;

	[System.Runtime.InteropServices.FieldOffset(0)]
	[Token(Token = "0x4000B2E")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
	private int m_AsBool;

	[System.Runtime.InteropServices.FieldOffset(0)]
	[Token(Token = "0x4000B2F")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
	private IntPtr m_AsUtf8;

	[Token(Token = "0x6001180")]
	[Address(RVA = "0x1B84264", Offset = "0x1B80264", Length = "0x184")]
	public unsafe void Get(out AttributeDataValue other, AttributeType enumValue, int? arrayLength)
	{
		other.m_AsInt64 = (long?)(object)0;
		other.m_AsDouble = (double?)(object)0;
		other.m_AsBool = (bool?)(object)0;
		other.m_ValueType = AttributeType.Boolean;
		switch (enumValue)
		{
		case AttributeType.Int64:
		{
			Helper.Get(m_AsInt64, out long? to3);
			other.m_AsInt64 = to3;
			break;
		}
		case AttributeType.String:
		{
			Helper.Get((IntPtr)(nint)m_AsInt64, out Utf8String to2);
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 40));
			obj = to2;
			// not recovered: Method not found @1833880
			break;
		}
		case AttributeType.Boolean:
		{
			Helper.Get((int)m_AsInt64, out bool? to);
			other.m_AsBool = to;
			break;
		}
		case AttributeType.Double:
		{
			// not recovered: Method not found @1E9FBF0
			double? asDouble = default;
			other.m_AsDouble = asDouble;
			break;
		}
		default:
			return;
		}
		other.m_ValueType = enumValue;
	}

	[Token(Token = "0x6001181")]
	[Address(RVA = "0x1B84778", Offset = "0x1B80778", Length = "0x170")]
	public unsafe void Set(ref AttributeDataValue other)
	{
		Dispose();
		bool? asBool;
		AttributeType valueType;
		Utf8String asUtf;
		if (other.m_ValueType <= AttributeType.Int64)
		{
			if (other.m_ValueType == AttributeType.Boolean)
			{
				asBool = other.m_AsBool;
				goto IL_01e8;
			}
			if (other.m_ValueType != AttributeType.Int64)
			{
				return;
			}
			long? asInt = other.m_AsInt64;
			// not recovered: Unmanaged memory load: [other @ X1 (Epic.OnlineServices.Lobby.AttributeDataValue&)+8]
			Helper.Set<long>(asInt, ref *(long*)null);
			valueType = other.m_ValueType;
			if (other.m_ValueType != AttributeType.Double)
			{
				goto IL_01b5;
			}
			double? asDouble = other.m_AsDouble;
			// not recovered: Unmanaged memory load: [other @ X1 (Epic.OnlineServices.Lobby.AttributeDataValue&)+18]
			object obj = 0;
		}
		else
		{
			if (other.m_ValueType != AttributeType.Double)
			{
				if (other.m_ValueType == AttributeType.String)
				{
					asUtf = other.m_AsUtf8;
					goto IL_01dd;
				}
				return;
			}
			double? asDouble = other.m_AsDouble;
			// not recovered: Unmanaged memory load: [other @ X1 (Epic.OnlineServices.Lobby.AttributeDataValue&)+18]
			object obj = 0;
		}
		// not recovered: Method not found @1EB1934
		valueType = other.m_ValueType;
		goto IL_01b5;
		IL_01b5:
		bool flag = valueType == AttributeType.Boolean;
		object obj2 = !flag;
		if (obj2 == null)
		{
			asBool = other.m_AsBool;
			goto IL_01e8;
		}
		goto IL_0204;
		IL_01e8:
		Helper.Set(asBool, ref System.Runtime.CompilerServices.Unsafe.As<AttributeDataValueInternal, int>(ref this));
		valueType = other.m_ValueType;
		goto IL_0204;
		IL_01dd:
		Helper.Set(asUtf, ref System.Runtime.CompilerServices.Unsafe.As<AttributeDataValueInternal, IntPtr>(ref this));
		return;
		IL_0204:
		if (valueType == AttributeType.String)
		{
			asUtf = other.m_AsUtf8;
			goto IL_01dd;
		}
	}

	[Token(Token = "0x6001182")]
	[Address(RVA = "0x1B848E8", Offset = "0x1B808E8", Length = "0x58")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<AttributeDataValueInternal, IntPtr>(ref this));
	}
}
