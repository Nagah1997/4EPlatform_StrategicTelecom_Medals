namespace _4EPlatform.Application.Features.Medals.Query.GetAllMedalByCategoryId
{
    public class GetAllMedalbyCategoryIdQuery : IRequest<ResponseDTO>
    {
        public string? Title { get; set; }
        public int PageSize { get; set; }
        public int PageNumber { get; set; }
        public Guid CategoryId { get; set; }
    }
}
