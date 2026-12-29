using System;

namespace Epic.OnlineServices;

[Token(Token = "0x2000022")]
public sealed class EpicAccountId : Handle
{
	[Token(Token = "0x6000350")]
	[Address(RVA = "0x1B4746C", Offset = "0x1B4346C", Length = "0x8")]
	public EpicAccountId()
	{
	}

	[Token(Token = "0x6000351")]
	[Address(RVA = "0x1B47474", Offset = "0x1B43474", Length = "0x28")]
	public EpicAccountId(IntPtr innerHandle)
	{
		base.InnerHandle__BackingField = innerHandle;
	}

	[Token(Token = "0x6000352")]
	[Address(RVA = "0x1B4749C", Offset = "0x1B4349C", Length = "0xA4")]
	public static EpicAccountId FromString(Utf8String accountIdString)
	{
		// not recovered: Unmanaged memory load: [3CDBC28]
		object obj = 0;
		IntPtr to = default;
		Helper.Set(accountIdString, ref to);
		IntPtr intPtr = Bindings.EOS_EpicAccountId_FromString(to);
		Helper.Dispose(ref to);
		// not recovered: Method not found @1EA0CC8
		EpicAccountId result = default;
		return result;
	}

	[Token(Token = "0x6000353")]
	[Address(RVA = "0x1B47540", Offset = "0x1B43540", Length = "0x4")]
	public static explicit operator EpicAccountId(Utf8String accountIdString)
	{
		return FromString(accountIdString);
	}

	[Token(Token = "0x6000354")]
	[Address(RVA = "0x1B47544", Offset = "0x1B43544", Length = "0x7C")]
	public bool IsValid()
	{
		if ((object)this != null)
		{
			int num = Bindings.EOS_EpicAccountId_IsValid(base.InnerHandle__BackingField);
			Helper.Get(num, out bool to);
			return to;
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	[Token(Token = "0x6000355")]
	[Address(RVA = "0x1B475C0", Offset = "0x1B435C0", Length = "0xB0")]
	public Result ToString(out Utf8String outBuffer)
	{
		IntPtr intPtr = Helper.AddAllocation(33);
		if ((object)this != null)
		{
			int inOutBufferLength = default;
			Result result = Bindings.EOS_EpicAccountId_ToString(base.InnerHandle__BackingField, intPtr, ref inOutBufferLength);
			Helper.Get(intPtr, out outBuffer);
			IntPtr value = default;
			Helper.Dispose(ref value);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x6000356")]
	[Address(RVA = "0x1B47670", Offset = "0x1B43670", Length = "0x74")]
	public override string ToString()
	{
		Result result = ToString(out var _);
		return (Utf8String)null;
	}

	[Token(Token = "0x6000357")]
	[Address(RVA = "0x1B476E4", Offset = "0x1B436E4", Length = "0x48")]
	public override string ToString(string format, IFormatProvider formatProvider)
	{
		if (format != null)
		{
			if ((object)this != null)
			{
				nint num = (nint)this;
				// not recovered: Indirect call: [v9 @ X8_v2 (Il2CppClass<Epic.OnlineServices.EpicAccountId>)+160] (should have been resolved before IL gen)
				object arg = default;
				return string.Format(format, arg);
			}
		}
		else if ((object)this != null)
		{
			nint num2 = (nint)this;
			// not recovered: Unmanaged memory load: [v36 @ X8_v1 (Il2CppClass<Epic.OnlineServices.EpicAccountId>)+160]
			object obj = 0;
			// not recovered: Unmanaged memory load: [v36 @ X8_v1 (Il2CppClass<Epic.OnlineServices.EpicAccountId>)+168]
			object obj2 = 0;
			// not recovered: Indirect jump: v37 @ X2_v1 (should have been resolved before IL gen)
		}
		return (string)(object)new NullReferenceException();
	}

	[Token(Token = "0x6000358")]
	[Address(RVA = "0x1B4772C", Offset = "0x1B4372C", Length = "0x1C")]
	public static explicit operator Utf8String(EpicAccountId accountId)
	{
		bool flag = (object)accountId == null;
		Utf8String result = (Utf8String)accountId;
		if (!flag)
		{
			Result result2 = accountId.ToString(out var outBuffer);
			result = outBuffer;
		}
		return result;
	}
}
