namespace EmpTech.Camera.Utils
{
    /// <summary>
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class EmpTechGenericityResult<T> : EmpTechResult
    {
        /// <summary>
        /// </summary>
        public EmpTechGenericityResult() : base()
        {
        }

        /// <summary>
        /// </summary>
        /// <param name="successed"></param>
        public EmpTechGenericityResult(bool successed) : base(successed)
        {
        }

        /// <summary>
        /// </summary>
        /// <param name="successed"></param>
        /// <param name="errorMessage"></param>
        public EmpTechGenericityResult(bool successed, string errorMessage) : base(successed, errorMessage)
        {
        }

        /// <summary>
        /// </summary>
        /// <param name="successed"></param>
        /// <param name="errorMessage"></param>
        /// <param name="data"></param>
        public EmpTechGenericityResult(bool successed, string errorMessage, T? data) : base(successed, errorMessage)
        {
            Data = data;
        }

        /// <summary>
        /// </summary>
        /// <param name="successed"></param>
        /// <param name="errorMessages"></param>
        public EmpTechGenericityResult(bool successed, List<string> errorMessages) : base(successed, errorMessages)
        {
        }

        /// <summary>
        /// </summary>
        /// <param name="successed"></param>
        /// <param name="errorMessages"></param>
        /// <param name="data"></param>
        public EmpTechGenericityResult(bool successed, List<string> errorMessages, T? data) : base(successed, errorMessages)
        {
            Data = data;
        }

        /// <summary>
        /// </summary>
        public T? Data { get; set; }
    }
}