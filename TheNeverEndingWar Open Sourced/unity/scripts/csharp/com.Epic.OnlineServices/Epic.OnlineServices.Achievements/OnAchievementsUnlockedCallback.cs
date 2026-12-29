using Cpp2ILInjected;

namespace Epic.OnlineServices.Achievements;

[Token(Token = "0x200082B")]
public delegate void OnAchievementsUnlockedCallback(ref OnAchievementsUnlockedCallbackInfo data);
