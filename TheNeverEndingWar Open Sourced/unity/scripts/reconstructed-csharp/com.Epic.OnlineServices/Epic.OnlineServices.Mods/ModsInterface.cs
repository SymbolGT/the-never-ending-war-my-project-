using System;

namespace Epic.OnlineServices.Mods;

[Token(Token = "0x20003AE")]
public sealed class ModsInterface : Handle
{
	[Token(Token = "0x4000A93")]
	public const int COPYMODINFO_API_LATEST = 1;

	[Token(Token = "0x4000A94")]
	public const int ENUMERATEMODS_API_LATEST = 1;

	[Token(Token = "0x4000A95")]
	public const int INSTALLMOD_API_LATEST = 1;

	[Token(Token = "0x4000A96")]
	public const int MODINFO_API_LATEST = 1;

	[Token(Token = "0x4000A97")]
	public const int MOD_IDENTIFIER_API_LATEST = 1;

	[Token(Token = "0x4000A98")]
	public const int UNINSTALLMOD_API_LATEST = 1;

	[Token(Token = "0x4000A99")]
	public const int UPDATEMOD_API_LATEST = 1;

	[Token(Token = "0x60010BF")]
	[Address(RVA = "0x1B80E38", Offset = "0x1B7CE38", Length = "0x8")]
	public ModsInterface()
	{
	}

	[Token(Token = "0x60010C0")]
	[Address(RVA = "0x1B80E40", Offset = "0x1B7CE40", Length = "0x8")]
	public ModsInterface(IntPtr innerHandle)
		: base(innerHandle)
	{
	}

