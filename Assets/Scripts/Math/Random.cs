using System;

namespace GenericCode
{
    public class ManualRandom
    {
        public ulong seed;
        public float random_max;
        public static bool use_fixed_time_seed = false;
        public static ulong fixed_time_seed_value = 0;

        public ManualRandom()
        {
            seed = 0;
            random_max = 32767.0f;
        }

        public ManualRandom(ulong p_seed)
        {
            seed = p_seed;
            random_max = 32767.0f;
        }

        public int NextInt()
        {
            seed = seed * 1103515245 + 12345;
            return (int)((uint)(seed / 65536) % 32768);
        }

        // min and max - inclusive
        public int NextInt(int min, int max)
        {
            uint range = (uint)max - (uint)min + 1u;
            int result = min + (int)((uint)NextInt() % range);

            if (result < min || result > max)
            {
                Debug.Log("Random::NextInt " + result.ToString() + " " + min.ToString() + " " + max.ToString());
            }

            return result;
        }

        public float NextFloat()
        {
            return (float)(NextInt()) / random_max;
        }

        public float NextFloat(float min, float max)
        {
            return (max - min) * NextFloat() + min;
        }

        public ulong GetSeed()
        {
            return seed;
        }

        public void SetSeed(ulong p_seed)
        {
            seed = p_seed;
        }

        public void SetSeedToCurrentTime(ulong p_seed_offset)
        {
            if (use_fixed_time_seed)
            {
                seed = fixed_time_seed_value + p_seed_offset;
                return;
            }

            seed = (ulong)DateTime.UtcNow.Ticks + p_seed_offset;
        }

        public static void SetFixedTimeSeed(bool enabled, ulong seed_value)
        {
            use_fixed_time_seed = enabled;
            fixed_time_seed_value = seed_value;
        }
    }
}
