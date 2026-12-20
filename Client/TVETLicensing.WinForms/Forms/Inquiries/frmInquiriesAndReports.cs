using System.Text;

namespace TVETLicensing.WinForms.Forms.Inquiries;

public partial class frmInquiriesAndReports : ThemedForm
{
    /// <summary>Arabic column titles for the report grids (the grid generates its columns from the data).</summary>
    private static readonly Dictionary<string, string> Titles = new()
    {
        ["InstituteId"] = "رقم المعهد", ["LicenseNumber"] = "رقم الترخيص", ["Name"] = "الاسم", ["ManagerName"] = "المدير",
        ["Address"] = "العنوان", ["Phone"] = "الهاتف", ["LicenseIssueDate"] = "تاريخ الإصدار", ["LicenseExpiryDate"] = "تاريخ الانتهاء",
        ["IsActive"] = "نشط", ["Notes"] = "ملاحظات", ["CertificateId"] = "الرقم", ["CertificateNumber"] = "رقم الشهادة",
        ["EnrollmentId"] = "رقم التسجيل", ["TraineeId"] = "رقم المتدرب", ["TraineeName"] = "المتدرب", ["InstituteName"] = "المعهد",
        ["ProgramName"] = "البرنامج", ["Score"] = "الدرجة", ["GradeValuation"] = "التقدير", ["ResultStatus"] = "النتيجة",
        ["IssueDate"] = "تاريخ الإصدار", ["AccreditationDate"] = "تاريخ الاعتماد", ["IsAccredited"] = "معتمدة",
        ["ProgramId"] = "رقم البرنامج", ["ProgramType"] = "النوع", ["DurationHours"] = "عدد الساعات", ["StartDate"] = "تاريخ البدء",
        ["EndDate"] = "تاريخ الانتهاء", ["FeeBondId"] = "الرقم", ["BondNumber"] = "رقم السند", ["InstituteProgramId"] = "رقم الترخيص",
        ["BondDate"] = "تاريخ السند", ["Amount"] = "المبلغ", ["Description"] = "الوصف", ["EnrollmentDate"] = "تاريخ التسجيل",
        ["CompletionDate"] = "تاريخ الإكمال", ["AttendedHours"] = "ساعات الحضور", ["Status"] = "الحالة", ["WithdrawnDate"] = "تاريخ الانسحاب",
        ["WithdrawalReason"] = "سبب الانسحاب"
    };

    public frmInquiriesAndReports()
    {
        InitializeComponent();
    }

    private void frmInquiriesAndReports_Load(object? sender, EventArgs e)
    {
        cbReportType.SelectedIndex = 0;
        btnExportCsv.Enabled = false;
    }

    private void txtSearch_KeyPress(object? sender, KeyPressEventArgs e)
    {
        if (e.KeyChar != (char)Keys.Enter) return;

        e.Handled = true;
        btnRun.PerformClick();
    }

    private static bool Matches(string? value, string q) =>
        !string.IsNullOrEmpty(value) && value.Contains(q, StringComparison.OrdinalIgnoreCase);

