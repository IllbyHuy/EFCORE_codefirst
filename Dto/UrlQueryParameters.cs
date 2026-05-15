namespace EFCore_CodeFirst.Dto
{
    // Dùng cho phân trang khi GET danh sách
    public class UrlQueryParameters
    {
        public int PageSize { get; set; } = 10;
        public int PageNumber { get; set; } = 1;
    }
}
