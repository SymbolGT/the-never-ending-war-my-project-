using System;

namespace Epic.OnlineServices;

[Token(Token = "0x2000026")]
public sealed class ProductUserId : Handle
{
	[Token(Token = "0x6000359")]
	[Address(RVA = "0x1B47748", Offset = "0x1B43748", Length = "0x8")]
	public ProductUserId()
	{
	}

	[Token(Token = "0x600035A")]
	[Address(RVA = "0x1B47750", Offset = "0x1B43750", Length = "0x28")]
	public ProductUserId(IntPtr innerHandle)
	{
		base.InnerHandle__BackingField = innerHandle;
	}

	[Token(Token = "0x600035B")]
	[Address(RVA = "0x1B47778", Offset = "0x1B43778", Length = "0xA4")]
	public static ProductUserId FromString(Utf8String productUserIdString)
	{
		// not recovered: Unmanaged memory load: [3CDBC30]
		object obj = 0;
		IntPtr to = default;
		Helper.Set(productUserIdString, ref to);
		IntPtr intPtr = Bindings.EOS_ProductUserId_FromString(to);
		Helper.Dispose(ref to);
		// not recovered: Method not found @1EA0CC8
		ProductUserId result = default;
		return result;
	}

	[Token(Token = "0x600035C")]
	[Address(RVA = "0x1B4781C", Offset = "0x1B4381C", Length = "0x4")]
	public static explicit operator ProductUserId(Utf8String productUserIdString)
	{
		return FromString(productUserIdString);
	}

	[Token(Token = "0x600035D")]
	[Address(RVA = "0x1B47820", Offset = "0x1B43820", Length = "0x7C")]
	public bool IsValid()
	{
		if ((object)this != null)
		{
			int num = Bindings.EOS_ProductUserId_IsValid(base.InnerHandle__BackingField);
			Helper.Get(num, out bool to);
			return to;
		}
		NullReferenceException ex = new NullReferenceException();
		return (byte)(int)ex != 0;
	}

	[Token(Token = "0x600035E")]
	[Address(RVA = "0x1B4789C", Offset = "0x1B4389C", Length = "0xB0")]
	public Result ToString(out Utf8String outBuffer)
	{
		IntPtr intPtr = Helper.AddAllocation(33);
		if ((object)this != null)
		{
			int inOutBufferLength = default;
			Result result = Bindings.EOS_ProductUserId_ToString(base.InnerHandle__BackingField, intPtr, ref inOutBufferLength);
			Helper.Get(intPtr, out outBuffer);
			IntPtr value = default;
			Helper.Dispose(ref value);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x600035F")]
	[Address(RVA = "0x1B4794C", Offset = "0x1B4394C", Length = "0x74")]
	public override string ToString()
	{
		Result result = ToString(out var _);
		return (Utf8String)null;
	}

	[Token(Token = "0x6000360")]
	[Address(RVA = "0x1B479C0", Offset = "0x1B439C0", Length = "0x48")]
	public override string ToString(string format, IFormatProvider formatProvider)
	{
		if (format != null)
		{
			if ((object)this != null)
			{
				nint num = (nint)this;
				// not recovered: Indirect call: [v9 @ X8_v2 (Il2CppClass<Epic.OnlineServices.ProductUserId>)+160] (should have been resolved before IL gen)
				object arg = default;
				return string.Format(format, arg);
			}
		}
		else if ((object)this != null)
		{
			nint num2 = (nint)this;
			// not recovered: Unmanaged memory load: [v36 @ X8_v1 (Il2CppClass<Epic.OnlineServices.ProductUserId>)+160]
			object obj = 0;
			// not recovered: Unmanaged memory load: [v36 @ X8_v1 (Il2CppClass<Epic.OnlineServices.ProductUserId>)+168]
			object obj2 = 0;
			// not recovered: Indirect jump: v37 @ X2_v1 (should have been resolved before IL gen)
		}
		return (string)(object)new NullReferenceException();
	}

	[Token(Token = "0x6000361")]
	[Address(RVA = "0x1B47A08", Offset = "0x1B43A08", Length = "0x1C")]
	public static explicit operator Utf8String(ProductUserId accountId)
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
