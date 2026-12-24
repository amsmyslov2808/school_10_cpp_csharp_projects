namespace WindowsFormsAppNeFinancePlanner
{
    partial class FormMain
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle11 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle12 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea3 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend3 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series3 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea4 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend4 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series4 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.tabControl = new System.Windows.Forms.TabControl();
            this.tabPageIncome = new System.Windows.Forms.TabPage();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.buttonDeleteSelectedIncome = new System.Windows.Forms.Button();
            this.buttonIncomesAddNewIncome = new System.Windows.Forms.Button();
            this.dataGridViewIncomes = new System.Windows.Forms.DataGridView();
            this.ColumnId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label1 = new System.Windows.Forms.Label();
            this.buttonIncomesResetFilters = new System.Windows.Forms.Button();
            this.buttonIncomesShowResult = new System.Windows.Forms.Button();
            this.textBoxIncomesMoneyTo = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.textBoxIncomesMoneyFrom = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.comboBoxIncomesCategories = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.dateTimePickerIncomesFinishDate = new System.Windows.Forms.DateTimePicker();
            this.label4 = new System.Windows.Forms.Label();
            this.dateTimePickerIncomesStartDate = new System.Windows.Forms.DateTimePicker();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.tabPageOutcome = new System.Windows.Forms.TabPage();
            this.splitContainer2 = new System.Windows.Forms.SplitContainer();
            this.buttonDeleteSelectedOutcome = new System.Windows.Forms.Button();
            this.buttonOutcomesAddNewOutcome = new System.Windows.Forms.Button();
            this.dataGridViewOutcomes = new System.Windows.Forms.DataGridView();
            this.ColumnOutcomeId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column8 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column9 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label8 = new System.Windows.Forms.Label();
            this.buttonOutcomesResetFilters = new System.Windows.Forms.Button();
            this.buttonOutcomesShowResult = new System.Windows.Forms.Button();
            this.textBoxOutcomesMoneyTo = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.textBoxOutcomesMoneyFrom = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.comboBoxOutcomesCategories = new System.Windows.Forms.ComboBox();
            this.label12 = new System.Windows.Forms.Label();
            this.dateTimePickerOutcomesFinishDate = new System.Windows.Forms.DateTimePicker();
            this.label11 = new System.Windows.Forms.Label();
            this.dateTimePickerOutcomesStartDate = new System.Windows.Forms.DateTimePicker();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.tabPageBalance = new System.Windows.Forms.TabPage();
            this.label20 = new System.Windows.Forms.Label();
            this.buttonBalanceResetDates = new System.Windows.Forms.Button();
            this.chartBalanceOutcomes = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.chartBalanceIncomes = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.label19 = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.textBoxBalanceResult = new System.Windows.Forms.TextBox();
            this.textBoxBalanceTotalOutcomes = new System.Windows.Forms.TextBox();
            this.textBoxBalanceTotalIncomes = new System.Windows.Forms.TextBox();
            this.buttonBalanceShowResult = new System.Windows.Forms.Button();
            this.dateTimePickerBalanceFinishDate = new System.Windows.Forms.DateTimePicker();
            this.dateTimePickerBalanceStartDate = new System.Windows.Forms.DateTimePicker();
            this.label15 = new System.Windows.Forms.Label();
            this.saveFileDialogBalanceStatistic = new System.Windows.Forms.SaveFileDialog();
            this.buttonExportBalanceStatistic = new System.Windows.Forms.Button();
            this.tabControl.SuspendLayout();
            this.tabPageIncome.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewIncomes)).BeginInit();
            this.tabPageOutcome.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).BeginInit();
            this.splitContainer2.Panel1.SuspendLayout();
            this.splitContainer2.Panel2.SuspendLayout();
            this.splitContainer2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewOutcomes)).BeginInit();
            this.tabPageBalance.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartBalanceOutcomes)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartBalanceIncomes)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl
            // 
            this.tabControl.Controls.Add(this.tabPageIncome);
            this.tabControl.Controls.Add(this.tabPageOutcome);
            this.tabControl.Controls.Add(this.tabPageBalance);
            this.tabControl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.tabControl.Location = new System.Drawing.Point(0, 0);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(1604, 829);
            this.tabControl.TabIndex = 0;
            // 
            // tabPageIncome
            // 
            this.tabPageIncome.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.tabPageIncome.Controls.Add(this.splitContainer1);
            this.tabPageIncome.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.tabPageIncome.Location = new System.Drawing.Point(8, 50);
            this.tabPageIncome.Name = "tabPageIncome";
            this.tabPageIncome.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageIncome.Size = new System.Drawing.Size(1588, 771);
            this.tabPageIncome.TabIndex = 0;
            this.tabPageIncome.Text = "Доходы";
            this.tabPageIncome.UseVisualStyleBackColor = true;
            // 
            // splitContainer1
            // 
            this.splitContainer1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.FixedPanel = System.Windows.Forms.FixedPanel.Panel2;
            this.splitContainer1.Location = new System.Drawing.Point(3, 3);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.splitContainer1.Panel1.Controls.Add(this.buttonDeleteSelectedIncome);
            this.splitContainer1.Panel1.Controls.Add(this.buttonIncomesAddNewIncome);
            this.splitContainer1.Panel1.Controls.Add(this.dataGridViewIncomes);
            this.splitContainer1.Panel1.Controls.Add(this.label1);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(42)))), ((int)(((byte)(42)))));
            this.splitContainer1.Panel2.Controls.Add(this.buttonIncomesResetFilters);
            this.splitContainer1.Panel2.Controls.Add(this.buttonIncomesShowResult);
            this.splitContainer1.Panel2.Controls.Add(this.textBoxIncomesMoneyTo);
            this.splitContainer1.Panel2.Controls.Add(this.label7);
            this.splitContainer1.Panel2.Controls.Add(this.textBoxIncomesMoneyFrom);
            this.splitContainer1.Panel2.Controls.Add(this.label6);
            this.splitContainer1.Panel2.Controls.Add(this.comboBoxIncomesCategories);
            this.splitContainer1.Panel2.Controls.Add(this.label5);
            this.splitContainer1.Panel2.Controls.Add(this.dateTimePickerIncomesFinishDate);
            this.splitContainer1.Panel2.Controls.Add(this.label4);
            this.splitContainer1.Panel2.Controls.Add(this.dateTimePickerIncomesStartDate);
            this.splitContainer1.Panel2.Controls.Add(this.label3);
            this.splitContainer1.Panel2.Controls.Add(this.label2);
            this.splitContainer1.Size = new System.Drawing.Size(1582, 765);
            this.splitContainer1.SplitterDistance = 1103;
            this.splitContainer1.TabIndex = 0;
            // 
            // buttonDeleteSelectedIncome
            // 
            this.buttonDeleteSelectedIncome.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.buttonDeleteSelectedIncome.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(140)))), ((int)(((byte)(40)))));
            this.buttonDeleteSelectedIncome.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonDeleteSelectedIncome.FlatAppearance.BorderSize = 0;
            this.buttonDeleteSelectedIncome.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(116)))), ((int)(((byte)(18)))));
            this.buttonDeleteSelectedIncome.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(161)))), ((int)(((byte)(58)))));
            this.buttonDeleteSelectedIncome.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonDeleteSelectedIncome.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.buttonDeleteSelectedIncome.Location = new System.Drawing.Point(764, 631);
            this.buttonDeleteSelectedIncome.Margin = new System.Windows.Forms.Padding(2);
            this.buttonDeleteSelectedIncome.Name = "buttonDeleteSelectedIncome";
            this.buttonDeleteSelectedIncome.Size = new System.Drawing.Size(330, 61);
            this.buttonDeleteSelectedIncome.TabIndex = 3;
            this.buttonDeleteSelectedIncome.Text = "Удалить выбранный доход";
            this.buttonDeleteSelectedIncome.UseVisualStyleBackColor = false;
            this.buttonDeleteSelectedIncome.Click += new System.EventHandler(this.buttonDeleteSelectedIncome_Click);
            // 
            // buttonIncomesAddNewIncome
            // 
            this.buttonIncomesAddNewIncome.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.buttonIncomesAddNewIncome.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(140)))), ((int)(((byte)(40)))));
            this.buttonIncomesAddNewIncome.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonIncomesAddNewIncome.FlatAppearance.BorderSize = 0;
            this.buttonIncomesAddNewIncome.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(116)))), ((int)(((byte)(18)))));
            this.buttonIncomesAddNewIncome.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(161)))), ((int)(((byte)(58)))));
            this.buttonIncomesAddNewIncome.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonIncomesAddNewIncome.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.buttonIncomesAddNewIncome.Location = new System.Drawing.Point(764, 533);
            this.buttonIncomesAddNewIncome.Name = "buttonIncomesAddNewIncome";
            this.buttonIncomesAddNewIncome.Size = new System.Drawing.Size(330, 61);
            this.buttonIncomesAddNewIncome.TabIndex = 2;
            this.buttonIncomesAddNewIncome.Text = "Добавить новый доход";
            this.buttonIncomesAddNewIncome.UseVisualStyleBackColor = false;
            this.buttonIncomesAddNewIncome.Click += new System.EventHandler(this.buttonIncomesAddNewIncome_Click);
            // 
            // dataGridViewIncomes
            // 
            this.dataGridViewIncomes.AllowUserToAddRows = false;
            this.dataGridViewIncomes.AllowUserToDeleteRows = false;
            this.dataGridViewIncomes.AllowUserToResizeRows = false;
            dataGridViewCellStyle7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(44)))), ((int)(((byte)(46)))));
            dataGridViewCellStyle7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            dataGridViewCellStyle7.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(58)))), ((int)(((byte)(58)))));
            dataGridViewCellStyle7.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.dataGridViewIncomes.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle7;
            this.dataGridViewIncomes.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridViewIncomes.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewIncomes.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(37)))), ((int)(((byte)(38)))));
            this.dataGridViewIncomes.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridViewIncomes.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(47)))), ((int)(((byte)(47)))));
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(140)))), ((int)(((byte)(40)))));
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(47)))), ((int)(((byte)(47)))));
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(140)))), ((int)(((byte)(40)))));
            dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridViewIncomes.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle8;
            this.dataGridViewIncomes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewIncomes.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ColumnId,
            this.Column2,
            this.Column3,
            this.Column4,
            this.Column5});
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(37)))), ((int)(((byte)(38)))));
            dataGridViewCellStyle9.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            dataGridViewCellStyle9.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(58)))), ((int)(((byte)(58)))));
            dataGridViewCellStyle9.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridViewIncomes.DefaultCellStyle = dataGridViewCellStyle9;
            this.dataGridViewIncomes.EnableHeadersVisualStyles = false;
            this.dataGridViewIncomes.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(58)))), ((int)(((byte)(58)))));
            this.dataGridViewIncomes.Location = new System.Drawing.Point(13, 60);
            this.dataGridViewIncomes.MultiSelect = false;
            this.dataGridViewIncomes.Name = "dataGridViewIncomes";
            this.dataGridViewIncomes.ReadOnly = true;
            this.dataGridViewIncomes.RowHeadersVisible = false;
            this.dataGridViewIncomes.RowHeadersWidth = 82;
            this.dataGridViewIncomes.RowTemplate.Height = 32;
            this.dataGridViewIncomes.Size = new System.Drawing.Size(1081, 431);
            this.dataGridViewIncomes.TabIndex = 1;
            // 
            // ColumnId
            // 
            this.ColumnId.HeaderText = "ID";
            this.ColumnId.MinimumWidth = 10;
            this.ColumnId.Name = "ColumnId";
            this.ColumnId.ReadOnly = true;
            // 
            // Column2
            // 
            this.Column2.HeaderText = "Дата и Время";
            this.Column2.MinimumWidth = 10;
            this.Column2.Name = "Column2";
            this.Column2.ReadOnly = true;
            // 
            // Column3
            // 
            this.Column3.HeaderText = "Категория дохода";
            this.Column3.MinimumWidth = 10;
            this.Column3.Name = "Column3";
            this.Column3.ReadOnly = true;
            // 
            // Column4
            // 
            this.Column4.HeaderText = "Комментарий";
            this.Column4.MinimumWidth = 10;
            this.Column4.Name = "Column4";
            this.Column4.ReadOnly = true;
            // 
            // Column5
            // 
            this.Column5.HeaderText = "Сумма";
            this.Column5.MinimumWidth = 10;
            this.Column5.Name = "Column5";
            this.Column5.ReadOnly = true;
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Segoe UI Semibold", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.label1.Location = new System.Drawing.Point(3, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(470, 57);
            this.label1.TabIndex = 0;
            this.label1.Text = "Таблица доходов";
            // 
            // buttonIncomesResetFilters
            // 
            this.buttonIncomesResetFilters.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.buttonIncomesResetFilters.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(140)))), ((int)(((byte)(40)))));
            this.buttonIncomesResetFilters.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonIncomesResetFilters.FlatAppearance.BorderSize = 0;
            this.buttonIncomesResetFilters.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(116)))), ((int)(((byte)(18)))));
            this.buttonIncomesResetFilters.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(161)))), ((int)(((byte)(58)))));
            this.buttonIncomesResetFilters.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonIncomesResetFilters.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.buttonIncomesResetFilters.Location = new System.Drawing.Point(14, 610);
            this.buttonIncomesResetFilters.Name = "buttonIncomesResetFilters";
            this.buttonIncomesResetFilters.Size = new System.Drawing.Size(330, 61);
            this.buttonIncomesResetFilters.TabIndex = 12;
            this.buttonIncomesResetFilters.Text = "Сбросить фильтры";
            this.buttonIncomesResetFilters.UseVisualStyleBackColor = false;
            this.buttonIncomesResetFilters.Click += new System.EventHandler(this.buttonIncomesResetFilters_Click);
            // 
            // buttonIncomesShowResult
            // 
            this.buttonIncomesShowResult.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.buttonIncomesShowResult.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(140)))), ((int)(((byte)(40)))));
            this.buttonIncomesShowResult.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonIncomesShowResult.FlatAppearance.BorderSize = 0;
            this.buttonIncomesShowResult.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(116)))), ((int)(((byte)(18)))));
            this.buttonIncomesShowResult.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(161)))), ((int)(((byte)(58)))));
            this.buttonIncomesShowResult.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonIncomesShowResult.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.buttonIncomesShowResult.Location = new System.Drawing.Point(13, 533);
            this.buttonIncomesShowResult.Name = "buttonIncomesShowResult";
            this.buttonIncomesShowResult.Size = new System.Drawing.Size(330, 61);
            this.buttonIncomesShowResult.TabIndex = 3;
            this.buttonIncomesShowResult.Text = "Показать";
            this.buttonIncomesShowResult.UseVisualStyleBackColor = false;
            this.buttonIncomesShowResult.Click += new System.EventHandler(this.buttonIncomesShowResult_Click);
            // 
            // textBoxIncomesMoneyTo
            // 
            this.textBoxIncomesMoneyTo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.textBoxIncomesMoneyTo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBoxIncomesMoneyTo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.textBoxIncomesMoneyTo.Location = new System.Drawing.Point(13, 471);
            this.textBoxIncomesMoneyTo.Name = "textBoxIncomesMoneyTo";
            this.textBoxIncomesMoneyTo.Size = new System.Drawing.Size(324, 42);
            this.textBoxIncomesMoneyTo.TabIndex = 11;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.BackColor = System.Drawing.Color.Transparent;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.label7.Location = new System.Drawing.Point(12, 437);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(137, 37);
            this.label7.TabIndex = 10;
            this.label7.Text = "Сумма до";
            // 
            // textBoxIncomesMoneyFrom
            // 
            this.textBoxIncomesMoneyFrom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.textBoxIncomesMoneyFrom.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBoxIncomesMoneyFrom.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.textBoxIncomesMoneyFrom.Location = new System.Drawing.Point(8, 379);
            this.textBoxIncomesMoneyFrom.Name = "textBoxIncomesMoneyFrom";
            this.textBoxIncomesMoneyFrom.Size = new System.Drawing.Size(324, 42);
            this.textBoxIncomesMoneyFrom.TabIndex = 9;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.Transparent;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.label6.Location = new System.Drawing.Point(7, 345);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(133, 37);
            this.label6.TabIndex = 8;
            this.label6.Text = "Сумма от";
            // 
            // comboBoxIncomesCategories
            // 
            this.comboBoxIncomesCategories.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.comboBoxIncomesCategories.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxIncomesCategories.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.comboBoxIncomesCategories.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.comboBoxIncomesCategories.FormattingEnabled = true;
            this.comboBoxIncomesCategories.Items.AddRange(new object[] {
            "все",
            "1",
            "2",
            "3"});
            this.comboBoxIncomesCategories.Location = new System.Drawing.Point(8, 281);
            this.comboBoxIncomesCategories.Name = "comboBoxIncomesCategories";
            this.comboBoxIncomesCategories.Size = new System.Drawing.Size(324, 44);
            this.comboBoxIncomesCategories.TabIndex = 7;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.label5.Location = new System.Drawing.Point(7, 247);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(144, 37);
            this.label5.TabIndex = 6;
            this.label5.Text = "Категория";
            // 
            // dateTimePickerIncomesFinishDate
            // 
            this.dateTimePickerIncomesFinishDate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.dateTimePickerIncomesFinishDate.CustomFormat = "dd.MM.yyyy HH:mm:ss";
            this.dateTimePickerIncomesFinishDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.dateTimePickerIncomesFinishDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateTimePickerIncomesFinishDate.Location = new System.Drawing.Point(8, 181);
            this.dateTimePickerIncomesFinishDate.Name = "dateTimePickerIncomesFinishDate";
            this.dateTimePickerIncomesFinishDate.Size = new System.Drawing.Size(324, 42);
            this.dateTimePickerIncomesFinishDate.TabIndex = 5;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.label4.Location = new System.Drawing.Point(2, 147);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(209, 37);
            this.label4.TabIndex = 4;
            this.label4.Text = "Конец периода";
            // 
            // dateTimePickerIncomesStartDate
            // 
            this.dateTimePickerIncomesStartDate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.dateTimePickerIncomesStartDate.CustomFormat = "dd.MM.yyyy HH:mm:ss";
            this.dateTimePickerIncomesStartDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.dateTimePickerIncomesStartDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateTimePickerIncomesStartDate.Location = new System.Drawing.Point(8, 94);
            this.dateTimePickerIncomesStartDate.Name = "dateTimePickerIncomesStartDate";
            this.dateTimePickerIncomesStartDate.Size = new System.Drawing.Size(324, 42);
            this.dateTimePickerIncomesStartDate.TabIndex = 3;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.label3.Location = new System.Drawing.Point(2, 60);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(223, 37);
            this.label3.TabIndex = 2;
            this.label3.Text = "Начало периода";
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Segoe UI Semibold", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(140)))), ((int)(((byte)(40)))));
            this.label2.Location = new System.Drawing.Point(3, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(329, 57);
            this.label2.TabIndex = 1;
            this.label2.Text = "Фильтры";
            // 
            // tabPageOutcome
            // 
            this.tabPageOutcome.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.tabPageOutcome.Controls.Add(this.splitContainer2);
            this.tabPageOutcome.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.tabPageOutcome.Location = new System.Drawing.Point(8, 50);
            this.tabPageOutcome.Name = "tabPageOutcome";
            this.tabPageOutcome.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageOutcome.Size = new System.Drawing.Size(1588, 771);
            this.tabPageOutcome.TabIndex = 1;
            this.tabPageOutcome.Text = "Расходы";
            this.tabPageOutcome.UseVisualStyleBackColor = true;
            // 
            // splitContainer2
            // 
            this.splitContainer2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.splitContainer2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer2.FixedPanel = System.Windows.Forms.FixedPanel.Panel2;
            this.splitContainer2.Location = new System.Drawing.Point(3, 3);
            this.splitContainer2.Name = "splitContainer2";
            // 
            // splitContainer2.Panel1
            // 
            this.splitContainer2.Panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.splitContainer2.Panel1.Controls.Add(this.buttonDeleteSelectedOutcome);
            this.splitContainer2.Panel1.Controls.Add(this.buttonOutcomesAddNewOutcome);
            this.splitContainer2.Panel1.Controls.Add(this.dataGridViewOutcomes);
            this.splitContainer2.Panel1.Controls.Add(this.label8);
            // 
            // splitContainer2.Panel2
            // 
            this.splitContainer2.Panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(42)))), ((int)(((byte)(42)))));
            this.splitContainer2.Panel2.Controls.Add(this.buttonOutcomesResetFilters);
            this.splitContainer2.Panel2.Controls.Add(this.buttonOutcomesShowResult);
            this.splitContainer2.Panel2.Controls.Add(this.textBoxOutcomesMoneyTo);
            this.splitContainer2.Panel2.Controls.Add(this.label14);
            this.splitContainer2.Panel2.Controls.Add(this.textBoxOutcomesMoneyFrom);
            this.splitContainer2.Panel2.Controls.Add(this.label13);
            this.splitContainer2.Panel2.Controls.Add(this.comboBoxOutcomesCategories);
            this.splitContainer2.Panel2.Controls.Add(this.label12);
            this.splitContainer2.Panel2.Controls.Add(this.dateTimePickerOutcomesFinishDate);
            this.splitContainer2.Panel2.Controls.Add(this.label11);
            this.splitContainer2.Panel2.Controls.Add(this.dateTimePickerOutcomesStartDate);
            this.splitContainer2.Panel2.Controls.Add(this.label10);
            this.splitContainer2.Panel2.Controls.Add(this.label9);
            this.splitContainer2.Size = new System.Drawing.Size(1582, 765);
            this.splitContainer2.SplitterDistance = 1103;
            this.splitContainer2.TabIndex = 0;
            // 
            // buttonDeleteSelectedOutcome
            // 
            this.buttonDeleteSelectedOutcome.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.buttonDeleteSelectedOutcome.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(140)))), ((int)(((byte)(40)))));
            this.buttonDeleteSelectedOutcome.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonDeleteSelectedOutcome.FlatAppearance.BorderSize = 0;
            this.buttonDeleteSelectedOutcome.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(116)))), ((int)(((byte)(18)))));
            this.buttonDeleteSelectedOutcome.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(161)))), ((int)(((byte)(58)))));
            this.buttonDeleteSelectedOutcome.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonDeleteSelectedOutcome.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.buttonDeleteSelectedOutcome.Location = new System.Drawing.Point(764, 631);
            this.buttonDeleteSelectedOutcome.Margin = new System.Windows.Forms.Padding(2);
            this.buttonDeleteSelectedOutcome.Name = "buttonDeleteSelectedOutcome";
            this.buttonDeleteSelectedOutcome.Size = new System.Drawing.Size(330, 61);
            this.buttonDeleteSelectedOutcome.TabIndex = 3;
            this.buttonDeleteSelectedOutcome.Text = "Удалить выбранный расход";
            this.buttonDeleteSelectedOutcome.UseVisualStyleBackColor = false;
            this.buttonDeleteSelectedOutcome.Click += new System.EventHandler(this.buttonDeleteSelectedOutcome_Click);
            // 
            // buttonOutcomesAddNewOutcome
            // 
            this.buttonOutcomesAddNewOutcome.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.buttonOutcomesAddNewOutcome.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(140)))), ((int)(((byte)(40)))));
            this.buttonOutcomesAddNewOutcome.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonOutcomesAddNewOutcome.FlatAppearance.BorderSize = 0;
            this.buttonOutcomesAddNewOutcome.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(116)))), ((int)(((byte)(18)))));
            this.buttonOutcomesAddNewOutcome.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(161)))), ((int)(((byte)(58)))));
            this.buttonOutcomesAddNewOutcome.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonOutcomesAddNewOutcome.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.buttonOutcomesAddNewOutcome.Location = new System.Drawing.Point(764, 533);
            this.buttonOutcomesAddNewOutcome.Name = "buttonOutcomesAddNewOutcome";
            this.buttonOutcomesAddNewOutcome.Size = new System.Drawing.Size(330, 61);
            this.buttonOutcomesAddNewOutcome.TabIndex = 2;
            this.buttonOutcomesAddNewOutcome.Text = "Добавить новый расход";
            this.buttonOutcomesAddNewOutcome.UseVisualStyleBackColor = false;
            this.buttonOutcomesAddNewOutcome.Click += new System.EventHandler(this.buttonOutcomesAddNewOutcome_Click);
            // 
            // dataGridViewOutcomes
            // 
            this.dataGridViewOutcomes.AllowUserToAddRows = false;
            this.dataGridViewOutcomes.AllowUserToDeleteRows = false;
            this.dataGridViewOutcomes.AllowUserToResizeRows = false;
            dataGridViewCellStyle10.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(44)))), ((int)(((byte)(46)))));
            dataGridViewCellStyle10.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            dataGridViewCellStyle10.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(58)))), ((int)(((byte)(58)))));
            dataGridViewCellStyle10.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.dataGridViewOutcomes.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle10;
            this.dataGridViewOutcomes.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridViewOutcomes.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewOutcomes.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(37)))), ((int)(((byte)(38)))));
            this.dataGridViewOutcomes.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridViewOutcomes.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle11.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(47)))), ((int)(((byte)(47)))));
            dataGridViewCellStyle11.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle11.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(140)))), ((int)(((byte)(40)))));
            dataGridViewCellStyle11.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(47)))), ((int)(((byte)(47)))));
            dataGridViewCellStyle11.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(140)))), ((int)(((byte)(40)))));
            dataGridViewCellStyle11.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridViewOutcomes.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle11;
            this.dataGridViewOutcomes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewOutcomes.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ColumnOutcomeId,
            this.Column6,
            this.Column7,
            this.Column8,
            this.Column9});
            dataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle12.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(37)))), ((int)(((byte)(38)))));
            dataGridViewCellStyle12.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle12.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            dataGridViewCellStyle12.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(58)))), ((int)(((byte)(58)))));
            dataGridViewCellStyle12.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle12.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridViewOutcomes.DefaultCellStyle = dataGridViewCellStyle12;
            this.dataGridViewOutcomes.EnableHeadersVisualStyles = false;
            this.dataGridViewOutcomes.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(58)))), ((int)(((byte)(58)))));
            this.dataGridViewOutcomes.Location = new System.Drawing.Point(13, 60);
            this.dataGridViewOutcomes.MultiSelect = false;
            this.dataGridViewOutcomes.Name = "dataGridViewOutcomes";
            this.dataGridViewOutcomes.ReadOnly = true;
            this.dataGridViewOutcomes.RowHeadersVisible = false;
            this.dataGridViewOutcomes.RowHeadersWidth = 82;
            this.dataGridViewOutcomes.RowTemplate.Height = 32;
            this.dataGridViewOutcomes.Size = new System.Drawing.Size(1081, 431);
            this.dataGridViewOutcomes.TabIndex = 1;
            // 
            // ColumnOutcomeId
            // 
            this.ColumnOutcomeId.HeaderText = "ID";
            this.ColumnOutcomeId.MinimumWidth = 10;
            this.ColumnOutcomeId.Name = "ColumnOutcomeId";
            this.ColumnOutcomeId.ReadOnly = true;
            // 
            // Column6
            // 
            this.Column6.HeaderText = "Дата и Время";
            this.Column6.MinimumWidth = 10;
            this.Column6.Name = "Column6";
            this.Column6.ReadOnly = true;
            // 
            // Column7
            // 
            this.Column7.HeaderText = "Категория расхода";
            this.Column7.MinimumWidth = 10;
            this.Column7.Name = "Column7";
            this.Column7.ReadOnly = true;
            // 
            // Column8
            // 
            this.Column8.HeaderText = "Комментарий";
            this.Column8.MinimumWidth = 10;
            this.Column8.Name = "Column8";
            this.Column8.ReadOnly = true;
            // 
            // Column9
            // 
            this.Column9.HeaderText = "Сумма";
            this.Column9.MinimumWidth = 10;
            this.Column9.Name = "Column9";
            this.Column9.ReadOnly = true;
            // 
            // label8
            // 
            this.label8.BackColor = System.Drawing.Color.Transparent;
            this.label8.Font = new System.Drawing.Font("Segoe UI Semibold", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.label8.Location = new System.Drawing.Point(3, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(470, 57);
            this.label8.TabIndex = 0;
            this.label8.Text = "Таблица расходов";
            // 
            // buttonOutcomesResetFilters
            // 
            this.buttonOutcomesResetFilters.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.buttonOutcomesResetFilters.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(140)))), ((int)(((byte)(40)))));
            this.buttonOutcomesResetFilters.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonOutcomesResetFilters.FlatAppearance.BorderSize = 0;
            this.buttonOutcomesResetFilters.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(116)))), ((int)(((byte)(18)))));
            this.buttonOutcomesResetFilters.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(161)))), ((int)(((byte)(58)))));
            this.buttonOutcomesResetFilters.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonOutcomesResetFilters.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.buttonOutcomesResetFilters.Location = new System.Drawing.Point(14, 610);
            this.buttonOutcomesResetFilters.Name = "buttonOutcomesResetFilters";
            this.buttonOutcomesResetFilters.Size = new System.Drawing.Size(330, 61);
            this.buttonOutcomesResetFilters.TabIndex = 12;
            this.buttonOutcomesResetFilters.Text = "Сбросить фильтры";
            this.buttonOutcomesResetFilters.UseVisualStyleBackColor = false;
            this.buttonOutcomesResetFilters.Click += new System.EventHandler(this.buttonOutcomesResetFilters_Click);
            // 
            // buttonOutcomesShowResult
            // 
            this.buttonOutcomesShowResult.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.buttonOutcomesShowResult.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(140)))), ((int)(((byte)(40)))));
            this.buttonOutcomesShowResult.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonOutcomesShowResult.FlatAppearance.BorderSize = 0;
            this.buttonOutcomesShowResult.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(116)))), ((int)(((byte)(18)))));
            this.buttonOutcomesShowResult.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(161)))), ((int)(((byte)(58)))));
            this.buttonOutcomesShowResult.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonOutcomesShowResult.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.buttonOutcomesShowResult.Location = new System.Drawing.Point(13, 533);
            this.buttonOutcomesShowResult.Name = "buttonOutcomesShowResult";
            this.buttonOutcomesShowResult.Size = new System.Drawing.Size(330, 61);
            this.buttonOutcomesShowResult.TabIndex = 3;
            this.buttonOutcomesShowResult.Text = "Показать";
            this.buttonOutcomesShowResult.UseVisualStyleBackColor = false;
            this.buttonOutcomesShowResult.Click += new System.EventHandler(this.buttonOutcomesShowResult_Click);
            // 
            // textBoxOutcomesMoneyTo
            // 
            this.textBoxOutcomesMoneyTo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.textBoxOutcomesMoneyTo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBoxOutcomesMoneyTo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.textBoxOutcomesMoneyTo.Location = new System.Drawing.Point(13, 471);
            this.textBoxOutcomesMoneyTo.Name = "textBoxOutcomesMoneyTo";
            this.textBoxOutcomesMoneyTo.Size = new System.Drawing.Size(324, 42);
            this.textBoxOutcomesMoneyTo.TabIndex = 11;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.BackColor = System.Drawing.Color.Transparent;
            this.label14.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.label14.Location = new System.Drawing.Point(12, 437);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(137, 37);
            this.label14.TabIndex = 10;
            this.label14.Text = "Сумма до";
            // 
            // textBoxOutcomesMoneyFrom
            // 
            this.textBoxOutcomesMoneyFrom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.textBoxOutcomesMoneyFrom.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBoxOutcomesMoneyFrom.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.textBoxOutcomesMoneyFrom.Location = new System.Drawing.Point(8, 379);
            this.textBoxOutcomesMoneyFrom.Name = "textBoxOutcomesMoneyFrom";
            this.textBoxOutcomesMoneyFrom.Size = new System.Drawing.Size(324, 42);
            this.textBoxOutcomesMoneyFrom.TabIndex = 9;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.BackColor = System.Drawing.Color.Transparent;
            this.label13.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.label13.Location = new System.Drawing.Point(7, 345);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(133, 37);
            this.label13.TabIndex = 8;
            this.label13.Text = "Сумма от";
            // 
            // comboBoxOutcomesCategories
            // 
            this.comboBoxOutcomesCategories.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.comboBoxOutcomesCategories.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxOutcomesCategories.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.comboBoxOutcomesCategories.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.comboBoxOutcomesCategories.FormattingEnabled = true;
            this.comboBoxOutcomesCategories.Items.AddRange(new object[] {
            "все",
            "1",
            "2",
            "3"});
            this.comboBoxOutcomesCategories.Location = new System.Drawing.Point(8, 281);
            this.comboBoxOutcomesCategories.Name = "comboBoxOutcomesCategories";
            this.comboBoxOutcomesCategories.Size = new System.Drawing.Size(324, 44);
            this.comboBoxOutcomesCategories.TabIndex = 7;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.BackColor = System.Drawing.Color.Transparent;
            this.label12.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.label12.Location = new System.Drawing.Point(7, 247);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(144, 37);
            this.label12.TabIndex = 6;
            this.label12.Text = "Категория";
            // 
            // dateTimePickerOutcomesFinishDate
            // 
            this.dateTimePickerOutcomesFinishDate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.dateTimePickerOutcomesFinishDate.CustomFormat = "dd.MM.yyyy HH:mm:ss";
            this.dateTimePickerOutcomesFinishDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.dateTimePickerOutcomesFinishDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateTimePickerOutcomesFinishDate.Location = new System.Drawing.Point(8, 181);
            this.dateTimePickerOutcomesFinishDate.Name = "dateTimePickerOutcomesFinishDate";
            this.dateTimePickerOutcomesFinishDate.Size = new System.Drawing.Size(324, 42);
            this.dateTimePickerOutcomesFinishDate.TabIndex = 5;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.BackColor = System.Drawing.Color.Transparent;
            this.label11.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.label11.Location = new System.Drawing.Point(2, 147);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(209, 37);
            this.label11.TabIndex = 4;
            this.label11.Text = "Конец периода";
            // 
            // dateTimePickerOutcomesStartDate
            // 
            this.dateTimePickerOutcomesStartDate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.dateTimePickerOutcomesStartDate.CustomFormat = "dd.MM.yyyy HH:mm:ss";
            this.dateTimePickerOutcomesStartDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.dateTimePickerOutcomesStartDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateTimePickerOutcomesStartDate.Location = new System.Drawing.Point(8, 94);
            this.dateTimePickerOutcomesStartDate.Name = "dateTimePickerOutcomesStartDate";
            this.dateTimePickerOutcomesStartDate.Size = new System.Drawing.Size(324, 42);
            this.dateTimePickerOutcomesStartDate.TabIndex = 3;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.BackColor = System.Drawing.Color.Transparent;
            this.label10.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.label10.Location = new System.Drawing.Point(2, 60);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(223, 37);
            this.label10.TabIndex = 2;
            this.label10.Text = "Начало периода";
            // 
            // label9
            // 
            this.label9.BackColor = System.Drawing.Color.Transparent;
            this.label9.Font = new System.Drawing.Font("Segoe UI Semibold", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(140)))), ((int)(((byte)(40)))));
            this.label9.Location = new System.Drawing.Point(3, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(329, 57);
            this.label9.TabIndex = 1;
            this.label9.Text = "Фильтры";
            // 
            // tabPageBalance
            // 
            this.tabPageBalance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(37)))), ((int)(((byte)(38)))));
            this.tabPageBalance.Controls.Add(this.buttonExportBalanceStatistic);
            this.tabPageBalance.Controls.Add(this.label20);
            this.tabPageBalance.Controls.Add(this.buttonBalanceResetDates);
            this.tabPageBalance.Controls.Add(this.chartBalanceOutcomes);
            this.tabPageBalance.Controls.Add(this.chartBalanceIncomes);
            this.tabPageBalance.Controls.Add(this.label19);
            this.tabPageBalance.Controls.Add(this.label18);
            this.tabPageBalance.Controls.Add(this.label17);
            this.tabPageBalance.Controls.Add(this.label16);
            this.tabPageBalance.Controls.Add(this.textBoxBalanceResult);
            this.tabPageBalance.Controls.Add(this.textBoxBalanceTotalOutcomes);
            this.tabPageBalance.Controls.Add(this.textBoxBalanceTotalIncomes);
            this.tabPageBalance.Controls.Add(this.buttonBalanceShowResult);
            this.tabPageBalance.Controls.Add(this.dateTimePickerBalanceFinishDate);
            this.tabPageBalance.Controls.Add(this.dateTimePickerBalanceStartDate);
            this.tabPageBalance.Controls.Add(this.label15);
            this.tabPageBalance.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.tabPageBalance.Location = new System.Drawing.Point(8, 50);
            this.tabPageBalance.Name = "tabPageBalance";
            this.tabPageBalance.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageBalance.Size = new System.Drawing.Size(1588, 771);
            this.tabPageBalance.TabIndex = 2;
            this.tabPageBalance.Text = "Баланс";
            // 
            // label20
            // 
            this.label20.BackColor = System.Drawing.Color.Transparent;
            this.label20.Font = new System.Drawing.Font("Segoe UI Semibold", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label20.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.label20.Location = new System.Drawing.Point(6, 3);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(470, 57);
            this.label20.TabIndex = 14;
            this.label20.Text = "Баланс";
            // 
            // buttonBalanceResetDates
            // 
            this.buttonBalanceResetDates.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(140)))), ((int)(((byte)(40)))));
            this.buttonBalanceResetDates.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.buttonBalanceResetDates.ForeColor = System.Drawing.Color.White;
            this.buttonBalanceResetDates.Location = new System.Drawing.Point(1283, 53);
            this.buttonBalanceResetDates.Name = "buttonBalanceResetDates";
            this.buttonBalanceResetDates.Size = new System.Drawing.Size(281, 63);
            this.buttonBalanceResetDates.TabIndex = 13;
            this.buttonBalanceResetDates.Text = "Сбросить даты";
            this.buttonBalanceResetDates.UseVisualStyleBackColor = false;
            this.buttonBalanceResetDates.Click += new System.EventHandler(this.buttonBalanceResetDates_Click);
            // 
            // chartBalanceOutcomes
            // 
            this.chartBalanceOutcomes.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(37)))), ((int)(((byte)(38)))));
            chartArea3.Name = "ChartArea1";
            this.chartBalanceOutcomes.ChartAreas.Add(chartArea3);
            legend3.Name = "Legend1";
            this.chartBalanceOutcomes.Legends.Add(legend3);
            this.chartBalanceOutcomes.Location = new System.Drawing.Point(814, 253);
            this.chartBalanceOutcomes.Name = "chartBalanceOutcomes";
            series3.ChartArea = "ChartArea1";
            series3.Legend = "Legend1";
            series3.Name = "Series1";
            this.chartBalanceOutcomes.Series.Add(series3);
            this.chartBalanceOutcomes.Size = new System.Drawing.Size(750, 500);
            this.chartBalanceOutcomes.TabIndex = 12;
            this.chartBalanceOutcomes.Text = "chart2";
            // 
            // chartBalanceIncomes
            // 
            this.chartBalanceIncomes.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(37)))), ((int)(((byte)(38)))));
            chartArea4.Name = "ChartArea1";
            this.chartBalanceIncomes.ChartAreas.Add(chartArea4);
            legend4.Name = "Legend1";
            this.chartBalanceIncomes.Legends.Add(legend4);
            this.chartBalanceIncomes.Location = new System.Drawing.Point(16, 253);
            this.chartBalanceIncomes.Name = "chartBalanceIncomes";
            series4.ChartArea = "ChartArea1";
            series4.Legend = "Legend1";
            series4.Name = "Series1";
            this.chartBalanceIncomes.Series.Add(series4);
            this.chartBalanceIncomes.Size = new System.Drawing.Size(750, 500);
            this.chartBalanceIncomes.TabIndex = 11;
            this.chartBalanceIncomes.Text = "chart1";
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Location = new System.Drawing.Point(510, 74);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(41, 36);
            this.label19.TabIndex = 10;
            this.label19.Text = "—";
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Location = new System.Drawing.Point(808, 123);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(97, 36);
            this.label18.TabIndex = 9;
            this.label18.Text = "Баланс";
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Location = new System.Drawing.Point(415, 123);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(198, 36);
            this.label17.TabIndex = 8;
            this.label17.Text = "Всего расходов";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(18, 123);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(187, 36);
            this.label16.TabIndex = 7;
            this.label16.Text = "Всего доходов";
            // 
            // textBoxBalanceResult
            // 
            this.textBoxBalanceResult.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.textBoxBalanceResult.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.textBoxBalanceResult.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(216)))), ((int)(((byte)(134)))), ((int)(((byte)(7)))));
            this.textBoxBalanceResult.Location = new System.Drawing.Point(814, 162);
            this.textBoxBalanceResult.Name = "textBoxBalanceResult";
            this.textBoxBalanceResult.ReadOnly = true;
            this.textBoxBalanceResult.Size = new System.Drawing.Size(339, 71);
            this.textBoxBalanceResult.TabIndex = 6;
            // 
            // textBoxBalanceTotalOutcomes
            // 
            this.textBoxBalanceTotalOutcomes.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.textBoxBalanceTotalOutcomes.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.textBoxBalanceTotalOutcomes.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(76)))), ((int)(((byte)(67)))));
            this.textBoxBalanceTotalOutcomes.Location = new System.Drawing.Point(421, 162);
            this.textBoxBalanceTotalOutcomes.Name = "textBoxBalanceTotalOutcomes";
            this.textBoxBalanceTotalOutcomes.ReadOnly = true;
            this.textBoxBalanceTotalOutcomes.Size = new System.Drawing.Size(339, 71);
            this.textBoxBalanceTotalOutcomes.TabIndex = 5;
            // 
            // textBoxBalanceTotalIncomes
            // 
            this.textBoxBalanceTotalIncomes.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.textBoxBalanceTotalIncomes.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxBalanceTotalIncomes.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(205)))), ((int)(((byte)(84)))));
            this.textBoxBalanceTotalIncomes.Location = new System.Drawing.Point(24, 162);
            this.textBoxBalanceTotalIncomes.Name = "textBoxBalanceTotalIncomes";
            this.textBoxBalanceTotalIncomes.ReadOnly = true;
            this.textBoxBalanceTotalIncomes.Size = new System.Drawing.Size(339, 71);
            this.textBoxBalanceTotalIncomes.TabIndex = 4;
            // 
            // buttonBalanceShowResult
            // 
            this.buttonBalanceShowResult.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(140)))), ((int)(((byte)(40)))));
            this.buttonBalanceShowResult.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.buttonBalanceShowResult.ForeColor = System.Drawing.Color.White;
            this.buttonBalanceShowResult.Location = new System.Drawing.Point(985, 53);
            this.buttonBalanceShowResult.Name = "buttonBalanceShowResult";
            this.buttonBalanceShowResult.Size = new System.Drawing.Size(281, 63);
            this.buttonBalanceShowResult.TabIndex = 3;
            this.buttonBalanceShowResult.Text = "Показать";
            this.buttonBalanceShowResult.UseVisualStyleBackColor = false;
            this.buttonBalanceShowResult.Click += new System.EventHandler(this.buttonBalanceShowResult_Click);
            // 
            // dateTimePickerBalanceFinishDate
            // 
            this.dateTimePickerBalanceFinishDate.CustomFormat = "dd.MM.yyyy HH:mm:ss";
            this.dateTimePickerBalanceFinishDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateTimePickerBalanceFinishDate.Location = new System.Drawing.Point(568, 74);
            this.dateTimePickerBalanceFinishDate.Name = "dateTimePickerBalanceFinishDate";
            this.dateTimePickerBalanceFinishDate.Size = new System.Drawing.Size(397, 42);
            this.dateTimePickerBalanceFinishDate.TabIndex = 2;
            // 
            // dateTimePickerBalanceStartDate
            // 
            this.dateTimePickerBalanceStartDate.CustomFormat = "dd.MM.yyyy HH:mm:ss";
            this.dateTimePickerBalanceStartDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateTimePickerBalanceStartDate.Location = new System.Drawing.Point(148, 74);
            this.dateTimePickerBalanceStartDate.Name = "dateTimePickerBalanceStartDate";
            this.dateTimePickerBalanceStartDate.Size = new System.Drawing.Size(336, 42);
            this.dateTimePickerBalanceStartDate.TabIndex = 1;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(17, 74);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(113, 36);
            this.label15.TabIndex = 0;
            this.label15.Text = "Период:";
            // 
            // saveFileDialogBalanceStatistic
            // 
            this.saveFileDialogBalanceStatistic.DefaultExt = "txt";
            this.saveFileDialogBalanceStatistic.Filter = "Текстовые файлы (*.txt)|*.txt";
            // 
            // buttonExportBalanceStatistic
            // 
            this.buttonExportBalanceStatistic.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(140)))), ((int)(((byte)(40)))));
            this.buttonExportBalanceStatistic.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.buttonExportBalanceStatistic.ForeColor = System.Drawing.Color.White;
            this.buttonExportBalanceStatistic.Location = new System.Drawing.Point(1189, 170);
            this.buttonExportBalanceStatistic.Name = "buttonExportBalanceStatistic";
            this.buttonExportBalanceStatistic.Size = new System.Drawing.Size(375, 63);
            this.buttonExportBalanceStatistic.TabIndex = 15;
            this.buttonExportBalanceStatistic.Text = "Экспорт статистики баланса";
            this.buttonExportBalanceStatistic.UseVisualStyleBackColor = false;
            this.buttonExportBalanceStatistic.Click += new System.EventHandler(this.buttonExportBalanceStatistic_Click);
            // 
            // FormMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(192F, 192F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.ClientSize = new System.Drawing.Size(1604, 829);
            this.Controls.Add(this.tabControl);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Ne Finance Planner";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.FormMain_FormClosed);
            this.Load += new System.EventHandler(this.FormMain_Load);
            this.tabControl.ResumeLayout(false);
            this.tabPageIncome.ResumeLayout(false);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            this.splitContainer1.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewIncomes)).EndInit();
            this.tabPageOutcome.ResumeLayout(false);
            this.splitContainer2.Panel1.ResumeLayout(false);
            this.splitContainer2.Panel2.ResumeLayout(false);
            this.splitContainer2.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).EndInit();
            this.splitContainer2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewOutcomes)).EndInit();
            this.tabPageBalance.ResumeLayout(false);
            this.tabPageBalance.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartBalanceOutcomes)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartBalanceIncomes)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage tabPageIncome;
        private System.Windows.Forms.TabPage tabPageOutcome;
        private System.Windows.Forms.TabPage tabPageBalance;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button buttonIncomesAddNewIncome;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button buttonIncomesShowResult;
        private System.Windows.Forms.Label label7;
        internal System.Windows.Forms.DataGridView dataGridViewIncomes;
        internal System.Windows.Forms.ComboBox comboBoxIncomesCategories;
        internal System.Windows.Forms.DateTimePicker dateTimePickerIncomesFinishDate;
        internal System.Windows.Forms.DateTimePicker dateTimePickerIncomesStartDate;
        internal System.Windows.Forms.TextBox textBoxIncomesMoneyTo;
        internal System.Windows.Forms.TextBox textBoxIncomesMoneyFrom;
        private System.Windows.Forms.Button buttonDeleteSelectedIncome;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnId;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column4;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column5;
        private System.Windows.Forms.Button buttonIncomesResetFilters;
        private System.Windows.Forms.Button buttonDeleteSelectedOutcome;
        private System.Windows.Forms.Button buttonOutcomesAddNewOutcome;
        private System.Windows.Forms.SplitContainer splitContainer2;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Button buttonOutcomesShowResult;
        private System.Windows.Forms.Label label14;
        internal System.Windows.Forms.DataGridView dataGridViewOutcomes;
        internal System.Windows.Forms.ComboBox comboBoxOutcomesCategories;
        internal System.Windows.Forms.DateTimePicker dateTimePickerOutcomesFinishDate;
        internal System.Windows.Forms.DateTimePicker dateTimePickerOutcomesStartDate;
        internal System.Windows.Forms.TextBox textBoxOutcomesMoneyTo;
        internal System.Windows.Forms.TextBox textBoxOutcomesMoneyFrom;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnOutcomeId;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column6;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column7;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column8;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column9;
        private System.Windows.Forms.Button buttonOutcomesResetFilters;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Button buttonBalanceShowResult;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label19;
        internal System.Windows.Forms.TextBox textBoxBalanceResult;
        internal System.Windows.Forms.TextBox textBoxBalanceTotalOutcomes;
        internal System.Windows.Forms.TextBox textBoxBalanceTotalIncomes;
        internal System.Windows.Forms.DateTimePicker dateTimePickerBalanceFinishDate;
        internal System.Windows.Forms.DateTimePicker dateTimePickerBalanceStartDate;
        internal System.Windows.Forms.DataVisualization.Charting.Chart chartBalanceOutcomes;
        internal System.Windows.Forms.DataVisualization.Charting.Chart chartBalanceIncomes;
        private System.Windows.Forms.Button buttonBalanceResetDates;
        private System.Windows.Forms.Label label20;
        internal System.Windows.Forms.SaveFileDialog saveFileDialogBalanceStatistic;
        private System.Windows.Forms.Button buttonExportBalanceStatistic;
    }
}
