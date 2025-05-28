using System;
using System.Collections.Generic;
using DTO.Request;

using DTO;
namespace DTO.Response
{
    public class PaginacionResponse<T>
    {
        public int totalPages { get; set; }
        public int currentPage { get; set; }
        public int totalNumberOfRecords { get; set; }
        public List<T> rows { get; set; }

        public PaginacionResponse(Pagination pagination, List<T> data)
        {
            totalPages = pagination.totalPages;
            currentPage = pagination.currentPage;
            totalNumberOfRecords = pagination.numberOfTotalRecords;
            rows = data;
        }
    }
}


