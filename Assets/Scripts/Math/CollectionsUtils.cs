using System.Collections.Generic;

namespace Rts
{
    public static class CollectionsUtils
    {
        public static void Resize<T>(this List<T> list, int sz)
        {
            int cur = list.Count;
            if (sz < cur)
            {
                list.RemoveRange(sz, cur - sz);
            }
            else if (sz > cur)
            {
                if (list.Capacity < sz)
                {
                    list.Capacity = sz;
                }
                for (int i = cur; i < sz; i++)
                {
                    list.Add(default(T));
                }
            }
        }

        public static void Resize<T>(this List<T> list, int sz, T fillValue)
        {
            int cur = list.Count;
            if (sz < cur)
            {
                list.RemoveRange(sz, cur - sz);
            }
            else if (sz > cur)
            {
                if (list.Capacity < sz)
                {
                    list.Capacity = sz;
                }
                for (int i = cur; i < sz; i++)
                {
                    list.Add(fillValue);
                }
            }
        }

        public static void CopyFrom<T>(List<T> dest, List<T> source)
        {
            dest.Clear();
            int count = source.Count;
            if (dest.Capacity < count)
            {
                dest.Capacity = count;
            }
            for (int i = 0; i < count; i++)
            {
                dest.Add(source[i]);
            }
        }
    }
}
