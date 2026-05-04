using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Xml.Linq;
using WinFormsApp1.Models;

namespace WinFormsApp1
{
	public partial class AddVacancyForm : Form
	{
		public Vacancy CreatedVacancy { get; private set; }
		public AddVacancyForm()
		{
			InitializeComponent();
			cmbStatus.DataSource = Enum.GetValues(typeof(VacancyState));
		}

		private void cmbStatus_SelectedIndexChanged(object sender, EventArgs e)
		{

		}

		private void btnSave_Click(object sender, EventArgs e)
		{
			if (string.IsNullOrWhiteSpace(txtJobTittle.Text) ||
				string.IsNullOrWhiteSpace(txtCompany.Text) ||
				string.IsNullOrWhiteSpace(txtReq.Text)) 
			{
				MessageBox.Show("Будь ласка заповніть усі поля!", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
				return;
			}
			string jobtittle = txtJobTittle.Text;
			string company = txtCompany.Text;
			string req = txtReq.Text;
			decimal salary = numSalary.Value;
			VacancyState state = (VacancyState)cmbStatus.SelectedItem;
			CreatedVacancy = new Vacancy(jobtittle, company, state, req, salary);
			this.DialogResult = DialogResult.OK;
			this.Close();
		}

		private void btnCancel_Click(object sender, EventArgs e)
		{
			this.DialogResult = DialogResult.Cancel;
			this.Close();
		}

		private void txtName_TextChanged(object sender, EventArgs e)
		{

		}
	}
}
