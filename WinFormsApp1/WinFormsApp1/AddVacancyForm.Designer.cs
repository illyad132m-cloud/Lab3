namespace WinFormsApp1
{
	partial class AddVacancyForm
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
			label1 = new Label();
			label2 = new Label();
			label3 = new Label();
			label5 = new Label();
			txtJobTittle = new TextBox();
			txtCompany = new TextBox();
			txtReq = new TextBox();
			numSalary = new NumericUpDown();
			cmbStatus = new ComboBox();
			label6 = new Label();
			label7 = new Label();
			btnSave = new Button();
			btnCancel = new Button();
			((System.ComponentModel.ISupportInitialize)numSalary).BeginInit();
			SuspendLayout();
			// 
			// label1
			// 
			label1.AutoSize = true;
			label1.Location = new Point(12, 9);
			label1.Name = "label1";
			label1.Size = new Size(0, 15);
			label1.TabIndex = 0;
			// 
			// label2
			// 
			label2.AutoSize = true;
			label2.Location = new Point(12, 47);
			label2.Name = "label2";
			label2.Size = new Size(59, 15);
			label2.TabIndex = 1;
			label2.Text = "Компанія";
			// 
			// label3
			// 
			label3.AutoSize = true;
			label3.Location = new Point(12, 90);
			label3.Name = "label3";
			label3.Size = new Size(49, 15);
			label3.TabIndex = 2;
			label3.Text = "Вимоги";
			// 
			// label5
			// 
			label5.AutoSize = true;
			label5.Location = new Point(12, 130);
			label5.Name = "label5";
			label5.Size = new Size(58, 15);
			label5.TabIndex = 4;
			label5.Text = "Зарплата";
			// 
			// txtJobTittle
			// 
			txtJobTittle.Location = new Point(77, 9);
			txtJobTittle.Name = "txtJobTittle";
			txtJobTittle.Size = new Size(157, 23);
			txtJobTittle.TabIndex = 5;
			txtJobTittle.TextChanged += txtName_TextChanged;
			// 
			// txtCompany
			// 
			this.txtCompany.Location = new Point(77, 47);
			this.txtCompany.Name = "txtCompany";
			this.txtCompany.Size = new Size(157, 23);
			this.txtCompany.TabIndex = 6;
			// 
			// txtReq
			// 
			txtReq.Location = new Point(77, 90);
			txtReq.Name = "txtReq";
			txtReq.Size = new Size(157, 23);
			txtReq.TabIndex = 7;
			// 
			// numSalary
			// 
			numSalary.Location = new Point(78, 128);
			numSalary.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
			numSalary.Name = "numSalary";
			numSalary.Size = new Size(120, 23);
			numSalary.TabIndex = 9;
			// 
			// cmbStatus
			// 
			cmbStatus.FormattingEnabled = true;
			cmbStatus.Location = new Point(78, 168);
			cmbStatus.Name = "cmbStatus";
			cmbStatus.Size = new Size(121, 23);
			cmbStatus.TabIndex = 10;
			cmbStatus.SelectedIndexChanged += cmbStatus_SelectedIndexChanged;
			// 
			// label6
			// 
			label6.AutoSize = true;
			label6.Location = new Point(18, 171);
			label6.Name = "label6";
			label6.Size = new Size(43, 15);
			label6.TabIndex = 11;
			label6.Text = "Статус";
			// 
			// label7
			// 
			label7.AutoSize = true;
			label7.Location = new Point(12, 9);
			label7.Name = "label7";
			label7.Size = new Size(47, 15);
			label7.TabIndex = 12;
			label7.Text = "Посада";
			// 
			// btnSave
			// 
			btnSave.Location = new Point(12, 208);
			btnSave.Name = "btnSave";
			btnSave.Size = new Size(91, 37);
			btnSave.TabIndex = 13;
			btnSave.Text = "Зберегти";
			btnSave.UseVisualStyleBackColor = true;
			btnSave.Click += btnSave_Click;
			// 
			// btnCancel
			// 
			btnCancel.Location = new Point(109, 208);
			btnCancel.Name = "btnCancel";
			btnCancel.Size = new Size(89, 37);
			btnCancel.TabIndex = 14;
			btnCancel.Text = "Скасувати";
			btnCancel.UseVisualStyleBackColor = true;
			btnCancel.Click += btnCancel_Click;
			// 
			// AddVacancyForm
			// 
			AutoScaleDimensions = new SizeF(7F, 15F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(800, 450);
			Controls.Add(btnCancel);
			Controls.Add(btnSave);
			Controls.Add(label7);
			Controls.Add(label6);
			Controls.Add(cmbStatus);
			Controls.Add(numSalary);
			Controls.Add(txtReq);
			Controls.Add(this.txtCompany);
			Controls.Add(txtJobTittle);
			Controls.Add(label5);
			Controls.Add(label3);
			Controls.Add(label2);
			Controls.Add(label1);
			Name = "AddVacancyForm";
			Text = "AddVacancy";
			((System.ComponentModel.ISupportInitialize)numSalary).EndInit();
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion

		private Label label1;
		private Label label2;
		private Label label3;
		private Label label5;
		private TextBox txtJobTittle;
		private TextBox txtCompany;
		private TextBox txtReq;
		private NumericUpDown numSalary;
		private ComboBox cmbStatus;
		private Label label6;
		private Label label7;
		private Button btnSave;
		private Button btnCancel;
	}
}