using Cpp2ILInjected;

namespace Epic.OnlineServices.P2P;

[Token(Token = "0x200087C")]
public delegate void OnIncomingPacketQueueFullCallback(ref OnIncomingPacketQueueFullInfo data);
