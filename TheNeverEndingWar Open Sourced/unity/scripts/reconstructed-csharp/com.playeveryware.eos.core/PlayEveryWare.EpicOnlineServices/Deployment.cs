using System;
using System.Runtime.CompilerServices;
using Newtonsoft.Json;
using PlayEveryWare.EpicOnlineServices.Utility;

namespace PlayEveryWare.EpicOnlineServices;

[Token(Token = "0x200002C")]
public struct Deployment : IEquatable<Deployment>
{
	[Token(Token = "0x4000062")]
	[FieldOffset(Offset = "0x0")]
	public SandboxId SandboxId;

	[Token(Token = "0x4000063")]
	[FieldOffset(Offset = "0x8")]
	public Guid DeploymentId;

	[JsonIgnore]
	[Token(Token = "0x17000016")]
	public readonly bool IsComplete
	{
		[Token(Token = "0x600009B")]
		[Address(RVA = "0x1BD7CD8", Offset = "0x1BD3CD8", Length = "0x60")]
		get
		{
			// not recovered: Unmanaged memory load: [3CE1080]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v12 @ X8_v3+98]
			object obj3 = 0;
			Guid guid = default;
			if (guid.Equals((Guid)obj3))
			{
				return false;
			}
			SandboxId sandboxId = default;
			return sandboxId.IsValid();
		}
	}

	[Token(Token = "0x600009C")]
	[Address(RVA = "0x1BD7D38", Offset = "0x1BD3D38", Length = "0x4C")]
	public unsafe bool Equals(Deployment other)
	{
		if ((string)SandboxId == (string)other.SandboxId)
		{
			Guid guid = (Guid)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			return ((Guid*)guid)->Equals(other.DeploymentId);
		}
		return false;
	}

	[Token(Token = "0x600009D")]
	[Address(RVA = "0x1BD7D90", Offset = "0x1BD3D90", Length = "0x88")]
	public unsafe override bool Equals(object obj)
	{
		if (obj != null)
		{
			// not recovered: Unmanaged memory load: [3CE1188]
			object obj2 = 0;
			if (obj == obj2)
			{
				object obj3 = default;
				return Equals((Deployment)(&obj3));
			}
		}
		return false;
	}

	[Token(Token = "0x600009E")]
	[Address(RVA = "0x1BD7E18", Offset = "0x1BD3E18", Length = "0x130")]
	public unsafe override int GetHashCode()
	{
		// not recovered: Unmanaged memory load: [3CD4F58]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CE10B0]
		object obj2 = 0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		// not recovered: Method not found @1833988
		object[] array = default;
		if (array != null)
		{
			object obj3 = default;
			bool flag = obj3 == null;
			object obj5 = default;
			object obj4 = (object)(&obj5);
			IndexOutOfRangeException ex = default;
			object obj6;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v87 @ X8_v14 (Il2CppClass<System.Object[]>)+40]
				obj4 = 0;
				// not recovered: Method not found @1833984
				bool flag2 = ex == null;
				// not recovered: Unmanaged memory load: [v87 @ X8_v14 (Il2CppClass<System.Object[]>)+40]
				obj6 = 0;
				if (flag2)
				{
					goto IL_01e9;
				}
			}
			if (array.Length != 0)
			{
				object obj7 = array + 32;
				obj7 = obj3;
				// not recovered: Method not found @1833880
				// not recovered: Unmanaged memory load: [3CE1080]
				object obj8 = 0;
				// not recovered: Method not found @1833988
				object obj9 = default;
				bool flag3 = obj9 == null;
				object obj10 = default;
				obj4 = (object)(&obj10);
				if (!flag3)
				{
					nint num2 = (nint)array;
					// not recovered: Unmanaged memory load: [v152 @ X8_v13 (Il2CppClass<System.Object[]>)+40]
					obj4 = 0;
					// not recovered: Method not found @1833984
					bool flag4 = ex == null;
					// not recovered: Unmanaged memory load: [v152 @ X8_v13 (Il2CppClass<System.Object[]>)+40]
					obj6 = 0;
					if (flag4)
					{
						goto IL_01e9;
					}
				}
				object obj11 = array.Length & 0xFFFFFFFEL;
				if (obj11 != null)
				{
					object obj12 = array + 40;
					obj12 = obj9;
					// not recovered: Method not found @1833880
					return HashUtility.Combine(array);
				}
			}
			ex = new IndexOutOfRangeException();
			obj6 = obj4;
			goto IL_01e9;
		}
		goto IL_0201;
		IL_01e9:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex2 = new ArgumentNullException();
		goto IL_0201;
		IL_0201:
		NullReferenceException ex3 = new NullReferenceException();
		return (int)ex3;
	}

	[Token(Token = "0x600009F")]
	[Address(RVA = "0x1BD7FB4", Offset = "0x1BD3FB4", Length = "0xC0")]
	public unsafe override string ToString()
	{
		// not recovered: Unmanaged memory load: [3CD75F8]
		object obj = 0;
		Guid guid = (Guid)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
		string text = ((Guid*)guid)->ToString((string)obj);
		if (text != null)
		{
			// not recovered: Unmanaged memory load: [3CE10B0]
			object obj2 = 0;
			// not recovered: Unmanaged memory load: [3CE1198]
			object format = 0;
			string arg = text.ToLower();
			// not recovered: Method not found @1833988
			object arg2 = default;
			return string.Format((string)format, arg, arg2);
		}
		return (string)(object)new NullReferenceException();
	}
}
