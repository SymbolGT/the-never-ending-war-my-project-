using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using PlayEveryWare.Common;

namespace PlayEveryWare.EpicOnlineServices;

[Token(Token = "0x2000044")]
public class ProductionEnvironments
{
	[CompilerGenerated]
	[Token(Token = "0x40000C0")]
	[FieldOffset(Offset = "0x10")]
	private readonly SetOfNamed<Deployment> Deployments__BackingField;

	[CompilerGenerated]
	[Token(Token = "0x40000C1")]
	[FieldOffset(Offset = "0x18")]
	private readonly SetOfNamed<SandboxId> Sandboxes__BackingField;

	[Token(Token = "0x17000019")]
	public SetOfNamed<Deployment> Deployments
	{
		[CompilerGenerated]
		[Token(Token = "0x60000F7")]
		[Address(RVA = "0x1BDBE34", Offset = "0x1BD7E34", Length = "0x8")]
		get
		{
			return Deployments__BackingField;
		}
	}

	[Token(Token = "0x1700001A")]
	public SetOfNamed<SandboxId> Sandboxes
	{
		[CompilerGenerated]
		[Token(Token = "0x60000F8")]
		[Address(RVA = "0x1BDBE3C", Offset = "0x1BD7E3C", Length = "0x8")]
		get
		{
			return Sandboxes__BackingField;
		}
	}

