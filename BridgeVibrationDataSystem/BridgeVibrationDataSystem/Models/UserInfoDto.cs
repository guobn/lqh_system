namespace Cms.WebApi.Models
{
    public class UserInfoDto
    {
        public string? UserName { get; set; }
        /// <summary>
        /// 密码
        /// </summary>
        public string? UserPassword { get; set; }
        /// <summary>
        /// 邮箱
        /// </summary>
        public string? UserEmail { get; set; }
        /// <summary>
        /// 电话
        /// </summary>
        public string? UserPhone { get; set; }

        /// <summary>
        /// 性别：0表示男，1表示女
        /// </summary>
        public int Gender { get; set; }
        /// <summary>
        /// 用户头像，存储头像路径
        /// </summary>
        public string? PhotoUrl { get; set; }
       

        /// <summary>
        ///  添加数据时间
        /// </summary>
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 更新数据时间
        /// </summary>
        public DateTime UpdateTime { get; set; }
      
        public string? DepartmentName { get; set; } // 注意：这里定义了DepartMentName属性，表示部门的名称，接收前端传递过来的部门名称。
    }
}
