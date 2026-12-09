namespace FitnessClubApp.Forms;

partial class FormReportExcel
{
	private System.ComponentModel.IContainer? components = null;
	private System.Windows.Forms.Label labelFrom = null!;
	private System.Windows.Forms.Label labelTo = null!;
	private System.Windows.Forms.DateTimePicker dateTimePickerFrom = null!;
	private System.Windows.Forms.DateTimePicker dateTimePickerTo = null!;
	private System.Windows.Forms.Button buttonExport = null!;

	protected override void Dispose(bool disposing)
	{
		if (disposing && (components != null)) components.Dispose();
		base.Dispose(disposing);
	}

	private void InitializeComponent()
	{
		labelFrom = new System.Windows.Forms.Label();
		labelTo = new System.Windows.Forms.Label();
		dateTimePickerFrom = new System.Windows.Forms.DateTimePicker();
		dateTimePickerTo = new System.Windows.Forms.DateTimePicker();
		buttonExport = new System.Windows.Forms.Button();
		SuspendLayout();

		labelFrom.AutoSize = true;
		labelFrom.Location = new System.Drawing.Point(24, 26);
		labelFrom.Text = "Дата начала:";

		dateTimePickerFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		dateTimePickerFrom.Location = new System.Drawing.Point(130, 22);
		dateTimePickerFrom.Size = new System.Drawing.Size(140, 27);

		labelTo.AutoSize = true;
		labelTo.Location = new System.Drawing.Point(24, 66);
		labelTo.Text = "Дата окончания:";

		dateTimePickerTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		dateTimePickerTo.Location = new System.Drawing.Point(130, 62);
		dateTimePickerTo.Size = new System.Drawing.Size(140, 27);

		buttonExport.Location = new System.Drawing.Point(24, 110);
		buttonExport.Size = new System.Drawing.Size(246, 36);
		buttonExport.Text = "Сформировать Excel (.xlsx)";
		buttonExport.Click += buttonExport_Click;

		ClientSize = new System.Drawing.Size(295, 170);
		Controls.Add(labelFrom);
		Controls.Add(dateTimePickerFrom);
		Controls.Add(labelTo);
		Controls.Add(dateTimePickerTo);
		Controls.Add(buttonExport);
		FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
		MaximizeBox = false;
		MinimizeBox = false;
		StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		Text = "Отчет по операциям (Excel)";
		ResumeLayout(false);
		PerformLayout();
	}
}