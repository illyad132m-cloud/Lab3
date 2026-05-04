using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Web;
using System.Windows.Forms;
using WinFormsApp1.Models;

namespace WinFormsApp1
{
	public partial class AddCandidateForm : Form

	{
		public Candidate CreatedCandidate { get; private set; }
		public AddCandidateForm()
		{
			InitializeComponent();
			cmbState.DataSource = Enum.GetValues(typeof(CandidateState));
		}
		
		private void cmbState_SelectedIndexChanged(object sender, EventArgs e)
		{

		}

		private void btnCancel_Click(object sender, EventArgs e)
		{
			this.DialogResult = DialogResult.Cancel;
			this.Close();
		}

		private void btnSave_Click(object sender, EventArgs e)
		{
			if (string.IsNullOrWhiteSpace(txtName.Text) || 
			string.IsNullOrEmpty(txtNumber.Text) || 
			string.IsNullOrEmpty(txtSkills.Text) ||
			string.IsNullOrEmpty(txtExp.Text))
			{
				MessageBox.Show("Будь ласка заповніть усі поля!", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
				return;
			}
			string name = txtName.Text;
			string number = txtNumber.Text;
			string experience = txtExp.Text;
			string skills = txtSkills.Text;
			decimal	salary = numSalary.Value;
			CandidateState state = (CandidateState)cmbState.SelectedItem;
			CreatedCandidate = new Candidate(name, number, experience, state, skills, salary);
			this.DialogResult = DialogResult.OK;
			this.Close();

		}
	}
}
