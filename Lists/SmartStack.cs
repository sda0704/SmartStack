using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lists
{
    internal class SmartStack<T> : IEnumerable<T>
    {
        private T[] _items;

        private int _count;

        public SmartStack()
        {
            _items = new T[4];
            _count = 0;
        }

        public SmartStack(int capacity)
        {
            if (capacity < 0)
            {
                throw new ArgumentException("Емкость не может быть отрицательной");
            }
            _items = new T[capacity];
            _count = 0;
        }

        public SmartStack(IEnumerable<T> collection)
        {
            if (collection == null)
            {
                throw new ArgumentNullException(nameof(collection));
            }
            T[] tempArray = collection.ToArray();
            _items = new T[tempArray.Length];
            for (int i = 0; i < tempArray.Length; i++)
            {
                _items[i] = tempArray[i];
            }
            _count = tempArray.Length;
        }
        public void Push(T item)
        {
            if (_count == _items.Length)
            {
                int newCapacity = _items.Length * 2;
                Array.Resize(ref _items, newCapacity);

            }
            _items[_count] = item;
            _count++;
        }
        public void PushRange(IEnumerable<T> items)
        {
            if (items == null)
            {
                throw new ArgumentNullException(nameof(items));
            }

            T[] itemsArray = items.ToArray();
            int itemsCount = itemsArray.Length;

            if (itemsCount == 0) return;

            if (_count + itemsCount > _items.Length)
            {
                int newCapacity = Math.Max(_items.Length * 2, _count + itemsCount);
                Array.Resize(ref _items, newCapacity);
            }

        
            for (int i = 0; i < itemsCount; i++)
            {
                _items[_count + i] = itemsArray[itemsCount - 1 - i]; 
            }
            _count += itemsCount;
        }

        public T Pop()
        {
            if (_count == 0)
            {
                throw new InvalidOperationException("Стек пуст");

            }

            _count--;
            T item = _items[_count];

            _items[_count] = default(T);
            return item;
        }

        public T Peek()
        {
            if(_count == 0)
            {
                throw new InvalidOperationException("Стек пуст");
            }
            return _items[_count - 1];
        }
        public bool Contains(T item) 
        {
            EqualityComparer<T> comparer = EqualityComparer<T>.Default;

            for (int i = 0; i < _count; i++)
            {
                if (comparer.Equals(_items[i], item))
                    return true;
            }
            return false;
        }

        public int Count
        {
            get { return _count; }
        }
        public int Capacity
        {
            get { return _items.Length; }
        }

       public IEnumerator<T> GetEnumerator()
        {
            for (int i = _count -1; i>= 0; i--)
            {
                yield return _items[i];
            }
        }
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
