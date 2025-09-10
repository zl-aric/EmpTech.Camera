using System.Text.RegularExpressions;

namespace EmpTech.Camera.Utils
{
    /// <summary>
    /// 加密助手
    /// </summary>
    public class EmpTechUnity
    {
        //1分钟超时时间
        public const int DisWebSocketOutTime = 60000;

        /// <summary>
        /// 默认系统账号
        /// </summary>
        public const string SystemUser = "SystemUser";

        public static string EncodeIdCardNo(string idCardNo)
        {
            if (string.IsNullOrEmpty(idCardNo) || idCardNo.Length <= 4)
                return idCardNo;
            else if (idCardNo.Length <= 14)
            {
                int starsCount = idCardNo.Length - 4;
                return idCardNo[..4] + new string('*', starsCount);
            }
            else
            {
                int endsCount = idCardNo.Length - 14;
                return idCardNo[..4] + "**********" + idCardNo[^endsCount..];
            }
        }

        public static bool ValidateIdCard(string idCard)
        {
            if (string.IsNullOrEmpty(idCard) || idCard.Length != 18)
            {
                return false;
            }

            // 验证前17位是否为数字
            for (int i = 0; i < 17; i++)
            {
                if (!char.IsDigit(idCard[i]))
                {
                    return false;
                }
            }

            // 验证最后一位是否为数字或X/x
            char lastChar = idCard[17];
            if (!(char.IsDigit(lastChar) || lastChar == 'X' || lastChar == 'x'))
            {
                return false;
            }

            string birthDateStr = idCard.Substring(6, 8);
            var isDate = DateTime.TryParseExact(birthDateStr, "yyyyMMdd", null,
                System.Globalization.DateTimeStyles.None, out var birthDate);
            if (!isDate)
                return false;
            // 验证生日是否合理（不能是未来日期）
            if (birthDate > DateTime.Today)
            {
                return false;
            }

            // 计算校验码
            int[] weights = { 7, 9, 10, 5, 8, 4, 2, 1, 6, 3, 7, 9, 10, 5, 8, 4, 2 };
            char[] checkCodes = { '1', '0', 'X', '9', '8', '7', '6', '5', '4', '3', '2' };

            int sum = 0;
            for (int i = 0; i < 17; i++)
            {
                sum += (idCard[i] - '0') * weights[i];
            }

            int mod = sum % 11;
            char correctCheckCode = checkCodes[mod];

            // 比较校验码（不区分大小写）
            return char.ToUpperInvariant(lastChar) == correctCheckCode;
        }

        /// <summary>
        /// 卡证号加密
        /// </summary>
        /// <param name="code"></param>
        /// <returns></returns>
        public static string EncodeCode(string code)
        {
            if (string.IsNullOrEmpty(code) || code.Length < 9)
                return code;
            else
                return code[..2] + "****" + code[6..];
        }

        /// <summary>
        /// 名称加密
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public static string EncodeName(string name)
        {
            if (string.IsNullOrEmpty(name) || name.Length == 1)
                return name;
            else
            {
                if (name.Length == 2)
                    return name[0] + "*";
                else
                {
                    var str = "";
                    for (int i = 0; i < name.Length - 2; i++)
                    {
                        str += "*";
                    }

                    return name[0] + str + name[(name.Length - 1)..];
                }
            }
        }

        /// <summary>
        /// 电话加密
        /// </summary>
        /// <param name="tel"></param>
        /// <returns></returns>
        public static string EncodeTelepone(string tel)
        {
            if (tel.Length == 11)
                return tel[..3] + "****" + tel[7..];
            return tel;
        }

        /// <summary>
        /// 分片
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="source"></param>
        /// <param name="size"></param>
        /// <returns></returns>
        public static IEnumerable<List<T>> Partition<T>(List<T> source, int size)
        {
            for (int i = 0; i < source.Count; i += size)
            {
                yield return source.GetRange(i, Math.Min(size, source.Count - i));
            }
        }
    }
}