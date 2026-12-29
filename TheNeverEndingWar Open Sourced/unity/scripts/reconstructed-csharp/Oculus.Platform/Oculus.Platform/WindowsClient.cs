using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEngine;

namespace Oculus.Platform;

[Token(Token = "0x20000F7")]
public class WindowsClient
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	[Token(Token = "0x20000F9")]
	private struct _003CAsyncInitialize_003Ed__11 : IAsyncStateMachine
	{
		[Token(Token = "0x40002DD")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x40002DE")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder<HorizonStatus> _003C_003Et__builder;

		[Token(Token = "0x40002DF")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		public string accessToken;

		[Token(Token = "0x40002E0")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		public string appId;

		[Token(Token = "0x40002E1")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x30")]
		public string runtimeMode;

		[Token(Token = "0x40002E2")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x38")]
		private TaskAwaiter<HorizonStatus> _003C_003Eu__1;

		[Token(Token = "0x40002E3")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x40")]
		private TaskAwaiter _003C_003Eu__2;

		[Token(Token = "0x60003B0")]
		[Address(RVA = "0x2F93930", Offset = "0x2F8F930", Length = "0x64C")]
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
						goto IL_0608;
					}
					// not recovered: Unmanaged memory load: [3CF9E78]
					object obj = 0;
					object obj2 = new object();
					bool flag = obj2 == null;
					text = null;
					if (flag)
					{
						goto IL_0831;
					}
					object obj3 = obj2 + 16;
					obj3 = accessToken;
					// not recovered: Method not found @1833880
					object obj4 = obj2 + 24;
					obj4 = appId;
					// not recovered: Method not found @1833880
					text = runtimeMode;
					object obj5 = obj2 + 32;
					obj5 = runtimeMode;
					// not recovered: Method not found @1833880
					// not recovered: Unmanaged memory load: [3CF61F0]
					object obj6 = 0;
					object obj7 = obj6;
					// not recovered: Unmanaged memory load: [v516 @ X8_v48+98]
					object obj8 = 0;
					object obj9 = obj8;
					if (obj8 != null)
					{
						// not recovered: Unmanaged memory load: [v443 @ X8_v50+10]
						if ((nint)0 == 0)
						{
							goto IL_083f;
						}
						// not recovered: Unmanaged memory load: [v443 @ X8_v50+10]
						bool isCompleted = ((Task)0).IsCompleted;
						object obj10 = obj6;
						// not recovered: Unmanaged memory load: [v625 @ X8_v70+98]
						object obj11 = 0;
						object obj12 = obj11;
						if (!isCompleted)
						{
							bool flag2 = obj11 == null;
							text = null;
							if (flag2)
							{
								goto IL_0869;
							}
							// not recovered: Unmanaged memory load: [v110 @ X8_v72+10]
							bool flag3 = (nint)0 == 0;
							text = null;
							if (flag3)
							{
								goto IL_0885;
							}
							// not recovered: Method not found @23A211C
							// not recovered: Method not found @2380FC0
							object obj14 = default;
							object obj13 = obj14 & 1;
							bool flag4 = obj13 == null;
							object obj15 = !flag4;
							TaskAwaiter<System.__Canon> awaiter = default;
							taskAwaiter = awaiter;
							if (obj15 == null)
							{
								_003C_003E1__state = 0;
								object obj16 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 56));
								obj16 = awaiter;
								// not recovered: Method not found @1833880
								AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder = (AsyncTaskMethodBuilder<System.__Canon>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
								((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder)->AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							goto IL_0a43;
						}
						bool flag5 = obj11 == null;
						text = null;
						if (flag5)
						{
							goto IL_085b;
						}
						// not recovered: Unmanaged memory load: [v110 @ X8_v72+10]
						bool flag6 = (nint)0 == 0;
						text = null;
						if (flag6)
						{
							goto IL_0877;
						}
						// not recovered: Unmanaged memory load: [v110 @ X8_v72+10]
						bool isFaulted = ((Task)0).IsFaulted;
						bool flag7 = !isFaulted;
						object obj17 = !flag7;
						if (obj17 == null)
						{
							object obj18 = obj6;
							// not recovered: Unmanaged memory load: [v775 @ X8_v77+98]
							object obj19 = 0;
							object obj20 = obj19;
							bool flag8 = obj19 == null;
							text = null;
							if (flag8)
							{
								goto IL_0893;
							}
							// not recovered: Unmanaged memory load: [v561 @ X8_v79+10]
							bool flag9 = (nint)0 == 0;
							text = null;
							if (flag9)
							{
								goto IL_08a1;
							}
							// not recovered: Unmanaged memory load: [v561 @ X8_v79+10]
							System.__Canon result = ((Task<System.__Canon>)0).Result;
							bool flag10 = result == null;
							text = null;
							if (flag10)
							{
								goto IL_08af;
							}
							if (((HorizonStatus)(object)result).IsSuccess())
							{
								object obj21 = obj6;
								// not recovered: Unmanaged memory load: [v845 @ X8_v80+98]
								object obj22 = 0;
								object obj23 = obj22;
								bool flag11 = obj22 == null;
								text = null;
								if (flag11)
								{
									goto IL_08bd;
								}
								// not recovered: Unmanaged memory load: [v175 @ X8_v82+10]
								bool flag12 = (nint)0 == 0;
								text = null;
								if (!flag12)
								{
									// not recovered: Unmanaged memory load: [v175 @ X8_v82+10]
									result2 = ((Task<System.__Canon>)0).Result;
									goto IL_00c1;
								}
								goto IL_08cb;
							}
						}
					}
					// not recovered: Unmanaged memory load: [3CEED38]
					object obj24 = 0;
					TaskCompletionSource<System.__Canon> taskCompletionSource = new TaskCompletionSource<System.__Canon>();
					object obj25 = obj6;
					// not recovered: Unmanaged memory load: [v629 @ X8_v56+98]
					object obj26 = 0;
					obj26 = taskCompletionSource;
					object obj27 = obj6;
					// not recovered: Method not found @1833880
					// not recovered: Unmanaged memory load: [3CD4898]
					object obj28 = 0;
					object obj29 = default;
					Action action = new Action(obj2, (IntPtr)obj29);
					// not recovered: Unmanaged memory load: [3D161B0]
					obj29 = 0;
					nint num = (nint)obj29;
					Task task = Task.Run(action);
					bool flag13 = task == null;
					object obj30 = 0;
					text = null;
					if (flag13)
					{
						goto IL_084d;
					}
					TaskAwaiter awaiter2 = task.GetAwaiter();
					bool isCompleted2 = awaiter3.IsCompleted;
					bool flag14 = !isCompleted2;
					obj30 = 0;
					if (flag14)
					{
						_003C_003E1__state = 1;
						object obj31 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 64));
						obj31 = awaiter3;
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
				// not recovered: Unmanaged memory load: [3CF61F0]
				object obj32 = 0;
				object obj33 = obj32;
				// not recovered: Unmanaged memory load: [v213 @ X8_v38+98]
				object obj34 = 0;
				object obj35 = obj34;
				bool flag15 = obj34 == null;
				text = null;
				if (flag15)
				{
					goto IL_0815;
				}
				// not recovered: Unmanaged memory load: [v205 @ X8_v40+10]
				bool flag16 = (nint)0 == 0;
				text = null;
				if (!flag16)
				{
					// not recovered: Method not found @23A211C
					// not recovered: Method not found @2380FC0
					object obj37 = default;
					object obj36 = obj37 & 1;
					bool flag17 = obj36 == null;
					TaskAwaiter<System.__Canon> awaiter4 = default;
					taskAwaiter = awaiter4;
					if (!flag17)
					{
						goto IL_0608;
					}
					_003C_003E1__state = 2;
					object obj38 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 56));
					obj38 = awaiter4;
					// not recovered: Method not found @1833880
					AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder3 = (AsyncTaskMethodBuilder<System.__Canon>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder3)->AwaitUnsafeOnCompleted(ref awaiter4, ref this);
					return;
				}
				goto IL_0823;
			}
			_003C_003Eu__1 = (TaskAwaiter<HorizonStatus>)0;
			_003C_003E1__state = -1;
			taskAwaiter = (TaskAwaiter<System.__Canon>)_003C_003Eu__1;
			goto IL_0a43;
			IL_0831:
			NullReferenceException ex = new NullReferenceException();
			goto IL_083f;
			IL_0823:
			NullReferenceException ex2 = new NullReferenceException();
			goto IL_0831;
			IL_08a1:
			NullReferenceException ex3 = new NullReferenceException();
			goto IL_08af;
			IL_0893:
			NullReferenceException ex4 = new NullReferenceException();
			goto IL_08a1;
			IL_08af:
			NullReferenceException ex5 = new NullReferenceException();
			goto IL_08bd;
			IL_08bd:
			NullReferenceException ex6 = new NullReferenceException();
			goto IL_08cb;
			IL_083f:
			NullReferenceException ex7 = new NullReferenceException();
			goto IL_084d;
			IL_084d:
			NullReferenceException ex8 = new NullReferenceException();
			goto IL_085b;
			IL_00c1:
			System.__Canon result3 = result2;
			goto IL_0648;
			IL_0869:
			NullReferenceException ex9 = new NullReferenceException();
			goto IL_0877;
			IL_0877:
			NullReferenceException ex10 = new NullReferenceException();
			goto IL_0885;
			IL_0a43:
			result2 = taskAwaiter.GetResult();
			goto IL_00c1;
			IL_0885:
			NullReferenceException ex11 = new NullReferenceException();
			goto IL_0893;
			IL_085b:
			NullReferenceException ex12 = new NullReferenceException();
			goto IL_0869;
			IL_08cb:
			NullReferenceException ex13 = new NullReferenceException();
			bool flag18 = (nint)text != 1;
			NullReferenceException ex14 = ex13;
			if (!flag18)
			{
				// not recovered: Method not found @3AE3D70
				// not recovered: Unmanaged memory load: [3CD4FE8]
				object obj39 = 0;
				object obj41 = default;
				object obj40 = obj41;
				// not recovered: Method not found @1834088
				object obj43 = default;
				object obj42 = obj43 & 1;
				if (obj42 != null)
				{
					object obj44 = 0;
					object obj46 = default;
					object obj45 = (object)(&obj46);
					object obj47 = 0;
					// not recovered: Method not found @3AE3D80
					_003C_003E1__state = -2;
					AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder4 = (AsyncTaskMethodBuilder<System.__Canon>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					// not recovered: Method not found @18338E0
					// not recovered: Method not found @18338E0
					// not recovered: Unmanaged memory load: [v854 @ X20_v13+v339 @ X22_v5*8]
					((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder4)->SetException((Exception)0);
					return;
				}
				// not recovered: Method not found @3AE3E10
				object obj48 = obj41;
				text = (string)(61775872 + 568);
				// not recovered: Method not found @3AE3E20
				// not recovered: Method not found @3AE3D80
				nint num = 0;
				NullReferenceException ex15 = default;
				ex14 = ex15;
			}
			// not recovered: Method not found @1924FDC
			// not recovered: Method not found @15D4904
			return;
			IL_0608:
			System.__Canon result4 = taskAwaiter.GetResult();
			if (result4 != null)
			{
				((HorizonStatus)(object)result4).ThrowIfError();
				result3 = result4;
				goto IL_0648;
			}
			NullReferenceException ex16 = new NullReferenceException();
			text = null;
			goto IL_0815;
			IL_0648:
			_003C_003E1__state = -2;
			AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder5 = (AsyncTaskMethodBuilder<System.__Canon>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder5)->SetResult(result3);
			return;
			IL_0815:
			NullReferenceException ex17 = new NullReferenceException();
			goto IL_0823;
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x60003B1")]
		[Address(RVA = "0x2F93F7C", Offset = "0x2F8FF7C", Length = "0x68")]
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

	[Token(Token = "0x40002D5")]
	private const string DllName = "LibOVRPlatformImpl64_1";

	[Token(Token = "0x40002D6")]
	private static TaskCompletionSource<HorizonStatus> initTaskCompletionSource;

	[Token(Token = "0x40002D7")]
	private static HorizonStatus initStatus;

	[Token(Token = "0x40002D8")]
	private static bool runtimeIncompatible;

	[Token(Token = "0x40002D9")]
	private const string IncompatibleRuntimeMessage = "Meta XR Platform SDK v203+ is not compatible with the current PCLink/Skyline runtime. Initialization succeeded but the runtime cannot process platform requests. To unblock Play-In-Editor immediately, switch PCLink to the v201 PTC release channel.Otherwise: downgrade to Platform SDK v201, or wait for PCLink v205. ";

	[PreserveSig]
	[Token(Token = "0x600039F")]
	[Address(RVA = "0x2F92A2C", Offset = "0x2F8EA2C", Length = "0xD8")]
	public static extern int hzpsdk_Initialize(string appId, string platform, string extraSettingsJson);

	[PreserveSig]
	[Token(Token = "0x60003A0")]
	[Address(RVA = "0x2F92B04", Offset = "0x2F8EB04", Length = "0xF0")]
	public static extern ulong hzpsdk_MakeRequest(string module, string requestName, int apiVersion, string requestData, int cookie);

	[PreserveSig]
	[Token(Token = "0x60003A1")]
	[Address(RVA = "0x2F92BF4", Offset = "0x2F8EBF4", Length = "0x84")]
	public static extern IntPtr hzpsdk_PopMessage(ulong sessionID, bool yield);

	[PreserveSig]
	[Token(Token = "0x60003A2")]
	[Address(RVA = "0x2F92C78", Offset = "0x2F8EC78", Length = "0x78")]
	public static extern int hzpsdk_GetMessageCount(ulong sessionID);

	[Token(Token = "0x60003A3")]
	[Address(RVA = "0x2F92CF0", Offset = "0x2F8ECF0", Length = "0x28C")]
	private static bool ProbeRuntime(int timeoutMs)
	{
		// not recovered: Unmanaged memory load: [3D2AF90]
		object module = 0;
		// not recovered: Unmanaged memory load: [3D2D580]
		object requestName = 0;
		// not recovered: Unmanaged memory load: [3CD99F0]
		object requestData = 0;
		while (true)
		{
			int num = hzpsdk_GetMessageCount(0uL);
			if (num <= 0)
			{
				break;
			}
			IntPtr intPtr = hzpsdk_PopMessage(0uL, yield: false);
		}
		ulong num2 = hzpsdk_MakeRequest((string)module, (string)requestName, 1, (string)requestData, 0);
		DateTime utcNow = DateTime.UtcNow;
		DateTime dateTime2 = default;
		DateTime dateTime = dateTime2.AddMilliseconds(timeoutMs);
		while (true)
		{
			DateTime utcNow2 = DateTime.UtcNow;
			if (!(utcNow2 < dateTime))
			{
				break;
			}
			int num3 = hzpsdk_GetMessageCount(0uL);
			if (num3 < 1)
			{
				Thread.Sleep(100);
				continue;
			}
			IntPtr intPtr2 = hzpsdk_PopMessage(0uL, yield: false);
			return true;
		}
		return false;
	}

	[Token(Token = "0x60003A4")]
	[Address(RVA = "0x2F92F7C", Offset = "0x2F8EF7C", Length = "0x224")]
	public static HorizonStatus Initialize(string appId, string runtimeMode, string accessToken)
	{
		// not recovered: Unmanaged memory load: [3CF61F0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v51 @ X8_v3+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v52 @ X8_v4+8]
		if ((nint)0 != 0)
		{
			// not recovered: Unmanaged memory load: [v52 @ X8_v4+8]
			bool flag = ((HorizonStatus)0).IsSuccess();
			bool flag2 = !flag;
			object obj4 = !flag2;
			if (obj4 != null)
			{
				goto IL_01c9;
			}
		}
		// not recovered: Unmanaged memory load: [3CEA7C8]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [3CF2368]
		object obj6 = 0;
		// not recovered: Unmanaged memory load: [3D20DC8]
		object context = 0;
		object value = null;
		// not recovered: Method not found @210E8FC
		string extraSettingsJson = JsonConvert.SerializeObject(value);
		int code = hzpsdk_Initialize(appId, runtimeMode, extraSettingsJson);
		HorizonStatus horizonStatus = new HorizonStatus(code, (string)context);
		object obj7 = obj;
		// not recovered: Unmanaged memory load: [v163 @ X8_v12+98]
		object obj8 = 0;
		// not recovered: Unmanaged memory load: [v163 @ X8_v12+98]
		object obj9 = (nint)0 + (nint)8;
		// not recovered: Method not found @1833880
		object obj10 = obj;
		// not recovered: Unmanaged memory load: [v168 @ X8_v14+98]
		object obj11 = 0;
		// not recovered: Unmanaged memory load: [v169 @ X8_v15+8]
		if ((nint)0 != 0)
		{
			// not recovered: Unmanaged memory load: [v169 @ X8_v15+8]
			((HorizonStatus)0).ThrowIfError();
			// not recovered: Method not found @18338EC
			object obj12 = obj;
			// not recovered: Unmanaged memory load: [v179 @ X8_v19+98]
			object obj13 = 0;
			_ = 0;
			bool flag3 = ProbeRuntime(5000);
			bool flag4 = !flag3;
			HorizonStatus horizonStatus2 = null;
			NullReferenceException ex = (NullReferenceException)flag3;
			if (!flag4)
			{
				goto IL_01c9;
			}
		}
		else
		{
			NullReferenceException ex = new NullReferenceException();
			HorizonStatus horizonStatus2 = horizonStatus;
		}
		// not recovered: Method not found @18338EC
		// not recovered: Method not found @18338E0
		// not recovered: Unmanaged memory load: [v183 @ X0_v23+98]
		object obj14 = 0;
		_ = 1;
		// not recovered: Method not found @18338E0
		// not recovered: Method not found @18338E0
		object message = default;
		Debug.LogError(message);
		// not recovered: Method not found @18338E0
		string message2 = default;
		NotSupportedException ex2 = new NotSupportedException(message2);
		// not recovered: Method not found @18338E0
		// not recovered: Method not found @18338E0
		return (HorizonStatus)(object)new ArgumentNullException();
		IL_01c9:
		object obj15 = obj;
		// not recovered: Unmanaged memory load: [v108 @ X8_v6+98]
		object obj16 = 0;
		// not recovered: Unmanaged memory load: [v113 @ X8_v7+8]
		return (HorizonStatus)0;
	}

	[AsyncStateMachine(typeof(_003CAsyncInitialize_003Ed__11))]
	[Token(Token = "0x60003A5")]
	[Address(RVA = "0x2F931A0", Offset = "0x2F8F1A0", Length = "0x10C")]
	public unsafe static Task<HorizonStatus> AsyncInitialize(string appId, string runtimeMode, string accessToken)
	{
		// not recovered: Method not found @22DEB64
		_003CAsyncInitialize_003Ed__11 stateMachine = default;
		object obj = (nint)(&stateMachine) | (nint)8;
		// not recovered: Method not found @1833880
		object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref stateMachine, 40));
		// not recovered: Method not found @1833880
		object obj3 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref stateMachine, 48));
		// not recovered: Method not found @1833880
		object obj4 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref stateMachine, 32));
		// not recovered: Method not found @1833880
		AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder = (AsyncTaskMethodBuilder<System.__Canon>)((nint)(&stateMachine) | (nint)8);
		((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder)->Start(ref stateMachine);
		AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder<System.__Canon>)((nint)(&stateMachine) | (nint)8);
		return (Task<HorizonStatus>)(object)((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder2)->Task;
	}

	[Token(Token = "0x60003A6")]
	[Address(RVA = "0x2F932AC", Offset = "0x2F8F2AC", Length = "0x98")]
	private static void ThrowIfRuntimeIncompatible()
	{
		// not recovered: Unmanaged memory load: [3CF61F0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v35 @ X8_v3+98]
		object obj3 = 0;
		// not recovered: Method not found @18338EC
		// not recovered: Unmanaged memory load: [v36 @ X8_v4+10]
		bool flag = (nint)0 == 0;
		object obj4 = !flag;
		if (obj4 == null)
		{
			return;
		}
		// not recovered: Method not found @18338E0
		string message = default;
		NotSupportedException ex = new NotSupportedException(message);
		// not recovered: Method not found @18338E0
		// not recovered: Method not found @18338E0
		throw new ArgumentNullException();
	}

	[Token(Token = "0x60003A7")]
	[Address(RVA = "0x2F93344", Offset = "0x2F8F344", Length = "0x48")]
	public static ulong MakeRequest(string module, string requestName, int apiVersion, string requestData, int cookie)
	{
		ThrowIfRuntimeIncompatible();
		return hzpsdk_MakeRequest(module, requestName, apiVersion, requestData, cookie);
	}

	[Token(Token = "0x60003A8")]
	[Address(RVA = "0x2F9338C", Offset = "0x2F8F38C", Length = "0xC")]
	public static Message PopResponse(bool yield)
	{
		return PopMessage(0uL, yield);
	}

	[Token(Token = "0x60003A9")]
	[Address(RVA = "0x2F93398", Offset = "0x2F8F398", Length = "0x24C")]
	public static Message PopMessage(ulong sessionID, bool yield)
	{
		// not recovered: Unmanaged memory load: [3CF61F0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v44 @ X8_v3+98]
		object obj3 = 0;
		// not recovered: Method not found @18338EC
		// not recovered: Unmanaged memory load: [v45 @ X8_v4+10]
		if ((nint)0 == 0)
		{
			ulong sessionID2 = default;
			IntPtr ptr = hzpsdk_PopMessage(sessionID2, yield);
			string stringFromIntPtr = GetStringFromIntPtr(ptr);
			if (stringFromIntPtr != null)
			{
				// not recovered: Unmanaged memory load: [3D0A770]
				object obj4 = 0;
				// not recovered: Method not found @1F14630
				JObject jObject = default;
				if (jObject != null)
				{
					// not recovered: Unmanaged memory load: [3D30080]
					object propertyName = 0;
					JToken jToken = jObject[(string)propertyName];
					ulong requestID = (ulong)jToken;
					// not recovered: Unmanaged memory load: [3D300F8]
					object propertyName2 = 0;
					JToken jToken2 = jObject[(string)propertyName2];
					string data = (string?)jToken2;
					// not recovered: Unmanaged memory load: [3D30BE0]
					object propertyName3 = 0;
					JToken jToken3 = jObject[(string)propertyName3];
					int code = (int)jToken3;
					// not recovered: Unmanaged memory load: [3D30BF0]
					object propertyName4 = 0;
					JToken jToken4 = jObject[(string)propertyName4];
					string text = (string?)jToken4;
					// not recovered: Unmanaged memory load: [3CD4A78]
					object obj5 = 0;
					// not recovered: Unmanaged memory load: [3CF2368]
					object obj6 = 0;
					string context = (string)((text != null) ? text : obj5);
					HorizonStatus status = new HorizonStatus(code, context);
					// not recovered: Unmanaged memory load: [3CF3A90]
					object obj7 = 0;
					Message message = new Message(requestID, 0uL, 0, data, status);
					message._002Ector(requestID, 0uL, 0, data, status);
					return message;
				}
				return (Message)(object)new NullReferenceException();
			}
		}
		return null;
	}

	[Token(Token = "0x60003AA")]
	[Address(RVA = "0x2F9361C", Offset = "0x2F8F61C", Length = "0x8")]
	public static int GetResponseCount()
	{
		return GetMessageCount(0uL);
	}

	[Token(Token = "0x60003AB")]
	[Address(RVA = "0x2F93624", Offset = "0x2F8F624", Length = "0x68")]
	public static int GetMessageCount(ulong sessionID)
	{
		// not recovered: Unmanaged memory load: [3CF61F0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v38 @ X8_v3+98]
		object obj3 = 0;
		// not recovered: Method not found @18338EC
		// not recovered: Unmanaged memory load: [v39 @ X8_v4+10]
		if ((nint)0 != 0)
		{
			return 0;
		}
		ulong sessionID2 = default;
		return hzpsdk_GetMessageCount(sessionID2);
	}

	[Token(Token = "0x60003AC")]
	[Address(RVA = "0x2F935E4", Offset = "0x2F8F5E4", Length = "0x38")]
	public static string GetStringFromIntPtr(IntPtr ptr)
	{
		if (ptr != (IntPtr)0)
		{
			return Marshal.PtrToStringAnsi(ptr);
		}
		return (string)(nint)ptr;
	}

	[Token(Token = "0x60003AD")]
	[Address(RVA = "0x2F9368C", Offset = "0x2F8F68C", Length = "0x8")]
	public WindowsClient()
	{
	}
}
