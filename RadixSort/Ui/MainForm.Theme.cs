namespace RadixSort;

// Apariencia y accesibilidad de la ventana principal: colores de las diapositivas, jerarquía de texto,
// atajos de teclado (Alt + letra), nombres para lectores de pantalla y descripciones emergentes.
public partial class MainForm
{
    private static readonly ToolTip Tips = new() { InitialDelay = 400, ReshowDelay = 200 };

    private void ApplyTheme()
    {
        ApplyAccessibility();

        // Si Windows está en modo de alto contraste se respetan sus colores.
        if (SystemInformation.HighContrast)
            return;

        Font = new Font("Segoe UI", 10.5F);
        BackColor = Theme.Surface;
        ForeColor = Theme.Ink;
        MainLayout.BackColor = Theme.Surface;

        // Los dos paneles de entrada se ven como tarjetas.
        foreach (FlowLayoutPanel card in new[] { InputPanel, DataPanel })
        {
            card.BackColor = Theme.Soft;
            card.Padding = new Padding(14, 8, 14, 8);
        }

        foreach (Control control in Theme.AllControls(this))
        {
            switch (control)
            {
                case Button button:
                    Theme.StyleButton(button, button == SortButton || button == NextButton);
                    break;
                case Label label:
                    Theme.StyleLabel(label);
                    break;
                case CheckBox check:
                    check.ForeColor = Theme.Ink;
                    break;
            }
        }

        foreach (Label label in new[] { TypeLabel, VariantLabel, DirectionLabel, CountLabel })
            label.Font = new Font(label.Font, FontStyle.Bold);

        ValuesTextBox.Font = new Font("Consolas", 11F);
        ValuesTextBox.BackColor = Color.White;
        ValuesTextBox.ForeColor = Theme.Ink;
        foreach (ComboBox combo in new[] { TypeComboBox, VariantComboBox, DirectionComboBox })
        {
            combo.BackColor = Color.White;
            combo.ForeColor = Theme.Ink;
        }
        CountNumeric.BackColor = Color.White;
        CountNumeric.ForeColor = Theme.Ink;

        // El error es un aviso visible, no solo texto rojo.
        ErrorLabel.BackColor = Theme.ErrorFill;
        ErrorLabel.ForeColor = Theme.ErrorText;
        ErrorLabel.Font = new Font(ErrorLabel.Font, FontStyle.Bold);
        ErrorLabel.Padding = new Padding(12, 8, 12, 8);

        Theme.StyleTabs(MainTabControl);

        // Jerarquía del paso a paso: la explicación del paso es lo más grande; el contador, secundario.
        DescriptionLabel.Font = new Font("Segoe UI", 13F);
        DescriptionLabel.ForeColor = Theme.Ink;
        StepCounterLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        StepCounterLabel.ForeColor = Theme.Ink;
        StepNoticeLabel.ForeColor = Theme.Muted;

        TraceListBox.BackColor = Theme.Panel;
        TraceListBox.ForeColor = Theme.OnDarkSoft;
        TraceListBox.Font = new Font("Consolas", 10.5F);
        TraceListBox.BorderStyle = BorderStyle.None;

        StatusBar.BackColor = Theme.Panel;
        StatusLabel.ForeColor = Theme.OnDark;
        StatusLabel.Font = new Font("Segoe UI", 10.5F);
    }

    private void ApplyAccessibility()
    {
        // Atajos: Alt + la letra subrayada. Las etiquetas pasan el foco a la caja que les sigue.
        TypeLabel.Text = "&Tipo";
        VariantLabel.Text = "&Variante";
        DirectionLabel.Text = "Or&den";
        SortButton.Text = "&Ordenar";
        CountLabel.Text = "&Cantidad";
        GenerateButton.Text = "&Generar al azar";
        FullRangeCheckBox.Text = "&Rango completo del tipo";
        ImportButton.Text = "&Importar…";
        SaveButton.Text = "Gu&ardar…";
        PreviousButton.Text = "◀  A&nterior";
        NextButton.Text = "&Siguiente  ▶";
        ExportTraceButton.Text = "&Exportar traza…";

        ValuesTextBox.AccessibleName = "Valores a ordenar, separados por comas";
        StepTrackBar.AccessibleName = "Paso del algoritmo";
        ResultGrid.AccessibleName = "Valores originales y ordenados";
        MetricsGrid.AccessibleName = "Métricas de la corrida";
        ComparisonGrid.AccessibleName = "Comparación de LSD, MSD y MSD in-place";
        TraceListBox.AccessibleName = "Traza del algoritmo";

        Tips.SetToolTip(SortButton, "Ordena los valores con el tipo, la variante y el orden elegidos (Alt+O)");
        Tips.SetToolTip(GenerateButton, "Genera valores al azar del tipo elegido (Alt+G)");
        Tips.SetToolTip(ImportButton, "Carga valores desde un archivo .txt, .csv, .json o .xml (Alt+I)");
        Tips.SetToolTip(SaveButton, "Guarda los valores, o los ordenados si ya se ordenó (Alt+A)");
        Tips.SetToolTip(PreviousButton, "Paso anterior (Alt+N)");
        Tips.SetToolTip(NextButton, "Paso siguiente (Alt+S)");
        Tips.SetToolTip(FullRangeCheckBox, "Genera valores en todo el rango del tipo, incluidos los muy grandes");
        Tips.SetToolTip(ExportTraceButton, "Guarda la traza en un archivo .log (Alt+E)");
    }
}
