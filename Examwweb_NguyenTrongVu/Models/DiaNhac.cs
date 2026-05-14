using System.ComponentModel.DataAnnotations;

namespace Examwweb_NguyenTrongVu.Models
{
    public class DiaNhac
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Tựa đề không được để trống")]
        [MaxLength(250, ErrorMessage = "Tựa đề không được quá 250 ký tự")]
        public string TuaCD { get; set; }

        [Required(ErrorMessage = "Nghệ sĩ không được để trống")]
        [MaxLength(50, ErrorMessage = "Nghệ sĩ không được quá 50 ký tự")]
        public string NgheSi { get; set; }

        public bool TrongNuoc { get; set; }

        [Required(ErrorMessage = "Giá bán không được để trống")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Giá bán phải lớn hơn 0")]
        public double GiaBan { get; set; }

        [Required(ErrorMessage = "Số lượng không được để trống")]
        [Range(1, 200, ErrorMessage = "Số lượng phải từ 1 đến 200")]
        public int SoLuong { get; set; }
    }
}
