namespace RadixSort
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            MainLayout = new TableLayoutPanel();
            InputPanel = new FlowLayoutPanel();
            TypeLabel = new Label();
            TypeComboBox = new ComboBox();
            VariantLabel = new Label();
            VariantComboBox = new ComboBox();
            DirectionLabel = new Label();
            DirectionComboBox = new ComboBox();
            SortButton = new Button();
            ValuesTextBox = new TextBox();
            DataPanel = new FlowLayoutPanel();
            CountLabel = new Label();
            CountNumeric = new NumericUpDown();
            GenerateButton = new Button();
            FullRangeCheckBox = new CheckBox();
            ImportButton = new Button();
            SaveButton = new Button();
            ErrorLabel = new Label();
            MainTabControl = new TabControl();
            StepsTab = new TabPage();
            StepsLayout = new TableLayoutPanel();
            VisualPanel = new Panel();
            CountsStrip = new CellStrip();
            OutputStrip = new CellStrip();
            DataStrip = new CellStrip();
            DescriptionLabel = new Label();
            NavigationPanel = new FlowLayoutPanel();
            PreviousButton = new Button();
            NextButton = new Button();
            StepTrackBar = new TrackBar();
            StepCounterLabel = new Label();
            StepNoticeLabel = new Label();
            BarsTab = new TabPage();
            BarsView = new BarsView();
            TraceTab = new TabPage();
            TraceLayout = new TableLayoutPanel();
            TraceHeaderPanel = new FlowLayoutPanel();
            TraceSummaryLabel = new Label();
            ExportTraceButton = new Button();
            TraceListBox = new ListBox();
            ResultTab = new TabPage();
            ResultLayout = new TableLayoutPanel();
            ResultListBox = new ListBox();
            MetricsGrid = new DataGridView();
            ComparisonTab = new TabPage();
            ComparisonLayout = new TableLayoutPanel();
            ComparisonNoteLabel = new Label();
            ComparisonGrid = new DataGridView();
            StatusBar = new StatusStrip();
            StatusLabel = new ToolStripStatusLabel();
            MainLayout.SuspendLayout();
            InputPanel.SuspendLayout();
            DataPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)CountNumeric).BeginInit();
            MainTabControl.SuspendLayout();
            StepsTab.SuspendLayout();
            StepsLayout.SuspendLayout();
            VisualPanel.SuspendLayout();
            NavigationPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)StepTrackBar).BeginInit();
            BarsTab.SuspendLayout();
            TraceTab.SuspendLayout();
            TraceLayout.SuspendLayout();
            TraceHeaderPanel.SuspendLayout();
            ResultTab.SuspendLayout();
            ResultLayout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)MetricsGrid).BeginInit();
            ComparisonTab.SuspendLayout();
            ComparisonLayout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)ComparisonGrid).BeginInit();
            StatusBar.SuspendLayout();
            SuspendLayout();
            //
            // MainLayout
            //
            MainLayout.ColumnCount = 1;
            MainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            MainLayout.Controls.Add(InputPanel, 0, 0);
            MainLayout.Controls.Add(ValuesTextBox, 0, 1);
            MainLayout.Controls.Add(DataPanel, 0, 2);
            MainLayout.Controls.Add(ErrorLabel, 0, 3);
            MainLayout.Controls.Add(MainTabControl, 0, 4);
            MainLayout.Dock = DockStyle.Fill;
            MainLayout.Name = "MainLayout";
            MainLayout.Padding = new Padding(24, 20, 24, 12);
            MainLayout.RowCount = 5;
            MainLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            MainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 76F));
            MainLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            MainLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            MainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            MainLayout.TabIndex = 0;
            //
            // InputPanel
            //
            InputPanel.AutoSize = true;
            InputPanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            InputPanel.Controls.Add(TypeLabel);
            InputPanel.Controls.Add(TypeComboBox);
            InputPanel.Controls.Add(VariantLabel);
            InputPanel.Controls.Add(VariantComboBox);
            InputPanel.Controls.Add(DirectionLabel);
            InputPanel.Controls.Add(DirectionComboBox);
            InputPanel.Controls.Add(SortButton);
            InputPanel.Margin = new Padding(0, 0, 0, 12);
            InputPanel.Name = "InputPanel";
            InputPanel.TabIndex = 0;
            InputPanel.WrapContents = false;
            //
            // TypeLabel
            //
            TypeLabel.AutoSize = true;
            TypeLabel.Margin = new Padding(0, 8, 8, 0);
            TypeLabel.Name = "TypeLabel";
            TypeLabel.TabIndex = 0;
            TypeLabel.Text = "Tipo";
            //
            // TypeComboBox
            //
            TypeComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            TypeComboBox.Margin = new Padding(0, 4, 32, 0);
            TypeComboBox.Name = "TypeComboBox";
            TypeComboBox.Size = new Size(140, 31);
            TypeComboBox.TabIndex = 1;
            TypeComboBox.SelectedIndexChanged += TypeComboBox_SelectedIndexChanged;
            //
            // VariantLabel
            //
            VariantLabel.AutoSize = true;
            VariantLabel.Margin = new Padding(0, 8, 8, 0);
            VariantLabel.Name = "VariantLabel";
            VariantLabel.TabIndex = 2;
            VariantLabel.Text = "Variante";
            //
            // VariantComboBox
            //
            VariantComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            VariantComboBox.Margin = new Padding(0, 4, 32, 0);
            VariantComboBox.Name = "VariantComboBox";
            VariantComboBox.Size = new Size(150, 31);
            VariantComboBox.TabIndex = 3;
            VariantComboBox.SelectedIndexChanged += VariantComboBox_SelectedIndexChanged;
            //
            // DirectionLabel
            //
            DirectionLabel.AutoSize = true;
            DirectionLabel.Margin = new Padding(0, 8, 8, 0);
            DirectionLabel.Name = "DirectionLabel";
            DirectionLabel.TabIndex = 4;
            DirectionLabel.Text = "Orden";
            //
            // DirectionComboBox
            //
            DirectionComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            DirectionComboBox.Items.AddRange(new object[] { "Ascendente", "Descendente" });
            DirectionComboBox.Margin = new Padding(0, 4, 32, 0);
            DirectionComboBox.Name = "DirectionComboBox";
            DirectionComboBox.Size = new Size(150, 31);
            DirectionComboBox.TabIndex = 5;
            DirectionComboBox.SelectedIndexChanged += DirectionComboBox_SelectedIndexChanged;
            //
            // SortButton
            //
            SortButton.AutoSize = true;
            SortButton.Margin = new Padding(0, 2, 0, 0);
            SortButton.Name = "SortButton";
            SortButton.Padding = new Padding(20, 2, 20, 2);
            SortButton.TabIndex = 6;
            SortButton.Text = "Ordenar";
            SortButton.UseVisualStyleBackColor = true;
            SortButton.Click += SortButton_Click;
            //
            // ValuesTextBox
            //
            ValuesTextBox.Dock = DockStyle.Fill;
            ValuesTextBox.Margin = new Padding(0, 0, 0, 12);
            ValuesTextBox.MaxLength = 0;
            ValuesTextBox.Multiline = true;
            ValuesTextBox.Name = "ValuesTextBox";
            ValuesTextBox.ScrollBars = ScrollBars.Vertical;
            ValuesTextBox.TabIndex = 1;
            ValuesTextBox.TextChanged += ValuesTextBox_TextChanged;
            //
            // DataPanel
            //
            DataPanel.AutoSize = true;
            DataPanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            DataPanel.Controls.Add(CountLabel);
            DataPanel.Controls.Add(CountNumeric);
            DataPanel.Controls.Add(GenerateButton);
            DataPanel.Controls.Add(FullRangeCheckBox);
            DataPanel.Controls.Add(ImportButton);
            DataPanel.Controls.Add(SaveButton);
            DataPanel.Margin = new Padding(0, 0, 0, 8);
            DataPanel.Name = "DataPanel";
            DataPanel.TabIndex = 2;
            DataPanel.WrapContents = false;
            //
            // CountLabel
            //
            CountLabel.AutoSize = true;
            CountLabel.Margin = new Padding(0, 8, 8, 0);
            CountLabel.Name = "CountLabel";
            CountLabel.TabIndex = 0;
            CountLabel.Text = "Cantidad";
            //
            // CountNumeric
            //
            CountNumeric.Margin = new Padding(0, 4, 12, 0);
            CountNumeric.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            CountNumeric.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            CountNumeric.Name = "CountNumeric";
            CountNumeric.Size = new Size(90, 30);
            CountNumeric.TabIndex = 1;
            CountNumeric.Value = new decimal(new int[] { 10, 0, 0, 0 });
            //
            // GenerateButton
            //
            GenerateButton.AutoSize = true;
            GenerateButton.Margin = new Padding(0, 2, 16, 0);
            GenerateButton.Name = "GenerateButton";
            GenerateButton.Padding = new Padding(12, 2, 12, 2);
            GenerateButton.TabIndex = 2;
            GenerateButton.Text = "Generar al azar";
            GenerateButton.UseVisualStyleBackColor = true;
            GenerateButton.Click += GenerateButton_Click;
            //
            // FullRangeCheckBox
            //
            FullRangeCheckBox.AutoSize = true;
            FullRangeCheckBox.Margin = new Padding(0, 7, 48, 0);
            FullRangeCheckBox.Name = "FullRangeCheckBox";
            FullRangeCheckBox.TabIndex = 3;
            FullRangeCheckBox.Text = "Rango completo del tipo";
            FullRangeCheckBox.UseVisualStyleBackColor = true;
            //
            // ImportButton
            //
            ImportButton.AutoSize = true;
            ImportButton.Margin = new Padding(0, 2, 12, 0);
            ImportButton.Name = "ImportButton";
            ImportButton.Padding = new Padding(12, 2, 12, 2);
            ImportButton.TabIndex = 4;
            ImportButton.Text = "Importar…";
            ImportButton.UseVisualStyleBackColor = true;
            ImportButton.Click += ImportButton_Click;
            //
            // SaveButton
            //
            SaveButton.AutoSize = true;
            SaveButton.Margin = new Padding(0, 2, 0, 0);
            SaveButton.Name = "SaveButton";
            SaveButton.Padding = new Padding(12, 2, 12, 2);
            SaveButton.TabIndex = 5;
            SaveButton.Text = "Guardar…";
            SaveButton.UseVisualStyleBackColor = true;
            SaveButton.Click += SaveButton_Click;
            //
            // ErrorLabel
            //
            ErrorLabel.AutoSize = true;
            ErrorLabel.ForeColor = Color.FromArgb(179, 38, 30);
            ErrorLabel.Margin = new Padding(0, 0, 0, 8);
            ErrorLabel.Name = "ErrorLabel";
            ErrorLabel.TabIndex = 3;
            ErrorLabel.Visible = false;
            //
            // MainTabControl
            //
            MainTabControl.Controls.Add(StepsTab);
            MainTabControl.Controls.Add(BarsTab);
            MainTabControl.Controls.Add(TraceTab);
            MainTabControl.Controls.Add(ResultTab);
            MainTabControl.Controls.Add(ComparisonTab);
            MainTabControl.Dock = DockStyle.Fill;
            MainTabControl.Margin = new Padding(0, 8, 0, 0);
            MainTabControl.Name = "MainTabControl";
            MainTabControl.Padding = new Point(16, 6);
            MainTabControl.SelectedIndex = 0;
            MainTabControl.TabIndex = 4;
            //
            // StepsTab
            //
            StepsTab.BackColor = Color.White;
            StepsTab.Controls.Add(StepsLayout);
            StepsTab.Controls.Add(StepNoticeLabel);
            StepsTab.Name = "StepsTab";
            StepsTab.Padding = new Padding(16);
            StepsTab.TabIndex = 0;
            StepsTab.Text = "Paso a paso";
            //
            // StepsLayout
            //
            StepsLayout.ColumnCount = 1;
            StepsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            StepsLayout.Controls.Add(VisualPanel, 0, 0);
            StepsLayout.Controls.Add(DescriptionLabel, 0, 1);
            StepsLayout.Controls.Add(NavigationPanel, 0, 2);
            StepsLayout.Dock = DockStyle.Fill;
            StepsLayout.Name = "StepsLayout";
            StepsLayout.RowCount = 3;
            StepsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            StepsLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            StepsLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            StepsLayout.TabIndex = 0;
            //
            // VisualPanel
            //
            VisualPanel.AutoScroll = true;
            VisualPanel.Controls.Add(CountsStrip);
            VisualPanel.Controls.Add(OutputStrip);
            VisualPanel.Controls.Add(DataStrip);
            VisualPanel.Dock = DockStyle.Fill;
            VisualPanel.Margin = new Padding(0, 0, 0, 16);
            VisualPanel.Name = "VisualPanel";
            VisualPanel.TabIndex = 0;
            //
            // CountsStrip
            //
            CountsStrip.Dock = DockStyle.Top;
            CountsStrip.Name = "CountsStrip";
            CountsStrip.Size = new Size(640, 110);
            CountsStrip.TabIndex = 2;
            CountsStrip.Text = "Contadores (dígito arriba)";
            //
            // OutputStrip
            //
            OutputStrip.Dock = DockStyle.Top;
            OutputStrip.Name = "OutputStrip";
            OutputStrip.Size = new Size(640, 110);
            OutputStrip.TabIndex = 1;
            OutputStrip.Text = "Salida";
            //
            // DataStrip
            //
            DataStrip.Dock = DockStyle.Top;
            DataStrip.Name = "DataStrip";
            DataStrip.Size = new Size(640, 110);
            DataStrip.TabIndex = 0;
            DataStrip.Text = "Arreglo";
            //
            // DescriptionLabel
            //
            DescriptionLabel.AutoSize = true;
            DescriptionLabel.Font = new Font("Segoe UI", 12F);
            DescriptionLabel.Margin = new Padding(0, 0, 0, 12);
            DescriptionLabel.Name = "DescriptionLabel";
            DescriptionLabel.TabIndex = 1;
            //
            // NavigationPanel
            //
            NavigationPanel.AutoSize = true;
            NavigationPanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            NavigationPanel.Controls.Add(PreviousButton);
            NavigationPanel.Controls.Add(NextButton);
            NavigationPanel.Controls.Add(StepTrackBar);
            NavigationPanel.Controls.Add(StepCounterLabel);
            NavigationPanel.Margin = new Padding(0);
            NavigationPanel.Name = "NavigationPanel";
            NavigationPanel.TabIndex = 2;
            NavigationPanel.WrapContents = false;
            //
            // PreviousButton
            //
            PreviousButton.AutoSize = true;
            PreviousButton.Margin = new Padding(0, 0, 12, 0);
            PreviousButton.Name = "PreviousButton";
            PreviousButton.Padding = new Padding(12, 2, 12, 2);
            PreviousButton.TabIndex = 0;
            PreviousButton.Text = "◀  Anterior";
            PreviousButton.UseVisualStyleBackColor = true;
            PreviousButton.Click += PreviousButton_Click;
            //
            // NextButton
            //
            NextButton.AutoSize = true;
            NextButton.Margin = new Padding(0, 0, 24, 0);
            NextButton.Name = "NextButton";
            NextButton.Padding = new Padding(12, 2, 12, 2);
            NextButton.TabIndex = 1;
            NextButton.Text = "Siguiente  ▶";
            NextButton.UseVisualStyleBackColor = true;
            NextButton.Click += NextButton_Click;
            //
            // StepTrackBar
            //
            StepTrackBar.AutoSize = false;
            StepTrackBar.Margin = new Padding(0, 4, 16, 0);
            StepTrackBar.Maximum = 0;
            StepTrackBar.Name = "StepTrackBar";
            StepTrackBar.Size = new Size(420, 32);
            StepTrackBar.TabIndex = 2;
            StepTrackBar.TickStyle = TickStyle.None;
            StepTrackBar.Scroll += StepTrackBar_Scroll;
            //
            // StepCounterLabel
            //
            StepCounterLabel.AutoSize = true;
            StepCounterLabel.ForeColor = Color.FromArgb(107, 114, 128);
            StepCounterLabel.Margin = new Padding(0, 8, 0, 0);
            StepCounterLabel.Name = "StepCounterLabel";
            StepCounterLabel.TabIndex = 3;
            //
            // StepNoticeLabel
            //
            StepNoticeLabel.Dock = DockStyle.Fill;
            StepNoticeLabel.Font = new Font("Segoe UI", 11F);
            StepNoticeLabel.ForeColor = Color.FromArgb(107, 114, 128);
            StepNoticeLabel.Name = "StepNoticeLabel";
            StepNoticeLabel.TabIndex = 1;
            StepNoticeLabel.TextAlign = ContentAlignment.MiddleCenter;
            StepNoticeLabel.Visible = false;
            //
            // BarsTab
            //
            BarsTab.BackColor = Color.White;
            BarsTab.Controls.Add(BarsView);
            BarsTab.Name = "BarsTab";
            BarsTab.Padding = new Padding(16);
            BarsTab.TabIndex = 1;
            BarsTab.Text = "Barras";
            //
            // BarsView
            //
            BarsView.Dock = DockStyle.Fill;
            BarsView.Name = "BarsView";
            BarsView.TabIndex = 0;
            //
            // TraceTab
            //
            TraceTab.BackColor = Color.White;
            TraceTab.Controls.Add(TraceLayout);
            TraceTab.Name = "TraceTab";
            TraceTab.Padding = new Padding(16);
            TraceTab.TabIndex = 2;
            TraceTab.Text = "Traza";
            //
            // TraceLayout
            //
            TraceLayout.ColumnCount = 1;
            TraceLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            TraceLayout.Controls.Add(TraceHeaderPanel, 0, 0);
            TraceLayout.Controls.Add(TraceListBox, 0, 1);
            TraceLayout.Dock = DockStyle.Fill;
            TraceLayout.Name = "TraceLayout";
            TraceLayout.RowCount = 2;
            TraceLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            TraceLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            TraceLayout.TabIndex = 0;
            //
            // TraceHeaderPanel
            //
            TraceHeaderPanel.AutoSize = true;
            TraceHeaderPanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            TraceHeaderPanel.Controls.Add(TraceSummaryLabel);
            TraceHeaderPanel.Controls.Add(ExportTraceButton);
            TraceHeaderPanel.Margin = new Padding(0, 0, 0, 12);
            TraceHeaderPanel.Name = "TraceHeaderPanel";
            TraceHeaderPanel.TabIndex = 0;
            TraceHeaderPanel.WrapContents = false;
            //
            // TraceSummaryLabel
            //
            TraceSummaryLabel.AutoSize = true;
            TraceSummaryLabel.ForeColor = Color.FromArgb(107, 114, 128);
            TraceSummaryLabel.Margin = new Padding(0, 8, 24, 0);
            TraceSummaryLabel.Name = "TraceSummaryLabel";
            TraceSummaryLabel.TabIndex = 0;
            //
            // ExportTraceButton
            //
            ExportTraceButton.AutoSize = true;
            ExportTraceButton.Margin = new Padding(0);
            ExportTraceButton.Name = "ExportTraceButton";
            ExportTraceButton.Padding = new Padding(12, 2, 12, 2);
            ExportTraceButton.TabIndex = 1;
            ExportTraceButton.Text = "Exportar traza…";
            ExportTraceButton.UseVisualStyleBackColor = true;
            ExportTraceButton.Click += ExportTraceButton_Click;
            //
            // TraceListBox
            //
            TraceListBox.BackColor = Color.FromArgb(247, 248, 250);
            TraceListBox.BorderStyle = BorderStyle.None;
            TraceListBox.Dock = DockStyle.Fill;
            TraceListBox.Font = new Font("Consolas", 10F);
            TraceListBox.HorizontalScrollbar = true;
            TraceListBox.IntegralHeight = false;
            TraceListBox.Margin = new Padding(0);
            TraceListBox.Name = "TraceListBox";
            TraceListBox.TabIndex = 1;
            //
            // ResultTab
            //
            ResultTab.BackColor = Color.White;
            ResultTab.Controls.Add(ResultLayout);
            ResultTab.Name = "ResultTab";
            ResultTab.Padding = new Padding(16);
            ResultTab.TabIndex = 3;
            ResultTab.Text = "Resultado";
            //
            // ResultLayout
            //
            ResultLayout.ColumnCount = 2;
            ResultLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            ResultLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65F));
            ResultLayout.Controls.Add(ResultListBox, 0, 0);
            ResultLayout.Controls.Add(MetricsGrid, 1, 0);
            ResultLayout.Dock = DockStyle.Fill;
            ResultLayout.Name = "ResultLayout";
            ResultLayout.RowCount = 1;
            ResultLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            ResultLayout.TabIndex = 0;
            //
            // ResultListBox
            //
            ResultListBox.BackColor = Color.FromArgb(247, 248, 250);
            ResultListBox.BorderStyle = BorderStyle.None;
            ResultListBox.Dock = DockStyle.Fill;
            ResultListBox.Font = new Font("Consolas", 10.5F);
            ResultListBox.HorizontalScrollbar = true;
            ResultListBox.IntegralHeight = false;
            ResultListBox.Margin = new Padding(0, 0, 32, 0);
            ResultListBox.Name = "ResultListBox";
            ResultListBox.TabIndex = 0;
            //
            // MetricsGrid
            //
            MetricsGrid.Dock = DockStyle.Fill;
            MetricsGrid.Margin = new Padding(0);
            MetricsGrid.Name = "MetricsGrid";
            MetricsGrid.TabIndex = 1;
            //
            // ComparisonTab
            //
            ComparisonTab.BackColor = Color.White;
            ComparisonTab.Controls.Add(ComparisonLayout);
            ComparisonTab.Name = "ComparisonTab";
            ComparisonTab.Padding = new Padding(16);
            ComparisonTab.TabIndex = 4;
            ComparisonTab.Text = "Comparación";
            //
            // ComparisonLayout
            //
            ComparisonLayout.ColumnCount = 1;
            ComparisonLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            ComparisonLayout.Controls.Add(ComparisonNoteLabel, 0, 0);
            ComparisonLayout.Controls.Add(ComparisonGrid, 0, 1);
            ComparisonLayout.Dock = DockStyle.Fill;
            ComparisonLayout.Name = "ComparisonLayout";
            ComparisonLayout.RowCount = 2;
            ComparisonLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            ComparisonLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            ComparisonLayout.TabIndex = 0;
            //
            // ComparisonNoteLabel
            //
            ComparisonNoteLabel.AutoSize = true;
            ComparisonNoteLabel.ForeColor = Color.FromArgb(107, 114, 128);
            ComparisonNoteLabel.Margin = new Padding(0, 0, 0, 12);
            ComparisonNoteLabel.Name = "ComparisonNoteLabel";
            ComparisonNoteLabel.TabIndex = 0;
            ComparisonNoteLabel.Text = "Las tres variantes ordenan los mismos datos. El tiempo es el mejor de 3 corridas sin registrar pasos.";
            //
            // ComparisonGrid
            //
            ComparisonGrid.Dock = DockStyle.Fill;
            ComparisonGrid.Margin = new Padding(0);
            ComparisonGrid.Name = "ComparisonGrid";
            ComparisonGrid.TabIndex = 1;
            //
            // StatusBar
            //
            StatusBar.BackColor = Color.FromArgb(247, 248, 250);
            StatusBar.Items.AddRange(new ToolStripItem[] { StatusLabel });
            StatusBar.Name = "StatusBar";
            StatusBar.Padding = new Padding(24, 0, 24, 0);
            StatusBar.SizingGrip = false;
            StatusBar.TabIndex = 1;
            //
            // StatusLabel
            //
            StatusLabel.ForeColor = Color.FromArgb(107, 114, 128);
            StatusLabel.Name = "StatusLabel";
            StatusLabel.Spring = true;
            StatusLabel.Text = "Listo.";
            StatusLabel.TextAlign = ContentAlignment.MiddleLeft;
            //
            // MainForm
            //
            AcceptButton = SortButton;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.White;
            ClientSize = new Size(1280, 820);
            Controls.Add(MainLayout);
            Controls.Add(StatusBar);
            Font = new Font("Segoe UI", 10F);
            MinimumSize = new Size(1120, 720);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Radix Sort — visualizador";
            MainLayout.ResumeLayout(false);
            MainLayout.PerformLayout();
            InputPanel.ResumeLayout(false);
            InputPanel.PerformLayout();
            DataPanel.ResumeLayout(false);
            DataPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)CountNumeric).EndInit();
            MainTabControl.ResumeLayout(false);
            StepsTab.ResumeLayout(false);
            StepsLayout.ResumeLayout(false);
            StepsLayout.PerformLayout();
            VisualPanel.ResumeLayout(false);
            NavigationPanel.ResumeLayout(false);
            NavigationPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)StepTrackBar).EndInit();
            BarsTab.ResumeLayout(false);
            TraceTab.ResumeLayout(false);
            TraceLayout.ResumeLayout(false);
            TraceLayout.PerformLayout();
            TraceHeaderPanel.ResumeLayout(false);
            TraceHeaderPanel.PerformLayout();
            ResultTab.ResumeLayout(false);
            ResultLayout.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)MetricsGrid).EndInit();
            ComparisonTab.ResumeLayout(false);
            ComparisonLayout.ResumeLayout(false);
            ComparisonLayout.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)ComparisonGrid).EndInit();
            StatusBar.ResumeLayout(false);
            StatusBar.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private TableLayoutPanel MainLayout;
        private FlowLayoutPanel InputPanel;
        private Label TypeLabel;
        private ComboBox TypeComboBox;
        private Label VariantLabel;
        private ComboBox VariantComboBox;
        private Label DirectionLabel;
        private ComboBox DirectionComboBox;
        private Button SortButton;
        private TextBox ValuesTextBox;
        private FlowLayoutPanel DataPanel;
        private Label CountLabel;
        private NumericUpDown CountNumeric;
        private Button GenerateButton;
        private CheckBox FullRangeCheckBox;
        private Button ImportButton;
        private Button SaveButton;
        private Label ErrorLabel;
        private TabControl MainTabControl;
        private TabPage StepsTab;
        private TableLayoutPanel StepsLayout;
        private Panel VisualPanel;
        private CellStrip CountsStrip;
        private CellStrip OutputStrip;
        private CellStrip DataStrip;
        private Label DescriptionLabel;
        private FlowLayoutPanel NavigationPanel;
        private Button PreviousButton;
        private Button NextButton;
        private TrackBar StepTrackBar;
        private Label StepCounterLabel;
        private Label StepNoticeLabel;
        private TabPage BarsTab;
        private BarsView BarsView;
        private TabPage TraceTab;
        private TableLayoutPanel TraceLayout;
        private FlowLayoutPanel TraceHeaderPanel;
        private Label TraceSummaryLabel;
        private Button ExportTraceButton;
        private ListBox TraceListBox;
        private TabPage ResultTab;
        private TableLayoutPanel ResultLayout;
        private ListBox ResultListBox;
        private DataGridView MetricsGrid;
        private TabPage ComparisonTab;
        private TableLayoutPanel ComparisonLayout;
        private Label ComparisonNoteLabel;
        private DataGridView ComparisonGrid;
        private StatusStrip StatusBar;
        private ToolStripStatusLabel StatusLabel;
    }
}
