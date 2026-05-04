using System;
using System.Collections.Generic;
using System.Text;
using static System.Windows.Forms.AxHost;

namespace WinFormsApp1.Models
{
	public class DataManager
	{
		public List <Candidate> Candidates { get; set; }
		public List <Vacancy> Vacancies { get; set; }
		public List <Interview> Interviews { get; set; }
		public DataManager()
		{
			Candidates = new List<Candidate>();
			Vacancies = new List<Vacancy>();
			Interviews = new List<Interview>();
			TestData();
		}
		private void TestData()
		{
			Candidate c1 = new Candidate("Іван Петренко", "0971112233", "2 роки", CandidateState.Invited, "C#, SQL, WinForms", 1500m);
			Candidate c2 = new Candidate("Олена Коваленко", "0509998877", "Без досвіду", CandidateState.Accepted, "C#, основи ООП", 800m);

			Candidates.Add(c1);
			Candidates.Add(c2);

			Vacancy v1 = new Vacancy("Розробник C#", "Tech Company", VacancyState.Open, "C#, .NET", 70000m);
			Vacancy v2 = new Vacancy("Молодший розробник", "Startup", VacancyState.Open, "C#, SQL", 50000m);

			Vacancies.Add(v1);
			Vacancies.Add(v2);

			Interview i1 = new Interview(c1, v2, DateTime.Now.AddDays(2));
			Interviews.Add(i1);
		}

	}
}
