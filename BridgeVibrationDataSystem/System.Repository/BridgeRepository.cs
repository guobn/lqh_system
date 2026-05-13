using Microsoft.EntityFrameworkCore;
using System.Entity.Models;
using System.EntityFrameworkCore;
using System.IRepository;

namespace System.Repository
{
    /// <summary>
    /// 桥梁仓储实现
    /// </summary>
    public class BridgeRepository : Repository<Bridge>, IBridgeRepository
    {
        public BridgeRepository(BridgeDbContext context) : base(context)
        {
        }

        public async Task<Bridge?> GetBridgeWithSensorsAsync(int bridgeId)
        {
            return await _context.Set<Bridge>()
                .Include(b => b.Sensors)
                .ThenInclude(s => s.SensorType)
                .FirstOrDefaultAsync(b => b.BridgeId == bridgeId);
        }

        public async Task<IEnumerable<Bridge>> GetBridgesWithSensorCountAsync()
        {
            return await _context.Set<Bridge>()
                .Include(b => b.Sensors)
                .ToListAsync();
        }

        public async Task<IEnumerable<Bridge>> SearchByNameAsync(string name)
        {
            return await _context.Set<Bridge>()
                .Where(b => b.BridgeName.Contains(name))
                .ToListAsync();
        }
    }
}
