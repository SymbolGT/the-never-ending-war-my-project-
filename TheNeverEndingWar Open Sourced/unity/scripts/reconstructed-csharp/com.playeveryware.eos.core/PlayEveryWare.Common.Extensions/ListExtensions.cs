using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;

namespace PlayEveryWare.Common.Extensions;

[Token(Token = "0x2000009")]
public static class ListExtensions
{
	[Token(Token = "0x200000A")]
	private static class ThreadSafeRandom
	{
		[Token(Token = "0x4000011")]
		private static readonly ThreadLocal<Random> threadLocalRandom;

		[Token(Token = "0x17000002")]
		public static Random Instance
		{
			[Token(Token = "0x6000020")]
			[Address(RVA = "0x1BD310C", Offset = "0x1BCF10C", Length = "0x78")]
			get
			{
				// not recovered: Unmanaged memory load: [3CE0E20]
				object obj = 0;
				object obj2 = obj;
				// not recovered: Unmanaged memory load: [v43 @ X0_v3+98]
				object obj3 = 0;
				if (obj3 != null)
				{
					// not recovered: Unmanaged memory load: [3CE0E28]
					object obj4 = 0;
					// not recovered: Method not found @23B6298
					Random result = default;
					return result;
				}
				return (Random)(object)new NullReferenceException();
			}
		}

