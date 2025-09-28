using System.ComponentModel.DataAnnotations.Schema;

namespace EmpTech.Camera.Data.Base
{
    /// <summary>
    /// 数据模型的基础抽象类
    /// </summary>
    public abstract class BaseEntity
    {
        /// <summary>
        /// 主键
        /// </summary>
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }


        /// <summary>
        /// 失效状态，ture：已失效，false 未失效
        /// </summary>
        public bool InvalidState { get; set; }
        
        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// Equals
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public override bool Equals(object? obj)
        {
            if (obj == null || this.GetType() != obj.GetType())
            {
                return false;
            }

            return obj is BaseEntity entity && entity.Id == Id;
        }

        /// <summary>
        /// GetHashCode
        /// </summary>
        /// <returns></returns>
        public override int GetHashCode() => this.Id.GetHashCode();
    }
}
