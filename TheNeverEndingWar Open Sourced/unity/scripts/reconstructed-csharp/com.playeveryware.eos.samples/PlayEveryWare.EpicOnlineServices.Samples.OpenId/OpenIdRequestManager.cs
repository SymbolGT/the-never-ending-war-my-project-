using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using PlayEveryWare.EpicOnlineServices.Utility;
using UnityEngine;
using UnityEngine.Networking;

namespace PlayEveryWare.EpicOnlineServices.Samples.OpenId;

[DisallowMultipleComponent]
[Token(Token = "0x20000D3")]
public class OpenIdRequestManager : MonoBehaviour
{
	[Serializable]
	[Token(Token = "0x20000D4")]
	private struct UserResponse
	{
		[Token(Token = "0x4000410")]
		[FieldOffset(Offset = "0x0")]
		public string user;

		[Token(Token = "0x4000411")]
		[FieldOffset(Offset = "0x8")]
		public string id_token;
	}

	[Serializable]
	[Token(Token = "0x20000D5")]
	private struct TokenResponse
	{
		[Token(Token = "0x4000412")]
		[FieldOffset(Offset = "0x0")]
		public UserResponse[] tokens;
	}

	[Serializable]
	[Token(Token = "0x20000D6")]
	private struct UserRequest
	{
		[Token(Token = "0x4000413")]
		[FieldOffset(Offset = "0x0")]
		public string username;

		[Token(Token = "0x4000414")]
		[FieldOffset(Offset = "0x8")]
		public string password;
	}

	[Serializable]
	[Token(Token = "0x20000D7")]
	private struct TokenRequest
	{
		[Token(Token = "0x4000415")]
		[FieldOffset(Offset = "0x0")]
		public UserRequest[] requests;
	}

	[CompilerGenerated]
	[Token(Token = "0x20000DC")]
	private sealed class _003CGetTokens_003Ed__20 : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x4000422")]
		[FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x4000423")]
		[FieldOffset(Offset = "0x18")]
		private object _003C_003E2__current;

		[Token(Token = "0x4000424")]
		[FieldOffset(Offset = "0x20")]
		public TokenRequest request;

		[Token(Token = "0x4000425")]
		[FieldOffset(Offset = "0x28")]
		public Action<TokenResponse?> callback;

		[Token(Token = "0x4000426")]
		[FieldOffset(Offset = "0x30")]
		private UnityWebRequest _003CwebRequest_003E5__2;

		[Token(Token = "0x17000034")]
		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			[Token(Token = "0x6000589")]
			[Address(RVA = "0x1C55DDC", Offset = "0x1C51DDC", Length = "0x8")]
			get
			{
				return _003C_003E2__current;
			}
		}

		[Token(Token = "0x17000035")]
		object IEnumerator.Current
		{
			[DebuggerHidden]
			[Token(Token = "0x600058B")]
			[Address(RVA = "0x1C55E1C", Offset = "0x1C51E1C", Length = "0x8")]
			get
			{
				return _003C_003E2__current;
			}
		}

