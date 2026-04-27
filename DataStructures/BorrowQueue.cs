namespace MovieLibrary.DataStructures
{
    public class BorrowQueue
    {
        private Dictionary<string, Queue<string>> waitingLists = new();

        public void Enqueue(string movieID, string username)
        {
            if (!waitingLists.ContainsKey(movieID))
                waitingLists[movieID] = new Queue<string>();
            waitingLists[movieID].Enqueue(username);
        }

        public string? Dequeue(string movieID)
        {
            if (!waitingLists.ContainsKey(movieID) || waitingLists[movieID].Count == 0) return null;
            return waitingLists[movieID].Dequeue();
        }

        public int GetQueueCount(string movieID)
        {
            if (!waitingLists.ContainsKey(movieID)) return 0;
            return waitingLists[movieID].Count;
        }

        public List<string> GetWaitingList(string movieID)
        {
            if (!waitingLists.ContainsKey(movieID)) return new List<string>();
            return waitingLists[movieID].ToList();
        }

        public bool HasWaiting(string movieID) =>
            waitingLists.ContainsKey(movieID) && waitingLists[movieID].Count > 0;

        public void ClearQueue(string movieID)
        {
            if (waitingLists.ContainsKey(movieID)) waitingLists.Remove(movieID);
        }
    }
}
