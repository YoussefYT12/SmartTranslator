using Microsoft.Win32;
using System.Diagnostics;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using Xceed.Document.NET;
using Xceed.Words.NET; 

namespace SmartTranslator
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly TranslationService _translationService;
        private readonly DatabaseHelper _dbHelper;

        public MainWindow()
        {
            InitializeComponent();

            _translationService = new TranslationService();
            _dbHelper = new DatabaseHelper();
            _translationService = new TranslationService();
            _dbHelper.InitializeDatabase();
        }



        private async void StartTranslation_Click(object sender, RoutedEventArgs e)
        {

            var selectedTag = ((ComboBoxItem)ComboLanguage.SelectedItem).Tag.ToString();
            string sourceLang = selectedTag.Split('-')[0];
            string targetLang = selectedTag.Split('-')[1];


            // 1. اختيار الملف من الجهاز
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Supported Files (*.docx;*.pdf)|*.docx;*.pdf";
            if (openFileDialog.ShowDialog() == true)
            {
                string filePath = openFileDialog.FileName;
                TxtStatus.Text = "جاري قراءة الملف...";

                // 2. قراءة النص من ملف الورد
                string fullText = "";
                if (filePath.EndsWith(".pdf"))
                {
                    TxtStatus.Text = "جاري استخراج النص من الـ PDF...";
                    // هننادي الميثود اللي حطيتها في الـ TranslationService
                    fullText = await _translationService.ExtractTextFromPdf(filePath);
                }
                else if (filePath.EndsWith(".docx"))
                {
                    TxtStatus.Text = "جاري قراءة ملف الـ Word...";
                    using (DocX document = DocX.Load(filePath))
                    {
                        fullText = document.Text;
                    }
                }

                // 3. تقسيم النص لقطع (كل 2000 حرف مثلاً)
                var chunks = _translationService.SplitTextIntoChunks(fullText, 2000);

                PrgStatus.Maximum = chunks.Count;
                StringBuilder translatedDocument = new StringBuilder();

                // 4. الـ Loop الكبير للترجمة
                for (int i = 0; i < chunks.Count; i++)
                {
                    TxtStatus.Text = $"  The text Translates {i + 1} from {chunks.Count}...";

                    var translated = await _translationService.TranslateAsync(chunks[i]);

                    // حفظ في الداتابيز عشان لو حصلت مشكلة
                    _dbHelper.SaveTranslation(i + 1, chunks[i], translated);

                    translatedDocument.AppendLine(translated);
                    PrgStatus.Value = i + 1;
                }

                // 5. حفظ النتيجة في ملف ورد جديد
                string outputPath = System.IO.Path.ChangeExtension(filePath, null) + "_Translated.docx";
                using (DocX outDoc = DocX.Create(outputPath))
                {
                    var p = outDoc.InsertParagraph(translatedDocument.ToString());
                    // لو بنترجم لعربي نخلي الاتجاه من اليمين للشمال
                    if (targetLang == "ar") p.Direction = Direction.RightToLeft;
                    outDoc.Save();
                }

                TxtStatus.Text = "Implemented! Open folder...";

                // السطر ده هو اللي بيخلي الويندوز يفتح الملف بالبرنامج الافتراضي (Word مثلاً)
                Process.Start(new ProcessStartInfo(outputPath) { UseShellExecute = true });
                // ------------------------

                MessageBox.Show("Implemented!");




            }
        }
    }
}
