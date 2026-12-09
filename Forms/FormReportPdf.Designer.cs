namespace FitnessClubApp.Forms;

partial class FormReportPdf
{
	private System.ComponentModel.IContainer? components = null;
	private System.Windows.Forms.Label labelDate = null!;
	private System.Windows.Forms.DateTimePicker dateTimePickerDate = null!;
	private System.Windows.Forms.Button buttonExport = null!;

	protected override void Dispose(bool disposing)
	{
		if (disposing && (components != null)) components.Dispose();
		base.Dispose(disposing);
	}

	private void InitializeComponent()
	{
		labelDate = new System.Windows.Forms.Label();
		dateTimePickerDate = new System.Windows.Forms.DateTimePicker();
		buttonExport = new System.Windows.Forms.Button();
		SuspendLayout();

		labelDate.AutoSize = true;
		labelDate.Location = new System.Drawing.Point(24, 28);
		labelDate.Text = "Дата отчета:";

		dateTimePickerDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		dateTimePickerDate.Location = new System.Drawing.Point(125, 24);
		dateTimePickerDate.Size = new System.Drawing.Size(145, 27);

		buttonExport.Location = new System.Drawing.Point(24, 72);
		buttonExport.Size = new System.Drawing.Size(246, 36);
		buttonExport.Text = "Сформировать PDF с диаграммой";
		buttonExport.Click += buttonExport_Click;

		ClientSize = new System.Drawing.Size(295, 130);
		Controls.Add(labelDate);
		Controls.Add(dateTimePickerDate);
		Controls.Add(buttonExport);
		FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
		MaximizeBox = false;
		MinimizeBox = false;
		StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "Диаграмма посещений (PDF)";
		ResumeLayout(false);
		PerformLayout();
	}
}