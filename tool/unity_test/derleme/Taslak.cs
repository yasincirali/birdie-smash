// Unity'siz derleme kapısı için paket taslakları (derle.sh). Yalnız TÜR adları: üyeler bilinçli olarak yok,
// paket API'sine dokunan satırların hatası taban listesinde (derleme_taban.txt) durur. Amaç gövdeleri
// derletmek: Roslyn bildirim düzeyinde eksik tür görürse metot gövdelerini hiç bağlamaz ve
// CS0136 gibi hataları (#203) kaçırır. Painter2D ve LineCap Unity 2022+ API'si, 2021 modül DLL'lerinde yok.
namespace UnityEngine.UIElements { public class Painter2D { } public enum LineCap { Butt, Round } public enum LineJoin { Miter, Bevel, Round } public enum ArcDirection { Clockwise, CounterClockwise } }
namespace UnityEngine.Purchasing { public class Product { } public enum PurchaseFailureReason { Unknown } public enum InitializationFailureReason { Unknown } public interface IStoreController { } public interface IExtensionProvider { } public enum PurchaseProcessingResult { Complete, Pending } public class PurchaseEventArgs { } public interface IDetailedStoreListener { } public class ProductType { } public class ConfigurationBuilder { } public class UnityPurchasing { } }
namespace UnityEngine.Purchasing.Extension { public class PurchaseFailureDescription { } public class StandardPurchasingModule { } }
namespace Unity.Collections { public enum Allocator { Temp, Persistent } public struct NativeArray<T> { } }
namespace Unity.Networking.Transport { public struct NetworkDriver { } public struct NetworkPipeline { } public struct NetworkConnection { } public struct NetworkEndpoint { } public struct DataStreamReader { } public struct DataStreamWriter { } public enum NetworkEvent { } public class NetworkSettings { } public class ReliableSequencedPipelineStage { } }
namespace Unity.Networking.Transport.Relay { public struct RelayServerData { } }
namespace Unity.Services.Core { public class UnityServices { } public class InitializationOptions { } }
namespace Unity.Services.Authentication { public class AuthenticationService { } }
namespace Unity.Services.Leaderboards { public class LeaderboardsService { } }
namespace Unity.Services.Lobbies { public class LobbyService { } public class LobbyServiceException : System.Exception { } }
namespace Unity.Services.Lobbies.Models { public class Lobby { } public class Player { } public class DataObject { } public class PlayerDataObject { } }
namespace Unity.Services.Relay { public class RelayService { } public class RelayServiceException : System.Exception { } }
namespace Unity.Services.Relay.Models { public class Allocation { } public class JoinAllocation { } }
