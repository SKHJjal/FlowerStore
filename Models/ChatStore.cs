using System.Collections.Concurrent;

namespace FlowerStore.Models;

public static class ChatStore
{
    private static readonly ConcurrentQueue<ChatMessage> _messages = new();
    private const int MaxMessages = 50;

    public static void AddMessage(string user, string message)
    {
        var msg = new ChatMessage
        {
            User = user,
            Message = message,
            Timestamp = DateTime.Now
        };

        _messages.Enqueue(msg);

        while (_messages.Count > MaxMessages)
        {
            _messages.TryDequeue(out _);
        }
    }

    public static List<ChatMessage> GetHistory()
    {
        return _messages.ToList();
    }
}
