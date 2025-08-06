namespace EmpTech.Camera.Utils
{
    /// <summary>
    /// 加密助手
    /// </summary>
    public class EmpTechUnity
    {

        public const int DisWebSocketOutTime = 60000;
        
        /// <summary>
        /// 默认系统账号
        /// </summary>
        public const string SystemUser = "SystemUser";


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

        /// <summary>
        /// 计算BoxId显示信息
        /// </summary>
        /// <param name="boxId"></param>
        /// <param name="rowCount"></param>
        /// <returns></returns>
        public static string GetBoxDescription(int boxId)
        {
            if (boxId <= 800)
            {
                string chars = "ABCDEFGH";
                var index = boxId / 100;
                var value = boxId % 100;
                return $"{chars[index]}{value.ToString().PadLeft(3, '0')}";
            }
            else
            {
                var newBoxId = boxId - 800;
                string chars = "IJKLMNOPQRSTUVWXYZ";
                var index = newBoxId / 200;
                var value = newBoxId % 200;
                return $"{chars[index]}{value.ToString().PadLeft(3, '0')}";
            }
        }

        /// <summary>
        /// 快递单号生成
        /// </summary>
        /// <param name="prefix"></param>
        /// <param name="suffix"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public static string CaclePostNo(string prefix, string suffix, string value)
        {
            int iTmp = 0;
            int[] ipow = [8, 6, 4, 2, 3, 5, 9, 7];
            for (int t = 0; t < 8; t++)
            {
                iTmp += Convert.ToInt32(value.Substring(t, 1)) * ipow[t];
            }
            iTmp %= 11;
            var iCheck = iTmp == 0 ? 5 : iTmp == 1 ? 0 : 11 - iTmp;

            string strCheck = iCheck.ToString();
            return $"{prefix}{value}{strCheck}{suffix}";
        }
    }
}
