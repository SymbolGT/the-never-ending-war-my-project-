using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

namespace Deloadify;

[Token(Token = "0x2000291")]
public static class Vault
{
	[CompilerGenerated]
	[Token(Token = "0x2000292")]
	private sealed class _003C_003Ec__DisplayClass2_0
	{
		[Token(Token = "0x400191F")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x10")]
		public string key;

		[Token(Token = "0x4001920")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x18")]
		public string name;

		[Token(Token = "0x4001921")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		public byte[] data;

		[Token(Token = "0x60013DE")]
		[Address(RVA = "0x1A82264", Offset = "0x1A7E264", Length = "0x8")]
		public _003C_003Ec__DisplayClass2_0()
		{
		}

		[Token(Token = "0x60013DF")]
		[Address(RVA = "0x1A8226C", Offset = "0x1A7E26C", Length = "0x10")]
		internal byte[] _003CLoad_003Eb__0()
		{
			return Open(key, name, data);
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	[Token(Token = "0x2000294")]
	private struct _003CLoad_003Ed__2 : IAsyncStateMachine
	{
		[Token(Token = "0x4001923")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x4001924")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder<byte[]> _003C_003Et__builder;

		[Token(Token = "0x4001925")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		public string name;

		[Token(Token = "0x4001926")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		private _003C_003Ec__DisplayClass2_0 _003C_003E8__1;

		[Token(Token = "0x4001927")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x30")]
		private TaskAwaiter _003C_003Eu__1;

		[Token(Token = "0x4001928")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x38")]
		private TaskAwaiter<byte[]> _003C_003Eu__2;

		[Token(Token = "0x60013E2")]
		[Address(RVA = "0x1A822A0", Offset = "0x1A7E2A0", Length = "0x6B8")]
		private unsafe void MoveNext()
		{
			TaskAwaiter<System.__Canon> taskAwaiter;
			object obj3;
			object obj6;
			TaskAwaiter awaiter2 = default;
			object obj8;
			System.__Canon _Canon;
			object obj4;
			if (_003C_003E1__state != 0)
			{
				if (_003C_003E1__state == 1)
				{
					_003C_003Eu__2 = (TaskAwaiter<byte[]>)0;
					_003C_003E1__state = -1;
					taskAwaiter = (TaskAwaiter<System.__Canon>)_003C_003Eu__2;
					goto IL_0381;
				}
				if (_003C_003E1__state == 2)
				{
					_003C_003Eu__2 = (TaskAwaiter<byte[]>)0;
					_003C_003E1__state = -1;
					string text = default;
					nint num = (nint)text;
					taskAwaiter = (TaskAwaiter<System.__Canon>)_003C_003Eu__2;
					goto IL_04b5;
				}
				// not recovered: Unmanaged memory load: [3CD90D0]
				object obj = 0;
				object obj2 = new object();
				obj3 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 40));
				obj3 = obj2;
				// not recovered: Method not found @1833880
				bool flag = obj3 == null;
				obj4 = obj2;
				if (flag)
				{
					goto IL_071e;
				}
				obj4 = name;
				object obj5 = obj3 + 24;
				obj5 = name;
				// not recovered: Method not found @1833880
				if (Guard.LoggedIn)
				{
					obj6 = obj3;
					_Canon = (System.__Canon)(object)name;
					goto IL_0946;
				}
				Task task = Guard.Login();
				if (task == null)
				{
					goto IL_072c;
				}
				TaskAwaiter awaiter = task.GetAwaiter();
				if (!awaiter2.IsCompleted)
				{
					_003C_003E1__state = 0;
					object obj7 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 48));
					obj7 = awaiter2;
					// not recovered: Method not found @1833880
					AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder = (AsyncTaskMethodBuilder<System.__Canon>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder)->AwaitUnsafeOnCompleted(ref awaiter2, ref this);
					return;
				}
				obj8 = 0;
			}
			else
			{
				_003C_003Eu__1 = (TaskAwaiter)0;
				_003C_003E1__state = -1;
				awaiter2 = _003C_003Eu__1;
				obj8 = 1;
			}
			awaiter2.GetResult();
			obj3 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 40));
			obj6 = obj3;
			bool flag2 = obj8 == null;
			_Canon = null;
			if (!flag2)
			{
				_Canon = null;
			}
			goto IL_0946;
			IL_0710:
			NullReferenceException ex = new NullReferenceException();
			goto IL_071e;
			IL_0381:
			System.__Canon result = taskAwaiter.GetResult();
			if (_003C_003E8__1 != null)
			{
				object obj9 = _003C_003E8__1 + 32;
				obj9 = result;
				// not recovered: Method not found @1833880
				// not recovered: Unmanaged memory load: [3CD7CE0]
				object obj10 = 0;
				object obj11 = default;
				Func<System.__Canon> function = new Func<System.__Canon>(_003C_003E8__1, (IntPtr)obj11);
				// not recovered: Unmanaged memory load: [3CD90C8]
				obj11 = 0;
				nint num = (nint)obj11;
				// not recovered: Unmanaged memory load: [3CD7CE8]
				object obj12 = 0;
				_Canon = (System.__Canon)obj12;
				Task<System.__Canon> task2 = Task.Run(function);
				bool flag3 = task2 == null;
				string text2 = null;
				string text = (string)obj11;
				if (!flag3)
				{
					// not recovered: Method not found @23A211C
					// not recovered: Method not found @2380FC0
					object obj14 = default;
					object obj13 = obj14 & 1;
					bool flag4 = obj13 == null;
					text2 = null;
					TaskAwaiter<System.__Canon> awaiter3 = default;
					taskAwaiter = awaiter3;
					if (!flag4)
					{
						goto IL_04b5;
					}
					_003C_003E1__state = 2;
					object obj15 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 56));
					obj15 = awaiter3;
					// not recovered: Method not found @1833880
					AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder<System.__Canon>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder2)->AwaitUnsafeOnCompleted(ref awaiter3, ref this);
					return;
				}
			}
			else
			{
				NullReferenceException ex2 = new NullReferenceException();
				_Canon = result;
			}
			NullReferenceException ex3 = new NullReferenceException();
			goto IL_0690;
			IL_0946:
			// not recovered: Unmanaged memory load: [3CD88F0]
			object obj16 = 0;
			object obj17 = obj16;
			if (obj6 == null)
			{
				goto IL_0690;
			}
			// not recovered: Unmanaged memory load: [v299 @ X0_v9+98]
			object obj18 = 0;
			// not recovered: Unmanaged memory load: [v388 @ X8_v12+A0]
			_Canon = (System.__Canon)0;
			object obj19 = obj6 + 16;
			// not recovered: Unmanaged memory load: [v388 @ X8_v12+A0]
			obj19 = 0;
			// not recovered: Method not found @1833880
			object obj20 = obj3;
			if (obj3 == null)
			{
				goto IL_069e;
			}
			// not recovered: Unmanaged memory load: [v455 @ X8_v13+10]
			bool flag5 = string.IsNullOrEmpty((string)0);
			bool flag6 = !flag5;
			object obj21 = !flag6;
			_Canon = null;
			System.__Canon _Canon2;
			if (obj21 == null)
			{
				string streamingAssetsPath = Application.streamingAssetsPath;
				object obj22 = obj3;
				bool flag7 = obj3 == null;
				_Canon2 = null;
				if (!flag7)
				{
					// not recovered: Unmanaged memory load: [3CD90E0]
					object obj23 = 0;
					// not recovered: Unmanaged memory load: [3CD90D8]
					object obj24 = 0;
					// not recovered: Unmanaged memory load: [v168 @ X8_v17+18]
					string text = (string)0;
					string text2 = (string)obj24;
					// not recovered: Unmanaged memory load: [v168 @ X8_v17+18]
					string _ = streamingAssetsPath + (string)obj23 + (string)0 + (string)obj24;
					Task<byte[]> task3 = Read(_);
					bool flag8 = task3 == null;
					object obj25 = 0;
					obj4 = obj23;
					if (!flag8)
					{
						// not recovered: Method not found @23A211C
						// not recovered: Method not found @2380FC0
						object obj27 = default;
						object obj26 = obj27 & 1;
						bool flag9 = obj26 == null;
						obj25 = 0;
						TaskAwaiter<System.__Canon> awaiter4 = default;
						taskAwaiter = awaiter4;
						if (!flag9)
						{
							goto IL_0381;
						}
						_003C_003E1__state = 1;
						object obj28 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 56));
						obj28 = awaiter4;
						// not recovered: Method not found @1833880
						AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder3 = (AsyncTaskMethodBuilder<System.__Canon>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
						((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder3)->AwaitUnsafeOnCompleted(ref awaiter4, ref this);
						return;
					}
					goto IL_0710;
				}
			}
			else
			{
				// not recovered: Method not found @18338E0
				string message = default;
				InvalidOperationException ex4 = new InvalidOperationException(message);
				// not recovered: Method not found @18338E0
				// not recovered: Method not found @18338E0
				ArgumentNullException ex5 = new ArgumentNullException();
				string text = null;
				System.__Canon _Canon3 = default;
				_Canon2 = _Canon3;
			}
			NullReferenceException ex6 = new NullReferenceException();
			obj4 = _Canon2;
			goto IL_0710;
			IL_071e:
			NullReferenceException ex7 = new NullReferenceException();
			goto IL_072c;
			IL_072c:
			NullReferenceException ex8 = new NullReferenceException();
			bool flag10 = (nint)obj4 != 1;
			NullReferenceException ex9 = ex8;
			if (!flag10)
			{
				// not recovered: Method not found @3AE3D70
				// not recovered: Unmanaged memory load: [3CD4FE8]
				object obj29 = 0;
				object obj31 = default;
				object obj30 = obj31;
				// not recovered: Method not found @1834088
				object obj33 = default;
				object obj32 = obj33 & 1;
				if (obj32 != null)
				{
					object obj34 = 0;
					object obj36 = default;
					object obj35 = (object)(&obj36);
					object obj37 = 0;
					// not recovered: Method not found @3AE3D80
					_003C_003E1__state = -2;
					object obj38 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 40));
					obj38 = 0;
					// not recovered: Method not found @1833880
					// not recovered: Method not found @18338E0
					// not recovered: Method not found @18338E0
					AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder4 = (AsyncTaskMethodBuilder<System.__Canon>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					// not recovered: Unmanaged memory load: [v703 @ X20_v11+v486 @ X22_v7*8]
					((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder4)->SetException((Exception)0);
					return;
				}
				// not recovered: Method not found @3AE3E10
				object obj39 = obj31;
				obj4 = 61775872 + 568;
				// not recovered: Method not found @3AE3E20
				// not recovered: Method not found @3AE3D80
				string text = null;
				NullReferenceException ex10 = default;
				ex9 = ex10;
			}
			// not recovered: Method not found @1924FDC
			// not recovered: Method not found @15D4904
			return;
			IL_069e:
			throw new NullReferenceException();
			IL_0690:
			NullReferenceException ex11 = new NullReferenceException();
			goto IL_069e;
			IL_04b5:
			System.__Canon result2 = taskAwaiter.GetResult();
			object obj40 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 40));
			obj40 = 0;
			_003C_003E1__state = -2;
			AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder5 = (AsyncTaskMethodBuilder<System.__Canon>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			// not recovered: Method not found @1833880
			((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder5)->SetResult(result2);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x60013E3")]
		[Address(RVA = "0x1A82958", Offset = "0x1A7E958", Length = "0x68")]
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

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	[Token(Token = "0x2000295")]
	private struct _003CRead_003Ed__3 : IAsyncStateMachine
	{
		[Token(Token = "0x4001929")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x400192A")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder<byte[]> _003C_003Et__builder;

		[Token(Token = "0x400192B")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		public string path;

		[Token(Token = "0x400192C")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		private UnityWebRequest _003Crequest_003E5__2;

		[Token(Token = "0x400192D")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x30")]
		private TaskAwaiter<bool> _003C_003Eu__1;

		[Token(Token = "0x60013E4")]
		[Address(RVA = "0x1A829C0", Offset = "0x1A7E9C0", Length = "0x620")]
		private unsafe void MoveNext()
		{
			int num = _003C_003E1__state;
			int num2 = default;
			_003CRead_003Ed__3 obj = default;
			AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder;
			byte[] array2;
			int num3;
			int num4;
			object obj3;
			OutOfMemoryException ex;
			nint num7;
			TaskAwaiter<bool> taskAwaiter;
			object obj18;
			object obj19;
			nint num5;
			ref _003CRead_003Ed__3 reference = default;
			int num6;
			if (_003C_003E1__state != 0)
			{
				bool flag = path == null;
				taskAwaiter = (TaskAwaiter<bool>)0;
				num2 = _003C_003E1__state;
				obj = (_003CRead_003Ed__3)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
				if (flag)
				{
					goto IL_081b;
				}
				// not recovered: Unmanaged memory load: [3CD9120]
				object value = 0;
				if (!path.Contains((string)value))
				{
					byte[] array = File.ReadAllBytes(path);
					_003C_003E1__state = -2;
					asyncTaskMethodBuilder = (AsyncTaskMethodBuilder<System.__Canon>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					array2 = array;
					goto IL_07d5;
				}
				UnityWebRequest unityWebRequest = UnityWebRequest.Get(path);
				object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 40));
				obj2 = unityWebRequest;
				// not recovered: Method not found @1833880
				bool flag2 = _003C_003E1__state == 0;
				num3 = 0;
				num4 = (int)(&obj);
				obj3 = (object)(&num2);
				ex = null;
				reference = ref *(_003CRead_003Ed__3*)null;
				if (!flag2)
				{
					// not recovered: Unmanaged memory load: [3CD9118]
					object obj4 = 0;
					object obj5 = new object();
					// not recovered: Unmanaged memory load: [3CD8F50]
					object obj6 = 0;
					TaskCompletionSource<bool> taskCompletionSource = new TaskCompletionSource<bool>();
					// not recovered: Unmanaged memory load: [3CD8F58]
					object obj7 = 0;
					num5 = (nint)obj7;
					bool flag3 = obj5 == null;
					taskAwaiter = (TaskAwaiter<bool>)0;
					num3 = 0;
					num4 = (int)(&obj);
					obj3 = (object)(&num2);
					ex = null;
					num6 = (int)(&obj);
					reference = ref *(_003CRead_003Ed__3*)null;
					if (flag3)
					{
						goto IL_089f;
					}
					object obj8 = obj5 + 16;
					obj8 = taskCompletionSource;
					// not recovered: Method not found @1833880
					bool flag4 = _003Crequest_003E5__2 == null;
					taskAwaiter = (TaskAwaiter<bool>)0;
					num3 = 0;
					num4 = (int)(&obj);
					obj3 = (object)(&num2);
					ex = null;
					num6 = (int)(&obj);
					num7 = 0;
					num5 = (nint)taskCompletionSource;
					if (flag4)
					{
						goto IL_08b5;
					}
					UnityWebRequestAsyncOperation unityWebRequestAsyncOperation = _003Crequest_003E5__2.SendWebRequest();
					// not recovered: Unmanaged memory load: [3CD9100]
					object obj9 = 0;
					object obj10 = default;
					Action<System.__Canon> action = new Action<System.__Canon>(obj5, (IntPtr)obj10);
					// not recovered: Unmanaged memory load: [3CD9110]
					obj10 = 0;
					num7 = (nint)obj10;
					bool flag5 = unityWebRequestAsyncOperation == null;
					taskAwaiter = (TaskAwaiter<bool>)0;
					object obj11 = 0;
					num3 = 0;
					num4 = (int)(&obj);
					obj3 = (object)(&num2);
					ex = null;
					num6 = (int)(&obj);
					num5 = (nint)obj5;
					if (flag5)
					{
						goto IL_08c3;
					}
					unityWebRequestAsyncOperation.completed += (Action<AsyncOperation>)action;
					object obj12 = obj8;
					bool flag6 = obj8 == null;
					taskAwaiter = (TaskAwaiter<bool>)0;
					obj11 = 0;
					num3 = 0;
					num4 = (int)(&obj);
					obj3 = (object)(&num2);
					ex = null;
					num6 = (int)(&obj);
					num7 = 0;
					num5 = (nint)action;
					if (flag6)
					{
						goto IL_08d1;
					}
					// not recovered: Unmanaged memory load: [v237 @ X8_v75+10]
					bool flag7 = (nint)0 == 0;
					taskAwaiter = (TaskAwaiter<bool>)0;
					obj11 = 0;
					num3 = 0;
					num4 = (int)(&obj);
					obj3 = (object)(&num2);
					ex = null;
					num6 = (int)(&obj);
					reference = ref *(_003CRead_003Ed__3*)null;
					num5 = (nint)action;
					if (flag7)
					{
						goto IL_08e7;
					}
					// not recovered: Method not found @23A211C
					// not recovered: Method not found @2380FC0
					object obj14 = default;
					object obj13 = obj14 & 1;
					bool flag8 = obj13 == null;
					object obj15 = !flag8;
					TaskAwaiter<bool> awaiter = default;
					taskAwaiter = awaiter;
					obj11 = 0;
					num3 = 0;
					num4 = (int)(&obj);
					obj3 = (object)(&num2);
					ex = null;
					num6 = (int)(&obj);
					reference = ref *(_003CRead_003Ed__3*)null;
					if (obj15 != null)
					{
						goto IL_0af0;
					}
					_003C_003E1__state = 0;
					object obj16 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 48));
					obj16 = awaiter;
					// not recovered: Method not found @1833880
					reference = ref this;
					// not recovered: Unmanaged memory load: [3CD9108]
					object obj17 = 0;
					obj11 = obj17;
					AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder<System.__Canon>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder2)->AwaitUnsafeOnCompleted(ref awaiter, ref this);
					obj18 = 7;
					obj19 = 1;
					num3 = 0;
					num4 = (int)(&obj);
					obj3 = (object)(&num2);
					ex = null;
					num2 = 0;
					num6 = (int)(&obj);
					num5 = (nint)(&awaiter);
					array2 = null;
					goto IL_0baa;
				}
			}
			else
			{
				num3 = 0;
				num4 = (int)(&obj);
				obj3 = (object)(&num2);
				ex = null;
			}
			TaskAwaiter<bool> taskAwaiter2 = _003C_003Eu__1;
			_003C_003Eu__1 = (TaskAwaiter<bool>)0;
			_003C_003E1__state = -1;
			taskAwaiter = _003C_003Eu__1;
			num2 = -1;
			num6 = -1;
			goto IL_0af0;
			IL_0891:
			NullReferenceException ex2 = new NullReferenceException();
			goto IL_089f;
			IL_081b:
			NullReferenceException ex3 = new NullReferenceException();
			goto IL_0829;
			IL_089f:
			NullReferenceException ex4 = new NullReferenceException();
			num7 = (nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference);
			goto IL_08b5;
			IL_08c3:
			NullReferenceException ex5 = new NullReferenceException();
			goto IL_08d1;
			IL_08b5:
			NullReferenceException ex6 = new NullReferenceException();
			goto IL_08c3;
			IL_07d5:
			byte[] result = array2;
			AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder3 = asyncTaskMethodBuilder;
			goto IL_07ea;
			IL_08d1:
			NullReferenceException ex7 = new NullReferenceException();
			reference = ref *(_003CRead_003Ed__3*)num7;
			goto IL_08e7;
			IL_08e7:
			NullReferenceException ex8 = new NullReferenceException();
			object obj27 = default;
			if (num5 == 2)
			{
				// not recovered: Method not found @3AE3D70
				// not recovered: Method not found @3AE3D80
				num3 = 1;
			}
			else
			{
				if (num5 != 1)
				{
					// not recovered: Method not found @15D5694
					bool flag9 = num5 != 1;
					NullReferenceException ex9 = ex8;
					if (!flag9)
					{
						// not recovered: Method not found @3AE3D70
						// not recovered: Unmanaged memory load: [3CD4FE8]
						object obj20 = 0;
						object obj22 = default;
						object obj21 = obj22;
						num5 = (nint)obj21;
						// not recovered: Method not found @1834088
						object obj24 = default;
						object obj23 = obj24 & 1;
						if (obj23 != null)
						{
							object obj25 = 0;
							object obj26 = (object)(&obj27);
							// not recovered: Method not found @3AE3D80
							obj19 = 0;
							object obj28 = 0;
							goto IL_0cab;
						}
						// not recovered: Method not found @3AE3E10
						object obj29 = obj22;
						num5 = 61776440;
						// not recovered: Method not found @3AE3E20
						// not recovered: Method not found @3AE3D80
						reference = ref *(_003CRead_003Ed__3*)null;
						NullReferenceException ex10 = default;
						ex9 = ex10;
					}
					// not recovered: Method not found @1924FDC
					// not recovered: Method not found @15D4904
					return;
				}
				// not recovered: Method not found @3AE3D70
				// not recovered: Method not found @3AE3D80
				object obj30 = default;
				ex = (OutOfMemoryException)obj30;
			}
			obj18 = 0;
			obj19 = 0;
			array2 = null;
			goto IL_0baa;
			IL_07ea:
			((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder3)->SetResult((System.__Canon)(object)result);
			return;
			IL_0829:
			throw new NullReferenceException();
			IL_0cab:
			object obj31 = (object)(&obj27);
			_003C_003E1__state = -2;
			// not recovered: Method not found @18338E0
			bool flag10 = obj19 == null;
			object obj32 = !flag10;
			if (obj32 == null)
			{
			}
			// not recovered: Method not found @18338E0
			AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder4 = (AsyncTaskMethodBuilder<System.__Canon>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			// not recovered: Unmanaged memory load: [v417 @ X10_v2+v942 @ X19_v2*8]
			((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder4)->SetException((Exception)0);
			return;
			IL_0c2d:
			object obj33 = default;
			num = (int)obj33;
			// not recovered: Unmanaged memory load: [v922 @ X0_v18+8]
			num5 = 0;
			// not recovered: Indirect call: [v922 @ X0_v18] (should have been resolved before IL gen)
			goto IL_0be1;
			IL_0af0:
			bool result2 = taskAwaiter.GetResult();
			bool flag11 = _003Crequest_003E5__2 == null;
			num5 = unchecked((nint)null);
			num = (int)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
			if (flag11)
			{
				goto IL_0829;
			}
			UnityWebRequest.Result result3 = _003Crequest_003E5__2.result;
			bool flag12 = result3 != UnityWebRequest.Result.Success;
			num5 = unchecked((nint)null);
			num = (int)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
			if (!flag12)
			{
				UnityWebRequest unityWebRequest2 = _003Crequest_003E5__2;
				bool flag13 = _003Crequest_003E5__2 == null;
				num5 = unchecked((nint)null);
				if (!flag13)
				{
					bool flag14 = unityWebRequest2.m_DownloadHandler == null;
					num5 = unchecked((nint)null);
					if (flag14)
					{
						goto IL_0891;
					}
					byte[] data = unityWebRequest2.m_DownloadHandler.data;
					obj18 = 4;
					obj19 = 0;
					num5 = unchecked((nint)null);
					array2 = data;
					goto IL_0baa;
				}
			}
			else
			{
				// not recovered: Method not found @18338E0
				// not recovered: Unmanaged memory load: [v285 @ X8_v45 (System.Int32)+20]
				FileNotFoundException ex11 = new FileNotFoundException((string)0);
				// not recovered: Method not found @18338E0
				ArgumentNullException ex12 = new ArgumentNullException();
				reference = ref *(_003CRead_003Ed__3*)null;
				IntPtr intPtr = default;
				num5 = intPtr;
			}
			NullReferenceException ex13 = new NullReferenceException();
			goto IL_0891;
			IL_063f:
			// not recovered: Method not found @186D9C8
			reference = ref *(_003CRead_003Ed__3*)null;
			goto IL_0c2d;
			IL_0baa:
			num = (int)obj3;
			if ((int)(obj3 & 0x80000000L) != 0)
			{
				num = ((int*)num4)->m_value;
				// not recovered: Unmanaged memory load: [v285 @ X8_v45 (System.Int32)+28]
				object obj34 = 0;
				// not recovered: Unmanaged memory load: [v285 @ X8_v45 (System.Int32)+28]
				if ((nint)0 != 0)
				{
					object obj35 = obj34;
					// not recovered: Unmanaged memory load: [3CD4D08]
					taskAwaiter2 = (TaskAwaiter<bool>)0;
					// not recovered: Unmanaged memory load: [v800 @ X8_v19+126]
					num6 = 0;
					// not recovered: Unmanaged memory load: [v800 @ X8_v19+126]
					if ((nint)0 == 0)
					{
						goto IL_063f;
					}
					// not recovered: Unmanaged memory load: [v800 @ X8_v19+90]
					TaskAwaiter<bool> taskAwaiter3 = (TaskAwaiter<bool>)((nint)0 + (nint)8);
					while (true)
					{
						// not recovered: Unmanaged memory load: [v894 @ X10_v11 (System.Runtime.CompilerServices.TaskAwaiter`1<System.Boolean>)-8]
						if ((object)0 == (object)taskAwaiter2)
						{
							break;
						}
						// not recovered: Unmanaged memory load: [v800 @ X8_v19+126]
						num6 = (int)(-1);
						taskAwaiter2 = (TaskAwaiter<bool>)(taskAwaiter3 + 16);
						bool flag15 = num6 != 1;
						taskAwaiter3 = taskAwaiter2;
						if (flag15)
						{
							continue;
						}
						goto IL_063f;
					}
					num6 = (int)taskAwaiter3;
					object obj36 = obj35 + taskAwaiter3;
					obj33 = obj36 + 304;
					taskAwaiter2 = taskAwaiter3;
					goto IL_0c2d;
				}
			}
			goto IL_0be1;
			IL_0be1:
			bool flag16 = ex == null;
			object obj37 = !flag16;
			if (obj37 == null)
			{
				bool flag17 = num3 == 0;
				object obj38 = !flag17;
				OutOfMemoryException ex14 = ex;
				num = num3;
				if (obj38 == null)
				{
					if ((nint)obj18 != 4)
					{
						bool flag18 = obj18 == null;
						object obj39 = !flag18;
						if (obj39 == null)
						{
							object obj28 = -1;
							goto IL_0cab;
						}
						return;
					}
					_003C_003E1__state = -2;
					asyncTaskMethodBuilder = (AsyncTaskMethodBuilder<System.__Canon>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					bool flag19 = obj19 == null;
					object obj40 = !flag19;
					result = array2;
					asyncTaskMethodBuilder3 = asyncTaskMethodBuilder;
					if (obj40 == null)
					{
						goto IL_07d5;
					}
					goto IL_07ea;
				}
			}
			else
			{
				OutOfMemoryException ex14 = new OutOfMemoryException();
			}
			// not recovered: Method not found @186C100
			goto IL_081b;
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x60013E5")]
		[Address(RVA = "0x1A82FE0", Offset = "0x1A7EFE0", Length = "0x68")]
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

	[Token(Token = "0x400191D")]
	private const int MacSize = 32;

	[Token(Token = "0x400191E")]
	private const int IvSize = 16;

	[AsyncStateMachine(typeof(_003CLoad_003Ed__2))]
	[Token(Token = "0x60013D9")]
	[Address(RVA = "0x1A81858", Offset = "0x1A7D858", Length = "0xD8")]
	public unsafe static Task<byte[]> Load(string _1)
	{
		// not recovered: Method not found @22DEB64
		_003CLoad_003Ed__2 stateMachine = default;
		object obj = (nint)(&stateMachine) | (nint)8;
		// not recovered: Method not found @1833880
		object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref stateMachine, 32));
		// not recovered: Method not found @1833880
		AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder = (AsyncTaskMethodBuilder<System.__Canon>)((nint)(&stateMachine) | (nint)8);
		((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder)->Start(ref stateMachine);
		AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder<System.__Canon>)((nint)(&stateMachine) | (nint)8);
		return (Task<byte[]>)(object)((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder2)->Task;
	}

	[AsyncStateMachine(typeof(_003CRead_003Ed__3))]
	[Token(Token = "0x60013DA")]
	[Address(RVA = "0x1A81930", Offset = "0x1A7D930", Length = "0xDC")]
	private unsafe static Task<byte[]> Read(string _1)
	{
		// not recovered: Method not found @22DEB64
		_003CRead_003Ed__3 stateMachine = default;
		object obj = (nint)(&stateMachine) | (nint)8;
		// not recovered: Method not found @1833880
		object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref stateMachine, 32));
		// not recovered: Method not found @1833880
		AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder = (AsyncTaskMethodBuilder<System.__Canon>)((nint)(&stateMachine) | (nint)8);
		((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder)->Start(ref stateMachine);
		AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder<System.__Canon>)((nint)(&stateMachine) | (nint)8);
		return (Task<byte[]>)(object)((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder2)->Task;
	}

	[Token(Token = "0x60013DB")]
	[Address(RVA = "0x1A81A0C", Offset = "0x1A7DA0C", Length = "0x5AC")]
	internal unsafe static byte[] Open(string _1, string _2, byte[] _3)
	{
		byte[] _4 = FromHex(_1);
		byte[] array = default;
		bool flag = array == null;
		IntPtr intPtr = default;
		int num = (int)(nint)intPtr;
		byte[] array2 = array;
		byte[] array3 = (byte[])(object)_2;
		Encoding encoding = (Encoding)66646016;
		CryptographicException ex2;
		object obj3 = default;
		Array array5 = default;
		int num4 = default;
		object obj8 = default;
		object obj9 = default;
		object obj10 = default;
		object obj11 = default;
		object obj12 = default;
		nint num3 = default;
		object obj13;
		object obj17 = default;
		object obj14 = default;
		object obj6 = default;
		object obj;
		if (!flag)
		{
			bool flag2 = array.Length <= 63;
			num = (int)(nint)intPtr;
			array3 = (byte[])(object)_2;
			encoding = (Encoding)66646016;
			if (flag2)
			{
				// not recovered: Method not found @18338E0
				CryptographicException ex = null;
				// not recovered: Unmanaged memory load: [3CD9090]
				obj = 0;
				ex2 = ex;
				goto IL_1069;
			}
			// not recovered: Unmanaged memory load: [3CD4B90]
			object obj2 = 0;
			Encoding uTF = Encoding.UTF8;
			string text = _2 + (string)obj2;
			bool flag3 = uTF == null;
			num = (int)(nint)intPtr;
			array2 = null;
			array3 = (byte[])obj2;
			encoding = uTF;
			if (!flag3)
			{
				nint num2 = (nint)uTF;
				// not recovered: Unmanaged memory load: [v157 @ X8_v35 (Il2CppClass<System.Text.Encoding>)+240]
				num3 = 0;
				// not recovered: Unmanaged memory load: [v157 @ X8_v35 (Il2CppClass<System.Text.Encoding>)+248]
				array2 = (byte[])0;
				// not recovered: Indirect call: [v157 @ X8_v35 (Il2CppClass<System.Text.Encoding>)+240] (should have been resolved before IL gen)
				Array array4 = default;
				bool flag4 = array4 == null;
				num = (int)(nint)intPtr;
				array3 = (byte[])(object)text;
				encoding = uTF;
				if (!flag4)
				{
					// not recovered: Unmanaged memory load: [3CD48C8]
					obj3 = 0;
					num3 = array.Length;
					// not recovered: Unmanaged memory load: [v145 @ X0_v79 (System.Array)+18]
					object obj4 = (nint)0 + (nint)array.Length;
					object obj5 = obj4 - 32;
					// not recovered: Unknown call target operand: "SzArrayNew"
					// not recovered: Unmanaged memory load: [v145 @ X0_v79 (System.Array)+18]
					Buffer.BlockCopy(array4, 0, array5, 0, 0);
					// not recovered: Unmanaged memory load: [v145 @ X0_v79 (System.Array)+18]
					num = 0;
					num4 = array.Length - 32;
					byte[] src = array;
					// not recovered: Unmanaged memory load: [v145 @ X0_v79 (System.Array)+18]
					Buffer.BlockCopy(src, 32, array5, 0, num4);
					Encoding uTF2 = Encoding.UTF8;
					bool flag5 = uTF2 == null;
					obj6 = 0;
					array2 = (byte[])array5;
					array3 = (byte[])32;
					encoding = (Encoding)(object)array4;
					if (!flag5)
					{
						// not recovered: Unmanaged memory load: [3CD9080]
						object obj7 = 0;
						num3 = (nint)uTF2;
						// not recovered: Unmanaged memory load: [v614 @ X9_v2 (Il2CppClass<System.Text.Encoding>)+248]
						array2 = (byte[])0;
						// not recovered: Indirect call: [v614 @ X9_v2 (Il2CppClass<System.Text.Encoding>)+240] (should have been resolved before IL gen)
						byte[] _6 = default;
						byte[] _5 = Hash(_4, _6);
						byte[] array6 = Hash(_5, (byte[])array5);
						bool flag6 = array6 == null;
						obj6 = 0;
						array3 = (byte[])array5;
						encoding = (Encoding)(object)array4;
						if (!flag6)
						{
							obj8 = array6.Length;
							// not recovered: Unmanaged memory load: [3CD9068]
							encoding = (Encoding)0;
							// not recovered: Unmanaged memory load: [3CD4D08]
							obj9 = 0;
							// not recovered: Unmanaged memory load: [3CD9078]
							obj10 = 0;
							// not recovered: Unmanaged memory load: [3CD9070]
							obj11 = 0;
							obj12 = array6 + 32;
							num3 = unchecked((nint)null);
							obj13 = 0;
							while ((nint)obj8 != num3)
							{
								obj14 = array.Length;
								bool flag7 = num3 < array.Length;
								object obj15 = !flag7;
								if (obj15 != null)
								{
									break;
								}
								object obj16 = array + num3;
								// not recovered: Unmanaged memory load: [v793 @ X11_v24+v614 @ X9_v2 (Il2CppClass<System.Text.Encoding>)]
								obj17 = 0;
								num3++;
								// not recovered: Unmanaged memory load: [v721 @ X12_v16+20]
								nint num5 = 0;
								// not recovered: Unmanaged memory load: [v793 @ X11_v24+v614 @ X9_v2 (Il2CppClass<System.Text.Encoding>)]
								obj14 = num5 ^ 0;
								obj13 |= obj14;
								if (num3 != 32)
								{
									continue;
								}
								goto IL_03b2;
							}
							IndexOutOfRangeException ex3 = new IndexOutOfRangeException();
							obj6 = 0;
							array3 = (byte[])array5;
						}
					}
				}
			}
		}
		array = array2;
		throw new NullReferenceException();
		IL_0899:
		object obj19 = default;
		object obj18 = obj19;
		if (obj19 == null)
		{
			goto IL_0f56;
		}
		object obj20 = obj18;
		// not recovered: Unmanaged memory load: [v973 @ X8_v30+126]
		nint num6 = 0;
		// not recovered: Unmanaged memory load: [v973 @ X8_v30+126]
		if ((nint)0 == 0)
		{
			goto IL_0962;
		}
		// not recovered: Unmanaged memory load: [v973 @ X8_v30+90]
		object obj21 = (nint)0 + (nint)8;
		object obj22;
		object obj23;
		object obj24;
		while (true)
		{
			// not recovered: Unmanaged memory load: [v1033 @ X10_v25-8]
			obj22 = 0;
			// not recovered: Unmanaged memory load: [v1033 @ X10_v25-8]
			if (0 == (nint)obj23)
			{
				break;
			}
			// not recovered: Unmanaged memory load: [v973 @ X8_v30+126]
			num6 = -1;
			obj24 = obj21 + 16;
			bool flag8 = num6 != 1;
			obj21 = obj24;
			if (flag8)
			{
				continue;
			}
			goto IL_0962;
		}
		num6 = (nint)obj21;
		object obj25 = obj20 + obj21;
		object obj26 = obj25 + 304;
		obj24 = obj21;
		goto IL_104a;
		IL_0962:
		// not recovered: Method not found @186D9C8
		Array array7 = null;
		goto IL_104a;
		IL_0ba6:
		// not recovered: Method not found @186C100
		int num7;
		object obj27 = default;
		object obj28;
		OutOfMemoryException ex4;
		OutOfMemoryException ex5 = default;
		object obj29;
		NullReferenceException ex6;
		NullReferenceException ex7 = default;
		object obj30;
		object obj31;
		object obj32;
		object obj33;
		object obj34;
		int num8;
		int num9;
		object obj35;
		Array array8;
		int num10;
		byte[] result;
		Aes aes;
		Aes aes2;
		object obj36 = default;
		if (num7 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj27 = 1;
		}
		else
		{
			if (num7 != 1)
			{
				// not recovered: Method not found @15D4AE8
				if (num7 == 2)
				{
					// not recovered: Method not found @3AE3D70
					// not recovered: Method not found @3AE3D80
					obj28 = obj27;
					ex4 = ex5;
					obj29 = 1;
					ex6 = ex7;
					obj30 = obj17;
					obj31 = obj14;
					obj22 = obj12;
					obj24 = obj8;
					obj32 = obj11;
					obj33 = obj10;
					obj23 = obj9;
					obj34 = obj6;
					num8 = num;
					num9 = num4;
					obj35 = obj3;
					num6 = num3;
					array7 = array8;
					num10 = num7;
					result = null;
					aes = aes2;
				}
				else
				{
					if (num7 != 1)
					{
						// not recovered: Method not found @15D4AE8
						// not recovered: Method not found @1924FDC
						// not recovered: Method not found @15D4904
						byte[] result2 = default;
						return result2;
					}
					// not recovered: Method not found @3AE3D70
					// not recovered: Method not found @3AE3D80
					obj28 = obj27;
					ex4 = ex5;
					obj29 = obj36;
					object obj37 = default;
					ex6 = (NullReferenceException)obj37;
					obj30 = obj17;
					obj31 = obj14;
					obj22 = obj12;
					obj24 = obj8;
					obj32 = obj11;
					obj33 = obj10;
					obj23 = obj9;
					obj34 = obj6;
					num8 = num;
					num9 = num4;
					obj35 = obj3;
					num6 = num3;
					array7 = array8;
					num10 = num7;
					result = null;
					aes = aes2;
				}
				goto IL_0899;
			}
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			object obj38 = default;
			ex5 = (OutOfMemoryException)obj38;
		}
		result = null;
		goto IL_109e;
		IL_06a4:
		// not recovered: Method not found @186D9C8
		goto IL_0e7e;
		IL_0e7e:
		// not recovered: Unmanaged memory load: [v1165 @ X0_v111+8]
		num4 = 0;
		num = array.Length - 48;
		// not recovered: Indirect call: [v1165 @ X0_v111] (should have been resolved before IL gen)
		obj27 = 0;
		ex5 = null;
		object obj40;
		object obj39 = (object)(&obj40);
		obj36 = 0;
		ex7 = null;
		Aes aes3 = default;
		obj19 = (object)(&aes3);
		obj6 = 0;
		array8 = (Array)48;
		num7 = (int)array;
		byte[] array9 = default;
		result = array9;
		Aes aes4;
		aes2 = aes4;
		goto IL_109e;
		IL_109e:
		object obj41 = obj39;
		if (obj39 != null)
		{
			object obj42 = obj41;
			// not recovered: Unmanaged memory load: [v844 @ X8_v7+126]
			num3 = 0;
			// not recovered: Unmanaged memory load: [v844 @ X8_v7+126]
			if ((nint)0 == 0)
			{
				goto IL_078d;
			}
			// not recovered: Unmanaged memory load: [v844 @ X8_v7+90]
			object obj43 = (nint)0 + (nint)8;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v921 @ X10_v7-8]
				obj12 = 0;
				// not recovered: Unmanaged memory load: [v921 @ X10_v7-8]
				if (0 == (nint)obj9)
				{
					break;
				}
				// not recovered: Unmanaged memory load: [v844 @ X8_v7+126]
				num3 = -1;
				obj8 = obj43 + 16;
				bool flag9 = num3 != 1;
				obj43 = obj8;
				if (flag9)
				{
					continue;
				}
				goto IL_078d;
			}
			num3 = (nint)obj43;
			object obj44 = obj42 + obj43;
			object obj45 = obj44 + 304;
			obj8 = obj43;
			goto IL_0f37;
		}
		goto IL_10eb;
		IL_0b57:
		NullReferenceException ex8 = new NullReferenceException();
		goto IL_0b65;
		IL_0b65:
		// not recovered: Method not found @186C100
		goto IL_0b74;
		IL_0b49:
		OutOfMemoryException ex9 = new OutOfMemoryException();
		goto IL_0b57;
		IL_0b74:
		NullReferenceException ex10 = new NullReferenceException();
		goto IL_0b82;
		IL_0b90:
		OutOfMemoryException ex11 = new OutOfMemoryException();
		aes2 = (Aes)(object)encoding;
		goto IL_0ba6;
		IL_104a:
		// not recovered: Unmanaged memory load: [v1135 @ X0_v68+8]
		num10 = 0;
		// not recovered: Indirect call: [v1135 @ X0_v68] (should have been resolved before IL gen)
		goto IL_0f56;
		IL_03b2:
		bool flag10 = obj13 == null;
		object obj46 = !flag10;
		if (obj46 == null)
		{
			// not recovered: Unknown call target operand: "SzArrayNew"
			Array array10 = default;
			Buffer.BlockCopy(array, 32, array10, 0, 16);
			aes4 = Aes.Create();
			Encoding uTF3 = Encoding.UTF8;
			bool flag11 = uTF3 == null;
			obj40 = 0;
			obj36 = 0;
			ex7 = null;
			obj19 = (object)(&aes3);
			aes3 = aes4;
			obj6 = 0;
			num = 0;
			num4 = 16;
			array8 = array10;
			num7 = 32;
			encoding = (Encoding)(object)aes4;
			if (flag11)
			{
				goto IL_0b57;
			}
			nint num11 = (nint)uTF3;
			// not recovered: Unmanaged memory load: [v514 @ X8_v47 (Il2CppClass<System.Text.Encoding>)+240]
			num3 = 0;
			// not recovered: Unmanaged memory load: [v514 @ X8_v47 (Il2CppClass<System.Text.Encoding>)+248]
			array8 = (Array)0;
			// not recovered: Indirect call: [v514 @ X8_v47 (Il2CppClass<System.Text.Encoding>)+240] (should have been resolved before IL gen)
			byte[] _7 = default;
			byte[] array11 = Hash(_4, _7);
			bool flag12 = aes4 == null;
			obj40 = 0;
			obj36 = 0;
			ex7 = null;
			obj19 = (object)(&aes3);
			aes3 = aes4;
			obj6 = 0;
			num = 0;
			num4 = 16;
			num7 = (int)array11;
			encoding = (Encoding)(object)aes4;
			if (flag12)
			{
				goto IL_0b74;
			}
			nint num12 = (nint)aes4;
			// not recovered: Unmanaged memory load: [v997 @ X8_v48 (Il2CppClass<System.Security.Cryptography.Aes>)+2A0]
			num3 = 0;
			// not recovered: Unmanaged memory load: [v997 @ X8_v48 (Il2CppClass<System.Security.Cryptography.Aes>)+2A8]
			num = 0;
			// not recovered: Indirect call: [v997 @ X8_v48 (Il2CppClass<System.Security.Cryptography.Aes>)+2A0] (should have been resolved before IL gen)
			object obj47 = default;
			bool flag13 = obj47 == null;
			obj27 = 0;
			ex5 = null;
			obj39 = (object)(&obj40);
			obj40 = obj47;
			obj36 = 0;
			ex7 = null;
			obj19 = (object)(&aes3);
			aes3 = aes4;
			obj6 = 0;
			num4 = 16;
			array8 = array10;
			num7 = (int)array11;
			encoding = (Encoding)(object)aes4;
			if (flag13)
			{
				goto IL_0b82;
			}
			object obj48 = obj47;
			// not recovered: Unmanaged memory load: [v1029 @ X8_v50+126]
			num3 = 0;
			// not recovered: Unmanaged memory load: [v1029 @ X8_v50+126]
			if ((nint)0 == 0)
			{
				goto IL_06a4;
			}
			// not recovered: Unmanaged memory load: [v1029 @ X8_v50+90]
			object obj49 = (nint)0 + (nint)8;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v1139 @ X10_v32-8]
				obj12 = 0;
				// not recovered: Unmanaged memory load: [v1139 @ X10_v32-8]
				if (0 == (nint)obj11)
				{
					break;
				}
				// not recovered: Unmanaged memory load: [v1029 @ X8_v50+126]
				num3 = -1;
				obj8 = obj49 + 16;
				bool flag14 = num3 != 1;
				obj49 = obj8;
				if (flag14)
				{
					continue;
				}
				goto IL_06a4;
			}
			num3 = (nint)(obj49 + 4);
			object obj50 = obj48 + num3;
			object obj51 = obj50 + 304;
			obj8 = obj49;
			goto IL_0e7e;
		}
		// not recovered: Method not found @18338E0
		CryptographicException ex12 = null;
		// not recovered: Unmanaged memory load: [3CD9098]
		obj = 0;
		obj6 = 0;
		array = array2;
		array3 = (byte[])array5;
		ex2 = ex12;
		goto IL_1069;
		IL_0f56:
		bool flag15 = ex6 == null;
		object obj52 = !flag15;
		obj27 = obj28;
		ex5 = ex4;
		obj36 = obj29;
		ex7 = ex6;
		obj17 = obj30;
		obj14 = obj31;
		obj12 = obj22;
		obj8 = obj24;
		obj11 = obj32;
		obj10 = obj33;
		obj9 = obj23;
		obj6 = obj34;
		num = num8;
		num4 = num9;
		obj3 = obj35;
		num3 = num6;
		array8 = array7;
		num7 = num10;
		encoding = (Encoding)(object)aes;
		if (obj52 != null)
		{
			goto IL_0b49;
		}
		bool flag16 = obj29 == null;
		object obj53 = !flag16;
		obj27 = obj28;
		ex5 = ex4;
		obj36 = obj29;
		ex7 = ex6;
		obj17 = obj30;
		obj14 = obj31;
		obj12 = obj22;
		obj8 = obj24;
		obj11 = obj32;
		obj10 = obj33;
		obj9 = obj23;
		obj6 = obj34;
		num = num8;
		num4 = num9;
		obj3 = obj35;
		num3 = num6;
		array8 = array7;
		num7 = num10;
		ex8 = ex6;
		encoding = (Encoding)(object)aes;
		if (obj53 == null)
		{
			return result;
		}
		goto IL_0b65;
		IL_1069:
		// not recovered: Method not found @18338E0
		string message = default;
		ex2._002Ector(message);
		// not recovered: Method not found @18338E0
		ArgumentNullException ex13 = new ArgumentNullException();
		obj40 = 0;
		aes3 = null;
		array8 = null;
		int num13 = default;
		num7 = num13;
		goto IL_0b49;
		IL_0b82:
		NullReferenceException ex14 = new NullReferenceException();
		goto IL_0b90;
		IL_078d:
		// not recovered: Method not found @186D9C8
		array8 = null;
		goto IL_0f37;
		IL_0f37:
		// not recovered: Unmanaged memory load: [v970 @ X0_v7+8]
		num7 = 0;
		// not recovered: Indirect call: [v970 @ X0_v7] (should have been resolved before IL gen)
		goto IL_10eb;
		IL_10eb:
		bool flag17 = ex5 == null;
		object obj54 = !flag17;
		encoding = (Encoding)(object)aes2;
		if (obj54 != null)
		{
			goto IL_0b90;
		}
		bool flag18 = obj27 == null;
		object obj55 = !flag18;
		obj28 = obj27;
		ex4 = ex5;
		obj29 = obj36;
		ex6 = ex7;
		obj30 = obj17;
		obj31 = obj14;
		obj22 = obj12;
		obj24 = obj8;
		obj32 = obj11;
		obj33 = obj10;
		obj23 = obj9;
		obj34 = obj6;
		num8 = num;
		num9 = num4;
		obj35 = obj3;
		num6 = num3;
		array7 = array8;
		num10 = num7;
		aes = aes2;
		ex11 = ex5;
		if (obj55 == null)
		{
			goto IL_0899;
		}
		goto IL_0ba6;
	}

	[Token(Token = "0x60013DC")]
	[Address(RVA = "0x1A820D0", Offset = "0x1A7E0D0", Length = "0x194")]
	private unsafe static byte[] Hash(byte[] _1, byte[] _2)
	{
		// not recovered: Unmanaged memory load: [3CD90A8]
		object obj = 0;
		HMACSHA256 hMACSHA = new HMACSHA256(_1);
		object obj2;
		OutOfMemoryException ex;
		byte[] array2;
		byte[] result;
		object obj3;
		if (hMACSHA != null)
		{
			byte[] array = hMACSHA.ComputeHash(_2);
			obj2 = 0;
			ex = null;
			obj3 = 0;
			array2 = _2;
			result = array;
			goto IL_032d;
		}
		NullReferenceException ex2 = new NullReferenceException();
		obj2 = 0;
		ex = null;
		obj3 = 0;
		byte[] array3 = _1;
		goto IL_01b8;
		IL_0106:
		// not recovered: Method not found @186D9C8
		obj3 = 0;
		goto IL_02eb;
		IL_01b8:
		OutOfMemoryException ex3 = new OutOfMemoryException();
		array2 = array3;
		goto IL_01ce;
		IL_032d:
		object obj5 = default;
		object obj4 = (object)(&obj5);
		object obj6 = obj4;
		bool flag = obj4 == null;
		array3 = array2;
		if (flag)
		{
			goto IL_029f;
		}
		object obj7 = obj6;
		// not recovered: Unmanaged memory load: [3CD4D08]
		object obj8 = 0;
		// not recovered: Unmanaged memory load: [v176 @ X8_v8+126]
		object obj9 = 0;
		// not recovered: Unmanaged memory load: [v176 @ X8_v8+126]
		if ((nint)0 == 0)
		{
			goto IL_0106;
		}
		// not recovered: Unmanaged memory load: [v176 @ X8_v8+90]
		object obj10 = (nint)0 + (nint)8;
		while (true)
		{
			// not recovered: Unmanaged memory load: [v252 @ X10_v9-8]
			if (0 == (nint)obj8)
			{
				break;
			}
			// not recovered: Unmanaged memory load: [v176 @ X8_v8+126]
			obj9 = -1;
			obj8 = obj10 + 16;
			bool flag2 = (nint)obj9 != 1;
			obj10 = obj8;
			if (flag2)
			{
				continue;
			}
			goto IL_0106;
		}
		obj9 = obj10;
		object obj11 = obj7 + obj10;
		object obj12 = obj11 + 304;
		obj8 = obj10;
		goto IL_02eb;
		IL_01ce:
		// not recovered: Method not found @186C100
		if ((nint)array2 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj2 = 1;
		}
		else
		{
			if ((nint)array2 != 1)
			{
				// not recovered: Method not found @15D4AE8
				// not recovered: Method not found @1924FDC
				// not recovered: Method not found @15D4904
				byte[] result2 = default;
				return result2;
			}
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			object obj13 = default;
			ex = (OutOfMemoryException)obj13;
		}
		result = null;
		goto IL_032d;
		IL_029f:
		bool flag3 = ex == null;
		object obj14 = !flag3;
		if (obj14 != null)
		{
			goto IL_01b8;
		}
		bool flag4 = obj2 == null;
		object obj15 = !flag4;
		array2 = array3;
		ex3 = ex;
		if (obj15 == null)
		{
			return result;
		}
		goto IL_01ce;
		IL_02eb:
		// not recovered: Unmanaged memory load: [v284 @ X0_v8+8]
		array3 = (byte[])0;
		// not recovered: Indirect call: [v284 @ X0_v8] (should have been resolved before IL gen)
		goto IL_029f;
	}

	[Token(Token = "0x60013DD")]
	[Address(RVA = "0x1A81FB8", Offset = "0x1A7DFB8", Length = "0x118")]
	private static byte[] FromHex(string _1)
	{
		byte[] array = default;
		if (_1 != null)
		{
			int num = _1._stringLength;
			// not recovered: Unmanaged memory load: [3CD48C8]
			object obj = 0;
			bool flag = _1._stringLength < 0;
			int num2 = _1._stringLength ^ _1._stringLength;
			int num3 = _1._stringLength & num2;
			bool flag2 = num3 < 0;
			bool flag3 = flag == flag2;
			object obj2 = !flag3;
			object obj3 = ~obj2;
			if (obj3 == null)
			{
				num++;
			}
			int num4 = num >> 1;
			// not recovered: Unknown call target operand: "SzArrayNew"
			if (array != null)
			{
				if (array.Length < 1)
				{
					goto IL_0150;
				}
				object obj4 = array + 32;
				object obj5 = 0;
				object obj6 = 0;
				int num5 = 0;
				while (true)
				{
					string value = _1.Substring(num5, 2);
					bool flag4 = obj6 == null;
					object obj7 = !flag4;
					if (obj7 == null)
					{
						obj6 = 1;
					}
					byte b = Convert.ToByte(value, 16);
					bool flag5 = (nint)obj5 < array.Length;
					object obj8 = !flag5;
					if (obj8 != null)
					{
						break;
					}
					obj5++;
					num5 += 2;
					if ((nint)obj5 < array.Length)
					{
						continue;
					}
					goto IL_0150;
				}
				IndexOutOfRangeException ex = new IndexOutOfRangeException();
			}
		}
		return (byte[])(object)new NullReferenceException();
		IL_0150:
		return array;
	}
}
