using System;
using BridgeVibrateDataSystem.Models.Sensor;
using BridgeVibrateDataSystem.Models.Simulation;

namespace BridgeVibrateDataSystem.Services
{
    public class TemperatureSensorGenerator : ISensorDataGenerator
    {
        private readonly Random _random = new Random();
        private EnvironmentParameters _environmentParameters;

        public string SensorType => "Temperature";
        public string SensorId { get; }
        public int SensorIdInt { get; }

        public TemperatureSensorGenerator(string sensorId, EnvironmentParameters environmentParameters)
        {
            _environmentParameters = environmentParameters;
            SensorId = sensorId;
            if (int.TryParse(sensorId, out int id))
            {
                SensorIdInt = id;
            }
        }

        public void UpdateEnvironmentParameters(EnvironmentParameters parameters)
        {
            _environmentParameters = parameters;
        }

        public object GenerateData()
        {
            return new TemperatureSensorData
            {
                SensorId = SensorId,
                SensorType = SensorType,
                Timestamp = DateTime.Now,
                SensorStatus = "NORMAL",
                Temperature = _environmentParameters.Temperature + (_random.NextDouble() - 0.5) * 0.2
            };
        }
    }

    public class HumiditySensorGenerator : ISensorDataGenerator
    {
        private readonly Random _random = new Random();
        private EnvironmentParameters _environmentParameters;

        public string SensorType => "Humidity";
        public string SensorId { get; }
        public int SensorIdInt { get; }

        public HumiditySensorGenerator(string sensorId, EnvironmentParameters environmentParameters)
        {
            _environmentParameters = environmentParameters;
            SensorId = sensorId;
            if (int.TryParse(sensorId, out int id))
            {
                SensorIdInt = id;
            }
        }

        public void UpdateEnvironmentParameters(EnvironmentParameters parameters)
        {
            _environmentParameters = parameters;
        }

        public object GenerateData()
        {
            return new HumiditySensorData
            {
                SensorId = SensorId,
                SensorType = SensorType,
                Timestamp = DateTime.Now,
                SensorStatus = "NORMAL",
                Humidity = _environmentParameters.Humidity + (_random.NextDouble() - 0.5) * 1.0
            };
        }
    }

    public class WindSpeedSensorGenerator : ISensorDataGenerator
    {
        private readonly Random _random = new Random();
        private EnvironmentParameters _environmentParameters;

        public string SensorType => "WindSpeed";
        public string SensorId { get; }
        public int SensorIdInt { get; }

        public WindSpeedSensorGenerator(string sensorId, EnvironmentParameters environmentParameters)
        {
            _environmentParameters = environmentParameters;
            SensorId = sensorId;
            if (int.TryParse(sensorId, out int id))
            {
                SensorIdInt = id;
            }
        }

        public void UpdateEnvironmentParameters(EnvironmentParameters parameters)
        {
            _environmentParameters = parameters;
        }

        public object GenerateData()
        {
            double baseDirection = _environmentParameters.WindDirection;
            double directionVariation = (_random.NextDouble() - 0.5) * 20;
            double windDirection = (baseDirection + directionVariation + 360) % 360;

            return new WindSpeedSensorData
            {
                SensorId = SensorId,
                SensorType = SensorType,
                Timestamp = DateTime.Now,
                SensorStatus = "NORMAL",
                WindSpeed = _environmentParameters.WindSpeed + (_random.NextDouble() - 0.5) * 0.3,
                WindDirection = windDirection
            };
        }
    }

    public class PressureSensorGenerator : ISensorDataGenerator
    {
        private readonly Random _random = new Random();
        private EnvironmentParameters _environmentParameters;

        public string SensorType => "Pressure";
        public string SensorId { get; }
        public int SensorIdInt { get; }

        public PressureSensorGenerator(string sensorId, EnvironmentParameters environmentParameters)
        {
            _environmentParameters = environmentParameters;
            SensorId = sensorId;
            if (int.TryParse(sensorId, out int id))
            {
                SensorIdInt = id;
            }
        }

        public void UpdateEnvironmentParameters(EnvironmentParameters parameters)
        {
            _environmentParameters = parameters;
        }

        public object GenerateData()
        {
            return new PressureSensorData
            {
                SensorId = SensorId,
                SensorType = SensorType,
                Timestamp = DateTime.Now,
                SensorStatus = "NORMAL",
                Pressure = _environmentParameters.Pressure + (_random.NextDouble() - 0.5) * 0.5
            };
        }
    }

    public class VibrationSensorGenerator : ISensorDataGenerator
    {
        private readonly RealisticBridgeVibrationSimulator _simulator;

        public string SensorType => "Vibration";
        public string SensorId { get; }
        public int SensorIdInt { get; }

        public VibrationSensorGenerator(string sensorId, RealisticBridgeVibrationSimulator simulator)
        {
            _simulator = simulator;
            SensorId = sensorId;
            if (int.TryParse(sensorId, out int id))
            {
                SensorIdInt = id;
            }
        }

        public void UpdateEnvironmentParameters(EnvironmentParameters parameters)
        {
        }

