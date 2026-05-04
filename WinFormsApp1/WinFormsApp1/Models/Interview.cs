using System;
using System.Collections.Generic;
using System.Text;

namespace WinFormsApp1.Models
{
	public class Interview
	{
		public Candidate TargetCandidate { get; set; }
		public Vacancy TargetVacancy { get; set; }
		public DateTime ScheduledDate { get; set; }
		public Interview(Candidate candidate, Vacancy vacancy, DateTime scheduledDate)
		{
			TargetCandidate = candidate;
			TargetVacancy = vacancy;
			ScheduledDate = scheduledDate;
		}
		public string GetInfo()
		{
			return $"{TargetCandidate.ContactName} - {TargetVacancy.JobTitle} - {ScheduledDate}";
		}
	}
}