	[Token(Token = "0x60000F9")]
	[Address(RVA = "0x1BDB154", Offset = "0x1BD7154", Length = "0x180")]
	public ProductionEnvironments()
	{
		// not recovered: Unmanaged memory load: [3CE1440]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CE1448]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CE1450]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CE1458]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [3CE1460]
		object defaultNamePattern = 0;
		// not recovered: Unmanaged memory load: [3CE1468]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [3CE1470]
		object obj6 = 0;
		// not recovered: Unmanaged memory load: [3CE1478]
		object obj7 = 0;
		object obj8 = null;
		// not recovered: Method not found @22FF0E8
		object obj9 = this + 16;
		obj9 = obj8;
		// not recovered: Method not found @1833880
		SetOfNamed<SandboxId> setOfNamed = new SetOfNamed<SandboxId>((string)defaultNamePattern);
		object obj10 = this + 24;
		obj10 = setOfNamed;
		// not recovered: Method not found @1833880
		base._002Ector();
		Func<SandboxId, bool> func = new Func<SandboxId, bool>(this, (IntPtr)obj7);
		object obj11 = obj10 + 48;
		obj11 = func;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x60000FA")]
	[Address(RVA = "0x1BD6754", Offset = "0x1BD2754", Length = "0x13C")]
	public unsafe bool TryGetFirstDefinedNamedDeployment(out Named<Deployment> deployment)
	{
		ref Named<Deployment> reference = ref *(Named<Deployment>*)null;
		// not recovered: Method not found @1833880
		bool flag = Deployments__BackingField == null;
		object obj = 0;
		object obj2 = default;
		object obj3 = default;
		NullReferenceException ex = default;
		NullReferenceException ex2;
		if (!flag)
		{
			List<System.__Canon>.Enumerator enumerator = ((List<System.__Canon>)(object)Deployments__BackingField).GetEnumerator();
			List<System.__Canon>.Enumerator enumerator2 = default;
			if (!enumerator2.MoveNext())
			{
				// not recovered: Method not found @277284C
				obj2 = 0;
				obj3 = 0;
				ex = (NullReferenceException)(&enumerator2);
				obj = 0;
				ex2 = (NullReferenceException)(&enumerator2);
				goto IL_00d1;
			}
			NullReferenceException ex3 = new NullReferenceException();
			obj2 = 0;
			obj3 = 0;
			ex = (NullReferenceException)(&enumerator2);
			obj = 0;
		}
		ex2 = new NullReferenceException();
		goto IL_0158;
		IL_0158:
		// not recovered: Method not found @186C100
		object obj4;
		OutOfMemoryException ex4;
		if ((nint)obj == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj2 = 1;
			obj4 = obj3;
		}
		else
		{
			bool flag2 = (nint)obj != 1;
			OutOfMemoryException ex5 = default;
			ex4 = ex5;
			if (flag2)
			{
				goto IL_0292;
			}
			// not recovered: Method not found @3AE3D70
			object obj5 = default;
			obj4 = obj5;
			// not recovered: Method not found @3AE3D80
			obj3 = obj5;
		}
		// not recovered: Method not found @277284C
		bool flag3 = obj4 == null;
		obj = 0;
		ex2 = ex;
		if (flag3)
		{
			goto IL_00d1;
		}
		OutOfMemoryException ex6 = new OutOfMemoryException();
		obj = 0;
		ex4 = ex6;
		goto IL_0292;
		IL_0292:
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		bool result = default;
		return result;
		IL_00d1:
		bool flag4 = obj2 == null;
		object obj6 = !flag4;
		if (obj6 == null)
		{
			bool flag5 = deployment == null;
			return !flag5;
		}
		goto IL_0158;
	}

	[Token(Token = "0x60000FB")]
	[Address(RVA = "0x1BDBE44", Offset = "0x1BD7E44", Length = "0x124")]
	private unsafe bool CanSandboxBeRemoved(SandboxId sandbox)
	{
		IntPtr intPtr;
		IntPtr intPtr2 = default;
		object obj;
		object obj2 = default;
		object obj3 = default;
		NullReferenceException ex = default;
		NullReferenceException ex2;
		SandboxId sandboxId = default;
		if (Deployments__BackingField != null)
		{
			List<System.__Canon>.Enumerator enumerator = ((List<System.__Canon>)(object)Deployments__BackingField).GetEnumerator();
			List<System.__Canon>.Enumerator enumerator2 = default;
			bool flag = enumerator2.MoveNext();
			bool flag2 = !flag;
			intPtr = intPtr2;
			if (flag2)
			{
				obj = (flag ? 1 : 0) ^ 1;
				// not recovered: Method not found @277284C
				obj2 = 0;
				obj3 = 0;
				ex = (NullReferenceException)(&enumerator2);
				sandboxId = (SandboxId)0;
				ex2 = (NullReferenceException)(&enumerator2);
				goto IL_00c9;
			}
			object obj4 = 0;
			NullReferenceException ex3 = new NullReferenceException();
			obj2 = 0;
			obj3 = 0;
			ex = (NullReferenceException)(&enumerator2);
			sandboxId = (SandboxId)0;
		}
		ex2 = new NullReferenceException();
		goto IL_014b;
		IL_014b:
		// not recovered: Method not found @186C100
		object obj5;
		OutOfMemoryException ex4;
		if (sandboxId == (SandboxId)(object)2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj2 = 1;
			obj5 = obj3;
		}
		else
		{
			bool flag3 = sandboxId != (SandboxId)(object)1;
			OutOfMemoryException ex5 = default;
			ex4 = ex5;
			if (flag3)
			{
				goto IL_02ae;
			}
			// not recovered: Method not found @3AE3D70
			object obj6 = default;
			obj5 = obj6;
			// not recovered: Method not found @3AE3D80
			obj3 = obj6;
		}
		// not recovered: Method not found @277284C
		bool flag4 = obj5 == null;
		object obj7 = !flag4;
		if (obj7 == null)
		{
			intPtr = intPtr2;
			sandboxId = (SandboxId)0;
			obj = 1;
			ex2 = ex;
			goto IL_00c9;
		}
		OutOfMemoryException ex6 = new OutOfMemoryException();
		sandboxId = (SandboxId)0;
		ex4 = ex6;
		goto IL_02ae;
		IL_02ae:
		// not recovered: Method not found @15D4A5C
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		bool result = default;
		return result;
		IL_00c9:
		bool flag5 = obj2 == null;
		object obj8 = !flag5;
		intPtr2 = intPtr;
		if (obj8 == null)
		{
			return (byte)(obj & 1) != 0;
		}
		goto IL_014b;
	}

	[Token(Token = "0x60000FC")]
	[Address(RVA = "0x1BDB778", Offset = "0x1BD7778", Length = "0xA0")]
	public unsafe bool AddDeployment(Deployment deployment)
	{
		if (Sandboxes__BackingField != null)
		{
			bool flag = Sandboxes__BackingField.Add(deployment.SandboxId);
			object obj = default;
			if (Deployments__BackingField != null)
			{
				return Deployments__BackingField.Add((Deployment)(&obj));
			}
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}
}
