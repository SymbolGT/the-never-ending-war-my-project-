using System;

namespace Epic.OnlineServices;

[Token(Token = "0x2000021")]
public sealed class ContinuanceToken : Handle
{
	[Token(Token = "0x600034A")]
	[Address(RVA = "0x1B472B4", Offset = "0x1B432B4", Length = "0x8")]
	public ContinuanceToken()
	{
	}

	[Token(Token = "0x600034B")]
	[Address(RVA = "0x1B472BC", Offset = "0x1B432BC", Length = "0x28")]
	public ContinuanceToken(IntPtr innerHandle)
	{
		base.InnerHandle__BackingField = innerHandle;
	}

	[Token(Token = "0x600034C")]
	[Address(RVA = "0x1B472E4", Offset = "0x1B432E4", Length = "0xB0")]
	public Result ToString(out Utf8String outBuffer)
	{
		IntPtr intPtr = Helper.AddAllocation(8192);
		if ((object)this != null)
		{
			int inOutBufferLength = default;
			Result result = Bindings.EOS_ContinuanceToken_ToString(base.InnerHandle__BackingField, intPtr, ref inOutBufferLength);
			Helper.Get(intPtr, out outBuffer);
			IntPtr value = default;
			Helper.Dispose(ref value);
			return result;
		}
		NullReferenceException ex = new NullReferenceException();
		return (Result)ex;
	}

	[Token(Token = "0x600034D")]
	[Address(RVA = "0x1B47394", Offset = "0x1B43394", Length = "0x74")]
	public override string ToString()
	{
		Result result = ToString(out var _);
		return (Utf8String)null;
	}

	[Token(Token = "0x600034E")]
	[Address(RVA = "0x1B47408", Offset = "0x1B43408", Length = "0x48")]
	public override string ToString(string format, IFormatProvider formatProvider)
	{
		if (format != null)
		{
			if ((object)this != null)
			{
				nint num = (nint)this;
				// not recovered: Indirect call: [v9 @ X8_v2 (Il2CppClass<Epic.OnlineServices.ContinuanceToken>)+160] (should have been resolved before IL gen)
				object arg = default;
				return string.Format(format, arg);
			}
		}
		else if ((object)this != null)
		{
			nint num2 = (nint)this;
			// not recovered: Unmanaged memory load: [v36 @ X8_v1 (Il2CppClass<Epic.OnlineServices.ContinuanceToken>)+160]
			object obj = 0;
			// not recovered: Unmanaged memory load: [v36 @ X8_v1 (Il2CppClass<Epic.OnlineServices.ContinuanceToken>)+168]
			object obj2 = 0;
			// not recovered: Indirect jump: v37 @ X2_v1 (should have been resolved before IL gen)
		}
		return (string)(object)new NullReferenceException();
	}

	[Token(Token = "0x600034F")]
	[Address(RVA = "0x1B47450", Offset = "0x1B43450", Length = "0x1C")]
	public static explicit operator Utf8String(ContinuanceToken continuanceToken)
	{
		bool flag = (object)continuanceToken == null;
		Utf8String result = (Utf8String)continuanceToken;
		if (!flag)
		{
			Result result2 = continuanceToken.ToString(out var outBuffer);
			result = outBuffer;
		}
		return result;
	}
}
