using System.ComponentModel.DataAnnotations;

namespace WealthAiSandbox.Server.Models.IntentRouting
{
    public class IntentRouterRequest
    {
        [Required(AllowEmptyStrings = false, ErrorMessage = "Free text is required.")]
        [MaxLength(1000, ErrorMessage = "Free text cannot exceed 1000 characters.")]
        public required string FreeText { get; set; }
    }
}
