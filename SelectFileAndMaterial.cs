using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ExcelDataReader;
using System.Diagnostics;


namespace MaterialIdUpdate_FrameWork
{
    public partial class SelectFileAndMaterial : Form
    {
        public SelectFileAndMaterial()
        {
            InitializeComponent();
        }

        private void FilePath_TextChanged(object sender, EventArgs e)
        {

        }

        //public void ChangedIndex(char oldId, string fileName, string newId)
        //{
        //    string newFileName = Path.Combine(
        //    Path.GetDirectoryName(fileName),
        //    Path.GetFileNameWithoutExtension(fileName) + "Modified" + Path.GetExtension(fileName));

        //    using (var reader = new StreamReader(fileName))
        //    using (var writer = new StreamWriter(newFileName))
        //    {
        //        string line;
        //        while ((line = reader.ReadLine()) != null)
        //        {
        //            string trimmedLine = line.TrimStart();

        //            if (trimmedLine.StartsWith("MAT"))
        //            {
        //                var parts = trimmedLine.Split(new char[] { ' ' }, 3, StringSplitOptions.RemoveEmptyEntries);

        //                if (parts.Length >= 2 && parts[1][0] == oldId)
        //                {
        //                    // Replace oldId with newId in material definition line
        //                    line = $"MAT {newId} {parts[2]}";
        //                }
        //            }
        //            else if (line.StartsWith("E3T") || line.StartsWith("E4Q"))
        //            {
        //                // Update material ID at the end if it matches oldId
        //                string[] parts = line.Split(new char[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
        //                if (parts.Length >= 5 && parts[parts.Length - 1][0] == oldId)
        //                {
        //                    parts[parts.Length - 1] = newId;
        //                    line = string.Join(" ", parts);
        //                }
        //            }
        //            writer.WriteLine(line);
        //        }
        //    }
        //}

        public void ChangeMaterialId(string file2DM, string ExcelFile)
        {
            List<string> oldIds = new List<string>();
            List<string> newIds = new List<string>();
            using (FileStream stream = new FileStream(ExcelFile, FileMode.Open, FileAccess.Read))
            {
                using (IExcelDataReader reader = ExcelReaderFactory.CreateReader(stream))
                {
                    DataSet dataset = reader.AsDataSet(new ExcelDataSetConfiguration()
                    {
                        ConfigureDataTable = (_) => new ExcelDataTableConfiguration() { UseHeaderRow = true }
                    });
                    DataTable dataTable = dataset.Tables[0];
                    string columnHeader1 = dataTable.Columns[0].ColumnName;
                    string columnHeader2 = dataTable.Columns[1].ColumnName;
                    if (columnHeader1 == "Old Id" && columnHeader2 == "New Id")
                    {
                        for (int row = 0; row < dataTable.Rows.Count; row++)
                        {
                            oldIds.Add(dataTable.Rows[row][0].ToString());
                            newIds.Add(dataTable.Rows[row][1].ToString());
                        }
                    }
                    else
                    {
                        MessageBox.Show("Wrong excel format please put 1st columnHeader as \"Old Id\" and 2nd ColumnHeader as \"New Id\" ");
                        return;
                    }
                }
            }
            string newFileName = Path.Combine(Path.GetDirectoryName(file2DM), Path.GetFileNameWithoutExtension(file2DM) + "Modified" + Path.GetExtension(file2DM));

            using (var Filereader = new StreamReader(file2DM))
            using (var writer = new StreamWriter(newFileName))
            {
                string line;
                while ((line = Filereader.ReadLine()) != null)
                {
                    line = line.TrimStart();

                    if (line.StartsWith("MAT"))
                    {
                        string[] parts = line.Split(new char[] { ' ' }, 3, StringSplitOptions.RemoveEmptyEntries);
                        if (parts.Length >=2 && oldIds.Contains(parts[1]))
                        {
                            string materialId = parts[1];
                            int index = oldIds.IndexOf(materialId);

                            parts[1] = newIds[index];
                            line = $"MAT {parts[1]} {parts[2]}";
                        }
                    }
                    else if(line.StartsWith("E3T") || line.StartsWith("E4Q"))
                    {
                        string[] parts = line.Split(new char[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                        if(parts.Length>=5 && oldIds.Contains(parts[parts.Length-1]))
                        {
                            string materialId = parts[parts.Length-1];
                            int index = oldIds.IndexOf(materialId);

                            parts[parts.Length-1] = newIds[index];

                            line = string.Join(" ", parts);
                        }
                    }
                    writer.WriteLine(line);
                }
            }
            string smsFileOpen = @"C:\Program Files\SMS 13.1 64-bit\sms13_1.exe";

            ProcessStartInfo processStartInfo = new ProcessStartInfo
            {
                FileName = smsFileOpen,
                Arguments = $"\"{newFileName}\"",
                UseShellExecute = true
            };

            try
            {
                Process.Start(processStartInfo);
            }
            catch (Exception ex) 
            {
                MessageBox.Show($"Failed to start file in SMS {ex}");
            }
        }

        private void Browse_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Mesh File | *.2DM";
                ofd.Title = "Select the Mesh file";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    FilePath.Text = ofd.FileName;
                }

            }
        }


        private void Open_Click(object sender, EventArgs e)
        {
           ChangeMaterialId(FilePath.Text,ExcelFile.Text);
           Close();

        }

        private void Close_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void Browse_Excel_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Excel File | *.xlsx; *.xls; *.xlsm";
                ofd.Title = "Select Excel File";

                if(ofd.ShowDialog() == DialogResult.OK)
                {
                    ExcelFile.Text = ofd.FileName;
                }
            }
        }

        private void ExcelFile_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
