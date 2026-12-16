using CMS.OnlineForms;

using Kentico.Xperience.CRM.Sample.Models;

using Microsoft.AspNetCore.Mvc;

namespace Kentico.Xperience.CRM.Sample.Controllers;

/// <summary>
/// Shows the sample contact form and saves its submissions, which the CRM integrations then synchronize as leads.
/// </summary>
public sealed class HomeController : Controller
{
    [HttpGet]
    public IActionResult Index(bool submitted = false)
    {
        ViewData["Submitted"] = submitted;

        return View(new ContactFormModel());
    }


    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Index(ContactFormModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var submission = BizFormItem.New(SampleContactForm.CLASS_NAME);
        submission.SetValue(SampleContactForm.FIRST_NAME, model.FirstName);
        submission.SetValue(SampleContactForm.LAST_NAME, model.LastName);
        submission.SetValue(SampleContactForm.EMAIL, model.Email);
        submission.SetValue(SampleContactForm.MESSAGE, model.Message);
        submission.Insert();

        return RedirectToAction(nameof(Index), new { submitted = true });
    }
}