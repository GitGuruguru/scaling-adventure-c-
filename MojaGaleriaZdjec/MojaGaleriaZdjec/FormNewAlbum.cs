using System;
using System.Collections.Generic;
using System.ComponentModel;
namespace MojaGaleriaZdjec
{
    public partial class FormNewAlbum : Form
    {
        public string name => AlbumName.Text;
        public FormNewAlbum()
        { 
            InitializeComponent();

        }
        
    }
}
