using ConferenceAttendees.Mvc.Models;
using ConferenceAttendees.Mvc.Services.Base;
using ConferenceAttendees.Mvc.Services.Base.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Diagnostics;
using System.Net.Security;
using System.Net.Sockets;
using System.Security.Cryptography.X509Certificates;

namespace ConferenceAttendees.Mvc.Controllers
{
    public class HomeController : Controller
    {
        private readonly IServiceClient _service;
        private readonly IConfiguration _configuration;

        public HomeController(IServiceClient service, IConfiguration configuration)
        {
            this._service = service;
            this._configuration = configuration;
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

        public async Task<IActionResult> Test()
        {
            using var client = new HttpClient();
            var url = _configuration.GetConnectionString("Api");
            //var cert = await GetCertificateAsync(url);
            client.BaseAddress = new Uri(url);

            var result = await client.GetAsync("/api/home");

            var content = await result.Content.ReadAsStringAsync();

            if (string.IsNullOrWhiteSpace(content))
            {
                content = "OK";
            }
            
            return Content(content);
        }

        public async Task<X509Certificate2?> GetCertificateAsync(string hostname, int port = 443)
        {
            using var tcpClient = new TcpClient(hostname, port);
            using var sslStream = new SslStream(tcpClient.GetStream(), true, (sender, cert, chain, error) =>
            {
                return true;
            });

            await sslStream.AuthenticateAsClientAsync(hostname);

            var remoteCert = sslStream.RemoteCertificate;

            return (remoteCert != null ? new X509Certificate2(remoteCert) : null);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
