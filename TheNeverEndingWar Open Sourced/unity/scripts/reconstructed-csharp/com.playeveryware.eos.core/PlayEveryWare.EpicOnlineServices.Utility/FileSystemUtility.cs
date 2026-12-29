using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

namespace PlayEveryWare.EpicOnlineServices.Utility;

[Token(Token = "0x2000095")]
public static class FileSystemUtility
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	[Token(Token = "0x2000097")]
	private struct _003CDirectoryExistsAsync_003Ed__11 : IAsyncStateMachine
	{
		[Token(Token = "0x4000166")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x4000167")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

		[Token(Token = "0x4000168")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		public string path;

		[Token(Token = "0x4000169")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		private TaskAwaiter<bool> _003C_003Eu__1;

		[Token(Token = "0x60002C9")]
		[Address(RVA = "0x1BEB608", Offset = "0x1BE7608", Length = "0x238")]
		private unsafe void MoveNext()
		{
			TaskAwaiter<bool> taskAwaiter;
			if (_003C_003E1__state != 0)
			{
				Task<bool> task = ExistsInternalAsync(path, isDirectory: false);
				if (task == null)
				{
					NullReferenceException ex = new NullReferenceException();
					bool flag = false;
					NullReferenceException ex2 = ex;
					// not recovered: Method not found @1924FDC
					// not recovered: Method not found @15D4904
					return;
				}
				// not recovered: Method not found @23A211C
				// not recovered: Method not found @2380FC0
				object obj2 = default;
				object obj = obj2 & 1;
				bool flag2 = obj == null;
				object obj3 = !flag2;
				TaskAwaiter<bool> awaiter = default;
				taskAwaiter = awaiter;
				if (obj3 == null)
				{
					_003C_003E1__state = 0;
					object obj4 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 40));
					obj4 = awaiter;
					// not recovered: Method not found @1833880
					AsyncTaskMethodBuilder<bool> asyncTaskMethodBuilder = (AsyncTaskMethodBuilder<bool>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					((AsyncTaskMethodBuilder<bool>*)asyncTaskMethodBuilder)->AwaitUnsafeOnCompleted(ref awaiter, ref this);
					return;
				}
			}
			else
			{
				_003C_003Eu__1 = (TaskAwaiter<bool>)0;
				_003C_003E1__state = -1;
				taskAwaiter = _003C_003Eu__1;
			}
			bool result = taskAwaiter.GetResult();
			_003C_003E1__state = -2;
			AsyncTaskMethodBuilder<bool> asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder<bool>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			((AsyncTaskMethodBuilder<bool>*)asyncTaskMethodBuilder2)->SetResult(result);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x60002CA")]
		[Address(RVA = "0x1BEB840", Offset = "0x1BE7840", Length = "0x68")]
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

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	[Token(Token = "0x2000098")]
	private struct _003CExistsInternalAsync_003Ed__13 : IAsyncStateMachine
	{
		[Token(Token = "0x400016A")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x400016B")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

		[Token(Token = "0x400016C")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		public string path;

		[Token(Token = "0x400016D")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		private UnityWebRequest _003Crequest_003E5__2;

		[Token(Token = "0x400016E")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x30")]
		private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

		[Token(Token = "0x400016F")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x38")]
		private TaskAwaiter<bool> _003C_003Eu__2;

		[Token(Token = "0x60002CB")]
		[Address(RVA = "0x1BEB8A8", Offset = "0x1BE78A8", Length = "0x60C")]
		private unsafe void MoveNext()
		{
			bool flag = _003C_003E1__state < 2;
			object obj = !flag;
			bool flag2 = (byte)(int)(~obj) != 0;
			IntPtr intPtr = default;
			UnityWebRequest unityWebRequest = (UnityWebRequest)(nint)intPtr;
			if (!flag2)
			{
				UnityWebRequest unityWebRequest2 = UnityWebRequest.Get(path);
				object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 40));
				obj2 = unityWebRequest2;
				// not recovered: Method not found @1833880
				unityWebRequest = unityWebRequest2;
			}
			YieldAwaitable.YieldAwaiter yieldAwaiter = default;
			YieldAwaitable.YieldAwaiter awaiter;
			int num;
			object obj3;
			object obj4;
			NullReferenceException ex;
			OutOfMemoryException ex2;
			object obj5;
			YieldAwaitable yieldAwaitable;
			TaskAwaiter<bool> taskAwaiter;
			YieldAwaitable.YieldAwaiter yieldAwaiter2;
			int num2;
			if (_003C_003E1__state != 0)
			{
				bool flag3 = _003C_003E1__state < 1;
				obj = !flag3;
				if (_003C_003E1__state == 1)
				{
					_ = 0;
					yieldAwaiter = (YieldAwaitable.YieldAwaiter)4294967295L;
					yieldAwaitable = (YieldAwaitable)0;
					awaiter = (YieldAwaitable.YieldAwaiter)0;
					// not recovered: Unmanaged memory load: [v74 @ stack_-28_v2 (System.Runtime.CompilerServices.YieldAwaitable+YieldAwaiter)+38]
					taskAwaiter = (TaskAwaiter<bool>)0;
					num = -1;
					num2 = -1;
					goto IL_0481;
				}
				// not recovered: Unmanaged memory load: [v74 @ stack_-28_v2 (System.Runtime.CompilerServices.YieldAwaitable+YieldAwaiter)+28]
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [v74 @ stack_-28_v2 (System.Runtime.CompilerServices.YieldAwaitable+YieldAwaiter)+28]
					UnityWebRequestAsyncOperation unityWebRequestAsyncOperation = ((UnityWebRequest)0).SendWebRequest();
					yieldAwaitable = (YieldAwaitable)0;
					obj3 = 0;
					obj4 = 0;
					awaiter = (YieldAwaitable.YieldAwaiter)0;
					num = _003C_003E1__state;
					num2 = (int)(&yieldAwaiter);
					unityWebRequest = null;
					goto IL_02d5;
				}
				ex = new NullReferenceException();
				ex2 = null;
				obj5 = 0;
				yieldAwaiter2 = yieldAwaiter;
				yieldAwaitable = (YieldAwaitable)0;
				awaiter = (YieldAwaitable.YieldAwaiter)0;
				taskAwaiter = (TaskAwaiter<bool>)0;
				num = _003C_003E1__state;
				num2 = (int)(&yieldAwaiter);
				goto IL_0b69;
			}
			_ = 0;
			yieldAwaiter = (YieldAwaitable.YieldAwaiter)4294967295L;
			yieldAwaitable = (YieldAwaitable)0;
			obj3 = 1;
			obj4 = 0;
			// not recovered: Unmanaged memory load: [v74 @ stack_-28_v2 (System.Runtime.CompilerServices.YieldAwaitable+YieldAwaiter)+30]
			awaiter = (YieldAwaitable.YieldAwaiter)0;
			num = -1;
			num2 = -1;
			goto IL_02c2;
			IL_063c:
			// not recovered: Method not found @186D9C8
			ref _003CExistsInternalAsync_003Ed__13 reference = ref *(_003CExistsInternalAsync_003Ed__13*)null;
			goto IL_0b4a;
			IL_0b4a:
			// not recovered: Unmanaged memory load: [v636 @ X0_v26+8]
			unityWebRequest = (UnityWebRequest)0;
			// not recovered: Indirect call: [v636 @ X0_v26] (should have been resolved before IL gen)
			goto IL_0af9;
			IL_02c2:
			awaiter.GetResult();
			unityWebRequest = null;
			goto IL_02d5;
			IL_0af9:
			bool flag4 = ex2 == null;
			object obj6 = !flag4;
			if (obj6 != null)
			{
				goto IL_07f9;
			}
			bool flag5 = obj5 == null;
			object obj7 = !flag5;
			OutOfMemoryException ex3 = ex2;
			if (obj7 != null)
			{
				goto IL_0807;
			}
			object obj8;
			if ((nint)obj8 != 10)
			{
				bool flag6 = obj8 == null;
				object obj9 = !flag6;
				if (obj9 == null)
				{
					object obj10 = -1;
					goto IL_0bbb;
				}
				return;
			}
			yieldAwaiter = (YieldAwaitable.YieldAwaiter)4294967294L;
			object obj11 = yieldAwaiter + 40;
			obj11 = 0;
			// not recovered: Method not found @1833880
			object obj12;
			bool flag7 = obj12 == null;
			object obj13 = !flag7;
			if (obj13 == null)
			{
			}
			AsyncTaskMethodBuilder<bool> asyncTaskMethodBuilder = (AsyncTaskMethodBuilder<bool>)(yieldAwaiter + 8);
			bool result;
			((AsyncTaskMethodBuilder<bool>*)asyncTaskMethodBuilder)->SetResult(result);
			return;
			IL_0807:
			// not recovered: Method not found @186C100
			goto IL_0816;
			IL_0824:
			ex = new NullReferenceException();
			goto IL_0b69;
			IL_0b69:
			object obj21 = default;
			if ((nint)unityWebRequest == 2)
			{
				// not recovered: Method not found @3AE3D70
				// not recovered: Method not found @3AE3D80
				obj5 = 1;
			}
			else
			{
				if ((nint)unityWebRequest != 1)
				{
					// not recovered: Method not found @15D5694
					bool flag8 = (nint)unityWebRequest != 1;
					NullReferenceException ex4 = ex;
					if (!flag8)
					{
						// not recovered: Method not found @3AE3D70
						// not recovered: Unmanaged memory load: [3CD4FE8]
						object obj14 = 0;
						object obj16 = default;
						object obj15 = obj16;
						// not recovered: Method not found @1834088
						object obj18 = default;
						object obj17 = obj18 & 1;
						if (obj17 != null)
						{
							object obj19 = 0;
							object obj20 = (object)(&obj21);
							// not recovered: Method not found @3AE3D80
							obj12 = 0;
							object obj10 = 0;
							goto IL_0bbb;
						}
						// not recovered: Method not found @3AE3E10
						object obj22 = obj16;
						unityWebRequest = (UnityWebRequest)(61775872 + 568);
						// not recovered: Method not found @3AE3E20
						// not recovered: Method not found @3AE3D80
						reference = ref *(_003CExistsInternalAsync_003Ed__13*)null;
						NullReferenceException ex5 = default;
						ex4 = ex5;
					}
					// not recovered: Method not found @1924FDC
					// not recovered: Method not found @15D4904
					return;
				}
				// not recovered: Method not found @3AE3D70
				// not recovered: Method not found @3AE3D80
				object obj23 = default;
				ex2 = (OutOfMemoryException)obj23;
			}
			obj8 = 0;
			obj12 = 0;
			result = false;
			goto IL_09f5;
			IL_02d5:
			// not recovered: Unmanaged memory load: [v74 @ stack_-28_v2 (System.Runtime.CompilerServices.YieldAwaitable+YieldAwaiter)+28]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v74 @ stack_-28_v2 (System.Runtime.CompilerServices.YieldAwaitable+YieldAwaiter)+28]
				if (!((UnityWebRequest)0).isDone)
				{
					bool flag9 = obj4 == null;
					object obj24 = !flag9;
					if (obj24 == null)
					{
						obj4 = 1;
					}
					YieldAwaitable yieldAwaitable2 = Task.Yield();
					YieldAwaitable.YieldAwaiter awaiter2 = yieldAwaitable.GetAwaiter();
					bool flag10 = obj3 == null;
					object obj25 = !flag10;
					if (obj25 == null)
					{
						obj3 = 1;
					}
					bool isCompleted = awaiter.IsCompleted;
					bool flag11 = !isCompleted;
					yieldAwaitable = yieldAwaitable2;
					if (!flag11)
					{
						goto IL_02c2;
					}
					yieldAwaiter = (YieldAwaitable.YieldAwaiter)0;
					((_003CExistsInternalAsync_003Ed__13*)(nint)yieldAwaiter)->_003C_003Eu__1 = awaiter;
					// not recovered: Unmanaged memory load: [3CE1E10]
					object obj26 = 0;
					object obj27 = obj26;
					AsyncTaskMethodBuilder<bool> asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder<bool>)(yieldAwaiter + 8);
					((AsyncTaskMethodBuilder<bool>*)asyncTaskMethodBuilder2)->AwaitUnsafeOnCompleted(ref awaiter, ref *(_003CExistsInternalAsync_003Ed__13*)yieldAwaiter);
					reference = ref *(_003CExistsInternalAsync_003Ed__13*)yieldAwaiter;
					yieldAwaiter2 = awaiter;
					obj12 = 1;
					taskAwaiter = (TaskAwaiter<bool>)0;
					num = 0;
					unityWebRequest = (UnityWebRequest)(&awaiter);
				}
				else
				{
					// not recovered: Unmanaged memory load: [v74 @ stack_-28_v2 (System.Runtime.CompilerServices.YieldAwaitable+YieldAwaiter)+28]
					bool flag12 = (nint)0 == 0;
					ex2 = null;
					obj5 = 0;
					yieldAwaiter2 = yieldAwaiter;
					taskAwaiter = (TaskAwaiter<bool>)0;
					unityWebRequest = null;
					if (flag12)
					{
						goto IL_0816;
					}
					// not recovered: Unmanaged memory load: [v74 @ stack_-28_v2 (System.Runtime.CompilerServices.YieldAwaitable+YieldAwaiter)+28]
					UnityWebRequest.Result result2 = ((UnityWebRequest)0).result;
					bool flag13 = obj4 == null;
					object obj28 = !flag13;
					if (obj28 == null)
					{
					}
					object obj29 = result2 - 1;
					bool result3 = obj29 == null;
					// not recovered: Unmanaged memory load: [3CE1E18]
					object obj30 = 0;
					unityWebRequest = (UnityWebRequest)obj30;
					Task<bool> task = Task.FromResult(result3);
					bool flag14 = task == null;
					ex2 = null;
					obj5 = 0;
					yieldAwaiter2 = yieldAwaiter;
					taskAwaiter = (TaskAwaiter<bool>)0;
					if (flag14)
					{
						goto IL_0824;
					}
					// not recovered: Method not found @23A211C
					// not recovered: Method not found @2380FC0
					object obj32 = default;
					object obj31 = obj32 & 1;
					bool flag15 = obj31 == null;
					TaskAwaiter<bool> awaiter3 = default;
					taskAwaiter = awaiter3;
					if (!flag15)
					{
						goto IL_0481;
					}
					yieldAwaiter = (YieldAwaitable.YieldAwaiter)1;
					object obj33 = yieldAwaiter + 56;
					obj33 = awaiter3;
					// not recovered: Method not found @1833880
					reference = ref *(_003CExistsInternalAsync_003Ed__13*)yieldAwaiter;
					// not recovered: Unmanaged memory load: [3CE1E08]
					object obj34 = 0;
					object obj27 = obj34;
					AsyncTaskMethodBuilder<bool> asyncTaskMethodBuilder3 = (AsyncTaskMethodBuilder<bool>)(yieldAwaiter + 8);
					((AsyncTaskMethodBuilder<bool>*)asyncTaskMethodBuilder3)->AwaitUnsafeOnCompleted(ref awaiter3, ref *(_003CExistsInternalAsync_003Ed__13*)yieldAwaiter);
					yieldAwaiter2 = yieldAwaiter;
					obj12 = 1;
					num = 1;
					unityWebRequest = (UnityWebRequest)(&awaiter3);
				}
				ex2 = null;
				obj5 = 0;
				obj8 = 8;
				result = false;
				goto IL_09f5;
			}
			NullReferenceException ex6 = new NullReferenceException();
			ex2 = null;
			obj5 = 0;
			yieldAwaiter2 = yieldAwaiter;
			taskAwaiter = (TaskAwaiter<bool>)0;
			goto IL_07f9;
			IL_0481:
			bool result4 = taskAwaiter.GetResult();
			ex2 = null;
			obj5 = 0;
			yieldAwaiter2 = yieldAwaiter;
			obj8 = 10;
			obj12 = 0;
			unityWebRequest = null;
			result = result4;
			goto IL_09f5;
			IL_0816:
			NullReferenceException ex7 = new NullReferenceException();
			goto IL_0824;
			IL_09f5:
			object obj35 = (object)(&num);
			object obj36 = obj35 & 0x80000000L;
			if (obj36 != null)
			{
				int num3 = (int)(&yieldAwaiter);
				int value = ((int*)num3)->m_value;
				// not recovered: Unmanaged memory load: [v357 @ X8_v24 (System.Int32)+28]
				object obj37 = 0;
				// not recovered: Unmanaged memory load: [v357 @ X8_v24 (System.Int32)+28]
				if ((nint)0 != 0)
				{
					object obj38 = obj37;
					// not recovered: Unmanaged memory load: [3CD4D08]
					num2 = 0;
					// not recovered: Unmanaged memory load: [v440 @ X8_v25+126]
					yieldAwaiter2 = (YieldAwaitable.YieldAwaiter)0;
					// not recovered: Unmanaged memory load: [v440 @ X8_v25+126]
					if ((nint)0 == 0)
					{
						goto IL_063c;
					}
					// not recovered: Unmanaged memory load: [v440 @ X8_v25+90]
					int num4 = (int)((nint)0 + (nint)8);
					while (true)
					{
						// not recovered: Unmanaged memory load: [v583 @ X10_v11 (System.Int32)-8]
						if ((nint)0 == ((int*)num2)->m_value)
						{
							break;
						}
						// not recovered: Unmanaged memory load: [v440 @ X8_v25+126]
						yieldAwaiter2 = (YieldAwaitable.YieldAwaiter)(-1);
						num2 = num4 + 16;
						bool flag16 = yieldAwaiter2 != (YieldAwaitable.YieldAwaiter)(object)1;
						num4 = num2;
						if (flag16)
						{
							continue;
						}
						goto IL_063c;
					}
					yieldAwaiter2 = (YieldAwaitable.YieldAwaiter)((int*)num4)->m_value;
					object obj39 = obj38 + ((int*)num4)->m_value;
					object obj40 = obj39 + 304;
					num2 = num4;
					goto IL_0b4a;
				}
			}
			goto IL_0af9;
			IL_0bbb:
			yieldAwaiter = (YieldAwaitable.YieldAwaiter)4294967294L;
			object obj41 = (object)(&obj21);
			object obj42 = yieldAwaiter + 40;
			obj42 = 0;
			// not recovered: Method not found @1833880
			// not recovered: Method not found @18338E0
			bool flag17 = obj12 == null;
			object obj43 = !flag17;
			if (obj43 == null)
			{
			}
			// not recovered: Method not found @18338E0
			AsyncTaskMethodBuilder<bool> asyncTaskMethodBuilder4 = (AsyncTaskMethodBuilder<bool>)(yieldAwaiter + 8);
			// not recovered: Unmanaged memory load: [v764 @ X8_v7+v759 @ X19_v4*8]
			((AsyncTaskMethodBuilder<bool>*)asyncTaskMethodBuilder4)->SetException((Exception)0);
			return;
			IL_07f9:
			ex3 = new OutOfMemoryException();
			goto IL_0807;
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x60002CC")]
		[Address(RVA = "0x1BEBEB4", Offset = "0x1BE7EB4", Length = "0x68")]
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

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	[Token(Token = "0x2000099")]
	private struct _003CFileExistsAsync_003Ed__12 : IAsyncStateMachine
	{
		[Token(Token = "0x4000170")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x4000171")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

		[Token(Token = "0x4000172")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		public string path;

		[Token(Token = "0x4000173")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		private TaskAwaiter<bool> _003C_003Eu__1;

		[Token(Token = "0x60002CD")]
		[Address(RVA = "0x1BEBF1C", Offset = "0x1BE7F1C", Length = "0x238")]
		private unsafe void MoveNext()
		{
			TaskAwaiter<bool> taskAwaiter;
			if (_003C_003E1__state != 0)
			{
				Task<bool> task = ExistsInternalAsync(path, isDirectory: false);
				if (task == null)
				{
					NullReferenceException ex = new NullReferenceException();
					bool flag = false;
					NullReferenceException ex2 = ex;
					// not recovered: Method not found @1924FDC
					// not recovered: Method not found @15D4904
					return;
				}
				// not recovered: Method not found @23A211C
				// not recovered: Method not found @2380FC0
				object obj2 = default;
				object obj = obj2 & 1;
				bool flag2 = obj == null;
				object obj3 = !flag2;
				TaskAwaiter<bool> awaiter = default;
				taskAwaiter = awaiter;
				if (obj3 == null)
				{
					_003C_003E1__state = 0;
					object obj4 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 40));
					obj4 = awaiter;
					// not recovered: Method not found @1833880
					AsyncTaskMethodBuilder<bool> asyncTaskMethodBuilder = (AsyncTaskMethodBuilder<bool>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					((AsyncTaskMethodBuilder<bool>*)asyncTaskMethodBuilder)->AwaitUnsafeOnCompleted(ref awaiter, ref this);
					return;
				}
			}
			else
			{
				_003C_003Eu__1 = (TaskAwaiter<bool>)0;
				_003C_003E1__state = -1;
				taskAwaiter = _003C_003Eu__1;
			}
			bool result = taskAwaiter.GetResult();
			_003C_003E1__state = -2;
			AsyncTaskMethodBuilder<bool> asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder<bool>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			((AsyncTaskMethodBuilder<bool>*)asyncTaskMethodBuilder2)->SetResult(result);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x60002CE")]
		[Address(RVA = "0x1BEC154", Offset = "0x1BE8154", Length = "0x68")]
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

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	[Token(Token = "0x200009A")]
	private struct _003CWriteFileAsync_003Ed__6 : IAsyncStateMachine
	{
		[Token(Token = "0x4000174")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x4000175")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder _003C_003Et__builder;

		[Token(Token = "0x4000176")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		public string filePath;

		[Token(Token = "0x4000177")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		public bool createDirectory;

		[Token(Token = "0x4000178")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x30")]
		public string content;

		[Token(Token = "0x4000179")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x38")]
		private StreamWriter _003Cwriter_003E5__2;

		[Token(Token = "0x400017A")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x40")]
		private object _003C_003E7__wrap2;

		[Token(Token = "0x400017B")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x48")]
		private int _003C_003E7__wrap3;

		[Token(Token = "0x400017C")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x50")]
		private TaskAwaiter _003C_003Eu__1;

		[Token(Token = "0x400017D")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x58")]
		private ValueTaskAwaiter _003C_003Eu__2;

		[Token(Token = "0x60002CF")]
		[Address(RVA = "0x1BEC1BC", Offset = "0x1BE81BC", Length = "0x5F0")]
		private unsafe void MoveNext()
		{
			object obj3 = default;
			TaskAwaiter awaiter2 = default;
			string text;
			if (_003C_003E1__state != 0)
			{
				if (_003C_003E1__state == 1)
				{
					// not recovered: Unmanaged memory load: [3CE1E50]
					object obj = 0;
					_003C_003E1__state = -1;
					_003C_003Eu__2 = (ValueTaskAwaiter)0;
					_ = 0;
					object obj2 = obj;
					// not recovered: Unmanaged memory load: [v74 @ X0_v104+DC]
					if ((nint)0 != 0)
					{
						obj3 = 0;
						ValueTaskAwaiter valueTaskAwaiter = _003C_003Eu__2;
					}
					else
					{
						obj3 = 0;
						ValueTaskAwaiter valueTaskAwaiter = _003C_003Eu__2;
					}
					goto IL_03e6;
				}
				// not recovered: Unmanaged memory load: [3CE1E40]
				object obj4 = 0;
				FileInfo fileInfo = new FileInfo(filePath);
				object obj5;
				if (~(createDirectory ? 1u : 0u) == 0)
				{
					bool flag = fileInfo == null;
					obj5 = 0;
					text = filePath;
					if (flag)
					{
						goto IL_0622;
					}
					DirectoryInfo directory = fileInfo.Directory;
					if (directory != null)
					{
						DirectoryInfo directory2 = fileInfo.Directory;
						CreateDirectory(directory2);
					}
				}
				// not recovered: Unmanaged memory load: [3CE1E48]
				object obj6 = 0;
				StreamWriter streamWriter = new StreamWriter(filePath);
				object obj7 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 56));
				obj7 = streamWriter;
				// not recovered: Method not found @1833880
				object obj8 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 64));
				obj8 = 0;
				// not recovered: Method not found @1833880
				StreamWriter streamWriter2 = _003Cwriter_003E5__2;
				_003C_003E7__wrap3 = 0;
				bool flag2 = _003Cwriter_003E5__2 == null;
				obj5 = 0;
				text = null;
				if (flag2)
				{
					goto IL_0606;
				}
				nint num = (nint)streamWriter2;
				text = content;
				// not recovered: Unmanaged memory load: [v116 @ X8_v47 (Il2CppClass<System.IO.StreamWriter>)+288]
				obj5 = 0;
				// not recovered: Indirect call: [v116 @ X8_v47 (Il2CppClass<System.IO.StreamWriter>)+280] (should have been resolved before IL gen)
				Task task = default;
				if (task == null)
				{
					goto IL_0614;
				}
				TaskAwaiter awaiter = task.GetAwaiter();
				if (!awaiter2.IsCompleted)
				{
					_003C_003E1__state = 0;
					object obj9 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 80));
					obj9 = awaiter2;
					// not recovered: Method not found @1833880
					AsyncTaskMethodBuilder asyncTaskMethodBuilder = (AsyncTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder)->AwaitUnsafeOnCompleted(ref awaiter2, ref this);
					return;
				}
			}
			else
			{
				_003C_003Eu__1 = (TaskAwaiter)0;
				_003C_003E1__state = -1;
				awaiter2 = _003C_003Eu__1;
			}
			awaiter2.GetResult();
			_003C_003E7__wrap3 = 1;
			StreamWriter streamWriter3 = _003Cwriter_003E5__2;
			bool flag3 = _003Cwriter_003E5__2 == null;
			object obj10 = 0;
			obj3 = 0;
			if (!flag3)
			{
				nint num2 = (nint)streamWriter3;
				// not recovered: Indirect call: [v219 @ X8_v29 (Il2CppClass<System.IO.StreamWriter>)+1D0] (should have been resolved before IL gen)
				ValueTask valueTask = default;
				ValueTaskAwaiter awaiter3 = valueTask.GetAwaiter();
				// not recovered: Method not found @1BED04C
				object obj12 = default;
				object obj11 = obj12 & 1;
				bool flag4 = obj11 == null;
				object obj13 = !flag4;
				obj3 = 0;
				if (obj13 == null)
				{
					_003C_003E1__state = 1;
					ValueTaskAwaiter valueTaskAwaiter = default;
					_003C_003Eu__2 = valueTaskAwaiter;
					object obj14 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 88));
					// not recovered: Method not found @1833880
					AsyncTaskMethodBuilder asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder2)->AwaitUnsafeOnCompleted(ref valueTaskAwaiter, ref this);
					return;
				}
				goto IL_03e6;
			}
			goto IL_03fe;
			IL_0614:
			NullReferenceException ex = new NullReferenceException();
			goto IL_0622;
			IL_0622:
			NullReferenceException ex2 = new NullReferenceException();
			bool flag5 = (nint)text != 1;
			NullReferenceException ex3 = ex2;
			if (!flag5)
			{
				// not recovered: Method not found @3AE3D70
				// not recovered: Unmanaged memory load: [3CD4FE8]
				object obj15 = 0;
				object obj17 = default;
				object obj16 = obj17;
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
					object obj24 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 56));
					obj24 = 0;
					// not recovered: Method not found @1833880
					// not recovered: Method not found @18338E0
					bool flag6 = obj3 == null;
					object obj25 = !flag6;
					if (obj25 == null)
					{
					}
					AsyncTaskMethodBuilder asyncTaskMethodBuilder3 = (AsyncTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					// not recovered: Unmanaged memory load: [v617 @ X20_v6+v494 @ X21_v5*8]
					((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder3)->SetException((Exception)0);
					return;
				}
				// not recovered: Method not found @3AE3E10
				object obj26 = obj17;
				text = (string)(61775872 + 568);
				// not recovered: Method not found @3AE3E20
				// not recovered: Method not found @3AE3D80
				object obj5 = 0;
				NullReferenceException ex4 = default;
				ex3 = ex4;
			}
			// not recovered: Method not found @1924FDC
			// not recovered: Method not found @15D4904
			return;
			IL_050f:
			object obj27;
			if (_003C_003E7__wrap3 != 1)
			{
				obj27 = 0;
				// not recovered: Method not found @1833880
				object obj28 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 56));
				obj28 = 0;
				// not recovered: Method not found @1833880
			}
			object obj29 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 56));
			obj29 = 0;
			_003C_003E1__state = -2;
			AsyncTaskMethodBuilder asyncTaskMethodBuilder4 = (AsyncTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			// not recovered: Method not found @1833880
			bool flag7 = obj3 == null;
			object obj30 = !flag7;
			if (obj30 == null)
			{
			}
			((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder4)->SetResult();
			return;
			IL_05f8:
			NullReferenceException ex5 = new NullReferenceException();
			goto IL_0606;
			IL_03e6:
			// not recovered: Method not found @1BED18C
			obj10 = 0;
			goto IL_03fe;
			IL_03fe:
			obj27 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 64));
			Exception ex6 = (Exception)obj27;
			if (obj27 == null)
			{
				goto IL_050f;
			}
			// not recovered: Unmanaged memory load: [3CD4FE8]
			object obj31 = 0;
			nint num3 = (nint)ex6;
			object obj32 = obj31;
			// not recovered: Unmanaged memory load: [v233 @ X9_v10 (Il2CppClass<System.Exception>)+128]
			nint num4 = 0;
			// not recovered: Unmanaged memory load: [v234 @ X8_v25+128]
			bool flag8 = num4 < 0;
			object obj33 = !flag8;
			object obj34 = ~obj33;
			if (obj34 == null)
			{
				// not recovered: Unmanaged memory load: [v233 @ X9_v10 (Il2CppClass<System.Exception>)+A8]
				nint num5 = 0;
				// not recovered: Unmanaged memory load: [v234 @ X8_v25+128]
				object obj35 = num5 + 0;
				// not recovered: Unmanaged memory load: [v352 @ X9_v14-8]
				if (0 == (nint)obj32)
				{
					ExceptionDispatchInfo exceptionDispatchInfo = ExceptionDispatchInfo.Capture((Exception)obj27);
					bool flag9 = exceptionDispatchInfo == null;
					text = null;
					if (!flag9)
					{
						exceptionDispatchInfo.Throw();
						goto IL_050f;
					}
					goto IL_05f8;
				}
			}
			// not recovered: Method not found @18338E0
			ArgumentNullException ex7 = new ArgumentNullException();
			string text2 = default;
			text = text2;
			goto IL_05f8;
			IL_0606:
			NullReferenceException ex8 = new NullReferenceException();
			goto IL_0614;
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x60002D0")]
		[Address(RVA = "0x1BEC7AC", Offset = "0x1BE87AC", Length = "0x68")]
		private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			AsyncTaskMethodBuilder asyncTaskMethodBuilder = (AsyncTaskMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder)->SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[Token(Token = "0x60002B7")]
	[Address(RVA = "0x1BD6FB4", Offset = "0x1BD2FB4", Length = "0x4")]
	public static string ReadAllText(string path)
	{
		return AndroidFileIOHelper.ReadAllText(path);
	}

	[Token(Token = "0x60002B8")]
	[Address(RVA = "0x1BDCB08", Offset = "0x1BD8B08", Length = "0xC")]
	public static IEnumerable<string> GetFileSystemEntries(string path, string pattern, bool recursive = true)
	{
		return Directory.EnumerateFileSystemEntries(path, pattern, recursive ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly);
	}

	[Token(Token = "0x60002B9")]
	[Address(RVA = "0x1BD6BEC", Offset = "0x1BD2BEC", Length = "0x58")]
	public static string CombinePaths(params string[] paths)
	{
		return Path.Combine(paths);
	}

	[Token(Token = "0x60002BA")]
	[Address(RVA = "0x1BDC49C", Offset = "0x1BD849C", Length = "0x58")]
	public static string GetFullPath(string path)
	{
		return Path.GetFullPath(path);
	}

	[Token(Token = "0x60002BB")]
	[Address(RVA = "0x1BEAE84", Offset = "0x1BE6E84", Length = "0x58")]
	public static string GetFileName(string path)
	{
		return Path.GetFileName(path);
	}

	[Token(Token = "0x60002BC")]
	[Address(RVA = "0x1BEAEDC", Offset = "0x1BE6EDC", Length = "0x134")]
	public static void WriteFile(string filePath, string content, bool createDirectory = true)
	{
		// not recovered: Unmanaged memory load: [3CE1DB0]
		object obj = 0;
		object obj2 = new object();
		// not recovered: Unmanaged memory load: [3CE1DB8]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CE1DC0]
		object obj4 = 0;
		object obj5 = obj2 + 16;
		obj5 = filePath;
		// not recovered: Method not found @1833880
		object obj6 = obj2 + 24;
		obj6 = content;
		// not recovered: Method not found @1833880
		Func<System.__Canon> function = new Func<System.__Canon>(obj2, (IntPtr)obj4);
		Task task = Task.Run((Func<Task>)(object)function);
		TaskAwaiter awaiter = task.GetAwaiter();
		TaskAwaiter taskAwaiter = default;
		taskAwaiter.GetResult();
	}

	[AsyncStateMachine(typeof(_003CWriteFileAsync_003Ed__6))]
	[Token(Token = "0x60002BD")]
	[Address(RVA = "0x1BEB018", Offset = "0x1BE7018", Length = "0xF4")]
	public unsafe static Task WriteFileAsync(string filePath, string content, bool createDirectory = true)
	{
		AsyncTaskMethodBuilder asyncTaskMethodBuilder = AsyncTaskMethodBuilder.Create();
		_003CWriteFileAsync_003Ed__6 stateMachine = default;
		object obj = (nint)(&stateMachine) | (nint)8;
		// not recovered: Method not found @1833880
		object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref stateMachine, 32));
		// not recovered: Method not found @1833880
		object obj3 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref stateMachine, 48));
		// not recovered: Method not found @1833880
		AsyncTaskMethodBuilder asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder)((nint)(&stateMachine) | (nint)8);
		((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder2)->Start(ref stateMachine);
		AsyncTaskMethodBuilder asyncTaskMethodBuilder3 = (AsyncTaskMethodBuilder)((nint)(&stateMachine) | (nint)8);
		return ((AsyncTaskMethodBuilder*)asyncTaskMethodBuilder3)->Task;
	}

	[Token(Token = "0x60002BE")]
	[Address(RVA = "0x1BEB10C", Offset = "0x1BE710C", Length = "0xB4")]
	private static void CreateDirectory(DirectoryInfo dInfo)
	{
		if (dInfo != null)
		{
			dInfo.Create();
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

	[Token(Token = "0x60002BF")]
	[Address(RVA = "0x1BDC4F4", Offset = "0x1BD84F4", Length = "0x8")]
	public static bool DirectoryExists(string path)
	{
		return ExistsInternal(path, isDirectory: true);
	}

	[Token(Token = "0x60002C0")]
	[Address(RVA = "0x1BD6FB0", Offset = "0x1BD2FB0", Length = "0x4")]
	public static bool FileExists(string path)
	{
		return AndroidFileIOHelper.FileExists(path);
	}

	[Token(Token = "0x60002C1")]
	[Address(RVA = "0x1BEB1C0", Offset = "0x1BE71C0", Length = "0x54")]
	private static bool ExistsInternal(string path, bool isDirectory = false)
	{
		bool flag = !isDirectory;
		object obj = !flag;
		if (obj == null)
		{
			return AndroidFileIOHelper.FileExists(path);
		}
		// not recovered: Unmanaged memory load: [3CD4FE8]
		object obj2 = 0;
		string message = default;
		Exception ex = new Exception(message);
		// not recovered: Method not found @18338E0
		// not recovered: Method not found @18338E0
		ArgumentNullException ex2 = new ArgumentNullException();
		return (byte)(int)ex2 != 0;
	}

	[AsyncStateMachine(typeof(_003CDirectoryExistsAsync_003Ed__11))]
	[Token(Token = "0x60002C2")]
	[Address(RVA = "0x1BEB214", Offset = "0x1BE7214", Length = "0xD8")]
	public unsafe static Task<bool> DirectoryExistsAsync(string path)
	{
		// not recovered: Method not found @22DEB64
		_003CDirectoryExistsAsync_003Ed__11 stateMachine = default;
		object obj = (nint)(&stateMachine) | (nint)8;
		// not recovered: Method not found @1833880
		object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref stateMachine, 32));
		// not recovered: Method not found @1833880
		AsyncTaskMethodBuilder<bool> asyncTaskMethodBuilder = (AsyncTaskMethodBuilder<bool>)((nint)(&stateMachine) | (nint)8);
		((AsyncTaskMethodBuilder<bool>*)asyncTaskMethodBuilder)->Start(ref stateMachine);
		AsyncTaskMethodBuilder<bool> asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder<bool>)((nint)(&stateMachine) | (nint)8);
		return ((AsyncTaskMethodBuilder<bool>*)asyncTaskMethodBuilder2)->Task;
	}

	[AsyncStateMachine(typeof(_003CFileExistsAsync_003Ed__12))]
	[Token(Token = "0x60002C3")]
	[Address(RVA = "0x1BD7B98", Offset = "0x1BD3B98", Length = "0xD8")]
	public unsafe static Task<bool> FileExistsAsync(string path)
	{
		// not recovered: Method not found @22DEB64
		_003CFileExistsAsync_003Ed__12 stateMachine = default;
		object obj = (nint)(&stateMachine) | (nint)8;
		// not recovered: Method not found @1833880
		object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref stateMachine, 32));
		// not recovered: Method not found @1833880
		AsyncTaskMethodBuilder<bool> asyncTaskMethodBuilder = (AsyncTaskMethodBuilder<bool>)((nint)(&stateMachine) | (nint)8);
		((AsyncTaskMethodBuilder<bool>*)asyncTaskMethodBuilder)->Start(ref stateMachine);
		AsyncTaskMethodBuilder<bool> asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder<bool>)((nint)(&stateMachine) | (nint)8);
		return ((AsyncTaskMethodBuilder<bool>*)asyncTaskMethodBuilder2)->Task;
	}

	[AsyncStateMachine(typeof(_003CExistsInternalAsync_003Ed__13))]
	[Token(Token = "0x60002C4")]
	[Address(RVA = "0x1BEB2EC", Offset = "0x1BE72EC", Length = "0xD8")]
	private unsafe static Task<bool> ExistsInternalAsync(string path, bool isDirectory)
	{
		// not recovered: Method not found @22DEB64
		_003CExistsInternalAsync_003Ed__13 stateMachine = default;
		object obj = (nint)(&stateMachine) | (nint)8;
		// not recovered: Method not found @1833880
		object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref stateMachine, 32));
		// not recovered: Method not found @1833880
		AsyncTaskMethodBuilder<bool> asyncTaskMethodBuilder = (AsyncTaskMethodBuilder<bool>)((nint)(&stateMachine) | (nint)8);
		((AsyncTaskMethodBuilder<bool>*)asyncTaskMethodBuilder)->Start(ref stateMachine);
		AsyncTaskMethodBuilder<bool> asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder<bool>)((nint)(&stateMachine) | (nint)8);
		return ((AsyncTaskMethodBuilder<bool>*)asyncTaskMethodBuilder2)->Task;
	}

	[Token(Token = "0x60002C5")]
	[Address(RVA = "0x1BEB3C4", Offset = "0x1BE73C4", Length = "0x1A8")]
	public static string GetProjectPath()
	{
		// not recovered: Unmanaged memory load: [3CD4B68]
		object obj = 0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		string currentDirectory = Directory.GetCurrentDirectory();
		string[] array = default;
		bool flag = array == null;
		bool flag2 = true;
		if (!flag)
		{
			bool flag3 = array.Length == 0;
			string text = (string)2;
			if (!flag3)
			{
				object obj2 = array + 32;
				obj2 = currentDirectory;
				// not recovered: Method not found @1833880
				// not recovered: Unmanaged memory load: [v93 @ X20_v5-8]
				object obj3 = 0 & 0xFFFFFFFEL;
				bool flag4 = obj3 == null;
				text = currentDirectory;
				if (!flag4)
				{
					// not recovered: Unmanaged memory load: [3CE1DE0]
					object obj4 = 0;
					object obj5 = array + 40;
					obj5 = obj4;
					// not recovered: Method not found @1833880
					string text2 = CombinePaths(array);
					bool flag5 = ExistsInternal(text2, isDirectory: true);
					bool flag6 = !flag5;
					flag2 = true;
					if (flag6)
					{
						// not recovered: Method not found @18338E0
						string message = default;
						DirectoryNotFoundException ex = new DirectoryNotFoundException(message);
						// not recovered: Method not found @18338E0
						// not recovered: Method not found @18338E0
						return (string)(object)new ArgumentNullException();
					}
					// not recovered: Unknown call target operand: "SzArrayNew"
					string[] array2 = default;
					bool flag7 = array2 == null;
					flag2 = true;
					if (flag7)
					{
						goto IL_023c;
					}
					bool flag8 = array2.Length == 0;
					text = (string)2;
					if (!flag8)
					{
						object obj6 = array2 + 32;
						obj6 = text2;
						// not recovered: Method not found @1833880
						// not recovered: Unmanaged memory load: [v109 @ X21_v7-8]
						object obj7 = 0 & 0xFFFFFFFEL;
						bool flag9 = obj7 == null;
						text = text2;
						if (!flag9)
						{
							// not recovered: Unmanaged memory load: [3CE1DD8]
							object obj8 = 0;
							object obj9 = array2 + 40;
							obj9 = obj8;
							// not recovered: Method not found @1833880
							string path = CombinePaths(array2);
							return Path.GetFullPath(path);
						}
					}
				}
			}
			IndexOutOfRangeException ex2 = new IndexOutOfRangeException();
			flag2 = (byte)(int)text != 0;
		}
		goto IL_023c;
		IL_023c:
		throw new NullReferenceException();
	}

	[Token(Token = "0x60002C6")]
	[Address(RVA = "0x1BEB56C", Offset = "0x1BE756C", Length = "0x8C")]
	public unsafe static void NormalizePath(ref string path)
	{
		// not recovered: Unmanaged memory load: [3CD82D8]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v46 @ X8_v4+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v49 @ X8_v5+A]
		char c = (((nint)0 != 92) ? '\\' : '/');
		string obj4 = path;
		char oldChar = c;
		// not recovered: Unmanaged memory load: [v49 @ X8_v5+A]
		string text = obj4.Replace(oldChar, '\0');
		ref string reference = ref *(string*)text;
		// not recovered: Method not found @1833880
	}
}
