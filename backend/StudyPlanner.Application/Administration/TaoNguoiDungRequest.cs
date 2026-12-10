using System.ComponentModel.DataAnnotations;
using StudyPlanner.Domain.Enums;

namespace StudyPlanner.Application.Administration;

public sealed class TaoNguoiDungRequest : NguoiDungRequest
{
    [Required, StringLength(20, MinimumLength = 8, ErrorMessage = "Mật khẩu cần từ 8 đến 20 ký tự.")] public string MatKhau { get; init; } = "";
}

