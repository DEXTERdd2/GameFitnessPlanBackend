namespace GamePlanBackend.Application.Common.ResponseType
{
    public partial class ResponseModel
    {
        public string? ResponseMessage { get; set; }
        public bool IsError { get; set; }
        public dynamic DataModel { get; set; }
        public int statusCode { get; set; }
        public bool Success { get; set; }
        public string Message { get; set; }
        public string ErrorDetails { get; set; }
    }
}
