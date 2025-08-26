using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace GamePlanBackend.Infrastructure.Utils
{
    public static class JsonParseHelpers
    {
        public static string? UnwrapIfDoubleEncoded(string? s)
        {
            if (string.IsNullOrWhiteSpace(s)) return s;
            s = s.Trim();
            // Looks like a quoted JSON string with escapes → unwrap once
            if (s.Length >= 2 && s[0] == '"' && s[^1] == '"' && s.Contains("\\\""))
                return JsonConvert.DeserializeObject<string>(s);
            return s;
        }

        public static List<string>? TryParseStringList(string? json, params string[] keys)
        {
            json = UnwrapIfDoubleEncoded(json);
            if (string.IsNullOrWhiteSpace(json)) return null;

            var t = JToken.Parse(json);
            if (t.Type != JTokenType.Array) return null;

            var arr = (JArray)t;
            if (arr.Count == 0) return new List<string>();

            if (arr.First!.Type == JTokenType.String)
                return arr.ToObject<List<string>>();

            if (arr.First!.Type == JTokenType.Object)
            {
                var list = new List<string>();
                foreach (var o in arr)
                {
                    var obj = (JObject)o;
                    foreach (var k in keys)
                    {
                        if (obj.TryGetValue(k, out var v) && v.Type == JTokenType.String)
                        {
                            var val = v.ToString();
                            if (!string.IsNullOrWhiteSpace(val)) list.Add(val);
                            break;
                        }
                    }
                }
                return list;
            }

            return null;
        }

        public static List<int>? TryParseIntList(string? json)
        {
            json = UnwrapIfDoubleEncoded(json);
            if (string.IsNullOrWhiteSpace(json)) return null;

            var t = JToken.Parse(json);
            if (t.Type != JTokenType.Array) return null;

            var list = new List<int>();
            foreach (var el in (JArray)t)
            {
                if (el.Type == JTokenType.Integer)
                {
                    list.Add(el.Value<int>());
                }
                else if (el.Type == JTokenType.String && int.TryParse(el.Value<string>(), out var n))
                {
                    list.Add(n);
                }
                else if (el.Type == JTokenType.Object)
                {
                    var obj = (JObject)el;
                    if (obj.TryGetValue("value", out var v) && v.Type == JTokenType.Integer)
                    {
                        list.Add(v.Value<int>());
                        continue;
                    }
                    foreach (var p in obj.Properties())
                    {
                        if (int.TryParse(p.Value.ToString(), out var m))
                        {
                            list.Add(m);
                            break;
                        }
                    }
                }
            }
            return list;
        }

        public static T? TryParse<T>(string? json)
        {
            json = UnwrapIfDoubleEncoded(json);
            if (string.IsNullOrWhiteSpace(json)) return default;
            try { return JsonConvert.DeserializeObject<T>(json); }
            catch { return default; }
        }

        /// <summary>
        /// Handles Dimensions in any of these shapes:
        /// ["A","B"]  OR  [{"dimension":"A"},{"dimension":"B"}]  OR  {"dimension":"A"}  OR  "A"
        /// </summary>
        public static List<string>? TryParseDimensions(string? json)
        {
            json = UnwrapIfDoubleEncoded(json);
            if (string.IsNullOrWhiteSpace(json)) return null;

            var token = JToken.Parse(json);

            if (token.Type == JTokenType.Array)
                return TryParseStringList(json, "dimension");

            if (token.Type == JTokenType.Object)
            {
                var dim = ((JObject)token).Value<string>("dimension");
                return !string.IsNullOrWhiteSpace(dim) ? new List<string> { dim! } : null;
            }

            if (token.Type == JTokenType.String)
            {
                var dim = token.Value<string>();
                return !string.IsNullOrWhiteSpace(dim) ? new List<string> { dim! } : null;
            }

            return null;
        }
    }
}
