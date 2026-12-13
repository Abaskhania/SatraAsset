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
        [Display(Name = "محل خدمت")]
        public ServiceLocation? Location { get; set; }

        [Required(ErrorMessage = "لطفا محل خدمت اموال را وارد نمایید")]
        [Display(Name = "کد محل خدمت")]
        public int LocationID { get; set; }
        public string Username { get; set; } = string.Empty;
        public string CreateAt { get; set; } = string.Empty;
        public Personel Personel  { get; set; }
        public int PersonelID { get; set; }

    }
}
