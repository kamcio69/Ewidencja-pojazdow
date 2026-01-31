namespace EwidencjaPojazdow
{
    partial class FormRaport
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            reportViewer1 = new Microsoft.Reporting.WinForms.ReportViewer();
            SuspendLayout();
            reportViewer1.Dock = DockStyle.Fill;
            reportViewer1.Location = new Point(0, 0);
            reportViewer1.Name = "reportViewer1";
            reportViewer1.ServerReport.BearerToken = null;
            reportViewer1.Size = new Size(684, 461);
            reportViewer1.TabIndex = 0;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(684, 461);
            Controls.Add(reportViewer1);
            Name = "FormRaport";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Lista pojazdów z przeglądem do wykonania w tym miesiącu";
            WindowState = FormWindowState.Maximized;
            Load += FormRaport_Load;
            ResumeLayout(false);
        }

        private Microsoft.Reporting.WinForms.ReportViewer reportViewer1;
    }
}
