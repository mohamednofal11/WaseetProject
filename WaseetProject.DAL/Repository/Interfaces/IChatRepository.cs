using WaseetProject.DAL.Entities;

namespace WaseetProject.DAL.Repository.Interfaces
{
    public class ChatConversationRow
    {
        public int Id { get; set; }
        public int PropertyId { get; set; }
        public string PropertyTitle { get; set; } = string.Empty;
        public int SenderId { get; set; }
        public int ReceiverId { get; set; }
        public string? LastBody { get; set; }
        public DateTime? LastAt { get; set; }
        public int UnreadCount { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public interface IChatRepository
    {
        Task<Inquiry?> GetChatAsync(int id, CancellationToken ct = default);
        Task<Inquiry?> FindChatAsync(int propertyId, int senderId, CancellationToken ct = default);
        Task<List<ChatConversationRow>> GetConversationsAsync(int userId, CancellationToken ct = default);
        Task<List<InquiryMessage>> GetMessagesAsync(int inquiryId, int afterId, int take, CancellationToken ct = default);
        Task<int> MarkReadAsync(int inquiryId, int readerId, CancellationToken ct = default);
        Task<int> CountSentSinceAsync(int senderId, DateTime since, CancellationToken ct = default);
        Task<int> CountUnreadAsync(int userId, CancellationToken ct = default);
        void AddInquiry(Inquiry inquiry);
        void AddMessage(InquiryMessage message);
        Task<int> CompleteAsync();
    }
}
