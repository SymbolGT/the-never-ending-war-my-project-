using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using Epic.OnlineServices;
using Epic.OnlineServices.Connect;
using UnityEngine;

namespace PlayEveryWare.EpicOnlineServices.Samples.Discord;

[DisallowMultipleComponent]
[Token(Token = "0x20000DD")]
public class DiscordManager : MonoBehaviour
{
	[Token(Token = "0x20000DE")]
	private class TokenReader
	{
		[Token(Token = "0x4000430")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x10")]
		public string access_token;

		[Token(Token = "0x4000431")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x18")]
		public float expires_in;

		[Token(Token = "0x4000432")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		public string refresh_token;

		[Token(Token = "0x600059B")]
		[Address(RVA = "0x1C5674C", Offset = "0x1C5274C", Length = "0x8")]
		public TokenReader()
		{
		}
	}

	[CompilerGenerated]
	[Token(Token = "0x20000DF")]
	private sealed class _003C_003Ec__DisplayClass1_0
	{
		[Token(Token = "0x4000433")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x10")]
		public EOSManager.OnConnectLoginCallback onLoginCallback;

		[Token(Token = "0x4000434")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x18")]
		public int retryAttemptNumber;

		[Token(Token = "0x4000435")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		public DiscordManager _003C_003E4__this;

		[Token(Token = "0x4000436")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		public EOSManager.OnConnectLoginCallback _003C_003E9__1;

		[Token(Token = "0x600059C")]
		[Address(RVA = "0x1C56754", Offset = "0x1C52754", Length = "0x8")]
		public _003C_003Ec__DisplayClass1_0()
		{
		}

		[Token(Token = "0x600059D")]
		[Address(RVA = "0x1C5675C", Offset = "0x1C5275C", Length = "0x14C")]
		internal void _003CStartConnectLogin_003Eb__0(string returnedToken)
		{
			if (string.IsNullOrEmpty(returnedToken))
			{
				EOSManager.OnConnectLoginCallback onConnectLoginCallback = onLoginCallback;
				if (onLoginCallback != null)
				{
					// not recovered: Indirect call: v52.invoke_impl (System.IntPtr) (should have been resolved before IL gen)
				}
				return;
			}
			EOSManager.EOSSingleton instance = EOSManager.Instance;
			object obj = this + 40;
			EOSManager.OnConnectLoginCallback onloginCallback = (EOSManager.OnConnectLoginCallback)obj;
			bool flag = obj == null;
			object obj2 = !flag;
			if (obj2 == null)
			{
				// not recovered: Unmanaged memory load: [3CD8780]
				object obj3 = 0;
				object obj4 = default;
				EOSManager.OnConnectLoginCallback onConnectLoginCallback2 = new EOSManager.OnConnectLoginCallback(this, (IntPtr)obj4);
				// not recovered: Unmanaged memory load: [3CE5508]
				obj4 = 0;
				_003C_003E9__1 = onConnectLoginCallback2;
				// not recovered: Method not found @1833880
				onloginCallback = onConnectLoginCallback2;
			}
			instance.StartConnectLoginWithOptions(ExternalCredentialType.DiscordAccessToken, returnedToken, null, null, onloginCallback);
		}

		[Token(Token = "0x600059E")]
		[Address(RVA = "0x1C568A8", Offset = "0x1C528A8", Length = "0x98")]
		internal void _003CStartConnectLogin_003Eb__1(LoginCallbackInfo callbackInfo)
		{
			if (retryAttemptNumber <= 0 && callbackInfo.ResultCode__BackingField == Result.ConnectExternalTokenValidationFailed)
			{
				object obj = _003C_003E4__this + 40;
				obj = 0;
				// not recovered: Method not found @1833880
				int num = retryAttemptNumber + 1;
				retryAttemptNumber = num;
				_003C_003E4__this.StartConnectLogin(onLoginCallback, retryAttemptNumber);
			}
			else
			{
				EOSManager.OnConnectLoginCallback onConnectLoginCallback = onLoginCallback;
				if (onLoginCallback != null)
				{
					// not recovered: Indirect call: v44.invoke_impl (System.IntPtr) (should have been resolved before IL gen)
				}
			}
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	[Token(Token = "0x20000E0")]
	private struct _003CGetDiscordAuthCode_003Ed__24 : IAsyncStateMachine
	{
		[Token(Token = "0x4000437")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x4000438")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder<string> _003C_003Et__builder;

		[Token(Token = "0x4000439")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		private HttpListener _003Clistener_003E5__2;

		[Token(Token = "0x400043A")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		private TaskAwaiter<HttpListenerContext> _003C_003Eu__1;

		[Token(Token = "0x600059F")]
		[Address(RVA = "0x1C56940", Offset = "0x1C52940", Length = "0x6D8")]
		private unsafe void MoveNext()
		{
			int num = default;
			object obj3;
			TaskAwaiter<System.__Canon> taskAwaiter;
			ref _003CGetDiscordAuthCode_003Ed__24 reference = default;
			object obj4;
			OutOfMemoryException ex;
			HttpListenerResponse httpListenerResponse;
			TaskAwaiter<System.__Canon> taskAwaiter2;
			int num2;
			object obj11;
			object obj12;
			int num3;
			System.__Canon result;
			HttpListener httpListener2;
			TaskAwaiter<System.__Canon> taskAwaiter3;
			TaskAwaiter<System.__Canon> taskAwaiter4;
			ref _003CGetDiscordAuthCode_003Ed__24 reference2;
			if (_003C_003E1__state != 0)
			{
				// not recovered: Unmanaged memory load: [3CE5518]
				object obj = 0;
				HttpListener httpListener = new HttpListener();
				object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 32));
				obj2 = httpListener;
				// not recovered: Method not found @1833880
				bool flag = num == 0;
				obj3 = 0;
				taskAwaiter = (TaskAwaiter<System.__Canon>)(&(ref reference));
				obj4 = (object)(&num);
				ex = null;
				if (!flag)
				{
					bool flag2 = reference._003Clistener_003E5__2 == null;
					httpListenerResponse = null;
					taskAwaiter2 = (TaskAwaiter<System.__Canon>)0;
					obj3 = 0;
					taskAwaiter = (TaskAwaiter<System.__Canon>)(&(ref reference));
					obj4 = (object)(&num);
					ex = null;
					taskAwaiter3 = (TaskAwaiter<System.__Canon>)(&(ref reference));
					httpListener2 = httpListener;
					if (flag2)
					{
						goto IL_0a82;
					}
					HttpListenerPrefixCollection prefixes = reference._003Clistener_003E5__2.Prefixes;
					// not recovered: Unmanaged memory load: [3CD4FE0]
					object obj5 = 0;
					// not recovered: Method not found @1833988
					// not recovered: Unmanaged memory load: [3CE5530]
					object format = 0;
					object arg = default;
					string text = string.Format((string)format, arg);
					bool flag3 = prefixes == null;
					httpListenerResponse = null;
					taskAwaiter2 = (TaskAwaiter<System.__Canon>)0;
					reference2 = ref *(_003CGetDiscordAuthCode_003Ed__24*)null;
					taskAwaiter4 = (TaskAwaiter<System.__Canon>)54545;
					obj3 = 0;
					taskAwaiter = (TaskAwaiter<System.__Canon>)(&(ref reference));
					obj4 = (object)(&num);
					ex = null;
					taskAwaiter3 = (TaskAwaiter<System.__Canon>)54545;
					httpListener2 = (HttpListener)(object)text;
					if (flag3)
					{
						goto IL_0a90;
					}
					prefixes.Add(text);
					bool flag4 = reference._003Clistener_003E5__2 == null;
					httpListenerResponse = null;
					taskAwaiter2 = (TaskAwaiter<System.__Canon>)0;
					reference2 = ref *(_003CGetDiscordAuthCode_003Ed__24*)null;
					taskAwaiter4 = (TaskAwaiter<System.__Canon>)54545;
					obj3 = 0;
					taskAwaiter = (TaskAwaiter<System.__Canon>)(&(ref reference));
					obj4 = (object)(&num);
					ex = null;
					taskAwaiter3 = (TaskAwaiter<System.__Canon>)54545;
					httpListener2 = (HttpListener)(object)text;
					if (flag4)
					{
						goto IL_0a9e;
					}
					reference._003Clistener_003E5__2.Start();
					bool flag5 = reference._003Clistener_003E5__2 == null;
					httpListenerResponse = null;
					taskAwaiter2 = (TaskAwaiter<System.__Canon>)0;
					reference2 = ref *(_003CGetDiscordAuthCode_003Ed__24*)null;
					taskAwaiter4 = (TaskAwaiter<System.__Canon>)54545;
					obj3 = 0;
					taskAwaiter = (TaskAwaiter<System.__Canon>)(&(ref reference));
					obj4 = (object)(&num);
					ex = null;
					taskAwaiter3 = (TaskAwaiter<System.__Canon>)54545;
					httpListener2 = null;
					if (flag5)
					{
						goto IL_0aac;
					}
					Task<HttpListenerContext> contextAsync = reference._003Clistener_003E5__2.GetContextAsync();
					bool flag6 = contextAsync == null;
					httpListenerResponse = null;
					taskAwaiter2 = (TaskAwaiter<System.__Canon>)0;
					reference2 = ref *(_003CGetDiscordAuthCode_003Ed__24*)null;
					taskAwaiter4 = (TaskAwaiter<System.__Canon>)54545;
					obj3 = 0;
					taskAwaiter = (TaskAwaiter<System.__Canon>)(&(ref reference));
					obj4 = (object)(&num);
					ex = null;
					taskAwaiter3 = (TaskAwaiter<System.__Canon>)54545;
					httpListener2 = null;
					if (flag6)
					{
						goto IL_0aba;
					}
					// not recovered: Method not found @23A211C
					// not recovered: Method not found @2380FC0
					object obj7 = default;
					object obj6 = obj7 & 1;
					bool flag7 = obj6 == null;
					object obj8 = !flag7;
					TaskAwaiter<System.__Canon> awaiter = default;
					taskAwaiter2 = awaiter;
					reference2 = ref *(_003CGetDiscordAuthCode_003Ed__24*)null;
					taskAwaiter4 = (TaskAwaiter<System.__Canon>)54545;
					obj3 = 0;
					taskAwaiter = (TaskAwaiter<System.__Canon>)(&(ref reference));
					obj4 = (object)(&num);
					ex = null;
					num2 = 54545;
					if (obj8 != null)
					{
						goto IL_0cc5;
					}
					reference._003C_003E1__state = 0;
					object obj9 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref reference, 40));
					obj9 = awaiter;
					// not recovered: Method not found @1833880
					reference2 = ref reference;
					// not recovered: Unmanaged memory load: [3CE5510]
					object obj10 = 0;
					AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder = (AsyncTaskMethodBuilder<System.__Canon>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref reference, 8));
					((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder)->AwaitUnsafeOnCompleted(ref awaiter, ref reference);
					httpListenerResponse = null;
					obj11 = 5;
					obj12 = 1;
					taskAwaiter4 = (TaskAwaiter<System.__Canon>)54545;
					obj3 = 0;
					taskAwaiter = (TaskAwaiter<System.__Canon>)(&(ref reference));
					obj4 = (object)(&num);
					ex = null;
					taskAwaiter3 = (TaskAwaiter<System.__Canon>)54545;
					num = 0;
					num3 = (int)(&awaiter);
					result = null;
					goto IL_0d96;
				}
			}
			else
			{
				obj3 = 0;
				taskAwaiter = (TaskAwaiter<System.__Canon>)(&(ref reference));
				obj4 = (object)(&num);
				ex = null;
			}
			TaskAwaiter<System.__Canon> taskAwaiter5 = (TaskAwaiter<System.__Canon>)reference._003C_003Eu__1;
			reference._003C_003Eu__1 = (TaskAwaiter<HttpListenerContext>)0;
			reference._003C_003E1__state = -1;
			taskAwaiter2 = (TaskAwaiter<System.__Canon>)reference._003C_003Eu__1;
			num2 = -1;
			num = -1;
			goto IL_0cc5;
			IL_0dff:
			// not recovered: Unmanaged memory load: [v940 @ X0_v46+8]
			num3 = 0;
			// not recovered: Indirect call: [v940 @ X0_v46] (should have been resolved before IL gen)
			Task<System.__Canon> task;
			taskAwaiter3 = (TaskAwaiter<System.__Canon>)task;
			goto IL_0dc5;
			IL_06d5:
			// not recovered: Method not found @186D9C8
			reference2 = ref *(_003CGetDiscordAuthCode_003Ed__24*)null;
			goto IL_0dff;
			IL_0f24:
			reference._003C_003E1__state = -2;
			object obj14 = default;
			object obj13 = (object)(&obj14);
			object obj15 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref reference, 32));
			obj15 = 0;
			// not recovered: Method not found @1833880
			// not recovered: Method not found @18338E0
			bool flag8 = obj12 == null;
			object obj16 = !flag8;
			if (obj16 == null)
			{
			}
			// not recovered: Method not found @18338E0
			AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder<System.__Canon>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref reference, 8));
			// not recovered: Unmanaged memory load: [v1217 @ X8_v6+v1213 @ X19_v2*8]
			((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder2)->SetException((Exception)0);
			return;
			IL_0dc5:
			taskAwaiter4 = (TaskAwaiter<System.__Canon>)(&num);
			goto IL_0a33;
			IL_0aba:
			NullReferenceException ex2 = new NullReferenceException();
			if ((nint)httpListener2 == 2)
			{
				// not recovered: Method not found @3AE3D70
				// not recovered: Method not found @3AE3D80
				obj3 = 1;
			}
			else
			{
				if ((nint)httpListener2 != 1)
				{
					// not recovered: Method not found @1604A84
					bool flag9 = (nint)httpListener2 != 1;
					NullReferenceException ex3 = ex2;
					if (!flag9)
					{
						// not recovered: Method not found @3AE3D70
						// not recovered: Unmanaged memory load: [3CD4FE8]
						object obj17 = 0;
						object obj19 = default;
						object obj18 = obj19;
						// not recovered: Method not found @1834088
						object obj21 = default;
						object obj20 = obj21 & 1;
						if (obj20 != null)
						{
							object obj22 = 0;
							object obj23 = (object)(&obj14);
							// not recovered: Method not found @3AE3D80
							obj12 = 0;
							object obj24 = 0;
							goto IL_0f24;
						}
						// not recovered: Method not found @3AE3E10
						object obj25 = obj19;
						httpListener2 = (HttpListener)(61775872 + 568);
						// not recovered: Method not found @3AE3E20
						// not recovered: Method not found @3AE3D80
						reference2 = ref *(_003CGetDiscordAuthCode_003Ed__24*)null;
						NullReferenceException ex4 = default;
						ex3 = ex4;
					}
					// not recovered: Method not found @1924FDC
					// not recovered: Method not found @15D4904
					return;
				}
				// not recovered: Method not found @3AE3D70
				// not recovered: Method not found @3AE3D80
				object obj26 = default;
				ex = (OutOfMemoryException)obj26;
			}
			obj11 = 0;
			obj12 = 0;
			num3 = (int)httpListener2;
			result = null;
			goto IL_0d96;
			IL_0d96:
			object obj27 = obj4 & 0x80000000L;
			if (obj27 != null)
			{
				Task<System.__Canon> task2 = taskAwaiter.m_task;
				object stateObject = ((Task)task2).m_stateObject;
				if (((Task)task2).m_stateObject != null)
				{
					nint num4 = (nint)stateObject;
					// not recovered: Unmanaged memory load: [3CD4D08]
					taskAwaiter5 = (TaskAwaiter<System.__Canon>)0;
					// not recovered: Unmanaged memory load: [v984 @ X8_v25 (Il2CppClass<System.Object>)+126]
					taskAwaiter3 = (TaskAwaiter<System.__Canon>)0;
					// not recovered: Unmanaged memory load: [v984 @ X8_v25 (Il2CppClass<System.Object>)+126]
					if ((nint)0 == 0)
					{
						goto IL_0857;
					}
					// not recovered: Unmanaged memory load: [v984 @ X8_v25 (Il2CppClass<System.Object>)+90]
					TaskAwaiter<System.__Canon> taskAwaiter6 = (TaskAwaiter<System.__Canon>)((nint)0 + (nint)8);
					while (true)
					{
						// not recovered: Unmanaged memory load: [v1130 @ X10_v10 (System.Runtime.CompilerServices.TaskAwaiter`1<System.__Canon>)-8]
						if (0 == (nint)taskAwaiter5.m_task)
						{
							break;
						}
						// not recovered: Unmanaged memory load: [v984 @ X8_v25 (Il2CppClass<System.Object>)+126]
						taskAwaiter3 = (TaskAwaiter<System.__Canon>)(-1);
						taskAwaiter5 = (TaskAwaiter<System.__Canon>)(taskAwaiter6 + 16);
						bool flag10 = taskAwaiter3 != (TaskAwaiter<System.__Canon>)(object)1;
						taskAwaiter6 = taskAwaiter5;
						if (flag10)
						{
							continue;
						}
						goto IL_0857;
					}
					object obj28 = num4 + taskAwaiter6.m_task;
					object obj29 = obj28 + 304;
					taskAwaiter5 = taskAwaiter6;
					taskAwaiter3 = (TaskAwaiter<System.__Canon>)taskAwaiter6.m_task;
					goto IL_0e77;
				}
			}
			goto IL_0e26;
			IL_0a5e:
			NullReferenceException ex5 = new NullReferenceException();
			httpListener2 = (HttpListener)num3;
			goto IL_0a74;
			IL_0a82:
			NullReferenceException ex6 = new NullReferenceException();
			goto IL_0a90;
			IL_0a9e:
			NullReferenceException ex7 = new NullReferenceException();
			goto IL_0aac;
			IL_0cc5:
			System.__Canon result2 = taskAwaiter2.GetResult();
			bool flag11 = result2 == null;
			httpListenerResponse = null;
			taskAwaiter3 = (TaskAwaiter<System.__Canon>)num2;
			num3 = 0;
			if (flag11)
			{
				goto IL_0a09;
			}
			// not recovered: Unmanaged memory load: [v127 @ X0_v36 (System.__Canon)+10]
			object obj30 = 0;
			// not recovered: Unmanaged memory load: [v127 @ X0_v36 (System.__Canon)+10]
			bool flag12 = (nint)0 == 0;
			taskAwaiter5 = (TaskAwaiter<System.__Canon>)(&num);
			taskAwaiter4 = (TaskAwaiter<System.__Canon>)(&num);
			taskAwaiter3 = (TaskAwaiter<System.__Canon>)(&httpListenerResponse);
			num3 = 0;
			if (flag12)
			{
				goto IL_0a17;
			}
			// not recovered: Unmanaged memory load: [v143 @ X8_v30+50]
			object obj31 = 0;
			// not recovered: Unmanaged memory load: [v143 @ X8_v30+50]
			bool flag13 = (nint)0 == 0;
			taskAwaiter5 = (TaskAwaiter<System.__Canon>)(&num);
			taskAwaiter4 = (TaskAwaiter<System.__Canon>)(&num);
			taskAwaiter3 = (TaskAwaiter<System.__Canon>)(&httpListenerResponse);
			num3 = 0;
			if (flag13)
			{
				goto IL_0a25;
			}
			// not recovered: Unmanaged memory load: [3CE5528]
			object obj32 = 0;
			taskAwaiter3 = (TaskAwaiter<System.__Canon>)obj31;
			num3 = (int)obj32;
			// not recovered: Unmanaged memory load: [v214 @ X9_v4 (System.Runtime.CompilerServices.TaskAwaiter`1<System.__Canon>)+238]
			reference2 = ref *(_003CGetDiscordAuthCode_003Ed__24*)null;
			// not recovered: Indirect call: [v214 @ X9_v4 (System.Runtime.CompilerServices.TaskAwaiter`1<System.__Canon>)+230] (should have been resolved before IL gen)
			bool flag14 = httpListenerResponse == null;
			taskAwaiter5 = (TaskAwaiter<System.__Canon>)(&num);
			taskAwaiter4 = (TaskAwaiter<System.__Canon>)(&num);
			if (flag14)
			{
				goto IL_0a41;
			}
			httpListenerResponse.StatusCode = 200;
			bool flag15 = httpListenerResponse == null;
			taskAwaiter5 = (TaskAwaiter<System.__Canon>)(&num);
			reference2 = ref *(_003CGetDiscordAuthCode_003Ed__24*)null;
			taskAwaiter4 = (TaskAwaiter<System.__Canon>)(&num);
			num3 = 200;
			if (flag15)
			{
				goto IL_0a5e;
			}
			// not recovered: Unmanaged memory load: [3CE5520]
			object obj33 = 0;
			httpListener2 = (HttpListener)obj33;
			object obj34 = httpListenerResponse + 112;
			obj34 = obj33;
			// not recovered: Method not found @1833880
			bool flag16 = reference._003Clistener_003E5__2 == null;
			taskAwaiter5 = (TaskAwaiter<System.__Canon>)(&num);
			reference2 = ref *(_003CGetDiscordAuthCode_003Ed__24*)null;
			taskAwaiter4 = (TaskAwaiter<System.__Canon>)(&num);
			if (flag16)
			{
				goto IL_0a74;
			}
			reference._003Clistener_003E5__2.Stop();
			object obj35 = ((TaskAwaiter<System.__Canon>)(&num)).m_task & 0x80000000L;
			bool flag17 = obj35 == null;
			taskAwaiter5 = (TaskAwaiter<System.__Canon>)(&num);
			reference2 = ref *(_003CGetDiscordAuthCode_003Ed__24*)null;
			num3 = 0;
			if (!flag17)
			{
				TaskAwaiter<System.__Canon> taskAwaiter7 = (TaskAwaiter<System.__Canon>)(&httpListenerResponse);
				Task<System.__Canon> task3 = taskAwaiter7.m_task;
				bool flag18 = taskAwaiter7.m_task == null;
				taskAwaiter5 = (TaskAwaiter<System.__Canon>)(&num);
				reference2 = ref *(_003CGetDiscordAuthCode_003Ed__24*)null;
				num3 = 0;
				if (!flag18)
				{
					nint num5 = (nint)task3;
					// not recovered: Unmanaged memory load: [3CD4D08]
					taskAwaiter5 = (TaskAwaiter<System.__Canon>)0;
					// not recovered: Unmanaged memory load: [v791 @ X8_v42 (Il2CppClass<System.Threading.Tasks.Task`1<System.__Canon>>)+126]
					task = (Task<System.__Canon>)0;
					// not recovered: Unmanaged memory load: [v791 @ X8_v42 (Il2CppClass<System.Threading.Tasks.Task`1<System.__Canon>>)+126]
					if ((nint)0 == 0)
					{
						goto IL_06d5;
					}
					// not recovered: Unmanaged memory load: [v791 @ X8_v42 (Il2CppClass<System.Threading.Tasks.Task`1<System.__Canon>>)+90]
					TaskAwaiter<System.__Canon> taskAwaiter8 = (TaskAwaiter<System.__Canon>)((nint)0 + (nint)8);
					while (true)
					{
						// not recovered: Unmanaged memory load: [v867 @ X10_v21 (System.Runtime.CompilerServices.TaskAwaiter`1<System.__Canon>)-8]
						if (0 == (nint)taskAwaiter5.m_task)
						{
							break;
						}
						// not recovered: Unmanaged memory load: [v791 @ X8_v42 (Il2CppClass<System.Threading.Tasks.Task`1<System.__Canon>>)+126]
						task = (Task<System.__Canon>)(-1);
						taskAwaiter5 = (TaskAwaiter<System.__Canon>)(taskAwaiter8 + 16);
						bool flag19 = (nint)task != 1;
						taskAwaiter8 = taskAwaiter5;
						if (flag19)
						{
							continue;
						}
						goto IL_06d5;
					}
					task = taskAwaiter8.m_task;
					object obj36 = num5 + taskAwaiter8.m_task;
					object obj37 = obj36 + 304;
					taskAwaiter5 = taskAwaiter8;
					reference2 = ref *(_003CGetDiscordAuthCode_003Ed__24*)null;
					goto IL_0dff;
				}
			}
			goto IL_0dc5;
			IL_0a90:
			NullReferenceException ex8 = new NullReferenceException();
			goto IL_0a9e;
			IL_0a33:
			OutOfMemoryException ex9 = new OutOfMemoryException();
			goto IL_0a41;
			IL_0857:
			// not recovered: Method not found @186D9C8
			reference2 = ref *(_003CGetDiscordAuthCode_003Ed__24*)null;
			goto IL_0e77;
			IL_0e77:
			// not recovered: Unmanaged memory load: [v1155 @ X0_v28+8]
			num3 = 0;
			// not recovered: Indirect call: [v1155 @ X0_v28] (should have been resolved before IL gen)
			goto IL_0e26;
			IL_0e26:
			bool flag20 = ex == null;
			object obj38 = !flag20;
			if (obj38 == null)
			{
				bool flag21 = obj3 == null;
				object obj39 = !flag21;
				OutOfMemoryException ex10 = ex;
				if (obj39 == null)
				{
					if ((nint)obj11 != 6)
					{
						bool flag22 = obj11 == null;
						object obj40 = !flag22;
						if (obj40 == null)
						{
							object obj24 = -1;
							goto IL_0f24;
						}
						return;
					}
					reference._003C_003E1__state = -2;
					object obj41 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref reference, 32));
					obj41 = 0;
					// not recovered: Method not found @1833880
					bool flag23 = obj12 == null;
					object obj42 = !flag23;
					if (obj42 == null)
					{
					}
					AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder3 = (AsyncTaskMethodBuilder<System.__Canon>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref reference, 8));
					((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder3)->SetResult(result);
					return;
				}
			}
			else
			{
				OutOfMemoryException ex10 = new OutOfMemoryException();
			}
			// not recovered: Method not found @186C100
			goto IL_0a09;
			IL_0a41:
			NullReferenceException ex11 = new NullReferenceException();
			// not recovered: Method not found @186C100
			goto IL_0a5e;
			IL_0a74:
			NullReferenceException ex12 = new NullReferenceException();
			goto IL_0a82;
			IL_0aac:
			NullReferenceException ex13 = new NullReferenceException();
			goto IL_0aba;
			IL_0a09:
			NullReferenceException ex14 = new NullReferenceException();
			goto IL_0a17;
			IL_0a17:
			NullReferenceException ex15 = new NullReferenceException();
			goto IL_0a25;
			IL_0a25:
			NullReferenceException ex16 = new NullReferenceException();
			goto IL_0a33;
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x60005A0")]
		[Address(RVA = "0x1C57018", Offset = "0x1C53018", Length = "0x68")]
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
	[Token(Token = "0x20000E1")]
	private struct _003CGetTokenAsync_003Ed__25 : IAsyncStateMachine
	{
		[Token(Token = "0x400043B")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x400043C")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder<TokenReader> _003C_003Et__builder;

		[Token(Token = "0x400043D")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
		public DiscordManager _003C_003E4__this;

		[Token(Token = "0x400043E")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
		private string _003CredirectUri_003E5__2;

		[Token(Token = "0x400043F")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x30")]
		private TaskAwaiter<string> _003C_003Eu__1;

		[Token(Token = "0x4000440")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x38")]
		private TaskAwaiter<HttpResponseMessage> _003C_003Eu__2;

		[Token(Token = "0x60005A1")]
		[Address(RVA = "0x1C57080", Offset = "0x1C53080", Length = "0xA94")]
		private unsafe void MoveNext()
		{
			TaskAwaiter<System.__Canon> taskAwaiter;
			TaskAwaiter<System.__Canon> taskAwaiter2;
			object obj8;
			System.__Canon _Canon;
			nint num;
			if (_003C_003E1__state != 0)
			{
				if (_003C_003E1__state == 1)
				{
					_003C_003Eu__2 = (TaskAwaiter<HttpResponseMessage>)0;
					_003C_003E1__state = -1;
					taskAwaiter = (TaskAwaiter<System.__Canon>)_003C_003Eu__2;
					goto IL_07a1;
				}
				if (_003C_003E1__state == 2)
				{
					_003C_003Eu__1 = (TaskAwaiter<string>)0;
					_003C_003E1__state = -1;
					taskAwaiter2 = (TaskAwaiter<System.__Canon>)_003C_003Eu__1;
					goto IL_08a0;
				}
				// not recovered: Unmanaged memory load: [3CE55C8]
				object obj = 0;
				object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 40));
				obj2 = obj;
				// not recovered: Method not found @1833880
				// not recovered: Unmanaged memory load: [3CD8310]
				object obj3 = 0;
				// not recovered: Method not found @1833988
				// not recovered: Unmanaged memory load: [3CE55D8]
				object format = 0;
				object arg = default;
				string url = string.Format((string)format, arg, obj2);
				Application.OpenURL(url);
				// not recovered: Unmanaged memory load: [3CE5560]
				object obj4 = 0;
				object obj5 = default;
				Func<System.__Canon> func = new Func<System.__Canon>(_003C_003E4__this, (IntPtr)obj5);
				// not recovered: Unmanaged memory load: [3CE5550]
				obj5 = 0;
				num = (nint)obj5;
				// not recovered: Unmanaged memory load: [3CE5590]
				object obj6 = 0;
				_Canon = (System.__Canon)obj6;
				// not recovered: Method not found @1FF0C14
				object obj7 = default;
				bool flag = obj7 == null;
				obj8 = 0;
				if (flag)
				{
					goto IL_0a70;
				}
				// not recovered: Method not found @23A211C
				// not recovered: Method not found @2380FC0
				object obj10 = default;
				object obj9 = obj10 & 1;
				bool flag2 = obj9 == null;
				obj8 = 0;
				TaskAwaiter<System.__Canon> awaiter = default;
				taskAwaiter2 = awaiter;
				if (flag2)
				{
					_003C_003E1__state = 0;
					object obj11 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 48));
					obj11 = awaiter;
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
				taskAwaiter2 = (TaskAwaiter<System.__Canon>)_003C_003Eu__1;
			}
			System.__Canon result = taskAwaiter2.GetResult();
			if (result == null)
			{
				goto IL_094e;
			}
			// not recovered: Unmanaged memory load: [3CE5470]
			object obj12 = 0;
			Dictionary<System.__Canon, System.__Canon> dictionary = new Dictionary<System.__Canon, System.__Canon>();
			// not recovered: Unmanaged memory load: [3CE5468]
			object obj13 = 0;
			_Canon = (System.__Canon)obj13;
			if (dictionary == null)
			{
				goto IL_0a7e;
			}
			// not recovered: Unmanaged memory load: [3CE55C0]
			object key = 0;
			// not recovered: Unmanaged memory load: [3CE55D0]
			object value = 0;
			// not recovered: Unmanaged memory load: [3CE3FE8]
			object obj14 = 0;
			dictionary.Add((System.__Canon)key, (System.__Canon)value);
			// not recovered: Unmanaged memory load: [3CE5528]
			object key2 = 0;
			dictionary.Add((System.__Canon)key2, result);
			// not recovered: Unmanaged memory load: [3CE55B8]
			object obj15 = 0;
			obj8 = obj14;
			_Canon = (System.__Canon)obj15;
			dictionary.Add((System.__Canon)obj15, (System.__Canon)(object)_003CredirectUri_003E5__2);
			bool flag3 = (object)_003C_003E4__this == null;
			num = (nint)_003CredirectUri_003E5__2;
			if (flag3)
			{
				goto IL_0a8c;
			}
			object value2 = _003C_003E4__this + 48;
			bool flag4 = string.IsNullOrEmpty((string)value2);
			bool flag5 = !flag4;
			object obj16 = !flag5;
			if (obj16 == null)
			{
				// not recovered: Unmanaged memory load: [3CE55E0]
				object obj17 = 0;
				dictionary.Add((System.__Canon)obj17, (System.__Canon)value2);
				// not recovered: Unmanaged memory load: [3CE4000]
				object obj18 = 0;
				obj8 = obj18;
				dictionary[(System.__Canon)key] = (System.__Canon)obj17;
				value2 = 0;
				// not recovered: Method not found @1833880
			}
			// not recovered: Unmanaged memory load: [3CE5568]
			object obj19 = 0;
			HttpClient httpClient = new HttpClient();
			// not recovered: Unmanaged memory load: [3CE55A0]
			object name = 0;
			Encoding encoding = Encoding.GetEncoding((string)name);
			long num2 = default;
			string text = num2.ToString();
			// not recovered: Unmanaged memory load: [3CD5F98]
			object obj20 = 0;
			string text2 = text + (string)obj20;
			bool flag6 = encoding == null;
			num = 0;
			_Canon = (System.__Canon)(object)text2;
			if (flag6)
			{
				goto IL_0a9a;
			}
			nint num3 = (nint)encoding;
			// not recovered: Unmanaged memory load: [v1190 @ X8_v60 (Il2CppClass<System.Text.Encoding>)+248]
			num = 0;
			// not recovered: Indirect call: [v1190 @ X8_v60 (Il2CppClass<System.Text.Encoding>)+240] (should have been resolved before IL gen)
			byte[] inArray = default;
			string text3 = Convert.ToBase64String(inArray);
			// not recovered: Unmanaged memory load: [3CE5580]
			object obj21 = 0;
			HttpRequestMessage httpRequestMessage = new HttpRequestMessage();
			// not recovered: Unmanaged memory load: [3CE5570]
			object obj22 = 0;
			object obj23 = obj22;
			bool flag7 = httpRequestMessage == null;
			_Canon = null;
			if (flag7)
			{
				goto IL_0aa8;
			}
			// not recovered: Unmanaged memory load: [v911 @ X0_v116+98]
			object obj24 = 0;
			// not recovered: Unmanaged memory load: [v1254 @ X8_v70+20]
			httpRequestMessage.Method = (HttpMethod)0;
			// not recovered: Unmanaged memory load: [3CE5598]
			object obj25 = 0;
			object uriString = default;
			Uri requestUri = new Uri((string)uriString);
			// not recovered: Unmanaged memory load: [3CE55A8]
			uriString = 0;
			httpRequestMessage.RequestUri = requestUri;
			HttpRequestHeaders headers = httpRequestMessage.Headers;
			object obj26 = default;
			string name2 = ((Enum)(&obj26)).ToString();
			// not recovered: Unmanaged memory load: [3CE55B0]
			object obj27 = 0;
			string text4 = (string)obj27 + text3;
			bool flag8 = headers == null;
			num = 0;
			_Canon = (System.__Canon)(object)text3;
			if (flag8)
			{
				goto IL_0ab6;
			}
			headers.Add(name2, text4);
			HttpRequestHeaders headers2 = httpRequestMessage.Headers;
			object obj28 = default;
			string text5 = ((Enum)(&obj28)).ToString();
			bool flag9 = headers2 == null;
			obj8 = 0;
			num = (nint)text4;
			_Canon = (System.__Canon)(object)text5;
			if (flag9)
			{
				goto IL_0ac4;
			}
			// not recovered: Unmanaged memory load: [3CE54C0]
			object value3 = 0;
			headers2.Add(text5, (string)value3);
			// not recovered: Unmanaged memory load: [3CE5558]
			object obj29 = 0;
			FormUrlEncodedContent formUrlEncodedContent = new FormUrlEncodedContent((IEnumerable<KeyValuePair<string, string>>)dictionary);
			object obj30 = httpRequestMessage + 56;
			obj30 = formUrlEncodedContent;
			// not recovered: Method not found @1833880
			bool flag10 = httpClient == null;
			obj8 = 0;
			num = 0;
			_Canon = (System.__Canon)(object)formUrlEncodedContent;
			if (flag10)
			{
				goto IL_0ad2;
			}
			Task<HttpResponseMessage> task = httpClient.SendAsync(httpRequestMessage);
			bool flag11 = task == null;
			obj8 = 0;
			num = 0;
			_Canon = (System.__Canon)(object)httpRequestMessage;
			if (!flag11)
			{
				// not recovered: Method not found @23A211C
				// not recovered: Method not found @2380FC0
				object obj32 = default;
				object obj31 = obj32 & 1;
				bool flag12 = obj31 == null;
				obj8 = 0;
				num = 0;
				TaskAwaiter<System.__Canon> awaiter2 = default;
				taskAwaiter = awaiter2;
				if (!flag12)
				{
					goto IL_07a1;
				}
				_003C_003E1__state = 1;
				object obj33 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 56));
				obj33 = awaiter2;
				// not recovered: Method not found @1833880
				AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder<System.__Canon>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
				((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder2)->AwaitUnsafeOnCompleted(ref awaiter2, ref this);
				return;
			}
			goto IL_0ae0;
			IL_0aa8:
			NullReferenceException ex = new NullReferenceException();
			goto IL_0ab6;
			IL_0a9a:
			NullReferenceException ex2 = new NullReferenceException();
			goto IL_0aa8;
			IL_07a1:
			System.__Canon result2 = taskAwaiter.GetResult();
			if (result2 != null)
			{
				// not recovered: Unmanaged memory load: [v205 @ X0_v72 (System.__Canon)+20]
				if ((nint)0 != 200)
				{
					goto IL_094e;
				}
				// not recovered: Unmanaged memory load: [v205 @ X0_v72 (System.__Canon)+38]
				bool flag13 = (nint)0 == 0;
				_Canon = null;
				if (flag13)
				{
					goto IL_0aee;
				}
				// not recovered: Unmanaged memory load: [v205 @ X0_v72 (System.__Canon)+38]
				Task<string> task2 = ((HttpContent)0).ReadAsStringAsync();
				bool flag14 = task2 == null;
				_Canon = null;
				if (!flag14)
				{
					// not recovered: Method not found @23A211C
					// not recovered: Method not found @2380FC0
					object obj35 = default;
					object obj34 = obj35 & 1;
					bool flag15 = obj34 == null;
					TaskAwaiter<System.__Canon> awaiter3 = default;
					taskAwaiter2 = awaiter3;
					if (!flag15)
					{
						goto IL_08a0;
					}
					_003C_003E1__state = 2;
					object obj36 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 48));
					obj36 = awaiter3;
					// not recovered: Method not found @1833880
					AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder3 = (AsyncTaskMethodBuilder<System.__Canon>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder3)->AwaitUnsafeOnCompleted(ref awaiter3, ref this);
					return;
				}
				goto IL_0afc;
			}
			NullReferenceException ex3 = new NullReferenceException();
			_Canon = null;
			goto IL_0a62;
			IL_0ab6:
			NullReferenceException ex4 = new NullReferenceException();
			goto IL_0ac4;
			IL_0ac4:
			NullReferenceException ex5 = new NullReferenceException();
			goto IL_0ad2;
			IL_094e:
			System.__Canon result3 = null;
			goto IL_0cee;
			IL_0ae0:
			NullReferenceException ex6 = new NullReferenceException();
			goto IL_0aee;
			IL_0a8c:
			NullReferenceException ex7 = new NullReferenceException();
			goto IL_0a9a;
			IL_0aee:
			NullReferenceException ex8 = new NullReferenceException();
			goto IL_0afc;
			IL_0afc:
			NullReferenceException ex9 = new NullReferenceException();
			bool flag16 = (nint)_Canon != 1;
			NullReferenceException ex10 = ex9;
			if (!flag16)
			{
				// not recovered: Method not found @3AE3D70
				// not recovered: Unmanaged memory load: [3CD4FE8]
				object obj37 = 0;
				object obj39 = default;
				object obj38 = obj39;
				// not recovered: Method not found @1834088
				object obj41 = default;
				object obj40 = obj41 & 1;
				if (obj40 != null)
				{
					object obj42 = 0;
					object obj44 = default;
					object obj43 = (object)(&obj44);
					object obj45 = 0;
					// not recovered: Method not found @3AE3D80
					_003C_003E1__state = -2;
					object obj46 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 40));
					obj46 = 0;
					// not recovered: Method not found @1833880
					// not recovered: Method not found @18338E0
					// not recovered: Method not found @18338E0
					AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder4 = (AsyncTaskMethodBuilder<System.__Canon>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
					// not recovered: Unmanaged memory load: [v1128 @ X20_v8+v701 @ X22_v5*8]
					((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder4)->SetException((Exception)0);
					return;
				}
				// not recovered: Method not found @3AE3E10
				object obj47 = obj39;
				_Canon = (System.__Canon)(61775872 + 568);
				// not recovered: Method not found @3AE3E20
				// not recovered: Method not found @3AE3D80
				num = 0;
				NullReferenceException ex11 = default;
				ex10 = ex11;
			}
			// not recovered: Method not found @1924FDC
			// not recovered: Method not found @15D4904
			return;
			IL_0cee:
			object obj48 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 40));
			obj48 = 0;
			_003C_003E1__state = -2;
			AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder5 = (AsyncTaskMethodBuilder<System.__Canon>)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
			// not recovered: Method not found @1833880
			((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder5)->SetResult(result3);
			return;
			IL_08a0:
			System.__Canon result4 = taskAwaiter2.GetResult();
			// not recovered: Unmanaged memory load: [3CE5588]
			object obj49 = 0;
			_Canon = (System.__Canon)obj49;
			// not recovered: Method not found @1F16EB4
			System.__Canon _Canon2 = default;
			if (_Canon2 == null)
			{
				goto IL_0a62;
			}
			// not recovered: Unmanaged memory load: [v387 @ X0_v66 (System.__Canon)+10]
			bool flag17 = string.IsNullOrEmpty((string)0);
			bool flag18 = !flag17;
			object obj50 = !flag18;
			object obj51 = ~obj50;
			result3 = ((obj51 != null) ? _Canon2 : null);
			goto IL_0cee;
			IL_0ad2:
			NullReferenceException ex12 = new NullReferenceException();
			goto IL_0ae0;
			IL_0a62:
			NullReferenceException ex13 = new NullReferenceException();
			goto IL_0a70;
			IL_0a70:
			NullReferenceException ex14 = new NullReferenceException();
			goto IL_0a7e;
			IL_0a7e:
			NullReferenceException ex15 = new NullReferenceException();
			goto IL_0a8c;
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x60005A2")]
		[Address(RVA = "0x1C57B14", Offset = "0x1C53B14", Length = "0x68")]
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

	[Token(Token = "0x4000427")]
	protected static DiscordManager s_instance;

	[Token(Token = "0x4000428")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
	protected bool m_bInitialized;

	[Token(Token = "0x4000429")]
	private const long clientId = 0L;

	[Token(Token = "0x400042A")]
	private const string clientSecret = "";

	[Token(Token = "0x400042B")]
	private const int listenPort = 54545;

	[Token(Token = "0x400042C")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
	private string cachedToken;

	[Token(Token = "0x400042D")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x30")]
	private string refreshToken;

	[Token(Token = "0x400042E")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x38")]
	private DateTime tokenExpiration;

	[CompilerGenerated]
	[Token(Token = "0x400042F")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x40")]
	private Action<string> m_onTokenReceived;

	[Token(Token = "0x17000036")]
	public static DiscordManager Instance
	{
		[Token(Token = "0x600058E")]
		[Address(RVA = "0x1C45A5C", Offset = "0x1C41A5C", Length = "0xFC")]
		get
		{
			// not recovered: Unmanaged memory load: [3CE4CA0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v40 @ X8_v3+98]
			object obj3 = 0;
			if ((UnityEngine.Object)obj3 == null)
			{
				// not recovered: Unmanaged memory load: [3CD4940]
				object obj4 = 0;
				// not recovered: Unmanaged memory load: [3CE4CB0]
				object obj5 = 0;
				GameObject gameObject = new GameObject((string)obj5);
				if ((object)gameObject != null)
				{
					// not recovered: Unmanaged memory load: [3CE4CA8]
					object obj6 = 0;
					// not recovered: Method not found @1E8AC94
					DiscordManager result = default;
					return result;
				}
				return (DiscordManager)(object)new NullReferenceException();
			}
			object obj7 = obj;
			// not recovered: Unmanaged memory load: [v70 @ X8_v5+98]
			return (DiscordManager)0;
		}
	}

	[Token(Token = "0x17000037")]
	public static bool Initialized
	{
		[Token(Token = "0x600058F")]
		[Address(RVA = "0x1C56068", Offset = "0x1C52068", Length = "0x1C")]
		get
		{
			DiscordManager instance = Instance;
			if ((object)instance != null)
			{
				return instance.m_bInitialized;
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	[Token(Token = "0x14000006")]
	private event Action<string> onTokenReceived
	{
		[CompilerGenerated]
		[Token(Token = "0x6000594")]
		[Address(RVA = "0x1C562D0", Offset = "0x1C522D0", Length = "0xC4")]
		add
		{
			// not recovered: Unmanaged memory load: [3CD7318]
			object obj = 0;
			object obj2 = this + 64;
			Delegate obj3 = (Delegate)obj2;
			object obj5 = default;
			Delegate obj9 = default;
			while (true)
			{
				Delegate obj4 = Delegate.Combine(obj3, value);
				if ((object)obj4 != null)
				{
					// not recovered: Method not found @1833984
					bool flag = obj5 == null;
					object obj6 = !flag;
					object obj7 = obj5;
					if (obj6 == null)
					{
						break;
					}
				}
				else
				{
					object obj7 = 0;
				}
				// not recovered: Method not found @1924B00
				// not recovered: Not implemented instruction: "Instruction DMB not yet implemented."
				Delegate obj8 = (((object)obj9 != obj3) ? obj9 : obj3);
				// not recovered: Method not found @1835088
				bool flag2 = (object)obj8 != obj3;
				obj3 = obj8;
				if (!flag2)
				{
					return;
				}
			}
			throw new InvalidCastException();
		}
		[CompilerGenerated]
		[Token(Token = "0x6000595")]
		[Address(RVA = "0x1C56394", Offset = "0x1C52394", Length = "0xC4")]
		remove
		{
			// not recovered: Unmanaged memory load: [3CD7318]
			object obj = 0;
			object obj2 = this + 64;
			Delegate obj3 = (Delegate)obj2;
			object obj5 = default;
			Delegate obj9 = default;
			while (true)
			{
				Delegate obj4 = Delegate.Remove(obj3, value);
				if ((object)obj4 != null)
				{
					// not recovered: Method not found @1833984
					bool flag = obj5 == null;
					object obj6 = !flag;
					object obj7 = obj5;
					if (obj6 == null)
					{
						break;
					}
				}
				else
				{
					object obj7 = 0;
				}
				// not recovered: Method not found @1924B00
				// not recovered: Not implemented instruction: "Instruction DMB not yet implemented."
				Delegate obj8 = (((object)obj9 != obj3) ? obj9 : obj3);
				// not recovered: Method not found @1835088
				bool flag2 = (object)obj8 != obj3;
				obj3 = obj8;
				if (!flag2)
				{
					return;
				}
			}
			throw new InvalidCastException();
		}
	}

	[Token(Token = "0x600058C")]
	[Address(RVA = "0x1C45B58", Offset = "0x1C41B58", Length = "0x8")]
	public void StartConnectLogin(EOSManager.OnConnectLoginCallback onLoginCallback)
	{
		StartConnectLogin(onLoginCallback, 0);
	}

	[Token(Token = "0x600058D")]
	[Address(RVA = "0x1C55E24", Offset = "0x1C51E24", Length = "0xF4")]
	private void StartConnectLogin(EOSManager.OnConnectLoginCallback onLoginCallback, int retryAttemptNumber = 0)
	{
		// not recovered: Unmanaged memory load: [3CE54D0]
		object obj = 0;
		_003C_003Ec__DisplayClass1_0 obj2 = new _003C_003Ec__DisplayClass1_0();
		// not recovered: Unmanaged memory load: [3CD7318]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CE54D8]
		object obj4 = 0;
		object obj5 = obj2 + 16;
		obj5 = onLoginCallback;
		// not recovered: Method not found @1833880
		obj2.retryAttemptNumber = retryAttemptNumber;
		object obj6 = obj2 + 32;
		obj6 = this;
		// not recovered: Method not found @1833880
		DiscordManager instance = Instance;
		Action<System.__Canon> callback = new Action<System.__Canon>(obj2, (IntPtr)obj4);
		instance.RequestOAuth2Token((Action<string>)callback);
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	[Token(Token = "0x6000590")]
	[Address(RVA = "0x1C56084", Offset = "0x1C52084", Length = "0x54")]
	private static void InitOnPlayMode()
	{
		// not recovered: Unmanaged memory load: [3CE4CA0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v35 @ X8_v3+98]
		object obj3 = 0;
		obj3 = 0;
		object obj4 = obj;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x6000591")]
	[Address(RVA = "0x1C560D8", Offset = "0x1C520D8", Length = "0xF0")]
	protected virtual void Awake()
	{
		// not recovered: Unmanaged memory load: [3CE4CA0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v43 @ X8_v3+98]
		object obj3 = 0;
		if ((UnityEngine.Object)obj3 != null)
		{
			GameObject obj4 = gameObject;
			UnityEngine.Object.Destroy(obj4);
			return;
		}
		object obj5 = obj;
		// not recovered: Unmanaged memory load: [v61 @ X8_v6+98]
		object obj6 = 0;
		obj6 = this;
		object obj7 = obj;
		// not recovered: Method not found @1833880
		GameObject target = gameObject;
		UnityEngine.Object.DontDestroyOnLoad(target);
		m_bInitialized = true;
	}

	[Token(Token = "0x6000592")]
	[Address(RVA = "0x1C561C8", Offset = "0x1C521C8", Length = "0xB4")]
	protected virtual void OnEnable()
	{
		// not recovered: Unmanaged memory load: [3CE4CA0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v43 @ X8_v3+98]
		object obj3 = 0;
		if ((UnityEngine.Object)obj3 == null)
		{
			object obj4 = obj;
			// not recovered: Unmanaged memory load: [v60 @ X8_v5+98]
			object obj5 = 0;
			obj5 = this;
			object obj6 = obj;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x6000593")]
	[Address(RVA = "0x1C5627C", Offset = "0x1C5227C", Length = "0x54")]
	protected virtual void OnDestroy()
	{
		// not recovered: Unmanaged memory load: [3CE4CA0]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v35 @ X8_v3+98]
		object obj3 = 0;
		obj3 = 0;
		object obj4 = obj;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x6000596")]
	[Address(RVA = "0x1C55F18", Offset = "0x1C51F18", Length = "0x150")]
	public void RequestOAuth2Token(Action<string> callback)
	{
		onTokenReceived += callback;
		object obj = this + 40;
		if (obj != null)
		{
			DateTime now = DateTime.Now;
			if (now < tokenExpiration)
			{
				object obj2 = this + 64;
				object obj3 = obj2;
				bool flag = obj2 == null;
				nint num = unchecked((nint)null);
				if (!flag)
				{
					// not recovered: Unmanaged memory load: [v92 @ X8_v11+28]
					num = 0;
					// not recovered: Indirect call: [v92 @ X8_v11+18] (should have been resolved before IL gen)
				}
				obj2 = 0;
				// not recovered: Method not found @1833880
				return;
			}
		}
		// not recovered: Unmanaged memory load: [3CE54E0]
		object obj4 = 0;
		// not recovered: Unmanaged memory load: [3CE54E8]
		object obj5 = 0;
		cachedToken = null;
		// not recovered: Method not found @1833880
		Task<TokenReader> tokenAsync = GetTokenAsync();
		Action<System.__Canon> continuationAction = new Action<System.__Canon>(this, (IntPtr)obj5);
		Task task = ((Task<System.__Canon>)(object)tokenAsync).ContinueWith((Action<Task<System.__Canon>>)continuationAction);
	}

	[Token(Token = "0x6000597")]
	[Address(RVA = "0x1C56530", Offset = "0x1C52530", Length = "0x150")]
	private void GetTokenAsyncComplete(Task<TokenReader> tokenTask)
	{
		TaskStatus status = tokenTask.Status;
		object obj3;
		object obj2;
		if (status == TaskStatus.RanToCompletion)
		{
			System.__Canon result = ((Task<System.__Canon>)(object)tokenTask).Result;
			if (result != null)
			{
				object obj = this + 40;
				// not recovered: Unmanaged memory load: [v59 @ X0_v16 (System.__Canon)+10]
				obj = 0;
				// not recovered: Method not found @1833880
				DateTime now = DateTime.Now;
				// not recovered: Unmanaged memory load: [v59 @ X0_v16 (System.__Canon)+18]
				double value = 0.0 + 3262119936.0;
				TimeSpan timeSpan = TimeSpan.FromSeconds(value);
				DateTime dateTime = now + timeSpan;
				tokenExpiration = dateTime;
				// not recovered: Unmanaged memory load: [v59 @ X0_v16 (System.__Canon)+20]
				obj2 = 0;
				obj3 = this + 48;
				// not recovered: Unmanaged memory load: [v59 @ X0_v16 (System.__Canon)+20]
				obj3 = 0;
				nint num = unchecked((nint)null);
				goto IL_0153;
			}
		}
		obj3 = this + 40;
		obj3 = 0;
		obj2 = 0;
		goto IL_0153;
		IL_0153:
		// not recovered: Method not found @1833880
		object obj4 = this + 64;
		object obj5 = obj4;
		if (obj4 != null)
		{
			// not recovered: Unmanaged memory load: [v105 @ X8_v4+28]
			nint num = 0;
			// not recovered: Indirect call: [v105 @ X8_v4+18] (should have been resolved before IL gen)
		}
		obj4 = 0;
		// not recovered: Method not found @1833880
	}

	[AsyncStateMachine(typeof(_003CGetDiscordAuthCode_003Ed__24))]
	[Token(Token = "0x6000598")]
	[Address(RVA = "0x1C56680", Offset = "0x1C52680", Length = "0xC4")]
	private unsafe Task<string> GetDiscordAuthCode()
	{
		// not recovered: Method not found @22DEB64
		_003CGetDiscordAuthCode_003Ed__24 stateMachine = default;
		object obj = (nint)(&stateMachine) | (nint)8;
		// not recovered: Method not found @1833880
		AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder = (AsyncTaskMethodBuilder<System.__Canon>)((nint)(&stateMachine) | (nint)8);
		((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder)->Start(ref stateMachine);
		AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder<System.__Canon>)((nint)(&stateMachine) | (nint)8);
		return (Task<string>)(object)((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder2)->Task;
	}

	[AsyncStateMachine(typeof(_003CGetTokenAsync_003Ed__25))]
	[Token(Token = "0x6000599")]
	[Address(RVA = "0x1C56458", Offset = "0x1C52458", Length = "0xD8")]
	private unsafe Task<TokenReader> GetTokenAsync()
	{
		// not recovered: Method not found @22DEB64
		_003CGetTokenAsync_003Ed__25 stateMachine = default;
		object obj = (nint)(&stateMachine) | (nint)8;
		// not recovered: Method not found @1833880
		object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref stateMachine, 32));
		// not recovered: Method not found @1833880
		AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder = (AsyncTaskMethodBuilder<System.__Canon>)((nint)(&stateMachine) | (nint)8);
		((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder)->Start(ref stateMachine);
		AsyncTaskMethodBuilder<System.__Canon> asyncTaskMethodBuilder2 = (AsyncTaskMethodBuilder<System.__Canon>)((nint)(&stateMachine) | (nint)8);
		return (Task<TokenReader>)(object)((AsyncTaskMethodBuilder<System.__Canon>*)asyncTaskMethodBuilder2)->Task;
	}

	[Token(Token = "0x600059A")]
	[Address(RVA = "0x1C56744", Offset = "0x1C52744", Length = "0x8")]
	public DiscordManager()
	{
	}
}
