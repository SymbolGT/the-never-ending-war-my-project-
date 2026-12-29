using Cpp2ILInjected;

namespace Epic.OnlineServices.RTC;

[Token(Token = "0x20002EB")]
public delegate void OnRoomStatisticsUpdatedCallback(ref RoomStatisticsUpdatedInfo data);
