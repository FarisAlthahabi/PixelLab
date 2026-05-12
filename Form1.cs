using Emgu.CV;
using Emgu.CV.CvEnum;
using Emgu.CV.Dnn;
using Emgu.CV.Structure;
using MathNet.Numerics;
using NAudio.Gui;
using NAudio.Wave;
using OxyPlot;
using OxyPlot.Series;
using OxyPlot.WindowsForms;
using System;
using System.CodeDom;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ImageFormat = System.Drawing.Imaging.ImageFormat;

namespace PlixelLab
{
    public partial class Form1 : Form
    {

        [DllImport("kernel32.dll")]
        private static extern bool AllocConsole();

        private string currentImagePath = "";
        private PictureBox pictureBox;
        private Button btnOpen;
        private ComboBox comboColor;
        private Mat originalImage;
        private Button btnSave;
        private Button btnInfo;


        public Form1()
        {
            AllocConsole();
            InitializeComponent();

            InitializeWorkspace();

        }

        private void InitializeWorkspace()
        {
            // Form settings
            this.Text = "PlixelLab";
            this.Width = 700;
            this.Height = 500;

            // Open button
            btnOpen = new Button();
            btnOpen.BackColor = Color.Blue;
            btnOpen.Text = "Open Image";
            btnOpen.Dock = DockStyle.Top;
            btnOpen.Height = 40;
            btnOpen.Click += BtnOpen_Click;

            // Color systems ComboBox
            comboColor = new ComboBox();
            comboColor.Dock = DockStyle.Right;
            comboColor.Height = 35;

            comboColor.Items.Add("Original");
            comboColor.Items.Add("RGB");
            comboColor.Items.Add("HSV");
            comboColor.Items.Add("YUV");
            comboColor.Items.Add("LAB");
            comboColor.Items.Add("YCbCr");
            comboColor.Items.Add("CMYK");

            comboColor.SelectedIndexChanged += ComboColor_SelectedIndexChanged;

            // PictureBox workspace
            pictureBox = new PictureBox();
            pictureBox.Dock = DockStyle.Fill;
            pictureBox.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox.BorderStyle = BorderStyle.FixedSingle;
            pictureBox.AllowDrop = true;

            // Drag & Drop events
            pictureBox.DragEnter += PictureBox_DragEnter;
            pictureBox.DragDrop += PictureBox_DragDrop;


            // Save button
            btnSave = new Button();
            btnSave.Text = "Save Image";
            btnSave.BackColor = Color.Green;
            btnSave.Dock = DockStyle.Top;
            btnSave.Height = 40;
            btnSave.Click += BtnSave_Click;

            btnInfo = new Button();
            btnInfo.Text = "Image Info";
            btnInfo.BackColor = Color.Purple;
            btnInfo.ForeColor = Color.White;
            btnInfo.Dock = DockStyle.Top;
            btnInfo.Height = 40;
            btnInfo.Click += BtnInfo_Click;

            // Add controls
            this.Controls.Add(pictureBox);
            this.Controls.Add(comboColor);
            this.Controls.Add(btnSave);
            this.Controls.Add(btnInfo);
            this.Controls.Add(btnOpen);

        }

