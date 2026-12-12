using System.Collections.Generic;

namespace GenericCode
{
    public class JsonDocument
    {
        public List<JsonValue> values;
        public int rootIndex;

        public JsonDocument()
        {
            values = new List<JsonValue>();
            rootIndex = -1;
        }

        public bool TryGetField(int objectIndex, string key, out int outValueIndex)
        {
            outValueIndex = -1;
            if (objectIndex < 0 || objectIndex >= values.Count ||
                values[objectIndex].type != JsonValueTypes.OBJECT_VALUE)
            {
                return false;
            }

            int objectKeysCount = values[objectIndex].objectKeys.Count;
            for (int i = 0; i < objectKeysCount; i++)
            {
                if (values[objectIndex].objectKeys[i] == key)
                {
                    outValueIndex = values[objectIndex].objectValueIndices[i];
                    return true;
                }
            }

            return false;
        }

        public bool TryGetString(int objectIndex, string key, out string outValue)
        {
            outValue = "";
            int valueIndex = -1;
            if (!TryGetField(objectIndex, key, out valueIndex) ||
                values[valueIndex].type != JsonValueTypes.STRING_VALUE)
            {
                return false;
            }

            outValue = values[valueIndex].stringValue;
            return true;
        }

        public bool TryGetInt(int objectIndex, string key, out int outValue)
        {
            outValue = 0;
            int valueIndex = -1;
            if (!TryGetField(objectIndex, key, out valueIndex) ||
                values[valueIndex].type != JsonValueTypes.NUMBER_VALUE)
            {
                return false;
            }

            outValue = (int)values[valueIndex].numberValue;
            return true;
        }

        public bool TryGetFloat(int objectIndex, string key, out float outValue)
        {
            outValue = 0.0f;
            int valueIndex = -1;
            if (!TryGetField(objectIndex, key, out valueIndex) ||
                values[valueIndex].type != JsonValueTypes.NUMBER_VALUE)
            {
                return false;
            }

            outValue = (float)values[valueIndex].numberValue;
            return true;
        }

        public bool TryGetBool(int objectIndex, string key, out bool outValue)
        {
            outValue = false;
            int valueIndex = -1;
            if (!TryGetField(objectIndex, key, out valueIndex) ||
                values[valueIndex].type != JsonValueTypes.BOOL_VALUE)
            {
                return false;
            }

            outValue = values[valueIndex].boolValue;
            return true;
        }

        public bool TryGetArray(int objectIndex, string key, out int outArrayIndex)
        {
            outArrayIndex = -1;
            int valueIndex = -1;
            if (!TryGetField(objectIndex, key, out valueIndex) ||
                values[valueIndex].type != JsonValueTypes.ARRAY_VALUE)
            {
                return false;
            }

            outArrayIndex = valueIndex;
            return true;
        }
    }
}
