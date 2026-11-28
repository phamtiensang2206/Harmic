using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Harmic.Utilities
{
    /// <summary>
    /// Gắn lên controller/action của Admin: nếu chưa đăng nhập thì chặn lại.
    /// - Trang bình thường: chuyển sang trang Đăng nhập.
    /// - Request AJAX/API (vd: elFinder connector): trả về 401.
    /// </summary>
    public class CheckLoginAttribute : ActionFilterAttribute
    {
        public bool ReturnUnauthorized { get; set; } = false;

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            if (!Function.IsLogin())
            {
                if (ReturnUnauthorized)
                {
                    context.Result = new UnauthorizedResult();
                }
                else
                {
                    context.Result = new RedirectToActionResult("Index", "Login", new { area = "Admin" });
                }
                return;
            }
            base.OnActionExecuting(context);
        }
    }
}
