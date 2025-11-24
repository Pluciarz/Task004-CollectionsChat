namespace CollectionsChat.Shared.Collections.Interfaces
{
    public interface ISmartLinkedList<T> : IEnumerable<T>
    {
        int Count { get; }

        void AddFirst(T item);
        void AddLast(T item);
        void Clear();
        bool Remove(T item);
        T? RemoveFirst();
    }
}