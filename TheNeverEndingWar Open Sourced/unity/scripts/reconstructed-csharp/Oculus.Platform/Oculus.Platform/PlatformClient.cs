using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace Oculus.Platform;

[Token(Token = "0x20000EE")]
public class PlatformClient
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	[Token(Token = "0x20000EF")]
	private struct _003CInitAsync_003Ed__1 : IAsyncStateMachine
	{
		[Token(Token = "0x40002BC")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x40002BD")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder<HorizonStatus> _003C_003Et__builder;

		[Token(Token = "0x40002BE")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		public string AppID;

		[Token(Token = "0x40002BF")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		private TaskAwaiter<HorizonStatus> _003C_003Eu__1;

		[Token(Token = "0x6000373")]
		[Address(RVA = "0x2F91D50", Offset = "0x2F8DD50", Length = "0x238")]
		private unsafe void MoveNext()
		{
			TaskAwaiter<System.__Canon> taskAwaiter;
			if (_003C_003E1__state != 0)
			{
				Task<HorizonStatus> task = AndroidClient.InitAsync(AppID);
				if (task == null)
				{
					NullReferenceException ex = new NullReferenceException();
					object obj = 0;
					NullReferenceException ex2 = ex;
					// not recovered: Method not found @1924FDC
					// not recovered: Method not found @15D4904
					return;
				}
				// not recovered: Method not found @23A211C
				// not recovered: Method not found @2380FC0
				object obj3 = default;
				object obj2 = obj3 & 1;
				bool flag = obj2 == null;
				object obj4 = !flag;
				TaskAwaiter<System.__Canon> awaiter = default;
				taskAwaiter = awaiter;
				if (obj4 == null)
				{
					_003C_003E1__state = 0;
					object obj5 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 40));
					obj5 = awaiter;
					// not recovered: Method not found @1833880
					AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder = (AsyncTaskMethodBuilder<System.__Canon>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder)->AwaitUnsafeOnCompleted(ref awaiter, ref this);
					return;
				}
			}
			else
			{
				_003C_003Eu__1 = (TaskAwaiter<HorizonStatus>)0;
				_003C_003E1__state = -1;
				taskAwaiter = (TaskAwaiter<System.__Canon>)_003C_003Eu__1;
			}
			System.__Canon result = taskAwaiter.GetResult();
			_003C_003E1__state = -2;
			AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder<System.__Canon>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder2)->SetResult(result);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x6000374")]
		[Address(RVA = "0x2F91F88", Offset = "0x2F8DF88", Length = "0x68")]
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

	[Token(Token = "0x6000368")]
	[Address(RVA = "0x2F91C00", Offset = "0x2F8DC00", Length = "0x8")]
	public static HorizonStatus Initialize(string AppID, string runtimeMode = null, string accessToken = null)
	{
		return AndroidClient.Initialize(AppID);
	}

	[AsyncStateMachine(typeof(_003CInitAsync_003Ed__1))]
	[Token(Token = "0x6000369")]
	[Address(RVA = "0x2F91C08", Offset = "0x2F8DC08", Length = "0xD8")]
	public unsafe static Task<HorizonStatus> InitAsync(string AppID, string runtimeMode = null, string accessToken = null)
	{
		// not recovered: Method not found @22DEB64
		_003CInitAsync_003Ed__1 stateMachine = default;
		object obj = (nint)(&stateMachine) | (nint)8;
		// not recovered: Method not found @1833880
		object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref stateMachine, 32));
		// not recovered: Method not found @1833880
		AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder = (AsyncTaskMethodBuilder<System.__Canon>)((nint)(&stateMachine) | (nint)8);
		((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder)->Start(ref stateMachine);
		AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder<System.__Canon>)((nint)(&stateMachine) | (nint)8);
		return (Task<HorizonStatus>)(object)((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder2)->Task;
	}

	[Token(Token = "0x600036A")]
	[Address(RVA = "0x2F91CE0", Offset = "0x2F8DCE0", Length = "0x40")]
	public static ulong GlobalSession()
	{
		// not recovered: Unmanaged memory load: [3CF0450]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v32 @ X8_v5+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v33 @ X8_v6+10]
		return 0uL;
	}

	[Token(Token = "0x600036B")]
	[Address(RVA = "0x2F91D20", Offset = "0x2F8DD20", Length = "0x8")]
	public static int GetResponseCount()
	{
		return AndroidClient.GetResponseCount();
	}

	[Token(Token = "0x600036C")]
	[Address(RVA = "0x2F91D28", Offset = "0x2F8DD28", Length = "0x8")]
	public static int GetMessageCount(ulong sessionID)
	{
		return AndroidClient.GetMessageCount(sessionID);
	}

	[Token(Token = "0x600036D")]
	[Address(RVA = "0x2F877BC", Offset = "0x2F837BC", Length = "0x12C")]
	public static ulong MakeRequest(string module, string requestName, int apiVersion, string requestData, int cookie)
	{
		// not recovered: Unmanaged memory load: [3D206C8]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CDA9F0]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3D2FB18]
		object productType = 0;
		// not recovered: Unmanaged memory load: [3CD4A78]
		object obj3 = 0;
		string text = EventManager.ToPascalCase(module);
		string text2 = EventManager.ToPascalCase(requestName);
		string eventName = (string)obj + text + (string)obj2 + text2;
		EventManager.SendUnifiedEvent(isEssential: true, (string)productType, eventName, null, (string)obj3, (string)obj3, (string)obj3, (string)obj3);
		return AndroidClient.MakeRequest(module, requestName, apiVersion, requestData, cookie);
	}

	[Token(Token = "0x600036E")]
	[Address(RVA = "0x2F89D1C", Offset = "0x2F85D1C", Length = "0x1EC")]
	public static ulong MakeSession(string module, string requestName, int apiVersion, string requestData, int cookie)
	{
		// not recovered: Unmanaged memory load: [3CD4B68]
		object obj = 0;
		// not recovered: Unknown call target operand: "SzArrayNew"
		string[] array = default;
		if (array != null)
		{
			if (array.Length != 0)
			{
				// not recovered: Unmanaged memory load: [3D206C8]
				object obj2 = 0;
				object obj3 = array + 32;
				obj3 = obj2;
				// not recovered: Method not found @1833880
				string text = EventManager.ToPascalCase(module);
				// not recovered: Unmanaged memory load: [v112 @ X25_v6-8]
				object obj4 = 0 & 0xFFFFFFFEL;
				if (obj4 != null)
				{
					object obj5 = array + 40;
					obj5 = text;
					// not recovered: Method not found @1833880
					// not recovered: Unmanaged memory load: [v156 @ X25_v8-10]
					bool flag = (nint)0 < (nint)2;
					object obj6 = !flag;
					// not recovered: Unmanaged memory load: [v156 @ X25_v8-10]
					object obj7 = -2;
					bool flag2 = obj7 == null;
					object obj8 = ~obj6;
					object obj9 = obj8 | flag2;
					if (obj9 == null)
					{
						// not recovered: Unmanaged memory load: [3CDA9F0]
						object obj10 = 0;
						object obj11 = array + 48;
						obj11 = obj10;
						// not recovered: Method not found @1833880
						string text2 = EventManager.ToPascalCase(requestName);
						// not recovered: Unmanaged memory load: [v157 @ X25_v10-18]
						object obj12 = 0 & 0xFFFFFFFCL;
						if (obj12 != null)
						{
							object obj13 = array + 56;
							obj13 = text2;
							// not recovered: Method not found @1833880
							// not recovered: Unmanaged memory load: [v158 @ X25_v12-20]
							bool flag3 = (nint)0 < (nint)4;
							object obj14 = !flag3;
							// not recovered: Unmanaged memory load: [v158 @ X25_v12-20]
							object obj15 = -4;
							bool flag4 = obj15 == null;
							object obj16 = ~obj14;
							object obj17 = obj16 | flag4;
							if (obj17 == null)
							{
								// not recovered: Unmanaged memory load: [3D23810]
								object obj18 = 0;
								// not recovered: Unmanaged memory load: [3D2FB18]
								object productType = 0;
								// not recovered: Unmanaged memory load: [3CD4A78]
								object obj19 = 0;
								object obj20 = array + 64;
								obj20 = obj18;
								// not recovered: Method not found @1833880
								string eventName = string.Concat(array);
								EventManager.SendUnifiedEvent(isEssential: true, (string)productType, eventName, null, (string)obj19, (string)obj19, (string)obj19, (string)obj19);
								return AndroidClient.MakeSession(module, requestName, apiVersion, requestData, cookie);
							}
						}
					}
				}
			}
			IndexOutOfRangeException ex = new IndexOutOfRangeException();
		}
		NullReferenceException ex2 = new NullReferenceException();
		return (ulong)(long)ex2;
	}

	[Token(Token = "0x600036F")]
	[Address(RVA = "0x2F91D30", Offset = "0x2F8DD30", Length = "0x8")]
	public static void StopSession(ulong sessionID)
	{
		AndroidClient.StopSession(sessionID);
	}

	[Token(Token = "0x6000370")]
	[Address(RVA = "0x2F91D38", Offset = "0x2F8DD38", Length = "0x8")]
	public static Message PopResponse(bool yield)
	{
		return AndroidClient.PopResponse(yield);
	}

	[Token(Token = "0x6000371")]
	[Address(RVA = "0x2F91D40", Offset = "0x2F8DD40", Length = "0x8")]
	public static Message PopMessage(ulong sessionID, bool yield)
	{
		return AndroidClient.PopMessage(sessionID, yield);
	}

	[Token(Token = "0x6000372")]
	[Address(RVA = "0x2F91D48", Offset = "0x2F8DD48", Length = "0x8")]
	public PlatformClient()
	{
	}
}
