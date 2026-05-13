using System;
using System.Collections.Generic;
using System.Linq;
using BridgeVibrateDataSystem.Models.Enum;
using BridgeVibrateDataSystem.Models.Sensor;
using BridgeVibrateDataSystem.Models.Simulation;

namespace BridgeVibrateDataSystem.Services
{
    public class RealisticBridgeVibrationSimulator
    {
        private readonly Random _random;
        private BridgeParameters _bridge;
        private readonly EnvironmentState _environment;
        private readonly List<Vehicle> _vehiclesOnBridge;
        private readonly DateTime _startTime;
        private double _structuralDamage;

        private bool _useCustomEnvironment;
        private bool _useCustomTraffic;
        private VehicleParameters _customVehicleParameters = new VehicleParameters();

        public RealisticBridgeVibrationSimulator(BridgeParameters bridge)
        {
            _random = new Random();
            _bridge = bridge;
            _environment = new EnvironmentState();
            _vehiclesOnBridge = new List<Vehicle>();
            _startTime = DateTime.Now;
            _structuralDamage = 0.0;
        }

        public VibrationData GenerateRealtimeData()
        {
            var now = DateTime.Now;
            double elapsedSeconds = (now - _startTime).TotalSeconds;

            UpdateEnvironment(now);
            UpdateVehicles(elapsedSeconds);

            double rainEffect = CalculateRainEffect();
            double totalLoad = CalculateTotalLoad(rainEffect);
            double windEffect = CalculateWindEffect(elapsedSeconds);
            double seismicEffect = CalculateSeismicEffect(elapsedSeconds);

            var response = CalculateStructuralResponse(totalLoad, windEffect, seismicEffect, rainEffect, elapsedSeconds);
            ApplySensorCharacteristics(response);

            response.Timestamp = now;
            response.Temperature = _environment.Temperature;
            response.Humidity = _environment.Humidity;
            response.WindSpeed = _environment.WindSpeed;
            response.VehicleCount = _vehiclesOnBridge.Count;

            if (string.IsNullOrWhiteSpace(response.SensorStatus))
            {
                response.SensorStatus = "NORMAL";
            }

            return response;
        }

        public void SetCustomEnvironment(double temperature, double humidity, double windSpeed, double pressure, bool isRaining, double rainIntensity)
        {
            _useCustomEnvironment = true;
            _environment.Temperature = temperature;
            _environment.Humidity = humidity;
            _environment.WindSpeed = windSpeed;
            _environment.Pressure = pressure;
            _environment.IsRaining = isRaining;
            _environment.RainIntensity = Math.Max(0, rainIntensity);
        }

        public void SetCustomTrafficIntensity(double intensity)
        {
            _useCustomTraffic = true;
            _customVehicleParameters.TrafficIntensity = Math.Max(0.1, Math.Min(3.0, intensity));
        }

        public void SetCustomVehicleParameters(VehicleParameters parameters)
        {
            _useCustomTraffic = true;
            _customVehicleParameters = NormalizeVehicleParameters(parameters);
        }

        public void EnableAutoMode()
        {
            _useCustomEnvironment = false;
            _useCustomTraffic = false;
        }

        private void UpdateEnvironment(DateTime now)
        {
            if (_useCustomEnvironment)
            {
                _environment.Temperature += (_random.NextDouble() - 0.5) * 0.1;
                _environment.Humidity += (_random.NextDouble() - 0.5) * 0.5;
                _environment.WindSpeed = Math.Max(0, _environment.WindSpeed + (_random.NextDouble() - 0.5) * 0.1);
                _environment.Pressure += (_random.NextDouble() - 0.5) * 0.5;
                return;
            }

            int hour = now.Hour;
            _environment.Temperature = 20 + 8 * Math.Sin(2 * Math.PI * (hour - 6) / 24.0) + (_random.NextDouble() - 0.5) * 2;
            _environment.Humidity = 60 + 20 * Math.Sin(2 * Math.PI * hour / 24.0) + (_random.NextDouble() - 0.5) * 10;

            double baseWind = 5 + 3 * Math.Sin(2 * Math.PI * hour / 24.0);
            double gustFactor = 1 + 0.3 * Math.Sin(2 * Math.PI * _random.NextDouble());
            _environment.WindSpeed = Math.Max(0, baseWind * gustFactor);
            _environment.Pressure = 1013 + (_random.NextDouble() - 0.5) * 20;

            if (_random.NextDouble() < 0.05)
            {
                _environment.IsRaining = true;
                _environment.RainIntensity = _random.NextDouble() * 50;
            }
            else if (_random.NextDouble() < 0.1)
            {
                _environment.IsRaining = false;
                _environment.RainIntensity = 0;
            }
        }

