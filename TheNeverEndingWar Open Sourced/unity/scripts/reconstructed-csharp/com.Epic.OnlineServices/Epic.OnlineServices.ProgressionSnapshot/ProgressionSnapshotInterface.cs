using System;

namespace Epic.OnlineServices.ProgressionSnapshot;

[Token(Token = "0x200030E")]
public sealed class ProgressionSnapshotInterface : Handle
{
	[Token(Token = "0x40008EB")]
	public const int ADDPROGRESSION_API_LATEST = 1;

	[Token(Token = "0x40008EC")]
	public const int BEGINSNAPSHOT_API_LATEST = 1;

	[Token(Token = "0x40008ED")]
	public const int DELETESNAPSHOT_API_LATEST = 1;

	[Token(Token = "0x40008EE")]
	public const int ENDSNAPSHOT_API_LATEST = 1;

	[Token(Token = "0x40008EF")]
	public const int INVALID_PROGRESSIONSNAPSHOTID = 0;

	[Token(Token = "0x40008F0")]
	public const int SUBMITSNAPSHOT_API_LATEST = 1;

	[Token(Token = "0x6000E51")]
	[Address(RVA = "0x1B76808", Offset = "0x1B72808", Length = "0x8")]
	public ProgressionSnapshotInterface()
	{
	}

	[Token(Token = "0x6000E52")]
	[Address(RVA = "0x1B76810", Offset = "0x1B72810", Length = "0x8")]
	public ProgressionSnapshotInterface(IntPtr innerHandle)
		: base(innerHandle)
	{
	}

	[Token(Token = "0x6000E53")]
	[Address(RVA = "0x1B76818", Offset = "0x1B72818", Length = "0xA0")]
	public Result AddProgression(ref AddProgressionOptions options)
	{
		AddProgressionOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_ProgressionSnapshot_AddProgression(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6000E54")]
	[Address(RVA = "0x1B768B8", Offset = "0x1B728B8", Length = "0xAC")]
	public Result BeginSnapshot(ref BeginSnapshotOptions options, out uint outSnapshotId)
	{
		BeginSnapshotOptionsInternal options2 = default;
		options2.Set(ref options);
		if ((object)this != null)
		{
			Result result = Bindings.EOS_ProgressionSnapshot_BeginSnapshot(base.InnerHandle__BackingField, ref options2, out outSnapshotId);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6000E55")]
	[Address(RVA = "0x1B76964", Offset = "0x1B72964", Length = "0x17C")]
	public unsafe void DeleteSnapshot(ref DeleteSnapshotOptions options, object clientData, OnDeleteSnapshotCallback completionDelegate)
	{
		OnDeleteSnapshotCallback onDeleteSnapshotCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onDeleteSnapshotCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			DeleteSnapshotOptionsInternal options2 = default;
			ref DeleteSnapshotOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			other = ref *(DeleteSnapshotOptions*)1;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v89 @ X8_v7 (Il2CppClass<System.Delegate[]>)+40]
				obj4 = 0;
				// not recovered: Method not found @1833984
				if (ex == null)
				{
					goto IL_0191;
				}
				object obj5 = array + 32;
				obj5 = onDeleteSnapshotCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag2 = (object)this == null;
				obj2 = array;
				other = ref *(DeleteSnapshotOptions*)obj3;
				if (!flag2)
				{
					OnDeleteSnapshotCallbackInternal completionDelegate2 = OnDeleteSnapshotCallbackInternalImplementation.Delegate;
					Bindings.EOS_ProgressionSnapshot_DeleteSnapshot(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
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

	[Token(Token = "0x6000E56")]
	[Address(RVA = "0x1B76AE0", Offset = "0x1B72AE0", Length = "0x9C")]
	public Result EndSnapshot(ref EndSnapshotOptions options)
	{
		if ((object)this != null)
		{
			EndSnapshotOptionsInternal options2 = default;
			Result result = Bindings.EOS_ProgressionSnapshot_EndSnapshot(base.InnerHandle__BackingField, ref options2);
			Helper.Dispose(ref options2);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6000E57")]
	[Address(RVA = "0x1B76B7C", Offset = "0x1B72B7C", Length = "0x178")]
	public unsafe void SubmitSnapshot(ref SubmitSnapshotOptions options, object clientData, OnSubmitSnapshotCallback completionDelegate)
	{
		OnSubmitSnapshotCallback onSubmitSnapshotCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onSubmitSnapshotCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			ref SubmitSnapshotOptions reference = ref *(SubmitSnapshotOptions*)1;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v89 @ X8_v9 (Il2CppClass<System.Delegate[]>)+40]
				obj4 = 0;
				// not recovered: Method not found @1833984
				if (ex == null)
				{
					goto IL_017f;
				}
				object obj5 = array + 32;
				obj5 = onSubmitSnapshotCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag2 = (object)this == null;
				obj2 = array;
				reference = ref *(SubmitSnapshotOptions*)obj3;
				if (!flag2)
				{
					OnSubmitSnapshotCallbackInternal completionDelegate2 = OnSubmitSnapshotCallbackInternalImplementation.Delegate;
					SubmitSnapshotOptionsInternal options2 = default;
					Bindings.EOS_ProgressionSnapshot_SubmitSnapshot(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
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
		goto IL_017f;
		IL_017f:
		// not recovered: Method not found @1833D8C
		ArgumentNullException ex3 = new ArgumentNullException();
		throw new IndexOutOfRangeException();
	}
}
