namespace _4EPlatform.Application.Features.Medals.Command.Dtos
{
    public class PutMedalStatusDTO
    {
        public Guid? UserTableId { get; set; }
        public Guid? OrgTableId { get; set; }
        public Guid? subMedalId { get; set; }
    }
}
