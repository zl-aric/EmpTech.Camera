using System.Text;

namespace EmpTech.Camera.Utils
{
    /// <summary>
    /// 通用结果模型
    /// </summary>
    public class EmpTechResult
    {
        /// <summary>
        /// </summary>
        public EmpTechResult()
        {
        }

        /// <summary>
        /// </summary>
        /// <param name="successed"></param>
        public EmpTechResult(bool successed) => this.Successed = successed;

        /// <summary>
        /// </summary>
        /// <param name="successed"></param>
        /// <param name="errorMessage"></param>
        public EmpTechResult(bool successed, string errorMessage)
        {
            this.Successed = successed;
            this.ErrorMessages = [errorMessage];
        }

        /// <summary>
        /// </summary>
        /// <param name="successed"></param>
        /// <param name="errorMessages"></param>
        public EmpTechResult(bool successed, List<string> errorMessages)
        {
            Successed = successed;
            ErrorMessages = errorMessages;
        }

        /// <summary>
        /// 是否成功
        /// </summary>
        public bool Successed { get; set; }

        /// <summary>
        /// 消息描述
        /// </summary>
        public string ErrorMessage
        {
            get
            {
                if (this.ErrorMessages == null || this.ErrorMessages.Count == 0)
                    return string.Empty;
                else
                {
                    var stringBuilder = new StringBuilder();
                    foreach (var error in this.ErrorMessages)
                    {
                        stringBuilder.AppendLine(error);
                    }
                    return stringBuilder.ToString();
                }
            }
        }

        /// <summary>
        /// 消息描述
        /// </summary>
        public List<string> ErrorMessages { get; set; }
    }
}
