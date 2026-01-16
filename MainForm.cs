using HalconDotNet;
using Microsoft.ML.OnnxRuntime;
using Microsoft.ML.OnnxRuntime.Tensors;
using System.Diagnostics;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace HalconDeepLearning
{
    public partial class MainForm : Form
    {
        private HTuple DLDeviceHandles, DeepOcrHandle;
        private HObject searchImage;

        private HDrawingObject drawingObject;
        private int selectedIndex;
        private string detectionDevice, recognitionDevice;
        private List<string> filePaths;
        private ModelInference model;
        private HDevEngine engine = new HDevEngine();
        public MainForm()
        {
            InitializeComponent();
            //model = new ModelInference("Models/okng_model_dynamic_batch.onnx");
            model = new ModelInference("Models/okng_model_v1.onnx");
            engine.SetProcedurePath("HalconFiles/");
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            DLDeviceHandles = QueryDeepLearningDevices();
            List<DeviceInformation> deviceInfos = GetDeepLearningDeviceInfo(DLDeviceHandles);
            dataGridViewDevices.DataSource = deviceInfos;
            List<string> devices = new List<string>();
            foreach (DeviceInformation deviceInfo in deviceInfos)
            {
                string name = deviceInfo.DeviceName + " : " + deviceInfo.DeviceType + " : " + deviceInfo.Interface;
                devices.Add(name);
            }
            comboBoxDevices.DataSource = devices;
        }
        private HTuple QueryDeepLearningDevices()
        {
            List<string> paramNames = ["ai_accelerator_interface", "ai_accelerator_interface", "runtime", "runtime"];
            List<string> paramValues = ["tensorrt", "openvino", "gpu", "cpu"];
            HTuple dLDeviceHandles = new HTuple(), dLDeviceHandle;
            for (int i = 0; i < paramNames.Count; i++)
            {
                HOperatorSet.QueryAvailableDlDevices(paramNames[i], paramValues[i], out dLDeviceHandle);
                dLDeviceHandles.Append(dLDeviceHandle);
            }

            return dLDeviceHandles;
        }
        private List<DeviceInformation> GetDeepLearningDeviceInfo(HTuple deviceHandles)
        {
            List<DeviceInformation> infos = new List<DeviceInformation>();

            for (int i = 0; i < deviceHandles.Length; i++)
            {
                HTuple name, type, aiAcceleratorInterface, castPrecisions, calibrationPrecisions;
                HOperatorSet.GetDlDeviceParam(deviceHandles[i], "name", out name);
                HOperatorSet.GetDlDeviceParam(deviceHandles[i], "type", out type);
                HOperatorSet.GetDlDeviceParam(deviceHandles[i], "ai_accelerator_interface", out aiAcceleratorInterface);
                HOperatorSet.GetDlDeviceParam(deviceHandles[i], "cast_precisions", out castPrecisions);
                if (castPrecisions.Length == 0) castPrecisions.Append("null");
                //HOperatorSet.GetDlDeviceParam(deviceHandles[i], "calibration_precisions", out calibrationPrecisions);
                //if (calibrationPrecisions.Length == 0) calibrationPrecisions.Append("null");

                DeviceInformation info = new DeviceInformation()
                {
                    DeviceName = (string)name,
                    DeviceType = (string)type,
                    Interface = (string)aiAcceleratorInterface,
                    CastPrecisions = (string)castPrecisions,
                    //CalibrationPrecisions = (string)calibrationPrecisions
                };
                infos.Add(info);
            }
            return infos;
        }
        private class DeviceInformation()
        {
            public string DeviceName { get; set; }
            public string DeviceType { get; set; }
            public string Interface { get; set; }
            public string CastPrecisions { get; set; }
            //public string CalibrationPrecisions { get; set;}
        }

        private void buttonCreate_Click(object sender, EventArgs e)
        {
            if (DeepOcrHandle == null)
            {
                HOperatorSet.CreateDeepOcr("mode", "auto", out DeepOcrHandle);
                selectedIndex = comboBoxDevices.SelectedIndex;
                HOperatorSet.SetDeepOcrParam(DeepOcrHandle, "device", DLDeviceHandles[selectedIndex]);
                MessageBox.Show("Deep OCR model is created.", "Notification");
            }
            else MessageBox.Show("Deep OCR model already existed.", "Notification");
            GetCurrentDevice();
        }
        private void buttonChange_Click(object sender, EventArgs e)
        {
            int newIndex = comboBoxDevices.SelectedIndex;
            if (newIndex == selectedIndex)
            {
                return;
            }
            else
            {
                selectedIndex = newIndex;
                HOperatorSet.SetDeepOcrParam(DeepOcrHandle, "device", DLDeviceHandles[selectedIndex]);
                MessageBox.Show("Change device successful.", "Notification");
            }
            GetCurrentDevice();
        }
        private void buttonClear_Click(object sender, EventArgs e)
        {
            DeepOcrHandle.ClearHandle();
            DeepOcrHandle = null;
        }
        private HObject GetROI()
        {
            double row1, col1, row2, col2;
            row1 = (double)drawingObject.GetDrawingObjectParams("row1");
            col1 = (double)drawingObject.GetDrawingObjectParams("column1");
            row2 = (double)drawingObject.GetDrawingObjectParams("row2");
            col2 = (double)drawingObject.GetDrawingObjectParams("column2");
            HObject ROI;
            HOperatorSet.GenRectangle1(out ROI, row1, col1, row2, col2);
            return ROI;
        }
        private void buttonApply_Click(object sender, EventArgs e)
        {
            HObject ROI = GetROI();

            HObject imageReduced, imagePart;
            HOperatorSet.ReduceDomain(searchImage, ROI, out imageReduced);
            HOperatorSet.CropDomain(imageReduced, out imagePart);

            Stopwatch sw = new Stopwatch();
            sw.Start();

            string result = ApplyDeepOCR(imagePart);

            sw.Stop();
            if (result != null) DisplayOCRResult(result, sw.ElapsedMilliseconds);
            imageReduced.Dispose();
            imagePart.Dispose();
            ROI.Dispose();

        }
        private void buttonBrowse_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                InitialDirectory = Path.GetDirectoryName(System.Windows.Forms.Application.ExecutablePath),
                Title = "Select inspect image",
                CheckFileExists = true,
                CheckPathExists = true,

                DefaultExt = "*.JPG",
                Filter = "Images (*.BMP;*.JPG;*.GIF)|*.BMP;*.JPG;*.JPEG;*.GIF;*.IMA;*.TIF;*.TIFF;*.JP2;*.JXR;*.PCX;*.RAS;*.XWD;*.PBM;*.PNM;*.PGM;*.PPM|" +
                            "All files (*.*)|*.*",
                FilterIndex = 2,
                RestoreDirectory = true,
                ReadOnlyChecked = true,
                ShowReadOnly = true
            };
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                string filePath = openFileDialog.FileName;

                searchImage = new HObject();
                HOperatorSet.ReadImage(out searchImage, filePath);

                hSmartWindowControl.HalconWindow.ClearWindow();
                if (searchImage != null)
                {
                    int width, height;
                    HImage modelImage = new HImage(searchImage);
                    modelImage.GetImageSize(out width, out height);
                    modelImage.Dispose();
                    hSmartWindowControl.HImagePart = new Rectangle(0, 0, width, height);
                    hSmartWindowControl.HalconWindow.SetPart(0, 0, height - 1, width - 1);
                    hSmartWindowControl.HalconWindow.DispObj(searchImage);
                }
                DrawInspectionROI(hSmartWindowControl);
            }
        }
        private void DrawInspectionROI(HSmartWindowControl windowControls)
        {
            if (drawingObject != null)
            {
                windowControls.HalconWindow.DetachDrawingObjectFromWindow(drawingObject);
                drawingObject.ClearDrawingObject();
            }
            drawingObject = HDrawingObject.CreateDrawingObject(HDrawingObject.HDrawingObjectType.RECTANGLE1, 300, 200, 400, 500);
            drawingObject.SetDrawingObjectParams("color", "red");
            windowControls.HalconWindow.AttachDrawingObjectToWindow(drawingObject);
        }
        private string ApplyDeepOCR(HObject imagePart)
        {
            if (DeepOcrHandle != null)
            {
                HTuple deepOcrResults;
                HOperatorSet.ApplyDeepOcr(imagePart, DeepOcrHandle, "auto", out deepOcrResults);
                HTuple words, word;
                HOperatorSet.GetDictTuple(deepOcrResults, "words", out words);
                HOperatorSet.GetDictTuple(words, "word", out word);
                string result = word.TupleJoin(" ");
                deepOcrResults.Dispose();
                return result;
            }
            else
            {
                MessageBox.Show("You did not create deep OCR model.", "Notification");
                return null;
            }
        }
        private void DisplayOCRResult(string result, long time)
        {
            richTextBoxResult.SelectionColor = Color.Black;
            richTextBoxResult.SelectedText = "Result: " + result + "\n";
            richTextBoxResult.SelectionColor = Color.Red;
            richTextBoxResult.SelectedText = "Device: " + detectionDevice + ". Execute time: " + time + " ms" + "\n" + "\n";
        }
        private void GetCurrentDevice()
        {
            HTuple detectionDeviceHandle, recognitionDeviceHandle;
            HOperatorSet.GetDeepOcrParam(DeepOcrHandle, "detection_device", out detectionDeviceHandle);
            HOperatorSet.GetDeepOcrParam(DeepOcrHandle, "recognition_device", out recognitionDeviceHandle);

            HTuple name, type, aiAcceleratorInterface;

            HOperatorSet.GetDlDeviceParam(detectionDeviceHandle, "name", out name);
            HOperatorSet.GetDlDeviceParam(detectionDeviceHandle, "type", out type);
            HOperatorSet.GetDlDeviceParam(detectionDeviceHandle, "ai_accelerator_interface", out aiAcceleratorInterface);
            detectionDevice = (string)name + " ~ " + (string)type + " ~ " + (string)aiAcceleratorInterface;

            HOperatorSet.GetDlDeviceParam(recognitionDeviceHandle, "name", out name);
            HOperatorSet.GetDlDeviceParam(recognitionDeviceHandle, "type", out type);
            HOperatorSet.GetDlDeviceParam(recognitionDeviceHandle, "ai_accelerator_interface", out aiAcceleratorInterface);
            recognitionDevice = (string)name + " ~ " + (string)type + " ~ " + (string)aiAcceleratorInterface;

            labelCurrentDevice.Text = $"Current devices: detection device: {detectionDevice}, recognition device: {recognitionDevice}.";

        }

        private void buttonClearResult_Click(object sender, EventArgs e)
        {
            richTextBoxResult.Clear();
        }

        private void buttonBrowseImage_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                InitialDirectory = Path.GetDirectoryName(System.Windows.Forms.Application.ExecutablePath),
                Title = "Select inspect image",
                CheckFileExists = true,
                CheckPathExists = true,

                DefaultExt = "*.JPG",
                Filter = "Images (*.BMP;*.JPG;*.GIF)|*.BMP;*.JPG;*.JPEG;*.GIF;*.IMA;*.TIF;*.TIFF;*.JP2;*.JXR;*.PCX;*.RAS;*.XWD;*.PBM;*.PNM;*.PGM;*.PPM|" +
                            "All files (*.*)|*.*",
                FilterIndex = 2,
                RestoreDirectory = true,
                ReadOnlyChecked = true,
                ShowReadOnly = true
            };
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                pictureBox1.Image = Image.FromFile(openFileDialog.FileName);
                pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            }
        }

        private void buttonRun_Click(object sender, EventArgs e)
        {
            Stopwatch sw = new Stopwatch();
            sw.Start();
            // Chuẩn bị input data
            float[] inputData = PrepareInputDataFromPictureBox(pictureBox1); // Hàm của bạn
            int[] inputShape = new int[] { 1, 32, 32, 1 }; // Thay đổi theo model

            // Predict
            float[] result = model.Predict(inputData, inputShape);
            string output = string.Join(", ", result);
            // Xử lý kết quả
            int predictedClass = Array.IndexOf(result, result.Max());
            string confidence = result[predictedClass].ToString("F5");
            if (predictedClass > 0)
            {
                labelResult.ForeColor = Color.Green;
                labelResult.Text = "OK";
            }
            else
            {
                labelResult.ForeColor = Color.Red;
                labelResult.Text = "NG";
            }
            sw.Stop();
            richTextBox1.AppendText($"Inference time: {sw.ElapsedMilliseconds} ms. Confidence: {confidence}. Output: {output} \n");
        }

        private float[] PrepareInputDataFromPictureBox(PictureBox pictureBox)
        {
            Bitmap bitmap = new Bitmap(pictureBox.Image, 32, 32);
            Bitmap grayImage = ConvertToGrayscale(bitmap);

            // Cách nhanh hơn: dùng LockBits
            float[] inputData = new float[1 * 1 * 32 * 32];

            BitmapData bmpData = grayImage.LockBits(
                new Rectangle(0, 0, 32, 32),
                ImageLockMode.ReadOnly,
                PixelFormat.Format24bppRgb
            );

            unsafe
            {
                byte* ptr = (byte*)bmpData.Scan0;
                int bytes = Math.Abs(bmpData.Stride) * grayImage.Height;

                int index = 0;
                for (int y = 0; y < 32; y++)
                {
                    for (int x = 0; x < 32; x++)
                    {
                        int position = y * bmpData.Stride + x * 3;
                        byte grayValue = ptr[position]; // R, G, B đều giống nhau trong grayscale

                        // Normalize [0, 1]
                        inputData[index++] = grayValue / 255.0f;
                    }
                }
            }

            grayImage.UnlockBits(bmpData);
            grayImage.Dispose();
            bitmap.Dispose();

            return inputData;
        }
        private Bitmap ConvertToGrayscale(Bitmap original)
        {
            Bitmap grayscale = new Bitmap(original.Width, original.Height);

            for (int y = 0; y < original.Height; y++)
            {
                for (int x = 0; x < original.Width; x++)
                {
                    Color pixel = original.GetPixel(x, y);

                    // Công thức grayscale chuẩn
                    int gray = (int)(pixel.R * 0.299 + pixel.G * 0.587 + pixel.B * 0.114);

                    Color grayColor = Color.FromArgb(gray, gray, gray);
                    grayscale.SetPixel(x, y, grayColor);
                }
            }

            return grayscale;
        }
        public static void SaveFloatArrayAsImage(float[] imageData, int width, int height, string savePath)
        {
            if (imageData.Length != width * height)
                throw new ArgumentException("Image data size does not match width*height.");

            using (Bitmap bmp = new Bitmap(width, height, PixelFormat.Format8bppIndexed))
            {
                // Thiết lập bảng màu grayscale
                ColorPalette palette = bmp.Palette;
                for (int i = 0; i < 256; i++)
                    palette.Entries[i] = Color.FromArgb(i, i, i);
                bmp.Palette = palette;

                // Khóa vùng nhớ bitmap
                BitmapData data = bmp.LockBits(
                    new Rectangle(0, 0, width, height),
                    ImageLockMode.WriteOnly,
                    PixelFormat.Format8bppIndexed);

                unsafe
                {
                    byte* ptr = (byte*)data.Scan0;
                    for (int y = 0; y < height; y++)
                    {
                        for (int x = 0; x < width; x++)
                        {
                            int idx = y * width + x;
                            float val = imageData[idx];

                            // Chuẩn hóa [0,1] → [0,255]
                            val = Math.Clamp(val, 0f, 1f) * 255f;
                            ptr[y * data.Stride + x] = (byte)val;
                        }
                    }
                }

                bmp.UnlockBits(data);
                bmp.Save(savePath, ImageFormat.Png);
            }
        }
        private void buttonBrowseNew_Click(object sender, EventArgs e)
        {
            searchImage?.Dispose();
            //drawingObject?.Dispose();

            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                InitialDirectory = Path.GetDirectoryName(System.Windows.Forms.Application.ExecutablePath),
                Title = "Select inspect image",
                CheckFileExists = true,
                CheckPathExists = true,

                DefaultExt = "*.JPG",
                Filter = "Images (*.BMP;*.JPG;*.GIF)|*.BMP;*.JPG;*.JPEG;*.GIF;*.IMA;*.TIF;*.TIFF;*.JP2;*.JXR;*.PCX;*.RAS;*.XWD;*.PBM;*.PNM;*.PGM;*.PPM|" +
                            "All files (*.*)|*.*",
                FilterIndex = 2,
                RestoreDirectory = true,
                ReadOnlyChecked = true,
                ShowReadOnly = true
            };
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                string filePath = openFileDialog.FileName;
                searchImage = new HObject();
                HOperatorSet.ReadImage(out searchImage, filePath);

                hSmartWindowControlBatch.HalconWindow.ClearWindow();
                if (searchImage != null)
                {
                    int width, height;
                    HImage modelImage = new HImage(searchImage);
                    modelImage.GetImageSize(out width, out height);
                    modelImage.Dispose();
                    hSmartWindowControlBatch.HImagePart = new Rectangle(0, 0, width, height);
                    hSmartWindowControlBatch.HalconWindow.SetPart(0, 0, height - 1, width - 1);
                    hSmartWindowControlBatch.HalconWindow.DispObj(searchImage);
                }
                DrawInspectionROI(hSmartWindowControlBatch);
            }
        }
        public static float[] ImagePointerToFloatArray(HTuple pointer, int w, int h)
        {
            int size = w * h;

            // 2️⃣ Copy dữ liệu từ bộ nhớ Halcon
            byte[] buffer = new byte[size];
            Marshal.Copy((IntPtr)pointer.L, buffer, 0, size);

            // 3️⃣ Chuyển byte → float
            float[] floatArray = new float[size];
            for (int i = 0; i < size; i++)
                floatArray[i] = buffer[i] / 255.0f; // chuẩn hóa [0,1]

            return floatArray;
        }
        public static float[] HObjectToFloatArray(HObject image)
        {
            // 1️⃣ Lấy thông tin ảnh
            HTuple pointer, type, width, height;
            HOperatorSet.GetImagePointer1(image, out pointer, out type, out width, out height);

            int w = width.I;
            int h = height.I;
            int size = w * h;

            // 2️⃣ Copy dữ liệu từ bộ nhớ Halcon
            byte[] buffer = new byte[size];
            Marshal.Copy((IntPtr)pointer.L, buffer, 0, size);

            // 3️⃣ Chuyển byte → float
            float[] floatArray = new float[size];
            for (int i = 0; i < size; i++)
                floatArray[i] = buffer[i] / 255f; // chuẩn hóa [0,1]

            return floatArray;
        }
        private void buttonRunProcess_Click(object sender, EventArgs e)
        {
            if (searchImage == null || drawingObject == null)
            {
                MessageBox.Show("You have not loaded an image.", "Notification");
                return;
            }
            Stopwatch sw = new Stopwatch();
            sw.Start();
            HObject roi = GetROI();
            HDevProcedure procedure = new HDevProcedure("segment_digits");
            HDevProcedureCall call = new HDevProcedureCall(procedure);
            call.SetInputIconicParamObject("Image", searchImage);
            call.SetInputIconicParamObject("ROI", roi);
            call.Execute();
            HObject digitObjects = call.GetOutputIconicParamObject("DigitObjects");
            HObject images = call.GetOutputIconicParamObject("Images");
            //HTuple pointers = call.GetOutputCtrlParamTuple("Pointers");

            HTuple batchSize;
            HOperatorSet.CountObj(digitObjects, out batchSize);
            int width = 32, height = 32;
            float[] batchData = new float[batchSize * width * height];
            List<float[]> inputList = new List<float[]>();
            for (int i = 0; i < batchSize; i++)
            {
                HOperatorSet.SelectObj(images, out HObject imgObj, i + 1);
                float[] imgData = HObjectToFloatArray(imgObj);
                //SaveFloatArrayAsImage(imgData, width, height, $"Images/temp_extracted_digit_{i+1}.png");
                inputList.Add(imgData);
            }

            int[] inputShape = new int[] { 1, width, height, 1 }; // Thay đổi theo model
            (int[] labels, float[][] probs) = model.PredictBatchLabel(inputList, batchSize, inputShape);
            sw.Stop();
            MessageBox.Show("Inference completed for batch size: " + batchSize + $" in {sw.ElapsedMilliseconds} ms", "Notification");
            richTextBox2.Clear();
            for (int i = 0; i < batchSize; i++)
            {
                if (labels[i] > 0)
                {
                    hSmartWindowControlBatch.HalconWindow.SetColor("green");
                    HOperatorSet.DispObj(digitObjects.SelectObj(i + 1), hSmartWindowControlBatch.HalconWindow);
                }
                else
                {
                    hSmartWindowControlBatch.HalconWindow.SetColor("red");
                    HOperatorSet.DispObj(digitObjects.SelectObj(i + 1), hSmartWindowControlBatch.HalconWindow);
                }
                string confidenceStr = ConfidentToString(probs[i]);
                richTextBox2.AppendText("Digit " + (i + 1) + ": " + ((labels[i] == 1) ? "OK" : "NG") + ". Confidence: " + confidenceStr + " \n");
            }
            roi.Dispose();
            procedure.Dispose();
            call.Dispose();
            images.Dispose();
            digitObjects.Dispose();
            batchSize.Dispose();
        }
        private string ConfidentToString(float[] probabilities)
        {
            return string.Join(", ", probabilities.Select(p => p.ToString("F5")));
        }
        private void hSmartWindowControl_Load(object sender, EventArgs e)
        {
            hSmartWindowControlBatch.MouseWheel += hSmartWindowControlBatch.HSmartWindowControl_MouseWheel;
        }
        static readonly string[] ImageExtensions = new[] { ".jpg", ".jpeg", ".png", ".bmp", ".gif", ".tiff", ".webp" };

        static bool IsImageFileByExtension(string path)
        {
            var ext = Path.GetExtension(path)?.ToLowerInvariant();
            return ImageExtensions.Contains(ext);
        }

        private void buttonBrowseFolder_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog folderDialog = new FolderBrowserDialog
            {
                Description = "Select folder containing images",
                ShowNewFolderButton = false
            };
            if (folderDialog.ShowDialog() == DialogResult.OK)
            {
                string selectedPath = folderDialog.SelectedPath;
                labelFolderPath.Text = selectedPath;
                filePaths = Directory.GetFiles(selectedPath, "*.*", SearchOption.TopDirectoryOnly)
                        .Where(IsImageFileByExtension)
                        .ToList();
                labelNumImages.Text = $"{filePaths.Count}";
                
            }
        }
        private float[] PrepareInputDataFromImagePath(string imagePath)
        {
            // Đọc ảnh từ file
            using (Bitmap original = new Bitmap(imagePath))
            {
                // Resize về 32x32
                using (Bitmap resized = new Bitmap(original, 32, 32))
                {
                    // Chuyển sang grayscale
                    using (Bitmap grayImage = ConvertToGrayscale(resized))
                    {
                        float[] inputData = new float[1 * 1 * 32 * 32];

                        // LockBits để truy cập pixel nhanh
                        BitmapData bmpData = grayImage.LockBits(
                            new Rectangle(0, 0, 32, 32),
                            ImageLockMode.ReadOnly,
                            PixelFormat.Format24bppRgb
                        );

                        unsafe
                        {
                            byte* ptr = (byte*)bmpData.Scan0;
                            int index = 0;

                            for (int y = 0; y < 32; y++)
                            {
                                for (int x = 0; x < 32; x++)
                                {
                                    int position = y * bmpData.Stride + x * 3;
                                    byte grayValue = ptr[position]; // R=G=B
                                    inputData[index++] = grayValue / 255.0f; // normalize [0,1]
                                }
                            }
                        }

                        grayImage.UnlockBits(bmpData);
                        return inputData;
                    }
                }
            }
        }

        private void buttonCheck_Click(object sender, EventArgs e)
        {
            flowLayoutPanelWrongClass.Controls.Clear();
            toolStripProgressBar1.Value = 0;
            toolStripProgressBar1.Maximum = filePaths.Count;
            int trustLabel = 1;
            if (radioButtonOK.Checked) trustLabel = 1;
            else if (radioButtonNG.Checked) trustLabel = 0;
            foreach (var f in filePaths)
            {
                float[] inputData = PrepareInputDataFromImagePath(f); // Hàm của bạn
                int[] inputShape = new int[] { 1, 32, 32, 1 }; // Thay đổi theo model

                // Predict
                float[] result = model.Predict(inputData, inputShape);
                string output = string.Join(", ", result);
                // Xử lý kết quả
                int predictedClass = Array.IndexOf(result, result.Max());
                if (predictedClass != trustLabel)
                {
                    AddImageToFlowLayout(f);
                }
                toolStripProgressBar1.Value += 1;
                Application.DoEvents();
            }
            MessageBox.Show("Processing completed.", "Notification");
        }
        private void AddImageToFlowLayout(string imagePath)
        {
            // Tạo panel con cho mỗi ảnh (để chứa PictureBox + Label)
            Panel itemPanel = new Panel();
            itemPanel.Width = 120;
            itemPanel.Height = 140;
            itemPanel.Margin = new Padding(5);
            itemPanel.BorderStyle = BorderStyle.FixedSingle;

            // Tạo PictureBox hiển thị ảnh
            PictureBox pic = new PictureBox();
            pic.Size = new Size(100, 100);
            pic.SizeMode = PictureBoxSizeMode.Zoom;
            pic.Image = Image.FromFile(imagePath);
            pic.Cursor = Cursors.Hand;
            pic.Tag = imagePath; // lưu lại đường dẫn ảnh để dùng khi click

            // Sự kiện click để xem chi tiết hoặc xử lý
            pic.Click += (s, e) =>
            {
                MessageBox.Show("Đường dẫn ảnh: " + pic.Tag);
            };

            // Label hiển thị tên file
            Label lbl = new Label();
            lbl.Text = Path.GetFileName(imagePath);
            lbl.TextAlign = ContentAlignment.MiddleCenter;
            lbl.Dock = DockStyle.Bottom;
            lbl.AutoSize = false;
            lbl.Height = 30;

            // Thêm PictureBox và Label vào panel con
            itemPanel.Controls.Add(pic);
            itemPanel.Controls.Add(lbl);

            // Đặt vị trí PictureBox
            pic.Location = new Point((itemPanel.Width - pic.Width) / 2, 5);

            // Thêm panel con vào FlowLayoutPanel
            flowLayoutPanelWrongClass.Controls.Add(itemPanel);
        }
    }

    public class ModelInference
    {
        private InferenceSession session;

        public ModelInference(string modelPath)
        {
            session = new InferenceSession(modelPath);
        }

        public float[] Predict(float[] inputData, int[] inputShape)
        {
            // Tạo input tensor
            var inputTensor = new DenseTensor<float>(inputData, inputShape);

            // Tạo input container
            var inputs = new List<NamedOnnxValue>
            {
            NamedOnnxValue.CreateFromTensor("x", inputTensor)
            };

            // Chạy inference
            using (var results = session.Run(inputs))
            {
                var output = results.First().AsEnumerable<float>().ToArray();
                return output;
            }
        }
        // ⚙️ Hàm predict theo batch (mới thêm)
        public float[][] PredictBatch(List<float[]> batchInputs, int batchSize, int[] singleInputShape)
        {
            // Ví dụ singleInputShape = [1, 1, 32, 32] => ta sửa thành [batch, 1, 32, 32]
            if (singleInputShape.Length < 2)
                throw new ArgumentException("Input shape must have at least 2 dimensions.");

            int[] batchShape = (int[])singleInputShape.Clone();
            batchShape[0] = batchSize;  // thay batch dimension

            int singleSize = 1;
            for (int i = 1; i < singleInputShape.Length; i++)
                singleSize *= singleInputShape[i];

            // Nối tất cả ảnh thành 1 mảng lớn
            float[] batchData = new float[batchSize * singleSize];
            for (int i = 0; i < batchSize; i++)
            {
                Array.Copy(batchInputs[i], 0, batchData, i * singleSize, singleSize);
            }

            var inputTensor = new DenseTensor<float>(batchData, batchShape);
            var inputs = new List<NamedOnnxValue>
            {
                NamedOnnxValue.CreateFromTensor("x", inputTensor)
            };

            using var results = session.Run(inputs);
            var outputTensor = results.First().AsTensor<float>();
            var dims = outputTensor.Dimensions;                // ReadOnlySpan<int> hoặc int[]
            int numOutputs = dims[dims.Length - 1];

            // Chuyển kết quả tensor → mảng 2D [batch][num_class]
            float[][] outputs = new float[batchSize][];
            for (int i = 0; i < batchSize; i++)
            {
                outputs[i] = new float[numOutputs];
                for (int j = 0; j < numOutputs; j++)
                {
                    outputs[i][j] = outputTensor[i, j];
                }
            }
            return outputs;
        }

        // ⚙️ Trả về label (class có xác suất cao nhất)
        public (int[], float[][]) PredictBatchLabel(List<float[]> batchInputs, int batchSize, int[] singleInputShape)
        {
            var probs = PredictBatch(batchInputs, batchSize, singleInputShape);

            int[] labels = new int[batchSize];
            for (int i = 0; i < batchSize; i++)
            {
                labels[i] = Array.IndexOf(probs[i], probs[i].Max());
            }
            return (labels, probs);
        }

        public void Dispose()
        {
            session?.Dispose();
        }
    }
}
