using System.ComponentModel.DataAnnotations;

namespace ItransitionTask5.Server.Classes.Requests
{
    public class ChangeStatusRequest
    {
        [Required] 
        public string[] Emails { get; set; }
        [Required]
        public string AdminToken { get; set; }
        [Required]
        public string AdminEmail { get; set; }
        [Required]
        public UserRequestType Status { get; set; }

    }
}
