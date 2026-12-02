namespace RadixSort;

public partial class MainForm : Form
{
    private const string DataFileFilter = "Texto (*.txt)|*.txt|CSV (*.csv)|*.csv|JSON (*.json)|*.json|XML (*.xml)|*.xml";
    private const string ImportFileFilter = "Archivos compatibles (*.txt;*.csv;*.json;*.xml)|*.txt;*.csv;*.json;*.xml|" + DataFileFilter;

    private static readonly string SampleFolder = Path.Combine(AppContext.BaseDirectory, "DatosPrueba");

    private readonly DataFileHandler fileHandler = new();
    private readonly TraceExporter traceExporter = new();
    private SortRun? currentRun;
    private string loadedSample = "";
    private bool inputChangedSinceRun = true;
    private int currentStep;

    public MainForm()
    {
        InitializeComponent();
        GridStyle.Apply(MetricsGrid, "Métrica", "Valor");
        GridStyle.Apply(ComparisonGrid, "Métrica", "LSD", "MSD", "MSD in-place");
        CountNumeric.Maximum = SortCatalog.MaxItems;

        TypeComboBox.DisplayMember = nameof(ISortableType.Name);
        TypeComboBox.Items.AddRange(SortCatalog.Types.Cast<object>().ToArray());
        VariantComboBox.Items.AddRange(Enum.GetValues<SortVariant>().Select(RadixSorter.Name).Cast<object>().ToArray());
        VariantComboBox.SelectedIndex = 0;
        DirectionComboBox.SelectedIndex = 0;
        TypeComboBox.SelectedItem = SortCatalog.Types.First(type => type.Name == "int");
    }

    private ISortableType SelectedType => (ISortableType)TypeComboBox.SelectedItem!;

    private SortVariant SelectedVariant => (SortVariant)VariantComboBox.SelectedIndex;

    private bool DescendingSelected => DirectionComboBox.SelectedIndex == 1;

    private void TypeComboBox_SelectedIndexChanged(object? sender, EventArgs e)
    {
        LoadSample();
        ClearRun();
    }

    private void VariantComboBox_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (TypeComboBox.SelectedItem is null)
            return;