		[Token(Token = "0x6000021")]
		[Address(RVA = "0x1BD3184", Offset = "0x1BCF184", Length = "0x118")]
		static ThreadSafeRandom()
		{
			// not recovered: Unmanaged memory load: [3CE0E30]
			object obj = 0;
			// not recovered: Unmanaged memory load: [3CE0E38]
			object obj2 = 0;
			// not recovered: Unmanaged memory load: [3CE0E50]
			object obj3 = 0;
			object obj4 = obj;
			// not recovered: Unmanaged memory load: [3CE0E48]
			object obj5 = 0;
			// not recovered: Unmanaged memory load: [3CE0E40]
			object obj6 = 0;
			// not recovered: Unmanaged memory load: [3CE0E20]
			object obj7 = 0;
			// not recovered: Unmanaged memory load: [v62 @ X0_v3+98]
			object obj8 = 0;
			Func<System.__Canon> func = new Func<System.__Canon>(obj8, (IntPtr)obj3);
			object obj9 = null;
			// not recovered: Method not found @23B5EDC
			object obj10 = obj7;
			// not recovered: Unmanaged memory load: [v88 @ X8_v5+98]
			object obj11 = 0;
			obj11 = obj9;
			object obj12 = obj7;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x600001F")]
	[Address(RVA = "0x1F2B064", Offset = "0x1F27064", Length = "0x608")]
	public unsafe static void Shuffle<T>(this IList<T> list)
	{
		object obj2 = default;
		object obj = (object)(&obj2);
		// not recovered: Unmanaged memory load: [v26 @ SYSREG+28]
		_ = 0;
		nint num = 0;
		// not recovered: Unmanaged memory load: [v59 @ X8_v3 (Il2CppClass<T>)+F4]
		object obj3 = (nint)0 + (nint)15;
		object obj4 = obj3 & 0x1FFFFFFF0L;
		object obj6 = default;
		object obj5 = (ref *(byte*)(&obj6)) - (ref *(byte*)obj4);
		object obj7 = (ref *(byte*)(&obj6)) - (ref *(byte*)obj4);
		object obj8 = (ref *(byte*)(&obj6)) - (ref *(byte*)obj4);
		object obj9 = (ref *(byte*)(&obj6)) - (ref *(byte*)obj4);
		_ = 0;
		object obj10 = (ref *(byte*)(&obj6)) - (ref *(byte*)obj4);
		_ = 0;
		// not recovered: Method not found @3AE3E90
		object obj11 = (ref *(byte*)(&obj6)) - (ref *(byte*)obj4);
		// not recovered: Method not found @3AE3E90
		bool flag = list == null;
		// not recovered: Unmanaged memory load: [v59 @ X8_v3 (Il2CppClass<T>)+F4]
		IList<T> list2 = (IList<T>)0;
		ref bool reference = ref *(bool*)null;
		if (flag)
		{
			goto IL_0705;
		}
		object obj12 = (nint)0 + (nint)301;
		object obj13 = obj12 & 1;
		bool flag2 = obj13 == null;
		object obj14 = !flag2;
		nint num2 = 0;
		if (obj14 == null)
		{
			// not recovered: Method not found @186D308
			IntPtr intPtr = default;
			num2 = intPtr;
		}
		nint num3 = (nint)list;
		// not recovered: Unmanaged memory load: [v175 @ X8_v19 (Il2CppClass<System.Collections.Generic.IList`1<T>>)+126]
		object obj15 = 0;
		// not recovered: Unmanaged memory load: [v175 @ X8_v19 (Il2CppClass<System.Collections.Generic.IList`1<T>>)+126]
		if ((nint)0 == 0)
		{
			goto IL_00ed;
		}
		// not recovered: Unmanaged memory load: [v175 @ X8_v19 (Il2CppClass<System.Collections.Generic.IList`1<T>>)+90]
		object obj16 = (nint)0 + (nint)8;
		object obj17;
		while (true)
		{
			// not recovered: Unmanaged memory load: [v337 @ X10_v34-8]
			if (0 == num2)
			{
				break;
			}
			obj15--;
			obj17 = obj16 + 16;
			bool flag3 = (nint)obj15 != 1;
			obj16 = obj17;
			if (flag3)
			{
				continue;
			}
			goto IL_00ed;
		}
		object obj18 = num3 + obj16;
		object obj19 = obj18 + 304;
		obj17 = obj16;
		// not recovered: Unmanaged memory load: [v59 @ X8_v3 (Il2CppClass<T>)+F4]
		list2 = (IList<T>)0;
		goto IL_08c2;
		IL_076e:
		// not recovered: Method not found @3AE3E30
		// not recovered: Method not found @15D4904
		return;
		IL_05fa:
		// not recovered: Unmanaged memory load: [v24 @ X29_v1-C8]
		object obj20 = 0;
		// not recovered: Unmanaged memory load: [v450 @ X8_v23+28]
		nint num4 = 0;
		// not recovered: Unmanaged memory load: [v24 @ X29_v1-10]
		if (num4 == 0)
		{
			return;
		}
		goto IL_076e;
		IL_0705:
		// not recovered: Unmanaged memory load: [v24 @ X29_v1-C8]
		object obj21 = 0;
		// not recovered: Unmanaged memory load: [v157 @ X8_v15+28]
		nint num5 = 0;
		// not recovered: Unmanaged memory load: [v24 @ X29_v1-10]
		bool flag4 = num5 != 0;
		OutOfMemoryException ex = default;
		Random random = (Random)(object)ex;
		if (flag4)
		{
			goto IL_076e;
		}
		NullReferenceException ex2 = new NullReferenceException();
		goto IL_0d86;
		IL_0d86:
		object obj22 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 160));
		// not recovered: Method not found @15D5390
		// not recovered: Unmanaged memory load: [v24 @ X29_v1-C8]
		object obj23 = 0;
		// not recovered: Unmanaged memory load: [v452 @ X8_v12+28]
		nint num6 = 0;
		// not recovered: Unmanaged memory load: [v24 @ X29_v1-10]
		if (num6 == 0)
		{
			// not recovered: Method not found @1924FDC
		}
		goto IL_076e;
		IL_063a:
		// not recovered: Unmanaged memory load: [v24 @ X29_v1-C8]
		object obj24 = 0;
		// not recovered: Unmanaged memory load: [v935 @ X8_v66+28]
		nint num7 = 0;
		// not recovered: Unmanaged memory load: [v24 @ X29_v1-10]
		bool flag5 = num7 != 0;
		object obj26;
		object obj25 = obj26;
		list2 = list;
		if (!flag5)
		{
			// not recovered: Method not found @186C100
			goto IL_0698;
		}
		goto IL_076e;
		IL_0698:
		// not recovered: Unmanaged memory load: [v24 @ X29_v1-C8]
		object obj27 = 0;
		// not recovered: Unmanaged memory load: [v932 @ X8_v63+28]
		nint num8 = 0;
		// not recovered: Unmanaged memory load: [v24 @ X29_v1-10]
		bool flag6 = num8 != 0;
		obj25 = obj26;
		list2 = list;
		if (!flag6)
		{
			ex = new OutOfMemoryException();
			obj25 = obj26;
			list2 = list;
			goto IL_0705;
		}
		goto IL_076e;
		IL_058e:
		obj25 = obj26;
		list2 = list;
		goto IL_05fa;
		IL_00ed:
		// not recovered: Method not found @186D9C8
		list2 = null;
		goto IL_08c2;
		IL_08c2:
		// not recovered: Unmanaged memory load: [v364 @ X0_v17+8]
		reference = ref *(bool*)null;
		// not recovered: Indirect call: [v364 @ X0_v17] (should have been resolved before IL gen)
		if ((nint)random < 1)
		{
			goto IL_05fa;
		}
		_ = 0;
		object obj28 = 0;
		IntPtr intPtr2 = default;
		IntPtr intPtr3 = default;
		IntPtr intPtr4 = default;
		IntPtr intPtr5 = default;
		while (true)
		{
			// not recovered: Unmanaged memory load: [v24 @ X29_v1-BC]
			bool flag7 = (nint)0 == 0;
			object obj29 = !flag7;
			if (obj29 == null)
			{
				_ = 1;
			}
			Random instance = ThreadSafeRandom.Instance;
			object obj30 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 124));
			_ = 0;
			object obj31 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 120));
			_ = 0;
			_ = 0;
			Monitor.Enter(instance, ref System.Runtime.CompilerServices.Unsafe.As<object, bool>(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 124)));
			random = ThreadSafeRandom.Instance;
			if (random == null)
			{
				break;
			}
			nint num9 = (nint)random;
			// not recovered: Indirect call: [v501 @ X8_v32 (Il2CppClass<System.Random>)+190] (should have been resolved before IL gen)
			object obj32 = (nint)0 + (nint)301;
			object obj33 = obj32 & 1;
			bool flag8 = obj33 == null;
			object obj34 = !flag8;
			nint num10 = 0;
			if (obj34 == null)
			{
				// not recovered: Method not found @186D308
				num10 = intPtr2;
			}
			nint num11 = (nint)list;
			// not recovered: Unmanaged memory load: [v521 @ X8_v36 (Il2CppClass<System.Collections.Generic.IList`1<T>>)+126]
			object obj35 = 0;
			// not recovered: Unmanaged memory load: [v521 @ X8_v36 (Il2CppClass<System.Collections.Generic.IList`1<T>>)+126]
			if ((nint)0 == 0)
			{
				goto IL_024a;
			}
			// not recovered: Unmanaged memory load: [v521 @ X8_v36 (Il2CppClass<System.Collections.Generic.IList`1<T>>)+90]
			object obj36 = (nint)0 + (nint)8;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v564 @ X10_v29-8]
				if (0 == num10)
				{
					break;
				}
				obj35--;
				obj17 = obj36 + 16;
				bool flag9 = (nint)obj35 != 1;
				obj36 = obj17;
				if (flag9)
				{
					continue;
				}
				goto IL_024a;
			}
			object obj37 = num11 + obj36;
			object obj38 = obj37 + 304;
			obj17 = obj36;
			goto IL_09d4;
			IL_09d4:
			object obj39 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 92));
			// not recovered: Unmanaged memory load: [v591 @ X0_v30+8]
			object obj40 = 0;
			object obj41 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 112));
			// not recovered: Indirect call: [v594 @ X1_v15+10] (should have been resolved before IL gen)
			// not recovered: Method not found @3AE3D60
			object obj42 = (nint)0 + (nint)301;
			object obj43 = obj42 & 1;
			bool flag10 = obj43 == null;
			object obj44 = !flag10;
			nint num12 = 0;
			if (obj44 == null)
			{
				// not recovered: Method not found @186D308
				num12 = intPtr3;
			}
			nint num13 = (nint)list;
			// not recovered: Unmanaged memory load: [v617 @ X8_v42 (Il2CppClass<System.Collections.Generic.IList`1<T>>)+126]
			object obj45 = 0;
			// not recovered: Unmanaged memory load: [v617 @ X8_v42 (Il2CppClass<System.Collections.Generic.IList`1<T>>)+126]
			if ((nint)0 == 0)
			{
				goto IL_02f7;
			}
			// not recovered: Unmanaged memory load: [v617 @ X8_v42 (Il2CppClass<System.Collections.Generic.IList`1<T>>)+90]
			object obj46 = (nint)0 + (nint)8;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v660 @ X10_v24-8]
				if (0 == num12)
				{
					break;
				}
				obj45--;
				obj17 = obj46 + 16;
				bool flag11 = (nint)obj45 != 1;
				obj46 = obj17;
				if (flag11)
				{
					continue;
				}
				goto IL_02f7;
			}
			object obj47 = num13 + obj46;
			object obj48 = obj47 + 304;
			obj17 = obj46;
			goto IL_0acd;
			IL_024a:
			// not recovered: Method not found @186D9C8
			goto IL_09d4;
			IL_0ce4:
			object obj49 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 20));
			// not recovered: Unmanaged memory load: [v902 @ X0_v50+8]
			reference = ref *(bool*)null;
			object obj50 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 40));
			// not recovered: Indirect call: [v257 @ X1_v4 (System.Boolean&)+10] (should have been resolved before IL gen)
			// not recovered: Unmanaged memory load: [v24 @ X29_v1-A0]
			object obj51 = 0;
			if (obj51 != null)
			{
				// not recovered: Unmanaged memory load: [v24 @ X29_v1-98]
				object obj52 = 0;
				Monitor.Exit(obj52);
				reference = ref *(bool*)null;
			}
			// not recovered: Unmanaged memory load: [v24 @ X29_v1-90]
			random = (Random)0;
			// not recovered: Unmanaged memory load: [v24 @ X29_v1-90]
			bool flag12 = (nint)0 == 0;
			object obj53 = !flag12;
			if (obj53 == null)
			{
				// not recovered: Unmanaged memory load: [v24 @ X29_v1-88]
				bool flag13 = (nint)0 == 0;
				object obj54 = !flag13;
				if (obj54 == null)
				{
					obj28++;
					object obj55 = obj28;
					// not recovered: Unmanaged memory load: [v24 @ X29_v1-A4]
					bool flag14 = obj55 != null;
					obj25 = obj26;
					if (flag14)
					{
						continue;
					}
					goto IL_058e;
				}
				goto IL_063a;
			}
			goto IL_0698;
			IL_0bde:
			object obj56 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 44));
			// not recovered: Unmanaged memory load: [v798 @ X0_v44+8]
			object obj57 = 0;
			object obj58 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 64));
			// not recovered: Indirect call: [v801 @ X1_v24+10] (should have been resolved before IL gen)
			// not recovered: Method not found @3AE3D60
			object obj59 = (nint)0 + (nint)301;
			object obj60 = obj59 & 1;
			bool flag15 = obj60 == null;
			object obj61 = !flag15;
			nint num14 = 0;
			if (obj61 == null)
			{
				// not recovered: Method not found @186D308
				num14 = intPtr4;
			}
			nint num15 = 0;
			// not recovered: Unmanaged memory load: [v826 @ X8_v54 (Il2CppClass<T>)+28]
			object obj62 = 0 & 0x80000000L;
			bool flag16 = obj62 == null;
			object obj63 = !flag16;
			obj26 = obj9;
			if (obj63 == null)
			{
				obj26 = obj9;
			}
			nint num16 = (nint)list;
			// not recovered: Unmanaged memory load: [v833 @ X8_v56 (Il2CppClass<System.Collections.Generic.IList`1<T>>)+126]
			object obj64 = 0;
			// not recovered: Unmanaged memory load: [v833 @ X8_v56 (Il2CppClass<System.Collections.Generic.IList`1<T>>)+126]
			if ((nint)0 == 0)
			{
				goto IL_0479;
			}
			// not recovered: Unmanaged memory load: [v833 @ X8_v56 (Il2CppClass<System.Collections.Generic.IList`1<T>>)+90]
			object obj65 = (nint)0 + (nint)8;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v876 @ X10_v14-8]
				if (0 == num14)
				{
					break;
				}
				obj64--;
				obj17 = obj65 + 16;
				bool flag17 = (nint)obj64 != 1;
				obj65 = obj17;
				if (flag17)
				{
					continue;
				}
				goto IL_0479;
			}
			object obj66 = obj65 + 1;
			object obj67 = num16 + obj66;
			object obj68 = obj67 + 304;
			obj17 = obj65;
			goto IL_0ce4;
			IL_0acd:
			object obj69 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 68));
			// not recovered: Unmanaged memory load: [v687 @ X0_v36+8]
			object obj70 = 0;
			object obj71 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.SubtractByteOffset(ref obj2, 88));
			// not recovered: Indirect call: [v690 @ X1_v19+10] (should have been resolved before IL gen)
			// not recovered: Method not found @3AE3D60
			// not recovered: Method not found @3AE3D60
			object obj72 = (nint)0 + (nint)301;
			object obj73 = obj72 & 1;
			bool flag18 = obj73 == null;
			object obj74 = !flag18;
			nint num17 = 0;
			if (obj74 == null)
			{
				// not recovered: Method not found @186D308
				num17 = intPtr5;
			}
			nint num18 = 0;
			// not recovered: Unmanaged memory load: [v719 @ X8_v47 (Il2CppClass<T>)+28]
			object obj75 = 0 & 0x80000000L;
			bool flag19 = obj75 == null;
			object obj76 = !flag19;
			object obj77 = obj8;
			if (obj76 == null)
			{
				obj77 = obj8;
			}
			nint num19 = (nint)list;
			// not recovered: Unmanaged memory load: [v727 @ X8_v49 (Il2CppClass<System.Collections.Generic.IList`1<T>>)+126]
			object obj78 = 0;
			// not recovered: Unmanaged memory load: [v727 @ X8_v49 (Il2CppClass<System.Collections.Generic.IList`1<T>>)+126]
			if ((nint)0 == 0)
			{
				goto IL_03b1;
			}
			// not recovered: Unmanaged memory load: [v727 @ X8_v49 (Il2CppClass<System.Collections.Generic.IList`1<T>>)+90]
			object obj79 = (nint)0 + (nint)8;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v770 @ X10_v19-8]
				if (0 == num17)
				{
					break;
				}
				obj78--;
				obj17 = obj79 + 16;
				bool flag20 = (nint)obj78 != 1;
				obj79 = obj17;
				if (flag20)
				{
					continue;
				}
				goto IL_03b1;
			}
			object obj80 = obj79 + 1;
			object obj81 = num19 + obj80;
			object obj82 = obj81 + 304;
			obj17 = obj79;
			goto IL_0bde;
			IL_03b1:
			// not recovered: Method not found @186D9C8
			goto IL_0bde;
			IL_0479:
			// not recovered: Method not found @186D9C8
			goto IL_0ce4;
			IL_02f7:
			// not recovered: Method not found @186D9C8
			goto IL_0acd;
		}
		// not recovered: Unmanaged memory load: [v24 @ X29_v1-C8]
		object obj83 = 0;
		// not recovered: Unmanaged memory load: [v514 @ X8_v30+28]
		nint num20 = 0;
		// not recovered: Unmanaged memory load: [v24 @ X29_v1-10]
		bool flag21 = num20 != 0;
		list2 = null;
		if (flag21)
		{
			goto IL_076e;
		}
		ex2 = new NullReferenceException();
		list2 = null;
		goto IL_0d86;
	}
}
