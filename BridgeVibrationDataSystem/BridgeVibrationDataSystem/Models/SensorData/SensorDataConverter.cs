using System.Text.Json;
using System.Text.Json.Serialization;

namespace BridgeVibrationDataSystem.Models.SensorData
{
    /// <summary>
    /// 传感器数据JSON转换器
    /// 根据sensorType字段自动反序列化为对应的传感器数据类型
    /// </summary>
    public class SensorDataConverter : JsonConverter<SensorDataBase>
    {
        public override SensorDataBase? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            // 如果当前是数组开始，直接跳过（这种情况不应该发生，但做防御性处理）
            if (reader.TokenType == JsonTokenType.StartArray)
            {
                throw new JsonException("SensorDataConverter cannot convert an array. The array should be handled by the caller.");
            }

            // 如果当前是 null，返回 null
            if (reader.TokenType == JsonTokenType.Null)
            {
                return null;
            }

            // 确保我们在对象开始
            if (reader.TokenType != JsonTokenType.StartObject)
            {
                throw new JsonException($"Expected StartObject, but got {reader.TokenType}");
            }

            // 先读取整个对象到一个临时变量
            using var doc = JsonDocument.ParseValue(ref reader);
            var root = doc.RootElement;

            if (!root.TryGetProperty("sensorType", out var sensorTypeElement))
            {
                throw new JsonException("Missing sensorType property");
            }

            string sensorType = sensorTypeElement.GetString() ?? string.Empty;
            string json = root.GetRawText();

            return sensorType switch
            {
                "Temperature" => JsonSerializer.Deserialize<TemperatureSensorData>(json, options),
                "Humidity" => JsonSerializer.Deserialize<HumiditySensorData>(json, options),
                "WindSpeed" => JsonSerializer.Deserialize<WindSpeedSensorData>(json, options),
                "Pressure" => JsonSerializer.Deserialize<PressureSensorData>(json, options),
                "AirPressure" => JsonSerializer.Deserialize<PressureSensorData>(json, options),
                "Vibration" => JsonSerializer.Deserialize<VibrationSensorData>(json, options),
                "Traffic" => JsonSerializer.Deserialize<TrafficSensorData>(json, options),
                "TrafficFlow" => JsonSerializer.Deserialize<TrafficSensorData>(json, options),
                "Displacement" => JsonSerializer.Deserialize<DisplacementSensorData>(json, options),
                "Strain" => JsonSerializer.Deserialize<StrainSensorData>(json, options),
                "Rainfall" => JsonSerializer.Deserialize<RainfallSensorData>(json, options),
                _ => throw new JsonException($"Unknown sensor type: {sensorType}")
            };
        }

        public override void Write(Utf8JsonWriter writer, SensorDataBase value, JsonSerializerOptions options)
        {
            JsonSerializer.Serialize(writer, value, value.GetType(), options);
        }
    }
}
