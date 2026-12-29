using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Epic.OnlineServices;
using Epic.OnlineServices.Achievements;
using Epic.OnlineServices.Auth;
using Epic.OnlineServices.Connect;
using Epic.OnlineServices.Ecom;
using Epic.OnlineServices.Friends;
using Epic.OnlineServices.IntegratedPlatform;
using Epic.OnlineServices.Leaderboards;
using Epic.OnlineServices.Lobby;
using Epic.OnlineServices.Logging;
using Epic.OnlineServices.Metrics;
using Epic.OnlineServices.Mods;
using Epic.OnlineServices.P2P;
using Epic.OnlineServices.Platform;
using Epic.OnlineServices.PlayerDataStorage;
using Epic.OnlineServices.Presence;
using Epic.OnlineServices.RTC;
using Epic.OnlineServices.Sessions;
using Epic.OnlineServices.Stats;
using Epic.OnlineServices.TitleStorage;
using Epic.OnlineServices.UI;
using Epic.OnlineServices.UserInfo;
using PlayEveryWare.EpicOnlineServices.Utility;
using Unity.IL2CPP.Metadata;
using UnityEngine;

namespace PlayEveryWare.EpicOnlineServices;

[Token(Token = "0x2000047")]
public class EOSManager : MonoBehaviour, IEOSCoroutineOwner
{
	[Token(Token = "0x2000048")]
	public delegate void OnAuthLoginCallback(Epic.OnlineServices.Auth.LoginCallbackInfo loginCallbackInfo);

	[Token(Token = "0x2000049")]
	public delegate void OnAuthLogoutCallback(Epic.OnlineServices.Auth.LogoutCallbackInfo data);

	[Token(Token = "0x200004A")]
	public delegate void OnConnectLoginCallback(Epic.OnlineServices.Connect.LoginCallbackInfo loginCallbackInfo);

	[Token(Token = "0x200004B")]
	public delegate void OnConnectLogoutCallback(Epic.OnlineServices.Connect.LogoutCallbackInfo logoutCallbackInfo);

	[Token(Token = "0x200004C")]
	public delegate void OnOverlayOccludedChangedDelegate(bool isOccluded);

	[Token(Token = "0x200004D")]
	public delegate void OnCreateConnectUserCallback(CreateUserCallbackInfo createUserCallbackInfo);

	[Token(Token = "0x200004E")]
	public delegate void OnConnectLinkExternalAccountCallback(Epic.OnlineServices.Connect.LinkAccountCallbackInfo linkAccountCallbackInfo);

	[Token(Token = "0x200004F")]
	public delegate void OnAuthLinkExternalAccountCallback(Epic.OnlineServices.Auth.LinkAccountCallbackInfo linkAccountCallbackInfo);

	[Token(Token = "0x2000050")]
	private enum EOSState
	{
		[Token(Token = "0x40000DC")]
		NotStarted,
		[Token(Token = "0x40000DD")]
		Starting,
		[Token(Token = "0x40000DE")]
		Running,
		[Token(Token = "0x40000DF")]
		Suspending,
		[Token(Token = "0x40000E0")]
		Suspended,
		[Token(Token = "0x40000E1")]
		ShuttingDown,
		[Token(Token = "0x40000E2")]
		Shutdown
	}

	[Token(Token = "0x2000051")]
	public class EOSSingleton
	{
		[Token(Token = "0x2000052")]
		public struct EpicLauncherArgs
		{
			[Token(Token = "0x40000F0")]
			[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
			public string authLogin;

			[Token(Token = "0x40000F1")]
			[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
			public string authPassword;

			[Token(Token = "0x40000F2")]
			[Cpp2ILInjected.FieldOffset(Offset = "0x10")]
			public string authType;

			[Token(Token = "0x40000F3")]
			[Cpp2ILInjected.FieldOffset(Offset = "0x18")]
			public string epicApp;

			[Token(Token = "0x40000F4")]
			[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
			public string epicEnv;

			[Token(Token = "0x40000F5")]
			[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
			public string epicUsername;

			[Token(Token = "0x40000F6")]
			[Cpp2ILInjected.FieldOffset(Offset = "0x30")]
			public string epicUserID;

			[Token(Token = "0x40000F7")]
			[Cpp2ILInjected.FieldOffset(Offset = "0x38")]
			public string epicLocale;

			[Token(Token = "0x40000F8")]
			[Cpp2ILInjected.FieldOffset(Offset = "0x40")]
			public string epicSandboxID;

			[Token(Token = "0x40000F9")]
			[Cpp2ILInjected.FieldOffset(Offset = "0x48")]
			public string epicDeploymentID;
		}

		[StructLayout((LayoutKind)3)]
		[CompilerGenerated]
		[Token(Token = "0x200005F")]
		private struct _003CStartConnectLoginWithEpicAccount_003Ed__55 : IAsyncStateMachine
		{
			[Token(Token = "0x4000114")]
			[Cpp2ILInjected.FieldOffset(Offset = "0x0")]
			public int _003C_003E1__state;

			[Token(Token = "0x4000115")]
			[Cpp2ILInjected.FieldOffset(Offset = "0x8")]
			public AsyncVoidMethodBuilder _003C_003Et__builder;

			[Token(Token = "0x4000116")]
			[Cpp2ILInjected.FieldOffset(Offset = "0x28")]
			public EOSSingleton _003C_003E4__this;

			[Token(Token = "0x4000117")]
			[Cpp2ILInjected.FieldOffset(Offset = "0x30")]
			public EpicAccountId epicAccountId;

			[Token(Token = "0x4000118")]
			[Cpp2ILInjected.FieldOffset(Offset = "0x38")]
			public OnConnectLoginCallback onConnectLoginCallback;

			[Token(Token = "0x4000119")]
			[Cpp2ILInjected.FieldOffset(Offset = "0x40")]
			private Epic.OnlineServices.Connect.LoginOptions _003CconnectLoginOptions_003E5__2;

			[Token(Token = "0x400011A")]
			[Cpp2ILInjected.FieldOffset(Offset = "0x70")]
			private TaskAwaiter<UserLoginInfo> _003C_003Eu__1;

			[Token(Token = "0x60001DA")]
			[Address(RVA = "0x1BE690C", Offset = "0x1BE290C", Length = "0x4F4")]
			private unsafe void MoveNext()
			{
				TaskAwaiter<UserLoginInfo> taskAwaiter;
				nint num = default;
				Epic.OnlineServices.Connect.LoginOptions loginOptions2;
				object obj13;
				object obj12;
				object obj14;
				object obj15;
				if (_003C_003E1__state != 0)
				{
					if (_003C_003E4__this == null)
					{
						NullReferenceException ex = new NullReferenceException();
					}
					else
					{
						// not recovered: Unmanaged memory load: [3CD8890]
						object obj = 0;
						object obj2 = obj;
						// not recovered: Unmanaged memory load: [v159 @ X0_v38+98]
						object obj3 = 0;
						// not recovered: Unmanaged memory load: [v143 @ X8_v25+38]
						if ((nint)0 != 0)
						{
							// not recovered: Unmanaged memory load: [v143 @ X8_v25+38]
							AuthInterface authInterface = ((PlatformInterface)0).GetAuthInterface();
							num = (nint)epicAccountId;
							// not recovered: Method not found @1833880
							if ((object)authInterface == null)
							{
								goto IL_03ea;
							}
							Epic.OnlineServices.Auth.CopyIdTokenOptions options = default;
							Result result = authInterface.CopyIdToken(ref options, out var outIdToken);
							bool flag = result == Result.Success;
							object obj4 = !flag;
							if (obj4 == null && (Epic.OnlineServices.Auth.IdToken)outIdToken != (Epic.OnlineServices.Auth.IdToken)(object)0)
							{
								Epic.OnlineServices.Auth.IdToken value = outIdToken.Value;
								// not recovered: Method not found @1833880
								Epic.OnlineServices.Connect.Credentials value2 = default;
								Epic.OnlineServices.Connect.Credentials? credentials = value2;
								Epic.OnlineServices.Connect.LoginOptions loginOptions = default;
								object obj5 = (nint)(&loginOptions) | (nint)8;
								// not recovered: Method not found @1833880
								_ = 0;
								_003CconnectLoginOptions_003E5__2 = loginOptions;
								_ = 0;
								object obj6 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 72));
								// not recovered: Method not found @1833880
								// not recovered: Unmanaged memory load: [3CD8778]
								object obj7 = 0;
								object obj8 = obj7;
								// not recovered: Unmanaged memory load: [v279 @ X0_v65+98]
								object obj9 = 0;
								// not recovered: Unmanaged memory load: [v587 @ X8_v42+28]
								object obj10 = 0;
								// not recovered: Unmanaged memory load: [v587 @ X8_v42+28]
								if ((nint)0 != 0)
								{
									// not recovered: Unmanaged memory load: [v118 @ X8_v43+28]
									num = 0;
									// not recovered: Indirect call: [v118 @ X8_v43+18] (should have been resolved before IL gen)
									object obj11 = default;
									bool flag2 = obj11 == null;
									obj12 = 0;
									obj13 = 0;
									loginOptions2 = loginOptions;
									obj14 = 0;
									obj15 = 16;
									if (flag2)
									{
										goto IL_040f;
									}
									// not recovered: Method not found @23A211C
									// not recovered: Method not found @2380FC0
									object obj17 = default;
									object obj16 = obj17 & 1;
									bool flag3 = obj16 == null;
									object obj18 = !flag3;
									TaskAwaiter<UserLoginInfo> awaiter = default;
									taskAwaiter = awaiter;
									obj12 = 0;
									obj13 = 0;
									if (obj18 == null)
									{
										_003C_003E1__state = 0;
										object obj19 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 112));
										obj19 = awaiter;
										// not recovered: Method not found @1833880
										AsyncVoidMethodBuilder asyncVoidMethodBuilder = (AsyncVoidMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
										((AsyncVoidMethodBuilder*)asyncVoidMethodBuilder)->AwaitUnsafeOnCompleted(ref awaiter, ref this);
										return;
									}
									goto IL_0605;
								}
								goto IL_02fe;
							}
							// not recovered: Unmanaged memory load: [3CD87B0]
							object obj20 = 0;
							// not recovered: Method not found @1833988
							// not recovered: Unmanaged memory load: [3CE1960]
							object format = 0;
							// not recovered: Unmanaged memory load: [3CE1938]
							object arg = 0;
							// not recovered: Unmanaged memory load: [3CE1958]
							object arg2 = 0;
							object arg3 = default;
							string message = string.Format((string)format, arg, arg2, arg3);
							Debug.LogError(message);
							OnConnectLoginCallback onConnectLoginCallback = this.onConnectLoginCallback;
							if (this.onConnectLoginCallback != null)
							{
								// not recovered: Indirect call: v367.invoke_impl (System.IntPtr) (should have been resolved before IL gen)
							}
							goto IL_0644;
						}
					}
					NullReferenceException ex2 = new NullReferenceException();
					goto IL_03ea;
				}
				_003C_003Eu__1 = (TaskAwaiter<UserLoginInfo>)0;
				_003C_003E1__state = -1;
				taskAwaiter = _003C_003Eu__1;
				goto IL_0605;
				IL_040f:
				NullReferenceException ex3 = new NullReferenceException();
				bool flag4 = num != 1;
				NullReferenceException ex4 = ex3;
				if (!flag4)
				{
					// not recovered: Method not found @3AE3D70
					// not recovered: Unmanaged memory load: [3CD4FE8]
					object obj21 = 0;
					object obj23 = default;
					object obj22 = obj23;
					// not recovered: Method not found @1834088
					object obj25 = default;
					object obj24 = obj25 & 1;
					if (obj24 != null)
					{
						object obj26 = 0;
						object obj28 = default;
						object obj27 = (object)(&obj28);
						object obj29 = 0;
						// not recovered: Method not found @3AE3D80
						AsyncVoidMethodBuilder asyncVoidMethodBuilder2 = (AsyncVoidMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
						_003C_003E1__state = -2;
						_003CconnectLoginOptions_003E5__2 = (Epic.OnlineServices.Connect.LoginOptions)0;
						_ = 0;
						_ = 0;
						// not recovered: Unmanaged memory load: [v460 @ X20_v8+v451 @ X21_v4*8]
						((AsyncVoidMethodBuilder*)asyncVoidMethodBuilder2)->SetException((Exception)0);
						return;
					}
					// not recovered: Method not found @3AE3E10
					object obj30 = obj23;
					num = 61776440;
					// not recovered: Method not found @3AE3E20
					// not recovered: Method not found @3AE3D80
					obj15 = 0;
					NullReferenceException ex5 = default;
					ex4 = ex5;
				}
				// not recovered: Method not found @1924FDC
				// not recovered: Method not found @15D4904
				return;
				IL_03ea:
				NullReferenceException ex6 = new NullReferenceException();
				loginOptions2 = (Epic.OnlineServices.Connect.LoginOptions)0;
				goto IL_0401;
				IL_0644:
				AsyncVoidMethodBuilder asyncVoidMethodBuilder3 = (AsyncVoidMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
				_003C_003E1__state = -2;
				_003CconnectLoginOptions_003E5__2 = (Epic.OnlineServices.Connect.LoginOptions)0;
				_ = 0;
				_ = 0;
				((AsyncVoidMethodBuilder*)asyncVoidMethodBuilder3)->SetResult();
				return;
				IL_02fe:
				Epic.OnlineServices.Connect.LoginOptions loginOptions3 = default;
				_003C_003E4__this.StartConnectLoginWithOptions((Epic.OnlineServices.Connect.LoginOptions)(&loginOptions3), this.onConnectLoginCallback);
				goto IL_0644;
				IL_0605:
				UserLoginInfo result2 = taskAwaiter.GetResult();
				UserLoginInfo? userLoginInfo = result2;
				_ = 0;
				object obj31 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 96));
				// not recovered: Method not found @1833880
				loginOptions2 = _003CconnectLoginOptions_003E5__2;
				// not recovered: Unmanaged memory load: [this @ X0 (PlayEveryWare.EpicOnlineServices.EOSManager+EOSSingleton+<StartConnectLoginWithEpicAccount>d__55)+50]
				obj13 = 0;
				// not recovered: Unmanaged memory load: [this @ X0 (PlayEveryWare.EpicOnlineServices.EOSManager+EOSSingleton+<StartConnectLoginWithEpicAccount>d__55)+60]
				obj12 = 0;
				bool flag5 = _003C_003E4__this == null;
				obj14 = 0;
				obj15 = 0;
				num = unchecked((nint)null);
				if (!flag5)
				{
					goto IL_02fe;
				}
				goto IL_0401;
				IL_0401:
				NullReferenceException ex7 = new NullReferenceException();
				goto IL_040f;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			[Token(Token = "0x60001DB")]
			[Address(RVA = "0x1BE6E00", Offset = "0x1BE2E00", Length = "0xC")]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				AsyncVoidMethodBuilder asyncVoidMethodBuilder = (AsyncVoidMethodBuilder)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 8));
				((AsyncVoidMethodBuilder*)asyncVoidMethodBuilder)->SetStateMachine(stateMachine);
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[Token(Token = "0x40000E3")]
		private const float NetworkStatusUpdateIntervalSecs = 0.5f;

		[Token(Token = "0x40000E4")]
		private static float s_nextNetworkStatusUpdateTime;

		[Token(Token = "0x40000E5")]
		private static EpicAccountId s_localUserId;

		[Token(Token = "0x40000E6")]
		private static ProductUserId s_localProductUserId;

		[Token(Token = "0x40000E7")]
		private static NotifyEventHandle s_notifyLoginStatusChangedCallbackHandle;

		[Token(Token = "0x40000E8")]
		private static NotifyEventHandle s_notifyConnectLoginStatusChangedCallbackHandle;

		[Token(Token = "0x40000E9")]
		private static NotifyEventHandle s_notifyConnectAuthExpirationCallbackHandle;

		[Token(Token = "0x40000EA")]
		private static bool hasSetLoggingCallback;

		[Token(Token = "0x40000EB")]
		private static bool s_hasInitializedPlatform;

		[Token(Token = "0x40000EC")]
		private static readonly bool s_eosUnloadSDKOnShutdown;

		[Token(Token = "0x40000ED")]
		private static PlatformInterface s_eosPlatformInterface;

		[Token(Token = "0x40000EE")]
		public const string EOSBinaryName = "EOSSDK";

		[Token(Token = "0x40000EF")]
		private static Dictionary<string, DLLHandle> LoadedDLLs;

		[Token(Token = "0x6000152")]
		[Address(RVA = "0x1BDFAE0", Offset = "0x1BDBAE0", Length = "0x68")]
		protected void SetLocalUserId(EpicAccountId localUserId)
		{
			// not recovered: Unmanaged memory load: [3CD8890]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v43 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v43 @ X0_v3+98]
			object obj4 = (nint)0 + (nint)8;
			// not recovered: Method not found @1833880
		}

		[Token(Token = "0x6000153")]
		[Address(RVA = "0x1BDFB48", Offset = "0x1BDBB48", Length = "0x58")]
		public EpicAccountId GetLocalUserId()
		{
			// not recovered: Unmanaged memory load: [3CD8890]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v40 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v42 @ X8_v4+8]
			return (EpicAccountId)0;
		}

		[Token(Token = "0x6000154")]
		[Address(RVA = "0x1BDFBA0", Offset = "0x1BDBBA0", Length = "0x80")]
		private string PUIDToString(ProductUserId puid)
		{
			bool flag = puid != null;
			bool flag2 = !flag;
			string text = null;
			if (!flag2)
			{
				if ((object)puid == null)
				{
					return (string)(object)new NullReferenceException();
				}
				nint num = (nint)puid;
				// not recovered: Indirect call: [v52 @ X8_v8 (Il2CppClass<Epic.OnlineServices.ProductUserId>)+160] (should have been resolved before IL gen)
			}
			// not recovered: Unmanaged memory load: [3CE1618]
			object obj = 0;
			if (text == null)
			{
				text = (string)obj;
			}
			return text;
		}

		[Token(Token = "0x6000155")]
		[Address(RVA = "0x1BDFC20", Offset = "0x1BDBC20", Length = "0x68")]
		protected void SetLocalProductUserId(ProductUserId localProductUserId)
		{
			// not recovered: Unmanaged memory load: [3CD8890]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v43 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v43 @ X0_v3+98]
			object obj4 = (nint)0 + (nint)16;
			// not recovered: Method not found @1833880
		}

		[Token(Token = "0x6000156")]
		[Address(RVA = "0x1BDFC88", Offset = "0x1BDBC88", Length = "0x58")]
		public ProductUserId GetProductUserId()
		{
			// not recovered: Unmanaged memory load: [3CD8890]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v40 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v42 @ X8_v4+10]
			return (ProductUserId)0;
		}

		[Token(Token = "0x6000157")]
		[Address(RVA = "0x1BDFCE0", Offset = "0x1BDBCE0", Length = "0x9C")]
		public unsafe string GetProductId()
		{
			// not recovered: Unmanaged memory load: [3CE12C0]
			object obj = 0;
			// not recovered: Method not found @1E47F74
			object obj2 = default;
			if (obj2 != null)
			{
				Guid guid = (Guid)(obj2 + 64);
				// not recovered: Unmanaged memory load: [3CD75F8]
				object obj3 = 0;
				string text = ((Guid*)guid)->ToString((string)obj3);
				if (text != null)
				{
					return text.ToLowerInvariant();
				}
			}
			return (string)(object)new NullReferenceException();
		}

		[Token(Token = "0x6000158")]
		[Address(RVA = "0x1BDFD7C", Offset = "0x1BDBD7C", Length = "0x5C")]
		public string GetSandboxId()
		{
			PlatformConfig platformConfig = PlatformManager.GetPlatformConfig();
			if ((object)platformConfig != null)
			{
				return (string)platformConfig.deployment;
			}
			return (string)(object)new NullReferenceException();
		}

		[Token(Token = "0x6000159")]
		[Address(RVA = "0x1BE005C", Offset = "0x1BDC05C", Length = "0x84")]
		public unsafe string GetDeploymentID()
		{
			PlatformConfig platformConfig = PlatformManager.GetPlatformConfig();
			if ((object)platformConfig != null)
			{
				Guid guid = (Guid)(platformConfig + 80);
				// not recovered: Unmanaged memory load: [3CD75F8]
				object obj = 0;
				string text = ((Guid*)guid)->ToString((string)obj);
				if (text != null)
				{
					return text.ToLowerInvariant();
				}
			}
			return (string)(object)new NullReferenceException();
		}

		[Token(Token = "0x600015A")]
		[Address(RVA = "0x1BE00E0", Offset = "0x1BDC0E0", Length = "0x60")]
		public bool IsEncryptionKeyValid()
		{
			PlatformConfig platformConfig = PlatformManager.GetPlatformConfig();
			if ((object)platformConfig != null && platformConfig.clientCredentials != null)
			{
				return platformConfig.clientCredentials.IsEncryptionKeyValid();
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}

		[Token(Token = "0x600015B")]
		[Address(RVA = "0x1BE0198", Offset = "0x1BDC198", Length = "0x60")]
		private bool HasShutdown()
		{
			// not recovered: Unmanaged memory load: [3CD8778]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v40 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v42 @ X8_v4+68]
			object obj4 = -6;
			return obj4 == null;
		}

		[Token(Token = "0x600015C")]
		[Address(RVA = "0x1BE01F8", Offset = "0x1BDC1F8", Length = "0x60")]
		public bool HasLoggedInWithConnect()
		{
			// not recovered: Unmanaged memory load: [3CD8890]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v40 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v42 @ X8_v4+10]
			return (Handle)0 != null;
		}

		[Token(Token = "0x600015D")]
		[Address(RVA = "0x1BE0258", Offset = "0x1BDC258", Length = "0xA8")]
		public bool ShouldOverlayReceiveInput()
		{
			// not recovered: Unmanaged memory load: [3CD8778]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v43 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v45 @ X8_v4+48]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v45 @ X8_v4+4A]
				if ((nint)0 != 0)
				{
					return true;
				}
			}
			PlatformConfig platformConfig = PlatformManager.GetPlatformConfig();
			if ((object)platformConfig != null)
			{
				bool flag = !platformConfig.alwaysSendInputToOverlay;
				return !flag;
			}
			NullReferenceException ex = new NullReferenceException();
			return (byte)(int)ex != 0;
		}

		[Token(Token = "0x600015E")]
		[Address(RVA = "0x1BE0300", Offset = "0x1BDC300", Length = "0x70")]
		public bool IsOverlayOpenWithExclusiveInput()
		{
			// not recovered: Unmanaged memory load: [3CD8778]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v40 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v42 @ X8_v4+48]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v42 @ X8_v4+4A]
				bool flag = (nint)0 == 0;
				return !flag;
			}
			return false;
		}

		[Conditional("ENABLE_DEBUG_EOSMANAGER")]
		[Token(Token = "0x600015F")]
		[Address(RVA = "0x1BE0370", Offset = "0x1BDC370", Length = "0xC4")]
		internal static void Log(string toPrint, LogType type = LogType.Log)
		{
			// not recovered: Unmanaged memory load: [3CD4F50]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v42 @ X21_v2+38]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v42 @ X21_v2+38]
			bool flag = (nint)0 == 0;
			object obj4 = !flag;
			if (obj4 == null)
			{
				throw new ArgumentNullException();
			}
			object obj5 = obj3;
			// not recovered: Unmanaged memory load: [v60 @ X0_v4+98]
			object args = 0;
			Debug.LogFormat(type, LogOption.None, null, toPrint, (object[])args);
		}

