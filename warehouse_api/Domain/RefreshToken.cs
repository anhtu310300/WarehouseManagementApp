using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace warehouse_api.Domain
{
    [Table("warehouse_db_refreshTokenTable")]
    public class RefreshToken
    {
        [Key]
        [Column("refreshTokenId")]
        public int Id { get; set; }

        [Column("empId")]
        public int EmpId { get; set; }

        // Save hash in db, raw refresh token send to client
        [Required]
        [MaxLength(64)]
        [Column("tokenHash")]
        public string TokenHash { get; set; } = string.Empty;

        // Group fresh token was created through those rotations
        [Column("familyId")]
        public Guid FamilyId { get; set; }

        [Column("createdAtUtc")]
        public DateTime CreatedAtUtc { get; set; }

        [Column("expiresAtUtc")]
        public DateTime ExpiresAtUtc { get; set; }

        [Column("revokedAtUtc")]
        public DateTime? RevokedAtUtc { get; set; }

        [MaxLength(64)]
        [Column("replacedByTokenHash")]
        public string? ReplacedByTokenHash { get; set; }

        [Timestamp]
        [Column("rowVersion")]
        public byte[] RowVersion { get; set; } = [];
    }
}