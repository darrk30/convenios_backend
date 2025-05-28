
using DTO.Request;

namespace DTO
{
    public class Pagination
    {
        public int sizeToTake {  get; set; }
        public int numberRecordsToSkip { get; set; }
        public int numberOfTotalRecords { get; set; }

        public int totalPages { get; set; }
        public int currentPage { get; set; }

        public Pagination(BasicPaginationQueryParams queryParams, int numberOfTotalRecords)
        {
            this.numberOfTotalRecords = numberOfTotalRecords;

            if (queryParams.limit is null)
            {
                sizeToTake = numberOfTotalRecords;
                numberRecordsToSkip = 0;
                currentPage = 1;
                totalPages = 1;
            }
            else if ((queryParams.limit <= 0) || (queryParams.page <= 0))
            {
                sizeToTake = 0;
                numberRecordsToSkip = 0;
                currentPage = -1;
                totalPages = -1;
            }
            else {
                sizeToTake = (int) queryParams.limit;
                numberRecordsToSkip = ((queryParams.page ?? 1) - 1) * sizeToTake;
                currentPage = queryParams.page ?? 1;
                totalPages = (int)Math.Ceiling((double)this.numberOfTotalRecords / (int)queryParams.limit);
            }
        }
    }
}
