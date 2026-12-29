using System.Collections.Generic;
using Cpp2ILInjected;

namespace PlayEveryWare.EpicOnlineServices;

[Token(Token = "0x2000074")]
public interface IPlatformSpecifics
{
	[Token(Token = "0x6000224")]
	string GetTempDir();

	[Token(Token = "0x6000225")]
	void AddPluginSearchPaths(ref List<string> pluginPaths);

	[Token(Token = "0x6000226")]
	string GetDynamicLibraryExtension();

	[Token(Token = "0x6000227")]
	void LoadDelegatesWithEOSBindingAPI();

	[Token(Token = "0x6000228")]
	void ConfigureSystemInitOptions(ref EOSInitializeOptions initializeOptions);

	[Token(Token = "0x6000229")]
	void InitializeOverlay(IEOSCoroutineOwner owner);

	[Token(Token = "0x600022A")]
	void InitializeNetworkChecks(IEOSCoroutineOwner owner);

	[Token(Token = "0x600022B")]
	void ConfigureSystemPlatformCreateOptions(ref EOSCreateOptions createOptions);

	[Token(Token = "0x600022C")]
	void RegisterForPlatformNotifications();

	[Token(Token = "0x600022D")]
	bool IsApplicationConstrainedWhenOutOfFocus();

	[Token(Token = "0x600022E")]
	int IsReadyForNetworkActivity();

	[Token(Token = "0x600022F")]
	void SetDefaultAudioSession();

	[Token(Token = "0x6000230")]
	void UpdateNetworkStatus();

	[Token(Token = "0x6000231")]
	bool CanShowExitButton();
}
