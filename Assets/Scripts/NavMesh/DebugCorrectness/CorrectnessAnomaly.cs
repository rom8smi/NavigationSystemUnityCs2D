namespace Rts
{
    public class CorrectnessAnomaly
    {
        public string category;
        public string sceneName;
        public int step;
        public float severity;
        public string detail;

        public CorrectnessAnomaly()
        {
            category = "";
            sceneName = "";
            step = -1;
            severity = 0.0f;
            detail = "";
        }
    }
}
