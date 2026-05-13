using System.Collections.Concurrent;
namespace Cms.WebApi.Models
{
    public class WebSocketMessageQueue
    {
        //Queue
        private readonly static ConcurrentDictionary<string, ConcurrentQueue<Message>> userMessages = new ConcurrentDictionary<string, ConcurrentQueue<Message>>();
        
        private static int _maxCountMessages=200;

        /// <summary>
        ///  存储消息
        /// </summary>
        /// <param name="roomNum"></param>
        /// <param name="message"></param>
        public static void StoreMessage(string roomNum,Message message)
        {
          var queue = userMessages.GetOrAdd(roomNum,_ => new ConcurrentQueue<Message>());
            queue.Enqueue(message);
            while(queue.Count > _maxCountMessages)
            {
                queue.TryDequeue(out _);
            }

        }

        /// <summary>
        /// 获取
        /// </summary>
        /// <param name="roomNum"></param>
        /// <returns></returns>
        public static IEnumerable<Message> GetMessage(string roomNum)
        {
           if(userMessages.TryRemove(roomNum, out var queue))
     
           {
                return queue.ToList();
            }

           return Enumerable.Empty<Message>();
        }

    }
}
