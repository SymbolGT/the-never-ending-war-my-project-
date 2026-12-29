using System;
using Cpp2ILInjected;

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
	{
	}

	[Token(Token = "0x6000E53")]
	[Address(RVA = "0x1B76818", Offset = "0x1B72818", Length = "0xA0")]
	public Result AddProgression(ref AddProgressionOptions options)
	{
		return Result.Success;
	}

	[Token(Token = "0x6000E54")]
	[Address(RVA = "0x1B768B8", Offset = "0x1B728B8", Length = "0xAC")]
	public Result BeginSnapshot(ref BeginSnapshotOptions options, out uint outSnapshotId)
	{
		outSnapshotId = default;
		return Result.Success;
	}

	[Token(Token = "0x6000E55")]
	[Address(RVA = "0x1B76964", Offset = "0x1B72964", Length = "0x17C")]
	public void DeleteSnapshot(ref DeleteSnapshotOptions options, object clientData, OnDeleteSnapshotCallback completionDelegate)
	{
	}

	[Token(Token = "0x6000E56")]
	[Address(RVA = "0x1B76AE0", Offset = "0x1B72AE0", Length = "0x9C")]
	public Result EndSnapshot(ref EndSnapshotOptions options)
	{
		return Result.Success;
	}

	[Token(Token = "0x6000E57")]
	[Address(RVA = "0x1B76B7C", Offset = "0x1B72B7C", Length = "0x178")]
	public void SubmitSnapshot(ref SubmitSnapshotOptions options, object clientData, OnSubmitSnapshotCallback completionDelegate)
	{
	}
}
