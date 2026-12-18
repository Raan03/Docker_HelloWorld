using ConferenceAttendees.Mvc.Services.Base.Models;

namespace ConferenceAttendees.Mvc.Services.Base
{
    public class AttendeeViewModel : Attendee
    {
        public AttendeeViewModel(Attendee attendee)
        {
            Id = attendee.Id;
            FirstName = attendee.FirstName;
            LastName = attendee.LastName;
            EmailAddress = attendee.EmailAddress;
            PhoneNumber = attendee.PhoneNumber;
            GenderId = attendee.GenderId;
            ReferralSourceId = attendee.ReferralSourceId;
            JobRoleId = attendee.JobRoleId;
            CompanyName = attendee.CompanyName;
        }

        public string? GenderName { get; set; }
        public string? ReferralSourceName { get; set; }
        public string? JobRoleName { get; set; }

    }
}
