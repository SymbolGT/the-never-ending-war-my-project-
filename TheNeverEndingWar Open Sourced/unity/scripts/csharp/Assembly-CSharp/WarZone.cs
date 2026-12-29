using Cpp2ILInjected;
using UnityEngine;

[Token(Token = "0x200022A")]
public class WarZone : MonoBehaviour
{
	[Token(Token = "0x400174E")]
	private static WarZone[] _0024gRKAmI;

	[Token(Token = "0x400174F")]
	[FieldOffset(Offset = "0x20")]
	public bool trench;

	[Token(Token = "0x4001750")]
	[FieldOffset(Offset = "0x21")]
	public bool treeline;

	[Token(Token = "0x4001751")]
	[FieldOffset(Offset = "0x22")]
	public bool plains;

	[Token(Token = "0x6001279")]
	[Address(RVA = "0x1A62808", Offset = "0x1A5E808", Length = "0x80")]
	public bool _0024OuRpsO(Vector3 _1)
	{
		return false;
	}

	[Token(Token = "0x600127A")]
	[Address(RVA = "0x1A62888", Offset = "0x1A5E888", Length = "0x88")]
	public static bool _0024xEzOEk(Vector3 _1)
	{
		return false;
	}

	[Token(Token = "0x600127B")]
	[Address(RVA = "0x1A5AE10", Offset = "0x1A56E10", Length = "0x18C")]
	public static WarZone _0024dIlSQi(Vector3 _1)
	{
		return null;
	}

	[Token(Token = "0x600127C")]
	[Address(RVA = "0x1A62910", Offset = "0x1A5E910", Length = "0xF0")]
	private void OnDrawGizmos()
	{
	}

	[Token(Token = "0x600127D")]
	[Address(RVA = "0x1A62A00", Offset = "0x1A5EA00", Length = "0x8")]
	public WarZone()
	{
	}
}
