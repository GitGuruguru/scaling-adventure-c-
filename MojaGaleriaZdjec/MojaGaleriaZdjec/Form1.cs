namespace MojaGaleriaZdjec
{
    public partial class FormMain : Form
    {
        //scierzka bazowa 
        private readonly string _basePath;
        private readonly string _currentAlbumPath;
        private readonly List<string> CurrentPhotos = new List<string>();
        public FormMain()
        {
            InitializeComponent();

            _basePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyPictures), "MojeZdjencia");
           
        }
        public void Form1_Load(object sender, EventArgs e)
        {
            InitializeBazeFolder();
            LoadAlbum();
        }

        public void InitializeBazeFolder()
        {
            if (!Directory.Exists(_basePath))
            {
                Directory.CreateDirectory(_basePath);
            }
        }
        public void LoadAlbum()
        {
            lstAlbums.Items.Clear();
            var albumdirectories = Directory.GetDirectories(_basePath);
            foreach (var directory in albumdirectories)
            {
                string folderName = Path.GetFileName(directory);
                lstAlbums.Items.Add(folderName);
            }

        }
        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnNewAlbum_Click(object sender, EventArgs e)
        {
            using (var form = new FormNewAlbum())
            {
                if (form.ShowDialog() != DialogResult.OK)
                {
                    return;
                }
                string name = form.name;

                if (string.IsNullOrWhiteSpace(name))
                {
                    MessageBox.Show("Nazwa Albumu nie mo¿e byæ pusta");
                    return;
                }

                string newAlbumPath = Path.Combine(_basePath, name);
                if (!Directory.Exists(newAlbumPath))
                {
                    Directory.CreateDirectory(newAlbumPath);
                }

                LoadAlbum();
                lstAlbums.SelectedItem = name;
            }

        }
        private void btnDeleteAlbum_Click(object sender, EventArgs e)
        {
            if (lstAlbums.SelectedItem != null)
            {
                var album = lstAlbums.SelectedItem;
                string albumPath = Path.Combine(_basePath, (string)album);
                var result = MessageBox.Show($"Czy na pewno chcecz usunancz album \"{album}\" wraz ze plikami?", "Podtwierdzenie", MessageBoxButtons.YesNo);
                if (result == DialogResult.Yes)
                {
                    Directory.Delete(albumPath);
                    LoadAlbum();
                    lstPhotos.Items.Clear();

                }
                return;
                
                MessageBox.Show("Zaznacz ");
            }
        }
    }
}