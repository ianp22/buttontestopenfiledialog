    using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.LinkLabel;

namespace buttontestopenfiledialog
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private int sampleInterval = 0;
        private void button1_Click(object sender, EventArgs e)
        {
            OpenFileDialog openfile = new OpenFileDialog
            {
                Filter = "Polar HRM files(*.hrm)|*hrm|All Files(*.*)|*.*",
                Title = "open Polar HRM File"



            };

            if (openfile.ShowDialog() == DialogResult.OK)

            {
                string filePath = openfile.FileName;

                MessageBox.Show("you selected :" + filePath);



                string[] lines = File.ReadAllLines(filePath);
                // Extract sample interval first
                ParseParams(lines);

                // Parse HRData
                var hrData = ParseHRM(lines);

                // Use LINQ to project into anonymous objects with Timestamp

                var query = hrData.Select((dp, index) => new
                {
                    Time = TimeSpan.FromSeconds(index * sampleInterval).ToString(@"hh\:mm\:ss"),
                    dp.HeartRate,
                    dp.Speed,


                    dp.Cadence,
                    dp.Altitude
                }).ToList();

                // Bind result to DataGridView
                dataGridView2.DataSource = query;
                dataGridView2.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                double avgHeartRate = query.Average(x => x.HeartRate);
                double avgSpeed = query.Average(x => x.Speed);
                double avgCadence = query.Average(x => x.Cadence);
                double avgAltitude = query.Average(x => x.Altitude);
               

                textBoxHeartRate.Text = avgHeartRate.ToString("F2");




            }
        }

        private void ParseParams(string[] lines)



        {

            foreach (var line in lines)
            {
                if (line.StartsWith("Interval="))
                {
                    if (int.TryParse(line.Split('=')[1], out int interval))
                    {
                        sampleInterval = interval;
                    }
                }
            }
        }



        private List<HRDataPoint> ParseHRM(string[] lines)
        {
            var dataPoints = new List<HRDataPoint>();
            bool inData = false;

            foreach (var line in lines)
            {
                if (line.StartsWith("[HRData]"))
                {
                    inData = true;
                    continue;
                }

                if (inData && !string.IsNullOrWhiteSpace(line))
                {
                    string[] parts = line.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);

                    if (parts.Length >= 4)
                    {
                        var dp = new HRDataPoint
                        {
                            HeartRate = int.Parse(parts[0]),
                            Speed = double.Parse(parts[1]),
                            Cadence = int.Parse(parts[2]),
                            Altitude = int.Parse(parts[3])
                        };
                        dataPoints.Add(dp);
                    }
                }
            }

            return dataPoints;
        }

        private DataGridView dataGridView1;
        private Button button3;

        public void DisplayColumnStatsCombined(DataGridView grid, FlowLayoutPanel panel)
        {
            panel.Controls.Clear();

            var stats = CalculateColumnStats(grid);

            foreach (var kvp in stats)
            {
                string columnName = kvp.Key;
                double avg = kvp.Value.Avg;
                double min = kvp.Value.Min;
                double max = kvp.Value.Max;

                var label = new Label
                {
                    Text = columnName + ":",
                    AutoSize = true
                };

                var textBox = new TextBox
                {
                    ReadOnly = true,
                    Width = 250,
                    Text = $"Avg: {avg:F2} | Min: {min:F2} | Max: {max:F2}"
                };

                panel.Controls.Add(label);
                panel.Controls.Add(textBox);
            }
        }


        public Dictionary<string, (double Avg, double Min, double Max)> CalculateColumnStats(DataGridView grid)
        {
            int rowCount = grid.AllowUserToAddRows ? grid.Rows.Count - 1 : grid.Rows.Count;

            return grid.Columns
                .Cast<DataGridViewColumn>()
                .ToDictionary(
                    col => col.HeaderText,
                    col =>
                    {
                        var values = Enumerable.Range(0, rowCount)
                            .Select(i => grid.Rows[i].Cells[col.Index].Value)
                            .Where(val => val != null && double.TryParse(val.ToString(), out _))
                            .Select(val => Convert.ToDouble(val))
                            .ToList();

                        if (values.Count == 0)
                            return (0.0, 0.0, 0.0);

                        return (values.Average(), values.Min(), values.Max());
                    });
        }

        public class HRDataPoint
        {
            public int HeartRate { get; set; }
            public double Speed { get; set; }
            public int Cadence { get; set; }
            public int Altitude { get; set; }




        }

        private void showstats_Click(object sender, EventArgs e)
        {
            DisplayColumnStatsCombined(dataGridView2, panelAverages);
        }
    }
}









