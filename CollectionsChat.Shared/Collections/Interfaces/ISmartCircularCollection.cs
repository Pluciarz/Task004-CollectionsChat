namespace CollectionsChat.Shared.Collections.Interfaces
{
    public interface ISmartCircularCollection<T> : IEnumerable<T>
    {
        T this[int index] { get; set; }

        int Capacity { get; }
        int Count { get; }

        void Add(T item);
        void Clear();
        bool Remove(T item);
    }
}