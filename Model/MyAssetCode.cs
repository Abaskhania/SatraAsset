using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SatraAsset.Model
{
    public class MyAssetCode
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Display(Name = "شناسه")]
        public int Id { get; set; }
        [Required(ErrorMessage = "لطفا شماره اموال را وارد نمایید")]
        [MaxLength(100)]
        [Display(Name = "شماره اموال")]
        public string AssetCode { get; set; } = string.Empty;
        [Required(ErrorMessage = "لطفا اتاق اموال را وارد نمایید")]
        [MaxLength(100)]
        [Display(Name = "اتاق اموال")]
        public string AssetRoom{ get; set; } = string.Empty;
        [Display(Name = "محل استقرار")]
        public ServiceLocation? Location { get; set; }

        [Required(ErrorMessage = "لطفا محل استقرار اموال را وارد نمایید")]
        [Display(Name = "کد محل استقرار")]
        public int LocationID { get; set; }
        public string Username { get; set; } = string.Empty;

    }
}
