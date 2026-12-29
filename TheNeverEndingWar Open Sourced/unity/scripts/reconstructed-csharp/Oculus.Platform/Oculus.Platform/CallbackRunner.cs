using UnityEngine;

namespace Oculus.Platform;

[Token(Token = "0x2000019")]
public class CallbackRunner : MonoBehaviour
{
	[Token(Token = "0x400001B")]
	[FieldOffset(Offset = "0x20")]
	public bool IsPersistantBetweenSceneLoads = true;

	[Token(Token = "0x6000065")]
	[Address(RVA = "0x2F633DC", Offset = "0x2F5F3DC", Length = "0xE4")]
	private void Awake()
	{
		// not recovered: Unmanaged memory load: [3D0BD88]
		object obj = 0;
		// not recovered: Method not found @1F3A69C
		Object obj2 = default;
		if (obj2 != this)
		{
			// not recovered: Unmanaged memory load: [3D2A108]
			object message = 0;
			Debug.LogWarning(message);
		}
		if (~(IsPersistantBetweenSceneLoads ? 1u : 0u) == 0)
		{
			GameObject target = gameObject;
			Object.DontDestroyOnLoad(target);
		}
	}

	[Token(Token = "0x6000066")]
	[Address(RVA = "0x2F634C0", Offset = "0x2F5F4C0", Length = "0x4C")]
	private void Update()
	{
		Callback.RunCallbacks();
	}

	[Token(Token = "0x6000067")]
	[Address(RVA = "0x2F6350C", Offset = "0x2F5F50C", Length = "0x4C")]
	private void OnApplicationQuit()
	{
		Callback.OnApplicationQuit();
	}

	[Token(Token = "0x6000068")]
	[Address(RVA = "0x2F63558", Offset = "0x2F5F558", Length = "0x10")]
	public CallbackRunner()
	{
	}
}
