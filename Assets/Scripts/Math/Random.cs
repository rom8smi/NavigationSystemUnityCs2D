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

        public int next_int()
        {
            seed = seed * 1103515245 + 12345;
            return (int)((uint)(seed / 65536) % 32768);
        }

        // min and max - inclusive
        public int next_int(int min, int max)
        {
            uint range = (uint)max - (uint)min + 1u;
            int result = min + (int)((uint)next_int() % range);

            if (result < min || result > max)
            {
                Debug.Log("Random::next_int " + result.ToString() + " " + min.ToString() + " " + max.ToString());
            }

            return result;
        }

        public float next_float()
        {
            return (float)(next_int()) / random_max;
        }

        public float next_float(float min, float max)
        {
            return (max - min) * next_float() + min;
        }

        public ulong get_seed()
        {
            return seed;
        }

        public void set_seed(ulong p_seed)
        {
            seed = p_seed;
        }

        public void set_seed_to_current_time(ulong p_seed_offset)
        {
            if (use_fixed_time_seed)
            {
                seed = fixed_time_seed_value + p_seed_offset;
                return;
            }

            seed = (ulong)DateTime.UtcNow.Ticks + p_seed_offset;
        }

        public static void set_fixed_time_seed(bool enabled, ulong seed_value)
        {
            use_fixed_time_seed = enabled;
            fixed_time_seed_value = seed_value;
        }
    }
}
