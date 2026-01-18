namespace SingleList
{
    internal class Node<T>
    {
        public T Data { get; set; } = default!;
        public Node<T>? Next { get; set; }

        public Node(T data)
        {
            Data = data;
        }
    }
}