		[Token(Token = "0x6000160")]
		[Address(RVA = "0x1BD4AA4", Offset = "0x1BD0AA4", Length = "0xF4")]
		public void AddConnectLoginListener(IEOSOnConnectLogin connectLogin)
		{
			nint num = (nint)connectLogin;
			// not recovered: Unmanaged memory load: [3CE0F88]
			object obj = 0;
			// not recovered: Unmanaged memory load: [3CD8780]
			object obj2 = 0;
			// not recovered: Unmanaged memory load: [v44 @ X8_v3 (Il2CppClass<PlayEveryWare.EpicOnlineServices.IEOSOnConnectLogin>)+126]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v44 @ X8_v3 (Il2CppClass<PlayEveryWare.EpicOnlineServices.IEOSOnConnectLogin>)+126]
			if ((nint)0 == 0)
			{
				goto IL_00b9;
			}
			// not recovered: Unmanaged memory load: [v44 @ X8_v3 (Il2CppClass<PlayEveryWare.EpicOnlineServices.IEOSOnConnectLogin>)+90]
			object obj4 = (nint)0 + (nint)8;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v106 @ X10_v7-8]
				if (0 == (nint)obj)
				{
					break;
				}
				obj3--;
				obj4 += 16;
				if ((nint)obj3 != 1)
				{
					continue;
				}
				goto IL_00b9;
			}
			object obj5 = num + obj4;
			object obj6 = obj5 + 304;
			goto IL_0116;
			IL_00b9:
			// not recovered: Method not found @186D9C8
			goto IL_0116;
			IL_0116:
			// not recovered: Unmanaged memory load: [v167 @ X0_v3+8]
			OnConnectLoginCallback value = new OnConnectLoginCallback(connectLogin, (IntPtr)0);
			OnConnectLogin += value;
		}

		[Token(Token = "0x6000161")]
		[Address(RVA = "0x1BD48BC", Offset = "0x1BD08BC", Length = "0xF4")]
		public void AddAuthLoginListener(IEOSOnAuthLogin authLogin)
		{
			nint num = (nint)authLogin;
			// not recovered: Unmanaged memory load: [3CE0F68]
			object obj = 0;
			// not recovered: Unmanaged memory load: [3CE0F70]
			object obj2 = 0;
			// not recovered: Unmanaged memory load: [v44 @ X8_v3 (Il2CppClass<PlayEveryWare.EpicOnlineServices.IEOSOnAuthLogin>)+126]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v44 @ X8_v3 (Il2CppClass<PlayEveryWare.EpicOnlineServices.IEOSOnAuthLogin>)+126]
			if ((nint)0 == 0)
			{
				goto IL_00b9;
			}
			// not recovered: Unmanaged memory load: [v44 @ X8_v3 (Il2CppClass<PlayEveryWare.EpicOnlineServices.IEOSOnAuthLogin>)+90]
			object obj4 = (nint)0 + (nint)8;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v106 @ X10_v7-8]
				if (0 == (nint)obj)
				{
					break;
				}
				obj3--;
				obj4 += 16;
				if ((nint)obj3 != 1)
				{
					continue;
				}
				goto IL_00b9;
			}
			object obj5 = num + obj4;
			object obj6 = obj5 + 304;
			goto IL_0116;
			IL_00b9:
			// not recovered: Method not found @186D9C8
			goto IL_0116;
			IL_0116:
			// not recovered: Unmanaged memory load: [v167 @ X0_v3+8]
			OnAuthLoginCallback value = new OnAuthLoginCallback(authLogin, (IntPtr)0);
			OnAuthLogin += value;
		}

		[Token(Token = "0x6000162")]
		[Address(RVA = "0x1BD4B98", Offset = "0x1BD0B98", Length = "0xF4")]
		public void AddConnectLogoutListener(IEOSOnConnectLogout connectLogout)
		{
			nint num = (nint)connectLogout;
			// not recovered: Unmanaged memory load: [3CE0F90]
			object obj = 0;
			// not recovered: Unmanaged memory load: [3CE0F98]
			object obj2 = 0;
			// not recovered: Unmanaged memory load: [v44 @ X8_v3 (Il2CppClass<PlayEveryWare.EpicOnlineServices.IEOSOnConnectLogout>)+126]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v44 @ X8_v3 (Il2CppClass<PlayEveryWare.EpicOnlineServices.IEOSOnConnectLogout>)+126]
			if ((nint)0 == 0)
			{
				goto IL_00b9;
			}
			// not recovered: Unmanaged memory load: [v44 @ X8_v3 (Il2CppClass<PlayEveryWare.EpicOnlineServices.IEOSOnConnectLogout>)+90]
			object obj4 = (nint)0 + (nint)8;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v106 @ X10_v7-8]
				if (0 == (nint)obj)
				{
					break;
				}
				obj3--;
				obj4 += 16;
				if ((nint)obj3 != 1)
				{
					continue;
				}
				goto IL_00b9;
			}
			object obj5 = num + obj4;
			object obj6 = obj5 + 304;
			goto IL_0116;
			IL_00b9:
			// not recovered: Method not found @186D9C8
			goto IL_0116;
			IL_0116:
			// not recovered: Unmanaged memory load: [v167 @ X0_v3+8]
			OnConnectLogoutCallback value = new OnConnectLogoutCallback(connectLogout, (IntPtr)0);
			OnConnectLogout += value;
		}

		[Token(Token = "0x6000163")]
		[Address(RVA = "0x1BD49B0", Offset = "0x1BD09B0", Length = "0xF4")]
		public void AddAuthLogoutListener(IEOSOnAuthLogout authLogout)
		{
			nint num = (nint)authLogout;
			// not recovered: Unmanaged memory load: [3CE0F78]
			object obj = 0;
			// not recovered: Unmanaged memory load: [3CE0F80]
			object obj2 = 0;
			// not recovered: Unmanaged memory load: [v44 @ X8_v3 (Il2CppClass<PlayEveryWare.EpicOnlineServices.IEOSOnAuthLogout>)+126]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v44 @ X8_v3 (Il2CppClass<PlayEveryWare.EpicOnlineServices.IEOSOnAuthLogout>)+126]
			if ((nint)0 == 0)
			{
				goto IL_00b9;
			}
			// not recovered: Unmanaged memory load: [v44 @ X8_v3 (Il2CppClass<PlayEveryWare.EpicOnlineServices.IEOSOnAuthLogout>)+90]
			object obj4 = (nint)0 + (nint)8;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v106 @ X10_v7-8]
				if (0 == (nint)obj)
				{
					break;
				}
				obj3--;
				obj4 += 16;
				if ((nint)obj3 != 1)
				{
					continue;
				}
				goto IL_00b9;
			}
			object obj5 = num + obj4;
			object obj6 = obj5 + 304;
			goto IL_0116;
			IL_00b9:
			// not recovered: Method not found @186D9C8
			goto IL_0116;
			IL_0116:
			// not recovered: Unmanaged memory load: [v167 @ X0_v3+8]
			OnAuthLogoutCallback value = new OnAuthLogoutCallback(authLogout, (IntPtr)0);
			OnAuthLogout += value;
		}

		[Token(Token = "0x6000164")]
		[Address(RVA = "0x1BE0434", Offset = "0x1BDC434", Length = "0xDC")]
		public void AddApplicationCloseListener(Action listener)
		{
			// not recovered: Unmanaged memory load: [3CD8778]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v46 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v48 @ X8_v4+40]
			List<System.__Canon> list = (List<System.__Canon>)0;
			// not recovered: Unmanaged memory load: [v48 @ X8_v4+40]
			if ((nint)0 != 0)
			{
				System.__Canon[] items = list._items;
				int version = list._version + 1;
				list._version = version;
				if (list._items != null)
				{
					bool flag = list._size < items.Length;
					object obj4 = !flag;
					if (obj4 == null)
					{
						int size = list._size + 1;
						list._size = size;
						bool flag2 = list._size < items.Length;
						object obj5 = !flag2;
						if (obj5 == null)
						{
							object obj6 = list._items + list._size;
							object obj7 = obj6 + 32;
							obj7 = listener;
							// not recovered: Method not found @1833880
							return;
						}
						goto IL_013f;
					}
					// not recovered: Unmanaged memory load: [v48 @ X8_v4+40]
					((List<System.__Canon>)0).AddWithResize((System.__Canon)(object)listener);
					return;
				}
			}
			NullReferenceException ex = new NullReferenceException();
			goto IL_013f;
			IL_013f:
			throw new IndexOutOfRangeException();
		}

		[Token(Token = "0x6000165")]
		[Address(RVA = "0x1BD506C", Offset = "0x1BD106C", Length = "0xF4")]
		public void RemoveConnectLoginListener(IEOSOnConnectLogin connectLogin)
		{
			nint num = (nint)connectLogin;
			// not recovered: Unmanaged memory load: [3CE0F88]
			object obj = 0;
			// not recovered: Unmanaged memory load: [3CD8780]
			object obj2 = 0;
			// not recovered: Unmanaged memory load: [v44 @ X8_v3 (Il2CppClass<PlayEveryWare.EpicOnlineServices.IEOSOnConnectLogin>)+126]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v44 @ X8_v3 (Il2CppClass<PlayEveryWare.EpicOnlineServices.IEOSOnConnectLogin>)+126]
			if ((nint)0 == 0)
			{
				goto IL_00b9;
			}
			// not recovered: Unmanaged memory load: [v44 @ X8_v3 (Il2CppClass<PlayEveryWare.EpicOnlineServices.IEOSOnConnectLogin>)+90]
			object obj4 = (nint)0 + (nint)8;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v106 @ X10_v7-8]
				if (0 == (nint)obj)
				{
					break;
				}
				obj3--;
				obj4 += 16;
				if ((nint)obj3 != 1)
				{
					continue;
				}
				goto IL_00b9;
			}
			object obj5 = num + obj4;
			object obj6 = obj5 + 304;
			goto IL_0116;
			IL_00b9:
			// not recovered: Method not found @186D9C8
			goto IL_0116;
			IL_0116:
			// not recovered: Unmanaged memory load: [v167 @ X0_v3+8]
			OnConnectLoginCallback value = new OnConnectLoginCallback(connectLogin, (IntPtr)0);
			OnConnectLogin -= value;
		}

		[Token(Token = "0x6000166")]
		[Address(RVA = "0x1BD4E84", Offset = "0x1BD0E84", Length = "0xF4")]
		public void RemoveAuthLoginListener(IEOSOnAuthLogin authLogin)
		{
			nint num = (nint)authLogin;
			// not recovered: Unmanaged memory load: [3CE0F68]
			object obj = 0;
			// not recovered: Unmanaged memory load: [3CE0F70]
			object obj2 = 0;
			// not recovered: Unmanaged memory load: [v44 @ X8_v3 (Il2CppClass<PlayEveryWare.EpicOnlineServices.IEOSOnAuthLogin>)+126]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v44 @ X8_v3 (Il2CppClass<PlayEveryWare.EpicOnlineServices.IEOSOnAuthLogin>)+126]
			if ((nint)0 == 0)
			{
				goto IL_00b9;
			}
			// not recovered: Unmanaged memory load: [v44 @ X8_v3 (Il2CppClass<PlayEveryWare.EpicOnlineServices.IEOSOnAuthLogin>)+90]
			object obj4 = (nint)0 + (nint)8;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v106 @ X10_v7-8]
				if (0 == (nint)obj)
				{
					break;
				}
				obj3--;
				obj4 += 16;
				if ((nint)obj3 != 1)
				{
					continue;
				}
				goto IL_00b9;
			}
			object obj5 = num + obj4;
			object obj6 = obj5 + 304;
			goto IL_0116;
			IL_00b9:
			// not recovered: Method not found @186D9C8
			goto IL_0116;
			IL_0116:
			// not recovered: Unmanaged memory load: [v167 @ X0_v3+8]
			OnAuthLoginCallback value = new OnAuthLoginCallback(authLogin, (IntPtr)0);
			OnAuthLogin -= value;
		}

		[Token(Token = "0x6000167")]
		[Address(RVA = "0x1BD5160", Offset = "0x1BD1160", Length = "0xF4")]
		public void RemoveConnectLogoutListener(IEOSOnConnectLogout connectLogout)
		{
			nint num = (nint)connectLogout;
			// not recovered: Unmanaged memory load: [3CE0F90]
			object obj = 0;
			// not recovered: Unmanaged memory load: [3CE0F98]
			object obj2 = 0;
			// not recovered: Unmanaged memory load: [v44 @ X8_v3 (Il2CppClass<PlayEveryWare.EpicOnlineServices.IEOSOnConnectLogout>)+126]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v44 @ X8_v3 (Il2CppClass<PlayEveryWare.EpicOnlineServices.IEOSOnConnectLogout>)+126]
			if ((nint)0 == 0)
			{
				goto IL_00b9;
			}
			// not recovered: Unmanaged memory load: [v44 @ X8_v3 (Il2CppClass<PlayEveryWare.EpicOnlineServices.IEOSOnConnectLogout>)+90]
			object obj4 = (nint)0 + (nint)8;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v106 @ X10_v7-8]
				if (0 == (nint)obj)
				{
					break;
				}
				obj3--;
				obj4 += 16;
				if ((nint)obj3 != 1)
				{
					continue;
				}
				goto IL_00b9;
			}
			object obj5 = num + obj4;
			object obj6 = obj5 + 304;
			goto IL_0116;
			IL_00b9:
			// not recovered: Method not found @186D9C8
			goto IL_0116;
			IL_0116:
			// not recovered: Unmanaged memory load: [v167 @ X0_v3+8]
			OnConnectLogoutCallback value = new OnConnectLogoutCallback(connectLogout, (IntPtr)0);
			OnConnectLogout -= value;
		}

		[Token(Token = "0x6000168")]
		[Address(RVA = "0x1BD4F78", Offset = "0x1BD0F78", Length = "0xF4")]
		public void RemoveAuthLogoutListener(IEOSOnAuthLogout authLogout)
		{
			nint num = (nint)authLogout;
			// not recovered: Unmanaged memory load: [3CE0F78]
			object obj = 0;
			// not recovered: Unmanaged memory load: [3CE0F80]
			object obj2 = 0;
			// not recovered: Unmanaged memory load: [v44 @ X8_v3 (Il2CppClass<PlayEveryWare.EpicOnlineServices.IEOSOnAuthLogout>)+126]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v44 @ X8_v3 (Il2CppClass<PlayEveryWare.EpicOnlineServices.IEOSOnAuthLogout>)+126]
			if ((nint)0 == 0)
			{
				goto IL_00b9;
			}
			// not recovered: Unmanaged memory load: [v44 @ X8_v3 (Il2CppClass<PlayEveryWare.EpicOnlineServices.IEOSOnAuthLogout>)+90]
			object obj4 = (nint)0 + (nint)8;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v106 @ X10_v7-8]
				if (0 == (nint)obj)
				{
					break;
				}
				obj3--;
				obj4 += 16;
				if ((nint)obj3 != 1)
				{
					continue;
				}
				goto IL_00b9;
			}
			object obj5 = num + obj4;
			object obj6 = obj5 + 304;
			goto IL_0116;
			IL_00b9:
			// not recovered: Method not found @186D9C8
			goto IL_0116;
			IL_0116:
			// not recovered: Unmanaged memory load: [v167 @ X0_v3+8]
			OnAuthLogoutCallback value = new OnAuthLogoutCallback(authLogout, (IntPtr)0);
			OnAuthLogout -= value;
		}

		[Token(Token = "0x6000169")]
		[Address(RVA = "0x207FFB0", Offset = "0x207BFB0", Length = "0x448")]
		public T GetOrCreateManager<T>() where T : new()
		{
			Type typeFromHandle = Type.GetTypeFromHandle((RuntimeTypeHandle)0);
			// not recovered: Unmanaged memory load: [3CD8778]
			nint num = 0;
			object obj = num;
			// not recovered: Unmanaged memory load: [v72 @ X8_v4+98]
			object obj2 = 0;
			// not recovered: Unmanaged memory load: [v74 @ X8_v5+38]
			System.__Canon _Canon2;
			System.__Canon _Canon3;
			object obj12 = default;
			object obj10;
			nint num2;
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v74 @ X8_v5+38]
				bool flag = ((Dictionary<System.__Canon, System.__Canon>)0).ContainsKey((System.__Canon)(object)typeFromHandle);
				bool flag2 = !flag;
				Type key = typeFromHandle;
				if (!flag2)
				{
					object obj3 = num;
					// not recovered: Unmanaged memory load: [v113 @ X8_v38+98]
					object obj4 = 0;
					// not recovered: Unmanaged memory load: [v102 @ X8_v39+38]
					if ((nint)0 != 0)
					{
						// not recovered: Unmanaged memory load: [3CE69D8]
						object obj5 = 0;
						// not recovered: Unmanaged memory load: [v102 @ X8_v39+38]
						System.__Canon _Canon = ((Dictionary<System.__Canon, System.__Canon>)0)[(System.__Canon)(object)typeFromHandle];
						if (_Canon != null)
						{
							// not recovered: Method not found @1833984
							IntPtr intPtr = default;
							bool flag3 = intPtr == (IntPtr)0;
							object obj6 = !flag3;
							_Canon2 = (System.__Canon)(nint)intPtr;
							if (obj6 == null)
							{
								key = (Type)(object)_Canon;
								num = 0;
								throw new InvalidCastException();
							}
						}
						else
						{
							_Canon2 = null;
						}
						goto IL_05d0;
					}
				}
				else
				{
					_Canon3 = Activator.CreateInstance<System.__Canon>();
					object obj7 = num;
					// not recovered: Unmanaged memory load: [v191 @ X8_v12+98]
					object obj8 = 0;
					// not recovered: Unmanaged memory load: [v192 @ X8_v13+38]
					if ((nint)0 != 0)
					{
						// not recovered: Unmanaged memory load: [3CE69C8]
						object obj9 = 0;
						obj10 = obj9;
						// not recovered: Unmanaged memory load: [v192 @ X8_v13+38]
						((Dictionary<System.__Canon, System.__Canon>)0).Add((System.__Canon)(object)key, _Canon3);
						// not recovered: Unmanaged memory load: [3CE0F88]
						object obj11 = 0;
						// not recovered: Method not found @1833984
						bool flag4 = obj12 == null;
						num2 = (nint)_Canon3;
						if (flag4)
						{
							goto IL_02da;
						}
						nint num3 = (nint)obj12;
						// not recovered: Unmanaged memory load: [v270 @ X8_v33 (Il2CppClass<System.Object>)+126]
						object obj13 = 0;
						// not recovered: Unmanaged memory load: [v270 @ X8_v33 (Il2CppClass<System.Object>)+126]
						if ((nint)0 == 0)
						{
							goto IL_02a1;
						}
						// not recovered: Unmanaged memory load: [v270 @ X8_v33 (Il2CppClass<System.Object>)+90]
						object obj14 = (nint)0 + (nint)8;
						while (true)
						{
							// not recovered: Unmanaged memory load: [v362 @ X10_v27-8]
							if (0 == (nint)obj11)
							{
								break;
							}
							obj13--;
							obj14 += 16;
							if ((nint)obj13 != 1)
							{
								continue;
							}
							goto IL_02a1;
						}
						object obj15 = num3 + obj14;
						object obj16 = obj15 + 304;
						goto IL_0641;
					}
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (T)ex;
			IL_07a0:
			// not recovered: Unmanaged memory load: [3CE0F80]
			object obj17 = 0;
			// not recovered: Unmanaged memory load: [v645 @ X0_v28+8]
			object obj18 = default;
			OnAuthLogoutCallback value = new OnAuthLogoutCallback(obj18, (IntPtr)0);
			OnAuthLogout += value;
			_Canon2 = _Canon3;
			goto IL_05d0;
			IL_06b6:
			// not recovered: Unmanaged memory load: [3CE0F70]
			object obj19 = 0;
			// not recovered: Unmanaged memory load: [v520 @ X0_v42+8]
			object obj20 = default;
			OnAuthLoginCallback value2 = new OnAuthLoginCallback(obj20, (IntPtr)0);
			OnAuthLogin += value2;
			obj10 = 0;
			// not recovered: Unmanaged memory load: [v520 @ X0_v42+8]
			num2 = 0;
			goto IL_03d4;
			IL_03a5:
			// not recovered: Method not found @186D9C8
			goto IL_06b6;
			IL_04ce:
			// not recovered: Unmanaged memory load: [3CE0F78]
			object obj21 = 0;
			// not recovered: Method not found @1833984
			bool flag5 = obj18 == null;
			_Canon2 = _Canon3;
			if (flag5)
			{
				goto IL_05d0;
			}
			nint num4 = (nint)obj18;
			// not recovered: Unmanaged memory load: [v576 @ X8_v18 (Il2CppClass<System.Object>)+126]
			object obj22 = 0;
			// not recovered: Unmanaged memory load: [v576 @ X8_v18 (Il2CppClass<System.Object>)+126]
			if ((nint)0 == 0)
			{
				goto IL_05a1;
			}
			// not recovered: Unmanaged memory load: [v576 @ X8_v18 (Il2CppClass<System.Object>)+90]
			object obj23 = (nint)0 + (nint)8;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v629 @ X10_v9-8]
				if (0 == (nint)obj21)
				{
					break;
				}
				obj22--;
				obj23 += 16;
				if ((nint)obj22 != 1)
				{
					continue;
				}
				goto IL_05a1;
			}
			object obj24 = num4 + obj23;
			object obj25 = obj24 + 304;
			goto IL_07a0;
			IL_05a1:
			// not recovered: Method not found @186D9C8
			goto IL_07a0;
			IL_05d0:
			return (T)_Canon2;
			IL_049f:
			// not recovered: Method not found @186D9C8
			goto IL_072b;
			IL_03d4:
			// not recovered: Unmanaged memory load: [3CE0F90]
			object obj26 = 0;
			// not recovered: Method not found @1833984
			object obj27 = default;
			if (obj27 == null)
			{
				goto IL_04ce;
			}
			nint num5 = (nint)obj27;
			// not recovered: Unmanaged memory load: [v485 @ X8_v23 (Il2CppClass<System.Object>)+126]
			object obj28 = 0;
			// not recovered: Unmanaged memory load: [v485 @ X8_v23 (Il2CppClass<System.Object>)+126]
			if ((nint)0 == 0)
			{
				goto IL_049f;
			}
			// not recovered: Unmanaged memory load: [v485 @ X8_v23 (Il2CppClass<System.Object>)+90]
			object obj29 = (nint)0 + (nint)8;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v565 @ X10_v15-8]
				if (0 == (nint)obj26)
				{
					break;
				}
				obj28--;
				obj29 += 16;
				if ((nint)obj28 != 1)
				{
					continue;
				}
				goto IL_049f;
			}
			object obj30 = num5 + obj29;
			object obj31 = obj30 + 304;
			goto IL_072b;
			IL_02a1:
			// not recovered: Method not found @186D9C8
			goto IL_0641;
			IL_0641:
			// not recovered: Unmanaged memory load: [3CD8780]
			object obj32 = 0;
			// not recovered: Unmanaged memory load: [v428 @ X0_v49+8]
			OnConnectLoginCallback value3 = new OnConnectLoginCallback(obj12, (IntPtr)0);
			OnConnectLogin += value3;
			obj10 = 0;
			// not recovered: Unmanaged memory load: [v428 @ X0_v49+8]
			num2 = 0;
			goto IL_02da;
			IL_02da:
			// not recovered: Unmanaged memory load: [3CE0F68]
			object obj33 = 0;
			// not recovered: Method not found @1833984
			if (obj20 == null)
			{
				goto IL_03d4;
			}
			nint num6 = (nint)obj20;
			// not recovered: Unmanaged memory load: [v373 @ X8_v28 (Il2CppClass<System.Object>)+126]
			object obj34 = 0;
			// not recovered: Unmanaged memory load: [v373 @ X8_v28 (Il2CppClass<System.Object>)+126]
			if ((nint)0 == 0)
			{
				goto IL_03a5;
			}
			// not recovered: Unmanaged memory load: [v373 @ X8_v28 (Il2CppClass<System.Object>)+90]
			object obj35 = (nint)0 + (nint)8;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v474 @ X10_v21-8]
				if (0 == (nint)obj33)
				{
					break;
				}
				obj34--;
				obj35 += 16;
				if ((nint)obj34 != 1)
				{
					continue;
				}
				goto IL_03a5;
			}
			object obj36 = num6 + obj35;
			object obj37 = obj36 + 304;
			goto IL_06b6;
			IL_072b:
			// not recovered: Unmanaged memory load: [3CE0F98]
			object obj38 = 0;
			// not recovered: Unmanaged memory load: [v584 @ X0_v35+8]
			OnConnectLogoutCallback value4 = new OnConnectLogoutCallback(obj27, (IntPtr)0);
			OnConnectLogout += value4;
			obj10 = 0;
			// not recovered: Unmanaged memory load: [v584 @ X0_v35+8]
			num2 = 0;
			goto IL_04ce;
		}

		[Token(Token = "0x600016A")]
		[Address(RVA = "0x2080974", Offset = "0x207C974", Length = "0x274")]
		public void RemoveManager<T>()
		{
			Type typeFromHandle = Type.GetTypeFromHandle((RuntimeTypeHandle)0);
			// not recovered: Unmanaged memory load: [3CD8778]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v77 @ X8_v4+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v79 @ X8_v5+38]
			if (!((Dictionary<System.__Canon, System.__Canon>)0).ContainsKey((System.__Canon)(object)typeFromHandle))
			{
				return;
			}
			object obj4 = obj;
			// not recovered: Unmanaged memory load: [v118 @ X8_v10+98]
			object obj5 = 0;
			// not recovered: Unmanaged memory load: [3CE69D8]
			object obj6 = 0;
			object obj7 = obj6;
			// not recovered: Unmanaged memory load: [v107 @ X8_v11+38]
			System.__Canon _Canon = ((Dictionary<System.__Canon, System.__Canon>)0)[(System.__Canon)(object)typeFromHandle];
			if (_Canon != null)
			{
				// not recovered: Method not found @1833984
				object obj8 = default;
				bool flag = obj8 == null;
				object obj9 = !flag;
				object obj10 = obj8;
				if (obj9 == null)
				{
					throw new InvalidCastException();
				}
			}
			else
			{
				object obj10 = 0;
			}
			// not recovered: Unmanaged memory load: [3CE0F88]
			object obj11 = 0;
			// not recovered: Method not found @1833984
			object obj12 = default;
			if (obj12 != null)
			{
				// not recovered: Method not found @1833984
				IEOSOnConnectLogin connectLogin = default;
				RemoveConnectLoginListener(connectLogin);
				obj7 = 0;
			}
			// not recovered: Unmanaged memory load: [3CE0F68]
			object obj13 = 0;
			// not recovered: Method not found @1833984
			object obj14 = default;
			if (obj14 != null)
			{
				// not recovered: Method not found @1833984
				IEOSOnAuthLogin authLogin = default;
				RemoveAuthLoginListener(authLogin);
				obj7 = 0;
			}
			// not recovered: Unmanaged memory load: [3CE0F90]
			object obj15 = 0;
			// not recovered: Method not found @1833984
			object obj16 = default;
			if (obj16 != null)
			{
				// not recovered: Method not found @1833984
				IEOSOnConnectLogout connectLogout = default;
				RemoveConnectLogoutListener(connectLogout);
				obj7 = 0;
			}
			// not recovered: Unmanaged memory load: [3CE0F78]
			object obj17 = 0;
			// not recovered: Method not found @1833984
			object obj18 = default;
			if (obj18 != null)
			{
				// not recovered: Method not found @1833984
				IEOSOnAuthLogout authLogout = default;
				RemoveAuthLogoutListener(authLogout);
			}
			object obj19 = obj;
			// not recovered: Unmanaged memory load: [v241 @ X8_v15+98]
			object obj20 = 0;
			// not recovered: Unmanaged memory load: [v108 @ X8_v16+38]
			bool flag2 = ((Dictionary<System.__Canon, System.__Canon>)0).Remove((System.__Canon)(object)typeFromHandle);
		}

		[Token(Token = "0x600016B")]
		[Address(RVA = "0x1BE0510", Offset = "0x1BDC510", Length = "0x60")]
		private unsafe Result InitializePlatformInterface()
		{
			EOSInitializeOptions eOSInitializeOptions = ConfigurationUtility.GetEOSInitializeOptions();
			((EOSSingleton)(object)eOSInitializeOptions).RegisterForPlatformNotifications();
			if (eOSInitializeOptions != null)
			{
				return PlatformInterface.Initialize(ref *(AndroidInitializeOptions*)(eOSInitializeOptions + 16));
			}
			NullReferenceException ex = new NullReferenceException();
			return (Result)ex;
		}

		[Token(Token = "0x600016C")]
		[Address(RVA = "0x1BE08E0", Offset = "0x1BDC8E0", Length = "0x7C")]
		private unsafe PlatformInterface CreatePlatformInterface()
		{
			EOSCreateOptions eOSCreateOptions = ConfigurationUtility.GetEOSCreateOptions();
			if (eOSCreateOptions != null)
			{
				PlatformInterface result = PlatformInterface.Create(ref *(Epic.OnlineServices.Platform.Options*)(eOSCreateOptions + 16));
				// not recovered: Unmanaged memory load: [v31 @ X0_v2 (PlayEveryWare.EpicOnlineServices.EOSCreateOptions)+98]
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [v31 @ X0_v2 (PlayEveryWare.EpicOnlineServices.EOSCreateOptions)+98]
					((IntegratedPlatformOptionsContainer)0).Release();
					return result;
				}
			}
			return (PlatformInterface)(object)new NullReferenceException();
		}

		[Token(Token = "0x600016D")]
		[Address(RVA = "0x1BE0E80", Offset = "0x1BDCE80", Length = "0xD8")]
		private void InitializeNetworkChecks(IEOSCoroutineOwner coroutineOwner)
		{
			object obj11 = default;
			while (true)
			{
				// not recovered: Unmanaged memory load: [3CE0EF0]
				object obj = 0;
				object obj2 = obj;
				// not recovered: Unmanaged memory load: [v46 @ X8_v7+98]
				object obj3 = 0;
				object obj4 = obj3;
				object obj5 = obj4;
				// not recovered: Unmanaged memory load: [3CE14F8]
				object obj6 = 0;
				// not recovered: Unmanaged memory load: [v51 @ X8_v9+126]
				object obj7 = 0;
				// not recovered: Unmanaged memory load: [v51 @ X8_v9+126]
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [v51 @ X8_v9+90]
					object obj8 = (nint)0 + (nint)8;
					while (true)
					{
						// not recovered: Unmanaged memory load: [v107 @ X10_v7-8]
						if (0 == (nint)obj6)
						{
							break;
						}
						obj7--;
						obj8 += 16;
						if ((nint)obj7 != 1)
						{
							continue;
						}
						goto IL_00a9;
					}
					object obj9 = obj8 + 6;
					object obj10 = obj5 + obj9;
					obj11 = obj10 + 304;
					goto IL_010f;
				}
				goto IL_00a9;
				IL_010f:
				object obj12 = obj11;
				// not recovered: Unmanaged memory load: [v166 @ X0_v4+8]
				object obj13 = 0;
				// not recovered: Indirect jump: v120 @ X3_v1 (should have been resolved before IL gen)
				continue;
				IL_00a9:
				// not recovered: Method not found @186D9C8
				goto IL_010f;
			}
		}

		[Token(Token = "0x600016E")]
		[Address(RVA = "0x1BE0F58", Offset = "0x1BDCF58", Length = "0x270")]
		private void InitializeOverlay(IEOSCoroutineOwner coroutineOwner)
		{
			PlatformConfig platformConfig = PlatformManager.GetPlatformConfig();
			EOSSingleton instance = Instance;
			// not recovered: Unmanaged memory load: [3CD8890]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v203 @ X0_v12+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v132 @ X8_v10+38]
			UIInterface uIInterface = ((PlatformInterface)0).GetUIInterface();
			SetToggleFriendsButtonOptions options = default;
			Result result = uIInterface.SetToggleFriendsButton(ref options);
			// not recovered: Unmanaged memory load: [3CE0EF0]
			object obj4 = 0;
			object obj5 = obj4;
			// not recovered: Unmanaged memory load: [v217 @ X8_v15+98]
			object obj6 = 0;
			object obj7 = obj6;
			object obj8 = obj7;
			// not recovered: Unmanaged memory load: [3CE14F8]
			object obj9 = 0;
			// not recovered: Unmanaged memory load: [v219 @ X8_v17+126]
			object obj10 = 0;
			// not recovered: Unmanaged memory load: [3CE15C8]
			object obj11 = 0;
			// not recovered: Unmanaged memory load: [v219 @ X8_v17+126]
			if ((nint)0 == 0)
			{
				goto IL_0112;
			}
			// not recovered: Unmanaged memory load: [v219 @ X8_v17+90]
			object obj12 = (nint)0 + (nint)8;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v264 @ X10_v8-8]
				if (0 == (nint)obj9)
				{
					break;
				}
				obj10--;
				obj12 += 16;
				if ((nint)obj10 != 1)
				{
					continue;
				}
				goto IL_0112;
			}
			object obj13 = obj12 + 5;
			object obj14 = obj8 + obj13;
			object obj15 = obj14 + 304;
			goto IL_0262;
			IL_0112:
			// not recovered: Method not found @186D9C8
			goto IL_0262;
			IL_0262:
			// not recovered: Indirect call: [v282 @ X0_v17] (should have been resolved before IL gen)
			EOSSingleton eOSSingleton = default;
			UIInterface eOSUIInterface = eOSSingleton.GetEOSUIInterface();
			object obj16 = obj11;
			// not recovered: Unmanaged memory load: [v297 @ X8_v21+98]
			object obj17 = 0;
			// not recovered: Unmanaged memory load: [v299 @ X8_v22+8]
			OnDisplaySettingsUpdatedCallback notificationFn = (OnDisplaySettingsUpdatedCallback)0;
			// not recovered: Unmanaged memory load: [v299 @ X8_v22+8]
			bool flag = (nint)0 == 0;
			object obj18 = !flag;
			if (obj18 == null)
			{
				// not recovered: Unmanaged memory load: [3CE1650]
				object obj19 = 0;
				object obj20 = default;
				OnDisplaySettingsUpdatedCallback onDisplaySettingsUpdatedCallback = new OnDisplaySettingsUpdatedCallback(obj17, (IntPtr)obj20);
				// not recovered: Unmanaged memory load: [3CE1658]
				obj20 = 0;
				object obj21 = obj11;
				// not recovered: Unmanaged memory load: [v319 @ X8_v26+98]
				object obj22 = 0;
				// not recovered: Unmanaged memory load: [v319 @ X8_v26+98]
				object obj23 = (nint)0 + (nint)8;
				// not recovered: Method not found @1833880
				notificationFn = onDisplaySettingsUpdatedCallback;
			}
			AddNotifyDisplaySettingsUpdatedOptions options2 = default;
			ulong num = eOSUIInterface.AddNotifyDisplaySettingsUpdated(ref options2, null, notificationFn);
		}

		[Token(Token = "0x600016F")]
		[Address(RVA = "0x1BE1228", Offset = "0x1BDD228", Length = "0x6E8")]
		private unsafe void ApplyCommandLineArguments()
		{
			EpicLauncherArgs commandLineArgsFromEpicLauncher = GetCommandLineArgsFromEpicLauncher();
			string text = default;
			string text2 = default;
			if (string.IsNullOrEmpty(text))
			{
				bool flag = string.IsNullOrEmpty(text2);
				bool flag2 = !flag;
				object obj = !flag2;
				if (obj != null)
				{
					return;
				}
			}
			// not recovered: Unmanaged memory load: [3CE12C0]
			object obj2 = 0;
			// not recovered: Method not found @1E47F74
			bool flag3 = string.IsNullOrEmpty(text);
			string text4;
			List<System.__Canon>.Enumerator enumerator;
			object obj5;
			List<System.__Canon>.Enumerator enumerator2;
			StringComparison stringComparison;
			bool flag6;
			bool flag7 = default;
			string text5;
			Guid guid;
			if (flag3)
			{
				bool flag4 = string.IsNullOrEmpty(text2);
				bool flag5 = !flag4;
				object obj3 = !flag5;
				if (obj3 == null)
				{
					// not recovered: Unmanaged memory load: [3CE1688]
					object obj4 = 0;
					string text3 = (string)obj4 + text2;
					guid = (Guid)0;
					text4 = null;
					enumerator = (List<System.__Canon>.Enumerator)0;
					obj5 = null;
					enumerator2 = (List<System.__Canon>.Enumerator)0;
					stringComparison = StringComparison.CurrentCulture;
					flag6 = flag7;
					text5 = text3;
					goto IL_0685;
				}
				return;
			}
			// not recovered: Unmanaged memory load: [3CE1660]
			object obj6 = 0;
			string message = (string)obj6 + text;
			Debug.Log(message);
			SandboxId sandboxId = default;
			sandboxId.Value = text;
			bool flag8 = !flag7;
			guid = (Guid)0;
			string text6 = null;
			enumerator = (List<System.__Canon>.Enumerator)0;
			object obj7 = null;
			enumerator2 = (List<System.__Canon>.Enumerator)0;
			StringComparison stringComparison2 = StringComparison.CurrentCulture;
			bool flag9 = flag7;
			string text7 = text;
			string text8 = text;
			sandboxId = (SandboxId)0;
			string text9 = default;
			object obj9 = default;
			string text10;
			bool flag15 = default;
			List<System.__Canon>.Enumerator enumerator5 = default;
			bool flag16;
			object obj10;
			object obj11;
			object obj12 = default;
			object obj13;
			string text11;
			SandboxId sandboxId2;
			NullReferenceException ex;
			if (!flag8)
			{
				// not recovered: Unmanaged memory load: [v105 @ X0_v12 (System.Boolean)+68]
				object obj8 = 0;
				// not recovered: Unmanaged memory load: [v105 @ X0_v12 (System.Boolean)+68]
				bool flag10 = (nint)0 == 0;
				guid = (Guid)0;
				text6 = null;
				enumerator = (List<System.__Canon>.Enumerator)0;
				obj7 = null;
				enumerator2 = (List<System.__Canon>.Enumerator)0;
				stringComparison2 = StringComparison.CurrentCulture;
				flag9 = flag7;
				text7 = text;
				text8 = text;
				sandboxId = (SandboxId)0;
				if (!flag10)
				{
					// not recovered: Unmanaged memory load: [v453 @ X8_v69+18]
					bool flag11 = (nint)0 == 0;
					guid = (Guid)0;
					text6 = null;
					enumerator = (List<System.__Canon>.Enumerator)0;
					obj7 = null;
					enumerator2 = (List<System.__Canon>.Enumerator)0;
					stringComparison2 = StringComparison.CurrentCulture;
					flag9 = flag7;
					text7 = text;
					text8 = text;
					sandboxId = (SandboxId)0;
					if (!flag11)
					{
						// not recovered: Unmanaged memory load: [v453 @ X8_v69+18]
						List<System.__Canon>.Enumerator enumerator3 = ((List<System.__Canon>)0).GetEnumerator();
						stringComparison2 = StringComparison.CurrentCulture;
						List<System.__Canon>.Enumerator enumerator4 = default;
						while (true)
						{
							bool flag12 = enumerator2.MoveNext();
							if (flag12)
							{
								if (text9 == null)
								{
									break;
								}
								// not recovered: Unmanaged memory load: [v641 @ stack_-D0_v5 (System.String)+20]
								bool flag13 = (string)0 == null;
								bool flag14 = !flag13;
								obj9 = text9;
								stringComparison2 = StringComparison.CurrentCulture;
								if (flag14)
								{
									continue;
								}
								// not recovered: Unmanaged memory load: [3CE1690]
								object format = 0;
								string message2 = string.Format((string)format, text9);
								Debug.Log(message2);
								obj9 = text9;
								stringComparison2 = StringComparison.CurrentCulture;
							}
							// not recovered: Method not found @277284C
							guid = (Guid)0;
							text6 = null;
							enumerator = (List<System.__Canon>.Enumerator)0;
							text10 = null;
							obj7 = text9;
							enumerator2 = enumerator4;
							flag15 = false;
							enumerator5 = enumerator4;
							flag16 = flag12;
							flag9 = flag7;
							text7 = null;
							text8 = null;
							sandboxId = (SandboxId)(&enumerator2);
							ex = (NullReferenceException)(&enumerator2);
							obj10 = 6;
							goto IL_0fa8;
						}
						NullReferenceException ex2 = new NullReferenceException();
						guid = (Guid)0;
						obj11 = obj12;
						text6 = null;
						enumerator = (List<System.__Canon>.Enumerator)0;
						obj13 = text9;
						text11 = null;
						obj7 = text9;
						enumerator2 = enumerator4;
						flag15 = false;
						enumerator5 = enumerator4;
						flag9 = flag7;
						text7 = null;
						sandboxId2 = (SandboxId)0;
						sandboxId = (SandboxId)(&enumerator2);
						goto IL_0d46;
					}
				}
			}
			goto IL_0d90;
			IL_0d90:
			ex = new NullReferenceException();
			goto IL_0d9e;
			IL_0d9e:
			// not recovered: Method not found @186C100
			OutOfMemoryException ex3;
			if ((nint)text7 == 2)
			{
				// not recovered: Method not found @3AE3D70
				// not recovered: Method not found @3AE3D80
				text9 = (string)1;
				flag16 = flag15;
			}
			else
			{
				bool flag17 = (nint)text7 != 1;
				OutOfMemoryException ex4 = default;
				ex3 = ex4;
				if (flag17)
				{
					goto IL_0f85;
				}
				// not recovered: Method not found @3AE3D70
				object obj14 = default;
				flag16 = (byte)(int)obj14 != 0;
				// not recovered: Method not found @3AE3D80
				flag15 = (byte)(int)obj14 != 0;
			}
			// not recovered: Method not found @277284C
			bool flag18 = !flag16;
			object obj15 = !flag18;
			if (obj15 == null)
			{
				text10 = text9;
				text7 = null;
				ex = (NullReferenceException)sandboxId;
				obj10 = 0;
				goto IL_0fa8;
			}
			OutOfMemoryException ex5 = new OutOfMemoryException();
			ex3 = ex5;
			text7 = null;
			goto IL_0f85;
			IL_0fa8:
			bool flag19 = text10 == null;
			object obj16 = !flag19;
			text9 = text10;
			bool flag25;
			List<System.__Canon>.Enumerator enumerator6;
			if (obj16 == null)
			{
				if ((nint)obj10 != 6)
				{
					bool flag20 = obj10 == null;
					object obj17 = !flag20;
					if (obj17 != null)
					{
						return;
					}
				}
				PlatformConfig platformConfig = PlatformManager.GetPlatformConfig();
				bool flag21 = (object)platformConfig == null;
				text9 = text10;
				if (!flag21)
				{
					object obj18 = platformConfig + 72;
					obj18 = text8;
					// not recovered: Method not found @1833880
					bool flag22 = !flag16;
					object obj19 = !flag22;
					if (obj19 == null)
					{
						// not recovered: Unmanaged memory load: [3CE10B0]
						object obj20 = 0;
						// not recovered: Method not found @1833988
						// not recovered: Unmanaged memory load: [3CE16A0]
						object format2 = 0;
						object arg = default;
						string text12 = string.Format((string)format2, arg);
						// not recovered: Unmanaged memory load: [3CE1698]
						object obj21 = 0;
						string message3 = text12 + (string)obj21;
						Debug.LogWarning(message3);
						sandboxId = (SandboxId)text8;
					}
					if (string.IsNullOrEmpty(text2))
					{
						bool flag23 = !flag3;
						object obj22 = !flag23;
						if (obj22 == null)
						{
							// not recovered: Unmanaged memory load: [3CE1670]
							object obj23 = 0;
							object message4 = obj23;
							Debug.LogWarning(message4);
						}
						return;
					}
					// not recovered: Unmanaged memory load: [3CE1688]
					object obj24 = 0;
					string text13 = (string)obj24 + text2;
					bool flag24 = !flag3;
					text4 = text6;
					text9 = text10;
					obj5 = obj7;
					stringComparison = StringComparison.CurrentCulture;
					flag6 = flag9;
					text5 = text13;
					obj11 = obj12;
					obj13 = obj9;
					flag25 = flag15;
					enumerator6 = enumerator5;
					stringComparison2 = StringComparison.CurrentCulture;
					text8 = text13;
					if (!flag24)
					{
						goto IL_0685;
					}
					goto IL_06da;
				}
				goto IL_0d90;
			}
			goto IL_0d9e;
			IL_0685:
			obj11 = obj12;
			text6 = text4;
			obj13 = obj9;
			text10 = text9;
			obj7 = obj5;
			flag25 = flag15;
			enumerator6 = enumerator5;
			stringComparison2 = stringComparison;
			flag9 = flag6;
			text8 = text5;
			goto IL_06da;
			IL_06da:
			Debug.Log(text8);
			bool flag26 = !flag9;
			obj12 = obj11;
			obj9 = obj13;
			text9 = text10;
			flag15 = flag25;
			enumerator5 = enumerator6;
			text7 = null;
			if (!flag26)
			{
				// not recovered: Unmanaged memory load: [v318 @ X21_v5 (System.Boolean)+68]
				object obj25 = 0;
				// not recovered: Unmanaged memory load: [v318 @ X21_v5 (System.Boolean)+68]
				bool flag27 = (nint)0 == 0;
				obj12 = obj11;
				obj9 = obj13;
				text9 = text10;
				flag15 = flag25;
				enumerator5 = enumerator6;
				text7 = null;
				if (!flag27)
				{
					// not recovered: Unmanaged memory load: [v529 @ X8_v36+10]
					bool flag28 = (nint)0 == 0;
					obj12 = obj11;
					obj9 = obj13;
					text9 = text10;
					flag15 = flag25;
					enumerator5 = enumerator6;
					text7 = null;
					if (!flag28)
					{
						// not recovered: Unmanaged memory load: [v529 @ X8_v36+10]
						List<System.__Canon>.Enumerator enumerator7 = ((List<System.__Canon>)0).GetEnumerator();
						// not recovered: Unmanaged memory load: [3CD75F8]
						object obj26 = 0;
						List<System.__Canon>.Enumerator enumerator8 = default;
						while (true)
						{
							bool flag29 = enumerator.MoveNext();
							if (flag29)
							{
								bool flag30 = text10 == null;
								text6 = text10;
								enumerator = enumerator8;
								text11 = null;
								flag15 = false;
								enumerator5 = enumerator8;
								flag9 = flag29;
								text7 = null;
								sandboxId2 = (SandboxId)text10;
								sandboxId = (SandboxId)(&enumerator);
								if (flag30)
								{
									break;
								}
								Guid guid2 = (Guid)(text10 + 40);
								string text14 = ((Guid*)guid2)->ToString();
								bool flag31 = text14 == null;
								text6 = text10;
								enumerator = enumerator8;
								text11 = null;
								flag15 = false;
								enumerator5 = enumerator8;
								flag9 = flag29;
								text7 = null;
								sandboxId2 = (SandboxId)text10;
								sandboxId = (SandboxId)(&enumerator);
								if (flag31)
								{
									goto IL_0d54;
								}
								bool flag32 = text14.Equals(text2, StringComparison.OrdinalIgnoreCase);
								bool flag33 = !flag32;
								object obj27 = !flag33;
								object obj28 = 0;
								if (obj27 == null)
								{
									text7 = (string)obj26;
									Guid guid3 = (Guid)(text10 + 40);
									string text15 = ((Guid*)guid3)->ToString((string)obj26);
									bool flag34 = text15 == null;
									obj11 = 0;
									text6 = text10;
									enumerator = enumerator8;
									text11 = null;
									flag15 = false;
									enumerator5 = enumerator8;
									stringComparison2 = StringComparison.CurrentCulture;
									flag9 = flag29;
									text8 = text10;
									sandboxId = (SandboxId)(&enumerator);
									if (flag34)
									{
										goto IL_0d6a;
									}
									bool flag35 = text15.Equals(text2, StringComparison.OrdinalIgnoreCase);
									bool flag36 = !flag35;
									obj28 = 0;
									obj11 = 0;
									stringComparison2 = StringComparison.OrdinalIgnoreCase;
									text8 = text10;
									if (flag36)
									{
										continue;
									}
								}
								// not recovered: Unmanaged memory load: [3CE1680]
								object format3 = 0;
								string message5 = string.Format((string)format3, text10);
								Debug.Log(message5);
								obj11 = obj28;
								stringComparison2 = StringComparison.CurrentCulture;
								text8 = text10;
							}
							flag9 = (byte)((flag29 ? 1u : 0u) ^ 1u) != 0;
							// not recovered: Method not found @277284C
							obj12 = obj11;
							text6 = text10;
							enumerator = enumerator8;
							obj9 = obj13;
							text9 = null;
							flag15 = false;
							enumerator5 = enumerator8;
							text7 = null;
							sandboxId = (SandboxId)(&enumerator);
							ex = (NullReferenceException)(&enumerator);
							goto IL_0d9e;
						}
						goto IL_0d46;
					}
				}
			}
			goto IL_0d90;
			IL_0d54:
			NullReferenceException ex6 = new NullReferenceException();
			text8 = (string)sandboxId2;
			goto IL_0d6a;
			IL_0d46:
			NullReferenceException ex7 = new NullReferenceException();
			goto IL_0d54;
			IL_0d6a:
			NullReferenceException ex8 = new NullReferenceException();
			obj12 = obj11;
			obj9 = obj13;
			text9 = text11;
			goto IL_0d90;
			IL_0f85:
			// not recovered: Method not found @15D4A5C
			// not recovered: Method not found @1924FDC
			// not recovered: Method not found @15D4904
		}

		[Token(Token = "0x6000170")]
		[Address(RVA = "0x1BDDA2C", Offset = "0x1BD9A2C", Length = "0x2E0")]
		public unsafe void Init(IEOSCoroutineOwner coroutineOwner, string configFileName = null)
		{
			// not recovered: Unmanaged memory load: [3CD8890]
			object obj = 0;
			ApplyCommandLineArguments();
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v65 @ X0_v4+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v67 @ X8_v6+38]
			EOSSingleton eOSSingleton;
			if ((Handle)0 != null)
			{
				eOSSingleton = (EOSSingleton)obj;
				// not recovered: Unmanaged memory load: [v142 @ X0_v7 (PlayEveryWare.EpicOnlineServices.EOSManager+EOSSingleton)+98]
				object obj4 = 0;
				// not recovered: Unmanaged memory load: [v87 @ X8_v25+30]
				bool flag = (nint)0 == 0;
				object obj5 = !flag;
				if (obj5 == null)
				{
					// not recovered: Unmanaged memory load: [3CE1588]
					object obj6 = 0;
					object obj7 = default;
					LogMessageFunc callback = new LogMessageFunc(null, (IntPtr)obj7);
					// not recovered: Unmanaged memory load: [3CE1580]
					obj7 = 0;
					Result result = LoggingInterface.SetCallback(callback);
					object obj8 = obj;
					// not recovered: Unmanaged memory load: [v153 @ X8_v32+98]
					object obj9 = 0;
					_ = 1;
					nint num = unchecked((nint)null);
					eOSSingleton = (EOSSingleton)result;
				}
				eOSSingleton.SetLogLevel(LogCategory.AllCategories, LogLevel.Info);
			}
			else
			{
				// not recovered: Unmanaged memory load: [3CD8778]
				object obj10 = 0;
				object obj11 = obj10;
				// not recovered: Unmanaged memory load: [v92 @ X0_v10+98]
				object obj12 = 0;
				_ = 1;
				((EOSSingleton)obj).SetLogLevel(LogCategory.AllCategories, LogLevel.Info);
				Result result2 = InitializePlatformInterface();
				bool flag2 = result2 == Result.Success;
				object obj13 = !flag2;
				LogLevel logLevel;
				Handle handle;
				if (obj13 != null)
				{
					// not recovered: Method not found @18338E0
					object obj14 = default;
					string text = ((Enum)(&obj14)).ToString();
					// not recovered: Method not found @18338E0
					string text2 = default;
					string message = text2 + text;
					// not recovered: Unmanaged memory load: [3CD4FE8]
					object obj15 = 0;
					Exception ex = new Exception(message);
					// not recovered: Method not found @18338E0
					logLevel = LogLevel.Off;
					Handle handle2 = default;
					handle = handle2;
					throw new ArgumentNullException();
				}
				object obj16 = obj;
				// not recovered: Unmanaged memory load: [3CE1588]
				object obj17 = 0;
				// not recovered: Unmanaged memory load: [v162 @ X8_v20+98]
				object obj18 = 0;
				_ = 1;
				object obj19 = default;
				LogMessageFunc callback2 = new LogMessageFunc(null, (IntPtr)obj19);
				// not recovered: Unmanaged memory load: [3CE1580]
				obj19 = 0;
				Result result3 = LoggingInterface.SetCallback(callback2);
				PlatformInterface platformInterface = ((EOSSingleton)result3).CreatePlatformInterface();
				bool flag3 = platformInterface == null;
				bool flag4 = !flag3;
				object obj20 = !flag4;
				logLevel = LogLevel.Off;
				nint num = unchecked((nint)null);
				handle = null;
				if (obj20 != null)
				{
					// not recovered: Unmanaged memory load: [3CD4FE8]
					object obj21 = 0;
					string message2 = default;
					Exception ex2 = new Exception(message2);
					// not recovered: Method not found @18338E0
					// not recovered: Method not found @18338E0
					throw new ArgumentNullException();
				}
				((EOSSingleton)flag3).SetEOSPlatformInterface(platformInterface);
				UpdateEOSApplicationStatus();
				eOSSingleton = this;
			}
			eOSSingleton.InitializeNetworkChecks(coroutineOwner);
			InitializeOverlay(coroutineOwner);
		}

		[Token(Token = "0x6000171")]
		[Address(RVA = "0x1BE0814", Offset = "0x1BDC814", Length = "0xCC")]
		public void RegisterForPlatformNotifications()
		{
			while (true)
			{
				// not recovered: Unmanaged memory load: [3CE0EF0]
				object obj = 0;
				object obj2 = obj;
				// not recovered: Unmanaged memory load: [v43 @ X8_v7+98]
				object obj3 = 0;
				object obj4 = obj3;
				if (obj3 == null)
				{
					break;
				}
				object obj5 = obj4;
				// not recovered: Unmanaged memory load: [3CE14F8]
				object obj6 = 0;
				// not recovered: Unmanaged memory load: [v48 @ X8_v9+126]
				object obj7 = 0;
				// not recovered: Unmanaged memory load: [v48 @ X8_v9+126]
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [v48 @ X8_v9+90]
					object obj8 = (nint)0 + (nint)8;
					while (true)
					{
						// not recovered: Unmanaged memory load: [v144 @ X10_v7-8]
						if (0 == (nint)obj6)
						{
							break;
						}
						obj7--;
						obj8 += 16;
						if ((nint)obj7 != 1)
						{
							continue;
						}
						goto IL_00a9;
					}
					object obj9 = obj8 + 8;
					object obj10 = obj5 + obj9;
					object obj11 = obj10 + 304;
					goto IL_0110;
				}
				goto IL_00a9;
				IL_00a9:
				// not recovered: Method not found @186D9C8
				goto IL_0110;
				IL_0110:
				// not recovered: Indirect jump: [v160 @ X0_v3] (should have been resolved before IL gen)
			}
		}

		[MonoPInvokeCallback(typeof(string))]
		[Token(Token = "0x6000172")]
		[Address(RVA = "0x1BDF9F0", Offset = "0x1BDB9F0", Length = "0xF0")]
		private static void SimplePrintStringCallback(string str)
		{
			// not recovered: Unmanaged memory load: [3CD4F58]
			object obj = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			object[] array = default;
			object obj2;
			IndexOutOfRangeException ex = default;
			object obj3;
			if (array != null)
			{
				bool flag = str == null;
				obj2 = 1;
				if (!flag)
				{
					nint num = (nint)array;
					// not recovered: Unmanaged memory load: [v53 @ X8_v8 (Il2CppClass<System.Object[]>)+40]
					obj2 = 0;
					// not recovered: Method not found @1833984
					bool flag2 = ex == null;
					// not recovered: Unmanaged memory load: [v53 @ X8_v8 (Il2CppClass<System.Object[]>)+40]
					obj3 = 0;
					if (flag2)
					{
						goto IL_0124;
					}
				}
				if (array.Length != 0)
				{
					// not recovered: Unmanaged memory load: [3CE1608]
					object format = 0;
					object obj4 = array + 32;
					obj4 = str;
					// not recovered: Method not found @1833880
					Debug.LogFormat(LogType.Log, LogOption.NoStacktrace, null, (string)format, array);
					return;
				}
			}
			else
			{
				NullReferenceException ex2 = new NullReferenceException();
				obj2 = 1;
			}
			ex = new IndexOutOfRangeException();
			obj3 = obj2;
			goto IL_0124;
			IL_0124:
			// not recovered: Method not found @1833D8C
			throw new ArgumentNullException();
		}

		[MonoPInvokeCallback(typeof(LogMessageFunc))]
		[Token(Token = "0x6000173")]
		[Address(RVA = "0x1BE1F04", Offset = "0x1BDDF04", Length = "0x288")]
		private unsafe static void SimplePrintCallback(ref LogMessage message)
		{
			DateTime now = DateTime.Now;
			Utf8String utf8String = message.Category__BackingField;
			// not recovered: Unmanaged memory load: [3CD4F58]
			object obj = 0;
			bool flag = utf8String.Length__BackingField == 0;
			object obj2 = !flag;
			if (obj2 == null)
			{
				// not recovered: Unmanaged memory load: [3CD87A0]
				object obj3 = 0;
				Utf8String utf8String2 = new Utf8String();
				utf8String = utf8String2;
			}
			// not recovered: Unknown call target operand: "SzArrayNew"
			DateTimeFormatInfo invariantInfo = DateTimeFormatInfo.InvariantInfo;
			DateTime dateTime = default;
			string text = dateTime.ToString(invariantInfo);
			bool flag2 = text == null;
			IFormatProvider formatProvider = invariantInfo;
			object[] array = default;
			IndexOutOfRangeException ex = default;
			IFormatProvider formatProvider2;
			if (!flag2)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v214 @ X8_v27 (Il2CppClass<System.Object[]>)+40]
				formatProvider = (IFormatProvider)0;
				// not recovered: Method not found @1833984
				bool flag3 = ex == null;
				// not recovered: Unmanaged memory load: [v214 @ X8_v27 (Il2CppClass<System.Object[]>)+40]
				formatProvider2 = (IFormatProvider)0;
				if (flag3)
				{
					goto IL_04a9;
				}
			}
			if (array.Length != 0)
			{
				object obj4 = array + 32;
				obj4 = text;
				// not recovered: Method not found @1833880
				bool flag4 = (object)utf8String == null;
				formatProvider = (IFormatProvider)(object)text;
				if (!flag4)
				{
					nint num2 = (nint)array;
					// not recovered: Unmanaged memory load: [v290 @ X8_v26 (Il2CppClass<System.Object[]>)+40]
					formatProvider = (IFormatProvider)0;
					// not recovered: Method not found @1833984
					bool flag5 = ex == null;
					// not recovered: Unmanaged memory load: [v290 @ X8_v26 (Il2CppClass<System.Object[]>)+40]
					formatProvider2 = (IFormatProvider)0;
					if (flag5)
					{
						goto IL_04a9;
					}
				}
				object obj5 = array.Length & 0xFFFFFFFEL;
				if (obj5 != null)
				{
					// not recovered: Unmanaged memory load: [3CE1718]
					object obj6 = 0;
					object obj7 = array + 40;
					obj7 = utf8String;
					// not recovered: Method not found @1833880
					// not recovered: Method not found @1833988
					IFormatProvider formatProvider3 = default;
					bool flag6 = formatProvider3 == null;
					object obj8 = default;
					formatProvider = (IFormatProvider)(&obj8);
					if (!flag6)
					{
						nint num3 = (nint)array;
						// not recovered: Unmanaged memory load: [v291 @ X8_v25 (Il2CppClass<System.Object[]>)+40]
						formatProvider = (IFormatProvider)0;
						// not recovered: Method not found @1833984
						bool flag7 = ex == null;
						// not recovered: Unmanaged memory load: [v291 @ X8_v25 (Il2CppClass<System.Object[]>)+40]
						formatProvider2 = (IFormatProvider)0;
						if (flag7)
						{
							goto IL_04a9;
						}
					}
					bool flag8 = array.Length < 2;
					object obj9 = !flag8;
					object obj10 = array.Length - 2;
					bool flag9 = obj10 == null;
					object obj11 = ~obj9;
					object obj12 = obj11 | flag9;
					if (obj12 == null)
					{
						object obj13 = array + 48;
						obj13 = formatProvider3;
						// not recovered: Method not found @1833880
						bool flag10 = (object)message.Message__BackingField == null;
						formatProvider = formatProvider3;
						if (!flag10)
						{
							nint num4 = (nint)array;
							// not recovered: Unmanaged memory load: [v292 @ X8_v24 (Il2CppClass<System.Object[]>)+40]
							formatProvider = (IFormatProvider)0;
							// not recovered: Method not found @1833984
							bool flag11 = ex == null;
							// not recovered: Unmanaged memory load: [v292 @ X8_v24 (Il2CppClass<System.Object[]>)+40]
							formatProvider2 = (IFormatProvider)0;
							if (flag11)
							{
								goto IL_04a9;
							}
						}
						object obj14 = array.Length & 0xFFFFFFFCL;
						if (obj14 != null)
						{
							// not recovered: Unmanaged memory load: [3CE1720]
							object format = 0;
							object obj15 = array + 56;
							obj15 = message.Message__BackingField;
							// not recovered: Method not found @1833880
							bool flag12 = message.Level__BackingField < (LogLevel)301;
							object obj16 = !flag12;
							object obj17 = ~obj16;
							LogType logType = ((obj17 != null) ? LogType.Warning : LogType.Log);
							object obj18 = message.Level__BackingField - 299;
							bool flag13 = (nint)obj18 < 0;
							bool flag14 = obj18 == null;
							object obj19 = message.Level__BackingField ^ (LogLevel)0x12B;
							object obj20 = message.Level__BackingField ^ obj18;
							object obj21 = obj19 & obj20;
							bool flag15 = (nint)obj21 < 0;
							bool flag16 = flag13 == flag15;
							object obj22 = !flag14;
							object obj23 = flag16 & obj22;
							object obj24 = ~obj23;
							LogType logType2 = ((obj24 == null) ? logType : LogType.Error);
							Debug.LogFormat(logType2, LogOption.NoStacktrace, null, (string)format, array);
							return;
						}
					}
				}
			}
			ex = new IndexOutOfRangeException();
			formatProvider2 = formatProvider;
			goto IL_04a9;
			IL_04a9:
			// not recovered: Method not found @1833D8C
			ArgumentNullException ex2 = new ArgumentNullException();
			throw new NullReferenceException();
		}

		[Token(Token = "0x6000174")]
		[Address(RVA = "0x1BE218C", Offset = "0x1BDE18C", Length = "0x434")]
		public unsafe void SetLogLevel(LogCategory Category, LogLevel Level)
		{
			// not recovered: Unmanaged memory load: [3CD8778]
			object obj = 0;
			Result result = LoggingInterface.SetLogLevel(Category, Level);
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v67 @ X0_v5+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v69 @ X8_v4+58]
			bool flag = (nint)0 == 0;
			object obj4 = !flag;
			LogLevel logLevel = Level;
			object obj7;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CE1738]
				object obj5 = 0;
				Dictionary<Unity.IL2CPP.Metadata.__Il2CppInt32Enum, Unity.IL2CPP.Metadata.__Il2CppInt32Enum> dictionary = new Dictionary<Unity.IL2CPP.Metadata.__Il2CppInt32Enum, Unity.IL2CPP.Metadata.__Il2CppInt32Enum>();
				object obj6 = obj;
				// not recovered: Unmanaged memory load: [v186 @ X8_v57+98]
				obj7 = 0;
				// not recovered: Unmanaged memory load: [v186 @ X8_v57+98]
				object obj8 = (nint)0 + (nint)88;
				// not recovered: Method not found @1833880
				logLevel = (LogLevel)dictionary;
			}
			// not recovered: Unmanaged memory load: [3CE1730]
			object obj9 = 0;
			bool flag2 = Category != LogCategory.AllCategories;
			Unity.IL2CPP.Metadata.__Il2CppInt32Enum _Il2CppInt32Enum = (Unity.IL2CPP.Metadata.__Il2CppInt32Enum)0;
			IEnumerator enumerator = null;
			if (flag2)
			{
				goto IL_0645;
			}
			// not recovered: Unmanaged memory load: [3CE1748]
			object obj10 = 0;
			Type typeFromHandle = Type.GetTypeFromHandle((RuntimeTypeHandle)obj10);
			// not recovered: Unmanaged memory load: [3CE1750]
			object obj11 = 0;
			object obj12 = obj11;
			// not recovered: Unmanaged memory load: [v252 @ X8_v31+DC]
			obj7 = 0;
			Array values = Enum.GetValues(typeFromHandle);
			bool flag3 = values == null;
			_Il2CppInt32Enum = (Unity.IL2CPP.Metadata.__Il2CppInt32Enum)0;
			enumerator = null;
			logLevel = LogLevel.Off;
			if (flag3)
			{
				goto IL_0708;
			}
			IEnumerator enumerator2 = values.GetEnumerator();
			bool flag4 = enumerator2 == null;
			_Il2CppInt32Enum = (Unity.IL2CPP.Metadata.__Il2CppInt32Enum)0;
			object obj13 = default;
			obj7 = (object)(&obj13);
			if (flag4)
			{
				goto IL_04d5;
			}
			// not recovered: Unmanaged memory load: [3CD4D10]
			object obj14 = 0;
			// not recovered: Unmanaged memory load: [3CE1740]
			object obj15 = 0;
			IntPtr intPtr = default;
			nint num = intPtr;
			Unity.IL2CPP.Metadata.__Il2CppInt32Enum _Il2CppInt32Enum2 = (Unity.IL2CPP.Metadata.__Il2CppInt32Enum)0;
			object obj17 = default;
			object obj16 = obj17;
			IEnumerator enumerator3 = enumerator2;
			object obj21 = default;
			object obj26 = default;
			OutOfMemoryException ex4 = default;
			object obj30 = default;
			object obj28;
			object obj27;
			while (true)
			{
				nint num2 = (nint)enumerator3;
				// not recovered: Unmanaged memory load: [v493 @ X8_v36 (Il2CppClass<System.Collections.IEnumerator>)+126]
				obj7 = 0;
				// not recovered: Unmanaged memory load: [v493 @ X8_v36 (Il2CppClass<System.Collections.IEnumerator>)+126]
				if ((nint)0 == 0)
				{
					goto IL_0236;
				}
				// not recovered: Unmanaged memory load: [v493 @ X8_v36 (Il2CppClass<System.Collections.IEnumerator>)+90]
				object obj18 = (nint)0 + (nint)8;
				while (true)
				{
					// not recovered: Unmanaged memory load: [v597 @ X10_v29-8]
					if (0 == (nint)obj14)
					{
						break;
					}
					// not recovered: Unmanaged memory load: [v493 @ X8_v36 (Il2CppClass<System.Collections.IEnumerator>)+126]
					obj7 = -1;
					obj16 = obj18 + 16;
					bool flag5 = (nint)obj7 != 1;
					obj18 = obj16;
					if (flag5)
					{
						continue;
					}
					goto IL_0236;
				}
				obj7 = obj18;
				object obj19 = num2 + obj18;
				object obj20 = obj19 + 304;
				_Il2CppInt32Enum = _Il2CppInt32Enum2;
				obj16 = obj18;
				goto IL_085e;
				IL_0347:
				// not recovered: Method not found @186D9C8
				_Il2CppInt32Enum = (Unity.IL2CPP.Metadata.__Il2CppInt32Enum)1;
				goto IL_08d9;
				IL_08d9:
				// not recovered: Unmanaged memory load: [v816 @ X0_v57+8]
				logLevel = LogLevel.Off;
				// not recovered: Indirect call: [v816 @ X0_v57] (should have been resolved before IL gen)
				if (obj21 != null)
				{
					logLevel = (LogLevel)obj15;
					object obj22 = obj21;
					// not recovered: Unmanaged memory load: [v380 @ X1_v8 (Epic.OnlineServices.Logging.LogLevel)+40]
					obj7 = 0;
					// not recovered: Unmanaged memory load: [v823 @ X8_v45+40]
					nint num3 = 0;
					// not recovered: Unmanaged memory load: [v380 @ X1_v8 (Epic.OnlineServices.Logging.LogLevel)+40]
					if (num3 == 0)
					{
						// not recovered: Unmanaged memory load: [v821 @ X0_v59+10]
						if ((nint)0 != 2147483647)
						{
							object obj23 = obj;
							// not recovered: Unmanaged memory load: [v837 @ X8_v48+98]
							object obj24 = 0;
							// not recovered: Unmanaged memory load: [v772 @ X8_v49+58]
							bool flag6 = (nint)0 == 0;
							// not recovered: Unmanaged memory load: [v821 @ X0_v59+10]
							logLevel = LogLevel.Off;
							if (flag6)
							{
								goto IL_06cb;
							}
							num = (nint)obj9;
							// not recovered: Unmanaged memory load: [v772 @ X8_v49+58]
							nint num4 = 0;
							// not recovered: Unmanaged memory load: [v821 @ X0_v59+10]
							((Dictionary<Unity.IL2CPP.Metadata.__Il2CppInt32Enum, Unity.IL2CPP.Metadata.__Il2CppInt32Enum>)num4)[(Unity.IL2CPP.Metadata.__Il2CppInt32Enum)0] = (Unity.IL2CPP.Metadata.__Il2CppInt32Enum)Level;
							_Il2CppInt32Enum = (Unity.IL2CPP.Metadata.__Il2CppInt32Enum)Level;
						}
						bool flag7 = enumerator2 == null;
						object obj25 = !flag7;
						intPtr = num;
						obj17 = obj16;
						_Il2CppInt32Enum2 = _Il2CppInt32Enum;
						enumerator3 = enumerator2;
						if (obj25 != null)
						{
							continue;
						}
						goto IL_04d5;
					}
					InvalidCastException ex = new InvalidCastException();
				}
				NullReferenceException ex2 = new NullReferenceException();
				goto IL_06bd;
				IL_06cb:
				NullReferenceException ex3 = new NullReferenceException();
				intPtr = num;
				obj17 = obj16;
				obj26 = 0;
				ex4 = null;
				obj27 = (object)(&obj13);
				obj28 = (object)(&enumerator);
				goto IL_0708;
				IL_0236:
				// not recovered: Method not found @186D9C8
				_Il2CppInt32Enum = (Unity.IL2CPP.Metadata.__Il2CppInt32Enum)0;
				goto IL_085e;
				IL_085e:
				// not recovered: Unmanaged memory load: [v623 @ X0_v50+8]
				logLevel = LogLevel.Off;
				// not recovered: Indirect call: [v623 @ X0_v50] (should have been resolved before IL gen)
				object obj29 = obj30 & 1;
				bool flag8 = obj29 == null;
				intPtr = num;
				obj17 = obj16;
				if (flag8)
				{
					break;
				}
				if (enumerator2 == null)
				{
					goto IL_06bd;
				}
				nint num5 = (nint)enumerator2;
				// not recovered: Unmanaged memory load: [v682 @ X8_v41 (Il2CppClass<System.Collections.IEnumerator>)+126]
				obj7 = 0;
				// not recovered: Unmanaged memory load: [v682 @ X8_v41 (Il2CppClass<System.Collections.IEnumerator>)+126]
				if ((nint)0 == 0)
				{
					goto IL_0347;
				}
				// not recovered: Unmanaged memory load: [v682 @ X8_v41 (Il2CppClass<System.Collections.IEnumerator>)+90]
				object obj31 = (nint)0 + (nint)8;
				while (true)
				{
					// not recovered: Unmanaged memory load: [v781 @ X10_v24-8]
					if (0 == (nint)obj14)
					{
						break;
					}
					// not recovered: Unmanaged memory load: [v682 @ X8_v41 (Il2CppClass<System.Collections.IEnumerator>)+126]
					obj7 = -1;
					obj16 = obj31 + 16;
					bool flag9 = (nint)obj7 != 1;
					obj31 = obj16;
					if (flag9)
					{
						continue;
					}
					goto IL_0347;
				}
				obj7 = obj31 + 1;
				object obj32 = num5 + obj7;
				object obj33 = obj32 + 304;
				obj16 = obj31;
				goto IL_08d9;
				IL_06bd:
				NullReferenceException ex5 = new NullReferenceException();
				goto IL_06cb;
			}
			object obj34 = 0;
			obj26 = 0;
			ex4 = null;
			obj27 = (object)(&obj13);
			obj28 = (object)(&enumerator);
			goto IL_09b8;
			IL_0716:
			OutOfMemoryException ex6 = new OutOfMemoryException();
			goto IL_0724;
			IL_09b8:
			// not recovered: Unmanaged memory load: [3CD4D08]
			object obj35 = 0;
			logLevel = (LogLevel)obj35;
			// not recovered: Method not found @1833984
			object obj36 = default;
			obj27 = obj36;
			if (obj36 == null)
			{
				goto IL_094d;
			}
			object obj37 = obj36;
			// not recovered: Unmanaged memory load: [v627 @ X8_v13+126]
			obj7 = 0;
			// not recovered: Unmanaged memory load: [v627 @ X8_v13+126]
			if ((nint)0 == 0)
			{
				goto IL_05b0;
			}
			// not recovered: Unmanaged memory load: [v627 @ X8_v13+90]
			object obj38 = (nint)0 + (nint)8;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v720 @ X10_v7-8]
				if (0 == (nint)obj35)
				{
					break;
				}
				// not recovered: Unmanaged memory load: [v627 @ X8_v13+126]
				obj7 = -1;
				obj17 = obj38 + 16;
				bool flag10 = (nint)obj7 != 1;
				obj38 = obj17;
				if (flag10)
				{
					continue;
				}
				goto IL_05b0;
			}
			obj7 = obj38;
			object obj39 = obj37 + obj38;
			object obj40 = obj39 + 304;
			obj17 = obj38;
			goto IL_0999;
			IL_094d:
			bool flag11 = ex4 == null;
			object obj41 = !flag11;
			if (obj41 != null)
			{
				goto IL_0716;
			}
			bool flag12 = obj26 == null;
			object obj42 = !flag12;
			ex6 = ex4;
			if (obj42 == null)
			{
				if (obj34 != null)
				{
					goto IL_0645;
				}
				return;
			}
			goto IL_0724;
			IL_04d5:
			throw new NullReferenceException();
			IL_0999:
			// not recovered: Unmanaged memory load: [v777 @ X0_v12+8]
			logLevel = LogLevel.Off;
			// not recovered: Indirect call: [v777 @ X0_v12] (should have been resolved before IL gen)
			goto IL_094d;
			IL_05b0:
			// not recovered: Method not found @186D9C8
			_Il2CppInt32Enum = (Unity.IL2CPP.Metadata.__Il2CppInt32Enum)0;
			goto IL_0999;
			IL_0708:
			NullReferenceException ex7 = new NullReferenceException();
			goto IL_0716;
			IL_0645:
			object obj43 = obj;
			// not recovered: Unmanaged memory load: [v179 @ X8_v23+98]
			object obj44 = 0;
			// not recovered: Unmanaged memory load: [v180 @ X8_v24+58]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v180 @ X8_v24+58]
				((Dictionary<Unity.IL2CPP.Metadata.__Il2CppInt32Enum, Unity.IL2CPP.Metadata.__Il2CppInt32Enum>)0)[(Unity.IL2CPP.Metadata.__Il2CppInt32Enum)Category] = (Unity.IL2CPP.Metadata.__Il2CppInt32Enum)Level;
				return;
			}
			goto IL_0708;
			IL_0724:
			// not recovered: Method not found @186C100
			if (logLevel == (LogLevel)2)
			{
				// not recovered: Method not found @3AE3D70
				// not recovered: Method not found @3AE3D80
				obj34 = 1;
				obj26 = 1;
			}
			else
			{
				if (logLevel != (LogLevel)1)
				{
					// not recovered: Method not found @15D4910
					// not recovered: Method not found @1924FDC
					// not recovered: Method not found @15D4904
					return;
				}
				// not recovered: Method not found @3AE3D70
				// not recovered: Method not found @3AE3D80
				obj34 = 1;
				object obj45 = default;
				ex4 = (OutOfMemoryException)obj45;
			}
			goto IL_09b8;
		}

		[Token(Token = "0x6000175")]
		[Address(RVA = "0x1BE1D80", Offset = "0x1BDDD80", Length = "0xC")]
		private void InitializeLogLevels()
		{
			SetLogLevel(LogCategory.AllCategories, LogLevel.Info);
		}

		[Token(Token = "0x6000176")]
		[Address(RVA = "0x1BE25C0", Offset = "0x1BDE5C0", Length = "0x408")]
		public unsafe LogLevel GetLogLevel(LogCategory Category)
		{
			// not recovered: Unmanaged memory load: [3CD8778]
			Type type = (Type)0;
			nint num = (nint)type;
			// not recovered: Unmanaged memory load: [v57 @ X0_v3 (Il2CppClass<System.Type>)+98]
			object obj = 0;
			// not recovered: Unmanaged memory load: [v59 @ X8_v4+58]
			LogLevel result = LogLevel.Off;
			// not recovered: Unmanaged memory load: [v59 @ X8_v4+58]
			Dictionary<Unity.IL2CPP.Metadata.__Il2CppInt32Enum, Unity.IL2CPP.Metadata.__Il2CppInt32Enum> dictionary;
			LogLevel logLevel;
			LogLevel logLevel2;
			object obj15 = default;
			OutOfMemoryException ex4 = default;
			object obj17 = default;
			object obj19 = default;
			object obj21 = default;
			nint num4;
			Unity.IL2CPP.Metadata.__Il2CppInt32Enum _Il2CppInt32Enum;
			object obj16;
			object obj18;
			if ((nint)0 != 0)
			{
				bool flag = Category != LogCategory.AllCategories;
				// not recovered: Unmanaged memory load: [v59 @ X8_v4+58]
				dictionary = (Dictionary<Unity.IL2CPP.Metadata.__Il2CppInt32Enum, Unity.IL2CPP.Metadata.__Il2CppInt32Enum>)0;
				logLevel = (LogLevel)Category;
				if (flag)
				{
					goto IL_03f4;
				}
				logLevel2 = GetLogLevel(LogCategory.Core);
				// not recovered: Unmanaged memory load: [3CDBAF8]
				object obj2 = 0;
				object obj3 = obj2;
				// not recovered: Unmanaged memory load: [3CE1748]
				object obj4 = 0;
				// not recovered: Unmanaged memory load: [v311 @ X8_v31+DC]
				object obj5 = 0;
				Type typeFromHandle = Type.GetTypeFromHandle((RuntimeTypeHandle)obj4);
				Array values = Enum.GetValues(typeFromHandle);
				bool flag2 = values == null;
				_Il2CppInt32Enum = (Unity.IL2CPP.Metadata.__Il2CppInt32Enum)0;
				logLevel = logLevel2;
				if (flag2)
				{
					goto IL_053c;
				}
				IEnumerator enumerator = values.GetEnumerator();
				bool flag3 = enumerator == null;
				type = typeFromHandle;
				if (flag3)
				{
					goto IL_03b8;
				}
				// not recovered: Unmanaged memory load: [3CD4D10]
				object obj6 = 0;
				// not recovered: Unmanaged memory load: [3CE1740]
				object obj7 = 0;
				IEnumerator enumerator2 = enumerator;
				object obj12 = default;
				while (true)
				{
					nint num2 = (nint)enumerator2;
					// not recovered: Unmanaged memory load: [v486 @ X8_v38 (Il2CppClass<System.Collections.IEnumerator>)+126]
					object obj8 = 0;
					// not recovered: Unmanaged memory load: [v486 @ X8_v38 (Il2CppClass<System.Collections.IEnumerator>)+126]
					if ((nint)0 == 0)
					{
						goto IL_01a4;
					}
					// not recovered: Unmanaged memory load: [v486 @ X8_v38 (Il2CppClass<System.Collections.IEnumerator>)+90]
					object obj9 = (nint)0 + (nint)8;
					while (true)
					{
						// not recovered: Unmanaged memory load: [v604 @ X10_v28-8]
						if (0 == (nint)obj6)
						{
							break;
						}
						obj8--;
						obj5 = obj9 + 16;
						bool flag4 = (nint)obj8 != 1;
						obj9 = obj5;
						if (flag4)
						{
							continue;
						}
						goto IL_01a4;
					}
					object obj10 = num2 + obj9;
					object obj11 = obj10 + 304;
					obj5 = obj9;
					goto IL_07a8;
					IL_0837:
					// not recovered: Unmanaged memory load: [v806 @ X0_v59+8]
					_Il2CppInt32Enum = (Unity.IL2CPP.Metadata.__Il2CppInt32Enum)0;
					// not recovered: Indirect call: [v806 @ X0_v59] (should have been resolved before IL gen)
					if (obj12 != null)
					{
						_Il2CppInt32Enum = (Unity.IL2CPP.Metadata.__Il2CppInt32Enum)obj7;
						object obj13 = obj12;
						// not recovered: Unmanaged memory load: [v813 @ X8_v46+40]
						nint num3 = 0;
						// not recovered: Unmanaged memory load: [v265 @ X1_v2 (Unity.IL2CPP.Metadata.__Il2CppInt32Enum)+40]
						if (num3 == 0)
						{
							// not recovered: Unmanaged memory load: [v811 @ X0_v61+10]
							if ((nint)0 != 2147483647)
							{
								// not recovered: Unmanaged memory load: [v811 @ X0_v61+10]
								LogLevel logLevel3 = GetLogLevel(LogCategory.Core);
								if (logLevel3 != logLevel2)
								{
									goto IL_04ac;
								}
							}
							bool flag5 = enumerator == null;
							object obj14 = !flag5;
							type = (Type)enumerator;
							enumerator2 = enumerator;
							if (obj14 != null)
							{
								continue;
							}
							goto IL_03b8;
						}
					}
					else
					{
						NullReferenceException ex = new NullReferenceException();
					}
					InvalidCastException ex2 = new InvalidCastException();
					goto IL_0508;
					IL_0508:
					NullReferenceException ex3 = new NullReferenceException();
					obj15 = 0;
					ex4 = null;
					obj16 = (object)(&obj17);
					obj18 = (object)(&obj19);
					logLevel = logLevel2;
					goto IL_053c;
					IL_0299:
					// not recovered: Method not found @186D9C8
					num4 = 1;
					goto IL_0837;
					IL_01a4:
					// not recovered: Method not found @186D9C8
					num4 = unchecked((nint)null);
					goto IL_07a8;
					IL_07a8:
					// not recovered: Unmanaged memory load: [v630 @ X0_v54+8]
					_Il2CppInt32Enum = (Unity.IL2CPP.Metadata.__Il2CppInt32Enum)0;
					// not recovered: Indirect call: [v630 @ X0_v54] (should have been resolved before IL gen)
					object obj20 = obj21 & 1;
					bool flag6 = obj20 == null;
					obj15 = 0;
					ex4 = null;
					obj16 = (object)(&obj17);
					obj18 = (object)(&obj19);
					logLevel = logLevel2;
					if (flag6)
					{
						break;
					}
					if (enumerator == null)
					{
						goto IL_0508;
					}
					nint num5 = (nint)enumerator;
					// not recovered: Unmanaged memory load: [v694 @ X8_v42 (Il2CppClass<System.Collections.IEnumerator>)+126]
					object obj22 = 0;
					// not recovered: Unmanaged memory load: [v694 @ X8_v42 (Il2CppClass<System.Collections.IEnumerator>)+126]
					if ((nint)0 == 0)
					{
						goto IL_0299;
					}
					// not recovered: Unmanaged memory load: [v694 @ X8_v42 (Il2CppClass<System.Collections.IEnumerator>)+90]
					object obj23 = (nint)0 + (nint)8;
					while (true)
					{
						// not recovered: Unmanaged memory load: [v771 @ X10_v23-8]
						if (0 == (nint)obj6)
						{
							break;
						}
						obj22--;
						obj5 = obj23 + 16;
						bool flag7 = (nint)obj22 != 1;
						obj23 = obj5;
						if (flag7)
						{
							continue;
						}
						goto IL_0299;
					}
					object obj24 = obj23 + 1;
					object obj25 = num5 + obj24;
					object obj26 = obj25 + 304;
					obj5 = obj23;
					goto IL_0837;
				}
				goto IL_05da;
			}
			goto IL_077e;
			IL_03f4:
			// not recovered: Unmanaged memory load: [3CE1758]
			object obj27 = 0;
			num4 = (nint)obj27;
			if (dictionary.ContainsKey((Unity.IL2CPP.Metadata.__Il2CppInt32Enum)logLevel))
			{
				nint num6 = (nint)type;
				// not recovered: Unmanaged memory load: [v326 @ X8_v25 (Il2CppClass<System.Type>)+98]
				object obj28 = 0;
				// not recovered: Unmanaged memory load: [v327 @ X8_v26+58]
				bool flag8 = (nint)0 == 0;
				_Il2CppInt32Enum = (Unity.IL2CPP.Metadata.__Il2CppInt32Enum)logLevel;
				if (!flag8)
				{
					// not recovered: Unmanaged memory load: [v327 @ X8_v26+58]
					return (LogLevel)((Dictionary<Unity.IL2CPP.Metadata.__Il2CppInt32Enum, Unity.IL2CPP.Metadata.__Il2CppInt32Enum>)0)[(Unity.IL2CPP.Metadata.__Il2CppInt32Enum)logLevel];
				}
				goto IL_053c;
			}
			result = LogLevel.Off;
			goto IL_077e;
			IL_0915:
			bool flag9 = ex4 == null;
			object obj29 = !flag9;
			object obj32;
			LogLevel logLevel4;
			if (obj29 == null)
			{
				bool flag10 = obj15 == null;
				object obj30 = !flag10;
				OutOfMemoryException ex5 = ex4;
				if (obj30 == null)
				{
					object obj31 = obj32 & 1;
					bool flag11 = obj31 == null;
					object obj33 = !flag11;
					object obj34 = ~obj33;
					result = ((obj34 != null) ? logLevel : logLevel4);
					goto IL_077e;
				}
			}
			else
			{
				OutOfMemoryException ex5 = new OutOfMemoryException();
			}
			// not recovered: Method not found @186C100
			NullReferenceException ex7 = default;
			NullReferenceException ex6 = ex7;
			goto IL_08f2;
			IL_0961:
			// not recovered: Unmanaged memory load: [v767 @ X0_v22+8]
			_Il2CppInt32Enum = (Unity.IL2CPP.Metadata.__Il2CppInt32Enum)0;
			// not recovered: Indirect call: [v767 @ X0_v22] (should have been resolved before IL gen)
			goto IL_0915;
			IL_0685:
			// not recovered: Method not found @186D9C8
			num4 = unchecked((nint)null);
			goto IL_0961;
			IL_08ab:
			// not recovered: Unmanaged memory load: [3CD4D08]
			object obj35 = 0;
			_Il2CppInt32Enum = (Unity.IL2CPP.Metadata.__Il2CppInt32Enum)obj35;
			// not recovered: Method not found @1833984
			object obj36 = default;
			obj16 = obj36;
			if (obj36 == null)
			{
				goto IL_0915;
			}
			object obj37 = obj36;
			// not recovered: Unmanaged memory load: [v634 @ X8_v14+126]
			object obj38 = 0;
			// not recovered: Unmanaged memory load: [v634 @ X8_v14+126]
			if ((nint)0 == 0)
			{
				goto IL_0685;
			}
			// not recovered: Unmanaged memory load: [v634 @ X8_v14+90]
			object obj39 = (nint)0 + (nint)8;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v713 @ X10_v9-8]
				if (0 == (nint)obj35)
				{
					break;
				}
				obj38--;
				obj39 += 16;
				if ((nint)obj38 != 1)
				{
					continue;
				}
				goto IL_0685;
			}
			object obj40 = obj37 + obj39;
			object obj41 = obj40 + 304;
			goto IL_0961;
			IL_053c:
			NullReferenceException ex8 = new NullReferenceException();
			if (_Il2CppInt32Enum == (Unity.IL2CPP.Metadata.__Il2CppInt32Enum)2)
			{
				// not recovered: Method not found @3AE3D70
				// not recovered: Method not found @3AE3D80
				obj15 = 1;
			}
			else
			{
				bool flag12 = _Il2CppInt32Enum != (Unity.IL2CPP.Metadata.__Il2CppInt32Enum)1;
				ex6 = ex8;
				if (flag12)
				{
					goto IL_08f2;
				}
				// not recovered: Method not found @3AE3D70
				// not recovered: Method not found @3AE3D80
				object obj42 = default;
				ex4 = (OutOfMemoryException)obj42;
			}
			goto IL_05da;
			IL_04ac:
			obj15 = 0;
			ex4 = null;
			obj16 = (object)(&obj17);
			obj18 = (object)(&obj19);
			logLevel = logLevel2;
			obj32 = obj21;
			logLevel4 = (LogLevel)(-1);
			goto IL_08ab;
			IL_08f2:
			// not recovered: Method not found @15D4910
			// not recovered: Method not found @1924FDC
			// not recovered: Method not found @15D4904
			LogLevel result2 = default;
			return result2;
			IL_077e:
			return result;
			IL_05da:
			obj32 = 0;
			logLevel4 = LogLevel.Off;
			goto IL_08ab;
			IL_03b8:
			NullReferenceException ex9 = new NullReferenceException();
			obj15 = 0;
			ex4 = null;
			obj16 = (object)(&obj17);
			obj18 = (object)(&obj19);
			dictionary = (Dictionary<Unity.IL2CPP.Metadata.__Il2CppInt32Enum, Unity.IL2CPP.Metadata.__Il2CppInt32Enum>)(object)ex9;
			logLevel = logLevel2;
			goto IL_03f4;
		}

		[MonoPInvokeCallback(typeof(LogMessageFunc))]
		[Token(Token = "0x6000177")]
		[Address(RVA = "0x1BE29C8", Offset = "0x1BDE9C8", Length = "0x98")]
		private static void SimplePrintCallbackWithCallstack(LogMessage message)
		{
			DateTime now = DateTime.Now;
			Utf8String utf8String = message.Category__BackingField;
			if (utf8String.Length__BackingField == 0)
			{
				// not recovered: Unmanaged memory load: [3CD87A0]
				object obj = 0;
				Utf8String utf8String2 = new Utf8String();
			}
		}

		[Token(Token = "0x6000178")]
		[Address(RVA = "0x1BE2A60", Offset = "0x1BDEA60", Length = "0x16C")]
		private unsafe static Epic.OnlineServices.Auth.LoginOptions MakeLoginOptions(LoginCredentialType loginType, ExternalCredentialType externalCredentialType, string id, string token)
		{
			Utf8String utf8String = default;
			object obj = (object)(&utf8String);
			_ = 0;
			_ = 0;
			Utf8String utf8String2 = id;
			// not recovered: Method not found @1833880
			Utf8String utf8String3 = token;
			object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref utf8String, 8));
			// not recovered: Method not found @1833880
			object obj3 = default;
			Epic.OnlineServices.Auth.Credentials? credentials = (Epic.OnlineServices.Auth.Credentials)(&obj3);
			object obj5 = default;
			object obj4 = (nint)(&obj5) | (nint)8;
			// not recovered: Method not found @1833880
			Epic.OnlineServices.Auth.LoginOptions loginOptions = (Epic.OnlineServices.Auth.LoginOptions)PlatformManager.GetPlatformConfig();
			if (loginOptions != (Epic.OnlineServices.Auth.LoginOptions)(object)0)
			{
				Epic.OnlineServices.Auth.LoginOptions loginOptions2 = default;
				System.Runtime.CompilerServices.Unsafe.Write(&((Epic.OnlineServices.Auth.LoginOptions*)(nint)loginOptions2)->Credentials__BackingField, (Epic.OnlineServices.Auth.Credentials?)(object)0);
				_ = 0;
				_ = 0;
				// not recovered: Unmanaged memory load: [returnVal1 @ X0_v17 (Epic.OnlineServices.Auth.LoginOptions)+70]
				((Epic.OnlineServices.Auth.LoginOptions*)(nint)loginOptions2)->ScopeFlags__BackingField = AuthScopeFlags.NoFlags;
				return loginOptions;
			}
			NullReferenceException ex = new NullReferenceException();
			return (Epic.OnlineServices.Auth.LoginOptions)ex;
		}

		[Token(Token = "0x6000179")]
		[Address(RVA = "0x1BE2BCC", Offset = "0x1BDEBCC", Length = "0xB8")]
		public Token? GetUserAuthTokenForAccountId(EpicAccountId accountId)
		{
			// not recovered: Unmanaged memory load: [3CD8890]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v50 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v52 @ X8_v4+38]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v52 @ X8_v4+38]
				AuthInterface authInterface = ((PlatformInterface)0).GetAuthInterface();
				if ((object)authInterface != null)
				{
					CopyUserAuthTokenOptions options = default;
					Result result = authInterface.CopyUserAuthToken(ref options, accountId, out var _);
					// not recovered: Method not found @3AE3D60
					Token? result2 = default;
					return result2;
				}
			}
			NullReferenceException ex = new NullReferenceException();
			return (Token?)(object)ex;
		}

		[Token(Token = "0x600017A")]
		[Address(RVA = "0x1BE1910", Offset = "0x1BDD910", Length = "0x470")]
		public unsafe static EpicLauncherArgs GetCommandLineArgsFromEpicLauncher()
		{
			string[] commandLineArgs = Environment.GetCommandLineArgs();
			if (commandLineArgs == null)
			{
				goto IL_098f;
			}
			object obj = commandLineArgs.Length;
			if (commandLineArgs.Length < 1)
			{
				goto IL_0980;
			}
			object obj2 = default;
			ref string reference = ref System.Runtime.CompilerServices.Unsafe.As<object, string>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 72));
			ref string reference2 = ref System.Runtime.CompilerServices.Unsafe.As<object, string>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 64));
			// not recovered: Unmanaged memory load: [3CE1708]
			object value = 0;
			// not recovered: Unmanaged memory load: [3CD8890]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [3CE16B8]
			object value2 = 0;
			// not recovered: Unmanaged memory load: [3CE16D0]
			object value3 = 0;
			ref string reference3 = ref System.Runtime.CompilerServices.Unsafe.As<object, string>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 56));
			ref string reference4 = ref System.Runtime.CompilerServices.Unsafe.As<object, string>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 48));
			ref string reference5 = ref System.Runtime.CompilerServices.Unsafe.As<object, string>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 40));
			ref string reference6 = ref System.Runtime.CompilerServices.Unsafe.As<object, string>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 32));
			ref string reference7 = ref System.Runtime.CompilerServices.Unsafe.As<object, string>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 24));
			ref string reference8 = ref System.Runtime.CompilerServices.Unsafe.As<object, string>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 16));
			ref string reference9 = ref *(string*)((nint)(&obj2) | (nint)8);
			object obj4 = 0;
			object obj5 = 0;
			while (true)
			{
				bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj4) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj);
				object obj6 = !flag;
				if (obj6 != null)
				{
					break;
				}
				object obj7 = (object)commandLineArgs + obj4;
				// not recovered: Unmanaged memory load: [v160 @ X8_v7+20]
				if ((nint)0 == 0)
				{
					goto IL_098f;
				}
				// not recovered: Unmanaged memory load: [v160 @ X8_v7+20]
				ref string argumentString;
				if (((string)0).StartsWith((string)value))
				{
					if (obj5 == null)
					{
						object obj8 = obj3;
						// not recovered: Unmanaged memory load: [v365 @ X0_v53+DC]
						bool flag2 = (nint)0 == 0;
						object obj9 = !flag2;
						argumentString = ref *(string*)(&obj2);
						if (obj9 == null)
						{
							argumentString = ref *(string*)(&obj2);
						}
						goto IL_092a;
					}
					argumentString = ref *(string*)(&obj2);
				}
				else
				{
					// not recovered: Unmanaged memory load: [v160 @ X8_v7+20]
					if (((string)0).StartsWith((string)value2))
					{
						bool flag3 = obj5 == null;
						object obj10 = !flag3;
						argumentString = ref reference9;
						if (obj10 == null)
						{
							object obj11 = obj3;
							// not recovered: Unmanaged memory load: [v425 @ X0_v52+DC]
							if ((nint)0 == 0)
							{
								argumentString = ref reference9;
								goto IL_092a;
							}
							argumentString = ref reference9;
							obj5 = 1;
						}
					}
					else
					{
						// not recovered: Unmanaged memory load: [v160 @ X8_v7+20]
						if (((string)0).StartsWith((string)value3))
						{
							bool flag4 = obj5 == null;
							object obj12 = !flag4;
							argumentString = ref reference8;
							if (obj12 == null)
							{
								object obj13 = obj3;
								// not recovered: Unmanaged memory load: [v427 @ X0_v51+DC]
								if ((nint)0 == 0)
								{
									argumentString = ref reference8;
									goto IL_092a;
								}
								argumentString = ref reference8;
								obj5 = 1;
							}
						}
						else
						{
							// not recovered: Unmanaged memory load: [3CE16C8]
							object value4 = 0;
							// not recovered: Unmanaged memory load: [v160 @ X8_v7+20]
							if (((string)0).StartsWith((string)value4))
							{
								bool flag5 = obj5 == null;
								object obj14 = !flag5;
								argumentString = ref reference7;
								if (obj14 == null)
								{
									object obj15 = obj3;
									// not recovered: Unmanaged memory load: [v469 @ X0_v50+DC]
									argumentString = ref (nint)0 == 0 ? ref reference7 : ref reference7;
									goto IL_092a;
								}
							}
							else
							{
								// not recovered: Unmanaged memory load: [3CE16B0]
								object value5 = 0;
								// not recovered: Unmanaged memory load: [v160 @ X8_v7+20]
								if (((string)0).StartsWith((string)value5))
								{
									bool flag6 = obj5 == null;
									object obj16 = !flag6;
									argumentString = ref reference6;
									if (obj16 == null)
									{
										object obj17 = obj3;
										// not recovered: Unmanaged memory load: [v470 @ X0_v49+DC]
										argumentString = ref (nint)0 == 0 ? ref reference6 : ref reference6;
										goto IL_092a;
									}
								}
								else
								{
									// not recovered: Unmanaged memory load: [3CE16C0]
									object value6 = 0;
									// not recovered: Unmanaged memory load: [v160 @ X8_v7+20]
									if (((string)0).StartsWith((string)value6))
									{
										bool flag7 = obj5 == null;
										object obj18 = !flag7;
										argumentString = ref reference5;
										if (obj18 == null)
										{
											object obj19 = obj3;
											// not recovered: Unmanaged memory load: [v471 @ X0_v48+DC]
											argumentString = ref (nint)0 == 0 ? ref reference5 : ref reference5;
											goto IL_092a;
										}
									}
									else
									{
										// not recovered: Unmanaged memory load: [3CE16F0]
										object value7 = 0;
										// not recovered: Unmanaged memory load: [v160 @ X8_v7+20]
										if (((string)0).StartsWith((string)value7))
										{
											bool flag8 = obj5 == null;
											object obj20 = !flag8;
											argumentString = ref reference4;
											if (obj20 == null)
											{
												object obj21 = obj3;
												// not recovered: Unmanaged memory load: [v472 @ X0_v47+DC]
												argumentString = ref (nint)0 == 0 ? ref reference4 : ref reference4;
												goto IL_092a;
											}
										}
										else
										{
											// not recovered: Unmanaged memory load: [3CE16E0]
											object value8 = 0;
											// not recovered: Unmanaged memory load: [v160 @ X8_v7+20]
											if (((string)0).StartsWith((string)value8))
											{
												bool flag9 = obj5 == null;
												object obj22 = !flag9;
												argumentString = ref reference3;
												if (obj22 == null)
												{
													object obj23 = obj3;
													// not recovered: Unmanaged memory load: [v473 @ X0_v46+DC]
													argumentString = ref (nint)0 == 0 ? ref reference3 : ref reference3;
													goto IL_092a;
												}
											}
											else
											{
												// not recovered: Unmanaged memory load: [3CE1700]
												object value9 = 0;
												// not recovered: Unmanaged memory load: [v160 @ X8_v7+20]
												bool flag10 = ((string)0).StartsWith((string)value9);
												bool flag11 = !flag10;
												object obj24 = !flag11;
												if (obj24 == null)
												{
													// not recovered: Unmanaged memory load: [3CE16E8]
													object value10 = 0;
													// not recovered: Unmanaged memory load: [v160 @ X8_v7+20]
													if (!((string)0).StartsWith((string)value10))
													{
														// not recovered: Unmanaged memory load: [3CE16F8]
														object value11 = 0;
														// not recovered: Unmanaged memory load: [v160 @ X8_v7+20]
														bool flag12 = ((string)0).StartsWith((string)value11);
														bool flag13 = !flag12;
														object obj25 = !flag13;
														if (obj25 == null)
														{
															// not recovered: Unmanaged memory load: [3CE16D8]
															object value12 = 0;
															// not recovered: Unmanaged memory load: [v160 @ X8_v7+20]
															if (!((string)0).StartsWith((string)value12))
															{
																goto IL_0938;
															}
														}
														bool flag14 = obj5 == null;
														object obj26 = !flag14;
														argumentString = ref reference;
														if (obj26 == null)
														{
															object obj27 = obj3;
															// not recovered: Unmanaged memory load: [v475 @ X0_v43+DC]
															argumentString = ref (nint)0 == 0 ? ref reference : ref reference;
															goto IL_092a;
														}
														goto IL_09d1;
													}
												}
												bool flag15 = obj5 == null;
												object obj28 = !flag15;
												argumentString = ref reference2;
												if (obj28 == null)
												{
													object obj29 = obj3;
													// not recovered: Unmanaged memory load: [v474 @ X0_v37+DC]
													argumentString = ref (nint)0 == 0 ? ref reference2 : ref reference2;
													goto IL_092a;
												}
											}
										}
									}
								}
							}
						}
					}
				}
				goto IL_09d1;
				IL_0938:
				obj = commandLineArgs.Length;
				obj4++;
				if ((nint)obj4 < commandLineArgs.Length)
				{
					continue;
				}
				goto IL_0980;
				IL_092a:
				obj5 = 1;
				goto IL_09d1;
				IL_09d1:
				// not recovered: Unmanaged memory load: [v160 @ X8_v7+20]
				ConfigureEpicArgument((string)0, ref argumentString);
				goto IL_0938;
			}
			goto IL_099d;
			IL_0980:
			// not recovered: Method not found @3AE3D60
			EpicLauncherArgs result = default;
			return result;
			IL_098f:
			NullReferenceException ex = new NullReferenceException();
			goto IL_099d;
			IL_099d:
			IndexOutOfRangeException ex2 = new IndexOutOfRangeException();
			return (EpicLauncherArgs)ex2;
			[Token(Token = "0x60001B8")]
			[Address(RVA = "0x1BE2C84", Offset = "0x1BDEC84", Length = "0x68")]
			unsafe static void ConfigureEpicArgument(string argument, ref string reference11)
			{
				int num = argument.IndexOf('=');
				int num2 = num + 1;
				if (num2 >= 0 && num2 <= argument._stringLength)
				{
					string text = argument.Substring(num2);
					ref string reference10 = ref *(string*)text;
					// not recovered: Method not found @1833880
				}
			}
		}

		[Token(Token = "0x600017B")]
		[Address(RVA = "0x1BE2CEC", Offset = "0x1BDECEC", Length = "0x158")]
		public void CreateConnectUserWithContinuanceToken(ContinuanceToken token, OnCreateConnectUserCallback onCreateUserCallback)
		{
			// not recovered: Unmanaged memory load: [3CE1768]
			object obj = 0;
			object obj2 = new object();
			object obj3 = obj2 + 16;
			obj3 = this;
			// not recovered: Method not found @1833880
			object obj4 = obj2 + 24;
			obj4 = onCreateUserCallback;
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [3CD8890]
			object obj5 = 0;
			object obj6 = obj5;
			// not recovered: Unmanaged memory load: [v131 @ X0_v14+98]
			object obj7 = 0;
			// not recovered: Unmanaged memory load: [3CE1770]
			object obj8 = 0;
			// not recovered: Unmanaged memory load: [3CE1778]
			object obj9 = 0;
			// not recovered: Unmanaged memory load: [v80 @ X8_v7+38]
			ConnectInterface connectInterface = ((PlatformInterface)0).GetConnectInterface();
			// not recovered: Method not found @1833880
			OnCreateUserCallback completionDelegate = new OnCreateUserCallback(obj2, (IntPtr)obj9);
			CreateUserOptions options = default;
			connectInterface.CreateUser(ref options, null, completionDelegate);
		}

		[Token(Token = "0x600017C")]
		[Address(RVA = "0x1BE2E4C", Offset = "0x1BDEE4C", Length = "0x1F8")]
		public unsafe void AuthLinkExternalAccountWithContinuanceToken(ContinuanceToken token, LinkAccountFlags linkAccountFlags, OnAuthLinkExternalAccountCallback callback)
		{
			// not recovered: Unmanaged memory load: [3CE1780]
			object obj = 0;
			object obj2 = new object();
			object obj3 = obj2 + 16;
			obj3 = callback;
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [3CD8890]
			object obj4 = 0;
			object obj5 = obj4;
			// not recovered: Unmanaged memory load: [v158 @ X0_v11+98]
			object obj6 = 0;
			// not recovered: Unmanaged memory load: [v102 @ X8_v7+38]
			AuthInterface authInterface = ((PlatformInterface)0).GetAuthInterface();
			object obj8 = default;
			object obj7 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj8, 8));
			// not recovered: Method not found @1833880
			object obj9 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj8, 16));
			// not recovered: Method not found @1833880
			object obj10 = linkAccountFlags & LinkAccountFlags.NintendoNsaId;
			Epic.OnlineServices.Auth.LinkAccountOptions options = default;
			if (obj10 != null)
			{
				EOSSingleton instance = Instance;
				object obj11 = obj4;
				// not recovered: Unmanaged memory load: [v207 @ X0_v27+98]
				object obj12 = 0;
				object obj13 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref options, 16));
				// not recovered: Method not found @1833880
			}
			// not recovered: Unmanaged memory load: [3CE1788]
			object obj14 = 0;
			// not recovered: Unmanaged memory load: [3CE1790]
			object obj15 = 0;
			Epic.OnlineServices.Auth.OnLinkAccountCallback completionDelegate = new Epic.OnlineServices.Auth.OnLinkAccountCallback(obj2, (IntPtr)obj15);
			authInterface.LinkAccount(ref options, null, completionDelegate);
		}

		[Token(Token = "0x600017D")]
		[Address(RVA = "0x1BE304C", Offset = "0x1BDF04C", Length = "0x1BC")]
		public unsafe void ConnectLinkExternalAccountWithContinuanceToken(ContinuanceToken token, OnConnectLinkExternalAccountCallback callback)
		{
			// not recovered: Unmanaged memory load: [3CE1798]
			object obj = 0;
			object obj2 = new object();
			object obj3 = obj2 + 16;
			obj3 = callback;
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [3CD8890]
			object obj4 = 0;
			object obj5 = obj4;
			// not recovered: Unmanaged memory load: [v139 @ X0_v11+98]
			object obj6 = 0;
			// not recovered: Unmanaged memory load: [v89 @ X8_v7+38]
			ConnectInterface connectInterface = ((PlatformInterface)0).GetConnectInterface();
			Epic.OnlineServices.Connect.LinkAccountOptions options = default;
			object obj7 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref options, 8));
			// not recovered: Method not found @1833880
			EOSSingleton instance = Instance;
			object obj8 = obj4;
			// not recovered: Unmanaged memory load: [3CE17A0]
			object obj9 = 0;
			// not recovered: Unmanaged memory load: [3CE17A8]
			object obj10 = 0;
			// not recovered: Unmanaged memory load: [v170 @ X0_v21+98]
			object obj11 = 0;
			// not recovered: Method not found @1833880
			Epic.OnlineServices.Connect.OnLinkAccountCallback completionDelegate = new Epic.OnlineServices.Connect.OnLinkAccountCallback(obj2, (IntPtr)obj10);
			connectInterface.LinkAccount(ref options, null, completionDelegate);
		}

		[AsyncStateMachine(typeof(_003CStartConnectLoginWithEpicAccount_003Ed__55))]
		[Token(Token = "0x600017E")]
		[Address(RVA = "0x1BE3210", Offset = "0x1BDF210", Length = "0xB8")]
		public unsafe void StartConnectLoginWithEpicAccount(EpicAccountId epicAccountId, OnConnectLoginCallback onConnectLoginCallback)
		{
			AsyncVoidMethodBuilder asyncVoidMethodBuilder = AsyncVoidMethodBuilder.Create();
			_003CStartConnectLoginWithEpicAccount_003Ed__55 stateMachine = default;
			object obj = (nint)(&stateMachine) | (nint)8;
			// not recovered: Method not found @1833880
			object obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref stateMachine, 40));
			// not recovered: Method not found @1833880
			object obj3 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref stateMachine, 48));
			// not recovered: Method not found @1833880
			object obj4 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref stateMachine, 56));
			// not recovered: Method not found @1833880
			AsyncVoidMethodBuilder asyncVoidMethodBuilder2 = (AsyncVoidMethodBuilder)((nint)(&stateMachine) | (nint)8);
			((AsyncVoidMethodBuilder*)asyncVoidMethodBuilder2)->Start(ref stateMachine);
		}

		[Token(Token = "0x600017F")]
		[Address(RVA = "0x1BE32C8", Offset = "0x1BDF2C8", Length = "0x208")]
		public unsafe void StartConnectLoginWithOptions(ExternalCredentialType externalCredentialType, string token, string displayname = null, string nsaIdToken = null, OnConnectLoginCallback onloginCallback = null)
		{
			Utf8String utf8String = token;
			// not recovered: Method not found @1833880
			Epic.OnlineServices.Connect.Credentials value = default;
			Epic.OnlineServices.Connect.Credentials? credentials = value;
			object obj2 = default;
			object obj = (nint)(&obj2) | (nint)8;
			// not recovered: Method not found @1833880
			bool flag = externalCredentialType < ExternalCredentialType.AmazonAccessToken;
			object obj3 = !flag;
			object obj4 = externalCredentialType - 17;
			bool flag2 = obj4 == null;
			object obj5 = !flag2;
			object obj6 = obj3 & obj5;
			if (obj6 != null)
			{
				goto IL_020d;
			}
			object obj7 = (object)(&obj2);
			object obj8 = 1 << (int)externalCredentialType;
			object obj9 = obj8 & 0x23CC0;
			Utf8String utf8String3;
			UserLoginInfo value2 = default;
			object obj12;
			UserLoginInfo? userLoginInfo;
			ExternalCredentialType externalCredentialType2;
			object obj11;
			if (obj9 != null)
			{
				Utf8String utf8String2 = displayname;
				utf8String3 = null;
				Utf8String utf8String4 = utf8String2;
				object obj10 = (object)(&value2);
			}
			else
			{
				if (externalCredentialType == ExternalCredentialType.XblXstsToken)
				{
					userLoginInfo = (UserLoginInfo?)(object)0;
					externalCredentialType2 = externalCredentialType;
					obj11 = 0;
					obj12 = (object)(&obj2);
					goto IL_0283;
				}
				if (externalCredentialType != ExternalCredentialType.EpicIdToken)
				{
					goto IL_020d;
				}
				bool flag3 = string.IsNullOrEmpty(nsaIdToken);
				bool flag4 = !flag3;
				object obj13 = !flag4;
				obj11 = 0;
				if (obj13 != null)
				{
					goto IL_0110;
				}
				Utf8String utf8String5 = displayname;
				// not recovered: Method not found @1833880
				Utf8String utf8String6 = nsaIdToken;
				object obj10 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref value2, 8));
				utf8String3 = utf8String6;
				Utf8String utf8String4 = utf8String6;
			}
			// not recovered: Method not found @1833880
			UserLoginInfo? userLoginInfo2 = value2;
			_ = 0;
			userLoginInfo = (UserLoginInfo?)(object)0;
			externalCredentialType2 = (ExternalCredentialType)utf8String3;
			obj11 = 0;
			obj12 = (object)(&obj2);
			goto IL_0283;
			IL_020d:
			object obj14 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 32));
			userLoginInfo = (UserLoginInfo?)(object)0;
			externalCredentialType2 = externalCredentialType;
			obj11 = 0;
			goto IL_0296;
			IL_0110:
			object obj15 = default;
			StartConnectLoginWithOptions((Epic.OnlineServices.Connect.LoginOptions)(&obj15), onloginCallback);
			return;
			IL_0283:
			obj14 = obj12 + 32;
			goto IL_0296;
			IL_0296:
			// not recovered: Method not found @1833880
			goto IL_0110;
		}

		[Token(Token = "0x6000180")]
		[Address(RVA = "0x1BE3630", Offset = "0x1BDF630", Length = "0xC")]
		public void StartConnectLoginWithOptions(ExternalCredentialType externalCredentialType, string token, string displayname, OnConnectLoginCallback onloginCallback)
		{
			StartConnectLoginWithOptions(externalCredentialType, token, displayname, null, onloginCallback);
		}

		[Token(Token = "0x6000181")]
		[Address(RVA = "0x1BE34D0", Offset = "0x1BDF4D0", Length = "0x160")]
		public unsafe void StartConnectLoginWithOptions(Epic.OnlineServices.Connect.LoginOptions connectLoginOptions, OnConnectLoginCallback onloginCallback)
		{
			// not recovered: Unmanaged memory load: [3CE17B0]
			object obj = 0;
			object obj2 = new object();
			object obj3 = obj2 + 16;
			obj3 = this;
			// not recovered: Method not found @1833880
			object obj4 = obj2 + 32;
			// not recovered: Unmanaged memory load: [connectLoginOptions @ X1 (Epic.OnlineServices.Connect.LoginOptions)+20]
			_ = 0;
			// not recovered: Unmanaged memory load: [connectLoginOptions @ X1 (Epic.OnlineServices.Connect.LoginOptions)+10]
			_ = 0;
			_ = connectLoginOptions.Credentials__BackingField;
			// not recovered: Method not found @1833880
			object obj5 = obj2 + 72;
			obj5 = onloginCallback;
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [3CD8890]
			object obj6 = 0;
			object obj7 = obj6;
			// not recovered: Unmanaged memory load: [v136 @ X0_v16+98]
			object obj8 = 0;
			// not recovered: Unmanaged memory load: [3CE17B8]
			object obj9 = 0;
			// not recovered: Unmanaged memory load: [3CE17C0]
			object obj10 = 0;
			// not recovered: Unmanaged memory load: [v81 @ X8_v7+38]
			ConnectInterface connectInterface = ((PlatformInterface)0).GetConnectInterface();
			Epic.OnlineServices.Connect.OnLoginCallback completionDelegate = new Epic.OnlineServices.Connect.OnLoginCallback(obj2, (IntPtr)obj10);
			connectInterface.Login(ref *(Epic.OnlineServices.Connect.LoginOptions*)(obj2 + 24), null, completionDelegate);
		}

		[Token(Token = "0x6000182")]
		[Address(RVA = "0x1BE3644", Offset = "0x1BDF644", Length = "0x184")]
		public unsafe void StartConnectLoginWithDeviceToken(string displayName, OnConnectLoginCallback onLoginCallback)
		{
			// not recovered: Unmanaged memory load: [3CD8890]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v57 @ X0_v4+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v59 @ X8_v6+38]
			ConnectInterface connectInterface = ((PlatformInterface)0).GetConnectInterface();
			Utf8String utf8String = displayName;
			// not recovered: Method not found @1833880
			UserLoginInfo value = default;
			UserLoginInfo? userLoginInfo = value;
			object obj5 = default;
			object obj4 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj5, 32));
			// not recovered: Method not found @1833880
			// not recovered: Method not found @1833880
			Epic.OnlineServices.Connect.Credentials? credentials = (Epic.OnlineServices.Connect.Credentials)0;
			object obj6 = (nint)(&obj5) | (nint)8;
			// not recovered: Method not found @1833880
			object obj7 = default;
			StartConnectLoginWithOptions((Epic.OnlineServices.Connect.LoginOptions)(&obj7), onLoginCallback);
		}

		[Token(Token = "0x6000183")]
		[Address(RVA = "0x1BE37C8", Offset = "0x1BDF7C8", Length = "0x14C")]
		public unsafe void ConnectTransferDeviceIDAccount(TransferDeviceIdAccountOptions options, object clientData, OnTransferDeviceIdAccountCallback completionDelegate = null)
		{
			// not recovered: Unmanaged memory load: [3CE17C8]
			object obj = 0;
			object obj2 = new object();
			object obj3 = obj2 + 16;
			obj3 = this;
			// not recovered: Method not found @1833880
			object obj4 = obj2 + 24;
			obj4 = completionDelegate;
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [3CD8890]
			object obj5 = 0;
			object obj6 = obj5;
			// not recovered: Unmanaged memory load: [v129 @ X0_v14+98]
			object obj7 = 0;
			// not recovered: Unmanaged memory load: [3CE17D0]
			object obj8 = 0;
			// not recovered: Unmanaged memory load: [3CE17D8]
			object obj9 = 0;
			// not recovered: Unmanaged memory load: [v78 @ X8_v7+38]
			ConnectInterface connectInterface = ((PlatformInterface)0).GetConnectInterface();
			OnTransferDeviceIdAccountCallback completionDelegate2 = new OnTransferDeviceIdAccountCallback(obj2, (IntPtr)obj9);
			connectInterface.TransferDeviceIdAccount(ref *(TransferDeviceIdAccountOptions*)options, clientData, completionDelegate2);
		}

		[Token(Token = "0x6000184")]
		[Address(RVA = "0x1BE391C", Offset = "0x1BDF91C", Length = "0xCC")]
		public void StartPersistentLogin(OnAuthLoginCallback onLoginCallback)
		{
			// not recovered: Unmanaged memory load: [3CE17E0]
			object obj = 0;
			object obj2 = new object();
			// not recovered: Unmanaged memory load: [3CE0F70]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [3CE17E8]
			object obj4 = 0;
			object obj5 = obj2 + 16;
			obj5 = onLoginCallback;
			// not recovered: Method not found @1833880
			OnAuthLoginCallback onLoginCallback2 = new OnAuthLoginCallback(obj2, (IntPtr)obj4);
			StartLoginWithLoginTypeAndToken(LoginCredentialType.PersistentAuth, null, null, onLoginCallback2);
		}

		[Token(Token = "0x6000185")]
		[Address(RVA = "0x1BE39F0", Offset = "0x1BDF9F0", Length = "0x11C")]
		public void StartLoginWithLoginTypeAndToken(LoginCredentialType loginType, string id, string token, OnAuthLoginCallback onLoginCallback)
		{
			if (loginType == LoginCredentialType.ExchangeCode && string.IsNullOrEmpty(token))
			{
				// not recovered: Unmanaged memory load: [3CE17F0]
				object message = 0;
				Debug.LogError(message);
				if (onLoginCallback != null)
				{
					// not recovered: Indirect call: onLoginCallback.invoke_impl (System.IntPtr) (should have been resolved before IL gen)
				}
			}
			else
			{
				StartLoginWithLoginTypeAndToken(loginType, ExternalCredentialType.Epic, id, token, onLoginCallback);
			}
		}

		[Token(Token = "0x6000186")]
		[Address(RVA = "0x1BE3B0C", Offset = "0x1BDFB0C", Length = "0xB8")]
		public unsafe void StartLoginWithLoginTypeAndToken(LoginCredentialType loginType, ExternalCredentialType externalCredentialType, string id, string token, OnAuthLoginCallback onLoginCallback)
		{
			Epic.OnlineServices.Auth.LoginOptions loginOptions = MakeLoginOptions(loginType, externalCredentialType, id, token);
			object obj = default;
			StartLoginWithLoginOptions((Epic.OnlineServices.Auth.LoginOptions)(&obj), onLoginCallback);
		}

		[Token(Token = "0x6000187")]
		[Address(RVA = "0x1BE3DB8", Offset = "0x1BDFDB8", Length = "0x204")]
		private void ConfigureAuthStatusCallback()
		{
			// not recovered: Unmanaged memory load: [3CD8890]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v147 @ X0_v6+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v55 @ X8_v4+18]
			bool flag = (nint)0 == 0;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [v147 @ X0_v6+98]
				object obj5 = 0;
				// not recovered: Unmanaged memory load: [v149 @ X8_v10+38]
				AuthInterface authInterface = ((PlatformInterface)0).GetAuthInterface();
				// not recovered: Unmanaged memory load: [3CE15C8]
				object obj6 = 0;
				object obj7 = obj6;
				// not recovered: Unmanaged memory load: [v174 @ X0_v12+98]
				object obj8 = 0;
				// not recovered: Unmanaged memory load: [v176 @ X8_v13+10]
				Epic.OnlineServices.Auth.OnLoginStatusChangedCallback notification = (Epic.OnlineServices.Auth.OnLoginStatusChangedCallback)0;
				// not recovered: Unmanaged memory load: [v176 @ X8_v13+10]
				bool flag2 = (nint)0 == 0;
				object obj9 = !flag2;
				if (obj9 == null)
				{
					// not recovered: Unmanaged memory load: [3CE1820]
					object obj10 = 0;
					object obj11 = default;
					Epic.OnlineServices.Auth.OnLoginStatusChangedCallback onLoginStatusChangedCallback = new Epic.OnlineServices.Auth.OnLoginStatusChangedCallback(obj8, (IntPtr)obj11);
					// not recovered: Unmanaged memory load: [3CE1830]
					obj11 = 0;
					object obj12 = obj6;
					// not recovered: Unmanaged memory load: [v199 @ X8_v26+98]
					object obj13 = 0;
					// not recovered: Unmanaged memory load: [v199 @ X8_v26+98]
					object obj14 = (nint)0 + (nint)16;
					// not recovered: Method not found @1833880
					notification = onLoginStatusChangedCallback;
				}
				Epic.OnlineServices.Auth.AddNotifyLoginStatusChangedOptions options = default;
				ulong aLong = authInterface.AddNotifyLoginStatusChanged(ref options, null, notification);
				// not recovered: Unmanaged memory load: [3CE1828]
				object obj15 = 0;
				object obj16 = default;
				NotifyEventHandle.RemoveDelegate aRemoveDelegate = new NotifyEventHandle.RemoveDelegate(this, (IntPtr)obj16);
				// not recovered: Unmanaged memory load: [3CE1810]
				obj16 = 0;
				// not recovered: Unmanaged memory load: [3CE1818]
				object obj17 = 0;
				NotifyEventHandle notifyEventHandle = new NotifyEventHandle(aLong, aRemoveDelegate);
				object obj18 = obj;
				// not recovered: Unmanaged memory load: [v215 @ X8_v22+98]
				object obj19 = 0;
				// not recovered: Unmanaged memory load: [v215 @ X8_v22+98]
				object obj20 = (nint)0 + (nint)24;
				// not recovered: Method not found @1833880
			}
		}

		[Token(Token = "0x6000188")]
		[Address(RVA = "0x1BE40F0", Offset = "0x1BE00F0", Length = "0x168")]
		private void ConfigureConnectStatusCallback()
		{
			// not recovered: Unmanaged memory load: [3CD8890]
			object obj = 0;
			EOSSingleton eOSSingleton = (EOSSingleton)obj;
			// not recovered: Unmanaged memory load: [v49 @ X0_v3 (PlayEveryWare.EpicOnlineServices.EOSManager+EOSSingleton)+98]
			object obj2 = 0;
			// not recovered: Unmanaged memory load: [v51 @ X8_v4+20]
			bool flag = (nint)0 == 0;
			object obj3 = !flag;
			if (obj3 == null)
			{
				ConnectInterface eOSConnectInterface = eOSSingleton.GetEOSConnectInterface();
				// not recovered: Unmanaged memory load: [3CE1850]
				object obj4 = 0;
				object obj5 = default;
				Epic.OnlineServices.Connect.OnLoginStatusChangedCallback notification = new Epic.OnlineServices.Connect.OnLoginStatusChangedCallback(this, (IntPtr)obj5);
				// not recovered: Unmanaged memory load: [3CE1840]
				obj5 = 0;
				Epic.OnlineServices.Connect.AddNotifyLoginStatusChangedOptions options = default;
				ulong aLong = eOSConnectInterface.AddNotifyLoginStatusChanged(ref options, null, notification);
				// not recovered: Unmanaged memory load: [3CE1828]
				object obj6 = 0;
				object obj7 = default;
				NotifyEventHandle.RemoveDelegate aRemoveDelegate = new NotifyEventHandle.RemoveDelegate(this, (IntPtr)obj7);
				// not recovered: Unmanaged memory load: [3CE1848]
				obj7 = 0;
				// not recovered: Unmanaged memory load: [3CE1818]
				object obj8 = 0;
				NotifyEventHandle notifyEventHandle = new NotifyEventHandle(aLong, aRemoveDelegate);
				object obj9 = obj;
				// not recovered: Unmanaged memory load: [v142 @ X8_v18+98]
				object obj10 = 0;
				// not recovered: Unmanaged memory load: [v142 @ X8_v18+98]
				object obj11 = (nint)0 + (nint)32;
				// not recovered: Method not found @1833880
			}
		}

		[Token(Token = "0x6000189")]
		[Address(RVA = "0x1BE42B8", Offset = "0x1BE02B8", Length = "0x1C4")]
		private void ConfigureConnectExpirationCallback(Epic.OnlineServices.Connect.LoginOptions connectLoginOptions)
		{
			// not recovered: Unmanaged memory load: [3CE1858]
			object obj = 0;
			object obj2 = new object();
			object obj3 = obj2 + 24;
			// not recovered: Unmanaged memory load: [connectLoginOptions @ X1 (Epic.OnlineServices.Connect.LoginOptions)+20]
			_ = 0;
			// not recovered: Unmanaged memory load: [3CD8890]
			object obj4 = 0;
			_ = connectLoginOptions.Credentials__BackingField;
			// not recovered: Unmanaged memory load: [connectLoginOptions @ X1 (Epic.OnlineServices.Connect.LoginOptions)+10]
			_ = 0;
			// not recovered: Method not found @1833880
			object obj5 = obj2 + 64;
			obj5 = this;
			// not recovered: Method not found @1833880
			EOSSingleton eOSSingleton = (EOSSingleton)obj4;
			// not recovered: Unmanaged memory load: [v137 @ X0_v12 (PlayEveryWare.EpicOnlineServices.EOSManager+EOSSingleton)+98]
			object obj6 = 0;
			// not recovered: Unmanaged memory load: [v139 @ X8_v5+28]
			bool flag = (nint)0 == 0;
			object obj7 = !flag;
			if (obj7 == null)
			{
				ConnectInterface eOSConnectInterface = eOSSingleton.GetEOSConnectInterface();
				// not recovered: Unmanaged memory load: [3CDB100]
				object obj8 = 0;
				object obj9 = default;
				OnAuthExpirationCallback notification = new OnAuthExpirationCallback(obj2, (IntPtr)obj9);
				// not recovered: Unmanaged memory load: [3CE1860]
				obj9 = 0;
				AddNotifyAuthExpirationOptions options = default;
				ulong aLong = eOSConnectInterface.AddNotifyAuthExpiration(ref options, null, notification);
				// not recovered: Unmanaged memory load: [3CE1828]
				object obj10 = 0;
				object obj11 = default;
				NotifyEventHandle.RemoveDelegate aRemoveDelegate = new NotifyEventHandle.RemoveDelegate(obj2, (IntPtr)obj11);
				// not recovered: Unmanaged memory load: [3CE1868]
				obj11 = 0;
				// not recovered: Unmanaged memory load: [3CE1818]
				object obj12 = 0;
				NotifyEventHandle notifyEventHandle = new NotifyEventHandle(aLong, aRemoveDelegate);
				object obj13 = obj4;
				// not recovered: Unmanaged memory load: [v179 @ X8_v19+98]
				object obj14 = 0;
				// not recovered: Unmanaged memory load: [v179 @ X8_v19+98]
				object obj15 = (nint)0 + (nint)40;
				// not recovered: Method not found @1833880
			}
		}

		[Token(Token = "0x600018A")]
		[Address(RVA = "0x1BE3BC4", Offset = "0x1BDFBC4", Length = "0x1F4")]
		public unsafe void StartLoginWithLoginOptions(Epic.OnlineServices.Auth.LoginOptions loginOptions, OnAuthLoginCallback onLoginCallback)
		{
			// not recovered: Unmanaged memory load: [3CE17F8]
			object obj = 0;
			object obj2 = new object();
			object obj3 = obj2 + 16;
			obj3 = this;
			// not recovered: Method not found @1833880
			object obj4 = obj2 + 32;
			_ = loginOptions.ScopeFlags__BackingField;
			// not recovered: Unmanaged memory load: [loginOptions @ X1 (Epic.OnlineServices.Auth.LoginOptions)+20]
			_ = 0;
			// not recovered: Unmanaged memory load: [loginOptions @ X1 (Epic.OnlineServices.Auth.LoginOptions)+10]
			_ = 0;
			_ = loginOptions.Credentials__BackingField;
			// not recovered: Method not found @1833880
			object obj5 = obj2 + 88;
			obj5 = onLoginCallback;
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [3CD8890]
			object obj6 = 0;
			object obj7 = obj6;
			// not recovered: Unmanaged memory load: [v163 @ X0_v16+98]
			object obj8 = 0;
			// not recovered: Unmanaged memory load: [v104 @ X8_v7+38]
			AuthInterface authInterface = ((PlatformInterface)0).GetAuthInterface();
			EOSSingleton instance = Instance;
			object obj9 = obj6;
			// not recovered: Unmanaged memory load: [v186 @ X0_v24+98]
			object obj10 = 0;
			// not recovered: Unmanaged memory load: [v106 @ X8_v12+38]
			UIInterface uIInterface = ((PlatformInterface)0).GetUIInterface();
			// not recovered: Unmanaged memory load: [3CE1800]
			object obj11 = 0;
			// not recovered: Unmanaged memory load: [3CE1808]
			object obj12 = 0;
			SetDisplayPreferenceOptions options = default;
			Result result = uIInterface.SetDisplayPreference(ref options);
			Epic.OnlineServices.Auth.OnLoginCallback completionDelegate = new Epic.OnlineServices.Auth.OnLoginCallback(obj2, (IntPtr)obj12);
			authInterface.Login(ref *(Epic.OnlineServices.Auth.LoginOptions*)(obj2 + 24), null, completionDelegate);
		}

		[Token(Token = "0x600018B")]
		[Address(RVA = "0x1BE448C", Offset = "0x1BE048C", Length = "0x1E8")]
		public unsafe void SetPresenceRichTextForUser(EpicAccountId accountId, string richText)
		{
			// not recovered: Unmanaged memory load: [3CE1870]
			object obj = 0;
			PresenceInterface eOSPresenceInterface = GetEOSPresenceInterface();
			PresenceModification presenceModification = new PresenceModification();
			// not recovered: Method not found @1833880
			CreatePresenceModificationOptions options = default;
			Result result = eOSPresenceInterface.CreatePresenceModification(ref options, out var outPresenceModificationHandle);
			PresenceModificationSetStatusOptions options2 = default;
			Result result2 = outPresenceModificationHandle.SetStatus(ref options2);
			Utf8String utf8String = richText;
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [3CE15C8]
			object obj2 = 0;
			PresenceModificationSetRawRichTextOptions options3 = default;
			Result result3 = outPresenceModificationHandle.SetRawRichText(ref options3);
			// not recovered: Method not found @1833880
			SetPresenceOptions options4 = default;
			object obj3 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref options4, 8));
			// not recovered: Method not found @1833880
			object obj4 = obj2;
			// not recovered: Unmanaged memory load: [v164 @ X0_v26+98]
			object obj5 = 0;
			// not recovered: Unmanaged memory load: [v166 @ X8_v8+18]
			SetPresenceCompleteCallback completionDelegate = (SetPresenceCompleteCallback)0;
			// not recovered: Unmanaged memory load: [v166 @ X8_v8+18]
			bool flag = (nint)0 == 0;
			object obj6 = !flag;
			if (obj6 == null)
			{
				// not recovered: Unmanaged memory load: [3CE1878]
				object obj7 = 0;
				object obj8 = default;
				SetPresenceCompleteCallback setPresenceCompleteCallback = new SetPresenceCompleteCallback(obj5, (IntPtr)obj8);
				// not recovered: Unmanaged memory load: [3CE1880]
				obj8 = 0;
				object obj9 = obj2;
				// not recovered: Unmanaged memory load: [v190 @ X8_v12+98]
				object obj10 = 0;
				// not recovered: Unmanaged memory load: [v190 @ X8_v12+98]
				object obj11 = (nint)0 + (nint)24;
				// not recovered: Method not found @1833880
				completionDelegate = setPresenceCompleteCallback;
			}
			eOSPresenceInterface.SetPresence(ref options4, null, completionDelegate);
		}

		[Obsolete("StartLogout is deprecated and only logs out via the Auth interface. Use StartAuthLogout and/or StartConnectLogout instead.")]
		[Token(Token = "0x600018C")]
		[Address(RVA = "0x1BE46D4", Offset = "0x1BE06D4", Length = "0x4")]
		public void StartLogout(EpicAccountId accountId, Epic.OnlineServices.Auth.OnLogoutCallback onLogoutCallback)
		{
			StartAuthLogout(accountId, onLogoutCallback);
		}

		[Token(Token = "0x600018D")]
		[Address(RVA = "0x1BE46D8", Offset = "0x1BE06D8", Length = "0x160")]
		public void StartAuthLogout(EpicAccountId accountId, Epic.OnlineServices.Auth.OnLogoutCallback onLogoutCallback)
		{
			// not recovered: Unmanaged memory load: [3CE1888]
			object obj = 0;
			object obj2 = new object();
			object obj3 = obj2 + 16;
			obj3 = onLogoutCallback;
			// not recovered: Method not found @1833880
			object obj4 = obj2 + 24;
			obj4 = this;
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [3CD8890]
			object obj5 = 0;
			object obj6 = obj5;
			// not recovered: Unmanaged memory load: [v136 @ X0_v14+98]
			object obj7 = 0;
			// not recovered: Unmanaged memory load: [3CE15B8]
			object obj8 = 0;
			// not recovered: Unmanaged memory load: [3CE1890]
			object obj9 = 0;
			// not recovered: Unmanaged memory load: [v84 @ X8_v7+38]
			AuthInterface authInterface = ((PlatformInterface)0).GetAuthInterface();
			// not recovered: Method not found @1833880
			Epic.OnlineServices.Auth.OnLogoutCallback completionDelegate = new Epic.OnlineServices.Auth.OnLogoutCallback(obj2, (IntPtr)obj9);
			Epic.OnlineServices.Auth.LogoutOptions options = default;
			authInterface.Logout(ref options, null, completionDelegate);
		}

		[Token(Token = "0x600018E")]
		[Address(RVA = "0x1BE4840", Offset = "0x1BE0840", Length = "0x14C")]
		public void StartConnectLogout(ProductUserId productUserId, OnConnectLogoutCallback OnLogoutCallback)
		{
			// not recovered: Unmanaged memory load: [3CE1898]
			object obj = 0;
			object obj2 = new object();
			object obj3 = obj2 + 16;
			obj3 = OnLogoutCallback;
			// not recovered: Method not found @1833880
			// not recovered: Unmanaged memory load: [3CD8890]
			object obj4 = 0;
			object obj5 = obj4;
			// not recovered: Unmanaged memory load: [v131 @ X0_v11+98]
			object obj6 = 0;
			// not recovered: Unmanaged memory load: [3CE18A0]
			object obj7 = 0;
			// not recovered: Unmanaged memory load: [3CE18A8]
			object obj8 = 0;
			// not recovered: Unmanaged memory load: [v81 @ X8_v7+38]
			ConnectInterface connectInterface = ((PlatformInterface)0).GetConnectInterface();
			// not recovered: Method not found @1833880
			Epic.OnlineServices.Connect.OnLogoutCallback completionDelegate = new Epic.OnlineServices.Connect.OnLogoutCallback(obj2, (IntPtr)obj8);
			Epic.OnlineServices.Connect.LogoutOptions options = default;
			connectInterface.Logout(ref options, null, completionDelegate);
		}

		[Token(Token = "0x600018F")]
		[Address(RVA = "0x1BE4994", Offset = "0x1BE0994", Length = "0x16C")]
		public void RemovePersistentToken()
		{
			EOSSingleton instance = Instance;
			// not recovered: Unmanaged memory load: [3CD8890]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v103 @ X0_v9+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [3CE15C8]
			object obj4 = 0;
			// not recovered: Unmanaged memory load: [v83 @ X8_v8+38]
			AuthInterface authInterface = ((PlatformInterface)0).GetAuthInterface();
			object obj5 = obj4;
			// not recovered: Unmanaged memory load: [v137 @ X0_v13+98]
			object obj6 = 0;
			// not recovered: Unmanaged memory load: [v139 @ X8_v10+20]
			OnDeletePersistentAuthCallback completionDelegate = (OnDeletePersistentAuthCallback)0;
			// not recovered: Unmanaged memory load: [v139 @ X8_v10+20]
			bool flag = (nint)0 == 0;
			object obj7 = !flag;
			if (obj7 == null)
			{
				// not recovered: Unmanaged memory load: [3CE18B0]
				object obj8 = 0;
				object obj9 = default;
				OnDeletePersistentAuthCallback onDeletePersistentAuthCallback = new OnDeletePersistentAuthCallback(obj6, (IntPtr)obj9);
				// not recovered: Unmanaged memory load: [3CE18B8]
				obj9 = 0;
				object obj10 = obj4;
				// not recovered: Unmanaged memory load: [v158 @ X8_v14+98]
				object obj11 = 0;
				// not recovered: Unmanaged memory load: [v158 @ X8_v14+98]
				object obj12 = (nint)0 + (nint)32;
				// not recovered: Method not found @1833880
				completionDelegate = onDeletePersistentAuthCallback;
			}
			DeletePersistentAuthOptions options = default;
			authInterface.DeletePersistentAuth(ref options, null, completionDelegate);
		}

		[Token(Token = "0x6000190")]
		[Address(RVA = "0x1BDDD64", Offset = "0x1BD9D64", Length = "0x194")]
		public void Tick()
		{
			// not recovered: Unmanaged memory load: [3CD8778]
			object obj = 0;
			// not recovered: Unmanaged memory load: [3CD8890]
			object obj2 = 0;
			ExecuteQueuedMainThreadTasks();
			object obj3 = obj2;
			// not recovered: Unmanaged memory load: [v68 @ X0_v6+98]
			object obj4 = 0;
			// not recovered: Unmanaged memory load: [v70 @ X8_v7+38]
			if (!((Handle)0 != null))
			{
				return;
			}
			UpdateApplicationConstrainedState();
			float realtimeSinceStartup = Time.realtimeSinceStartup;
			object obj5 = obj2;
			// not recovered: Unmanaged memory load: [v171 @ X0_v13+98]
			object obj6 = 0;
			if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)realtimeSinceStartup) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj6))
			{
				UpdateNetworkStatus();
				float realtimeSinceStartup2 = Time.realtimeSinceStartup;
				object obj7 = obj2;
				// not recovered: Unmanaged memory load: [v197 @ X8_v22+98]
				object obj8 = 0;
				float num = realtimeSinceStartup2 + 0.5f;
				obj8 = num;
			}
			object obj9 = obj;
			// not recovered: Unmanaged memory load: [v190 @ X8_v12+98]
			object obj10 = 0;
			// not recovered: Unmanaged memory load: [v191 @ X8_v13+68]
			if ((nint)0 != 4)
			{
				object obj11 = obj2;
				// not recovered: Unmanaged memory load: [v209 @ X0_v17+98]
				object obj12 = 0;
				// not recovered: Unmanaged memory load: [v163 @ X8_v18+38]
				((PlatformInterface)0).Tick();
				object obj13 = obj;
				// not recovered: Unmanaged memory load: [v211 @ X8_v19+98]
				object obj14 = 0;
				// not recovered: Unmanaged memory load: [v133 @ X8_v20+68]
				if ((nint)0 == 3)
				{
					_ = 4;
				}
			}
		}

		[Token(Token = "0x6000191")]
		[Address(RVA = "0x1BDE34C", Offset = "0x1BDA34C", Length = "0x3A0")]
		public unsafe void OnShutdown()
		{
			// not recovered: Unmanaged memory load: [3CD8778]
			Epic.OnlineServices.Auth.OnLogoutCallback onLogoutCallback = (Epic.OnlineServices.Auth.OnLogoutCallback)0;
			nint num = (nint)onLogoutCallback;
			// not recovered: Unmanaged memory load: [v61 @ X0_v3 (Il2CppClass<Epic.OnlineServices.Auth.OnLogoutCallback>)+98]
			object obj = 0;
			// not recovered: Unmanaged memory load: [v63 @ X8_v4+40]
			bool flag = (nint)0 == 0;
			List<System.__Canon>.Enumerator enumerator = (List<System.__Canon>.Enumerator)0;
			Epic.OnlineServices.Auth.LogoutOptions logoutOptions = (Epic.OnlineServices.Auth.LogoutOptions)0;
			Epic.OnlineServices.Auth.LogoutOptions logoutOptions3 = default;
			Epic.OnlineServices.Auth.LogoutOptions logoutOptions2 = logoutOptions3;
			List<System.__Canon>.Enumerator enumerator2 = (List<System.__Canon>.Enumerator)0;
			if (flag)
			{
				goto IL_0448;
			}
			// not recovered: Unmanaged memory load: [v63 @ X8_v4+40]
			List<System.__Canon>.Enumerator enumerator3 = ((List<System.__Canon>)0).GetEnumerator();
			NullReferenceException ex = (NullReferenceException)(&enumerator2);
			while (enumerator2.MoveNext())
			{
				if (logoutOptions3 != (Epic.OnlineServices.Auth.LogoutOptions)(object)0)
				{
					// not recovered: Unmanaged memory load: [v99 @ stack_-88 (Epic.OnlineServices.Auth.LogoutOptions)+18]
					ex = (NullReferenceException)0;
					// not recovered: Indirect call: [v99 @ stack_-88 (Epic.OnlineServices.Auth.LogoutOptions)+18] (should have been resolved before IL gen)
					continue;
				}
				goto IL_03f2;
			}
			// not recovered: Method not found @277284C
			enumerator = (List<System.__Canon>.Enumerator)0;
			logoutOptions = (Epic.OnlineServices.Auth.LogoutOptions)0;
			logoutOptions2 = (Epic.OnlineServices.Auth.LogoutOptions)0;
			List<System.__Canon>.Enumerator enumerator4 = default;
			enumerator2 = enumerator4;
			object obj2 = 0;
			List<System.__Canon>.Enumerator enumerator5 = enumerator4;
			nint num2 = unchecked((nint)null);
			NullReferenceException ex2 = (NullReferenceException)(&enumerator2);
			NullReferenceException ex3 = (NullReferenceException)(&enumerator2);
			goto IL_0456;
			IL_0456:
			OutOfMemoryException ex5 = default;
			object obj4 = default;
			while (true)
			{
				// not recovered: Method not found @186C100
				object obj3;
				OutOfMemoryException ex4;
				if (num2 == 2)
				{
					// not recovered: Method not found @3AE3D70
					// not recovered: Method not found @3AE3D80
					logoutOptions2 = (Epic.OnlineServices.Auth.LogoutOptions)1;
					obj3 = obj2;
				}
				else
				{
					if (num2 != 1)
					{
						// not recovered: Method not found @15D4A5C
						ex4 = ex5;
						break;
					}
					// not recovered: Method not found @3AE3D70
					obj3 = obj4;
					// not recovered: Method not found @3AE3D80
					obj2 = obj4;
				}
				// not recovered: Method not found @277284C
				bool flag2 = obj3 == null;
				num2 = unchecked((nint)null);
				ex3 = ex2;
				if (flag2)
				{
					bool flag3 = logoutOptions2 == (Epic.OnlineServices.Auth.LogoutOptions)(object)0;
					object obj5 = !flag3;
					if (obj5 == null)
					{
						return;
					}
					continue;
				}
				OutOfMemoryException ex6 = new OutOfMemoryException();
				// not recovered: Method not found @15D4A5C
				num2 = unchecked((nint)null);
				ex4 = ex6;
				break;
			}
			// not recovered: Method not found @1924FDC
			// not recovered: Method not found @15D4904
			return;
			IL_03f2:
			NullReferenceException ex7 = new NullReferenceException();
			enumerator = (List<System.__Canon>.Enumerator)0;
			logoutOptions = (Epic.OnlineServices.Auth.LogoutOptions)0;
			logoutOptions2 = (Epic.OnlineServices.Auth.LogoutOptions)0;
			obj2 = 0;
			enumerator5 = enumerator4;
			num2 = unchecked((nint)null);
			ex2 = (NullReferenceException)(&enumerator2);
			NullReferenceException ex8 = new NullReferenceException();
			goto IL_0448;
			IL_0448:
			ex3 = new NullReferenceException();
			goto IL_0456;
		}

		[Token(Token = "0x6000192")]
		[Address(RVA = "0x1BE4D40", Offset = "0x1BE0D40", Length = "0x134")]
		public void OnApplicationShutdown()
		{
			bool flag = HasShutdown();
			bool flag2 = !flag;
			object obj = !flag2;
			if (obj == null)
			{
				// not recovered: Unmanaged memory load: [3CD8778]
				object obj2 = 0;
				object obj3 = obj2;
				// not recovered: Unmanaged memory load: [v74 @ X0_v5+98]
				object obj4 = 0;
				_ = 5;
				// not recovered: Unmanaged memory load: [3CD8890]
				object obj5 = 0;
				GC.Collect();
				GC.WaitForPendingFinalizers();
				EOSSingleton eOSSingleton = (EOSSingleton)obj5;
				// not recovered: Unmanaged memory load: [v63 @ X0_v14 (PlayEveryWare.EpicOnlineServices.EOSManager+EOSSingleton)+98]
				object obj6 = 0;
				// not recovered: Unmanaged memory load: [v103 @ X8_v10+38]
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [v103 @ X8_v10+38]
					((PlatformInterface)0).Release();
					eOSSingleton = (EOSSingleton)obj5;
				}
				// not recovered: Unmanaged memory load: [v63 @ X0_v14 (PlayEveryWare.EpicOnlineServices.EOSManager+EOSSingleton)+98]
				object obj7 = 0;
				// not recovered: Unmanaged memory load: [v116 @ X8_v13+32]
				if ((nint)0 != 0)
				{
					eOSSingleton.ShutdownPlatformInterface();
				}
				eOSSingleton.SetEOSPlatformInterface(null);
				object obj8 = obj2;
				// not recovered: Unmanaged memory load: [v118 @ X8_v15+98]
				object obj9 = 0;
				_ = 6;
			}
		}

		[Token(Token = "0x6000193")]
		[Address(RVA = "0x1BE4E74", Offset = "0x1BE0E74", Length = "0x94")]
		private void ShutdownPlatformInterface()
		{
			// not recovered: Unmanaged memory load: [3CD8890]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v43 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v57 @ X8_v5+31]
			if ((nint)0 != 0)
			{
				Result result = PlatformInterface.Shutdown();
				object obj4 = obj;
				// not recovered: Unmanaged memory load: [v65 @ X8_v9+98]
				obj3 = 0;
			}
			_ = 0;
		}

		[Token(Token = "0x6000194")]
		[Address(RVA = "0x1BE4F08", Offset = "0x1BE0F08", Length = "0x5C")]
		public ApplicationStatus GetEOSApplicationStatus()
		{
			// not recovered: Unmanaged memory load: [3CD8890]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v37 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v39 @ X8_v4+38]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v39 @ X8_v4+38]
				return ((PlatformInterface)0).GetApplicationStatus();
			}
			NullReferenceException ex = new NullReferenceException();
			return (ApplicationStatus)ex;
		}

		[Token(Token = "0x6000195")]
		[Address(RVA = "0x1BE4F64", Offset = "0x1BE0F64", Length = "0x84")]
		private void SetEOSApplicationStatus(ApplicationStatus newStatus)
		{
			ApplicationStatus eOSApplicationStatus = GetEOSApplicationStatus();
			if (eOSApplicationStatus != newStatus)
			{
				// not recovered: Unmanaged memory load: [3CD8890]
				object obj = 0;
				object obj2 = obj;
				// not recovered: Unmanaged memory load: [v73 @ X0_v4+98]
				object obj3 = 0;
				// not recovered: Unmanaged memory load: [v37 @ X8_v4+38]
				Result result = ((PlatformInterface)0).SetApplicationStatus(newStatus);
			}
		}

		[Token(Token = "0x6000196")]
		[Address(RVA = "0x1BE1E40", Offset = "0x1BDDE40", Length = "0xC4")]
		private void UpdateEOSApplicationStatus()
		{
			// not recovered: Unmanaged memory load: [3CD8890]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v48 @ X0_v4+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v50 @ X8_v6+38]
			if ((Handle)0 == null)
			{
				return;
			}
			// not recovered: Unmanaged memory load: [3CD8778]
			object obj4 = 0;
			EOSSingleton eOSSingleton = (EOSSingleton)obj4;
			// not recovered: Unmanaged memory load: [v61 @ X0_v8 (PlayEveryWare.EpicOnlineServices.EOSManager+EOSSingleton)+98]
			object obj5 = 0;
			// not recovered: Unmanaged memory load: [v89 @ X8_v8+6C]
			ApplicationStatus eOSApplicationStatus;
			if ((nint)0 != 0)
			{
				eOSApplicationStatus = ApplicationStatus.BackgroundSuspended;
			}
			else
			{
				// not recovered: Unmanaged memory load: [v89 @ X8_v8+6D]
				if ((nint)0 == 0)
				{
					return;
				}
				eOSApplicationStatus = ApplicationStatus.Foreground;
			}
			eOSSingleton.SetEOSApplicationStatus(eOSApplicationStatus);
		}

		[Token(Token = "0x6000197")]
		[Address(RVA = "0x1BDE134", Offset = "0x1BDA134", Length = "0x60")]
		public void OnApplicationPause(bool isPaused)
		{
			// not recovered: Unmanaged memory load: [3CD8778]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v43 @ X0_v3+98]
			object obj3 = 0;
		}

		[Token(Token = "0x6000198")]
		[Address(RVA = "0x1BDDFF4", Offset = "0x1BD9FF4", Length = "0x60")]
		public void OnApplicationFocus(bool hasFocus)
		{
			// not recovered: Unmanaged memory load: [3CD8778]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v43 @ X0_v3+98]
			object obj3 = 0;
		}

		[Token(Token = "0x6000199")]
		[Address(RVA = "0x1BE4FE8", Offset = "0x1BE0FE8", Length = "0x84")]
		public void OnApplicationConstrained(bool isConstrained, bool shouldUpdateEOSAppStatus)
		{
			// not recovered: Unmanaged memory load: [3CD8778]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v49 @ X0_v3+98]
			object obj3 = 0;
			if (shouldUpdateEOSAppStatus)
			{
				UpdateEOSApplicationStatus();
			}
		}

		[Token(Token = "0x600019A")]
		[Address(RVA = "0x1BE4B00", Offset = "0x1BE0B00", Length = "0x174")]
		private void UpdateApplicationConstrainedState()
		{
			// not recovered: Unmanaged memory load: [3CE0EF0]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v55 @ X8_v5+98]
			object obj3 = 0;
			if (obj3 == null)
			{
				return;
			}
			// not recovered: Unmanaged memory load: [3CD8778]
			object obj4 = 0;
			object obj5 = obj4;
			// not recovered: Unmanaged memory load: [v61 @ X0_v4+DC]
			object obj7;
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v61 @ X0_v4+98]
				object obj6 = 0;
				// not recovered: Unmanaged memory load: [v121 @ X8_v21+6E]
				obj7 = 0;
			}
			else
			{
				object obj8 = obj4;
				// not recovered: Unmanaged memory load: [v169 @ X8_v18+98]
				object obj9 = 0;
				// not recovered: Unmanaged memory load: [v167 @ X8_v19+6E]
				obj7 = 0;
			}
			object obj10 = obj;
			// not recovered: Unmanaged memory load: [v168 @ X8_v11+98]
			object obj11 = 0;
			object obj12 = obj11;
			object obj13 = obj12;
			// not recovered: Unmanaged memory load: [3CE14F8]
			object obj14 = 0;
			// not recovered: Unmanaged memory load: [v172 @ X8_v13+126]
			object obj15 = 0;
			// not recovered: Unmanaged memory load: [v172 @ X8_v13+126]
			if ((nint)0 == 0)
			{
				goto IL_0138;
			}
			// not recovered: Unmanaged memory load: [v172 @ X8_v13+90]
			object obj16 = (nint)0 + (nint)8;
			while (true)
			{
				// not recovered: Unmanaged memory load: [v217 @ X10_v8-8]
				if (0 == (nint)obj14)
				{
					break;
				}
				obj15--;
				obj16 += 16;
				if ((nint)obj15 != 1)
				{
					continue;
				}
				goto IL_0138;
			}
			object obj17 = obj16 + 9;
			object obj18 = obj13 + obj17;
			object obj19 = obj18 + 304;
			goto IL_01e8;
			IL_0138:
			// not recovered: Method not found @186D9C8
			goto IL_01e8;
			IL_01e8:
			// not recovered: Indirect call: [v242 @ X0_v7] (should have been resolved before IL gen)
			object obj21 = default;
			object obj20 = obj21 & 1;
			if (obj7 != obj20)
			{
				object obj22 = obj4;
				// not recovered: Unmanaged memory load: [v247 @ X9_v5+98]
				object obj23 = 0;
				UpdateEOSApplicationStatus();
			}
		}

		[Token(Token = "0x600019B")]
		[Address(RVA = "0x1BE4C74", Offset = "0x1BE0C74", Length = "0xCC")]
		private static void UpdateNetworkStatus()
		{
			while (true)
			{
				// not recovered: Unmanaged memory load: [3CE0EF0]
				object obj = 0;
				object obj2 = obj;
				// not recovered: Unmanaged memory load: [v43 @ X8_v7+98]
				object obj3 = 0;
				object obj4 = obj3;
				if (obj3 == null)
				{
					break;
				}
				object obj5 = obj4;
				// not recovered: Unmanaged memory load: [3CE14F8]
				object obj6 = 0;
				// not recovered: Unmanaged memory load: [v48 @ X8_v9+126]
				object obj7 = 0;
				// not recovered: Unmanaged memory load: [v48 @ X8_v9+126]
				if ((nint)0 != 0)
				{
					// not recovered: Unmanaged memory load: [v48 @ X8_v9+90]
					object obj8 = (nint)0 + (nint)8;
					while (true)
					{
						// not recovered: Unmanaged memory load: [v144 @ X10_v7-8]
						if (0 == (nint)obj6)
						{
							break;
						}
						obj7--;
						obj8 += 16;
						if ((nint)obj7 != 1)
						{
							continue;
						}
						goto IL_00a9;
					}
					object obj9 = obj8 + 12;
					object obj10 = obj5 + obj9;
					object obj11 = obj10 + 304;
					goto IL_0110;
				}
				goto IL_00a9;
				IL_00a9:
				// not recovered: Method not found @186D9C8
				goto IL_0110;
				IL_0110:
				// not recovered: Indirect jump: [v160 @ X0_v3] (should have been resolved before IL gen)
			}
		}

		[Token(Token = "0x600019C")]
		[Address(RVA = "0x1BE506C", Offset = "0x1BE106C", Length = "0x58")]
		public PlatformInterface GetEOSPlatformInterface()
		{
			// not recovered: Unmanaged memory load: [3CD8890]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v40 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v42 @ X8_v4+38]
			return (PlatformInterface)0;
		}

		[Token(Token = "0x600019D")]
		[Address(RVA = "0x1BE1D90", Offset = "0x1BDDD90", Length = "0xB0")]
		private void SetEOSPlatformInterface(PlatformInterface platformInterface)
		{
			// not recovered: Unmanaged memory load: [3CD8890]
			object obj = 0;
			if (platformInterface != null)
			{
				// not recovered: Unmanaged memory load: [3CD8778]
				object obj2 = 0;
				object obj3 = obj2;
				// not recovered: Unmanaged memory load: [v58 @ X0_v12+98]
				object obj4 = 0;
				_ = 2;
			}
			object obj5 = obj;
			// not recovered: Unmanaged memory load: [v69 @ X0_v6+98]
			object obj6 = 0;
			// not recovered: Unmanaged memory load: [v69 @ X0_v6+98]
			object obj7 = (nint)0 + (nint)56;
			// not recovered: Method not found @1833880
		}

		[Token(Token = "0x600019E")]
		[Address(RVA = "0x1BE50C4", Offset = "0x1BE10C4", Length = "0x100")]
		private static void AddAllAssembliesInCurrentDomain(List<Assembly> list)
		{
			AppDomain currentDomain = AppDomain.CurrentDomain;
			if (currentDomain != null)
			{
				Assembly[] assemblies = currentDomain.GetAssemblies();
				if (assemblies != null)
				{
					if (assemblies.Length < 1)
					{
						return;
					}
					object obj = assemblies.Length & 0xFFFFFFFFL;
					// not recovered: Unmanaged memory load: [3CE18C8]
					object obj2 = 0;
					object obj3 = assemblies + 32;
					object obj4 = 0;
					while (true)
					{
						bool flag = System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj4) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj);
						object obj5 = !flag;
						if (obj5 != null)
						{
							break;
						}
						if (list != null)
						{
							Assembly[] items = list._items;
							object obj6 = obj2;
							int version = list._version + 1;
							list._version = version;
							if (list._items != null)
							{
								bool flag2 = list._size < items.Length;
								object obj7 = !flag2;
								if (obj7 == null)
								{
									int size = list._size + 1;
									list._size = size;
									bool flag3 = list._size < items.Length;
									object obj8 = !flag3;
									if (obj8 != null)
									{
										break;
									}
									object obj9 = list._items + list._size;
									object obj10 = obj9 + 32;
									// not recovered: Unmanaged memory load: [v59 @ X23_v5+v61 @ X21_v6*8]
									obj10 = 0;
									// not recovered: Method not found @1833880
								}
								else
								{
									// not recovered: Unmanaged memory load: [v53 @ X9_v5+38]
									object obj11 = 0;
									// not recovered: Unmanaged memory load: [v59 @ X23_v5+v61 @ X21_v6*8]
									((List<System.__Canon>)(object)list).AddWithResize((System.__Canon)0);
								}
								obj = assemblies.Length;
								obj4++;
								if ((nint)obj4 >= assemblies.Length)
								{
									return;
								}
								continue;
							}
						}
						goto IL_0223;
					}
					goto IL_0231;
				}
			}
			goto IL_0223;
			IL_0223:
			NullReferenceException ex = new NullReferenceException();
			goto IL_0231;
			IL_0231:
			throw new IndexOutOfRangeException();
		}

		[Token(Token = "0x600019F")]
		[Address(RVA = "0x1BE51C4", Offset = "0x1BE11C4", Length = "0x108")]
		public static DLLHandle LoadDynamicLibrary(string libraryName)
		{
			// not recovered: Unmanaged memory load: [3CD8890]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v47 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v49 @ X8_v4+40]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v49 @ X8_v4+40]
				if (((Dictionary<System.__Canon, System.__Canon>)0).ContainsKey((System.__Canon)(object)libraryName))
				{
					object obj4 = obj;
					// not recovered: Unmanaged memory load: [v76 @ X8_v11+98]
					object obj5 = 0;
					// not recovered: Unmanaged memory load: [v69 @ X8_v12+40]
					if ((nint)0 != 0)
					{
						// not recovered: Unmanaged memory load: [v69 @ X8_v12+40]
						return (DLLHandle)(object)((Dictionary<System.__Canon, System.__Canon>)0)[(System.__Canon)(object)libraryName];
					}
				}
				else
				{
					DLLHandle dLLHandle = DLLHandle.LoadDynamicLibrary(libraryName);
					object obj6 = obj;
					// not recovered: Unmanaged memory load: [v108 @ X8_v8+98]
					object obj7 = 0;
					// not recovered: Unmanaged memory load: [v109 @ X8_v9+40]
					if ((nint)0 != 0)
					{
						// not recovered: Unmanaged memory load: [v109 @ X8_v9+40]
						((Dictionary<System.__Canon, System.__Canon>)0)[(System.__Canon)(object)libraryName] = (System.__Canon)(object)dLLHandle;
						return dLLHandle;
					}
				}
			}
			return (DLLHandle)(object)new NullReferenceException();
		}

		[Token(Token = "0x60001A0")]
		[Address(RVA = "0x1BE52CC", Offset = "0x1BE12CC", Length = "0x1F8")]
		public unsafe static void UnloadAllLibraries()
		{
			// not recovered: Unmanaged memory load: [3CD8890]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v54 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v56 @ X8_v4+40]
			Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator2 = default;
			object obj5 = default;
			object obj6 = default;
			NullReferenceException ex = default;
			NullReferenceException ex2;
			object obj7 = default;
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [3CE18F0]
				object obj4 = 0;
				// not recovered: Unmanaged memory load: [v56 @ X8_v4+40]
				Dictionary<System.__Canon, System.__Canon>.Enumerator enumerator = ((Dictionary<System.__Canon, System.__Canon>)0).GetEnumerator();
				SafeHandle safeHandle = default;
				while (enumerator2.MoveNext())
				{
					if (safeHandle != null)
					{
						safeHandle.Dispose();
						continue;
					}
					goto IL_017b;
				}
				// not recovered: Method not found @27AFA94
				obj5 = 0;
				obj6 = 0;
				ex = (NullReferenceException)(&enumerator2);
				obj7 = 0;
				ex2 = (NullReferenceException)(&enumerator2);
				goto IL_00a6;
			}
			goto IL_01ac;
			IL_01ac:
			ex2 = new NullReferenceException();
			goto IL_01ba;
			IL_01ba:
			// not recovered: Method not found @186C100
			object obj8;
			OutOfMemoryException ex3;
			if ((nint)obj7 == 2)
			{
				// not recovered: Method not found @3AE3D70
				// not recovered: Method not found @3AE3D80
				obj5 = 1;
				obj8 = obj6;
			}
			else
			{
				bool flag = (nint)obj7 != 1;
				OutOfMemoryException ex4 = default;
				ex3 = ex4;
				if (flag)
				{
					goto IL_02fd;
				}
				// not recovered: Method not found @3AE3D70
				object obj9 = default;
				obj8 = obj9;
				// not recovered: Method not found @3AE3D80
				obj6 = obj9;
			}
			// not recovered: Method not found @27AFA94
			bool flag2 = obj8 == null;
			obj7 = 0;
			ex2 = ex;
			if (flag2)
			{
				goto IL_00a6;
			}
			OutOfMemoryException ex5 = new OutOfMemoryException();
			obj7 = 0;
			ex3 = ex5;
			goto IL_02fd;
			IL_00a6:
			bool flag3 = obj5 == null;
			object obj10 = !flag3;
			if (obj10 == null)
			{
				object obj11 = obj;
				// not recovered: Unmanaged memory load: [v236 @ X8_v12+98]
				object obj12 = 0;
				// not recovered: Unmanaged memory load: [v127 @ X8_v13+40]
				if ((nint)0 != 0)
				{
					// not recovered: Method not found @26BF84C
					Dictionary<System.__Canon, System.__Canon> dictionary = new Dictionary<System.__Canon, System.__Canon>();
					object obj13 = obj;
					// not recovered: Unmanaged memory load: [v286 @ X8_v14+98]
					object obj14 = 0;
					// not recovered: Unmanaged memory load: [v286 @ X8_v14+98]
					object obj15 = (nint)0 + (nint)64;
					// not recovered: Method not found @1833880
					GC.Collect();
					GC.WaitForPendingFinalizers();
					return;
				}
				goto IL_01ac;
			}
			goto IL_01ba;
			IL_02fd:
			// not recovered: Method not found @15D4A28
			// not recovered: Method not found @1924FDC
			// not recovered: Method not found @15D4904
			return;
			IL_017b:
			NullReferenceException ex6 = new NullReferenceException();
			obj5 = 0;
			obj6 = 0;
			ex = (NullReferenceException)(&enumerator2);
			obj7 = 0;
			goto IL_01ac;
		}

		[Token(Token = "0x60001A1")]
		[Address(RVA = "0x1BE54C4", Offset = "0x1BE14C4", Length = "0x4")]
		public static void LoadDelegatesWithEOSBindingAPI()
		{
		}

		[Token(Token = "0x60001A2")]
		[Address(RVA = "0x1BE54C8", Offset = "0x1BE14C8", Length = "0x4")]
		private static void ForceUnloadEOSLibrary()
		{
		}

		[Token(Token = "0x60001A3")]
		[Address(RVA = "0x1BE1D8C", Offset = "0x1BDDD8C", Length = "0x4")]
		public static void LoadEOSLibraries()
		{
		}

		[Token(Token = "0x60001A4")]
		[Address(RVA = "0x1BE54CC", Offset = "0x1BE14CC", Length = "0x60")]
		public AuthInterface GetEOSAuthInterface()
		{
			// not recovered: Unmanaged memory load: [3CD8890]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v37 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v39 @ X8_v4+38]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v39 @ X8_v4+38]
				return ((PlatformInterface)0).GetAuthInterface();
			}
			// not recovered: Unmanaged memory load: [v39 @ X8_v4+38]
			return (AuthInterface)0;
		}

		[Token(Token = "0x60001A5")]
		[Address(RVA = "0x1BE552C", Offset = "0x1BE152C", Length = "0x60")]
		public AchievementsInterface GetEOSAchievementInterface()
		{
			// not recovered: Unmanaged memory load: [3CD8890]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v37 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v39 @ X8_v4+38]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v39 @ X8_v4+38]
				return ((PlatformInterface)0).GetAchievementsInterface();
			}
			// not recovered: Unmanaged memory load: [v39 @ X8_v4+38]
			return (AchievementsInterface)0;
		}

		[Token(Token = "0x60001A6")]
		[Address(RVA = "0x1BE4258", Offset = "0x1BE0258", Length = "0x60")]
		public ConnectInterface GetEOSConnectInterface()
		{
			// not recovered: Unmanaged memory load: [3CD8890]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v37 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v39 @ X8_v4+38]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v39 @ X8_v4+38]
				return ((PlatformInterface)0).GetConnectInterface();
			}
			// not recovered: Unmanaged memory load: [v39 @ X8_v4+38]
			return (ConnectInterface)0;
		}

		[Token(Token = "0x60001A7")]
		[Address(RVA = "0x1BE558C", Offset = "0x1BE158C", Length = "0x60")]
		public EcomInterface GetEOSEcomInterface()
		{
			// not recovered: Unmanaged memory load: [3CD8890]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v37 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v39 @ X8_v4+38]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v39 @ X8_v4+38]
				return ((PlatformInterface)0).GetEcomInterface();
			}
			// not recovered: Unmanaged memory load: [v39 @ X8_v4+38]
			return (EcomInterface)0;
		}

		[Token(Token = "0x60001A8")]
		[Address(RVA = "0x1BE55EC", Offset = "0x1BE15EC", Length = "0x60")]
		public FriendsInterface GetEOSFriendsInterface()
		{
			// not recovered: Unmanaged memory load: [3CD8890]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v37 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v39 @ X8_v4+38]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v39 @ X8_v4+38]
				return ((PlatformInterface)0).GetFriendsInterface();
			}
			// not recovered: Unmanaged memory load: [v39 @ X8_v4+38]
			return (FriendsInterface)0;
		}

		[Token(Token = "0x60001A9")]
		[Address(RVA = "0x1BE564C", Offset = "0x1BE164C", Length = "0x60")]
		public LeaderboardsInterface GetEOSLeaderboardsInterface()
		{
			// not recovered: Unmanaged memory load: [3CD8890]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v37 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v39 @ X8_v4+38]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v39 @ X8_v4+38]
				return ((PlatformInterface)0).GetLeaderboardsInterface();
			}
			// not recovered: Unmanaged memory load: [v39 @ X8_v4+38]
			return (LeaderboardsInterface)0;
		}

		[Token(Token = "0x60001AA")]
		[Address(RVA = "0x1BE56AC", Offset = "0x1BE16AC", Length = "0x60")]
		public LobbyInterface GetEOSLobbyInterface()
		{
			// not recovered: Unmanaged memory load: [3CD8890]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v37 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v39 @ X8_v4+38]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v39 @ X8_v4+38]
				return ((PlatformInterface)0).GetLobbyInterface();
			}
			// not recovered: Unmanaged memory load: [v39 @ X8_v4+38]
			return (LobbyInterface)0;
		}

		[Token(Token = "0x60001AB")]
		[Address(RVA = "0x1BE570C", Offset = "0x1BE170C", Length = "0x60")]
		public MetricsInterface GetEOSMetricsInterface()
		{
			// not recovered: Unmanaged memory load: [3CD8890]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v37 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v39 @ X8_v4+38]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v39 @ X8_v4+38]
				return ((PlatformInterface)0).GetMetricsInterface();
			}
			// not recovered: Unmanaged memory load: [v39 @ X8_v4+38]
			return (MetricsInterface)0;
		}

		[Token(Token = "0x60001AC")]
		[Address(RVA = "0x1BE576C", Offset = "0x1BE176C", Length = "0x60")]
		public ModsInterface GetEOSModsInterface()
		{
			// not recovered: Unmanaged memory load: [3CD8890]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v37 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v39 @ X8_v4+38]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v39 @ X8_v4+38]
				return ((PlatformInterface)0).GetModsInterface();
			}
			// not recovered: Unmanaged memory load: [v39 @ X8_v4+38]
			return (ModsInterface)0;
		}

		[Token(Token = "0x60001AD")]
		[Address(RVA = "0x1BE57CC", Offset = "0x1BE17CC", Length = "0x60")]
		public P2PInterface GetEOSP2PInterface()
		{
			// not recovered: Unmanaged memory load: [3CD8890]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v37 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v39 @ X8_v4+38]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v39 @ X8_v4+38]
				return ((PlatformInterface)0).GetP2PInterface();
			}
			// not recovered: Unmanaged memory load: [v39 @ X8_v4+38]
			return (P2PInterface)0;
		}

		[Token(Token = "0x60001AE")]
		[Address(RVA = "0x1BE582C", Offset = "0x1BE182C", Length = "0xC0")]
		public PlayerDataStorageInterface GetPlayerDataStorageInterface()
		{
			// not recovered: Unmanaged memory load: [3CD8890]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v37 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v39 @ X8_v4+38]
			PlayerDataStorageInterface playerDataStorageInterface = ((PlatformInterface)0).GetPlayerDataStorageInterface();
			bool flag = playerDataStorageInterface == null;
			bool flag2 = !flag;
			object obj4 = !flag2;
			if (obj4 == null)
			{
				return playerDataStorageInterface;
			}
			// not recovered: Unmanaged memory load: [3CD4FE8]
			object obj5 = 0;
			string message = default;
			Exception ex = new Exception(message);
			// not recovered: Method not found @18338E0
			// not recovered: Method not found @18338E0
			return (PlayerDataStorageInterface)(object)new ArgumentNullException();
		}

		[Token(Token = "0x60001AF")]
		[Address(RVA = "0x1BE4674", Offset = "0x1BE0674", Length = "0x60")]
		public PresenceInterface GetEOSPresenceInterface()
		{
			// not recovered: Unmanaged memory load: [3CD8890]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v37 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v39 @ X8_v4+38]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v39 @ X8_v4+38]
				return ((PlatformInterface)0).GetPresenceInterface();
			}
			// not recovered: Unmanaged memory load: [v39 @ X8_v4+38]
			return (PresenceInterface)0;
		}

		[Token(Token = "0x60001B0")]
		[Address(RVA = "0x1BE58EC", Offset = "0x1BE18EC", Length = "0x60")]
		public RTCInterface GetEOSRTCInterface()
		{
			// not recovered: Unmanaged memory load: [3CD8890]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v37 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v39 @ X8_v4+38]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v39 @ X8_v4+38]
				return ((PlatformInterface)0).GetRTCInterface();
			}
			// not recovered: Unmanaged memory load: [v39 @ X8_v4+38]
			return (RTCInterface)0;
		}

		[Token(Token = "0x60001B1")]
		[Address(RVA = "0x1BE594C", Offset = "0x1BE194C", Length = "0x60")]
		public SessionsInterface GetEOSSessionsInterface()
		{
			// not recovered: Unmanaged memory load: [3CD8890]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v37 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v39 @ X8_v4+38]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v39 @ X8_v4+38]
				return ((PlatformInterface)0).GetSessionsInterface();
			}
			// not recovered: Unmanaged memory load: [v39 @ X8_v4+38]
			return (SessionsInterface)0;
		}

		[Token(Token = "0x60001B2")]
		[Address(RVA = "0x1BE59AC", Offset = "0x1BE19AC", Length = "0x60")]
		public StatsInterface GetEOSStatsInterface()
		{
			// not recovered: Unmanaged memory load: [3CD8890]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v37 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v39 @ X8_v4+38]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v39 @ X8_v4+38]
				return ((PlatformInterface)0).GetStatsInterface();
			}
			// not recovered: Unmanaged memory load: [v39 @ X8_v4+38]
			return (StatsInterface)0;
		}

		[Token(Token = "0x60001B3")]
		[Address(RVA = "0x1BE5A0C", Offset = "0x1BE1A0C", Length = "0x60")]
		public TitleStorageInterface GetEOSTitleStorageInterface()
		{
			// not recovered: Unmanaged memory load: [3CD8890]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v37 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v39 @ X8_v4+38]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v39 @ X8_v4+38]
				return ((PlatformInterface)0).GetTitleStorageInterface();
			}
			// not recovered: Unmanaged memory load: [v39 @ X8_v4+38]
			return (TitleStorageInterface)0;
		}

		[Token(Token = "0x60001B4")]
		[Address(RVA = "0x1BE11C8", Offset = "0x1BDD1C8", Length = "0x60")]
		public UIInterface GetEOSUIInterface()
		{
			// not recovered: Unmanaged memory load: [3CD8890]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v37 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v39 @ X8_v4+38]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v39 @ X8_v4+38]
				return ((PlatformInterface)0).GetUIInterface();
			}
			// not recovered: Unmanaged memory load: [v39 @ X8_v4+38]
			return (UIInterface)0;
		}

		[Token(Token = "0x60001B5")]
		[Address(RVA = "0x1BE5A6C", Offset = "0x1BE1A6C", Length = "0x60")]
		public UserInfoInterface GetEOSUserInfoInterface()
		{
			// not recovered: Unmanaged memory load: [3CD8890]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v37 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v39 @ X8_v4+38]
			if ((nint)0 != 0)
			{
				// not recovered: Unmanaged memory load: [v39 @ X8_v4+38]
				return ((PlatformInterface)0).GetUserInfoInterface();
			}
			// not recovered: Unmanaged memory load: [v39 @ X8_v4+38]
			return (UserInfoInterface)0;
		}

		[Token(Token = "0x60001B6")]
		[Address(RVA = "0x1BDD92C", Offset = "0x1BD992C", Length = "0x8")]
		public EOSSingleton()
		{
		}

		[Token(Token = "0x60001B7")]
		[Address(RVA = "0x1BE5ACC", Offset = "0x1BE1ACC", Length = "0xB4")]
		static EOSSingleton()
		{
			// not recovered: Unmanaged memory load: [3CD8890]
			object obj = 0;
			// not recovered: Unmanaged memory load: [3CE18F0]
			object obj2 = 0;
			object obj3 = obj;
			// not recovered: Unmanaged memory load: [v44 @ X8_v3+98]
			object obj4 = 0;
			obj4 = 0;
			object obj5 = obj;
			// not recovered: Unmanaged memory load: [v47 @ X8_v5+98]
			object obj6 = 0;
			_ = 1;
			Dictionary<System.__Canon, System.__Canon> dictionary = new Dictionary<System.__Canon, System.__Canon>();
			object obj7 = obj;
			// not recovered: Unmanaged memory load: [v58 @ X8_v7+98]
			object obj8 = 0;
			// not recovered: Unmanaged memory load: [v58 @ X8_v7+98]
			object obj9 = (nint)0 + (nint)64;
			// not recovered: Method not found @1833880
		}
	}

	[CompilerGenerated]
	[Token(Token = "0x2000060")]
	private sealed class _003CRestoreOverlayAfterDelay_003Ed__54 : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x400011B")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x400011C")]
		[Cpp2ILInjected.FieldOffset(Offset = "0x18")]
		private object _003C_003E2__current;

		[Token(Token = "0x17000022")]
		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			[Token(Token = "0x60001DF")]
			[Address(RVA = "0x1BE6F4C", Offset = "0x1BE2F4C", Length = "0x8")]
			get
			{
				return _003C_003E2__current;
			}
		}

		[Token(Token = "0x17000023")]
		object IEnumerator.Current
		{
			[DebuggerHidden]
			[Token(Token = "0x60001E1")]
			[Address(RVA = "0x1BE6F8C", Offset = "0x1BE2F8C", Length = "0x8")]
			get
			{
				return _003C_003E2__current;
			}
		}

		[DebuggerHidden]
		[Token(Token = "0x60001DC")]
		[Address(RVA = "0x1BDE0AC", Offset = "0x1BDA0AC", Length = "0x28")]
		public _003CRestoreOverlayAfterDelay_003Ed__54(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		[Token(Token = "0x60001DD")]
		[Address(RVA = "0x1BE6E0C", Offset = "0x1BE2E0C", Length = "0x4")]
		void IDisposable.Dispose()
		{
		}

		[Token(Token = "0x60001DE")]
		[Address(RVA = "0x1BE6E10", Offset = "0x1BE2E10", Length = "0x13C")]
		private bool MoveNext()
		{
			bool result;
			if (_003C_003E1__state <= 1)
			{
				if (_003C_003E1__state != 0)
				{
					bool flag = _003C_003E1__state != 1;
					result = false;
					if (!flag)
					{
						object obj = this + 24;
						obj = 0;
						_ = 4294967295L;
						// not recovered: Method not found @1833880
						object obj2 = 2;
						goto IL_01b8;
					}
				}
				else
				{
					object obj3 = this + 24;
					obj3 = 0;
					_ = 4294967295L;
					// not recovered: Method not found @1833880
					_ = 1;
					result = true;
				}
			}
			else
			{
				if (_003C_003E1__state == 2)
				{
					object obj = this + 24;
					obj = 0;
					_ = 4294967295L;
					// not recovered: Method not found @1833880
					object obj2 = 3;
					goto IL_01b8;
				}
				bool flag2 = _003C_003E1__state != 3;
				result = false;
				if (!flag2)
				{
					// not recovered: Unmanaged memory load: [3CD8778]
					object obj4 = 0;
					_003C_003E1__state = -1;
					object obj5 = obj4;
					// not recovered: Unmanaged memory load: [v158 @ X0_v10+98]
					object obj6 = 0;
					_ = 0;
					// not recovered: Unmanaged memory load: [v158 @ X0_v10+98]
					object obj7 = 0;
					object obj8 = obj7;
					if (obj7 != null)
					{
						// not recovered: Indirect call: [v95 @ X9_v2+18] (should have been resolved before IL gen)
						obj5 = obj4;
						// not recovered: Unmanaged memory load: [v158 @ X0_v10+98]
						obj7 = 0;
					}
					_ = 0;
					// not recovered: Unmanaged memory load: [v158 @ X0_v10+98]
					object obj9 = (nint)0 + (nint)80;
					// not recovered: Method not found @1833880
					result = false;
				}
			}
			goto IL_01b3;
			IL_01b8:
			result = true;
			goto IL_01b3;
			IL_01b3:
			return result;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		[Token(Token = "0x60001E0")]
		[Address(RVA = "0x1BE6F54", Offset = "0x1BE2F54", Length = "0x38")]
		void IEnumerator.Reset()
		{
			// not recovered: Method not found @18338E0
			NotSupportedException ex = new NotSupportedException();
			// not recovered: Method not found @18338E0
			throw new ArgumentNullException();
		}
	}

	[Token(Token = "0x40000C4")]
	[Cpp2ILInjected.FieldOffset(Offset = "0x20")]
	public bool ShouldShutdownOnApplicationQuit = true;

	[CompilerGenerated]
	[Token(Token = "0x40000C5")]
	private static OnOverlayOccludedChangedDelegate m_OnOverlayOccludedChanged;

	[CompilerGenerated]
	[Token(Token = "0x40000C6")]
	private static OnAuthLoginCallback m_OnAuthLogin;

	[CompilerGenerated]
	[Token(Token = "0x40000C7")]
	private static OnAuthLogoutCallback m_OnAuthLogout;

	[CompilerGenerated]
	[Token(Token = "0x40000C8")]
	private static OnConnectLoginCallback m_OnConnectLogin;

	[CompilerGenerated]
	[Token(Token = "0x40000C9")]
	private static OnConnectLogoutCallback m_OnConnectLogout;

	[Token(Token = "0x40000CA")]
	public static Func<Task<UserLoginInfo>> GetUserLoginInfo;

	[Token(Token = "0x40000CB")]
	private static List<EpicAccountId> loggedInAccountIDs;

	[Token(Token = "0x40000CC")]
	private static Dictionary<Type, IEOSSubManager> s_subManagers;

	[Token(Token = "0x40000CD")]
	private static List<Action> s_onApplicationShutdownCallbacks;

	[Token(Token = "0x40000CE")]
	private static bool s_isOverlayVisible;

	[Token(Token = "0x40000CF")]
	private static bool s_isOverlayOccluded;

	[Token(Token = "0x40000D0")]
	private static bool s_DoesOverlayHaveExcusiveInput;

	[Token(Token = "0x40000D1")]
	private static Coroutine s_restoreOverlayCoroutine;

	[Token(Token = "0x40000D2")]
	private static Dictionary<LogCategory, LogLevel> logLevels;

	[Token(Token = "0x40000D3")]
	private static EOSManager s_EOSManagerInstance;

	[Token(Token = "0x40000D4")]
	private static EOSState s_state;

	[Token(Token = "0x40000D5")]
	private static bool s_isPaused;

	[Token(Token = "0x40000D6")]
	private static bool s_hasFocus;

	[Token(Token = "0x40000D7")]
	private static bool s_isConstrained;

	[Token(Token = "0x40000D8")]
	private static EOSSingleton s_instance;

	[Token(Token = "0x40000D9")]
	private static List<Action> s_enqueuedTasks;

	[Token(Token = "0x40000DA")]
	private static object s_enqueuedTasksLock;

	[Token(Token = "0x1700001E")]
	public static bool ApplicationIsPaused
	{
		[Token(Token = "0x6000121")]
		[Address(RVA = "0x1BDD824", Offset = "0x1BD9824", Length = "0x58")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD8778]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v40 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v42 @ X8_v4+6C]
			return false;
		}
	}

	[Token(Token = "0x1700001F")]
	public static bool ApplicationHasFocus
	{
		[Token(Token = "0x6000122")]
		[Address(RVA = "0x1BDD87C", Offset = "0x1BD987C", Length = "0x58")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD8778]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v40 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v42 @ X8_v4+6D]
			return false;
		}
	}

	[Token(Token = "0x17000020")]
	public static bool ApplicationIsConstrained
	{
		[Token(Token = "0x6000123")]
		[Address(RVA = "0x1BDD8D4", Offset = "0x1BD98D4", Length = "0x58")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD8778]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v40 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v42 @ X8_v4+6E]
			return false;
		}
	}

	[Token(Token = "0x17000021")]
	public static EOSSingleton Instance
	{
		[Token(Token = "0x6000124")]
		[Address(RVA = "0x1BD4810", Offset = "0x1BD0810", Length = "0xAC")]
		get
		{
			// not recovered: Unmanaged memory load: [3CD8778]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v43 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [v45 @ X8_v4+70]
			EOSSingleton result = (EOSSingleton)0;
			// not recovered: Unmanaged memory load: [v45 @ X8_v4+70]
			bool flag = (nint)0 == 0;
			object obj4 = !flag;
			if (obj4 == null)
			{
				// not recovered: Unmanaged memory load: [3CD8890]
				object obj5 = 0;
				object obj6 = new object();
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v68 @ X8_v8+98]
				object obj8 = 0;
				// not recovered: Unmanaged memory load: [v68 @ X8_v8+98]
				object obj9 = (nint)0 + (nint)112;
				// not recovered: Method not found @1833880
				object obj10 = obj;
				// not recovered: Unmanaged memory load: [v72 @ X8_v10+98]
				object obj11 = 0;
				// not recovered: Unmanaged memory load: [v61 @ X8_v11+70]
				result = (EOSSingleton)0;
			}
			return result;
		}
	}

	[Token(Token = "0x14000005")]
	public static event OnOverlayOccludedChangedDelegate OnOverlayOccludedChanged
	{
		[CompilerGenerated]
		[Token(Token = "0x6000117")]
		[Address(RVA = "0x1BDCF14", Offset = "0x1BD8F14", Length = "0xE8")]
		add
		{
			// not recovered: Unmanaged memory load: [3CD8778]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v52 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [3CE1578]
			object obj4 = 0;
			Delegate obj5 = (Delegate)obj3;
			Delegate obj9 = default;
			while (true)
			{
				Delegate obj6 = Delegate.Combine(obj5, value);
				if ((object)obj6 != null && obj6 != obj4)
				{
					break;
				}
				object obj7 = obj;
				// not recovered: Method not found @1924B00
				// not recovered: Not implemented instruction: "Instruction DMB not yet implemented."
				Delegate obj8 = (((object)obj9 != obj5) ? obj9 : obj5);
				// not recovered: Method not found @1835088
				bool flag = (object)obj8 != obj5;
				obj5 = obj8;
				if (!flag)
				{
					return;
				}
			}
			throw new InvalidCastException();
		}
		[CompilerGenerated]
		[Token(Token = "0x6000118")]
		[Address(RVA = "0x1BDCFFC", Offset = "0x1BD8FFC", Length = "0xE8")]
		remove
		{
			// not recovered: Unmanaged memory load: [3CD8778]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v52 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [3CE1578]
			object obj4 = 0;
			Delegate obj5 = (Delegate)obj3;
			Delegate obj9 = default;
			while (true)
			{
				Delegate obj6 = Delegate.Remove(obj5, value);
				if ((object)obj6 != null && obj6 != obj4)
				{
					break;
				}
				object obj7 = obj;
				// not recovered: Method not found @1924B00
				// not recovered: Not implemented instruction: "Instruction DMB not yet implemented."
				Delegate obj8 = (((object)obj9 != obj5) ? obj9 : obj5);
				// not recovered: Method not found @1835088
				bool flag = (object)obj8 != obj5;
				obj5 = obj8;
				if (!flag)
				{
					return;
				}
			}
			throw new InvalidCastException();
		}
	}

	[Token(Token = "0x14000006")]
	private static event OnAuthLoginCallback OnAuthLogin
	{
		[CompilerGenerated]
		[Token(Token = "0x6000119")]
		[Address(RVA = "0x1BDD0E4", Offset = "0x1BD90E4", Length = "0xE8")]
		add
		{
			// not recovered: Unmanaged memory load: [3CD8778]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v52 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [3CE0F70]
			object obj4 = 0;
			// not recovered: Unmanaged memory load: [v54 @ X8_v4+8]
			Delegate obj5 = (Delegate)0;
			Delegate obj10 = default;
			while (true)
			{
				Delegate obj6 = Delegate.Combine(obj5, value);
				if ((object)obj6 != null && obj6 != obj4)
				{
					break;
				}
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v96 @ X9_v3+98]
				object obj8 = (nint)0 + (nint)8;
				// not recovered: Method not found @1924B00
				// not recovered: Not implemented instruction: "Instruction DMB not yet implemented."
				Delegate obj9 = (((object)obj10 != obj5) ? obj10 : obj5);
				// not recovered: Unmanaged memory load: [v96 @ X9_v3+98]
				object obj11 = (nint)0 + (nint)8;
				// not recovered: Method not found @1835088
				bool flag = (object)obj9 != obj5;
				obj5 = obj9;
				if (!flag)
				{
					return;
				}
			}
			throw new InvalidCastException();
		}
		[CompilerGenerated]
		[Token(Token = "0x600011A")]
		[Address(RVA = "0x1BDD1CC", Offset = "0x1BD91CC", Length = "0xE8")]
		remove
		{
			// not recovered: Unmanaged memory load: [3CD8778]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v52 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [3CE0F70]
			object obj4 = 0;
			// not recovered: Unmanaged memory load: [v54 @ X8_v4+8]
			Delegate obj5 = (Delegate)0;
			Delegate obj10 = default;
			while (true)
			{
				Delegate obj6 = Delegate.Remove(obj5, value);
				if ((object)obj6 != null && obj6 != obj4)
				{
					break;
				}
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v96 @ X9_v3+98]
				object obj8 = (nint)0 + (nint)8;
				// not recovered: Method not found @1924B00
				// not recovered: Not implemented instruction: "Instruction DMB not yet implemented."
				Delegate obj9 = (((object)obj10 != obj5) ? obj10 : obj5);
				// not recovered: Unmanaged memory load: [v96 @ X9_v3+98]
				object obj11 = (nint)0 + (nint)8;
				// not recovered: Method not found @1835088
				bool flag = (object)obj9 != obj5;
				obj5 = obj9;
				if (!flag)
				{
					return;
				}
			}
			throw new InvalidCastException();
		}
	}

	[Token(Token = "0x14000007")]
	private static event OnAuthLogoutCallback OnAuthLogout
	{
		[CompilerGenerated]
		[Token(Token = "0x600011B")]
		[Address(RVA = "0x1BDD2B4", Offset = "0x1BD92B4", Length = "0xE8")]
		add
		{
			// not recovered: Unmanaged memory load: [3CD8778]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v52 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [3CE0F80]
			object obj4 = 0;
			// not recovered: Unmanaged memory load: [v54 @ X8_v4+10]
			Delegate obj5 = (Delegate)0;
			Delegate obj10 = default;
			while (true)
			{
				Delegate obj6 = Delegate.Combine(obj5, value);
				if ((object)obj6 != null && obj6 != obj4)
				{
					break;
				}
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v96 @ X9_v3+98]
				object obj8 = (nint)0 + (nint)16;
				// not recovered: Method not found @1924B00
				// not recovered: Not implemented instruction: "Instruction DMB not yet implemented."
				Delegate obj9 = (((object)obj10 != obj5) ? obj10 : obj5);
				// not recovered: Unmanaged memory load: [v96 @ X9_v3+98]
				object obj11 = (nint)0 + (nint)16;
				// not recovered: Method not found @1835088
				bool flag = (object)obj9 != obj5;
				obj5 = obj9;
				if (!flag)
				{
					return;
				}
			}
			throw new InvalidCastException();
		}
		[CompilerGenerated]
		[Token(Token = "0x600011C")]
		[Address(RVA = "0x1BDD39C", Offset = "0x1BD939C", Length = "0xE8")]
		remove
		{
			// not recovered: Unmanaged memory load: [3CD8778]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v52 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [3CE0F80]
			object obj4 = 0;
			// not recovered: Unmanaged memory load: [v54 @ X8_v4+10]
			Delegate obj5 = (Delegate)0;
			Delegate obj10 = default;
			while (true)
			{
				Delegate obj6 = Delegate.Remove(obj5, value);
				if ((object)obj6 != null && obj6 != obj4)
				{
					break;
				}
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v96 @ X9_v3+98]
				object obj8 = (nint)0 + (nint)16;
				// not recovered: Method not found @1924B00
				// not recovered: Not implemented instruction: "Instruction DMB not yet implemented."
				Delegate obj9 = (((object)obj10 != obj5) ? obj10 : obj5);
				// not recovered: Unmanaged memory load: [v96 @ X9_v3+98]
				object obj11 = (nint)0 + (nint)16;
				// not recovered: Method not found @1835088
				bool flag = (object)obj9 != obj5;
				obj5 = obj9;
				if (!flag)
				{
					return;
				}
			}
			throw new InvalidCastException();
		}
	}

	[Token(Token = "0x14000008")]
	private static event OnConnectLoginCallback OnConnectLogin
	{
		[CompilerGenerated]
		[Token(Token = "0x600011D")]
		[Address(RVA = "0x1BDD484", Offset = "0x1BD9484", Length = "0xE8")]
		add
		{
			// not recovered: Unmanaged memory load: [3CD8778]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v52 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [3CD8780]
			object obj4 = 0;
			// not recovered: Unmanaged memory load: [v54 @ X8_v4+18]
			Delegate obj5 = (Delegate)0;
			Delegate obj10 = default;
			while (true)
			{
				Delegate obj6 = Delegate.Combine(obj5, value);
				if ((object)obj6 != null && obj6 != obj4)
				{
					break;
				}
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v96 @ X9_v3+98]
				object obj8 = (nint)0 + (nint)24;
				// not recovered: Method not found @1924B00
				// not recovered: Not implemented instruction: "Instruction DMB not yet implemented."
				Delegate obj9 = (((object)obj10 != obj5) ? obj10 : obj5);
				// not recovered: Unmanaged memory load: [v96 @ X9_v3+98]
				object obj11 = (nint)0 + (nint)24;
				// not recovered: Method not found @1835088
				bool flag = (object)obj9 != obj5;
				obj5 = obj9;
				if (!flag)
				{
					return;
				}
			}
			throw new InvalidCastException();
		}
		[CompilerGenerated]
		[Token(Token = "0x600011E")]
		[Address(RVA = "0x1BDD56C", Offset = "0x1BD956C", Length = "0xE8")]
		remove
		{
			// not recovered: Unmanaged memory load: [3CD8778]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v52 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [3CD8780]
			object obj4 = 0;
			// not recovered: Unmanaged memory load: [v54 @ X8_v4+18]
			Delegate obj5 = (Delegate)0;
			Delegate obj10 = default;
			while (true)
			{
				Delegate obj6 = Delegate.Remove(obj5, value);
				if ((object)obj6 != null && obj6 != obj4)
				{
					break;
				}
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v96 @ X9_v3+98]
				object obj8 = (nint)0 + (nint)24;
				// not recovered: Method not found @1924B00
				// not recovered: Not implemented instruction: "Instruction DMB not yet implemented."
				Delegate obj9 = (((object)obj10 != obj5) ? obj10 : obj5);
				// not recovered: Unmanaged memory load: [v96 @ X9_v3+98]
				object obj11 = (nint)0 + (nint)24;
				// not recovered: Method not found @1835088
				bool flag = (object)obj9 != obj5;
				obj5 = obj9;
				if (!flag)
				{
					return;
				}
			}
			throw new InvalidCastException();
		}
	}

	[Token(Token = "0x14000009")]
	private static event OnConnectLogoutCallback OnConnectLogout
	{
		[CompilerGenerated]
		[Token(Token = "0x600011F")]
		[Address(RVA = "0x1BDD654", Offset = "0x1BD9654", Length = "0xE8")]
		add
		{
			// not recovered: Unmanaged memory load: [3CD8778]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v52 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [3CE0F98]
			object obj4 = 0;
			// not recovered: Unmanaged memory load: [v54 @ X8_v4+20]
			Delegate obj5 = (Delegate)0;
			Delegate obj10 = default;
			while (true)
			{
				Delegate obj6 = Delegate.Combine(obj5, value);
				if ((object)obj6 != null && obj6 != obj4)
				{
					break;
				}
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v96 @ X9_v3+98]
				object obj8 = (nint)0 + (nint)32;
				// not recovered: Method not found @1924B00
				// not recovered: Not implemented instruction: "Instruction DMB not yet implemented."
				Delegate obj9 = (((object)obj10 != obj5) ? obj10 : obj5);
				// not recovered: Unmanaged memory load: [v96 @ X9_v3+98]
				object obj11 = (nint)0 + (nint)32;
				// not recovered: Method not found @1835088
				bool flag = (object)obj9 != obj5;
				obj5 = obj9;
				if (!flag)
				{
					return;
				}
			}
			throw new InvalidCastException();
		}
		[CompilerGenerated]
		[Token(Token = "0x6000120")]
		[Address(RVA = "0x1BDD73C", Offset = "0x1BD973C", Length = "0xE8")]
		remove
		{
			// not recovered: Unmanaged memory load: [3CD8778]
			object obj = 0;
			object obj2 = obj;
			// not recovered: Unmanaged memory load: [v52 @ X0_v3+98]
			object obj3 = 0;
			// not recovered: Unmanaged memory load: [3CE0F98]
			object obj4 = 0;
			// not recovered: Unmanaged memory load: [v54 @ X8_v4+20]
			Delegate obj5 = (Delegate)0;
			Delegate obj10 = default;
			while (true)
			{
				Delegate obj6 = Delegate.Remove(obj5, value);
				if ((object)obj6 != null && obj6 != obj4)
				{
					break;
				}
				object obj7 = obj;
				// not recovered: Unmanaged memory load: [v96 @ X9_v3+98]
				object obj8 = (nint)0 + (nint)32;
				// not recovered: Method not found @1924B00
				// not recovered: Not implemented instruction: "Instruction DMB not yet implemented."
				Delegate obj9 = (((object)obj10 != obj5) ? obj10 : obj5);
				// not recovered: Unmanaged memory load: [v96 @ X9_v3+98]
				object obj11 = (nint)0 + (nint)32;
				// not recovered: Method not found @1835088
				bool flag = (object)obj9 != obj5;
				obj5 = obj9;
				if (!flag)
				{
					return;
				}
			}
			throw new InvalidCastException();
		}
	}

	[Token(Token = "0x6000125")]
	[Address(RVA = "0x1BDD934", Offset = "0x1BD9934", Length = "0xF8")]
	private void Awake()
	{
		// not recovered: Unmanaged memory load: [3CD8778]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v48 @ X0_v3+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v51 @ X9_v1+60]
		if ((UnityEngine.Object)0 != null)
		{
			enabled = false;
			return;
		}
		object obj4 = obj;
		// not recovered: Unmanaged memory load: [v66 @ X8_v6+98]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [v66 @ X8_v6+98]
		object obj6 = (nint)0 + (nint)96;
		// not recovered: Method not found @1833880
		GameObject target = gameObject;
		UnityEngine.Object.DontDestroyOnLoad(target);
		EOSSingleton instance = Instance;
		instance.Init(this);
	}

	[Token(Token = "0x6000126")]
	[Address(RVA = "0x1BDDD0C", Offset = "0x1BD9D0C", Length = "0x58")]
	private void Update()
	{
		EOSSingleton instance = Instance;
		instance.Tick();
	}

	[Token(Token = "0x6000127")]
	[Address(RVA = "0x1BDDEF8", Offset = "0x1BD9EF8", Length = "0xFC")]
	private void OnApplicationFocus(bool hasFocus)
	{
		// not recovered: Unmanaged memory load: [3CD8778]
		object obj = 0;
		EOSSingleton instance = Instance;
		instance.OnApplicationFocus(hasFocus);
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v61 @ X8_v5+98]
		object obj3 = 0;
		if (hasFocus)
		{
			// not recovered: Unmanaged memory load: [v52 @ X9_v2+50]
			bool flag = (nint)0 == 0;
			object obj4 = !flag;
			if (obj4 == null)
			{
				IEnumerator routine = ((EOSManager)(object)instance).RestoreOverlayAfterDelay();
				Coroutine coroutine = StartCoroutine(routine);
				object obj5 = obj;
				// not recovered: Unmanaged memory load: [v116 @ X8_v9+98]
				object obj6 = 0;
				// not recovered: Unmanaged memory load: [v116 @ X8_v9+98]
				object obj7 = (nint)0 + (nint)80;
				// not recovered: Method not found @1833880
			}
			return;
		}
		// not recovered: Unmanaged memory load: [v52 @ X9_v2+48]
		if ((nint)0 != 0)
		{
			// not recovered: Unmanaged memory load: [v52 @ X9_v2+48]
			_ = 0;
			// not recovered: Unmanaged memory load: [v61 @ X8_v5+98]
			object obj8 = 0;
			object obj9 = obj8;
			if (obj8 != null)
			{
				// not recovered: Unmanaged memory load: [v82 @ X9_v4+49]
				object obj10 = 0;
				// not recovered: Unmanaged memory load: [v99 @ X8_v7+40]
				object obj11 = 0;
				// not recovered: Unmanaged memory load: [v99 @ X8_v7+28]
				object obj12 = 0;
				// not recovered: Unmanaged memory load: [v99 @ X8_v7+18]
				object obj13 = 0;
				// not recovered: Indirect jump: v69 @ X3_v1 (should have been resolved before IL gen)
			}
		}
	}

	[IteratorStateMachine(typeof(_003CRestoreOverlayAfterDelay_003Ed__54))]
	[Token(Token = "0x6000128")]
	[Address(RVA = "0x1BDE054", Offset = "0x1BDA054", Length = "0x58")]
	private IEnumerator RestoreOverlayAfterDelay()
	{
		// not recovered: Unmanaged memory load: [3CE15A8]
		object obj = 0;
		object result = new object();
		_ = 0;
		return (IEnumerator)result;
	}

	[Token(Token = "0x6000129")]
	[Address(RVA = "0x1BDE0D4", Offset = "0x1BDA0D4", Length = "0x60")]
	private void OnApplicationPause(bool pauseStatus)
	{
		EOSSingleton instance = Instance;
		instance.OnApplicationPause(pauseStatus);
	}

	[Token(Token = "0x600012A")]
	[Address(RVA = "0x1BDE194", Offset = "0x1BDA194", Length = "0xA4")]
	private void OnEnable()
	{
		// not recovered: Unmanaged memory load: [3CD4898]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CE15B0]
		object obj2 = 0;
		Action value = new Action(this, (IntPtr)obj2);
		Application.quitting += value;
	}

	[Token(Token = "0x600012B")]
	[Address(RVA = "0x1BDE238", Offset = "0x1BDA238", Length = "0xA4")]
	private void OnDisable()
	{
		// not recovered: Unmanaged memory load: [3CD4898]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CE15B0]
		object obj2 = 0;
		Action value = new Action(this, (IntPtr)obj2);
		Application.quitting -= value;
	}

	[Token(Token = "0x600012C")]
	[Address(RVA = "0x1BDE2DC", Offset = "0x1BDA2DC", Length = "0x70")]
	private void OnApplicationQuitting()
	{
		if (~(ShouldShutdownOnApplicationQuit ? 1u : 0u) == 0)
		{
			EOSSingleton instance = Instance;
			instance.OnShutdown();
		}
	}

	[Token(Token = "0x600012D")]
	[Address(RVA = "0x1BDE6EC", Offset = "0x1BDA6EC", Length = "0x14")]
	void IEOSCoroutineOwner.StartCoroutine(IEnumerator routine)
	{
		Coroutine coroutine = StartCoroutine(routine);
	}

	[Token(Token = "0x600012E")]
	[Address(RVA = "0x1BDE700", Offset = "0x1BDA700", Length = "0x21C")]
	public unsafe static void DispatchAsync(Action action)
	{
		// not recovered: Unmanaged memory load: [3CD8778]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v47 @ X0_v3+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v49 @ X8_v4+80]
		bool lockTaken = default;
		Monitor.Enter(0, ref lockTaken);
		object obj4 = obj;
		// not recovered: Unmanaged memory load: [v66 @ X8_v5+98]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [v67 @ X8_v6+78]
		List<System.__Canon> list = (List<System.__Canon>)0;
		// not recovered: Unmanaged memory load: [v67 @ X8_v6+78]
		bool flag = (nint)0 == 0;
		object obj6 = !flag;
		List<System.__Canon> list2 = (List<System.__Canon>)(&lockTaken);
		List<System.__Canon> list3 = (List<System.__Canon>)66658304;
		object obj13 = default;
		List<System.__Canon> list5;
		List<System.__Canon> list6;
		object obj9;
		int num;
		if (obj6 == null)
		{
			// not recovered: Unmanaged memory load: [3CE15E0]
			object obj7 = 0;
			List<System.__Canon> list4 = new List<System.__Canon>();
			object obj8 = obj;
			// not recovered: Unmanaged memory load: [v118 @ X8_v26+98]
			obj9 = 0;
			// not recovered: Unmanaged memory load: [v118 @ X8_v26+98]
			object obj10 = (nint)0 + (nint)120;
			// not recovered: Method not found @1833880
			object obj11 = obj;
			// not recovered: Unmanaged memory load: [v189 @ X8_v28+98]
			object obj12 = 0;
			// not recovered: Unmanaged memory load: [v86 @ X8_v29+78]
			list = (List<System.__Canon>)0;
			// not recovered: Unmanaged memory load: [v86 @ X8_v29+78]
			bool flag2 = (nint)0 == 0;
			list2 = list4;
			list3 = list4;
			num = (int)(&obj13);
			list5 = list4;
			list6 = list4;
			if (flag2)
			{
				goto IL_034a;
			}
		}
		// not recovered: Unmanaged memory load: [3CE15D0]
		object obj14 = 0;
		System.__Canon[] items = list._items;
		obj9 = obj14;
		num = list._version + 1;
		list._version = num;
		bool flag3 = list._items == null;
		list5 = list2;
		list6 = list3;
		OutOfMemoryException ex;
		object obj17;
		System.__Canon _Canon;
		object obj18;
		if (!flag3)
		{
			bool flag4 = list._size < items.Length;
			object obj15 = !flag4;
			if (obj15 == null)
			{
				int size = list._size + 1;
				list._size = size;
				bool flag5 = list._size < items.Length;
				object obj16 = !flag5;
				ex = null;
				obj17 = 0;
				obj18 = 0;
				if (obj16 != null)
				{
					goto IL_039c;
				}
				object obj19 = list._items + list._size;
				object obj20 = obj19 + 32;
				obj20 = action;
				// not recovered: Method not found @1833880
				ex = null;
				obj17 = 0;
				obj18 = 0;
				_Canon = (System.__Canon)(object)action;
			}
			else
			{
				// not recovered: Unmanaged memory load: [v223 @ X9_v3+38]
				object obj21 = 0;
				// not recovered: Unmanaged memory load: [v133 @ X8_v21+58]
				obj18 = 0;
				list.AddWithResize((System.__Canon)(object)action);
				ex = null;
				obj17 = 0;
				_Canon = (System.__Canon)(object)action;
			}
			goto IL_0294;
		}
		goto IL_034a;
		IL_036f:
		OutOfMemoryException ex2 = new OutOfMemoryException();
		goto IL_037d;
		IL_039c:
		IndexOutOfRangeException ex3 = new IndexOutOfRangeException();
		if ((nint)list2 == 2)
		{
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			obj17 = 1;
			_Canon = (System.__Canon)(object)list2;
		}
		else
		{
			if ((nint)list2 != 1)
			{
				// not recovered: Method not found @15D5390
				// not recovered: Method not found @1924FDC
				// not recovered: Method not found @15D4904
				return;
			}
			// not recovered: Method not found @3AE3D70
			// not recovered: Method not found @3AE3D80
			object obj22 = default;
			ex = (OutOfMemoryException)obj22;
			_Canon = (System.__Canon)(object)list2;
		}
		goto IL_0294;
		IL_034a:
		NullReferenceException ex4 = new NullReferenceException();
		ex = null;
		obj17 = 0;
		obj18 = 0;
		goto IL_036f;
		IL_0294:
		object obj23 = (object)(&lockTaken);
		bool flag6 = obj23 == null;
		list5 = (List<System.__Canon>)(object)_Canon;
		if (!flag6)
		{
			int num2 = (int)(&obj13);
			Monitor.Exit(((int*)num2)->m_value);
			list5 = null;
		}
		bool flag7 = ex == null;
		object obj24 = !flag7;
		list6 = list3;
		if (obj24 != null)
		{
			goto IL_036f;
		}
		bool flag8 = obj17 == null;
		object obj25 = !flag8;
		ex2 = ex;
		list6 = list3;
		if (obj25 == null)
		{
			return;
		}
		goto IL_037d;
		IL_037d:
		// not recovered: Method not found @186C100
		list2 = list5;
		list3 = list6;
		goto IL_039c;
	}

	[Token(Token = "0x600012F")]
	[Address(RVA = "0x1BDE91C", Offset = "0x1BDA91C", Length = "0x24C")]
	private unsafe static void ExecuteQueuedMainThreadTasks()
	{
		// not recovered: Unmanaged memory load: [3CD8778]
		object obj = 0;
		object obj2 = obj;
		// not recovered: Unmanaged memory load: [v43 @ X0_v3+98]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [v45 @ X8_v4+80]
		bool lockTaken = default;
		Monitor.Enter(0, ref lockTaken);
		object obj4 = obj;
		// not recovered: Unmanaged memory load: [v59 @ X8_v5+98]
		object obj5 = 0;
		// not recovered: Unmanaged memory load: [v188 @ X9_v8+78]
		List<System.__Canon> list = (List<System.__Canon>)0;
		_ = 0;
		// not recovered: Unmanaged memory load: [v59 @ X8_v5+98]
		object obj6 = (nint)0 + (nint)120;
		// not recovered: Method not found @1833880
		// not recovered: Unmanaged memory load: [v188 @ X9_v8+78]
		bool flag = (nint)0 == 0;
		object obj7 = !flag;
		object obj8 = ~obj7;
		object obj9;
		object obj10;
		NullReferenceException ex;
		object obj11;
		object obj12 = default;
		NullReferenceException ex2;
		object obj13;
		if (obj8 == null)
		{
			obj9 = 3 + 1;
			obj10 = 0;
			ex = null;
			obj11 = (object)(&obj12);
			ex2 = (NullReferenceException)(&lockTaken);
			obj13 = 0;
		}
		else
		{
			obj10 = 0;
			ex = null;
			obj11 = (object)(&obj12);
			ex2 = (NullReferenceException)(&lockTaken);
			obj13 = 0;
			obj9 = 3;
		}
		List<System.__Canon>.Enumerator enumerator2 = default;
		object obj18 = default;
		while (true)
		{
			if (ex2 != null)
			{
				Monitor.Exit(obj11);
				obj13 = 0;
			}
			bool flag2 = ex == null;
			object obj14 = !flag2;
			if (obj14 == null)
			{
				bool flag3 = obj10 == null;
				object obj15 = !flag3;
				NullReferenceException ex3 = ex;
				if (obj15 == null)
				{
					object obj16 = obj9 | 4;
					if ((nint)obj16 != 4)
					{
						return;
					}
					if (list == null)
					{
						goto IL_01ff;
					}
					List<System.__Canon>.Enumerator enumerator = list.GetEnumerator();
					if (enumerator2.MoveNext())
					{
						object obj17 = 0;
						ex3 = new NullReferenceException();
						ex = null;
						obj11 = 0;
						ex2 = (NullReferenceException)(&enumerator2);
						obj13 = 0;
						list = (List<System.__Canon>)(&enumerator2);
					}
					else
					{
						// not recovered: Method not found @277284C
						ex = null;
						obj11 = 0;
						ex2 = (NullReferenceException)(&enumerator2);
						obj13 = 0;
						ex3 = (NullReferenceException)(&enumerator2);
						list = (List<System.__Canon>)(&enumerator2);
					}
				}
				// not recovered: Method not found @186C100
			}
			OutOfMemoryException ex4 = new OutOfMemoryException();
			goto IL_01ff;
			IL_01ff:
			NullReferenceException ex5 = new NullReferenceException();
			if ((nint)obj13 == 2)
			{
				// not recovered: Method not found @3AE3D70
				// not recovered: Method not found @3AE3D80
				obj10 = 1;
			}
			else
			{
				if ((nint)obj13 != 1)
				{
					break;
				}
				// not recovered: Method not found @3AE3D70
				// not recovered: Method not found @3AE3D80
				ex = (NullReferenceException)obj18;
			}
			obj9 = 0;
		}
		// not recovered: Method not found @15D5390
		// not recovered: Method not found @1924FDC
		// not recovered: Method not found @15D4904
	}

	[Token(Token = "0x6000130")]
	[Address(RVA = "0x1BDEB68", Offset = "0x1BDAB68", Length = "0x10")]
	public EOSManager()
	{
	}

	[Token(Token = "0x6000131")]
	[Address(RVA = "0x1BDEB78", Offset = "0x1BDAB78", Length = "0x1E8")]
	static EOSManager()
	{
		// not recovered: Unmanaged memory load: [3CD8778]
		object obj = 0;
		// not recovered: Unmanaged memory load: [3CE15E8]
		object obj2 = 0;
		// not recovered: Unmanaged memory load: [3CE15F8]
		object obj3 = 0;
		// not recovered: Unmanaged memory load: [3CE15E0]
		object obj4 = 0;
		object obj5 = obj;
		// not recovered: Unmanaged memory load: [v60 @ X8_v3+98]
		object obj6 = 0;
		_ = 0;
		// not recovered: Unmanaged memory load: [v60 @ X8_v3+98]
		object obj7 = (nint)0 + (nint)40;
		// not recovered: Method not found @1833880
		List<System.__Canon> list = new List<System.__Canon>();
		object obj8 = obj;
		// not recovered: Unmanaged memory load: [v79 @ X8_v5+98]
		object obj9 = 0;
		// not recovered: Unmanaged memory load: [v79 @ X8_v5+98]
		object obj10 = (nint)0 + (nint)48;
		// not recovered: Method not found @1833880
		Dictionary<System.__Canon, System.__Canon> dictionary = new Dictionary<System.__Canon, System.__Canon>();
		object obj11 = obj;
		// not recovered: Unmanaged memory load: [v97 @ X8_v7+98]
		object obj12 = 0;
		// not recovered: Unmanaged memory load: [v97 @ X8_v7+98]
		object obj13 = (nint)0 + (nint)56;
		// not recovered: Method not found @1833880
		List<System.__Canon> list2 = new List<System.__Canon>();
		object obj14 = obj;
		// not recovered: Unmanaged memory load: [v107 @ X8_v9+98]
		object obj15 = 0;
		// not recovered: Unmanaged memory load: [v107 @ X8_v9+98]
		object obj16 = (nint)0 + (nint)64;
		// not recovered: Method not found @1833880
		object obj17 = obj;
		// not recovered: Unmanaged memory load: [v113 @ X8_v11+98]
		object obj18 = 0;
		_ = 0;
		// not recovered: Unmanaged memory load: [v113 @ X8_v11+98]
		object obj19 = (nint)0 + (nint)96;
		// not recovered: Method not found @1833880
		object obj20 = obj;
		// not recovered: Unmanaged memory load: [v119 @ X8_v13+98]
		object obj21 = 0;
		_ = 0;
		// not recovered: Unmanaged memory load: [v119 @ X8_v13+98]
		object obj22 = 0;
		_ = 1;
		// not recovered: Unmanaged memory load: [3CDA8B8]
		object obj23 = 0;
		// not recovered: Unmanaged memory load: [v119 @ X8_v13+98]
		object obj24 = 0;
		_ = 1;
		object obj25 = new object();
		object obj26 = obj;
		// not recovered: Unmanaged memory load: [v130 @ X8_v15+98]
		object obj27 = 0;
		// not recovered: Unmanaged memory load: [v130 @ X8_v15+98]
		object obj28 = (nint)0 + (nint)128;
		// not recovered: Method not found @1833880
	}
}
