using System;
using System.Collections.Generic;
using System.Text;

namespace WinFormsApp1.Models
{
	public class Candidate
	{
		public string ContactName { get; set; }
		public string ContactNumber { get; set; }
		public string Experience { get; set; }
		public string Skills { get; set; }
		public decimal Salary { get; set; }
		public CandidateState CurrentState { get; set; }
		public Candidate(string contactName, string contactNumber, string experience, CandidateState currentState, string skills, decimal salary)
		{
			ContactName = contactName;
			ContactNumber = contactNumber;
			Experience = experience;
			Skills = skills;
			Salary = salary;
			CurrentState = currentState;
		}
		public string GetInfo()
		{
			return $"{ContactName} - {ContactNumber} - {Experience} - {Skills} - {Salary} грн - {CurrentState}";
		}
	}
}
