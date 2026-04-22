using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD11_PresentationLayer
{
    public class clsUtilities
    {
        public static string GenerateGUID()
        {
            // Generate a new GUID
            Guid newGuid = Guid.NewGuid();

            // convert the GUID to a string
            return newGuid.ToString();
        }
        public static bool CreateFolderIfDoesNotExist(string FolderPath)
        {
            // Check if the folder exists
            if (!Directory.Exists(FolderPath))
            {
                try
                {
                    // If it doesn't exist, create the folder
                    Directory.CreateDirectory(FolderPath);
                    return true; // Folder created successfully
                }
                catch (Exception ex)
                {
                    // Log the exception or handle it as needed
                    MessageBox.Show($"Error creating folder: {ex.Message}");
                    return false;
                }
            }
            return true;
        }
        public static string ReplaceFileNameWithGUID(string sourceFile)
        {
            // Full file name. Change your file name
            string fileName = sourceFile;
            FileInfo fileInfo = new FileInfo(fileName); // لتحليل الملف المصدر واستخراج امتداده الأصلي
            string exti = fileInfo.Extension;
            return GenerateGUID() + exti;
        }
        public static bool CopyImageToProjectFolderImages(ref string sourceFile)
        {
            //This funciton will copy the image to the project images foldr after renaming it
            //with GUID with the same extention, then it will update the sourceFileName with the new name.

            string destinationFolder = @"C:\DVDL1-Photos\";

            if (!CreateFolderIfDoesNotExist(destinationFolder))
                return false;

            string destinationFile = destinationFolder + ReplaceFileNameWithGUID(sourceFile);

            try
            {
                File.Copy(sourceFile, destinationFile, true); // true to overwrite if exists
            }
            catch (IOException iox)
            {
                MessageBox.Show(iox.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            sourceFile = destinationFile; // Update the sourceFile with the new file name
            return true; // Return true if the copy was successful
        }

        public static void ConfigureGridAppearance(DataGridView dgv)
        {
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.BlueViolet;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 12, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        }

        public static int CountRows(DataGridView dgv)
        {
            return dgv.Rows.Count;
        }

        public static void DataGridViewCellClick(DataGridView dgv, DataGridViewCellEventArgs e)
        {
            // إعادة تعيين لون جميع رؤوس الأعمدة للون الافتراضي
            foreach (DataGridViewColumn col in dgv.Columns)
            {
                col.HeaderCell.Style.BackColor = Color.BlueViolet;
                col.HeaderCell.Style.ForeColor = Color.White;
            }

            // إذا كان هناك خلية حالية صالحة
            if (e.ColumnIndex >= 0)
            {
                // تلوين رأس العمود الذي حُددت إحدى خلاياه
                dgv.Columns[e.ColumnIndex].HeaderCell.Style.BackColor = Color.Yellow;
                dgv.Columns[e.ColumnIndex].HeaderCell.Style.ForeColor = Color.Black;
            }
        }
    }
}