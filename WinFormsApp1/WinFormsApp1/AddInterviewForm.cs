using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using WinFormsApp1.Models;

namespace WinFormsApp1
{
	public partial class AddInterviewForm : Form
	{
		public Interview CreatedInterview { get; private set; }
		public AddInterviewForm(List<Candidate> candidates, List<Vacancy> vacancies)
		{
			InitializeComponent();
			cmbCandidates.DataSource = candidates;
			cmbCandidates.DisplayMember = "ContactName";
			cmbVacancies.DataSource = vacancies;
			cmbVacancies.DisplayMember = "JobTitle";
		}

		private void btnSave_Click(object sender, EventArgs e)
		{
			if (cmbCandidates.SelectedIndex == -1 || cmbVacancies.SelectedIndex == -1)
			{
				MessageBox.Show("Будь ласка виберіть кандидата та вакансію!", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
				return;
			}
			Candidate selectedCandidate = (Candidate)cmbCandidates.SelectedItem;
			Vacancy selecetedVacancy = (Vacancy)cmbVacancies.SelectedItem;
			DateTime selectedDate = dtpDate.Value;
			CreatedInterview = new Interview(selectedCandidate, selecetedVacancy, selectedDate);
			this.DialogResult = DialogResult.OK;
			this.Close();

		}
		private void btnDelete_Click(object sender, EventArgs e)
		{
		this.DialogResult= DialogResult.Cancel;
		this.Close();
		}
	}
}
