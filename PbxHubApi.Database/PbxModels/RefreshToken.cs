using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PbxHubApi.Database.PbxModels
{
    [Table("RefreshToken", Schema = "WebService")]
    public class RefreshToken
    {
        [Key]
        [Column("Id")]
        public int Id { get; set; }
        [Column("UserId")]
        public int UserId { get; set; } // Linked to the AspNet Identity User Id
        [Column("Token")]
        public string Token { get; set; }
        [Column("JwtId")]
        public string JwtId { get; set; } // Map the token with jwtId
        [Column("IsUsed")]
        public bool IsUsed { get; set; } // if its used we dont want generate a new Jwt token with the same refresh token
        [Column("IsRevoked")]
        public bool IsRevoked { get; set; } // if it has been revoke for security reasons
        [Column(TypeName = "datetime")]
        public DateTime AddedDate { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime ExpiryDate { get; set; } // Refresh token is long lived it could last for months.

        [ForeignKey(nameof(UserId))]
        public LoginUser User { get; set; }
    }
}
