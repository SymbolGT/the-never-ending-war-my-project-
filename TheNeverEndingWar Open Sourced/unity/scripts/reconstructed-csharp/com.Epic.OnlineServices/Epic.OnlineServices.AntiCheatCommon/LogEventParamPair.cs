using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.AntiCheatCommon;

[Token(Token = "0x2000725")]
public struct LogEventParamPair
{
	[Token(Token = "0x1700072C")]
	public unsafe LogEventParamPairParamValue ParamValue
	{
		[CompilerGenerated]
		[Token(Token = "0x6001D9B")]
		[Address(RVA = "0x1BBA11C", Offset = "0x1BB611C", Length = "0x10")]
		readonly get
		{
			// not recovered: Method not found @3AE3D60
			LogEventParamPairParamValue result = default;
			return result;
		}
		[CompilerGenerated]
		[Token(Token = "0x6001D9C")]
		[Address(RVA = "0x1BBA12C", Offset = "0x1BB612C", Length = "0x20")]
		set
		{
			// not recovered: Method not found @3AE3E70
			object obj = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref this, 16));
			// not recovered: Method not found @1833880
		}
	}
}
