using WinFormsApp1.Models;

namespace WinFormsApp1
{
	public partial class Form1 : Form
	{
		DataManager data;
		public Form1()
		{
			InitializeComponent();
			data = new DataManager();
			UpdateLists();
		}
		private void UpdateLists()
		{
			listCandidates.Items.Clear();
			listVacancies.Items.Clear();
			listInterviews.Items.Clear();
			foreach (Candidate c in data.Candidates)
			{
				listCandidates.Items.Add(c.GetInfo());
			}
			foreach (Vacancy v in data.Vacancies)
			{
				listVacancies.Items.Add(v.GetInfo());
			}
			foreach (Interview i in data.Interviews)
			{
				listInterviews.Items.Add(i.GetInfo());
			}
		}

		private void btnAddCandidate_Click(object sender, EventArgs e)
		{
			AddCandidateForm addForm = new AddCandidateForm();
			if (addForm.ShowDialog() == DialogResult.OK)
			{
				Candidate newCandidate = addForm.CreatedCandidate;
				data.Candidates.Add(newCandidate);
				UpdateLists();
			}
		}

		private void btnDeleteCandidate_Click(object sender, EventArgs e)
		{
			if (listCandidates.SelectedItems.Count == 0)
			{
				MessageBox.Show("Будь ласка, виберіть кандидата для видалення.");
				return;
			}
			DialogResult result = MessageBox.Show("Ви впевненні що хочете видалити цього кандидата?", "Підтвердження видалення",
			MessageBoxButtons.YesNo, MessageBoxIcon.Question
			);
			if (result == DialogResult.Yes)
			{
				int selectedIndex = listCandidates.SelectedIndex;
				data.Candidates.RemoveAt(selectedIndex);
				UpdateLists();
			}
		}

		private void btnAddVacancies_Click(object sender, EventArgs e)
		{
			AddVacancyForm addForm = new AddVacancyForm();
			if (addForm.ShowDialog() == DialogResult.OK)
			{
				Vacancy newVacancy = addForm.CreatedVacancy;
				data.Vacancies.Add(newVacancy);
				UpdateLists();
			}
		}

		private void btnDeleteVacancy_Click(object sender, EventArgs e)
		{
			if (listVacancies.SelectedItems.Count == 0)
			{
				MessageBox.Show("Будь ласка, виберіть вакансію для видалення.");
				return;
			}
			DialogResult result = MessageBox.Show("Ви впевненні що хочете видалити цю вакансію?", "Підтвердження видалення",
			MessageBoxButtons.YesNo, MessageBoxIcon.Question
			);
			if (result == DialogResult.Yes)
			{
				int selectedIndex = listVacancies.SelectedIndex;
				data.Vacancies.RemoveAt(selectedIndex);
				UpdateLists();
			}
		}

		private void btnAddInterviewForm_Click(object sender, EventArgs e)
		{
			AddInterviewForm addForm = new AddInterviewForm(data.Candidates, data.Vacancies);
			if (addForm.ShowDialog() == DialogResult.OK)
			{
				Interview newInterview = addForm.CreatedInterview;
				data.Interviews.Add(newInterview);
				UpdateLists();
			}
		}

		private void btnDeleteInterviewForm_Click(object sender, EventArgs e)
		{
			if (listInterviews.SelectedItems.Count == 0)
			{
				MessageBox.Show("Будь ласка, виберіть інтерв'ю для видалення.");
				return;
			}
			DialogResult result = MessageBox.Show("Ви впевненні що хочете видалити цей запис інтерв'ю?", "Підтвердження видалення",
			MessageBoxButtons.YesNo, MessageBoxIcon.Question
			);
			if (result == DialogResult.Yes)
			{
				int selectedIndex = listInterviews.SelectedIndex;
				data.Interviews.RemoveAt(selectedIndex);
				UpdateLists();
			}
		}
	}
}
