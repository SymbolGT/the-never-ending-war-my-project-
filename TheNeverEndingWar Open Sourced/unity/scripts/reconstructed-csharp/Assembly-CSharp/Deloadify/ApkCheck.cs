using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using UnityEngine;

namespace Deloadify;

[Token(Token = "0x200023B")]
internal static class ApkCheck
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	[Token(Token = "0x200023C")]
	private struct _003CFind_003Ed__0 : IAsyncStateMachine
	{
		[Token(Token = "0x40017BC")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x40017BD")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder<List<string>> _003C_003Et__builder;

		[Token(Token = "0x40017BE")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		private List<string> _003Cchanged_003E5__2;

		[Token(Token = "0x40017BF")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		private TaskAwaiter<string> _003C_003Eu__1;

		[Token(Token = "0x60012B8")]
		[Address(RVA = "0x1A6DA18", Offset = "0x1A69A18", Length = "0x678")]
		private unsafe void MoveNext()
		{
			char[] array3;
			TaskAwaiter<System.__Canon> taskAwaiter;
			NullReferenceException ex = default;
			char[] array4;
			ArgumentNullException ex2 = default;
			char[] array5;
			if (_003C_003E1__state != 0)
			{
				// not recovered: Unmanaged memory load: [3CD4DC0]
				object obj = 0;
				List<System.__Canon> list = new List<System.__Canon>();
				object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32));
				obj2 = list;
				// not recovered: Method not found @1833880
				string persistentDataPath = Application.persistentDataPath;
				// not recovered: Unmanaged memory load: [3CD86F8]
				object obj3 = 0;
				string text = persistentDataPath + (string)obj3;
				// not recovered: Unmanaged memory load: [3CD4F58]
				object obj4 = 0;
				// not recovered: Unknown call target operand: "SzArrayNew"
				string dataPath = Application.dataPath;
				object[] array = default;
				bool flag = array == null;
				object[] array2 = null;
				array3 = (char[])2;
				if (flag)
				{
					goto IL_0761;
				}
				bool flag2 = dataPath == null;
				array3 = (char[])2;
				if (!flag2)
				{
					nint num = (nint)array;
					// not recovered: Unmanaged memory load: [v427 @ X8_v75 (Il2CppClass<System.Object[]>)+40]
					array3 = (char[])0;
					// not recovered: Method not found @1833984
					bool flag3 = ex == null;
					array2 = null;
					// not recovered: Unmanaged memory load: [v427 @ X8_v75 (Il2CppClass<System.Object[]>)+40]
					array4 = (char[])0;
					if (flag3)
					{
						goto IL_07a1;
					}
				}
				bool flag4 = array.Length == 0;
				array2 = null;
				if (flag4)
				{
					goto IL_076f;
				}
				object obj5 = array + 32;
				obj5 = dataPath;
				// not recovered: Method not found @1833880
				bool flag5 = text == null;
				array3 = (char[])dataPath;
				if (!flag5)
				{
					nint num2 = (nint)array;
					// not recovered: Unmanaged memory load: [v630 @ X8_v74 (Il2CppClass<System.Object[]>)+40]
					array3 = (char[])0;
					// not recovered: Method not found @1833984
					bool flag6 = ex2 == null;
					array2 = null;
					// not recovered: Unmanaged memory load: [v630 @ X8_v74 (Il2CppClass<System.Object[]>)+40]
					array5 = (char[])0;
					if (flag6)
					{
						goto IL_07be;
					}
				}
				object obj6 = array.Length & 0xFFFFFFFEL;
				bool flag7 = obj6 == null;
				array2 = null;
				if (flag7)
				{
					goto IL_077d;
				}
				object obj7 = array + 40;
				obj7 = text;
				// not recovered: Method not found @1833880
				// not recovered: Unmanaged memory load: [3CD8708]
				object _ = 0;
				// not recovered: Unmanaged memory load: [3CD8710]
				object obj8 = 0;
				Task<string> task = Plugin.Run((string)_, (string)obj8, array);
				bool flag8 = task == null;
				array2 = array;
				array3 = (char[])obj8;
				if (flag8)
				{
					goto IL_078b;
				}
				// not recovered: Method not found @23A211C
				// not recovered: Method not found @2380FC0
				object obj10 = default;
				object obj9 = obj10 & 1;
				bool flag9 = obj9 == null;
				object obj11 = !flag9;
				TaskAwaiter<System.__Canon> awaiter = default;
				taskAwaiter = awaiter;
				array2 = array;
				if (obj11 == null)
				{
					_003C_003E1__state = 0;
					object obj12 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 40));
					obj12 = awaiter;
					// not recovered: Method not found @1833880
					AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder = (AsyncTaskMethodBuilder<System.__Canon>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder)->AwaitUnsafeOnCompleted(ref awaiter, ref this);
					return;
				}
			}
			else
			{
				_003C_003Eu__1 = (TaskAwaiter<string>)0;
				_003C_003E1__state = -1;
				taskAwaiter = (TaskAwaiter<System.__Canon>)_003C_003Eu__1;
			}
			System.__Canon result = taskAwaiter.GetResult();
			// not recovered: Unmanaged memory load: [3CD5F70]
			object obj13 = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			char[] array6 = default;
			bool flag10 = array6 == null;
			array3 = array6;
			if (!flag10)
			{
				bool flag11 = array6.Length == 0;
				array3 = array6;
				if (flag11)
				{
					goto IL_0745;
				}
				array6[0] = '\n';
				bool flag12 = result == null;
				array3 = array6;
				if (!flag12)
				{
					string[] array7 = ((string)(object)result).Split(array6, StringSplitOptions.RemoveEmptyEntries);
					bool flag13 = array7 == null;
					object obj14 = 0;
					object[] array2 = (object[])1;
					array3 = array6;
					if (!flag13)
					{
						bool flag14 = array7.Length < 1;
						StringSplitOptions stringSplitOptions = StringSplitOptions.RemoveEmptyEntries;
						if (!flag14)
						{
							// not recovered: Unmanaged memory load: [3CD8700]
							object obj15 = 0;
							// not recovered: Unmanaged memory load: [3CD4DA8]
							object obj16 = 0;
							object obj17 = array7.Length & 0xFFFFFFFFL;
							object obj18 = array7 + 32;
							object obj19 = 0;
							StringSplitOptions stringSplitOptions2 = StringSplitOptions.RemoveEmptyEntries;
							char[] array8 = array6;
							while (true)
							{
								bool flag15 = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj19) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj17);
								object obj20 = !flag15;
								System.__Canon _Canon = (System.__Canon)(object)array8;
								if (obj20 == null)
								{
									List<System.__Canon> list2 = (List<System.__Canon>)(object)_003Cchanged_003E5__2;
									// not recovered: Unmanaged memory load: [v145 @ X26_v6+v178 @ X22_v9*8]
									string text2 = (string)obj15 + (string)0;
									if (_003Cchanged_003E5__2 != null)
									{
										System.__Canon[] items = list2._items;
										object obj21 = obj16;
										int version = list2._version + 1;
										list2._version = version;
										if (list2._items != null)
										{
											version = list2._size;
											bool flag16 = list2._size < items.Length;
											object obj22 = !flag16;
											if (obj22 == null)
											{
												int size = list2._size + 1;
												list2._size = size;
												bool flag17 = list2._size < items.Length;
												object obj23 = !flag17;
												array2 = null;
												array3 = (char[])text2;
												if (obj23 != null)
												{
													goto IL_0720;
												}
												object obj24 = list2._items + list2._size;
												object obj25 = obj24 + 32;
												obj25 = text2;
												// not recovered: Method not found @1833880
												stringSplitOptions = StringSplitOptions.None;
											}
											else
											{
												// not recovered: Unmanaged memory load: [v638 @ X9_v11+38]
												object obj26 = 0;
												// not recovered: Unmanaged memory load: [v746 @ X8_v26+58]
												stringSplitOptions = StringSplitOptions.None;
												((List<System.__Canon>)(object)_003Cchanged_003E5__2).AddWithResize((System.__Canon)(object)text2);
											}
											obj17 = array7.Length;
											obj19++;
											bool flag18 = (nint)obj19 < array7.Length;
											stringSplitOptions2 = stringSplitOptions;
											array8 = (char[])text2;
											if (!flag18)
											{
												break;
											}
											continue;
										}
									}
									NullReferenceException ex3 = new NullReferenceException();
									stringSplitOptions2 = StringSplitOptions.None;
									_Canon = (System.__Canon)(object)text2;
								}
								IndexOutOfRangeException ex4 = new IndexOutOfRangeException();
								array2 = (object[])stringSplitOptions2;
								array3 = (char[])(object)_Canon;
								goto IL_0720;
								IL_0720:
								IndexOutOfRangeException ex5 = new IndexOutOfRangeException();
								obj14 = 0;
								goto IL_0737;
							}
						}
						obj14 = 0;
						bool flag19 = true;
						_003C_003E1__state = -2;
						AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder<System.__Canon>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
						object obj27 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32));
						obj27 = 0;
						// not recovered: Method not found @1833880
						if (flag19)
						{
						}
						((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder2)->SetResult((System.__Canon)obj27);
						return;
					}
					goto IL_0753;
				}
			}
			goto IL_0737;
			IL_077d:
			IndexOutOfRangeException ex6 = new IndexOutOfRangeException();
			goto IL_078b;
			IL_07be:
			// not recovered: Method not found @1833D8C
			ArgumentNullException ex7 = new ArgumentNullException();
			object obj28 = 0;
			object obj29 = 0;
			object obj30 = 0;
			ArgumentNullException ex8 = ex7;
			object obj33 = default;
			object obj35 = default;
			ArgumentNullException ex10 = default;
			while (true)
			{
				if ((nint)obj29 == 1)
				{
					// not recovered: Method not found @3AE3D70
					// not recovered: Unmanaged memory load: [3CD4FE8]
					object obj31 = 0;
					object obj32 = obj33;
					// not recovered: Method not found @1834088
					object obj34 = obj35 & 1;
					if (obj34 != null)
					{
						break;
					}
					// not recovered: Method not found @3AE3E10
					object obj36 = obj33;
					obj30 = 61775872 + 568;
					// not recovered: Method not found @3AE3E20
					object[] array2 = null;
					NullReferenceException ex9 = new NullReferenceException();
					obj29 = obj30;
					ex8 = (ArgumentNullException)(object)ex9;
				}
				else
				{
					// not recovered: Method not found @1924FDC
					// not recovered: Method not found @3AE3D80
					obj29 = obj30;
					ex8 = ex10;
				}
			}
			object obj38 = default;
			object obj37 = (object)(&obj38);
			// not recovered: Method not found @3AE3D80
			_003C_003E1__state = -2;
			object obj39 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32));
			obj39 = 0;
			// not recovered: Method not found @1833880
			// not recovered: Method not found @18338E0
			// not recovered: Method not found @18338E0
			AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder3 = (AsyncTaskMethodBuilder<System.__Canon>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			// not recovered: Unmanaged memory load: [v875 @ X20_v15+v789 @ stack_-58_v3*8]
			((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder3)->SetException((Exception)0);
			return;
			IL_0737:
			NullReferenceException ex11 = new NullReferenceException();
			goto IL_0745;
			IL_078b:
			ex = new NullReferenceException();
			array4 = array3;
			goto IL_07a1;
			IL_0761:
			NullReferenceException ex12 = new NullReferenceException();
			goto IL_076f;
			IL_0745:
			IndexOutOfRangeException ex13 = new IndexOutOfRangeException();
			goto IL_0753;
			IL_076f:
			IndexOutOfRangeException ex14 = new IndexOutOfRangeException();
			goto IL_077d;
			IL_0753:
			NullReferenceException ex15 = new NullReferenceException();
			goto IL_0761;
			IL_07a1:
			// not recovered: Method not found @1833D8C
			ex2 = new ArgumentNullException();
			array5 = null;
			goto IL_07be;
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x60012B9")]
		[Address(RVA = "0x1A6E198", Offset = "0x1A6A198", Length = "0x68")]
		private unsafe void SetStateMachine(IAsyncStateMachine _1)
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			// not recovered: Method not found @22DEB70
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine _1)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(_1);
		}
	}

	[AsyncStateMachine(typeof(_003CFind_003Ed__0))]
	[Token(Token = "0x60012B7")]
	[Address(RVA = "0x1A6D954", Offset = "0x1A69954", Length = "0xC4")]
	public unsafe static Task<List<string>> Find()
	{
		// not recovered: Method not found @22DEB64
		_003CFind_003Ed__0 stateMachine = default;
		object obj = (nint)(&stateMachine) | (nint)8;
		// not recovered: Method not found @1833880
		AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder = (AsyncTaskMethodBuilder<System.__Canon>)((nint)(&stateMachine) | (nint)8);
		((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder)->Start(ref stateMachine);
		AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder<System.__Canon>)((nint)(&stateMachine) | (nint)8);
		return (Task<List<string>>)(object)((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder2)->Task;
	}
}
