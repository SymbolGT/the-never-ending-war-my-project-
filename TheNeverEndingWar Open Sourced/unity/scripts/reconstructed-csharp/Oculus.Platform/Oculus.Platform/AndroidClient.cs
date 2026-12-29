using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using UnityEngine;

namespace Oculus.Platform;

[Token(Token = "0x2000013")]
public class AndroidClient
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	[Token(Token = "0x2000015")]
	private struct _003CInitAsync_003Ed__5 : IAsyncStateMachine
	{
		[Token(Token = "0x4000012")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x4000013")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder<HorizonStatus> _003C_003Et__builder;

		[Token(Token = "0x4000014")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		public string AppID;

		[Token(Token = "0x4000015")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		private TaskAwaiter<HorizonStatus> _003C_003Eu__1;

		[Token(Token = "0x4000016")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x30")]
		private TaskAwaiter _003C_003Eu__2;

		[Token(Token = "0x6000057")]
		[Address(RVA = "0x2F625FC", Offset = "0x2F5E5FC", Length = "0x5E0")]
		private unsafe void MoveNext()
		{
			TaskAwaiter<System.__Canon> taskAwaiter;
			System.__Canon result2;
			string text;
			if (_003C_003E1__state != 0)
			{
				TaskAwaiter awaiter3 = default;
				if (_003C_003E1__state != 1)
				{
					if (_003C_003E1__state == 2)
					{
						_003C_003Eu__1 = (TaskAwaiter<HorizonStatus>)0;
						_003C_003E1__state = -1;
						taskAwaiter = (TaskAwaiter<System.__Canon>)_003C_003Eu__1;
						goto IL_048b;
					}
					// not recovered: Unmanaged memory load: [3CF6F68]
					object obj = 0;
					object obj2 = new object();
					bool flag = obj2 == null;
					text = null;
					if (flag)
					{
						goto IL_073a;
					}
					text = AppID;
					object obj3 = obj2 + 16;
					obj3 = AppID;
					// not recovered: Method not found @1833880
					// not recovered: Unmanaged memory load: [3CF0450]
					object obj4 = 0;
					object obj5 = obj4;
					// not recovered: Unmanaged memory load: [v416 @ X8_v46+98]
					object obj6 = 0;
					object obj7 = obj6;
					if (obj6 != null)
					{
						// not recovered: Unmanaged memory load: [v418 @ X8_v48+10]
						if ((nint)0 == 0)
						{
							goto IL_0748;
						}
						// not recovered: Unmanaged memory load: [v418 @ X8_v48+10]
						bool isCompleted = ((Task)0).IsCompleted;
						object obj8 = obj4;
						// not recovered: Unmanaged memory load: [v558 @ X8_v68+98]
						object obj9 = 0;
						object obj10 = obj9;
						if (!isCompleted)
						{
							bool flag2 = obj9 == null;
							text = null;
							if (flag2)
							{
								goto IL_0772;
							}
							// not recovered: Unmanaged memory load: [v110 @ X8_v70+10]
							bool flag3 = (nint)0 == 0;
							text = null;
							if (flag3)
							{
								goto IL_078e;
							}
							// not recovered: Method not found @23A211C
							// not recovered: Method not found @2380FC0
							object obj12 = default;
							object obj11 = obj12 & 1;
							bool flag4 = obj11 == null;
							object obj13 = !flag4;
							TaskAwaiter<System.__Canon> awaiter = default;
							taskAwaiter = awaiter;
							if (obj13 == null)
							{
								_003C_003E1__state = 0;
								object obj14 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 40));
								obj14 = awaiter;
								// not recovered: Method not found @1833880
								AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder = (AsyncTaskMethodBuilder<System.__Canon>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
								((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder)->AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							goto IL_0930;
						}
						bool flag5 = obj9 == null;
						text = null;
						if (flag5)
						{
							goto IL_0764;
						}
						// not recovered: Unmanaged memory load: [v110 @ X8_v70+10]
						bool flag6 = (nint)0 == 0;
						text = null;
						if (flag6)
						{
							goto IL_0780;
						}
						// not recovered: Unmanaged memory load: [v110 @ X8_v70+10]
						System.__Canon result = ((Task<System.__Canon>)0).Result;
						bool flag7 = result == null;
						text = null;
						if (flag7)
						{
							goto IL_079c;
						}
						// not recovered: Unmanaged memory load: [v484 @ X0_v117 (System.__Canon)+10]
						if ((nint)0 == 0)
						{
							object obj15 = obj4;
							// not recovered: Unmanaged memory load: [v733 @ X8_v76+98]
							object obj16 = 0;
							object obj17 = obj16;
							bool flag8 = obj16 == null;
							text = null;
							if (flag8)
							{
								goto IL_07aa;
							}
							// not recovered: Unmanaged memory load: [v175 @ X8_v78+10]
							bool flag9 = (nint)0 == 0;
							text = null;
							if (!flag9)
							{
								// not recovered: Unmanaged memory load: [v175 @ X8_v78+10]
								result2 = ((Task<System.__Canon>)0).Result;
								goto IL_00c1;
							}
							goto IL_07b8;
						}
					}
					// not recovered: Unmanaged memory load: [3CEED38]
					object obj18 = 0;
					TaskCompletionSource<System.__Canon> taskCompletionSource = new TaskCompletionSource<System.__Canon>();
					object obj19 = obj4;
					// not recovered: Unmanaged memory load: [v562 @ X8_v54+98]
					object obj20 = 0;
					obj20 = taskCompletionSource;
					object obj21 = obj4;
					// not recovered: Method not found @1833880
					// not recovered: Unmanaged memory load: [3CD4898]
					object obj22 = 0;
					object obj23 = default;
					Action action = new Action(obj2, (IntPtr)obj23);
					// not recovered: Unmanaged memory load: [3D134D8]
					obj23 = 0;
					nint num = (nint)obj23;
					Task task = Task.Run(action);
					bool flag10 = task == null;
					object obj24 = 0;
					text = null;
					if (flag10)
					{
						goto IL_0756;
					}
					TaskAwaiter awaiter2 = task.GetAwaiter();
					bool isCompleted2 = awaiter3.IsCompleted;
					bool flag11 = !isCompleted2;
					obj24 = 0;
					if (flag11)
					{
						_003C_003E1__state = 1;
						object obj25 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 48));
						obj25 = awaiter3;
						// not recovered: Method not found @1833880
						AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder<System.__Canon>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
						((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder2)->AwaitUnsafeOnCompleted(ref awaiter3, ref this);
						return;
					}
				}
				else
				{
					_003C_003Eu__2 = (TaskAwaiter)0;
					_003C_003E1__state = -1;
					awaiter3 = _003C_003Eu__2;
				}
				awaiter3.GetResult();
				// not recovered: Unmanaged memory load: [3CF0450]
				object obj26 = 0;
				object obj27 = obj26;
				// not recovered: Unmanaged memory load: [v213 @ X8_v36+98]
				object obj28 = 0;
				object obj29 = obj28;
				bool flag12 = obj28 == null;
				text = null;
				if (flag12)
				{
					goto IL_071e;
				}
				// not recovered: Unmanaged memory load: [v205 @ X8_v38+10]
				bool flag13 = (nint)0 == 0;
				text = null;
				if (!flag13)
				{
					// not recovered: Method not found @23A211C
					// not recovered: Method not found @2380FC0
					object obj31 = default;
					object obj30 = obj31 & 1;
					bool flag14 = obj30 == null;
					TaskAwaiter<System.__Canon> awaiter4 = default;
					taskAwaiter = awaiter4;
					if (!flag14)
					{
						goto IL_048b;
					}
					_003C_003E1__state = 2;
					object obj32 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 40));
					obj32 = awaiter4;
					// not recovered: Method not found @1833880
					AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder3 = (AsyncTaskMethodBuilder<System.__Canon>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder3)->AwaitUnsafeOnCompleted(ref awaiter4, ref this);
					return;
				}
				goto IL_072c;
			}
			_003C_003Eu__1 = (TaskAwaiter<HorizonStatus>)0;
			_003C_003E1__state = -1;
			taskAwaiter = (TaskAwaiter<System.__Canon>)_003C_003Eu__1;
			goto IL_0930;
			IL_072c:
			NullReferenceException ex = new NullReferenceException();
			goto IL_073a;
			IL_071e:
			NullReferenceException ex2 = new NullReferenceException();
			goto IL_072c;
			IL_00c1:
			System.__Canon result3 = result2;
			goto IL_04cb;
			IL_0748:
			NullReferenceException ex3 = new NullReferenceException();
			goto IL_0756;
			IL_0780:
			NullReferenceException ex4 = new NullReferenceException();
			goto IL_078e;
			IL_078e:
			NullReferenceException ex5 = new NullReferenceException();
			goto IL_079c;
			IL_079c:
			NullReferenceException ex6 = new NullReferenceException();
			goto IL_07aa;
			IL_07aa:
			NullReferenceException ex7 = new NullReferenceException();
			goto IL_07b8;
			IL_073a:
			NullReferenceException ex8 = new NullReferenceException();
			goto IL_0748;
			IL_0756:
			NullReferenceException ex9 = new NullReferenceException();
			goto IL_0764;
			IL_0764:
			NullReferenceException ex10 = new NullReferenceException();
			goto IL_0772;
			IL_0930:
			result2 = taskAwaiter.GetResult();
			goto IL_00c1;
			IL_0772:
			NullReferenceException ex11 = new NullReferenceException();
			goto IL_0780;
			IL_07b8:
			NullReferenceException ex12 = new NullReferenceException();
			bool flag15 = (nint)text != 1;
			NullReferenceException ex13 = ex12;
			if (!flag15)
			{
				// not recovered: Method not found @3AE3D70
				// not recovered: Unmanaged memory load: [3CD4FE8]
				object obj33 = 0;
				object obj35 = default;
				object obj34 = obj35;
				// not recovered: Method not found @1834088
				object obj37 = default;
				object obj36 = obj37 & 1;
				if (obj36 != null)
				{
					object obj38 = 0;
					object obj40 = default;
					object obj39 = (object)(&obj40);
					object obj41 = 0;
					// not recovered: Method not found @3AE3D80
					_003C_003E1__state = -2;
					AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder4 = (AsyncTaskMethodBuilder<System.__Canon>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					// not recovered: Method not found @18338E0
					// not recovered: Method not found @18338E0
					// not recovered: Unmanaged memory load: [v788 @ X20_v13+v338 @ X22_v5*8]
					((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder4)->SetException((Exception)0);
					return;
				}
				// not recovered: Method not found @3AE3E10
				object obj42 = obj35;
				text = (string)(61775872 + 568);
				// not recovered: Method not found @3AE3E20
				// not recovered: Method not found @3AE3D80
				nint num = 0;
				NullReferenceException ex14 = default;
				ex13 = ex14;
			}
			// not recovered: Method not found @1924FDC
			// not recovered: Method not found @15D4904
			return;
			IL_048b:
			System.__Canon result4 = taskAwaiter.GetResult();
			if (result4 != null)
			{
				((HorizonStatus)(object)result4).ThrowIfError();
				result3 = result4;
				goto IL_04cb;
			}
			NullReferenceException ex15 = new NullReferenceException();
			text = null;
			goto IL_071e;
			IL_04cb:
			_003C_003E1__state = -2;
			AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder5 = (AsyncTaskMethodBuilder<System.__Canon>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder5)->SetResult(result3);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x6000058")]
		[Address(RVA = "0x2F62BDC", Offset = "0x2F5EBDC", Length = "0x68")]
		private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			// not recovered: Method not found @22DEB70
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[Token(Token = "0x400000D")]
	private static TaskCompletionSource<HorizonStatus> initTaskCompletionSource;

	[Token(Token = "0x400000E")]
	private static HorizonStatus initStatus;

	[Token(Token = "0x400000F")]
	private static ulong globalSessionID;

	[Token(Token = "0x4000010")]
	private static AndroidJavaObject javaBridge;

	[Token(Token = "0x600004A")]
	[Address(RVA = "0x2F60004", Offset = "0x2F5C004", Length = "0x5A4")]
	public static HorizonStatus Initialize(string AppID)
	{
		// not recovered: Unmanaged memory load: [3CF0450]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v47 @ X8_v3+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v48 @ X8_v4+8]
		HorizonStatus horizonStatus = (HorizonStatus)0;
		// not recovered: Unmanaged memory load: [v48 @ X8_v4+8]
		string text;
		ArgumentNullException ex3 = default;
		string text4;
		ArgumentNullException ex2 = default;
		string text3;
		NullReferenceException ex = default;
		string text2;
		if ((nint)0 == 0 || horizonStatus.code != 0)
		{
			// not recovered: Unmanaged memory load: [3CD4F18]
			object obj4 = 0;
			object className = default;
			AndroidJavaClass androidJavaClass = new AndroidJavaClass((string)className);
			// not recovered: Unmanaged memory load: [3CD4F88]
			className = 0;
			text = (string)className;
			bool flag = androidJavaClass == null;
			object[] array = null;
			if (!flag)
			{
				// not recovered: Unmanaged memory load: [3CD4FD8]
				object fieldName = 0;
				System.__Canon _Canon = androidJavaClass.GetStatic<System.__Canon>((string)fieldName);
				// not recovered: Unmanaged memory load: [3CD4F50]
				object obj5 = 0;
				object obj6 = obj5;
				// not recovered: Unmanaged memory load: [v238 @ X21_v16+38]
				object obj7 = 0;
				// not recovered: Unmanaged memory load: [v238 @ X21_v16+38]
				bool flag2 = (nint)0 == 0;
				object obj8 = !flag2;
				if (obj8 == null)
				{
					throw new ArgumentNullException();
				}
				object obj9 = obj7;
				// not recovered: Unmanaged memory load: [3CD7348]
				object obj10 = 0;
				// not recovered: Unmanaged memory load: [v305 @ X0_v79+98]
				object obj11 = 0;
				object className2 = default;
				AndroidJavaObject androidJavaObject = new AndroidJavaObject((string)className2, (object[])obj11);
				// not recovered: Unmanaged memory load: [3D2D898]
				className2 = 0;
				object obj12 = obj;
				// not recovered: Unmanaged memory load: [v368 @ X8_v45+98]
				object obj13 = 0;
				// not recovered: Unmanaged memory load: [v368 @ X8_v45+98]
				object obj14 = (nint)0 + (nint)24;
				// not recovered: Method not found @1833880
				// not recovered: Unmanaged memory load: [3CD4F58]
				object obj15 = 0;
				// not recovered: Unknown call target operand: "SzArrayNew"
				object[] array2 = default;
				bool flag3 = array2 == null;
				object obj16 = 0;
				array = (object[])obj11;
				text = (string)2;
				if (flag3)
				{
					goto IL_0728;
				}
				bool flag4 = _Canon == null;
				text = (string)2;
				if (!flag4)
				{
					nint num = (nint)array2;
					// not recovered: Unmanaged memory load: [v422 @ X8_v77 (Il2CppClass<System.Object[]>)+40]
					text = (string)0;
					// not recovered: Method not found @1833984
					bool flag5 = ex == null;
					obj16 = 0;
					array = (object[])obj11;
					// not recovered: Unmanaged memory load: [v422 @ X8_v77 (Il2CppClass<System.Object[]>)+40]
					text2 = (string)0;
					if (flag5)
					{
						goto IL_0776;
					}
				}
				bool flag6 = array2.Length == 0;
				obj16 = 0;
				array = (object[])obj11;
				if (flag6)
				{
					goto IL_0736;
				}
				object obj17 = array2 + 32;
				obj17 = _Canon;
				// not recovered: Method not found @1833880
				bool flag7 = AppID == null;
				text = (string)(object)_Canon;
				if (!flag7)
				{
					nint num2 = (nint)array2;
					// not recovered: Unmanaged memory load: [v453 @ X8_v76 (Il2CppClass<System.Object[]>)+40]
					text = (string)0;
					// not recovered: Method not found @1833984
					bool flag8 = ex2 == null;
					obj16 = 0;
					array = (object[])obj11;
					// not recovered: Unmanaged memory load: [v453 @ X8_v76 (Il2CppClass<System.Object[]>)+40]
					text3 = (string)0;
					if (flag8)
					{
						goto IL_0793;
					}
				}
				object obj18 = array2.Length & 0xFFFFFFFEL;
				bool flag9 = obj18 == null;
				obj16 = 0;
				array = (object[])obj11;
				if (flag9)
				{
					goto IL_0744;
				}
				object obj19 = array2 + 40;
				obj19 = AppID;
				// not recovered: Method not found @1833880
				object className3 = default;
				AndroidJavaObject androidJavaObject2 = new AndroidJavaObject((string)className3, array2);
				// not recovered: Unmanaged memory load: [3D2D890]
				className3 = 0;
				object obj20 = obj;
				// not recovered: Unmanaged memory load: [v554 @ X8_v53+98]
				object obj21 = 0;
				// not recovered: Unknown call target operand: "SzArrayNew"
				object[] array3 = default;
				bool flag10 = array3 == null;
				text = (string)1;
				if (!flag10)
				{
					bool flag11 = androidJavaObject2 == null;
					text = (string)1;
					if (!flag11)
					{
						nint num3 = (nint)array3;
						// not recovered: Unmanaged memory load: [v489 @ X8_v75 (Il2CppClass<System.Object[]>)+40]
						text = (string)0;
						// not recovered: Method not found @1833984
						bool flag12 = ex3 == null;
						obj16 = 0;
						array = array2;
						// not recovered: Unmanaged memory load: [v489 @ X8_v75 (Il2CppClass<System.Object[]>)+40]
						text4 = (string)0;
						if (flag12)
						{
							goto IL_07b0;
						}
					}
					bool flag13 = array3.Length == 0;
					obj16 = 0;
					array = array2;
					if (flag13)
					{
						goto IL_0752;
					}
					object obj22 = array3 + 32;
					obj22 = androidJavaObject2;
					// not recovered: Method not found @1833880
					// not recovered: Unmanaged memory load: [v556 @ X8_v54+18]
					bool flag14 = (nint)0 == 0;
					text = (string)(object)androidJavaObject2;
					if (!flag14)
					{
						// not recovered: Unmanaged memory load: [3D30720]
						object obj23 = 0;
						text = (string)obj23;
						// not recovered: Unmanaged memory load: [v556 @ X8_v54+18]
						((AndroidJavaObject)0).Call((string)obj23, array3);
						object obj24 = obj;
						object obj25 = obj5;
						// not recovered: Unmanaged memory load: [v632 @ X8_v60+98]
						object obj26 = 0;
						// not recovered: Unmanaged memory load: [v397 @ X20_v23+38]
						object obj27 = 0;
						// not recovered: Unmanaged memory load: [v397 @ X20_v23+38]
						bool flag15 = (nint)0 == 0;
						object obj28 = !flag15;
						if (obj28 == null)
						{
							throw new ArgumentNullException();
						}
						object obj29 = obj27;
						// not recovered: Unmanaged memory load: [v383 @ X9_v20+18]
						bool flag16 = (nint)0 == 0;
						obj16 = 0;
						array = array3;
						if (flag16)
						{
							goto IL_0760;
						}
						// not recovered: Unmanaged memory load: [3D2D2C8]
						object methodName = 0;
						// not recovered: Unmanaged memory load: [3CD4F30]
						object obj30 = 0;
						// not recovered: Unmanaged memory load: [v389 @ X0_v107+98]
						object obj31 = 0;
						obj16 = obj30;
						// not recovered: Unmanaged memory load: [v383 @ X9_v20+18]
						long num4 = ((AndroidJavaObject)0).Call<long>((string)methodName, (object[])obj31);
						object obj32 = obj;
						// not recovered: Unmanaged memory load: [3CF2368]
						object obj33 = 0;
						// not recovered: Unmanaged memory load: [v670 @ X8_v67+98]
						object obj34 = 0;
						object obj35 = new object();
						// not recovered: Unmanaged memory load: [3D20DC8]
						object obj36 = 0;
						object obj37 = obj35 + 24;
						obj37 = obj36;
						_ = 0;
						// not recovered: Method not found @1833880
						object obj38 = obj;
						// not recovered: Unmanaged memory load: [v698 @ X8_v71+98]
						object obj39 = 0;
						// not recovered: Unmanaged memory load: [v698 @ X8_v71+98]
						object obj40 = (nint)0 + (nint)8;
						// not recovered: Method not found @1833880
						array = (object[])obj31;
						object obj41 = obj35;
						object obj42 = obj35;
						object obj43 = obj;
						// not recovered: Unmanaged memory load: [v713 @ X8_v32+98]
						object obj44 = 0;
						// not recovered: Unmanaged memory load: [v616 @ X8_v33+8]
						if ((nint)0 != 0)
						{
							// not recovered: Unmanaged memory load: [v616 @ X8_v33+8]
							((HorizonStatus)0).ThrowIfError();
							object obj45 = obj;
							// not recovered: Unmanaged memory load: [v715 @ X8_v34+98]
							object obj46 = 0;
							// not recovered: Unmanaged memory load: [v117 @ X8_v35+8]
							horizonStatus = (HorizonStatus)0;
							goto IL_0a45;
						}
						throw new NullReferenceException();
					}
				}
				NullReferenceException ex4 = new NullReferenceException();
				obj16 = 0;
				array = array2;
			}
			NullReferenceException ex5 = new NullReferenceException();
			goto IL_0728;
		}
		goto IL_0a45;
		IL_0a45:
		return horizonStatus;
		IL_0744:
		IndexOutOfRangeException ex6 = new IndexOutOfRangeException();
		goto IL_0752;
		IL_0793:
		// not recovered: Method not found @1833D8C
		ex3 = new ArgumentNullException();
		text4 = null;
		goto IL_07b0;
		IL_07b0:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex7 = new ArgumentNullException();
		object obj47 = 0;
		ArgumentNullException ex8 = ex7;
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		HorizonStatus result = default;
		return result;
		IL_0776:
		// not recovered: Method not found @1833D8C
		ex2 = new ArgumentNullException();
		text3 = null;
		goto IL_0793;
		IL_0728:
		NullReferenceException ex9 = new NullReferenceException();
		goto IL_0736;
		IL_0760:
		ex = new NullReferenceException();
		text2 = text;
		goto IL_0776;
		IL_0736:
		IndexOutOfRangeException ex10 = new IndexOutOfRangeException();
		goto IL_0744;
		IL_0752:
		IndexOutOfRangeException ex11 = new IndexOutOfRangeException();
		goto IL_0760;
	}

	[AsyncStateMachine(typeof(_003CInitAsync_003Ed__5))]
	[Token(Token = "0x600004B")]
	[Address(RVA = "0x2F6091C", Offset = "0x2F5C91C", Length = "0xDC")]
	public unsafe static Task<HorizonStatus> InitAsync(string AppID)
	{
		// not recovered: Method not found @22DEB64
		_003CInitAsync_003Ed__5 stateMachine = default;
		object obj = (nint)(&stateMachine) | (nint)8;
		// not recovered: Method not found @1833880
		object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref stateMachine, 32));
		// not recovered: Method not found @1833880
		AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder = (AsyncTaskMethodBuilder<System.__Canon>)((nint)(&stateMachine) | (nint)8);
		((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder)->Start(ref stateMachine);
		AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder<System.__Canon>)((nint)(&stateMachine) | (nint)8);
		return (Task<HorizonStatus>)(object)((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder2)->Task;
	}

	[Token(Token = "0x600004C")]
	[Address(RVA = "0x2F609F8", Offset = "0x2F5C9F8", Length = "0x48")]
	public static ulong GlobalSession()
	{
		// not recovered: Unmanaged memory load: [3CF0450]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v35 @ X8_v3+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v38 @ X8_v4+10]
		return 0uL;
	}

	[Token(Token = "0x600004D")]
	[Address(RVA = "0x2F60A40", Offset = "0x2F5CA40", Length = "0x48")]
	public static int GetResponseCount()
	{
		// not recovered: Unmanaged memory load: [3CF0450]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v35 @ X8_v3+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v38 @ X8_v4+10]
		return GetMessageCount(0uL);
	}

	[Token(Token = "0x600004E")]
	[Address(RVA = "0x2F60A88", Offset = "0x2F5CA88", Length = "0x288")]
	public unsafe static int GetMessageCount(ulong sessionID)
	{
		// not recovered: Unmanaged memory load: [3CF0450]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v41 @ X8_v3+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v43 @ X8_v4+18]
		if ((nint)0 != 0)
		{
			// not recovered: Unmanaged memory load: [3CD4F58]
			object obj4 = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			// not recovered: Unmanaged memory load: [3CD8310]
			object obj5 = 0;
			// not recovered: Method not found @1833988
			object[] array = default;
			object obj7;
			ulong num = default;
			IndexOutOfRangeException ex = default;
			object obj8;
			if (array != null)
			{
				object obj6 = default;
				bool flag = obj6 == null;
				obj7 = (object)(&num);
				if (!flag)
				{
					nint num2 = (nint)array;
					// not recovered: Unmanaged memory load: [v116 @ X8_v31 (Il2CppClass<System.Object[]>)+40]
					obj7 = 0;
					// not recovered: Method not found @1833984
					bool flag2 = ex == null;
					// not recovered: Unmanaged memory load: [v116 @ X8_v31 (Il2CppClass<System.Object[]>)+40]
					obj8 = 0;
					if (flag2)
					{
						goto IL_01b2;
					}
				}
				if (array.Length != 0)
				{
					object obj9 = array + 32;
					obj9 = obj6;
					// not recovered: Method not found @1833880
					// not recovered: Unmanaged memory load: [3D2D2D8]
					object methodName = 0;
					// not recovered: Unmanaged memory load: [v43 @ X8_v4+18]
					return ((AndroidJavaObject)0).Call<int>((string)methodName, array);
				}
			}
			else
			{
				NullReferenceException ex2 = new NullReferenceException();
				obj7 = (object)(&num);
			}
			ex = new IndexOutOfRangeException();
			obj8 = obj7;
			goto IL_01b2;
		}
		// not recovered: Unmanaged memory load: [3D21EE8]
		object message = 0;
		Debug.LogError(message);
		return -1;
		IL_01b2:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex3 = new ArgumentNullException();
		object obj10 = 0;
		ArgumentNullException ex4 = ex3;
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		int result = default;
		return result;
	}

	[Token(Token = "0x600004F")]
	[Address(RVA = "0x2F60D10", Offset = "0x2F5CD10", Length = "0x3D4")]
	public unsafe static ulong MakeRequest(string module, string requestName, int apiVersion, string requestData, int cookie)
	{
		// not recovered: Unmanaged memory load: [3CF0450]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v51 @ X8_v3+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v53 @ X8_v4+18]
		string text;
		ArgumentNullException ex2 = default;
		string text3;
		ArgumentNullException ex5 = default;
		string text7;
		IndexOutOfRangeException ex = default;
		string text2;
		ArgumentNullException ex4 = default;
		string text6;
		ArgumentNullException ex3 = default;
		string text5;
		int num2;
		if ((nint)0 != 0)
		{
			// not recovered: Unmanaged memory load: [3CD4F58]
			object obj4 = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			object[] array = default;
			if (array != null)
			{
				bool flag = module == null;
				text = (string)5;
				if (!flag)
				{
					nint num = (nint)array;
					// not recovered: Unmanaged memory load: [v93 @ X8_v49 (Il2CppClass<System.Object[]>)+40]
					text = (string)0;
					// not recovered: Method not found @1833984
					bool flag2 = ex == null;
					// not recovered: Unmanaged memory load: [v93 @ X8_v49 (Il2CppClass<System.Object[]>)+40]
					text2 = (string)0;
					num2 = cookie;
					if (flag2)
					{
						goto IL_05a7;
					}
				}
				if (array.Length != 0)
				{
					object obj5 = array + 32;
					obj5 = module;
					// not recovered: Method not found @1833880
					bool flag3 = requestName == null;
					text = module;
					if (!flag3)
					{
						nint num3 = (nint)array;
						// not recovered: Unmanaged memory load: [v316 @ X8_v48 (Il2CppClass<System.Object[]>)+40]
						text = (string)0;
						// not recovered: Method not found @1833984
						bool flag4 = ex2 == null;
						// not recovered: Unmanaged memory load: [v316 @ X8_v48 (Il2CppClass<System.Object[]>)+40]
						text3 = (string)0;
						num2 = cookie;
						if (flag4)
						{
							goto IL_05c4;
						}
					}
					object obj6 = array.Length & 0xFFFFFFFEL;
					if (obj6 == null)
					{
						goto IL_055f;
					}
					object obj7 = array + 40;
					obj7 = requestName;
					// not recovered: Method not found @1833880
					// not recovered: Unmanaged memory load: [3CD4FE0]
					object obj8 = 0;
					// not recovered: Method not found @1833988
					string text4 = default;
					bool flag5 = text4 == null;
					int num4 = default;
					text = (string)(&num4);
					if (!flag5)
					{
						nint num5 = (nint)array;
						// not recovered: Unmanaged memory load: [v401 @ X8_v47 (Il2CppClass<System.Object[]>)+40]
						text = (string)0;
						// not recovered: Method not found @1833984
						bool flag6 = ex3 == null;
						// not recovered: Unmanaged memory load: [v401 @ X8_v47 (Il2CppClass<System.Object[]>)+40]
						text5 = (string)0;
						num2 = cookie;
						if (flag6)
						{
							goto IL_05e1;
						}
					}
					bool flag7 = array.Length < 2;
					object obj9 = !flag7;
					object obj10 = array.Length - 2;
					bool flag8 = obj10 == null;
					object obj11 = ~obj9;
					object obj12 = obj11 | flag8;
					if (obj12 != null)
					{
						goto IL_056d;
					}
					object obj13 = array + 48;
					obj13 = text4;
					// not recovered: Method not found @1833880
					bool flag9 = requestData == null;
					text = text4;
					if (!flag9)
					{
						nint num6 = (nint)array;
						// not recovered: Unmanaged memory load: [v431 @ X8_v46 (Il2CppClass<System.Object[]>)+40]
						text = (string)0;
						// not recovered: Method not found @1833984
						bool flag10 = ex4 == null;
						// not recovered: Unmanaged memory load: [v431 @ X8_v46 (Il2CppClass<System.Object[]>)+40]
						text6 = (string)0;
						num2 = cookie;
						if (flag10)
						{
							goto IL_05fe;
						}
					}
					object obj14 = array.Length & 0xFFFFFFFCL;
					if (obj14 == null)
					{
						goto IL_057b;
					}
					object obj15 = array + 56;
					obj15 = requestData;
					// not recovered: Method not found @1833880
					// not recovered: Method not found @1833988
					int num7 = default;
					bool flag11 = num7 == 0;
					int num8 = default;
					text = (string)(&num8);
					if (!flag11)
					{
						nint num9 = (nint)array;
						// not recovered: Unmanaged memory load: [v457 @ X8_v45 (Il2CppClass<System.Object[]>)+40]
						text = (string)0;
						// not recovered: Method not found @1833984
						bool flag12 = ex5 == null;
						// not recovered: Unmanaged memory load: [v457 @ X8_v45 (Il2CppClass<System.Object[]>)+40]
						text7 = (string)0;
						num2 = num7;
						if (flag12)
						{
							goto IL_061b;
						}
					}
					bool flag13 = array.Length < 4;
					object obj16 = !flag13;
					object obj17 = array.Length - 4;
					bool flag14 = obj17 == null;
					object obj18 = ~obj16;
					object obj19 = obj18 | flag14;
					num2 = num7;
					if (obj19 == null)
					{
						object obj20 = array + 64;
						obj20 = num7;
						// not recovered: Method not found @1833880
						// not recovered: Unmanaged memory load: [3D2EA20]
						object methodName = 0;
						// not recovered: Unmanaged memory load: [v53 @ X8_v4+18]
						return (ulong)((AndroidJavaObject)0).Call<long>((string)methodName, array);
					}
					goto IL_0591;
				}
			}
			else
			{
				NullReferenceException ex6 = new NullReferenceException();
				text = (string)5;
			}
			IndexOutOfRangeException ex7 = new IndexOutOfRangeException();
			goto IL_055f;
		}
		// not recovered: Unmanaged memory load: [3D21EE8]
		object message = 0;
		Debug.LogError(message);
		return 0uL;
		IL_055f:
		IndexOutOfRangeException ex8 = new IndexOutOfRangeException();
		goto IL_056d;
		IL_05a7:
		// not recovered: Method not found @1833D8C
		ex2 = new ArgumentNullException();
		text3 = null;
		goto IL_05c4;
		IL_061b:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex9 = new ArgumentNullException();
		object obj21 = 0;
		ArgumentNullException ex10 = ex9;
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		ulong result = default;
		return result;
		IL_05fe:
		// not recovered: Method not found @1833D8C
		ex5 = new ArgumentNullException();
		text7 = null;
		goto IL_061b;
		IL_0591:
		ex = new IndexOutOfRangeException();
		text2 = text;
		goto IL_05a7;
		IL_056d:
		IndexOutOfRangeException ex11 = new IndexOutOfRangeException();
		goto IL_057b;
		IL_05e1:
		// not recovered: Method not found @1833D8C
		ex4 = new ArgumentNullException();
		text6 = null;
		goto IL_05fe;
		IL_05c4:
		// not recovered: Method not found @1833D8C
		ex3 = new ArgumentNullException();
		text5 = null;
		goto IL_05e1;
		IL_057b:
		IndexOutOfRangeException ex12 = new IndexOutOfRangeException();
		num2 = cookie;
		goto IL_0591;
	}

	[Token(Token = "0x6000050")]
	[Address(RVA = "0x2F610E4", Offset = "0x2F5D0E4", Length = "0x3D4")]
	public unsafe static ulong MakeSession(string module, string requestName, int apiVersion, string requestData, int cookie)
	{
		// not recovered: Unmanaged memory load: [3CF0450]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v51 @ X8_v3+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v53 @ X8_v4+18]
		string text;
		ArgumentNullException ex2 = default;
		string text3;
		ArgumentNullException ex5 = default;
		string text7;
		IndexOutOfRangeException ex = default;
		string text2;
		ArgumentNullException ex4 = default;
		string text6;
		ArgumentNullException ex3 = default;
		string text5;
		int num2;
		if ((nint)0 != 0)
		{
			// not recovered: Unmanaged memory load: [3CD4F58]
			object obj4 = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			object[] array = default;
			if (array != null)
			{
				bool flag = module == null;
				text = (string)5;
				if (!flag)
				{
					nint num = (nint)array;
					// not recovered: Unmanaged memory load: [v93 @ X8_v49 (Il2CppClass<System.Object[]>)+40]
					text = (string)0;
					// not recovered: Method not found @1833984
					bool flag2 = ex == null;
					// not recovered: Unmanaged memory load: [v93 @ X8_v49 (Il2CppClass<System.Object[]>)+40]
					text2 = (string)0;
					num2 = cookie;
					if (flag2)
					{
						goto IL_05a7;
					}
				}
				if (array.Length != 0)
				{
					object obj5 = array + 32;
					obj5 = module;
					// not recovered: Method not found @1833880
					bool flag3 = requestName == null;
					text = module;
					if (!flag3)
					{
						nint num3 = (nint)array;
						// not recovered: Unmanaged memory load: [v316 @ X8_v48 (Il2CppClass<System.Object[]>)+40]
						text = (string)0;
						// not recovered: Method not found @1833984
						bool flag4 = ex2 == null;
						// not recovered: Unmanaged memory load: [v316 @ X8_v48 (Il2CppClass<System.Object[]>)+40]
						text3 = (string)0;
						num2 = cookie;
						if (flag4)
						{
							goto IL_05c4;
						}
					}
					object obj6 = array.Length & 0xFFFFFFFEL;
					if (obj6 == null)
					{
						goto IL_055f;
					}
					object obj7 = array + 40;
					obj7 = requestName;
					// not recovered: Method not found @1833880
					// not recovered: Unmanaged memory load: [3CD4FE0]
					object obj8 = 0;
					// not recovered: Method not found @1833988
					string text4 = default;
					bool flag5 = text4 == null;
					int num4 = default;
					text = (string)(&num4);
					if (!flag5)
					{
						nint num5 = (nint)array;
						// not recovered: Unmanaged memory load: [v401 @ X8_v47 (Il2CppClass<System.Object[]>)+40]
						text = (string)0;
						// not recovered: Method not found @1833984
						bool flag6 = ex3 == null;
						// not recovered: Unmanaged memory load: [v401 @ X8_v47 (Il2CppClass<System.Object[]>)+40]
						text5 = (string)0;
						num2 = cookie;
						if (flag6)
						{
							goto IL_05e1;
						}
					}
					bool flag7 = array.Length < 2;
					object obj9 = !flag7;
					object obj10 = array.Length - 2;
					bool flag8 = obj10 == null;
					object obj11 = ~obj9;
					object obj12 = obj11 | flag8;
					if (obj12 != null)
					{
						goto IL_056d;
					}
					object obj13 = array + 48;
					obj13 = text4;
					// not recovered: Method not found @1833880
					bool flag9 = requestData == null;
					text = text4;
					if (!flag9)
					{
						nint num6 = (nint)array;
						// not recovered: Unmanaged memory load: [v431 @ X8_v46 (Il2CppClass<System.Object[]>)+40]
						text = (string)0;
						// not recovered: Method not found @1833984
						bool flag10 = ex4 == null;
						// not recovered: Unmanaged memory load: [v431 @ X8_v46 (Il2CppClass<System.Object[]>)+40]
						text6 = (string)0;
						num2 = cookie;
						if (flag10)
						{
							goto IL_05fe;
						}
					}
					object obj14 = array.Length & 0xFFFFFFFCL;
					if (obj14 == null)
					{
						goto IL_057b;
					}
					object obj15 = array + 56;
					obj15 = requestData;
					// not recovered: Method not found @1833880
					// not recovered: Method not found @1833988
					int num7 = default;
					bool flag11 = num7 == 0;
					int num8 = default;
					text = (string)(&num8);
					if (!flag11)
					{
						nint num9 = (nint)array;
						// not recovered: Unmanaged memory load: [v457 @ X8_v45 (Il2CppClass<System.Object[]>)+40]
						text = (string)0;
						// not recovered: Method not found @1833984
						bool flag12 = ex5 == null;
						// not recovered: Unmanaged memory load: [v457 @ X8_v45 (Il2CppClass<System.Object[]>)+40]
						text7 = (string)0;
						num2 = num7;
						if (flag12)
						{
							goto IL_061b;
						}
					}
					bool flag13 = array.Length < 4;
					object obj16 = !flag13;
					object obj17 = array.Length - 4;
					bool flag14 = obj17 == null;
					object obj18 = ~obj16;
					object obj19 = obj18 | flag14;
					num2 = num7;
					if (obj19 == null)
					{
						object obj20 = array + 64;
						obj20 = num7;
						// not recovered: Method not found @1833880
						// not recovered: Unmanaged memory load: [3D2EA28]
						object methodName = 0;
						// not recovered: Unmanaged memory load: [v53 @ X8_v4+18]
						return (ulong)((AndroidJavaObject)0).Call<long>((string)methodName, array);
					}
					goto IL_0591;
				}
			}
			else
			{
				NullReferenceException ex6 = new NullReferenceException();
				text = (string)5;
			}
			IndexOutOfRangeException ex7 = new IndexOutOfRangeException();
			goto IL_055f;
		}
		// not recovered: Unmanaged memory load: [3D21EE8]
		object message = 0;
		Debug.LogError(message);
		return 0uL;
		IL_055f:
		IndexOutOfRangeException ex8 = new IndexOutOfRangeException();
		goto IL_056d;
		IL_05a7:
		// not recovered: Method not found @1833D8C
		ex2 = new ArgumentNullException();
		text3 = null;
		goto IL_05c4;
		IL_061b:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex9 = new ArgumentNullException();
		object obj21 = 0;
		ArgumentNullException ex10 = ex9;
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		ulong result = default;
		return result;
		IL_05fe:
		// not recovered: Method not found @1833D8C
		ex5 = new ArgumentNullException();
		text7 = null;
		goto IL_061b;
		IL_0591:
		ex = new IndexOutOfRangeException();
		text2 = text;
		goto IL_05a7;
		IL_056d:
		IndexOutOfRangeException ex11 = new IndexOutOfRangeException();
		goto IL_057b;
		IL_05e1:
		// not recovered: Method not found @1833D8C
		ex4 = new ArgumentNullException();
		text6 = null;
		goto IL_05fe;
		IL_05c4:
		// not recovered: Method not found @1833D8C
		ex3 = new ArgumentNullException();
		text5 = null;
		goto IL_05e1;
		IL_057b:
		IndexOutOfRangeException ex12 = new IndexOutOfRangeException();
		num2 = cookie;
		goto IL_0591;
	}

	[Token(Token = "0x6000051")]
	[Address(RVA = "0x2F614B8", Offset = "0x2F5D4B8", Length = "0x26C")]
	public unsafe static void StopSession(ulong sessionID)
	{
		// not recovered: Unmanaged memory load: [3CF0450]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v41 @ X8_v3+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v43 @ X8_v4+18]
		if ((nint)0 != 0)
		{
			// not recovered: Unmanaged memory load: [3CD4F58]
			object obj4 = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			// not recovered: Unmanaged memory load: [3CD8310]
			object obj5 = 0;
			// not recovered: Method not found @1833988
			object[] array = default;
			object obj7;
			ulong num = default;
			IndexOutOfRangeException ex = default;
			object obj8;
			if (array != null)
			{
				object obj6 = default;
				bool flag = obj6 == null;
				obj7 = (object)(&num);
				if (!flag)
				{
					nint num2 = (nint)array;
					// not recovered: Unmanaged memory load: [v161 @ X8_v31 (Il2CppClass<System.Object[]>)+40]
					obj7 = 0;
					// not recovered: Method not found @1833984
					bool flag2 = ex == null;
					// not recovered: Unmanaged memory load: [v161 @ X8_v31 (Il2CppClass<System.Object[]>)+40]
					obj8 = 0;
					if (flag2)
					{
						goto IL_01a1;
					}
				}
				if (array.Length != 0)
				{
					object obj9 = array + 32;
					obj9 = obj6;
					// not recovered: Method not found @1833880
					// not recovered: Unmanaged memory load: [3D30C60]
					object methodName = 0;
					// not recovered: Unmanaged memory load: [v43 @ X8_v4+18]
					((AndroidJavaObject)0).Call((string)methodName, array);
					return;
				}
			}
			else
			{
				NullReferenceException ex2 = new NullReferenceException();
				obj7 = (object)(&num);
			}
			ex = new IndexOutOfRangeException();
			obj8 = obj7;
			goto IL_01a1;
		}
		// not recovered: Unmanaged memory load: [3D21EE8]
		object message = 0;
		Debug.LogError(message);
		return;
		IL_01a1:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex3 = new ArgumentNullException();
		object obj10 = 0;
		ArgumentNullException ex4 = ex3;
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
	}

	[Token(Token = "0x6000052")]
	[Address(RVA = "0x2F61724", Offset = "0x2F5D724", Length = "0x50")]
	public static Message PopResponse(bool yield)
	{
		// not recovered: Unmanaged memory load: [3CF0450]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v38 @ X8_v3+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v42 @ X8_v4+10]
		return PopMessage(0uL, yield);
	}

	[Token(Token = "0x6000053")]
	[Address(RVA = "0x2F61774", Offset = "0x2F5D774", Length = "0x6F8")]
	public unsafe static Message PopMessage(ulong sessionID, bool yield)
	{
		// not recovered: Unmanaged memory load: [3CF2368]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3D2FBD0]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CF3A90]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CD4A78]
		System.__Canon _Canon = (System.__Canon)0;
		// not recovered: Unmanaged memory load: [3CF0450]
		object obj4 = 0;
		object obj5 = new object();
		_ = 100;
		object obj6 = obj5 + 24;
		obj6 = obj2;
		// not recovered: Method not found @1833880
		Message message = new Message(18446744073709551615uL, sessionID, -1, (string)(object)_Canon, (HorizonStatus)obj5);
		string text = (string)(object)_Canon;
		object obj7 = obj4;
		// not recovered: Unmanaged memory load: [v97 @ X8_v4+98]
		object obj8 = 0;
		// not recovered: Unmanaged memory load: [v98 @ X8_v5+18]
		AndroidJavaObject androidJavaObject = (AndroidJavaObject)0;
		// not recovered: Unmanaged memory load: [v98 @ X8_v5+18]
		object obj11;
		ulong num = default;
		AndroidJavaObject androidJavaObject2 = default;
		object obj21 = default;
		NullReferenceException ex3 = default;
		object obj32;
		ulong num9;
		object obj33;
		Message result;
		object message4;
		string text2;
		IndexOutOfRangeException ex = default;
		object obj12;
		ArgumentNullException ex2 = default;
		object obj15;
		HorizonStatus horizonStatus;
		int num5;
		ulong num6;
		if ((nint)0 != 0)
		{
			// not recovered: Unmanaged memory load: [3CD4F58]
			object obj9 = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			// not recovered: Unmanaged memory load: [3CD8310]
			object obj10 = 0;
			// not recovered: Method not found @1833988
			object[] array = default;
			if (array != null)
			{
				System.__Canon _Canon2 = default;
				bool flag = _Canon2 == null;
				obj11 = (object)(&num);
				if (!flag)
				{
					nint num2 = (nint)array;
					// not recovered: Unmanaged memory load: [v272 @ X8_v77 (Il2CppClass<System.Object[]>)+40]
					obj11 = 0;
					// not recovered: Method not found @1833984
					bool flag2 = ex == null;
					// not recovered: Unmanaged memory load: [v272 @ X8_v77 (Il2CppClass<System.Object[]>)+40]
					obj12 = 0;
					_Canon = _Canon2;
					if (flag2)
					{
						goto IL_07da;
					}
				}
				bool flag3 = array.Length == 0;
				_Canon = _Canon2;
				if (!flag3)
				{
					object obj13 = array + 32;
					obj13 = _Canon2;
					// not recovered: Method not found @1833880
					// not recovered: Unmanaged memory load: [3CDA688]
					object obj14 = 0;
					// not recovered: Method not found @1833988
					bool flag5 = default;
					bool flag4 = !flag5;
					ulong num3 = default;
					obj11 = (object)(&num3);
					if (!flag4)
					{
						nint num4 = (nint)array;
						// not recovered: Unmanaged memory load: [v426 @ X8_v76 (Il2CppClass<System.Object[]>)+40]
						obj11 = 0;
						// not recovered: Method not found @1833984
						bool flag6 = ex2 == null;
						num3 = (ulong)(yield ? 1 : 0);
						// not recovered: Unmanaged memory load: [v426 @ X8_v76 (Il2CppClass<System.Object[]>)+40]
						obj15 = 0;
						_Canon = _Canon2;
						if (flag6)
						{
							goto IL_07fb;
						}
					}
					object obj16 = array.Length & 0xFFFFFFFEL;
					bool flag7 = obj16 == null;
					num3 = (ulong)(yield ? 1 : 0);
					_Canon = _Canon2;
					if (flag7)
					{
						goto IL_07c4;
					}
					object obj17 = array + 40;
					obj17 = flag5;
					// not recovered: Method not found @1833880
					// not recovered: Unmanaged memory load: [3CD4F20]
					object obj18 = 0;
					num5 = (int)obj18;
					System.__Canon _Canon3 = androidJavaObject.Call<System.__Canon>((string)obj2, array);
					if (_Canon3 != null)
					{
						// not recovered: Unmanaged memory load: [3D30080]
						object obj19 = 0;
						// not recovered: Unmanaged memory load: [3D03200]
						object obj20 = 0;
						text2 = (string)obj19;
						num6 = (ulong)(long)obj20;
						long num7 = ((AndroidJavaObject)(object)_Canon3).Get<long>((string)obj19);
						bool flag8 = androidJavaObject2 == null;
						obj21 = 0;
						ex3 = null;
						num3 = (ulong)(yield ? 1 : 0);
						num = (ulong)(nint)(&androidJavaObject2);
						horizonStatus = (HorizonStatus)obj5;
						object[] array2 = array;
						_Canon = _Canon2;
						if (flag8)
						{
							goto IL_0848;
						}
						// not recovered: Unmanaged memory load: [3D30BE0]
						object obj22 = 0;
						// not recovered: Unmanaged memory load: [3D031F8]
						array2 = (object[])0;
						text2 = (string)obj22;
						num6 = (ulong)(long)array2;
						// not recovered: Method not found @1DB2658
						bool flag9 = androidJavaObject2 == null;
						obj21 = 0;
						ex3 = null;
						num3 = (ulong)(yield ? 1 : 0);
						num = (ulong)(nint)(&androidJavaObject2);
						horizonStatus = (HorizonStatus)obj5;
						_Canon = _Canon2;
						if (flag9)
						{
							goto IL_0865;
						}
						// not recovered: Unmanaged memory load: [3D30BF0]
						object obj23 = 0;
						// not recovered: Unmanaged memory load: [3D03208]
						androidJavaObject = (AndroidJavaObject)0;
						text2 = (string)obj23;
						num6 = (ulong)(long)androidJavaObject;
						System.__Canon _Canon4 = androidJavaObject2.Get<System.__Canon>((string)obj23);
						bool flag10 = androidJavaObject2 == null;
						obj21 = 0;
						ex3 = null;
						num3 = (ulong)(yield ? 1 : 0);
						num = (ulong)(nint)(&androidJavaObject2);
						horizonStatus = (HorizonStatus)obj5;
						_Canon = _Canon4;
						if (flag10)
						{
							goto IL_0873;
						}
						// not recovered: Unmanaged memory load: [3CE7D60]
						object obj24 = 0;
						num6 = (ulong)(long)androidJavaObject;
						text2 = (string)obj24;
						System.__Canon _Canon5 = androidJavaObject2.Get<System.__Canon>((string)obj24);
						bool flag11 = androidJavaObject2 == null;
						obj21 = 0;
						ex3 = null;
						num3 = (ulong)(yield ? 1 : 0);
						num = (ulong)(nint)(&androidJavaObject2);
						horizonStatus = (HorizonStatus)obj5;
						_Canon = _Canon4;
						if (flag11)
						{
							goto IL_0881;
						}
						// not recovered: Unmanaged memory load: [3D2BEA0]
						object obj25 = 0;
						// not recovered: Method not found @1DB2658
						// not recovered: Unmanaged memory load: [3D22C10]
						object obj26 = 0;
						string message2 = (string)obj26 + (string)(object)_Canon5;
						Debug.Log(message2);
						bool flag12 = _Canon4 == null;
						object obj27 = !flag12;
						num3 = (ulong)(yield ? 1 : 0);
						object obj28 = 0;
						_Canon = _Canon4;
						if (obj27 == null)
						{
							// not recovered: Unmanaged memory load: [3CD9288]
							object obj29 = 0;
							// not recovered: Method not found @1833988
							// not recovered: Unmanaged memory load: [3D25968]
							object format = 0;
							object arg = default;
							string text3 = string.Format((string)format, arg);
							obj28 = 0;
							_Canon = (System.__Canon)(object)text3;
						}
						object obj30 = new object();
						object obj31 = obj30 + 24;
						obj31 = _Canon;
						// not recovered: Method not found @1833880
						int num8 = default;
						Message message3 = new Message((ulong)num7, sessionID, num8, (string)(object)_Canon5, (HorizonStatus)obj30);
						obj32 = 1;
						obj21 = 0;
						ex3 = null;
						num = (ulong)(nint)(&androidJavaObject2);
						horizonStatus = (HorizonStatus)obj30;
						num5 = num8;
						num6 = sessionID;
						text = (string)(object)_Canon5;
						num9 = (ulong)num7;
						obj33 = 0;
						result = message3;
						goto IL_0bcc;
					}
					// not recovered: Unmanaged memory load: [3D24DF0]
					message4 = 0;
					goto IL_0b6e;
				}
			}
			else
			{
				NullReferenceException ex4 = new NullReferenceException();
				obj11 = (object)(&num);
			}
			IndexOutOfRangeException ex5 = new IndexOutOfRangeException();
			goto IL_07c4;
		}
		// not recovered: Unmanaged memory load: [3D21EE8]
		message4 = 0;
		goto IL_0b6e;
		IL_0881:
		NullReferenceException ex6 = new NullReferenceException();
		object obj39 = default;
		object obj40;
		string text5;
		if ((nint)text2 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj32 = 1;
			obj21 = 1;
			num9 = (ulong)(long)text2;
			obj33 = 1;
			result = null;
		}
		else
		{
			if ((nint)text2 != 1)
			{
				// not recovered: Method not found @17E4154
				bool flag13 = (nint)text2 != 1;
				NullReferenceException ex7 = ex6;
				if (!flag13)
				{
					// not recovered: Method not found @3AE3D70
					// not recovered: Unmanaged memory load: [3CD4FE8]
					object obj34 = 0;
					string text4 = default;
					nint num10 = (nint)text4;
					text2 = (string)num10;
					// not recovered: Method not found @1834088
					object obj36 = default;
					object obj35 = obj36 & 1;
					bool flag14 = obj35 == null;
					text5 = text4;
					if (!flag14)
					{
						object obj37 = 0;
						object obj38 = (object)(&obj39);
						// not recovered: Method not found @3AE3D80
						obj32 = 1;
						obj40 = 0;
						goto IL_09dd;
					}
					// not recovered: Method not found @3AE3E10
					object obj41 = text5;
					text2 = (string)(61775872 + 568);
					// not recovered: Method not found @3AE3E20
					// not recovered: Method not found @3AE3D80
					num6 = 0uL;
					NullReferenceException ex8 = default;
					ex7 = ex8;
				}
				// not recovered: Method not found @1924FDC
				// not recovered: Method not found @15D4904
				Message result2 = default;
				return result2;
			}
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj32 = 1;
			object obj42 = default;
			ex3 = (NullReferenceException)obj42;
			num9 = (ulong)(long)text2;
			obj33 = 1;
			result = null;
		}
		goto IL_0bcc;
		IL_0bcc:
		bool flag15 = ((ulong*)num)->m_value == 0;
		text2 = (string)num9;
		if (!flag15)
		{
			((AndroidJavaObject)((ulong*)num)->m_value).Dispose();
			text2 = null;
		}
		bool flag16 = ex3 == null;
		object obj43 = !flag16;
		if (obj43 != null)
		{
			goto IL_083a;
		}
		bool flag17 = obj21 == null;
		object obj44 = !flag17;
		NullReferenceException ex9 = ex3;
		if (obj44 != null)
		{
			goto IL_0856;
		}
		if (obj33 == null)
		{
			goto IL_079b;
		}
		obj40 = -1;
		goto IL_09dd;
		IL_083a:
		OutOfMemoryException ex10 = new OutOfMemoryException();
		goto IL_0848;
		IL_09dd:
		object obj45 = (object)(&obj39);
		// not recovered: Unmanaged memory load: [v912 @ X21_v9+v917 @ X20_v10*8]
		object obj46 = 0;
		// not recovered: Method not found @16023F8
		object obj47 = obj46;
		// not recovered: Indirect call: [v942 @ X8_v25+180] (should have been resolved before IL gen)
		// not recovered: Method not found @18338E0
		string text7 = default;
		string text8 = default;
		string text6 = text7 + text8;
		// not recovered: Method not found @18338E0
		bool flag18 = obj32 == null;
		object obj48 = !flag18;
		if (obj48 == null)
		{
		}
		Debug.LogError(text6);
		num6 = 0uL;
		text2 = null;
		text5 = text6;
		throw new OutOfMemoryException();
		IL_079b:
		return result;
		IL_0848:
		ex9 = new NullReferenceException();
		goto IL_0856;
		IL_0b6e:
		Debug.LogError(message4);
		result = message;
		goto IL_079b;
		IL_0856:
		// not recovered: Method not found @186C100
		goto IL_0865;
		IL_0865:
		NullReferenceException ex11 = new NullReferenceException();
		goto IL_0873;
		IL_0873:
		NullReferenceException ex12 = new NullReferenceException();
		goto IL_0881;
		IL_07c4:
		ex = new IndexOutOfRangeException();
		obj12 = obj11;
		goto IL_07da;
		IL_07da:
		// not recovered: Method not found @1833D8C
		ex2 = new ArgumentNullException();
		obj15 = 0;
		goto IL_07fb;
		IL_07fb:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex13 = new ArgumentNullException();
		androidJavaObject2 = null;
		horizonStatus = (HorizonStatus)obj5;
		num5 = -1;
		num6 = sessionID;
		text2 = null;
		goto IL_083a;
	}

	[Token(Token = "0x6000054")]
	[Address(RVA = "0x2F61FB4", Offset = "0x2F5DFB4", Length = "0x8")]
	public AndroidClient()
	{
	}
}
