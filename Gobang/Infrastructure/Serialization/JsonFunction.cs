using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Text.Json;
using System.Text.Json.Serialization;
namespace Gobang.Infrastructure.Serialization
{
    public class Int2DArrayConverter : JsonConverter<int[,]>
    {
        public override int[,] Read(ref Utf8JsonReader reader, System.Type typeToConvert, JsonSerializerOptions options)
        {
            // 利用 System.Text.Json 先反序列化为 List<List<int>>
            var jagged = JsonSerializer.Deserialize<List<List<int>>>(ref reader, options);
            if (jagged == null || jagged.Count == 0)
            {
                throw new JsonException("解析二维数组失败，数据为空。");
            }

            int rows = jagged.Count;
            int cols = jagged[0].Count;
            var result = new int[rows, cols];

            for (int i = 0; i < rows; i++)
            {
                if (jagged[i].Count != cols)
                    throw new JsonException("二维数组的每行长度必须一致。");
                for (int j = 0; j < cols; j++)
                {
                    result[i, j] = jagged[i][j];
                }
            }
            return result;
        }
        public override void Write(Utf8JsonWriter writer, int[,] value, JsonSerializerOptions options)
        {
            writer.WriteStartArray();
            for (int i = 0; i < value.GetLength(0); i++)
            {
                writer.WriteStartArray();
                for (int j = 0; j < value.GetLength(1); j++)
                {
                    writer.WriteNumberValue(value[i, j]);
                }
                writer.WriteEndArray();
            }
            writer.WriteEndArray();
        }
    }
    public class Float2DArrayConverter : JsonConverter<float[,]>
    {
        public override float[,] Read(ref Utf8JsonReader reader, System.Type typeToConvert, JsonSerializerOptions options)
        {
            // 利用 System.Text.Json 先反序列化为 List<List<int>>
            var jagged = JsonSerializer.Deserialize<List<List<float>>>(ref reader, options);
            if (jagged == null || jagged.Count == 0)
            {
                throw new JsonException("解析二维数组失败，数据为空。");
            }

            int rows = jagged.Count;
            int cols = jagged[0].Count;
            var result = new float[rows, cols];

            for (int i = 0; i < rows; i++)
            {
                if (jagged[i].Count != cols)
                    throw new JsonException("二维数组的每行长度必须一致。");
                for (int j = 0; j < cols; j++)
                {
                    result[i, j] = jagged[i][j];
                }
            }
            return result;
        }
        public override void Write(Utf8JsonWriter writer, float[,] value, JsonSerializerOptions options)
        {
            writer.WriteStartArray();
            for (int i = 0; i < value.GetLength(0); i++)
            {
                writer.WriteStartArray();
                for (int j = 0; j < value.GetLength(1); j++)
                {
                    writer.WriteNumberValue(value[i, j]);
                }
                writer.WriteEndArray();
            }
            writer.WriteEndArray();
        }
    }
}