        private void UpdateVehicles(double time)
        {
            _vehiclesOnBridge.RemoveAll(v => v.Position > _bridge.Length);

            double trafficIntensity = _useCustomTraffic
                ? _customVehicleParameters.TrafficIntensity
                : GetTrafficIntensity(DateTime.Now.Hour);

            double arrivalProbability = trafficIntensity * 0.01;
            if (_random.NextDouble() < arrivalProbability)
            {
                _vehiclesOnBridge.Add(GenerateRandomVehicle(trafficIntensity));
            }

            foreach (var vehicle in _vehiclesOnBridge)
            {
                vehicle.Position += vehicle.Speed * 0.1;
                vehicle.DynamicLoadFactor = 1.0 + 0.15 * Math.Sin(2 * Math.PI * vehicle.Position / 5.0) * _bridge.RoughnessCoeff;
            }
        }

        private double GetTrafficIntensity(int hour)
        {
            if ((hour >= 7 && hour <= 9) || (hour >= 17 && hour <= 19))
            {
                return 3.0;
            }

            if (hour >= 22 || hour <= 5)
            {
                return 0.3;
            }

            return 1.0;
        }

        private Vehicle GenerateRandomVehicle(double trafficIntensity)
        {
            double rand = _random.NextDouble();
            VehicleType type;
            double weight;
            double speedKmh;

            if (_useCustomTraffic)
            {
                var customParameters = NormalizeVehicleParameters(_customVehicleParameters);
                double carThreshold = customParameters.CarRatio;
                double truckThreshold = carThreshold + customParameters.TruckRatio;

                if (rand < carThreshold)
                {
                    type = VehicleType.Car;
                    weight = 1.4 + _random.NextDouble() * 0.8;
                }
                else if (rand < truckThreshold)
                {
                    type = VehicleType.Truck;
                    weight = 8 + _random.NextDouble() * 10;
                }
                else
                {
                    type = VehicleType.HeavyTruck;
                    weight = 22 + _random.NextDouble() * 38;
                }

                double congestionPenalty = Math.Max(0, trafficIntensity - 1.0) * 4.0;
                double baseSpeed = Math.Max(20, customParameters.AverageSpeed - congestionPenalty);
                speedKmh = Math.Max(15, baseSpeed + (_random.NextDouble() - 0.5) * 12);
            }
            else if (rand < 0.6)
            {
                type = VehicleType.Car;
                weight = 1.5 + _random.NextDouble() * 0.5;
                speedKmh = 60 + _random.NextDouble() * 20;
            }
            else if (rand < 0.85)
            {
                type = VehicleType.Truck;
                weight = 8 + _random.NextDouble() * 7;
                speedKmh = 50 + _random.NextDouble() * 20;
            }
            else
            {
                type = VehicleType.HeavyTruck;
                weight = 20 + _random.NextDouble() * 35;
                speedKmh = 40 + _random.NextDouble() * 20;
            }

            return new Vehicle
            {
                Type = type,
                Weight = weight,
                Speed = speedKmh / 3.6,
                Position = 0,
                DynamicLoadFactor = 1.0
            };
        }

        private double CalculateTotalLoad(double rainEffect)
        {
            double totalLoad = 0;

            foreach (var vehicle in _vehiclesOnBridge)
            {
                double influenceFactor = 4 * vehicle.Position * (_bridge.Length - vehicle.Position) / Math.Pow(_bridge.Length, 2);
                totalLoad += vehicle.Weight * influenceFactor * vehicle.DynamicLoadFactor;
            }

            return (totalLoad / 100.0) * (1 + rainEffect * 0.08);
        }

        private double CalculateRainEffect()
        {
            if (!_environment.IsRaining)
            {
                return 0;
            }

            double normalizedRain = Math.Min(1.0, _environment.RainIntensity / 50.0);
            double normalizedHumidity = Math.Min(1.0, _environment.Humidity / 100.0);
            return normalizedRain * 0.7 + normalizedHumidity * 0.3;
        }

        private double CalculateWindEffect(double time)
        {
            double windSpeed = _environment.WindSpeed;
            double meanWindPressure = 0.5 * 1.25 * Math.Pow(windSpeed, 2);
            double vortexFreq = 0.2 * windSpeed / _bridge.Width;
            double vortexEffect = Math.Sin(2 * Math.PI * vortexFreq * time);
            double gustResponse = 0.3 * Math.Sin(2 * Math.PI * 0.1 * time) * (_random.NextDouble() - 0.5);
            return (meanWindPressure / 1000.0) * (1 + 0.5 * vortexEffect + gustResponse);
        }

        private double CalculateSeismicEffect(double time)
        {
            double backgroundNoise = 0.001 * Math.Sin(2 * Math.PI * 0.5 * time + _random.NextDouble());
            if (_random.NextDouble() < 0.001)
            {
                return backgroundNoise + 0.05 * Math.Sin(2 * Math.PI * 2 * time);
            }

            return backgroundNoise;
        }

