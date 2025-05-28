namespace DTO
{
    public class ResponseDto<T>
    {
        private T? Data;
        public T? data
        {
            get { return Data; }
            set { this.Data = value; }
        }
        public bool success { get; set; }
        public string? message { get; set; }

        public ResponseDto()
        {
            success = false;
        }

    }

}