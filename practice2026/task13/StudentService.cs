using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace task13
{
    public class StudentService
    {
        private static readonly JsonSerializerOptions _options = new JsonSerializerOptions
        {
            WriteIndented = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
            Converters = { new DateTimeConverter() }
        };

        public string SerializeStudent(Student student)
        {
            return JsonSerializer.Serialize(student, _options);
        }

        public Student DeserializeStudent(string json)
        {
            try
            {
                return JsonSerializer.Deserialize<Student>(json, _options);
            }
            catch (JsonException ex)
            {
                throw new InvalidOperationException($"Ошибка десериализации: {ex.Message}");
            }
        }

        public void SaveToFile(Student student, string filePath)
        {
            var json = SerializeStudent(student);
            File.WriteAllText(filePath, json, Encoding.UTF8);
        }

        public Student LoadFromFile(string filePath)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException($"Файл не найден: {filePath}");

            var json = File.ReadAllText(filePath, Encoding.UTF8);
            return DeserializeStudent(json);
        }
    }

    public class DateTimeConverter : JsonConverter<DateTime>
    {
        private const string Format = "dd.MM.yyyy";

        public override DateTime Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            return DateTime.ParseExact(reader.GetString(), Format, null);
        }

        public override void Write(Utf8JsonWriter writer, DateTime value, JsonSerializerOptions options)
        {
            writer.WriteStringValue(value.ToString(Format));
        }
    }
}


