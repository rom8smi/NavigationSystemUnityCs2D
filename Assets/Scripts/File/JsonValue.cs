using System.Collections.Generic;

namespace GenericCode
{
    // Flat pool-based JSON value (no pointers, index-based children)
    public struct JsonValue
    {
        public int type;
        public bool boolValue;
        public double numberValue;
        public string stringValue;
        public List<int> arrayIndices;
        public List<string> objectKeys;
        public List<int> objectValueIndices;
    }
}
