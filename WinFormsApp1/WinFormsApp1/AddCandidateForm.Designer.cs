namespace WinFormsApp1
{
	partial class AddCandidateForm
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
			label4 = new Label();
			label5 = new Label();
			numSalary = new NumericUpDown();
			txtName = new TextBox();
			txtNumber = new TextBox();
			txtSkills = new TextBox();
			txtExp = new TextBox();
			label6 = new Label();
			cmbState = new ComboBox();
			btnSave = new Button();
			btnCancel = new Button();
			((System.ComponentModel.ISupportInitialize)numSalary).BeginInit();
			SuspendLayout();
			// 
			// label1
			// 
			label1.AutoSize = true;
			label1.Location = new Point(8, 9);
			label1.Name = "label1";
			label1.Size = new Size(26, 15);
			label1.TabIndex = 0;
			label1.Text = "ПІБ";
			// 
			// label2
			// 
			label2.AutoSize = true;
			label2.Location = new Point(8, 43);
			label2.Name = "label2";
			label2.Size = new Size(56, 15);
			label2.TabIndex = 1;
			label2.Text = "Телефон";
			// 
			// label3
			// 
			label3.AutoSize = true;
			label3.Location = new Point(8, 82);
			label3.Name = "label3";
			label3.Size = new Size(55, 15);
			label3.TabIndex = 2;
			label3.Text = "Навички";
			// 
			// label4
			// 
			label4.AutoSize = true;
			label4.Location = new Point(8, 120);
			label4.Name = "label4";
			label4.Size = new Size(43, 15);
			label4.TabIndex = 3;
			label4.Text = "Досвід";
			// 
			// label5
			// 
			label5.AutoSize = true;
			label5.Location = new Point(8, 155);
			label5.Name = "label5";
			label5.Size = new Size(58, 15);
			label5.TabIndex = 4;
			label5.Text = "Зарплата";
			// 
			// numSalary
			// 
			numSalary.Location = new Point(75, 155);
			numSalary.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
			numSalary.Name = "numSalary";
			numSalary.Size = new Size(120, 23);
			numSalary.TabIndex = 5;
			// 
			// txtName
			// 
			txtName.Location = new Point(75, 9);
			txtName.Name = "txtName";
			txtName.Size = new Size(223, 23);
			txtName.TabIndex = 6;
			// 
			// txtNumber
			// 
			txtNumber.Location = new Point(75, 43);
			txtNumber.Name = "txtNumber";
			txtNumber.Size = new Size(223, 23);
			txtNumber.TabIndex = 7;
			// 
			// txtSkills
			// 
			txtSkills.Location = new Point(75, 82);
			txtSkills.Name = "txtSkills";
			txtSkills.Size = new Size(223, 23);
			txtSkills.TabIndex = 8;
			// 
			// txtExp
			// 
			txtExp.Location = new Point(75, 120);
			txtExp.Name = "txtExp";
			txtExp.Size = new Size(223, 23);
			txtExp.TabIndex = 9;
			// 
			// label6
			// 
			label6.AutoSize = true;
			label6.Location = new Point(12, 190);
			label6.Name = "label6";
			label6.Size = new Size(43, 15);
			label6.TabIndex = 10;
			label6.Text = "Статус";
			// 
			// cmbState
			// 
			cmbState.FormattingEnabled = true;
			cmbState.Location = new Point(75, 187);
			cmbState.Name = "cmbState";
			cmbState.Size = new Size(121, 23);
			cmbState.TabIndex = 11;
			// 
			// btnSave
			// 
			btnSave.Location = new Point(8, 228);
			btnSave.Name = "btnSave";
			btnSave.Size = new Size(88, 33);
			btnSave.TabIndex = 12;
			btnSave.Text = "Зберегти";
			btnSave.UseVisualStyleBackColor = true;
			btnSave.Click += btnSave_Click;
			// 
			// btnCancel
			// 
			btnCancel.Location = new Point(103, 228);
			btnCancel.Name = "btnCancel";
			btnCancel.Size = new Size(93, 33);
			btnCancel.TabIndex = 13;
			btnCancel.Text = "Скасувати";
			btnCancel.UseVisualStyleBackColor = true;
			btnCancel.Click += btnCancel_Click;
			// 
			// AddCandidateForm
			// 
			AutoScaleDimensions = new SizeF(7F, 15F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(800, 450);
			Controls.Add(btnCancel);
			Controls.Add(btnSave);
			Controls.Add(cmbState);
			Controls.Add(label6);
			Controls.Add(txtExp);
			Controls.Add(txtSkills);
			Controls.Add(txtNumber);
			Controls.Add(txtName);
			Controls.Add(numSalary);
			Controls.Add(label5);
			Controls.Add(label4);
			Controls.Add(label3);
			Controls.Add(label2);
			Controls.Add(label1);
			Name = "AddCandidateForm";
			Text = "AddCandidateForm";
			((System.ComponentModel.ISupportInitialize)numSalary).EndInit();
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion

		private Label label1;
		private Label label2;
		private Label label3;
		private Label label4;
		private Label label5;
		private NumericUpDown numSalary;
		private TextBox txtName;
		private TextBox txtNumber;
		private TextBox txtSkills;
		private TextBox txtExp;
		private Label label6;
		private ComboBox cmbState;
		private Button btnSave;
		private Button btnCancel;
	}
}