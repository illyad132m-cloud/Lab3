using System;
using System.Collections.Generic;
using System.Text;

namespace WinFormsApp1.Models
{
	public class Vacancy
	{
		public string JobTitle { get; set; }
		public string Company { get; set; }
		public string Req { get; set; }
		public decimal Salary { get; set; }
		public VacancyState VacState { get; set; }
		public Vacancy(string jobTitle, string company, VacancyState vacstate, string req, decimal salary)
		{
			JobTitle = jobTitle;
			Company = company;
			Req = req;
			Salary = salary;
			VacState = vacstate;
		}
		public string GetInfo()
		{
			return $"{JobTitle} в {Company} - {Req} - {Salary} грн - {VacState}";
		}
	}
}
