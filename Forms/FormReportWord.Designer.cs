namespace FitnessClubApp.Forms;

partial class FormReportWord
{
	private System.ComponentModel.IContainer? components = null;
	private System.Windows.Forms.CheckBox checkBoxTrainers = null!;
	private System.Windows.Forms.CheckBox checkBoxMembershipTypes = null!;
	private System.Windows.Forms.CheckBox checkBoxClasses = null!;
	private System.Windows.Forms.Button buttonExport = null!;

	protected override void Dispose(bool disposing)
	{
		if (disposing && (components != null)) components.Dispose();
		base.Dispose(disposing);
	}

	private void InitializeComponent()
	{
		checkBoxTrainers = new System.Windows.Forms.CheckBox();
		checkBoxMembershipTypes = new System.Windows.Forms.CheckBox();
		checkBoxClasses = new System.Windows.Forms.CheckBox();
		buttonExport = new System.Windows.Forms.Button();
		SuspendLayout();

		checkBoxTrainers.AutoSize = true;
		checkBoxTrainers.Checked = true;
		checkBoxTrainers.CheckState = System.Windows.Forms.CheckState.Checked;
		checkBoxTrainers.Location = new System.Drawing.Point(24, 24);
		checkBoxTrainers.Name = "checkBoxTrainers";
		checkBoxTrainers.Size = new System.Drawing.Size(120, 24);
		checkBoxTrainers.Text = "Тренеры";

		checkBoxMembershipTypes.AutoSize = true;
		checkBoxMembershipTypes.Checked = true;
		checkBoxMembershipTypes.CheckState = System.Windows.Forms.CheckState.Checked;
		checkBoxMembershipTypes.Location = new System.Drawing.Point(24, 58);
		checkBoxMembershipTypes.Name = "checkBoxMembershipTypes";
		checkBoxMembershipTypes.Size = new System.Drawing.Size(180, 24);
		checkBoxMembershipTypes.Text = "Виды абонементов";

		checkBoxClasses.AutoSize = true;
		checkBoxClasses.Checked = true;
		checkBoxClasses.CheckState = System.Windows.Forms.CheckState.Checked;
		checkBoxClasses.Location = new System.Drawing.Point(24, 92);
		checkBoxClasses.Name = "checkBoxClasses";
		checkBoxClasses.Size = new System.Drawing.Size(120, 24);
		checkBoxClasses.Text = "Занятия";

		buttonExport.Location = new System.Drawing.Point(24, 136);
		buttonExport.Name = "buttonExport";
		buttonExport.Size = new System.Drawing.Size(240, 36);
		buttonExport.Text = "Сформировать Word (.docx)";
		buttonExport.Click += buttonExport_Click;

		ClientSize = new System.Drawing.Size(290, 195);
		Controls.Add(checkBoxTrainers);
		Controls.Add(checkBoxMembershipTypes);
		Controls.Add(checkBoxClasses);
		Controls.Add(buttonExport);
		FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
		MaximizeBox = false;
		MinimizeBox = false;
		StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "Отчет по справочникам (Word)";
		ResumeLayout(false);
		PerformLayout();
	}
}