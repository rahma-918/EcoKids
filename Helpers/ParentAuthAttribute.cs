using EcoKids.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace EcoKids.Helpers;

public class ParentAuthAttribute : ActionFilterAttribute
{
    public override void OnActionExecuting(ActionExecutingContext context)
    {
        var parent = context.HttpContext.RequestServices.GetRequiredService<IParentService>();
        if (!parent.EstConnecte())
            context.Result = new RedirectToActionResult("Acces", "Parent", null);
    }
}