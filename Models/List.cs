using System;
using System.ComponentModel.DataAnnotations;



namespace To_do_list.Models
{
    public class TodoItem
    {
        public int Id { get; set; }
        [Required]
        public string Task { get; set; }
       
        public bool Status {  get; set; }

        [Display(Name = "Time frame")]
        public string TimeFrame { get; set; }
    }
}
