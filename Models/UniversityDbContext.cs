using System.Data.Entity;
using UniversityMVCApp.Models;

namespace UniversityMVCApp.Models
{
    public class UniversityDbContext : DbContext
    {
        // 构造函数：指定数据库连接字符串名称（需与Web.config配置一致）
        public UniversityDbContext() : base("name=UniversityDbContext")
        {
        }

        // 实体集合：对应数据库中的“UniversityCampuses”表
        public DbSet<UniversityCampus> UniversityCampuses { get; set; }

        // 实体集合：对应数据库中的“Students”表
        public DbSet<Student> Students { get; set; }

        // 可选：配置实体映射规则（若需自定义表名、字段名）
        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            // 示例：自定义Student表名（默认为“Students”，此处可省略）
            modelBuilder.Entity<Student>().ToTable("Students");
            // 自定义UniversityCampus表名（默认为“UniversityCampuses”，此处可省略）
            modelBuilder.Entity<UniversityCampus>().ToTable("UniversityCampuses");
        }
    }
}