using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace Deloadify;

[Serializable]
[Token(Token = "0x200027A")]
public class HeadsetInfo
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	[Token(Token = "0x200027B")]
	private struct _003CRead_003Ed__2 : IAsyncStateMachine
	{
		[Token(Token = "0x40018BA")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x40018BB")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder<HeadsetInfo> _003C_003Et__builder;

		[Token(Token = "0x40018BC")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		private HeadsetInfo _003Cinfo_003E5__2;

		[Token(Token = "0x40018BD")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		private TaskAwaiter<string> _003C_003Eu__1;

		[Token(Token = "0x6001376")]
		[Address(RVA = "0x1A7D0F0", Offset = "0x1A790F0", Length = "0x468")]
		private unsafe void MoveNext()
		{
			object[] array = default;
			TaskAwaiter<System.__Canon> taskAwaiter;
			char c;
			if (_003C_003E1__state != 0)
			{
				// not recovered: Unmanaged memory load: [3CD8E50]
				object obj = 0;
				HeadsetInfo headsetInfo = new HeadsetInfo();
				object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32));
				obj2 = headsetInfo;
				// not recovered: Method not found @1833880
				// not recovered: Unmanaged memory load: [3CD4F50]
				object obj3 = 0;
				object obj4 = obj3;
				// not recovered: Unmanaged memory load: [v96 @ X20_v22+38]
				object obj5 = 0;
				// not recovered: Unmanaged memory load: [v96 @ X20_v22+38]
				bool flag = (nint)0 == 0;
				object obj6 = !flag;
				if (obj6 == null)
				{
					throw new ArgumentNullException();
				}
				object obj7 = obj5;
				// not recovered: Unmanaged memory load: [v130 @ X0_v76+98]
				object obj8 = 0;
				// not recovered: Unmanaged memory load: [3CD8E58]
				object _ = 0;
				// not recovered: Unmanaged memory load: [3CD4FB0]
				object obj9 = 0;
				Task<string> task = Plugin.Run((string)_, (string)obj9, (object[])obj8);
				bool flag2 = task == null;
				array = (object[])obj8;
				c = (char)(int)obj9;
				if (flag2)
				{
					goto IL_03db;
				}
				// not recovered: Method not found @23A211C
				// not recovered: Method not found @2380FC0
				object obj11 = default;
				object obj10 = obj11 & 1;
				bool flag3 = obj10 == null;
				object obj12 = !flag3;
				TaskAwaiter<System.__Canon> awaiter = default;
				taskAwaiter = awaiter;
				array = (object[])obj8;
				if (obj12 == null)
				{
					_003C_003E1__state = 0;
					object obj13 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 40));
					obj13 = awaiter;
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
			bool flag8;
			StringSplitOptions stringSplitOptions;
			if (result != null)
			{
				string[] array2 = ((string)(object)result).Split('|', StringSplitOptions.None);
				bool flag4 = array2 == null;
				object obj14 = 0;
				array = null;
				c = '|';
				if (!flag4)
				{
					if (array2.Length > 1)
					{
						bool flag5 = _003Cinfo_003E5__2 == null;
						obj14 = 0;
						array = null;
						c = '|';
						if (flag5)
						{
							goto IL_03e9;
						}
						object obj15 = _003Cinfo_003E5__2 + 16;
						obj15 = array2[0];
						// not recovered: Method not found @1833880
						object obj16 = array2.Length & 0xFFFFFFFEL;
						bool flag6 = obj16 == null;
						obj14 = 0;
						array = null;
						c = (char)(int)array2[0];
						if (flag6)
						{
							goto IL_03f7;
						}
						bool flag7 = _003Cinfo_003E5__2 == null;
						obj14 = 0;
						stringSplitOptions = StringSplitOptions.None;
						c = (char)(int)array2[0];
						if (flag7)
						{
							goto IL_040d;
						}
						object obj17 = _003Cinfo_003E5__2 + 24;
						obj17 = array2[1];
						// not recovered: Method not found @1833880
					}
					obj14 = 0;
					flag8 = true;
					stringSplitOptions = StringSplitOptions.None;
					goto IL_06bc;
				}
			}
			else
			{
				NullReferenceException ex = new NullReferenceException();
				c = '\0';
			}
			NullReferenceException ex2 = new NullReferenceException();
			goto IL_03db;
			IL_03db:
			NullReferenceException ex3 = new NullReferenceException();
			goto IL_03e9;
			IL_03f7:
			IndexOutOfRangeException ex4 = new IndexOutOfRangeException();
			stringSplitOptions = (StringSplitOptions)array;
			goto IL_040d;
			IL_06bc:
			_003C_003E1__state = -2;
			AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder<System.__Canon>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			object obj18 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32));
			obj18 = 0;
			// not recovered: Method not found @1833880
			if (flag8)
			{
			}
			((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder2)->SetResult((System.__Canon)obj18);
			return;
			IL_03e9:
			NullReferenceException ex5 = new NullReferenceException();
			goto IL_03f7;
			IL_062c:
			// not recovered: Method not found @1924FDC
			// not recovered: Method not found @15D4904
			return;
			IL_040d:
			NullReferenceException ex6 = new NullReferenceException();
			object obj25 = default;
			NullReferenceException ex7;
			if (c == '\u0001')
			{
				// not recovered: Method not found @3AE3D70
				// not recovered: Method not found @18338E0
				object obj20 = default;
				object obj19 = obj20;
				// not recovered: Method not found @1834088
				object obj22 = default;
				object obj21 = obj22 & 1;
				if (obj21 != null)
				{
					object obj23 = 0;
					object obj24 = (object)(&obj25);
					// not recovered: Method not found @3AE3D80
					flag8 = true;
					goto IL_06bc;
				}
				// not recovered: Method not found @3AE3E10
				object obj26 = obj20;
				c = 'ꈸ';
				// not recovered: Method not found @3AE3E20
				stringSplitOptions = StringSplitOptions.None;
			}
			else
			{
				bool flag9 = c != '\u0001';
				ex7 = ex6;
				if (flag9)
				{
					goto IL_062c;
				}
				// not recovered: Method not found @3AE3D70
				// not recovered: Unmanaged memory load: [3CD4FE8]
				object obj27 = 0;
				object obj29 = default;
				object obj28 = obj29;
				// not recovered: Method not found @1834088
				object obj31 = default;
				object obj30 = obj31 & 1;
				if (obj30 != null)
				{
					object obj32 = 0;
					object obj33 = (object)(&obj25);
					object obj34 = 0;
					// not recovered: Method not found @3AE3D80
					_003C_003E1__state = -2;
					object obj35 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32));
					obj35 = 0;
					// not recovered: Method not found @1833880
					// not recovered: Method not found @18338E0
					// not recovered: Method not found @18338E0
					AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder3 = (AsyncTaskMethodBuilder<System.__Canon>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					// not recovered: Unmanaged memory load: [v501 @ X20_v10+v341 @ X21_v5*8]
					((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder3)->SetException((Exception)0);
					return;
				}
				// not recovered: Method not found @3AE3E10
				object obj36 = obj29;
				c = 'ꈸ';
				// not recovered: Method not found @3AE3E20
				stringSplitOptions = StringSplitOptions.None;
			}
			// not recovered: Method not found @3AE3D80
			NullReferenceException ex8 = default;
			ex7 = ex8;
			goto IL_062c;
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x6001377")]
		[Address(RVA = "0x1A7D558", Offset = "0x1A79558", Length = "0x68")]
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

	[Token(Token = "0x40018B8")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x10")]
	public string patch;

	[Token(Token = "0x40018B9")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x18")]
	public string model;

	[AsyncStateMachine(typeof(_003CRead_003Ed__2))]
	[Token(Token = "0x6001374")]
	[Address(RVA = "0x1A7B078", Offset = "0x1A77078", Length = "0xC4")]
	internal unsafe static Task<HeadsetInfo> Read()
	{
		// not recovered: Method not found @22DEB64
		_003CRead_003Ed__2 stateMachine = default;
		object obj = (nint)(&stateMachine) | (nint)8;
		// not recovered: Method not found @1833880
		AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder = (AsyncTaskMethodBuilder<System.__Canon>)((nint)(&stateMachine) | (nint)8);
		((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder)->Start(ref stateMachine);
		AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder<System.__Canon>)((nint)(&stateMachine) | (nint)8);
		return (Task<HeadsetInfo>)(object)((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder2)->Task;
	}

	[Token(Token = "0x6001375")]
	[Address(RVA = "0x1A7D088", Offset = "0x1A79088", Length = "0x68")]
	public HeadsetInfo()
	{
		// not recovered: Unmanaged memory load: [3CD4A78]
		object obj = 0;
		object obj2 = this + 16;
		obj2 = obj;
		// not recovered: Method not found @1833880
		object obj3 = this + 24;
		obj3 = obj;
		// not recovered: Method not found @1833880
		base._002Ector();
	}
}
