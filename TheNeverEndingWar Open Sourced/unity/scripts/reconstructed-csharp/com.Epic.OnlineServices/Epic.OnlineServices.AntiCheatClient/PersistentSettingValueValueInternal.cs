using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.AntiCheatClient;

[StructLayout((LayoutKind)2)]
[Token(Token = "0x2000783")]
internal struct PersistentSettingValueValueInternal : IGettable<PersistentSettingValueValue, AttributeType>
{
	[System.Runtime.InteropServices.FieldOffset(0)]
	[Token(Token = "0x400148E")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
	private int m_AsBool;

	[System.Runtime.InteropServices.FieldOffset(0)]
	[Token(Token = "0x400148F")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
	private long m_AsInt64;

	[System.Runtime.InteropServices.FieldOffset(0)]
	[Token(Token = "0x4001490")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
	private IntPtr m_AsUtf8;

	[Token(Token = "0x6001F20")]
	[Address(RVA = "0x1BBEF1C", Offset = "0x1BBAF1C", Length = "0x12C")]
	public unsafe void Get(out PersistentSettingValueValue other, AttributeType enumValue, int? arrayLength)
	{
		bool flag = enumValue == AttributeType.String;
		other.m_ValueType = AttributeType.Boolean;
		other.m_AsBool = (bool?)(object)0;
		_ = 0;
		if (!flag)
		{
			if (enumValue != AttributeType.Int64)
			{
				bool flag2 = enumValue == AttributeType.Boolean;
				object obj = !flag2;
				if (obj != null)
				{
					return;
				}
				Helper.Get(m_AsBool, out bool? to);
				other.m_AsBool = to;
			}
			else
			{
				Helper.Get((long)m_AsBool, out long? to2);
				other.m_AsInt64 = to2;
			}
		}
		else
		{
			Helper.Get((IntPtr)m_AsBool, out Utf8String to3);
			object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref other, 24));
			obj2 = to3;
			// not recovered: Method not found @1833880
		}
		other.m_ValueType = enumValue;
	}
}