    private async void btnRun_Click(object? sender, EventArgs e)
    {
        var q = txtSearch.Text.Trim();
        btnRun.Enabled = false;
        UseWaitCursor = true;
        try
        {
            switch (cbReportType.SelectedIndex)
            {
                case 0: // institutes
                {
                    var all = await AppServices.Institutes.GetAllAsync();
                    var result = string.IsNullOrEmpty(q) ? all : all.Where(x => Matches(x.Name, q) || Matches(x.LicenseNumber, q) || Matches(x.ManagerName, q)).ToList();
                    Show(result, $"إجمالي المعاهد: {result.Count}");
                    break;
                }

                case 1: // certificate matching
                {
                    if (!string.IsNullOrEmpty(q))
                    {
                        var cert = await AppServices.Certificates.GetByNumberAsync(q);
                        if (cert is not null)
                        {
                            Show(new List<CertificateDto> { cert }, "تمت مطابقة الشهادة بنجاح.");
                            break;
                        }
                    }

                    var all = await AppServices.Certificates.GetAllAsync();
                    var result = string.IsNullOrEmpty(q) ? all : all.Where(x => Matches(x.TraineeName, q) || Matches(x.CertificateNumber, q) || Matches(x.ProgramName, q)).ToList();
                    Show(result, $"إجمالي الشهادات: {result.Count}");
                    break;
                }

                case 2: // programs
                {
                    var all = await AppServices.Programs.GetAllAsync();
                    var result = string.IsNullOrEmpty(q) ? all : all.Where(x => Matches(x.Name, q) || Matches(x.ProgramType, q)).ToList();
                    Show(result, $"إجمالي البرامج: {result.Count}");
                    break;
                }

                case 3: // fee bonds
                {
                    var all = await AppServices.FeeBonds.GetAllAsync();
                    var result = string.IsNullOrEmpty(q) ? all : all.Where(x => Matches(x.InstituteName, q) || Matches(x.BondNumber, q) || Matches(x.ProgramName, q)).ToList();
                    Show(result, $"عدد السندات: {result.Count}   |   إجمالي التحصيل: {result.Sum(x => x.Amount):N2}");
                    break;
                }

                case 4: // enrollments
                {
                    var all = await AppServices.Enrollments.GetAllAsync();
                    var result = string.IsNullOrEmpty(q) ? all : all.Where(x => Matches(x.TraineeName, q) || Matches(x.InstituteName, q) || Matches(x.ProgramName, q) || Matches(x.Status, q)).ToList();
                    Show(result, $"إجمالي التسجيلات: {result.Count}");
                    break;
                }
            }
        }
        catch (Exception ex)
        {
            Msg.Error($"تعذر تنفيذ الاستعلام: {ex.Message}");
        }
        finally
        {
            UseWaitCursor = false;
            btnRun.Enabled = true;
        }
    }

    private void Show<T>(List<T> rows, string summary)
    {
        dgvResults.DataSource = rows;
        foreach (DataGridViewColumn column in dgvResults.Columns)
        {
            if (Titles.TryGetValue(column.DataPropertyName, out var title))
                column.HeaderText = title;

            column.MinimumWidth = 90;
            if (column.ValueType == typeof(DateOnly) || column.ValueType == typeof(DateOnly?))
                column.DefaultCellStyle.Format = Fmt.DateFormat;
            else if (column.ValueType == typeof(decimal) || column.ValueType == typeof(decimal?))
                column.DefaultCellStyle.Format = "0.##";
        }

        lblSummary.Text = summary;
        btnExportCsv.Enabled = rows.Count > 0;
    }

    private void btnExportCsv_Click(object? sender, EventArgs e)
    {
        if (dgvResults.Rows.Count == 0) return;

        using var dialog = new SaveFileDialog { Filter = "CSV Files (*.csv)|*.csv", FileName = "TVET_Report.csv" };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            var sb = new StringBuilder();
            var headers = dgvResults.Columns.Cast<DataGridViewColumn>().Select(c => CsvCell(c.HeaderText));
            sb.AppendLine(string.Join(",", headers));

            foreach (DataGridViewRow row in dgvResults.Rows)
            {
                var cells = row.Cells.Cast<DataGridViewCell>().Select(c => CsvCell(c.FormattedValue?.ToString()));
                sb.AppendLine(string.Join(",", cells));
            }

            // UTF-8 with BOM so Excel opens the Arabic text correctly.
            File.WriteAllText(dialog.FileName, sb.ToString(), new UTF8Encoding(true));
            Msg.Info("تم تصدير التقرير بنجاح.");
        }
        catch (Exception ex)
        {
            Msg.Error($"تعذر تصدير التقرير: {ex.Message}");
        }
    }

    private void btnClose_Click(object? sender, EventArgs e) => Close();

    /// <summary>
    /// Quotes a CSV cell. Cells starting with = + - @ tab or CR are prefixed with an apostrophe
    /// so spreadsheet apps do not run them as formulas (CSV injection).
    /// </summary>
    private static string CsvCell(string? value)
    {
        var text = value ?? string.Empty;
        if (text.Length > 0 && "=+-@\t\r".Contains(text[0]))
            text = "'" + text;
        return $"\"{text.Replace("\"", "\"\"")}\"";
    }
}
