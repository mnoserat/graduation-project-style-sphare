using System.ComponentModel.DataAnnotations;

namespace StyleSphere.Models
{
    public class UserInfoViewModel
    {
        [Required(ErrorMessage = "يرجى تحديد الطول")]
        [Range(50, 250, ErrorMessage = "الطول يجب أن يكون بين 50 و 250 سم")]
        public int Height { get; set; }

        [Required(ErrorMessage = "يرجى تحديد الوزن")]
        [Range(1, 300, ErrorMessage = "الوزن يجب أن يكون بين 1 و 300 كجم")]
        public int Weight { get; set; }

        [Required(ErrorMessage = "يرجى تحديد العمر")]
        [Range(1, 120, ErrorMessage = "العمر يجب أن يكون بين 1 و 120")]
        public int Age { get; set; }

        [Required(ErrorMessage = "يرجى تحديد الجنس")]
        public string Gender { get; set; }

        public List<string> Tips { get; set; }
    }
}
