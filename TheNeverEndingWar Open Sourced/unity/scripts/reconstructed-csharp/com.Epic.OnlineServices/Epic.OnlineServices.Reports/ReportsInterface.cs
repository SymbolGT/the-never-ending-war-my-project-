using System;

namespace Epic.OnlineServices.Reports;

[Token(Token = "0x20001E2")]
public sealed class ReportsInterface : Handle
{
	[Token(Token = "0x4000605")]
	public const int REPORTCONTEXT_MAX_LENGTH = 4096;

	[Token(Token = "0x4000606")]
	public const int REPORTMESSAGE_MAX_LENGTH = 512;

	[Token(Token = "0x4000607")]
	public const int SENDPLAYERBEHAVIORREPORT_API_LATEST = 2;

	[Token(Token = "0x60009A1")]
	[Address(RVA = "0x1B626E8", Offset = "0x1B5E6E8", Length = "0x8")]
	public ReportsInterface()
	{
	}

	[Token(Token = "0x60009A2")]
	[Address(RVA = "0x1B626F0", Offset = "0x1B5E6F0", Length = "0x8")]
	public ReportsInterface(IntPtr innerHandle)
		: base(innerHandle)
	{
	}

	[Token(Token = "0x60009A3")]
	[Address(RVA = "0x1B626F8", Offset = "0x1B5E6F8", Length = "0x184")]
	public unsafe void SendPlayerBehaviorReport(ref SendPlayerBehaviorReportOptions options, object clientData, OnSendPlayerBehaviorReportCompleteCallback completionDelegate)
	{
		OnSendPlayerBehaviorReportCompleteCallback onSendPlayerBehaviorReportCompleteCallback = default;
		ArgumentNullException ex = default;
		object obj3 = default;
		object obj4;
		if (onSendPlayerBehaviorReportCompleteCallback != null)
		{
			// not recovered: Unmanaged memory load: [3CDBE00]
			object obj = 0;
			SendPlayerBehaviorReportOptionsInternal options2 = default;
			ref SendPlayerBehaviorReportOptions other = default;
			options2.Set(ref other);
			// not recovered: Unknown call target operand: "SzArrayNew"
			Delegate[] array = default;
			bool flag = array == null;
			object obj2 = obj3;
			other = ref *(SendPlayerBehaviorReportOptions*)1;
			SendPlayerBehaviorReportOptionsInternal sendPlayerBehaviorReportOptionsInternal;
			if (!flag)
			{
				nint num = (nint)array;
				// not recovered: Unmanaged memory load: [v94 @ X8_v7 (Il2CppClass<System.Delegate[]>)+40]
				obj4 = 0;
				// not recovered: Method not found @1833984
				bool flag2 = ex == null;
				sendPlayerBehaviorReportOptionsInternal = (SendPlayerBehaviorReportOptionsInternal)0;
				if (flag2)
				{
					goto IL_01a3;
				}
				object obj5 = array + 32;
				obj5 = onSendPlayerBehaviorReportCompleteCallback;
				// not recovered: Method not found @1833880
				Helper.AddCallback(out var clientDataPointer, obj3, array);
				bool flag3 = (object)this == null;
				obj2 = array;
				other = ref *(SendPlayerBehaviorReportOptions*)obj3;
				if (!flag3)
				{
					OnSendPlayerBehaviorReportCompleteCallbackInternal completionDelegate2 = OnSendPlayerBehaviorReportCompleteCallbackInternalImplementation.Delegate;
					Bindings.EOS_Reports_SendPlayerBehaviorReport(base.InnerHandle__BackingField, ref options2, clientDataPointer, completionDelegate2);
					Helper.Dispose(ref options2);
					return;
				}
			}
			obj3 = obj2;
			sendPlayerBehaviorReportOptionsInternal = (SendPlayerBehaviorReportOptionsInternal)0;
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
}
