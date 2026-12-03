namespace RadixSort;

public class BarsView : UserControl
{
    private const string PlayText = "▶  Reproducir";
    private const string PauseText = "❚❚  Pausa";
    private const float MainShare = 65F;
    private const float AuxiliaryShare = 35F;

    // Cuadros que avanza la animación en cada tic de 16 ms, del nivel 1 (más lento) al 10.
    private static readonly int[] FramesPerTick = [1, 2, 4, 8, 16, 32, 64, 128, 256, 512];
    private static readonly Color MutedText = Theme.Muted;

    private readonly TableLayoutPanel layout = new();
    private readonly Label headerLabel = new();
    private readonly BarChart mainChart = new() { Title = "Arreglo" };
    private readonly BarChart auxiliaryChart = new() { Title = "Auxiliar (salida o buffer)" };
    private readonly FlowLayoutPanel controlsPanel = new();
    private readonly Button playButton = new();
    private readonly Button resetButton = new();
    private readonly Label speedLabel = new();
    private readonly TrackBar speedTrackBar = new();
    private readonly Label legendLabel = new();
    private readonly Label noticeLabel = new();
    private readonly System.Windows.Forms.Timer timer = new() { Interval = 16 };

    private BarPlayback? playback;
    private string variantName = "";

    public BarsView()
    {
        BuildLayout();
        timer.Tick += Timer_Tick;
        playButton.Click += PlayButton_Click;
        resetButton.Click += ResetButton_Click;
        Clear();
    }

    public void ShowTrace(BarTrace? trace, string variant)
    {
        Stop();
        variantName = variant;
        playback = trace is null ? null : new BarPlayback(trace);

        if (playback is null)
        {
            ShowNotice($"Las barras están disponibles hasta con {SortCatalog.MaxBarItems:N0} valores.\n" +
                       "Con más valores, revisa las pestañas Traza, Resultado y Comparación.");
            return;
        }

        layout.Visible = true;
        noticeLabel.Visible = false;
        auxiliaryChart.Visible = playback.HasAuxiliary;
        RowStyle auxiliaryRow = layout.RowStyles[2];
        if (playback.HasAuxiliary)
        {
            auxiliaryRow.SizeType = SizeType.Percent;
            auxiliaryRow.Height = AuxiliaryShare;
            legendLabel.Text = "Amarillo con borde: elemento leído o escrito · Oscuro: inicio de cada urna en el auxiliar";
        }
        else
        {
            auxiliaryRow.SizeType = SizeType.Absolute;
            auxiliaryRow.Height = 0;
            legendLabel.Text = "Amarillo con borde: elemento que se lee o se intercambia · Oscuro: inicio de cada urna";
        }
        Render();
    }

    public void Clear()
    {
        Stop();
        playback = null;
        ShowNotice("Pulsa Ordenar para ver las barras.");
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            timer.Dispose();
        base.Dispose(disposing);
    }

    private void PlayButton_Click(object? sender, EventArgs e)
    {
        if (playback is null)
            return;

        if (timer.Enabled)
        {
            Stop();
            return;
        }

        if (playback.Finished)
            playback.Reset();
        timer.Start();
        playButton.Text = PauseText;
    }

    private void ResetButton_Click(object? sender, EventArgs e)
    {
        Stop();
        playback?.Reset();
        Render();
    }

    private void Timer_Tick(object? sender, EventArgs e)
    {
        playback!.Advance(FramesPerTick[speedTrackBar.Value - 1]);
        Render();
        if (playback.Finished)
            Stop();
    }

    private void Stop()
    {
        timer.Stop();
        playButton.Text = PlayText;
    }

    private void Render()
    {
        if (playback is null)
            return;

        bool marksOnAuxiliary = playback.HasAuxiliary;
        mainChart.SetBars(playback.Main, playback.MaxHeight, playback.MainHighlight, marksOnAuxiliary ? [] : playback.Marks);
        auxiliaryChart.SetBars(playback.Auxiliary, playback.MaxHeight, playback.AuxiliaryHighlight, marksOnAuxiliary ? playback.Marks : []);
        headerLabel.Text = $"{variantName}  ·  0 comparaciones  ·  {playback.Accesses:N0} accesos al arreglo  ·  " +
                           $"paso {playback.Position:N0} de {playback.FrameCount:N0}";
    }

    private void ShowNotice(string text)
    {
        noticeLabel.Text = text;
        noticeLabel.Visible = true;
        layout.Visible = false;
    }

    private void BuildLayout()
    {
        headerLabel.AutoSize = true;
        headerLabel.ForeColor = MutedText;
        headerLabel.Margin = new Padding(0, 0, 0, 12);

        mainChart.Dock = DockStyle.Fill;
        mainChart.Margin = new Padding(0, 0, 0, 16);
        auxiliaryChart.Dock = DockStyle.Fill;
        auxiliaryChart.Margin = new Padding(0, 0, 0, 16);

        playButton.AutoSize = true;
        playButton.Margin = new Padding(0, 0, 12, 0);
        playButton.Padding = new Padding(12, 2, 12, 2);
        playButton.Text = PlayText;
        playButton.UseVisualStyleBackColor = true;

        resetButton.AutoSize = true;
        resetButton.Margin = new Padding(0, 0, 32, 0);
        resetButton.Padding = new Padding(12, 2, 12, 2);
        resetButton.Text = "↺  Reiniciar";
        resetButton.UseVisualStyleBackColor = true;

        speedLabel.AutoSize = true;
        speedLabel.ForeColor = MutedText;
        speedLabel.Margin = new Padding(0, 8, 8, 0);
        speedLabel.Text = "Velocidad";

        speedTrackBar.AutoSize = false;
        speedTrackBar.Margin = new Padding(0, 4, 32, 0);
        speedTrackBar.Minimum = 1;
        speedTrackBar.Maximum = FramesPerTick.Length;
        speedTrackBar.Value = 4;
        speedTrackBar.Size = new Size(200, 32);
        speedTrackBar.TickStyle = TickStyle.None;

        legendLabel.AutoSize = true;
        legendLabel.ForeColor = MutedText;
        legendLabel.Margin = new Padding(0, 8, 0, 0);

        controlsPanel.AutoSize = true;
        controlsPanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        controlsPanel.Margin = new Padding(0);
        controlsPanel.WrapContents = false;
        controlsPanel.Controls.AddRange([playButton, resetButton, speedLabel, speedTrackBar, legendLabel]);

        layout.ColumnCount = 1;
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layout.RowCount = 4;
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, MainShare));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, AuxiliaryShare));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.Controls.Add(headerLabel, 0, 0);
        layout.Controls.Add(mainChart, 0, 1);
        layout.Controls.Add(auxiliaryChart, 0, 2);
        layout.Controls.Add(controlsPanel, 0, 3);
        layout.Dock = DockStyle.Fill;

        noticeLabel.Dock = DockStyle.Fill;
        noticeLabel.Font = new Font("Segoe UI", 11F);
        noticeLabel.ForeColor = MutedText;
        noticeLabel.TextAlign = ContentAlignment.MiddleCenter;

        Controls.Add(layout);
        Controls.Add(noticeLabel);
    }
}
