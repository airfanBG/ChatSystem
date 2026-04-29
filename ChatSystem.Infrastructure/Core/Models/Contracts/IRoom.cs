namespace ChatSystem.Infrastructure.Core.Models.Contracts
{
    public interface IRoom
    {
        public string Name { get; set; }
        public List<string> ChatMessages { get; set; }
        public ICollection<IUser> Participants { get; set; }
    }
}
