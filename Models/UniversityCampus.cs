using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Web.Mvc; // 引入Remote特性的命名空间

namespace UniversityMVCApp.Models
{
    public class UniversityCampus
    {
        // 主键（自增）
        public int ID { get; set; }

        // 校园名称（非空、长度≤100、数据库唯一）
        [Required(ErrorMessage = "校园名称不能为空")]
        [StringLength(100, ErrorMessage = "校园名称长度不能超过100个字符")]
        [Display(Name = "校园名称")]
        [Index(IsUnique = true)] // 仅用于数据库唯一约束
        [Remote("IsCampusNameUnique", "UniversityCampuses", ErrorMessage = "该校园名称已存在")]
        public string Name { get; set; }

        // 导航属性：一对多（一个校园包含多个学生）
        [Display(Name = "学生列表")]
        public virtual ICollection<Student> Students { get; set; }

        // 构造函数：初始化学生集合（避免空引用异常）
        public UniversityCampus()
        {
            Students = new HashSet<Student>();
        }
    }
}