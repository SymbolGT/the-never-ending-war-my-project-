using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.AntiCheatCommon;

[StructLayout((LayoutKind)2)]
[Token(Token = "0x2000728")]
internal struct LogEventParamPairParamValueInternal : ISettable<LogEventParamPairParamValue>, IDisposable
{
	[System.Runtime.InteropServices.FieldOffset(0)]
	[Token(Token = "0x4001373")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
	private IntPtr m_ClientHandle;

	[System.Runtime.InteropServices.FieldOffset(0)]
	[Token(Token = "0x4001374")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
	private IntPtr m_String;

	[System.Runtime.InteropServices.FieldOffset(0)]
	[Token(Token = "0x4001375")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
	private uint m_UInt32;

	[System.Runtime.InteropServices.FieldOffset(0)]
	[Token(Token = "0x4001376")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
	private int m_Int32;

	[System.Runtime.InteropServices.FieldOffset(0)]
	[Token(Token = "0x4001377")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
	private ulong m_UInt64;

	[System.Runtime.InteropServices.FieldOffset(0)]
	[Token(Token = "0x4001378")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
	private long m_Int64;

	[System.Runtime.InteropServices.FieldOffset(0)]
	[Token(Token = "0x4001379")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
	private Vec3fInternal m_Vec3f;

	[System.Runtime.InteropServices.FieldOffset(0)]
	[Token(Token = "0x400137A")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
	private QuatInternal m_Quat;

	[System.Runtime.InteropServices.FieldOffset(0)]
	[Token(Token = "0x400137B")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
	private float m_Float;

	[Token(Token = "0x6001DBC")]
	[Address(RVA = "0x1BBA70C", Offset = "0x1BB670C", Length = "0x2CC")]
	public unsafe void Set(ref LogEventParamPairParamValue other)
	{
		Dispose();
		AntiCheatCommonEventParamType paramValueType = other.m_ParamValueType;
		object obj;
		object obj2;
		if (other.m_ParamValueType <= AntiCheatCommonEventParamType.String)
		{
			Utf8String utf8String;
			if (other.m_ParamValueType != AntiCheatCommonEventParamType.ClientHandle)
			{
				bool flag = paramValueType != AntiCheatCommonEventParamType.String;
				obj = 1;
				obj2 = 0;
				if (flag)
				{
					goto IL_0400;
				}
				utf8String = other.m_String;
			}
			else
			{
				IntPtr? clientHandle = other.m_ClientHandle;
				// not recovered: Unmanaged memory load: [other @ X1 (Epic.OnlineServices.AntiCheatCommon.LogEventParamPairParamValue&)+8]
				Helper.Set(clientHandle, ref *(IntPtr*)null);
				paramValueType = other.m_ParamValueType;
				if (other.m_ParamValueType != AntiCheatCommonEventParamType.String)
				{
					goto IL_0458;
				}
				utf8String = other.m_String;
			}
			Helper.Set(utf8String, ref System.Runtime.CompilerServices.Unsafe.As<LogEventParamPairParamValueInternal, IntPtr>(ref this));
			paramValueType = other.m_ParamValueType;
			goto IL_0458;
		}
		int? @int;
		if (other.m_ParamValueType != AntiCheatCommonEventParamType.UInt32)
		{
			bool flag2 = other.m_ParamValueType != AntiCheatCommonEventParamType.Int32;
			obj = 1;
			obj2 = 0;
			if (flag2)
			{
				goto IL_0400;
			}
			@int = other.m_Int32;
			goto IL_043c;
		}
		uint? uInt = other.m_UInt32;
		goto IL_017d;
		IL_017d:
		Helper.Set<uint>(uInt, ref System.Runtime.CompilerServices.Unsafe.As<LogEventParamPairParamValueInternal, uint>(ref this));
		paramValueType = other.m_ParamValueType;
		if (other.m_ParamValueType == AntiCheatCommonEventParamType.Int32)
		{
			goto IL_01b9;
		}
		goto IL_0475;
		IL_0475:
		obj = 0;
		obj2 = 1;
		goto IL_0400;
		IL_043c:
		Helper.Set<int>(@int, ref System.Runtime.CompilerServices.Unsafe.As<LogEventParamPairParamValueInternal, int>(ref this));
		paramValueType = other.m_ParamValueType;
		goto IL_0475;
		IL_0400:
		if (paramValueType == AntiCheatCommonEventParamType.UInt64)
		{
			if (obj != null)
			{
			}
			ulong? uInt2 = other.m_UInt64;
			// not recovered: Unmanaged memory load: [other @ X1 (Epic.OnlineServices.AntiCheatCommon.LogEventParamPairParamValue&)+30]
			Helper.Set<ulong>(uInt2, ref *(ulong*)null);
			paramValueType = other.m_ParamValueType;
			obj2 = 1;
		}
		if (paramValueType == AntiCheatCommonEventParamType.Int64)
		{
			bool flag3 = obj2 == null;
			object obj3 = !flag3;
			if (obj3 == null)
			{
			}
			long? int2 = other.m_Int64;
			// not recovered: Unmanaged memory load: [other @ X1 (Epic.OnlineServices.AntiCheatCommon.LogEventParamPairParamValue&)+40]
			Helper.Set<long>(int2, ref *(long*)null);
			paramValueType = other.m_ParamValueType;
			obj2 = 1;
		}
		if (paramValueType == AntiCheatCommonEventParamType.Vector3f)
		{
			bool flag4 = obj2 == null;
			object obj4 = !flag4;
			if (obj4 == null)
			{
			}
			Vec3f? vec3f = other.m_Vec3f;
			// not recovered: Unmanaged memory load: [other @ X1 (Epic.OnlineServices.AntiCheatCommon.LogEventParamPairParamValue&)+50]
			Helper.Set(vec3f, ref *(Vec3fInternal*)null);
			paramValueType = other.m_ParamValueType;
			obj2 = 1;
		}
		float? num;
		switch (paramValueType)
		{
		case AntiCheatCommonEventParamType.Quat:
		{
			bool flag6 = obj2 == null;
			object obj6 = !flag6;
			if (obj6 == null)
			{
			}
			object obj7 = default;
			Helper.Set((Quat?)(object)(&obj7), ref System.Runtime.CompilerServices.Unsafe.As<LogEventParamPairParamValueInternal, QuatInternal>(ref this));
			if (other.m_ParamValueType == AntiCheatCommonEventParamType.Float)
			{
				num = other.m_Float;
				goto IL_03bb;
			}
			break;
		}
		case AntiCheatCommonEventParamType.Float:
			{
				bool flag5 = obj2 == null;
				object obj5 = !flag5;
				num = other.m_Float;
				if (obj5 == null)
				{
					num = other.m_Float;
				}
				goto IL_03bb;
			}
			IL_03bb:
			Helper.Set<float>(num, ref System.Runtime.CompilerServices.Unsafe.As<LogEventParamPairParamValueInternal, float>(ref this));
			break;
		}
		return;
		IL_01b9:
		@int = other.m_Int32;
		goto IL_043c;
		IL_0458:
		if (paramValueType == AntiCheatCommonEventParamType.Int32)
		{
			goto IL_01b9;
		}
		if (paramValueType == AntiCheatCommonEventParamType.UInt32)
		{
			uInt = other.m_UInt32;
			goto IL_017d;
		}
		goto IL_0475;
	}

	[Token(Token = "0x6001DBD")]
	[Address(RVA = "0x1BBA9D8", Offset = "0x1BB69D8", Length = "0x70")]
	public void Dispose()
	{
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<LogEventParamPairParamValueInternal, IntPtr>(ref this));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<LogEventParamPairParamValueInternal, Vec3fInternal>(ref this));
		Helper.Dispose(ref System.Runtime.CompilerServices.Unsafe.As<LogEventParamPairParamValueInternal, QuatInternal>(ref this));
	}
}
