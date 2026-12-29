using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Epic.OnlineServices;
using UnityEngine;
using UnityEngine.Android;
using UnityEngine.UI;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x20000A7")]
public class UIMemberEntry : MonoBehaviour
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	[Token(Token = "0x20000A8")]
	private struct _003CChangePTTKeyButtonOnClick_003Ed__21 : IAsyncStateMachine
	{
		[Token(Token = "0x400030F")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x4000310")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncVoidMethodBuilder _003C_003Et__builder;

		[Token(Token = "0x4000311")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		public UIMemberEntry _003C_003E4__this;

		[Token(Token = "0x4000312")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x30")]
		private Text _003CPTTtext_003E5__2;

		[Token(Token = "0x4000313")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x38")]
		private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

		[Token(Token = "0x6000430")]
		[Address(RVA = "0x1C4091C", Offset = "0x1C3C91C", Length = "0x75C")]
		private unsafe void MoveNext()
		{
			// not recovered: Unmanaged memory load: [3CD7CF0]
			NullReferenceException ex = (NullReferenceException)0;
			// not recovered: Unmanaged memory load: [3CE1E20]
			object obj = 0;
			// not recovered: Unmanaged memory load: [3CD4D10]
			object obj2 = 0;
			// not recovered: Unmanaged memory load: [3CE49C0]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [3CE2D60]
			object obj4 = 0;
			UIMemberEntry uIMemberEntry = _003C_003E4__this;
			int num;
			Type type;
			int num4 = default;
			string text = default;
			int num6;
			IEnumerator enumerator;
			int num7;
			object obj7;
			double num8 = default;
			double num9 = default;
			object obj8 = default;
			object obj9 = default;
			Type type2;
			nint num3 = default;
			if (_003C_003E1__state != 0)
			{
				if ((object)_003C_003E4__this != null)
				{
					if ((object)uIMemberEntry.ChangePTTKeyButton != null)
					{
						// not recovered: Unmanaged memory load: [3CE49B8]
						num = 0;
						// not recovered: Method not found @1E45A58
						type = (Type)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 48));
						IntPtr intPtr = default;
						type = (Type)(nint)intPtr;
						// not recovered: Method not found @1833880
						nint num2 = (nint)type;
						bool flag = (object)type == null;
						num3 = intPtr;
						if (flag)
						{
							goto IL_0226;
						}
						// not recovered: Unmanaged memory load: [3CE49D8]
						object obj5 = 0;
						num4 = (int)num2;
						num3 = (nint)obj5;
						// not recovered: Unmanaged memory load: [v173 @ X9_v45 (System.Int32)+5E0]
						num = 0;
						// not recovered: Unmanaged memory load: [v173 @ X9_v45 (System.Int32)+5E8]
						text = (string)0;
						// not recovered: Indirect call: [v173 @ X9_v45 (System.Int32)+5E0] (should have been resolved before IL gen)
						nint num5 = (nint)type;
						if ((object)type == null)
						{
							goto IL_0234;
						}
						object obj6 = num5;
						// not recovered: Unmanaged memory load: [v289 @ X8_v81+2A0]
						num6 = 0;
						// not recovered: Indirect call: [v289 @ X8_v81+2A0] (should have been resolved before IL gen)
						enumerator = null;
						num7 = _003C_003E1__state;
						obj7 = 0;
						num8 = 1.0;
						num9 = 1.0;
						obj8 = 0;
						obj9 = 0;
						type2 = null;
						goto IL_0697;
					}
				}
				else
				{
					NullReferenceException ex2 = new NullReferenceException();
				}
				NullReferenceException ex3 = new NullReferenceException();
				num = _003C_003E1__state;
				type = (Type)66658304;
				goto IL_0226;
			}
			YieldAwaitable.YieldAwaiter yieldAwaiter = _003C_003Eu__1;
			_003C_003Eu__1 = (YieldAwaitable.YieldAwaiter)0;
			_003C_003E1__state = -1;
			enumerator = null;
			YieldAwaitable.YieldAwaiter awaiter = _003C_003Eu__1;
			num7 = -1;
			object obj10 = 0;
			obj7 = 0;
			num6 = -1;
			type2 = null;
			goto IL_0599;
			IL_1366:
			int num10 = 0;
			OutOfMemoryException ex4 = null;
			object obj11 = default;
			int num11 = (int)(&obj11);
			int num12 = (int)(&enumerator);
			object obj12 = (object)(&num7);
			IEnumerator enumerator2;
			enumerator = enumerator2;
			goto IL_10d1;
			IL_10fc:
			NullReferenceException ex5 = new NullReferenceException();
			goto IL_110a;
			IL_0ae4:
			bool flag2 = (object)_003C_003E4__this == null;
			num10 = 0;
			ex4 = null;
			num11 = (int)(&obj11);
			num12 = (int)(&enumerator);
			obj12 = (object)(&num7);
			enumerator = enumerator2;
			num3 = unchecked((nint)null);
			type = (Type)enumerator2;
			if (flag2)
			{
				goto IL_10ee;
			}
			// not recovered: Unmanaged memory load: [v919 @ X0_v55+10]
			uIMemberEntry.PTTKey = KeyCode.None;
			type = (Type)(object)_003CPTTtext_003E5__2;
			int num13 = default;
			string text2 = ((Enum)(&num13)).ToString();
			bool flag3 = text2 == null;
			int num14 = -1;
			// not recovered: Unmanaged memory load: [v919 @ X0_v55+10]
			KeyCode keyCode = KeyCode.None;
			num10 = 0;
			ex4 = null;
			num11 = (int)(&obj11);
			num12 = (int)(&enumerator);
			obj12 = (object)(&num7);
			enumerator = enumerator2;
			num4 = -1;
			num3 = unchecked((nint)null);
			object obj13;
			num = (int)obj13;
			if (flag3)
			{
				goto IL_10fc;
			}
			string text3 = text2.ToUpper();
			// not recovered: Unmanaged memory load: [3CE49C8]
			num = 0;
			// not recovered: Unmanaged memory load: [3CE49D0]
			num4 = 0;
			string text4 = (string)((int*)num4)->m_value;
			string text5 = (string)((int*)num)->m_value + text3 + (string)((int*)num4)->m_value;
			bool flag4 = (object)_003CPTTtext_003E5__2 == null;
			object obj14 = 0;
			num14 = -1;
			num13 = (int)obj13;
			// not recovered: Unmanaged memory load: [v919 @ X0_v55+10]
			keyCode = KeyCode.None;
			num10 = 0;
			ex4 = null;
			num11 = (int)(&obj11);
			num12 = (int)(&enumerator);
			obj12 = (object)(&num7);
			enumerator = enumerator2;
			num3 = (nint)text5;
			if (flag4)
			{
				goto IL_110a;
			}
			nint num15 = (nint)type;
			// not recovered: Unmanaged memory load: [v1095 @ X8_v48 (Il2CppClass<System.Type>)+5E0]
			num4 = 0;
			// not recovered: Unmanaged memory load: [v1095 @ X8_v48 (Il2CppClass<System.Type>)+5E8]
			text4 = (string)0;
			// not recovered: Indirect call: [v1095 @ X8_v48 (Il2CppClass<System.Type>)+5E0] (should have been resolved before IL gen)
			Text text6 = _003CPTTtext_003E5__2;
			bool flag5 = (object)_003CPTTtext_003E5__2 == null;
			obj14 = 0;
			num14 = -1;
			num13 = (int)obj13;
			// not recovered: Unmanaged memory load: [v919 @ X0_v55+10]
			keyCode = KeyCode.None;
			num10 = 0;
			ex4 = null;
			num11 = (int)(&obj11);
			num12 = (int)(&enumerator);
			obj12 = (object)(&num7);
			enumerator = enumerator2;
			num3 = (nint)text5;
			num = (int)num15;
			if (flag5)
			{
				goto IL_1118;
			}
			nint num16 = (nint)text6;
			// not recovered: Unmanaged memory load: [v1121 @ X8_v49 (Il2CppClass<UnityEngine.UI.Text>)+2A8]
			num3 = 0;
			// not recovered: Unmanaged memory load: [v1121 @ X8_v49 (Il2CppClass<UnityEngine.UI.Text>)+2A0]
			num4 = 0;
			// not recovered: Indirect call: [v1121 @ X8_v49 (Il2CppClass<UnityEngine.UI.Text>)+2A0] (should have been resolved before IL gen)
			obj14 = 0;
			num14 = -1;
			num13 = (int)obj13;
			// not recovered: Unmanaged memory load: [v919 @ X0_v55+10]
			keyCode = KeyCode.None;
			double num17 = 1.0;
			double num18 = 0.0;
			object obj15 = 0;
			object obj16 = 0;
			goto IL_13fc;
			IL_10ee:
			NullReferenceException ex6 = new NullReferenceException();
			goto IL_10fc;
			IL_143b:
			bool flag6 = num3 != 1;
			NullReferenceException ex8;
			NullReferenceException ex7 = ex8;
			yieldAwaiter = (YieldAwaitable.YieldAwaiter)num;
			if (!flag6)
			{
				// not recovered: Method not found @3AE3D70
				// not recovered: Unmanaged memory load: [3CD4FE8]
				object obj17 = 0;
				Type type3 = default;
				num4 = (int)type3;
				// not recovered: Method not found @1834088
				object obj19 = default;
				object obj18 = obj19 & 1;
				if (obj18 != null)
				{
					object obj20 = 0;
					object obj22 = default;
					object obj21 = (object)(&obj22);
					object obj23 = 0;
					// not recovered: Method not found @3AE3D80
					_003C_003E1__state = -2;
					object obj24 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 48));
					obj24 = 0;
					// not recovered: Method not found @1833880
					AsyncVoidMethodBuilder asyncVoidMethodBuilder = (AsyncVoidMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					// not recovered: Unmanaged memory load: [v534 @ X20_v34+v536 @ X21_v24*8]
					((AsyncVoidMethodBuilder*)asyncVoidMethodBuilder)->SetException((Exception)0);
					return;
				}
				// not recovered: Method not found @3AE3E10
				yieldAwaiter = (YieldAwaitable.YieldAwaiter)type3;
				object obj25 = type3;
				num3 = 61776440;
				// not recovered: Method not found @3AE3E20
				// not recovered: Method not found @3AE3D80
				NullReferenceException ex9 = default;
				ex7 = ex9;
				text = null;
				type = type3;
			}
			// not recovered: Method not found @1924FDC
			object obj27 = default;
			object obj26 = obj27;
			obj13 = obj3;
			object obj28 = default;
			obj14 = obj28;
			int num19 = default;
			num14 = num19;
			KeyCode keyCode2 = default;
			keyCode = keyCode2;
			object obj30 = default;
			object obj29 = obj30;
			int num20 = default;
			num10 = num20;
			OutOfMemoryException ex10 = default;
			ex4 = ex10;
			int num21 = default;
			num11 = num21;
			int num22 = default;
			num12 = num22;
			object obj31 = default;
			obj12 = obj31;
			num17 = num8;
			num18 = num9;
			obj15 = obj8;
			obj16 = obj9;
			text4 = text;
			goto IL_0418;
			IL_0418:
			bool flag7 = (object)type == null;
			object obj32 = !flag7;
			if (obj32 == null)
			{
				nint num23 = (nint)ex7;
				// not recovered: Unmanaged memory load: [v470 @ X0_v97 (Il2CppClass<System.NullReferenceException>)+DC]
				yieldAwaiter = (YieldAwaitable.YieldAwaiter)0;
				type = (Type)1;
			}
			YieldAwaitable yieldAwaitable = Task.Yield();
			YieldAwaitable yieldAwaitable2 = default;
			YieldAwaitable.YieldAwaiter awaiter2 = yieldAwaitable2.GetAwaiter();
			object obj33 = default;
			bool flag8 = obj33 == null;
			object obj34 = !flag8;
			if (obj34 == null)
			{
				object obj35 = obj;
				// not recovered: Unmanaged memory load: [v523 @ X0_v95+DC]
				yieldAwaiter = (YieldAwaitable.YieldAwaiter)0;
				obj33 = 1;
			}
			bool isCompleted = awaiter.IsCompleted;
			bool flag9 = !isCompleted;
			obj27 = obj26;
			obj3 = obj13;
			obj28 = obj14;
			num19 = num14;
			keyCode2 = keyCode;
			obj30 = obj29;
			num20 = num10;
			ex10 = ex4;
			num21 = num11;
			num22 = num12;
			obj31 = obj12;
			ex = ex7;
			obj7 = obj33;
			num8 = num17;
			num9 = num18;
			obj8 = obj15;
			obj9 = obj16;
			text = text4;
			num6 = num4;
			type2 = type;
			if (!flag9)
			{
				goto IL_0599;
			}
			_003C_003E1__state = 0;
			_003C_003Eu__1 = yieldAwaiter;
			AsyncVoidMethodBuilder asyncVoidMethodBuilder2 = (AsyncVoidMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			((AsyncVoidMethodBuilder*)asyncVoidMethodBuilder2)->AwaitUnsafeOnCompleted(ref awaiter, ref this);
			return;
			IL_0226:
			NullReferenceException ex11 = new NullReferenceException();
			goto IL_0234;
			IL_13cd:
			object obj36 = default;
			num = (int)obj36;
			// not recovered: Unmanaged memory load: [v1285 @ X0_v47+8]
			num3 = 0;
			// not recovered: Indirect call: [v1285 @ X0_v47] (should have been resolved before IL gen)
			Type type4 = default;
			type = type4;
			goto IL_1366;
			IL_0234:
			ex8 = new NullReferenceException();
			enumerator = null;
			num7 = _003C_003E1__state;
			goto IL_143b;
			IL_10c3:
			NullReferenceException ex12 = new NullReferenceException();
			goto IL_10d1;
			IL_0697:
			object obj37 = obj4;
			// not recovered: Unmanaged memory load: [v292 @ X0_v77+DC]
			yieldAwaiter = (YieldAwaitable.YieldAwaiter)0;
			obj26 = obj27;
			obj13 = obj3;
			obj14 = obj28;
			num14 = num19;
			keyCode = keyCode2;
			flag6 = flag6;
			obj29 = obj30;
			num10 = num20;
			ex4 = ex10;
			num11 = num21;
			num12 = num22;
			obj12 = obj31;
			ex7 = ex;
			obj10 = 1;
			obj33 = obj7;
			num17 = num8;
			num18 = num9;
			obj15 = obj8;
			obj16 = obj9;
			text4 = text;
			num4 = num6;
			type = type2;
			goto IL_121f;
			IL_121f:
			if (!Input.anyKeyDown)
			{
				goto IL_0418;
			}
			// not recovered: Unmanaged memory load: [3CDBAF8]
			object obj38 = 0;
			object obj39 = obj38;
			// not recovered: Unmanaged memory load: [3CE49E0]
			object obj40 = 0;
			// not recovered: Unmanaged memory load: [v427 @ X0_v5+DC]
			num4 = 0;
			Type typeFromHandle = Type.GetTypeFromHandle((RuntimeTypeHandle)obj40);
			// not recovered: Unmanaged memory load: [3CE1750]
			object obj41 = 0;
			object obj42 = obj41;
			// not recovered: Unmanaged memory load: [v499 @ X0_v9+DC]
			num = 0;
			Array values = Enum.GetValues(typeFromHandle);
			bool flag10 = values == null;
			num3 = unchecked((nint)null);
			type = typeFromHandle;
			if (flag10)
			{
				goto IL_10c3;
			}
			enumerator2 = values.GetEnumerator();
			num4 = (int)(&enumerator);
			num3 = unchecked((nint)null);
			num = (int)(&obj11);
			object obj45 = default;
			object obj47 = default;
			object obj50 = default;
			object obj51 = default;
			while (true)
			{
				if (enumerator2 != null)
				{
					nint num24 = (nint)enumerator2;
					// not recovered: Unmanaged memory load: [v757 @ X8_v25 (Il2CppClass<System.Collections.IEnumerator>)+126]
					num4 = 0;
					// not recovered: Unmanaged memory load: [v757 @ X8_v25 (Il2CppClass<System.Collections.IEnumerator>)+126]
					if ((nint)0 == 0)
					{
						goto IL_08eb;
					}
					// not recovered: Unmanaged memory load: [v757 @ X8_v25 (Il2CppClass<System.Collections.IEnumerator>)+90]
					object obj43 = (nint)0 + (nint)8;
					while (true)
					{
						// not recovered: Unmanaged memory load: [v979 @ X10_v31-8]
						obj26 = 0;
						// not recovered: Unmanaged memory load: [v979 @ X10_v31-8]
						if (0 == (nint)obj2)
						{
							break;
						}
						// not recovered: Unmanaged memory load: [v757 @ X8_v25 (Il2CppClass<System.Collections.IEnumerator>)+126]
						num4 = (int)(-1);
						obj29 = obj43 + 16;
						bool flag11 = num4 != 1;
						obj43 = obj29;
						if (flag11)
						{
							continue;
						}
						goto IL_08eb;
					}
					num4 = (int)obj43;
					object obj44 = num24 + obj43;
					obj45 = obj44 + 304;
					obj29 = obj43;
					goto IL_1279;
				}
				NullReferenceException ex13 = new NullReferenceException();
				IEnumerator enumerator3 = enumerator2;
				goto IL_1063;
				IL_1071:
				NullReferenceException ex14 = new NullReferenceException();
				type = (Type)enumerator3;
				goto IL_1087;
				IL_1087:
				NullReferenceException ex15 = new NullReferenceException();
				num10 = 0;
				ex4 = null;
				num11 = (int)(&obj11);
				num12 = (int)(&enumerator);
				obj12 = (object)(&num7);
				enumerator = enumerator2;
				goto IL_10c3;
				IL_1063:
				InvalidCastException ex16 = new InvalidCastException();
				goto IL_1071;
				IL_09f8:
				// not recovered: Method not found @186D9C8
				text4 = (string)1;
				goto IL_1302;
				IL_08eb:
				// not recovered: Method not found @186D9C8
				text4 = null;
				goto IL_1279;
				IL_1279:
				num = (int)obj45;
				// not recovered: Unmanaged memory load: [v1072 @ X0_v36+8]
				num3 = 0;
				// not recovered: Indirect call: [v1072 @ X0_v36] (should have been resolved before IL gen)
				object obj46 = obj47 & 1;
				bool flag12 = obj46 == null;
				type = (Type)enumerator2;
				if (flag12)
				{
					break;
				}
				bool flag13 = enumerator2 == null;
				enumerator3 = enumerator2;
				if (flag13)
				{
					goto IL_1071;
				}
				nint num25 = (nint)enumerator2;
				// not recovered: Unmanaged memory load: [v1123 @ X8_v40 (Il2CppClass<System.Collections.IEnumerator>)+126]
				num4 = 0;
				// not recovered: Unmanaged memory load: [v1123 @ X8_v40 (Il2CppClass<System.Collections.IEnumerator>)+126]
				if ((nint)0 == 0)
				{
					goto IL_09f8;
				}
				// not recovered: Unmanaged memory load: [v1123 @ X8_v40 (Il2CppClass<System.Collections.IEnumerator>)+90]
				object obj48 = (nint)0 + (nint)8;
				while (true)
				{
					// not recovered: Unmanaged memory load: [v1199 @ X10_v26-8]
					obj26 = 0;
					// not recovered: Unmanaged memory load: [v1199 @ X10_v26-8]
					if (0 == (nint)obj2)
					{
						break;
					}
					// not recovered: Unmanaged memory load: [v1123 @ X8_v40 (Il2CppClass<System.Collections.IEnumerator>)+126]
					num4 = (int)(-1);
					obj29 = obj48 + 16;
					bool flag14 = num4 != 1;
					obj48 = obj29;
					if (flag14)
					{
						continue;
					}
					goto IL_09f8;
				}
				num4 = obj48 + 1;
				object obj49 = num25 + num4;
				obj50 = obj49 + 304;
				obj29 = obj48;
				goto IL_1302;
				IL_1302:
				num = (int)obj50;
				// not recovered: Unmanaged memory load: [v1216 @ X0_v53+8]
				num3 = 0;
				// not recovered: Indirect call: [v1216 @ X0_v53] (should have been resolved before IL gen)
				bool flag15 = obj51 == null;
				type = (Type)enumerator2;
				if (!flag15)
				{
					num3 = (nint)obj13;
					object obj52 = obj51;
					// not recovered: Unmanaged memory load: [v1222 @ X8_v43+40]
					num = 0;
					// not recovered: Unmanaged memory load: [v450 @ X1_v43 (Il2CppMethodInfo)+40]
					num4 = 0;
					// not recovered: Unmanaged memory load: [v1222 @ X8_v43+40]
					nint num26 = 0;
					// not recovered: Unmanaged memory load: [v450 @ X1_v43 (Il2CppMethodInfo)+40]
					bool flag16 = num26 != 0;
					enumerator3 = enumerator2;
					if (!flag16)
					{
						// not recovered: Unmanaged memory load: [v919 @ X0_v55+10]
						bool key = Input.GetKey(KeyCode.None);
						bool flag17 = !key;
						num3 = unchecked((nint)null);
						if (flag17)
						{
							continue;
						}
						goto IL_0ae4;
					}
					goto IL_1063;
				}
				goto IL_1087;
			}
			goto IL_13fc;
			IL_0f1d:
			// not recovered: Method not found @186D9C8
			text4 = null;
			goto IL_13cd;
			IL_1118:
			ex8 = new NullReferenceException();
			obj27 = obj26;
			obj3 = obj13;
			obj28 = obj14;
			num19 = num14;
			keyCode2 = keyCode;
			obj30 = obj29;
			num20 = num10;
			ex10 = ex4;
			num21 = num11;
			num22 = num12;
			obj31 = obj12;
			num8 = num17;
			num9 = num18;
			obj8 = obj15;
			obj9 = obj16;
			text = text4;
			goto IL_143b;
			IL_110a:
			NullReferenceException ex17 = new NullReferenceException();
			goto IL_1118;
			IL_10d1:
			OutOfMemoryException ex18 = new OutOfMemoryException();
			// not recovered: Method not found @186C100
			goto IL_10ee;
			IL_0599:
			if (obj7 == null)
			{
				object obj53 = obj;
				// not recovered: Unmanaged memory load: [v198 @ X0_v81+DC]
				yieldAwaiter = (YieldAwaitable.YieldAwaiter)0;
				obj7 = 1;
			}
			awaiter.GetResult();
			bool flag18 = obj10 == null;
			object obj54 = !flag18;
			obj26 = obj27;
			obj13 = obj3;
			obj14 = obj28;
			num14 = num19;
			keyCode = keyCode2;
			flag6 = flag6;
			obj29 = obj30;
			num10 = num20;
			ex4 = ex10;
			num11 = num21;
			num12 = num22;
			obj12 = obj31;
			ex7 = ex;
			obj33 = obj7;
			num17 = num8;
			num18 = num9;
			obj15 = obj8;
			obj16 = obj9;
			text4 = text;
			num4 = num6;
			type = type2;
			if (obj54 == null)
			{
				goto IL_0697;
			}
			goto IL_121f;
			IL_13fc:
			object obj55 = (object)(&num7);
			num = (int)obj55;
			if ((int)(obj55 & 0x80000000L) != 0)
			{
				int num27 = (int)(&enumerator);
				// not recovered: Unmanaged memory load: [3CD4D08]
				obj13 = 0;
				num3 = (nint)obj13;
				// not recovered: Method not found @1833984
				int num28 = (int)(&obj11);
				((int*)num28)->m_value = (int)type4;
				bool flag19 = (object)type4 == null;
				num = (int)(&obj11);
				type = type4;
				if (!flag19)
				{
					nint num29 = (nint)type4;
					// not recovered: Unmanaged memory load: [v1219 @ X8_v36 (Il2CppClass<System.Type>)+126]
					num4 = 0;
					// not recovered: Unmanaged memory load: [v1219 @ X8_v36 (Il2CppClass<System.Type>)+126]
					if ((nint)0 == 0)
					{
						goto IL_0f1d;
					}
					// not recovered: Unmanaged memory load: [v1219 @ X8_v36 (Il2CppClass<System.Type>)+90]
					object obj56 = (nint)0 + (nint)8;
					while (true)
					{
						// not recovered: Unmanaged memory load: [v1269 @ X10_v20-8]
						obj26 = 0;
						// not recovered: Unmanaged memory load: [v1269 @ X10_v20-8]
						if (0 == (nint)obj13)
						{
							break;
						}
						// not recovered: Unmanaged memory load: [v1219 @ X8_v36 (Il2CppClass<System.Type>)+126]
						num4 = (int)(-1);
						obj29 = obj56 + 16;
						bool flag20 = num4 != 1;
						obj56 = obj29;
						if (flag20)
						{
							continue;
						}
						goto IL_0f1d;
					}
					num4 = (int)obj56;
					object obj57 = num29 + obj56;
					obj36 = obj57 + 304;
					obj29 = obj56;
					goto IL_13cd;
				}
			}
			goto IL_1366;
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x6000431")]
		[Address(RVA = "0x1C41078", Offset = "0x1C3D078", Length = "0xC")]
		private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			AsyncVoidMethodBuilder asyncVoidMethodBuilder = (AsyncVoidMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			((AsyncVoidMethodBuilder*)asyncVoidMethodBuilder)->SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[Token(Token = "0x4000300")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
	public Text MemberNameText;

	[Token(Token = "0x4000301")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
	public Text IsTalkingText;

	[Token(Token = "0x4000302")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x30")]
	public Button MuteButton;

	[Token(Token = "0x4000303")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x38")]
	public Button KickButton;

	[Token(Token = "0x4000304")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x40")]
	public Button Promotebutton;

	[Token(Token = "0x4000305")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x48")]
	public Toggle EnablePressToTalkToggle;

	[Token(Token = "0x4000306")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x50")]
	public bool PressToTalkEnabled;

	[Token(Token = "0x4000307")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x58")]
	public Button ChangePTTKeyButton;

	[Token(Token = "0x4000308")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x60")]
	private KeyCode PTTKey;

	[Token(Token = "0x4000309")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x68")]
	public Action<ProductUserId> MuteOnClick;

	[Token(Token = "0x400030A")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x70")]
	public Action<ProductUserId> KickOnClick;

	[Token(Token = "0x400030B")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x78")]
	public Action<ProductUserId> PromoteOnClick;

	[Token(Token = "0x400030C")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x80")]
	public Action<ProductUserId> EnablePressToTalkOnClick;

	[HideInInspector]
	[Token(Token = "0x400030D")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x88")]
	public string MemberName;

	[HideInInspector]
	[Token(Token = "0x400030E")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x90")]
	public ProductUserId ProductUserId;

	[Token(Token = "0x6000427")]
	[Address(RVA = "0x1C3FE3C", Offset = "0x1C3BE3C", Length = "0x138")]
	public unsafe void UpdateMemberData(LobbyMember Member)
	{
		string displayName = Member.DisplayName;
		if (string.IsNullOrEmpty(displayName))
		{
			string text2;
			if (Member.ProductId.ToString(out var outBuffer) != Result.Success)
			{
				object obj = default;
				string text = ((Enum)(&obj)).ToString();
				// not recovered: Unmanaged memory load: [3CE4838]
				object obj2 = 0;
				text2 = (string)obj2 + text;
				nint num = unchecked((nint)null);
			}
			else
			{
				text2 = outBuffer;
				nint num = unchecked((nint)null);
			}
			object obj3 = this + 136;
			obj3 = text2;
			string text3 = text2;
		}
		else
		{
			object obj3 = this + 136;
			obj3 = displayName;
			string text3 = displayName;
		}
		// not recovered: Method not found @1833880
		object obj4 = this + 144;
		obj4 = Member.ProductId;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x6000428")]
	[Address(RVA = "0x1C3FF74", Offset = "0x1C3BF74", Length = "0x664")]
	public unsafe void UpdateUI()
	{
		Text memberNameText = MemberNameText;
		bool flag = (object)MemberNameText == null;
		IntPtr intPtr = default;
		bool flag2 = (byte)(nint)intPtr != 0;
		EOSLobbyManager eOSLobbyManager = default;
		bool flag3;
		EOSLobbyManager.OnLobbyCallback onLobbyCallback;
		if (!flag)
		{
			nint num = (nint)memberNameText;
			flag2 = (byte)(int)MemberName != 0;
			// not recovered: Unmanaged memory load: [v49 @ X8_v6 (Il2CppClass<UnityEngine.UI.Text>)+5E8]
			onLobbyCallback = (EOSLobbyManager.OnLobbyCallback)0;
			// not recovered: Indirect call: [v49 @ X8_v6 (Il2CppClass<UnityEngine.UI.Text>)+5E0] (should have been resolved before IL gen)
			EOSManager.EOSSingleton instance = EOSManager.Instance;
			if (instance != null)
			{
				// not recovered: Unmanaged memory load: [3CE23B0]
				object obj = 0;
				flag2 = (byte)(int)obj != 0;
				// not recovered: Method not found @207FFB0
				if (eOSLobbyManager != null && eOSLobbyManager.CurrentLobby != null)
				{
					if (!eOSLobbyManager.CurrentLobby.IsValid())
					{
						flag3 = false;
						flag2 = false;
						goto IL_1066;
					}
					Lobby currentLobby = eOSLobbyManager.CurrentLobby;
					bool flag4 = eOSLobbyManager.CurrentLobby == null;
					flag2 = false;
					if (!flag4)
					{
						EOSManager.EOSSingleton instance2 = EOSManager.Instance;
						bool flag5 = instance2 == null;
						flag2 = false;
						if (!flag5)
						{
							// not recovered: Unmanaged memory load: [3CD8890]
							object obj2 = 0;
							object obj3 = obj2;
							// not recovered: Unmanaged memory load: [v462 @ X0_v122+98]
							object obj4 = 0;
							ProductUserId lobbyOwner = currentLobby.LobbyOwner;
							// not recovered: Unmanaged memory load: [v443 @ X8_v77+10]
							bool flag6 = lobbyOwner == (Handle)0;
							flag3 = flag6;
							onLobbyCallback = null;
							// not recovered: Unmanaged memory load: [v443 @ X8_v77+10]
							flag2 = false;
							goto IL_1066;
						}
					}
				}
			}
		}
		goto IL_0ff1;
		IL_0ff1:
		throw new NullReferenceException();
		IL_1066:
		GameObject gameObject2;
		if (eOSLobbyManager.CurrentLobby != null)
		{
			bool flag9;
			if (eOSLobbyManager.CurrentLobby.IsValid())
			{
				Lobby currentLobby2 = eOSLobbyManager.CurrentLobby;
				bool flag7 = eOSLobbyManager.CurrentLobby == null;
				flag2 = false;
				if (flag7)
				{
					goto IL_0ff1;
				}
				bool flag8 = currentLobby2.LobbyOwner == ProductUserId;
				onLobbyCallback = null;
				flag2 = (byte)(int)ProductUserId != 0;
				flag9 = flag8;
			}
			else
			{
				flag2 = false;
				flag9 = false;
			}
			bool flag10 = !flag9;
			object obj5 = !flag10;
			if (obj5 == null)
			{
				object obj6 = (flag3 ? 1 : 0) ^ 1;
				object obj7 = obj6 & 1;
				bool flag11 = obj7 == null;
				object obj8 = !flag11;
				if (obj8 == null)
				{
					if ((object)KickButton != null)
					{
						KickButton.enabled = true;
						bool flag12 = (object)Promotebutton == null;
						onLobbyCallback = null;
						flag2 = true;
						if (!flag12)
						{
							Promotebutton.enabled = true;
							bool flag13 = (object)KickButton == null;
							onLobbyCallback = null;
							flag2 = true;
							if (!flag13)
							{
								GameObject gameObject = KickButton.gameObject;
								bool flag14 = (object)gameObject == null;
								onLobbyCallback = null;
								flag2 = false;
								if (!flag14)
								{
									gameObject.SetActive(value: true);
									bool flag15 = (object)Promotebutton == null;
									onLobbyCallback = null;
									flag2 = true;
									if (!flag15)
									{
										gameObject2 = Promotebutton.gameObject;
										bool flag16 = (object)gameObject2 == null;
										onLobbyCallback = null;
										flag2 = false;
										if (!flag16)
										{
											flag2 = true;
											goto IL_10b0;
										}
									}
								}
							}
						}
					}
					goto IL_0ff1;
				}
			}
			if ((object)KickButton != null)
			{
				KickButton.enabled = false;
				bool flag17 = (object)Promotebutton == null;
				onLobbyCallback = null;
				flag2 = false;
				if (!flag17)
				{
					Promotebutton.enabled = false;
					bool flag18 = (object)KickButton == null;
					onLobbyCallback = null;
					flag2 = false;
					if (!flag18)
					{
						GameObject gameObject3 = KickButton.gameObject;
						bool flag19 = (object)gameObject3 == null;
						onLobbyCallback = null;
						flag2 = false;
						if (!flag19)
						{
							gameObject3.SetActive(value: false);
							bool flag20 = (object)Promotebutton == null;
							onLobbyCallback = null;
							flag2 = false;
							if (!flag20)
							{
								gameObject2 = Promotebutton.gameObject;
								bool flag21 = (object)gameObject2 == null;
								onLobbyCallback = null;
								flag2 = false;
								if (!flag21)
								{
									flag2 = false;
									goto IL_10b0;
								}
							}
						}
					}
				}
			}
		}
		goto IL_0ff1;
		IL_0ed7:
		if ((object)MuteButton != null)
		{
			MuteButton.enabled = false;
			bool flag22 = (object)MuteButton == null;
			onLobbyCallback = null;
			flag2 = false;
			if (!flag22)
			{
				GameObject gameObject4 = MuteButton.gameObject;
				bool flag23 = (object)gameObject4 == null;
				onLobbyCallback = null;
				flag2 = false;
				if (!flag23)
				{
					gameObject4.SetActive(value: false);
					Text isTalkingText = IsTalkingText;
					bool flag24 = (object)IsTalkingText == null;
					onLobbyCallback = null;
					flag2 = false;
					if (!flag24)
					{
						// not recovered: Unmanaged memory load: [3CE0FF0]
						object obj9 = 0;
						nint num2 = (nint)isTalkingText;
						object obj10 = obj9;
						// not recovered: Unmanaged memory load: [v493 @ X8_v19+98]
						object obj11 = 0;
						// not recovered: Indirect call: [v492 @ X9_v7 (Il2CppClass<UnityEngine.UI.Text>)+5E0] (should have been resolved before IL gen)
						return;
					}
				}
			}
		}
		goto IL_0ff1;
		IL_10b0:
		gameObject2.SetActive(flag2);
		Lobby currentLobby3 = eOSLobbyManager.CurrentLobby;
		bool flag25 = eOSLobbyManager.CurrentLobby == null;
		onLobbyCallback = null;
		if (!flag25)
		{
			bool flag26 = (byte)(~(currentLobby3.RTCRoomEnabled ? 1u : 0u)) != 0;
			onLobbyCallback = null;
			if (flag26)
			{
				goto IL_0ed7;
			}
			bool flag27 = (object)MuteButton == null;
			onLobbyCallback = null;
			if (!flag27)
			{
				MuteButton.enabled = true;
				bool flag28 = (object)MuteButton == null;
				onLobbyCallback = null;
				flag2 = true;
				if (!flag28)
				{
					MuteButton.interactable = true;
					bool flag29 = (object)MuteButton == null;
					onLobbyCallback = null;
					flag2 = true;
					if (!flag29)
					{
						GameObject gameObject5 = MuteButton.gameObject;
						bool flag30 = (object)gameObject5 == null;
						onLobbyCallback = null;
						flag2 = false;
						if (!flag30)
						{
							gameObject5.SetActive(value: true);
							Lobby currentLobby4 = eOSLobbyManager.CurrentLobby;
							bool flag31 = eOSLobbyManager.CurrentLobby == null;
							onLobbyCallback = null;
							flag2 = true;
							if (!flag31)
							{
								List<System.__Canon> members = (List<System.__Canon>)(object)currentLobby4.Members;
								bool flag32 = currentLobby4.Members == null;
								onLobbyCallback = null;
								flag2 = true;
								if (!flag32)
								{
									if (members._size == 1)
									{
										Text isTalkingText2 = IsTalkingText;
										bool flag33 = (object)IsTalkingText == null;
										onLobbyCallback = null;
										flag2 = true;
										if (flag33)
										{
											goto IL_0ff1;
										}
										// not recovered: Unmanaged memory load: [3CE4988]
										object obj12 = 0;
										nint num3 = (nint)isTalkingText2;
										// not recovered: Indirect jump: [v416 @ X9_v26 (Il2CppClass<UnityEngine.UI.Text>)+5E0] (should have been resolved before IL gen)
									}
									List<System.__Canon>.Enumerator enumerator = ((List<System.__Canon>)(object)currentLobby4.Members).GetEnumerator();
									EOSLobbyManager.OnLobbyCallback onLobbyCallback2 = null;
									List<System.__Canon>.Enumerator enumerator2 = default;
									object obj14 = default;
									List<System.__Canon>.Enumerator enumerator4 = default;
									object obj27 = default;
									object obj20 = default;
									while (true)
									{
										bool flag34 = enumerator2.MoveNext();
										bool flag35 = !flag34;
										object obj13 = 0;
										EOSLobbyManager eOSLobbyManager2 = null;
										nint num4 = (nint)(&enumerator2);
										EOSLobbyManager eOSLobbyManager3 = eOSLobbyManager;
										if (flag35)
										{
											goto IL_0bc4;
										}
										Handle handle;
										bool flag41;
										object obj24;
										if (obj14 != null)
										{
											handle = ProductUserId;
											// not recovered: Unmanaged memory load: [v61 @ stack_-58+10]
											bool flag36 = (Handle)0 == ProductUserId;
											bool flag37 = !flag36;
											onLobbyCallback2 = null;
											if (flag37)
											{
												continue;
											}
											EOSManager.EOSSingleton instance3 = EOSManager.Instance;
											bool flag38 = instance3 == null;
											// not recovered: Unmanaged memory load: [v61 @ stack_-58+10]
											flag3 = false;
											onLobbyCallback2 = null;
											if (!flag38)
											{
												// not recovered: Unmanaged memory load: [3CD8890]
												object obj15 = 0;
												object obj16 = obj15;
												// not recovered: Unmanaged memory load: [v745 @ X0_v86+98]
												object obj17 = 0;
												// not recovered: Unmanaged memory load: [v732 @ X8_v48+10]
												handle = (Handle)0;
												// not recovered: Unmanaged memory load: [v61 @ stack_-58+10]
												nint num5 = 0;
												// not recovered: Unmanaged memory load: [v732 @ X8_v48+10]
												bool flag39 = (Handle)num5 == (Handle)0;
												bool flag40 = !flag39;
												onLobbyCallback2 = null;
												// not recovered: Unmanaged memory load: [v732 @ X8_v48+10]
												flag41 = false;
												if (!flag40)
												{
													if (!((UIMemberEntry)flag39).HasPlatformMicrophonePermission())
													{
														Text isTalkingText3 = IsTalkingText;
														bool flag42 = (object)IsTalkingText == null;
														onLobbyCallback2 = null;
														num4 = (nint)(&enumerator2);
														if (flag42)
														{
															goto IL_0cce;
														}
														// not recovered: Unmanaged memory load: [3CE4978]
														object obj18 = 0;
														num4 = (nint)isTalkingText3;
														handle = (Handle)obj18;
														// not recovered: Unmanaged memory load: [v684 @ X9_v14 (Il2CppClass<UnityEngine.UI.Text>)+5E8]
														onLobbyCallback2 = (EOSLobbyManager.OnLobbyCallback)0;
														// not recovered: Indirect call: [v684 @ X9_v14 (Il2CppClass<UnityEngine.UI.Text>)+5E0] (should have been resolved before IL gen)
														if ((object)MuteButton != null)
														{
															MuteButton.interactable = false;
															obj13 = 0;
															eOSLobbyManager2 = null;
															onLobbyCallback2 = null;
															eOSLobbyManager3 = eOSLobbyManager;
															goto IL_0bc4;
														}
														goto IL_0cea;
													}
													// not recovered: Unmanaged memory load: [v61 @ stack_-58+20]
													object obj19 = 0;
													// not recovered: Unmanaged memory load: [v61 @ stack_-58+20]
													bool flag43 = (nint)0 == 0;
													onLobbyCallback2 = null;
													num4 = (nint)(&enumerator2);
													if (flag43)
													{
														goto IL_0cc0;
													}
													bool flag44 = (object)EnablePressToTalkToggle == null;
													onLobbyCallback2 = null;
													num4 = (nint)(&enumerator2);
													if (flag44)
													{
														goto IL_0cdc;
													}
													// not recovered: Unmanaged memory load: [v708 @ X8_v62+15]
													flag41 = false;
													Toggle enablePressToTalkToggle = EnablePressToTalkToggle;
													// not recovered: Unmanaged memory load: [v708 @ X8_v62+15]
													enablePressToTalkToggle.isOn = false;
													Toggle enablePressToTalkToggle2 = EnablePressToTalkToggle;
													bool flag45 = (object)EnablePressToTalkToggle == null;
													onLobbyCallback2 = null;
													num4 = (nint)(&enumerator2);
													// not recovered: Unmanaged memory load: [v708 @ X8_v62+15]
													handle = (Handle)0;
													if (flag45)
													{
														goto IL_0cf8;
													}
													bool flag46 = (byte)(~(enablePressToTalkToggle2.m_IsOn ? 1u : 0u)) != 0;
													onLobbyCallback2 = null;
													if (!flag46)
													{
														eOSLobbyManager.PressToTalk(PTTKey, null);
														obj20 = 0;
														onLobbyCallback2 = null;
														flag41 = (byte)PTTKey != 0;
													}
												}
												// not recovered: Unmanaged memory load: [v61 @ stack_-58+20]
												object obj21 = 0;
												// not recovered: Unmanaged memory load: [v61 @ stack_-58+20]
												bool flag47 = (nint)0 == 0;
												handle = (Handle)flag41;
												if (!flag47)
												{
													// not recovered: Unmanaged memory load: [v645 @ X8_v50+11]
													num4 = 0;
													// not recovered: Unmanaged memory load: [v645 @ X8_v50+11]
													if ((nint)0 != 0)
													{
														Text isTalkingText4 = IsTalkingText;
														bool flag48 = (object)IsTalkingText == null;
														handle = (Handle)flag41;
														if (flag48)
														{
															goto IL_0cb2;
														}
														// not recovered: Unmanaged memory load: [3CE4970]
														object obj22 = 0;
														nint num6 = (nint)isTalkingText4;
														// not recovered: Unmanaged memory load: [v574 @ X9_v24 (Il2CppClass<UnityEngine.UI.Text>)+5E8]
														onLobbyCallback2 = (EOSLobbyManager.OnLobbyCallback)0;
														// not recovered: Indirect call: [v574 @ X9_v24 (Il2CppClass<UnityEngine.UI.Text>)+5E0] (should have been resolved before IL gen)
														obj13 = 0;
														eOSLobbyManager2 = null;
														eOSLobbyManager3 = eOSLobbyManager;
													}
													else
													{
														// not recovered: Unmanaged memory load: [v645 @ X8_v50+13]
														bool flag49 = (nint)0 == 0;
														object obj23 = !flag49;
														if (obj23 == null)
														{
															// not recovered: Unmanaged memory load: [v645 @ X8_v50+12]
															bool flag50 = (nint)0 == 0;
															obj13 = 0;
															eOSLobbyManager2 = null;
															obj24 = obj20;
															eOSLobbyManager3 = eOSLobbyManager;
															if (flag50)
															{
																goto IL_0c13;
															}
														}
														Text isTalkingText5 = IsTalkingText;
														if ((object)IsTalkingText == null)
														{
															goto IL_0d0e;
														}
														// not recovered: Unmanaged memory load: [3CE2DE0]
														object obj25 = 0;
														nint num7 = (nint)isTalkingText5;
														// not recovered: Unmanaged memory load: [v575 @ X9_v23 (Il2CppClass<UnityEngine.UI.Text>)+5E8]
														onLobbyCallback2 = (EOSLobbyManager.OnLobbyCallback)0;
														// not recovered: Indirect call: [v575 @ X9_v23 (Il2CppClass<UnityEngine.UI.Text>)+5E0] (should have been resolved before IL gen)
														obj13 = 0;
														eOSLobbyManager2 = null;
														eOSLobbyManager3 = eOSLobbyManager;
													}
													goto IL_0bc4;
												}
												goto IL_0c9c;
											}
										}
										else
										{
											NullReferenceException ex = new NullReferenceException();
											handle = null;
										}
										NullReferenceException ex2 = new NullReferenceException();
										goto IL_0c9c;
										IL_0c13:
										Text isTalkingText6 = IsTalkingText;
										if ((object)IsTalkingText != null)
										{
											// not recovered: Unmanaged memory load: [3CE4980]
											object obj26 = 0;
											nint num8 = (nint)isTalkingText6;
											// not recovered: Unmanaged memory load: [v576 @ X9_v11 (Il2CppClass<UnityEngine.UI.Text>)+5E8]
											onLobbyCallback2 = (EOSLobbyManager.OnLobbyCallback)0;
											// not recovered: Indirect call: [v576 @ X9_v11 (Il2CppClass<UnityEngine.UI.Text>)+5E0] (should have been resolved before IL gen)
											obj20 = obj24;
											goto IL_0bc4;
										}
										goto IL_0d32;
										IL_0d0e:
										NullReferenceException ex3 = new NullReferenceException();
										obj13 = 0;
										eOSLobbyManager2 = null;
										obj24 = obj20;
										goto IL_0d32;
										IL_0bc4:
										// not recovered: Method not found @277284C
										bool flag51 = obj13 == null;
										obj24 = obj20;
										flag41 = false;
										nint num9 = (nint)(&enumerator2);
										if (!flag51)
										{
											goto IL_0c04;
										}
										return;
										IL_1157:
										// not recovered: Method not found @15D4A5C
										// not recovered: Method not found @1924FDC
										// not recovered: Method not found @15D4904
										return;
										IL_0d32:
										NullReferenceException ex4 = new NullReferenceException();
										List<System.__Canon>.Enumerator enumerator3;
										nint num10;
										OutOfMemoryException ex5;
										if ((flag41 ? 1 : 0) == 2)
										{
											// not recovered: Method not found @3AE3D70
											// not recovered: Method not found @3AE3D80
											obj13 = 1;
											eOSLobbyManager3 = eOSLobbyManager2;
										}
										else
										{
											bool flag52 = !flag41;
											enumerator3 = enumerator4;
											num10 = (nint)(&enumerator2);
											obj20 = obj24;
											onLobbyCallback = onLobbyCallback2;
											flag2 = flag41;
											ex5 = (OutOfMemoryException)(object)ex4;
											if (flag52)
											{
												goto IL_1157;
											}
											// not recovered: Method not found @3AE3D70
											eOSLobbyManager3 = (EOSLobbyManager)obj27;
											// not recovered: Method not found @3AE3D80
											eOSLobbyManager2 = (EOSLobbyManager)obj27;
										}
										// not recovered: Method not found @277284C
										bool flag53 = eOSLobbyManager3 == null;
										object obj28 = !flag53;
										enumerator3 = enumerator4;
										num10 = (nint)(&enumerator2);
										obj20 = obj24;
										onLobbyCallback = onLobbyCallback2;
										flag2 = false;
										if (obj28 == null)
										{
											bool flag54 = obj13 == null;
											object obj29 = !flag54;
											flag41 = false;
											num9 = (nint)(&enumerator2);
											enumerator3 = enumerator4;
											num10 = (nint)(&enumerator2);
											obj20 = obj24;
											onLobbyCallback = onLobbyCallback2;
											flag2 = false;
											if (obj29 == null)
											{
												break;
											}
											goto IL_0c04;
										}
										OutOfMemoryException ex6 = new OutOfMemoryException();
										ex5 = ex6;
										goto IL_1157;
										IL_0c04:
										// not recovered: Method not found @186C100
										goto IL_0c13;
										IL_0c9c:
										NullReferenceException ex7 = new NullReferenceException();
										num4 = (nint)(&enumerator2);
										goto IL_0cb2;
										IL_0cb2:
										NullReferenceException ex8 = new NullReferenceException();
										goto IL_0cc0;
										IL_0cc0:
										NullReferenceException ex9 = new NullReferenceException();
										goto IL_0cce;
										IL_0cce:
										NullReferenceException ex10 = new NullReferenceException();
										goto IL_0cdc;
										IL_0cf8:
										NullReferenceException ex11 = new NullReferenceException();
										flag41 = (byte)(int)handle != 0;
										goto IL_0d0e;
										IL_0cdc:
										NullReferenceException ex12 = new NullReferenceException();
										goto IL_0cea;
										IL_0cea:
										NullReferenceException ex13 = new NullReferenceException();
										goto IL_0cf8;
									}
									goto IL_0ed7;
								}
							}
						}
					}
				}
			}
		}
		goto IL_0ff1;
	}

	[Token(Token = "0x6000429")]
	[Address(RVA = "0x1C4061C", Offset = "0x1C3C61C", Length = "0x90")]
	public void MemberEntryMuteButtonOnClick()
	{
		Action<ProductUserId> muteOnClick = MuteOnClick;
		if (MuteOnClick != null)
		{
			ProductUserId productUserId = ProductUserId;
			IntPtr method_code = ((Delegate)muteOnClick).method_code;
			IntPtr method = ((Delegate)muteOnClick).method;
			IntPtr invoke_impl = ((Delegate)muteOnClick).invoke_impl;
			// not recovered: Indirect jump: v44 @ X3_v1 (System.IntPtr) (should have been resolved before IL gen)
		}
		// not recovered: Unmanaged memory load: [3CE4990]
		object message = 0;
		Debug.LogError(message);
	}

	[Token(Token = "0x600042A")]
	[Address(RVA = "0x1C406AC", Offset = "0x1C3C6AC", Length = "0x90")]
	public void MemberEntryKickButtonOnClick()
	{
		Action<ProductUserId> kickOnClick = KickOnClick;
		if (KickOnClick != null)
		{
			ProductUserId productUserId = ProductUserId;
			IntPtr method_code = ((Delegate)kickOnClick).method_code;
			IntPtr method = ((Delegate)kickOnClick).method;
			IntPtr invoke_impl = ((Delegate)kickOnClick).invoke_impl;
			// not recovered: Indirect jump: v44 @ X3_v1 (System.IntPtr) (should have been resolved before IL gen)
		}
		// not recovered: Unmanaged memory load: [3CE4998]
		object message = 0;
		Debug.LogError(message);
	}

	[Token(Token = "0x600042B")]
	[Address(RVA = "0x1C4073C", Offset = "0x1C3C73C", Length = "0x90")]
	public void MemberEntryPromoteButtonOnClick()
	{
		Action<ProductUserId> promoteOnClick = PromoteOnClick;
		if (PromoteOnClick != null)
		{
			ProductUserId productUserId = ProductUserId;
			IntPtr method_code = ((Delegate)promoteOnClick).method_code;
			IntPtr method = ((Delegate)promoteOnClick).method;
			IntPtr invoke_impl = ((Delegate)promoteOnClick).invoke_impl;
			// not recovered: Indirect jump: v44 @ X3_v1 (System.IntPtr) (should have been resolved before IL gen)
		}
		// not recovered: Unmanaged memory load: [3CE49A0]
		object message = 0;
		Debug.LogError(message);
	}

	[Token(Token = "0x600042C")]
	[Address(RVA = "0x1C407CC", Offset = "0x1C3C7CC", Length = "0x90")]
	public void MemberEntryEnablePressToTalkToggleOnClick()
	{
		Action<ProductUserId> enablePressToTalkOnClick = EnablePressToTalkOnClick;
		if (EnablePressToTalkOnClick != null)
		{
			ProductUserId productUserId = ProductUserId;
			IntPtr method_code = ((Delegate)enablePressToTalkOnClick).method_code;
			IntPtr method = ((Delegate)enablePressToTalkOnClick).method;
			IntPtr invoke_impl = ((Delegate)enablePressToTalkOnClick).invoke_impl;
			// not recovered: Indirect jump: v44 @ X3_v1 (System.IntPtr) (should have been resolved before IL gen)
		}
		// not recovered: Unmanaged memory load: [3CE49A8]
		object message = 0;
		Debug.LogError(message);
	}

	[AsyncStateMachine(typeof(_003CChangePTTKeyButtonOnClick_003Ed__21))]
	[Token(Token = "0x600042D")]
	[Address(RVA = "0x1C4085C", Offset = "0x1C3C85C", Length = "0x7C")]
	public unsafe void ChangePTTKeyButtonOnClick()
	{
		AsyncVoidMethodBuilder asyncVoidMethodBuilder = AsyncVoidMethodBuilder.Create();
		_003CChangePTTKeyButtonOnClick_003Ed__21 stateMachine = default;
		object obj = (nint)(&stateMachine) | (nint)8;
		// not recovered: Method not found @1833880
		object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref stateMachine, 40));
		// not recovered: Method not found @1833880
		AsyncVoidMethodBuilder asyncVoidMethodBuilder2 = (AsyncVoidMethodBuilder)((nint)(&stateMachine) | (nint)8);
		((AsyncVoidMethodBuilder*)asyncVoidMethodBuilder2)->Start(ref stateMachine);
	}

	[Token(Token = "0x600042E")]
	[Address(RVA = "0x1C405D8", Offset = "0x1C3C5D8", Length = "0x44")]
	private bool HasPlatformMicrophonePermission()
	{
		// not recovered: Unmanaged memory load: [3CD4DD0]
		object permission = 0;
		return Permission.HasUserAuthorizedPermission((string)permission);
	}

	[Token(Token = "0x600042F")]
	[Address(RVA = "0x1C408D8", Offset = "0x1C3C8D8", Length = "0x44")]
	public UIMemberEntry()
	{
		// not recovered: Unmanaged memory load: [3CE0FF0]
		object obj = 0;
		PressToTalkEnabled = true;
		PTTKey = KeyCode.Space;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v10 @ X8_v3+98]
		object obj3 = 0;
		object obj4 = this + 136;
		obj4 = obj3;
		// not recovered: Method not found @1833880
		base._002Ector();
	}
}
