using System;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using Epic.OnlineServices;
using Epic.OnlineServices.Auth;
using Epic.OnlineServices.Connect;

namespace PlayEveryWare.EpicOnlineServices;

[Token(Token = "0x2000013")]
public class AuthenticationListener : IAuthInterfaceEventListener, IEOSOnAuthLogin, IEOSOnAuthLogout, IConnectInterfaceEventListener, IEOSOnConnectLogin, IEOSOnConnectLogout, IDisposable
{
	[Token(Token = "0x2000014")]
	public enum LoginChangeKind
	{
		[Token(Token = "0x400001C")]
		Auth,
		[Token(Token = "0x400001D")]
		Connect
	}

	[Token(Token = "0x2000015")]
	public delegate void AuthenticationChangedEventHandler(bool authenticated, LoginChangeKind changeType);

	[CompilerGenerated]
	[Token(Token = "0x4000018")]
	[FieldOffset(Offset = "0x10")]
	private AuthenticationChangedEventHandler m_AuthenticationChanged;

	[Token(Token = "0x4000019")]
	private static readonly Lazy<AuthenticationListener> s_LazyInstance;

	[Token(Token = "0x400001A")]
	[FieldOffset(Offset = "0x18")]
	private bool? _isAuthenticated;

	[Token(Token = "0x17000003")]
	public static AuthenticationListener Instance
	{
		[Token(Token = "0x6000039")]
		[Address(RVA = "0x1BD46FC", Offset = "0x1BD06FC", Length = "0x78")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000004")]
	public bool IsAuthenticated
	{
		[Token(Token = "0x600003B")]
		[Address(RVA = "0x1BD4C8C", Offset = "0x1BD0C8C", Length = "0x18")]
		get
		{
			return false;
		}
	}

	[Token(Token = "0x14000002")]
	public event AuthenticationChangedEventHandler AuthenticationChanged
	{
		[CompilerGenerated]
		[Token(Token = "0x6000037")]
		[Address(RVA = "0x1BD459C", Offset = "0x1BD059C", Length = "0xB0")]
		add
		{
		}
		[CompilerGenerated]
		[Token(Token = "0x6000038")]
		[Address(RVA = "0x1BD464C", Offset = "0x1BD064C", Length = "0xB0")]
		remove
		{
		}
	}

	[Token(Token = "0x600003A")]
	[Address(RVA = "0x1BD4774", Offset = "0x1BD0774", Length = "0x9C")]
	private AuthenticationListener()
	{
	}

	[Token(Token = "0x600003C")]
	[Address(RVA = "0x1BD4CA4", Offset = "0x1BD0CA4", Length = "0x110")]
	private void TriggerAuthenticationChangedEvent(bool attemptedState, Result attemptResult, LoginChangeKind changeType)
	{
	}

	[Token(Token = "0x600003D")]
	[Address(RVA = "0x1BD4DB4", Offset = "0x1BD0DB4", Length = "0x10")]
	public void OnAuthLogin(Epic.OnlineServices.Auth.LoginCallbackInfo loginCallbackInfo)
	{
	}

	[Token(Token = "0x600003E")]
	[Address(RVA = "0x1BD4DC4", Offset = "0x1BD0DC4", Length = "0x10")]
	public void OnAuthLogout(Epic.OnlineServices.Auth.LogoutCallbackInfo logoutCallbackInfo)
	{
	}

	[Token(Token = "0x600003F")]
	[Address(RVA = "0x1BD4DD4", Offset = "0x1BD0DD4", Length = "0x10")]
	public void OnConnectLogin(Epic.OnlineServices.Connect.LoginCallbackInfo loginCallbackInfo)
	{
	}

	[Token(Token = "0x6000040")]
	[Address(RVA = "0x1BD4DE4", Offset = "0x1BD0DE4", Length = "0x10")]
	public void OnConnectLogout(Epic.OnlineServices.Connect.LogoutCallbackInfo logoutCallbackInfo)
	{
	}

	[Token(Token = "0x6000041")]
	[Address(RVA = "0x1BD4DF4", Offset = "0x1BD0DF4", Length = "0x90")]
	public void Dispose()
	{
	}
}
