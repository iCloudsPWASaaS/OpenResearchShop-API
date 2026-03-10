namespace Common.DataTransferObjects
{
    public abstract class ObjectBase
    {
        public ObjectBase(Guid id, DateTime createdAt, bool isDeleted)
        {
            Id = id;
            CreatedAt = createdAt;
            IsDeleted = isDeleted;
        }

        public Guid Id { get; init; }

        public DateTime CreatedAt { get; set; }

        public bool IsDeleted { get; set; }
    }
}