        public object GenerateData()
        {
            var vibrationData = _simulator.GenerateRealtimeData();
            return new VibrationSensorData
            {
                SensorId = SensorId,
                SensorType = SensorType,
                Timestamp = DateTime.Now,
                SensorStatus = vibrationData.SensorStatus,
                AccelerationX = vibrationData.AccelerationX,
                AccelerationY = vibrationData.AccelerationY,
                AccelerationZ = vibrationData.AccelerationZ,
                Frequency = vibrationData.Frequency,
                Displacement = vibrationData.Displacement,
                Strain = vibrationData.Strain
            };
        }
    }

    public class TrafficSensorGenerator : ISensorDataGenerator
    {
        private readonly Random _random = new Random();
        private VehicleParameters _vehicleParameters;
        private readonly RealisticBridgeVibrationSimulator _simulator;

        public string SensorType => "Traffic";
        public string SensorId { get; }
        public int SensorIdInt { get; }

        public TrafficSensorGenerator(string sensorId, VehicleParameters vehicleParameters, RealisticBridgeVibrationSimulator simulator)
        {
            _vehicleParameters = vehicleParameters;
            _simulator = simulator;
            SensorId = sensorId;
            if (int.TryParse(sensorId, out int id))
            {
                SensorIdInt = id;
            }
        }

        public void UpdateEnvironmentParameters(EnvironmentParameters parameters)
        {
        }

        public void UpdateVehicleParameters(VehicleParameters parameters)
        {
            _vehicleParameters = parameters;
        }

        public object GenerateData()
        {
            int vehicleCount = _simulator.GetCurrentVehicleCount();
            double averageSpeed = _simulator.GetCurrentAverageVehicleSpeedKmh();
            double trafficIntensity = _simulator.GetCurrentTrafficIntensity();

            if (vehicleCount <= 0 && trafficIntensity > 0)
            {
                vehicleCount = _random.Next(0, (int)(trafficIntensity * 3) + 1);
            }

            if (averageSpeed <= 0)
            {
                averageSpeed = Math.Max(20, _vehicleParameters.AverageSpeed);
            }

            return new TrafficSensorData
            {
                SensorId = SensorId,
                SensorType = SensorType,
                Timestamp = DateTime.Now,
                SensorStatus = "NORMAL",
                VehicleCount = vehicleCount,
                AverageSpeed = averageSpeed,
                TrafficIntensity = trafficIntensity
            };
        }
    }

    public class DisplacementSensorGenerator : ISensorDataGenerator
    {
        private readonly RealisticBridgeVibrationSimulator _simulator;

        public string SensorType => "Displacement";
        public string SensorId { get; }
        public int SensorIdInt { get; }

        public DisplacementSensorGenerator(string sensorId, RealisticBridgeVibrationSimulator simulator)
        {
            _simulator = simulator;
            SensorId = sensorId;
            if (int.TryParse(sensorId, out int id))
            {
                SensorIdInt = id;
            }
        }

        public void UpdateEnvironmentParameters(EnvironmentParameters parameters)
        {
        }

        public object GenerateData()
        {
            var vibrationData = _simulator.GenerateRealtimeData();
            return new DisplacementSensorData
            {
                SensorId = SensorId,
                SensorType = SensorType,
                Timestamp = DateTime.Now,
                SensorStatus = vibrationData.SensorStatus,
                Displacement = vibrationData.Displacement
            };
        }
    }

    public class StrainSensorGenerator : ISensorDataGenerator
    {
        private readonly RealisticBridgeVibrationSimulator _simulator;

        public string SensorType => "Strain";
        public string SensorId { get; }
        public int SensorIdInt { get; }

        public StrainSensorGenerator(string sensorId, RealisticBridgeVibrationSimulator simulator)
        {
            _simulator = simulator;
            SensorId = sensorId;
            if (int.TryParse(sensorId, out int id))
            {
                SensorIdInt = id;
            }
        }

        public void UpdateEnvironmentParameters(EnvironmentParameters parameters)
        {
        }

        public object GenerateData()
        {
            var vibrationData = _simulator.GenerateRealtimeData();
            return new StrainSensorData
            {
                SensorId = SensorId,
                SensorType = SensorType,
                Timestamp = DateTime.Now,
                SensorStatus = vibrationData.SensorStatus,
                Strain = vibrationData.Strain
            };
        }
    }

    public class RainfallSensorGenerator : ISensorDataGenerator
    {
        private readonly Random _random = new Random();
        private EnvironmentParameters _environmentParameters;

        public string SensorType => "Rainfall";
        public string SensorId { get; }
        public int SensorIdInt { get; }

        public RainfallSensorGenerator(string sensorId, EnvironmentParameters environmentParameters)
        {
            _environmentParameters = environmentParameters;
            SensorId = sensorId;
            if (int.TryParse(sensorId, out int id))
            {
                SensorIdInt = id;
            }
        }

        public void UpdateEnvironmentParameters(EnvironmentParameters parameters)
        {
            _environmentParameters = parameters;
        }

        public object GenerateData()
        {
            double rainfall = 0;
            if (_environmentParameters.IsRaining)
            {
                rainfall = _environmentParameters.RainIntensity + (_random.NextDouble() - 0.5) * 5;
                rainfall = Math.Max(0, rainfall);
            }

            return new RainfallSensorData
            {
                SensorId = SensorId,
                SensorType = SensorType,
                Timestamp = DateTime.Now,
                SensorStatus = "NORMAL",
                Rainfall = rainfall
            };
        }
    }
}
