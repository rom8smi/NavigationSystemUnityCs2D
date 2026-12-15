using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Rts
{
    public static class JsonParser
    {
        public static bool TryParse(string text, JsonDocument outDoc, out string outError)
        {
            outDoc.values.Clear();
            outDoc.rootIndex = -1;
            outError = "";

            int pos = 0;
            if (!ParseValue(text, ref pos, outDoc, out outDoc.rootIndex, out outError))
            {
                return false;
            }

            SkipWhitespace(text, ref pos);
            if (pos != text.Length)
            {
                outError = "Trailing characters at position " + pos.ToString();
                return false;
            }

            return true;
        }

        static void SkipWhitespace(string text, ref int pos)
        {
            while (pos < text.Length && char.IsWhiteSpace(text[pos]))
            {
                pos++;
            }
        }

        static bool ParseStringLiteral(string text, ref int pos, out string outStr, out string outError)
        {
            outStr = "";
            outError = "";
            if (pos >= text.Length || text[pos] != '"')
            {
                outError = "Expected '\"' at position " + pos.ToString();
                return false;
            }

            pos++;
            StringBuilder builder = new StringBuilder();

            while (pos < text.Length)
            {
                char c = text[pos++];
                if (c == '"')
                {
                    outStr = builder.ToString();
                    return true;
                }

                if (c == '\\')
                {
                    if (pos >= text.Length)
                    {
                        outError = "Unterminated escape sequence";
                        return false;
                    }

                    char esc = text[pos++];
                    if (esc == '"' || esc == '\\' || esc == '/')
                    {
                        builder.Append(esc);
                    }
                    else if (esc == 'n')
                    {
                        builder.Append('\n');
                    }
                    else if (esc == 'r')
                    {
                        builder.Append('\r');
                    }
                    else if (esc == 't')
                    {
                        builder.Append('\t');
                    }
                    else if (esc == 'b')
                    {
                        builder.Append('\b');
                    }
                    else if (esc == 'f')
                    {
                        builder.Append('\f');
                    }
                    else
                    {
                        builder.Append(esc);
                    }
                }
                else
                {
                    builder.Append(c);
                }
            }

            outError = "Unterminated string literal";
            return false;
        }

        static bool ParseArray(string text, ref int pos, JsonDocument doc, out int outIndex, out string outError)
        {
            outIndex = -1;
            outError = "";
            pos++; // skip '['
            int arrayIndex = doc.values.Count;
            doc.values.Add(new JsonValue
            {
                type = JsonValueTypes.ARRAY_VALUE,
                boolValue = false,
                numberValue = 0.0,
                stringValue = "",
                arrayIndices = new List<int>(),
                objectKeys = new List<string>(),
                objectValueIndices = new List<int>()
            });

            SkipWhitespace(text, ref pos);
            if (pos < text.Length && text[pos] == ']')
            {
                pos++;
                outIndex = arrayIndex;
                return true;
            }

            while (pos < text.Length)
            {
                int previousPos = pos;
                int elemIndex = -1;
                if (!ParseValue(text, ref pos, doc, out elemIndex, out outError))
                {
                    return false;
                }

                doc.values[arrayIndex].arrayIndices.Add(elemIndex);

                SkipWhitespace(text, ref pos);
                if (pos < text.Length && text[pos] == ',')
                {
                    pos++;
                }
                else if (pos < text.Length && text[pos] == ']')
                {
                    pos++;
                    outIndex = arrayIndex;
                    return true;
                }
                else
                {
                    outError = "Expected ',' or ']' in array at position " + pos.ToString();
                    return false;
                }

                if (pos <= previousPos)
                {
                    outError = "JSON parser made no progress";
                    return false;
                }
            }

            outError = "Unterminated array";
            return false;
        }

        static bool ParseObject(string text, ref int pos, JsonDocument doc, out int outIndex, out string outError)
        {
            outIndex = -1;
            outError = "";
            pos++; // skip '{'
            int objectIndex = doc.values.Count;
            doc.values.Add(new JsonValue
            {
                type = JsonValueTypes.OBJECT_VALUE,
                boolValue = false,
                numberValue = 0.0,
                stringValue = "",
                arrayIndices = new List<int>(),
                objectKeys = new List<string>(),
                objectValueIndices = new List<int>()
            });

            SkipWhitespace(text, ref pos);
            if (pos < text.Length && text[pos] == '}')
            {
                pos++;
                outIndex = objectIndex;
                return true;
            }

            while (pos < text.Length)
            {
                int previousPos = pos;
                SkipWhitespace(text, ref pos);
                string key = "";
                if (!ParseStringLiteral(text, ref pos, out key, out outError))
                {
                    return false;
                }

                SkipWhitespace(text, ref pos);
                if (pos >= text.Length || text[pos] != ':')
                {
                    outError = "Expected ':' after key '" + key + "' at position " + pos.ToString();
                    return false;
                }

                pos++;

                int valIndex = -1;
                if (!ParseValue(text, ref pos, doc, out valIndex, out outError))
                {
                    return false;
                }

                doc.values[objectIndex].objectKeys.Add(key);
                doc.values[objectIndex].objectValueIndices.Add(valIndex);

                SkipWhitespace(text, ref pos);
                if (pos < text.Length && text[pos] == ',')
                {
                    pos++;
                }
                else if (pos < text.Length && text[pos] == '}')
                {
                    pos++;
                    outIndex = objectIndex;
                    return true;
                }
                else
                {
                    outError = "Expected ',' or '}' in object at position " + pos.ToString();
                    return false;
                }

                if (pos <= previousPos)
                {
                    outError = "JSON parser made no progress";
                    return false;
                }
            }

            outError = "Unterminated object";
            return false;
        }

        static bool ParseNumber(string text, ref int pos, JsonDocument doc, out int outIndex, out string outError)
        {
            outIndex = -1;
            outError = "";
            int start = pos;
            if (pos < text.Length && text[pos] == '-')
            {
                pos++;
            }

            while (pos < text.Length && char.IsDigit(text[pos]))
            {
                pos++;
            }

            if (pos < text.Length && text[pos] == '.')
            {
                pos++;
                while (pos < text.Length && char.IsDigit(text[pos]))
                {
                    pos++;
                }
            }

            if (pos < text.Length && (text[pos] == 'e' || text[pos] == 'E'))
            {
                pos++;
                if (pos < text.Length && (text[pos] == '+' || text[pos] == '-'))
                {
                    pos++;
                }

                while (pos < text.Length && char.IsDigit(text[pos]))
                {
                    pos++;
                }
            }

            string numberText = text.Substring(start, pos - start);
            double val = 0.0;
            if (!double.TryParse(numberText, NumberStyles.Float, CultureInfo.InvariantCulture, out val))
            {
                outError = "Invalid number at position " + start.ToString();
                return false;
            }

            outIndex = doc.values.Count;
            doc.values.Add(new JsonValue
            {
                type = JsonValueTypes.NUMBER_VALUE,
                boolValue = false,
                numberValue = val,
                stringValue = "",
                arrayIndices = new List<int>(),
                objectKeys = new List<string>(),
                objectValueIndices = new List<int>()
            });
            return true;
        }

        static bool ParseValue(string text, ref int pos, JsonDocument doc, out int outIndex, out string outError)
        {
            outIndex = -1;
            outError = "";
            SkipWhitespace(text, ref pos);
            if (pos >= text.Length)
            {
                outError = "Unexpected end of JSON input";
                return false;
            }

            char c = text[pos];
            if (c == '{')
            {
                return ParseObject(text, ref pos, doc, out outIndex, out outError);
            }

            if (c == '[')
            {
                return ParseArray(text, ref pos, doc, out outIndex, out outError);
            }

            if (c == '"')
            {
                string s = "";
                if (!ParseStringLiteral(text, ref pos, out s, out outError))
                {
                    return false;
                }

                outIndex = doc.values.Count;
                doc.values.Add(new JsonValue
                {
                    type = JsonValueTypes.STRING_VALUE,
                    boolValue = false,
                    numberValue = 0.0,
                    stringValue = s,
                    arrayIndices = new List<int>(),
                    objectKeys = new List<string>(),
                    objectValueIndices = new List<int>()
                });
                return true;
            }

            if (c == 't' && pos + 4 <= text.Length && string.CompareOrdinal(text, pos, "true", 0, 4) == 0)
            {
                pos += 4;
                outIndex = doc.values.Count;
                doc.values.Add(new JsonValue
                {
                    type = JsonValueTypes.BOOL_VALUE,
                    boolValue = true,
                    numberValue = 0.0,
                    stringValue = "",
                    arrayIndices = new List<int>(),
                    objectKeys = new List<string>(),
                    objectValueIndices = new List<int>()
                });
                return true;
            }

            if (c == 'f' && pos + 5 <= text.Length && string.CompareOrdinal(text, pos, "false", 0, 5) == 0)
            {
                pos += 5;
                outIndex = doc.values.Count;
                doc.values.Add(new JsonValue
                {
                    type = JsonValueTypes.BOOL_VALUE,
                    boolValue = false,
                    numberValue = 0.0,
                    stringValue = "",
                    arrayIndices = new List<int>(),
                    objectKeys = new List<string>(),
                    objectValueIndices = new List<int>()
                });
                return true;
            }

            if (c == 'n' && pos + 4 <= text.Length && string.CompareOrdinal(text, pos, "null", 0, 4) == 0)
            {
                pos += 4;
                outIndex = doc.values.Count;
                doc.values.Add(new JsonValue
                {
                    type = JsonValueTypes.NULL_VALUE,
                    boolValue = false,
                    numberValue = 0.0,
                    stringValue = "",
                    arrayIndices = new List<int>(),
                    objectKeys = new List<string>(),
                    objectValueIndices = new List<int>()
                });
                return true;
            }

            if (c == '-' || char.IsDigit(c))
            {
                return ParseNumber(text, ref pos, doc, out outIndex, out outError);
            }

            outError = "Unexpected character at position " + pos.ToString();
            return false;
        }
    }
}
