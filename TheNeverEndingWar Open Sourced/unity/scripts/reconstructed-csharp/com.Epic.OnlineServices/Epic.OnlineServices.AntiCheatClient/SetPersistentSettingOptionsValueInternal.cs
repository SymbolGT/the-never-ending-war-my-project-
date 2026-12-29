using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.AntiCheatClient;

[StructLayout((LayoutKind)2)]
[Token(Token = "0x2000793")]
internal struct SetPersistentSettingOptionsValueInternal : ISettable<SetPersistentSettingOptionsValue>, IDisposable
{
	[System.Runtime.InteropServices.FieldOffset(0)]
	[Token(Token = "0x40014C6")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
	private int m_AsBool;

	[System.Runtime.InteropServices.FieldOffset(0)]
	[Token(Token = "0x40014C7")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
	private long m_AsInt64;

	[System.Runtime.InteropServices.FieldOffset(0)]
	[Token(Token = "0x40014C8")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
	private IntPtr m_AsUtf8;

	[Token(Token = "0x6001F60")]
	[Address(RVA = "0x1BBF784", Offset = "0x1BBB784", Length = "0x120")]
	public unsafe void Set(ref SetPersistentSettingOptionsValue other)
	{
		Dispose();
		AttributeType valueType;
		if (other.m_ValueType != AttributeType.String)
		{
			long? asInt;
			ref long to;
			if (other.m_ValueType != AttributeType.Int64)
			{
				bool flag = other.m_ValueType == AttributeType.Boolean;
				object obj = !flag;
				if (obj != null)
				{
					return;
				}
				Helper.Set(other.m_AsBool, ref System.Runtime.CompilerServices.Unsafe.As<SetPersistentSettingOptionsValueInternal, int>(ref this));
				valueType = other.m_ValueType;
				if (other.m_ValueType != AttributeType.Int64)
				{
					goto IL_0155;
				}
				asInt = other.m_AsInt64;
				// not recovered: Unmanaged memory load: [other @ X1 (Epic.OnlineServices.AntiCheatClient.SetPersistentSettingOptionsValue&)+10]
				to = ref *(long*)null;
			}
			else
			{
				// not recovered: Unmanaged memory load: [other @ X1 (Epic.OnlineServices.AntiCheatClient.SetPersistentSettingOptionsValue&)+10]
				to = ref *(long*)null;
				asInt = other.m_AsInt64;
			}
			Helper.Set<long>(asInt, ref to);
			valueType = other.m_ValueType;
			goto IL_0155;
		}
		Utf8String asUtf = other.m_AsUtf8;
		goto IL_0122;
		IL_0122:
		Helper.Set(asUtf, ref System.Runtime.CompilerServices.Unsafe.As<SetPersistentSettingOptionsValueInternal, IntPtr>(ref this));
		return;
		IL_0155:
		if (valueType == AttributeType.String)
		{
			asUtf = other.m_AsUtf8;
			goto IL_0122;
		}
	}

	[Token(Token = "0x6001F61")]
	[Address(RVA = "0x1BBF8A4", Offset = "0x1BBB8A4", Length = "0x58")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<SetPersistentSettingOptionsValueInternal, IntPtr>(ref this));
	}
}