	[Token(Token = "0x60010C1")]
	[Address(RVA = "0x1B80E48", Offset = "0x1B7CE48", Length = "0xE8")]
	public Result CopyModInfo(ref CopyModInfoOptions options, out ModInfo? outEnumeratedMods)
	{
		CopyModInfoOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_Mods_CopyModInfo(base.InnerHandle__BackingField, ref options2, out var outEnumeratedMods2);
			Helper.Dispose(ref options2);
			Helper.Get<ModInfoInternal, ModInfo>(outEnumeratedMods2, out outEnumeratedMods);
			if (outEnumeratedMods2 != (IntPtr)0)
			{
				Bindings.EOS_Mods_ModInfo_Release(outEnumeratedMods2);
			}
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x60010C2")]
	[Address(RVA = "0x1B80F30", Offset = "0x1B7CF30", Length = "0x184")]
	public unsafe void EnumerateMods(ref EnumerateModsOptions options, object clientData, OnEnumerateModsCallback completionDelegate)
	{
		OnEnumerateModsCallback onEnumerateModsCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onEnumerateModsCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			EnumerateModsOptionsInternal options2 = default;
			ref EnumerateModsOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			other = ref *(EnumerateModsOptions*)1;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v92 @ X8_v7 (Il2CppClass<System.Delegate[]>)+40]
				obj4 = 0;
				// not recovered: Method not found @1833984
				if (ex == null)
				{
					goto IL_0191;
				}
				object obj5 = array + 32;
				obj5 = onEnumerateModsCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag2 = (object)this == null;
				obj2 = array;
				other = ref *(EnumerateModsOptions*)obj3;
				if (!flag2)
				{
					OnEnumerateModsCallbackInternal completionDelegate2 = OnEnumerateModsCallbackInternalImplementation.Delegate;
					Bindings.EOS_Mods_EnumerateMods(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
					Helper.Dispose(ref options2);
					return;
				}
			}
			obj3 = obj2;
			throw new NullReferenceException();
		}
		// not recovered: Method not found @18338E0
		string paramName = default;
		ArgumentNullException ex2 = new ArgumentNullException(paramName);
		// not recovered: Method not found @18338E0
		// not recovered: Method not found @18338E0
		ex = new ArgumentNullException();
		obj3 = null;
		object obj6 = default;
		obj4 = obj6;
		goto IL_0191;
		IL_0191:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex3 = new ArgumentNullException();
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x60010C3")]
	[Address(RVA = "0x1B81168", Offset = "0x1B7D168", Length = "0x180")]
	public unsafe void InstallMod(ref InstallModOptions options, object clientData, OnInstallModCallback completionDelegate)
	{
		OnInstallModCallback onInstallModCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onInstallModCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			InstallModOptionsInternal options2 = default;
			ref InstallModOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			other = ref *(InstallModOptions*)1;
			InstallModOptionsInternal installModOptionsInternal;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v91 @ X8_v7 (Il2CppClass<System.Delegate[]>)+40]
				obj4 = 0;
				// not recovered: Method not found @1833984
				bool flag2 = ex == null;
				installModOptionsInternal = (InstallModOptionsInternal)0;
				if (flag2)
				{
					goto IL_01a3;
				}
				object obj5 = array + 32;
				obj5 = onInstallModCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag3 = (object)this == null;
				obj2 = array;
				other = ref *(InstallModOptions*)obj3;
				if (!flag3)
				{
					OnInstallModCallbackInternal completionDelegate2 = OnInstallModCallbackInternalImplementation.Delegate;
					Bindings.EOS_Mods_InstallMod(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
					Helper.Dispose(ref options2);
					return;
				}
			}
			obj3 = obj2;
			installModOptionsInternal = (InstallModOptionsInternal)0;
			throw new NullReferenceException();
		}
		// not recovered: Method not found @18338E0
		string paramName = default;
		ArgumentNullException ex2 = new ArgumentNullException(paramName);
		// not recovered: Method not found @18338E0
		// not recovered: Method not found @18338E0
		ex = new ArgumentNullException();
		obj3 = null;
		object obj6 = default;
		obj4 = obj6;
		goto IL_01a3;
		IL_01a3:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex3 = new ArgumentNullException();
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x60010C4")]
	[Address(RVA = "0x1B8139C", Offset = "0x1B7D39C", Length = "0x184")]
	public unsafe void UninstallMod(ref UninstallModOptions options, object clientData, OnUninstallModCallback completionDelegate)
	{
		OnUninstallModCallback onUninstallModCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onUninstallModCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			UninstallModOptionsInternal options2 = default;
			ref UninstallModOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			other = ref *(UninstallModOptions*)1;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v92 @ X8_v7 (Il2CppClass<System.Delegate[]>)+40]
				obj4 = 0;
				// not recovered: Method not found @1833984
				if (ex == null)
				{
					goto IL_0191;
				}
				object obj5 = array + 32;
				obj5 = onUninstallModCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag2 = (object)this == null;
				obj2 = array;
				other = ref *(UninstallModOptions*)obj3;
				if (!flag2)
				{
					OnUninstallModCallbackInternal completionDelegate2 = OnUninstallModCallbackInternalImplementation.Delegate;
					Bindings.EOS_Mods_UninstallMod(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
					Helper.Dispose(ref options2);
					return;
				}
			}
			obj3 = obj2;
			throw new NullReferenceException();
		}
		// not recovered: Method not found @18338E0
		string paramName = default;
		ArgumentNullException ex2 = new ArgumentNullException(paramName);
		// not recovered: Method not found @18338E0
		// not recovered: Method not found @18338E0
		ex = new ArgumentNullException();
		obj3 = null;
		object obj6 = default;
		obj4 = obj6;
		goto IL_0191;
		IL_0191:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex3 = new ArgumentNullException();
		throw new IndexOutOfRangeException();
	}

	[Token(Token = "0x60010C5")]
	[Address(RVA = "0x1B81694", Offset = "0x1B7D694", Length = "0x184")]
	public unsafe void UpdateMod(ref UpdateModOptions options, object clientData, OnUpdateModCallback completionDelegate)
	{
		OnUpdateModCallback onUpdateModCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onUpdateModCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			UpdateModOptionsInternal options2 = default;
			ref UpdateModOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			other = ref *(UpdateModOptions*)1;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v92 @ X8_v7 (Il2CppClass<System.Delegate[]>)+40]
				obj4 = 0;
				// not recovered: Method not found @1833984
				if (ex == null)
				{
					goto IL_0191;
				}
				object obj5 = array + 32;
				obj5 = onUpdateModCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag2 = (object)this == null;
				obj2 = array;
				other = ref *(UpdateModOptions*)obj3;
				if (!flag2)
				{
					OnUpdateModCallbackInternal completionDelegate2 = OnUpdateModCallbackInternalImplementation.Delegate;
					Bindings.EOS_Mods_UpdateMod(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
					Helper.Dispose(ref options2);
					return;
				}
			}
			obj3 = obj2;
			throw new NullReferenceException();
		}
		// not recovered: Method not found @18338E0
		string paramName = default;
		ArgumentNullException ex2 = new ArgumentNullException(paramName);
		// not recovered: Method not found @18338E0
		// not recovered: Method not found @18338E0
		ex = new ArgumentNullException();
		obj3 = null;
		object obj6 = default;
		obj4 = obj6;
		goto IL_0191;
		IL_0191:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex3 = new ArgumentNullException();
		throw new IndexOutOfRangeException();
	}
}