        private VibrationData CalculateStructuralResponse(double load, double wind, double seismic, double rainEffect, double time)
        {
            var data = new VibrationData();

            double damageFreqReduction = 1 - _structuralDamage * 0.1;
            double freq1 = _bridge.NaturalFrequency * damageFreqReduction;
            double mode1 = load * Math.Sin(2 * Math.PI * freq1 * time);

            double freq2 = _bridge.NaturalFrequency * 2.7 * damageFreqReduction;
            double mode2 = load * 0.3 * Math.Sin(2 * Math.PI * freq2 * time);

            double freq3 = _bridge.NaturalFrequency * 4.2 * damageFreqReduction;
            double mode3 = wind * 0.2 * Math.Sin(2 * Math.PI * freq3 * time);

            double dampingRatio = _bridge.DampingRatio * (1 - _structuralDamage * 0.3);
            double dampingEffect = Math.Exp(-dampingRatio * 2 * Math.PI * freq1 * (time % 10));

            data.AccelerationZ = (mode1 + mode2 + seismic + rainEffect * 0.01 * Math.Sin(2 * Math.PI * 0.4 * time)) * dampingEffect;
            data.AccelerationY = (wind * 0.5 + mode3 + rainEffect * 0.004) * dampingEffect * 0.6;
            data.AccelerationX = (mode1 * 0.2 + wind * 0.3 + rainEffect * 0.003) * dampingEffect * 0.4;

            double omega = 2 * Math.PI * freq1;
            data.Displacement = -load * 1000 / Math.Pow(omega, 2);
            data.Displacement *= 1 + rainEffect * 0.12;

            double mechanicalStrain = load * 100;
            double thermalStrain = (_environment.Temperature - 20) * _bridge.ThermalExpansion * 1e6;
            data.Strain = mechanicalStrain + thermalStrain + rainEffect * 35;

            data.Frequency = freq1;

            if (_structuralDamage >= 0.25)
            {
                data.SensorStatus = "DAMAGE_DETECTED";
            }

            return data;
        }

        private void ApplySensorCharacteristics(VibrationData data)
        {
            double zeroDrift = 0.0001 * (_environment.Temperature - 20);
            double whiteNoise = GaussianRandom(0, 0.002);
            double resolution = 4.0 / 4096;
            double nonlinearity = Math.Abs(data.AccelerationZ) > 0.5 ? 0.02 : 0;

            data.AccelerationX += zeroDrift + whiteNoise;
            data.AccelerationY += zeroDrift + whiteNoise;
            data.AccelerationZ += zeroDrift + whiteNoise + nonlinearity;

            data.AccelerationX = Math.Round(data.AccelerationX / resolution) * resolution;
            data.AccelerationY = Math.Round(data.AccelerationY / resolution) * resolution;
            data.AccelerationZ = Math.Round(data.AccelerationZ / resolution) * resolution;
        }

        private double GaussianRandom(double mean, double stdDev)
        {
            double u1 = 1.0 - _random.NextDouble();
            double u2 = 1.0 - _random.NextDouble();
            double randStdNormal = Math.Sqrt(-2.0 * Math.Log(u1)) * Math.Sin(2.0 * Math.PI * u2);
            return mean + stdDev * randStdNormal;
        }

        public void SetStructuralDamage(double damage)
        {
            _structuralDamage = Math.Max(0, Math.Min(1, damage));
        }

        public double GetStructuralDamage()
        {
            return _structuralDamage;
        }

        public int GetCurrentVehicleCount()
        {
            return _vehiclesOnBridge.Count;
        }

        public double GetCurrentAverageVehicleSpeedKmh()
        {
            if (_vehiclesOnBridge.Count == 0)
            {
                return _useCustomTraffic ? _customVehicleParameters.AverageSpeed : 0;
            }

            return _vehiclesOnBridge.Average(v => v.Speed) * 3.6;
        }

        public double GetCurrentTrafficIntensity()
        {
            return _useCustomTraffic ? _customVehicleParameters.TrafficIntensity : GetTrafficIntensity(DateTime.Now.Hour);
        }

        private VehicleParameters NormalizeVehicleParameters(VehicleParameters parameters)
        {
            var normalized = parameters ?? new VehicleParameters();
            normalized.TrafficIntensity = Math.Max(0.1, Math.Min(3.0, normalized.TrafficIntensity));
            normalized.AverageSpeed = Math.Max(20, Math.Min(120, normalized.AverageSpeed));
            normalized.CarRatio = Math.Max(0, normalized.CarRatio);
            normalized.TruckRatio = Math.Max(0, normalized.TruckRatio);
            normalized.HeavyTruckRatio = Math.Max(0, normalized.HeavyTruckRatio);

            double ratioSum = normalized.CarRatio + normalized.TruckRatio + normalized.HeavyTruckRatio;
            if (ratioSum <= 0)
            {
                normalized.CarRatio = 0.6;
                normalized.TruckRatio = 0.25;
                normalized.HeavyTruckRatio = 0.15;
                return normalized;
            }

            normalized.CarRatio /= ratioSum;
            normalized.TruckRatio /= ratioSum;
            normalized.HeavyTruckRatio /= ratioSum;
            return normalized;
        }
    }
}
