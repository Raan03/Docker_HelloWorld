using ConferenceAttendees.Mvc.Models;
using ConferenceAttendees.Mvc.Services.Base;
using ConferenceAttendees.Mvc.Services.Base.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Diagnostics;

namespace ConferenceAttendees.Mvc.Controllers
{
    public class HomeController : Controller
    {
        private readonly IServiceClient _service;

        public HomeController(IServiceClient service)
        {
            this._service = service;
        }
        public async Task<IActionResult> Index(CancellationToken cancellationToken = default)
        {
            var genderData = await _service.Api.Genders.GetAsync(cancellationToken: cancellationToken);
            var jobRoleData = await _service.Api.JobRoles.GetAsync(cancellationToken: cancellationToken);
            var referalSourceData = await _service.Api.ReferralSources.GetAsync(cancellationToken: cancellationToken);

            ViewData["Genders"] = new SelectList(genderData, nameof(Gender.Id), nameof(Gender.Name));
            ViewData["JobRoles"] = new SelectList(jobRoleData, nameof(JobRole.Id), nameof(JobRole.Name));
            ViewData["ReferralSources"] = new SelectList(referalSourceData, nameof(ReferralSource.Id), nameof(ReferralSource.Name));

            return View(new Attendee());
        }

        [HttpPost]
        public async Task<IActionResult> Index(Attendee attendee, CancellationToken cancellationToken = default)
        {
            if (ModelState.IsValid)
            {
                await _service.Api.Attendees.PostAsync(attendee, cancellationToken: cancellationToken);
            }
            

            return RedirectToAction(nameof(Confirmation));
        }

        public async Task<IActionResult> Confirmation()
        {
            return View();
        }
        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
