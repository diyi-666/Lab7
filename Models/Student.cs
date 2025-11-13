using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UniversityMVCApp.Models
{
    public class Student
    {
        // 主键（自增）
        public int ID { get; set; }

        // 学生姓名（最大长度50，非空）
        [Required(ErrorMessage = "学生姓名不能为空")]
        [StringLength(50, ErrorMessage = "姓名长度不能超过50个字符")]
        [Display(Name = "学生姓名")]
        public string Name { get; set; }

        // 学生地址（最大长度200，允许为空）
        [StringLength(200, ErrorMessage = "地址长度不能超过200个字符")]
        [Display(Name = "家庭地址")]
        public string Address { get; set; }

        // 外键：关联UniversityCampus的主键ID
        [ForeignKey("Campus")]
        [Display(Name = "所属校园ID")]
        public int CampusID { get; set; }

        // 导航属性：多对一（多个学生关联一个校园）
        [Display(Name = "所属校园")]
        public virtual UniversityCampus Campus { get; set; }
    }
}