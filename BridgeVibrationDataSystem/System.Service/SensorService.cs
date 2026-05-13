using System.Entity.Models;
using System.IRepository;
using System.IService;

namespace System.Service
{
    /// <summary>
    /// 传感器服务实现
    /// </summary>
    public class SensorService : ISensorService
    {
        private readonly ISensorRepository _sensorRepository;
        private readonly ISensorDataRepository _sensorDataRepository;

        public SensorService(
            ISensorRepository sensorRepository,
            ISensorDataRepository sensorDataRepository)
        {
            _sensorRepository = sensorRepository;
            _sensorDataRepository = sensorDataRepository;
        }

        public async Task<IEnumerable<Sensor>> GetAllSensorsAsync()
        {
            return await _sensorRepository.GetAllAsync();
        }

        public async Task<Sensor?> GetSensorByIdAsync(int id)
        {
            return await _sensorRepository.GetSensorWithTypeAsync(id);
        }

        public async Task<IEnumerable<Sensor>> GetSensorsByBridgeIdAsync(int bridgeId)
        {
            return await _sensorRepository.GetSensorsByBridgeIdAsync(bridgeId);
        }

        public async Task<Sensor?> GetSensorByCodeAsync(string sensorCode)
        {
            return await _sensorRepository.GetBySensorCodeAsync(sensorCode);
        }

        public async Task<Dictionary<string, Sensor>> GetSensorsByCodesAsync(IEnumerable<string> sensorCodes)
        {
            var sensors = await _sensorRepository.GetBySensorCodesAsync(sensorCodes);
            return sensors
                .GroupBy(sensor => sensor.SensorCode)
                .ToDictionary(group => group.Key, group => group.First(), StringComparer.OrdinalIgnoreCase);
        }

        public async Task<Sensor> CreateSensorAsync(Sensor sensor)
        {
            sensor.Status = "Active";
            return await _sensorRepository.AddAsync(sensor);
        }

        public async Task<bool> UpdateSensorAsync(Sensor sensor)
        {
            var existing = await _sensorRepository.GetByIdAsync(sensor.SensorId);
            if (existing == null) return false;

            // 更新现有实体的属性，避免实体追踪冲突
            existing.SensorCode = sensor.SensorCode;
            existing.Location = sensor.Location;
            existing.BridgeId = sensor.BridgeId;
            existing.SensorTypeId = sensor.SensorTypeId;
            existing.MinRange = sensor.MinRange;
            existing.MaxRange = sensor.MaxRange;
            existing.SampleRate = sensor.SampleRate;
            existing.Status = sensor.Status;
            existing.Remarks = sensor.Remarks;
            existing.InstallationDate = sensor.InstallationDate;

            await _sensorRepository.UpdateAsync(existing);
            return true;
        }

        public async Task<bool> DeleteSensorAsync(int id)
        {
            return await _sensorRepository.DeleteByIdAsync(id);
        }

        public async Task<bool> UpdateSensorStatusAsync(int sensorId, string status)
        {
            return await _sensorRepository.UpdateStatusAsync(sensorId, status);
        }

        public async Task<SensorStatistics> GetSensorStatisticsAsync()
        {
            var sensors = await _sensorRepository.GetAllAsync();
            var sensorList = sensors.ToList();

            return new SensorStatistics
            {
                Total = sensorList.Count,
                Online = sensorList.Count(s => s.Status == "Active"),
                Offline = sensorList.Count(s => s.Status == "Inactive"),
                Fault = sensorList.Count(s => s.Status == "Fault"),
                Active = sensorList.Count(s => s.Status == "Active")
            };
        }

        public async Task<IEnumerable<SensorTreeNode>> GetSensorTreeAsync(int? bridgeId = null)
        {
            IEnumerable<Sensor> sensors;
            if (bridgeId.HasValue)
            {
                sensors = await _sensorRepository.GetSensorsByBridgeIdAsync(bridgeId.Value);
            }
            else
            {
                sensors = await _sensorRepository.GetAllAsync();
            }

            var treeNodes = new List<SensorTreeNode>();

            // 按位置分组
            var groupedSensors = sensors.GroupBy(s => s.Location ?? "未指定位置");

            foreach (var group in groupedSensors)
            {
                var locationNode = new SensorTreeNode
                {
                    SensorId = 0,
                    SensorCode = group.Key,
                    SensorName = group.Key,
                    Location = group.Key,
                    Status = "Group",
                    SensorType = "Location",
                    Children = new List<SensorTreeNode>()
                };

                foreach (var sensor in group)
                {
                    // 获取最新数据
                    var latestData = await _sensorDataRepository.GetLatestDataAsync(sensor.SensorId);

                    var sensorNode = new SensorTreeNode
                    {
                        SensorId = sensor.SensorId,
                        SensorCode = sensor.SensorCode,
                        SensorName = $"{sensor.SensorType?.TypeName ?? "传感器"}-{sensor.SensorCode}",
                        Location = sensor.Location ?? "",
                        Status = sensor.Status,
                        SensorType = sensor.SensorType?.TypeName ?? "Unknown",
                        CurrentValue = latestData?.ValueFloat1,
                        Threshold = sensor.MaxRange,
                        Children = new List<SensorTreeNode>()
                    };

                    locationNode.Children.Add(sensorNode);
                }

                treeNodes.Add(locationNode);
            }

            return treeNodes;
        }
    }
}
