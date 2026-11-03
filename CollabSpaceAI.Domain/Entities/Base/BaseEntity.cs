namespace CollabSpaceAI.Domain.Entities.Base
{
    public abstract class BaseEntity
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public DateTime CreatedAt { get; set; } 
        public string? CreatedBy { get; set; }

        public DateTime? UpdatedAt { get; set; } 
        public string? UpdatedBy { get; set; }

        public DateTime? DeletedAt { get; set; } 
        public bool IsDeleted { get; set; } 
        public string? DeletedBy { get; set; }

        public void Created(string createdBy)
        {
            CreatedBy = createdBy;
            CreatedAt = DateTime.UtcNow;
        }

        public void Updated(string updatedBy)
        {
            UpdatedBy = updatedBy;
            UpdatedAt = DateTime.UtcNow;
        }

        public void Deleted(string deletedBy)
        {
            IsDeleted = true;
            DeletedBy = deletedBy;
            DeletedAt = DateTime.UtcNow;
        }


    }
}