        // Open image from desktop/files
        private void BtnOpen_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                LoadImage(dialog.FileName);
            }
        }

        // Allow drag
        private void PictureBox_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                e.Effect = DragDropEffects.Copy;
            }
        }

        // Handle drop
        private void PictureBox_DragDrop(object sender, DragEventArgs e)
        {
            string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);

            if (files.Length > 0)
            {
                LoadImage(files[0]);
            }
        }

        // Load image into workspace
        private void LoadImage(string path)
        {
            try
            {
                originalImage = CvInvoke.Imread(path);
                pictureBox.Image = originalImage.ToBitmap();
                currentImagePath = path;
                Console.WriteLine("Loaded: " + path);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void ComboColor_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (originalImage == null)
                return;
            string mode = comboColor.SelectedItem.ToString();
            Mat converted = new Mat();

            switch (mode)
            {
                case "Original":
                    pictureBox.Image = originalImage.ToBitmap();
                    Console.WriteLine("Restored original image");
                    return;
                case "RGB":
                    CvInvoke.CvtColor(originalImage, converted, ColorConversion.Bgr2Rgb);
                    break;
                case "HSV":
                    CvInvoke.CvtColor(originalImage, converted, ColorConversion.Bgr2Hsv);
                    break;
                case "YUV":
                    CvInvoke.CvtColor(originalImage, converted, ColorConversion.Bgr2Yuv);
                    break;
                case "LAB":
                    CvInvoke.CvtColor(originalImage, converted, ColorConversion.Bgr2Lab);
                    break;
                case "YCbCr":
                    CvInvoke.CvtColor(originalImage, converted, ColorConversion.Bgr2YCrCb);
                    break;
                case "CMYK":
                    Bitmap bmp = originalImage.ToBitmap();
                    Bitmap cmykPreview = new Bitmap(bmp.Width, bmp.Height);

                    for (int y = 0; y < bmp.Height; y++)
                    {
                        for (int x = 0; x < bmp.Width; x++)
                        {
                            Color pixel = bmp.GetPixel(x, y);

                            // Normalize RGB
                            double r = pixel.R / 255.0;
                            double g = pixel.G / 255.0;
                            double b = pixel.B / 255.0;

                            // CMYK formula
                            double k = 1 - Math.Max(r, Math.Max(g, b));

                            double c = 0, m = 0, yy = 0;

                            if (k < 1.0)
                            {
                                c = (1 - r - k) / (1 - k);
                                m = (1 - g - k) / (1 - k);
                                yy = (1 - b - k) / (1 - k);
                            }

                            // Convert to displayable RGB preview (NOT real CMYK image)
                            int R = (int)((1 - c) * 255);
                            int G = (int)((1 - m) * 255);
                            int B = (int)((1 - yy) * 255);

                            cmykPreview.SetPixel(x, y, Color.FromArgb(R, G, B));
                        }
                    }

                    pictureBox.Image = cmykPreview;
                    return;
            }

            pictureBox.Image = converted.ToBitmap();
            Console.WriteLine("Converted to: " + mode);
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (pictureBox.Image == null)
                return;

            SaveFileDialog dialog = new SaveFileDialog();

            dialog.Filter =
                "PNG Image|*.png|" +
                "JPEG Image|*.jpg|" +
                "Bitmap Image|*.bmp";

            dialog.Title = "Save Image";

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    ImageFormat format = ImageFormat.Png;

                    string ext = System.IO.Path.GetExtension(dialog.FileName).ToLower();

                    switch (ext)
                    {
                        case ".jpg":
                        case ".jpeg":
                            format = ImageFormat.Jpeg;
                            break;

                        case ".bmp":
                            format = ImageFormat.Bmp;
                            break;

                        case ".png":
                            format = ImageFormat.Png;
                            break;
                    }

                    pictureBox.Image.Save(dialog.FileName, format);

                    MessageBox.Show("Image saved successfully.");
                    Console.WriteLine("Saved: " + dialog.FileName);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void BtnInfo_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentImagePath))
            {
                MessageBox.Show("No image loaded.");
                return;
            }

            UpdateImageInfo(currentImagePath);
        }

        private void UpdateImageInfo(string path)
        {
            try
            {
                FileInfo file = new FileInfo(path);

                using (Image img = Image.FromFile(path))
                {
                    string info =
                        "Name: " + file.Name + Environment.NewLine +
                        "Format: " + System.IO.Path.GetExtension(path).Replace(".", "").ToUpper() + Environment.NewLine +
                        "Size: " + (file.Length / 1024.0).ToString("0.00") + " KB" + Environment.NewLine +
                        "Resolution: " + img.Width + " x " + img.Height + Environment.NewLine +
                        "Created: " + file.CreationTime;

                    MessageBox.Show(
                        info,
                        "Image Information",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