		[DebuggerHidden]
		[Token(Token = "0x6000585")]
		[Address(RVA = "0x1C553D8", Offset = "0x1C513D8", Length = "0x28")]
		public _003CGetTokens_003Ed__20(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		[Token(Token = "0x6000586")]
		[Address(RVA = "0x1C559A8", Offset = "0x1C519A8", Length = "0x1C")]
		void IDisposable.Dispose()
		{
			if (_003C_003E1__state != 1)
			{
				object obj = _003C_003E1__state + 3;
				bool flag = obj == null;
				object obj2 = !flag;
				if (obj2 != null)
				{
					return;
				}
			}
			_003C_003Em__Finally1();
		}

		[Token(Token = "0x6000587")]
		[Address(RVA = "0x1C559C4", Offset = "0x1C519C4", Length = "0x368")]
		private bool MoveNext()
		{
			bool result;
			_003CGetTokens_003Ed__20 obj5 = default;
			nint num = default;
			TokenResponse tokenResponse;
			if (_003C_003E1__state != 1)
			{
				bool flag = _003C_003E1__state == 0;
				object obj = !flag;
				result = false;
				if (obj == null)
				{
					// not recovered: Unmanaged memory load: [3CE54A0]
					object obj2 = 0;
					_003C_003E1__state = -1;
					// not recovered: Method not found @1833988
					object obj3 = default;
					string bodyData = JsonUtility.ToJson(obj3);
					// not recovered: Unmanaged memory load: [3CD4A78]
					object uri = 0;
					UnityWebRequest unityWebRequest = UnityWebRequest.Put((string)uri, bodyData);
					object obj4 = obj5 + 48;
					obj4 = unityWebRequest;
					// not recovered: Method not found @1833880
					obj5._003C_003E1__state = -3;
					bool flag2 = obj5._003CwebRequest_003E5__2 == null;
					string text = null;
					num = (nint)unityWebRequest;
					if (flag2)
					{
						goto IL_0465;
					}
					// not recovered: Unmanaged memory load: [3CE54A8]
					object obj6 = 0;
					obj5._003CwebRequest_003E5__2.method = (string)obj6;
					bool flag3 = obj5._003CwebRequest_003E5__2 == null;
					text = null;
					num = (nint)obj6;
					if (flag3)
					{
						goto IL_0473;
					}
					// not recovered: Unmanaged memory load: [3CE54B8]
					object obj7 = 0;
					// not recovered: Unmanaged memory load: [3CE54C0]
					object obj8 = 0;
					text = (string)obj8;
					obj5._003CwebRequest_003E5__2.SetRequestHeader((string)obj7, (string)obj8);
					bool flag4 = obj5._003CwebRequest_003E5__2 == null;
					object obj9 = 0;
					num = (nint)obj7;
					if (flag4)
					{
						goto IL_0481;
					}
					// not recovered: Unmanaged memory load: [3CE54B0]
					object obj10 = 0;
					text = (string)obj8;
					obj5._003CwebRequest_003E5__2.SetRequestHeader((string)obj10, (string)obj8);
					bool flag5 = obj5._003CwebRequest_003E5__2 == null;
					obj9 = 0;
					tokenResponse = (TokenResponse)obj10;
					if (flag5)
					{
						goto IL_0497;
					}
					UnityWebRequestAsyncOperation unityWebRequestAsyncOperation = obj5._003CwebRequest_003E5__2.SendWebRequest();
					object obj11 = obj5 + 24;
					obj11 = unityWebRequestAsyncOperation;
					// not recovered: Method not found @1833880
					obj5._003C_003E1__state = 1;
					result = true;
				}
				goto IL_0576;
			}
			_003C_003E1__state = -3;
			if (_003CwebRequest_003E5__2 != null)
			{
				UnityWebRequest.Result result2 = _003CwebRequest_003E5__2.result;
				bool flag6 = result2 != UnityWebRequest.Result.Success;
				TokenResponse? tokenResponse2 = (TokenResponse?)(object)0;
				if (!flag6)
				{
					bool flag7 = obj5._003CwebRequest_003E5__2 == null;
					tokenResponse = (TokenResponse)0;
					if (flag7)
					{
						goto IL_04a5;
					}
					long responseCode = obj5._003CwebRequest_003E5__2.responseCode;
					bool flag8 = responseCode != 200;
					tokenResponse2 = (TokenResponse?)(object)0;
					if (!flag8)
					{
						UnityWebRequest unityWebRequest2 = obj5._003CwebRequest_003E5__2;
						bool flag9 = obj5._003CwebRequest_003E5__2 == null;
						tokenResponse = (TokenResponse)0;
						if (flag9)
						{
							goto IL_04b3;
						}
						bool flag10 = unityWebRequest2.m_DownloadHandler == null;
						tokenResponse = (TokenResponse)0;
						if (flag10)
						{
							goto IL_04c1;
						}
						string text2 = unityWebRequest2.m_DownloadHandler.text;
						TokenResponse value = JsonUtility.FromJson<TokenResponse>(text2);
						tokenResponse2 = value;
						string text = null;
					}
				}
				Action<TokenResponse?> action = obj5.callback;
				bool flag11 = obj5.callback == null;
				_003CGetTokens_003Ed__20 obj12 = obj5;
				if (!flag11)
				{
					// not recovered: Unmanaged memory load: [v266 @ X8_v15 (System.Action`1<System.Nullable`1<PlayEveryWare.EpicOnlineServices.Samples.OpenId.OpenIdRequestManager+TokenResponse>>)+28]
					object obj9 = 0;
					// not recovered: Indirect call: [v266 @ X8_v15 (System.Action`1<System.Nullable`1<PlayEveryWare.EpicOnlineServices.Samples.OpenId.OpenIdRequestManager+TokenResponse>>)+18] (should have been resolved before IL gen)
					string text = null;
					obj12 = obj5;
				}
				obj12._003C_003Em__Finally1();
				object obj13 = obj5 + 48;
				obj13 = 0;
				// not recovered: Method not found @1833880
				goto IL_0449;
			}
			NullReferenceException ex = new NullReferenceException();
			goto IL_0465;
			IL_0449:
			result = false;
			goto IL_0576;
			IL_0481:
			NullReferenceException ex2 = new NullReferenceException();
			tokenResponse = (TokenResponse)num;
			goto IL_0497;
			IL_0465:
			NullReferenceException ex3 = new NullReferenceException();
			goto IL_0473;
			IL_0497:
			NullReferenceException ex4 = new NullReferenceException();
			goto IL_04a5;
			IL_04a5:
			NullReferenceException ex5 = new NullReferenceException();
			goto IL_04b3;
			IL_04b3:
			NullReferenceException ex6 = new NullReferenceException();
			goto IL_04c1;
			IL_04c1:
			NullReferenceException ex7 = new NullReferenceException();
			bool flag12 = tokenResponse != (TokenResponse)(object)1;
			NullReferenceException ex8 = ex7;
			if (!flag12)
			{
				// not recovered: Method not found @3AE3D70
				// not recovered: Method not found @3AE3D80
				object obj14 = default;
				if (obj14 == null)
				{
					goto IL_0449;
				}
				// not recovered: Method not found @1604A64
				OutOfMemoryException ex9 = new OutOfMemoryException();
				ex8 = (NullReferenceException)(object)ex9;
			}
			// not recovered: Method not found @1604A44
			// not recovered: Method not found @1924FDC
			// not recovered: Method not found @15D4904
			bool result3 = default;
			return result3;
			IL_0473:
			NullReferenceException ex10 = new NullReferenceException();
			goto IL_0481;
			IL_0576:
			return result;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[Token(Token = "0x6000588")]
		[Address(RVA = "0x1C55D2C", Offset = "0x1C51D2C", Length = "0xB0")]
		private void _003C_003Em__Finally1()
		{
			UnityWebRequest unityWebRequest = _003CwebRequest_003E5__2;
			_003C_003E1__state = -1;
			if (_003CwebRequest_003E5__2 == null)
			{
				return;
			}
			nint num = (nint)unityWebRequest;
			// not recovered: Unmanaged memory load: [3CD4D08]
			object obj = 0;
			// not recovered: Unmanaged memory load: [v38 @ X8_v4 (Il2CppClass<UnityEngine.Networking.UnityWebRequest>)+126]
			object obj2 = 0;
			// not recovered: Unmanaged memory load: [v38 @ X8_v4 (Il2CppClass<UnityEngine.Networking.UnityWebRequest>)+126]
			if ((nint)0 == 0)
			{
				goto IL_00a9;
			}
			// not recovered: Unmanaged memory load: [v38 @ X8_v4 (Il2CppClass<UnityEngine.Networking.UnityWebRequest>)+90]
			object obj3 = (nint)0 + (nint)8;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v137 @ X10_v7-8]
				if (0 == (nint)obj)
				{
					break;
				}
				obj2--;
				obj3 += 16;
				if ((nint)obj2 != 1)
				{
					continue;
				}
				goto IL_00a9;
			}
			object obj4 = num + obj3;
			object obj5 = obj4 + 304;
			goto IL_0135;
			IL_0135:
			// not recovered: Indirect jump: [v152 @ X0_v2] (should have been resolved before IL gen)
			/*Error: End of method reached without returning.*/;
			IL_00a9:
			// not recovered: Method not found @186D9C8
			goto IL_0135;
		}

