using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using StudyPlanner.Application.Administration;
using StudyPlanner.Application.Common;
using StudyPlanner.Domain.Entities;

namespace StudyPlanner.Application.Auth;

public sealed class DoiMatKhauRequest
{
    [Required, StringLength(128)] public string MatKhauHienTai { get; init; } = "";
    [Required, StringLength(20, MinimumLength = 8, ErrorMessage = "Mật khẩu cần từ 8 đến 20 ký tự.")] public string MatKhauMoi { get; init; } = "";
}

