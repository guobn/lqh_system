using System.Entity.Models;
using System.IRepository;
using System.IService;

namespace System.Service
{
    /// <summary>
    /// 传感器数据服务实现
    /// </summary>
    public class SensorDataService : ISensorDataService
    {
        private readonly ISensorDataRepository _sensorDataRepository;
        private readonly ISensorRepository _sensorRepository;

        public SensorDataService(
            ISensorDataRepository sensorDataRepository,
            ISensorRepository sensorRepository)
        {
            _sensorDataRepository = sensorDataRepository;
            _sensorRepository = sensorRepository;
        }

        public async Task<SensorData> SaveSensorDataAsync(SensorData data)
        {
            if (data.RecordTime == default)
            {
                data.RecordTime = DateTime.Now;
            }
            return await _sensorDataRepository.AddAsync(data);
        }

        public async Task BulkSaveSensorDataAsync(IEnumerable<SensorData> dataList)
        {
            var dataArray = dataList.ToArray();
            foreach (var data in dataArray)
            {
                if (data.RecordTime == default)
                {
                    data.RecordTime = DateTime.Now;
                }
            }
            await _sensorDataRepository.BulkInsertAsync(dataArray);
        }

        public async Task<SensorData?> GetLatestDataAsync(int sensorId)
        {
            return await _sensorDataRepository.GetLatestDataAsync(sensorId);
        }

        public async Task<Dictionary<int, SensorData>> GetLatestDataMapAsync(IEnumerable<int> sensorIds)
        {
            return await _sensorDataRepository.GetLatestDataMapAsync(sensorIds);
        }

        public async Task<IEnumerable<SensorData>> GetHistoryDataAsync(int sensorId, DateTime startTime, DateTime endTime)
        {
            return await _sensorDataRepository.GetDataByTimeRangeAsync(sensorId, startTime, endTime);
        }

        public async Task<IEnumerable<SensorData>> GetLatestNDataAsync(int sensorId, int count)
        {
            return await _sensorDataRepository.GetLatestNDataAsync(sensorId, count);
        }

        public async Task<IEnumerable<SensorData>> GetLatestDataByBridgeAsync(int bridgeId)
        {
            return await _sensorDataRepository.GetLatestDataByBridgeAsync(bridgeId);
        }

        public async Task<IEnumerable<RealtimeSensorData>> GetRealtimeDataAsync(int? bridgeId = null)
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

            var realtimeData = new List<RealtimeSensorData>();

            foreach (var sensor in sensors)
            {
                var latestData = await _sensorDataRepository.GetLatestDataAsync(sensor.SensorId);
                if (latestData != null)
                {
                    realtimeData.Add(new RealtimeSensorData
                    {
                        SensorId = sensor.SensorId,
                        SensorCode = sensor.SensorCode,
                        SensorName = $"{sensor.SensorType?.TypeName ?? "传感器"}-{sensor.SensorCode}",
                        SensorType = sensor.SensorType?.TypeName ?? "Unknown",
                        Location = sensor.Location ?? "",
                        Status = sensor.Status,
                        RecordTime = latestData.RecordTime,
                        ValueFloat1 = latestData.ValueFloat1,
                        ValueFloat2 = latestData.ValueFloat2,
                        ValueFloat3 = latestData.ValueFloat3,
                        ValueFloat4 = latestData.ValueFloat4,
                        Threshold = sensor.MaxRange,
                        Unit = sensor.SensorType?.Unit
                    });
                }
            }

            return realtimeData;
        }

        public async Task<int> CleanupOldDataAsync(DateTime beforeDate)
        {
            return await _sensorDataRepository.DeleteDataBeforeAsync(beforeDate);
        }
    }
}
