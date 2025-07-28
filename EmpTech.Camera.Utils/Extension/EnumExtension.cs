using System.ComponentModel;
using System.Reflection;

namespace EmpTech.Camera.Utils.Extension
{
    /// <summary>
    /// 枚举拓展方法
    /// </summary>
    public static class EnumExtension
    {
        /// <summary>
        /// 获取枚举值中文描述
        /// </summary>
        /// <param name="em"></param>
        /// <returns></returns>
        public static string GetDescription(this Enum em)
        {
            string value = em.ToString();
            FieldInfo field = em.GetType().GetField(value)!;
            if (field == null)
            {
                return string.Empty;
            }
            object[] objs = field.GetCustomAttributes(typeof(DescriptionAttribute), false);
            if (objs.Length == 0)
            {
                return value;
            }
            DescriptionAttribute attr = (DescriptionAttribute)objs[0];
            return attr.Description;
        }

    }
}
