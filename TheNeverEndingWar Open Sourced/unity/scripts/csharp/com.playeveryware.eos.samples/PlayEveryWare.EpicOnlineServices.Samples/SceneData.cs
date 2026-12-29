using Cpp2ILInjected;
using UnityEngine;

namespace PlayEveryWare.EpicOnlineServices.Samples;

[CreateAssetMenu(fileName = "SceneData", menuName = "Scene Management/Scene Data", order = 1)]
[Token(Token = "0x200007A")]
public class SceneData : ScriptableObject
{
	[Token(Token = "0x4000214")]
	[FieldOffset(Offset = "0x18")]
	public SampleSceneInfo[] scenes;

	[Token(Token = "0x6000314")]
	[Address(RVA = "0x1C2FF30", Offset = "0x1C2BF30", Length = "0x8")]
	public SceneData()
	{
	}
}
