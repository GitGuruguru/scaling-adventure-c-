namespace MojaGaleriaZdjec
{
    partial class FormMain
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panelAlbums = new Panel();
            panelAlbumsList = new Panel();
            lstAlbums = new ListBox();
            panelAlbumsButtons = new Panel();
            btnDeleteAlbum = new Button();
            btnNewAlbum = new Button();
            panelPreview = new Panel();
            panelPreviewPhoto = new Panel();
            picPreview = new PictureBox();
            panelPreviewButtons = new Panel();
            chkLoopSlideshow = new CheckBox();
            btnStartSlideshow = new Button();
            btnStopSlideshow = new Button();
            panelPhotos = new Panel();
            panelPhotosList = new Panel();
            lstPhotos = new ListBox();
            panelPhotosButtons = new Panel();
            btnRemovePhoto = new Button();
            btnAddPhotos = new Button();
            panelAlbums.SuspendLayout();
            panelAlbumsList.SuspendLayout();
            panelAlbumsButtons.SuspendLayout();
            panelPreview.SuspendLayout();
            panelPreviewPhoto.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picPreview).BeginInit();
            panelPreviewButtons.SuspendLayout();
            panelPhotos.SuspendLayout();
            panelPhotosList.SuspendLayout();
            panelPhotosButtons.SuspendLayout();
            SuspendLayout();
            // 
            // panelAlbums
            // 
            panelAlbums.BorderStyle = BorderStyle.Fixed3D;
            panelAlbums.Controls.Add(panelAlbumsList);
            panelAlbums.Controls.Add(panelAlbumsButtons);
            panelAlbums.Dock = DockStyle.Left;
            panelAlbums.Location = new Point(0, 0);
            panelAlbums.Name = "panelAlbums";
            panelAlbums.Size = new Size(200, 425);
            panelAlbums.TabIndex = 0;
            // 
            // panelAlbumsList
            // 
            panelAlbumsList.Controls.Add(lstAlbums);
            panelAlbumsList.Location = new Point(0, 75);
            panelAlbumsList.Name = "panelAlbumsList";
            panelAlbumsList.Size = new Size(198, 349);
            panelAlbumsList.TabIndex = 2;
            // 
            // lstAlbums
            // 
            lstAlbums.BackColor = Color.FromArgb(224, 224, 224);
            lstAlbums.Dock = DockStyle.Fill;
            lstAlbums.FormattingEnabled = true;
            lstAlbums.Location = new Point(0, 0);
            lstAlbums.Name = "lstAlbums";
            lstAlbums.Size = new Size(198, 349);
            lstAlbums.TabIndex = 0;
            // 
            // panelAlbumsButtons
            // 
            panelAlbumsButtons.BackColor = Color.Silver;
            panelAlbumsButtons.Controls.Add(btnDeleteAlbum);
            panelAlbumsButtons.Controls.Add(btnNewAlbum);
            panelAlbumsButtons.Dock = DockStyle.Top;
            panelAlbumsButtons.Location = new Point(0, 0);
            panelAlbumsButtons.Name = "panelAlbumsButtons";
            panelAlbumsButtons.Size = new Size(196, 78);
            panelAlbumsButtons.TabIndex = 0;
            // 
            // btnDeleteAlbum
            // 
            btnDeleteAlbum.BackColor = Color.FromArgb(255, 128, 128);
            btnDeleteAlbum.Location = new Point(21, 42);
            btnDeleteAlbum.Name = "btnDeleteAlbum";
            btnDeleteAlbum.Size = new Size(147, 29);
            btnDeleteAlbum.TabIndex = 2;
            btnDeleteAlbum.Text = "Usuń album";
            btnDeleteAlbum.UseVisualStyleBackColor = false;
            btnDeleteAlbum.Click += btnDeleteAlbum_Click;
            // 
            // btnNewAlbum
            // 
            btnNewAlbum.BackColor = Color.FromArgb(255, 224, 192);
            btnNewAlbum.Location = new Point(21, 7);
            btnNewAlbum.Name = "btnNewAlbum";
            btnNewAlbum.Size = new Size(147, 29);
            btnNewAlbum.TabIndex = 0;
            btnNewAlbum.Text = "Nowy album";
            btnNewAlbum.UseVisualStyleBackColor = false;
            btnNewAlbum.Click += btnNewAlbum_Click;
            // 
            // panelPreview
            // 
            panelPreview.BorderStyle = BorderStyle.Fixed3D;
            panelPreview.Controls.Add(panelPreviewPhoto);
            panelPreview.Controls.Add(panelPreviewButtons);
            panelPreview.Dock = DockStyle.Right;
            panelPreview.Location = new Point(400, 0);
            panelPreview.Name = "panelPreview";
            panelPreview.Size = new Size(438, 425);
            panelPreview.TabIndex = 2;
            // 
            // panelPreviewPhoto
            // 
            panelPreviewPhoto.Controls.Add(picPreview);
            panelPreviewPhoto.Dock = DockStyle.Fill;
            panelPreviewPhoto.Location = new Point(0, 0);
            panelPreviewPhoto.Name = "panelPreviewPhoto";
            panelPreviewPhoto.Size = new Size(434, 377);
            panelPreviewPhoto.TabIndex = 1;
            // 
            // picPreview
            // 
            picPreview.BackColor = Color.FromArgb(255, 224, 192);
            picPreview.Dock = DockStyle.Fill;
            picPreview.Location = new Point(0, 0);
            picPreview.Name = "picPreview";
            picPreview.Size = new Size(434, 377);
            picPreview.SizeMode = PictureBoxSizeMode.Zoom;
            picPreview.TabIndex = 0;
            picPreview.TabStop = false;
            // 
            // panelPreviewButtons
            // 
            panelPreviewButtons.BackColor = Color.Silver;
            panelPreviewButtons.Controls.Add(chkLoopSlideshow);
            panelPreviewButtons.Controls.Add(btnStartSlideshow);
            panelPreviewButtons.Controls.Add(btnStopSlideshow);
            panelPreviewButtons.Dock = DockStyle.Bottom;
            panelPreviewButtons.Location = new Point(0, 377);
            panelPreviewButtons.Name = "panelPreviewButtons";
            panelPreviewButtons.Size = new Size(434, 44);
            panelPreviewButtons.TabIndex = 0;
            // 
            // chkLoopSlideshow
            // 
            chkLoopSlideshow.AutoSize = true;
            chkLoopSlideshow.Font = new Font("Segoe UI", 6F);
            chkLoopSlideshow.Location = new Point(168, 15);
            chkLoopSlideshow.Name = "chkLoopSlideshow";
            chkLoopSlideshow.Size = new Size(99, 17);
            chkLoopSlideshow.TabIndex = 3;
            chkLoopSlideshow.Text = "Powtarzaj pokaz";
            chkLoopSlideshow.UseVisualStyleBackColor = true;
            // 
            // btnStartSlideshow
            // 
            btnStartSlideshow.BackColor = Color.FromArgb(255, 224, 192);
            btnStartSlideshow.Location = new Point(3, 6);
            btnStartSlideshow.Name = "btnStartSlideshow";
            btnStartSlideshow.Size = new Size(147, 29);
            btnStartSlideshow.TabIndex = 1;
            btnStartSlideshow.Text = "Start pokazu";
            btnStartSlideshow.UseVisualStyleBackColor = false;
            // 
            // btnStopSlideshow
            // 
            btnStopSlideshow.BackColor = Color.FromArgb(255, 128, 128);
            btnStopSlideshow.Location = new Point(284, 6);
            btnStopSlideshow.Name = "btnStopSlideshow";
            btnStopSlideshow.Size = new Size(147, 29);
            btnStopSlideshow.TabIndex = 2;
            btnStopSlideshow.Text = "Stop pokazu";
            btnStopSlideshow.UseVisualStyleBackColor = false;
            // 
            // panelPhotos
            // 
            panelPhotos.BorderStyle = BorderStyle.Fixed3D;
            panelPhotos.Controls.Add(panelPhotosList);
            panelPhotos.Controls.Add(panelPhotosButtons);
            panelPhotos.Dock = DockStyle.Left;
            panelPhotos.Location = new Point(200, 0);
            panelPhotos.Name = "panelPhotos";
            panelPhotos.Size = new Size(200, 425);
            panelPhotos.TabIndex = 3;
            // 
            // panelPhotosList
            // 
            panelPhotosList.Controls.Add(lstPhotos);
            panelPhotosList.Location = new Point(0, 75);
            panelPhotosList.Name = "panelPhotosList";
            panelPhotosList.Size = new Size(198, 349);
            panelPhotosList.TabIndex = 2;
            // 
            // lstPhotos
            // 
            lstPhotos.BackColor = Color.FromArgb(224, 224, 224);
            lstPhotos.Dock = DockStyle.Fill;
            lstPhotos.FormattingEnabled = true;
            lstPhotos.Location = new Point(0, 0);
            lstPhotos.Name = "lstPhotos";
            lstPhotos.Size = new Size(198, 349);
            lstPhotos.TabIndex = 0;
            lstPhotos.SelectedIndexChanged += listBox1_SelectedIndexChanged;
            // 
            // panelPhotosButtons
            // 
            panelPhotosButtons.BackColor = Color.Silver;
            panelPhotosButtons.Controls.Add(btnRemovePhoto);
            panelPhotosButtons.Controls.Add(btnAddPhotos);
            panelPhotosButtons.Dock = DockStyle.Top;
            panelPhotosButtons.Location = new Point(0, 0);
            panelPhotosButtons.Name = "panelPhotosButtons";
            panelPhotosButtons.Size = new Size(196, 76);
            panelPhotosButtons.TabIndex = 0;
            // 
            // btnRemovePhoto
            // 
            btnRemovePhoto.BackColor = Color.FromArgb(255, 128, 128);
            btnRemovePhoto.Location = new Point(21, 40);
            btnRemovePhoto.Name = "btnRemovePhoto";
            btnRemovePhoto.Size = new Size(147, 29);
            btnRemovePhoto.TabIndex = 2;
            btnRemovePhoto.Text = "Usuń zdjęcie";
            btnRemovePhoto.UseVisualStyleBackColor = false;
            // 
            // btnAddPhotos
            // 
            btnAddPhotos.BackColor = Color.FromArgb(255, 224, 192);
            btnAddPhotos.Location = new Point(21, 5);
            btnAddPhotos.Name = "btnAddPhotos";
            btnAddPhotos.Size = new Size(147, 29);
            btnAddPhotos.TabIndex = 0;
            btnAddPhotos.Text = "Dodaj zdjęcia";
            btnAddPhotos.UseVisualStyleBackColor = false;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(838, 425);
            Controls.Add(panelPhotos);
            Controls.Add(panelPreview);
            Controls.Add(panelAlbums);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "FormMain";
            Text = "Moja Galeria Zdjęć";
            Load += Form1_Load;
            panelAlbums.ResumeLayout(false);
            panelAlbumsList.ResumeLayout(false);
            panelAlbumsButtons.ResumeLayout(false);
            panelPreview.ResumeLayout(false);
            panelPreviewPhoto.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picPreview).EndInit();
            panelPreviewButtons.ResumeLayout(false);
            panelPreviewButtons.PerformLayout();
            panelPhotos.ResumeLayout(false);
            panelPhotosList.ResumeLayout(false);
            panelPhotosButtons.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panelAlbums;
        private Panel panelAlbumsList;
        private ListBox lstAlbums;
        private Panel panelAlbumsButtons;
        private Button btnDeleteAlbum;
        private Button btnNewAlbum;
        private Panel panelPreview;
        private Panel panelPhotos;
        private Panel panelPhotosList;
        private ListBox lstPhotos;
        private Panel panelPhotosButtons;
        private Button btnRemovePhoto;
        private Button btnAddPhotos;
        private Panel panelPreviewPhoto;
        private PictureBox picPreview;
        private Panel panelPreviewButtons;
        private CheckBox chkLoopSlideshow;
        private Button btnStartSlideshow;
        private Button btnStopSlideshow;
    }
}
