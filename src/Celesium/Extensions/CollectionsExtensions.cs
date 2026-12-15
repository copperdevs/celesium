using System.Collections;

namespace CopperDevs.Celesium;

public static class CollectionsExtensions
{
    extension<T>(IList<T> list)
    {
        public bool IsLast(T item)
        {
            if (list.Count == 0)
                return false;

            return list.Count > 0 && Equals(list[^1], item);
        }

        public bool IsFirst(T item)
        {
            if (list.Count == 0)
                return false;

            return list.Count > 0 && Equals(list[0], item);
        }
    }

    extension<T>(IEnumerable<T> enumerable)
    {
        public IEnumerable<T> AddToFront(T item)
        {
            T[] contents = [item!, .. (enumerable.ToGenericList() as T[])!];
            return contents;
        }
    }

    extension(IEnumerable enumerable)
    {
        public IEnumerable AddToFront<T>(T item)
        {
            object[] contents = [item!, .. enumerable.ToGenericList()];
            return contents;
        }

        public bool IsLast(object item)
        {
            var enumerator = enumerable.GetEnumerator();

            try
            {
                if (!enumerator.MoveNext())
                    return false;

                object? current;

                do
                {
                    current = enumerator.Current;
                } while (enumerator.MoveNext());

                return Equals(current, item);
            }
            finally
            {
                (enumerator as IDisposable)?.Dispose();
            }
        }

        public bool IsFirst(object item)
        {
            var enumerator = enumerable.GetEnumerator();

            try
            {
                return enumerator.MoveNext() &&
                       Equals(enumerator.Current, item);
            }
            finally
            {
                (enumerator as IDisposable)?.Dispose();
            }
        }

        public IList ToGenericList()
        {
            List<object?> list = [];

            var enumerator = enumerable.GetEnumerator();

            try
            {
                while (enumerator.MoveNext())
                    list.Add(enumerator.Current);
            }
            finally
            {
                (enumerator as IDisposable)?.Dispose();
            }

            return list;
        }
        
        public bool IsEmpty()
        {
            if (enumerable is ICollection nonGenericCollection)
                return nonGenericCollection.Count == 0;

            var enumerator = enumerable.GetEnumerator();

            try
            {
                return !enumerator.MoveNext();
            }
            finally
            {
                (enumerator as IDisposable)?.Dispose();
            }
        }
    }
}