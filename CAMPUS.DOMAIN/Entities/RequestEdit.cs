using CAMPUS.DOMAIN.Enums;

namespace CAMPUS.DOMAIN.Entities
{
    // Changes an employee proposed for their own request. They are only copied onto the
    // request after a facilities manager approves them; one approval covers one edit.
    public class RequestEdit
    {
        public int Id { get; set; }

        public int ServiceRequestId { get; set; }
        public ServiceRequest? ServiceRequest { get; set; }

        // The proposed values, the same fields as the request form.
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int CategoryId { get; set; }
        public Category? Category { get; set; }
        public int CampusId { get; set; }
        public Campus? Campus { get; set; }
        public string Location { get; set; } = string.Empty;
        public Priority Priority { get; set; } = Priority.Medium;

        public EditStatus Status { get; set; } = EditStatus.Pending;

        public int ProposedById { get; set; }
        public User? ProposedBy { get; set; }
        public DateTime ProposedAt { get; set; }

        // Filled in when a facilities manager or administrator approves or rejects the edit.
        public int? ReviewedById { get; set; }
        public User? ReviewedBy { get; set; }
        public DateTime? ReviewedAt { get; set; }
    }
}
