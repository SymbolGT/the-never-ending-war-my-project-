using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using UnityEngine;

namespace Deloadify;

[Token(Token = "0x200027E")]
internal static class Plugin
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	[Token(Token = "0x2000280")]
	private struct _003CRun_003Ed__1 : IAsyncStateMachine
	{
		[Token(Token = "0x40018E3")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x40018E4")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder<string> _003C_003Et__builder;

		[Token(Token = "0x40018E5")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		public string method;

		[Token(Token = "0x40018E6")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		public object[] values;

		[Token(Token = "0x40018E7")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x30")]
		public string name;

		[Token(Token = "0x40018E8")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x38")]
		private TaskAwaiter<string> _003C_003Eu__1;

		[Token(Token = "0x6001392")]
		[Address(RVA = "0x1A7F02C", Offset = "0x1A7B02C", Length = "0x5B8")]
		private unsafe void MoveNext()
		{
			TaskAwaiter<System.__Canon> taskAwaiter;
			string text3 = default;
			nint num;
			string text;
			object[] array;
			if (_003C_003E1__state != 0)
			{
				// not recovered: Unmanaged memory load: [3CD8F20]
				object obj = 0;
				object obj2 = new object();
				if (obj2 != null)
				{
					object obj3 = obj2 + 16;
					obj3 = method;
					// not recovered: Method not found @1833880
					array = values;
					object obj4 = obj2 + 24;
					obj4 = values;
					// not recovered: Method not found @1833880
					// not recovered: Unmanaged memory load: [3CD86F0]
					object obj5 = 0;
					object obj6 = obj5;
					// not recovered: Unmanaged memory load: [v274 @ X0_v89+98]
					object obj7 = 0;
					if (obj7 != null)
					{
						// not recovered: Unmanaged memory load: [3CD8F00]
						object obj8 = 0;
						text = (string)obj8;
						bool flag = ((Dictionary<System.__Canon, System.__Canon>)obj7).TryGetValue((System.__Canon)(object)name, out *(System.__Canon*)(obj2 + 32));
						bool flag2 = !flag;
						object obj9 = !flag2;
						if (obj9 == null)
						{
							object obj10 = obj5;
							// not recovered: Unmanaged memory load: [v318 @ X8_v49+98]
							object obj11 = 0;
							// not recovered: Unmanaged memory load: [3CD8F28]
							object obj12 = 0;
							string text2 = (string)obj12 + name;
							// not recovered: Unmanaged memory load: [3CD4F18]
							object obj13 = 0;
							AndroidJavaClass androidJavaClass = new AndroidJavaClass(text2);
							object obj14 = obj2 + 32;
							// not recovered: Method not found @1833880
							bool flag3 = obj11 == null;
							text3 = text2;
							num = 0;
							array = (object[])(object)androidJavaClass;
							if (flag3)
							{
								goto IL_0386;
							}
							((Dictionary<System.__Canon, System.__Canon>)obj11)[(System.__Canon)(object)name] = (System.__Canon)(object)androidJavaClass;
							text3 = text2;
						}
						// not recovered: Unmanaged memory load: [3CD7FB0]
						object obj15 = 0;
						object obj16 = default;
						Func<System.__Canon> function = new Func<System.__Canon>(obj2, (IntPtr)obj16);
						// not recovered: Unmanaged memory load: [3CD8F18]
						obj16 = 0;
						num = (nint)obj16;
						// not recovered: Unmanaged memory load: [3CD8F10]
						object obj17 = 0;
						array = (object[])obj17;
						Task<System.__Canon> task = Task.Run(function);
						bool flag4 = task == null;
						text = null;
						if (flag4)
						{
							goto IL_0378;
						}
						// not recovered: Method not found @23A211C
						// not recovered: Method not found @2380FC0
						object obj19 = default;
						object obj18 = obj19 & 1;
						bool flag5 = obj18 == null;
						object obj20 = !flag5;
						TaskAwaiter<System.__Canon> awaiter = default;
						taskAwaiter = awaiter;
						if (obj20 == null)
						{
							_003C_003E1__state = 0;
							object obj21 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 56));
							obj21 = awaiter;
							// not recovered: Method not found @1833880
							AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder = (AsyncTaskMethodBuilder<System.__Canon>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
							((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder)->AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_0722;
					}
				}
				else
				{
					NullReferenceException ex = new NullReferenceException();
					array = null;
				}
				NullReferenceException ex2 = new NullReferenceException();
				goto IL_0378;
			}
			_003C_003Eu__1 = (TaskAwaiter<string>)0;
			_003C_003E1__state = -1;
			taskAwaiter = (TaskAwaiter<System.__Canon>)_003C_003Eu__1;
			goto IL_0722;
			IL_0394:
			object[] array2;
			object obj28 = default;
			if ((nint)array2 == 1)
			{
				// not recovered: Method not found @3AE3D70
				// not recovered: Unmanaged memory load: [3CD4FE8]
				object obj22 = 0;
				object obj24 = default;
				object obj23 = obj24;
				// not recovered: Method not found @1834088
				object obj26 = default;
				object obj25 = obj26 & 1;
				if (obj25 != null)
				{
					object obj27 = (object)(&obj28);
					// not recovered: Method not found @3AE3D80
					_003C_003E1__state = -2;
					AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder<System.__Canon>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					// not recovered: Method not found @18338E0
					// not recovered: Method not found @18338E0
					// not recovered: Unmanaged memory load: [v434 @ X20_v18+v236 @ stack_-50_v7 (System.String)*8]
					((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder2)->SetException((Exception)0);
					return;
				}
				// not recovered: Method not found @3AE3E10
				object obj29 = obj24;
				object obj30 = 61775872 + 568;
				// not recovered: Method not found @3AE3E20
				num = 0;
				goto IL_05d6;
			}
			// not recovered: Method not found @1924FDC
			// not recovered: Method not found @15D4904
			return;
			IL_0386:
			NullReferenceException ex3 = new NullReferenceException();
			bool flag6 = (nint)array == 1;
			string text4 = null;
			array2 = array;
			NullReferenceException ex4 = ex3;
			object obj37 = default;
			if (flag6)
			{
				// not recovered: Method not found @3AE3D70
				// not recovered: Method not found @18338E0
				object obj32 = default;
				object obj31 = obj32;
				// not recovered: Method not found @1834088
				object obj34 = default;
				object obj33 = obj34 & 1;
				bool flag7 = obj33 == null;
				object obj35 = obj32;
				if (!flag7)
				{
					string text5 = null;
					object obj36 = (object)(&obj28);
					string text6 = null;
					// not recovered: Method not found @3AE3D80
					// not recovered: Unmanaged memory load: [v442 @ X20_v15+v443 @ X24_v7 (System.String)*8]
					obj37 = 0;
					// not recovered: Unmanaged memory load: [v442 @ X20_v15+v443 @ X24_v7 (System.String)*8]
					bool flag8 = (nint)0 == 0;
					object obj38 = !flag8;
					text3 = null;
					if (obj38 == null)
					{
						text3 = null;
						obj35 = (object)(&obj28);
						throw new NullReferenceException();
					}
				}
				else
				{
					// not recovered: Method not found @3AE3E10
					object obj39 = obj35;
					object obj40 = 61775872 + 568;
					// not recovered: Method not found @3AE3E20
					num = 0;
				}
				goto IL_05d6;
			}
			goto IL_0394;
			IL_0378:
			NullReferenceException ex5 = new NullReferenceException();
			goto IL_0386;
			IL_05d6:
			object obj41 = obj37;
			// not recovered: Indirect call: [v492 @ X8_v13+180] (should have been resolved before IL gen)
			// not recovered: Method not found @18338E0
			// not recovered: Method not found @18338E0
			string text7 = default;
			string text8 = default;
			string text9 = default;
			string message = text7 + name + text8 + text9;
			// not recovered: Method not found @18338E0
			Debug.LogWarning(message);
			// not recovered: Method not found @18338E0
			string text10 = default;
			ApiException ex6 = new ApiException(0L, text10);
			// not recovered: Method not found @18338E0
			// not recovered: Method not found @18338E0
			ArgumentNullException ex7 = new ArgumentNullException();
			text4 = text3;
			num = (nint)text10;
			text = text9;
			object[] array3 = default;
			array2 = array3;
			array = array3;
			ex4 = (NullReferenceException)(object)ex7;
			goto IL_0394;
			IL_0722:
			System.__Canon result = taskAwaiter.GetResult();
			_003C_003E1__state = -2;
			AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder3 = (AsyncTaskMethodBuilder<System.__Canon>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder3)->SetResult(result);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x6001393")]
		[Address(RVA = "0x1A7F5E4", Offset = "0x1A7B5E4", Length = "0x68")]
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

	[Token(Token = "0x40018DF")]
	private static readonly Dictionary<string, AndroidJavaClass> plugins;

	[AsyncStateMachine(typeof(_003CRun_003Ed__1))]
	[Token(Token = "0x600138D")]
	[Address(RVA = "0x1A6E090", Offset = "0x1A6A090", Length = "0x108")]
	public unsafe static Task<string> Run(string _1, string _2, params object[] _3)
	{
		// not recovered: Method not found @22DEB64
		_003CRun_003Ed__1 stateMachine = default;
		object obj = (nint)(&stateMachine) | (nint)8;
		// not recovered: Method not found @1833880
		object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref stateMachine, 48));
		// not recovered: Method not found @1833880
		object obj3 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref stateMachine, 32));
		// not recovered: Method not found @1833880
		object obj4 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref stateMachine, 40));
		// not recovered: Method not found @1833880
		AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder = (AsyncTaskMethodBuilder<System.__Canon>)((nint)(&stateMachine) | (nint)8);
		((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder)->Start(ref stateMachine);
		AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder<System.__Canon>)((nint)(&stateMachine) | (nint)8);
		return (Task<string>)(object)((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder2)->Task;
	}

	[Token(Token = "0x600138E")]
	[Address(RVA = "0x1A7EE14", Offset = "0x1A7AE14", Length = "0x114")]
	private static string Call(AndroidJavaClass _1, string _2, object[] _3)
	{
		int num = AndroidJNI.AttachCurrentThread();
		System.__Canon result;
		if (_1 != null)
		{
			System.__Canon _Canon = _1.CallStatic<System.__Canon>(_2, _3);
			int num2 = AndroidJNI.DetachCurrentThread();
			result = _Canon;
			goto IL_0031;
		}
		NullReferenceException ex = new NullReferenceException();
		bool flag = (nint)_2 == 2;
		NullReferenceException ex2 = ex;
		if (!flag)
		{
			bool flag2 = (nint)_2 != 1;
			NullReferenceException ex3 = ex;
			if (!flag2)
			{
				// not recovered: Method not found @3AE3D70
				object obj = default;
				ex2 = (NullReferenceException)obj;
				// not recovered: Method not found @3AE3D80
				int num3 = AndroidJNI.DetachCurrentThread();
				bool flag3 = obj == null;
				result = null;
				if (!flag3)
				{
					throw new OutOfMemoryException();
				}
				goto IL_0031;
			}
		}
		else
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			int num4 = AndroidJNI.DetachCurrentThread();
			// not recovered: Method not found @186C100
			NullReferenceException ex4 = default;
			NullReferenceException ex3 = ex4;
		}
		// not recovered: Method not found @15D5044
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
		string result2 = default;
		return result2;
		IL_0031:
		return (string)(object)result;
	}

	[Token(Token = "0x600138F")]
	[Address(RVA = "0x1A7EF28", Offset = "0x1A7AF28", Length = "0x98")]
	static Plugin()
	{
		// not recovered: Unmanaged memory load: [3CD8EE8]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CD86F0]
		object obj2 = 0;
		Dictionary<System.__Canon, System.__Canon> dictionary = new Dictionary<System.__Canon, System.__Canon>();
		object obj3 = obj2;
		// not recovered: Unmanaged memory load: [v53 @ X8_v3+98]
		object obj4 = 0;
		obj4 = dictionary;
		object obj5 = obj2;
		// not recovered: Method not found @1833880
	}
}
