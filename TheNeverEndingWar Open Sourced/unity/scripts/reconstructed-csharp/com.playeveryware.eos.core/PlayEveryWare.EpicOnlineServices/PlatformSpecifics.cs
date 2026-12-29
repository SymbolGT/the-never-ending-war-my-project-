using System.Collections.Generic;
using Epic.OnlineServices.Platform;
using UnityEngine;

namespace PlayEveryWare.EpicOnlineServices;

[Token(Token = "0x200007B")]
public abstract class PlatformSpecifics<T> : IPlatformSpecifics
{
	[Token(Token = "0x400014F")]
	[FieldOffset(Offset = "0x0")]
	protected PlatformManager.Platform Platform;

	[Token(Token = "0x6000250")]
	[Address(RVA = "0x224F130", Offset = "0x224B130", Length = "0x28")]
	protected PlatformSpecifics(PlatformManager.Platform platform)
	{
		Platform = platform;
	}

	[Token(Token = "0x6000251")]
	[Address(RVA = "0x224F158", Offset = "0x224B158", Length = "0x5C")]
	public string GetDynamicLibraryExtension()
	{
		return PlatformManager.GetDynamicLibraryExtension(Platform);
	}

	[Token(Token = "0x6000252")]
	[Address(RVA = "0x224F1B4", Offset = "0x224B1B4", Length = "0x50")]
	public virtual string GetTempDir()
	{
		return Application.temporaryCachePath;
	}

	[Token(Token = "0x6000253")]
	[Address(RVA = "0x224F204", Offset = "0x224B204", Length = "0x4")]
	public virtual void InitializeOverlay(IEOSCoroutineOwner owner)
	{
	}

	[Token(Token = "0x6000254")]
	[Address(RVA = "0x224F208", Offset = "0x224B208", Length = "0x4")]
	public virtual void InitializeNetworkChecks(IEOSCoroutineOwner owner)
	{
	}

	[Token(Token = "0x6000255")]
	[Address(RVA = "0x224F20C", Offset = "0x224B20C", Length = "0x4")]
	public virtual void AddPluginSearchPaths(ref List<string> pluginPaths)
	{
	}

	[Token(Token = "0x6000256")]
	[Address(RVA = "0x224F210", Offset = "0x224B210", Length = "0x4")]
	public virtual void LoadDelegatesWithEOSBindingAPI()
	{
	}

	[Token(Token = "0x6000257")]
	[Address(RVA = "0x224F214", Offset = "0x224B214", Length = "0x4")]
	public virtual void RegisterForPlatformNotifications()
	{
	}

	[Token(Token = "0x6000258")]
	[Address(RVA = "0x224F218", Offset = "0x224B218", Length = "0x4")]
	public virtual void SetDefaultAudioSession()
	{
	}

	[Token(Token = "0x6000259")]
	[Address(RVA = "0x224F21C", Offset = "0x224B21C", Length = "0x8")]
	public virtual bool IsApplicationConstrainedWhenOutOfFocus()
	{
		return false;
	}

	[Token(Token = "0x600025A")]
	[Address(RVA = "0x224F224", Offset = "0x224B224", Length = "0x4C")]
	public unsafe virtual void ConfigureSystemPlatformCreateOptions(ref EOSCreateOptions createOptions)
	{
		EOSCreateOptions eOSCreateOptions = createOptions;
		object obj = default;
		RTCOptions? rTCOptions = (RTCOptions)(&obj);
		_ = 0;
		_ = 0;
	}

	[Token(Token = "0x600025B")]
	[Address(RVA = "0x224F270", Offset = "0x224B270", Length = "0x4")]
	public virtual void ConfigureSystemInitOptions(ref EOSInitializeOptions initializeOptionsRef)
	{
	}

	[Token(Token = "0x600025C")]
	[Address(RVA = "0x224F274", Offset = "0x224B274", Length = "0x8")]
	public virtual int IsReadyForNetworkActivity()
	{
		return 1;
	}

	[Token(Token = "0x600025D")]
	[Address(RVA = "0x224F27C", Offset = "0x224B27C", Length = "0x4")]
	public virtual void UpdateNetworkStatus()
	{
	}

	[Token(Token = "0x600025E")]
	[Address(RVA = "0x224F280", Offset = "0x224B280", Length = "0x8")]
	public virtual bool CanShowExitButton()
	{
		return true;
	}
}
