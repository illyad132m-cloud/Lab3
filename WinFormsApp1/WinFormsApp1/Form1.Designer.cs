namespace WinFormsApp1
{
	partial class Form1
	{
		/// <summary>
		///  Required designer variable.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		///  Clean up any resources being used.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#region Windows Form Designer generated code

		/// <summary>
		///  Required method for Designer support - do not modify
		///  the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			tabControl1 = new TabControl();
			tabPage1 = new TabPage();
			btnDeleteCandidate = new Button();
			btnAddCandidate = new Button();
			listCandidates = new ListBox();
			tabPage2 = new TabPage();
			btnDeleteVacancy = new Button();
			btnAddVacancies = new Button();
			listVacancies = new ListBox();
			tabPage3 = new TabPage();
			btnAddInterviewForm = new Button();
			btnDeleteInterviewForm = new Button();
			listInterviews = new ListBox();
			tabControl1.SuspendLayout();
			tabPage1.SuspendLayout();
			tabPage2.SuspendLayout();
			tabPage3.SuspendLayout();
			SuspendLayout();
			// 
			// tabControl1
			// 
			tabControl1.Controls.Add(tabPage1);
			tabControl1.Controls.Add(tabPage2);
			tabControl1.Controls.Add(tabPage3);
			tabControl1.Location = new Point(0, 0);
			tabControl1.Name = "tabControl1";
			tabControl1.SelectedIndex = 0;
			tabControl1.Size = new Size(438, 161);
			tabControl1.TabIndex = 0;
			// 
			// tabPage1
			// 
			tabPage1.Controls.Add(btnDeleteCandidate);
			tabPage1.Controls.Add(btnAddCandidate);
			tabPage1.Controls.Add(listCandidates);
			tabPage1.Location = new Point(4, 24);
			tabPage1.Name = "tabPage1";
			tabPage1.Padding = new Padding(3);
			tabPage1.Size = new Size(430, 133);
			tabPage1.TabIndex = 0;
			tabPage1.Text = "Кандидати";
			tabPage1.UseVisualStyleBackColor = true;
			// 
			// btnDeleteCandidate
			// 
			btnDeleteCandidate.Location = new Point(264, 107);
			btnDeleteCandidate.Name = "btnDeleteCandidate";
			btnDeleteCandidate.Size = new Size(75, 23);
			btnDeleteCandidate.TabIndex = 2;
			btnDeleteCandidate.Text = "Видалити";
			btnDeleteCandidate.UseVisualStyleBackColor = true;
			btnDeleteCandidate.Click += btnDeleteCandidate_Click;
			// 
			// btnAddCandidate
			// 
			btnAddCandidate.Location = new Point(345, 107);
			btnAddCandidate.Name = "btnAddCandidate";
			btnAddCandidate.Size = new Size(79, 23);
			btnAddCandidate.TabIndex = 1;
			btnAddCandidate.Text = "Додати ";
			btnAddCandidate.UseVisualStyleBackColor = true;
			btnAddCandidate.Click += btnAddCandidate_Click;
			// 
			// listCandidates
			// 
			listCandidates.FormattingEnabled = true;
			listCandidates.Location = new Point(0, 0);
			listCandidates.Name = "listCandidates";
			listCandidates.Size = new Size(430, 139);
			listCandidates.TabIndex = 0;
			// 
			// tabPage2
			// 
			tabPage2.Controls.Add(btnDeleteVacancy);
			tabPage2.Controls.Add(btnAddVacancies);
			tabPage2.Controls.Add(listVacancies);
			tabPage2.Location = new Point(4, 24);
			tabPage2.Name = "tabPage2";
			tabPage2.Padding = new Padding(3);
			tabPage2.Size = new Size(430, 133);
			tabPage2.TabIndex = 1;
			tabPage2.Text = "Вакансії";
			tabPage2.UseVisualStyleBackColor = true;
			// 
			// btnDeleteVacancy
			// 
			btnDeleteVacancy.Location = new Point(268, 107);
			btnDeleteVacancy.Name = "btnDeleteVacancy";
			btnDeleteVacancy.Size = new Size(75, 23);
			btnDeleteVacancy.TabIndex = 3;
			btnDeleteVacancy.Text = "Видалити";
			btnDeleteVacancy.UseVisualStyleBackColor = true;
			btnDeleteVacancy.Click += btnDeleteVacancy_Click;
			// 
			// btnAddVacancies
			// 
			btnAddVacancies.Location = new Point(349, 107);
			btnAddVacancies.Name = "btnAddVacancies";
			btnAddVacancies.Size = new Size(75, 23);
			btnAddVacancies.TabIndex = 2;
			btnAddVacancies.Text = "Додати";
			btnAddVacancies.UseVisualStyleBackColor = true;
			btnAddVacancies.Click += btnAddVacancies_Click;
			// 
			// listVacancies
			// 
			listVacancies.FormattingEnabled = true;
			listVacancies.Location = new Point(0, 0);
			listVacancies.Name = "listVacancies";
			listVacancies.Size = new Size(430, 139);
			listVacancies.TabIndex = 1;
			// 
			// tabPage3
			// 
			tabPage3.Controls.Add(btnAddInterviewForm);
			tabPage3.Controls.Add(btnDeleteInterviewForm);
			tabPage3.Controls.Add(listInterviews);
			tabPage3.Location = new Point(4, 24);
			tabPage3.Name = "tabPage3";
			tabPage3.Padding = new Padding(3);
			tabPage3.Size = new Size(430, 133);
			tabPage3.TabIndex = 2;
			tabPage3.Text = "Співбесіди";
			tabPage3.UseVisualStyleBackColor = true;
			// 
			// btnAddInterviewForm
			// 
			btnAddInterviewForm.Location = new Point(349, 104);
			btnAddInterviewForm.Name = "btnAddInterviewForm";
			btnAddInterviewForm.Size = new Size(75, 23);
			btnAddInterviewForm.TabIndex = 3;
			btnAddInterviewForm.Text = "Додати";
			btnAddInterviewForm.UseVisualStyleBackColor = true;
			btnAddInterviewForm.Click += btnAddInterviewForm_Click;
			// 
			// btnDeleteInterviewForm
			// 
			btnDeleteInterviewForm.Location = new Point(268, 104);
			btnDeleteInterviewForm.Name = "btnDeleteInterviewForm";
			btnDeleteInterviewForm.Size = new Size(75, 23);
			btnDeleteInterviewForm.TabIndex = 2;
			btnDeleteInterviewForm.Text = "Видалити";
			btnDeleteInterviewForm.UseVisualStyleBackColor = true;
			btnDeleteInterviewForm.Click += btnDeleteInterviewForm_Click;
			// 
			// listInterviews
			// 
			listInterviews.FormattingEnabled = true;
			listInterviews.Location = new Point(0, -3);
			listInterviews.Name = "listInterviews";
			listInterviews.Size = new Size(430, 139);
			listInterviews.TabIndex = 1;
			// 
			// Form1
			// 
			AutoScaleDimensions = new SizeF(7F, 15F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(800, 450);
			Controls.Add(tabControl1);
			Name = "Form1";
			Text = "Form1";
			tabControl1.ResumeLayout(false);
			tabPage1.ResumeLayout(false);
			tabPage2.ResumeLayout(false);
			tabPage3.ResumeLayout(false);
			ResumeLayout(false);
		}

		#endregion

		private TabControl tabControl1;
		private TabPage tabPage2;
		private TabPage tabPage1;
		private ListBox listCandidates;
		private ListBox listBox2;
		private TabPage tabPage3;
		private ListBox listInterviews;
		private ListBox listVacancies;
		private Button btnAddCandidate;
		private Button btnDeleteCandidate;
		private Button btnAddVacancies;
		private Button btnDeleteVacancy;
		private Button btnAddInterviewForm;
		private Button btnDeleteInterviewForm;
	}
}
