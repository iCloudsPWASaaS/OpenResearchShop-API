using System.Numerics;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Common.Helpers
{
    public class BigIntegerConverter : JsonConverter<BigInteger>
    {
        public override BigInteger Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType != JsonTokenType.String)
            {
                return BigInteger.Zero;
            }

            var value = reader.GetString();
            if (value == null)
            {
                return BigInteger.Zero;
            }

            return BigInteger.Parse(value);
        }

        public override void Write(Utf8JsonWriter writer, BigInteger value, JsonSerializerOptions options)
        {
            writer.WriteStringValue(value.ToString());
        }

        public static JsonSerializerOptions Options => new JsonSerializerOptions
        {
            Converters = { new BigIntegerConverter() },
        };
    }
}
