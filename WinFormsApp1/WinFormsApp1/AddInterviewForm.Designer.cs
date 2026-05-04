namespace WinFormsApp1
{
	partial class AddInterviewForm
	{
		/// <summary>
		/// Required designer variable.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		/// Clean up any resources being used.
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
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			cmbCandidates = new ComboBox();
			cmbVacancies = new ComboBox();
			dtpDate = new DateTimePicker();
			btnSave = new Button();
			btnDelete = new Button();
			label1 = new Label();
			label2 = new Label();
			SuspendLayout();
			// 
			// cmbCandidates
			// 
			cmbCandidates.FormattingEnabled = true;
			cmbCandidates.Location = new Point(12, 24);
			cmbCandidates.Name = "cmbCandidates";
			cmbCandidates.Size = new Size(273, 23);
			cmbCandidates.TabIndex = 0;
			// 
			// cmbVacancies
			// 
			cmbVacancies.FormattingEnabled = true;
			cmbVacancies.Location = new Point(309, 24);
			cmbVacancies.Name = "cmbVacancies";
			cmbVacancies.Size = new Size(273, 23);
			cmbVacancies.TabIndex = 1;
			// 
			// dtpDate
			// 
			dtpDate.CustomFormat = "dd.MM.yyyy HH:mm";
			dtpDate.Location = new Point(588, 24);
			dtpDate.Name = "dtpDate";
			dtpDate.Size = new Size(200, 23);
			dtpDate.TabIndex = 2;
			// 
			// btnSave
			// 
			btnSave.Location = new Point(510, 390);
			btnSave.Name = "btnSave";
			btnSave.Size = new Size(136, 48);
			btnSave.TabIndex = 3;
			btnSave.Text = "Зберегти";
			btnSave.UseVisualStyleBackColor = true;
			btnSave.Click += btnSave_Click;
			// 
			// btnDelete
			// 
			btnDelete.Location = new Point(652, 390);
			btnDelete.Name = "btnDelete";
			btnDelete.Size = new Size(136, 48);
			btnDelete.TabIndex = 4;
			btnDelete.Text = "Видалити";
			btnDelete.UseVisualStyleBackColor = true;
			btnDelete.Click += btnDelete_Click;
			// 
			// label1
			// 
			label1.AutoSize = true;
			label1.Location = new Point(104, 6);
			label1.Name = "label1";
			label1.Size = new Size(64, 15);
			label1.TabIndex = 5;
			label1.Text = "Кандидати";
			// 
			// label2
			// 
			label2.AutoSize = true;
			label2.Location = new Point(437, 6);
			label2.Name = "label2";
			label2.Size = new Size(51, 15);
			label2.TabIndex = 6;
			label2.Text = "Вакансії";
			// 
			// AddInterviewForm
			// 
			AutoScaleDimensions = new SizeF(7F, 15F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(800, 450);
			Controls.Add(label2);
			Controls.Add(label1);
			Controls.Add(btnDelete);
			Controls.Add(btnSave);
			Controls.Add(dtpDate);
			Controls.Add(cmbVacancies);
			Controls.Add(cmbCandidates);
			Name = "AddInterviewForm";
			Text = "AddInterviewForm";
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion

		private ComboBox cmbCandidates;
		private ComboBox cmbVacancies;
		private DateTimePicker dtpDate;
		private Button btnSave;
		private Button btnDelete;
		private Label label1;
		private Label label2;
	}
}