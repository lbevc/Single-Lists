using System.Collections;
using System.Collections.Generic;

namespace SingleList
{
    internal class GenericList<T> : IEnumerable<T>
    {
        private Node<T>? _head;
        private Node<T>? _tail;

        public void AddFront(T data)
        {
            var node = new Node<T>(data);

            if (_head is null)
            {
                _head = _tail = node;
            }
            else
            {
                node.Next = _head;
                _head = node;
            }
        }

        public IEnumerator<T> GetEnumerator()
        {
            var current = _head;
            while (current is not null)
            {
                yield return current.Data;
                current = current.Next;
            }
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}
