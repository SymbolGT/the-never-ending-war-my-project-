using System;
using UnityEngine;

[Token(Token = "0x2000134")]
public static class Startup
{
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	[Token(Token = "0x600088A")]
	[Address(RVA = "0x1B074D0", Offset = "0x1B034D0", Length = "0x3D8")]
	private static void First()
	{
		// not recovered: Unmanaged memory load: [3CD4898]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CDB528]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CDB530]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CDB538]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [3CDB540]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [3CDB548]
		object obj6 = 0;
		// not recovered: Unmanaged memory load: [3CDB550]
		object obj7 = 0;
		// not recovered: Unmanaged memory load: [3CDB558]
		object obj8 = 0;
		// not recovered: Unmanaged memory load: [3CDB560]
		object obj9 = 0;
		// not recovered: Unmanaged memory load: [3CDB568]
		object obj10 = 0;
		Action _ = new Action(null, (IntPtr)obj2);
		_0024JUHIrO(_);
		Action _2 = new Action(null, (IntPtr)obj3);
		_0024JUHIrO(_2);
		Action _3 = new Action(null, (IntPtr)obj4);
		_0024JUHIrO(_3);
		Action _4 = new Action(null, (IntPtr)obj5);
		_0024JUHIrO(_4);
		Action _5 = new Action(null, (IntPtr)obj6);
		_0024JUHIrO(_5);
		Action _6 = new Action(null, (IntPtr)obj7);
		_0024JUHIrO(_6);
		Action _7 = new Action(null, (IntPtr)obj8);
		_0024JUHIrO(_7);
		Action _8 = new Action(null, (IntPtr)obj9);
		_0024JUHIrO(_8);
		Action _9 = new Action(null, (IntPtr)obj10);
		_0024JUHIrO(_9);
		object obj11 = default;
		Action _10 = new Action(null, (IntPtr)obj11);
		// not recovered: Unmanaged memory load: [3CDB5A0]
		obj11 = 0;
		_0024JUHIrO(_10);
		object obj12 = default;
		Action _11 = new Action(null, (IntPtr)obj12);
		// not recovered: Unmanaged memory load: [3CDB588]
		obj12 = 0;
		_0024JUHIrO(_11);
		object obj13 = default;
		Action _12 = new Action(null, (IntPtr)obj13);
		// not recovered: Unmanaged memory load: [3CDB590]
		obj13 = 0;
		_0024JUHIrO(_12);
		object obj14 = default;
		Action _13 = new Action(null, (IntPtr)obj14);
		// not recovered: Unmanaged memory load: [3CDB580]
		obj14 = 0;
		_0024JUHIrO(_13);
		object obj15 = default;
		Action _14 = new Action(null, (IntPtr)obj15);
		// not recovered: Unmanaged memory load: [3CDB570]
		obj15 = 0;
		_0024JUHIrO(_14);
		object obj16 = default;
		Action _15 = new Action(null, (IntPtr)obj16);
		// not recovered: Unmanaged memory load: [3CDB598]
		obj16 = 0;
		_0024JUHIrO(_15);
		object obj17 = default;
		Action _16 = new Action(null, (IntPtr)obj17);
		// not recovered: Unmanaged memory load: [3CDB578]
		obj17 = 0;
		_0024JUHIrO(_16);
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
	[Token(Token = "0x600088B")]
	[Address(RVA = "0x1B07968", Offset = "0x1B03968", Length = "0xB0")]
	private static void Last()
	{
		// not recovered: Unmanaged memory load: [3CD4898]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CDB5A8]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CDB5B0]
		object obj3 = 0;
		Action _ = new Action(null, (IntPtr)obj2);
		_0024JUHIrO(_);
		Action _2 = new Action(null, (IntPtr)obj3);
		_0024JUHIrO(_2);
	}

	[Token(Token = "0x600088C")]
	[Address(RVA = "0x1B078A8", Offset = "0x1B038A8", Length = "0xC0")]
	private static void _0024JUHIrO(Action _1)
	{
		if (_1 != null)
		{
			// not recovered: Indirect call: _1.invoke_impl (System.IntPtr) (should have been resolved before IL gen)
			return;
		}
		NullReferenceException ex = new NullReferenceException();
		nint num = default;
		bool flag = num != 1;
		NullReferenceException ex2 = ex;
		if (!flag)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Unmanaged memory load: [3CD4FE8]
			object obj = 0;
			object obj3 = default;
			object obj2 = obj3;
			// not recovered: Method not found @1834088
			object obj5 = default;
			object obj4 = obj5 & 1;
			if (obj4 != null)
			{
				// not recovered: Method not found @3AE3D80
				// not recovered: Method not found @18338E0
				Debug.LogException((Exception)obj3);
				return;
			}
			// not recovered: Method not found @3AE3E10
			object obj6 = obj3;
			num = 61776440;
			// not recovered: Method not found @3AE3E20
			// not recovered: Method not found @3AE3D80
			NullReferenceException ex3 = default;
			ex2 = ex3;
		}
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
	}
}
