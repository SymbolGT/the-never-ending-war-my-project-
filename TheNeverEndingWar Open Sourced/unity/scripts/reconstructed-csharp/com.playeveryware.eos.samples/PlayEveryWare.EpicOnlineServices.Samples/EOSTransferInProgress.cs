using PlayEveryWare.EpicOnlineServices.Utility;
using UnityEngine;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[Token(Token = "0x2000048")]
public class EOSTransferInProgress
{
	[Token(Token = "0x400015E")]
	public const int FileMaxSizeBytes = 200000000;

	[Token(Token = "0x400015F")]
	[FieldOffset(Offset = "0x10")]
	public bool Download = true;

	[Token(Token = "0x4000160")]
	[FieldOffset(Offset = "0x14")]
	public uint CurrentIndex;

	[Token(Token = "0x4000161")]
	[FieldOffset(Offset = "0x18")]
	private byte[] _data;

	[Token(Token = "0x1700000F")]
	public byte[] Data
	{
		[Token(Token = "0x6000222")]
		[Address(RVA = "0x1C1F378", Offset = "0x1C1B378", Length = "0x8")]
		get
		{
			return _data;
		}
		[Token(Token = "0x6000223")]
		[Address(RVA = "0x1C1F380", Offset = "0x1C1B380", Length = "0x98")]
		set
		{
			if (value != null && value.Length >= 200000001)
			{
				// not recovered: Unmanaged memory load: [3CE3A78]
				object message = 0;
				Debug.LogError(message);
			}
			object obj = this + 24;
			obj = value;
			// not recovered: Method not found @1833880
		}
	}

	[Token(Token = "0x17000010")]
	public uint TotalSize
	{
		[Token(Token = "0x6000224")]
		[Address(RVA = "0x1C1F418", Offset = "0x1C1B418", Length = "0x34")]
		get
		{
			byte[] data = _data;
			if (_data != null)
			{
				bool flag = SafeTranslatorUtility.TryConvert(data.Length, out var output);
				return output;
			}
			return 0u;
		}
	}

	[Token(Token = "0x6000225")]
	[Address(RVA = "0x1C1F44C", Offset = "0x1C1B44C", Length = "0x44")]
	public bool IsDone()
	{
		byte[] data = _data;
		bool flag = _data == null;
		uint num = (uint)(int)_data;
		if (!flag)
		{
			bool flag2 = SafeTranslatorUtility.TryConvert(data.Length, out var output);
			num = output;
		}
		object obj = num - CurrentIndex;
		return obj == null;
	}

	[Token(Token = "0x6000226")]
	[Address(RVA = "0x1C1F490", Offset = "0x1C1B490", Length = "0x10")]
	public EOSTransferInProgress()
	{
	}
}
