using ConferenceAttendees.Mvc.Services.Base;
using ConferenceAttendees.Mvc.Services.Base.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ConferenceAttendees.Mvc.Controllers
{
    public class AttendeesController : Controller
    {
        private readonly IServiceClient _service;

        public AttendeesController(IServiceClient serviceClient)
        {
            this._service = serviceClient;
        }
        // GET: AttendeesController
        public async Task<ActionResult> Index()
        {
            // get navigationData
            var genders = await _service.Api.Genders.GetAsync();
            var referrals = await _service.Api.ReferralSources.GetAsync();
            var jobroles = await _service.Api.JobRoles.GetAsync();
            
            var models = await _service.Api.Attendees.GetAsync();
            var viewModels = models.Select(d => new AttendeeViewModel(d)
            {
                GenderName = genders?.FirstOrDefault(g => g.Id == d.GenderId)?.Name ?? string.Empty,
                ReferralSourceName = referrals?.FirstOrDefault(r => r.Id == d.ReferralSourceId)?.Name ?? string.Empty,
                JobRoleName = jobroles?.FirstOrDefault(j => j.Id == d.JobRoleId)?.Name ?? string.Empty
            }).ToList();

            return View(viewModels);
        }

        // GET: AttendeesController/Details/5
        public async Task<ActionResult> Details(Guid id)
        {
            var model = await _service.Api.Attendees[id].GetAsync();

            // get navigationData
            var genders = await _service.Api.Genders.GetAsync();
            var referrals = await _service.Api.ReferralSources.GetAsync();
            var jobroles = await _service.Api.JobRoles.GetAsync();

            var viewModel = new AttendeeViewModel(model)
            {
                GenderName = genders?.FirstOrDefault(g => g.Id == model.GenderId)?.Name ?? string.Empty,
                ReferralSourceName = referrals?.FirstOrDefault(r => r.Id == model.ReferralSourceId)?.Name ?? string.Empty,
                JobRoleName = jobroles?.FirstOrDefault(j => j.Id == model.JobRoleId)?.Name ?? string.Empty
            };
            return View(viewModel);
        }

        // GET: AttendeesController/Create
        public async Task<ActionResult> Create(CancellationToken cancellationToken = default)
        {
            var genderData = await _service.Api.Genders.GetAsync(cancellationToken: cancellationToken);
            var jobRoleData = await _service.Api.JobRoles.GetAsync(cancellationToken: cancellationToken);
            var referalSourceData = await _service.Api.ReferralSources.GetAsync(cancellationToken: cancellationToken);

            ViewData["Genders"] = new SelectList(genderData, nameof(Gender.Id), nameof(Gender.Name));
            ViewData["JobRoles"] = new SelectList(jobRoleData, nameof(JobRole.Id), nameof(JobRole.Name));
            ViewData["ReferralSources"] = new SelectList(referalSourceData, nameof(ReferralSource.Id), nameof(ReferralSource.Name));

            return View(new Attendee());
        }

        // POST: AttendeesController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(Attendee attendee, CancellationToken cancellationToken = default)
        {
            try
            {
                await _service.Api.Attendees.PostAsync(attendee, cancellationToken: cancellationToken);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: AttendeesController/Edit/5
        public async Task<ActionResult> Edit(Guid id, CancellationToken cancellationToken = default)
        {
            var model = await _service.Api.Attendees[id].GetAsync();

            var genderData = await _service.Api.Genders.GetAsync(cancellationToken: cancellationToken);
            var jobRoleData = await _service.Api.JobRoles.GetAsync(cancellationToken: cancellationToken);
            var referalSourceData = await _service.Api.ReferralSources.GetAsync(cancellationToken: cancellationToken);

            ViewData["Genders"] = new SelectList(genderData, nameof(Gender.Id), nameof(Gender.Name));
            ViewData["JobRoles"] = new SelectList(jobRoleData, nameof(JobRole.Id), nameof(JobRole.Name));
            ViewData["ReferralSources"] = new SelectList(referalSourceData, nameof(ReferralSource.Id), nameof(ReferralSource.Name));

            return View(model);
        }

        // POST: AttendeesController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(Attendee attendee, CancellationToken cancellationToken = default)
        {
            try
            {
                await _service.Api.Attendees[attendee.Id.Value].PutAsync(attendee, cancellationToken: cancellationToken);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: AttendeesController/Delete/5
        public async Task<ActionResult> Delete(Guid id, CancellationToken cancellationToken = default)
        {
            var model = await _service.Api.Attendees[id].GetAsync();

            var genders = await _service.Api.Genders.GetAsync(cancellationToken: cancellationToken);
            var jobroles = await _service.Api.JobRoles.GetAsync(cancellationToken: cancellationToken);
            var referrals = await _service.Api.ReferralSources.GetAsync(cancellationToken: cancellationToken);

            var viewModel = new AttendeeViewModel(model)
            {
                GenderName = genders?.FirstOrDefault(g => g.Id == model.GenderId)?.Name ?? string.Empty,
                ReferralSourceName = referrals?.FirstOrDefault(r => r.Id == model.ReferralSourceId)?.Name ?? string.Empty,
                JobRoleName = jobroles?.FirstOrDefault(j => j.Id == model.JobRoleId)?.Name ?? string.Empty
            };

            return View(viewModel);
        }

        // POST: AttendeesController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Delete(Guid id, IFormCollection collection)
        {
            try
            {
                await _service.Api.Attendees[id].DeleteAsync();
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
