using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using WindowsFormsAppNeFinancePlanner.Model;
using WindowsFormsAppNeFinancePlanner.Model.Entity;
using WindowsFormsAppNeFinancePlanner.View;

namespace WindowsFormsAppNeFinancePlanner.Presenter
{
    internal class FormMainPresenter
    {
        private FormMain _formMain;
        private Db _db;

        public FormMainPresenter(FormMain formMain, Db db)
        {
            _formMain = formMain;
            _db = db;
        }

        #region Income
        public void FillComboBoxIncomeCategories()
        {
            _formMain.comboBoxIncomesCategories.Items.Clear();

            _formMain.comboBoxIncomesCategories.Items.Add(new IncomeCategory { Id = 0, Name = "Все" });

            foreach (IncomeCategory category in _db.GetRepositoryIncomesCategories().GetAllCategories())
            {
                _formMain.comboBoxIncomesCategories.Items.Add(category);
            }

            _formMain.comboBoxIncomesCategories.DisplayMember = "Name";
            _formMain.comboBoxIncomesCategories.SelectedIndex = 0;
        }

        public void SetDefaultIncomeFilters()
        {
            DateTime startDateTime = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1, 0, 0, 0);
            DateTime finishDateTime = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.DaysInMonth(DateTime.Now.Year, DateTime.Now.Month), 23, 59, 59);

            _formMain.dateTimePickerIncomesStartDate.Value = startDateTime;
            _formMain.dateTimePickerIncomesFinishDate.Value = finishDateTime;

            FillComboBoxIncomeCategories();
            _formMain.comboBoxIncomesCategories.SelectedIndex = 0;