		[DebuggerHidden]
		[Token(Token = "0x600058A")]
		[Address(RVA = "0x1C55DE4", Offset = "0x1C51DE4", Length = "0x38")]
		void IEnumerator.Reset()
		{
			// not recovered: Method not found @18338E0
			NotSupportedException ex = new NotSupportedException();
			// not recovered: Method not found @18338E0
			throw new ArgumentNullException();
		}
	}

	[Token(Token = "0x400040C")]
	private const string tokensUrl = "";

	[Token(Token = "0x400040D")]
	protected static OpenIdRequestManager s_instance;

	[Token(Token = "0x400040E")]
	[FieldOffset(Offset = "0x20")]
	protected bool m_bInitialized;

	[Token(Token = "0x400040F")]
	[FieldOffset(Offset = "0x28")]
	private Dictionary<string, string> cachedTokens;

	[Token(Token = "0x17000032")]
	public static OpenIdRequestManager Instance
	{
		[Token(Token = "0x6000571")]
		[Address(RVA = "0x1C45B60", Offset = "0x1C41B60", Length = "0xFC")]
		get
		{
			// not recovered: Unmanaged memory load: [3CE4CB8]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v40 @ X8_v3+98]
			object obj3 = 0;
			if ((UnityEngine.Object)obj3 == null)
			{
				// not recovered: Unmanaged memory load: [3CD4940]
				object obj4 = 0;
				// not recovered: Unmanaged memory load: [3CE4CC8]
				object obj5 = 0;
				GameObject gameObject = new GameObject((string)obj5);
				if ((object)gameObject != null)
				{
					// not recovered: Unmanaged memory load: [3CE4CC0]
					object obj6 = 0;
					// not recovered: Method not found @1E8AC94
					OpenIdRequestManager result = default;
					return result;
				}
				return (OpenIdRequestManager)(object)new NullReferenceException();
			}
			object obj7 = obj;
			// not recovered: Unmanaged memory load: [v70 @ X8_v5+98]
			return (OpenIdRequestManager)0;
		}
	}

	[Token(Token = "0x17000033")]
	public static bool Initialized
	{
		[Token(Token = "0x6000572")]
		[Address(RVA = "0x1C547E8", Offset = "0x1C507E8", Length = "0x1C")]
		get
		{
			OpenIdRequestManager instance = Instance;
			if ((object)instance != null)
			{
				return instance.m_bInitialized;
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	[Token(Token = "0x6000573")]
	[Address(RVA = "0x1C54804", Offset = "0x1C50804", Length = "0x54")]
	private static void InitOnPlayMode()
	{
		// not recovered: Unmanaged memory load: [3CE4CB8]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v35 @ X8_v3+98]
		object obj3 = 0;
		obj3 = 0;
		object obj4 = obj;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x6000574")]
	[Address(RVA = "0x1C54858", Offset = "0x1C50858", Length = "0xF0")]
	protected virtual void Awake()
	{
		// not recovered: Unmanaged memory load: [3CE4CB8]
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

	[Token(Token = "0x6000575")]
	[Address(RVA = "0x1C54948", Offset = "0x1C50948", Length = "0xB4")]
	protected virtual void OnEnable()
	{
		// not recovered: Unmanaged memory load: [3CE4CB8]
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

	[Token(Token = "0x6000576")]
	[Address(RVA = "0x1C549FC", Offset = "0x1C509FC", Length = "0x54")]
	protected virtual void OnDestroy()
	{
		// not recovered: Unmanaged memory load: [3CE4CB8]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v35 @ X8_v3+98]
		object obj3 = 0;
		obj3 = 0;
		object obj4 = obj;
		// not recovered: Method not found @1833880
	}

	[Token(Token = "0x6000577")]
	[Address(RVA = "0x1C45C5C", Offset = "0x1C41C5C", Length = "0x8")]
	public void StartConnectLoginWithOpenID(string username, string password, EOSManager.OnConnectLoginCallback onLoginCallback)
	{
		StartConnectLoginWithOpenID(username, password, onLoginCallback, 0);
	}

	[Token(Token = "0x6000578")]
	[Address(RVA = "0x1C54A50", Offset = "0x1C50A50", Length = "0x124")]
	private void StartConnectLoginWithOpenID(string username, string password, EOSManager.OnConnectLoginCallback onLoginCallback, int retryAttemptNumber = 0)
	{
		// not recovered: Unmanaged memory load: [3CE5418]
		object obj = 0;
		object obj2 = new object();
		// not recovered: Unmanaged memory load: [3CDA538]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CE5420]
		object obj4 = 0;
		object obj5 = obj2 + 16;
		obj5 = onLoginCallback;
		// not recovered: Method not found @1833880
		object obj6 = obj2 + 32;
		obj6 = this;
		// not recovered: Method not found @1833880
		object obj7 = obj2 + 40;
		obj7 = password;
		// not recovered: Method not found @1833880
		OpenIdRequestManager instance = Instance;
		Action<System.__Canon, System.__Canon> callback = new Action<System.__Canon, System.__Canon>(obj2, (IntPtr)obj4);
		instance.RequestToken(username, (string)obj7, (Action<string, string>)callback);
	}

	[Token(Token = "0x6000579")]
	[Address(RVA = "0x1C54B7C", Offset = "0x1C50B7C", Length = "0x224")]
	public unsafe void RequestToken(string username, string password, Action<string, string> callback)
	{
		// not recovered: Unmanaged memory load: [3CE5428]
		object obj = 0;
		object obj2 = new object();
		if (obj2 != null)
		{
			object obj3 = obj2 + 16;
			obj3 = username;
			// not recovered: Method not found @1833880
			object obj4 = obj2 + 24;
			obj4 = this;
			// not recovered: Method not found @1833880
			object obj5 = obj2 + 32;
			obj5 = callback;
			// not recovered: Method not found @1833880
			if (cachedTokens != null)
			{
				// not recovered: Unmanaged memory load: [3CE5438]
				object obj6 = 0;
				if (((Dictionary<System.__Canon, System.__Canon>)(object)cachedTokens).ContainsKey((System.__Canon)obj3))
				{
					object obj7 = obj5;
					if (obj5 == null)
					{
						return;
					}
					if (cachedTokens == null)
					{
						goto IL_0225;
					}
					System.__Canon _Canon = ((Dictionary<System.__Canon, System.__Canon>)(object)cachedTokens)[(System.__Canon)obj3];
					// not recovered: Indirect jump: [v90 @ X20_v7+18] (should have been resolved before IL gen)
				}
				// not recovered: Unmanaged memory load: [3CE5450]
				object obj8 = 0;
				// not recovered: Unknown call target operand: "SzArrayNew"
				// not recovered: Method not found @1833880
				object obj10 = default;
				object obj9 = (nint)(&obj10) | (nint)8;
				// not recovered: Method not found @1833880
				TokenRequest tokenRequest = default;
				if (tokenRequest != (TokenRequest)(object)0)
				{
					object obj11 = tokenRequest + 32;
					obj11 = obj3;
					// not recovered: Method not found @1833880
					// not recovered: Method not found @1833880
					// not recovered: Unmanaged memory load: [3CE5430]
					object obj12 = 0;
					object obj13 = default;
					Action<TokenResponse?> action = new Action<TokenResponse?>(obj2, (IntPtr)obj13);
					// not recovered: Unmanaged memory load: [3CE5448]
					obj13 = 0;
					IEnumerator tokens = ((OpenIdRequestManager)(object)action).GetTokens(tokenRequest, action);
					Coroutine coroutine = StartCoroutine(tokens);
					return;
				}
			}
		}
		goto IL_0225;
		IL_0225:
		NullReferenceException ex = new NullReferenceException();
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x600057A")]
	[Address(RVA = "0x1C54E30", Offset = "0x1C50E30", Length = "0x5A0")]
	public unsafe void RequestTokens(Dictionary<string, string> credentials, Action<Dictionary<string, string>> callback)
	{
		// not recovered: Unmanaged memory load: [3CE5460]
		object obj = 0;
		object obj2 = new object();
		bool flag = obj2 == null;
		Dictionary<System.__Canon, System.__Canon>.KeyCollection.Enumerator enumerator = (Dictionary<System.__Canon, System.__Canon>.KeyCollection.Enumerator)0;
		Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
		Dictionary<string, string> dictionary = null;
		System.__Canon _Canon2 = default;
		System.__Canon _Canon = _Canon2;
		Dictionary<System.__Canon, System.__Canon>.KeyCollection.Enumerator enumerator3 = (Dictionary<System.__Canon, System.__Canon>.KeyCollection.Enumerator)0;
		Dictionary<System.__Canon, System.__Canon>.KeyCollection.Enumerator enumerator4 = (Dictionary<System.__Canon, System.__Canon>.KeyCollection.Enumerator)0;
		TokenRequest tokenRequest = (TokenRequest)0;
		Dictionary<string, string> dictionary2 = credentials;
		object obj3 = obj2;
		Dictionary<System.__Canon, System.__Canon>.KeyCollection.Enumerator enumerator6 = default;
		object obj9 = default;
		NullReferenceException ex = default;
		NullReferenceException ex2;
		Action<Dictionary<string, string>> action = default;
		if (!flag)
		{
			object obj4 = obj2 + 16;
			obj4 = credentials;
			// not recovered: Method not found @1833880
			object obj5 = obj2 + 24;
			obj5 = this;
			// not recovered: Method not found @1833880
			dictionary2 = (Dictionary<string, string>)(obj2 + 32);
			dictionary2 = (Dictionary<string, string>)(object)action;
			// not recovered: Method not found @1833880
			bool flag2 = obj4 == null;
			enumerator = (Dictionary<System.__Canon, System.__Canon>.KeyCollection.Enumerator)0;
			enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
			dictionary = null;
			_Canon = _Canon2;
			enumerator3 = (Dictionary<System.__Canon, System.__Canon>.KeyCollection.Enumerator)0;
			enumerator4 = (Dictionary<System.__Canon, System.__Canon>.KeyCollection.Enumerator)0;
			tokenRequest = (TokenRequest)action;
			obj3 = obj2;
			if (!flag2)
			{
				// not recovered: Unmanaged memory load: [3CE3FF8]
				object obj6 = 0;
				tokenRequest = (TokenRequest)obj6;
				Dictionary<System.__Canon, System.__Canon>.KeyCollection keys = ((Dictionary<System.__Canon, System.__Canon>)obj4).Keys;
				bool flag3 = keys == null;
				enumerator = (Dictionary<System.__Canon, System.__Canon>.KeyCollection.Enumerator)0;
				enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
				dictionary = null;
				_Canon = _Canon2;
				enumerator3 = (Dictionary<System.__Canon, System.__Canon>.KeyCollection.Enumerator)0;
				enumerator4 = (Dictionary<System.__Canon, System.__Canon>.KeyCollection.Enumerator)0;
				obj3 = obj2;
				if (!flag3)
				{
					// not recovered: Unmanaged memory load: [3CE5438]
					object obj7 = 0;
					Dictionary<System.__Canon, System.__Canon>.KeyCollection.Enumerator enumerator5 = keys.GetEnumerator();
					object obj8 = 1;
					while (enumerator3.MoveNext())
					{
						if (cachedTokens != null)
						{
							action = (Action<Dictionary<string, string>>)obj7;
							bool flag4 = ((Dictionary<System.__Canon, System.__Canon>)(object)cachedTokens).ContainsKey(_Canon2);
							obj8 = flag4 & obj8;
							continue;
						}
						goto IL_08df;
					}
					// not recovered: Method not found @27B03C4
					enumerator = (Dictionary<System.__Canon, System.__Canon>.KeyCollection.Enumerator)0;
					enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
					dictionary = null;
					_Canon = null;
					enumerator3 = enumerator6;
					obj9 = 0;
					enumerator4 = enumerator6;
					ex = (NullReferenceException)(&enumerator3);
					tokenRequest = (TokenRequest)0;
					ex2 = (NullReferenceException)(&enumerator3);
					obj3 = obj2;
					goto IL_0988;
				}
			}
		}
		goto IL_097a;
		IL_08df:
		NullReferenceException ex3 = new NullReferenceException();
		_Canon = null;
		enumerator3 = enumerator6;
		obj9 = 0;
		enumerator4 = enumerator6;
		ex = (NullReferenceException)(&enumerator3);
		System.__Canon _Canon3 = null;
		obj3 = obj2;
		NullReferenceException ex4 = new NullReferenceException();
		NullReferenceException ex5 = new NullReferenceException();
		enumerator = (Dictionary<System.__Canon, System.__Canon>.KeyCollection.Enumerator)0;
		enumerator2 = (Dictionary<System.__Canon, System.__Canon>.Enumerator)0;
		dictionary = null;
		IndexOutOfRangeException ex6 = new IndexOutOfRangeException();
		tokenRequest = (TokenRequest)_Canon3;
		NullReferenceException ex7 = new NullReferenceException();
		goto IL_097a;
		IL_097a:
		ex2 = new NullReferenceException();
		goto IL_0988;
		IL_0988:
		OutOfMemoryException ex9 = default;
		object obj11 = default;
		object obj13;
		while (true)
		{
			// not recovered: Method not found @186C100
			object obj10;
			OutOfMemoryException ex8;
			if (tokenRequest == (TokenRequest)(object)2)
			{
				// not recovered: Method not found @3AE3D70
				// not recovered: Method not found @3AE3D80
				_Canon = (System.__Canon)1;
				obj10 = obj9;
			}
			else
			{
				bool flag5 = tokenRequest != (TokenRequest)(object)1;
				ex8 = ex9;
				if (flag5)
				{
					goto IL_0bb9;
				}
				// not recovered: Method not found @3AE3D70
				obj10 = obj11;
				// not recovered: Method not found @3AE3D80
				obj9 = obj11;
			}
			// not recovered: Method not found @27AFA94
			bool flag6 = obj10 == null;
			object obj12 = !flag6;
			if (obj12 == null)
			{
				tokenRequest = (TokenRequest)0;
				ex2 = ex;
				obj13 = 0;
				bool flag7 = _Canon == null;
				object obj14 = !flag7;
				if (obj14 == null)
				{
					break;
				}
				continue;
			}
			OutOfMemoryException ex10 = new OutOfMemoryException();
			tokenRequest = (TokenRequest)0;
			ex8 = ex10;
			goto IL_0bb9;
			IL_0bb9:
			// not recovered: Method not found @15D4A28
			// not recovered: Method not found @1924FDC
			// not recovered: Method not found @15D4904
			return;
		}
		if ((nint)obj13 != 12)
		{
			bool flag8 = obj13 == null;
			object obj15 = !flag8;
			if (obj15 != null)
			{
				return;
			}
		}
		// not recovered: Unmanaged memory load: [3CE5430]
		object obj16 = 0;
		object obj17 = default;
		Action<TokenResponse?> action2 = new Action<TokenResponse?>(obj3, (IntPtr)obj17);
		// not recovered: Unmanaged memory load: [3CE5478]
		obj17 = 0;
		IEnumerator tokens = ((OpenIdRequestManager)(object)action2).GetTokens((TokenRequest)dictionary2, action2);
		bool flag9 = (object)this == null;
		nint num = unchecked((nint)null);
		action = (Action<Dictionary<string, string>>)(object)action2;
		tokenRequest = (TokenRequest)dictionary2;
		if (!flag9)
		{
			Coroutine coroutine = StartCoroutine(tokens);
			return;
		}
		goto IL_097a;
	}

	[IteratorStateMachine(typeof(_003CGetTokens_003Ed__20))]
	[Token(Token = "0x600057B")]
	[Address(RVA = "0x1C54DA8", Offset = "0x1C50DA8", Length = "0x88")]
	private IEnumerator GetTokens(TokenRequest request, Action<TokenResponse?> callback)
	{
		// not recovered: Unmanaged memory load: [3CE5458]
		object obj = 0;
		object obj2 = new object();
		_ = 0;
		object obj3 = obj2 + 32;
		obj3 = request;
		// not recovered: Method not found @1833880
		object obj4 = obj2 + 40;
		obj4 = callback;
		// not recovered: Method not found @1833880
		return (IEnumerator)obj2;
	}

	[Token(Token = "0x600057C")]
	[Address(RVA = "0x1C55400", Offset = "0x1C51400", Length = "0x88")]
	public OpenIdRequestManager()
	{
		// not recovered: Unmanaged memory load: [3CE5470]
		object obj = 0;
		Dictionary<System.__Canon, System.__Canon> dictionary = new Dictionary<System.__Canon, System.__Canon>();
		object obj2 = this + 40;
		obj2 = dictionary;
		// not recovered: Method not found @1833880
		base._002Ector();
	}
}
