using Cpp2ILInjected;
using UnityEngine;

namespace Oculus.Platform;

[Token(Token = "0x2000019")]
public class CallbackRunner : MonoBehaviour
{
	[Token(Token = "0x400001B")]
	[FieldOffset(Offset = "0x20")]
	public bool IsPersistantBetweenSceneLoads;

	[Token(Token = "0x6000065")]
	[Address(RVA = "0x2F633DC", Offset = "0x2F5F3DC", Length = "0xE4")]
	private void Awake()
	{
	}

	[Token(Token = "0x6000066")]
	[Address(RVA = "0x2F634C0", Offset = "0x2F5F4C0", Length = "0x4C")]
	private void Update()
	{
	}

	[Token(Token = "0x6000067")]
	[Address(RVA = "0x2F6350C", Offset = "0x2F5F50C", Length = "0x4C")]
	private void OnApplicationQuit()
	{
	}

	[Token(Token = "0x6000068")]
	[Address(RVA = "0x2F63558", Offset = "0x2F5F558", Length = "0x10")]
	public CallbackRunner()
	{
	}
}