            _formMain.textBoxIncomesMoneyFrom.Text = "0";
            _formMain.textBoxIncomesMoneyTo.Text = "1000000";
        }


        public void RefreshIncomesDataGridByFilters()
        {

            DateTime startDateTime = _formMain.dateTimePickerIncomesStartDate.Value;
            DateTime finishDateTime = _formMain.dateTimePickerIncomesFinishDate.Value;

            if (startDateTime > finishDateTime)
            {
                MessageBox.Show($"Введите корректный диапазон дат. Дата 'от' не может быть больше даты 'до'");
                return;
            }


            int categoryId = ((IncomeCategory)_formMain.comboBoxIncomesCategories.SelectedItem).Id;


            int moneyFrom = 0;
            if (PresenterUtils.InputInt(_formMain.textBoxIncomesMoneyFrom.Text, 0, int.MaxValue, out moneyFrom) == false)
            {
                MessageBox.Show($"Введите корректную сумму дохода. Это должно быть число от 0 до {int.MaxValue}");
                return;
            }

            int moneyTo = 0;
            if (PresenterUtils.InputInt(_formMain.textBoxIncomesMoneyTo.Text, 0, int.MaxValue, out moneyTo) == false)
            {
                MessageBox.Show($"Введите корректную сумму дохода. Это должно быть число от 0 до {int.MaxValue}");
                return;
            }

            if (moneyFrom > moneyTo)
            {
                MessageBox.Show($"Введите корректный диапазон суммы дохода. Сумма 'от' не может быть больше суммы 'до'");
                return;
            }

            List<Income> filteredIncomes = _db.GetRepositoryIncomes().GetIncomesByFilters(startDateTime, finishDateTime, categoryId, moneyFrom, moneyTo);

            _formMain.dataGridViewIncomes.Rows.Clear();

            foreach (Income income in filteredIncomes)
            {
                _formMain.dataGridViewIncomes.Rows.Add(income.Id, income.OccurredAt, income.Category.Name, income.Comment, income.Money);
            }
        }

        public DialogResult ShowDialogFormAddIncome()
        {
            FormAddIncome formAddIncome = new FormAddIncome();

            return formAddIncome.ShowDialog();
        }

        public void DeleteSelectedIncome()
        {
            if (_formMain.dataGridViewIncomes.CurrentCell == null)
            {
                MessageBox.Show("Вы не выбрали элемент для удаления!");
                return;
            }

            // После фильтрации позиция строки может измениться, поэтому удаляем запись по ID из таблицы.
            int id = Convert.ToInt32(_formMain.dataGridViewIncomes.CurrentCell.OwningRow.Cells["ColumnId"].Value);
            if (_db.GetRepositoryIncomes().DeleteIncomeById(id) == true)
            {
                MessageBox.Show("Успешно удалено!");
                this.RefreshIncomesDataGridByFilters();
            }
            else
            {
                MessageBox.Show("Этого дохода уже нет! Обновите таблицу!");
            }
        }

        #endregion

        #region Outcome
        public void FillComboBoxOutcomeCategories()
        {
            _formMain.comboBoxOutcomesCategories.Items.Clear();

            _formMain.comboBoxOutcomesCategories.Items.Add(new OutcomeCategory { Id = 0, Name = "Все" });

            foreach (OutcomeCategory category in _db.GetRepositoryOutcomesCategories().GetAllCategories())
            {
                _formMain.comboBoxOutcomesCategories.Items.Add(category);
            }

            _formMain.comboBoxOutcomesCategories.DisplayMember = "Name";
            _formMain.comboBoxOutcomesCategories.SelectedIndex = 0;
        }

        public void SetDefaultOutcomeFilters()
        {
            DateTime startDateTime = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1, 0, 0, 0);
            DateTime finishDateTime = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.DaysInMonth(DateTime.Now.Year, DateTime.Now.Month), 23, 59, 59);

            _formMain.dateTimePickerOutcomesStartDate.Value = startDateTime;
            _formMain.dateTimePickerOutcomesFinishDate.Value = finishDateTime;

            FillComboBoxOutcomeCategories();
            _formMain.comboBoxOutcomesCategories.SelectedIndex = 0;

            _formMain.textBoxOutcomesMoneyFrom.Text = "0";
            _formMain.textBoxOutcomesMoneyTo.Text = "1000000";
        }


        public void RefreshOutcomesDataGridByFilters()
        {

            DateTime startDateTime = _formMain.dateTimePickerOutcomesStartDate.Value;
            DateTime finishDateTime = _formMain.dateTimePickerOutcomesFinishDate.Value;

            if (startDateTime > finishDateTime)
            {
                MessageBox.Show($"Введите корректный диапазон дат. Дата 'от' не может быть больше даты 'до'");
                return;
            }


            int categoryId = ((OutcomeCategory)_formMain.comboBoxOutcomesCategories.SelectedItem).Id;


            int moneyFrom = 0;
            if (PresenterUtils.InputInt(_formMain.textBoxOutcomesMoneyFrom.Text, 0, int.MaxValue, out moneyFrom) == false)
            {
                MessageBox.Show($"Введите корректную сумму расхода. Это должно быть число от 0 до {int.MaxValue}");
                return;
            }

            int moneyTo = 0;
            if (PresenterUtils.InputInt(_formMain.textBoxOutcomesMoneyTo.Text, 0, int.MaxValue, out moneyTo) == false)
            {
                MessageBox.Show($"Введите корректную сумму расхода. Это должно быть число от 0 до {int.MaxValue}");
                return;
            }

            if (moneyFrom > moneyTo)
            {
                MessageBox.Show($"Введите корректный диапазон суммы расхода. Сумма 'от' не может быть больше суммы 'до'");
                return;
            }

            List<Outcome> filteredOutcomes = _db.GetRepositoryOutcomes().GetOutcomesByFilters(startDateTime, finishDateTime, categoryId, moneyFrom, moneyTo);

            _formMain.dataGridViewOutcomes.Rows.Clear();

            foreach (Outcome outcome in filteredOutcomes)
            {
                _formMain.dataGridViewOutcomes.Rows.Add(outcome.Id, outcome.OccurredAt, outcome.Category.Name, outcome.Comment, outcome.Money);
            }
        }

        public DialogResult ShowDialogFormAddOutcome()
        {
            FormAddOutcome formAddOutcome = new FormAddOutcome();

            return formAddOutcome.ShowDialog();
        }

        public void DeleteSelectedOutcome()
        {
            if (_formMain.dataGridViewOutcomes.CurrentCell == null)
            {
                MessageBox.Show("Вы не выбрали элемент для удаления!");
                return;
            }

            int id = Convert.ToInt32(_formMain.dataGridViewOutcomes.CurrentCell.OwningRow.Cells["ColumnOutcomeId"].Value);
            if (_db.GetRepositoryOutcomes().DeleteOutcomeById(id) == true)
            {
                MessageBox.Show("Успешно удалено!");
                this.RefreshOutcomesDataGridByFilters();
            }
            else
            {
                MessageBox.Show("Этого расхода уже нет! Обновите таблицу!");
            }
        }
        #endregion

        #region Balance
        public void SetDefaultBalanceDates()
        {
            DateTime startDateTime = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1, 0, 0, 0);
            DateTime finishDateTime = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.DaysInMonth(DateTime.Now.Year, DateTime.Now.Month), 23, 59, 59);

            _formMain.dateTimePickerBalanceStartDate.Value = startDateTime;
            _formMain.dateTimePickerBalanceFinishDate.Value = finishDateTime;
        }

        // Для расчёта баланса используем период вкладки баланса независимо от фильтров таблиц.
        public void RefreshBalanceTextBoxesFromDateToDate()
        {
            DateTime startDateTime = _formMain.dateTimePickerBalanceStartDate.Value;
            DateTime finishDateTime = _formMain.dateTimePickerBalanceFinishDate.Value;

            if (finishDateTime < startDateTime)
            {
                MessageBox.Show("Введите корректный диапазон дат. Дата 'до' не может быть раньш даты 'от'");
                return;
            }

            int totalIncomes = _db.GetRepositoryIncomes().GetTotalIncomesMoneyFromDateToDate(startDateTime, finishDateTime);

            int totalOutcomes = _db.GetRepositoryOutcomes().GetTotalOutcomesMoneyFromDateToDate(startDateTime, finishDateTime);

            int result = totalIncomes - totalOutcomes;

            _formMain.textBoxBalanceTotalIncomes.Text = totalIncomes.ToString();

            _formMain.textBoxBalanceTotalOutcomes.Text = totalOutcomes.ToString();

            _formMain.textBoxBalanceResult.Text = result.ToString();
        }

        public void RefreshChartBalanceIncomes()
        {
            DateTime startDateTime = _formMain.dateTimePickerBalanceStartDate.Value;
            DateTime finishDateTime = _formMain.dateTimePickerBalanceFinishDate.Value;

            if (finishDateTime < startDateTime)
            {
                MessageBox.Show("Введите корректный диапазон дат. Дата 'до' не может быть раньш даты 'от'");
                return;
            }

            List<IncomeByCategory> incomesByCategory = _db.GetRepositoryIncomes().GetSortedIncomesByCategoryFromDateToDate(startDateTime, finishDateTime);

            _formMain.chartBalanceIncomes.Series.Clear();
            _formMain.chartBalanceIncomes.ChartAreas.Clear();

            _formMain.chartBalanceIncomes.Legends.Clear();

            ChartArea chartArea = new ChartArea("MainArea")
            {
                BackColor = Color.FromArgb(37, 37, 38)
            };
            _formMain.chartBalanceIncomes.ChartAreas.Add(chartArea);

            Legend legend = new Legend("MainLegend")
            {
                BackColor = Color.FromArgb(37, 37, 38),
                ForeColor = Color.White,
                Docking = Docking.Right,
                Alignment = StringAlignment.Center,
                Font = new Font("Segoe UI", 10f)
            };
            _formMain.chartBalanceIncomes.Legends.Add(legend);

            Series series = new Series("Categories")
            {
                ChartType = SeriesChartType.Doughnut,
                ChartArea = "MainArea",
                Legend = "MainLegend",
                IsVisibleInLegend = true
            };

            series["DoughnutRadius"] = "40";
            series.Label = "#PERCENT{P0}";
            series.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            series.LabelForeColor = Color.White;
            series.LegendText = "#VALX\n#VALY руб.";

            Color[] categoryColors = GenerateColors(incomesByCategory.Count);

            foreach (IncomeByCategory incomeByCategory in incomesByCategory)
            {
                int pointIndex = series.Points.AddXY(incomeByCategory.CategoryName, incomeByCategory.TotalMoney);
                series.Points[pointIndex].Color = categoryColors[pointIndex];
            }

            _formMain.chartBalanceIncomes.Series.Add(series);
        }

        public void RefreshChartBalanceOutcomes()
        {
            DateTime startDateTime = _formMain.dateTimePickerBalanceStartDate.Value;
            DateTime finishDateTime = _formMain.dateTimePickerBalanceFinishDate.Value;

            if (finishDateTime < startDateTime)
            {
                MessageBox.Show("Введите корректный диапазон дат. Дата 'до' не может быть раньш даты 'от'");
                return;
            }

            List<OutcomeByCategory> outcomesByCategory = _db.GetRepositoryOutcomes().GetSortedOutcomesByCategoryFromDateToDate(startDateTime, finishDateTime);

            _formMain.chartBalanceOutcomes.Series.Clear();
            _formMain.chartBalanceOutcomes.ChartAreas.Clear();

            _formMain.chartBalanceOutcomes.Legends.Clear();

            ChartArea chartArea = new ChartArea("MainArea")
            {
                BackColor = Color.FromArgb(37, 37, 38)
            };
            _formMain.chartBalanceOutcomes.ChartAreas.Add(chartArea);

            Legend legend = new Legend("MainLegend")
            {
                BackColor = Color.FromArgb(37, 37, 38),
                ForeColor = Color.White,
                Docking = Docking.Right,
                Alignment = StringAlignment.Center,
                Font = new Font("Segoe UI", 10f)
            };
            _formMain.chartBalanceOutcomes.Legends.Add(legend);

            Series series = new Series("Categories")
            {
                ChartType = SeriesChartType.Doughnut,
                ChartArea = "MainArea",
                Legend = "MainLegend",
                IsVisibleInLegend = true
            };

            series["DoughnutRadius"] = "40";
            series.Label = "#PERCENT{P0}";
            series.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            series.LabelForeColor = Color.White;
            series.LegendText = "#VALX\n#VALY руб.";

            Color[] categoryColors = GenerateColors(outcomesByCategory.Count);

            foreach (OutcomeByCategory outcomeByCategory in outcomesByCategory)
            {
                int pointIndex = series.Points.AddXY(outcomeByCategory.CategoryName, outcomeByCategory.TotalMoney);
                series.Points[pointIndex].Color = categoryColors[pointIndex];
            }

            _formMain.chartBalanceOutcomes.Series.Add(series);
        }

        private Color[] GenerateColors(int count)
        {
            Color[] colors = new Color[count];
            if (count == 0) return colors;

            // Шаг по цветовому кругу (360 градусов делим на количество кусков)
            double step = 360.0 / count;

            for (int i = 0; i < count; i++)
            {
                // Начинаем с 210° (приятный синий), чтобы первый цвет был спокойным
                double hue = (210 + i * step) % 360;
                // Насыщенность 0.70 и светлота 0.50 дают сочные цвета, на которых хорошо читается белый текст
                colors[i] = ColorFromHSL(hue, 0.70, 0.50);
            }

            return colors;
        }

        private Color ColorFromHSL(double hue, double saturation, double lightness)
        {
            double c = (1 - Math.Abs(2 * lightness - 1)) * saturation;
            double x = c * (1 - Math.Abs((hue / 60) % 2 - 1));
            double m = lightness - c / 2;

            double r = 0, g = 0, b = 0;

            if (hue < 60) { r = c; g = x; b = 0; }
            else if (hue < 120) { r = x; g = c; b = 0; }
            else if (hue < 180) { r = 0; g = c; b = x; }
            else if (hue < 240) { r = 0; g = x; b = c; }
            else if (hue < 300) { r = x; g = 0; b = c; }
            else { r = c; g = 0; b = x; }

            return Color.FromArgb(
                (int)Math.Round((r + m) * 255),
                (int)Math.Round((g + m) * 255),
                (int)Math.Round((b + m) * 255)
            );
        }

        public void ExportBalanceStatisticToTxtFile()
        {
            _formMain.saveFileDialogBalanceStatistic.InitialDirectory = Application.StartupPath;

            string generatedFileName = $"экспорт_баланса_{DateTime.Now:dd_MM_yyyy_HH_mm_ss}.txt";

            _formMain.saveFileDialogBalanceStatistic.FileName = generatedFileName;

            if (_formMain.saveFileDialogBalanceStatistic.ShowDialog() == DialogResult.OK)
            {
                string filename = _formMain.saveFileDialogBalanceStatistic.FileName;

                SaveBalanceToTxtFile(filename);

                MessageBox.Show($"Статистика баланса успешно сохранена в файл: {filename}");
            }
        }

        private void SaveBalanceToTxtFile(string filename)
        {
            DateTime startDateTime = _formMain.dateTimePickerBalanceStartDate.Value;
            DateTime finishDateTime = _formMain.dateTimePickerBalanceFinishDate.Value;

            if (finishDateTime < startDateTime)
            {
                MessageBox.Show("Введите корректный диапазон дат. Дата 'до' не может быть раньш даты 'от'");
                return;
            }

            int totalIncomes = _db.GetRepositoryIncomes().GetTotalIncomesMoneyFromDateToDate(startDateTime, finishDateTime);

            int totalOutcomes = _db.GetRepositoryOutcomes().GetTotalOutcomesMoneyFromDateToDate(startDateTime, finishDateTime);

            int result = totalIncomes - totalOutcomes;

            List<IncomeByCategory> incomesByCategory = _db.GetRepositoryIncomes().GetSortedIncomesByCategoryFromDateToDate(startDateTime, finishDateTime);

            List<OutcomeByCategory> outcomesByCategory = _db.GetRepositoryOutcomes().GetSortedOutcomesByCategoryFromDateToDate(startDateTime, finishDateTime);


            StreamWriter writer = new StreamWriter(filename);

            writer.WriteLine($"Период");
            writer.WriteLine($"{startDateTime} - {finishDateTime}");

            writer.WriteLine();

            writer.WriteLine($"Всего доходов");
            writer.WriteLine($"{totalIncomes} руб.");

            writer.WriteLine();

            writer.WriteLine($"Всего расходов");
            writer.WriteLine($"{totalOutcomes} руб.");

            writer.WriteLine();

            writer.WriteLine($"Баланс");
            writer.WriteLine($"{result} руб.");

            writer.WriteLine();
            writer.WriteLine(new string('-',20));
            writer.WriteLine();

            writer.WriteLine("Доходы по категориям:");
            writer.WriteLine();

            foreach (IncomeByCategory incomeByCategory in incomesByCategory)
            {
                writer.WriteLine($"{incomeByCategory.CategoryName} - {incomeByCategory.TotalMoney} руб.");
            }
            
            writer.WriteLine();
            writer.WriteLine(new string('-',3));
            writer.WriteLine();

            writer.WriteLine("Расходы по категориям:");
            writer.WriteLine();

            foreach (OutcomeByCategory outcomeByCategory in outcomesByCategory)
            {
                writer.WriteLine($"{outcomeByCategory.CategoryName} - {outcomeByCategory.TotalMoney} руб.");
            }
    
            writer.Close();
        }



        #endregion

        #region General
        public void SaveDataBeforeClose()
        {
            _db.SaveData();
        }

        #endregion
    }
}