        if (ValuesTextBox.Text == loadedSample)
            LoadSample();
        ClearRun();
    }

    private void DirectionComboBox_SelectedIndexChanged(object? sender, EventArgs e) => ClearRun();

    private void ValuesTextBox_TextChanged(object? sender, EventArgs e)
    {
        inputChangedSinceRun = true;
        ErrorLabel.Visible = false;
    }

    private async void SortButton_Click(object? sender, EventArgs e)
    {
        ISortableType type = SelectedType;
        SortVariant variant = SelectedVariant;
        bool descending = DescendingSelected;
        string text = ValuesTextBox.Text;

        SetBusy(true);
        StatusLabel.Text = "Ordenando…";
        try
        {
            (SortRun? run, string error) = await Task.Run(() =>
            {
                SortRun? result = type.Run(variant, text, descending, out string runError);
                return (result, runError);
            });

            if (run is null)
            {
                ShowError(error);
                StatusLabel.Text = "Revisa los valores.";
                return;
            }
            ShowRun(run);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "No se pudo ordenar", MessageBoxButtons.OK, MessageBoxIcon.Error);
            StatusLabel.Text = "Ocurrió un error al ordenar.";
        }
        finally
        {
            SetBusy(false);
        }
    }

    private void GenerateButton_Click(object? sender, EventArgs e)
    {
        string[] values = SelectedType.Generate((int)CountNumeric.Value, FullRangeCheckBox.Checked);
        ValuesTextBox.Text = string.Join(", ", values);
        ClearRun();
        StatusLabel.Text = $"Se generaron {values.Length:N0} valores {SelectedType.Name}.";
    }

    private void ImportButton_Click(object? sender, EventArgs e)
    {
        using OpenFileDialog dialog = new()
        {
            Title = $"Importar valores de tipo {SelectedType.Name}",
            Filter = ImportFileFilter,
            InitialDirectory = Directory.Exists(SampleFolder) ? SampleFolder : ""
        };
        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;

        try
        {
            string[] entries = fileHandler.Load(dialog.FileName, SelectedType.FileKind);
            ValuesTextBox.Text = string.Join(", ", entries);
            ClearRun();
            StatusLabel.Text = $"Se cargaron {entries.Length:N0} valores de {Path.GetFileName(dialog.FileName)}.";
        }
        catch (Exception ex) when (ex is IOException or InvalidDataException or UnauthorizedAccessException)
        {
            MessageBox.Show(this, ex.Message, "No se pudo importar", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void SaveButton_Click(object? sender, EventArgs e)
    {
        bool saveSorted = currentRun is not null && !inputChangedSinceRun;
        string[]? entries;
        if (saveSorted)
        {
            entries = currentRun!.SortedEntries;
        }
        else
        {
            entries = SelectedType.Normalize(ValuesTextBox.Text, out string error);
            if (entries is null)
            {
                ShowError(error);
                return;
            }
        }

        using SaveFileDialog dialog = new()
        {
            Title = saveSorted ? "Guardar valores ordenados" : "Guardar valores",
            Filter = DataFileFilter,
            FileName = $"datos_{SelectedType.Name.ToLowerInvariant()}{(saveSorted ? "_ordenados" : "")}"
        };
        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;

        try
        {
            fileHandler.Save(dialog.FileName, entries, SelectedType.FileKind);
            StatusLabel.Text = $"Se guardaron {entries.Length:N0} valores{(saveSorted ? " ordenados" : "")} en {Path.GetFileName(dialog.FileName)}.";
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show(this, ex.Message, "No se pudo guardar", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ExportTraceButton_Click(object? sender, EventArgs e)
    {
        if (currentRun is null)
            return;

        string variantName = RadixSorter.Name(currentRun.Variant);
        using SaveFileDialog dialog = new()
        {
            Title = "Exportar traza",
            Filter = "Registro (*.log)|*.log|Texto (*.txt)|*.txt",
            FileName = $"traza_{currentRun.TypeName.ToLowerInvariant()}_{variantName.Replace(' ', '_').ToLowerInvariant()}_{currentRun.DirectionName.ToLowerInvariant()}_{DateTime.Now:yyyyMMdd_HHmmss}"
        };
        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;

        try
        {
            traceExporter.Export(dialog.FileName, currentRun, variantName, MetricsPresenter.Describe(currentRun.Metrics, currentRun.Variant, false));
            StatusLabel.Text = $"Traza exportada a {Path.GetFileName(dialog.FileName)}.";
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show(this, ex.Message, "No se pudo exportar", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void PreviousButton_Click(object? sender, EventArgs e) => ShowStep(currentStep - 1);

    private void NextButton_Click(object? sender, EventArgs e) => ShowStep(currentStep + 1);

    private void StepTrackBar_Scroll(object? sender, EventArgs e) => ShowStep(StepTrackBar.Value);

    private void LoadSample()
    {
        loadedSample = SelectedType.GetSample(SelectedVariant);
        ValuesTextBox.Text = loadedSample;
    }

    private void ShowRun(SortRun run)
    {
        currentRun = run;
        inputChangedSinceRun = false;
        ErrorLabel.Visible = false;

        ShowSteps(run);
        BarsView.ShowTrace(run.Bars, RadixSorter.Name(run.Variant));
        FillList(TraceListBox, run.TraceLines);
        TraceSummaryLabel.Text = $"{run.TraceLines.Count:N0} líneas registradas";
        ExportTraceButton.Enabled = true;
        FillList(ResultListBox, run.SortedValues);

        GridStyle.Fill(MetricsGrid, MetricsPresenter.Describe(run.Metrics, run.Variant, false).Select(row => new[] { row.Label, row.Value }));

        GridStyle.Fill(ComparisonGrid, BuildComparisonRows(run));

        StatusLabel.Text = $"{run.Metrics.ItemCount:N0} valores {run.TypeName} · {RadixSorter.Name(run.Variant)} · {run.DirectionName.ToLowerInvariant()} · ordenado en {MetricsPresenter.FormatTime(run.Metrics.Elapsed)}";
    }

    // Una fila por métrica: su nombre y luego el valor de LSD, MSD y MSD in-place.
    private static List<string[]> BuildComparisonRows(SortRun run)
    {
        SortVariant[] variants = Enum.GetValues<SortVariant>();
        IReadOnlyList<(string Label, string Value)>[] columns = new IReadOnlyList<(string Label, string Value)>[variants.Length];
        for (int v = 0; v < variants.Length; v++)
            columns[v] = MetricsPresenter.Describe(run.Comparison[variants[v]], variants[v], true);

        List<string[]> rows = [];
        for (int metric = 0; metric < columns[0].Count; metric++)
        {
            string[] row = new string[variants.Length + 1];
            row[0] = columns[0][metric].Label;
            for (int v = 0; v < variants.Length; v++)
                row[v + 1] = columns[v][metric].Value;
            rows.Add(row);
        }
        return rows;
    }

    private void ShowSteps(SortRun run)
    {
        bool hasSteps = run.Steps.Count > 0;
        StepsLayout.Visible = hasSteps;
        StepNoticeLabel.Visible = !hasSteps;
        if (!hasSteps)
        {
            StepNoticeLabel.Text = $"El paso a paso está disponible hasta con {SortCatalog.MaxStepItems} valores.\n" +
                $"Con {run.Metrics.ItemCount:N0} valores, revisa las pestañas Traza, Resultado y Comparación.";
            return;
        }

        StepTrackBar.Maximum = run.Steps.Count - 1;
        StepTrackBar.Enabled = true;
        ShowStep(0);
    }

    private void ShowStep(int index)
    {
        currentStep = index;
        SortRun run = currentRun!;
        SortStep step = run.Steps[index];

        DataStrip.SetCells(step.Values, IndexCaptions(step.Values.Length), step.ActiveIndex);

        OutputStrip.Visible = step.Output is not null;
        if (step.Output is not null)
            OutputStrip.SetCells(step.Output, IndexCaptions(step.Output.Length), step.WrittenIndex);

        CountsStrip.Visible = step.Counts is not null;
        if (step.Counts is not null)
            CountsStrip.SetCells(step.Counts.Select(count => count.ToString()).ToArray(), IndexCaptions(step.Counts.Length), -1);

        DescriptionLabel.Text = step.Description;
        StepCounterLabel.Text = $"Paso {index + 1} de {run.Steps.Count}";
        StepTrackBar.Value = index;
        PreviousButton.Enabled = index > 0;
        NextButton.Enabled = index < run.Steps.Count - 1;
    }

    private void ClearRun()
    {
        currentRun = null;
        StepsLayout.Visible = true;
        StepNoticeLabel.Visible = false;
        DataStrip.SetCells([], [], -1);
        OutputStrip.Visible = false;
        CountsStrip.Visible = false;
        DescriptionLabel.Text = "Elige el tipo, la variante y el orden, revisa los valores y pulsa Ordenar.";
        StepCounterLabel.Text = "";
        StepTrackBar.Value = 0;
        StepTrackBar.Maximum = 0;
        StepTrackBar.Enabled = false;
        PreviousButton.Enabled = false;
        NextButton.Enabled = false;

        BarsView.Clear();
        TraceListBox.Items.Clear();
        TraceSummaryLabel.Text = "Pulsa Ordenar para registrar la traza.";
        ExportTraceButton.Enabled = false;
        ResultListBox.Items.Clear();
        MetricsGrid.Rows.Clear();
        ComparisonGrid.Rows.Clear();
        ErrorLabel.Visible = false;
        StatusLabel.Text = "Listo.";
    }

    private void SetBusy(bool busy)
    {
        InputPanel.Enabled = !busy;
        DataPanel.Enabled = !busy;
        ValuesTextBox.ReadOnly = busy;
        UseWaitCursor = busy;
    }

    private void ShowError(string error)
    {
        ErrorLabel.Text = error;
        ErrorLabel.Visible = true;
    }

    private static void FillList(ListBox listBox, IEnumerable<string> lines)
    {
        listBox.BeginUpdate();
        listBox.Items.Clear();
        listBox.Items.AddRange(lines.Cast<object>().ToArray());
        listBox.EndUpdate();
    }

    private static string[] IndexCaptions(int count) =>
        Enumerable.Range(0, count).Select(i => i.ToString()).ToArray();
}
