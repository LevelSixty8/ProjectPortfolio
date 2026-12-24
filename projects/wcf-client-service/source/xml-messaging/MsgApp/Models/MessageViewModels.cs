using System.ComponentModel.DataAnnotations;

namespace MsgApp.Models
{
    public class SenderMessageViewModel
    {
        [Required]
        [Display(Name = "Sender ID")]
        public string SenderID { get; set; }

        [Required]
        [Display(Name = "Receiver ID")]
        public string ReceiverID { get; set; }

        [Required]
        [Display(Name = "Message")]
        public string MessageText { get; set; }

        public string StatusMessage { get; set; }

        public string ErrorMessage { get; set; }
    }

    public class ReceiverMessageViewModel
    {
        [Required]
        [Display(Name = "Receiver ID")]
        public string ReceiverID { get; set; }

        [Display(Name = "Delete all messages after retrieval")]
        public bool Purge { get; set; }

        public string[] Messages { get; set; }

        public string StatusMessage { get; set; }

        public string ErrorMessage { get; set; }
    }
}