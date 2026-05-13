using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace System.EntityFrameworkCore
{
    public class BridgeDbContext : DbContext
    {
        public BridgeDbContext(DbContextOptions<BridgeDbContext> options) : base(options)
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // 通过反射加载 System.Entity 程序集中的所有配置
            var assembly = Assembly.LoadFrom(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "System.Entity.dll"));
            var types = assembly.GetTypes();
            foreach (var type in types)
            {
                modelBuilder.ApplyConfigurationsFromAssembly(type.Assembly);
            }
        }
    }
}
