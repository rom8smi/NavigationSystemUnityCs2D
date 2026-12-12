using System.Collections.Generic;

namespace GenericCode
{
    public static class ListUtils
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
                for (int i = cur; i < sz; i++)
                {
                    list.Add(default(T));
                }
            }
        }
    }
}
